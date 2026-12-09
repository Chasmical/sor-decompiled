using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.UI;

public class CharacterCreation : MonoBehaviour
{
	public GameController gc;

	public GameObject go;

	public Transform tr;

	public Agent agent;

	public string menuType;

	public PlayfieldObject otherObject;

	public float timeOnMenu;

	public bool canPressButtons;

	public Text titleText;

	public Transform characterName;

	public Transform characterDescription;

	public Transform attributesMenu;

	public Transform traitsMenu;

	public Transform itemsMenu;

	public Transform menuSelector;

	public Transform basicDetails;

	public Transform appearance;

	public Transform abilitiesMenu;

	public Transform pointTally;

	public GameObject contentTraits;

	public ScrollRect scrollViewTraits;

	public Scrollbar scrollBarTraits;

	public Scrollbar scrollBarDetailsTraits;

	public GameObject contentItems;

	public ScrollRect scrollViewItems;

	public Scrollbar scrollBarItems;

	public Scrollbar scrollBarDetailsItems;

	public GameObject contentAbilities;

	public ScrollRect scrollViewAbilities;

	public Scrollbar scrollBarAbilities;

	public Scrollbar scrollBarDetailsAbilities;

	public GameObject detailsAttributes;

	public Text detailsTitleAttributes;

	public Text detailsTextAttributes;

	public GameObject detailsTraits;

	public Text detailsTitleTraits;

	public Text detailsTextTraits;

	public Image detailsImageTraits;

	public GameObject detailsItems;

	public Text detailsTitleItems;

	public Text detailsTextItems;

	public Image detailsImageItems;

	public GameObject detailsAbilities;

	public Text detailsTitleAbilities;

	public Text detailsTextAbilities;

	public Image detailsImageAbilities;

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

	public Text pointTallyText;

	public GameObject controlInstructions;

	public GameObject scrollingMenuButtonGo;

	public ButtonHelper scrollingMenuButton;

	public List<ButtonHelper> buttonsTraits = new List<ButtonHelper>();

	public List<ButtonHelper> buttonsItems = new List<ButtonHelper>();

	public List<ButtonHelper> buttonsAbilities = new List<ButtonHelper>();

	public float yOffset;

	public float numButtonsTraits;

	public float numButtonsItems;

	public float numButtonsAbilities;

	public float numButtonsOnScreen;

	public float totalSizeTraits;

	public float totalSizeItems;

	public float totalSizeAbilities;

	public ButtonHelper curSelectedButton;

	public int curSelectedButtonNum;

	public int twitchButtonNum;

	public bool twitchCountdownOn;

	public float twitchCountdown;

	public int twitchCountdownLimit;

	public List<GameObject> buttonCacheTraits = new List<GameObject>();

	public List<GameObject> buttonCacheItems = new List<GameObject>();

	public List<GameObject> buttonCacheAbilities = new List<GameObject>();

	public bool isPersonal;

	public bool justOpened;

	public bool hasSetupLoadouts;

	public bool loadingLoadouts;

	public NuggetSlot nuggetSlot;

	public List<Unlock> listUnlocksTraits = new List<Unlock>();

	public List<Unlock> listUnlocksItems = new List<Unlock>();

	public List<Unlock> listUnlocksAbilities = new List<Unlock>();

	public List<Unlock> traitsChosen = new List<Unlock>();

	public List<Unlock> itemsChosen = new List<Unlock>();

	public InputField characterNameField;

	public InputField descriptionField;

	public Text menuSelectorText;

	public Text enduranceTextAmount;

	public Text strengthTextAmount;

	public Text accuracyTextAmount;

	public Text speedTextAmount;

	public int endurance;

	public int strength;

	public int accuracy;

	public int speed;

	public string bodyType;

	public string bodyColor;

	public string hairType;

	public string hairColor;

	public string facialHair;

	public string skinColor;

	public string legsColor;

	public Text bodyTypeText;

	public Text bodyColorText;

	public Text hairTypeText;

	public Text hairColorText;

	public Text facialHairText;

	public Text skinColorText;

	public Text legsColorText;

	public string abilityChosen;

	public string nameChosen;

	public string descriptionChosen;

	public int availablePoints;

	public GameObject slotAgent;

	public Agent dummyAgent;

	public List<string> bodyTypes = new List<string>();

	public List<string> bodyColors = new List<string>();

	public List<string> hairTypes = new List<string>();

	public List<string> facialHairTypes = new List<string>();

	public List<string> hairColors = new List<string>();

	public List<string> skinColors = new List<string>();

	public List<string> legsColors = new List<string>();

	public string selectedSpace;

	private bool needSave;

