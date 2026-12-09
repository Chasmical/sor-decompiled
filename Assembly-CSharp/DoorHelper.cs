using System;
using UnityEngine;

public class DoorHelper : ObjectReal
{
	public Door door;

	public void SetVars()
	{
		this.notRealObject = true;
		this.innerHelperObject = true;
		base.interactable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		this.dontRecycleOrDestroy = true;
		BoxCollider2D component = base.GetComponent<BoxCollider2D>();
		BoxCollider2D component2 = this.objectSprite.GetComponent<BoxCollider2D>();
		if (component.size != new Vector2(0.64f, 0.64f))
		{
			component.size = new Vector2(0.64f, 0.64f);
		}
		if (component2.size != Vector2.zero)
		{
			component2.GetComponent<BoxCollider2D>().size = Vector2.zero;
		}
	}

	public override void RevertAllVars()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("Agent"))
		{
			Agent component = other.GetComponent<Agent>();
			if (this.gc.serverPlayer && component.isPlayer == 0 && component.pathing == 1 && component.job == "" && component.canWarn == null && component.mostRecentGoalCode != goalType.Battle && this.door != null && this.door.doorCooldown <= 0f && this.door.open && !component.movement.HasLOSPositionNormal(this.door.tr.position) && this.door.extraVar != 9 && this.door.extraVar != 10 && ((this.door.owner == component.ownerID && this.door.startingChunk == component.startingChunk) || component.mostRecentGoalCode == goalType.Flee || component.mostRecentGoalCode == goalType.WanderInOwnedProperty))
			{
				DoorHelper2 component2 = this.door.doorHelper2.GetComponent<DoorHelper2>();
				if (component2.tryToCloseDoorAgent == null)
				{
					component2.tryToCloseDoorAgent = component;
					component2.hasTryToCloseDoorAgent = true;
				}
			}
		}
	}
}
