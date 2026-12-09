using System;
using UnityEngine;

public class Refrigerator : ObjectReal
{
	private float timeRunning;

	private Agent myCauserAgent;

	public Collider2D movingObjectItemCollider;

	public Rigidbody2D movingObjectItemColliderRb;

	public bool running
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
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.chestMoneyTier = 2;
		this.chestReal = true;
		base.noLight = true;
		this.shiftAmountN = 0.36f;
		this.shiftAmountEW = 0.2f;
		base.damageThreshold = 30;
		this.chestType = "Steal";
		base.hackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.interactable = false;
		}
		this.itemObjectStatusEffect = "Frozen";
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.running)
		{
			this.running = false;
		}
		this.timeRunning = 0f;
		this.myCauserAgent = null;
		this.movingObject = false;
		this.damageOnTouch = false;
		this.go.isStatic = true;
		this.objectCollider.isTrigger = false;
		this.go.layer = 21;
		this.noBrokenSprite = false;
		this.running = false;
		this.collidersDontDisappear = false;
		this.objectSprite.rb.simulated = true;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.movingObjectItemCollider = this.tr.Find("MovingObjectItemCollider").GetComponent<BoxCollider2D>();
		this.movingObjectItemColliderRb = this.movingObjectItemCollider.GetComponent<Rigidbody2D>();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	protected override void Start()
	{
		base.Start();
		if (this.running)
		{
			this.RefrigeratorRunClients();
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowChest();
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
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
		this.buttons.Add("RefrigeratorRun");
		if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
		{
			this.buttons.Add("HackExplode");
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null && buttonText == "RefrigeratorRun")
		{
			this.gc.audioHandler.Play(this.interactingAgent, "Success");
			this.RefrigeratorRun(this.interactingAgent);
			base.StopInteraction();
			return;
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "RefrigeratorRun"))
			{
				if (myAction == "RefrigeratorRunClients")
				{
					this.RefrigeratorRunClients();
				}
			}
			else
			{
				this.RefrigeratorRun(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void RefrigeratorRun(Agent causerAgent)
	{
		if (base.functional)
		{
			if (causerAgent.localPlayer)
			{
				this.gc.unlocks.DoUnlockEarly("RefrigeratorRun", "Extra");
			}
			if (this.gc.serverPlayer)
			{
				this.myCauserAgent = causerAgent;
				base.interactable = false;
				base.hackable = false;
				base.hazardDamage = 5;
				base.damageThreshold = 30;
				this.movingObject = true;
				this.damageOnTouch = true;
				this.go.isStatic = false;
				this.objectCollider.enabled = true;
				this.objectCollider.isTrigger = true;
				this.go.layer = 23;
				this.noBrokenSprite = true;
				this.running = true;
				this.collidersDontDisappear = true;
				causerAgent.objectMult.ObjectAction(this.objectNetID, "RefrigeratorRunClients");
				return;
			}
			base.interactable = false;
			base.hackable = false;
			causerAgent.objectMult.ObjectAction(this.objectNetID, "RefrigeratorRun");
		}
	}

	public void RefrigeratorRunClients()
	{
		base.interactable = false;
		base.hackable = false;
		base.hazardDamage = 5;
		base.damageThreshold = 30;
		this.movingObject = true;
		this.damageOnTouch = true;
		this.go.isStatic = false;
		this.objectCollider.enabled = true;
		this.objectCollider.isTrigger = true;
		this.go.layer = 23;
		this.noBrokenSprite = true;
		this.running = true;
		this.collidersDontDisappear = true;
		this.SimulateRb(true, true);
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (this.movingObject)
		{
			this.MyCollision(collidingObject);
		}
	}

	public override void ObjectCollideWall(GameObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideWall(collidingObject, isTrigger);
		if (this.movingObject)
		{
			TileData tileData = this.gc.tileInfo.GetTileData(collidingObject.transform.position);
			if (tileData.wallMaterial == wallMaterialType.Normal || tileData.wallMaterial == wallMaterialType.Wood)
			{
				this.gc.tileInfo.DestroyWallTileAtPosition(collidingObject.transform.position.x, collidingObject.transform.position.y, true, null);
				this.gc.audioHandler.Play(this, "WallDestroy");
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 2f, this, "Normal", null);
				return;
			}
			this.MyCollision(null);
		}
	}

	public void MyCollision(PlayfieldObject collidingObject)
	{
		if (collidingObject == null)
		{
			if (this.timeRunning > 0.1f)
			{
				this.running = false;
				base.DestroyMeGeneric(this, this.myCauserAgent);
				return;
			}
		}
		else if (collidingObject.CompareTag("ObjectReal"))
		{
			bool flag = true;
			ObjectReal objectReal = (ObjectReal)collidingObject;
			if (!this.gc.serverPlayer)
			{
				return;
			}
			if (!objectReal.notRealObject && this.timeRunning > 0.1f)
			{
				if (objectReal.OnFloor)
				{
					objectReal.ObjectCollide(this, false);
					return;
				}
				if (objectReal.cantBeDestroyed)
				{
					flag = false;
				}
				else if (objectReal.damageThreshold >= 30 && !objectReal.damageAccumulates && collidingObject.objectName != "Window")
				{
					flag = false;
				}
				if (flag)
				{
					objectReal.DestroyMeGeneric(this, null);
					return;
				}
				this.running = false;
				base.DestroyMeGeneric(this, this.myCauserAgent);
				return;
			}
		}
		else if (collidingObject.CompareTag("Item"))
		{
			Item item = (Item)collidingObject;
			if (!this.gc.serverPlayer)
			{
				return;
			}
			item.Damage(this);
			if (item.invItem.reactOnTouch)
			{
				item.TouchMe(this, "Object");
			}
			item.movement.KnockBack(base.gameObject, 200f, this);
			this.gc.audioHandler.Play(item, "BulletHitWall");
			return;
		}
		else if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (agent.oma.mindControlled)
			{
				if (agent.mindControlAgent != null && !agent.mindControlAgent.localPlayer)
				{
					return;
				}
			}
			else
			{
				if (this.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !agent.localPlayer)
				{
					return;
				}
			}
			if (this.gc.recentlyHitAgents.Contains(agent))
			{
				return;
			}
			if (!agent.objectAgent && !agent.disappeared && !agent.ghost && !agent.hologram)
			{
				if (!this.gc.serverPlayer && agent.oma.mindControlled)
				{
					agent.justHitByAgentClientMindControl = this.gc.playerAgent;
				}
				agent.Damage(this);
				agent.movement.KnockBack(base.gameObject, 200f, this);
				this.gc.audioHandler.Play(agent, "MeleeHitAgentLarge");
				this.gc.StartCoroutine(this.gc.RecentlyHitAgent(agent, 0.1f));
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe()
	{
		if (!this.destroying)
		{
			base.DestroyMe();
			this.SimulateRb(false, true);
		}
	}

	public override void SimulateRb(bool isSimulated, bool changeStatus)
	{
		if (changeStatus)
		{
			this.simulatedRb = isSimulated;
		}
		this.movingObjectItemColliderRb.simulated = isSimulated;
		if (!isSimulated)
		{
			this.rb.Sleep();
			this.movingObjectItemColliderRb.Sleep();
		}
		if (this.activeObject && !this.destroying && !base.destroyed)
		{
			if (this.rb != null)
			{
				this.rb.simulated = true;
			}
			this.objectSprite.rb.simulated = true;
			return;
		}
		this.rb.simulated = false;
		this.objectSprite.rb.simulated = false;
		this.objectSprite.rb.Sleep();
	}

	public override void ObjectUpdate()
	{
		if (this.running && !base.destroyed)
		{
			Vector2 vector = new Vector2(0f, 0f);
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
								vector -= Vector2.right;
							}
						}
						else
						{
							vector += Vector2.right;
						}
					}
					else
					{
						vector -= Vector2.up;
					}
				}
				else
				{
					vector += Vector2.up;
				}
			}
			this.tr.Translate(vector * Time.deltaTime * 6f);
			this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
			this.timeRunning += Time.deltaTime;
		}
	}
}
