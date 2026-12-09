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

	public Transform loadMenu;

	public Transform savePrompt;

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

	public GameObject controlInstructions;

	public MenuButtonHelper deleteButton;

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

	public int usedPoints;

	public int totalPoints;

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

	public bool cantPressButtons;

	public bool deleteMode;

	public string curDeleting;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.titleText = this.tr.Find("CharacterCreationTitle").GetComponent<Text>();
		this.menuSelector = this.tr.Find("MenuSelector").transform;
		this.menuSelectorText = this.menuSelector.Find("Text2").GetComponent<Text>();
		this.attributesMenu = this.tr.Find("Attributes");
		this.savePrompt = this.tr.Find("SavePrompt");
		this.cancelPrompt = this.tr.Find("CancelPrompt");
		this.notification = this.tr.Find("Notification");
		this.loadMenu = this.tr.Find("LoadSelection");
		this.deletePrompt = this.loadMenu.transform.Find("DeletePrompt");
		this.traitsMenu = this.tr.Find("TraitSelection");
		this.itemsMenu = this.tr.Find("ItemSelection");
		this.basicDetails = this.tr.Find("BasicDetails");
		this.appearance = this.tr.Find("Appearance");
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
		this.randomizeButton = this.appearance.Find("Randomize").GetComponent<MenuButtonHelper>();
		this.deleteButton = this.loadMenu.Find("DeleteCharacterButton").GetComponent<MenuButtonHelper>();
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
		if (base.name.Contains("Personal"))
		{
			this.isPersonal = true;
		}
		if (this.isPersonal)
		{
			this.scrollBarDetailsTraits = this.tr.Find("ScrollbarDetails").GetComponent<Scrollbar>();
			this.controlInstructions = this.tr.Find("ControlInstructions").gameObject;
		}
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
		this.pointTally = this.tr.Find("PointTally").transform;
		this.pointTallyText = this.pointTally.Find("DetailsText").GetComponent<Text>();
		if (this.isPersonal)
		{
			this.instructionText4 = this.instructionText.Find("InstructionText4").GetComponent<Text>();
			this.instructionTextImage5 = this.instructionText.Find("InstructionTextImage5").GetComponent<Image>();
		}
		if (this.gc.sessionDataBig.gameLanguage == "schinese")
		{
			this.detailsTextLoad.resizeTextForBestFit = false;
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
			this.buttonCacheLoad.Add(gameObject);
			gameObject.transform.SetParent(this.contentLoad.transform);
			gameObject.SetActive(false);
		}
		for (int j = 0; j < 100; j++)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
			this.buttonCacheTraits.Add(gameObject2);
			gameObject2.transform.SetParent(this.contentTraits.transform);
			gameObject2.SetActive(false);
		}
		for (int k = 0; k < 100; k++)
		{
			GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
			this.buttonCacheItems.Add(gameObject3);
			gameObject3.transform.SetParent(this.contentItems.transform);
			gameObject3.SetActive(false);
		}
		for (int l = 0; l < 100; l++)
		{
			GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.scrollingMenuButtonGo, new Vector3(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f));
			this.buttonCacheAbilities.Add(gameObject4);
			gameObject4.transform.SetParent(this.contentAbilities.transform);
			gameObject4.SetActive(false);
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
		this.usedPoints = 0;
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
			this.usedPoints += unlock2.cost3;
		}
		foreach (Unlock unlock3 in this.itemsChosen)
		{
			this.usedPoints += unlock3.cost3;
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
				"\n",
				this.gc.nameDB.GetName("ExceededPoints", "Interface"),
				"</color> \n\n"
			});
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
				"\n\n"
			});
		}
		Text text7 = this.pointTallyText;
		text5 = text7.text;
		text7.text = string.Concat(new object[]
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
			"</color>\n",
			this.gc.nameDB.GetName("Speed", "Interface"),
			": ",
			this.speed + 1,
			"/4 | <color=orange>",
			num3,
			"</color>\n"
		});
		if (this.abilityChosen != null && this.abilityChosen != string.Empty)
		{
			Text text8 = this.pointTallyText;
			text8.text = text8.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("SpecialAbility", "Interface") + " -</color>\n";
			Text text9 = this.pointTallyText;
			text5 = text9.text;
			text9.text = string.Concat(new object[]
			{
				text5,
				"<color=white>",
				this.gc.nameDB.GetName(this.abilityChosen, "Item"),
				"</color> | <color=orange>",
				unlock.cost3,
				"</color>\n"
			});
		}
		if (this.traitsChosen.Count > 0)
		{
			Text text10 = this.pointTallyText;
			text10.text = text10.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("Traits", "Interface") + " -</color>\n";
		}
		foreach (Unlock unlock4 in this.traitsChosen)
		{
			Text text11 = this.pointTallyText;
			text11.text += this.gc.nameDB.GetName(unlock4.unlockName, "StatusEffect");
			if (unlock4.cost3 < 0)
			{
				Text text12 = this.pointTallyText;
				text5 = text12.text;
				text12.text = string.Concat(new object[] { text5, " | <color=lime>", unlock4.cost3, "</color>\n" });
			}
			else
			{
				Text text13 = this.pointTallyText;
				text5 = text13.text;
				text13.text = string.Concat(new object[] { text5, " | <color=orange>", unlock4.cost3, "</color>\n" });
			}
		}
		if (this.itemsChosen.Count > 0)
		{
			Text text14 = this.pointTallyText;
			text14.text = text14.text + "\n<color=yellow>- " + this.gc.nameDB.GetName("StartingItems", "Interface") + " -</color>\n";
		}
		foreach (Unlock unlock5 in this.itemsChosen)
		{
			Text text15 = this.pointTallyText;
			text5 = text15.text;
			text15.text = string.Concat(new object[]
			{
				text5,
				this.gc.nameDB.GetName(unlock5.unlockName, "Item"),
				" | <color=orange>",
				unlock5.cost3,
				"</color>"
			});
			Text text16 = this.pointTallyText;
			text16.text += "\n";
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
		this.showingCharacterCreation = true;
		if (this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] != string.Empty && this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] != null)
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
			this.cancelPrompt.gameObject.SetActive(false);
			this.notification.gameObject.SetActive(false);
			this.deletePrompt.gameObject.SetActive(false);
			this.attributesMenu.gameObject.SetActive(false);
			this.loadMenu.gameObject.SetActive(false);
			this.traitsMenu.gameObject.SetActive(false);
			this.itemsMenu.gameObject.SetActive(false);
			this.abilitiesMenu.gameObject.SetActive(false);
			this.dummyAgent = GameObject.Find("DummyAgent").GetComponent<Agent>();
			this.LoadCharacter(this.gc.sessionDataBig.customCharacterSlots[this.slotNumber]);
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
		}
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
		this.attributesMenu.Find("Endurance").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Endurance", "Interface") + " | <color=orange>2</color>";
		this.attributesMenu.Find("Strength").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Strength", "Interface") + " | <color=orange>2</color>";
		this.attributesMenu.Find("Accuracy").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Accuracy", "Interface") + " | <color=orange>2</color>";
		this.attributesMenu.Find("Speed").Find("Text").GetComponent<Text>()
			.text = this.gc.nameDB.GetName("Speed", "Interface") + " | <color=orange>2</color>";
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
		this.totalPoints = 20;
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
		this.detailsTextLoad.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 779f);
		this.detailsTextLoad.GetComponent<RectTransform>().localPosition = new Vector2(0f, -76f);
		this.detailsTextTraits.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 779f);
		this.detailsTextTraits.GetComponent<RectTransform>().localPosition = new Vector2(0f, -76f);
		this.detailsTextItems.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
		this.detailsTextItems.GetComponent<RectTransform>().localPosition = new Vector2(0f, 1f);
		this.detailsTextAbilities.GetComponent<RectTransform>().sizeDelta = new Vector2(557.3f, 473f);
		this.detailsTextAbilities.GetComponent<RectTransform>().localPosition = new Vector2(0f, 1f);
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
		this.twitchCountdownLimit = this.gc.twitchFunctions.twitchCountdownLimit;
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
		this.totalSizeTraits = this.numButtonsTraits * this.yOffset;
		this.totalSizeItems = this.numButtonsItems * this.yOffset;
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
		while ((float)num2 < this.numButtonsTraits)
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
		while ((float)num3 < this.numButtonsItems)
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
		this.cancelPrompt.gameObject.SetActive(false);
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
			this.instructionTextImageLB.gameObject.SetActive(false);
			this.instructionTextImageRB.gameObject.SetActive(false);
			if (this.isPersonal)
			{
				this.instructionText4.text = string.Empty;
				this.instructionTextImage5.gameObject.SetActive(false);
			}
		}
		else
		{
			this.instructionText1.text = string.Empty;
			Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
			Vector3 localPosition2 = this.instructionText2.rectTransform.localPosition;
			Vector3 localPosition3 = this.instructionText3.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition.y, localPosition.z);
			this.instructionText2.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
			this.instructionText3.rectTransform.localPosition = new Vector3(0f, localPosition3.y, localPosition3.z);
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
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
			}
			else
			{
				Unlock scrollingButtonUnlock = myButton.scrollingButtonUnlock;
				if (!scrollingButtonUnlock.unlocked)
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
				else if (!myButton.scrollingHighlighted)
				{
					myButton.scrollingHighlighted = true;
					SpriteState spriteState2 = default(SpriteState);
					spriteState2.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState2;
					this.AddToList("Items", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
				}
				else
				{
					myButton.scrollingHighlighted = false;
					SpriteState spriteState3 = default(SpriteState);
					spriteState3.highlightedSprite = myButton.solidObjectButton;
					myButton.button.spriteState = spriteState3;
					this.RemoveFromList("Items", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
				else if (!myButton.scrollingHighlighted)
				{
					myButton.scrollingHighlighted = true;
					SpriteState spriteState5 = default(SpriteState);
					spriteState5.highlightedSprite = myButton.solidObjectButtonSelected;
					myButton.button.spriteState = spriteState5;
					this.AddToList("Traits", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
				}
				else
				{
					myButton.scrollingHighlighted = false;
					SpriteState spriteState6 = default(SpriteState);
					spriteState6.highlightedSprite = myButton.solidObjectButton;
					myButton.button.spriteState = spriteState6;
					this.RemoveFromList("Traits", myButton.scrollingButtonType);
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
				}
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
		{
			Unlock scrollingButtonUnlock3 = myButton.scrollingButtonUnlock;
			if (!myButton.button.interactable || myButton.myText.text.Contains("??"))
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
			else if (!myButton.scrollingHighlighted)
			{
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
				this.gc.audioHandler.PlayMust(this.agent, "MenuChangeOption");
			}
			else
			{
				this.gc.unlocks.AddNuggets(myButton.scrollingButtonUnlock.cost3);
				myButton.scrollingHighlighted = false;
				SpriteState spriteState9 = default(SpriteState);
				spriteState9.highlightedSprite = myButton.solidObjectButton;
				myButton.button.spriteState = spriteState9;
				this.abilityChosen = string.Empty;
				this.gc.audioHandler.PlayMust(this.agent, "MenuChangeOption");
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
							Text text4 = this.detailsTextTraits;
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
			this.detailsTitleLoad.text = myButton.scrollingButtonType;
			this.detailsImageItems.gameObject.SetActive(false);
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarLoad.value = 1f - this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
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
					Text text10 = this.detailsTextItems;
					text10.text = text10.text + "<color=cyan>" + this.gc.nameDB.GetName("UnlockInHomeBase", "Unlock") + "\n</color>";
				}
				Text text11 = this.detailsTextItems;
				text11.text += this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				if (myButton.scrollingButtonUnlock.unlockName == "ClearAllItems")
				{
					this.detailsImageItems.gameObject.SetActive(false);
				}
				else
				{
					this.detailsImageItems.gameObject.SetActive(true);
				}
				this.detailsImageItems.sprite = Resources.Load<Sprite>(myButton.scrollingButtonUnlock.unlockName);
			}
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarItems.value = 1f - this.yOffset / ((this.numButtonsItems - this.numButtonsOnScreen) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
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
					Text text12 = this.detailsTextTraits;
					text12.text = text12.text + "<color=cyan>" + this.gc.nameDB.GetName("UnlockInHomeBase", "Unlock") + "\n</color>";
				}
				Text text13 = this.detailsTextTraits;
				text13.text += this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				this.detailsImageTraits.gameObject.SetActive(false);
			}
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarTraits.value = 1f - this.yOffset / ((this.numButtonsTraits - this.numButtonsOnScreen) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
			}
		}
		else if (myButton.scrollingButtonUnlock.unlockType == "Ability")
		{
			if (!flag)
			{
				this.detailsTitleAbilities.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockNameType);
				this.detailsTextAbilities.text = this.gc.nameDB.GetName(myButton.scrollingButtonUnlock.unlockName, myButton.scrollingButtonUnlock.unlockDescriptionType);
				this.detailsImageAbilities.gameObject.SetActive(false);
			}
			if (this.agent.controllerType == "Gamepad")
			{
				this.scrollBarAbilities.value = 1f - this.yOffset / ((this.numButtonsAbilities - this.numButtonsOnScreen) * this.yOffset) * ((float)myButton.scrollingButtonNum - (this.numButtonsOnScreen / 2f - 1f));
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
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuChangeOption");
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
							if (this.selectedSpace == "Load")
							{
								this.scrollBarLoad.value -= this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Traits")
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
							if (this.selectedSpace == "Load")
							{
								this.scrollBarLoad.value += this.yOffset / ((this.numButtonsLoad - this.numButtonsOnScreen) * this.yOffset) * 2f;
							}
							else if (this.selectedSpace == "Traits")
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
						if (this.isPersonal)
						{
							this.gc.playerAgent.mainGUI.HideScrollingMenuPersonal();
						}
						else
						{
							this.gc.mainGUI.HideCharacterCreation();
						}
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
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits - 1);
								this.agent.mainGUI.curSelected = this.buttonsTraits[num].GetComponent<Selectable>();
								this.curSelectedTraits = this.agent.mainGUI.curSelected;
								this.curSelectedChildTraits = num;
							}
							else if (this.selectedSpace == "Items")
							{
								num = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems - 1);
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
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits - 1);
								this.agent.mainGUI.curSelected = this.buttonsTraits[num2].GetComponent<Selectable>();
								this.curSelectedTraits = this.agent.mainGUI.curSelected;
								this.curSelectedChildTraits = num2;
							}
							else if (this.selectedSpace == "Items")
							{
								num2 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems - 1);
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
						if (this.selectedSpace == "Load" && this.gc.playerControl.pressButtonDown("UIExtra2", this.agent))
						{
							this.ToggleDeleteMode();
						}
					}
				}
				else if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.playerControl.pressButtonDown("UICancel", this.gc.playerAgent))
					{
						if (this.isPersonal)
						{
							this.gc.playerAgent.mainGUI.HideScrollingMenuPersonal();
						}
						else
						{
							this.gc.mainGUI.HideCharacterCreation();
						}
					}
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
									this.gc.mainGUI.HideCharacterCreation();
								}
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
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsTraits - 1);
										this.agent.mainGUI.curSelected = this.buttonsTraits[num3].GetComponent<Selectable>();
										this.curSelectedTraits = this.agent.mainGUI.curSelected;
										this.curSelectedChildTraits = num3;
									}
									else if (this.selectedSpace == "Items")
									{
										num3 = Mathf.Clamp(this.curSelectedButtonNum + 10, 0, (int)this.numButtonsItems - 1);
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
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsTraits - 1);
										this.agent.mainGUI.curSelected = this.buttonsTraits[num4].GetComponent<Selectable>();
										this.curSelectedTraits = this.agent.mainGUI.curSelected;
										this.curSelectedChildTraits = num4;
									}
									else if (this.selectedSpace == "Items")
									{
										num4 = Mathf.Clamp(this.curSelectedButtonNum - 10, 0, (int)this.numButtonsItems - 1);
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
								if (this.selectedSpace == "Load" && this.gc.playerControl.pressButtonDown("UIExtra2", this.agent))
								{
									this.ToggleDeleteMode();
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

	public void PressedSave()
	{
		bool flag = true;
		if (this.selectedSpace == "Notification" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "CancelPrompt")
		{
			flag = false;
		}
		else if (this.nameChosen == string.Empty || this.nameChosen == null)
		{
			this.OpenNotification("CharacterCreationNoName");
			flag = false;
		}
		else
		{
			for (int i = 40; i < 48; i++)
			{
				if (this.gc.mainGUI.characterSelectScript.slotAgent[i].transform.parent.GetComponent<InvSlot>().characterSelectType == this.nameChosen && i - 40 != this.slotNumber)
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
		if (this.selectedSpace == "Notification" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "CancelPrompt")
		{
			return;
		}
		this.OpenLoad();
	}

	public void PressedImport()
	{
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
		this.previousCurSelectedMainGUI = this.gc.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "CancelPrompt";
		this.gc.menuGUI.curSelected = this.cancelPrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseCancelPrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
		this.cancelPrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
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
		this.previousCurSelectedMainGUI = this.gc.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "SavePrompt";
		this.gc.menuGUI.curSelected = this.savePrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseSavePrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
		this.savePrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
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

	public void OpenLoad()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.loadMenu.gameObject.SetActive(true);
		this.previousSelectedSpace = this.selectedSpace;
		this.previousCurSelectedMainGUI = this.gc.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		if (this.agent.controllerType == "Gamepad")
		{
			this.gc.mainGUI.curSelectedChild = 0;
		}
		this.selectedSpace = "Load";
		if (!Directory.Exists(Application.dataPath + "/Characters/"))
		{
			DirectoryInfo directoryInfo = Directory.CreateDirectory(Application.dataPath + "/Characters/");
		}
		DirectoryInfo directoryInfo2 = new DirectoryInfo(Application.dataPath + "/Characters/");
		DirectoryInfo[] directories = directoryInfo2.GetDirectories();
		this.numButtonsLoad = (float)directories.Length;
		foreach (DirectoryInfo directoryInfo3 in directories)
		{
		}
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
		base.StartCoroutine(this.MakeButtonsVisible2());
		float num = -(this.yOffset / 2f);
		int num2 = 0;
		while ((float)num2 < this.numButtonsLoad)
		{
			GameObject gameObject = this.buttonCacheLoad[num2];
			gameObject.SetActive(true);
			ButtonHelper component = gameObject.GetComponent<ButtonHelper>();
			component.transform.localScale = new Vector3(1f, 1f, 1f);
			component.transform.localPosition = new Vector3(0f, num, 0f);
			component.mainGUI = this.agent.mainGUI;
			component.worldSpaceGUI = this.agent.worldSpaceGUI;
			component.characterCreation = this;
			component.myText.resizeTextForBestFit = true;
			component.scrollingButtonNum = num2;
			component.agent = this.agent;
			component.scrollingButtonUnlock = null;
			component.scrollingButtonItem = null;
			component.scrollingButtonAgentName = string.Empty;
			component.scrollingButtonLevelFeeling = string.Empty;
			component.GetComponent<CanvasGroup>().alpha = 0f;
			this.buttonsLoad.Add(component);
			num -= this.yOffset;
			component.scrollingButtonType = directories[num2].Name.ToString();
			component.myText.text = component.scrollingButtonType;
			component.scrollingHighlighted = false;
			component.scrollingHighlighted2 = false;
			component.scrollingHighlighted3 = false;
			SpriteState spriteState2 = default(SpriteState);
			spriteState2.highlightedSprite = component.solidObjectButton;
			component.button.spriteState = spriteState2;
			component.button.interactable = true;
			num2++;
		}
		if (this.buttonsLoad.Count > 0 && this.agent.controllerType == "Gamepad")
		{
			this.agent.mainGUI.curSelected = this.buttonsLoad[0].GetComponent<Selectable>();
		}
		base.StartCoroutine(this.CantPressButtons());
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
		this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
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
		this.previousCurSelectedMainGUI = this.gc.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "DeletePrompt";
		this.curDeleting = myCurDeleting;
		this.gc.menuGUI.curSelected = this.deletePrompt.Find("NoButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseDeletePrompt()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
		this.deletePrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpaceLoad;
		this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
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
		this.previousCurSelectedMainGUI = this.gc.mainGUI.curSelected;
		this.previousCurSelectedMenuGUI = this.gc.menuGUI.curSelected;
		this.selectedSpace = "Notification";
		this.gc.menuGUI.curSelected = this.notification.Find("OKButton").GetComponent<Selectable>();
		base.StartCoroutine(this.CantPressButtons());
	}

	public void CloseNotification()
	{
		if (this.cantPressButtons)
		{
			return;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CloseMenu");
		this.notification.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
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
			this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
			this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
			this.gc.mainGUI.characterSelectScript.AddCustomCharacter(this.slotNumber);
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
	}

	public void DoLoad(string characterName)
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.LoadCharacter(characterName);
		this.loadMenu.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
	}

	public void DoDelete()
	{
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		this.DeleteCharacterData();
		this.deletePrompt.gameObject.SetActive(false);
		this.selectedSpace = this.previousSelectedSpace;
		this.gc.mainGUI.curSelected = this.previousCurSelectedMainGUI;
		this.gc.menuGUI.curSelected = this.previousCurSelectedMenuGUI;
		this.OpenLoad();
	}

	public void SaveCharacter()
	{
		if (this.gc.serverPlayer)
		{
			try
			{
				bool flag = false;
				if (!Directory.Exists(Application.dataPath + "/Characters/"))
				{
					DirectoryInfo directoryInfo = Directory.CreateDirectory(Application.dataPath + "/Characters/");
				}
				if (!Directory.Exists(Application.dataPath + "/Characters/" + this.nameChosen + "/"))
				{
					DirectoryInfo directoryInfo2 = Directory.CreateDirectory(Application.dataPath + "/Characters/" + this.nameChosen + "/");
				}
				if (!Directory.Exists(Application.dataPath + "/Characters/"))
				{
					Debug.LogError("Could not create directory");
					this.OpenNotification("CantCreateFile");
				}
				else if (!Directory.Exists(Application.dataPath + "/Characters/" + this.nameChosen + "/"))
				{
					Debug.LogError("Could not create directory");
					this.OpenNotification("CantCreateCharacterFile");
				}
				else
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					FileStream fileStream = null;
					if (!File.Exists(string.Concat(new string[]
					{
						Application.dataPath,
						"/Characters/",
						this.nameChosen,
						"/",
						this.nameChosen,
						".dat"
					})))
					{
						flag = true;
						fileStream = File.Create(string.Concat(new string[]
						{
							Application.dataPath,
							"/Characters/",
							this.nameChosen,
							"/",
							this.nameChosen,
							".dat"
						}));
					}
					else
					{
						fileStream = File.Create(Application.dataPath + "/Characters/" + this.nameChosen + "/Temp.dat");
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
					if (this.usedPoints > this.totalPoints)
					{
						saveCharacterData.exceededPoints = true;
					}
					else
					{
						saveCharacterData.exceededPoints = false;
					}
					binaryFormatter.Serialize(fileStream, saveCharacterData);
					fileStream.Close();
					if (!flag)
					{
						File.Replace(Application.dataPath + "/Characters/" + this.nameChosen + "/Temp.dat", string.Concat(new string[]
						{
							Application.dataPath,
							"/Characters/",
							this.nameChosen,
							"/",
							this.nameChosen,
							".dat"
						}), string.Concat(new string[]
						{
							Application.dataPath,
							"/Characters/",
							this.nameChosen,
							"/Backup",
							this.nameChosen,
							".dat"
						}));
					}
					this.gc.sessionDataBig.customCharacterSlots[this.slotNumber] = this.nameChosen;
					this.gc.sessionDataBig.customCharacterSlotsDetails[this.slotNumber] = saveCharacterData;
					this.gc.unlocks.SaveUnlockData();
				}
			}
			catch
			{
				Debug.LogError("Couldn't save character data!");
				this.OpenNotification("CantSaveCharacterData");
			}
		}
	}

	public bool LoadCharacterLight(int slotNum)
	{
		string text = this.gc.sessionDataBig.customCharacterSlots[slotNum];
		this.gc = GameController.gameController;
		if (File.Exists(string.Concat(new string[]
		{
			Application.dataPath,
			"/Characters/",
			text,
			"/",
			text,
			".dat"
		})))
		{
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(string.Concat(new string[]
				{
					Application.dataPath,
					"/Characters/",
					text,
					"/",
					text,
					".dat"
				}), FileMode.Open);
				SaveCharacterData saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
				this.gc.sessionDataBig.customCharacterSlotsDetails[slotNum] = saveCharacterData;
				return true;
			}
			catch
			{
				Debug.LogError("Couldn't load character data!");
			}
			return false;
		}
		return false;
	}

	public void LoadCharacter(string characterName)
	{
		this.gc = GameController.gameController;
		if (File.Exists(string.Concat(new string[]
		{
			Application.dataPath,
			"/Characters/",
			characterName,
			"/",
			characterName,
			".dat"
		})))
		{
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(string.Concat(new string[]
				{
					Application.dataPath,
					"/Characters/",
					characterName,
					"/",
					characterName,
					".dat"
				}), FileMode.Open);
				SaveCharacterData saveCharacterData = (SaveCharacterData)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
				this.nameChosen = saveCharacterData.characterName;
				this.descriptionChosen = saveCharacterData.characterDescription;
				this.bodyType = saveCharacterData.bodyType;
				this.bodyColor = saveCharacterData.bodyColorName;
				this.hairType = saveCharacterData.hairType;
				this.hairColor = saveCharacterData.hairColorName;
				this.facialHair = saveCharacterData.facialHair;
				this.skinColor = saveCharacterData.skinColorName;
				this.legsColor = saveCharacterData.legsColorName;
				this.endurance = saveCharacterData.endurance;
				this.strength = saveCharacterData.strength;
				this.accuracy = saveCharacterData.accuracy;
				this.speed = saveCharacterData.speed;
				this.traitsChosen.Clear();
				this.itemsChosen.Clear();
				foreach (string text in saveCharacterData.traits)
				{
					this.traitsChosen.Add(this.gc.unlocks.GetUnlock(text, "Trait"));
				}
				foreach (string text2 in saveCharacterData.items)
				{
					this.itemsChosen.Add(this.gc.unlocks.GetUnlock(text2, "Item"));
				}
				this.abilityChosen = saveCharacterData.specialAbility;
				this.characterNameField.text = this.nameChosen;
				this.descriptionField.text = this.descriptionChosen;
				this.enduranceTextAmount.text = string.Empty + (this.endurance + 1);
				this.strengthTextAmount.text = string.Empty + (this.strength + 1);
				this.accuracyTextAmount.text = string.Empty + (this.accuracy + 1);
				this.speedTextAmount.text = string.Empty + (this.speed + 1);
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
			catch
			{
				Debug.LogError("Couldn't load character data!");
				this.OpenNotification("CantLoadCharacterData");
			}
		}
	}

	public void DeleteCharacterData()
	{
		string text = this.curDeleting;
		string[] files = Directory.GetFiles(Application.dataPath + "/Characters/" + text + "/");
		for (int i = 0; i < files.Length; i++)
		{
			File.Delete(files[i]);
		}
		Directory.Delete(Application.dataPath + "/Characters/" + text + "/");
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
		if (this.gc.menuGUI.feedbackFormGo == null)
		{
			this.gc.menuGUI.Awake();
		}
		if (this.selectedSpace == "Appearance" || this.selectedSpace == "Attributes" || this.selectedSpace == "BasicDetails" || this.selectedSpace == "CancelPrompt" || this.selectedSpace == "DeletePrompt" || this.selectedSpace == "SavePrompt" || this.selectedSpace == "Notification")
		{
			this.gc.menuGUI.GamepadNavigation();
		}
	}
}
