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
