using System;
using System.Collections;
using UnityEngine;

public class SlimeBarrel : ObjectReal
{
	public SlimePuddle slimePuddle;

	private PlayfieldObject savedDamagerObject;

	public bool showingSlimePuddle
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.damageThreshold = 5;
		base.interactable = false;
		this.pickUppable = true;
		this.customShadow = true;
		this.aimAtObject = true;
		this.attractAutoAim = true;
		this.dontAttractMelee = true;
		this.breakForAthleteQuest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.showingSlimePuddle = false;
		this.savedDamagerObject = null;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.showingSlimePuddle)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.showingSlimePuddle;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.showingSlimePuddle = worldData.boolList[elementPosition];
	}

	protected override void Awake()
	{
		base.Awake();
		this.slimePuddle = base.transform.Find("SlimePuddle").GetComponent<SlimePuddle>();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.slimePuddle.gameObject.SetActive(false);
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2 && !this.gc.challenges.Contains("MixedUpLevels") && this.gc.serverPlayer)
		{
			base.objectName = "SlimeBarrel";
			base.RemoveMe();
		}
		else
		{
			bool wasSwitch = this.wasSwitch;
		}
		base.StartCoroutine(this.WaitToStart());
	}

	private IEnumerator WaitToStart()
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
		if (!this.gc.serverPlayer && !this.gc.clientControlling && this.showingSlimePuddle)
		{
			this.slimePuddle.objectName = "SlimePuddle";
			this.slimePuddle.gameObject.SetActive(true);
			this.slimePuddle.RecycleAwake();
			this.slimePuddle.RecycleStart();
		}
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			this.savedDamagerObject = damagerObject;
			if (this.gc.serverPlayer && !this.spawnedExplosion)
			{
				this.spawnedExplosion = true;
				this.gc.spawnerMain.SpawnExplosion(damagerObject, this.tr.position, "Slime", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
				this.gc.StartCoroutine(this.SpawnSlimePuddle());
			}
			base.DestroyMe(damagerObject);
		}
	}

	private IEnumerator SpawnSlimePuddle()
	{
		yield return new WaitForSeconds(0.2f);
		this.SpawnSlimePuddle2();
		yield break;
	}

	public void SpawnSlimePuddle2()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "SpawnSlimePuddle");
		}
		this.slimePuddle.objectName = "SlimePuddle";
		this.slimePuddle.gameObject.SetActive(true);
		this.slimePuddle.RecycleAwake();
		this.slimePuddle.RecycleStart();
		this.showingSlimePuddle = true;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null && myAction == "SpawnSlimePuddle")
		{
			this.SpawnSlimePuddle2();
		}
		this.noMoreObjectActions = false;
	}
}
