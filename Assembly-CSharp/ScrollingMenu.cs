using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class ScrollingMenu : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public GameObject go;

	public Transform tr;

	public Canvas canvas;

	public Agent agent;

	public string menuType;

	public PlayfieldObject otherObject;

	public float timeOnMenu;

	public bool canPressButtons;

	public Text titleText;

	public ScrollRect scrollView;

	public ScrollRect scrollViewDetails;

	public GameObject content;

	public Scrollbar scrollBar;

	public Scrollbar scrollBarDetails;

	public GameObject details;

	public Text detailsTitle;

	public Text detailsText;

	public Image detailsImage;

	public Transform instructionText;

	public Text instructionTextMain;

	public Text instructionText1;

	public Text instructionText2;

	public Text instructionText3;

	public Text instructionText4;

	public Image instructionTextImage1;

	public Image instructionTextImage2;

	public Image instructionTextImage3;

	public Image instructionTextImage4;

	public Image instructionTextImage5;

	public Transform instructionTextB;

	public Text instructionTextB1;

	public Text instructionTextB2;

	public Text instructionTextB3;

	public GameObject controlInstructions;

	public Vector2 instructionText2OriginalPosition;

	public Vector2 instructionTextImage2OriginalPosition;

	public GameObject scrollingMenuButtonGo;

	public ButtonHelper scrollingMenuButton;

	public List<ButtonHelper> buttons = new List<ButtonHelper>();

	public float yOffset;

	public float numButtons;

	public float numButtonsOnScreen;

	public float totalSize;

	public ButtonHelper curSelectedButton;

	public int curSelectedButtonNum;

	public int twitchButtonNum;

	public bool twitchCountdownOn;

	public float twitchCountdown;

	public int twitchCountdownLimit;

	public List<GameObject> buttonCache = new List<GameObject>();

	public bool isPersonal;

	public bool justOpened;

	public bool hasSetupLoadouts;

	public bool loadingLoadouts;

	public NuggetSlot nuggetSlot;

	public int minTraits;

	public int minRewards;

	public int activeTraitCount;

	public int activeRewardCount;

	private List<Unlock> listUnlocks = new List<Unlock>();

	private List<Unlock> loadoutList = new List<Unlock>();

	private bool needSave;

	public List<Unlock> smallTraitList = new List<Unlock>();

	public List<InvItem> smallRewardList = new List<InvItem>();

	public List<string> smallLevelFeelingList = new List<string>();

	private float MinDetailsScroll = 211f;

	private float MaxDetailsScroll;

	private float DetailsScrollSpeed = 100f;

	private string previousButtonName;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.tr = base.transform;
		this.canvas = base.GetComponent<Canvas>();
		this.titleText = this.tr.Find("ScrollingMenuTitle").GetComponent<Text>();
		this.scrollView = this.tr.Find("ScrollView").GetComponent<ScrollRect>();
		if (this.tr.Find("ScrollViewDetails") != null)
		{
			this.scrollViewDetails = this.tr.Find("ScrollViewDetails").GetComponent<ScrollRect>();
		}
		this.content = this.scrollView.transform.Find("Content").gameObject;
		this.scrollBar = this.tr.Find("Scrollbar").GetComponent<Scrollbar>();
		if (base.name.Contains("Personal"))
		{
			this.isPersonal = true;
		}
		if (this.isPersonal)
		{
			this.scrollBarDetails = this.tr.Find("ScrollbarDetails").GetComponent<Scrollbar>();
			this.controlInstructions = this.tr.Find("ControlInstructions").gameObject;
		}
		this.details = this.tr.Find("Details").gameObject;
		this.detailsTitle = this.details.transform.Find("DetailsTitle").GetComponent<Text>();
		this.detailsText = this.details.transform.Find("DetailsText").GetComponent<Text>();
		this.detailsImage = this.details.transform.Find("DetailsImage").GetComponent<Image>();
		this.instructionText = this.tr.Find("InstructionText").transform;
		this.instructionTextMain = this.tr.Find("InstructionTextMain").GetComponent<Text>();
		this.instructionText1 = this.instructionText.Find("InstructionText1").GetComponent<Text>();
		this.instructionText2 = this.instructionText.Find("InstructionText2").GetComponent<Text>();
		this.instructionText3 = this.instructionText.Find("InstructionText3").GetComponent<Text>();
		this.instructionTextImage1 = this.instructionText.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage2 = this.instructionText.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage3 = this.instructionText.Find("InstructionTextImage3").GetComponent<Image>();
		this.instructionTextImage4 = this.instructionText.Find("InstructionTextImage4").GetComponent<Image>();
		if (this.isPersonal)
		{
			this.instructionText4 = this.instructionText.Find("InstructionText4").GetComponent<Text>();
			this.instructionTextImage5 = this.instructionText.Find("InstructionTextImage5").GetComponent<Image>();
		}
		else
		{
			this.instructionTextB = this.tr.Find("InstructionTextB").transform;
			this.instructionTextB1 = this.instructionTextB.Find("InstructionText1").GetComponent<Text>();
			this.instructionTextB2 = this.instructionTextB.Find("InstructionText2").GetComponent<Text>();
			this.instructionTextB3 = this.instructionTextB.Find("InstructionText3").GetComponent<Text>();
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.detailsText.resizeTextForBestFit = false;
		}
		this.instructionText2OriginalPosition = this.instructionText2.transform.localPosition;
		this.instructionTextImage2OriginalPosition = this.instructionTextImage2.transform.localPosition;
		this.nuggetSlot = this.tr.Find("NuggetSlot").GetComponent<NuggetSlot>();
		this.yOffset = 46f;
		this.numButtonsOnScreen = 12f;
		this.canPressButtons = true;
		for (int i = 0; i < 100; i++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f), this.content.transform);
			this.buttonCache.Add(gameObject);
			gameObject.SetActive(false);
		}
		this.minTraits = 12;
		this.minRewards = 36;
	}

	private IEnumerator JustOpenedYield()
	{
		yield return null;
		this.justOpened = false;
		yield break;
	}

	public bool CanHaveTrait(Unlock myUnlock)
	{
		return (!myUnlock.notOnClient || this.gc.serverPlayer) && (!(myUnlock.unlockName == "ChanceToKnockWeapons") || !this.agent.statusEffects.hasTrait("KnockWeapons")) && (!(myUnlock.unlockName == "KnockbackLess") || !this.agent.statusEffects.hasTrait("KnockbackLess2")) && (!(myUnlock.unlockName == "MoreFollowers") || !this.agent.statusEffects.hasTrait("ZombieArmy")) && (!(myUnlock.unlockName == "BloodyMess") || !this.agent.statusEffects.hasTrait("CannibalizeRestoresHealth")) && (!(myUnlock.unlockName == "BloodyMess") || !this.agent.zombified) && (!(myUnlock.unlockName == "BloodyMess") || this.gc.bloodEnabled) && (!(myUnlock.unlockName == "GenericAgentsAligned") || !this.agent.statusEffects.hasTrait("EveryoneHatesZombie")) && (!(myUnlock.unlockName == "MafiaAligned") || !this.agent.statusEffects.hasTrait("EveryoneHatesZombie")) && (!(myUnlock.unlockName == "MoreSkillPoints") || !this.agent.statusEffects.hasTrait("MoreSkillPoints2")) && (!(myUnlock.unlockName == "BigBullets") || (!this.agent.statusEffects.hasTrait("CantUseWeapons") && !this.agent.statusEffects.hasTrait("CantUseWeapons2") && (!this.agent.statusEffects.hasTrait("CantUseGuns") || this.agent.statusEffects.hasSpecialAbility("ZombieSpit")))) && (!(myUnlock.unlockName == "MeleeLastLonger") || (!this.agent.statusEffects.hasTrait("CantUseWeapons") && !this.agent.statusEffects.hasTrait("CantUseWeapons2"))) && (!(myUnlock.unlockName == "HardToShoot") || !this.gc.challenges.Contains("NoGuns")) && (!(myUnlock.unlockName == "HardToShoot2") || !this.gc.challenges.Contains("NoGuns")) && (!(myUnlock.unlockName == "BigBullets") || !this.gc.challenges.Contains("NoGuns")) && (!(myUnlock.unlockName == "MeleeLastLonger") || !this.gc.challenges.Contains("NoMelee")) && (!(myUnlock.unlockName == "MeleeLastLonger") || !this.gc.challenges.Contains("InfiniteMeleeDurability")) && (!(myUnlock.unlockName == "ChanceToKnockWeapons") || !this.gc.challenges.Contains("NoMelee") || !this.gc.challenges.Contains("NoGuns")) && (!(myUnlock.unlockName == "GenericAgentsAligned") || !this.gc.challenges.Contains("EveryoneHatesYou")) && (!(myUnlock.unlockName == "MafiaAligned") || !this.gc.challenges.Contains("EveryoneHatesYou"));
	}

	public void SortUnlocks(List<Unlock> myUnlockList, string unlockType)
	{
		this.listUnlocks.Clear();
		List<Unlock> list = new List<Unlock>();
		List<Unlock> list2 = new List<Unlock>();
		List<Unlock> list3 = new List<Unlock>();
		foreach (Unlock unlock in myUnlockList)
		{
			if (unlock.unlocked)
			{
				list.Add(unlock);
			}
		}
		foreach (Unlock unlock2 in myUnlockList)
		{
			bool flag = true;
			if (!unlock2.unlocked)
			{
				if (!unlock2.nowAvailable)
				{
					foreach (string text in unlock2.prerequisites)
					{
						if (!this.gc.unlocks.IsUnlocked(text, unlockType))
						{
							flag = false;
						}
					}
					if (flag)
					{
						unlock2.nowAvailable = true;
					}
				}
				if (unlock2.nowAvailable)
				{
					list2.Add(unlock2);
				}
			}
		}
		foreach (Unlock unlock3 in myUnlockList)
		{
			if (!unlock3.nowAvailable && !unlock3.unlocked)
			{
				list3.Add(unlock3);
			}
		}
		list.Sort();
		list2.Sort();
		list3.Sort();
		if (this.menuType == "Loadouts")
		{
			foreach (Unlock unlock4 in list)
			{
				this.listUnlocks.Add(unlock4);
			}
		}
		else if (this.menuType == "Items" || this.menuType == "TraitUnlocks")
		{
			foreach (Unlock unlock5 in list2)
			{
				this.listUnlocks.Add(unlock5);
			}
			foreach (Unlock unlock6 in list3)
			{
				this.listUnlocks.Add(unlock6);
			}
			foreach (Unlock unlock7 in list)
			{
				this.listUnlocks.Add(unlock7);
			}
		}
		else
		{
			foreach (Unlock unlock8 in list)
			{
				this.listUnlocks.Add(unlock8);
			}
			foreach (Unlock unlock9 in list2)
			{
				this.listUnlocks.Add(unlock9);
			}
			foreach (Unlock unlock10 in list3)
			{
				this.listUnlocks.Add(unlock10);
			}
		}
		if (unlockType == "Challenge")
		{
			Unlock unlock11 = new Unlock("ClearAll", "Challenge", true);
			this.listUnlocks.Insert(0, unlock11);
			for (int i = 0; i < this.listUnlocks.Count; i++)
			{
				if (this.listUnlocks[i].unlockName == "CreateAMutator")
				{
					Unlock unlock12 = this.listUnlocks[i];
					this.listUnlocks.RemoveAt(i);
					this.listUnlocks.Insert(1, unlock12);
					break;
				}
			}
		}
	}

	public void OpenScrollingMenu()
	{
		this.justOpened = true;
		base.StartCoroutine(this.JustOpenedYield());
		if (this.isPersonal)
		{
			if (this.agent.isPlayer == 1)
			{
				this.tr.localPosition = new Vector2(-724f, 240f);
			}
			else if (this.agent.isPlayer == 2)
			{
				this.tr.localPosition = new Vector2(428f, 240f);
				this.controlInstructions.transform.localPosition = new Vector2(-417f, this.controlInstructions.transform.localPosition.y);
			}
			else if (this.agent.isPlayer == 3)
			{
				this.tr.localPosition = new Vector2(-724f, -292f);
			}
			else if (this.agent.isPlayer == 4)
			{
				this.tr.localPosition = new Vector2(428f, -292f);
				this.controlInstructions.transform.localPosition = new Vector2(-417f, this.controlInstructions.transform.localPosition.y);
			}
			this.controlInstructions.SetActive(false);
			if (this.agent.controllerType == "Keyboard")
			{
				this.instructionTextMain.rectTransform.localPosition = new Vector2(197.5f, this.instructionTextMain.rectTransform.localPosition.y);
				this.instructionTextMain.rectTransform.sizeDelta = new Vector2(1100f, this.instructionTextMain.rectTransform.sizeDelta.y);
			}
			else
			{
				this.instructionTextMain.rectTransform.localPosition = new Vector2(180f, this.instructionTextMain.rectTransform.localPosition.y);
				this.instructionTextMain.rectTransform.sizeDelta = new Vector2(1040f, this.instructionTextMain.rectTransform.sizeDelta.y);
			}
		}
		this.agent.addedEndLevelTrait = false;
		if (this.menuType == "CharacterSelect")
		{
			this.detailsText.text = string.Empty;
			this.detailsText = this.tr.Find("ScrollViewDetails").transform.Find("DetailsText").GetComponent<Text>();
		}
		else
		{
			this.detailsText.text = string.Empty;
			this.detailsText = this.details.transform.Find("DetailsText").GetComponent<Text>();
		}
		if (this.menuType == "Items" || this.menuType == "FreeItems" || this.menuType == "Loadouts")
		{
			this.detailsText.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
			this.detailsText.GetComponent<RectTransform>().localPosition = new Vector2(0f, 1f);
		}
		else
		{
			this.detailsText.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 779f);
			this.detailsText.GetComponent<RectTransform>().localPosition = new Vector2(0f, -76f);
		}
		if (!this.isPersonal)
		{
			this.instructionTextB1.text = string.Empty;
			this.instructionTextB2.text = string.Empty;
			this.instructionTextB3.text = string.Empty;
		}
		this.titleText.color = Color.white;
		string text = this.menuType;
		switch (text)
		{
		case "Challenges":
			this.titleText.text = this.gc.nameDB.GetName("Challenges", "Interface");
			this.nuggetSlot.gameObject.SetActive(false);
			this.numButtons = (float)(Unlock.challengeCount + 1);
			this.SortUnlocks(this.gc.sessionDataBig.challengeUnlocks, "Challenge");
			goto IL_0EC6;
		case "Floors":
			this.titleText.text = this.gc.nameDB.GetName("Floors", "Interface");
			this.nuggetSlot.gameObject.SetActive(false);
			this.numButtons = (float)Unlock.floorCount;
			goto IL_0EC6;
		case "Items":
			this.titleText.text = this.gc.nameDB.GetName("ItemUnlocks", "Interface");
			if ((!this.gc.coopMode && !this.gc.fourPlayerMode) || this.agent.isPlayer != 1)
			{
				this.nuggetSlot.gameObject.SetActive(true);
				if (!this.gc.coopMode && !this.gc.fourPlayerMode)
				{
					this.gc.nuggetDisplay.gameObject.SetActive(false);
				}
			}
			else
			{
				this.nuggetSlot.gameObject.SetActive(false);
			}
			this.numButtons = (float)Unlock.itemCount;
			this.SortUnlocks(this.gc.sessionDataBig.itemUnlocks, "Item");
			goto IL_0EC6;
		case "FreeItems":
			this.titleText.text = this.gc.nameDB.GetName("ItemTeleporter", "Item");
			this.nuggetSlot.gameObject.SetActive(false);
			this.numButtons = (float)Unlock.itemCountFree;
			this.SortUnlocks(this.gc.sessionDataBig.freeItemUnlocks, "Item");
			goto IL_0EC6;
		case "CharacterSelect":
		{
			this.titleText.text = this.gc.nameDB.GetName("CharacterSelectScrolling", "Interface");
			this.nuggetSlot.gameObject.SetActive(false);
			this.numButtons = (float)this.gc.mainGUI.characterSelectScript.slotAgentTypes.Count;
			this.scrollBarDetails.gameObject.SetActive(true);
			this.scrollBarDetails.value = 1f;
			RectTransform component = this.detailsText.GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(0f, this.MinDetailsScroll);
			this.controlInstructions.SetActive(true);
			goto IL_0EC6;
		}
		case "Loadouts":
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				if (this.agent.isPlayer == 1)
				{
					this.titleText.text = "<color=cyan>";
				}
				else if (this.agent.isPlayer == 2)
				{
					this.titleText.text = "<color=lime>";
				}
				else if (this.agent.isPlayer == 3)
				{
					this.titleText.text = "<color=magenta>";
				}
				else if (this.agent.isPlayer == 4)
				{
					this.titleText.text = "<color=orange>";
				}
				Text text2 = this.titleText;
				string text3 = text2.text;
				text2.text = string.Concat(new string[]
				{
					text3,
					this.gc.nameDB.GetName("Loadouts", "Interface"),
					" (",
					this.gc.nameDB.GetName("Player" + this.agent.isPlayer, "Interface"),
					")</color>"
				});
			}
			else
			{
				this.titleText.text = this.gc.nameDB.GetName("Loadouts", "Interface");
			}
			if ((!this.gc.coopMode && !this.gc.fourPlayerMode) || this.agent.isPlayer != 1)
			{
				this.nuggetSlot.gameObject.SetActive(true);
				if (!this.gc.coopMode && !this.gc.fourPlayerMode)
				{
					this.gc.nuggetDisplay.gameObject.SetActive(false);
				}
			}
			else
			{
				this.nuggetSlot.gameObject.SetActive(false);
			}
			if (!this.hasSetupLoadouts)
			{
				this.hasSetupLoadouts = true;
				this.loadoutList.Clear();
				for (int i = 0; i < 5; i++)
				{
					int num2 = 0;
					Unlock unlock;
					do
					{
						unlock = this.gc.sessionDataBig.itemUnlocks[global::UnityEngine.Random.Range(0, this.gc.sessionDataBig.itemUnlocks.Count)];
						if (!unlock.unlocked || this.loadoutList.Contains(unlock) || unlock.notActive)
						{
							unlock = null;
						}
						num2++;
					}
					while (num2 < 500 && unlock == null);
					this.loadoutList.Add(unlock);
				}
			}
			this.gc.mainGUI.scrollingMenuScript.loadingLoadouts = true;
			this.SortUnlocks(this.loadoutList, "Loadout");
			this.gc.mainGUI.scrollingMenuScript.loadingLoadouts = false;
			this.numButtons = 5f;
			goto IL_0EC6;
		case "TraitUnlocks":
			this.titleText.text = this.gc.nameDB.GetName("TraitUnlocks", "Interface");
			if ((!this.gc.coopMode && !this.gc.fourPlayerMode) || this.agent.isPlayer != 1)
			{
				this.nuggetSlot.gameObject.SetActive(true);
				if (!this.gc.coopMode && !this.gc.fourPlayerMode)
				{
					this.gc.nuggetDisplay.gameObject.SetActive(false);
				}
			}
			else
			{
				this.nuggetSlot.gameObject.SetActive(false);
			}
			this.numButtons = (float)Unlock.traitCount;
			this.SortUnlocks(this.gc.sessionDataBig.traitUnlocks, "Trait");
			goto IL_0EC6;
		case "Traits":
			if (this.gc.coopMode)
			{
				if (this.agent.isPlayer == 1)
				{
					this.titleText.text = "<color=cyan>";
				}
				else if (this.agent.isPlayer == 2)
				{
					this.titleText.text = "<color=lime>";
				}
				else if (this.agent.isPlayer == 3)
				{
					this.titleText.text = "<color=magenta>";
				}
				else if (this.agent.isPlayer == 4)
				{
					this.titleText.text = "<color=orange>";
				}
				Text text4 = this.titleText;
				string text3 = text4.text;
				text4.text = string.Concat(new string[]
				{
					text3,
					this.gc.nameDB.GetName("TraitSelection", "Interface"),
					" (",
					this.gc.nameDB.GetName("Player" + this.agent.isPlayer, "Interface"),
					")</color>"
				});
			}
			else
			{
				this.titleText.text = this.gc.nameDB.GetName("TraitSelection", "Interface");
			}
			this.nuggetSlot.gameObject.SetActive(false);
			if (this.agent.statusEffects.hasTrait("MoreTraitChoices"))
			{
				this.numButtons = 5f;
			}
			else
			{
				this.numButtons = 3f;
			}
			goto IL_0EC6;
		case "Rewards":
			if (this.gc.coopMode)
			{
				if (this.agent.isPlayer == 1)
				{
					this.titleText.text = "<color=cyan>";
				}
				else
				{
					this.titleText.text = "<color=lime>";
				}
				Text text5 = this.titleText;
				string text3 = text5.text;
				text5.text = string.Concat(new string[]
				{
					text3,
					this.gc.nameDB.GetName("RewardSelection", "Interface"),
					" (",
					this.gc.nameDB.GetName("Player" + this.agent.isPlayer, "Interface"),
					")</color>"
				});
			}
			else
			{
				this.titleText.text = this.gc.nameDB.GetName("RewardSelection", "Interface");
			}
			this.nuggetSlot.gameObject.SetActive(false);
			this.numButtons = 4f;
			goto IL_0EC6;
		case "Achievements":
			this.titleText.text = this.gc.nameDB.GetName("Achievements", "Interface");
			this.nuggetSlot.gameObject.SetActive(false);
			this.numButtons = (float)Unlock.achievementCount;
			goto IL_0EC6;
		case "LevelFeelings":
			this.titleText.text = this.gc.nameDB.GetName("LevelFeelings", "Interface");
			this.nuggetSlot.gameObject.SetActive(false);
			this.numButtons = 3f;
			goto IL_0EC6;
		}
		this.numButtons = 24f;
		IL_0EC6:
		if (this.numButtons <= this.numButtonsOnScreen)
		{
			this.scrollBar.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBar.gameObject.SetActive(true);
		}
		foreach (ButtonHelper buttonHelper in this.buttons)
		{
			if (buttonHelper != null)
			{
				buttonHelper.gameObject.SetActive(false);
			}
			buttonHelper.scrollingHighlighted = false;
			buttonHelper.scrollingHighlighted2 = false;
			buttonHelper.scrollingHighlighted3 = false;
			buttonHelper.scrollingHighlighted4 = false;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = buttonHelper.solidObjectButton;
			buttonHelper.button.spriteState = spriteState;
			buttonHelper.button.interactable = true;
		}
		this.buttons.Clear();
		this.detailsTitle.text = string.Empty;
		this.detailsText.text = string.Empty;
		this.detailsImage.gameObject.SetActive(false);
		this.SetInstructionText();
		this.twitchCountdownLimit = this.gc.sessionDataBig.twitchVoteDuration;
		this.twitchButtonNum = 0;
		this.gc.twitchFunctions.voteCount = new int[20];
		this.timeOnMenu = 0f;
		this.canPressButtons = true;
		if (this.agent.controllerType == "Keyboard")
		{
			base.GetComponent<CanvasGroup>().blocksRaycasts = true;
		}
		else
		{
			base.GetComponent<CanvasGroup>().blocksRaycasts = false;
		}
		this.needSave = false;
		this.smallTraitList.Clear();
		this.smallRewardList.Clear();
		this.smallLevelFeelingList.Clear();
		float num3 = -(this.yOffset / 2f);
		this.totalSize = this.numButtons * this.yOffset;
		RectTransform component2 = this.content.GetComponent<RectTransform>();
		component2.sizeDelta = new Vector2(component2.rect.width, this.totalSize);
		bool flag = false;
		base.StartCoroutine(this.MakeButtonsVisible());
		int num4 = 0;
		while ((float)num4 < this.numButtons)
		{
			GameObject gameObject = this.buttonCache[num4];
			gameObject.SetActive(true);
			ButtonHelper component3 = gameObject.GetComponent<ButtonHelper>();
			component3.transform.localScale = new Vector3(1f, 1f, 1f);
			component3.transform.localPosition = new Vector3(0f, num3, 0f);
			component3.mainGUI = this.agent.mainGUI;
			component3.worldSpaceGUI = this.agent.worldSpaceGUI;
			component3.scrollingMenu = this;
			component3.isScrollingMenuButton = true;
			component3.canvas = this.canvas;
			component3.hasCanvas = true;
			component3.myText.resizeTextForBestFit = true;
			component3.scrollingButtonNum = num4;
			component3.agent = this.agent;
			component3.scrollingButtonUnlock = null;
			component3.scrollingButtonItem = null;
			component3.scrollingButtonAgentName = string.Empty;
			component3.scrollingButtonLevelFeeling = string.Empty;
			component3.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttons.Add(component3);
			num3 -= this.yOffset;
			string text6 = this.menuType;
			switch (text6)
			{
			case "Challenges":
				this.SetupChallenges(component3, this.listUnlocks[num4]);
				break;
			case "Floors":
				component3.scrollingButtonType = this.gc.sessionDataBig.floorUnlocks[num4].unlockName;
				component3.myText.text = this.gc.nameDB.GetName(this.gc.sessionDataBig.floorUnlocks[num4].unlockName + "Name", "Interface");
				component3.scrollingButtonUnlock = this.gc.sessionDataBig.floorUnlocks[num4];
				if (!this.gc.sessionDataBig.floorUnlocks[num4].unlocked)
				{
					component3.scrollingHighlighted3 = true;
					SpriteState spriteState2 = default(SpriteState);
					spriteState2.highlightedSprite = component3.solidObjectButtonRed;
					component3.button.spriteState = spriteState2;
					component3.button.interactable = true;
				}
				break;
			case "Achievements":
				component3.scrollingButtonType = this.gc.sessionDataBig.achievementUnlocks[num4].unlockName;
				component3.myText.text = this.gc.nameDB.GetName(this.gc.sessionDataBig.achievementUnlocks[num4].unlockName, "Unlock");
				component3.scrollingButtonUnlock = this.gc.sessionDataBig.achievementUnlocks[num4];
				if (!this.gc.sessionDataBig.achievementUnlocks[num4].unlocked)
				{
					component3.button.interactable = false;
				}
				break;
			case "Items":
				this.SetupItemUnlocks(component3, this.listUnlocks[num4]);
				break;
			case "FreeItems":
				this.SetupFreeItems(component3, this.listUnlocks[num4]);
				break;
			case "CharacterSelect":
				this.SetupCharacterSelect(component3, this.gc.mainGUI.characterSelectScript.slotAgentTypes[num4]);
				break;
			case "Loadouts":
				this.SetupLoadouts(component3, this.listUnlocks[num4]);
				break;
			case "TraitUnlocks":
				this.SetupTraitUnlocks(component3, this.listUnlocks[num4]);
				break;
			case "Traits":
			{
				Unlock unlock2 = null;
				int num5 = 0;
				if (!flag)
				{
					flag = true;
					if (this.gc.sessionDataBig.dailyRun)
					{
						do
						{
							unlock2 = this.gc.sessionDataBig.traitUnlocks[global::UnityEngine.Random.Range(0, this.gc.sessionDataBig.traitUnlocks.Count)];
							num5++;
						}
						while ((this.smallTraitList.Contains(unlock2) || this.agent.statusEffects.hasTrait(unlock2.unlockName) || !this.CanHaveTrait(unlock2)) && num5 < 500);
					}
					else
					{
						bool flag2 = false;
						if (this.gc.sessionDataBig.newTraitQueue.Count > 0)
						{
							int j = 0;
							while (j < this.gc.sessionDataBig.newTraitQueue.Count)
							{
								Unlock unlock3 = this.gc.unlocks.GetUnlock(this.gc.sessionDataBig.newTraitQueue[j], "Trait");
								if (!this.agent.statusEffects.hasTrait(unlock3.unlockName) && this.CanHaveTrait(unlock3))
								{
									if (unlock3.notActive)
									{
										this.gc.sessionDataBig.newTraitQueue.RemoveAt(j);
										break;
									}
									unlock2 = unlock3;
									this.gc.sessionDataBig.newTraitQueue.RemoveAt(j);
									flag2 = true;
									break;
								}
								else
								{
									j++;
								}
							}
						}
						if (!flag2)
						{
							do
							{
								unlock2 = this.gc.sessionDataBig.traitUnlocks[global::UnityEngine.Random.Range(0, this.gc.sessionDataBig.traitUnlocks.Count)];
								num5++;
							}
							while ((this.smallTraitList.Contains(unlock2) || this.agent.statusEffects.hasTrait(unlock2.unlockName) || !unlock2.unlocked || unlock2.notActive || !this.CanHaveTrait(unlock2)) && num5 < 500);
						}
					}
				}
				else if (this.gc.sessionDataBig.dailyRun)
				{
					do
					{
						unlock2 = this.gc.sessionDataBig.traitUnlocks[global::UnityEngine.Random.Range(0, this.gc.sessionDataBig.traitUnlocks.Count)];
						num5++;
					}
					while ((this.smallTraitList.Contains(unlock2) || this.agent.statusEffects.hasTrait(unlock2.unlockName) || !this.CanHaveTrait(unlock2)) && num5 < 500);
				}
				else
				{
					do
					{
						unlock2 = this.gc.sessionDataBig.traitUnlocks[global::UnityEngine.Random.Range(0, this.gc.sessionDataBig.traitUnlocks.Count)];
						num5++;
					}
					while ((this.smallTraitList.Contains(unlock2) || this.agent.statusEffects.hasTrait(unlock2.unlockName) || !unlock2.unlocked || unlock2.notActive || !this.CanHaveTrait(unlock2)) && num5 < 500);
				}
				if (num5 == 500)
				{
					this.numButtons -= 1f;
					num4--;
					this.buttons.Remove(component3);
					gameObject.SetActive(false);
					num3 += this.yOffset;
					if (this.numButtons == 0f)
					{
						this.agent.skillPoints.levelsGained = 0;
						if (!this.gc.coopMode && !this.gc.fourPlayerMode)
						{
							if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && (this.gc.sessionData.nextLevelFeeling == string.Empty || this.gc.sessionData.nextLevelFeeling == null) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != string.Empty)
							{
								base.StartCoroutine(this.ShowMenuDelay("LevelFeelings", this.gc.playerAgent));
							}
							else
							{
								base.StartCoroutine(this.NextLevelDelay());
							}
						}
						else if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							base.StartCoroutine(this.PersonalMenuDelay());
						}
					}
				}
				else
				{
					this.smallTraitList.Add(unlock2);
					component3.scrollingButtonType = this.smallTraitList[num4].unlockName;
					this.twitchButtonNum++;
					this.RefreshButtonText(num4, component3);
					component3.scrollingButtonUnlock = this.smallTraitList[num4];
				}
				break;
			}
			case "Rewards":
			{
				string text7 = this.gc.quests.GetRewardItem(false);
				text7 = this.gc.playerAgent.inventory.SwapWeaponTypes(text7);
				if (text7 == string.Empty || text7 == null)
				{
					this.numButtons -= 1f;
					num4--;
					this.buttons.Remove(component3);
					gameObject.SetActive(false);
					num3 += this.yOffset;
				}
				else
				{
					InvItem invItem = new InvItem();
					invItem.invItemName = text7;
					invItem.SetupDetails(false);
					invItem.invItemCount = invItem.rewardCount;
					this.smallRewardList.Add(invItem);
					component3.scrollingButtonType = this.smallRewardList[num4].invItemName;
					this.twitchButtonNum++;
					this.RefreshButtonText(num4, component3);
					component3.scrollingButtonItem = this.smallRewardList[num4];
				}
				break;
			}
			case "LevelFeelings":
			{
				string levelFeeling = this.gc.levelFeelingsScript.GetLevelFeeling();
				if (levelFeeling == string.Empty || levelFeeling == null)
				{
					this.numButtons -= 1f;
					num4--;
					this.buttons.Remove(component3);
					gameObject.SetActive(false);
					num3 += this.yOffset;
				}
				else
				{
					this.smallLevelFeelingList.Add(levelFeeling);
					component3.scrollingButtonType = levelFeeling;
					this.twitchButtonNum++;
					this.RefreshButtonText(num4, component3);
					component3.scrollingButtonLevelFeeling = this.smallLevelFeelingList[num4];
				}
				break;
			}
			}
			IL_1CAF:
			num4++;
			continue;
			goto IL_1CAF;
		}
		bool flag3 = false;
		if (this.gc.twitchMode && (this.menuType == "Traits" || this.menuType == "Rewards" || this.menuType == "LevelFeelings"))
		{
			flag3 = true;
		}
		if ((((this.menuType == "Traits" && this.gc.sessionDataBig.twitchTraits) || (this.menuType == "Rewards" && this.gc.sessionDataBig.twitchRewards) || (this.menuType == "LevelFeelings" && this.gc.sessionDataBig.twitchLevelFeelings)) && this.gc.sessionDataBig.twitchOn) || flag3)
		{
			this.twitchCountdownOn = true;
			this.twitchCountdown = 0f;
			if (this.menuType == "LevelFeelings")
			{
				this.agent.objectMult.SendChatAnnouncement("WaitingForTwitchVoteDisasters", string.Empty, string.Empty);
			}
			else if (this.menuType == "Traits")
			{
				this.agent.objectMult.SendChatAnnouncement("WaitingForTwitchVoteTraits", string.Empty, string.Empty);
			}
			this.gc.twitchFunctions.NewVote(this.numButtons);
		}
		if (this.needSave)
		{
			this.gc.unlocks.SaveUnlockData();
		}
		if (this.agent.controllerType == "Gamepad" && this.buttons.Count > 0)
		{
			this.agent.mainGUI.curSelected = this.buttons[0].GetComponent<Selectable>();
			this.agent.mainGUI.curSelectedChild = 0;
		}
		this.scrollBar.value = 1f;
		if (this.twitchButtonNum > 0)
		{
			this.gc.twitchFunctions.twitchVoteText.text = this.gc.nameDB.GetName("TwitchVote", "Interface") + "<color=yellow> ";
			for (int k = 0; k < this.twitchButtonNum; k++)
			{
				Text twitchVoteText = this.gc.twitchFunctions.twitchVoteText;
				twitchVoteText.text = twitchVoteText.text + "#" + (k + 1);
				if (k != this.twitchButtonNum - 1)
				{
					Text twitchVoteText2 = this.gc.twitchFunctions.twitchVoteText;
					twitchVoteText2.text += "</color><color=white>, </color><color=yellow>";
				}
			}
			Text twitchVoteText3 = this.gc.twitchFunctions.twitchVoteText;
			twitchVoteText3.text += "</color>...";
			string text8 = string.Empty;
			text8 = text8 + "/me *** " + this.gc.nameDB.GetName("TwitchVoteChat", "Interface");
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.menuType == "Traits")
			{
				text8 = text8 + " (" + this.gc.nameDB.GetName("PlayerMarker" + this.agent.isPlayer, "Interface") + ")";
			}
			text8 += ":  ";
			if (this.menuType == "Traits")
			{
				for (int l = 0; l < this.smallTraitList.Count; l++)
				{
					string text3 = text8;
					text8 = string.Concat(new object[]
					{
						text3,
						"#",
						l + 1 + (this.agent.isPlayer - 1) * 5,
						" - ",
						this.gc.nameDB.GetName(this.smallTraitList[l].unlockName, "StatusEffect")
					});
					if (l != this.smallTraitList.Count - 1)
					{
						text8 += " | ";
					}
				}
			}
			else if (this.menuType == "Rewards")
			{
				for (int m = 0; m < this.smallRewardList.Count; m++)
				{
					string text3 = text8;
					text8 = string.Concat(new object[]
					{
						text3,
						"#",
						m + 1 + (this.agent.isPlayer - 1) * 5,
						" - ",
						this.gc.nameDB.GetName(this.smallRewardList[m].invItemName, "Item")
					});
					if (m != this.smallRewardList.Count - 1)
					{
						text8 += " | ";
					}
				}
			}
			else if (this.menuType == "LevelFeelings")
			{
				for (int n = 0; n < this.smallLevelFeelingList.Count; n++)
				{
					string text3 = text8;
					text8 = string.Concat(new object[]
					{
						text3,
						"#",
						n + 1 + (this.agent.isPlayer - 1) * 5,
						" - ",
						this.gc.nameDB.GetName("LevelFeeling" + this.smallLevelFeelingList[n] + "_Name", "Interface")
					});
					if (n != this.smallLevelFeelingList.Count - 1)
					{
						text8 += " | ";
					}
				}
			}
			text8 += " ***";
			this.gc.twitchFunctions.CreateVoteText(text8);
		}
	}

	public IEnumerator MakeButtonsVisible()
	{
		yield return null;
		foreach (ButtonHelper buttonHelper in this.buttons)
		{
			buttonHelper.GetComponent<CanvasGroup>().alpha = 1f;
		}
		yield break;
	}

	public void SetupChallenges(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		myButtonHelper.myText.text = this.gc.unlocks.GetChallengeName(myUnlock.unlockName);
		myButtonHelper.scrollingButtonUnlock = myUnlock;
		if (!myUnlock.unlocked)
		{
			myButtonHelper.scrollingHighlighted3 = true;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonRed;
			myButtonHelper.button.spriteState = spriteState;
			myButtonHelper.button.interactable = true;
		}
		else if (this.gc.challenges.Contains(myButtonHelper.scrollingButtonType))
		{
			myButtonHelper.scrollingHighlighted = true;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState2;
		}
		else
		{
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			myButtonHelper.scrollingHighlighted4 = false;
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState3;
			myButtonHelper.button.interactable = true;
		}
	}

	public void SetupItemUnlocks(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		bool flag = true;
		if (!myUnlock.nowAvailable)
		{
			foreach (string text in myUnlock.prerequisites)
			{
				if (!this.gc.unlocks.IsUnlocked(text, "Item"))
				{
					flag = false;
				}
			}
			if (flag)
			{
				myUnlock.nowAvailable = true;
				this.needSave = true;
			}
		}
		if (!flag)
		{
			myButtonHelper.myText.text = "?????";
			myButtonHelper.scrollingHighlighted3 = true;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonRed;
			myButtonHelper.button.spriteState = spriteState;
			myButtonHelper.button.interactable = true;
		}
		else if (!myUnlock.unlocked)
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost;
			myButtonHelper.scrollingHighlighted2 = true;
			myButtonHelper.scrollingHighlighted3 = false;
			myButtonHelper.scrollingHighlighted4 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButtonLocked;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		else
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			if (myUnlock.notActive)
			{
				myButtonHelper.scrollingHighlighted4 = true;
			}
			else
			{
				myButtonHelper.scrollingHighlighted4 = false;
			}
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState3;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void SetupFreeItems(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		bool flag = true;
		if (!myUnlock.nowAvailable)
		{
			foreach (string text in myUnlock.prerequisites)
			{
				if (!this.gc.unlocks.IsUnlocked(text, "Item"))
				{
					flag = false;
				}
			}
			if (flag)
			{
				myUnlock.nowAvailable = true;
				this.needSave = true;
			}
		}
		if (!flag)
		{
			myButtonHelper.myText.text = "?????";
			myButtonHelper.scrollingHighlighted3 = true;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonRed;
			myButtonHelper.button.spriteState = spriteState;
			myButtonHelper.button.interactable = true;
		}
		else if (!myUnlock.unlocked)
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonHelper.scrollingHighlighted3 = true;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButtonRed;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		else
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			myButtonHelper.scrollingHighlighted4 = false;
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState3;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void SetupCharacterSelect(ButtonHelper myButtonHelper, string agentName)
	{
		myButtonHelper.scrollingButtonType = agentName;
		myButtonHelper.myText.text = this.gc.nameDB.GetName(agentName, "Agent");
		myButtonHelper.scrollingHighlighted2 = false;
		myButtonHelper.scrollingHighlighted3 = false;
		myButtonHelper.scrollingHighlighted4 = false;
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = myButtonHelper.solidObjectButton;
		myButtonHelper.button.spriteState = spriteState;
		myButtonHelper.button.interactable = true;
		myButtonHelper.scrollingButtonUnlock = null;
		myButtonHelper.scrollingButtonAgentName = agentName;
	}

	public void SetupTraitUnlocks(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		bool flag = true;
		if (!myUnlock.nowAvailable)
		{
			foreach (string text in myUnlock.prerequisites)
			{
				if (!this.gc.unlocks.IsUnlocked(text, "Trait"))
				{
					flag = false;
				}
			}
			if (flag)
			{
				myUnlock.nowAvailable = true;
				this.needSave = true;
			}
		}
		if (!flag)
		{
			myButtonHelper.myText.text = "?????";
			myButtonHelper.scrollingHighlighted3 = true;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonRed;
			myButtonHelper.button.spriteState = spriteState;
			myButtonHelper.button.interactable = true;
		}
		else if (!myUnlock.unlocked)
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " - $" + myUnlock.cost;
			myButtonHelper.scrollingHighlighted2 = true;
			myButtonHelper.scrollingHighlighted3 = false;
			myButtonHelper.scrollingHighlighted4 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButtonLocked;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		else
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			if (myUnlock.notActive)
			{
				myButtonHelper.scrollingHighlighted4 = true;
			}
			else
			{
				myButtonHelper.scrollingHighlighted4 = false;
			}
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState3;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void SetupLoadouts(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		bool flag = true;
		if (!myUnlock.nowAvailable)
		{
			foreach (string text in myUnlock.prerequisites)
			{
				if (!this.gc.unlocks.IsUnlocked(text, "Loadout"))
				{
					flag = false;
				}
			}
			if (flag)
			{
				myUnlock.nowAvailable = true;
				this.needSave = true;
			}
		}
		if ((this.agent.isPlayer == 1 && this.gc.sessionDataBig.loadouts1.Contains(myButtonHelper.scrollingButtonType)) || (this.agent.isPlayer == 2 && this.gc.sessionDataBig.loadouts2.Contains(myButtonHelper.scrollingButtonType)) || (this.agent.isPlayer == 3 && this.gc.sessionDataBig.loadouts3.Contains(myButtonHelper.scrollingButtonType)) || (this.agent.isPlayer == 4 && this.gc.sessionDataBig.loadouts4.Contains(myButtonHelper.scrollingButtonType)))
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myUnlock.unlockName;
			invItem.SetupDetails(false);
			if (invItem.rewardCount != 1 && !invItem.isArmor && !invItem.isArmorHead && invItem.itemType != "WeaponMelee")
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem.rewardCount,
					") - $",
					myUnlock.cost2
				});
			}
			else
			{
				myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2;
			}
			myButtonHelper.scrollingHighlighted = true;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			myButtonHelper.scrollingHighlighted4 = false;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState;
		}
		else
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = myUnlock.unlockName;
			invItem2.SetupDetails(false);
			if (invItem2.rewardCount != 1 && !invItem2.isArmor && !invItem2.isArmorHead && invItem2.itemType != "WeaponMelee")
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem2.rewardCount,
					") - $",
					myUnlock.cost2
				});
			}
			else
			{
				myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2;
			}
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			myButtonHelper.scrollingHighlighted4 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void CloseScrollingMenu()
	{
		if (this.gc.loadComplete && !this.gc.twitchFunctions.justStartedNewVote)
		{
			this.gc.twitchFunctions.twitchVote.SetActive(false);
		}
		if (this.menuType == "Items" || this.menuType == "Loadouts" || this.menuType == "TraitUnlocks")
		{
			this.gc.nuggetDisplay.gameObject.SetActive(true);
		}
	}

	public void SetInstructionText()
	{
		string text = this.menuType;
		switch (text)
		{
		case "Challenges":
			this.instructionTextMain.text = this.gc.nameDB.GetName("ChallengesInstr", "Interface");
			if (!this.gc.serverPlayer)
			{
				Text text2 = this.instructionTextMain;
				text2.text = text2.text + " <color=red>(" + this.gc.nameDB.GetName("HostOnly", "Interface") + ")</color>";
			}
			break;
		case "Floors":
			this.instructionTextMain.text = this.gc.nameDB.GetName("FloorsInstr", "Interface");
			break;
		case "Items":
			this.instructionTextMain.text = this.gc.nameDB.GetName("ItemsInstr", "Interface");
			break;
		case "FreeItems":
			this.instructionTextMain.text = this.gc.nameDB.GetName("FreeItemsInstr", "Interface");
			break;
		case "CharacterSelect":
			this.instructionTextMain.text = this.gc.nameDB.GetName("CharacterSelectScrollingInstr", "Interface");
			break;
		case "Loadouts":
			this.instructionTextMain.text = this.gc.nameDB.GetName("LoadoutsInstr", "Interface");
			break;
		case "TraitUnlocks":
			this.instructionTextMain.text = this.gc.nameDB.GetName("TraitUnlocksInstr", "Interface");
			break;
		case "Traits":
			this.instructionTextMain.text = this.gc.nameDB.GetName("TraitsInstr", "Interface");
			break;
		case "Rewards":
			this.instructionTextMain.text = this.gc.nameDB.GetName("RewardsInstr", "Interface");
			break;
		case "Achievements":
			this.instructionTextMain.text = this.gc.nameDB.GetName("AchievementsInstr", "Interface");
			break;
		case "LevelFeelings":
			this.instructionTextMain.text = this.gc.nameDB.GetName("LevelFeelingsInstr", "Interface");
			break;
		}
		if (this.agent.controllerType == "Keyboard")
		{
		}
		string empty = string.Empty;
		if (this.agent.isPlayer != 2)
		{
			if (this.agent.isPlayer != 3)
			{
				if (this.agent.isPlayer == 4)
				{
				}
			}
		}
		this.instructionTextImage2.sprite = this.gc.playerControl.buttonA;
		this.instructionTextImage3.sprite = this.gc.playerControl.buttonRT;
		this.instructionTextImage4.sprite = this.gc.playerControl.buttonLT;
		if (this.isPersonal)
		{
			this.instructionTextImage5.sprite = this.gc.playerControl.buttonDPad;
		}
		if (this.agent.controllerTypeSpecific == "Keyboard")
		{
			this.instructionText1.text = string.Empty;
			this.instructionText2.text = string.Empty;
			this.instructionText3.text = string.Empty;
			this.instructionTextImage1.gameObject.SetActive(false);
			this.instructionTextImage2.gameObject.SetActive(false);
			this.instructionTextImage3.gameObject.SetActive(false);
			this.instructionTextImage4.gameObject.SetActive(false);
			if (this.isPersonal)
			{
				this.instructionText4.text = string.Empty;
				this.instructionTextImage5.gameObject.SetActive(false);
			}
		}
		else
		{
			this.instructionText1.text = string.Empty;
			this.instructionText2.text = this.gc.nameDB.GetName("ScrollingInstr4", "Interface");
			this.instructionText3.text = this.gc.nameDB.GetName("ScrollingInstr5", "Interface");
			Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
			Vector3 localPosition2 = this.instructionText2.rectTransform.localPosition;
			Vector3 localPosition3 = this.instructionText3.rectTransform.localPosition;
			if (this.isPersonal)
			{
				this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition.y, localPosition.z);
				this.instructionText2.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
				this.instructionText3.rectTransform.localPosition = new Vector3(0f, localPosition3.y, localPosition3.z);
			}
			else
			{
				this.instructionText1.rectTransform.localPosition = new Vector3(54f, localPosition.y, localPosition.z);
				this.instructionText2.rectTransform.localPosition = new Vector3(54f, localPosition2.y, localPosition2.z);
				this.instructionText3.rectTransform.localPosition = new Vector3(54f, localPosition3.y, localPosition3.z);
			}
			this.instructionTextImage1.gameObject.SetActive(false);
			this.instructionTextImage2.gameObject.SetActive(true);
			this.instructionTextImage3.gameObject.SetActive(true);
			this.instructionTextImage4.gameObject.SetActive(true);
			if (this.isPersonal && this.menuType == "CharacterSelect")
			{
				this.instructionText4.text = this.gc.nameDB.GetName("ScrollingInstr6", "Interface");
				this.instructionTextImage5.gameObject.SetActive(true);
			}
			else if (this.isPersonal)
			{
				this.instructionText4.text = string.Empty;
				this.instructionTextImage5.gameObject.SetActive(false);
			}
		}
		if (this.menuType == "Traits" || this.menuType == "Floors")
		{
			this.instructionTextImage3.gameObject.SetActive(false);
			this.instructionTextImage4.gameObject.SetActive(false);
			this.instructionText3.text = string.Empty;
			if (this.isPersonal)
			{
				this.instructionText2.transform.localPosition = new Vector2(this.instructionText2OriginalPosition.x, this.instructionText2OriginalPosition.y - 30f);
				this.instructionTextImage2.transform.localPosition = new Vector2(-180f, this.instructionTextImage2OriginalPosition.y - 30f);
				this.instructionText4.text = string.Empty;
				this.instructionTextImage5.gameObject.SetActive(false);
				if (this.menuType == "Traits" && (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchTraits)))
				{
					this.instructionTextImage2.gameObject.SetActive(false);
					this.instructionText2.text = string.Empty;
				}
				else if (this.agent.controllerTypeSpecific != "Keyboard")
				{
					this.instructionTextImage2.gameObject.SetActive(true);
				}
			}
		}
		if (!this.isPersonal)
		{
			this.UpdateActiveCount();
		}
	}

	public void UpdateActiveCount()
	{
		if (this.menuType == "TraitUnlocks")
		{
			this.activeTraitCount = 0;
			int num = 0;
			for (int i = 0; i < this.gc.sessionDataBig.traitUnlocks.Count; i++)
			{
				if (!this.gc.sessionDataBig.traitUnlocks[i].notActive && this.gc.sessionDataBig.traitUnlocks[i].unlocked)
				{
					this.activeTraitCount++;
				}
				if (this.gc.sessionDataBig.traitUnlocks[i].unlocked)
				{
					num++;
				}
			}
			this.minTraits = (num - 12) / 3 + 12;
			if (!this.isPersonal)
			{
				if (this.agent.controllerType == "Keyboard")
				{
					this.instructionTextB1.text = this.gc.nameDB.GetName("PoolTraits1", "Interface");
				}
				else
				{
					this.instructionTextB1.text = string.Empty;
				}
				this.instructionTextB2.text = this.gc.nameDB.GetName("PoolTraits2", "Interface") + " " + this.activeTraitCount;
				this.instructionTextB3.text = this.gc.nameDB.GetName("PoolTraits3", "Interface") + " " + this.minTraits;
			}
		}
		if (this.menuType == "Items")
		{
			this.activeRewardCount = 0;
			int num2 = 0;
			for (int j = 0; j < this.gc.sessionDataBig.itemUnlocks.Count; j++)
			{
				if (!this.gc.sessionDataBig.itemUnlocks[j].notActive && this.gc.sessionDataBig.itemUnlocks[j].unlocked)
				{
					this.activeRewardCount++;
				}
				if (this.gc.sessionDataBig.itemUnlocks[j].unlocked)
				{
					num2++;
				}
			}
			this.minRewards = (num2 - 36) / 3 + 36;
			if (!this.isPersonal)
			{
				if (this.agent.controllerType == "Keyboard")
				{
					this.instructionTextB1.text = this.gc.nameDB.GetName("PoolRewards1", "Interface");
				}
				else
				{
					this.instructionTextB1.text = string.Empty;
				}
				this.instructionTextB2.text = this.gc.nameDB.GetName("PoolRewards2", "Interface") + " " + this.activeRewardCount;
				this.instructionTextB3.text = this.gc.nameDB.GetName("PoolRewards3", "Interface") + " " + this.minRewards;
			}
		}
	}

	public void ActiveCountFlash()
	{
		if (!this.isPersonal)
		{
			base.StartCoroutine(this.ActiveCountFlash2());
		}
	}

	private IEnumerator ActiveCountFlash2()
	{
		this.instructionTextB1.color = Color.red;
		this.instructionTextB2.color = Color.red;
		this.instructionTextB3.color = Color.red;
		yield return null;
		yield return null;
		yield return null;
		this.instructionTextB1.color = Color.white;
		this.instructionTextB2.color = Color.white;
		this.instructionTextB3.color = Color.white;
		yield break;
	}

	public void UpdateOtherVisibleMenus(string menuType)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.multiplayerMode)
			{
				ScrollingMenu scrollingMenuScript = this.gc.playerAgent.mainGUI.scrollingMenuScript;
				if (this.gc.playerAgent.mainGUI.openedScrollingMenu && this.gc.playerAgent.mainGUI.scrollingMenuScript.menuType == menuType)
				{
					int num = 0;
					while ((float)num < scrollingMenuScript.numButtons)
					{
						if (menuType == "Challenges")
						{
							scrollingMenuScript.SetupChallenges(scrollingMenuScript.buttons[num], scrollingMenuScript.listUnlocks[num]);
						}
						num++;
					}
				}
			}
		}
		else
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				ScrollingMenu scrollingMenuPersonalScript = this.gc.playerAgentList[i].mainGUI.scrollingMenuPersonalScript;
				if (this.gc.playerAgentList[i].mainGUI.openedScrollingMenuPersonal && this.gc.playerAgentList[i] != this.agent && scrollingMenuPersonalScript.menuType == menuType)
				{
					int num2 = 0;
					while ((float)num2 < scrollingMenuPersonalScript.numButtons)
					{
						if (menuType == "Loadouts")
						{
							scrollingMenuPersonalScript.SetupLoadouts(scrollingMenuPersonalScript.buttons[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
						}
						else if (menuType == "Items")
						{
							scrollingMenuPersonalScript.SetupItemUnlocks(scrollingMenuPersonalScript.buttons[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
						}
						else if (menuType == "TraitUnlocks")
						{
							scrollingMenuPersonalScript.SetupTraitUnlocks(scrollingMenuPersonalScript.buttons[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
						}
						else if (menuType == "Challenges")
						{
							scrollingMenuPersonalScript.SetupChallenges(scrollingMenuPersonalScript.buttons[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
						}
						num2++;
					}
				}
			}
		}
	}

	public void PushedButton(ButtonHelper myButton)
	{
		if (this.menuType == "Challenges")
		{
			if (myButton.scrollingButtonUnlock.unlocked && this.gc.serverPlayer)
			{
				if (myButton.scrollingButtonType == "ClearAll")
				{
					foreach (ButtonHelper buttonHelper in this.buttons)
					{
						if (buttonHelper.scrollingHighlighted)
						{
							buttonHelper.scrollingHighlighted = false;
							SpriteState spriteState = default(SpriteState);
							spriteState.highlightedSprite = buttonHelper.solidObjectButton;
							buttonHelper.button.spriteState = spriteState;
							this.gc.challenges.Remove(buttonHelper.scrollingButtonType);
							this.gc.originalChallenges.Remove(buttonHelper.scrollingButtonType);
							if (buttonHelper.scrollingButtonUnlock.unlockName == "SuperSpecialCharacters")
							{
								this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
							}
						}
					}
					if (this.gc.multiplayerMode && this.gc.serverPlayer)
					{
						this.agent.objectMult.SendChatAnnouncement("ClearedAllChallenges", string.Empty, string.Empty);
					}
				}
				else if (!(myButton.scrollingButtonType == "CreateAMutator"))
				{
					if (!myButton.scrollingHighlighted)
					{
						foreach (string text in myButton.scrollingButtonUnlock.cancellations)
						{
							if (this.gc.challenges.Contains(text))
							{
								foreach (ButtonHelper buttonHelper2 in this.buttons)
								{
									if (buttonHelper2.scrollingButtonType == text)
									{
										buttonHelper2.scrollingHighlighted = false;
										SpriteState spriteState2 = default(SpriteState);
										spriteState2.highlightedSprite = buttonHelper2.solidObjectButton;
										buttonHelper2.button.spriteState = spriteState2;
										this.gc.challenges.Remove(buttonHelper2.scrollingButtonType);
										this.gc.originalChallenges.Remove(buttonHelper2.scrollingButtonType);
									}
								}
							}
						}
						myButton.scrollingHighlighted = true;
						SpriteState spriteState3 = default(SpriteState);
						spriteState3.highlightedSprite = myButton.solidObjectButtonSelected;
						myButton.button.spriteState = spriteState3;
						this.gc.challenges.Add(myButton.scrollingButtonType);
						this.gc.originalChallenges.Add(myButton.scrollingButtonType);
						if (myButton.scrollingButtonType == "SuperSpecialCharacters")
						{
							this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
						}
						if (this.gc.multiplayerMode && this.gc.serverPlayer)
						{
							this.agent.objectMult.SendChatAnnouncement("AddedChallenge", myButton.scrollingButtonType, string.Empty);
						}
					}
					else
					{
						myButton.scrollingHighlighted = false;
						SpriteState spriteState4 = default(SpriteState);
						spriteState4.highlightedSprite = myButton.solidObjectButton;
						myButton.button.spriteState = spriteState4;
						this.gc.challenges.Remove(myButton.scrollingButtonType);
						this.gc.originalChallenges.Remove(myButton.scrollingButtonType);
						if (myButton.scrollingButtonType == "SuperSpecialCharacters")
						{
							this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
						}
						if (this.gc.multiplayerMode && this.gc.serverPlayer)
						{
							this.agent.objectMult.SendChatAnnouncement("RemovedChallenge", myButton.scrollingButtonType, string.Empty);
						}
					}
				}
				this.gc.sessionDataBig.challenges = this.gc.challenges;
				this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
				this.gc.audioHandler.Play(this.gc.playerAgent, "ClickButton");
				this.gc.SetDailyRunText();
				this.UpdateOtherVisibleMenus(this.menuType);
			}
			else
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
		}
		else if (this.menuType == "Floors")
		{
			if (myButton.scrollingButtonUnlock.unlocked)
			{
				if (myButton.scrollingButtonType == "Floor4" && !this.gc.level4Ready)
				{
					return;
				}
				if (myButton.scrollingButtonType == "Floor5" && !this.gc.level5Ready)
				{
					return;
				}
				this.agent.mainGUI.HideScrollingMenu();
				this.gc.mainGUI.ShowCharacterSelect();
				bool flag = this.gc.challenges.Contains("QuickGame");
				string scrollingButtonType = myButton.scrollingButtonType;
				if (scrollingButtonType != null)
				{
					if (!(scrollingButtonType == "Floor1"))
					{
						if (!(scrollingButtonType == "Floor2"))
						{
							if (!(scrollingButtonType == "Floor3"))
							{
								if (!(scrollingButtonType == "Floor4"))
								{
									if (scrollingButtonType == "Floor5")
									{
										if (flag)
										{
											this.gc.sessionDataBig.elevatorLevel = 9;
										}
										else
										{
											this.gc.sessionDataBig.elevatorLevel = 13;
										}
									}
								}
								else if (flag)
								{
									this.gc.sessionDataBig.elevatorLevel = 7;
								}
								else
								{
									this.gc.sessionDataBig.elevatorLevel = 10;
								}
							}
							else if (flag)
							{
								this.gc.sessionDataBig.elevatorLevel = 5;
							}
							else
							{
								this.gc.sessionDataBig.elevatorLevel = 7;
							}
						}
						else if (flag)
						{
							this.gc.sessionDataBig.elevatorLevel = 3;
						}
						else
						{
							this.gc.sessionDataBig.elevatorLevel = 4;
						}
					}
					else
					{
						this.gc.sessionDataBig.elevatorLevel = 1;
					}
				}
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer)
					{
						this.gc.playerAgent.objectMult.SendChatAnnouncement("WantsToGo", myButton.scrollingButtonType, string.Empty);
						this.gc.playerAgent.objectMult.CallRpcForceShowCharacterSelect();
					}
					else
					{
						this.gc.playerAgent.objectMult.CallCmdForceShowCharacterSelect(myButton.scrollingButtonType);
					}
				}
			}
		}
		else if (this.menuType == "Traits")
		{
			if (!this.twitchCountdownOn)
			{
				myButton.scrollingHighlighted = true;
				SpriteState spriteState5 = default(SpriteState);
				spriteState5.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState5;
				if (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchTraits))
				{
					this.gc.twitchFunctions.ShowWinner(myButton.scrollingButtonUnlock.unlockName, "StatusEffect", this.agent.isPlayer);
				}
				if (this.agent == this.gc.playerAgent)
				{
					this.gc.playerAgent.statusEffects.AddTrait(myButton.scrollingButtonType);
					this.agent.addedEndLevelTrait = true;
					this.gc.playerAgent.skillPoints.levelsGained--;
					this.gc.sessionData.levelsGained[this.gc.playerAgent.isPlayer]--;
					this.gc.audioHandler.Play(this.agent, "AddTrait");
					this.gc.playerAgent.objectMult.SendChatAnnouncement("ChoseTrait", myButton.scrollingButtonType, string.Empty);
					this.canPressButtons = false;
					if (this.gc.playerAgent.skillPoints.levelsGained == 0)
					{
						if (!this.gc.coopMode && !this.gc.fourPlayerMode)
						{
							if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && (this.gc.sessionData.nextLevelFeeling == string.Empty || this.gc.sessionData.nextLevelFeeling == null) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != string.Empty)
							{
								base.StartCoroutine(this.ShowMenuDelay("LevelFeelings", this.gc.playerAgent));
							}
							else
							{
								base.StartCoroutine(this.NextLevelDelay());
							}
						}
						else if (this.gc.fourPlayerMode)
						{
							base.StartCoroutine(this.PersonalMenuDelay());
						}
						else if (this.gc.coopMode)
						{
							base.StartCoroutine(this.PersonalMenuDelay());
						}
					}
					else
					{
						foreach (ButtonHelper buttonHelper3 in this.buttons)
						{
							buttonHelper3.gameObject.SetActive(false);
						}
						base.Invoke("OpenScrollingMenu", 0.1f);
					}
				}
				else
				{
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						Agent agent = this.gc.playerAgentList[i];
						if (agent == this.agent)
						{
							agent.statusEffects.AddTrait(myButton.scrollingButtonType);
							agent.addedEndLevelTrait = true;
							agent.skillPoints.levelsGained--;
							this.gc.sessionData.levelsGained[agent.isPlayer]--;
							this.gc.audioHandler.Play(this.agent, "AddTrait");
							this.canPressButtons = false;
							if (agent.skillPoints.levelsGained == 0)
							{
								if (this.gc.coopMode || this.gc.fourPlayerMode)
								{
									base.StartCoroutine(this.PersonalMenuDelay());
								}
								else if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && (this.gc.sessionData.nextLevelFeeling == string.Empty || this.gc.sessionData.nextLevelFeeling == null) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != string.Empty)
								{
									base.StartCoroutine(this.ShowMenuDelay("LevelFeelings", this.gc.playerAgent));
								}
								else
								{
									base.StartCoroutine(this.NextLevelDelay());
								}
							}
							else
							{
								foreach (ButtonHelper buttonHelper4 in this.buttons)
								{
									buttonHelper4.gameObject.SetActive(false);
								}
								base.Invoke("OpenScrollingMenu", 0.1f);
							}
						}
					}
				}
			}
		}
		else if (this.menuType == "Items")
		{
			Unlock scrollingButtonUnlock = myButton.scrollingButtonUnlock;
			if (!scrollingButtonUnlock.unlocked && scrollingButtonUnlock.nowAvailable)
			{
				if (scrollingButtonUnlock.cost <= this.gc.sessionDataBig.nuggets)
				{
					this.gc.unlocks.SubtractNuggets(scrollingButtonUnlock.cost);
					this.gc.unlocks.DoUnlock(myButton.scrollingButtonType, "Item");
					this.UpdateActiveCount();
					this.gc.audioHandler.Play(this.agent, "BuyUnlock");
					int num = 0;
					while ((float)num < this.numButtons)
					{
						this.SetupItemUnlocks(this.buttons[num], this.listUnlocks[num]);
						num++;
					}
					this.UpdateOtherVisibleMenus(this.menuType);
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else if (!scrollingButtonUnlock.unlocked)
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
			else if (scrollingButtonUnlock.unlocked)
			{
				bool flag2 = true;
				if (!scrollingButtonUnlock.notActive && this.activeRewardCount <= this.minRewards)
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
					this.ActiveCountFlash();
					flag2 = false;
				}
				if (flag2)
				{
					if (scrollingButtonUnlock.notActive)
					{
						scrollingButtonUnlock.notActive = false;
					}
					else
					{
						scrollingButtonUnlock.notActive = true;
					}
					this.gc.audioHandler.Play(this.gc.playerAgent, "ClickButton");
					int num2 = 0;
					while ((float)num2 < this.numButtons)
					{
						this.SetupItemUnlocks(this.buttons[num2], this.listUnlocks[num2]);
						num2++;
					}
					this.UpdateOtherVisibleMenus(this.menuType);
					this.UpdateActiveCount();
					this.gc.unlocks.SaveUnlockData();
				}
			}
		}
		else if (this.menuType == "FreeItems")
		{
			Unlock scrollingButtonUnlock2 = myButton.scrollingButtonUnlock;
			if (scrollingButtonUnlock2.unlocked)
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = scrollingButtonUnlock2.unlockName;
				invItem.SetupDetails(false);
				invItem.invItemCount = invItem.initCount;
				this.agent.inventory.DontPlayPickupSounds(true);
				this.agent.agentInvDatabase.AddItemOrDrop(invItem);
				this.agent.inventory.DontPlayPickupSounds(false);
				this.gc.audioHandler.Play(this.agent, "UseItemTeleporter");
			}
			else
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
		}
		else if (this.menuType == "CharacterSelect")
		{
			this.agent.mainGUI.arcadeGUIScript.SelectedCharacter(myButton.scrollingButtonType);
		}
		else if (this.menuType == "Loadouts")
		{
			if (!myButton.scrollingHighlighted)
			{
				Unlock unlock = null;
				if (this.agent.isPlayer == 1 && this.gc.sessionDataBig.loadouts1.Count != 0)
				{
					unlock = this.gc.unlocks.GetUnlock(this.gc.sessionDataBig.loadouts1[0], "Item");
				}
				else if (this.agent.isPlayer == 2 && this.gc.sessionDataBig.loadouts2.Count != 0)
				{
					unlock = this.gc.unlocks.GetUnlock(this.gc.sessionDataBig.loadouts2[0], "Item");
				}
				else if (this.agent.isPlayer == 3 && this.gc.sessionDataBig.loadouts3.Count != 0)
				{
					unlock = this.gc.unlocks.GetUnlock(this.gc.sessionDataBig.loadouts3[0], "Item");
				}
				else if (this.agent.isPlayer == 4 && this.gc.sessionDataBig.loadouts4.Count != 0)
				{
					unlock = this.gc.unlocks.GetUnlock(this.gc.sessionDataBig.loadouts4[0], "Item");
				}
				int num3 = 0;
				int num4 = this.gc.sessionDataBig.nuggets;
				if (unlock != null)
				{
					num3 = unlock.cost2;
					num4 += num3;
				}
				if (myButton.scrollingButtonUnlock.cost2 <= num4)
				{
					this.gc.unlocks.SubtractNuggets(myButton.scrollingButtonUnlock.cost2 - num3);
					this.gc.sessionDataBig.loadoutNuggetsSpent = myButton.scrollingButtonUnlock.cost2;
					foreach (ButtonHelper buttonHelper5 in this.buttons)
					{
						buttonHelper5.scrollingHighlighted = false;
						SpriteState spriteState6 = default(SpriteState);
						spriteState6.highlightedSprite = buttonHelper5.solidObjectButton;
						buttonHelper5.button.spriteState = spriteState6;
					}
					myButton.scrollingHighlighted = true;
					SpriteState spriteState7 = default(SpriteState);
					spriteState7.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState7;
					if (this.agent.isPlayer == 1)
					{
						this.gc.sessionDataBig.loadouts1.Clear();
						this.gc.sessionDataBig.loadouts1.Add(myButton.scrollingButtonType);
					}
					else if (this.agent.isPlayer == 2)
					{
						this.gc.sessionDataBig.loadouts2.Clear();
						this.gc.sessionDataBig.loadouts2.Add(myButton.scrollingButtonType);
					}
					else if (this.agent.isPlayer == 3)
					{
						this.gc.sessionDataBig.loadouts3.Clear();
						this.gc.sessionDataBig.loadouts3.Add(myButton.scrollingButtonType);
					}
					else if (this.agent.isPlayer == 4)
					{
						this.gc.sessionDataBig.loadouts4.Clear();
						this.gc.sessionDataBig.loadouts4.Add(myButton.scrollingButtonType);
					}
					this.gc.audioHandler.Play(this.agent, "BuyItem");
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else
			{
				this.gc.unlocks.AddNuggets(myButton.scrollingButtonUnlock.cost2);
				this.gc.sessionDataBig.loadoutNuggetsSpent = 0;
				myButton.scrollingHighlighted = false;
				SpriteState spriteState8 = default(SpriteState);
				spriteState8.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState8;
				if (this.agent.isPlayer == 1)
				{
					this.gc.sessionDataBig.loadouts1.Remove(myButton.scrollingButtonType);
				}
				else if (this.agent.isPlayer == 2)
				{
					this.gc.sessionDataBig.loadouts2.Remove(myButton.scrollingButtonType);
				}
				else if (this.agent.isPlayer == 3)
				{
					this.gc.sessionDataBig.loadouts3.Remove(myButton.scrollingButtonType);
				}
				else if (this.agent.isPlayer == 4)
				{
					this.gc.sessionDataBig.loadouts4.Remove(myButton.scrollingButtonType);
				}
				this.gc.audioHandler.Play(this.agent, "SellItem");
			}
		}
		else if (this.menuType == "TraitUnlocks")
		{
			Unlock scrollingButtonUnlock3 = myButton.scrollingButtonUnlock;
			if (!scrollingButtonUnlock3.unlocked && scrollingButtonUnlock3.nowAvailable)
			{
				if (scrollingButtonUnlock3.cost <= this.gc.sessionDataBig.nuggets)
				{
					this.gc.unlocks.SubtractNuggets(scrollingButtonUnlock3.cost);
					this.gc.unlocks.DoUnlock(myButton.scrollingButtonType, "Trait");
					this.UpdateActiveCount();
					this.gc.audioHandler.Play(this.agent, "BuyUnlock");
					int num5 = 0;
					while ((float)num5 < this.numButtons)
					{
						this.SetupTraitUnlocks(this.buttons[num5], this.listUnlocks[num5]);
						num5++;
					}
					this.UpdateOtherVisibleMenus(this.menuType);
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else if (!scrollingButtonUnlock3.unlocked)
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
			else if (scrollingButtonUnlock3.unlocked)
			{
				bool flag3 = true;
				if (!scrollingButtonUnlock3.notActive && this.activeTraitCount <= this.minTraits)
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
					this.ActiveCountFlash();
					flag3 = false;
				}
				if (flag3)
				{
					if (scrollingButtonUnlock3.notActive)
					{
						scrollingButtonUnlock3.notActive = false;
					}
					else
					{
						scrollingButtonUnlock3.notActive = true;
					}
					this.gc.audioHandler.Play(this.gc.playerAgent, "ClickButton");
					int num6 = 0;
					while ((float)num6 < this.numButtons)
					{
						this.SetupTraitUnlocks(this.buttons[num6], this.listUnlocks[num6]);
						num6++;
					}
					this.UpdateOtherVisibleMenus(this.menuType);
					this.UpdateActiveCount();
					this.gc.unlocks.SaveUnlockData();
				}
			}
		}
		else if (this.menuType == "Rewards")
		{
			if (!this.twitchCountdownOn)
			{
				myButton.scrollingHighlighted = true;
				SpriteState spriteState9 = default(SpriteState);
				spriteState9.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState9;
				this.gc.audioHandler.Play(this.agent, "ChooseReward");
				this.canPressButtons = false;
				this.gc.twitchFunctions.twitchVoteText.text = this.gc.nameDB.GetName("Winner", "Interface") + "\n<color=yellow>" + this.gc.nameDB.GetName(myButton.scrollingButtonItem.invItemName, "Item") + "</color> ";
				this.gc.twitchFunctions.PostMessage(string.Concat(new string[]
				{
					"/me *** ",
					this.gc.nameDB.GetName("TwitchWinnerChat", "Interface"),
					":  ",
					this.gc.nameDB.GetName(myButton.scrollingButtonItem.invItemName, "Item"),
					" ***"
				}));
				base.StartCoroutine(this.HideRewardsDelay(myButton));
			}
		}
		else if (this.menuType == "LevelFeelings")
		{
			if (!this.twitchCountdownOn)
			{
				myButton.scrollingHighlighted = true;
				SpriteState spriteState10 = default(SpriteState);
				spriteState10.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState10;
				this.gc.sessionData.nextLevelFeeling = myButton.scrollingButtonLevelFeeling;
				this.gc.audioHandler.Play(this.agent, "ChooseDisaster");
				this.canPressButtons = false;
				this.gc.twitchFunctions.twitchVoteText.text = this.gc.nameDB.GetName("Winner", "Interface") + "\n<color=yellow>" + this.gc.nameDB.GetName("LevelFeeling" + myButton.scrollingButtonLevelFeeling + "_Name", "Interface") + "</color> ";
				this.gc.twitchFunctions.PostMessage(string.Concat(new string[]
				{
					"/me *** ",
					this.gc.nameDB.GetName("TwitchWinnerChat", "Interface"),
					":  ",
					this.gc.nameDB.GetName("LevelFeeling" + myButton.scrollingButtonLevelFeeling + "_Name", "Interface"),
					" ***"
				}));
				this.gc.playerAgent.objectMult.SendChatAnnouncement("ChoseDisaster", myButton.scrollingButtonType, string.Empty);
				base.StartCoroutine(this.NextLevelDelay());
			}
		}
		else if (!(this.menuType == "Achievements"))
		{
			if (this.menuType == "Loadout")
			{
			}
		}
	}

	public void DoDetailsScroll(float scrollDelta)
	{
		RectTransform component = this.detailsText.GetComponent<RectTransform>();
		RectTransform component2 = this.scrollBarDetails.GetComponent<RectTransform>();
		this.MaxDetailsScroll = component.rect.height - component2.rect.height;
		if (this.scrollBarDetails.value > 0f || scrollDelta >= 0f)
		{
			component.anchoredPosition += new Vector2(0f, -scrollDelta * this.DetailsScrollSpeed);
			if (component.anchoredPosition.y < this.MinDetailsScroll)
			{
				component.anchoredPosition = new Vector2(0f, this.MinDetailsScroll);
			}
			else if (component.anchoredPosition.y > this.MaxDetailsScroll)
			{
				component.anchoredPosition = new Vector2(0f, this.MaxDetailsScroll);
			}
		}
	}

	public void ShowDetails(ButtonHelper myButton)
	{
		if (this.agent != null && myButton.scrollingButtonUnlock != null && myButton.scrollingButtonUnlock.unlockType == "Trait" && this.agent.addedEndLevelTrait)
		{
			return;
		}
		if (myButton.scrollingButtonLevelFeeling != string.Empty && myButton.scrollingButtonLevelFeeling != null)
		{
			this.detailsTitle.text = this.gc.nameDB.GetName("LevelFeeling" + myButton.scrollingButtonLevelFeeling + "_Name", "Interface");
			this.detailsText.text = this.gc.nameDB.GetName("LevelFeeling" + myButton.scrollingButtonLevelFeeling + "_Desc", "Description");
			this.detailsImage.gameObject.SetActive(false);
		}
		else if (myButton.scrollingButtonAgentName != string.Empty && myButton.scrollingButtonAgentName != null)
		{
			this.detailsTitle.text = this.gc.nameDB.GetName(myButton.scrollingButtonAgentName, "Agent");
			this.ShowAgentStats(myButton.scrollingButtonAgentName);
			if (myButton.scrollingButtonAgentName != this.previousButtonName)
			{
				this.scrollBarDetails.value = 1f;
			}
			this.previousButtonName = myButton.scrollingButtonAgentName;
		}
		else if (myButton.scrollingButtonItem != null)
		{
			this.detailsTitle.text = myButton.scrollingButtonItem.invItemRealName;
			this.detailsText.text = myButton.scrollingButtonItem.invItemDescription;
			this.detailsImage.gameObject.SetActive(true);
			this.detailsImage.sprite = this.gr.itemDic[myButton.scrollingButtonItem.invItemName];
		}
		else
		{
			if (myButton.scrollingButtonUnlock.unlockName.Contains("NoD_"))
			{
				string text = Regex.Replace(myButton.scrollingButtonUnlock.unlockName, "NoD_", string.Empty);
				this.detailsTitle.text = this.gc.nameDB.GetName("Remove", "Interface") + " - " + this.gc.nameDB.GetName("LevelFeeling" + text + "_Name", "Interface");
			}
			else
			{
				this.detailsTitle.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
			}
			if (myButton.scrollingButtonUnlock.unlockType == "Challenge")
			{
				if (myButton.scrollingButtonUnlock.unlockName.Contains("NoD_"))
				{
					string text2 = Regex.Replace(myButton.scrollingButtonUnlock.unlockName, "NoD_", string.Empty);
					this.detailsText.text = this.gc.nameDB.GetName("NoDisasterDescription", "Unlock");
				}
				else
				{
					this.detailsText.text = this.gc.nameDB.GetName("D_" + myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				}
			}
			else if (myButton.scrollingButtonUnlock.unlockType == "Floor")
			{
				this.detailsTitle.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName + "Name", myButton.scrollingButtonUnlock.unlockNameType);
			}
			else
			{
				this.detailsText.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
			}
			if (myButton.scrollingButtonUnlock.unlockType == "Item" || myButton.scrollingButtonUnlock.unlockType == "Loadout")
			{
				this.detailsImage.gameObject.SetActive(true);
				this.detailsImage.sprite = this.gr.itemDic[myButton.scrollingButtonUnlock.unlockName];
			}
			else
			{
				this.detailsImage.gameObject.SetActive(false);
			}
			if (myButton.scrollingButtonUnlock.unlockType == "Challenge")
			{
				if (!myButton.scrollingButtonUnlock.unlocked)
				{
					Text text3 = this.detailsText;
					string text4 = text3.text;
					text3.text = string.Concat(new string[]
					{
						text4,
						"\n\n<color=cyan>",
						this.gc.nameDB.GetName("Prerequisites", "Unlock"),
						"\n</color>",
						this.gc.unlocks.GetSpecialUnlockInfo(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock)
					});
				}
			}
			else if (myButton.scrollingButtonUnlock.unlockType == "Floor")
			{
				if (!myButton.scrollingButtonUnlock.unlocked)
				{
					this.detailsText.text = "<color=cyan>" + this.gc.nameDB.GetName("Prerequisites", "Unlock") + "\n</color>" + this.gc.unlocks.GetSpecialUnlockInfo(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock);
				}
				else
				{
					this.detailsText.text = string.Empty;
				}
			}
			else if ((myButton.scrollingButtonUnlock.unlockType == "Item" || myButton.scrollingButtonUnlock.unlockType == "Trait" || myButton.scrollingButtonUnlock.unlockType == "Loadout") && (!myButton.button.interactable || myButton.scrollingHighlighted3))
			{
				this.detailsTitle.text = "?????";
				this.detailsImage.gameObject.SetActive(false);
				this.detailsText.text = "<color=cyan>" + this.gc.nameDB.GetName("Prerequisites", "Unlock") + "\n</color>";
				foreach (string text5 in myButton.scrollingButtonUnlock.prerequisites)
				{
					bool flag = false;
					if (myButton.scrollingButtonUnlock.unlockType == "Item")
					{
						if (!this.gc.unlocks.IsUnlocked(text5, "Item"))
						{
							if (myButton.scrollingButtonUnlock.unlockType == "Item")
							{
								foreach (Unlock unlock in this.listUnlocks)
								{
									if (unlock.unlockName == text5 && !unlock.nowAvailable)
									{
										flag = true;
									}
								}
							}
							if (flag)
							{
								Text text6 = this.detailsText;
								text6.text += "?????\n";
							}
							else if (myButton.scrollingButtonUnlock.unlockType == "Item")
							{
								Text text7 = this.detailsText;
								text7.text = text7.text + this.gc.nameDB.GetName(text5, "Item") + "\n";
							}
						}
					}
					else if (myButton.scrollingButtonUnlock.unlockType == "Loadout")
					{
						if (!this.gc.unlocks.IsUnlocked(text5, "Loadout"))
						{
							if (myButton.scrollingButtonUnlock.unlockType == "Loadout")
							{
								foreach (Unlock unlock2 in this.listUnlocks)
								{
									if (unlock2.unlockName == text5 && !unlock2.nowAvailable)
									{
										flag = true;
									}
								}
							}
							if (flag)
							{
								Text text8 = this.detailsText;
								text8.text += "?????\n";
							}
							else if (myButton.scrollingButtonUnlock.unlockType == "Loadout")
							{
								Text text9 = this.detailsText;
								text9.text = text9.text + this.gc.nameDB.GetName(text5, "Item") + "\n";
							}
						}
					}
					else if (myButton.scrollingButtonUnlock.unlockType == "Trait" && !this.gc.unlocks.IsUnlocked(text5, "Trait"))
					{
						if (myButton.scrollingButtonUnlock.unlockType == "Trait")
						{
							foreach (Unlock unlock3 in this.gc.sessionDataBig.traitUnlocks)
							{
								if (unlock3.unlockName == text5 && !unlock3.nowAvailable)
								{
									flag = true;
								}
							}
						}
						if (flag)
						{
							Text text10 = this.detailsText;
							text10.text += "?????\n";
						}
						else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
						{
							Text text11 = this.detailsText;
							text11.text = text11.text + this.gc.nameDB.GetName(text5, "StatusEffect") + "\n";
						}
					}
				}
			}
		}
		this.curSelectedButtonNum = myButton.scrollingButtonNum;
		this.curSelectedButton = myButton;
		if (this.agent.controllerType == "Gamepad")
		{
			this.scrollBar.value = 1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
			if ((this.menuType == "TraitUnlocks" || this.menuType == "Items") && !this.isPersonal)
			{
				if (myButton.scrollingButtonUnlock.unlocked)
				{
					if (myButton.scrollingButtonUnlock.notActive)
					{
						this.instructionText2.text = this.gc.nameDB.GetName("AddToPool", "Interface");
					}
					else
					{
						this.instructionText2.text = this.gc.nameDB.GetName("RemoveFromPool", "Interface");
					}
				}
				else
				{
					this.instructionText2.text = this.gc.nameDB.GetName("ScrollingInstr4", "Interface");
				}
			}
		}
	}

	public void RefreshButtonText(int buttonNum, ButtonHelper myButtonHelper)
	{
		if (this.menuType == "Traits")
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect");
			if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && (this.gc.sessionDataBig.twitchTraits || this.gc.twitchMode))
			{
				int num = this.gc.twitchFunctions.voteCount[buttonNum];
				if (this.agent.isPlayer == 2)
				{
					num = this.gc.twitchFunctions.voteCount[buttonNum + 5];
				}
				if (this.agent.isPlayer == 3)
				{
					num = this.gc.twitchFunctions.voteCount[buttonNum + 10];
				}
				if (this.agent.isPlayer == 4)
				{
					num = this.gc.twitchFunctions.voteCount[buttonNum + 15];
				}
				Text myText = myButtonHelper.myText;
				string text = myText.text;
				myText.text = string.Concat(new object[]
				{
					text,
					" <color=yellow>#",
					buttonNum + 1 + (this.agent.isPlayer - 1) * 5,
					"</color> <color=cyan>(",
					num,
					")</color>"
				});
			}
		}
		else if (this.menuType == "Rewards")
		{
			myButtonHelper.myText.text = this.smallRewardList[buttonNum].invItemRealName;
			if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && (this.gc.sessionDataBig.twitchRewards || this.gc.twitchMode))
			{
				Text myText2 = myButtonHelper.myText;
				string text = myText2.text;
				myText2.text = string.Concat(new object[]
				{
					text,
					" <color=yellow>#",
					buttonNum + 1 + (this.agent.isPlayer - 1) * 5,
					"</color> <color=cyan>(",
					this.gc.twitchFunctions.voteCount[buttonNum],
					")</color>"
				});
			}
		}
		else if (this.menuType == "LevelFeelings")
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName("LevelFeeling" + myButtonHelper.scrollingButtonType + "_Name", "Interface");
			if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode))
			{
				Text myText3 = myButtonHelper.myText;
				string text = myText3.text;
				myText3.text = string.Concat(new object[]
				{
					text,
					" <color=yellow>#",
					buttonNum + 1 + (this.agent.isPlayer - 1) * 5,
					"</color> <color=cyan>(",
					this.gc.twitchFunctions.voteCount[buttonNum],
					")</color>"
				});
			}
		}
	}

	private IEnumerator ShowMenuDelay(string newMenuType, Agent myAgent)
	{
		if (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn)
		{
			yield return new WaitForSeconds(3f);
		}
		else
		{
			yield return new WaitForSeconds(1f);
		}
		this.gc.mainGUI.HideScrollingMenu();
		this.gc.mainGUI.ShowScrollingMenu(newMenuType, null, myAgent);
		yield break;
	}

	private IEnumerator PersonalMenuDelay()
	{
		if (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn)
		{
			yield return new WaitForSeconds(3f);
		}
		else
		{
			yield return new WaitForSeconds(1f);
		}
		this.agent.mainGUI.HideScrollingMenuPersonal();
		yield break;
	}

	public IEnumerator NextLevelDelay()
	{
		if (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn)
		{
			yield return new WaitForSeconds(3f);
		}
		else
		{
			yield return new WaitForSeconds(1f);
		}
		if (this.gc.serverPlayer)
		{
			this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.WaitForEveryoneToFinishLevel());
		}
		else if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.CallCmdFinishLevelRealMult();
		}
		yield break;
	}

	private IEnumerator HideRewardsDelay(ButtonHelper myButton)
	{
		float secondsTime = Time.unscaledTime;
		int mySeconds = 1;
		if (this.gc.twitchMode || this.gc.sessionDataBig.twitchOn)
		{
			mySeconds = 3;
		}
		while (Time.unscaledTime - secondsTime < (float)mySeconds)
		{
			yield return null;
		}
		Agent myAgent = this.agent;
		Quest myQuest = this.gc.quests.twitchQuest;
		InvItem myItem = myButton.scrollingButtonItem;
		if (!this.gc.quests.AgentHasSpaceForReward(myAgent, myQuest))
		{
			if (myButton.scrollingButtonItem != null)
			{
				myAgent.inventory.DropNewItem(myItem);
			}
		}
		else if (myButton.scrollingButtonItem != null)
		{
			myAgent.inventory.AddItem(myItem.invItemName, myItem.invItemCount);
			myItem.ShowPickingUpText(myAgent);
		}
		this.gc.mainGUI.HideScrollingMenu();
		if (this.gc.mainGUI.CanSpeedUpAfterScrollingMenu())
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
		else if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus)
		{
			this.gc.mainTimeScale = 0.2f;
		}
		else
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
		this.gc.twitchFunctions.twitchVote.SetActive(false);
		yield break;
	}

	public IEnumerator ScrollingMenuCoroutine()
	{
		bool openedScrollingMenuPersonal = false;
		if (this.agent != null && this.agent.mainGUI.openedScrollingMenuPersonal)
		{
			openedScrollingMenuPersonal = true;
		}
		while ((this.gc.mainGUI.openedScrollingMenu && !this.isPersonal) || (openedScrollingMenuPersonal && this.isPersonal))
		{
			if (this.agent != null && this.canPressButtons)
			{
				if (this.agent == this.gc.playerAgent)
				{
					if (this.agent.controllerType == "Keyboard")
					{
						if (Input.GetAxis("Mouse ScrollWheel") < 0f)
						{
							this.scrollBar.value -= this.yOffset / ((this.numButtons - this.numButtonsOnScreen) * this.yOffset) * 2f;
						}
						else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
						{
							this.scrollBar.value += this.yOffset / ((this.numButtons - this.numButtonsOnScreen) * this.yOffset) * 2f;
						}
						if (this.gc.playerControl.pressButtonDown("SpecialAbilityK", this.agent) && !this.gc.finishedLevel && this.menuType != "Rewards" && this.menuType != "CharacterSelect" && !this.justOpened)
						{
							if (this.isPersonal)
							{
								this.gc.playerAgent.mainGUI.HideScrollingMenuPersonal();
							}
							else
							{
								this.gc.playerAgent.mainGUI.HideScrollingMenu();
							}
						}
					}
					if (this.gc.playerControl.pressButtonDown("UICancel", this.agent) && !this.gc.finishedLevel && this.menuType != "Rewards" && this.menuType != "CharacterSelect")
					{
						if (this.isPersonal)
						{
							this.gc.playerAgent.mainGUI.HideScrollingMenuPersonal();
						}
						else
						{
							this.gc.playerAgent.mainGUI.HideScrollingMenu();
						}
					}
					if (this.agent.controllerType == "Gamepad")
					{
						if (this.gc.playerControl.pressButtonDown("UIPageDown", this.agent))
						{
							int num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtons - 1);
							this.agent.mainGUI.curSelected = this.buttons[num].GetComponent<Selectable>();
							this.agent.mainGUI.curSelectedChild = num;
						}
						else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
						{
							int num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtons - 1);
							this.agent.mainGUI.curSelected = this.buttons[num2].GetComponent<Selectable>();
							this.agent.mainGUI.curSelectedChild = num2;
						}
					}
				}
				else if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						Agent agent = this.gc.playerAgentList[i];
						if (this.agent == agent)
						{
							if (this.gc.playerControl.pressButtonDown("UICancel", this.agent) && !this.gc.finishedLevel && this.menuType != "Rewards" && this.menuType != "CharacterSelect")
							{
								if (this.isPersonal)
								{
									agent.mainGUI.HideScrollingMenuPersonal();
								}
								else
								{
									agent.mainGUI.HideScrollingMenu();
								}
							}
							if (this.agent.controllerType == "Gamepad")
							{
								if (this.gc.playerControl.pressButtonDown("UIPageDown", this.agent))
								{
									int num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtons - 1);
									this.agent.mainGUI.curSelected = this.buttons[num3].GetComponent<Selectable>();
									this.agent.mainGUI.curSelectedChild = num3;
								}
								else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
								{
									int num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtons - 1);
									this.agent.mainGUI.curSelected = this.buttons[num4].GetComponent<Selectable>();
									this.agent.mainGUI.curSelectedChild = num4;
								}
							}
						}
					}
				}
			}
			if (Time.timeScale > 0f)
			{
				this.timeOnMenu += Time.deltaTime * (1f / Time.timeScale);
			}
			if (this.twitchCountdownOn && this.agent == this.gc.playerAgent)
			{
				this.twitchCountdown += Time.deltaTime;
				if (this.twitchCountdown >= (float)this.twitchCountdownLimit)
				{
				}
			}
			yield return null;
			if (this.agent != null)
			{
				openedScrollingMenuPersonal = this.agent.mainGUI.openedScrollingMenuPersonal;
			}
		}
		yield break;
	}

	public void CountdownFinished()
	{
		this.twitchCountdownOn = false;
		int num = this.gc.twitchFunctions.TallyVote(this.agent.isPlayer);
		int num2;
		if (num == -1)
		{
			num2 = global::UnityEngine.Random.Range(0, this.buttons.Count);
		}
		else
		{
			num2 = num;
		}
		this.PushedButton(this.buttons[num2]);
	}

	public void ShowAgentStats(string mySlotAgentType)
	{
		Agent component = GameObject.Find("DummyAgent").GetComponent<Agent>();
		component.agentHitboxScript.canHaveFacialHair = false;
		component.inventory.DestroyAllItems();
		component.inventory.startingHeadPiece = string.Empty;
		component.inventory.equippedSpecialAbility = null;
		component.inventory.defaultArmorHead = null;
		component.inventory.equippedArmor = null;
		component.inventory.equippedArmorHead = null;
		component.NetworkagentName = mySlotAgentType;
		component.statusEffects.TraitList.Clear();
		component.SetupAgentStats(string.Empty);
		this.detailsText.text = string.Concat(new object[]
		{
			"<color=yellow>- ",
			this.gc.nameDB.GetName("Stats", "Interface"),
			" - </color>\n",
			this.gc.nameDB.GetName("Endurance", "Interface"),
			": ",
			component.enduranceStatMod + 1,
			"/4\n",
			this.gc.nameDB.GetName("Strength", "Interface"),
			": ",
			component.strengthStatMod + 1,
			"/4\n",
			this.gc.nameDB.GetName("Accuracy", "Interface"),
			": ",
			component.accuracyStatMod + 1,
			"/4\n",
			this.gc.nameDB.GetName("Speed", "Interface"),
			": ",
			component.speedStatMod + 1,
			"/4\n"
		});
		if (component.inventory.equippedSpecialAbility != null)
		{
			Text text = this.detailsText;
			text.text = text.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " - </color>\n";
			Text text2 = this.detailsText;
			string text3 = text2.text;
			text2.text = string.Concat(new string[]
			{
				text3,
				"<color=cyan>",
				this.gc.nameDB.GetName(component.inventory.equippedSpecialAbility.invItemName, "Item"),
				"</color>\n<color=white>",
				this.gc.nameDB.GetName(component.inventory.equippedSpecialAbility.invItemName, "Description"),
				"</color>\n"
			});
		}
		Text text4 = this.detailsText;
		text4.text = text4.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " - </color>\n";
		foreach (Trait trait in component.statusEffects.TraitList)
		{
			Text text5 = this.detailsText;
			string text3 = text5.text;
			text5.text = string.Concat(new string[]
			{
				text3,
				"<color=cyan>",
				this.gc.nameDB.GetName(trait.traitName, "StatusEffect"),
				"</color>\n<color=white>",
				this.gc.nameDB.GetName(trait.traitName, "Description"),
				"</color>\n"
			});
		}
		Text text6 = this.detailsText;
		text6.text = text6.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " - </color>\n";
		foreach (InvItem invItem in component.inventory.InvItemList)
		{
			if (invItem.invItemName != null)
			{
				Text text7 = this.detailsText;
				text7.text += invItem.invItemRealName;
				if (invItem.invItemCount > 1 && invItem.itemType != "WeaponProjectile" && invItem.itemType != "WeaponMelee" && !invItem.isArmor && !invItem.isArmorHead)
				{
					Text text8 = this.detailsText;
					string text3 = text8.text;
					text8.text = string.Concat(new object[] { text3, " (", invItem.invItemCount, ")\n" });
				}
				else
				{
					Text text9 = this.detailsText;
					text9.text += "\n";
				}
			}
		}
	}
}
