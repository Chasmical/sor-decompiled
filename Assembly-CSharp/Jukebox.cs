using System;
using System.Collections;
using UnityEngine;

public class Jukebox : ObjectReal
{
	public Danger jukeboxDanger;

	public bool jukeboxPlaying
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

	public void SetVars()
	{
		base.interactable = true;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountN = 0.36f;
		base.damageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		base.hackable = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.jukeboxPlaying)
		{
			this.jukeboxPlaying = false;
		}
		this.jukeboxDanger = null;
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
		if (this.jukeboxPlaying && !this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "Jukebox");
			this.gc.spawnerMain.SpawnStateIndicator(this, "MusicNotes");
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			base.ShowObjectButtons();
		}
	}

	public override void InteractFar(Agent agent)
	{
		if (this.jukeboxPlaying)
		{
			agent.SayDialogue("JukeboxAlreadyPlaying");
			this.gc.audioHandler.Play(this, "CantDo");
			return;
		}
		base.InteractFar(agent);
		if (!base.isBroken() && !this.tempNoOperating)
		{
			base.HackObject(agent);
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackJukebox");
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
				return;
			}
		}
		else
		{
			this.buttons.Add("JukeboxPlay");
			this.buttonPrices.Add(15);
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (!(buttonText == "JukeboxPlay"))
			{
				if (buttonText == "HackJukebox")
				{
					this.HackJukebox();
					return;
				}
			}
			else
			{
				if (this.jukeboxPlaying)
				{
					this.interactingAgent.SayDialogue("JukeboxAlreadyPlaying");
					this.gc.audioHandler.Play(this, "CantDo");
					base.StopInteraction();
					return;
				}
				if (base.moneySuccess(buttonPrice))
				{
					this.JukeboxPlay(false);
				}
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
			if (!(myAction == "JukeboxPlay"))
			{
				if (!(myAction == "JukeboxHack"))
				{
					if (!(myAction == "PlayMusicClient"))
					{
						if (myAction == "StopMusicClient")
						{
							this.StopMusicClient();
						}
					}
					else
					{
						this.PlayMusicClient();
					}
				}
				else
				{
					this.JukeboxPlay(true);
				}
			}
			else
			{
				this.JukeboxPlay(false);
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			if (this.stateIndicator != null)
			{
				this.stateIndicator.StateIndicatorOff();
			}
			if (this.jukeboxDanger != null)
			{
				this.jukeboxDanger.DestroyMe(false);
			}
			this.gc.audioHandler.Stop(this, "Jukebox");
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopMusicClient");
			}
			this.jukeboxPlaying = false;
		}
	}

	public void JukeboxPlay(bool isHacked)
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "Jukebox");
			this.gc.spawnerMain.SpawnStateIndicator(this, "MusicNotes");
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "PlayMusicClient");
			this.jukeboxPlaying = true;
			base.StartCoroutine(this.JukeboxPlayTime());
			if (!isHacked)
			{
				base.StartCoroutine(this.PlayingNoise());
				return;
			}
			this.jukeboxDanger = this.gc.spawnerMain.SpawnDanger(this, "BadMusic2", "ChunkSize");
			this.jukeboxDanger.tr.position = this.startingChunkReal.transform.position;
			this.jukeboxDanger.curPosition = this.jukeboxDanger.tr.position;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == base.startingChunk && agent.ownerID == 0 && agent.prisoner == 0 && agent.isPlayer == 0)
				{
					agent.SayDialogue("HateMusic_" + this.gc.Choose<int>(1, 2, new int[] { 3, 4 }).ToString(), true);
				}
			}
			return;
		}
		else
		{
			if (isHacked)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "JukeboxHack");
				return;
			}
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "JukeboxPlay");
			return;
		}
	}

	private IEnumerator JukeboxPlayTime()
	{
		yield return new WaitForSeconds(15f);
		if (base.functional && !base.destroyed)
		{
			if (this.stateIndicator != null)
			{
				this.stateIndicator.StateIndicatorOff();
			}
			if (this.jukeboxDanger != null)
			{
				this.jukeboxDanger.DestroyMe(false);
			}
			this.gc.audioHandler.Stop(this, "Jukebox");
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StopMusicClient");
			}
			this.jukeboxPlaying = false;
		}
		yield break;
	}

	private IEnumerator PlayingNoise()
	{
		float jukeboxTimer = 1f;
		while (this.jukeboxPlaying)
		{
			jukeboxTimer -= Time.deltaTime;
			if (jukeboxTimer <= 0f)
			{
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 3f, this, null).distraction = true;
				jukeboxTimer = 1f;
			}
			yield return null;
		}
		yield break;
	}

	public void PlayMusicClient()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "Jukebox");
		}
	}

	public void StopMusicClient()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.audioHandler.Stop(this, "Jukebox");
		}
	}

	public void HackJukebox()
	{
		this.JukeboxPlay(true);
		base.StopInteraction();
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
			this.MakeNonFunctional(damagerObject);
			base.DestroyMe(damagerObject);
		}
	}
}
