using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemFunctions
{
	private GameController gc;

	public void MyStart()
	{
		if (this.gc == null)
		{
			this.gc = GameController.gameController;
		}
	}

	public void UseItem(InvItem item, Agent agent)
	{
		this.MyStart();
		if (agent.ghost)
		{
			this.gc.audioHandler.Play(agent, "CantDo");
			return;
		}
		if (agent.statusEffects.hasTrait("CantInteract") && item.itemType != "Food")
		{
			agent.SayDialogue("CantInteract");
			this.gc.audioHandler.Play(agent, "CantDo");
			return;
		}
		if (agent.localPlayer)
		{
			if (!agent.inventory.HasItem(item.invItemName))
			{
				if (agent.inventory.equippedSpecialAbility == null)
				{
					return;
				}
				if (agent.inventory.equippedSpecialAbility.invItemName != item.invItemName)
				{
					return;
				}
			}
			if ((item.Categories.Contains("Usable") || item.itemType == "Consumable") && !item.used)
			{
				item.used = true;
				if (agent.isPlayer > 0)
				{
					this.gc.sessionData.endStats[agent.isPlayer].itemsUsed++;
				}
			}
		}
		string invItemName = item.invItemName;
		if (invItemName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
			if (num <= 2082964528U)
			{
				if (num <= 835154271U)
				{
					if (num <= 225907190U)
					{
						if (num <= 119705372U)
						{
							if (num <= 39253367U)
							{
								if (num != 23461952U)
								{
									if (num == 39253367U)
									{
										if (invItemName == "Blindenizer")
										{
											if (!this.gc.serverPlayer)
											{
												agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
											}
											else
											{
												for (int i = 0; i < this.gc.agentList.Count; i++)
												{
													Agent agent2 = this.gc.agentList[i];
													if (agent2.isPlayer == 0)
													{
														agent2.statusEffects.AddStatusEffect("BadVision");
													}
												}
												this.gc.audioHandler.Play(agent, "UseBlindenizer");
											}
											if (agent.localPlayer)
											{
												item.database.SubtractFromItemCount(item, 1);
												this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
												this.gc.playerAgent.objectMult.SpawnScreenEffect("Blindenizer");
												this.UseItemAnim(item, agent);
											}
										}
									}
								}
								else if (invItemName == "Fud")
								{
									if (agent.statusEffects.hasTrait("OilRestoresHealth"))
									{
										agent.SayDialogue("OnlyOilGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
									{
										agent.SayDialogue("OnlyBloodGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.electronic)
									{
										agent.SayDialogue("OnlyChargeGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
									{
										agent.SayDialogue("OnlyCannibalizeGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.health == agent.healthMax)
									{
										agent.SayDialogue("HealthFullCantUseItem");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else
									{
										int num2 = this.DetermineHealthChange(item, agent);
										agent.statusEffects.ChangeHealth((float)num2);
										if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
										{
											this.GiveFollowersHealth(agent, num2);
										}
										item.database.SubtractFromItemCount(item, 1);
										this.gc.audioHandler.Play(agent, "UseFood");
										this.UseItemAnim(item, agent);
									}
								}
							}
							else if (num != 93289241U)
							{
								if (num == 119705372U)
								{
									if (invItemName == "ExplosiveStimulator")
									{
										bool flag = false;
										for (int j = 0; j < this.gc.playerAgentList.Count; j++)
										{
											if (this.gc.playerAgentList[j].oma.explosiveStimulatorRunning)
											{
												flag = true;
												break;
											}
										}
										if (flag)
										{
											agent.SayDialogue("CantUseExplosiveStimulator");
											this.gc.audioHandler.Play(agent, "CantDo");
										}
										else
										{
											List<PlayfieldObject> list = new List<PlayfieldObject>();
											for (int k = 0; k < this.gc.objectRealList.Count; k++)
											{
												ObjectReal objectReal = this.gc.objectRealList[k];
												if (objectReal.canExplosiveStimulate && Vector2.Distance(agent.tr.position, objectReal.tr.position) < 10f)
												{
													list.Add(objectReal);
												}
											}
											for (int l = 0; l < this.gc.agentList.Count; l++)
											{
											}
											for (int m = 0; m < list.Count; m++)
											{
												PlayfieldObject playfieldObject = list[m];
												int num3 = global::UnityEngine.Random.Range(m, list.Count);
												list[m] = list[num3];
												list[num3] = playfieldObject;
											}
											if (list.Count > 0)
											{
												if (this.gc.serverPlayer)
												{
													agent.StartCoroutine(agent.agentInteractions.UseExplosiveStimulator(agent, list));
												}
												else
												{
													agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
												}
												if (agent.localPlayer)
												{
													item.database.SubtractFromItemCount(item, 1);
													this.UseItemAnim(item, agent);
													this.gc.audioHandler.Play(agent, "UseExplosiveStimulator");
												}
											}
											else if (agent.localPlayer)
											{
												agent.SayDialogue("CantUseExplosiveStimulator2");
												this.gc.audioHandler.Play(agent, "CantDo");
											}
										}
									}
								}
							}
							else if (invItemName == "Necronomicon")
							{
								if (agent.CanHaveMoreFollowers(true))
								{
									ObjectReal objectReal2 = null;
									float num4 = 9999f;
									for (int n = 0; n < this.gc.objectRealList.Count; n++)
									{
										ObjectReal objectReal3 = this.gc.objectRealList[n];
										if (this.gc.objectRealList[n].objectName == "Gravestone")
										{
											float num5 = Vector2.Distance(objectReal3.curPosition, agent.curPosition);
											if (num5 < num4)
											{
												objectReal2 = objectReal3;
												num4 = num5;
											}
										}
									}
									if (num4 < 6f)
									{
										item.database.SubtractFromItemCount(item, 1);
										for (int num6 = 0; num6 < 4; num6++)
										{
											this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(objectReal2.curPosition, agent, 1.28f, 2.56f, true, false), agent, "Zombie", "Necronomicon", agent);
										}
										this.UseItemAnim(item, agent);
										this.gc.audioHandler.Play(agent, "UseNecronomicon");
									}
									else
									{
										agent.SayDialogue("CantUseNecronomicon");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
								}
							}
						}
						else if (num <= 160423167U)
						{
							if (num != 154965655U)
							{
								if (num == 160423167U)
								{
									if (invItemName == "FirstAidKit")
									{
										if (agent.electronic)
										{
											agent.SayDialogue("CantHealFirstAid");
											this.gc.audioHandler.Play(agent, "CantDo");
										}
										else if (agent.statusEffects.hasTrait("OilRestoresHealth"))
										{
											agent.SayDialogue("OnlyOilGivesHealth");
											this.gc.audioHandler.Play(agent, "CantDo");
										}
										else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
										{
											agent.SayDialogue("OnlyBloodGivesHealth2");
											this.gc.audioHandler.Play(agent, "CantDo");
										}
										else if (agent.health == agent.healthMax)
										{
											agent.SayDialogue("HealthFullCantUseItem");
											this.gc.audioHandler.Play(agent, "CantDo");
										}
										else
										{
											int num7 = this.DetermineHealthChange(item, agent);
											agent.statusEffects.ChangeHealth((float)num7);
											if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
											{
												this.GiveFollowersHealth(agent, num7);
											}
											item.database.SubtractFromItemCount(item, 1);
											this.gc.audioHandler.Play(agent, "Heal");
											this.UseItemAnim(item, agent);
										}
									}
								}
							}
							else if (invItemName == "Beer")
							{
								if (agent.statusEffects.hasTrait("OilRestoresHealth"))
								{
									agent.SayDialogue("OnlyOilGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
								{
									agent.SayDialogue("OnlyBloodGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.health == agent.healthMax)
								{
									agent.SayDialogue("HealthFullCantUseItem");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else
								{
									int num8 = this.DetermineHealthChange(item, agent);
									agent.statusEffects.ChangeHealth((float)num8);
									if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
									{
										this.GiveFollowersHealth(agent, num8);
									}
									item.database.SubtractFromItemCount(item, 1);
									this.gc.audioHandler.Play(agent, "UseDrink");
									this.UseItemAnim(item, agent);
									this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer]++;
									if (agent.localPlayer && this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer] >= this.gc.unlocks.bartenderUnlockAmount)
									{
										this.gc.unlocks.DoUnlock("Bartender", "Agent");
									}
								}
							}
						}
						else if (num != 222467740U)
						{
							if (num == 225907190U)
							{
								if (invItemName == "Syringe")
								{
									if (item.contents.Count > 0)
									{
										item.database.SubtractFromItemCount(item, 1);
										item.addStatusEffectFromContents(agent, agent);
										if (!agent.preventStatusEffects)
										{
											agent.statusEffects.IdentifySyringe(item.contents[0]);
										}
										this.gc.audioHandler.Play(agent, "UseSyringe");
										this.UseItemAnim(item, agent);
									}
								}
							}
						}
						else if (invItemName == "MonkeyBarrel")
						{
							int num9 = 0;
							for (int num10 = 0; num10 < this.gc.itemList.Count; num10++)
							{
								if (this.gc.itemList[num10].itemName == "MonkeyBarrel")
								{
									num9 += 3;
								}
							}
							for (int num11 = 0; num11 < this.gc.agentList.Count; num11++)
							{
								Agent agent3 = this.gc.agentList[num11];
								if (agent3.agentName == "Gorilla" && agent3.statusEffects.hasTrait("Diminutive") && !agent3.dead)
								{
									num9++;
								}
							}
							if (num9 < 15)
							{
								agent.inventory.DropItemAmount(item, 1, true);
							}
							else
							{
								agent.SayDialogue("CantUseMonkeyBarrel");
								this.gc.audioHandler.Play(agent, "CantDo");
							}
						}
					}
					else if (num <= 480463716U)
					{
						if (num <= 316350917U)
						{
							if (num != 289441015U)
							{
								if (num == 316350917U)
								{
									if (invItemName == "Haterator")
									{
										item.invInterface.ShowOrHideTarget(item);
									}
								}
							}
							else if (invItemName == "BombTrigger")
							{
								bool flag = false;
								for (int num12 = 0; num12 < this.gc.playerAgentList.Count; num12++)
								{
									if (this.gc.playerAgentList[num12].oma.explosiveStimulatorRunning)
									{
										flag = true;
										break;
									}
								}
								if (flag)
								{
									agent.SayDialogue("CantUseExplosiveStimulator");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else
								{
									List<PlayfieldObject> list2 = new List<PlayfieldObject>();
									for (int num13 = 0; num13 < this.gc.itemList.Count; num13++)
									{
										Item item2 = this.gc.itemList[num13];
										if (item2.itemName == "RemoteBomb" && item2.cantPickUp)
										{
											list2.Add(item2);
										}
									}
									for (int num14 = 0; num14 < list2.Count; num14++)
									{
										PlayfieldObject playfieldObject2 = list2[num14];
										int num15 = global::UnityEngine.Random.Range(num14, list2.Count);
										list2[num14] = list2[num15];
										list2[num15] = playfieldObject2;
									}
									if (list2.Count > 0)
									{
										if (this.gc.serverPlayer)
										{
											agent.StartCoroutine(agent.agentInteractions.UseBombTrigger(agent, list2));
										}
										else
										{
											agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
										}
										if (agent.localPlayer)
										{
											this.gc.audioHandler.Play(agent, "UseExplosiveStimulator");
										}
									}
									else if (agent.localPlayer)
									{
										agent.SayDialogue("CantUseBombTrigger");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
								}
							}
						}
						else if (num != 339788125U)
						{
							if (num == 480463716U)
							{
								if (invItemName == "ElectroPill")
								{
									item.database.SubtractFromItemCount(item, 1);
									if (!agent.electronic)
									{
										agent.statusEffects.AddStatusEffect(item.statusEffect);
									}
									agent.statusEffects.RechargeRechargeable();
									this.gc.audioHandler.Play(agent, "UseFood");
									this.UseItemAnim(item, agent);
								}
							}
						}
						else if (invItemName == "Note")
						{
							agent.mainGUI.ShowBigImage("Newspaper Text", "BaconCheeseburger", null, null);
						}
					}
					else if (num <= 776091476U)
					{
						if (num != 626861853U)
						{
							if (num == 776091476U)
							{
								if (invItemName == "TimeBomb")
								{
									if (agent.statusEffects.hasTrait("CantAttack") || agent.agentName == "Doctor" || agent.statusEffects.hasTrait("CantUseWeapons"))
									{
										agent.SayDialogue("CantAttack");
										if (agent.isPlayer != 0 && agent.localPlayer)
										{
											this.gc.audioHandler.Play(agent, "CantDo");
										}
									}
									else
									{
										int num16 = 0;
										for (int num17 = 0; num17 < this.gc.itemList.Count; num17++)
										{
											if (this.gc.itemList[num17].itemName == "TimeBomb")
											{
												num16++;
											}
										}
										if (num16 < 10)
										{
											agent.inventory.DropItemAmount(item, 1, true);
										}
										else
										{
											agent.SayDialogue("CantUseTimeBomb");
											this.gc.audioHandler.Play(agent, "CantDo");
										}
									}
								}
							}
						}
						else if (invItemName == "WarpZoner")
						{
							Agent playerAgent = this.gc.playerAgent;
							Agent playerAgent2 = this.gc.playerAgent2;
							Agent playerAgent3 = this.gc.playerAgent3;
							Agent playerAgent4 = this.gc.playerAgent4;
							this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
							this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent.tr.position, 0f);
							this.gc.audioHandler.Play(agent, "Spawn");
							playerAgent.statusEffects.Disappear();
							playerAgent.fakeDead = true;
							if (this.gc.coopMode || this.gc.fourPlayerMode)
							{
								this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent2.tr.position, 0f);
								this.gc.audioHandler.Play(agent, "Spawn");
								playerAgent2.statusEffects.Disappear();
								playerAgent2.fakeDead = true;
								if (this.gc.fourPlayerMode)
								{
									this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent3.tr.position, 0f);
									this.gc.audioHandler.Play(agent, "Spawn");
									playerAgent3.statusEffects.Disappear();
									playerAgent3.fakeDead = true;
									this.gc.spawnerMain.SpawnParticleEffect("Spawn", playerAgent4.tr.position, 0f);
									this.gc.audioHandler.Play(agent, "Spawn");
									playerAgent4.statusEffects.Disappear();
									playerAgent4.fakeDead = true;
								}
							}
							item.database.SubtractFromItemCount(item, 1);
							this.UseItemAnim(item, agent);
							this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.NextLevelDelayed());
						}
					}
					else if (num != 792042037U)
					{
						if (num != 825575139U)
						{
							if (num == 835154271U)
							{
								if (invItemName == "QuickEscapeTeleporter")
								{
									Vector3 vector = Vector3.zero;
									int num18 = 0;
									do
									{
										vector = this.gc.tileInfo.FindRandLocation(agent, false, true);
										num18++;
									}
									while (Vector2.Distance(vector, agent.tr.position) < 20f && num18 < 10);
									if (vector == Vector3.zero)
									{
										num18 = 0;
										do
										{
											vector = this.gc.tileInfo.FindRandLocation(agent, false, true);
											num18++;
										}
										while (Vector2.Distance(vector, agent.tr.position) < 10f && num18 < 10);
										if (vector == Vector3.zero)
										{
											num18 = 0;
											do
											{
												vector = this.gc.tileInfo.FindRandLocation(agent, false, true);
												num18++;
											}
											while (num18 < 10);
										}
									}
									if (vector == Vector3.zero)
									{
										vector = agent.tr.position;
									}
									agent.Teleport(vector);
									agent.agentCamera.fastLerpTime = 1f;
									item.database.SubtractFromItemCount(item, 1);
									this.gc.audioHandler.Play(agent, "Spawn");
									this.gc.spawnerMain.SpawnStatusText(agent, "UseItem", item.invItemName, "Item");
									this.UseItemAnim(item, agent);
								}
							}
						}
						else if (invItemName == "HearingBlocker")
						{
							if (!this.gc.serverPlayer)
							{
								agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
							}
							else
							{
								for (int num19 = 0; num19 < this.gc.agentList.Count; num19++)
								{
									Agent agent4 = this.gc.agentList[num19];
									if (agent4.isPlayer == 0)
									{
										agent4.statusEffects.AddStatusEffect("HearingBlocked");
									}
								}
								this.gc.audioHandler.Play(agent, "UseEarwarpWhistle");
							}
							if (agent.localPlayer)
							{
								item.database.SubtractFromItemCount(item, 1);
								this.UseItemAnim(item, agent);
							}
						}
					}
					else if (invItemName == "Whiskey")
					{
						if (agent.statusEffects.hasTrait("OilRestoresHealth"))
						{
							agent.SayDialogue("OnlyOilGivesHealth");
							this.gc.audioHandler.Play(agent, "CantDo");
						}
						else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
						{
							agent.SayDialogue("OnlyBloodGivesHealth");
							this.gc.audioHandler.Play(agent, "CantDo");
						}
						else if (agent.health == agent.healthMax)
						{
							agent.SayDialogue("HealthFullCantUseItem");
							this.gc.audioHandler.Play(agent, "CantDo");
						}
						else
						{
							int num20 = this.DetermineHealthChange(item, agent);
							agent.statusEffects.ChangeHealth((float)num20);
							if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
							{
								this.GiveFollowersHealth(agent, num20);
							}
							item.database.SubtractFromItemCount(item, 1);
							this.gc.audioHandler.Play(agent, "UseDrink");
							this.UseItemAnim(item, agent);
							this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer]++;
							if (agent.localPlayer && this.gc.sessionData.drankAlcoholicBeverages[agent.isPlayer] >= this.gc.unlocks.bartenderUnlockAmount)
							{
								this.gc.unlocks.DoUnlock("Bartender", "Agent");
							}
						}
					}
				}
				else if (num <= 1367205466U)
				{
					if (num <= 1088492695U)
					{
						if (num <= 1035032414U)
						{
							if (num != 1019508931U)
							{
								if (num == 1035032414U)
								{
									if (!(invItemName == "MagicLamp"))
									{
									}
								}
							}
							else if (invItemName == "Cocktail")
							{
								if (item.contents.Count > 0)
								{
									agent.statusEffects.StartCoroutine(agent.statusEffects.AddStatusEffectDelayed(item.contents[0], agent));
									item.database.SubtractFromItemCount(item, 1);
									this.gc.audioHandler.Play(agent, "UseDrink");
									agent.SayDialogue("DrankDrink");
									this.UseItemAnim(item, agent);
								}
							}
						}
						else if (num != 1073878550U)
						{
							if (num == 1088492695U)
							{
								if (!(invItemName == "MiniFridge"))
								{
								}
							}
						}
						else if (invItemName == "OilContainer")
						{
							if (agent.statusEffects.hasTrait("OilRestoresHealth"))
							{
								int num21 = (int)(agent.healthMax - agent.health);
								float health = agent.health;
								int invItemCount = item.invItemCount;
								float num22 = 1.5f;
								if (agent.statusEffects.hasTrait("OilRestoresMoreHealth") || agent.oma.superSpecialAbility)
								{
									num22 = 3f;
								}
								num21 = (int)((float)num21 / num22);
								if (num21 <= 0)
								{
									agent.SayDialogue("HealthFullCantUseItem");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (invItemCount > 0)
								{
									if (num21 >= invItemCount)
									{
										agent.statusEffects.ChangeHealth((float)invItemCount * num22);
										item.invItemCount = 0;
									}
									else if (num21 < invItemCount)
									{
										agent.statusEffects.ChangeHealth(agent.healthMax);
										item.invItemCount -= num21;
									}
									this.gc.audioHandler.Play(agent, "OilChangeHealth");
								}
							}
							else if (!this.gc.serverPlayer)
							{
								agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
							}
							else if (this.gc.tileInfo.SpillLiquid(agent.tr.position, "Oil", false))
							{
								if (this.gc.serverPlayer)
								{
									this.gc.spawnerMain.SpawnNoise(agent.tr.position, 0f, null, null, agent);
									this.gc.OwnCheckPosition(agent, agent.tr.position, 0);
									for (int num23 = 0; num23 < this.gc.firesList.Count; num23++)
									{
										this.gc.firesList[num23].hasSpreadOil = false;
									}
								}
								if (agent.localPlayer)
								{
									if (!this.gc.challenges.Contains("InfiniteAmmo"))
									{
										agent.gun.SubtractBullets(1, item);
									}
									this.gc.mainGUI.invInterface.DirtySlots();
									this.gc.audioHandler.Play(agent, "PourOil");
									if (item.invItemCount <= 0)
									{
										if (!this.gc.serverPlayer && agent.isPlayer > 0)
										{
											agent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", item.invItemName, "Item", agent.objectNetID, "", "");
										}
										agent.inventory.EquipWeapon(agent.inventory.fist);
									}
								}
								if (this.gc.multiplayerMode && this.gc.serverPlayer)
								{
									agent.objectMult.CallRpcAgentSpillOil(agent.tr.position);
								}
							}
						}
					}
					else if (num <= 1151856721U)
					{
						if (num != 1150718760U)
						{
							if (num == 1151856721U)
							{
								if (!(invItemName == "Map"))
								{
								}
							}
						}
						else if (invItemName == "Newspaper")
						{
							agent.mainGUI.ShowBigImage("Newspaper Text", "BaconCheeseburger", null, null);
						}
					}
					else if (num != 1182752160U)
					{
						if (num != 1249126044U)
						{
							if (num == 1367205466U)
							{
								if (invItemName == "BooUrn")
								{
									if (this.gc.tileInfo.IsIndoors(agent.tr.position))
									{
										TileData tileData = this.gc.tileInfo.GetTileData(agent.tr.position);
										ObjectReal objectReal4 = null;
										for (int num24 = 0; num24 < this.gc.objectRealList.Count; num24++)
										{
											ObjectReal objectReal5 = this.gc.objectRealList[num24];
											if (objectReal5.startingChunk == tileData.chunkID && !objectReal5.hasDanger && objectReal5.dangerHelper == null && objectReal5.hasStartingChunkReal && this.gc.tileInfo.IsIndoors(objectReal5.tr.position))
											{
												objectReal4 = objectReal5;
												break;
											}
										}
										bool flag2 = false;
										for (int num25 = 0; num25 < this.gc.agentList.Count; num25++)
										{
											Agent agent5 = this.gc.agentList[num25];
											if (agent5.startingChunk == tileData.chunkID && agent5.ghost)
											{
												flag2 = true;
												break;
											}
										}
										if (objectReal4 != null && !flag2)
										{
											if (!this.gc.serverPlayer)
											{
												agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
											}
											else
											{
												int num26 = 0;
												int num27 = 2;
												foreach (Chunk chunk in this.gc.loadLevel.levelChunks)
												{
													if (chunk.chunkID == tileData.chunkID)
													{
														num26 = chunk.shape;
													}
												}
												if (num26 == 5)
												{
													num27 = 3;
												}
												else if (num26 > 5)
												{
													num27 = 4;
												}
												List<Agent> list3 = new List<Agent>();
												for (int num28 = 0; num28 < this.gc.agentList.Count; num28++)
												{
													Agent agent6 = this.gc.agentList[num28];
													if (agent6.startingChunk == tileData.chunkID && agent6.ownerID != 0 && !agent6.dead && this.gc.tileInfo.GetTileData(agent6.tr.position).chunkID == agent6.startingChunk && this.gc.tileInfo.IsIndoors(agent6.tr.position))
													{
														list3.Add(agent6);
													}
												}
												if (list3.Count < num27)
												{
													for (int num29 = 0; num29 < this.gc.agentList.Count; num29++)
													{
														Agent agent7 = this.gc.agentList[num29];
														if (agent7.startingChunk == tileData.chunkID && agent7.ownerID == 0 && !agent7.dead && this.gc.tileInfo.GetTileData(agent7.tr.position).chunkID == agent7.startingChunk && this.gc.tileInfo.IsIndoors(agent7.tr.position))
														{
															list3.Add(agent7);
														}
													}
												}
												if (list3.Count < num27)
												{
													num27 = list3.Count;
												}
												for (int num30 = 0; num30 < list3.Count; num30++)
												{
													list3[num30].cantSleep = true;
													list3[num30].brainUpdate.activeNextUpdate = true;
												}
												if (num27 == 0)
												{
													Agent agent8 = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.96f, 1.28f, true, false), agent, "Ghost", "BooUrn", agent);
													if (this.gc.percentChance(66))
													{
														agent8.inventory.FillAgent();
													}
													agent8.initialOwnerID = 0;
													agent8.ownerID = 0;
												}
												else
												{
													for (int num31 = 0; num31 < num27; num31++)
													{
														try
														{
															Agent agent9 = list3[num31];
															Agent agent10 = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(agent9.tr.position, agent9, 0.96f, 1.28f, true, false), agent, "Ghost", "BooUrn", agent9);
															if (this.gc.percentChance(66))
															{
																agent10.inventory.FillAgent();
															}
															agent10.initialOwnerID = 0;
															agent10.ownerID = 0;
														}
														catch
														{
														}
													}
												}
												Danger danger = this.gc.spawnerMain.SpawnDanger(objectReal4, "Haunting", "ChunkSizePlus");
												if (danger != null)
												{
													foreach (Chunk chunk2 in this.gc.loadLevel.levelChunks)
													{
														if (chunk2.chunkID == tileData.chunkID)
														{
															danger.tr.position = chunk2.transform.position;
															danger.curPosition = danger.tr.position;
														}
													}
												}
											}
											if (agent.localPlayer)
											{
												item.database.SubtractFromItemCount(item, 1);
												this.UseItemAnim(item, agent);
												this.gc.audioHandler.Play(agent, "UseBooUrn");
											}
										}
										else if (agent.localPlayer)
										{
											if (flag2)
											{
												agent.SayDialogue("CantUseBooUrn2");
											}
											this.gc.audioHandler.Play(agent, "CantDo");
										}
									}
									else if (agent.localPlayer)
									{
										agent.SayDialogue("CantUseBooUrn");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
								}
							}
						}
						else if (invItemName == "RagePoison")
						{
							item.database.SubtractFromItemCount(item, 1);
							agent.statusEffects.AddStatusEffect(item.statusEffect);
							this.UseItemAnim(item, agent);
						}
					}
					else if (invItemName == "Steroids")
					{
						item.database.SubtractFromItemCount(item, 1);
						agent.statusEffects.AddStatusEffect(item.statusEffect);
						this.gc.audioHandler.Play(agent, "UseFood");
						this.UseItemAnim(item, agent);
					}
				}
				else if (num <= 1573811405U)
				{
					if (num <= 1467680172U)
					{
						if (num != 1379998224U)
						{
							if (num == 1467680172U)
							{
								if (invItemName == "HamSandwich")
								{
									if (agent.statusEffects.hasTrait("OilRestoresHealth"))
									{
										agent.SayDialogue("OnlyOilGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
									{
										agent.SayDialogue("OnlyBloodGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.electronic)
									{
										agent.SayDialogue("OnlyChargeGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
									{
										agent.SayDialogue("OnlyCannibalizeGivesHealth");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else if (agent.health == agent.healthMax)
									{
										agent.SayDialogue("HealthFullCantUseItem");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
									else
									{
										int num32 = this.DetermineHealthChange(item, agent);
										agent.statusEffects.ChangeHealth((float)num32);
										if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
										{
											this.GiveFollowersHealth(agent, num32);
										}
										item.database.SubtractFromItemCount(item, 1);
										this.gc.audioHandler.Play(agent, "UseFood");
										this.UseItemAnim(item, agent);
									}
								}
							}
						}
						else if (invItemName == "Flask")
						{
							if (item.contents.Count > 0)
							{
								item.addStatusEffectFromContents(agent, agent);
								item.contents.Clear();
								this.gc.audioHandler.Play(agent, "UseDrink");
								this.UseItemAnim(item, agent);
							}
						}
					}
					else if (num != 1538296615U)
					{
						if (num == 1573811405U)
						{
							if (invItemName == "BodyVanisher")
							{
								float num33 = 100f;
								Agent agent11 = null;
								for (int num34 = 0; num34 < this.gc.agentList.Count; num34++)
								{
									Agent agent12 = this.gc.agentList[num34];
									if (agent12.dead && !agent12.disappeared && !agent12.FellInHole() && !agent12.fakeDead)
									{
										float num35 = Vector2.Distance(agent.tr.position, agent12.tr.position);
										if (num35 < 0.64f && num35 < num33)
										{
											num33 = num35;
											agent11 = agent12;
										}
									}
								}
								if (agent11 != null)
								{
									if (!this.gc.serverPlayer)
									{
										agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
									}
									else
									{
										agent11.statusEffects.Disappear();
										agent11.bodyVanished = true;
										this.gc.spawnerMain.SpawnStateIndicator(agent11, "NoAnim");
										agent11.SpawnParticleEffect("Spawn", agent11.tr.position);
										if (this.gc.multiplayerMode)
										{
											agent11.objectMult.Disappear();
										}
										this.gc.audioHandler.Play(agent, "SpawnOnClients");
									}
									if (agent.localPlayer)
									{
										item.database.SubtractFromItemCount(item, 1);
										this.UseItemAnim(item, agent);
									}
								}
							}
						}
					}
					else if (invItemName == "ResurrectionShampoo")
					{
						bool flag3 = true;
						for (int num36 = 0; num36 < agent.statusEffects.StatusEffectList.Count; num36++)
						{
							StatusEffect statusEffect = agent.statusEffects.StatusEffectList[num36];
							if (statusEffect.statusEffectName == "Resurrection" && statusEffect.infiniteTime)
							{
								flag3 = false;
							}
						}
						if (flag3)
						{
							item.database.SubtractFromItemCount(item, 1);
							agent.statusEffects.AddStatusEffect(item.statusEffect);
							this.gc.audioHandler.Play(agent, "UseDrink");
							this.UseItemAnim(item, agent);
						}
						else
						{
							agent.SayDialogue("CantUseResurrectionShampoo");
							this.gc.audioHandler.Play(agent, "CantDo");
						}
					}
				}
				else if (num <= 1854382392U)
				{
					if (num != 1853870174U)
					{
						if (num == 1854382392U)
						{
							if (invItemName == "BaconCheeseburger")
							{
								if (agent.statusEffects.hasTrait("OilRestoresHealth"))
								{
									agent.SayDialogue("OnlyOilGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
								{
									agent.SayDialogue("OnlyBloodGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.electronic)
								{
									agent.SayDialogue("OnlyChargeGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
								{
									agent.SayDialogue("OnlyCannibalizeGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.health == agent.healthMax)
								{
									agent.SayDialogue("HealthFullCantUseItem");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else
								{
									int num37 = this.DetermineHealthChange(item, agent);
									agent.statusEffects.ChangeHealth((float)num37);
									if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
									{
										this.GiveFollowersHealth(agent, num37);
									}
									item.database.SubtractFromItemCount(item, 1);
									this.gc.audioHandler.Play(agent, "UseFood");
									this.UseItemAnim(item, agent);
									if (this.gc.levelType == "Tutorial")
									{
										this.gc.tutorial.QuickHealth();
									}
								}
							}
						}
					}
					else if (invItemName == "Giantizer")
					{
						item.database.SubtractFromItemCount(item, 1);
						agent.statusEffects.AddStatusEffect(item.statusEffect);
						this.gc.audioHandler.Play(agent, "UseFood");
						this.UseItemAnim(item, agent);
					}
				}
				else if (num != 1865482087U)
				{
					if (num != 1982138149U)
					{
						if (num == 2082964528U)
						{
							if (invItemName == "Cigarettes")
							{
								if (item.database.HasItem("CigaretteLighter") || item.database.HasItem("Blowtorch"))
								{
									item.database.SubtractFromItemCount(item, 1);
									agent.statusEffects.AddStatusEffectSpecial(item.statusEffect, agent, agent, false);
									this.gc.audioHandler.Play(agent, "UseCigarettes");
									agent.SayDialogue("CigaretteSmoked");
									this.UseItemAnim(item, agent);
								}
								else
								{
									agent.SayDialogue("CigaretteNeedLighter");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
							}
						}
					}
					else if (invItemName == "Fireworks")
					{
						int num38 = 0;
						for (int num39 = 0; num39 < this.gc.itemList.Count; num39++)
						{
							if (this.gc.itemList[num39].itemName == "Fireworks")
							{
								num38++;
							}
						}
						if (num38 < 10)
						{
							agent.inventory.DropItemAmount(item, 1, true);
						}
						else
						{
							agent.SayDialogue("CantUseFireworks");
							this.gc.audioHandler.Play(agent, "CantDo");
						}
					}
				}
				else if (invItemName == "Shrinker")
				{
					item.database.SubtractFromItemCount(item, 1);
					agent.statusEffects.AddStatusEffect(item.statusEffect);
					this.gc.audioHandler.Play(agent, "UseFood");
					this.UseItemAnim(item, agent);
				}
			}
			else if (num <= 3077019482U)
			{
				if (num <= 2312878903U)
				{
					if (num <= 2181158260U)
					{
						if (num <= 2158446915U)
						{
							if (num != 2140929127U)
							{
								if (num == 2158446915U)
								{
									if (invItemName == "Hypnotizer2")
									{
										item.invInterface.ShowOrHideTarget(item);
									}
								}
							}
							else if (invItemName == "BloodBag")
							{
								if (agent.electronic)
								{
									agent.SayDialogue("OnlyChargeGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.statusEffects.hasTrait("OilRestoresHealth"))
								{
									agent.SayDialogue("OnlyOilGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (!agent.statusEffects.hasTrait("BloodRestoresHealth") && !agent.statusEffects.hasTrait("MedicalProfessional"))
								{
									agent.SayDialogue("NeedDoctorForBloodBag");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.health == agent.healthMax)
								{
									agent.SayDialogue("HealthFullCantUseItem");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else
								{
									int num40 = this.DetermineHealthChange(item, agent);
									agent.statusEffects.ChangeHealth((float)num40);
									if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
									{
										this.GiveFollowersHealth(agent, num40);
									}
									item.database.SubtractFromItemCount(item, 1);
									if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
									{
										this.gc.audioHandler.Play(agent, "UseDrink");
									}
									else
									{
										this.gc.audioHandler.Play(agent, "UseSyringe");
									}
									this.UseItemAnim(item, agent);
								}
							}
						}
						else if (num != 2166574870U)
						{
							if (num == 2181158260U)
							{
								if (invItemName == "RemoteControl")
								{
									item.invInterface.ShowOrHideTarget(item);
								}
							}
						}
						else if (invItemName == "WalkieTalkie")
						{
							item.invInterface.ShowOrHideTarget(item);
						}
					}
					else if (num <= 2244479931U)
					{
						if (num != 2216646413U)
						{
							if (num == 2244479931U)
							{
								if (invItemName == "Cocaine")
								{
									item.database.SubtractFromItemCount(item, 1);
									agent.statusEffects.AddStatusEffect(item.statusEffect);
									this.gc.audioHandler.Play(agent, "UseCocaine");
									this.UseItemAnim(item, agent);
								}
							}
						}
						else if (invItemName == "SlaveHelmetRemover")
						{
							bool flag4 = false;
							bool flag5 = false;
							if (agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
							{
								flag5 = true;
								if (agent.slaveOwners.Count > 0)
								{
									flag4 = true;
									foreach (Agent agent13 in agent.slaveOwners)
									{
										agent13.relationships.SetRel(agent, "Hateful");
										agent13.relationships.SetRelHate(agent, 5);
										agent.relationships.SetRel(agent13, "Hateful");
									}
									agent.agentInteractions.FreeSlave(agent);
									for (int num41 = 0; num41 < agent.inventory.InvItemList.Count; num41++)
									{
										InvItem invItem = agent.inventory.InvItemList[num41];
										if (invItem.invItemName == "SlaveHelmet")
										{
											agent.inventory.DestroyItem(invItem);
											break;
										}
									}
									agent.ClearSlaveOwners();
									this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
								}
								else
								{
									agent.SayDialogue("CantRemoveSlaveHelmet2");
								}
							}
							if (!flag4 && !flag5)
							{
								agent.SayDialogue("CantRemoveSlaveHelmet");
								this.gc.audioHandler.Play(agent, "CantDo");
							}
						}
					}
					else if (num != 2277523453U)
					{
						if (num != 2288292173U)
						{
							if (num == 2312878903U)
							{
								if (invItemName == "Boombox")
								{
									agent.inventory.DropItemAmount(item, 1, true);
								}
							}
						}
						else if (invItemName == "Laptop")
						{
							item.invInterface.ShowTarget(item);
						}
					}
					else if (invItemName == "BodySwapper")
					{
						item.invInterface.ShowOrHideTarget(item);
					}
				}
				else if (num <= 2734490073U)
				{
					if (num <= 2349274910U)
					{
						if (num != 2330986522U)
						{
							if (num == 2349274910U)
							{
								if (invItemName == "CigaretteLighter")
								{
									if (!this.gc.serverPlayer)
									{
										agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
									}
									else
									{
										bool flag6 = false;
										for (int num42 = 0; num42 < 2; num42++)
										{
											float num43 = 0.96f;
											if (num42 == 1)
											{
												num43 = 0.48f;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x, agent.tr.position.y + num43, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x, agent.tr.position.y + num43, 0f)), agent))
											{
												flag6 = true;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x, agent.tr.position.y - num43, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x, agent.tr.position.y - num43, 0f)), agent))
											{
												flag6 = true;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x + num43, agent.tr.position.y, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x + num43, agent.tr.position.y, 0f)), agent))
											{
												flag6 = true;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x - num43, agent.tr.position.y, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x - num43, agent.tr.position.y, 0f)), agent))
											{
												flag6 = true;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x + num43, agent.tr.position.y + num43, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x + num43, agent.tr.position.y + num43, 0f)), agent))
											{
												flag6 = true;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x + num43, agent.tr.position.y - num43, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x + num43, agent.tr.position.y - num43, 0f)), agent))
											{
												flag6 = true;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x - num43, agent.tr.position.y + num43, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x - num43, agent.tr.position.y + num43, 0f)), agent))
											{
												flag6 = true;
											}
											if (agent.movement.HasLOSPosition360(new Vector3(agent.tr.position.x - num43, agent.tr.position.y - num43, 0f)) && this.gc.tileInfo.FireSpreadOil(this.gc.tileInfo.GetTileData(new Vector3(agent.tr.position.x - num43, agent.tr.position.y - num43, 0f)), agent))
											{
												flag6 = true;
											}
											if (flag6)
											{
												this.gc.spawnerMain.SpawnNoise(agent.tr.position, 0f, null, null, agent);
												this.gc.OwnCheckPosition(agent, agent.tr.position, 0);
												this.gc.audioHandler.Play(agent, "UseCigaretteLighter");
												break;
											}
										}
										if (!flag6)
										{
											agent.SayDialogue("CantUseCigaretteLighter");
											this.gc.audioHandler.Play(agent, "CantDo");
										}
									}
								}
							}
						}
						else if (invItemName == "CardboardBox")
						{
							if (!agent.underBox && !agent.invisible)
							{
								this.gc.audioHandler.Play(agent, "BeginCombine");
								agent.statusEffects.EnterBox();
							}
							else
							{
								this.gc.audioHandler.Play(agent, "BeginCombine");
								agent.statusEffects.ExitBox(false);
							}
						}
					}
					else if (num != 2586784559U)
					{
						if (num == 2734490073U)
						{
							if (invItemName == "HologramItem")
							{
								this.gc.spawnerMain.SpawnAgent(agent.tr.position, agent, "Hologram", "Hologram", agent);
								item.database.SubtractFromItemCount(item, 1);
								this.UseItemAnim(item, agent);
							}
						}
					}
					else if (!(invItemName == "SafeCombination"))
					{
					}
				}
				else if (num <= 2897010148U)
				{
					if (num != 2827290715U)
					{
						if (num == 2897010148U)
						{
							if (!(invItemName == "MindReaderDevice"))
							{
							}
						}
					}
					else if (!(invItemName == "BombMaker"))
					{
					}
				}
				else if (num != 2905088039U)
				{
					if (num != 2976751635U)
					{
						if (num == 3077019482U)
						{
							if (invItemName == "HackingTool")
							{
								if (agent.statusEffects.hasTrait("NoTechSkill"))
								{
									agent.SayDialogue("CantUseTech");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else
								{
									item.invInterface.ShowOrHideTarget(item);
								}
							}
						}
					}
					else if (!(invItemName == "VisionDetector"))
					{
					}
				}
				else if (invItemName == "HotFud")
				{
					if (agent.statusEffects.hasTrait("OilRestoresHealth"))
					{
						agent.SayDialogue("OnlyOilGivesHealth");
						this.gc.audioHandler.Play(agent, "CantDo");
					}
					else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
					{
						agent.SayDialogue("OnlyBloodGivesHealth");
						this.gc.audioHandler.Play(agent, "CantDo");
					}
					else if (agent.electronic)
					{
						agent.SayDialogue("OnlyChargeGivesHealth");
						this.gc.audioHandler.Play(agent, "CantDo");
					}
					else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
					{
						agent.SayDialogue("OnlyCannibalizeGivesHealth");
						this.gc.audioHandler.Play(agent, "CantDo");
					}
					else if (agent.health == agent.healthMax)
					{
						agent.SayDialogue("HealthFullCantUseItem");
						this.gc.audioHandler.Play(agent, "CantDo");
					}
					else
					{
						int num44 = this.DetermineHealthChange(item, agent);
						agent.statusEffects.ChangeHealth((float)num44);
						if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
						{
							this.GiveFollowersHealth(agent, num44);
						}
						item.database.SubtractFromItemCount(item, 1);
						this.gc.audioHandler.Play(agent, "UseFood");
						this.UseItemAnim(item, agent);
					}
				}
			}
			else if (num <= 3477275435U)
			{
				if (num <= 3317523543U)
				{
					if (num <= 3159617975U)
					{
						if (num != 3156467214U)
						{
							if (num == 3159617975U)
							{
								if (invItemName == "FriendPhone")
								{
									if (this.gc.streamingWorld)
									{
										this.gc.streamingWorldController.EnterBuilding(agent);
									}
									else if (agent.CanHaveMoreFollowers(true))
									{
										item.database.SubtractFromItemCount(item, 1);
										for (int num45 = 0; num45 < 2; num45++)
										{
											string text = agent.agentName;
											if (agent.mechFilled)
											{
												text = agent.statusEffects.agentInMech;
											}
											this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 0.96f, true, false), agent, text, "FriendPhone", agent);
										}
										this.UseItemAnim(item, agent);
									}
								}
							}
						}
						else if (invItemName == "WallBypasser")
						{
							agent.agentHelperTr.localPosition = new Vector3(1.28f, 0f, 0f);
							Vector3 position = agent.agentHelperTr.position;
							TileData tileData2 = this.gc.tileInfo.GetTileData(agent.agentHelperTr.position);
							if (!this.gc.tileInfo.IsOverlapping(position, "PossibleToWalk") && tileData2.wallMaterial == wallMaterialType.None)
							{
								agent.SpawnParticleEffect("Spawn", agent.tr.position);
								agent.Teleport(new Vector3(position.x, position.y, agent.tr.position.z), false, true);
								agent.rb.velocity = Vector2.zero;
								bool flag7 = true;
								if (agent.statusEffects.hasTrait("ThiefToolsMayNotSubtract2"))
								{
									if (this.gc.percentChance(agent.DetermineLuck(80, "ThiefToolsMayNotSubtract", true)))
									{
										flag7 = false;
									}
								}
								else if (agent.statusEffects.hasTrait("ThiefToolsMayNotSubtract") && this.gc.percentChance(agent.DetermineLuck(40, "ThiefToolsMayNotSubtract", true)))
								{
									flag7 = false;
								}
								if (flag7)
								{
									item.database.SubtractFromItemCount(item, 1);
								}
								agent.SpawnParticleEffect("Spawn", agent.tr.position, false);
								this.gc.audioHandler.Play(agent, "Spawn");
								this.UseItemAnim(item, agent);
								if (this.gc.levelType == "Tutorial")
								{
									this.gc.tutorial.OutOfWallBypassers();
								}
							}
						}
					}
					else if (num != 3236626567U)
					{
						if (num == 3317523543U)
						{
							if (invItemName == "Antidote")
							{
								item.database.SubtractFromItemCount(item, 1);
								agent.statusEffects.AddStatusEffect(item.statusEffect);
								this.gc.audioHandler.Play(agent, "UseFood");
								this.UseItemAnim(item, agent);
							}
						}
					}
					else if (invItemName == "MechTransformItem")
					{
						if (!agent.statusEffects.recentlyPossessed && !agent.statusEffects.recentlyDepossessed)
						{
							agent.statusEffects.PressedMechTransform();
						}
					}
				}
				else if (num <= 3336821872U)
				{
					if (num != 3331684164U)
					{
						if (num == 3336821872U)
						{
							if (invItemName == "Banana")
							{
								if (agent.statusEffects.hasTrait("OilRestoresHealth"))
								{
									agent.SayDialogue("OnlyOilGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.statusEffects.hasTrait("BloodRestoresHealth"))
								{
									agent.SayDialogue("OnlyBloodGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.electronic)
								{
									agent.SayDialogue("OnlyChargeGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
								{
									agent.SayDialogue("OnlyCannibalizeGivesHealth");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else if (agent.health == agent.healthMax)
								{
									agent.SayDialogue("HealthFullCantUseItem");
									this.gc.audioHandler.Play(agent, "CantDo");
								}
								else
								{
									int num46 = this.DetermineHealthChange(item, agent);
									agent.statusEffects.ChangeHealth((float)num46);
									if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth") || agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
									{
										this.GiveFollowersHealth(agent, num46);
									}
									item.database.SubtractFromItemCount(item, 1);
									item.database.AddItemOrDrop("BananaPeel", 1);
									this.gc.audioHandler.Play(agent, "UseFood");
									this.UseItemAnim(item, agent);
									if (this.gc.levelType == "Tutorial")
									{
										this.gc.tutorial.QuickHealth();
									}
								}
							}
						}
					}
					else if (invItemName == "CritterUpper")
					{
						item.database.SubtractFromItemCount(item, 1);
						agent.statusEffects.AddStatusEffect(item.statusEffect);
						this.gc.audioHandler.Play(agent, "UseFood");
						this.UseItemAnim(item, agent);
					}
				}
				else if (num != 3390878709U)
				{
					if (num != 3458444609U)
					{
						if (num == 3477275435U)
						{
							if (invItemName == "RemoteBomb")
							{
								if (agent.statusEffects.hasTrait("CantAttack") || agent.agentName == "Doctor" || agent.statusEffects.hasTrait("CantUseWeapons"))
								{
									agent.SayDialogue("CantAttack");
									if (agent.isPlayer != 0 && agent.localPlayer)
									{
										this.gc.audioHandler.Play(agent, "CantDo");
									}
								}
								else if (!agent.localPlayer)
								{
									this.gc.OwnCheckPosition(agent, agent.tr.position, 0);
								}
								else
								{
									int num47 = 0;
									for (int num48 = 0; num48 < this.gc.itemList.Count; num48++)
									{
										if (this.gc.itemList[num48].itemName == "RemoteBomb")
										{
											num47++;
										}
									}
									if (num47 < 20)
									{
										agent.inventory.DropItemAmount(item, 1, true);
										if (this.gc.serverPlayer)
										{
											if (!agent.statusEffects.hasTrait("NPCsDontNoticeRemoteBombs") && (!agent.oma.superSpecialAbility || !(agent.agentName == "Demolitionist")))
											{
												this.gc.OwnCheckPosition(agent, agent.tr.position, 0);
											}
										}
										else
										{
											agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
										}
									}
									else
									{
										agent.SayDialogue("CantUseTimeBomb");
										this.gc.audioHandler.Play(agent, "CantDo");
									}
								}
							}
						}
					}
					else if (invItemName == "CyanidePill")
					{
						if (!agent.preventStatusEffects && agent.isPlayer != 0)
						{
							agent.SayDialogue("WontEatCyanide");
							if (agent.isPlayer != 0 && agent.localPlayer)
							{
								this.gc.audioHandler.Play(agent, "CantDo");
							}
						}
						else
						{
							item.database.SubtractFromItemCount(item, 1);
							agent.statusEffects.AddStatusEffectSpecial(item.statusEffect, agent, agent, false);
							this.gc.audioHandler.Play(agent, "UseFood");
							this.UseItemAnim(item, agent);
						}
					}
				}
				else if (invItemName == "AmmoStealer")
				{
					item.invInterface.ShowOrHideTarget(item);
				}
			}
			else if (num <= 3732063721U)
			{
				if (num <= 3633522595U)
				{
					if (num != 3479447095U)
					{
						if (num == 3633522595U)
						{
							if (invItemName == "Hypnotizer")
							{
								item.invInterface.ShowOrHideTarget(item);
							}
						}
					}
					else if (invItemName == "Depossessor")
					{
						if (!agent.possessing)
						{
							agent.statusEffects.PressedSpecialAbility();
						}
						else if (!agent.statusEffects.recentlyPossessed)
						{
							if (this.gc.serverPlayer)
							{
								agent.statusEffects.DepossessStart(item, false);
								agent.objectMult.SpecialAbility("Depossess", null);
							}
							else if (!agent.possessingChanging)
							{
								agent.objectMult.SpecialAbility("DepossessStart", null);
								agent.possessingChanging = true;
							}
						}
					}
				}
				else if (num != 3656869589U)
				{
					if (num == 3732063721U)
					{
						if (invItemName == "Teleporter")
						{
							Vector3 vector2 = Vector3.zero;
							do
							{
								vector2 = this.gc.tileInfo.FindRandLocation(agent);
							}
							while (Vector2.Distance(vector2, agent.tr.position) < 20f);
							agent.Teleport(vector2);
							agent.agentCamera.fastLerpTime = 1f;
							item.database.SubtractFromItemCount(item, 1);
							agent.SpawnParticleEffect("Spawn", agent.tr.position, false);
							this.gc.audioHandler.Play(agent, "Spawn");
							this.UseItemAnim(item, agent);
						}
					}
				}
				else if (invItemName == "KillerThrower")
				{
					item.database.SubtractFromItemCount(item, 1);
					agent.statusEffects.AddStatusEffect(item.statusEffect);
					this.gc.audioHandler.Play(agent, "UseFood");
					this.UseItemAnim(item, agent);
				}
			}
			else if (num <= 4015435100U)
			{
				if (num != 3824579394U)
				{
					if (num == 4015435100U)
					{
						if (invItemName == "DeliveryApp")
						{
							if (agent.deliveriesMade >= 6)
							{
								agent.SayDialogue("DeliveriesDone");
								this.gc.audioHandler.Play(agent, "CantDo");
							}
							else if (agent.startedDeliveries && !agent.statusEffects.hasStatusEffect("DeliverPackage"))
							{
								agent.SayDialogue("DeliveriesDone2");
								this.gc.audioHandler.Play(agent, "CantDo");
							}
							else if (!agent.inventory.hasEmptySlot())
							{
								this.gc.audioHandler.Play(agent, "CantDo");
								agent.SayDialogue("InventoryFull");
							}
							else
							{
								ATMMachine atmmachine = null;
								for (int num49 = 0; num49 < agent.gc.objectRealList.Count; num49++)
								{
									ObjectReal objectReal6 = agent.gc.objectRealList[num49];
									if (objectReal6.objectName == "ATMMachine")
									{
										atmmachine = objectReal6.GetComponent<ATMMachine>();
										break;
									}
								}
								if (atmmachine != null)
								{
									if (atmmachine.destroyed)
									{
										this.gc.audioHandler.Play(agent, "CantDo");
										agent.SayDialogue("NoDeliveryATMDestroyed");
									}
									else if (!atmmachine.functional)
									{
										this.gc.audioHandler.Play(agent, "CantDo");
										agent.SayDialogue("NoDeliveryATMBusted");
									}
									else if (atmmachine.readyForDelivery)
									{
										this.gc.audioHandler.Play(agent, "CantDo");
										if (!agent.statusEffects.hasStatusEffect("DeliverPackage"))
										{
											agent.SayDialogue("OtherPlayerDelivering");
										}
										else
										{
											agent.SayDialogue("NoDeliveryATMReady");
										}
									}
									else
									{
										Agent agent14 = atmmachine.FindDeliveryAgent(agent, true, false);
										if (agent14 != null)
										{
											agent14.pathfindingAI.FindPathDist(agent.tr.position, agent, "AtATM", 0, false);
										}
									}
								}
								else
								{
									this.gc.audioHandler.Play(agent, "CantDo");
									agent.SayDialogue("NoDeliveryATMDestroyed");
								}
							}
						}
					}
				}
				else if (invItemName == "ItemTeleporter")
				{
					if (this.gc.fourPlayerMode || this.gc.coopMode)
					{
						agent.mainGUI.ShowScrollingMenuPersonal("FreeItems", null);
					}
					else
					{
						agent.mainGUI.ShowScrollingMenu("FreeItems", null, agent);
					}
				}
			}
			else if (num != 4211117059U)
			{
				if (num != 4261922234U)
				{
					if (num == 4274689386U)
					{
						if (invItemName == "Cologne")
						{
							item.database.SubtractFromItemCount(item, 1);
							agent.statusEffects.AddStatusEffect(item.statusEffect);
							this.gc.audioHandler.Play(agent, "UseCologne");
							this.UseItemAnim(item, agent);
						}
					}
				}
				else if (invItemName == "MemoryEraser")
				{
					if (!this.gc.serverPlayer)
					{
						agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
					}
					else
					{
						for (int num50 = 0; num50 < this.gc.agentList.Count; num50++)
						{
							Agent agent15 = this.gc.agentList[num50];
							try
							{
								if (agent15.isPlayer == 0 && !agent15.hasEmployer && !agent15.oma.bodyGuarded && !agent15.oma.mindControlled)
								{
									agent15.relationships.ResetAllRelationships();
								}
							}
							catch
							{
								string text2 = "MemoryEraser Error 1: ";
								Agent agent16 = agent15;
								Debug.LogError(text2 + ((agent16 != null) ? agent16.ToString() : null));
							}
						}
						for (int num51 = 0; num51 < this.gc.agentList.Count; num51++)
						{
							Agent agent17 = this.gc.agentList[num51];
							try
							{
								if (agent17.isPlayer == 0 && !agent17.hasEmployer && !agent17.oma.bodyGuarded && !agent17.oma.mindControlled)
								{
									for (int num52 = 0; num52 < this.gc.agentList.Count; num52++)
									{
										Agent agent18 = this.gc.agentList[num52];
										try
										{
											if (agent18 != agent17)
											{
												agent17.memoryErasing = true;
												agent18.memoryErasing = true;
												Relationship relationship = agent17.relationships.GetRelationship(agent18);
												bool flag8 = false;
												bool flag9 = false;
												if (relationship.randomPeopleAligned)
												{
													flag8 = true;
												}
												relationship.RevertRelationship(true);
												Relationship relationship2 = agent18.relationships.GetRelationship(agent17);
												if (relationship2.randomPeopleAligned)
												{
													flag9 = true;
												}
												relationship2.RevertRelationship(true);
												try
												{
													agent18.relationships.SetupRelationshipOriginal(agent17);
													agent17.relationships.SetupRelationshipOriginal(agent18);
												}
												catch
												{
												}
												agent17.memoryErasing = false;
												agent18.memoryErasing = false;
												if (flag8)
												{
													if (agent.isPlayer == 0)
													{
														agent.relationships.SetRelInitial(agent17, "Aligned");
													}
													agent17.relationships.SetRelInitial(agent, "Aligned");
													agent17.relationships.GetRelationship(agent).randomPeopleAligned = true;
												}
												if (flag9)
												{
													if (agent.isPlayer == 0)
													{
														agent.relationships.SetRelInitial(agent18, "Aligned");
													}
													agent18.relationships.SetRelInitial(agent, "Aligned");
													agent18.relationships.GetRelationship(agent).randomPeopleAligned = true;
												}
											}
										}
										catch
										{
											string text3 = "MemoryEraser Error 3: ";
											Agent agent19 = agent17;
											string text4 = ((agent19 != null) ? agent19.ToString() : null);
											string text5 = " - ";
											Agent agent20 = agent18;
											Debug.LogError(text3 + text4 + text5 + ((agent20 != null) ? agent20.ToString() : null));
										}
									}
									if (agent17.shapeShifter)
									{
										for (int num53 = 0; num53 < this.gc.playerAgentList.Count; num53++)
										{
											agent17.relationships.SetRelHate(this.gc.playerAgentList[num51], 5);
										}
									}
								}
							}
							catch
							{
								string text6 = "MemoryEraser Error 2: ";
								Agent agent21 = agent17;
								Debug.LogError(text6 + ((agent21 != null) ? agent21.ToString() : null));
							}
						}
						for (int num54 = 0; num54 < this.gc.playerAgentList.Count; num54++)
						{
							if (this.gc.playerAgentList[num54].statusEffects.hasStatusEffect("NiceSmelling"))
							{
								this.gc.playerAgentList[num54].statusEffects.ApplyNiceSmelling();
							}
						}
						this.gc.audioHandler.Play(agent, "UseMemoryEraser");
					}
					if (agent.localPlayer)
					{
						item.database.SubtractFromItemCount(item, 1);
						this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
						this.gc.playerAgent.objectMult.SpawnScreenEffect("Blindenizer");
						this.UseItemAnim(item, agent);
					}
				}
			}
			else if (invItemName == "SlaveHelmetRemote")
			{
				if (item.invItemCount == 0 && agent.localPlayer)
				{
					agent.SayDialogue("NeedsRecharge");
					this.gc.audioHandler.Play(agent, "CantDo");
					return;
				}
				bool flag10 = false;
				if (!this.gc.serverPlayer)
				{
					agent.objectMult.CallCmdClientUseItem(item.itemNetID, item.invItemName);
					if ((!(agent.agentName == "Slavemaster") && !agent.statusEffects.hasSpecialAbility("Enslave")) || agent.possessing)
					{
						item.database.SubtractFromItemCount(item, 1);
					}
					return;
				}
				if (agent.localPlayer && ((!(agent.agentName == "Slavemaster") && !agent.statusEffects.hasSpecialAbility("Enslave")) || agent.possessing))
				{
					item.database.SubtractFromItemCount(item, 1);
				}
				foreach (KeyValuePair<int, Item> keyValuePair in this.gc.itemDic)
				{
					if (keyValuePair.Value.invItem.tiedToItemCode == item.tiedToItemCode && item.tiedToItemCode != 0)
					{
						if (agent.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent.oma.superSpecialAbility && agent.agentName == "Slavemaster"))
						{
							this.gc.spawnerMain.SpawnExplosion(agent, keyValuePair.Value.tr.position, "Big", true, -1, false, true);
						}
						else
						{
							this.gc.spawnerMain.SpawnExplosion(agent, keyValuePair.Value.tr.position, "Normal", true, -1, false, true);
						}
						keyValuePair.Value.DestroyMe();
						flag10 = true;
						break;
					}
				}
				if (!flag10)
				{
					for (int num55 = 0; num55 < this.gc.agentList.Count; num55++)
					{
						InvItem invItem2 = this.gc.agentList[num55].inventory.FindItem("SlaveHelmet");
						if (invItem2 != null && this.gc.agentList[num55].slaveOwners.Contains(agent))
						{
							bool flag11 = false;
							if (this.gc.agentList[num55].inventory.equippedArmorHead != null && this.gc.agentList[num55].slaveOwners.Count > 0 && this.gc.agentList[num55].inventory.equippedArmorHead.invItemName == "SlaveHelmet")
							{
								if (this.gc.agentList[num55].statusEffects.hasStatusEffect("Resurrection"))
								{
									this.gc.agentList[num55].relationships.SetRel(agent, "Hateful");
									this.gc.agentList[num55].relationships.SetRelHate(agent, 5);
									if (this.gc.agentList[num55].agentName == "Slave")
									{
										this.gc.agentList[num55].SetDefaultGoal("WanderFar");
									}
									this.gc.agentList[num55].inventory.UnequipArmorHead();
								}
								this.gc.agentList[num55].inventory.DestroyItem(invItem2);
								this.gc.agentList[num55].lastHitByAgent = agent;
								this.gc.agentList[num55].justHitByAgent2 = agent;
								this.gc.agentList[num55].deathKiller = agent.agentName;
								this.gc.agentList[num55].zombieWhenDead = false;
								string text7 = "Slave Helmet Explosion 3: ";
								string text8 = ((agent != null) ? agent.ToString() : null);
								string text9 = " - ";
								Agent agent22 = this.gc.agentList[num55];
								Debug.Log(text7 + text8 + text9 + ((agent22 != null) ? agent22.ToString() : null));
								if (this.gc.serverPlayer && this.gc.agentList[num55].isPlayer != 0 && !this.gc.agentList[num55].localPlayer && this.gc.multiplayerMode)
								{
									this.gc.agentList[num55].objectMult.CallRpcChangeHealthFromServer(-200);
								}
								else
								{
									this.gc.agentList[num55].statusEffects.ChangeHealth(-200f);
								}
								flag11 = true;
								flag10 = true;
							}
							if (!flag11)
							{
								if (this.gc.agentList[num55].statusEffects.hasStatusEffect("Resurrection"))
								{
									this.gc.agentList[num55].inventory.UnequipArmorHead();
									this.gc.agentList[num55].relationships.SetRel(agent, "Hateful");
									this.gc.agentList[num55].relationships.SetRelHate(agent, 5);
								}
								this.gc.agentList[num55].lastHitByAgent = agent;
								this.gc.agentList[num55].justHitByAgent2 = agent;
								this.gc.agentList[num55].deathKiller = agent.agentName;
								this.gc.agentList[num55].inventory.DestroyItem(invItem2);
								this.gc.agentList[num55].zombieWhenDead = false;
								string text10 = "Slave Helmet Explosion 4: ";
								string text11 = ((agent != null) ? agent.ToString() : null);
								string text12 = " - ";
								Agent agent23 = this.gc.agentList[num55];
								Debug.Log(text10 + text11 + text12 + ((agent23 != null) ? agent23.ToString() : null));
								if (this.gc.serverPlayer && this.gc.agentList[num55].isPlayer != 0 && !this.gc.agentList[num55].localPlayer && this.gc.multiplayerMode)
								{
									this.gc.agentList[num55].objectMult.CallRpcChangeHealthFromServer(-200);
								}
								else
								{
									this.gc.agentList[num55].statusEffects.ChangeHealth(-200f);
								}
								if (agent.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent.oma.superSpecialAbility && agent.agentName == "Slavemaster"))
								{
									this.gc.spawnerMain.SpawnExplosion(agent, this.gc.agentList[num55].tr.position, "Big", true, -1, false, true);
								}
								else
								{
									this.gc.spawnerMain.SpawnExplosion(agent, this.gc.agentList[num55].tr.position, "Normal", true, -1, false, true);
								}
								flag10 = true;
							}
							this.gc.agentList[num55].ClearSlaveOwners();
							this.gc.playerAgent.objectMult.ChangeSlaveOwners(this.gc.agentList[num55]);
						}
					}
				}
				if (flag10)
				{
					if ((agent.agentName == "Slavemaster" || agent.statusEffects.hasSpecialAbility("Enslave")) && !agent.possessing)
					{
						if (!agent.localPlayer)
						{
							agent.objectMult.CallRpcSubtractFromItemCount("SlaveHelmetRemote", 1);
						}
						else if (item.invItemCount == 1)
						{
							item.invItemCount = 0;
						}
						else
						{
							item.database.SubtractFromItemCount(item, 1);
						}
					}
				}
				else
				{
					this.gc.audioHandler.Play(agent, "CantDo");
				}
			}
		}
		if (agent.copBotAccosting != -1)
		{
			for (int num56 = 0; num56 < this.gc.agentList.Count; num56++)
			{
				if (this.gc.agentList[num56].agentID == agent.copBotAccosting)
				{
					this.gc.agentList[num56].agentSecurityBeams.DroppedItem(item, agent);
				}
			}
		}
	}

	public int DetermineHealthChange(InvItem item, Agent agent)
	{
		this.MyStart();
		float num = (float)item.healthChange;
		string invItemName = item.invItemName;
		if (invItemName != null && invItemName == "Banana")
		{
			if (agent.statusEffects.hasTrait("BananaLover2"))
			{
				num *= 4f;
			}
			else if (agent.statusEffects.hasTrait("BananaLover"))
			{
				num *= 2f;
			}
		}
		if (item.Categories.Contains("Food") && agent.inventory.HasItem("MiniFridge"))
		{
			num *= 1.2f;
		}
		if (this.gc.challenges.Contains("LowHealth") && (item.Categories.Contains("Health") || item.Categories.Contains("Food") || item.Categories.Contains("Alcohol")))
		{
			num /= 2f;
		}
		if (this.gc.challenges.Contains("DoctorsMoreImportant") && (item.Categories.Contains("Health") || item.Categories.Contains("Food") || item.Categories.Contains("Alcohol")))
		{
			num /= 2.5f;
		}
		return (int)num;
	}

	public void GiveFollowersHealth(Agent agent, int healthNum)
	{
		this.gc = GameController.gameController;
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (agent2.employer == agent && !agent2.dead && Vector2.Distance(agent2.employer.tr.position, agent2.tr.position) < 10.24f)
				{
					if (agent.statusEffects.hasTrait("HealthItemsGiveFollowersExtraHealth2"))
					{
						agent2.statusEffects.ChangeHealth((float)healthNum);
					}
					else
					{
						agent2.statusEffects.ChangeHealth((float)(healthNum / 2));
					}
				}
			}
			return;
		}
		agent.objectMult.CallCmdGiveFollowersHealth(healthNum);
	}

	public void UseItemAnim(InvItem item, Agent agent)
	{
		if (agent.localPlayer)
		{
			this.MyStart();
			if (item.slotNum != -1)
			{
				InvSlot invSlot = agent.mainGUI.invInterface.Slots[item.slotNum];
				if (agent.controllerType == "Keyboard")
				{
					this.gc.spawnerMain.SpawnUIAnim("UseItem", invSlot.tr.position, invSlot.itemImage.sprite, agent.mainGUI);
					return;
				}
				if (agent.mainGUI.openedInventory)
				{
					this.gc.spawnerMain.SpawnUIAnim("UseItem", invSlot.tr.position, invSlot.itemImage.sprite, agent.mainGUI);
				}
				if (item.slotNum >= 20 && (!(agent.controllerType != "Keyboard") || !agent.mainGUI.openedInventory))
				{
					InvSlot invSlot2 = agent.mainGUI.invInterface.Slots[item.slotNum + 5];
					this.gc.spawnerMain.SpawnUIAnim("UseItem", invSlot2.tr.position, invSlot2.itemImage.sprite, agent.mainGUI);
				}
			}
		}
	}

	public void AddToWaterPistol(InvItem myItem, Agent agent, string myStatusEffect, bool identifiedContents, bool filledExternally)
	{
		myItem.contents.Add(myStatusEffect);
		myItem.identifiedContents = identifiedContents;
		myItem.itemType = "WeaponProjectile";
		myItem.isWeapon = true;
		myItem.invItemCount = 5;
		if (filledExternally)
		{
			agent.gc.spawnerMain.SpawnStatusText(agent, "ItemPickup", myStatusEffect, "WaterPistol", "ItemPickUpCocktailIdentified", "");
			agent.mainGUI.invInterface.DirtySlots();
		}
	}

	public void EquipArmor(InvItem item, Agent agent)
	{
		this.MyStart();
		string invItemName = item.invItemName;
		if (invItemName != null)
		{
			invItemName == "BalletShoes";
		}
		foreach (string text in item.contents)
		{
			agent.statusEffects.AddStatusEffect(text, false, true);
		}
		if (item.speedMod > 0)
		{
			agent.SetSpeed(agent.speedStatMod + item.speedMod);
		}
		if (item.enduranceMod > 0)
		{
			agent.SetEndurance(agent.enduranceStatMod + item.enduranceMod);
		}
		if (item.accuracyMod > 0)
		{
			agent.SetAccuracy(agent.accuracyStatMod + item.accuracyMod);
		}
		if (item.strengthMod > 0)
		{
			agent.SetStrength(agent.strengthStatMod + item.strengthMod);
		}
	}

	public void UnequipArmor(InvItem item, Agent agent)
	{
		this.MyStart();
		string invItemName = item.invItemName;
		if (invItemName != null && invItemName == "SlaveHelmet" && agent.slaveOwners.Count > 0 && !agent.wasPossessing)
		{
			agent.DestroySlaveHelmetRemote(item.tiedToItemCode);
			agent.inventory.DestroyItem(item);
			Agent agent2 = null;
			Agent agent3 = null;
			if (agent.slaveOwners.Count > 0)
			{
				string text = "Slave Helmet Explosion 2: ";
				string text2 = ((agent != null) ? agent.ToString() : null);
				string text3 = " - ";
				Agent agent4 = agent.slaveOwners[0];
				Debug.Log(text + text2 + text3 + ((agent4 != null) ? agent4.ToString() : null));
			}
			else
			{
				Debug.Log("Slave Helmet Explosion 2: " + ((agent != null) ? agent.ToString() : null));
			}
			if (!agent.destroySlaveHelmetNoCauser)
			{
				agent2 = agent.slaveOwners[0];
				if (!agent.dead || agent.lastHitByAgent == agent.slaveOwners[0])
				{
					agent3 = agent.slaveOwners[0];
				}
			}
			if (agent2 != null)
			{
				agent.lastHitByAgent = agent2;
				agent.justHitByAgent2 = agent2;
				agent.deathKiller = agent2.agentName;
			}
			if (!agent.dead)
			{
				agent.zombieWhenDead = false;
				agent.statusEffects.ChangeHealth(-200f);
				bool flag = false;
				if (agent2 != null && (agent2.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent2.oma.superSpecialAbility && agent2.agentName == "Slavemaster")))
				{
					this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Big", true, -1, false, true);
					flag = true;
				}
				if (!flag)
				{
					this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Normal", true, -1, false, true);
				}
				if (agent.statusEffects.hasTrait("Invincible"))
				{
					foreach (Agent agent5 in agent.slaveOwners)
					{
						if (agent5.isPlayer == 0)
						{
							agent5.gc.spawnerMain.SpawnDanger(agent5, "Targeted", "Huge", agent);
							agent5.relationships.SetRel(agent, "Hateful");
							agent5.relationships.SetRelHate(agent, 5);
							agent.relationships.SetRel(agent5, "Neutral");
						}
						else
						{
							agent.relationships.SetRel(agent5, "Hateful");
							agent.relationships.SetRelHate(agent5, 5);
						}
					}
					agent.agentInteractions.FreeSlave(agent);
				}
			}
			else
			{
				Agent agent6 = null;
				if (agent.slaveOwners.Count > 0)
				{
					agent6 = agent.slaveOwners[0];
				}
				agent.zombieWhenDead = false;
				if (agent2.statusEffects.hasTrait("BiggerSlaveHelmetExplosions") || (agent2.oma.superSpecialAbility && agent2.agentName == "Slavemaster"))
				{
					this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Big", true, -1, false, true, null, agent6);
				}
				else
				{
					this.gc.spawnerMain.SpawnExplosion(agent3, agent.tr.position, "Normal", false, -1, false, true, null, agent6);
				}
			}
			if (agent.isPlayer > 0 && agent.localPlayer)
			{
				agent.mainGUI.HideInventory();
			}
			agent.ClearSlaveOwners();
			this.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
		}
		if (agent != null)
		{
			foreach (string text4 in item.contents)
			{
				bool flag2 = true;
				if (item.isArmor && agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.contents.Contains(text4))
				{
					flag2 = false;
				}
				if (item.isArmorHead && agent.inventory.equippedArmor != null && agent.inventory.equippedArmor.contents.Contains(text4))
				{
					flag2 = false;
				}
				if (flag2)
				{
					agent.statusEffects.RemoveStatusEffect(text4, false);
				}
			}
			if (item.speedMod > 0)
			{
				agent.SetSpeed(agent.speedStatMod - item.speedMod);
			}
			if (item.enduranceMod > 0)
			{
				agent.SetEndurance(agent.enduranceStatMod - item.enduranceMod);
			}
			if (item.accuracyMod > 0)
			{
				agent.SetAccuracy(agent.accuracyStatMod - item.accuracyMod);
			}
			if (item.strengthMod > 0)
			{
				agent.SetStrength(agent.strengthStatMod - item.strengthMod);
			}
		}
	}

	public bool TargetObject(InvItem item, Agent agent, PlayfieldObject otherObject, string combineType)
	{
		this.MyStart();
		if (Vector2.Distance(agent.curPosition, otherObject.curPosition) > 15f)
		{
			return false;
		}
		bool flag = false;
		if (otherObject.playfieldObjectType == "Agent")
		{
			if (otherObject.playfieldObjectAgent.butlerBot || otherObject.playfieldObjectAgent.mechEmpty)
			{
				return false;
			}
			if ((otherObject.playfieldObjectAgent.slaveOwners.Count > 0 || ((otherObject.playfieldObjectAgent.killerRobot || otherObject.playfieldObjectAgent.copBot || otherObject.playfieldObjectAgent.electronic) && otherObject.hackable && otherObject.playfieldObjectAgent.isPlayer == 0)) && !otherObject.playfieldObjectAgent.dead)
			{
				flag = true;
			}
		}
		if (item.invItemName == "Laptop" && ((otherObject.hackable && otherObject.functional && otherObject.isObjectReal) || flag) && otherObject.interactingAgent == null && otherObject.fire == null && !otherObject.someoneInteracting && otherObject.interactingAgent == null)
		{
			if (combineType == "Combine")
			{
				bool flag2 = true;
				if ((agent.agentName == "Hacker" && agent.oma.superSpecialAbility) || agent.statusEffects.hasTrait("HackImmediate"))
				{
					flag2 = false;
				}
				if (flag)
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					otherObject.playfieldObjectAgent.agentInteractions.LaptopHack(otherObject.playfieldObjectAgent, agent);
					if ((otherObject.playfieldObjectAgent.copBot || (otherObject.playfieldObjectAgent.electronic && !otherObject.playfieldObjectAgent.killerRobot)) && flag2)
					{
						Agent playfieldObjectAgent = otherObject.playfieldObjectAgent;
						playfieldObjectAgent.job = "Follow";
						playfieldObjectAgent.jobCode = jobType.Follow;
						playfieldObjectAgent.SetFollowing(agent);
						playfieldObjectAgent.relationships.StartCoroutine(playfieldObjectAgent.relationships.StopFollowing("Hack", agent));
						if (playfieldObjectAgent.brain.Goals[0].goalCode != goalType.Battle && playfieldObjectAgent.brain.Goals[0].goalCode != goalType.Flee)
						{
							this.gc.spawnerMain.SpawnStateIndicator(playfieldObjectAgent, "Search");
						}
						playfieldObjectAgent.SayDialogue("GettingHacked");
					}
				}
				else
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					((ObjectReal)otherObject).LaptopHack(agent);
				}
			}
			return true;
		}
		if (item.invItemName == "HackingTool" && ((otherObject.hackable && otherObject.functional && otherObject.isObjectReal) || flag) && otherObject.interactingAgent == null && !otherObject.someoneInteracting)
		{
			if (combineType == "Combine")
			{
				bool flag3 = true;
				if ((agent.agentName == "Hacker" && agent.oma.superSpecialAbility) || agent.statusEffects.hasTrait("HackImmediate"))
				{
					flag3 = false;
				}
				if (flag)
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					otherObject.playfieldObjectAgent.agentInteractions.HackingToolHack(otherObject.playfieldObjectAgent, agent);
					agent.interactingUsingItem = item;
					if ((otherObject.playfieldObjectAgent.copBot || (otherObject.playfieldObjectAgent.electronic && !otherObject.playfieldObjectAgent.killerRobot)) && flag3)
					{
						Agent playfieldObjectAgent2 = otherObject.playfieldObjectAgent;
						playfieldObjectAgent2.job = "Follow";
						playfieldObjectAgent2.jobCode = jobType.Follow;
						playfieldObjectAgent2.SetFollowing(agent);
						playfieldObjectAgent2.relationships.StartCoroutine(playfieldObjectAgent2.relationships.StopFollowing("Hack", agent));
						if (playfieldObjectAgent2.brain.Goals[0].goalCode != goalType.Battle && playfieldObjectAgent2.brain.Goals[0].goalCode != goalType.Flee)
						{
							this.gc.spawnerMain.SpawnStateIndicator(playfieldObjectAgent2, "Search");
						}
						playfieldObjectAgent2.SayDialogue("GettingHacked");
					}
				}
				else
				{
					item.invInterface.HideTarget();
					otherObject.InteractFar(agent);
					((ObjectReal)otherObject).HackingToolHack(agent);
					agent.interactingUsingItem = item;
				}
			}
			return true;
		}
		if (item.invItemName == "RemoteControl" && otherObject.hackable && otherObject.functional)
		{
			if (combineType == "Combine")
			{
				Debug.Log("Hacked!");
				item.invInterface.HideTarget();
				agent.worldSpaceGUI.ShowObjectNameDisplay();
				agent.worldSpaceGUI.objectNameDisplayText.text = otherObject.GetComponent<ObjectReal>().objectRealRealName;
				otherObject.GetComponent<ObjectReal>().SwitchLinkOperate(null, null, agent);
			}
			return true;
		}
		if (item.invItemName == "Hypnotizer" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent2 = (Agent)otherObject;
			if (agent != agent2 && !agent2.dead)
			{
				Relationship relationship = agent2.relationships.GetRelationship(agent);
				if (agent2.isPlayer == 0 && relationship.relType != "Friendly" && relationship.relType != "Aligned" && !agent2.preventsMindControl && !agent2.invisible)
				{
					if (combineType == "Combine")
					{
						item.invInterface.HideTarget();
						item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Hypnotizer"), 1);
						agent2.agentInteractions.UseHypnotizer(agent2, agent);
					}
					return true;
				}
			}
		}
		if (item.invItemName == "Hypnotizer2" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent3 = (Agent)otherObject;
			if (agent != agent3 && !agent3.dead)
			{
				Relationship relationship2 = agent3.relationships.GetRelationship(agent);
				if (agent3.isPlayer == 0 && relationship2.relType != "Aligned" && !agent3.preventsMindControl && !agent3.invisible)
				{
					if (combineType == "Combine")
					{
						item.invInterface.HideTarget();
						item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Hypnotizer2"), 1);
						agent3.agentInteractions.UseHypnotizer2(agent3, agent);
					}
					return true;
				}
			}
		}
		if (item.invItemName == "BodySwapper" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent4 = (Agent)otherObject;
			if (agent != agent4 && !agent4.dead && agent4.prisoner == 0)
			{
				agent4.relationships.GetRelationship(agent);
				if (agent4.isPlayer == 0 && (!agent4.preventsMindControl || !(agent4.agentName != "Alien")) && !agent4.invisible)
				{
					if (combineType == "Combine")
					{
						item.invInterface.HideTarget();
						bool flag4 = true;
						if (agent.statusEffects.hasTrait("ThiefToolsMayNotSubtract2"))
						{
							if (this.gc.percentChance(agent.DetermineLuck(80, "ThiefToolsMayNotSubtract", true)))
							{
								flag4 = false;
							}
						}
						else if (agent.statusEffects.hasTrait("ThiefToolsMayNotSubtract") && this.gc.percentChance(agent.DetermineLuck(40, "ThiefToolsMayNotSubtract", true)))
						{
							flag4 = false;
						}
						if (flag4)
						{
							item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("BodySwapper"), 1);
						}
						agent4.agentInteractions.UseBodySwapper(agent4, agent);
					}
					return true;
				}
			}
		}
		if (item.invItemName == "Haterator" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent5 = (Agent)otherObject;
			if (agent5.isPlayer == 0 && !agent5.preventsMindControl && !agent5.invisible && !agent5.dead)
			{
				if (combineType == "Combine")
				{
					item.invInterface.HideTarget();
					item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Haterator"), 1);
					agent5.agentInteractions.UseHaterator(agent5, agent);
				}
				return true;
			}
		}
		if (item.invItemName == "WalkieTalkie" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent6 = (Agent)otherObject;
			if (agent != agent6 && !agent6.dead)
			{
				agent6.relationships.GetRelationship(agent);
				if (agent6.isPlayer == 0 && !agent6.enforcer && agent6.prisoner == 0 && !agent6.invisible && agent6.agentName != "Mayor")
				{
					if (combineType == "Combine")
					{
						List<Agent> list = new List<Agent>();
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent7 = this.gc.agentList[i];
							if (agent7.enforcer && agent7.isPlayer == 0 && Vector2.Distance(agent7.tr.position, agent.tr.position) < 17f)
							{
								list.Add(agent7);
							}
						}
						if (list.Count > 0)
						{
							item.invInterface.HideTarget();
							item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("WalkieTalkie"), 1);
							agent6.agentInteractions.UseWalkieTalkie(agent6, agent);
						}
						else
						{
							agent.SayDialogue("CantUseWalkieTalkie");
							this.gc.audioHandler.Play(agent, "CantDo");
						}
					}
					return true;
				}
			}
		}
		if (item.invItemName == "AmmoStealer" && otherObject.playfieldObjectType == "Agent" && !otherObject.someoneInteracting)
		{
			Agent agent8 = (Agent)otherObject;
			if (agent8.inventory.equippedWeapon.itemType == "WeaponProjectile" && !agent8.invisible && !agent8.dead && agent8 != agent && agent8.isPlayer == 0)
			{
				if (combineType == "Combine")
				{
					agent8.agentInteractions.UseAmmoStealer(agent8, agent);
					InvItem equippedWeapon = agent8.inventory.equippedWeapon;
					float num = (float)equippedWeapon.invItemCount / (float)equippedWeapon.maxAmmo;
					agent8.inventory.SubtractFromItemCount(equippedWeapon, equippedWeapon.invItemCount);
					foreach (InvItem invItem in agent.agentInvDatabase.InvItemList)
					{
						if (invItem.itemType == "WeaponProjectile" && !invItem.noRefills && !invItem.Categories.Contains("NotRealWeapons"))
						{
							int num2 = (int)((float)invItem.maxAmmo * (num / 4f));
							this.gc.mainGUI.invInterface.DirtySlots();
							invItem.invItemCount += num2;
							if (invItem.invItemCount > invItem.maxAmmo)
							{
								invItem.invItemCount = invItem.maxAmmo;
							}
						}
					}
					this.gc.audioHandler.Play(otherObject, "Hack");
					agent8.SpawnParticleEffect("Spawn", otherObject.tr.position);
					item.invInterface.HideTarget();
					item.database.SubtractFromItemCount(agent.agentInvDatabase.FindItem("AmmoStealer"), 1);
				}
				return true;
			}
		}
		return false;
	}

	public bool CombineItems(InvItem item, Agent agent, InvItem otherItem, int slotNum, string combineType)
	{
		this.MyStart();
		if (item.invItemName == otherItem.invItemName && item.stackable)
		{
			if (item.invItemName == "Syringe" && item.contents[0] != otherItem.contents[0])
			{
				return false;
			}
			if (combineType == "Combine")
			{
				if (agent.controllerType != "Keyboard")
				{
					this.gc.audioHandler.Play(agent, "BeginCombine");
				}
				otherItem.agent.mainGUI.invInterface.PutDraggedItemBack();
			}
			return true;
		}
		else
		{
			if (item.invItemName == "Silencer" && otherItem.itemType == "WeaponProjectile" && !otherItem.contents.Contains("Silencer") && item.invItemName != "TranquilizerGun" && otherItem.invItemName != "TranquilizerGun" && item.invItemName != "WaterPistol" && otherItem.invItemName != "WaterPistol" && otherItem.invItemName != "OilContainer" && otherItem.invItemName != "Flamethrower" && otherItem.invItemName != "GhostGibber" && otherItem.invItemName != "LeafBlower" && otherItem.invItemName != "FireExtinguisher" && otherItem.invItemName != "ResearchGun")
			{
				if (combineType == "Combine")
				{
					otherItem.contents.Add("Silencer");
					agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("Silencer"), 1);
					agent.mainGUI.invInterface.HideDraggedItem();
					agent.mainGUI.invInterface.HideTarget();
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "WaterPistol" && (otherItem.invItemName == "Syringe" || (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))))
			{
				if (combineType == "Combine")
				{
					item.contents.Clear();
					InvItem invItem = item;
					if (agent.controllerType != "Keyboard")
					{
						invItem = agent.inventory.FindItem("WaterPistol");
					}
					if (otherItem.invItemName == "Syringe" || otherItem.invItemName == "Cocktail")
					{
						this.AddToWaterPistol(invItem, agent, otherItem.contents[0], false, false);
					}
					else if (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))
					{
						this.AddToWaterPistol(invItem, agent, otherItem.statusEffect, true, false);
					}
					if (otherItem.isArmor || otherItem.isArmorHead || otherItem.hasCharges || (otherItem.isWeapon && otherItem.itemType != "WeaponThrown"))
					{
						agent.agentInvDatabase.DestroyItem(otherItem);
					}
					else
					{
						agent.agentInvDatabase.SubtractFromItemCount(otherItem, 1);
					}
					agent.mainGUI.invInterface.HideDraggedItem();
					agent.mainGUI.invInterface.HideTarget();
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "IdentifyWand" && otherItem.invItemName == "Syringe" && !agent.statusEffects.hasTrait("IdentifyScience"))
			{
				bool flag = true;
				InvItem invItem2;
				if (item.invItemName == "IdentifyWand")
				{
					invItem2 = otherItem;
				}
				else
				{
					invItem2 = item;
				}
				if (this.gc.syringesIdentified.Contains(invItem2.contents[0]))
				{
					flag = false;
				}
				if (flag)
				{
					if (combineType == "Combine")
					{
						agent.statusEffects.IdentifySyringe(invItem2.contents[0]);
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("IdentifyWand"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					return true;
				}
			}
			if (item.invItemName == "IdentifyWand" && otherItem.invItemName == "Cocktail")
			{
				InvItem invItem3;
				if (item.invItemName == "IdentifyWand")
				{
					invItem3 = otherItem;
				}
				else
				{
					invItem3 = item;
				}
				if (!invItem3.identifiedContents)
				{
					if (combineType == "Combine")
					{
						invItem3.identifiedContents = true;
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("IdentifyWand"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					return true;
				}
			}
			if (item.invItemName == "AccuracyMod" && otherItem.itemType == "WeaponProjectile" && !otherItem.contents.Contains("AccuracyMod") && item.invItemName != "WaterPistol" && otherItem.invItemName != "WaterPistol" && otherItem.invItemName != "OilContainer" && otherItem.invItemName != "ResearchGun")
			{
				if (combineType == "Combine")
				{
					if (item.isWeapon)
					{
						item.contents.Add("AccuracyMod");
						agent.inventory.ReplaceItem(agent.mainGUI.invInterface.draggedInvItem, slotNum);
						agent.mainGUI.invInterface.HideDraggedItem();
					}
					else if (otherItem.isWeapon)
					{
						otherItem.contents.Add("AccuracyMod");
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("AccuracyMod"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					if (this.gc.levelType == "Tutorial")
					{
						this.gc.tutorial.CombineItems();
					}
				}
				return true;
			}
			if (item.invItemName == "AmmoCapacityMod" && otherItem.itemType == "WeaponProjectile" && !otherItem.contents.Contains("AmmoCapacityMod") && item.invItemName != "WaterPistol" && otherItem.invItemName != "WaterPistol" && otherItem.invItemName != "OilContainer" && item.invItemName != "OilContainer" && item.invItemName != "Taser" && otherItem.invItemName != "Taser" && item.invItemName != "ResearchGun" && otherItem.invItemName != "ResearchGun")
			{
				if (combineType == "Combine")
				{
					if (item.isWeapon)
					{
						item.contents.Add("AmmoCapacityMod");
						agent.inventory.ReplaceItem(agent.mainGUI.invInterface.draggedInvItem, slotNum);
						agent.mainGUI.invInterface.HideDraggedItem();
						item.maxAmmo = (int)((float)item.maxAmmo * 1.4f);
						item.itemValue = (int)((float)item.itemValue * 1.4f);
					}
					else if (otherItem.isWeapon)
					{
						otherItem.contents.Add("AmmoCapacityMod");
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("AmmoCapacityMod"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
						otherItem.maxAmmo = (int)((float)otherItem.maxAmmo * 1.4f);
						otherItem.itemValue = (int)((float)otherItem.itemValue * 1.4f);
					}
				}
				return true;
			}
			if (item.invItemName == "RateOfFireMod" && otherItem.itemType == "WeaponProjectile" && !otherItem.contents.Contains("RateOfFireMod") && item.invItemName != "WaterPistol" && otherItem.invItemName != "WaterPistol" && otherItem.invItemName != "OilContainer" && item.invItemName != "Taser" && otherItem.invItemName != "Taser" && !item.rapidFire && !otherItem.rapidFire && item.invItemName != "ResearchGun" && otherItem.invItemName != "ResearchGun")
			{
				if (combineType == "Combine")
				{
					if (item.isWeapon)
					{
						item.contents.Add("RateOfFireMod");
						agent.inventory.ReplaceItem(agent.mainGUI.invInterface.draggedInvItem, slotNum);
						agent.mainGUI.invInterface.HideDraggedItem();
					}
					else if (otherItem.isWeapon)
					{
						otherItem.contents.Add("RateOfFireMod");
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("RateOfFireMod"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
				}
				return true;
			}
			if (item.invItemName == "RubberBulletsMod" && otherItem.itemType == "WeaponProjectile" && !otherItem.contents.Contains("RubberBulletsMod") && (item.invItemName == "Pistol" || item.invItemName == "Shotgun" || item.invItemName == "MachineGun" || item.invItemName == "Revolver" || otherItem.invItemName == "Pistol" || otherItem.invItemName == "Shotgun" || otherItem.invItemName == "MachineGun" || otherItem.invItemName == "Revolver"))
			{
				if (combineType == "Combine")
				{
					if (item.isWeapon)
					{
						item.contents.Add("RubberBulletsMod");
						agent.inventory.ReplaceItem(agent.mainGUI.invInterface.draggedInvItem, slotNum);
						agent.mainGUI.invInterface.HideDraggedItem();
					}
					else if (otherItem.isWeapon)
					{
						otherItem.contents.Add("RubberBulletsMod");
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("RubberBulletsMod"), 1);
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
				}
				return true;
			}
			if (item.invItemName == "DrinkMixer" && (otherItem.invItemName == "Syringe" || (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))))
			{
				if (combineType == "Combine")
				{
					if (otherItem.invItemName == "Cocktail")
					{
						this.gc.audioHandler.Play(agent, "CantDo");
					}
					else
					{
						if (agent.agentInvDatabase.equippedWeapon == otherItem)
						{
							agent.agentInvDatabase.UnequipWeapon();
						}
						else if (agent.agentInvDatabase.equippedArmor == otherItem)
						{
							agent.agentInvDatabase.UnequipArmor();
						}
						else if (agent.agentInvDatabase.equippedArmorHead == otherItem)
						{
							agent.agentInvDatabase.UnequipArmorHead();
						}
						if (otherItem.isArmor || otherItem.isArmorHead || otherItem.hasCharges || (otherItem.isWeapon && otherItem.itemType != "WeaponThrown"))
						{
							agent.agentInvDatabase.DestroyItem(otherItem);
						}
						else
						{
							agent.agentInvDatabase.SubtractFromItemCount(otherItem, 1);
						}
						InvItem invItem4 = new InvItem();
						invItem4.invItemName = "Cocktail";
						invItem4.invItemCount = 1;
						invItem4.contents.Clear();
						invItem4.SetupDetails(false);
						if (otherItem.invItemName == "Syringe")
						{
							invItem4.contents.Clear();
							invItem4.contents.Add(otherItem.contents[0]);
							if (this.gc.syringesIdentified.Contains(otherItem.contents[0]) || agent.statusEffects.hasTrait("IdentifyScience") || otherItem.identifiedContents)
							{
								invItem4.identifiedContents = true;
							}
						}
						else if (otherItem.itemType == "Consumable" && otherItem.Categories.Contains("Drugs"))
						{
							invItem4.contents.Clear();
							invItem4.contents.Add(otherItem.statusEffect);
							invItem4.identifiedContents = true;
						}
						agent.inventory.AddItemOrDrop(invItem4);
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
				}
				return true;
			}
			if (item.invItemName == "FoodProcessor" && !otherItem.Categories.Contains("Food") && !otherItem.questItem && otherItem.invItemName != "Money" && otherItem.invItemName != "BananaPeel" && item != otherItem && !otherItem.CantDrop(agent) && otherItem.itemValue != 0)
			{
				if (combineType == "Combine")
				{
					InvItem invItem5 = agent.agentInvDatabase.FindItem("FoodProcessor");
					InvItem invItem6;
					if (item.invItemName == "FoodProcessor")
					{
						invItem6 = otherItem;
					}
					else
					{
						invItem6 = item;
					}
					if (agent.agentInvDatabase.equippedWeapon == invItem6)
					{
						agent.agentInvDatabase.UnequipWeapon();
					}
					else if (agent.agentInvDatabase.equippedArmor == invItem6)
					{
						agent.agentInvDatabase.UnequipArmor();
					}
					else if (agent.agentInvDatabase.equippedArmorHead == invItem6)
					{
						agent.agentInvDatabase.UnequipArmorHead();
					}
					if (invItem6.isArmor || invItem6.isArmorHead || invItem6.hasCharges || (invItem6.isWeapon && invItem6.itemType != "WeaponThrown"))
					{
						agent.agentInvDatabase.DestroyItem(invItem6);
					}
					else
					{
						agent.agentInvDatabase.SubtractFromItemCount(invItem6, 1);
					}
					if (!this.gc.challenges.Contains("NoLimits"))
					{
						agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("FoodProcessor"), 1);
					}
					if (invItem5.invItemCount <= 0)
					{
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
					}
					InvItem invItem7 = new InvItem();
					invItem7.invItemName = "Fud";
					invItem7.invItemCount = 1;
					invItem7.contents.Clear();
					invItem7.SetupDetails(false);
					if (otherItem.invItemName == "FoodProcessor")
					{
						agent.inventory.AddItemOrDrop(invItem7);
						agent.mainGUI.invInterface.HideDraggedItem();
					}
					else
					{
						agent.inventory.AddItemOrDrop(invItem7);
					}
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "AmmoProcessor" && item.itemType != "WeaponProjectile" && !otherItem.questItem && otherItem.invItemName != "Money" && item != otherItem && !otherItem.CantDrop(agent) && otherItem.itemValue != 0)
			{
				if (combineType == "Combine")
				{
					bool flag2 = false;
					foreach (InvItem invItem8 in agent.agentInvDatabase.InvItemList)
					{
						if (invItem8.itemType == "WeaponProjectile" && !invItem8.noRefills && !invItem8.Categories.Contains("NotRealWeapons"))
						{
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						InvItem invItem9 = agent.agentInvDatabase.FindItem("AmmoProcessor");
						InvItem invItem10;
						if (item.invItemName == "AmmoProcessor")
						{
							invItem10 = otherItem;
						}
						else
						{
							invItem10 = item;
						}
						if (agent.agentInvDatabase.equippedWeapon == invItem10)
						{
							agent.agentInvDatabase.UnequipWeapon();
						}
						else if (agent.agentInvDatabase.equippedArmor == invItem10)
						{
							agent.agentInvDatabase.UnequipArmor();
						}
						else if (agent.agentInvDatabase.equippedArmorHead == invItem10)
						{
							agent.agentInvDatabase.UnequipArmorHead();
						}
						if (invItem10.isArmor || invItem10.isArmorHead || invItem10.hasCharges || (invItem10.isWeapon && invItem10.itemType != "WeaponThrown"))
						{
							agent.agentInvDatabase.DestroyItem(invItem10);
						}
						else
						{
							agent.agentInvDatabase.SubtractFromItemCount(invItem10, 1);
						}
						if (!this.gc.challenges.Contains("NoLimits"))
						{
							agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("AmmoProcessor"), 1);
						}
						if (invItem9.invItemCount <= 0)
						{
							agent.mainGUI.invInterface.HideDraggedItem();
							agent.mainGUI.invInterface.HideTarget();
						}
						float num = Mathf.Clamp01((float)invItem10.itemValue / 150f);
						int num2 = 0;
						foreach (InvItem invItem11 in agent.agentInvDatabase.InvItemList)
						{
							if (invItem11.itemType == "WeaponProjectile" && !invItem11.noRefills && !invItem11.Categories.Contains("NotRealWeapons"))
							{
								int num3 = Mathf.Clamp((int)((float)invItem11.maxAmmo * num), 1, 1000);
								this.gc.mainGUI.invInterface.DirtySlots();
								invItem11.invItemCount += num3;
								if (invItem11.invItemCount > invItem11.maxAmmo)
								{
									invItem11.invItemCount = invItem11.maxAmmo;
								}
								agent.agentInvDatabase.StartCoroutine(agent.agentInvDatabase.EquipItemAnim(agent.agentInvDatabase.InvItemList[num2]));
							}
							num2++;
						}
						if (otherItem.invItemName == "AmmoProcessor")
						{
							agent.mainGUI.invInterface.HideDraggedItem();
						}
						this.gc.audioHandler.Play(agent, "CombineItem");
					}
					else
					{
						agent.SayDialogue("CantUseAmmoProcessor");
						this.gc.audioHandler.Play(agent, "CantDo");
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
					}
				}
				return true;
			}
			if (item.invItemName == "BombMaker" && !otherItem.questItem && otherItem.invItemName != "Money" && otherItem.invItemName != "RemoteBomb" && otherItem.invItemName != "BombTrigger" && item != otherItem && !otherItem.CantDrop(agent) && otherItem.itemValue != 0 && item != otherItem)
			{
				if (combineType == "Combine")
				{
					InvItem invItem12 = agent.agentInvDatabase.FindItem("BombMaker");
					InvItem invItem13;
					if (item.invItemName == "BombMaker")
					{
						invItem13 = otherItem;
					}
					else
					{
						invItem13 = item;
					}
					if (agent.agentInvDatabase.equippedWeapon == invItem13)
					{
						agent.agentInvDatabase.UnequipWeapon();
					}
					else if (agent.agentInvDatabase.equippedArmor == invItem13)
					{
						agent.agentInvDatabase.UnequipArmor();
					}
					else if (agent.agentInvDatabase.equippedArmorHead == invItem13)
					{
						agent.agentInvDatabase.UnequipArmorHead();
					}
					if (invItem13.isArmor || invItem13.isArmorHead || invItem13.hasCharges || (invItem13.isWeapon && invItem13.itemType != "WeaponThrown"))
					{
						agent.agentInvDatabase.DestroyItem(invItem13);
					}
					else
					{
						agent.agentInvDatabase.SubtractFromItemCount(invItem13, 1);
					}
					int num4 = 0;
					int i = invItem12.invItemCount;
					i += agent.determineMoneyCost(invItem13, invItem13.itemValue, "BombMaker");
					while (i >= 100)
					{
						i -= 100;
						num4++;
					}
					invItem12.invItemCount = i;
					for (int j = 0; j < num4; j++)
					{
						InvItem invItem14 = new InvItem();
						invItem14.invItemName = "RemoteBomb";
						invItem14.invItemCount = 1;
						invItem14.contents.Clear();
						invItem14.SetupDetails(false);
						if (otherItem.invItemName == "BombMaker")
						{
							agent.inventory.AddItemOrDrop(invItem14);
						}
						else
						{
							agent.inventory.AddItemOrDrop(invItem14);
						}
					}
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "PortableSellOMatic" && !otherItem.questItem && otherItem.invItemName != "Money" && otherItem.itemValue != 0 && item != otherItem && !otherItem.CantDrop(agent))
			{
				if (combineType == "Combine")
				{
					if (agent.agentInvDatabase.equippedWeapon == otherItem)
					{
						agent.agentInvDatabase.UnequipWeapon();
					}
					else if (agent.agentInvDatabase.equippedArmor == otherItem)
					{
						agent.agentInvDatabase.UnequipArmor();
					}
					else if (agent.agentInvDatabase.equippedArmorHead == otherItem)
					{
						agent.agentInvDatabase.UnequipArmorHead();
					}
					if (otherItem.invItemName == agent.oma.bigQuestTarget1)
					{
						if (this.gc.serverPlayer)
						{
							this.gc.quests.AddBigQuestPoints(agent, otherItem, "SellItem");
						}
						else
						{
							this.gc.playerAgent.objectMult.CallCmdAddBigQuestPoints("SellItem");
						}
					}
					if (otherItem.isArmor || otherItem.isArmorHead || otherItem.hasCharges || (otherItem.isWeapon && otherItem.itemType != "WeaponThrown"))
					{
						agent.agentInvDatabase.DestroyItem(otherItem);
					}
					else
					{
						agent.agentInvDatabase.SubtractFromItemCount(otherItem, 1);
					}
					InvItem invItem15 = new InvItem();
					invItem15.invItemName = "Money";
					invItem15.invItemCount = agent.determineMoneyCostSelling(otherItem, otherItem.itemValue, "PortableSellOMatic");
					invItem15.ItemSetup(true);
					agent.inventory.AddItemOrDrop(invItem15);
					this.gc.audioHandler.Play(agent, "BuyItem");
				}
				return true;
			}
			if (item.invItemName == "ArmorDurabilityDoubler" && (otherItem.isArmor || otherItem.isArmorHead) && otherItem.initCount != 1)
			{
				if (combineType == "Combine")
				{
					otherItem.invItemCount = 200;
					agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("ArmorDurabilityDoubler"), 1);
					if (item.invItemName == "ArmorDurabilityDoubler")
					{
						agent.mainGUI.invInterface.HideDraggedItem();
						agent.mainGUI.invInterface.HideTarget();
					}
					else
					{
						agent.mainGUI.invInterface.PutDraggedItemBack();
					}
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			if (item.invItemName == "MeleeDurabilityDoubler" && otherItem.itemType == "WeaponMelee")
			{
				if (combineType == "Combine")
				{
					otherItem.invItemCount = 200;
					agent.agentInvDatabase.SubtractFromItemCount(agent.agentInvDatabase.FindItem("MeleeDurabilityDoubler"), 1);
					agent.mainGUI.invInterface.HideDraggedItem();
					agent.mainGUI.invInterface.HideTarget();
					this.gc.audioHandler.Play(agent, "CombineItem");
				}
				return true;
			}
			return false;
		}
	}
}
