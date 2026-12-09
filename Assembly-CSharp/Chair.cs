using System;

public class Chair : ObjectReal
{
	public Agent sitterAgent;

	public bool hasSitterAgent;

	public void SetVars()
	{
		base.noLight = true;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.bulletsCanPass = true;
		base.interactable = false;
		base.damageThreshold = 30;
		this.pickUppable = true;
		this.customShadow = true;
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
		this.noInterest = false;
		this.chargeSpecialDestroy = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.sitterAgent = null;
		this.hasSitterAgent = false;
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
		if (base.name.Contains("Chair2"))
		{
			base.damageThreshold = 5;
		}
	}

	public void SetSitterAgent(Agent myAgent)
	{
		this.sitterAgent = myAgent;
		this.hasSitterAgent = true;
		this.noInterest = true;
		base.RemoveAgentInterests();
	}

	public override void TossObjectPickUp()
	{
		base.TossObjectPickUp();
		if (this.sitterAgent != null)
		{
			if (this.sitterAgent.sitAndListenToJoke)
			{
				this.sitterAgent.sitAndListenToJoke = false;
				return;
			}
			this.sitterAgent.SetDefaultGoal("Guard");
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
			if (this.gc.serverPlayer && this.sitterAgent != null)
			{
				if (this.sitterAgent.sitAndListenToJoke)
				{
					this.sitterAgent.sitAndListenToJoke = false;
				}
				else
				{
					this.sitterAgent.SetDefaultGoal("Guard");
				}
			}
			base.DestroyMe(damagerObject);
		}
	}

	public override void ObjectUpdate()
	{
		if (!this.hasSitterAgent)
		{
			this.tempNoInteractions = false;
			this.tempNoMeleeHits = false;
			this.pickUppable = true;
			return;
		}
		if (this.sitterAgent.oma.sittingDir != 0)
		{
			this.tempNoInteractions = true;
			this.tempNoMeleeHits = true;
			this.pickUppable = false;
			return;
		}
		this.tempNoInteractions = false;
		this.tempNoMeleeHits = false;
		this.pickUppable = true;
	}
}
