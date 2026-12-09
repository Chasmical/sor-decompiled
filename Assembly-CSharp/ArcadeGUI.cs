using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ArcadeGUI : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public Agent agent;

	public Canvas canvas;

	public string gameState;

	private float countdownTime;

	private string countdownTimeSeconds;

	public float gameTimeOut;

	public float gameTimeOutStandard;

	private bool canJoin;

	public GameObject pressStartHolder;

	public GameObject continueHolder;

	public GameObject characterSelectHolder;

	private string pressStartMessage;

	private string waitMessage;

	private string continueMessage;

	public Text pressStartText;

	public Text continueText;

	public Text continueCountText;

	public Text bigPressStartText;

	public List<Trait> savedTraits = new List<Trait>();

	private bool restartingDemo;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.canvas = base.GetComponent<Canvas>();
		this.pressStartHolder = this.tr.Find("PressStart").gameObject;
		this.continueHolder = this.tr.Find("Continue").gameObject;
		this.characterSelectHolder = this.tr.Find("CharacterSelect").gameObject;
		this.pressStartText = this.pressStartHolder.transform.Find("PressStartText").GetComponent<Text>();
		this.continueText = this.continueHolder.transform.Find("ContinueText").GetComponent<Text>();
		this.continueCountText = this.continueHolder.transform.Find("ContinueCountText").GetComponent<Text>();
		this.pressStartMessage = this.gc.nameDB.GetName("PressStart", "Interface") + " - " + this.gc.nameDB.GetName("ArcadeFreePlay", "Interface");
		this.waitMessage = this.gc.nameDB.GetName("ArcadeWait", "Interface");
		this.continueMessage = this.gc.nameDB.GetName("ArcadeContinue", "Interface");
		this.pressStartText.text = this.pressStartMessage;
		this.continueText.text = this.continueMessage;
		this.bigPressStartText = this.gc.mainGUI.transform.Find("PressStart").GetComponent<Text>();
		this.gameTimeOutStandard = 60f;
	}

	public void RealStart()
	{
		this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
		if (this.agent.isPlayer == 1)
		{
			this.tr.localPosition = new Vector2(-480f, -115f);
			this.pressStartText.transform.localPosition = new Vector2(-174f, 140f);
		}
		if (this.agent.isPlayer == 2)
		{
			this.tr.localPosition = new Vector2(480f, -115f);
			this.pressStartText.transform.localPosition = new Vector2(156f, 140f);
		}
		if (this.agent.isPlayer == 3)
		{
			this.tr.localPosition = new Vector2(-480f, -655f);
			this.pressStartText.transform.localPosition = new Vector2(-174f, -310f);
		}
		if (this.agent.isPlayer == 4)
		{
			this.tr.localPosition = new Vector2(480f, -655f);
			this.pressStartText.transform.localPosition = new Vector2(156f, -310f);
		}
		this.CloseCharacterSelect();
		this.CloseContinue();
		this.OpenPressStart();
		if (this.gc.levelType == "Attract")
		{
			this.RemovePlayer();
		}
		else
		{
			base.StartCoroutine(this.WaitForLoadComplete());
		}
	}

	private IEnumerator WaitForLoadComplete()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (!this.gc.arcadeMode)
		{
			if (this.gc.sessionDataBig.threePlayer && this.agent.isPlayer == 4)
			{
				this.RemovePlayer();
				this.agent.mainGUI.HideToolbarAndOtherInfo();
			}
		}
		else
		{
			if (this.agent.isPlayer == 1)
			{
				bool flag = true;
				for (int i = 0; i < this.gc.sessionData.fourPlayerActive.Length; i++)
				{
					if (this.gc.sessionData.fourPlayerActive[i])
					{
						flag = false;
					}
				}
				if ((flag && this.gc.sessionDataBig.fourPlayerStarted == 0) || this.gc.sessionDataBig.fourPlayerStarted == 1)
				{
					this.RemovePlayer();
					this.ClosePressStart();
					if (this.gc.arcadeMode)
					{
						this.OpenCharacterSelect();
					}
				}
				else if (this.gc.sessionData.fourPlayerActive[this.agent.isPlayer - 1])
				{
					this.ClosePressStart();
					this.StartGame();
				}
				else
				{
					this.RemovePlayer();
					this.agent.mainGUI.HideToolbarAndOtherInfo();
				}
			}
			else if (this.gc.sessionDataBig.fourPlayerStarted == this.agent.isPlayer)
			{
				this.RemovePlayer();
				this.ClosePressStart();
				this.OpenCharacterSelect();
				this.agent.mainGUI.HideToolbarAndOtherInfo();
			}
			else if (this.gc.sessionData.fourPlayerActive[this.agent.isPlayer - 1])
			{
				this.ClosePressStart();
				this.StartGame();
			}
			else
			{
				this.RemovePlayer();
				this.agent.mainGUI.HideToolbarAndOtherInfo();
			}
			Agent newCameraAgent = this.CanGiveCamera(true);
			if (newCameraAgent != null)
			{
				this.gc.cameraScript.playerAgent = newCameraAgent;
			}
			yield return null;
			this.gc.sessionDataBig.fourPlayerStarted = 0;
		}
		yield break;
	}

	public void OpenPressStart()
	{
		Debug.Log("OPEN PRESS START");
		if (this.gc.arcadeMode)
		{
			this.pressStartHolder.SetActive(true);
		}
		else
		{
			this.pressStartHolder.SetActive(false);
		}
		this.gameState = "PressStart";
	}

	public void ClosePressStart()
	{
		this.pressStartHolder.SetActive(false);
	}

	public void OpenContinue()
	{
		Debug.Log("OPEN CONTINUE");
		this.continueHolder.SetActive(true);
		this.countdownTime = 10.999f;
		this.continueCountText.text = 10 + string.Empty;
		this.gameState = "Continue";
	}

	public void CloseContinue()
	{
		this.continueHolder.SetActive(false);
	}

	public void OpenCharacterSelect()
	{
		this.characterSelectHolder.SetActive(true);
		this.countdownTime = 0f;
		this.gameState = "CharacterSelect";
		this.AddPlayer();
		this.agent.mainGUI.ShowScrollingMenuPersonal("CharacterSelect", null);
	}

	public void CloseCharacterSelect()
	{
		this.agent.mainGUI.HideScrollingMenuPersonal();
	}

	public void StartGame()
	{
		this.CloseCharacterSelect();
		this.gameState = "InGame";
		this.agent.disappearedArcade = false;
		this.gc.sessionData.fourPlayerActive[this.agent.isPlayer - 1] = true;
		this.agent.mainGUI.ShowToolbarAndOtherInfo();
		this.gameTimeOut = this.gameTimeOutStandard;
	}

	public void EndGame()
	{
		Debug.Log("END GAME");
		if (this.agent.suicided)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				base.StartCoroutine(this.gc.mainGUI.questNotification.Dead());
				this.gc.playerAgentList[i].stopTime = true;
				this.gc.playerAgentList[i].fakeDead = false;
				this.agent.disappearedArcade = true;
			}
		}
		else
		{
			for (int j = 0; j < this.agent.statusEffects.TraitList.Count; j++)
			{
				Trait trait = this.agent.statusEffects.TraitList[j];
				if (trait.addedInGame)
				{
					this.savedTraits.Add(trait);
				}
			}
			this.agent.disappearedArcade = true;
			this.gc.sessionData.fourPlayerActive[this.agent.isPlayer - 1] = false;
			this.agent.mainGUI.HideToolbarAndOtherInfo();
			this.OpenContinue();
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				Agent agent = this.gc.playerAgentList[k];
				if (!agent.dead && !agent.ghost && !agent.disappearedArcade && !agent.finishedLevel)
				{
					this.gc.cameraScript.playerAgent = this.gc.playerAgentList[k];
					break;
				}
			}
			Agent agent2 = this.CanGiveCamera(true);
			if (agent2 != null)
			{
				this.gc.cameraScript.playerAgent = agent2;
				this.gc.cameraScript.fastLerpTime = 1f;
			}
		}
	}

	public Agent CanGiveCamera()
	{
		return this.CanGiveCamera(false);
	}

	public Agent CanGiveCamera(bool fromHere)
	{
		bool flag = true;
		if (this.gc.cameraScript.playerAgent != null && fromHere)
		{
			Agent playerAgent = this.gc.cameraScript.playerAgent;
			if (!playerAgent.dead && !playerAgent.ghost && !playerAgent.disappearedArcade && !playerAgent.finishedLevel)
			{
				return null;
			}
		}
		if (flag)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent != this.agent && !agent.dead && !agent.ghost && !agent.disappearedArcade && !agent.finishedLevel)
				{
					return this.gc.playerAgentList[i];
				}
			}
		}
		return null;
	}

	public void TimedOut()
	{
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		this.gc.audioHandler.Play(this.agent, "Spawn");
		this.agent.mainGUI.HideEverything();
		this.CloseCharacterSelect();
		this.agent.mainGUI.HideToolbarAndOtherInfo();
		this.CloseContinue();
		this.OpenPressStart();
		this.RemovePlayer();
	}

	public void AddPlayer()
	{
		this.agent.inactivePlayer = false;
		if (!this.gc.playerAgentList.Contains(this.agent))
		{
			this.gc.playerAgentList.Add(this.agent);
		}
	}

	public void RemovePlayer()
	{
		this.gc.sessionData.ClearDataIndividual(this.agent.isPlayer);
		this.agent.skillPoints.levelsGained = 0;
		this.gc.sessionData.levelsGained[this.agent.isPlayer] = 0;
		this.savedTraits.Clear();
		this.agent.inactivePlayer = true;
		this.agent.disappearedArcade = true;
		this.gc.sessionData.fourPlayerActive[this.agent.isPlayer - 1] = false;
		this.agent.SetInvisible(true);
		this.agent.statusEffects.Disappear(true);
		if (this.gc.serverPlayer && this.agent.danger != null)
		{
			this.agent.danger.DestroyLate();
		}
		this.agent.dead = true;
		this.gc.playerAgentList.Remove(this.agent);
		Agent agent = this.CanGiveCamera(true);
		if (agent != null)
		{
			this.gc.cameraScript.playerAgent = agent;
			this.gc.cameraScript.fastLerpTime = 1f;
		}
		Debug.Log("REMOVE PLAYER");
	}

	public void SelectedCharacter(string characterClass)
	{
		this.CloseCharacterSelect();
		Agent agent = null;
		float num = 10000f;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent2 = this.gc.playerAgentList[i];
			float num2 = Vector2.Distance(this.gc.cameraScript.tr.position, agent2.tr.position);
			if (num2 < num)
			{
				num = num2;
				agent = agent2;
			}
		}
		if (agent != null)
		{
			this.agent.tr.position = this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 1.28f, true, false);
		}
		base.StartCoroutine(this.SelectedCharacter2(characterClass));
	}

	public IEnumerator SelectedCharacter2(string characterClass)
	{
		yield return null;
		this.agent.RevertAllVars();
		this.agent.statusEffects.RemoveAllStatusEffects();
		this.agent.statusEffects.RemoveAllTraits();
		if (!this.gc.debugMode)
		{
			this.agent.inventory.ClearInventory(true);
		}
		this.agent.inventory.equippedWeapon = this.agent.inventory.fist;
		this.agent.inventory.equippedSpecialAbility = null;
		this.agent.inventory.equippedArmor = null;
		this.agent.inventory.equippedArmorHead = null;
		this.agent.inventory.defaultArmorHead = null;
		this.agent.inventory.startingHeadPiece = string.Empty;
		this.agent.inventory.buffDisplay.RemoveArmor("Armor");
		this.agent.inventory.buffDisplay.RemoveArmor("ArmorHead");
		this.agent.inventory.buffDisplay.RemoveSpecialAbility();
		this.agent.inventory.equippedSpecialAbility = null;
		this.agent.statusEffects.Reappear();
		this.agent.gun.enabled = true;
		this.agent.melee.enabled = true;
		this.agent.bulletsCanPass = false;
		this.agent.meleeCanPass = false;
		this.agent.FindSpeed();
		if (this.agent.FellInHole())
		{
			this.agent.SetOverHole(false);
			this.agent.fellInHole = false;
			this.agent.fellInHoleLocal = false;
			this.agent.agentHitboxScript.PlayWholeBodyAnim("Dead");
		}
		this.agent.cantShowHealthBar = 1f;
		this.agent.objectSprite.SetRenderer("Off");
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		if (this.agent.lightReal != null)
		{
			this.agent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
		}
		this.agent.EnableColliderIfPossible();
		this.agent.sprTr.GetComponent<BoxCollider2D>().enabled = true;
		this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
		this.agent.agentMouseBox.GetComponent<BoxCollider2D>().enabled = true;
		this.agent.disappeared = false;
		this.agent.agentSpriteTransform.gameObject.SetActive(true);
		this.agent.agentHitboxScript.shadowGO.SetActive(true);
		if (this.agent.lightReal != null)
		{
			this.agent.lightReal.gameObject.SetActive(true);
		}
		this.agent.playerIdentifier.SetActive(true);
		this.agent.interactionHelper.gameObject.SetActive(true);
		this.agent.knockedOut = false;
		this.agent.knockedOutLocal = false;
		this.gc.tileInfo.DirtyWalls();
		this.agent.agentHitboxScript.wholeBodyMode = 1;
		this.agent.StartCoroutine(this.agent.JustSpawnedFourPlayer());
		this.agent.relationships.RelList.Clear();
		this.agent.relationships.RelList2.Clear();
		for (int i = 0; i < 150; i++)
		{
			this.agent.relationships.RelList2.Add(new Relationship());
		}
		this.agent.relationships.ResetAllRelationships();
		this.agent.relationships.SetupRelationshipList();
		this.agent.relationships.hateList.Clear();
		this.agent.relationships.loyalList.Clear();
		this.agent.relationships.alignedList.Clear();
		this.agent.relationships.alignedLoyalList.Clear();
		this.agent.agentHitboxScript.hasSetup = false;
		this.gc.spawnerMain.TransformAgent(this.agent, characterClass);
		this.agent.agentSpriteTransform.gameObject.SetActive(true);
		this.agent.agentHitboxScript.hasSetup = false;
		this.agent.agentHitboxScript.StartSetup2();
		this.agent.agentHitboxScript.prevDir = string.Empty;
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
		this.gc.audioHandler.Play(this.agent, "Spawn");
		this.agent.StartCoroutine(this.agent.DisplayPlayerIndicator(2f));
		this.agent.playerIndicator.tr.position = new Vector3(this.agent.tr.position.x, this.agent.tr.position.y + 0.64f, -9f);
		this.agent.objectSprite.agentColorDirty = true;
		for (int j = 0; j < this.savedTraits.Count; j++)
		{
			if (!this.agent.statusEffects.hasTrait(this.savedTraits[j].traitName))
			{
				this.agent.statusEffects.AddTrait(this.savedTraits[j].traitName);
				for (int k = 0; k < this.agent.statusEffects.TraitList.Count; k++)
				{
					Trait trait = this.agent.statusEffects.TraitList[k];
					if (trait.traitName == this.savedTraits[j].traitName)
					{
						trait.addedInGame = true;
					}
				}
			}
		}
		this.savedTraits.Clear();
		if (this.CanGiveCamera(true) == null)
		{
			this.gc.cameraScript.playerAgent = this.agent;
			this.gc.cameraScript.fastLerpTime = 1f;
		}
		this.StartGame();
		yield break;
	}

	private bool CanJoinGame()
	{
		if (!this.gc.arcadeMode)
		{
			return false;
		}
		bool flag = true;
		bool flag2 = false;
		if (this.gc.playerAgentList.Count == 0)
		{
			flag = false;
		}
		else
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (!this.gc.playerAgentList[i].finishedLevel)
				{
					flag = false;
				}
				if (this.gc.playerAgentList[i].suicided)
				{
					flag2 = true;
				}
			}
		}
		if (!this.gc.loadComplete || flag || this.gc.mainGUI.openedQuestSheet || flag2 || this.gc.menuGUI.onMenu)
		{
			this.pressStartText.text = this.waitMessage;
			return false;
		}
		return true;
	}

	public void SetTextColor()
	{
		float num = 0f;
		switch (this.agent.isPlayer)
		{
		case 1:
			num = 0.525f;
			break;
		case 2:
			num = 0.305f;
			break;
		case 3:
			num = 0.825f;
			break;
		case 4:
			num = 0.12f;
			break;
		}
		float num2 = 1f;
		float num3 = Mathf.Sin(num2 * Time.realtimeSinceStartup * 5f);
		if (this.gc.levelType == "Attract" && this.agent.isPlayer == 1)
		{
			num = 0.12f;
			this.bigPressStartText.color = HSBColor.ToColor(new HSBColor(num, 1f * ((num3 + 1f) / 2f), 1f));
		}
		this.pressStartText.color = HSBColor.ToColor(new HSBColor(num, 1f * ((num3 + 1f) / 2f), 1f));
		this.continueText.color = this.pressStartText.color;
		this.continueCountText.color = this.pressStartText.color;
	}

	private void Update()
	{
		if (this.agent == null || !this.canvas.enabled)
		{
			return;
		}
		this.SetTextColor();
		if (this.gc.fourPlayerMode)
		{
			if (this.gc.demoMode && this.agent.isPlayer == 1 && this.gc.loadComplete && !this.gc.loadLevel.recentlyStartedLevel && !this.gc.levelTransitioning && !this.gc.loadLevel.restartingGame && this.gc.playerAgentList.Count == 0 && this.gc.levelType != "Attract" && !this.restartingDemo)
			{
				this.restartingDemo = true;
				this.gc.loadLevel.RestartGame(201);
			}
			if (this.gameState == "PressStart")
			{
				if (this.CanJoinGame())
				{
					this.pressStartText.text = this.pressStartMessage;
					this.canJoin = true;
					if (this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButtonDown(this.gc.playerControl.menuJStr[this.agent.isPlayer - 1]))
					{
						if (this.gc.levelType == "Attract")
						{
							this.gc.sessionDataBig.fourPlayerStarted = this.agent.isPlayer;
							this.gc.sessionDataBig.nextLevelType = string.Empty;
							this.gc.menuGUI.PressedStartGame(1);
						}
						else
						{
							this.ClosePressStart();
							this.OpenCharacterSelect();
						}
					}
				}
				else
				{
					this.pressStartText.text = this.waitMessage;
				}
			}
			else if (this.gameState == "Continue")
			{
				if (this.CanJoinGame())
				{
					if (this.countdownTime > 0f)
					{
						if (Time.timeScale != 0f)
						{
							this.countdownTime -= Time.deltaTime * (1f / Time.timeScale);
						}
						this.countdownTimeSeconds = Mathf.Floor(this.countdownTime % 60f).ToString();
						this.continueCountText.text = this.countdownTimeSeconds + string.Empty;
						if (this.countdownTime <= 0f)
						{
							this.CloseContinue();
							this.OpenPressStart();
							this.RemovePlayer();
						}
						else if (this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButtonDown(this.gc.playerControl.menuJStr[this.agent.isPlayer - 1]) || this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButtonDown(this.gc.playerControl.interactStr[this.agent.isPlayer - 1]))
						{
							this.CloseContinue();
							this.OpenCharacterSelect();
						}
					}
				}
				else
				{
					this.pressStartText.text = this.waitMessage;
				}
			}
			else if (!(this.gameState == "CharacterSelect"))
			{
				if (this.gameState == "InGame" && !this.agent.finishedLevel && this.gc.demoMode)
				{
					if (Time.timeScale != 0f)
					{
						this.gameTimeOut -= Time.deltaTime * (1f / Time.timeScale);
					}
					if (this.gameTimeOut <= 0f)
					{
						this.TimedOut();
					}
				}
			}
		}
	}
}
