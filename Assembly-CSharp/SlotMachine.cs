using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class SlotMachine : ObjectReal
{
	private static int numPlays;

	private static int numPlaysPossible;

	[SyncVar]
	private int advantage;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		base.NetworkdamageThreshold = 30;
		base.Networkhackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		SlotMachine.numPlays = 0;
		SlotMachine.numPlaysPossible = 0;
		this.Networkadvantage = 0;
		this.objectSprite.transform.Find("RealSprite").transform.localPosition = Vector3.zero;
		this.objectSprite.transform.Find("RealSprite").transform.localScale = Vector3.one;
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
		while (!this.gc.loadComplete)
		{
			yield return null;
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
		if (!base.isBroken())
		{
			base.HackObject(agent);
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
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (this.advantage == 0)
			{
				this.buttons.Add("IncreaseSlotMachineOdds");
			}
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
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
			this.Networkadvantage = 15;
			if ((!causerAgent.objectMultExtraVars.superSpecialAbility || !(causerAgent.agentName == "Hacker")) && !causerAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				base.Networkhackable = false;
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
			if (SlotMachine.numPlays >= SlotMachine.numPlaysPossible)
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
			base.Networkfunctional = false;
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

	public int Networkadvantage
	{
		get
		{
			return this.advantage;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.advantage, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.advantage);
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
			writer.WritePackedUInt32((uint)this.advantage);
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
			this.advantage = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.advantage = (int)reader.ReadPackedUInt32();
		}
	}
}
