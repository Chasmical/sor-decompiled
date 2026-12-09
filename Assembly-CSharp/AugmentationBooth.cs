using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AugmentationBooth : ObjectReal
{
	public List<string> potentialTraitList = new List<string>();

	public List<string> finalTraitList = new List<string>();

	public bool collectedPart
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 30;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.vendingMachine = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.collectedPart)
		{
			this.collectedPart = false;
		}
		this.potentialTraitList.Clear();
		this.finalTraitList.Clear();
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
		base.AddExtraColliderWallS();
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			base.DestroyLightReal();
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBrokenShowButtons())
		{
			if (this.interactingAgent.mechFilled)
			{
				this.interactingAgent.SayDialogue("CantMechUseAugmentationBooth");
				base.StopInteraction();
				return;
			}
			base.ShowObjectButtons();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			if (this.interactingAgent.possessing)
			{
				this.interactingAgent.SayDialogue("CantAugmentPossessing");
			}
			else
			{
				this.buttons.Add("UpgradeTrait");
				this.buttons.Add("RemoveTrait");
				this.buttons.Add("ChangeTraitRandom");
			}
			base.ShowCollectAlienPartButton();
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
			text.text = "";
			text2.text = "";
			text3.text = "";
			return;
		}
		text.text = this.gc.nameDB.GetName(buttonText, "StatusEffect");
		text2.text = this.gc.nameDB.GetName(buttonText, "Description");
		text3.text = "";
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (!(buttonText == "UpgradeTrait"))
			{
				if (!(buttonText == "RemoveTrait"))
				{
					if (buttonText == "ChangeTraitRandom")
					{
						this.interactingAgent.mainGUI.scrollingMenuPersonalScript.agent = this.interactingAgent;
						if (this.gc.streamingWorld)
						{
							global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
						}
						else
						{
							global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
						}
						this.interactingAgent.mainGUI.scrollingMenuPersonalScript.GetTraitsChangeTraitRandom();
						if (this.interactingAgent.mainGUI.scrollingMenuPersonalScript.customTraitList.Count > 0)
						{
							this.interactingAgent.mainGUI.ShowScrollingMenuPersonal("ChangeTraitRandom", null);
							return;
						}
						this.interactingAgent.SayDialogue("CantChangeTraitRandom");
						base.StopInteraction();
						return;
					}
				}
				else
				{
					this.interactingAgent.mainGUI.scrollingMenuPersonalScript.agent = this.interactingAgent;
					this.interactingAgent.mainGUI.scrollingMenuPersonalScript.GetTraitsRemoveTrait();
					if (this.interactingAgent.mainGUI.scrollingMenuPersonalScript.customTraitList.Count > 0)
					{
						this.interactingAgent.mainGUI.ShowScrollingMenuPersonal("RemoveTrait", null);
						return;
					}
					this.interactingAgent.SayDialogue("CantRemoveTrait");
					base.StopInteraction();
					return;
				}
			}
			else
			{
				this.interactingAgent.mainGUI.scrollingMenuPersonalScript.agent = this.interactingAgent;
				this.interactingAgent.mainGUI.scrollingMenuPersonalScript.GetTraitsUpgradeTrait();
				if (this.interactingAgent.mainGUI.scrollingMenuPersonalScript.customTraitList.Count > 0)
				{
					this.interactingAgent.mainGUI.ShowScrollingMenuPersonal("UpgradeTrait", null);
					return;
				}
				this.interactingAgent.SayDialogue("CantUpgradeTrait");
				base.StopInteraction();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void CollectPart()
	{
		base.CollectPart();
		this.collectedPart = true;
	}

	public override bool CollectedPart()
	{
		return this.collectedPart;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
