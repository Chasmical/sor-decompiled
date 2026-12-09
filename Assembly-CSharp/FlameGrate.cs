using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class FlameGrate : ObjectReal
{
	public Fire myFire;

	public Coroutine fireCycleCoroutine;

	public bool startedFlamePitSound;

	public int state
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public void SetVars()
	{
		this.OnFloor = true;
		base.interactable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.damageAccumulates = false;
		this.noInterest = true;
		base.noLight = true;
		base.fireProof = true;
		base.damageAccumulates = false;
		this.noShadow = true;
		base.SetSDangerousToWalk(true);
		base.StartCoroutine(this.WaitForLoadCompleteEarly());
		this.ambientAudio = "FireConstant";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.state != 0)
		{
			this.state = 0;
		}
		this.myFire = null;
		this.fireCycleCoroutine = null;
		this.startedFlamePitSound = false;
		base.StopAllCoroutines();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.pathingHelper.RecycleAwake();
		this.pathingHelper.go.SetActive(true);
	}

	private IEnumerator WaitForLoadCompleteEarly()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
		}
		if (this.gc.serverPlayer)
		{
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 3;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		}
		yield break;
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.levelTheme != 1 && (!this.gc.challenges.Contains("MixedUpLevels") || !this.gc.loadLevel.hasFlameGrates) && this.gc.serverPlayer)
		{
			base.RemoveMe();
			return;
		}
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore)
			{
				yield return null;
			}
		}
		TileData myTileData = this.gc.tileInfo.GetTileData(this.tr.position);
		this.TurnOn();
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (this.extraVar == 1)
		{
			this.pathingHelper.go.SetActive(false);
			myTileData.incinerator = true;
		}
		yield break;
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.TurnOff();
		this.TurnOn();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	private IEnumerator FireCycle()
	{
		while (base.functional)
		{
			if (this.activeObject)
			{
				this.state = 1;
				this.Operate(null);
				yield return new WaitForSeconds(3f);
				this.state = 0;
				this.StopFire();
				yield return new WaitForSeconds(3f);
			}
			else
			{
				yield return null;
			}
		}
		yield break;
	}

	public void TurnOn()
	{
		if (this.gc.serverPlayer)
		{
			if (this.extraVar == 0)
			{
				this.fireCycleCoroutine = base.StartCoroutine("FireCycle");
			}
			else
			{
				this.Operate(null);
				if (!this.startedFlamePitSound)
				{
					base.StartCoroutine(base.WaitToStartAmbientAudio());
					for (int i = 0; i < this.gc.objectRealList.Count; i++)
					{
						if (this.gc.objectRealList[i].objectName == "FlameGrate" && this.gc.objectRealList[i].startingChunk == base.startingChunk)
						{
							FlameGrate flameGrate = (FlameGrate)this.gc.objectRealList[i];
							flameGrate.startedFlamePitSound = true;
						}
					}
				}
			}
		}
	}

	public void TurnOff()
	{
		if (this.gc.serverPlayer)
		{
			if (this.fireCycleCoroutine != null)
			{
				base.StopCoroutine(this.fireCycleCoroutine);
			}
			this.gc.audioHandler.Stop(this, "FireConstant");
		}
	}

	public void Operate(Agent myAgent)
	{
		this.myFire = this.gc.spawnerMain.SpawnFire(this, this.tr.position, false, true);
		this.myFire.neverGoOut = true;
	}

	public void StopFire()
	{
		if (this.myFire != null)
		{
			this.myFire.mustDestroy = true;
			this.myFire.DestroyMe();
		}
	}

	public void ToggleFunctional()
	{
		if (base.functional)
		{
			this.MakeNonFunctional(null);
		}
		else
		{
			this.MakeFunctional();
		}
	}

	public override void MakeFunctional()
	{
		base.MakeFunctional();
		if (!base.functional)
		{
			base.functional = true;
			this.TurnOn();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			this.TurnOff();
			this.StopFire();
		}
	}
}
