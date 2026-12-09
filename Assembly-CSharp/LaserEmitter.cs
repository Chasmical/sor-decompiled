using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class LaserEmitter : ObjectReal
{
	[SyncVar]
	public bool emittingLaser = true;

	public Laser laser;

	public LaserEmitter otherLaserEmitter;

	public LaserEmitter originalLaserEmitter;

	[SyncVar]
	public string securityType;

	[SyncVar]
	public bool isOtherEmitter;

	private int stepCount;

	[SyncVar]
	public NetworkInstanceId laserID;

	[SyncVar]
	public NetworkInstanceId otherLaserEmitterID;

	[SyncVar]
	public NetworkInstanceId originalLaserEmitterID;

	public Vector3 laserPosition;

	public Vector3 laserScale;

	private PlayfieldObject savedDamagerObject;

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
		base.NetworkdamageThreshold = 5;
		base.StartCoroutine(base.FindTraps());
		this.customShadow = true;
		this.customShadowLate = true;
		base.NetworkcantMakeFollowersAttack = true;
		this.electronic = true;
		base.NetworkfireProof = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkemittingLaser = true;
		this.laser = null;
		this.otherLaserEmitter = null;
		this.originalLaserEmitter = null;
		this.NetworksecurityType = string.Empty;
		this.NetworkisOtherEmitter = false;
		this.stepCount = 0;
		this.NetworklaserID = NetworkInstanceId.Invalid;
		this.NetworkotherLaserEmitterID = NetworkInstanceId.Invalid;
		this.NetworkoriginalLaserEmitterID = NetworkInstanceId.Invalid;
		this.savedDamagerObject = null;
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
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		bool canSetup = true;
		if (this.gc.serverPlayer && this.startingChunkReal != null && this.gc.levelTheme == 5 && this.extraVar == 1 && this.startingChunkReal.shape != 21)
		{
			base.RemoveMe();
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == this.startingChunk && agent.agentName == "Bouncer")
				{
					agent.DestroyMe();
				}
			}
			canSetup = false;
		}
		if (canSetup)
		{
			if (this.gc.serverPlayer)
			{
				if (!this.isOtherEmitter)
				{
					this.SetupLaserEmitter();
				}
				else if (this.gc.multiplayerMode)
				{
					this.NetworkotherLaserEmitterID = this.objectNetID;
					this.NetworkoriginalLaserEmitterID = this.originalLaserEmitter.GetComponent<NetworkIdentity>().netId;
					this.originalLaserEmitter.NetworkotherLaserEmitterID = this.otherLaserEmitterID;
					this.originalLaserEmitter.NetworkoriginalLaserEmitterID = this.originalLaserEmitterID;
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
				if (this.startingObjectSprite == string.Empty || this.startingObjectSprite == null)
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
		}
		else if (this.interactingAgent.inventory.HasItem("Wrench"))
		{
			if (!this.startedFlashing)
			{
				this.buttons.Add("UseWrenchToDeactivate");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount + ") -30");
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
		if (invItemName != null)
		{
			if (invItemName == "Wrench")
			{
				this.UseWrenchToDeactivate();
				base.StopInteraction();
			}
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
		}
		else
		{
			base.Networkfunctional = false;
			base.Networkinteractable = false;
			base.Networkhackable = false;
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToDeactivate");
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			base.Networkinteractable = false;
			base.Networkhackable = false;
			base.DestroyLightReal();
		}
		if (!this.isOtherEmitter)
		{
			this.LaserOff();
			this.otherLaserEmitter.Networkinteractable = false;
			this.otherLaserEmitter.Networkhackable = false;
		}
		else
		{
			this.originalLaserEmitter.LaserOff();
			this.originalLaserEmitter.Networkinteractable = false;
			this.originalLaserEmitter.Networkhackable = false;
		}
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
					if (this.gc.agentList[i].isPlayer == 0 && (this.gc.agentList[i].startingChunk == this.startingChunk || (this.gc.agentList[i].startingSector == this.startingSector && this.startingSector != 0)) && this.gc.agentList[i].ownerID == this.owner)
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
			if (this.extraVar == 1)
			{
				this.NetworksecurityType = "MetalDetector";
			}
			if (this.securityType == string.Empty || this.securityType == null)
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
				this.NetworksecurityType = list[global::UnityEngine.Random.Range(0, list.Count)];
			}
			this.otherLaserEmitter.NetworksecurityType = this.securityType;
			if (this.securityType == "Explosive")
			{
			}
			if (this.gc.serverPlayer)
			{
				this.LaserOn();
			}
		}
	}

	private IEnumerator SetupPosDelay()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		this.SetupPos();
		yield break;
	}

	public void SetupPos()
	{
		if (this.direction == "E")
		{
			this.tr.position = new Vector3(this.tr.position.x - 0.12f, this.tr.position.y, this.tr.position.z);
			base.SetObjectSprite("LaserEmitterE");
		}
		else if (this.direction == "W")
		{
			this.tr.position = new Vector3(this.tr.position.x + 0.12f, this.tr.position.y, this.tr.position.z);
			base.SetObjectSprite("LaserEmitterW");
		}
		else if (this.direction == "N")
		{
			this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y, this.tr.position.z);
			base.SetObjectSprite("LaserEmitterN");
		}
		else if (this.direction == "S")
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
			if (this.direction == "E")
			{
				zero = new Vector2(this.tr.position.x + (float)this.stepCount * 0.64f, this.tr.position.y);
			}
			else if (this.direction == "W")
			{
				zero = new Vector2(this.tr.position.x - (float)this.stepCount * 0.64f, this.tr.position.y);
			}
			else if (this.direction == "N")
			{
				zero = new Vector2(this.tr.position.x, this.tr.position.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (this.direction == "S")
			{
				zero = new Vector2(this.tr.position.x, this.tr.position.y - (float)this.stepCount * 0.64f);
			}
			GameObject gameObject = this.gc.tileInfo.IsOverlappingBlocker(zero);
			if (gameObject != null && this.gc.serverPlayer)
			{
				flag = true;
				Vector2 zero2 = Vector2.zero;
				GameObject gameObject2 = this.gr.objectPrefabDic["LaserEmitter"];
				if (this.direction == "E")
				{
					zero2 = new Vector2(this.tr.position.x + (float)(this.stepCount - 1) * 0.64f + 0.24f, this.tr.position.y);
				}
				else if (this.direction == "W")
				{
					zero2 = new Vector2(this.tr.position.x - (float)(this.stepCount - 1) * 0.64f - 0.24f, this.tr.position.y);
				}
				else if (this.direction == "N")
				{
					zero2 = new Vector2(this.tr.position.x, this.tr.position.y + (float)(this.stepCount - 1) * 0.64f + 0.08f);
				}
				else if (this.direction == "S")
				{
					zero2 = new Vector2(this.tr.position.x, this.tr.position.y - (float)(this.stepCount - 1) * 0.64f - 0.08f);
				}
				Vector3 vector = new Vector3(zero2.x, zero2.y, -0.7f);
				GameObject gameObject3;
				if (this.gc.objectPools)
				{
					gameObject3 = this.gc.poolsScene.SpawnObjectReal("LaserEmitter", gameObject2, vector);
				}
				else
				{
					gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject2, vector, Quaternion.Euler(0f, 0f, 0f));
				}
				ObjectReal component = gameObject3.GetComponent<ObjectReal>();
				gameObject3.name = "LaserEmitter (" + component.UID + ")";
				component.NetworkobjectName = "LaserEmitter";
				component.Networkowner = this.owner;
				component.NetworkstartingChunk = this.startingChunk;
				component.NetworkstartingPosition = component.transform.position;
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
				if (this.direction == "N")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero.x) / 2f, (this.tr.position.y + zero.y - 0.64f) / 2f, this.tr.position.z + 0.002f);
					this.laserScale = new Vector3(component.tr.localScale.x, Vector2.Distance(this.tr.position, zero2), component.tr.localScale.z);
				}
				if (this.direction == "S")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero.x) / 2f, (this.tr.position.y + zero.y + 0.64f) / 2f, this.tr.position.z - 0.001f);
					this.laserScale = new Vector3(component.tr.localScale.x, Vector2.Distance(this.tr.position, zero2), component.tr.localScale.z);
				}
				else if (this.direction == "E")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero2.x) / 2f, (this.tr.position.y + zero.y) / 2f, this.tr.position.z - 0.002f);
					this.laserScale = new Vector3(Vector2.Distance(this.tr.position, zero2), component.tr.localScale.y, component.tr.localScale.z);
				}
				else if (this.direction == "W")
				{
					this.laserPosition = new Vector3((this.tr.position.x + zero2.x) / 2f, (this.tr.position.y + zero.y) / 2f, this.tr.position.z - 0.002f);
					this.laserScale = new Vector3(Vector2.Distance(this.tr.position, zero2), component.tr.localScale.y, component.tr.localScale.z);
				}
				this.otherLaserEmitter = component.GetComponent<LaserEmitter>();
				this.otherLaserEmitter.originalLaserEmitter = this;
				this.otherLaserEmitter.NetworkisOtherEmitter = true;
				if (this.direction == "N")
				{
					this.otherLaserEmitter.Networkdirection = "S";
				}
				else if (this.direction == "S")
				{
					this.otherLaserEmitter.Networkdirection = "N";
				}
				else if (this.direction == "E")
				{
					this.otherLaserEmitter.Networkdirection = "W";
				}
				else if (this.direction == "W")
				{
					this.otherLaserEmitter.Networkdirection = "E";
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
				this.otherLaserEmitter.NetworkstartingBoxColliderSize = component2.size;
				this.otherLaserEmitter.NetworkstartingBoxColliderOffset = component2.offset;
				this.otherLaserEmitter.NetworkstartingSpriteBoxColliderSize = this.objectHitbox.size;
				this.otherLaserEmitter.NetworkstartingSpriteBoxColliderOffset = this.objectHitbox.offset;
			}
		}
	}

	public void ToggleLaser()
	{
		if (this.emittingLaser)
		{
			this.LaserOff();
		}
		else
		{
			this.LaserOn();
		}
	}

	public void LaserOn()
	{
		if (!this.isOtherEmitter && this.otherLaserEmitter != null)
		{
			this.NetworkemittingLaser = true;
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
			gameObject2.name = "Laser (" + component.UID + ")";
			component.NetworkobjectName = "Laser";
			component.Networkowner = this.owner;
			component.NetworkstartingChunk = this.startingChunk;
			component.NetworkstartingPosition = component.transform.position;
			this.gc.spawnerMain.SetLighting(component);
			component.transform.parent = this.gc.objectRealsNest.transform;
			component.tr.localScale = this.laserScale;
			this.laser = component.GetComponent<Laser>();
			this.laser.NetworklaserScale = this.laserScale;
			this.laser.laserEmitter = this;
			this.laser.laserEmitter2 = this.otherLaserEmitter;
			if (this.direction == "N" || this.direction == "S")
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
				this.laser.NetworklaserColor = Color.red;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 3;
				this.gc.spawnerMain.SpawnDanger(this.laser, "Major", "Varied");
			}
			else if (this.securityType == "Trap")
			{
				this.laser.NetworklaserColor = Color.blue;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 3;
				this.gc.spawnerMain.SpawnDanger(this.laser, "Major", "Varied");
			}
			else if (this.securityType == "Noise")
			{
				this.laser.NetworklaserColor = Color.yellow;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 6;
				this.gc.spawnerMain.SpawnDanger(this.laser, "Major", "Varied");
			}
			else if (this.securityType == "MetalDetector")
			{
				this.laser.NetworklaserColor = Color.blue;
				this.laser.SetColor();
				this.laser.GetComponent<GraphUpdateScene>().setTag = 0;
			}
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				if (this.gc.objectPools)
				{
					NetworkServer.Spawn(this.laser.gameObject, this.laser.gameObject.GetComponent<NetworkIdentity>().assetId);
				}
				else
				{
					NetworkServer.Spawn(this.laser.gameObject);
				}
			}
		}
	}

	public void LaserOff()
	{
		if (!this.isOtherEmitter && this.laser != null)
		{
			this.NetworkemittingLaser = false;
			if (this.otherLaserEmitter != null && this.otherLaserEmitter.gameObject != null)
			{
				this.otherLaserEmitter.NetworkemittingLaser = false;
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
						this.NetworkemittingLaser = false;
						this.otherLaserEmitter.NetworkemittingLaser = false;
						this.laser.DestroyMe();
						this.graphUpdateScene.Apply();
					}
					if (myAgent != null && (myAgent.inventory.HasWeapons() || (!myAgent.localPlayer && myAgent.isPlayer != 0) || thrownItem) && ((myAgent.ownerID != this.owner && myAgent.ownerID != 99) || myAgent.startingChunk != this.startingChunk) && (!(this.startingChunkRealDescription != "Arena") || !myAgent.enforcer || myAgent.isPlayer != 0) && !this.isOtherEmitter)
					{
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
						this.NetworkemittingLaser = false;
						this.otherLaserEmitter.NetworkemittingLaser = false;
						this.laser.DestroyMe();
						this.graphUpdateScene.Apply();
					}
					if (this.securityType == "Explosive" && !this.isOtherEmitter)
					{
						if (this.gc.serverPlayer)
						{
							this.otherLaserEmitter.DestroyMe();
						}
						this.DestroyMe();
					}
					else if (this.securityType == "Trap" && !this.isOtherEmitter)
					{
						base.TrapOperate(myAgent);
					}
					else if (this.securityType == "Noise" && !this.isOtherEmitter)
					{
						this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
						this.gc.spawnerMain.SpawnStateIndicator(this.otherLaserEmitter, "HighVolume");
						this.gc.spawnerMain.SpawnNoise(this.laser.tr.position, 4f, this, "Alarm", myAgent);
						if (myAgent != null)
						{
							this.gc.OwnCheck(myAgent, this.laser.gameObject, "Security", 0);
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
					}
				}
				else
				{
					this.NetworkemittingLaser = false;
					myAgent.objectMult.ObjectAction(this.objectNetID, "TripLaser");
				}
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.savedDamagerObject = damagerObject;
			this.DestroyMe();
		}
	}

	public override void DestroyMe()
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

	public override void DestroyMe3()
	{
		if (this.securityType == "Explosive" && this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Normal", false, -1, false, base.FindMustSpawnExplosionOnClients(this.savedDamagerObject));
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkemittingLaser
	{
		get
		{
			return this.emittingLaser;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.emittingLaser, 1048576U);
		}
	}

	public string NetworksecurityType
	{
		get
		{
			return this.securityType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.securityType, 2097152U);
		}
	}

	public bool NetworkisOtherEmitter
	{
		get
		{
			return this.isOtherEmitter;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.isOtherEmitter, 4194304U);
		}
	}

	public NetworkInstanceId NetworklaserID
	{
		get
		{
			return this.laserID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.laserID, 8388608U);
		}
	}

	public NetworkInstanceId NetworkotherLaserEmitterID
	{
		get
		{
			return this.otherLaserEmitterID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.otherLaserEmitterID, 16777216U);
		}
	}

	public NetworkInstanceId NetworkoriginalLaserEmitterID
	{
		get
		{
			return this.originalLaserEmitterID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.originalLaserEmitterID, 33554432U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.emittingLaser);
			writer.Write(this.securityType);
			writer.Write(this.isOtherEmitter);
			writer.Write(this.laserID);
			writer.Write(this.otherLaserEmitterID);
			writer.Write(this.originalLaserEmitterID);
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
			writer.Write(this.emittingLaser);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.securityType);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.isOtherEmitter);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.laserID);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.otherLaserEmitterID);
		}
		if ((base.syncVarDirtyBits & 33554432U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.originalLaserEmitterID);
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
			this.emittingLaser = reader.ReadBoolean();
			this.securityType = reader.ReadString();
			this.isOtherEmitter = reader.ReadBoolean();
			this.laserID = reader.ReadNetworkId();
			this.otherLaserEmitterID = reader.ReadNetworkId();
			this.originalLaserEmitterID = reader.ReadNetworkId();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.emittingLaser = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.securityType = reader.ReadString();
		}
		if ((num & 4194304) != 0)
		{
			this.isOtherEmitter = reader.ReadBoolean();
		}
		if ((num & 8388608) != 0)
		{
			this.laserID = reader.ReadNetworkId();
		}
		if ((num & 16777216) != 0)
		{
			this.otherLaserEmitterID = reader.ReadNetworkId();
		}
		if ((num & 33554432) != 0)
		{
			this.originalLaserEmitterID = reader.ReadNetworkId();
		}
	}
}
