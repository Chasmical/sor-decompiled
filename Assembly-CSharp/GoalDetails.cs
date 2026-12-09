using System;
using UnityEngine;

public class GoalDetails : MonoBehaviour
{
	private GameController gc;

	private Agent agent;

	public float goalTimer;

	public float goalTimer2;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.agent = base.GetComponent<Agent>();
	}

	private void Start()
	{
	}

	public void RuckusReal()
	{
		if (this.goalTimer2 <= 0f)
		{
			this.agent.SayDialogue("Ruckus_1");
			Noise noise = this.gc.spawnerMain.SpawnNoise(this.agent.tr.position, 3f, null, null, this.agent);
			noise.distraction = true;
			this.goalTimer2 = 1f;
		}
		if (this.goalTimer <= 0f)
		{
			this.agent.Say(string.Empty);
			bool flag = true;
			if (this.agent.employer != null && (this.agent.relationships.GetRel(this.agent.employer) == "Aligned" || this.agent.relationships.GetRel(this.agent.employer) == "Submissive"))
			{
				flag = false;
			}
			if (flag)
			{
				this.agent.SetEmployer(null);
				this.agent.SetTraversable(string.Empty);
				this.agent.SetFollowing(null);
			}
		}
	}

	public void JokeReal()
	{
		if (this.goalTimer2 <= 0f)
		{
			this.gc.audioHandler.Play(this.agent, "AgentJoke");
			int num = this.gc.Choose<int>(1, 2, new int[] { 3, 4, 5 });
			this.agent.SayDialogue(true, "Joke_" + num);
			this.goalTimer = 2.5f;
			this.goalTimer2 = 9999f;
		}
		if (this.goalTimer <= 0f)
		{
			bool flag = false;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.defaultGoalCode == goalType.ListenToJokeNPC && agent.startingChunk == this.agent.startingChunk && agent.pathing == 0 && agent.isPlayer == 0 && !agent.dizzy && !agent.frozen && agent.brain.active && !agent.statusEffects.hasStatusEffect("HearingBlocked"))
				{
					int num2 = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
					agent.SayDialogue("Laugh_" + num2);
					if (!flag)
					{
						this.gc.audioHandler.Play(agent, "AgentLaugh");
						flag = true;
					}
				}
			}
			this.goalTimer = 9999f;
			this.goalTimer2 = 5f;
		}
	}

	public void UpdateGoalDetails()
	{
		if (this.goalTimer > 0f)
		{
			this.goalTimer -= Time.deltaTime;
		}
		if (this.goalTimer2 > 0f)
		{
			this.goalTimer2 -= Time.deltaTime;
		}
	}
}
