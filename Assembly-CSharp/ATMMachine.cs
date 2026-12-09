using System;
using UnityEngine.Networking;

public class ATMMachine : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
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

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			base.DestroyLightReal();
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
			bool flag = false;
			if (this.interactingAgent.statusEffects.hasStatusEffect("InDebt") || this.interactingAgent.statusEffects.hasStatusEffect("InDebt2") || this.interactingAgent.statusEffects.hasStatusEffect("InDebt3"))
			{
				this.buttons.Add("PayBackDebt");
				this.buttonPrices.Add(this.interactingAgent.CalculateDebt());
				flag = true;
			}
			if (this.interactingAgent.bigQuest == "Hobo")
			{
				this.buttons.Add("PutMoneyTowardHome");
				this.buttonPrices.Add(base.determineMoneyCost("PutMoneyTowardHome"));
				flag = true;
			}
			if (!flag)
			{
				this.interactingAgent.SayDialogue("NoReasonToUse");
			}
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "PayBackDebt")
			{
				this.PayBackDebt();
				base.StopInteraction();
				return;
			}
			if (buttonText == "FundResearch")
			{
				this.FundResearch();
				base.StopInteraction();
				return;
			}
			if (buttonText == "PutMoneyTowardHome")
			{
				this.PutMoneyTowardHome();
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
			if (!(myAction == "PayBackDebt2"))
			{
				if (!(myAction == "FundResearch2"))
				{
					if (myAction == "PutMoneyTowardHome2")
					{
						this.PutMoneyTowardHome2();
					}
				}
				else
				{
					this.FundResearch2();
				}
			}
			else
			{
				this.PayBackDebt2();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void PayBackDebt()
	{
		if (!base.moneySuccess(this.interactingAgent.CalculateDebt()))
		{
			base.StopInteraction();
		}
		else
		{
			this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt");
			this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt2");
			this.interactingAgent.statusEffects.RemoveStatusEffect("InDebt3");
			this.gc.sessionData.debtAmount[this.interactingAgent.isPlayer - 1] = 0;
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.PayBackDebt2();
		}
	}

	public void PayBackDebt2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			if (this.interactingAgent.gangStalking > 0)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].gang == this.interactingAgent.gangStalking)
					{
						this.gc.agentList[i].statusEffects.Vanish();
					}
				}
			}
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("PaidDebtSelf");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("PaidDebtSelf");
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PayBackDebt2");
		}
	}

	public void FundResearch()
	{
		if (!base.moneySuccess(base.determineMoneyCost("FundResearch")))
		{
			base.StopInteraction();
		}
		else
		{
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.FundResearch2();
		}
	}

	public void FundResearch2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			this.gc.quests.AddBigQuestPoints(this.interactingAgent, "FundResearch");
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("FundedResearchSelf");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("FundedResearchSelf");
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "FundResearch2");
		}
	}

	public void PutMoneyTowardHome()
	{
		if (this.interactingAgent.objectMultExtraVars.bigQuestObjectCount >= 100)
		{
			this.interactingAgent.SayDialogue("CantPutMoreMoneyTowardHome");
		}
		else if (!base.moneySuccess(base.determineMoneyCost("PutMoneyTowardHome")))
		{
			base.StopInteraction();
		}
		else
		{
			base.PlayAnim("MachineOperate", this.interactingAgent);
			this.PutMoneyTowardHome2();
		}
	}

	public void PutMoneyTowardHome2()
	{
		if (this.interactingAgent.gc.serverPlayer)
		{
			this.gc.quests.AddBigQuestPoints(this.interactingAgent, "PutMoneyTowardHome");
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.SayDialogue("PutMoneyTowardHomeSelf");
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("PutMoneyTowardHomeSelf");
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PutMoneyTowardHome2");
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (damageAmount >= 5f)
		{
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
