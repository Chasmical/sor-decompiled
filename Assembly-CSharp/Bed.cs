using System;
using UnityEngine;

public class Bed : ObjectReal
{
	public Agent sleeperAgent;

	public bool hasSleeperAgent;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWallsFlipEW = true;
		this.bulletsCanPass = true;
		base.damageThreshold = 30;
		base.noLight = true;
		this.pickUppable = true;
		this.customShadow = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.interactable = false;
		}
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
		this.noInterest = false;
		this.chargeSpecialDestroy = true;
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
		if (!this.gc.streamingWorld)
		{
			Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -2f + (base.transform.position.y + 1.28f) * 100f / 100000f);
			base.transform.position = vector;
			base.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
		}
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
		if (buttonText != null && buttonText == "Sleep")
		{
			this.Sleep();
			return;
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			if (this.gc.serverPlayer && this.sleeperAgent != null)
			{
				this.sleeperAgent.SetDefaultGoal("Guard");
			}
			base.DestroyMe(damagerObject);
		}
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
				return;
			}
		}
		else
		{
			this.tempNoInteractions = false;
			this.tempNoMeleeHits = false;
			this.pickUppable = true;
		}
	}
}