	private bool openedAlready;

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
		this.tr = base.transform;
		this.titleText = this.tr.Find("CharacterCreationTitle").GetComponent<Text>();
		this.menuSelector = this.tr.Find("MenuSelector").transform;
		this.menuSelectorText = this.menuSelector.Find("Text2").GetComponent<Text>();
		this.attributesMenu = this.tr.Find("Attributes");
		this.traitsMenu = this.tr.Find("TraitSelection");
		this.itemsMenu = this.tr.Find("ItemSelection");
		this.basicDetails = this.tr.Find("BasicDetails");
		this.appearance = this.tr.Find("Appearance");
		this.enduranceTextAmount = this.attributesMenu.Find("Endurance").Find("Text2").GetComponent<Text>();
		this.strengthTextAmount = this.attributesMenu.Find("Strength").Find("Text2").GetComponent<Text>();
		this.accuracyTextAmount = this.attributesMenu.Find("Accuracy").Find("Text2").GetComponent<Text>();
		this.speedTextAmount = this.attributesMenu.Find("Speed").Find("Text2").GetComponent<Text>();
		this.bodyTypeText = this.appearance.Find("BodyType").Find("Text2").GetComponent<Text>();
		this.bodyColorText = this.appearance.Find("BodyColor").Find("Text2").GetComponent<Text>();
		this.hairTypeText = this.appearance.Find("HairType").Find("Text2").GetComponent<Text>();
		this.hairColorText = this.appearance.Find("HairColor").Find("Text2").GetComponent<Text>();
		this.facialHairText = this.appearance.Find("FacialHair").Find("Text2").GetComponent<Text>();
		this.skinColorText = this.appearance.Find("SkinColor").Find("Text2").GetComponent<Text>();
		this.legsColorText = this.appearance.Find("LegsColor").Find("Text2").GetComponent<Text>();
		this.characterName = this.basicDetails.Find("CharacterName");
		this.characterDescription = this.basicDetails.Find("CharacterDescription");
		this.characterNameField = this.basicDetails.Find("CharacterName").transform.Find("CharacterNameField").GetComponent<InputField>();
		this.descriptionField = this.basicDetails.Find("CharacterDescription").transform.Find("DescriptionField").GetComponent<InputField>();
		this.abilitiesMenu = this.tr.Find("AbilitiesSelection");
		this.scrollViewTraits = this.traitsMenu.Find("ScrollView").GetComponent<ScrollRect>();
		this.contentTraits = this.scrollViewTraits.transform.Find("Content").gameObject;
		this.scrollBarTraits = this.traitsMenu.Find("Scrollbar").GetComponent<Scrollbar>();
		this.scrollViewItems = this.itemsMenu.Find("ScrollView").GetComponent<ScrollRect>();
		this.contentItems = this.scrollViewItems.transform.Find("Content").gameObject;
		this.scrollBarItems = this.itemsMenu.Find("Scrollbar").GetComponent<Scrollbar>();
		this.scrollViewAbilities = this.abilitiesMenu.Find("ScrollView").GetComponent<ScrollRect>();
		this.contentAbilities = this.scrollViewAbilities.transform.Find("Content").gameObject;
		this.scrollBarAbilities = this.abilitiesMenu.Find("Scrollbar").GetComponent<Scrollbar>();
		this.slotAgent = this.appearance.Find("CharacterCreationBigSlot").transform.Find("SlotAgent").gameObject;
		if (base.name.Contains("Personal"))
		{
			this.isPersonal = true;
		}
		if (this.isPersonal)
		{
			this.scrollBarDetailsTraits = this.tr.Find("ScrollbarDetails").GetComponent<Scrollbar>();
			this.controlInstructions = this.tr.Find("ControlInstructions").gameObject;
		}
		this.detailsAttributes = this.attributesMenu.Find("Details").gameObject;
		this.detailsTitleAttributes = this.detailsAttributes.transform.Find("DetailsTitle").GetComponent<Text>();
		this.detailsTextAttributes = this.detailsAttributes.transform.Find("DetailsText").GetComponent<Text>();
		this.detailsTraits = this.traitsMenu.Find("Details").gameObject;
		this.detailsTitleTraits = this.detailsTraits.transform.Find("DetailsTitle").GetComponent<Text>();
		this.detailsTextTraits = this.detailsTraits.transform.Find("DetailsText").GetComponent<Text>();
		this.detailsImageTraits = this.detailsTraits.transform.Find("DetailsImage").GetComponent<Image>();
		this.detailsItems = this.itemsMenu.Find("Details").gameObject;
		this.detailsTitleItems = this.detailsItems.transform.Find("DetailsTitle").GetComponent<Text>();
		this.detailsTextItems = this.detailsItems.transform.Find("DetailsText").GetComponent<Text>();
		this.detailsImageItems = this.detailsItems.transform.Find("DetailsImage").GetComponent<Image>();
		this.detailsAbilities = this.abilitiesMenu.Find("Details").gameObject;
		this.detailsTitleAbilities = this.detailsAbilities.transform.Find("DetailsTitle").GetComponent<Text>();
		this.detailsTextAbilities = this.detailsAbilities.transform.Find("DetailsText").GetComponent<Text>();
		this.detailsImageAbilities = this.detailsAbilities.transform.Find("DetailsImage").GetComponent<Image>();
		this.instructionText = this.tr.Find("InstructionText").transform;
		this.instructionTextMain = this.tr.Find("InstructionTextMain").GetComponent<Text>();
		this.instructionText1 = this.instructionText.Find("InstructionText1").GetComponent<Text>();
		this.instructionText2 = this.instructionText.Find("InstructionText2").GetComponent<Text>();
		this.instructionText3 = this.instructionText.Find("InstructionText3").GetComponent<Text>();
		this.instructionTextImage1 = this.instructionText.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage2 = this.instructionText.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage3 = this.instructionText.Find("InstructionTextImage3").GetComponent<Image>();
		this.instructionTextImage4 = this.instructionText.Find("InstructionTextImage4").GetComponent<Image>();
		this.pointTally = this.tr.Find("PointTally").transform;
		this.pointTallyText = this.pointTally.Find("DetailsText").GetComponent<Text>();
		if (this.isPersonal)
		{
			this.instructionText4 = this.instructionText.Find("InstructionText4").GetComponent<Text>();
			this.instructionTextImage5 = this.instructionText.Find("InstructionTextImage5").GetComponent<Image>();
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese")
		{
			this.detailsTextTraits.resizeTextForBestFit = false;
			this.detailsTextItems.resizeTextForBestFit = false;
			this.detailsTextAbilities.resizeTextForBestFit = false;
		}
		this.nuggetSlot = this.tr.Find("NuggetSlot").GetComponent<NuggetSlot>();
		this.yOffset = 46f;
		this.numButtonsOnScreen = 12f;
		this.canPressButtons = true;
		for (int i = 0; i < 100; i++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
			this.buttonCacheTraits.Add(gameObject);
			gameObject.transform.SetParent(this.contentTraits.transform);
			gameObject.SetActive(false);
		}
		for (int j = 0; j < 100; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
			this.buttonCacheItems.Add(gameObject2);
			gameObject2.transform.SetParent(this.contentItems.transform);
			gameObject2.SetActive(false);
		}
		for (int k = 0; k < 100; k++)
		{
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
			this.buttonCacheAbilities.Add(gameObject3);
			gameObject3.transform.SetParent(this.contentAbilities.transform);
			gameObject3.SetActive(false);
		}
		this.menuType = "CharacterCreation";
		this.bodyTypes.Add("Assassin");
		this.bodyTypes.Add("Athlete");
		this.bodyTypes.Add("Bartender");
		this.bodyTypes.Add("Bouncer");
		this.bodyTypes.Add("Businessman");
		this.bodyTypes.Add("Cannibal");
		this.bodyTypes.Add("Comedian");
		this.bodyTypes.Add("Cop");
		this.bodyTypes.Add("Doctor");
		this.bodyTypes.Add("DrugDealer");
		this.bodyTypes.Add("Gangbanger");
		this.bodyTypes.Add("Generic");
		this.bodyTypes.Add("Gorilla");
		this.bodyTypes.Add("Guard");
		this.bodyTypes.Add("Hacker");
		this.bodyTypes.Add("Hobo");
		this.bodyTypes.Add("OfficeDrone");
		this.bodyTypes.Add("ResistanceLeader");
		this.bodyTypes.Add("G_Robot");
		this.bodyTypes.Add("Scientist");
		this.bodyTypes.Add("ShapeShifter");
		this.bodyTypes.Add("Shopkeeper");
		this.bodyTypes.Add("Slave");
		this.bodyTypes.Add("Slavemaster");
		this.bodyTypes.Add("Soldier");
		this.bodyTypes.Add("Thief");
		this.bodyTypes.Add("Vampire");
		this.bodyTypes.Add("WerewolfB");
		this.bodyTypes.Add("Worker");
		this.bodyTypes.Add("Wrestler");
		this.bodyTypes.Add("G_Zombie");
		this.bodyTypes.Add("G_Assassin");
		this.bodyTypes.Add("G_Athlete");
		this.bodyTypes.Add("G_Bartender");
		this.bodyTypes.Add("G_Bouncer");
		this.bodyTypes.Add("G_Businessman");
		this.bodyTypes.Add("G_Cannibal");
		this.bodyTypes.Add("G_Comedian");
		this.bodyTypes.Add("G_Cop");
		this.bodyTypes.Add("G_Doctor");
		this.bodyTypes.Add("G_DrugDealer");
		this.bodyTypes.Add("G_Gangbanger");
		this.bodyTypes.Add("G_Generic");
		this.bodyTypes.Add("G_Gorilla");
		this.bodyTypes.Add("G_Guard");
		this.bodyTypes.Add("G_Hacker");
		this.bodyTypes.Add("G_Hobo");
		this.bodyTypes.Add("G_OfficeDrone");
		this.bodyTypes.Add("G_ResistanceLeader");
		this.bodyTypes.Add("G_Robot");
		this.bodyTypes.Add("G_Scientist");
		this.bodyTypes.Add("ShapeShifter");
		this.bodyTypes.Add("G_Shopkeeper");
		this.bodyTypes.Add("G_Slave");
		this.bodyTypes.Add("G_Slavemaster");
		this.bodyTypes.Add("G_Soldier");
		this.bodyTypes.Add("G_Thief");
		this.bodyTypes.Add("G_Vampire");
		this.bodyTypes.Add("G_WerewolfB");
		this.bodyTypes.Add("G_Worker");
		this.bodyTypes.Add("G_Wrestler");
		this.bodyColors.Add("White");
		this.bodyColors.Add("Black");
		this.bodyColors.Add("Grey");
		this.bodyColors.Add("Brown");
		this.bodyColors.Add("Blonde");
		this.bodyColors.Add("Orange");
		this.bodyColors.Add("Red");
		this.bodyColors.Add("Green");
		this.bodyColors.Add("Blue");
		this.bodyColors.Add("Purple");
		this.bodyColors.Add("Pink");
		this.bodyColors.Add("SuperPaleSkin");
		this.bodyColors.Add("PaleSkin");
		this.bodyColors.Add("WhiteSkin");
		this.bodyColors.Add("PinkSkin");
		this.bodyColors.Add("GoldSkin");
		this.bodyColors.Add("MixedSkin");
		this.bodyColors.Add("LightBlackSkin");
		this.bodyColors.Add("BlackSkin");
		this.bodyColors.Add("GorillaSkin");
		this.bodyColors.Add("WerewolfSkin");
		this.bodyColors.Add("ZombieSkin1");
		this.bodyColors.Add("ZombieSkin2");
		this.hairTypes.Add("Afro");
		this.hairTypes.Add("Bald");
		this.hairTypes.Add("Balding");
		this.hairTypes.Add("BangsLong");
		this.hairTypes.Add("BangsMedium");
		this.hairTypes.Add("Curtains");
		this.hairTypes.Add("Cutoff");
		this.hairTypes.Add("FlatLong");
		this.hairTypes.Add("Leia");
		this.hairTypes.Add("HoboBeard");
		this.hairTypes.Add("MessyLong");
		this.hairTypes.Add("Military");
		this.hairTypes.Add("Mohawk");
		this.hairTypes.Add("Normal");
		this.hairTypes.Add("NormalHigh");
		this.hairTypes.Add("Pompadour");
		this.hairTypes.Add("Ponytail");
		this.hairTypes.Add("PuffyLong");
		this.hairTypes.Add("PuffyShort");
		this.hairTypes.Add("Sidewinder");
		this.hairTypes.Add("Spiky");
		this.hairTypes.Add("SpikyShort");
		this.hairTypes.Add("Suave");
		this.hairTypes.Add("Wave");
		this.hairTypes.Add("SlavemasterMask");
		this.hairTypes.Add("AssassinMask");
		this.hairTypes.Add("Hoodie");
		this.hairTypes.Add("GorillaHead");
		this.hairTypes.Add("RobotHead");
		this.hairTypes.Add("WerewolfHead");
		this.facialHairTypes.Add("None");
		this.facialHairTypes.Add("Mustache");
		this.facialHairTypes.Add("MustacheCircus");
		this.facialHairTypes.Add("MustacheRedneck");
		this.facialHairTypes.Add("Beard");
		this.hairColors.Add("Brown");
		this.hairColors.Add("Black");
		this.hairColors.Add("Blonde");
		this.hairColors.Add("Orange");
		this.hairColors.Add("Grey");
		this.hairColors.Add("Red");
		this.hairColors.Add("Green");
		this.hairColors.Add("Purple");
		this.hairColors.Add("Pink");
		this.hairColors.Add("Blue");
		this.skinColors.Add("SuperPaleSkin");
		this.skinColors.Add("PaleSkin");
		this.skinColors.Add("WhiteSkin");
		this.skinColors.Add("PinkSkin");
		this.skinColors.Add("GoldSkin");
		this.skinColors.Add("MixedSkin");
		this.skinColors.Add("LightBlackSkin");
		this.skinColors.Add("BlackSkin");
		this.skinColors.Add("GorillaSkin");
		this.skinColors.Add("WerewolfSkin");
		this.skinColors.Add("ZombieSkin1");
		this.skinColors.Add("ZombieSkin2");
		this.legsColors.Add("White");
		this.legsColors.Add("Black");
		this.legsColors.Add("Grey");
		this.legsColors.Add("Brown");
		this.legsColors.Add("Blonde");
		this.legsColors.Add("Orange");
		this.legsColors.Add("Red");
		this.legsColors.Add("Green");
		this.legsColors.Add("Blue");
		this.legsColors.Add("Purple");
		this.legsColors.Add("Pink");
		this.legsColors.Add("SuperPaleSkin");
		this.legsColors.Add("PaleSkin");
		this.legsColors.Add("WhiteSkin");
		this.legsColors.Add("PinkSkin");
		this.legsColors.Add("GoldSkin");
		this.legsColors.Add("MixedSkin");
		this.legsColors.Add("LightBlackSkin");
		this.legsColors.Add("BlackSkin");
		this.legsColors.Add("GorillaSkin");
		this.legsColors.Add("WerewolfSkin");
		this.legsColors.Add("ZombieSkin1");
		this.legsColors.Add("ZombieSkin2");
	}

