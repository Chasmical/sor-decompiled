using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class SwitchFloor : ObjectReal
{
	[SyncVar]
	public bool switchOn;

	public bool moveNS;

	public int stepCountN;

	public int stepCountS;

	public int stepCountE;

	public int stepCountW;

	public Vector3 originalPosition;

	public List<ObjectReal> myTraps = new List<ObjectReal>();

	public void SetVars()
	{
		this.OnFloor = true;
		base.Networkinteractable = false;
		base.NetworkfireProof = true;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		base.NetworknoLight = true;
		this.collidersDontDisappear = true;
		base.NetworkdamageAccumulates = false;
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
		this.NetworkswitchOn = false;
		this.moveNS = false;
		this.stepCountN = 0;
		this.stepCountS = 0;
		this.stepCountE = 0;
		this.stepCountW = 0;
		this.originalPosition = Vector3.zero;
		this.myTraps = new List<ObjectReal>();
		base.SetObjectSprite("SwitchFloor");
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
		this.originalPosition = this.tr.position;
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.FindPosLate());
		}
		this.objectCollider.offset = new Vector2(0f, 0.2f);
		this.objectCollider.size = new Vector2(0.4f, 0.16f);
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "SwitchOn")
			{
				this.SwitchOn(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	private IEnumerator FindPosLate()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		this.FindPos();
		yield break;
	}

	public void FindPos()
	{
		bool flag = false;
		global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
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
					text = this.gc.Choose<string>("Crusher", "SawBlade", new string[0]);
				}
			}
			else if (this.stepCountE + this.stepCountW <= 4)
			{
				text = "Crusher";
			}
			else
			{
				text = this.gc.Choose<string>("Crusher", "SawBlade", new string[0]);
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
		if (this.gc.levelTheme == 1)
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
			gameObject2.name = string.Concat(new object[] { trapType, " (", component.UID, ")" });
			component.NetworkobjectName = trapType;
			component.Networkowner = this.owner;
			component.NetworkstartingChunk = this.startingChunk;
			component.NetworkstartingPosition = component.transform.position;
			component.transform.parent = this.gc.objectRealsNest.transform;
			component.extraVar = this.extraVar;
			if (trapType == "TrapDoor")
			{
				component.Networkdirection = myDir;
				component.GetComponent<TrapDoor>().switchFloor = this;
			}
			this.myTraps.Add(component);
			component.NetworktrapSwitch = this.objectNetID;
			Vector3 vector2 = new Vector3(component.transform.position.x, component.transform.position.y, -2f + component.transform.position.y * 100f / 100000f);
			component.transform.position = vector2;
			if (myDir == "N")
			{
				component.Networkdirection = "S";
			}
			else if (myDir == "S")
			{
				component.Networkdirection = "N";
			}
			else if (myDir == "E")
			{
				component.Networkdirection = "W";
			}
			else if (myDir == "W")
			{
				component.Networkdirection = "E";
			}
			if (component.attachedToWall)
			{
				TileData tileData = this.gc.tileInfo.GetTileData(component.tr.position);
				this.gc.tileInfo.tileArray[tileData.posX, tileData.posY].isNearAttachedObject = true;
				if (component.direction == "W")
				{
					this.gc.tileInfo.tileArray[tileData.posX + 1, tileData.posY].isNearAttachedObject = true;
				}
				else if (component.direction == "E")
				{
					this.gc.tileInfo.tileArray[tileData.posX - 1, tileData.posY].isNearAttachedObject = true;
				}
				else if (component.direction == "S")
				{
					this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 1].isNearAttachedObject = true;
				}
				else if (component.direction == "N")
				{
					this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 1].isNearAttachedObject = true;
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
			this.NetworkswitchOn = true;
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

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (!this.switchOn)
		{
			if (collidingObject.playfieldObjectType == "Agent")
			{
				this.OperateCreatedTraps((Agent)collidingObject);
			}
			else
			{
				this.OperateCreatedTraps(null);
			}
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
				if (this.myTraps[i].gameObject.activeSelf)
				{
					this.myTraps[i].Trap(myAgent);
				}
			}
		}
		else
		{
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				if (this.gc.objectRealList[j].trapSwitch == this.objectNetID)
				{
					this.gc.objectRealList[j].Trap(myAgent);
				}
			}
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkswitchOn
	{
		get
		{
			return this.switchOn;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.switchOn, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.switchOn);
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
			writer.Write(this.switchOn);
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
			this.switchOn = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.switchOn = reader.ReadBoolean();
		}
	}
}
