using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemHitboxStay : MonoBehaviour
{
	private GameController gc;

	public Item item;

	public List<GameObject> objectList = new List<GameObject>();

	public Animator animator;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.item = base.transform.parent.GetComponent<Item>();
		this.animator = base.GetComponent<Animator>();
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		if (this.item.isRealItem && !this.item.isFactoryItem && other.CompareTag("AgentSprite") && ((this.item.rb.velocity.magnitude < 4f && this.item.gc.serverPlayer) || !this.item.airborne))
		{
			Agent agent = other.GetComponent<AgentColliderBox>().objectSprite.agent;
			if (this.item.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
			{
				return;
			}
			if (!this.item.gc.serverPlayer && !agent.localPlayer)
			{
				return;
			}
			if ((!(this.item.owner == agent) || this.item.rb.velocity.magnitude <= 1f) && !agent.dead && !agent.ghost && Vector2.Distance(agent.tr.position, base.transform.position) < 0.4f && !this.objectList.Contains(other.gameObject) && !agent.statusEffects.hasTrait("DontTriggerFloorHazards") && !agent.jumped)
			{
				this.objectList.Add(other.gameObject);
				this.item.TouchMe(agent, "AgentSprite");
			}
		}
	}
}
