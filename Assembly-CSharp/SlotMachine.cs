using System;
using System.Collections;
using UnityEngine;

public class SlotMachine : ObjectReal
{
	private static int numPlays;

	private static int numPlaysPossible;

	public int advantage
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		base.damageThreshold = 30;
		base.hackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		SlotMachine.numPlays = 0;
		SlotMachine.numPlaysPossible = 0;
		if (this.advantage != 0)
		{
			this.advantage = 0;
		}
		base.GetComponent<Animator>().enabled = false;
		this.objectSprite.transform.Find("RealSprite").transform.localPosition = Vector3.zero;
		this.objectSprite.transform.Find("RealSprite").transform.localScale = Vector3.one;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || SlotMachine.numPlays != 0 || this.advantage != 0)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
		}
		else
		{
			base.CheckSaveWorldData();
		}
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.intList[elementPosition] = SlotMachine.numPlays;
		worldData.intList2[elementPosition] = this.advantage;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		SlotMachine.numPlays = worldData.intList[elementPosition];
		this.advantage = worldData.intList2[elementPosition];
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
		SlotMachine.numPlays = 0;
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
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
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless);
		SlotMachine.numPlaysPossible = global::UnityEngine.Random.Range(7, 11);
		yield break;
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
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
		}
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
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (this.advantage == 0)
			{
				this.buttons.Add("IncreaseSlotMachineOdds");
			}
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else
		{
			this.buttons.Add("Play5");
			this.buttonPrices.Add(5);
			this.buttons.Add("Play20");
			this.buttonPrices.Add(20);
			this.buttons.Add("Play50");
			this.buttonPrices.Add(50);
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "Play5")
			{
				this.Gamble(5);
				return;
			}
			if (buttonText == "Play20")
			{
				this.Gamble(20);
				return;
			}
			if (buttonText == "Play50")
			{
				this.Gamble(50);
				return;
			}
			if (buttonText == "IncreaseSlotMachineOdds")
			{
				this.gc.audioHandler.Play(this.interactingAgent, "Success");
				this.IncreaseSlotMachineOdds(this.interactingAgent);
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
			if (!(myAction == "IncreaseSlotMachineOdds"))
			{
				if (!(myAction == "MakeAllMachinesNonFunctional"))
				{
					if (myAction == "IncreaseNumPlays")
					{
						this.IncreaseNumPlays();
					}
				}
				else
				{
					this.MakeAllMachinesNonFunctional();
				}
			}
			else
			{
				this.IncreaseSlotMachineOdds(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void IncreaseSlotMachineOdds(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.advantage = 15;
			if ((!causerAgent.oma.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.hackable = false;
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreaseSlotMachineOdds");
		}
	}

	public void IncreaseNumPlays()
	{
		if (this.gc.serverPlayer)
		{
			SlotMachine.numPlays++;
			if (SlotMachine.numPlays >= SlotMachine.numPlaysPossible && !this.gc.challenges.Contains("NoLimits"))
			{
				this.MakeAllMachinesNonFunctional();
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreaseNumPlays");
		}
	}

	public void MakeAllMachinesNonFunctional()
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "SlotMachine")
				{
					objectReal.MakeNonFunctional(null);
				}
			}
		}
		else
		{
			base.functional = false;
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "MakeAllMachinesNonFunctional");
		}
	}

	public void Gamble(int gambleAmt)
	{
		if (!base.moneySuccess(gambleAmt))
		{
			base.StopInteraction();
		}
		else
		{
			this.IncreaseNumPlays();
			this.objectInvDatabase.money.invItemCount += gambleAmt;
			int num = 48;
			num += this.advantage;
			if (num > 72)
			{
				num = 72;
			}
			num = this.interactingAgent.DetermineLuck(num, "SlotMachine", true);
			bool flag = this.gc.percentChance(num);
			if (flag)
			{
				this.interactingAgent.inventory.AddItem("Money", gambleAmt * 2);
				this.objectInvDatabase.SubtractFromItemCount(this.objectInvDatabase.money, gambleAmt * 2);
				this.interactingAgent.SayDialogue("SlotMachineWon");
				base.PlayAnim("MachineOperate", this.interactingAgent);
				this.gc.audioHandler.Play(this, "Win");
				base.StopInteraction();
			}
			else
			{
				this.interactingAgent.SayDialogue("SlotMachineLost");
				this.gc.audioHandler.Play(this, "Fail");
				base.StopInteraction();
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
		else if (damageAmount >= 5f)
		{
		}
	}
}
