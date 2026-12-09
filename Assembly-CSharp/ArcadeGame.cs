using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class ArcadeGame : ObjectReal
{
	private bool isHighVolume;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		base.NetworkdamageThreshold = 30;
		base.Networkinteractable = false;
		base.Networkhackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.breakForAthleteQuest = true;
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
			base.DestroyLightReal();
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
		if (!this.isHighVolume)
		{
			this.buttons.Add("IncreaseVolume");
		}
		if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
		{
			this.buttons.Add("HackExplode");
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "IncreaseVolume")
			{
				this.IncreaseVolume();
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
			if (myAction == "IncreaseVolume")
			{
				this.IncreaseVolume();
			}
		}
		this.noMoreObjectActions = false;
	}

	public void IncreaseVolume()
	{
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.HighVolume());
			this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolumeRepeating");
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "IncreaseVolume");
		}
	}

	private IEnumerator HighVolume()
	{
		this.isHighVolume = true;
		this.gc.audioHandler.Play(this, "HighVolume");
		for (int i = 0; i < 4; i++)
		{
			if (this.functional && !this.destroyed)
			{
				float num = 0f;
				float num2 = 0f;
				string direction = this.direction;
				if (direction != null)
				{
					if (!(direction == "N"))
					{
						if (!(direction == "S"))
						{
							if (!(direction == "E"))
							{
								if (direction == "W")
								{
									num = -0.32f;
								}
							}
							else
							{
								num = 0.32f;
							}
						}
						else
						{
							num2 = -0.32f;
						}
					}
					else
					{
						num2 = 0.32f;
					}
				}
				Noise noise = this.gc.spawnerMain.SpawnNoise(new Vector3(this.tr.position.x + num, this.tr.position.y + num2, this.tr.position.z), 3f, this, "Attract");
				noise.distraction = true;
			}
			yield return new WaitForSeconds(1f);
		}
		if (this.stateIndicator != null)
		{
			this.stateIndicator.StateIndicatorOff();
		}
		this.isHighVolume = false;
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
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
