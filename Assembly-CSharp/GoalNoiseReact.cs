using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GoalNoiseReact : Goal
{
	public Noise noise;

	public Vector3 noisePosition;

	public int crimeInvestigation;

	public bool onSearch;

	public int numSearches = 3;

	public int waitCyclesThenStop;

	public GoalNoiseReact()
	{
		this.goalName = "NoiseReact";
		this.goalCode = goalType.NoiseReact;
	}

	public override void Activate()
	{
		base.Activate();
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		if (this.noise.type == "Joke")
		{
			flag = true;
			flag7 = true;
			this.noise.playfieldObject.GetComponent<Agent>().statusEffects.jokeAgents.Add(this.agent);
			this.agent.listeningToAgentsJoke = this.noise.playfieldObject.GetComponent<Agent>();
			this.agent.Say("");
		}
		this.agent.SetTraversable("IgnoreFireSpewer");
		this.agent.goBackToPosition = true;
		if (this.agent.job == "")
		{
			if (this.noise.noiseCrimes.Count > 0)
			{
				using (List<NoiseCrime>.Enumerator enumerator = this.noise.noiseCrimes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.victim == this.agent && this.agent.prisoner == 0)
						{
							flag6 = true;
						}
					}
				}
			}
			if (this.noise.type == "DoorHelper" && this.noise.doorHelperAgent == this.agent)
			{
				DoorHelper doorHelper = (DoorHelper)this.noise.playfieldObject;
				GoalPathTo goalPathTo = new GoalPathTo();
				try
				{
					goalPathTo.pathToPosition = doorHelper.door.tr.position;
				}
				catch
				{
					goalPathTo.pathToPosition = this.noise.tr.position;
				}
				this.brain.AddSubgoal(this, goalPathTo);
				GoalPause goalPause = new GoalPause();
				if (flag)
				{
					goalPause.pauseTime = 3f;
				}
				else
				{
					goalPause.pauseTime = 1f;
				}
				this.brain.AddSubgoal(this, goalPause);
				flag2 = true;
				this.agent.answeringDoor = true;
			}
			else if (this.noise.type == "WindowHelper" && this.noise.windowHelperAgent == this.agent)
			{
				GoalPathTo goalPathTo2 = new GoalPathTo();
				Window window = ((WindowHelper)this.noise.playfieldObject).window;
				try
				{
					goalPathTo2.pathToPosition = window.windowHelper.tr.position;
				}
				catch
				{
					goalPathTo2.pathToPosition = this.noise.tr.position;
				}
				this.brain.AddSubgoal(this, goalPathTo2);
				flag3 = true;
			}
			else if (this.noise.type == "Attract")
			{
				TileData tileData = this.gc.tileInfo.GetTileData(this.agent.tr.position);
				TileData tileData2 = this.gc.tileInfo.GetTileData(this.noise.tr.position);
				if ((tileData.chunkID == tileData2.chunkID || tileData2.owner == 0) && tileData.owner == tileData2.owner && Vector2.Distance(this.agent.tr.position, this.noise.playfieldObject.tr.position) > 0.96f)
				{
					GoalPathTo goalPathTo3 = new GoalPathTo();
					goalPathTo3.pathToPosition = this.noise.tr.position;
					this.brain.AddSubgoal(this, goalPathTo3);
				}
			}
		}
		if (!this.agent.movement.HasLOSPosition360(this.noisePosition))
		{
			TileData tileData3 = this.gc.tileInfo.GetTileData(this.noisePosition);
			bool flag8 = false;
			if (tileData3.owner > 0)
			{
				if (tileData3.owner != this.agent.ownerID)
				{
					flag8 = true;
				}
				if (tileData3.owner == this.agent.ownerID && tileData3.chunkID != this.agent.startingChunk)
				{
					flag8 = true;
				}
			}
			if (tileData3.prison > 0)
			{
				if (tileData3.prison != this.agent.prisoner && !tileData3.prisonOpened)
				{
					flag4 = true;
				}
				if (tileData3.prison == this.agent.prisoner && tileData3.chunkID != this.agent.startingChunk && !tileData3.prisonOpened)
				{
					flag4 = true;
				}
			}
			if (this.gc.lockdown && this.gc.tileInfo.DifferentLockdownZones(tileData3, this.agent.curTileData))
			{
				flag4 = true;
			}
			bool flag9 = false;
			if (tileData3.owner > 0 && tileData3.owner == this.agent.ownerID && tileData3.chunkID == this.agent.startingChunk && this.noise.type != "WindowHelper" && !this.agent.haunted)
			{
				flag9 = true;
			}
			if (this.gc.levelFeeling == "HarmAtIntervals" && !this.agent.ghost && !this.gc.tileInfo.IsIndoors(this.noise.tr.position))
			{
				flag5 = true;
			}
			bool flag10 = false;
			if (!flag6 && (this.agent.modVigilant == 1 || this.agent.modVigilant == 3) && this.agent.job == "" && this.agent.prisoner == 0 && !this.agent.arenaBattler && (!flag8 || this.agent.modVigilant == 3) && !flag4 && !flag2 && !flag3 && this.noise.volume != 0f && !flag5 && !tileData3.arenaFloor && !this.agent.haunted)
			{
				flag10 = true;
				GoalCurious goalCurious = new GoalCurious();
				goalCurious.curiousPosition = this.noisePosition;
				this.brain.AddSubgoal(this, goalCurious);
				this.agent.SetRunBackToPosition(true);
				if (this.agent.isPlayer == 0)
				{
					this.agent.SayDialogue("NoiseReact");
				}
				if (this.agent.oma.modProtectsProperty > 0 && flag9)
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Search");
				}
			}
			if (!flag6 && this.agent.modVigilant == 2 && tileData3.owner == this.agent.ownerID && this.agent.job == "" && this.agent.prisoner == 0 && !this.agent.arenaBattler && !flag8 && !flag4 && !flag2 && !flag3 && this.noise.volume != 0f && !flag5 && !tileData3.arenaFloor && !this.agent.haunted)
			{
				flag10 = true;
				GoalCurious goalCurious2 = new GoalCurious();
				goalCurious2.curiousPosition = this.noisePosition;
				this.brain.AddSubgoal(this, goalCurious2);
				this.agent.SetRunBackToPosition(true);
				if (this.agent.isPlayer == 0)
				{
					this.agent.SayDialogue("NoiseReact");
				}
				if (this.agent.oma.modProtectsProperty > 0 && flag9)
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Search");
				}
			}
			if (!flag6 && ((this.noise.volume == 3f && !flag2 && !flag8 && this.gc.levelFeeling != "Lockdown") || flag7) && this.agent.modVigilant != 1 && this.agent.job == "" && this.agent.prisoner == 0 && !this.agent.arenaBattler && (!this.agent.dontLeavePost || flag9) && !flag4 && !flag3 && !flag5 && !tileData3.arenaFloor)
			{
				flag10 = true;
				GoalCurious goalCurious3 = new GoalCurious();
				goalCurious3.curiousPosition = this.noisePosition;
				this.brain.AddSubgoal(this, goalCurious3);
				this.agent.SetRunBackToPosition(true);
				if (this.agent.isPlayer == 0)
				{
					this.agent.SayDialogue("NoiseReact");
				}
				if (this.agent.oma.modProtectsProperty > 0 && flag9)
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Search");
				}
			}
			if (!flag10 && !flag6 && this.noise.volume == 4f && this.agent.job == "" && this.agent.prisoner == 0 && !this.agent.arenaBattler && (!this.agent.dontLeavePost || flag9) && !flag5 && !tileData3.arenaFloor)
			{
				GoalCurious goalCurious4 = new GoalCurious();
				goalCurious4.curiousPosition = this.noisePosition;
				this.brain.AddSubgoal(this, goalCurious4);
				this.agent.SetRunBackToPosition(true);
				if (this.agent.isPlayer == 0)
				{
					this.agent.SayDialogue("NoiseReact");
				}
				if (this.agent.oma.modProtectsProperty > 0 && flag9)
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Search");
				}
			}
			if (!flag10 && this.noise.searchAgentSource != null && this.agent.modToughness > 0 && this.agent.modVigilant > 0 && this.agent.job == "" && this.agent.prisoner == 0 && !flag4 && !flag5 && !tileData3.arenaFloor)
			{
				bool flag11 = false;
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if ((agent.justHitByAgent == this.noise.searchAgentSource || agent.opponent == this.noise.searchAgentSource) && this.agent.relationships.GetRel(agent) == "Aligned")
					{
						flag11 = true;
						break;
					}
				}
				if (flag11)
				{
					GoalCurious goalCurious5 = new GoalCurious();
					goalCurious5.curiousPosition = this.noisePosition;
					this.brain.AddSubgoal(this, goalCurious5);
					this.agent.SetRunBackToPosition(true);
					if (this.agent.isPlayer == 0)
					{
						this.agent.SayDialogue("NoiseReact");
					}
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Search");
				}
			}
			int count = this.noise.noiseCrimes.Count;
			if (this.agent.job != "Follow" && !flag2)
			{
				if (flag3)
				{
					Window window2 = ((WindowHelper)this.noise.playfieldObject).window;
					GoalRotateToPosition goalRotateToPosition = new GoalRotateToPosition();
					try
					{
						goalRotateToPosition.pos = window2.tr.position;
					}
					catch
					{
						goalRotateToPosition.pos = this.noise.tr.position;
					}
					this.brain.AddSubgoal(this, goalRotateToPosition);
				}
				else
				{
					GoalRotateToPosition goalRotateToPosition2 = new GoalRotateToPosition();
					if (this.noise.type == "WindowHelper" && this.noise.outsideWindowNoisePos != Vector3.zero)
					{
						goalRotateToPosition2.pos = this.noise.outsideWindowNoisePos;
					}
					else
					{
						goalRotateToPosition2.pos = this.noisePosition;
					}
					this.brain.AddSubgoal(this, goalRotateToPosition2);
				}
				if (!flag)
				{
					GoalPause goalPause2 = new GoalPause();
					goalPause2.pauseTime = global::UnityEngine.Random.Range(0.5f, 1.5f);
					this.brain.AddSubgoal(this, goalPause2);
				}
				else
				{
					GoalPause goalPause3 = new GoalPause();
					goalPause3.pauseTime = 3f;
					this.brain.AddSubgoal(this, goalPause3);
				}
			}
			if (this.agent.job == "Follow" && this.agent.pathing == 0 && !flag2)
			{
				GoalRotateToPosition goalRotateToPosition3 = new GoalRotateToPosition();
				goalRotateToPosition3.pos = this.noisePosition;
				this.brain.AddSubgoal(this, goalRotateToPosition3);
			}
		}
		else
		{
			int count2 = this.noise.noiseCrimes.Count;
			if (this.agent.job != "Follow" && !flag2)
			{
				if (flag3)
				{
					Window window3 = ((WindowHelper)this.noise.playfieldObject).window;
					GoalRotateToPosition goalRotateToPosition4 = new GoalRotateToPosition();
					try
					{
						goalRotateToPosition4.pos = window3.tr.position;
					}
					catch
					{
						goalRotateToPosition4.pos = this.noise.tr.position;
					}
					this.brain.AddSubgoal(this, goalRotateToPosition4);
				}
				else
				{
					GoalRotateToPosition goalRotateToPosition5 = new GoalRotateToPosition();
					if (this.noise.type == "WindowHelper" && this.noise.outsideWindowNoisePos != Vector3.zero)
					{
						goalRotateToPosition5.pos = this.noise.outsideWindowNoisePos;
					}
					else
					{
						goalRotateToPosition5.pos = this.noisePosition;
					}
					this.brain.AddSubgoal(this, goalRotateToPosition5);
				}
				if (!flag)
				{
					GoalPause goalPause4 = new GoalPause();
					goalPause4.pauseTime = global::UnityEngine.Random.Range(0.5f, 1.5f);
					this.brain.AddSubgoal(this, goalPause4);
				}
				else
				{
					GoalPause goalPause5 = new GoalPause();
					goalPause5.pauseTime = 3f;
					this.brain.AddSubgoal(this, goalPause5);
				}
			}
			if (this.agent.job == "Follow" && this.agent.pathing == 0 && !flag2)
			{
				GoalRotateToPosition goalRotateToPosition6 = new GoalRotateToPosition();
				goalRotateToPosition6.pos = this.noisePosition;
				this.brain.AddSubgoal(this, goalRotateToPosition6);
			}
		}
		if (flag6 && (!this.agent.dontLeavePost || this.noise.volume == 3f || this.noise.volume == 4f) && !flag5 && this.noise.searchAgentSource != null && !this.agent.haunted)
		{
			this.brain.TerminateSubgoalType(this, "Pause");
			this.brain.RemoveSubgoalType(this, "Pause");
			this.agent.SetRunBackToPosition(true);
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "Search");
			this.crimeInvestigation = 1;
			this.agent.investigatingCrime = true;
			this.agent.crimeInvestigationTime = 0f;
			if (this.agent.isPlayer == 0)
			{
				this.agent.SayDialogue("NoiseReact");
			}
		}
	}

	public override void Process()
	{
		base.Process();
		this.brain.ProcessSubgoals(this);
		this.brain.ReactivateIfFailed(this);
		if (this.noise.type != "DoorHelper" && this.noise.type != "WindowHelper" && Vector2.Distance(this.agent.tr.position, this.noisePosition) <= 4f && this.agent.movement.HasLOSPositionNormal(this.noisePosition) && this.noise.type != "Joke")
		{
			this.brain.TerminateSubgoalType(this, "Curious");
			this.brain.RemoveSubgoalType(this, "Curious");
		}
		if (this.agent.modLeashes == 1 && Vector2.Distance(this.agent.tr.position, this.agent.startingPosition) > 20f)
		{
			this.brain.TerminateSubgoalType(this, "Curious");
			this.brain.RemoveSubgoalType(this, "Curious");
		}
		if (this.noise.playfieldObject != null)
		{
			if ((this.noise.playfieldObject.objectName == "Boombox" || this.noise.playfieldObject.objectName == "Jukebox") && !this.agent.walking && !this.agent.killerRobot && !this.agent.copBot && !this.agent.electronic && !this.agent.butlerBot)
			{
				if (this.noise.playfieldObject.functional)
				{
					if (!this.agent.jumped)
					{
						if (!this.agent.dancing)
						{
							this.agent.dancing = true;
						}
						this.agent.movement.RotateToAngleTransform(270f);
					}
				}
				else if (this.agent.dancing)
				{
					this.agent.dancing = false;
				}
			}
			else if (this.agent.dancing)
			{
				this.agent.dancing = false;
			}
		}
		else if (this.agent.dancing)
		{
			this.agent.dancing = false;
		}
		if (this.crimeInvestigation > 0 && this.SubGoals.Count > 0 && this.noise.searchAgentSource != null)
		{
			Relationship relationship = this.agent.relationships.GetRelationship(this.noise.searchAgentSource);
			if (this.crimeInvestigation == 1)
			{
				Vector3 vector = new Vector3(this.noise.tr.position.x, this.noise.tr.position.y, this.noise.tr.position.z);
				GoalPathToLastSawAgent goalPathToLastSawAgent = new GoalPathToLastSawAgent();
				goalPathToLastSawAgent.pathToAgent = this.noise.searchAgentSource;
				this.brain.AddSubgoal(this, goalPathToLastSawAgent);
				GoalRotateToPosition goalRotateToPosition = new GoalRotateToPosition();
				goalRotateToPosition.pos = vector;
				this.brain.AddSubgoal(this, goalRotateToPosition);
				GoalPause goalPause = new GoalPause();
				goalPause.pauseTime = global::UnityEngine.Random.Range(0.5f, 0.8f);
				this.brain.AddSubgoal(this, goalPause);
				relationship.lastSawPosition = vector;
				this.crimeInvestigation = 2;
				this.onSearch = true;
			}
			if (Vector2.Distance(this.agent.tr.position, relationship.lastSawPosition) <= 0.96f && !relationship.HasLOS("360") && this.numSearches > 0)
			{
				if (this.onSearch)
				{
					this.onSearch = false;
				}
				if (this.agent.crimeInvestigationTime > 15f)
				{
					this.numSearches = 0;
				}
				else
				{
					Vector3 vector2 = this.gc.tileInfo.FindWanderLocation(this.agent, false);
					GoalPathToLastSawAgent goalPathToLastSawAgent2 = new GoalPathToLastSawAgent();
					goalPathToLastSawAgent2.pathToAgent = this.noise.searchAgentSource;
					this.brain.AddSubgoal(this, goalPathToLastSawAgent2);
					GoalPause goalPause2 = new GoalPause();
					goalPause2.pauseTime = global::UnityEngine.Random.Range(0.5f, 0.8f);
					this.brain.AddSubgoal(this, goalPause2);
					relationship.lastSawPosition = vector2;
					this.numSearches--;
					this.onSearch = true;
				}
			}
			if (!relationship.HasLOS("360"))
			{
				using (Dictionary<int, Noise>.Enumerator enumerator = this.gc.noiseDic.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<int, Noise> keyValuePair = enumerator.Current;
						Noise value = keyValuePair.Value;
						if (value.state == 0 && value.searchAgentSource == this.noise.searchAgentSource && !value.dontAttract && value.type != "WindowHelper" && value.type != "DoorHelper" && value != this.noise && Vector2.Distance(this.agent.tr.position, value.tr.position) < Mathf.Clamp(value.noiseDistance, 0f, this.agent.hearingRange))
						{
							this.numSearches = 3;
							relationship.lastSawPosition = value.tr.position;
							break;
						}
					}
					goto IL_05B8;
				}
			}
			this.numSearches = 3;
			this.onSearch = false;
		}
		IL_05B8:
		if (this.waitCyclesThenStop >= 2)
		{
			this.noise.agentsHeard.Add(this.agent);
			this.brain.RemoveAllSubgoals(this);
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		}
		if (this.agent.pathing == 2 && this.waitCyclesThenStop < 2)
		{
			this.waitCyclesThenStop++;
		}
	}

	public override void Terminate()
	{
		base.Terminate();
		this.brain.RemoveAllSubgoals(this);
		this.agent.answeringDoor = false;
		if (this.agent.dancing)
		{
			this.agent.dancing = false;
		}
		this.agent.SetTraversable("Normal");
		this.agent.pathfindingAI.DoMustChangeDirection();
	}
}
