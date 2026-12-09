using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerBox : ObjectReal
{
	private List<int> chunksAffected = new List<int>();

	public int animateSpriteID;

	public int animateSpriteID2;

	private PlayfieldObject savedDamagerObject;

	private float animationCountdown;

	private int animationFrame;

	public void SetVars()
	{
		base.interactable = true;
		base.hackable = true;
		base.damageThreshold = 30;
		this.customShadow = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.animates = true;
		this.hasUpdate = true;
		this.pickUppable = false;
		this.canExplosiveStimulate = true;
		this.noStrikesIfHit = true;
		this.noStrikesIfDestroyed = true;
		this.breakForAthleteQuest = true;
		this.ambientAudio = "PowerBox";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.chunksAffected.Clear();
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
		this.savedDamagerObject = null;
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
		this.animateSpriteID = this.spr.GetSpriteIdByName("PowerBox");
		this.animateSpriteID2 = this.spr.GetSpriteIdByName("PowerBox2");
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
		if (base.functional)
		{
			base.StartCoroutine(base.WaitToStartAmbientAudio());
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (!base.isBroken())
		{
			if (this.interactingAgent.statusEffects.hasTrait("NoTechSkill"))
			{
				this.interactingAgent.SayDialogue("CantUseTech");
				base.StopInteraction();
			}
			else
			{
				base.ShowObjectButtons();
			}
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
			this.ShutDown();
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			this.buttons.Add("HackPowerBox");
			if ((this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
			{
				this.buttons.Add("HackExplode");
			}
		}
		else
		{
			this.buttons.Add("ShutDownPowerBox");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null)
		{
			if (buttonText == "ShutDownPowerBox")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, null, 2f, true, "ShuttingDown"));
				return;
			}
			if (buttonText == "HackPowerBox")
			{
				this.ShutDown();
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
			if (myAction == "ShutDown")
			{
				this.ShutDown();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
		else if (this.operatingBarType == "ShuttingDown")
		{
			if (this.gc.serverPlayer)
			{
				this.ShutDown();
			}
			else
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ShutDown");
			}
			base.StopInteraction();
		}
	}

	public void ShutDown()
	{
		if (base.functional)
		{
			base.functional = false;
			base.DestroyLightReal();
			this.gc.audioHandler.Play(this, "SecurityShutdown");
			this.gc.audioHandler.StopSoundsOnDeath(this);
			this.MakeNonFunctional(null);
			float num = 10.24f;
			this.AddAffectedChunk(new Vector2(this.tr.position.x, this.tr.position.y));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y + num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y - num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x + num, this.tr.position.y));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y + num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y - num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x - num, this.tr.position.y));
			this.AddAffectedChunk(new Vector2(this.tr.position.x, this.tr.position.y + num));
			this.AddAffectedChunk(new Vector2(this.tr.position.x, this.tr.position.y - num));
			for (int i = 0; i < this.chunksAffected.Count; i++)
			{
				this.gc.tileInfo.TurnOffLights(this.chunksAffected[i], true);
				List<ObjectReal> objectRealList = this.gc.objectRealList;
				for (int j = 0; j < objectRealList.Count; j++)
				{
					ObjectReal objectReal = objectRealList[j];
					if (objectReal.startingChunk == this.chunksAffected[i] && objectReal.functional)
					{
						if (!objectReal.electronic)
						{
							if (!objectReal.powerBoxShutDown)
							{
								goto IL_02C2;
							}
						}
						try
						{
							objectReal.MakeNonFunctional(null);
						}
						catch
						{
						}
					}
					IL_02C2:
					if (objectReal.objectName == "GasVent" && objectReal.startingChunk == this.chunksAffected[i])
					{
						GasVent gasVent = (GasVent)objectReal;
						if (!gasVent.stoppedGas && gasVent.constantSpew)
						{
							gasVent.TurnOffGas();
						}
					}
				}
				List<ConveyorBelt> conveyorBeltList = this.gc.conveyorBeltList;
				for (int k = 0; k < conveyorBeltList.Count; k++)
				{
					ConveyorBelt conveyorBelt = conveyorBeltList[k];
					if (conveyorBelt.startingChunk == this.chunksAffected[i] && conveyorBelt.functional)
					{
						conveyorBelt.TurnOff();
					}
				}
			}
			if (this.nonQuestObjectMarker != null)
			{
				global::UnityEngine.Object.Destroy(this.nonQuestObjectMarker);
			}
		}
	}

	public void AddAffectedChunk(Vector2 myPos)
	{
		int chunkID = this.gc.tileInfo.GetTileData(new Vector2(myPos.x, myPos.y)).chunkID;
		if (!this.chunksAffected.Contains(chunkID) && chunkID != 0)
		{
			this.chunksAffected.Add(chunkID);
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
		this.ShutDown();
		base.DestroyMe(damagerObject);
	}

	public void AnimationSequence()
	{
		if (!this.destroying && this.activeObject && !this.notInOriginalLocation && this.spawnedShadow && this.onCamera)
		{
			this.animationCountdown -= Time.deltaTime;
			if (this.animationCountdown <= 0f)
			{
				if (this.animationFrame == 0)
				{
					base.ChangeSpriteByID(this.animateSpriteID2);
					this.animationFrame = 1;
				}
				else if (base.functional)
				{
					base.ChangeSpriteByID(this.animateSpriteID);
					this.animationFrame = 0;
				}
				this.animationCountdown = 0.2f;
			}
		}
	}

	public override void ObjectUpdate()
	{
		this.AnimationSequence();
		if (this.timer > 0f)
		{
			this.timer -= Time.deltaTime;
			if (this.timer <= 0f)
			{
				this.DestroyMe(this.savedDamagerObject);
			}
		}
	}
}
