using System;
using System.Collections;
using UnityEngine;

public class SkillPoints : MonoBehaviour
{
	private GameController gc;

	private Agent agent;

	public int levelsGained;

	public bool justGainedLevel;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
	}

	public void RevertAllVars()
	{
		this.levelsGained = 0;
		this.justGainedLevel = false;
	}

	public void AddPoints(string pointsType)
	{
		this.AddPoints(pointsType, 1);
	}

	public void AddPoints(string pointsType, int extraNum)
	{
		if (this.agent.isPlayer > 0 && !this.gc.mainGUI.questNotification.gameIsOver && !this.gc.levelTransitioning)
		{
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer && !this.agent.localPlayer)
				{
					this.agent.objectMult.CallRpcAddSkillPoints(pointsType, extraNum);
					return;
				}
				if (!this.gc.serverPlayer && !this.agent.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && this.gc.mainGUI.doingInitialCharacterSelect)
				{
					return;
				}
			}
			base.StartCoroutine(this.AddPointsLate(pointsType, extraNum));
		}
	}

	public IEnumerator AddPointsLate(string pointsType, int extraNum)
	{
		if (pointsType == "DestructionPoints" || pointsType == "DestructionPoints2" || pointsType == "FireExtinguishPoints")
		{
			yield return null;
		}
		else
		{
			yield return new WaitForSeconds(0.3f);
		}
		if (Time.timeScale == 0f && !this.gc.multiplayerMode)
		{
			while (Time.timeScale == 0f)
			{
				yield return null;
			}
			yield return new WaitForSeconds(0.2f);
		}
		int myPoints = 0;
		bool dontShowOnUI = false;
		switch (pointsType)
		{
		case "KillPoints":
			myPoints = 50;
			break;
		case "KillPointsInnocent":
			if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -20;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = 0;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -40;
			}
			else
			{
				myPoints = 10;
			}
			break;
		case "KnockOutPoints":
			myPoints = 75;
			break;
		case "KnockOutPointsInnocent":
			if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -20;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = 0;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -40;
			}
			else
			{
				myPoints = 10;
			}
			break;
		case "KillPointsRival":
			myPoints = 150;
			break;
		case "KnockOutPointsRival":
			myPoints = 150;
			break;
		case "ArrestedPoints":
			myPoints = 100;
			break;
		case "ArrestedPointsInnocent":
			if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -40;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = 0;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -80;
			}
			else
			{
				myPoints = 10;
			}
			break;
		case "IndirectlyKill":
			myPoints = 30;
			break;
		case "IndirectlyKillInnocent":
			if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -15;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = 0;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
			{
				myPoints = -30;
			}
			else
			{
				myPoints = 10;
			}
			break;
		case "IndirectlyKillRival":
			myPoints = 90;
			break;
		case "FindTreasure":
			myPoints = 100;
			this.gc.stats.AddToStat(this.agent, "TreasuresFound", 1);
			break;
		case "FreedSlave":
			myPoints = 50 * extraNum;
			if (extraNum > 1)
			{
				pointsType = "FreedSlaves";
			}
			break;
		case "FreedPrisoner":
			myPoints = 20 * extraNum;
			if (extraNum > 1)
			{
				pointsType = "FreedPrisoners";
			}
			break;
		case "Enslaved":
			myPoints = 30;
			break;
		case "Joke":
			myPoints = 30 * extraNum;
			break;
		case "StealPoints":
			if (extraNum == 1)
			{
				myPoints = 10;
			}
			else if (extraNum == 2)
			{
				myPoints = 20;
			}
			else if (extraNum == 3)
			{
				myPoints = 30;
			}
			break;
		case "StealPointsNegative":
			if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
			{
				if (extraNum == 1)
				{
					myPoints = -5;
				}
				else if (extraNum == 2)
				{
					myPoints = -10;
				}
				else if (extraNum == 3)
				{
					myPoints = -15;
				}
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
			{
				myPoints = 0;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
			{
				if (extraNum == 1)
				{
					myPoints = -10;
				}
				else if (extraNum == 2)
				{
					myPoints = -20;
				}
				else if (extraNum == 3)
				{
					myPoints = -30;
				}
			}
			else if (extraNum == 1)
			{
				myPoints = 10;
			}
			else if (extraNum == 2)
			{
				myPoints = 20;
			}
			else if (extraNum == 3)
			{
				myPoints = 30;
			}
			break;
		case "PickpocketPoints":
			if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
			{
				myPoints = -10;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
			{
				myPoints = 0;
			}
			else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
			{
				myPoints = -15;
			}
			else
			{
				myPoints = 15;
			}
			break;
		case "LockpickPoints":
			myPoints = 20;
			break;
		case "UnlockSafePoints":
			myPoints = 20;
			break;
		case "DisarmDetonatorPoints":
			myPoints = 20;
			break;
		case "HackPoints":
			myPoints = 20;
			break;
		case "RemoveWindowPoints":
			myPoints = 20;
			break;
		case "PoisonAirPoints":
			myPoints = 20;
			break;
		case "TamperGeneratorPoints":
			myPoints = 20;
			break;
		case "TamperPoliceBoxPoints":
			myPoints = 20;
			break;
		case "TamperLaserEmitterPoints":
			myPoints = 20;
			break;
		case "TamperSatelliteDishPoints":
			myPoints = 20;
			break;
		case "RemoveSlaveHelmetPoints":
			myPoints = 20;
			break;
		case "DestructionPoints":
			myPoints = 1;
			dontShowOnUI = true;
			break;
		case "DestructionPoints2":
			myPoints = 2;
			dontShowOnUI = true;
			break;
		case "FireExtinguishPoints":
			myPoints = 5;
			dontShowOnUI = true;
			break;
		case "ShakedownPoints":
			myPoints = 100;
			break;
		case "ShakedownFailPoints":
			myPoints = -100;
			break;
		case "WonElectionPoints":
			myPoints = 1000;
			break;
		case "NotAlertedBonus":
			myPoints = 100;
			break;
		case "NoKillBonus":
			myPoints = 100;
			break;
		case "CompleteMission":
			if (extraNum == 1)
			{
				myPoints = 300;
			}
			else if (extraNum == 2)
			{
				myPoints = 300;
			}
			else if (extraNum == 3)
			{
				myPoints = 300;
			}
			else if (extraNum == 4)
			{
				myPoints = 300;
			}
			else if (extraNum == 5)
			{
				myPoints = 300;
			}
			break;
		case "CompleteMissionReduced":
			if (extraNum == 1)
			{
				myPoints = 150;
			}
			else if (extraNum == 2)
			{
				myPoints = 150;
			}
			else if (extraNum == 3)
			{
				myPoints = 150;
			}
			else if (extraNum == 4)
			{
				myPoints = 150;
			}
			else if (extraNum == 5)
			{
				myPoints = 150;
			}
			break;
		case "CompleteMissionFindBombs":
			myPoints = 700;
			break;
		case "TwoPlayerWinner1":
			myPoints = 200;
			break;
		case "TwoPlayerWinner2":
			myPoints = 200;
			break;
		case "Destruction":
			myPoints = 200;
			break;
		case "NoDestruction":
			myPoints = 200;
			break;
		case "StoleLots":
			myPoints = 200;
			break;
		case "OnlyFists":
			myPoints = 200;
			break;
		case "NoGuns":
			myPoints = 200;
			break;
		case "NoAngerLevel":
			myPoints = 100;
			break;
		case "NoKillLevel":
			myPoints = 100;
			break;
		case "Massacre":
			myPoints = 100;
			break;
		case "ManySleeping":
			myPoints = 100;
			break;
		case "TimeBonus":
			myPoints = 100;
			break;
		case "NoDamageTaken":
			myPoints = 100;
			break;
		case "ElectabilityBonus":
			myPoints = 100;
			break;
		case "KilledRobot":
			myPoints = 1000;
			break;
		case "BigQuestBonusFloor":
			myPoints = 300;
			break;
		case "BigQuestBonusSlums":
			myPoints = 500;
			break;
		case "BigQuestBonusIndustrial":
			myPoints = 500;
			break;
		case "BigQuestBonusPark":
			myPoints = 500;
			break;
		case "BigQuestBonusDowntown":
			myPoints = 500;
			break;
		case "BigQuestBonusUptown":
			myPoints = 500;
			break;
		case "BigQuestBonusGame":
			myPoints = 1000;
			break;
		}
		if (myPoints != 0)
		{
			if (myPoints > 0)
			{
				if (this.agent.statusEffects.hasTrait("MoreSkillPoints"))
				{
					myPoints = (int)((float)myPoints * 1.3f);
				}
				if (this.agent.statusEffects.hasTrait("MoreSkillPoints2"))
				{
					myPoints = (int)((float)myPoints * 1.5f);
				}
			}
			float num2 = 0.075f;
			int num3 = Mathf.Clamp(this.gc.sessionDataBig.curLevelEndless, 1, 16);
			if (this.gc.sessionDataBig.challenges.Contains("QuickGame"))
			{
				num2 *= 1.5f;
				num3 = Mathf.Clamp(this.gc.sessionDataBig.curLevelEndless, 1, 11);
			}
			myPoints = (int)((float)myPoints * (1f + (float)(num3 - 1) * num2));
			this.gc.sessionData.skillPoints[this.agent.isPlayer] += myPoints;
			Color32 color;
			if (myPoints < 0)
			{
				color = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);
				if (this.gc.sessionData.skillPoints[this.agent.isPlayer] < this.findLevelThreshold(this.gc.sessionData.skillLevel[this.agent.isPlayer] - 1))
				{
					this.gc.sessionData.skillPoints[this.agent.isPlayer] = this.findLevelThreshold(this.gc.sessionData.skillLevel[this.agent.isPlayer] - 1);
				}
			}
			else
			{
				color = new Color32(byte.MaxValue, 216, 0, byte.MaxValue);
			}
			if (this.gc.sessionData.skillPoints[this.agent.isPlayer] >= this.findLevelThreshold(this.gc.sessionData.skillLevel[this.agent.isPlayer]))
			{
				this.gc.audioHandler.Play(this.agent, "LevelUp");
				if (this.agent.isPlayer == 1)
				{
					this.gc.alienFX.GainLevel();
				}
				this.gc.sessionData.skillLevel[this.agent.isPlayer]++;
				this.levelsGained++;
				this.gc.sessionData.levelsGained[this.agent.isPlayer]++;
				this.justGainedLevel = true;
				base.StartCoroutine(this.CancelJustGainedLevel());
				if (this.gc.unlocks.CanDoUnlocks())
				{
					if (this.agent.statusEffects.hasTrait("MoreSkillPoints2"))
					{
						this.gc.unlocks.AddNuggets(2);
						this.gc.spawnerMain.SpawnStatusText(this.agent, "ItemPickupSlower", "Nuggets", "Item", "Add2Nuggets", string.Empty);
					}
					else
					{
						this.gc.unlocks.AddNuggets(3);
						this.gc.spawnerMain.SpawnStatusText(this.agent, "ItemPickupSlower", "Nuggets", "Item", "Add3Nuggets", string.Empty);
					}
				}
				this.agent.objectMult.SendChatAnnouncement("LevelUp", this.gc.sessionData.skillLevel[this.agent.isPlayer].ToString(), string.Empty);
				if (this.agent.localPlayer)
				{
					this.agent.skillBar.dTr.localScale = new Vector3(0f, this.agent.skillBar.dTr.localScale.y, this.agent.skillBar.dTr.localScale.z);
				}
				if (!this.agent.finishedLevel)
				{
					this.gc.spawnerMain.SpawnStatusText(this.agent, "LevelUp", "LevelUp", "Interface");
				}
				if (this.agent.statusEffects.hasTrait("IncreaseStatEvery2Levels"))
				{
					Agent agent = this.agent;
					if (this.agent.possessing || this.agent.transforming)
					{
						if (!this.gc.multiplayerMode)
						{
							if (this.agent.isPlayer == 1)
							{
								agent = this.gc.backupAgent1;
							}
							if (this.agent.isPlayer == 2)
							{
								agent = this.gc.backupAgent2;
							}
							if (this.agent.isPlayer == 3)
							{
								agent = this.gc.backupAgent3;
							}
							if (this.agent.isPlayer == 4)
							{
								agent = this.gc.backupAgent4;
							}
						}
						else
						{
							if (this.agent.playerColor == 1)
							{
								agent = this.gc.backupAgent1;
							}
							if (this.agent.playerColor == 2)
							{
								agent = this.gc.backupAgent2;
							}
							if (this.agent.playerColor == 3)
							{
								agent = this.gc.backupAgent3;
							}
							if (this.agent.playerColor == 4)
							{
								agent = this.gc.backupAgent4;
							}
						}
					}
					if (this.gc.sessionData.skillLevel[this.agent.isPlayer] % 2 == 0 && (agent.strengthStatMod != 3 || agent.enduranceStatMod != 3 || agent.accuracyStatMod != 3 || agent.speedStatMod != 3))
					{
						string text;
						bool flag;
						do
						{
							text = this.gc.Choose<string>("Strength", "Endurance", new string[] { "Accuracy", "Speed" });
							flag = true;
							if (text == "Strength" && agent.strengthStatMod == 3)
							{
								flag = false;
							}
							else if (text == "Endurance" && agent.enduranceStatMod == 3)
							{
								flag = false;
							}
							else if (text == "Accuracy" && agent.accuracyStatMod == 3)
							{
								flag = false;
							}
							else if (text == "Speed" && agent.speedStatMod == 3)
							{
								flag = false;
							}
						}
						while (!flag);
						if (text != null)
						{
							if (!(text == "Strength"))
							{
								if (!(text == "Endurance"))
								{
									if (!(text == "Accuracy"))
									{
										if (text == "Speed")
										{
											agent.SetSpeed(agent.speedStatMod + 1, true);
											this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Speed", "BuffSpecial", string.Empty);
										}
									}
									else
									{
										agent.SetAccuracy(agent.accuracyStatMod + 1, true);
										this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Accuracy", "BuffSpecial", string.Empty);
									}
								}
								else
								{
									agent.SetEndurance(agent.enduranceStatMod + 1, true);
									this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Endurance", "BuffSpecial", string.Empty);
								}
							}
							else
							{
								agent.SetStrength(agent.strengthStatMod + 1, true);
								this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Strength", "BuffSpecial", string.Empty);
							}
						}
					}
				}
				if (this.agent.health > 0f && !this.gc.menuGUI.demoOver)
				{
					if (this.agent.possessing)
					{
						if (!this.gc.multiplayerMode)
						{
							if (this.agent.isPlayer == 1)
							{
								this.gc.backupAgent1.health = this.gc.backupAgent1.healthMax;
							}
							if (this.agent.isPlayer == 2)
							{
								this.gc.backupAgent2.health = this.gc.backupAgent2.healthMax;
							}
							if (this.agent.isPlayer == 3)
							{
								this.gc.backupAgent3.health = this.gc.backupAgent3.healthMax;
							}
							if (this.agent.isPlayer == 4)
							{
								this.gc.backupAgent4.health = this.gc.backupAgent4.healthMax;
							}
						}
						else
						{
							if (this.agent.playerColor == 1)
							{
								this.gc.backupAgent1.health = this.gc.backupAgent1.healthMax;
							}
							if (this.agent.playerColor == 2)
							{
								this.gc.backupAgent2.health = this.gc.backupAgent2.healthMax;
							}
							if (this.agent.playerColor == 3)
							{
								this.gc.backupAgent3.health = this.gc.backupAgent3.healthMax;
							}
							if (this.agent.playerColor == 4)
							{
								this.gc.backupAgent4.health = this.gc.backupAgent4.healthMax;
							}
						}
						this.gc.spawnerMain.SpawnStatusText(this.agent, "HealthUpSlower", "FullHealth", "StatusEffect");
					}
					else
					{
						this.agent.statusEffects.ChangeHealth(this.agent.healthMax);
					}
				}
				else
				{
					this.agent.fullHealthAfterResurrect = true;
				}
				if (this.agent.localPlayer && !dontShowOnUI)
				{
					if (this.gc.fourPlayerMode)
					{
						this.SpawnSkillPointsStatusText(pointsType, myPoints);
					}
					else
					{
						this.agent.skillBar.StartChange(true);
						this.agent.skillBar.StartAnim(myPoints, pointsType, color);
					}
				}
				if (this.agent.completingBigQuestLevel)
				{
					this.gc.quests.SpawnBigQuestCompletedText2(this.agent, true);
				}
				else if (this.agent.failingBigQuestLevel)
				{
					this.gc.quests.SpawnBigQuestFailedText2(this.agent, true);
				}
			}
			else if (this.agent.localPlayer && !dontShowOnUI)
			{
				if (this.gc.fourPlayerMode)
				{
					this.SpawnSkillPointsStatusText(pointsType, myPoints);
					if (this.agent.completingBigQuestLevel)
					{
						this.gc.quests.SpawnBigQuestCompletedText2(this.agent, false);
					}
					else if (this.agent.failingBigQuestLevel)
					{
						this.gc.quests.SpawnBigQuestFailedText2(this.agent, false);
					}
				}
				else
				{
					this.agent.skillBar.StartChange(false);
					this.agent.skillBar.StartAnim(myPoints, pointsType, color);
				}
			}
			if (this.agent.localPlayer)
			{
				this.agent.skillBar.UpdateSkillText();
			}
		}
		yield break;
	}

	private IEnumerator CancelJustGainedLevel()
	{
		yield return new WaitForSeconds(0.1f);
		this.justGainedLevel = false;
		yield break;
	}

	public void SpawnSkillPointsStatusText(string pointsType, int myPoints)
	{
		string text = this.gc.nameDB.GetName(pointsType, "Interface");
		if (myPoints >= 0)
		{
			text = text + " +" + myPoints;
			this.gc.spawnerMain.SpawnStatusText(this.agent, "SkillPointsUp", pointsType, "SkillPointsUp", myPoints.ToString());
			Debug.Log(text);
		}
		else
		{
			text = text + " " + myPoints;
			this.gc.spawnerMain.SpawnStatusText(this.agent, "SkillPointsDown", pointsType, "SkillPointsDown", myPoints.ToString());
		}
	}

	public int findLevelThreshold(int skillLevel)
	{
		int num = 1000;
		if (this.gc.sessionDataBig.challenges.Contains("QuickGame"))
		{
			num = 800;
		}
		return num * (skillLevel * (skillLevel + 1) / 2);
	}

	public void RemoveTreasureVal(int treasureVal)
	{
		for (int i = 0; i < this.gc.itemList.Count; i++)
		{
			if (this.gc.itemList[i].invItem.treasureVal == treasureVal)
			{
				this.gc.itemList[i].invItem.treasureVal = 1;
			}
		}
		for (int j = 0; j < this.gc.chestList.Count; j++)
		{
			for (int k = 0; k < this.gc.chestList[j].objectInvDatabase.InvItemList.Count; k++)
			{
				if (this.gc.chestList[j].objectInvDatabase.InvItemList[k].treasureVal == treasureVal)
				{
					this.gc.chestList[j].objectInvDatabase.InvItemList[k].treasureVal = 1;
				}
			}
		}
	}
}
