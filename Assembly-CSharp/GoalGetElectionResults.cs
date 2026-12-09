using System;
using UnityEngine;

[Serializable]
public class GoalGetElectionResults : Goal
{
	private Vector2 myPos;

	private float announcingWinnerTime;

	public GoalGetElectionResults()
	{
		this.goalName = "GetElectionResults";
		this.goalCode = goalType.GetElectionResults;
		this.baseGoal = true;
	}

	public override void Activate()
	{
		base.Activate();
		this.baseGoal = true;
		this.agent.SetTraversable("AttackFlee");
		if (this.agent.prisoner == 0 && this.agent.prisonEscape == 0)
		{
			this.myPos = Vector2.zero;
			if (this.agent.agentName == "Mayor")
			{
				this.myPos = this.agent.assignedEventTrigger.tr.position;
			}
			else if (this.agent.agentName == "Clerk")
			{
				this.myPos = this.agent.assignedEventTrigger.tr.position;
			}
			else if (this.agent.guardingMayor)
			{
				this.myPos = this.gc.tileInfo.FindLocationNearLocation(this.agent.assignedEventTrigger.tr.position, this.agent, 0.32f, 0.64f, false, true);
			}
			if (Vector2.Distance(this.agent.tr.position, this.myPos) > 0.2f)
			{
				GoalPathTo goalPathTo = new GoalPathTo();
				goalPathTo.pathToPosition = this.myPos;
				this.brain.AddSubgoal(this, goalPathTo);
			}
		}
		this.agent.needsCurAngle = true;
		this.agent.curAngle = this.agent.tr.eulerAngles.z;
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.agent.pathing == 0)
		{
			if (Vector2.Distance(this.agent.curPosition, this.myPos) <= 1.28f)
			{
				if (this.agent.agentName == "Mayor")
				{
					if (this.agent.assignedEventTrigger.triggerState == "RunningElection")
					{
						this.agent.assignedEventTrigger.NetworktriggerCount = 1;
						this.agent.cantBump = true;
					}
					else if (this.agent.assignedEventTrigger.triggerState == "ElectionDoneMayor")
					{
						this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
						this.agent.NetworkstartingChunk = this.agent.initialStartingChunk;
						this.agent.cantBump = false;
						this.agent.SayDialogue("WonElection");
						for (int i = 0; i < this.agent.gc.agentList.Count; i++)
						{
							Agent agent = this.agent.gc.agentList[i];
							if (agent.defaultGoalCode == goalType.GetElectionResults)
							{
								agent.SetDefaultGoal(agent.previousDefaultGoal);
								agent.NetworkstartingChunk = this.agent.initialStartingChunk;
								agent.modLeashes = 1;
								agent.gang = 0;
								agent.gangMembers.Clear();
								agent.SetRunBackToPosition(true);
								if (this.agent.startingChunkRealDescription == "Mansion" || this.agent.startingChunkRealDescription == "MayorHouse")
								{
									agent.objectMult.NetworkmodProtectsProperty = 2;
									agent.ownerID = 1;
								}
							}
						}
						this.agent.gang = 0;
					}
					else if (this.agent.assignedEventTrigger.triggerState == "ElectionDonePlayer")
					{
						this.agent.SetDefaultGoal("WanderFar");
						this.agent.cantBump = false;
						this.agent.SetFollowing(this.agent.assignedEventTrigger.triggerAgent);
						this.agent.isMayor = false;
						this.agent.SayDialogue("LostElection");
						this.agent.assignedEventTrigger.triggerAgent.skillPoints.AddPoints("WonElectionPoints");
						for (int j = 0; j < this.agent.gc.agentList.Count; j++)
						{
							Agent agent2 = this.agent.gc.agentList[j];
							if (agent2.defaultGoalCode == goalType.GetElectionResults)
							{
								agent2.SetDefaultGoal(agent2.previousDefaultGoal);
								agent2.NetworkstartingChunk = this.agent.initialStartingChunk;
								agent2.modLeashes = 1;
								agent2.gang = 0;
								agent2.gangMembers.Clear();
								agent2.SetRunBackToPosition(true);
								agent2.guardingMayor = false;
								if (this.agent.startingChunkRealDescription == "Mansion" || this.agent.startingChunkRealDescription == "MayorHouse")
								{
									agent2.objectMult.NetworkmodProtectsProperty = 2;
									agent2.ownerID = 1;
								}
							}
						}
						this.agent.gang = 0;
					}
				}
				else if (this.agent.agentName == "Clerk")
				{
					if (this.agent.assignedEventTrigger2.triggerState == "RunningElection")
					{
						this.agent.assignedEventTrigger.NetworktriggerCount = 1;
						this.agent.cantBump = true;
						if (this.agent.assignedEventTrigger2.triggerCount == 1)
						{
							this.agent.assignedEventTrigger2.NetworktriggerCount = 0;
							this.agent.assignedEventTrigger2.NetworktriggerState = "ReadyToAnnounceElectionWinner";
							this.agent.SayDialogue("ReadyToGiveResults");
						}
					}
					else if (this.agent.assignedEventTrigger2.triggerState == "AnnouncingElectionWinner")
					{
						this.announcingWinnerTime += 1f;
						if (this.announcingWinnerTime >= 15f)
						{
							this.announcingWinnerTime = 0f;
							if (this.agent.assignedEventTrigger2.triggerBool)
							{
								this.agent.SayDialogue("PlayerWonElection");
								this.agent.assignedEventTrigger2.NetworktriggerState = "ElectionWinnerAnnouncedPlayer";
								if (this.agent.assignedEventTrigger2.triggerAgent.localPlayer)
								{
									this.gc.unlocks.DoUnlock("WinElection", "Extra");
								}
								else
								{
									this.agent.assignedEventTrigger2.triggerAgent.objectMult.CallRpcUnlock("WinElection", "Extra");
								}
							}
							else
							{
								this.agent.SayDialogue("MayorWonElection");
								this.agent.assignedEventTrigger2.NetworktriggerState = "ElectionWinnerAnnouncedMayor";
							}
						}
					}
					else if (this.agent.assignedEventTrigger2.triggerState == "ElectionWinnerAnnouncedPlayer")
					{
						this.announcingWinnerTime += 1f;
						if (this.announcingWinnerTime >= 15f)
						{
							this.agent.assignedEventTrigger2.NetworktriggerState = "ElectionDonePlayer";
							this.gc.ending.SetMayorTurnover("WonElection");
							this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
						}
					}
					else if (this.agent.assignedEventTrigger2.triggerState == "ElectionWinnerAnnouncedMayor")
					{
						this.announcingWinnerTime += 1f;
						if (this.announcingWinnerTime >= 15f)
						{
							this.agent.assignedEventTrigger2.NetworktriggerState = "ElectionDoneMayor";
							this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
						}
					}
				}
			}
			else
			{
				this.agent.assignedEventTrigger.NetworktriggerCount = 0;
			}
			this.agent.agentActive = false;
			if (this.agent.prisoner == 0 && this.agent.prisonEscape == 0 && this.agent.startingAngle != 90)
			{
				this.agent.movement.RotateToAngleTransform(270f);
			}
		}
		if (this.agent.agentName == "Clerk")
		{
			if (this.agent.assignedEventTrigger2.triggerAgent == null)
			{
				this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
				this.agent.assignedEventTrigger2.NetworktriggerState = string.Empty;
			}
		}
		else if (this.agent.agentName == "Mayor" && this.agent.assignedEventTrigger.triggerAgent == null)
		{
			this.agent.SetDefaultGoal(this.agent.previousDefaultGoal);
			this.agent.NetworkstartingChunk = this.agent.initialStartingChunk;
			this.agent.cantBump = false;
			this.agent.SayDialogue("WonElection");
			for (int k = 0; k < this.agent.gc.agentList.Count; k++)
			{
				Agent agent3 = this.agent.gc.agentList[k];
				if (agent3.defaultGoalCode == goalType.GetElectionResults)
				{
					agent3.SetDefaultGoal(agent3.previousDefaultGoal);
					agent3.NetworkstartingChunk = this.agent.initialStartingChunk;
					agent3.modLeashes = 1;
					agent3.gang = 0;
					agent3.SetRunBackToPosition(true);
				}
			}
			this.agent.gang = 0;
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.needsCurAngle = false;
		this.agent.assignedEventTrigger.NetworktriggerCount = 0;
		this.agent.cantBump = false;
	}
}
