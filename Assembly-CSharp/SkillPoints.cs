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
		int num = 0;
		bool flag = false;
		if (pointsType != null)
		{
			string text = pointsType;
			uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num2 <= 2224851757U)
			{
				if (num2 <= 1034297126U)
				{
					if (num2 <= 391521901U)
					{
						if (num2 <= 233136222U)
						{
							if (num2 != 20055918U)
							{
								if (num2 != 226905239U)
								{
									if (num2 == 233136222U)
									{
										if (text == "OnlyFists")
										{
											num = 200;
										}
									}
								}
								else if (text == "HackPoints")
								{
									num = 20;
								}
							}
							else if (text == "DestructionPoints2")
							{
								num = 2;
								flag = true;
							}
						}
						else if (num2 <= 302309030U)
						{
							if (num2 != 266265444U)
							{
								if (num2 == 302309030U)
								{
									if (text == "RemoveWindowPoints")
									{
										num = 20;
									}
								}
							}
							else if (text == "CompleteMission")
							{
								if (extraNum == 1)
								{
									num = 300;
								}
								else if (extraNum == 2)
								{
									num = 300;
								}
								else if (extraNum == 3)
								{
									num = 300;
								}
								else if (extraNum == 4)
								{
									num = 300;
								}
								else if (extraNum == 5)
								{
									num = 300;
								}
							}
						}
						else if (num2 != 390746297U)
						{
							if (num2 == 391521901U)
							{
								if (text == "BigQuestBonusUptown")
								{
									num = 500;
								}
							}
						}
						else if (text == "FreedPrisoner")
						{
							num = 20 * extraNum;
							if (extraNum > 1)
							{
								pointsType = "FreedPrisoners";
							}
						}
					}
					else if (num2 <= 798101160U)
					{
						if (num2 <= 687721318U)
						{
							if (num2 != 539589288U)
							{
								if (num2 == 687721318U)
								{
									if (text == "Joke")
									{
										num = 30 * extraNum;
									}
								}
							}
							else if (text == "KilledRobot")
							{
								num = 1000;
							}
						}
						else if (num2 != 735541396U)
						{
							if (num2 == 798101160U)
							{
								if (text == "TamperLaserEmitterPoints")
								{
									num = 20;
								}
							}
						}
						else if (text == "CompleteMissionFindBombs")
						{
							num = 700;
						}
					}
					else if (num2 <= 821443424U)
					{
						if (num2 != 809781728U)
						{
							if (num2 == 821443424U)
							{
								if (text == "PoisonAirPoints")
								{
									num = 20;
								}
							}
						}
						else if (text == "KillPointsInnocent")
						{
							if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
							{
								num = -20;
							}
							else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
							{
								num = 0;
							}
							else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
							{
								num = -40;
							}
							else
							{
								num = 10;
							}
						}
					}
					else if (num2 != 919928931U)
					{
						if (num2 == 1034297126U)
						{
							if (text == "ShakedownPoints")
							{
								num = 100;
							}
						}
					}
					else if (text == "Destruction")
					{
						num = 200;
					}
				}
				else if (num2 <= 1767895336U)
				{
					if (num2 <= 1517304539U)
					{
						if (num2 <= 1347139496U)
						{
							if (num2 != 1172715948U)
							{
								if (num2 == 1347139496U)
								{
									if (text == "DestructionPoints")
									{
										num = 1;
										flag = true;
									}
								}
							}
							else if (text == "Massacre")
							{
								num = 100;
							}
						}
						else if (num2 != 1364928961U)
						{
							if (num2 == 1517304539U)
							{
								if (text == "BigQuestBonusIndustrial")
								{
									num = 500;
								}
							}
						}
						else if (text == "NoKillBonus")
						{
							num = 100;
						}
					}
					else if (num2 <= 1620634872U)
					{
						if (num2 != 1600609228U)
						{
							if (num2 == 1620634872U)
							{
								if (text == "BigQuestBonusPark")
								{
									num = 500;
								}
							}
						}
						else if (text == "IndirectlyKillRival")
						{
							num = 90;
						}
					}
					else if (num2 != 1639911384U)
					{
						if (num2 == 1767895336U)
						{
							if (text == "StoleLots")
							{
								num = 200;
							}
						}
					}
					else if (text == "NotAlertedBonus")
					{
						num = 100;
					}
				}
				else if (num2 <= 1993835770U)
				{
					if (num2 <= 1783188031U)
					{
						if (num2 != 1770780398U)
						{
							if (num2 == 1783188031U)
							{
								if (text == "StealPoints")
								{
									if (extraNum == 1)
									{
										num = 10;
									}
									else if (extraNum == 2)
									{
										num = 20;
									}
									else if (extraNum == 3)
									{
										num = 30;
									}
								}
							}
						}
						else if (text == "RemoveSlaveHelmetPoints")
						{
							num = 20;
						}
					}
					else if (num2 != 1821840546U)
					{
						if (num2 == 1993835770U)
						{
							if (text == "KillPointsRival")
							{
								num = 150;
							}
						}
					}
					else if (text == "BigQuestBonusGame")
					{
						num = 1000;
					}
				}
				else if (num2 <= 2099748578U)
				{
					if (num2 != 2025477822U)
					{
						if (num2 == 2099748578U)
						{
							if (text == "CompleteMissionReduced")
							{
								if (extraNum == 1)
								{
									num = 150;
								}
								else if (extraNum == 2)
								{
									num = 150;
								}
								else if (extraNum == 3)
								{
									num = 150;
								}
								else if (extraNum == 4)
								{
									num = 150;
								}
								else if (extraNum == 5)
								{
									num = 150;
								}
							}
						}
					}
					else if (text == "ShakedownFailPoints")
					{
						num = -100;
					}
				}
				else if (num2 != 2164831119U)
				{
					if (num2 == 2224851757U)
					{
						if (text == "ElectabilityBonus")
						{
							num = 100;
						}
					}
				}
				else if (text == "FindTreasure")
				{
					num = 100;
					this.gc.stats.AddToStat(this.agent, "TreasuresFound", 1);
				}
			}
			else if (num2 <= 3206261214U)
			{
				if (num2 <= 2505558647U)
				{
					if (num2 <= 2430227880U)
					{
						if (num2 <= 2324378584U)
						{
							if (num2 != 2318162936U)
							{
								if (num2 == 2324378584U)
								{
									if (text == "KnockOutPointsInnocent")
									{
										if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
										{
											num = -20;
										}
										else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
										{
											num = 0;
										}
										else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
										{
											num = -40;
										}
										else
										{
											num = 10;
										}
									}
								}
							}
							else if (text == "StealPointsNegative")
							{
								if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
								{
									if (extraNum == 1)
									{
										num = -5;
									}
									else if (extraNum == 2)
									{
										num = -10;
									}
									else if (extraNum == 3)
									{
										num = -15;
									}
								}
								else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
								{
									num = 0;
								}
								else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
								{
									if (extraNum == 1)
									{
										num = -10;
									}
									else if (extraNum == 2)
									{
										num = -20;
									}
									else if (extraNum == 3)
									{
										num = -30;
									}
								}
								else if (extraNum == 1)
								{
									num = 10;
								}
								else if (extraNum == 2)
								{
									num = 20;
								}
								else if (extraNum == 3)
								{
									num = 30;
								}
							}
						}
						else if (num2 != 2418341435U)
						{
							if (num2 == 2430227880U)
							{
								if (text == "BigQuestBonusDowntown")
								{
									num = 500;
								}
							}
						}
						else if (text == "TwoPlayerWinner2")
						{
							num = 200;
						}
					}
					else if (num2 <= 2439000657U)
					{
						if (num2 != 2435119054U)
						{
							if (num2 == 2439000657U)
							{
								if (text == "NoAngerLevel")
								{
									num = 100;
								}
							}
						}
						else if (text == "TwoPlayerWinner1")
						{
							num = 200;
						}
					}
					else if (num2 != 2492055211U)
					{
						if (num2 == 2505558647U)
						{
							if (text == "UnlockSafePoints")
							{
								num = 20;
							}
						}
					}
					else if (text == "TimeBonus")
					{
						num = 100;
					}
				}
				else if (num2 <= 2656012214U)
				{
					if (num2 <= 2588928258U)
					{
						if (num2 != 2552502738U)
						{
							if (num2 == 2588928258U)
							{
								if (text == "IndirectlyKillInnocent")
								{
									if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
									{
										num = -15;
									}
									else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
									{
										num = 0;
									}
									else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
									{
										num = -30;
									}
									else
									{
										num = 10;
									}
								}
							}
						}
						else if (text == "FireExtinguishPoints")
						{
							num = 5;
							flag = true;
						}
					}
					else if (num2 != 2652623994U)
					{
						if (num2 == 2656012214U)
						{
							if (text == "BigQuestBonusFloor")
							{
								num = 300;
							}
						}
					}
					else if (text == "KnockOutPoints")
					{
						num = 75;
					}
				}
				else if (num2 <= 2770989888U)
				{
					if (num2 != 2674112991U)
					{
						if (num2 == 2770989888U)
						{
							if (text == "ArrestedPointsInnocent")
							{
								if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility)
								{
									num = -40;
								}
								else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility)
								{
									num = 0;
								}
								else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility)
								{
									num = -80;
								}
								else
								{
									num = 10;
								}
							}
						}
					}
					else if (text == "WonElectionPoints")
					{
						num = 1000;
					}
				}
				else if (num2 != 2971833368U)
				{
					if (num2 == 3206261214U)
					{
						if (text == "TamperGeneratorPoints")
						{
							num = 20;
						}
					}
				}
				else if (text == "LockpickPoints")
				{
					num = 20;
				}
			}
			else if (num2 <= 3770943899U)
			{
				if (num2 <= 3686881786U)
				{
					if (num2 <= 3370779816U)
					{
						if (num2 != 3217470354U)
						{
							if (num2 == 3370779816U)
							{
								if (text == "FreedSlave")
								{
									num = 50 * extraNum;
									if (extraNum > 1)
									{
										pointsType = "FreedSlaves";
									}
								}
							}
						}
						else if (text == "KnockOutPointsRival")
						{
							num = 150;
						}
					}
					else if (num2 != 3610073037U)
					{
						if (num2 == 3686881786U)
						{
							if (text == "TamperSatelliteDishPoints")
							{
								num = 20;
							}
						}
					}
					else if (text == "PickpocketPoints")
					{
						if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("LessArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
						{
							num = -10;
						}
						else if (this.agent.statusEffects.hasTrait("TheLaw") && this.agent.statusEffects.hasTrait("NoArrestXPLoss") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
						{
							num = 0;
						}
						else if (this.agent.statusEffects.hasTrait("TheLaw") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
						{
							num = -15;
						}
						else
						{
							num = 15;
						}
					}
				}
				else if (num2 <= 3747458254U)
				{
					if (num2 != 3724831570U)
					{
						if (num2 == 3747458254U)
						{
							if (text == "NoDestruction")
							{
								num = 200;
							}
						}
					}
					else if (text == "ArrestedPoints")
					{
						num = 100;
					}
				}
				else if (num2 != 3753804526U)
				{
					if (num2 == 3770943899U)
					{
						if (text == "ManySleeping")
						{
							num = 100;
						}
					}
				}
				else if (text == "BigQuestBonusSlums")
				{
					num = 500;
				}
			}
			else if (num2 <= 3926444664U)
			{
				if (num2 <= 3873726616U)
				{
					if (num2 != 3872790834U)
					{
						if (num2 == 3873726616U)
						{
							if (text == "TamperPoliceBoxPoints")
							{
								num = 20;
							}
						}
					}
					else if (text == "KillPoints")
					{
						num = 50;
					}
				}
				else if (num2 != 3889511020U)
				{
					if (num2 == 3926444664U)
					{
						if (text == "IndirectlyKill")
						{
							num = 30;
						}
					}
				}
				else if (text == "NoKillLevel")
				{
					num = 100;
				}
			}
			else if (num2 <= 4071455214U)
			{
				if (num2 != 3980654401U)
				{
					if (num2 == 4071455214U)
					{
						if (text == "NoDamageTaken")
						{
							num = 100;
						}
					}
				}
				else if (text == "NoGuns")
				{
					num = 200;
				}
			}
			else if (num2 != 4183465247U)
			{
				if (num2 == 4230560354U)
				{
					if (text == "DisarmDetonatorPoints")
					{
						num = 20;
					}
				}
			}
			else if (text == "Enslaved")
			{
				num = 30;
			}
		}
		if (num != 0)
		{
			if (num > 0)
			{
				if (this.agent.statusEffects.hasTrait("MoreSkillPoints"))
				{
					num = (int)((float)num * 1.3f);
				}
				if (this.agent.statusEffects.hasTrait("MoreSkillPoints2"))
				{
					num = (int)((float)num * 1.5f);
				}
			}
			float num3 = 0.075f;
			int num4 = Mathf.Clamp(this.gc.sessionDataBig.curLevelEndless, 1, 16);
			if (this.gc.sessionDataBig.challenges.Contains("QuickGame"))
			{
				num3 *= 1.5f;
				num4 = Mathf.Clamp(this.gc.sessionDataBig.curLevelEndless, 1, 11);
			}
			num = (int)((float)num * (1f + (float)(num4 - 1) * num3));
			this.gc.sessionData.skillPoints[this.agent.isPlayer] += num;
			Color32 color;
			if (num < 0)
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
						this.gc.spawnerMain.SpawnStatusText(this.agent, "ItemPickupSlower", "Nuggets", "Item", "Add2Nuggets", "");
					}
					else
					{
						this.gc.unlocks.AddNuggets(3);
						this.gc.spawnerMain.SpawnStatusText(this.agent, "ItemPickupSlower", "Nuggets", "Item", "Add3Nuggets", "");
					}
				}
				this.agent.objectMult.SendChatAnnouncement("LevelUp", this.gc.sessionData.skillLevel[this.agent.isPlayer].ToString(), "");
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
						string text2;
						bool flag2;
						do
						{
							text2 = this.gc.Choose<string>("Strength", "Endurance", new string[] { "Accuracy", "Speed" });
							flag2 = true;
							if (text2 == "Strength" && agent.strengthStatMod == 3)
							{
								flag2 = false;
							}
							else if (text2 == "Endurance" && agent.enduranceStatMod == 3)
							{
								flag2 = false;
							}
							else if (text2 == "Accuracy" && agent.accuracyStatMod == 3)
							{
								flag2 = false;
							}
							else if (text2 == "Speed" && agent.speedStatMod == 3)
							{
								flag2 = false;
							}
						}
						while (!flag2);
						if (text2 != null)
						{
							if (!(text2 == "Strength"))
							{
								if (!(text2 == "Endurance"))
								{
									if (!(text2 == "Accuracy"))
									{
										if (text2 == "Speed")
										{
											agent.SetSpeed(agent.speedStatMod + 1, true);
											this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Speed", "BuffSpecial", "");
										}
									}
									else
									{
										agent.SetAccuracy(agent.accuracyStatMod + 1, true);
										this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Accuracy", "BuffSpecial", "");
									}
								}
								else
								{
									agent.SetEndurance(agent.enduranceStatMod + 1, true);
									this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Endurance", "BuffSpecial", "");
								}
							}
							else
							{
								agent.SetStrength(agent.strengthStatMod + 1, true);
								this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Strength", "BuffSpecial", "");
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
				if (this.agent.localPlayer && !flag)
				{
					if (this.gc.fourPlayerMode)
					{
						this.SpawnSkillPointsStatusText(pointsType, num);
					}
					else
					{
						this.agent.skillBar.StartChange(true);
						this.agent.skillBar.StartAnim(num, pointsType, color);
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
			else if (this.agent.localPlayer && !flag)
			{
				if (this.gc.fourPlayerMode)
				{
					this.SpawnSkillPointsStatusText(pointsType, num);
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
					this.agent.skillBar.StartAnim(num, pointsType, color);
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
			text = text + " +" + myPoints.ToString();
			this.gc.spawnerMain.SpawnStatusText(this.agent, "SkillPointsUp", pointsType, "SkillPointsUp", myPoints.ToString());
			Debug.Log(text);
			return;
		}
		text = text + " " + myPoints.ToString();
		this.gc.spawnerMain.SpawnStatusText(this.agent, "SkillPointsDown", pointsType, "SkillPointsDown", myPoints.ToString());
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
