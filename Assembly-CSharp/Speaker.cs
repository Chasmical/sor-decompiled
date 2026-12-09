using System;
using System.Collections;
using UnityEngine.Networking;

public class Speaker : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.Networkinteractable = false;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 15;
		this.customShadow = true;
		this.fourDirection = true;
		this.electronic = true;
		this.faceAwayFromWalls = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		base.StopAllCoroutines();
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
		base.StartCoroutine(this.StartSpeakerPlayLate());
	}

	private IEnumerator StartSpeakerPlayLate()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (this.startingChunkRealDescription != "MayorHouse")
		{
			this.SpeakerPlay();
		}
		yield break;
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
			this.TurnOffMusicNotes();
		}
	}

	public void TurnOffMusicNotes()
	{
		if (this.stateIndicator != null)
		{
			this.stateIndicator.StateIndicatorOff();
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
					return;
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if ((agent.defaultGoalCode == goalType.Dance || agent.agentName == "Musician") && agent.startingChunk == this.startingChunk)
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
