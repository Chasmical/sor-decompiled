using System;
using UnityEngine;
using UnityEngine.Networking;

public class Bed : ObjectReal
{
	public Agent sleeperAgent;

	public bool hasSleeperAgent;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWallsFlipEW = true;
		this.bulletsCanPass = true;
		base.NetworkdamageThreshold = 30;
		base.NetworknoLight = true;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.Networkinteractable = false;
		}
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
		this.noInterest = false;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.sleeperAgent = null;
		this.hasSleeperAgent = false;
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
		Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -2f + (base.transform.position.y + 1.28f) * 100f / 100000f);
		base.transform.position = vector;
		base.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
	}

	public void SetSleeperAgent(Agent myAgent)
	{
		this.sleeperAgent = myAgent;
		this.hasSleeperAgent = true;
		this.noInterest = true;
		base.RemoveAgentInterests();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		this.Sleep();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("Sleep");
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "Sleep")
			{
				this.Sleep();
				return;
			}
		}
		base.StopInteraction();
	}

	public void Sleep()
	{
		this.interactingAgent.SayDialogue("BedWontSleep");
		base.StopInteraction();
	}

	public override void TossObjectPickUp()
	{
		base.TossObjectPickUp();
		if (this.sleeperAgent != null)
		{
			this.sleeperAgent.SetDefaultGoal("Guard");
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

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (this.gc.serverPlayer && this.sleeperAgent != null)
		{
			this.sleeperAgent.SetDefaultGoal("Guard");
		}
		base.DestroyMe(damagerObject);
	}

	public override void ObjectUpdate()
	{
		if (this.hasSleeperAgent)
		{
			if (this.sleeperAgent.sleeping)
			{
				this.tempNoInteractions = true;
				this.tempNoMeleeHits = true;
				this.pickUppable = false;
			}
			else
			{
				this.tempNoInteractions = false;
				this.tempNoMeleeHits = false;
				this.pickUppable = true;
			}
			if (this.notInOriginalLocation)
			{
				this.sleeperAgent.cantSleep = true;
			}
		}
		else
		{
			this.tempNoInteractions = false;
			this.tempNoMeleeHits = false;
			this.pickUppable = true;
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
