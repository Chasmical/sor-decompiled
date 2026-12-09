using System;
using UnityEngine.Networking;

public class Speaker : ObjectReal
{
	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		base.Networkinteractable = false;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 15;
		this.customShadow = true;
		this.electronic = true;
	}

	public void SpeakerPlay()
	{
		this.gc.spawnerMain.SpawnStateIndicator(this, "MusicNotes");
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			if (this.stateIndicator != null)
			{
				this.stateIndicator.StateIndicatorOff();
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
