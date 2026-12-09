using System;
using System.Collections;
using UnityEngine;

public class SwitchBasic : ObjectReal
{
	public bool countdownSwitchToggled;

	public bool setCountdown;

	public bool switchOn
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

	public bool countdownSwitch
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
		base.damageThreshold = 30;
		this.usable = true;
		this.customShadow = true;
		this.animates = true;
		this.pickUppable = false;
		base.fireProof = true;
		this.attractAutoAim = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.switchOn)
		{
			this.switchOn = false;
		}
		if (this.countdownSwitch)
		{
			this.countdownSwitch = false;
		}
		this.countdownSwitchToggled = false;
		this.setCountdown = false;
		base.CancelInvoke();
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.switchOn)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.switchOn;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.switchOn = worldData.boolList[elementPosition];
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
		if (this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
		{
			base.StartCoroutine(base.RemoveUseObjectIfNoQuest());
		}
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.DecideCountdown());
		}
		base.StartCoroutine(this.WaitForQuest());
	}

	private IEnumerator DecideCountdown()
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
		if (!this.setCountdown)
		{
			if (this.gc.streamingWorld)
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
			}
			else
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			}
			if (this.gc.percentChance(33))
			{
				this.countdownSwitch = true;
			}
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "SwitchBasic" && objectReal.startingChunk == base.startingChunk)
				{
					SwitchBasic switchBasic = (SwitchBasic)objectReal;
					switchBasic.setCountdown = true;
					switchBasic.countdownSwitch = this.countdownSwitch;
					if (this.countdownSwitch)
					{
						switchBasic.SetObjectSprite("SwitchBasic2");
					}
				}
			}
		}
		yield break;
	}

	private IEnumerator WaitForQuest()
	{
		while (this.useForQuest == null && !base.destroyed && this.go.activeSelf)
		{
			yield return null;
		}
		if (this.useForQuest != null && this.countdownSwitch)
		{
			this.useForQuest.targetObjectSprite = this.gr.objectDic["SwitchBasic2"];
		}
		yield break;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		this.lastHitByAgent = this.interactingAgent;
		this.ToggleSwitch();
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (!(myAction == "ToggleSwitch"))
			{
				if (myAction == "TurnOffAttractAutoAim")
				{
					this.attractAutoAim = false;
				}
			}
			else
			{
				this.ToggleSwitch();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Item"))
		{
			this.lastHitByAgent = collidingObject.GetComponent<Item>().owner;
			this.ToggleSwitch();
		}
	}

	public void determineCloserAgent()
	{
		if (this.lastHitByAgent == null)
		{
			float num = 100000f;
			this.lastHitByAgent = this.gc.playerAgent;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				float num2 = Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.tr.position);
				if (num2 < num && !this.gc.playerAgentList[i].ghost && !this.gc.playerAgentList[i].dead)
				{
					num = num2;
					this.lastHitByAgent = this.gc.playerAgentList[i];
				}
			}
		}
	}

	public void ToggleSwitch()
	{
		this.attractAutoAim = false;
		if (!this.switchOn)
		{
			if (this.gc.serverPlayer)
			{
				this.switchOn = true;
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOffAttractAutoAim");
				}
				this.determineCloserAgent();
				base.UseObjectForQuest(this.lastHitByAgent);
				base.interactable = false;
				this.objectSprite.SetHighlight("Off");
				base.DestroyLightReal();
				this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 0);
				if (!base.destroyed || this.destroying)
				{
					if (this.countdownSwitch)
					{
						base.SetObjectSprite("SwitchBasic2Off");
					}
					else
					{
						base.SetObjectSprite("SwitchBasicOff");
					}
					this.gc.audioHandler.Play(this, "ClickButton");
				}
				if (this.countdownSwitch)
				{
					if (!this.countdownSwitchToggled)
					{
						this.gc.spawnerMain.SpawnStatusText(this, "Countdown", "SwitchCountdownStart", "Interface");
						for (int i = 0; i < this.gc.objectRealList.Count; i++)
						{
							ObjectReal objectReal = this.gc.objectRealList[i];
							if (objectReal.objectName == "SwitchBasic" && objectReal.startingChunk == base.startingChunk && !objectReal.destroyed && !objectReal.destroying)
							{
								SwitchBasic switchBasic = (SwitchBasic)objectReal;
								if (!switchBasic.countdownSwitchToggled && !switchBasic.switchOn)
								{
									switchBasic.StartCountdown();
								}
							}
						}
					}
					base.CancelInvoke();
					return;
				}
			}
			else
			{
				this.objectSprite.SetHighlight("Off");
				base.interactable = false;
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "ToggleSwitch");
			}
		}
	}

	public void StartCountdown()
	{
		this.timeCountdownClock = (int)this.timer;
		if (this.timeCountdownClock <= 0)
		{
			this.timer = 20f;
			this.timeCountdownClock = 20;
		}
		this.countdownSwitchToggled = true;
		base.InvokeRepeating("Countdown", 0.01f, 1f);
	}

	public void Countdown()
	{
		if (!this.gc.cinematic)
		{
			string text = this.timeCountdownClock.ToString() ?? "";
			if (this.timeCountdownClock > 0 && !base.destroyed && !this.destroying)
			{
				this.gc.spawnerMain.SpawnStatusText(this, "Countdown", text);
			}
			this.timeCountdownClock--;
			if (this.timeCountdownClock == -1 || base.destroyed)
			{
				base.CancelInvoke();
			}
			if (this.timeCountdownClock == -1 && this.gc.loadComplete && !this.gc.levelTransitioning)
			{
				this.failedUseObject = true;
				base.interactable = false;
				this.objectSprite.SetHighlight("Off");
				this.switchOn = true;
				base.DestroyLightReal();
				if (!base.destroyed || this.destroying)
				{
					base.SetObjectSprite("SwitchBasic2Off");
				}
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		this.ToggleSwitch();
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}
}
