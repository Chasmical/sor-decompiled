using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class SwitchFloor : ObjectReal
{
	public bool moveNS;

	public int stepCountN;

	public int stepCountS;

	public int stepCountE;

	public int stepCountW;

	public Vector3 originalPosition;

	public List<ObjectReal> myTraps = new List<ObjectReal>();

	public bool switchOn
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
		this.OnFloor = true;
		base.interactable = false;
		base.fireProof = true;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		base.noLight = true;
		this.collidersDontDisappear = true;
		base.damageAccumulates = false;
		this.noShadow = true;
		base.StartCoroutine(base.FindTraps());
		this.alwaysVisibleRogueVision = true;
		if (this.gc.levelType == "Tutorial")
		{
			this.spawnChanceSpecial = false;
		}
		else
		{
			this.spawnChanceSpecial = true;
		}
		base.StartCoroutine(this.WaitForLoadCompleteEarly());
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.switchOn)
		{
			this.switchOn = false;
		}
		this.moveNS = false;
		this.stepCountN = 0;
		this.stepCountS = 0;
		this.stepCountE = 0;
		this.stepCountW = 0;
		this.originalPosition = Vector3.zero;
		this.myTraps.Clear();
		base.SetObjectSprite("SwitchFloor");
		base.StopAllCoroutines();
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.switchOn)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.switchOn;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.switchOn = worldData.boolList[elementPosition];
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
		this.originalPosition = this.tr.position;
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.FindPosLate());
		}
		if (!this.gc.streamingWorld)
		{
			this.objectCollider.offset = new Vector2(0f, 0.2f);
			this.objectCollider.size = new Vector2(0.4f, 0.16f);
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null && myAction == "SwitchOn")
		{
			this.SwitchOn(causerAgent);
		}
		this.noMoreObjectActions = false;
	}

	private IEnumerator FindPosLate()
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
		this.FindPos();
		yield break;
	}

	public void FindPos()
	{
		bool flag = false;
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
		}
		while (!flag && this.stepCountE < 100)
		{
			this.stepCountE++;
			Vector2 zero = Vector2.zero;
			zero = new Vector2(this.tr.position.x + (float)this.stepCountE * 0.64f, this.tr.position.y);
			if (this.gc.tileInfo.GetTileData(new Vector2(zero.x, zero.y)).wallMaterial != wallMaterialType.None)
			{
				flag = true;
			}
		}
		flag = false;
		while (!flag && this.stepCountW < 100)
		{
			this.stepCountW++;
			Vector2 zero2 = Vector2.zero;
			zero2 = new Vector2(this.tr.position.x - (float)this.stepCountW * 0.64f, this.tr.position.y);
			if (this.gc.tileInfo.GetTileData(new Vector2(zero2.x, zero2.y)).wallMaterial != wallMaterialType.None)
			{
				flag = true;
			}
		}
		flag = false;
		while (!flag && this.stepCountN < 100)
		{
			this.stepCountN++;
			Vector2 zero3 = Vector2.zero;
			zero3 = new Vector2(this.tr.position.x, this.tr.position.y + (float)this.stepCountN * 0.64f + 0.08f);
			if (this.gc.tileInfo.GetTileData(new Vector2(zero3.x, zero3.y)).wallMaterial != wallMaterialType.None)
			{
				flag = true;
			}
		}
		flag = false;
		while (!flag && this.stepCountS < 100)
		{
			this.stepCountS++;
			Vector2 zero4 = Vector2.zero;
			zero4 = new Vector2(this.tr.position.x, this.tr.position.y - (float)this.stepCountS * 0.64f);
			if (this.gc.tileInfo.GetTileData(new Vector2(zero4.x, zero4.y)).wallMaterial != wallMaterialType.None)
			{
				flag = true;
			}
		}
		if (this.stepCountN + this.stepCountS <= this.stepCountE + this.stepCountW)
		{
			this.moveNS = true;
		}
		else
		{
			this.moveNS = false;
		}
		string text;
		if (this.gc.levelTheme == 1)
		{
			if (this.moveNS)
			{
				if (this.stepCountN + this.stepCountS <= 4)
				{
					text = "Crusher";
				}
				else
				{
					text = this.gc.Choose<string>("Crusher", "SawBlade", Array.Empty<string>());
				}
			}
			else if (this.stepCountE + this.stepCountW <= 4)
			{
				text = "Crusher";
			}
			else
			{
				text = this.gc.Choose<string>("Crusher", "SawBlade", Array.Empty<string>());
			}
		}
		else if (this.moveNS)
		{
			text = this.gc.Choose<string>("Crusher", "DartTrap", new string[] { "TrapDoor" });
		}
		else
		{
			text = this.gc.Choose<string>("Crusher", "DartTrap", new string[] { "TrapDoor" });
		}
		if (this.moveNS)
		{
			if (this.gc.percentChance(50) || text == "Crusher" || text == "DartTrap")
			{
				this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + (float)global::UnityEngine.Random.Range(0, this.stepCountN) * 0.64f, this.tr.position.z);
				this.SpawnTrap("S", text);
			}
			else
			{
				this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y - (float)global::UnityEngine.Random.Range(0, this.stepCountS) * 0.64f, this.tr.position.z);
				this.SpawnTrap("N", text);
			}
		}
		else if (this.gc.percentChance(50))
		{
			this.tr.position = new Vector3(this.tr.position.x + (float)global::UnityEngine.Random.Range(0, this.stepCountE) * 0.64f, this.tr.position.y, this.tr.position.z);
			this.SpawnTrap("W", text);
		}
		else
		{
			this.tr.position = new Vector3(this.tr.position.x - (float)global::UnityEngine.Random.Range(0, this.stepCountW) * 0.64f, this.tr.position.y, this.tr.position.z);
			this.SpawnTrap("E", text);
		}
		if (this.gc.levelTheme == 1 || (this.gc.levelTheme == 2 && text == "Crusher"))
		{
			base.RemoveMe();
		}
	}

	public void SpawnTrap(string myDir, string trapType)
	{
		int num = 1;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		if (trapType == "TrapDoor")
		{
			num = 2;
			if (myDir == "N" || myDir == "S")
			{
				zero = new Vector3(this.tr.position.x + 1.28f, this.tr.position.y, this.tr.position.z);
				zero2 = new Vector3(this.tr.position.x - 1.28f, this.tr.position.y, this.tr.position.z);
			}
			else if (myDir == "E" || myDir == "W")
			{
				zero = new Vector3(this.tr.position.x, this.tr.position.y + 1.28f, this.tr.position.z);
				zero2 = new Vector3(this.tr.position.x, this.tr.position.y - 1.28f, this.tr.position.z);
			}
		}
		else if (myDir != null)
		{
			if (!(myDir == "N"))
			{
				if (!(myDir == "S"))
				{
					if (!(myDir == "E"))
					{
						if (myDir == "W")
						{
							zero = new Vector3(this.originalPosition.x - (float)(this.stepCountW - 1) * 0.64f, this.originalPosition.y, this.originalPosition.z);
						}
					}
					else
					{
						zero = new Vector3(this.originalPosition.x + (float)(this.stepCountE - 1) * 0.64f, this.originalPosition.y, this.originalPosition.z);
					}
				}
				else
				{
					zero = new Vector3(this.originalPosition.x, this.originalPosition.y - ((float)(this.stepCountS - 1) * 0.64f - 0.16f), this.originalPosition.z);
				}
			}
			else
			{
				zero = new Vector3(this.originalPosition.x, this.originalPosition.y + (float)(this.stepCountN - 1) * 0.64f, this.originalPosition.z);
			}
		}
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = zero;
			if (i == 1)
			{
				vector = zero2;
			}
			GameObject gameObject = this.gr.objectPrefabDic[trapType];
			GameObject gameObject2;
			if (this.gc.objectPools)
			{
				gameObject2 = this.gc.poolsScene.SpawnObjectReal(trapType, gameObject, vector);
			}
			else
			{
				gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
			}
			ObjectReal component = gameObject2.GetComponent<ObjectReal>();
			gameObject2.name = trapType + " (" + component.UID.ToString() + ")";
			component.objectName = trapType;
			component.owner = base.owner;
			component.startingChunk = base.startingChunk;
			component.startingChunkReal = this.startingChunkReal;
			component.startingPosition = component.transform.position;
			component.transform.parent = this.gc.objectRealsNest.transform;
			component.extraVar = this.extraVar;
			if (trapType == "TrapDoor")
			{
				component.direction = myDir;
				component.GetComponent<TrapDoor>().switchFloor = this;
			}
			this.myTraps.Add(component);
			component.trapSwitch = this.objectNetID;
			Vector3 vector2 = new Vector3(component.transform.position.x, component.transform.position.y, -2f + component.transform.position.y * 100f / 100000f);
			component.transform.position = vector2;
			if (myDir == "N")
			{
				component.direction = "S";
			}
			else if (myDir == "S")
			{
				component.direction = "N";
			}
			else if (myDir == "E")
			{
				component.direction = "W";
			}
			else if (myDir == "W")
			{
				component.direction = "E";
			}
			if (component.attachedToWall)
			{
				this.gc.tileInfo.GetTileData(component.tr.position).isNearAttachedObject = true;
				if (component.direction == "W")
				{
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x + 0.64f, component.tr.position.y)).isNearAttachedObject = true;
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x + 1.28f, component.tr.position.y)).isNearAttachedObject = true;
				}
				else if (component.direction == "E")
				{
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x - 0.64f, component.tr.position.y)).isNearAttachedObject = true;
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x - 1.28f, component.tr.position.y)).isNearAttachedObject = true;
				}
				else if (component.direction == "S")
				{
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y + 0.64f)).isNearAttachedObject = true;
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y + 1.28f)).isNearAttachedObject = true;
				}
				else if (component.direction == "N")
				{
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y - 0.64f)).isNearAttachedObject = true;
					this.gc.tileInfo.GetTileData(new Vector2(component.tr.position.x, component.tr.position.y - 1.28f)).isNearAttachedObject = true;
				}
			}
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				if (this.gc.objectPools)
				{
					NetworkServer.Spawn(component.gameObject, component.gameObject.GetComponent<NetworkIdentity>().assetId);
				}
				else
				{
					NetworkServer.Spawn(component.gameObject);
				}
			}
		}
	}

	public void SwitchOn(Agent myAgent)
	{
		if (!this.switchOn)
		{
			this.switchOn = true;
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			base.SetObjectSprite("SwitchFloorOn");
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			if (myAgent != null)
			{
				networkInstanceId = myAgent.objectNetID;
			}
			this.gc.audioHandler.Play(this, "FloorTrap", networkInstanceId);
		}
	}

	public override void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideStay(collidingObject, isTrigger);
		if (collidingObject.isAgent && collidingObject.playfieldObjectAgent.justLandedFrame)
		{
			this.ObjectCollide(collidingObject, isTrigger);
		}
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (!this.switchOn)
		{
			if (collidingObject.playfieldObjectType == "Agent")
			{
				this.OperateCreatedTraps((Agent)collidingObject);
				return;
			}
			this.OperateCreatedTraps(null);
		}
	}

	public void OperateCreatedTraps(Agent myAgent)
	{
		if (myAgent != null)
		{
			myAgent.objectMult.ObjectAction(this.objectNetID, "SwitchOn");
		}
		this.SwitchOn(myAgent);
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.myTraps.Count; i++)
			{
				try
				{
					if (this.myTraps[i].gameObject.activeSelf)
					{
						this.myTraps[i].Trap(myAgent);
					}
				}
				catch
				{
					string text = "OperateCreatedTraps Error (missing GameObject): ";
					ObjectReal objectReal = this.myTraps[i];
					Debug.LogError(text + ((objectReal != null) ? objectReal.ToString() : null));
				}
			}
			return;
		}
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			if (this.gc.objectRealList[j].trapSwitch == this.objectNetID)
			{
				this.gc.objectRealList[j].Trap(myAgent);
			}
		}
	}
}
