using System;
using Pathfinding;
using UnityEngine;

public class NoiseSeeker : MonoBehaviour
{
	private Seeker seeker;

	private Path path;

	private Noise noise;

	private Agent agent;

	private void Awake()
	{
		this.seeker = base.GetComponent<Seeker>();
		this.agent = base.transform.parent.GetComponent<Agent>();
	}

	public void Seek(Noise myNoise)
	{
		this.noise = myNoise;
		this.seeker.StartPath(base.transform.position, this.noise.tr.position, new OnPathDelegate(this.OnPathComplete));
	}

	public void OnPathComplete(Path p)
	{
		if (!p.error)
		{
			this.noise.numPathsMade++;
			this.noise.agentsHeard.Add(this.agent);
			this.noise.timeLeft = 1.1f;
		}
		else
		{
			this.noise.numPathsMade++;
		}
		if (this.noise.numPathsMade == this.noise.numAgentsHeard)
		{
			this.noise.state = 0;
		}
	}
}
