using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class FireHydrant : ObjectReal
{
	public float timeSinceLastBullet;

	public float timeSinceLastWaterSpewed;

	public float timeSinceLastPathChange;

	private string movementDirection;

	public bool agentsCanMove;

	private Vector3 originalPosition;

	private Vector2 myBlockerPos;

	private GameObject myBlocker;

	private bool foundWall;

	private int stepCount;

	public int state
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public Vector3 particleStoppingPointFireHydrant
	{
		get
		{
			return this.ora.vector2_1;
		}
		set
		{
			this.ora.Networkvector2_1 = value;
		}
	}

	public void SetVars()
	{
		base.damageThreshold = 30;
		base.interactable = true;
		this.hazardType = "NoFlee";
		base.fireProof = true;
		this.fireDoesntDamage = true;
		this.agentsCanMove = true;
		this.pickUppable = false;
		this.customShadow = true;
		this.aimAtObject = true;
		this.damageImmediateOnClient = true;
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
		this.needsParticleStoppingPoint = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.state != 0)
		{
			this.state = 0;
		}
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastPathChange = 0f;
		this.movementDirection = "";
		if (this.particleStoppingPointFireHydrant != Vector3.zero)
		{
			this.particleStoppingPointFireHydrant = Vector3.zero;
		}
		this.originalPosition = Vector3.zero;
		this.myBlockerPos = Vector2.zero;
		this.myBlocker = null;
		this.foundWall = false;
		this.stepCount = 0;
		base.StopAllCoroutines();
		this.dangerHelper.RevertAllVars();
		this.pathingHelper.RevertAllVars();
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.state != 0)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.intList[elementPosition] = this.state;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.state = worldData.intList[elementPosition];
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.dangerHelper.RecycleAwake();
		this.pathingHelper.RecycleAwake();
	}

	protected override void Start()
	{
		base.Start();
		this.originalPosition = this.tr.position;
		this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
	}

	public void SetupDangerStart()
	{
		float num = 0f;
		string direction = base.direction;
		if (direction != null)
		{
			uint num2 = <PrivateImplementationDetails>.ComputeStringHash(direction);
			if (num2 <= 1778557231U)
			{
				if (num2 <= 937851900U)
				{
					if (num2 != 702965234U)
					{
						if (num2 == 937851900U)
						{
							if (direction == "NE")
							{
								num = 315f;
							}
						}
					}
					else if (direction == "NW")
					{
						num = 45f;
					}
				}
				else if (num2 != 1543670565U)
				{
					if (num2 == 1778557231U)
					{
						if (direction == "SW")
						{
							num = 135f;
						}
					}
				}
				else if (direction == "SE")
				{
					num = 225f;
				}
			}
			else if (num2 <= 3406561745U)
			{
				if (num2 != 3222007936U)
				{
					if (num2 == 3406561745U)
					{
						if (direction == "N")
						{
							num = 0f;
						}
					}
				}
				else if (direction == "E")
				{
					num = 270f;
				}
			}
			else if (num2 != 3524005078U)
			{
				if (num2 == 3591115554U)
				{
					if (direction == "S")
					{
						num = 180f;
					}
				}
			}
			else if (direction == "W")
			{
				num = 90f;
			}
		}
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
		this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		this.StartSetupDanger();
	}

	public void StartSetupDanger()
	{
		Vector2 vector = Vector2.zero;
		this.stepCount = 0;
		this.foundWall = false;
		while (!this.foundWall && this.stepCount < 8)
		{
			this.stepCount++;
			Vector2 zero = Vector2.zero;
			if (base.direction == "E")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "NE")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.32f, this.originalPosition.y + (float)this.stepCount * 0.32f);
			}
			else if (base.direction == "N")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (base.direction == "NW")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.32f, this.originalPosition.y + (float)this.stepCount * 0.32f);
			}
			else if (base.direction == "W")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "SW")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.32f, this.originalPosition.y - (float)this.stepCount * 0.32f);
			}
			else if (base.direction == "S")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)this.stepCount * 0.64f);
			}
			else if (base.direction == "SE")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.32f, this.originalPosition.y - (float)this.stepCount * 0.32f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			if (this.myBlocker != null)
			{
				this.foundWall = true;
				this.myBlockerPos = this.myBlocker.transform.position;
			}
			vector = zero;
		}
		if (this.stepCount > 7)
		{
			this.stepCount = 7;
			this.myBlockerPos = vector;
		}
		try
		{
			this.SetupDanger();
		}
		catch
		{
			Debug.LogError("Couldn't set up danger: " + ((this != null) ? this.ToString() : null));
		}
	}

	public void SetupDanger()
	{
		if (this.myBlockerPos == Vector2.zero)
		{
			float num = 6f;
			this.pathingHelper.tr.localRotation = Quaternion.Euler(0f, 0f, 0f);
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num);
			if (base.direction == "S")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num / 2f + 0.5f);
			}
			else if (base.direction == "SE")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f - 1.28f, this.tr.position.y - num / 2f + 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			else if (base.direction == "E")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f - 0.5f, this.tr.position.y);
			}
			else if (base.direction == "NE")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f - 1.28f, this.tr.position.y + num / 2f - 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			else if (base.direction == "N")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num / 2f - 0.5f);
			}
			else if (base.direction == "NW")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num / 2f + 1.28f, this.tr.position.y + num / 2f - 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			else if (base.direction == "W")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num / 2f + 0.5f, this.tr.position.y);
			}
			else if (base.direction == "SW")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num / 2f + 1.28f, this.tr.position.y - num / 2f + 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			this.pathingHelper.GetComponent<GraphUpdateScene>().penaltyDelta = 1000;
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			this.ChangePathing();
			return;
		}
		if (base.direction == "NW" || base.direction == "NE" || base.direction == "SW" || base.direction == "SE")
		{
			this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlockerPos), Vector2.Distance(this.tr.position, this.myBlockerPos));
			float num2 = 0f;
			float num3 = 0f;
			this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlockerPos.x) / 2f + num2, (this.tr.position.y + this.myBlockerPos.y) / 2f + num3);
		}
		else
		{
			this.pathingHelper.tr.localRotation = Quaternion.Euler(0f, 0f, 0f);
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, Vector2.Distance(this.tr.position, this.myBlockerPos) + 0.5f);
			this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlockerPos.x) / 2f, (this.tr.position.y + this.myBlockerPos.y) / 2f - 0.25f);
		}
		this.pathingHelper.GetComponent<GraphUpdateScene>().penaltyDelta = 1000;
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		this.ChangePathing();
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.StartSpewing();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowObjectButtons();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.statusEffects.hasSpecialAbility("WaterCannon"))
		{
			this.buttons.Add("RefillWaterCannon");
			return;
		}
		this.interactingAgent.SayDialogue("CantUseFireHydrant");
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null && buttonText == "RefillWaterCannon")
		{
			this.RefillWaterCannon();
			base.StopInteraction();
			return;
		}
		base.StopInteraction();
	}

	public void RefillWaterCannon()
	{
		if (this.interactingAgent.inventory.equippedSpecialAbility != null && this.interactingAgent.inventory.equippedSpecialAbility.invItemName == "WaterCannon")
		{
			InvItem equippedSpecialAbility = this.interactingAgent.inventory.equippedSpecialAbility;
			if (equippedSpecialAbility.invItemCount == equippedSpecialAbility.initCount)
			{
				this.interactingAgent.SayDialogue("AmmoDispenserFull");
				return;
			}
			this.gc.audioHandler.Play(this, "RefillWaterCannon");
			equippedSpecialAbility.invItemCount = equippedSpecialAbility.initCount;
		}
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

	public string GetDamageDir(PlayfieldObject damagerObject)
	{
		string text = "S";
		if (damagerObject.playfieldObjectType == "Bullet")
		{
			float num = damagerObject.tr.eulerAngles.z;
			if (num < 22.5f || num >= 337.5f)
			{
				text = "S";
			}
			else if (num >= 22.5f && num < 67.5f)
			{
				text = "SE";
			}
			else if (num >= 67.5f && num < 112.5f)
			{
				text = "E";
			}
			else if (num >= 112.5f && num < 157.5f)
			{
				text = "NE";
			}
			else if (num >= 157.5f && num < 202.5f)
			{
				text = "N";
			}
			else if (num >= 202.5f && num < 247.5f)
			{
				text = "NW";
			}
			else if (num >= 247.5f && num < 292.5f)
			{
				text = "W";
			}
			else if (num >= 292.5f && num < 337.5f)
			{
				text = "SW";
			}
		}
		else if (damagerObject.playfieldObjectType == "Melee")
		{
			float num = ((Melee)damagerObject).meleeContainerTr.eulerAngles.z;
			if (num < 22.5f || num >= 337.5f)
			{
				text = "W";
			}
			else if (num >= 22.5f && num < 67.5f)
			{
				text = "SW";
			}
			else if (num >= 67.5f && num < 112.5f)
			{
				text = "S";
			}
			else if (num >= 112.5f && num < 157.5f)
			{
				text = "SE";
			}
			else if (num >= 157.5f && num < 202.5f)
			{
				text = "E";
			}
			else if (num >= 202.5f && num < 247.5f)
			{
				text = "NE";
			}
			else if (num >= 247.5f && num < 292.5f)
			{
				text = "N";
			}
			else if (num >= 292.5f && num < 337.5f)
			{
				text = "NW";
			}
		}
		else if (damagerObject.playfieldObjectType == "Item")
		{
			float num = ((Item)damagerObject).tr.eulerAngles.z;
			if (num < 22.5f || num >= 337.5f)
			{
				text = "S";
			}
			else if (num >= 22.5f && num < 67.5f)
			{
				text = "SE";
			}
			else if (num >= 67.5f && num < 112.5f)
			{
				text = "E";
			}
			else if (num >= 112.5f && num < 157.5f)
			{
				text = "NE";
			}
			else if (num >= 157.5f && num < 202.5f)
			{
				text = "N";
			}
			else if (num >= 202.5f && num < 247.5f)
			{
				text = "NW";
			}
			else if (num >= 247.5f && num < 292.5f)
			{
				text = "W";
			}
			else if (num >= 292.5f && num < 337.5f)
			{
				text = "SW";
			}
		}
		return text;
	}

	public string FindSprayDir(PlayfieldObject damagerObject)
	{
		string text = this.GetDamageDir(damagerObject);
		if (text == "N")
		{
			text = "S";
		}
		else if (text == "NE")
		{
			text = "SW";
		}
		else if (text == "E")
		{
			text = "W";
		}
		else if (text == "SE")
		{
			text = "NW";
		}
		else if (text == "S")
		{
			text = "N";
		}
		else if (text == "SW")
		{
			text = "NE";
		}
		else if (text == "W")
		{
			text = "E";
		}
		else if (text == "NW")
		{
			text = "SE";
		}
		if (this.gc.multiplayerMode && !this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "BreakHydrant", text);
		}
		return text;
	}

	public void BreakHydrant()
	{
		this.state = 1;
		this.gc.audioHandler.Play(this, "FireHydrantBreak");
		if (this.gc.serverPlayer)
		{
			this.SetupDangerStart();
		}
		base.StartCoroutine(this.SetupBrokenFireHydrant());
		this.tempCanOwnCheck = true;
		this.gc.spawnerMain.SpawnNoise(this.tr.position, 2f, null, null, this.lastHitByAgent);
		if (this.lastHitByAgent != null && this.gc.serverPlayer)
		{
			this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 1);
		}
		this.tempCanOwnCheck = false;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
			return;
		}
		if (this.state == 0 && damageAmount > 0f)
		{
			bool flag = true;
			if (this.lastHitByAgent != null)
			{
				if (this.lastHitByAgent.localPlayer || (this.gc.serverPlayer && this.lastHitByAgent.isPlayer == 0) || (base.FindMustSpawnExplosionOnClients(damagerObject) && damagerObject.playfieldObjectType == "Item"))
				{
					base.direction = this.FindSprayDir(damagerObject);
				}
				else
				{
					flag = false;
				}
			}
			if (flag)
			{
				this.BreakHydrant();
			}
		}
	}

	private IEnumerator SetupBrokenFireHydrant()
	{
		yield return null;
		base.damageThreshold = 30;
		yield break;
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			this.gc.audioHandler.Fade(this, "WaterFire");
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			this.ChangePathing();
			if (this.gc.serverPlayer && !this.spawnedExplosion)
			{
				this.spawnedExplosion = true;
				this.gc.spawnerMain.SpawnExplosion(damagerObject, this.tr.position, "Water", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
			}
			base.DestroyMe(damagerObject);
		}
	}

	private void UpdateDanger()
	{
		this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 100000;
		base.StartCoroutine(this.gc.spawnerMain.UpdateDangerAfterLoad(this.dangerHelper.danger));
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null && myAction == "BreakHydrant")
		{
			base.direction = extraString;
			this.BreakHydrant();
		}
		this.noMoreObjectActions = false;
	}

	public IEnumerator StartedWater(Bullet myBullet)
	{
		this.timeSinceLastWaterSpewed = 0f;
		yield return new WaitForSeconds(0.15f);
		if (this.timeSinceLastWaterSpewed > 0.1f)
		{
			this.gc.audioHandler.Fade(this, "WaterFire");
		}
		yield break;
	}

	public void StartSpewing()
	{
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastPathChange = 0f;
		if (this.gc.serverPlayer)
		{
			this.state = 1;
		}
		if (this.gc.serverPlayer)
		{
			List<GameObject> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				GameObject gameObject = colliderList[i];
				if (gameObject != null && gameObject.CompareTag("AgentSprite"))
				{
					gameObject.GetComponent<ObjectSprite>().agent.pathfindingAI.rePath = true;
				}
			}
		}
	}

	public void ToggleFunctional()
	{
		if (base.functional)
		{
			this.MakeNonFunctional(null);
			return;
		}
		this.MakeFunctional();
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
			this.SwitchOff();
		}
	}

	public void SwitchOff()
	{
		this.gc.audioHandler.Fade(this, "WaterFire");
		if (this.gc.serverPlayer && this.dangerHelper.danger != null)
		{
			List<GameObject> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				GameObject gameObject = colliderList[i];
				if (gameObject != null && gameObject.CompareTag("AgentSprite"))
				{
					Agent agent = gameObject.GetComponent<ObjectSprite>().agent;
					agent.SetTempDontMove(false);
					agent.SetTempRun(false, 0f);
				}
			}
			this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
			this.dangerHelper.danger.GetComponent<GraphUpdateScene>().Apply();
			this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
			this.dangerHelper.danger.DestroyMe(false);
		}
	}

	public void SwitchOn()
	{
		this.SetupDangerStart();
	}

	public override void ObjectUpdate()
	{
		if (!base.destroyed && !this.destroying && base.functional && this.state == 1)
		{
			this.timeSinceLastBullet -= Time.deltaTime;
			this.timeSinceLastPathChange -= Time.deltaTime;
			if (this.timeSinceLastBullet <= 0f && this.activeObject)
			{
				this.timeSinceLastBullet = 0.05f;
				Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletStatus.Water, this);
				float num = 0f;
				string direction = base.direction;
				if (direction != null)
				{
					uint num2 = <PrivateImplementationDetails>.ComputeStringHash(direction);
					if (num2 <= 1778557231U)
					{
						if (num2 <= 937851900U)
						{
							if (num2 != 702965234U)
							{
								if (num2 == 937851900U)
								{
									if (direction == "NE")
									{
										num = 315f;
									}
								}
							}
							else if (direction == "NW")
							{
								num = 45f;
							}
						}
						else if (num2 != 1543670565U)
						{
							if (num2 == 1778557231U)
							{
								if (direction == "SW")
								{
									num = 135f;
								}
							}
						}
						else if (direction == "SE")
						{
							num = 225f;
						}
					}
					else if (num2 <= 3406561745U)
					{
						if (num2 != 3222007936U)
						{
							if (num2 == 3406561745U)
							{
								if (direction == "N")
								{
									num = 0f;
								}
							}
						}
						else if (direction == "E")
						{
							num = 270f;
						}
					}
					else if (num2 != 3524005078U)
					{
						if (num2 == 3591115554U)
						{
							if (direction == "S")
							{
								num = 180f;
							}
						}
					}
					else if (direction == "W")
					{
						num = 90f;
					}
				}
				bullet.tr.rotation = Quaternion.Euler(0f, 0f, num);
				bullet.movement.MoveForwardTransform(0.16f);
				this.gc.audioHandler.Play(this, "WaterFire");
				base.StartCoroutine(this.StartedWater(bullet));
			}
			if (this.gc.serverPlayer && this.timeSinceLastPathChange <= 0f)
			{
				this.timeSinceLastPathChange = 0.2f;
			}
		}
	}
}
