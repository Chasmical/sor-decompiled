using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Counter : ObjectReal
{
	[SyncVar]
	public NetworkInstanceId counterAgentID;

	public void SetVars()
	{
		base.NetworknoLight = true;
		this.mouseable = false;
		this.bulletsCanPass = true;
		this.noInterest = true;
		base.NetworkdamageThreshold = 30;
		this.customShadow = true;
		this.customShadowLate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkcounterAgentID = NetworkInstanceId.Invalid;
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
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		if (this.gc.serverPlayer)
		{
			this.SetCounterSprite();
			base.StartCoroutine(this.FindCounterAgent());
		}
		else
		{
			if (this.startingObjectSprite == string.Empty || this.startingObjectSprite == null)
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
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (Vector2.Distance(this.tr.position, agent.tr.position) < 0.74f && (agent.ownerID > 0 || this.gc.levelType == "Tutorial"))
			{
				this.counterAgent = agent;
				this.NetworkcounterAgentID = agent.GetComponent<NetworkIdentity>().netId;
				if ((agent.agentName == "OfficeDrone" || agent.agentName == "Clerk" || agent.agentName == "Cop") && agent.ownerID > 0)
				{
					agent.SetDefaultGoal("Guard");
				}
				break;
			}
		}
		yield break;
	}

	private IEnumerator WaitForCounterAgentSpawn()
	{
		bool counterAgentSpawned = false;
		do
		{
			GameObject counterAgentGo = ClientScene.FindLocalObject(this.counterAgentID);
			if (counterAgentGo != null)
			{
				this.counterAgent = counterAgentGo.GetComponent<Agent>();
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
			if (Vector2.Distance(this.tr.position, this.counterAgent.tr.position) < 0.84f)
			{
				base.StopInteraction();
				Agent counterAgent = this.counterAgent;
				if (agent.interactionHelper.CanInteractWithAgent(counterAgent))
				{
					agent.interactionHelper.interactionObject = counterAgent.objectSprite.gameObject;
					agent.interactionHelper.interactingFar = true;
					agent.interactionHelper.interactingCounter = true;
					agent.interactionHelper.clientInteracting = true;
					counterAgent.Interact(agent);
				}
			}
			else
			{
				base.StopInteraction();
			}
		}
		else
		{
			base.StopInteraction();
		}
	}

	private IEnumerator SetCounterDelay()
	{
		while (!this.gc.loadLevel.startedSetupMore4)
		{
			yield return null;
		}
		this.SetCounterSprite();
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.BreakOwned();
			}
		}
	}

	public void SetCounterSprite()
	{
		if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterEW");
			this.objectCollider.offset = new Vector2(0f, 0.02f);
			this.objectCollider.size = new Vector2(0.64f, 0.12f);
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNS");
			this.objectCollider.offset = new Vector2(0f, 0f);
			this.objectCollider.size = new Vector2(0.36f, 0.64f);
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNW");
			this.objectCollider.offset = new Vector2(0f, -0.1f);
			this.objectCollider.size = new Vector2(0.36f, 0.36f);
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNE");
			this.objectCollider.offset = new Vector2(0f, -0.1f);
			this.objectCollider.size = new Vector2(0.36f, 0.36f);
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterSW");
			this.objectCollider.offset = new Vector2(0f, 0.12f);
			this.objectCollider.size = new Vector2(0.36f, 0.32f);
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter") && this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterSE");
			this.objectCollider.offset = new Vector2(0f, 0.12f);
			this.objectCollider.size = new Vector2(0.36f, 0.32f);
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterEWEndW");
			this.objectCollider.offset = new Vector2(0f, 0.02f);
			this.objectCollider.size = new Vector2(0.64f, 0.12f);
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x - 0.48f, this.tr.position.y), "Wall"))
			{
				this.tr.position = new Vector3(this.tr.position.x - 0.06f, this.tr.position.y, this.tr.position.z);
				base.SetObjectSprite("CounterEWEndWWall");
				this.objectCollider.offset = new Vector2(0f, 0.02f);
				this.objectCollider.size = new Vector2(0.64f, 0.12f);
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterEWEndE");
			this.objectCollider.offset = new Vector2(0f, 0.02f);
			this.objectCollider.size = new Vector2(0.64f, 0.12f);
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x + 0.48f, this.tr.position.y), "Wall"))
			{
				this.tr.position = new Vector3(this.tr.position.x + 0.06f, this.tr.position.y, this.tr.position.z);
				base.SetObjectSprite("CounterEWEndEWall");
				this.objectCollider.offset = new Vector2(0f, 0.02f);
				this.objectCollider.size = new Vector2(0.64f, 0.12f);
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNSEndS");
			this.objectCollider.offset = new Vector2(0f, 0.12f);
			this.objectCollider.size = new Vector2(0.36f, 0.32f);
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "Wall"))
			{
				base.SetObjectSprite("CounterNSEndSWall");
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.36f, 0.64f);
			}
		}
		else if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Counter"))
		{
			base.SetObjectSprite("CounterNSEndN");
			this.objectCollider.offset = new Vector2(0f, -0.1f);
			this.objectCollider.size = new Vector2(0.36f, 0.36f);
			if (this.gc.tileInfo.IsOverlapping(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "Wall"))
			{
				this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + 0.06f, this.tr.position.z);
				base.SetObjectSprite("CounterNSEndNWall");
				this.objectCollider.offset = new Vector2(0f, 0f);
				this.objectCollider.size = new Vector2(0.36f, 0.64f);
			}
		}
		base.NetworkstartingBoxColliderOffset = this.objectCollider.offset;
		base.NetworkstartingBoxColliderSize = this.objectCollider.size;
	}

	public override void DestroyMe3()
	{
	}

	private void UNetVersion()
	{
	}

	public NetworkInstanceId NetworkcounterAgentID
	{
		get
		{
			return this.counterAgentID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.counterAgentID, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.counterAgentID);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.counterAgentID);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.counterAgentID = reader.ReadNetworkId();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.counterAgentID = reader.ReadNetworkId();
		}
	}
}
