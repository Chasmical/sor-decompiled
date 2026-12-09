using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InvInterface : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public GameObject slots;

	public GameObject slotAgent;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public CanvasGroup canvasGroup;

	public InvDatabase database;

	public InvDatabase chestDatabase;

	public InvDatabase npcChestDatabase;

	public GameObject tooltip;

	public Canvas tooltipCanvas;

	public GameObject tooltipWorldSpace;

	public Transform tooltipParentOver;

	public Transform tooltipParentUnder;

	public Transform tooltipParentUnderMask;

	public Transform tooltipParentChest;

	public Transform tooltipParentNPCChest;

	public Transform instructionText;

	public Text instructionText1;

	public Text instructionText2;

	public Text instructionText3;

	public Text instructionText4;

	public Text[] tooltipText0;

	public Text[] tooltipText1;

	public Text[] tooltipText2;

	public Text[] tooltipText3;

	public Text[] tooltipText4;

	public Text[] tooltipText5;

	public Image instructionTextImage1;

	public Image instructionTextImage2;

	public Image instructionTextImage3;

	public Image instructionTextImage4;

	public Image[] tooltipButtonImage;

	public Image[] tooltipButtonImage2;

	public Image[] tooltipButtonImage3;

	public Image[] tooltipButtonImage4;

	public Canvas[] tooltipButtonImageCanvas;

	public Canvas[] tooltipButtonImageCanvas2;

	public Canvas[] tooltipButtonImageCanvas3;

	public Canvas[] tooltipButtonImageCanvas4;

	public GameObject[] tooltipButtonImageGo;

	public GameObject[] tooltipButtonImage2Go;

	public GameObject[] tooltipButtonImage3Go;

	public GameObject[] tooltipButtonImage4Go;

	public RectTransform tooltipRect;

	public float tooltipYPos;

	public float tooltipWorldSpaceYPos;

	public Transform cursorTextHolder;

	public Canvas cursorTextHolderCanvas;

	public GameObject cursorText;

	public GameObject cursorText2;

	public GameObject cursorText3;

	public GameObject cursorText4;

	public GameObject cursorText5;

	public RectTransform cursorTextRect;

	public RectTransform cursorTextRect2;

	public RectTransform cursorTextRect3;

	public RectTransform cursorTextRect4;

	public RectTransform cursorTextRect5;

	public GameObject cursorTextBackground;

	public RectTransform cursorTextBackgroundRect;

	public Canvas cursorTextBackgroundCanvas;

	public GameObject cursorTextBackground2;

	public RectTransform cursorTextBackgroundRect2;

	public Image cursorTextBackgroundImage2;

	public Canvas cursorTextBackgroundCanvas2;

	public Text cursorTextString;

	public Text cursorTextString2;

	public Text cursorTextString3;

	public Text cursorTextString4;

	public Text cursorTextString5;

	public bool cursorTextActivatedOnce;

	public Canvas cursorTextCanvas;

	public Canvas cursorTextCanvas2;

	public Canvas cursorTextCanvas3;

	public Canvas cursorTextCanvas4;

	public Canvas cursorTextCanvas5;

	public GameObject invBackground;

	public GameObject itemButtons;

	public GameObject draggedItem;

	public Image draggedItemImage;

	public Canvas draggedItemCanvas;

	public Text draggedItemText;

	public Sprite targetSprite;

	public Sprite target2Sprite;

	public Sprite targetHighlightSprite;

	public InvItem draggedInvItem;

	public InvItem thrownItem;

	public PlayfieldObject curTargetedObject;

	public int itemButtonSlot;

	public InvSlot tooltipInvslot;

	public GameObject selectionBoxMain;

	public GameObject selectionBoxWorldSpace;

	public GameObject selectionBoxCharSelect;

	public Transform selectionBoxMainTr;

	public Transform selectionBoxWorldSpaceTr;

	public Transform selectionBoxCharSelectTr;

	public Canvas selectionBoxMainCanvas;

	public Canvas selectionBoxWorldSpaceCanvas;

	public Canvas selectionBoxCharSelectCanvas;

	public Animator selectionBoxMainAnimator;

	public Animator selectionBoxWorldSpaceAnimator;

	public Animator selectionBoxCharSelectAnimator;

	public bool onSelectionBoxMain;

	public bool onSelectionBoxWorldSpace;

	public Animator selectionBoxAnimator;

	public InterfaceTarget interfaceTarget;

	public string useOnType;

	public string clickTo;

	public string leftClickTo;

	public string rightClickTo;

	public string assignToToolbar;

	public string dropItem;

	public string dropSplitItem;

	public Color32 backgroundColorRed;

	public Color32 backgroundColorGreen;

	private ColorBlock cb;

	public bool slotsDirty;

	public bool showingTarget;

	public Agent cursorTextAgent;

	private Vector3 mousePosition;

	public float moveSpeed = 0.1f;

	public int numSlotRows;

	public int numSlotCols;

	public int firstChestSlot;

	public int firstNPCChestSlot;

	public int firstUseOnSlot;

	public int firstCharacterSelectSlot;

	public bool preventRightClicks;

	public bool justOpenedChest;

	public bool justClosedInterface;

	public bool justClosedMainMenu;

	public bool justPressedInteract;

	public bool justPressedInventory;

	public bool justPressedAttackOnInterface;

	public bool justThrewItem;

	public bool transparentInventory;

	public bool gotOriginalTooltipPositions;

	public static string hatefulName;

	public static string annoyedName;

	public static string friendlyName;

	public static string loyalName;

	public static string alignedName;

	public static string submissiveName;

	public static string neutralName;

	public static string guiltyName;

	public static string emptyName;

	public static string innocentName;

	public static string ammoName;

	public static string chargeTimeName;

	public static string timeName;

	public static string secondsName;

	public static string countName;

	public static string infiniteName;

	public static string durabilityName;

	public static string baseDamageName;

	public static string addOnsName;

	public static string bonusesName;

	public static string contentsName;

	public List<InvSlot> Slots = new List<InvSlot>();

	public List<InvItem> Items = new List<InvItem>();

	public List<ItemButton> ItemButtonList = new List<ItemButton>();

	private int slotXPos = -128;

	private int slotYPos = 96;

	private bool isRealAwake;

	private Coroutine targetingCoroutine;

	public bool cursorHighlight;

	public bool cursorHighlightTargetAnywhere;

	public bool cursorHighlightTargetObjects;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
	}

	public void RealAwake()
	{
		this.isRealAwake = true;
		this.database = base.transform.parent.GetComponent<MainGUI>().agent.GetComponent<InvDatabase>();
		this.cursorTextString = this.cursorText.GetComponent<Text>();
		this.cursorTextString2 = this.cursorText2.GetComponent<Text>();
		this.cursorTextString3 = this.cursorText3.GetComponent<Text>();
		this.cursorTextString4 = this.cursorText4.GetComponent<Text>();
		this.cursorTextString5 = this.cursorText5.GetComponent<Text>();
		this.cursorTextRect = this.cursorText.GetComponent<RectTransform>();
		this.cursorTextRect2 = this.cursorText2.GetComponent<RectTransform>();
		this.cursorTextRect3 = this.cursorText3.GetComponent<RectTransform>();
		this.cursorTextRect4 = this.cursorText4.GetComponent<RectTransform>();
		this.cursorTextRect5 = this.cursorText5.GetComponent<RectTransform>();
		this.cursorTextBackgroundRect = this.cursorTextBackground.GetComponent<RectTransform>();
		this.cursorTextBackgroundRect2 = this.cursorTextBackground2.GetComponent<RectTransform>();
		this.cursorTextBackgroundImage2 = this.cursorTextBackground2.GetComponent<Image>();
		this.mainGUI = base.transform.parent.GetComponent<MainGUI>();
		this.worldSpaceGUI = base.transform.parent.GetComponent<MainGUI>().agent.worldSpaceGUI;
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.tooltipRect = this.tooltip.GetComponent<RectTransform>();
		this.targetSprite = this.gr.gamepadCursors[0];
		this.target2Sprite = this.gr.gamepadCursors[1];
		this.targetHighlightSprite = this.gr.gamepadCursors[2];
		this.cursorTextHolderCanvas = this.cursorTextHolder.GetComponent<Canvas>();
		this.backgroundColorRed = new Color32(56, 0, 0, 200);
		this.backgroundColorGreen = new Color32(0, 109, 10, 124);
		if (this.mainGUI.agent.controllerTypeSpecific == "Keyboard")
		{
			this.cursorText.transform.localPosition = new Vector3(0f, this.cursorText.transform.localPosition.y, 0f);
			this.cursorText2.transform.localPosition = new Vector3(0f, this.cursorText2.transform.localPosition.y, 0f);
			this.cursorText3.transform.localPosition = new Vector3(0f, this.cursorText3.transform.localPosition.y, 0f);
			this.cursorText4.transform.localPosition = new Vector3(0f, this.cursorText4.transform.localPosition.y, 0f);
			this.cursorText5.transform.localPosition = new Vector3(0f, this.cursorText5.transform.localPosition.y, 0f);
		}
		try
		{
			this.selectionBoxMain = this.mainGUI.transform.Find("SelectionBox").gameObject;
		}
		catch
		{
			this.selectionBoxMain = this.gc.mainGUI.transform.Find("SelectionBox2").gameObject;
			this.selectionBoxMain.GetComponent<Canvas>().overrideSorting = false;
			if (this.gc.fourPlayerMode)
			{
				if (this.mainGUI.agent.isPlayer == 3)
				{
					this.selectionBoxMain = this.gc.mainGUI.transform.Find("SelectionBox3").gameObject;
				}
				else if (this.mainGUI.agent.isPlayer == 4)
				{
					this.selectionBoxMain = this.gc.mainGUI.transform.Find("SelectionBox4").gameObject;
				}
			}
		}
		this.gc.mainGUI.transform.Find("SelectionBox").gameObject.SetActive(true);
		this.gc.mainGUI.transform.Find("SelectionBox2").gameObject.SetActive(true);
		this.gc.mainGUI.transform.Find("SelectionBox3").gameObject.SetActive(true);
		this.gc.mainGUI.transform.Find("SelectionBox4").gameObject.SetActive(true);
		if (this.gc.coopMode)
		{
			this.gc.mainGUI.transform.Find("SelectionBox3").gameObject.SetActive(false);
			this.gc.mainGUI.transform.Find("SelectionBox4").gameObject.SetActive(false);
		}
		else if (!this.gc.fourPlayerMode)
		{
			this.gc.mainGUI.transform.Find("SelectionBox2").gameObject.SetActive(false);
			this.gc.mainGUI.transform.Find("SelectionBox3").gameObject.SetActive(false);
			this.gc.mainGUI.transform.Find("SelectionBox4").gameObject.SetActive(false);
		}
		this.selectionBoxWorldSpace = this.worldSpaceGUI.transform.Find("Scaler").transform.Find("SelectionBox").gameObject;
		this.selectionBoxCharSelect = this.gc.mainGUI.transform.Find("SelectionBoxCharSelect").gameObject;
		this.selectionBoxMainTr = this.selectionBoxMain.transform;
		this.selectionBoxWorldSpaceTr = this.selectionBoxWorldSpace.transform;
		this.selectionBoxCharSelectTr = this.selectionBoxCharSelect.transform;
		this.selectionBoxMainCanvas = this.selectionBoxMain.GetComponent<Canvas>();
		this.selectionBoxWorldSpaceCanvas = this.selectionBoxWorldSpace.GetComponent<Canvas>();
		this.selectionBoxCharSelectCanvas = this.selectionBoxCharSelect.GetComponent<Canvas>();
		this.selectionBoxMainAnimator = this.selectionBoxMain.GetComponent<Animator>();
		this.selectionBoxWorldSpaceAnimator = this.selectionBoxWorldSpace.GetComponent<Animator>();
		this.selectionBoxCharSelectAnimator = this.selectionBoxCharSelect.GetComponent<Animator>();
		this.interfaceTarget = this.gc.mainGUI.transform.Find("InterfaceTarget").GetComponent<InterfaceTarget>();
		this.tooltipWorldSpace = this.worldSpaceGUI.transform.Find("Scaler").transform.Find("Tooltip").gameObject;
		this.tooltipWorldSpace.GetComponent<Canvas>().enabled = true;
		this.draggedInvItem = null;
		this.thrownItem = null;
		if (this.mainGUI.agent.controllerType != "Keyboard")
		{
			this.tooltipCanvas.enabled = true;
		}
		this.instructionText = this.mainGUI.invContent.transform.Find("InstructionText").transform;
		this.instructionText1 = this.instructionText.Find("InstructionText1").GetComponent<Text>();
		this.instructionText2 = this.instructionText.Find("InstructionText2").GetComponent<Text>();
		this.instructionText3 = this.instructionText.Find("InstructionText3").GetComponent<Text>();
		this.instructionText4 = this.instructionText.Find("InstructionText4").GetComponent<Text>();
		this.tooltipText0 = new Text[2];
		this.tooltipText1 = new Text[2];
		this.tooltipText2 = new Text[2];
		this.tooltipText3 = new Text[2];
		this.tooltipText4 = new Text[2];
		this.tooltipText5 = new Text[2];
		this.tooltipButtonImage = new Image[2];
		this.tooltipButtonImage2 = new Image[2];
		this.tooltipButtonImage3 = new Image[2];
		this.tooltipButtonImage4 = new Image[2];
		this.tooltipButtonImageCanvas = new Canvas[2];
		this.tooltipButtonImageCanvas2 = new Canvas[2];
		this.tooltipButtonImageCanvas3 = new Canvas[2];
		this.tooltipButtonImageCanvas4 = new Canvas[2];
		this.tooltipButtonImageGo = new GameObject[2];
		this.tooltipButtonImage2Go = new GameObject[2];
		this.tooltipButtonImage3Go = new GameObject[2];
		this.tooltipButtonImage4Go = new GameObject[2];
		this.tooltipText0[0] = this.tooltip.transform.GetChild(1).GetComponent<Text>();
		this.tooltipText1[0] = this.tooltip.transform.GetChild(2).GetComponent<Text>();
		this.tooltipText2[0] = this.tooltip.transform.GetChild(3).GetComponent<Text>();
		this.tooltipText3[0] = this.tooltip.transform.GetChild(4).GetComponent<Text>();
		this.tooltipText4[0] = this.tooltip.transform.GetChild(5).GetComponent<Text>();
		this.tooltipText5[0] = this.tooltip.transform.GetChild(6).GetComponent<Text>();
		this.tooltipText0[1] = this.tooltipWorldSpace.transform.GetChild(1).GetComponent<Text>();
		this.tooltipText1[1] = this.tooltipWorldSpace.transform.GetChild(2).GetComponent<Text>();
		this.tooltipText2[1] = this.tooltipWorldSpace.transform.GetChild(3).GetComponent<Text>();
		this.tooltipText3[1] = this.tooltipWorldSpace.transform.GetChild(4).GetComponent<Text>();
		this.tooltipText4[1] = this.tooltipWorldSpace.transform.GetChild(5).GetComponent<Text>();
		this.tooltipText5[1] = this.tooltipWorldSpace.transform.GetChild(6).GetComponent<Text>();
		this.tooltipButtonImage[0] = this.tooltip.transform.Find("ItemActionImage").GetComponent<Image>();
		this.tooltipButtonImage[1] = this.tooltipWorldSpace.transform.Find("ItemActionImage").GetComponent<Image>();
		this.tooltipText2[0].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText3[0].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText4[0].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText5[0].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText2[1].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText3[1].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText4[1].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText5[1].rectTransform.pivot = new Vector2(0f, 1f);
		this.tooltipText2[0].alignment = TextAnchor.MiddleCenter;
		this.tooltipText3[0].alignment = TextAnchor.MiddleCenter;
		this.tooltipText4[0].alignment = TextAnchor.MiddleCenter;
		this.tooltipText5[0].alignment = TextAnchor.MiddleCenter;
		this.tooltipText2[1].alignment = TextAnchor.MiddleCenter;
		this.tooltipText3[1].alignment = TextAnchor.MiddleCenter;
		this.tooltipText4[1].alignment = TextAnchor.MiddleCenter;
		this.tooltipText5[1].alignment = TextAnchor.MiddleCenter;
		this.tooltipText2[0].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText3[0].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText4[0].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText5[0].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText2[1].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText3[1].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText4[1].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText5[1].rectTransform.sizeDelta = new Vector2(450f, 48f);
		this.tooltipText2[0].rectTransform.anchoredPosition = new Vector2(-115f, -128f);
		this.tooltipText3[0].rectTransform.anchoredPosition = new Vector2(-115f, -158f);
		this.tooltipText4[0].rectTransform.anchoredPosition = new Vector2(-115f, -188f);
		this.tooltipText5[0].rectTransform.anchoredPosition = new Vector2(-115f, -218f);
		this.tooltipText2[1].rectTransform.anchoredPosition = new Vector2(-115f, -128f);
		this.tooltipText3[1].rectTransform.anchoredPosition = new Vector2(-115f, -158f);
		this.tooltipText4[1].rectTransform.anchoredPosition = new Vector2(-115f, -188f);
		this.tooltipText5[1].rectTransform.anchoredPosition = new Vector2(-115f, -218f);
		if (this.mainGUI.agent.controllerTypeSpecific == "Keyboard" && (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode))
		{
			this.tooltipText1[0].rectTransform.sizeDelta = new Vector2(this.tooltipText1[0].rectTransform.sizeDelta.x, this.tooltipText1[0].rectTransform.sizeDelta.y - 20f);
			this.tooltipText1[1].rectTransform.sizeDelta = new Vector2(this.tooltipText1[1].rectTransform.sizeDelta.x, this.tooltipText1[1].rectTransform.sizeDelta.y - 20f);
			this.tooltipText1[0].rectTransform.anchoredPosition = new Vector2(this.tooltipText1[0].rectTransform.anchoredPosition.x, this.tooltipText1[0].rectTransform.anchoredPosition.y + 10f);
			this.tooltipText1[1].rectTransform.anchoredPosition = new Vector2(this.tooltipText1[1].rectTransform.anchoredPosition.x, this.tooltipText1[1].rectTransform.anchoredPosition.y + 10f);
			this.tooltipText2[0].rectTransform.anchoredPosition = new Vector2(-115f, -108f);
			this.tooltipText3[0].rectTransform.anchoredPosition = new Vector2(-115f, -138f);
			this.tooltipText4[0].rectTransform.anchoredPosition = new Vector2(-115f, -168f);
			this.tooltipText5[0].rectTransform.anchoredPosition = new Vector2(-115f, -198f);
			this.tooltipText2[1].rectTransform.anchoredPosition = new Vector2(-115f, -108f);
			this.tooltipText3[1].rectTransform.anchoredPosition = new Vector2(-115f, -138f);
			this.tooltipText4[1].rectTransform.anchoredPosition = new Vector2(-115f, -168f);
			this.tooltipText5[1].rectTransform.anchoredPosition = new Vector2(-115f, -198f);
		}
		this.tooltipButtonImage[0].rectTransform.anchoredPosition = new Vector2(-115f, -138f);
		this.tooltipButtonImage[1].rectTransform.anchoredPosition = new Vector2(-115f, -138f);
		if (this.gc.sessionDataBig.gameLanguage == "schinese" || this.gc.sessionDataBig.specialCharacterSizeFitting)
		{
			this.tooltipText1[0].resizeTextForBestFit = false;
			this.tooltipText1[1].resizeTextForBestFit = false;
		}
		if (this.mainGUI.agent.controllerTypeSpecific != "Keyboard")
		{
			for (int i = 0; i < 2; i++)
			{
				this.tooltipText2[i].alignment = TextAnchor.UpperLeft;
				this.tooltipText2[i].transform.localPosition = new Vector3(this.tooltipText2[i].transform.localPosition.x + 30f, this.tooltipText2[i].transform.localPosition.y, this.tooltipText2[i].transform.localPosition.z);
				this.tooltipText3[i].alignment = TextAnchor.UpperLeft;
				this.tooltipText3[i].transform.localPosition = new Vector3(this.tooltipText3[i].transform.localPosition.x + 30f, this.tooltipText3[i].transform.localPosition.y, this.tooltipText3[i].transform.localPosition.z);
				this.tooltipText4[i].alignment = TextAnchor.UpperLeft;
				this.tooltipText4[i].transform.localPosition = new Vector3(this.tooltipText4[i].transform.localPosition.x + 30f, this.tooltipText4[i].transform.localPosition.y, this.tooltipText4[i].transform.localPosition.z);
				this.tooltipText5[i].alignment = TextAnchor.UpperLeft;
				this.tooltipText5[i].transform.localPosition = new Vector3(this.tooltipText5[i].transform.localPosition.x + 30f, this.tooltipText5[i].transform.localPosition.y, this.tooltipText5[i].transform.localPosition.z);
			}
		}
		else
		{
			for (int j = 0; j < 2; j++)
			{
				this.tooltipText2[j].rectTransform.pivot = new Vector2(0.5f, 0.5f);
				this.tooltipText3[j].rectTransform.pivot = new Vector2(0.5f, 0.5f);
				this.tooltipText4[j].rectTransform.pivot = new Vector2(0.5f, 0.5f);
				this.tooltipText5[j].rectTransform.pivot = new Vector2(0.5f, 0.5f);
				this.tooltipText2[j].rectTransform.sizeDelta = new Vector2(600f, 48f);
				this.tooltipText3[j].rectTransform.sizeDelta = new Vector2(600f, 48f);
				this.tooltipText4[j].rectTransform.sizeDelta = new Vector2(600f, 48f);
				this.tooltipText5[j].rectTransform.sizeDelta = new Vector2(600f, 48f);
				this.tooltipText2[j].rectTransform.localPosition = new Vector2(160f, this.tooltipText2[j].rectTransform.localPosition.y);
				this.tooltipText3[j].rectTransform.localPosition = new Vector2(160f, this.tooltipText3[j].rectTransform.localPosition.y);
				this.tooltipText4[j].rectTransform.localPosition = new Vector2(160f, this.tooltipText4[j].rectTransform.localPosition.y);
				this.tooltipText5[j].rectTransform.localPosition = new Vector2(160f, this.tooltipText5[j].rectTransform.localPosition.y);
			}
		}
		this.instructionTextImage1 = this.instructionText.Find("InstructionTextImage1").GetComponent<Image>();
		this.instructionTextImage2 = this.instructionText.Find("InstructionTextImage2").GetComponent<Image>();
		this.instructionTextImage3 = this.instructionText.Find("InstructionTextImage3").GetComponent<Image>();
		this.instructionTextImage4 = this.instructionText.Find("InstructionTextImage4").GetComponent<Image>();
		this.tooltipButtonImage2[0] = this.tooltip.transform.Find("ItemActionImage2").GetComponent<Image>();
		this.tooltipButtonImage3[0] = this.tooltip.transform.Find("ItemActionImage3").GetComponent<Image>();
		this.tooltipButtonImage4[0] = this.tooltip.transform.Find("ItemActionImage4").GetComponent<Image>();
		this.tooltipButtonImageCanvas[0] = this.tooltipButtonImage[0].GetComponent<Canvas>();
		this.tooltipButtonImageCanvas2[0] = this.tooltipButtonImage2[0].GetComponent<Canvas>();
		this.tooltipButtonImageCanvas3[0] = this.tooltipButtonImage3[0].GetComponent<Canvas>();
		this.tooltipButtonImageCanvas4[0] = this.tooltipButtonImage4[0].GetComponent<Canvas>();
		this.tooltipButtonImageGo[0] = this.tooltipButtonImage[0].gameObject;
		this.tooltipButtonImage2Go[0] = this.tooltipButtonImage2[0].gameObject;
		this.tooltipButtonImage3Go[0] = this.tooltipButtonImage3[0].gameObject;
		this.tooltipButtonImage4Go[0] = this.tooltipButtonImage4[0].gameObject;
		this.tooltipButtonImage2[1] = this.tooltipWorldSpace.transform.Find("ItemActionImage2").GetComponent<Image>();
		this.tooltipButtonImage3[1] = this.tooltipWorldSpace.transform.Find("ItemActionImage3").GetComponent<Image>();
		this.tooltipButtonImage4[1] = this.tooltipWorldSpace.transform.Find("ItemActionImage4").GetComponent<Image>();
		this.tooltipButtonImageCanvas[1] = this.tooltipButtonImage[1].GetComponent<Canvas>();
		this.tooltipButtonImageCanvas2[1] = this.tooltipButtonImage2[1].GetComponent<Canvas>();
		this.tooltipButtonImageCanvas3[1] = this.tooltipButtonImage3[1].GetComponent<Canvas>();
		this.tooltipButtonImageCanvas4[1] = this.tooltipButtonImage4[1].GetComponent<Canvas>();
		this.tooltipButtonImageGo[1] = this.tooltipButtonImage[1].gameObject;
		this.tooltipButtonImage2Go[1] = this.tooltipButtonImage2[1].gameObject;
		this.tooltipButtonImage3Go[1] = this.tooltipButtonImage3[1].gameObject;
		this.tooltipButtonImage4Go[1] = this.tooltipButtonImage4[1].gameObject;
		if (this.gc.fourPlayerMode && this.mainGUI.fourPlayerNoToolbar)
		{
			for (int k = 0; k < 2; k++)
			{
				this.tooltipText2[k].transform.localPosition = new Vector2(this.tooltipText2[k].transform.localPosition.x, this.tooltipText2[k].transform.localPosition.y - 30f);
				this.tooltipButtonImage[k].transform.localPosition = new Vector2(this.tooltipButtonImage[k].transform.localPosition.x, this.tooltipButtonImage[k].transform.localPosition.y - 30f);
			}
		}
		this.selectionBoxAnimator = this.selectionBoxMain.GetComponent<Animator>();
		base.StartCoroutine(this.LateSetup());
		for (int l = 0; l < this.Slots.Count; l++)
		{
			if (this.Slots[l] != null)
			{
				this.gc.mainGUI.AllSlots.Remove(this.Slots[l]);
				global::UnityEngine.Object.Destroy(this.Slots[l].gameObject);
			}
		}
		this.Slots.Clear();
		this.slotXPos = -128;
		this.slotYPos = 96;
		this.numSlotRows = 5;
		if (this.mainGUI.agent.controllerTypeSpecific == "Keyboard" && (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar))
		{
			this.numSlotCols = 4;
			this.slotYPos = 110;
		}
		else
		{
			this.numSlotCols = 5;
			this.slotYPos = 32;
		}
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		for (int m = 0; m < this.numSlotCols; m++)
		{
			for (int n = 0; n < this.numSlotRows; n++)
			{
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.slots);
				gameObject.GetComponent<InvSlot>().slotNumber = num;
				gameObject.GetComponent<InvSlot>().totalSlotNumber = num2;
				gameObject.GetComponent<InvSlot>().realTotalSlotNumber = num3;
				gameObject.GetComponent<InvSlot>().slotType = "Player";
				gameObject.GetComponent<InvSlot>().slotTypePlayer = true;
				gameObject.transform.Find("ToolbarSlotNum").gameObject.SetActive(false);
				if (num > 19 && (!(this.mainGUI.agent.controllerTypeSpecific != "Keyboard") || num - 19 != 5))
				{
					if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
					{
						gameObject.transform.Find("ToolbarSlotNum").GetComponent<Text>().text = string.Empty + (num - 19);
					}
					GameObject gameObject2 = gameObject.transform.Find("ToolbarArrowImage").gameObject;
					if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
					{
						gameObject2.SetActive(true);
					}
					else
					{
						gameObject2.SetActive(false);
					}
					if (num == 20)
					{
						gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
					}
					else if (num == 21)
					{
						gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 270f);
					}
					else if (num == 22)
					{
						gameObject2.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
					}
				}
				this.Slots.Add(gameObject.GetComponent<InvSlot>());
				this.mainGUI.AllSlots.Add(gameObject.GetComponent<InvSlot>());
				gameObject.name = string.Concat(new object[]
				{
					"InvSlot (",
					m + 1,
					".",
					n + 1,
					")"
				});
				gameObject.transform.SetParent(base.transform.GetChild(0).transform.GetChild(0).transform);
				gameObject.GetComponent<RectTransform>().localPosition = new Vector3((float)this.slotXPos, (float)this.slotYPos, 0f);
				this.slotXPos += 80;
				if (n == this.numSlotRows - 1)
				{
					this.slotXPos = -128;
					this.slotYPos -= 80;
					if (m == 3)
					{
						this.slotYPos = 112;
					}
				}
				gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject.GetComponent<InvSlot>().canvas = gameObject.transform.parent.GetComponent<Canvas>();
				num++;
				num2++;
				num3++;
			}
		}
		num -= this.numSlotRows;
		num2 -= this.numSlotRows;
		if (this.mainGUI.agent.controllerTypeSpecific == "Keyboard" && (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar))
		{
			num += 5;
			this.slotXPos = -128;
			this.slotYPos = 0;
			this.database.toolbarSlots = 5;
			for (int num4 = 0; num4 < this.database.toolbarSlots; num4++)
			{
				GameObject gameObject3 = global::UnityEngine.Object.Instantiate<GameObject>(this.slots);
				gameObject3.GetComponent<InvSlot>().slotNumber = num;
				gameObject3.GetComponent<InvSlot>().totalSlotNumber = num2;
				gameObject3.GetComponent<InvSlot>().realTotalSlotNumber = num3;
				gameObject3.GetComponent<InvSlot>().slotType = "Toolbar";
				gameObject3.GetComponent<InvSlot>().slotTypeToolbar = true;
				if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
				{
					gameObject3.transform.Find("ToolbarSlotNum").GetComponent<Text>().text = string.Empty + (num - 19);
				}
				this.Slots.Add(gameObject3.GetComponent<InvSlot>());
				this.mainGUI.AllSlots.Add(gameObject3.GetComponent<InvSlot>());
				gameObject3.name = "ToolbarSlot (" + num4 + ")";
				gameObject3.transform.SetParent(this.mainGUI.transform.Find("Toolbar").transform);
				gameObject3.GetComponent<RectTransform>().localPosition = new Vector3((float)this.slotXPos, (float)this.slotYPos, 0f);
				this.slotXPos += 80;
				gameObject3.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject3.GetComponent<InvSlot>().canvas = gameObject3.transform.parent.GetComponent<Canvas>();
				num++;
				num2++;
				num3++;
			}
		}
		else
		{
			IEnumerator enumerator = this.mainGUI.transform.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					if (transform.gameObject.name == "InvButton" || transform.gameObject.name == "QuestButton" || transform.gameObject.name == "CharacterButton" || transform.gameObject.name == "Outline1" || transform.gameObject.name == "Outline2" || transform.gameObject.name == "Outline3")
					{
						transform.gameObject.SetActive(false);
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
			this.mainGUI.toolbar.GetComponent<Image>().color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
			this.mainGUI.toolbar.transform.GetChild(0).GetComponent<Image>().color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
			this.database.toolbarSlots = 5;
			for (int num5 = 0; num5 < this.database.toolbarSlots; num5++)
			{
				GameObject gameObject4 = global::UnityEngine.Object.Instantiate<GameObject>(this.slots);
				gameObject4.GetComponent<InvSlot>().slotNumber = num;
				gameObject4.GetComponent<InvSlot>().totalSlotNumber = num2;
				gameObject4.GetComponent<InvSlot>().slotType = "Toolbar";
				gameObject4.GetComponent<InvSlot>().slotTypeToolbar = true;
				gameObject4.transform.Find("ToolbarSlotNum").gameObject.SetActive(false);
				GameObject gameObject5 = gameObject4.transform.Find("ToolbarArrowImage").gameObject;
				if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
				{
					gameObject5.SetActive(true);
				}
				else
				{
					gameObject5.SetActive(false);
				}
				if (num == 20)
				{
					gameObject5.transform.localRotation = Quaternion.Euler(0f, 0f, 180f);
				}
				else if (num == 21)
				{
					gameObject5.transform.localRotation = Quaternion.Euler(0f, 0f, 270f);
				}
				else if (num == 22)
				{
					gameObject5.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
				}
				this.Slots.Add(gameObject4.GetComponent<InvSlot>());
				this.mainGUI.AllSlots.Add(gameObject4.GetComponent<InvSlot>());
				gameObject4.name = "ToolbarSlot (" + num5 + ")";
				gameObject4.transform.SetParent(this.mainGUI.transform.Find("Toolbar").transform);
				int num6 = 0;
				if (this.mainGUI.agent.controllerType != "Keyboard" || (this.gc.fourPlayerMode && this.mainGUI.fourPlayerNoToolbar))
				{
					if (this.gc.coopMode)
					{
						if (this.mainGUI.agent == this.gc.playerAgent2)
						{
							num6 = 476;
						}
						else
						{
							num6 = 33;
						}
					}
					else
					{
						num6 = 33;
					}
				}
				if (num5 == 0)
				{
					gameObject4.GetComponent<RectTransform>().localPosition = new Vector3((float)(-90 + num6), 68f, 0f);
				}
				else if (num5 == 1)
				{
					gameObject4.GetComponent<RectTransform>().localPosition = new Vector3((float)(-170 + num6), 28f, 0f);
				}
				else if (num5 == 2)
				{
					gameObject4.GetComponent<RectTransform>().localPosition = new Vector3((float)(-10 + num6), 28f, 0f);
				}
				else if (num5 == 3)
				{
					gameObject4.GetComponent<RectTransform>().localPosition = new Vector3((float)(-90 + num6), -12f, 0f);
				}
				else if (num5 == 4)
				{
					gameObject4.GetComponent<RectTransform>().localPosition = new Vector3(2000f, 68f, 0f);
				}
				gameObject4.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject4.GetComponent<InvSlot>().canvas = gameObject4.transform.parent.GetComponent<Canvas>();
				num++;
				num2++;
			}
		}
		num = 0;
		num2 += this.numSlotRows;
		this.slotXPos = -200;
		this.slotYPos = 0;
		for (int num7 = 0; num7 < this.database.npcInvSlots; num7++)
		{
			if (num7 == 0)
			{
				this.firstNPCChestSlot = num2;
			}
			GameObject gameObject6 = global::UnityEngine.Object.Instantiate<GameObject>(this.slots);
			gameObject6.GetComponent<InvSlot>().slotNumber = num7;
			gameObject6.GetComponent<InvSlot>().totalSlotNumber = num2;
			gameObject6.GetComponent<InvSlot>().slotType = "NPCChest";
			gameObject6.GetComponent<InvSlot>().slotTypeNPCChest = true;
			this.Slots.Add(gameObject6.GetComponent<InvSlot>());
			this.mainGUI.AllSlots.Add(gameObject6.GetComponent<InvSlot>());
			gameObject6.name = "NPCSlot (" + num7 + ")";
			gameObject6.transform.SetParent(this.worldSpaceGUI.npcChest.transform.GetChild(0).transform);
			gameObject6.GetComponent<RectTransform>().localPosition = new Vector3((float)this.slotXPos, (float)this.slotYPos, 0f);
			this.slotXPos += 80;
			gameObject6.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject6.GetComponent<InvSlot>().canvas = gameObject6.transform.parent.transform.parent.GetComponent<Canvas>();
			num++;
			num2++;
		}
		this.slotXPos = -80;
		this.slotYPos = 0;
		for (int num8 = 0; num8 < this.database.chestInvSlots; num8++)
		{
			if (num8 == 0)
			{
				this.firstChestSlot = num2;
			}
			GameObject gameObject7 = global::UnityEngine.Object.Instantiate<GameObject>(this.slots);
			gameObject7.GetComponent<InvSlot>().slotNumber = num8;
			gameObject7.GetComponent<InvSlot>().totalSlotNumber = num2;
			gameObject7.GetComponent<InvSlot>().slotType = "Chest";
			gameObject7.GetComponent<InvSlot>().slotTypeChest = true;
			gameObject7.transform.Find("ToolbarSlotNum").gameObject.SetActive(false);
			this.Slots.Add(gameObject7.GetComponent<InvSlot>());
			this.mainGUI.AllSlots.Add(gameObject7.GetComponent<InvSlot>());
			gameObject7.name = "ChestSlot (" + num8 + ")";
			gameObject7.transform.SetParent(this.worldSpaceGUI.chest.transform.GetChild(0).transform);
			gameObject7.GetComponent<RectTransform>().localPosition = new Vector3((float)this.slotXPos, (float)this.slotYPos, 0f);
			this.slotXPos += 80;
			gameObject7.transform.localScale = new Vector3(1f, 1f, 1f);
			gameObject7.GetComponent<InvSlot>().canvas = gameObject7.transform.parent.transform.parent.GetComponent<Canvas>();
			num++;
			num2++;
		}
		this.slotXPos = -128;
		this.slotYPos = 32;
		num = 0;
		for (int num9 = 0; num9 < this.numSlotCols; num9++)
		{
			for (int num10 = 0; num10 < this.numSlotRows; num10++)
			{
				if (num9 == 0 && num10 == 0)
				{
					this.firstUseOnSlot = num2;
				}
				GameObject gameObject8 = global::UnityEngine.Object.Instantiate<GameObject>(this.slots);
				gameObject8.GetComponent<InvSlot>().slotNumber = num;
				gameObject8.GetComponent<InvSlot>().totalSlotNumber = num2;
				gameObject8.GetComponent<InvSlot>().slotType = "UseOn";
				gameObject8.GetComponent<InvSlot>().slotTypeUseOn = true;
				gameObject8.transform.Find("ToolbarSlotNum").gameObject.SetActive(false);
				this.Slots.Add(gameObject8.GetComponent<InvSlot>());
				this.mainGUI.AllSlots.Add(gameObject8.GetComponent<InvSlot>());
				gameObject8.name = string.Concat(new object[]
				{
					"UseOnSlot (",
					num9 + 1,
					".",
					num10 + 1,
					")"
				});
				gameObject8.transform.SetParent(this.worldSpaceGUI.useOn.transform);
				gameObject8.GetComponent<RectTransform>().localPosition = new Vector3((float)this.slotXPos, (float)this.slotYPos, 0f);
				this.slotXPos += 80;
				if (num10 == this.numSlotRows - 1)
				{
					this.slotXPos = -128;
					this.slotYPos -= 80;
					if (num9 == 3)
					{
						this.slotYPos = 112;
					}
				}
				gameObject8.transform.localScale = new Vector3(1f, 1f, 1f);
				gameObject8.GetComponent<InvSlot>().canvas = gameObject8.transform.parent.transform.parent.GetComponent<Canvas>();
				num++;
				num2++;
			}
		}
		if (this.mainGUI.agent == this.gc.playerAgent)
		{
			CharacterSelect component = GameObject.Find("CharacterSelectMenu").GetComponent<CharacterSelect>();
			component.FakeStart();
			this.slotXPos = -280;
			this.slotYPos = 0;
			num = 0;
			Sprite sprite = this.gr.gui[16];
			for (int num11 = 0; num11 < 6; num11++)
			{
				for (int num12 = 0; num12 < 8; num12++)
				{
					if (num11 == 0 && num12 == 0)
					{
						this.firstCharacterSelectSlot = num2;
					}
					GameObject gameObject9 = global::UnityEngine.Object.Instantiate<GameObject>(this.slots);
					gameObject9.GetComponent<InvSlot>().slotNumber = num;
					gameObject9.GetComponent<InvSlot>().totalSlotNumber = num2;
					gameObject9.GetComponent<InvSlot>().slotType = "CharacterSelect";
					gameObject9.GetComponent<InvSlot>().slotTypeCharacterSelect = true;
					gameObject9.transform.Find("ToolbarSlotNum").gameObject.SetActive(false);
					gameObject9.transform.Find("InvItemIcon").gameObject.SetActive(false);
					gameObject9.transform.Find("InvItemCount").gameObject.SetActive(false);
					this.Slots.Add(gameObject9.GetComponent<InvSlot>());
					this.mainGUI.AllSlots.Add(gameObject9.GetComponent<InvSlot>());
					if (this.gc.coopMode || this.gc.fourPlayerMode)
					{
						this.gc.playerAgent2.mainGUI.invInterface.Slots.Add(gameObject9.GetComponent<InvSlot>());
						this.gc.playerAgent2.mainGUI.AllSlots.Add(gameObject9.GetComponent<InvSlot>());
						if (this.gc.fourPlayerMode)
						{
							this.gc.playerAgent3.mainGUI.invInterface.Slots.Add(gameObject9.GetComponent<InvSlot>());
							this.gc.playerAgent3.mainGUI.AllSlots.Add(gameObject9.GetComponent<InvSlot>());
							this.gc.playerAgent4.mainGUI.invInterface.Slots.Add(gameObject9.GetComponent<InvSlot>());
							this.gc.playerAgent4.mainGUI.AllSlots.Add(gameObject9.GetComponent<InvSlot>());
						}
					}
					gameObject9.name = string.Concat(new object[]
					{
						"CharacterSelectSlot (",
						num11 + 1,
						".",
						num12 + 1,
						")"
					});
					gameObject9.transform.SetParent(this.mainGUI.characterSelect.transform.Find("CharacterBoxes").transform);
					gameObject9.GetComponent<RectTransform>().localPosition = new Vector3((float)this.slotXPos, (float)this.slotYPos, 0f);
					component.slotAgent[num] = global::UnityEngine.Object.Instantiate<GameObject>(this.slotAgent);
					component.slotAgent[num].transform.position = gameObject9.transform.position;
					component.slotAgent[num].transform.SetParent(gameObject9.transform);
					component.slotAgent[num].transform.localScale = new Vector3(1f, 1f, 1f);
					gameObject9.GetComponent<InvSlot>().canvas = gameObject9.transform.parent.transform.parent.GetComponent<Canvas>();
					this.slotXPos += 80;
					if (num12 == 7)
					{
						this.slotXPos = -280;
						this.slotYPos -= 80;
					}
					gameObject9.transform.localScale = new Vector3(1f, 1f, 1f);
					if (num >= 32)
					{
						gameObject9.GetComponent<InvSlot>().itemImage.sprite = sprite;
					}
					num++;
					num2++;
				}
			}
		}
		for (int num13 = 0; num13 < 4; num13++)
		{
			this.ItemButtonList.Add(new ItemButton());
		}
	}

	public void RealAwakeB()
	{
		this.database = base.transform.GetComponentInParent<MainGUI>().agent.GetComponent<InvDatabase>();
	}

	private void Start()
	{
	}

	public IEnumerator LateSetup()
	{
		yield return null;
		if (this.mainGUI.agent.controllerTypeSpecific == "Keyboard")
		{
			this.instructionText1.text = this.gc.nameDB.GetName("InvInstr1", "Interface");
			this.instructionText2.text = this.gc.nameDB.GetName("InvInstr2", "Interface");
			this.instructionText3.text = string.Empty;
			this.instructionText4.text = string.Empty;
			for (int i = 0; i < 2; i++)
			{
				this.tooltipText3[i].text = string.Empty;
				this.tooltipText4[i].text = string.Empty;
				this.tooltipText5[i].text = string.Empty;
			}
			this.instructionTextImage1.gameObject.SetActive(false);
			this.instructionTextImage2.gameObject.SetActive(false);
			this.instructionTextImage3.gameObject.SetActive(false);
			this.instructionTextImage4.gameObject.SetActive(false);
		}
		else
		{
			this.instructionText1.text = this.gc.nameDB.GetName("InvInstr3", "Interface");
			this.instructionText2.text = this.gc.nameDB.GetName("InvInstr4", "Interface");
			this.instructionText3.text = this.gc.nameDB.GetName("InvInstr5", "Interface");
			this.instructionText4.text = this.gc.nameDB.GetName("InvInstr6", "Interface");
			for (int j = 0; j < 2; j++)
			{
				if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
				{
					this.tooltipText3[j].text = this.gc.nameDB.GetName("InvInstr5", "Interface");
				}
				else
				{
					this.tooltipText3[j].text = string.Empty;
				}
				this.tooltipText4[j].text = this.gc.nameDB.GetName("InvInstr6", "Interface");
			}
			Vector3 localPosition = this.instructionText1.rectTransform.localPosition;
			Vector3 localPosition2 = this.instructionText2.rectTransform.localPosition;
			Vector3 localPosition3 = this.instructionText3.rectTransform.localPosition;
			Vector3 localPosition4 = this.instructionText4.rectTransform.localPosition;
			this.instructionText1.rectTransform.localPosition = new Vector3(0f, localPosition.y, localPosition.z);
			this.instructionText2.rectTransform.localPosition = new Vector3(0f, localPosition2.y, localPosition2.z);
			this.instructionText3.rectTransform.localPosition = new Vector3(0f, localPosition3.y, localPosition3.z);
			this.instructionText4.rectTransform.localPosition = new Vector3(0f, localPosition4.y, localPosition4.z);
		}
		InvInterface.hatefulName = this.gc.nameDB.GetName("Hateful", "Interface");
		InvInterface.annoyedName = this.gc.nameDB.GetName("Annoyed", "Interface");
		InvInterface.friendlyName = this.gc.nameDB.GetName("Friendly", "Interface");
		InvInterface.loyalName = this.gc.nameDB.GetName("Loyal", "Interface");
		InvInterface.alignedName = this.gc.nameDB.GetName("Aligned", "Interface");
		InvInterface.submissiveName = this.gc.nameDB.GetName("Submissive", "Interface");
		InvInterface.neutralName = this.gc.nameDB.GetName("Neutral", "Interface");
		InvInterface.guiltyName = this.gc.nameDB.GetName("Guilty", "Interface");
		InvInterface.emptyName = this.gc.nameDB.GetName("Empty", "Object");
		InvInterface.innocentName = this.gc.nameDB.GetName("Innocent", "Interface");
		InvInterface.ammoName = this.gc.nameDB.GetName("Ammo", "Interface");
		InvInterface.chargeTimeName = this.gc.nameDB.GetName("ChargeTime", "Interface");
		InvInterface.timeName = this.gc.nameDB.GetName("Time", "Interface");
		InvInterface.secondsName = this.gc.nameDB.GetName("Seconds", "Interface");
		InvInterface.countName = this.gc.nameDB.GetName("Count", "Interface");
		InvInterface.infiniteName = this.gc.nameDB.GetName("Infinite", "Interface");
		InvInterface.durabilityName = this.gc.nameDB.GetName("Durability", "Interface");
		InvInterface.baseDamageName = this.gc.nameDB.GetName("BaseDamage", "Interface");
		InvInterface.addOnsName = this.gc.nameDB.GetName("AddOns", "Interface");
		InvInterface.bonusesName = this.gc.nameDB.GetName("Bonus", "Interface");
		InvInterface.contentsName = this.gc.nameDB.GetName("Contents", "Interface");
		this.clickTo = this.gc.nameDB.GetName("ClickTo", "Interface");
		this.leftClickTo = this.gc.nameDB.GetName("LeftClickTo", "Interface");
		this.rightClickTo = this.gc.nameDB.GetName("RightClickTo", "Interface");
		this.assignToToolbar = this.gc.nameDB.GetName("InvInstr5", "Interface");
		this.dropItem = this.gc.nameDB.GetName("InvInstr6", "Interface");
		this.dropSplitItem = "   " + this.gc.nameDB.GetName("InvInstr8", "Interface");
		if (this.mainGUI.agent.controllerTypeSpecific == "Keyboard")
		{
			this.assignToToolbar = this.gc.nameDB.GetName("InvInstr2", "Interface");
			this.dropItem = this.gc.nameDB.GetName("InvInstr1", "Interface");
			this.dropSplitItem = this.gc.nameDB.GetName("InvInstr9", "Interface");
		}
		yield break;
	}

	public void ShowCursorText(string myText)
	{
		this.ShowCursorText(myText, string.Empty, null, 0);
	}

	public void ShowCursorText(string myText, string myText2)
	{
		this.ShowCursorText(myText, myText2, null, 0);
	}

	public void ShowCursorText(string myText, int specificColor)
	{
		this.ShowCursorText(myText, string.Empty, null, specificColor);
	}

	public void ShowCursorText(string myText, string myText2, PlayfieldObject myPlayfieldObject)
	{
		this.ShowCursorText(myText, myText2, myPlayfieldObject, 0);
	}

	public void ShowCursorText(string myText, string myText2, PlayfieldObject myPlayfieldObject, int specificColor)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (this.gc.levelEnded)
		{
			return;
		}
		if (this.cursorTextAgent != null)
		{
			this.cursorTextAgent.showingCursorText = false;
			this.cursorTextAgent = null;
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.mainGUI2.openedQuestSheet && this.gc.mainGUI2.questSheetScript.openedByPlayer == this.gc.playerAgent2)
			{
				flag = true;
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3.openedQuestSheet && this.gc.mainGUI3.questSheetScript.openedByPlayer == this.gc.playerAgent3)
				{
					flag2 = true;
				}
				if (this.gc.mainGUI4.openedQuestSheet && this.gc.mainGUI4.questSheetScript.openedByPlayer == this.gc.playerAgent4)
				{
					flag3 = true;
				}
			}
		}
		if (Cursor.visible || this.mainGUI.agent.controllerType != "Keyboard" || flag || flag2 || flag3)
		{
			this.cursorTextCanvas.enabled = true;
			this.cursorTextString.text = myText;
			if (myPlayfieldObject != null)
			{
				if (myPlayfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent = (Agent)myPlayfieldObject;
					this.cursorTextAgent = agent;
					this.cursorTextAgent.showingCursorText = true;
					if (this.gc.levelType == "Normal")
					{
						try
						{
							if (agent.health != agent.healthMax && agent.health != 0f && !agent.localPlayer)
							{
								agent.agentHealthBar.ChangeHealth(true, false);
							}
						}
						catch
						{
							Debug.LogError("Error in AgentHealthBar ChangeHealth: " + agent);
						}
					}
					if (agent.ownerID > 0)
					{
						this.cursorTextString.color = new Color32(byte.MaxValue, 225, 0, byte.MaxValue);
					}
					else
					{
						this.cursorTextString.color = Color.white;
					}
				}
				else if (myPlayfieldObject.playfieldObjectType == "ObjectReal")
				{
					ObjectReal objectReal = (ObjectReal)myPlayfieldObject;
					if (objectReal.owner > 0)
					{
						this.cursorTextString.color = new Color32(byte.MaxValue, 225, 0, byte.MaxValue);
					}
					else
					{
						this.cursorTextString.color = Color.white;
					}
				}
				else if (myPlayfieldObject.playfieldObjectType == "Item")
				{
					Item item = (Item)myPlayfieldObject;
					if (item.owner != null)
					{
						if (item.owner.isPlayer == 0)
						{
							this.cursorTextString.color = new Color32(byte.MaxValue, 225, 0, byte.MaxValue);
						}
						else
						{
							this.cursorTextString.color = Color.white;
						}
					}
					else
					{
						this.cursorTextString.color = Color.white;
					}
				}
			}
			else
			{
				this.cursorTextString.color = Color.white;
			}
			if (myText2 != string.Empty && myText2 != "\n()")
			{
				if (myText2.Contains("Hateful"))
				{
					this.cursorTextString2.color = Color.red;
					this.cursorTextString2.text = "\n(" + InvInterface.hatefulName + ")";
				}
				else if (myText2.Contains("Annoyed"))
				{
					this.cursorTextString2.color = new Color32(byte.MaxValue, 155, 0, byte.MaxValue);
					this.cursorTextString2.text = "\n(" + InvInterface.annoyedName + ")";
				}
				else if (myText2.Contains("Friendly"))
				{
					this.cursorTextString2.color = Color.cyan;
					this.cursorTextString2.text = "\n(" + InvInterface.friendlyName + ")";
				}
				else if (myText2.Contains("Loyal"))
				{
					this.cursorTextString2.color = Color.cyan;
					this.cursorTextString2.text = "\n(" + InvInterface.loyalName + ")";
				}
				else if (myText2.Contains("Aligned"))
				{
					this.cursorTextString2.color = Color.green;
					this.cursorTextString2.text = "\n(" + InvInterface.alignedName + ")";
				}
				else if (myText2.Contains("Submissive"))
				{
					this.cursorTextString2.color = Color.green;
					this.cursorTextString2.text = "\n(" + InvInterface.submissiveName + ")";
				}
				else if (myText2.Contains("Teleport"))
				{
					this.cursorTextString2.color = Color.red;
					this.cursorTextString2.text = "\n" + this.gc.nameDB.GetName(myText2, "Interface");
				}
				else if (myText2.Contains("Requirement"))
				{
					this.cursorTextString2.color = Color.red;
					this.cursorTextString2.text = "\n(" + this.gc.nameDB.GetName(myText2, "Unlock") + ")";
				}
				else if (myText2.Contains("Steam"))
				{
					this.cursorTextString2.color = Color.red;
					this.cursorTextString2.text = "\n(" + this.gc.nameDB.GetName(myText2, "Interface") + ")";
				}
				else if (myText2.Contains("RightClickToChangeCharacter"))
				{
					this.cursorTextString2.color = Color.yellow;
					this.cursorTextString2.text = "\n(" + this.gc.nameDB.GetName(myText2, "Interface") + ")";
				}
				else if (myText2.Contains("OnlyPasswordProtected"))
				{
					this.cursorTextString2.color = Color.red;
					this.cursorTextString2.text = "\n(" + this.gc.nameDB.GetName(myText2, "Interface") + ")";
				}
				else if (myText2 != string.Empty && myText2 != null)
				{
					this.cursorTextString2.color = Color.white;
					this.cursorTextString2.text = myText2;
				}
				if (this.cursorTextString2.text.Contains("E_"))
				{
					this.cursorTextString2.color = Color.white;
					this.cursorTextString2.text = myText2;
				}
				if (!myText2.Contains("Neutral"))
				{
					this.cursorTextCanvas2.enabled = true;
				}
				else
				{
					this.cursorTextCanvas2.enabled = false;
				}
			}
			else
			{
				this.cursorTextCanvas2.enabled = false;
			}
			this.cursorTextCanvas4.enabled = false;
			this.cursorTextCanvas5.enabled = false;
			bool flag4 = false;
			if (myPlayfieldObject != null && myPlayfieldObject.playfieldObjectType == "Agent")
			{
				Agent agent2 = (Agent)myPlayfieldObject;
				if (agent2.statusEffects.StatusEffectList.Count > 0 && (agent2.isPlayer == 0 || !agent2.localPlayer))
				{
					this.cursorTextCanvas4.enabled = true;
					this.cursorTextString4.color = Color.magenta;
					if (this.cursorTextCanvas2.enabled)
					{
						this.cursorTextString4.text = "\n\n(";
					}
					else
					{
						this.cursorTextString4.text = "\n(";
					}
					if (agent2.statusEffects.StatusEffectList.Count > 1)
					{
						Text text = this.cursorTextString4;
						text.text = text.text + this.gc.nameDB.GetName(agent2.statusEffects.StatusEffectList[0].statusEffectName, "StatusEffect") + "...)";
					}
					else
					{
						Text text2 = this.cursorTextString4;
						text2.text = text2.text + this.gc.nameDB.GetName(agent2.statusEffects.StatusEffectList[0].statusEffectName, "StatusEffect") + ")";
					}
				}
				bool flag5 = false;
				if (this.mainGUI.agent.enforcer || this.mainGUI.agent.bigQuest == "Cop")
				{
					if (!agent2.statusEffects.IsInnocent(this.mainGUI.agent))
					{
						if (!agent2.dead)
						{
							flag5 = true;
							if (this.cursorTextCanvas4.enabled)
							{
								this.cursorTextCanvas5.enabled = true;
								this.cursorTextString5.color = new Color32(byte.MaxValue, 155, 0, byte.MaxValue);
								if (this.cursorTextCanvas2.enabled)
								{
									this.cursorTextString5.text = "\n\n\n(";
								}
								else
								{
									this.cursorTextString5.text = "\n\n(";
								}
								Text text3 = this.cursorTextString5;
								text3.text = text3.text + InvInterface.guiltyName + ")";
							}
							else
							{
								this.cursorTextCanvas4.enabled = true;
								this.cursorTextString4.color = new Color32(byte.MaxValue, 155, 0, byte.MaxValue);
								if (this.cursorTextCanvas2.enabled)
								{
									this.cursorTextString4.text = "\n\n(";
								}
								else
								{
									this.cursorTextString4.text = "\n(";
								}
								Text text4 = this.cursorTextString4;
								text4.text = text4.text + InvInterface.guiltyName + ")";
							}
						}
					}
				}
				if (this.mainGUI.agent.statusEffects.hasSpecialAbility("StealingGlove") && agent2.pickpocketedTimes > 0 && agent2.isPlayer == 0 && agent2.objectMultAgent.emptyInventoryPickpocket)
				{
					if (flag5)
					{
						if (this.cursorTextCanvas5.enabled)
						{
							if (this.cursorTextCanvas2.enabled)
							{
								Text text5 = this.cursorTextString5;
								text5.text = text5.text + " <color=white>" + InvInterface.emptyName + "</color>";
							}
							else
							{
								flag4 = true;
								Text text6 = this.cursorTextString5;
								text6.text = text6.text + "\n<color=white>" + InvInterface.emptyName + "</color>";
							}
						}
						else if (this.cursorTextCanvas4.enabled)
						{
							this.cursorTextCanvas5.enabled = true;
							this.cursorTextString5.color = Color.white;
							if (this.cursorTextCanvas2.enabled)
							{
								this.cursorTextString5.text = "\n\n\n";
							}
							else
							{
								this.cursorTextString5.text = "\n\n";
							}
							Text text7 = this.cursorTextString5;
							text7.text += InvInterface.emptyName;
						}
					}
					else if (this.cursorTextCanvas4.enabled)
					{
						this.cursorTextCanvas5.enabled = true;
						this.cursorTextString5.color = Color.white;
						if (this.cursorTextCanvas2.enabled)
						{
							this.cursorTextString5.text = "\n\n\n";
						}
						else
						{
							this.cursorTextString5.text = "\n\n";
						}
						Text text8 = this.cursorTextString5;
						text8.text += InvInterface.emptyName;
					}
					else
					{
						this.cursorTextCanvas4.enabled = true;
						this.cursorTextString4.color = Color.white;
						if (this.cursorTextCanvas2.enabled)
						{
							this.cursorTextString4.text = "\n\n";
						}
						else
						{
							this.cursorTextString4.text = "\n";
						}
						Text text9 = this.cursorTextString4;
						text9.text += InvInterface.emptyName;
					}
				}
			}
			if (specificColor != 0)
			{
				this.cursorTextString.color = new Color32(byte.MaxValue, 225, 0, byte.MaxValue);
			}
			if (this.cursorTextString.text != string.Empty)
			{
				this.cursorTextBackgroundCanvas.enabled = true;
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.cursorTextRect);
			this.cursorTextBackgroundRect.localPosition = new Vector2(this.cursorTextRect.localPosition.x - 17f, 8f);
			float num = this.cursorTextRect.rect.width;
			float num2 = 54.5f;
			if (flag4)
			{
				num2 += 44f;
			}
			if (this.cursorTextString.text.Contains("\n"))
			{
				num2 += 44f;
			}
			if (this.cursorTextCanvas2.enabled)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.cursorTextRect2);
				if (this.cursorTextRect2.rect.width > num)
				{
					num = this.cursorTextRect2.rect.width;
				}
				num2 += 44f;
			}
			if (this.cursorTextCanvas4.enabled)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.cursorTextRect4);
				if (this.cursorTextRect4.rect.width > num)
				{
					num = this.cursorTextRect4.rect.width;
				}
				num2 += 44f;
			}
			if (this.cursorTextCanvas5.enabled)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.cursorTextRect5);
				if (this.cursorTextRect5.rect.width > num)
				{
					num = this.cursorTextRect5.rect.width;
				}
				num2 += 44f;
			}
			this.cursorTextBackgroundRect.sizeDelta = new Vector2(num * 0.5f + 30f, num2);
		}
	}

	public void HideCursorText()
	{
		this.cursorTextCanvas.enabled = false;
		this.cursorTextCanvas2.enabled = false;
		this.cursorTextCanvas4.enabled = false;
		this.cursorTextCanvas5.enabled = false;
		this.cursorTextBackgroundCanvas.enabled = false;
		if (this.cursorTextAgent != null)
		{
			this.cursorTextAgent.showingCursorText = false;
			this.cursorTextAgent = null;
		}
	}

	public string AddSyringeText(InvItem item, bool isTitle)
	{
		string text = string.Empty;
		if (item.invItemName == "Syringe" || item.invItemName == "Cocktail")
		{
			if (item.contents.Count > 0)
			{
				if (isTitle)
				{
					text += " (";
				}
				if (item.invItemName == "Syringe")
				{
					if (this.gc.syringesIdentified.Contains(item.contents[0]) || this.mainGUI.agent.statusEffects.hasTrait("IdentifyScience") || item.identifiedContents)
					{
						text += this.gc.nameDB.GetName(item.contents[0], "StatusEffect");
					}
					else
					{
						text += "????";
					}
				}
				else if (item.identifiedContents)
				{
					text += this.gc.nameDB.GetName(item.contents[0], "StatusEffect");
				}
				else
				{
					text += "????";
				}
			}
			else
			{
				text += "Empty";
			}
			if (isTitle)
			{
				text += ")";
			}
		}
		if ((item.invItemName == "Key" || item.invItemName == "KeyCard" || item.invItemName == "SafeCombination") && item.invItemCount == 1 && item.contents.Count > 0)
		{
			string name = this.gc.nameDB.GetName(item.contents[0], "Object");
			if (!name.Contains("E_"))
			{
				text += " (";
				text += name;
				text += ")";
			}
		}
		return text;
	}

	public string AddSyringeStatusText(string myContents)
	{
		string text = string.Empty;
		text += " (";
		if (this.gc.syringesIdentified.Contains(myContents) || this.mainGUI.agent.statusEffects.hasTrait("IdentifyScience"))
		{
			text += this.gc.nameDB.GetName(myContents, "StatusEffect");
		}
		else
		{
			text += "????";
		}
		return text + ")";
	}

	public int AddSyringeTime(InvItem item)
	{
		if (item.invItemName == "Syringe" && item.contents.Count > 0 && (this.gc.syringesIdentified.Contains(item.contents[0]) || this.mainGUI.agent.statusEffects.hasTrait("IdentifyScience") || item.identifiedContents))
		{
			return this.mainGUI.agent.statusEffects.GetStatusEffectTime(item.contents[0]);
		}
		return 0;
	}

	public void ShowTooltip(Vector3 toolPosition, InvSlot invSlot)
	{
		this.ShowTooltip(toolPosition, invSlot, null);
	}

	public void ShowTooltip(Vector3 toolPosition, InvSlot invSlot, string buttonName)
	{
		InvItem invItem = null;
		Agent agent = null;
		ObjectReal objectReal = null;
		int num = 0;
		if (invSlot != null)
		{
			invItem = invSlot.item;
			agent = invSlot.slotAgent;
			objectReal = invSlot.slotObject;
			this.tooltipInvslot = invSlot;
			this.tooltipCanvas.enabled = true;
			if (this.mainGUI.agent.controllerType != "Keyboard" && !this.gc.coopMode && !this.gc.fourPlayerMode && (invSlot.slotType == "Chest" || invSlot.slotType == "NPCChest"))
			{
				num = 1;
			}
		}
		else
		{
			if (this.mainGUI.agent.controllerType == "Keyboard")
			{
				this.tooltipCanvas.enabled = true;
			}
			this.tooltipCanvas.enabled = true;
		}
		if (this.mainGUI.agent.controllerType != "Keyboard")
		{
			this.tooltipButtonImageCanvas[num].enabled = false;
			this.tooltipButtonImageCanvas2[num].enabled = false;
			this.tooltipButtonImageCanvas3[num].enabled = true;
			this.tooltipButtonImageCanvas4[num].enabled = false;
		}
		if (agent != null)
		{
			this.tooltipText0[num].text = agent.agentRealName;
			this.tooltipText1[num].text = agent.description;
			this.tooltipText2[num].text = string.Empty;
			this.tooltipButtonImageCanvas3[num].enabled = false;
			this.tooltipButtonImageCanvas4[num].enabled = false;
		}
		else if (objectReal != null)
		{
			this.tooltipText0[num].text = objectReal.objectRealRealName;
			this.tooltipText1[num].text = objectReal.description;
			this.tooltipText2[num].text = string.Empty;
			this.tooltipText3[num].text = string.Empty;
			this.tooltipText4[num].text = string.Empty;
			this.tooltipText5[num].text = string.Empty;
			this.tooltipButtonImageCanvas3[num].enabled = false;
			this.tooltipButtonImageCanvas4[num].enabled = false;
		}
		else if (invSlot != null)
		{
			if (invItem == null)
			{
				this.tooltipText0[num].text = string.Empty;
				this.tooltipText1[num].text = string.Empty;
				this.tooltipText2[num].text = string.Empty;
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
				this.tooltipButtonImageCanvas[num].enabled = false;
				this.tooltipButtonImageCanvas2[num].enabled = false;
				this.tooltipButtonImageCanvas3[num].enabled = false;
				this.tooltipButtonImageCanvas4[num].enabled = false;
				return;
			}
			this.tooltipText0[num].text = invItem.invItemRealName;
			Text text = this.tooltipText0[num];
			text.text += this.AddSyringeText(invItem, true);
			if (invItem.invItemDescription != null)
			{
				this.tooltipText1[num].text = invItem.invItemDescription;
			}
			else
			{
				this.tooltipText1[num].text = "(Description)";
			}
			if (invItem.isWeapon)
			{
				Text text2 = this.tooltipText1[num];
				text2.text += "\n";
				if (invItem.itemType == "WeaponProjectile" && !invItem.noCountText)
				{
					if (invItem.rechargeAmount == 0)
					{
						Text text3 = this.tooltipText1[num];
						string text4 = text3.text;
						text3.text = string.Concat(new object[]
						{
							text4,
							"\n<color=cyan>",
							InvInterface.ammoName,
							":</color> ",
							invItem.invItemCount,
							"/",
							invItem.maxAmmo
						});
					}
					else
					{
						Text text5 = this.tooltipText1[num];
						string text4 = text5.text;
						text5.text = string.Concat(new object[]
						{
							text4,
							"\n<color=cyan>",
							InvInterface.chargeTimeName,
							":</color> ",
							invItem.rechargeAmount,
							" ",
							InvInterface.secondsName
						});
					}
				}
				else if (invItem.itemType == "WeaponMelee")
				{
					Text text6 = this.tooltipText1[num];
					string text4 = text6.text;
					text6.text = string.Concat(new object[]
					{
						text4,
						"\n<color=cyan>",
						InvInterface.durabilityName,
						":</color> ",
						invItem.invItemCount,
						"%"
					});
					Text text7 = this.tooltipText1[num];
					text4 = text7.text;
					text7.text = string.Concat(new object[]
					{
						text4,
						"\n<color=cyan>",
						InvInterface.baseDamageName,
						":</color> ",
						invItem.meleeDamage
					});
				}
				else if (invItem.itemType == "WeaponThrown")
				{
					Text text8 = this.tooltipText1[num];
					string text4 = text8.text;
					text8.text = string.Concat(new object[]
					{
						text4,
						"\n<color=cyan>",
						InvInterface.countName,
						":</color> ",
						invItem.invItemCount
					});
					if (invItem.throwDamage != 0)
					{
						Text text9 = this.tooltipText1[num];
						text4 = text9.text;
						text9.text = string.Concat(new object[]
						{
							text4,
							"\n<color=cyan>",
							InvInterface.baseDamageName,
							":</color> ",
							invItem.throwDamage
						});
					}
					else if (invItem.touchDamage != 0)
					{
						Text text10 = this.tooltipText1[num];
						text4 = text10.text;
						text10.text = string.Concat(new object[]
						{
							text4,
							"\n<color=cyan>",
							InvInterface.baseDamageName,
							":</color> ",
							invItem.touchDamage
						});
					}
					else if (invItem.otherDamage != 0)
					{
						Text text11 = this.tooltipText1[num];
						text4 = text11.text;
						text11.text = string.Concat(new object[]
						{
							text4,
							"\n<color=cyan>",
							InvInterface.baseDamageName,
							":</color> ",
							invItem.otherDamage
						});
					}
				}
				if (invItem.contents.Count > 0)
				{
					if (invItem.invItemName == "WaterPistol")
					{
						Text text12 = this.tooltipText1[num];
						text12.text = text12.text + "\n<color=cyan>" + InvInterface.contentsName + ":</color>";
						int num2 = 0;
						foreach (string text13 in invItem.contents)
						{
							if (num2 > 0)
							{
								Text text14 = this.tooltipText1[num];
								text14.text += ", ";
							}
							else
							{
								Text text15 = this.tooltipText1[num];
								text15.text += " ";
							}
							if (this.gc.syringesIdentified.Contains(invItem.contents[0]) || this.mainGUI.agent.statusEffects.hasTrait("IdentifyScience") || invItem.identifiedContents)
							{
								string name = this.gc.nameDB.GetName(text13, "StatusEffect");
								Text text16 = this.tooltipText0[num];
								text16.text = text16.text + " (" + name + ")";
								Text text17 = this.tooltipText1[num];
								text17.text += name;
							}
							else
							{
								Text text18 = this.tooltipText0[num];
								text18.text += " (????)";
								Text text19 = this.tooltipText1[num];
								text19.text += "????";
							}
							num2++;
						}
					}
					else
					{
						Text text20 = this.tooltipText1[num];
						text20.text = text20.text + "\n<color=cyan>" + InvInterface.addOnsName + ":</color>";
						int num3 = 0;
						foreach (string text21 in invItem.contents)
						{
							if (num3 > 0)
							{
								Text text22 = this.tooltipText1[num];
								text22.text += ", ";
							}
							else
							{
								Text text23 = this.tooltipText1[num];
								text23.text += " ";
							}
							Text text24 = this.tooltipText1[num];
							text24.text += this.gc.nameDB.GetName(text21, "Item");
							num3++;
						}
					}
				}
				if (invItem.invItemCount > 0)
				{
					if (invSlot.slotType == "Player" || invSlot.slotType == "Toolbar")
					{
						if (!invItem.equipped)
						{
							if (this.mainGUI.agent.controllerType == "Keyboard")
							{
								this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipEquipKey", "Interface");
								if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
								{
									this.tooltipText3[num].text = this.assignToToolbar;
								}
								this.tooltipText4[num].text = this.dropItem;
								if (invItem.CanSplitStack())
								{
									this.tooltipText5[num].text = this.dropSplitItem;
								}
								else
								{
									this.tooltipText5[num].text = string.Empty;
								}
							}
							else
							{
								this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipEquipJoy", "Interface");
								if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
								{
									this.tooltipText3[num].text = this.assignToToolbar;
								}
								this.tooltipText4[num].text = this.dropItem;
								this.tooltipButtonImageCanvas[num].enabled = true;
								if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
								{
									this.tooltipButtonImageCanvas2[num].enabled = true;
								}
								this.tooltipButtonImageCanvas3[num].enabled = true;
								if (invItem.CanSplitStack())
								{
									this.tooltipText4[num].text = this.dropSplitItem;
									this.tooltipButtonImageCanvas4[num].enabled = true;
								}
							}
						}
						else if (this.mainGUI.agent.controllerType == "Keyboard")
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipUnEquipKey", "Interface");
							if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
							{
								this.tooltipText3[num].text = this.assignToToolbar;
							}
							this.tooltipText4[num].text = this.dropItem;
							if (invItem.CanSplitStack())
							{
								this.tooltipText5[num].text = this.dropSplitItem;
							}
							else
							{
								this.tooltipText5[num].text = string.Empty;
							}
						}
						else
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipUnEquipJoy", "Interface");
							if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
							{
								this.tooltipText3[num].text = this.assignToToolbar;
							}
							this.tooltipText4[num].text = this.dropItem;
							this.tooltipButtonImageCanvas[num].enabled = true;
							if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
							{
								this.tooltipButtonImageCanvas2[num].enabled = true;
							}
							this.tooltipButtonImageCanvas3[num].enabled = true;
							if (invItem.CanSplitStack())
							{
								this.tooltipText4[num].text = this.dropSplitItem;
								this.tooltipButtonImageCanvas4[num].enabled = true;
							}
						}
					}
					else
					{
						this.tooltipText2[num].text = string.Empty;
						this.tooltipText3[num].text = string.Empty;
						this.tooltipText4[num].text = this.dropItem;
						if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
						{
							this.tooltipText5[num].text = this.dropSplitItem;
						}
						else
						{
							this.tooltipText5[num].text = string.Empty;
						}
					}
				}
				else if (invItem.itemType == "WeaponProjectile")
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipWeaponNoAmmo", "Interface");
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = this.dropItem;
					if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
					{
						this.tooltipText5[num].text = this.dropSplitItem;
					}
					else
					{
						this.tooltipText5[num].text = string.Empty;
					}
					this.tooltipButtonImageCanvas2[num].enabled = false;
				}
				else if (invItem.itemType == "WeaponMelee")
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipWeaponRepairs", "Interface");
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = this.dropItem;
					if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
					{
						this.tooltipText5[num].text = this.dropSplitItem;
					}
					else
					{
						this.tooltipText5[num].text = string.Empty;
					}
					this.tooltipButtonImageCanvas2[num].enabled = false;
				}
			}
			else if (invItem.isArmor || invItem.isArmorHead)
			{
				if (invItem.contents.Count > 0)
				{
					Text text25 = this.tooltipText1[num];
					text25.text = text25.text + "\n\n<color=cyan>" + InvInterface.bonusesName + ":</color>";
				}
				int num4 = 0;
				foreach (string text26 in invItem.contents)
				{
					if (num4 > 0)
					{
						Text text27 = this.tooltipText1[num];
						text27.text += ", ";
					}
					else
					{
						Text text28 = this.tooltipText1[num];
						text28.text += " ";
					}
					Text text29 = this.tooltipText1[num];
					text29.text += this.gc.nameDB.GetName(text26, "StatusEffect");
					num4++;
				}
				if (invItem.invItemCount > 0)
				{
					if (invSlot.slotType == "Player" || invSlot.slotType == "Toolbar")
					{
						if (!invItem.equipped)
						{
							if (this.mainGUI.agent.controllerType == "Keyboard")
							{
								this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipEquipKey", "Interface");
								if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
								{
									this.tooltipText3[num].text = this.assignToToolbar;
								}
								this.tooltipText4[num].text = this.dropItem;
								if (invItem.CanSplitStack())
								{
									this.tooltipText5[num].text = this.dropSplitItem;
								}
								else
								{
									this.tooltipText5[num].text = string.Empty;
								}
							}
							else
							{
								this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipEquipJoy", "Interface");
								if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
								{
									this.tooltipText3[num].text = this.assignToToolbar;
								}
								this.tooltipText4[num].text = this.dropItem;
								this.tooltipButtonImageCanvas[num].enabled = true;
								if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
								{
									this.tooltipButtonImageCanvas2[num].enabled = true;
								}
								this.tooltipButtonImageCanvas3[num].enabled = true;
								if (invItem.CanSplitStack())
								{
									this.tooltipText4[num].text = this.dropSplitItem;
									this.tooltipButtonImageCanvas4[num].enabled = true;
								}
							}
						}
						else if (this.mainGUI.agent.controllerType == "Keyboard")
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipUnEquipKey", "Interface");
							if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
							{
								this.tooltipText3[num].text = this.assignToToolbar;
							}
							this.tooltipText4[num].text = this.dropItem;
							if (invItem.CanSplitStack())
							{
								this.tooltipText5[num].text = this.dropSplitItem;
							}
							else
							{
								this.tooltipText5[num].text = string.Empty;
							}
						}
						else
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipUnEquipJoy", "Interface");
							if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
							{
								this.tooltipText3[num].text = this.assignToToolbar;
							}
							this.tooltipText4[num].text = this.dropItem;
							this.tooltipButtonImageCanvas[num].enabled = true;
							if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
							{
								this.tooltipButtonImageCanvas2[num].enabled = true;
							}
							this.tooltipButtonImageCanvas3[num].enabled = true;
							if (invItem.CanSplitStack())
							{
								this.tooltipText4[num].text = this.dropSplitItem;
								this.tooltipButtonImageCanvas4[num].enabled = true;
							}
						}
					}
					else
					{
						this.tooltipText2[num].text = string.Empty;
						this.tooltipText3[num].text = string.Empty;
						this.tooltipText4[num].text = this.dropItem;
						if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
						{
							this.tooltipText5[num].text = this.dropSplitItem;
						}
						else
						{
							this.tooltipText5[num].text = string.Empty;
						}
					}
				}
				else
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipItemRepairs", "Interface");
					this.tooltipText3[num].text = string.Empty;
					this.tooltipButtonImageCanvas2[num].enabled = false;
				}
			}
			else if (invItem.itemType == "Consumable" || invItem.Categories.Contains("Usable") || invItem.itemType == "Food")
			{
				if (invItem.itemType == "Consumable" || invItem.itemType == "Food")
				{
					Text text30 = this.tooltipText1[num];
					text30.text += "\n";
					int num5 = invItem.itemFunctions.DetermineHealthChange(invItem, this.mainGUI.agent);
					if (num5 != 0 || (invItem.statusEffect != string.Empty && invItem.statusEffect != null) || invItem.invItemName == "Syringe" || invItem.invItemName == "Cocktail")
					{
						Text text31 = this.tooltipText1[num];
						text31.text = text31.text + "\n<color=cyan>" + InvInterface.bonusesName + ":</color>";
					}
					string text32 = this.AddSyringeText(invItem, false);
					if (text32 != string.Empty)
					{
						Text text33 = this.tooltipText1[num];
						text33.text = text33.text + " " + text32;
					}
					if (num5 > 0)
					{
						Text text34 = this.tooltipText1[num];
						string text4 = text34.text;
						text34.text = string.Concat(new object[]
						{
							text4,
							" +",
							num5,
							" ",
							this.gc.nameDB.GetName("Health", "Interface")
						});
					}
					else if (num5 < 0)
					{
						Text text35 = this.tooltipText1[num];
						string text4 = text35.text;
						text35.text = string.Concat(new object[]
						{
							text4,
							" -",
							num5,
							" ",
							this.gc.nameDB.GetName("Health", "Interface")
						});
					}
					if (invItem.statusEffect != string.Empty && invItem.statusEffect != null)
					{
						Text text36 = this.tooltipText1[num];
						text36.text = text36.text + " " + this.gc.nameDB.GetName(invItem.statusEffect, "StatusEffect");
					}
					if (invItem.statusEffect != null && invItem.statusEffect != string.Empty)
					{
						int statusEffectTime = this.mainGUI.agent.statusEffects.GetStatusEffectTime(invItem.statusEffect);
						if (statusEffectTime == 9999)
						{
							Text text37 = this.tooltipText1[num];
							string text4 = text37.text;
							text37.text = string.Concat(new string[]
							{
								text4,
								"\n<color=cyan>",
								InvInterface.timeName,
								":</color> ",
								InvInterface.infiniteName
							});
						}
						else
						{
							Text text38 = this.tooltipText1[num];
							string text4 = text38.text;
							text38.text = string.Concat(new object[]
							{
								text4,
								"\n<color=cyan>",
								InvInterface.timeName,
								":</color> ",
								statusEffectTime,
								" ",
								InvInterface.secondsName
							});
						}
					}
					else if (invItem.invItemName == "Syringe" || invItem.invItemName == "Cocktail")
					{
						int num6 = this.AddSyringeTime(invItem);
						if (num6 == 9999)
						{
							Text text39 = this.tooltipText1[num];
							string text4 = text39.text;
							text39.text = string.Concat(new string[]
							{
								text4,
								"\n<color=cyan>",
								InvInterface.timeName,
								":</color> ",
								InvInterface.infiniteName
							});
						}
						else if (num6 != 0)
						{
							Text text40 = this.tooltipText1[num];
							string text4 = text40.text;
							text40.text = string.Concat(new object[]
							{
								text4,
								"\n<color=cyan>",
								InvInterface.timeName,
								":</color> ",
								num6,
								" ",
								InvInterface.secondsName
							});
						}
					}
				}
				if (invSlot.slotType == "Player" || invSlot.slotType == "Toolbar")
				{
					if (this.mainGUI.agent.controllerType == "Keyboard")
					{
						this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipUseKey", "Interface");
						if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
						{
							this.tooltipText3[num].text = this.assignToToolbar;
						}
						this.tooltipText4[num].text = this.dropItem;
						if (invItem.CanSplitStack())
						{
							this.tooltipText5[num].text = this.dropSplitItem;
						}
						else
						{
							this.tooltipText5[num].text = string.Empty;
						}
					}
					else
					{
						this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipUseJoy", "Interface");
						if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
						{
							this.tooltipText3[num].text = this.assignToToolbar;
						}
						this.tooltipText4[num].text = this.dropItem;
						this.tooltipButtonImageCanvas[num].enabled = true;
						if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
						{
							this.tooltipButtonImageCanvas2[num].enabled = true;
						}
						this.tooltipButtonImageCanvas3[num].enabled = true;
						if (invItem.CanSplitStack())
						{
							this.tooltipText4[num].text = this.dropSplitItem;
							this.tooltipButtonImageCanvas4[num].enabled = true;
						}
					}
				}
				else
				{
					this.tooltipText2[num].text = string.Empty;
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = this.dropItem;
					if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
					{
						this.tooltipText5[num].text = this.dropSplitItem;
					}
					else
					{
						this.tooltipText5[num].text = string.Empty;
					}
				}
			}
			else if (invItem.itemType == "Combine")
			{
				if (invSlot.slotType == "Player" || invSlot.slotType == "Toolbar")
				{
					if (this.mainGUI.agent.controllerType == "Keyboard")
					{
						this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipCombineKey", "Interface");
						this.tooltipText3[num].text = string.Empty;
						this.tooltipText4[num].text = this.dropItem;
						if (invItem.CanSplitStack())
						{
							this.tooltipText5[num].text = this.dropSplitItem;
						}
						else
						{
							this.tooltipText5[num].text = string.Empty;
						}
					}
					else
					{
						this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipCombineJoy", "Interface");
						this.tooltipText3[num].text = string.Empty;
						this.tooltipText4[num].text = this.dropItem;
						this.tooltipButtonImageCanvas[num].enabled = true;
						this.tooltipButtonImageCanvas2[num].enabled = false;
						this.tooltipButtonImageCanvas3[num].enabled = true;
						if (invItem.CanSplitStack())
						{
							this.tooltipText4[num].text = this.dropSplitItem;
							this.tooltipButtonImageCanvas4[num].enabled = true;
						}
					}
				}
				else
				{
					this.tooltipText2[num].text = string.Empty;
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = this.dropItem;
					if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
					{
						this.tooltipText5[num].text = this.dropSplitItem;
					}
					else
					{
						this.tooltipText5[num].text = string.Empty;
					}
				}
			}
			else
			{
				this.tooltipText2[num].text = string.Empty;
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = this.dropItem;
				if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
				{
					this.tooltipText5[num].text = this.dropSplitItem;
				}
				else
				{
					this.tooltipText5[num].text = string.Empty;
				}
			}
			if (invSlot.slotType == "Chest")
			{
				if (this.mainGUI.agent.controllerType == "Keyboard")
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipTakeKey", "Interface");
				}
				else
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipTakeJoy", "Interface");
					this.tooltipButtonImageCanvas[num].enabled = true;
					this.tooltipButtonImageCanvas2[num].enabled = false;
					this.tooltipButtonImageCanvas3[num].enabled = false;
					this.tooltipButtonImageCanvas4[num].enabled = false;
				}
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
			}
			else if (invSlot.slotType == "NPCChest")
			{
				bool flag = true;
				if (invSlot.item != null && (invSlot.item.questItem || invSlot.item.invItemName == "Money" || invSlot.item.itemValue == 0))
				{
					flag = false;
				}
				if (flag)
				{
					bool flag2 = false;
					if (this.mainGUI.agent.interactionHelper.interactionObjectReal != null && this.mainGUI.agent.interactionHelper.interactionObjectReal.objectName == "ATMMachine")
					{
						ATMMachine component = this.mainGUI.agent.interactionHelper.interactionObjectReal.GetComponent<ATMMachine>();
						if (component.destroyingItem)
						{
							flag2 = true;
						}
					}
					if (this.mainGUI.agent.controllerType == "Keyboard")
					{
						if (flag2)
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("ClickToDestroy", "Interface");
						}
						else
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipBuyKey", "Interface");
						}
					}
					else
					{
						if (flag2)
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("Destroy", "Interface");
						}
						else
						{
							this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipBuyJoy", "Interface");
						}
						this.tooltipButtonImageCanvas[num].enabled = true;
						this.tooltipButtonImageCanvas2[num].enabled = false;
						this.tooltipButtonImageCanvas3[num].enabled = false;
						this.tooltipButtonImageCanvas4[num].enabled = false;
					}
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = string.Empty;
					this.tooltipText5[num].text = string.Empty;
				}
				else
				{
					if (this.mainGUI.agent.controllerType != "Keyboard")
					{
						this.tooltipButtonImageCanvas[num].enabled = false;
						this.tooltipButtonImageCanvas2[num].enabled = false;
						this.tooltipButtonImageCanvas3[num].enabled = false;
						this.tooltipButtonImageCanvas4[num].enabled = false;
					}
					this.tooltipText2[num].text = string.Empty;
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = string.Empty;
					this.tooltipText5[num].text = string.Empty;
				}
			}
			else if (invSlot.slotType == "UseOn" && invSlot.myImage.sprite == invSlot.invBoxCanUse)
			{
				if (this.mainGUI.agent.controllerType == "Keyboard")
				{
					this.tooltipText2[num].text = this.clickTo + " " + this.gc.nameDB.GetName(this.useOnType, "Interface");
				}
				else
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName(this.useOnType, "Interface");
					this.tooltipButtonImageCanvas[num].enabled = true;
					this.tooltipButtonImageCanvas2[num].enabled = false;
					this.tooltipButtonImageCanvas3[num].enabled = true;
					if (invItem.CanSplitStack())
					{
						this.tooltipText4[num].text = this.dropSplitItem;
						this.tooltipButtonImageCanvas4[num].enabled = true;
					}
				}
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = this.dropItem;
				if (this.mainGUI.agent.controllerType == "Keyboard" && invItem.CanSplitStack())
				{
					this.tooltipText5[num].text = this.dropSplitItem;
				}
				else
				{
					this.tooltipText5[num].text = string.Empty;
				}
			}
			else if (invSlot.slotType == "UseOn")
			{
				if (this.mainGUI.agent.controllerType == "Keyboard")
				{
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = this.dropItem;
					if (invItem.CanSplitStack())
					{
						this.tooltipText5[num].text = this.dropSplitItem;
					}
					else
					{
						this.tooltipText5[num].text = string.Empty;
					}
					this.tooltipButtonImageCanvas[num].enabled = false;
					this.tooltipButtonImageCanvas2[num].enabled = false;
					this.tooltipButtonImageCanvas3[num].enabled = false;
					this.tooltipButtonImageCanvas4[num].enabled = false;
				}
				else
				{
					this.tooltipText3[num].text = string.Empty;
					this.tooltipText4[num].text = this.dropItem;
					this.tooltipButtonImageCanvas[num].enabled = false;
					this.tooltipButtonImageCanvas2[num].enabled = false;
					this.tooltipButtonImageCanvas3[num].enabled = true;
					if (invItem.CanSplitStack())
					{
						this.tooltipText4[num].text = this.dropSplitItem;
						this.tooltipButtonImageCanvas4[num].enabled = true;
					}
				}
			}
			if (invItem.CantDrop(this.mainGUI.agent))
			{
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
				this.tooltipButtonImageCanvas3[num].enabled = false;
				this.tooltipButtonImageCanvas4[num].enabled = false;
			}
			if (this.mainGUI.agent.controllerType == "Keyboard" && this.mainGUI.targetItem != null)
			{
				if (this.cursorHighlight)
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipCombineKey2", "Interface");
				}
				else
				{
					this.tooltipText2[num].text = string.Empty;
				}
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
			}
			else if (this.mainGUI.agent.controllerType != "Keyboard" && this.draggedInvItem != null)
			{
				if (this.draggedItemImage.sprite == this.targetHighlightSprite)
				{
					this.tooltipText2[num].text = this.gc.nameDB.GetName("TooltipCombineJoy", "Interface");
					this.tooltipButtonImageCanvas[num].enabled = true;
					this.tooltipButtonImageCanvas2[num].enabled = false;
					this.tooltipButtonImageCanvas3[num].enabled = false;
					this.tooltipButtonImageCanvas4[num].enabled = false;
				}
				else
				{
					this.tooltipText2[num].text = string.Empty;
					this.tooltipButtonImageCanvas[num].enabled = false;
					this.tooltipButtonImageCanvas2[num].enabled = false;
					this.tooltipButtonImageCanvas3[num].enabled = false;
					this.tooltipButtonImageCanvas4[num].enabled = false;
				}
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
			}
			if (this.gc.mainGUI.openedQuestSheet)
			{
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
				this.tooltipButtonImageCanvas3[num].enabled = false;
				this.tooltipButtonImageCanvas4[num].enabled = false;
			}
			else if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI2.openedQuestSheet)
				{
					this.tooltipText4[num].text = string.Empty;
					this.tooltipText5[num].text = string.Empty;
					this.tooltipButtonImageCanvas3[num].enabled = false;
					this.tooltipButtonImageCanvas4[num].enabled = false;
				}
				else if (this.gc.fourPlayerMode)
				{
					if (this.gc.mainGUI3.openedQuestSheet)
					{
						this.tooltipText4[num].text = string.Empty;
						this.tooltipText5[num].text = string.Empty;
						this.tooltipButtonImageCanvas3[num].enabled = false;
						this.tooltipButtonImageCanvas4[num].enabled = false;
					}
					else if (this.gc.mainGUI4.openedQuestSheet)
					{
						this.tooltipText4[num].text = string.Empty;
						this.tooltipText5[num].text = string.Empty;
						this.tooltipButtonImageCanvas3[num].enabled = false;
						this.tooltipButtonImageCanvas4[num].enabled = false;
					}
				}
			}
			if (this.gc.playerControl.cantPressGameplayButtonsP[this.mainGUI.agent.isPlayer - 1] == 1 || this.gc.playerControl.cantPressGameplayButtonsPB[this.mainGUI.agent.isPlayer - 1] == 1)
			{
				this.tooltipText2[num].text = string.Empty;
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
				this.tooltipButtonImageCanvas[num].enabled = false;
				this.tooltipButtonImageCanvas2[num].enabled = false;
				this.tooltipButtonImageCanvas3[num].enabled = false;
				this.tooltipButtonImageCanvas4[num].enabled = false;
			}
		}
		else
		{
			if (buttonName == null)
			{
				this.tooltipText0[num].text = string.Empty;
				this.tooltipText1[num].text = string.Empty;
				this.tooltipText2[num].text = string.Empty;
				this.tooltipText3[num].text = string.Empty;
				this.tooltipText4[num].text = string.Empty;
				this.tooltipText5[num].text = string.Empty;
				this.tooltipButtonImageCanvas[num].enabled = false;
				this.tooltipButtonImageCanvas2[num].enabled = false;
				this.tooltipButtonImageCanvas3[num].enabled = false;
				this.tooltipButtonImageCanvas4[num].enabled = false;
				return;
			}
			if (buttonName != null)
			{
				if (!(buttonName == "ObjectButton1"))
				{
					if (!(buttonName == "ObjectButton2"))
					{
						if (!(buttonName == "ObjectButton3"))
						{
							if (buttonName == "ObjectButton4")
							{
								this.worldSpaceGUI.EnteredButton(4);
							}
						}
						else
						{
							this.worldSpaceGUI.EnteredButton(3);
						}
					}
					else
					{
						this.worldSpaceGUI.EnteredButton(2);
					}
				}
				else
				{
					this.worldSpaceGUI.EnteredButton(1);
				}
			}
		}
	}

	public void HideTooltip()
	{
		if (this.mainGUI == null)
		{
			return;
		}
		if (this.mainGUI.openedQuestSheet || this.mainGUI.agent.controllerType == "Keyboard")
		{
			this.tooltipCanvas.enabled = false;
			if (this.tooltipWorldSpace != null)
			{
				this.tooltipWorldSpace.SetActive(false);
			}
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.mainGUI2.openedQuestSheet)
			{
				this.tooltipCanvas.enabled = false;
				this.tooltipWorldSpace.SetActive(false);
			}
			else if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3.openedQuestSheet)
				{
					this.tooltipCanvas.enabled = false;
					this.tooltipWorldSpace.SetActive(false);
				}
				else if (this.gc.mainGUI4.openedQuestSheet)
				{
					this.tooltipCanvas.enabled = false;
					this.tooltipWorldSpace.SetActive(false);
				}
			}
		}
	}

	public void ShowDraggedItem(InvItem item)
	{
		if (!this.mainGUI.agent.inventory.HasItem(item.invItemName))
		{
			return;
		}
		this.draggedItem.SetActive(true);
		this.invBackground.SetActive(true);
		if (this.mainGUI.agent.controllerType == "Keyboard")
		{
			this.draggedItemImage.sprite = item.itemIcon;
		}
		else
		{
			this.draggedItemImage.sprite = this.gr.gamepadCursors[0];
		}
		this.draggedInvItem = item;
		if (this.worldSpaceGUI.openedObjectButtons)
		{
			if (this.mainGUI.agent.interactionHelper.interactionObjectReal != null)
			{
				this.mainGUI.agent.interactionHelper.interactionObjectReal.StopInteraction();
			}
			else if (this.mainGUI.agent.interactionHelper.interactionAgent != null)
			{
				this.mainGUI.agent.interactionHelper.interactionAgent.StopInteraction();
			}
		}
		if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus)
		{
			this.gc.mainTimeScale = 0.2f;
		}
	}

	public void PutDraggedItemBack()
	{
		if (this.mainGUI.agent.controllerType == "Keyboard")
		{
			if (this.draggedInvItem != null)
			{
				if (!this.database.AddItemAtEmptySlot(this.draggedInvItem, false, true))
				{
					this.database.DropItem(this.draggedInvItem);
					this.HideDraggedItem();
				}
				else
				{
					this.HideDraggedItem();
				}
				this.justPressedAttackOnInterface = true;
				this.HideCursorText();
			}
		}
		else
		{
			this.HideDraggedItem();
		}
	}

	public void HideDraggedItem()
	{
		this.draggedItem.SetActive(false);
		this.invBackground.SetActive(false);
		this.draggedInvItem = null;
		this.ShowCursorText(string.Empty);
		if (this.mainGUI.CanSpeedUp())
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
	}

	public void HideThrownItem()
	{
		this.thrownItem = null;
		if (this.mainGUI.CanSpeedUp())
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
	}

	public void ShowOrHideTarget(InvItem item)
	{
		if (this.mainGUI.targetItem == item)
		{
			this.mainGUI.invInterface.HideTarget();
			if (item.itemType != "Combine")
			{
				this.gc.audioHandler.Play(this.mainGUI.agent, "BeginCombine");
			}
		}
		else
		{
			item.invInterface.ShowTarget(item);
		}
	}

	public void ShowTarget(InvItem item)
	{
		this.showingTarget = true;
		if (item.itemType == "Combine")
		{
			this.cursorTextString3.text = this.gc.nameDB.GetName("Combine", "Interface");
			if (!this.mainGUI.openedInventory)
			{
				this.mainGUI.dontHideTarget = true;
				this.mainGUI.ShowInventory();
				this.mainGUI.dontHideTarget = false;
			}
		}
		else
		{
			this.gc.audioHandler.Play(this.mainGUI.agent, "BeginCombine");
			this.mainGUI.HideEverything();
			this.mainGUI.agent.worldSpaceGUI.HideEverything();
			this.cursorTextString3.text = this.gc.nameDB.GetName("Verb" + item.invItemName, "Interface");
		}
		this.HideThrownItem();
		this.cursorTextCanvas3.enabled = true;
		this.mainGUI.showingTarget = true;
		this.mainGUI.agent.target.tr.position = new Vector3(this.mainGUI.agent.tr.position.x, this.mainGUI.agent.tr.position.y, this.mainGUI.agent.target.tr.position.z);
		this.mainGUI.agent.target.tr.rotation = Quaternion.Euler(0f, 0f, this.mainGUI.agent.tr.eulerAngles.z - 90f);
		this.mainGUI.agent.target.movement.MoveForwardTransform(2f);
		this.mainGUI.targetItem = item;
		this.mainGUI.agent.target.targetType = "Item";
		if (this.mainGUI.agent.worldSpaceGUI.intObject != null)
		{
			PlayfieldObject component = this.mainGUI.agent.worldSpaceGUI.intObject.GetComponent<PlayfieldObject>();
			if (!(component.interactingAgent != this.mainGUI.agent) || !(component.interactingAgent != null))
			{
				component.StopInteraction();
			}
		}
		this.targetingCoroutine = base.StartCoroutine(this.ShowTargetCoroutine());
		if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus)
		{
			this.gc.mainTimeScale = 0.2f;
		}
	}

	public void ShowTarget(PlayfieldObject myObject, string myTargetType)
	{
		this.showingTarget = true;
		this.cursorTextCanvas3.enabled = true;
		this.mainGUI.showingTarget = true;
		this.mainGUI.agent.target.tr.position = new Vector3(this.mainGUI.agent.tr.position.x, this.mainGUI.agent.tr.position.y, this.mainGUI.agent.target.tr.position.z);
		this.mainGUI.agent.target.tr.rotation = Quaternion.Euler(0f, 0f, this.mainGUI.agent.tr.eulerAngles.z - 90f);
		this.mainGUI.agent.target.movement.MoveForwardTransform(2f);
		this.mainGUI.targetObject = myObject;
		this.mainGUI.agent.target.targetType = myTargetType;
		this.cursorTextString3.text = this.gc.nameDB.GetName(myTargetType, "Interface");
		this.mainGUI.HideEverything();
		if (this.mainGUI.agent.worldSpaceGUI.intObject != null)
		{
			this.mainGUI.agent.worldSpaceGUI.intObject.GetComponent<PlayfieldObject>().StopInteraction();
		}
		this.mainGUI.agent.worldSpaceGUI.HideEverything();
		this.targetingCoroutine = base.StartCoroutine(this.ShowTargetCoroutine());
		if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode && this.gc.sessionDataBig.slowMotionMenus)
		{
			this.gc.mainTimeScale = 0.2f;
		}
	}

	private IEnumerator ShowTargetCoroutine()
	{
		while (this.showingTarget)
		{
			this.ShowTarget2();
			yield return new WaitForSeconds(0.5f);
		}
		yield break;
	}

	public void ShowTarget2()
	{
		if (this.mainGUI.targetItem != null)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if (objectReal.objectSprite != null)
				{
					objectReal.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
					if (this.mainGUI.targetItem.TargetObject(objectReal, string.Empty))
					{
						objectReal.objectSprite.SetHighlight("Target", this.mainGUI.agent);
					}
				}
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent = this.gc.agentList[j];
				if (agent.objectSprite != null)
				{
					agent.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
					if (this.mainGUI.targetItem.TargetObject(agent, string.Empty))
					{
						agent.objectSprite.SetHighlight("Target", this.mainGUI.agent);
					}
				}
			}
			if (this.mainGUI.agent.hasRogueVision)
			{
				this.mainGUI.agent.brainUpdate.RogueVisionChecks();
			}
		}
		else if (this.mainGUI.targetObject != null)
		{
			for (int k = 0; k < this.gc.itemList.Count; k++)
			{
				Item item = this.gc.itemList[k];
				if (this.mainGUI.targetObject.TargetObject(item, string.Empty))
				{
					try
					{
						item.objectSprite.SetHighlight("Target", this.mainGUI.agent);
					}
					catch
					{
					}
				}
			}
			if (this.mainGUI.agent.target.targetType == "LockpickDoor")
			{
				for (int l = 0; l < this.gc.objectRealList.Count; l++)
				{
					ObjectReal objectReal2 = this.gc.objectRealList[l];
					if (objectReal2.objectName == "Door")
					{
						Door door = (Door)objectReal2;
						if (door.locked)
						{
							objectReal2.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
							if (this.mainGUI.targetObject.TargetObject(objectReal2, string.Empty))
							{
								objectReal2.objectSprite.SetHighlight("Target", this.mainGUI.agent);
							}
						}
					}
					if (objectReal2.objectName == "Window")
					{
						objectReal2.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
						if (this.mainGUI.targetObject.TargetObject(objectReal2, string.Empty))
						{
							objectReal2.objectSprite.SetHighlight("Target", this.mainGUI.agent);
						}
					}
				}
			}
			else if (this.mainGUI.agent.target.targetType == "HackSomething")
			{
				for (int m = 0; m < this.gc.objectRealList.Count; m++)
				{
					ObjectReal objectReal3 = this.gc.objectRealList[m];
					if (objectReal3.hackable && objectReal3.functional)
					{
						objectReal3.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
						if (this.mainGUI.targetObject.TargetObject(objectReal3, string.Empty))
						{
							objectReal3.objectSprite.SetHighlight("Target", this.mainGUI.agent);
						}
					}
				}
				for (int n = 0; n < this.gc.agentList.Count; n++)
				{
					Agent agent2 = this.gc.agentList[n];
					if (((agent2.hackable && agent2.isPlayer == 0) || agent2.slaveOwners.Count > 0) && !agent2.dead)
					{
						agent2.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
						if (this.mainGUI.targetObject.TargetObject(agent2, string.Empty))
						{
							agent2.objectSprite.SetHighlight("Target", this.mainGUI.agent);
						}
					}
				}
			}
		}
	}

	public void HideTarget()
	{
		if (!this.showingTarget)
		{
			return;
		}
		this.showingTarget = false;
		this.cursorTextCanvas3.enabled = false;
		this.cursorTextBackgroundCanvas2.enabled = false;
		this.mainGUI.showingTarget = false;
		this.mainGUI.targetItem = null;
		if (this.mainGUI.targetObject != null)
		{
			this.mainGUI.targetObject.commander = null;
		}
		this.mainGUI.targetObject = null;
		this.cursorHighlight = false;
		this.cursorHighlightTargetAnywhere = false;
		if (this.targetingCoroutine != null)
		{
			base.StopCoroutine(this.targetingCoroutine);
			this.targetingCoroutine = null;
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (!agent.objectAgent)
			{
				try
				{
					if (agent.objectSprite.bigHighlight[this.mainGUI.agent.isPlayer - 1] != "BigHighlightOff")
					{
						agent.objectSprite.mustRefreshColor = true;
						agent.objectSprite.SetHighlight("BigHighlightOff", this.mainGUI.agent);
						agent.objectSprite.mustRefreshColor = false;
					}
					agent.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
				}
				catch
				{
					Debug.LogError("Error Untargeting Agent: " + agent);
					try
					{
						agent.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
					}
					catch
					{
					}
				}
			}
		}
		for (int j = 0; j < this.gc.objectRealList.Count; j++)
		{
			ObjectReal objectReal = this.gc.objectRealList[j];
			if (objectReal.objectSprite != null)
			{
				try
				{
					if (objectReal.objectSprite.bigHighlight[this.mainGUI.agent.isPlayer - 1] != "BigHighlightOff")
					{
						objectReal.objectSprite.mustRefreshColor = true;
						objectReal.objectSprite.SetHighlight("BigHighlightOff", this.mainGUI.agent);
						objectReal.objectSprite.mustRefreshColor = false;
					}
					objectReal.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
				}
				catch
				{
					Debug.LogError("Error Untargeting ObjectReal: " + objectReal);
					try
					{
						objectReal.objectSprite.useWithItem2[this.mainGUI.agent.isPlayer - 1] = false;
					}
					catch
					{
					}
				}
			}
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				Agent agent2 = this.gc.playerAgentList[k];
				if (agent2 != this.mainGUI.agent && agent2.mainGUI.showingTarget)
				{
					agent2.mainGUI.invInterface.ShowTarget2();
				}
			}
		}
		this.justPressedAttackOnInterface = true;
		if (this.mainGUI.CanSpeedUp())
		{
			this.gc.mainTimeScale = this.gc.selectedTimeScale;
		}
	}

	public void TargetAnywhere(Vector2 myPos, bool pressedButton)
	{
		this.cursorHighlightTargetObjects = true;
		if (this.mainGUI.targetObject != null)
		{
			if (this.mainGUI.agent.target.targetType == "CauseRuckus")
			{
				this.cursorHighlightTargetObjects = false;
				if (this.gc.tileInfo.SafeToWalk((Agent)this.mainGUI.targetObject, myPos))
				{
					this.cursorHighlight = true;
					this.cursorHighlightTargetAnywhere = true;
					this.mainGUI.agent.targetImage.tr.localScale = Vector3.one;
					if (pressedButton)
					{
						Agent agent = (Agent)this.mainGUI.targetObject;
						agent.agentInteractions.CauseRuckus(agent, this.mainGUI.agent, myPos);
						this.gc.audioHandler.Play(agent, "AgentOK");
						this.HideTarget();
					}
				}
				else
				{
					this.cursorHighlight = false;
					this.cursorHighlightTargetAnywhere = false;
				}
			}
			else if (this.mainGUI.agent.target.targetType == "GoHere" || this.mainGUI.agent.target.targetType == "AllGoHere")
			{
				this.cursorHighlightTargetObjects = false;
				if (this.gc.tileInfo.PossibleToWalk((Agent)this.mainGUI.targetObject, myPos))
				{
					this.cursorHighlight = true;
					this.cursorHighlightTargetAnywhere = true;
					this.mainGUI.agent.targetImage.tr.localScale = Vector3.one;
					if (pressedButton)
					{
						bool flag = false;
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent2 = this.gc.agentList[i];
							bool flag2 = false;
							if (this.mainGUI.agent.target.targetType == "AllGoHere")
							{
								if (((agent2.employer != null && agent2.employer == this.mainGUI.agent) || (agent2.commander != null && agent2.commander == this.mainGUI.agent)) && agent2.CanCommandStandGuard(agent2, this.mainGUI.agent) && this.mainGUI.agent.CanUnderstandEachOther(agent2, true, false))
								{
									flag2 = true;
								}
							}
							else if (agent2 == this.mainGUI.targetObject)
							{
								flag2 = true;
							}
							if (flag2)
							{
								agent2.agentInteractions.GoHere(agent2, this.mainGUI.agent, myPos);
								if (agent2 == this.mainGUI.targetObject)
								{
									this.gc.audioHandler.Play(agent2, "AgentOK");
								}
								flag = true;
							}
						}
						if (flag)
						{
							this.HideTarget();
						}
					}
				}
				else
				{
					this.cursorHighlight = false;
					this.cursorHighlightTargetAnywhere = false;
				}
			}
			else if (this.mainGUI.agent.target.targetType == "StandGuard")
			{
				this.cursorHighlightTargetObjects = false;
				if (this.gc.tileInfo.PossibleToWalk((Agent)this.mainGUI.targetObject, myPos))
				{
					this.cursorHighlight = true;
					this.cursorHighlightTargetAnywhere = true;
					this.mainGUI.agent.targetImage.tr.localScale = Vector3.one;
					if (pressedButton)
					{
						Agent agent3 = (Agent)this.mainGUI.targetObject;
						agent3.agentInteractions.GoHere(agent3, this.mainGUI.agent, myPos);
						this.gc.audioHandler.Play(agent3, "AgentOK");
						this.HideTarget();
					}
				}
				else
				{
					this.cursorHighlight = false;
					this.cursorHighlightTargetAnywhere = false;
				}
			}
		}
	}

	public void ShowItemButtons(InvItem myItem)
	{
		for (int i = 0; i < this.database.InvItemList.Count; i++)
		{
			if (myItem == this.database.InvItemList[i])
			{
				this.ShowItemButtons(i, myItem.slotNum);
				break;
			}
		}
	}

	public void ShowItemButtons(int slotNum)
	{
		this.ShowItemButtons(slotNum, slotNum);
	}

	public void ShowItemButtons(int slotNum, int sortedSlotNum)
	{
		int num = 1;
		this.itemButtonSlot = slotNum;
		this.itemButtons.SetActive(true);
		this.mainGUI.openedItemButtons = true;
		base.StartCoroutine(this.mainGUI.ShowInterfaceAnim("ItemButtons"));
		this.itemButtons.transform.GetChild(0).gameObject.SetActive(true);
		InvItem invItem = this.database.InvItemList[slotNum];
		if (invItem.isWeapon)
		{
			this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
			if (!invItem.equipped)
			{
				this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Equip", "Interface");
				this.ItemButtonList[num - 1].buttonName = "EquipWeapon";
			}
			else
			{
				this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Unequip", "Interface");
				this.ItemButtonList[num - 1].buttonName = "UnequipWeapon";
			}
			this.ItemButtonList[num - 1].slotNum = slotNum;
			num++;
		}
		else if (invItem.isArmor)
		{
			this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
			if (!invItem.equipped)
			{
				this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Equip", "Interface");
				this.ItemButtonList[num - 1].buttonName = "EquipArmor";
			}
			else
			{
				this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Unequip", "Interface");
				this.ItemButtonList[num - 1].buttonName = "UnequipArmor";
			}
			this.ItemButtonList[num - 1].slotNum = slotNum;
			num++;
		}
		else if (invItem.isArmorHead)
		{
			this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
			if (!invItem.equipped)
			{
				this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Equip", "Interface");
				this.ItemButtonList[num - 1].buttonName = "EquipArmorHead";
			}
			else
			{
				this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Unequip", "Interface");
				this.ItemButtonList[num - 1].buttonName = "UnequipArmorHead";
			}
			this.ItemButtonList[num - 1].slotNum = slotNum;
			num++;
		}
		else if (invItem.itemType == "Consumable" || invItem.Categories.Contains("Usable") || invItem.itemType == "Food")
		{
			this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
			this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Use", "Interface");
			this.ItemButtonList[num - 1].buttonName = "Use";
			this.ItemButtonList[num - 1].slotNum = slotNum;
			num++;
		}
		else
		{
			this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
			this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("NoUse", "Interface");
			this.ItemButtonList[num - 1].buttonName = "NoUse";
			this.ItemButtonList[num - 1].slotNum = slotNum;
			num++;
		}
		this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
		this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Drop", "Interface");
		this.ItemButtonList[num - 1].buttonName = "Drop";
		this.ItemButtonList[num - 1].slotNum = slotNum;
		num++;
		this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
		this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Throw", "Interface");
		this.ItemButtonList[num - 1].buttonName = "Throw";
		this.ItemButtonList[num - 1].slotNum = slotNum;
		num++;
		this.itemButtons.transform.GetChild(num).gameObject.SetActive(true);
		this.itemButtons.transform.GetChild(num).gameObject.transform.GetChild(0).GetComponent<Text>().text = this.gc.nameDB.GetName("Combine", "Interface");
		this.ItemButtonList[num - 1].buttonName = "Combine";
		this.ItemButtonList[num - 1].slotNum = slotNum;
		Vector3 vector = new Vector3(this.Slots[sortedSlotNum].transform.position.x, this.Slots[sortedSlotNum].transform.position.y, this.Slots[sortedSlotNum].transform.position.z);
		this.itemButtons.transform.position = vector;
		this.mainGUI.curSelected = this.itemButtons.transform.GetChild(1).GetComponent<Selectable>();
	}

	public void HideItemButtons()
	{
		this.mainGUI.openedItemButtons = false;
		if (!this.gc.loadComplete)
		{
			IEnumerator enumerator = this.itemButtons.transform.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Transform transform = (Transform)obj;
					transform.gameObject.SetActive(false);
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
			this.itemButtons.SetActive(false);
		}
		else if (!this.mainGUI.justClosedItemButtons)
		{
			this.mainGUI.justClosedItemButtons = true;
			base.StartCoroutine(this.mainGUI.HideInterfaceAnim("ItemButtons"));
		}
		for (int i = 0; i < 3; i++)
		{
			this.ItemButtonList[i] = new ItemButton();
		}
		try
		{
			this.mainGUI.curSelected = this.mainGUI.lastSelectedSlot;
		}
		catch
		{
		}
	}

	public void PressedItemButton(int buttonNum)
	{
		ItemButton itemButton = this.ItemButtonList[buttonNum - 1];
		InvItem invItem = this.database.InvItemList[itemButton.slotNum];
		int slotNum = itemButton.slotNum;
		if (itemButton.buttonName == "EquipWeapon")
		{
			this.database.EquipWeapon(invItem);
			if (itemButton.slotNum >= this.database.playerInvSlots || (invItem.itemType == "WeaponProjectile" && this.mainGUI.agent.statusEffects.hasTrait("CantUseGuns")) || (this.mainGUI.agent.statusEffects.hasTrait("CantUseWeapons") && !invItem.Categories.Contains("NonViolent")) || this.mainGUI.agent.statusEffects.hasTrait("CantUseWeapons2") || !this.mainGUI.agent.statusEffects.hasTrait("CantAttack"))
			{
			}
		}
		else if (itemButton.buttonName == "UnequipWeapon")
		{
			this.database.UnequipWeapon();
		}
		else if (itemButton.buttonName == "EquipArmor")
		{
			this.database.EquipArmor(invItem);
		}
		else if (itemButton.buttonName == "UnequipArmor")
		{
			this.database.UnequipArmor();
		}
		else if (itemButton.buttonName == "EquipArmorHead")
		{
			this.database.EquipArmorHead(invItem);
		}
		else if (itemButton.buttonName == "UnequipArmorHead")
		{
			this.database.UnequipArmorHead();
		}
		else if (itemButton.buttonName == "Use")
		{
			invItem.UseItem();
		}
		else if (itemButton.buttonName == "Drop")
		{
			this.database.DropItem(itemButton.slotNum);
		}
		else if (itemButton.buttonName == "Throw")
		{
			this.gc.audioHandler.Play(this.mainGUI.agent, "HideInterface");
			this.thrownItem = this.mainGUI.lastSelectedSlot.GetComponent<InvSlot>().item;
			this.mainGUI.HideInventory();
			this.mainGUI.agent.target.tr.position = new Vector3(this.mainGUI.agent.tr.position.x, this.mainGUI.agent.tr.position.y, this.mainGUI.agent.target.tr.position.z);
			this.mainGUI.agent.target.tr.rotation = Quaternion.Euler(0f, 0f, this.mainGUI.agent.tr.eulerAngles.z - 90f);
			this.mainGUI.agent.target.movement.MoveForwardTransform(2f);
		}
		else if (itemButton.buttonName == "Combine")
		{
			this.CombineItem(invItem, slotNum);
		}
		else if (itemButton.buttonName == "RemoveFromToolbar" && !this.database.MoveItemFromToolbar(itemButton.slotNum))
		{
			this.database.PlayerFullResponse(this.mainGUI.agent);
		}
		this.HideItemButtons();
		if (this.mainGUI.agent.controllerType != "Keyboard" && !this.gc.pauseOnMenus)
		{
			this.mainGUI.invInterface.justPressedInteract = true;
		}
	}

	public void CombineItem(InvItem myItem, int mySlotNum)
	{
		this.HideTooltip();
		if (myItem.itemType != "WeaponProjectile" && myItem.itemType != "WeaponMelee" && !myItem.isArmor && !myItem.isArmorHead && myItem.stackable)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = myItem.invItemName;
			invItem.invItemCount = 1;
			invItem.contents = myItem.contents;
			invItem.SetupDetails(true);
			this.ShowDraggedItem(invItem);
		}
		else
		{
			this.ShowDraggedItem(myItem);
			if (InvSlot.autoSort)
			{
				for (int i = 0; i < this.database.InvItemList.Count; i++)
				{
					if (myItem == this.database.InvItemList[i])
					{
						break;
					}
				}
			}
		}
	}

	public void AddItem(int id)
	{
		for (int i = 0; i < this.database.InvItemList.Count; i++)
		{
			if (this.database.InvItemList[i].invItemID == id)
			{
				InvItem invItem = this.database.InvItemList[i];
				this.AddItemAtEmptySlot(invItem);
				break;
			}
		}
	}

	private void AddItemAtEmptySlot(InvItem item)
	{
		for (int i = 0; i < this.Items.Count; i++)
		{
			if (this.Items[i].invItemName == null)
			{
				this.Items[i] = item;
				break;
			}
		}
	}

	public void ThrowDraggedItem()
	{
		if (this.gc.playerControl.mouseButtonDown(0) && this.mainGUI.agent.controllerType == "Keyboard")
		{
			string invItemName = this.draggedInvItem.invItemName;
			List<string> list = new List<string>();
			for (int i = 0; i < this.draggedInvItem.contents.Count; i++)
			{
				list.Add(this.draggedInvItem.contents[i]);
			}
			this.gc.audioHandler.preventPlaying.Add("SelectItem");
			this.gc.audioHandler.preventPlaying.Add("TakeMoney");
			this.PutDraggedItemBack();
			InvItem invItem = this.database.FindItem(invItemName);
			if (list.Count > 0)
			{
				invItem = this.database.FindItem(invItemName, list);
			}
			if (invItem != null)
			{
				this.database.DropItem(invItem);
			}
			this.HideCursorText();
			this.HideDraggedItem();
			this.justThrewItem = true;
		}
	}

	public bool RightClickInvInterface()
	{
		bool flag = true;
		if (this.gc.mainGUI.openedQuestSheet || Time.timeScale == 0f)
		{
			flag = false;
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.mainGUI2.openedQuestSheet)
			{
				flag = false;
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3.openedQuestSheet)
				{
					flag = false;
				}
				if (this.gc.mainGUI4.openedQuestSheet)
				{
					flag = false;
				}
			}
		}
		if (flag)
		{
			if (this.gc.playerControl.mouseButtonDown(1) && this.mainGUI.agent.controllerType == "Keyboard" && this.draggedItem.activeSelf)
			{
				if (this.draggedInvItem != null)
				{
					this.draggedInvItem.autoSortToolbarSlot = -1;
				}
				this.PutDraggedItemBack();
				this.preventRightClicks = true;
				return true;
			}
			if (this.gc.playerControl.mouseButtonDown(1) && this.mainGUI.agent.controllerType == "Keyboard" && this.mainGUI.showingTarget)
			{
				this.gc.audioHandler.Play(this.mainGUI.agent, "BeginCombine");
				this.HideTarget();
				this.preventRightClicks = true;
				return true;
			}
		}
		return false;
	}

	public bool onPlayer2QuestSheet()
	{
		return this.gc.mainGUI2 != null && (this.gc.mainGUI2.openedQuestSheet && this.gc.mainGUI2.questSheetScript.openedByPlayer != this.gc.playerAgent);
	}

	public IEnumerator SwitchTooltip(InvSlot slot)
	{
		yield return null;
		if (this.database.InvItemList[slot.slotNumber].invItemName == null)
		{
			this.HideTooltip();
		}
		yield break;
	}

	public void SetTooltipPosition(string yPos, string overUnder)
	{
		GameObject gameObject = this.tooltip;
		bool flag = false;
		int num = -1044;
		int num2 = -112;
		int num3 = 191;
		int num4 = 28;
		float num5 = 1.1f;
		if (this.tooltipInvslot != null && this.mainGUI.agent.controllerType != "Keyboard" && !this.gc.coopMode && !this.gc.fourPlayerMode && (this.tooltipInvslot.slotType == "Chest" || this.tooltipInvslot.slotType == "NPCChest") && (this.worldSpaceGUI.openedChest || this.worldSpaceGUI.openedNPCChest))
		{
			gameObject = this.tooltipWorldSpace;
			if (this.tooltipInvslot.slotType == "Chest")
			{
				this.tooltipWorldSpace.transform.SetParent(this.tooltipParentChest);
			}
			else if (this.tooltipInvslot.slotType == "NPCChest")
			{
				this.tooltipWorldSpace.transform.SetParent(this.tooltipParentNPCChest);
			}
			if (this.tooltipWorldSpace.transform.localScale.x != num5)
			{
				this.tooltipWorldSpace.transform.localScale = new Vector3(num5, num5, 1f);
			}
			this.tooltipYPos = (float)num;
			this.tooltip.transform.localPosition = new Vector3(this.tooltip.transform.localPosition.x, (float)num, this.tooltip.transform.localPosition.z);
			flag = true;
		}
		if (!flag)
		{
			this.tooltipWorldSpaceYPos = (float)num;
			if (this.tooltipWorldSpace != null)
			{
				this.tooltipWorldSpace.transform.localPosition = new Vector3(this.tooltipWorldSpace.transform.localPosition.x, (float)num, this.tooltipWorldSpace.transform.localPosition.z);
			}
		}
		if (gameObject.transform.localScale.x != num5)
		{
			gameObject.transform.localScale = new Vector3(num5, num5, 1f);
		}
		if (this.mainGUI.agent.controllerTypeSpecific != "Keyboard")
		{
			int num6 = 0;
			if (yPos == "Low" || yPos == "LowImmediate")
			{
				if (!this.gc.fourPlayerMode)
				{
					if (this.mainGUI.agent.isPlayer == 2)
					{
						num6 = num;
					}
					else
					{
						num6 = num;
					}
				}
				else
				{
					num6 = num;
					if (this.mainGUI.agent.isPlayer == 1 || this.mainGUI.agent.isPlayer == 3)
					{
						gameObject.transform.localPosition = new Vector2(-547f, gameObject.transform.localPosition.y);
					}
					else
					{
						gameObject.transform.localPosition = new Vector2((float)num3, gameObject.transform.localPosition.y);
					}
					if (this.mainGUI.agent.isPlayer == 1 || this.mainGUI.agent.isPlayer == 2)
					{
						num6 = 562;
					}
					else if (this.mainGUI.agent.isPlayer == 3 || this.mainGUI.agent.isPlayer == 4)
					{
						num6 = num;
					}
				}
			}
			else if (!this.gc.fourPlayerMode)
			{
				if (flag)
				{
					if (this.mainGUI.agent.isPlayer == 2)
					{
						num6 = num2;
					}
					else
					{
						num6 = num2;
					}
				}
				else if (this.mainGUI.agent.isPlayer == 2)
				{
					num6 = -157;
				}
				else
				{
					num6 = -157;
				}
			}
			else
			{
				if (this.mainGUI.agent.isPlayer == 1 || this.mainGUI.agent.isPlayer == 3)
				{
					gameObject.transform.localPosition = new Vector2(-547f, gameObject.transform.localPosition.y);
				}
				else
				{
					gameObject.transform.localPosition = new Vector2((float)num3, gameObject.transform.localPosition.y);
				}
				if (this.mainGUI.agent.isPlayer == 1 || this.mainGUI.agent.isPlayer == 2)
				{
					num6 = num4;
				}
				else if (this.mainGUI.agent.isPlayer == 3 || this.mainGUI.agent.isPlayer == 4)
				{
					num6 = -523;
				}
			}
			if (overUnder == "Under" && gameObject == this.tooltip && this.mainGUI.agent.isPlayer == 1)
			{
				if (!this.gc.coopMode && !this.gc.fourPlayerMode && (this.mainGUI.agent.worldSpaceGUI.openedChest || this.mainGUI.agent.worldSpaceGUI.openedNPCChest))
				{
					this.tooltip.transform.SetParent(this.tooltipParentUnderMask);
				}
				else
				{
					this.tooltip.transform.SetParent(this.tooltipParentUnder);
				}
			}
			else if (gameObject == this.tooltip && this.mainGUI.agent.isPlayer == 1)
			{
				this.tooltip.transform.SetParent(this.tooltipParentOver);
			}
			if (!this.gc.loadComplete || yPos == "LowImmediate" || yPos == "HighImmediate")
			{
				gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, (float)num6, gameObject.transform.localPosition.z);
			}
			if (gameObject == this.tooltip)
			{
				this.tooltipYPos = (float)num6;
			}
			else
			{
				this.tooltipWorldSpaceYPos = (float)num6;
			}
		}
	}

	public void SetDraggedItemPos()
	{
		foreach (InvSlot invSlot in this.Slots)
		{
			if (invSlot.overSlot)
			{
				this.draggedItem.transform.position = invSlot.tr.position;
				break;
			}
		}
	}

	public void OnSelectionBox(string slotType, Vector3 pos)
	{
		if (!this.mainGUI.noInterfaceControl)
		{
			if (this.gc.coopMode || this.gc.fourPlayerMode || slotType == "Player" || slotType == "Toolbar" || slotType == "QuestItem" || slotType == "CharacterSelect" || slotType == "UseOn")
			{
				this.onSelectionBoxMain = true;
				if (!(slotType == "CharacterSelect") || !(this.mainGUI.agent.controllerType == "Keyboard"))
				{
					this.selectionBoxMainTr.position = pos;
				}
			}
			else
			{
				this.onSelectionBoxWorldSpace = true;
				this.selectionBoxWorldSpaceTr.position = pos;
			}
		}
		else
		{
			this.onSelectionBoxMain = false;
			this.onSelectionBoxWorldSpace = false;
		}
	}

	public IEnumerator inventoryCoroutine()
	{
		bool canContinue = false;
		if (this.mainGUI.openedInventory)
		{
			canContinue = true;
		}
		while (canContinue)
		{
			if ((Input.GetButtonDown("Menu") || this.gc.playerControl.pressButtonDown(this.gc.playerControl.menuJStr[this.mainGUI.agent.isPlayer - 1], this.mainGUI.agent) || this.gc.playerControl.pressButtonDown(this.gc.playerControl.questsStr[this.mainGUI.agent.isPlayer - 1], this.mainGUI.agent) || this.gc.playerControl.pressButtonDown(this.gc.playerControl.inventoryStr[this.mainGUI.agent.isPlayer - 1], this.mainGUI.agent) || this.gc.playerControl.pressButtonDown(this.gc.playerControl.statsStr[this.mainGUI.agent.isPlayer - 1], this.mainGUI.agent)) && Time.timeScale == 0f)
			{
				this.mainGUI.HideInventory();
				if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.questsStr[this.mainGUI.agent.isPlayer - 1], this.mainGUI.agent))
				{
					this.mainGUI.ShowQuestSheet(null);
				}
				if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.statsStr[this.mainGUI.agent.isPlayer - 1], this.mainGUI.agent))
				{
					this.mainGUI.ShowCharacterSheet();
				}
			}
			yield return null;
			canContinue = false;
			if (this.mainGUI.openedInventory)
			{
				canContinue = true;
			}
		}
		yield break;
	}

	public void UpdateInvInterface()
	{
		if (this.draggedItem.activeSelf)
		{
			if (this.mainGUI.agent.controllerType == "Keyboard")
			{
				this.mousePosition = Input.mousePosition;
				Vector3 vector = new Vector3(this.mousePosition.x, this.mousePosition.y, -1f);
				this.draggedItem.transform.position = vector;
			}
			else
			{
				this.SetDraggedItemPos();
			}
			if (this.worldSpaceGUI.overInterface)
			{
				this.invBackground.SetActive(false);
			}
			else
			{
				this.invBackground.SetActive(true);
			}
		}
		if (this.cursorTextCanvas3.enabled)
		{
			this.cursorTextBackgroundCanvas2.enabled = true;
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.cursorTextRect3);
			this.cursorTextBackgroundRect2.localPosition = new Vector2(this.cursorTextRect3.localPosition.x - 25f, 48f);
			float width = this.cursorTextRect3.rect.width;
			float num = 40.5f;
			this.cursorTextBackgroundRect2.sizeDelta = new Vector2(width * 0.5f + 50f, num);
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.mainGUI2.openedQuestSheet && this.gc.mainGUI2.questSheetScript.openedByPlayer == this.gc.playerAgent2)
			{
				flag = true;
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3.openedQuestSheet && this.gc.mainGUI3.questSheetScript.openedByPlayer == this.gc.playerAgent3)
				{
					flag2 = true;
				}
				if (this.gc.mainGUI4.openedQuestSheet && this.gc.mainGUI4.questSheetScript.openedByPlayer == this.gc.playerAgent4)
				{
					flag3 = true;
				}
			}
		}
		if (this.cursorTextCanvas.enabled || this.mainGUI.showingTarget || flag || flag2 || flag3)
		{
			if (this.mainGUI.agent.controllerType == "Keyboard" && !flag && !flag2 && !flag3)
			{
				this.mousePosition = Input.mousePosition;
			}
			else
			{
				bool flag4 = false;
				if (this.gc.mainGUI.openedQuestSheet && this.interfaceTarget != null)
				{
					this.mousePosition = this.interfaceTarget.transform.position;
					flag4 = true;
				}
				else if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.mainGUI2.openedQuestSheet && this.interfaceTarget != null)
					{
						this.mousePosition = this.interfaceTarget.transform.position;
						flag4 = true;
					}
					else if (this.gc.fourPlayerMode && (this.gc.mainGUI3.openedQuestSheet || this.gc.mainGUI4.openedQuestSheet) && this.interfaceTarget != null)
					{
						this.mousePosition = this.interfaceTarget.transform.position;
						flag4 = true;
					}
				}
				if (!flag4)
				{
					try
					{
						this.mousePosition = this.mainGUI.agent.agentCamera.originalCamera.WorldToScreenPoint(this.mainGUI.agent.targetImage.tr.position);
					}
					catch
					{
					}
				}
			}
			float width2 = this.cursorTextRect.rect.width;
			float num2 = (float)Screen.width;
			float num3;
			if (this.mousePosition.x / (float)Screen.width + width2 / 3200f <= 1f || !this.cursorTextActivatedOnce)
			{
				if (this.mainGUI.agent.controllerType == "Keyboard")
				{
					num3 = this.mousePosition.x + 25f;
				}
				else
				{
					num3 = this.mousePosition.x;
				}
			}
			else
			{
				num3 = (float)Screen.width - width2 / 2f * (num2 / 1920f) - 20f;
			}
			float num4;
			if (this.mousePosition.y / (float)Screen.height <= 0.05f)
			{
				num4 = this.mousePosition.y;
			}
			else
			{
				num4 = this.mousePosition.y;
			}
			this.cursorTextActivatedOnce = true;
			this.cursorTextHolder.position = new Vector3(num3, num4, 15f);
			this.cursorTextHolderCanvas.sortingOrder = 7;
		}
		this.justOpenedChest = false;
		if (this.worldSpaceGUI.openedChest && this.chestDatabase != null)
		{
			bool flag5 = true;
			foreach (InvItem invItem in this.chestDatabase.InvItemList)
			{
				if (invItem.invItemName != null)
				{
					flag5 = false;
				}
			}
			if (flag5)
			{
				if (this.mainGUI.agent.controllerType == "Keyboard")
				{
					this.worldSpaceGUI.takeAllButton.GetComponentInChildren<Text>().text = this.gc.nameDB.GetName("Close", "Interface") + " <color=yellow>(E)</color>";
				}
				else
				{
					this.worldSpaceGUI.takeAllButton.GetComponentInChildren<Text>().text = this.gc.nameDB.GetName("Close", "Interface");
				}
				this.worldSpaceGUI.takeAllClose = true;
			}
			else
			{
				if (this.mainGUI.agent.controllerType == "Keyboard")
				{
					this.worldSpaceGUI.takeAllButton.GetComponentInChildren<Text>().text = this.gc.nameDB.GetName("TakeAll", "Interface") + " <color=yellow>(E)</color>";
				}
				else
				{
					this.worldSpaceGUI.takeAllButton.GetComponentInChildren<Text>().text = this.gc.nameDB.GetName("TakeAll", "Interface");
				}
				this.worldSpaceGUI.takeAllClose = false;
			}
		}
		if (this.transparentInventory)
		{
			this.canvasGroup.alpha = 0.1f;
			if (this.mainGUI.openedItemButtons)
			{
				this.HideItemButtons();
			}
		}
		if (this.mainGUI.targetObject != null)
		{
			float num5 = Vector2.Distance(this.mainGUI.agent.tr.position, this.mainGUI.targetObject.tr.position);
			if ((this.mainGUI.targetObject.playfieldObjectType == "ObjectReal" && num5 > 8f) || (this.mainGUI.targetObject.playfieldObjectType == "Agent" && num5 > 8f))
			{
				this.HideTarget();
			}
		}
		if (this.mainGUI.agent.controllerType == "Keyboard")
		{
			bool flag6 = false;
			if (this.gc.playerControl.mouseButtonDown(0))
			{
				flag6 = true;
			}
			this.TargetAnywhere(this.mainGUI.agent.agentCamera.actualCamera.ScreenCamera.ScreenToWorldPoint(Input.mousePosition), flag6);
		}
		if (this.mainGUI.agent.controllerType != "Keyboard")
		{
			this.SetDraggedItemPos();
		}
		if (this.gc.loadCompleteEarly && this.onSelectionBoxMain && this.mainGUI.interfaceAnimsPlaying == 0 && (!(this.mainGUI.agent.controllerType != "Keyboard") || this.draggedInvItem == null) && ((!this.gc.mainGUI.questNotification.gameIsOver && !(this.gc.levelType == "HomeBase")) || this.gc.mainGUI.characterSelectScript.canvas.enabled) && !this.gc.loadLevel.restartingGame && !this.gc.mainGUI.openedCharacterCreation)
		{
			this.selectionBoxMainCanvas.enabled = true;
			this.selectionBoxMainAnimator.enabled = true;
		}
		else
		{
			this.selectionBoxMainCanvas.enabled = false;
			this.selectionBoxMainAnimator.enabled = false;
		}
		if (this.onSelectionBoxWorldSpace && this.mainGUI.interfaceAnimsPlaying == 0)
		{
			this.selectionBoxWorldSpaceCanvas.enabled = true;
			if (!this.selectionBoxWorldSpaceAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP1"))
			{
				this.selectionBoxWorldSpaceAnimator.Play("SelectionBoxP1", -1, 0f);
			}
			this.selectionBoxWorldSpaceAnimator.enabled = true;
		}
		else
		{
			this.selectionBoxWorldSpaceCanvas.enabled = false;
			this.selectionBoxWorldSpaceAnimator.enabled = false;
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if ((this.gc.playerAgent.mainGUI.interfaceAnimsPlaying > 0 || this.gc.playerAgent2.mainGUI.interfaceAnimsPlaying > 0) && (this.mainGUI.questSheetScript.canvasEnabled || this.gc.mainGUI.characterSelectScript.canvas.enabled))
			{
				this.selectionBoxMainCanvas.enabled = false;
				this.selectionBoxMainAnimator.enabled = false;
				this.selectionBoxWorldSpaceCanvas.enabled = false;
				this.selectionBoxWorldSpaceAnimator.enabled = false;
			}
			else if (this.gc.fourPlayerMode && (this.gc.playerAgent.mainGUI.interfaceAnimsPlaying > 0 || this.gc.playerAgent2.mainGUI.interfaceAnimsPlaying > 0 || this.gc.playerAgent3.mainGUI.interfaceAnimsPlaying > 0 || this.gc.playerAgent4.mainGUI.interfaceAnimsPlaying > 0) && (this.mainGUI.questSheetScript.canvasEnabled || this.gc.mainGUI.characterSelectScript.canvas.enabled))
			{
				this.selectionBoxMainCanvas.enabled = false;
				this.selectionBoxMainAnimator.enabled = false;
				this.selectionBoxWorldSpaceCanvas.enabled = false;
				this.selectionBoxWorldSpaceAnimator.enabled = false;
			}
		}
		if (this.draggedInvItem != null)
		{
			bool flag7 = false;
			foreach (InvSlot invSlot in this.Slots)
			{
				if (invSlot.overSlot)
				{
					flag7 = true;
					break;
				}
			}
			if (!flag7)
			{
				this.ShowCursorText(this.gc.nameDB.GetName("Drop", "Interface"));
				this.cursorTextHolder.position = new Vector3(this.mousePosition.x + 25f, this.mousePosition.y, 15f);
				if (this.gc.playerControl.mouseButtonDown(0))
				{
					this.ThrowDraggedItem();
				}
			}
			else
			{
				this.HideCursorText();
			}
		}
		if (!this.mainGUI.openedCharacterSelect)
		{
			this.selectionBoxCharSelectCanvas.enabled = false;
			this.selectionBoxCharSelectAnimator.enabled = false;
		}
		this.onSelectionBoxMain = false;
		this.onSelectionBoxWorldSpace = false;
		this.justClosedMainMenu = false;
	}

	public void TooltipUpdate()
	{
		if (this.tooltipCanvas.enabled)
		{
			int num = 0;
			if (this.mainGUI.questSheetScript.openedByPlayer != null)
			{
				if (this.mainGUI.questSheetScript.openedByPlayer == this.gc.playerAgent)
				{
					num = 1;
				}
				else if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.mainGUI.questSheetScript.openedByPlayer == this.gc.playerAgent2)
				{
					num = 2;
				}
				else if (this.gc.fourPlayerMode && this.mainGUI.questSheetScript.openedByPlayer == this.gc.playerAgent3)
				{
					num = 3;
				}
				else if (this.gc.fourPlayerMode && this.mainGUI.questSheetScript.openedByPlayer == this.gc.playerAgent4)
				{
					num = 4;
				}
			}
			if (this.mainGUI.agent.controllerType == "Keyboard" && num != 2)
			{
				this.mousePosition = Input.mousePosition;
				float num2;
				int num3;
				if (this.mousePosition.x / (float)Screen.width <= 0.85f)
				{
					num2 = this.mousePosition.x + 15f;
					num3 = 0;
				}
				else
				{
					num2 = this.mousePosition.x - 15f;
					num3 = 1;
				}
				float num4;
				int num5;
				if (this.mousePosition.y / (float)Screen.height <= 0.5f)
				{
					num4 = this.mousePosition.y;
					num5 = 0;
				}
				else
				{
					num4 = this.mousePosition.y;
					num5 = 1;
				}
				this.tooltipRect.pivot = new Vector2((float)num3, (float)num5);
				this.tooltip.transform.position = new Vector3(num2, num4, 30f);
			}
			else
			{
				int num6 = 191;
				this.tooltipRect.pivot = Vector2.zero;
				if (num != 0 && (Time.timeScale == 0f || this.gc.multiplayerMode))
				{
					if (num == 1 && this.mainGUI.agent.isPlayer == 1)
					{
						this.gc.playerAgent.mainGUI.invInterface.tooltip.transform.position = new Vector3(this.interfaceTarget.tr.position.x + 20f, this.interfaceTarget.tr.position.y, this.interfaceTarget.tr.position.z);
					}
					else if (num == 2)
					{
						this.gc.playerAgent.mainGUI.invInterface.tooltip.transform.position = new Vector3(this.interfaceTarget.tr.position.x + 20f, this.interfaceTarget.tr.position.y, this.interfaceTarget.tr.position.z);
					}
					else if (num == 3)
					{
						this.gc.playerAgent.mainGUI.invInterface.tooltip.transform.position = new Vector3(this.interfaceTarget.tr.position.x + 20f, this.interfaceTarget.tr.position.y, this.interfaceTarget.tr.position.z);
					}
					else if (num == 4)
					{
						this.gc.playerAgent.mainGUI.invInterface.tooltip.transform.position = new Vector3(this.interfaceTarget.tr.position.x + 20f, this.interfaceTarget.tr.position.y, this.interfaceTarget.tr.position.z);
					}
					if (this.mainGUI.agent.isPlayer == 1)
					{
						int num7;
						if (this.gc.playerAgent.mainGUI.invInterface.tooltip.transform.position.x / (float)Screen.width <= 0.85f)
						{
							num7 = 0;
						}
						else
						{
							num7 = 1;
						}
						int num8;
						if (this.gc.playerAgent.mainGUI.invInterface.tooltip.transform.position.y / (float)Screen.height <= 0.35f)
						{
							num8 = 0;
						}
						else
						{
							num8 = 1;
						}
						this.tooltipRect.pivot = new Vector2((float)num7, (float)num8);
					}
				}
				else if (this.mainGUI.agent.isPlayer == 1)
				{
					bool flag = false;
					if (this.mainGUI.curSelected != null && this.mainGUI.curSelected.name == "TakeAllButton")
					{
						flag = true;
					}
					if (this.tooltipInvslot != null || flag)
					{
						if (!this.worldSpaceGUI.openedObjectButtons)
						{
							float num9 = -928f;
							if (this.gc.fourPlayerMode)
							{
								if (this.mainGUI.agent.isPlayer == 1 || this.mainGUI.agent.isPlayer == 3)
								{
									num9 = -547f;
								}
								else
								{
									num9 = (float)num6;
								}
							}
							if ((!(this.mainGUI.agent.controllerType == "Keyboard") || Time.timeScale == 0f) && Time.timeScale != 0f)
							{
								this.tooltip.transform.localPosition = Vector3.Lerp(new Vector3(num9, this.tooltip.transform.localPosition.y, 30f), new Vector3(num9, this.tooltipYPos, 30f), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
								if (this.mainGUI.agent.controllerType != "Keyboard" && !this.gc.coopMode && !this.gc.fourPlayerMode)
								{
									this.tooltipWorldSpace.transform.localPosition = Vector3.Lerp(new Vector3(0f, this.tooltipWorldSpace.transform.localPosition.y, 30f), new Vector3(0f, this.tooltipWorldSpaceYPos, 30f), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
								}
							}
						}
					}
				}
				else if (!this.worldSpaceGUI.openedObjectButtons)
				{
					if (Time.timeScale != 0f)
					{
						float num10 = 571f;
						if (this.gc.fourPlayerMode)
						{
							if (this.mainGUI.agent.isPlayer == 1 || this.mainGUI.agent.isPlayer == 3)
							{
								num10 = -547f;
							}
							else
							{
								num10 = (float)num6;
							}
						}
						this.tooltip.transform.localPosition = Vector3.Lerp(new Vector3(num10, this.tooltip.transform.localPosition.y, 30f), new Vector3(num10, this.tooltipYPos, 30f), 0.2f * Time.deltaTime * 60f * (1f / Time.timeScale));
					}
				}
			}
		}
	}

	public void DirtySlots()
	{
		if (!this.slotsDirty)
		{
			base.StartCoroutine(this.DirtySlots2());
		}
	}

	private IEnumerator DirtySlots2()
	{
		this.slotsDirty = true;
		yield return null;
		this.slotsDirty = false;
		yield break;
	}

	public void DirtySlotsMoreTime()
	{
		base.StartCoroutine(this.DirtySlotsMoreTime2());
	}

	private IEnumerator DirtySlotsMoreTime2()
	{
		this.slotsDirty = true;
		yield return null;
		this.slotsDirty = true;
		yield return null;
		this.slotsDirty = false;
		yield break;
	}

	private void Update()
	{
		if (!this.gc.gameEventsStarted)
		{
			return;
		}
		if (this.mainGUI.agent.controllerType != "Keyboard")
		{
			this.TooltipUpdate();
		}
	}

	private void LateUpdate()
	{
		if (!this.gc.gameEventsStarted || !this.isRealAwake)
		{
			return;
		}
		if (this.mainGUI.agent.controllerType == "Keyboard")
		{
			this.TooltipUpdate();
		}
		this.UpdateInvInterface();
		this.Slots[0].ResetSortedItems();
	}
}
