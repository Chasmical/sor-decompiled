using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.Networking;

public class AgentInteractions
{
	public bool allAttack;

	public bool allGoHere;

	public bool secondSelect;

	public Agent interactor;

	private List<string> buttons;

	private List<string> buttonsExtra;

	private List<int> buttonPrices;

	private Agent mostRecentAgent;

	private Agent mostRecentInteractingAgent;

	public void DetermineButtons(Agent agent, Agent interactingAgent, List<string> buttons1, List<string> buttonsExtra1, List<int> buttonPrices1)
	{
		this.buttons = buttons1;
		this.buttonsExtra = buttonsExtra1;
		this.buttonPrices = buttonPrices1;
		this.mostRecentAgent = agent;
		this.mostRecentInteractingAgent = interactingAgent;
		bool flag = false;
		if (this.secondSelect)
		{
			this.secondSelect = false;
		}
		if (agent == agent.gc.playerAgent)
		{
			if (agent.personalObjectButtonsType == "Kick" || agent.personalObjectButtonsType == "Ban")
			{
				for (int i = 0; i < agent.gc.playerAgentList.Count; i++)
				{
					Agent agent2 = agent.gc.playerAgentList[i];
					if (agent2.agentRealName != "E_" && agent2.agentRealName != string.Empty && agent2.agentRealName != null && agent2 != agent.gc.playerAgent)
					{
						this.AddButton(agent2.playerUniqueID);
					}
				}
			}
			if (agent.personalObjectButtonsType == "Emote")
			{
				this.AddButton("PlayerList");
				this.AddButton("HelpEmote");
				this.AddButton("FollowMeEmote");
				this.AddButton("WaitHereEmote");
				this.AddButton("TakeItEmote");
				this.AddButton("YesEmote");
				this.AddButton("NoEmote");
				this.AddButton("ThankYouEmote");
				if (agent.gc.serverPlayer && agent.gc.playerAgentList.Count > 1 && agent.gc.sessionDataBig.multGameType == "Internet" && !agent.gc.consoleVersion)
				{
					this.AddButton("KickEmote");
					this.AddButton("BanEmote");
				}
			}
		}
		if (agent.gc.levelType == "HomeBase" && agent != interactingAgent)
		{
			string agentName = agent.agentName;
			switch (agentName)
			{
			case "Hobo":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "Gangbanger":
				if (agent.gc.multiplayerMode)
				{
					agent.SayDialogue("Interact");
					agent.gc.audioHandler.Play(agent, "AgentTalk");
				}
				else
				{
					agent.SayDialogue("InteractHB");
					agent.gc.audioHandler.Play(agent, "AgentTalk");
					if (!agent.gc.fourPlayerMode && !agent.gc.coopMode)
					{
						this.AddButton("StartCoop");
						this.AddButton("Start3Player");
						this.AddButton("Start4Player");
						if (!agent.gc.consoleVersion)
						{
							this.AddButton("StartOnline");
						}
					}
					else if (agent.gc.coopMode)
					{
						this.AddButton("EndCoop");
						this.AddButton("Start3Player");
						this.AddButton("Start4Player");
						if (!agent.gc.consoleVersion)
						{
							this.AddButton("StartOnline");
						}
					}
					else if (agent.gc.fourPlayerMode && agent.gc.sessionDataBig.threePlayer)
					{
						this.AddButton("EndCoop");
						this.AddButton("StartCoop");
						this.AddButton("Start4Player");
						if (!agent.gc.consoleVersion)
						{
							this.AddButton("StartOnline");
						}
					}
					else if (agent.gc.fourPlayerMode && !agent.gc.sessionDataBig.threePlayer)
					{
						this.AddButton("EndCoop");
						this.AddButton("StartCoop");
						this.AddButton("Start3Player");
						if (!agent.gc.consoleVersion)
						{
							this.AddButton("StartOnline");
						}
					}
				}
				return;
			case "Soldier":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				this.AddButton("Loadouts");
				return;
			case "Hacker":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				this.AddButton("Challenges");
				this.AddButton("MutatorConfigs");
				return;
			case "Doctor":
				if (agent.gc.justFinishedTutorial && agent.gc.tutorialSeeDoctor && !agent.gc.cinematics.didDoctorAfterTutorial)
				{
					agent.gc.cinematics.DoctorAfterTutorial(agent);
				}
				else
				{
					agent.SayDialogue("InteractHB");
					agent.gc.audioHandler.Play(agent, "AgentTalk");
					this.AddButton("UnlockTraits");
					this.AddButton("TraitConfigs");
				}
				return;
			case "Thief":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				this.AddButton("UnlockItems");
				this.AddButton("RewardConfigs");
				return;
			case "Scientist":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				if (agent.gc.serverPlayer && interactingAgent.isPlayer == 1)
				{
					this.AddButton("SetSeed");
					if (agent.gc.sessionDataBig.userSetSeed != string.Empty && agent.gc.sessionDataBig.userSetSeed != null)
					{
						this.AddButton("ClearSeed");
					}
				}
				else
				{
					agent.SayDialogue("CantSetSeed");
				}
				return;
			case "Athlete":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "Gorilla":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "Vampire":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "ShapeShifter":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "WerewolfB":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "Zombie":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "ResistanceLeader":
				if (agent.extraVar == 30)
				{
					agent.Say(agent.gc.nameDB.GetName("Tut_BathroomLine_2", "Dialogue"));
				}
				else if (agent.extraVar == 3 && !agent.gc.multiplayerMode)
				{
					agent.Say(agent.gc.nameDB.GetName("ResistanceLeaderGiveTutorialHB", "Dialogue"));
					this.AddButton("StartTutorial");
				}
				else
				{
					agent.SayDialogue("InteractHB");
				}
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "GangbangerB":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			case "Musician":
				agent.SayDialogue("InteractHB");
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				return;
			}
			agent.SayDialogue("InteractHB");
			agent.gc.audioHandler.Play(agent, "AgentTalk");
			return;
		}
		if (agent.gc.levelType == "Tutorial")
		{
			string agentName2 = agent.agentName;
			if (agentName2 != null)
			{
				if (agentName2 == "Soldier")
				{
					agent.SayDialogue("Interact");
					agent.gc.audioHandler.Play(agent, "AgentTalk");
					this.AddButton("EndTutorial");
					return;
				}
			}
		}
		if (agent.mechEmpty)
		{
			if (interactingAgent.statusEffects.hasSpecialAbility("MechTransform"))
			{
				if (!interactingAgent.transforming)
				{
					if (agent.health <= 1f)
					{
						interactingAgent.SayDialogue("MechNeedsOil");
						InvItem invItem = interactingAgent.inventory.FindItem("OilContainer");
						if (invItem == null)
						{
							agent.gc.audioHandler.Play(interactingAgent, "CantDo");
							return;
						}
						if (invItem.invItemCount > 0)
						{
							this.AddButton("GiveMechOil");
							return;
						}
						agent.gc.audioHandler.Play(interactingAgent, "CantDo");
						return;
					}
					else
					{
						if (agent.health < agent.healthMax)
						{
							this.AddButton("EnterMech");
							this.AddButton("GiveMechOil");
							return;
						}
						interactingAgent.statusEffects.PressedSpecialAbility();
						return;
					}
				}
			}
			else
			{
				if (interactingAgent.mechFilled)
				{
					interactingAgent.SayDialogue("CantMechUseAugmentationBooth");
					return;
				}
				interactingAgent.SayDialogue("CantTransformMech");
				return;
			}
		}
		if (agent.oma.bodyGuarded && interactingAgent.statusEffects.hasTrait("Bodyguard") && agent.dead)
		{
			if (interactingAgent.statusEffects.hasTrait("MusicianTakesLessHealth") || (interactingAgent.oma.superSpecialAbility && interactingAgent.agentName == "Bouncer"))
			{
				if (agent.gc.challenges.Contains("LowHealth"))
				{
					this.AddButton("ReviveBodyguard", " - 7HP");
				}
				else
				{
					this.AddButton("ReviveBodyguard", " - 15HP");
				}
			}
			else if (agent.gc.challenges.Contains("LowHealth"))
			{
				this.AddButton("ReviveBodyguard", " - 15HP");
			}
			else
			{
				this.AddButton("ReviveBodyguard", " - 30HP");
			}
			return;
		}
		if (!agent.oma.mindControlled)
		{
			if (interactingAgent.interactionHelper.interactingFar && !interactingAgent.interactionHelper.interactingCounter)
			{
				bool flag2 = true;
				if ((interactingAgent.agentName == "Hacker" && interactingAgent.oma.superSpecialAbility) || interactingAgent.statusEffects.hasTrait("HackImmediate"))
				{
					flag2 = false;
				}
				string agentName3 = agent.agentName;
				if (agentName3 != null)
				{
					if (agentName3 == "Robot")
					{
						if (!agent.justFinishedOperating && flag2)
						{
							agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
						}
						else
						{
							agent.gc.unlocks.DoUnlock("RobotPlayer", "Agent");
							this.AddButton("TamperRobotAim");
						}
						goto IL_0E3E;
					}
					if (agentName3 == "CopBot")
					{
						if (!agent.justFinishedOperating && flag2)
						{
							agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
						}
						else
						{
							agent.gc.unlocks.DoUnlock("RobotPlayer", "Agent");
							this.AddButton("RobotEnrage");
						}
						goto IL_0E3E;
					}
					if (agentName3 == "RobotPlayer")
					{
						if (!agent.justFinishedOperating && flag2)
						{
							agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
						}
						else
						{
							agent.gc.unlocks.DoUnlock("RobotPlayer", "Agent");
							this.AddButton("RobotEnrage");
						}
						goto IL_0E3E;
					}
					if (agentName3 == "Slave")
					{
						if (!agent.justFinishedOperating && flag2)
						{
							agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
						}
						else
						{
							this.AddButton("DeactivateHelmet");
							this.AddButton("BlowUpHelmet");
						}
						goto IL_0E3E;
					}
				}
				if (agent.slaveOwners.Count > 0)
				{
					if (!agent.justFinishedOperating && flag2)
					{
						agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
					}
					else
					{
						this.AddButton("DeactivateHelmet");
						this.AddButton("BlowUpHelmet");
					}
				}
				IL_0E3E:
				if (!flag2)
				{
					agent.ShowObjectButtons();
				}
				return;
			}
			if (!agent.gc.serverPlayer && agent.relationships.GetRelCode(interactingAgent) == relStatus.Annoyed && (agent.gang != interactingAgent.gangMugging || agent.gang == 0) && agent.doingMugging != interactingAgent.agentID && !interactingAgent.statusEffects.hasTrait("Mugger") && !interactingAgent.statusEffects.hasTrait("Mugger2"))
			{
				return;
			}
			if (agent.oma.modProtectsProperty > 0)
			{
				string rel = agent.relationships.GetRel(interactingAgent);
				if (rel == "Hateful" || rel == "Annoyed" || rel == "Neutral")
				{
					if (agent.ModProtectsProperty2Check(interactingAgent) && (!(rel == "Annoyed") || (!interactingAgent.statusEffects.hasTrait("Mugger") && !interactingAgent.statusEffects.hasTrait("Mugger2"))))
					{
						agent.relationships.ProtectOwnedLight(interactingAgent, agent.relationships.GetRelationship(interactingAgent));
						agent.movement.RotateToObject(interactingAgent.go);
						if (agent.relationships.GetRel(interactingAgent) == "Annoyed" || agent.relationships.GetRel(interactingAgent) == "Hateful")
						{
							return;
						}
					}
					else if (agent.oma.modProtectsProperty == 1 && (!interactingAgent.ownersNotHostile || (!interactingAgent.statusEffects.hasTrait("Mugger") && !interactingAgent.statusEffects.hasTrait("Mugger2"))))
					{
						agent.relationships.ProtectOwned(interactingAgent, agent.relationships.GetRelationship(interactingAgent));
						agent.movement.RotateToObject(interactingAgent.go);
						if (agent.relationships.GetRel(interactingAgent) == "Hateful")
						{
							return;
						}
					}
				}
			}
			if (!agent.CanUnderstandEachOther(interactingAgent, false, true))
			{
				if (agent.statusEffects.hasStatusEffect("HearingBlocked"))
				{
					agent.SayDialogue("CantHear");
				}
				else
				{
					agent.SayDialogue("Interact");
				}
				agent.gc.audioHandler.Play(agent, "AgentTalk");
				agent.movement.RotateToObject(interactingAgent.go);
				return;
			}
			if (interactingAgent.statusEffects.hasTrait("EveryoneHatesZombie") && agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Friendly" && agent.relationships.GetRel(interactingAgent) != "Submissive" && !agent.zombified && agent.questGiverQuest == null && agent.questEnderQuest == null && !agent.oma.bodyGuarded)
			{
				if (agent.ModProtectsProperty2Check(interactingAgent))
				{
					agent.relationships.ProtectOwnedLight(interactingAgent, agent.relationships.GetRelationship(interactingAgent));
				}
				else if (agent.oma.modProtectsProperty == 1)
				{
					agent.relationships.ProtectOwned(interactingAgent, agent.relationships.GetRelationship(interactingAgent));
				}
				agent.movement.RotateToObject(interactingAgent.go);
				return;
			}
			if (agent.relationships.GetRelCode(interactingAgent) == relStatus.Annoyed && agent.relationships.GetStrikes(interactingAgent) > 1f && (agent.gang != interactingAgent.gangMugging || agent.gang == 0) && agent.doingMugging != interactingAgent.agentID && !interactingAgent.statusEffects.hasTrait("Mugger") && !interactingAgent.statusEffects.hasTrait("Mugger2") && !agent.oma.bodyGuarded)
			{
				return;
			}
			if (agent.extraVarString4 != string.Empty && agent.extraVarString4 != null)
			{
				this.AddButton("TalkAgent");
			}
			if (agent.questGiverQuest != null && agent.questGiverQuest.questStatus != "Failed" && agent.questGiverQuest.questStatus != "Done")
			{
				this.AddButton("Quest");
				flag = true;
			}
			if (agent.questEnderQuest != null && !flag && agent.questEnderQuest.questStatus == "Completed")
			{
				this.AddButton("Quest");
			}
			if (agent.oma.guardTarget && interactingAgent.bigQuest == "Guard")
			{
				bool flag3 = true;
				for (int j = 0; j < agent.gc.agentList.Count; j++)
				{
					if (agent.gc.agentList[j].guardTargetKill && agent.gc.agentList[j] != agent)
					{
						flag3 = false;
						break;
					}
				}
				if (flag3)
				{
					this.AddButton("StartGuardSequence");
				}
			}
			if (agent.oma.hasCourierPackage && interactingAgent.bigQuest == "Courier" && (interactingAgent.inventory.HasItem("CourierPackage") || interactingAgent.inventory.HasItem("CourierPackageBroken")))
			{
				this.AddButton("GetCourierPackage");
			}
		}
		bool flag4 = false;
		bool flag5 = false;
		if (agent.inventory.HasItem("Key"))
		{
			flag4 = true;
		}
		if (agent.inventory.HasItem("SafeCombination"))
		{
			flag5 = true;
		}
		if (agent.gc.multiplayerMode && !agent.gc.serverPlayer)
		{
			if (agent.oma.hasKey)
			{
				flag4 = true;
			}
			if (agent.oma.hasSafeCombination)
			{
				flag5 = true;
			}
		}
		if ((agent.relationships.GetRel(interactingAgent) == "Aligned" || agent.relationships.GetRel(interactingAgent) == "Loyal" || agent.relationships.GetRel(interactingAgent) == "Submissive") && agent.isPlayer == 0 && agent.startingChunkRealDescription != "Generic")
		{
			if (flag4 && flag5)
			{
				this.AddButton("GiveMeKeyAndSafeCombination");
			}
			else if (flag4)
			{
				this.AddButton("GiveMeKey");
			}
			else if (flag5)
			{
				this.AddButton("GiveMeSafeCombination");
			}
		}
		else if (interactingAgent.statusEffects.hasTrait("ArtOfTheDeal") && agent.isPlayer == 0 && agent.startingChunkRealDescription != "Generic")
		{
			if (flag4 && agent.startingChunkRealDescription != "Hotel" && flag5)
			{
				this.AddButton("BuyKeyAndSafeCombination", agent.determineMoneyCost("BuyKeyAndSafeCombination"));
			}
			else if (flag4 && agent.startingChunkRealDescription != "Hotel")
			{
				this.AddButton("BuyKey", agent.determineMoneyCost("BuyKey"));
			}
			else if (flag5)
			{
				this.AddButton("BuySafeCombination", agent.determineMoneyCost("BuySafeCombination"));
			}
		}
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		bool flag10 = false;
		bool flag11 = false;
		bool flag12 = false;
		if (agent.employer == interactingAgent)
		{
			if (!agent.dead)
			{
				flag6 = true;
			}
			if (agent.CanCommandStandGuard(agent, interactingAgent) && !agent.oma.bodyGuarded)
			{
				flag7 = true;
			}
			if (agent.CanCommandAttack(agent, interactingAgent) && !agent.oma.bodyGuarded)
			{
				flag8 = true;
			}
			if (agent.slaveOwners.Contains(interactingAgent) && !agent.oma.bodyGuarded)
			{
				flag9 = true;
			}
			flag10 = true;
			if (agent.oma.bodyGuarded)
			{
				flag10 = false;
			}
			if (agent.rescueForQuest != null && agent.rescueForQuest.questStatus != "Done")
			{
				flag10 = false;
			}
			if (!agent.gc.serverPlayer && agent.oma.rescuingForQuest)
			{
				flag10 = false;
			}
			if (agent.slaveOwners.Contains(interactingAgent))
			{
				flag10 = false;
			}
			if (interactingAgent.statusEffects.hasTrait("MedicalProfessional"))
			{
				flag11 = true;
			}
		}
		if (agent.formerEmployer == interactingAgent)
		{
			if (!agent.dead)
			{
				flag6 = true;
			}
			if (interactingAgent.statusEffects.hasTrait("MedicalProfessional"))
			{
				flag11 = true;
			}
		}
		bool flag13 = false;
		Quest quest = null;
		Quest quest2 = null;
		if (!agent.gc.serverPlayer)
		{
			if (agent.oma.hasQuestItem && agent.oma.questNum != -1)
			{
				quest2 = agent.gc.mainGUI.questSheetScript.questSlot[agent.oma.questNum].myQuest;
				if (quest2.questType == "KillAndRetrieve" && quest2.questStatus != "Failed" && quest2.questStatus != "NotAccepted")
				{
					flag13 = true;
				}
			}
			else if (agent.killForQuest != null && (agent.killForQuest.questType == "Kill" || agent.killForQuest.questType == "KillAll"))
			{
				quest = agent.killForQuest;
			}
		}
		else if (agent.killForQuest != null)
		{
			if (agent.killForQuest.questType == "Kill" || agent.killForQuest.questType == "KillAll")
			{
				quest = agent.killForQuest;
			}
			else
			{
				quest2 = agent.killForQuest;
			}
		}
		if (quest2 != null && quest2.questType == "KillAndRetrieve" && quest2.questStatus != "Failed" && quest2.questStatus != "NotAccepted")
		{
			foreach (InvItem invItem2 in agent.inventory.InvItemList)
			{
				if (invItem2.questItem)
				{
					flag13 = true;
				}
			}
		}
		if (flag13)
		{
			if (agent.relationships.GetRel(interactingAgent) == "Aligned" || agent.relationships.GetRel(interactingAgent) == "Loyal" || agent.relationships.GetRel(interactingAgent) == "Submissive")
			{
				this.AddButton("GiveMeQuestItem");
			}
			else
			{
				this.AddButton("BribeQuestItem");
				this.AddButton("BribeQuestMoney", agent.determineMoneyCost("BribeQuest"));
				this.AddButton("Threaten", " (" + agent.relationships.FindThreat(interactingAgent, false) + "%)");
			}
		}
		if (agent.oma.mindControlled)
		{
			agent.SayDialogue("MindControlInteract");
			bool flag14 = false;
			if (agent.inventory.HasItem("MayorBadge"))
			{
				flag14 = true;
			}
			if (agent.gc.multiplayerMode && !agent.gc.serverPlayer && agent.oma.hasMayorBadge)
			{
				flag14 = true;
			}
			if (!interactingAgent.inventory.HasItem("MayorBadge") && flag14)
			{
				this.AddButton("GiveMeMayorBadge");
			}
			if (agent.inventory.equippedArmorHead != null && agent.inventory.equippedArmorHead.invItemName == "MayorHat")
			{
				this.AddButton("MayorGiveHat");
			}
			this.AddButton("GiveItem");
			return;
		}
		if (agent.sleeping)
		{
			agent.sleeping = false;
		}
		if ((agent.isPlayer > 0 || agent.playerColor != 0) && agent.ghost && !interactingAgent.ghost)
		{
			this.AddButton("ReviveTakeHealth");
			this.AddButton("Revive", agent.determineMoneyCost("Revive"));
		}
		else if (agent.isPlayer <= 0 || !agent.KnockedOut() || interactingAgent.ghost)
		{
			if (agent.isPlayer <= 0)
			{
				if (agent.oma.rescuingForQuest && agent.agentName != "Slave")
				{
					if (agent.agentName == "Gorilla")
					{
						agent.SayDialogue("InteractB");
					}
					else
					{
						agent.SayDialogue("Interact");
					}
					agent.gc.audioHandler.Play(agent, "AgentTalk");
					agent.movement.RotateToObject(interactingAgent.go);
				}
				else
				{
					string agentName4 = agent.agentName;
					switch (agentName4)
					{
					case "Alien":
						if (interactingAgent.agentName == "Alien")
						{
							agent.SayDialogue("InteractB");
						}
						else
						{
							agent.SayDialogue("Interact");
						}
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Athlete":
					{
						bool flag15 = false;
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.hasSpecialInvDatabase)
						{
							this.AddButton("Buy");
							if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
							{
								this.AddButton("UseVoucher");
							}
						}
						if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
						{
							this.AddButton("BorrowMoney");
						}
						if (agent.startingChunkRealDescription == "Arena")
						{
							for (int k = 0; k < agent.gc.objectRealList.Count; k++)
							{
								ObjectReal objectReal = agent.gc.objectRealList[k];
								if (objectReal.startingChunk == agent.startingChunk && objectReal.objectName == "EventTriggerFloor")
								{
									EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
									if (!eventTriggerFloor.functional && eventTriggerFloor.triggerState != "NeedToPayOut" && eventTriggerFloor.triggerState != "NoPayout" && eventTriggerFloor.triggerState != "Cheated")
									{
										agent.SayDialogue("NoMoreFights");
										flag15 = true;
									}
									else if (eventTriggerFloor.triggerState == "Initial")
									{
										bool flag16 = false;
										for (int l = 0; l < agent.gc.agentList.Count; l++)
										{
											Agent agent3 = agent.gc.agentList[l];
											if ((agent3.isPlayer > 0 || agent3.employer != null) && agent3 != interactingAgent)
											{
												flag16 = true;
											}
										}
										if (flag16)
										{
											agent.SayDialogue("AskToStartFightMultiple");
										}
										else
										{
											agent.SayDialogue("AskToStartFight");
										}
										flag15 = true;
										this.AddButton("SignUpToFight");
									}
									else if (eventTriggerFloor.triggerState == "FightSignedUp")
									{
										agent.SayDialogue("SignedUpToFight");
										flag15 = true;
									}
									else if (eventTriggerFloor.triggerState == "FightStarted")
									{
										agent.SayDialogue("FightCheer");
										flag15 = true;
									}
									else if (eventTriggerFloor.triggerState == "NeedToPayOut")
									{
										agent.SayDialogue("NoMoreFights");
										flag15 = true;
										this.AddButton("PayOutFight");
									}
									else if (eventTriggerFloor.triggerState == "NoPayout")
									{
										agent.SayDialogue("LostFightNoPayout");
										flag15 = true;
									}
									else if (eventTriggerFloor.triggerState == "Cheated")
									{
										agent.SayDialogue("CheatedNoPayout");
										flag15 = true;
									}
									else if (eventTriggerFloor.triggerState == "FightsOver")
									{
										agent.SayDialogue("NoMoreFights");
										flag15 = true;
									}
									break;
								}
							}
						}
						if (!flag15)
						{
							agent.SayDialogue("Interact");
						}
						goto IL_4AA3;
					}
					case "Bartender":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.hasSpecialInvDatabase)
						{
							this.AddButton("Buy");
							if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
							{
								this.AddButton("UseVoucher");
							}
							if (agent.startingChunk != 0 && agent.gc.tileInfo.IsIndoors(agent.tr.position) && agent.gc.tileInfo.GetTileData(agent.tr.position).chunkID == agent.startingChunk)
							{
								List<Agent> list = new List<Agent>();
								for (int m = 0; m < agent.gc.agentList.Count; m++)
								{
									Agent agent4 = agent.gc.agentList[m];
									if (agent4.startingChunk == agent.startingChunk && agent4 != agent && agent4.prisoner == 0 && !agent4.dead && !agent4.zombified && !agent4.oma.mindControlled && agent4.gc.tileInfo.GetTileData(agent4.tr.position).chunkID == agent4.startingChunk)
									{
										string rel2 = agent4.relationships.GetRel(interactingAgent);
										if (rel2 != "Hateful" && rel2 != "Aligned" && rel2 != "Loyal" && rel2 != "Submissive" && !agent4.statusEffects.hasTrait("BloodRestoresHealth") && !agent4.statusEffects.hasTrait("OilRestoresHealth"))
										{
											list.Add(agent4);
										}
									}
								}
								if (list.Count > 0)
								{
									this.AddButton("BuyRound", agent.determineMoneyCost(list.Count, "BuyRound"));
								}
							}
						}
						if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
						{
							this.AddButton("BorrowMoney");
						}
						goto IL_4AA3;
					case "Bouncer":
					{
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						string rel3 = agent.relationships.GetRel(interactingAgent);
						bool flag17 = false;
						for (int n = 0; n < agent.gc.agentList.Count; n++)
						{
							Agent agent5 = agent.gc.agentList[n];
							if (agent5.startingChunk == agent.startingChunk && agent5.ownerID == agent.ownerID && agent5 != agent && (agent5.oma.modProtectsProperty != 0 || agent5.agentName == "Bouncer"))
							{
								relStatus relCode = agent5.relationships.GetRelCode(interactingAgent);
								if (relCode != relStatus.Friendly && relCode != relStatus.Loyal && relCode != relStatus.Aligned && relCode != relStatus.Submissive)
								{
									flag17 = true;
								}
							}
						}
						if (this.HasMetalDetector(agent, interactingAgent))
						{
							if (agent.startingChunkRealDescription == "Arena")
							{
								for (int num2 = 0; num2 < agent.gc.objectRealList.Count; num2++)
								{
									ObjectReal objectReal2 = agent.gc.objectRealList[num2];
									if (objectReal2.startingChunk == agent.startingChunk && objectReal2.objectName == "EventTriggerFloor")
									{
										EventTriggerFloor eventTriggerFloor2 = (EventTriggerFloor)objectReal2;
										if (eventTriggerFloor2.triggerState == "Initial")
										{
											agent.SayDialogue("TalkToAthlete");
										}
										else if (eventTriggerFloor2.triggerState == "FightSignedUp")
										{
											agent.SayDialogue("CanKeepWeaponsSafe");
											if (interactingAgent.inventory.HasWeapons())
											{
												this.AddButton("LeaveWeaponsBehind");
											}
											for (int num3 = 0; num3 < agent.gc.agentList.Count; num3++)
											{
												Agent agent6 = agent.gc.agentList[num3];
												if (agent6.employer == interactingAgent && agent6.inventory.HasWeapons() && !agent6.inCombat && agent6.jobCode != jobType.GoHere && Vector2.Distance(agent.tr.position, agent6.tr.position) < 13.44f)
												{
													this.AddButton("FollowersLeaveWeaponsBehind");
													break;
												}
											}
										}
										else
										{
											agent.SayDialogue("Interact");
										}
									}
								}
							}
							else if (agent.startingChunkRealDescription == "Generic")
							{
								if (rel3 == "Aligned" || rel3 == "Loyal" || rel3 == "Submissive" || interactingAgent.agentName == "Cop2")
								{
									agent.SayDialogue("DontNeedMoney");
									this.BouncerTurnOffLaserEmitter(agent, interactingAgent, true);
								}
								else
								{
									agent.SayDialogue("CanKeepWeaponsSafe");
									if (interactingAgent.inventory.HasWeapons())
									{
										this.AddButton("LeaveWeaponsBehind");
									}
									for (int num4 = 0; num4 < agent.gc.agentList.Count; num4++)
									{
										Agent agent7 = agent.gc.agentList[num4];
										if (agent7.employer == interactingAgent && agent7.inventory.HasWeapons() && !agent7.inCombat && agent7.jobCode != jobType.GoHere && Vector2.Distance(agent.tr.position, agent7.tr.position) < 13.44f)
										{
											this.AddButton("FollowersLeaveWeaponsBehind");
											break;
										}
									}
									this.AddButton("BribeMayorElevator", agent.determineMoneyCost("BribeMayorElevator"));
								}
							}
							else
							{
								bool flag18 = false;
								for (int num5 = 0; num5 < agent.gc.agentList.Count; num5++)
								{
									Agent agent8 = agent.gc.agentList[num5];
									if (agent8.oma.guardTarget && agent8.ownerID == agent.ownerID && agent8.startingChunk == agent.startingChunk)
									{
										flag18 = true;
										break;
									}
								}
								if ((rel3 == "Friendly" || rel3 == "Aligned" || rel3 == "Loyal" || rel3 == "Submissive" || interactingAgent.agentName == "Cop2") && flag18)
								{
									agent.SayDialogue("DontNeedMoney");
									this.BouncerTurnOffLaserEmitter(agent, interactingAgent, false);
								}
								else
								{
									agent.SayDialogue("CanKeepWeaponsSafe");
									if (interactingAgent.inventory.HasWeapons())
									{
										this.AddButton("LeaveWeaponsBehind");
									}
									for (int num6 = 0; num6 < agent.gc.agentList.Count; num6++)
									{
										Agent agent9 = agent.gc.agentList[num6];
										if (agent9.employer == interactingAgent && agent9.inventory.HasWeapons() && !agent9.inCombat && agent9.jobCode != jobType.GoHere && Vector2.Distance(agent.tr.position, agent9.tr.position) < 13.44f)
										{
											this.AddButton("FollowersLeaveWeaponsBehind");
											break;
										}
									}
								}
							}
						}
						else if (agent.startingChunkRealDescription == "DeportationCenter")
						{
							agent.SayDialogue("InteractB");
						}
						else if (agent.startingChunk == 0)
						{
							agent.SayDialogue("Interact");
						}
						else if ((rel3 == "Friendly" || rel3 == "Aligned" || rel3 == "Loyal" || rel3 == "Submissive") && (!flag17 || rel3 == "Submissive"))
						{
							agent.SayDialogue("DontNeedMoney");
						}
						else if (interactingAgent.statusEffects.hasTrait("Unlikeable") || interactingAgent.statusEffects.hasTrait("Naked") || interactingAgent.statusEffects.hasTrait("Suspicious"))
						{
							agent.SayDialogue("WontJoinA");
						}
						else
						{
							agent.SayDialogue("Interact");
							if (interactingAgent.inventory.HasItem("Beer"))
							{
								this.AddButton("BribeBeer");
							}
							else if (interactingAgent.inventory.HasItem("Whiskey"))
							{
								this.AddButton("BribeWhiskey");
							}
							if (agent.startingChunkRealDescription == "Bar" || agent.startingChunkRealDescription == "DanceClub" || agent.startingChunkRealDescription == "Arena" || agent.startingChunkRealDescription == "MusicHall")
							{
								this.AddButton("PayEntranceFee", agent.determineMoneyCost("Bribe"));
							}
							else
							{
								this.AddButton("Bribe", agent.determineMoneyCost("Bribe"));
							}
						}
						goto IL_4AA3;
					}
					case "ButlerBot":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Clerk":
					{
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						string rel4 = agent.relationships.GetRel(interactingAgent);
						if (agent.startingChunkRealDescription == "DeportationCenter")
						{
							if (interactingAgent.upperCrusty)
							{
								agent.SayDialogue("NoDeportationUpperCrusty");
							}
							else if (rel4 == "Friendly" || rel4 == "Aligned" || rel4 == "Loyal" || rel4 == "Submissive")
							{
								agent.SayDialogue("DontNeedMoney");
							}
							else
							{
								agent.SayDialogue("Interact");
								this.AddButton("BribeDeportation", agent.determineMoneyCost("BribeDeportation"));
								this.AddButton("BribeDeportationItem");
							}
							if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
							{
								this.AddButton("BorrowMoney");
							}
						}
						else if (agent.startingChunkRealDescription == "Bank")
						{
							agent.SayDialogue("GenericTalk");
							this.AddButton("BorrowMoney");
							if (interactingAgent.statusEffects.hasStatusEffect("InDebt") || interactingAgent.statusEffects.hasStatusEffect("InDebt2") || interactingAgent.statusEffects.hasStatusEffect("InDebt3"))
							{
								this.AddButton("PayBackDebt", interactingAgent.CalculateDebt());
							}
							if (interactingAgent.bigQuest == "Hobo" && !agent.gc.loadLevel.LevelContainsMayor())
							{
								this.AddButton("PutMoneyTowardHome", agent.determineMoneyCost("PutMoneyTowardHome"));
							}
						}
						else if (agent.startingChunkRealDescription == "Hospital")
						{
							agent.SayDialogue("HospitalTalk");
							if (agent.gc.challenges.Contains("LowHealth"))
							{
								this.AddButton("GiveBlood", " - 10HP/$20");
							}
							else
							{
								this.AddButton("GiveBlood", " - 20HP/$20");
							}
							if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
							{
								this.AddButton("BorrowMoney");
							}
						}
						else if (agent.startingChunkRealDescription == "MovieTheater")
						{
							agent.SayDialogue("MovieTheaterTalk");
							if (agent.hasSpecialInvDatabase)
							{
								this.AddButton("Buy");
								if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
								{
									this.AddButton("UseVoucher");
								}
							}
							if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
							{
								this.AddButton("BorrowMoney");
							}
						}
						else if (agent.startingChunkRealDescription == "Hotel")
						{
							agent.SayDialogue("GenericTalk");
							if (flag4)
							{
								this.AddButton("BuyKeyHotel", agent.determineMoneyCost("BuyKey"));
							}
							if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
							{
								this.AddButton("BorrowMoney");
							}
						}
						else if (agent.startingChunkRealDescription == "OfficeBuilding" || agent.startingChunkRealDescription == "FireStation")
						{
							agent.SayDialogue("OfficeBuildingTalk");
							if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
							{
								this.AddButton("BorrowMoney");
							}
						}
						else if (agent.startingChunkRealDescription == "MayorOffice")
						{
							EventTriggerFloor eventTrigger = this.GetEventTrigger("MayorElectionResultsPosition");
							bool flag19 = false;
							if (eventTrigger != null)
							{
								if (eventTrigger.triggerState == "RunningElection" || eventTrigger.triggerState == "ReadyToAnnounceElectionWinner" || eventTrigger.triggerState == "AnnouncingElectionWinner" || eventTrigger.triggerState == "ElectionWinnerAnnouncedPlayer" || eventTrigger.triggerState == "ElectionWinnerAnnouncedMayor")
								{
									flag19 = true;
									if (agent.assignedEventTrigger2 == null)
									{
										agent.assignedEventTrigger = this.GetEventTrigger("ClerkElectionResultsPosition");
										agent.assignedEventTrigger2 = this.GetEventTrigger("MayorElectionResultsPosition");
									}
									if (agent.assignedEventTrigger2 != null)
									{
										if (agent.assignedEventTrigger2.triggerState == "ReadyToAnnounceElectionWinner")
										{
											agent.SayDialogue("ReadyForElectionWinner");
											this.AddButton("GetElectionResults");
										}
										else if (agent.assignedEventTrigger2.triggerState == "RunningElection")
										{
											if (agent.assignedEventTrigger.triggerCount == 1)
											{
												agent.SayDialogue("MayorNotReadyForResults");
											}
											else
											{
												agent.SayDialogue("GetResultsAtPark");
											}
										}
									}
								}
							}
							else
							{
								Debug.LogError("Election Trigger Not Found");
							}
							if (!flag19)
							{
								agent.SayDialogue("GenericTalk");
								EventTriggerFloor eventTrigger2 = this.GetEventTrigger("MayorElectionResultsPosition");
								bool flag20 = false;
								if (agent.inventory.HasItem("MayorBadge"))
								{
									flag20 = true;
								}
								if (agent.gc.multiplayerMode && !agent.gc.serverPlayer && agent.oma.hasMayorBadge)
								{
									flag20 = true;
								}
								if (!interactingAgent.inventory.HasItem("MayorBadge") && flag20)
								{
									if (agent.relationships.GetRel(interactingAgent) == "Aligned" || agent.relationships.GetRel(interactingAgent) == "Loyal" || agent.relationships.GetRel(interactingAgent) == "Submissive")
									{
										this.AddButton("GiveMeMayorBadge");
									}
									else
									{
										this.AddButton("BribeMayorBadge");
										this.AddButton("BribeMayorBadgeMoney", agent.determineMoneyCost("BribeMayorBadge"));
										this.AddButton("ThreatenMayorBadge", " (" + agent.relationships.FindThreat(interactingAgent, false) + "%)");
									}
								}
								if (eventTrigger2 != null)
								{
									if (eventTrigger2.triggerState != "ElectionDonePlayer" && eventTrigger2.triggerState != "ElectionDoneMayor")
									{
										this.AddButton("RunForOffice");
									}
								}
								else
								{
									Debug.LogError("Election Trigger Not Found 2");
								}
							}
						}
						else
						{
							agent.SayDialogue("Interact");
						}
						goto IL_4AA3;
					}
					case "Cop":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (!interactingAgent.enforcer)
						{
							if (interactingAgent.aboveTheLaw || interactingAgent.upperCrusty)
							{
								agent.SayDialogue("DontNeedMoney");
							}
							else if (interactingAgent.statusEffects.hasStatusEffect("OweCops1") || interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
							{
								agent.SayDialogue("Interact");
								if (interactingAgent.statusEffects.hasStatusEffect("OweCops1"))
								{
									this.AddButton("PayCops", agent.determineMoneyCost("PayCops1"));
								}
								else if (interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
								{
									this.AddButton("PayCops", agent.determineMoneyCost("PayCops2"));
								}
							}
							else if (!interactingAgent.statusEffects.hasTrait("MustPayCops"))
							{
								agent.SayDialogue("Interact");
								this.AddButton("BribeCops", agent.determineMoneyCost("BribeCops"));
							}
							else
							{
								agent.SayDialogue("Interact");
							}
						}
						else
						{
							agent.SayDialogue("InteractB");
						}
						goto IL_4AA3;
					case "Cop2":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (!interactingAgent.enforcer)
						{
							if (interactingAgent.statusEffects.hasStatusEffect("OweCops1") || interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
							{
								agent.SayDialogue("Interact");
								if (interactingAgent.statusEffects.hasStatusEffect("OweCops1"))
								{
									this.AddButton("PayCops", agent.determineMoneyCost("PayCops1"));
								}
								else if (interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
								{
									this.AddButton("PayCops", agent.determineMoneyCost("PayCops2"));
								}
							}
							else
							{
								agent.SayDialogue("Interact");
							}
						}
						else
						{
							agent.SayDialogue("InteractB");
						}
						goto IL_4AA3;
					case "CopBot":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (interactingAgent.copBotAccosting == agent.agentID)
						{
							string text = agent.oma.convertIntToSecurityType(agent.oma.securityType);
							if (text == "Normal")
							{
								this.AddButton("MugDrugsAlcohol");
							}
							else if (text == "Weapons")
							{
								this.AddButton("MugWeapons");
							}
							else if (text == "ID")
							{
								this.AddButton("MugID");
							}
						}
						else if (agent.inhuman)
						{
							agent.SayDialogue(agent.gc.Choose<string>("Interact_3", "Interact_4", new string[] { "Interact_5" }));
						}
						else
						{
							agent.SayDialogue("Interact");
						}
						goto IL_4AA3;
					case "RobotPlayer":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						agent.SayDialogue("Interact");
						goto IL_4AA3;
					case "Courier":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						agent.SayDialogue("Interact");
						goto IL_4AA3;
					case "Doctor":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						this.AddButton("Heal", agent.determineMoneyCost("Heal"));
						this.AddButton("AdministerBloodBag", " - 20HP");
						if (interactingAgent.inventory.HasItem("BloodBag"))
						{
							this.AddButton("UseBloodBag");
						}
						goto IL_4AA3;
					case "DrugDealer":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.hasSpecialInvDatabase)
						{
							this.AddButton("Buy");
							if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
							{
								this.AddButton("UseVoucher");
							}
						}
						if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
						{
							this.AddButton("BorrowMoney");
						}
						goto IL_4AA3;
					case "Firefighter":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Gangbanger":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.employer == null && agent.relationships.GetRelCode(interactingAgent) != relStatus.Annoyed)
						{
							if (interactingAgent.agentName == "Gangbanger" || (interactingAgent.agentName == "GangbangerB" && interactingAgent.oma.superSpecialAbility))
							{
								this.AddButton("JoinMe");
							}
							else
							{
								if (interactingAgent.inventory.HasItem("HiringVoucher"))
								{
									this.AddButton("HireAsProtection", 6666);
								}
								this.AddButton("HireAsProtection", agent.determineMoneyCost("GangbangerHire"));
							}
						}
						goto IL_4AA3;
					case "GangbangerB":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.employer == null && agent.relationships.GetRelCode(interactingAgent) != relStatus.Annoyed)
						{
							if (interactingAgent.agentName == "GangbangerB" || (interactingAgent.agentName == "Gangbanger" && interactingAgent.oma.superSpecialAbility))
							{
								this.AddButton("JoinMe");
							}
							else
							{
								if (interactingAgent.inventory.HasItem("HiringVoucher"))
								{
									this.AddButton("HireAsProtection", 6666);
								}
								this.AddButton("HireAsProtection", agent.determineMoneyCost("GangbangerHire"));
							}
						}
						goto IL_4AA3;
					case "Ghost":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Gorilla":
						if (interactingAgent.agentName == "Gorilla" || interactingAgent.inventory.HasItem("Translator") || agent.inventory.HasItem("Translator"))
						{
							agent.SayDialogue("InteractB");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							if (agent.startingChunkRealDescription == "Mall" && agent.ownerID != 0)
							{
								if (agent.hasSpecialInvDatabase)
								{
									this.AddButton("Buy");
									if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
									{
										this.AddButton("UseVoucher");
									}
								}
								if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
								{
									this.AddButton("BorrowMoney");
								}
							}
							else if (agent.employer == null && agent.relationships.GetRelCode(interactingAgent) != relStatus.Annoyed)
							{
								if (interactingAgent.agentName != "Gorilla")
								{
									if (interactingAgent.inventory.HasItem("HiringVoucher"))
									{
										this.AddButton("HireAsProtection", 6666);
									}
									this.AddButton("HireAsProtection", 6789);
								}
								else
								{
									this.AddButton("JoinMe");
								}
							}
						}
						else
						{
							agent.SayDialogue("Interact");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							agent.movement.RotateToObject(interactingAgent.go);
						}
						goto IL_4AA3;
					case "Guard":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Guard2":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Hacker":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						agent.movement.RotateToObject(interactingAgent.go);
						if (agent.employer == null)
						{
							if (agent.relationships.GetRelCode(interactingAgent) != relStatus.Annoyed)
							{
								if (interactingAgent.inventory.HasItem("HiringVoucher"))
								{
									this.AddButton("AssistMe", 6666);
								}
								this.AddButton("AssistMe", agent.determineMoneyCost("HackerAssist"));
							}
						}
						else if (!agent.oma.cantDoMoreTasks)
						{
							this.AddButton("HackSomething");
						}
						goto IL_4AA3;
					case "Hobo":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.employer == null)
						{
							if (agent.relationships.GetRelCode(interactingAgent) != relStatus.Annoyed)
							{
								if (interactingAgent.inventory.HasItem("HiringVoucher"))
								{
									this.AddButton("AssistMe", 6666);
								}
								this.AddButton("AssistMe", agent.determineMoneyCost("HoboAssist"));
							}
						}
						else
						{
							this.AddButton("CauseRuckus");
						}
						goto IL_4AA3;
					case "Mafia":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.gang == interactingAgent.gangMugging && agent.gang != 0)
						{
							this.AddButton("MugMoney", agent.determineMoneyCost("Mug"));
							this.AddButton("MugItem");
							for (int num7 = 0; num7 < agent.gc.agentList.Count; num7++)
							{
								Agent agent10 = agent.gc.agentList[num7];
								if (agent10.slaveOwners.Contains(interactingAgent))
								{
									this.AddButton("MugSlave");
									break;
								}
							}
						}
						else
						{
							agent.SayDialogue("Interact");
						}
						if (!agent.gc.sessionData.electionBribedMob[interactingAgent.isPlayer])
						{
							this.AddButton("ElectionBribe", agent.determineMoneyCost("ElectionBribe"));
						}
						goto IL_4AA3;
					case "Mayor":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.inventory.equippedArmorHead != null)
						{
							if (agent.inventory.equippedArmorHead.invItemName == "MayorHat")
							{
								EventTriggerFloor eventTrigger3 = this.GetEventTrigger("MayorElectionResultsPosition");
								bool flag21 = false;
								if (eventTrigger3 != null)
								{
									if (eventTrigger3.triggerState == "ElectionDonePlayer" && (eventTrigger3.triggerAgent == interactingAgent || (agent.gc.multiplayerMode && eventTrigger3.triggerInt == interactingAgent.playerColor)))
									{
										flag21 = true;
										agent.SayDialogue("InteractB");
										this.AddButton("MayorGiveHat");
									}
								}
								else
								{
									Debug.LogError("Election Trigger Not Found 3");
								}
								if (!flag21)
								{
									agent.SayDialogue("Interact");
									bool flag22 = false;
									if (interactingAgent.inventory.equippedArmor != null && interactingAgent.inventory.equippedArmor.invItemName == "MayorBadge")
									{
										flag22 = true;
									}
									string rel5 = agent.relationships.GetRel(interactingAgent);
									if (!flag22 && rel5 != "Friendly" && rel5 != "Loyal" && rel5 != "Aligned" && rel5 != "Submissive")
									{
										agent.SayDialogue("NeedBadge");
									}
									else
									{
										if (interactingAgent.bigQuest == "Wrestler" && interactingAgent.gc.quests.CheckIfBigQuestCompleteRun(interactingAgent, true))
										{
											this.AddButton("ChallengeToFight");
										}
										if ((rel5 == "Friendly" || rel5 == "Aligned" || rel5 == "Loyal" || rel5 == "Submissive") && !agent.oma.didAsk)
										{
											this.AddButton("AskMayorHat", " (" + agent.relationships.FindAskMayorHatPercentage(interactingAgent, false) + "%)");
										}
										else
										{
											this.AddButton("ThreatenMayor", " (" + agent.relationships.FindThreat(interactingAgent, false) + "%)");
										}
									}
								}
							}
							else
							{
								agent.SayDialogue("InteractC");
							}
						}
						else
						{
							agent.SayDialogue("InteractC");
						}
						goto IL_4AA3;
					case "Musician":
						if (agent.oma.bodyGuarded && interactingAgent.statusEffects.hasTrait("Bodyguard"))
						{
							if (!agent.dead)
							{
								flag12 = true;
							}
						}
						else
						{
							agent.SayDialogue("Interact");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							for (int num8 = 0; num8 < agent.gc.objectRealList.Count; num8++)
							{
								ObjectReal objectReal3 = agent.gc.objectRealList[num8];
								if (objectReal3.objectName == "Turntables" && objectReal3.startingChunk == agent.startingChunk && !objectReal3.destroyed && objectReal3.functional && Vector2.Distance(objectReal3.tr.position, agent.tr.position) < 1.28f)
								{
									Turntables turntables = (Turntables)objectReal3;
									if (turntables.SpeakersFunctional() && !turntables.badMusicPlaying)
									{
										if (interactingAgent.inventory.HasItem("MayorEvidence"))
										{
											this.AddButton("PlayMayorEvidence", agent.determineMoneyCost("PlayMayorEvidence"));
										}
										this.AddButton("PlayBadMusic", agent.determineMoneyCost("PlayBadMusic"));
									}
								}
							}
						}
						goto IL_4AA3;
					case "OfficeDrone":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						agent.SayDialogue("Interact");
						if (!agent.oma.offeredOfficeDrone && agent.slaveOwners.Count == 0)
						{
							agent.SayDialogue("Interact");
							this.AddButton("OfferOfficeDrone");
						}
						else
						{
							agent.SayDialogue("InteractB");
						}
						goto IL_4AA3;
					case "ResistanceLeader":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Scientist":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						this.AddButton("Identify", agent.determineMoneyCost("IdentifySyringe"));
						goto IL_4AA3;
					case "Shopkeeper":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.hasSpecialInvDatabase)
						{
							this.AddButton("Buy");
							if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
							{
								this.AddButton("UseVoucher");
							}
						}
						if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
						{
							this.AddButton("BorrowMoney");
						}
						goto IL_4AA3;
					case "Slave":
						if (agent.slaveOwners.Contains(interactingAgent))
						{
							agent.SayDialogue("Interact");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							if (!this.buttons.Contains("YoureFree"))
							{
								this.AddButton("YoureFree");
							}
						}
						else if (agent.slaveOwners.Count > 0)
						{
							agent.SayDialogue("Interact");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							if (!agent.slaveOwners.Contains(interactingAgent))
							{
								bool flag23 = false;
								foreach (InvItem invItem3 in interactingAgent.inventory.InvItemList)
								{
									if (invItem3.invItemName == "SlaveHelmetRemover")
									{
										flag23 = true;
										this.AddButton("RemoveHelmetSlaveHelmetRemover");
										break;
									}
								}
								if (!flag23)
								{
									foreach (InvItem invItem4 in interactingAgent.inventory.InvItemList)
									{
										if (invItem4.invItemName == "Wrench")
										{
											this.AddButton("RemoveHelmetWrench", " (" + interactingAgent.inventory.FindItem("Wrench").invItemCount + ") -30");
											flag23 = true;
											break;
										}
									}
									foreach (InvItem invItem5 in interactingAgent.inventory.InvItemList)
									{
										if (invItem5.invItemName == "Saw")
										{
											this.AddButton("RemoveHelmetSaw", " (" + interactingAgent.inventory.FindItem("Saw").invItemCount + ") -30");
											flag23 = true;
											break;
										}
									}
								}
							}
						}
						else
						{
							agent.SayDialogue("InteractB");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
						}
						goto IL_4AA3;
					case "Slavemaster":
						if (interactingAgent.slaveOwners.Contains(agent))
						{
							agent.SayDialogue("InteractB");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							this.AddButton("SlaveBuyFreedom", agent.determineMoneyCost("SlavePurchase"));
						}
						else
						{
							agent.SayDialogue("Interact");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							if (agent.relationships.GetRel(interactingAgent) == "Aligned" || agent.relationships.GetRel(interactingAgent) == "Submissive")
							{
								this.AddButton("GiveMeSlave");
							}
							else
							{
								bool flag24 = false;
								for (int num9 = 0; num9 < agent.gc.agentList.Count; num9++)
								{
									Agent agent11 = agent.gc.agentList[num9];
									if (agent11.agentName == "Slave" && agent11.slaveOwners.Contains(agent) && (agent11.rescueForQuest != null || (!agent11.gc.serverPlayer && agent11.oma.rescuingForQuest)))
									{
										flag24 = true;
										break;
									}
								}
								if (flag24)
								{
									this.AddButton("PurchaseSlave", agent.determineMoneyCost("QuestSlavePurchase"));
								}
								else
								{
									this.AddButton("PurchaseSlave", agent.determineMoneyCost("SlavePurchase"));
								}
							}
						}
						goto IL_4AA3;
					case "Soldier":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.startingChunkRealDescription == "Mall" && agent.ownerID != 0)
						{
							if (agent.hasSpecialInvDatabase)
							{
								this.AddButton("Buy");
								if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
								{
									this.AddButton("UseVoucher");
								}
							}
							if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
							{
								this.AddButton("BorrowMoney");
							}
						}
						else if (agent.employer == null && !agent.warZoneAgent && agent.relationships.GetRelCode(interactingAgent) != relStatus.Annoyed)
						{
							if (interactingAgent.inventory.HasItem("HiringVoucher"))
							{
								this.AddButton("HireAsProtection", 6666);
							}
							this.AddButton("HireAsProtection", agent.determineMoneyCost("SoldierHire"));
						}
						goto IL_4AA3;
					case "Thief":
						if (interactingAgent.statusEffects.hasTrait("HonorAmongThieves") || interactingAgent.statusEffects.hasTrait("HonorAmongThieves2"))
						{
							agent.SayDialogue("InteractB");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							if (agent.hasSpecialInvDatabase)
							{
								this.AddButton("Buy");
								if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
								{
									this.AddButton("UseVoucher");
								}
							}
						}
						else
						{
							agent.SayDialogue("Interact");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							agent.movement.RotateToObject(interactingAgent.go);
							if (agent.employer == null)
							{
							}
						}
						if (agent.employer == null)
						{
							if (agent.relationships.GetRelCode(interactingAgent) != relStatus.Annoyed)
							{
								if (interactingAgent.inventory.HasItem("HiringVoucher"))
								{
									this.AddButton("AssistMe", 6666);
								}
								this.AddButton("AssistMe", agent.determineMoneyCost("ThiefAssist"));
							}
						}
						else if (!agent.oma.cantDoMoreTasks)
						{
							this.AddButton("LockpickDoor");
						}
						goto IL_4AA3;
					case "UpperCruster":
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						if (agent.startingChunkRealDescription == "Mall" && agent.ownerID != 0)
						{
							if (agent.hasSpecialInvDatabase)
							{
								this.AddButton("Buy");
								if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
								{
									this.AddButton("UseVoucher");
								}
							}
							if (interactingAgent.statusEffects.hasTrait("CanBorrowMoney"))
							{
								this.AddButton("BorrowMoney");
							}
						}
						else
						{
							agent.SayDialogue("Interact");
						}
						goto IL_4AA3;
					case "Worker":
						agent.SayDialogue("Interact");
						agent.gc.audioHandler.Play(agent, "AgentTalk");
						goto IL_4AA3;
					case "Zombie":
						if (interactingAgent.agentName == "Zombie" || interactingAgent.inventory.HasItem("Translator") || agent.inventory.HasItem("Translator"))
						{
							agent.SayDialogue("InteractB");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							if (agent.hasSpecialInvDatabase)
							{
								this.AddButton("Buy");
								if (interactingAgent.inventory.HasItem("FreeItemVoucher"))
								{
									this.AddButton("UseVoucher");
								}
							}
						}
						else
						{
							agent.SayDialogue("Interact");
							agent.gc.audioHandler.Play(agent, "AgentTalk");
							agent.movement.RotateToObject(interactingAgent.go);
						}
						goto IL_4AA3;
					}
					agent.SayDialogue("Interact");
					agent.gc.audioHandler.Play(agent, "AgentTalk");
					agent.movement.RotateToObject(interactingAgent.go);
				}
			}
		}
		IL_4AA3:
		if (quest != null && quest.questStatus != "Failed" && quest.questStatus != "NotAccepted" && quest.questStatus != "Done" && !agent.zombified)
		{
			if ((agent.relationships.GetRel(interactingAgent) == "Friendly" || agent.relationships.GetRel(interactingAgent) == "Aligned" || agent.relationships.GetRel(interactingAgent) == "Loyal" || agent.relationships.GetRel(interactingAgent) == "Submissive") && !agent.oma.didAsk)
			{
				this.AddButton("AskLeaveTown", " (" + agent.relationships.FindAskPercentage(interactingAgent, false) + "%)");
			}
			else
			{
				this.AddButton("ThreatenLeaveTown", " (" + agent.relationships.FindThreat(interactingAgent, false) + "%)");
			}
		}
		if (flag8 && !this.buttons.Contains("Attack"))
		{
			int num10 = agent.FindNumFollowingCanAttack(interactingAgent);
			if (num10 > 1)
			{
				this.AddButton("AllAttack");
			}
			this.AddButton("Attack");
		}
		if (flag7)
		{
			if (agent.FindNumFollowingCanFollow(interactingAgent) > 1 && !this.buttons.Contains("AllFollow"))
			{
				this.AddButton("AllFollow");
			}
			if (agent.job == "GoHere" && !this.buttons.Contains("FollowMe"))
			{
				this.AddButton("FollowMe");
			}
			if (agent.FindNumFollowingCanStandGuard(interactingAgent) > 1 && !this.buttons.Contains("AllStandGuard"))
			{
				this.AddButton("AllStandGuard");
			}
			if (!this.buttons.Contains("StandGuard"))
			{
				this.AddButton("StandGuard");
			}
		}
		if (agent.isPlayer == 0 && !agent.butlerBot)
		{
			if (interactingAgent.statusEffects.hasTrait("ArtOfTheDeal"))
			{
				for (int num11 = 0; num11 < agent.inventory.InvItemList.Count; num11++)
				{
					InvItem invItem6 = agent.inventory.InvItemList[num11];
					if (invItem6.questItem || !(invItem6.invItemName != "Money") || invItem6.itemValue != 0)
					{
					}
				}
				if (!interactingAgent.ghost)
				{
					this.AddButton("BuyItem");
				}
			}
			if (interactingAgent.statusEffects.hasTrait("ServeDrinks") && !agent.copBot && !agent.electronic && !agent.ghost && agent.agentName != "Bartender" && !agent.oma.offeredDrink && !agent.statusEffects.hasTrait("BloodRestoresHealth") && !agent.statusEffects.hasTrait("OilRestoresHealth") && (interactingAgent.inventory.HasItem("Cocktail") || interactingAgent.inventory.HasItem("Beer") || interactingAgent.inventory.HasItem("Whiskey")))
			{
				this.AddButton("OfferDrink");
			}
		}
		if (flag11 && !this.buttons.Contains("AdministerTreatment"))
		{
			this.AddButton("AdministerTreatment");
		}
		if (flag6 && !this.buttons.Contains("GiveItem"))
		{
			this.AddButton("GiveItem");
		}
		if (flag10 && !this.buttons.Contains("YouCanGo"))
		{
			this.AddButton("YouCanGo");
		}
		if (flag9 && !this.buttons.Contains("YoureFree"))
		{
			this.AddButton("YoureFree");
		}
		if (flag12 && !this.buttons.Contains("TransfuseBlood"))
		{
			interactingAgent.objectMult.BodyguardedDialogue(agent);
			agent.gc.audioHandler.Play(agent, "AgentTalk");
			if (interactingAgent.statusEffects.hasTrait("MusicianTakesLessHealth") || (interactingAgent.oma.superSpecialAbility && interactingAgent.agentName == "Bouncer"))
			{
				this.AddButton("TransfuseBlood", " - 5HP");
			}
			else
			{
				this.AddButton("TransfuseBlood", " - 10HP");
			}
		}
		if (interactingAgent.bigQuest == "Wrestler" && !this.buttons.Contains("ChallengeToFight") && agent.isPlayer == 0 && ((agent.agentName == interactingAgent.oma.bigQuestTarget1 && interactingAgent.oma.bigQuestObjectCount == 0) || interactingAgent.oma.superSpecialAbility || interactingAgent.statusEffects.hasTrait("ChallengeAnyoneToFight")))
		{
			this.AddButton("ChallengeToFight");
		}
		if ((interactingAgent.statusEffects.hasTrait("Shakedowner") || interactingAgent.statusEffects.hasTrait("Shakedowner2")) && agent.CanShakeDown())
		{
			int num12 = agent.relationships.FindThreat(interactingAgent, false);
			if (agent.health <= agent.healthMax * 0.4f)
			{
				num12 = 100;
			}
			else if (agent.relationships.GetRel(interactingAgent) == "Aligned")
			{
				num12 = 100;
			}
			this.AddButton("Shakedown", " (" + num12 + "%)");
		}
		if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive" && agent.isPlayer == 0 && agent.startingChunkRealDescription != "Generic" && (interactingAgent.statusEffects.hasTrait("Mugger") || interactingAgent.statusEffects.hasTrait("Mugger2")) && agent.isPlayer == 0)
		{
			if (flag4 && agent.startingChunkRealDescription != "Hotel" && flag5)
			{
				this.AddButton("ThreatenKeyAndSafeCombination", " (" + agent.relationships.FindThreat(interactingAgent, false) + "%)");
			}
			else if (flag4 && agent.startingChunkRealDescription != "Hotel")
			{
				this.AddButton("ThreatenKey", " (" + agent.relationships.FindThreat(interactingAgent, false) + "%)");
			}
			else if (flag5)
			{
				this.AddButton("ThreatenSafeCombination", " (" + agent.relationships.FindThreat(interactingAgent, false) + "%)");
			}
		}
		if ((interactingAgent.statusEffects.hasTrait("Mugger") || interactingAgent.statusEffects.hasTrait("Mugger2")) && !agent.enforcer && agent.isPlayer == 0 && !agent.inhuman && !agent.ghost && agent.agentName != "Mafia")
		{
			bool flag25 = false;
			int num13 = 0;
			for (int num14 = 0; num14 < agent.inventory.InvItemList.Count; num14++)
			{
				InvItem invItem7 = agent.inventory.InvItemList[num14];
				if (invItem7.invItemName == "Money")
				{
					flag25 = true;
					num13 = invItem7.invItemCount;
				}
			}
			if (flag25)
			{
				int num15 = agent.relationships.FindThreat(interactingAgent, false);
				if (agent.relationships.GetRel(interactingAgent) == "Aligned" || agent.relationships.GetRel(interactingAgent) == "Submissive")
				{
					num15 = 100;
				}
				this.AddButton("ThreatenMoney", string.Concat(new object[] { " $", num13, " (", num15, "%)" }));
			}
		}
	}

	public void AddButton(string buttonName)
	{
		this.AddButton(buttonName, 0, string.Empty);
	}

	public void AddButton(string buttonName, int moneyCost)
	{
		this.AddButton(buttonName, moneyCost, string.Empty);
	}

	public void AddButton(string buttonName, string extraCost)
	{
		this.AddButton(buttonName, 0, extraCost);
	}

	public void AddButton(string buttonName, int moneyCost, string extraCost)
	{
		if (this.mostRecentAgent.CanUnderstandEachOther(this.mostRecentInteractingAgent, false, false) || (this.mostRecentInteractingAgent.interactionHelper.interactingFar && !this.mostRecentInteractingAgent.interactionHelper.interactingCounter) || !(buttonName != "Quest"))
		{
			this.buttons.Add(buttonName);
			this.buttonPrices.Add(moneyCost);
			this.buttonsExtra.Add(extraCost);
		}
	}

	public void PressedButton(Agent agent, Agent interactingAgent, string buttonText, int buttonPrice)
	{
		int num = 0;
		bool flag = false;
		this.interactor = null;
		this.allAttack = false;
		this.allGoHere = false;
		switch (buttonText)
		{
		case "Done":
			agent.StopInteraction();
			return;
		case "AboutMe":
			agent.gc.cinematics.AboutMeSoldier();
			return;
		case "ContinueGame":
			agent.gc.loadLevel.continueGame = true;
			agent.gc.loadLevel.NextLevel();
			return;
		case "EndCoop":
			agent.gc.loadLevel.switchLevelMessage = "NoCoop";
			agent.gc.sessionDataBig.coopMode = false;
			agent.gc.sessionDataBig.fourPlayerMode = false;
			agent.gc.sessionDataBig.threePlayer = false;
			agent.gc.sessionDataBig.ResetCharacterLooks();
			agent.gc.loadLevel.reallyMustDoSceneChange = true;
			agent.gc.loadLevel.RestartGame(0);
			return;
		case "StartCoop":
		{
			bool flag2 = false;
			if (agent.gc.consoleVersion && ReInput.controllers.joystickCount < 2)
			{
				flag2 = true;
				agent.SayDialogue("NeedMoreControllers");
				agent.StopInteraction();
			}
			if (!flag2)
			{
				agent.gc.saveGame.Invalidate(false);
				agent.gc.sessionDataBig.coopMode = true;
				agent.gc.sessionDataBig.fourPlayerMode = false;
				agent.gc.sessionDataBig.threePlayer = false;
				agent.gc.loadLevel.switchLevelMessage = "CoopMode";
				agent.gc.sessionDataBig.newCharacter = "Hobo";
				agent.gc.sessionDataBig.newCharacter2 = "Soldier";
				agent.gc.sessionDataBig.newCharacter3 = "Gangbanger";
				agent.gc.sessionDataBig.newCharacter4 = "Thief";
				agent.gc.sessionDataBig.ResetCharacterLooks();
				agent.gc.loadLevel.reallyMustDoSceneChange = true;
				agent.gc.loadLevel.RestartGame(0);
			}
			return;
		}
		case "Start3Player":
		{
			bool flag2 = false;
			if (agent.gc.consoleVersion && ReInput.controllers.joystickCount < 3)
			{
				flag2 = true;
				agent.SayDialogue("NeedMoreControllers");
				agent.StopInteraction();
			}
			if (!flag2)
			{
				agent.gc.saveGame.Invalidate(false);
				agent.gc.sessionDataBig.coopMode = false;
				agent.gc.sessionDataBig.fourPlayerMode = true;
				agent.gc.sessionDataBig.threePlayer = true;
				agent.gc.loadLevel.switchLevelMessage = "CoopMode";
				agent.gc.sessionDataBig.newCharacter = "Hobo";
				agent.gc.sessionDataBig.newCharacter2 = "Soldier";
				agent.gc.sessionDataBig.newCharacter3 = "Gangbanger";
				agent.gc.sessionDataBig.newCharacter4 = "Thief";
				agent.gc.sessionDataBig.ResetCharacterLooks();
				agent.gc.loadLevel.reallyMustDoSceneChange = true;
				agent.gc.loadLevel.RestartGame(0);
			}
			return;
		}
		case "Start4Player":
		{
			bool flag2 = false;
			if (agent.gc.consoleVersion && ReInput.controllers.joystickCount < 4)
			{
				flag2 = true;
				agent.SayDialogue("NeedMoreControllers");
				agent.StopInteraction();
			}
			if (!flag2)
			{
				agent.gc.saveGame.Invalidate(false);
				agent.gc.sessionDataBig.coopMode = false;
				agent.gc.sessionDataBig.fourPlayerMode = true;
				agent.gc.sessionDataBig.threePlayer = false;
				agent.gc.loadLevel.switchLevelMessage = "CoopMode";
				agent.gc.sessionDataBig.newCharacter = "Hobo";
				agent.gc.sessionDataBig.newCharacter2 = "Soldier";
				agent.gc.sessionDataBig.newCharacter3 = "Gangbanger";
				agent.gc.sessionDataBig.newCharacter4 = "Thief";
				agent.gc.sessionDataBig.ResetCharacterLooks();
				agent.gc.loadLevel.reallyMustDoSceneChange = true;
				agent.gc.loadLevel.RestartGame(0);
			}
			return;
		}
		case "StartOnline":
			agent.gc.loadLevel.QuitToMainMenu("OpenOnline");
			return;
		case "StartTutorial":
			agent.gc.challenges.Clear();
			agent.gc.originalChallenges.Clear();
			agent.gc.SetDailyRunText();
			agent.gc.sessionDataBig.coopMode = false;
			agent.gc.sessionDataBig.fourPlayerMode = false;
			agent.gc.sessionDataBig.threePlayer = false;
			agent.gc.sessionDataBig.newCharacter = "Hobo";
			agent.gc.loadLevel.RestartGame(101);
			return;
		case "EndTutorial":
			if (!agent.gc.sessionDataBig.finishedTutorial)
			{
				agent.gc.sessionDataBig.finishedTutorial = true;
				agent.gc.unlocks.SaveUnlockData(true);
			}
			agent.gc.loadLevel.RestartGame(0);
			return;
		case "UnlockItems":
			if (agent.gc.coopMode || agent.gc.fourPlayerMode)
			{
				interactingAgent.mainGUI.ShowScrollingMenuPersonal("Items", null);
			}
			else
			{
				agent.ShowScrollingMenu("Items");
			}
			agent.StopInteraction();
			return;
		case "RewardConfigs":
			if (agent.gc.serverPlayer && interactingAgent.isPlayer == 1)
			{
				agent.ShowScrollingMenu("RewardConfigs");
			}
			else
			{
				agent.SayDialogue("CantSetConfig");
			}
			agent.StopInteraction();
			return;
		case "TraitConfigs":
			if (agent.gc.serverPlayer && interactingAgent.isPlayer == 1)
			{
				agent.ShowScrollingMenu("TraitConfigs");
			}
			else
			{
				agent.SayDialogue("CantSetConfig");
			}
			agent.StopInteraction();
			return;
		case "MutatorConfigs":
			if (agent.gc.serverPlayer && interactingAgent.isPlayer == 1)
			{
				agent.ShowScrollingMenu("MutatorConfigs");
			}
			else
			{
				agent.SayDialogue("CantSetConfig");
			}
			agent.StopInteraction();
			return;
		case "SetSeed":
			agent.mainGUI.ShowSetSeed(agent);
			return;
		case "ClearSeed":
			agent.gc.sessionDataBig.userSetSeed = string.Empty;
			agent.gc.SetDailyRunText();
			if (agent.gc.multiplayerMode && agent.gc.serverPlayer)
			{
				agent.gc.playerAgent.objectMult.SendChatAnnouncement("RemovedSeed", string.Empty, string.Empty);
			}
			agent.StopInteraction();
			return;
		case "Loadouts":
			if (agent.gc.coopMode || agent.gc.fourPlayerMode)
			{
				interactingAgent.mainGUI.ShowScrollingMenuPersonal("Loadouts", null);
			}
			else
			{
				agent.ShowScrollingMenu("Loadouts");
			}
			agent.StopInteraction();
			return;
		case "Challenges":
			if (agent.gc.coopMode || agent.gc.fourPlayerMode)
			{
				interactingAgent.mainGUI.ShowScrollingMenuPersonal("Challenges", null);
			}
			else
			{
				agent.ShowScrollingMenu("Challenges");
			}
			agent.StopInteraction();
			return;
		case "UnlockTraits":
			if (agent.gc.coopMode || agent.gc.fourPlayerMode)
			{
				interactingAgent.mainGUI.ShowScrollingMenuPersonal("TraitUnlocks", null);
			}
			else
			{
				agent.ShowScrollingMenu("TraitUnlocks");
			}
			agent.StopInteraction();
			return;
		case "Achievements":
			if (agent.gc.coopMode || agent.gc.fourPlayerMode)
			{
				interactingAgent.mainGUI.ShowScrollingMenuPersonal("Achievements", null);
			}
			else
			{
				agent.ShowScrollingMenu("Achievements");
			}
			agent.StopInteraction();
			return;
		case "TalkAgent":
			agent.ShowBigImage(agent.extraVarString4, string.Empty, null);
			interactingAgent.worldSpaceGUI.HideObjectButtons();
			return;
		case "Quest":
			Debug.Log("Getting Quest Info");
			agent.HideObjectButtons();
			interactingAgent.mainGUI.questSheetScript.otherAgent = agent;
			interactingAgent.mainGUI.ShowQuestSheet(interactingAgent);
			return;
		case "Trade":
			Debug.Log("Trading");
			agent.StopInteraction();
			return;
		case "AlignWithMe":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.AlignWithMe(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "AlignWithMeAndFriends":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.AlignWithMeAndFriends(agent, interactingAgent, true, false);
				agent.StopInteraction();
			}
			return;
		case "FollowMe":
			this.FollowMe(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "AllFollow":
			this.AllFollow(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "BorrowMoney":
			if (!agent.gc.sessionDataBig.challenges.Contains("Endless") && (agent.gc.levelTheme == 4 || agent.gc.levelTheme == 5))
			{
				agent.SayDialogue("CantBorrowHighFloor");
				agent.gc.audioHandler.Play(interactingAgent, "CantDo");
				agent.StopInteraction();
			}
			else if (agent.gc.sessionData.debtAmount[interactingAgent.isPlayer - 1] >= 200)
			{
				agent.SayDialogue("CantBorrowAnyMore");
				agent.gc.audioHandler.Play(interactingAgent, "CantDo");
				agent.StopInteraction();
			}
			else
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = "Money";
				invItem.ItemSetup(true);
				invItem.invItemCount = 50;
				if (!interactingAgent.inventory.hasEmptySlotForItem(invItem))
				{
					interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				}
				else
				{
					interactingAgent.inventory.AddItem(invItem);
					agent.gc.sessionData.debtAmount[interactingAgent.isPlayer - 1] += 50;
					if (!interactingAgent.statusEffects.hasStatusEffect("InDebt") && !interactingAgent.statusEffects.hasStatusEffect("InDebt2") && !interactingAgent.statusEffects.hasStatusEffect("InDebt3"))
					{
						interactingAgent.statusEffects.AddStatusEffect("InDebt", true, true);
					}
					this.BorrowMoney(agent, interactingAgent);
					interactingAgent.statusEffects.myStatusEffectDisplay.RefreshStatusEffectText();
				}
				agent.StopInteraction();
			}
			return;
		case "PayBackDebt":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				interactingAgent.statusEffects.RemoveStatusEffect("InDebt");
				interactingAgent.statusEffects.RemoveStatusEffect("InDebt2");
				interactingAgent.statusEffects.RemoveStatusEffect("InDebt3");
				agent.gc.sessionData.debtAmount[interactingAgent.isPlayer - 1] = 0;
				this.PayBackDebt(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "InvestMoney":
			if (!agent.moneySuccess(buttonPrice, false))
			{
				agent.StopInteraction();
			}
			else
			{
				this.InvestMoney(agent, interactingAgent, 50);
				agent.StopInteraction();
			}
			return;
		case "InvestMoney2":
			if (!agent.moneySuccess(buttonPrice, false))
			{
				agent.StopInteraction();
			}
			else
			{
				this.InvestMoney(agent, interactingAgent, 100);
				agent.StopInteraction();
			}
			return;
		case "InvestMoney3":
			if (!agent.moneySuccess(buttonPrice, false))
			{
				agent.StopInteraction();
			}
			else
			{
				this.InvestMoney(agent, interactingAgent, 200);
				agent.StopInteraction();
			}
			return;
		case "WithdrawInvestment":
			this.WithdrawInvestment(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "Buy":
			agent.ShowNPCChest();
			return;
		case "UseVoucher":
			agent.ShowNPCChest();
			interactingAgent.usingVoucher = true;
			return;
		case "GiveMeQuestItem":
			if ((agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlotForItem(agent.inventory.FindQuestItem())) || (!agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlot()))
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.GiveMeQuestItem(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "GiveMeKeyAndSafeCombination":
			if (!interactingAgent.inventory.hasEmptySlots(2))
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.GiveMeKeyAndSafeCombination(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "GiveMeKey":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.GiveMeKey(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "GiveMeSafeCombination":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.GiveMeSafeCombination(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "GiveMeMayorBadge":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.GiveMeMayorBadge(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BuyKeyAndSafeCombination":
			if (!interactingAgent.inventory.hasEmptySlots(2))
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BuyKeyAndSafeCombination(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BuyKey":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BuyKey(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BuyKeyHotel":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BuyKey(agent, interactingAgent);
				agent.SayDialogue("BoughtHotelKey");
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BuySafeCombination":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BuySafeCombination(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "ThreatenKeyAndSafeCombination":
			if (!interactingAgent.inventory.hasEmptySlots(2))
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.ThreatenKeyAndSafeCombination(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "ThreatenKey":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.ThreatenKey(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "ThreatenSafeCombination":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.ThreatenSafeCombination(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BuyItem":
			agent.ShowNPCChest(agent.inventory, false);
			return;
		case "Bribe":
			this.Bribe(agent, interactingAgent, "Money", buttonPrice);
			return;
		case "PayEntranceFee":
			this.Bribe(agent, interactingAgent, "Money", buttonPrice);
			return;
		case "BribeBeer":
			this.Bribe(agent, interactingAgent, "Beer", 0);
			return;
		case "BribeWhiskey":
			this.Bribe(agent, interactingAgent, "Whiskey", 0);
			return;
		case "BribeDeportation":
			this.Bribe(agent, interactingAgent, "Money", buttonPrice);
			return;
		case "BribeDeportationItem":
			agent.ShowUseOn("BribeDeportationItem");
			return;
		case "BribeQuestMoney":
			if ((agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlotForItem(agent.inventory.FindQuestItem())) || (!agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlot()))
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BribeQuestMoney(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BribeMayorBadgeMoney":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BribeMayorBadgeMoney(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BribeMayorElevator":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BribeMayorElevator(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BribeQuestItem":
			agent.ShowUseOn("BribeQuestItem");
			agent.SayDialogue("BribeQuestItem");
			return;
		case "BribeMayorBadge":
			agent.ShowUseOn("BribeMayorBadge");
			return;
		case "MugMoney":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.MugMoney(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "ElectionBribe":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.ElectionBribe(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "EnterMech":
			interactingAgent.statusEffects.PressedSpecialAbility();
			agent.StopInteraction();
			return;
		case "GiveMechOil":
			this.GiveMechOil(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "MugItem":
			agent.ShowUseOn("MugItem");
			return;
		case "MugSlave":
			this.MugSlave(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "MugDrugsAlcohol":
			this.MugDrugsAlcohol(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "MugWeapons":
			this.MugWeapons(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "MugID":
			this.MugID(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "BribeCops":
			if (interactingAgent.aboveTheLaw || interactingAgent.upperCrusty)
			{
				agent.SayDialogue("DontNeedMoney");
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BribeCops(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "PayCops":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.PayCops(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "BecomeUpperCruster":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BecomeUpperCruster(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "Threaten":
			if ((agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlotForItem(agent.inventory.FindQuestItem())) || (!agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlot()))
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.Threaten(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "ThreatenMayor":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.ThreatenMayor(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "ThreatenMayorBadge":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.ThreatenMayorBadge(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "ThreatenLeaveTown":
			this.ThreatenLeaveTown(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "AskLeaveTown":
			this.AskLeaveTown(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "ThreatenMoney":
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = "Money";
			invItem2.ItemSetup(true);
			if (!interactingAgent.inventory.hasEmptySlotForItem(invItem2))
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
			}
			else
			{
				this.ThreatenMoney(agent, interactingAgent);
			}
			agent.StopInteraction();
			return;
		}
		case "Shakedown":
			this.Shakedown(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "LeaveWeaponsBehind":
			interactingAgent.inventory.DropWeapons();
			agent.RefreshButtons();
			return;
		case "FollowersLeaveWeaponsBehind":
		{
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.employer == interactingAgent && !agent2.inCombat && agent2.jobCode != jobType.GoHere && Vector2.Distance(agent.tr.position, agent2.tr.position) < 13.44f)
				{
					agent2.inventory.DropWeapons();
				}
			}
			agent.RefreshButtons();
			return;
		}
		case "Heal":
			if (interactingAgent.statusEffects.hasTrait("OilRestoresHealth"))
			{
				agent.SayDialogue("CantHealOil");
				agent.StopInteraction();
			}
			else if (interactingAgent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				agent.SayDialogue("CantHealVampire");
				agent.StopInteraction();
			}
			else if (interactingAgent.electronic)
			{
				agent.SayDialogue("CantHealElectronic");
				agent.StopInteraction();
			}
			else if (interactingAgent.health == interactingAgent.healthMax)
			{
				agent.SayDialogue("CantHeal");
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				agent.SayDialogue("Healed");
				interactingAgent.statusEffects.ChangeHealth(interactingAgent.healthMax);
				agent.gc.audioHandler.Play(agent, "Heal");
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "UseBloodBag":
			if (interactingAgent.inventory.HasItem("BloodBag"))
			{
				if (interactingAgent.statusEffects.hasTrait("OilRestoresHealth"))
				{
					agent.SayDialogue("CantHealOil");
					agent.StopInteraction();
				}
				else if (interactingAgent.electronic)
				{
					agent.SayDialogue("CantHealElectronic");
					agent.StopInteraction();
				}
				else if (interactingAgent.health == interactingAgent.healthMax)
				{
					agent.SayDialogue("CantHeal");
					agent.StopInteraction();
				}
				else if (!agent.moneySuccess(buttonPrice))
				{
					agent.StopInteraction();
				}
				else
				{
					InvItem invItem3 = interactingAgent.inventory.FindItem("BloodBag");
					if (invItem3 != null)
					{
						interactingAgent.inventory.SubtractFromItemCount(invItem3, 1);
					}
					agent.SayDialogue("HealedBlood");
					interactingAgent.statusEffects.ChangeHealth(20f);
					agent.gc.audioHandler.Play(agent, "Heal");
					agent.StopInteraction();
				}
			}
			else
			{
				agent.gc.audioHandler.Play(interactingAgent, "CantDo");
				agent.StopInteraction();
			}
			return;
		case "AdministerBloodBag":
			if (interactingAgent.statusEffects.hasTrait("OilRestoresHealth"))
			{
				agent.SayDialogue("CantHealOil");
				agent.StopInteraction();
			}
			else if (interactingAgent.electronic)
			{
				agent.SayDialogue("CantHealElectronic");
				agent.StopInteraction();
			}
			else
			{
				this.AdministerBloodBag(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "Donate":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				agent.SayDialogue(agent.gc.Choose<string>("Donated_1", "Donated_2", new string[] { "Donated_3" }));
				agent.StopInteraction();
			}
			return;
		case "AssistMe":
			num = agent.FindNumFollowing(interactingAgent);
			if (interactingAgent.statusEffects.hasTrait("MoreFollowers") && num < 3)
			{
				flag = true;
			}
			else if (interactingAgent.statusEffects.hasTrait("ZombieArmy") && num < 5)
			{
				flag = true;
			}
			else if (interactingAgent.statusEffects.hasTrait("Unlikeable") && !interactingAgent.statusEffects.hasTrait("Likeable") && !interactingAgent.statusEffects.hasTrait("Likeable2") && !interactingAgent.statusEffects.hasTrait("NiceSmelling"))
			{
				agent.SayDialogue("WontJoinA");
				agent.StopInteraction();
			}
			else if (interactingAgent.statusEffects.hasTrait("NoFollowers"))
			{
				agent.SayDialogue("WontJoinA");
				agent.StopInteraction();
			}
			else if (num < 1)
			{
				flag = true;
			}
			else
			{
				agent.SayDialogue("WontJoinB");
				agent.StopInteraction();
			}
			if (flag)
			{
				if (!agent.moneySuccess(buttonPrice))
				{
					agent.StopInteraction();
				}
				else
				{
					this.AssistMe(agent, interactingAgent);
					agent.SetChangeElectionPoints(interactingAgent);
					agent.StopInteraction();
				}
			}
			return;
		case "JoinMe":
			this.QualifyHireAsProtection(agent, interactingAgent, buttonPrice);
			return;
		case "HireAsProtection":
			this.QualifyHireAsProtection(agent, interactingAgent, buttonPrice);
			return;
		case "GiveMeSlave":
			this.GiveSlave(agent, interactingAgent, false, num, buttonPrice, flag);
			return;
		case "PurchaseSlave":
			this.GiveSlave(agent, interactingAgent, true, num, buttonPrice, flag);
			return;
		case "SlaveBuyFreedom":
			this.GiveSlave(agent, interactingAgent, true, num, buttonPrice, flag);
			return;
		case "YoureFree":
			this.YoureFree(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "YouCanGo":
			this.YouCanGo(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "CauseRuckus":
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "CauseRuckus");
			return;
		case "Attack":
			this.interactor = interactingAgent;
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "Attack");
			return;
		case "AllAttack":
			this.allAttack = true;
			this.interactor = interactingAgent;
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "AllAttack");
			return;
		case "GoHere":
			agent.SayDialogue("WhereToStand");
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "GoHere");
			return;
		case "AllGoHere":
			this.allGoHere = true;
			agent.SayDialogue("WhereToStand");
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "AllGoHere");
			return;
		case "StandGuard":
			agent.SayDialogue("WhereToStand");
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "StandGuard");
			return;
		case "AllStandGuard":
			this.allGoHere = true;
			agent.SayDialogue("WhereToStand");
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "AllGoHere");
			return;
		case "Identify":
			agent.ShowUseOn("Identify");
			return;
		case "GiveItem":
			agent.ShowUseOn("GiveItem");
			return;
		case "AdministerTreatment":
			this.AdministerTreatment(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "OfferDrink":
			agent.ShowUseOn("OfferDrink");
			return;
		case "OfferOfficeDrone":
			agent.ShowUseOn("OfferOfficeDrone");
			return;
		case "BuyRound":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.BuyRound(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "RemoveHelmet":
			agent.ShowUseOn("RemoveHelmet");
			return;
		case "RemoveHelmetSlaveHelmetRemover":
			if (agent.inventory.equippedArmorHead != null)
			{
				if (agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet" && interactingAgent.inventory.HasItem("SlaveHelmetRemover"))
				{
					agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.inventory.FindItem("SlaveHelmetRemover"), 2f, true, "Removing"));
				}
				else
				{
					agent.StopInteraction();
				}
			}
			else
			{
				agent.StopInteraction();
			}
			return;
		case "RemoveHelmetWrench":
			if (agent.inventory.equippedArmorHead != null)
			{
				if (agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet" && interactingAgent.inventory.HasItem("Wrench"))
				{
					agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.inventory.FindItem("Wrench"), 2f, true, "Removing"));
				}
				else
				{
					agent.StopInteraction();
				}
			}
			else
			{
				agent.StopInteraction();
			}
			return;
		case "RemoveHelmetSaw":
			if (agent.inventory.equippedArmorHead != null)
			{
				if (agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet" && interactingAgent.inventory.HasItem("Saw"))
				{
					agent.StartCoroutine(agent.Operating(interactingAgent, interactingAgent.inventory.FindItem("Saw"), 2f, true, "Removing"));
				}
				else
				{
					agent.StopInteraction();
				}
			}
			else
			{
				agent.StopInteraction();
			}
			return;
		case "ReviveTakeHealth":
			if (interactingAgent.shapeShifter && interactingAgent.possessing)
			{
				interactingAgent.SayDialogue("CantRevivePossessing");
				agent.StopInteraction();
			}
			else if (agent.gc.challenges.Contains("LowHealth") && interactingAgent.health < 10f)
			{
				interactingAgent.SayDialogue("CantReviveWeak");
				agent.StopInteraction();
			}
			else if (!agent.gc.challenges.Contains("LowHealth") && interactingAgent.health < 20f)
			{
				interactingAgent.SayDialogue("CantReviveWeak");
				agent.gc.audioHandler.Play(interactingAgent, "CantDo");
				agent.StopInteraction();
			}
			else if (this.HasSpaceToRevive(agent, interactingAgent))
			{
				int num3 = (int)(interactingAgent.health / 2f);
				if (agent.gc.multiplayerMode)
				{
					agent.objectMult.ReturnFromGhost(num3);
				}
				agent.statusEffects.ReturnFromGhost(num3);
				interactingAgent.deathMethod = "Revival";
				interactingAgent.statusEffects.ignoreInvincible = true;
				interactingAgent.statusEffects.ChangeHealth((float)(-(float)num3));
				interactingAgent.statusEffects.ignoreInvincible = false;
				interactingAgent.statusEffects.StartCoroutine(interactingAgent.statusEffects.ReturnFromGhost2());
				interactingAgent.objectMult.SendChatAnnouncement("RevivedAgent", agent.playerUniqueID, agent.playerColor + string.Empty);
				agent.StopInteraction();
			}
			else
			{
				agent.SayDialogue("CantReviveNoRoom");
				agent.gc.audioHandler.Play(interactingAgent, "CantDo");
				agent.StopInteraction();
			}
			return;
		case "Revive":
			if (!this.HasSpaceToRevive(agent, interactingAgent))
			{
				agent.SayDialogue("CantReviveNoRoom");
				agent.gc.audioHandler.Play(interactingAgent, "CantDo");
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				if (agent.gc.multiplayerMode)
				{
					agent.objectMult.ReturnFromGhost((int)agent.healthMax);
				}
				agent.statusEffects.ReturnFromGhost((int)agent.healthMax);
				interactingAgent.deathMethod = "Revival";
				interactingAgent.statusEffects.StartCoroutine(interactingAgent.statusEffects.ReturnFromGhost2());
				interactingAgent.objectMult.SendChatAnnouncement("RevivedAgent", agent.playerUniqueID, agent.playerColor + string.Empty);
				agent.StopInteraction();
			}
			return;
		case "ReviveBodyguard":
			if (interactingAgent.shapeShifter && interactingAgent.possessing)
			{
				interactingAgent.SayDialogue("CantRevivePossessing");
				agent.StopInteraction();
			}
			else if (interactingAgent.statusEffects.hasTrait("OilRestoresHealth"))
			{
				if (interactingAgent.mechFilled)
				{
					interactingAgent.SayDialogue("CantMechUseAugmentationBooth");
				}
				else
				{
					interactingAgent.SayDialogue("CantReviveNoBlood");
				}
				agent.StopInteraction();
			}
			else if (interactingAgent.electronic)
			{
				interactingAgent.SayDialogue("CantReviveNoBlood");
				agent.StopInteraction();
			}
			else
			{
				this.ReviveBodyguard(agent, interactingAgent);
				int num4 = 30;
				if (agent.gc.challenges.Contains("LowHealth"))
				{
					num4 = 15;
				}
				if (interactingAgent.statusEffects.hasTrait("MusicianTakesLessHealth") || (interactingAgent.oma.superSpecialAbility && interactingAgent.agentName == "Bouncer"))
				{
					num4 = 15;
					if (agent.gc.challenges.Contains("LowHealth"))
					{
						num4 = 7;
					}
				}
				if (interactingAgent.health <= (float)num4)
				{
					num4 = (int)interactingAgent.health - 1;
				}
				interactingAgent.deathMethod = "Revival";
				interactingAgent.statusEffects.ignoreInvincible = true;
				interactingAgent.statusEffects.ChangeHealth((float)(-(float)num4));
				interactingAgent.statusEffects.ignoreInvincible = false;
				agent.StopInteraction();
			}
			return;
		case "ReviveBodyguardShampoo":
		{
			InvItem invItem4 = interactingAgent.inventory.FindItem("ResurrectionShampoo");
			if (invItem4 != null)
			{
				if (interactingAgent.shapeShifter && interactingAgent.possessing)
				{
					interactingAgent.SayDialogue("CantRevivePossessing");
					agent.StopInteraction();
				}
				else
				{
					this.ReviveBodyguard(agent, interactingAgent);
					interactingAgent.inventory.SubtractFromItemCount(invItem4, 1);
					interactingAgent.deathMethod = "Revival";
					agent.StopInteraction();
				}
			}
			else
			{
				agent.gc.audioHandler.Play(agent, "CantDo");
				agent.StopInteraction();
			}
			return;
		}
		case "TransfuseBlood":
			if (interactingAgent.electronic)
			{
				interactingAgent.SayDialogue("CantReviveNoBlood");
			}
			else if (interactingAgent.statusEffects.hasTrait("OilRestoresHealth"))
			{
				if (interactingAgent.mechFilled)
				{
					interactingAgent.SayDialogue("CantMechUseAugmentationBooth");
				}
				else
				{
					interactingAgent.SayDialogue("CantReviveNoBlood");
				}
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
			}
			else if (interactingAgent.health <= 1f)
			{
				agent.gc.audioHandler.Play(agent, "CantDo");
			}
			else
			{
				int num5 = 10;
				int num6 = num5;
				if (interactingAgent.statusEffects.hasTrait("MusicianTakesLessHealth") || (interactingAgent.oma.superSpecialAbility && interactingAgent.agentName == "Bouncer"))
				{
					num5 = 5;
				}
				if (interactingAgent.health <= (float)num5)
				{
					num5 = (int)interactingAgent.health - 1;
				}
				interactingAgent.statusEffects.ignoreInvincible = true;
				interactingAgent.deathMethod = "TransfuseBlood";
				interactingAgent.statusEffects.ChangeHealth((float)(-(float)num5));
				this.TransfuseBlood(agent, interactingAgent, num6);
				interactingAgent.statusEffects.ignoreInvincible = false;
				agent.gc.audioHandler.Play(agent, "UseSyringe");
			}
			agent.StopInteraction();
			return;
		case "TestStuf":
		{
			agent.job = "UseToilet";
			agent.jobCode = jobType.UseToilet;
			agent.StartCoroutine(agent.ChangeJobBig(string.Empty));
			ObjectReal objectReal = null;
			float num7 = 9999f;
			for (int j = 0; j < agent.gc.objectRealList.Count; j++)
			{
				ObjectReal objectReal2 = agent.gc.objectRealList[j];
				if (objectReal2.objectName == "Toilet")
				{
					float num8 = Vector2.Distance(agent.tr.position, objectReal2.tr.position);
					if (num8 < num7)
					{
						num7 = num8;
						objectReal = objectReal2;
					}
				}
			}
			if (objectReal != null)
			{
				agent.assignedPos = objectReal.tr.position;
				agent.assignedObject = objectReal.playfieldObjectReal;
				agent.assignedAgent = null;
			}
			agent.assignedAgent = null;
			agent.StopInteraction();
			return;
		}
		case "SignUpToFight":
			this.SignUpToFight(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "PayOutFight":
			this.PayOutFight(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "PlayBadMusic":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.PlayBadMusic(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "PlayMayorEvidence":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.PlayMayorEvidence(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "DeactivateHelmet":
			if (agent.inventory.equippedArmorHead != null)
			{
				if (agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
				{
					this.RemoveSlaveHelmetHack(agent, interactingAgent);
				}
				else
				{
					agent.StopInteraction();
				}
			}
			else
			{
				agent.StopInteraction();
			}
			return;
		case "BlowUpHelmet":
			if (agent.inventory.equippedArmorHead != null)
			{
				if (agent.inventory.equippedArmorHead.invItemName == "SlaveHelmet")
				{
					this.BlowUpHelmet(agent, interactingAgent);
				}
				else
				{
					agent.StopInteraction();
				}
			}
			else
			{
				agent.StopInteraction();
			}
			return;
		case "TamperRobotAim":
			this.TamperRobotAim(agent, interactingAgent);
			return;
		case "RobotEnrage":
			this.RobotEnrage(agent, interactingAgent);
			return;
		case "FundResearch":
			if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.FundResearch(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "PutMoneyTowardHome":
			if (interactingAgent.oma.bigQuestObjectCount >= 100)
			{
				interactingAgent.SayDialogue("CantPutMoreMoneyTowardHome");
				agent.StopInteraction();
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
			}
			else
			{
				this.PutMoneyTowardHome(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "PromoteMeToSupercop":
			this.PromoteMeToSupercop(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "CureAddiction":
			this.CureAddiction(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "ChallengeToFight":
			this.ChallengeToFight(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "RunForOffice":
		{
			bool flag3 = true;
			bool flag4 = false;
			bool flag5 = true;
			bool flag6 = false;
			for (int k = 0; k < agent.gc.objectRealList.Count; k++)
			{
				ObjectReal objectReal3 = agent.gc.objectRealList[k];
				if (objectReal3.objectName == "Computer" && objectReal3.startingChunkRealDescription == "MayorOffice")
				{
					if (!objectReal3.destroyed)
					{
						flag3 = false;
					}
					break;
				}
			}
			for (int l = 0; l < agent.gc.agentList.Count; l++)
			{
				if (agent.gc.agentList[l].isMayor)
				{
					Agent agent3 = agent.gc.agentList[l];
					if (agent3.dead && !agent3.teleporting)
					{
						flag4 = true;
					}
					else if (agent3.inventory.equippedArmorHead != null)
					{
						if (agent3.inventory.equippedArmorHead.invItemName != "MayorHat")
						{
							flag5 = false;
						}
					}
					else
					{
						flag5 = false;
					}
					if (agent3.relationships.GetRelCode(interactingAgent) == relStatus.Hostile)
					{
						flag6 = true;
					}
					break;
				}
			}
			if (flag4)
			{
				agent.SayDialogue("MayorDeadNoElection");
			}
			else if (!flag5)
			{
				agent.SayDialogue("MayorLostHat");
			}
			else if (flag6)
			{
				agent.SayDialogue("MayorHatesPlayer");
			}
			else if (flag3)
			{
				agent.SayDialogue("MayorComputerBroken");
			}
			else
			{
				this.RunForOffice(agent, interactingAgent, agent.gc.sessionData.electionScore[interactingAgent.isPlayer]);
			}
			agent.StopInteraction();
			return;
		}
		case "LockpickDoor":
			this.interactor = interactingAgent;
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "LockpickDoor");
			return;
		case "HackSomething":
			this.interactor = interactingAgent;
			agent.commander = interactingAgent;
			interactingAgent.mainGUI.invInterface.ShowTarget(agent, "HackSomething");
			return;
		case "GiveBlood":
			if (interactingAgent.electronic)
			{
				agent.SayDialogue("CantHealElectronic");
				agent.StopInteraction();
			}
			else if (interactingAgent.statusEffects.hasTrait("OilRestoresHealth"))
			{
				if (interactingAgent.mechFilled)
				{
					interactingAgent.SayDialogue("CantMechUseAugmentationBooth");
				}
				else
				{
					interactingAgent.SayDialogue("CantReviveNoBlood");
				}
				agent.StopInteraction();
			}
			else
			{
				this.GiveBlood(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "GetElectionResults":
			this.GetElectionResults(agent, interactingAgent);
			agent.StopInteraction();
			return;
		case "MayorGiveHat":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.MayorGiveHat(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "AskMayorHat":
			if (!interactingAgent.inventory.hasEmptySlot())
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				agent.StopInteraction();
			}
			else
			{
				this.AskMayorHat(agent, interactingAgent);
				agent.StopInteraction();
			}
			return;
		case "StartGuardSequence":
			agent.SayDialogue("StartGuardSequence");
			agent.StopInteraction();
			this.GuardSequence(agent, interactingAgent);
			return;
		case "GetCourierPackage":
		{
			bool flag7 = false;
			for (int m = 0; m < agent.gc.playerAgentList.Count; m++)
			{
				Agent agent4 = agent.gc.playerAgentList[m];
				if (agent4 != interactingAgent && agent4.statusEffects.hasStatusEffect("DeliverPackage"))
				{
					flag7 = true;
				}
			}
			if (flag7)
			{
				agent.SayDialogue("PackageNotForYou");
			}
			else
			{
				this.GetCourierPackage(agent, interactingAgent, 0, false);
			}
			agent.StopInteraction();
			return;
		}
		case "PlayerList":
			agent.objectMult.ShowChatCommand("/who");
			agent.StopInteraction();
			return;
		case "HelpEmote":
			agent.objectMult.SendChatMessageEmote("HelpEmote");
			agent.StopInteraction();
			return;
		case "FollowMeEmote":
			agent.objectMult.SendChatMessageEmote("FollowMeEmote");
			agent.StopInteraction();
			return;
		case "WaitHereEmote":
			agent.objectMult.SendChatMessageEmote("WaitHereEmote");
			agent.StopInteraction();
			return;
		case "LetsGoEmote":
			agent.objectMult.SendChatMessageEmote("LetsGoEmote");
			agent.StopInteraction();
			return;
		case "TakeItEmote":
			agent.objectMult.SendChatMessageEmote("TakeItEmote");
			agent.StopInteraction();
			return;
		case "YesEmote":
			agent.objectMult.SendChatMessageEmote("YesEmote");
			agent.StopInteraction();
			return;
		case "NoEmote":
			agent.objectMult.SendChatMessageEmote("NoEmote");
			agent.StopInteraction();
			return;
		case "ThankYouEmote":
			agent.objectMult.SendChatMessageEmote("ThankYouEmote");
			agent.StopInteraction();
			return;
		case "KickEmote":
			agent.gc.StartCoroutine(this.DoKick(agent, interactingAgent));
			agent.StopInteraction();
			return;
		case "BanEmote":
			agent.gc.StartCoroutine(this.DoBan(agent, interactingAgent));
			agent.StopInteraction();
			return;
		}
		string personalObjectButtonsType = agent.personalObjectButtonsType;
		if (personalObjectButtonsType != null)
		{
			if (!(personalObjectButtonsType == "Kick"))
			{
				if (personalObjectButtonsType == "Ban")
				{
					agent.objectMult.KickPlayer(buttonText, true);
				}
			}
			else
			{
				agent.objectMult.KickPlayer(buttonText, false);
			}
		}
		agent.StopInteraction();
	}

	private IEnumerator DoKick(Agent agent, Agent interactingAgent)
	{
		yield return new WaitForSeconds(0.1f);
		interactingAgent.interactionHelper.interactionObject = interactingAgent.go;
		interactingAgent.worldSpaceGUI.objectNameDisplayText.text = agent.gc.nameDB.GetName("KickEmote", "Interface");
		interactingAgent.personalObjectButtonsType = "Kick";
		interactingAgent.Interact(interactingAgent);
		yield break;
	}

	private IEnumerator DoBan(Agent agent, Agent interactingAgent)
	{
		yield return new WaitForSeconds(0.1f);
		interactingAgent.interactionHelper.interactionObject = interactingAgent.go;
		interactingAgent.worldSpaceGUI.objectNameDisplayText.text = agent.gc.nameDB.GetName("BanEmote", "Interface");
		interactingAgent.personalObjectButtonsType = "Ban";
		interactingAgent.Interact(interactingAgent);
		yield break;
	}

	public void AlignWithMe(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.relationships.SetRel(interactingAgent, "Aligned");
			this.BecomeAlignedWithAllies(agent, interactingAgent, true);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "AlignWithMe");
		}
	}

	public void AlignWithMeAndFriends(Agent agent, Agent interactingAgent, bool sayDialog, bool includeNearbyEnforcers)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.relationships.SetRel(interactingAgent, "Aligned");
			this.BecomeAlignedWithAlliesAllInChunk(agent, interactingAgent, sayDialog, includeNearbyEnforcers);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "AlignWithMeAndFriends");
		}
	}

	public void FollowMe(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.job = "Follow";
			agent.jobCode = jobType.Follow;
			agent.jobBig = string.Empty;
			agent.jobBigCode = jobType.None;
			agent.SetFollowing(interactingAgent);
			agent.SayDialogue("FollowMeResponse");
			agent.gc.audioHandler.Play(agent, "AgentOK");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "FollowMe");
		}
	}

	public void AllFollow(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				string rel = agent2.relationships.GetRel(interactingAgent);
				if (agent2.employer == interactingAgent && agent2.job == "GoHere")
				{
					agent2.job = "Follow";
					agent2.jobCode = jobType.Follow;
					agent2.jobBig = string.Empty;
					agent2.jobBigCode = jobType.None;
					agent2.SetFollowing(interactingAgent);
					agent2.SayDialogue("FollowMeResponse");
				}
			}
			agent.gc.audioHandler.Play(agent, "AgentOK");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "AllFollow");
		}
	}

	public void GoHere(Agent agent, Agent interactingAgent, Vector3 goPos)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.job = "GoHere";
			agent.jobCode = jobType.GoHere;
			agent.jobBig = "GoHere";
			agent.jobBigCode = jobType.GoHere;
			agent.assignedPos = goPos;
		}
		else
		{
			interactingAgent.objectMult.CallCmdAgentGoHere(agent.objectNetID, goPos, "GoHere");
		}
	}

	public void CauseRuckus(Agent agent, Agent interactingAgent, Vector3 goPos)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.job = "Ruckus";
			agent.jobCode = jobType.Ruckus;
			agent.assignedPos = goPos;
		}
		else
		{
			interactingAgent.objectMult.CallCmdAgentGoHere(agent.objectNetID, goPos, "Ruckus");
		}
	}

	public void LockpickDoor(Agent agent, Agent interactingAgent, PlayfieldObject myDoor)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.job = "LockpickDoor";
			agent.jobCode = jobType.LockpickDoor;
			agent.StartCoroutine(agent.ChangeJobBig(string.Empty));
			agent.assignedPos = myDoor.GetComponent<ObjectReal>().FindDoorObjectAgentPos();
			agent.assignedObject = myDoor.playfieldObjectReal;
			agent.assignedAgent = null;
			agent.gc.audioHandler.Play(agent, "AgentOK");
		}
		else
		{
			interactingAgent.objectMult.CallCmdObjectActionExtraObjectID(agent.objectNetID, "LockpickDoor", myDoor.objectNetID);
		}
	}

	public void HackSomething(Agent agent, Agent interactingAgent, PlayfieldObject myObject)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.job = "HackSomething";
			agent.jobCode = jobType.HackSomething;
			agent.StartCoroutine(agent.ChangeJobBig(string.Empty));
			if (myObject.isObjectReal)
			{
				agent.assignedObject = myObject.playfieldObjectReal;
				agent.assignedAgent = null;
			}
			else
			{
				agent.assignedAgent = myObject.playfieldObjectAgent;
				agent.assignedObject = null;
				if (agent.assignedAgent.copBot || (agent.assignedAgent.electronic && !agent.assignedAgent.killerRobot))
				{
					Agent assignedAgent = agent.assignedAgent;
					assignedAgent.job = "Follow";
					assignedAgent.jobCode = jobType.Follow;
					assignedAgent.SetFollowing(agent);
					assignedAgent.relationships.StartCoroutine(assignedAgent.relationships.StopFollowing("Hack", agent));
					if (assignedAgent.brain.Goals[0].goalCode != goalType.Battle && assignedAgent.brain.Goals[0].goalCode != goalType.Flee)
					{
						agent.gc.spawnerMain.SpawnStateIndicator(assignedAgent, "Search");
					}
					assignedAgent.SayDialogue("GettingHacked");
				}
			}
			agent.gc.audioHandler.Play(agent, "AgentOK");
		}
		else
		{
			interactingAgent.objectMult.CallCmdObjectActionExtraObjectID(agent.objectNetID, "HackSomething", myObject.objectNetID);
		}
	}

	public void Attack(Agent agent, Agent interactingAgent, PlayfieldObject enemy, bool mustAttack)
	{
		if (agent.CanCommandAttack(agent, interactingAgent) || mustAttack)
		{
			if (interactingAgent.gc.serverPlayer)
			{
				Agent agent2;
				if (enemy.playfieldObjectType == "Agent")
				{
					agent2 = (Agent)enemy;
				}
				else
				{
					ObjectReal objectReal = (ObjectReal)enemy;
					agent2 = objectReal.objectAgent;
					objectReal.beingAttacked = true;
				}
				agent.job = "Attack";
				agent.jobCode = jobType.Attack;
				agent.StartCoroutine(agent.ChangeJobBig(string.Empty));
				agent.assignedPos = agent2.tr.position;
				agent.relationships.GetRelationship(agent2).lastSawPosition = agent2.tr.position;
				agent.assignedAgent = agent2;
				agent.assignedObject = null;
				agent.gc.audioHandler.Play(agent, "AgentOK");
				agent.opponent = null;
				agent.opponentID = -1;
				agent.previousOpponent = null;
				if (agent2.curTileData.arenaFloor)
				{
					for (int i = 0; i < agent.gc.objectRealList.Count; i++)
					{
						ObjectReal objectReal2 = agent.gc.objectRealList[i];
						if (objectReal2.startingChunk == agent2.startingChunk && objectReal2.objectName == "EventTriggerFloor")
						{
							EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal2;
							if (eventTriggerFloor.triggerState == "FightSignedUp")
							{
								agent.inventory.DropWeapons();
							}
						}
					}
				}
			}
			else
			{
				interactingAgent.objectMult.CallCmdAgentAttack(agent.objectNetID, enemy.objectNetID);
			}
		}
	}

	public void BorrowMoney(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.gc.audioHandler.Play(interactingAgent, "BuyItem");
			agent.SayDialogue("GaveBorrowMoney");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BorrowMoney");
		}
	}

	public void PayBackDebt(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			if (interactingAgent.gangStalking > 0)
			{
				for (int i = 0; i < agent.gc.agentList.Count; i++)
				{
					if (agent.gc.agentList[i].gang == interactingAgent.gangStalking)
					{
						agent.gc.agentList[i].statusEffects.Vanish();
					}
				}
			}
			agent.SayDialogue("PaidDebt");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "PayBackDebt");
		}
	}

	public void InvestMoney(Agent agent, Agent interactingAgent, int shares)
	{
		agent.gc.sessionData.investment[interactingAgent.isPlayer] += shares;
	}

	public void WithdrawInvestment(Agent agent, Agent interactingAgent)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = "Money";
		invItem.ItemSetup(true);
		invItem.invItemCount = agent.gc.FindStockMoney(agent.gc.sessionData.investment[interactingAgent.isPlayer]);
		if (!interactingAgent.inventory.hasEmptySlotForItem(invItem))
		{
			interactingAgent.inventory.PlayerFullResponse(interactingAgent);
		}
		else
		{
			agent.gc.sessionData.investment[interactingAgent.isPlayer] = 0;
			interactingAgent.inventory.AddItem(invItem);
		}
	}

	public void DeliverPackageBroken(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.localPlayer)
		{
			if (agent.nonQuestObjectMarker != null)
			{
				global::UnityEngine.Object.Destroy(agent.nonQuestObjectMarker);
			}
			agent.SayDialogue("DeliveryFail2");
			agent.gc.audioHandler.Play(interactingAgent, "Fail");
		}
		if (agent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gc.playerAgentList.Count; i++)
			{
				if (agent.gc.playerAgentList[i].statusEffects.hasStatusEffect("DeliverPackage"))
				{
					agent.gc.playerAgentList[i].statusEffects.RemoveStatusEffect("DeliverPackage");
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "DeliverPackageBroken");
		}
	}

	public void GetCourierPackage(Agent agent, Agent interactingAgent, int effectTime, bool mustBeBroken)
	{
		bool flag = mustBeBroken;
		if (interactingAgent.inventory.HasItem("CourierPackageBroken") && interactingAgent.localPlayer)
		{
			flag = true;
		}
		if (interactingAgent.localPlayer)
		{
			if (flag)
			{
				agent.gc.audioHandler.Play(interactingAgent, "Fail");
				agent.SayDialogue("DeliveryFail2");
			}
			else
			{
				agent.gc.audioHandler.Play(interactingAgent, "DeliverPackage");
				InvItem invItem = new InvItem();
				invItem.invItemName = "Money";
				invItem.invItemCount = 5 + interactingAgent.deliveriesMade * 2;
				if (interactingAgent.statusEffects.hasTrait("MoreMoneyFromDeliveries") || (interactingAgent.oma.superSpecialAbility && interactingAgent.agentName == "Courier"))
				{
					invItem.invItemCount *= 2;
				}
				invItem.SetupDetails(false);
				interactingAgent.inventory.AddItem(invItem);
			}
			interactingAgent.courierPackageDamage = 0f;
		}
		if (interactingAgent.localPlayer)
		{
			for (int i = 0; i < interactingAgent.inventory.InvItemList.Count; i++)
			{
				InvItem invItem2 = interactingAgent.inventory.InvItemList[i];
				if (invItem2.invItemName == "CourierPackage")
				{
					interactingAgent.inventory.DestroyItem(invItem2);
				}
			}
			for (int j = 0; j < interactingAgent.inventory.InvItemList.Count; j++)
			{
				InvItem invItem3 = interactingAgent.inventory.InvItemList[j];
				if (invItem3.invItemName == "CourierPackageBroken")
				{
					interactingAgent.inventory.DestroyItem(invItem3);
				}
			}
		}
		if (agent.gc.serverPlayer)
		{
			for (int k = 0; k < agent.gc.objectRealList.Count; k++)
			{
				ObjectReal objectReal = agent.gc.objectRealList[k];
				if (objectReal.objectName == "ATMMachine")
				{
					if (effectTime == 0)
					{
						foreach (StatusEffect statusEffect in interactingAgent.statusEffects.StatusEffectList)
						{
							if (statusEffect.statusEffectName == "DeliverPackage")
							{
								effectTime = statusEffect.curTime;
								break;
							}
						}
					}
					if (!flag)
					{
						agent.gc.quests.AddBigQuestPoints(interactingAgent, "DeliverPackage");
					}
					interactingAgent.deliveriesMade++;
					Debug.Log("GetCourierPackage EffectTime: " + effectTime);
					agent.pathfindingAI.FindPathDist(objectReal.tr.position, interactingAgent, "AtDeliveryAgent", effectTime, flag);
					agent.oma.hasCourierPackage = false;
					agent.oma.previouslyHadCourierPackage = true;
					agent.gc.quests.bigQuestObjectList.Remove(agent);
					agent.isBigQuestObject = false;
					agent.oma.NetworkbigQuestTarget1 = "x";
					objectReal.GetComponent<ATMMachine>().readyForDelivery = true;
					if (agent.nonQuestObjectMarker != null)
					{
						agent.nonQuestObjectMarker.DestroyMe();
					}
					agent.MinimapDisplay();
					if (agent.gc.multiplayerMode)
					{
						agent.gc.playerAgent.objectMult.CallRpcRecreateQuestMarker(agent.objectNetID);
					}
					break;
				}
			}
		}
		else
		{
			effectTime = 0;
			foreach (StatusEffect statusEffect2 in interactingAgent.statusEffects.StatusEffectList)
			{
				if (statusEffect2.statusEffectName == "DeliverPackage")
				{
					effectTime = statusEffect2.curTime;
					break;
				}
			}
			interactingAgent.deliveriesMade++;
			if (flag)
			{
				interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GetCourierPackageBroken", (float)effectTime);
			}
			else
			{
				interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GetCourierPackage", (float)effectTime);
			}
		}
	}

	public void FoundCourierPackageDistance(float myDist, Agent myDeliveryAgent, bool atATM, int effectTime, bool brokenPackage)
	{
		float num = (float)myDeliveryAgent.deliveriesMade;
		float num2 = 0.425f;
		if (brokenPackage)
		{
			num2 = 0.275f;
		}
		int num3 = (int)(myDist * num2 * (1f / (num / 2f + 1f)));
		if (myDeliveryAgent.statusEffects.hasTrait("MoreTimeForDeliveries") || (myDeliveryAgent.oma.superSpecialAbility && myDeliveryAgent.agentName == "Courier"))
		{
			num3 = (int)((float)num3 * 1.3f);
		}
		if (num == 0f)
		{
			num3 = Mathf.Clamp(num3, 10, 30);
		}
		myDeliveryAgent.gc.spawnerMain.SpawnStatusText(myDeliveryAgent, "SkillPointsUp", num3.ToString(), "AddMoreTime", string.Empty);
		Debug.Log(string.Concat(new object[] { "FoundCourierPackageDistance: ", myDist, " - ", num, " - ", num3, " - ", effectTime }));
		int num4 = num3 + effectTime;
		myDeliveryAgent.statusEffects.AddStatusEffect("DeliverPackage", false, true, num4);
		if (atATM)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = "CourierPackage";
			invItem.ItemSetup(true);
			myDeliveryAgent.inventory.DontPlayPickupSounds(true);
			myDeliveryAgent.inventory.AddItemOrDrop(invItem);
			myDeliveryAgent.inventory.DontPlayPickupSounds(false);
		}
		else
		{
			for (int i = 0; i < myDeliveryAgent.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = myDeliveryAgent.gc.objectRealList[i];
				if (objectReal.objectName == "ATMMachine")
				{
					if (!objectReal.destroyed)
					{
						InvItem invItem2 = new InvItem();
						invItem2.invItemName = "CourierPackage";
						invItem2.ItemSetup(true);
						myDeliveryAgent.inventory.DontPlayPickupSounds(true);
						myDeliveryAgent.inventory.AddItemOrDrop(invItem2);
						myDeliveryAgent.inventory.DontPlayPickupSounds(false);
						objectReal.SpawnNewMapMarker();
						if (myDeliveryAgent.gc.multiplayerMode)
						{
							myDeliveryAgent.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(objectReal.objectNetID, "Courier", false);
						}
					}
					break;
				}
			}
		}
	}

	public void GiveMeQuestItem(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.questItem)
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					if (agent.relationships.GetRel(interactingAgent) == "Submissive")
					{
						agent.SayDialogue("GivingQuestItemSlave");
					}
					else
					{
						agent.SayDialogue("GivingQuestItem");
					}
					agent.killForQuest.boughtItem = true;
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GiveMeQuestItem");
		}
	}

	public void GiveMeKeyAndSafeCombination(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "Key" || invItem.invItemName == "SafeCombination")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
				}
			}
			for (int i = 0; i < agent.gc.objectRealList.Count; i++)
			{
				if (agent.gc.objectRealList[i].objectName == "Door" && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
				{
					Door door = (Door)agent.gc.objectRealList[i];
					door.boughtKeyInChunk = true;
				}
				if (agent.gc.objectRealList[i].chestReal && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
				{
					agent.gc.objectRealList[i].allowedToSteal = true;
				}
			}
			if (agent.relationships.GetRel(interactingAgent) == "Submissive" && agent.slaveOwners.Count > 0)
			{
				agent.SayDialogue("GivingQuestItemSlave");
			}
			else
			{
				if (agent.relationships.GetRel(interactingAgent) == "Submissive")
				{
					agent.SayDialogue("GivingQuestItemSlave");
				}
				else
				{
					agent.SayDialogue("GivingQuestItem");
				}
				if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
				{
					agent.relationships.SetRel(interactingAgent, "Friendly");
				}
				this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
				for (int j = 0; j < agent.gc.agentList.Count; j++)
				{
					Agent agent2 = agent.gc.agentList[j];
					if (agent2.startingChunk == agent.startingChunk && agent2.ownerID == agent.ownerID && agent.ownerID != 0)
					{
						agent2.canStealProperty = true;
					}
				}
			}
			agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GiveMeKeyAndSafeCombination");
		}
	}

	public void GiveMeKey(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "Key")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					for (int i = 0; i < agent.gc.objectRealList.Count; i++)
					{
						if (agent.gc.objectRealList[i].objectName == "Door" && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
						{
							Door door = (Door)agent.gc.objectRealList[i];
							door.boughtKeyInChunk = true;
						}
					}
					if (agent.relationships.GetRel(interactingAgent) == "Submissive" && agent.slaveOwners.Count > 0)
					{
						agent.SayDialogue("GivingQuestItemSlave");
					}
					else
					{
						if (agent.relationships.GetRel(interactingAgent) == "Submissive")
						{
							agent.SayDialogue("GivingQuestItemSlave");
						}
						else
						{
							agent.SayDialogue("GivingQuestItem");
						}
						if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
						{
							agent.relationships.SetRel(interactingAgent, "Friendly");
						}
						this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
					}
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GiveMeKey");
		}
	}

	public void GiveMeSafeCombination(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "SafeCombination")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					for (int i = 0; i < agent.gc.objectRealList.Count; i++)
					{
						if (agent.gc.objectRealList[i].chestReal && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
						{
							agent.gc.objectRealList[i].allowedToSteal = true;
						}
					}
					if (agent.relationships.GetRel(interactingAgent) == "Submissive" && agent.slaveOwners.Count > 0)
					{
						agent.SayDialogue("GivingQuestItemSlave");
					}
					else
					{
						if (agent.relationships.GetRel(interactingAgent) == "Submissive")
						{
							agent.SayDialogue("GivingQuestItemSlave");
						}
						else
						{
							agent.SayDialogue("GivingQuestItem");
						}
						if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
						{
							agent.relationships.SetRel(interactingAgent, "Friendly");
						}
						this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
						for (int j = 0; j < agent.gc.agentList.Count; j++)
						{
							Agent agent2 = agent.gc.agentList[j];
							if (agent2.startingChunk == agent.startingChunk && agent2.ownerID == agent.ownerID && agent.ownerID != 0)
							{
								agent2.canStealProperty = true;
							}
						}
					}
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GiveMeSafeCombination");
		}
	}

	public void GiveMeMayorBadge(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "MayorBadge")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					if (agent.relationships.GetRel(interactingAgent) == "Submissive")
					{
						agent.SayDialogue("GivingQuestItemSlave");
					}
					else
					{
						agent.SayDialogue("GivingQuestItem");
					}
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					for (int i = 0; i < agent.gc.agentList.Count; i++)
					{
						Agent agent2 = agent.gc.agentList[i];
						if (agent2.agentName == "Mayor" && agent2.startingChunkRealDescription == "MayorOffice")
						{
							this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
							break;
						}
					}
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GiveMeMayorBadge");
		}
	}

	public void BuyKeyAndSafeCombination(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "Key" || invItem.invItemName == "SafeCombination")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
				}
			}
			for (int i = 0; i < agent.gc.objectRealList.Count; i++)
			{
				if (agent.gc.objectRealList[i].objectName == "Door" && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
				{
					Door door = (Door)agent.gc.objectRealList[i];
					door.boughtKeyInChunk = true;
				}
				if (agent.gc.objectRealList[i].chestReal && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
				{
					agent.gc.objectRealList[i].allowedToSteal = true;
				}
			}
			if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
			{
				agent.relationships.SetRel(interactingAgent, "Friendly");
			}
			this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
			agent.SayDialogue("ShopkeeperDeal");
			agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BuyKeyAndSafeCombination");
		}
	}

	public void BuyKey(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "Key")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					for (int i = 0; i < agent.gc.objectRealList.Count; i++)
					{
						if (agent.gc.objectRealList[i].objectName == "Door" && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
						{
							Door door = (Door)agent.gc.objectRealList[i];
							door.boughtKeyInChunk = true;
						}
					}
					if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
					{
						agent.relationships.SetRel(interactingAgent, "Friendly");
					}
					this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
					agent.SayDialogue("ShopkeeperDeal");
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BuyKey");
		}
	}

	public void BuySafeCombination(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "SafeCombination")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					for (int i = 0; i < agent.gc.objectRealList.Count; i++)
					{
						if (agent.gc.objectRealList[i].chestReal && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
						{
							agent.gc.objectRealList[i].allowedToSteal = true;
						}
					}
					if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
					{
						agent.relationships.SetRel(interactingAgent, "Friendly");
					}
					this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
					agent.SayDialogue("ShopkeeperDeal");
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BuySafeCombination");
		}
	}

	public void BribeQuestMoney(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.questItem)
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					agent.SayDialogue("Bought");
					agent.killForQuest.boughtItem = true;
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BribeQuestMoney");
		}
	}

	public void BribeMayorBadgeMoney(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "MayorBadge")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					agent.SayDialogue("Bought");
					for (int i = 0; i < agent.gc.agentList.Count; i++)
					{
						Agent agent2 = agent.gc.agentList[i];
						if (agent2.agentName == "Mayor" && agent2.startingChunkRealDescription == "MayorOffice")
						{
							this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
							break;
						}
					}
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BribeMayorBadgeMoney");
		}
	}

	public void BribeMayorElevator(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			this.BouncerTurnOffLaserEmitter(agent, interactingAgent, true);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BribeMayorElevator");
		}
	}

	public void BouncerTurnOffLaserEmitter(Agent agent, Agent interactingAgent, bool becomeLoyal)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.SayDialogue("CanPass");
			for (int i = 0; i < agent.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = agent.gc.objectRealList[i];
				if (objectReal.objectName == "LaserEmitter" && objectReal.startingChunk == agent.startingChunk)
				{
					LaserEmitter laserEmitter = (LaserEmitter)objectReal;
					if (!laserEmitter.isOtherEmitter)
					{
						laserEmitter.LaserOff();
						for (int j = 0; j < agent.gc.agentList.Count; j++)
						{
							Agent agent2 = agent.gc.agentList[j];
							if (agent2.startingChunk == agent.startingChunk)
							{
								if (becomeLoyal && agent2.relationships.GetRel(interactingAgent) != "Aligned")
								{
									agent2.relationships.SetRel(interactingAgent, "Loyal");
								}
								this.BecomeFriendlyWithAlliesAllInChunk(agent2, interactingAgent);
							}
						}
						break;
					}
				}
			}
		}
		else if (becomeLoyal)
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BouncerTurnOffLaserEmitter");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BouncerTurnOffLaserEmitter2");
		}
	}

	public void MugMoney(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gangMembers.Count; i++)
			{
				agent.gangMembers[i].hasMugged = true;
			}
			for (int j = 0; j < agent.gc.playerAgentList.Count; j++)
			{
				agent.gc.playerAgentList[j].gangMugging = 0;
			}
			agent.objectMult.SetGangMuggingOff();
			agent.doingMugging = -1;
			agent.SayDialogue("Bought");
			InvItem invItem = new InvItem();
			invItem.invItemName = "Money";
			invItem.invItemCount = agent.determineMoneyCost("Mug");
			invItem.ItemSetup(true);
			agent.inventory.AddItem(invItem);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "MugMoney");
		}
	}

	public void ElectionBribe(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gangMembers.Count; i++)
			{
				agent.gangMembers[i].hasMugged = true;
			}
			for (int j = 0; j < agent.gc.playerAgentList.Count; j++)
			{
				agent.gc.playerAgentList[j].gangMugging = 0;
			}
			agent.objectMult.SetGangMuggingOff();
			agent.doingMugging = -1;
			agent.SayDialogue("ElectionBribed");
			agent.gc.sessionData.electionBribedMob[interactingAgent.isPlayer] = true;
			interactingAgent.ChangeMainElectionScore(2);
			agent.gc.unlocks.DoUnlock("Mafia", "Agent");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ElectionBribe");
			agent.gc.unlocks.DoUnlock("Mafia", "Agent");
			agent.gc.sessionData.electionBribedMob[interactingAgent.isPlayer] = true;
		}
	}

	public void MugItem(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gangMembers.Count; i++)
			{
				agent.gangMembers[i].hasMugged = true;
			}
			for (int j = 0; j < agent.gc.playerAgentList.Count; j++)
			{
				agent.gc.playerAgentList[j].gangMugging = 0;
			}
			agent.objectMult.SetGangMuggingOff();
			agent.doingMugging = -1;
			agent.SayDialogue("Bought");
			agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "MugItem");
		}
	}

	public void MugSlave(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.slaveOwners.Contains(interactingAgent) && !agent2.dead)
				{
					agent2.gc.audioHandler.Play(agent, "AgentJoin");
					foreach (Agent agent3 in agent2.slaveOwners)
					{
						agent2.relationships.SetRel(agent3, "Neutral");
						agent3.relationships.SetRel(agent2, "Neutral");
					}
					InvItem invItem = agent2.inventory.FindItem("SlaveHelmet");
					if (invItem != null)
					{
						interactingAgent.DestroySlaveHelmetRemote(invItem.tiedToItemCode);
					}
					agent2.job = string.Empty;
					agent2.jobCode = jobType.None;
					agent2.jobBig = string.Empty;
					agent2.jobBigCode = jobType.None;
					agent2.SetFollowing(null);
					agent2.SetEmployer(null);
					agent2.formerEmployer = null;
					agent2.SetTraversable(string.Empty);
					List<Agent> playerAgentList = agent.gc.playerAgentList;
					for (int j = 0; j < playerAgentList.Count; j++)
					{
						Agent agent4 = playerAgentList[j];
						if (agent4 != agent2)
						{
							agent2.relationships.SetRel(agent4, "Neutral");
						}
					}
					agent2.slaveOwners.Clear();
					for (int k = 0; k < agent2.gc.agentList.Count; k++)
					{
						Agent agent5 = agent2.gc.agentList[k];
						if (agent5.gang == agent.gang)
						{
							agent2.slaveOwners.Add(agent5);
							agent2.gangMembers.Add(agent5);
							agent5.gangMembers.Add(agent2);
							if (agent2.relationships.GetRel(agent5) != "Aligned")
							{
								agent2.relationships.SetRel(agent5, "Submissive");
							}
							agent5.relationships.SetRel(agent2, "Aligned");
						}
					}
					agent2.SetDefaultGoal("WanderFar");
					agent2.gang = agent.gang;
					agent2.modLeashes = 0;
					agent2.wanderFarDest = agent.wanderFarDest;
					agent2.specialWalkSpeed = agent.speedMax;
					agent2.gc.playerAgent.objectMult.ChangeSlaveOwners(agent2);
					break;
				}
			}
			for (int l = 0; l < agent.gangMembers.Count; l++)
			{
				agent.gangMembers[l].hasMugged = true;
			}
			for (int m = 0; m < agent.gc.playerAgentList.Count; m++)
			{
				agent.gc.playerAgentList[m].gangMugging = 0;
			}
			agent.objectMult.SetGangMuggingOff();
			agent.doingMugging = -1;
			agent.SayDialogue("Bought");
		}
		else
		{
			for (int n = 0; n < agent.gc.agentList.Count; n++)
			{
				Agent agent6 = agent.gc.agentList[n];
				if (agent6.slaveOwners.Contains(interactingAgent) && !agent6.dead)
				{
					InvItem invItem2 = agent6.inventory.FindItem("SlaveHelmet");
					if (invItem2 != null)
					{
						interactingAgent.DestroySlaveHelmetRemote(invItem2.tiedToItemCode);
					}
				}
			}
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "MugSlave");
		}
	}

	public void MugDrugsAlcohol(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.localPlayer)
		{
			interactingAgent.inventory.TeleportDrugsAlcohol();
		}
		agent.gc.audioHandler.Play(agent, "Spawn");
		if (interactingAgent.gc.serverPlayer)
		{
			agent.objectMult.SetCopBotAccostingOff();
			interactingAgent.copBotAccosting = -1;
			Relationship relationship = agent.relationships.GetRelationship(interactingAgent);
			relationship.annoyedCountdown = 10f;
			agent.doingMugging = -1;
			agent.SayDialogue("TeleportedItems");
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.employer == interactingAgent && agent2.jobCode != jobType.GoHere)
				{
					agent2.inventory.TeleportDrugsAlcohol();
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "MugDrugsAlcohol");
		}
	}

	public void MugWeapons(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.localPlayer)
		{
			interactingAgent.inventory.TeleportNonStandardWeapons();
		}
		agent.gc.audioHandler.Play(agent, "Spawn");
		if (interactingAgent.gc.serverPlayer)
		{
			agent.objectMult.SetCopBotAccostingOff();
			interactingAgent.copBotAccosting = -1;
			Relationship relationship = agent.relationships.GetRelationship(interactingAgent);
			relationship.annoyedCountdown = 10f;
			agent.doingMugging = -1;
			agent.SayDialogue("TeleportedItems");
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.employer == interactingAgent && agent2.jobCode != jobType.GoHere)
				{
					agent2.inventory.TeleportNonStandardWeapons();
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "MugWeapons");
		}
	}

	public void MugID(Agent agent, Agent interactingAgent)
	{
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < agent.gc.objectRealList.Count; i++)
		{
			if (agent.gc.objectRealList[i].objectName == "EventTriggerFloor")
			{
				EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)agent.gc.objectRealList[i];
				if (eventTriggerFloor.triggerType == "DeportationCenter")
				{
					vector = eventTriggerFloor.tr.position;
				}
			}
		}
		if (interactingAgent.localPlayer && vector != Vector3.zero)
		{
			interactingAgent.Teleport(vector);
		}
		if (interactingAgent.gc.serverPlayer)
		{
			agent.objectMult.SetCopBotAccostingOff();
			interactingAgent.copBotAccosting = -1;
			Relationship relationship = agent.relationships.GetRelationship(interactingAgent);
			relationship.annoyedCountdown = 10f;
			agent.doingMugging = -1;
			for (int j = 0; j < agent.gc.agentList.Count; j++)
			{
				Agent agent2 = agent.gc.agentList[j];
				if (agent2.employer == interactingAgent && vector != Vector3.zero && agent2.jobCode != jobType.GoHere && !agent2.dead)
				{
					agent2.Teleport(vector);
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "MugID");
		}
	}

	public void BribeCops(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			bool flag = false;
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if ((agent2.isPlayer > 0 || (agent2.employer != null && agent2.employer != agent.gc.dummyAgent)) && agent.relationships.GetRel(agent2) != "Hateful")
				{
					agent2.statusEffects.AddStatusEffect("AboveTheLaw", true, true);
					if (agent2 != interactingAgent)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				agent.SayDialogue("IgnoreCrimesGroupFloor");
			}
			else
			{
				agent.SayDialogue("IgnoreCrimesFloor");
			}
			agent.gc.unlocks.DoUnlockProgress("Cop", "Agent", 1);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BribeCops");
			agent.gc.unlocks.DoUnlockProgress("Cop", "Agent", 1);
		}
	}

	public void PayCops(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			bool flag = false;
			if (interactingAgent.statusEffects.hasStatusEffect("OweCops1"))
			{
				interactingAgent.statusEffects.RemoveStatusEffect("OweCops1", true, false);
				flag = true;
			}
			else if (interactingAgent.statusEffects.hasStatusEffect("OweCops2"))
			{
				interactingAgent.statusEffects.RemoveStatusEffect("OweCops2", true, false);
				flag = true;
			}
			if (flag)
			{
				bool flag2 = false;
				for (int i = 0; i < agent.gc.agentList.Count; i++)
				{
					Agent agent2 = agent.gc.agentList[i];
					if ((agent2.isPlayer > 0 || (agent2.employer != null && agent2.employer != agent.gc.dummyAgent)) && agent.relationships.GetRel(agent2) != "Hateful")
					{
						agent2.statusEffects.AddStatusEffect("AboveTheLaw", true, true);
						if (agent2 != interactingAgent)
						{
							flag2 = true;
						}
					}
				}
				for (int j = 0; j < agent.gc.playerAgentList.Count; j++)
				{
					if (agent.gc.playerAgentList[j] != interactingAgent && agent.gc.playerAgentList[j].statusEffects.hasTrait("MustPayCops"))
					{
						if (!agent.gc.playerAgentList[j].statusEffects.hasStatusEffect("AboveTheLaw"))
						{
							agent.gc.playerAgentList[j].statusEffects.AddStatusEffect("AboveTheLaw", true, true);
						}
						if (agent.gc.playerAgentList[j].statusEffects.hasStatusEffect("OweCops1"))
						{
							agent.gc.playerAgentList[j].statusEffects.RemoveStatusEffect("OweCops1", true, false);
						}
						else if (agent.gc.playerAgentList[j].statusEffects.hasStatusEffect("OweCops2"))
						{
							agent.gc.playerAgentList[j].statusEffects.RemoveStatusEffect("OweCops2", true, false);
						}
					}
				}
				if (flag2)
				{
					agent.SayDialogue("IgnoreCrimesGroupFloor");
				}
				else
				{
					agent.SayDialogue("IgnoreCrimesFloor");
				}
				agent.gc.unlocks.DoUnlockProgress("Cop", "Agent", 1);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "PayCops");
			agent.gc.unlocks.DoUnlockProgress("Cop", "Agent", 1);
		}
	}

	public void BecomeUpperCruster(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			interactingAgent.statusEffects.AddTrait("UpperCrusty");
			agent.SayDialogue("BecameUpperCruster");
		}
		else
		{
			interactingAgent.statusEffects.AddTrait("UpperCrusty");
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BecomeUpperCruster");
		}
	}

	public void Threaten(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num))
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.questItem)
					{
						agent.inventory.DestroyItem(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
						agent.SayDialogue("ThreatenedScared", true);
						agent.killForQuest.boughtItem = true;
						agent.cantSleep = true;
						agent.oma.didAsk = true;
						agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					}
				}
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.oma.didAsk = true;
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "Threaten");
		}
	}

	public void ThreatenMayor(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num))
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.invItemName == "MayorHat")
					{
						agent.inventory.DestroyItem(invItem);
						agent.objectMult.DestroyInvItemByName(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
						agent.SayDialogue("ThreatenedScared", true);
						agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
						agent.gc.ending.SetMayorTurnover("ThreatenedMayor");
					}
				}
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ThreatenMayor");
		}
	}

	public void MayorGiveHat(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "MayorHat")
				{
					agent.inventory.DestroyItem(invItem);
					agent.objectMult.DestroyInvItemByName(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					agent.SayDialogue("GaveHat", true);
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					agent.SetFollowing(null);
					if (agent.oma.mindControlled)
					{
						agent.gc.ending.SetMayorTurnover("AskedForHat");
					}
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "MayorGiveHat");
		}
	}

	public void ThreatenMayorBadge(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num))
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.invItemName == "MayorBadge")
					{
						agent.inventory.DestroyItem(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
						agent.SayDialogue("ThreatenedScared", true);
						agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
						for (int i = 0; i < agent.gc.agentList.Count; i++)
						{
							Agent agent2 = agent.gc.agentList[i];
							if (agent2.agentName == "Mayor" && agent2.startingChunkRealDescription == "MayorOffice")
							{
								this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
								break;
							}
						}
					}
				}
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ThreatenMayorBadge");
		}
	}

	public void ThreatenMoney(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num) || agent.relationships.GetRel(interactingAgent) == "Aligned" || agent.relationships.GetRel(interactingAgent) == "Submissive")
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.invItemName == "Money")
					{
						agent.inventory.DestroyItem(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
						agent.SayDialogue("ThreatenedScared", true);
						agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					}
				}
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ThreatenMoney");
		}
	}

	public void ThreatenKeyAndSafeCombination(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num))
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.invItemName == "Key" || invItem.invItemName == "SafeCombination")
					{
						agent.inventory.DestroyItem(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					}
				}
				for (int i = 0; i < agent.gc.objectRealList.Count; i++)
				{
					if (agent.gc.objectRealList[i].objectName == "Door" && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
					{
						Door door = (Door)agent.gc.objectRealList[i];
						door.boughtKeyInChunk = true;
					}
					if (agent.gc.objectRealList[i].chestReal && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
					{
						agent.gc.objectRealList[i].allowedToSteal = true;
					}
				}
				if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal")
				{
					agent.relationships.SetRel(interactingAgent, "Submissive");
				}
				this.BecomeSubmissiveWithAlliesAllInChunk(agent, interactingAgent);
				agent.SayDialogue("ThreatenedScared");
				agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ThreatenKeyAndSafeCombination");
		}
	}

	public void ThreatenKey(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num))
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.invItemName == "Key")
					{
						agent.inventory.DestroyItem(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
						for (int i = 0; i < agent.gc.objectRealList.Count; i++)
						{
							if (agent.gc.objectRealList[i].objectName == "Door" && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
							{
								Door door = (Door)agent.gc.objectRealList[i];
								door.boughtKeyInChunk = true;
							}
						}
						if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal")
						{
							agent.relationships.SetRel(interactingAgent, "Submissive");
						}
						this.BecomeSubmissiveWithAlliesAllInChunk(agent, interactingAgent);
						agent.SayDialogue("ThreatenedScared");
						agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					}
				}
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ThreatenKey");
		}
	}

	public void ThreatenSafeCombination(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num))
			{
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.invItemName == "SafeCombination")
					{
						agent.inventory.DestroyItem(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
						for (int i = 0; i < agent.gc.objectRealList.Count; i++)
						{
							if (agent.gc.objectRealList[i].chestReal && agent.gc.objectRealList[i].startingChunk == agent.startingChunk && agent.gc.objectRealList[i].owner == agent.ownerID)
							{
								agent.gc.objectRealList[i].allowedToSteal = true;
							}
						}
						if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal")
						{
							agent.relationships.SetRel(interactingAgent, "Submissive");
						}
						this.BecomeSubmissiveWithAlliesAllInChunk(agent, interactingAgent);
						agent.SayDialogue("ThreatenedScared");
						agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					}
				}
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ThreatenSafeCombination");
		}
	}

	public void Shakedown(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.gc.percentChance(num) || agent.health <= agent.healthMax * 0.4f || agent.relationships.GetRel(interactingAgent) == "Aligned")
			{
				int num2 = 0;
				for (int i = 0; i < agent.gc.agentList.Count; i++)
				{
					if (agent.gc.agentList[i].oma.shookDown)
					{
						num2++;
					}
				}
				if (num2 >= 3)
				{
					agent.SayDialogue("ThreatenedShakedownLowCash", true);
				}
				else
				{
					agent.SayDialogue("ThreatenedShakedown", true);
				}
				int num3 = interactingAgent.objectMult.FindShakedownAmount(num2);
				if (interactingAgent.localPlayer)
				{
					interactingAgent.objectMult.AddShakedownPerson(agent, num3, false);
					agent.gc.audioHandler.Play(interactingAgent, "Success");
				}
				else
				{
					interactingAgent.objectMult.AddShakedownPerson(agent, num3, true);
				}
				agent.shookDownAgent = interactingAgent;
				agent.oma.shookDown = true;
				if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal")
				{
					agent.relationships.SetRel(interactingAgent, "Submissive");
				}
				this.BecomeSubmissiveWithAlliesAllInChunk(agent, interactingAgent);
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "Shakedown");
		}
	}

	public void ThreatenLeaveTown(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindThreat(interactingAgent, true);
			if (agent.slaveOwners.Count > 0)
			{
				agent.SayDialogue("AskLeaveTownSlave");
			}
			else if (agent.gc.percentChance(num))
			{
				agent.SayDialogue("ThreatenedScaredLeaveTown", true);
				agent.wantsToExit = true;
				float num2 = Vector2.Distance(agent.transform.position, agent.gc.startingPoint.tr.position);
				float num3 = Vector2.Distance(agent.transform.position, agent.gc.exitPoint.tr.position);
				if (num2 < num3)
				{
					agent.wantsToExitLocation = agent.gc.startingPoint;
				}
				else
				{
					agent.wantsToExitLocation = agent.gc.exitPoint;
				}
				agent.oma.didAsk = true;
				if (agent.killForQuest != null)
				{
					agent.killForQuest.playerTally[interactingAgent.isPlayer - 1]++;
					agent.killForQuest.player = interactingAgent;
				}
				string rel = agent.relationships.GetRel(interactingAgent);
				if (rel == "Friendly" || rel == "Loyal" || rel == "Aligned")
				{
					agent.relationships.SetRel(interactingAgent, "Neutral");
				}
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("ThreatenedAngry", true);
				agent.relationships.SetRel(interactingAgent, "Hateful");
				agent.relationships.SetRelHate(interactingAgent, 5);
				agent.melee.Attack(interactingAgent);
				agent.oma.didAsk = true;
				agent.gc.EnforcerAlertAttack(interactingAgent, agent, 7.4f);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ThreatenLeaveTown");
		}
	}

	public void AskLeaveTown(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindAskPercentage(interactingAgent, true);
			if (agent.slaveOwners.Count > 0)
			{
				agent.SayDialogue("AskLeaveTownSlave");
			}
			else if (agent.gc.percentChance(num))
			{
				if (interactingAgent.localPlayer)
				{
					agent.gc.unlocks.DoUnlockEarly("AskNPCLeaveLevel", "Extra");
				}
				if (agent.gc.multiplayerMode && !interactingAgent.localPlayer)
				{
					interactingAgent.objectMult.CallRpcUnlockEarly("AskNPCLeaveLevel", "Extra");
				}
				agent.SayDialogue("AskLeaveTownSucceeded", true);
				agent.wantsToExit = true;
				float num2 = Vector2.Distance(agent.transform.position, agent.gc.startingPoint.tr.position);
				float num3 = Vector2.Distance(agent.transform.position, agent.gc.exitPoint.tr.position);
				if (num2 < num3)
				{
					agent.wantsToExitLocation = agent.gc.startingPoint;
				}
				else
				{
					agent.wantsToExitLocation = agent.gc.exitPoint;
				}
				agent.oma.didAsk = true;
				if (agent.killForQuest != null)
				{
					agent.killForQuest.playerTally[interactingAgent.isPlayer - 1]++;
					agent.killForQuest.player = interactingAgent;
				}
				this.LetGo(agent, interactingAgent);
			}
			else
			{
				agent.StopInteraction();
				agent.SayDialogue("AskLeaveTownFailed", true);
				agent.oma.didAsk = true;
				this.LetGo(agent, interactingAgent);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "AskLeaveTown");
		}
	}

	public void AskMayorHat(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			int num = agent.relationships.FindAskMayorHatPercentage(interactingAgent, true);
			if (agent.gc.percentChance(num))
			{
				agent.oma.didAsk = true;
				foreach (InvItem invItem in agent.inventory.InvItemList)
				{
					if (invItem.invItemName == "MayorHat")
					{
						agent.inventory.DestroyItem(invItem);
						interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
						agent.SayDialogue("GaveHatAsked", true);
						agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
						agent.gc.ending.SetMayorTurnover("AskedForHat");
					}
				}
			}
			else
			{
				agent.SayDialogue("AskMayorHatFailed", true);
				agent.oma.didAsk = true;
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "AskMayorHat");
		}
	}

	public void SignUpToFight(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = agent.gc.objectRealList[i];
				if (objectReal.startingChunk == agent.startingChunk && objectReal.objectName == "EventTriggerFloor")
				{
					EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
					if (eventTriggerFloor.triggerState == "Initial")
					{
						eventTriggerFloor.triggerState = "FightSignedUp";
						eventTriggerFloor.triggerAgent = interactingAgent;
						agent.SayDialogue("CanStartArenaFight");
					}
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "SignUpToFight");
		}
	}

	public void PayOutFight(Agent agent, Agent interactingAgent)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = "Money";
		invItem.ItemSetup(true);
		if (interactingAgent.gc.serverPlayer)
		{
			bool flag = true;
			if (!interactingAgent.inventory.hasEmptySlotForItem(invItem) && interactingAgent.localPlayer)
			{
				interactingAgent.inventory.PlayerFullResponse(interactingAgent);
				flag = false;
			}
			if (flag)
			{
				for (int i = 0; i < agent.gc.objectRealList.Count; i++)
				{
					ObjectReal objectReal = agent.gc.objectRealList[i];
					if (objectReal.startingChunk == agent.startingChunk && objectReal.objectName == "EventTriggerFloor")
					{
						EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
						if (interactingAgent == eventTriggerFloor.triggerAgent)
						{
							if (interactingAgent.localPlayer)
							{
								InvItem invItem2 = new InvItem();
								invItem2.invItemName = "Money";
								invItem2.ItemSetup(true);
								invItem2.invItemCount = 100 * eventTriggerFloor.triggerCount;
								invItem2.ShowPickingUpText(interactingAgent);
								interactingAgent.inventory.AddItem(invItem2);
							}
							else
							{
								interactingAgent.objectMult.ObjectAction(agent.objectNetID, "PayOutFightClient");
							}
							agent.SayDialogue("GivePayout");
							agent.gc.audioHandler.Play(interactingAgent, "BuyItem");
							eventTriggerFloor.triggerState = "FightsOver";
						}
						else
						{
							agent.SayDialogue("CantHavePayout");
						}
					}
				}
			}
		}
		else if (!interactingAgent.inventory.hasEmptySlotForItem(invItem))
		{
			interactingAgent.inventory.PlayerFullResponse(interactingAgent);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "PayOutFight");
		}
	}

	public void PayOutFightClient(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.localPlayer)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = "Money";
			invItem.ItemSetup(true);
			invItem.invItemCount = 100;
			interactingAgent.inventory.AddItem(invItem);
		}
	}

	public void PlayBadMusic(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = agent.gc.objectRealList[i];
				if (objectReal.objectName == "Turntables" && objectReal.startingChunk == agent.startingChunk && !objectReal.destroyed && objectReal.functional)
				{
					Turntables turntables = (Turntables)objectReal;
					if (turntables.SpeakersFunctional())
					{
						turntables.PlayBadMusic();
					}
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "PlayBadMusic");
		}
	}

	public void PlayMayorEvidence(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = agent.gc.objectRealList[i];
				if (objectReal.objectName == "Turntables" && objectReal.startingChunk == agent.startingChunk && !objectReal.destroyed && objectReal.functional)
				{
					Turntables turntables = (Turntables)objectReal;
					if (turntables.SpeakersFunctional())
					{
						turntables.PlayMayorEvidence(interactingAgent);
					}
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "PlayMayorEvidence");
		}
	}

	public void AssistMe(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.SayDialogue("Joined");
			agent.gc.audioHandler.Play(agent, "AgentJoin");
			agent.relationships.StartCoroutine(agent.relationships.joinPartyDelay(interactingAgent, string.Empty));
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "AssistMe");
		}
	}

	public void YoureFree(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.SayDialogue("LetGoSlave");
			if (agent.enslavedByPlayer)
			{
				if (agent.relationships.GetRel(interactingAgent) != "Aligned")
				{
					agent.relationships.SetRel(interactingAgent, "Neutral");
				}
			}
			else if (agent.relationships.GetRel(interactingAgent) != "Aligned")
			{
				agent.relationships.SetRel(interactingAgent, "Friendly");
			}
			for (int i = 0; i < agent.gc.playerAgentList.Count; i++)
			{
				Agent agent2 = agent.gc.playerAgentList[i];
				if (agent2 != interactingAgent && agent.relationships.GetRel(agent2) != "Aligned")
				{
					agent.relationships.SetRel(agent2, "Neutral");
				}
			}
			this.FreeSlave(agent);
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "SlaveHelmet")
				{
					agent.inventory.DestroyItem(invItem);
					break;
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "YoureFree");
		}
	}

	public void YouCanGo(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.localPlayer)
		{
			agent.dismissed = true;
		}
		if (interactingAgent.gc.serverPlayer)
		{
			agent.SayDialogue("LetGo");
			this.LetGo(agent, interactingAgent);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "YouCanGo");
		}
	}

	public void BecomeFriendlyWithAlliesAllInChunk(Agent agent, Agent interactingAgent)
	{
		for (int i = 0; i < agent.gc.agentList.Count; i++)
		{
			Agent agent2 = agent.gc.agentList[i];
			if ((agent2.isPlayer > 0 || agent2.employer != null) && agent.relationships.GetRel(agent2) != "Hateful")
			{
				if (agent.relationships.GetRel(agent2) != "Aligned" && agent.relationships.GetRel(agent2) != "Loyal" && agent.relationships.GetRel(agent2) != "Submissive")
				{
					agent.relationships.SetRel(agent2, "Friendly");
				}
				agent.relationships.SetSecretHate(agent2, false);
				if (agent2 != interactingAgent)
				{
				}
				for (int j = 0; j < agent.gc.agentList.Count; j++)
				{
					Agent agent3 = agent.gc.agentList[j];
					if (agent3.startingChunk == agent.startingChunk && agent3.ownerID == agent.ownerID && agent.ownerID != 0 && agent3.relationships.GetRel(agent2) != "Hateful")
					{
						if (agent3.relationships.GetRel(agent2) != "Aligned" && agent3.relationships.GetRel(agent2) != "Loyal" && agent3.relationships.GetRel(agent2) != "Submissive")
						{
							agent3.relationships.SetRel(agent2, "Friendly");
						}
						agent3.relationships.SetSecretHate(agent2, false);
					}
				}
			}
		}
	}

	public void BecomeSubmissiveWithAlliesAllInChunk(Agent agent, Agent interactingAgent)
	{
		for (int i = 0; i < agent.gc.agentList.Count; i++)
		{
			Agent agent2 = agent.gc.agentList[i];
			relStatus relCode = agent2.relationships.GetRelCode(interactingAgent);
			bool flag = false;
			if ((relCode == relStatus.Aligned || relCode == relStatus.Loyal) && Vector2.Distance(agent2.tr.position, interactingAgent.tr.position) < 15f)
			{
				flag = true;
			}
			if (agent2.isPlayer > 0 || agent2.employer != null || flag)
			{
				if (agent.relationships.GetRel(agent2) != "Aligned" && agent.relationships.GetRel(agent2) != "Loyal")
				{
					agent.relationships.SetRel(agent2, "Submissive");
					if (agent2.relationships.GetRel(agent) == "Hateful" || agent2.relationships.GetRel(agent) == "Annoyed")
					{
						agent2.relationships.SetRel(agent, "Neutral");
					}
				}
				agent2.relationships.SetSecretHate(agent, false);
				if (agent2 != interactingAgent)
				{
				}
				for (int j = 0; j < agent.gc.agentList.Count; j++)
				{
					Agent agent3 = agent.gc.agentList[j];
					if (agent3.startingChunk == agent.startingChunk && ((agent3.ownerID == agent.ownerID && agent.ownerID != 0 && agent.ownerID != 99 && agent.ownerID != 255) || agent3.slaveOwners.Count > 0))
					{
						if (agent3.relationships.GetRel(agent2) != "Aligned" && agent3.relationships.GetRel(agent2) != "Loyal")
						{
							agent3.relationships.SetRel(agent2, "Submissive");
							if (agent2.relationships.GetRel(agent3) == "Hateful" || agent2.relationships.GetRel(agent3) == "Annoyed")
							{
								agent2.relationships.SetRel(agent3, "Neutral");
							}
						}
						agent2.relationships.SetSecretHate(agent3, false);
					}
				}
			}
		}
	}

	public void BecomeHatefulWithAlliesAllInChunk(Agent agent, Agent interactingAgent)
	{
		for (int i = 0; i < agent.gc.agentList.Count; i++)
		{
			Agent agent2 = agent.gc.agentList[i];
			if (agent2.isPlayer > 0 || agent2.employer != null)
			{
				agent.relationships.SetRel(agent2, "Hateful");
				agent.relationships.SetRelHate(agent2, 5);
				if (agent2 != interactingAgent)
				{
				}
				for (int j = 0; j < agent.gc.agentList.Count; j++)
				{
					Agent agent3 = agent.gc.agentList[j];
					if (agent3.startingChunk == agent.startingChunk && agent3.ownerID == agent.ownerID && agent.ownerID != 0)
					{
						agent3.relationships.SetRel(agent2, "Hateful");
						agent3.relationships.SetRelHate(agent2, 5);
					}
				}
			}
		}
	}

	public void BecomeAlignedWithAllies(Agent agent, Agent interactingAgent, bool sayDialog)
	{
		bool flag = false;
		for (int i = 0; i < agent.gc.agentList.Count; i++)
		{
			Agent agent2 = agent.gc.agentList[i];
			if ((agent2.isPlayer > 0 || agent2.employer != null) && agent.relationships.GetRel(agent2) != "Hateful")
			{
				agent.relationships.SetSecretHate(agent2, false);
				agent.relationships.SetRel(agent2, "Aligned");
				if (agent2 != interactingAgent)
				{
					flag = true;
				}
			}
		}
		if (sayDialog)
		{
			if (flag)
			{
				agent.SayDialogue("CanPassGroup");
			}
			else
			{
				agent.SayDialogue("CanPass");
			}
		}
	}

	public void BecomeAlignedWithAlliesAllInChunk(Agent agent, Agent interactingAgent, bool sayDialog, bool includeNearbyEnforcers)
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < agent.gc.agentList.Count; i++)
		{
			Agent agent2 = agent.gc.agentList[i];
			if ((agent2.isPlayer > 0 || agent2.employer != null) && agent.relationships.GetRel(agent2) != "Hateful")
			{
				agent.relationships.SetRel(agent2, "Aligned");
				if (agent2 != interactingAgent)
				{
					flag = true;
				}
				for (int j = 0; j < agent.gc.agentList.Count; j++)
				{
					Agent agent3 = agent.gc.agentList[j];
					if (agent3.startingChunk == agent.startingChunk && agent3.ownerID == agent.ownerID)
					{
						if (agent3.relationships.GetRel(agent2) != "Hateful")
						{
							agent3.relationships.SetSecretHate(agent2, false);
							agent3.relationships.SetRel(agent2, "Aligned");
							flag2 = true;
						}
					}
					else if (includeNearbyEnforcers && agent3.enforcer && Vector2.Distance(agent2.tr.position, agent3.tr.position) < 13.44f && agent3.relationships.GetRel(agent2) != "Hateful")
					{
						agent3.relationships.SetSecretHate(agent2, false);
						agent3.relationships.SetRel(agent2, "Aligned");
						flag2 = true;
					}
				}
			}
		}
		if (sayDialog)
		{
			if (flag)
			{
				if (flag2)
				{
					agent.SayDialogue("CanPassGroupProtector");
				}
				else
				{
					agent.SayDialogue("CanPassGroup");
				}
			}
			else if (flag2)
			{
				agent.SayDialogue("CanPassProtector");
			}
			else
			{
				agent.SayDialogue("CanPass");
			}
		}
	}

	public void LetGo(Agent agent, Agent otherAgent)
	{
		if (agent.relationships.GetRel(otherAgent) != "Aligned")
		{
			if (agent.relationships.GetRel(otherAgent) == "Loyal" || agent.relationships.GetRel(otherAgent) == "Friendly" || agent.relationships.GetRel(otherAgent) == "Submissive")
			{
				agent.relationships.SetRel(otherAgent, "Friendly");
				otherAgent.relationships.SetRel(agent, "Friendly");
			}
			else
			{
				agent.relationships.SetRel(otherAgent, "Neutral");
				otherAgent.relationships.SetRel(agent, "Neutral");
			}
		}
		agent.relationships.LeaveParty(otherAgent);
		agent.job = string.Empty;
		agent.jobCode = jobType.None;
		agent.jobBig = string.Empty;
		agent.jobBigCode = jobType.None;
		agent.SetFollowing(null);
		agent.SetEmployer(null);
		agent.SetTraversable(string.Empty);
		agent.killsForEmployer = 0;
	}

	public void QualifyHireAsProtection(Agent agent, Agent interactingAgent, int buttonPrice)
	{
		int num = agent.FindNumFollowing(interactingAgent);
		bool flag = false;
		if (agent.dismissed)
		{
			agent.SayDialogue("WontJoinE");
			agent.StopInteraction();
		}
		else if (agent.prisoner > 0)
		{
			agent.SayDialogue("WontJoinD");
			agent.StopInteraction();
		}
		else if (agent.health <= agent.healthMax / 2.6f)
		{
			agent.SayDialogue("WontJoinC");
			agent.StopInteraction();
		}
		else if (interactingAgent.statusEffects.hasTrait("MoreFollowers") && num < 3)
		{
			flag = true;
		}
		else if (interactingAgent.statusEffects.hasTrait("ZombieArmy") && num < 5)
		{
			flag = true;
		}
		else if (interactingAgent.statusEffects.hasTrait("Unlikeable") && !interactingAgent.statusEffects.hasTrait("Likeable") && !interactingAgent.statusEffects.hasTrait("Likeable2") && !interactingAgent.statusEffects.hasTrait("NiceSmelling"))
		{
			if (agent.statusEffects.hasTrait("Unlikeable"))
			{
				agent.SayDialogue("WontJoinB");
			}
			else
			{
				agent.SayDialogue("WontJoinA");
			}
			agent.StopInteraction();
		}
		else if (interactingAgent.statusEffects.hasTrait("NoFollowers"))
		{
			agent.SayDialogue("WontJoinA");
			agent.StopInteraction();
		}
		else if (num < 1)
		{
			flag = true;
		}
		else
		{
			agent.SayDialogue("WontJoinB");
			agent.StopInteraction();
		}
		if (flag)
		{
			bool flag2 = true;
			if (buttonPrice == 0)
			{
				flag2 = true;
			}
			else if (!agent.moneySuccess(buttonPrice))
			{
				agent.StopInteraction();
				flag2 = false;
			}
			if (flag2)
			{
				agent.SayDialogue("Joined");
				agent.gc.audioHandler.Play(agent, "AgentJoin");
				this.HireAsProtection(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				agent.StopInteraction();
			}
		}
	}

	public void HireAsProtection(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.relationships.StartCoroutine(agent.relationships.joinPartyDelay(interactingAgent, "HireAsProtection"));
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "HireAsProtection");
		}
	}

	public void HireUnofficially(Agent otherAgent, Agent agent)
	{
		if (agent.gc.serverPlayer)
		{
			Relationships component = otherAgent.GetComponent<Relationships>();
			component.StartCoroutine(component.joinPartyDelay(agent, "HireUnofficially"));
		}
		else
		{
			agent.objectMult.ObjectAction(otherAgent.objectNetID, "HireUnofficially");
		}
	}

	public void GetSlave(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			agent.relationships.StartCoroutine(agent.relationships.joinPartyDelay(interactingAgent, "GetSlave"));
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GetSlave");
		}
	}

	public void GiveSlave(Agent agent, Agent interactingAgent, bool mustPay, int numFollowing, int buttonPrice, bool canFollow)
	{
		Agent agent2 = null;
		bool flag = false;
		for (int i = 0; i < agent.gc.agentList.Count; i++)
		{
			Agent agent3 = agent.gc.agentList[i];
			if (agent3.agentName == "Slave" && agent3.slaveOwners.Contains(agent))
			{
				agent2 = agent3;
				if (agent3.rescueForQuest != null || agent3.killForQuest != null || (!agent3.gc.serverPlayer && agent3.oma.rescuingForQuest))
				{
					flag = true;
					break;
				}
			}
		}
		if (agent2 == null)
		{
			agent.SayDialogue("OutOfSlaves");
			agent.StopInteraction();
		}
		else
		{
			numFollowing = agent.FindNumFollowing(interactingAgent);
			if (interactingAgent.slaveOwners.Contains(agent))
			{
				canFollow = true;
			}
			else if (interactingAgent.statusEffects.hasTrait("MoreFollowers") && numFollowing < 3)
			{
				canFollow = true;
			}
			else if (interactingAgent.statusEffects.hasTrait("ZombieArmy") && numFollowing < 5)
			{
				canFollow = true;
			}
			else if (mustPay && interactingAgent.statusEffects.hasTrait("Unlikeable") && !interactingAgent.statusEffects.hasTrait("Likeable") && !interactingAgent.statusEffects.hasTrait("Likeable2") && !interactingAgent.statusEffects.hasTrait("NiceSmelling"))
			{
				if (agent.statusEffects.hasTrait("Unlikeable"))
				{
					agent.SayDialogue("WontJoinB");
				}
				else
				{
					agent.SayDialogue("WontJoinA");
				}
				agent.StopInteraction();
			}
			else if (interactingAgent.statusEffects.hasTrait("NoFollowers") && !flag)
			{
				agent.SayDialogue("WontJoinA");
				agent.StopInteraction();
			}
			else
			{
				canFollow = numFollowing >= 1 || true;
			}
			if (canFollow)
			{
				InvItem invItem = interactingAgent.inventory.FindItem("SlaveHelmetRemote");
				bool flag2 = false;
				if (invItem == null)
				{
					invItem = new InvItem();
					invItem.invItemName = "SlaveHelmetRemote";
					invItem.invItemCount = 1;
					invItem.SetupDetails(false);
				}
				else
				{
					flag2 = true;
				}
				bool flag3 = true;
				if (!interactingAgent.inventory.hasEmptySlotForItem(invItem) && !interactingAgent.slaveOwners.Contains(agent) && !flag2)
				{
					interactingAgent.inventory.PlayerFullResponse(interactingAgent);
					flag3 = false;
					agent.StopInteraction();
				}
				else if (!mustPay)
				{
					if (agent.gaveFreeSlave)
					{
						agent.SayDialogue("GaveSlaveAlready");
						flag3 = false;
						agent.StopInteraction();
					}
					else
					{
						for (int j = 0; j < agent.gc.agentList.Count; j++)
						{
							Agent agent4 = agent.gc.agentList[j];
							if (agent4.statusEffects.hasSpecialAbility("Enslave") && agent4.startingChunk == agent.startingChunk)
							{
								agent4.gaveFreeSlave = true;
							}
						}
					}
				}
				else if (!agent.moneySuccess(buttonPrice))
				{
					flag3 = false;
					agent.StopInteraction();
				}
				if (flag3)
				{
					if (interactingAgent.slaveOwners.Contains(agent))
					{
						agent.SayDialogue("Joined");
						foreach (Agent agent5 in interactingAgent.slaveOwners)
						{
							interactingAgent.relationships.SetRel(agent5, "Neutral");
							agent5.relationships.SetRel(interactingAgent, "Neutral");
						}
						this.FreeSlave(interactingAgent);
						foreach (InvItem invItem2 in interactingAgent.inventory.InvItemList)
						{
							if (invItem2.invItemName == "SlaveHelmet")
							{
								interactingAgent.inventory.DestroyItem(invItem2);
								break;
							}
						}
						interactingAgent.slaveOwners.Clear();
						agent.StopInteraction();
					}
					else
					{
						if (!flag2)
						{
							interactingAgent.inventory.AddItem(invItem);
						}
						foreach (InvItem invItem3 in agent2.inventory.InvItemList)
						{
							if (invItem3.invItemName == "SlaveHelmet" && invItem3.tiedToItemCode == 0)
							{
								float num = (float)global::UnityEngine.Random.Range(1, 1000000000);
								invItem3.tiedToItemCode = (int)num;
								foreach (InvItem invItem4 in interactingAgent.inventory.InvItemList)
								{
									if (invItem4.invItemName == "SlaveHelmetRemote" && invItem4.tiedToItemCode == 0)
									{
										invItem4.tiedToItemCode = (int)num;
									}
								}
								if (!agent.gc.serverPlayer)
								{
									interactingAgent.objectMult.ObjectAction(agent2.objectNetID, "TieSlaveHelmetToRemote", num);
								}
								break;
							}
						}
						agent.SayDialogue("Joined");
						agent.gc.audioHandler.Play(agent, "AgentJoin");
						agent.gotSlaveLegit = true;
						foreach (Agent agent6 in agent2.slaveOwners)
						{
							agent2.relationships.SetRel(agent6, "Neutral");
							agent6.relationships.SetRel(agent2, "Neutral");
						}
						this.GetSlave(agent2, interactingAgent);
						if (agent2.rescueForQuest != null)
						{
							agent2.rescueForQuest.boughtItem = true;
						}
						agent.gc.unlocks.DoUnlockProgress("Slavemaster", "Agent", 1);
						agent.SetChangeElectionPoints(interactingAgent);
						agent.StopInteraction();
					}
				}
			}
		}
	}

	public void TieSlaveHelmetToRemote(Agent agent, Agent interactingAgent, float myCode)
	{
		foreach (InvItem invItem in agent.inventory.InvItemList)
		{
			if (invItem.invItemName == "SlaveHelmet" && invItem.tiedToItemCode == 0)
			{
				invItem.tiedToItemCode = (int)myCode;
				foreach (InvItem invItem2 in interactingAgent.inventory.InvItemList)
				{
					if (invItem2.invItemName == "SlaveHelmetRemote" && invItem2.tiedToItemCode == 0)
					{
						invItem2.tiedToItemCode = (int)myCode;
					}
				}
				break;
			}
		}
	}

	public void FreeSlave(Agent agent)
	{
		agent.job = string.Empty;
		agent.jobCode = jobType.None;
		agent.jobBig = string.Empty;
		agent.jobBigCode = jobType.None;
		agent.SetFollowing(null);
		agent.SetEmployer(null);
		agent.SetTraversable(string.Empty);
		agent.formerSlaveOwner = agent.slaveOwners[0];
		if (!agent.formerSlaveOwners.Contains(agent.slaveOwners[0]))
		{
			agent.formerSlaveOwners.Add(agent.slaveOwners[0]);
		}
		agent.slaveOwners.Clear();
		agent.mutinous = false;
		agent.gc.playerAgent.objectMult.ChangeSlaveOwners(agent);
		agent.canGoBetweenLevels = false;
		agent.inventory.UnequipArmorHead();
		if (agent.agentName == "Slave")
		{
			agent.agentRealName = agent.gc.nameDB.GetName("FormerSlave", "Agent");
			agent.SetDefaultGoal("WanderFar");
			agent.modLeashes = 0;
		}
		if (agent.formerSlaveOwner.isPlayer > 0 && !agent.enslavedByPlayer)
		{
			agent.formerSlaveOwner.skillPoints.AddPoints("FreedSlave", 1);
		}
	}

	public void QuitEmploymentCheck(Agent agent)
	{
		if (agent.employer != null && agent.health <= agent.healthMax / 4f && agent.rescueForQuest == null && !agent.settingNewHealth && agent.slaveOwners.Count == 0 && !agent.canGoBetweenLevels && !agent.zombified)
		{
			agent.SayDialogue("LetGoLowHealth");
			agent.agentInteractions.LetGo(agent, agent.employer);
		}
	}

	public bool UseItemOnObject(Agent agent, Agent interactingAgent, InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (useOnType == "Identify" && agent.agentName == "Scientist")
		{
			if (item.invItemName == "Syringe")
			{
				if (combineType == "Combine")
				{
					if (!agent.gc.syringesIdentified.Contains(item.contents[0]) && !interactingAgent.statusEffects.hasTrait("IdentifyScience"))
					{
						if (agent.moneySuccess(agent.determineMoneyCost("IdentifySyringe")))
						{
							agent.SayDialogue("Bought2");
							interactingAgent.statusEffects.IdentifySyringe(item.contents[0]);
						}
					}
					else
					{
						interactingAgent.SayDialogue("AlreadyIdentified");
						agent.gc.audioHandler.Play(interactingAgent, "CantDo");
					}
				}
				return true;
			}
			if (item.invItemName == "Flask")
			{
				if (combineType == "Combine")
				{
				}
				return true;
			}
			return false;
		}
		else if (useOnType == "GiveItem" && (agent.employer == interactingAgent || agent.formerEmployer == interactingAgent || agent.oma.mindControlled))
		{
			if (item.invItemName != string.Empty && (item.isWeapon || item.isArmor || item.isArmorHead || item.itemType == "Consumable" || item.itemType == "Food") && !item.CharacterExclusiveSpecificCharacter(interactingAgent) && !item.CantDrop(interactingAgent) && !item.questItem && (item.healthChange == 0 || agent.health != agent.healthMax || agent.isPlayer != 0) && (!(item.itemType == "Food") || !agent.statusEffects.hasTrait("BloodRestoresHealth")) && (!(item.invItemName == "BloodBag") || agent.statusEffects.hasTrait("BloodRestoresHealth")) && (!item.Categories.Contains("Food") || !agent.statusEffects.hasTrait("CannibalizeRestoresHealth")) && ((!item.Categories.Contains("Food") && !item.Categories.Contains("Alcohol") && !item.Categories.Contains("Health")) || !agent.statusEffects.hasTrait("OilRestoresHealth")) && ((!item.Categories.Contains("Food") && !item.Categories.Contains("Health")) || !agent.electronic) && agent.inventory.DetermineIfCanUseWeapon(item))
			{
				if (combineType == "Combine")
				{
					if (!agent.inventory.hasEmptySlotForItem(item))
					{
						agent.inventory.PlayerFullResponse(agent);
					}
					else
					{
						item.database.GiveItem(item, agent);
					}
				}
				return true;
			}
			return false;
		}
		else if (useOnType == "OfferDrink" && agent.interactingAgent != null)
		{
			if (item.invItemName == "Cocktail" || item.invItemName == "Beer" || item.invItemName == "Whiskey")
			{
				if (combineType == "Combine")
				{
					if (!agent.inventory.hasEmptySlotForItem(item))
					{
						agent.inventory.PlayerFullResponse(agent);
					}
					else
					{
						item.database.SubtractFromItemCount(item, 1);
						if (item.contents.Count > 0)
						{
							this.OfferDrink(agent, item.contents[0], interactingAgent);
						}
						else
						{
							this.OfferDrink(agent, item.invItemName, interactingAgent);
						}
						agent.StopInteraction();
					}
				}
				return true;
			}
			return false;
		}
		else if (useOnType == "OfferOfficeDrone" && agent.interactingAgent != null)
		{
			if (item.itemType == "Food" || item.invItemName == "Cigarettes")
			{
				if (combineType == "Combine")
				{
					if (!agent.inventory.hasEmptySlotForItem(item))
					{
						agent.inventory.PlayerFullResponse(agent);
					}
					else
					{
						item.database.GiveItem(item, agent);
						this.OfferOfficeDrone(agent, interactingAgent);
						agent.StopInteraction();
					}
				}
				return true;
			}
			return false;
		}
		else if (useOnType == "RemoveHelmet" && agent.agentName == "Slave")
		{
			if (item.invItemName == "SlaveHelmetRemover" || item.invItemName == "Wrench" || item.invItemName == "Saw")
			{
				if (combineType == "Combine")
				{
					agent.StartCoroutine(agent.Operating(interactingAgent, item, 2f, true, "Removing"));
				}
				return true;
			}
			return false;
		}
		else
		{
			if (useOnType == "BribeQuestItem" && agent.interactingAgent != null && item.invItemName != string.Empty && !item.questItem && agent.determineMoneyCost("BribeQuest") <= agent.determineMoneyCost(item, item.itemValue, "BribeItem"))
			{
				if (combineType == "Combine")
				{
					if ((agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlotForItem(agent.inventory.FindQuestItem(), item)) || (!agent.gc.serverPlayer && !interactingAgent.inventory.hasEmptySlot()))
					{
						interactingAgent.inventory.PlayerFullResponse(interactingAgent);
						agent.StopInteraction();
					}
					else
					{
						if ((item.stackable || item.stackableContents) && item.itemType != "WeaponProjectile" && item.itemType != "WeaponMelee" && !item.isArmor && !item.isArmorHead && !item.hasCharges)
						{
							interactingAgent.inventory.SubtractFromItemCount(item, 1);
						}
						else
						{
							interactingAgent.inventory.DestroyItem(item);
						}
						this.BribeQuestItem(agent, interactingAgent);
						agent.StopInteraction();
					}
				}
				return true;
			}
			if (useOnType == "BribeMayorBadge" && agent.interactingAgent != null && item.invItemName != string.Empty && !item.questItem && agent.determineMoneyCost("BribeMayorBadge") <= agent.determineMoneyCost(item, item.itemValue, "BribeItem"))
			{
				if (combineType == "Combine")
				{
					if (!interactingAgent.inventory.hasEmptySlot())
					{
						interactingAgent.inventory.PlayerFullResponse(interactingAgent);
						agent.StopInteraction();
					}
					else
					{
						if ((item.stackable || item.stackableContents) && item.itemType != "WeaponProjectile" && item.itemType != "WeaponMelee" && !item.isArmor && !item.isArmorHead && !item.hasCharges)
						{
							interactingAgent.inventory.SubtractFromItemCount(item, 1);
						}
						else
						{
							interactingAgent.inventory.DestroyItem(item);
						}
						this.BribeMayorBadge(agent, interactingAgent);
						agent.StopInteraction();
					}
				}
				return true;
			}
			if (useOnType == "MugItem" && agent.interactingAgent != null && item.invItemName != string.Empty && !item.questItem && !item.CantDrop(interactingAgent) && agent.determineMoneyCost("Mug") <= agent.determineMoneyCost(item, item.itemValue, "MugItem"))
			{
				if (combineType == "Combine")
				{
					interactingAgent.inventory.GiveItem(item, agent);
					this.MugItem(agent, interactingAgent);
					agent.StopInteraction();
				}
				return true;
			}
			if (useOnType == "BribeDeportationItem" && agent.interactingAgent != null && item.invItemName != string.Empty && !item.questItem && agent.determineMoneyCost("BribeDeportation") <= agent.determineMoneyCost(item, item.itemValue, "BribeDeportationItem"))
			{
				if (combineType == "Combine")
				{
					interactingAgent.inventory.GiveItem(item, agent);
					this.BribeDeportationItem(agent, interactingAgent);
					agent.StopInteraction();
				}
				return true;
			}
			return false;
		}
	}

	public void OfferDrink(Agent agent, string drinkContents, Agent interactingAgent)
	{
		Debug.Log(string.Concat(new object[] { drinkContents, " - ", interactingAgent, " - ", agent }));
		if (drinkContents == "Cyanide" && interactingAgent.localPlayer)
		{
			agent.gc.unlocks.DoUnlockEarly("GiveCyanideCocktail", "Extra");
		}
		if (interactingAgent.gc.serverPlayer)
		{
			if (drinkContents != "Beer" && drinkContents != "Whiskey")
			{
				agent.statusEffects.StartCoroutine(agent.statusEffects.AddStatusEffectDelayed(drinkContents, interactingAgent));
			}
			else
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = drinkContents;
				invItem.invItemCount = 1;
				invItem.ItemSetup(true);
				int num = invItem.itemFunctions.DetermineHealthChange(invItem, agent);
				agent.statusEffects.ChangeHealth((float)num);
				if (agent.relationships.GetRel(interactingAgent) != "Hateful" && agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
				{
					agent.relationships.SetRel(interactingAgent, "Friendly");
				}
			}
			agent.gc.audioHandler.Play(agent, "UseDrink");
			agent.SayDialogue("DrankDrink");
			agent.gc.quests.AddBigQuestPoints(interactingAgent, "ServeDrink");
			agent.SetChangeElectionPoints(interactingAgent);
			agent.oma.offeredDrink = true;
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "OfferDrink", drinkContents);
			agent.oma.offeredDrink = true;
		}
	}

	public void OfferOfficeDrone(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.SayDialogue("OfferedOfficeDrone2");
			agent.oma.offeredOfficeDrone = true;
			agent.gc.ChangeStockPrice("Positive");
			if (agent.relationships.GetRel(interactingAgent) != "Hateful" && agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
			{
				agent.relationships.SetRel(interactingAgent, "Friendly");
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "OfferOfficeDrone");
			agent.oma.offeredOfficeDrone = true;
		}
	}

	public void BuyRound(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			List<Agent> list = new List<Agent>();
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.startingChunk == agent.startingChunk && agent2 != agent && agent2.prisoner == 0 && !agent2.dead && !agent2.zombified)
				{
					string rel = agent2.relationships.GetRel(interactingAgent);
					if (rel != "Hateful" && rel != "Aligned" && rel != "Loyal" && rel != "Submissive" && !agent2.statusEffects.hasTrait("BloodRestoresHealth") && !agent2.statusEffects.hasTrait("OilRestoresHealth"))
					{
						list.Add(agent2);
					}
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				Agent agent3 = list[j];
				agent3.relationships.SetRel(interactingAgent, "Friendly");
				agent3.SayDialogue("Bought");
				for (int k = 0; k < agent3.gc.agentList.Count; k++)
				{
					Agent agent4 = agent3.gc.agentList[k];
					if (agent4.hasEmployer && agent4.employer == interactingAgent)
					{
						string rel2 = agent3.relationships.GetRel(agent4);
						if (rel2 != "Hateful" && rel2 != "Aligned" && rel2 != "Loyal" && rel2 != "Submissive")
						{
							agent3.relationships.SetRel(agent4, "Friendly");
						}
					}
				}
			}
			if (list.Count > 0)
			{
				agent.gc.audioHandler.Play(agent, "UseDrink");
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BuyRound");
		}
	}

	public void FundResearch(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.gc.quests.AddBigQuestPoints(interactingAgent, "FundResearch");
			agent.SayDialogue("FundedResearch");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "FundResearch");
		}
	}

	public void PutMoneyTowardHome(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.gc.quests.AddBigQuestPoints(interactingAgent, "PutMoneyTowardHome");
			agent.SayDialogue("PutMoneyTowardHome");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "PutMoneyTowardHome");
		}
	}

	public void PromoteMeToSupercop(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			interactingAgent.statusEffects.SupercopTransformStart();
			interactingAgent.objectMult.SpecialAbility("SupercopTransform", null);
			agent.SayDialogue("PromotedToSupercop");
		}
		else
		{
			interactingAgent.objectMult.SpecialAbility("SupercopTransformStart", null);
		}
	}

	public void CureAddiction(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.localPlayer)
		{
			interactingAgent.statusEffects.RemoveTrait("Addict");
		}
		if (interactingAgent.gc.serverPlayer)
		{
			agent.SayDialogue("CuredAddiction");
			agent.gc.audioHandler.Play(interactingAgent, "Heal");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "CureAddiction");
		}
	}

	public bool HasMetalDetector(Agent agent, Agent interactingAgent)
	{
		for (int i = 0; i < agent.gc.objectRealListWithDestroyed.Count; i++)
		{
			if (agent.gc.objectRealListWithDestroyed[i].objectName == "LaserEmitter" && agent.gc.objectRealListWithDestroyed[i].startingChunk == agent.startingChunk && (agent.gc.objectRealListWithDestroyed[i].owner == agent.ownerID || agent.ownerID == 99))
			{
				LaserEmitter laserEmitter = (LaserEmitter)agent.gc.objectRealListWithDestroyed[i];
				if ((agent.gc.objectRealListWithDestroyed[i].extraVar == 1 || laserEmitter.securityType == "MetalDetector") && laserEmitter.securityType == "MetalDetector")
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CanBribeEntrance(Agent agent, Agent interactingAgent)
	{
		string rel = agent.relationships.GetRel(interactingAgent);
		if (rel != "Friendly" && rel != "Aligned" && rel != "Loyal" && rel != "Submissive")
		{
			if (agent.agentName == "Bouncer")
			{
				if (!this.HasMetalDetector(agent, interactingAgent) && agent.startingChunkRealDescription != "DeportationCenter")
				{
					return true;
				}
			}
			else if (agent.agentName == "Clerk" && agent.startingChunkRealDescription == "DeportationCenter" && !interactingAgent.upperCrusty)
			{
				return true;
			}
		}
		return false;
	}

	public void BribeQuestItem(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.questItem)
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
				}
			}
			agent.SayDialogue("Bought");
			agent.killForQuest.boughtItem = true;
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BribeQuestItem");
		}
	}

	public void BribeMayorBadge(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "MayorBadge")
				{
					agent.inventory.DestroyItem(invItem);
					interactingAgent.inventory.AddItemAtEmptySlot(invItem, false, false);
					for (int i = 0; i < agent.gc.agentList.Count; i++)
					{
						Agent agent2 = agent.gc.agentList[i];
						if (agent2.agentName == "Mayor" && agent2.startingChunkRealDescription == "MayorOffice")
						{
							this.BecomeFriendlyWithAlliesAllInChunk(agent, interactingAgent);
							break;
						}
					}
				}
			}
			agent.SayDialogue("Bought");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "BribeMayorBadge");
		}
	}

	public void BribeDeportationItem(Agent agent, Agent interactingAgent)
	{
		this.SuccessfulBribe(agent, interactingAgent);
		agent.StopInteraction();
	}

	public void Bribe(Agent agent, Agent interactingAgent, string bribeType, int buttonPrice)
	{
		string rel = agent.relationships.GetRel(interactingAgent);
		bool flag = false;
		for (int i = 0; i < agent.gc.agentList.Count; i++)
		{
			Agent agent2 = agent.gc.agentList[i];
			if (agent2.startingChunk == agent.startingChunk && agent2.ownerID == agent.ownerID && agent2 != agent && (agent2.oma.modProtectsProperty != 0 || agent2.agentName == "Bouncer"))
			{
				relStatus relCode = agent2.relationships.GetRelCode(interactingAgent);
				if (relCode != relStatus.Friendly && relCode != relStatus.Loyal && relCode != relStatus.Aligned && relCode != relStatus.Submissive)
				{
					flag = true;
				}
			}
		}
		if ((rel == "Friendly" || rel == "Aligned" || rel == "Loyal" || rel == "Submissive") && !flag)
		{
			agent.SayDialogue("DontNeedMoney");
			agent.StopInteraction();
		}
		else
		{
			bool flag2 = true;
			if (bribeType == "Money")
			{
				if (!agent.moneySuccess(buttonPrice))
				{
					flag2 = false;
					agent.StopInteraction();
				}
			}
			else if (bribeType == "Beer")
			{
				if (interactingAgent.inventory.HasItem("Beer"))
				{
					InvItem invItem = interactingAgent.inventory.FindItem("Beer");
					interactingAgent.inventory.SubtractFromItemCount(invItem, 1);
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					if (interactingAgent.bigQuest == "Bartender")
					{
						agent.gc.quests.AddBigQuestPoints(interactingAgent, "ServeDrink");
					}
				}
				else
				{
					flag2 = false;
					agent.gc.audioHandler.Play(interactingAgent, "CantDo");
					agent.StopInteraction();
				}
			}
			else if (bribeType == "Whiskey")
			{
				if (interactingAgent.inventory.HasItem("Whiskey"))
				{
					InvItem invItem2 = interactingAgent.inventory.FindItem("Whiskey");
					interactingAgent.inventory.SubtractFromItemCount(invItem2, 1);
					agent.gc.audioHandler.Play(interactingAgent, "SelectItem");
					if (interactingAgent.bigQuest == "Bartender")
					{
						agent.gc.quests.AddBigQuestPoints(interactingAgent, "ServeDrink");
					}
				}
				else
				{
					flag2 = false;
					agent.gc.audioHandler.Play(interactingAgent, "CantDo");
					agent.StopInteraction();
				}
			}
			if (flag2)
			{
				this.SuccessfulBribe(agent, interactingAgent);
				agent.SetChangeElectionPoints(interactingAgent);
				if (agent.agentName == "Bouncer")
				{
					agent.gc.unlocks.DoUnlockProgressEarly("Bouncer", "Agent", 1);
				}
				agent.StopInteraction();
			}
		}
	}

	public void SuccessfulBribe(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			if (agent.relationships.GetRel(interactingAgent) != "Aligned" && agent.relationships.GetRel(interactingAgent) != "Loyal" && agent.relationships.GetRel(interactingAgent) != "Submissive")
			{
				agent.relationships.SetRel(interactingAgent, "Friendly");
			}
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if ((agent2.isPlayer > 0 || agent2.employer != null) && agent.relationships.GetRel(agent2) != "Hateful")
				{
					if (agent.relationships.GetRel(agent2) != "Aligned" && agent.relationships.GetRel(agent2) != "Loyal" && agent.relationships.GetRel(agent2) != "Submissive")
					{
						agent.relationships.SetRel(agent2, "Friendly");
					}
					if (agent2 != interactingAgent)
					{
						flag = true;
					}
					for (int j = 0; j < agent.gc.agentList.Count; j++)
					{
						Agent agent3 = agent.gc.agentList[j];
						if (agent3.startingChunk == agent.startingChunk && agent3.ownerID == agent.ownerID && agent3.oma.modProtectsProperty > 0 && agent3.relationships.GetRel(agent2) != "Hateful")
						{
							if (agent3.relationships.GetRel(agent2) != "Aligned" && agent3.relationships.GetRel(agent2) != "Loyal" && agent3.relationships.GetRel(agent2) != "Submissive")
							{
								agent3.relationships.SetRel(agent2, "Friendly");
							}
							flag2 = true;
						}
					}
				}
			}
			for (int k = 0; k < agent.gc.objectRealList.Count; k++)
			{
				ObjectReal objectReal = agent.gc.objectRealList[k];
				if (objectReal.startingChunk == agent.startingChunk && objectReal.objectName == "Door")
				{
					Door door = (Door)objectReal;
					if (door.extraVar == 2 && door.curTileData.prison == 0)
					{
						door.canComeIn = true;
					}
				}
			}
			bool flag3 = false;
			bool flag4 = false;
			if (agent.startingChunkRealDescription == "Bar" || agent.startingChunkRealDescription == "DanceClub" || agent.startingChunkRealDescription == "Arena" || agent.startingChunkRealDescription == "MusicHall")
			{
				flag3 = true;
			}
			else if (agent.startingChunkRealDescription == "DeportationCenter")
			{
				flag4 = true;
			}
			if (flag4)
			{
				agent.SayDialogue("CanPassDeportationCenter");
			}
			else if (flag)
			{
				if (flag3)
				{
					agent.SayDialogue("CanPassGroup");
				}
				else if (flag2)
				{
					agent.SayDialogue("CanPassGroupProtector");
				}
				else
				{
					agent.SayDialogue("CanPassGroup");
				}
			}
			else if (flag3)
			{
				agent.SayDialogue("CanPass");
			}
			else if (flag2)
			{
				agent.SayDialogue("CanPassProtector");
			}
			else
			{
				agent.SayDialogue("CanPass");
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "SuccessfulBribe");
		}
	}

	public void FinishedOperating(Agent agent)
	{
		if (agent.operatingBarType == "Arresting")
		{
			this.ArrestAgent(agent);
		}
		else if (agent.operatingBarType == "Enslaving")
		{
			this.EnslaveAgent(agent);
		}
		else if (agent.operatingBarType == "Hacking")
		{
			if (agent.slaveOwners.Count > 0)
			{
				this.FinishedHackingSlave(agent, agent.operatingAgent);
			}
			else if (agent.killerRobot)
			{
				this.FinishedHackingKillerRobot(agent, agent.operatingAgent);
			}
			else if (agent.copBot)
			{
				this.FinishedHackingCopBot(agent, agent.operatingAgent);
			}
			else if (agent.electronic)
			{
				this.FinishedHackingCopBot(agent, agent.operatingAgent);
			}
		}
		else if (agent.operatingBarType == "Removing")
		{
			string agentName = agent.agentName;
			if (agentName != null)
			{
				if (agentName == "Slave")
				{
					this.FinishedRemovingSlaveHelmet(agent, agent.operatingAgent);
				}
			}
		}
	}

	public bool SlaveFreeHostile(Agent slaveOwner, Agent otherAgent, bool los360)
	{
		if (los360)
		{
			return slaveOwner.movement.HasLOSObject360(otherAgent) && !otherAgent.invisible && slaveOwner.isPlayer == 0 && slaveOwner.relationships.GetRel(otherAgent) != "Aligned";
		}
		return slaveOwner.movement.HasLOSObjectNormal(otherAgent) && !otherAgent.invisible && slaveOwner.isPlayer == 0 && slaveOwner.relationships.GetRel(otherAgent) != "Aligned";
	}

	public IEnumerator OwnCheckSlaveOwners(Agent agent, Agent otherAgent)
	{
		yield return new WaitForSeconds(0.1f);
		foreach (Agent agent2 in agent.slaveOwners)
		{
			if (this.SlaveFreeHostile(agent2, otherAgent, false))
			{
				agent2.relationships.SetRel(otherAgent, "Hateful");
				agent2.relationships.SetRelHate(otherAgent, 5);
			}
		}
		yield break;
	}

	public void BlowUpHelmet(Agent agent, Agent causerAgent)
	{
		if (agent.gc.serverPlayer)
		{
			if (agent.inventory.HasItem("SlaveHelmet"))
			{
				agent.destroySlaveHelmetNoCauser = true;
				agent.DestroySlaveHelmetRemote(agent.inventory.FindItem("SlaveHelmet").tiedToItemCode);
				agent.inventory.DestroyItem(agent.inventory.FindItem("SlaveHelmet"));
			}
		}
		else
		{
			agent.StopInteraction();
			agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "BlowUpHelmet");
		}
	}

	public void RemoveSlaveHelmetHack(Agent agent, Agent causerAgent)
	{
		if (causerAgent.localPlayer)
		{
			causerAgent.skillPoints.AddPoints("RemoveSlaveHelmetPoints");
		}
		if (agent.gc.serverPlayer)
		{
			if (agent.relationships.GetRel(causerAgent) != "Aligned" && agent.relationships.GetRel(causerAgent) != "Loyal" && agent.relationships.GetRel(causerAgent) != "Submissive")
			{
				agent.relationships.SetRel(causerAgent, "Friendly");
			}
			foreach (Agent agent2 in agent.slaveOwners)
			{
				if (agent2.isPlayer == 0)
				{
					if (this.SlaveFreeHostile(agent2, causerAgent, false))
					{
						agent2.relationships.SetRel(causerAgent, "Hateful");
						agent2.relationships.SetRelHate(causerAgent, 5);
					}
					agent2.gc.spawnerMain.SpawnDanger(agent2, "Targeted", "Huge", agent);
					agent2.relationships.SetRel(agent, "Hateful");
					agent2.relationships.SetRelHate(agent, 5);
					agent.relationships.SetRel(agent2, "Neutral");
				}
			}
			this.FreeSlave(agent);
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "SlaveHelmet")
				{
					agent.inventory.DestroyItem(invItem);
					break;
				}
			}
			agent.StopInteraction();
		}
		else
		{
			agent.StopInteraction();
			agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "RemoveSlaveHelmetHack");
		}
	}

	public void FinishedRemovingSlaveHelmet(Agent agent, Agent causerAgent)
	{
		if (causerAgent.localPlayer)
		{
			if (!(agent.operatingItem.invItemName == "SlaveHelmetRemover"))
			{
				if (agent.operatingItem.invItemName == "Saw")
				{
					causerAgent.inventory.SubtractFromItemCount(agent.operatingItem, 1);
				}
				else if (agent.operatingItem.invItemName == "Wrench")
				{
					causerAgent.inventory.SubtractFromItemCount(agent.operatingItem, 30);
				}
			}
			causerAgent.skillPoints.AddPoints("RemoveSlaveHelmetPoints");
		}
		if (agent.gc.serverPlayer)
		{
			agent.SayDialogue("LetGoSlave");
			if (agent.relationships.GetRel(causerAgent) != "Aligned")
			{
				agent.relationships.SetRel(causerAgent, "Loyal");
			}
			foreach (Agent agent2 in agent.slaveOwners)
			{
				if (this.SlaveFreeHostile(agent2, causerAgent, false))
				{
					agent2.relationships.SetRel(causerAgent, "Hateful");
					agent2.relationships.SetRelHate(causerAgent, 5);
				}
				agent2.gc.spawnerMain.SpawnDanger(agent2, "Targeted", "Huge", agent);
				agent2.relationships.SetRel(agent, "Hateful");
				agent2.relationships.SetRelHate(agent, 5);
				agent.relationships.SetRel(agent2, "Neutral");
			}
			this.FreeSlave(agent);
			foreach (InvItem invItem in agent.inventory.InvItemList)
			{
				if (invItem.invItemName == "SlaveHelmet")
				{
					agent.inventory.DestroyItem(invItem);
					break;
				}
			}
			agent.StopInteraction();
		}
		else
		{
			agent.StopInteraction();
			agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "FinishedRemovingSlaveHelmet");
		}
	}

	public void TamperRobotAim(Agent agent, Agent causerAgent)
	{
		if (agent.gc.serverPlayer)
		{
			agent.hackable = false;
			agent.accuracyStatMod = -90;
			agent.StopInteraction();
		}
		else
		{
			agent.StopInteraction();
			agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "TamperRobotAim");
		}
	}

	public void RobotEnrage(Agent agent, Agent causerAgent)
	{
		if (agent.gc.serverPlayer)
		{
			agent.hackable = false;
			agent.statusEffects.AddStatusEffect("Enraged", true, true);
			agent.StopInteraction();
		}
		else
		{
			agent.StopInteraction();
			agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "RobotEnrage");
		}
	}

	public void FinishedHackingSlave(Agent agent, Agent causerAgent)
	{
		if (causerAgent.interactionHelper.interactingFar)
		{
			agent.DetermineButtons();
			agent.ShowObjectButtons();
		}
	}

	public void FinishedHackingKillerRobot(Agent agent, Agent causerAgent)
	{
		if (causerAgent.interactionHelper.interactingFar)
		{
			agent.gc.unlocks.DoUnlock("RobotPlayer", "Agent");
			agent.DetermineButtons();
			agent.ShowObjectButtons();
		}
	}

	public void FinishedHackingCopBot(Agent agent, Agent causerAgent)
	{
		if (causerAgent.interactionHelper.interactingFar)
		{
			agent.gc.unlocks.DoUnlock("RobotPlayer", "Agent");
			agent.DetermineButtons();
			agent.ShowObjectButtons();
		}
	}

	public void ArrestAgent(Agent agent)
	{
		if (!agent.statusEffects.hasStatusEffect("Invincible"))
		{
			agent.gc.ScreenShake(0.25f, 160f, agent.tr.position, agent.gettingArrestedByAgent);
			agent.gc.playerControl.Vibrate(agent.gettingArrestedByAgent.isPlayer, 0.15f, 0.2f);
			agent.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.2f);
			if (agent.gettingArrestedByAgent.isPlayer <= 0 || agent.gettingArrestedByAgent.localPlayer)
			{
				agent.gc.audioHandler.Play(agent.gettingArrestedByAgent, "AgentArrest");
			}
		}
		if (agent.gc.serverPlayer)
		{
			if (!agent.statusEffects.hasStatusEffect("Invincible"))
			{
				agent.knockedOut = true;
				agent.knockedOutLocal = true;
				agent.arrested = true;
				agent.gc.tileInfo.DirtyWalls();
				agent.lastHitByAgent = agent.gettingArrestedByAgent;
				agent.justHitByAgent2 = agent.gettingArrestedByAgent;
				agent.healthBeforeKnockout = agent.health;
				agent.deathMethod = "Arrested";
				agent.deathKiller = agent.gettingArrestedByAgent.agentName;
				agent.statusEffects.ChangeHealth(-200f);
				agent.gettingArrestedByAgent.SetArrestingAgent(null);
				agent.SetGettingArrestedByAgent(null);
				agent.agentHitboxScript.SetWBSprites();
				agent.StopInteraction();
			}
			else
			{
				agent.gettingArrestedByAgent.SetArrestingAgent(null);
				agent.SetGettingArrestedByAgent(null);
				agent.StopInteraction();
			}
		}
		else
		{
			agent.gettingArrestedByAgent.SetArrestingAgent(null);
			agent.SetGettingArrestedByAgent(null);
			agent.StopInteraction();
			agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "ArrestAgent");
		}
	}

	public void CancelArrest(Agent agent)
	{
		if (!agent.gc.serverPlayer && agent.gettingArrestedByAgent.localPlayer)
		{
			try
			{
				agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "CancelArrest");
			}
			catch
			{
				Debug.LogError("Arrest Error 1");
			}
		}
		agent.SetJustHitByAgent(agent.gettingArrestedByAgent);
		try
		{
			agent.gettingArrestedByAgent.SetArrestingAgent(null);
		}
		catch
		{
			Debug.LogError("Arrest Error 2");
		}
		agent.SetGettingArrestedByAgent(null);
	}

	public void EnslaveAgent(Agent agent)
	{
		if (agent.agentName == "Slavemaster" && agent.gettingArrestedByAgent.isPlayer != 0 && agent.gettingArrestedByAgent.localPlayer)
		{
			agent.gc.unlocks.DoUnlockEarly("EnslaveSlavemaster", "Extra");
		}
		agent.gc.ScreenShake(0.25f, 160f, agent.tr.position, agent.gettingArrestedByAgent);
		agent.gc.playerControl.Vibrate(agent.gettingArrestedByAgent.isPlayer, 0.15f, 0.2f);
		agent.gc.playerControl.Vibrate(agent.isPlayer, 0.15f, 0.2f);
		agent.enslavedByPlayer = true;
		if (!agent.formerSlaveOwners.Contains(agent.gettingArrestedByAgent))
		{
			agent.gettingArrestedByAgent.skillPoints.AddPoints("Enslaved");
		}
		if (!agent.mutinous && agent.gc.percentChance(20) && !agent.zombified && !agent.gettingArrestedByAgent.oma.superSpecialAbility && !agent.gettingArrestedByAgent.statusEffects.hasTrait("SlavesDontMutiny") && !agent.isMayor)
		{
			agent.mutinous = true;
			this.MutinousTimer(agent);
		}
		if (agent.agentName == "Slave")
		{
			agent.agentRealName = agent.gc.nameDB.GetName("Slave", "Agent");
		}
		if (agent.investigation != 0)
		{
			agent.investigation = 3;
		}
		if (agent.gettingArrestedByAgent.isPlayer <= 0 || agent.gettingArrestedByAgent.localPlayer)
		{
			agent.gc.audioHandler.Play(agent.gettingArrestedByAgent, "AgentEnslave");
		}
		if (agent.gc.serverPlayer)
		{
			if (agent.inventory.equippedArmorHead != null)
			{
				agent.inventory.DropItem(agent.inventory.equippedArmorHead);
			}
			agent.gettingArrestedByAgent.agentInteractions.GetSlave(agent, agent.gettingArrestedByAgent);
			InvItem invItem = new InvItem();
			invItem.invItemName = "SlaveHelmet";
			invItem.invItemCount = 1;
			invItem.ItemSetup(true);
			agent.inventory.AddItem(invItem);
			agent.inventory.EquipArmorHead(invItem, false);
			agent.gettingArrestedByAgent.SetArrestingAgent(null);
			agent.StopInteraction();
		}
		else
		{
			agent.gettingArrestedByAgent.SetArrestingAgent(null);
			agent.SetGettingArrestedByAgent(null);
			agent.StopInteraction();
			agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "EnslaveAgent");
		}
	}

	public void CancelEnslave(Agent agent)
	{
		if (!agent.gc.serverPlayer && agent.gettingArrestedByAgent.localPlayer)
		{
			try
			{
				agent.gc.playerAgent.objectMult.ObjectAction(agent.objectNetID, "CancelEnslave");
			}
			catch
			{
				Debug.LogError("Enslave Error 1");
			}
		}
		agent.SetJustHitByAgent(agent.gettingArrestedByAgent);
		try
		{
			agent.gettingArrestedByAgent.SetArrestingAgent(null);
		}
		catch
		{
			Debug.LogError("Enslave Error 2");
		}
		agent.SetGettingArrestedByAgent(null);
	}

	public void MutinousTimer(Agent agent)
	{
		agent.StartCoroutine(agent.agentInteractions.MutinousTimer2(agent));
	}

	public IEnumerator MutinousTimer2(Agent agent)
	{
		int mutinousTime = global::UnityEngine.Random.Range(20, 70);
		yield return new WaitForSeconds((float)mutinousTime);
		if (agent.employer != null && agent.mutinous)
		{
			bool didMutiny = false;
			do
			{
				if (agent.employer != null)
				{
					if (agent.movement.HasLOSObject360(agent.employer))
					{
						this.Mutiny(agent);
						didMutiny = true;
					}
				}
				else
				{
					didMutiny = true;
				}
				yield return null;
			}
			while (!didMutiny);
		}
		yield break;
	}

	public void Mutiny(Agent agent)
	{
		if (agent.employer != null && !agent.employer.statusEffects.hasTrait("SlavesDontMutiny"))
		{
			Agent employer = agent.employer;
			bool flag = false;
			if (agent.gc.percentChance(30))
			{
				flag = true;
			}
			List<Agent> list = new List<Agent>();
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.slaveOwners.Contains(employer) && agent2 != agent && (flag || agent2.mutinous))
				{
					agent2.relationships.SetRel(employer, "Hateful");
					agent2.relationships.AddRelHate(employer, 5);
					agent2.SayDialogue("Mutiny", true);
					agent.wontFlee = false;
					agent2.mutinous = false;
					list.Add(agent2);
				}
			}
			agent.relationships.SetRel(employer, "Hateful");
			agent.relationships.AddRelHate(employer, 5);
			agent.SayDialogue("Mutiny", true);
			agent.wontFlee = true;
			agent.mutinous = false;
			list.Add(agent);
			for (int j = 0; j < agent.gc.agentList.Count; j++)
			{
				Agent agent3 = agent.gc.agentList[j];
				if (agent3.slaveOwners.Contains(employer) && agent3 != agent)
				{
					for (int k = 0; k < list.Count; k++)
					{
						Agent agent4 = list[k];
						agent3.relationships.SetRel(agent4, "Loyal");
					}
				}
			}
		}
	}

	public void AdministerTreatment(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			if (agent.gotAdministerTreatment)
			{
				if (!interactingAgent.localPlayer)
				{
					interactingAgent.SayDialogue("WontAdministerTreatment");
					interactingAgent.objectMult.CallRpcSayDialogue("WontAdministerTreatment", false, NetworkInstanceId.Invalid);
				}
				else
				{
					interactingAgent.SayDialogue("WontAdministerTreatment");
				}
			}
			else if (agent.health == agent.healthMax)
			{
				agent.SayDialogue("HealthFullCantUseItem");
			}
			else
			{
				agent.statusEffects.ChangeHealth(agent.healthMax);
				agent.gotAdministerTreatment = true;
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "AdministerTreatment");
		}
	}

	public void ChallengeToFight(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			agent.challengedToFight = 1;
			agent.SayDialogue("FightChallenge");
			agent.SetFollowing(interactingAgent);
			agent.StartCoroutine(agent.agentInteractions.ChallengeToFight2(agent, interactingAgent));
			agent.inventory.ChooseWeapon();
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ChallengeToFight");
		}
	}

	private IEnumerator ChallengeToFight2(Agent agent, Agent interactingAgent)
	{
		float waitTime = (float)global::UnityEngine.Random.Range(3, 5);
		yield return new WaitForSeconds(waitTime);
		if (agent.mostRecentGoalCode != goalType.Battle && agent.mostRecentGoalCode != goalType.Flee && agent.movement.HasLOSAgent360(interactingAgent))
		{
			agent.challengedToFight = 2;
			agent.challengedToFightAgentID = interactingAgent.UID;
			agent.challengedToFightAgent = interactingAgent;
			agent.wontFlee = true;
			agent.modLeashes = 0;
			agent.normalEndurance = true;
			agent.oma.mustBeGuilty = true;
			agent.SetEndurance(agent.enduranceStatMod);
			agent.statusEffects.ChangeHealth(agent.healthMax);
			agent.relationships.SetRel(interactingAgent, "Hateful");
			agent.relationships.AddRelHate(interactingAgent, 500);
			agent.SayDialogue("FightChallenge2", true);
			List<Agent> list = new List<Agent>();
			for (int i = 0; i < agent.gangMembers.Count; i++)
			{
				list.Add(agent.gangMembers[i]);
			}
			for (int j = 0; j < list.Count; j++)
			{
				Agent agent2 = list[j];
				agent2.gang = 0;
				agent2.gangLeader = false;
				agent2.gangMembers.Clear();
				agent2.SetFollowing(null);
				agent2.SetDefaultGoal("WanderFar");
			}
		}
		else
		{
			agent.challengedToFight = 0;
			agent.SetFollowing(null);
		}
		yield break;
	}

	public void GiveBlood(Agent agent, Agent interactingAgent)
	{
		int num = 20;
		int num2 = 20;
		if (agent.gc.challenges.Contains("LowHealth"))
		{
			num = 10;
		}
		InvItem invItem = new InvItem();
		invItem.invItemName = "Money";
		invItem.ItemSetup(true);
		invItem.invItemCount = num2;
		if (interactingAgent.shapeShifter)
		{
			agent.SayDialogue("CantGiveBloodPossessing");
		}
		else if (interactingAgent.gaveBlood >= 3 && !agent.gc.challenges.Contains("NoLimits"))
		{
			agent.SayDialogue("GaveEnoughBlood");
		}
		else if (interactingAgent.health <= (float)num)
		{
			agent.SayDialogue("CantGiveBlood");
		}
		else if (!interactingAgent.inventory.hasEmptySlotForItem(invItem))
		{
			interactingAgent.inventory.PlayerFullResponse(interactingAgent);
		}
		else
		{
			interactingAgent.deathMethod = "GaveBlood";
			interactingAgent.statusEffects.ChangeHealth((float)(-(float)num));
			interactingAgent.gaveBlood++;
			interactingAgent.inventory.AddItem(invItem);
			agent.SayDialogue("GaveBlood");
			agent.gc.audioHandler.Play(agent, "UseSyringe");
		}
	}

	public void AdministerBloodBag(Agent agent, Agent interactingAgent)
	{
		int num = 20;
		InvItem invItem = new InvItem();
		invItem.invItemName = "BloodBag";
		invItem.ItemSetup(true);
		invItem.invItemCount = 1;
		if (interactingAgent.shapeShifter)
		{
			agent.SayDialogue("CantGiveBloodPossessing");
		}
		else if (interactingAgent.gaveBlood >= 3 && !agent.gc.challenges.Contains("NoLimits"))
		{
			agent.SayDialogue("GaveEnoughBlood");
		}
		else if (interactingAgent.health <= (float)num)
		{
			agent.SayDialogue("CantGiveBlood");
		}
		else if (!interactingAgent.inventory.hasEmptySlotForItem(invItem))
		{
			interactingAgent.inventory.PlayerFullResponse(interactingAgent);
		}
		else
		{
			interactingAgent.deathMethod = "GaveBlood";
			interactingAgent.statusEffects.ChangeHealth((float)(-(float)num));
			interactingAgent.gaveBlood++;
			interactingAgent.inventory.AddItem(invItem);
			agent.SayDialogue("GaveBloodBag");
			agent.gc.audioHandler.Play(agent, "UseSyringe");
		}
	}

	public void ReviveBodyguard(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			agent.statusEffects.Resurrect(false);
			if (agent.gc.multiplayerMode)
			{
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "ReviveBodyguard");
		}
	}

	public void TransfuseBlood(Agent agent, Agent interactingAgent, int healthChangeOriginal)
	{
		if (agent.gc.serverPlayer)
		{
			agent.statusEffects.ChangeHealth((float)(healthChangeOriginal * 2));
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "TransfuseBlood", (float)healthChangeOriginal);
		}
	}

	public void GiveMechOil(Agent agent, Agent interactingAgent)
	{
		InvItem invItem = interactingAgent.inventory.FindItem("OilContainer");
		int num = (int)(agent.healthMax - agent.health);
		if (num > 0)
		{
			if (invItem != null)
			{
				int num2 = (int)agent.health;
				int invItemCount = invItem.invItemCount;
				float num3 = 1.5f;
				if (interactingAgent.statusEffects.hasTrait("OilRestoresMoreHealth") || interactingAgent.oma.superSpecialAbility)
				{
					num3 = 3f;
				}
				num = (int)((float)num / num3);
				if (invItemCount > 0)
				{
					if (num >= invItemCount)
					{
						agent.statusEffects.ChangeHealth((float)invItemCount * num3);
						invItem.invItemCount = 0;
					}
					else if (num < invItemCount)
					{
						agent.statusEffects.ChangeHealth(agent.healthMax);
						invItem.invItemCount -= num;
					}
					agent.gc.audioHandler.Play(interactingAgent, "OilChangeHealth");
				}
				else
				{
					interactingAgent.SayDialogue("NeedMoreOilForMech");
					agent.gc.audioHandler.Play(interactingAgent, "CantDo");
				}
			}
			else
			{
				interactingAgent.SayDialogue("NeedMoreOilForMech");
				agent.gc.audioHandler.Play(interactingAgent, "CantDo");
			}
		}
		else
		{
			agent.gc.audioHandler.Play(interactingAgent, "CantDo");
		}
	}

	public EventTriggerFloor GetEventTrigger(string triggerType)
	{
		GameController gameController = GameController.gameController;
		for (int i = 0; i < gameController.objectRealList.Count; i++)
		{
			ObjectReal objectReal = gameController.objectRealList[i];
			if (objectReal.objectName == "EventTriggerFloor")
			{
				EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)objectReal;
				if (eventTriggerFloor.triggerType == triggerType)
				{
					return eventTriggerFloor;
				}
			}
		}
		return null;
	}

	public int GetElectionPercentage(Agent competingAgent)
	{
		for (int i = 0; i < competingAgent.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = competingAgent.gc.objectRealList[i];
			if (objectReal.objectName == "Computer" && objectReal.startingChunkRealDescription == "MayorOffice")
			{
				Computer computer = (Computer)objectReal;
				if (computer.electionHacked)
				{
				}
				break;
			}
		}
		return 100;
	}

	public void RunForOffice(Agent agent, Agent interactingAgent, int playerScore)
	{
		if (agent.gc.serverPlayer)
		{
			Agent agent2 = null;
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent3 = agent.gc.agentList[i];
				if (agent3.agentName == "Mayor")
				{
					agent3.brainUpdate.activeNextUpdate = true;
					agent3.SetPreviousDefaultGoal(agent3.defaultGoal);
					agent3.SetDefaultGoal("GetElectionResults");
					agent3.startingChunk = 0;
					agent2 = agent3;
					agent3.cantBump = false;
					agent3.assignedEventTrigger = this.GetEventTrigger("MayorElectionResultsPosition");
					Agent.gangCount++;
					agent3.gang = Agent.gangCount;
					agent3.modLeashes = 0;
				}
				else if (agent3.agentName == "Clerk" && agent3.startingChunkRealDescription == "MayorOffice")
				{
					agent3.SayDialogue("ElectionResultsIn");
					agent3.brainUpdate.activeNextUpdate = true;
					agent3.SetPreviousDefaultGoal(agent3.defaultGoal);
					agent3.SetDefaultGoal("GetElectionResults");
					agent3.assignedEventTrigger = this.GetEventTrigger("ClerkElectionResultsPosition");
					agent3.assignedEventTrigger2 = this.GetEventTrigger("MayorElectionResultsPosition");
				}
			}
			if (agent2 != null)
			{
				for (int j = 0; j < agent.gc.agentList.Count; j++)
				{
					Agent agent4 = agent.gc.agentList[j];
					if (agent4.guardingMayor)
					{
						agent4.brainUpdate.activeNextUpdate = true;
						agent4.SetPreviousDefaultGoal(agent4.defaultGoal);
						agent4.SetDefaultGoal("GetElectionResults");
						agent4.startingChunk = 0;
						agent4.SetFollowing(null);
						agent4.assignedEventTrigger = this.GetEventTrigger("MayorElectionResultsPosition");
						agent4.gang = Agent.gangCount;
						agent4.modLeashes = 0;
						agent4.modVigilant = 0;
						agent4.guardingMayor = true;
						agent4.specialWalkSpeed = agent2.speedMax;
						agent4.oma.modProtectsProperty = 0;
						for (int k = 0; k < agent.gc.agentList.Count; k++)
						{
							Agent agent5 = agent.gc.agentList[k];
							if (agent5.gang == agent4.gang)
							{
								if (!agent5.gangMembers.Contains(agent4))
								{
									agent5.gangMembers.Add(agent4);
								}
								if (!agent4.gangMembers.Contains(agent5))
								{
									agent4.gangMembers.Add(agent5);
								}
							}
						}
					}
				}
			}
			EventTriggerFloor eventTrigger = this.GetEventTrigger("MayorElectionResultsPosition");
			eventTrigger.triggerState = "RunningElection";
			eventTrigger.triggerAgent = interactingAgent;
			eventTrigger.triggerInt = interactingAgent.playerColor;
			Debug.LogError("SCORE: " + playerScore);
			if (playerScore > 0)
			{
				eventTrigger.triggerBool = true;
			}
		}
		else
		{
			this.GetEventTrigger("MayorElectionResultsPosition").triggerState = "RunningElection";
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "RunForOffice", (float)agent.gc.sessionData.electionScore[interactingAgent.isPlayer]);
		}
	}

	public void GetElectionResults(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			if (agent.assignedEventTrigger2 != null && agent.assignedEventTrigger2.triggerState == "ReadyToAnnounceElectionWinner")
			{
				agent.SayDialogue("ElectionWinnerIs");
				agent.assignedEventTrigger2.triggerState = "AnnouncingElectionWinner";
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GetElectionResults");
		}
	}

	public void GuardSequence(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			agent.StartCoroutine(agent.agentInteractions.GuardSequence2(agent, interactingAgent));
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "GuardSequence");
		}
	}

	public IEnumerator GuardSequence2(Agent agent, Agent interactingAgent)
	{
		yield return null;
		bool canStartGuardSequence = true;
		for (int j = 0; j < agent.gc.agentList.Count; j++)
		{
			if (agent.gc.agentList[j].guardTargetKill && agent.gc.agentList[j] != agent)
			{
				canStartGuardSequence = false;
				break;
			}
		}
		if (canStartGuardSequence)
		{
			this.AlignWithMeAndFriends(agent, interactingAgent, false, agent.enforcer);
			for (int k = 0; k < agent.gc.agentList.Count; k++)
			{
				Agent agent2 = agent.gc.agentList[k];
				if (agent2.startingChunk == agent.startingChunk && agent2.ownerID == agent.ownerID)
				{
					agent2.cantSleep = true;
				}
			}
			int myDifficulty = 0;
			int debugModifier = 0;
			if (agent.gc.debugMode && agent.gc.sessionDataBig.curLevelEndless <= 3 && agent.gc.levelTheme > 0)
			{
				debugModifier = agent.gc.levelTheme * 3;
			}
			int difficultyMod = agent.gc.sessionDataBig.curLevelEndless;
			if (agent.gc.customLevel && agent.gc.loadLevel.customLevel.levelDifficulty != 0)
			{
				difficultyMod = agent.gc.loadLevel.customLevel.levelDifficulty;
			}
			myDifficulty = difficultyMod + debugModifier;
			int numFriends = 0;
			for (int l = 0; l < agent.gc.agentList.Count; l++)
			{
				Agent agent3 = agent.gc.agentList[l];
				if (agent3 != agent && agent3.startingChunk == agent.startingChunk && agent3.ownerID == agent.ownerID)
				{
					numFriends++;
				}
			}
			agent.gc.quests.numGuardSequence = global::UnityEngine.Random.Range(4 + numFriends + myDifficulty / 3 - 1, 8 + numFriends + myDifficulty / 3 - 1);
			for (int m = 0; m < agent.gc.playerAgentList.Count; m++)
			{
				if (agent.gc.playerAgentList[m] != interactingAgent && agent.gc.playerAgentList[m].bigQuest == "Guard")
				{
					agent.gc.quests.numGuardSequence += global::UnityEngine.Random.Range(1 + numFriends, 3 + numFriends);
				}
			}
			agent.wontFlee = true;
			for (int n = 0; n < agent.gc.agentList.Count; n++)
			{
				Agent agent4 = agent.gc.agentList[n];
				if (agent4.startingChunk == agent.startingChunk && agent4.ownerID == agent.ownerID && (agent.startingChunk != 0 || agent4 == agent))
				{
					if (agent4.modToughness == 0)
					{
						agent4.modToughness = 1;
					}
					agent4.modVigilant = 0;
				}
			}
			bool skipYield = false;
			for (int i = 0; i < agent.gc.quests.numGuardSequence; i++)
			{
				Vector3 agentPos = agent.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 6f, 14f, false, true, false, false, true);
				if (agentPos == agent.tr.position)
				{
					agentPos = agent.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 4f, 14f, false, true, false, false, true);
				}
				if (agentPos == agent.tr.position)
				{
					agentPos = agent.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 10f, 18f, false, true, false, false, true);
				}
				List<string> potentialAgentTypes = new List<string>();
				potentialAgentTypes.Add("Guard");
				potentialAgentTypes.Add("Guard2");
				potentialAgentTypes.Add("Assassin");
				potentialAgentTypes.Add("Bouncer");
				potentialAgentTypes.Add("Athlete");
				if (interactingAgent.agentName != "Cannibal")
				{
					potentialAgentTypes.Add("Cannibal");
				}
				potentialAgentTypes.Add("Hobo");
				if (!interactingAgent.statusEffects.hasTrait("MafiaAligned"))
				{
					potentialAgentTypes.Add("Mafia");
				}
				if (interactingAgent.agentName != "Soldier")
				{
					potentialAgentTypes.Add("Soldier");
				}
				potentialAgentTypes.Add("Thief");
				potentialAgentTypes.Add("Worker");
				potentialAgentTypes.Add("Wrestler");
				string agentType = potentialAgentTypes[global::UnityEngine.Random.Range(0, potentialAgentTypes.Count)];
				Agent myAgent = agent.gc.spawnerMain.SpawnAgent(agentPos, null, agentType, "GuardSequence", null);
				myAgent.investigatePosition = agent.tr.position;
				myAgent.SetDefaultGoal("Investigate");
				myAgent.investigation = 1;
				myAgent.alwaysActiveWanderFar = true;
				myAgent.agentActive = true;
				myAgent.oma.mustBeGuilty = true;
				myAgent.noEnforcerAlert = true;
				myAgent.guardSequence = true;
				myAgent.wontFlee = true;
				myAgent.modToughness = 1;
				myAgent.initialStartingChunk = agent.startingChunk;
				myAgent.startingChunk = agent.startingChunk;
				myAgent.startingPosition = agent.startingPosition;
				myAgent.spawnedInChunk = true;
				myAgent.retreatedIndoors = true;
				for (int num = 0; num < agent.gc.agentList.Count; num++)
				{
					Agent agent5 = agent.gc.agentList[num];
					if (agent5.guardSequence && agent5 != myAgent)
					{
						myAgent.relationships.SetRel(agent5, "Aligned");
						agent5.relationships.SetRel(myAgent, "Aligned");
					}
					if ((agent5.startingChunk == agent.startingChunk && agent.startingChunk != 0 && agent5.ownerID != 0 && !agent5.guardSequence) || agent5.isPlayer != 0 || agent5.hasEmployer)
					{
						myAgent.relationships.SetRel(agent5, "Hateful");
						myAgent.relationships.AddRelHate(agent5, 5);
						agent5.relationships.SetRel(myAgent, "Hateful");
						agent5.relationships.AddRelHate(myAgent, 5);
					}
				}
				if (!agent.gc.quests.bigQuestObjectList.Contains(myAgent))
				{
					agent.gc.quests.bigQuestObjectList.Add(myAgent);
				}
				myAgent.isBigQuestObject = true;
				myAgent.bigQuestType = "Guard";
				myAgent.guardTargetKill = true;
				myAgent.brainUpdate.activeNextUpdate = true;
				bool localTargets = false;
				for (int num2 = 0; num2 < agent.gc.playerAgentList.Count; num2++)
				{
					if (agent.gc.playerAgentList[num2].bigQuest == "Guard" && agent.gc.playerAgentList[num2].localPlayer)
					{
						localTargets = true;
						break;
					}
				}
				if (localTargets)
				{
					myAgent.showBigQuestMarker = true;
					myAgent.bigQuestMarkerAlwaysSeen = true;
					Debug.Log("LOCAL");
					myAgent.SpawnNewMapMarker();
				}
				myAgent.bigQuestObjectCountTotalTemp++;
				if (agent.gc.multiplayerMode)
				{
					Debug.Log("MULT");
					yield return null;
					agent.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(myAgent.objectNetID, "Guard", true);
				}
				if (numFriends > 0 && !skipYield && agent.gc.percentChance(35 + numFriends * 7))
				{
					skipYield = true;
				}
				else if (numFriends == 0 && !skipYield && agent.gc.percentChance(35))
				{
					skipYield = true;
				}
				else
				{
					skipYield = false;
					bool farAway = false;
					if (interactingAgent != null && Vector2.Distance(interactingAgent.tr.position, agent.tr.position) > 22f)
					{
						farAway = true;
					}
					if (!farAway)
					{
						yield return new WaitForSeconds((float)global::UnityEngine.Random.Range(4, 10));
					}
				}
			}
		}
		yield break;
	}

	public void LaptopHack(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			if (!interactingAgent.oma.superSpecialAbility && !interactingAgent.statusEffects.hasTrait("HackingMakesNoSound") && !agent.gc.oneTimeVersion)
			{
				int num = agent.DetermineLuck(50, "Hack", true);
				if (agent.gc.percentChance(num))
				{
					agent.gc.spawnerMain.SpawnNoise(agent.tr.position, 1f, agent, "Normal", agent);
					agent.gc.audioHandler.Play(agent, "Hack");
					agent.SpawnParticleEffect("Hack", agent.tr.position);
					agent.gc.spawnerMain.SpawnStateIndicator(agent, "HighVolume");
				}
				agent.gc.OwnCheck(interactingAgent, agent.go, "Agent", 0);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "LaptopHack");
		}
	}

	public void HackingToolHack(Agent agent, Agent interactingAgent)
	{
		if (agent.gc.serverPlayer)
		{
			agent.gc.OwnCheck(interactingAgent, agent.go, "Agent", 0);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "HackingToolHack");
		}
	}

	public void UseHypnotizer(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.gc.audioHandler.Play(agent, "Hypnotize");
			agent.SpawnParticleEffect("Hack2", agent.tr.position);
			agent.gc.spawnerMain.SpawnStatusText(agent, "Buff", "Hypnotized", "StatusEffect");
			agent.StartCoroutine(this.JustHypnotized(agent));
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.isPlayer > 0 || agent2.employer != null)
				{
					if (agent.bodyguardedWantsRevenge && agent.employer == agent2 && agent.relationships.GetRelCode(agent2) == relStatus.Hostile)
					{
						agent.BodyguardedSorryMutiny();
					}
					agent.relationships.SetStrikes(agent2, 0);
					agent.relationships.SetRelHate(agent2, 0);
					agent.relationships.SetRel(agent2, "Friendly");
					agent.relationships.GetRelationship(agent2).secretHate = false;
					agent.relationships.GetRelationship(agent2).mechHate = false;
					agent2.relationships.SetStrikes(agent, 0);
					agent2.relationships.SetRelHate(agent, 0);
					agent2.relationships.SetRel(agent, "Friendly");
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "UseHypnotizer");
		}
	}

	public void UseHypnotizer2(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.gc.audioHandler.Play(agent, "Hypnotize");
			agent.SpawnParticleEffect("Hack2", agent.tr.position);
			agent.gc.spawnerMain.SpawnStatusText(agent, "Buff", "Hypnotized", "StatusEffect");
			agent.StartCoroutine(this.JustHypnotized(agent));
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.isPlayer > 0 || agent2.employer != null)
				{
					if (agent.bodyguardedWantsRevenge && agent.employer == agent2 && agent.relationships.GetRelCode(agent2) == relStatus.Hostile)
					{
						agent.BodyguardedSorryMutiny();
					}
					agent.relationships.SetRel(agent2, "Aligned");
					agent.relationships.SetRelHate(agent2, 0);
					agent.relationships.GetRelationship(agent2).secretHate = false;
					agent.relationships.GetRelationship(agent2).mechHate = false;
					agent2.relationships.SetRel(agent, "Aligned");
					agent2.relationships.SetRelHate(agent, 0);
				}
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "UseHypnotizer2");
		}
	}

	private IEnumerator JustHypnotized(Agent agent)
	{
		agent.justHypnotized = true;
		yield return null;
		agent.justHypnotized = false;
		yield break;
	}

	public void UseHaterator(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			agent.haterated = true;
			agent.gc.audioHandler.Play(agent, "Hypnotize");
			agent.SpawnParticleEffect("Hack2", agent.tr.position);
			agent.gc.spawnerMain.SpawnStatusText(agent, "Buff", "Haterated", "StatusEffect");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "UseHaterator");
		}
	}

	public void UseBodySwapper(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			Vector3 position = agent.tr.position;
			interactingAgent.gc.audioHandler.Play(interactingAgent, "Spawn");
			agent.SpawnParticleEffect("Spawn", agent.tr.position);
			agent.Teleport(new Vector3(interactingAgent.tr.position.x, interactingAgent.tr.position.y, agent.tr.position.z), false, true);
			agent.SpawnParticleEffect("Spawn", agent.tr.position, false);
			agent.statusEffects.AddStatusEffect("Dizzy");
			Relationship relationship = agent.relationships.GetRelationship(interactingAgent);
			relationship.hasLOS = false;
			relationship.hasLOS360 = false;
			if (interactingAgent.localPlayer)
			{
				interactingAgent.SpawnParticleEffect("Spawn", interactingAgent.tr.position);
				interactingAgent.Teleport(new Vector3(position.x, position.y, interactingAgent.tr.position.z), false, true);
				interactingAgent.rb.velocity = Vector2.zero;
				interactingAgent.SpawnParticleEffect("Spawn", interactingAgent.tr.position, false);
			}
			else
			{
				interactingAgent.objectMult.CallRpcTeleportToLocation(position);
			}
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "UseBodySwapper");
		}
	}

	public void UseWalkieTalkie(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			for (int i = 0; i < agent.gc.agentList.Count; i++)
			{
				Agent agent2 = agent.gc.agentList[i];
				if (agent2.enforcer && agent2.isPlayer == 0 && Vector2.Distance(agent2.tr.position, interactingAgent.tr.position) < 17f)
				{
					agent2.agentInteractions.Attack(agent2, interactingAgent, agent, true);
				}
			}
			agent.gc.EnforcerAlertAttack(interactingAgent, agent, 0f);
			agent.gc.audioHandler.Play(agent, "UseWalkieTalkie");
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "UseWalkieTalkie");
		}
	}

	public void UseAmmoStealer(Agent agent, Agent interactingAgent)
	{
		if (interactingAgent.gc.serverPlayer)
		{
			InvItem equippedWeapon = agent.inventory.equippedWeapon;
			float num = (float)equippedWeapon.invItemCount / (float)equippedWeapon.maxAmmo;
			agent.inventory.SubtractFromItemCount(equippedWeapon, equippedWeapon.invItemCount);
			if (interactingAgent.localPlayer)
			{
				this.UseAmmoStealer2(interactingAgent, agent, num);
			}
			else
			{
				interactingAgent.objectMult.ObjectAction(agent.objectNetID, "UseAmmoStealer2");
			}
			agent.gc.audioHandler.Play(agent, "Hack");
			agent.SpawnParticleEffect("Hack", agent.tr.position);
		}
		else
		{
			interactingAgent.objectMult.ObjectAction(agent.objectNetID, "UseAmmoStealer");
		}
	}

	public void UseAmmoStealer2(Agent agent, Agent interactingAgent, float percentToGive)
	{
		foreach (InvItem invItem in agent.agentInvDatabase.InvItemList)
		{
			if (invItem.itemType == "WeaponProjectile")
			{
				int num = (int)((float)invItem.maxAmmo * (percentToGive / 4f));
				agent.gc.mainGUI.invInterface.DirtySlots();
				invItem.invItemCount += num;
				if (invItem.invItemCount > invItem.maxAmmo)
				{
					invItem.invItemCount = invItem.maxAmmo;
				}
			}
		}
	}

	public IEnumerator UseExplosiveStimulator(Agent agent, List<PlayfieldObject> explosiveStimulatorList)
	{
		agent.oma.explosiveStimulatorRunning = true;
		for (int i = 0; i < explosiveStimulatorList.Count; i++)
		{
			if (explosiveStimulatorList[i].isObjectReal)
			{
				ObjectReal playfieldObjectReal = explosiveStimulatorList[i].playfieldObjectReal;
				playfieldObjectReal.HackExplode(agent);
			}
			else
			{
				Agent playfieldObjectAgent = explosiveStimulatorList[i].playfieldObjectAgent;
				if (playfieldObjectAgent.agentName == "Slave")
				{
					playfieldObjectAgent.brainUpdate.TurnOnCollision();
					playfieldObjectAgent.inventory.UnequipArmorHead(false);
					for (int j = 0; j < agent.gc.explosionList.Count; j++)
					{
						Explosion explosion = agent.gc.explosionList[i];
						if (explosion.tr.position == playfieldObjectAgent.tr.position)
						{
							explosion.agent = agent;
						}
					}
				}
				else if (playfieldObjectAgent.copBot || playfieldObjectAgent.killerRobot)
				{
					playfieldObjectAgent.gc.spawnerMain.SpawnExplosion(agent, playfieldObjectAgent.tr.position, "Normal", false, -1, false, true);
				}
			}
			yield return new WaitForSeconds(global::UnityEngine.Random.Range(0.1f, 0.2f));
		}
		agent.oma.explosiveStimulatorRunning = false;
		yield break;
	}

	public IEnumerator UseBombTrigger(Agent agent, List<PlayfieldObject> explosiveStimulatorList)
	{
		agent.oma.explosiveStimulatorRunning = true;
		for (int i = 0; i < explosiveStimulatorList.Count; i++)
		{
			if (explosiveStimulatorList[i].isItem)
			{
				Item playfieldObjectItem = explosiveStimulatorList[i].playfieldObjectItem;
				playfieldObjectItem.Explode();
			}
			yield return new WaitForSeconds(global::UnityEngine.Random.Range(0.05f, 0.13f));
		}
		agent.oma.explosiveStimulatorRunning = false;
		yield break;
	}

	public bool HasSpaceToRevive(Agent agent, Agent interactingAgent)
	{
		bool flag = true;
		Collider2D[] array = Physics2D.OverlapPointAll(agent.tr.position);
		foreach (Collider2D collider2D in array)
		{
			if (collider2D.CompareTag("ObjectReal") || collider2D.CompareTag("Wall"))
			{
				flag = false;
				break;
			}
		}
		Collider2D[] array3 = Physics2D.OverlapPointAll(new Vector2(agent.tr.position.x + 0.16f, agent.tr.position.y));
		foreach (Collider2D collider2D2 in array3)
		{
			if (collider2D2.CompareTag("ObjectReal") || collider2D2.CompareTag("Wall"))
			{
				flag = false;
				break;
			}
		}
		Collider2D[] array5 = Physics2D.OverlapPointAll(new Vector2(agent.tr.position.x - 0.16f, agent.tr.position.y));
		foreach (Collider2D collider2D3 in array5)
		{
			if (collider2D3.CompareTag("ObjectReal") || collider2D3.CompareTag("Wall"))
			{
				flag = false;
				break;
			}
		}
		Collider2D[] array7 = Physics2D.OverlapPointAll(new Vector2(agent.tr.position.x, agent.tr.position.y + 0.16f));
		foreach (Collider2D collider2D4 in array7)
		{
			if (collider2D4.CompareTag("ObjectReal") || collider2D4.CompareTag("Wall"))
			{
				flag = false;
				break;
			}
		}
		Collider2D[] array9 = Physics2D.OverlapPointAll(new Vector2(agent.tr.position.x, agent.tr.position.y - 0.16f));
		foreach (Collider2D collider2D5 in array9)
		{
			if (collider2D5.CompareTag("ObjectReal") || collider2D5.CompareTag("Wall"))
			{
				flag = false;
				break;
			}
		}
		return flag;
	}
}
