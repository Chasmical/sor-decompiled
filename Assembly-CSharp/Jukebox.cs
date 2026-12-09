using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Jukebox : ObjectReal
{
	public bool jukeboxPlaying;

	protected override void Awake()
	{
		base.Awake();
		base.Networkinteractable = true;
		this.shiftTowardWalls = true;
		base.NetworkdamageThreshold = 15;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		base.Networkhackable = true;
	}

	protected override void Start()
	{
		base.Start();
		base.MinimapDisplay();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackJukebox");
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
						this.JukeboxPlay();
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
			if (myAction == "JukeboxPlay")
			{
				this.JukeboxPlay();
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
			this.gc.audioHandler.StopOnClients(this, "Boombox");
		}
	}

	public void JukeboxPlay()
	{
		if (this.gc.serverPlayer)
		{
			this.gc.audioHandler.Play(this, "Boombox");
			this.gc.spawnerMain.SpawnStateIndicator(this, "MusicNotes");
			this.jukeboxPlaying = true;
			base.StartCoroutine(this.JukeboxPlayTime());
			base.StartCoroutine(this.PlayingNoise());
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
			this.gc.audioHandler.StopOnClients(this, "Boombox");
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
				Noise noise = this.gc.spawnerMain.SpawnNoise(this.tr.position, 3f, this, null);
				noise.distraction = true;
				jukeboxTimer = 1f;
			}
			yield return null;
		}
		yield break;
	}

	public void HackJukebox()
	{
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
