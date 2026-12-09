using System;
using System.Collections;
using UnityEngine;

public class Computer : ObjectReal
{
	private bool justOpenedDoors;

	private bool justUnlockedSafe;

	private bool justTurnedOffSecuritySystem;

	private bool justTurnedOnSecuritySystem;

	private bool justInstalledMalware;

	public bool openedTutorialDoor;

	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	public bool installedMalware;

	private float animationCountdown;

	private int animationFrame;

	public bool canPoison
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

	public bool electionHacked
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

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		base.hackable = true;
		this.pickUppable = true;
		base.damageThreshold = 15;
		this.customShadow = true;
		this.animates = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.interactable = false;
		}
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.DetermineIfCanPoison());
		}
		this.hasUpdate = true;
		this.ambientAudio = "ComputerAmbience";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.justOpenedDoors = false;
		this.justUnlockedSafe = false;
		this.justTurnedOffSecuritySystem = false;
		this.justTurnedOnSecuritySystem = false;
		this.justInstalledMalware = false;
		this.openedTutorialDoor = false;
		if (this.canPoison)
		{
			this.canPoison = false;
		}
		if (this.electionHacked)
		{
			this.electionHacked = false;
		}
		this.doAnimate = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
		this.installedMalware = false;
		base.StopAllCoroutines();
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
		base.StartCoroutine(this.SetAnimationFrames());
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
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
		if (base.functional)
		{
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
		yield break;
	}

	private IEnumerator SetAnimationFrames()
	{
		while (base.direction == "")
		{
			yield return null;
		}
		if (base.direction != "N")
		{
			this.doAnimate = true;
			string text = "";
			if (base.direction == "E" || base.direction == "W")
			{
				text = base.direction;
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("Computer" + text);
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("Computer" + text + "2");
		}
		yield break;
	}

	private IEnumerator DetermineIfCanPoison()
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
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if ((base.startingChunkRealDescription == "Hideout" || base.startingChunkRealDescription == "Factory") && this.gc.watersList.Count > 0 && this.gc.levelTheme == 2)
		{
			this.canPoison = true;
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
				return;
			}
			base.ShowObjectButtons();
			this.hackingToolUsed = false;
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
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
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "Door" && !this.justOpenedDoors && (base.startingChunk == objectReal.startingChunk || (base.startingSector == objectReal.startingSector && base.startingSector != 0)))
			{
				Door door = (Door)objectReal;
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
		if (base.startingChunkRealDescription == "MayorOffice" && !this.electionHacked && (this.interactingAgent.statusEffects.hasTrait("TechExpert") || this.hiredHackerHacking))
		{
			this.buttons.Add("HackElection");
		}
		bool flag3 = false;
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal2 = this.gc.objectRealList[j];
			if ((base.startingChunk == objectReal2.startingChunk || (base.startingSector == objectReal2.startingSector && base.startingSector != 0)) && (this.interactingAgent.statusEffects.hasTrait("TechExpert") || this.hiredHackerHacking))
			{
				if (objectReal2.objectName == "LaserEmitter")
				{
					if ((((LaserEmitter)objectReal2).emittingLaser || this.justTurnedOnSecuritySystem) && this.gc.levelType != "Tutorial" && !this.justTurnedOffSecuritySystem)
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
				else if (objectReal2.objectName == "SwitchFloor")
				{
					if ((!((SwitchFloor)objectReal2).switchOn || this.justTurnedOnSecuritySystem) && this.gc.levelType != "Tutorial" && !this.justTurnedOffSecuritySystem)
					{
						this.buttons.Add("TurnOffSecuritySystem");
						flag3 = false;
						break;
					}
				}
				else if (objectReal2.objectName == "SecurityCam" || objectReal2.objectName == "FireSpewer" || objectReal2.objectName == "Crusher" || objectReal2.objectName == "SawBlade" || objectReal2.objectName == "FlameGrate")
				{
					if ((objectReal2.functional || this.justTurnedOnSecuritySystem) && this.gc.levelType != "Tutorial" && !this.justTurnedOffSecuritySystem)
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
		if (flag)
		{
			this.buttons.Add("OpenDoors");
		}
		else
		{
			bool flag4 = !flag && flag2;
		}
		for (int k = 0; k < this.gc.objectRealList.Count; k++)
		{
			ObjectReal objectReal3 = this.gc.objectRealList[k];
			if (objectReal3.objectName == "Safe" && !this.justUnlockedSafe && (base.startingChunk == objectReal3.startingChunk || (base.startingSector == objectReal3.startingSector && base.startingSector != 0)) && ((Safe)objectReal3).locked)
			{
				this.buttons.Add("UnlockSafe");
				break;
			}
		}
		for (int l = 0; l < this.gc.objectRealList.Count; l++)
		{
			ObjectReal objectReal4 = this.gc.objectRealList[l];
			if (objectReal4 != null && objectReal4.objectName == "GasVent" && (base.startingChunk == objectReal4.startingChunk || (base.startingSector == objectReal4.startingSector && base.startingSector != 0)))
			{
				GasVent gasVent = (GasVent)objectReal4;
				if ((this.interactingAgent.statusEffects.hasTrait("TechExpert") || this.hiredHackerHacking) && !gasVent.releasedGas)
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
		for (int m = 0; m < this.gc.objectRealList.Count; m++)
		{
			ObjectReal objectReal5 = this.gc.objectRealList[m];
			if (objectReal5.objectName == "TrapDoor" && (base.startingChunk == objectReal5.startingChunk || (base.startingSector == objectReal5.startingSector && base.startingSector != 0)) && (this.interactingAgent.statusEffects.hasTrait("TechExpert") || this.hiredHackerHacking))
			{
				TrapDoor trapDoor = (TrapDoor)objectReal5;
				this.buttons.Add("OpenTrapDoors");
				break;
			}
		}
		for (int n = 0; n < this.gc.objectRealList.Count; n++)
		{
			ObjectReal objectReal6 = this.gc.objectRealList[n];
			if (objectReal6.objectName == "Crusher" && (base.startingChunk == objectReal6.startingChunk || (base.startingSector == objectReal6.startingSector && base.startingSector != 0)) && (this.interactingAgent.statusEffects.hasTrait("TechExpert") || this.hiredHackerHacking))
			{
				Crusher crusher = (Crusher)objectReal6;
				this.buttons.Add("OperateCrushers");
				break;
			}
		}
		int num = 0;
		while (num < this.gc.objectRealList.Count)
		{
			ObjectReal objectReal7 = this.gc.objectRealList[num];
			if (objectReal7.objectName == "SatelliteDish" && (base.startingChunk == objectReal7.startingChunk || (base.startingSector == objectReal7.startingSector && base.startingSector != 0)) && (this.interactingAgent.statusEffects.hasTrait("TechExpert") || this.hiredHackerHacking))
			{
				SatelliteDish satelliteDish = (SatelliteDish)objectReal7;
				if (!satelliteDish.broadcasted)
				{
					this.buttons.Add("SatelliteBroadcast");
				}
				if (!satelliteDish.broadcastedHappy)
				{
					this.buttons.Add("SatelliteBroadcastHappy");
					break;
				}
				break;
			}
			else
			{
				num++;
			}
		}
		if (this.interactingAgent.bigQuest == "Hacker" && this.interactingAgent.oma.bigQuestObjectCount == 0 && !this.justInstalledMalware && !this.gc.loadLevel.LevelContainsMayor())
		{
			this.buttons.Add("InstallMalware");
		}
		this.buttons.Add("ReadEmail");
		if (this.interactingAgent.interactionHelper.interactingFar && ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects")))
		{
			this.buttons.Add("HackExplode");
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(buttonText);
			if (num <= 893091728U)
			{
				if (num <= 375063980U)
				{
					if (num <= 134955807U)
					{
						if (num != 60315517U)
						{
							if (num == 134955807U)
							{
								if (buttonText == "InstallMalware")
								{
									this.InstallMalware(this.interactingAgent);
									base.RefreshButtons();
									return;
								}
							}
						}
						else if (buttonText == "UseOn")
						{
							return;
						}
					}
					else if (num != 142137799U)
					{
						if (num == 375063980U)
						{
							if (buttonText == "TurnOnSecuritySystem")
							{
								this.TurnOnSecuritySystem(this.interactingAgent);
								base.RefreshButtons();
								return;
							}
						}
					}
					else if (buttonText == "ReleaseGas")
					{
						bool flag = false;
						for (int i = 0; i < this.gc.gasesList.Count; i++)
						{
							Gas gas = this.gc.gasesList[i];
							if (base.startingChunk == gas.startingChunk)
							{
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
				}
				else if (num <= 843698670U)
				{
					if (num != 836363216U)
					{
						if (num == 843698670U)
						{
							if (buttonText == "OperateCrushers")
							{
								this.OperateCrushers(this.interactingAgent);
								base.RefreshButtons();
								return;
							}
						}
					}
					else if (buttonText == "CloseDoors")
					{
						this.CloseDoors(this.interactingAgent);
						base.RefreshButtons();
						return;
					}
				}
				else if (num != 873977507U)
				{
					if (num == 893091728U)
					{
						if (buttonText == "TurnOffGas")
						{
							this.TurnOffGas(this.interactingAgent);
							base.RefreshButtons();
							return;
						}
					}
				}
				else if (buttonText == "OpenTrapDoors")
				{
					this.OpenTrapDoors(this.interactingAgent);
					base.RefreshButtons();
					return;
				}
			}
			else if (num <= 2296024978U)
			{
				if (num <= 1612085165U)
				{
					if (num != 1167116743U)
					{
						if (num == 1612085165U)
						{
							if (buttonText == "SatelliteBroadcast")
							{
								this.SatelliteBroadcast(this.interactingAgent);
								base.RefreshButtons();
								return;
							}
						}
					}
					else if (buttonText == "ReadEmail")
					{
						this.interactingAgent.SayDialogue("ComputerCheckEmail");
						base.RefreshButtons();
						return;
					}
				}
				else if (num != 1842375968U)
				{
					if (num == 2296024978U)
					{
						if (buttonText == "OpenDoors")
						{
							this.OpenDoors(this.interactingAgent);
							base.RefreshButtons();
							if (this.gc.levelType == "Tutorial")
							{
								this.openedTutorialDoor = true;
								this.gc.tutorial.TargetSomething();
								return;
							}
							return;
						}
					}
				}
				else if (buttonText == "TurnOffSecuritySystem")
				{
					this.TurnOffSecuritySystem(this.interactingAgent);
					base.RefreshButtons();
					return;
				}
			}
			else if (num <= 2522037513U)
			{
				if (num != 2399958652U)
				{
					if (num == 2522037513U)
					{
						if (buttonText == "SatelliteBroadcastHappy")
						{
							this.SatelliteBroadcastHappy(this.interactingAgent);
							base.RefreshButtons();
							return;
						}
					}
				}
				else if (buttonText == "PoisonWater")
				{
					this.PoisonWater(this.interactingAgent);
					base.RefreshButtons();
					return;
				}
			}
			else if (num != 2567840607U)
			{
				if (num == 2753216968U)
				{
					if (buttonText == "UnlockSafe")
					{
						this.UnlockSafe(this.interactingAgent);
						base.RefreshButtons();
						return;
					}
				}
			}
			else if (buttonText == "HackElection")
			{
				this.HackElection(this.interactingAgent);
				base.RefreshButtons();
				return;
			}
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
			return;
		}
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("Doors", "Off", causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoors");
		this.justOpenedDoors = true;
		base.StartCoroutine(this.JustDidAction());
	}

	public void CloseDoors(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("Doors", "On", causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoors");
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
						water.SpreadPoisonStart(null, false, causerAgent);
					}
					water.effectContents.Add("Poisoned");
					water.poisonedWholeLevel = true;
					water.causerAgent = causerAgent;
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
		this.canPoison = false;
	}

	public void ReleaseGas(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "GasVent" && base.startingChunk == objectReal.startingChunk)
				{
					GasVent gasVent = (GasVent)objectReal;
					gasVent.contents.Add("Poisoned");
					gasVent.releasedGas = true;
				}
			}
			base.SwitchLinkOperate("GasVents", null, causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "ReleaseGas");
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal2 = this.gc.objectRealList[j];
			if (objectReal2.objectName == "GasVent" && base.startingChunk == objectReal2.startingChunk)
			{
				((GasVent)objectReal2).releasedGas = true;
			}
		}
	}

	public void TurnOffGas(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "GasVent" && base.startingChunk == objectReal.startingChunk)
				{
					GasVent gasVent = (GasVent)objectReal;
					if (!gasVent.stoppedGas)
					{
						gasVent.TurnOffGas();
					}
				}
			}
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOffGas");
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal2 = this.gc.objectRealList[j];
			if (objectReal2.objectName == "GasVent" && base.startingChunk == objectReal2.startingChunk)
			{
				GasVent gasVent2 = (GasVent)objectReal2;
				if (!gasVent2.stoppedGas)
				{
					gasVent2.TurnOffGas();
				}
			}
		}
	}

	public void OpenTrapDoors(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("TrapDoors", null, causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "OpenTrapDoors");
	}

	public void OperateCrushers(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			base.SwitchLinkOperate("CrushersOperate", null, causerAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "OperateCrushers");
	}

	public void SatelliteBroadcast(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "SatelliteDish" && (base.startingChunk == objectReal.startingChunk || (base.startingSector == objectReal.startingSector && base.startingSector != 0)))
				{
					((SatelliteDish)objectReal).SatelliteBroadcast();
					break;
				}
			}
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "SatelliteBroadcast");
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal2 = this.gc.objectRealList[j];
			if (objectReal2.objectName == "SatelliteDish" && (base.startingChunk == objectReal2.startingChunk || (base.startingSector == objectReal2.startingSector && base.startingSector != 0)))
			{
				((SatelliteDish)objectReal2).broadcasted = true;
				return;
			}
		}
	}

	public void SatelliteBroadcastHappy(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "SatelliteDish" && (base.startingChunk == objectReal.startingChunk || (base.startingSector == objectReal.startingSector && base.startingSector != 0)))
				{
					((SatelliteDish)objectReal).SatelliteBroadcastHappy();
					return;
				}
			}
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "SatelliteBroadcastHappy");
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal2 = this.gc.objectRealList[j];
			if (objectReal2.objectName == "SatelliteDish" && (base.startingChunk == objectReal2.startingChunk || (base.startingSector == objectReal2.startingSector && base.startingSector != 0)))
			{
				((SatelliteDish)objectReal2).broadcastedHappy = true;
				return;
			}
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
			base.SwitchLinkOperate("FlameGrates", "Off", this.interactingAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOffSecuritySystem");
		this.justTurnedOffSecuritySystem = true;
		base.StartCoroutine(this.JustDidAction());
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
			base.SwitchLinkOperate("FlameGrates", "On", this.interactingAgent);
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOnSecuritySystem");
		this.justTurnedOnSecuritySystem = true;
		base.StartCoroutine(this.JustDidAction());
	}

	public void UnlockSafe(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "Safe" && base.startingChunk == objectReal.startingChunk)
				{
					((Safe)objectReal).UnlockSafe();
				}
			}
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "UnlockSafe");
		this.justUnlockedSafe = true;
		base.StartCoroutine(this.JustDidAction());
	}

	public void InstallMalware(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			this.gc.quests.AddBigQuestPoints(causerAgent, "InstallMalware");
			this.gc.audioHandler.Play(this, "InstallMalware");
			bool flag = false;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				if (this.gc.agentList[i].copBot)
				{
					flag = true;
				}
			}
			if (flag)
			{
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					if (this.gc.agentList[j].copBot)
					{
						this.gc.agentList[j].oma.securityType = this.gc.agentList[j].oma.convertSecurityTypeToInt("Laptop");
						this.gc.agentList[j].agentSecurityBeams.RemoveThenSpawnParticles("");
					}
				}
				this.gc.spawnerMain.SpawnEnforcer(causerAgent, null, this.gc.elevatorDown, "InstallMalware", this.tr.position);
			}
			else
			{
				this.gc.spawnerMain.SpawnEnforcer(causerAgent, null, this.gc.elevatorDown, "InstallMalware", this.tr.position);
				this.gc.spawnerMain.SpawnEnforcer(causerAgent, null, this.gc.elevatorUp, "InstallMalware", this.tr.position);
			}
			base.Say("CopBotsDeployed");
			this.installedMalware = true;
			return;
		}
		causerAgent.objectMult.ObjectAction(this.objectNetID, "InstallMalware");
		this.justInstalledMalware = true;
		base.StartCoroutine(this.JustDidAction());
	}

	public void HackElection(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.electionHacked = true;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].ChangeMainElectionScore(2);
			}
			return;
		}
		this.electionHacked = true;
		causerAgent.objectMult.ObjectAction(this.objectNetID, "HackElection");
	}

	private IEnumerator JustDidAction()
	{
		yield return new WaitForSeconds(0.1f);
		this.justOpenedDoors = false;
		this.justUnlockedSafe = false;
		this.justTurnedOffSecuritySystem = false;
		this.justTurnedOnSecuritySystem = false;
		this.justInstalledMalware = false;
		yield break;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myAction);
			if (num <= 893091728U)
			{
				if (num <= 375063980U)
				{
					if (num != 134955807U)
					{
						if (num != 142137799U)
						{
							if (num == 375063980U)
							{
								if (myAction == "TurnOnSecuritySystem")
								{
									this.TurnOnSecuritySystem(causerAgent);
								}
							}
						}
						else if (myAction == "ReleaseGas")
						{
							this.ReleaseGas(causerAgent);
						}
					}
					else if (myAction == "InstallMalware")
					{
						this.InstallMalware(causerAgent);
					}
				}
				else if (num <= 843698670U)
				{
					if (num != 836363216U)
					{
						if (num == 843698670U)
						{
							if (myAction == "OperateCrushers")
							{
								this.OperateCrushers(causerAgent);
							}
						}
					}
					else if (myAction == "CloseDoors")
					{
						this.CloseDoors(causerAgent);
					}
				}
				else if (num != 873977507U)
				{
					if (num == 893091728U)
					{
						if (myAction == "TurnOffGas")
						{
							this.TurnOffGas(causerAgent);
						}
					}
				}
				else if (myAction == "OpenTrapDoors")
				{
					this.OpenTrapDoors(causerAgent);
				}
			}
			else if (num <= 2296024978U)
			{
				if (num != 1612085165U)
				{
					if (num != 1842375968U)
					{
						if (num == 2296024978U)
						{
							if (myAction == "OpenDoors")
							{
								this.OpenDoors(causerAgent);
							}
						}
					}
					else if (myAction == "TurnOffSecuritySystem")
					{
						this.TurnOffSecuritySystem(causerAgent);
					}
				}
				else if (myAction == "SatelliteBroadcast")
				{
					this.SatelliteBroadcast(causerAgent);
				}
			}
			else if (num <= 2522037513U)
			{
				if (num != 2399958652U)
				{
					if (num == 2522037513U)
					{
						if (myAction == "SatelliteBroadcastHappy")
						{
							this.SatelliteBroadcastHappy(causerAgent);
						}
					}
				}
				else if (myAction == "PoisonWater")
				{
					this.PoisonWater(causerAgent);
				}
			}
			else if (num != 2567840607U)
			{
				if (num == 2753216968U)
				{
					if (myAction == "UnlockSafe")
					{
						this.UnlockSafe(causerAgent);
					}
				}
			}
			else if (myAction == "HackElection")
			{
				this.HackElection(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			base.DestroyMe(damagerObject);
			if (this.gc.serverPlayer)
			{
				if (this.lastHitByAgent != null)
				{
					this.gc.spawnerMain.SpawnNoise(this.lastHitByAgent.tr.position, 4f, this, "Alarm", this.lastHitByAgent);
				}
				else
				{
					this.gc.spawnerMain.SpawnNoise(this.tr.position, 4f, this, "Alarm");
				}
			}
			if (!this.gc.cinematic && this.gc.levelType != "Tutorial" && base.functional)
			{
				this.gc.audioHandler.Play(this, "SecurityCamSpot");
			}
			this.MakeNonFunctional(damagerObject);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			base.DestroyLightReal();
			this.gc.audioHandler.Play(this, "SecurityShutdown");
			this.gc.audioHandler.StopSoundsOnDeath(this);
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
				base.functional = false;
				Debug.Log("You broke the computer!");
			}
			return true;
		}
		return false;
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.canBeUsedOnComputer && base.functional;
	}

	public void AnimationSequence()
	{
		if (!this.destroying && base.direction != "N" && this.activeObject && !this.notInOriginalLocation && this.spawnedShadow && this.onCamera)
		{
			this.animationCountdown -= Time.deltaTime;
			if (base.direction != "S")
			{
				string direction = base.direction;
			}
			if (this.animationCountdown <= 0f)
			{
				if (this.animationFrame == 0 && base.functional)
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
}
