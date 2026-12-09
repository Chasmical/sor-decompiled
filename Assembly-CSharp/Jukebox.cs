using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Jukebox : ObjectReal
{
	[SyncVar]
	public bool jukeboxPlaying;

	public Danger jukeboxDanger;

	public void SetVars()
	{
		base.Networkinteractable = true;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountN = 0.36f;
		base.NetworkdamageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		base.Networkhackable = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkjukeboxPlaying = false;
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
		}
		else
		{
			base.InteractFar(agent);
			if (!base.isBroken())
			{
				base.HackObject(agent);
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

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackJukebox");
			if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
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
			if (buttonText == "JukeboxPlay")
			{
				if (this.jukeboxPlaying)
				{
					this.interactingAgent.SayDialogue("JukeboxAlreadyPlaying");
					this.gc.audioHandler.Play(this, "CantDo");
					base.StopInteraction();
				}
				else
				{
					if (base.moneySuccess(buttonPrice))
					{
						this.JukeboxPlay(false);
					}
					base.StopInteraction();
				}
				return;
			}
			if (buttonText == "HackJukebox")
			{
				this.HackJukebox();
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
		if (this.functional)
		{
			base.Networkfunctional = false;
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
		}
	}

	public void JukeboxPlay(bool isHacked)
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "Jukebox");
			this.gc.spawnerMain.SpawnStateIndicator(this, "MusicNotes");
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "PlayMusicClient");
			this.NetworkjukeboxPlaying = true;
			base.StartCoroutine(this.JukeboxPlayTime());
			if (!isHacked)
			{
				base.StartCoroutine(this.PlayingNoise());
			}
			else
			{
				this.jukeboxDanger = this.gc.spawnerMain.SpawnDanger(this, "BadMusic2", "ChunkSize");
				this.jukeboxDanger.tr.position = this.startingChunkReal.transform.position;
				this.jukeboxDanger.curPosition = this.jukeboxDanger.tr.position;
			}
		}
		else if (isHacked)
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "JukeboxHack");
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "JukeboxPlay");
		}
	}

	private IEnumerator JukeboxPlayTime()
	{
		yield return new WaitForSeconds(15f);
		if (this.functional && !this.destroyed)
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
			this.NetworkjukeboxPlaying = false;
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
				Noise noise = this.gc.spawnerMain.SpawnNoise(this.tr.position, 3f, this, null);
				noise.distraction = true;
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.MakeNonFunctional(damagerObject);
		base.DestroyMe(damagerObject);
	}

	private void UNetVersion()
	{
	}

	public bool NetworkjukeboxPlaying
	{
		get
		{
			return this.jukeboxPlaying;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.jukeboxPlaying, 1048576U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.jukeboxPlaying);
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
			writer.Write(this.jukeboxPlaying);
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
			this.jukeboxPlaying = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.jukeboxPlaying = reader.ReadBoolean();
		}
	}
}
