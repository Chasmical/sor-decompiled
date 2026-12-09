using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Computer : ObjectReal
{
	private bool justOpenedDoors;

	private bool justUnlockedSafe;

	private bool justTurnedOffSecuritySystem;

	private bool justTurnedOnSecuritySystem;

	public bool openedTutorialDoor;

	[SyncVar]
	public bool canPoison;

	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	private float animationCountdown;

	private int animationFrame;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.electronic = true;
		base.Networkhackable = true;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 15;
		this.customShadow = true;
		this.animates = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.Networkinteractable = false;
		}
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.DetermineIfCanPoison());
		}
		this.hasUpdate = true;
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.SetAnimationFrames());
	}

	private IEnumerator SetAnimationFrames()
	{
		while (this.direction == string.Empty)
		{
			yield return null;
		}
		if (this.direction != "N")
		{
			this.doAnimate = true;
			string text = string.Empty;
			if (this.direction == "E" || this.direction == "W")
			{
				text = this.direction;
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("Computer" + text);
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("Computer" + text + "2");
		}
		yield break;
	}

	private IEnumerator DetermineIfCanPoison()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if ((this.startingChunkRealDescription == "Hideout" || this.startingChunkRealDescription == "Factory") && this.gc.watersList.Count > 0 && this.gc.levelTheme == 2)
		{
			this.NetworkcanPoison = true;
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			if (this.interactingAgent.statusEffects.hasTrait("NoTechSkill"))
			{
				this.interactingAgent.SayDialogue("CantUseTech");
				base.StopInteraction();
			}
			else
			{
				base.ShowObjectButtons();
				this.hackingToolUsed = false;
			}
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
			this.hackingToolUsed = false;
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
		{
			if (keyValuePair.Value.objectName == "Door" && !this.justOpenedDoors && (this.startingChunk == keyValuePair.Value.startingChunk || (this.startingSector == keyValuePair.Value.startingSector && this.startingSector != 0)))
			{
				Door door = (Door)keyValuePair.Value;
				if (door.wasLocked)
				{
					if (!door.open)
					{
						flag = true;
					}
					else
					{
						flag2 = true;
					}
				}
			}
		}
		if (this.gc.levelType == "Tutorial" && this.openedTutorialDoor)
		{
			flag = false;
		}
		if (flag)
		{
			this.buttons.Add("OpenDoors");
		}
		else if (flag || flag2)
		{
		}
		foreach (KeyValuePair<int, ObjectReal> keyValuePair2 in this.gc.objectRealDic)
		{
			if (keyValuePair2.Value != null && keyValuePair2.Value.objectName == "GasVent" && (this.startingChunk == keyValuePair2.Value.startingChunk || (this.startingSector == keyValuePair2.Value.startingSector && this.startingSector != 0)))
			{
				GasVent gasVent = (GasVent)keyValuePair2.Value;
				if (this.interactingAgent.statusEffects.hasTrait("TechExpert") && !gasVent.releasedGas)
				{
					this.buttons.Add("ReleaseGas");
					break;
				}
				if (gasVent.constantSpew && !gasVent.stoppedGas)
				{
					this.buttons.Add("TurnOffGas");
					break;
				}
			}
		}
		if (this.canPoison)
		{
			this.buttons.Add("PoisonWater");
		}
		foreach (KeyValuePair<int, ObjectReal> keyValuePair3 in this.gc.objectRealDic)
		{
			if (keyValuePair3.Value.objectName == "TrapDoor" && (this.startingChunk == keyValuePair3.Value.startingChunk || (this.startingSector == keyValuePair3.Value.startingSector && this.startingSector != 0)) && this.interactingAgent.statusEffects.hasTrait("TechExpert"))
			{
				TrapDoor trapDoor = (TrapDoor)keyValuePair3.Value;
				this.buttons.Add("OpenTrapDoors");
				break;
			}
		}
		foreach (KeyValuePair<int, ObjectReal> keyValuePair4 in this.gc.objectRealDic)
		{
			if (keyValuePair4.Value.objectName == "Crusher" && (this.startingChunk == keyValuePair4.Value.startingChunk || (this.startingSector == keyValuePair4.Value.startingSector && this.startingSector != 0)) && this.interactingAgent.statusEffects.hasTrait("TechExpert"))
			{
				Crusher crusher = (Crusher)keyValuePair4.Value;
				this.buttons.Add("OperateCrushers");
				break;
			}
		}
		bool flag3 = false;
		foreach (KeyValuePair<int, ObjectReal> keyValuePair5 in this.gc.objectRealDic)
		{
			if ((this.startingChunk == keyValuePair5.Value.startingChunk || (this.startingSector == keyValuePair5.Value.startingSector && this.startingSector != 0)) && this.interactingAgent.statusEffects.hasTrait("TechExpert"))
			{
				if (keyValuePair5.Value.objectName == "LaserEmitter")
				{
					LaserEmitter laserEmitter = (LaserEmitter)keyValuePair5.Value;
					if ((laserEmitter.emittingLaser || this.justTurnedOnSecuritySystem) && this.gc.levelType != "Tutorial" && !this.justTurnedOffSecuritySystem)
					{
						this.buttons.Add("TurnOffSecuritySystem");
						flag3 = false;
						break;
					}
					if (this.gc.levelType != "Tutorial" && !this.justTurnedOnSecuritySystem)
					{
						flag3 = true;
					}
				}
				else if (keyValuePair5.Value.objectName == "SecurityCam")
				{
					if ((keyValuePair5.Value.functional || this.justTurnedOnSecuritySystem) && this.gc.levelType != "Tutorial" && !this.justTurnedOffSecuritySystem)
					{
						this.buttons.Add("TurnOffSecuritySystem");
						flag3 = false;
						break;
					}
					if (this.gc.levelType != "Tutorial" && !this.justTurnedOnSecuritySystem)
					{
						flag3 = true;
					}
				}
			}
		}
		if (flag3)
		{
			this.buttons.Add("TurnOnSecuritySystem");
		}
		foreach (KeyValuePair<int, ObjectReal> keyValuePair6 in this.gc.objectRealDic)
		{
			if (keyValuePair6.Value.objectName == "Safe" && !this.justUnlockedSafe && (this.startingChunk == keyValuePair6.Value.startingChunk || (this.startingSector == keyValuePair6.Value.startingSector && this.startingSector != 0)))
			{
				Safe safe = (Safe)keyValuePair6.Value;
				if (safe.locked)
				{
					this.buttons.Add("UnlockSafe");
					break;
				}
			}
		}
		this.buttons.Add("ReadEmail");
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		switch (buttonText)
		{
		case "ReadEmail":
			this.interactingAgent.SayDialogue("ComputerCheckEmail");
			base.RefreshButtons();
			return;
		case "OpenDoors":
			this.OpenDoors(this.interactingAgent);
			base.RefreshButtons();
			if (this.gc.levelType == "Tutorial")
			{
				this.openedTutorialDoor = true;
				this.gc.tutorial.TargetSomething();
			}
			return;
		case "CloseDoors":
			this.CloseDoors(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "PoisonWater":
			this.PoisonWater(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "ReleaseGas":
		{
			bool flag = false;
			foreach (KeyValuePair<int, PlayfieldObject> keyValuePair in this.gc.playfieldObjectDic)
			{
				if (keyValuePair.Value.objectName == "Gas" && this.startingChunk == keyValuePair.Value.startingChunk)
				{
					Gas gas = (Gas)keyValuePair.Value;
					this.interactingAgent.SayDialogue("AlreadyGassing");
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.ReleaseGas(this.interactingAgent);
			}
			base.RefreshButtons();
			return;
		}
		case "TurnOffGas":
			this.TurnOffGas(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "OpenTrapDoors":
			this.OpenTrapDoors(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "OperateCrushers":
			this.OperateCrushers(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "TurnOffSecuritySystem":
			this.TurnOffSecuritySystem(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "TurnOnSecuritySystem":
			this.TurnOnSecuritySystem(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "UnlockSafe":
			this.UnlockSafe(this.interactingAgent);
			base.RefreshButtons();
			return;
		case "UseOn":
			return;
		}
		base.StopInteraction();
	}

	public void OpenDoors(Agent causerAgent)
	{
		if (this.gc.levelType == "Tutorial")
		{
			float num = 10000f;
			Door door = null;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "Door")
				{
					Door door2 = (Door)this.gc.objectRealList[i];
					if (door2.locked)
					{
						float num2 = Vector2.Distance(this.tr.position, door2.tr.position);
						if (num2 < num)
						{
							num = num2;
							door = door2;
						}
					}
				}
			}
			door.Unlock();
			door.OpenDoor(this.gc.playerAgent, true);
		}
		else if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("Doors", "Off", causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoors");
			this.justOpenedDoors = true;
			base.StartCoroutine(this.JustDidAction());
		}
	}

	public void CloseDoors(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("Doors", "On", causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoors");
		}
	}

	public void PoisonWater(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			foreach (Water water in this.gc.watersList)
			{
				if (!water.effectContents.Contains("Poisoned") && !water.syringeContents.Contains("Poisoned"))
				{
					if (water.waterTiles.Count == 0)
					{
						water.SpreadPoisonStart(null, false);
					}
					water.effectContents.Add("Poisoned");
					water.poisonedWholeLevel = true;
				}
			}
			for (int i = 0; i < this.gc.loadLevel.levelSizeAxis * 16; i++)
			{
				for (int j = 0; j < this.gc.loadLevel.levelSizeAxis * 16; j++)
				{
					int tile = this.gc.tileInfo.tilemapFloors4.GetTile(i, j, 0);
					if (tile >= 688 && tile <= 711)
					{
						this.gc.tileInfo.tilemapFloors4.SetTile(i, j, 0, this.gc.tileInfo.tilemapFloors4.GetTile(i, j, 0) + 112);
						bool flag = false;
						for (int k = 0; k < this.gc.tileInfo.changedLakeColorTiles.Count; k++)
						{
							if (this.gc.tileInfo.changedLakeColorTiles[k].x == (float)i && this.gc.tileInfo.changedLakeColorTiles[k].y == (float)j)
							{
								this.gc.tileInfo.changedLakeColor[k] = 2;
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							this.gc.tileInfo.changedLakeColorTiles.Add(new Vector2((float)i, (float)j));
							this.gc.tileInfo.changedLakeColor.Add(2);
						}
					}
				}
			}
			this.gc.playerAgent.objectMult.ChangeLakeColor2();
			this.gc.tileInfo.tilemapFloors4.Build();
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "PoisonWater");
		}
		this.NetworkcanPoison = false;
	}

	public void ReleaseGas(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
			{
				if (keyValuePair.Value.objectName == "GasVent" && this.startingChunk == keyValuePair.Value.startingChunk)
				{
					GasVent gasVent = (GasVent)keyValuePair.Value;
					gasVent.contents.Add("Poisoned");
					gasVent.NetworkreleasedGas = true;
				}
			}
			base.SwitchLinkOperate("GasVents", null, causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "ReleaseGas");
		}
	}

	public void TurnOffGas(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
			{
				if (keyValuePair.Value.objectName == "GasVent" && this.startingChunk == keyValuePair.Value.startingChunk)
				{
					GasVent gasVent = (GasVent)keyValuePair.Value;
					if (!gasVent.stoppedGas)
					{
						gasVent.TurnOffGas();
					}
				}
			}
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOffGas");
		}
	}

	public void OpenTrapDoors(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("TrapDoors", null, causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "OpenTrapDoors");
		}
	}

	public void OperateCrushers(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("CrushersOperate", null, causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "OperateCrushers");
		}
	}

	public void TurnOffSecuritySystem(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "SecurityShutdown");
			base.SwitchLinkOperate("LaserEmitters", "Off", causerAgent);
			base.SwitchLinkOperate("SecurityCams", "Off", causerAgent);
			base.SwitchLinkOperate("Turrets", "Off", causerAgent);
			base.SwitchLinkOperate("FireSpewers", "Off", causerAgent);
			base.SwitchLinkOperate("SwitchFloors", "Off", causerAgent);
			base.SwitchLinkOperate("SawBlades", "Off", this.interactingAgent);
			base.SwitchLinkOperate("Crushers", "Off", this.interactingAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOffSecuritySystem");
			this.justTurnedOffSecuritySystem = true;
			base.StartCoroutine(this.JustDidAction());
		}
	}

	public void TurnOnSecuritySystem(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("LaserEmitters", "On", causerAgent);
			base.SwitchLinkOperate("SecurityCams", "On", causerAgent);
			base.SwitchLinkOperate("Turrets", "On", causerAgent);
			base.SwitchLinkOperate("FireSpewers", "On", causerAgent);
			base.SwitchLinkOperate("SwitchFloors", "On", causerAgent);
			base.SwitchLinkOperate("SawBlades", "On", this.interactingAgent);
			base.SwitchLinkOperate("Crushers", "On", this.interactingAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOnSecuritySystem");
			this.justTurnedOnSecuritySystem = true;
			base.StartCoroutine(this.JustDidAction());
		}
	}

	public void UnlockSafe(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			foreach (KeyValuePair<int, ObjectReal> keyValuePair in this.gc.objectRealDic)
			{
				if (keyValuePair.Value.objectName == "Safe" && this.startingChunk == keyValuePair.Value.startingChunk)
				{
					Safe safe = (Safe)keyValuePair.Value;
					safe.UnlockSafe();
				}
			}
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "UnlockSafe");
			this.justUnlockedSafe = true;
			base.StartCoroutine(this.JustDidAction());
		}
	}

	private IEnumerator JustDidAction()
	{
		yield return new WaitForSeconds(0.1f);
		this.justOpenedDoors = false;
		this.justUnlockedSafe = false;
		this.justTurnedOffSecuritySystem = false;
		this.justTurnedOnSecuritySystem = false;
		yield break;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (Computer.<>f__switch$map54 == null)
			{
				Computer.<>f__switch$map54 = new Dictionary<string, int>(10)
				{
					{ "OpenDoors", 0 },
					{ "CloseDoors", 1 },
					{ "PoisonWater", 2 },
					{ "ReleaseGas", 3 },
					{ "TurnOffGas", 4 },
					{ "OpenTrapDoors", 5 },
					{ "OperateCrushers", 6 },
					{ "TurnOffSecuritySystem", 7 },
					{ "TurnOnSecuritySystem", 8 },
					{ "UnlockSafe", 9 }
				};
			}
			int num;
			if (Computer.<>f__switch$map54.TryGetValue(myAction, out num))
			{
				switch (num)
				{
				case 0:
					this.OpenDoors(causerAgent);
					break;
				case 1:
					this.CloseDoors(causerAgent);
					break;
				case 2:
					this.PoisonWater(causerAgent);
					break;
				case 3:
					this.ReleaseGas(causerAgent);
					break;
				case 4:
					this.TurnOffGas(causerAgent);
					break;
				case 5:
					this.OpenTrapDoors(causerAgent);
					break;
				case 6:
					this.OperateCrushers(causerAgent);
					break;
				case 7:
					this.TurnOffSecuritySystem(causerAgent);
					break;
				case 8:
					this.TurnOnSecuritySystem(causerAgent);
					break;
				case 9:
					this.UnlockSafe(causerAgent);
					break;
				}
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		base.DestroyMe(damagerObject);
		this.gc.spawnerMain.SpawnNoise(this.tr.position, 4f, this, "Alarm");
		this.MakeNonFunctional(damagerObject);
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			base.DestroyLightReal();
			this.gc.audioHandler.Play(this, "SecurityShutdown");
			if (this.gc.levelType != "Tutorial")
			{
				base.SwitchLinkOperate("Doors", "Off", this.lastHitByAgent);
				base.SwitchLinkOperate("LaserEmitters", "Off", this.lastHitByAgent);
				base.SwitchLinkOperate("SecurityCams", "Off", this.lastHitByAgent);
				base.SwitchLinkOperate("Turrets", "Off", this.lastHitByAgent);
				base.SwitchLinkOperate("FireSpewers", "Off", this.interactingAgent);
				base.SwitchLinkOperate("SwitchFloors", "Off", this.interactingAgent);
				base.SwitchLinkOperate("Safes", "Off", this.interactingAgent);
				base.SwitchLinkOperate("SawBlades", "Off", this.interactingAgent);
				base.SwitchLinkOperate("Crushers", "Off", this.interactingAgent);
				base.SwitchLinkOperate("FlameGrates", "Off", this.interactingAgent);
			}
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "Beer")
		{
			if (combineType == "Combine")
			{
				this.playerInvDatabase.DestroyItem(item);
				base.Networkfunctional = false;
				Debug.Log("You broke the computer!");
			}
			return true;
		}
		return false;
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.canBeUsedOnComputer;
	}

	public void AnimationSequence()
	{
		if (!this.destroying && this.direction != "N" && this.activeObject && !this.notInOriginalLocation && this.spawnedShadow && this.onCamera)
		{
			this.animationCountdown -= Time.deltaTime;
			string text = string.Empty;
			if (this.direction != "S")
			{
				text = this.direction;
			}
			if (this.animationCountdown <= 0f)
			{
				if (this.animationFrame == 0 && this.functional)
				{
					base.ChangeSpriteByID(this.animateSpriteID2);
					this.animationFrame = 1;
				}
				else
				{
					base.ChangeSpriteByID(this.animateSpriteID);
					this.animationFrame = 0;
				}
				this.animationCountdown = 0.2f;
			}
		}
	}

	public override void ObjectUpdate()
	{
		this.AnimationSequence();
	}

	private void UNetVersion()
	{
	}

	public bool NetworkcanPoison
	{
		get
		{
			return this.canPoison;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.canPoison, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.canPoison);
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
			writer.Write(this.canPoison);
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
			this.canPoison = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.canPoison = reader.ReadBoolean();
		}
	}
}
