using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Window : ObjectReal
{
	public WindowHelper windowHelper;

	[SyncVar]
	public bool broken;

	public string windowHelperDir;

	public string windowType;

	[SyncVar]
	public bool hitWindowOnce;

	public wallMaterialType wallMaterial;

	[SyncVar]
	public Vector3 windowHelperPosition;

	[SyncVar]
	public bool windowMeleeCanPass;

	public bool reallyDestroyedWindow;

	public bool tempNoNoise;

	public void SetVars()
	{
		this.bulletsCanPass = true;
		this.noInterest = true;
		base.NetworkdamageAccumulates = false;
		base.NetworkdamageThreshold = 30;
		this.windowType = "Normal";
		this.noiseHitVol = 2;
		this.strikeOnHit = true;
		this.noShadow = true;
		this.collidersDontDisappear = true;
		this.damageImmediateOnClient = true;
		this.importantToClient = true;
		this.alwaysVisibleRogueVision = true;
		this.gc.windowList.Add(this);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networkbroken = false;
		this.windowHelperDir = string.Empty;
		this.windowType = string.Empty;
		this.NetworkhitWindowOnce = false;
		this.wallMaterial = wallMaterialType.None;
		this.NetworkwindowHelperPosition = Vector3.zero;
		try
		{
			this.windowHelper.tr.localPosition = Vector3.zero;
			this.windowHelper.RevertAllVars();
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "Error in RevertAllVars windowHelper: ", this, " - ", this.windowHelper }));
		}
		this.NetworkwindowMeleeCanPass = false;
		this.reallyDestroyedWindow = false;
		this.tempNoNoise = false;
		if (this.windowHelper != null)
		{
			this.windowHelper.name = "WindowHelper";
		}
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
		this.windowHelper.RecycleAwake();
		this.windowHelper.DoStart();
	}

	protected override void Start()
	{
		base.Start();
		if (!this.gc.serverPlayer)
		{
			if (this.tr.Find("WindowHelper") != null)
			{
				this.windowHelper = this.tr.Find("WindowHelper").GetComponent<WindowHelper>();
				this.windowHelper.window = this;
				this.windowHelper.tr.position = this.windowHelperPosition;
				this.windowHelper.NetworkstartingChunk = this.startingChunk;
				this.windowHelper.startingChunkReal = this.startingChunkReal;
			}
			if (this.direction == "N" || this.direction == "S")
			{
				this.tr.GetChild(0).transform.localPosition = new Vector3(0f, 0.12f, -1E-06f);
			}
			else
			{
				this.tr.GetChild(0).transform.localPosition = Vector3.zero;
			}
			if (this.windowMeleeCanPass)
			{
				this.meleeCanPass = true;
			}
		}
		base.StartCoroutine(this.SetWindowAsWall());
		if (this.wallMaterial != wallMaterialType.Wood)
		{
			base.NetworkfireProof = true;
		}
		if (this.direction == "E" || this.direction == "W")
		{
			this.objectCollider.size = new Vector2(0.32f, 0.84f);
			this.objectSprite.objectHitbox.size = new Vector2(0.4f, 1.04f);
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowObjectButtons();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (!this.interactingAgent.interactionHelper.TriggerList.Contains(this.windowHelper.tr.Find("ObjectSprite").gameObject) && !this.gc.tileInfo.IsIndoors(this.interactingAgent.tr.position, false))
		{
			this.buttons.Add("RapOnWindow");
			this.buttonsExtra.Add(string.Empty);
		}
		if (this.interactingAgent.inventory.HasItem("WindowCutter"))
		{
			this.buttons.Add("UseWindowCutter");
			this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("WindowCutter").invItemCount + ")");
		}
		if (this.broken)
		{
			this.buttons.Add("SlipThroughWindow");
			this.buttonsExtra.Add(" - 15HP");
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "UseItem")
			{
				base.ShowUseOn("UseItem");
				return;
			}
			if (buttonText == "RapOnWindow")
			{
				this.RapOnWindow();
				base.StopInteraction();
				return;
			}
			if (buttonText == "UseWindowCutter")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("WindowCutter"), 2f, true, "Cutting"));
				return;
			}
			if (buttonText == "SlipThroughWindow")
			{
				this.SlipThroughWindow(this.interactingAgent);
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
			if (!(myAction == "RapOnWindow"))
			{
				if (!(myAction == "FinishWindowCutter"))
				{
					if (myAction == "SpawnShards")
					{
						if (!this.broken)
						{
							this.SpawnShards(causerAgent);
						}
					}
				}
				else
				{
					this.FinishWindowCutter(causerAgent);
				}
			}
			else
			{
				this.RapOnWindow();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void RapOnWindow()
	{
		if (this.gc.serverPlayer)
		{
			Noise noise = this.gc.spawnerMain.SpawnNoise(this.windowHelper.tr.position, 2f, this.windowHelper, "WindowHelper");
			noise.type2 = "RapOnWindow";
			this.gc.audioHandler.Play(this.interactingAgent, "RapOnWindow");
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "RapOnWindow");
		}
	}

	public void FinishWindowCutter(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.lastHitByAgent = causerAgent;
			this.SpecialWindowDestroy(causerAgent);
			this.gc.spawnerMain.SpawnNoise(this.tr.position, 0.5f, null, null, causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			causerAgent.skillPoints.AddPoints("RemoveWindowPoints");
		}
		else
		{
			this.SpecialWindowDestroy(causerAgent);
			causerAgent.objectMult.ObjectAction(this.objectNetID, "FinishWindowCutter");
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "WindowCutter")
		{
			if (combineType == "Combine")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, item, 2f, true, "Cutting"));
			}
			return true;
		}
		return false;
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.canBeUsedOnWindow;
	}

	public override void FinishedOperating()
	{
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null)
		{
			if (invItemName == "WindowCutter")
			{
				bool flag = true;
				if (this.operatingAgent.statusEffects.hasTrait("ThiefToolsMayNotSubtract2"))
				{
					if (this.gc.percentChance(this.operatingAgent.DetermineLuck(80, "ThiefToolsMayNotSubtract", true)))
					{
						flag = false;
					}
				}
				else if (this.operatingAgent.statusEffects.hasTrait("ThiefToolsMayNotSubtract") && this.gc.percentChance(this.operatingAgent.DetermineLuck(40, "ThiefToolsMayNotSubtract", true)))
				{
					flag = false;
				}
				if (flag)
				{
					this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 1);
				}
				this.FinishWindowCutter(this.operatingAgent);
				base.StopInteraction();
			}
		}
	}

	public void SlipThroughWindow(Agent myAgent)
	{
		this.gc.audioHandler.Play(myAgent, "MeleeHitAgentCutSmallClients");
		base.StopInteraction();
		if (this.direction == "E" || this.direction == "W")
		{
			if (myAgent.tr.position.x < this.tr.position.x)
			{
				myAgent.tr.position = new Vector3(this.tr.position.x + 0.32f, this.tr.position.y, myAgent.tr.position.z);
			}
			else
			{
				myAgent.tr.position = new Vector3(this.tr.position.x - 0.32f, this.tr.position.y, myAgent.tr.position.z);
			}
		}
		else if (myAgent.tr.position.y < this.tr.position.y)
		{
			myAgent.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + 0.32f, myAgent.tr.position.z);
		}
		else
		{
			myAgent.tr.position = new Vector3(this.tr.position.x, this.tr.position.y - 0.32f, myAgent.tr.position.z);
		}
		float num = 15f;
		if (myAgent.health <= num)
		{
			num = myAgent.health - 1f;
		}
		myAgent.statusEffects.ChangeHealth(-num);
	}

	public IEnumerator SetWindowAsWall()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.Window;
		if (!this.destroyed)
		{
			this.gc.tileInfo.SetupWindowAtPosition(this.tr.position.x, this.tr.position.y, false);
		}
		else
		{
			this.gc.tileInfo.DestroyWallTileAtPosition(this.tr.position.x, this.tr.position.y, false, null);
		}
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damagerObject != null)
		{
			if (damagerObject.tag == "Agent")
			{
				Agent agent = (Agent)damagerObject;
				agent.melee.meleeHitbox.justHitWindow = true;
				if (agent.statusEffects.hasTrait("HitObjectsNoNoise"))
				{
					base.StartCoroutine(this.TempNoNoise());
				}
			}
			if (damagerObject.tag == "Melee")
			{
				Agent agent2 = damagerObject.GetComponent<Melee>().agent;
				if (agent2.statusEffects.hasTrait("HitObjectsNoNoise"))
				{
					base.StartCoroutine(this.TempNoNoise());
				}
			}
		}
		else if (this.lastHitByAgent != null && this.lastHitByAgent.statusEffects.hasTrait("HitObjectsNoNoise"))
		{
			base.StartCoroutine(this.TempNoNoise());
		}
		if (damageAmount >= (float)this.damageThreshold)
		{
			if (!this.broken)
			{
				this.SpawnShards(damagerObject);
			}
			this.SpecialWindowDestroy(damagerObject);
		}
		else if (!this.broken)
		{
			this.Networkbroken = true;
			this.meleeCanPass = true;
			this.NetworkwindowMeleeCanPass = true;
			this.NetworkhitWindowOnce = true;
			base.NetworkcantMakeFollowersAttack = true;
			base.RemoveObjectAgent();
			base.StartCoroutine(base.JustDamaged());
			if (this.prisonObject == 0 && this.gc.serverPlayer && this.windowHelper != null && !this.tempNoNoise)
			{
				this.gc.spawnerMain.SpawnNoise(this.windowHelper.tr.position, 2f, this.windowHelper, "WindowHelper");
			}
			Vector2 zero = Vector2.zero;
			string text = this.windowHelperDir;
			if (text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								base.SetObjectSprite("WindowBrokenNS");
								zero = new Vector2(this.tr.position.x + 0.64f, this.tr.position.y);
							}
						}
						else
						{
							base.SetObjectSprite("WindowBrokenNS");
							zero = new Vector2(this.tr.position.x - 0.64f, this.tr.position.y);
						}
					}
					else
					{
						base.SetObjectSprite("WindowBroken");
						zero = new Vector2(this.tr.position.x, this.tr.position.y + 0.64f);
					}
				}
				else
				{
					base.SetObjectSprite("WindowBroken");
					zero = new Vector2(this.tr.position.x, this.tr.position.y - 0.64f);
				}
			}
			if (this.gc.serverPlayer && !this.tempNoNoise)
			{
				this.gc.spawnerMain.SpawnNoise(zero, 1f, null, null);
			}
			this.gc.audioHandler.Play(this, "WindowDamage");
			this.SpawnShards(damagerObject);
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "SpawnShards");
			this.destroying = true;
			base.StartCoroutine(this.lowerHitVol());
		}
	}

	public IEnumerator TempNoNoise()
	{
		this.tempNoNoise = true;
		yield return null;
		this.tempNoNoise = false;
		yield break;
	}

	public void SpecialWindowDestroy(PlayfieldObject damagerObject)
	{
		Door.freerAgent = this.lastHitByAgent;
		this.gc.audioHandler.Play(this, "WindowDamage");
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.DestroyWall(this.tr.position, this.tr.position, false, false, null);
		}
		this.gc.tileInfo.DestroyWallTileAtPosition(this.tr.position.x, this.tr.position.y, true, this.lastHitByAgent);
		this.gc.tileInfo.SetupWindowAtPosition(this.tr.position.x, this.tr.position.y, true);
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.None;
		this.reallyDestroyedWindow = true;
		this.gc.playfieldObjectDic.Remove(this.windowHelper.UID);
		this.gc.objectRealList.Remove(this.windowHelper);
		this.gc.objectRealListActive.Remove(this.windowHelper);
		this.gc.objectRealListAnimator.Remove(this.windowHelper);
		this.gc.objectRealListUpdate.Remove(this.windowHelper);
		this.windowHelper.DestroyMe();
		this.DestroyMe(damagerObject);
		if (this.direction == "E" || this.direction == "W")
		{
			this.gc.tileInfo.tileArray[tileData.posX, tileData.posY].destroyedWindow = true;
			this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 1].destroyedWindow = true;
			this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 1].destroyedWindow = true;
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.CallRpcDestroyWindow(tileData.posX, tileData.posY);
			}
		}
	}

	public override void DestroyMe()
	{
		base.DestroyMe();
		this.gc.windowList.Remove(this);
		if (!this.gc.serverPlayer)
		{
			this.gc.tileInfo.SetupWindowAtPosition(this.tr.position.x, this.tr.position.y, true);
		}
		if (this.direction == "E" || this.direction == "W")
		{
			TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
			this.gc.tileInfo.tileArray[tileData.posX, tileData.posY].destroyedWindow = true;
			this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 1].destroyedWindow = true;
			this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 1].destroyedWindow = true;
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.CallRpcDestroyWindow(tileData.posX, tileData.posY);
			}
		}
	}

	public IEnumerator lowerHitVol()
	{
		yield return null;
		this.noiseHitVol = 1;
		this.destroying = false;
		yield break;
	}

	public void SpawnShards(PlayfieldObject damagerObject)
	{
		this.meleeCanPass = true;
		InvItem invItem = new InvItem();
		invItem.invItemName = "Wreckage";
		invItem.SetupDetails(false);
		invItem.LoadItemSprite(this.objectName + "Wreckage1");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage2");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage3");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage4");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage5");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage2");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage3");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage4");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(this.objectName + "Wreckage5");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
	}

	private void UNetVersion()
	{
	}

	public bool Networkbroken
	{
		get
		{
			return this.broken;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.broken, 1048576U);
		}
	}

	public bool NetworkhitWindowOnce
	{
		get
		{
			return this.hitWindowOnce;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hitWindowOnce, 2097152U);
		}
	}

	public Vector3 NetworkwindowHelperPosition
	{
		get
		{
			return this.windowHelperPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.windowHelperPosition, 4194304U);
		}
	}

	public bool NetworkwindowMeleeCanPass
	{
		get
		{
			return this.windowMeleeCanPass;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.windowMeleeCanPass, 8388608U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.broken);
			writer.Write(this.hitWindowOnce);
			writer.Write(this.windowHelperPosition);
			writer.Write(this.windowMeleeCanPass);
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
			writer.Write(this.broken);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.hitWindowOnce);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.windowHelperPosition);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.windowMeleeCanPass);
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
			this.broken = reader.ReadBoolean();
			this.hitWindowOnce = reader.ReadBoolean();
			this.windowHelperPosition = reader.ReadVector3();
			this.windowMeleeCanPass = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.broken = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.hitWindowOnce = reader.ReadBoolean();
		}
		if ((num & 4194304) != 0)
		{
			this.windowHelperPosition = reader.ReadVector3();
		}
		if ((num & 8388608) != 0)
		{
			this.windowMeleeCanPass = reader.ReadBoolean();
		}
	}
}
