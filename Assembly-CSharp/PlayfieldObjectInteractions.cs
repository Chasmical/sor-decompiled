using System;
using UnityEngine;

public class PlayfieldObjectInteractions
{
	public bool TargetObject(PlayfieldObject playfieldObject, Agent interactingAgent, PlayfieldObject otherObject, string combineType)
	{
		if (playfieldObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)playfieldObject;
			if ((agent.commander.target.targetType == "Attack" || agent.commander.target.targetType == "AllAttack" || agent.commander.target.targetType == "LockpickDoor" || agent.commander.target.targetType == "HackSomething") && otherObject != null)
			{
				if (agent.gc.splitScreen)
				{
					float num = Vector2.Distance(agent.commander.curPosition, otherObject.curPosition);
					if (num > 15f)
					{
						return false;
					}
				}
				if (otherObject.CompareTag("Agent"))
				{
					Agent agent2 = (Agent)otherObject;
					if (agent != agent2 && !agent2.invisible && !agent2.ghost && !agent2.hologram && agent.commander != agent2 && !agent2.rogueVisionInvisible)
					{
						Relationship relationship = agent.relationships.GetRelationship(agent2);
						if (agent.commander.target.targetType == "HackSomething")
						{
							if ((agent2.slaveOwners.Count > 0 || ((agent2.killerRobot || agent2.copBot || agent2.electronic) && agent2.hackable && agent2.isPlayer == 0)) && !agent2.dead)
							{
								if (combineType == "Combine")
								{
									agent2.agentInteractions.HackSomething(agent, agent.commander, agent2);
									agent.agentInteractions.interactor.mainGUI.invInterface.HideTarget();
								}
								return true;
							}
							return false;
						}
						else if (agent.commander.target.targetType != "LockpickDoor")
						{
							if ((agent.relationships.GetRelCode(agent2) != relStatus.Aligned || agent.relationships.GetRelCode(agent.commander) == relStatus.Submissive) && agent2.prisoner == 0 && !agent2.dead && agent != agent2 && (!agent.zombified || !agent2.zombified) && !agent2.mechEmpty && !agent2.butlerBot && !agent.gc.tileInfo.DifferentLockdownZones(agent2.curTileData, agent.curTileData))
							{
								if (combineType == "Combine")
								{
									for (int i = 0; i < agent.gc.agentList.Count; i++)
									{
										Agent agent3 = agent.gc.agentList[i];
										if (((agent3.employer != null && agent3.employer == agent.agentInteractions.interactor && agent3.CanCommandAttack(agent3, agent3.employer) && agent3.CanUnderstandEachOther(agent3.employer, false, false)) || (agent3.commander != null && agent3.commander == agent.agentInteractions.interactor && agent3.CanCommandAttack(agent3, agent3.commander) && agent3.CanUnderstandEachOther(agent3.commander, false, false))) && (agent.agentInteractions.allAttack || agent3 == agent))
										{
											int teamSize = agent3.relationships.GetTeamSize(false);
											int teamSize2 = agent2.relationships.GetTeamSize(false);
											float num2 = agent3.relationships.AssessBattle(agent2, Mathf.Clamp(teamSize - 1, 1, 100), teamSize2, 2f, 1f, relationship);
											float num3 = agent3.relationships.AssessFlee(agent2, Mathf.Clamp(teamSize - 1, 1, 100), teamSize2, 1f, 1f, relationship);
											if (num2 > num3 || agent3.slaveOwners.Count > 0 || agent3.zombified)
											{
												agent3.agentInteractions.Attack(agent3, agent.agentInteractions.interactor, agent2, false);
												agent.agentInteractions.interactor.mainGUI.invInterface.HideTarget();
											}
											else
											{
												agent3.SayDialogue("WontAttack");
											}
										}
									}
								}
								return true;
							}
							return false;
						}
					}
				}
				else if (otherObject.CompareTag("ObjectReal"))
				{
					ObjectReal objectReal = (ObjectReal)otherObject;
					bool flag = false;
					if (agent.commander != null && agent.relationships.GetRelCode(agent.commander) == relStatus.Submissive)
					{
						flag = true;
					}
					if (agent.gc.lockdown && agent.gc.tileInfo.GetTileData(objectReal.curPosition).lockdownZone != agent.curTileData.lockdownZone)
					{
						return false;
					}
					if (objectReal.rogueVisionInvisible)
					{
						return false;
					}
					if (agent.commander.target.targetType == "LockpickDoor")
					{
						bool flag2 = false;
						bool flag3 = false;
						if (objectReal.objectName == "Window")
						{
							flag2 = true;
							flag3 = true;
						}
						else if (objectReal.objectName == "Door")
						{
							Door door = (Door)objectReal;
							if (door.locked)
							{
								flag2 = true;
							}
						}
						if (!flag2)
						{
							return false;
						}
						if ((agent.ownerID != objectReal.owner || agent.startingChunk != objectReal.startingChunk || agent.ownerID == 0 || flag) && (objectReal.prisonObject == 0 || objectReal.onPrisonEdge || flag3) && !objectReal.destroyed && !objectReal.destroying && objectReal.fire == null)
						{
							if (combineType == "Combine")
							{
								agent.agentInteractions.LockpickDoor(agent, agent.commander, objectReal);
								agent.agentInteractions.interactor.mainGUI.invInterface.HideTarget();
							}
							return true;
						}
						return false;
					}
					else if (agent.commander.target.targetType == "HackSomething")
					{
						if ((agent.ownerID != objectReal.owner || agent.startingChunk != objectReal.startingChunk || agent.ownerID == 0 || flag) && objectReal.hackable && objectReal.functional && !objectReal.destroyed && !objectReal.destroying && objectReal.fire == null && !objectReal.someoneInteracting)
						{
							if (combineType == "Combine")
							{
								agent.agentInteractions.HackSomething(agent, agent.commander, objectReal);
								agent.agentInteractions.interactor.mainGUI.invInterface.HideTarget();
							}
							return true;
						}
						return false;
					}
					else
					{
						if ((agent.ownerID != objectReal.owner || agent.startingChunk != objectReal.startingChunk || agent.ownerID == 0 || flag) && (objectReal.prisonObject == 0 || objectReal.onPrisonEdge) && !objectReal.destroyed && !objectReal.destroying && objectReal.fire == null && !objectReal.notRealObject && !objectReal.OnFloor && objectReal.mouseable && !objectReal.cantBeDestroyed && !objectReal.cantMakeFollowersAttack && !objectReal.meleeCanPass)
						{
							if (combineType == "Combine")
							{
								if (agent.gc.serverPlayer && objectReal.objectAgent == null)
								{
									objectReal.SpawnObjectAgent();
								}
								for (int j = 0; j < agent.gc.agentList.Count; j++)
								{
									Agent agent4 = agent.gc.agentList[j];
									if (((agent4.employer != null && agent4.employer == agent.agentInteractions.interactor && agent4.CanCommandAttack(agent4, agent4.employer) && agent4.CanUnderstandEachOther(agent4.employer, false, false)) || (agent4.commander != null && agent4.commander == agent.agentInteractions.interactor && agent4.CanCommandAttack(agent4, agent4.commander) && agent4.CanUnderstandEachOther(agent4.commander, false, false))) && (agent.agentInteractions.allAttack || agent4 == agent))
									{
										agent4.agentInteractions.Attack(agent4, agent.agentInteractions.interactor, objectReal, false);
										agent.agentInteractions.interactor.mainGUI.invInterface.HideTarget();
									}
								}
							}
							return true;
						}
						return false;
					}
				}
			}
		}
		else
		{
			ObjectReal objectReal2 = (ObjectReal)playfieldObject;
			if (objectReal2.commander != null && objectReal2.commander.target.targetType == "MakeOffering" && otherObject != null)
			{
				if (objectReal2.gc.splitScreen)
				{
					float num4 = Vector2.Distance(objectReal2.commander.curPosition, otherObject.curPosition);
					if (num4 > 15f)
					{
						return false;
					}
				}
				if (otherObject.CompareTag("Agent"))
				{
					Agent agent5 = (Agent)otherObject;
					if (agent5.dead && !agent5.resurrect && agent5.curChunk == objectReal2.startingChunk && agent5.gc.tileInfo.IsIndoors(agent5.tr.position))
					{
						if (combineType == "Combine")
						{
							Altar altar = (Altar)objectReal2;
							altar.ChoseOffering(objectReal2.commander, agent5);
							objectReal2.commander.mainGUI.invInterface.HideTarget();
						}
						return true;
					}
					return false;
				}
			}
		}
		return false;
	}
}
