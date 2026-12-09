using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class ConveyorBelt : PlayfieldObject
{
	public TileInfo tileInfo;

	public PlayfieldObject playfieldObject;

	public int agentsInHole;

	public BoxCollider2D noWalkZone;

	public string direction;

	public float beltSpeed;

	public List<Agent> agentsOnBelt = new List<Agent>();

	public List<Item> itemsOnBelt = new List<Item>();

	public Vector2 moveDir;

	protected override void Awake()
	{
		base.Awake();
	}

	private void Start()
	{
		this.tileInfo = this.gc.GetComponent<TileInfo>();
		base.NetworkobjectName = "ConveyorBelt";
		this.beltSpeed = 4f;
		this.ambientAudio = "ConveyorBelt";
		this.specialCaseAmbient = true;
		base.StartCoroutine(base.WaitToStartAmbientAudio());
		string text = this.direction;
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
							this.moveDir = Vector2.left.normalized;
						}
					}
					else
					{
						this.moveDir = Vector2.right.normalized;
					}
				}
				else
				{
					this.moveDir = Vector2.down.normalized;
				}
			}
			else
			{
				this.moveDir = Vector2.up.normalized;
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (other.CompareTag("Agent"))
		{
			this.AgentMove(other.GetComponent<Agent>());
		}
		else if (other.CompareTag("Item"))
		{
			this.ItemMove(other.GetComponent<Item>());
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		this.ExitRange(other.gameObject);
	}

	public void EnterRange(GameObject myObject)
	{
		if (this.gc.loadComplete)
		{
			if (myObject.CompareTag("Agent"))
			{
				Agent component = myObject.GetComponent<Agent>();
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer && component.isPlayer != 0 && !component.localPlayer)
					{
						return;
					}
					if (!this.gc.serverPlayer && !component.localPlayer)
					{
						return;
					}
				}
				component.SetOverHole(true);
				this.agentsOnBelt.Add(component);
			}
			else if (myObject.CompareTag("Item"))
			{
				Item component2 = myObject.GetComponent<Item>();
				if (this.gc.multiplayerMode && !this.gc.serverPlayer)
				{
					return;
				}
				component2.overHole = true;
				this.itemsOnBelt.Add(component2);
			}
		}
	}

	public void ExitRange(GameObject myObject)
	{
		if (myObject.CompareTag("Agent"))
		{
			Agent component = myObject.GetComponent<Agent>();
			this.agentsOnBelt.Remove(component);
			component.SetOverHole(false);
			component.tempRun = false;
		}
		else if (myObject.CompareTag("Item"))
		{
			Item component2 = myObject.GetComponent<Item>();
			this.itemsOnBelt.Remove(component2);
			component2.overHole = false;
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			Vector2 vector = new Vector2(0f, 0f);
			string text = this.direction;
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
								vector = Vector2.left;
							}
						}
						else
						{
							vector = Vector2.right;
						}
					}
					else
					{
						vector = Vector2.down;
					}
				}
				else
				{
					vector = Vector2.up;
				}
			}
			component2.rb.AddForce(vector.normalized * this.beltSpeed * 24f);
		}
	}

	public void AgentMove(Agent myAgent)
	{
		myAgent.rb.AddForce(this.moveDir * this.beltSpeed);
		myAgent.tempRun = true;
	}

	public void ItemMove(Item myItem)
	{
		myItem.rb.AddForce(this.moveDir * this.beltSpeed);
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
