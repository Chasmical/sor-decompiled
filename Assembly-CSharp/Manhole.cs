using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class Manhole : ObjectReal
{
	public Hole hole;

	public bool opened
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

	public bool normalHole
	{
		get
		{
			return this.ora.bool2;
		}
		set
		{
			this.ora.bool2 = value;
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
		base.fireProof = true;
		base.damageAccumulates = false;
		this.noShadow = true;
		base.SetSDangerousToWalk(true);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.opened)
		{
			this.opened = false;
		}
		this.hole = null;
		this.objectSprite.meshRenderer.enabled = true;
		if (this.normalHole)
		{
			this.normalHole = false;
		}
		base.StopAllCoroutines();
		this.pathingHelper.RevertAllVars();
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.opened)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
		}
		else
		{
			base.CheckSaveWorldData();
		}
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.opened;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.opened = worldData.boolList[elementPosition];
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
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.levelTheme != 3 && !this.gc.challenges.Contains("MixedUpLevels") && this.gc.levelFeeling != "WarZone" && this.gc.serverPlayer)
		{
			base.objectName = "Manhole";
			base.RemoveMe();
			return;
		}
		if (this.opened)
		{
			this.objectSprite.meshRenderer.enabled = false;
		}
		if (this.gc.lightingType != "None")
		{
			base.StartCoroutine(this.SetLightingLater());
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.futureHole = true;
		if (this.gc.serverPlayer && this.gc.levelFeeling == "WarZone")
		{
			base.StartCoroutine(this.HoleAppearAfterLoad());
		}
		else if (!this.gc.serverPlayer && this.normalHole)
		{
			this.objectRealRealName = this.gc.nameDB.GetName("Hole", "Object");
		}
	}

	private IEnumerator SetLightingLater()
	{
		yield return null;
		yield return null;
		if (!this.gc.serverPlayer)
		{
			while (this.tr.Find("LightReal(Clone)") == null)
			{
				yield return null;
			}
			this.lightReal = this.tr.Find("LightReal(Clone)").GetComponent<LightReal>();
		}
		this.lightReal.tr.localPosition = new Vector3(0f, -0.12f);
		yield break;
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
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 3;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		yield break;
	}

	private IEnumerator HoleAppearAfterLoad()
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
		this.HoleAppear();
		yield break;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "HoleAppear")
			{
				this.HoleAppear();
			}
		}
		this.noMoreObjectActions = false;
	}

	public new void ChangePathing()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.gc.agentList[i].pathing == 1)
			{
				this.gc.agentList[i].pathfindingAI.rePath = true;
			}
		}
	}

	public void HoleAppear()
	{
		if (this.objectSprite.meshRenderer.enabled)
		{
			if (this.gc.serverPlayer)
			{
				Vector3 position = this.tr.position;
				position = new Vector3(this.tr.position.x, this.tr.position.y - 0.24f, this.tr.position.z);
				this.hole = this.gc.spawnerMain.SpawnHole(this, position, new Vector3(1.5f, 1.5f, 1f), Quaternion.identity, false, true);
				this.hole.ObjectHoleAppear("Manhole");
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "HoleAppear");
			}
			this.objectSprite.meshRenderer.enabled = false;
			this.opened = true;
			base.SetSDangerousToWalk(true);
			this.gc.audioHandler.Play(this, "ManholeOpen");
			if (this.gc.levelFeeling == "WarZone")
			{
				this.objectRealRealName = this.gc.nameDB.GetName("Hole", "Object");
				this.normalHole = true;
			}
		}
	}
}
