using System;
using System.Collections;
using UnityEngine.Networking;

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
		base.NetworkdamageAccumulates = false;
		base.NetworkdamageThreshold = 100;
		this.cantBeDestroyed = true;
		base.NetworkfireProof = true;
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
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
