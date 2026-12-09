using System;
using System.Collections;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class FlameGrate : ObjectReal
{
	[SyncVar]
	public int state;

	public Fire myFire;

	public Coroutine fireCycleCoroutine;

	public bool startedFlamePitSound;

	public void SetVars()
	{
		this.OnFloor = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		base.NetworkdamageAccumulates = false;
		this.noInterest = true;
		base.NetworknoLight = true;
		base.NetworkfireProof = true;
		base.NetworkdamageAccumulates = false;
		this.noShadow = true;
		base.SetSDangerousToWalk(true);
		base.StartCoroutine(this.WaitForLoadCompleteEarly());
		this.ambientAudio = "FireConstant";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkstate = 0;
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
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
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
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		TileData myTileData = this.gc.tileInfo.GetTileData(this.tr.position);
		myTileData.incinerator = true;
		this.TurnOn();
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (this.extraVar == 1)
		{
			this.pathingHelper.go.SetActive(false);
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
		while (this.functional)
		{
			if (this.activeObject)
			{
				this.Networkstate = 1;
				this.Operate(null);
				yield return new WaitForSeconds(3f);
				this.Networkstate = 0;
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
						if (this.gc.objectRealList[i].objectName == "FlameGrate" && this.gc.objectRealList[i].startingChunk == this.startingChunk)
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
		if (this.functional)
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
		if (!this.functional)
		{
			base.Networkfunctional = true;
			this.TurnOn();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			this.TurnOff();
			this.StopFire();
		}
	}

	private void UNetVersion()
	{
	}

	public int Networkstate
	{
		get
		{
			return this.state;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.state, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.state);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.state);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.state = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.state = (int)reader.ReadPackedUInt32();
		}
	}
}
