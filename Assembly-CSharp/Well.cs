using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Well : ObjectReal
{
	public Hole hole;

	public List<Agent> tossedAgents = new List<Agent>();

	public void SetVars()
	{
		base.Networkinteractable = true;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = false;
		this.customShadow = true;
		base.NetworkfireProof = true;
		this.customShadow = true;
		base.SetSDangerousToWalk(true);
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.hole = null;
		this.tossedAgents = new List<Agent>();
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
		this.objectCollider.offset = new Vector2(0f, -0.06f);
		this.objectCollider.size = new Vector2(0.8f, 0.48f);
		this.objectHitbox.size = new Vector2(0.72f, 0.56f);
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (this.gc.objectRealList[i].objectName == "Well" && this.gc.objectRealList[i] != this)
				{
					base.RemoveMe();
					break;
				}
			}
		}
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
		this.buttons.Add("TossCoin2");
		this.buttonPrices.Add(30);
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
			if (buttonText == "TossCoin2")
			{
				if (base.moneySuccess(buttonPrice))
				{
					this.tossedAgents.Add(this.interactingAgent);
					this.interactingAgent.statusEffects.AddStatusEffect("FeelingLucky");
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
		Vector3 position = this.tr.position;
		position = new Vector3(this.tr.position.x, this.tr.position.y - 0.24f, this.tr.position.z);
		this.hole = this.gc.spawnerMain.SpawnHole(this, position, new Vector3(1.5f, 1.5f, 1f), Quaternion.identity, false, true);
		this.hole.ObjectHoleAppear("Well");
		if (this.lastHitByAgent != null && this.lastHitByAgent.isPlayer != 0)
		{
			this.lastHitByAgent.statusEffects.AddStatusEffect("FeelingUnlucky");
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