	private IEnumerator JustOpenedYield()
	{
		yield return null;
		this.justOpened = false;
		yield break;
	}

	public bool CanHaveTrait(Unlock myUnlock)
	{
		return !myUnlock.notOnClient || this.gc.serverPlayer;
	}

	public void CreatePointTallyText()
	{
		this.pointTallyText.text = string.Empty;
		if (this.nameChosen == string.Empty || this.nameChosen == null)
		{
			Text text = this.pointTallyText;
			text.text = text.text + "<color=yellow>(" + this.gc.nameDB.GetName("Unnamed", "Interface") + ")</color>";
		}
		else
		{
			Text text2 = this.pointTallyText;
			text2.text = text2.text + "<color=yellow>" + this.nameChosen + "</color>";
		}
		Text text3 = this.pointTallyText;
		text3.text += "\n\n";
		Text text4 = this.pointTallyText;
		string text5 = text4.text;
		text4.text = string.Concat(new object[]
		{
			text5,
			this.gc.nameDB.GetName("TotalPoints", "Interface"),
			": ",
			this.availablePoints,
			" / ",
			30,
			"\n\n"
		});
		Text text6 = this.pointTallyText;
		text5 = text6.text;
		text6.text = string.Concat(new object[]
		{
			text5,
			"<color=yellow>- ",
			this.gc.nameDB.GetName("Stats", "Interface"),
			" - </color>\n",
			this.gc.nameDB.GetName("Endurance", "Interface"),
			": ",
			this.endurance + 1,
			"/4\n",
			this.gc.nameDB.GetName("Strength", "Interface"),
			": ",
			this.strength + 1,
			"/4\n",
			this.gc.nameDB.GetName("Accuracy", "Interface"),
			": ",
			this.accuracy + 1,
			"/4\n",
			this.gc.nameDB.GetName("Speed", "Interface"),
			": ",
			this.speed + 1,
			"/4\n"
		});
		if (this.abilityChosen != null && this.abilityChosen != string.Empty)
		{
			Text text7 = this.pointTallyText;
			text7.text = text7.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " - </color>\n";
			Text text8 = this.pointTallyText;
			text8.text = text8.text + "<color=cyan>" + this.gc.nameDB.GetName(this.abilityChosen, "Item") + "</color>\n";
		}
		if (this.traitsChosen.Count > 0)
		{
			Text text9 = this.pointTallyText;
			text9.text = text9.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " - </color>\n";
		}
		foreach (Unlock unlock in this.traitsChosen)
		{
			Text text10 = this.pointTallyText;
			text5 = text10.text;
			text10.text = string.Concat(new object[]
			{
				text5,
				this.gc.nameDB.GetName(unlock.unlockName, "StatusEffect"),
				" - ",
				unlock.cost,
				" - ",
				unlock.cost2,
				"\n"
			});
		}
		if (this.itemsChosen.Count > 0)
		{
			Text text11 = this.pointTallyText;
			text11.text = text11.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " - </color>\n";
		}
		foreach (Unlock unlock2 in this.itemsChosen)
		{
			Text text12 = this.pointTallyText;
			text5 = text12.text;
			text12.text = string.Concat(new object[] { text5, unlock2.unlockName, " - ", unlock2.cost, " - ", unlock2.cost2 });
			Text text13 = this.pointTallyText;
			text13.text += "\n";
		}
	}

