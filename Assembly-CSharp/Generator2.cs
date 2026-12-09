using System;
using System.Collections;
using UnityEngine;

public class Generator2 : ObjectReal
{
	private bool mustSpawnExplosionOnClients;

	public int animateSpriteID;

	public int animateSpriteID2;

	private PlayfieldObject savedDamagerObject;

	private float animationCountdown;

	private int animationFrame;

	public void SetVars()
	{
		base.damageThreshold = 50;
		this.noDestroySound = true;
		this.customShadow = true;
		base.fireProof = true;
		this.electronic = true;
		this.canChargeRobot = true;
		this.canExplosiveStimulate = true;
		this.dontDestroyImmediateOnClient = true;
		this.animates = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.interactable = false;
		}
		this.aimAtObject = true;
		this.hasUpdate = true;
		this.ambientAudio = "OverclockedGeneratorAmbience";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.mustSpawnExplosionOnClients = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
		this.savedDamagerObject = null;
		base.GetComponent<Animator>().enabled = false;
		this.objectSprite.transform.Find("RealSprite").transform.localPosition = Vector3.zero;
		this.objectSprite.transform.Find("RealSprite").transform.localScale = Vector3.one;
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
		Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y + 0.36f, this.tr.position.z);
		base.SpawnParticleEffect("SmokePuffs", vector);
		this.animateSpriteID = this.spr.GetSpriteIdByName("Generator2");
		this.animateSpriteID2 = this.spr.GetSpriteIdByName("Generator2B");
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
		if (this.timer > 0f || this.startedFlashing)
		{
			base.StopInteraction();
			return;
		}
		base.ShowObjectButtons();
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		if (damagerObject != null && base.interactable)
		{
			base.MakeNonFunctional(damagerObject);
			this.timeCountdownClock = (int)this.timer;
			if (this.timeCountdownClock <= 0)
			{
				this.timer = 10f;
				this.timeCountdownClock = 10;
			}
			base.InvokeRepeating("Countdown", 0.01f, 1f);
			base.interactable = false;
			this.savedDamagerObject = damagerObject;
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.inventory.HasItem("Wrench"))
		{
			if (!this.startedFlashing)
			{
				this.buttons.Add("UseWrenchToDetonate");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount.ToString() + ") -30");
				return;
			}
		}
		else
		{
			this.interactingAgent.SayDialogue("CantOperateGenerator");
		}
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText != null && buttonText == "UseWrenchToDetonate")
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Wrench"), 2f, true, "Tampering"));
			return;
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null && myAction == "UseWrenchToDetonate")
		{
			this.UseWrenchToDetonate();
		}
		this.noMoreObjectActions = false;
	}

	public override void FinishedOperating()
	{
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null && invItemName == "Wrench")
		{
			this.UseWrenchToDetonate();
			base.StopInteraction();
		}
	}

	public void UseWrenchToDetonate()
	{
		if (this.gc.serverPlayer)
		{
			this.timer = 10f;
			this.MakeNonFunctional(this.interactingAgent);
			this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 30);
			this.interactingAgent.skillPoints.AddPoints("TamperGeneratorPoints");
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			return;
		}
		base.functional = false;
		this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 30);
		this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToDetonate");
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
			if (this.timeCountdownClock == 0 || this.timeCountdownClock == -1 || base.destroyed)
			{
				base.CancelInvoke();
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= 30f && !this.startedFlashing && base.interactable)
		{
			this.savedDamagerObject = damagerObject;
			this.AboutToExplode(damagerObject);
		}
		float num = (float)base.damageThreshold;
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			this.savedDamagerObject = damagerObject;
			base.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		if (this.gc.serverPlayer && !this.spawnedExplosion)
		{
			this.spawnedExplosion = true;
			Debug.Log("Spawn Generator2 Explosion");
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Huge", false, -1, false, true).noOwnCheck = true;
		}
		this.gc.audioHandler.Stop(this, "GeneratorHiss");
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.invItemName == "Wrench" && this.timer == 0f && !this.startedFlashing;
	}

	public void AboutToExplode(PlayfieldObject damagerObject)
	{
		base.PlayObjectSpriteEffect("FlashingRepeatedly");
		if (this.lastHitByAgent != null)
		{
			this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, null, null, this.lastHitByAgent);
			this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 0);
		}
		ParticleSystem component = this.attachedParticleEffect.GetComponent<ParticleSystem>();
		ParticleSystem.MainModule main = component.main;
		component.Pause();
		main.duration = 0.2f;
		component.Play();
		base.PlayAnim("MachineGoingToExplode", this.gc.playerAgent);
		this.gc.audioHandler.Play(this, "GeneratorHiss");
		this.animator.speed = 1.5f;
		base.RemoveObjectAgent();
		base.cantMakeFollowersAttack = true;
		this.timer = 7f;
		this.MakeNonFunctional(damagerObject);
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
				else
				{
					base.ChangeSpriteByID(this.animateSpriteID);
					this.animationFrame = 0;
				}
				this.animationCountdown = 0.5f;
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
