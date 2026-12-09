using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Steamworks;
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

	public bool usingEfficientScroller;

	public Text titleText;

	public ScrollRect scrollView;

	public ScrollRect scrollViewNew;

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

	public InputField configInputField;

	public Sprite solidObjectButton;

	public Sprite solidObjectButton2;

	public Sprite solidObjectButton3;

	public Sprite solidObjectButton4;

	public Sprite solidObjectButtonSelected;

	public Sprite solidObjectButtonSelected2;

	public Sprite solidObjectButtonLocked;

	public Sprite solidObjectButtonLocked2;

	public Sprite solidObjectButtonRed;

	public Sprite solidObjectButtonRed2;

	public Sprite solidObjectButtonGrey;

	public Sprite solidObjectButtonGrey2;

	public GameObject scrollingMenuButtonGo;

	public ButtonHelper scrollingMenuButton;

	public List<ButtonData> buttonsData = new List<ButtonData>();

	public ScrollerController scrollerController;

	public float yOffset;

	public float numButtons;

	public float numButtonsOnScreen;

	public float totalSize;

	public ButtonHelper curSelectedButton;

	public int curSelectedButtonNum;

	public int curSelectedChildFreeItems;

	public bool setInitialSelectedChildFreeItems;

	public float scrollBarFreeItems;

	public int twitchButtonNum;

	public bool twitchCountdownOn;

	public bool twitchCountdownWasOn;

	public float twitchCountdown;

	public int twitchCountdownLimit;

	public List<GameObject> buttonCache = new List<GameObject>();

	public bool isPersonal;

	public bool justOpened;

	public bool hasSetupLoadouts;

	public bool loadingLoadouts;

	public NuggetSlot nuggetSlot;

	public MoneySlot moneySlot;

	public GameObject configButtons;

	public int minTraits;

	public int minRewards;

	public int activeTraitCount;

	public int activeRewardCount;

	public int upgradeTraitAdjust;

	public int removeTraitAdjust;

	public int changeTraitRandomAdjustPositiveTrait;

	public int changeTraitRandomAdjustNegativeTrait;

	public int reRollCost;

	private List<Unlock> listUnlocks = new List<Unlock>();

	private List<Unlock> loadoutList = new List<Unlock>();

	public List<Unlock> customTraitList = new List<Unlock>();

	public bool refreshing;

	private bool needSave;

	public List<Unlock> smallTraitList = new List<Unlock>();

	public List<InvItem> smallRewardList = new List<InvItem>();

	public List<string> smallLevelFeelingList = new List<string>();

	public string usedCategory2;

	public string usedCategory3;

	public bool usedAttribute;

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
		this.scrollViewNew = this.tr.Find("ScrollViewNew").GetComponent<ScrollRect>();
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
		this.scrollBarFreeItems = 1f;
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
		this.moneySlot = this.tr.Find("MoneySlot").GetComponent<MoneySlot>();
		if (!this.isPersonal)
		{
			this.configButtons = this.tr.Find("ConfigButtons").gameObject;
			this.configInputField = this.configButtons.transform.Find("ConfigEntryField").GetComponent<InputField>();
		}
		this.yOffset = 46f;
		this.numButtonsOnScreen = 12f;
		this.canPressButtons = true;
		this.minTraits = 12;
		this.minRewards = 19;
		this.upgradeTraitAdjust = 75;
		this.removeTraitAdjust = 150;
		this.changeTraitRandomAdjustPositiveTrait = 35;
		this.changeTraitRandomAdjustNegativeTrait = 75;
		this.reRollCost = 5;
		try
		{
			this.scrollerController = this.tr.Find("ScrollerController").GetComponent<ScrollerController>();
			this.scrollerController.menuType = "ScrollingMenu";
		}
		catch
		{
		}
		this.solidObjectButton = this.gr.gui[17];
		this.solidObjectButton2 = this.gr.gui[18];
		this.solidObjectButtonSelected = this.gr.gui[29];
		this.solidObjectButtonSelected2 = this.gr.gui[30];
		this.solidObjectButtonLocked = this.gr.gui[22];
		this.solidObjectButtonLocked2 = this.gr.gui[23];
		this.solidObjectButtonRed = this.gr.gui[27];
		this.solidObjectButtonRed2 = this.gr.gui[28];
		this.solidObjectButtonGrey = this.gr.gui[51];
		this.solidObjectButtonGrey2 = this.gr.gui[52];
		this.scrollViewNew.gameObject.SetActive(false);
		this.usingEfficientScroller = true;
	}

	private IEnumerator JustOpenedYield()
	{
		yield return null;
		this.justOpened = false;
		yield break;
	}

	public bool CanHaveTrait(Unlock myUnlock)
	{
		if (myUnlock.unavailable)
		{
			return false;
		}
		if (myUnlock.notOnClient && !this.gc.serverPlayer)
		{
			return false;
		}
		if (myUnlock.unlockName == "ChanceToKnockWeapons" && this.agent.statusEffects.hasTrait("KnockWeapons"))
		{
			return false;
		}
		if (myUnlock.unlockName == "KnockbackLess" && this.agent.statusEffects.hasTrait("KnockbackLess2"))
		{
			return false;
		}
		if (myUnlock.unlockName == "MoreFollowers" && this.agent.statusEffects.hasTrait("ZombieArmy"))
		{
			return false;
		}
		if (myUnlock.unlockName == "BloodyMess" && this.agent.statusEffects.hasTrait("CannibalizeRestoresHealth"))
		{
			return false;
		}
		if (myUnlock.unlockName == "BloodyMess" && this.agent.zombified)
		{
			return false;
		}
		if (myUnlock.unlockName == "BloodyMess" && !this.gc.bloodEnabled)
		{
			return false;
		}
		if (myUnlock.unlockName == "GenericAgentsAligned" && this.agent.statusEffects.hasTrait("EveryoneHatesZombie"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "RandomPeopleAligned" || myUnlock.unlockName == "RandomPeopleAligned2") && this.agent.statusEffects.hasTrait("EveryoneHatesZombie"))
		{
			return false;
		}
		if (myUnlock.unlockName == "MafiaAligned" && this.agent.statusEffects.hasTrait("EveryoneHatesZombie"))
		{
			return false;
		}
		if (myUnlock.unlockName == "CannibalsNeutral" && this.agent.statusEffects.hasTrait("EveryoneHatesZombie"))
		{
			return false;
		}
		if (myUnlock.unlockName == "CannibalsNeutral" && this.agent.statusEffects.hasTrait("EveryoneHatesZombie"))
		{
			return false;
		}
		if (myUnlock.unlockName == "CannibalsNeutral" && this.agent.agentName == "Cannibal")
		{
			return false;
		}
		if (myUnlock.unlockName == "MoreSkillPoints" && this.agent.statusEffects.hasTrait("MoreSkillPoints2"))
		{
			return false;
		}
		if (myUnlock.unlockName == "TeleportAnytime" && this.agent.statusEffects.hasTrait("CantTeleport"))
		{
			return false;
		}
		if (myUnlock.unlockName == "FastWhenHealthLow" && (this.agent.statusEffects.hasTrait("RollerSkates") || this.agent.statusEffects.hasTrait("RollerSkates2") || this.agent.statusEffects.hasTrait("BigCollider")))
		{
			return false;
		}
		if ((myUnlock.unlockName == "BigBullets" || myUnlock.unlockName == "MoreAmmoInDroppedWeapons" || myUnlock.unlockName == "MoreAmmoInDroppedWeapons2" || myUnlock.unlockName == "ReloadWeaponsNewLevel" || myUnlock.unlockName == "BulletsCauseFire" || myUnlock.unlockName == "BulletsPassThroughObjects" || myUnlock.unlockName == "BulletsDestroyOtherBullets") && (this.agent.statusEffects.hasTrait("CantUseWeapons") || this.agent.statusEffects.hasTrait("CantUseWeapons2") || this.agent.statusEffects.hasTrait("CantAttack") || this.agent.statusEffects.hasTrait("CantUseGuns") || this.agent.statusEffects.hasTrait("AttacksOneDamage")))
		{
			return false;
		}
		if ((myUnlock.unlockName == "MeleeLastLonger" || myUnlock.unlockName == "MeleeHoldDeflectsBullets" || myUnlock.unlockName == "MeleeHoldDeflectsBullets2") && (this.agent.statusEffects.hasTrait("CantUseWeapons") || this.agent.statusEffects.hasTrait("CantUseWeapons2") || this.agent.statusEffects.hasTrait("CantAttack") || this.agent.statusEffects.hasTrait("AttacksOneDamage")))
		{
			return false;
		}
		if ((myUnlock.unlockName == "StrongFists" || myUnlock.unlockName == "StrongFists2") && this.agent.statusEffects.hasTrait("AttacksOneDamage"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "MoreFollowers" || myUnlock.unlockName == "FollowersExtraHealth" || myUnlock.unlockName == "MoreFollowersLessDamageToPlayer" || myUnlock.unlockName == "MoreFollowersCauseMoreDamage" || myUnlock.unlockName == "HealthItemsGiveFollowersExtraHealth" || myUnlock.unlockName == "MedicalProfessional" || myUnlock.unlockName == "MoreFollowers" || myUnlock.unlockName == "ZombieArmy") && this.agent.statusEffects.hasTrait("NoFollowers") && !this.agent.statusEffects.hasTrait("StartWithFollowers") && !this.agent.statusEffects.hasTrait("StartWithFollowers2"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "LessArrestXPLoss" || myUnlock.unlockName == "NoArrestXPLoss") && !this.agent.statusEffects.hasTrait("TheLaw"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "GenericAgentsAligned" || myUnlock.unlockName == "RandomPeopleAligned") && this.agent.statusEffects.hasTrait("TheLaw"))
		{
			return false;
		}
		if (myUnlock.unlockName == "HardToShoot" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "AgentsFollowToNextLevel" && this.agent.statusEffects.hasSpecialAbility("Enslave"))
		{
			return false;
		}
		if (myUnlock.unlockName == "HardToShoot2" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "MeleeDestroysBullets" || myUnlock.unlockName == "MeleeDestroysBullets2") && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "MeleeHoldDeflectsBullets" || myUnlock.unlockName == "MeleeHoldDeflectsBullets2") && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "ReloadWeaponsNewLevel" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "BigBullets" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "BulletsCauseFire" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "BulletsPassThroughObjects" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "BulletsDestroyOtherBullets" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "MoreAmmoInDroppedWeapons" && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "MeleeLastLonger" || myUnlock.unlockName == "MeleeLastLonger2") && this.gc.challenges.Contains("NoMelee"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "MeleeLastLonger" || myUnlock.unlockName == "MeleeLastLonger2") && this.gc.challenges.Contains("InfiniteMeleeDurability"))
		{
			return false;
		}
		if ((myUnlock.unlockName == "MoreAmmoInDroppedWeapons" || myUnlock.unlockName == "MoreAmmoInDroppedWeapons2") && (this.gc.challenges.Contains("InfiniteAmmo") || this.gc.challenges.Contains("InfiniteAmmoNormalWeapons")))
		{
			return false;
		}
		if ((myUnlock.unlockName == "ChanceToKnockWeapons" || myUnlock.unlockName == "ChanceToKnockWeapons2") && this.gc.challenges.Contains("NoMelee") && this.gc.challenges.Contains("NoGuns"))
		{
			return false;
		}
		if (myUnlock.unlockName == "GenericAgentsAligned" && this.gc.challenges.Contains("EveryoneHatesYou"))
		{
			return false;
		}
		if (myUnlock.unlockName == "MafiaAligned" && this.gc.challenges.Contains("EveryoneHatesYou"))
		{
			return false;
		}
		if (myUnlock.unlockName == "CannibalsNeutral" && this.gc.challenges.Contains("EveryoneHatesYou"))
		{
			return false;
		}
		if (myUnlock.unlockName == "MapFilled" && !this.gc.multiplayerMode)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].statusEffects.hasTrait("MapFilled"))
				{
					return false;
				}
			}
		}
		if (myUnlock.upgrade != "" && myUnlock.upgrade != null)
		{
			for (int j = 0; j < this.agent.statusEffects.TraitList.Count; j++)
			{
				if (this.agent.statusEffects.TraitList[j].traitName == myUnlock.upgrade)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool CanHaveSpecialAbility(Unlock myUnlock)
	{
		return (!(myUnlock.unlockName == "LessArrestXPLoss") && !(myUnlock.unlockName == "NoArrestXPLoss")) || this.agent.statusEffects.hasTrait("TheLaw");
	}

	public bool HasNoCancellations(Unlock myUnlock)
	{
		for (int i = 0; i < this.agent.statusEffects.TraitList.Count; i++)
		{
			if (myUnlock.cancellations.Contains(this.agent.statusEffects.TraitList[i].traitName))
			{
				return false;
			}
		}
		return true;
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
			using (List<Unlock>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Unlock unlock4 = enumerator.Current;
					this.listUnlocks.Add(unlock4);
				}
				goto IL_0324;
			}
		}
		if (this.menuType == "Items" || this.menuType == "TraitUnlocks")
		{
			foreach (Unlock unlock5 in list2)
			{
				this.listUnlocks.Add(unlock5);
			}
			foreach (Unlock unlock6 in list3)
			{
				this.listUnlocks.Add(unlock6);
			}
			using (List<Unlock>.Enumerator enumerator = list.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Unlock unlock7 = enumerator.Current;
					this.listUnlocks.Add(unlock7);
				}
				goto IL_0324;
			}
		}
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
		IL_0324:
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
					return;
				}
			}
		}
	}

	public void OpenScrollingMenu()
	{
		this.justOpened = true;
		this.scrollViewNew.gameObject.SetActive(true);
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
			this.detailsText.text = "";
			this.detailsText = this.tr.Find("ScrollViewDetails").transform.Find("DetailsText").GetComponent<Text>();
		}
		else
		{
			this.detailsText.text = "";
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
			this.instructionTextB1.text = "";
			this.instructionTextB2.text = "";
			this.instructionTextB3.text = "";
		}
		bool flag = false;
		if (this.gc.sessionDataBig.usingSteam && !this.gc.usingGog && !this.gc.usingUWP && !this.gc.usingGDK && SteamManager.Initialized && SteamUtils.IsSteamInBigPictureMode())
		{
			flag = true;
		}
		this.titleText.color = Color.white;
		string text = this.menuType;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2142987424U)
			{
				if (num <= 1369674193U)
				{
					if (num <= 249237021U)
					{
						if (num != 195407197U)
						{
							if (num == 249237021U)
							{
								if (text == "UpgradeTrait")
								{
									this.titleText.text = this.gc.nameDB.GetName("UpgradeTrait", "Interface");
									this.nuggetSlot.gameObject.SetActive(false);
									this.moneySlot.gameObject.SetActive(true);
									if (!this.isPersonal)
									{
										this.configButtons.SetActive(false);
									}
									this.moneySlot.RealStart();
									this.GetTraitsUpgradeTrait();
									this.numButtons = (float)this.customTraitList.Count;
									goto IL_19D2;
								}
							}
						}
						else if (text == "FreeItems")
						{
							this.titleText.text = this.gc.nameDB.GetName("ItemTeleporter", "Item");
							this.nuggetSlot.gameObject.SetActive(false);
							this.moneySlot.gameObject.SetActive(false);
							if (!this.isPersonal)
							{
								this.configButtons.SetActive(false);
							}
							this.numButtons = (float)this.gc.sessionDataBig.freeItemUnlocks.Count;
							this.SortUnlocks(this.gc.sessionDataBig.freeItemUnlocks, "Item");
							goto IL_19D2;
						}
					}
					else if (num != 750550885U)
					{
						if (num == 1369674193U)
						{
							if (text == "Achievements")
							{
								this.titleText.text = this.gc.nameDB.GetName("Achievements", "Interface");
								this.nuggetSlot.gameObject.SetActive(false);
								this.moneySlot.gameObject.SetActive(false);
								if (!this.isPersonal)
								{
									this.configButtons.SetActive(false);
								}
								this.numButtons = (float)Unlock.achievementCount;
								goto IL_19D2;
							}
						}
					}
					else if (text == "RewardConfigs")
					{
						this.gc.saveConfigs.OpenLoadConfig("RewardConfigs");
						this.titleText.text = this.gc.nameDB.GetName("RewardConfigs", "Interface");
						this.configInputField.text = "";
						this.configInputField.placeholder.GetComponent<Text>().text = this.gc.nameDB.GetName("EnterFileName", "Interface");
						this.configInputField.Select();
						this.nuggetSlot.gameObject.SetActive(false);
						this.moneySlot.gameObject.SetActive(false);
						this.configButtons.SetActive(true);
						if (this.gc.consoleVersion)
						{
							this.configButtons.transform.Find("ConfigEntryField").gameObject.SetActive(false);
							this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(false);
							this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
							this.configButtons.transform.Find("InstructionTextVirtualKeyboard").gameObject.SetActive(false);
							this.numButtons = (float)this.gc.saveConfigs.dataList.Count;
							goto IL_19D2;
						}
						this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(true);
						this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
						if (this.gc.playerAgent.controllerType == "Keyboard" || !flag)
						{
							this.configButtons.transform.Find("InstructionTextVirtualKeyboard").gameObject.SetActive(false);
						}
						else
						{
							this.configButtons.transform.Find("InstructionTextVirtualKeyboard").Find("InstructionText").GetComponent<Text>()
								.text = this.gc.nameDB.GetName("Keyboard", "Interface");
						}
						this.numButtons = (float)(this.gc.saveConfigs.dataList.Count + 1);
						goto IL_19D2;
					}
				}
				else if (num <= 1450212900U)
				{
					if (num != 1435393912U)
					{
						if (num == 1450212900U)
						{
							if (text == "ChangeTraitRandom")
							{
								this.titleText.text = this.gc.nameDB.GetName("ChangeTraitRandom", "Interface");
								this.nuggetSlot.gameObject.SetActive(false);
								this.moneySlot.gameObject.SetActive(true);
								if (!this.isPersonal)
								{
									this.configButtons.SetActive(false);
								}
								this.moneySlot.RealStart();
								this.GetTraitsChangeTraitRandom();
								this.numButtons = (float)this.customTraitList.Count;
								goto IL_19D2;
							}
						}
					}
					else if (text == "CharacterSelect")
					{
						this.titleText.text = this.gc.nameDB.GetName("CharacterSelectScrolling", "Interface");
						this.nuggetSlot.gameObject.SetActive(false);
						this.moneySlot.gameObject.SetActive(false);
						if (!this.isPersonal)
						{
							this.configButtons.SetActive(false);
						}
						this.numButtons = (float)this.gc.mainGUI.characterSelectScript.slotAgentTypes.Count;
						this.scrollBarDetails.gameObject.SetActive(true);
						this.scrollBarDetails.value = 1f;
						this.detailsText.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, this.MinDetailsScroll);
						this.controlInstructions.SetActive(true);
						goto IL_19D2;
					}
				}
				else if (num != 1889933848U)
				{
					if (num == 2142987424U)
					{
						if (text == "TraitUnlocks")
						{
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
							this.moneySlot.gameObject.SetActive(false);
							if (!this.isPersonal)
							{
								this.configButtons.SetActive(false);
							}
							this.numButtons = (float)this.gc.sessionDataBig.traitUnlocks.Count;
							this.SortUnlocks(this.gc.sessionDataBig.traitUnlocks, "Trait");
							goto IL_19D2;
						}
					}
				}
				else if (text == "MutatorConfigs")
				{
					this.gc.saveConfigs.OpenLoadConfig("MutatorConfigs");
					this.titleText.text = this.gc.nameDB.GetName("MutatorConfigs", "Interface");
					this.configInputField.text = "";
					this.configInputField.placeholder.GetComponent<Text>().text = this.gc.nameDB.GetName("EnterFileName", "Interface");
					this.configInputField.Select();
					this.nuggetSlot.gameObject.SetActive(false);
					this.moneySlot.gameObject.SetActive(false);
					this.configButtons.SetActive(true);
					if (this.gc.consoleVersion)
					{
						this.configButtons.transform.Find("ConfigEntryField").gameObject.SetActive(false);
						this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(false);
						this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
						this.configButtons.transform.Find("InstructionTextVirtualKeyboard").gameObject.SetActive(false);
						this.numButtons = (float)this.gc.saveConfigs.dataList.Count;
						goto IL_19D2;
					}
					this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(true);
					this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
					if (this.gc.playerAgent.controllerType == "Keyboard" || !flag)
					{
						this.configButtons.transform.Find("InstructionTextVirtualKeyboard").gameObject.SetActive(false);
					}
					else
					{
						this.configButtons.transform.Find("InstructionTextVirtualKeyboard").Find("InstructionText").GetComponent<Text>()
							.text = this.gc.nameDB.GetName("Keyboard", "Interface");
					}
					this.numButtons = (float)(this.gc.saveConfigs.dataList.Count + 1);
					goto IL_19D2;
				}
			}
			else if (num <= 3111496771U)
			{
				if (num <= 2728712350U)
				{
					if (num != 2463374968U)
					{
						if (num == 2728712350U)
						{
							if (text == "TraitConfigs")
							{
								this.gc.saveConfigs.OpenLoadConfig("TraitConfigs");
								this.titleText.text = this.gc.nameDB.GetName("TraitConfigs", "Interface");
								this.configInputField.text = "";
								this.configInputField.placeholder.GetComponent<Text>().text = this.gc.nameDB.GetName("EnterFileName", "Interface");
								this.configInputField.Select();
								this.nuggetSlot.gameObject.SetActive(false);
								this.moneySlot.gameObject.SetActive(false);
								this.configButtons.SetActive(true);
								if (this.gc.consoleVersion)
								{
									this.configButtons.transform.Find("ConfigEntryField").gameObject.SetActive(false);
									this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(false);
									this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
									this.configButtons.transform.Find("InstructionTextVirtualKeyboard").gameObject.SetActive(false);
									this.numButtons = (float)this.gc.saveConfigs.dataList.Count;
									goto IL_19D2;
								}
								this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(true);
								this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
								if (this.gc.playerAgent.controllerType == "Keyboard" || !flag)
								{
									this.configButtons.transform.Find("InstructionTextVirtualKeyboard").gameObject.SetActive(false);
								}
								else
								{
									this.configButtons.transform.Find("InstructionTextVirtualKeyboard").Find("InstructionText").GetComponent<Text>()
										.text = this.gc.nameDB.GetName("Keyboard", "Interface");
								}
								this.numButtons = (float)(this.gc.saveConfigs.dataList.Count + 1);
								goto IL_19D2;
							}
						}
					}
					else if (text == "LevelFeelings")
					{
						this.titleText.text = this.gc.nameDB.GetName("LevelFeelings", "Interface");
						this.nuggetSlot.gameObject.SetActive(false);
						this.moneySlot.gameObject.SetActive(false);
						if (!this.isPersonal)
						{
							this.configButtons.SetActive(false);
						}
						this.numButtons = 3f;
						goto IL_19D2;
					}
				}
				else if (num != 2737092183U)
				{
					if (num == 3111496771U)
					{
						if (text == "RemoveTrait")
						{
							this.titleText.text = this.gc.nameDB.GetName("RemoveTrait", "Interface");
							this.nuggetSlot.gameObject.SetActive(false);
							this.moneySlot.gameObject.SetActive(true);
							if (!this.isPersonal)
							{
								this.configButtons.SetActive(false);
							}
							this.moneySlot.RealStart();
							this.GetTraitsRemoveTrait();
							this.numButtons = (float)this.customTraitList.Count;
							goto IL_19D2;
						}
					}
				}
				else if (text == "Challenges")
				{
					this.titleText.text = this.gc.nameDB.GetName("Challenges", "Interface");
					this.nuggetSlot.gameObject.SetActive(false);
					this.moneySlot.gameObject.SetActive(false);
					if (!this.isPersonal)
					{
						this.configButtons.SetActive(false);
					}
					this.numButtons = (float)(this.gc.sessionDataBig.challengeUnlocks.Count + 1);
					this.SortUnlocks(this.gc.sessionDataBig.challengeUnlocks, "Challenge");
					goto IL_19D2;
				}
			}
			else if (num <= 3459260496U)
			{
				if (num != 3393614922U)
				{
					if (num == 3459260496U)
					{
						if (text == "Loadouts")
						{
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
								text2.text = string.Concat(new string[]
								{
									text2.text,
									this.gc.nameDB.GetName("Loadouts", "Interface"),
									" (",
									this.gc.nameDB.GetName("Player" + this.agent.isPlayer.ToString(), "Interface"),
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
							this.moneySlot.gameObject.SetActive(false);
							if (!this.isPersonal)
							{
								this.configButtons.SetActive(false);
							}
							if (!this.hasSetupLoadouts)
							{
								this.hasSetupLoadouts = true;
								this.RefreshLoadouts(false);
							}
							this.gc.mainGUI.scrollingMenuScript.loadingLoadouts = true;
							this.SortUnlocks(this.loadoutList, "Loadout");
							this.gc.mainGUI.scrollingMenuScript.loadingLoadouts = false;
							this.numButtons = 6f;
							goto IL_19D2;
						}
					}
				}
				else if (text == "Floors")
				{
					this.titleText.text = this.gc.nameDB.GetName("Floors", "Interface");
					this.nuggetSlot.gameObject.SetActive(false);
					this.moneySlot.gameObject.SetActive(false);
					if (!this.isPersonal)
					{
						this.configButtons.SetActive(false);
					}
					this.numButtons = (float)Unlock.floorCount;
					goto IL_19D2;
				}
			}
			else if (num != 3505326888U)
			{
				if (num != 3761649711U)
				{
					if (num == 4274113195U)
					{
						if (text == "Rewards")
						{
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
								Text text2 = this.titleText;
								text2.text = string.Concat(new string[]
								{
									text2.text,
									this.gc.nameDB.GetName("RewardSelection", "Interface"),
									" (",
									this.gc.nameDB.GetName("Player" + this.agent.isPlayer.ToString(), "Interface"),
									")</color>"
								});
							}
							else
							{
								this.titleText.text = this.gc.nameDB.GetName("RewardSelection", "Interface");
							}
							this.nuggetSlot.gameObject.SetActive(false);
							this.moneySlot.gameObject.SetActive(false);
							if (!this.isPersonal)
							{
								this.configButtons.SetActive(false);
							}
							this.numButtons = 4f;
							goto IL_19D2;
						}
					}
				}
				else if (text == "Items")
				{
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
					this.moneySlot.gameObject.SetActive(false);
					if (!this.isPersonal)
					{
						this.configButtons.SetActive(false);
					}
					this.numButtons = (float)this.gc.sessionDataBig.itemUnlocks.Count;
					this.SortUnlocks(this.gc.sessionDataBig.itemUnlocks, "Item");
					goto IL_19D2;
				}
			}
			else if (text == "Traits")
			{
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
					Text text2 = this.titleText;
					text2.text = string.Concat(new string[]
					{
						text2.text,
						this.gc.nameDB.GetName("TraitSelection", "Interface"),
						" (",
						this.gc.nameDB.GetName("Player" + this.agent.isPlayer.ToString(), "Interface"),
						")</color>"
					});
				}
				else
				{
					this.titleText.text = this.gc.nameDB.GetName("TraitSelection", "Interface");
				}
				this.nuggetSlot.gameObject.SetActive(false);
				this.moneySlot.gameObject.SetActive(false);
				if (!this.isPersonal)
				{
					this.configButtons.SetActive(false);
				}
				if (this.agent.statusEffects.hasTrait("MoreTraitChoices2"))
				{
					this.numButtons = 7f;
					goto IL_19D2;
				}
				if (this.agent.statusEffects.hasTrait("MoreTraitChoices"))
				{
					this.numButtons = 5f;
					goto IL_19D2;
				}
				this.numButtons = 3f;
				goto IL_19D2;
			}
		}
		this.numButtons = 24f;
		IL_19D2:
		if (this.menuType == "RewardConfigs" || this.menuType == "TraitConfigs" || this.menuType == "MutatorConfigs")
		{
			Image component = this.configButtons.transform.Find("LoadConfigButton").transform.Find("ButtonImage").GetComponent<Image>();
			Image component2 = this.configButtons.transform.Find("SaveConfigButton").transform.Find("ButtonImage").GetComponent<Image>();
			Image component3 = this.configButtons.transform.Find("DeleteConfigButton").transform.Find("ButtonImage").GetComponent<Image>();
			Image component4 = this.configButtons.transform.Find("ReallyDeleteConfigButton").transform.Find("ButtonImage").GetComponent<Image>();
			Image component5 = this.configButtons.transform.Find("InstructionTextVirtualKeyboard").transform.Find("InstructionTextImage").GetComponent<Image>();
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				component.gameObject.SetActive(false);
				component2.gameObject.SetActive(false);
				component3.gameObject.SetActive(false);
				component4.gameObject.SetActive(false);
				component5.gameObject.SetActive(false);
			}
			else if (this.gc.switchVersion)
			{
				component.sprite = this.gc.playerControl.buttonA;
				component2.sprite = this.gc.playerControl.buttonX;
				component3.sprite = this.gc.playerControl.buttonY;
				component4.sprite = this.gc.playerControl.buttonY;
				component5.gameObject.SetActive(false);
			}
			else
			{
				component.sprite = this.gc.playerControl.buttonA;
				component2.sprite = this.gc.playerControl.buttonY;
				component3.sprite = this.gc.playerControl.buttonX;
				component4.sprite = this.gc.playerControl.buttonX;
				if (this.gc.consoleVersion || !flag)
				{
					component5.gameObject.SetActive(false);
				}
				else
				{
					component5.sprite = this.gc.playerControl.buttonBack;
				}
			}
		}
		if (this.numButtons <= this.numButtonsOnScreen)
		{
			this.scrollBar.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBar.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsData)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.scrollingHighlighted4 = false;
			buttonData.highlightedSprite = this.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsData.Clear();
		this.detailsTitle.text = "";
		this.detailsText.text = "";
		this.detailsImage.gameObject.SetActive(false);
		this.SetInstructionText();
		this.twitchCountdownLimit = this.gc.sessionDataBig.twitchVoteDuration;
		this.twitchButtonNum = 0;
		this.usedCategory2 = "";
		this.usedCategory3 = "";
		this.usedAttribute = false;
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
		float num2 = -(this.yOffset / 2f);
		this.totalSize = this.numButtons * this.yOffset;
		RectTransform component6 = this.content.GetComponent<RectTransform>();
		component6.sizeDelta = new Vector2(component6.rect.width, this.totalSize);
		bool flag2 = false;
		base.StartCoroutine(this.MakeButtonsVisible());
		if (this.menuType == "Traits")
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + (this.gc.sessionData.skillLevel[this.agent.isPlayer] - this.agent.skillPoints.levelsGained) + this.agent.isPlayer);
		}
		int num3 = 0;
		int num4 = 0;
		while ((float)num4 < this.numButtons)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.mainGUI = this.agent.mainGUI;
			buttonData2.worldSpaceGUI = this.agent.worldSpaceGUI;
			buttonData2.scrollingMenu = this;
			buttonData2.canvas = this.canvas;
			buttonData2.hasCanvas = true;
			buttonData2.resizeTextForBestFit = true;
			buttonData2.scrollingButtonNum = num4;
			buttonData2.agent = this.agent;
			buttonData2.scrollingButtonUnlock = null;
			buttonData2.scrollingButtonItem = null;
			buttonData2.scrollingButtonTrait = null;
			buttonData2.scrollingButtonAgentName = "";
			buttonData2.scrollingButtonConfigName = "";
			buttonData2.scrollingButtonLevelFeeling = "";
			buttonData2.canvasGroupAlpha = 1;
			buttonData2.menuType = "ScrollingMenu";
			this.buttonsData.Add(buttonData2);
			num2 -= this.yOffset;
			text = this.menuType;
			if (text != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 2142987424U)
				{
					if (num <= 1369674193U)
					{
						if (num <= 249237021U)
						{
							if (num != 195407197U)
							{
								if (num == 249237021U)
								{
									if (text == "UpgradeTrait")
									{
										this.SetupUpgradeTraits(buttonData2, this.customTraitList[num4]);
									}
								}
							}
							else if (text == "FreeItems")
							{
								this.SetupFreeItems(buttonData2, this.listUnlocks[num4]);
							}
						}
						else if (num != 750550885U)
						{
							if (num == 1369674193U)
							{
								if (text == "Achievements")
								{
									buttonData2.scrollingButtonType = this.gc.sessionDataBig.achievementUnlocks[num4].unlockName;
									buttonData2.buttonText = this.gc.nameDB.GetName(this.gc.sessionDataBig.achievementUnlocks[num4].unlockName, "Unlock");
									buttonData2.scrollingButtonUnlock = this.gc.sessionDataBig.achievementUnlocks[num4];
									if (!this.gc.sessionDataBig.achievementUnlocks[num4].unlocked)
									{
										buttonData2.interactable = false;
									}
									buttonData2.highlightedSprite = this.solidObjectButton;
									buttonData2.interactable = true;
								}
							}
						}
						else if (text == "RewardConfigs")
						{
							if (this.gc.consoleVersion)
							{
								this.SetupConfigs(buttonData2, this.gc.saveConfigs.dataList[num4]);
							}
							else if (num4 == 0)
							{
								this.SetupConfigs(buttonData2, null);
							}
							else
							{
								this.SetupConfigs(buttonData2, this.gc.saveConfigs.dataList[num4 - 1]);
							}
						}
					}
					else if (num <= 1450212900U)
					{
						if (num != 1435393912U)
						{
							if (num == 1450212900U)
							{
								if (text == "ChangeTraitRandom")
								{
									this.SetupChangeTraitsRandom(buttonData2, this.customTraitList[num4]);
								}
							}
						}
						else if (text == "CharacterSelect")
						{
							this.SetupCharacterSelect(buttonData2, this.gc.mainGUI.characterSelectScript.slotAgentTypes[num4]);
						}
					}
					else if (num != 1889933848U)
					{
						if (num == 2142987424U)
						{
							if (text == "TraitUnlocks")
							{
								this.SetupTraitUnlocks(buttonData2, this.listUnlocks[num4]);
							}
						}
					}
					else if (text == "MutatorConfigs")
					{
						if (this.gc.consoleVersion)
						{
							this.SetupConfigs(buttonData2, this.gc.saveConfigs.dataList[num4]);
						}
						else if (num4 == 0)
						{
							this.SetupConfigs(buttonData2, null);
						}
						else
						{
							this.SetupConfigs(buttonData2, this.gc.saveConfigs.dataList[num4 - 1]);
						}
					}
				}
				else if (num <= 3111496771U)
				{
					if (num <= 2728712350U)
					{
						if (num != 2463374968U)
						{
							if (num == 2728712350U)
							{
								if (text == "TraitConfigs")
								{
									if (this.gc.consoleVersion)
									{
										this.SetupConfigs(buttonData2, this.gc.saveConfigs.dataList[num4]);
									}
									else if (num4 == 0)
									{
										this.SetupConfigs(buttonData2, null);
									}
									else
									{
										this.SetupConfigs(buttonData2, this.gc.saveConfigs.dataList[num4 - 1]);
									}
								}
							}
						}
						else if (text == "LevelFeelings")
						{
							string levelFeeling = this.gc.levelFeelingsScript.GetLevelFeeling();
							if (levelFeeling == "" || levelFeeling == null)
							{
								this.numButtons -= 1f;
								num4--;
								this.buttonsData.Remove(buttonData2);
								buttonData2.isActive = false;
								num2 += this.yOffset;
							}
							else
							{
								this.smallLevelFeelingList.Add(levelFeeling);
								buttonData2.scrollingButtonType = levelFeeling;
								if (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchLevelFeelings)
								{
									this.twitchButtonNum++;
								}
								this.RefreshButtonText(num4, buttonData2);
								buttonData2.scrollingButtonLevelFeeling = this.smallLevelFeelingList[num4];
							}
							buttonData2.highlightedSprite = this.solidObjectButton;
							buttonData2.interactable = true;
						}
					}
					else if (num != 2737092183U)
					{
						if (num == 3111496771U)
						{
							if (text == "RemoveTrait")
							{
								this.SetupRemoveTraits(buttonData2, this.customTraitList[num4]);
							}
						}
					}
					else if (text == "Challenges")
					{
						this.SetupChallenges(buttonData2, this.listUnlocks[num4]);
					}
				}
				else if (num <= 3459260496U)
				{
					if (num != 3393614922U)
					{
						if (num == 3459260496U)
						{
							if (text == "Loadouts")
							{
								this.SetupLoadouts(buttonData2, this.listUnlocks[num4]);
							}
						}
					}
					else if (text == "Floors")
					{
						buttonData2.scrollingButtonType = this.gc.sessionDataBig.floorUnlocks[num4].unlockName;
						buttonData2.buttonText = this.gc.nameDB.GetName(this.gc.sessionDataBig.floorUnlocks[num4].unlockName + "Name", "Interface");
						buttonData2.scrollingButtonUnlock = this.gc.sessionDataBig.floorUnlocks[num4];
						if (!this.gc.sessionDataBig.floorUnlocks[num4].unlocked)
						{
							buttonData2.scrollingHighlighted3 = true;
							buttonData2.highlightedSprite = this.solidObjectButtonRed;
							buttonData2.interactable = true;
						}
						buttonData2.highlightedSprite = this.solidObjectButton;
						buttonData2.interactable = true;
					}
				}
				else if (num != 3505326888U)
				{
					if (num != 3761649711U)
					{
						if (num == 4274113195U)
						{
							if (text == "Rewards")
							{
								string text3 = this.gc.quests.GetRewardItem(false);
								text3 = this.gc.playerAgent.inventory.SwapWeaponTypes(text3);
								if (text3 == "" || text3 == null)
								{
									this.numButtons -= 1f;
									num4--;
									this.buttonsData.Remove(buttonData2);
									buttonData2.isActive = false;
									num2 += this.yOffset;
								}
								else
								{
									InvItem invItem = new InvItem();
									invItem.invItemName = text3;
									invItem.SetupDetails(false);
									invItem.invItemCount = invItem.rewardCount;
									this.smallRewardList.Add(invItem);
									buttonData2.scrollingButtonType = this.smallRewardList[num4].invItemName;
									if (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchRewards)
									{
										this.twitchButtonNum++;
									}
									this.RefreshButtonText(num4, buttonData2);
									buttonData2.scrollingButtonItem = this.smallRewardList[num4];
								}
								buttonData2.highlightedSprite = this.solidObjectButton;
								buttonData2.interactable = true;
							}
						}
					}
					else if (text == "Items")
					{
						this.SetupItemUnlocks(buttonData2, this.listUnlocks[num4]);
					}
				}
				else if (text == "Traits")
				{
					int num5 = 0;
					Unlock unlock = this.FindTrait(num3);
					if (!flag2)
					{
						flag2 = true;
					}
					if (num5 == 500 || unlock == null)
					{
						this.numButtons -= 1f;
						num4--;
						this.buttonsData.Remove(buttonData2);
						buttonData2.isActive = false;
						num2 += this.yOffset;
						if (this.numButtons == 0f)
						{
							this.agent.skillPoints.levelsGained = 0;
							try
							{
								if (this.agent == this.gc.playerAgent)
								{
									this.gc.sessionData.levelsGained[this.gc.playerAgent.isPlayer] = 0;
								}
								else
								{
									this.gc.sessionData.levelsGained[this.agent.isPlayer]--;
								}
							}
							catch
							{
							}
							if (!this.gc.coopMode && !this.gc.fourPlayerMode)
							{
								if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && (this.gc.sessionData.nextLevelFeeling == "" || this.gc.sessionData.nextLevelFeeling == null) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != "")
								{
									base.StartCoroutine(this.ShowMenuDelay("LevelFeelings", this.gc.playerAgent));
									goto IL_2AD6;
								}
								base.StartCoroutine(this.NextLevelDelay());
								goto IL_2AD6;
							}
							else
							{
								if (this.gc.coopMode || this.gc.fourPlayerMode)
								{
									base.StartCoroutine(this.PersonalMenuDelay());
									goto IL_2AD6;
								}
								goto IL_2AD6;
							}
						}
					}
					else
					{
						this.smallTraitList.Add(unlock);
						buttonData2.scrollingButtonType = this.smallTraitList[num4].unlockName;
						if (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchTraits)
						{
							this.twitchButtonNum++;
						}
						this.RefreshButtonText(num4, buttonData2);
						buttonData2.scrollingButtonUnlock = this.smallTraitList[num4];
					}
					buttonData2.highlightedSprite = this.solidObjectButton;
					buttonData2.interactable = true;
				}
			}
			IL_2AD6:
			num3++;
			num4++;
		}
		bool flag3 = false;
		if (this.gc.twitchMode && (this.menuType == "Traits" || this.menuType == "Rewards" || this.menuType == "LevelFeelings"))
		{
			flag3 = true;
		}
		if ((((this.menuType == "Traits" && this.gc.sessionDataBig.twitchTraits) || (this.menuType == "Rewards" && this.gc.sessionDataBig.twitchRewards) || (this.menuType == "LevelFeelings" && this.gc.sessionDataBig.twitchLevelFeelings)) && this.gc.sessionDataBig.twitchOn) || flag3)
		{
			this.twitchCountdownOn = true;
			this.twitchCountdownWasOn = true;
			this.twitchCountdown = 0f;
			if (this.menuType == "LevelFeelings")
			{
				this.agent.objectMult.SendChatAnnouncement("WaitingForTwitchVoteDisasters", "", "");
			}
			else if (this.menuType == "Traits")
			{
				this.agent.objectMult.SendChatAnnouncement("WaitingForTwitchVoteTraits", "", "");
			}
			this.gc.twitchFunctions.NewVote(this.numButtons);
		}
		if (this.needSave)
		{
			this.gc.unlocks.SaveUnlockData(true);
		}
		if (this.agent.controllerType == "Gamepad" && this.buttonsData.Count > 0)
		{
			this.agent.mainGUI.curSelectedChild = 0;
		}
		this.scrollBar.value = 1f;
		if (this.twitchButtonNum > 0)
		{
			this.gc.twitchFunctions.twitchVoteText.text = this.gc.nameDB.GetName("TwitchVote", "Interface") + "<color=yellow> ";
			for (int i = 0; i < this.twitchButtonNum; i++)
			{
				Text twitchVoteText = this.gc.twitchFunctions.twitchVoteText;
				twitchVoteText.text = twitchVoteText.text + "#" + (i + 1).ToString();
				if (i != this.twitchButtonNum - 1)
				{
					Text twitchVoteText2 = this.gc.twitchFunctions.twitchVoteText;
					twitchVoteText2.text += "</color><color=white>, </color><color=yellow>";
				}
			}
			Text twitchVoteText3 = this.gc.twitchFunctions.twitchVoteText;
			twitchVoteText3.text += "</color>...";
			string text4 = "";
			text4 = text4 + "/me *** " + this.gc.nameDB.GetName("TwitchVoteChat", "Interface");
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.menuType == "Traits")
			{
				text4 = text4 + " (" + this.gc.nameDB.GetName("PlayerMarker" + this.agent.isPlayer.ToString(), "Interface") + ")";
			}
			text4 += ":  ";
			if (this.menuType == "Traits")
			{
				for (int j = 0; j < this.smallTraitList.Count; j++)
				{
					text4 = string.Concat(new string[]
					{
						text4,
						"#",
						(j + 1 + (this.agent.isPlayer - 1) * 5).ToString(),
						" - ",
						this.gc.nameDB.GetName(this.smallTraitList[j].unlockName, "StatusEffect")
					});
					if (j != this.smallTraitList.Count - 1)
					{
						text4 += " | ";
					}
				}
			}
			else if (this.menuType == "Rewards")
			{
				for (int k = 0; k < this.smallRewardList.Count; k++)
				{
					text4 = string.Concat(new string[]
					{
						text4,
						"#",
						(k + 1).ToString(),
						" - ",
						this.gc.nameDB.GetName(this.smallRewardList[k].invItemName, "Item")
					});
					if (k != this.smallRewardList.Count - 1)
					{
						text4 += " | ";
					}
				}
			}
			else if (this.menuType == "LevelFeelings")
			{
				for (int l = 0; l < this.smallLevelFeelingList.Count; l++)
				{
					text4 = string.Concat(new string[]
					{
						text4,
						"#",
						(l + 1).ToString(),
						" - ",
						this.gc.nameDB.GetName("LevelFeeling" + this.smallLevelFeelingList[l] + "_Name", "Interface")
					});
					if (l != this.smallLevelFeelingList.Count - 1)
					{
						text4 += " | ";
					}
				}
			}
			text4 += " ***";
			this.gc.twitchFunctions.CreateVoteText(text4);
		}
		try
		{
			this.refreshing = true;
			this.scrollerController.RefreshMenuData(true);
			this.scrollBar.value = 1f;
			if (this.usingEfficientScroller && this.agent.controllerType == "Gamepad" && this.buttonsData.Count > 0)
			{
				this.agent.mainGUI.curSelectedChild = 0;
			}
		}
		catch
		{
		}
	}

	public IEnumerator MakeButtonsVisible()
	{
		if (this.menuType == "FreeItems")
		{
			this.setInitialSelectedChildFreeItems = false;
		}
		yield return null;
		foreach (ButtonData buttonData in this.buttonsData)
		{
			buttonData.canvasGroupAlpha = 1;
		}
		try
		{
			this.scrollerController.RefreshMenuData(true);
		}
		catch
		{
		}
		this.scrollBar.value = 1f;
		if (this.menuType == "FreeItems")
		{
			this.agent.mainGUI.curSelectedChild = this.curSelectedChildFreeItems;
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBar.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)this.curSelectedChildFreeItems - (this.numButtonsOnScreen / 2f - 1f)));
			}
			else
			{
				this.scrollBar.value = this.scrollBarFreeItems;
			}
			this.curSelectedButtonNum = this.curSelectedChildFreeItems;
		}
		yield return null;
		this.scrollBar.value = 1f;
		int startCellViewIndex = this.scrollerController.myScroller.StartCellViewIndex;
		if (this.agent.controllerType == "Gamepad" && this.buttonsData.Count > 0)
		{
			this.agent.mainGUI.curSelected = this.scrollerController.myScroller.GetCellViewAtDataIndex(startCellViewIndex).GetComponent<Selectable>();
			this.agent.mainGUI.curSelectedChild = 0;
		}
		if (this.menuType == "FreeItems")
		{
			this.agent.mainGUI.curSelectedChild = this.curSelectedChildFreeItems;
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBar.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)this.curSelectedChildFreeItems - (this.numButtonsOnScreen / 2f - 1f)));
				try
				{
					this.agent.mainGUI.curSelected = this.scrollerController.myScroller.GetCellViewAtDataIndex(this.curSelectedChildFreeItems).GetComponent<Selectable>();
					goto IL_02D8;
				}
				catch
				{
					Debug.LogError("FreeItems Selection Error");
					goto IL_02D8;
				}
			}
			this.scrollBar.value = this.scrollBarFreeItems;
			IL_02D8:
			this.curSelectedButtonNum = this.curSelectedChildFreeItems;
			this.setInitialSelectedChildFreeItems = true;
		}
		this.refreshing = false;
		yield break;
	}

	public int FindTraitTier(int myLevel)
	{
		int num = 1;
		if (myLevel > 12)
		{
			num = 5;
		}
		else if (myLevel > 9)
		{
			num = 4;
		}
		else if (myLevel > 6)
		{
			num = 3;
		}
		else if (myLevel > 3)
		{
			num = 2;
		}
		num = int.Parse(this.gc.rnd.RandomSelect("TraitTier" + num.ToString(), "Others"));
		return this.FindRealTraitCost(num);
	}

	public int FindRealTraitCost(int traitTier)
	{
		int num = 2;
		switch (traitTier)
		{
		case 1:
			num = 2;
			break;
		case 2:
			num = 3;
			break;
		case 3:
			num = 5;
			break;
		case 4:
			num = 7;
			break;
		case 5:
			num = 10;
			break;
		}
		return num;
	}

	public Unlock FindTrait(int traitNum)
	{
		Unlock unlock = null;
		int num = 0;
		int num2 = 0;
		this.agent.FindCategories();
		string category = this.agent.category1;
		string text = this.agent.category2;
		string text2 = this.agent.category3;
		if (this.usedCategory2 == text || this.usedCategory3 == text)
		{
			text = "";
		}
		if (this.usedCategory2 == text2 || this.usedCategory3 == text2)
		{
			text2 = "";
		}
		int num3 = this.gc.sessionData.skillLevel[this.agent.isPlayer] - this.agent.skillPoints.levelsGained + 1;
		string[] array = new string[10];
		array[0] = "CATEGORIES: ";
		int num4 = 1;
		Agent agent = this.agent;
		array[num4] = ((agent != null) ? agent.ToString() : null);
		array[2] = "(";
		array[3] = num3.ToString();
		array[4] = ") - ";
		array[5] = category;
		array[6] = " - ";
		array[7] = text;
		array[8] = " - ";
		array[9] = text2;
		Debug.Log(string.Concat(array));
		bool flag = false;
		if (num3 % 3 == 0)
		{
			flag = true;
		}
		int num5 = 0;
		if (flag)
		{
			List<string> list = new List<string>();
			if (!this.agent.statusEffects.hasTrait("Rechargeable") && !this.agent.statusEffects.hasTrait("Rechargeable2"))
			{
				if (this.agent.accuracyStatMod < 3 && !this.gc.challenges.Contains("NoGuns") && !this.agent.statusEffects.hasTrait("CantUseWeapons") && !this.agent.statusEffects.hasTrait("CantUseWeapons2") && !this.agent.statusEffects.hasTrait("CantUseGuns") && !this.agent.statusEffects.hasTrait("CantAttack") && !this.agent.statusEffects.hasTrait("AttacksOneDamage"))
				{
					list.Add("AccuracyTrait");
				}
				if (this.agent.strengthStatMod < 3 && !this.agent.statusEffects.hasTrait("CantAttack") && !this.agent.statusEffects.hasTrait("AttacksOneDamage"))
				{
					list.Add("StrengthTrait");
				}
				if (this.agent.enduranceStatMod < 3)
				{
					list.Add("EnduranceTrait");
				}
				if (this.agent.speedStatMod < 3 && !this.agent.statusEffects.hasTrait("RollerSkates") && !this.agent.statusEffects.hasTrait("RollerSkates2") && !this.agent.statusEffects.hasTrait("BigCollider"))
				{
					list.Add("SpeedTrait");
				}
			}
			Debug.Log("TRAITNUM (Special): " + traitNum.ToString());
			if (traitNum == 0)
			{
				if (this.agent.specialAbility != "" && this.agent.specialAbility != null && !this.gc.challenges.Contains("NewCharacterEveryLevel"))
				{
					string specialAbility = this.agent.specialAbility;
					bool flag2 = false;
					List<Unlock> list2 = new List<Unlock>();
					do
					{
						list2.Clear();
						num5 = this.FindTraitTier(num3);
						for (int i = 0; i < this.gc.sessionDataBig.unlocks.Count; i++)
						{
							Unlock unlock2 = this.gc.sessionDataBig.unlocks[i];
							if (unlock2.specialAbilities.Count != 0 && unlock2.cost3 == num5 && unlock2.specialAbilities[0] == specialAbility && !this.agent.oma.superSpecialAbility && this.TraitOK(unlock2) && this.CanHaveSpecialAbility(unlock2))
							{
								list2.Add(unlock2);
								flag2 = true;
							}
							if (unlock2.leadingTraits.Count > 0 && unlock2.cost3 == num5)
							{
								for (int j = 0; j < unlock2.leadingTraits.Count; j++)
								{
									string text3 = unlock2.leadingTraits[j];
									if (this.agent.statusEffects.hasTrait(text3) && !this.agent.oma.superSpecialAbility && this.TraitOK(unlock2))
									{
										list2.Add(unlock2);
										flag2 = true;
									}
									else if (this.agent.inventory.HasItem(text3) && !this.agent.oma.superSpecialAbility && this.TraitOK(unlock2))
									{
										list2.Add(unlock2);
										flag2 = true;
									}
								}
							}
							if (unlock2.leadingItems.Count > 0 && unlock2.cost3 == num5)
							{
								for (int k = 0; k < unlock2.leadingItems.Count; k++)
								{
									string text4 = unlock2.leadingItems[k];
									if (this.agent.inventory.HasItem(text4) && !this.agent.oma.superSpecialAbility && this.TraitOK(unlock2))
									{
										list2.Add(unlock2);
										flag2 = true;
									}
								}
							}
							if (unlock2.leadingBigQuests.Count > 0 && unlock2.cost3 == num5)
							{
								for (int l = 0; l < unlock2.leadingBigQuests.Count; l++)
								{
									string text5 = unlock2.leadingBigQuests[l];
									if (this.agent.bigQuest == text5 && !this.agent.oma.superSpecialAbility && this.TraitOK(unlock2))
									{
										list2.Add(unlock2);
										flag2 = true;
									}
								}
							}
						}
						num2++;
					}
					while (num2 < 2 && list2.Count == 0);
					bool flag3 = false;
					if (list2.Count == 0 && this.gc.percentChance(33))
					{
						num2 = 0;
						do
						{
							list2.Clear();
							if (num2 < 10)
							{
								num5 = this.FindRealTraitCost(int.Parse(this.gc.rnd.RandomSelect("TraitTierSpecial", "Others")));
							}
							else
							{
								num5 = this.FindTraitTier(num3);
							}
							for (int m = 0; m < this.agent.statusEffects.TraitList.Count; m++)
							{
								Unlock unlock3 = this.gc.unlocks.GetUnlock(this.agent.statusEffects.TraitList[m].traitName, "Trait");
								if (unlock3 != null && unlock3.specialAbilities.Count == 0 && unlock3.upgrade != "" && unlock3.upgrade != null)
								{
									Unlock unlock4 = this.gc.unlocks.GetUnlock(unlock3.upgrade, "Trait");
									if (unlock4 != null && this.TraitOK(unlock4))
									{
										list2.Add(unlock4);
										flag3 = true;
									}
								}
							}
							num2++;
						}
						while (num2 < 500 && list2.Count == 0);
					}
					string text6 = "";
					bool flag4 = false;
					if (list.Count > 0)
					{
						text6 = list[global::UnityEngine.Random.Range(0, list.Count)];
						if (list2.Count == 0)
						{
							for (int n = 0; n < this.gc.sessionDataBig.unlocks.Count; n++)
							{
								Unlock unlock5 = this.gc.sessionDataBig.unlocks[n];
								if (unlock5.unlockName == text6)
								{
									list2.Add(unlock5);
									flag4 = true;
									break;
								}
							}
						}
					}
					if (list2.Count == 0)
					{
						num2 = 0;
						do
						{
							list2.Clear();
							if (num2 < 10)
							{
								num5 = this.FindRealTraitCost(int.Parse(this.gc.rnd.RandomSelect("TraitTierSpecial", "Others")));
							}
							else
							{
								num5 = this.FindTraitTier(num3);
							}
							for (int num6 = 0; num6 < this.gc.sessionDataBig.traitUnlocks.Count; num6++)
							{
								Unlock unlock6 = this.gc.sessionDataBig.traitUnlocks[num6];
								if (unlock6.specialAbilities.Count == 0 && unlock6.cost3 <= num5 && this.TraitOK(unlock6) && !unlock6.isUpgrade && (unlock6.categories.Contains(category) || unlock6.categories.Contains(text) || unlock6.categories.Contains(text2)))
								{
									list2.Add(unlock6);
								}
							}
							num2++;
						}
						while (num2 < 500 && list2.Count == 0);
					}
					if (list2.Count < 3 && !flag4 && !flag2 && !flag3)
					{
						do
						{
							list2.Clear();
							if (num2 < 10)
							{
								num5 = this.FindRealTraitCost(int.Parse(this.gc.rnd.RandomSelect("TraitTierSpecial", "Others")));
							}
							else
							{
								num5 = this.FindTraitTier(num3);
							}
							for (int num7 = 0; num7 < this.gc.sessionDataBig.traitUnlocks.Count; num7++)
							{
								Unlock unlock7 = this.gc.sessionDataBig.traitUnlocks[num7];
								if (unlock7.specialAbilities.Count == 0 && unlock7.cost3 == num5 && this.TraitOK(unlock7) && !unlock7.isUpgrade)
								{
									list2.Add(unlock7);
								}
							}
							num2++;
						}
						while (num2 < 500 && list2.Count == 0);
					}
					if (list2.Count == 0)
					{
						do
						{
							list2.Clear();
							num5 = this.FindTraitTier(num3);
							for (int num8 = 0; num8 < this.gc.sessionDataBig.traitUnlocks.Count; num8++)
							{
								Unlock unlock8 = this.gc.sessionDataBig.traitUnlocks[num8];
								if (unlock8.specialAbilities.Count == 0 && unlock8.cost3 == num5 && this.TraitOK(unlock8) && !unlock8.isUpgrade)
								{
									list2.Add(unlock8);
								}
							}
							num2++;
						}
						while (num2 < 500 && list2.Count == 0);
					}
					if (list2.Count == 0)
					{
						do
						{
							list2.Clear();
							for (int num9 = 0; num9 < this.gc.sessionDataBig.traitUnlocks.Count; num9++)
							{
								Unlock unlock9 = this.gc.sessionDataBig.traitUnlocks[num9];
								if (unlock9.specialAbilities.Count == 0 && this.TraitOK(unlock9) && !unlock9.isUpgrade)
								{
									list2.Add(unlock9);
								}
							}
							num2++;
						}
						while (num2 < 500 && list2.Count == 0);
					}
					if (list2.Count > 0)
					{
						do
						{
							unlock = list2[global::UnityEngine.Random.Range(0, list2.Count)];
							num++;
						}
						while ((!this.TraitOK(unlock) || (num < 30 && this.gc.sessionData.shownTraits[this.agent.isPlayer].Contains(unlock.unlockName))) && num < 500);
						if (num >= 500)
						{
							Debug.Log("1: tries >= 500: " + unlock.unlockName);
							unlock = null;
						}
					}
					if (unlock != null)
					{
						Debug.Log("1: " + unlock.unlockName);
						if (unlock.unlockName == text6)
						{
							this.usedAttribute = true;
						}
					}
					else
					{
						Debug.Log("1: Trait null " + num5.ToString());
					}
				}
				else
				{
					List<Unlock> list3 = new List<Unlock>();
					bool flag5 = false;
					if (this.gc.percentChance(33))
					{
						num2 = 0;
						do
						{
							list3.Clear();
							if (num2 < 10)
							{
								num5 = this.FindRealTraitCost(int.Parse(this.gc.rnd.RandomSelect("TraitTierSpecial", "Others")));
							}
							else
							{
								num5 = this.FindTraitTier(num3);
							}
							for (int num10 = 0; num10 < this.agent.statusEffects.TraitList.Count; num10++)
							{
								Unlock unlock10 = this.gc.unlocks.GetUnlock(this.agent.statusEffects.TraitList[num10].traitName, "Trait");
								if (unlock10 != null && unlock10.specialAbilities.Count == 0 && unlock10.upgrade != "" && unlock10.upgrade != null)
								{
									Unlock unlock11 = this.gc.unlocks.GetUnlock(unlock10.upgrade, "Trait");
									if (unlock11 != null && this.TraitOK(unlock11))
									{
										list3.Add(unlock11);
										flag5 = true;
									}
								}
							}
							num2++;
						}
						while (num2 < 500 && list3.Count == 0);
					}
					string text7 = "";
					bool flag6 = false;
					if (list.Count > 0)
					{
						text7 = list[global::UnityEngine.Random.Range(0, list.Count)];
						if (list3.Count == 0)
						{
							for (int num11 = 0; num11 < this.gc.sessionDataBig.unlocks.Count; num11++)
							{
								Unlock unlock12 = this.gc.sessionDataBig.unlocks[num11];
								if (unlock12.unlockName == text7)
								{
									list3.Add(unlock12);
									flag6 = true;
									break;
								}
							}
						}
					}
					if (list3.Count == 0)
					{
						do
						{
							list3.Clear();
							if (num2 < 10)
							{
								num5 = this.FindRealTraitCost(int.Parse(this.gc.rnd.RandomSelect("TraitTierSpecial", "Others")));
							}
							else
							{
								num5 = this.FindTraitTier(num3);
							}
							for (int num12 = 0; num12 < this.gc.sessionDataBig.traitUnlocks.Count; num12++)
							{
								Unlock unlock13 = this.gc.sessionDataBig.traitUnlocks[num12];
								if (unlock13.specialAbilities.Count == 0 && unlock13.cost3 == num5 && this.TraitOK(unlock13) && !unlock13.isUpgrade && (unlock13.categories.Contains(category) || unlock13.categories.Contains(text) || unlock13.categories.Contains(text2)))
								{
									list3.Add(unlock13);
								}
							}
							num2++;
						}
						while (num2 < 500 && list3.Count == 0);
					}
					if (list3.Count < 3 && !flag6 && !flag5)
					{
						do
						{
							list3.Clear();
							if (num2 < 10)
							{
								num5 = this.FindRealTraitCost(int.Parse(this.gc.rnd.RandomSelect("TraitTierSpecial", "Others")));
							}
							else
							{
								num5 = this.FindTraitTier(num3);
							}
							for (int num13 = 0; num13 < this.gc.sessionDataBig.traitUnlocks.Count; num13++)
							{
								Unlock unlock14 = this.gc.sessionDataBig.traitUnlocks[num13];
								if (unlock14.specialAbilities.Count == 0 && unlock14.cost3 == num5 && this.TraitOK(unlock14) && !unlock14.isUpgrade)
								{
									list3.Add(unlock14);
								}
							}
							num2++;
						}
						while (num2 < 500 && list3.Count == 0);
					}
					if (list3.Count == 0)
					{
						do
						{
							list3.Clear();
							num5 = this.FindTraitTier(num3);
							for (int num14 = 0; num14 < this.gc.sessionDataBig.traitUnlocks.Count; num14++)
							{
								Unlock unlock15 = this.gc.sessionDataBig.traitUnlocks[num14];
								if (unlock15.specialAbilities.Count == 0 && unlock15.cost3 == num5 && this.TraitOK(unlock15) && !unlock15.isUpgrade)
								{
									list3.Add(unlock15);
								}
							}
							num2++;
						}
						while (num2 < 500 && list3.Count == 0);
					}
					if (list3.Count == 0)
					{
						do
						{
							list3.Clear();
							for (int num15 = 0; num15 < this.gc.sessionDataBig.traitUnlocks.Count; num15++)
							{
								Unlock unlock16 = this.gc.sessionDataBig.traitUnlocks[num15];
								if (unlock16.specialAbilities.Count == 0 && this.TraitOK(unlock16) && !unlock16.isUpgrade)
								{
									list3.Add(unlock16);
								}
							}
							num2++;
						}
						while (num2 < 500 && list3.Count == 0);
					}
					if (list3.Count > 0)
					{
						do
						{
							unlock = list3[global::UnityEngine.Random.Range(0, list3.Count)];
							num++;
						}
						while ((!this.TraitOK(unlock) || (num < 30 && this.gc.sessionData.shownTraits[this.agent.isPlayer].Contains(unlock.unlockName))) && num < 500);
					}
					if (num >= 500)
					{
						Debug.Log("2: tries >= 500: " + unlock.unlockName);
						unlock = null;
					}
					if (unlock != null)
					{
						Debug.Log("2: " + unlock.unlockName);
						if (unlock.unlockName == text7)
						{
							this.usedAttribute = true;
						}
					}
					else
					{
						Debug.Log("2: Trait null " + num5.ToString());
					}
				}
			}
			else if (traitNum == 1 && list.Count > 0 && !this.usedAttribute)
			{
				string text8 = list[global::UnityEngine.Random.Range(0, list.Count)];
				for (int num16 = 0; num16 < this.gc.sessionDataBig.unlocks.Count; num16++)
				{
					Unlock unlock17 = this.gc.sessionDataBig.unlocks[num16];
					if (unlock17.unlockName == text8)
					{
						unlock = unlock17;
						break;
					}
				}
				if (unlock != null)
				{
					Debug.Log("3: " + unlock.unlockName);
				}
				else
				{
					Debug.Log("3: Trait null " + num5.ToString());
				}
			}
			else
			{
				List<Unlock> list4 = new List<Unlock>();
				do
				{
					list4.Clear();
					if (num2 < 10)
					{
						num5 = this.FindRealTraitCost(int.Parse(this.gc.rnd.RandomSelect("TraitTierSpecial", "Others")));
					}
					else
					{
						num5 = this.FindTraitTier(num3);
					}
					for (int num17 = 0; num17 < this.gc.sessionDataBig.traitUnlocks.Count; num17++)
					{
						Unlock unlock18 = this.gc.sessionDataBig.traitUnlocks[num17];
						if (unlock18.specialAbilities.Count == 0 && unlock18.cost3 == num5 && this.TraitOK(unlock18) && !unlock18.isUpgrade)
						{
							list4.Add(unlock18);
						}
					}
					num2++;
				}
				while (num2 < 500 && list4.Count == 0);
				if (list4.Count == 0)
				{
					do
					{
						list4.Clear();
						for (int num18 = 0; num18 < this.gc.sessionDataBig.traitUnlocks.Count; num18++)
						{
							Unlock unlock19 = this.gc.sessionDataBig.traitUnlocks[num18];
							if (unlock19.specialAbilities.Count == 0 && this.TraitOK(unlock19) && !unlock19.isUpgrade)
							{
								list4.Add(unlock19);
							}
						}
						num2++;
					}
					while (num2 < 500 && list4.Count == 0);
				}
				if (list4.Count > 0)
				{
					do
					{
						unlock = list4[global::UnityEngine.Random.Range(0, list4.Count)];
						num++;
					}
					while ((!this.TraitOK(unlock) || (num < 30 && this.gc.sessionData.shownTraits[this.agent.isPlayer].Contains(unlock.unlockName))) && num < 500);
					if (num >= 500)
					{
						Debug.Log("4: tries >= 500: " + unlock.unlockName);
						unlock = null;
					}
				}
				if (unlock != null)
				{
					Debug.Log("4: " + unlock.unlockName);
				}
				else
				{
					Debug.Log("4: Trait null " + num5.ToString());
				}
			}
		}
		else
		{
			Debug.Log("TRAITNUM (Normal): " + traitNum.ToString());
			List<Unlock> list5 = new List<Unlock>();
			if (traitNum == 0)
			{
				do
				{
					list5.Clear();
					num5 = this.FindTraitTier(num3);
					for (int num19 = 0; num19 < this.gc.sessionDataBig.traitUnlocks.Count; num19++)
					{
						Unlock unlock20 = this.gc.sessionDataBig.traitUnlocks[num19];
						if (unlock20.specialAbilities.Count == 0 && unlock20.cost3 == num5 && this.TraitOK(unlock20) && !unlock20.isUpgrade && (unlock20.categories.Contains(category) || unlock20.categories.Contains(text)))
						{
							list5.Add(unlock20);
						}
					}
					num2++;
				}
				while (num2 < 500 && list5.Count == 0);
				if (list5.Count < 3)
				{
					do
					{
						list5.Clear();
						num5 = this.FindTraitTier(num3);
						for (int num20 = 0; num20 < this.gc.sessionDataBig.traitUnlocks.Count; num20++)
						{
							Unlock unlock21 = this.gc.sessionDataBig.traitUnlocks[num20];
							if (unlock21.specialAbilities.Count == 0 && unlock21.cost3 == num5 && this.TraitOK(unlock21) && !unlock21.isUpgrade)
							{
								list5.Add(unlock21);
							}
						}
						num2++;
					}
					while (num2 < 500 && list5.Count == 0);
				}
				if (list5.Count == 0)
				{
					do
					{
						list5.Clear();
						for (int num21 = 0; num21 < this.gc.sessionDataBig.traitUnlocks.Count; num21++)
						{
							Unlock unlock22 = this.gc.sessionDataBig.traitUnlocks[num21];
							if (unlock22.specialAbilities.Count == 0 && this.TraitOK(unlock22) && !unlock22.isUpgrade)
							{
								list5.Add(unlock22);
							}
						}
						num2++;
					}
					while (num2 < 500 && list5.Count == 0);
				}
				if (list5.Count > 0)
				{
					do
					{
						unlock = list5[global::UnityEngine.Random.Range(0, list5.Count)];
						num++;
					}
					while ((!this.TraitOK(unlock) || (num < 30 && this.gc.sessionData.shownTraits[this.agent.isPlayer].Contains(unlock.unlockName))) && num < 500);
					if (num >= 500)
					{
						Debug.Log("5: tries >= 500: " + unlock.unlockName);
						unlock = null;
					}
				}
				if (unlock != null)
				{
					Debug.Log("5: " + unlock.unlockName);
				}
				else
				{
					Debug.Log("5: Trait null");
				}
			}
			else if (traitNum == 1)
			{
				do
				{
					list5.Clear();
					num5 = this.FindTraitTier(num3);
					for (int num22 = 0; num22 < this.gc.sessionDataBig.traitUnlocks.Count; num22++)
					{
						Unlock unlock23 = this.gc.sessionDataBig.traitUnlocks[num22];
						if (unlock23.specialAbilities.Count == 0 && unlock23.cost3 == num5 && this.TraitOK(unlock23) && !unlock23.isUpgrade && (unlock23.categories.Contains(category) || unlock23.categories.Contains(text) || unlock23.categories.Contains(text2)))
						{
							list5.Add(unlock23);
						}
					}
					num2++;
				}
				while (num2 < 500 && list5.Count == 0);
				if (list5.Count == 0)
				{
					do
					{
						list5.Clear();
						num5 = this.FindTraitTier(num3);
						for (int num23 = 0; num23 < this.gc.sessionDataBig.traitUnlocks.Count; num23++)
						{
							Unlock unlock24 = this.gc.sessionDataBig.traitUnlocks[num23];
							if (unlock24.specialAbilities.Count == 0 && unlock24.cost3 == num5 && this.TraitOK(unlock24) && !unlock24.isUpgrade)
							{
								list5.Add(unlock24);
							}
						}
						num2++;
					}
					while (num2 < 500 && list5.Count == 0);
				}
				if (list5.Count == 0)
				{
					do
					{
						list5.Clear();
						for (int num24 = 0; num24 < this.gc.sessionDataBig.traitUnlocks.Count; num24++)
						{
							Unlock unlock25 = this.gc.sessionDataBig.traitUnlocks[num24];
							if (unlock25.specialAbilities.Count == 0 && this.TraitOK(unlock25) && !unlock25.isUpgrade)
							{
								list5.Add(unlock25);
							}
						}
						num2++;
					}
					while (num2 < 500 && list5.Count == 0);
				}
				if (list5.Count > 0)
				{
					do
					{
						unlock = list5[global::UnityEngine.Random.Range(0, list5.Count)];
						num++;
					}
					while ((!this.TraitOK(unlock) || (num < 30 && this.gc.sessionData.shownTraits[this.agent.isPlayer].Contains(unlock.unlockName))) && num < 500);
					if (num >= 500)
					{
						Debug.Log("6: tries >= 500: " + unlock.unlockName);
						unlock = null;
					}
				}
				if (unlock != null)
				{
					Debug.Log("6: " + unlock.unlockName);
				}
				else
				{
					Debug.Log("6: Trait null " + num5.ToString());
				}
			}
			else
			{
				bool flag7 = false;
				if (this.gc.sessionDataBig.newTraitQueue.Count > 0)
				{
					int num25 = 0;
					while (num25 < this.gc.sessionDataBig.newTraitQueue.Count)
					{
						Unlock unlock26 = this.gc.unlocks.GetUnlock(this.gc.sessionDataBig.newTraitQueue[num25], "Trait");
						if (!this.agent.statusEffects.hasTrait(unlock26.unlockName) && this.CanHaveTrait(unlock26))
						{
							if (unlock26.notActive)
							{
								this.gc.sessionDataBig.newTraitQueue.RemoveAt(num25);
								break;
							}
							unlock = unlock26;
							this.gc.sessionDataBig.newTraitQueue.RemoveAt(num25);
							flag7 = true;
							break;
						}
						else
						{
							num25++;
						}
					}
					if (unlock != null && !this.TraitOK(unlock))
					{
						unlock = null;
						flag7 = false;
					}
					if (unlock != null)
					{
						Debug.Log("7: " + unlock.unlockName);
					}
					else
					{
						Debug.Log("7: Trait null " + num5.ToString());
					}
				}
				if (!flag7)
				{
					do
					{
						list5.Clear();
						num5 = this.FindTraitTier(num3);
						for (int num26 = 0; num26 < this.gc.sessionDataBig.traitUnlocks.Count; num26++)
						{
							Unlock unlock27 = this.gc.sessionDataBig.traitUnlocks[num26];
							if (unlock27.specialAbilities.Count == 0 && unlock27.cost3 == num5 && this.TraitOK(unlock27) && !unlock27.isUpgrade && !unlock27.categories.Contains(category) && !unlock27.categories.Contains(text) && !unlock27.categories.Contains(text2))
							{
								list5.Add(unlock27);
							}
						}
						num2++;
					}
					while (num2 < 500 && list5.Count == 0);
					if (list5.Count == 0)
					{
						do
						{
							list5.Clear();
							num5 = this.FindTraitTier(num3);
							for (int num27 = 0; num27 < this.gc.sessionDataBig.traitUnlocks.Count; num27++)
							{
								Unlock unlock28 = this.gc.sessionDataBig.traitUnlocks[num27];
								if (unlock28.specialAbilities.Count == 0 && this.TraitOK(unlock28) && !unlock28.isUpgrade && !unlock28.categories.Contains(category) && !unlock28.categories.Contains(text) && !unlock28.categories.Contains(text2))
								{
									list5.Add(unlock28);
								}
							}
							num2++;
						}
						while (num2 < 500 && list5.Count == 0);
					}
					if (list5.Count > 0)
					{
						do
						{
							unlock = list5[global::UnityEngine.Random.Range(0, list5.Count)];
							num++;
						}
						while ((!this.TraitOK(unlock) || (num < 30 && this.gc.sessionData.shownTraits[this.agent.isPlayer].Contains(unlock.unlockName))) && num < 500);
						if (num >= 500)
						{
							Debug.Log("8: tries >= 500: " + unlock.unlockName);
							unlock = null;
						}
					}
					if (unlock != null)
					{
						Debug.Log("8: " + unlock.unlockName);
					}
					else
					{
						Debug.Log("8: Trait null " + num5.ToString());
					}
				}
			}
		}
		if (unlock != null)
		{
			if (unlock.categories.Contains(text))
			{
				this.usedCategory2 = text;
			}
			if (unlock.categories.Contains(text2))
			{
				this.usedCategory3 = text2;
			}
			if (unlock.unlockName != "AccuracyTrait" && unlock.unlockName != "SpeedTrait" && unlock.unlockName != "EnduranceTrait" && unlock.unlockName != "StrengthTrait" && !this.gc.sessionData.shownTraits[this.agent.isPlayer].Contains(unlock.unlockName))
			{
				this.gc.sessionData.shownTraits[this.agent.isPlayer].Add(unlock.unlockName);
			}
		}
		return unlock;
	}

	public bool TraitOK(Unlock myTrait)
	{
		bool flag = false;
		for (int i = 0; i < this.smallTraitList.Count; i++)
		{
			if (this.smallTraitList[i].unlockName == myTrait.unlockName)
			{
				flag = true;
			}
		}
		if (this.gc.customCampaign || this.gc.wasLevelEditing || this.gc.sessionDataBig.dailyRun || this.gc.challenges.Contains("SpeedRun2"))
		{
			return !flag && !this.agent.statusEffects.hasTrait(myTrait.unlockName) && this.CanHaveTrait(myTrait) && !this.agent.statusEffects.hasTrait(myTrait.upgrade);
		}
		return !flag && !this.agent.statusEffects.hasTrait(myTrait.unlockName) && (myTrait.unlocked || myTrait.unavailable) && (!myTrait.notActive && (this.CanHaveTrait(myTrait) || myTrait.unavailable)) && !this.agent.statusEffects.hasTrait(myTrait.upgrade);
	}

	public void SetupChallenges(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
		myButtonData.buttonText = this.gc.unlocks.GetChallengeName(myUnlock.unlockName);
		myButtonData.scrollingButtonUnlock = myUnlock;
		if (!myUnlock.unlocked)
		{
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
			return;
		}
		if (this.gc.challenges.Contains(myButtonData.scrollingButtonType))
		{
			myButtonData.scrollingHighlighted = true;
			myButtonData.highlightedSprite = this.solidObjectButtonSelected;
			return;
		}
		myButtonData.scrollingHighlighted = false;
		myButtonData.scrollingHighlighted2 = false;
		myButtonData.scrollingHighlighted3 = false;
		myButtonData.scrollingHighlighted4 = false;
		myButtonData.highlightedSprite = this.solidObjectButton;
		myButtonData.interactable = true;
	}

	public void SetupItemUnlocks(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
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
			myButtonData.buttonText = "?????";
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (!myUnlock.unlocked)
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost.ToString();
			myButtonData.scrollingHighlighted2 = true;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.scrollingHighlighted4 = false;
			myButtonData.highlightedSprite = this.solidObjectButtonLocked;
			myButtonData.interactable = true;
		}
		else
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			if (myUnlock.notActive)
			{
				myButtonData.scrollingHighlighted4 = true;
			}
			else
			{
				myButtonData.scrollingHighlighted4 = false;
			}
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupFreeItems(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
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
			myButtonData.buttonText = "?????";
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (!myUnlock.unlocked)
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.scrollingHighlighted4 = false;
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupCharacterSelect(ButtonData myButtonData, string agentName)
	{
		myButtonData.scrollingButtonType = agentName;
		myButtonData.buttonText = this.gc.nameDB.GetName(agentName, "Agent");
		myButtonData.scrollingHighlighted2 = false;
		myButtonData.scrollingHighlighted3 = false;
		myButtonData.scrollingHighlighted4 = false;
		myButtonData.highlightedSprite = this.solidObjectButton;
		myButtonData.interactable = true;
		myButtonData.scrollingButtonUnlock = null;
		myButtonData.scrollingButtonAgentName = agentName;
	}

	public void SetupTraitUnlocks(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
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
			myButtonData.buttonText = "?????";
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (!myUnlock.unlocked)
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " - $" + myUnlock.cost.ToString();
			myButtonData.scrollingHighlighted2 = true;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.scrollingHighlighted4 = false;
			myButtonData.highlightedSprite = this.solidObjectButtonLocked;
			myButtonData.interactable = true;
		}
		else
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			if (myUnlock.notActive)
			{
				myButtonData.scrollingHighlighted4 = true;
			}
			else
			{
				myButtonData.scrollingHighlighted4 = false;
			}
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupLoadouts(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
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
		if ((this.agent.isPlayer == 1 && this.gc.sessionDataBig.loadouts1.Contains(myButtonData.scrollingButtonType)) || (this.agent.isPlayer == 2 && this.gc.sessionDataBig.loadouts2.Contains(myButtonData.scrollingButtonType)) || (this.agent.isPlayer == 3 && this.gc.sessionDataBig.loadouts3.Contains(myButtonData.scrollingButtonType)) || (this.agent.isPlayer == 4 && this.gc.sessionDataBig.loadouts4.Contains(myButtonData.scrollingButtonType)))
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myUnlock.unlockName;
			invItem.SetupDetails(false);
			if (invItem.rewardCount != 1 && !invItem.isArmor && !invItem.isArmorHead && invItem.itemType != "WeaponMelee")
			{
				myButtonData.buttonText = string.Concat(new string[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem.rewardCount.ToString(),
					") - $",
					myUnlock.cost2.ToString()
				});
			}
			else
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2.ToString();
			}
			myButtonData.scrollingHighlighted = true;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.scrollingHighlighted4 = false;
			myButtonData.highlightedSprite = this.solidObjectButtonSelected;
		}
		else
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = myUnlock.unlockName;
			invItem2.SetupDetails(false);
			if (myUnlock.unlockName == "ReRollLoadouts")
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + this.reRollCost.ToString();
			}
			else if (invItem2.rewardCount != 1 && !invItem2.isArmor && !invItem2.isArmorHead && invItem2.itemType != "WeaponMelee")
			{
				myButtonData.buttonText = string.Concat(new string[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem2.rewardCount.ToString(),
					") - $",
					myUnlock.cost2.ToString()
				});
			}
			else
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2.ToString();
			}
			myButtonData.scrollingHighlighted = false;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.scrollingHighlighted4 = false;
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void RefreshLoadouts(bool changeLoadouts)
	{
		this.loadoutList.Clear();
		Unlock unlock = new Unlock("ReRollLoadouts", "Challenge", true);
		this.loadoutList.Add(unlock);
		for (int i = 0; i < 5; i++)
		{
			int num = 0;
			Unlock unlock2 = null;
			bool flag = false;
			if (!changeLoadouts)
			{
				try
				{
					if (this.gc.sessionDataBig.loadoutList[this.agent.isPlayer][i] != null)
					{
						unlock2 = this.gc.sessionDataBig.loadoutList[this.agent.isPlayer][i];
						bool flag2 = false;
						for (int j = 0; j < this.loadoutList.Count; j++)
						{
							if (this.loadoutList[j].unlockName == unlock2.unlockName)
							{
								flag2 = true;
							}
						}
						if (!flag2)
						{
							flag = true;
							Debug.Log("Loaded loadout: " + unlock2.unlockName);
						}
						else
						{
							Debug.Log("Loaded loadout already exists: " + unlock2.unlockName);
						}
					}
				}
				catch
				{
					Debug.LogError("Error in Load Unlock");
				}
			}
			if (!flag)
			{
				do
				{
					unlock2 = null;
					unlock2 = this.gc.sessionDataBig.itemUnlocks[global::UnityEngine.Random.Range(0, this.gc.sessionDataBig.itemUnlocks.Count)];
					bool flag3 = false;
					for (int k = 0; k < this.loadoutList.Count; k++)
					{
						if (this.loadoutList[k].unlockName == unlock2.unlockName)
						{
							flag3 = true;
						}
					}
					if (!unlock2.unlocked || flag3 || unlock2.notActive || unlock2.unavailable || unlock2.unlockName == "SkeletonKey")
					{
						unlock2 = null;
					}
					num++;
				}
				while (num < 500 && unlock2 == null);
				Debug.Log("Created loadout: " + unlock2.unlockName);
			}
			if (num < 500 && unlock2 != null)
			{
				this.loadoutList.Add(unlock2);
			}
		}
		for (int l = 1; l < this.loadoutList.Count; l++)
		{
			this.gc.sessionDataBig.loadoutList[this.agent.isPlayer][l - 1] = this.loadoutList[l];
		}
	}

	public void GetTraitsUpgradeTrait()
	{
		this.customTraitList.Clear();
		for (int i = 0; i < this.agent.statusEffects.TraitList.Count; i++)
		{
			Trait trait = this.agent.statusEffects.TraitList[i];
			for (int j = 0; j < this.gc.sessionDataBig.unlocks.Count; j++)
			{
				Unlock unlock = this.gc.sessionDataBig.unlocks[j];
				if (unlock.unlockName == trait.traitName && unlock.unlockType == "Trait" && unlock.upgrade != "" && unlock.upgrade != null)
				{
					this.customTraitList.Add(unlock);
				}
			}
		}
	}

	public void GetTraitsRemoveTrait()
	{
		this.customTraitList.Clear();
		for (int i = 0; i < this.agent.statusEffects.TraitList.Count; i++)
		{
			Trait trait = this.agent.statusEffects.TraitList[i];
			for (int j = 0; j < this.gc.sessionDataBig.unlocks.Count; j++)
			{
				Unlock unlock = this.gc.sessionDataBig.unlocks[j];
				if (unlock.unlockName == trait.traitName && unlock.unlockType == "Trait" && unlock.cost3 < 0 && (unlock.cost3 > -5 || this.gc.challenges.Contains("NoLimits")) && (!unlock.cantLose || this.gc.challenges.Contains("NoLimits")))
				{
					this.customTraitList.Add(unlock);
				}
			}
		}
	}

	public void GetTraitsChangeTraitRandom()
	{
		this.customTraitList.Clear();
		for (int i = 0; i < this.agent.statusEffects.TraitList.Count; i++)
		{
			Trait trait = this.agent.statusEffects.TraitList[i];
			for (int j = 0; j < this.gc.sessionDataBig.unlocks.Count; j++)
			{
				Unlock unlock = this.gc.sessionDataBig.unlocks[j];
				if (unlock.unlockName == trait.traitName && unlock.unlockType == "Trait" && unlock.cost3 >= -5 && unlock.cost3 <= 10 && !unlock.cantSwap && !unlock.removal)
				{
					this.customTraitList.Add(unlock);
				}
			}
		}
	}

	public void SetupUpgradeTraits(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
		Unlock unlock = this.gc.unlocks.GetUnlock(myUnlock.upgrade, "Trait");
		int num;
		if (unlock != null)
		{
			num = unlock.cost3;
		}
		else
		{
			num = myUnlock.cost3;
		}
		int num2 = Mathf.Abs(num * this.upgradeTraitAdjust);
		myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " | $" + num2.ToString();
		myButtonData.scrollingHighlighted = false;
		myButtonData.scrollingHighlighted2 = false;
		myButtonData.scrollingHighlighted3 = false;
		myButtonData.scrollingHighlighted4 = false;
		myButtonData.highlightedSprite = this.solidObjectButton;
		myButtonData.interactable = true;
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupRemoveTraits(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
		int num = Mathf.Abs(myUnlock.cost3 * this.removeTraitAdjust);
		myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " | $" + num.ToString();
		myButtonData.scrollingHighlighted = false;
		myButtonData.scrollingHighlighted2 = false;
		myButtonData.scrollingHighlighted3 = false;
		myButtonData.scrollingHighlighted4 = false;
		myButtonData.highlightedSprite = this.solidObjectButton;
		myButtonData.interactable = true;
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupChangeTraitsRandom(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
		int num;
		if (myUnlock.cost3 < 0)
		{
			num = Mathf.Abs(myUnlock.cost3 * this.changeTraitRandomAdjustNegativeTrait);
		}
		else
		{
			num = Mathf.Abs(myUnlock.cost3 * this.changeTraitRandomAdjustPositiveTrait);
		}
		myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " | $" + num.ToString();
		myButtonData.scrollingHighlighted = false;
		myButtonData.scrollingHighlighted2 = false;
		myButtonData.scrollingHighlighted3 = false;
		myButtonData.scrollingHighlighted4 = false;
		myButtonData.highlightedSprite = this.solidObjectButton;
		myButtonData.interactable = true;
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupConfigs(ButtonData myButtonData, ConfigSaveData myData)
	{
		if (myData == null)
		{
			myButtonData.scrollingButtonType = "Empty";
			myButtonData.buttonText = this.gc.nameDB.GetName("Empty", "Object");
			myButtonData.scrollingButtonConfigName = "Empty";
		}
		else
		{
			myButtonData.scrollingButtonType = myData.configName;
			myButtonData.buttonText = myData.configName;
			myButtonData.scrollingButtonConfigName = myData.configName;
		}
		myButtonData.scrollingHighlighted = false;
		myButtonData.scrollingHighlighted2 = false;
		myButtonData.scrollingHighlighted3 = false;
		myButtonData.scrollingHighlighted4 = false;
		myButtonData.highlightedSprite = this.solidObjectButton;
		myButtonData.interactable = true;
		myButtonData.scrollingButtonUnlock = null;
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
		if (this.menuType == "FreeItems")
		{
			this.scrollBarFreeItems = this.scrollBar.value;
			this.setInitialSelectedChildFreeItems = false;
		}
	}

	public void SetInstructionText()
	{
		string text = this.menuType;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2142987424U)
			{
				if (num <= 1369674193U)
				{
					if (num <= 249237021U)
					{
						if (num != 195407197U)
						{
							if (num == 249237021U)
							{
								if (text == "UpgradeTrait")
								{
									this.instructionTextMain.text = this.gc.nameDB.GetName("UpgradeTraitInstr", "Interface");
								}
							}
						}
						else if (text == "FreeItems")
						{
							this.instructionTextMain.text = this.gc.nameDB.GetName("FreeItemsInstr", "Interface");
						}
					}
					else if (num != 750550885U)
					{
						if (num == 1369674193U)
						{
							if (text == "Achievements")
							{
								this.instructionTextMain.text = this.gc.nameDB.GetName("AchievementsInstr", "Interface");
							}
						}
					}
					else if (text == "RewardConfigs")
					{
						this.instructionTextMain.text = this.gc.nameDB.GetName("RewardConfigsInstr", "Interface");
					}
				}
				else if (num <= 1450212900U)
				{
					if (num != 1435393912U)
					{
						if (num == 1450212900U)
						{
							if (text == "ChangeTraitRandom")
							{
								this.instructionTextMain.text = this.gc.nameDB.GetName("ChangeTraitRandomInstr", "Interface");
							}
						}
					}
					else if (text == "CharacterSelect")
					{
						this.instructionTextMain.text = this.gc.nameDB.GetName("CharacterSelectScrollingInstr", "Interface");
					}
				}
				else if (num != 1889933848U)
				{
					if (num == 2142987424U)
					{
						if (text == "TraitUnlocks")
						{
							this.instructionTextMain.text = this.gc.nameDB.GetName("TraitUnlocksInstr", "Interface");
						}
					}
				}
				else if (text == "MutatorConfigs")
				{
					this.instructionTextMain.text = this.gc.nameDB.GetName("MutatorConfigsInstr", "Interface");
				}
			}
			else if (num <= 3111496771U)
			{
				if (num <= 2728712350U)
				{
					if (num != 2463374968U)
					{
						if (num == 2728712350U)
						{
							if (text == "TraitConfigs")
							{
								this.instructionTextMain.text = this.gc.nameDB.GetName("TraitConfigsInstr", "Interface");
							}
						}
					}
					else if (text == "LevelFeelings")
					{
						this.instructionTextMain.text = this.gc.nameDB.GetName("LevelFeelingsInstr", "Interface");
					}
				}
				else if (num != 2737092183U)
				{
					if (num == 3111496771U)
					{
						if (text == "RemoveTrait")
						{
							this.instructionTextMain.text = this.gc.nameDB.GetName("RemoveTraitInstr", "Interface");
						}
					}
				}
				else if (text == "Challenges")
				{
					this.instructionTextMain.text = this.gc.nameDB.GetName("ChallengesInstr", "Interface");
					if (!this.gc.serverPlayer)
					{
						Text text2 = this.instructionTextMain;
						text2.text = text2.text + " <color=red>(" + this.gc.nameDB.GetName("HostOnly", "Interface") + ")</color>";
					}
				}
			}
			else if (num <= 3459260496U)
			{
				if (num != 3393614922U)
				{
					if (num == 3459260496U)
					{
						if (text == "Loadouts")
						{
							this.instructionTextMain.text = this.gc.nameDB.GetName("LoadoutsInstr", "Interface");
						}
					}
				}
				else if (text == "Floors")
				{
					this.instructionTextMain.text = this.gc.nameDB.GetName("FloorsInstr", "Interface");
				}
			}
			else if (num != 3505326888U)
			{
				if (num != 3761649711U)
				{
					if (num == 4274113195U)
					{
						if (text == "Rewards")
						{
							this.instructionTextMain.text = this.gc.nameDB.GetName("RewardsInstr", "Interface");
						}
					}
				}
				else if (text == "Items")
				{
					this.instructionTextMain.text = this.gc.nameDB.GetName("ItemsInstr", "Interface");
				}
			}
			else if (text == "Traits")
			{
				this.instructionTextMain.text = this.gc.nameDB.GetName("TraitsInstr", "Interface");
			}
		}
		this.agent.controllerType == "Keyboard";
		if (this.agent.isPlayer != 2 && this.agent.isPlayer != 3)
		{
			int isPlayer = this.agent.isPlayer;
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
			this.instructionText1.text = "";
			this.instructionText2.text = "";
			this.instructionText3.text = "";
			this.instructionTextImage1.gameObject.SetActive(false);
			this.instructionTextImage2.gameObject.SetActive(false);
			this.instructionTextImage3.gameObject.SetActive(false);
			this.instructionTextImage4.gameObject.SetActive(false);
			if (this.isPersonal)
			{
				this.instructionText4.text = "";
				this.instructionTextImage5.gameObject.SetActive(false);
			}
		}
		else
		{
			this.instructionText1.text = "";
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
				this.instructionText4.text = "";
				this.instructionTextImage5.gameObject.SetActive(false);
			}
			if (this.menuType == "RewardConfigs" || this.menuType == "TraitConfigs" || this.menuType == "MutatorConfigs")
			{
				this.instructionText2.text = "";
				this.instructionTextImage2.gameObject.SetActive(false);
			}
		}
		if (this.menuType == "Traits" || this.menuType == "Floors" || this.menuType == "UpgradeTrait" || this.menuType == "RemoveTrait" || this.menuType == "ChangeTraitRandom")
		{
			this.instructionTextImage3.gameObject.SetActive(false);
			this.instructionTextImage4.gameObject.SetActive(false);
			this.instructionText3.text = "";
			if (this.isPersonal)
			{
				this.instructionText2.transform.localPosition = new Vector2(this.instructionText2OriginalPosition.x, this.instructionText2OriginalPosition.y - 30f);
				this.instructionTextImage2.transform.localPosition = new Vector2(-180f, this.instructionTextImage2OriginalPosition.y - 30f);
				this.instructionText4.text = "";
				this.instructionTextImage5.gameObject.SetActive(false);
				if (this.menuType == "Traits" && (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchTraits)))
				{
					this.instructionTextImage2.gameObject.SetActive(false);
					this.instructionText2.text = "";
				}
				else if (this.agent.controllerTypeSpecific != "Keyboard")
				{
					this.instructionTextImage2.gameObject.SetActive(true);
				}
			}
			else
			{
				Vector3 localPosition4 = this.instructionText2.rectTransform.localPosition;
				this.instructionText2.rectTransform.localPosition = new Vector3(34f, localPosition4.y, localPosition4.z);
			}
		}
		this.UpdateActiveCount();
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
					this.instructionTextB1.text = "";
				}
				this.instructionTextB2.text = this.gc.nameDB.GetName("PoolTraits2", "Interface") + " " + this.activeTraitCount.ToString();
				this.instructionTextB3.text = this.gc.nameDB.GetName("PoolTraits3", "Interface") + " " + this.minTraits.ToString();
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
			this.minRewards = (num2 - 19) / 3 + 19;
			if (!this.isPersonal)
			{
				if (this.agent.controllerType == "Keyboard")
				{
					this.instructionTextB1.text = this.gc.nameDB.GetName("PoolRewards1", "Interface");
				}
				else
				{
					this.instructionTextB1.text = "";
				}
				this.instructionTextB2.text = this.gc.nameDB.GetName("PoolRewards2", "Interface") + " " + this.activeRewardCount.ToString();
				this.instructionTextB3.text = this.gc.nameDB.GetName("PoolRewards3", "Interface") + " " + this.minRewards.ToString();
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
					bool flag = false;
					int num = 0;
					while ((float)num < scrollingMenuScript.numButtons)
					{
						if (menuType == "Challenges")
						{
							scrollingMenuScript.SetupChallenges(scrollingMenuScript.buttonsData[num], scrollingMenuScript.listUnlocks[num]);
							flag = true;
						}
						num++;
					}
					if (flag)
					{
						scrollingMenuScript.UpdateActiveCount();
						scrollingMenuScript.scrollerController.myScroller.RefreshActiveCellViews();
						return;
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
					bool flag2 = false;
					int num2 = 0;
					while ((float)num2 < scrollingMenuPersonalScript.numButtons)
					{
						if (menuType == "Loadouts")
						{
							scrollingMenuPersonalScript.SetupLoadouts(scrollingMenuPersonalScript.buttonsData[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
							flag2 = true;
						}
						else if (menuType == "Items")
						{
							scrollingMenuPersonalScript.SetupItemUnlocks(scrollingMenuPersonalScript.buttonsData[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
							flag2 = true;
						}
						else if (menuType == "TraitUnlocks")
						{
							scrollingMenuPersonalScript.SetupTraitUnlocks(scrollingMenuPersonalScript.buttonsData[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
							flag2 = true;
						}
						else if (menuType == "Challenges")
						{
							scrollingMenuPersonalScript.SetupChallenges(scrollingMenuPersonalScript.buttonsData[num2], scrollingMenuPersonalScript.listUnlocks[num2]);
							flag2 = true;
						}
						num2++;
					}
					if (flag2)
					{
						scrollingMenuPersonalScript.UpdateActiveCount();
						scrollingMenuPersonalScript.scrollerController.myScroller.RefreshActiveCellViews();
					}
				}
			}
		}
	}

	public void PushedButton(ButtonHelper myButton)
	{
		ButtonData buttonData = this.buttonsData[myButton.scrollingButtonNum];
		if (this.menuType == "Challenges")
		{
			if (myButton.scrollingButtonUnlock.unlocked && this.gc.serverPlayer)
			{
				if (myButton.scrollingButtonType == "ClearAll")
				{
					foreach (ButtonData buttonData2 in this.buttonsData)
					{
						if (buttonData2.scrollingHighlighted)
						{
							buttonData2.scrollingHighlighted = false;
							buttonData2.highlightedSprite = this.solidObjectButton;
							this.gc.challenges.Remove(buttonData2.scrollingButtonType);
							this.gc.originalChallenges.Remove(buttonData2.scrollingButtonType);
							if (buttonData2.scrollingButtonUnlock.unlockName == "SuperSpecialCharacters")
							{
								this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
							}
						}
					}
					if (this.gc.multiplayerMode && this.gc.serverPlayer)
					{
						this.agent.objectMult.SendChatAnnouncement("ClearedAllChallenges", "", "");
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
								foreach (ButtonData buttonData3 in this.buttonsData)
								{
									if (buttonData3.scrollingButtonType == text)
									{
										buttonData3.scrollingHighlighted = false;
										buttonData3.highlightedSprite = this.solidObjectButton;
										this.gc.challenges.Remove(buttonData3.scrollingButtonType);
										this.gc.originalChallenges.Remove(buttonData3.scrollingButtonType);
									}
								}
							}
						}
						myButton.scrollingHighlighted = true;
						SpriteState spriteState = default(SpriteState);
						spriteState.highlightedSprite = myButton.solidObjectButtonSelected;
						myButton.button.spriteState = spriteState;
						buttonData.scrollingHighlighted = true;
						buttonData.highlightedSprite = this.solidObjectButtonSelected;
						this.gc.challenges.Add(myButton.scrollingButtonType);
						this.gc.originalChallenges.Add(myButton.scrollingButtonType);
						if (myButton.scrollingButtonType == "SuperSpecialCharacters")
						{
							this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
						}
						if (this.gc.multiplayerMode && this.gc.serverPlayer)
						{
							this.agent.objectMult.SendChatAnnouncement("AddedChallenge", myButton.scrollingButtonType, "");
						}
					}
					else
					{
						myButton.scrollingHighlighted = false;
						SpriteState spriteState2 = default(SpriteState);
						spriteState2.highlightedSprite = myButton.solidObjectButton;
						myButton.button.spriteState = spriteState2;
						buttonData.scrollingHighlighted = false;
						buttonData.highlightedSprite = this.solidObjectButton;
						this.gc.challenges.Remove(myButton.scrollingButtonType);
						this.gc.originalChallenges.Remove(myButton.scrollingButtonType);
						if (myButton.scrollingButtonType == "SuperSpecialCharacters")
						{
							this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
						}
						if (this.gc.multiplayerMode && this.gc.serverPlayer)
						{
							this.agent.objectMult.SendChatAnnouncement("RemovedChallenge", myButton.scrollingButtonType, "");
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
						this.gc.playerAgent.objectMult.SendChatAnnouncement("WantsToGo", myButton.scrollingButtonType, "");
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
				SpriteState spriteState3 = default(SpriteState);
				spriteState3.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState3;
				buttonData.scrollingHighlighted = true;
				buttonData.highlightedSprite = this.solidObjectButtonSelected;
				if (this.gc.twitchMode || (this.gc.sessionDataBig.twitchOn && this.gc.sessionDataBig.twitchTraits))
				{
					this.gc.twitchFunctions.ShowWinner(myButton.scrollingButtonUnlock.unlockName, "StatusEffect", this.agent.isPlayer);
				}
				if (this.agent == this.gc.playerAgent)
				{
					if (myButton.scrollingButtonType == "EnduranceTrait")
					{
						this.agent.SetEndurance(this.agent.enduranceStatMod + 1, true);
						if (!this.agent.finishedLevel)
						{
							this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Endurance", "BuffSpecial", "");
						}
					}
					else if (myButton.scrollingButtonType == "SpeedTrait")
					{
						this.agent.SetSpeed(this.agent.speedStatMod + 1, true);
						if (!this.agent.finishedLevel)
						{
							this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Speed", "BuffSpecial", "");
						}
					}
					else if (myButton.scrollingButtonType == "StrengthTrait")
					{
						this.agent.SetStrength(this.agent.strengthStatMod + 1, true);
						if (!this.agent.finishedLevel)
						{
							this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Strength", "BuffSpecial", "");
						}
					}
					else if (myButton.scrollingButtonType == "AccuracyTrait")
					{
						this.agent.SetAccuracy(this.agent.accuracyStatMod + 1, true);
						if (!this.agent.finishedLevel)
						{
							this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Accuracy", "BuffSpecial", "");
						}
					}
					else
					{
						myButton.scrollingButtonType.Replace("2", "");
						this.gc.playerAgent.statusEffects.AddTrait(myButton.scrollingButtonType);
					}
					this.agent.addedEndLevelTrait = true;
					this.gc.playerAgent.skillPoints.levelsGained--;
					this.gc.sessionData.levelsGained[this.gc.playerAgent.isPlayer]--;
					this.gc.audioHandler.Play(this.agent, "AddTrait");
					this.gc.playerAgent.objectMult.SendChatAnnouncement("ChoseTrait", myButton.scrollingButtonType, "");
					this.canPressButtons = false;
					if (this.gc.playerAgent.skillPoints.levelsGained == 0)
					{
						if (!this.gc.coopMode && !this.gc.fourPlayerMode)
						{
							if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && (this.gc.sessionData.nextLevelFeeling == "" || this.gc.sessionData.nextLevelFeeling == null) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != "")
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
						foreach (ButtonData buttonData4 in this.buttonsData)
						{
							buttonData4.isActive = false;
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
							if (myButton.scrollingButtonType == "EnduranceTrait")
							{
								this.agent.SetEndurance(this.agent.enduranceStatMod + 1, true);
								if (!this.agent.finishedLevel)
								{
									this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Endurance", "BuffSpecial", "");
								}
							}
							else if (myButton.scrollingButtonType == "SpeedTrait")
							{
								this.agent.SetSpeed(this.agent.speedStatMod + 1, true);
								if (!this.agent.finishedLevel)
								{
									this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Speed", "BuffSpecial", "");
								}
							}
							else if (myButton.scrollingButtonType == "StrengthTrait")
							{
								this.agent.SetStrength(this.agent.strengthStatMod + 1, true);
								if (!this.agent.finishedLevel)
								{
									this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Strength", "BuffSpecial", "");
								}
							}
							else if (myButton.scrollingButtonType == "AccuracyTrait")
							{
								this.agent.SetAccuracy(this.agent.accuracyStatMod + 1, true);
								if (!this.agent.finishedLevel)
								{
									this.gc.spawnerMain.SpawnStatusText(this.agent, "BuffSpecial", "Accuracy", "BuffSpecial", "");
								}
							}
							else
							{
								myButton.scrollingButtonType.Replace("2", "");
								agent.statusEffects.AddTrait(myButton.scrollingButtonType);
							}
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
								else if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(false) && (this.gc.sessionDataBig.twitchOn || this.gc.twitchMode) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && (this.gc.sessionData.nextLevelFeeling == "" || this.gc.sessionData.nextLevelFeeling == null) && !this.gc.challenges.Contains("NoLevelFeelings") && !this.gc.levelFeelingsScript.CanceledAllLevelFeelings() && this.gc.serverPlayer && this.gc.levelFeelingsScript.GetLevelFeeling() != "")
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
								foreach (ButtonData buttonData5 in this.buttonsData)
								{
									buttonData5.isActive = false;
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
						this.SetupItemUnlocks(this.buttonsData[num], this.listUnlocks[num]);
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
						this.SetupItemUnlocks(this.buttonsData[num2], this.listUnlocks[num2]);
						num2++;
					}
					this.UpdateOtherVisibleMenus(this.menuType);
					this.UpdateActiveCount();
					this.gc.unlocks.SaveUnlockData(true);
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
				if (invItem.invItemName == "BombMaker" && !this.agent.agentInvDatabase.HasItem("BombTrigger"))
				{
					invItem = new InvItem();
					invItem.invItemName = "BombTrigger";
					invItem.SetupDetails(false);
					invItem.invItemCount = invItem.initCount;
					this.agent.inventory.DontPlayPickupSounds(true);
					this.agent.agentInvDatabase.AddItemOrDrop(invItem);
					this.agent.inventory.DontPlayPickupSounds(false);
				}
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
			if (myButton.scrollingButtonType == "ReRollLoadouts")
			{
				if (this.gc.sessionDataBig.nuggets + this.gc.sessionDataBig.loadoutNuggetsSpent >= this.reRollCost)
				{
					this.RefreshLoadouts(true);
					this.gc.mainGUI.scrollingMenuScript.loadingLoadouts = true;
					this.SortUnlocks(this.loadoutList, "Loadout");
					this.gc.mainGUI.scrollingMenuScript.loadingLoadouts = false;
					for (int j = 1; j < 6; j++)
					{
						this.SetupLoadouts(this.buttonsData[j], this.listUnlocks[j]);
					}
					this.gc.unlocks.SubtractNuggets(this.reRollCost);
					this.gc.unlocks.AddNuggets(this.gc.sessionDataBig.loadoutNuggetsSpent);
					this.gc.sessionDataBig.loadoutNuggetsSpent = 0;
					if (this.agent.isPlayer == 1)
					{
						this.gc.sessionDataBig.loadouts1.Clear();
					}
					else if (this.agent.isPlayer == 2)
					{
						this.gc.sessionDataBig.loadouts2.Clear();
					}
					else if (this.agent.isPlayer == 3)
					{
						this.gc.sessionDataBig.loadouts3.Clear();
					}
					else if (this.agent.isPlayer == 4)
					{
						this.gc.sessionDataBig.loadouts4.Clear();
					}
					this.gc.audioHandler.Play(this.agent, "BuyItem");
					this.gc.unlocks.SaveUnlockData(true);
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else if (!myButton.scrollingHighlighted)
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
					foreach (ButtonData buttonData6 in this.buttonsData)
					{
						buttonData6.scrollingHighlighted = false;
						buttonData6.highlightedSprite = this.solidObjectButton;
					}
					myButton.scrollingHighlighted = true;
					SpriteState spriteState4 = default(SpriteState);
					spriteState4.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState4;
					buttonData.scrollingHighlighted = true;
					buttonData.highlightedSprite = this.solidObjectButtonSelected;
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
				SpriteState spriteState5 = default(SpriteState);
				spriteState5.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState5;
				buttonData.scrollingHighlighted = false;
				buttonData.highlightedSprite = this.solidObjectButton;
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
				this.gc.audioHandler.Play(this.agent, "BuyItem");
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
						this.SetupTraitUnlocks(this.buttonsData[num5], this.listUnlocks[num5]);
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
						this.SetupTraitUnlocks(this.buttonsData[num6], this.listUnlocks[num6]);
						num6++;
					}
					this.UpdateOtherVisibleMenus(this.menuType);
					this.UpdateActiveCount();
					this.gc.unlocks.SaveUnlockData(true);
				}
			}
		}
		else if (this.menuType == "Rewards")
		{
			if (!this.twitchCountdownOn)
			{
				myButton.scrollingHighlighted = true;
				SpriteState spriteState6 = default(SpriteState);
				spriteState6.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState6;
				buttonData.scrollingHighlighted = true;
				buttonData.highlightedSprite = this.solidObjectButtonSelected;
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
				SpriteState spriteState7 = default(SpriteState);
				spriteState7.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState7;
				buttonData.scrollingHighlighted = true;
				buttonData.highlightedSprite = this.solidObjectButtonSelected;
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
				this.gc.playerAgent.objectMult.SendChatAnnouncement("ChoseDisaster", myButton.scrollingButtonType, "");
				base.StartCoroutine(this.NextLevelDelay());
			}
		}
		else if (!(this.menuType == "Achievements") && !(this.menuType == "Loadout"))
		{
			if (this.menuType == "UpgradeTrait")
			{
				Unlock unlock2 = this.gc.unlocks.GetUnlock(myButton.scrollingButtonUnlock.upgrade, "Trait");
				int num7;
				if (unlock2 != null)
				{
					num7 = unlock2.cost3;
				}
				else
				{
					num7 = myButton.scrollingButtonUnlock.cost3;
				}
				if (this.agent.interactionHelper.interactionObjectReal.moneySuccess(Mathf.Abs(num7 * this.upgradeTraitAdjust)))
				{
					this.agent.usingAugmentationBooth = true;
					this.agent.statusEffects.AddTrait(myButton.scrollingButtonUnlock.upgrade);
					Debug.Log("UpgradeTrait: " + myButton.scrollingButtonUnlock.unlockName + " - " + myButton.scrollingButtonUnlock.upgrade);
					this.gc.audioHandler.Play(this.agent, "AddTrait");
					this.agent.mainGUI.HideScrollingMenuPersonal();
					this.agent.usingAugmentationBooth = false;
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else if (this.menuType == "RemoveTrait")
			{
				if (this.agent.interactionHelper.interactionObjectReal.moneySuccess(Mathf.Abs(myButton.scrollingButtonUnlock.cost3 * this.removeTraitAdjust)))
				{
					this.agent.usingAugmentationBooth = true;
					this.agent.statusEffects.RemoveTrait(myButton.scrollingButtonUnlock.unlockName);
					Debug.Log("RemoveTrait: " + myButton.scrollingButtonUnlock.unlockName);
					this.agent.mainGUI.HideScrollingMenuPersonal();
					this.agent.usingAugmentationBooth = false;
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else if (this.menuType == "ChangeTraitRandom")
			{
				List<Unlock> list = new List<Unlock>();
				if (myButton.scrollingButtonUnlock.isUpgrade)
				{
					for (int k = 0; k < this.gc.sessionDataBig.unlocks.Count; k++)
					{
						Unlock unlock3 = this.gc.sessionDataBig.unlocks[k];
						bool flag4 = true;
						if (unlock3.specialAbilities.Count > 0)
						{
							flag4 = false;
							foreach (string text2 in unlock3.specialAbilities)
							{
								if (this.agent.statusEffects.hasSpecialAbility(text2))
								{
									flag4 = true;
								}
							}
						}
						if (unlock3.isUpgrade && myButton.scrollingButtonUnlock.isUpgrade && !this.agent.statusEffects.hasTrait(unlock3.unlockName) && !unlock3.cantSwap && !unlock3.removal && flag4 && this.CanHaveSpecialAbility(unlock3))
						{
							list.Add(unlock3);
						}
					}
				}
				else if (myButton.scrollingButtonUnlock.cost3 < 0)
				{
					for (int l = 0; l < this.gc.sessionDataBig.traitUnlocksCharacterCreation.Count; l++)
					{
						Unlock unlock4 = this.gc.sessionDataBig.traitUnlocksCharacterCreation[l];
						bool flag5 = true;
						if (unlock4.specialAbilities.Count > 0)
						{
							flag5 = false;
							foreach (string text3 in unlock4.specialAbilities)
							{
								if (this.agent.statusEffects.hasSpecialAbility(text3))
								{
									flag5 = true;
								}
							}
						}
						if (unlock4.cost3 == myButton.scrollingButtonUnlock.cost3 && this.TraitOK(unlock4) && this.HasNoCancellations(unlock4) && unlock4.recommendations.Count == 0 && !unlock4.cantSwap && !unlock4.removal && flag5 && this.CanHaveSpecialAbility(unlock4))
						{
							list.Add(unlock4);
						}
					}
				}
				else
				{
					for (int m = 0; m < this.gc.sessionDataBig.traitUnlocks.Count; m++)
					{
						Unlock unlock5 = this.gc.sessionDataBig.traitUnlocks[m];
						bool flag6 = true;
						if (unlock5.specialAbilities.Count > 0)
						{
							flag6 = false;
							foreach (string text4 in unlock5.specialAbilities)
							{
								if (this.agent.statusEffects.hasSpecialAbility(text4))
								{
									flag6 = true;
								}
							}
						}
						if (unlock5.cost3 == myButton.scrollingButtonUnlock.cost3 && this.TraitOK(unlock5) && this.HasNoCancellations(unlock5) && !unlock5.cantSwap && !unlock5.removal && flag6 && this.CanHaveSpecialAbility(unlock5))
						{
							list.Add(unlock5);
						}
					}
				}
				int num8;
				if (myButton.scrollingButtonUnlock.cost3 < 0)
				{
					num8 = Mathf.Abs(myButton.scrollingButtonUnlock.cost3 * this.changeTraitRandomAdjustNegativeTrait);
				}
				else
				{
					num8 = Mathf.Abs(myButton.scrollingButtonUnlock.cost3 * this.changeTraitRandomAdjustPositiveTrait);
				}
				if (list.Count == 0)
				{
					this.agent.SayDialogue("CantChangeTraitRandomEquivalent");
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
				else if (this.agent.interactionHelper.interactionObjectReal.moneySuccess(num8))
				{
					this.agent.usingAugmentationBooth = true;
					Unlock unlock6 = list[global::UnityEngine.Random.Range(0, list.Count)];
					this.agent.statusEffects.RemoveTrait(myButton.scrollingButtonUnlock.unlockName);
					this.agent.statusEffects.AddTrait(unlock6.unlockName);
					Debug.Log("ChangeTrait: " + myButton.scrollingButtonUnlock.unlockName + " - " + unlock6.unlockName);
					this.gc.audioHandler.Play(this.agent, "AddTrait");
					this.agent.mainGUI.HideScrollingMenuPersonal();
					this.agent.usingAugmentationBooth = false;
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else if (this.menuType == "RewardConfigs" || this.menuType == "TraitConfigs" || this.menuType == "MutatorConfigs")
			{
				if (this.gc.playerAgent.controllerType == "Keyboard")
				{
					foreach (ButtonData buttonData7 in this.buttonsData)
					{
						buttonData7.scrollingHighlighted = false;
						buttonData7.highlightedSprite = this.solidObjectButton;
					}
					myButton.scrollingHighlighted = true;
					SpriteState spriteState8 = default(SpriteState);
					spriteState8.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState8;
					buttonData.scrollingHighlighted = true;
					buttonData.highlightedSprite = this.solidObjectButtonSelected;
					if (buttonData.scrollingButtonConfigName != "" && buttonData.scrollingButtonConfigName != null && buttonData.scrollingButtonConfigName != "Empty")
					{
						this.configInputField.text = buttonData.scrollingButtonConfigName;
					}
					else
					{
						this.configInputField.text = "";
					}
					this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(true);
					this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
					this.gc.audioHandler.Play(this.agent, "ClickButton");
				}
				else
				{
					this.PressedLoadConfigButton();
				}
			}
		}
		try
		{
			this.scrollerController.myScroller.RefreshActiveCellViews();
		}
		catch
		{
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
				return;
			}
			if (component.anchoredPosition.y > this.MaxDetailsScroll)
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
		if (myButton.scrollingButtonLevelFeeling != "" && myButton.scrollingButtonLevelFeeling != null)
		{
			this.detailsTitle.text = this.gc.nameDB.GetName("LevelFeeling" + myButton.scrollingButtonLevelFeeling + "_Name", "Interface");
			this.detailsText.text = this.gc.nameDB.GetName("LevelFeeling" + myButton.scrollingButtonLevelFeeling + "_Desc", "Description");
			this.detailsImage.gameObject.SetActive(false);
		}
		else if (myButton.scrollingButtonConfigName != "" && myButton.scrollingButtonConfigName != null)
		{
			bool flag = false;
			if (this.detailsTitle.text != myButton.scrollingButtonConfigName)
			{
				this.detailsTitle.text = myButton.scrollingButtonConfigName;
				flag = true;
			}
			if (this.menuType == "RewardConfigs")
			{
				string text = "";
				int i = 0;
				while (i < this.gc.saveConfigs.dataList.Count)
				{
					ConfigSaveData configSaveData = this.gc.saveConfigs.dataList[i];
					if ((configSaveData.configName == myButton.scrollingButtonConfigName && !this.gc.consoleVersion) || (i == myButton.scrollingButtonNum && this.gc.consoleVersion))
					{
						text = this.gc.nameDB.GetName("Remove", "Interface") + ":";
						if (configSaveData.activeElements.Count == 0)
						{
							text = text + "\n(" + this.gc.nameDB.GetName("None", "Interface") + ")";
							break;
						}
						for (int j = 0; j < configSaveData.activeElements.Count; j++)
						{
							text = text + "\n" + this.gc.nameDB.GetName(configSaveData.activeElements[j], "Item");
						}
						break;
					}
					else
					{
						i++;
					}
				}
				if (text != this.detailsText.text || flag)
				{
					this.detailsText.text = text;
					if (this.agent.controllerType != "Keyboard" && !this.gc.consoleVersion)
					{
						this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(true);
						this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
						if (myButton.scrollingButtonConfigName != "" && myButton.scrollingButtonConfigName != null && myButton.scrollingButtonConfigName != "Empty")
						{
							this.configInputField.text = myButton.scrollingButtonConfigName;
						}
						else
						{
							this.configInputField.text = "";
						}
					}
				}
			}
			else if (this.menuType == "TraitConfigs")
			{
				string text2 = "";
				int k = 0;
				while (k < this.gc.saveConfigs.dataList.Count)
				{
					ConfigSaveData configSaveData2 = this.gc.saveConfigs.dataList[k];
					if ((configSaveData2.configName == myButton.scrollingButtonConfigName && !this.gc.consoleVersion) || (k == myButton.scrollingButtonNum && this.gc.consoleVersion))
					{
						text2 = this.gc.nameDB.GetName("Remove", "Interface") + ":";
						if (configSaveData2.activeElements.Count == 0)
						{
							text2 = text2 + "\n(" + this.gc.nameDB.GetName("None", "Interface") + ")";
							break;
						}
						for (int l = 0; l < configSaveData2.activeElements.Count; l++)
						{
							text2 = text2 + "\n" + this.gc.nameDB.GetName(configSaveData2.activeElements[l], "StatusEffect");
						}
						break;
					}
					else
					{
						k++;
					}
				}
				if (text2 != this.detailsText.text || flag)
				{
					this.detailsText.text = text2;
					if (this.agent.controllerType != "Keyboard" && !this.gc.consoleVersion)
					{
						this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(true);
						this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
						if (myButton.scrollingButtonConfigName != "" && myButton.scrollingButtonConfigName != null && myButton.scrollingButtonConfigName != "Empty")
						{
							this.configInputField.text = myButton.scrollingButtonConfigName;
						}
						else
						{
							this.configInputField.text = "";
						}
					}
				}
			}
			else if (this.menuType == "MutatorConfigs")
			{
				string text3 = "";
				int m = 0;
				while (m < this.gc.saveConfigs.dataList.Count)
				{
					ConfigSaveData configSaveData3 = this.gc.saveConfigs.dataList[m];
					if ((configSaveData3.configName == myButton.scrollingButtonConfigName && !this.gc.consoleVersion) || (m == myButton.scrollingButtonNum && this.gc.consoleVersion))
					{
						text3 = this.gc.nameDB.GetName("Add", "Interface") + ":";
						if (configSaveData3.activeElements.Count == 0)
						{
							text3 = text3 + "\n(" + this.gc.nameDB.GetName("None", "Interface") + ")";
							break;
						}
						for (int n = 0; n < configSaveData3.activeElements.Count; n++)
						{
							if (configSaveData3.activeElements[n].Contains("NoD_"))
							{
								string text4 = Regex.Replace(configSaveData3.activeElements[n], "NoD_", "");
								text3 = string.Concat(new string[]
								{
									text3,
									"\n",
									this.gc.nameDB.GetName("Remove", "Interface"),
									" - ",
									this.gc.nameDB.GetName("LevelFeeling" + text4 + "_Name", "Interface")
								});
							}
							else
							{
								text3 = text3 + "\n" + this.gc.nameDB.GetName(configSaveData3.activeElements[n], "Unlock");
							}
						}
						break;
					}
					else
					{
						m++;
					}
				}
				if (text3 != this.detailsText.text || flag)
				{
					this.detailsText.text = text3;
					if (this.agent.controllerType != "Keyboard" && !this.gc.consoleVersion)
					{
						this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(true);
						this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(false);
						if (myButton.scrollingButtonConfigName != "" && myButton.scrollingButtonConfigName != null && myButton.scrollingButtonConfigName != "Empty")
						{
							this.configInputField.text = myButton.scrollingButtonConfigName;
						}
						else
						{
							this.configInputField.text = "";
						}
					}
				}
			}
			this.detailsImage.gameObject.SetActive(false);
		}
		else if (myButton.scrollingButtonAgentName != "" && myButton.scrollingButtonAgentName != null)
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
		else if (myButton.scrollingButtonTrait != null)
		{
			this.detailsTitle.text = this.gc.nameDB.GetName(myButton.scrollingButtonTrait.traitName, "StatusEffect");
			this.detailsText.text = this.gc.nameDB.GetName(myButton.scrollingButtonTrait.traitName, "Description");
			this.detailsImage.gameObject.SetActive(false);
		}
		else
		{
			if (myButton.scrollingButtonUnlock.unlockName.Contains("NoD_"))
			{
				string text5 = Regex.Replace(myButton.scrollingButtonUnlock.unlockName, "NoD_", "");
				this.detailsTitle.text = this.gc.nameDB.GetName("Remove", "Interface") + " - " + this.gc.nameDB.GetName("LevelFeeling" + text5 + "_Name", "Interface");
			}
			else
			{
				this.detailsTitle.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
			}
			if (myButton.scrollingButtonUnlock.unlockType == "Challenge")
			{
				if (myButton.scrollingButtonUnlock.unlockName.Contains("NoD_"))
				{
					Regex.Replace(myButton.scrollingButtonUnlock.unlockName, "NoD_", "");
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
					Text text6 = this.detailsText;
					text6.text = string.Concat(new string[]
					{
						text6.text,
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
					this.detailsText.text = "";
				}
			}
			else if ((myButton.scrollingButtonUnlock.unlockType == "Item" || myButton.scrollingButtonUnlock.unlockType == "Trait" || myButton.scrollingButtonUnlock.unlockType == "Loadout") && (!myButton.button.interactable || myButton.scrollingHighlighted3))
			{
				if (this.menuType == "FreeItems" && !myButton.scrollingButtonUnlock.unlocked && myButton.scrollingButtonUnlock.nowAvailable)
				{
					this.detailsTitle.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, "Item");
					this.detailsText.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, "Description");
					this.detailsImage.gameObject.SetActive(true);
					this.detailsImage.sprite = this.gr.itemDic[myButton.scrollingButtonUnlock.unlockName];
				}
				else
				{
					this.detailsTitle.text = "?????";
					this.detailsImage.gameObject.SetActive(false);
					this.detailsText.text = "<color=cyan>" + this.gc.nameDB.GetName("Prerequisites", "Unlock") + "\n</color>";
					foreach (string text7 in myButton.scrollingButtonUnlock.prerequisites)
					{
						bool flag2 = false;
						if (myButton.scrollingButtonUnlock.unlockType == "Item")
						{
							if (!this.gc.unlocks.IsUnlocked(text7, "Item"))
							{
								if (myButton.scrollingButtonUnlock.unlockType == "Item")
								{
									foreach (Unlock unlock in this.listUnlocks)
									{
										if (unlock.unlockName == text7 && !unlock.nowAvailable)
										{
											flag2 = true;
										}
									}
								}
								if (flag2)
								{
									Text text8 = this.detailsText;
									text8.text += "?????\n";
								}
								else if (myButton.scrollingButtonUnlock.unlockType == "Item")
								{
									Text text9 = this.detailsText;
									text9.text = text9.text + this.gc.nameDB.GetName(text7, "Item") + "\n";
								}
							}
						}
						else if (myButton.scrollingButtonUnlock.unlockType == "Loadout")
						{
							if (!this.gc.unlocks.IsUnlocked(text7, "Loadout"))
							{
								if (myButton.scrollingButtonUnlock.unlockType == "Loadout")
								{
									foreach (Unlock unlock2 in this.listUnlocks)
									{
										if (unlock2.unlockName == text7 && !unlock2.nowAvailable)
										{
											flag2 = true;
										}
									}
								}
								if (flag2)
								{
									Text text10 = this.detailsText;
									text10.text += "?????\n";
								}
								else if (myButton.scrollingButtonUnlock.unlockType == "Loadout")
								{
									Text text11 = this.detailsText;
									text11.text = text11.text + this.gc.nameDB.GetName(text7, "Item") + "\n";
								}
							}
						}
						else if (myButton.scrollingButtonUnlock.unlockType == "Trait" && !this.gc.unlocks.IsUnlocked(text7, "Trait"))
						{
							if (myButton.scrollingButtonUnlock.unlockType == "Trait")
							{
								foreach (Unlock unlock3 in this.gc.sessionDataBig.traitUnlocks)
								{
									if (unlock3.unlockName == text7 && !unlock3.nowAvailable)
									{
										flag2 = true;
									}
								}
							}
							if (flag2)
							{
								Text text12 = this.detailsText;
								text12.text += "?????\n";
							}
							else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
							{
								Text text13 = this.detailsText;
								text13.text = text13.text + this.gc.nameDB.GetName(text7, "StatusEffect") + "\n";
							}
						}
					}
				}
			}
		}
		this.curSelectedButtonNum = myButton.scrollingButtonNum;
		if (this.menuType == "FreeItems" && this.setInitialSelectedChildFreeItems)
		{
			this.curSelectedChildFreeItems = myButton.scrollingButtonNum;
		}
		this.curSelectedButton = myButton;
		if (this.agent.controllerType == "Gamepad")
		{
			if (!this.refreshing)
			{
				this.scrollBar.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
			}
			if ((this.menuType == "TraitUnlocks" || this.menuType == "Items") && !this.isPersonal)
			{
				if (myButton.scrollingButtonUnlock.unlocked)
				{
					if (myButton.scrollingButtonUnlock.notActive)
					{
						this.instructionText2.text = this.gc.nameDB.GetName("AddToPool", "Interface");
						return;
					}
					this.instructionText2.text = this.gc.nameDB.GetName("RemoveFromPool", "Interface");
					return;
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
		ButtonData buttonData = this.buttonsData[myButtonHelper.scrollingButtonNum];
		this.RefreshButtonText(buttonNum, myButtonHelper, buttonData);
	}

	public void RefreshButtonText(int buttonNum, ButtonData myButtonData)
	{
		this.RefreshButtonText(buttonNum, null, myButtonData);
	}

	public void RefreshButtonText(int buttonNum, ButtonHelper myButtonHelper, ButtonData myButtonData)
	{
		if (this.menuType == "Traits")
		{
			bool flag = false;
			if (this.smallTraitList[buttonNum] != null)
			{
				if (this.smallTraitList[buttonNum].specialAbilities.Count > 0 || this.smallTraitList[buttonNum].leadingTraits.Count > 0)
				{
					flag = true;
					if (myButtonData != null)
					{
						myButtonData.buttonText = "<color=yellow>" + this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect") + "</color>";
					}
				}
				else if (this.smallTraitList[buttonNum].isUpgrade)
				{
					flag = true;
					if (myButtonData != null)
					{
						myButtonData.buttonText = "<color=lime>" + this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect") + "</color>";
					}
				}
				else if (this.smallTraitList[buttonNum].unlockName == "EnduranceTrait" || this.smallTraitList[buttonNum].unlockName == "StrengthTrait" || this.smallTraitList[buttonNum].unlockName == "AccuracyTrait" || this.smallTraitList[buttonNum].unlockName == "SpeedTrait")
				{
					flag = true;
					if (myButtonData != null)
					{
						myButtonData.buttonText = "<color=cyan>" + this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect") + "</color>";
					}
				}
			}
			if (!flag && myButtonData != null)
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect");
			}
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
				if (myButtonData != null)
				{
					myButtonData.buttonText = string.Concat(new string[]
					{
						myButtonData.buttonText,
						" <color=yellow>#",
						(buttonNum + 1 + (this.agent.isPlayer - 1) * 5).ToString(),
						"</color> <color=cyan>(",
						num.ToString(),
						")</color>"
					});
					return;
				}
			}
		}
		else if (this.menuType == "Rewards")
		{
			if (myButtonData != null)
			{
				myButtonData.buttonText = this.smallRewardList[buttonNum].invItemRealName;
			}
			if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && (this.gc.sessionDataBig.twitchRewards || this.gc.twitchMode) && myButtonData != null)
			{
				myButtonData.buttonText = string.Concat(new string[]
				{
					myButtonData.buttonText,
					" <color=yellow>#",
					(buttonNum + 1).ToString(),
					"</color> <color=cyan>(",
					this.gc.twitchFunctions.voteCount[buttonNum].ToString(),
					")</color>"
				});
				return;
			}
		}
		else if (this.menuType == "LevelFeelings")
		{
			if (myButtonData != null)
			{
				myButtonData.buttonText = this.gc.nameDB.GetName("LevelFeeling" + myButtonData.scrollingButtonType + "_Name", "Interface");
			}
			if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && (this.gc.sessionDataBig.twitchLevelFeelings || this.gc.twitchMode) && myButtonData != null)
			{
				myButtonData.buttonText = string.Concat(new string[]
				{
					myButtonData.buttonText,
					" <color=yellow>#",
					(buttonNum + 1).ToString(),
					"</color> <color=cyan>(",
					this.gc.twitchFunctions.voteCount[buttonNum].ToString(),
					")</color>"
				});
			}
		}
	}

	private IEnumerator ShowMenuDelay(string newMenuType, Agent myAgent)
	{
		if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && this.twitchCountdownWasOn)
		{
			this.twitchCountdownWasOn = false;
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
		if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && this.twitchCountdownWasOn)
		{
			this.twitchCountdownWasOn = false;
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
		if ((this.gc.twitchMode || this.gc.sessionDataBig.twitchOn) && this.twitchCountdownWasOn)
		{
			this.twitchCountdownWasOn = false;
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
			this.twitchCountdownWasOn = false;
			mySeconds = 3;
		}
		while (Time.unscaledTime - secondsTime < (float)mySeconds)
		{
			yield return null;
		}
		Agent agent = this.agent;
		Quest twitchQuest = this.gc.quests.twitchQuest;
		InvItem scrollingButtonItem = myButton.scrollingButtonItem;
		if (!this.gc.quests.AgentHasSpaceForReward(agent, twitchQuest))
		{
			if (myButton.scrollingButtonItem != null)
			{
				agent.inventory.DropNewItem(scrollingButtonItem);
			}
		}
		else if (myButton.scrollingButtonItem != null)
		{
			agent.inventory.AddItem(scrollingButtonItem.invItemName, scrollingButtonItem.invItemCount);
			scrollingButtonItem.ShowPickingUpText(agent);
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
							this.scrollBar.value = Mathf.Clamp01(this.scrollBar.value - this.yOffset / ((this.numButtons - this.numButtonsOnScreen) * this.yOffset) * 2f);
						}
						else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
						{
							this.scrollBar.value = Mathf.Clamp01(this.scrollBar.value + this.yOffset / ((this.numButtons - this.numButtonsOnScreen) * this.yOffset) * 2f);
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
							int newButtonNum = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtons - 1);
							if (this.usingEfficientScroller)
							{
								this.refreshing = true;
								this.scrollBar.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
								yield return null;
								try
								{
									this.agent.mainGUI.curSelected = this.scrollerController.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
								}
								catch
								{
									Debug.LogError("ScrollingMenu PageDown Error");
								}
								this.refreshing = false;
							}
							this.agent.mainGUI.curSelectedChild = newButtonNum;
						}
						else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
						{
							int newButtonNum = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtons - 1);
							if (this.usingEfficientScroller)
							{
								this.refreshing = true;
								this.scrollBar.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
								yield return null;
								try
								{
									this.agent.mainGUI.curSelected = this.scrollerController.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
								}
								catch
								{
									Debug.LogError("ScrollingMenu PageUp Error");
								}
								this.refreshing = false;
							}
							this.agent.mainGUI.curSelectedChild = newButtonNum;
						}
					}
				}
				else if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					int num;
					for (int newButtonNum = 0; newButtonNum < this.gc.playerAgentList.Count; newButtonNum = num + 1)
					{
						Agent agent = this.gc.playerAgentList[newButtonNum];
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
									int newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtons - 1);
									if (this.usingEfficientScroller)
									{
										this.refreshing = true;
										if (this.scrollerController.myScroller.GetCellViewAtDataIndex(newButtonNum2) == null)
										{
											this.scrollBar.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
										}
										yield return null;
										try
										{
											this.agent.mainGUI.curSelected = this.scrollerController.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
										}
										catch
										{
											Debug.LogError("ScrollingMenu PageDown Error");
										}
										this.refreshing = false;
									}
									this.agent.mainGUI.curSelectedChild = newButtonNum2;
								}
								else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
								{
									int newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtons - 1);
									if (this.usingEfficientScroller)
									{
										this.refreshing = true;
										if (this.scrollerController.myScroller.GetCellViewAtDataIndex(newButtonNum2) == null)
										{
											this.scrollBar.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtons - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
										}
										yield return null;
										try
										{
											this.agent.mainGUI.curSelected = this.scrollerController.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
										}
										catch
										{
											Debug.LogError("ScrollingMenu PageUp Error");
										}
										this.refreshing = false;
									}
									this.agent.mainGUI.curSelectedChild = newButtonNum2;
								}
							}
						}
						num = newButtonNum;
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
				float num2 = this.twitchCountdown;
				float num3 = (float)this.twitchCountdownLimit;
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
			num2 = global::UnityEngine.Random.Range(0, this.buttonsData.Count);
		}
		else
		{
			num2 = num;
		}
		this.PushedButton(this.scrollerController.myScroller.GetCellViewAtDataIndex(num2).GetComponent<ButtonHelper>());
	}

	public void ShowAgentStats(string mySlotAgentType)
	{
		Agent component = GameObject.Find("DummyAgent").GetComponent<Agent>();
		component.agentHitboxScript.canHaveFacialHair = false;
		component.inventory.DestroyAllItems();
		component.inventory.startingHeadPiece = "";
		component.inventory.equippedSpecialAbility = null;
		component.inventory.defaultArmorHead = null;
		component.inventory.equippedArmor = null;
		component.inventory.equippedArmorHead = null;
		component.agentName = mySlotAgentType;
		component.statusEffects.TraitList.Clear();
		component.SetupAgentStats("");
		this.detailsText.text = string.Concat(new string[]
		{
			"<color=yellow>- ",
			this.gc.nameDB.GetName("Stats", "Interface"),
			" - </color>\n",
			this.gc.nameDB.GetName("Endurance", "Interface"),
			": ",
			(component.enduranceStatMod + 1).ToString(),
			"/4\n",
			this.gc.nameDB.GetName("Strength", "Interface"),
			": ",
			(component.strengthStatMod + 1).ToString(),
			"/4\n",
			this.gc.nameDB.GetName("Accuracy", "Interface"),
			": ",
			(component.accuracyStatMod + 1).ToString(),
			"/4\n",
			this.gc.nameDB.GetName("Speed", "Interface"),
			": ",
			(component.speedStatMod + 1).ToString(),
			"/4\n"
		});
		if (component.inventory.equippedSpecialAbility != null)
		{
			Text text = this.detailsText;
			text.text = text.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " - </color>\n";
			Text text2 = this.detailsText;
			text2.text = string.Concat(new string[]
			{
				text2.text,
				"<color=cyan>",
				this.gc.nameDB.GetName(component.inventory.equippedSpecialAbility.invItemName, "Item"),
				"</color>\n<color=white>",
				this.gc.nameDB.GetName(component.inventory.equippedSpecialAbility.invItemName, "Description"),
				"</color>\n"
			});
		}
		Text text3 = this.detailsText;
		text3.text = text3.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " - </color>\n";
		foreach (Trait trait in component.statusEffects.TraitList)
		{
			Text text2 = this.detailsText;
			text2.text = string.Concat(new string[]
			{
				text2.text,
				"<color=cyan>",
				this.gc.nameDB.GetName(trait.traitName, "StatusEffect"),
				"</color>\n<color=white>",
				this.gc.nameDB.GetName(trait.traitName, "Description"),
				"</color>\n"
			});
		}
		Text text4 = this.detailsText;
		text4.text = text4.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " - </color>\n";
		foreach (InvItem invItem in component.inventory.InvItemList)
		{
			if (invItem.invItemName != null)
			{
				Text text5 = this.detailsText;
				text5.text += invItem.invItemRealName;
				if (invItem.invItemCount > 1 && invItem.itemType != "WeaponProjectile" && invItem.itemType != "WeaponMelee" && !invItem.isArmor && !invItem.isArmorHead)
				{
					Text text6 = this.detailsText;
					text6.text = text6.text + " (" + invItem.invItemCount.ToString() + ")\n";
				}
				else
				{
					Text text7 = this.detailsText;
					text7.text += "\n";
				}
			}
		}
	}

	public void PressedLoadConfigButton()
	{
		if (this.gc.consoleVersion)
		{
			for (int i = 0; i < this.buttonsData.Count; i++)
			{
				if (i == this.curSelectedButton.scrollingButtonNum)
				{
					this.gc.saveConfigs.LoadElements(this.gc.saveConfigs.dataList[i].activeElements);
					this.agent.mainGUI.HideScrollingMenu();
					return;
				}
			}
			return;
		}
		string text = "";
		foreach (ButtonData buttonData in this.buttonsData)
		{
			if (this.agent.controllerType == "Keyboard")
			{
				if (buttonData.scrollingHighlighted)
				{
					text = buttonData.scrollingButtonConfigName;
					break;
				}
			}
			else if (buttonData.scrollingButtonConfigName == this.configInputField.text)
			{
				text = buttonData.scrollingButtonConfigName;
				break;
			}
		}
		if (text != "")
		{
			this.gc.saveConfigs.LoadConfig(text, false);
			this.agent.mainGUI.HideScrollingMenu();
			return;
		}
		this.gc.audioHandler.Play(this.agent, "CantDo");
	}

	public void PressedSaveConfigButton()
	{
		if (this.gc.consoleVersion)
		{
			for (int i = 0; i < this.buttonsData.Count; i++)
			{
				if (i == this.curSelectedButton.scrollingButtonNum)
				{
					this.gc.saveConfigs.SaveElements(null, i);
					this.agent.mainGUI.HideScrollingMenu();
					return;
				}
			}
			return;
		}
		if (this.configInputField.text != "" && this.configInputField.text != null)
		{
			this.gc.saveConfigs.nameChosen = this.configInputField.text;
			this.gc.saveConfigs.SaveConfig();
			this.agent.mainGUI.HideScrollingMenu();
			return;
		}
		this.gc.audioHandler.Play(this.agent, "CantDo");
	}

	public void PressedDeleteConfigButton()
	{
		string text = "";
		foreach (ButtonData buttonData in this.buttonsData)
		{
			if (this.agent.controllerType == "Keyboard")
			{
				if (buttonData.scrollingHighlighted)
				{
					text = buttonData.scrollingButtonConfigName;
					break;
				}
			}
			else if (buttonData.scrollingButtonConfigName == this.configInputField.text)
			{
				text = buttonData.scrollingButtonConfigName;
				break;
			}
		}
		if (text != "" && text != "Empty")
		{
			this.configButtons.transform.Find("DeleteConfigButton").GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			this.configButtons.transform.Find("DeleteConfigButton").gameObject.SetActive(false);
			this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.SetActive(true);
			if (this.agent.controllerType != "Keyboard")
			{
				this.gc.audioHandler.Play(this.gc.playerAgent, "ClickButton");
				return;
			}
		}
		else
		{
			this.gc.audioHandler.Play(this.agent, "CantDo");
		}
	}

	public void PressedReallyDeleteConfigButton()
	{
		string text = "";
		foreach (ButtonData buttonData in this.buttonsData)
		{
			if (this.agent.controllerType == "Keyboard")
			{
				if (buttonData.scrollingHighlighted)
				{
					text = buttonData.scrollingButtonConfigName;
					break;
				}
			}
			else if (buttonData.scrollingButtonConfigName == this.configInputField.text)
			{
				text = buttonData.scrollingButtonConfigName;
				break;
			}
		}
		if (text != "" && text != "Empty")
		{
			string text2 = this.menuType;
			this.gc.saveConfigs.curDeleting = text;
			this.gc.saveConfigs.DeleteConfigData();
			this.agent.mainGUI.HideScrollingMenu();
			this.agent.mainGUI.ShowScrollingMenu(text2, this.agent, this.agent);
			return;
		}
		this.gc.audioHandler.Play(this.agent, "CantDo");
	}

	public void ConfigTextChanged()
	{
		if (this.gc.linuxVersion)
		{
			this.configInputField.text = this.gc.linuxFixString(this.configInputField.text);
		}
	}

	public void ConfigFinishedEntry()
	{
		base.StartCoroutine(this.ConfigFinishedEntry2());
	}

	private IEnumerator ConfigFinishedEntry2()
	{
		yield return null;
		if (this.gc.mainGUI.openedScrollingMenu)
		{
			this.gc.mainGUI.setSeedScript.setSeedInputField.Select();
			this.configInputField.Select();
			this.configInputField.Select();
		}
		yield break;
	}

	private void Update()
	{
		if ((this.menuType == "RewardConfigs" || this.menuType == "TraitConfigs" || this.menuType == "MutatorConfigs") && (this.gc.playerAgent.mainGUI.openedScrollingMenu || this.gc.playerAgent.mainGUI.openedScrollingMenuPersonal))
		{
			if (this.gc.playerControl.pressButtonDown("UIExtra2", this.gc.playerAgent) && this.gc.playerAgent.controllerType != "Keyboard")
			{
				this.PressedSaveConfigButton();
				return;
			}
			if (this.gc.playerControl.pressButtonDown("UIExtra", this.gc.playerAgent) && this.gc.playerAgent.controllerType != "Keyboard" && !this.gc.consoleVersion)
			{
				if (this.configButtons.transform.Find("ReallyDeleteConfigButton").gameObject.activeSelf)
				{
					this.PressedReallyDeleteConfigButton();
					return;
				}
				this.PressedDeleteConfigButton();
				return;
			}
			else if (this.gc.playerControl.pressButtonDown("StatsJ", this.gc.playerAgent) && this.gc.playerAgent.controllerType != "Keyboard")
			{
				this.gc.menuGUI.virtualKeyboardType = "EnterFileName";
				this.gc.menuGUI.AccessVirtualKeyboard();
			}
		}
	}
}
