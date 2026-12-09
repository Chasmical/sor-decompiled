using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class SwitchBasic : ObjectReal
{
	[SyncVar]
	public bool switchOn;

	[SyncVar]
	public bool countdownSwitch;

	public bool countdownSwitchToggled;

	public bool setCountdown;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 30;
		this.usable = true;
		this.customShadow = true;
		this.animates = true;
		this.pickUppable = false;
		base.NetworkfireProof = true;
		this.attractAutoAim = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.NetworkswitchOn = false;
		this.NetworkcountdownSwitch = false;
		this.countdownSwitchToggled = false;
		this.setCountdown = false;
		base.CancelInvoke();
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
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		if (!this.setCountdown)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			if (this.gc.percentChance(33))
			{
				this.NetworkcountdownSwitch = true;
			}
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectName == "SwitchBasic" && objectReal.startingChunk == this.startingChunk)
				{
					SwitchBasic switchBasic = (SwitchBasic)objectReal;
					switchBasic.setCountdown = true;
					switchBasic.NetworkcountdownSwitch = this.countdownSwitch;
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
		while (this.useForQuest == null && !this.destroyed && this.go.activeSelf)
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
				this.NetworkswitchOn = true;
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "TurnOffAttractAutoAim");
				}
				this.determineCloserAgent();
				base.UseObjectForQuest(this.lastHitByAgent);
				base.Networkinteractable = false;
				this.objectSprite.SetHighlight("Off");
				base.DestroyLightReal();
				this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 0);
				if (!this.destroyed || this.destroying)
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
						this.gc.spawnerMain.SpawnStatusText(this, "Countdown", this.gc.nameDB.GetName("SwitchCountdownStart", "Interface"));
						for (int i = 0; i < this.gc.objectRealList.Count; i++)
						{
							ObjectReal objectReal = this.gc.objectRealList[i];
							if (objectReal.objectName == "SwitchBasic" && objectReal.startingChunk == this.startingChunk && !objectReal.destroyed && !objectReal.destroying)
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
				}
			}
			else
			{
				this.objectSprite.SetHighlight("Off");
				base.Networkinteractable = false;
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
			string text = this.timeCountdownClock + string.Empty;
			if (this.timeCountdownClock > 0 && !this.destroyed && !this.destroying)
			{
				this.gc.spawnerMain.SpawnStatusText(this, "Countdown", text);
			}
			this.timeCountdownClock--;
			if (this.timeCountdownClock == -1 || this.destroyed)
			{
				base.CancelInvoke();
			}
			if (this.timeCountdownClock == -1 && this.gc.loadComplete && !this.gc.levelTransitioning)
			{
				this.failedUseObject = true;
				base.Networkinteractable = false;
				this.objectSprite.SetHighlight("Off");
				base.DestroyLightReal();
				if (!this.destroyed || this.destroying)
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	private void UNetVersion()
	{
	}

	public bool NetworkswitchOn
	{
		get
		{
			return this.switchOn;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.switchOn, 1048576U);
		}
	}

	public bool NetworkcountdownSwitch
	{
		get
		{
			return this.countdownSwitch;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.countdownSwitch, 2097152U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.switchOn);
			writer.Write(this.countdownSwitch);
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
			writer.Write(this.switchOn);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.countdownSwitch);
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
			this.switchOn = reader.ReadBoolean();
			this.countdownSwitch = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.switchOn = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.countdownSwitch = reader.ReadBoolean();
		}
	}
}
