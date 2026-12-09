using System;
using System.Collections;

public class FreeItemMachine : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.damageAccumulates = false;
		base.damageThreshold = 100;
		this.cantBeDestroyed = true;
		base.fireProof = true;
		if (!this.gc.debugMode && !this.gc.version.Contains("special"))
		{
			base.StartCoroutine(this.RemoveIfNotDebugMode());
		}
	}

	private IEnumerator RemoveIfNotDebugMode()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		base.RemoveMe();
		yield break;
	}

	protected override void Start()
	{
		base.Start();
		base.MinimapDisplay();
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		base.ShowScrollingMenu("FreeItems");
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
