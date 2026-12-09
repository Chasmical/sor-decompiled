using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.RegularExpressions;
using Steamworks;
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

	public bool usingEfficientScroller;

	public Text titleText;

	public Text loadMenuTitleText;

	public Transform characterName;

	public Transform characterDescription;

	public Transform attributesMenu;

	public Transform loadMenu;

	public Transform savePrompt;

	public Transform workshopSubmitPrompt;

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

	public Transform bigQuestsMenu;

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

	public GameObject contentBigQuests;

	public ScrollRect scrollViewBigQuests;

	public Scrollbar scrollBarBigQuests;

	public Scrollbar scrollBarDetailsBigQuests;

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

	public GameObject detailsBigQuests;

	public Text detailsTitleBigQuests;

	public Text detailsTextBigQuests;

	public Image detailsImageBigQuests;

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

	public GameObject workshopSubmission;

	public GameObject workshopSubmissionOverlay;

	public GameObject controlInstructions;

	public MenuButtonHelper saveCharacterButton;

	public MenuButtonHelper deleteButton;

	public MenuButtonHelper sortByButton;

	public MenuButtonHelper clearCharacterButton;

	public MenuButtonHelper workshopSubmitButton;

	public MenuButtonHelper cancelButton;

	public MenuButtonHelper cancelButton2;

	public MenuButtonHelper loadButton;

	public bool sortByName;

	public GameObject scrollingMenuButtonGo;

	public ButtonHelper scrollingMenuButton;

	public List<ButtonData> buttonsDataLoad = new List<ButtonData>();

	public List<ButtonData> buttonsDataTraits = new List<ButtonData>();

	public List<ButtonData> buttonsDataItems = new List<ButtonData>();

	public List<ButtonData> buttonsDataAbilities = new List<ButtonData>();

	public List<ButtonData> buttonsDataBigQuests = new List<ButtonData>();

	public ScrollerController scrollerControllerLoad;

	public ScrollerController scrollerControllerTraits;

	public ScrollerController scrollerControllerItems;

	public ScrollerController scrollerControllerAbilities;

	public ScrollerController scrollerControllerBigQuests;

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

	public float yOffset;

	public float numButtonsLoad;

	public float numButtonsTraits;

	public float numButtonsItems;

	public float numButtonsAbilities;

	public float numButtonsBigQuests;

	public float numButtonsOnScreen;

	public float totalSizeLoad;

	public float totalSizeTraits;

	public float totalSizeItems;

	public float totalSizeAbilities;

	public float totalSizeBigQuests;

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

	public List<GameObject> buttonCacheBigQuests = new List<GameObject>();

	public bool justOpened;

	public bool justClosed;

	public bool hasSetupLoadouts;

	public bool loadingLoadouts;

	public NuggetSlot nuggetSlot;

	public List<Unlock> listUnlocksTraits = new List<Unlock>();

	public List<Unlock> listUnlocksItems = new List<Unlock>();

	public List<Unlock> listUnlocksAbilities = new List<Unlock>();

	public List<Unlock> listUnlocksBigQuests = new List<Unlock>();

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

	public string bigQuestChosen;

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

	public Selectable curSelectedBigQuests;

	public int curSelectedChildTraits;

	public int curSelectedChildItems;

	public int curSelectedChildAbilities;

	public int curSelectedChildBigQuests;

	public Selectable previousCurSelectedMenuGUI;

	public Selectable previousCurSelectedMainGUI;

	public Selectable previousCurSelectedMainGUILoad;

	public Canvas canvas;

	public int slotNumber;

	public bool showingCharacterCreation;

	public bool refreshing;

	public bool justPressedSortBy;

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

	public bool submittingWorkshopContent;

	public bool submittedWorkshopContent;

	public bool failedWorkshopContent;

	private string workshopTitle;

	private string workshopDescription;

	private string curPublishedFileName;

	public PublishedFileId_t curPublishedFileID;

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
		this.workshopSubmitPrompt = this.tr.Find("WorkshopSubmitPrompt");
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
		this.workshopSubmitButton = this.tr.Find("BasicDetails").transform.Find("WorkshopSubmit").GetComponent<MenuButtonHelper>();
		if (this.gc.consoleVersion || this.gc.usingGog || this.gc.usingUWP || this.gc.usingGDK || !this.gc.allowLevelEditor || this.gc.usingSteamDeck)
		{
			this.workshopSubmitButton.gameObject.SetActive(false);
		}
		this.cancelButton = this.tr.Find("Cancel").GetComponent<MenuButtonHelper>();
		this.cancelButton2 = this.loadMenu.Find("Cancel").GetComponent<MenuButtonHelper>();
		this.loadButton = this.tr.Find("LoadCharacterButton").GetComponent<MenuButtonHelper>();
		if (this.gc.consoleVersion)
		{
			this.loadButton.gameObject.SetActive(false);
		}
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
		this.bigQuestsMenu = this.tr.Find("BigQuestsSelection");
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
		this.scrollViewBigQuests = this.bigQuestsMenu.Find("ScrollView").GetComponent<ScrollRect>();
		this.contentBigQuests = this.scrollViewBigQuests.transform.Find("Content").gameObject;
		this.scrollBarBigQuests = this.bigQuestsMenu.Find("Scrollbar").GetComponent<Scrollbar>();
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
		this.detailsBigQuests = this.bigQuestsMenu.Find("Details").gameObject;
		this.detailsTitleBigQuests = this.detailsBigQuests.transform.Find("DetailsTitle").GetComponent<Text>();
		this.detailsTextBigQuests = this.detailsBigQuests.transform.Find("DetailsText").GetComponent<Text>();
		this.detailsImageBigQuests = this.detailsBigQuests.transform.Find("DetailsImage").GetComponent<Image>();
		this.workshopSubmission = base.transform.Find("WorkshopSubmission").gameObject;
		this.workshopSubmissionOverlay = base.transform.Find("WorkshopSubmissionOverlay").gameObject;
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
			this.detailsTextBigQuests.resizeTextForBestFit = false;
		}
		this.nuggetSlot = this.tr.Find("NuggetSlot").GetComponent<NuggetSlot>();
		this.yOffset = 46f;
		this.numButtonsOnScreen = 16f;
		this.canPressButtons = true;
		this.menuType = "CharacterCreation";
		this.sortByName = true;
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
		this.bodyTypes.Add("RobotPlayer");
		this.bodyTypes.Add("Alien");
		this.bodyTypes.Add("Firefighter");
		this.bodyTypes.Add("Mayor");
		if (this.gc.dcContent)
		{
			this.bodyTypes.Add("Courier");
			this.bodyTypes.Add("MechPilot");
			this.bodyTypes.Add("Mech");
			this.bodyTypes.Add("Demolitionist");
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
		this.bodyTypes.Add("G_Mayor");
		if (this.gc.dcContent)
		{
			this.bodyTypes.Add("G_Courier");
			this.bodyTypes.Add("G_MechPilot");
			this.bodyTypes.Add("G_Mech");
			this.bodyTypes.Add("G_Demolitionist");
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
		if (this.gc.dcContent)
		{
			this.bodyColors.Add("MechSkin");
		}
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
		this.hairTypes.Add("RobotPlayerHead");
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
		if (this.gc.dcContent)
		{
			this.skinColors.Add("MechSkin");
		}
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
		if (this.gc.dcContent)
		{
			this.legsColors.Add("MechSkin");
		}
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
		this.startingHeadPieces.Add("");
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
		try
		{
			this.scrollerControllerLoad = this.loadMenu.transform.Find("ScrollerController").GetComponent<ScrollerController>();
			this.scrollerControllerLoad.menuType = "Load";
			this.scrollerControllerTraits = this.traitsMenu.transform.Find("ScrollerController").GetComponent<ScrollerController>();
			this.scrollerControllerTraits.menuType = "Traits";
			this.scrollerControllerItems = this.itemsMenu.transform.Find("ScrollerController").GetComponent<ScrollerController>();
			this.scrollerControllerItems.menuType = "Items";
			this.scrollerControllerAbilities = this.abilitiesMenu.transform.Find("ScrollerController").GetComponent<ScrollerController>();
			this.scrollerControllerAbilities.menuType = "Abilities";
			this.scrollerControllerBigQuests = this.bigQuestsMenu.transform.Find("ScrollerController").GetComponent<ScrollerController>();
			this.scrollerControllerBigQuests.menuType = "BigQuest";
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
		this.basicDetails.gameObject.SetActive(false);
		this.appearance.gameObject.SetActive(false);
		this.savePrompt.gameObject.SetActive(false);
		this.workshopSubmitPrompt.gameObject.SetActive(false);
		this.clearCharacterPrompt.gameObject.SetActive(false);
		this.cancelPrompt.gameObject.SetActive(false);
		this.notification.gameObject.SetActive(false);
		this.deletePrompt.gameObject.SetActive(false);
		this.attributesMenu.gameObject.SetActive(false);
		this.loadMenu.gameObject.SetActive(false);
		this.traitsMenu.gameObject.SetActive(false);
		this.itemsMenu.gameObject.SetActive(false);
		this.abilitiesMenu.gameObject.SetActive(false);
		this.bigQuestsMenu.gameObject.SetActive(false);
		this.usingEfficientScroller = true;
		this.curPublishedFileID = PublishedFileId_t.Invalid;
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
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		for (int i = 0; i < this.traitsChosen.Count; i++)
		{
			if (this.traitsChosen[i].unlockName == "Rechargeable")
			{
				num2 = 0;
				num3 = 0;
				num4 = 0;
				flag2 = true;
			}
			if (this.traitsChosen[i].unlockName == "RollerSkates")
			{
				num3 = 0;
				flag3 = true;
			}
			if (this.traitsChosen[i].unlockName == "BigCollider")
			{
				num3 = 0;
				flag4 = true;
			}
			if (this.traitsChosen[i].unlockName == "CantAttack")
			{
				num2 = 0;
				num4 = 0;
				flag5 = true;
			}
			if (this.traitsChosen[i].unlockName == "AttacksOneDamage")
			{
				num2 = 0;
				num4 = 0;
				flag6 = true;
			}
		}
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
		this.pointTallyText.text = "";
		if (this.nameChosen == "" || this.nameChosen == null)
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
		Text text4;
		if (this.usedPoints > this.totalPoints)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				"<color=red>",
				this.gc.nameDB.GetName("TotalPoints", "Interface"),
				": ",
				this.usedPoints.ToString(),
				" / ",
				this.totalPoints.ToString(),
				"</color>\n"
			});
			flag = true;
		}
		else
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("TotalPoints", "Interface"),
				": ",
				this.usedPoints.ToString(),
				" / ",
				this.totalPoints.ToString(),
				"\n"
			});
		}
		if (this.traitCount > this.traitLimit)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				"<color=red>",
				this.gc.nameDB.GetName("TraitUnlocks", "Interface"),
				": ",
				this.traitCount.ToString(),
				" / ",
				this.traitLimit.ToString(),
				"</color>\n"
			});
			flag = true;
		}
		else
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("TraitUnlocks", "Interface"),
				": ",
				this.traitCount.ToString(),
				" / ",
				this.traitLimit.ToString(),
				"\n"
			});
		}
		if (this.itemCount > this.itemLimit)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				"<color=red>",
				this.gc.nameDB.GetName("ItemUnlocks", "Interface"),
				": ",
				this.itemCount.ToString(),
				" / ",
				this.itemLimit.ToString(),
				"</color>\n"
			});
			flag = true;
		}
		else
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("ItemUnlocks", "Interface"),
				": ",
				this.itemCount.ToString(),
				" / ",
				this.itemLimit.ToString(),
				"\n"
			});
		}
		if (flag)
		{
			Text text5 = this.pointTallyText;
			text5.text = text5.text + "<color=red>" + this.gc.nameDB.GetName("ExceededPoints", "Interface") + "</color>\n";
		}
		Text text6 = this.pointTallyText;
		text6.text += "\n";
		Text text7 = this.pointTallyText;
		text7.text = text7.text + "<color=yellow>- " + this.gc.nameDB.GetName("Stats", "Interface") + " - </color>\n";
		text4 = this.pointTallyText;
		text4.text = string.Concat(new string[]
		{
			text4.text,
			this.gc.nameDB.GetName("Endurance", "Interface"),
			": ",
			(this.endurance + 1).ToString(),
			"/4 | <color=orange>",
			num.ToString(),
			"</color>\n"
		});
		if (flag2)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
				" | <color=orange>",
				num3.ToString(),
				"</color>\n"
			});
		}
		else if (flag3)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				this.gc.nameDB.GetName("RollerSkates", "StatusEffect"),
				" | <color=orange>",
				num3.ToString(),
				"</color>\n"
			});
		}
		else if (flag4)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				this.gc.nameDB.GetName("BigCollider", "StatusEffect"),
				" | <color=orange>",
				num3.ToString(),
				"</color>\n"
			});
		}
		else
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Speed", "Interface"),
				": ",
				(this.speed + 1).ToString(),
				"/4 | <color=orange>",
				num3.ToString(),
				"</color>\n"
			});
		}
		if (flag2)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
				" | <color=orange>",
				num2.ToString(),
				"</color>\n"
			});
		}
		else if (flag5)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
				" | <color=orange>",
				num2.ToString(),
				"</color>\n"
			});
		}
		else if (flag6)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
				" | <color=orange>",
				num2.ToString(),
				"</color>\n"
			});
		}
		else
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Strength", "Interface"),
				": ",
				(this.strength + 1).ToString(),
				"/4 | <color=orange>",
				num2.ToString(),
				"</color>\n"
			});
		}
		if (flag2)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
				" | <color=orange>",
				num4.ToString(),
				"</color>\n"
			});
		}
		else if (flag5)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
				" | <color=orange>",
				num2.ToString(),
				"</color>\n"
			});
		}
		else if (flag6)
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
				" | <color=orange>",
				num2.ToString(),
				"</color>\n"
			});
		}
		else
		{
			text4 = this.pointTallyText;
			text4.text = string.Concat(new string[]
			{
				text4.text,
				this.gc.nameDB.GetName("Accuracy", "Interface"),
				": ",
				(this.accuracy + 1).ToString(),
				"/4 | <color=orange>",
				num4.ToString(),
				"</color>\n"
			});
		}
		if (this.abilityChosen != null && this.abilityChosen != "")
		{
			Text text8 = this.pointTallyText;
			text8.text = text8.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " -</color>\n";
			if (unlock != null)
			{
				text4 = this.pointTallyText;
				text4.text = string.Concat(new string[]
				{
					text4.text,
					"<color=white>",
					this.gc.nameDB.GetName(this.abilityChosen, "Item"),
					"</color> | <color=orange>",
					unlock.cost3.ToString(),
					"</color>\n"
				});
			}
		}
		if (this.traitsChosen.Count > 0)
		{
			Text text9 = this.pointTallyText;
			text9.text = text9.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " -</color>\n";
		}
		foreach (Unlock unlock4 in this.traitsChosen)
		{
			try
			{
				Text text10 = this.pointTallyText;
				text10.text += this.gc.nameDB.GetName(unlock4.unlockName, "StatusEffect");
				if (unlock4.cost3 < 0)
				{
					Text text11 = this.pointTallyText;
					text11.text = text11.text + " | <color=lime>" + unlock4.cost3.ToString() + "</color>\n";
				}
				else
				{
					Text text12 = this.pointTallyText;
					text12.text = text12.text + " | <color=orange>" + unlock4.cost3.ToString() + "</color>\n";
				}
			}
			catch
			{
			}
		}
		if (this.itemsChosen.Count > 0)
		{
			Text text13 = this.pointTallyText;
			text13.text = text13.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " -</color>\n";
		}
		foreach (Unlock unlock5 in this.itemsChosen)
		{
			try
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = unlock5.unlockName;
				invItem.SetupDetails(false);
				if (invItem.rewardCount != 1 && !invItem.isArmor && !invItem.isArmorHead && invItem.itemType != "WeaponMelee")
				{
					text4 = this.pointTallyText;
					text4.text = string.Concat(new string[]
					{
						text4.text,
						this.gc.nameDB.GetName(unlock5.unlockName, "Item"),
						" (",
						invItem.rewardCount.ToString(),
						") | <color=orange>",
						unlock5.cost3.ToString(),
						"</color>"
					});
				}
				else
				{
					text4 = this.pointTallyText;
					text4.text = string.Concat(new string[]
					{
						text4.text,
						this.gc.nameDB.GetName(unlock5.unlockName, "Item"),
						" | <color=orange>",
						unlock5.cost3.ToString(),
						"</color>"
					});
				}
				Text text14 = this.pointTallyText;
				text14.text += "\n";
			}
			catch
			{
			}
		}
		if (this.bigQuestChosen != null && this.bigQuestChosen != "")
		{
			Text text15 = this.pointTallyText;
			text15.text = text15.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("BigQuestCaps", "Interface") + " -</color>\n";
			if (this.bigQuestChosen == "Gangbanger" || this.bigQuestChosen == "GangbangerB")
			{
				Text text16 = this.pointTallyText;
				text16.text = text16.text + "<color=white>" + this.gc.nameDB.GetName(this.bigQuestChosen + "_BQ", "Unlock") + "</color>";
				Text text17 = this.pointTallyText;
				text17.text = text17.text + " (" + this.gc.nameDB.GetName(this.bigQuestChosen + "_N", "Agent") + ")\n";
				return;
			}
			Text text18 = this.pointTallyText;
			text18.text = text18.text + "<color=white>" + this.gc.nameDB.GetName(this.bigQuestChosen + "_BQ", "Unlock") + "</color>\n";
		}
	}

	public bool HasUnlock(string listType, string unlockName)
	{
		if (listType == "Traits")
		{
			using (List<Unlock>.Enumerator enumerator = this.traitsChosen.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Unlock unlock = enumerator.Current;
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
				return false;
			}
		}
		if (listType == "Items")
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
			using (List<Unlock>.Enumerator enumerator = this.gc.sessionDataBig.traitUnlocksCharacterCreation.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Unlock unlock = enumerator.Current;
					if (unlock.unlockName == unlockName && !unlock.removal)
					{
						this.traitsChosen.Add(unlock);
						break;
					}
				}
				return;
			}
		}
		if (listType == "Items")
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
			using (List<Unlock>.Enumerator enumerator = this.traitsChosen.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Unlock unlock = enumerator.Current;
					if (unlock.unlockName == unlockName)
					{
						this.traitsChosen.Remove(unlock);
						break;
					}
				}
				return;
			}
		}
		if (listType == "Items")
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
				foreach (ButtonData buttonData in this.buttonsDataTraits)
				{
					if (buttonData.scrollingButtonType == text)
					{
						buttonData.scrollingHighlighted = false;
						buttonData.highlightedSprite = this.solidObjectButton;
						this.RemoveFromList("Traits", buttonData.scrollingButtonType);
					}
				}
			}
			if (this.HasUnlock("Items", text))
			{
				foreach (ButtonData buttonData2 in this.buttonsDataItems)
				{
					if (buttonData2.scrollingButtonType == text)
					{
						buttonData2.scrollingHighlighted = false;
						buttonData2.highlightedSprite = this.solidObjectButton;
						this.RemoveFromList("Items", buttonData2.scrollingButtonType);
					}
				}
			}
			foreach (ButtonData buttonData3 in this.buttonsDataAbilities)
			{
				if (buttonData3.scrollingButtonType == text && text == this.abilityChosen)
				{
					buttonData3.scrollingHighlighted = false;
					buttonData3.highlightedSprite = this.solidObjectButton;
					this.abilityChosen = "";
				}
			}
			foreach (ButtonData buttonData4 in this.buttonsDataBigQuests)
			{
				if (buttonData4.scrollingButtonType == text && text == this.bigQuestChosen)
				{
					buttonData4.scrollingHighlighted = false;
					buttonData4.highlightedSprite = this.solidObjectButton;
					this.bigQuestChosen = "";
				}
			}
		}
	}

	public void SortUnlocks(List<Unlock> myUnlockList, string unlockType)
	{
		List<Unlock> list = new List<Unlock>();
		List<Unlock> list2 = new List<Unlock>();
		List<Unlock> list3 = new List<Unlock>();
		if (myUnlockList == this.gc.sessionDataBig.agentUnlocks)
		{
			for (int i = 0; i < myUnlockList.Count; i++)
			{
				if (myUnlockList[i].unlockName == "Cop2")
				{
					myUnlockList.RemoveAt(i);
					break;
				}
			}
			for (int j = 0; j < myUnlockList.Count; j++)
			{
				if (myUnlockList[j].unlockName == "UpperCruster")
				{
					myUnlockList.RemoveAt(j);
					break;
				}
			}
			for (int k = 0; k < myUnlockList.Count; k++)
			{
				if (myUnlockList[k].unlockName == "Guard2")
				{
					myUnlockList.RemoveAt(k);
					break;
				}
			}
		}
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
			return;
		}
		if (unlockType == "Trait")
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
			return;
		}
		if (unlockType == "Ability")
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
			using (List<Unlock>.Enumerator enumerator = myUnlockList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Unlock unlock17 = enumerator.Current;
					this.listUnlocksAbilities.Add(unlock17);
				}
				return;
			}
		}
		if (unlockType == "Agent")
		{
			foreach (Unlock unlock18 in list)
			{
				this.listUnlocksBigQuests.Add(unlock18);
			}
			foreach (Unlock unlock19 in list2)
			{
				this.listUnlocksBigQuests.Add(unlock19);
			}
			foreach (Unlock unlock20 in list3)
			{
				this.listUnlocksBigQuests.Add(unlock20);
			}
			using (List<Unlock>.Enumerator enumerator = myUnlockList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Unlock unlock21 = enumerator.Current;
					this.listUnlocksBigQuests.Add(unlock21);
				}
				return;
			}
		}
		if (unlockType == "BigQuest")
		{
			foreach (Unlock unlock22 in list)
			{
				this.listUnlocksBigQuests.Add(unlock22);
			}
			foreach (Unlock unlock23 in list2)
			{
				this.listUnlocksBigQuests.Add(unlock23);
			}
			foreach (Unlock unlock24 in list3)
			{
				this.listUnlocksBigQuests.Add(unlock24);
			}
			foreach (Unlock unlock25 in myUnlockList)
			{
				this.listUnlocksBigQuests.Add(unlock25);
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
		this.curPublishedFileID = PublishedFileId_t.Invalid;
		if (resetting)
		{
			this.loadedCharacter = true;
		}
		else if (this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] != "" && this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] != null)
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
			this.workshopSubmitPrompt.gameObject.SetActive(false);
			this.clearCharacterPrompt.gameObject.SetActive(false);
			this.cancelPrompt.gameObject.SetActive(false);
			this.notification.gameObject.SetActive(false);
			this.deletePrompt.gameObject.SetActive(false);
			this.attributesMenu.gameObject.SetActive(false);
			this.loadMenu.gameObject.SetActive(false);
			this.traitsMenu.gameObject.SetActive(false);
			this.itemsMenu.gameObject.SetActive(false);
			this.abilitiesMenu.gameObject.SetActive(false);
			this.bigQuestsMenu.gameObject.SetActive(false);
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
			this.workshopSubmitPrompt.gameObject.SetActive(false);
			this.clearCharacterPrompt.gameObject.SetActive(false);
			this.cancelPrompt.gameObject.SetActive(false);
			this.notification.gameObject.SetActive(false);
			this.deletePrompt.gameObject.SetActive(false);
			this.attributesMenu.gameObject.SetActive(false);
			this.loadMenu.gameObject.SetActive(false);
			this.traitsMenu.gameObject.SetActive(false);
			this.itemsMenu.gameObject.SetActive(false);
			this.abilitiesMenu.gameObject.SetActive(false);
			this.bigQuestsMenu.gameObject.SetActive(false);
			this.nameChosen = "";
			this.descriptionChosen = "";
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
			this.abilityChosen = "";
			this.bigQuestChosen = "";
			this.characterNameField.text = this.nameChosen;
			this.descriptionField.text = this.descriptionChosen;
			this.enduranceTextAmount.text = (this.endurance + 1).ToString() ?? "";
			this.strengthTextAmount.text = (this.strength + 1).ToString() ?? "";
			this.accuracyTextAmount.text = (this.accuracy + 1).ToString() ?? "";
			this.speedTextAmount.text = (this.speed + 1).ToString() ?? "";
			this.dummyAgent = GameObject.Find("DummyAgent").GetComponent<Agent>();
			this.ShowSlotAgent();
			foreach (ButtonData buttonData in this.buttonsDataTraits)
			{
				buttonData.scrollingHighlighted = false;
				buttonData.scrollingHighlighted2 = false;
				buttonData.scrollingHighlighted3 = false;
				buttonData.highlightedSprite = this.solidObjectButton;
				buttonData.interactable = true;
			}
			foreach (ButtonData buttonData2 in this.buttonsDataItems)
			{
				buttonData2.scrollingHighlighted = false;
				buttonData2.scrollingHighlighted2 = false;
				buttonData2.scrollingHighlighted3 = false;
				buttonData2.highlightedSprite = this.solidObjectButton;
				buttonData2.interactable = true;
			}
			foreach (ButtonData buttonData3 in this.buttonsDataAbilities)
			{
				buttonData3.scrollingHighlighted = false;
				buttonData3.scrollingHighlighted2 = false;
				buttonData3.scrollingHighlighted3 = false;
				buttonData3.highlightedSprite = this.solidObjectButton;
				buttonData3.interactable = true;
			}
			foreach (ButtonData buttonData4 in this.buttonsDataBigQuests)
			{
				buttonData4.scrollingHighlighted = false;
				buttonData4.scrollingHighlighted2 = false;
				buttonData4.scrollingHighlighted3 = false;
				buttonData4.highlightedSprite = this.solidObjectButton;
				buttonData4.interactable = true;
			}
			this.CreatePointTallyText();
			this.loadedCharacter = true;
		}
		if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "BigQuest")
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
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 1429762865U)
				{
					if (num != 822184863U)
					{
						if (num != 1410078509U)
						{
							if (num == 1429762865U)
							{
								if (text == "BigQuest")
								{
									this.agent.mainGUI.curSelected = this.curSelectedBigQuests;
								}
							}
						}
						else if (text == "Abilities")
						{
							this.agent.mainGUI.curSelected = this.curSelectedAbilities;
						}
					}
					else if (text == "Appearance")
					{
						this.agent.mainGUI.curSelected = this.curSelectedAppearance;
					}
				}
				else if (num <= 3430864052U)
				{
					if (num != 2176831917U)
					{
						if (num == 3430864052U)
						{
							if (text == "Attributes")
							{
								this.agent.mainGUI.curSelected = this.curSelectedAttributes;
							}
						}
					}
					else if (text == "BasicDetails")
					{
						this.agent.mainGUI.curSelected = this.curSelectedBasicDetails;
					}
				}
				else if (num != 3505326888U)
				{
					if (num == 3761649711U)
					{
						if (text == "Items")
						{
							this.agent.mainGUI.curSelected = this.curSelectedItems;
						}
					}
				}
				else if (text == "Traits")
				{
					this.agent.mainGUI.curSelected = this.curSelectedTraits;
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
		this.enduranceTextAmount.text = (this.endurance + 1).ToString() ?? "";
		this.speedTextAmount.text = (this.speed + 1).ToString() ?? "";
		this.strengthTextAmount.text = (this.strength + 1).ToString() ?? "";
		this.accuracyTextAmount.text = (this.accuracy + 1).ToString() ?? "";
		this.basicDetails.Find("CharacterName").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("CharacterName", "Interface");
		this.basicDetails.Find("CharacterDescription").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("CharacterDescription", "Interface");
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
		this.detailsTextBigQuests.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
		this.detailsTextBigQuests.GetComponent<RectTransform>().localPosition = new Vector2(0f, -8f);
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
		if (this.gc.dcContent)
		{
			this.numButtonsBigQuests = (float)(Unlock.agentCount - 3);
		}
		else
		{
			this.numButtonsBigQuests = (float)(Unlock.agentCount - 2);
		}
		this.listUnlocksBigQuests.Clear();
		this.SortUnlocks(this.gc.sessionDataBig.agentUnlocks, "BigQuest");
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
		if (this.numButtonsBigQuests <= this.numButtonsOnScreen)
		{
			this.scrollBarBigQuests.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarBigQuests.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData5 in this.buttonsDataTraits)
		{
			buttonData5.isActive = false;
			buttonData5.scrollingHighlighted = false;
			buttonData5.scrollingHighlighted2 = false;
			buttonData5.scrollingHighlighted3 = false;
			buttonData5.highlightedSprite = this.solidObjectButton;
			buttonData5.interactable = true;
		}
		this.buttonsDataTraits.Clear();
		this.detailsTitleTraits.text = "";
		this.detailsTextTraits.text = "";
		this.detailsImageTraits.gameObject.SetActive(false);
		this.totalSizeTraits = (this.numButtonsTraits + 1f) * this.yOffset;
		RectTransform component = this.contentTraits.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, this.totalSizeTraits);
		foreach (ButtonData buttonData6 in this.buttonsDataItems)
		{
			buttonData6.isActive = false;
			buttonData6.scrollingHighlighted = false;
			buttonData6.scrollingHighlighted2 = false;
			buttonData6.scrollingHighlighted3 = false;
			buttonData6.highlightedSprite = this.solidObjectButton;
			buttonData6.interactable = true;
		}
		this.buttonsDataItems.Clear();
		this.detailsTitleItems.text = "";
		this.detailsTextItems.text = "";
		this.detailsImageItems.gameObject.SetActive(false);
		this.totalSizeItems = (this.numButtonsItems + 1f) * this.yOffset;
		RectTransform component2 = this.contentItems.GetComponent<RectTransform>();
		component2.sizeDelta = new Vector2(component2.rect.width, this.totalSizeItems);
		foreach (ButtonData buttonData7 in this.buttonsDataAbilities)
		{
			buttonData7.isActive = false;
			buttonData7.scrollingHighlighted = false;
			buttonData7.scrollingHighlighted2 = false;
			buttonData7.scrollingHighlighted3 = false;
			buttonData7.highlightedSprite = this.solidObjectButton;
			buttonData7.interactable = true;
		}
		this.buttonsDataAbilities.Clear();
		this.detailsTitleAbilities.text = "";
		this.detailsTextAbilities.text = "";
		this.detailsImageAbilities.gameObject.SetActive(false);
		this.totalSizeAbilities = this.numButtonsAbilities * this.yOffset;
		RectTransform component3 = this.contentAbilities.GetComponent<RectTransform>();
		component3.sizeDelta = new Vector2(component3.rect.width, this.totalSizeAbilities);
		foreach (ButtonData buttonData8 in this.buttonsDataBigQuests)
		{
			buttonData8.isActive = false;
			buttonData8.scrollingHighlighted = false;
			buttonData8.scrollingHighlighted2 = false;
			buttonData8.scrollingHighlighted3 = false;
			buttonData8.highlightedSprite = this.solidObjectButton;
			buttonData8.interactable = true;
		}
		this.buttonsDataBigQuests.Clear();
		this.detailsTitleBigQuests.text = "";
		this.detailsTextBigQuests.text = "";
		this.detailsImageBigQuests.gameObject.SetActive(false);
		this.totalSizeBigQuests = this.numButtonsBigQuests * this.yOffset;
		RectTransform component4 = this.contentBigQuests.GetComponent<RectTransform>();
		component4.sizeDelta = new Vector2(component4.rect.width, this.totalSizeBigQuests);
		this.detailsTitleLoad.text = "";
		this.detailsTextLoad.text = "";
		this.detailsImageLoad.gameObject.SetActive(false);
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
		float num2 = -(this.yOffset / 2f);
		RectTransform component5 = this.contentLoad.GetComponent<RectTransform>();
		component5.sizeDelta = new Vector2(component5.rect.width, this.totalSizeLoad);
		base.StartCoroutine(this.MakeButtonsVisible());
		int num3 = 0;
		while ((float)num3 < this.numButtonsTraits + 1f)
		{
			ButtonData buttonData9 = new ButtonData();
			buttonData9.isActive = true;
			buttonData9.mainGUI = this.agent.mainGUI;
			buttonData9.worldSpaceGUI = this.agent.worldSpaceGUI;
			buttonData9.characterCreation = this;
			buttonData9.resizeTextForBestFit = true;
			buttonData9.scrollingButtonNum = num3;
			buttonData9.agent = this.agent;
			buttonData9.scrollingButtonUnlock = null;
			buttonData9.scrollingButtonItem = null;
			buttonData9.scrollingButtonTrait = null;
			buttonData9.scrollingButtonAgentName = "";
			buttonData9.scrollingButtonLevelFeeling = "";
			buttonData9.canvasGroupAlpha = 1;
			buttonData9.menuType = "Traits";
			this.buttonsDataTraits.Add(buttonData9);
			num2 -= this.yOffset;
			this.SetupTraits(buttonData9, this.listUnlocksTraits[num3]);
			num3++;
		}
		num2 = -(this.yOffset / 2f);
		int num4 = 0;
		while ((float)num4 < this.numButtonsItems + 1f)
		{
			ButtonData buttonData10 = new ButtonData();
			buttonData10.isActive = true;
			buttonData10.mainGUI = this.agent.mainGUI;
			buttonData10.worldSpaceGUI = this.agent.worldSpaceGUI;
			buttonData10.characterCreation = this;
			buttonData10.resizeTextForBestFit = true;
			buttonData10.scrollingButtonNum = num4;
			buttonData10.agent = this.agent;
			buttonData10.scrollingButtonUnlock = null;
			buttonData10.scrollingButtonItem = null;
			buttonData10.scrollingButtonTrait = null;
			buttonData10.scrollingButtonAgentName = "";
			buttonData10.scrollingButtonLevelFeeling = "";
			buttonData10.canvasGroupAlpha = 1;
			buttonData10.menuType = "Items";
			this.buttonsDataItems.Add(buttonData10);
			num2 -= this.yOffset;
			this.SetupItems(buttonData10, this.listUnlocksItems[num4]);
			num4++;
		}
		num2 = -(this.yOffset / 2f);
		int num5 = 0;
		while ((float)num5 < this.numButtonsAbilities)
		{
			ButtonData buttonData11 = new ButtonData();
			buttonData11.isActive = true;
			buttonData11.mainGUI = this.agent.mainGUI;
			buttonData11.worldSpaceGUI = this.agent.worldSpaceGUI;
			buttonData11.characterCreation = this;
			buttonData11.resizeTextForBestFit = true;
			buttonData11.scrollingButtonNum = num5;
			buttonData11.agent = this.agent;
			buttonData11.scrollingButtonUnlock = null;
			buttonData11.scrollingButtonItem = null;
			buttonData11.scrollingButtonTrait = null;
			buttonData11.scrollingButtonAgentName = "";
			buttonData11.scrollingButtonLevelFeeling = "";
			buttonData11.canvasGroupAlpha = 1;
			buttonData11.menuType = "Abilities";
			this.buttonsDataAbilities.Add(buttonData11);
			num2 -= this.yOffset;
			this.SetupAbilities(buttonData11, this.listUnlocksAbilities[num5]);
			num5++;
		}
		num2 = -(this.yOffset / 2f);
		int num6 = 0;
		while ((float)num6 < this.numButtonsBigQuests)
		{
			ButtonData buttonData12 = new ButtonData();
			buttonData12.isActive = true;
			buttonData12.mainGUI = this.agent.mainGUI;
			buttonData12.worldSpaceGUI = this.agent.worldSpaceGUI;
			buttonData12.characterCreation = this;
			buttonData12.resizeTextForBestFit = true;
			buttonData12.scrollingButtonNum = num6;
			buttonData12.agent = this.agent;
			buttonData12.scrollingButtonUnlock = null;
			buttonData12.scrollingButtonItem = null;
			buttonData12.scrollingButtonTrait = null;
			buttonData12.scrollingButtonAgentName = "";
			buttonData12.scrollingButtonLevelFeeling = "";
			buttonData12.canvasGroupAlpha = 1;
			buttonData12.menuType = "BigQuest";
			this.buttonsDataBigQuests.Add(buttonData12);
			num2 -= this.yOffset;
			this.SetupBigQuests(buttonData12, this.listUnlocksBigQuests[num6]);
			num6++;
		}
		if (this.needSave)
		{
			this.gc.unlocks.SaveUnlockData(true);
		}
		this.scrollBarLoad.value = 1f;
		foreach (ButtonData buttonData13 in this.buttonsDataTraits)
		{
			buttonData13.canvasGroupAlpha = 1;
		}
		foreach (ButtonData buttonData14 in this.buttonsDataItems)
		{
			buttonData14.canvasGroupAlpha = 1;
		}
		foreach (ButtonData buttonData15 in this.buttonsDataAbilities)
		{
			buttonData15.canvasGroupAlpha = 1;
		}
		foreach (ButtonData buttonData16 in this.buttonsDataBigQuests)
		{
			buttonData16.canvasGroupAlpha = 1;
		}
		try
		{
			this.refreshing = true;
			bool flag = false;
			if (!this.justPressedSortBy)
			{
				flag = true;
			}
			if (flag)
			{
				this.traitsMenu.gameObject.SetActive(true);
			}
			if (this.justPressedSortBy)
			{
				this.scrollerControllerTraits.myScroller.RefreshActiveCellViews();
			}
			else
			{
				this.scrollerControllerTraits.RefreshMenuData(true);
			}
			if (this.usingEfficientScroller && (!this.justPressedSortBy || !(this.selectedSpace != "Traits")))
			{
				this.scrollBarTraits.value = 1f;
				if (this.agent.controllerType == "Gamepad" && this.buttonsDataTraits.Count > 0)
				{
					this.agent.mainGUI.curSelected = this.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
					this.agent.mainGUI.curSelectedChild = 0;
				}
			}
			if (flag)
			{
				this.traitsMenu.gameObject.SetActive(false);
			}
			if (flag)
			{
				this.itemsMenu.gameObject.SetActive(true);
			}
			if (this.justPressedSortBy)
			{
				this.scrollerControllerItems.myScroller.RefreshActiveCellViews();
			}
			else
			{
				this.scrollerControllerItems.RefreshMenuData(true);
			}
			if (this.usingEfficientScroller && (!this.justPressedSortBy || !(this.selectedSpace != "Items")))
			{
				this.scrollBarItems.value = 1f;
				if (this.agent.controllerType == "Gamepad" && this.buttonsDataItems.Count > 0)
				{
					this.agent.mainGUI.curSelected = this.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
					this.agent.mainGUI.curSelectedChild = 0;
				}
			}
			if (flag)
			{
				this.itemsMenu.gameObject.SetActive(false);
			}
			if (flag)
			{
				this.abilitiesMenu.gameObject.SetActive(true);
			}
			if (this.justPressedSortBy)
			{
				this.scrollerControllerAbilities.myScroller.RefreshActiveCellViews();
			}
			else
			{
				this.scrollerControllerAbilities.RefreshMenuData(true);
			}
			if (this.usingEfficientScroller && (!this.justPressedSortBy || !(this.selectedSpace != "Abilities")))
			{
				this.scrollBarAbilities.value = 1f;
				if (this.agent.controllerType == "Gamepad" && this.buttonsDataAbilities.Count > 0)
				{
					this.agent.mainGUI.curSelected = this.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
					this.agent.mainGUI.curSelectedChild = 0;
				}
			}
			if (flag)
			{
				this.abilitiesMenu.gameObject.SetActive(false);
			}
			if (flag)
			{
				this.bigQuestsMenu.gameObject.SetActive(true);
			}
			if (this.justPressedSortBy)
			{
				this.scrollerControllerBigQuests.myScroller.RefreshActiveCellViews();
			}
			else
			{
				this.scrollerControllerBigQuests.RefreshMenuData(true);
			}
			if (this.usingEfficientScroller && (!this.justPressedSortBy || !(this.selectedSpace != "BigQuest")))
			{
				this.scrollBarBigQuests.value = 1f;
				if (this.agent.controllerType == "Gamepad" && this.buttonsDataBigQuests.Count > 0)
				{
					this.agent.mainGUI.curSelected = this.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
					this.agent.mainGUI.curSelectedChild = 0;
				}
			}
			if (flag)
			{
				this.bigQuestsMenu.gameObject.SetActive(false);
			}
		}
		catch
		{
		}
	}

	public IEnumerator MakeButtonsVisible()
	{
		yield return null;
		foreach (ButtonData buttonData in this.buttonsDataTraits)
		{
			buttonData.canvasGroupAlpha = 1;
		}
		foreach (ButtonData buttonData2 in this.buttonsDataItems)
		{
			buttonData2.canvasGroupAlpha = 1;
		}
		foreach (ButtonData buttonData3 in this.buttonsDataAbilities)
		{
			buttonData3.canvasGroupAlpha = 1;
		}
		foreach (ButtonData buttonData4 in this.buttonsDataBigQuests)
		{
			buttonData4.canvasGroupAlpha = 1;
		}
		if (this.usingEfficientScroller)
		{
			if (this.agent.controllerType != "Keyboard")
			{
				this.curSelectedBasicDetails = this.characterName.GetComponent<Selectable>();
				this.curSelectedAppearance = this.bodyTypeButton.GetComponent<Selectable>();
				this.curSelectedAttributes = this.enduranceButton.GetComponent<Selectable>();
				int startCellViewIndex = this.scrollerControllerTraits.myScroller.StartCellViewIndex;
				int startCellViewIndex2 = this.scrollerControllerItems.myScroller.StartCellViewIndex;
				int startCellViewIndex3 = this.scrollerControllerAbilities.myScroller.StartCellViewIndex;
				int startCellViewIndex4 = this.scrollerControllerBigQuests.myScroller.StartCellViewIndex;
				if (!this.justPressedSortBy || !(this.selectedSpace != "Traits"))
				{
					this.scrollBarTraits.value = 1f;
					this.curSelectedTraits = this.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(startCellViewIndex).GetComponent<Selectable>();
				}
				if (!this.justPressedSortBy || !(this.selectedSpace != "Items"))
				{
					this.scrollBarItems.value = 1f;
					this.curSelectedItems = this.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(startCellViewIndex2).GetComponent<Selectable>();
				}
				if (!this.justPressedSortBy || !(this.selectedSpace != "Abilities"))
				{
					this.scrollBarAbilities.value = 1f;
					this.curSelectedAbilities = this.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(startCellViewIndex3).GetComponent<Selectable>();
				}
				if (!this.justPressedSortBy || !(this.selectedSpace != "BigQuest"))
				{
					this.scrollBarBigQuests.value = 1f;
					this.curSelectedBigQuests = this.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(startCellViewIndex4).GetComponent<Selectable>();
				}
			}
			this.openedAlready = true;
		}
		if (this.agent.controllerType == "Gamepad" && this.usingEfficientScroller)
		{
			string text = this.selectedSpace;
			if (text != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 1756340745U)
				{
					if (num <= 1410078509U)
					{
						if (num != 822184863U)
						{
							if (num == 1410078509U)
							{
								if (text == "Abilities")
								{
									this.agent.mainGUI.curSelected = this.curSelectedAbilities;
								}
							}
						}
						else if (!(text == "Appearance"))
						{
						}
					}
					else if (num != 1429762865U)
					{
						if (num == 1756340745U)
						{
							if (!(text == "Load"))
							{
							}
						}
					}
					else if (text == "BigQuest")
					{
						this.agent.mainGUI.curSelected = this.curSelectedBigQuests;
					}
				}
				else if (num <= 3430864052U)
				{
					if (num != 2176831917U)
					{
						if (num == 3430864052U)
						{
							if (!(text == "Attributes"))
							{
							}
						}
					}
					else if (!(text == "BasicDetails"))
					{
					}
				}
				else if (num != 3505326888U)
				{
					if (num == 3761649711U)
					{
						if (text == "Items")
						{
							this.agent.mainGUI.curSelected = this.curSelectedItems;
						}
					}
				}
				else if (text == "Traits")
				{
					this.agent.mainGUI.curSelected = this.curSelectedTraits;
				}
			}
			this.agent.mainGUI.curSelectedChild = 0;
		}
		this.refreshing = false;
		this.justPressedSortBy = false;
		yield break;
	}

	public IEnumerator MakeButtonsVisible2()
	{
		yield return null;
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			buttonData.canvasGroupAlpha = 1;
		}
		int startCellViewIndex = this.scrollerControllerLoad.myScroller.StartCellViewIndex;
		this.scrollBarLoad.value = 1f;
		try
		{
			if (this.agent.controllerType == "Gamepad" && this.buttonsDataLoad.Count > 0)
			{
				this.agent.mainGUI.curSelected = this.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(startCellViewIndex).GetComponent<Selectable>();
			}
		}
		catch
		{
		}
		this.agent.mainGUI.curSelectedChild = 0;
		this.refreshing = false;
		yield break;
	}

	public void SetupItems(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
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
			myButtonData.buttonText = "?????";
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (!myUnlock.unlocked && !flag3)
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (this.HasUnlock("Items", myButtonData.scrollingButtonType))
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myUnlock.unlockName;
			invItem.SetupDetails(false);
			if (myUnlock.unlockName == "ClearAllItems")
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			}
			else if (invItem.rewardCount != 1 && !invItem.isArmor && !invItem.isArmorHead && invItem.itemType != "WeaponMelee")
			{
				myButtonData.buttonText = string.Concat(new string[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem.rewardCount.ToString(),
					") | <color=orange>",
					myUnlock.cost3.ToString(),
					"</color>"
				});
			}
			else
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " | <color=orange>" + myUnlock.cost3.ToString() + "</color>";
			}
			myButtonData.scrollingHighlighted = true;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButtonSelected;
		}
		else
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = myUnlock.unlockName;
			invItem2.SetupDetails(false);
			if (myUnlock.unlockName == "ClearAllItems")
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item");
			}
			else if (invItem2.rewardCount != 1 && !invItem2.isArmor && !invItem2.isArmorHead && invItem2.itemType != "WeaponMelee")
			{
				myButtonData.buttonText = string.Concat(new string[]
				{
					this.gc.nameDB.GetName(myUnlock.unlockName, "Item"),
					" (",
					invItem2.rewardCount.ToString(),
					") | <color=orange>",
					myUnlock.cost3.ToString(),
					"</color>"
				});
			}
			else
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " | <color=orange>" + myUnlock.cost3.ToString() + "</color>";
			}
			myButtonData.scrollingHighlighted = false;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupTraits(ButtonData myButtonData, Unlock myUnlock)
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
			myButtonData.buttonText = "?????";
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (!myUnlock.unlocked && !flag2)
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (this.HasUnlock("Traits", myButtonData.scrollingButtonType))
		{
			if (myUnlock.unlockName == "ClearAllTraits")
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			}
			else if (myUnlock.cost3 < 0)
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " | <color=lime>" + myUnlock.cost3.ToString() + "</color>";
			}
			else
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " | <color=orange>" + myUnlock.cost3.ToString() + "</color>";
			}
			myButtonData.scrollingHighlighted = true;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButtonSelected;
		}
		else
		{
			if (myUnlock.unlockName == "ClearAllTraits")
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect");
			}
			else if (myUnlock.cost3 < 0)
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " | <color=lime>" + myUnlock.cost3.ToString() + "</color>";
			}
			else
			{
				myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "StatusEffect") + " | <color=orange>" + myUnlock.cost3.ToString() + "</color>";
			}
			myButtonData.scrollingHighlighted = false;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupAbilities(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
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
			myButtonData.buttonText = "?????";
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (this.abilityChosen == myButtonData.scrollingButtonType)
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " | <color=orange>" + myUnlock.cost3.ToString() + "</color>";
			myButtonData.scrollingHighlighted = true;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButtonSelected;
		}
		else
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Item") + " | <color=orange>" + myUnlock.cost3.ToString() + "</color>";
			myButtonData.scrollingHighlighted = false;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void SetupBigQuests(ButtonData myButtonData, Unlock myUnlock)
	{
		myButtonData.scrollingButtonType = myUnlock.unlockName;
		bool flag = true;
		if (!this.gc.unlocks.IsUnlocked(myUnlock.unlockName, "Agent"))
		{
			flag = false;
		}
		if (flag)
		{
			myUnlock.nowAvailable = true;
		}
		if (!flag)
		{
			myButtonData.buttonText = "?????";
			myButtonData.scrollingHighlighted3 = true;
			myButtonData.highlightedSprite = this.solidObjectButtonRed;
			myButtonData.interactable = true;
		}
		else if (this.bigQuestChosen == myButtonData.scrollingButtonType)
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Agent");
			myButtonData.scrollingHighlighted = true;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButtonSelected;
		}
		else
		{
			myButtonData.buttonText = this.gc.nameDB.GetName(myUnlock.unlockName, "Agent");
			myButtonData.scrollingHighlighted = false;
			myButtonData.scrollingHighlighted2 = false;
			myButtonData.scrollingHighlighted3 = false;
			myButtonData.highlightedSprite = this.solidObjectButton;
			myButtonData.interactable = true;
		}
		myButtonData.scrollingButtonUnlock = myUnlock;
	}

	public void CloseFromCancelPrompt()
	{
		this.showingCharacterCreation = false;
		foreach (object obj in this.cancelPrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.CloseCharacterCreation();
	}

	public void CloseCharacterCreation()
	{
		this.agent.mainGUI.curSelectedChild = 0;
		this.curSelectedChildAbilities = 0;
		this.curSelectedChildTraits = 0;
		this.curSelectedChildItems = 0;
		this.curSelectedChildBigQuests = 0;
		if (this.usingEfficientScroller)
		{
			this.scrollerControllerTraits.RefreshMenuData(true);
			this.scrollerControllerItems.RefreshMenuData(true);
			this.scrollerControllerAbilities.RefreshMenuData(true);
			this.scrollerControllerBigQuests.RefreshMenuData(true);
			this.scrollBarTraits.value = 1f;
			this.scrollBarItems.value = 1f;
			this.scrollBarAbilities.value = 1f;
			this.scrollBarBigQuests.value = 1f;
		}
		foreach (object obj in this.basicDetails.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		foreach (object obj2 in this.appearance.transform)
		{
			Transform transform2 = (Transform)obj2;
			if (transform2.GetComponent<MenuButtonHelper>())
			{
				transform2.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		foreach (object obj3 in this.attributesMenu.transform)
		{
			Transform transform3 = (Transform)obj3;
			if (transform3.GetComponent<MenuButtonHelper>())
			{
				transform3.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		this.basicDetails.gameObject.SetActive(false);
		this.appearance.gameObject.SetActive(false);
		this.savePrompt.gameObject.SetActive(false);
		this.workshopSubmitPrompt.gameObject.SetActive(false);
		this.clearCharacterPrompt.gameObject.SetActive(false);
		this.cancelPrompt.gameObject.SetActive(false);
		this.notification.gameObject.SetActive(false);
		this.deletePrompt.gameObject.SetActive(false);
		this.attributesMenu.gameObject.SetActive(false);
		this.loadMenu.gameObject.SetActive(false);
		this.traitsMenu.gameObject.SetActive(false);
		this.itemsMenu.gameObject.SetActive(false);
		this.abilitiesMenu.gameObject.SetActive(false);
		this.bigQuestsMenu.gameObject.SetActive(false);
		this.cancelPrompt.gameObject.SetActive(false);
		this.gc.mainGUI.characterSelectScript.StartCoroutine(this.JustClosedYield());
		this.selectedSpace = "";
		this.gc.mainGUI.HideCharacterCreation();
		this.gc.mainGUI.StartCoroutine(this.SetPreviousCurSelectedChars());
	}

	public void CloseAll()
	{
		if (this.selectedSpace == "CancelPrompt")
		{
			this.gc.mainGUI.characterCreationScript.CloseCancelPrompt();
		}
		if (this.selectedSpace == "SavePrompt")
		{
			this.gc.mainGUI.characterCreationScript.CloseSavePrompt();
		}
		if (this.selectedSpace == "WorkshopSubmitPrompt")
		{
			this.gc.mainGUI.characterCreationScript.CloseWorkshopSubmitPrompt();
		}
		if (this.selectedSpace == "ClearCharacterPrompt")
		{
			this.gc.mainGUI.characterCreationScript.CloseClearCharacterPrompt();
		}
		if (this.selectedSpace == "DeletePrompt")
		{
			this.gc.mainGUI.characterCreationScript.CloseDeletePrompt();
		}
		if (this.selectedSpace == "Notification")
		{
			this.gc.mainGUI.characterCreationScript.CloseNotification();
		}
		if (this.selectedSpace == "Load")
		{
			this.gc.mainGUI.characterCreationScript.CloseLoad();
		}
		this.CloseFromCancelPrompt();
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
		bool flag = false;
		foreach (string text in this.removeCustomCharacters)
		{
			this.gc.mainGUI.characterSelectScript.RemoveCustomCharacter(text);
			flag = true;
		}
		if (flag)
		{
			this.gc.unlocks.SaveUnlockData(true);
		}
		this.removeCustomCharacters.Clear();
		yield break;
	}

	public void SetInstructionText()
	{
		this.instructionTextMain.text = this.gc.nameDB.GetName("ItemsInstr", "Interface");
		this.agent.controllerType == "Keyboard";
		if (this.agent.isPlayer != 2 && this.agent.isPlayer != 3)
		{
			int isPlayer = this.agent.isPlayer;
		}
		this.instructionTextImage2.sprite = this.gc.playerControl.buttonA;
		this.instructionTextImage3.sprite = this.gc.playerControl.buttonRT;
		this.instructionTextImage4.sprite = this.gc.playerControl.buttonLT;
		if (this.agent.controllerTypeSpecific == "Keyboard")
		{
			this.instructionText1.text = "";
			this.instructionText2.text = "";
			this.instructionText3.text = "";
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
			return;
		}
		this.instructionText1.text = "";
		Vector2 sizeDelta = this.instructionText1.rectTransform.sizeDelta;
		Vector2 sizeDelta2 = this.instructionText2.rectTransform.sizeDelta;
		Vector2 sizeDelta3 = this.instructionText3.rectTransform.sizeDelta;
		Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
		Vector3 localPosition2 = this.instructionText2.rectTransform.localPosition;
		Vector3 localPosition3 = this.instructionText3.rectTransform.localPosition;
		this.instructionText1.rectTransform.sizeDelta = new Vector3(390f, sizeDelta.y);
		this.instructionText2.rectTransform.sizeDelta = new Vector3(390f, sizeDelta2.y);
		this.instructionText3.rectTransform.sizeDelta = new Vector3(390f, sizeDelta3.y);
		this.instructionText1.rectTransform.localPosition = new Vector3(310f, localPosition.y, localPosition.z);
		this.instructionText2.rectTransform.localPosition = new Vector3(310f, localPosition2.y, localPosition2.z);
		this.instructionText3.rectTransform.localPosition = new Vector3(310f, localPosition3.y, localPosition3.z);
		this.instructionTextImage1.gameObject.SetActive(false);
		this.instructionTextImage2.gameObject.SetActive(false);
		if (this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "Abilities" || this.selectedSpace == "BigQuest")
		{
			this.instructionText2.text = this.gc.nameDB.GetName("ScrollingInstr4", "Interface");
			this.instructionText3.text = this.gc.nameDB.GetName("ScrollingInstr5", "Interface");
			this.instructionTextImage2.gameObject.SetActive(true);
			this.instructionTextImage3.gameObject.SetActive(true);
			this.instructionTextImage4.gameObject.SetActive(true);
		}
		else
		{
			this.instructionText2.text = "";
			this.instructionText3.text = "";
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

	public void PushedButton(ButtonHelper myButton)
	{
		if (this.selectedSpace == "Load")
		{
			ButtonData buttonData = this.buttonsDataLoad[myButton.scrollingButtonNum];
			if (this.deleteMode)
			{
				this.OpenDeletePrompt(myButton.scrollingButtonType);
			}
			else
			{
				this.DoLoad(myButton.scrollingButtonType);
			}
			try
			{
				myButton.RefreshContent(buttonData);
			}
			catch
			{
			}
			return;
		}
		if (myButton.scrollingButtonUnlock.unlockType == "Item")
		{
			ButtonData buttonData2 = this.buttonsDataItems[myButton.scrollingButtonNum];
			if (myButton.scrollingButtonType == "ClearAllItems")
			{
				foreach (ButtonData buttonData3 in this.buttonsDataItems)
				{
					if (buttonData3.scrollingHighlighted)
					{
						buttonData3.scrollingHighlighted = false;
						buttonData3.highlightedSprite = this.solidObjectButton;
						this.RemoveFromList("Items", buttonData3.scrollingButtonType);
					}
				}
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
			}
			else if (!myButton.scrollingButtonUnlock.unlocked)
			{
				this.gc.audioHandler.PlayMust(this.agent, "CantDo");
			}
			else if (!myButton.scrollingHighlighted)
			{
				this.DoCancellations(myButton);
				myButton.scrollingHighlighted = true;
				SpriteState spriteState = default(SpriteState);
				spriteState.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState;
				this.AddToList("Items", myButton.scrollingButtonType);
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
				buttonData2.scrollingHighlighted = true;
				buttonData2.highlightedSprite = this.solidObjectButtonSelected;
			}
			else
			{
				myButton.scrollingHighlighted = false;
				SpriteState spriteState2 = default(SpriteState);
				spriteState2.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState2;
				this.RemoveFromList("Items", myButton.scrollingButtonType);
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
				buttonData2.scrollingHighlighted = false;
				buttonData2.highlightedSprite = this.solidObjectButton;
			}
			this.scrollerControllerItems.myScroller.RefreshActiveCellViews();
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
		{
			ButtonData buttonData4 = this.buttonsDataTraits[myButton.scrollingButtonNum];
			if (myButton.scrollingButtonType == "ClearAllTraits")
			{
				foreach (ButtonData buttonData5 in this.buttonsDataTraits)
				{
					if (buttonData5.scrollingHighlighted)
					{
						buttonData5.scrollingHighlighted = false;
						buttonData5.highlightedSprite = this.solidObjectButton;
						this.RemoveFromList("Traits", buttonData5.scrollingButtonType);
					}
				}
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
			}
			else
			{
				Unlock scrollingButtonUnlock = myButton.scrollingButtonUnlock;
				bool flag = false;
				foreach (string text in scrollingButtonUnlock.prerequisites)
				{
					if (this.gc.unlocks.IsUnlocked(text, "Agent"))
					{
						flag = true;
					}
				}
				if (!scrollingButtonUnlock.unlocked && !flag)
				{
					this.gc.audioHandler.PlayMust(this.agent, "CantDo");
				}
				else if (!myButton.scrollingHighlighted)
				{
					this.DoCancellations(myButton);
					myButton.scrollingHighlighted = true;
					SpriteState spriteState3 = default(SpriteState);
					spriteState3.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState3;
					this.AddToList("Traits", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
					buttonData4.scrollingHighlighted = true;
					buttonData4.highlightedSprite = this.solidObjectButtonSelected;
				}
				else
				{
					myButton.scrollingHighlighted = false;
					SpriteState spriteState4 = default(SpriteState);
					spriteState4.highlightedSprite = myButton.solidObjectButton;
					myButton.button.spriteState = spriteState4;
					this.RemoveFromList("Traits", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ClickButtonMenu");
					buttonData4.scrollingHighlighted = false;
					buttonData4.highlightedSprite = this.solidObjectButton;
				}
			}
			this.scrollerControllerTraits.myScroller.RefreshActiveCellViews();
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
		{
			ButtonData buttonData6 = this.buttonsDataAbilities[myButton.scrollingButtonNum];
			Unlock scrollingButtonUnlock2 = myButton.scrollingButtonUnlock;
			if (!myButton.button.interactable || myButton.myText.text.Contains("??"))
			{
				this.gc.audioHandler.PlayMust(this.agent, "CantDo");
			}
			else if (!myButton.scrollingHighlighted)
			{
				this.DoCancellations(myButton);
				foreach (ButtonData buttonData7 in this.buttonsDataAbilities)
				{
					buttonData7.scrollingHighlighted = false;
					buttonData7.highlightedSprite = this.solidObjectButton;
				}
				myButton.scrollingHighlighted = true;
				SpriteState spriteState5 = default(SpriteState);
				spriteState5.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState5;
				this.abilityChosen = myButton.scrollingButtonType;
				buttonData6.scrollingHighlighted = true;
				buttonData6.highlightedSprite = this.solidObjectButtonSelected;
				this.gc.audioHandler.PlayMust(this.agent, "ClickButtonMenu");
			}
			else
			{
				myButton.scrollingHighlighted = false;
				SpriteState spriteState6 = default(SpriteState);
				spriteState6.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState6;
				this.abilityChosen = "";
				this.gc.audioHandler.PlayMust(this.agent, "ClickButtonMenu");
				buttonData6.scrollingHighlighted = false;
				buttonData6.highlightedSprite = this.solidObjectButton;
				try
				{
					myButton.RefreshContent(buttonData6);
				}
				catch
				{
				}
			}
			this.scrollerControllerAbilities.myScroller.RefreshActiveCellViews();
		}
		else if (myButton.menuType == "BigQuest")
		{
			ButtonData buttonData8 = this.buttonsDataBigQuests[myButton.scrollingButtonNum];
			Unlock scrollingButtonUnlock3 = myButton.scrollingButtonUnlock;
			if (!myButton.button.interactable || myButton.myText.text.Contains("??"))
			{
				this.gc.audioHandler.PlayMust(this.agent, "CantDo");
			}
			else if (!myButton.scrollingHighlighted)
			{
				this.DoCancellations(myButton);
				foreach (ButtonData buttonData9 in this.buttonsDataBigQuests)
				{
					buttonData9.scrollingHighlighted = false;
					buttonData9.highlightedSprite = this.solidObjectButton;
				}
				myButton.scrollingHighlighted = true;
				SpriteState spriteState7 = default(SpriteState);
				spriteState7.highlightedSprite = myButton.solidObjectButtonSelected;
				myButton.button.spriteState = spriteState7;
				this.bigQuestChosen = myButton.scrollingButtonType;
				buttonData8.scrollingHighlighted = true;
				buttonData8.highlightedSprite = this.solidObjectButtonSelected;
				this.gc.audioHandler.PlayMust(this.agent, "ClickButtonMenu");
			}
			else
			{
				myButton.scrollingHighlighted = false;
				SpriteState spriteState8 = default(SpriteState);
				spriteState8.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState8;
				this.bigQuestChosen = "";
				this.gc.audioHandler.PlayMust(this.agent, "ClickButtonMenu");
				buttonData8.scrollingHighlighted = false;
				buttonData8.highlightedSprite = this.solidObjectButton;
				try
				{
					myButton.RefreshContent(buttonData8);
				}
				catch
				{
				}
			}
			this.scrollerControllerBigQuests.myScroller.RefreshActiveCellViews();
		}
		this.CreatePointTallyText();
	}

	public void DoDetailsScroll(float scrollDelta)
	{
	}

	public void ShowDetails(ButtonHelper myButton)
	{
		bool flag = false;
		if (myButton.scrollingButtonUnlock != null && (myButton.scrollingButtonUnlock.unlockType == "Item" || myButton.scrollingButtonUnlock.unlockType == "Trait" || myButton.scrollingButtonUnlock.unlockType == "Ability" || myButton.menuType == "BigQuest") && (!myButton.button.interactable || myButton.myText.text.Contains("??")))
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
			else if (myButton.menuType == "BigQuest")
			{
				this.detailsTitleBigQuests.text = "?????";
				this.detailsImageBigQuests.gameObject.SetActive(false);
				this.detailsTextBigQuests.text = "<color=cyan>" + this.gc.nameDB.GetName("Prerequisites", "Unlock") + "\n</color>";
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
			if (myButton.menuType == "BigQuest" && !this.gc.unlocks.IsUnlocked(myButton.scrollingButtonUnlock.unlockName, "Agent"))
			{
				Text text10 = this.detailsTextBigQuests;
				text10.text = text10.text + this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, "Agent") + "\n";
			}
		}
		if (this.loadMenu.gameObject.activeSelf)
		{
			this.detailsTitleLoad.text = "";
			this.detailsImageItems.gameObject.SetActive(false);
			if (this.agent.controllerType == "Gamepad" && !this.refreshing)
			{
				this.scrollBarLoad.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
			}
			this.detailsTextLoad.text = "";
			if (myButton.saveCharacterData != null)
			{
				Text text11 = this.detailsTextLoad;
				text11.text = text11.text + "<color=yellow>" + myButton.saveCharacterData.characterName + "</color>";
				Text text12 = this.detailsTextLoad;
				text12.text += "\n\n";
				Text text13 = this.detailsTextLoad;
				text13.text = text13.text + "<color=yellow>- " + this.gc.nameDB.GetName("Stats", "Interface") + " - </color>\n";
				Text text14 = this.detailsTextLoad;
				text14.text = string.Concat(new string[]
				{
					text14.text,
					this.gc.nameDB.GetName("Endurance", "Interface"),
					": ",
					(myButton.saveCharacterData.endurance + 1).ToString(),
					"\n"
				});
				if (myButton.saveCharacterData.traits.Contains("Rechargeable"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Speed", "Interface"),
						": ",
						this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
						"\n"
					});
				}
				else if (myButton.saveCharacterData.traits.Contains("RollerSkates"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Speed", "Interface"),
						": ",
						this.gc.nameDB.GetName("RollerSkates", "StatusEffect"),
						"\n"
					});
				}
				else
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Speed", "Interface"),
						": ",
						(myButton.saveCharacterData.speed + 1).ToString(),
						"\n"
					});
				}
				if (myButton.saveCharacterData.traits.Contains("Rechargeable"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
						"\n"
					});
				}
				else if (myButton.saveCharacterData.traits.Contains("CantAttack"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
						"\n"
					});
				}
				else if (myButton.saveCharacterData.traits.Contains("AttacksOneDamage"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
						"\n"
					});
				}
				else
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Strength", "Interface"),
						": ",
						(myButton.saveCharacterData.strength + 1).ToString(),
						"\n"
					});
				}
				if (myButton.saveCharacterData.traits.Contains("Rechargeable"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						this.gc.nameDB.GetName("Rechargeable", "StatusEffect"),
						"\n"
					});
				}
				else if (myButton.saveCharacterData.traits.Contains("CantAttack"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						this.gc.nameDB.GetName("CantAttack", "StatusEffect"),
						"\n"
					});
				}
				else if (myButton.saveCharacterData.traits.Contains("AttacksOneDamage"))
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						this.gc.nameDB.GetName("AttacksOneDamage", "StatusEffect"),
						"\n"
					});
				}
				else
				{
					text14 = this.detailsTextLoad;
					text14.text = string.Concat(new string[]
					{
						text14.text,
						this.gc.nameDB.GetName("Accuracy", "Interface"),
						": ",
						(myButton.saveCharacterData.accuracy + 1).ToString(),
						"\n"
					});
				}
				if (myButton.saveCharacterData.specialAbility != null && myButton.saveCharacterData.specialAbility != "")
				{
					bool flag3 = true;
					Unlock unlock4 = this.gc.unlocks.GetUnlock(myButton.saveCharacterData.specialAbility, "Ability");
					if (unlock4 != null)
					{
						if (unlock4.dcUnlock && !this.gc.dcContent)
						{
							flag3 = false;
						}
					}
					else
					{
						flag3 = false;
					}
					Text text15 = this.detailsTextLoad;
					text15.text = text15.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " -</color>\n";
					Text text16 = this.detailsTextLoad;
					text16.text = text16.text + "<color=white>" + this.gc.nameDB.GetName(myButton.saveCharacterData.specialAbility, "Item") + "</color>\n";
					if (!flag3 && this.gc.dcContentReady)
					{
						Text text17 = this.detailsTextLoad;
						text17.text = text17.text + "<color=red>(" + this.gc.nameDB.GetName("RequiresCharacterDLC", "Interface") + ")</color>\n";
					}
				}
				if (myButton.saveCharacterData.traits.Count > 0)
				{
					Text text18 = this.detailsTextLoad;
					text18.text = text18.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " -</color>\n";
				}
				foreach (string text19 in myButton.saveCharacterData.traits)
				{
					bool flag4 = true;
					Unlock unlock5 = this.gc.unlocks.GetUnlock(text19, "Trait");
					if (unlock5 != null)
					{
						if (unlock5.dcUnlock && !this.gc.dcContent)
						{
							flag4 = false;
						}
					}
					else
					{
						flag4 = false;
					}
					Text text20 = this.detailsTextLoad;
					text20.text = text20.text + this.gc.nameDB.GetName(text19, "StatusEffect") + "\n";
					if (!flag4 && this.gc.dcContentReady)
					{
						Text text21 = this.detailsTextLoad;
						text21.text = text21.text + "<color=red>(" + this.gc.nameDB.GetName("RequiresCharacterDLC", "Interface") + ")</color>\n";
					}
				}
				Text text22 = this.detailsTextLoad;
				text22.text += "\n";
				if (myButton.saveCharacterData.items.Count > 0)
				{
					Text text23 = this.detailsTextLoad;
					text23.text = text23.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " -</color>\n";
				}
				foreach (string text24 in myButton.saveCharacterData.items)
				{
					bool flag5 = true;
					Unlock unlock6 = this.gc.unlocks.GetUnlock(text24, "Item");
					if (unlock6 != null)
					{
						if (unlock6.dcUnlock && !this.gc.dcContent)
						{
							flag5 = false;
						}
					}
					else
					{
						flag5 = false;
					}
					Text text25 = this.detailsTextLoad;
					text25.text = text25.text + this.gc.nameDB.GetName(text24, "Item") + "\n";
					if (!flag5 && this.gc.dcContentReady)
					{
						Text text26 = this.detailsTextLoad;
						text26.text = text26.text + "<color=red>(" + this.gc.nameDB.GetName("RequiresCharacterDLC", "Interface") + ")</color>\n";
					}
				}
				if (myButton.saveCharacterData.bigQuest != null && myButton.saveCharacterData.bigQuest != "")
				{
					bool flag6 = true;
					Unlock unlock7 = this.gc.unlocks.GetUnlock(myButton.saveCharacterData.bigQuest + "_BQ", "BigQuest");
					if (unlock7 != null)
					{
						if (unlock7.dcUnlock && !this.gc.dcContent)
						{
							flag6 = false;
						}
					}
					else
					{
						flag6 = false;
					}
					Text text27 = this.detailsTextLoad;
					text27.text = text27.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("BigQuestCaps", "Interface") + " -</color>\n";
					if (myButton.saveCharacterData.bigQuest == "Gangbanger" || myButton.saveCharacterData.bigQuest == "GangbangerB")
					{
						Text text28 = this.detailsTextLoad;
						text28.text = text28.text + "<color=white>" + this.gc.nameDB.GetName(myButton.saveCharacterData.bigQuest + "_BQ", "Unlock") + "</color>";
						Text text29 = this.detailsTextLoad;
						text29.text = text29.text + " (" + this.gc.nameDB.GetName(myButton.saveCharacterData.bigQuest + "_N", "Agent") + ")\n";
					}
					else
					{
						Text text30 = this.detailsTextLoad;
						text30.text = text30.text + "<color=white>" + this.gc.nameDB.GetName(myButton.saveCharacterData.bigQuest + "_BQ", "Unlock") + "</color>\n";
					}
					if (!flag6 && this.gc.dcContentReady)
					{
						Text text31 = this.detailsTextLoad;
						text31.text = text31.text + "<color=red>(" + this.gc.nameDB.GetName("RequiresCharacterDLC", "Interface") + ")</color>\n";
					}
				}
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Item")
		{
			if (!flag)
			{
				this.detailsTitleItems.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
				this.detailsTextItems.text = "";
				if (myButton.scrollingHighlighted3)
				{
					Text text32 = this.detailsTextItems;
					text32.text = text32.text + "<color=cyan>" + this.gc.nameDB.GetName("UnlockInHomeBase", "Unlock") + "\n</color>";
				}
				Text text33 = this.detailsTextItems;
				text33.text += this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				if (myButton.scrollingButtonUnlock.cancellations.Count > 0)
				{
					Text text34 = this.detailsTextItems;
					text34.text = text34.text + "\n<color=orange>" + this.gc.nameDB.GetName("Cancels", "Interface") + ": </color>";
					for (int i = 0; i < myButton.scrollingButtonUnlock.cancellations.Count; i++)
					{
						if (i != 0)
						{
							Text text35 = this.detailsTextItems;
							text35.text += ", ";
						}
						string text36 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[i], "StatusEffect");
						if (text36.Contains("E_"))
						{
							text36 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[i], "Item");
						}
						Text text37 = this.detailsTextItems;
						text37.text += text36;
					}
				}
				if (myButton.scrollingButtonUnlock.recommendations.Count > 0)
				{
					Text text38 = this.detailsTextItems;
					text38.text = text38.text + "\n<color=cyan>" + this.gc.nameDB.GetName("Recommends", "Interface") + ": </color>";
					for (int j = 0; j < myButton.scrollingButtonUnlock.recommendations.Count; j++)
					{
						if (j != 0)
						{
							Text text39 = this.detailsTextItems;
							text39.text += ", ";
						}
						string text40 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[j], "StatusEffect");
						if (text40.Contains("E_"))
						{
							text40 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[j], "Item");
						}
						Text text41 = this.detailsTextItems;
						text41.text += text40;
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
			if (this.agent.controllerType == "Gamepad" && !this.refreshing)
			{
				this.scrollBarItems.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsItems - this.numButtonsOnScreen + 2f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Trait")
		{
			if (!flag)
			{
				this.detailsTitleTraits.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
				this.detailsTextTraits.text = "";
				if (myButton.scrollingHighlighted3)
				{
					Text text42 = this.detailsTextTraits;
					text42.text = text42.text + "<color=cyan>" + this.gc.nameDB.GetName("UnlockInHomeBase", "Unlock") + "\n</color>";
				}
				Text text43 = this.detailsTextTraits;
				text43.text += this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				if (myButton.scrollingButtonUnlock.cancellations.Count > 0)
				{
					Text text44 = this.detailsTextTraits;
					text44.text = text44.text + "\n<color=orange>" + this.gc.nameDB.GetName("Cancels", "Interface") + ": </color>";
					for (int k = 0; k < myButton.scrollingButtonUnlock.cancellations.Count; k++)
					{
						if (k != 0)
						{
							Text text45 = this.detailsTextTraits;
							text45.text += ", ";
						}
						string text46 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[k], "StatusEffect");
						if (text46.Contains("E_"))
						{
							text46 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[k], "Item");
						}
						Text text47 = this.detailsTextTraits;
						text47.text += text46;
					}
				}
				if (myButton.scrollingButtonUnlock.recommendations.Count > 0)
				{
					Text text48 = this.detailsTextTraits;
					text48.text = text48.text + "\n<color=cyan>" + this.gc.nameDB.GetName("Recommends", "Interface") + ": </color>";
					for (int l = 0; l < myButton.scrollingButtonUnlock.recommendations.Count; l++)
					{
						if (l != 0)
						{
							Text text49 = this.detailsTextTraits;
							text49.text += ", ";
						}
						string text50 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[l], "StatusEffect");
						if (text50.Contains("E_"))
						{
							text50 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[l], "Item");
						}
						Text text51 = this.detailsTextTraits;
						text51.text += text50;
					}
				}
				this.detailsImageTraits.gameObject.SetActive(false);
			}
			if (this.agent.controllerType == "Gamepad" && !this.refreshing)
			{
				this.scrollBarTraits.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsTraits - this.numButtonsOnScreen + 2f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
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
					Text text52 = this.detailsTextAbilities;
					text52.text = text52.text + "\n<color=orange>" + this.gc.nameDB.GetName("Cancels", "Interface") + ": </color>";
					for (int m = 0; m < myButton.scrollingButtonUnlock.cancellations.Count; m++)
					{
						if (m != 0)
						{
							Text text53 = this.detailsTextAbilities;
							text53.text += ", ";
						}
						string text54 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[m], "StatusEffect");
						if (text54.Contains("E_"))
						{
							text54 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[m], "Item");
						}
						Text text55 = this.detailsTextAbilities;
						text55.text += text54;
					}
				}
				if (myButton.scrollingButtonUnlock.recommendations.Count > 0)
				{
					Text text56 = this.detailsTextAbilities;
					text56.text = text56.text + "\n<color=cyan>" + this.gc.nameDB.GetName("Recommends", "Interface") + ": </color>";
					for (int n = 0; n < myButton.scrollingButtonUnlock.recommendations.Count; n++)
					{
						if (n != 0)
						{
							Text text57 = this.detailsTextAbilities;
							text57.text += ", ";
						}
						string text58 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[n], "StatusEffect");
						if (text58.Contains("E_"))
						{
							text58 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[n], "Item");
						}
						Text text59 = this.detailsTextAbilities;
						text59.text += text58;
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
			if (this.agent.controllerType == "Gamepad" && !this.refreshing)
			{
				this.scrollBarAbilities.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
			}
		}
		else if (myButton.menuType == "BigQuest")
		{
			if (!flag)
			{
				this.detailsTitleBigQuests.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName + "_BQ", "Unlock");
				if (myButton.scrollingButtonUnlock.unlockName == "Gangbanger" || myButton.scrollingButtonUnlock.unlockName == "GangbangerB")
				{
					Text text60 = this.detailsTitleBigQuests;
					text60.text = text60.text + " (" + this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName + "_N", "Agent") + ")";
				}
				this.detailsTextBigQuests.text = this.gc.nameDB.GetName("D_" + myButton.scrollingButtonUnlock.unlockName + "_BQ", "Unlock");
				if (myButton.scrollingButtonUnlock.cancellations.Count > 0)
				{
					Text text61 = this.detailsTextBigQuests;
					text61.text = text61.text + "\n<color=orange>" + this.gc.nameDB.GetName("Cancels", "Interface") + ": </color>";
					for (int num = 0; num < myButton.scrollingButtonUnlock.cancellations.Count; num++)
					{
						if (num != 0)
						{
							Text text62 = this.detailsTextBigQuests;
							text62.text += ", ";
						}
						string text63 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[num], "StatusEffect");
						if (text63.Contains("E_"))
						{
							text63 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.cancellations[num], "Item");
						}
						Text text64 = this.detailsTextBigQuests;
						text64.text += text63;
					}
				}
				if (myButton.scrollingButtonUnlock.recommendations.Count > 0)
				{
					Text text65 = this.detailsTextBigQuests;
					text65.text = text65.text + "\n<color=cyan>" + this.gc.nameDB.GetName("Recommends", "Interface") + ": </color>";
					for (int num2 = 0; num2 < myButton.scrollingButtonUnlock.recommendations.Count; num2++)
					{
						if (num2 != 0)
						{
							Text text66 = this.detailsTextBigQuests;
							text66.text += ", ";
						}
						string text67 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[num2], "StatusEffect");
						if (text67.Contains("E_"))
						{
							text67 = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.recommendations[num2], "Item");
						}
						Text text68 = this.detailsTextBigQuests;
						text68.text += text67;
					}
				}
				this.detailsImageBigQuests.gameObject.SetActive(false);
			}
			if (this.agent.controllerType == "Gamepad" && !this.refreshing)
			{
				this.scrollBarBigQuests.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsBigQuests - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
			}
		}
		this.curSelectedButtonNum = myButton.scrollingButtonNum;
		this.curSelectedButton = myButton;
	}

	public void RefreshButtonText(int buttonNum, ButtonHelper myButtonHelper, ButtonData myButtonData)
	{
		if (this.selectedSpace == "Traits")
		{
			myButtonHelper.myText.text = this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect");
			myButtonData.buttonText = this.gc.nameDB.GetName(this.smallTraitList[buttonNum].unlockName, "StatusEffect");
		}
	}

	public void SetBasicDetails()
	{
		string text = "";
		foreach (char c in this.characterNameField.text)
		{
			if (!char.IsSymbol(c) && !char.IsPunctuation(c))
			{
				text += c.ToString();
			}
		}
		this.characterNameField.text = text;
		this.nameChosen = this.characterNameField.text;
		this.descriptionChosen = this.descriptionField.text;
		this.CreatePointTallyText();
	}

	public void IncreaseMenuSelector()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		string text = this.selectedSpace;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1429762865U)
			{
				if (num != 822184863U)
				{
					if (num != 1410078509U)
					{
						if (num == 1429762865U)
						{
							if (text == "BigQuest")
							{
								this.selectedSpace = "BasicDetails";
								this.menuSelectorText.text = this.gc.nameDB.GetName("BasicDetails", "Interface");
								this.bigQuestsMenu.gameObject.SetActive(false);
								this.basicDetails.gameObject.SetActive(true);
								if (this.agent.controllerType != "Keyboard")
								{
									this.gc.menuGUI.curSelected = this.curSelectedBasicDetails;
								}
							}
						}
					}
					else if (text == "Abilities")
					{
						this.selectedSpace = "Traits";
						this.menuSelectorText.text = this.gc.nameDB.GetName("TraitUnlocks", "Interface");
						this.abilitiesMenu.gameObject.SetActive(false);
						this.traitsMenu.gameObject.SetActive(true);
						this.scrollerControllerTraits.myScroller.RefreshActiveCellViews();
						if (this.agent.controllerType != "Keyboard")
						{
							this.agent.mainGUI.curSelected = this.curSelectedTraits;
						}
					}
				}
				else if (text == "Appearance")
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
			else if (num <= 3430864052U)
			{
				if (num != 2176831917U)
				{
					if (num == 3430864052U)
					{
						if (text == "Attributes")
						{
							this.selectedSpace = "Abilities";
							this.menuSelectorText.text = this.gc.nameDB.GetName("StartingSpecialAbility", "Interface");
							this.attributesMenu.gameObject.SetActive(false);
							this.abilitiesMenu.gameObject.SetActive(true);
							this.scrollerControllerAbilities.myScroller.RefreshActiveCellViews();
							if (this.agent.controllerType != "Keyboard")
							{
								this.agent.mainGUI.curSelected = this.curSelectedAbilities;
							}
						}
					}
				}
				else if (text == "BasicDetails")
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
			else if (num != 3505326888U)
			{
				if (num == 3761649711U)
				{
					if (text == "Items")
					{
						this.selectedSpace = "BigQuest";
						this.menuSelectorText.text = this.gc.nameDB.GetName("BigQuest", "Interface");
						this.itemsMenu.gameObject.SetActive(false);
						this.bigQuestsMenu.gameObject.SetActive(true);
						this.scrollerControllerBigQuests.myScroller.RefreshActiveCellViews();
						if (this.agent.controllerType != "Keyboard")
						{
							this.agent.mainGUI.curSelected = this.curSelectedBigQuests;
						}
					}
				}
			}
			else if (text == "Traits")
			{
				this.selectedSpace = "Items";
				this.menuSelectorText.text = this.gc.nameDB.GetName("ItemUnlocks", "Interface");
				this.traitsMenu.gameObject.SetActive(false);
				this.itemsMenu.gameObject.SetActive(true);
				this.scrollerControllerItems.myScroller.RefreshActiveCellViews();
				if (this.agent.controllerType != "Keyboard")
				{
					this.agent.mainGUI.curSelected = this.curSelectedItems;
				}
			}
		}
		if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "BigQuest")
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
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		string text = this.selectedSpace;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1429762865U)
			{
				if (num != 822184863U)
				{
					if (num != 1410078509U)
					{
						if (num == 1429762865U)
						{
							if (text == "BigQuest")
							{
								this.selectedSpace = "Items";
								this.menuSelectorText.text = this.gc.nameDB.GetName("ItemUnlocks", "Interface");
								this.bigQuestsMenu.gameObject.SetActive(false);
								this.itemsMenu.gameObject.SetActive(true);
								this.scrollerControllerItems.myScroller.RefreshActiveCellViews();
								if (this.agent.controllerType != "Keyboard")
								{
									this.agent.mainGUI.curSelected = this.curSelectedItems;
								}
							}
						}
					}
					else if (text == "Abilities")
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
				else if (text == "Appearance")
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
			else if (num <= 3430864052U)
			{
				if (num != 2176831917U)
				{
					if (num == 3430864052U)
					{
						if (text == "Attributes")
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
				}
				else if (text == "BasicDetails")
				{
					this.selectedSpace = "BigQuest";
					this.menuSelectorText.text = this.gc.nameDB.GetName("BigQuest", "Interface");
					this.basicDetails.gameObject.SetActive(false);
					this.bigQuestsMenu.gameObject.SetActive(true);
					this.scrollerControllerBigQuests.myScroller.RefreshActiveCellViews();
					if (this.agent.controllerType != "Keyboard")
					{
						this.agent.mainGUI.curSelected = this.curSelectedBigQuests;
					}
				}
			}
			else if (num != 3505326888U)
			{
				if (num == 3761649711U)
				{
					if (text == "Items")
					{
						this.selectedSpace = "Traits";
						this.menuSelectorText.text = this.gc.nameDB.GetName("TraitUnlocks", "Interface");
						this.itemsMenu.gameObject.SetActive(false);
						this.traitsMenu.gameObject.SetActive(true);
						this.scrollerControllerTraits.myScroller.RefreshActiveCellViews();
						if (this.agent.controllerType != "Keyboard")
						{
							this.agent.mainGUI.curSelected = this.curSelectedTraits;
						}
					}
				}
			}
			else if (text == "Traits")
			{
				this.selectedSpace = "Abilities";
				this.menuSelectorText.text = this.gc.nameDB.GetName("StartingSpecialAbility", "Interface");
				this.traitsMenu.gameObject.SetActive(false);
				this.abilitiesMenu.gameObject.SetActive(true);
				this.scrollerControllerAbilities.myScroller.RefreshActiveCellViews();
				if (this.agent.controllerType != "Keyboard")
				{
					this.agent.mainGUI.curSelected = this.curSelectedAbilities;
				}
			}
		}
		if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "BigQuest")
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
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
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
		this.enduranceTextAmount.text = (this.endurance + 1).ToString() ?? "";
		this.speedTextAmount.text = (this.speed + 1).ToString() ?? "";
		this.strengthTextAmount.text = (this.strength + 1).ToString() ?? "";
		this.accuracyTextAmount.text = (this.accuracy + 1).ToString() ?? "";
		this.CreatePointTallyText();
	}

	public void DecreaseStat(string statName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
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
		this.enduranceTextAmount.text = (this.endurance + 1).ToString() ?? "";
		this.speedTextAmount.text = (this.speed + 1).ToString() ?? "";
		this.strengthTextAmount.text = (this.strength + 1).ToString() ?? "";
		this.accuracyTextAmount.text = (this.accuracy + 1).ToString() ?? "";
		this.CreatePointTallyText();
	}

	public bool CanHaveStartingHeadpiece()
	{
		return !(this.hairType == "RobotPlayerHead") && !(this.hairType == "ButlerBotHead") && !(this.hairType == "CopBotHead");
	}

	public bool CanHaveFacialHair()
	{
		return !(this.hairType == "RobotHead") && !(this.hairType == "RobotPlayerHead") && !(this.hairType == "ButlerBotHead") && !(this.hairType == "AlienHead") && !(this.hairType == "WerewolfHead") && !(this.hairType == "GorillaHead") && !(this.hairType == "SlavemasterMask") && !(this.hairType == "AssassinMask");
	}

	public void IncreaseAppearance(string statName)
	{
		if (statName == "StartingHeadPiece" && !this.CanHaveStartingHeadpiece())
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			return;
		}
		if (statName == "FacialHair" && !this.CanHaveFacialHair())
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		List<string> list = new List<string>();
		string text = "";
		if (statName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(statName);
			if (num <= 2632266888U)
			{
				if (num <= 1008259114U)
				{
					if (num != 828885775U)
					{
						if (num == 1008259114U)
						{
							if (statName == "EyesColor")
							{
								list = this.eyesColors;
								text = this.eyesColor;
							}
						}
					}
					else if (statName == "SkinColor")
					{
						list = this.skinColors;
						text = this.skinColor;
					}
				}
				else if (num != 2303352797U)
				{
					if (num != 2444304211U)
					{
						if (num == 2632266888U)
						{
							if (statName == "BodyColor")
							{
								list = this.bodyColors;
								text = this.bodyColor;
							}
						}
					}
					else if (statName == "LegsColor")
					{
						list = this.legsColors;
						text = this.legsColor;
					}
				}
				else if (statName == "BodyType")
				{
					list = this.bodyTypes;
					text = this.bodyType;
				}
			}
			else if (num <= 2981884079U)
			{
				if (num != 2727662140U)
				{
					if (num == 2981884079U)
					{
						if (statName == "StartingHeadPiece")
						{
							list = this.startingHeadPieces;
							text = this.startingHeadPiece;
						}
					}
				}
				else if (statName == "HairColor")
				{
					list = this.hairColors;
					text = this.hairColor;
				}
			}
			else if (num != 3248520825U)
			{
				if (num != 3387553777U)
				{
					if (num == 4030737619U)
					{
						if (statName == "EyesType")
						{
							list = this.eyesTypes;
							text = this.eyesType;
						}
					}
				}
				else if (statName == "HairType")
				{
					list = this.hairTypes;
					text = this.hairType;
				}
			}
			else if (statName == "FacialHair")
			{
				list = this.facialHairTypes;
				text = this.facialHair;
			}
		}
		int num2 = 0;
		foreach (string text2 in list)
		{
			if (text2 == text)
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
		if (statName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(statName);
			if (num <= 2632266888U)
			{
				if (num <= 1008259114U)
				{
					if (num != 828885775U)
					{
						if (num == 1008259114U)
						{
							if (statName == "EyesColor")
							{
								this.eyesColor = list[num2];
							}
						}
					}
					else if (statName == "SkinColor")
					{
						this.skinColor = list[num2];
					}
				}
				else if (num != 2303352797U)
				{
					if (num != 2444304211U)
					{
						if (num == 2632266888U)
						{
							if (statName == "BodyColor")
							{
								this.bodyColor = list[num2];
							}
						}
					}
					else if (statName == "LegsColor")
					{
						this.legsColor = list[num2];
					}
				}
				else if (statName == "BodyType")
				{
					this.bodyType = list[num2];
				}
			}
			else if (num <= 2981884079U)
			{
				if (num != 2727662140U)
				{
					if (num == 2981884079U)
					{
						if (statName == "StartingHeadPiece")
						{
							this.startingHeadPiece = list[num2];
						}
					}
				}
				else if (statName == "HairColor")
				{
					this.hairColor = list[num2];
				}
			}
			else if (num != 3248520825U)
			{
				if (num != 3387553777U)
				{
					if (num == 4030737619U)
					{
						if (statName == "EyesType")
						{
							this.eyesType = list[num2];
						}
					}
				}
				else if (statName == "HairType")
				{
					this.hairType = list[num2];
				}
			}
			else if (statName == "FacialHair")
			{
				this.facialHair = list[num2];
			}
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
		if (statName == "StartingHeadPiece" && !this.CanHaveStartingHeadpiece())
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			return;
		}
		if (statName == "FacialHair" && !this.CanHaveFacialHair())
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		List<string> list = new List<string>();
		string text = "";
		if (statName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(statName);
			if (num <= 2632266888U)
			{
				if (num <= 1008259114U)
				{
					if (num != 828885775U)
					{
						if (num == 1008259114U)
						{
							if (statName == "EyesColor")
							{
								list = this.eyesColors;
								text = this.eyesColor;
							}
						}
					}
					else if (statName == "SkinColor")
					{
						list = this.skinColors;
						text = this.skinColor;
					}
				}
				else if (num != 2303352797U)
				{
					if (num != 2444304211U)
					{
						if (num == 2632266888U)
						{
							if (statName == "BodyColor")
							{
								list = this.bodyColors;
								text = this.bodyColor;
							}
						}
					}
					else if (statName == "LegsColor")
					{
						list = this.legsColors;
						text = this.legsColor;
					}
				}
				else if (statName == "BodyType")
				{
					list = this.bodyTypes;
					text = this.bodyType;
				}
			}
			else if (num <= 2981884079U)
			{
				if (num != 2727662140U)
				{
					if (num == 2981884079U)
					{
						if (statName == "StartingHeadPiece")
						{
							list = this.startingHeadPieces;
							text = this.startingHeadPiece;
						}
					}
				}
				else if (statName == "HairColor")
				{
					list = this.hairColors;
					text = this.hairColor;
				}
			}
			else if (num != 3248520825U)
			{
				if (num != 3387553777U)
				{
					if (num == 4030737619U)
					{
						if (statName == "EyesType")
						{
							list = this.eyesTypes;
							text = this.eyesType;
						}
					}
				}
				else if (statName == "HairType")
				{
					list = this.hairTypes;
					text = this.hairType;
				}
			}
			else if (statName == "FacialHair")
			{
				list = this.facialHairTypes;
				text = this.facialHair;
			}
		}
		int num2 = 0;
		foreach (string text2 in list)
		{
			if (text2 == text)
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
		if (statName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(statName);
			if (num <= 2632266888U)
			{
				if (num <= 1008259114U)
				{
					if (num != 828885775U)
					{
						if (num == 1008259114U)
						{
							if (statName == "EyesColor")
							{
								this.eyesColor = list[num2];
							}
						}
					}
					else if (statName == "SkinColor")
					{
						this.skinColor = list[num2];
					}
				}
				else if (num != 2303352797U)
				{
					if (num != 2444304211U)
					{
						if (num == 2632266888U)
						{
							if (statName == "BodyColor")
							{
								this.bodyColor = list[num2];
							}
						}
					}
					else if (statName == "LegsColor")
					{
						this.legsColor = list[num2];
					}
				}
				else if (statName == "BodyType")
				{
					this.bodyType = list[num2];
				}
			}
			else if (num <= 2981884079U)
			{
				if (num != 2727662140U)
				{
					if (num == 2981884079U)
					{
						if (statName == "StartingHeadPiece")
						{
							this.startingHeadPiece = list[num2];
						}
					}
				}
				else if (statName == "HairColor")
				{
					this.hairColor = list[num2];
				}
			}
			else if (num != 3248520825U)
			{
				if (num != 3387553777U)
				{
					if (num == 4030737619U)
					{
						if (statName == "EyesType")
						{
							this.eyesType = list[num2];
						}
					}
				}
				else if (statName == "HairType")
				{
					this.hairType = list[num2];
				}
			}
			else if (statName == "FacialHair")
			{
				this.facialHair = list[num2];
			}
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
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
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
								this.scrollBarLoad.value = Mathf.Clamp01(this.scrollBarLoad.value - this.yOffset / ((this.numButtonsLoad + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarLoad.value < 0f)
								{
									this.scrollBarLoad.value = 0f;
								}
							}
							else if (this.selectedSpace == "Traits")
							{
								this.scrollBarTraits.value = Mathf.Clamp01(this.scrollBarTraits.value - this.yOffset / ((this.numButtonsTraits + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarTraits.value < 0f)
								{
									this.scrollBarTraits.value = 0f;
								}
							}
							else if (this.selectedSpace == "Items")
							{
								this.scrollBarItems.value = Mathf.Clamp01(this.scrollBarItems.value - this.yOffset / ((this.numButtonsItems + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarItems.value < 0f)
								{
									this.scrollBarItems.value = 0f;
								}
							}
							else if (this.selectedSpace == "Abilities")
							{
								this.scrollBarAbilities.value = Mathf.Clamp01(this.scrollBarAbilities.value - this.yOffset / ((this.numButtonsAbilities + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarAbilities.value < 0f)
								{
									this.scrollBarAbilities.value = 0f;
								}
							}
							else if (this.selectedSpace == "BigQuest")
							{
								this.scrollBarBigQuests.value = Mathf.Clamp01(this.scrollBarBigQuests.value - this.yOffset / ((this.numButtonsBigQuests + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarBigQuests.value < 0f)
								{
									this.scrollBarBigQuests.value = 0f;
								}
							}
						}
						else if (Input.GetAxis("Mouse ScrollWheel") > 0f)
						{
							if (this.selectedSpace == "Load")
							{
								this.scrollBarLoad.value = Mathf.Clamp01(this.scrollBarLoad.value + this.yOffset / ((this.numButtonsLoad + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarLoad.value > 1f)
								{
									this.scrollBarLoad.value = 1f;
								}
							}
							else if (this.selectedSpace == "Traits")
							{
								this.scrollBarTraits.value = Mathf.Clamp01(this.scrollBarTraits.value + this.yOffset / ((this.numButtonsTraits + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarTraits.value > 1f)
								{
									this.scrollBarTraits.value = 1f;
								}
							}
							else if (this.selectedSpace == "Items")
							{
								this.scrollBarItems.value = Mathf.Clamp01(this.scrollBarItems.value + this.yOffset / ((this.numButtonsItems + 2f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarItems.value > 1f)
								{
									this.scrollBarItems.value = 1f;
								}
							}
							else if (this.selectedSpace == "Abilities")
							{
								this.scrollBarAbilities.value = Mathf.Clamp01(this.scrollBarAbilities.value + this.yOffset / ((this.numButtonsAbilities + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarAbilities.value > 1f)
								{
									this.scrollBarAbilities.value = 1f;
								}
							}
							else if (this.selectedSpace == "BigQuest")
							{
								this.scrollBarBigQuests.value = Mathf.Clamp01(this.scrollBarBigQuests.value + this.yOffset / ((this.numButtonsBigQuests + 1f - this.numButtonsOnScreen) * this.yOffset) * 2f);
								if (this.scrollBarBigQuests.value > 1f)
								{
									this.scrollBarBigQuests.value = 1f;
								}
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
							int newButtonNum = 0;
							if (this.selectedSpace == "Load")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsLoad - 1);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarLoad.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
							}
							else if (this.selectedSpace == "Traits")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarTraits.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsTraits - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedTraits = this.agent.mainGUI.curSelected;
								this.curSelectedChildTraits = newButtonNum;
							}
							else if (this.selectedSpace == "Items")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarItems.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsItems - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedItems = this.agent.mainGUI.curSelected;
								this.curSelectedChildItems = newButtonNum;
							}
							else if (this.selectedSpace == "Abilities")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsAbilities - 1);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarAbilities.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedAbilities = this.agent.mainGUI.curSelected;
								this.curSelectedChildAbilities = newButtonNum;
							}
							else if (this.selectedSpace == "BigQuest")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsBigQuests - 1);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarBigQuests.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsBigQuests - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedBigQuests = this.agent.mainGUI.curSelected;
								this.curSelectedChildBigQuests = newButtonNum;
							}
							this.agent.mainGUI.curSelectedChild = newButtonNum;
						}
						else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
						{
							int newButtonNum = 0;
							if (this.selectedSpace == "Load")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsLoad - 1);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarLoad.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
							}
							else if (this.selectedSpace == "Traits")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarTraits.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsTraits - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedTraits = this.agent.mainGUI.curSelected;
								this.curSelectedChildTraits = newButtonNum;
							}
							else if (this.selectedSpace == "Items")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarItems.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsItems - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedItems = this.agent.mainGUI.curSelected;
								this.curSelectedChildItems = newButtonNum;
							}
							else if (this.selectedSpace == "Abilities")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsAbilities - 1);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarAbilities.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedAbilities = this.agent.mainGUI.curSelected;
								this.curSelectedChildAbilities = newButtonNum;
							}
							else if (this.selectedSpace == "BigQuest")
							{
								newButtonNum = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsBigQuests - 1);
								if (this.usingEfficientScroller)
								{
									this.refreshing = true;
									this.scrollBarBigQuests.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsBigQuests - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum - (this.numButtonsOnScreen / 2f - 1f)));
									yield return null;
									this.agent.mainGUI.curSelected = this.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(newButtonNum).GetComponent<Selectable>();
									this.refreshing = false;
								}
								this.curSelectedBigQuests = this.agent.mainGUI.curSelected;
								this.curSelectedChildBigQuests = newButtonNum;
							}
							this.agent.mainGUI.curSelectedChild = newButtonNum;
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
						if (this.gc.playerControl.pressButtonDown("UIExtra", this.agent) && (this.selectedSpace == "BasicDetails" || this.selectedSpace == "Attributes" || this.selectedSpace == "Appearance" || this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "BigQuest"))
						{
							this.PressedClearCharacter();
						}
						if (this.gc.playerControl.pressButtonDown("UIExtra2", this.agent))
						{
							if (this.selectedSpace == "Load")
							{
								this.ToggleDeleteMode();
							}
							else if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "BigQuest")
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
					int num;
					for (int newButtonNum = 0; newButtonNum < this.gc.playerAgentList.Count; newButtonNum = num + 1)
					{
						Agent agent = this.gc.playerAgentList[newButtonNum];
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
									int newButtonNum2 = 0;
									if (this.selectedSpace == "Load")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsLoad - 1);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarLoad.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
									}
									else if (this.selectedSpace == "Traits")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarTraits.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsTraits - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedTraits = this.agent.mainGUI.curSelected;
										this.curSelectedChildTraits = newButtonNum2;
									}
									else if (this.selectedSpace == "Items")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarItems.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsItems - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedItems = this.agent.mainGUI.curSelected;
										this.curSelectedChildItems = newButtonNum2;
									}
									else if (this.selectedSpace == "Abilities")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsAbilities - 1);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarAbilities.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedAbilities = this.agent.mainGUI.curSelected;
										this.curSelectedChildAbilities = newButtonNum2;
									}
									else if (this.selectedSpace == "BigQuest")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsBigQuests - 1);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarBigQuests.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsBigQuests - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedBigQuests = this.agent.mainGUI.curSelected;
										this.curSelectedChildBigQuests = newButtonNum2;
									}
									this.agent.mainGUI.curSelectedChild = newButtonNum2;
								}
								else if (this.gc.playerControl.pressButtonDown("UIPageUp", this.agent))
								{
									int newButtonNum2 = 0;
									if (this.selectedSpace == "Load")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsLoad - 1);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarLoad.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
									}
									else if (this.selectedSpace == "Traits")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarTraits.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsTraits - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedTraits = this.agent.mainGUI.curSelected;
										this.curSelectedChildTraits = newButtonNum2;
									}
									else if (this.selectedSpace == "Items")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarItems.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsItems - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedItems = this.agent.mainGUI.curSelected;
										this.curSelectedChildItems = newButtonNum2;
									}
									else if (this.selectedSpace == "Abilities")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsAbilities - 1);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarAbilities.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedAbilities = this.agent.mainGUI.curSelected;
										this.curSelectedChildAbilities = newButtonNum2;
									}
									else if (this.selectedSpace == "BigQuest")
									{
										newButtonNum2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsBigQuests - 1);
										if (this.usingEfficientScroller)
										{
											this.refreshing = true;
											this.scrollBarBigQuests.value = Mathf.Clamp01(1f - this.yOffset / ((this.numButtonsBigQuests - this.numButtonsOnScreen + 1f) * this.yOffset) * ((float)newButtonNum2 - (this.numButtonsOnScreen / 2f - 1f)));
											yield return null;
											this.agent.mainGUI.curSelected = this.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(newButtonNum2).GetComponent<Selectable>();
											this.refreshing = false;
										}
										this.curSelectedBigQuests = this.agent.mainGUI.curSelected;
										this.curSelectedChildBigQuests = newButtonNum2;
									}
									this.agent.mainGUI.curSelectedChild = newButtonNum2;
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
								if (this.gc.playerControl.pressButtonDown("UIExtra", this.agent) && (this.selectedSpace == "BasicDetails" || this.selectedSpace == "Attributes" || this.selectedSpace == "Appearance" || this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "BigQuest"))
								{
									this.PressedClearCharacter();
								}
								if (this.gc.playerControl.pressButtonDown("UIExtra2", this.agent))
								{
									if (this.selectedSpace == "Load")
									{
										this.ToggleDeleteMode();
									}
									else if (this.selectedSpace == "Abilities" || this.selectedSpace == "Traits" || this.selectedSpace == "Items" || this.selectedSpace == "BigQuest")
									{
										this.PressedSortBy();
									}
								}
							}
						}
						num = newButtonNum;
					}
				}
			}
			this.timeOnMenu += Time.deltaTime;
			if (this.twitchCountdownOn && this.agent == this.gc.playerAgent)
			{
				this.twitchCountdown += Time.deltaTime;
				float num2 = this.twitchCountdown;
				float num3 = (float)this.twitchCountdownLimit;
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
		this.dummyAgent.inventory.startingHeadPiece = "";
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
				if (randomElement.rName != "Hoodie" && randomElement.rName != "AssassinMask" && randomElement.rName != "SlavemasterMask")
				{
					flag2 = true;
					break;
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
		if (!this.CanHaveFacialHair())
		{
			text4 = "None";
		}
		if (text4 == "" || text4 == "None")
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
		using (List<RandomElement>.Enumerator enumerator = this.dummyAgent.agentHitboxScript.agent.gc.scriptObject.GetComponent<RandomSelection>().randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.rName == text3)
				{
					flag3 = true;
					break;
				}
			}
		}
		this.slotAgent.transform.Find("Head").transform.Find("Hair").gameObject.SetActive(true);
		this.slotAgent.transform.Find("Head").transform.Find("HeadPiece").gameObject.SetActive(false);
		string text6 = this.startingHeadPiece;
		if (!this.CanHaveStartingHeadpiece())
		{
			text6 = "";
		}
		if (text6 != "" && text6 != null)
		{
			this.dummyAgent.agentInvDatabase.AddStartingHeadPiece(text6);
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

	public bool CheckCanSave()
	{
		bool flag = true;
		this.nameChosen = this.characterNameField.text;
		this.descriptionChosen = this.descriptionField.text;
		if (this.selectedSpace == "Notification" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "CancelPrompt" || this.selectedSpace == "ClearCharacterPrompt" || this.selectedSpace == "WorkshopSubmitPrompt")
		{
			flag = false;
		}
		else if (this.nameChosen == "" || this.nameChosen == null)
		{
			this.OpenNotification("CharacterCreationNoName");
			flag = false;
		}
		else if (this.gc.mainGUI.characterSelectScript.slotAgentTypesComplete.Contains(this.nameChosen))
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
		return flag;
	}

	public void PressedSave()
	{
		if (this.CheckCanSave())
		{
			this.OpenSavePrompt();
		}
	}

	public void PressedLoad()
	{
		if (this.selectedSpace == "Notification" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "CancelPrompt" || this.selectedSpace == "ClearCharacterPrompt" || this.selectedSpace == "WorkshopSubmitPrompt" || this.gc.consoleVersion)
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
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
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
			this.agent.mainGUI.curSelectedChild = 0;
			if (this.selectedSpace == "Abilities")
			{
				this.curSelectedChildAbilities = 0;
			}
			if (this.selectedSpace == "BigQuest")
			{
				this.curSelectedChildBigQuests = 0;
			}
			if (this.selectedSpace == "Traits")
			{
				this.curSelectedChildTraits = 0;
			}
			if (this.selectedSpace == "Items")
			{
				this.curSelectedChildItems = 0;
			}
			bool flag = this.usingEfficientScroller;
		}
		this.justPressedSortBy = true;
		this.OpenCharacterCreation(true);
	}

	private IEnumerator SortBySelectableWait()
	{
		yield return null;
		this.curSelectedAbilities = this.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
		this.curSelectedBigQuests = this.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
		this.curSelectedTraits = this.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
		this.curSelectedItems = this.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
		yield break;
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
		foreach (object obj in this.cancelPrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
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
		if (this.gc.consoleVersion)
		{
			this.savePrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptSaveCharacterConsole", "Interface");
		}
		else
		{
			this.savePrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptSaveCharacter", "Interface");
		}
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
		foreach (object obj in this.savePrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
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
		if (this.gc.consoleVersion)
		{
			this.clearCharacterPrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptClearCharacterConsole", "Interface");
		}
		else
		{
			this.clearCharacterPrompt.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("PromptClearCharacter", "Interface");
		}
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
		foreach (object obj in this.clearCharacterPrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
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
			return;
		}
		if (this.gc.usingUWP || this.gc.usingGDK)
		{
			base.StartCoroutine(this.OpenLoadAsync());
			return;
		}
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		if (!Directory.Exists(text + "/CloudData/Characters/"))
		{
			Directory.CreateDirectory(text + "/CloudData/Characters/");
		}
		DirectoryInfo[] directories = new DirectoryInfo(text + "/CloudData/Characters/").GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		List<SaveCharacterData> list = new List<SaveCharacterData>();
		int num = 0;
		while ((float)num < this.numButtonsLoad)
		{
			string text2 = directories[num].Name.ToString();
			if (File.Exists(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" })))
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = File.Open(string.Concat(new string[] { text, "/CloudData/Characters/", text2, "/", text2, ".dat" }), FileMode.Open);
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

	private IEnumerator OpenLoadAsync()
	{
		Debug.Log("OpenLoadAsync");
		this.gc.mainGUI.noInterfaceControlExternal = true;
		this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = true;
		this.gc.mainGUI.noInterfaceControl = true;
		this.cantPressButtons = true;
		List<SaveCharacterData> dataList = new List<SaveCharacterData>();
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.fileNames.Clear();
			this.gc.uwpFunctions.GetContainerInfo();
			while (this.gc.uwpFunctions.gettingContainerInfo)
			{
				yield return null;
			}
			this.gc.uwpFunctions.fileNamesMultiple.Clear();
			this.gc.uwpFunctions.fileObjectsMultiple.Clear();
			this.gc.uwpFunctions.loadingMultipleData = 0;
			for (int i = 0; i < this.gc.uwpFunctions.fileNames.Count; i++)
			{
				if (this.gc.uwpFunctions.fileNames[i].Contains("Ch_"))
				{
					this.gc.uwpFunctions.loadingMultipleData++;
					this.gc.uwpFunctions.LoadMultipleData(this.gc.uwpFunctions.fileNames[i], this.gc.uwpFunctions.fileNames[i]);
				}
			}
			while (this.gc.uwpFunctions.loadingMultipleData > 0)
			{
				yield return null;
			}
			for (int j = 0; j < this.gc.uwpFunctions.fileNamesMultiple.Count; j++)
			{
				if (this.gc.uwpFunctions.fileNamesMultiple[j].Contains("Ch_"))
				{
					SaveCharacterData saveCharacterData = (SaveCharacterData)this.gc.uwpFunctions.fileObjectsMultiple[j];
					dataList.Add(saveCharacterData);
				}
			}
		}
		else if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.fileNames.Clear();
			this.gc.gdkFunctions.GetContainerInfo();
			while (this.gc.gdkFunctions.gettingContainerInfo)
			{
				yield return null;
			}
			this.gc.gdkFunctions.fileNamesMultiple.Clear();
			this.gc.gdkFunctions.fileObjectsMultiple.Clear();
			this.gc.gdkFunctions.loadingMultipleData = 0;
			for (int k = 0; k < this.gc.gdkFunctions.fileNames.Count; k++)
			{
				if (this.gc.gdkFunctions.fileNames[k].Contains("Ch_"))
				{
					this.gc.gdkFunctions.loadingMultipleData++;
					this.gc.gdkFunctions.LoadMultipleData(this.gc.gdkFunctions.fileNames[k], "LoadCharacterLight", this.gc.gdkFunctions.fileNames[k]);
				}
			}
			while (this.gc.gdkFunctions.loadingMultipleData > 0)
			{
				yield return null;
			}
			for (int l = 0; l < this.gc.gdkFunctions.fileNamesMultiple.Count; l++)
			{
				if (this.gc.gdkFunctions.fileNamesMultiple[l].Contains("Ch_"))
				{
					SaveCharacterData saveCharacterData2 = (SaveCharacterData)this.gc.gdkFunctions.fileObjectsMultiple[l];
					dataList.Add(saveCharacterData2);
				}
			}
		}
		Debug.Log("DataList Count: " + dataList.Count.ToString());
		for (int m = 0; m < dataList.Count; m++)
		{
			Debug.Log(dataList[m].characterName);
		}
		this.OpenLoadExtra(dataList);
		yield break;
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
		if ((this.gc.consoleVersion || this.gc.usingUWP) && !this.gc.fakeConsole)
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
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			if (buttonData != null)
			{
				buttonData.isActive = false;
			}
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
		this.totalSizeLoad = (float)dataList.Count * this.yOffset;
		RectTransform component = this.contentLoad.GetComponent<RectTransform>();
		component.sizeDelta = new Vector2(component.rect.width, this.totalSizeLoad);
		this.scrollBarLoad.value = 1f;
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num = -(this.yOffset / 2f);
		this.openLoadCount = 0;
		for (int i = 0; i < dataList.Count; i++)
		{
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.mainGUI = this.agent.mainGUI;
			buttonData2.worldSpaceGUI = this.agent.worldSpaceGUI;
			buttonData2.characterCreation = this;
			buttonData2.resizeTextForBestFit = true;
			buttonData2.scrollingButtonNum = i;
			buttonData2.agent = this.agent;
			buttonData2.scrollingButtonUnlock = null;
			buttonData2.scrollingButtonItem = null;
			buttonData2.scrollingButtonTrait = null;
			buttonData2.scrollingButtonAgentName = "";
			buttonData2.scrollingButtonLevelFeeling = "";
			buttonData2.canvasGroupAlpha = 1;
			buttonData2.menuType = "Load";
			this.buttonsDataLoad.Add(buttonData2);
			num -= this.yOffset;
			string text = dataList[i].characterName;
			buttonData2.scrollingButtonType = text;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.solidObjectButton;
			buttonData2.interactable = true;
			buttonData2.saveCharacterData = dataList[i];
		}
		base.StartCoroutine(this.CantPressButtons());
		this.scrollerControllerLoad.RefreshMenuData(true);
		this.scrollBarLoad.value = 1f;
		if (this.usingEfficientScroller)
		{
			this.refreshing = true;
			if (this.agent.controllerType == "Gamepad")
			{
				int count = this.buttonsDataLoad.Count;
			}
		}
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
			if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
			{
				text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
			}
			if (!Directory.Exists(text + "/CloudData/Characters/"))
			{
				Directory.CreateDirectory(text + "/CloudData/Characters/");
			}
		}
		FileInfo[] files = new DirectoryInfo(text + "/CloudData/Characters/").GetFiles();
		this.numButtonsLoad = (float)files.Length;
		if (this.numButtonsLoad <= this.numButtonsOnScreen)
		{
			this.scrollBarLoad.gameObject.SetActive(false);
		}
		else
		{
			this.scrollBarLoad.gameObject.SetActive(true);
		}
		foreach (ButtonData buttonData in this.buttonsDataLoad)
		{
			buttonData.isActive = false;
			buttonData.scrollingHighlighted = false;
			buttonData.scrollingHighlighted2 = false;
			buttonData.scrollingHighlighted3 = false;
			buttonData.highlightedSprite = this.solidObjectButton;
			buttonData.interactable = true;
		}
		this.buttonsDataLoad.Clear();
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
			ButtonData buttonData2 = new ButtonData();
			buttonData2.isActive = true;
			buttonData2.mainGUI = this.agent.mainGUI;
			buttonData2.worldSpaceGUI = this.agent.worldSpaceGUI;
			buttonData2.characterCreation = this;
			buttonData2.resizeTextForBestFit = true;
			buttonData2.scrollingButtonNum = num2;
			buttonData2.agent = this.agent;
			buttonData2.scrollingButtonUnlock = null;
			buttonData2.scrollingButtonItem = null;
			buttonData2.scrollingButtonTrait = null;
			buttonData2.scrollingButtonAgentName = "";
			buttonData2.scrollingButtonLevelFeeling = "";
			buttonData2.canvasGroupAlpha = 1;
			this.buttonsDataLoad.Add(buttonData2);
			num -= this.yOffset;
			string text2 = Regex.Replace(files[num2].Name.ToString(), ".dat", "");
			buttonData2.scrollingButtonType = text2;
			buttonData2.buttonText = buttonData2.scrollingButtonType;
			buttonData2.scrollingHighlighted = false;
			buttonData2.scrollingHighlighted2 = false;
			buttonData2.scrollingHighlighted3 = false;
			buttonData2.highlightedSprite = this.solidObjectButton;
			buttonData2.interactable = true;
			SaveCharacterData saveCharacterData = null;
			if (this.gc.consoleVersion && !this.gc.fakeConsole)
			{
				ConsoleFunctions consoleFunctions = this.gc.consoleFunctions;
				string text3 = "Ch_";
				Transform transform = this.characterName;
				consoleFunctions.LoadData(text3 + ((transform != null) ? transform.ToString() : null), "OpenLoad", false, num2);
			}
			else if (this.gc.usingUWP)
			{
				UWPFunctions uwpFunctions = this.gc.uwpFunctions;
				string text4 = "Ch_";
				Transform transform2 = this.characterName;
				string text5 = text4 + ((transform2 != null) ? transform2.ToString() : null);
				string text6 = "OpenLoad";
				bool flag = false;
				int num3 = num2;
				string text7 = "";
				string text8 = "Ch_";
				Transform transform3 = this.characterName;
				uwpFunctions.LoadData(text5, text6, flag, num3, text7, text8 + ((transform3 != null) ? transform3.ToString() : null));
			}
			else if (this.gc.usingGDK)
			{
				GDKFunctions gdkFunctions = this.gc.gdkFunctions;
				string text9 = "Ch_";
				Transform transform4 = this.characterName;
				string text10 = text9 + ((transform4 != null) ? transform4.ToString() : null);
				string text11 = "OpenLoad";
				bool flag2 = false;
				int num4 = num2;
				string text12 = "";
				string text13 = "Ch_";
				Transform transform5 = this.characterName;
				gdkFunctions.LoadData(text10, text11, flag2, num4, text12, text13 + ((transform5 != null) ? transform5.ToString() : null));
			}
			else
			{
				if (File.Exists(text + "/CloudData/Characters/" + buttonData2.scrollingButtonType + ".dat"))
				{
					try
					{
						BinaryFormatter binaryFormatter = new BinaryFormatter();
						FileStream fileStream = File.Open(text + "/CloudData/Characters/" + buttonData2.scrollingButtonType + ".dat", FileMode.Open);
						saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
						fileStream.Close();
					}
					catch
					{
						Debug.LogError("Couldn't load character data!");
					}
				}
				buttonData2.saveCharacterData = saveCharacterData;
			}
			num2++;
		}
		if (this.buttonsDataLoad.Count > 0 && this.agent.controllerType == "Gamepad" && this.usingEfficientScroller)
		{
			this.agent.mainGUI.curSelected = this.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(0).GetComponent<Selectable>();
		}
		base.StartCoroutine(this.CantPressButtons());
	}

	public void OpenLoad2(int buttonNum, object mySaveObject)
	{
		this.gc = GameController.gameController;
		string text = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string[] array = new string[5];
		array[0] = "/CloudData/Characters/";
		int num = 1;
		Transform transform = this.characterName;
		array[num] = ((transform != null) ? transform.ToString() : null);
		array[2] = "/";
		int num2 = 3;
		Transform transform2 = this.characterName;
		array[num2] = ((transform2 != null) ? transform2.ToString() : null);
		array[4] = ".dat";
		string.Concat(array);
		this.openLoadCount++;
		ButtonData component = this.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(buttonNum).GetComponent<ButtonData>();
		if (this.openLoadCount == this.buttonsDataLoad.Count)
		{
			SaveCharacterData saveCharacterData;
			if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
			{
				saveCharacterData = (SaveCharacterData)mySaveObject;
			}
			else
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(string.Concat(new string[] { text, "/CloudData/Characters/", component.scrollingButtonType, "/", component.scrollingButtonType, ".dat" }), FileMode.Open);
				saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
			}
			for (int i = 0; i < this.buttonsDataLoad.Count; i++)
			{
				if (this.buttonsDataLoad[i].scrollingButtonNum == i)
				{
					this.buttonsDataLoad[i].saveCharacterData = saveCharacterData;
					return;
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
		foreach (object obj in this.deletePrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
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
		if (this.submittingWorkshopContent)
		{
			if (this.failedWorkshopContent)
			{
				this.failedWorkshopContent = false;
				this.submittingWorkshopContent = false;
				this.submittedWorkshopContent = true;
				this.CloseWorkshopSubmission();
				this.CloseCharacterCreation();
				return;
			}
			this.submittingWorkshopContent = false;
			this.submittedWorkshopContent = true;
			this.CloseWorkshopSubmission();
			this.CloseCharacterCreation();
		}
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
			foreach (object obj in this.savePrompt.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.GetComponent<MenuButtonHelper>())
				{
					transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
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
		if ((this.gc.consoleVersion || this.gc.usingUWP || this.gc.usingGDK) && !this.gc.fakeConsole)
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
		this.scrollerControllerAbilities.myScroller.RefreshActiveCellViews();
		this.scrollerControllerBigQuests.myScroller.RefreshActiveCellViews();
		this.scrollerControllerTraits.myScroller.RefreshActiveCellViews();
		this.scrollerControllerItems.myScroller.RefreshActiveCellViews();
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
		foreach (object obj in this.clearCharacterPrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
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
		foreach (object obj in this.deletePrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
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
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				if (!Directory.Exists(text + "/CloudData/Characters/"))
				{
					Directory.CreateDirectory(text + "/CloudData/Characters/");
				}
				if (!Directory.Exists(text + "/CloudData/Characters/" + this.nameChosen + "/"))
				{
					Directory.CreateDirectory(text + "/CloudData/Characters/" + this.nameChosen + "/");
				}
				if (!Directory.Exists(text + "/CloudData/Characters/"))
				{
					Debug.LogError("Could not create directory");
					this.OpenNotification("CantCreateFile");
					return;
				}
			}
			if (!Directory.Exists(text + "/CloudData/Characters/" + this.nameChosen + "/"))
			{
				Debug.LogError("Could not create directory");
				this.OpenNotification("CantCreateCharacterFile");
			}
			else
			{
				SaveCharacterData saveCharacterData = new SaveCharacterData();
				saveCharacterData.characterName = this.nameChosen;
				saveCharacterData.characterDescription = this.descriptionChosen;
				saveCharacterData.bodyType = this.bodyType;
				saveCharacterData.bodyColorName = this.bodyColor;
				saveCharacterData.hairType = this.hairType;
				saveCharacterData.hairColorName = this.hairColor;
				if (this.CanHaveFacialHair())
				{
					saveCharacterData.facialHair = this.facialHair;
				}
				else
				{
					saveCharacterData.facialHair = "None";
				}
				saveCharacterData.skinColorName = this.skinColor;
				saveCharacterData.legsColorName = this.legsColor;
				saveCharacterData.eyesType = this.eyesType;
				saveCharacterData.eyesColorName = this.eyesColor;
				if (this.CanHaveStartingHeadpiece())
				{
					saveCharacterData.startingHeadPiece = this.startingHeadPiece;
				}
				else
				{
					saveCharacterData.startingHeadPiece = "";
				}
				saveCharacterData.endurance = this.endurance;
				saveCharacterData.strength = this.strength;
				saveCharacterData.accuracy = this.accuracy;
				saveCharacterData.speed = this.speed;
				try
				{
					saveCharacterData.publishedFileID = this.curPublishedFileID;
				}
				catch
				{
				}
				foreach (Unlock unlock in this.traitsChosen)
				{
					saveCharacterData.traits.Add(unlock.unlockName);
				}
				foreach (Unlock unlock2 in this.itemsChosen)
				{
					saveCharacterData.items.Add(unlock2.unlockName);
				}
				saveCharacterData.specialAbility = this.abilityChosen;
				saveCharacterData.bigQuest = this.bigQuestChosen;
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
				else if (this.gc.usingUWP)
				{
					this.gc.uwpFunctions.SaveData(saveCharacterData, "Ch_" + this.nameChosen, "Ch_" + this.nameChosen);
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream;
					if (!File.Exists(string.Concat(new string[] { text, "/CloudData/Characters/", this.nameChosen, "/", this.nameChosen, ".dat" })))
					{
						flag = true;
						fileStream = File.Create(string.Concat(new string[] { text, "/CloudData/Characters/", this.nameChosen, "/", this.nameChosen, ".dat" }));
					}
					else if (this.gc.usingUWP)
					{
						fileStream = File.Create(string.Concat(new string[] { text, "/CloudData/Characters/", this.nameChosen, "/", this.nameChosen, ".dat" }));
					}
					else
					{
						fileStream = File.Create(text + "/CloudData/Characters/" + this.nameChosen + "/Temp.dat");
					}
					binaryFormatter.Serialize(fileStream, saveCharacterData);
					fileStream.Close();
					if (!flag)
					{
						if (!this.gc.usingUWP)
						{
							File.Replace(text + "/CloudData/Characters/" + this.nameChosen + "/Temp.dat", string.Concat(new string[] { text, "/CloudData/Characters/", this.nameChosen, "/", this.nameChosen, ".dat" }), text + "/BackupData/Backup" + this.nameChosen + ".dat");
						}
						base.StartCoroutine(this.BackupCharacter(text, this.nameChosen, saveCharacterData));
					}
					this.gc.steamGog.CloudSave(string.Concat(new string[] { text, "/CloudData/Characters/", this.nameChosen, "/", this.nameChosen, ".dat" }));
					if (this.gc.usingGDK)
					{
						this.gc.gdkFunctions.SaveData(saveCharacterData, "Ch_" + this.nameChosen, "Ch_" + this.nameChosen, binaryFormatter);
					}
				}
				this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] = this.nameChosen;
				this.gc.sessionDataBig.customCharacterSlotsDetails[this.slotNumber] = saveCharacterData;
				this.gc.unlocks.SaveUnlockData(true);
			}
		}
		catch
		{
			Debug.LogError("Couldn't save character data!");
			this.OpenNotification("CantSaveCharacterData");
		}
	}

	private IEnumerator BackupCharacter(string myDataPath, string nameChosen, SaveCharacterData data)
	{
		yield return new WaitForSeconds(1f);
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		if (this.gc.usingUWP)
		{
			FileStream fileStream = File.Create(myDataPath + "/BackupData/Backup" + nameChosen + ".dat");
			binaryFormatter.Serialize(fileStream, data);
			fileStream.Close();
		}
		else if (this.gc.usingUWP)
		{
			FileStream fileStream2 = File.Create(myDataPath + "/BackupData/Backup" + nameChosen + ".dat");
			binaryFormatter.Serialize(fileStream2, data);
			fileStream2.Close();
		}
		else
		{
			FileStream fileStream3 = File.Create(myDataPath + "/BackupData/Temp.dat");
			binaryFormatter.Serialize(fileStream3, data);
			fileStream3.Close();
			File.Replace(myDataPath + "/BackupData/Temp.dat", myDataPath + "/BackupData/Backup" + nameChosen + ".dat", myDataPath + "/BackupData/Backup" + nameChosen + "2.dat");
		}
		yield break;
	}

	public void LoadCharacterLight(int slotNum, bool secondTry)
	{
		string text = this.gc.sessionDataBig.customCharacterSlots[slotNum];
		this.gc = GameController.gameController;
		string text2 = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text3 = string.Concat(new string[] { "/CloudData/Characters/", text, "/", text, ".dat" });
		if (secondTry)
		{
			text3 = "/BackupData/Backup" + text + "2.dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.gc.consoleFunctions.LoadData("Ch_" + text, "LoadCharacterLight", secondTry, slotNum);
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData("Ch_" + text, "LoadCharacterLight", secondTry, slotNum, "", "Ch_" + text);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData("Ch_" + text, "LoadCharacterLight", secondTry, slotNum, "", "Ch_" + text);
			return;
		}
		if (File.Exists(text2 + text3))
		{
			this.LoadCharacterLight2(slotNum, secondTry, true, null);
			return;
		}
		this.LoadCharacterLight2(slotNum, secondTry, false, null);
	}

	public void LoadCharacterLight2(int slotNum, bool secondTry, bool foundFile, object mySaveObject)
	{
		string text = this.gc.sessionDataBig.customCharacterSlots[slotNum];
		this.gc = GameController.gameController;
		string text2 = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text3 = string.Concat(new string[] { "/CloudData/Characters/", text, "/", text, ".dat" });
		if (secondTry)
		{
			text3 = "/BackupData/Backup" + text + "2.dat";
		}
		SaveCharacterData saveCharacterData = null;
		this.gc.mainGUI.characterSelectScript.attemptedCharacterLoad[slotNum] = true;
		FileStream fileStream = null;
		if (foundFile)
		{
			try
			{
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					saveCharacterData = (SaveCharacterData)mySaveObject;
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text2 + text3, FileMode.Open);
					saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load Character Data for " + text + ", Trying Backup");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text3, text + ".dat", "");
					this.LoadCharacterLight(slotNum, true);
				}
				else
				{
					Debug.LogError("Failed to Load Character Data for " + text + "!");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text3, text + "2.dat", "");
					this.LoadCharacterLight(slotNum, true);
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
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text2 = string.Concat(new string[] { "/CloudData/Characters/", characterName, "/", characterName, ".dat" });
		if (secondTry)
		{
			text2 = "/BackupData/Backup" + characterName + "2.dat";
		}
		if (this.gc.consoleVersion && !this.gc.fakeConsole)
		{
			this.loadedCharacter = false;
			this.gc.consoleFunctions.LoadData("Ch_" + characterName, "LoadCharacter", secondTry);
			return;
		}
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.LoadData("Ch_" + characterName, "LoadCharacter", secondTry, 0, "", "Ch_" + characterName);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.LoadData("Ch_" + characterName, "LoadCharacter", secondTry, 0, "", "Ch_" + characterName);
			return;
		}
		if (File.Exists(text + text2))
		{
			this.LoadCharacter2(characterName, secondTry, true, null);
			return;
		}
		this.LoadCharacter2(characterName, secondTry, false, null);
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
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text2 = string.Concat(new string[] { "/CloudData/Characters/", characterName, "/", characterName, ".dat" });
		if (secondTry)
		{
			text2 = "/BackupData/Backup" + characterName + "2.dat";
		}
		SaveCharacterData saveCharacterData = null;
		this.loadedCharacter = true;
		if (foundFile)
		{
			FileStream fileStream = null;
			try
			{
				if ((this.gc.consoleVersion || this.gc.usingUWP || mySaveObject != null) && !this.gc.fakeConsole)
				{
					saveCharacterData = (SaveCharacterData)mySaveObject;
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					fileStream = File.Open(text + text2, FileMode.Open);
					saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
					fileStream.Close();
				}
			}
			catch
			{
				if (!secondTry && !this.gc.usingUWP && (!this.gc.consoleVersion || this.gc.fakeConsole))
				{
					Debug.LogError("Failed to Load Character Data for " + characterName + ", Trying Backup");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text2, characterName + ".dat", "");
					this.LoadCharacter(characterName, true);
				}
				else
				{
					Debug.LogError("Failed to Load Character Data for " + characterName + "!");
					try
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
					}
					catch
					{
					}
					this.gc.unlocks.CopyToCorrupted(text2, characterName + "2.dat", "");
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
			try
			{
				this.curPublishedFileID = saveCharacterData.publishedFileID;
			}
			catch
			{
			}
			this.traitsChosen.Clear();
			this.itemsChosen.Clear();
			foreach (string text3 in saveCharacterData.traits)
			{
				Unlock unlock = this.gc.unlocks.GetUnlock(text3, "Trait");
				if (unlock != null)
				{
					if (unlock.replacing != "" && unlock.replacing != null)
					{
						Unlock unlock2 = this.gc.unlocks.GetUnlock(unlock.replacing, "Trait");
						if (!unlock2.removal)
						{
							bool flag = true;
							for (int i = 0; i < this.traitsChosen.Count; i++)
							{
								if (this.traitsChosen[i].unlockName == unlock2.unlockName)
								{
									flag = false;
									break;
								}
							}
							if (flag)
							{
								Unlock unlock3 = this.gc.unlocks.GetUnlock(text3, "Trait");
								if (unlock3 != null)
								{
									if (unlock3.dcUnlock && !this.gc.dcContent)
									{
										flag = false;
									}
								}
								else
								{
									flag = false;
								}
							}
							if (flag)
							{
								this.traitsChosen.Add(unlock2);
							}
						}
					}
					else if (!unlock.removal)
					{
						bool flag2 = true;
						for (int j = 0; j < this.traitsChosen.Count; j++)
						{
							if (this.traitsChosen[j].unlockName == unlock.unlockName)
							{
								flag2 = false;
								break;
							}
						}
						if (flag2)
						{
							Unlock unlock4 = this.gc.unlocks.GetUnlock(text3, "Trait");
							if (unlock4 != null && unlock4.dcUnlock && !this.gc.dcContent)
							{
								flag2 = false;
							}
						}
						if (flag2)
						{
							this.traitsChosen.Add(unlock);
						}
					}
				}
			}
			foreach (string text4 in saveCharacterData.items)
			{
				bool flag3 = true;
				if (flag3)
				{
					Unlock unlock5 = this.gc.unlocks.GetUnlock(text4, "Item");
					if (unlock5 != null)
					{
						if (unlock5.dcUnlock && !this.gc.dcContent)
						{
							flag3 = false;
						}
					}
					else
					{
						flag3 = false;
					}
				}
				if (flag3)
				{
					this.itemsChosen.Add(this.gc.unlocks.GetUnlock(text4, "Item"));
				}
			}
			bool flag4 = true;
			this.abilityChosen = "";
			Unlock unlock6 = this.gc.unlocks.GetUnlock(saveCharacterData.specialAbility, "Ability");
			if (unlock6 != null)
			{
				if (unlock6.dcUnlock && !this.gc.dcContent)
				{
					flag4 = false;
				}
			}
			else
			{
				flag4 = false;
			}
			if (flag4)
			{
				this.abilityChosen = saveCharacterData.specialAbility;
			}
			try
			{
				bool flag5 = true;
				this.bigQuestChosen = "";
				Unlock unlock7 = this.gc.unlocks.GetUnlock(saveCharacterData.bigQuest + "_BQ", "BigQuest");
				if (unlock7 != null)
				{
					if (unlock7.dcUnlock && !this.gc.dcContent)
					{
						flag5 = false;
					}
				}
				else
				{
					flag5 = false;
				}
				if (flag5)
				{
					this.bigQuestChosen = saveCharacterData.bigQuest;
				}
			}
			catch
			{
			}
			if (this.eyesType == "" || this.eyesType == null)
			{
				this.eyesType = "Eyes";
			}
			if (this.eyesColor == "" || this.eyesColor == null)
			{
				this.eyesColor = "White";
			}
			this.characterNameField.text = this.nameChosen;
			this.descriptionField.text = this.descriptionChosen;
			this.enduranceTextAmount.text = (this.endurance + 1).ToString() ?? "";
			this.speedTextAmount.text = (this.speed + 1).ToString() ?? "";
			this.strengthTextAmount.text = (this.strength + 1).ToString() ?? "";
			this.accuracyTextAmount.text = (this.accuracy + 1).ToString() ?? "";
			this.ShowSlotAgent();
			foreach (ButtonData buttonData in this.buttonsDataTraits)
			{
				buttonData.scrollingHighlighted = false;
				buttonData.scrollingHighlighted2 = false;
				if (buttonData.highlightedSprite == this.solidObjectButtonSelected)
				{
					buttonData.highlightedSprite = this.solidObjectButton;
				}
				buttonData.interactable = true;
			}
			foreach (ButtonData buttonData2 in this.buttonsDataItems)
			{
				buttonData2.scrollingHighlighted = false;
				buttonData2.scrollingHighlighted2 = false;
				if (buttonData2.highlightedSprite == this.solidObjectButtonSelected)
				{
					buttonData2.highlightedSprite = this.solidObjectButton;
				}
				buttonData2.interactable = true;
			}
			foreach (ButtonData buttonData3 in this.buttonsDataAbilities)
			{
				buttonData3.scrollingHighlighted = false;
				buttonData3.scrollingHighlighted2 = false;
				if (buttonData3.highlightedSprite == this.solidObjectButtonSelected)
				{
					buttonData3.highlightedSprite = this.solidObjectButton;
				}
				buttonData3.interactable = true;
			}
			foreach (ButtonData buttonData4 in this.buttonsDataBigQuests)
			{
				buttonData4.scrollingHighlighted = false;
				buttonData4.scrollingHighlighted2 = false;
				if (buttonData4.highlightedSprite == this.solidObjectButtonSelected)
				{
					buttonData4.highlightedSprite = this.solidObjectButton;
				}
				buttonData4.interactable = true;
			}
			foreach (ButtonData buttonData5 in this.buttonsDataTraits)
			{
				using (List<Unlock>.Enumerator enumerator3 = this.traitsChosen.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.unlockName == buttonData5.scrollingButtonType)
						{
							buttonData5.scrollingHighlighted = true;
							buttonData5.highlightedSprite = this.solidObjectButtonSelected;
						}
					}
				}
			}
			foreach (ButtonData buttonData6 in this.buttonsDataItems)
			{
				using (List<Unlock>.Enumerator enumerator3 = this.itemsChosen.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.unlockName == buttonData6.scrollingButtonType)
						{
							buttonData6.scrollingHighlighted = true;
							buttonData6.highlightedSprite = this.solidObjectButtonSelected;
						}
					}
				}
			}
			foreach (ButtonData buttonData7 in this.buttonsDataAbilities)
			{
				if (this.abilityChosen == buttonData7.scrollingButtonType)
				{
					buttonData7.scrollingHighlighted = true;
					buttonData7.highlightedSprite = this.solidObjectButtonSelected;
				}
			}
			foreach (ButtonData buttonData8 in this.buttonsDataBigQuests)
			{
				if (this.bigQuestChosen == buttonData8.scrollingButtonType)
				{
					buttonData8.scrollingHighlighted = true;
					buttonData8.highlightedSprite = this.solidObjectButtonSelected;
				}
			}
			this.CreatePointTallyText();
		}
	}

	public void DeleteCharacterData()
	{
		string text = this.curDeleting;
		if (this.gc.usingUWP)
		{
			this.gc.uwpFunctions.DeleteIndividualDataUWP("Ch_" + this.curDeleting);
			return;
		}
		if (this.gc.usingGDK)
		{
			this.gc.gdkFunctions.DeleteIndividualDataGDK("Ch_" + this.curDeleting, "playerSlot_1");
			return;
		}
		string text2 = Application.persistentDataPath;
		if ((!this.gc.consoleVersion || this.gc.fakeConsole) && this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string[] files = Directory.GetFiles(text2 + "/CloudData/Characters/" + text + "/");
		for (int i = 0; i < files.Length; i++)
		{
			File.Delete(files[i]);
		}
		Directory.Delete(text2 + "/CloudData/Characters/" + text + "/");
		File.Delete(text2 + "/CloudData/Characters/" + text + ".dat");
	}

	public void ToggleDeleteMode()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
		if (!this.deleteMode)
		{
			this.SetDeleteMode(true);
			return;
		}
		this.SetDeleteMode(false);
	}

	public void SetDeleteMode(bool myMode)
	{
		this.deleteMode = myMode;
		if (this.deleteMode)
		{
			this.deleteButton.isRed = true;
			this.deleteButton.image.color = new Color32(197, 0, 94, byte.MaxValue);
			return;
		}
		this.deleteButton.isRed = false;
		this.deleteButton.image.color = new Color32(60, 56, 204, byte.MaxValue);
	}

	public void OpenWorkshopSubmission()
	{
		if (!this.gc.usingGog && this.gc.sessionDataBig.usingSteam)
		{
			if (this.CheckCanSave())
			{
				this.submittedWorkshopContent = false;
				this.workshopSubmission.SetActive(true);
				this.workshopSubmission.transform.Find("WorkshopPublishAsNew").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("WorkshopPublishAsNew", "Interface");
				this.workshopSubmission.transform.Find("WorkshopTosButton").transform.Find("TextInstructions").GetComponent<Text>().text = this.gc.nameDB.GetName("WorkshopTosAgreement", "Interface");
				this.workshopSubmission.transform.Find("WorkshopTosButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("WorkshopTos", "Interface");
				this.workshopSubmission.transform.Find("WorkshopSubmitButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("UISubmit", "Interface");
				this.workshopSubmission.transform.Find("WorkshopCancelButton").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Cancel", "Interface");
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
				Toggle component = this.workshopSubmission.transform.Find("WorkshopPublishAsNew").transform.Find("Checkbox").GetComponent<Toggle>();
				this.workshopSubmission.transform.Find("WorkshopContentName").GetComponent<InputField>().text = this.curPublishedFileName;
				string name = this.gc.nameDB.GetName("WorkshopContentImage", "Interface");
				string text = Application.persistentDataPath;
				if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
				}
				string text2 = text + "/CloudData/Characters/" + this.characterNameField.text + "/";
				this.workshopSubmission.transform.Find("WorkshopContentImage").transform.Find("Text").GetComponent<Text>().text = name + "\n" + text2;
				if (this.curPublishedFileID == PublishedFileId_t.Invalid)
				{
					component.isOn = true;
					component.interactable = false;
				}
				else
				{
					component.isOn = false;
					component.interactable = true;
				}
				bool flag = true;
				if (this.bigQuestChosen != "" && this.bigQuestChosen != null)
				{
					Unlock unlock = this.gc.unlocks.GetUnlock(this.bigQuestChosen + "_BQ", "BigQuest");
					if (unlock != null)
					{
						if (unlock.dcUnlock)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				bool flag2 = true;
				if (this.abilityChosen != "" && this.abilityChosen != null)
				{
					Unlock unlock2 = this.gc.unlocks.GetUnlock(this.abilityChosen, "Ability");
					if (unlock2 != null)
					{
						if (unlock2.dcUnlock)
						{
							flag2 = false;
						}
					}
					else
					{
						flag2 = false;
					}
				}
				bool flag3 = true;
				foreach (Unlock unlock3 in this.traitsChosen)
				{
					Unlock unlock4 = this.gc.unlocks.GetUnlock(unlock3.unlockName, "Trait");
					if (unlock4 == null)
					{
						flag3 = false;
						break;
					}
					if (unlock4.dcUnlock)
					{
						flag3 = false;
						break;
					}
				}
				bool flag4 = true;
				foreach (Unlock unlock5 in this.itemsChosen)
				{
					Unlock unlock6 = this.gc.unlocks.GetUnlock(unlock5.unlockName, "Item");
					if (unlock6 == null)
					{
						flag4 = false;
						break;
					}
					if (unlock6.dcUnlock)
					{
						flag4 = false;
						break;
					}
				}
				if (!flag2 || !flag || !flag3 || !flag4)
				{
					this.workshopSubmission.transform.Find("WorkshopWarning").gameObject.SetActive(true);
					this.workshopSubmission.transform.Find("WorkshopWarning").transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("WorkshopSubmitRequiresDLC", "Interface");
					return;
				}
				this.workshopSubmission.transform.Find("WorkshopWarning").gameObject.SetActive(false);
				return;
			}
		}
		else
		{
			this.OpenNotification("NotLoggedIntoSteam");
		}
	}

	public void PressedCloseWorkshopSubmission()
	{
		this.CloseWorkshopSubmission();
	}

	public void CloseWorkshopSubmission()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.workshopSubmission.SetActive(false);
	}

	public void PressSubmitWorkshopContent()
	{
		this.OpenWorkshopSubmitPrompt();
	}

	public void OpenWorkshopSubmitPrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		string text = this.gc.nameDB.GetName("AreYouSure", "Interface");
		text = text + "\n" + this.gc.nameDB.GetName("SubmitWorkshopContentWarning1", "Interface");
		if (this.curPublishedFileID != PublishedFileId_t.Invalid && this.workshopSubmission.transform.Find("WorkshopPublishAsNew").transform.Find("Checkbox").GetComponent<Toggle>().isOn)
		{
			text = text + "\n" + this.gc.nameDB.GetName("SubmitWorkshopContentWarning2", "Interface");
		}
		base.transform.Find("WorkshopSubmissionOverlay").transform.Find("WorkshopSubmissionOverlayText").GetComponent<Text>().text = this.gc.nameDB.GetName("SubmittingToWorkshop", "Interface");
		this.workshopSubmitPrompt.transform.Find("Text").GetComponent<Text>().text = text;
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.workshopSubmitPrompt.gameObject.SetActive(true);
		this.previousSelectedSpace = this.selectedSpace;
		this.previousCurSelectedMainGUI = this.agent.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "WorkshopSubmitPrompt";
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = null;
		}
		this.gc.menuGUI.curSelected = this.workshopSubmitPrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseWorkshopSubmitPrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.workshopSubmitPrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		if (this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		}
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		foreach (object obj in this.workshopSubmitPrompt.transform)
		{
			Transform transform = (Transform)obj;
			if (transform.GetComponent<MenuButtonHelper>())
			{
				transform.GetComponent<MenuButtonHelper>().mouseEnteredSlot = false;
			}
		}
		base.StartCoroutine(this.CantPressButtons());
	}

	public void PressSubmitWorkshopTosButton()
	{
		Application.OpenURL("http://steamcommunity.com/sharedfiles/workshoplegalagreement");
	}

	public void SubmitWorkshopContent()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.workshopTitle = this.characterNameField.text;
		this.workshopDescription = this.workshopSubmission.transform.Find("WorkshopContentDescription").GetComponent<InputField>().text;
		bool isOn = this.workshopSubmission.transform.Find("WorkshopPublishAsNew").transform.Find("Checkbox").GetComponent<Toggle>().isOn;
		if (this.workshopTitle == "" || this.workshopTitle == null)
		{
			this.OpenNotification("NeedWorkshopContentName");
			return;
		}
		this.curPublishedFileName = this.workshopTitle;
		base.StartCoroutine(this.SubmitWorkshopContentWait());
		if (this.curPublishedFileID == PublishedFileId_t.Invalid || isOn)
		{
			Debug.Log("CREATE NEW ITEM ID");
			this.gc.steamGog.CreateItem();
		}
		else
		{
			Debug.Log("HAS EXISTING ITEM ID");
			this.gc.steamGog.myFileId = this.curPublishedFileID;
			this.SaveCharacter();
			this.agent.mainGUI.characterSelectScript.AddCustomCharacter(this.slotNumber);
			this.SubmitWorkshopContent2();
		}
		this.CloseWorkshopSubmitPrompt();
	}

	private IEnumerator SubmitWorkshopContentWait()
	{
		this.submittingWorkshopContent = true;
		this.workshopSubmissionOverlay.SetActive(true);
		while (this.submittingWorkshopContent)
		{
			yield return null;
		}
		this.workshopSubmissionOverlay.SetActive(false);
		yield break;
	}

	public void SubmitWorkshopContent2()
	{
		this.gc.steamGog.StartItemUpdate();
	}

	public void SubmitWorkshopContent3()
	{
		string text = Application.persistentDataPath;
		if (this.gc.usingMyDocuments && !this.gc.macVersion && !this.gc.linuxVersion && !this.gc.usingUWP)
		{
			text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/" + this.gc.dataFolder;
		}
		string text2 = text + "/CloudData/Characters/" + this.characterNameField.text + "/";
		if (!Directory.Exists(text + "/CloudData/Characters/" + this.characterNameField.text + "/"))
		{
			Directory.CreateDirectory(text + "/CloudData/Characters/" + this.characterNameField.text + "/");
		}
		this.gc.steamGog.SetItemTitle(this.workshopTitle);
		FileInfo[] files = new DirectoryInfo(text2).GetFiles();
		float num = (float)files.Length;
		new List<ChunkData>();
		int num2 = 0;
		while ((float)num2 < num)
		{
			string text3 = files[num2].Name.ToString();
			string extension = files[num2].Extension;
			if (extension.ToLower() == ".png" || extension.ToLower() == ".jpg" || extension.ToLower() == ".gif")
			{
				Debug.Log("Set Preview Image: " + text2 + text3);
				this.gc.steamGog.SetItemPreview(text2 + text3);
				break;
			}
			num2++;
		}
		this.gc.steamGog.SetItemContent(text2);
		this.gc.steamGog.SetItemTags("Character");
		this.gc.steamGog.SubmitItemUpdate();
	}

	public void FinishedWorkshopSubmit()
	{
		this.OpenNotification("WorkshopSucceed");
		this.gc.unlocks.DoUnlockEarly("CreateCustomCharacter", "Extra");
		this.gc.steamGog.OpenWorkshopItemPage();
	}

	public void WorkshopFail(string failReason)
	{
		this.failedWorkshopContent = true;
		this.OpenNotification(failReason);
	}

	private void Update()
	{
		if (!this.canvas.enabled)
		{
			return;
		}
		if (this.selectedSpace == "Appearance" || this.selectedSpace == "Attributes" || this.selectedSpace == "BasicDetails" || this.selectedSpace == "CancelPrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "Notification" || this.selectedSpace == "ClearCharacterPrompt" || this.selectedSpace == "WorkshopSubmitPrompt")
		{
			this.gc.menuGUI.GamepadNavigation();
		}
	}
}
