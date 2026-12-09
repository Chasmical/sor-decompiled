using System;
using System.Collections;
using UnityEngine;

public class Window : ObjectReal
{
	public WindowHelper windowHelper;

	public string windowHelperDir;

	public string windowType;

	public wallMaterialType wallMaterial;

	public bool reallyDestroyedWindow;

	public bool tempNoNoise;

	public bool specialDestroying;

	public bool broken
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

	public bool hitWindowOnce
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

	public bool windowMeleeCanPass
	{
		get
		{
			return this.ora.bool3;
		}
		set
		{
			this.ora.bool3 = value;
		}
	}

	public Vector3 windowHelperPosition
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
		this.bulletsCanPass = true;
		this.noInterest = true;
		base.damageAccumulates = false;
		base.damageThreshold = 30;
		this.windowType = "Normal";
		this.noiseHitVol = 2;
		this.strikeOnHit = true;
		this.noShadow = true;
		this.collidersDontDisappear = true;
		this.damageImmediateOnClient = true;
		this.importantToClient = true;
		this.alwaysVisibleRogueVision = true;
		this.windowHelper = this.tr.Find("WindowHelper").GetComponent<WindowHelper>();
		this.gc.windowList.Add(this);
		this.isWindow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.broken)
		{
			this.broken = false;
		}
		this.windowHelperDir = "";
		this.windowType = "";
		if (this.hitWindowOnce)
		{
			this.hitWindowOnce = false;
		}
		this.wallMaterial = wallMaterialType.None;
		if (this.windowHelperPosition != Vector3.zero)
		{
			this.windowHelperPosition = Vector3.zero;
		}
		try
		{
			if (!this.gc.streamingWorld && this.windowHelper.tr.localPosition != Vector3.zero)
			{
				this.windowHelper.tr.localPosition = Vector3.zero;
			}
			this.windowHelper.RevertAllVars();
		}
		catch
		{
			string text = "Error in RevertAllVars windowHelper: ";
			string text2 = ((this != null) ? this.ToString() : null);
			string text3 = " - ";
			WindowHelper windowHelper = this.windowHelper;
			Debug.LogError(text + text2 + text3 + ((windowHelper != null) ? windowHelper.ToString() : null));
		}
		if (this.windowMeleeCanPass)
		{
			this.windowMeleeCanPass = false;
		}
		this.reallyDestroyedWindow = false;
		this.tempNoNoise = false;
		this.specialDestroying = false;
		if (this.windowHelper != null)
		{
			this.windowHelper.name = "WindowHelper";
		}
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.broken || this.hitWindowOnce || this.windowMeleeCanPass)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.broken;
		worldData.boolList2[elementPosition] = this.hitWindowOnce;
		worldData.boolList3[elementPosition] = this.windowMeleeCanPass;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.broken = worldData.boolList[elementPosition];
		this.hitWindowOnce = worldData.boolList2[elementPosition];
		this.windowMeleeCanPass = worldData.boolList3[elementPosition];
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
				this.windowHelper.window = this;
				if (!this.gc.streamingWorld)
				{
					this.windowHelper.tr.position = this.windowHelperPosition;
				}
				this.windowHelper.startingChunk = base.startingChunk;
				this.windowHelper.startingChunkReal = this.startingChunkReal;
			}
			if (!this.gc.streamingWorld)
			{
				if (base.direction == "N" || base.direction == "S")
				{
					this.tr.GetChild(0).transform.localPosition = new Vector3(0f, 0.12f, -1E-06f);
				}
				else
				{
					this.tr.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
				}
			}
			if (this.windowMeleeCanPass)
			{
				this.meleeCanPass = true;
			}
		}
		base.StartCoroutine(this.SetWindowAsWall());
		if (this.wallMaterial != wallMaterialType.Wood)
		{
			base.fireProof = true;
		}
		if ((base.direction == "E" || base.direction == "W") && !this.gc.streamingWorld)
		{
			this.objectCollider.size = new Vector2(0.32f, 0.84f);
			this.objectSprite.objectHitbox.size = new Vector2(0.4f, 1.04f);
		}
	}

	public void SpawnActions(Vector3 spawnPosition2, Vector3 spawnPosition3, int ownedByID, int myStartingChunk, string tempDir, int myExtraVar, BoxCollider2D boxCollider2D, tk2dTileMap tilemapWalls)
	{
		if (!this.gc.streamingWorld)
		{
			this.windowHelper.transform.position = spawnPosition2;
		}
		this.windowHelper.objectName = "WindowHelper";
		this.windowHelper.owner = ownedByID;
		this.windowHelper.startingChunk = myStartingChunk;
		this.windowHelper.startingPosition = base.transform.position;
		this.windowHelper.transform.SetParent(base.transform);
		this.windowHelperDir = tempDir;
		this.windowHelper.window = this;
		base.direction = tempDir;
		this.windowHelperPosition = this.windowHelper.transform.position;
		if (tempDir == "N" || tempDir == "S")
		{
			if (!this.gc.streamingWorld)
			{
				boxCollider2D.size = new Vector2(0.64f, 0.44f);
				boxCollider2D.offset = new Vector2(0f, 0.1f);
				base.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0.12f, -1E-06f);
			}
		}
		else if (tempDir == "W" || tempDir == "E")
		{
			if (!this.gc.streamingWorld)
			{
				boxCollider2D.size = new Vector2(0.24f, 0.84f);
				boxCollider2D.offset = new Vector2(0f, -0.02f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.28f, base.transform.position.z);
				base.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
			}
			this.spr.SetSprite(this.spr.GetSpriteIdByName("WindowNS"));
			base.startingObjectSprite = "WindowNS";
		}
		if (this.broken && this.gc.serverPlayer)
		{
			this.SetBrokenSprites();
		}
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterialOffset = 0;
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterialOffsetTop = 0;
		this.wallMaterial = this.gc.tileInfo.GetTileData(this.tr.position).wallMaterial;
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterial = wallMaterialType.Window;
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
			this.buttonsExtra.Add("");
		}
		if (this.interactingAgent.inventory.HasItem("WindowCutter"))
		{
			this.buttons.Add("UseWindowCutter");
			this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("WindowCutter").invItemCount.ToString() + ")");
		}
		if (this.broken && this.gc.levelType != "Tutorial")
		{
			this.buttons.Add("SlipThroughWindow");
			if (this.gc.challenges.Contains("LowHealth"))
			{
				this.buttonsExtra.Add(" - 7HP");
				return;
			}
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
			this.gc.spawnerMain.SpawnNoise(this.windowHelper.tr.position, 2f, this.windowHelper, "WindowHelper").type2 = "RapOnWindow";
			this.gc.audioHandler.Play(this.interactingAgent, "RapOnWindow");
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "RapOnWindow");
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
			return;
		}
		this.SpecialWindowDestroy(causerAgent);
		causerAgent.objectMult.ObjectAction(this.objectNetID, "FinishWindowCutter");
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
		if (invItemName != null && invItemName == "WindowCutter")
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

	public void SlipThroughWindow(Agent myAgent)
	{
		if (myAgent.statusEffects.hasTrait("BigCollider") && !myAgent.shrunk)
		{
			this.interactingAgent.SayDialogue("CantFit");
			this.gc.audioHandler.Play(myAgent, "CantDo");
			base.StopInteraction();
			return;
		}
		this.gc.audioHandler.Play(myAgent, "MeleeHitAgentCutSmallClients");
		base.StopInteraction();
		if (base.direction == "E" || base.direction == "W")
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
		myAgent.deathMethod = "BrokenGlass";
		if (!myAgent.possessing)
		{
			if (this.gc.challenges.Contains("LowHealth"))
			{
				num = 7f;
			}
			if (myAgent.health <= num)
			{
				num = myAgent.health - 1f;
			}
		}
		myAgent.statusEffects.ChangeHealth(-num);
		this.gc.spawnerMain.SpawnNoise(myAgent.tr.position, 0.2f, null, null, myAgent);
	}

	public IEnumerator SetWindowAsWall()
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
		if (this.gc.streamingWorld)
		{
			if (base.direction == "N" || base.direction == "S")
			{
				this.gc.loadLevel.ClearDoorWindowWalls("WindowNS", this.tr.position.x, this.tr.position.y);
				if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsNS.Contains(new Vector2(this.tr.position.x, this.tr.position.y)))
				{
					this.gc.tileInfo.windowPositionsNS.Add(new Vector2(this.tr.position.x, this.tr.position.y));
				}
			}
			else
			{
				this.gc.loadLevel.ClearDoorWindowWalls("WindowEW", this.tr.position.x, this.tr.position.y);
				if (this.gc.serverPlayer && !this.gc.tileInfo.windowPositionsEW.Contains(new Vector2(this.tr.position.x, this.tr.position.y)))
				{
					this.gc.tileInfo.windowPositionsEW.Add(new Vector2(this.tr.position.x, this.tr.position.y));
				}
			}
		}
		this.gc.tileInfo.GetTileData(this.tr.position).wallSide = wallSideType.Window;
		this.gc.tileInfo.settingDoorFirstTime = true;
		if (!base.destroyed)
		{
			if (!this.gc.streamingWorld || !this.gc.serverPlayer)
			{
				this.gc.tileInfo.SetupWindowAtPosition(this.tr.position.x, this.tr.position.y, false);
			}
			else
			{
				this.gc.tileInfo.DetermineDoorLightObstacle(this);
			}
		}
		else
		{
			this.gc.tileInfo.DestroyWallTileAtPosition(this.tr.position.x, this.tr.position.y, false, null);
		}
		this.gc.tileInfo.settingDoorFirstTime = false;
		if (this.gc.streamingWorld)
		{
			this.gc.tileInfo.GetTileData(this.tr.position).wallMaterial = wallMaterialType.None;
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
			if (damagerObject.tag == "Melee" && damagerObject.GetComponent<Melee>().agent.statusEffects.hasTrait("HitObjectsNoNoise"))
			{
				base.StartCoroutine(this.TempNoNoise());
			}
		}
		else if (this.lastHitByAgent != null && this.lastHitByAgent.statusEffects.hasTrait("HitObjectsNoNoise"))
		{
			base.StartCoroutine(this.TempNoNoise());
		}
		if (damageAmount >= (float)base.damageThreshold)
		{
			if (!this.broken)
			{
				this.SpawnShards(damagerObject);
			}
			this.SpecialWindowDestroy(damagerObject);
			return;
		}
		if (!this.broken)
		{
			this.broken = true;
			this.meleeCanPass = true;
			this.windowMeleeCanPass = true;
			this.hitWindowOnce = true;
			base.RemoveObjectAgent();
			base.StartCoroutine(base.JustDamaged());
			if (base.prisonObject == 0 && this.gc.serverPlayer && this.windowHelper != null && !this.tempNoNoise)
			{
				this.gc.spawnerMain.SpawnNoise(this.windowHelper.tr.position, 2f, this.windowHelper, "WindowHelper");
			}
			Vector2 vector = this.SetBrokenSprites();
			if (this.gc.serverPlayer && !this.tempNoNoise)
			{
				this.gc.spawnerMain.SpawnNoise(vector, 1f, null, null);
			}
			if (!this.dontPlayMultAudio)
			{
				this.gc.audioHandler.Play(this, "WindowDamage");
			}
			this.dontPlayMultAudio = true;
			this.SpawnShards(damagerObject);
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "SpawnShards");
			this.destroying = true;
			base.StartCoroutine(this.lowerHitVol());
		}
	}

	public Vector2 SetBrokenSprites()
	{
		Vector2 zero = Vector2.zero;
		base.cantMakeFollowersAttack = true;
		this.meleeCanPass = true;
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
		return zero;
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
		this.specialDestroying = true;
		Door.freerAgent = this.lastHitByAgent;
		if (!this.dontPlayMultAudio)
		{
			this.gc.audioHandler.Play(this, "WindowDamage");
		}
		this.dontPlayMultAudio = true;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.DestroyWall(this.tr.position, this.tr.position, false, false, null);
		}
		this.gc.tileInfo.DestroyWallTileAtPosition(this.tr.position.x, this.tr.position.y, true, this.lastHitByAgent);
		this.gc.tileInfo.SetupWindowAtPosition(this.tr.position.x, this.tr.position.y, true);
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.None;
		this.reallyDestroyedWindow = true;
		if (this.windowHelper != null)
		{
			this.gc.playfieldObjectDic.Remove(this.windowHelper.UID);
			this.gc.objectRealList.Remove(this.windowHelper);
			this.gc.objectRealListActive.Remove(this.windowHelper);
			this.gc.objectRealListAnimator.Remove(this.windowHelper);
			this.gc.objectRealListUpdate.Remove(this.windowHelper);
			this.windowHelper.DestroyMe();
		}
		this.DestroyMe(damagerObject);
		if (base.direction == "E" || base.direction == "W")
		{
			this.gc.tileInfo.GetTileData(this.tr.position).destroyedWindow = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).destroyedWindow = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).destroyedWindow = true;
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.CallRpcDestroyWindow(tileData.posX, tileData.posY);
			}
		}
	}

	public override void DestroyMe()
	{
		if (!this.destroying)
		{
			base.DestroyMe();
			this.gc.windowList.Remove(this);
			if (!this.gc.serverPlayer)
			{
				this.gc.tileInfo.SetupWindowAtPosition(this.tr.position.x, this.tr.position.y, true);
			}
			if (base.direction == "E" || base.direction == "W")
			{
				TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
				this.gc.tileInfo.GetTileData(this.tr.position).destroyedWindow = true;
				this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).destroyedWindow = true;
				this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).destroyedWindow = true;
				if (this.gc.serverPlayer && this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcDestroyWindow(tileData.posX, tileData.posY);
				}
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
		invItem.LoadItemSprite(base.objectName + "Wreckage1");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage2");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage3");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage4");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage5");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage2");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage3");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage4");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
		invItem.LoadItemSprite(base.objectName + "Wreckage5");
		this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem, this, damagerObject, false);
	}
}
