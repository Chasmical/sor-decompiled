using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class CharacterCreation : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public GameObject go;

	public Transform tr;

	public Agent agent;

	public string menuType;

	public PlayfieldObject otherObject;

	public float timeOnMenu;

	public bool canPressButtons;

	public Text titleText;

	public Text loadMenuTitleText;

	public Transform characterName;

	public Transform characterDescription;

	public Transform attributesMenu;

	public Transform loadMenu;

	public Transform savePrompt;

	public Transform clearCharacterPrompt;

	public Transform cancelPrompt;

	public Transform notification;

	public Transform deletePrompt;

	public Transform traitsMenu;

	public Transform itemsMenu;

	public Transform menuSelector;

	public Transform basicDetails;

	public Transform appearance;

	public Transform abilitiesMenu;

	public Transform pointTally;

	public GameObject contentLoad;

	public ScrollRect scrollViewLoad;

	public Scrollbar scrollBarLoad;

	public Scrollbar scrollBarDetailsLoad;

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

	public GameObject detailsLoad;

	public Text detailsTitleLoad;

	public Text detailsTextLoad;

	public Image detailsImageLoad;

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

	public Image instructionTextImageLB;

	public Image instructionTextImageRB;

	public Text pointTallyText;

	public Text sortByText;

	public GameObject controlInstructions;

	public MenuButtonHelper saveCharacterButton;

	public MenuButtonHelper deleteButton;

	public MenuButtonHelper sortByButton;

	public MenuButtonHelper clearCharacterButton;

	public MenuButtonHelper cancelButton;

	public MenuButtonHelper cancelButton2;

	public MenuButtonHelper loadButton;

	public bool sortByName;

	public GameObject scrollingMenuButtonGo;

	public ButtonHelper scrollingMenuButton;

	public List<ButtonHelper> buttonsLoad = new List<ButtonHelper>();

	public List<ButtonHelper> buttonsTraits = new List<ButtonHelper>();

	public List<ButtonHelper> buttonsItems = new List<ButtonHelper>();

	public List<ButtonHelper> buttonsAbilities = new List<ButtonHelper>();

	public float yOffset;

	public float numButtonsLoad;

	public float numButtonsTraits;

	public float numButtonsItems;

	public float numButtonsAbilities;

	public float numButtonsOnScreen;

	public float totalSizeLoad;

	public float totalSizeTraits;

	public float totalSizeItems;

	public float totalSizeAbilities;

	public ButtonHelper curSelectedButton;

	public int curSelectedButtonNum;

	public int twitchButtonNum;

	public bool twitchCountdownOn;

	public float twitchCountdown;

	public int twitchCountdownLimit;

	public List<GameObject> buttonCacheLoad = new List<GameObject>();

	public List<GameObject> buttonCacheTraits = new List<GameObject>();

	public List<GameObject> buttonCacheItems = new List<GameObject>();

	public List<GameObject> buttonCacheAbilities = new List<GameObject>();

	public bool justOpened;

	public bool justClosed;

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

	public string eyesType;

	public string eyesColor;

	public string startingHeadPiece;

	public Text bodyTypeText;

	public Text bodyColorText;

	public Text hairTypeText;

	public Text hairColorText;

	public Text facialHairText;

	public Text skinColorText;

	public Text legsColorText;

	public Text eyesTypeText;

	public Text eyesColorText;

	public Text startingHeadPieceText;

	public string abilityChosen;

	public string nameChosen;

	public string descriptionChosen;

	public int usedPoints;

	public int totalPoints;

	public int traitCount;

	public int traitLimit;

	public int itemCount;

	public int itemLimit;

	public GameObject slotAgent;

	public Agent dummyAgent;

	public List<string> bodyTypes = new List<string>();

	public List<string> bodyColors = new List<string>();

	public List<string> hairTypes = new List<string>();

	public List<string> facialHairTypes = new List<string>();

	public List<string> hairColors = new List<string>();

	public List<string> skinColors = new List<string>();

	public List<string> legsColors = new List<string>();

	public List<string> eyesTypes = new List<string>();

	public List<string> eyesColors = new List<string>();

	public List<string> startingHeadPieces = new List<string>();

	public string selectedSpace;

	public string previousSelectedSpace;

	public string previousSelectedSpaceLoad;

	public MenuButtonHelper strengthButton;

	public MenuButtonHelper enduranceButton;

	public MenuButtonHelper accuracyButton;

	public MenuButtonHelper speedButton;

	public MenuButtonHelper bodyTypeButton;

	public MenuButtonHelper bodyColorButton;

	public MenuButtonHelper hairTypeButton;

	public MenuButtonHelper hairColorButton;

	public MenuButtonHelper facialHairButton;

	public MenuButtonHelper skinColorButton;

	public MenuButtonHelper legsColorButton;

	public MenuButtonHelper eyesTypeButton;

	public MenuButtonHelper eyesColorButton;

	public MenuButtonHelper startingHeadPieceButton;

	public MenuButtonHelper randomizeButton;

	public Selectable curSelectedBasicDetails;

	public Selectable curSelectedAppearance;

	public Selectable curSelectedAttributes;

	public Selectable curSelectedTraits;

	public Selectable curSelectedItems;

	public Selectable curSelectedAbilities;

	public int curSelectedChildTraits;

	public int curSelectedChildItems;

	public int curSelectedChildAbilities;

	public Selectable previousCurSelectedMenuGUI;

	public Selectable previousCurSelectedMainGUI;

	public Selectable previousCurSelectedMainGUILoad;

	public Canvas canvas;

	public int slotNumber;

	public bool showingCharacterCreation;

	private bool needSave;

	private bool openedAlready;

	public List<Unlock> smallTraitList = new List<Unlock>();

	public List<InvItem> smallRewardList = new List<InvItem>();

	public List<string> smallLevelFeelingList = new List<string>();

	private float MinDetailsScroll = 211f;

	private float MaxDetailsScroll;

	private float DetailsScrollSpeed = 100f;

	private string previousButtonName;

	private int openLoadCount;

	public bool cantPressButtons;

	private bool justDeleted;

	private List<string> removeCustomCharacters = new List<string>();

	public bool loadedCharacter;

	public bool deleteMode;

	public string curDeleting;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.tr = base.transform;
		this.canvas = base.GetComponent<Canvas>();
		this.titleText = this.tr.Find("CharacterCreationTitle").GetComponent<Text>();
		this.menuSelector = this.tr.Find("MenuSelector").transform;
		this.menuSelectorText = this.menuSelector.Find("Text2").GetComponent<Text>();
		this.attributesMenu = this.tr.Find("Attributes");
		this.savePrompt = this.tr.Find("SavePrompt");
		this.clearCharacterPrompt = this.tr.Find("ClearCharacterPrompt");
		this.cancelPrompt = this.tr.Find("CancelPrompt");
		this.notification = this.tr.Find("Notification");
		this.loadMenu = this.tr.Find("LoadSelection");
		this.loadMenuTitleText = this.loadMenu.Find("LoadSelectionTitle").GetComponent<Text>();
		this.deletePrompt = this.loadMenu.transform.Find("DeletePrompt");
		this.traitsMenu = this.tr.Find("TraitSelection");
		this.itemsMenu = this.tr.Find("ItemSelection");
		this.basicDetails = this.tr.Find("BasicDetails");
		this.appearance = this.tr.Find("Appearance");
		this.pointTally = this.tr.Find("PointTally").transform;
		this.pointTallyText = this.pointTally.Find("DetailsText").GetComponent<Text>();
		this.strengthButton = this.attributesMenu.Find("Strength").GetComponent<MenuButtonHelper>();
		this.enduranceButton = this.attributesMenu.Find("Endurance").GetComponent<MenuButtonHelper>();
		this.accuracyButton = this.attributesMenu.Find("Accuracy").GetComponent<MenuButtonHelper>();
		this.speedButton = this.attributesMenu.Find("Speed").GetComponent<MenuButtonHelper>();
		this.bodyTypeButton = this.appearance.Find("BodyType").GetComponent<MenuButtonHelper>();
		this.bodyColorButton = this.appearance.Find("BodyColor").GetComponent<MenuButtonHelper>();
		this.hairTypeButton = this.appearance.Find("HairType").GetComponent<MenuButtonHelper>();
		this.hairColorButton = this.appearance.Find("HairColor").GetComponent<MenuButtonHelper>();
		this.facialHairButton = this.appearance.Find("FacialHair").GetComponent<MenuButtonHelper>();
		this.skinColorButton = this.appearance.Find("SkinColor").GetComponent<MenuButtonHelper>();
		this.legsColorButton = this.appearance.Find("LegsColor").GetComponent<MenuButtonHelper>();
		this.eyesTypeButton = this.appearance.Find("EyesType").GetComponent<MenuButtonHelper>();
		this.eyesColorButton = this.appearance.Find("EyesColor").GetComponent<MenuButtonHelper>();
		this.startingHeadPieceButton = this.appearance.Find("StartingHeadPiece").GetComponent<MenuButtonHelper>();
		this.randomizeButton = this.appearance.Find("Randomize").GetComponent<MenuButtonHelper>();
		this.saveCharacterButton = this.pointTally.Find("SaveCharacterButton").GetComponent<MenuButtonHelper>();
		this.deleteButton = this.loadMenu.Find("DeleteCharacterButton").GetComponent<MenuButtonHelper>();
		this.sortByButton = this.tr.Find("SortByButton").GetComponent<MenuButtonHelper>();
		this.sortByText = this.tr.Find("SortByText").GetComponent<Text>();
		this.clearCharacterButton = this.tr.Find("ClearCharacterButton").GetComponent<MenuButtonHelper>();
		this.cancelButton = this.tr.Find("Cancel").GetComponent<MenuButtonHelper>();
		this.cancelButton2 = this.loadMenu.Find("Cancel").GetComponent<MenuButtonHelper>();
		this.loadButton = this.tr.Find("LoadCharacterButton").GetComponent<MenuButtonHelper>();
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
		this.eyesTypeText = this.appearance.Find("EyesType").Find("Text2").GetComponent<Text>();
		this.eyesColorText = this.appearance.Find("EyesColor").Find("Text2").GetComponent<Text>();
		this.startingHeadPieceText = this.appearance.Find("StartingHeadPiece").Find("Text2").GetComponent<Text>();
		this.characterName = this.basicDetails.Find("CharacterName");
		this.characterDescription = this.basicDetails.Find("CharacterDescription");
		this.characterNameField = this.basicDetails.Find("CharacterName").transform.Find("CharacterNameField").GetComponent<InputField>();
		this.descriptionField = this.basicDetails.Find("CharacterDescription").transform.Find("CharacterDescriptionField").GetComponent<InputField>();
		this.abilitiesMenu = this.tr.Find("AbilitiesSelection");
		this.scrollViewLoad = this.loadMenu.Find("ScrollView").GetComponent<ScrollRect>();
		this.contentLoad = this.scrollViewLoad.transform.Find("Content").gameObject;
		this.scrollBarLoad = this.loadMenu.Find("Scrollbar").GetComponent<Scrollbar>();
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
		this.detailsLoad = this.loadMenu.Find("Details").gameObject;
		this.detailsTitleLoad = this.detailsLoad.transform.Find("DetailsTitle").GetComponent<Text>();
		this.detailsTextLoad = this.detailsLoad.transform.Find("DetailsText").GetComponent<Text>();
		this.detailsImageLoad = this.detailsLoad.transform.Find("DetailsImage").GetComponent<Image>();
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
		this.instructionTextImageLB = this.instructionText.Find("InstructionTextImageLB").GetComponent<Image>();
		this.instructionTextImageRB = this.instructionText.Find("InstructionTextImageRB").GetComponent<Image>();
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.detailsTextAttributes.resizeTextForBestFit = false;
			this.detailsTextLoad.resizeTextForBestFit = false;
			this.detailsTextTraits.resizeTextForBestFit = false;
			this.detailsTextItems.resizeTextForBestFit = false;
			this.detailsTextAbilities.resizeTextForBestFit = false;
		}
		this.nuggetSlot = this.tr.Find("NuggetSlot").GetComponent<NuggetSlot>();
		this.yOffset = 46f;
		this.numButtonsOnScreen = 16f;
		this.canPressButtons = true;
		int num = 130;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f), this.contentLoad.transform);
			this.buttonCacheLoad.Add(gameObject);
			gameObject.SetActive(false);
			gameObject.GetComponent<ButtonHelper>().isScrollingMenuButton = true;
		}
		for (int j = 0; j < num; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f), this.contentTraits.transform);
			this.buttonCacheTraits.Add(gameObject2);
			gameObject2.SetActive(false);
			gameObject2.GetComponent<ButtonHelper>().isScrollingMenuButton = true;
		}
		for (int k = 0; k < num; k++)
		{
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f), this.contentItems.transform);
			this.buttonCacheItems.Add(gameObject3);
			gameObject3.SetActive(false);
			gameObject3.GetComponent<ButtonHelper>().isScrollingMenuButton = true;
		}
		for (int l = 0; l < num; l++)
		{
			GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f), this.contentAbilities.transform);
			this.buttonCacheAbilities.Add(gameObject4);
			gameObject4.SetActive(false);
			gameObject4.GetComponent<ButtonHelper>().isScrollingMenuButton = true;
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
		this.bodyTypes.Add("Guard2");
		this.bodyTypes.Add("Hacker");
		this.bodyTypes.Add("Hobo");
		this.bodyTypes.Add("OfficeDrone");
		this.bodyTypes.Add("ResistanceLeader");
		this.bodyTypes.Add("Robot");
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
		this.bodyTypes.Add("UpperCruster");
		this.bodyTypes.Add("Mafia");
		this.bodyTypes.Add("Cop2");
		this.bodyTypes.Add("Musician");
		this.bodyTypes.Add("Clerk");
		this.bodyTypes.Add("ButlerBot");
		this.bodyTypes.Add("CopBot");
		this.bodyTypes.Add("Alien");
		this.bodyTypes.Add("Firefighter");
		if (this.gc.level6Ready)
		{
			this.bodyTypes.Add("Mayor");
		}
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
		this.bodyTypes.Add("G_Shopkeeper");
		this.bodyTypes.Add("G_Slave");
		this.bodyTypes.Add("G_Slavemaster");
		this.bodyTypes.Add("G_Soldier");
		this.bodyTypes.Add("G_Thief");
		this.bodyTypes.Add("G_Vampire");
		this.bodyTypes.Add("G_WerewolfB");
		this.bodyTypes.Add("G_Worker");
		this.bodyTypes.Add("G_Wrestler");
		this.bodyTypes.Add("G_UpperCruster");
		this.bodyTypes.Add("G_Mafia");
		this.bodyTypes.Add("G_Cop2");
		this.bodyTypes.Add("G_Musician");
		this.bodyTypes.Add("G_Clerk");
		this.bodyTypes.Add("G_CopBot");
		this.bodyTypes.Add("G_Firefighter");
		if (this.gc.level6Ready)
		{
			this.bodyTypes.Add("G_Mayor");
		}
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
		this.hairTypes.Add("CopBotHead");
		this.hairTypes.Add("ButlerBotHead");
		this.hairTypes.Add("WerewolfHead");
		this.hairTypes.Add("AlienHead");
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
		this.hairColors.Add("White");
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
		this.skinColors.Add("White");
		this.skinColors.Add("Black");
		this.skinColors.Add("Grey");
		this.skinColors.Add("Brown");
		this.skinColors.Add("Blonde");
		this.skinColors.Add("Orange");
		this.skinColors.Add("Red");
		this.skinColors.Add("Green");
		this.skinColors.Add("Blue");
		this.skinColors.Add("Purple");
		this.skinColors.Add("Pink");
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
		this.eyesTypes.Add("Eyes");
		this.eyesTypes.Add("EyesWide");
		this.eyesTypes.Add("EyesNarrow");
		this.eyesTypes.Add("EyesCannibal");
		this.eyesTypes.Add("EyesZombie");
		this.eyesTypes.Add("EyesDead");
		this.eyesColors.Add("White");
		this.eyesColors.Add("Brown");
		this.eyesColors.Add("Black");
		this.eyesColors.Add("Blonde");
		this.eyesColors.Add("Orange");
		this.eyesColors.Add("Grey");
		this.eyesColors.Add("Red");
		this.eyesColors.Add("Green");
		this.eyesColors.Add("Purple");
		this.eyesColors.Add("Pink");
		this.eyesColors.Add("Blue");
		this.startingHeadPieces.Add(string.Empty);
		this.startingHeadPieces.Add("CopHat");
		this.startingHeadPieces.Add("DoctorHeadLamp");
		this.startingHeadPieces.Add("HatBlue");
		this.startingHeadPieces.Add("HatRed");
		this.startingHeadPieces.Add("Sunglasses");
		this.startingHeadPieces.Add("HackerGlasses");
		this.startingHeadPieces.Add("ThiefHat");
		this.startingHeadPieces.Add("Fedora");
		this.startingHeadPieces.Add("FireHelmet");
		this.startingHeadPieces.Add("Cop2Hat");
		this.startingHeadPieces.Add("Headphones");
	}

	private IEnumerator JustOpenedYield()
	{
		yield return null;
		this.justOpened = false;
		yield break;
	}

	private IEnumerator JustClosedYield()
	{
		this.justClosed = true;
		yield return null;
		this.justClosed = false;
		yield break;
	}

	public bool CanHaveTrait(Unlock myUnlock)
	{
		return !myUnlock.notOnClient || this.gc.serverPlayer;
	}

	public void CreatePointTallyText()
	{
		this.usedPoints = 0;
		this.traitCount = 0;
		this.itemCount = 0;
		bool flag = false;
		int num = this.endurance * 2;
		int num2 = this.strength * 2;
		int num3 = this.speed * 2;
		int num4 = this.accuracy * 2;
		this.usedPoints += num + num2 + num3 + num4;
		Unlock unlock = this.gc.unlocks.GetUnlock(this.abilityChosen, "Ability");
		if (unlock != null)
		{
			this.usedPoints += unlock.cost3;
		}
		foreach (Unlock unlock2 in this.traitsChosen)
		{
			try
			{
				this.usedPoints += unlock2.cost3;
				this.traitCount++;
			}
			catch
			{
			}
		}
		foreach (Unlock unlock3 in this.itemsChosen)
		{
			try
			{
				this.usedPoints += unlock3.cost3;
				this.itemCount++;
			}
			catch
			{
			}
		}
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
		string text5;
		if (this.usedPoints > this.totalPoints)
		{
			Text text4 = this.pointTallyText;
			text5 = text4.text;
			text4.text = string.Concat(new object[]
			{
				text5,
				"<color=red>",
				this.gc.nameDB.GetName("TotalPoints", "Interface"),
				": ",
				this.usedPoints,
				" / ",
				this.totalPoints,
				"</color>\n"
			});
			flag = true;
		}
		else
		{
			Text text6 = this.pointTallyText;
			text5 = text6.text;
			text6.text = string.Concat(new object[]
			{
				text5,
				this.gc.nameDB.GetName("TotalPoints", "Interface"),
				": ",
				this.usedPoints,
				" / ",
				this.totalPoints,
				"\n"
			});
		}
		if (this.traitCount > this.traitLimit)
		{
			Text text7 = this.pointTallyText;
			text5 = text7.text;
			text7.text = string.Concat(new object[]
			{
				text5,
				"<color=red>",
				this.gc.nameDB.GetName("TraitUnlocks", "Interface"),
				": ",
				this.traitCount,
				" / ",
				this.traitLimit,
				"</color>\n"
			});
			flag = true;
		}
		else
		{
			Text text8 = this.pointTallyText;
			text5 = text8.text;
			text8.text = string.Concat(new object[]
			{
				text5,
				this.gc.nameDB.GetName("TraitUnlocks", "Interface"),
				": ",
				this.traitCount,
				" / ",
				this.traitLimit,
				"\n"
			});
		}
		if (this.itemCount > this.itemLimit)
		{
			Text text9 = this.pointTallyText;
			text5 = text9.text;
			text9.text = string.Concat(new object[]
			{
				text5,
				"<color=red>",
				this.gc.nameDB.GetName("ItemUnlocks", "Interface"),
				": ",
				this.itemCount,
				" / ",
				this.itemLimit,
				"</color>\n"
			});
			flag = true;
		}
		else
		{
			Text text10 = this.pointTallyText;
			text5 = text10.text;
			text10.text = string.Concat(new object[]
			{
				text5,
				this.gc.nameDB.GetName("ItemUnlocks", "Interface"),
				": ",
				this.itemCount,
				" / ",
				this.itemLimit,
				"\n"
			});
		}
		if (flag)
		{
			Text text11 = this.pointTallyText;
			text11.text = text11.text + "<color=red>" + this.gc.nameDB.GetName("ExceededPoints", "Interface") + "</color>\n";
		}
		Text text12 = this.pointTallyText;
		text12.text += "\n";
		Text text13 = this.pointTallyText;
		text5 = text13.text;
		text13.text = string.Concat(new object[]
		{
			text5,
			"<color=yellow>- ",
			this.gc.nameDB.GetName("Stats", "Interface"),
			" - </color>\n",
			this.gc.nameDB.GetName("Endurance", "Interface"),
			": ",
			this.endurance + 1,
			"/4 | <color=orange>",
			num,
			"</color>\n",
			this.gc.nameDB.GetName("Speed", "Interface"),
			": ",
			this.speed + 1,
			"/4 | <color=orange>",
			num3,
			"</color>\n",
			this.gc.nameDB.GetName("Strength", "Interface"),
			": ",
			this.strength + 1,
			"/4 | <color=orange>",
			num2,
			"</color>\n",
			this.gc.nameDB.GetName("Accuracy", "Interface"),
			": ",
			this.accuracy + 1,
			"/4 | <color=orange>",
			num4,
			"</color>\n"
		});
		if (this.abilityChosen != null && this.abilityChosen != string.Empty)
		{
			Text text14 = this.pointTallyText;
			text14.text = text14.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " -</color>\n";
			if (unlock != null)
			{
				Text text15 = this.pointTallyText;
				text5 = text15.text;
				text15.text = string.Concat(new object[]
				{
					text5,
					"<color=white>",
					this.gc.nameDB.GetName(this.abilityChosen, "Item"),
					"</color> | <color=orange>",
					unlock.cost3,
					"</color>\n"
				});
			}
		}
		if (this.traitsChosen.Count > 0)
		{
			Text text16 = this.pointTallyText;
			text16.text = text16.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " -</color>\n";
		}
		foreach (Unlock unlock4 in this.traitsChosen)
		{
			try
			{
				Text text17 = this.pointTallyText;
				text17.text += this.gc.nameDB.GetName(unlock4.unlockName, "StatusEffect");
				if (unlock4.cost3 < 0)
				{
					Text text18 = this.pointTallyText;
					text5 = text18.text;
					text18.text = string.Concat(new object[] { text5, " | <color=lime>", unlock4.cost3, "</color>\n" });
				}
				else
				{
					Text text19 = this.pointTallyText;
					text5 = text19.text;
					text19.text = string.Concat(new object[] { text5, " | <color=orange>", unlock4.cost3, "</color>\n" });
				}
			}
			catch
			{
			}
		}
		if (this.itemsChosen.Count > 0)
		{
			Text text20 = this.pointTallyText;
			text20.text = text20.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " -</color>\n";
		}
		foreach (Unlock unlock5 in this.itemsChosen)
		{
			try
			{
				Text text21 = this.pointTallyText;
				text5 = text21.text;
				text21.text = string.Concat(new object[]
				{
					text5,
					this.gc.nameDB.GetName(unlock5.unlockName, "Item"),
					" | <color=orange>",
					unlock5.cost3,
					"</color>"
				});
				Text text22 = this.pointTallyText;
				text22.text += "\n";
			}
			catch
			{
			}
		}
	}

	public bool HasUnlock(string listType, string unlockName)
	{
		if (listType == "Traits")
		{
			foreach (Unlock unlock in this.traitsChosen)
			{
				try
				{
					if (unlock.unlockName == unlockName)
					{
						return true;
					}
				}
				catch
				{
				}
			}
		}
		else if (listType == "Items")
		{
			foreach (Unlock unlock2 in this.itemsChosen)
			{
				try
				{
					if (unlock2.unlockName == unlockName)
					{
						return true;
					}
				}
				catch
				{
				}
			}
		}
		return false;
	}

	public void AddToList(string listType, string unlockName)
	{
		if (listType == "Traits")
		{
			foreach (Unlock unlock in this.gc.sessionDataBig.traitUnlocksCharacterCreation)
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
			foreach (Unlock unlock2 in this.gc.sessionDataBig.itemUnlocksCharacterCreation)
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

	public void DoCancellations(ButtonHelper myButton)
	{
		foreach (string text in myButton.scrollingButtonUnlock.cancellations)
		{
			if (this.HasUnlock("Traits", text))
			{
				foreach (ButtonHelper buttonHelper in this.buttonsTraits)
				{
					if (buttonHelper.scrollingButtonType == text)
					{
						buttonHelper.scrollingHighlighted = false;
						SpriteState spriteState = default(SpriteState);
						spriteState.highlightedSprite = buttonHelper.solidObjectButton;
						buttonHelper.button.spriteState = spriteState;
						this.RemoveFromList("Traits", buttonHelper.scrollingButtonType);
					}
				}
			}
			if (this.HasUnlock("Items", text))
			{
				foreach (ButtonHelper buttonHelper2 in this.buttonsItems)
				{
					if (buttonHelper2.scrollingButtonType == text)
					{
						buttonHelper2.scrollingHighlighted = false;
						SpriteState spriteState2 = default(SpriteState);
						spriteState2.highlightedSprite = buttonHelper2.solidObjectButton;
						buttonHelper2.button.spriteState = spriteState2;
						this.RemoveFromList("Items", buttonHelper2.scrollingButtonType);
					}
				}
			}
			foreach (ButtonHelper buttonHelper3 in this.buttonsAbilities)
			{
				if (buttonHelper3.scrollingButtonType == text && text == this.abilityChosen)
				{
					buttonHelper3.scrollingHighlighted = false;
					SpriteState spriteState3 = default(SpriteState);
					spriteState3.highlightedSprite = buttonHelper3.solidObjectButton;
					buttonHelper3.button.spriteState = spriteState3;
					this.abilityChosen = string.Empty;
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
			bool flag = true;
			bool flag2 = true;
			if (!unlock.unlocked)
			{
				bool flag3 = false;
				foreach (string text in unlock.prerequisites)
				{
					if (!this.gc.unlocks.IsUnlocked(text, unlockType))
					{
						flag2 = false;
					}
					if (this.gc.unlocks.HasUnlock(text, "Agent"))
					{
						flag3 = true;
						if (!this.gc.unlocks.IsUnlocked(text, "Agent"))
						{
							flag = false;
							flag2 = false;
						}
					}
				}
				if (flag && flag3)
				{
					unlock.nowAvailable = true;
					unlock.unlocked = true;
				}
				else if (flag2)
				{
					unlock.nowAvailable = true;
				}
				if (unlock.nowAvailable && !unlock.unlocked)
				{
					list2.Add(unlock);
				}
			}
		}
		foreach (Unlock unlock2 in myUnlockList)
		{
			if (unlock2.unlocked)
			{
				list.Add(unlock2);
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
			foreach (Unlock unlock4 in list)
			{
				this.listUnlocksItems.Add(unlock4);
			}
			foreach (Unlock unlock5 in list2)
			{
				this.listUnlocksItems.Add(unlock5);
			}
			foreach (Unlock unlock6 in list3)
			{
				this.listUnlocksItems.Add(unlock6);
			}
			foreach (Unlock unlock7 in myUnlockList)
			{
				this.listUnlocksItems.Add(unlock7);
			}
			Unlock unlock8 = new Unlock("ClearAllItems", "Item", true);
			this.listUnlocksItems.Insert(0, unlock8);
		}
		else if (unlockType == "Trait")
		{
			foreach (Unlock unlock9 in list)
			{
				this.listUnlocksTraits.Add(unlock9);
			}
			foreach (Unlock unlock10 in list2)
			{
				this.listUnlocksTraits.Add(unlock10);
			}
			foreach (Unlock unlock11 in list3)
			{
				this.listUnlocksTraits.Add(unlock11);
			}
			foreach (Unlock unlock12 in myUnlockList)
			{
				this.listUnlocksTraits.Add(unlock12);
			}
			Unlock unlock13 = new Unlock("ClearAllTraits", "Trait", true);
			this.listUnlocksTraits.Insert(0, unlock13);
		}
		else if (unlockType == "Ability")
		{
			foreach (Unlock unlock14 in list)
			{
				this.listUnlocksAbilities.Add(unlock14);
			}
			foreach (Unlock unlock15 in list2)
			{
				this.listUnlocksAbilities.Add(unlock15);
			}
			foreach (Unlock unlock16 in list3)
			{
				this.listUnlocksAbilities.Add(unlock16);
			}
			foreach (Unlock unlock17 in myUnlockList)
			{
				this.listUnlocksAbilities.Add(unlock17);
			}
		}
	}

	public void OpenCharacterCreation()
	{
		this.OpenCharacterCreation(false);
	}

	public void OpenCharacterCreation(bool resetting)
	{
		this.justOpened = true;
		this.showingCharacterCreation = true;
		if (resetting)
		{
			this.loadedCharacter = true;
		}
		else if (this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] != string.Empty && this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] != null)
		{
			this.selectedSpace = "BasicDetails";
			if (this.agent.controllerType != "Keyboard")
			{
				this.gc.menuGUI.curSelected = this.characterName.GetComponent<Selectable>();
				this.curSelectedBasicDetails = this.gc.menuGUI.curSelected;
			}
			this.menuSelectorText.text = this.gc.nameDB.GetName("BasicDetails", "Interface");
			this.deletePrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptDeleteCharacter", "Interface");
			this.basicDetails.gameObject.SetActive(true);
			this.appearance.gameObject.SetActive(false);
			this.savePrompt.gameObject.SetActive(false);
			this.clearCharacterPrompt.gameObject.SetActive(false);
			this.cancelPrompt.gameObject.SetActive(false);
			this.notification.gameObject.SetActive(false);
			this.deletePrompt.gameObject.SetActive(false);
			this.attributesMenu.gameObject.SetActive(false);
			this.loadMenu.gameObject.SetActive(false);
			this.traitsMenu.gameObject.SetActive(false);
			this.itemsMenu.gameObject.SetActive(false);
			this.abilitiesMenu.gameObject.SetActive(false);
			this.dummyAgent = GameObject.Find("DummyAgent").GetComponent<Agent>();
			this.LoadCharacter(this.gc.sessionDataBig.customCharacterSlots[this.slotNumber], false);
		}
		else
		{
			this.selectedSpace = "BasicDetails";
			if (this.agent.controllerType != "Keyboard")
			{
				this.gc.menuGUI.curSelected = this.characterName.GetComponent<Selectable>();
				this.curSelectedBasicDetails = this.gc.menuGUI.curSelected;
			}
			this.menuSelectorText.text = this.gc.nameDB.GetName("BasicDetails", "Interface");
			this.deletePrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptDeleteCharacter", "Interface");
			this.basicDetails.gameObject.SetActive(true);
			this.appearance.gameObject.SetActive(false);
			this.savePrompt.gameObject.SetActive(false);
			this.clearCharacterPrompt.gameObject.SetActive(false);
			this.cancelPrompt.gameObject.SetActive(false);
			this.notification.gameObject.SetActive(false);
			this.deletePrompt.gameObject.SetActive(false);
			this.attributesMenu.gameObject.SetActive(false);
			this.loadMenu.gameObject.SetActive(false);
			this.traitsMenu.gameObject.SetActive(false);
			this.itemsMenu.gameObject.SetActive(false);
			this.abilitiesMenu.gameObject.SetActive(false);
			this.nameChosen = string.Empty;
			this.descriptionChosen = string.Empty;
			this.bodyType = this.bodyTypes[0];
			this.bodyColor = this.bodyColors[0];
			this.hairType = this.hairTypes[0];
			this.hairColor = this.hairColors[0];
			this.facialHair = this.facialHairTypes[0];
			this.skinColor = this.skinColors[0];
			this.legsColor = this.legsColors[0];
			this.eyesType = this.eyesTypes[0];
			this.eyesColor = this.eyesColors[0];
			this.startingHeadPiece = this.startingHeadPieces[0];
			this.endurance = 0;
			this.strength = 0;
			this.accuracy = 0;
			this.speed = 0;
			this.traitsChosen.Clear();
			this.itemsChosen.Clear();
			this.abilityChosen = string.Empty;
			this.characterNameField.text = this.nameChosen;
			this.descriptionField.text = this.descriptionChosen;
			this.enduranceTextAmount.text = string.Empty + (this.endurance + 1);
			this.strengthTextAmount.text = string.Empty + (this.strength + 1);
			this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
			this.speedTextAmount.text = string.Empty + (this.speed + 1);
			this.dummyAgent = GameObject.Find("DummyAgent").GetComponent<Agent>();
			this.ShowSlotAgent();
			foreach (ButtonHelper buttonHelper in this.buttonsTraits)
			{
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
				buttonHelper3.scrollingHighlighted = false;
				buttonHelper3.scrollingHighlighted2 = false;
				buttonHelper3.scrollingHighlighted3 = false;
				SpriteState spriteState3 = default(SpriteState);
				spriteState3.highlightedSprite = buttonHelper3.solidObjectButton;
				buttonHelper3.button.spriteState = spriteState3;
				buttonHelper3.button.interactable = true;
			}
			this.CreatePointTallyText();
			this.loadedCharacter = true;
		}
		if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items")
		{
			this.sortByButton.gameObject.SetActive(true);
			this.sortByText.gameObject.SetActive(true);
		}
		else
		{
			this.sortByButton.gameObject.SetActive(false);
			this.sortByText.gameObject.SetActive(false);
		}
		this.clearCharacterButton.gameObject.SetActive(true);
		if (this.agent.controllerType != "Keyboard")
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
							if (!(text == "Abilities"))
							{
								if (!(text == "Traits"))
								{
									if (text == "Items")
									{
										this.agent.mainGUI.curSelected = this.curSelectedItems;
									}
								}
								else
								{
									this.agent.mainGUI.curSelected = this.curSelectedTraits;
								}
							}
							else
							{
								this.agent.mainGUI.curSelected = this.curSelectedAbilities;
							}
						}
						else
						{
							this.agent.mainGUI.curSelected = this.curSelectedAttributes;
						}
					}
					else
					{
						this.agent.mainGUI.curSelected = this.curSelectedAppearance;
					}
				}
				else
				{
					this.agent.mainGUI.curSelected = this.curSelectedBasicDetails;
				}
			}
		}
		this.sortByText.text = this.gc.nameDB.GetName("SortByButton", "Interface");
		if (this.sortByName)
		{
			this.sortByButton.myText.text = this.gc.nameDB.GetName("SortByName", "Interface");
		}
		else
		{
			this.sortByButton.myText.text = this.gc.nameDB.GetName("SortByPointValue", "Interface");
		}
		this.titleText.text = this.gc.nameDB.GetName("CharacterCreation", "Interface");
		this.loadMenuTitleText.text = this.gc.nameDB.GetName("LoadCharacterTitle", "Interface");
		this.attributesMenu.Find("Endurance").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Endurance", "Interface") + " | <color=orange>2</color>";
		this.attributesMenu.Find("Speed").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Speed", "Interface") + " | <color=orange>2</color>";
		this.attributesMenu.Find("Strength").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Strength", "Interface") + " | <color=orange>2</color>";
		this.attributesMenu.Find("Accuracy").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Accuracy", "Interface") + " | <color=orange>2</color>";
		this.enduranceTextAmount.text = string.Empty + (this.endurance + 1);
		this.speedTextAmount.text = string.Empty + (this.speed + 1);
		this.strengthTextAmount.text = string.Empty + (this.strength + 1);
		this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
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
		this.appearance.Find("EyesType").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("EyesType", "Interface");
		this.appearance.Find("EyesColor").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("EyesColor", "Interface");
		this.appearance.Find("StartingHeadPiece").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Accessory", "Interface");
		this.appearance.Find("Randomize").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Randomize", "Interface");
		this.appearance.Find("ImportBodyInstructions").GetComponent<Text>().text = this.gc.nameDB.GetName("ImportBodyText", "Interface");
		if (this.gc.consoleVersion)
		{
			this.appearance.Find("ImportBodyInstructions").gameObject.SetActive(false);
		}
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.eyesTypeText.text = this.eyesType;
		this.eyesColorText.text = this.eyesColor;
		this.startingHeadPieceText.text = this.startingHeadPiece;
		this.totalPoints = 20;
		this.traitLimit = 8;
		this.itemLimit = 8;
		this.characterNameField.transform.Find("Placeholder").GetComponent<Text>().text = "(" + this.gc.nameDB.GetName("Required", "Interface") + ")";
		this.descriptionField.transform.Find("Placeholder").GetComponent<Text>().text = "(" + this.gc.nameDB.GetName("Optional", "Interface") + ")";
		this.CreatePointTallyText();
		base.StartCoroutine(this.JustOpenedYield());
		this.detailsTextTraits.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 779f);
		this.detailsTextTraits.GetComponent<RectTransform>().localPosition = new Vector2(0f, -84f);
		this.detailsTextItems.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
		this.detailsTextItems.GetComponent<RectTransform>().localPosition = new Vector2(0f, -8f);
		this.detailsTextAbilities.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
		this.detailsTextAbilities.GetComponent<RectTransform>().localPosition = new Vector2(0f, -8f);
		this.titleText.color = Color.white;
		this.numButtonsItems = (float)Unlock.itemCountCharacterCreation;
		this.listUnlocksItems.Clear();
		this.SortUnlocks(this.gc.sessionDataBig.itemUnlocksCharacterCreation, "Item");
		this.numButtonsTraits = (float)Unlock.traitCountCharacterCreation;
		this.listUnlocksTraits.Clear();
		this.SortUnlocks(this.gc.sessionDataBig.traitUnlocksCharacterCreation, "Trait");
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
		foreach (ButtonHelper buttonHelper4 in this.buttonsTraits)
		{
			if (buttonHelper4 != null)
			{
				buttonHelper4.gameObject.SetActive(false);
			}
			buttonHelper4.scrollingHighlighted = false;
			buttonHelper4.scrollingHighlighted2 = false;
			buttonHelper4.scrollingHighlighted3 = false;
			SpriteState spriteState4 = default(SpriteState);
			spriteState4.highlightedSprite = buttonHelper4.solidObjectButton;
			buttonHelper4.button.spriteState = spriteState4;
			buttonHelper4.button.interactable = true;
		}
		foreach (ButtonHelper buttonHelper5 in this.buttonsItems)
		{
			if (buttonHelper5 != null)
			{
				buttonHelper5.gameObject.SetActive(false);
			}
			buttonHelper5.scrollingHighlighted = false;
			buttonHelper5.scrollingHighlighted2 = false;
			buttonHelper5.scrollingHighlighted3 = false;
			SpriteState spriteState5 = default(SpriteState);
			spriteState5.highlightedSprite = buttonHelper5.solidObjectButton;
			buttonHelper5.button.spriteState = spriteState5;
			buttonHelper5.button.interactable = true;
		}
		foreach (ButtonHelper buttonHelper6 in this.buttonsAbilities)
		{
			if (buttonHelper6 != null)
			{
				buttonHelper6.gameObject.SetActive(false);
			}
			buttonHelper6.scrollingHighlighted = false;
			buttonHelper6.scrollingHighlighted2 = false;
			buttonHelper6.scrollingHighlighted3 = false;
			SpriteState spriteState6 = default(SpriteState);
			spriteState6.highlightedSprite = buttonHelper6.solidObjectButton;
			buttonHelper6.button.spriteState = spriteState6;
			buttonHelper6.button.interactable = true;
		}
		this.buttonsTraits.Clear();
		this.buttonsItems.Clear();
		this.buttonsAbilities.Clear();
		this.detailsTitleLoad.text = string.Empty;
		this.detailsTextLoad.text = string.Empty;
		this.detailsImageLoad.gameObject.SetActive(false);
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
		this.twitchCountdownLimit = this.gc.sessionDataBig.twitchVoteDuration;
		this.twitchButtonNum = 0;
		this.gc.twitchFunctions.voteCount = new int[20];
		this.timeOnMenu = 0f;
		this.canPressButtons = true;
		base.GetComponent<CanvasGroup>().blocksRaycasts = true;
		this.needSave = false;
		this.smallTraitList.Clear();
		this.smallRewardList.Clear();
		this.smallLevelFeelingList.Clear();
		float num = -(this.yOffset / 2f);
		this.totalSizeTraits = (this.numButtonsTraits + 1f) * this.yOffset;
		this.totalSizeItems = (this.numButtonsItems + 1f) * this.yOffset;
		this.totalSizeAbilities = this.numButtonsAbilities * this.yOffset;
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, this.totalSizeLoad);
		RectTransform component2 = this.contentTraits.GetComponent<RectTransform>();
		component2.sizeDelta = new Vector2(component2.rect.width, this.totalSizeTraits);
		RectTransform component3 = this.contentItems.GetComponent<RectTransform>();
		component3.sizeDelta = new Vector2(component3.rect.width, this.totalSizeItems);
		RectTransform component4 = this.contentAbilities.GetComponent<RectTransform>();
		component4.sizeDelta = new Vector2(component4.rect.width, this.totalSizeAbilities);
		base.StartCoroutine(this.MakeButtonsVisible());
		int num2 = 0;
		while ((float)num2 < this.numButtonsTraits + 1f)
		{
			GameObject gameObject = this.buttonCacheTraits[num2];
			gameObject.SetActive(true);
			ButtonHelper component5 = gameObject.GetComponent<ButtonHelper>();
			component5.transform.localScale = new Vector3(1f, 1f, 1f);
			component5.transform.localPosition = new Vector3(0f, num, 0f);
			component5.mainGUI = this.agent.mainGUI;
			component5.worldSpaceGUI = this.agent.worldSpaceGUI;
			component5.characterCreation = this;
			component5.myText.resizeTextForBestFit = true;
			component5.scrollingButtonNum = num2;
			component5.agent = this.agent;
			component5.scrollingButtonUnlock = null;
			component5.scrollingButtonItem = null;
			component5.scrollingButtonTrait = null;
			component5.scrollingButtonAgentName = string.Empty;
			component5.scrollingButtonLevelFeeling = string.Empty;
			component5.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsTraits.Add(component5);
			num -= this.yOffset;
			this.SetupTraits(component5, this.listUnlocksTraits[num2]);
			num2++;
		}
		num = -(this.yOffset / 2f);
		int num3 = 0;
		while ((float)num3 < this.numButtonsItems + 1f)
		{
			GameObject gameObject2 = this.buttonCacheItems[num3];
			gameObject2.SetActive(true);
			ButtonHelper component6 = gameObject2.GetComponent<ButtonHelper>();
			component6.transform.localScale = new Vector3(1f, 1f, 1f);
			component6.transform.localPosition = new Vector3(0f, num, 0f);
			component6.mainGUI = this.agent.mainGUI;
			component6.worldSpaceGUI = this.agent.worldSpaceGUI;
			component6.characterCreation = this;
			component6.myText.resizeTextForBestFit = true;
			component6.scrollingButtonNum = num3;
			component6.agent = this.agent;
			component6.scrollingButtonUnlock = null;
			component6.scrollingButtonItem = null;
			component6.scrollingButtonTrait = null;
			component6.scrollingButtonAgentName = string.Empty;
			component6.scrollingButtonLevelFeeling = string.Empty;
			component6.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsItems.Add(component6);
			num -= this.yOffset;
			this.SetupItems(component6, this.listUnlocksItems[num3]);
			num3++;
		}
		num = -(this.yOffset / 2f);
		int num4 = 0;
		while ((float)num4 < this.numButtonsAbilities)
		{
			GameObject gameObject3 = this.buttonCacheAbilities[num4];
			gameObject3.SetActive(true);
			ButtonHelper component7 = gameObject3.GetComponent<ButtonHelper>();
			component7.transform.localScale = new Vector3(1f, 1f, 1f);
			component7.transform.localPosition = new Vector3(0f, num, 0f);
			component7.mainGUI = this.agent.mainGUI;
			component7.worldSpaceGUI = this.agent.worldSpaceGUI;
			component7.characterCreation = this;
			component7.myText.resizeTextForBestFit = true;
			component7.scrollingButtonNum = num4;
			component7.agent = this.agent;
			component7.scrollingButtonUnlock = null;
			component7.scrollingButtonItem = null;
			component7.scrollingButtonTrait = null;
			component7.scrollingButtonAgentName = string.Empty;
			component7.scrollingButtonLevelFeeling = string.Empty;
			component7.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsAbilities.Add(component7);
			num -= this.yOffset;
			this.SetupAbilities(component7, this.listUnlocksAbilities[num4]);
			num4++;
		}
		if (this.needSave)
		{
			this.gc.unlocks.SaveUnlockData();
		}
		if (!this.openedAlready)
		{
			this.openedAlready = true;
			if (this.agent.controllerType != "Keyboard")
			{
				this.curSelectedBasicDetails = this.characterName.GetComponent<Selectable>();
				this.curSelectedAppearance = this.bodyTypeButton.GetComponent<Selectable>();
				this.curSelectedAttributes = this.enduranceButton.GetComponent<Selectable>();
				this.curSelectedTraits = this.buttonsTraits[0].GetComponent<Selectable>();
				this.curSelectedItems = this.buttonsItems[0].GetComponent<Selectable>();
				this.curSelectedAbilities = this.buttonsAbilities[0].GetComponent<Selectable>();
			}
		}
		if (this.agent.controllerType == "Gamepad")
		{
			string text2 = this.selectedSpace;
			switch (text2)
			{
			case "Load":
				this.agent.mainGUI.curSelected = this.buttonsLoad[0].GetComponent<Selectable>();
				break;
			case "Traits":
				this.agent.mainGUI.curSelected = this.buttonsTraits[0].GetComponent<Selectable>();
				this.curSelectedTraits = this.agent.mainGUI.curSelected;
				break;
			case "Items":
				this.agent.mainGUI.curSelected = this.buttonsItems[0].GetComponent<Selectable>();
				this.curSelectedItems = this.agent.mainGUI.curSelected;
				break;
			case "Abilities":
				this.agent.mainGUI.curSelected = this.buttonsAbilities[0].GetComponent<Selectable>();
				this.curSelectedAbilities = this.agent.mainGUI.curSelected;
				break;
			}
			this.agent.mainGUI.curSelectedChild = 0;
		}
		this.scrollBarLoad.value = 1f;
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

	public IEnumerator MakeButtonsVisible2()
	{
		yield return null;
		foreach (ButtonHelper buttonHelper in this.buttonsLoad)
		{
			buttonHelper.GetComponent<CanvasGroup>().alpha = 1f;
		}
		yield break;
	}

	public void SetupItems(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		bool flag = true;
		if (!myUnlock.nowAvailable)
		{
			bool flag2 = false;
			foreach (string text in myUnlock.prerequisites)
			{
				if (!this.gc.unlocks.IsUnlocked(text, "Item"))
				{
					flag = false;
				}
				if (this.gc.unlocks.IsUnlocked(text, "Agent"))
				{
					flag = true;
					myUnlock.unlocked = true;
					flag2 = true;
				}
			}
			if (flag && !flag2)
			{
				myUnlock.nowAvailable = true;
				this.needSave = true;
			}
		}
		bool flag3 = false;
		foreach (string text2 in myUnlock.prerequisites)
		{
			if (this.gc.unlocks.IsUnlocked(text2, "Agent"))
			{
				flag3 = true;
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
		else if (!myUnlock.unlocked && !flag3)
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = true;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButtonRed;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		else if (this.HasUnlock("Items", myButtonHelper.scrollingButtonType))
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myUnlock.unlockName;
			invItem.SetupDetails(false);
			if (myUnlock.unlockName == "ClearAllItems")
			{
				myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			}
			else if (invItem.rewardCount != 1 && !invItem.isArmor && !invItem.isArmorHead && invItem.itemType != "WeaponMelee")
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem.rewardCount,
					") | <color=orange>",
					myUnlock.cost3,
					"</color>"
				});
			}
			else
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" | <color=orange>",
					myUnlock.cost3,
					"</color>"
				});
			}
			myButtonHelper.scrollingHighlighted = true;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState3;
		}
		else
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = myUnlock.unlockName;
			invItem2.SetupDetails(false);
			if (myUnlock.unlockName == "ClearAllItems")
			{
				myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			}
			else if (invItem2.rewardCount != 1 && !invItem2.isArmor && !invItem2.isArmorHead && invItem2.itemType != "WeaponMelee")
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem2.rewardCount,
					") | <color=orange>",
					myUnlock.cost3,
					"</color>"
				});
			}
			else
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" | <color=orange>",
					myUnlock.cost3,
					"</color>"
				});
			}
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState4 = default(SpriteState);
			spriteState4.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState4;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void SetupTraits(ButtonHelper myButtonHelper, Unlock myUnlock)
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
				if (this.gc.unlocks.IsUnlocked(text, "Agent"))
				{
					flag = true;
				}
			}
			if (flag)
			{
				myUnlock.nowAvailable = true;
				this.needSave = true;
			}
		}
		bool flag2 = false;
		foreach (string text2 in myUnlock.prerequisites)
		{
			if (this.gc.unlocks.IsUnlocked(text2, "Agent"))
			{
				flag2 = true;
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
		else if (!myUnlock.unlocked && !flag2)
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = true;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButtonRed;
			myButtonHelper.button.spriteState = spriteState2;
			myButtonHelper.button.interactable = true;
		}
		else if (this.HasUnlock("Traits", myButtonHelper.scrollingButtonType))
		{
			if (myUnlock.unlockName == "ClearAllTraits")
			{
				myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			}
			else if (myUnlock.cost3 < 0)
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect"),
					" | <color=lime>",
					myUnlock.cost3,
					"</color>"
				});
			}
			else
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect"),
					" | <color=orange>",
					myUnlock.cost3,
					"</color>"
				});
			}
			myButtonHelper.scrollingHighlighted = true;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState3;
		}
		else
		{
			if (myUnlock.unlockName == "ClearAllTraits")
			{
				myButtonHelper.myText.text = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			}
			else if (myUnlock.cost3 < 0)
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect"),
					" | <color=lime>",
					myUnlock.cost3,
					"</color>"
				});
			}
			else
			{
				myButtonHelper.myText.text = string.Concat(new object[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect"),
					" | <color=orange>",
					myUnlock.cost3,
					"</color>"
				});
			}
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState4 = default(SpriteState);
			spriteState4.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState4;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void SetupAbilities(ButtonHelper myButtonHelper, Unlock myUnlock)
	{
		myButtonHelper.scrollingButtonType = myUnlock.unlockName;
		bool flag = true;
		if (!myUnlock.nowAvailable)
		{
			foreach (string text in myUnlock.prerequisites)
			{
				if (!this.gc.unlocks.IsUnlocked(text, "Agent"))
				{
					flag = false;
				}
			}
			if (flag)
			{
				myUnlock.nowAvailable = true;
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
		else if (this.abilityChosen == myButtonHelper.scrollingButtonType)
		{
			myButtonHelper.myText.text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
				" | <color=orange>",
				myUnlock.cost3,
				"</color>"
			});
			myButtonHelper.scrollingHighlighted = true;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = myButtonHelper.solidObjectButtonSelected;
			myButtonHelper.button.spriteState = spriteState2;
		}
		else
		{
			myButtonHelper.myText.text = string.Concat(new object[]
			{
				this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
				" | <color=orange>",
				myUnlock.cost3,
				"</color>"
			});
			myButtonHelper.scrollingHighlighted = false;
			myButtonHelper.scrollingHighlighted2 = false;
			myButtonHelper.scrollingHighlighted3 = false;
			SpriteState spriteState3 = default(SpriteState);
			spriteState3.highlightedSprite = myButtonHelper.solidObjectButton;
			myButtonHelper.button.spriteState = spriteState3;
			myButtonHelper.button.interactable = true;
		}
		myButtonHelper.scrollingButtonUnlock = myUnlock;
	}

	public void CloseFromCancelPrompt()
	{
		this.showingCharacterCreation = false;
		IEnumerator enumerator = this.cancelPrompt.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		this.CloseCharacterCreation();
	}

	public void CloseCharacterCreation()
	{
		this.gc.mainGUI.curSelectedChild = 0;
		this.curSelectedChildAbilities = 0;
		this.curSelectedChildTraits = 0;
		this.curSelectedChildItems = 0;
		this.curSelectedAbilities = this.buttonsAbilities[0].GetComponent<Selectable>();
		this.curSelectedTraits = this.buttonsTraits[0].GetComponent<Selectable>();
		this.curSelectedItems = this.buttonsItems[0].GetComponent<Selectable>();
		IEnumerator enumerator = this.basicDetails.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		IEnumerator enumerator2 = this.appearance.transform.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				object obj2 = enumerator2.Current;
				Transform transform2 = (Transform)obj2;
				if (transform2.GetComponent<MenuButtonHelper>())
				{
					transform2.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable2;
			if ((disposable2 = enumerator2 as IDisposable) != null)
			{
				disposable2.Dispose();
			}
		}
		IEnumerator enumerator3 = this.attributesMenu.transform.GetEnumerator();
		try
		{
			while (enumerator3.MoveNext())
			{
				object obj3 = enumerator3.Current;
				Transform transform3 = (Transform)obj3;
				if (transform3.GetComponent<MenuButtonHelper>())
				{
					transform3.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable3;
			if ((disposable3 = enumerator3 as IDisposable) != null)
			{
				disposable3.Dispose();
			}
		}
		this.cancelPrompt.gameObject.SetActive(false);
		this.gc.mainGUI.characterSelectScript.StartCoroutine(this.JustClosedYield());
		this.selectedSpace = string.Empty;
		this.gc.mainGUI.HideCharacterCreation();
		this.gc.mainGUI.StartCoroutine(this.SetPreviousCurSelectedChars());
	}

	private IEnumerator SetPreviousCurSelectedChars()
	{
		yield return null;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].localPlayer && this.gc.playerAgentList[i].controllerType != "Keyboard")
			{
				this.gc.playerAgentList[i].mainGUI.curSelected = this.gc.playerAgentList[i].mainGUI.previousCurSelectedCharSelect;
			}
		}
		bool didRemoveCharacters = false;
		foreach (string text in this.removeCustomCharacters)
		{
			this.gc.mainGUI.characterSelectScript.RemoveCustomCharacter(text);
			didRemoveCharacters = true;
		}
		if (didRemoveCharacters)
		{
			this.gc.unlocks.SaveUnlockData();
		}
		this.removeCustomCharacters.Clear();
		yield break;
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
		this.instructionTextImage3.sprite = this.gc.playerControl.buttonRT;
		this.instructionTextImage4.sprite = this.gc.playerControl.buttonLT;
		if (this.agent.controllerTypeSpecific == "Keyboard")
		{
			this.instructionText1.text = string.Empty;
			this.instructionText2.text = string.Empty;
			this.instructionText3.text = string.Empty;
			this.instructionTextImage1.gameObject.SetActive(false);
			this.instructionTextImage2.gameObject.SetActive(false);
			this.instructionTextImage3.gameObject.SetActive(false);
			this.instructionTextImage4.gameObject.SetActive(false);
			this.instructionTextImageLB.gameObject.SetActive(false);
			this.instructionTextImageRB.gameObject.SetActive(false);
			this.saveCharacterButton.transform.Find("ButtonImage").gameObject.SetActive(false);
			this.deleteButton.transform.Find("ButtonImage").gameObject.SetActive(false);
			this.sortByButton.transform.Find("ButtonImage").gameObject.SetActive(false);
			this.clearCharacterButton.transform.Find("ButtonImage").gameObject.SetActive(false);
			this.cancelButton.transform.Find("ButtonImage").gameObject.SetActive(false);
			this.cancelButton2.transform.Find("ButtonImage").gameObject.SetActive(false);
			this.loadButton.transform.Find("ButtonImage").gameObject.SetActive(false);
		}
		else
		{
			this.instructionText1.text = string.Empty;
			Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
			Vector3 localPosition2 = this.instructionText2.rectTransform.localPosition;
			Vector3 localPosition3 = this.instructionText3.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(366f, localPosition.y, localPosition.z);
			this.instructionText2.rectTransform.localPosition = new Vector3(366f, localPosition2.y, localPosition2.z);
			this.instructionText3.rectTransform.localPosition = new Vector3(366f, localPosition3.y, localPosition3.z);
			this.instructionTextImage1.gameObject.SetActive(false);
			this.instructionTextImage2.gameObject.SetActive(false);
			if (this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "Abilities")
			{
				this.instructionText2.text = this.gc.nameDB.GetName("ScrollingInstr4", "Interface");
				this.instructionText3.text = this.gc.nameDB.GetName("ScrollingInstr5", "Interface");
				this.instructionTextImage2.gameObject.SetActive(true);
				this.instructionTextImage3.gameObject.SetActive(true);
				this.instructionTextImage4.gameObject.SetActive(true);
			}
			else
			{
				this.instructionText2.text = string.Empty;
				this.instructionText3.text = string.Empty;
				this.instructionTextImage2.gameObject.SetActive(false);
				this.instructionTextImage3.gameObject.SetActive(false);
				this.instructionTextImage4.gameObject.SetActive(false);
			}
			this.instructionTextImageLB.gameObject.SetActive(true);
			this.instructionTextImageRB.gameObject.SetActive(true);
			this.saveCharacterButton.transform.Find("ButtonImage").gameObject.SetActive(true);
			this.deleteButton.transform.Find("ButtonImage").gameObject.SetActive(true);
			this.sortByButton.transform.Find("ButtonImage").gameObject.SetActive(true);
			this.clearCharacterButton.transform.Find("ButtonImage").gameObject.SetActive(true);
			this.cancelButton.transform.Find("ButtonImage").gameObject.SetActive(true);
			this.cancelButton2.transform.Find("ButtonImage").gameObject.SetActive(true);
			this.loadButton.transform.Find("ButtonImage").gameObject.SetActive(true);
			this.saveCharacterButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonStart;
			if (this.gc.switchVersion)
			{
				this.deleteButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonX;
				this.sortByButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonX;
				this.clearCharacterButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonY;
			}
			else
			{
				this.deleteButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonY;
				this.sortByButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonY;
				this.clearCharacterButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonX;
			}
			this.cancelButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonB;
			this.cancelButton2.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonB;
			this.loadButton.transform.Find("ButtonImage").GetComponent<Image>().sprite = this.gc.playerControl.buttonBack;
			this.instructionTextImageLB.sprite = this.gc.playerControl.buttonLB;
			this.instructionTextImageRB.sprite = this.gc.playerControl.buttonRB;
			if (this.gc.consoleVersion)
			{
				this.basicDetails.transform.Find("InstructionTextBasicDetails").gameObject.SetActive(true);
				this.basicDetails.transform.Find("InstructionTextBasicDetailsImage1").gameObject.SetActive(true);
				this.basicDetails.transform.Find("InstructionTextBasicDetails").GetComponent<Text>().text = this.gc.nameDB.GetName("SetBasicDetails", "Interface");
				this.basicDetails.transform.Find("InstructionTextBasicDetailsImage1").GetComponent<Image>().sprite = this.gc.playerControl.buttonA;
			}
		}
	}

	public void PushedButton(ButtonHelper myButton)
	{
		if (this.selectedSpace == "Load")
		{
			if (this.deleteMode)
			{
				this.OpenDeletePrompt(myButton.scrollingButtonType);
			}
			else
			{
				this.DoLoad(myButton.scrollingButtonType);
			}
			return;
		}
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
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
			}
			else
			{
				Unlock scrollingButtonUnlock = myButton.scrollingButtonUnlock;
				if (!scrollingButtonUnlock.unlocked)
				{
					this.gc.audioHandler.PlayMust(this.agent, "CantDo");
				}
				else if (!myButton.scrollingHighlighted)
				{
					this.DoCancellations(myButton);
					myButton.scrollingHighlighted = true;
					SpriteState spriteState2 = default(SpriteState);
					spriteState2.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState2;
					this.AddToList("Items", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
				}
				else
				{
					myButton.scrollingHighlighted = false;
					SpriteState spriteState3 = default(SpriteState);
					spriteState3.highlightedSprite = myButton.solidObjectButton;
					myButton.button.spriteState = spriteState3;
					this.RemoveFromList("Items", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
				}
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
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
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
			}
			else
			{
				Unlock scrollingButtonUnlock2 = myButton.scrollingButtonUnlock;
				bool flag = false;
				foreach (string text in scrollingButtonUnlock2.prerequisites)
				{
					if (this.gc.unlocks.IsUnlocked(text, "Agent"))
					{
						flag = true;
					}
				}
				if (!scrollingButtonUnlock2.unlocked && !flag)
				{
					this.gc.audioHandler.PlayMust(this.agent, "CantDo");
				}
				else if (!myButton.scrollingHighlighted)
				{
					this.DoCancellations(myButton);
					myButton.scrollingHighlighted = true;
					SpriteState spriteState5 = default(SpriteState);
					spriteState5.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState5;
					this.AddToList("Traits", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
				}
				else
				{
					myButton.scrollingHighlighted = false;
					SpriteState spriteState6 = default(SpriteState);
					spriteState6.highlightedSprite = myButton.solidObjectButton;
					myButton.button.spriteState = spriteState6;
					this.RemoveFromList("Traits", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
				}
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
		{
			Unlock scrollingButtonUnlock3 = myButton.scrollingButtonUnlock;
			if (!myButton.button.interactable || myButton.myText.text.Contains("??"))
			{
				this.gc.audioHandler.PlayMust(this.agent, "CantDo");
			}
			else if (!myButton.scrollingHighlighted)
			{
				this.DoCancellations(myButton);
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
				this.gc.audioHandler.PlayMust(this.agent, "ClickButtonMenu");
			}
			else
			{
				myButton.scrollingHighlighted = false;
				SpriteState spriteState9 = default(SpriteState);
				spriteState9.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState9;
				this.abilityChosen = string.Empty;
				this.gc.audioHandler.PlayMust(this.agent, "ClickButtonMenu");
			}
		}
		this.CreatePointTallyText();
	}

	public void DoDetailsScroll(float scrollDelta)
	{
	}

	public void ShowDetails(ButtonHelper myButton)
	{
		bool flag = false;
		if (myButton.scrollingButtonUnlock != null && (myButton.scrollingButtonUnlock.unlockType == "Item" || myButton.scrollingButtonUnlock.unlockType == "Trait" || myButton.scrollingButtonUnlock.unlockType == "Ability") && (!myButton.button.interactable || myButton.myText.text.Contains("??")))
		{
			flag = true;
			if (myButton.scrollingButtonUnlock.unlockType == "Item")
			{
				this.detailsTitleItems.text = "?????";
				this.detailsImageItems.gameObject.SetActive(false);
				this.detailsTextItems.text = "<color=cyan>" + this.gc.nameDB.GetName("Prerequisites", "Unlock") + "\n</color>";
			}
			else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
			{
				this.detailsTitleTraits.text = "?????";
				this.detailsImageTraits.gameObject.SetActive(false);
				this.detailsTextTraits.text = "<color=cyan>" + this.gc.nameDB.GetName("Prerequisites", "Unlock") + "\n</color>";
			}
			else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
			{
				this.detailsTitleAbilities.text = "?????";
				this.detailsImageAbilities.gameObject.SetActive(false);
				this.detailsTextAbilities.text = "<color=cyan>" + this.gc.nameDB.GetName("Prerequisites", "Unlock") + "\n</color>";
			}
			foreach (string text in myButton.scrollingButtonUnlock.prerequisites)
			{
				bool flag2 = false;
				if (myButton.scrollingButtonUnlock.unlockType == "Item")
				{
					if (!this.gc.unlocks.IsUnlocked(text, "Item"))
					{
						if (myButton.scrollingButtonUnlock.unlockType == "Item")
						{
							foreach (Unlock unlock in this.gc.sessionDataBig.itemUnlocksCharacterCreation)
							{
								if (unlock.unlockName == text && !unlock.nowAvailable)
								{
									flag2 = true;
								}
							}
						}
						if (flag2)
						{
							Text text2 = this.detailsTextItems;
							text2.text += "?????\n";
						}
						else if (myButton.scrollingButtonUnlock.unlockType == "Item")
						{
							string text3 = this.gc.nameDB.GetName(text, "Item") + "\n";
							if (text3.Contains("E_"))
							{
								text3 = this.gc.nameDB.GetName(text, "Agent") + "\n";
							}
							Text text4 = this.detailsTextItems;
							text4.text += text3;
						}
					}
				}
				else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
				{
					if (!this.gc.unlocks.IsUnlocked(text, "Trait"))
					{
						if (myButton.scrollingButtonUnlock.unlockType == "Trait")
						{
							foreach (Unlock unlock2 in this.gc.sessionDataBig.traitUnlocksCharacterCreation)
							{
								if (unlock2.unlockName == text && !unlock2.nowAvailable)
								{
									flag2 = true;
								}
							}
						}
						if (flag2)
						{
							Text text5 = this.detailsTextTraits;
							text5.text += "?????\n";
						}
						else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
						{
							string text6 = this.gc.nameDB.GetName(text, "StatusEffect") + "\n";
							if (text6.Contains("E_"))
							{
								text6 = this.gc.nameDB.GetName(text, "Agent") + "\n";
							}
							Text text7 = this.detailsTextTraits;
							text7.text += text6;
						}
					}
				}
				else if (myButton.scrollingButtonUnlock.unlockType == "Ability" && !this.gc.unlocks.IsUnlocked(text, "Ability"))
				{
					if (myButton.scrollingButtonUnlock.unlockType == "Ability")
					{
						foreach (Unlock unlock3 in this.gc.sessionDataBig.abilityUnlocks)
						{
							if (unlock3.unlockName == text && !unlock3.nowAvailable)
							{
								flag2 = true;
							}
						}
					}
					if (flag2)
					{
						Text text8 = this.detailsTextAbilities;
						text8.text += "?????\n";
					}
					else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
					{
						Text text9 = this.detailsTextAbilities;
						text9.text = text9.text + this.gc.nameDB.GetName(text, "Agent") + "\n";
					}
				}
			}
		}
		if (this.loadMenu.gameObject.activeSelf)
		{
			this.detailsTitleLoad.text = string.Empty;
			this.detailsImageItems.gameObject.SetActive(false);
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarLoad.value = 1f - this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
			}
			this.detailsTextLoad.text = string.Empty;
			Text text10 = this.detailsTextLoad;
			text10.text = text10.text + "<color=yellow>" + myButton.saveCharacterData.characterName + "</color>";
			Text text11 = this.detailsTextLoad;
			text11.text += "\n\n";
			Text text12 = this.detailsTextLoad;
			string text13 = text12.text;
			text12.text = string.Concat(new object[]
			{
				text13,
				"<color=yellow>- ",
				this.gc.nameDB.GetName("Stats", "Interface"),
				" - </color>\n",
				this.gc.nameDB.GetName("Endurance", "Interface"),
				": ",
				myButton.saveCharacterData.endurance + 1,
				"\n",
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				myButton.saveCharacterData.speed + 1,
				"\n",
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				myButton.saveCharacterData.strength + 1,
				"\n",
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				myButton.saveCharacterData.accuracy + 1,
				"\n"
			});
			if (myButton.saveCharacterData.specialAbility != null && myButton.saveCharacterData.specialAbility != string.Empty)
			{
				Text text14 = this.detailsTextLoad;
				text14.text = text14.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " -</color>\n";
				Text text15 = this.detailsTextLoad;
				text15.text = text15.text + "<color=white>" + this.gc.nameDB.GetName(myButton.saveCharacterData.specialAbility, "Item") + "</color>\n";
			}
			if (myButton.saveCharacterData.traits.Count > 0)
			{
				Text text16 = this.detailsTextLoad;
				text16.text = text16.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " -</color>\n";
			}
			foreach (string text17 in myButton.saveCharacterData.traits)
			{
				Text text18 = this.detailsTextLoad;
				text18.text = text18.text + this.gc.nameDB.GetName(text17, "StatusEffect") + "\n";
			}
			Text text19 = this.detailsTextLoad;
			text19.text += "\n";
			if (myButton.saveCharacterData.items.Count > 0)
			{
				Text text20 = this.detailsTextLoad;
				text20.text = text20.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " -</color>\n";
			}
			foreach (string text21 in myButton.saveCharacterData.items)
			{
				Text text22 = this.detailsTextLoad;
				text22.text = text22.text + this.gc.nameDB.GetName(text21, "Item") + "\n";
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Item")
		{
			if (!flag)
			{
				this.detailsTitleItems.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
				this.detailsTextItems.text = string.Empty;
				if (myButton.scrollingHighlighted3)
				{
					Text text23 = this.detailsTextItems;
					text23.text = text23.text + "<color=cyan>" + this.gc.nameDB.GetName("UnlockInHomeBase", "Unlock") + "\n</color>";
				}
				Text text24 = this.detailsTextItems;
				text24.text += this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				if (myButton.scrollingButtonUnlock.cancellations.Count > 0)
				{
					Text text25 = this.detailsTextItems;
					text25.text = text25.text + "\n<color=orange>" + this.gc.nameDB.GetName("Cancels", "Interface") + ": </color>";
					for (int i = 0; i < myButton.scrollingButtonUnlock.cancellations.Count; i++)
					{
						if (i != 0)
						{
							Text text26 = this.detailsTextItems;
							text26.text += ", ";
						}
						string text27 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[i], "StatusEffect");
						if (text27.Contains("E_"))
						{
							text27 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[i], "Item");
						}
						Text text28 = this.detailsTextItems;
						text28.text += text27;
					}
				}
				if (myButton.scrollingButtonUnlock.recommendations.Count > 0)
				{
					Text text29 = this.detailsTextItems;
					text29.text = text29.text + "\n<color=cyan>" + this.gc.nameDB.GetName("Recommends", "Interface") + ": </color>";
					for (int j = 0; j < myButton.scrollingButtonUnlock.recommendations.Count; j++)
					{
						if (j != 0)
						{
							Text text30 = this.detailsTextItems;
							text30.text += ", ";
						}
						string text31 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[j], "StatusEffect");
						if (text31.Contains("E_"))
						{
							text31 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[j], "Item");
						}
						Text text32 = this.detailsTextItems;
						text32.text += text31;
					}
				}
				if (myButton.scrollingButtonUnlock.unlockName == "ClearAllItems")
				{
					this.detailsImageItems.gameObject.SetActive(false);
				}
				else
				{
					this.detailsImageItems.gameObject.SetActive(true);
					this.detailsImageItems.sprite = this.gr.itemDic[myButton.scrollingButtonUnlock.unlockName];
				}
			}
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarItems.value = 1f - this.yOffset / ((this.numButtonsItems - this.numButtonsOnScreen + 2f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
		{
			if (!flag)
			{
				this.detailsTitleTraits.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
				this.detailsTextTraits.text = string.Empty;
				if (myButton.scrollingHighlighted3)
				{
					Text text33 = this.detailsTextTraits;
					text33.text = text33.text + "<color=cyan>" + this.gc.nameDB.GetName("UnlockInHomeBase", "Unlock") + "\n</color>";
				}
				Text text34 = this.detailsTextTraits;
				text34.text += this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				if (myButton.scrollingButtonUnlock.cancellations.Count > 0)
				{
					Text text35 = this.detailsTextTraits;
					text35.text = text35.text + "\n<color=orange>" + this.gc.nameDB.GetName("Cancels", "Interface") + ": </color>";
					for (int k = 0; k < myButton.scrollingButtonUnlock.cancellations.Count; k++)
					{
						if (k != 0)
						{
							Text text36 = this.detailsTextTraits;
							text36.text += ", ";
						}
						string text37 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[k], "StatusEffect");
						if (text37.Contains("E_"))
						{
							text37 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[k], "Item");
						}
						Text text38 = this.detailsTextTraits;
						text38.text += text37;
					}
				}
				if (myButton.scrollingButtonUnlock.recommendations.Count > 0)
				{
					Text text39 = this.detailsTextTraits;
					text39.text = text39.text + "\n<color=cyan>" + this.gc.nameDB.GetName("Recommends", "Interface") + ": </color>";
					for (int l = 0; l < myButton.scrollingButtonUnlock.recommendations.Count; l++)
					{
						if (l != 0)
						{
							Text text40 = this.detailsTextTraits;
							text40.text += ", ";
						}
						string text41 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[l], "StatusEffect");
						if (text41.Contains("E_"))
						{
							text41 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[l], "Item");
						}
						Text text42 = this.detailsTextTraits;
						text42.text += text41;
					}
				}
				this.detailsImageTraits.gameObject.SetActive(false);
			}
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarTraits.value = 1f - this.yOffset / ((this.numButtonsTraits - this.numButtonsOnScreen + 2f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
		{
			if (!flag)
			{
				this.detailsTitleAbilities.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
				this.detailsTextAbilities.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				if (myButton.scrollingButtonUnlock.cancellations.Count > 0)
				{
					Text text43 = this.detailsTextAbilities;
					text43.text = text43.text + "\n<color=orange>" + this.gc.nameDB.GetName("Cancels", "Interface") + ": </color>";
					for (int m = 0; m < myButton.scrollingButtonUnlock.cancellations.Count; m++)
					{
						if (m != 0)
						{
							Text text44 = this.detailsTextAbilities;
							text44.text += ", ";
						}
						string text45 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[m], "StatusEffect");
						if (text45.Contains("E_"))
						{
							text45 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[m], "Item");
						}
						Text text46 = this.detailsTextAbilities;
						text46.text += text45;
					}
				}
				if (myButton.scrollingButtonUnlock.recommendations.Count > 0)
				{
					Text text47 = this.detailsTextAbilities;
					text47.text = text47.text + "\n<color=cyan>" + this.gc.nameDB.GetName("Recommends", "Interface") + ": </color>";
					for (int n = 0; n < myButton.scrollingButtonUnlock.recommendations.Count; n++)
					{
						if (n != 0)
						{
							Text text48 = this.detailsTextAbilities;
							text48.text += ", ";
						}
						string text49 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[n], "StatusEffect");
						if (text49.Contains("E_"))
						{
							text49 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[n], "Item");
						}
						Text text50 = this.detailsTextAbilities;
						text50.text += text49;
					}
				}
				if (myButton.scrollingButtonUnlock.unlockName == "ClearAllItems")
				{
					this.detailsImageAbilities.gameObject.SetActive(false);
				}
				else
				{
					this.detailsImageAbilities.gameObject.SetActive(true);
				}
				this.detailsImageAbilities.sprite = this.gr.itemDic[myButton.scrollingButtonUnlock.unlockName];
			}
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarAbilities.value = 1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
			}
		}
		this.curSelectedButtonNum = myButton.scrollingButtonNum;
		this.curSelectedButton = myButton;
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
		string text = string.Empty;
		foreach (char c in this.characterNameField.text)
		{
			if (!char.IsSymbol(c) && !char.IsPunctuation(c))
			{
				text += c;
			}
		}
		this.characterNameField.text = text;
		this.nameChosen = this.characterNameField.text;
		this.descriptionChosen = this.descriptionField.text;
		this.CreatePointTallyText();
	}

	public void IncreaseMenuSelector()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
									if (this.agent.controllerType != "Keyboard")
									{
										this.gc.menuGUI.curSelected = this.curSelectedBasicDetails;
									}
								}
							}
							else
							{
								this.selectedSpace = "Items";
								this.menuSelectorText.text = this.gc.nameDB.GetName("ItemUnlocks", "Interface");
								this.traitsMenu.gameObject.SetActive(false);
								this.itemsMenu.gameObject.SetActive(true);
								if (this.agent.controllerType != "Keyboard")
								{
									this.agent.mainGUI.curSelected = this.curSelectedItems;
								}
							}
						}
						else
						{
							this.selectedSpace = "Traits";
							this.menuSelectorText.text = this.gc.nameDB.GetName("TraitUnlocks", "Interface");
							this.abilitiesMenu.gameObject.SetActive(false);
							this.traitsMenu.gameObject.SetActive(true);
							if (this.agent.controllerType != "Keyboard")
							{
								this.agent.mainGUI.curSelected = this.curSelectedTraits;
							}
						}
					}
					else
					{
						this.selectedSpace = "Abilities";
						this.menuSelectorText.text = this.gc.nameDB.GetName("StartingSpecialAbility", "Interface");
						this.attributesMenu.gameObject.SetActive(false);
						this.abilitiesMenu.gameObject.SetActive(true);
						if (this.agent.controllerType != "Keyboard")
						{
							this.agent.mainGUI.curSelected = this.curSelectedAbilities;
						}
					}
				}
				else
				{
					this.selectedSpace = "Attributes";
					this.menuSelectorText.text = this.gc.nameDB.GetName("Attributes", "Interface");
					this.appearance.gameObject.SetActive(false);
					this.attributesMenu.gameObject.SetActive(true);
					if (this.agent.controllerType != "Keyboard")
					{
						this.gc.menuGUI.curSelected = this.curSelectedAttributes;
					}
				}
			}
			else
			{
				this.selectedSpace = "Appearance";
				this.menuSelectorText.text = this.gc.nameDB.GetName("Appearance", "Interface");
				this.basicDetails.gameObject.SetActive(false);
				this.appearance.gameObject.SetActive(true);
				if (this.agent.controllerType != "Keyboard")
				{
					this.gc.menuGUI.curSelected = this.curSelectedAppearance;
				}
			}
		}
		if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items")
		{
			this.sortByButton.gameObject.SetActive(true);
			this.sortByText.gameObject.SetActive(true);
		}
		else
		{
			this.sortByButton.gameObject.SetActive(false);
			this.sortByText.gameObject.SetActive(false);
		}
		this.clearCharacterButton.gameObject.SetActive(true);
		this.SetInstructionText();
	}

	public void DecreaseMenuSelector()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
									if (this.agent.controllerType != "Keyboard")
									{
										this.agent.mainGUI.curSelected = this.curSelectedTraits;
									}
								}
							}
							else
							{
								this.selectedSpace = "Abilities";
								this.menuSelectorText.text = this.gc.nameDB.GetName("StartingSpecialAbility", "Interface");
								this.traitsMenu.gameObject.SetActive(false);
								this.abilitiesMenu.gameObject.SetActive(true);
								if (this.agent.controllerType != "Keyboard")
								{
									this.agent.mainGUI.curSelected = this.curSelectedAbilities;
								}
							}
						}
						else
						{
							this.selectedSpace = "Attributes";
							this.menuSelectorText.text = this.gc.nameDB.GetName("Attributes", "Interface");
							this.abilitiesMenu.gameObject.SetActive(false);
							this.attributesMenu.gameObject.SetActive(true);
							if (this.agent.controllerType != "Keyboard")
							{
								this.gc.menuGUI.curSelected = this.curSelectedAttributes;
							}
						}
					}
					else
					{
						this.selectedSpace = "Appearance";
						this.menuSelectorText.text = this.gc.nameDB.GetName("Appearance", "Interface");
						this.attributesMenu.gameObject.SetActive(false);
						this.appearance.gameObject.SetActive(true);
						if (this.agent.controllerType != "Keyboard")
						{
							this.gc.menuGUI.curSelected = this.curSelectedAppearance;
						}
					}
				}
				else
				{
					this.selectedSpace = "BasicDetails";
					this.menuSelectorText.text = this.gc.nameDB.GetName("BasicDetails", "Interface");
					this.appearance.gameObject.SetActive(false);
					this.basicDetails.gameObject.SetActive(true);
					if (this.agent.controllerType != "Keyboard")
					{
						this.gc.menuGUI.curSelected = this.curSelectedBasicDetails;
					}
				}
			}
			else
			{
				this.selectedSpace = "Items";
				this.menuSelectorText.text = this.gc.nameDB.GetName("ItemUnlocks", "Interface");
				this.basicDetails.gameObject.SetActive(false);
				this.itemsMenu.gameObject.SetActive(true);
				if (this.agent.controllerType != "Keyboard")
				{
					this.agent.mainGUI.curSelected = this.curSelectedItems;
				}
			}
		}
		if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items")
		{
			this.sortByButton.gameObject.SetActive(true);
			this.sortByText.gameObject.SetActive(true);
		}
		else
		{
			this.sortByButton.gameObject.SetActive(false);
			this.sortByText.gameObject.SetActive(false);
		}
		this.clearCharacterButton.gameObject.SetActive(true);
		this.SetInstructionText();
	}

	public void IncreaseStat(string statName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
		int num = 3;
		if (statName != null)
		{
			if (!(statName == "Endurance"))
			{
				if (!(statName == "Speed"))
				{
					if (!(statName == "Strength"))
					{
						if (statName == "Accuracy")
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
					this.speed++;
					if (this.speed > num)
					{
						this.speed = num;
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
		this.speedTextAmount.text = string.Empty + (this.speed + 1);
		this.strengthTextAmount.text = string.Empty + (this.strength + 1);
		this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
		this.CreatePointTallyText();
	}

	public void DecreaseStat(string statName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
		if (statName != null)
		{
			if (!(statName == "Endurance"))
			{
				if (!(statName == "Speed"))
				{
					if (!(statName == "Strength"))
					{
						if (statName == "Accuracy")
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
					this.speed--;
					if (this.speed < 0)
					{
						this.speed = 0;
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
		this.speedTextAmount.text = string.Empty + (this.speed + 1);
		this.strengthTextAmount.text = string.Empty + (this.strength + 1);
		this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
		this.CreatePointTallyText();
	}

	public void IncreaseAppearance(string statName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
		case "EyesType":
			list = this.eyesTypes;
			empty = this.eyesType;
			break;
		case "EyesColor":
			list = this.eyesColors;
			empty = this.eyesColor;
			break;
		case "StartingHeadPiece":
			list = this.startingHeadPieces;
			empty = this.startingHeadPiece;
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
		case "EyesType":
			this.eyesType = list[num2];
			break;
		case "EyesColor":
			this.eyesColor = list[num2];
			break;
		case "StartingHeadPiece":
			this.startingHeadPiece = list[num2];
			break;
		}
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.eyesTypeText.text = this.eyesType;
		this.eyesColorText.text = this.eyesColor;
		this.startingHeadPieceText.text = this.startingHeadPiece;
		this.ShowSlotAgent();
	}

	public void DecreaseAppearance(string statName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
		case "EyesType":
			list = this.eyesTypes;
			empty = this.eyesType;
			break;
		case "EyesColor":
			list = this.eyesColors;
			empty = this.eyesColor;
			break;
		case "StartingHeadPiece":
			list = this.startingHeadPieces;
			empty = this.startingHeadPiece;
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
		case "EyesType":
			this.eyesType = list[num2];
			break;
		case "EyesColor":
			this.eyesColor = list[num2];
			break;
		case "StartingHeadPiece":
			this.startingHeadPiece = list[num2];
			break;
		}
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.eyesTypeText.text = this.eyesType;
		this.eyesColorText.text = this.eyesColor;
		this.startingHeadPieceText.text = this.startingHeadPiece;
		this.ShowSlotAgent();
	}

	public void RandomizeAppearance()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
		this.bodyType = this.bodyTypes[global::UnityEngine.Random.Range(0, this.bodyTypes.Count)];
		this.bodyColor = this.bodyColors[global::UnityEngine.Random.Range(0, this.bodyColors.Count)];
		this.hairType = this.hairTypes[global::UnityEngine.Random.Range(0, this.hairTypes.Count)];
		this.hairColor = this.hairColors[global::UnityEngine.Random.Range(0, this.hairColors.Count)];
		this.facialHair = this.facialHairTypes[global::UnityEngine.Random.Range(0, this.facialHairTypes.Count)];
		this.skinColor = this.skinColors[global::UnityEngine.Random.Range(0, this.skinColors.Count)];
		this.legsColor = this.legsColors[global::UnityEngine.Random.Range(0, this.legsColors.Count)];
		this.eyesType = this.eyesTypes[global::UnityEngine.Random.Range(0, this.eyesTypes.Count)];
		this.eyesColor = this.eyesColors[global::UnityEngine.Random.Range(0, this.eyesColors.Count)];
		this.startingHeadPiece = this.startingHeadPieces[global::UnityEngine.Random.Range(0, this.startingHeadPieces.Count)];
		this.bodyTypeText.text = this.bodyType;
		this.bodyColorText.text = this.bodyColor;
		this.hairTypeText.text = this.hairType;
		this.hairColorText.text = this.hairColor;
		this.facialHairText.text = this.facialHair;
		this.skinColorText.text = this.skinColor;
		this.legsColorText.text = this.legsColor;
		this.eyesTypeText.text = this.eyesType;
		this.eyesColorText.text = this.eyesColor;
		this.startingHeadPieceText.text = this.startingHeadPiece;
		this.ShowSlotAgent();
	}

	public IEnumerator ScrollingMenuCoroutine()
	{
		if (this.agent != null)
		{
		}
		while (this.gc.mainGUI.openedCharacterCreation)
		{
			if (this.agent != null && this.canPressButtons)
			{
				if (this.agent == this.gc.playerAgent)
				{
					if (this.agent.controllerType == "Keyboard")
					{
						if (Input.GetAxis("Mouse ScrollWheel") < 0f)
						{
							if (this.selectedSpace == "Load")
							{
								this.scrollBarLoad.value -= this.yOffset / ((this.numButtonsLoad + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Traits")
							{
								this.scrollBarTraits.value -= this.yOffset / ((this.numButtonsTraits + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Items")
							{
								this.scrollBarItems.value -= this.yOffset / ((this.numButtonsItems + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Abilities")
							{
								this.scrollBarAbilities.value -= this.yOffset / ((this.numButtonsAbilities + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
						}
						else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
						{
							if (this.selectedSpace == "Load")
							{
								this.scrollBarLoad.value += this.yOffset / ((this.numButtonsLoad + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Traits")
							{
								this.scrollBarTraits.value += this.yOffset / ((this.numButtonsTraits + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Items")
							{
								this.scrollBarItems.value += this.yOffset / ((this.numButtonsItems + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Abilities")
							{
								this.scrollBarAbilities.value += this.yOffset / ((this.numButtonsAbilities + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
						}
					}
					if (Input.GetKeyDown(KeyCode.Tab) && this.selectedSpace == "BasicDetails")
					{
						if (this.characterNameField.isFocused)
						{
							this.descriptionField.ActivateInputField();
						}
						else if (this.descriptionField.isFocused)
						{
							this.characterNameField.ActivateInputField();
						}
					}
					if (this.gc.playerControl.pressButtonDown("UICancel", this.agent))
					{
						this.gc.mainGUI.HideCharacterCreation();
					}
					if (this.agent.controllerType == "Gamepad")
					{
						if (this.gc.playerControl.pressButtonDown("UIPageDown", this.agent))
						{
							int num = 0;
							if (this.selectedSpace == "Load")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsLoad - 1);
								this.agent.mainGUI.curSelected = this.buttonsLoad[num].GetComponent<Selectable>();
							}
							else if (this.selectedSpace == "Traits")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits);
								this.agent.mainGUI.curSelected = this.buttonsTraits[num].GetComponent<Selectable>();
								this.curSelectedTraits = this.agent.mainGUI.curSelected;
								this.curSelectedChildTraits = num;
							}
							else if (this.selectedSpace == "Items")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems);
								this.agent.mainGUI.curSelected = this.buttonsItems[num].GetComponent<Selectable>();
								this.curSelectedItems = this.agent.mainGUI.curSelected;
								this.curSelectedChildItems = num;
							}
							else if (this.selectedSpace == "Abilities")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsAbilities - 1);
								this.agent.mainGUI.curSelected = this.buttonsAbilities[num].GetComponent<Selectable>();
								this.curSelectedAbilities = this.agent.mainGUI.curSelected;
								this.curSelectedChildAbilities = num;
							}
							this.agent.mainGUI.curSelectedChild = num;
						}
						else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
						{
							int num2 = 0;
							if (this.selectedSpace == "Load")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsLoad - 1);
								this.agent.mainGUI.curSelected = this.buttonsLoad[num2].GetComponent<Selectable>();
							}
							else if (this.selectedSpace == "Traits")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits);
								this.agent.mainGUI.curSelected = this.buttonsTraits[num2].GetComponent<Selectable>();
								this.curSelectedTraits = this.agent.mainGUI.curSelected;
								this.curSelectedChildTraits = num2;
							}
							else if (this.selectedSpace == "Items")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems);
								this.agent.mainGUI.curSelected = this.buttonsItems[num2].GetComponent<Selectable>();
								this.curSelectedItems = this.agent.mainGUI.curSelected;
								this.curSelectedChildItems = num2;
							}
							else if (this.selectedSpace == "Abilities")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsAbilities - 1);
								this.agent.mainGUI.curSelected = this.buttonsAbilities[num2].GetComponent<Selectable>();
								this.curSelectedAbilities = this.agent.mainGUI.curSelected;
								this.curSelectedChildAbilities = num2;
							}
							this.agent.mainGUI.curSelectedChild = num2;
						}
						else if (this.gc.playerControl.pressButtonDown("UIRightMenu", this.agent))
						{
							if (!this.loadMenu.gameObject.activeSelf)
							{
								this.IncreaseMenuSelector();
							}
						}
						else if (this.gc.playerControl.pressButtonDown("UILeftMenu", this.agent) && !this.loadMenu.gameObject.activeSelf)
						{
							this.DecreaseMenuSelector();
						}
						if (!this.loadMenu.gameObject.activeSelf)
						{
							if (this.gc.playerControl.pressButtonDown("MenuJJ", this.agent))
							{
								this.PressedSave();
							}
							else if (this.gc.playerControl.pressButtonDown("StatsJ", this.agent))
							{
								this.PressedLoad();
							}
						}
						if (this.gc.playerControl.pressButtonDown("UIExtra", this.agent) && (this.selectedSpace == "BasicDetails" || this.selectedSpace == "Attributes" || this.selectedSpace == "Appearance" || this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items"))
						{
							this.PressedClearCharacter();
						}
						if (this.gc.playerControl.pressButtonDown("UIExtra2", this.agent))
						{
							if (this.selectedSpace == "Load")
							{
								this.ToggleDeleteMode();
							}
							else if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items")
							{
								this.PressedSortBy();
							}
						}
					}
				}
				else if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.playerControl.pressButtonDown("UICancel", this.agent))
					{
						this.gc.mainGUI.HideCharacterCreation();
					}
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						Agent agent = this.gc.playerAgentList[i];
						if (this.agent == agent)
						{
							if (this.gc.playerControl.pressButtonDown("UICancel", this.agent))
							{
								this.gc.mainGUI.HideCharacterCreation();
							}
							if (this.agent.controllerType == "Gamepad")
							{
								if (this.gc.playerControl.pressButtonDown("UIPageDown", this.agent))
								{
									int num3 = 0;
									if (this.selectedSpace == "Load")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsLoad - 1);
										this.agent.mainGUI.curSelected = this.buttonsLoad[num3].GetComponent<Selectable>();
									}
									else if (this.selectedSpace == "Traits")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits);
										this.agent.mainGUI.curSelected = this.buttonsTraits[num3].GetComponent<Selectable>();
										this.curSelectedTraits = this.agent.mainGUI.curSelected;
										this.curSelectedChildTraits = num3;
									}
									else if (this.selectedSpace == "Items")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems);
										this.agent.mainGUI.curSelected = this.buttonsItems[num3].GetComponent<Selectable>();
										this.curSelectedItems = this.agent.mainGUI.curSelected;
										this.curSelectedChildItems = num3;
									}
									else if (this.selectedSpace == "Abilities")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsAbilities - 1);
										this.agent.mainGUI.curSelected = this.buttonsAbilities[num3].GetComponent<Selectable>();
										this.curSelectedAbilities = this.agent.mainGUI.curSelected;
										this.curSelectedChildAbilities = num3;
									}
									this.agent.mainGUI.curSelectedChild = num3;
								}
								else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
								{
									int num4 = 0;
									if (this.selectedSpace == "Load")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsLoad - 1);
										this.agent.mainGUI.curSelected = this.buttonsLoad[num4].GetComponent<Selectable>();
									}
									else if (this.selectedSpace == "Traits")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits);
										this.agent.mainGUI.curSelected = this.buttonsTraits[num4].GetComponent<Selectable>();
										this.curSelectedTraits = this.agent.mainGUI.curSelected;
										this.curSelectedChildTraits = num4;
									}
									else if (this.selectedSpace == "Items")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems);
										this.agent.mainGUI.curSelected = this.buttonsItems[num4].GetComponent<Selectable>();
										this.curSelectedItems = this.agent.mainGUI.curSelected;
										this.curSelectedChildItems = num4;
									}
									else if (this.selectedSpace == "Abilities")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsAbilities - 1);
										this.agent.mainGUI.curSelected = this.buttonsAbilities[num4].GetComponent<Selectable>();
										this.curSelectedAbilities = this.agent.mainGUI.curSelected;
										this.curSelectedChildAbilities = num4;
									}
									this.agent.mainGUI.curSelectedChild = num4;
								}
								else if (this.gc.playerControl.pressButtonDown("UIRightMenu", this.agent))
								{
									if (!this.loadMenu.gameObject.activeSelf)
									{
										this.IncreaseMenuSelector();
									}
								}
								else if (this.gc.playerControl.pressButtonDown("UILeftMenu", this.agent) && !this.loadMenu.gameObject.activeSelf)
								{
									this.DecreaseMenuSelector();
								}
								if (!this.loadMenu.gameObject.activeSelf)
								{
									if (this.gc.playerControl.pressButtonDown("MenuJJ", this.agent))
									{
										this.PressedSave();
									}
									else if (this.gc.playerControl.pressButtonDown("StatsJ", this.agent))
									{
										this.PressedLoad();
									}
								}
								if (this.gc.playerControl.pressButtonDown("UIExtra", this.agent) && (this.selectedSpace == "BasicDetails" || this.selectedSpace == "Attributes" || this.selectedSpace == "Appearance" || this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items"))
								{
									this.PressedClearCharacter();
								}
								if (this.gc.playerControl.pressButtonDown("UIExtra2", this.agent))
								{
									if (this.selectedSpace == "Load")
									{
										this.ToggleDeleteMode();
									}
									else if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items")
									{
										this.PressedSortBy();
									}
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
		this.dummyAgent.agentName = "Custom";
		this.slotAgent.gameObject.SetActive(true);
		this.slotAgent.transform.parent.GetComponent<InvSlot>().characterSelectType = text;
		string text2 = this.bodyType;
		Vector2 zero = Vector2.zero;
		if (text2.Contains("G_"))
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyGDic[text2 + "S"];
			zero = new Vector2(this.gr.bodyGDic[text2 + "S"].bounds.size.x * 100f, this.gr.bodyGDic[text2 + "S"].bounds.size.y * 100f);
		}
		else
		{
			this.slotAgent.transform.Find("Body").GetComponent<Image>().sprite = this.gr.bodyDic[text2 + "S"];
			zero = new Vector2(this.gr.bodyDic[text2 + "S"].bounds.size.x * 100f, this.gr.bodyDic[text2 + "S"].bounds.size.y * 100f);
		}
		this.slotAgent.transform.transform.Find("Body").GetComponent<RectTransform>().sizeDelta = zero;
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
		bool flag2 = false;
		Color32 color3 = Color.white;
		this.dummyAgent.agentHitboxScript.GetColorFromString(this.hairColor, "Hair");
		Color32 color4 = this.dummyAgent.agentHitboxScript.hairColor;
		this.dummyAgent.agentHitboxScript.facialHairColorName = this.dummyAgent.agentHitboxScript.hairColorName;
		this.dummyAgent.agentHitboxScript.facialHairColor = this.dummyAgent.agentHitboxScript.hairColor;
		foreach (RandomElement randomElement in this.gc.rnd.randomListTableStatic["NotHairStyles"].elementList)
		{
			if (randomElement.rName == text3)
			{
				color3 = AgentHitbox.white;
				if (randomElement.rName != "Hoodie" && randomElement.rName != "AssassinMask")
				{
					flag2 = true;
				}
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
		if (flag2)
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").gameObject.SetActive(false);
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(false);
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").gameObject.SetActive(true);
		}
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text3 + "S"];
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().color = color3;
		Vector2 vector = new Vector2(this.gr.hairDic[text3 + "S"].bounds.size.x * 100f, this.gr.hairDic[text3 + "S"].bounds.size.y * 100f);
		this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<RectTransform>().sizeDelta = vector;
		string text4 = this.facialHair;
		if (text4 == string.Empty || text4 == "None")
		{
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(false);
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("FacialHair").GetComponent<Image>().sprite = this.gr.facialHairDic[text4 + "S"];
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
		this.dummyAgent.agentHitboxScript.GetColorFromString(this.eyesColor, "Eyes");
		this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().color = this.dummyAgent.agentHitboxScript.eyesColor;
		string text5 = "Eyes";
		if (text == "Custom")
		{
			text5 = this.eyesType;
		}
		else if (text == "Cannibal")
		{
			text5 = "EyesCannibal";
		}
		else if (text == "Zombie")
		{
			text5 = "EyesZombie";
		}
		if (text5 == "EyesCannibal")
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["HeadCannibal"];
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesCannibalS"];
		}
		else if (text5 == "EyesZombie")
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic["EyesZombieS"];
		}
		else
		{
			this.slotAgent.transform.Find("Head").transform.Find("Head").GetComponent<Image>().sprite = this.gr.headDic["Head"];
			this.slotAgent.transform.Find("Head").transform.Find("Eyes").GetComponent<Image>().sprite = this.gr.eyesDic[text5 + "S"];
		}
		bool flag3 = false;
		foreach (RandomElement randomElement2 in this.dummyAgent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList)
		{
			if (randomElement2.rName == text3)
			{
				flag3 = true;
				break;
			}
		}
		this.slotAgent.transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
		this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
		if (this.startingHeadPiece != string.Empty && this.startingHeadPiece != null)
		{
			this.dummyAgent.agentInvDatabase.AddStartingHeadPiece(this.startingHeadPiece);
		}
		if (this.dummyAgent.inventory.equippedArmorHead == null && this.dummyAgent.inventory.defaultArmorHead != null)
		{
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(true);
			this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").GetComponent<Image>().sprite = this.gr.headPiecesDic[this.dummyAgent.inventory.defaultArmorHead.invItemName + "S"];
			if (this.dummyAgent.inventory.defaultArmorHead.behindHair && !flag2)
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
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.gui[0];
			}
			else if (flag3 && this.dummyAgent.inventory.defaultArmorHead.cantShowHair)
			{
				this.slotAgent.transform.Find("Head").transform.Find("Hair").GetComponent<Image>().sprite = this.gr.hairDic[text3 + "S_U"];
			}
		}
		this.dummyAgent.agentHitboxScript.SetupFeatures();
		this.dummyAgent.agentHitboxScript.GetColorFromString(this.hairColor, "Hair");
		color3 = this.dummyAgent.agentHitboxScript.hairColor;
		color4 = color3;
	}

	public void PressedSave()
	{
		bool flag = true;
		this.nameChosen = this.characterNameField.text;
		this.descriptionChosen = this.descriptionField.text;
		if (this.selectedSpace == "Notification" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "CancelPrompt" || this.selectedSpace == "ClearCharacterPrompt")
		{
			flag = false;
		}
		else if (this.nameChosen == string.Empty || this.nameChosen == null)
		{
			this.OpenNotification("CharacterCreationNoName");
			flag = false;
		}
		else if (this.gc.mainGUI.characterSelectScript.slotAgentTypes.Contains(this.nameChosen))
		{
			this.OpenNotification("CharacterCreationNameTaken");
			flag = false;
		}
		else
		{
			for (int i = 32; i < 48; i++)
			{
				if (this.gc.mainGUI.characterSelectScript.slotAgent[i].transform.parent.GetComponent<InvSlot>().characterSelectType == this.nameChosen && i - 32 != this.slotNumber)
				{
					this.OpenNotification("CharacterCreationHasSlot");
					flag = false;
				}
			}
		}
		if (flag)
		{
			this.OpenSavePrompt();
		}
	}

	public void PressedLoad()
	{
		if (this.selectedSpace == "Notification" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "CancelPrompt" || this.selectedSpace == "ClearCharacterPrompt")
		{
			return;
		}
		this.OpenLoad();
	}

	public void PressedImport()
	{
	}

	public void PressedSortBy()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
		if (this.sortByName)
		{
			this.sortByName = false;
		}
		else
		{
			this.sortByName = true;
		}
		if (this.agent.controllerType == "Gamepad")
		{
			this.gc.mainGUI.curSelectedChild = 0;
			this.curSelectedChildAbilities = 0;
			this.curSelectedChildTraits = 0;
			this.curSelectedChildItems = 0;
			this.curSelectedAbilities = this.buttonsAbilities[0].GetComponent<Selectable>();
			this.curSelectedTraits = this.buttonsTraits[0].GetComponent<Selectable>();
			this.curSelectedItems = this.buttonsItems[0].GetComponent<Selectable>();
		}
		this.OpenCharacterCreation(true);
	}

	public void PressedClearCharacter()
	{
		if (!this.justOpened)
		{
			this.OpenClearCharacterPrompt();
		}
	}

	public void OpenCancelPrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.cancelPrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptCancelCharacter", "Interface");
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.cancelPrompt.gameObject.SetActive(true);
		this.previousSelectedSpace = this.selectedSpace;
		this.previousCurSelectedMainGUI = this.agent.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "CancelPrompt";
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = null;
		}
		this.gc.menuGUI.curSelected = this.cancelPrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseCancelPrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.cancelPrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		IEnumerator enumerator = this.cancelPrompt.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		base.StartCoroutine(this.CantPressButtons());
	}

	public void OpenSavePrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.savePrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptSaveCharacter", "Interface");
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.savePrompt.gameObject.SetActive(true);
		this.previousSelectedSpace = this.selectedSpace;
		this.previousCurSelectedMainGUI = this.agent.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "SavePrompt";
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = null;
		}
		this.gc.menuGUI.curSelected = this.savePrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseSavePrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.savePrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		IEnumerator enumerator = this.savePrompt.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		base.StartCoroutine(this.CantPressButtons());
	}

	public void OpenClearCharacterPrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.clearCharacterPrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptClearCharacter", "Interface");
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.clearCharacterPrompt.gameObject.SetActive(true);
		this.previousSelectedSpace = this.selectedSpace;
		this.previousCurSelectedMainGUI = this.agent.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "ClearCharacterPrompt";
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = null;
		}
		this.gc.menuGUI.curSelected = this.clearCharacterPrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseClearCharacterPrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.clearCharacterPrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		IEnumerator enumerator = this.clearCharacterPrompt.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		base.StartCoroutine(this.CantPressButtons());
	}

	public void OpenLoad()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.loadMenu.gameObject.SetActive(true);
		this.previousSelectedSpace = this.selectedSpace;
		if (!this.justDeleted)
		{
			this.previousCurSelectedMainGUI = this.agent.mainGUI.curSelected;
		}
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelectedChild = 0;
		}
		this.selectedSpace = "Load";
		string text = Application.persistentDataPath;
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.mainGUI.noInterfaceControlExternal = true;
			this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = true;
			this.gc.mainGUI.noInterfaceControl = true;
			this.cantPressButtons = true;
			this.gc.consoleFunctions.LoadAllCharacters();
		}
		else
		{
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
			}
			if (!Directory.Exists(text + "/Characters/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Characters/");
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Characters/");
			FileInfo[] files = directoryInfo2.GetFiles();
			this.numButtonsLoad = (float)files.Length;
			List<SaveCharacterData> list = new List<SaveCharacterData>();
			int num = 0;
			while ((float)num < this.numButtonsLoad)
			{
				string text2 = files[num].Name.ToString();
				if (File.Exists(text + "/Characters/" + text2))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(text + "/Characters/" + text2, FileMode.Open);
						list.Add((SaveCharacterData)binaryFormatter.Deserialize(fileStream));
						fileStream.Close();
					}
					catch
					{
						Debug.LogError("Couldn't load character data!");
					}
				}
				num++;
			}
			this.OpenLoadExtra(list);
		}
	}

	private IEnumerator Testt2(List<SaveCharacterData> dataList)
	{
		Debug.LogError("LOADING...");
		yield return new WaitForSeconds(5f);
		Debug.LogError("LOADED!");
		this.OpenLoadExtra(dataList);
		yield break;
	}

	public void ConsoleCharacterDirectoryLoadCompleted(List<object> objectList)
	{
		List<SaveCharacterData> list = new List<SaveCharacterData>();
		for (int i = 0; i < objectList.Count; i++)
		{
			list.Add((SaveCharacterData)objectList[i]);
		}
		this.OpenLoadExtra(list);
	}

	public void OpenLoadExtra(List<SaveCharacterData> dataList)
	{
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.mainGUI.noInterfaceControlExternal = false;
			this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = false;
			this.gc.mainGUI.noInterfaceControl = false;
			this.cantPressButtons = false;
		}
		if ((float)dataList.Count <= this.numButtonsOnScreen)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonHelper buttonHelper in this.buttonsLoad)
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
		this.buttonsLoad.Clear();
		this.totalSizeLoad = (float)dataList.Count * this.yOffset;
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, this.totalSizeLoad);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num = -(this.yOffset / 2f);
		this.openLoadCount = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			GameObject gameObject = this.buttonCacheLoad[i];
			gameObject.SetActive(true);
			ButtonHelper component2 = gameObject.GetComponent<ButtonHelper>();
			component2.transform.localScale = new Vector3(1f, 1f, 1f);
			component2.transform.localPosition = new Vector3(0f, num, 0f);
			component2.mainGUI = this.agent.mainGUI;
			component2.worldSpaceGUI = this.agent.worldSpaceGUI;
			component2.characterCreation = this;
			component2.myText.resizeTextForBestFit = true;
			component2.scrollingButtonNum = i;
			component2.agent = this.agent;
			component2.scrollingButtonUnlock = null;
			component2.scrollingButtonItem = null;
			component2.scrollingButtonTrait = null;
			component2.scrollingButtonAgentName = string.Empty;
			component2.scrollingButtonLevelFeeling = string.Empty;
			component2.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsLoad.Add(component2);
			num -= this.yOffset;
			string empty = string.Empty;
			empty = dataList[i].characterName;
			component2.scrollingButtonType = empty;
			component2.myText.text = component2.scrollingButtonType;
			component2.scrollingHighlighted = false;
			component2.scrollingHighlighted2 = false;
			component2.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = component2.solidObjectButton;
			component2.button.spriteState = spriteState2;
			component2.button.interactable = true;
			component2.saveCharacterData = dataList[i];
		}
		if (this.buttonsLoad.Count > 0 && this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.buttonsLoad[0].GetComponent<Selectable>();
		}
		base.StartCoroutine(this.CantPressButtons());
	}

	public void OpenLoadOld()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.loadMenu.gameObject.SetActive(true);
		this.previousSelectedSpace = this.selectedSpace;
		if (!this.justDeleted)
		{
			this.previousCurSelectedMainGUI = this.agent.mainGUI.curSelected;
		}
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelectedChild = 0;
		}
		this.selectedSpace = "Load";
		string text = Application.persistentDataPath;
		if (!this.gc.consoleVersion || this.gc.fakeConsole)
		{
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
			}
			if (!Directory.Exists(text + "/Characters/"))
			{
				DirectoryInfo directoryInfo = Directory.CreateDirectory(text + "/Characters/");
			}
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text + "/Characters/");
		FileInfo[] files = directoryInfo2.GetFiles();
		this.numButtonsLoad = (float)files.Length;
		if (this.numButtonsLoad <= this.numButtonsOnScreen)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonHelper buttonHelper in this.buttonsLoad)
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
		this.buttonsLoad.Clear();
		this.totalSizeLoad = this.numButtonsLoad * this.yOffset;
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, this.totalSizeLoad);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num = -(this.yOffset / 2f);
		this.openLoadCount = 0;
		int num2 = 0;
		while ((float)num2 < this.numButtonsLoad)
		{
			GameObject gameObject = this.buttonCacheLoad[num2];
			gameObject.SetActive(true);
			ButtonHelper component2 = gameObject.GetComponent<ButtonHelper>();
			component2.transform.localScale = new Vector3(1f, 1f, 1f);
			component2.transform.localPosition = new Vector3(0f, num, 0f);
			component2.mainGUI = this.agent.mainGUI;
			component2.worldSpaceGUI = this.agent.worldSpaceGUI;
			component2.characterCreation = this;
			component2.myText.resizeTextForBestFit = true;
			component2.scrollingButtonNum = num2;
			component2.agent = this.agent;
			component2.scrollingButtonUnlock = null;
			component2.scrollingButtonItem = null;
			component2.scrollingButtonTrait = null;
			component2.scrollingButtonAgentName = string.Empty;
			component2.scrollingButtonLevelFeeling = string.Empty;
			component2.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsLoad.Add(component2);
			num -= this.yOffset;
			string text2 = Regex.Replace(files[num2].Name.ToString(), ".dat", string.Empty);
			component2.scrollingButtonType = text2;
			component2.myText.text = component2.scrollingButtonType;
			component2.scrollingHighlighted = false;
			component2.scrollingHighlighted2 = false;
			component2.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = component2.solidObjectButton;
			component2.button.spriteState = spriteState2;
			component2.button.interactable = true;
			SaveCharacterData saveCharacterData = null;
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.LoadData("Ch_" + this.characterName, "OpenLoad", false, num2);
			}
			else
			{
				if (File.Exists(text + "/Characters/" + component2.scrollingButtonType + ".dat"))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(text + "/Characters/" + component2.scrollingButtonType + ".dat", FileMode.Open);
						saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
						fileStream.Close();
					}
					catch
					{
						Debug.LogError("Couldn't load character data!");
					}
				}
				component2.saveCharacterData = saveCharacterData;
			}
			num2++;
		}
		if (this.buttonsLoad.Count > 0 && this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.buttonsLoad[0].GetComponent<Selectable>();
		}
		base.StartCoroutine(this.CantPressButtons());
	}

	public void OpenLoad2(int buttonNum, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string text = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
		}
		string text2 = "/Characters/" + this.characterName + ".dat";
		ButtonHelper component = this.buttonCacheLoad[buttonNum].GetComponent<ButtonHelper>();
		this.openLoadCount++;
		if (this.openLoadCount == this.buttonsLoad.Count)
		{
			SaveCharacterData saveCharacterData;
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				saveCharacterData = (SaveCharacterData)mySaveObject;
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(text + "/Characters/" + component.scrollingButtonType + ".dat", FileMode.Open);
				saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
			}
			for (int i = 0; i < this.buttonsLoad.Count; i++)
			{
				if (this.buttonsLoad[i].scrollingButtonNum == i)
				{
					this.buttonsLoad[i].saveCharacterData = saveCharacterData;
					break;
				}
			}
		}
	}

	public void CloseLoad()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
		this.loadMenu.gameObject.SetActive(false);
		this.SetDeleteMode(false);
		this.selectedSpace = this.previousSelectedSpace;
		this.deleteButton.mouseEnteredSlot = false;
		this.cancelButton2.mouseEnteredSlot = false;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		base.StartCoroutine(this.CantPressButtons());
	}

	public void OpenDeletePrompt(string myCurDeleting)
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.deletePrompt.gameObject.SetActive(true);
		this.previousSelectedSpaceLoad = this.selectedSpace;
		this.previousCurSelectedMainGUILoad = this.agent.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "DeletePrompt";
		this.curDeleting = myCurDeleting;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = null;
		}
		this.gc.menuGUI.curSelected = this.deletePrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseDeletePrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.deletePrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpaceLoad;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUILoad;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		base.StartCoroutine(this.CantPressButtons());
		IEnumerator enumerator = this.deletePrompt.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
	}

	private IEnumerator CantPressButtons()
	{
		this.cantPressButtons = true;
		yield return null;
		this.cantPressButtons = false;
		yield break;
	}

	public void OpenNotification(string notificationType)
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.notification.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName(notificationType, "Interface");
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.notification.gameObject.SetActive(true);
		if (this.loadMenu.gameObject.activeSelf)
		{
			this.previousSelectedSpaceLoad = this.selectedSpace;
		}
		else
		{
			this.previousSelectedSpace = this.selectedSpace;
		}
		this.previousCurSelectedMainGUI = this.agent.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "Notification";
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = null;
		}
		this.gc.menuGUI.curSelected = this.notification.Find("OKButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseNotification()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.notification.gameObject.SetActive(false);
		if (this.loadMenu.gameObject.activeSelf)
		{
			this.selectedSpace = this.previousSelectedSpaceLoad;
		}
		else
		{
			this.selectedSpace = this.previousSelectedSpace;
		}
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		base.StartCoroutine(this.CantPressButtons());
	}

	public void DoSave()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.SaveCharacter();
		this.savePrompt.gameObject.SetActive(false);
		if (this.selectedSpace != "Notification")
		{
			this.selectedSpace = this.previousSelectedSpace;
			if (this.agent.controllerType == "Gamepad")
			{
				this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
			}
			this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
			this.agent.mainGUI.characterSelectScript.AddCustomCharacter(this.slotNumber);
			this.openedAlready = false;
			this.showingCharacterCreation = false;
			IEnumerator enumerator = this.savePrompt.transform.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					if (transform.GetComponent<MenuButtonHelper>())
					{
						transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
					}
				}
			}
			finally
			{
				IDisposable disposable;
				if ((disposable = enumerator as IDisposable) != null)
				{
					disposable.Dispose();
				}
			}
			this.CloseCharacterCreation();
		}
		this.gc.unlocks.DoUnlockEarly("CreateCustomCharacter", "Extra");
	}

	public void DoLoad(string characterName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.LoadCharacter(characterName, false);
		base.StartCoroutine(this.DoLoad2());
	}

	private IEnumerator DoLoad2()
	{
		this.gc.mainGUI.noInterfaceControlExternal = true;
		this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = true;
		this.gc.mainGUI.noInterfaceControl = true;
		this.cantPressButtons = true;
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			while (!this.loadedCharacter)
			{
				yield return null;
			}
		}
		this.gc.mainGUI.noInterfaceControlExternal = false;
		this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = false;
		this.gc.mainGUI.noInterfaceControl = false;
		this.cantPressButtons = false;
		if (!this.notification.gameObject.activeSelf)
		{
			this.loadMenu.gameObject.SetActive(false);
			this.selectedSpace = this.previousSelectedSpace;
			if (this.agent.controllerType == "Gamepad")
			{
				this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
			}
			this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		}
		yield break;
	}

	public void DoClearCharacter()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.clearCharacterPrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		this.removeCustomCharacters.Add(this.gc.sessionDataBig.customCharacterSlots[this.slotNumber]);
		this.openedAlready = false;
		this.showingCharacterCreation = false;
		IEnumerator enumerator = this.clearCharacterPrompt.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		this.CloseCharacterCreation();
	}

	public void DoDelete()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.DeleteCharacterData();
		base.StartCoroutine(this.JustDeleted());
		this.deletePrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUILoad;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		this.removeCustomCharacters.Add(this.curDeleting);
		IEnumerator enumerator = this.deletePrompt.transform.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
				}
			}
		}
		finally
		{
			IDisposable disposable;
			if ((disposable = enumerator as IDisposable) != null)
			{
				disposable.Dispose();
			}
		}
		this.OpenLoad();
	}

	private IEnumerator JustDeleted()
	{
		this.justDeleted = true;
		yield return null;
		this.justDeleted = false;
		yield break;
	}

	public void SaveCharacter()
	{
		try
		{
			bool flag = false;
			string text = Application.persistentDataPath;
			if (!this.gc.consoleVersion || this.gc.fakeConsole)
			{
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
				}
				if (!Directory.Exists(text))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(text);
				}
				if (!Directory.Exists(text + "/Characters/"))
				{
					DirectoryInfo directoryInfo2 = Directory.CreateDirectory(text + "/Characters/");
				}
				if (!Directory.Exists(text + "/Characters/"))
				{
					Debug.LogError("Could not create directory");
					this.OpenNotification("CantCreateFile");
					return;
				}
			}
			SaveCharacterData saveCharacterData = new SaveCharacterData();
			saveCharacterData.characterName = this.nameChosen;
			saveCharacterData.characterDescription = this.descriptionChosen;
			saveCharacterData.bodyType = this.bodyType;
			saveCharacterData.bodyColorName = this.bodyColor;
			saveCharacterData.hairType = this.hairType;
			saveCharacterData.hairColorName = this.hairColor;
			saveCharacterData.facialHair = this.facialHair;
			saveCharacterData.skinColorName = this.skinColor;
			saveCharacterData.legsColorName = this.legsColor;
			saveCharacterData.eyesType = this.eyesType;
			saveCharacterData.eyesColorName = this.eyesColor;
			saveCharacterData.startingHeadPiece = this.startingHeadPiece;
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
			saveCharacterData.specialAbility = this.abilityChosen;
			if (this.usedPoints > this.totalPoints || this.itemCount > this.itemLimit || this.traitCount > this.traitLimit)
			{
				saveCharacterData.exceededPoints = true;
			}
			else
			{
				saveCharacterData.exceededPoints = false;
			}
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				this.gc.consoleFunctions.SaveData(saveCharacterData, "Ch_" + this.nameChosen);
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream;
				if (!File.Exists(text + "/Characters/" + this.nameChosen + ".dat"))
				{
					flag = true;
					fileStream = File.Create(text + "/Characters/" + this.nameChosen + ".dat");
				}
				else
				{
					fileStream = File.Create(text + "/Characters/Temp.dat");
				}
				binaryFormatter.Serialize(fileStream, saveCharacterData);
				fileStream.Close();
				if (!flag)
				{
					File.Replace(text + "/Characters/Temp.dat", text + "/Characters/" + this.nameChosen + ".dat", text + "/BackupData/Backup" + this.nameChosen + ".dat");
				}
			}
			this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] = this.nameChosen;
			this.gc.sessionDataBig.customCharacterSlotsDetails[this.slotNumber] = saveCharacterData;
			this.gc.unlocks.SaveUnlockData();
		}
		catch
		{
			Debug.LogError("Couldn't save character data!");
			this.OpenNotification("CantSaveCharacterData");
		}
	}

	public void LoadCharacterLight(int slotNum, bool secondTry)
	{
		string text = this.gc.sessionDataBig.customCharacterSlots[slotNum];
		this.gc = GameController.gameController;
		string text2 = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
		}
		string text3 = "/Characters/" + text + ".dat";
		if (secondTry)
		{
			text3 = "/BackupData/Backup" + text + ".dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.LoadData("Ch_" + text, "LoadCharacterLight", secondTry, slotNum);
		}
		else if (File.Exists(text2 + text3))
		{
			this.LoadCharacterLight2(slotNum, secondTry, true, null);
		}
		else
		{
			this.LoadCharacterLight2(slotNum, secondTry, false, null);
		}
	}

	public void LoadCharacterLight2(int slotNum, bool secondTry, bool foundFile, object mySaveObject)
	{
		string text = this.gc.sessionDataBig.customCharacterSlots[slotNum];
		this.gc = GameController.gameController;
		string text2 = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
		}
		string text3 = "/Characters/" + text + ".dat";
		if (secondTry)
		{
			text3 = "/BackupData/Backup" + text + ".dat";
		}
		SaveCharacterData saveCharacterData = null;
		this.gc.mainGUI.characterSelectScript.attemptedCharacterLoad[slotNum] = true;
		if (foundFile)
		{
			try
			{
				if (this.gc.consoleVersion && !this.gc.fakeConsole)
				{
					saveCharacterData = (SaveCharacterData)mySaveObject;
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text2 + text3, FileMode.Open);
					saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
			}
			catch
			{
				if (!secondTry && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load Character Data for " + text + ", Trying Backup");
					this.LoadCharacterLight(slotNum, true);
				}
				else
				{
					Debug.LogError("Failed to Load Character Data for " + text + "!");
				}
			}
		}
		if (saveCharacterData != null)
		{
			this.gc.sessionDataBig.customCharacterSlotsDetails[slotNum] = saveCharacterData;
			this.gc.mainGUI.characterSelectScript.characterLoaded[slotNum] = true;
			return;
		}
		this.gc.mainGUI.characterSelectScript.characterLoaded[slotNum] = false;
	}

	public void LoadCharacter(string characterName, bool secondTry)
	{
		this.gc = GameController.gameController;
		string text = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
		}
		string text2 = "/Characters/" + characterName + ".dat";
		if (secondTry)
		{
			text2 = "/BackupData/Backup" + characterName + ".dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.loadedCharacter = false;
			this.gc.consoleFunctions.LoadData("Ch_" + characterName, "LoadCharacter", secondTry);
		}
		else if (File.Exists(text + text2))
		{
			this.LoadCharacter2(characterName, secondTry, true, null);
		}
		else
		{
			this.LoadCharacter2(characterName, secondTry, false, null);
		}
	}

	private IEnumerator Testt(string characterName, bool secondTry, bool foundFile, object mySaveObject)
	{
		Debug.LogError("LOADING...");
		yield return new WaitForSeconds(5f);
		Debug.LogError("LOADED!");
		this.LoadCharacter2(characterName, secondTry, foundFile, mySaveObject);
		yield break;
	}

	public void LoadCharacter2(string characterName, bool secondTry, bool foundFile, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string text = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
		}
		string text2 = "/Characters/" + characterName + ".dat";
		if (secondTry)
		{
			text2 = "/BackupData/Backup" + characterName + ".dat";
		}
		SaveCharacterData saveCharacterData = null;
		this.loadedCharacter = true;
		if (foundFile)
		{
			try
			{
				if (this.gc.consoleVersion && !this.gc.fakeConsole)
				{
					saveCharacterData = (SaveCharacterData)mySaveObject;
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(text + text2, FileMode.Open);
					saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
			}
			catch
			{
				if (!secondTry && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load Character Data for " + characterName + ", Trying Backup");
					this.LoadCharacter(characterName, true);
				}
				else
				{
					Debug.LogError("Failed to Load Character Data for " + characterName + "!");
					this.OpenNotification("CantLoadCharacterData");
				}
			}
		}
		if (saveCharacterData != null)
		{
			this.nameChosen = saveCharacterData.characterName;
			this.descriptionChosen = saveCharacterData.characterDescription;
			this.bodyType = saveCharacterData.bodyType;
			this.bodyColor = saveCharacterData.bodyColorName;
			this.hairType = saveCharacterData.hairType;
			this.hairColor = saveCharacterData.hairColorName;
			this.facialHair = saveCharacterData.facialHair;
			this.skinColor = saveCharacterData.skinColorName;
			this.legsColor = saveCharacterData.legsColorName;
			this.eyesType = saveCharacterData.eyesType;
			this.eyesColor = saveCharacterData.eyesColorName;
			this.startingHeadPiece = saveCharacterData.startingHeadPiece;
			this.endurance = saveCharacterData.endurance;
			this.strength = saveCharacterData.strength;
			this.accuracy = saveCharacterData.accuracy;
			this.speed = saveCharacterData.speed;
			this.traitsChosen.Clear();
			this.itemsChosen.Clear();
			foreach (string text3 in saveCharacterData.traits)
			{
				this.traitsChosen.Add(this.gc.unlocks.GetUnlock(text3, "Trait"));
			}
			foreach (string text4 in saveCharacterData.items)
			{
				this.itemsChosen.Add(this.gc.unlocks.GetUnlock(text4, "Item"));
			}
			this.abilityChosen = saveCharacterData.specialAbility;
			if (this.eyesType == string.Empty || this.eyesType == null)
			{
				this.eyesType = "Eyes";
			}
			if (this.eyesColor == string.Empty || this.eyesColor == null)
			{
				this.eyesColor = "White";
			}
			this.characterNameField.text = this.nameChosen;
			this.descriptionField.text = this.descriptionChosen;
			this.enduranceTextAmount.text = string.Empty + (this.endurance + 1);
			this.speedTextAmount.text = string.Empty + (this.speed + 1);
			this.strengthTextAmount.text = string.Empty + (this.strength + 1);
			this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
			this.ShowSlotAgent();
			foreach (ButtonHelper buttonHelper in this.buttonsTraits)
			{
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
				buttonHelper3.scrollingHighlighted = false;
				buttonHelper3.scrollingHighlighted2 = false;
				buttonHelper3.scrollingHighlighted3 = false;
				SpriteState spriteState3 = default(SpriteState);
				spriteState3.highlightedSprite = buttonHelper3.solidObjectButton;
				buttonHelper3.button.spriteState = spriteState3;
				buttonHelper3.button.interactable = true;
			}
			foreach (ButtonHelper buttonHelper4 in this.buttonsTraits)
			{
				foreach (Unlock unlock in this.traitsChosen)
				{
					if (unlock.unlockName == buttonHelper4.scrollingButtonType)
					{
						buttonHelper4.scrollingHighlighted = true;
						SpriteState spriteState4 = default(SpriteState);
						spriteState4.highlightedSprite = buttonHelper4.solidObjectButtonSelected;
						buttonHelper4.button.spriteState = spriteState4;
					}
				}
			}
			foreach (ButtonHelper buttonHelper5 in this.buttonsItems)
			{
				foreach (Unlock unlock2 in this.itemsChosen)
				{
					if (unlock2.unlockName == buttonHelper5.scrollingButtonType)
					{
						buttonHelper5.scrollingHighlighted = true;
						SpriteState spriteState5 = default(SpriteState);
						spriteState5.highlightedSprite = buttonHelper5.solidObjectButtonSelected;
						buttonHelper5.button.spriteState = spriteState5;
					}
				}
			}
			foreach (ButtonHelper buttonHelper6 in this.buttonsAbilities)
			{
				if (this.abilityChosen == buttonHelper6.scrollingButtonType)
				{
					buttonHelper6.scrollingHighlighted = true;
					SpriteState spriteState6 = default(SpriteState);
					spriteState6.highlightedSprite = buttonHelper6.solidObjectButtonSelected;
					buttonHelper6.button.spriteState = spriteState6;
				}
			}
			this.CreatePointTallyText();
		}
	}

	public void DeleteCharacterData()
	{
		string text = this.curDeleting;
		string text2 = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Streets of Rogue";
		}
		File.Delete(text2 + "/Characters/" + text + ".dat");
	}

	public void ToggleDeleteMode()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
		if (!this.deleteMode)
		{
			this.SetDeleteMode(true);
		}
		else
		{
			this.SetDeleteMode(false);
		}
	}

	public void SetDeleteMode(bool myMode)
	{
		this.deleteMode = myMode;
		if (this.deleteMode)
		{
			this.deleteButton.isRed = true;
			this.deleteButton.image.color = new Color32(197, 0, 94, byte.MaxValue);
		}
		else
		{
			this.deleteButton.isRed = false;
			this.deleteButton.image.color = new Color32(60, 56, 204, byte.MaxValue);
		}
	}

	private void Update()
	{
		if (!this.canvas.enabled)
		{
			return;
		}
		if (this.selectedSpace == "Appearance" || this.selectedSpace == "Attributes" || this.selectedSpace == "BasicDetails" || this.selectedSpace == "CancelPrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "Notification" || this.selectedSpace == "ClearCharacterPrompt")
		{
			this.gc.menuGUI.GamepadNavigation();
		}
	}
}
