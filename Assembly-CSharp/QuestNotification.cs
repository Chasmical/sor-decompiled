using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class QuestNotification : MonoBehaviour
{
	private GameController gc;

	private Transform tr;

	public Transform textHolder;

	public Transform background;

	public Image backgroundImage;

	public Text myText;

	public Text myText2;

	public float textTimer;

	public Animator animator;

	public Animator backgroundAnimator;

	public Image itemImage;

	public Text rewardText;

	public Text rewardItemText;

	public Text rewardPlayerIdentifier;

	public Text itemCountText;

	public Text extraText;

	public Transform extraTextGamepad;

	public Text extraTextGamepad1;

	public Text extraTextGamepad2;

	public Image extraTextGamepadImage1;

	public Image extraTextGamepadImage2;

	public bool messageOnScreen;

	public bool showedFloorComplete;

	public bool deathAnimationComplete;

	public bool deathSequenceBegan;

	public bool gameIsOver;

	public int continues;

	public bool showedLevelStart;

	public bool showingLevelFeeling;

	public bool canStopAnim;

	public bool showingWinMessage;

	public bool showingBigQuestCompleteMessage;

	public bool showedBigQuestCompleteMessage;

	public bool showingSoon;

	public int setContinues;

	public GameObject blocker;

	public CanvasGroup canvasGroup;

	public Vector3 myTextPosition;

	public Vector3 myText2Position;

	public Vector3 itemImagePosition;

	public Vector3 itemCountTextPosition;

	public Vector3 rewardTextPosition;

	public Vector3 rewardItemTextPosition;

	public Vector3 rewardPlayerIdentifierPosition;

	public Vector3 extraTextPosition;

	public Vector3 extraTextGamepad1Position;

	public Vector3 extraTextGamepad2Position;

	public Vector3 extraTextGamepadImage1Position;

	public Vector3 extraTextGamepadImage2Position;

	public string curAnim;

	public int addTimeForNotifications;

	private bool fadingOut;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.textHolder = this.tr.Find("QuestNotificationTextHolder").transform;
		this.background = this.tr.Find("QuestNotificationBackground").transform;
		this.backgroundImage = this.background.GetComponent<Image>();
		this.myText = this.textHolder.Find("QuestNotificationText").GetComponent<Text>();
		this.myText2 = this.textHolder.Find("QuestNotificationText2").GetComponent<Text>();
		this.animator = base.GetComponent<Animator>();
		this.rewardText = this.textHolder.Find("QuestNotificationRewardText").GetComponent<Text>();
		this.itemImage = this.textHolder.Find("QuestNotificationRewardImage").GetComponent<Image>();
		this.itemCountText = this.textHolder.Find("QuestNotificationRewardCount").GetComponent<Text>();
		this.rewardItemText = this.textHolder.Find("QuestNotificationRewardItemText").GetComponent<Text>();
		this.rewardPlayerIdentifier = this.textHolder.Find("QuestNotificationRewardPlayerIdentifier").GetComponent<Text>();
		this.extraText = this.textHolder.Find("QuestNotificationExtraText").GetComponent<Text>();
		this.extraTextGamepad = this.textHolder.Find("QuestNotificationExtraTextGamepad").transform;
		this.extraTextGamepad1 = this.extraTextGamepad.Find("Text1").GetComponent<Text>();
		this.extraTextGamepad2 = this.extraTextGamepad.Find("Text2").GetComponent<Text>();
		this.extraTextGamepadImage1 = this.extraTextGamepad.Find("Image1").GetComponent<Image>();
		this.extraTextGamepadImage2 = this.extraTextGamepad.Find("Image2").GetComponent<Image>();
		this.blocker = this.tr.Find("Blocker").gameObject;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.myTextPosition = this.myText.transform.localPosition;
		this.myText2Position = this.myText2.transform.localPosition;
		this.itemImagePosition = this.itemImage.transform.localPosition;
		this.itemCountTextPosition = this.itemCountText.transform.localPosition;
		this.rewardTextPosition = this.rewardText.transform.localPosition;
		this.rewardItemTextPosition = this.rewardItemText.transform.localPosition;
		this.rewardPlayerIdentifierPosition = this.rewardPlayerIdentifier.transform.localPosition;
		this.extraTextPosition = this.extraText.transform.localPosition;
		this.extraTextGamepad1Position = this.extraTextGamepad1.transform.localPosition;
		this.extraTextGamepad2Position = this.extraTextGamepad2.transform.localPosition;
		this.extraTextGamepadImage1Position = this.extraTextGamepadImage1.transform.localPosition;
		this.extraTextGamepadImage2Position = this.extraTextGamepadImage2.transform.localPosition;
		this.setContinues = -99;
		base.gameObject.SetActive(false);
	}

	public bool CanDisplayNotification()
	{
		if (this.gameIsOver || !this.gc.loadComplete || this.gc.levelTransitioning)
		{
			return false;
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
		{
			return !this.gc.playerAgent.dead || this.gc.playerAgent.fakeDead || this.gc.playerAgent.resurrect;
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if ((!this.gc.playerAgentList[i].dead || this.gc.playerAgentList[i].fakeDead || this.gc.playerAgentList[i].resurrect) && !this.gc.playerAgentList[i].ghost)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerator MissionComplete(InvItem reward1, InvItem reward2, Agent completedAgent, Quest myQuest)
	{
		this.showingSoon = true;
		if (this.gc.multiplayerMode)
		{
			yield return null;
			if (!this.gameIsOver)
			{
				completedAgent.objectMult.SendChatAnnouncement("CompletedQuest", myQuest.questType, reward1.invItemName, reward1.invItemCount);
				this.gc.audioHandler.Play(completedAgent, "QuestComplete");
				if (this.gc.quests.floorComplete && !this.showedFloorComplete && this.gc.levelType != "Tutorial")
				{
					this.showedFloorComplete = true;
					this.gc.StartCoroutine(this.gc.mainGUI.questNotification.FloorComplete());
				}
			}
		}
		else
		{
			if (this.gc.multiplayerMode && this.gc.serverPlayer && this.CanDisplayNotification())
			{
				this.gc.playerAgent.objectMult.PlayQuestNotification("MissionComplete", myQuest, completedAgent, string.Empty);
			}
			while (!this.showedLevelStart)
			{
				yield return null;
			}
			if (this.messageOnScreen)
			{
				while (this.messageOnScreen)
				{
					yield return null;
				}
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
				if (this.messageOnScreen)
				{
					while (this.messageOnScreen)
					{
						yield return null;
					}
					if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
					{
						yield return new WaitForSeconds(0.2f);
					}
					if (this.messageOnScreen)
					{
						while (this.messageOnScreen)
						{
							yield return null;
						}
						if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
						{
							yield return new WaitForSeconds(0.2f);
						}
					}
				}
			}
			else
			{
				this.messageOnScreen = true;
				bool someoneOpenedQuestSheet = false;
				if (this.gc.mainGUI.openedQuestSheet)
				{
					someoneOpenedQuestSheet = true;
				}
				if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.mainGUI2.openedQuestSheet)
				{
					someoneOpenedQuestSheet = true;
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.gc.mainGUI3.openedQuestSheet)
					{
						someoneOpenedQuestSheet = true;
					}
					if (this.gc.mainGUI4.openedQuestSheet)
					{
						someoneOpenedQuestSheet = true;
					}
				}
				if (someoneOpenedQuestSheet)
				{
					yield return null;
				}
				else if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					bool someoneShowingInterface = false;
					if (this.gc.mainGUI.showingInterface)
					{
						someoneShowingInterface = true;
					}
					if (this.gc.coopMode)
					{
						if (this.gc.mainGUI2.showingInterface)
						{
							someoneShowingInterface = true;
						}
						if (this.gc.fourPlayerMode)
						{
							if (this.gc.mainGUI3.showingInterface)
							{
								someoneShowingInterface = true;
							}
							if (this.gc.mainGUI4.showingInterface)
							{
								someoneShowingInterface = true;
							}
						}
					}
					if (someoneShowingInterface)
					{
						yield return new WaitForSeconds(0.04f);
					}
					else
					{
						yield return new WaitForSeconds(0.2f);
					}
				}
			}
			if (this.gc.mainGUI.interfaceAnimsPlaying != 0)
			{
				while (this.gc.mainGUI.interfaceAnimsPlaying != 0)
				{
					yield return null;
				}
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				while (this.gc.mainGUI2.interfaceAnimsPlaying != 0)
				{
					yield return null;
				}
				if (this.gc.fourPlayerMode)
				{
					while (this.gc.mainGUI3.interfaceAnimsPlaying != 0)
					{
						yield return null;
					}
					while (this.gc.mainGUI4.interfaceAnimsPlaying != 0)
					{
						yield return null;
					}
				}
			}
			if (this.CanDisplayNotification())
			{
				this.messageOnScreen = true;
				this.curAnim = "MissionComplete";
				this.gc.mainGUI.HideExtraInfoAndMinimap();
				this.textHolder.localPosition = new Vector3(-4000f, -42f, this.textHolder.localPosition.z);
				this.backgroundImage.color = new Color32(0, 0, 0, 0);
				base.gameObject.SetActive(true);
				this.canvasGroup.alpha = 1f;
				this.blocker.SetActive(true);
				this.myText.gameObject.SetActive(true);
				this.myText.text = this.gc.nameDB.GetName("MissionComplete", "Interface");
				this.rewardText.text = this.gc.nameDB.GetName("Reward", "Interface");
				this.myText2.gameObject.SetActive(false);
				this.rewardText.gameObject.SetActive(true);
				this.itemImage.gameObject.SetActive(true);
				if (reward1 != null)
				{
					this.itemImage.sprite = reward1.itemIcon;
					this.rewardItemText.gameObject.SetActive(true);
					this.rewardItemText.text = reward1.invItemRealName;
					if (reward1.invItemCount > 1 && !reward1.isArmor && !reward1.isArmorHead && reward1.itemType != "WeaponMelee")
					{
						this.itemCountText.gameObject.SetActive(false);
						Text text = this.rewardItemText;
						string text2 = text.text;
						text.text = string.Concat(new object[] { text2, " (", reward1.invItemCount, ")" });
					}
					else
					{
						this.itemCountText.gameObject.SetActive(false);
					}
				}
				if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
				{
					this.rewardPlayerIdentifier.gameObject.SetActive(false);
				}
				else if (this.gc.multiplayerMode)
				{
					this.rewardPlayerIdentifier.gameObject.SetActive(true);
					if (completedAgent.playerColor == 1)
					{
						this.rewardPlayerIdentifier.text = "<color=cyan>" + completedAgent.playerUniqueID + "</color>";
					}
					else if (completedAgent.playerColor == 2)
					{
						this.rewardPlayerIdentifier.text = "<color=lime>" + completedAgent.playerUniqueID + "</color>";
					}
					else if (completedAgent.playerColor == 3)
					{
						this.rewardPlayerIdentifier.text = "<color=magenta>" + completedAgent.playerUniqueID + "</color>";
					}
					else if (completedAgent.playerColor == 4)
					{
						this.rewardPlayerIdentifier.text = "<color=orange>" + completedAgent.playerUniqueID + "</color>";
					}
				}
				else
				{
					this.rewardPlayerIdentifier.gameObject.SetActive(true);
					if (completedAgent == this.gc.playerAgent)
					{
						this.rewardPlayerIdentifier.text = "<color=cyan>" + this.gc.nameDB.GetName("Player1", "Interface") + "</color>";
					}
					else if (completedAgent == this.gc.playerAgent2)
					{
						this.rewardPlayerIdentifier.text = "<color=lime>" + this.gc.nameDB.GetName("Player2", "Interface") + "</color>";
					}
					else if (completedAgent == this.gc.playerAgent3)
					{
						this.rewardPlayerIdentifier.text = "<color=magenta>" + this.gc.nameDB.GetName("Player3", "Interface") + "</color>";
					}
					else if (completedAgent == this.gc.playerAgent4)
					{
						this.rewardPlayerIdentifier.text = "<color=orange>" + this.gc.nameDB.GetName("Player4", "Interface") + "</color>";
					}
				}
				this.extraText.gameObject.SetActive(false);
				this.extraTextGamepad.gameObject.SetActive(false);
				this.gc.audioHandler.PauseAllSounds();
				this.animator.Play("MissionComplete1", 0, 0f);
				this.gc.audioHandler.Play(completedAgent, "QuestComplete");
				if (!this.gc.multiplayerMode)
				{
					this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
					this.gc.SetTimeScaleZero();
				}
				if (this.gc.levelType == "Tutorial")
				{
					this.myText.transform.localPosition = new Vector2(this.myText.transform.localPosition.x, -100f);
					this.myText2.gameObject.SetActive(false);
					this.rewardText.gameObject.SetActive(false);
					this.itemImage.gameObject.SetActive(false);
					this.itemImage.gameObject.SetActive(false);
					this.rewardItemText.gameObject.SetActive(false);
					this.itemCountText.gameObject.SetActive(false);
					this.rewardItemText.text = string.Empty;
				}
			}
			else
			{
				this.messageOnScreen = false;
			}
		}
		this.showingSoon = false;
		yield break;
	}

	public IEnumerator MissionFailed(string failureReason, Quest myQuest)
	{
		this.showingSoon = true;
		if (this.gc.multiplayerMode)
		{
			yield return null;
			if (!this.gameIsOver)
			{
				this.gc.playerAgent.objectMult.SendChatAnnouncement("FailedQuest", myQuest.questType, failureReason);
				if (this.gc.quests.floorComplete && !this.showedFloorComplete && this.gc.levelType != "Tutorial")
				{
					this.showedFloorComplete = true;
					this.gc.StartCoroutine(this.gc.mainGUI.questNotification.FloorComplete());
				}
			}
		}
		else
		{
			if (this.gc.multiplayerMode && this.gc.serverPlayer && this.CanDisplayNotification())
			{
				this.gc.playerAgent.objectMult.PlayQuestNotification("MissionFailed", null, null, failureReason);
			}
			while (!this.showedLevelStart)
			{
				yield return null;
			}
			if (this.messageOnScreen)
			{
				while (this.messageOnScreen)
				{
					yield return null;
				}
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
				if (this.messageOnScreen)
				{
					while (this.messageOnScreen)
					{
						yield return null;
					}
					if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
					{
						yield return new WaitForSeconds(0.2f);
					}
					if (this.messageOnScreen)
					{
						while (this.messageOnScreen)
						{
							yield return null;
						}
						if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
						{
							yield return new WaitForSeconds(0.2f);
						}
					}
				}
			}
			else
			{
				this.messageOnScreen = true;
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
			}
			if (this.CanDisplayNotification())
			{
				this.messageOnScreen = true;
				this.curAnim = "MissionFailed";
				this.gc.mainGUI.HideExtraInfoAndMinimap();
				this.textHolder.localPosition = new Vector3(this.textHolder.localPosition.x, -67f, this.textHolder.localPosition.z);
				this.blocker.SetActive(true);
				base.gameObject.SetActive(true);
				this.canvasGroup.alpha = 1f;
				this.myText.gameObject.SetActive(true);
				this.myText.text = this.gc.nameDB.GetName("MissionFailed", "Interface");
				this.myText2.gameObject.SetActive(true);
				this.myText2.text = this.gc.nameDB.GetName(failureReason, "Interface");
				this.rewardText.gameObject.SetActive(false);
				this.itemImage.gameObject.SetActive(false);
				this.itemCountText.gameObject.SetActive(false);
				this.rewardItemText.gameObject.SetActive(false);
				this.rewardPlayerIdentifier.gameObject.SetActive(false);
				this.extraText.gameObject.SetActive(false);
				this.extraTextGamepad.gameObject.SetActive(false);
				this.gc.audioHandler.PauseAllSounds();
				this.animator.Play("MissionComplete1", 0, 0f);
				if (!this.gc.multiplayerMode)
				{
					this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
					this.gc.SetTimeScaleZero();
				}
			}
			else
			{
				this.messageOnScreen = false;
			}
		}
		this.showingSoon = false;
		yield break;
	}

	public IEnumerator LevelStart()
	{
		if (this.messageOnScreen)
		{
			while (this.messageOnScreen)
			{
				yield return null;
			}
		}
		else
		{
			this.messageOnScreen = true;
			if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
			{
				yield return new WaitForSeconds(0.2f);
			}
		}
		this.textHolder.localPosition = new Vector3(0f, -67f, this.textHolder.localPosition.z);
		this.messageOnScreen = true;
		this.curAnim = "LevelStart";
		base.gameObject.SetActive(true);
		this.canvasGroup.alpha = 1f;
		this.myText.gameObject.SetActive(true);
		this.myText.text = this.gc.floorName;
		this.myText2.gameObject.SetActive(true);
		this.myText2.text = this.gc.nameDB.GetName("Go", "Interface");
		this.rewardText.gameObject.SetActive(false);
		this.itemImage.gameObject.SetActive(false);
		this.itemCountText.gameObject.SetActive(false);
		this.rewardItemText.gameObject.SetActive(false);
		this.rewardPlayerIdentifier.gameObject.SetActive(false);
		this.extraText.gameObject.SetActive(false);
		this.extraTextGamepad.gameObject.SetActive(false);
		this.blocker.SetActive(false);
		this.animator.Play("LevelStart", 0, 0f);
		this.gc.audioHandler.Play(this.gc.playerAgent, "LevelIntro");
		yield break;
	}

	public IEnumerator FloorComplete()
	{
		if (this.gc.multiplayerMode)
		{
			yield return null;
			if (!this.gameIsOver)
			{
				this.gc.playerAgent.objectMult.SendChatAnnouncement("AllQuestsComplete", string.Empty, string.Empty);
			}
		}
		else
		{
			if (this.gc.multiplayerMode && this.gc.serverPlayer && this.CanDisplayNotification())
			{
				this.gc.playerAgent.objectMult.PlayQuestNotification("FloorComplete", null, null, string.Empty);
			}
			while (!this.showedLevelStart)
			{
				yield return null;
			}
			if (this.messageOnScreen)
			{
				while (this.messageOnScreen)
				{
					yield return null;
				}
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
				if (this.messageOnScreen)
				{
					while (this.messageOnScreen)
					{
						yield return null;
					}
					if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
					{
						yield return new WaitForSeconds(0.2f);
					}
					if (this.messageOnScreen)
					{
						while (this.messageOnScreen)
						{
							yield return null;
						}
						if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
						{
							yield return new WaitForSeconds(0.2f);
						}
					}
				}
			}
			else
			{
				this.messageOnScreen = true;
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
			}
			if (this.CanDisplayNotification())
			{
				this.gc.mainGUI.HideExtraInfoAndMinimap();
				this.textHolder.localPosition = new Vector3(this.textHolder.localPosition.x, -67f, this.textHolder.localPosition.z);
				this.messageOnScreen = true;
				this.curAnim = "FloorComplete";
				this.blocker.SetActive(true);
				base.gameObject.SetActive(true);
				this.canvasGroup.alpha = 1f;
				this.myText.gameObject.SetActive(true);
				this.myText.text = this.gc.nameDB.GetName("FloorClear", "Interface");
				this.myText2.gameObject.SetActive(true);
				this.myText2.text = this.gc.nameDB.GetName("ElevatorOpen", "Interface");
				this.rewardText.gameObject.SetActive(false);
				this.itemImage.gameObject.SetActive(false);
				this.itemCountText.gameObject.SetActive(false);
				this.rewardItemText.gameObject.SetActive(false);
				this.rewardPlayerIdentifier.gameObject.SetActive(false);
				this.extraText.gameObject.SetActive(false);
				this.extraTextGamepad.gameObject.SetActive(false);
				this.gc.audioHandler.PauseAllSounds();
				this.gc.audioHandler.Play(this.gc.playerAgent, "FloorClear");
				this.animator.Play("MissionComplete2", 0, 0f);
				if (!this.gc.multiplayerMode)
				{
					this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
					this.gc.SetTimeScaleZero();
				}
			}
			else
			{
				this.messageOnScreen = false;
			}
		}
		yield break;
	}

	public IEnumerator Unlock(string unlockType, string unlockName, Agent myAgent)
	{
		this.showingSoon = true;
		if (this.gc.multiplayerMode)
		{
			yield return null;
			string unlockMessage = string.Empty;
			if (unlockType == "Agent")
			{
				string text = unlockMessage;
				unlockMessage = string.Concat(new string[]
				{
					text,
					"<color=yellow>",
					this.gc.nameDB.GetName("CharacterUnlocked", "Interface"),
					"</color><color=white> \"",
					this.gc.nameDB.GetName(unlockName, "Agent"),
					"\"</color>"
				});
			}
			else if (unlockType == "Challenge")
			{
				string text = unlockMessage;
				unlockMessage = string.Concat(new string[]
				{
					text,
					"<color=yellow>",
					this.gc.nameDB.GetName("ChallengeUnlocked", "Interface"),
					"</color><color=white> \"",
					this.gc.nameDB.GetName(unlockName, "Unlock"),
					"\"</color>"
				});
			}
			else if (unlockType == "BigQuest")
			{
				string text2 = unlockName;
				if (unlockName == "Cop2_BQ")
				{
					text2 = "Cop_BQ";
				}
				else if (unlockName == "Guard2_BQ")
				{
					text2 = "Guard_BQ";
				}
				else if (unlockName == "UpperCruster_BQ")
				{
					text2 = "Hobo_BQ";
				}
				string text = unlockMessage;
				unlockMessage = string.Concat(new string[]
				{
					text,
					"<color=yellow>",
					this.gc.nameDB.GetName("BigQuestCompleted", "Interface"),
					"</color><color=white> \"",
					this.gc.nameDB.GetName(text2, "Unlock"),
					"\"</color>"
				});
			}
			else if (unlockType == "Floor")
			{
				string text = unlockMessage;
				unlockMessage = string.Concat(new string[]
				{
					text,
					"<color=yellow>",
					this.gc.nameDB.GetName("FloorUnlocked", "Interface"),
					"</color><color=white> \"",
					this.gc.nameDB.GetName(unlockName + "Name", "Interface"),
					"\"</color>"
				});
			}
			this.gc.playerAgent.objectMult.ShowChatMessagePersonal(unlockMessage);
			if (unlockType != "BigQuest")
			{
				this.gc.audioHandler.Play(this.gc.playerAgent, "BigUnlock");
			}
			else if (unlockType == "BigQuest" && !this.showedBigQuestCompleteMessage)
			{
				this.showingBigQuestCompleteMessage = true;
				this.showingWinMessage = true;
				string text3 = string.Empty;
				if (this.gc.playerAgent.agentName == "Custom")
				{
					text3 = this.gc.nameDB.GetName("CompletedBigQuest", "Dialogue") + "\n\n" + this.gc.nameDB.GetName("CompletedBigQuest3", "Dialogue");
				}
				else
				{
					text3 = string.Concat(new string[]
					{
						this.gc.nameDB.GetName("CompletedBigQuest", "Dialogue"),
						"\n\n",
						this.gc.nameDB.GetName("CompletedBigQuest2", "Dialogue"),
						"\n\n",
						this.gc.nameDB.GetName("CompletedBigQuest3", "Dialogue")
					});
				}
				this.gc.mainGUI.ShowBigMessage(text3, string.Empty, string.Empty, null);
				this.showedBigQuestCompleteMessage = true;
				this.gc.audioHandler.Play(this.gc.playerAgent, "QuestCompleteBig");
			}
		}
		else
		{
			while (!this.showedLevelStart)
			{
				yield return null;
			}
			if (this.messageOnScreen)
			{
				Debug.Log("QUEST NOTIFICATION UNLOCK 2");
				while (this.messageOnScreen)
				{
					yield return null;
				}
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
				if (this.messageOnScreen)
				{
					while (this.messageOnScreen)
					{
						yield return null;
					}
					if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
					{
						yield return new WaitForSeconds(0.2f);
					}
					if (this.messageOnScreen)
					{
						while (this.messageOnScreen)
						{
							yield return null;
						}
						if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
						{
							yield return new WaitForSeconds(0.2f);
						}
					}
				}
			}
			else
			{
				Debug.Log("QUEST NOTIFICATION UNLOCK 3");
				this.messageOnScreen = true;
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
			}
			if (unlockType == "BigQuest" && !this.showedBigQuestCompleteMessage)
			{
				this.showingBigQuestCompleteMessage = true;
				this.showingWinMessage = true;
			}
			Debug.Log("QUEST NOTIFICATION UNLOCK 4");
			this.gc.mainGUI.HideExtraInfoAndMinimap();
			this.textHolder.localPosition = new Vector3(this.textHolder.localPosition.x, -67f, this.textHolder.localPosition.z);
			this.messageOnScreen = true;
			this.curAnim = "Unlock";
			this.blocker.SetActive(true);
			base.gameObject.SetActive(true);
			this.canvasGroup.alpha = 1f;
			this.myText.gameObject.SetActive(true);
			this.myText2.gameObject.SetActive(true);
			if (unlockType == "Agent")
			{
				this.myText.text = this.gc.nameDB.GetName("CharacterUnlocked", "Interface") + "...";
				this.myText2.text = this.gc.nameDB.GetName(unlockName, "Agent") + "!";
			}
			else if (unlockType == "Challenge")
			{
				this.myText.text = this.gc.nameDB.GetName("ChallengeUnlocked", "Interface") + "...";
				this.myText2.text = this.gc.nameDB.GetName(unlockName, "Unlock") + "!";
			}
			else if (unlockType == "Floor")
			{
				this.myText.text = this.gc.nameDB.GetName("FloorUnlocked", "Interface") + "...";
				this.myText2.text = this.gc.nameDB.GetName(unlockName + "Name", "Interface") + "!";
			}
			else if (unlockType == "BigQuest")
			{
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (myAgent.isPlayer == 1)
					{
						this.myText.text = "<color=cyan>";
					}
					else if (myAgent.isPlayer == 2)
					{
						this.myText.text = "<color=lime>";
					}
					else if (myAgent.isPlayer == 3)
					{
						this.myText.text = "<color=magenta>";
					}
					else if (myAgent.isPlayer == 4)
					{
						this.myText.text = "<color=orange>";
					}
					Text text4 = this.myText;
					text4.text = text4.text + " (" + this.gc.nameDB.GetName("Player" + myAgent.isPlayer, "Interface") + ") </color>";
				}
				else
				{
					this.myText.text = string.Empty;
				}
				string text5 = unlockName;
				if (unlockName == "Cop2_BQ")
				{
					text5 = "Cop_BQ";
				}
				else if (unlockName == "Guard2_BQ")
				{
					text5 = "Guard_BQ";
				}
				else if (unlockName == "UpperCruster_BQ")
				{
					text5 = "Hobo_BQ";
				}
				Text text6 = this.myText;
				text6.text = text6.text + this.gc.nameDB.GetName("BigQuestCompleted", "Interface") + "...";
				this.myText2.text = this.gc.nameDB.GetName(text5, "Unlock") + "!";
			}
			this.rewardText.gameObject.SetActive(false);
			this.itemImage.gameObject.SetActive(false);
			this.itemCountText.gameObject.SetActive(false);
			this.rewardItemText.gameObject.SetActive(false);
			this.rewardPlayerIdentifier.gameObject.SetActive(false);
			this.extraText.gameObject.SetActive(false);
			this.extraTextGamepad.gameObject.SetActive(false);
			this.gc.audioHandler.PauseAllSounds();
			this.animator.Play("MissionComplete1", 0, 0f);
			if (unlockType != "BigQuest")
			{
				this.gc.audioHandler.Play(this.gc.playerAgent, "BigUnlock");
			}
			else
			{
				this.gc.audioHandler.Play(this.gc.playerAgent, "QuestCompleteBig");
			}
			if (!this.gc.multiplayerMode)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
				this.gc.SetTimeScaleZero();
			}
		}
		this.showingSoon = false;
		yield break;
	}

	public IEnumerator Dead()
	{
		Debug.Log("DEAD");
		while (!this.showedLevelStart)
		{
			yield return null;
		}
		if (!this.gameIsOver)
		{
			this.gameIsOver = true;
			this.gc.mainGUI.doingInitialCharacterSelect = false;
			this.gc.sessionData.charactersExceed = false;
			this.gc.worldSpaceGUI.DestroyStartingInfo();
			this.gc.SetDailyRunText();
			this.gc.audioHandler.MusicStop();
			this.gc.alienFX.Death();
			this.continues = 0;
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				for (int i = 0; i < this.gc.networkManagerExtra.currentCharacter.Count; i++)
				{
					this.gc.networkManagerExtra.currentCharacter[i] = this.gc.networkManagerExtra.nextCharacter[i];
				}
			}
			for (int j = 0; j < this.gc.playerAgentList.Count; j++)
			{
				this.gc.playerAgentList[j].statusEffects.RemoveStatusEffect("Ghost", false);
				this.gc.deadAgentList.Add(this.gc.playerAgentList[j]);
			}
			if (this.gc.challenges.Contains("ContinuesMode") && this.gc.serverPlayer && !this.gc.wasLevelEditing)
			{
				if ((this.gc.playerAgent.suicided && !this.gc.clock.reachedZero) || this.gc.sessionDataBig.curLevelActual == 1)
				{
					this.gc.sessionData.continues = 3;
					if (!this.gc.consoleVersion)
					{
						this.gc.saveGame.Invalidate(this.gc.multiplayerMode);
					}
					else
					{
						this.gc.loadLevel.mustInvalidateSave = true;
					}
				}
				else
				{
					if (this.gc.consoleVersion)
					{
						this.gc.loadLevel.mustDepleteContinue = true;
						this.continues = this.gc.sessionData.continues - 1;
					}
					else
					{
						this.gc.saveGame.DepleteContinue();
						while (!this.gc.saveGame.depletedContinue)
						{
							yield return null;
						}
						this.gc.saveGame.depletedContinue = false;
						this.continues = this.gc.saveGame.continuesAfterDepletion;
					}
					if (this.continues <= 0)
					{
						this.gc.sessionData.continues = 3;
						if (!this.gc.consoleVersion)
						{
							this.gc.saveGame.Invalidate(this.gc.multiplayerMode);
						}
						else
						{
							this.gc.loadLevel.mustInvalidateSave = true;
						}
					}
				}
				this.setContinues = this.continues;
			}
			else if (!this.gc.consoleVersion)
			{
				this.gc.saveGame.Invalidate(this.gc.multiplayerMode);
			}
			else
			{
				this.gc.loadLevel.mustInvalidateSave = true;
			}
			if (this.gc.challenges.Contains("ContinuesMode") && !this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.CallCmdGetContinues();
				while (this.setContinues == -99)
				{
					yield return null;
				}
				this.continues = this.setContinues;
			}
			if (this.gc.menuGUI.demoOver)
			{
				yield return new WaitForSeconds(0.3f * (float)this.addTimeForNotifications);
			}
			if (this.messageOnScreen)
			{
				while (this.messageOnScreen)
				{
					yield return null;
				}
				if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
				{
					yield return new WaitForSeconds(0.2f);
				}
				if (this.messageOnScreen)
				{
					while (this.messageOnScreen)
					{
						yield return null;
					}
					if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
					{
						yield return new WaitForSeconds(0.2f);
					}
					if (this.messageOnScreen)
					{
						while (this.messageOnScreen)
						{
							yield return null;
						}
						if (Time.timeScale != 0f || this.gc.freezeFrame != -1f || this.gc.justEndedFreezeFrame)
						{
							yield return new WaitForSeconds(0.2f);
						}
					}
				}
			}
			else
			{
				this.messageOnScreen = true;
				yield return new WaitForSeconds(1f);
			}
			this.curAnim = "Dead";
			base.transform.SetParent(GameObject.Find("QuestNotificationBehindHolder").transform);
			this.gc.mainGUI.HideExtraInfoAndMinimap();
			this.textHolder.localPosition = new Vector3(this.textHolder.localPosition.x, -67f, this.textHolder.localPosition.z);
			this.deathSequenceBegan = true;
			this.blocker.SetActive(false);
			base.gameObject.SetActive(true);
			this.canvasGroup.alpha = 1f;
			this.myText.gameObject.SetActive(true);
			this.myText2.gameObject.SetActive(false);
			this.rewardText.gameObject.SetActive(false);
			this.itemImage.gameObject.SetActive(false);
			this.itemCountText.gameObject.SetActive(false);
			this.rewardItemText.gameObject.SetActive(false);
			this.rewardPlayerIdentifier.gameObject.SetActive(false);
			if (this.gc.menuGUI.demoOver)
			{
				if (!this.gc.demoMode)
				{
					this.showingWinMessage = true;
					this.myText.text = string.Empty;
					this.extraText.text = string.Empty;
					this.extraTextGamepad1.text = string.Empty;
					this.extraTextGamepad2.text = string.Empty;
					this.animator.Play("QuestNotificationNoAnim", 0, 0f);
					string myBigMessage = string.Empty;
					if (this.gc.freeVersion)
					{
						myBigMessage = string.Concat(new string[]
						{
							this.gc.nameDB.GetName("CompletedAllLevelsDemo", "Dialogue"),
							"\n\n",
							this.gc.nameDB.GetName("CompletedAllLevelsDemo2", "Dialogue"),
							"\n\n",
							this.gc.nameDB.GetName("CompletedAllLevelsDemo3", "Dialogue")
						});
					}
					else
					{
						myBigMessage = string.Concat(new string[]
						{
							this.gc.nameDB.GetName("CompletedAllLevels", "Dialogue"),
							"\n\n",
							this.gc.nameDB.GetName("CompletedAllLevels2", "Dialogue"),
							"\n\n",
							this.gc.nameDB.GetName("CompletedAllLevels3", "Dialogue")
						});
					}
					this.gc.mainGUI.ShowBigMessage(myBigMessage, string.Empty, string.Empty, null);
					do
					{
						yield return null;
					}
					while (this.showingWinMessage);
				}
				if (this.gc.demoMode)
				{
					this.myText.text = "Demo Over!\nThanks For Playing!";
				}
				else if (this.gc.freeVersion)
				{
					this.myText.text = "Demo Over!";
				}
				else
				{
					this.myText.text = this.gc.nameDB.GetName("GameOver", "Interface");
				}
			}
			else
			{
				this.myText.text = this.gc.nameDB.GetName("YouDied", "Interface");
				this.gc.sessionDataBig.totalDeaths++;
				this.gc.unlocks.SetPlayerStat("Deaths", this.gc.sessionDataBig.totalDeaths);
				this.gc.sessionDataBig.totalGamesPlayed++;
				this.gc.unlocks.SetPlayerStat("GamesPlayed", this.gc.sessionDataBig.totalGamesPlayed);
			}
			if (this.gc.sessionDataBig.dailyRun)
			{
				this.gc.sessionDataBig.lastDailyRun = this.gc.sessionDataBig.dailyRunSeed;
			}
			this.gc.unlocks.SaveUnlockData(true);
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.extraText.gameObject.SetActive(true);
				this.extraTextGamepad.gameObject.SetActive(false);
				if (this.gc.sessionDataBig.dailyRun)
				{
					this.extraText.text = "E - " + this.gc.nameDB.GetName("TryAgain", "Interface") + "\nQ - " + this.gc.nameDB.GetName("Menu", "Interface");
				}
				else if (this.gc.demoMode)
				{
					this.extraText.text = "\nE - " + this.gc.nameDB.GetName("QuickRestart", "Interface");
				}
				else if (this.gc.freeVersion)
				{
					this.extraText.text = string.Concat(new string[]
					{
						"E - ",
						this.gc.nameDB.GetName("QuickRestart", "Interface"),
						"\nQ - ",
						this.gc.nameDB.GetName("HomeBase", "Interface"),
						" (",
						this.gc.nameDB.GetName("SteamOnlyShort", "Interface"),
						")"
					});
				}
				else if (this.gc.wasLevelEditing)
				{
					this.extraText.text = "E - " + this.gc.nameDB.GetName("TryAgain", "Interface") + "\nQ - " + this.gc.nameDB.GetName("Editor", "Interface");
				}
				else if (this.continues > 0)
				{
					if (this.gc.serverPlayer)
					{
						if (this.gc.customCampaign)
						{
							this.extraText.text = string.Concat(new object[]
							{
								"E - ",
								this.gc.nameDB.GetName("Continue", "Interface"),
								" x",
								this.continues,
								"\nQ - ",
								this.gc.nameDB.GetName("Menu", "Interface")
							});
						}
						else
						{
							this.extraText.text = string.Concat(new object[]
							{
								"E - ",
								this.gc.nameDB.GetName("Continue", "Interface"),
								" x",
								this.continues,
								"\nQ - ",
								this.gc.nameDB.GetName("HomeBase", "Interface")
							});
						}
					}
					else
					{
						this.extraText.text = string.Concat(new object[]
						{
							this.gc.nameDB.GetName("Continue", "Interface"),
							" x",
							this.continues,
							"\n",
							this.gc.nameDB.GetName("WaitingForHost", "Interface")
						});
					}
				}
				else if (this.gc.customCampaign)
				{
					if (this.gc.usingCustomCampaignCharacters)
					{
						this.extraText.text = "E - " + this.gc.nameDB.GetName("TryAgain", "Interface") + "\nQ - " + this.gc.nameDB.GetName("Menu", "Interface");
					}
					else
					{
						this.extraText.text = "E - " + this.gc.nameDB.GetName("QuickRestart", "Interface") + "\nQ - " + this.gc.nameDB.GetName("Menu", "Interface");
					}
				}
				else if (this.gc.serverPlayer)
				{
					this.extraText.text = "E - " + this.gc.nameDB.GetName("QuickRestart", "Interface") + "\nQ - " + this.gc.nameDB.GetName("HomeBase", "Interface");
				}
				else
				{
					this.extraText.text = "E - " + this.gc.nameDB.GetName("QuickRestart", "Interface");
				}
			}
			else
			{
				this.extraText.gameObject.SetActive(false);
				this.extraTextGamepad.gameObject.SetActive(true);
				if (this.gc.sessionDataBig.dailyRun || this.gc.wasLevelEditing)
				{
					this.extraTextGamepad1.text = this.gc.nameDB.GetName("TryAgain", "Interface");
				}
				else if (this.gc.demoMode)
				{
					this.extraTextGamepad1.text = string.Empty;
				}
				else if (this.continues > 0)
				{
					if (this.gc.serverPlayer)
					{
						this.extraTextGamepad1.text = this.gc.nameDB.GetName("Continue", "Interface") + " x" + this.continues;
					}
					else
					{
						this.extraTextGamepad1.text = string.Empty;
						this.extraText.gameObject.SetActive(true);
						this.extraText.text = string.Concat(new object[]
						{
							this.gc.nameDB.GetName("Continue", "Interface"),
							" x",
							this.continues,
							"\n",
							this.gc.nameDB.GetName("WaitingForHost", "Interface")
						});
						this.extraTextGamepadImage1.gameObject.SetActive(false);
					}
				}
				else if (this.gc.customCampaign)
				{
					this.extraTextGamepad1.text = this.gc.nameDB.GetName("TryAgain", "Interface");
				}
				else
				{
					this.extraTextGamepad1.text = this.gc.nameDB.GetName("QuickRestart", "Interface");
				}
				if (!this.gc.serverPlayer && this.continues > 0)
				{
					this.extraTextGamepad2.text = string.Empty;
					this.extraTextGamepadImage2.gameObject.SetActive(false);
				}
				else if (this.gc.sessionDataBig.dailyRun)
				{
					this.extraTextGamepad2.text = this.gc.nameDB.GetName("Menu", "Interface");
				}
				else if (this.gc.demoMode)
				{
					this.extraTextGamepad2.text = this.gc.nameDB.GetName("RestartDemoButton", "Interface");
				}
				else if (this.gc.freeVersion)
				{
					this.extraTextGamepad2.text = this.gc.nameDB.GetName("HomeBase", "Interface") + " (" + this.gc.nameDB.GetName("SteamOnlyShort", "Interface") + ")";
				}
				else if (this.gc.serverPlayer)
				{
					if (this.gc.customCampaign)
					{
						this.extraTextGamepad2.text = this.gc.nameDB.GetName("Menu", "Interface");
					}
					else
					{
						this.extraTextGamepad2.text = this.gc.nameDB.GetName("HomeBase", "Interface");
					}
				}
				else
				{
					this.extraTextGamepad2.text = string.Empty;
					this.extraTextGamepadImage2.gameObject.SetActive(false);
				}
				this.extraTextGamepadImage1.sprite = this.gc.playerControl.buttonA;
				if (this.gc.switchVersion)
				{
					this.extraTextGamepadImage2.sprite = this.gc.playerControl.buttonY;
				}
				else
				{
					this.extraTextGamepadImage2.sprite = this.gc.playerControl.buttonX;
				}
				if (this.gc.demoMode)
				{
					this.extraTextGamepadImage1.gameObject.SetActive(false);
					this.extraTextGamepadImage2.sprite = this.gc.playerControl.buttonA;
				}
			}
			this.animator.applyRootMotion = true;
			this.animator.Play("QuestNotificationDead1", 0, 0f);
		}
		yield break;
	}

	public IEnumerator LevelFeeling()
	{
		this.messageOnScreen = true;
		this.showingLevelFeeling = true;
		yield return new WaitForSeconds(0.5f);
		base.gameObject.SetActive(true);
		this.canvasGroup.alpha = 1f;
		this.myText2.gameObject.SetActive(true);
		this.myText.text = this.gc.nameDB.GetName("LevelFeeling" + this.gc.levelFeeling + "1", "Description");
		this.myText2.text = this.gc.nameDB.GetName("LevelFeeling" + this.gc.levelFeeling + "2", "Description");
		this.textHolder.localPosition = new Vector3(this.textHolder.localPosition.x, -67f, this.textHolder.localPosition.z);
		this.rewardText.gameObject.SetActive(false);
		this.itemImage.gameObject.SetActive(false);
		this.itemCountText.gameObject.SetActive(false);
		this.rewardItemText.gameObject.SetActive(false);
		this.rewardPlayerIdentifier.gameObject.SetActive(false);
		this.extraText.gameObject.SetActive(false);
		this.extraTextGamepad.gameObject.SetActive(false);
		this.blocker.SetActive(false);
		this.gc.audioHandler.Play(this.gc.playerAgent, "LevelWarning");
		this.animator.Play("LevelFeeling", 0, 0f);
		yield break;
	}

	public void AnimationCompleted()
	{
		if (this.gc.levelTransitioning)
		{
			this.ResetElements();
			base.gameObject.SetActive(false);
			return;
		}
		this.canStopAnim = false;
		if (this.gc.levelType != "Tutorial")
		{
			this.ResetElements();
		}
		if (this.gc.quests.floorComplete && !this.showedFloorComplete && this.gc.levelType != "Tutorial" && this.gc.serverPlayer)
		{
			this.showedFloorComplete = true;
			this.messageOnScreen = false;
			base.gameObject.SetActive(true);
			base.StartCoroutine(this.gc.mainGUI.questNotification.FloorComplete());
		}
		else if (!this.showedLevelStart && this.gc.levelType != "Tutorial")
		{
			this.showedLevelStart = true;
			this.messageOnScreen = false;
			if (this.gc.levelFeeling != string.Empty && this.gc.levelFeeling != null)
			{
				base.StartCoroutine(this.gc.mainGUI.questNotification.LevelFeeling());
			}
			else
			{
				this.blocker.SetActive(false);
				if (!this.fadingOut)
				{
					base.gameObject.SetActive(false);
				}
			}
		}
		else
		{
			this.messageOnScreen = false;
			if (!this.gc.finishedLevel)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("All", 0, 0);
			}
			if (Time.timeScale == 0f && !this.showingLevelFeeling)
			{
				if (this.gc.mainGUI.CanSpeedUpSpecialCase())
				{
					if (this.gc.menuGUI.onMenuReal)
					{
						this.gc.mainTimeScale = 0f;
					}
					else
					{
						this.gc.mainTimeScale = this.gc.selectedTimeScale;
					}
				}
				else if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus && !this.gc.finishedLevel)
				{
					this.gc.mainTimeScale = 0.2f;
				}
				else
				{
					this.gc.mainTimeScale = this.gc.selectedTimeScale;
				}
				this.gc.audioHandler.UnPauseAllSounds();
			}
			this.blocker.SetActive(false);
			if (!this.fadingOut)
			{
				base.gameObject.SetActive(false);
			}
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.CompleteMission();
			}
			if (this.showingLevelFeeling)
			{
				this.gc.levelFeelingsScript.startFeeling = true;
				this.showingLevelFeeling = false;
			}
			if (Time.timeScale == 0f)
			{
				Time.timeScale = this.gc.selectedTimeScale;
				this.gc.freezeFrame = -1f;
			}
			if (this.showingBigQuestCompleteMessage && !this.showedBigQuestCompleteMessage)
			{
				bool flag = true;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					bool flag2 = false;
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						Agent agent = this.gc.playerAgentList[i];
						if (agent.localPlayer && agent.finishedBigQuestRun)
						{
							flag2 = true;
							if (agent.agentName != "Custom")
							{
								flag = false;
							}
						}
					}
					if (!flag2)
					{
						flag = false;
					}
				}
				else if (this.gc.playerAgent.agentName != "Custom")
				{
					flag = false;
				}
				string text = string.Empty;
				if (flag)
				{
					text = this.gc.nameDB.GetName("CompletedBigQuest", "Dialogue") + "\n\n" + this.gc.nameDB.GetName("CompletedBigQuest3", "Dialogue");
				}
				else
				{
					text = string.Concat(new string[]
					{
						this.gc.nameDB.GetName("CompletedBigQuest", "Dialogue"),
						"\n\n",
						this.gc.nameDB.GetName("CompletedBigQuest2", "Dialogue"),
						"\n\n",
						this.gc.nameDB.GetName("CompletedBigQuest3", "Dialogue")
					});
				}
				this.gc.mainGUI.ShowBigMessage(text, string.Empty, string.Empty, null);
				this.showedBigQuestCompleteMessage = true;
			}
			if (this.curAnim == "Unlock" && !this.gc.finishedLevel && this.gc.consoleVersion)
			{
				this.gc.unlocks.SaveUnlockData();
			}
		}
	}

	public void DeathAnimationCompleted()
	{
		if (!this.gc.arcadeMode)
		{
			this.gc.playerAgent.mainGUI.ShowStatsScreen();
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.mainGUI.ShowStatsScreen();
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.mainGUI.ShowStatsScreen();
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.gc.playerAgent4.mainGUI.ShowStatsScreen();
					}
				}
			}
		}
		base.StartCoroutine(this.WaitForStatsScreenAnim());
	}

	public void SetCanStopAnim()
	{
		this.canStopAnim = true;
	}

	public void ResetElements()
	{
		this.myText.transform.localPosition = this.myTextPosition;
		this.myText2.transform.localPosition = this.myText2Position;
		this.itemImage.transform.localPosition = this.itemImagePosition;
		this.itemCountText.transform.localPosition = this.itemCountTextPosition;
		this.rewardText.transform.localPosition = this.rewardTextPosition;
		this.rewardItemText.transform.localPosition = this.rewardItemTextPosition;
		this.rewardPlayerIdentifier.transform.localPosition = this.rewardPlayerIdentifierPosition;
		this.extraText.transform.localPosition = this.extraTextPosition;
		this.extraTextGamepad1.transform.localPosition = this.extraTextGamepad1Position;
		this.extraTextGamepad2.transform.localPosition = this.extraTextGamepad2Position;
		this.extraTextGamepadImage1.transform.localPosition = this.extraTextGamepadImage1Position;
		this.extraTextGamepadImage2.transform.localPosition = this.extraTextGamepadImage2Position;
	}

	private IEnumerator WaitForStatsScreenAnim()
	{
		do
		{
			yield return null;
		}
		while (this.gc.mainGUI.interfaceAnimPlaying);
		this.deathAnimationComplete = true;
		yield break;
	}

	private IEnumerator FadeOut()
	{
		this.fadingOut = true;
		while (this.canvasGroup.alpha > 0f && this.fadingOut)
		{
			if (Time.timeScale != 0f)
			{
				this.canvasGroup.alpha -= 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale);
			}
			yield return null;
		}
		if (!this.messageOnScreen)
		{
			base.gameObject.SetActive(false);
		}
		this.canvasGroup.alpha = 1f;
		this.fadingOut = false;
		yield break;
	}

	private void Update()
	{
		if (this.textTimer > 0f)
		{
			this.textTimer -= Time.deltaTime;
			if (this.textTimer <= 0f)
			{
				base.gameObject.SetActive(false);
			}
		}
		if (this.canStopAnim && this.curAnim != "Unlock")
		{
			bool flag = false;
			if (this.gc.playerControl.rewiredPlayer[0].GetButtonDown(this.gc.playerControl.cancelStr[0]) || this.gc.playerControl.rewiredPlayer[0].GetButtonDown(this.gc.playerControl.interactStr[0]) || this.gc.playerControl.rewiredPlayer[0].GetButtonDown(this.gc.playerControl.attackStr[0]) || (this.gc.playerAgent.controllerType == "Keyboard" && this.gc.playerControl.rewiredPlayer[0].GetButtonDown(this.gc.playerControl.specialAbilityStr[0])))
			{
				flag = true;
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				if (this.gc.playerControl.rewiredPlayer[1].GetButtonDown(this.gc.playerControl.cancelStr[1]) || this.gc.playerControl.rewiredPlayer[1].GetButtonDown(this.gc.playerControl.interactStr[1]) || this.gc.playerControl.rewiredPlayer[1].GetButtonDown(this.gc.playerControl.attackStr[1]))
				{
					flag = true;
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.gc.playerControl.rewiredPlayer[2].GetButtonDown(this.gc.playerControl.cancelStr[2]) || this.gc.playerControl.rewiredPlayer[2].GetButtonDown(this.gc.playerControl.interactStr[2]) || this.gc.playerControl.rewiredPlayer[2].GetButtonDown(this.gc.playerControl.attackStr[2]))
					{
						flag = true;
					}
					if (this.gc.playerControl.rewiredPlayer[3].GetButtonDown(this.gc.playerControl.cancelStr[3]) || this.gc.playerControl.rewiredPlayer[3].GetButtonDown(this.gc.playerControl.interactStr[3]) || this.gc.playerControl.rewiredPlayer[3].GetButtonDown(this.gc.playerControl.attackStr[3]))
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				if (this.gc.quests.floorComplete && !this.showedFloorComplete && this.gc.levelType != "Tutorial")
				{
					base.gameObject.SetActive(false);
				}
				else
				{
					base.StartCoroutine(this.FadeOut());
				}
				this.AnimationCompleted();
				if (this.gc.playerControl.rewiredPlayer[0].GetButtonDown(this.gc.playerControl.interactStr[0]))
				{
					this.gc.mainGUI.invInterface.justPressedInteract = true;
				}
				this.gc.mainGUI.invInterface.justPressedAttackOnInterface = true;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.playerControl.rewiredPlayer[1].GetButtonDown(this.gc.playerControl.interactStr[1]))
					{
						this.gc.mainGUI2.invInterface.justPressedInteract = true;
					}
					this.gc.mainGUI2.invInterface.justPressedAttackOnInterface = true;
					if (this.gc.fourPlayerMode)
					{
						if (this.gc.playerControl.rewiredPlayer[2].GetButtonDown(this.gc.playerControl.interactStr[2]))
						{
							this.gc.mainGUI3.invInterface.justPressedInteract = true;
						}
						this.gc.mainGUI3.invInterface.justPressedAttackOnInterface = true;
						if (this.gc.playerControl.rewiredPlayer[3].GetButtonDown(this.gc.playerControl.interactStr[3]))
						{
							this.gc.mainGUI4.invInterface.justPressedInteract = true;
						}
						this.gc.mainGUI4.invInterface.justPressedAttackOnInterface = true;
					}
				}
			}
		}
	}
}
