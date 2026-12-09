using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AugmentationBooth : ObjectReal
{
	public List<string> potentialTraitList = new List<string>();

	public List<string> finalTraitList = new List<string>();

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 15;
		this.buttonsHaveTooltips = true;
		this.pickUppable = true;
		this.customShadow = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.potentialTraitList = new List<string>();
		this.finalTraitList = new List<string>();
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
		this.FindAugmentations();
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

	public void FindAugmentations()
	{
		this.potentialTraitList.Add("Likeable");
		this.potentialTraitList.Add("MoreFollowers");
		this.potentialTraitList.Add("GoodTrader");
		this.potentialTraitList.Add("KnockbackLess");
		this.potentialTraitList.Add("MedicalProfessional");
		this.potentialTraitList.Add("IdentifyScience");
		this.potentialTraitList.Add("RegenerateHealthWhenLow");
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			foreach (Trait trait in this.gc.playerAgentList[i].statusEffects.TraitList)
			{
				if (this.potentialTraitList.Contains(trait.traitName))
				{
					this.potentialTraitList.Remove(trait.traitName);
				}
			}
		}
		if (this.potentialTraitList.Count > 0)
		{
			string text = this.potentialTraitList[global::UnityEngine.Random.Range(0, this.potentialTraitList.Count)];
			this.finalTraitList.Add(text);
			this.potentialTraitList.Remove(text);
		}
		if (this.potentialTraitList.Count > 0)
		{
			string text2 = this.potentialTraitList[global::UnityEngine.Random.Range(0, this.potentialTraitList.Count)];
			this.finalTraitList.Add(text2);
			this.potentialTraitList.Remove(text2);
		}
		if (this.potentialTraitList.Count > 0)
		{
			string text3 = this.potentialTraitList[global::UnityEngine.Random.Range(0, this.potentialTraitList.Count)];
			this.finalTraitList.Add(text3);
			this.potentialTraitList.Remove(text3);
		}
		if (this.finalTraitList.Count == 0)
		{
			base.Networkfunctional = false;
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			if (this.interactingAgent.inventory.HasItem("AugmentationCanister"))
			{
				base.ShowObjectButtons();
			}
			else
			{
				this.interactingAgent.SayDialogue("AugmentationBoothNoCanister");
				base.StopInteraction();
			}
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		foreach (string text in this.finalTraitList)
		{
			this.buttons.Add(text);
		}
	}

	public override void EnteredButton(string buttonText)
	{
		base.EnteredButton(buttonText);
		Text text;
		Text text2;
		Text text3;
		if (this.interactingAgent.controllerType == "Keyboard")
		{
			text = this.interactingAgent.mainGUI.invInterface.tooltip.transform.GetChild(0).GetComponent<Text>();
			text2 = this.interactingAgent.mainGUI.invInterface.tooltip.transform.GetChild(1).GetComponent<Text>();
			text3 = this.interactingAgent.mainGUI.invInterface.tooltip.transform.GetChild(2).GetComponent<Text>();
		}
		else
		{
			text = this.interactingAgent.mainGUI.invInterface.tooltipWorldSpace.transform.GetChild(0).GetComponent<Text>();
			text2 = this.interactingAgent.mainGUI.invInterface.tooltipWorldSpace.transform.GetChild(1).GetComponent<Text>();
			text3 = this.interactingAgent.mainGUI.invInterface.tooltipWorldSpace.transform.GetChild(2).GetComponent<Text>();
		}
		if (buttonText == "Done")
		{
			text.text = string.Empty;
			text2.text = string.Empty;
			text3.text = string.Empty;
		}
		else
		{
			text.text = this.gc.nameDB.GetName(buttonText, "StatusEffect");
			text2.text = this.gc.nameDB.GetName(buttonText, "Description");
			text3.text = string.Empty;
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText == "Done")
		{
			base.StopInteraction();
		}
		else
		{
			if (this.interactingAgent.inventory.HasItem("AugmentationCanister"))
			{
				this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("AugmentationCanister"), 1);
				this.interactingAgent.statusEffects.AddTrait(buttonText);
				this.interactingAgent.SayDialogue("AugmentationBoothSuccess");
				this.finalTraitList.Remove(buttonText);
				if (this.finalTraitList.Count == 0)
				{
					base.Networkfunctional = false;
				}
			}
			else
			{
				this.interactingAgent.SayDialogue("AugmentationBoothNoCanister");
			}
			base.StopInteraction();
		}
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
