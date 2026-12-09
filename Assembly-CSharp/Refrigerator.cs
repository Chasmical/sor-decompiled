using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Refrigerator : ObjectReal
{
	[SyncVar]
	private bool running;

	private float timeRunning;

	private Agent myCauserAgent;

	public static List<Agent> recentlyHitAgents;

	public Collider2D movingObjectItemCollider;

	public Rigidbody2D movingObjectItemColliderRb;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.chestMoneyTier = 1;
		this.chestReal = true;
		base.NetworknoLight = true;
		this.shiftAmountN = 0.36f;
		this.shiftAmountEW = 0.2f;
		base.NetworkdamageThreshold = 30;
		this.chestType = "Steal";
		base.Networkhackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.Networkinteractable = false;
		}
		this.itemObjectStatusEffect = "Frozen";
		Refrigerator.recentlyHitAgents = new List<Agent>();
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkrunning = false;
		this.timeRunning = 0f;
		this.myCauserAgent = null;
		this.movingObject = false;
		this.damageOnTouch = false;
		this.go.isStatic = true;
		this.objectCollider.isTrigger = false;
		this.go.layer = 21;
		this.noBrokenSprite = false;
		this.Networkrunning = false;
		this.collidersDontDisappear = false;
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
		if (!base.isBroken())
		{
			base.HackObject(agent);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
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
		if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
		{
			this.buttons.Add("HackExplode");
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "RefrigeratorRun")
			{
				this.RefrigeratorRun(this.interactingAgent);
				base.StopInteraction();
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
		if (causerAgent.localPlayer)
		{
			this.gc.unlocks.DoUnlockEarly("RefrigeratorRun", "Extra");
		}
		if (this.gc.serverPlayer)
		{
			this.myCauserAgent = causerAgent;
			base.Networkinteractable = false;
			base.Networkhackable = false;
			base.NetworkhazardDamage = 5;
			base.NetworkdamageThreshold = 30;
			this.movingObject = true;
			this.damageOnTouch = true;
			this.go.isStatic = false;
			this.objectCollider.isTrigger = true;
			this.go.layer = 23;
			this.noBrokenSprite = true;
			this.Networkrunning = true;
			this.collidersDontDisappear = true;
			causerAgent.objectMult.ObjectAction(this.objectNetID, "RefrigeratorRunClients");
		}
		else
		{
			base.Networkinteractable = false;
			base.Networkhackable = false;
			causerAgent.objectMult.ObjectAction(this.objectNetID, "RefrigeratorRun");
		}
	}

	public void RefrigeratorRunClients()
	{
		base.Networkinteractable = false;
		base.Networkhackable = false;
		base.NetworkhazardDamage = 5;
		base.NetworkdamageThreshold = 30;
		this.movingObject = true;
		this.damageOnTouch = true;
		this.go.isStatic = false;
		this.objectCollider.isTrigger = true;
		this.go.layer = 23;
		this.noBrokenSprite = true;
		this.Networkrunning = true;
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
			}
			else
			{
				this.MyCollision(null);
			}
		}
	}

	public void MyCollision(PlayfieldObject collidingObject)
	{
		if (collidingObject == null)
		{
			if (this.timeRunning > 0.1f)
			{
				this.Networkrunning = false;
				base.DestroyMeGeneric(this, this.myCauserAgent);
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
				}
				else
				{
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
					}
					else
					{
						this.Networkrunning = false;
						base.DestroyMeGeneric(this, this.myCauserAgent);
					}
				}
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
			item.movement.KnockBack(base.gameObject, 200f, this);
			this.gc.audioHandler.Play(item, "BulletHitWall");
		}
		else if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (this.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
			{
				return;
			}
			if (!this.gc.serverPlayer && !agent.localPlayer)
			{
				return;
			}
			if (Refrigerator.recentlyHitAgents.Contains(agent))
			{
				return;
			}
			if (!agent.objectAgent && !agent.disappeared && !agent.ghost && !agent.hologram)
			{
				agent.Damage(this);
				agent.movement.KnockBack(base.gameObject, 200f, this);
				this.gc.audioHandler.Play(agent, "MeleeHitAgentLarge");
				base.StartCoroutine(this.RecentlyHit(agent));
			}
		}
	}

	private IEnumerator RecentlyHit(Agent myAgent)
	{
		Refrigerator.recentlyHitAgents.Add(myAgent);
		yield return new WaitForSeconds(0.1f);
		Refrigerator.recentlyHitAgents.Remove(myAgent);
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe()
	{
		base.DestroyMe();
		this.SimulateRb(false, true);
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
		if (this.activeObject && !this.destroying && !this.destroyed)
		{
			if (this.rb != null)
			{
				this.rb.simulated = true;
			}
			this.objectSprite.rb.simulated = true;
		}
		else
		{
			this.rb.simulated = false;
			this.objectSprite.rb.simulated = false;
			this.objectSprite.rb.Sleep();
		}
	}

	public override void ObjectUpdate()
	{
		if (this.running && !this.destroyed)
		{
			Vector2 vector = new Vector2(0f, 0f);
			string direction = this.direction;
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

	private void UNetVersion()
	{
	}

	public bool Networkrunning
	{
		get
		{
			return this.running;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.running, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.running);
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
			writer.Write(this.running);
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
			this.running = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.running = reader.ReadBoolean();
		}
	}
}
