using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Generator : ObjectReal
{
	private bool mustSpawnExplosionOnClients;

	public int animateSpriteID;

	public int animateSpriteID2;

	private PlayfieldObject savedDamagerObject;

	private float animationCountdown;

	private int animationFrame;

	public void SetVars()
	{
		base.NetworkdamageThreshold = 30;
		this.noDestroySound = true;
		this.customShadow = true;
		base.NetworkfireProof = true;
		this.electronic = true;
		this.dontDestroyImmediateOnClient = true;
		this.animates = true;
		if (this.gc.levelType == "HomeBase")
		{
			base.Networkinteractable = false;
		}
		this.aimAtObject = true;
		this.hasUpdate = true;
		this.ambientAudio = "GeneratorAmbience";
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.mustSpawnExplosionOnClients = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
		this.savedDamagerObject = null;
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
		this.animateSpriteID = this.spr.GetSpriteIdByName("Generator");
		this.animateSpriteID2 = this.spr.GetSpriteIdByName("GeneratorB");
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		if (this.functional)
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
		}
		else
		{
			base.ShowObjectButtons();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		if (damagerObject != null)
		{
			base.MakeNonFunctional(damagerObject);
			this.timer = 10f;
			this.timeCountdownClock = (int)this.timer;
			base.InvokeRepeating("Countdown", 0.01f, 1f);
			base.Networkinteractable = false;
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
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Wrench").invItemCount + ") -30");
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
		if (buttonText != null)
		{
			if (buttonText == "UseWrenchToDetonate")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Wrench"), 2f, true, "Tampering"));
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
			if (myAction == "UseWrenchToDetonate")
			{
				this.UseWrenchToDetonate();
			}
		}
		this.noMoreObjectActions = false;
	}

	public override void FinishedOperating()
	{
		string invItemName = this.operatingItem.invItemName;
		if (invItemName != null)
		{
			if (invItemName == "Wrench")
			{
				this.UseWrenchToDetonate();
				base.StopInteraction();
			}
		}
	}

	public void UseWrenchToDetonate()
	{
		if (this.gc.serverPlayer)
		{
			this.MakeNonFunctional(this.interactingAgent);
			this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.FindItem("Wrench"), 30);
			this.interactingAgent.skillPoints.AddPoints("TamperGeneratorPoints");
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
		}
		else
		{
			base.Networkfunctional = false;
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "UseWrenchToDetonate");
		}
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
			if (this.timeCountdownClock == 0 || this.timeCountdownClock == -1 || this.destroyed)
			{
				base.CancelInvoke();
			}
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= 15f && !this.startedFlashing)
		{
			this.savedDamagerObject = damagerObject;
			base.StartCoroutine(this.AboutToExplode());
		}
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.savedDamagerObject = damagerObject;
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe3()
	{
		if (this.gc.serverPlayer)
		{
			Debug.Log("Spawn Generator Explosion");
			this.gc.spawnerMain.SpawnExplosion(this.savedDamagerObject, this.tr.position, "Big", false, -1, false, base.FindMustSpawnExplosionOnClients(this.savedDamagerObject));
		}
		this.gc.audioHandler.Stop(this, "GeneratorHiss");
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		return myItem.invItemName == "Wrench" && this.timer == 0f && !this.startedFlashing;
	}

	public IEnumerator AboutToExplode()
	{
		base.Networkinteractable = false;
		base.PlayObjectSpriteEffect("FlashingRepeatedly");
		if (this.lastHitByAgent != null)
		{
			this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, null, null, this.lastHitByAgent);
			this.gc.OwnCheck(this.lastHitByAgent, this.go, "Normal", 0);
		}
		if (this.gc.levelType == "Tutorial")
		{
			this.gc.tutorial.noTeleport = true;
		}
		Vector3 particlePosition = new Vector3(this.tr.position.x, this.tr.position.y + 0.36f, this.tr.position.z);
		base.SpawnParticleEffect("Smoke", particlePosition);
		base.PlayAnim("MachineGoingToExplode", this.gc.playerAgent);
		this.gc.audioHandler.Play(this, "GeneratorHiss");
		base.RemoveObjectAgent();
		base.NetworkcantMakeFollowersAttack = true;
		yield return new WaitForSeconds(3f);
		if (!this.destroying)
		{
			this.DestroyMe(this.savedDamagerObject);
		}
		yield break;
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
				if (this.startedFlashing)
				{
					this.DestroyMe(this.savedDamagerObject);
				}
				else
				{
					this.DestroyMe(null);
				}
			}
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
