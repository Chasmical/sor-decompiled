using System;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class TrapDoor : ObjectReal
{
	public Hole hole;

	public bool opened;

	public float openTime;

	public SwitchFloor switchFloor;

	public void SetVars()
	{
		this.OnFloor = true;
		base.Networkinteractable = false;
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.noInterest = true;
		this.mouseable = false;
		base.NetworkdamageAccumulates = false;
		this.noShadow = true;
		base.Networkhackable = true;
		base.NetworkfireProof = true;
		this.colliderSize = "Huge";
		base.NetworknoLight = true;
		this.needsObjectCollideStay = true;
		this.hasUpdate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.hole = null;
		this.opened = false;
		this.openTime = 0f;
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
		Vector3 position = this.tr.position;
		position = new Vector3(this.tr.position.x, this.tr.position.y - 0.24f, this.tr.position.z);
		this.hole = this.gc.spawnerMain.SpawnHole(this, position, new Vector3(1.5f, 1.5f, 1f), Quaternion.identity, false, false);
		this.hole.noWalkZone.size = new Vector2(1.12f, 1.12f);
		this.hole.noWalkZone.GetComponent<MeshRenderer>().enabled = true;
		this.hole.noWalkZone.transform.localPosition = new Vector3(0f, 0f, 1f);
		this.hole.gameObject.SetActive(false);
		this.hole.trapDoor = this;
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.OpenTrapDoor(false, true, true);
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
		}
	}

	public override void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			agent.overHole = true;
		}
	}

	public override void ObjectExit(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (!agent.fellInHole)
			{
				agent.SetOverHole(false);
			}
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("OpenTrapDoor");
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "OpenTrapDoor")
			{
				this.OpenTrapDoor(false, false, true);
				base.StopInteraction();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "OpenTrapDoor")
			{
				if (extraString == "DoOnClients")
				{
					this.OpenTrapDoor(true, false, false);
				}
				else
				{
					this.OpenTrapDoor(false, false, false);
				}
			}
		}
		this.noMoreObjectActions = false;
	}

	public new void ChangePathing()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.gc.agentList[i].pathing == 1)
			{
				this.gc.agentList[i].pathfindingAI.rePath = true;
			}
		}
	}

	public void OpenTrapDoor(bool doOnClients, bool justTriggered, bool canSendCmd)
	{
		if (!this.opened && (this.gc.serverPlayer || doOnClients || justTriggered))
		{
			this.openTime = 0f;
			this.opened = true;
			base.Networkhackable = false;
			this.hole.gameObject.SetActive(true);
			this.gc.spawnerMain.SpawnDanger(this.hole, "Hole", "HoleSize");
			this.gc.audioHandler.Play(this, "TrapDoorClose");
			try
			{
				GameObject gameObject = this.gc.spawnerMain.SpawnParticleEffect("WallDestroyed", base.transform.position, 0f);
				gameObject.transform.localScale = new Vector3(5f, 5f, 5f);
			}
			catch
			{
				Debug.LogError("OpenTrapDoor ParticleEffect Error: " + this);
			}
			this.hole.danger.playfieldObject = this.hole;
			this.hole.danger.dangerType = "Hole";
			this.hole.danger.dangerTypeCode = dangerStatus.Hole;
			this.hole.danger.dangerSize = "HoleSize";
			this.hole.danger.dangerSizeCode = dangerSizeType.HoleSize;
			this.hole.noWalkZone.GetComponent<GraphUpdateScene>().setTag = 1;
			this.hole.noWalkZone.GetComponent<GraphUpdateScene>().Apply();
			this.hole.StartCoroutine(this.hole.HoleJustOpened());
			this.graphUpdateScene.Apply();
			this.ChangePathing();
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenTrapDoor", "DoOnClients");
			}
			else if (canSendCmd)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenTrapDoor");
			}
		}
	}

	public void CloseTrapDoor()
	{
		this.opened = false;
		base.Networkhackable = true;
		this.hole.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
		this.hole.danger.GetComponent<GraphUpdateScene>().Apply();
		this.gc.tileInfo.RefreshPenalties(this.hole.danger.tr.position);
		this.hole.danger.DestroyMe(false);
		this.hole.gameObject.SetActive(false);
		this.gc.audioHandler.Play(this, "OperateTrapDoor");
		this.hole.noWalkZone.GetComponent<GraphUpdateScene>().setTag = 0;
		this.hole.noWalkZone.GetComponent<GraphUpdateScene>().Apply();
		this.graphUpdateScene.Apply();
		this.ChangePathing();
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
	}

	public override void ObjectUpdate()
	{
		if (this.opened)
		{
			this.openTime += Time.deltaTime;
			if (this.openTime > 2.5f && this.hole.agentsInHole == 0)
			{
				this.CloseTrapDoor();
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
