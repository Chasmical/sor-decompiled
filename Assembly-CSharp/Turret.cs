using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Turret : ObjectReal
{
	public Agent opponent;

	public int stage;

	public float timeToNextStage;

	public float timeSinceLastBullet;

	public LayerMask myLayerMaskEfficient;

	public List<Agent> agentsWhoObjectHates = new List<Agent>();

	public List<Agent> agentsInView = new List<Agent>();

	public List<int> camerasViewing = new List<int>();

	public List<SecurityCam> camerasViewingReal = new List<SecurityCam>();

	private Movement movement;

	public bool superTurret;

	public string targets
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

	public float initialTurretRotation
	{
		get
		{
			return this.ora.objectFloat1;
		}
		set
		{
			this.ora.NetworkobjectFloat1 = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.interactable = false;
		this.attachedToWall = true;
		base.hackable = true;
		this.hazardType = "NoFlee";
		this.timeToNextStage = 3f;
		base.damageThreshold = 15;
		this.movement = base.GetComponent<Movement>();
		if (this.gc.levelType == "Tutorial")
		{
			this.spawnChanceSpecial = false;
		}
		else
		{
			this.spawnChanceSpecial = true;
		}
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.aimAtObject = true;
		this.attractAutoAim = true;
		this.hasUpdate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.opponent = null;
		this.stage = 0;
		this.timeSinceLastBullet = 0f;
		if (this.targets != string.Empty)
		{
			this.targets = string.Empty;
		}
		if (this.initialTurretRotation != 0f)
		{
			this.initialTurretRotation = 0f;
		}
		this.agentsWhoObjectHates.Clear();
		this.agentsInView.Clear();
		this.camerasViewing.Clear();
		this.camerasViewingReal.Clear();
		this.superTurret = false;
		base.StopAllCoroutines();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.movement = base.GetComponent<Movement>();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.serverPlayer)
		{
			this.targets = "NonOwners";
		}
		if ((!this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 9) || (this.gc.challenges.Contains("QuickGame") && this.gc.sessionDataBig.curLevelEndless > 6))
		{
			this.superTurret = true;
			base.damageThreshold = 30;
			base.ChangeSprite("Turret2");
			base.ChangeObjectRealName(this.gc.nameDB.GetName("Turret2", "Object"));
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		if ((tileData.dangerousToWalk || tileData.conveyorBelt || tileData.hole) && this.gc.serverPlayer)
		{
			base.RemoveMe();
			return;
		}
		base.StartCoroutine(base.SpawnObjectAgentAtStart());
		if (!this.gc.streamingWorld)
		{
			this.objectHitbox.offset = new Vector2(0.16f, 0f);
			this.objectHitbox.size = new Vector2(0.8f, 0.8f);
		}
		if (this.gc.serverPlayer)
		{
			string direction = base.direction;
			if (direction != null)
			{
				if (!(direction == "N"))
				{
					if (!(direction == "S"))
					{
						if (!(direction == "E"))
						{
							if (direction == "W")
							{
								this.tr.rotation = Quaternion.Euler(0f, 0f, 180f);
								this.tr.position = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y, this.tr.position.z);
							}
						}
						else
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
							this.tr.position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y, this.tr.position.z);
						}
					}
					else
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 270f);
						if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y - 0.16f)).wallMaterial != wallMaterialType.None)
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 315f);
							this.tr.position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y + 0.14f, this.tr.position.z);
						}
						else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y - 0.16f)).wallMaterial != wallMaterialType.None)
						{
							this.tr.rotation = Quaternion.Euler(0f, 0f, 225f);
							this.tr.position = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y + 0.14f, this.tr.position.z);
						}
						else
						{
							this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + 0.14f, this.tr.position.z);
						}
					}
				}
				else
				{
					this.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
					if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y - 0.16f)).wallMaterial != wallMaterialType.None)
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 45f);
						this.tr.position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y - 0.16f, this.tr.position.z);
					}
					else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y - 0.16f)).wallMaterial != wallMaterialType.None)
					{
						this.tr.rotation = Quaternion.Euler(0f, 0f, 135f);
						this.tr.position = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y - 0.16f, this.tr.position.z);
					}
					else
					{
						this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y - 0.16f, this.tr.position.z);
					}
				}
			}
			this.initialTurretRotation = this.tr.eulerAngles.z;
		}
		else
		{
			base.StartCoroutine(this.SetClientRotation());
		}
	}

	private IEnumerator SetClientRotation()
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
		this.tr.rotation = Quaternion.Euler(0f, 0f, this.initialTurretRotation);
		yield break;
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.MakeFunctional();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!this.tempNoOperating)
		{
			base.HackObject(agent);
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("TurretAttackOwners");
		if (this.targets == "Owners")
		{
			this.buttonsExtra.Add(" *");
		}
		else
		{
			this.buttonsExtra.Add(string.Empty);
		}
		this.buttons.Add("TurretAttackNonOwners");
		if (this.targets == "NonOwners")
		{
			this.buttonsExtra.Add(" *");
		}
		else
		{
			this.buttonsExtra.Add(string.Empty);
		}
		this.buttons.Add("TurretAttackEveryone");
		if (this.targets == "Everyone")
		{
			this.buttonsExtra.Add(" *");
		}
		else
		{
			this.buttonsExtra.Add(string.Empty);
		}
		if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
		{
			this.buttons.Add("HackExplode");
			this.buttonsExtra.Add(string.Empty);
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "TurretAttackEveryone")
			{
				this.targets = "Everyone";
				if (this.gc.serverPlayer)
				{
					this.SetTargetRelationships();
				}
				else
				{
					this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurretAttackEveryone");
				}
				base.RefreshButtons();
				return;
			}
			if (buttonText == "TurretAttackAllies")
			{
				this.targets = "Allies";
				if (this.gc.serverPlayer)
				{
					this.SetTargetRelationships();
				}
				else
				{
					this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurretAttackAllies");
				}
				base.RefreshButtons();
				return;
			}
			if (buttonText == "TurretAttackEnemies")
			{
				this.targets = "Enemies";
				if (this.gc.serverPlayer)
				{
					this.SetTargetRelationships();
				}
				else
				{
					this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurretAttackEnemies");
				}
				base.RefreshButtons();
				return;
			}
			if (buttonText == "TurretAttackOwners")
			{
				this.targets = "Owners";
				if (this.gc.serverPlayer)
				{
					this.SetTargetRelationships();
				}
				else
				{
					this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurretAttackOwners");
				}
				base.RefreshButtons();
				return;
			}
			if (buttonText == "TurretAttackNonOwners")
			{
				this.targets = "NonOwners";
				if (this.gc.serverPlayer)
				{
					this.SetTargetRelationships();
				}
				else
				{
					this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "TurretAttackNonOwners");
				}
				base.RefreshButtons();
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
			if (!(myAction == "TurretAttackEveryone"))
			{
				if (!(myAction == "TurretAttackAllies"))
				{
					if (!(myAction == "TurretAttackEnemies"))
					{
						if (!(myAction == "TurretAttackOwners"))
						{
							if (!(myAction == "TurretAttackNonOwners"))
							{
								if (myAction == "FireGun")
								{
									this.FireGun((int)extraFloat, extraObject.objectNetID);
								}
							}
							else
							{
								this.targets = "NonOwners";
								this.SetTargetRelationships();
							}
						}
						else
						{
							this.targets = "Owners";
							this.SetTargetRelationships();
						}
					}
					else
					{
						this.targets = "Enemies";
						this.SetTargetRelationships();
					}
				}
				else
				{
					this.targets = "Allies";
					this.SetTargetRelationships();
				}
			}
			else
			{
				this.targets = "Everyone";
				this.SetTargetRelationships();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void SetTargetRelationships()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.isOpponent(this.gc.agentList[i], false))
			{
				this.gc.agentList[i].relationships.SetRelHate(this.objectAgent, 0);
				this.gc.agentList[i].relationships.SetStrikes(this.objectAgent, 0);
				this.gc.agentList[i].relationships.SetRel(this.objectAgent, "Neutral");
				this.objectAgent.relationships.SetRel(this.gc.agentList[i], "Neutral");
			}
			else if (this.gc.agentList[i].ownerID == base.owner)
			{
				this.gc.agentList[i].relationships.SetRelHate(this.objectAgent, 0);
				this.gc.agentList[i].relationships.SetStrikes(this.objectAgent, 0);
				this.gc.agentList[i].relationships.SetRel(this.objectAgent, "Aligned");
				this.objectAgent.relationships.SetRel(this.gc.agentList[i], "Aligned");
			}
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

	public void SwitchOn()
	{
	}

	public void SwitchOff()
	{
	}

	public override void MakeFunctional()
	{
		base.MakeFunctional();
		if (!base.functional)
		{
			base.functional = true;
			this.SwitchOn();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			base.DestroyLightReal();
			this.SwitchOff();
		}
	}

	public bool HasLOSObject360(PlayfieldObject playfieldObject, float myDist)
	{
		Vector2 vector = playfieldObject.tr.position - this.tr.position;
		float num = Vector2.Angle(vector, this.tr.right);
		return !Physics2D.Linecast(this.tr.position, playfieldObject.tr.position, this.myLayerMaskEfficient);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public bool isOpponent(Agent myAgent, bool brainMustBeActive)
	{
		if ((!brainMustBeActive || myAgent.brain.active) && !myAgent.invisible && !myAgent.ghost && !myAgent.objectAgent && (myAgent.prisoner <= 0 || myAgent.ownerID != 0) && !myAgent.statusEffects.hasTrait("InvisibleToCameras"))
		{
			if (this.targets == "NonOwners")
			{
				if (myAgent.ownerID != base.owner || (myAgent.startingChunk != base.startingChunk && (base.startingSector == 0 || myAgent.startingSector != base.startingSector)))
				{
					return true;
				}
			}
			else if (this.targets == "Owners")
			{
				if (myAgent.ownerID == base.owner && (myAgent.startingChunk == base.startingChunk || (base.startingSector != 0 && myAgent.startingSector == base.startingSector)))
				{
					return true;
				}
			}
			else if (this.targets == "Everyone")
			{
				return true;
			}
		}
		return false;
	}

	public void FindOpponent()
	{
		if (base.functional && !base.destroyed)
		{
			this.agentsInView.Clear();
			this.opponent = null;
			for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
			{
				Agent agent = this.gc.activeBrainAgentList[i];
				bool flag = this.isOpponent(agent, true);
				if (flag && agent.curTileData.floorMaterial != floorMaterialType.None)
				{
					float num = Vector2.Distance(agent.curPosition, this.curPosition);
					if (num < 9f && this.HasLOSObject360(agent, num))
					{
						bool flag2 = false;
						for (int j = 0; j < this.camerasViewingReal.Count; j++)
						{
							if (this.camerasViewingReal[j].agentsInView.Contains(agent))
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							this.agentsInView.Add(agent);
						}
					}
				}
			}
		}
		this.opponent = null;
		Agent agent2 = null;
		float num2 = 100000f;
		for (int k = 0; k < this.agentsInView.Count; k++)
		{
			float num3 = Vector2.Distance(this.tr.position, this.agentsInView[k].tr.position);
			if (num3 < num2)
			{
				agent2 = this.agentsInView[k];
				num2 = num3;
			}
		}
		if (agent2 != null)
		{
			this.opponent = agent2;
		}
	}

	public void FireGun(int bulletNetID, NetworkInstanceId opponentID)
	{
		if (!base.functional)
		{
			return;
		}
		if (!this.gc.serverPlayer)
		{
			this.opponent = ClientScene.FindLocalObject(opponentID).GetComponent<Agent>();
		}
		if (this.opponent != null)
		{
			Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletStatus.Normal, this);
			bullet.movement.RotateToObjectOffsetTr(this.opponent.go);
			bullet.movement.MoveForwardTransform(0.48f);
			this.gc.audioHandler.Play(this, "MachineGunFire");
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer)
				{
					bullet.bulletNetID = global::UnityEngine.Random.Range(0, 10000);
					opponentID = this.opponent.objectNetID;
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "FireGun", (float)bulletNetID, opponentID);
				}
				else
				{
					bullet.bulletNetID = bulletNetID;
				}
			}
		}
	}

	public override void SimulateRb(bool isSimulated, bool changeStatus)
	{
		if (changeStatus)
		{
			this.simulatedRb = isSimulated;
		}
		if (this.activeObject && !this.destroying && !base.destroyed)
		{
			this.rb.simulated = true;
			this.objectSprite.rb.simulated = true;
		}
		else
		{
			this.rb.simulated = false;
			this.objectSprite.rb.simulated = false;
			this.rb.Sleep();
			this.objectSprite.rb.Sleep();
		}
	}

	public override void ObjectUpdate()
	{
		if (!base.destroyed && base.functional && this.activeObject && this.gc.serverPlayer)
		{
			if (this.camerasViewing.Count > 0)
			{
				this.FindOpponent();
			}
			else
			{
				this.agentsInView.Clear();
				this.opponent = null;
			}
			if (this.opponent != null)
			{
				this.timeSinceLastBullet -= Time.deltaTime;
				Vector3 vector = this.opponent.tr.position - this.tr.position;
				vector.Normalize();
				float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
				Quaternion quaternion = Quaternion.Euler(0f, 0f, num);
				this.tr.rotation = Quaternion.Slerp(this.tr.rotation, quaternion, Time.deltaTime * 15f);
				if (this.timeSinceLastBullet <= 0f)
				{
					if (this.superTurret)
					{
						this.timeSinceLastBullet = 0.2f;
					}
					else
					{
						this.timeSinceLastBullet = 0.3f;
					}
					this.FireGun(-1, NetworkInstanceId.Invalid);
					if (!this.agentsWhoObjectHates.Contains(this.opponent))
					{
						this.agentsWhoObjectHates.Add(this.opponent);
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							string rel = this.gc.agentList[i].relationships.GetRel(this.opponent);
							if (rel == "Aligned" || rel == "Loyal" || rel == "Submissive")
							{
								this.gc.agentList[i].relationships.AddRelHate(this.objectAgent, 5);
							}
						}
					}
				}
			}
		}
	}
}
