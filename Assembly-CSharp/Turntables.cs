using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Turntables : ObjectReal
{
	[SyncVar]
	public bool clubMusicPlaying;

	[SyncVar]
	public bool playedEvidence;

	private List<Agent> agentsSpun = new List<Agent>();

	public bool badMusicPlaying;

	public Danger badMusicDanger;

	public void SetVars()
	{
		base.NetworknoLight = true;
		this.shiftTowardWalls = true;
		base.Networkinteractable = true;
		base.Networkhackable = true;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 15;
		this.customShadow = true;
		this.fourDirection = true;
		this.electronic = true;
		this.noStrikesIfDestroyed = true;
		if (this.gc.audioHandler.newCraig)
		{
			this.ambientAudio = "ClubMusic";
		}
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.agentsSpun = new List<Agent>();
		this.NetworkclubMusicPlaying = true;
		this.NetworkplayedEvidence = false;
		this.badMusicPlaying = false;
		this.badMusicDanger = null;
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
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		if (this.functional && this.startingChunkRealDescription == "MayorHouse")
		{
			base.Networkhackable = false;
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
		}
		else if (!base.isBroken())
		{
			base.ShowObjectButtons();
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.HackObject(agent);
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
		}
	}

	public Agent FindMusician()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.agentName == "Musician" && agent.startingChunk == this.startingChunk)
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
		if (agent.movement.HasLOSAgent360(this.interactingAgent) && !agent.dead && !agent.zombified)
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
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
		}
		else
		{
			bool flag = false;
			if (this.interactingAgent.inventory.HasItem("MayorEvidence") && !this.playedEvidence)
			{
				this.buttons.Add("PlayMayorEvidence");
				this.buttonsExtra.Add(string.Empty);
				flag = true;
			}
			if (this.startingChunkRealDescription != "MayorHouse")
			{
				if (this.agentsSpun.Contains(this.interactingAgent))
				{
					this.interactingAgent.SayDialogue("AlreadySpunRecords");
				}
				else
				{
					this.buttons.Add("SpinRecords");
					this.buttonsExtra.Add(" (" + this.FindSpinRecordsPercentage(false) + "%)");
				}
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
		Agent agent = this.MusicianWatching();
		if (!(agent != null) || !this.interactingAgent.interactionHelper.interactingFar)
		{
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
				this.PlayMayorEvidence();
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
			if (!(myAction == "PlayBadMusic"))
			{
				if (!(myAction == "PlayBadMusic2"))
				{
					if (myAction == "PlayMayorEvidence")
					{
						this.PlayMayorEvidence();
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
		this.noMoreObjectActions = false;
	}

	public void SpinRecords()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
			base.StopInteraction();
		}
		else
		{
			this.agentsSpun.Add(this.interactingAgent);
			if (this.gc.percentChance(this.FindSpinRecordsPercentage(true)))
			{
				this.gc.audioHandler.Play(this, "SpinRecordSuccess");
				bool flag = false;
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.startingChunk == this.startingChunk && agent.ownerID == 0 && agent.isPlayer == 0)
					{
						relStatus relCode = agent.relationships.GetRelCode(this.interactingAgent);
						if (relCode != relStatus.Hostile && relCode != relStatus.Annoyed)
						{
							int num = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
							agent.SayDialogue("LikeMusic_" + num);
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
			}
			else
			{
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
		}
	}

	public void PlayBadMusic()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
		}
		else if (this.gc.serverPlayer)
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
				if (agent2.startingChunk == this.startingChunk && agent2.ownerID == 0 && agent2.prisoner == 0 && agent2.isPlayer == 0)
				{
					int num = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
					agent2.SayDialogue("HateMusic_" + num, true);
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
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlayBadMusic");
		}
	}

	public void PlayBadMusic2()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
		}
		else if (this.gc.serverPlayer)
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
				if (agent2.startingChunk == this.startingChunk && agent2.ownerID == 0 && agent2.prisoner == 0 && agent2.isPlayer == 0)
				{
					int num = this.gc.Choose<int>(1, 2, new int[] { 3, 4 });
					agent2.SayDialogue("ReallyHateMusic_" + num, true);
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
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlayBadMusic2");
		}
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
		if (this.functional && !this.destroyed)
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

	public void PlayMayorEvidence()
	{
		if (!this.SpeakersFunctional())
		{
			this.interactingAgent.SayDialogue("SpeakersBusted");
		}
		else if (this.gc.serverPlayer)
		{
			this.NetworkplayedEvidence = true;
			base.StartCoroutine(this.PlayMayorEvidence2());
		}
		else
		{
			this.NetworkplayedEvidence = true;
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlayMayorEvidence");
		}
	}

	private IEnumerator PlayMayorEvidence2()
	{
		string myMayorEvidence = "MayorEvidence" + this.gc.Choose<int>(1, 2, new int[] { 3 });
		bool peopleHeardEvidence = false;
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "Speaker")
			{
				Speaker speaker = (Speaker)this.gc.objectRealList[i];
				if (speaker.startingChunk == this.startingChunk && speaker.functional && !speaker.destroyed)
				{
					speaker.TurnOffMusicNotes();
					speaker.Say(myMayorEvidence);
				}
			}
		}
		yield return new WaitForSeconds(3f);
		Agent mayorAgent = null;
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			if (this.gc.agentList[j].isMayor)
			{
				mayorAgent = this.gc.agentList[j];
				break;
			}
		}
		List<Agent> angeredAgents = new List<Agent>();
		for (int k = 0; k < this.gc.agentList.Count; k++)
		{
			Agent agent = this.gc.agentList[k];
			if (agent.startingChunk == this.startingChunk && agent.prisoner == 0 && agent.isPlayer == 0)
			{
				if (agent.isMayor)
				{
					agent.SetDefaultGoal("WanderFar");
					for (int l = 0; l < this.gc.agentList.Count; l++)
					{
						Agent agent2 = this.gc.agentList[l];
						if (agent2.enforcer)
						{
							Relationship relationship = agent.relationships.GetRelationship(agent2);
							if (relationship.relTypeCode != relStatus.Hostile)
							{
								agent.relationships.SetRel(agent2, "Neutral");
							}
						}
					}
				}
				else
				{
					if (!mayorAgent.dead)
					{
						if (agent.guardingMayor)
						{
							agent.guardingMayor = false;
							agent.SetFollowing(null);
						}
						agent.relationships.SetRel(mayorAgent, "Hateful");
						agent.relationships.AddRelHate(mayorAgent, 5);
						agent.assignedAgent = mayorAgent;
						agent.SetPreviousDefaultGoal(agent.defaultGoal);
						agent.SetDefaultGoal("Investigate");
						agent.investigation = 9;
						agent.modVigilant = 0;
						agent.objectMult.NetworkmodProtectsProperty = 0;
						agent.SetFollowing(null);
						agent.angryAtMayor = true;
					}
					string text = "AngerAtMayor" + this.gc.Choose<int>(1, 2, new int[] { 3 });
					agent.SayDialogue(text);
					peopleHeardEvidence = true;
				}
			}
		}
		for (int m = 0; m < angeredAgents.Count; m++)
		{
			Agent agent3 = angeredAgents[m];
			for (int n = 0; n < angeredAgents.Count; n++)
			{
				Agent agent4 = angeredAgents[n];
				Relationship relationship2 = agent3.relationships.GetRelationship(agent4);
				if (relationship2.relTypeCode != relStatus.Aligned && relationship2.relTypeCode != relStatus.Loyal && relationship2.relTypeCode != relStatus.Hostile)
				{
					agent3.relationships.SetRel(agent4, "Loyal");
				}
			}
		}
		for (int num = 0; num < this.gc.objectRealList.Count; num++)
		{
			if (this.gc.objectRealList[num].objectName == "Speaker")
			{
				Speaker speaker2 = (Speaker)this.gc.objectRealList[num];
				if (speaker2.startingChunk == this.startingChunk && speaker2.functional && !speaker2.destroyed)
				{
					speaker2.SpeakerPlay();
				}
			}
		}
		if (peopleHeardEvidence)
		{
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
				if (speaker.startingChunk == this.startingChunk && speaker.functional && !speaker.destroyed)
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
					objectReal.MakeNonFunctional(null);
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (agent.defaultGoalCode == goalType.Dance && agent.startingChunk == this.startingChunk)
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

	private void UNetVersion()
	{
	}

	public bool NetworkclubMusicPlaying
	{
		get
		{
			return this.clubMusicPlaying;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.clubMusicPlaying, 1048576U);
		}
	}

	public bool NetworkplayedEvidence
	{
		get
		{
			return this.playedEvidence;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.playedEvidence, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.clubMusicPlaying);
			writer.Write(this.playedEvidence);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.clubMusicPlaying);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.playedEvidence);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.clubMusicPlaying = reader.ReadBoolean();
			this.playedEvidence = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.clubMusicPlaying = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.playedEvidence = reader.ReadBoolean();
		}
	}
}
