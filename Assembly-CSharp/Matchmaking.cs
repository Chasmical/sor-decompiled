using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking.Match;

public class Matchmaking : MonoBehaviour
{
	private GameController gc;

	private List<MatchInfoSnapshot> matchList = new List<MatchInfoSnapshot>();

	public bool matchCreated;

	public NetworkMatch networkMatch;

	public MatchInfo currentCreatedMatchInfo;

	public bool usingNATTraversal;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.currentCreatedMatchInfo = null;
		this.usingNATTraversal = true;
	}

	private void Start()
	{
		if (!this.usingNATTraversal)
		{
			this.networkMatch = base.gameObject.AddComponent<NetworkMatch>();
		}
	}

	public void StartNewLevel()
	{
		this.gc = GameController.gameController;
	}

	private void Update()
	{
	}
}
