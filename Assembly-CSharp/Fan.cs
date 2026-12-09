using System;
using UnityEngine.Networking;

public class Fan : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		base.Networkinteractable = false;
		this.hazardType = "NoFlee";
		base.NetworkhazardDamage = 5;
		this.damageOnTouch = true;
		base.NetworkdamageThreshold = 30;
	}

	protected override void Start()
	{
		base.Start();
		this.gc.spawnerMain.SpawnDanger(this, "Major", "Normal");
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			agent.Damage(this);
			agent.movement.KnockBack(base.gameObject, 50f, this);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
