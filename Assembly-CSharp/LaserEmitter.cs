using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class LaserEmitter : ObjectReal
{
	public Laser laser;

	public LaserEmitter otherLaserEmitter;

	public LaserEmitter originalLaserEmitter;

	public bool justPlayedNoise;

	private int stepCount;

	public Vector3 laserPosition;

	public Vector3 laserScale;

	public PlayfieldObject savedDamagerObject;

	public bool emittingLaser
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

	public string securityType
	{
		get
		{
			return this.ora.objectString1;
		}
		set
		{
			this.ora.NetworkobjectString1 = value;
		}
	}

	public bool isOtherEmitter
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

	public NetworkInstanceId laserID
	{
		get
		{
			return this.ora.networkInstanceId1;
		}
		set
		{
			this.ora.NetworknetworkInstanceId1 = value;
		}
	}

	public NetworkInstanceId otherLaserEmitterID
	{
		get
		{
			return this.ora.networkInstanceId2;
		}
		set
		{
			this.ora.NetworknetworkInstanceId2 = value;
		}
	}

	public NetworkInstanceId originalLaserEmitterID
	{
		get
		{
			return this.ora.networkInstanceId3;
		}
		set
		{
			this.ora.NetworknetworkInstanceId3 = value;
		}
	}

	public void SetVars()
	{
		this.faceAwayFromWalls = true;
		this.shiftTowardWalls = true;
		this.noInterest = true;
		this.collidersDontDisappear = true;
		if (this.gc.levelType == "Tutorial")
		{
			this.spawnChanceSpecial = false;
		}
		else
		{
			this.spawnChanceSpecial = true;
		}
		base.damageThreshold = 5;
		base.StartCoroutine(base.FindTraps());
		this.customShadow = true;
		this.customShadowLate = true;
		base.cantMakeFollowersAttack = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		base.fireProof = true;
		this.emittingLaser = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.emittingLaser)
		{
			this.emittingLaser = true;
		}
		this.laser = null;
		this.otherLaserEmitter = null;
		this.originalLaserEmitter = null;
		if (this.securityType != "")
		{
			this.securityType = "";
		}
		if (this.isOtherEmitter)
		{
			this.isOtherEmitter = false;
		}
		this.stepCount = 0;
		this.justPlayedNoise = false;
		if (this.laserID != NetworkInstanceId.Invalid)
		{
			this.laserID = NetworkInstanceId.Invalid;
		}
		if (this.otherLaserEmitterID != NetworkInstanceId.Invalid)
		{
			this.otherLaserEmitterID = NetworkInstanceId.Invalid;
		}
		if (this.originalLaserEmitterID != NetworkInstanceId.Invalid)
		{
			this.originalLaserEmitterID = NetworkInstanceId.Invalid;
		}
		this.savedDamagerObject = null;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || !this.emittingLaser)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.emittingLaser;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.emittingLaser = worldData.boolList[elementPosition];
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.SetupLaserEmitterLate());
	}

	private IEnumerator SetupLaserEmitterLate()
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
		bool flag = true;
		if (this.gc.serverPlayer && this.startingChunkReal != null && this.gc.levelTheme == 5 && this.extraVar == 1 && this.startingChunkReal.shape != 21)
		{
			base.RemoveMe();
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == base.startingChunk && agent.agentName == "Bouncer")
				{
					agent.DestroyMe();
				}
			}
			flag = false;
		}
		if (flag)
		{
			if (this.gc.serverPlayer)
			{
				if (!this.isOtherEmitter)
				{
					this.SetupLaserEmitter();
				}
				else if (this.gc.multiplayerMode)
				{
					this.otherLaserEmitterID = this.objectNetID;
					this.originalLaserEmitterID = this.originalLaserEmitter.GetComponent<NetworkIdentity>().netId;
					this.originalLaserEmitter.otherLaserEmitterID = this.otherLaserEmitterID;
					this.originalLaserEmitter.originalLaserEmitterID = this.originalLaserEmitterID;
				}
				this.SetupPos();
			}
			else
			{
				GameObject gameObject;
				if (!this.isOtherEmitter)
				{
					this.originalLaserEmitter = this;
					gameObject = ClientScene.FindLocalObject(this.otherLaserEmitterID);
					if (gameObject != null)
					{
						this.otherLaserEmitter = gameObject.GetComponent<LaserEmitter>();
						this.otherLaserEmitter.originalLaserEmitter = this;
					}
				}
				else
				{
					this.otherLaserEmitter = this;
					gameObject = ClientScene.FindLocalObject(this.originalLaserEmitterID);
					if (gameObject != null)
					{
						this.originalLaserEmitter = gameObject.GetComponent<LaserEmitter>();
						this.originalLaserEmitter.otherLaserEmitter = this;
					}
				}
				gameObject = ClientScene.FindLocalObject(this.laserID);
				if (gameObject != null)
				{
					this.laser = gameObject.GetComponent<Laser>();
					if (!this.isOtherEmitter)
					{
						this.laser.laserEmitter = this;
					}
					else
					{
						this.laser.laserEmitter2 = this;
					}
				}
				if (base.startingObjectSprite == "" || base.startingObjectSprite == null)
				{
					base.StartCoroutine(this.SetupPosDelay());
				}
			}
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowObjectButtons();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("Deactivate");
			return;
		}
		if (this.interactingAgent.inventory.HasItem("Wrench"))
		{
			if (!this.startedFlashing && base.functional && this.emittingLaser)
			{
				this.buttons.Add("UseWrenchToDeactivate");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount.ToString() + ") -30");
				return;
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("CantOperateLaserEmitter");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "Deactivate")
			{
				this.MakeNonFunctional(this.interactingAgent);
				return;
			}
			if (buttonText == "UseWrenchToDeactivate")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Wrench"), 2f, true, "Tampering"));
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "UseWrenchToDeactivate"))
			{
				if (myAction == "TripLaser")
				{
					this.TripLaser(causerAgent, false);
				}
			}
			else
			{
				this.UseWrenchToDeactivate();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void FinishedOperating()
	{
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null && invItemName == "Wrench")
		{
			this.UseWrenchToDeactivate();
			base.StopInteraction();
		}
	}

	public void UseWrenchToDeactivate()
	{
		if (this.gc.serverPlayer)
		{
			this.MakeNonFunctional(this.interactingAgent);
			this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 30);
			this.interactingAgent.skillPoints.AddPoints("TamperLaserEmitterPoints");
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			return;
		}
		base.functional = false;
		base.interactable = false;
		base.hackable = false;
		this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 30);
		this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToDeactivate");
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			base.interactable = false;
			base.hackable = false;
			base.DestroyLightReal();
		}
		if (!this.isOtherEmitter)
		{
			this.LaserOff();
			this.otherLaserEmitter.interactable = false;
			this.otherLaserEmitter.hackable = false;
			return;
		}
		this.originalLaserEmitter.LaserOff();
		this.originalLaserEmitter.interactable = false;
		this.originalLaserEmitter.hackable = false;
	}

	public void SetupAfterLoadComplete()
	{
		if (!this.isOtherEmitter && this.gc.serverPlayer)
		{
			List<string> list = new List<string>();
			if (this.gc.levelType != "Tutorial")
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].isPlayer == 0 && (this.gc.agentList[i].startingChunk == base.startingChunk || (this.gc.agentList[i].startingSector == base.startingSector && base.startingSector != 0)) && this.gc.agentList[i].ownerID == base.owner)
					{
						list.Add("Noise");
						break;
					}
				}
			}
			if (this.stepCount < 6)
			{
				list.Add("Explosive");
			}
			if (this.gc.levelType != "Tutorial")
			{
				if (this.extraVar == 1)
				{
					this.securityType = "MetalDetector";
				}
				else if (this.extraVar == 2)
				{
					this.securityType = "Explosive";
				}
				else if (this.extraVar == 3)
				{
					this.securityType = "Noise";
				}
			}
			if (this.securityType == "" || this.securityType == null)
			{
				if (this.gc.streamingWorld)
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
				}
				else
				{
					global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				}
				this.securityType = list[global::UnityEngine.Random.Range(0, list.Count)];
			}
			this.otherLaserEmitter.securityType = this.securityType;
			this.securityType == "Explosive";
			if (this.gc.serverPlayer)
			{
				this.LaserOn();
			}
		}
	}

	private IEnumerator SetupPosDelay()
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
		this.SetupPos();
		yield break;
	}

	public void SetupPos()
	{
		if (base.direction == "E")
		{
			this.tr.position = new Vector3(this.tr.position.x - 0.12f, this.tr.position.y, this.tr.position.z);
			base.SetObjectSprite("LaserEmitterE");
			return;
		}
		if (base.direction == "W")
		{
			this.tr.position = new Vector3(this.tr.position.x + 0.12f, this.tr.position.y, this.tr.position.z);
			base.SetObjectSprite("LaserEmitterW");
			return;
		}
		if (base.direction == "N")
		{
			this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y, this.tr.position.z);
			base.SetObjectSprite("LaserEmitterN");
			return;
		}
		if (base.direction == "S")
		{
			this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y, this.tr.position.z);
			base.SetObjectSprite("LaserEmitterS");
		}
	}

	public void SetupLaserEmitter()
	{
		bool flag = false;
		while (!flag && this.stepCount < 100)
		{
			this.stepCount++;
			Vector2 zero = Vector2.zero;
			if (base.direction == "E")
			{
				zero = new Vector2(this.tr.position.x + (float)this.stepCount * 0.64f, this.tr.position.y);
			}
			else if (base.direction == "W")
			{
				zero = new Vector2(this.tr.position.x - (float)this.stepCount * 0.64f, this.tr.position.y);
			}
			else if (base.direction == "N")
			{
				zero = new Vector2(this.tr.position.x, this.tr.position.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (base.direction == "S")
			{
				zero = new Vector2(this.tr.position.x, this.tr.position.y - (float)this.stepCount * 0.64f);
			}
			if (this.gc.tileInfo.IsOverlappingBlocker(zero) != null && this.gc.serverPlayer)
			{
				flag = true;
				Vector2 zero2 = Vector2.zero;
				GameObject gameObject = this.gr.objectPrefabDic["LaserEmitter"];
				if (base.direction == "E")
				{
					zero2 = new Vector2(this.tr.position.x + (float)(this.stepCount - 1) * 0.64f + 0.24f, this.tr.position.y);
				}
				else if (base.direction == "W")
				{
					zero2 = new Vector2(this.tr.position.x - (float)(this.stepCount - 1) * 0.64f - 0.24f, this.tr.position.y);
				}
				else if (base.direction == "N")
				{
					zero2 = new Vector2(this.tr.position.x, this.tr.position.y + (float)(this.stepCount - 1) * 0.64f + 0.08f);
				}
				else if (base.direction == "S")
				{
					zero2 = new Vector2(this.tr.position.x, this.tr.position.y - (float)(this.stepCount - 1) * 0.64f - 0.08f);
				}
				Vector3 vector = new Vector3(zero2.x, zero2.y, -0.7f);
				GameObject gameObject2;
				if (this.gc.objectPools)
				{
					gameObject2 = this.gc.poolsScene.SpawnObjectReal("LaserEmitter", gameObject, vector);
				}
				else
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
				}
				ObjectReal component = gameObject2.GetComponent<ObjectReal>();
				gameObject2.name = "LaserEmitter (" + component.UID.ToString() + ")";
				component.objectName = "LaserEmitter";
				component.owner = base.owner;
				component.startingChunk = base.startingChunk;
				component.startingChunkReal = this.startingChunkReal;
				component.startingPosition = component.transform.position;
				component.transform.parent = this.gc.objectRealsNest.transform;
				component.extraVar = this.extraVar;
				Vector3 vector2 = new Vector3(component.transform.position.x, component.transform.position.y, -2f + component.transform.position.y * 100f / 100000f);
				component.transform.position = vector2;
				component.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
				BoxCollider2D component2 = base.GetComponent<BoxCollider2D>();
				BoxCollider2D component3 = base.transform.GetChild(0).GetComponent<BoxCollider2D>();
				BoxCollider2D component4 = component.GetComponent<BoxCollider2D>();
				BoxCollider2D component5 = component.transform.GetChild(0).GetComponent<BoxCollider2D>();
				component4.size = component2.size;
				component4.offset = component2.offset;
				component5.size = component3.size;
				component5.offset = component3.offset;
				if (base.direction == "N")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero.x) / 2f, (this.tr.position.y + zero.y - 0.64f) / 2f, this.tr.position.z + 0.002f);
					this.laserScale = new Vector3(component.tr.localScale.x, Vector2.Distance(this.tr.position, zero2), component.tr.localScale.z);
				}
				if (base.direction == "S")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero.x) / 2f, (this.tr.position.y + zero.y + 0.64f) / 2f, this.tr.position.z - 0.001f);
					this.laserScale = new Vector3(component.tr.localScale.x, Vector2.Distance(this.tr.position, zero2), component.tr.localScale.z);
				}
				else if (base.direction == "E")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero2.x) / 2f, (this.tr.position.y + zero.y) / 2f, this.tr.position.z - 0.002f);
					this.laserScale = new Vector3(Vector2.Distance(this.tr.position, zero2), component.tr.localScale.y, component.tr.localScale.z);
				}
				else if (base.direction == "W")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero2.x) / 2f, (this.tr.position.y + zero.y) / 2f, this.tr.position.z - 0.002f);
					this.laserScale = new Vector3(Vector2.Distance(this.tr.position, zero2), component.tr.localScale.y, component.tr.localScale.z);
				}
				this.otherLaserEmitter = component.GetComponent<LaserEmitter>();
				this.otherLaserEmitter.originalLaserEmitter = this;
				this.otherLaserEmitter.isOtherEmitter = true;
				if (base.direction == "N")
				{
					this.otherLaserEmitter.direction = "S";
				}
				else if (base.direction == "S")
				{
					this.otherLaserEmitter.direction = "N";
				}
				else if (base.direction == "E")
				{
					this.otherLaserEmitter.direction = "W";
				}
				else if (base.direction == "W")
				{
					this.otherLaserEmitter.direction = "E";
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer)
				{
					if (this.gc.objectPools)
					{
						NetworkServer.Spawn(this.otherLaserEmitter.gameObject, this.otherLaserEmitter.gameObject.GetComponent<NetworkIdentity>().assetId);
					}
					else
					{
						NetworkServer.Spawn(this.otherLaserEmitter.gameObject);
					}
				}
				this.otherLaserEmitter.startingBoxColliderSize = component2.size;
				this.otherLaserEmitter.startingBoxColliderOffset = component2.offset;
				this.otherLaserEmitter.startingSpriteBoxColliderSize = this.objectHitbox.size;
				this.otherLaserEmitter.startingSpriteBoxColliderOffset = this.objectHitbox.offset;
			}
		}
	}

	public void ToggleLaser()
	{
		if (this.emittingLaser)
		{
			this.LaserOff();
			return;
		}
		this.LaserOn();
	}

	public void LaserOn()
	{
		if (!this.isOtherEmitter && this.otherLaserEmitter != null)
		{
			this.emittingLaser = true;
			GameObject gameObject = this.gr.objectPrefabDic["Laser"];
			GameObject gameObject2;
			if (this.gc.objectPools)
			{
				gameObject2 = this.gc.poolsScene.SpawnObjectReal("Laser", gameObject, this.laserPosition);
			}
			else
			{
				gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, this.laserPosition, Quaternion.Euler(0f, 0f, 0f));
			}
			ObjectReal component = gameObject2.GetComponent<ObjectReal>();
			gameObject2.name = "Laser (" + component.UID.ToString() + ")";
			component.objectName = "Laser";
			component.owner = base.owner;
			component.startingChunk = base.startingChunk;
			component.startingChunkReal = this.startingChunkReal;
			component.startingPosition = component.transform.position;
			this.gc.spawnerMain.SetLighting(component);
			component.transform.parent = this.gc.objectRealsNest.transform;
			component.tr.localScale = this.laserScale;
			this.laser = component.GetComponent<Laser>();
			this.laser.laserScale = this.laserScale;
			this.laser.laserEmitter = this;
			this.laser.laserEmitter2 = this.otherLaserEmitter;
			if (base.direction == "N" || base.direction == "S")
			{
				this.laser.lightSprite.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
				this.laser.lightSprite.transform.localScale = new Vector3(1f, 0.4f, 1f);
			}
			else
			{
				this.laser.lightSprite.transform.localEulerAngles = Vector3.zero;
				this.laser.lightSprite.transform.localScale = new Vector3(1f, 0.4f, 1f);
			}
			if (this.securityType == "Explosive")
			{
				this.laser.laserColor = Color.red;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 3;
				this.gc.spawnerMain.SpawnDanger(this.laser, "Major", "Varied");
			}
			else if (this.securityType == "Trap")
			{
				this.laser.laserColor = Color.blue;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 3;
				this.gc.spawnerMain.SpawnDanger(this.laser, "Major", "Varied");
			}
			else if (this.securityType == "Noise")
			{
				this.laser.laserColor = Color.yellow;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 6;
				this.gc.spawnerMain.SpawnDanger(this.laser, "Major", "Varied");
			}
			else if (this.securityType == "MetalDetector")
			{
				this.laser.laserColor = Color.blue;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 0;
			}
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				if (this.gc.objectPools)
				{
					NetworkServer.Spawn(this.laser.gameObject, this.laser.gameObject.GetComponent<NetworkIdentity>().assetId);
					return;
				}
				NetworkServer.Spawn(this.laser.gameObject);
			}
		}
	}

	public void LaserOff()
	{
		if (!this.isOtherEmitter && this.laser != null)
		{
			this.emittingLaser = false;
			if (this.otherLaserEmitter != null && this.otherLaserEmitter.gameObject != null)
			{
				this.otherLaserEmitter.emittingLaser = false;
			}
			this.laser.DestroyMe();
		}
	}

	public void TripLaser(Agent myAgent, bool thrownItem)
	{
		this.TripLaser(myAgent, thrownItem, false);
	}

	public void TripLaser(Agent myAgent, bool thrownItem, bool destroyingLaser)
	{
		if (this.emittingLaser)
		{
			if (this.gc.serverPlayer)
			{
				if (this.securityType == "MetalDetector")
				{
					if (destroyingLaser)
					{
						this.gc.audioHandler.Play(this.laser, "TripLaser");
						this.gc.spawnerMain.SpawnNoise(this.laser.tr.position, 4f, this, "Alarm", myAgent);
						if (myAgent != null)
						{
							this.gc.OwnCheck(myAgent, this.laser.gameObject, "Security", 0);
						}
						this.emittingLaser = false;
						this.otherLaserEmitter.emittingLaser = false;
						this.laser.DestroyMe();
						this.graphUpdateScene.Apply();
					}
					if (myAgent != null && (myAgent.inventory.HasWeapons() || (!myAgent.localPlayer && myAgent.isPlayer != 0) || thrownItem) && ((myAgent.ownerID != base.owner && myAgent.ownerID != 99) || myAgent.startingChunk != base.startingChunk) && (!(base.startingChunkRealDescription != "Arena") || !myAgent.enforcer || myAgent.isPlayer != 0) && !this.justPlayedNoise && !this.isOtherEmitter)
					{
						base.StartCoroutine(this.JustPlayedNoise());
						this.gc.audioHandler.Play(this.laser, "TripLaser");
						this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
						this.gc.spawnerMain.SpawnStateIndicator(this.otherLaserEmitter, "HighVolume");
						this.gc.spawnerMain.SpawnNoise(this.laser.tr.position, 4f, this, "Alarm", myAgent);
						if (myAgent != null)
						{
							this.gc.OwnCheck(myAgent, this.laser.gameObject, "Security", 0);
						}
						if (this.gc.levelTheme == 5)
						{
							bool flag = false;
							for (int i = 0; i < this.gc.agentList.Count; i++)
							{
								if (this.gc.agentList[i].copBot)
								{
									flag = true;
								}
							}
							if (!flag)
							{
								ObjectReal objectReal = null;
								for (int j = 0; j < this.gc.objectRealList.Count; j++)
								{
									objectReal = this.gc.objectRealList[j];
									if (objectReal.objectName == "Podium")
									{
										break;
									}
								}
								this.gc.spawnerMain.SpawnEnforcer(myAgent, null, objectReal, "MayorTrigger", this.tr.position);
								base.Say("CopBotsReleased");
								if (!this.otherLaserEmitter.destroyed)
								{
									this.otherLaserEmitter.Say("CopBotsReleased");
									return;
								}
							}
						}
					}
				}
				else
				{
					if (!this.isOtherEmitter)
					{
						this.gc.audioHandler.Play(this.laser, "TripLaser");
						this.emittingLaser = false;
						this.otherLaserEmitter.emittingLaser = false;
						this.laser.DestroyMe();
						this.graphUpdateScene.Apply();
					}
					if (this.securityType == "Explosive" && !this.isOtherEmitter)
					{
						this.savedDamagerObject = myAgent;
						if (this.gc.serverPlayer)
						{
							this.otherLaserEmitter.savedDamagerObject = myAgent;
							this.otherLaserEmitter.DestroyMe();
						}
						this.DestroyMe();
						return;
					}
					if (this.securityType == "Trap" && !this.isOtherEmitter)
					{
						base.TrapOperate(myAgent);
						return;
					}
					if (this.securityType == "Noise" && !this.isOtherEmitter)
					{
						this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
						this.gc.spawnerMain.SpawnStateIndicator(this.otherLaserEmitter, "HighVolume");
						this.gc.spawnerMain.SpawnNoise(this.laser.tr.position, 4f, this, "Alarm", myAgent);
						if (myAgent != null)
						{
							this.gc.OwnCheck(myAgent, this.laser.gameObject, "Security", 0);
							return;
						}
					}
				}
			}
			else if (myAgent != null)
			{
				if (this.securityType == "MetalDetector")
				{
					if (myAgent.inventory.HasWeapons())
					{
						myAgent.objectMult.ObjectAction(this.objectNetID, "TripLaser");
						return;
					}
				}
				else
				{
					this.emittingLaser = false;
					myAgent.objectMult.ObjectAction(this.objectNetID, "TripLaser");
				}
			}
		}
	}

	private IEnumerator JustPlayedNoise()
	{
		this.justPlayedNoise = true;
		yield return new WaitForSeconds(1f);
		this.justPlayedNoise = false;
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.savedDamagerObject = damagerObject;
			this.DestroyMe();
		}
	}

	public override void DestroyMe()
	{
		if (!this.destroying)
		{
			if (this.originalLaserEmitter != null)
			{
				this.originalLaserEmitter.TripLaser(this.lastHitByAgent, false, true);
			}
			else
			{
				this.TripLaser(this.lastHitByAgent, false, true);
			}
			base.DestroyMe();
		}
	}

	public override void DestroyMe3()
	{
		if (this.securityType == "Explosive" && this.gc.serverPlayer && !this.spawnedExplosion)
		{
			this.spawnedExplosion = true;
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Normal", false, -1, false, base.FindMustSpawnExplosionOnClients(this.savedDamagerObject));
		}
	}
}
