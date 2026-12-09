using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Altar : ObjectReal
{
	[SyncVar]
	public int offeringsMade;

	public int offeringLimit;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 30;
		this.pickUppable = true;
		this.customShadow = true;
		this.offeringLimit = 3;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkofferingsMade = 0;
		base.StopAllCoroutines();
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
		base.MinimapDisplay();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			base.ShowObjectButtons();
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (!this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("MakeOffering");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "MakeOffering")
			{
				if (this.offeringsMade >= this.offeringLimit)
				{
					this.gc.audioHandler.Play(this, "CantDo");
					base.StopInteraction();
				}
				else
				{
					this.interactingAgent.SayDialogue("OfferingMustBeInBuilding");
					this.commander = this.interactingAgent;
					this.interactingAgent.mainGUI.invInterface.ShowTarget(this, "MakeOffering");
					base.StartCoroutine(this.MakingOffer());
				}
				return;
			}
		}
		base.StopInteraction();
	}

	private IEnumerator MakingOffer()
	{
		while (this.commander != null)
		{
			if (!this.commander.interactionHelper.TriggerList.Contains(this.objectSprite.go))
			{
				this.gc.audioHandler.Play(this.mainGUI.agent, "BeginCombine");
				this.commander.mainGUI.invInterface.HideTarget();
			}
			yield return null;
		}
		yield break;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "ChoseOffering"))
			{
				if (myAction == "LightningStrike")
				{
					this.LightningStrike(causerAgent);
				}
			}
			else
			{
				this.ChoseOffering(causerAgent, extraObject);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void ChoseOffering(Agent causerAgent, PlayfieldObject offeredObject)
	{
		if (this.gc.serverPlayer)
		{
			Agent agent = (Agent)offeredObject;
			causerAgent.objectMult.ObjectAction(offeredObject.objectNetID, "LightningStrike");
			this.LightningStrike(agent);
			agent.statusEffects.ChangeHealth(-20f);
			this.NetworkofferingsMade = this.offeringsMade + 1;
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "ChoseOffering", offeredObject.objectNetID);
		}
	}

	public void LightningStrike(PlayfieldObject offeredObject)
	{
		Debug.Log("Lightning Strike");
		this.gc.ScreenShake(0.5f, 40f, offeredObject.tr.position, null);
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	private void UNetVersion()
	{
	}

	public int NetworkofferingsMade
	{
		get
		{
			return this.offeringsMade;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.offeringsMade, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.offeringsMade);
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
			writer.WritePackedUInt32((uint)this.offeringsMade);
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
			this.offeringsMade = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.offeringsMade = (int)reader.ReadPackedUInt32();
		}
	}
}
