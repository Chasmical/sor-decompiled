using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemHitboxStay : MonoBehaviour
{
	public Item item;

	public List<GameObject> objectList = new List<GameObject>();

	public Animator animator;

	private void Awake()
	{
		this.item = base.transform.parent.GetComponent<Item>();
		this.animator = base.GetComponent<Animator>();
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (this.item.isRealItem && !this.item.isFactoryItem && other.CompareTag("AgentSprite") && ((this.item.rb.velocity.magnitude < 4f && this.item.gc.serverPlayer) || !this.item.airborne))
		{
			Agent component = other.transform.parent.transform.parent.GetComponent<Agent>();
			if (this.item.gc.serverPlayer && component.isPlayer > 0 && !component.localPlayer)
			{
				return;
			}
			if (!this.item.gc.serverPlayer && !component.localPlayer)
			{
				return;
			}
			if ((!(this.item.owner == component) || this.item.rb.velocity.magnitude <= 1f) && !component.dead && !component.ghost && Vector2.Distance(component.tr.position, base.transform.position) < 0.4f && !this.objectList.Contains(other.gameObject) && !component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.jumped)
			{
				this.objectList.Add(other.gameObject);
				this.item.TouchMe(component);
			}
		}
	}
}
