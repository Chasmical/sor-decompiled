using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turntables : ObjectReal
{
	private List<Agent> agentsSpun = new List<Agent>();

	public bool badMusicPlaying;

	public Danger badMusicDanger;

	public bool clubMusicPlaying
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public bool playedEvidence
	{
		get
		{
			return this.ora.bool2;
		}
		set
		{
			this.ora.bool2 = value;
		}
	}

	public void SetVars()
	{
		base.noLight = true;
		this.shiftTowardWalls = true;
		base.interactable = true;
		base.hackable = true;
		this.pickUppable = true;
		base.damageThreshold = 15;
		this.customShadow = true;
		this.fourDirection = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.noStrikesIfDestroyed = true;
		if (this.gc.audioHandler.newCraig)
		{
			this.ambientAudio = "ClubMusic";
		}
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.agentsSpun.Clear();
		if (!this.clubMusicPlaying)
		{
			this.clubMusicPlaying = true;
		}
		if (this.playedEvidence)
		{
			this.playedEvidence = false;
		}
		this.badMusicPlaying = false;
		this.badMusicDanger = null;
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || !this.clubMusicPlaying)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.clubMusicPlaying;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.clubMusicPlaying = worldData.boolList[elementPosition];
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
		if (this.gc.audioHandler.newCraig)
		{
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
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
			while (!this.gc.loadLevel.startedSetupMore)
			{
				yield return null;
			}
		}
		if (base.functional && base.startingChunkRealDescription == "MayorHouse")
		{
			base.hackable = false;
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		Agent agent2 = this.MusicianWatching();
		if (agent2 != null && agent2 != this.interactingAgent)
		{
			agent2.SayDialogue("DontTouchTurntables");
			base.StopInteraction();
			return;
		}
		if (!base.isBroken())
		{
			base.ShowObjectButtons();
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
		}
	}

	public Agent FindMusician()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.agentName == "Musician" && agent.startingChunk == base.startingChunk)
			{
				return agent;
			}
		}
		return null;
	}

	public Agent MusicianWatching()
	{
		Agent agent = this.FindMusician();
		if (!(agent != null) || !(this.interactingAgent != null))
		{
			return null;
		}
		if (agent.movement.HasLOSAgent360(this.interactingAgent) && Vector2.Distance(agent.tr.position, this.tr.position) < agent.LOSRange / this.interactingAgent.hardToSeeFromDistance && !agent.dead && !agent.zombified)
		{
			return agent;
		}
		return null;
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("PlayBadMusic");
			this.buttons.Add("PlayBadMusic2");
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			if (!this.SpeakersFunctional())
			{
				this.interactingAgent.SayDialogue("SpeakersBusted");
				return;
			}
			bool flag = false;
			if (this.interactingAgent.inventory.HasItem("MayorEvidence") && !this.playedEvidence)
			{
				this.buttons.Add("PlayMayorEvidence");
				this.buttonsExtra.Add("");
				flag = true;
			}
			if (base.startingChunkRealDescription != "MayorHouse")
			{
				if (this.agentsSpun.Contains(this.interactingAgent))
				{
					this.interactingAgent.SayDialogue("AlreadySpunRecords");
					return;
				}
				this.buttons.Add("SpinRecords");
				this.buttonsExtra.Add(" (" + this.FindSpinRecordsPercentage(false).ToString() + "%)");
				return;
			}
			else if (!flag)
			{
				this.interactingAgent.SayDialogue("NoRecordsToPlay");
			}
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public int FindSpinRecordsPercentage(bool doingCalculation)
	{
		if (this.interactingAgent.agentName == "Musician")
		{
			return this.interactingAgent.DetermineLuck(90, "TurnTables", doingCalculation);
		}
		return this.interactingAgent.DetermineLuck(50, "TurnTables", doingCalculation);
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (this.MusicianWatching() != null)
		{
			bool interactingFar = this.interactingAgent.interactionHelper.interactingFar;
		}
		if (buttonText != null)
		{
			if (buttonText == "SpinRecords")
			{
				this.SpinRecords();
				return;
			}
			if (buttonText == "PlayBadMusic")
			{
				this.PlayBadMusic();
				base.StopInteraction();
				return;
			}
			if (buttonText == "PlayBadMusic2")
			{
				this.PlayBadMusic2();
				base.StopInteraction();
				return;
			}
			if (buttonText == "PlayMayorEvidence")
			{
				this.PlayMayorEvidence(this.interactingAgent);
				base.StopInteraction();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "SpinRecords"))
			{
				if (!(myAction == "PlayBadMusic"))
				{
					if (!(myAction == "PlayBadMusic2"))
					{
						if (myAction == "PlayMayorEvidence")
						{
							this.PlayMayorEvidence(this.interactingAgent);
						}
					}
					else
					{
						this.PlayBadMusic2();
					}
				}
				else
				{
					this.PlayBadMusic();
				}
			}
			else
			{
				this.SpinRecords();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void SpinRecords()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
			base.StopInteraction();
			return;
		}
		if (!this.gc.serverPlayer)
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "SpinRecords");
			this.agentsSpun.Add(this.interactingAgent);
			base.StopInteraction();
			return;
		}
		this.agentsSpun.Add(this.interactingAgent);
		if (this.gc.percentChance(this.FindSpinRecordsPercentage(true)))
		{
			this.gc.audioHandler.Play(this, "SpinRecordSuccess");
			bool flag = false;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == base.startingChunk && agent.ownerID == 0 && agent.isPlayer == 0 && !agent.statusEffects.hasStatusEffect("HearingBlocked"))
				{
					relStatus relCode = agent.relationships.GetRelCode(this.interactingAgent);
					if (relCode != relStatus.Hostile && relCode != relStatus.Annoyed)
					{
						agent.SayDialogue("LikeMusic_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString());
						agent.relationships.SetRel(this.interactingAgent, "Loyal");
						if (!flag)
						{
							this.gc.audioHandler.Play(agent, "AgentLaugh");
							flag = true;
						}
					}
				}
			}
			base.StopInteraction();
			return;
		}
		this.gc.audioHandler.Play(this, "SpinRecordFail");
		if (this.gc.percentChance(50))
		{
			this.PlayBadMusic();
		}
		else
		{
			this.PlayBadMusic2();
		}
		base.StopInteraction();
	}

	public void PlayBadMusic()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
			return;
		}
		if (this.gc.serverPlayer)
		{
			if (this.gc.audioHandler.newCraig)
			{
				this.gc.audioHandler.Play(this, "BadMusic1");
			}
			this.badMusicPlaying = true;
			Agent agent;
			if (this.interactingAgent != null)
			{
				if (!this.interactingAgent.interactionHelper.interactingFar)
				{
					agent = this.interactingAgent;
				}
				else
				{
					agent = this.FindMusician();
				}
			}
			else
			{
				agent = this.FindMusician();
			}
			bool flag = false;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (agent2.startingChunk == base.startingChunk && agent2.ownerID == 0 && agent2.prisoner == 0 && agent2.isPlayer == 0 && !agent2.statusEffects.hasStatusEffect("HearingBlocked"))
				{
					agent2.SayDialogue("HateMusic_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString(), true);
					relStatus relCode = agent2.relationships.GetRelCode(agent);
					if (relCode == relStatus.Neutral || relCode == relStatus.Friendly || relCode == relStatus.Annoyed)
					{
						if (relCode != relStatus.Annoyed && agent != null)
						{
							agent2.relationships.SetRel(agent, "Annoyed");
							agent2.relationships.SetStrikes(agent, 2);
						}
						if (!flag)
						{
							this.gc.audioHandler.Play(agent2, "AgentAnnoyed");
							flag = true;
						}
					}
				}
			}
			base.StartCoroutine(this.BadMusicPlayTime(false));
			this.badMusicDanger = this.gc.spawnerMain.SpawnDanger(this, "BadMusic1", "ChunkSize");
			this.badMusicDanger.tr.position = this.startingChunkReal.transform.position;
			this.badMusicDanger.curPosition = this.badMusicDanger.tr.position;
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlayBadMusic");
	}

	public void PlayBadMusic2()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
			return;
		}
		if (this.gc.serverPlayer)
		{
			if (this.gc.audioHandler.newCraig)
			{
				this.gc.audioHandler.Play(this, "BadMusic2");
			}
			this.badMusicPlaying = true;
			Agent agent;
			if (this.interactingAgent != null)
			{
				if (!this.interactingAgent.interactionHelper.interactingFar)
				{
					agent = this.interactingAgent;
				}
				else
				{
					agent = this.FindMusician();
				}
			}
			else
			{
				agent = this.FindMusician();
			}
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (agent2.startingChunk == base.startingChunk && agent2.ownerID == 0 && agent2.prisoner == 0 && agent2.isPlayer == 0 && !agent2.statusEffects.hasStatusEffect("HearingBlocked"))
				{
					agent2.SayDialogue("ReallyHateMusic_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString(), true);
					agent2.brainUpdate.slowAIWait = 0;
					if (agent != null)
					{
						agent2.relationships.AddRelHate(agent, 5);
					}
				}
			}
			if (agent != null)
			{
				base.StartCoroutine(this.BadMusicPlayTime(false));
			}
			else
			{
				base.StartCoroutine(this.BadMusicPlayTime(true));
			}
			this.gc.tileInfo.DirtyWalls();
			this.gc.spawnerMain.SpawnNoise(this.tr.position, 2f, this, null);
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlayBadMusic2");
	}

	private IEnumerator BadMusicPlayTime(bool reallyBad)
	{
		if (reallyBad)
		{
			yield return new WaitForSeconds(0.2f);
			this.badMusicDanger = this.gc.spawnerMain.SpawnDanger(this, "BadMusic2", "ChunkSize");
			this.badMusicDanger.tr.position = this.startingChunkReal.transform.position;
			this.badMusicDanger.curPosition = this.badMusicDanger.tr.position;
		}
		yield return new WaitForSeconds(15f);
		if (base.functional && !base.destroyed)
		{
			if (this.stateIndicator != null)
			{
				this.stateIndicator.StateIndicatorOff();
			}
			if (this.badMusicDanger != null)
			{
				this.badMusicDanger.DestroyMe(false);
			}
			this.gc.audioHandler.StopOnClients(this, "Boombox");
			this.badMusicPlaying = false;
		}
		yield break;
	}

	public void PlayMayorEvidence(Agent myPlayer)
	{
		if (!this.SpeakersFunctional())
		{
			myPlayer.SayDialogue("SpeakersBusted");
			return;
		}
		if (this.gc.serverPlayer)
		{
			this.playedEvidence = true;
			InvItem invItem = myPlayer.inventory.FindItem("MayorEvidence");
			myPlayer.inventory.DestroyItem(invItem);
			this.gc.audioHandler.Play(myPlayer, "Success");
			base.StartCoroutine(this.PlayMayorEvidence2());
			return;
		}
		this.playedEvidence = true;
		InvItem invItem2 = myPlayer.inventory.FindItem("MayorEvidence");
		myPlayer.inventory.DestroyItem(invItem2);
		this.gc.audioHandler.Play(myPlayer, "Success");
		myPlayer.objectMult.ObjectAction(this.objectNetID, "PlayMayorEvidence");
	}

	private IEnumerator PlayMayorEvidence2()
	{
		string text = "MayorEvidence" + this.gc.Choose<int>(1, 2, new int[] { 3 }).ToString();
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Speaker")
			{
				Speaker speaker = (Speaker)this.gc.objectRealList[i];
				if (speaker.startingChunk == base.startingChunk && speaker.functional && !speaker.destroyed)
				{
					speaker.TurnOffMusicNotes();
					speaker.Say(text);
				}
			}
		}
		yield return new WaitForSeconds(3f);
		Agent agent = null;
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			if (this.gc.agentList[j].isMayor)
			{
				agent = this.gc.agentList[j];
				break;
			}
		}
		List<Agent> list = new List<Agent>();
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			Agent agent2 = this.gc.agentList[k];
			if (agent2.startingChunk == base.startingChunk && agent2.prisoner == 0 && agent2.isPlayer == 0 && !agent2.statusEffects.hasStatusEffect("HearingBlocked"))
			{
				if (agent2.isMayor)
				{
					agent2.SetDefaultGoal("WanderFar");
					for (int l = 0; l < this.gc.agentList.Count; l++)
					{
						Agent agent3 = this.gc.agentList[l];
						if (agent3.enforcer && agent2.relationships.GetRelationship(agent3).relTypeCode != relStatus.Hostile)
						{
							agent2.relationships.SetRel(agent3, "Neutral");
						}
					}
				}
				else
				{
					if (!agent.dead)
					{
						if (agent2.guardingMayor)
						{
							agent2.guardingMayor = false;
							agent2.SetFollowing(null);
						}
						agent2.relationships.SetRel(agent, "Hateful");
						agent2.relationships.AddRelHate(agent, 5);
						agent2.assignedAgent = agent;
						agent2.assignedObject = null;
						agent2.SetPreviousDefaultGoal(agent2.defaultGoal);
						agent2.SetDefaultGoal("Investigate");
						agent2.investigation = 9;
						agent2.modVigilant = 0;
						agent2.oma.modProtectsProperty = 0;
						agent2.SetFollowing(null);
						agent2.angryAtMayor = true;
					}
					string text2 = "AngerAtMayor" + this.gc.Choose<int>(1, 2, new int[] { 3 }).ToString();
					agent2.SayDialogue(text2);
				}
			}
		}
		for (int m = 0; m < list.Count; m++)
		{
			Agent agent4 = list[m];
			for (int n = 0; n < list.Count; n++)
			{
				Agent agent5 = list[n];
				Relationship relationship = agent4.relationships.GetRelationship(agent5);
				if (relationship.relTypeCode != relStatus.Aligned && relationship.relTypeCode != relStatus.Loyal && relationship.relTypeCode != relStatus.Hostile)
				{
					agent4.relationships.SetRel(agent5, "Loyal");
				}
			}
		}
		for (int num = 0; num < this.gc.objectRealList.Count; num++)
		{
			if (this.gc.objectRealList[num].objectName == "Speaker")
			{
				Speaker speaker2 = (Speaker)this.gc.objectRealList[num];
				if (speaker2.startingChunk == base.startingChunk && speaker2.functional && !speaker2.destroyed)
				{
					speaker2.SpeakerPlay();
				}
			}
		}
		yield break;
	}

	public bool SpeakersFunctional()
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Speaker")
			{
				Speaker speaker = (Speaker)this.gc.objectRealList[i];
				if (speaker.startingChunk == base.startingChunk && speaker.functional && !speaker.destroyed)
				{
					return true;
				}
			}
		}
		return false;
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
					objectReal.MakeNonFunctional(null);
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (agent.defaultGoalCode == goalType.Dance && agent.startingChunk == base.startingChunk)
				{
					agent.SetDefaultGoal("WanderFar");
				}
			}
			if (this.gc.audioHandler.newCraig)
			{
				this.gc.audioHandler.Stop(this, "ClubMusic");
				this.gc.audioHandler.Stop(this, "BadMusic1");
				this.gc.audioHandler.Stop(this, "BadMusic2");
			}
		}
	}
}
