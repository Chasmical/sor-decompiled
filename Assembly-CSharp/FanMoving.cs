using System;
using UnityEngine;
using UnityEngine.Networking;

public class FanMoving : ObjectReal
{
	private string movementDirection;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		base.Networkinteractable = false;
		this.hazardType = "NoFlee";
		base.NetworkhazardDamage = 5;
		this.damageOnTouch = true;
		base.NetworkdamageThreshold = 30;
		this.noInterest = true;
		this.movingObject = true;
		this.movementDirection = "S";
		this.hasUpdate = true;
	}

	protected override void Start()
	{
		base.Start();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		this.MyCollision(collidingObject);
	}

	public override void ObjectCollideWall(GameObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideWall(collidingObject, isTrigger);
		this.MyCollision(null);
	}

	public void MyCollision(PlayfieldObject collidingObject)
	{
		bool flag = false;
		if (collidingObject == null)
		{
			flag = true;
		}
		else if (collidingObject.CompareTag("ObjectReal"))
		{
			ObjectReal objectReal = (ObjectReal)collidingObject;
			if (!objectReal.notRealObject && !objectReal.OnFloor)
			{
				flag = true;
			}
		}
		else if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (!agent.objectAgent)
			{
				agent.Damage(this);
				agent.movement.KnockBack(base.gameObject, 50f, this);
			}
		}
		if (flag)
		{
			if (this.movementDirection == "N")
			{
				this.movementDirection = "S";
			}
			else if (this.movementDirection == "S")
			{
				this.movementDirection = "N";
			}
			else if (this.movementDirection == "E")
			{
				this.movementDirection = "W";
			}
			else if (this.movementDirection == "W")
			{
				this.movementDirection = "E";
			}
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

	public override void ObjectUpdate()
	{
		if (this.activeObject)
		{
			Vector2 vector = new Vector2(0f, 0f);
			string text = this.movementDirection;
			if (text != null)
			{
				if (!(text == "N"))
				{
					if (!(text == "S"))
					{
						if (!(text == "E"))
						{
							if (text == "W")
							{
								vector -= Vector2.right;
							}
						}
						else
						{
							vector += Vector2.right;
						}
					}
					else
					{
						vector -= Vector2.up;
					}
				}
				else
				{
					vector += Vector2.up;
				}
			}
			this.tr.Translate(vector * Time.deltaTime * 3f);
			this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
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
