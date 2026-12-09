using System;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Well : ObjectReal
{
	public Hole hole;

	public List<Agent> tossedAgents = new List<Agent>();

	protected override void Awake()
	{
		base.Awake();
		base.Networkinteractable = true;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = false;
		this.customShadow = true;
		base.NetworkfireProof = true;
		this.customShadow = true;
	}

	protected override void Start()
	{
		base.Start();
		this.objectCollider.offset = new Vector2(0f, -0.06f);
		this.objectCollider.size = new Vector2(0.8f, 0.48f);
		this.objectHitbox.size = new Vector2(0.72f, 0.56f);
		Vector3 position = this.tr.position;
		position = new Vector3(this.tr.position.x, this.tr.position.y - 0.24f, this.tr.position.z);
		this.hole = this.gc.spawnerMain.SpawnHole(this, position, new Vector3(1.5f, 1.5f, 1f), Quaternion.identity, false);
		this.hole.spr.SetSprite("WellHole");
		this.hole.smallHole = true;
		this.hole.noWalkZone.size = new Vector2(1.12f, 1.12f);
		this.hole.noWalkZone.GetComponent<MeshRenderer>().enabled = true;
		this.hole.noWalkZone.transform.localPosition = new Vector3(0f, 0f, 1f);
		this.hole.GetComponent<BoxCollider2D>().offset = new Vector2(0f, -0.08f);
		this.hole.GetComponent<BoxCollider2D>().size = new Vector2(0.32f, 0.16f);
		this.hole.gameObject.SetActive(false);
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (this.tossedAgents.Contains(this.interactingAgent))
		{
			this.interactingAgent.SayDialogue("CantTossAnotherCoin");
			this.gc.audioHandler.Play(this, "CantDo");
			base.StopInteraction();
		}
		else
		{
			base.ShowObjectButtons();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("TossCoin");
		this.buttonPrices.Add(1);
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "TossCoin")
			{
				if (base.moneySuccess(buttonPrice))
				{
					Debug.Log("Tossed Coin");
					this.tossedAgents.Add(this.interactingAgent);
				}
				base.StopInteraction();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		this.HoleAppear();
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

	public void HoleAppear()
	{
		if (this.gc.serverPlayer)
		{
			this.hole.gameObject.SetActive(true);
			this.gc.spawnerMain.SpawnDanger(this.hole, "Hole", "HoleSize");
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
