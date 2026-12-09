using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Counter : ObjectReal
{
	public bool setFirstSprite;

	public bool changedSprite;

	public string modifiedCounterSprite;

	public NetworkInstanceId counterAgentID
	{
		get
		{
			return this.ora.networkInstanceId1;
		}
		set
		{
			this.ora.NetworknetworkInstanceId1 = value;
		}
	}

	public void SetVars()
	{
		base.noLight = true;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.noInterest = true;
		base.damageThreshold = 30;
		this.customShadow = true;
		this.customShadowLate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.counterAgentID != NetworkInstanceId.Invalid)
		{
			this.counterAgentID = NetworkInstanceId.Invalid;
		}
		this.setFirstSprite = false;
		this.changedSprite = false;
		this.modifiedCounterSprite = "";
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.changedSprite)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		if (this.objectCollider.offset == new Vector2(0f, 0.02f) && this.objectCollider.size == new Vector2(0.64f, 0.12f))
		{
			worldData.stringList[elementPosition] = "Counter";
		}
		else if (this.objectCollider.offset == new Vector2(0f, 0f) && this.objectCollider.size == new Vector2(0.36f, 0.12f))
		{
			worldData.stringList[elementPosition] = "CounterB";
		}
		else if (this.objectCollider.offset == new Vector2(0f, 0f) && this.objectCollider.size == new Vector2(0.36f, 0.64f))
		{
			worldData.stringList[elementPosition] = "CounterC";
		}
		else if (this.objectCollider.offset == new Vector2(0f, -0.1f) && this.objectCollider.size == new Vector2(0.36f, 0.36f))
		{
			worldData.stringList[elementPosition] = "CounterD";
		}
		else if (this.objectCollider.offset == new Vector2(0f, 0.12f) && this.objectCollider.size == new Vector2(0.36f, 0.32f))
		{
			worldData.stringList[elementPosition] = "CounterE";
		}
		else
		{
			worldData.stringList[elementPosition] = "Counter";
		}
		worldData.stringList2[elementPosition] = this.spr.CurrentSprite.name;
		Debug.LogError("SAVE: " + worldData.stringList[elementPosition] + " - " + worldData.stringList2[elementPosition]);
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.modifiedCounterSprite = worldData.stringList2[elementPosition];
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

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		if (this.gc.streamingWorld && this.gc.serverPlayer)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore)
			{
				yield return null;
			}
		}
		if (this.gc.serverPlayer)
		{
			this.SetCounterSprite();
			base.StartCoroutine(this.FindCounterAgent());
		}
		else
		{
			if (base.startingObjectSprite == "" || base.startingObjectSprite == null)
			{
				base.StartCoroutine(this.SetCounterDelay());
			}
			if (this.counterAgentID != NetworkInstanceId.Invalid)
			{
				base.StartCoroutine(this.WaitForCounterAgentSpawn());
			}
		}
		yield break;
	}

	private IEnumerator FindCounterAgent()
	{
		yield return null;
		this.counterAgent = null;
		int i = 0;
		while (i < this.gc.agentList.Count)
		{
			Agent agent = this.gc.agentList[i];
			if (Vector2.Distance(this.tr.position, agent.tr.position) < 0.74f && (agent.ownerID > 0 || this.gc.levelType == "Tutorial"))
			{
				this.counterAgent = agent;
				this.counterAgentID = agent.GetComponent<NetworkIdentity>().netId;
				if ((agent.agentName == "OfficeDrone" || agent.agentName == "Clerk" || agent.agentName == "Cop") && agent.ownerID > 0)
				{
					agent.SetDefaultGoal("Guard");
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		yield break;
	}

	private IEnumerator WaitForCounterAgentSpawn()
	{
		bool counterAgentSpawned = false;
		do
		{
			GameObject gameObject = ClientScene.FindLocalObject(this.counterAgentID);
			if (gameObject != null)
			{
				this.counterAgent = gameObject.GetComponent<Agent>();
				counterAgentSpawned = true;
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (!counterAgentSpawned);
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (this.counterAgent != null)
		{
			if (Vector2.Distance(this.tr.position, this.counterAgent.tr.position) >= 0.84f)
			{
				base.StopInteraction();
				return;
			}
			base.StopInteraction();
			Agent counterAgent = this.counterAgent;
			if (agent.interactionHelper.CanInteractWithAgent(counterAgent))
			{
				agent.interactionHelper.interactionObject = counterAgent.objectSprite.gameObject;
				agent.interactionHelper.interactingFar = true;
				agent.interactionHelper.interactingCounter = true;
				agent.interactionHelper.clientInteracting = true;
				counterAgent.Interact(agent);
				return;
			}
		}
		else
		{
			base.StopInteraction();
		}
	}

	private IEnumerator SetCounterDelay()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore4)
			{
				yield return null;
			}
		}
		this.SetCounterSprite();
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.BreakOwned();
			}
		}
	}

	public void RePoolObject(Vector2 originalOffset, Vector2 originalSize, Vector2 newOffset, Vector2 newSize)
	{
		string text = "Counter";
		string text2 = "Counter";
		if (originalOffset == new Vector2(0f, 0.02f) && originalSize == new Vector2(0.64f, 0.12f))
		{
			text = "Counter";
		}
		else if (originalOffset == new Vector2(0f, 0f) && originalSize == new Vector2(0.36f, 0.12f))
		{
			text = "CounterB";
		}
		else if (originalOffset == new Vector2(0f, 0f) && originalSize == new Vector2(0.36f, 0.64f))
		{
			text = "CounterC";
		}
		else if (originalOffset == new Vector2(0f, -0.1f) && originalSize == new Vector2(0.36f, 0.36f))
		{
			text = "CounterD";
		}
		else if (originalOffset == new Vector2(0f, 0.12f) && originalSize == new Vector2(0.36f, 0.32f))
		{
			text = "CounterE";
		}
		if (newOffset == new Vector2(0f, 0.02f) && newSize == new Vector2(0.64f, 0.12f))
		{
			text2 = "Counter";
		}
		else if (newOffset == new Vector2(0f, 0f) && newSize == new Vector2(0.36f, 0.12f))
		{
			text2 = "CounterB";
		}
		else if (newOffset == new Vector2(0f, 0f) && newSize == new Vector2(0.36f, 0.64f))
		{
			text2 = "CounterC";
		}
		else if (newOffset == new Vector2(0f, -0.1f) && newSize == new Vector2(0.36f, 0.36f))
		{
			text2 = "CounterD";
		}
		else if (newOffset == new Vector2(0f, 0.12f) && newSize == new Vector2(0.36f, 0.32f))
		{
			text2 = "CounterE";
		}
		this.gc.poolsScene.TransferObjectRealPool(this, text, text2);
	}

	public void SetCounterSprite()
	{
		if (this.gc.streamingWorld && this.modifiedCounterSprite != "" && this.modifiedCounterSprite != null)
		{
			base.SetObjectSprite(this.modifiedCounterSprite);
			Debug.LogError("MOD: " + this.modifiedCounterSprite);
		}
		else if (!this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter") && !this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter") && !this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter") && !this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			if (this.spr.CurrentSprite.name == "CounterEW" || this.spr.CurrentSprite.name == "CounterEWEndE" || this.spr.CurrentSprite.name == "CounterEWEndW")
			{
				base.SetObjectSprite("CounterEWEndEW");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0.02f))
					{
						this.objectCollider.offset = new Vector2(0f, 0.02f);
					}
					if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
					{
						this.objectCollider.size = new Vector2(0.64f, 0.12f);
					}
				}
			}
			if (this.spr.CurrentSprite.name == "CounterEWEndEWall" || this.spr.CurrentSprite.name == "CounterEWEndWWall")
			{
				base.SetObjectSprite("CounterEWEndEWWall");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0.02f))
					{
						this.objectCollider.offset = new Vector2(0f, 0.02f);
					}
					if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
					{
						this.objectCollider.size = new Vector2(0.64f, 0.12f);
					}
				}
			}
			else if (this.spr.CurrentSprite.name == "CounterNS" || this.spr.CurrentSprite.name == "CounterNSEndN" || this.spr.CurrentSprite.name == "CounterNSEndS")
			{
				base.SetObjectSprite("CounterNSEndNS");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0f), new Vector2(0.36f, 0.12f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0f))
					{
						this.objectCollider.offset = new Vector2(0f, 0f);
					}
					if (this.objectCollider.size != new Vector2(0.36f, 0.12f))
					{
						this.objectCollider.size = new Vector2(0.36f, 0.12f);
					}
				}
			}
			else if (this.spr.CurrentSprite.name == "CounterNSEndNWall" || this.spr.CurrentSprite.name == "CounterNSEndSWall")
			{
				base.SetObjectSprite("CounterNSEndNSWall");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0f), new Vector2(0.36f, 0.64f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0f))
					{
						this.objectCollider.offset = new Vector2(0f, 0f);
					}
					if (this.objectCollider.size != new Vector2(0.36f, 0.64f))
					{
						this.objectCollider.size = new Vector2(0.36f, 0.64f);
					}
				}
			}
			else
			{
				base.SetObjectSprite("CounterEWEndEW");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0.02f))
					{
						this.objectCollider.offset = new Vector2(0f, 0.02f);
					}
					if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
					{
						this.objectCollider.size = new Vector2(0.64f, 0.12f);
					}
				}
			}
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName(this.spr.CurrentSprite.name + "Shadow"));
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterEW");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0.02f))
				{
					this.objectCollider.offset = new Vector2(0f, 0.02f);
				}
				if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
				{
					this.objectCollider.size = new Vector2(0.64f, 0.12f);
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNS");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0f), new Vector2(0.36f, 0.64f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0f))
				{
					this.objectCollider.offset = new Vector2(0f, 0f);
				}
				if (this.objectCollider.size != new Vector2(0.36f, 0.64f))
				{
					this.objectCollider.size = new Vector2(0.36f, 0.64f);
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNW");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, -0.1f), new Vector2(0.36f, 0.36f));
				}
				if (this.objectCollider.offset != new Vector2(0f, -0.1f))
				{
					this.objectCollider.offset = new Vector2(0f, -0.1f);
				}
				if (this.objectCollider.size != new Vector2(0.36f, 0.36f))
				{
					this.objectCollider.size = new Vector2(0.36f, 0.36f);
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNE");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, -0.1f), new Vector2(0.36f, 0.36f));
				}
				if (this.objectCollider.offset != new Vector2(0f, -0.1f))
				{
					this.objectCollider.offset = new Vector2(0f, -0.1f);
				}
				if (this.objectCollider.size != new Vector2(0.36f, 0.36f))
				{
					this.objectCollider.size = new Vector2(0.36f, 0.36f);
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterSW");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.12f), new Vector2(0.36f, 0.32f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0.12f))
				{
					this.objectCollider.offset = new Vector2(0f, 0.12f);
				}
				if (this.objectCollider.size != new Vector2(0.36f, 0.32f))
				{
					this.objectCollider.size = new Vector2(0.36f, 0.32f);
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterSE");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.12f), new Vector2(0.36f, 0.32f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0.12f))
				{
					this.objectCollider.offset = new Vector2(0f, 0.12f);
				}
				if (this.objectCollider.size != new Vector2(0.36f, 0.32f))
				{
					this.objectCollider.size = new Vector2(0.36f, 0.32f);
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterEWEndW");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0.02f))
				{
					this.objectCollider.offset = new Vector2(0f, 0.02f);
				}
				if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
				{
					this.objectCollider.size = new Vector2(0.64f, 0.12f);
				}
			}
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x - 0.48f, this.tr.position.y), "Wall"))
			{
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					this.tr.position = new Vector3(this.tr.position.x - 0.06f, this.tr.position.y, this.tr.position.z);
				}
				base.SetObjectSprite("CounterEWEndWWall");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0.02f))
					{
						this.objectCollider.offset = new Vector2(0f, 0.02f);
					}
					if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
					{
						this.objectCollider.size = new Vector2(0.64f, 0.12f);
					}
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterEWEndE");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0.02f))
				{
					this.objectCollider.offset = new Vector2(0f, 0.02f);
				}
				if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
				{
					this.objectCollider.size = new Vector2(0.64f, 0.12f);
				}
			}
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x + 0.48f, this.tr.position.y), "Wall"))
			{
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					this.tr.position = new Vector3(this.tr.position.x + 0.06f, this.tr.position.y, this.tr.position.z);
				}
				base.SetObjectSprite("CounterEWEndEWall");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.02f), new Vector2(0.64f, 0.12f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0.02f))
					{
						this.objectCollider.offset = new Vector2(0f, 0.02f);
					}
					if (this.objectCollider.size != new Vector2(0.64f, 0.12f))
					{
						this.objectCollider.size = new Vector2(0.64f, 0.12f);
					}
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNSEndS");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0.12f), new Vector2(0.36f, 0.32f));
				}
				if (this.objectCollider.offset != new Vector2(0f, 0.12f))
				{
					this.objectCollider.offset = new Vector2(0f, 0.12f);
				}
				if (this.objectCollider.size != new Vector2(0.36f, 0.32f))
				{
					this.objectCollider.size = new Vector2(0.36f, 0.32f);
				}
			}
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "Wall"))
			{
				base.SetObjectSprite("CounterNSEndSWall");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0f), new Vector2(0.36f, 0.64f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0f))
					{
						this.objectCollider.offset = new Vector2(0f, 0f);
					}
					if (this.objectCollider.size != new Vector2(0.36f, 0.64f))
					{
						this.objectCollider.size = new Vector2(0.36f, 0.64f);
					}
				}
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNSEndN");
			if (!this.gc.streamingWorld || this.setFirstSprite)
			{
				if (this.gc.streamingWorld)
				{
					this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, -0.1f), new Vector2(0.36f, 0.36f));
				}
				if (this.objectCollider.offset != new Vector2(0f, -0.1f))
				{
					this.objectCollider.offset = new Vector2(0f, -0.1f);
				}
				if (this.objectCollider.size != new Vector2(0.36f, 0.36f))
				{
					this.objectCollider.size = new Vector2(0.36f, 0.36f);
				}
			}
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "Wall"))
			{
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + 0.06f, this.tr.position.z);
				}
				base.SetObjectSprite("CounterNSEndNWall");
				if (!this.gc.streamingWorld || this.setFirstSprite)
				{
					if (this.gc.streamingWorld)
					{
						this.RePoolObject(this.objectCollider.offset, this.objectCollider.size, new Vector2(0f, 0f), new Vector2(0.36f, 0.64f));
					}
					if (this.objectCollider.offset != new Vector2(0f, 0f))
					{
						this.objectCollider.offset = new Vector2(0f, 0f);
					}
					if (this.objectCollider.size != new Vector2(0.36f, 0.64f))
					{
						this.objectCollider.size = new Vector2(0.36f, 0.64f);
					}
				}
			}
		}
		if (this.setFirstSprite || (!this.gc.serverPlayer && this.gc.loadComplete) || this.modifiedCounterSprite != "" || this.modifiedCounterSprite != null)
		{
			if (this.objectShadow != null)
			{
				this.objectShadow.SetSprite(this.spr.GetSpriteIdByName(this.spr.CurrentSprite.name));
			}
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName(this.spr.CurrentSprite.name + "Shadow"));
			}
		}
		this.setFirstSprite = true;
		base.startingBoxColliderOffset = this.objectCollider.offset;
		base.startingBoxColliderSize = this.objectCollider.size;
		this.graphUpdateScene.Apply();
	}

	public override void DestroyMe3()
	{
		base.StartCoroutine(this.SetCounterSpritesAfterDestroy());
	}

	private IEnumerator SetCounterSpritesAfterDestroy()
	{
		yield return null;
		GameObject gameObject = this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter");
		if (gameObject)
		{
			gameObject.GetComponent<Counter>().changedSprite = true;
			gameObject.GetComponent<Counter>().SetCounterSprite();
		}
		gameObject = this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter");
		if (gameObject)
		{
			gameObject.GetComponent<Counter>().changedSprite = true;
			gameObject.GetComponent<Counter>().SetCounterSprite();
		}
		gameObject = this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter");
		if (gameObject)
		{
			gameObject.GetComponent<Counter>().changedSprite = true;
			gameObject.GetComponent<Counter>().SetCounterSprite();
		}
		gameObject = this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter");
		if (gameObject)
		{
			gameObject.GetComponent<Counter>().changedSprite = true;
			gameObject.GetComponent<Counter>().SetCounterSprite();
		}
		yield break;
	}
}
