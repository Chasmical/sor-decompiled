using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class AlarmButton : ObjectReal
{
	[SyncVar]
	public bool switchOn;

	[SyncVar]
	public int numSpawns;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 30;
		this.usable = true;
		this.customShadow = true;
		this.animates = true;
		this.pickUppable = false;
		base.Networkhackable = true;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			this.lastHitByAgent = this.interactingAgent;
			if (agent.agentName == "UpperCruster" || !this.hackable)
			{
				this.ToggleSwitch(this.interactingAgent, null);
			}
			else
			{
				base.Say("CantUseAlarmButton");
			}
			base.StopInteraction();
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

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("AllAccessAlarmButton");
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "AllAccessAlarmButton")
			{
				base.Networkhackable = false;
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
			if (myAction == "ToggleSwitch")
			{
				this.ToggleSwitch(this.interactingAgent, null);
			}
		}
		this.noMoreObjectActions = false;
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

	public void DetermineCloserAgent()
	{
		if (this.lastHitByAgent == null)
		{
			float num = 100000f;
			this.lastHitByAgent = this.gc.playerAgent;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				float num2 = Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position);
				if (num2 < num && !this.gc.playerAgentList[i].ghost && !this.gc.playerAgentList[i].dead)
				{
					num = num2;
					this.lastHitByAgent = this.gc.playerAgentList[i];
				}
			}
		}
	}

	public void ToggleSwitch(Agent causerAgent, Agent criminal)
	{
		if (this.gc.serverPlayer)
		{
			if (causerAgent.isPlayer != 0)
			{
				bool flag = false;
				if (causerAgent.isPlayer != 0)
				{
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent = this.gc.agentList[i];
						if (agent.hasEmployer && agent.employer == causerAgent)
						{
							flag = true;
						}
					}
				}
				if (flag)
				{
					base.Say("AlarmAlreadyActive");
					base.StopInteraction();
				}
				else
				{
					this.gc.audioHandler.Play(this, "ClickButton");
					this.SpawnEnforcer(causerAgent, criminal);
					this.NetworknumSpawns = this.numSpawns + 1;
					if (this.numSpawns >= 8)
					{
						this.MakeNonFunctional(causerAgent);
					}
				}
			}
			else if (!this.switchOn)
			{
				if (!this.switchOn)
				{
					base.StartCoroutine(this.SetSwitchOn());
				}
				if (!this.destroyed || this.destroying)
				{
					this.gc.audioHandler.Play(this, "ClickButton");
				}
				if (this.functional)
				{
					this.DetermineCloserAgent();
					this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 0);
					base.StartCoroutine(this.WaitToBecomeActive());
					this.SpawnEnforcer(causerAgent, criminal);
				}
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ToggleSwitch");
		}
	}

	private IEnumerator SetSwitchOn()
	{
		this.NetworkswitchOn = true;
		yield return new WaitForSeconds(0.5f);
		this.NetworkswitchOn = false;
		yield break;
	}

	public void SpawnEnforcer(Agent causerAgent, Agent criminal)
	{
		ObjectReal objectReal = null;
		float num = 99999f;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal2 = this.gc.objectRealList[i];
			if (objectReal2.objectName == "PoliceBox")
			{
				float num2 = Vector2.Distance(objectReal2.tr.position, this.tr.position);
				if (num2 < num)
				{
					num = num2;
					objectReal = objectReal2;
				}
			}
		}
		if (objectReal != null && objectReal.functional)
		{
			PoliceBox policeBox = (PoliceBox)objectReal;
			policeBox.SpawnEnforcer(criminal, causerAgent);
		}
	}

	private IEnumerator WaitToBecomeActive()
	{
		for (;;)
		{
			yield return null;
		}
		yield break;
	}

	public override void NPCUseObject(Agent interactingNPC, PlayfieldObject extraObject)
	{
		base.NPCUseObject(interactingNPC, extraObject);
		if (!this.switchOn)
		{
			this.ToggleSwitch(interactingNPC, (Agent)extraObject);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.SpawnEnforcer(this.lastHitByAgent, this.lastHitByAgent);
			this.DestroyMe(damagerObject);
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkswitchOn
	{
		get
		{
			return this.switchOn;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.switchOn, 1048576U);
		}
	}

	public int NetworknumSpawns
	{
		get
		{
			return this.numSpawns;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.numSpawns, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.switchOn);
			writer.WritePackedUInt32((uint)this.numSpawns);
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
			writer.Write(this.switchOn);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.numSpawns);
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
			this.switchOn = reader.ReadBoolean();
			this.numSpawns = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.switchOn = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.numSpawns = (int)reader.ReadPackedUInt32();
		}
	}
}