	public bool HasUnlock(string listType, string unlockName)
	{
		if (listType == "Traits")
		{
			foreach (Unlock unlock in this.traitsChosen)
			{
				if (unlock.unlockName == unlockName)
				{
					return true;
				}
			}
		}
		else if (listType == "Items")
		{
			foreach (Unlock unlock2 in this.itemsChosen)
			{
				if (unlock2.unlockName == unlockName)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void AddToList(string listType, string unlockName)
	{
		if (listType == "Traits")
		{
			foreach (Unlock unlock in this.gc.sessionDataBig.traitUnlocks)
			{
				if (unlock.unlockName == unlockName)
				{
					this.traitsChosen.Add(unlock);
					break;
				}
			}
		}
		else if (listType == "Items")
		{
			foreach (Unlock unlock2 in this.gc.sessionDataBig.itemUnlocks)
			{
				if (unlock2.unlockName == unlockName)
				{
					this.itemsChosen.Add(unlock2);
					break;
				}
			}
		}
	}

	public void RemoveFromList(string listType, string unlockName)
	{
		if (listType == "Traits")
		{
			foreach (Unlock unlock in this.traitsChosen)
			{
				if (unlock.unlockName == unlockName)
				{
					this.traitsChosen.Remove(unlock);
					break;
				}
			}
		}
		else if (listType == "Items")
		{
			foreach (Unlock unlock2 in this.itemsChosen)
			{
				if (unlock2.unlockName == unlockName)
				{
					this.itemsChosen.Remove(unlock2);
					break;
				}
			}
		}
	}

	public void SortUnlocks(List<Unlock> myUnlockList, string unlockType)
	{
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
		if (unlockType == "Item")
		{
			foreach (Unlock unlock4 in myUnlockList)
			{
				this.listUnlocksItems.Add(unlock4);
			}
			this.listUnlocksItems.Sort();
			Unlock unlock5 = new Unlock("ClearAllItems", "Item", true);
			this.listUnlocksItems.Insert(0, unlock5);
		}
		else if (unlockType == "Trait")
		{
			foreach (Unlock unlock6 in myUnlockList)
			{
				this.listUnlocksTraits.Add(unlock6);
			}
			this.listUnlocksTraits.Sort();
			Unlock unlock7 = new Unlock("ClearAllTraits", "Trait", true);
			this.listUnlocksTraits.Insert(0, unlock7);
		}
		else if (unlockType == "Ability")
		{
			foreach (Unlock unlock8 in myUnlockList)
			{
				this.listUnlocksAbilities.Add(unlock8);
			}
			this.listUnlocksAbilities.Sort();
		}
	}

	public void OpenCharacterCreation()
	{
		this.justOpened = true;
		if (!this.openedAlready)
		{
			this.openedAlready = true;
			this.selectedSpace = "BasicDetails";
			this.menuSelectorText.text = this.gc.nameDB.GetName("BasicDetails", "Interface");
			this.basicDetails.gameObject.SetActive(true);
			this.appearance.gameObject.SetActive(false);
			this.attributesMenu.gameObject.SetActive(false);
			this.traitsMenu.gameObject.SetActive(false);
			this.itemsMenu.gameObject.SetActive(false);
			this.abilitiesMenu.gameObject.SetActive(false);
			this.bodyType = this.bodyTypes[0];
			this.bodyColor = this.bodyColors[0];
			this.hairType = this.hairTypes[0];
			this.hairColor = this.hairColors[0];
			this.facialHair = this.facialHairTypes[0];
			this.skinColor = this.skinColors[0];
			this.legsColor = this.legsColors[0];
			this.dummyAgent = GameObject.Find("DummyAgent").GetComponent<Agent>();
			this.ShowSlotAgent();
		}
		this.attributesMenu.Find("Endurance").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Endurance", "Interface");
		this.attributesMenu.Find("Strength").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Strength", "Interface");
		this.attributesMenu.Find("Accuracy").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Accuracy", "Interface");
		this.attributesMenu.Find("Speed").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Speed", "Interface");
		this.enduranceTextAmount.text = string.Empty + (this.endurance + 1);
		this.strengthTextAmount.text = string.Empty + (this.strength + 1);
		this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
		this.speedTextAmount.text = string.Empty + (this.speed + 1);
		this.basicDetails.Find("CharacterName").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("CharacterName", "Interface");
		this.basicDetails.Find("CharacterDescription").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("CharacterDescription", "Interface");
		this.appearance.Find("BodyType").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("BodyType", "Interface");
		this.appearance.Find("BodyColor").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("BodyColor", "Interface");
		this.appearance.Find("HairType").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("HairType", "Interface");
		this.appearance.Find("HairColor").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("HairColor", "Interface");
		this.appearance.Find("FacialHair").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("FacialHairType", "Interface");
		this.appearance.Find("SkinColor").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("SkinColor", "Interface");
		this.appearance.Find("LegsColor").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("LegsColor", "Interface");
		this.appearance.Find("Randomize").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Randomize", "Interface");
		this.appearance.Find("ImportBodyInstructions").GetComponent<Text>().text = this.gc.nameDB.GetName("ImportBodyText", "Interface");
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.availablePoints = 30;
		this.characterNameField.transform.Find("Placeholder").GetComponent<Text>().text = "(" + this.gc.nameDB.GetName("Required", "Interface") + ")";
		this.descriptionField.transform.Find("Placeholder").GetComponent<Text>().text = "(" + this.gc.nameDB.GetName("Optional", "Interface") + ")";
		this.CreatePointTallyText();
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
		}
		this.detailsTextTraits.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 779f);
		this.detailsTextTraits.GetComponent<RectTransform>().localPosition = new Vector2(0f, -76f);
		this.detailsTextItems.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
		this.detailsTextItems.GetComponent<RectTransform>().localPosition = new Vector2(0f, 1f);
		this.detailsTextAbilities.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
		this.detailsTextAbilities.GetComponent<RectTransform>().localPosition = new Vector2(0f, 1f);
		this.titleText.color = Color.white;
		this.numButtonsItems = (float)Unlock.itemCount;
		this.listUnlocksItems.Clear();
		this.SortUnlocks(this.gc.sessionDataBig.itemUnlocks, "Item");
		this.numButtonsTraits = (float)Unlock.traitCount;
		this.listUnlocksTraits.Clear();
		this.SortUnlocks(this.gc.sessionDataBig.traitUnlocks, "Trait");
		this.numButtonsAbilities = (float)Unlock.abilityCount;
		this.listUnlocksAbilities.Clear();
		this.SortUnlocks(this.gc.sessionDataBig.abilityUnlocks, "Ability");
		if (this.numButtonsTraits <= this.numButtonsOnScreen)
		{
			this.scrollBarTraits.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarTraits.gameObject.SetActive(true);
		}
		if (this.numButtonsItems <= this.numButtonsOnScreen)
		{
			this.scrollBarItems.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarItems.gameObject.SetActive(true);
		}
		if (this.numButtonsAbilities <= this.numButtonsOnScreen)
		{
			this.scrollBarAbilities.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarAbilities.gameObject.SetActive(true);
		}
		foreach (ButtonHelper buttonHelper in this.buttonsTraits)
		{
			if (buttonHelper != null)
			{
				buttonHelper.gameObject.SetActive(false);
			}
			buttonHelper.scrollingHighlighted = false;
			buttonHelper.scrollingHighlighted2 = false;
			buttonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = buttonHelper.solidObjectButton;
			buttonHelper.button.spriteState = spriteState;
			buttonHelper.button.interactable = true;
		}
		foreach (ButtonHelper buttonHelper2 in this.buttonsItems)
		{
			if (buttonHelper2 != null)
			{
				buttonHelper2.gameObject.SetActive(false);
			}
			buttonHelper2.scrollingHighlighted = false;
			buttonHelper2.scrollingHighlighted2 = false;
			buttonHelper2.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = buttonHelper2.solidObjectButton;
			buttonHelper2.button.spriteState = spriteState2;
			buttonHelper2.button.interactable = true;
		}
		foreach (ButtonHelper buttonHelper3 in this.buttonsAbilities)
		{
			if (buttonHelper3 != null)
			{
				buttonHelper3.gameObject.SetActive(false);
			}
			buttonHelper3.scrollingHighlighted = false;
			buttonHelper3.scrollingHighlighted2 = false;
			buttonHelper3.scrollingHighlighted3 = false;
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = buttonHelper3.solidObjectButton;
			buttonHelper3.button.spriteState = spriteState3;
			buttonHelper3.button.interactable = true;
		}
		this.buttonsTraits.Clear();
		this.buttonsItems.Clear();
		this.buttonsAbilities.Clear();
		this.detailsTitleTraits.text = string.Empty;
		this.detailsTextTraits.text = string.Empty;
		this.detailsImageTraits.gameObject.SetActive(false);
		this.detailsTitleItems.text = string.Empty;
		this.detailsTextItems.text = string.Empty;
		this.detailsImageItems.gameObject.SetActive(false);
		this.detailsTitleAbilities.text = string.Empty;
		this.detailsTextAbilities.text = string.Empty;
		this.detailsImageAbilities.gameObject.SetActive(false);
		this.SetInstructionText();
		this.twitchCountdownLimit = this.gc.twitchFunctions.twitchCountdownLimit;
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
		float num = -(this.yOffset / 2f);
		this.totalSizeTraits = this.numButtonsTraits * this.yOffset;
		this.totalSizeItems = this.numButtonsItems * this.yOffset;
		this.totalSizeAbilities = this.numButtonsAbilities * this.yOffset;
		RectTransform component = this.contentTraits.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, this.totalSizeTraits);
		RectTransform component2 = this.contentItems.GetComponent<RectTransform>();
		component2.sizeDelta = new Vector2(component2.rect.width, this.totalSizeItems);
		RectTransform component3 = this.contentAbilities.GetComponent<RectTransform>();
		component3.sizeDelta = new Vector2(component3.rect.width, this.totalSizeAbilities);
		base.StartCoroutine(this.MakeButtonsVisible());
		int num2 = 0;
		while ((float)num2 < this.numButtonsTraits)
		{
			GameObject gameObject = this.buttonCacheTraits[num2];
			gameObject.SetActive(true);
			ButtonHelper component4 = gameObject.GetComponent<ButtonHelper>();
			component4.transform.localScale = new Vector3(1f, 1f, 1f);
			component4.transform.localPosition = new Vector3(0f, num, 0f);
			component4.mainGUI = this.agent.mainGUI;
			component4.worldSpaceGUI = this.agent.worldSpaceGUI;
			component4.characterCreation = this;
			component4.myText.resizeTextForBestFit = true;
			component4.scrollingButtonNum = num2;
			component4.agent = this.agent;
			component4.scrollingButtonUnlock = null;
			component4.scrollingButtonItem = null;
			component4.scrollingButtonAgentName = string.Empty;
			component4.scrollingButtonLevelFeeling = string.Empty;
			component4.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsTraits.Add(component4);
			num -= this.yOffset;
			this.SetupTraits(component4, this.listUnlocksTraits[num2]);
			num2++;
		}
		num = -(this.yOffset / 2f);
		int num3 = 0;
		while ((float)num3 < this.numButtonsItems)
		{
			GameObject gameObject2 = this.buttonCacheItems[num3];
			gameObject2.SetActive(true);
			ButtonHelper component5 = gameObject2.GetComponent<ButtonHelper>();
			component5.transform.localScale = new Vector3(1f, 1f, 1f);
			component5.transform.localPosition = new Vector3(0f, num, 0f);
			component5.mainGUI = this.agent.mainGUI;
			component5.worldSpaceGUI = this.agent.worldSpaceGUI;
			component5.characterCreation = this;
			component5.myText.resizeTextForBestFit = true;
			component5.scrollingButtonNum = num3;
			component5.agent = this.agent;
			component5.scrollingButtonUnlock = null;
			component5.scrollingButtonItem = null;
			component5.scrollingButtonAgentName = string.Empty;
			component5.scrollingButtonLevelFeeling = string.Empty;
			component5.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsItems.Add(component5);
			num -= this.yOffset;
			this.SetupItems(component5, this.listUnlocksItems[num3]);
			num3++;
		}
		num = -(this.yOffset / 2f);
		int num4 = 0;
		while ((float)num4 < this.numButtonsAbilities)
		{
			GameObject gameObject3 = this.buttonCacheAbilities[num4];
			gameObject3.SetActive(true);
			ButtonHelper component6 = gameObject3.GetComponent<ButtonHelper>();
			component6.transform.localScale = new Vector3(1f, 1f, 1f);
			component6.transform.localPosition = new Vector3(0f, num, 0f);
			component6.mainGUI = this.agent.mainGUI;
			component6.worldSpaceGUI = this.agent.worldSpaceGUI;
			component6.characterCreation = this;
			component6.myText.resizeTextForBestFit = true;
			component6.scrollingButtonNum = num4;
			component6.agent = this.agent;
			component6.scrollingButtonUnlock = null;
			component6.scrollingButtonItem = null;
			component6.scrollingButtonAgentName = string.Empty;
			component6.scrollingButtonLevelFeeling = string.Empty;
			component6.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsAbilities.Add(component6);
			num -= this.yOffset;
			this.SetupAbilities(component6, this.listUnlocksAbilities[num4]);
			num4++;
		}
		if (this.needSave)
		{
			this.gc.unlocks.SaveUnlockData();
		}
		if (this.agent.controllerType == "Gamepad")
		{
			string text = this.selectedSpace;
			if (text != null)
			{
				if (!(text == "BasicDetails"))
				{
					if (!(text == "Appearance"))
					{
						if (!(text == "Attributes"))
						{
							if (!(text == "Traits"))
							{
								if (!(text == "Items"))
								{
									if (text == "Abilities")
									{
										this.agent.mainGUI.curSelected = this.buttonsAbilities[0].GetComponent<Selectable>();
									}
								}
								else
								{
									this.agent.mainGUI.curSelected = this.buttonsItems[0].GetComponent<Selectable>();
								}
							}
							else
							{
								this.agent.mainGUI.curSelected = this.buttonsTraits[0].GetComponent<Selectable>();
							}
						}
					}
				}
			}
			this.agent.mainGUI.curSelectedChild = 0;
		}
		this.scrollBarTraits.value = 1f;
		this.scrollBarItems.value = 1f;
		this.scrollBarAbilities.value = 1f;
	}

