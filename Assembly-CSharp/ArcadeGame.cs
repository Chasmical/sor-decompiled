using System;
using System.Collections;
using UnityEngine;

public class ArcadeGame : ObjectReal
{
	public bool isHighVolume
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
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		base.damageThreshold = 30;
		base.interactable = false;
		base.hackable = true;
		this.pickUppable = true;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.breakForAthleteQuest = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.isHighVolume)
		{
			this.isHighVolume = false;
		}
		base.StopAllCoroutines();
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.isHighVolume)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
		}
		else
		{
			base.CheckSaveWorldData();
		}
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.isHighVolume;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.isHighVolume = worldData.boolList[elementPosition];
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
		if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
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
				base.RefreshButtons();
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
			this.isHighVolume = true;
		}
	}

	private IEnumerator HighVolume()
	{
		this.isHighVolume = true;
		this.gc.audioHandler.Play(this, "HighVolume");
		for (int i = 0; i < 4; i++)
		{
			if (base.functional && !base.destroyed)
			{
				float num = 0f;
				float num2 = 0f;
				string direction = base.direction;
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
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
