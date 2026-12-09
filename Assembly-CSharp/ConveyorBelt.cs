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

	public List<Agent> removeAgentList = new List<Agent>();

	public List<Item> removeItemList = new List<Item>();

	public Vector2 moveDir;

	public Vector2 myForce;

	public List<MeshRenderer> meshRendererList = new List<MeshRenderer>();

	public List<GameObject> imageList = new List<GameObject>();

	public bool reverseDir;

	public float minX;

	public float maxX;

	public float minY;

	public float maxY;

	public tk2dSpriteCollectionData conveyorBeltSprites;

	public tk2dSpriteCollectionData conveyorBeltMallSprites;

	public float animTimer;

	public int myFrame;

	protected override void Awake()
	{
		base.Awake();
	}

	private void Start()
	{
		this.gc.conveyorBeltList.Add(this);
		this.tileInfo = this.gc.scriptObject.GetComponent<TileInfo>();
		base.NetworkobjectName = "ConveyorBelt";
		this.beltSpeed = 4f;
		tk2dSpriteCollectionData tk2dSpriteCollectionData = this.conveyorBeltSprites;
		if (this.startingChunkRealDescription != "Mall")
		{
			this.ambientAudio = "ConveyorBelt";
			this.specialCaseAmbient = true;
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
		else
		{
			tk2dSpriteCollectionData = this.conveyorBeltMallSprites;
		}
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
						this.reverseDir = true;
					}
				}
				else
				{
					this.moveDir = Vector2.down.normalized;
					this.reverseDir = true;
				}
			}
			else
			{
				this.moveDir = Vector2.up.normalized;
			}
		}
		this.myForce = this.moveDir * this.beltSpeed;
		for (int i = 0; i < this.imageList.Count; i++)
		{
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(0).GetComponent<MeshRenderer>());
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(1).GetComponent<MeshRenderer>());
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(2).GetComponent<MeshRenderer>());
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(3).GetComponent<MeshRenderer>());
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(4).GetComponent<MeshRenderer>());
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(5).GetComponent<MeshRenderer>());
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(6).GetComponent<MeshRenderer>());
			this.meshRendererList.Add(this.imageList[i].transform.GetChild(7).GetComponent<MeshRenderer>());
			if (this.direction == "E" || this.direction == "W")
			{
				this.imageList[i].transform.GetChild(0).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 8);
				this.imageList[i].transform.GetChild(1).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 9);
				this.imageList[i].transform.GetChild(2).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 10);
				this.imageList[i].transform.GetChild(3).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 11);
				this.imageList[i].transform.GetChild(4).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 12);
				this.imageList[i].transform.GetChild(5).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 13);
				this.imageList[i].transform.GetChild(6).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 14);
				this.imageList[i].transform.GetChild(7).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 15);
			}
			else
			{
				this.imageList[i].transform.GetChild(0).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 0);
				this.imageList[i].transform.GetChild(1).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 1);
				this.imageList[i].transform.GetChild(2).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 2);
				this.imageList[i].transform.GetChild(3).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 3);
				this.imageList[i].transform.GetChild(4).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 4);
				this.imageList[i].transform.GetChild(5).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 5);
				this.imageList[i].transform.GetChild(6).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 6);
				this.imageList[i].transform.GetChild(7).GetComponent<tk2dSprite>().SetSprite(tk2dSpriteCollectionData, 7);
			}
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.EnterRange(other.gameObject);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (!this.functional)
		{
			return;
		}
		if (other.CompareTag("Item"))
		{
			this.ItemMove(other.GetComponent<Item>());
		}
		else if (other.CompareTag("Agent"))
		{
			this.AgentMove(other.GetComponent<Agent>());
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
			if (myObject.CompareTag("Item"))
			{
				Item component = myObject.GetComponent<Item>();
				if (this.gc.multiplayerMode && !this.gc.serverPlayer)
				{
					return;
				}
				component.overHole = true;
				this.itemsOnBelt.Add(component);
			}
			else if (myObject.CompareTag("Agent"))
			{
				Agent component2 = myObject.GetComponent<Agent>();
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer && component2.isPlayer != 0 && !component2.localPlayer)
					{
						return;
					}
					if (!this.gc.serverPlayer && !component2.localPlayer)
					{
						return;
					}
				}
				component2.SetOverHole(true);
				this.agentsOnBelt.Add(component2);
			}
		}
	}

	public void ExitRange(GameObject myObject)
	{
		if (myObject.CompareTag("Item"))
		{
			Item component = myObject.GetComponent<Item>();
			this.itemsOnBelt.Remove(component);
			component.overHole = false;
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
			component.rb.AddForce(vector.normalized * this.beltSpeed * 24f);
		}
		else if (myObject.CompareTag("Agent"))
		{
			Agent component2 = myObject.GetComponent<Agent>();
			this.agentsOnBelt.Remove(component2);
			component2.SetOverHole(false);
			component2.SetTempRun(false, 0f);
		}
	}

	public void AgentMove(Agent myAgent)
	{
		myAgent.rb.AddForce(this.myForce);
		myAgent.SetTempRun(true, 0f);
	}

	public void ItemMove(Item myItem)
	{
		myItem.rb.AddForce(this.myForce);
	}

	public void TurnOff()
	{
		base.Networkfunctional = false;
		if (this.danger != null)
		{
			this.danger.DestroyMe(true);
		}
		if (this.noWalkZone != null)
		{
			this.noWalkZone.enabled = false;
		}
	}

	private void FixedUpdate()
	{
		if (!this.functional)
		{
			return;
		}
		this.animTimer += Time.deltaTime;
		if (this.animTimer > 0.05f)
		{
			if (!this.reverseDir)
			{
				for (int i = 0; i < this.imageList.Count; i++)
				{
					switch (this.myFrame)
					{
					case 0:
						this.meshRendererList[i * 8].enabled = true;
						this.meshRendererList[i * 8 + 1].enabled = false;
						this.meshRendererList[i * 8 + 2].enabled = false;
						this.meshRendererList[i * 8 + 3].enabled = false;
						this.meshRendererList[i * 8 + 4].enabled = false;
						this.meshRendererList[i * 8 + 5].enabled = false;
						this.meshRendererList[i * 8 + 6].enabled = false;
						this.meshRendererList[i * 8 + 7].enabled = false;
						break;
					case 1:
						this.meshRendererList[i * 8].enabled = false;
						this.meshRendererList[i * 8 + 1].enabled = true;
						this.meshRendererList[i * 8 + 2].enabled = false;
						this.meshRendererList[i * 8 + 3].enabled = false;
						this.meshRendererList[i * 8 + 4].enabled = false;
						this.meshRendererList[i * 8 + 5].enabled = false;
						this.meshRendererList[i * 8 + 6].enabled = false;
						this.meshRendererList[i * 8 + 7].enabled = false;
						break;
					case 2:
						this.meshRendererList[i * 8].enabled = false;
						this.meshRendererList[i * 8 + 1].enabled = false;
						this.meshRendererList[i * 8 + 2].enabled = true;
						this.meshRendererList[i * 8 + 3].enabled = false;
						this.meshRendererList[i * 8 + 4].enabled = false;
						this.meshRendererList[i * 8 + 5].enabled = false;
						this.meshRendererList[i * 8 + 6].enabled = false;
						this.meshRendererList[i * 8 + 7].enabled = false;
						break;
					case 3:
						this.meshRendererList[i * 8].enabled = false;
						this.meshRendererList[i * 8 + 1].enabled = false;
						this.meshRendererList[i * 8 + 2].enabled = false;
						this.meshRendererList[i * 8 + 3].enabled = true;
						this.meshRendererList[i * 8 + 4].enabled = false;
						this.meshRendererList[i * 8 + 5].enabled = false;
						this.meshRendererList[i * 8 + 6].enabled = false;
						this.meshRendererList[i * 8 + 7].enabled = false;
						break;
					case 4:
						this.meshRendererList[i * 8].enabled = false;
						this.meshRendererList[i * 8 + 1].enabled = false;
						this.meshRendererList[i * 8 + 2].enabled = false;
						this.meshRendererList[i * 8 + 3].enabled = false;
						this.meshRendererList[i * 8 + 4].enabled = true;
						this.meshRendererList[i * 8 + 5].enabled = false;
						this.meshRendererList[i * 8 + 6].enabled = false;
						this.meshRendererList[i * 8 + 7].enabled = false;
						break;
					case 5:
						this.meshRendererList[i * 8].enabled = false;
						this.meshRendererList[i * 8 + 1].enabled = false;
						this.meshRendererList[i * 8 + 2].enabled = false;
						this.meshRendererList[i * 8 + 3].enabled = false;
						this.meshRendererList[i * 8 + 4].enabled = false;
						this.meshRendererList[i * 8 + 5].enabled = true;
						this.meshRendererList[i * 8 + 6].enabled = false;
						this.meshRendererList[i * 8 + 7].enabled = false;
						break;
					case 6:
						this.meshRendererList[i * 8].enabled = false;
						this.meshRendererList[i * 8 + 1].enabled = false;
						this.meshRendererList[i * 8 + 2].enabled = false;
						this.meshRendererList[i * 8 + 3].enabled = false;
						this.meshRendererList[i * 8 + 4].enabled = false;
						this.meshRendererList[i * 8 + 5].enabled = false;
						this.meshRendererList[i * 8 + 6].enabled = true;
						this.meshRendererList[i * 8 + 7].enabled = false;
						break;
					case 7:
						this.meshRendererList[i * 8].enabled = false;
						this.meshRendererList[i * 8 + 1].enabled = false;
						this.meshRendererList[i * 8 + 2].enabled = false;
						this.meshRendererList[i * 8 + 3].enabled = false;
						this.meshRendererList[i * 8 + 4].enabled = false;
						this.meshRendererList[i * 8 + 5].enabled = false;
						this.meshRendererList[i * 8 + 6].enabled = false;
						this.meshRendererList[i * 8 + 7].enabled = true;
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < this.imageList.Count; j++)
				{
					switch (this.myFrame)
					{
					case 0:
						this.meshRendererList[j * 8].enabled = false;
						this.meshRendererList[j * 8 + 1].enabled = false;
						this.meshRendererList[j * 8 + 2].enabled = false;
						this.meshRendererList[j * 8 + 3].enabled = false;
						this.meshRendererList[j * 8 + 4].enabled = false;
						this.meshRendererList[j * 8 + 5].enabled = false;
						this.meshRendererList[j * 8 + 6].enabled = false;
						this.meshRendererList[j * 8 + 7].enabled = true;
						break;
					case 1:
						this.meshRendererList[j * 8].enabled = false;
						this.meshRendererList[j * 8 + 1].enabled = false;
						this.meshRendererList[j * 8 + 2].enabled = false;
						this.meshRendererList[j * 8 + 3].enabled = false;
						this.meshRendererList[j * 8 + 4].enabled = false;
						this.meshRendererList[j * 8 + 5].enabled = false;
						this.meshRendererList[j * 8 + 6].enabled = true;
						this.meshRendererList[j * 8 + 7].enabled = false;
						break;
					case 2:
						this.meshRendererList[j * 8].enabled = false;
						this.meshRendererList[j * 8 + 1].enabled = false;
						this.meshRendererList[j * 8 + 2].enabled = false;
						this.meshRendererList[j * 8 + 3].enabled = false;
						this.meshRendererList[j * 8 + 4].enabled = false;
						this.meshRendererList[j * 8 + 5].enabled = true;
						this.meshRendererList[j * 8 + 6].enabled = false;
						this.meshRendererList[j * 8 + 7].enabled = false;
						break;
					case 3:
						this.meshRendererList[j * 8].enabled = false;
						this.meshRendererList[j * 8 + 1].enabled = false;
						this.meshRendererList[j * 8 + 2].enabled = false;
						this.meshRendererList[j * 8 + 3].enabled = false;
						this.meshRendererList[j * 8 + 4].enabled = true;
						this.meshRendererList[j * 8 + 5].enabled = false;
						this.meshRendererList[j * 8 + 6].enabled = false;
						this.meshRendererList[j * 8 + 7].enabled = false;
						break;
					case 4:
						this.meshRendererList[j * 8].enabled = false;
						this.meshRendererList[j * 8 + 1].enabled = false;
						this.meshRendererList[j * 8 + 2].enabled = false;
						this.meshRendererList[j * 8 + 3].enabled = true;
						this.meshRendererList[j * 8 + 4].enabled = false;
						this.meshRendererList[j * 8 + 5].enabled = false;
						this.meshRendererList[j * 8 + 6].enabled = false;
						this.meshRendererList[j * 8 + 7].enabled = false;
						break;
					case 5:
						this.meshRendererList[j * 8].enabled = false;
						this.meshRendererList[j * 8 + 1].enabled = false;
						this.meshRendererList[j * 8 + 2].enabled = true;
						this.meshRendererList[j * 8 + 3].enabled = false;
						this.meshRendererList[j * 8 + 4].enabled = false;
						this.meshRendererList[j * 8 + 5].enabled = false;
						this.meshRendererList[j * 8 + 6].enabled = false;
						this.meshRendererList[j * 8 + 7].enabled = false;
						break;
					case 6:
						this.meshRendererList[j * 8].enabled = false;
						this.meshRendererList[j * 8 + 1].enabled = true;
						this.meshRendererList[j * 8 + 2].enabled = false;
						this.meshRendererList[j * 8 + 3].enabled = false;
						this.meshRendererList[j * 8 + 4].enabled = false;
						this.meshRendererList[j * 8 + 5].enabled = false;
						this.meshRendererList[j * 8 + 6].enabled = false;
						this.meshRendererList[j * 8 + 7].enabled = false;
						break;
					case 7:
						this.meshRendererList[j * 8].enabled = true;
						this.meshRendererList[j * 8 + 1].enabled = false;
						this.meshRendererList[j * 8 + 2].enabled = false;
						this.meshRendererList[j * 8 + 3].enabled = false;
						this.meshRendererList[j * 8 + 4].enabled = false;
						this.meshRendererList[j * 8 + 5].enabled = false;
						this.meshRendererList[j * 8 + 6].enabled = false;
						this.meshRendererList[j * 8 + 7].enabled = false;
						break;
					}
				}
			}
			if (this.myFrame == 7)
			{
				this.myFrame = 0;
			}
			else
			{
				this.myFrame++;
			}
			this.animTimer = 0f;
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
