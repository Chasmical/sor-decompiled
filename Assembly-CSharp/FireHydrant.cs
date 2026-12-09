using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class FireHydrant : ObjectReal
{
	[SyncVar]
	public int state;

	[SyncVar]
	public Vector3 particleStoppingPointFireHydrant;

	public float timeSinceLastBullet;

	public float timeSinceLastWaterSpewed;

	public float timeSinceLastPathChange;

	private string movementDirection;

	public bool agentsCanMove;

	private Vector3 originalPosition;

	private GameObject myBlocker;

	private bool foundWall;

	private int stepCount;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 30;
		if (this.gc.releaseReady)
		{
			base.Networkinteractable = true;
		}
		this.hazardType = "NoFlee";
		base.NetworkfireProof = true;
		this.fireDoesntDamage = true;
		this.agentsCanMove = true;
		this.pickUppable = false;
		this.customShadow = true;
		this.aimAtObject = true;
		this.damageImmediateOnClient = true;
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkstate = 0;
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastPathChange = 0f;
		this.movementDirection = string.Empty;
		this.originalPosition = Vector3.zero;
		this.myBlocker = null;
		this.foundWall = false;
		this.stepCount = 0;
		base.StopAllCoroutines();
		this.dangerHelper.RevertAllVars();
		this.pathingHelper.RevertAllVars();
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
		string direction = this.direction;
		switch (direction)
		{
		case "N":
			num = 0f;
			break;
		case "NW":
			num = 45f;
			break;
		case "W":
			num = 90f;
			break;
		case "SW":
			num = 135f;
			break;
		case "S":
			num = 180f;
			break;
		case "SE":
			num = 225f;
			break;
		case "E":
			num = 270f;
			break;
		case "NE":
			num = 315f;
			break;
		}
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
		this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		while (!this.foundWall)
		{
			if (this.stepCount >= 8)
			{
				break;
			}
			this.stepCount++;
			Vector2 zero = Vector2.zero;
			if (this.direction == "E")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (this.direction == "NE")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.32f, this.originalPosition.y + (float)this.stepCount * 0.32f);
			}
			else if (this.direction == "N")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (this.direction == "NW")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.32f, this.originalPosition.y + (float)this.stepCount * 0.32f);
			}
			else if (this.direction == "W")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (this.direction == "SW")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.32f, this.originalPosition.y - (float)this.stepCount * 0.32f);
			}
			else if (this.direction == "S")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)this.stepCount * 0.64f);
			}
			else if (this.direction == "SE")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.32f, this.originalPosition.y - (float)this.stepCount * 0.32f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			if (this.myBlocker != null)
			{
				this.foundWall = true;
			}
		}
		try
		{
			this.SetupDanger();
		}
		catch
		{
			Debug.LogError("Couldn't set up danger: " + this);
		}
	}

	public void SetupDanger()
	{
		if (this.myBlocker == null)
		{
			float num = 6f;
			this.pathingHelper.tr.localRotation = Quaternion.Euler(0f, 0f, 0f);
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num);
			if (this.direction == "S")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num / 2f + 0.5f);
			}
			else if (this.direction == "SE")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f - 1.28f, this.tr.position.y - num / 2f + 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			else if (this.direction == "E")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f - 0.5f, this.tr.position.y);
			}
			else if (this.direction == "NE")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f - 1.28f, this.tr.position.y + num / 2f - 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			else if (this.direction == "N")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num / 2f - 0.5f);
			}
			else if (this.direction == "NW")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num / 2f + 1.28f, this.tr.position.y + num / 2f - 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			else if (this.direction == "W")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num / 2f + 0.5f, this.tr.position.y);
			}
			else if (this.direction == "SW")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num / 2f + 1.28f, this.tr.position.y - num / 2f + 1.28f);
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(num - 1f, num - 1f);
			}
			this.pathingHelper.GetComponent<GraphUpdateScene>().penaltyDelta = 1000;
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			this.ChangePathing();
		}
		else
		{
			if (this.direction == "NW" || this.direction == "NE" || this.direction == "SW" || this.direction == "SE")
			{
				this.pathingHelper.tr.rotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position), Vector2.Distance(this.tr.position, this.myBlocker.transform.position));
				float num2 = 0f;
				float num3 = 0f;
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f + num2, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f + num3);
			}
			else
			{
				this.pathingHelper.tr.localRotation = Quaternion.Euler(0f, 0f, 0f);
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position) + 0.5f);
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f - 0.25f);
			}
			this.pathingHelper.GetComponent<GraphUpdateScene>().penaltyDelta = 1000;
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			this.ChangePathing();
		}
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
		}
		else
		{
			this.interactingAgent.SayDialogue("CantUseFireHydrant");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "RefillWaterCannon")
			{
				this.RefillWaterCannon();
				base.StopInteraction();
				return;
			}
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
			}
			else
			{
				this.gc.audioHandler.Play(this, "FillWaterCannon");
				equippedSpecialAbility.invItemCount = equippedSpecialAbility.initCount;
			}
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
			Melee melee = (Melee)damagerObject;
			float num = melee.meleeContainerTr.eulerAngles.z;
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
			Item item = (Item)damagerObject;
			float num = item.tr.eulerAngles.z;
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
		this.Networkstate = 1;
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (this.state == 0 && damageAmount > 0f)
		{
			bool flag = true;
			if (this.lastHitByAgent != null)
			{
				if (this.lastHitByAgent.localPlayer || (this.gc.serverPlayer && this.lastHitByAgent.isPlayer == 0) || (base.FindMustSpawnExplosionOnClients(damagerObject) && damagerObject.playfieldObjectType == "Item"))
				{
					base.Networkdirection = this.FindSprayDir(damagerObject);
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
		base.NetworkdamageThreshold = 30;
		yield break;
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.gc.audioHandler.Fade(this, "WaterFire");
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		this.ChangePathing();
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnExplosion(damagerObject, this.tr.position, "Water", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
		}
		base.DestroyMe(damagerObject);
	}

	private void UpdateDanger()
	{
		this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 100000;
		base.StartCoroutine(this.gc.spawnerMain.UpdateDangerAfterLoad(this.dangerHelper.danger));
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "BreakHydrant")
			{
				base.Networkdirection = extraString;
				this.BreakHydrant();
			}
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
			this.Networkstate = 1;
		}
		if (this.gc.serverPlayer)
		{
			List<Collider2D> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				Collider2D collider2D = colliderList[i];
				if (collider2D != null && collider2D.CompareTag("AgentSprite"))
				{
					Agent agent = collider2D.GetComponent<ObjectSprite>().agent;
					agent.pathfindingAI.rePath = true;
				}
			}
		}
	}

	public void ToggleFunctional()
	{
		if (this.functional)
		{
			this.MakeNonFunctional(null);
		}
		else
		{
			this.MakeFunctional();
		}
	}

	public override void MakeFunctional()
	{
		base.MakeFunctional();
		if (!this.functional)
		{
			base.Networkfunctional = true;
			this.SwitchOn();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			this.SwitchOff();
		}
	}

	public void SwitchOff()
	{
		this.gc.audioHandler.Fade(this, "WaterFire");
		if (this.gc.serverPlayer && this.dangerHelper.danger != null)
		{
			List<Collider2D> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				Collider2D collider2D = colliderList[i];
				if (collider2D != null && collider2D.CompareTag("AgentSprite"))
				{
					Agent agent = collider2D.GetComponent<ObjectSprite>().agent;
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
		if (!this.destroyed && !this.destroying && this.functional && this.state == 1)
		{
			this.timeSinceLastBullet -= Time.deltaTime;
			this.timeSinceLastPathChange -= Time.deltaTime;
			if (this.timeSinceLastBullet <= 0f && this.activeObject)
			{
				this.timeSinceLastBullet = 0.05f;
				Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletStatus.Water, this);
				float num = 0f;
				string direction = this.direction;
				switch (direction)
				{
				case "N":
					num = 0f;
					break;
				case "NW":
					num = 45f;
					break;
				case "W":
					num = 90f;
					break;
				case "SW":
					num = 135f;
					break;
				case "S":
					num = 180f;
					break;
				case "SE":
					num = 225f;
					break;
				case "E":
					num = 270f;
					break;
				case "NE":
					num = 315f;
					break;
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

	private void UNetVersion()
	{
	}

	public int Networkstate
	{
		get
		{
			return this.state;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.state, 1048576U);
		}
	}

	public Vector3 NetworkparticleStoppingPointFireHydrant
	{
		get
		{
			return this.particleStoppingPointFireHydrant;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.particleStoppingPointFireHydrant, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.state);
			writer.Write(this.particleStoppingPointFireHydrant);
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
			writer.WritePackedUInt32((uint)this.state);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.particleStoppingPointFireHydrant);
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
			this.state = (int)reader.ReadPackedUInt32();
			this.particleStoppingPointFireHydrant = reader.ReadVector3();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.state = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2097152) != 0)
		{
			this.particleStoppingPointFireHydrant = reader.ReadVector3();
		}
	}
}