	public IEnumerator MakeButtonsVisible()
	{
		yield return null;
		foreach (ButtonHelper buttonHelper in this.buttonsTraits)
		{
			buttonHelper.GetComponent<CanvasGroup>().alpha = 1f;
		}
		foreach (ButtonHelper buttonHelper2 in this.buttonsItems)
		{
			buttonHelper2.GetComponent<CanvasGroup>().alpha = 1f;
		}
		foreach (ButtonHelper buttonHelper3 in this.buttonsAbilities)
		{
			buttonHelper3.GetComponent<CanvasGroup>().alpha = 1f;
		}
		yield break;
	}

	public void SetupItems(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		if (this.HasUnlock("Items", myButtonHelper.scrollingButtonType))
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2;
			myButtonHelper.scrollingHighlighted = true;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState;
		}
		else
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2;
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void SetupTraits(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		if (this.HasUnlock("Traits", myButtonHelper.scrollingButtonType))
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " - $" + myUnlock.cost2;
			myButtonHelper.scrollingHighlighted = true;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState;
		}
		else
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " - $" + myUnlock.cost2;
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void SetupAbilities(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		if (this.abilityChosen == myButtonHelper.scrollingButtonType)
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2;
			myButtonHelper.scrollingHighlighted = true;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState = default(SpriteState);
			spriteState.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState;
		}
		else
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " - $" + myUnlock.cost2;
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void CloseCharacterCreation()
	{
		if (this.gc.loadComplete && !this.gc.twitchFunctions.justStartedNewVote)
		{
			this.gc.twitchFunctions.twitchVote.SetActive(false);
		}
	}

