using System;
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
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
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
				Vector2 vector = Vector2.zero;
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
				component.rb.AddForce(vector.normalized * this.beltSpeed);
				component.tempRun = true;
			}
			else if (myObject.CompareTag("Item"))
			{
				Item component2 = myObject.GetComponent<Item>();
				if (this.gc.multiplayerMode && !this.gc.serverPlayer)
				{
					return;
				}
				component2.overHole = true;
				Vector2 vector2 = Vector2.zero;
				new Vector2(0f, 0f);
				string text2 = this.direction;
				if (text2 != null)
				{
					if (!(text2 == "N"))
					{
						if (!(text2 == "S"))
						{
							if (!(text2 == "E"))
							{
								if (text2 == "W")
								{
									vector2 = Vector2.left;
								}
							}
							else
							{
								vector2 = Vector2.right;
							}
						}
						else
						{
							vector2 = Vector2.down;
						}
					}
					else
					{
						vector2 = Vector2.up;
					}
				}
				component2.rb.AddForce(vector2.normalized * this.beltSpeed);
			}
		}
	}

	public void ExitRange(GameObject myObject)
	{
		if (myObject.CompareTag("Agent"))
		{
			Agent component = myObject.GetComponent<Agent>();
			component.SetOverHole(false);
			component.tempRun = false;
		}
		else if (myObject.CompareTag("Item"))
		{
			Item component2 = myObject.GetComponent<Item>();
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
