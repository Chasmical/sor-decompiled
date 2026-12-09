using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class Fountain : ObjectReal
{
	public List<Agent> tossedAgents = new List<Agent>();

	public void SetVars()
	{
		base.Networkinteractable = true;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = false;
		this.customShadow = true;
		this.chestMoneyTier = 1;
		this.chestReal = true;
		base.NetworkfireProof = true;
		this.lightAlpha = 64;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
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
		this.spr.transform.position = new Vector3(this.spr.transform.position.x, this.spr.transform.position.y + 0.24f, this.spr.transform.position.z);
		this.objectCollider.size = new Vector2(1.12f, this.objectCollider.size.y);
		this.objectHitbox.size = new Vector2(0.6f, this.objectHitbox.size.y);
		base.StartCoroutine(this.SetLightExtras());
	}

	private IEnumerator SetLightExtras()
	{
		while (this.lightReal == null)
		{
			yield return null;
		}
		this.lightReal.tr.position = new Vector3(this.lightReal.tr.position.x, this.lightReal.tr.position.y + 0.16f, this.lightReal.tr.position.z);
		yield break;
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
					this.objectInvDatabase.AddItem("Money", 1);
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

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (this.gc.serverPlayer)
		{
			Vector3 position = this.tr.position;
			this.gc.spawnerMain.SpawnExplosion(damagerObject, position, "Water", false, -1, false, base.FindMustSpawnExplosionOnClients(damagerObject));
		}
		base.DestroyMe(damagerObject);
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
