using System;
using System.Collections;

public class Speaker : ObjectReal
{
	public void SetVars()
	{
		this.shiftTowardWalls = true;
		base.interactable = false;
		this.pickUppable = true;
		base.damageThreshold = 15;
		this.customShadow = true;
		this.fourDirection = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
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
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (base.startingChunkRealDescription != "MayorHouse")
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
		if (base.functional)
		{
			base.functional = false;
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying && !this.destroying)
		{
			base.DestroyMe(damagerObject);
			this.CheckMusicOff();
		}
	}

	public void CheckMusicOff()
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.startingChunk == base.startingChunk && !objectReal.destroyed && !objectReal.destroying && objectReal.objectRealRealName == "Speaker")
				{
					return;
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if ((agent.defaultGoalCode == goalType.Dance || agent.agentName == "Musician") && agent.startingChunk == base.startingChunk)
				{
					agent.SetDefaultGoal("WanderFar");
				}
			}
		}
	}
}
