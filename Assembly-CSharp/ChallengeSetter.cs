using System;

public class ChallengeSetter : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 15;
	}

	protected override void Start()
	{
		base.Start();
		base.MinimapDisplay();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowScrollingMenu("Challenges");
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
