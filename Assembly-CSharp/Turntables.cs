using System;
using System.Collections.Generic;
using UnityEngine.Networking;

public class Turntables : ObjectReal
{
	private List<Agent> agentsSpun = new List<Agent>();

	protected override void Awake()
	{
		base.Awake();
		base.NetworknoLight = true;
		this.shiftTowardWalls = true;
		base.Networkinteractable = false;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 15;
		this.customShadow = true;
		this.fourDirection = true;
		this.electronic = true;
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
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("PlayBadMusic");
		}
		else if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
		}
		else if (this.agentsSpun.Contains(this.interactingAgent))
		{
			this.interactingAgent.SayDialogue("AlreadySpunRecords");
		}
		else
		{
			this.buttons.Add("SpinRecords");
			this.buttonsExtra.Add(" (" + this.FindSpinRecordsPercentage() + "%)");
		}
	}

	public int FindSpinRecordsPercentage()
	{
		return 50;
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "SpinRecords")
			{
				this.SpinRecords();
				return;
			}
			if (buttonText == "PlayBadMusic")
			{
				this.PlayBadMusic();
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
			if (myAction == "PlayBadMusic")
			{
				this.PlayBadMusic();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void SpinRecords()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
			base.StopInteraction();
		}
		else
		{
			this.agentsSpun.Add(this.interactingAgent);
			if (this.gc.percentChance(this.FindSpinRecordsPercentage()))
			{
				base.StopInteraction();
			}
			else
			{
				base.StopInteraction();
			}
		}
	}

	public void PlayBadMusic()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
		}
		else if (!this.gc.serverPlayer)
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlayBadMusic");
		}
	}

	public bool SpeakersFunctional()
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Speaker")
			{
				Speaker speaker = (Speaker)this.gc.objectRealList[i];
				if (speaker.startingChunk == this.startingChunk && speaker.functional && !speaker.destroyed)
				{
					return true;
				}
			}
		}
		return false;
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
		base.DestroyMe(damagerObject);
		this.CheckMusicOff();
	}

	public void CheckMusicOff()
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.startingChunk == this.startingChunk && !objectReal.destroyed && !objectReal.destroying && objectReal.objectRealRealName == "Speaker")
				{
					objectReal.MakeNonFunctional(null);
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (agent.defaultGoalCode == goalType.Dance && agent.startingChunk == this.startingChunk)
				{
					agent.SetDefaultGoal("WanderFar");
				}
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