	public void SetInstructionText()
	{
		this.instructionTextMain.text = this.gc.nameDB.GetName("ItemsInstr", "Interface");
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
		this.instructionTextImage3.sprite = this.gc.playerControl.buttonRB;
		this.instructionTextImage4.sprite = this.gc.playerControl.buttonLB;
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
			this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition.y, localPosition.z);
			this.instructionText2.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
			this.instructionText3.rectTransform.localPosition = new Vector3(0f, localPosition3.y, localPosition3.z);
			this.instructionTextImage1.gameObject.SetActive(false);
			this.instructionTextImage2.gameObject.SetActive(true);
			this.instructionTextImage3.gameObject.SetActive(true);
			this.instructionTextImage4.gameObject.SetActive(true);
		}
		this.instructionTextImage3.gameObject.SetActive(false);
		this.instructionTextImage4.gameObject.SetActive(false);
		this.instructionText3.text = string.Empty;
	}

	public void PushedButton(ButtonHelper myButton)
	{
		if (myButton.scrollingButtonUnlock.unlockType == "Item")
		{
			if (myButton.scrollingButtonType == "ClearAllItems")
			{
				foreach (ButtonHelper buttonHelper in this.buttonsItems)
				{
					if (buttonHelper.scrollingHighlighted)
					{
						buttonHelper.scrollingHighlighted = false;
						SpriteState spriteState = default(SpriteState);
						spriteState.highlightedSprite = buttonHelper.solidObjectButton;
						buttonHelper.button.spriteState = spriteState;
						this.RemoveFromList("Items", buttonHelper.scrollingButtonType);
					}
				}
			}
			else if (!myButton.scrollingHighlighted)
			{
				myButton.scrollingHighlighted = true;
				SpriteState spriteState2 = default(SpriteState);
				spriteState2.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState2;
				this.AddToList("Items", myButton.scrollingButtonType);
			}
			else
			{
				myButton.scrollingHighlighted = false;
				SpriteState spriteState3 = default(SpriteState);
				spriteState3.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState3;
				this.RemoveFromList("Items", myButton.scrollingButtonType);
			}
			this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		}
		if (myButton.scrollingButtonUnlock.unlockType == "Trait")
		{
			if (myButton.scrollingButtonType == "ClearAllTraits")
			{
				foreach (ButtonHelper buttonHelper2 in this.buttonsTraits)
				{
					if (buttonHelper2.scrollingHighlighted)
					{
						buttonHelper2.scrollingHighlighted = false;
						SpriteState spriteState4 = default(SpriteState);
						spriteState4.highlightedSprite = buttonHelper2.solidObjectButton;
						buttonHelper2.button.spriteState = spriteState4;
						this.RemoveFromList("Traits", buttonHelper2.scrollingButtonType);
					}
				}
			}
			else if (!myButton.scrollingHighlighted)
			{
				myButton.scrollingHighlighted = true;
				SpriteState spriteState5 = default(SpriteState);
				spriteState5.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState5;
				this.AddToList("Traits", myButton.scrollingButtonType);
			}
			else
			{
				myButton.scrollingHighlighted = false;
				SpriteState spriteState6 = default(SpriteState);
				spriteState6.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState6;
				this.RemoveFromList("Traits", myButton.scrollingButtonType);
			}
			this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
		{
			if (!myButton.scrollingHighlighted)
			{
				if (myButton.scrollingButtonUnlock.cost2 <= this.availablePoints)
				{
					this.availablePoints -= myButton.scrollingButtonUnlock.cost2;
					foreach (ButtonHelper buttonHelper3 in this.buttonsAbilities)
					{
						buttonHelper3.scrollingHighlighted = false;
						SpriteState spriteState7 = default(SpriteState);
						spriteState7.highlightedSprite = buttonHelper3.solidObjectButton;
						buttonHelper3.button.spriteState = spriteState7;
					}
					myButton.scrollingHighlighted = true;
					SpriteState spriteState8 = default(SpriteState);
					spriteState8.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState8;
					this.abilityChosen = myButton.scrollingButtonType;
					this.gc.audioHandler.Play(this.agent, "MenuChangeOption");
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
			else
			{
				this.availablePoints += myButton.scrollingButtonUnlock.cost2;
				this.gc.unlocks.AddNuggets(myButton.scrollingButtonUnlock.cost2);
				myButton.scrollingHighlighted = false;
				SpriteState spriteState9 = default(SpriteState);
				spriteState9.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState9;
				this.abilityChosen = string.Empty;
				this.gc.audioHandler.Play(this.agent, "MenuChangeOption");
			}
		}
		this.CreatePointTallyText();
	}

	public void DoDetailsScroll(float scrollDelta)
	{
	}

	public void ShowDetails(ButtonHelper myButton)
	{
		if (myButton.scrollingButtonUnlock.unlockType == "Item")
		{
			this.detailsTitleItems.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
			this.detailsTextItems.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
			this.detailsImageItems.gameObject.SetActive(true);
			this.detailsImageItems.sprite = Resources.Load<Sprite>(myButton.scrollingButtonUnlock.unlockName);
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
		{
			this.detailsTitleTraits.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
			this.detailsTextTraits.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
			this.detailsImageTraits.gameObject.SetActive(false);
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
		{
			this.detailsTitleAbilities.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
			this.detailsTextAbilities.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
			this.detailsImageAbilities.gameObject.SetActive(false);
		}
		this.curSelectedButtonNum = myButton.scrollingButtonNum;
		this.curSelectedButton = myButton;
		if (this.agent.controllerType == "Gamepad")
		{
			this.scrollBarAbilities.value = 1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
		}
	}

	public void RefreshButtonText(int buttonNum, ButtonHelper myButtonHelper)
	{
		if (this.selectedSpace == "Traits")
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect");
		}
	}

	public void SetBasicDetails()
	{
		this.nameChosen = this.characterNameField.text;
		this.descriptionChosen = this.descriptionField.text;
		this.CreatePointTallyText();
	}

	public void IncreaseMenuSelector()
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		string text = this.selectedSpace;
		if (text != null)
		{
			if (!(text == "BasicDetails"))
			{
				if (!(text == "Appearance"))
				{
					if (!(text == "Attributes"))
					{
						if (!(text == "Abilities"))
						{
							if (!(text == "Traits"))
							{
								if (text == "Items")
								{
									this.selectedSpace = "BasicDetails";
									this.menuSelectorText.text = this.gc.nameDB.GetName("BasicDetails", "Interface");
									this.itemsMenu.gameObject.SetActive(false);
									this.basicDetails.gameObject.SetActive(true);
								}
							}
							else
							{
								this.selectedSpace = "Items";
								this.menuSelectorText.text = this.gc.nameDB.GetName("ItemUnlocks", "Interface");
								this.traitsMenu.gameObject.SetActive(false);
								this.itemsMenu.gameObject.SetActive(true);
							}
						}
						else
						{
							this.selectedSpace = "Traits";
							this.menuSelectorText.text = this.gc.nameDB.GetName("TraitUnlocks", "Interface");
							this.abilitiesMenu.gameObject.SetActive(false);
							this.traitsMenu.gameObject.SetActive(true);
						}
					}
					else
					{
						this.selectedSpace = "Abilities";
						this.menuSelectorText.text = this.gc.nameDB.GetName("StartingSpecialAbility", "Interface");
						this.attributesMenu.gameObject.SetActive(false);
						this.abilitiesMenu.gameObject.SetActive(true);
					}
				}
				else
				{
					this.selectedSpace = "Attributes";
					this.menuSelectorText.text = this.gc.nameDB.GetName("Attributes", "Interface");
					this.appearance.gameObject.SetActive(false);
					this.attributesMenu.gameObject.SetActive(true);
				}
			}
			else
			{
				this.selectedSpace = "Appearance";
				this.menuSelectorText.text = this.gc.nameDB.GetName("Appearance", "Interface");
				this.basicDetails.gameObject.SetActive(false);
				this.appearance.gameObject.SetActive(true);
			}
		}
	}

	public void DecreaseMenuSelector()
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		string text = this.selectedSpace;
		if (text != null)
		{
			if (!(text == "BasicDetails"))
			{
				if (!(text == "Appearance"))
				{
					if (!(text == "Attributes"))
					{
						if (!(text == "Abilities"))
						{
							if (!(text == "Traits"))
							{
								if (text == "Items")
								{
									this.selectedSpace = "Traits";
									this.menuSelectorText.text = this.gc.nameDB.GetName("TraitUnlocks", "Interface");
									this.itemsMenu.gameObject.SetActive(false);
									this.traitsMenu.gameObject.SetActive(true);
								}
							}
							else
							{
								this.selectedSpace = "Abilities";
								this.menuSelectorText.text = this.gc.nameDB.GetName("StartingSpecialAbility", "Interface");
								this.traitsMenu.gameObject.SetActive(false);
								this.abilitiesMenu.gameObject.SetActive(true);
							}
						}
						else
						{
							this.selectedSpace = "Attributes";
							this.menuSelectorText.text = this.gc.nameDB.GetName("Attributes", "Interface");
							this.abilitiesMenu.gameObject.SetActive(false);
							this.attributesMenu.gameObject.SetActive(true);
						}
					}
					else
					{
						this.selectedSpace = "Appearance";
						this.menuSelectorText.text = this.gc.nameDB.GetName("Appearance", "Interface");
						this.attributesMenu.gameObject.SetActive(false);
						this.appearance.gameObject.SetActive(true);
					}
				}
				else
				{
					this.selectedSpace = "BasicDetails";
					this.menuSelectorText.text = this.gc.nameDB.GetName("BasicDetails", "Interface");
					this.appearance.gameObject.SetActive(false);
					this.basicDetails.gameObject.SetActive(true);
				}
			}
			else
			{
				this.selectedSpace = "Items";
				this.menuSelectorText.text = this.gc.nameDB.GetName("ItemUnlocks", "Interface");
				this.basicDetails.gameObject.SetActive(false);
				this.itemsMenu.gameObject.SetActive(true);
			}
		}
	}

	public void IncreaseStat(string statName)
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		int num = 3;
		if (statName != null)
		{
			if (!(statName == "Endurance"))
			{
				if (!(statName == "Strength"))
				{
					if (!(statName == "Accuracy"))
					{
						if (statName == "Speed")
						{
							this.speed++;
							if (this.speed > num)
							{
								this.speed = num;
							}
						}
					}
					else
					{
						this.accuracy++;
						if (this.accuracy > num)
						{
							this.accuracy = num;
						}
					}
				}
				else
				{
					this.strength++;
					if (this.strength > num)
					{
						this.strength = num;
					}
				}
			}
			else
			{
				this.endurance++;
				if (this.endurance > num)
				{
					this.endurance = num;
				}
			}
		}
		this.enduranceTextAmount.text = string.Empty + (this.endurance + 1);
		this.strengthTextAmount.text = string.Empty + (this.strength + 1);
		this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
		this.speedTextAmount.text = string.Empty + (this.speed + 1);
		this.CreatePointTallyText();
	}

	public void DecreaseStat(string statName)
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		if (statName != null)
		{
			if (!(statName == "Endurance"))
			{
				if (!(statName == "Strength"))
				{
					if (!(statName == "Accuracy"))
					{
						if (statName == "Speed")
						{
							this.speed--;
							if (this.speed < 0)
							{
								this.speed = 0;
							}
						}
					}
					else
					{
						this.accuracy--;
						if (this.accuracy < 0)
						{
							this.accuracy = 0;
						}
					}
				}
				else
				{
					this.strength--;
					if (this.strength < 0)
					{
						this.strength = 0;
					}
				}
			}
			else
			{
				this.endurance--;
				if (this.endurance < 0)
				{
					this.endurance = 0;
				}
			}
		}
		this.enduranceTextAmount.text = string.Empty + (this.endurance + 1);
		this.strengthTextAmount.text = string.Empty + (this.strength + 1);
		this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
		this.speedTextAmount.text = string.Empty + (this.speed + 1);
		this.CreatePointTallyText();
	}

	public void IncreaseAppearance(string statName)
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		List<string> list = new List<string>();
		string empty = string.Empty;
		switch (statName)
		{
		case "BodyType":
			list = this.bodyTypes;
			empty = this.bodyType;
			break;
		case "BodyColor":
			list = this.bodyColors;
			empty = this.bodyColor;
			break;
		case "HairType":
			list = this.hairTypes;
			empty = this.hairType;
			break;
		case "HairColor":
			list = this.hairColors;
			empty = this.hairColor;
			break;
		case "FacialHair":
			list = this.facialHairTypes;
			empty = this.facialHair;
			break;
		case "SkinColor":
			list = this.skinColors;
			empty = this.skinColor;
			break;
		case "LegsColor":
			list = this.legsColors;
			empty = this.legsColor;
			break;
		}
		string empty2 = string.Empty;
		int num2 = 0;
		foreach (string text in list)
		{
			if (text == empty)
			{
				break;
			}
			num2++;
		}
		num2++;
		if (num2 > list.Count - 1)
		{
			num2 = 0;
		}
		switch (statName)
		{
		case "BodyType":
			this.bodyType = list[num2];
			break;
		case "BodyColor":
			this.bodyColor = list[num2];
			break;
		case "HairType":
			this.hairType = list[num2];
			break;
		case "HairColor":
			this.hairColor = list[num2];
			break;
		case "FacialHair":
			this.facialHair = list[num2];
			break;
		case "SkinColor":
			this.skinColor = list[num2];
			break;
		case "LegsColor":
			this.legsColor = list[num2];
			break;
		}
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.ShowSlotAgent();
	}

	public void DecreaseAppearance(string statName)
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		List<string> list = new List<string>();
		string empty = string.Empty;
		switch (statName)
		{
		case "BodyType":
			list = this.bodyTypes;
			empty = this.bodyType;
			break;
		case "BodyColor":
			list = this.bodyColors;
			empty = this.bodyColor;
			break;
		case "HairType":
			list = this.hairTypes;
			empty = this.hairType;
			break;
		case "HairColor":
			list = this.hairColors;
			empty = this.hairColor;
			break;
		case "FacialHair":
			list = this.facialHairTypes;
			empty = this.facialHair;
			break;
		case "SkinColor":
			list = this.skinColors;
			empty = this.skinColor;
			break;
		case "LegsColor":
			list = this.legsColors;
			empty = this.legsColor;
			break;
		}
		string empty2 = string.Empty;
		int num2 = 0;
		foreach (string text in list)
		{
			if (text == empty)
			{
				break;
			}
			num2++;
		}
		num2--;
		if (num2 < 0)
		{
			num2 = list.Count - 1;
		}
		switch (statName)
		{
		case "BodyType":
			this.bodyType = list[num2];
			break;
		case "BodyColor":
			this.bodyColor = list[num2];
			break;
		case "HairType":
			this.hairType = list[num2];
			break;
		case "HairColor":
			this.hairColor = list[num2];
			break;
		case "FacialHair":
			this.facialHair = list[num2];
			break;
		case "SkinColor":
			this.skinColor = list[num2];
			break;
		case "LegsColor":
			this.legsColor = list[num2];
			break;
		}
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.ShowSlotAgent();
	}

	public void RandomizeAppearance()
	{
		this.gc.audioHandler.Play(this.gc.playerAgent, "MenuChangeOption");
		this.bodyType = this.bodyTypes[global::UnityEngine.Random.Range(0, this.bodyTypes.Count)];
		this.bodyColor = this.bodyColors[global::UnityEngine.Random.Range(0, this.bodyColors.Count)];
		this.hairType = this.hairTypes[global::UnityEngine.Random.Range(0, this.hairTypes.Count)];
		this.hairColor = this.hairColors[global::UnityEngine.Random.Range(0, this.hairColors.Count)];
		this.facialHair = this.facialHairTypes[global::UnityEngine.Random.Range(0, this.facialHairTypes.Count)];
		this.skinColor = this.skinColors[global::UnityEngine.Random.Range(0, this.skinColors.Count)];
		this.legsColor = this.legsColors[global::UnityEngine.Random.Range(0, this.legsColors.Count)];
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.ShowSlotAgent();
	}

	public IEnumerator ScrollingMenuCoroutine()
	{
		if (this.agent != null)
		{
		}
		while (this.gc.mainGUI.openedCharacterCreation && !this.isPersonal)
		{
			if (this.agent != null && this.canPressButtons)
			{
				if (this.agent == this.gc.playerAgent)
				{
					if (this.agent.controllerType == "Keyboard")
					{
						if (Input.GetAxis("Mouse ScrollWheel") < 0f)
						{
							if (this.selectedSpace == "Traits")
							{
								this.scrollBarTraits.value -= this.yOffset / ((this.numButtonsTraits + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Items")
							{
								this.scrollBarItems.value -= this.yOffset / ((this.numButtonsItems + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Abilities")
							{
								this.scrollBarAbilities.value -= this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
						}
						else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
						{
							if (this.selectedSpace == "Traits")
							{
								this.scrollBarTraits.value += this.yOffset / ((this.numButtonsTraits + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Items")
							{
								this.scrollBarItems.value += this.yOffset / ((this.numButtonsItems + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Abilities")
							{
								this.scrollBarAbilities.value += this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
						}
						if (this.gc.playerControl.pressButtonDown("SpecialAbilityK", this.agent) && !this.justOpened)
						{
							if (this.isPersonal)
							{
								this.gc.playerAgent.mainGUI.HideScrollingMenuPersonal();
							}
							else
							{
								this.gc.playerAgent.mainGUI.HideCharacterCreation();
							}
						}
					}
					if (this.gc.playerControl.pressButtonDown("UICancel", this.agent))
					{
						if (this.isPersonal)
						{
							this.gc.playerAgent.mainGUI.HideScrollingMenuPersonal();
						}
						else
						{
							this.gc.playerAgent.mainGUI.HideCharacterCreation();
						}
					}
					if (this.agent.controllerType == "Gamepad")
					{
						if (this.gc.playerControl.pressButtonDown("UIPageDown", this.agent))
						{
							int num = 0;
							if (this.selectedSpace == "Traits")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits - 1);
								this.agent.mainGUI.curSelected = this.buttonsTraits[num].GetComponent<Selectable>();
							}
							else if (this.selectedSpace == "Items")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems - 1);
								this.agent.mainGUI.curSelected = this.buttonsItems[num].GetComponent<Selectable>();
							}
							else if (this.selectedSpace == "Abilities")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsAbilities - 1);
								this.agent.mainGUI.curSelected = this.buttonsAbilities[num].GetComponent<Selectable>();
							}
							this.agent.mainGUI.curSelectedChild = num;
						}
						else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
						{
							int num2 = 0;
							if (this.selectedSpace == "Traits")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits - 1);
								this.agent.mainGUI.curSelected = this.buttonsTraits[num2].GetComponent<Selectable>();
							}
							else if (this.selectedSpace == "Items")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems - 1);
								this.agent.mainGUI.curSelected = this.buttonsItems[num2].GetComponent<Selectable>();
							}
							else if (this.selectedSpace == "Abilities")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsAbilities - 1);
								this.agent.mainGUI.curSelected = this.buttonsAbilities[num2].GetComponent<Selectable>();
							}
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
							if (this.gc.playerControl.pressButtonDown("UICancel", this.agent))
							{
								if (this.isPersonal)
								{
									agent.mainGUI.HideScrollingMenuPersonal();
								}
								else
								{
									agent.mainGUI.HideCharacterCreation();
								}
							}
							if (this.agent.controllerType == "Gamepad")
							{
								if (this.gc.playerControl.pressButtonDown("UIPageDown", this.agent))
								{
									int num3 = 0;
									if (this.selectedSpace == "Traits")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits - 1);
										this.agent.mainGUI.curSelected = this.buttonsTraits[num3].GetComponent<Selectable>();
									}
									else if (this.selectedSpace == "Items")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems - 1);
										this.agent.mainGUI.curSelected = this.buttonsItems[num3].GetComponent<Selectable>();
									}
									else if (this.selectedSpace == "Abilities")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsAbilities - 1);
										this.agent.mainGUI.curSelected = this.buttonsAbilities[num3].GetComponent<Selectable>();
									}
									this.agent.mainGUI.curSelectedChild = num3;
								}
								else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
								{
									int num4 = 0;
									if (this.selectedSpace == "Traits")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits - 1);
										this.agent.mainGUI.curSelected = this.buttonsTraits[num4].GetComponent<Selectable>();
									}
									else if (this.selectedSpace == "Items")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems - 1);
										this.agent.mainGUI.curSelected = this.buttonsItems[num4].GetComponent<Selectable>();
									}
									else if (this.selectedSpace == "Abilities")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsAbilities - 1);
										this.agent.mainGUI.curSelected = this.buttonsAbilities[num4].GetComponent<Selectable>();
									}
									this.agent.mainGUI.curSelectedChild = num4;
								}
							}
						}
					}
				}
			}
			this.timeOnMenu += Time.deltaTime;
			if (this.twitchCountdownOn && this.agent == this.gc.playerAgent)
			{
				this.twitchCountdown += Time.deltaTime;
				if (this.twitchCountdown >= (float)this.twitchCountdownLimit)
				{
				}
			}
			yield return null;
		}
		yield break;
	}

	public void ShowSlotAgent()
	{
		Agent agent = this.dummyAgent;
		string text = "Custom";
		this.dummyAgent.agentHitboxScript.canHaveFacialHair = false;
		this.dummyAgent.inventory.DestroyAllItems();
		this.dummyAgent.inventory.startingHeadPiece = string.Empty;
		this.dummyAgent.inventory.equippedSpecialAbility = null;
		this.dummyAgent.inventory.defaultArmorHead = null;
		this.dummyAgent.inventory.equippedArmor = null;
		this.dummyAgent.inventory.equippedArmorHead = null;
		this.dummyAgent.NetworkagentName = "Custom";
		this.dummyAgent.SetupAgentStats(string.Empty);
		this.slotAgent.gameObject.SetActive(true);
		this.slotAgent.transform.parent.GetComponent<InvSlot>().characterSelectType = text;
		string text2 = this.bodyType;
		this.slotAgent.transform.Find("Body").GetComponent<Image>().sprite = Resources.Load<Sprite>(text2 + "S");
		this.dummyAgent.agentHitboxScript.GetColorFromString(this.skinColor, "Skin");
		Color32 color = this.dummyAgent.agentHitboxScript.skinColor;
		if (text == "Wrestler" || text == "ShapeShifter")
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().color = color;
		}
		else
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().color = Color.white;
		}
		this.dummyAgent.agentHitboxScript.GetColorFromString(this.bodyColor, "Body");
		Color32 color2 = this.dummyAgent.agentHitboxScript.bodyColor;
		this.slotAgent.transform.Find("Body").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.bodyColor;
		this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().color = color;
		string text3 = this.hairType;
		bool flag = false;
		Color32 color3 = Color.white;
		this.dummyAgent.agentHitboxScript.GetColorFromString(this.hairColor, "Hair");
		Color32 color4 = this.dummyAgent.agentHitboxScript.hairColor;
		this.dummyAgent.agentHitboxScript.facialHairColorName = this.dummyAgent.agentHitboxScript.hairColorName;
		this.dummyAgent.agentHitboxScript.facialHairColor = this.dummyAgent.agentHitboxScript.hairColor;
		foreach (RandomElement randomElement in this.gc.rnd.randomListTable["NotHairStyles"].elementList)
		{
			if (randomElement.rName == text3)
			{
				color3 = AgentHitbox.white;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			color3 = color4;
		}
		else
		{
			color3 = color2;
		}
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>(text3 + "S");
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = color3;
		Vector2 vector = new Vector2((float)Resources.Load<Texture>(text3 + "S").width, (float)Resources.Load<Texture>(text3 + "S").height);
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector;
		string text4 = this.facialHair;
		if (text4 == string.Empty || text4 == "None")
		{
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = Resources.Load<Sprite>(text4 + "S");
		}
		this.slotAgent.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.facialHairColor;
		this.slotAgent.transform.Find("Arms").transform.Find("Arm1").GetComponent<Image>().color = color;
		this.slotAgent.transform.Find("Arms").transform.Find("Arm2").GetComponent<Image>().color = color;
		if (text == "ShapeShifter")
		{
			this.slotAgent.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = color;
			this.slotAgent.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = color;
		}
		else
		{
			this.dummyAgent.agentHitboxScript.GetColorFromString(this.legsColor, "Legs");
			this.slotAgent.transform.Find("Legs").transform.Find("Leg1").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
			this.slotAgent.transform.Find("Legs").transform.Find("Leg2").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.legsColor;
		}
		if (text == "ShapeShifter")
		{
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.red;
		}
		else if (text == "Zombie")
		{
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.yellow;
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = Color.white;
		}
		if (text == "Cannibal")
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = Resources.Load<Sprite>("HeadCannibal");
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = Resources.Load<Sprite>("EyesCannibalS");
		}
		else if (text == "Zombie")
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = Resources.Load<Sprite>("Head");
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = Resources.Load<Sprite>("EyesZombieS");
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = Resources.Load<Sprite>("Head");
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = Resources.Load<Sprite>("EyesS");
		}
		bool flag2 = false;
		foreach (RandomElement randomElement2 in this.dummyAgent.agentHitboxScript.agent.gc.GetComponent<RandomSelection>().randomListTable["CantShowUnderHeadPiece"].elementList)
		{
			if (randomElement2.rName == this.dummyAgent.agentHitboxScript.hairType)
			{
				flag2 = true;
				break;
			}
		}
		this.slotAgent.transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
		this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
		if (this.dummyAgent.inventory.equippedArmorHead == null && this.dummyAgent.inventory.defaultArmorHead != null)
		{
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = Resources.Load<Sprite>(this.dummyAgent.inventory.defaultArmorHead.invItemName + "S");
			if (this.dummyAgent.inventory.defaultArmorHead.behindHair)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
			}
			else
			{
				this.slotAgent.transform.Find("Head").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Head").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Eyes").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("Hair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("FacialHair").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
				this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Body").transform);
				this.slotAgent.transform.Find("Body").transform.Find("HeadPiece").transform.SetParent(this.slotAgent.transform.Find("Head").transform);
			}
			if (this.dummyAgent.inventory.defaultArmorHead.cantShowHairAtAll)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>("Clear");
			}
			else if (flag2 && this.dummyAgent.inventory.defaultArmorHead.cantShowHair)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = Resources.Load<Sprite>(text3 + "S_U");
			}
		}
		this.dummyAgent.agentHitboxScript.SetupFeatures();
		if (!flag)
		{
			this.dummyAgent.agentHitboxScript.GetColorFromString(this.hairColor, "Hair");
			color3 = this.dummyAgent.agentHitboxScript.hairColor;
			color4 = color3;
		}
	}

	public void SaveCharacter()
	{
		string text = "Character";
		if (this.gc.debugMode || this.gc.freeVersion || this.gc.demoMode)
		{
			return;
		}
		if (this.gc.serverPlayer)
		{
			try
			{
				if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(Application.persistentDataPath + "/CloudData/");
				}
				if (!Directory.Exists(Application.persistentDataPath + "/CloudData/"))
				{
					Debug.LogError("Could not create directory");
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Create(Application.persistentDataPath + "/CloudData/Temp.dat");
					if (!File.Exists(Application.persistentDataPath + "/CloudData/" + text + ".dat"))
					{
						File.Create(Application.persistentDataPath + "/CloudData/" + text + ".dat");
					}
					SaveCharacterData saveCharacterData = new SaveCharacterData();
					saveCharacterData.characterName = this.nameChosen;
					saveCharacterData.characterDescription = this.descriptionChosen;
					saveCharacterData.bodyType = this.bodyType;
					saveCharacterData.bodyColor = this.bodyColor;
					saveCharacterData.hairType = this.hairType;
					saveCharacterData.hairColor = this.hairColor;
					saveCharacterData.facialHair = this.facialHair;
					saveCharacterData.skinColor = this.skinColor;
					saveCharacterData.legsColor = this.legsColor;
					saveCharacterData.endurance = this.endurance;
					saveCharacterData.strength = this.strength;
					saveCharacterData.accuracy = this.accuracy;
					saveCharacterData.speed = this.speed;
					foreach (Unlock unlock in this.traitsChosen)
					{
						saveCharacterData.traits.Add(unlock.unlockName);
					}
					foreach (Unlock unlock2 in this.itemsChosen)
					{
						saveCharacterData.items.Add(unlock2.unlockName);
					}
					binaryFormatter.Serialize(fileStream, saveCharacterData);
					fileStream.Close();
					File.Replace(Application.persistentDataPath + "/CloudData/Temp.dat", Application.persistentDataPath + "/CloudData/" + text + ".dat", Application.persistentDataPath + "/CloudData/Backup" + text + ".dat");
				}
			}
			catch
			{
				Debug.LogError("Couldn't load game data!");
			}
		}
	}

	public void LoadCharacter()
	{
		string text = "Character";
		this.gc = GameController.gameController;
		if (File.Exists(Application.persistentDataPath + "/CloudData/" + text + ".dat"))
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			FileStream fileStream = File.Open(Application.persistentDataPath + "/CloudData/" + text + ".dat", FileMode.Open);
			SaveCharacterData saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
			fileStream.Close();
			this.nameChosen = saveCharacterData.characterName;
			this.descriptionChosen = saveCharacterData.characterDescription;
			this.bodyType = saveCharacterData.bodyType;
			this.bodyColor = saveCharacterData.bodyColor;
			this.hairType = saveCharacterData.hairType;
			this.hairColor = saveCharacterData.hairColor;
			this.facialHair = saveCharacterData.facialHair;
			this.skinColor = saveCharacterData.skinColor;
			this.legsColor = saveCharacterData.legsColor;
			this.endurance = saveCharacterData.endurance;
			this.strength = saveCharacterData.strength;
			this.accuracy = saveCharacterData.accuracy;
			this.speed = saveCharacterData.speed;
			foreach (string text2 in saveCharacterData.traits)
			{
			}
			foreach (string text3 in saveCharacterData.items)
			{
			}
		}
	}

	public void DeleteCharacterData()
	{
		string text = "Character";
		File.Delete(Application.persistentDataPath + "/CloudData/" + text + ".dat");
	}

	private void Update()
	{
	}
}
