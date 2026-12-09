using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class DoorHelper2 : ObjectReal
{
	public Door door;

	public Agent tryToCloseDoorAgent;

	public bool hasTryToCloseDoorAgent;

	public List<Agent> agentsOnDoorHelper = new List<Agent>();

	public void SetVars()
	{
		this.notRealObject = true;
		base.Networkinteractable = false;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.noShadow = true;
		this.dontRecycleOrDestroy = true;
		base.GetComponent<BoxCollider2D>().size = new Vector2(0.64f, 0.64f);
		this.objectSprite.GetComponent<BoxCollider2D>().size = new Vector2(0.4f, 0.52f);
		this.hasLateUpdate = true;
	}

	public override void RevertAllVars()
	{
		this.tryToCloseDoorAgent = null;
		this.hasTryToCloseDoorAgent = false;
		this.agentsOnDoorHelper.Clear();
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

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (other.CompareTag("Agent"))
		{
			Agent component = other.GetComponent<Agent>();
			this.agentsOnDoorHelper.Add(component);
			if (this.door != null && this.door.open && !component.invisible && !component.ghost)
			{
				float num = 0f;
				float num2 = 0f;
				float num3 = 0f;
				if (this.door.direction == "N")
				{
					num2 = 0f;
					num3 = -0.26f;
				}
				else if (this.door.direction == "S")
				{
					num2 = -0.26f;
					num3 = 0.26f;
				}
				else if (this.door.direction == "E")
				{
					num = -0.14f;
				}
				else if (this.door.direction == "W")
				{
					num = 0.14f;
				}
				Vector3 vector = new Vector3(component.tr.position.x + num, component.tr.position.y + num3, component.tr.position.z);
				Vector3 vector2 = new Vector3(this.tr.position.x + num, this.tr.position.y + num2, this.tr.position.z);
				TileData tileData = this.gc.tileInfo.GetTileData(vector);
				if ((tileData.owner != this.owner || this.door.wasLocked) && this.gc.serverPlayer)
				{
					this.gc.spawnerMain.SpawnNoise(vector2, 0.2f, null, null, component);
				}
			}
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (other.CompareTag("Agent"))
		{
			Agent component = other.GetComponent<Agent>();
			this.agentsOnDoorHelper.Remove(component);
		}
	}

	private IEnumerator CloseDoorNextFrame()
	{
		yield return new WaitForSeconds(0.05f);
		if (this.tryToCloseDoorAgent != null)
		{
			this.door.doorCooldown = 0.25f;
			this.door.CloseDoor(this.tryToCloseDoorAgent);
			this.tryToCloseDoorAgent = null;
			this.hasTryToCloseDoorAgent = false;
		}
		yield break;
	}

	public override void ObjectLateUpdate()
	{
		if (this.door != null)
		{
			if (this.door.doorCooldown <= 0f)
			{
				for (int i = 0; i < this.agentsOnDoorHelper.Count; i++)
				{
					Agent agent = this.agentsOnDoorHelper[i];
					if (agent != null)
					{
						if (agent.walking)
						{
							this.door.ObjectCollide(agent, false);
							this.hasTryToCloseDoorAgent = false;
						}
						if (this.tryToCloseDoorAgent != null && this.tryToCloseDoorAgent == agent)
						{
							this.tryToCloseDoorAgent = null;
						}
					}
				}
			}
			if (this.hasTryToCloseDoorAgent)
			{
				base.StartCoroutine(this.CloseDoorNextFrame());
			}
			else
			{
				this.tryToCloseDoorAgent = null;
				this.hasTryToCloseDoorAgent = false;
			}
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
