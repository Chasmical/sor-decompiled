using System;
using UnityEngine.Networking;

public class Chair : ObjectReal
{
	public Agent sitterAgent;

	public bool hasSitterAgent;

	public void SetVars()
	{
		base.NetworknoLight = true;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.bulletsCanPass = true;
		base.Networkinteractable = false;
		base.NetworkdamageThreshold = 30;
		this.pickUppable = true;
		this.customShadow = true;
		this.hasUpdate = true;
		this.breakForAthleteQuest = true;
		this.noInterest = false;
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
			base.NetworkdamageThreshold = 5;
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
			}
			else
			{
				this.sitterAgent.SetDefaultGoal("Guard");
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
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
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

	public override void ObjectUpdate()
	{
		if (this.hasSitterAgent)
		{
			if (this.sitterAgent.objectMultExtra.sittingDir != 0)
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
