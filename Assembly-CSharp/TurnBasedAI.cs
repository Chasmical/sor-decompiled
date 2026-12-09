using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

[HelpURL("http://arongranberg.com/astar/docs/class_turn_based_a_i.php")]
public class TurnBasedAI : VersionedMonoBehaviour
{
	public int movementPoints = 2;

	public BlockManager blockManager;

	public SingleNodeBlocker blocker;

	public GraphNode targetNode;

	public BlockManager.TraversalProvider traversalProvider;

	private void Start()
	{
		this.blocker.BlockAtCurrentPosition();
	}

	protected override void Awake()
	{
		base.Awake();
		this.traversalProvider = new BlockManager.TraversalProvider(this.blockManager, BlockManager.BlockMode.AllExceptSelector, new List<SingleNodeBlocker> { this.blocker });
	}
}
