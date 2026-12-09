using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class Television : ObjectReal
{
	public bool doAnimate;

	public int animateSpriteID;

	public int animateSpriteID2;

	private bool isHighVolume;

	private float animationCountdown;

	private int animationFrame;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.Networkinteractable = false;
		base.Networkhackable = true;
		this.pickUppable = true;
		base.NetworkdamageThreshold = 15;
		this.customShadow = true;
		this.electronic = true;
		this.animates = true;
		this.hasUpdate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.isHighVolume = false;
		this.doAnimate = false;
		this.animateSpriteID = 0;
		this.animateSpriteID2 = 0;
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
		base.StartCoroutine(this.SetAnimationFrames());
	}

	private IEnumerator SetAnimationFrames()
	{
		while (this.direction == string.Empty)
		{
			yield return null;
		}
		if (this.direction != "N")
		{
			this.doAnimate = true;
			string text = string.Empty;
			if (this.direction == "E" || this.direction == "W")
			{
				text = this.direction;
			}
			this.animateSpriteID = this.spr.GetSpriteIdByName("Television" + text);
			this.animateSpriteID2 = this.spr.GetSpriteIdByName("Television" + text + "2");
		}
		yield break;
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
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
		if (!this.isHighVolume && this.gc.levelType != "Tutorial")
		{
			this.buttons.Add("IncreaseVolume");
		}
		this.buttons.Add("BlowUpTelevision");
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
			if (buttonText == "BlowUpTelevision")
			{
				this.BlowUpTelevision(this.interactingAgent);
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.TargetSomething();
					for (int i = 0; i < this.gc.objectRealList.Count; i++)
					{
						if (this.gc.objectRealList[i].objectName == "Computer")
						{
							Computer component = this.gc.objectRealList[i].GetComponent<Computer>();
							component.openedTutorialDoor = true;
						}
					}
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
			if (!(myAction == "IncreaseVolume"))
			{
				if (myAction == "BlowUpTelevision")
				{
					this.BlowUpTelevision(causerAgent);
				}
			}
			else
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

	public void BlowUpTelevision(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			bool flag = false;
			if (causerAgent != null && causerAgent.isPlayer > 0 && !causerAgent.localPlayer)
			{
				flag = true;
			}
			Explosion explosion = this.gc.spawnerMain.SpawnExplosion(this.interactingAgent, this.tr.position, "Normal", false, -1, false, flag);
			explosion.realSource = this;
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "BlowUpTelevision");
		}
		if (this.gc.levelType == "Tutorial")
		{
			this.gc.tutorial.BlewUpTV();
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

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public void AnimationSequence()
	{
		if (!this.destroying && this.activeObject && !this.notInOriginalLocation && this.spawnedShadow && this.onCamera)
		{
			this.animationCountdown -= Time.deltaTime;
			if (this.animationCountdown <= 0f)
			{
				if (this.animationFrame == 0 && this.functional)
				{
					base.ChangeSpriteByID(this.animateSpriteID2);
					this.animationFrame = 1;
				}
				else
				{
					base.ChangeSpriteByID(this.animateSpriteID);
					this.animationFrame = 0;
				}
				this.animationCountdown = 0.1f;
			}
		}
	}

	public override void ObjectUpdate()
	{
		if (this.doAnimate)
		{
			this.AnimationSequence();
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
