using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.UI.ControlMapper;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainGUI : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private GameController gc;

	public GameResources gr;

	public Agent agent;

	public GameObject inventory;

	public GameObject invContent;

	public GameObject toolbar;

	public GameObject characterSheet;

	public GameObject questSheet;

	public GameObject bigImage;

	public GameObject setSeed;

	public GameObject bigMessage;

	public GameObject creditsList;

	public GameObject arcadeGUI;

	public GameObject fader;

	public GameObject fader2;

	public Fader faderReal;

	public GameObject faderP1;

	public GameObject faderP1Coop;

	public GameObject faderP2Coop;

	public GameObject faderP1FourPlayer;

	public GameObject faderP2FourPlayer;

	public GameObject faderP3FourPlayer;

	public GameObject faderP4FourPlayer;

	public Fader faderP1Real;

	public Fader faderP1CoopReal;

	public Fader faderP2CoopReal;

	public Fader faderP1FourPlayerReal;

	public Fader faderP2FourPlayerReal;

	public Fader faderP3FourPlayerReal;

	public Fader faderP4FourPlayerReal;

	public GameObject curtains;

	public GameObject characterSelect;

	public GameObject scrollingMenu;

	public GameObject scrollingMenuPersonal;

	public GameObject characterCreation;

	public GameObject dialogueBox;

	public GameObject statsScreen;

	public GameObject skipCutscene;

	public GameObject controlMapper;

	public GameObject controlMapper2;

	public Transform controlMapperCanvas;

	public Transform controlMapper2Canvas;

	public MenuGUI menuGUI;

	public QuestNotification questNotification;

	public ProTip proTip;

	public int mainGUIID;

	public InvInterface invInterface;

	public CharacterSheet characterSheetScript;

	public QuestSheet questSheetScript;

	public CharacterSelect characterSelectScript;

	public ScrollingMenu scrollingMenuScript;

	public ScrollingMenu scrollingMenuPersonalScript;

	public CharacterCreation characterCreationScript;

	public DialogueBox dialogueBoxScript;

	public BigImage bigImageScript;

	public SetSeed setSeedScript;

	public BigMessage bigMessageScript;

	public CreditsList creditsListScript;

	public ArcadeGUI arcadeGUIScript;

	public StatsScreen statsScreenScript;

	public bool overInterface;

	public bool overNonClickableGUI;

	public bool showingInterface;

	public bool showingTarget;

	public bool preventClicks;

	public bool dontHideTarget;

	public bool uiAnims;

	public InvItem targetItem;

	public PlayfieldObject targetObject;

	public List<InvSlot> AllSlots = new List<InvSlot>();

	public Selectable curSelected;

	public int curSelectedChild;

	public Selectable lastSelectedSlot;

	public Selectable lastSelectedPlayerSlot;

	public Selectable lastSelectedPlayerSlotChest;

	public Selectable lastSelectedChestSlot;

	public Transform panelEdgesK;

	public Transform maskPanelEdgesK;

	public Selectable previousCurSelectedCharSelect;

	public bool openedInventory;

	public bool openedQuestSheet;

	public bool openedCharacterSheet;

	public bool openedStatsScreen;

	public bool openedItemButtons;

	public bool openedBigImage;

	public bool openedSetSeed;

	public bool openedBigMessage;

	public bool openedCreditsList;

	public bool openedArcadeGUI;

	public bool openedCharacterSelect;

	public bool openedScrollingMenu;

	public bool openedScrollingMenuPersonal;

	public bool openedCharacterCreation;

	public bool openedDialogueBox;

	public bool openedMinimap;

	public bool openedExtraInfo;

	public bool openedOperatingBar;

	public bool justClosedInventory;

	public bool justClosedQuestSheet;

	public bool justClosedCharacterSheet;

	public bool justClosedCharacterSelectMultiplayer;

	public bool justClosedItemButtons;

	public bool justClosedBigImage;

	public bool justClosedSetSeed;

	public bool justClosedBigMessage;

	public bool justClosedArcadeGUI;

	public bool justClosedCharacterSelect;

	public bool justClosedScrollingMenu;

	public bool justClosedScrollingMenuPersonal;

	public bool justClosedCharacterCreation;

	public bool justClosedDialogueBox;

	public bool justClosedMinimap;

	public bool interfaceAnimPlaying;

	public bool noInterfaceControl;

	public bool noInterfaceControlExternal;

	public bool noGameplayControl;

	public bool fourPlayerNoToolbar;

	public bool startedMainGUICoroutines;

	public bool openedScrollingMenuPersonalSlow;

	public bool foundOriginalPositions;

	public Vector3 inventoryOP;

	public Vector3 toolbarOP;

	public Vector3 panelEdgesOP;

	public bool justOpenedClosedMenuMult;

	public bool closingMenu;

	private float interfaceFadeSpeed = 1f;

	private GameObject lastUseObject;

	public bool justOpenedUseOn;

	public bool doingInitialCharacterSelect;

	public int interfaceAnimsPlaying;

	public PointerEventData PED = new PointerEventData(EventSystem.current);

	public List<RaycastResult> HITS = new List<RaycastResult>();

	public bool alreadyPressing;

	public bool alreadyPressing2;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.fourPlayerNoToolbar = true;
	}

	public void RealAwake()
	{
		if (this.gc.coopMode)
		{
			GameController gameController = this.gc;
			int num = gameController.mainGUICount;
			gameController.mainGUICount = num + 1;
			this.mainGUIID = num;
			if (this.mainGUIID == 0)
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (this.mainGUIID == 1)
			{
				this.agent = this.gc.playerAgent;
			}
		}
		if (this.gc.fourPlayerMode)
		{
			GameController gameController2 = this.gc;
			int num = gameController2.mainGUICount;
			gameController2.mainGUICount = num + 1;
			this.mainGUIID = num;
			if (base.name == "MainGUI")
			{
				this.agent = this.gc.playerAgent;
			}
			else if (base.name == "MainGUI2")
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (base.name == "MainGUI3")
			{
				this.agent = this.gc.playerAgent3;
			}
			else if (base.name == "MainGUI4")
			{
				this.agent = this.gc.playerAgent4;
			}
		}
		this.uiAnims = true;
		this.inventory = base.transform.Find("Inventory").gameObject;
		this.invContent = this.inventory.transform.Find("Mask").transform.Find("InvContent").gameObject;
		if (this.gc.fourPlayerMode)
		{
			this.inventory.transform.Find("Mask").GetComponent<Mask>().enabled = false;
			this.inventory.transform.Find("Mask").GetComponent<Image>().enabled = false;
		}
		this.toolbar = base.transform.Find("Toolbar").gameObject;
		if (!this.foundOriginalPositions)
		{
			this.foundOriginalPositions = true;
			this.inventoryOP = this.inventory.transform.localPosition;
			this.toolbarOP = this.toolbar.transform.localPosition;
			this.panelEdgesOP = this.toolbar.transform.Find("PanelEdgesJ").localPosition;
		}
		else
		{
			this.inventory.transform.localPosition = this.inventoryOP;
			this.toolbar.transform.localPosition = this.toolbarOP;
			this.toolbar.transform.Find("PanelEdgesJ").localPosition = this.panelEdgesOP;
			this.invContent.transform.Find("PanelEdgesJ").gameObject.SetActive(false);
			this.toolbar.transform.Find("Mask").gameObject.SetActive(true);
			base.StartCoroutine(this.HideToolbarLate());
		}
		if (this.agent.controllerTypeSpecific != "Keyboard" || this.gc.fourPlayerMode)
		{
			this.inventory.transform.localPosition = new Vector3(this.inventory.transform.localPosition.x, this.inventory.transform.localPosition.y - 100f, this.inventory.transform.localPosition.z);
			this.invContent.transform.Find("PanelEdgesJ").gameObject.SetActive(true);
			this.toolbar.transform.Find("Mask").gameObject.SetActive(false);
			Transform transform = this.toolbar.transform.Find("PanelEdgesJ").transform;
			if (this.agent == this.gc.playerAgent2)
			{
				transform.localPosition = new Vector3(transform.localPosition.x + 443f, transform.localPosition.y, transform.localPosition.z);
			}
		}
		else
		{
			this.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(false);
		}
		if (this.gc.fourPlayerMode)
		{
			Transform transform2 = this.toolbar.transform.Find("PanelEdgesJ").transform;
			if (this.agent.isPlayer == 1)
			{
				this.toolbar.transform.localPosition = new Vector2(this.toolbar.transform.localPosition.x, 220f);
			}
			else if (this.agent.isPlayer == 2)
			{
				this.toolbar.transform.localPosition = new Vector2(889f, 220f);
				transform2.localPosition = new Vector3(-57f, transform2.localPosition.y, transform2.localPosition.z);
			}
			else if (this.agent == this.gc.playerAgent3)
			{
				this.toolbar.transform.localPosition = new Vector2(this.toolbar.transform.localPosition.x, -290f);
			}
			else if (this.agent == this.gc.playerAgent4)
			{
				this.toolbar.transform.localPosition = new Vector2(889f, -290f);
				transform2.localPosition = new Vector3(-57f, transform2.localPosition.y, transform2.localPosition.z);
			}
		}
		this.characterSheet = base.transform.Find("CharacterSheet").gameObject;
		this.questSheet = GameObject.Find("QuestSheet").gameObject;
		this.bigImage = base.transform.Find("BigImage").gameObject;
		if (this.agent == this.gc.playerAgent)
		{
			this.setSeed = base.transform.Find("SetSeed").gameObject;
		}
		this.bigMessage = GameObject.Find("BigMessage").gameObject;
		this.creditsList = GameObject.Find("CreditsList").gameObject;
		this.arcadeGUI = base.transform.Find("ArcadeGUI").gameObject;
		this.panelEdgesK = this.toolbar.transform.Find("Mask").transform.Find("PanelEdgesK").transform;
		if (this.agent == this.gc.playerAgent)
		{
			this.statsScreen = base.transform.Find("StatsScreen").gameObject;
		}
		else if (this.agent == this.gc.playerAgent2)
		{
			this.statsScreen = GameObject.Find("MainGUI").transform.Find("StatsScreen2").gameObject;
		}
		else if (this.agent == this.gc.playerAgent3)
		{
			this.statsScreen = GameObject.Find("MainGUI").transform.Find("StatsScreen3").gameObject;
		}
		else if (this.agent == this.gc.playerAgent4)
		{
			this.statsScreen = GameObject.Find("MainGUI").transform.Find("StatsScreen4").gameObject;
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			GameObject.Find("MainGUI").transform.Find("StatsScreen2").gameObject.SetActive(false);
			GameObject.Find("MainGUI").transform.Find("StatsScreen3").gameObject.SetActive(false);
			GameObject.Find("MainGUI").transform.Find("StatsScreen4").gameObject.SetActive(false);
		}
		else if (this.gc.coopMode && this.agent.isPlayer == 1)
		{
			GameObject.Find("MainGUI").transform.Find("StatsScreen3").gameObject.SetActive(false);
			GameObject.Find("MainGUI").transform.Find("StatsScreen4").gameObject.SetActive(false);
		}
		else if (this.gc.fourPlayerMode && this.agent.isPlayer == 1 && this.gc.sessionDataBig.threePlayer)
		{
			GameObject.Find("MainGUI").transform.Find("StatsScreen4").gameObject.SetActive(false);
		}
		this.characterSelect = GameObject.Find("CharacterSelectMenu").gameObject;
		this.characterCreation = GameObject.Find("CharacterCreation").gameObject;
		this.scrollingMenu = GameObject.Find("ScrollingMenu").gameObject;
		this.scrollingMenuPersonal = base.transform.Find("ScrollingMenuPersonal").gameObject;
		if (base.name == "MainGUI")
		{
			this.dialogueBox = GameObject.Find("DialogueBox").gameObject;
			GameObject.Find("DialogueBox2").GetComponent<Canvas>().enabled = false;
		}
		this.characterSheetScript = this.characterSheet.GetComponent<CharacterSheet>();
		this.questSheetScript = this.questSheet.GetComponent<QuestSheet>();
		this.bigImageScript = this.bigImage.GetComponent<BigImage>();
		if (this.agent == this.gc.playerAgent)
		{
			this.setSeedScript = this.setSeed.GetComponent<SetSeed>();
			this.setSeedScript.myMainGUI = this;
		}
		this.bigMessageScript = this.bigMessage.GetComponent<BigMessage>();
		this.creditsListScript = this.creditsList.GetComponent<CreditsList>();
		this.arcadeGUIScript = this.arcadeGUI.GetComponent<ArcadeGUI>();
		this.statsScreenScript = this.statsScreen.GetComponent<StatsScreen>();
		this.statsScreenScript.agent = this.agent;
		this.characterSelectScript = this.characterSelect.GetComponent<CharacterSelect>();
		this.scrollingMenuScript = this.scrollingMenu.GetComponent<ScrollingMenu>();
		this.scrollingMenuPersonalScript = this.scrollingMenuPersonal.GetComponent<ScrollingMenu>();
		this.characterCreationScript = this.characterCreation.GetComponent<CharacterCreation>();
		if (base.name == "MainGUI")
		{
			this.dialogueBoxScript = this.dialogueBox.GetComponent<DialogueBox>();
		}
		this.invInterface = this.inventory.GetComponent<InvInterface>();
		if (this.agent.isPlayer == 1 && this.gc.multiplayerMode)
		{
			this.gc.chatLog.gameObject.SetActive(true);
		}
		if (this.agent.isPlayer == 1)
		{
			this.invInterface.tooltip = base.transform.Find("Tooltip").gameObject;
		}
		else
		{
			this.invInterface.tooltip = base.transform.Find("TooltipParentUnder").transform.Find("Tooltip").gameObject;
		}
		this.invInterface.tooltipCanvas = this.invInterface.tooltip.GetComponent<Canvas>();
		this.invInterface.tooltipParentOver = base.transform.Find("TooltipParentOver").transform;
		this.invInterface.tooltipParentUnder = base.transform.Find("TooltipParentUnder").transform;
		this.invInterface.tooltipParentUnderMask = base.transform.Find("TooltipParentUnderMask").transform.Find("TooltipParentUnderMask2").transform;
		this.invInterface.mainGUI = this;
		this.invInterface.gc = this.gc;
		this.invInterface.SetTooltipPosition("LowImmediate", "Under");
		this.invInterface.cursorText = base.transform.Find("CursorTextHolder").transform.Find("CursorText").gameObject;
		this.invInterface.cursorTextCanvas = this.invInterface.cursorText.GetComponent<Canvas>();
		this.invInterface.cursorTextCanvas2 = this.invInterface.cursorText2.GetComponent<Canvas>();
		this.invInterface.cursorTextCanvas3 = this.invInterface.cursorText3.GetComponent<Canvas>();
		this.invInterface.cursorTextCanvas4 = this.invInterface.cursorText4.GetComponent<Canvas>();
		this.invInterface.cursorTextCanvas5 = this.invInterface.cursorText5.GetComponent<Canvas>();
		this.invInterface.cursorTextBackgroundCanvas = this.invInterface.cursorTextBackground.GetComponent<Canvas>();
		this.invInterface.cursorTextBackgroundCanvas2 = this.invInterface.cursorTextBackground2.GetComponent<Canvas>();
		this.invInterface.cursorText.SetActive(true);
		this.invInterface.cursorText2.SetActive(true);
		this.invInterface.cursorText3.SetActive(true);
		this.invInterface.cursorText4.SetActive(true);
		this.invInterface.cursorText5.SetActive(true);
		this.invInterface.cursorTextBackground.SetActive(true);
		this.invInterface.cursorTextBackground2.SetActive(true);
		this.invInterface.cursorTextCanvas.enabled = false;
		this.invInterface.cursorTextCanvas2.enabled = false;
		this.invInterface.cursorTextCanvas3.enabled = false;
		this.invInterface.cursorTextCanvas4.enabled = false;
		this.invInterface.cursorTextCanvas5.enabled = false;
		this.invInterface.cursorTextBackgroundCanvas.enabled = false;
		this.invInterface.cursorTextBackgroundCanvas2.enabled = false;
		this.invInterface.itemButtons = base.transform.Find("ItemButtons").gameObject;
		this.invInterface.draggedItem = base.transform.Find("DraggedItemIcon").gameObject;
		this.invInterface.draggedItemImage = this.invInterface.draggedItem.GetComponent<Image>();
		this.invInterface.draggedItemText = this.invInterface.draggedItem.transform.GetChild(0).GetComponent<Text>();
		this.invInterface.draggedItemCanvas = this.invInterface.draggedItem.GetComponent<Canvas>();
		this.invInterface.invBackground = base.transform.Find("InvBackground").gameObject;
		if (base.name == "MainGUI")
		{
			this.fader = base.transform.Find("Fader").gameObject;
			this.fader.GetComponent<CanvasGroup>().alpha = 1f;
			this.faderReal = this.fader.GetComponent<Fader>();
			this.fader2 = base.transform.Find("Fader2").gameObject;
			this.fader2.GetComponent<CanvasGroup>().alpha = 0f;
			this.fader2.GetComponent<Animator>().Play("FadedIn", -1, 0f);
			if (this.gc.streamingWorld)
			{
				this.faderP1 = GameObject.Find("Dividers").transform.Find("FaderP1").gameObject;
				this.faderP1.GetComponent<CanvasGroup>().alpha = 0f;
				this.faderP1Real = this.faderP1.GetComponent<Fader>();
				this.faderP1.SetActive(true);
				this.faderP1Real.GetComponent<Animator>().Play("FadedIn", -1, 0f);
				this.faderP1Coop = GameObject.Find("Dividers").transform.Find("FaderP1Coop").gameObject;
				this.faderP1Coop.GetComponent<CanvasGroup>().alpha = 0f;
				this.faderP1CoopReal = this.faderP1Coop.GetComponent<Fader>();
				if (this.gc.coopMode)
				{
					this.faderP1Coop.SetActive(true);
				}
				this.faderP1CoopReal.GetComponent<Animator>().Play("FadedIn", -1, 0f);
				this.faderP2Coop = GameObject.Find("Dividers").transform.Find("FaderP2Coop").gameObject;
				this.faderP2Coop.GetComponent<CanvasGroup>().alpha = 0f;
				this.faderP2CoopReal = this.faderP2Coop.GetComponent<Fader>();
				if (this.gc.coopMode)
				{
					this.faderP2Coop.SetActive(true);
				}
				this.faderP2CoopReal.GetComponent<Animator>().Play("FadedIn", -1, 0f);
				this.faderP1FourPlayer = GameObject.Find("Dividers").transform.Find("FaderP1FourPlayer").gameObject;
				this.faderP1FourPlayer.GetComponent<CanvasGroup>().alpha = 0f;
				this.faderP1FourPlayerReal = this.faderP1FourPlayer.GetComponent<Fader>();
				if (this.gc.fourPlayerMode)
				{
					this.faderP1FourPlayer.SetActive(true);
				}
				this.faderP1FourPlayerReal.GetComponent<Animator>().Play("FadedIn", -1, 0f);
				this.faderP2FourPlayer = GameObject.Find("Dividers").transform.Find("FaderP2FourPlayer").gameObject;
				this.faderP2FourPlayer.GetComponent<CanvasGroup>().alpha = 0f;
				this.faderP2FourPlayerReal = this.faderP2FourPlayer.GetComponent<Fader>();
				if (this.gc.fourPlayerMode)
				{
					this.faderP2FourPlayer.SetActive(true);
				}
				this.faderP2FourPlayerReal.GetComponent<Animator>().Play("FadedIn", -1, 0f);
				this.faderP3FourPlayer = GameObject.Find("Dividers").transform.Find("FaderP3FourPlayer").gameObject;
				this.faderP3FourPlayer.GetComponent<CanvasGroup>().alpha = 0f;
				this.faderP3FourPlayerReal = this.faderP3FourPlayer.GetComponent<Fader>();
				if (this.gc.fourPlayerMode)
				{
					this.faderP3FourPlayer.SetActive(true);
				}
				this.faderP3FourPlayerReal.GetComponent<Animator>().Play("FadedIn", -1, 0f);
				this.faderP4FourPlayer = GameObject.Find("Dividers").transform.Find("FaderP4FourPlayer").gameObject;
				this.faderP4FourPlayer.GetComponent<CanvasGroup>().alpha = 0f;
				this.faderP4FourPlayerReal = this.faderP4FourPlayer.GetComponent<Fader>();
				if (this.gc.fourPlayerMode)
				{
					this.faderP4FourPlayer.SetActive(true);
				}
				this.faderP4FourPlayerReal.GetComponent<Animator>().Play("FadedIn", -1, 0f);
			}
			this.curtains = base.transform.Find("Curtains").gameObject;
			this.curtains.GetComponent<CanvasGroup>().alpha = 1f;
			if (this.gc.demoMode)
			{
				this.menuGUI = base.transform.Find("DemoMenu").GetComponent<MenuGUI>();
			}
			else
			{
				this.menuGUI = base.transform.Find("MainMenu").GetComponent<MenuGUI>();
			}
			this.skipCutscene = base.transform.Find("SkipCutscene").gameObject;
			try
			{
				this.questNotification = base.transform.Find("QuestNotification").GetComponent<QuestNotification>();
				this.questNotification.transform.SetParent(GameObject.Find("QuestNotificationInFrontHolder").transform);
			}
			catch
			{
			}
			this.proTip = base.transform.Find("ProTip").GetComponent<ProTip>();
			if (this.gc.mainGUI2 != null)
			{
				this.gc.mainGUI2.menuGUI = this.menuGUI;
			}
			if (this.gc.mainGUI3 != null)
			{
				this.gc.mainGUI3.menuGUI = this.menuGUI;
			}
			if (this.gc.mainGUI4 != null)
			{
				this.gc.mainGUI4.menuGUI = this.menuGUI;
			}
		}
		if (this.agent.isPlayer == 1)
		{
			Color32 color = new Color32(33, 73, 101, byte.MaxValue);
			new Color32(77, 159, byte.MaxValue, byte.MaxValue);
			this.invContent.transform.Find("PanelEdgesJ").GetComponent<Image>().color = color;
			this.toolbar.transform.Find("PanelEdgesJ").GetComponent<Image>().color = color;
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdgesK").GetComponent<Image>().color = color;
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdges").GetComponent<Image>().color = color;
		}
		else if (this.agent.isPlayer == 3)
		{
			Color32 color2 = new Color32(101, 33, 99, byte.MaxValue);
			new Color32(byte.MaxValue, 77, 147, byte.MaxValue);
			this.invContent.transform.Find("PanelEdgesJ").GetComponent<Image>().color = color2;
			this.toolbar.transform.Find("PanelEdgesJ").GetComponent<Image>().color = color2;
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdgesK").GetComponent<Image>().color = color2;
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdges").GetComponent<Image>().color = color2;
		}
		if (this.agent.isPlayer == 4)
		{
			Color32 color3 = new Color32(101, 88, 33, byte.MaxValue);
			new Color32(byte.MaxValue, 199, 77, byte.MaxValue);
			this.invContent.transform.Find("PanelEdgesJ").GetComponent<Image>().color = color3;
			this.toolbar.transform.Find("PanelEdgesJ").GetComponent<Image>().color = color3;
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdgesK").GetComponent<Image>().color = color3;
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdges").GetComponent<Image>().color = color3;
		}
	}

	public void RealAwakeB()
	{
		if (this.gc.coopMode)
		{
			GameController gameController = this.gc;
			int num = gameController.mainGUICount;
			gameController.mainGUICount = num + 1;
			this.mainGUIID = num;
			if (this.mainGUIID == 0)
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (this.mainGUIID == 1)
			{
				this.agent = this.gc.playerAgent;
			}
		}
		if (this.gc.fourPlayerMode)
		{
			GameController gameController2 = this.gc;
			int num = gameController2.mainGUICount;
			gameController2.mainGUICount = num + 1;
			this.mainGUIID = num;
			if (base.name == "MainGUI")
			{
				this.agent = this.gc.playerAgent;
			}
			else if (base.name == "MainGUI2")
			{
				this.agent = this.gc.playerAgent2;
			}
			else if (base.name == "MainGUI3")
			{
				this.agent = this.gc.playerAgent3;
			}
			else if (base.name == "MainGUI4")
			{
				this.agent = this.gc.playerAgent4;
			}
		}
		this.statsScreenScript.agent = this.agent;
	}

	private IEnumerator HideToolbarLate()
	{
		yield return null;
		if (this.gc.fourPlayerMode)
		{
			this.HideToolbar();
		}
		yield break;
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		if (this.agent == null)
		{
			this.agent = this.gc.playerAgent;
		}
		this.HideInventory();
		this.HideCharacterSheet();
		this.HideBigImage();
		this.HideSetSeed();
		this.HideBigMessage();
		this.HideCreditsList();
		if (!this.gc.fourPlayerMode)
		{
			this.HideArcadeGUI();
		}
		this.HideStatsScreen();
		this.HideCharacterSelect();
		this.HideScrollingMenu();
		this.HideScrollingMenuPersonal();
		this.HideCharacterCreation();
		this.HideDialogueBox();
		if (this.gc.fourPlayerMode && this.fourPlayerNoToolbar)
		{
			this.HideToolbar();
		}
		if (this.agent == this.gc.playerAgent)
		{
			this.controlMapper = GameObject.Find("ControlMapper");
			if (!this.gc.consoleVersion)
			{
				this.controlMapperCanvas = this.controlMapper.transform.Find("Canvas").transform;
				this.menuGUI.controlMapper = this.controlMapper.GetComponent<ControlMapper>();
				this.menuGUI.controlMapperCanvas = this.controlMapperCanvas;
			}
			else
			{
				this.controlMapper.gameObject.SetActive(false);
			}
			this.controlMapper2 = GameObject.Find("ControlMapper2");
			this.controlMapper2Canvas = this.controlMapper2.transform.Find("Canvas").transform;
			this.menuGUI.controlMapper2 = this.controlMapper2.GetComponent<ControlMapper>();
			this.menuGUI.controlMapper2Canvas = this.controlMapper2Canvas;
		}
		this.invInterface.HideItemButtons();
		this.invInterface.itemButtons.GetComponent<CanvasGroup>().alpha = 0f;
		this.invInterface.database.invInterface = this.invInterface;
		if (this.agent.controllerTypeSpecific != "Keyboard")
		{
			this.inventory.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.characterSheet.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.bigImage.GetComponent<CanvasGroup>().blocksRaycasts = false;
			if (this.setSeed != null)
			{
				this.setSeed.GetComponent<CanvasGroup>().blocksRaycasts = false;
			}
			this.arcadeGUI.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.toolbar.GetComponent<CanvasGroup>().blocksRaycasts = false;
			this.invInterface.itemButtons.GetComponent<CanvasGroup>().blocksRaycasts = false;
		}
		if (!this.startedMainGUICoroutines)
		{
			base.StartCoroutine(this.TimeIndependentUpdate());
			base.StartCoroutine(this.gc.playerControl.analogNEWSUpdate(this.agent.isPlayer - 1));
			this.startedMainGUICoroutines = true;
		}
		base.StartCoroutine(this.Start2());
		this.targetItem = null;
		if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn" && ((!this.gc.coopMode && !this.gc.fourPlayerMode) || (this.gc.coopMode && (this.gc.splitScreen || this.gc.splitScreenMode != "Split")) || (this.gc.fourPlayerMode && (this.gc.splitScreen || this.gc.splitScreenModeFourPlayer == "Split" || this.gc.sessionDataBig.threePlayer))))
		{
			this.openedMinimap = true;
		}
		else
		{
			this.openedMinimap = false;
			base.StartCoroutine(this.HideInterfaceAnim("Minimap"));
		}
		if (!this.uiAnims)
		{
			RectTransform rectTransform = this.GetInterfaceGO("QuestSheet").GetComponent<RectTransform>();
			rectTransform.anchoredPosition = new Vector3(rectTransform.anchoredPosition.x, 0f);
			rectTransform = this.GetInterfaceGO("Inventory").GetComponent<RectTransform>();
			if (!this.gc.fourPlayerMode)
			{
				if (this.agent.controllerType == "Keyboard")
				{
					rectTransform.anchoredPosition = new Vector3(rectTransform.anchoredPosition.x, -107.3f);
				}
				else
				{
					rectTransform.anchoredPosition = new Vector3(rectTransform.anchoredPosition.x, -7.3f);
				}
			}
			else if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
			{
				rectTransform.anchoredPosition = new Vector3(rectTransform.anchoredPosition.x, 725f);
			}
			else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
			{
				rectTransform.anchoredPosition = new Vector3(rectTransform.anchoredPosition.x, -7.3f);
			}
			rectTransform = this.GetInterfaceGO("CharacterSheet").GetComponent<RectTransform>();
			float num = 340f;
			if (this.gc.fourPlayerMode && this.gc.arcadeMode)
			{
				num = 702f;
			}
			if (this.agent == this.gc.playerAgent || this.agent == this.gc.playerAgent3)
			{
				rectTransform.anchoredPosition = new Vector3(-750f, rectTransform.anchoredPosition.y);
			}
			else if (this.agent == this.gc.playerAgent3 || this.agent == this.gc.playerAgent4)
			{
				rectTransform.anchoredPosition = new Vector3(num, rectTransform.anchoredPosition.y);
			}
			rectTransform = this.GetInterfaceGO("ScrollingMenuPersonal").GetComponent<RectTransform>();
			rectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
			rectTransform = this.GetInterfaceGO("CharacterSelect").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("StatsScreen").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("ItemButtons").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("BigImage").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("SetSeed").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("BigMessage").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("ScrollingMenu").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("CharacterCreation").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("Minimap").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("Chest").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("NPCChest").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("UseOn").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("ObjectButtons").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
			rectTransform = this.GetInterfaceGO("ObjectNameDisplay").GetComponent<RectTransform>();
			rectTransform.localScale = Vector3.one;
		}
	}

	public IEnumerator Start2()
	{
		yield return null;
		this.HideQuestSheet();
		yield break;
	}

	public void RealStartB()
	{
		if (this.agent == null)
		{
			this.agent = this.gc.playerAgent;
		}
		this.invInterface.database.invInterface = this.invInterface;
	}

	public void OnPointerEnter(PointerEventData data)
	{
		if (base.name == "MainGUI")
		{
			this.overInterface = true;
		}
	}

	public void OnPointerExit(PointerEventData data)
	{
		this.overInterface = false;
	}

	public void HideEverything()
	{
		if (this.openedInventory)
		{
			this.HideInventory();
		}
		if (this.openedCharacterSheet)
		{
			this.HideCharacterSheet();
		}
		if (this.openedQuestSheet)
		{
			this.HideQuestSheet();
		}
		if (this.openedBigImage)
		{
			this.HideBigImage();
		}
		if (this.openedSetSeed)
		{
			this.HideSetSeed();
		}
		if (this.openedBigMessage)
		{
			this.HideBigMessage();
		}
		if (this.openedCharacterSelect)
		{
			this.HideCharacterSelect();
		}
		if (this.openedScrollingMenu)
		{
			this.HideScrollingMenu();
		}
		if (this.openedScrollingMenuPersonal)
		{
			this.HideScrollingMenuPersonal();
		}
		if (this.openedCharacterCreation)
		{
			this.HideCharacterCreation();
		}
		this.showingInterface = false;
	}

	public void ToggleInventory()
	{
		if (!this.agent.dead && !this.agent.ghost && !this.gc.playerControl.cantPressButtons && this.gc.levelType != "HomeBase" && !this.agent.isHoisting)
		{
			if (this.openedInventory)
			{
				this.HideInventory();
				return;
			}
			this.ShowInventory();
		}
	}

	public void ToggleCharacterSheet()
	{
		if (!this.agent.dead && !this.agent.ghost && !this.gc.playerControl.cantPressButtons && this.gc.levelType != "HomeBase")
		{
			if (this.openedCharacterSheet)
			{
				this.HideCharacterSheet();
				return;
			}
			this.ShowCharacterSheet();
		}
	}

	public void ToggleQuestSheet()
	{
		if (!this.agent.dead && (!this.agent.ghost || (!this.gc.coopMode && !this.gc.fourPlayerMode)) && !this.gc.playerControl.cantPressButtons && this.gc.levelType != "HomeBase")
		{
			if (this.openedQuestSheet)
			{
				this.HideQuestSheet();
				return;
			}
			this.ShowQuestSheet(null);
		}
	}

	public void ToggleFromButton(string myButton)
	{
		bool flag = true;
		if (this.questSheetScript.canvasEnabled && this.questSheetScript.openedByPlayer != null && (this.questSheetScript.openedByPlayer == this.gc.playerAgent2 || this.questSheetScript.openedByPlayer == this.gc.playerAgent3 || this.questSheetScript.openedByPlayer == this.gc.playerAgent4))
		{
			flag = false;
		}
		if (flag && myButton != null)
		{
			if (myButton == "Inventory")
			{
				this.ToggleInventory();
				return;
			}
			if (myButton == "CharacterSheet")
			{
				this.ToggleCharacterSheet();
				return;
			}
			if (!(myButton == "QuestSheet"))
			{
				return;
			}
			this.ToggleQuestSheet();
		}
	}

	public void ShowMainMenu()
	{
		if (!this.gc.proTip.protipOnScreen)
		{
			this.HideExtraInfoAndMinimap();
			this.menuGUI.OpenMainMenu();
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "OpenMenu");
		}
	}

	public void HideMainMenu()
	{
		this.menuGUI.CloseMainMenu();
	}

	public IEnumerator JustOpenedClosedMenuYield(bool isOpen)
	{
		this.justOpenedClosedMenuMult = true;
		yield return null;
		this.justOpenedClosedMenuMult = false;
		if (!isOpen)
		{
			this.menuGUI.onMenu = false;
		}
		yield break;
	}

	public IEnumerator ClosingMenu()
	{
		this.closingMenu = true;
		yield return new WaitForSeconds(0.1f);
		if (!this.menuGUI.titleScreen)
		{
			this.menuGUI.onMenu = false;
		}
		this.closingMenu = false;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent.localPlayer && agent.interactionHelper.gameObject.activeSelf && agent.interactionHelper.boxCollider2D.size.x == 0.98f)
			{
				agent.interactionHelper.boxCollider2D.size = new Vector2(1.7f, 1.7f);
				agent.interactionHelper.boxCollider2D.size = new Vector2(0.98f, 0.98f);
				agent.interactionHelper.StartCoroutine(agent.interactionHelper.RefreshMe());
			}
		}
		yield break;
	}

	public void ShowInventory()
	{
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		if (this.agent.controllerType != "Keyboard")
		{
			if ((this.agent.worldSpaceGUI.openedUseOn || this.agent.worldSpaceGUI.openedObjectButtons) && !this.justOpenedUseOn && !this.agent.worldSpaceGUI.openedChest2)
			{
				this.agent.worldSpaceGUI.interactionObject.GetComponent<PlayfieldObject>().StopInteraction();
			}
			this.HideEverything();
			this.agent.worldSpaceGUI.HideEverything2();
		}
		else
		{
			this.invInterface.HideTooltip();
			if (this.openedQuestSheet)
			{
				this.HideQuestSheet();
			}
			if (this.openedCharacterSheet)
			{
				this.HideCharacterSheet();
			}
			if (this.openedBigImage)
			{
				this.HideBigImage();
			}
			if (this.openedSetSeed)
			{
				this.HideSetSeed();
			}
			if (this.agent.worldSpaceGUI.openedObjectButtons && this.agent.worldSpaceGUI.openedChest2)
			{
				this.agent.worldSpaceGUI.HideObjectButtons();
			}
			else if ((this.agent.worldSpaceGUI.openedUseOn || this.agent.worldSpaceGUI.openedObjectButtons) && !this.justOpenedUseOn)
			{
				this.agent.worldSpaceGUI.interactionObject.GetComponent<PlayfieldObject>().StopInteraction();
			}
		}
		if (!this.dontHideTarget)
		{
			this.agent.mainGUI.invInterface.HideTarget();
		}
		if (this.agent.controllerType != "Keyboard" && this.agent.mainGUI.invInterface.draggedInvItem != null)
		{
			this.agent.mainGUI.invInterface.PutDraggedItemBack();
		}
		this.invContent.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.invContent.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.invInterface.UpdateInvInterface();
		if (this.curSelected == null || this.curSelected.name == "TakeAllButton" || this.lastSelectedSlot == null)
		{
			if (this.lastSelectedPlayerSlot != null)
			{
				this.curSelected = this.lastSelectedPlayerSlot;
			}
			else
			{
				this.curSelected = this.invInterface.Slots[20].GetComponent<Selectable>();
			}
		}
		else if (this.lastSelectedSlot.GetComponent<InvSlot>().slotType == "Chest" || this.lastSelectedSlot.GetComponent<InvSlot>().slotType == "NPCChest")
		{
			if (this.lastSelectedPlayerSlot != null)
			{
				this.curSelected = this.lastSelectedPlayerSlot;
			}
			else
			{
				this.curSelected = this.invInterface.Slots[20].GetComponent<Selectable>();
			}
		}
		else
		{
			this.curSelected = this.lastSelectedSlot;
		}
		this.lastSelectedPlayerSlotChest = null;
		this.lastSelectedChestSlot = null;
		this.invInterface.transparentInventory = false;
		this.openedInventory = true;
		base.StartCoroutine(this.ShowInterfaceAnim("Inventory"));
		if (this.gc.pauseOnMenus)
		{
			base.StartCoroutine(this.invInterface.inventoryCoroutine());
		}
		if (this.gc.fourPlayerMode)
		{
			this.HideToolbarAndOtherInfo();
		}
		else if (this.agent.controllerType != "Keyboard")
		{
			this.HideToolbar();
		}
		this.invInterface.SetTooltipPosition("High", "Under");
	}

	public IEnumerator ShowInventory2()
	{
		CanvasGroup myCanvasGroup = this.inventory.GetComponent<CanvasGroup>();
		RectTransform myRectTransform = this.inventory.GetComponent<RectTransform>();
		while (myCanvasGroup.alpha < 1f && this.openedInventory)
		{
			myRectTransform.localScale = new Vector3(myRectTransform.localScale.x + 0.0375f, myRectTransform.localScale.y + 0.0375f, 1f);
			myCanvasGroup.alpha += 0.15f;
			yield return null;
		}
		if (this.openedInventory)
		{
			this.invContent.GetComponent<Canvas>().enabled = true;
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.invContent.GetComponent<GraphicRaycaster>().enabled = true;
			}
		}
		yield break;
	}

	public void HideInventory()
	{
		if (this.agent.worldSpaceGUI.openedUseOn)
		{
			PlayfieldObject component = this.agent.worldSpaceGUI.intObject.GetComponent<PlayfieldObject>();
			this.HideUseOnInventory();
			try
			{
				if (!this.agent.isOperating)
				{
					component.interactingAgent = this.agent;
					component.StopInteraction();
					if (!this.gc.serverPlayer)
					{
						Debug.Log("CmdStopInteract " + ((this != null) ? this.ToString() : null));
						if (component.simpleObject)
						{
							this.agent.objectMult.CallCmdStopInteractSimpleObject(component.tr.position);
						}
						else
						{
							this.agent.objectMult.CallCmdStopInteract(component.objectNetID);
						}
					}
				}
			}
			catch
			{
				Debug.LogError("Failed StopInteraction");
			}
		}
		Debug.Log(string.Concat(new string[]
		{
			"HideInventory Sound Debug: ",
			this.openedInventory.ToString(),
			" - ",
			this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface").ToString(),
			" - ",
			this.gc.audioHandler.soundsPlayingRecently.Contains("BeginCombine").ToString(),
			" - ",
			this.gc.audioHandler.soundsPlayingRecently.Contains("SelectItem").ToString(),
			" - ",
			this.gc.audioHandler.soundsPlayingRecently.Contains("TakeMoney").ToString(),
			" - ",
			this.gc.audioHandler.soundsPlayingRecently.Contains("BuyItem").ToString()
		}));
		if (this.openedInventory && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface") && !this.gc.audioHandler.soundsPlayingRecently.Contains("BeginCombine") && !this.gc.audioHandler.soundsPlayingRecently.Contains("SelectItem") && !this.gc.audioHandler.soundsPlayingRecently.Contains("TakeMoney") && !this.gc.audioHandler.soundsPlayingRecently.Contains("BuyItem"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (this.agent.worldSpaceGUI.openedChest || this.agent.worldSpaceGUI.openedNPCChest)
		{
			if (this.agent.worldSpaceGUI.openedChest)
			{
				this.agent.worldSpaceGUI.HideChest(this.agent);
			}
			if (this.agent.worldSpaceGUI.openedNPCChest)
			{
				this.agent.worldSpaceGUI.HideNPCChest(this.agent);
			}
			try
			{
				this.invInterface.chestDatabase.objectReal.StopInteraction();
			}
			catch
			{
			}
			try
			{
				this.invInterface.chestDatabase.agent.StopInteraction();
			}
			catch
			{
			}
		}
		if (this.targetItem != null && this.targetItem.itemType == "Combine")
		{
			this.invInterface.HideTarget();
			this.invInterface.DirtySlots();
		}
		for (int i = 0; i < this.AllSlots.Count; i++)
		{
			InvSlot invSlot = this.AllSlots[i];
			if (invSlot.overSlot && (invSlot.slotType == "Player" || invSlot.slotType == "Chest" || invSlot.slotType == "NPCChest"))
			{
				invSlot.ExitSlot();
			}
		}
		if (this.openedItemButtons)
		{
			this.invInterface.HideItemButtons();
		}
		if (this.agent.controllerType != "Keyboard")
		{
			this.invInterface.HideTooltip();
			try
			{
				this.invInterface.PutDraggedItemBack();
			}
			catch
			{
			}
		}
		this.openedInventory = false;
		if (!this.justClosedInventory)
		{
			this.justClosedInventory = true;
			base.StartCoroutine(this.HideInterfaceAnim("Inventory"));
		}
		if (this.gc.fourPlayerMode && !this.gc.mainGUI.questNotification.gameIsOver)
		{
			this.ShowToolbarAndOtherInfo();
		}
		else if (this.agent.controllerType != "Keyboard")
		{
			this.ShowToolbar();
		}
		this.invInterface.SetTooltipPosition("Low", "Under");
	}

	public IEnumerator HideInventory2()
	{
		CanvasGroup myCanvasGroup = this.inventory.GetComponent<CanvasGroup>();
		RectTransform myRectTransform = this.inventory.GetComponent<RectTransform>();
		while (myCanvasGroup.alpha > 0f && !this.openedInventory)
		{
			myRectTransform.localScale = new Vector3(myRectTransform.transform.localScale.x - 0.0375f, myRectTransform.transform.localScale.y - 0.0375f, 1f);
			myCanvasGroup.alpha -= 0.15f;
			yield return null;
		}
		if (!this.openedInventory)
		{
			this.invContent.GetComponent<Canvas>().enabled = false;
			this.invContent.GetComponent<GraphicRaycaster>().enabled = false;
		}
		yield break;
	}

	public IEnumerator HideInventory3()
	{
		yield return new WaitForSeconds(1f / this.interfaceFadeSpeed);
		this.invContent.GetComponent<Canvas>().enabled = false;
		this.invContent.GetComponent<GraphicRaycaster>().enabled = false;
		yield break;
	}

	public void ShowToolbar()
	{
		this.toolbar.transform.Find("ToolbarSlot (0)").gameObject.SetActive(true);
		this.toolbar.transform.Find("ToolbarSlot (1)").gameObject.SetActive(true);
		this.toolbar.transform.Find("ToolbarSlot (2)").gameObject.SetActive(true);
		this.toolbar.transform.Find("ToolbarSlot (3)").gameObject.SetActive(true);
		this.toolbar.transform.Find("ToolbarSlot (4)").gameObject.SetActive(true);
		if (this.agent.controllerType == "Keyboard" && this.gc.fourPlayerMode && this.fourPlayerNoToolbar)
		{
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdges").gameObject.SetActive(true);
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdgesK").gameObject.SetActive(true);
		}
		this.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(true);
	}

	public void HideToolbar()
	{
		this.toolbar.transform.Find("ToolbarSlot (0)").gameObject.SetActive(false);
		this.toolbar.transform.Find("ToolbarSlot (1)").gameObject.SetActive(false);
		this.toolbar.transform.Find("ToolbarSlot (2)").gameObject.SetActive(false);
		this.toolbar.transform.Find("ToolbarSlot (3)").gameObject.SetActive(false);
		this.toolbar.transform.Find("ToolbarSlot (4)").gameObject.SetActive(false);
		if (this.agent.controllerType == "Keyboard" && this.gc.fourPlayerMode && this.fourPlayerNoToolbar)
		{
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdges").gameObject.SetActive(false);
			this.toolbar.transform.Find("Mask").transform.Find("PanelEdgesK").gameObject.SetActive(false);
		}
		this.toolbar.transform.Find("PanelEdgesJ").gameObject.SetActive(false);
	}

	public void ShowToolbarAndOtherInfo()
	{
		if (this.gc.loadComplete && (this.arcadeGUIScript.gameState == "InGame" || !this.gc.arcadeMode))
		{
			this.agent.inventory.buffDisplay.GetComponent<CanvasGroup>().alpha = 1f;
			this.agent.healthBar.GetComponent<CanvasGroup>().alpha = 1f;
			this.agent.healthBar.face.GetComponent<CanvasGroup>().alpha = 1f;
			this.agent.healthBar.healthText.GetComponent<CanvasGroup>().alpha = 1f;
			this.agent.statusEffects.myStatusEffectDisplay.go.SetActive(true);
			if (this.gc.coopMode)
			{
				this.agent.skillBar.GetComponent<CanvasGroup>().alpha = 1f;
				this.agent.skillBar.skillBarLevelNum.GetComponent<CanvasGroup>().alpha = 1f;
				this.agent.skillBar.skillText.GetComponent<CanvasGroup>().alpha = 1f;
			}
		}
	}

	public void HideToolbarAndOtherInfo()
	{
		if (this.gc.loadComplete)
		{
			if (this.gc.fourPlayerMode)
			{
				this.HideToolbar();
			}
			this.agent.inventory.buffDisplay.GetComponent<CanvasGroup>().alpha = 0f;
			this.agent.healthBar.GetComponent<CanvasGroup>().alpha = 0f;
			this.agent.healthBar.face.GetComponent<CanvasGroup>().alpha = 0f;
			this.agent.healthBar.healthText.GetComponent<CanvasGroup>().alpha = 0f;
			this.agent.skillBar.GetComponent<CanvasGroup>().alpha = 0f;
			this.agent.skillBar.skillBarLevelNum.GetComponent<CanvasGroup>().alpha = 0f;
			this.agent.skillBar.skillText.GetComponent<CanvasGroup>().alpha = 0f;
			this.agent.statusEffects.myStatusEffectDisplay.go.SetActive(false);
		}
	}

	public void ShowUseOnInventory(GameObject go, Agent interactingAgent, string useOnType)
	{
		this.justOpenedUseOn = true;
		this.ShowInventory();
		for (int i = 0; i < this.invInterface.Slots.Count; i++)
		{
			this.invInterface.Slots[i].formerSlotType = this.invInterface.Slots[i].slotType;
			this.invInterface.Slots[i].formerToolbarNumText = this.invInterface.Slots[i].toolbarNumText.text;
			if (this.invInterface.Slots[i].slotType == "Toolbar")
			{
				this.invInterface.Slots[i].tr.Find("ToolbarSlotNum").gameObject.SetActive(false);
			}
			if (i >= 20 && i < 25)
			{
				this.invInterface.Slots[i].tr.Find("ToolbarArrowImage").gameObject.SetActive(false);
			}
			this.invInterface.Slots[i].slotType = "UseOn";
			this.invInterface.Slots[i].slotTypeUseOn = true;
			this.invInterface.Slots[i].slotTypeToolbar = false;
			this.invInterface.Slots[i].slotTypePlayer = false;
			this.invInterface.Slots[i].slotTypeNPCChest = false;
			this.invInterface.Slots[i].slotTypeChest = false;
			this.invInterface.Slots[i].slotTypeCharacterSelect = false;
			this.invInterface.Slots[i].slotTypeUseOn = false;
			this.invInterface.Slots[i].objectReal = go.GetComponent<ObjectReal>();
		}
		this.agent.worldSpaceGUI.openedUseOn = true;
		this.lastUseObject = go;
		this.invInterface.useOnType = useOnType;
		interactingAgent.mainGUI.invInterface.UpdateInvInterface();
		this.agent.worldSpaceGUI.intObject = go;
		go.GetComponent<PlayfieldObject>().interactingAgent = this.agent;
		go.GetComponent<PlayfieldObject>().someoneInteracting = true;
		this.agent.statusEffects.TempExitBox();
		this.agent.statusEffects.RemoveInvisibleLimited();
		this.agent.interactionHelper.interactionObject = this.lastUseObject.GetComponent<PlayfieldObject>().objectSprite.gameObject;
		this.agent.interactionHelper.interactionAgent = this.lastUseObject.GetComponent<Agent>();
		this.agent.interactionHelper.interactionObjectReal = this.lastUseObject.GetComponent<ObjectReal>();
	}

	public void HideUseOnInventory()
	{
		for (int i = 0; i < this.invInterface.Slots.Count; i++)
		{
			this.invInterface.Slots[i].slotType = this.invInterface.Slots[i].formerSlotType;
			this.invInterface.Slots[i].toolbarNumText.text = this.invInterface.Slots[i].formerToolbarNumText;
			if (this.invInterface.Slots[i].formerSlotType == "Toolbar")
			{
				this.invInterface.Slots[i].slotTypeToolbar = true;
			}
			else if (this.invInterface.Slots[i].formerSlotType == "Player")
			{
				this.invInterface.Slots[i].slotTypePlayer = true;
			}
			else if (this.invInterface.Slots[i].formerSlotType == "NPCChest")
			{
				this.invInterface.Slots[i].slotTypeNPCChest = true;
			}
			else if (this.invInterface.Slots[i].formerSlotType == "Chest")
			{
				this.invInterface.Slots[i].slotTypeChest = true;
			}
			else if (this.invInterface.Slots[i].formerSlotType == "CharacterSelect")
			{
				this.invInterface.Slots[i].slotTypeCharacterSelect = true;
			}
			else if (this.invInterface.Slots[i].formerSlotType == "QuestItem")
			{
				this.invInterface.Slots[i].slotTypeQuestItem = true;
			}
			else
			{
				this.invInterface.Slots[i].slotTypePlayer = true;
			}
			this.invInterface.Slots[i].slotTypeUseOn = false;
			if (this.invInterface.Slots[i].formerSlotType == "Toolbar")
			{
				if (this.agent.controllerType == "Keyboard")
				{
					this.invInterface.Slots[i].toolbarNumText.gameObject.SetActive(true);
				}
			}
			else if (this.agent.controllerType != "Keyboard" && i >= 20 && i < 24)
			{
				this.invInterface.Slots[i].tr.Find("ToolbarArrowImage").gameObject.SetActive(true);
			}
			this.invInterface.Slots[i].previousPrice = -1;
			if (this.invInterface.Slots[i].slotType == "Player")
			{
				this.invInterface.Slots[i].toolbarNumText.gameObject.SetActive(false);
			}
		}
		this.agent.worldSpaceGUI.openedUseOn = false;
		this.agent.worldSpaceGUI.interactionObject = null;
		this.invInterface.justPressedAttackOnInterface = true;
		if (this.agent.isOperating)
		{
			this.lastUseObject.GetComponent<PlayfieldObject>().interactingAgent = this.agent;
			this.lastUseObject.GetComponent<PlayfieldObject>().someoneInteracting = true;
			this.agent.interactionHelper.interactionObject = this.lastUseObject.GetComponent<PlayfieldObject>().objectSprite.gameObject;
		}
		else
		{
			this.lastUseObject.GetComponent<PlayfieldObject>().interactingAgent = null;
			this.lastUseObject.GetComponent<PlayfieldObject>().someoneInteracting = true;
			this.agent.interactionHelper.interactionObject = null;
			this.agent.interactionHelper.interactionAgent = null;
			this.agent.interactionHelper.interactionObjectReal = null;
			this.agent.interactionHelper.clientInteracting = false;
			this.agent.worldSpaceGUI.HideObjectNameDisplay();
		}
		this.gc.mainGUI.invInterface.DirtySlots();
	}

	public void ShowCharacterSheet()
	{
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		this.HideEverything();
		this.agent.worldSpaceGUI.HideEverything();
		this.characterSheet.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.characterSheet.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.characterSheetScript.scrollRect.enabled = true;
		if (this.characterSheetScript.statsScreen != null)
		{
			this.characterSheetScript.statsScreen.scrollRect.enabled = true;
		}
		this.characterSheetScript.UpdateStats();
		this.openedCharacterSheet = true;
		this.characterSheetScript.scrollBar.size = 0.333f;
		if (this.gc.fourPlayerMode)
		{
			this.HideToolbarAndOtherInfo();
		}
		base.StartCoroutine(this.ShowInterfaceAnim("CharacterSheet"));
	}

	public void HideCharacterSheet()
	{
		if (this.openedCharacterSheet && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (this.gc.levelType == "Tutorial" && this.openedCharacterSheet)
		{
			this.gc.tutorial.OpenedInterface("CharacterSheet");
		}
		this.openedCharacterSheet = false;
		if (this.gc.fourPlayerMode && !this.gc.mainGUI.questNotification.gameIsOver)
		{
			this.ShowToolbarAndOtherInfo();
		}
		if (!this.justClosedCharacterSheet)
		{
			this.justClosedCharacterSheet = true;
			base.StartCoroutine(this.HideInterfaceAnim("CharacterSheet"));
		}
	}

	public void ShowQuestSheet(Agent questGiver)
	{
		if (this.gc.mainGUI.questNotification.showingSoon && !this.gc.multiplayerMode)
		{
			return;
		}
		if (questGiver == null)
		{
			this.HideEverything();
			this.agent.worldSpaceGUI.HideEverything();
		}
		else
		{
			this.HideInventory();
			this.HideCharacterSheet();
			this.HideBigImage();
		}
		this.questSheetScript.canvas.enabled = true;
		this.questSheetScript.canvasEnabled = true;
		this.questSheetScript.timeOnQuestSheet = 0;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.questSheetScript.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.questSheetScript.openedByPlayer = this.agent;
		this.questSheetScript.lastOpenedByPlayer = this.agent;
		this.questSheetScript.questSlotBig.GetQuestInfo();
		this.questSheetScript.SetupInstructionText();
		this.questSheetScript.UpdateQuest();
		if (this.gc.multiplayerMode)
		{
			this.questSheetScript.StartCoroutine(this.questSheetScript.UpdateQuestRealTime());
		}
		if (this.agent.bigQuest == "" || this.agent.bigQuest == null)
		{
			this.questSheetScript.questSlot[3].GetComponent<RectTransform>().localPosition = new Vector2(681f, 87f);
		}
		else
		{
			this.questSheetScript.questSlot[3].GetComponent<RectTransform>().localPosition = new Vector2(681f, -270f);
		}
		this.curSelected = this.questSheetScript.SelectActionButton();
		this.invInterface.HideTarget();
		if (this.agent.controllerType == "Keyboard")
		{
			this.invInterface.PutDraggedItemBack();
			this.invInterface.HideCursorText();
		}
		else
		{
			this.invInterface.HideThrownItem();
		}
		this.openedQuestSheet = true;
		this.openedMinimap = false;
		base.StartCoroutine(this.ShowInterfaceAnim("QuestSheet"));
		base.StartCoroutine(this.HideInterfaceAnim("Minimap"));
		base.StartCoroutine(this.questSheetScript.questSheetCoroutine());
		if (this.agent.controllerType != "Keyboard" && this.agent.localPlayer)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard" && (this.gc.coopMode || this.gc.fourPlayerMode))
			{
				this.gc.SetCursorVisible(false);
			}
			this.invInterface.interfaceTarget.gameObject.SetActive(true);
			base.StartCoroutine(this.invInterface.interfaceTarget.UpdateCoroutine());
		}
		this.HideExtraInfoAndMinimap();
		if (!this.gc.serverPlayer && this.gc.loadComplete)
		{
			this.agent.objectMult.CallCmdOpenQuestSheet();
		}
		this.gc.mainGUI.invInterface.DirtySlots();
	}

	public void HeldExtraInfo()
	{
		if (this.openedCharacterCreation || this.openedCharacterSelect)
		{
			return;
		}
		this.ShowMinimap();
		if (!this.openedExtraInfo)
		{
			bool flag = true;
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen)
			{
				if (this.gc.playerAgent.mainGUI.openedExtraInfo || this.gc.playerAgent2.mainGUI.openedExtraInfo)
				{
					flag = false;
				}
				if (this.gc.fourPlayerMode && (this.gc.playerAgent3.mainGUI.openedExtraInfo || this.gc.playerAgent4.mainGUI.openedExtraInfo))
				{
					flag = false;
				}
			}
			if (flag)
			{
				this.openedExtraInfo = true;
				this.gc.spawnerMain.SpawnAllObjectInfo(this.agent);
				this.gc.tutorial.OpenedInterface("ObjectInfo");
				return;
			}
		}
		else
		{
			this.gc.spawnerMain.SpawnAllObjectInfo(this.agent);
		}
	}

	public void ShowMinimap()
	{
		if (!this.gc.mainGUI.openedMinimap && (this.gc.sessionDataBig.minimapSetting != "AlwaysOn" || (this.gc.coopMode && !this.gc.splitScreen && (!(this.gc.splitScreenMode == "Split") || !(this.gc.ghostPlayer == null))) || (this.gc.fourPlayerMode && !this.gc.sessionDataBig.threePlayer && !this.gc.splitScreen && (!(this.gc.splitScreenModeFourPlayer == "Split") || !(this.gc.ghostPlayer == null)))) && this.gc.levelType != "HomeBase")
		{
			this.gc.mainGUI.openedMinimap = true;
			this.gc.minimap.go.SetActive(true);
			this.gc.mainGUI.StartCoroutine(this.gc.mainGUI.ShowInterfaceAnim("Minimap"));
		}
	}

	public void HideMinimap(bool teleportClose)
	{
		if (this.gc.mainGUI.openedMinimap && (this.gc.sessionDataBig.minimapSetting != "AlwaysOn" || (this.gc.coopMode && !this.gc.splitScreen && (!(this.gc.splitScreenMode == "Split") || !(this.gc.ghostPlayer == null))) || (this.gc.fourPlayerMode && !this.gc.sessionDataBig.threePlayer && !this.gc.splitScreen && (!(this.gc.splitScreenModeFourPlayer == "Split") || !(this.gc.ghostPlayer == null)))))
		{
			bool flag = true;
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen)
			{
				if (this.gc.playerAgent.controllerType == "Keyboard")
				{
					if (this.gc.playerControl.pressedExtraInfo)
					{
						flag = false;
					}
				}
				else if (this.gc.playerControl.rewiredPlayer[0].GetButton(this.gc.playerControl.interactStr[0]))
				{
					flag = false;
				}
				if (this.gc.playerControl.rewiredPlayer[1].GetButton(this.gc.playerControl.interactStr[1]))
				{
					flag = false;
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.gc.playerControl.rewiredPlayer[2].GetButton(this.gc.playerControl.interactStr[2]))
					{
						flag = false;
					}
					if (this.gc.playerControl.rewiredPlayer[3].GetButton(this.gc.playerControl.interactStr[3]))
					{
						flag = false;
					}
				}
			}
			if (teleportClose)
			{
				if (this.gc.mainGUI.openedExtraInfo)
				{
					flag = false;
				}
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.mainGUI2.openedExtraInfo)
					{
						flag = false;
					}
					if (this.gc.fourPlayerMode)
					{
						if (this.gc.mainGUI3.openedExtraInfo)
						{
							flag = false;
						}
						if (this.gc.mainGUI4.openedExtraInfo)
						{
							flag = false;
						}
					}
				}
			}
			if (flag)
			{
				this.gc.mainGUI.openedMinimap = false;
				this.gc.mainGUI.StartCoroutine(this.gc.mainGUI.HideInterfaceAnim("Minimap"));
			}
		}
	}

	public void ReleasedExtraInfo()
	{
		this.HideMinimap(false);
		if (this.openedExtraInfo)
		{
			this.openedExtraInfo = false;
			this.gc.spawnerMain.RemoveAllObjectInfo(this.agent);
		}
	}

	public void HideExtraInfoAndMinimap()
	{
		if (this.gc.sessionDataBig.minimapSetting != "AlwaysOn" || this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.mainGUI.openedExtraInfo = false;
			if (this.gc.mainGUI2 != null)
			{
				this.gc.mainGUI2.openedExtraInfo = false;
			}
			this.gc.playerControl.pressedInteractTime[0] = 0f;
			this.gc.playerControl.pressedInteractTime[1] = 0f;
			if ((!this.gc.coopMode || (!this.gc.splitScreen && (!(this.gc.splitScreenMode == "Split") || !(this.gc.ghostPlayer == null)))) && (!this.gc.fourPlayerMode || (!this.gc.sessionDataBig.threePlayer && !this.gc.splitScreen && !(this.gc.splitScreenModeFourPlayer == "Split"))))
			{
				this.gc.mainGUI.openedMinimap = false;
				this.gc.mainGUI.StartCoroutine(this.HideInterfaceAnim("Minimap"));
			}
			this.gc.spawnerMain.RemoveAllObjectInfo(this.gc.playerAgent);
			this.gc.spawnerMain.RemoveAllObjectInfo(this.gc.playerAgent2);
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3 != null)
				{
					this.gc.mainGUI3.openedExtraInfo = false;
				}
				if (this.gc.mainGUI4 != null)
				{
					this.gc.mainGUI4.openedExtraInfo = false;
				}
				this.gc.playerControl.pressedInteractTime[2] = 0f;
				this.gc.playerControl.pressedInteractTime[3] = 0f;
				this.gc.spawnerMain.RemoveAllObjectInfo(this.gc.playerAgent3);
				this.gc.spawnerMain.RemoveAllObjectInfo(this.gc.playerAgent4);
			}
		}
	}

	public void HideQuestSheet()
	{
		if (this.questSheetScript.openedByPlayer != this.agent && this.gc.loadComplete)
		{
			return;
		}
		if (this.openedQuestSheet && this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.gc.SetCursorVisible(true);
		}
		if (this.gc.levelType == "Tutorial" && this.openedQuestSheet)
		{
			this.gc.tutorial.OpenedInterface("QuestSheet");
		}
		if (this.gc.loadComplete && this.openedQuestSheet)
		{
			this.curSelected = this.questSheetScript.questSlot[0].fakeSlot.GetComponent<Selectable>();
			if (!this.gc.playerAgent.mainGUI.openedInventory)
			{
				this.gc.playerAgent.mainGUI.invInterface.SetTooltipPosition("LowImmediate", "Under");
			}
			else
			{
				this.gc.playerAgent.mainGUI.invInterface.SetTooltipPosition("HighImmediate", "Under");
			}
		}
		if (this.questSheetScript.otherAgent != null)
		{
			try
			{
				this.questSheetScript.otherAgent.StopInteraction();
				this.questSheetScript.otherAgent = null;
			}
			catch
			{
			}
		}
		for (int i = 0; i < this.AllSlots.Count; i++)
		{
			InvSlot invSlot = this.AllSlots[i];
			if (invSlot.overSlot && invSlot.slotType == "QuestItem")
			{
				invSlot.ExitSlot();
			}
		}
		this.questSheetScript.openedByPlayer = null;
		this.invInterface.HideCursorText();
		this.invInterface.HideTooltip();
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.agent.isPlayer > 1)
		{
			this.gc.playerAgent.mainGUI.invInterface.HideTooltip();
		}
		this.openedQuestSheet = false;
		if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn" && ((!this.gc.coopMode && !this.gc.fourPlayerMode) || (this.gc.coopMode && this.gc.splitScreen) || (this.gc.fourPlayerMode && (this.gc.splitScreen || this.gc.splitScreenModeFourPlayer == "Split" || this.gc.sessionDataBig.threePlayer))))
		{
			this.openedMinimap = true;
			this.gc.minimap.go.SetActive(true);
		}
		if (this.agent.controllerType != "Keyboard")
		{
			this.invInterface.interfaceTarget.gameObject.SetActive(false);
		}
		if (!this.justClosedQuestSheet)
		{
			this.justClosedQuestSheet = true;
			base.StartCoroutine(this.HideInterfaceAnim("QuestSheet"));
			if (this.gc.loadComplete && this.questSheetScript.canvasEnabled)
			{
				if (this.gc.sessionDataBig.minimapSetting == "AlwaysOn" && ((!this.gc.coopMode && !this.gc.fourPlayerMode) || (this.gc.coopMode && (this.gc.splitScreen || this.gc.splitScreenMode != "Split")) || (this.gc.fourPlayerMode && (this.gc.splitScreen || this.gc.splitScreenModeFourPlayer == "Split" || this.gc.sessionDataBig.threePlayer))))
				{
					base.StartCoroutine(this.ShowInterfaceAnim("Minimap"));
				}
				bool flag = true;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						if (this.gc.playerAgentList[j] != this.agent)
						{
							Agent agent = this.gc.playerAgentList[j];
							if (agent.mainGUI.openedInventory || agent.mainGUI.openedCharacterSheet || agent.mainGUI.openedBigImage || agent.mainGUI.openedStatsScreen || agent.worldSpaceGUI.openedUseOn || agent.worldSpaceGUI.openedObjectButtons || (agent.mainGUI.invInterface.draggedInvItem != null && agent.mainGUI.invInterface.thrownItem != null && !agent.mainGUI.showingTarget))
							{
								flag = false;
							}
						}
					}
				}
				if (flag)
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
				if (!this.gc.multiplayerMode)
				{
					this.gc.audioHandler.UnPauseAllSounds();
				}
			}
			base.StartCoroutine(this.ReturnFromTimescaleZero());
		}
	}

	public IEnumerator ReturnFromTimescaleZero()
	{
		yield return new WaitForSeconds(0.1f);
		if (!this.gc.loadCompleteEarly)
		{
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
		}
		this.gc.playerAgent.mainGUI.noGameplayControl = false;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.playerAgent2.mainGUI.noGameplayControl = false;
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.mainGUI.noGameplayControl = false;
				this.gc.playerAgent4.mainGUI.noGameplayControl = false;
			}
		}
		yield break;
	}

	public void ShowBigImage(string textName, string imageName, string special, PlayfieldObject otherObject)
	{
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		this.HideEverything();
		if (otherObject.playfieldObjectAgent != null && otherObject.playfieldObjectAgent.isPlayer != 0)
		{
			this.agent.worldSpaceGUI.HideEverything();
		}
		this.bigImage.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.bigImage.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.bigImageScript.myText.text = textName;
		if (imageName != "")
		{
			this.bigImageScript.myImage.gameObject.SetActive(true);
		}
		else
		{
			this.bigImageScript.myImage.gameObject.SetActive(false);
			this.bigImageScript.myImage.sprite = this.gr.gui[0];
		}
		if (this.gc.fourPlayerMode)
		{
			this.HideToolbarAndOtherInfo();
		}
		this.bigImageScript.otherObject = otherObject;
		this.openedBigImage = true;
		base.StartCoroutine(this.ShowInterfaceAnim("BigImage"));
	}

	public void HideBigImage()
	{
		if (this.openedBigImage && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (this.bigImageScript.otherObject != null)
		{
			try
			{
				this.bigImageScript.otherObject.StopInteraction();
				this.bigImageScript.otherObject = null;
			}
			catch
			{
			}
		}
		if (this.gc.fourPlayerMode && this.openedBigImage)
		{
			this.ShowToolbarAndOtherInfo();
		}
		this.openedBigImage = false;
		if (!this.justClosedBigImage)
		{
			this.justClosedBigImage = true;
			base.StartCoroutine(this.HideInterfaceAnim("BigImage"));
		}
	}

	public void ShowSetSeed(PlayfieldObject otherObject)
	{
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		this.HideEverything();
		this.agent.worldSpaceGUI.HideObjectButtons();
		this.setSeedScript.otherObject = otherObject;
		this.setSeed.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.setSeed.GetComponent<GraphicRaycaster>().enabled = true;
		}
		if (this.gc.fourPlayerMode)
		{
			this.HideToolbarAndOtherInfo();
		}
		this.openedSetSeed = true;
		this.setSeedScript.setSeedInputField.text = this.gc.sessionDataBig.userSetSeed;
		this.setSeedScript.setSeedInputField.Select();
		base.StartCoroutine(this.setSeedScript.SetSeedCoroutine());
		base.StartCoroutine(this.ShowInterfaceAnim("SetSeed"));
	}

	public void HideSetSeed()
	{
		if (this.setSeed == null)
		{
			return;
		}
		string text = this.setSeedScript.setSeedInputField.text.ToLower();
		if (this.gc.sessionDataBig.userSetSeed != text)
		{
			this.gc.sessionDataBig.userSetSeed = text;
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				if (this.gc.sessionDataBig.userSetSeed == "" || this.gc.sessionDataBig.userSetSeed == null)
				{
					this.agent.objectMult.SendChatAnnouncement("RemovedSeed", "", "");
				}
				else
				{
					this.agent.objectMult.SendChatAnnouncement("AddedSeed", this.gc.sessionDataBig.userSetSeed, "");
				}
			}
		}
		this.gc.SetDailyRunText();
		if (this.setSeedScript.otherObject != null)
		{
			this.setSeedScript.otherObject.StopInteraction();
		}
		if (this.openedSetSeed && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (this.setSeedScript.otherObject != null)
		{
			try
			{
				this.setSeedScript.otherObject.StopInteraction();
				this.setSeedScript.otherObject = null;
			}
			catch
			{
			}
		}
		if (this.gc.fourPlayerMode && this.openedSetSeed)
		{
			this.ShowToolbarAndOtherInfo();
		}
		this.openedSetSeed = false;
		if (!this.justClosedSetSeed)
		{
			this.justClosedSetSeed = true;
			base.StartCoroutine(this.HideInterfaceAnim("SetSeed"));
		}
	}

	public void ShowBigMessage(string textName, string imageName, string special, PlayfieldObject otherObject)
	{
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		this.HideEverything();
		this.agent.worldSpaceGUI.HideEverything();
		this.bigMessage.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.bigMessage.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.bigMessageScript.myText.text = textName;
		if (imageName != "")
		{
			this.bigMessageScript.myImage.gameObject.SetActive(true);
		}
		else
		{
			this.bigMessageScript.myImage.gameObject.SetActive(false);
			this.bigMessageScript.myImage.sprite = this.gr.gui[0];
		}
		if (this.gc.fourPlayerMode)
		{
			this.HideToolbarAndOtherInfo();
		}
		this.bigMessageScript.otherObject = otherObject;
		this.openedBigMessage = true;
		base.StartCoroutine(this.ShowInterfaceAnim("BigMessage"));
	}

	public void HideBigMessage()
	{
		if (this.openedBigMessage && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (this.bigMessageScript.otherObject != null)
		{
			try
			{
				this.bigMessageScript.otherObject.StopInteraction();
				this.bigMessageScript.otherObject = null;
			}
			catch
			{
			}
		}
		if (this.gc.fourPlayerMode && this.openedBigMessage)
		{
			this.ShowToolbarAndOtherInfo();
		}
		this.openedBigMessage = false;
		this.gc.mainGUI.questNotification.showingBigQuestCompleteMessage = false;
		if (!this.justClosedBigMessage)
		{
			this.justClosedBigMessage = true;
			base.StartCoroutine(this.HideInterfaceAnim("BigMessage"));
		}
	}

	public void ShowCreditsList()
	{
		this.creditsListScript.creditsCanvas.enabled = true;
		this.openedCreditsList = true;
		this.creditsListScript.RollCredits();
		base.StartCoroutine(this.ShowInterfaceAnim("CreditsList"));
	}

	public void HideCreditsList()
	{
		if (this.creditsListScript.rollCreditsCoroutine != null)
		{
			base.StopCoroutine(this.creditsListScript.rollCreditsCoroutine);
		}
		this.creditsListScript.rollingCredits = false;
	}

	public void ShowArcadeGUI(string textName, string imageName, string special, PlayfieldObject otherObject)
	{
		this.HideEverything();
		this.agent.worldSpaceGUI.HideEverything();
		this.arcadeGUI.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.arcadeGUI.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.openedArcadeGUI = true;
	}

	public void HideArcadeGUI()
	{
		this.arcadeGUI.GetComponent<Canvas>().enabled = false;
		this.arcadeGUI.GetComponent<GraphicRaycaster>().enabled = false;
		this.openedArcadeGUI = false;
		if (!this.justClosedArcadeGUI)
		{
			this.justClosedArcadeGUI = true;
		}
	}

	public IEnumerator ShowStatsScreenDelayed()
	{
		this.HideEverything();
		this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
		yield return new WaitForSeconds(1f);
		if (this.agent.finishedLevel)
		{
			this.gc.finishedLevel = true;
		}
		this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
		this.ShowStatsScreen();
		yield break;
	}

	public void ShowStatsScreen()
	{
		this.statsScreen.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.statsScreen.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.statsScreenScript.scrollRect.enabled = true;
		this.statsScreen.SetActive(true);
		this.openedStatsScreen = true;
		if (this.gc.fourPlayerMode)
		{
			this.HideToolbarAndOtherInfo();
		}
		base.StartCoroutine(this.ShowInterfaceAnim("StatsScreen"));
	}

	public void HideStatsScreen()
	{
		this.openedStatsScreen = false;
		if (this.gc.fourPlayerMode)
		{
			this.ShowToolbarAndOtherInfo();
		}
		base.StartCoroutine(this.HideInterfaceAnim("StatsScreen"));
	}

	public IEnumerator SetupCharacters()
	{
		while (!this.gc.rnd.loadedRandomness)
		{
			yield return null;
		}
		while (!this.characterSelectScript.allSlotsLoaded)
		{
			yield return null;
		}
		this.characterSelectScript.SetupCharacters2();
		yield break;
	}

	public void RemoveQuestNotificationEndGame()
	{
		this.questNotification.GetComponent<CanvasGroup>().alpha = 0f;
		this.gc.playerAgent.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.playerAgent2.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
				this.gc.playerAgent4.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
			}
		}
	}

	public void ReturnQuestNotificationEndGame()
	{
		this.questNotification.GetComponent<CanvasGroup>().alpha = 1f;
		if (this.questNotification.deathAnimationComplete)
		{
			this.gc.playerAgent.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.questNotification.deathAnimationComplete)
		{
			this.gc.playerAgent2.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
				this.gc.playerAgent4.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 1f;
			}
		}
	}

	public void ShowCharacterSelect()
	{
		if (this.openedCharacterSelect)
		{
			return;
		}
		base.StartCoroutine(this.ShowCharacterSelect1());
	}

	private IEnumerator ShowCharacterSelect1()
	{
		while (!this.characterSelectScript.didSetupCharacters2)
		{
			yield return null;
		}
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		this.HideEverything();
		this.HideLocalCoopStuff();
		if (!this.gc.serverPlayer)
		{
			this.characterSelectScript.UnAcceptChoice(0, false, false);
		}
		base.StartCoroutine(this.ShowCharacterSelect2());
		this.gc.nonClickableGUI.gameObject.SetActive(false);
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.nonClickableGUI2.gameObject.SetActive(false);
			if (this.gc.fourPlayerMode)
			{
				this.gc.nonClickableGUI3.gameObject.SetActive(false);
				if (!this.gc.sessionDataBig.threePlayer)
				{
					this.gc.nonClickableGUI4.gameObject.SetActive(false);
				}
			}
		}
		if (this.gc.levelType == "HomeBase")
		{
			this.gc.nuggetDisplay.gameObject.SetActive(false);
		}
		this.agent.mainGUI.invInterface.HideTarget();
		if (this.agent.mainGUI.invInterface.draggedInvItem != null)
		{
			this.agent.mainGUI.invInterface.PutDraggedItemBack();
		}
		this.RemoveQuestNotificationEndGame();
		this.agent.worldSpaceGUI.HideEverything();
		this.characterSelectScript.canvas.enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.characterSelect.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.gc.mainGUI.openedCharacterSelect = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.mainGUI2.openedCharacterSelect = true;
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.openedCharacterSelect = true;
				this.gc.mainGUI4.openedCharacterSelect = true;
			}
		}
		this.curSelectedChild = 0;
		if (this.gc.mainGUI2 != null)
		{
			this.gc.mainGUI2.curSelectedChild = 0;
		}
		if (this.gc.mainGUI3 != null)
		{
			this.gc.mainGUI3.curSelectedChild = 0;
		}
		if (this.gc.mainGUI4 != null)
		{
			this.gc.mainGUI4.curSelectedChild = 0;
		}
		if (this.gc.playerAgent.controllerType != "Keyboard")
		{
			this.characterSelectScript.acceptButton.SetActive(false);
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode)
		{
			this.characterSelectScript.player2Tr.gameObject.SetActive(false);
			this.characterSelectScript.player3Tr.gameObject.SetActive(false);
			this.characterSelectScript.player4Tr.gameObject.SetActive(false);
		}
		else if (this.gc.coopMode)
		{
			this.characterSelectScript.player2Tr.gameObject.SetActive(true);
			this.characterSelectScript.player3Tr.gameObject.SetActive(false);
			this.characterSelectScript.player4Tr.gameObject.SetActive(false);
		}
		else if (this.gc.fourPlayerMode && this.gc.sessionDataBig.threePlayer)
		{
			this.characterSelectScript.player2Tr.gameObject.SetActive(true);
			this.characterSelectScript.player3Tr.gameObject.SetActive(true);
			this.characterSelectScript.player4Tr.gameObject.SetActive(false);
		}
		else if (this.gc.fourPlayerMode && !this.gc.sessionDataBig.threePlayer)
		{
			this.characterSelectScript.player2Tr.gameObject.SetActive(true);
			this.characterSelectScript.player3Tr.gameObject.SetActive(true);
			this.characterSelectScript.player4Tr.gameObject.SetActive(true);
		}
		this.characterSelectScript.acceptBox1.SetActive(false);
		this.characterSelectScript.acceptBox2.SetActive(false);
		this.characterSelectScript.acceptBox3.SetActive(false);
		this.characterSelectScript.acceptBox4.SetActive(false);
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.characterSelectScript.characterSelectSelectables1.GetComponent<CanvasGroup>().blocksRaycasts = true;
		}
		this.characterSelectScript.SelectInitialAgent();
		if (((this.gc.sessionDataBig.curLevel != 0 && !(this.gc.levelType == "HomeBase")) || (!this.gc.alphasMode && !this.gc.sessionDataBig.mustSelectCharacter)) && !this.doingInitialCharacterSelect)
		{
			GameObject gameObject = this.characterSelectScript.transform.Find("BlackBackground").gameObject;
			if (gameObject.activeSelf)
			{
				gameObject.SetActive(false);
			}
		}
		base.StartCoroutine(this.ShowInterfaceAnim("CharacterSelect"));
		yield break;
	}

	private IEnumerator ShowCharacterSelect2()
	{
		this.characterSelectScript.justOpened = true;
		yield return null;
		this.characterSelectScript.justOpened = false;
		yield break;
	}

	public void HideCharacterSelect()
	{
		this.HideCharacterSelect(true);
	}

	public void HideCharacterSelect(bool doAnnounce)
	{
		if (this.openedCharacterSelect && !this.menuGUI.onMenu && doAnnounce)
		{
			if (this.gc.levelType != "HomeBase")
			{
				this.gc.audioHandler.Play(this.agent, "HideInterface");
				this.gc.nonClickableGUI.gameObject.SetActive(true);
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.gc.nonClickableGUI2.gameObject.SetActive(true);
					if (this.gc.fourPlayerMode)
					{
						this.gc.nonClickableGUI3.gameObject.SetActive(true);
						if (!this.gc.sessionDataBig.threePlayer)
						{
							this.gc.nonClickableGUI4.gameObject.SetActive(true);
						}
					}
				}
			}
			else
			{
				this.gc.nuggetDisplay.gameObject.SetActive(true);
			}
		}
		if ((!this.gc.loadCompleteEarly || (((!this.gc.alphasMode && !this.gc.sessionDataBig.mustSelectCharacter) || !(this.gc.levelType == "HomeBase")) && !this.doingInitialCharacterSelect)) && this.agent.isPlayer == 1)
		{
			this.ReturnQuestNotificationEndGame();
			this.gc.mainGUI.openedCharacterSelect = false;
			this.characterSelectScript.UnAcceptChoice(0, doAnnounce, false);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.characterSelectScript.UnAcceptChoice(1, doAnnounce);
				if (this.gc.fourPlayerMode)
				{
					this.characterSelectScript.UnAcceptChoice(2, doAnnounce);
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.characterSelectScript.UnAcceptChoice(3, doAnnounce);
					}
				}
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.mainGUI2.openedCharacterSelect = false;
				if (this.gc.fourPlayerMode)
				{
					this.gc.mainGUI3.openedCharacterSelect = false;
					this.gc.mainGUI4.openedCharacterSelect = false;
				}
			}
			if (!this.justClosedCharacterSelect)
			{
				this.justClosedCharacterSelect = true;
				base.StartCoroutine(this.HideInterfaceAnim("CharacterSelect"));
				this.gc.audioHandler.Play(this.agent, "HideInterface");
			}
		}
		if (this.gc.levelType == "HomeBase")
		{
			this.gc.sessionDataBig.elevatorLevel = -1;
		}
		if (!this.doingInitialCharacterSelect && !this.gc.loadCompleteEarly && this.agent.isPlayer == 1 && !this.questNotification.gameIsOver && ((this.gc.levelType == "HomeBase" && (this.gc.alphasMode || this.gc.sessionDataBig.mustSelectCharacter)) || (this.gc.multiplayerMode && (this.gc.sessionDataBig.newCharacter == "" || this.gc.sessionDataBig.newCharacter == null))))
		{
			if (this.gc.multiplayerMode && (this.gc.sessionDataBig.newCharacter == "" || this.gc.sessionDataBig.newCharacter == null))
			{
				int num = 1;
				if (this.gc.loadedPlayerColor != 0)
				{
					num = this.gc.loadedPlayerColor;
				}
				if (this.gc.sessionData.agentName[num] != "" && this.gc.sessionData.agentName[num] != null)
				{
					this.gc.sessionDataBig.newCharacter = this.gc.sessionData.agentName[num];
					return;
				}
			}
			base.StartCoroutine(this.InitialCharacterSelect());
		}
	}

	public IEnumerator InitialCharacterSelect()
	{
		Debug.Log("InitialCharacterSelect");
		this.agent.SetInvisible(true);
		this.agent.statusEffects.Disappear(true);
		if (this.gc.multiplayerMode && this.gc.levelType != "HomeBase" && !this.questNotification.gameIsOver)
		{
			this.doingInitialCharacterSelect = true;
		}
		bool doingClientRestoringCharacter = this.gc.clientRestoringCharacter;
		if (!this.gc.serverPlayer)
		{
			while (!this.gc.loadedClientData)
			{
				yield return null;
			}
		}
		bool flag = true;
		if (doingClientRestoringCharacter && !this.gc.clientRestoringCharacterFail)
		{
			this.doingInitialCharacterSelect = false;
			flag = false;
		}
		this.gc.clientRestoringCharacterFail = false;
		if (flag)
		{
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
			if (!this.gc.multiplayerMode || this.doingInitialCharacterSelect || this.gc.levelType == "HomeBase")
			{
				Debug.Log("InitialCharacterSelect2");
				do
				{
					yield return null;
				}
				while (this.gc.mainGUI.menuGUI.gameObject.activeSelf);
				Debug.Log("InitialCharacterSelect3 " + this.gc.levelType);
				if (this.gc.multiplayerMode && this.gc.levelType != "HomeBase")
				{
					this.gc.mainGUI.fader.GetComponent<Fader>().FadeIn();
				}
				this.gc.mainGUI.proTip.gameObject.SetActive(false);
				this.gc.mainGUI.proTip.ClearProTip();
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.ShowChatCommand("Welcome");
				}
				if (!this.gc.multiplayerMode || !(this.gc.levelType == "HomeBase"))
				{
					this.ShowCharacterSelect();
				}
				if (this.gc.multiplayerMode && this.gc.levelType == "HomeBase")
				{
					this.agent.statusEffects.Reappear();
					if (this.agent.playerColor == 1)
					{
						this.gc.sessionDataBig.newCharacter = "Hobo";
					}
					else if (this.agent.playerColor == 2)
					{
						this.gc.sessionDataBig.newCharacter = "Soldier";
					}
					else if (this.agent.playerColor == 3)
					{
						this.gc.sessionDataBig.newCharacter = "Gangbanger";
					}
					else if (this.agent.playerColor == 4)
					{
						this.gc.sessionDataBig.newCharacter = "Thief";
					}
					this.gc.spawnerMain.TransformAgent(this.agent, this.gc.sessionDataBig.newCharacter);
					this.agent.agentHitboxScript.hasSetup = false;
					this.agent.agentHitboxScript.StartSetup2();
					this.agent.agentHitboxScript.prevDir = "";
					this.gc.mainGUI.curtains.SetActive(true);
					this.gc.mainGUI.fader.SetActive(true);
					this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadedOut", 0, 0f);
					if (!this.gc.serverPlayer)
					{
						this.gc.loadLevel.SetupMore5();
					}
					this.agent.objectMult.CharacterSelected(this.gc.sessionDataBig.newCharacter);
					this.doingInitialCharacterSelect = false;
					if (!this.gc.serverPlayer)
					{
						this.gc.playerAgent.objectMult.CallCmdCheckIfOnHomeBaseCharacterSelect();
					}
				}
			}
		}
		yield break;
	}

	public void ShowScrollingMenu(string type, PlayfieldObject otherObject, Agent myAgent)
	{
		Debug.Log("Show Scrolling Menu " + type);
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		this.HideEverything();
		this.HideLocalCoopStuff();
		this.scrollingMenu.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.scrollingMenu.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.scrollingMenuScript.scrollView.enabled = true;
		if (this.scrollingMenuScript.scrollViewDetails != null)
		{
			this.scrollingMenuScript.scrollViewDetails.enabled = true;
		}
		this.scrollingMenuScript.agent = this.agent;
		this.scrollingMenuScript.otherObject = otherObject;
		this.scrollingMenuScript.menuType = type;
		this.scrollingMenuScript.agent = myAgent;
		this.openedScrollingMenu = true;
		this.gc.mainGUI.openedScrollingMenu = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.mainGUI2.openedScrollingMenu = true;
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.openedScrollingMenu = true;
				this.gc.mainGUI4.openedScrollingMenu = true;
			}
		}
		this.curSelectedChild = 0;
		if ((this.gc.usingUWP || this.gc.usingGDK) && (type == "RewardConfigs" || type == "TraitConfigs" || type == "MutatorConfigs"))
		{
			base.StartCoroutine(this.ShowScrollingMenuAsync(type, otherObject, myAgent));
			return;
		}
		this.scrollingMenuScript.OpenScrollingMenu();
		base.StartCoroutine(this.ShowInterfaceAnim("ScrollingMenu"));
		base.StartCoroutine(this.scrollingMenuScript.ScrollingMenuCoroutine());
		this.HideExtraInfoAndMinimap();
		if (type == "FreeItems" && !this.gc.multiplayerMode)
		{
			this.gc.mainTimeScale = 0.2f;
		}
	}

	private IEnumerator ShowScrollingMenuAsync(string type, PlayfieldObject otherObject, Agent myAgent)
	{
		this.gc.mainGUI.noInterfaceControlExternal = true;
		this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = true;
		this.gc.mainGUI.noInterfaceControl = true;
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
				if (this.gc.uwpFunctions.fileNames[i].Contains("RC_"))
				{
					this.gc.uwpFunctions.loadingMultipleData++;
					this.gc.uwpFunctions.LoadMultipleData(this.gc.uwpFunctions.fileNames[i], this.gc.uwpFunctions.fileNames[i]);
				}
			}
			while (this.gc.uwpFunctions.loadingMultipleData > 0)
			{
				yield return null;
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
			for (int j = 0; j < this.gc.gdkFunctions.fileNames.Count; j++)
			{
				if (this.gc.gdkFunctions.fileNames[j].Contains("RC_"))
				{
					this.gc.gdkFunctions.loadingMultipleData++;
					this.gc.gdkFunctions.LoadMultipleData(this.gc.gdkFunctions.fileNames[j], type + "Light", this.gc.gdkFunctions.fileNames[j]);
				}
			}
			while (this.gc.gdkFunctions.loadingMultipleData > 0)
			{
				yield return null;
			}
		}
		this.scrollingMenuScript.OpenScrollingMenu();
		base.StartCoroutine(this.ShowInterfaceAnim("ScrollingMenu"));
		base.StartCoroutine(this.scrollingMenuScript.ScrollingMenuCoroutine());
		this.HideExtraInfoAndMinimap();
		if (type == "FreeItems" && !this.gc.multiplayerMode)
		{
			this.gc.mainTimeScale = 0.2f;
		}
		myAgent.mainGUI.invInterface.justPressedInteract = false;
		this.gc.mainGUI.noInterfaceControlExternal = false;
		this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = false;
		this.gc.mainGUI.noInterfaceControl = false;
		yield break;
	}

	public void HideScrollingMenu()
	{
		if (this.openedScrollingMenu && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface") && !this.gc.audioHandler.soundsPlayingRecently.Contains("BuyItem") && !this.gc.audioHandler.soundsPlayingRecently.Contains("AddTrait"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (this.scrollingMenuScript.menuType == "FreeItems")
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
		if (this.scrollingMenuScript.otherObject != null)
		{
			try
			{
				this.scrollingMenuScript.otherObject.StopInteraction();
				this.scrollingMenuScript.otherObject = null;
			}
			catch
			{
			}
		}
		this.gc.mainGUI.openedScrollingMenu = false;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.mainGUI2.openedScrollingMenu = false;
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.openedScrollingMenu = false;
				this.gc.mainGUI4.openedScrollingMenu = false;
			}
		}
		if (!this.justClosedScrollingMenu)
		{
			this.justClosedScrollingMenu = true;
			this.scrollingMenuScript.CloseScrollingMenu();
			base.StartCoroutine(this.HideInterfaceAnim("ScrollingMenu"));
			base.StartCoroutine(this.ReturnFromTimescaleZero());
			if (!this.gc.finishedLevel && this.gc.loadCompleteEarly)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("All", 0, 0);
			}
		}
	}

	public void ShowScrollingMenuPersonal(string type, PlayfieldObject otherObject)
	{
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		if (type == "UpgradeTrait" || type == "RemoveTrait" || type == "ChangeTraitRandom")
		{
			this.agent.worldSpaceGUI.HideObjectButtons();
		}
		else
		{
			this.HideEverything();
		}
		this.scrollingMenuPersonal.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.scrollingMenuPersonal.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.scrollingMenuPersonalScript.scrollView.enabled = true;
		this.scrollingMenuPersonalScript.scrollViewDetails.enabled = true;
		this.scrollingMenuPersonalScript.otherObject = otherObject;
		this.scrollingMenuPersonalScript.menuType = type;
		this.scrollingMenuPersonalScript.agent = this.agent;
		this.openedScrollingMenuPersonal = true;
		this.curSelectedChild = 0;
		this.scrollingMenuPersonalScript.OpenScrollingMenu();
		base.StartCoroutine(this.ShowInterfaceAnim("ScrollingMenuPersonal"));
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.HideToolbarAndOtherInfo();
		}
		base.StartCoroutine(this.scrollingMenuPersonalScript.ScrollingMenuCoroutine());
		if (this.gc.levelType == "HomeBase" && this.agent == this.gc.playerAgent)
		{
			this.gc.nuggetDisplay.GetComponent<Canvas>().sortingOrder = 2;
		}
		if (type == "UpgradeTrait" || type == "RemoveTrait" || type == "ChangeTraitRandom")
		{
			if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus)
			{
				this.gc.mainTimeScale = 0.2f;
				this.openedScrollingMenuPersonalSlow = true;
				return;
			}
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
	}

	public void HideScrollingMenuPersonal()
	{
		if (this.openedScrollingMenuPersonal && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface") && !this.gc.audioHandler.soundsPlayingRecently.Contains("BuyItem") && !this.gc.audioHandler.soundsPlayingRecently.Contains("AddTrait"))
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (this.scrollingMenuPersonalScript.otherObject != null)
		{
			try
			{
				this.scrollingMenuPersonalScript.otherObject.StopInteraction();
				this.scrollingMenuPersonalScript.otherObject = null;
			}
			catch
			{
			}
		}
		if (this.agent.interactionHelper.interactionObjectReal != null)
		{
			this.agent.interactionHelper.interactionObjectReal.StopInteraction();
		}
		if (this.gc.coopMode)
		{
			this.ShowToolbarAndOtherInfo();
		}
		this.openedScrollingMenuPersonal = false;
		if (!this.justClosedScrollingMenuPersonal)
		{
			this.justClosedScrollingMenuPersonal = true;
			this.scrollingMenuPersonalScript.CloseScrollingMenu();
			base.StartCoroutine(this.HideInterfaceAnim("ScrollingMenuPersonal"));
			base.StartCoroutine(this.ReturnFromTimescaleZero());
			if (!this.gc.finishedLevel && this.gc.loadCompleteEarly)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("All", 0, 0);
			}
		}
		if (this.gc.levelType == "HomeBase" && this.agent == this.gc.playerAgent)
		{
			this.gc.nuggetDisplay.GetComponent<Canvas>().sortingOrder = 0;
		}
		if (this.gc.fourPlayerMode && !this.gc.mainGUI.questNotification.gameIsOver && this.gc.levelType != "HomeBase")
		{
			this.ShowToolbarAndOtherInfo();
		}
		this.openedScrollingMenuPersonalSlow = false;
	}

	public void HideLocalCoopStuff()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			this.gc.playerAgentList[i].mainGUI.HideScrollingMenuPersonal();
			this.gc.playerAgentList[i].worldSpaceGUI.HideEverything();
		}
	}

	public void ShowCharacterCreation(PlayfieldObject otherObject, Agent myAgent, int slotNumber)
	{
		if (this.gc.freeVersion)
		{
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "CantDo");
			return;
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			this.gc.playerAgentList[i].mainGUI.previousCurSelectedCharSelect = this.gc.playerAgentList[i].mainGUI.curSelected;
		}
		this.openedCharacterCreation = true;
		this.characterCreation.GetComponent<GraphicRaycaster>().enabled = true;
		this.characterCreationScript.scrollViewLoad.enabled = true;
		this.characterCreationScript.scrollViewTraits.enabled = true;
		this.characterCreationScript.scrollViewItems.enabled = true;
		this.characterCreationScript.scrollViewAbilities.enabled = true;
		this.characterCreationScript.scrollViewBigQuests.enabled = true;
		this.characterCreationScript.agent = this.agent;
		this.characterCreationScript.otherObject = otherObject;
		this.characterCreationScript.agent = myAgent;
		this.characterCreationScript.slotNumber = slotNumber - 32;
		this.RemoveQuestNotificationEndGame();
		this.gc.mainGUI.openedCharacterCreation = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.mainGUI2.openedCharacterCreation = true;
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.openedCharacterCreation = true;
				this.gc.mainGUI4.openedCharacterCreation = true;
			}
		}
		this.curSelectedChild = 0;
		this.characterCreationScript.OpenCharacterCreation();
		base.StartCoroutine(this.ShowCharacterCreation2(otherObject, myAgent, slotNumber));
	}

	private IEnumerator ShowCharacterCreation2(PlayfieldObject otherObject, Agent myAgent, int slotNumber)
	{
		this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = true;
		this.gc.mainGUI.noInterfaceControl = true;
		if ((this.gc.consoleVersion || this.gc.usingUWP || this.gc.usingGDK) && !this.gc.fakeConsole)
		{
			while (!this.characterCreationScript.loadedCharacter)
			{
				yield return null;
			}
		}
		this.gc.menuGUI.blackScreenCanvasGroup.blocksRaycasts = false;
		this.gc.mainGUI.noInterfaceControl = false;
		this.gc.audioHandler.PlayMust(this.agent, "ShowInterface");
		this.characterCreation.GetComponent<Canvas>().enabled = true;
		this.characterCreationScript.loadedCharacter = true;
		this.characterCreation.GetComponent<Canvas>().enabled = true;
		this.characterCreation.GetComponent<GraphicRaycaster>().enabled = true;
		this.characterCreationScript.scrollViewLoad.enabled = true;
		this.characterCreationScript.scrollViewTraits.enabled = true;
		this.characterCreationScript.scrollViewItems.enabled = true;
		this.characterCreationScript.scrollViewAbilities.enabled = true;
		this.characterCreationScript.scrollViewBigQuests.enabled = true;
		base.StartCoroutine(this.characterCreationScript.ScrollingMenuCoroutine());
		this.HideExtraInfoAndMinimap();
		this.gc.SetCursorVisible(true);
		yield break;
	}

	public void HideCharacterCreation()
	{
		if (this.agent.isPlayer != 1)
		{
			return;
		}
		if (this.characterCreationScript.selectedSpace == "Load")
		{
			this.characterCreationScript.CloseLoad();
			return;
		}
		if (this.characterCreationScript.selectedSpace == "CancelPrompt")
		{
			this.characterCreationScript.CloseCancelPrompt();
			return;
		}
		if (this.characterCreationScript.selectedSpace == "SavePrompt")
		{
			this.characterCreationScript.CloseSavePrompt();
			return;
		}
		if (this.characterCreationScript.selectedSpace == "WorkshopSubmitPrompt")
		{
			this.characterCreationScript.CloseWorkshopSubmitPrompt();
			return;
		}
		if (this.characterCreationScript.selectedSpace == "ClearCharacterPrompt")
		{
			this.characterCreationScript.CloseClearCharacterPrompt();
			return;
		}
		if (this.characterCreationScript.selectedSpace == "DeletePrompt")
		{
			this.characterCreationScript.CloseDeletePrompt();
			return;
		}
		if (this.characterCreationScript.selectedSpace == "Notification")
		{
			this.characterCreationScript.CloseNotification();
			return;
		}
		if (this.characterCreationScript.showingCharacterCreation && !this.characterCreationScript.submittedWorkshopContent)
		{
			if (!this.characterCreationScript.submittingWorkshopContent)
			{
				if (this.characterCreationScript.workshopSubmission.activeSelf)
				{
					if (this.characterCreationScript.workshopSubmitPrompt.gameObject.activeSelf)
					{
						this.characterCreationScript.CloseWorkshopSubmitPrompt();
						return;
					}
					this.characterCreationScript.CloseWorkshopSubmission();
					return;
				}
				else
				{
					this.characterCreationScript.OpenCancelPrompt();
				}
			}
			return;
		}
		if (this.openedCharacterCreation && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface") && !this.gc.audioHandler.soundsPlayingRecently.Contains("OpenMenu"))
		{
			this.gc.audioHandler.PlayMust(this.agent, "HideInterface");
		}
		if (this.characterCreationScript.otherObject != null)
		{
			try
			{
				this.characterCreationScript.otherObject.StopInteraction();
				this.characterCreationScript.otherObject = null;
			}
			catch
			{
			}
		}
		this.gc.mainGUI.openedCharacterCreation = false;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.mainGUI2.openedCharacterCreation = false;
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.openedCharacterCreation = false;
				this.gc.mainGUI4.openedCharacterCreation = false;
			}
		}
		if (!this.justClosedCharacterCreation)
		{
			this.justClosedCharacterCreation = true;
			this.characterCreation.GetComponent<Canvas>().enabled = false;
			this.characterCreation.GetComponent<GraphicRaycaster>().enabled = false;
			this.characterCreationScript.scrollViewLoad.enabled = false;
			this.characterCreationScript.scrollViewTraits.enabled = false;
			this.characterCreationScript.scrollViewItems.enabled = false;
			this.characterCreationScript.scrollViewAbilities.enabled = false;
			this.characterCreationScript.scrollViewBigQuests.enabled = false;
			if (this.gc.multiplayerMode && this.openedCharacterSelect)
			{
				this.gc.chatLog.OpenedChatNoInput();
			}
			base.StartCoroutine(this.ReturnFromTimescaleZero());
			if (!this.gc.finishedLevel && this.gc.loadCompleteEarly)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("All", 0, 0);
			}
		}
		if (this.gc.playerAgent != null && this.gc.loadComplete && this.gc.playerAgent.controllerType != "Keyboard")
		{
			this.gc.SetCursorVisible(false);
		}
	}

	public void ShowDialogueBox()
	{
		if (this.openedDialogueBox)
		{
			return;
		}
		this.gc.audioHandler.Play(this.agent, "ShowInterface");
		if (this.gc.levelType != "Tutorial")
		{
			this.HideEverything();
		}
		this.dialogueBox.GetComponent<Canvas>().enabled = true;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			this.dialogueBox.GetComponent<GraphicRaycaster>().enabled = true;
		}
		this.dialogueBoxScript.textNormal.text = "";
		this.dialogueBoxScript.textFull.text = "";
		if (this.gc.levelType != "Tutorial")
		{
			this.dialogueBoxScript.SetupInstructionText();
		}
		this.openedDialogueBox = true;
		this.gc.mainGUI.openedDialogueBox = true;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.gc.mainGUI2.openedDialogueBox = true;
			if (this.gc.fourPlayerMode)
			{
				this.gc.mainGUI3.openedDialogueBox = true;
				this.gc.mainGUI4.openedDialogueBox = true;
			}
		}
		this.curSelectedChild = 0;
		if (this.gc.mainGUI2 != null)
		{
			this.gc.mainGUI2.curSelectedChild = 0;
		}
		if (this.gc.mainGUI3 != null)
		{
			this.gc.mainGUI3.curSelectedChild = 0;
		}
		if (this.gc.mainGUI4 != null)
		{
			this.gc.mainGUI4.curSelectedChild = 0;
		}
		base.StartCoroutine(this.ShowInterfaceAnim("DialogueBox"));
		this.HideExtraInfoAndMinimap();
	}

	public void HideDialogueBox()
	{
		if (this.openedDialogueBox && !this.gc.audioHandler.soundsPlayingRecently.Contains("ShowInterface") && !this.gc.loadLevel.restartingGame && !this.gc.levelTransitioning)
		{
			this.gc.audioHandler.Play(this.agent, "HideInterface");
		}
		if (base.name == "MainGUI")
		{
			this.gc.mainGUI.openedDialogueBox = false;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.mainGUI2.openedDialogueBox = false;
				if (this.gc.fourPlayerMode)
				{
					this.gc.mainGUI3.openedDialogueBox = false;
					this.gc.mainGUI4.openedDialogueBox = false;
				}
			}
			if (!this.justClosedDialogueBox)
			{
				this.justClosedDialogueBox = true;
				if (base.name == "MainGUI")
				{
					this.dialogueBoxScript.CloseDialogueBox();
				}
				if (this.gc.loadLevel.restartingGame || this.gc.levelTransitioning)
				{
					this.dialogueBox.GetComponent<CanvasGroup>().alpha = 0f;
					this.dialogueBox.GetComponent<RectTransform>().localScale = new Vector3(0.75f, 0.75f, 1f);
					return;
				}
				base.StartCoroutine(this.HideInterfaceAnim("DialogueBox"));
			}
		}
	}

	public GameObject GetInterfaceGO(string interfaceType)
	{
		if (interfaceType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(interfaceType);
			if (num <= 1510512515U)
			{
				if (num <= 894680804U)
				{
					if (num <= 154659949U)
					{
						if (num != 60315517U)
						{
							if (num == 154659949U)
							{
								if (interfaceType == "OperatingBar")
								{
									return this.agent.operatingBar.go;
								}
							}
						}
						else if (interfaceType == "UseOn")
						{
							return this.agent.worldSpaceGUI.useOn;
						}
					}
					else if (num != 356643921U)
					{
						if (num != 426897295U)
						{
							if (num == 894680804U)
							{
								if (interfaceType == "Minimap")
								{
									return this.gc.minimap.gameObject;
								}
							}
						}
						else if (interfaceType == "ItemButtons")
						{
							return this.invInterface.itemButtons.gameObject;
						}
					}
					else if (interfaceType == "CreditsList")
					{
						return this.creditsList.gameObject;
					}
				}
				else if (num <= 1124016704U)
				{
					if (num != 903452078U)
					{
						if (num != 1040536566U)
						{
							if (num == 1124016704U)
							{
								if (interfaceType == "QuestSheet")
								{
									return this.questSheet.gameObject;
								}
							}
						}
						else if (interfaceType == "Chest")
						{
							return this.agent.worldSpaceGUI.chest;
						}
					}
					else if (interfaceType == "SetSeed")
					{
						return this.setSeed.gameObject;
					}
				}
				else if (num != 1435393912U)
				{
					if (num != 1498389726U)
					{
						if (num == 1510512515U)
						{
							if (interfaceType == "ScrollingMenu")
							{
								return this.scrollingMenu.gameObject;
							}
						}
					}
					else if (interfaceType == "BigImage")
					{
						return this.bigImage.gameObject;
					}
				}
				else if (interfaceType == "CharacterSelect")
				{
					return this.characterSelect.gameObject;
				}
			}
			else if (num <= 2851696708U)
			{
				if (num <= 1920345875U)
				{
					if (num != 1904280917U)
					{
						if (num == 1920345875U)
						{
							if (interfaceType == "ScrollingMenuPersonal")
							{
								return this.scrollingMenuPersonal.gameObject;
							}
						}
					}
					else if (interfaceType == "NPCChest")
					{
						return this.agent.worldSpaceGUI.npcChest;
					}
				}
				else if (num != 2171697849U)
				{
					if (num != 2514093331U)
					{
						if (num == 2851696708U)
						{
							if (interfaceType == "ArcadeGUI")
							{
								return this.arcadeGUI.gameObject;
							}
						}
					}
					else if (interfaceType == "CharacterSheet")
					{
						return this.characterSheet.gameObject;
					}
				}
				else if (interfaceType == "CharacterCreation")
				{
					return this.characterCreation.gameObject;
				}
			}
			else if (num <= 3526775240U)
			{
				if (num != 3024060244U)
				{
					if (num != 3369262303U)
					{
						if (num == 3526775240U)
						{
							if (interfaceType == "StatsScreen")
							{
								return this.statsScreen.gameObject;
							}
						}
					}
					else if (interfaceType == "Inventory")
					{
						return this.inventory.transform.Find("Mask").transform.Find("InvContent").gameObject;
					}
				}
				else if (interfaceType == "DialogueBox")
				{
					return this.dialogueBox.gameObject;
				}
			}
			else if (num != 3561368323U)
			{
				if (num != 3669106585U)
				{
					if (num == 4272569488U)
					{
						if (interfaceType == "BigMessage")
						{
							return this.bigMessage.gameObject;
						}
					}
				}
				else if (interfaceType == "ObjectNameDisplay")
				{
					return this.agent.worldSpaceGUI.objectNameDisplay;
				}
			}
			else if (interfaceType == "ObjectButtons")
			{
				return this.agent.worldSpaceGUI.objectButtons;
			}
		}
		return null;
	}

	public bool IsInterfaceOpened(string interfaceType)
	{
		if (interfaceType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(interfaceType);
			if (num <= 1510512515U)
			{
				if (num <= 894680804U)
				{
					if (num <= 154659949U)
					{
						if (num != 60315517U)
						{
							if (num == 154659949U)
							{
								if (interfaceType == "OperatingBar")
								{
									return this.openedOperatingBar;
								}
							}
						}
						else if (interfaceType == "UseOn")
						{
							return this.agent.worldSpaceGUI.openedUseOn;
						}
					}
					else if (num != 356643921U)
					{
						if (num != 426897295U)
						{
							if (num == 894680804U)
							{
								if (interfaceType == "Minimap")
								{
									return this.openedMinimap;
								}
							}
						}
						else if (interfaceType == "ItemButtons")
						{
							return this.openedItemButtons;
						}
					}
					else if (interfaceType == "CreditsList")
					{
						return this.openedCreditsList;
					}
				}
				else if (num <= 1124016704U)
				{
					if (num != 903452078U)
					{
						if (num != 1040536566U)
						{
							if (num == 1124016704U)
							{
								if (interfaceType == "QuestSheet")
								{
									return this.openedQuestSheet;
								}
							}
						}
						else if (interfaceType == "Chest")
						{
							return this.agent.worldSpaceGUI.openedChest;
						}
					}
					else if (interfaceType == "SetSeed")
					{
						return this.openedSetSeed;
					}
				}
				else if (num != 1435393912U)
				{
					if (num != 1498389726U)
					{
						if (num == 1510512515U)
						{
							if (interfaceType == "ScrollingMenu")
							{
								return this.openedScrollingMenu;
							}
						}
					}
					else if (interfaceType == "BigImage")
					{
						return this.openedBigImage;
					}
				}
				else if (interfaceType == "CharacterSelect")
				{
					return this.openedCharacterSelect;
				}
			}
			else if (num <= 2851696708U)
			{
				if (num <= 1920345875U)
				{
					if (num != 1904280917U)
					{
						if (num == 1920345875U)
						{
							if (interfaceType == "ScrollingMenuPersonal")
							{
								return this.openedScrollingMenuPersonal;
							}
						}
					}
					else if (interfaceType == "NPCChest")
					{
						return this.agent.worldSpaceGUI.openedNPCChest;
					}
				}
				else if (num != 2171697849U)
				{
					if (num != 2514093331U)
					{
						if (num == 2851696708U)
						{
							if (interfaceType == "ArcadeGUI")
							{
								return this.openedArcadeGUI;
							}
						}
					}
					else if (interfaceType == "CharacterSheet")
					{
						return this.openedCharacterSheet;
					}
				}
				else if (interfaceType == "CharacterCreation")
				{
					return this.openedCharacterCreation;
				}
			}
			else if (num <= 3526775240U)
			{
				if (num != 3024060244U)
				{
					if (num != 3369262303U)
					{
						if (num == 3526775240U)
						{
							if (interfaceType == "StatsScreen")
							{
								return this.openedStatsScreen;
							}
						}
					}
					else if (interfaceType == "Inventory")
					{
						return this.openedInventory;
					}
				}
				else if (interfaceType == "DialogueBox")
				{
					return this.openedDialogueBox;
				}
			}
			else if (num != 3561368323U)
			{
				if (num != 3669106585U)
				{
					if (num == 4272569488U)
					{
						if (interfaceType == "BigMessage")
						{
							return this.openedBigMessage;
						}
					}
				}
				else if (interfaceType == "ObjectNameDisplay")
				{
					return this.agent.worldSpaceGUI.openedObjectNameDisplay;
				}
			}
			else if (interfaceType == "ObjectButtons")
			{
				return this.agent.worldSpaceGUI.openedObjectButtons;
			}
		}
		return false;
	}

	public void SetInterfaceActive(string interfaceType, bool active)
	{
		if (interfaceType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(interfaceType);
			if (num <= 1510512515U)
			{
				if (num <= 894680804U)
				{
					if (num <= 154659949U)
					{
						if (num != 60315517U)
						{
							if (num != 154659949U)
							{
								return;
							}
							if (!(interfaceType == "OperatingBar"))
							{
								return;
							}
							this.agent.operatingBar.go.GetComponent<Canvas>().enabled = active;
							return;
						}
						else
						{
							if (!(interfaceType == "UseOn"))
							{
								return;
							}
							this.agent.worldSpaceGUI.useOn.SetActive(active);
							return;
						}
					}
					else if (num != 356643921U)
					{
						if (num != 426897295U)
						{
							if (num != 894680804U)
							{
								return;
							}
							if (!(interfaceType == "Minimap"))
							{
								return;
							}
							this.gc.minimap.GetComponent<Canvas>().enabled = active;
							if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
							{
								this.gc.minimap.GetComponent<GraphicRaycaster>().enabled = active;
								return;
							}
							return;
						}
						else
						{
							if (!(interfaceType == "ItemButtons"))
							{
								return;
							}
							this.invInterface.itemButtons.SetActive(active);
							if (active)
							{
								return;
							}
							using (IEnumerator enumerator = this.invInterface.itemButtons.transform.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									((Transform)obj).gameObject.GetComponent<Canvas>().enabled = false;
								}
								return;
							}
						}
					}
					else
					{
						if (!(interfaceType == "CreditsList"))
						{
							return;
						}
						this.creditsList.GetComponent<Canvas>().enabled = active;
						return;
					}
				}
				else if (num <= 1124016704U)
				{
					if (num != 903452078U)
					{
						if (num != 1040536566U)
						{
							if (num != 1124016704U)
							{
								return;
							}
							if (!(interfaceType == "QuestSheet"))
							{
								return;
							}
							this.questSheetScript.canvas.enabled = active;
							this.questSheetScript.canvasEnabled = active;
							if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
							{
								this.questSheetScript.GetComponent<GraphicRaycaster>().enabled = active;
								return;
							}
							return;
						}
						else
						{
							if (!(interfaceType == "Chest"))
							{
								return;
							}
							this.agent.worldSpaceGUI.chest.GetComponent<Canvas>().enabled = active;
							if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
							{
								this.agent.worldSpaceGUI.chest.GetComponent<GraphicRaycaster>().enabled = active;
								return;
							}
							return;
						}
					}
					else
					{
						if (!(interfaceType == "SetSeed"))
						{
							return;
						}
						this.setSeed.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.setSeed.GetComponent<GraphicRaycaster>().enabled = active;
							return;
						}
						return;
					}
				}
				else if (num != 1435393912U)
				{
					if (num != 1498389726U)
					{
						if (num != 1510512515U)
						{
							return;
						}
						if (!(interfaceType == "ScrollingMenu"))
						{
							return;
						}
						this.scrollingMenu.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.scrollingMenu.GetComponent<GraphicRaycaster>().enabled = active;
						}
						this.scrollingMenuScript.scrollView.enabled = active;
						return;
					}
					else if (!(interfaceType == "BigImage"))
					{
						return;
					}
				}
				else
				{
					if (!(interfaceType == "CharacterSelect"))
					{
						return;
					}
					this.characterSelectScript.canvas.enabled = active;
					if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
					{
						this.characterSelect.GetComponent<GraphicRaycaster>().enabled = active;
						return;
					}
					return;
				}
				this.bigImage.GetComponent<Canvas>().enabled = active;
				if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
				{
					this.bigImage.GetComponent<GraphicRaycaster>().enabled = active;
					return;
				}
			}
			else if (num <= 2851696708U)
			{
				if (num <= 1920345875U)
				{
					if (num != 1904280917U)
					{
						if (num != 1920345875U)
						{
							return;
						}
						if (!(interfaceType == "ScrollingMenuPersonal"))
						{
							return;
						}
						this.scrollingMenuPersonal.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.scrollingMenuPersonal.GetComponent<GraphicRaycaster>().enabled = active;
						}
						this.scrollingMenuPersonalScript.scrollView.enabled = active;
						this.scrollingMenuPersonalScript.scrollViewDetails.enabled = active;
						return;
					}
					else
					{
						if (!(interfaceType == "NPCChest"))
						{
							return;
						}
						this.agent.worldSpaceGUI.npcChest.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.agent.worldSpaceGUI.npcChest.GetComponent<GraphicRaycaster>().enabled = active;
							return;
						}
					}
				}
				else if (num != 2171697849U)
				{
					if (num != 2514093331U)
					{
						if (num != 2851696708U)
						{
							return;
						}
						if (!(interfaceType == "ArcadeGUI"))
						{
							return;
						}
						this.arcadeGUI.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.arcadeGUI.GetComponent<GraphicRaycaster>().enabled = active;
							return;
						}
					}
					else
					{
						if (!(interfaceType == "CharacterSheet"))
						{
							return;
						}
						this.characterSheet.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.characterSheet.GetComponent<GraphicRaycaster>().enabled = active;
						}
						this.characterSheetScript.scrollRect.enabled = active;
						if (this.characterSheetScript.statsScreen != null)
						{
							this.characterSheetScript.statsScreen.scrollRect.enabled = active;
							return;
						}
					}
				}
				else
				{
					if (!(interfaceType == "CharacterCreation"))
					{
						return;
					}
					this.characterCreation.GetComponent<Canvas>().enabled = active;
					this.characterCreation.GetComponent<GraphicRaycaster>().enabled = active;
					this.characterCreationScript.scrollViewLoad.enabled = active;
					this.characterCreationScript.scrollViewTraits.enabled = active;
					this.characterCreationScript.scrollViewItems.enabled = active;
					this.characterCreationScript.scrollViewAbilities.enabled = active;
					this.characterCreationScript.scrollViewBigQuests.enabled = active;
					return;
				}
			}
			else
			{
				if (num > 3526775240U)
				{
					if (num != 3561368323U)
					{
						if (num != 3669106585U)
						{
							if (num != 4272569488U)
							{
								return;
							}
							if (!(interfaceType == "BigMessage"))
							{
								return;
							}
							this.bigMessage.GetComponent<Canvas>().enabled = active;
							if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
							{
								this.bigMessage.GetComponent<GraphicRaycaster>().enabled = active;
								return;
							}
							return;
						}
						else if (!(interfaceType == "ObjectNameDisplay"))
						{
							return;
						}
					}
					else
					{
						if (!(interfaceType == "ObjectButtons"))
						{
							return;
						}
						this.agent.worldSpaceGUI.objectButtons.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.agent.worldSpaceGUI.objectButtons.GetComponent<GraphicRaycaster>().enabled = active;
						}
						if (active)
						{
							return;
						}
						using (IEnumerator enumerator = this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj2 = enumerator.Current;
								((Transform)obj2).gameObject.SetActive(false);
							}
							return;
						}
					}
					this.agent.worldSpaceGUI.objectNameDisplay.GetComponent<Canvas>().enabled = active;
					return;
				}
				if (num != 3024060244U)
				{
					if (num != 3369262303U)
					{
						if (num != 3526775240U)
						{
							return;
						}
						if (!(interfaceType == "StatsScreen"))
						{
							return;
						}
						this.statsScreen.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.statsScreen.GetComponent<GraphicRaycaster>().enabled = active;
						}
						this.statsScreenScript.scrollRect.enabled = active;
						return;
					}
					else
					{
						if (!(interfaceType == "Inventory"))
						{
							return;
						}
						this.invContent.GetComponent<Canvas>().enabled = active;
						if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
						{
							this.invContent.GetComponent<GraphicRaycaster>().enabled = active;
							return;
						}
					}
				}
				else
				{
					if (!(interfaceType == "DialogueBox"))
					{
						return;
					}
					this.dialogueBox.GetComponent<Canvas>().enabled = active;
					if (this.gc.playerAgent.controllerType == "Keyboard" || !active)
					{
						this.dialogueBox.GetComponent<GraphicRaycaster>().enabled = active;
						return;
					}
				}
			}
		}
	}

	public IEnumerator ShowInterfaceAnim(string interfaceType)
	{
		this.interfaceAnimsPlaying++;
		GameObject interfaceGO = this.GetInterfaceGO(interfaceType);
		CanvasGroup myCanvasGroup = interfaceGO.GetComponent<CanvasGroup>();
		RectTransform myRectTransform = interfaceGO.GetComponent<RectTransform>();
		Canvas myCanvas = null;
		if (interfaceType != "ItemButtons")
		{
			this.interfaceAnimPlaying = true;
		}
		if (interfaceType == "OperatingBar")
		{
			myRectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
			myCanvasGroup.alpha = 0f;
		}
		if (interfaceType == "QuestSheet")
		{
			if (this.uiAnims)
			{
				if (!this.gc.loadComplete)
				{
					myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, 1150f);
				}
				float totalTime = 0.2f;
				float elapsedTime = 0f;
				Vector3 originalPosition = myRectTransform.anchoredPosition;
				Vector3 finalPosition = new Vector3(myRectTransform.anchoredPosition.x, 0f);
				totalTime = (1150f - (1150f - originalPosition.y)) / 1150f * totalTime;
				if (this.gc.pixelPerfectCanvases)
				{
					myCanvas = this.questSheet.GetComponent<Canvas>();
					if (myCanvas.pixelPerfect)
					{
						myCanvas.overridePixelPerfect = true;
						myCanvas.pixelPerfect = false;
					}
				}
				while (elapsedTime < totalTime && this.IsInterfaceOpened(interfaceType))
				{
					try
					{
						if (Time.timeScale != 0f)
						{
							elapsedTime += Time.deltaTime * (1f / Time.timeScale);
						}
						if (elapsedTime > totalTime)
						{
							elapsedTime = totalTime;
						}
						float num = elapsedTime / totalTime;
						num = Mathf.Sin(num * 3.1415927f * 0.5f);
						myRectTransform.anchoredPosition = Vector3.Lerp(originalPosition, finalPosition, num);
					}
					catch
					{
						Debug.LogError("QUEST SHEET ISSUE");
						elapsedTime = totalTime;
						myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, 0f);
					}
					yield return null;
				}
				if (this.gc.pixelPerfectCanvases)
				{
					myCanvas.pixelPerfect = true;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, 0f);
				}
				originalPosition = default(Vector3);
				finalPosition = default(Vector3);
			}
			else
			{
				float elapsedTime = 0.1f;
				float totalTime = 0f;
				myCanvasGroup.alpha = 0f;
				while (totalTime < elapsedTime && this.IsInterfaceOpened(interfaceType))
				{
					try
					{
						if (Time.timeScale != 0f)
						{
							totalTime += Time.deltaTime * (1f / Time.timeScale);
						}
						if (totalTime > elapsedTime)
						{
							totalTime = elapsedTime;
						}
						Mathf.Sin(totalTime / elapsedTime * 3.1415927f * 0.5f);
						myCanvasGroup.alpha = totalTime / elapsedTime;
					}
					catch
					{
						Debug.LogError("QUEST SHEET ISSUE");
						totalTime = elapsedTime;
						myCanvasGroup.alpha = 1f;
					}
					yield return null;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					myCanvasGroup.alpha = 1f;
				}
			}
		}
		else if (interfaceType == "Inventory")
		{
			if (this.uiAnims)
			{
				float totalTime = 0.17f;
				float elapsedTime = 0f;
				Vector3 vector = Vector3.zero;
				Vector3 finalPosition = myRectTransform.anchoredPosition;
				Vector3 originalPosition = Vector3.zero;
				if (!this.gc.fourPlayerMode)
				{
					if (this.agent.controllerType == "Keyboard")
					{
						originalPosition = new Vector3(myRectTransform.anchoredPosition.x, -107.3f);
						totalTime = -(320.7f - (320.7f - (finalPosition.y + 107.3f))) / 320.7f * totalTime;
					}
					else
					{
						originalPosition = new Vector3(myRectTransform.anchoredPosition.x, -7.3f);
						totalTime = -(320.7f - (320.7f - (finalPosition.y + 107.3f))) / 320.7f * totalTime;
					}
				}
				else if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
				{
					originalPosition = new Vector3(myRectTransform.anchoredPosition.x, 725f);
					totalTime = -(320.7f - (320.7f + (finalPosition.y - 725f))) / 320.7f * totalTime;
				}
				else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
				{
					originalPosition = new Vector3(myRectTransform.anchoredPosition.x, -7.3f);
					totalTime = -(320.7f - (320.7f - (finalPosition.y + 107.3f))) / 320.7f * totalTime;
				}
				if (this.gc.pixelPerfectCanvases)
				{
					myCanvas = this.invContent.GetComponent<Canvas>();
					if (myCanvas.pixelPerfect)
					{
						myCanvas.overridePixelPerfect = true;
						myCanvas.pixelPerfect = false;
					}
				}
				while (elapsedTime < totalTime && this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > totalTime)
					{
						elapsedTime = totalTime;
					}
					float num2 = elapsedTime / totalTime;
					num2 = Mathf.Sin(num2 * 3.1415927f * 0.5f);
					vector = myRectTransform.anchoredPosition;
					myRectTransform.anchoredPosition = Vector3.Lerp(finalPosition, originalPosition, num2);
					this.panelEdgesK.localPosition += myRectTransform.localPosition - vector;
					myCanvasGroup.alpha = 1f;
					yield return null;
				}
				if (this.gc.pixelPerfectCanvases)
				{
					myCanvas.pixelPerfect = true;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					if (!this.gc.fourPlayerMode)
					{
						if (this.agent.controllerType == "Keyboard")
						{
							myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, -107.3f);
						}
						else
						{
							myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, -7.3f);
						}
					}
					else if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
					{
						myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, 725f);
					}
					else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
					{
						myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, -7.3f);
					}
				}
				finalPosition = default(Vector3);
				originalPosition = default(Vector3);
			}
			else
			{
				float elapsedTime = 0.1f;
				float totalTime = 0f;
				while (totalTime < elapsedTime && this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						totalTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (totalTime > elapsedTime)
					{
						totalTime = elapsedTime;
					}
					Mathf.Sin(totalTime / elapsedTime * 3.1415927f * 0.5f);
					myCanvasGroup.alpha = totalTime / elapsedTime;
					yield return null;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					myCanvasGroup.alpha = 1f;
				}
			}
		}
		else if (interfaceType == "CharacterSheet")
		{
			if (this.uiAnims)
			{
				float totalTime = 0.17f;
				float elapsedTime = 0f;
				Vector3 originalPosition = myRectTransform.anchoredPosition;
				Vector3 finalPosition = Vector3.zero;
				float rightSideXPos = 340f;
				if (this.gc.fourPlayerMode && this.gc.arcadeMode)
				{
					rightSideXPos = 702f;
				}
				if (this.agent == this.gc.playerAgent || this.agent == this.gc.playerAgent3)
				{
					finalPosition = new Vector3(-750f, myRectTransform.anchoredPosition.y);
					totalTime = -(840f - (840f - (originalPosition.x + 750f))) / 840f * totalTime;
				}
				else if (this.agent == this.gc.playerAgent2 || this.agent == this.gc.playerAgent4)
				{
					finalPosition = new Vector3(rightSideXPos, myRectTransform.anchoredPosition.y);
					totalTime = (840f - (840f - (originalPosition.x - rightSideXPos))) / 840f * totalTime;
				}
				if (this.gc.pixelPerfectCanvases)
				{
					myCanvas = this.characterSheet.GetComponent<Canvas>();
					if (myCanvas.pixelPerfect)
					{
						myCanvas.overridePixelPerfect = true;
						myCanvas.pixelPerfect = false;
					}
				}
				while (elapsedTime < totalTime && this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > totalTime)
					{
						elapsedTime = totalTime;
					}
					float num3 = elapsedTime / totalTime;
					num3 = Mathf.Sin(num3 * 3.1415927f * 0.5f);
					myRectTransform.anchoredPosition = Vector3.Lerp(originalPosition, finalPosition, num3);
					myCanvasGroup.alpha = 1f;
					yield return null;
				}
				if (this.gc.pixelPerfectCanvases)
				{
					myCanvas.pixelPerfect = true;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					if (this.agent == this.gc.playerAgent || this.agent == this.gc.playerAgent3)
					{
						myRectTransform.anchoredPosition = new Vector3(-750f, myRectTransform.anchoredPosition.y);
					}
					else if (this.agent == this.gc.playerAgent3 || this.agent == this.gc.playerAgent4)
					{
						myRectTransform.anchoredPosition = new Vector3(rightSideXPos, myRectTransform.anchoredPosition.y);
					}
				}
				originalPosition = default(Vector3);
				finalPosition = default(Vector3);
			}
			else
			{
				float rightSideXPos = 0.1f;
				float elapsedTime = 0f;
				while (elapsedTime < rightSideXPos && this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > rightSideXPos)
					{
						elapsedTime = rightSideXPos;
					}
					Mathf.Sin(elapsedTime / rightSideXPos * 3.1415927f * 0.5f);
					myCanvasGroup.alpha = elapsedTime / rightSideXPos;
					yield return null;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					myCanvasGroup.alpha = 1f;
				}
			}
		}
		else if (interfaceType != "CreditsList")
		{
			if (this.uiAnims)
			{
				if (!this.gc.loadCompleteEarly)
				{
					if (interfaceType == "ScrollingMenuPersonal")
					{
						myRectTransform.localScale = new Vector3(0.5f, 0.5f, 1f);
					}
					else if (interfaceType == "CharacterSelect" && !this.uiAnims)
					{
						myRectTransform.localScale = new Vector3(1f, 1f, 1f);
					}
					else
					{
						myRectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
					}
				}
				float elapsedTime = 0.1f;
				float rightSideXPos = 0f;
				Vector3 finalPosition = myRectTransform.localScale;
				for (int i = 0; i < this.gc.soundHelperList.Count; i++)
				{
					if (this.gc.soundHelperList[i].clipName == "AgentTalk")
					{
						int clipTicks = this.gc.soundHelperList[i].clipTicks;
					}
				}
				Vector3 originalPosition = Vector3.one;
				if (this.gc.fourPlayerMode && this.gc.splitScreen && (interfaceType == "OperatingBar" || interfaceType == "ObjectNameDisplay" || interfaceType == "ObjectButtons"))
				{
					originalPosition = new Vector3(0.8f, 0.8f, 1f);
				}
				else if (this.gc.fourPlayerMode && this.gc.splitScreen && this.gc.sessionDataBig.threePlayer && interfaceType == "Minimap")
				{
					originalPosition = new Vector3(2f, 2f, 1f);
				}
				if (interfaceType == "Minimap")
				{
					interfaceGO.GetComponent<Canvas>().enabled = true;
				}
				if (this.gc.pixelPerfectCanvases)
				{
					if (interfaceType == "BigImage" || interfaceType == "SetSeed" || interfaceType == "BigMessage" || interfaceType == "CreditsList" || interfaceType == "ArcadeGUI" || interfaceType == "CharacterSelect" || interfaceType == "ScrollingMenu" || interfaceType == "ScrollingMenuPersonal" || interfaceType == "CharacterCreation" || interfaceType == "DialogueBox" || interfaceType == "Minimap")
					{
						myCanvas = interfaceGO.GetComponent<Canvas>();
					}
					if (myCanvas != null && myCanvas.pixelPerfect)
					{
						myCanvas.overridePixelPerfect = true;
						myCanvas.pixelPerfect = false;
					}
				}
				while (rightSideXPos < elapsedTime && this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						rightSideXPos += Time.deltaTime * (1f / Time.timeScale);
					}
					if (rightSideXPos > elapsedTime)
					{
						rightSideXPos = elapsedTime;
					}
					float num4 = rightSideXPos / elapsedTime;
					num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
					if (interfaceType == "ScrollingMenuPersonal")
					{
						myRectTransform.localScale = Vector3.Lerp(finalPosition, new Vector3(0.75f, 0.75f, 1f), num4);
					}
					else
					{
						myRectTransform.localScale = Vector3.Lerp(finalPosition, originalPosition, num4);
					}
					myCanvasGroup.alpha = rightSideXPos / elapsedTime;
					yield return null;
				}
				if (this.gc.pixelPerfectCanvases && myCanvas != null)
				{
					myCanvas.pixelPerfect = true;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadCompleteEarly)
				{
					if (interfaceType == "ScrollingMenuPersonal")
					{
						myRectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
					}
					else
					{
						myRectTransform.localScale = originalPosition;
					}
					myCanvasGroup.alpha = 1f;
				}
				finalPosition = default(Vector3);
				originalPosition = default(Vector3);
			}
			else
			{
				float rightSideXPos = 0.1f;
				float elapsedTime = 0f;
				for (int j = 0; j < this.gc.soundHelperList.Count; j++)
				{
					if (this.gc.soundHelperList[j].clipName == "AgentTalk")
					{
						int clipTicks2 = this.gc.soundHelperList[j].clipTicks;
					}
				}
				if (interfaceType == "Minimap")
				{
					interfaceGO.GetComponent<Canvas>().enabled = true;
				}
				while (elapsedTime < rightSideXPos && this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > rightSideXPos)
					{
						elapsedTime = rightSideXPos;
					}
					Mathf.Sin(elapsedTime / rightSideXPos * 3.1415927f * 0.5f);
					myCanvasGroup.alpha = elapsedTime / rightSideXPos;
					yield return null;
				}
				if (this.IsInterfaceOpened(interfaceType) && this.gc.loadCompleteEarly)
				{
					myCanvasGroup.alpha = 1f;
				}
			}
		}
		if (this.IsInterfaceOpened(interfaceType))
		{
			this.SetInterfaceActive(interfaceType, true);
		}
		if (interfaceType != "Minimap")
		{
			this.interfaceAnimPlaying = false;
		}
		if (interfaceType == "CharacterSelect")
		{
			this.characterSelectScript.SelectInitialAgent();
			if (this.gc.multiplayerMode)
			{
				this.gc.chatLog.OpenedChatNoInput();
			}
		}
		if (interfaceType == "QuestSheet" && this.openedQuestSheet)
		{
			if (!this.gc.multiplayerMode)
			{
				this.gc.audioHandler.PauseAllSounds();
				this.gc.playerAgent.mainGUI.noGameplayControl = true;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.gc.playerAgent2.mainGUI.noGameplayControl = true;
					if (this.gc.fourPlayerMode)
					{
						this.gc.playerAgent3.mainGUI.noGameplayControl = true;
						this.gc.playerAgent4.mainGUI.noGameplayControl = true;
					}
				}
				this.gc.SetTimeScaleZero();
				this.gc.playerControl.cantPressGameplayButtons = 1;
			}
			this.gc.playerAgent.mainGUI.invInterface.tooltipCanvas.enabled = false;
			if (this.questSheetScript.openedByPlayer == this.gc.playerAgent)
			{
				this.invInterface.SetTooltipPosition("LowImmediate", "Over");
			}
			else if (this.questSheetScript.openedByPlayer == this.gc.playerAgent2)
			{
				this.gc.playerAgent.mainGUI.invInterface.SetTooltipPosition("LowImmediate", "Over");
			}
			else if (this.questSheetScript.openedByPlayer == this.gc.playerAgent3)
			{
				this.gc.playerAgent.mainGUI.invInterface.SetTooltipPosition("LowImmediate", "Over");
			}
			else if (this.questSheetScript.openedByPlayer == this.gc.playerAgent4)
			{
				this.gc.playerAgent.mainGUI.invInterface.SetTooltipPosition("LowImmediate", "Over");
			}
		}
		if (interfaceType == "ScrollingMenu" && this.openedScrollingMenu && this.scrollingMenuScript.menuType == "Rewards")
		{
			this.gc.playerAgent.mainGUI.noGameplayControl = true;
			this.gc.playerControl.SetCantPressGameplayButtons("All", 1, 0);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.mainGUI.noGameplayControl = true;
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.mainGUI.noGameplayControl = true;
					this.gc.playerAgent4.mainGUI.noGameplayControl = true;
				}
			}
			if (!this.gc.multiplayerMode)
			{
				this.gc.SetTimeScaleZero();
			}
			this.gc.playerControl.cantPressGameplayButtons = 1;
			this.gc.playerAgent.mainGUI.invInterface.tooltipCanvas.enabled = false;
		}
		if (((interfaceType == "Inventory" && this.openedInventory) || (interfaceType == "CharacterSheet" && this.openedCharacterSheet) || (interfaceType == "BigImage" && this.openedBigImage) || (interfaceType == "SetSeed" && this.openedSetSeed) || (interfaceType == "UseOn" && this.agent.worldSpaceGUI.openedUseOn) || (interfaceType == "ObjectButtons" && this.agent.worldSpaceGUI.openedObjectButtons) || this.openedScrollingMenuPersonalSlow) && !this.gc.pauseOnMenus)
		{
			if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus && (!this.agent.interactionHelper.interactingFar || this.agent.interactionHelper.interactingCounter))
			{
				this.gc.mainTimeScale = 0.2f;
			}
			else
			{
				this.gc.mainTimeScale = this.gc.selectedTimeScale;
			}
		}
		this.interfaceAnimsPlaying--;
		yield break;
	}

	public IEnumerator HideInterfaceAnim(string interfaceType)
	{
		this.interfaceAnimsPlaying++;
		GameObject interfaceGO = this.GetInterfaceGO(interfaceType);
		CanvasGroup myCanvasGroup = interfaceGO.GetComponent<CanvasGroup>();
		RectTransform myRectTransform = interfaceGO.GetComponent<RectTransform>();
		if (((interfaceType == "Inventory" && !this.openedInventory) || (interfaceType == "CharacterSheet" && !this.openedCharacterSheet) || (interfaceType == "StatsScreen" && !this.openedStatsScreen) || (interfaceType == "BigImage" && !this.openedBigImage) || (interfaceType == "SetSeed" && !this.openedSetSeed) || (interfaceType == "UseOn" && !this.agent.worldSpaceGUI.openedUseOn) || (interfaceType == "ObjectButtons" && !this.agent.worldSpaceGUI.openedObjectButtons) || this.openedScrollingMenuPersonalSlow) && !this.gc.pauseOnMenus && this.invInterface.draggedInvItem == null && this.invInterface.thrownItem == null && !this.showingTarget)
		{
			bool flag = true;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.agent != this.gc.playerAgentList[i])
					{
						Agent agent = this.gc.playerAgentList[i];
						if (agent.mainGUI.openedInventory || agent.mainGUI.openedCharacterSheet || agent.mainGUI.openedBigImage || agent.mainGUI.openedBigMessage || agent.mainGUI.openedSetSeed || agent.mainGUI.openedStatsScreen || agent.worldSpaceGUI.openedUseOn || agent.worldSpaceGUI.openedObjectButtons || (agent.mainGUI.invInterface.draggedInvItem != null && agent.mainGUI.invInterface.thrownItem != null && !agent.mainGUI.showingTarget))
						{
							flag = false;
						}
					}
				}
			}
			if (interfaceType == "Inventory" && this.openedScrollingMenu && this.scrollingMenuScript.menuType == "FreeItems")
			{
				flag = false;
			}
			if (flag)
			{
				this.gc.mainTimeScale = this.gc.selectedTimeScale;
			}
		}
		if (interfaceType != "ItemButtons")
		{
			this.interfaceAnimPlaying = true;
		}
		if (interfaceType == "QuestSheet")
		{
			if (this.uiAnims)
			{
				if (!this.gc.loadComplete)
				{
					myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, 1150f);
				}
				float totalTime = 0.2f;
				float elapsedTime = 0f;
				Vector3 originalPosition = myRectTransform.anchoredPosition;
				Vector3 finalPosition = new Vector3(myRectTransform.anchoredPosition.x, 1150f);
				totalTime = (1150f - originalPosition.y) / 1150f * totalTime;
				if (this.gc.pixelPerfectCanvases)
				{
					this.questSheet.GetComponent<Canvas>().pixelPerfect = false;
				}
				while (elapsedTime < totalTime && !this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > totalTime)
					{
						elapsedTime = totalTime;
					}
					float num = elapsedTime / totalTime;
					num = Mathf.Sin(num * 3.1415927f * 0.5f);
					myRectTransform.anchoredPosition = Vector3.Lerp(originalPosition, finalPosition, num);
					yield return null;
				}
				if (!this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, 1150f);
				}
				originalPosition = default(Vector3);
				finalPosition = default(Vector3);
			}
			else
			{
				float elapsedTime = 0.1f;
				float totalTime = 0f;
				while (totalTime < elapsedTime && !this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						totalTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (totalTime > elapsedTime)
					{
						totalTime = elapsedTime;
					}
					Mathf.Sin(totalTime / elapsedTime * 3.1415927f * 0.5f);
					myCanvasGroup.alpha = 1f - totalTime / elapsedTime;
					yield return null;
				}
				if (!this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					myCanvasGroup.alpha = 0f;
				}
			}
		}
		else if (interfaceType == "Inventory")
		{
			if (this.uiAnims)
			{
				float totalTime = 0.17f;
				float elapsedTime = 0f;
				Vector3 vector = Vector3.zero;
				Vector3 finalPosition = myRectTransform.anchoredPosition;
				Vector3 originalPosition = Vector3.zero;
				if (!this.gc.fourPlayerMode)
				{
					if (this.agent.controllerType == "Keyboard")
					{
						originalPosition = new Vector3(myRectTransform.anchoredPosition.x, -428f);
						if (!this.gc.loadComplete)
						{
							myRectTransform.anchoredPosition = originalPosition;
						}
						else
						{
							totalTime = (320.7f + (107.3f + finalPosition.y)) / 320.7f * totalTime;
						}
					}
					else
					{
						originalPosition = new Vector3(myRectTransform.anchoredPosition.x, -448f);
						if (!this.gc.loadComplete)
						{
							myRectTransform.anchoredPosition = originalPosition;
						}
						else
						{
							totalTime = (320.7f + (107.3f + finalPosition.y)) / 320.7f * totalTime;
						}
					}
				}
				else if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
				{
					originalPosition = new Vector3(myRectTransform.anchoredPosition.x, 1145f);
					if (!this.gc.loadComplete)
					{
						myRectTransform.anchoredPosition = originalPosition;
					}
					else
					{
						totalTime = (320.7f + (725f - finalPosition.y)) / 320.7f * totalTime;
					}
				}
				else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
				{
					originalPosition = new Vector3(myRectTransform.anchoredPosition.x, -448f);
					if (!this.gc.loadComplete)
					{
						myRectTransform.anchoredPosition = originalPosition;
					}
					else
					{
						totalTime = (320.7f + (107.3f + finalPosition.y)) / 320.7f * totalTime;
					}
				}
				if (this.gc.pixelPerfectCanvases)
				{
					this.invContent.GetComponent<Canvas>().pixelPerfect = false;
				}
				while (elapsedTime < totalTime && !this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > totalTime)
					{
						elapsedTime = totalTime;
					}
					float num2 = elapsedTime / totalTime;
					num2 = Mathf.Sin(num2 * 3.1415927f * 0.5f);
					vector = myRectTransform.anchoredPosition;
					myRectTransform.anchoredPosition = Vector3.Lerp(finalPosition, originalPosition, num2);
					this.panelEdgesK.localPosition += myRectTransform.localPosition - vector;
					myCanvasGroup.alpha = 1f;
					yield return null;
				}
				if (!this.gc.fourPlayerMode)
				{
					if (!this.IsInterfaceOpened(interfaceType))
					{
						if (this.agent.controllerType == "Keyboard")
						{
							myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, -428f);
						}
						else
						{
							myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, -448f);
						}
					}
				}
				else if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
				{
					myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, 1145f);
				}
				else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
				{
					myRectTransform.anchoredPosition = new Vector3(myRectTransform.anchoredPosition.x, -448f);
				}
				finalPosition = default(Vector3);
				originalPosition = default(Vector3);
			}
			else
			{
				float elapsedTime = 0.1f;
				float totalTime = 0f;
				while (totalTime < elapsedTime && !this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						totalTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (totalTime > elapsedTime)
					{
						totalTime = elapsedTime;
					}
					Mathf.Sin(totalTime / elapsedTime * 3.1415927f * 0.5f);
					myCanvasGroup.alpha = 1f - totalTime / elapsedTime;
					yield return null;
				}
				myCanvasGroup.alpha = 0f;
			}
		}
		else if (interfaceType == "CharacterSheet")
		{
			if (this.uiAnims)
			{
				float totalTime = 0.17f;
				float elapsedTime = 0f;
				Vector3 originalPosition = myRectTransform.anchoredPosition;
				Vector3 finalPosition = Vector3.zero;
				float leftSideXPos = -1590f;
				if (this.gc.fourPlayerMode && this.gc.arcadeMode)
				{
					leftSideXPos = -1180f;
				}
				if (this.agent == this.gc.playerAgent || this.agent == this.gc.playerAgent3)
				{
					finalPosition = new Vector3(leftSideXPos, myRectTransform.anchoredPosition.y);
					if (!this.gc.loadComplete)
					{
						myRectTransform.anchoredPosition = finalPosition;
					}
					else
					{
						totalTime = (840f + (750f + originalPosition.x)) / 840f * totalTime;
					}
				}
				else if (this.agent == this.gc.playerAgent2 || this.agent == this.gc.playerAgent4)
				{
					finalPosition = new Vector3(1180f, myRectTransform.anchoredPosition.y);
					if (!this.gc.loadComplete)
					{
						myRectTransform.anchoredPosition = finalPosition;
					}
					else
					{
						totalTime = (840f + (340f - originalPosition.x)) / 840f * totalTime;
					}
				}
				if (this.gc.pixelPerfectCanvases)
				{
					this.characterSheet.GetComponent<Canvas>().pixelPerfect = false;
				}
				while (elapsedTime < totalTime && !this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > totalTime)
					{
						elapsedTime = totalTime;
					}
					float num3 = elapsedTime / totalTime;
					num3 = Mathf.Sin(num3 * 3.1415927f * 0.5f);
					myRectTransform.anchoredPosition = Vector3.Lerp(originalPosition, finalPosition, num3);
					myCanvasGroup.alpha = 1f;
					yield return null;
				}
				if (!this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					if (this.agent == this.gc.playerAgent || this.agent == this.gc.playerAgent3)
					{
						myRectTransform.anchoredPosition = new Vector3(leftSideXPos, myRectTransform.anchoredPosition.y);
					}
					else if (this.agent == this.gc.playerAgent2 || this.agent == this.gc.playerAgent4)
					{
						myRectTransform.anchoredPosition = new Vector3(1180f, myRectTransform.anchoredPosition.y);
					}
				}
				originalPosition = default(Vector3);
				finalPosition = default(Vector3);
			}
			else
			{
				float leftSideXPos = 0.1f;
				float elapsedTime = 0f;
				if (this.gc.fourPlayerMode && this.gc.arcadeMode)
				{
				}
				while (elapsedTime < leftSideXPos && !this.IsInterfaceOpened(interfaceType))
				{
					if (Time.timeScale != 0f)
					{
						elapsedTime += Time.deltaTime * (1f / Time.timeScale);
					}
					if (elapsedTime > leftSideXPos)
					{
						elapsedTime = leftSideXPos;
					}
					Mathf.Sin(elapsedTime / leftSideXPos * 3.1415927f * 0.5f);
					myCanvasGroup.alpha = 1f - elapsedTime / leftSideXPos;
					yield return null;
				}
				if (!this.IsInterfaceOpened(interfaceType) && this.gc.loadComplete)
				{
					myCanvasGroup.alpha = 0f;
				}
			}
		}
		else if (this.uiAnims)
		{
			float elapsedTime = 0.1f;
			if (this.justClosedCharacterSelectMultiplayer && interfaceType == "CharacterSelect")
			{
				elapsedTime = 0f;
				this.justClosedCharacterSelectMultiplayer = false;
			}
			float leftSideXPos = 0f;
			if (this.menuGUI.onMenu && this.menuGUI.endedGame)
			{
				elapsedTime = 0f;
			}
			Vector3 finalPosition = myRectTransform.localScale;
			Vector3 originalPosition = new Vector3(0.75f, 0.75f, 1f);
			if (interfaceType == "ScrollingMenuPersonal")
			{
				originalPosition = new Vector3(0.5f, 0.5f, 1f);
			}
			else if (interfaceType == "CharacterSelect" && !this.uiAnims)
			{
				originalPosition = new Vector3(1f, 1f, 1f);
			}
			if (!this.gc.loadComplete)
			{
				if (interfaceType == "ScrollingMenuPersonal")
				{
					myRectTransform.localScale = new Vector3(0.5f, 0.5f, 1f);
				}
				else if (interfaceType == "CharacterSelect" && !this.uiAnims)
				{
					myRectTransform.localScale = new Vector3(1f, 1f, 1f);
				}
				else
				{
					myRectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
				}
			}
			if (this.gc.pixelPerfectCanvases)
			{
				Canvas canvas = null;
				if (interfaceType == "BigImage" || interfaceType == "SetSeed" || interfaceType == "BigMessage" || interfaceType == "CreditsList" || interfaceType == "ArcadeGUI" || interfaceType == "CharacterSelect" || interfaceType == "ScrollingMenu" || interfaceType == "ScrollingMenuPersonal" || interfaceType == "CharacterCreation" || interfaceType == "DialogueBox" || interfaceType == "Minimap")
				{
					canvas = interfaceGO.GetComponent<Canvas>();
				}
				if (canvas != null)
				{
					canvas.pixelPerfect = false;
				}
			}
			while (leftSideXPos < elapsedTime && !this.IsInterfaceOpened(interfaceType))
			{
				if (Time.timeScale != 0f)
				{
					leftSideXPos += Time.deltaTime * (1f / Time.timeScale);
				}
				if (leftSideXPos > elapsedTime)
				{
					leftSideXPos = elapsedTime;
				}
				float num4 = leftSideXPos / elapsedTime;
				num4 = Mathf.Sin(num4 * 3.1415927f * 0.5f);
				myRectTransform.localScale = Vector3.Lerp(finalPosition, originalPosition, num4);
				myCanvasGroup.alpha = 1f - leftSideXPos / elapsedTime;
				yield return null;
			}
			if (!this.IsInterfaceOpened(interfaceType))
			{
				if (interfaceType == "ScrollingMenuPersonal")
				{
					myRectTransform.localScale = new Vector3(0.5f, 0.5f, 1f);
				}
				else if (interfaceType == "CharacterSelect" && !this.uiAnims)
				{
					myRectTransform.localScale = new Vector3(1f, 1f, 1f);
				}
				else
				{
					myRectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
				}
				if (interfaceType == "ScrollingMenu")
				{
					this.scrollingMenuScript.scrollViewNew.gameObject.SetActive(false);
				}
				else if (interfaceType == "ScrollingMenuPersonal")
				{
					this.scrollingMenuPersonalScript.scrollViewNew.gameObject.SetActive(false);
				}
				myCanvasGroup.alpha = 0f;
				if (interfaceType == "ObjectNameDisplay")
				{
					this.agent.worldSpaceGUI.objectNameDisplayText.text = "";
					this.agent.worldSpaceGUI.objectNameDisplayTextRect.sizeDelta = new Vector2(0f, this.agent.worldSpaceGUI.objectNameDisplayTextRect.sizeDelta.y);
					this.agent.worldSpaceGUI.objectNameDisplayBackgroundRect.sizeDelta = new Vector2(0f, this.agent.worldSpaceGUI.objectNameDisplayBackgroundRect.sizeDelta.y);
					this.agent.worldSpaceGUI.objectNameDisplayPanelEdgesRect.sizeDelta = new Vector2(0f, this.agent.worldSpaceGUI.objectNameDisplayPanelEdgesRect.sizeDelta.y);
					this.agent.wasInteractingCounter = false;
					this.agent.wasInteractingFar = false;
				}
			}
			finalPosition = default(Vector3);
			originalPosition = default(Vector3);
		}
		else
		{
			float leftSideXPos = 0.1f;
			if (this.justClosedCharacterSelectMultiplayer && interfaceType == "CharacterSelect")
			{
				leftSideXPos = 0f;
				this.justClosedCharacterSelectMultiplayer = false;
			}
			float elapsedTime = 0f;
			if (this.menuGUI.onMenu && this.menuGUI.endedGame)
			{
				leftSideXPos = 0f;
			}
			if (!this.gc.loadComplete)
			{
				if (interfaceType == "ScrollingMenuPersonal")
				{
					myRectTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
				}
				else
				{
					myRectTransform.localScale = new Vector3(1f, 1f, 1f);
				}
			}
			while (elapsedTime < leftSideXPos && !this.IsInterfaceOpened(interfaceType))
			{
				if (Time.timeScale != 0f)
				{
					elapsedTime += Time.deltaTime * (1f / Time.timeScale);
				}
				if (elapsedTime > leftSideXPos)
				{
					elapsedTime = leftSideXPos;
				}
				Mathf.Sin(elapsedTime / leftSideXPos * 3.1415927f * 0.5f);
				myCanvasGroup.alpha = 1f - elapsedTime / leftSideXPos;
				yield return null;
			}
			if (!this.IsInterfaceOpened(interfaceType))
			{
				if (interfaceType == "ScrollingMenu")
				{
					this.scrollingMenuScript.scrollViewNew.gameObject.SetActive(false);
				}
				else if (interfaceType == "ScrollingMenuPersonal")
				{
					this.scrollingMenuPersonalScript.scrollViewNew.gameObject.SetActive(false);
				}
				myCanvasGroup.alpha = 0f;
				if (interfaceType == "ObjectNameDisplay")
				{
					this.agent.worldSpaceGUI.objectNameDisplayText.text = "";
					this.agent.worldSpaceGUI.objectNameDisplayTextRect.sizeDelta = new Vector2(0f, this.agent.worldSpaceGUI.objectNameDisplayTextRect.sizeDelta.y);
					this.agent.worldSpaceGUI.objectNameDisplayBackgroundRect.sizeDelta = new Vector2(0f, this.agent.worldSpaceGUI.objectNameDisplayBackgroundRect.sizeDelta.y);
					this.agent.worldSpaceGUI.objectNameDisplayPanelEdgesRect.sizeDelta = new Vector2(0f, this.agent.worldSpaceGUI.objectNameDisplayPanelEdgesRect.sizeDelta.y);
					this.agent.wasInteractingCounter = false;
					this.agent.wasInteractingFar = false;
				}
			}
		}
		interfaceType == "ItemButtons";
		if (interfaceType == "ObjectButtons")
		{
			this.agent.worldSpaceGUI.openedObjectButtons2 = false;
		}
		if (!this.IsInterfaceOpened(interfaceType))
		{
			this.SetInterfaceActive(interfaceType, false);
		}
		if (interfaceType == "OperatingBar")
		{
			myCanvasGroup.alpha = 0f;
		}
		this.invInterface.HideTooltip();
		yield return null;
		this.interfaceAnimPlaying = false;
		this.interfaceAnimsPlaying--;
		yield break;
	}

	public bool CanSpeedUp()
	{
		return !this.showingInterface && !this.gc.pauseOnMenus && this.invInterface.draggedInvItem == null && this.invInterface.thrownItem == null && !this.showingTarget && !this.menuGUI.onMenu;
	}

	public bool CanSpeedUpSpecialCase()
	{
		return !this.showingInterface && !this.gc.pauseOnMenus && this.invInterface.draggedInvItem == null && this.invInterface.thrownItem == null && !this.showingTarget;
	}

	public bool CanSpeedUpAfterScrollingMenu()
	{
		return !this.gc.pauseOnMenus && this.invInterface.draggedInvItem == null && this.invInterface.thrownItem == null && !this.showingTarget && !this.menuGUI.onMenu;
	}

	public void CheckMouseOver()
	{
		this.PED.position = Input.mousePosition;
		this.HITS.Clear();
		if (this.showingInterface)
		{
			EventSystem.current.RaycastAll(this.PED, this.HITS);
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			if (EventSystem.current.currentSelectedGameObject != null && EventSystem.current.currentSelectedGameObject.CompareTag("InputField"))
			{
				flag3 = true;
			}
			if (!flag3)
			{
				for (int i = 0; i < this.HITS.Count; i++)
				{
					GameObject gameObject = this.HITS[i].gameObject;
					if (gameObject.CompareTag("Blocker"))
					{
						break;
					}
					if (gameObject.CompareTag("Button") && !flag2)
					{
						bool flag4 = true;
						try
						{
							if (gameObject.GetComponentInParent<MainGUI>().agent.controllerType != "Keyboard")
							{
								flag4 = false;
							}
						}
						catch
						{
						}
						try
						{
							if (gameObject.GetComponentInParent<WorldSpaceGUI>().agent.controllerType != "Keyboard")
							{
								flag4 = false;
							}
						}
						catch
						{
						}
						if (flag4)
						{
							gameObject.GetComponent<Button>().Select();
							this.agent.worldSpaceGUI.overInterface = true;
							flag = true;
							flag2 = true;
						}
					}
					else if (gameObject.CompareTag("InvSlot"))
					{
						InvSlot component = gameObject.GetComponent<InvSlot>();
						if (component.agent != null && component.agent.controllerType == "Keyboard")
						{
							if (this.invInterface.onPlayer2QuestSheet())
							{
								return;
							}
							component.EnteredSlot();
							if (component.slotType == "Chest" || component.slotType == "NPCChest" || component.slotType == "UseOn")
							{
								this.agent.worldSpaceGUI.overInterface = true;
							}
							else
							{
								this.overInterface = true;
							}
							flag = true;
						}
					}
					else
					{
						if (gameObject.CompareTag("InputField"))
						{
							this.overInterface = true;
							flag = true;
							break;
						}
						if (gameObject.CompareTag("MenuBackground"))
						{
							break;
						}
					}
				}
				if (this.gc.multiplayerMode && EventSystem.current.currentSelectedGameObject == this.gc.chatLog.inputFieldGo)
				{
					this.overInterface = true;
					flag = true;
				}
				if (!flag)
				{
					EventSystem.current.SetSelectedGameObject(null);
					this.agent.worldSpaceGUI.overInterface = false;
					return;
				}
			}
		}
		else
		{
			bool flag5 = false;
			if (this.invInterface != null)
			{
				for (int j = 0; j < this.invInterface.Slots.Count; j++)
				{
					if (this.invInterface.Slots[j].overSlot)
					{
						flag5 = true;
					}
				}
			}
			if (this.gc.chatLog.overChatlog || this.openedCharacterSelect)
			{
				flag5 = true;
				this.overInterface = true;
			}
			if (!flag5)
			{
				this.overInterface = false;
				if (this.agent != null)
				{
					this.agent.worldSpaceGUI.overInterface = false;
				}
			}
		}
	}

	public Selectable findSelectable(string dir)
	{
		if (this.curSelected.CompareTag("InvSlot") || this.curSelected.name != "TakeAllButton")
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			if (this.openedItemButtons)
			{
				if (dir == "N")
				{
					return this.invInterface.itemButtons.transform.GetChild(4).GetComponent<Selectable>();
				}
				if (dir == "S")
				{
					return this.invInterface.itemButtons.transform.GetChild(1).GetComponent<Selectable>();
				}
				if (dir == "E")
				{
					return this.invInterface.itemButtons.transform.GetChild(3).GetComponent<Selectable>();
				}
				if (dir == "W")
				{
					return this.invInterface.itemButtons.transform.GetChild(2).GetComponent<Selectable>();
				}
			}
			if (this.agent.worldSpaceGUI.openedObjectButtons)
			{
				int num5 = 0;
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(1).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(2).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(3).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(4).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(5).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(6).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(7).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(8).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(9).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(10).gameObject.activeSelf)
				{
					num5++;
				}
				if (this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(11).gameObject.activeSelf)
				{
					num5++;
				}
				if (dir == "N")
				{
					if (this.curSelectedChild == 0)
					{
						this.curSelectedChild = num5;
					}
					else
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild - 1, 0, num5);
					}
				}
				if (dir == "S")
				{
					if (this.curSelectedChild == num5)
					{
						this.curSelectedChild = 0;
					}
					else
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild + 1, 0, num5);
					}
				}
				return this.agent.worldSpaceGUI.objectButtons.transform.GetChild(0).transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
			}
			if (this.openedScrollingMenu)
			{
				int num6 = (int)this.scrollingMenuScript.numButtons;
				if (this.scrollingMenuScript.canPressButtons)
				{
					if (dir == "N")
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild - 1, 0, num6 - 1);
					}
					if (dir == "S")
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild + 1, 0, num6 - 1);
					}
				}
				if (this.scrollingMenuScript.usingEfficientScroller)
				{
					return this.scrollingMenuScript.scrollerController.myScroller.GetCellViewAtDataIndex(this.curSelectedChild).GetComponent<Selectable>();
				}
				return this.scrollingMenuScript.content.transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
			}
			else if (this.openedScrollingMenuPersonal)
			{
				int num7 = (int)this.scrollingMenuPersonalScript.numButtons;
				if (this.scrollingMenuPersonalScript.canPressButtons)
				{
					if (dir == "N")
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild - 1, 0, num7 - 1);
					}
					if (dir == "S")
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild + 1, 0, num7 - 1);
					}
				}
				if (this.scrollingMenuPersonalScript.usingEfficientScroller)
				{
					return this.scrollingMenuPersonalScript.scrollerController.myScroller.GetCellViewAtDataIndex(this.curSelectedChild).GetComponent<Selectable>();
				}
				return this.scrollingMenuPersonalScript.content.transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
			}
			else
			{
				if (this.openedCharacterCreation)
				{
					if (this.characterCreationScript.selectedSpace == "Load")
					{
						int num8 = (int)this.characterCreationScript.numButtonsLoad;
						if (num8 == 0)
						{
							return null;
						}
						if (this.characterCreationScript.canPressButtons)
						{
							if (dir == "N")
							{
								this.curSelectedChild = Mathf.Clamp(this.curSelectedChild - 1, 0, num8 - 1);
							}
							if (dir == "S")
							{
								this.curSelectedChild = Mathf.Clamp(this.curSelectedChild + 1, 0, num8 - 1);
							}
						}
						if (this.scrollingMenuScript.usingEfficientScroller)
						{
							return this.characterCreationScript.scrollerControllerLoad.myScroller.GetCellViewAtDataIndex(this.curSelectedChild).GetComponent<Selectable>();
						}
						return this.characterCreationScript.contentLoad.transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
					}
					else if (this.characterCreationScript.selectedSpace == "Traits")
					{
						int num8 = (int)this.characterCreationScript.numButtonsTraits + 1;
						if (this.characterCreationScript.canPressButtons)
						{
							if (dir == "N")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildTraits - 1, 0, num8 - 1);
							}
							if (dir == "S")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildTraits + 1, 0, num8 - 1);
							}
							this.characterCreationScript.curSelectedChildTraits = this.curSelectedChild;
						}
						if (this.scrollingMenuScript.usingEfficientScroller)
						{
							return this.characterCreationScript.scrollerControllerTraits.myScroller.GetCellViewAtDataIndex(this.curSelectedChild).GetComponent<Selectable>();
						}
						return this.characterCreationScript.contentTraits.transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
					}
					else if (this.characterCreationScript.selectedSpace == "Items")
					{
						int num8 = (int)this.characterCreationScript.numButtonsItems + 1;
						if (this.characterCreationScript.canPressButtons)
						{
							if (dir == "N")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildItems - 1, 0, num8 - 1);
							}
							if (dir == "S")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildItems + 1, 0, num8 - 1);
							}
							this.characterCreationScript.curSelectedChildItems = this.curSelectedChild;
						}
						if (this.scrollingMenuScript.usingEfficientScroller)
						{
							return this.characterCreationScript.scrollerControllerItems.myScroller.GetCellViewAtDataIndex(this.curSelectedChild).GetComponent<Selectable>();
						}
						return this.characterCreationScript.contentItems.transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
					}
					else if (this.characterCreationScript.selectedSpace == "Abilities")
					{
						int num8 = (int)this.characterCreationScript.numButtonsAbilities;
						if (this.characterCreationScript.canPressButtons)
						{
							if (dir == "N")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildAbilities - 1, 0, num8 - 1);
							}
							if (dir == "S")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildAbilities + 1, 0, num8 - 1);
							}
							this.characterCreationScript.curSelectedChildAbilities = this.curSelectedChild;
						}
						if (this.scrollingMenuScript.usingEfficientScroller)
						{
							return this.characterCreationScript.scrollerControllerAbilities.myScroller.GetCellViewAtDataIndex(this.curSelectedChild).GetComponent<Selectable>();
						}
						return this.characterCreationScript.contentAbilities.transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
					}
					else if (this.characterCreationScript.selectedSpace == "BigQuest")
					{
						int num8 = (int)this.characterCreationScript.numButtonsBigQuests;
						if (this.characterCreationScript.canPressButtons)
						{
							if (dir == "N")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildBigQuests - 1, 0, num8 - 1);
							}
							if (dir == "S")
							{
								this.curSelectedChild = Mathf.Clamp(this.characterCreationScript.curSelectedChildBigQuests + 1, 0, num8 - 1);
							}
							this.characterCreationScript.curSelectedChildBigQuests = this.curSelectedChild;
						}
						if (this.scrollingMenuScript.usingEfficientScroller)
						{
							return this.characterCreationScript.scrollerControllerBigQuests.myScroller.GetCellViewAtDataIndex(this.curSelectedChild).GetComponent<Selectable>();
						}
						return this.characterCreationScript.contentBigQuests.transform.GetChild(this.curSelectedChild).GetComponent<Selectable>();
					}
				}
				else if (this.curSelected.name.Contains("Selectable"))
				{
					if (dir == "N")
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild - 1, 0, 3);
					}
					if (dir == "S")
					{
						this.curSelectedChild = Mathf.Clamp(this.curSelectedChild + 1, 0, 3);
					}
					string text = "";
					if (dir == "E")
					{
						text = "Down";
					}
					if (dir == "W")
					{
						text = "Up";
					}
					if (text != "")
					{
						if (this.curSelected.name == "SelectableHairType")
						{
							this.characterSelectScript.ChangeHairType(text, this.agent);
						}
						else if (this.curSelected.name == "SelectableHairColor")
						{
							this.characterSelectScript.ChangeHairColor(text, this.agent);
						}
						else if (this.curSelected.name == "SelectableFacialHairType")
						{
							this.characterSelectScript.ChangeFacialHairType(text, this.agent);
						}
						else if (this.curSelected.name == "SelectableSkinColor")
						{
							this.characterSelectScript.ChangeSkinColor(text, this.agent);
						}
						else
						{
							this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
						}
					}
					if (this.agent.isPlayer == 1)
					{
						return this.characterSelectScript.player1Tr.Find("CharacterSelectSelectables").transform.GetChild(this.curSelectedChild).transform.GetChild(0).GetComponent<Selectable>();
					}
					if (this.agent.isPlayer == 2)
					{
						return this.characterSelectScript.player2Tr.Find("CharacterSelectSelectables").transform.GetChild(this.curSelectedChild).transform.GetChild(0).GetComponent<Selectable>();
					}
					if (this.agent.isPlayer == 3)
					{
						return this.characterSelectScript.player3Tr.Find("CharacterSelectSelectables").transform.GetChild(this.curSelectedChild).transform.GetChild(0).GetComponent<Selectable>();
					}
					if (this.agent.isPlayer == 4)
					{
						return this.characterSelectScript.player4Tr.Find("CharacterSelectSelectables").transform.GetChild(this.curSelectedChild).transform.GetChild(0).GetComponent<Selectable>();
					}
				}
				else if (this.curSelected.GetComponent<InvSlot>().slotType == "Chest")
				{
					int totalSlotNumber = this.curSelected.GetComponent<InvSlot>().totalSlotNumber;
					num3 = totalSlotNumber + 1;
					if (num3 == this.invInterface.firstChestSlot + 3 && dir == "E" && this.agent.isPlayer == 2 && !this.gc.fourPlayerMode)
					{
						if (this.lastSelectedPlayerSlotChest == null)
						{
							num3 = 20;
						}
						else if (dir == "E")
						{
							return this.lastSelectedPlayerSlotChest;
						}
					}
					else if (num3 == this.invInterface.firstChestSlot + 3 && dir == "E")
					{
						num3--;
					}
					num4 = totalSlotNumber - 1;
					if (num4 == this.invInterface.firstChestSlot - 1 && dir == "W" && this.agent.isPlayer == 1 && !this.gc.fourPlayerMode)
					{
						if (this.lastSelectedPlayerSlotChest == null)
						{
							num4 = 24;
						}
						else if (dir == "W")
						{
							return this.lastSelectedPlayerSlotChest;
						}
					}
					else if (num4 == this.invInterface.firstChestSlot - 1 && dir == "W")
					{
						num4++;
					}
					if (this.gc.fourPlayerMode && dir == "N")
					{
						int slotNumber = this.curSelected.GetComponent<InvSlot>().slotNumber;
						if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
						{
							num = slotNumber + 16;
						}
						else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
						{
							return this.curSelected;
						}
					}
					else
					{
						if (dir == "S")
						{
							this.invInterface.ShowTooltip(Vector3.zero, this.invInterface.Slots[this.invInterface.firstChestSlot]);
							return this.agent.worldSpaceGUI.takeAllButton.GetComponent<Selectable>();
						}
						if (dir == "N")
						{
							return this.curSelected;
						}
						if (dir == "N")
						{
							num = totalSlotNumber - 20;
						}
					}
				}
				else if (this.curSelected.GetComponent<InvSlot>().slotType == "NPCChest")
				{
					int totalSlotNumber2 = this.curSelected.GetComponent<InvSlot>().totalSlotNumber;
					num3 = totalSlotNumber2 + 1;
					if (num3 == this.invInterface.firstNPCChestSlot + 5 && dir == "E" && this.agent.isPlayer == 2 && !this.gc.fourPlayerMode)
					{
						if (this.lastSelectedPlayerSlotChest == null)
						{
							num3 = 20;
						}
						else if (dir == "E")
						{
							return this.lastSelectedPlayerSlotChest;
						}
					}
					else if (num3 == this.invInterface.firstNPCChestSlot + 5 && dir == "E")
					{
						num3--;
					}
					num4 = totalSlotNumber2 - 1;
					if (num4 == this.invInterface.firstNPCChestSlot - 1 && dir == "W" && this.agent.isPlayer == 1 && !this.gc.fourPlayerMode)
					{
						if (this.lastSelectedPlayerSlotChest == null)
						{
							num4 = 24;
						}
						else if (dir == "W")
						{
							return this.lastSelectedPlayerSlotChest;
						}
					}
					else if (num4 == this.invInterface.firstNPCChestSlot - 1 && dir == "W")
					{
						num4++;
					}
					if (this.gc.fourPlayerMode)
					{
						int slotNumber2 = this.curSelected.GetComponent<InvSlot>().slotNumber;
						if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
						{
							if (dir == "N")
							{
								num = slotNumber2 + 15;
							}
							else if (dir == "S")
							{
								return this.curSelected;
							}
						}
						else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
						{
							if (dir == "S")
							{
								num2 = slotNumber2 + 20;
							}
							else if (dir == "N")
							{
								return this.curSelected;
							}
						}
					}
					else
					{
						if (dir == "S")
						{
							return this.curSelected;
						}
						if (dir == "N")
						{
							return this.curSelected;
						}
						if (dir == "N")
						{
							num = totalSlotNumber2 - 15;
						}
					}
				}
				else if (this.curSelected.GetComponent<InvSlot>().slotType == "CharacterSelect")
				{
					int num9 = this.curSelected.GetComponent<InvSlot>().totalSlotNumber;
					if (this.agent.isPlayer == 2 && this.gc.playerAgent.controllerType == "Keyboard" && this.gc.coopMode)
					{
						num9 += 10;
					}
					this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
					num2 = num9 + 8;
					if (num2 > 110)
					{
						num2 -= 8;
					}
					num = num9 - 8;
					if (num < 63)
					{
						num += 8;
					}
					num3 = num9 + 1;
					if (num3 == 71 || num3 == 79 || num3 == 87 || num3 == 95 || num3 == 103 || num3 == 111)
					{
						num3--;
					}
					num4 = num9 - 1;
					if (num4 == 62 || num4 == 70 || num4 == 78 || num4 == 86 || num4 == 94 || num4 == 102)
					{
						num4++;
					}
				}
				else
				{
					int slotNumber3 = this.curSelected.GetComponent<InvSlot>().slotNumber;
					num2 = slotNumber3 + 5;
					if (num2 >= 25 && num2 < 30)
					{
						num2 -= 25;
					}
					else if (num2 >= 20 && num2 < 25)
					{
						num2 -= 5;
					}
					num = slotNumber3 - 5;
					if (num >= 15 && num < 20)
					{
						num += 5;
					}
					else if (num < 0)
					{
						num += 25;
					}
					num3 = slotNumber3 + 1;
					if (num3 == 5 || num3 == 10 || num3 == 15 || num3 == 20 || num3 == 25)
					{
						num3--;
					}
					num4 = slotNumber3 - 1;
					if (num4 == -1 || num4 == 4 || num4 == 9 || num4 == 14 || num4 == 19)
					{
						num4++;
					}
					if (this.agent.worldSpaceGUI.openedChest && !this.invInterface.draggedItem.activeSelf)
					{
						if (this.gc.fourPlayerMode)
						{
							if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
							{
								int num10 = slotNumber3 + 5;
								if (num10 == 20 || num10 == 21)
								{
									num2 = 35;
								}
								else if (num10 == 22)
								{
									num2 = 36;
								}
								else if (num10 == 23 || num10 == 24)
								{
									num2 = 37;
								}
								else if (slotNumber3 > 35)
								{
									return this.curSelected;
								}
							}
							else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
							{
								int num11 = slotNumber3 + 5;
								if (num11 >= 25 && num11 < 30 && dir == "N")
								{
									this.invInterface.ShowTooltip(Vector3.zero, this.invInterface.Slots[this.invInterface.firstChestSlot]);
									return this.agent.worldSpaceGUI.takeAllButton.GetComponent<Selectable>();
								}
								if (slotNumber3 > 35)
								{
									return this.curSelected;
								}
							}
						}
						else if (this.agent.isPlayer == 1)
						{
							num3 = slotNumber3 + 1;
							if (num3 == 5 || num3 == 10 || num3 == 15 || num3 == 20 || num3 == 25)
							{
								num3 = this.invInterface.firstChestSlot;
							}
						}
						else if (this.agent.isPlayer == 2)
						{
							num4 = slotNumber3 - 1;
							if (num4 == -1 || num4 == 4 || num4 == 9 || num4 == 14 || num4 == 19)
							{
								num4 = this.invInterface.firstChestSlot + 2;
							}
						}
					}
					else if (this.agent.worldSpaceGUI.openedNPCChest && !this.invInterface.draggedItem.activeSelf)
					{
						if (this.gc.fourPlayerMode)
						{
							if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
							{
								if (slotNumber3 + 5 >= 20 && slotNumber3 + 5 < 25)
								{
									num2 = this.curSelected.GetComponent<InvSlot>().slotNumber + 15;
								}
								else if (slotNumber3 >= 25)
								{
									return this.curSelected;
								}
							}
							else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
							{
								if (slotNumber3 + 5 >= 25 && slotNumber3 + 5 < 30)
								{
									num = this.curSelected.GetComponent<InvSlot>().slotNumber + 10;
								}
								else if (slotNumber3 >= 25)
								{
									return this.curSelected;
								}
							}
						}
						else if (this.agent.isPlayer == 1)
						{
							num3 = slotNumber3 + 1;
							if (num3 == 5 || num3 == 10 || num3 == 15 || num3 == 20 || num3 == 25)
							{
								num3 = this.invInterface.firstNPCChestSlot;
							}
						}
						else if (this.agent.isPlayer == 2)
						{
							num4 = slotNumber3 - 1;
							if (num4 == -1 || num4 == 4 || num4 == 9 || num4 == 14 || num4 == 19)
							{
								num4 = this.invInterface.firstNPCChestSlot + 4;
							}
						}
					}
				}
				int num12 = 0;
				if (dir == "N")
				{
					return this.invInterface.Slots[num + num12].GetComponent<Selectable>();
				}
				if (dir == "S")
				{
					return this.invInterface.Slots[num2 + num12].GetComponent<Selectable>();
				}
				if (dir == "E")
				{
					return this.invInterface.Slots[num3 + num12].GetComponent<Selectable>();
				}
				if (dir == "W")
				{
					return this.invInterface.Slots[num4 + num12].GetComponent<Selectable>();
				}
			}
		}
		else if (this.curSelected.name == "TakeAllButton")
		{
			if (dir == "N")
			{
				if (this.lastSelectedChestSlot == null)
				{
					return this.invInterface.Slots[this.invInterface.firstChestSlot].GetComponent<Selectable>();
				}
				return this.lastSelectedChestSlot;
			}
			else if (dir == "S")
			{
				if (!this.gc.fourPlayerMode)
				{
					return this.curSelected;
				}
				if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
				{
					return this.curSelected;
				}
				if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
				{
					if (this.lastSelectedPlayerSlotChest == null)
					{
						return this.invInterface.Slots[22].GetComponent<Selectable>();
					}
					return this.lastSelectedPlayerSlotChest;
				}
			}
			else
			{
				if (this.gc.fourPlayerMode)
				{
					return this.curSelected;
				}
				if (dir == "E")
				{
					if (this.agent.isPlayer != 2)
					{
						return this.curSelected;
					}
					if (this.lastSelectedPlayerSlotChest == null)
					{
						return this.invInterface.Slots[20].GetComponent<Selectable>();
					}
					return this.lastSelectedPlayerSlotChest;
				}
				else if (dir == "W")
				{
					if (this.agent.isPlayer != 1)
					{
						return this.curSelected;
					}
					if (this.lastSelectedPlayerSlotChest == null)
					{
						return this.invInterface.Slots[24].GetComponent<Selectable>();
					}
					return this.lastSelectedPlayerSlotChest;
				}
			}
		}
		return null;
	}

	public bool dPadDir(string dir)
	{
		return !this.gc.menuGUI.onMenu && ((this.agent.isPlayer == 1 && this.gc.playerControl.analogNEWSDir[this.agent.isPlayer - 1] == dir) || (this.agent.isPlayer == 2 && this.gc.playerControl.analogNEWSDir[this.agent.isPlayer - 1] == dir) || (this.agent.isPlayer == 3 && this.gc.playerControl.analogNEWSDir[this.agent.isPlayer - 1] == dir) || (this.agent.isPlayer == 4 && this.gc.playerControl.analogNEWSDir[this.agent.isPlayer - 1] == dir));
	}

	public void QuestButtonSelect(string myDir)
	{
		string name = this.curSelected.transform.parent.name;
		Transform transform = GameObject.Find("QuestSlot1").transform;
		Transform transform2 = GameObject.Find("QuestSlot2").transform;
		Transform transform3 = GameObject.Find("QuestSlot3").transform;
		Transform transform4 = GameObject.Find("QuestSlot4").transform;
		if (name != null)
		{
			if (!(name == "QuestSlot1"))
			{
				if (!(name == "QuestSlot2"))
				{
					if (!(name == "QuestSlot3"))
					{
						if (name == "QuestSlot4")
						{
							string text = this.curSelected.name;
							if (text != null)
							{
								if (!(text == "QuestInstructionItem1"))
								{
									if (!(text == "QuestInstructionItem2"))
									{
										if (!(text == "QuestReward1"))
										{
											if (text == "QuestReward2")
											{
												if (myDir != null)
												{
													if (!(myDir == "N"))
													{
														if (!(myDir == "S") && !(myDir == "E"))
														{
															if (myDir == "W")
															{
																this.curSelected = transform4.Find("QuestReward1").GetComponent<Selectable>();
															}
														}
													}
													else if (transform4.Find("QuestInstructionItem2").gameObject.activeSelf)
													{
														this.curSelected = transform4.Find("QuestInstructionItem2").GetComponent<Selectable>();
													}
													else
													{
														this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
													}
												}
											}
										}
										else if (myDir != null)
										{
											if (!(myDir == "N"))
											{
												if (!(myDir == "S"))
												{
													if (!(myDir == "E"))
													{
														if (myDir == "W")
														{
															this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
														}
													}
													else
													{
														this.curSelected = transform4.Find("QuestReward2").GetComponent<Selectable>();
													}
												}
											}
											else
											{
												this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
									}
									else if (myDir != null && !(myDir == "N"))
									{
										if (!(myDir == "S"))
										{
											if (!(myDir == "E"))
											{
												if (myDir == "W")
												{
													this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
												}
											}
										}
										else if (transform4.Find("QuestReward2").gameObject.activeSelf)
										{
											this.curSelected = transform4.Find("QuestReward2").GetComponent<Selectable>();
										}
										else
										{
											this.curSelected = transform4.Find("QuestReward1").GetComponent<Selectable>();
										}
									}
								}
								else if (myDir != null && !(myDir == "N"))
								{
									if (!(myDir == "S"))
									{
										if (!(myDir == "E"))
										{
											if (myDir == "W")
											{
												this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
										else if (transform4.Find("QuestInstructionItem2").gameObject.activeSelf)
										{
											this.curSelected = transform4.Find("QuestInstructionItem2").GetComponent<Selectable>();
										}
									}
									else
									{
										this.curSelected = transform4.Find("QuestReward1").GetComponent<Selectable>();
									}
								}
							}
						}
					}
					else
					{
						string text = this.curSelected.name;
						if (text != null)
						{
							if (!(text == "QuestInstructionItem1"))
							{
								if (!(text == "QuestInstructionItem2"))
								{
									if (!(text == "QuestReward1"))
									{
										if (text == "QuestReward2")
										{
											if (myDir != null)
											{
												if (!(myDir == "N"))
												{
													if (!(myDir == "S"))
													{
														if (!(myDir == "E"))
														{
															if (myDir == "W")
															{
																this.curSelected = transform3.Find("QuestReward1").GetComponent<Selectable>();
															}
														}
														else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
														{
															this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
														}
													}
												}
												else if (transform3.Find("QuestInstructionItem2").gameObject.activeSelf)
												{
													this.curSelected = transform3.Find("QuestInstructionItem2").GetComponent<Selectable>();
												}
												else
												{
													this.curSelected = transform3.Find("QuestInstructionItem1").GetComponent<Selectable>();
												}
											}
										}
									}
									else if (myDir != null)
									{
										if (!(myDir == "N"))
										{
											if (!(myDir == "S"))
											{
												if (!(myDir == "E"))
												{
													if (!(myDir == "W"))
													{
													}
												}
												else if (transform3.Find("QuestReward2").gameObject.activeSelf)
												{
													this.curSelected = transform3.Find("QuestReward2").GetComponent<Selectable>();
												}
												else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
												{
													this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
												}
											}
										}
										else
										{
											this.curSelected = transform3.Find("QuestInstructionItem1").GetComponent<Selectable>();
										}
									}
								}
								else if (myDir != null)
								{
									if (!(myDir == "N"))
									{
										if (!(myDir == "S"))
										{
											if (!(myDir == "E"))
											{
												if (myDir == "W")
												{
													this.curSelected = transform3.Find("QuestInstructionItem1").GetComponent<Selectable>();
												}
											}
											else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
											{
												this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
										else if (transform3.Find("QuestReward2").gameObject.activeSelf)
										{
											this.curSelected = transform3.Find("QuestReward2").GetComponent<Selectable>();
										}
										else
										{
											this.curSelected = transform3.Find("QuestReward1").GetComponent<Selectable>();
										}
									}
									else if (transform2.Find("QuestReward2").gameObject.activeSelf)
									{
										this.curSelected = transform2.Find("QuestReward2").GetComponent<Selectable>();
									}
									else
									{
										this.curSelected = transform2.Find("QuestReward1").GetComponent<Selectable>();
									}
								}
							}
							else if (myDir != null)
							{
								if (!(myDir == "N"))
								{
									if (!(myDir == "S"))
									{
										if (!(myDir == "E"))
										{
											if (!(myDir == "W"))
											{
											}
										}
										else if (transform3.Find("QuestInstructionItem2").gameObject.activeSelf)
										{
											this.curSelected = transform3.Find("QuestInstructionItem2").GetComponent<Selectable>();
										}
										else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
										{
											this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
										}
									}
									else
									{
										this.curSelected = transform3.Find("QuestReward1").GetComponent<Selectable>();
									}
								}
								else
								{
									this.curSelected = transform2.Find("QuestReward1").GetComponent<Selectable>();
								}
							}
						}
					}
				}
				else
				{
					string text = this.curSelected.name;
					if (text != null)
					{
						if (!(text == "QuestInstructionItem1"))
						{
							if (!(text == "QuestInstructionItem2"))
							{
								if (!(text == "QuestReward1"))
								{
									if (text == "QuestReward2")
									{
										if (myDir != null)
										{
											if (!(myDir == "N"))
											{
												if (!(myDir == "S"))
												{
													if (!(myDir == "E"))
													{
														if (myDir == "W")
														{
															this.curSelected = transform2.Find("QuestReward1").GetComponent<Selectable>();
														}
													}
													else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
													{
														this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
													}
												}
												else if (transform3.Find("QuestInstructionItem2").gameObject.activeSelf)
												{
													this.curSelected = transform3.Find("QuestInstructionItem2").GetComponent<Selectable>();
												}
												else
												{
													this.curSelected = transform3.Find("QuestInstructionItem1").GetComponent<Selectable>();
												}
											}
											else if (transform2.Find("QuestInstructionItem2").gameObject.activeSelf)
											{
												this.curSelected = transform2.Find("QuestInstructionItem2").GetComponent<Selectable>();
											}
											else
											{
												this.curSelected = transform2.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
									}
								}
								else if (myDir != null)
								{
									if (!(myDir == "N"))
									{
										if (!(myDir == "S"))
										{
											if (!(myDir == "E"))
											{
												if (!(myDir == "W"))
												{
												}
											}
											else if (transform2.Find("QuestReward2").gameObject.activeSelf)
											{
												this.curSelected = transform2.Find("QuestReward2").GetComponent<Selectable>();
											}
											else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
											{
												this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
										else
										{
											this.curSelected = transform3.Find("QuestInstructionItem1").GetComponent<Selectable>();
										}
									}
									else
									{
										this.curSelected = transform2.Find("QuestInstructionItem1").GetComponent<Selectable>();
									}
								}
							}
							else if (myDir != null)
							{
								if (!(myDir == "N"))
								{
									if (!(myDir == "S"))
									{
										if (!(myDir == "E"))
										{
											if (myDir == "W")
											{
												this.curSelected = transform2.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
										else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
										{
											this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
										}
									}
									else if (transform2.Find("QuestReward2").gameObject.activeSelf)
									{
										this.curSelected = transform2.Find("QuestReward2").GetComponent<Selectable>();
									}
									else
									{
										this.curSelected = transform2.Find("QuestReward1").GetComponent<Selectable>();
									}
								}
								else if (transform.Find("QuestReward2").gameObject.activeSelf)
								{
									this.curSelected = transform.Find("QuestReward2").GetComponent<Selectable>();
								}
								else
								{
									this.curSelected = transform.Find("QuestReward1").GetComponent<Selectable>();
								}
							}
						}
						else if (myDir != null)
						{
							if (!(myDir == "N"))
							{
								if (!(myDir == "S"))
								{
									if (!(myDir == "E"))
									{
										if (!(myDir == "W"))
										{
										}
									}
									else if (transform2.Find("QuestInstructionItem2").gameObject.activeSelf)
									{
										this.curSelected = transform2.Find("QuestInstructionItem2").GetComponent<Selectable>();
									}
									else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
									{
										this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
									}
								}
								else
								{
									this.curSelected = transform2.Find("QuestReward1").GetComponent<Selectable>();
								}
							}
							else
							{
								this.curSelected = transform.Find("QuestReward1").GetComponent<Selectable>();
							}
						}
					}
				}
			}
			else
			{
				string text = this.curSelected.name;
				if (text != null)
				{
					if (!(text == "QuestInstructionItem1"))
					{
						if (!(text == "QuestInstructionItem2"))
						{
							if (!(text == "QuestReward1"))
							{
								if (!(text == "QuestReward2"))
								{
									if (text == "FakeSlot")
									{
										if (myDir != null)
										{
											if (!(myDir == "N"))
											{
												if (!(myDir == "S"))
												{
													if (!(myDir == "E"))
													{
														if (myDir == "W")
														{
															this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
														}
													}
													else
													{
														this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
													}
												}
												else
												{
													this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
												}
											}
											else
											{
												this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
									}
								}
								else if (myDir != null)
								{
									if (!(myDir == "N"))
									{
										if (!(myDir == "S"))
										{
											if (!(myDir == "E"))
											{
												if (myDir == "W")
												{
													this.curSelected = transform.Find("QuestReward1").GetComponent<Selectable>();
												}
											}
											else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
											{
												this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
											}
										}
										else if (transform2.Find("QuestInstructionItem2").gameObject.activeSelf)
										{
											this.curSelected = transform2.Find("QuestInstructionItem2").GetComponent<Selectable>();
										}
										else
										{
											this.curSelected = transform2.Find("QuestInstructionItem1").GetComponent<Selectable>();
										}
									}
									else if (transform.Find("QuestInstructionItem2").gameObject.activeSelf)
									{
										this.curSelected = transform.Find("QuestInstructionItem2").GetComponent<Selectable>();
									}
								}
							}
							else if (myDir != null)
							{
								if (!(myDir == "N"))
								{
									if (!(myDir == "S"))
									{
										if (!(myDir == "E"))
										{
											if (!(myDir == "W"))
											{
											}
										}
										else if (transform.Find("QuestReward2").gameObject.activeSelf)
										{
											this.curSelected = transform.Find("QuestReward2").GetComponent<Selectable>();
										}
										else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
										{
											this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
										}
									}
									else
									{
										this.curSelected = transform2.Find("QuestInstructionItem1").GetComponent<Selectable>();
									}
								}
								else
								{
									this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
								}
							}
						}
						else if (myDir != null && !(myDir == "N"))
						{
							if (!(myDir == "S"))
							{
								if (!(myDir == "E"))
								{
									if (myDir == "W")
									{
										this.curSelected = transform.Find("QuestInstructionItem1").GetComponent<Selectable>();
									}
								}
								else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
								{
									this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
								}
							}
							else if (transform.Find("QuestReward2").gameObject.activeSelf)
							{
								this.curSelected = transform.Find("QuestReward2").GetComponent<Selectable>();
							}
							else
							{
								this.curSelected = transform.Find("QuestReward1").GetComponent<Selectable>();
							}
						}
					}
					else if (myDir != null && !(myDir == "N"))
					{
						if (!(myDir == "S"))
						{
							if (!(myDir == "E"))
							{
								if (!(myDir == "W"))
								{
								}
							}
							else if (transform.Find("QuestInstructionItem2").gameObject.activeSelf)
							{
								this.curSelected = transform.Find("QuestInstructionItem2").GetComponent<Selectable>();
							}
							else if (transform4.Find("QuestInstructionItem1").gameObject.activeSelf)
							{
								this.curSelected = transform4.Find("QuestInstructionItem1").GetComponent<Selectable>();
							}
						}
						else
						{
							this.curSelected = transform.Find("QuestReward1").GetComponent<Selectable>();
						}
					}
				}
			}
		}
		InvSlot component = this.curSelected.GetComponent<InvSlot>();
		try
		{
			component.invInterface.ShowTooltip(Vector3.zero, component);
		}
		catch
		{
			component.invInterface.HideTooltip();
		}
	}

	public void KeyboardNav()
	{
		if (this.curSelected != null)
		{
			bool flag = false;
			if (this.gc.mainGUI.openedQuestSheet)
			{
				flag = true;
			}
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.mainGUI2.openedQuestSheet)
			{
				flag = true;
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3.openedQuestSheet)
				{
					flag = true;
				}
				if (this.gc.mainGUI4.openedQuestSheet)
				{
					flag = true;
				}
			}
			if (this.dPadDir("N") && this.agent.worldSpaceGUI.openedObjectButtons && !this.alreadyPressing && !this.alreadyPressing2 && !flag && !this.questNotification.isActiveAndEnabled)
			{
				Selectable selectable = this.findSelectable("N");
				if (this.curSelected != selectable)
				{
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
				}
				this.curSelected = selectable;
			}
			if (this.dPadDir("S") && this.agent.worldSpaceGUI.openedObjectButtons && !this.alreadyPressing && !this.alreadyPressing2 && !flag && !this.questNotification.isActiveAndEnabled)
			{
				Selectable selectable2 = this.findSelectable("S");
				if (this.curSelected != selectable2)
				{
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
				}
				this.curSelected = selectable2;
			}
		}
		if (this.alreadyPressing)
		{
			string analogNEWS = this.gc.playerControl.GetAnalogNEWS(this.agent.isPlayer);
			if (analogNEWS == "N" || analogNEWS == "S")
			{
				this.alreadyPressing2 = true;
			}
			else
			{
				this.alreadyPressing = false;
				this.alreadyPressing2 = false;
			}
		}
		if (this.agent.worldSpaceGUI.openedObjectButtons)
		{
			if (!this.alreadyPressing2)
			{
				this.alreadyPressing = false;
			}
			return;
		}
		string analogNEWS2 = this.gc.playerControl.GetAnalogNEWS(this.agent.isPlayer);
		if (analogNEWS2 == "N" || analogNEWS2 == "S")
		{
			this.alreadyPressing = true;
			return;
		}
		this.alreadyPressing = false;
	}

	public void GamepadNav()
	{
		if (this.curSelected != null)
		{
			if (this.dPadDir("N"))
			{
				if (this.invInterface.transparentInventory)
				{
					this.invInterface.transparentInventory = false;
				}
				else if ((this.openedQuestSheet && this.alreadyPressing && !this.alreadyPressing2) || (!this.alreadyPressing && !this.alreadyPressing2))
				{
					if (this.openedInventory || this.agent.worldSpaceGUI.openedObjectButtons || this.agent.worldSpaceGUI.openedUseOn || (this.openedScrollingMenu && this.scrollingMenuScript.agent == this.agent) || (this.openedCharacterCreation && this.characterCreationScript.agent == this.agent) || (this.openedScrollingMenuPersonal && this.scrollingMenuPersonalScript.agent == this.agent) || (this.openedCharacterSelect && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1]))
					{
						if ((this.openedScrollingMenuPersonal && this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButton("MenuUpJ") && this.scrollingMenuPersonalScript.menuType == "CharacterSelect") || ((this.openedScrollingMenuPersonal || this.openedScrollingMenu) && this.interfaceAnimPlaying) || (this.openedCharacterCreation && (this.characterCreationScript.agent != this.agent || this.characterCreationScript.selectedSpace == "BasicDetails" || this.characterCreationScript.selectedSpace == "Attributes" || this.characterCreationScript.selectedSpace == "Appearance")))
						{
							goto IL_028F;
						}
						try
						{
							Selectable selectable = this.findSelectable("N");
							if (this.curSelected != selectable)
							{
								this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
							}
							if (this.curSelected != selectable)
							{
								this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
							}
							this.curSelected = selectable;
							this.CharacterCreationCurSelected();
							goto IL_028F;
						}
						catch
						{
							Debug.LogError("Selection Error N");
							goto IL_028F;
						}
					}
					bool flag = this.openedQuestSheet;
					IL_028F:
					if (this.curSelected != null && !this.openedCharacterCreation && this.openedCharacterSelect && this.curSelected.GetComponent<InvSlot>() != null && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1])
					{
						this.characterSelectScript.SetupSlotAgent(48, this.curSelected.GetComponent<InvSlot>().characterSelectType, this.agent);
						this.characterSelectScript.slotAgentAnimator[this.agent.isPlayer - 1].Play("SlotAgentUp", 0, 0f);
					}
				}
			}
			if (this.dPadDir("S"))
			{
				if (this.invInterface.transparentInventory)
				{
					this.invInterface.transparentInventory = false;
				}
				else if ((this.openedQuestSheet && this.alreadyPressing && !this.alreadyPressing2) || (!this.alreadyPressing && !this.alreadyPressing2))
				{
					if (this.openedInventory || this.agent.worldSpaceGUI.openedObjectButtons || this.agent.worldSpaceGUI.openedUseOn || (this.openedScrollingMenu && this.scrollingMenuScript.agent == this.agent) || (this.openedCharacterCreation && this.characterCreationScript.agent == this.agent) || (this.openedScrollingMenuPersonal && this.scrollingMenuPersonalScript.agent == this.agent) || (this.openedCharacterSelect && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1]))
					{
						if ((this.openedScrollingMenuPersonal && this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButton("MenuDownJ") && this.scrollingMenuPersonalScript.menuType == "CharacterSelect") || ((this.openedScrollingMenuPersonal || this.openedScrollingMenu) && this.interfaceAnimPlaying) || (this.openedCharacterCreation && (this.characterCreationScript.agent != this.agent || this.characterCreationScript.selectedSpace == "BasicDetails" || this.characterCreationScript.selectedSpace == "Attributes" || this.characterCreationScript.selectedSpace == "Appearance")))
						{
							goto IL_0577;
						}
						try
						{
							Selectable selectable2 = this.findSelectable("S");
							if (this.curSelected != selectable2)
							{
								this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
							}
							this.curSelected = selectable2;
							this.CharacterCreationCurSelected();
							goto IL_0577;
						}
						catch
						{
							Debug.LogError("Selection Error S");
							goto IL_0577;
						}
					}
					bool flag2 = this.openedQuestSheet;
					IL_0577:
					this.invInterface.transparentInventory = false;
					if (this.curSelected != null && !this.openedCharacterCreation && this.openedCharacterSelect && this.curSelected.GetComponent<InvSlot>() != null && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1])
					{
						this.characterSelectScript.SetupSlotAgent(48, this.curSelected.GetComponent<InvSlot>().characterSelectType, this.agent);
						this.characterSelectScript.slotAgentAnimator[this.agent.isPlayer - 1].Play("SlotAgentUp", 0, 0f);
					}
				}
			}
			if (this.dPadDir("W"))
			{
				if (this.invInterface.transparentInventory)
				{
					this.invInterface.transparentInventory = false;
				}
				else if ((this.openedQuestSheet && this.alreadyPressing && !this.alreadyPressing2) || (!this.alreadyPressing && !this.alreadyPressing2))
				{
					if (this.openedInventory || this.agent.worldSpaceGUI.openedObjectButtons || this.agent.worldSpaceGUI.openedUseOn || (this.openedCharacterSelect && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1]))
					{
						if ((this.openedCharacterCreation && (this.characterCreationScript.agent != this.agent || this.characterCreationScript.selectedSpace == "BasicDetails" || this.characterCreationScript.selectedSpace == "Attributes" || this.characterCreationScript.selectedSpace == "Appearance")) || (this.openedCharacterCreation && !(this.characterCreationScript.selectedSpace == "CancelPrompt") && !(this.characterCreationScript.selectedSpace == "SavePrompt") && !(this.characterCreationScript.selectedSpace == "DeletePrompt")))
						{
							goto IL_07EE;
						}
						try
						{
							Selectable selectable3 = this.findSelectable("W");
							if (this.curSelected != selectable3)
							{
								this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
							}
							this.curSelected = selectable3;
							this.CharacterCreationCurSelected();
							goto IL_07EE;
						}
						catch
						{
							Debug.LogError("Selection Error W");
							goto IL_07EE;
						}
					}
					bool flag3 = this.openedQuestSheet;
					IL_07EE:
					this.invInterface.transparentInventory = false;
					if (this.curSelected != null && !this.openedCharacterCreation && this.openedCharacterSelect && this.curSelected.GetComponent<InvSlot>() != null && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1])
					{
						this.characterSelectScript.SetupSlotAgent(48, this.curSelected.GetComponent<InvSlot>().characterSelectType, this.agent);
						this.characterSelectScript.slotAgentAnimator[this.agent.isPlayer - 1].Play("SlotAgentUp", 0, 0f);
					}
				}
			}
			if (this.dPadDir("E"))
			{
				if (this.invInterface.transparentInventory)
				{
					this.invInterface.transparentInventory = false;
				}
				else if ((this.openedQuestSheet && this.alreadyPressing && !this.alreadyPressing2) || (!this.alreadyPressing && !this.alreadyPressing2))
				{
					if (this.openedInventory || this.agent.worldSpaceGUI.openedObjectButtons || this.agent.worldSpaceGUI.openedUseOn || (this.openedCharacterSelect && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1]))
					{
						if ((this.openedCharacterCreation && (this.characterCreationScript.agent != this.agent || this.characterCreationScript.selectedSpace == "BasicDetails" || this.characterCreationScript.selectedSpace == "Attributes" || this.characterCreationScript.selectedSpace == "Appearance")) || (this.openedCharacterCreation && !(this.characterCreationScript.selectedSpace == "CancelPrompt") && !(this.characterCreationScript.selectedSpace == "SavePrompt") && !(this.characterCreationScript.selectedSpace == "DeletePrompt")))
						{
							goto IL_0A65;
						}
						try
						{
							Selectable selectable4 = this.findSelectable("E");
							if (this.curSelected != selectable4)
							{
								this.gc.audioHandler.PlayMust(this.gc.playerAgent, "MenuMove");
							}
							this.curSelected = selectable4;
							this.CharacterCreationCurSelected();
							goto IL_0A65;
						}
						catch
						{
							Debug.LogError("Selection Error E");
							goto IL_0A65;
						}
					}
					bool flag4 = this.openedQuestSheet;
					IL_0A65:
					this.invInterface.transparentInventory = false;
					if (this.curSelected != null && !this.openedCharacterCreation && this.openedCharacterSelect && this.curSelected.GetComponent<InvSlot>() != null && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1])
					{
						this.characterSelectScript.SetupSlotAgent(48, this.curSelected.GetComponent<InvSlot>().characterSelectType, this.agent);
						this.characterSelectScript.slotAgentAnimator[this.agent.isPlayer - 1].Play("SlotAgentUp", 0, 0f);
					}
				}
			}
			if (this.openedInventory || this.agent.worldSpaceGUI.openedUseOn)
			{
				if (this.curSelected.CompareTag("InvSlot"))
				{
					InvSlot component = this.curSelected.GetComponent<InvSlot>();
					this.lastSelectedSlot = this.curSelected;
					if (component.slotType == "Player")
					{
						this.lastSelectedPlayerSlot = this.curSelected;
						this.lastSelectedPlayerSlotChest = this.curSelected;
					}
					else if (component.slotType == "Chest" || component.slotType == "NPCChest")
					{
						this.lastSelectedChestSlot = this.curSelected;
					}
					try
					{
						if (component != null)
						{
							this.invInterface.SetTooltipPosition("High", "Under");
						}
						if (component.item.invItemName != "")
						{
							component.invInterface.ShowTooltip(Vector3.zero, component);
						}
						else
						{
							this.invInterface.HideTooltip();
						}
					}
					catch
					{
						if (this.agent.controllerType != "Keyboard")
						{
							component.invInterface.ShowTooltip(Vector3.zero, component);
						}
						else
						{
							this.invInterface.HideTooltip();
						}
					}
					if (this.invInterface.draggedInvItem != null && component.item != null && this.agent.controllerType != "Keyboard")
					{
						if (this.invInterface.draggedInvItem.CombineItems(component.item, component.slotNumber, "", this.agent))
						{
							this.invInterface.draggedItemImage.sprite = this.invInterface.targetHighlightSprite;
						}
						else
						{
							this.invInterface.draggedItemImage.sprite = this.invInterface.target2Sprite;
						}
					}
					else
					{
						this.invInterface.draggedItemImage.sprite = this.invInterface.target2Sprite;
					}
				}
				else if (this.openedItemButtons)
				{
					InvSlot component2 = this.lastSelectedSlot.GetComponent<InvSlot>();
					component2.invInterface.ShowTooltip(Vector3.zero, component2);
				}
				else
				{
					this.invInterface.HideTooltip();
				}
			}
		}
		if (this.openedCharacterSheet)
		{
			if (!this.gc.fourPlayerMode)
			{
				if (this.dPadDir("S"))
				{
					this.characterSheetScript.DoScroll(-1f);
				}
				else if (this.dPadDir("N"))
				{
					this.characterSheetScript.DoScroll(1f);
				}
			}
			else if (this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetAxis("UIVertical2") != 0f)
			{
				if (this.dPadDir("S"))
				{
					this.characterSheetScript.DoScroll(-1f);
				}
				else if (this.dPadDir("N"))
				{
					this.characterSheetScript.DoScroll(1f);
				}
			}
		}
		if (this.openedCharacterSheet && this.gc.fourPlayerMode)
		{
			if (this.dPadDir("S") && this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButton("MenuDownJ"))
			{
				this.characterSheetScript.statsScreen.DoScroll(-1f);
			}
			else if (this.dPadDir("N") && this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButton("MenuUpJ"))
			{
				this.characterSheetScript.statsScreen.DoScroll(1f);
			}
		}
		if (this.openedStatsScreen && this.gc.fourPlayerMode && (this.gc.finishedLevel || this.gc.mainGUI.questNotification.gameIsOver))
		{
			if (this.dPadDir("S"))
			{
				this.statsScreenScript.DoScroll(-1f);
			}
			else if (this.dPadDir("N"))
			{
				this.statsScreenScript.DoScroll(1f);
			}
		}
		if (this.openedScrollingMenuPersonal && this.scrollingMenuPersonalScript.menuType == "CharacterSelect")
		{
			if (this.dPadDir("S") && this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButton("MenuDownJ"))
			{
				this.scrollingMenuPersonalScript.DoDetailsScroll(-1f);
			}
			else if (this.dPadDir("N") && this.gc.playerControl.rewiredPlayer[this.agent.isPlayer - 1].GetButton("MenuUpJ"))
			{
				this.scrollingMenuPersonalScript.DoDetailsScroll(1f);
			}
		}
		if (this.alreadyPressing)
		{
			string analogNEWS = this.gc.playerControl.GetAnalogNEWS(this.agent.isPlayer);
			if (analogNEWS == "N" || analogNEWS == "S" || analogNEWS == "E" || analogNEWS == "W")
			{
				this.alreadyPressing2 = true;
			}
			else
			{
				this.alreadyPressing = false;
				this.alreadyPressing2 = false;
			}
		}
		else
		{
			this.alreadyPressing2 = false;
		}
		if (this.openedInventory || this.agent.worldSpaceGUI.openedObjectButtons || this.agent.worldSpaceGUI.openedUseOn || (this.openedScrollingMenu && this.scrollingMenuScript.agent == this.agent) || (this.openedCharacterCreation && this.characterCreationScript.agent == this.agent) || (this.openedScrollingMenuPersonal && this.scrollingMenuPersonalScript.agent == this.agent) || (this.openedCharacterSelect && !this.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1]))
		{
			if (!this.alreadyPressing2)
			{
				this.alreadyPressing = false;
			}
			return;
		}
		string analogNEWS2 = this.gc.playerControl.GetAnalogNEWS(this.agent.isPlayer);
		if (analogNEWS2 == "N" || analogNEWS2 == "S" || analogNEWS2 == "E" || analogNEWS2 == "W")
		{
			this.alreadyPressing = true;
			return;
		}
		this.alreadyPressing = false;
	}

	public void CharacterCreationCurSelected()
	{
		if (this.openedCharacterCreation)
		{
			string selectedSpace = this.characterCreationScript.selectedSpace;
			if (selectedSpace != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(selectedSpace);
				if (num <= 1429762865U)
				{
					if (num == 822184863U)
					{
						selectedSpace == "Appearance";
						return;
					}
					if (num != 1410078509U)
					{
						if (num != 1429762865U)
						{
							return;
						}
						if (!(selectedSpace == "BigQuest"))
						{
							return;
						}
						this.characterCreationScript.curSelectedBigQuests = this.curSelected;
					}
					else
					{
						if (!(selectedSpace == "Abilities"))
						{
							return;
						}
						this.characterCreationScript.curSelectedAbilities = this.curSelected;
						return;
					}
				}
				else if (num <= 3430864052U)
				{
					if (num == 2176831917U)
					{
						selectedSpace == "BasicDetails";
						return;
					}
					if (num != 3430864052U)
					{
						return;
					}
					selectedSpace == "Attributes";
					return;
				}
				else if (num != 3505326888U)
				{
					if (num != 3761649711U)
					{
						return;
					}
					if (!(selectedSpace == "Items"))
					{
						return;
					}
					this.characterCreationScript.curSelectedItems = this.curSelected;
					return;
				}
				else
				{
					if (!(selectedSpace == "Traits"))
					{
						return;
					}
					this.characterCreationScript.curSelectedTraits = this.curSelected;
					return;
				}
			}
		}
	}

	public IEnumerator TimeIndependentUpdate()
	{
		for (;;)
		{
			if (!this.gc.levelTransitioning && this.gc.loadCompleteEarly)
			{
				if (this.agent.controllerType == "Keyboard")
				{
					this.CheckMouseOver();
					this.KeyboardNav();
				}
				else if (this.agent.controllerType == "Gamepad")
				{
					if (this.openedCharacterCreation)
					{
						this.CheckMouseOver();
					}
					if (this.gc.coopMode || this.gc.fourPlayerMode)
					{
						if (this.gc.playerAgent.mainGUI.openedQuestSheet && this.agent != this.gc.playerAgent)
						{
							this.noInterfaceControl = true;
						}
						else if (this.gc.playerAgent2.mainGUI.openedQuestSheet && this.agent != this.gc.playerAgent2)
						{
							this.noInterfaceControl = true;
						}
						else if (this.gc.fourPlayerMode)
						{
							if (this.gc.playerAgent3.mainGUI.openedQuestSheet && this.agent != this.gc.playerAgent3)
							{
								this.noInterfaceControl = true;
							}
							else if (this.gc.playerAgent4.mainGUI.openedQuestSheet && this.agent != this.gc.playerAgent4)
							{
								this.noInterfaceControl = true;
							}
							else
							{
								this.noInterfaceControl = false;
							}
						}
						else
						{
							this.noInterfaceControl = false;
						}
					}
					else
					{
						this.noInterfaceControl = false;
					}
					if (this.gc.mainGUI.questNotification.isActiveAndEnabled && !this.characterSelectScript.canvas.enabled && Time.timeScale == 0f)
					{
						this.noInterfaceControl = true;
					}
					if (this.openedCharacterCreation && this.characterCreationScript.refreshing)
					{
						this.noInterfaceControl = true;
					}
					if (!this.noInterfaceControl && !this.noInterfaceControlExternal)
					{
						this.GamepadNav();
					}
				}
			}
			yield return null;
		}
		yield break;
	}

	public void MainGUIUpdate()
	{
		if (!this.gc.gameEventsStarted)
		{
			return;
		}
		if (this.openedInventory || this.openedCharacterSheet || this.openedStatsScreen || this.openedQuestSheet || this.openedBigImage || this.openedSetSeed || this.openedBigMessage || this.openedCharacterSelect || this.openedScrollingMenu || this.openedScrollingMenuPersonal || this.openedCharacterCreation || this.agent.worldSpaceGUI.openedChest || this.agent.worldSpaceGUI.openedNPCChest || this.agent.worldSpaceGUI.openedUseOn || this.agent.worldSpaceGUI.openedObjectButtons)
		{
			this.showingInterface = true;
		}
		else
		{
			this.showingInterface = false;
		}
		if (this.menuGUI.onMenu)
		{
			this.showingInterface = false;
		}
		if (this.gc.playerControl.mouseButtonDown(0) && this.agent.controllerType == "Keyboard" && this.showingInterface && !this.overInterface && !this.agent.worldSpaceGUI.overInterface && !this.preventClicks && !this.gc.playerControl.applicationJustFocused)
		{
			this.HideEverything();
			this.agent.worldSpaceGUI.HideEverything();
			this.preventClicks = true;
			this.invInterface.justPressedAttackOnInterface = true;
		}
		else
		{
			this.preventClicks = false;
		}
		if (this.curSelected != null && this.curSelected.name == "TakeAllButton" && this.agent.controllerType != "Keyboard")
		{
			this.invInterface.ShowTooltip(Vector3.zero, this.invInterface.Slots[this.invInterface.firstChestSlot]);
		}
	}

	public void MainGUILateUpdate()
	{
		this.justClosedInventory = false;
		this.justClosedQuestSheet = false;
		this.justClosedCharacterSheet = false;
		this.justClosedItemButtons = false;
		this.justClosedBigImage = false;
		this.justClosedSetSeed = false;
		this.justClosedBigMessage = false;
		this.justClosedArcadeGUI = false;
		this.justClosedCharacterSelect = false;
		this.justClosedScrollingMenu = false;
		this.justClosedScrollingMenuPersonal = false;
		this.justClosedCharacterCreation = false;
		this.justClosedDialogueBox = false;
		this.justClosedMinimap = false;
		this.justOpenedUseOn = false;
	}
}
