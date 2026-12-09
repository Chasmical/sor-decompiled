using System;
using System.Collections;
using EnhancedUI.EnhancedScroller;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHelper : EnhancedScrollerCellView, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public GameController gc;

	public GameResources gr;

	public Selectable selectable;

	public Button button;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public Agent agent;

	public Image image;

	public Text myText;

	public RectTransform buttonEdgesRect;

	public RectTransform buttonEdges2Rect;

	public RectTransform myRect;

	public RectTransform myTextRect;

	public Image buttonEdgesImage;

	public Image buttonEdges2Image;

	public static float[] biggestSize;

	public static bool[] revertBiggestSize;

	public bool isItemButton;

	public bool isScrollingMenuButton;

	public bool justOpened;

	public SaveCharacterData saveCharacterData;

	public ChunkData chunkData;

	public LevelData levelData;

	public CampaignData campaignData;

	public ChunkPackData chunkPackData;

	public ScrollingMenu scrollingMenu;

	public CharacterCreation characterCreation;

	public int scrollingButtonNum;

	public string scrollingButtonType;

	public Unlock scrollingButtonUnlock;

	public InvItem scrollingButtonItem;

	public Trait scrollingButtonTrait;

	public string scrollingButtonAgentName;

	public string scrollingButtonConfigName;

	public string scrollingButtonLevelFeeling;

	public bool scrollingHighlighted;

	public bool scrollingHighlighted2;

	public bool scrollingHighlighted3;

	public bool scrollingHighlighted4;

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

	public Sprite edgesNoTop;

	public Sprite edgesNoTopOrBottom;

	public Sprite edgesNoBottom;

	public Canvas canvas;

	public bool hasCanvas;

	public string menuType;

	private bool realStarted;

	private bool didRealStart;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.canvas = base.GetComponent<Canvas>();
		if (this.canvas == null && base.transform.parent != null && base.transform.parent.transform.parent != null)
		{
			this.canvas = base.transform.parent.transform.parent.GetComponent<Canvas>();
		}
		if (this.canvas != null)
		{
			this.hasCanvas = true;
		}
		this.selectable = base.GetComponent<Selectable>();
		this.button = base.GetComponent<Button>();
		this.image = base.GetComponent<Image>();
		this.myText = base.transform.Find("Text").GetComponent<Text>();
		this.myRect = base.GetComponent<RectTransform>();
		this.myTextRect = this.myText.GetComponent<RectTransform>();
		this.buttonEdgesRect = base.transform.Find("ButtonEdges").GetComponent<RectTransform>();
		if (base.transform.Find("ButtonEdges2"))
		{
			this.buttonEdges2Rect = base.transform.Find("ButtonEdges2").GetComponent<RectTransform>();
			this.buttonEdges2Image = base.transform.Find("ButtonEdges2").GetComponent<Image>();
		}
		else
		{
			this.buttonEdges2Rect = null;
			this.buttonEdges2Image = null;
		}
		this.buttonEdgesImage = base.transform.Find("ButtonEdges").GetComponent<Image>();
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
		this.edgesNoTop = this.gr.gui[36];
		this.edgesNoTopOrBottom = this.gr.gui[37];
		this.edgesNoBottom = this.gr.gui[34];
		ButtonHelper.biggestSize = new float[4];
		ButtonHelper.revertBiggestSize = new bool[4];
		this.gc.buttonHelpersList.Add(this);
	}

	private void Start()
	{
		base.StartCoroutine(this.YieldUntilMultStart());
	}

	private IEnumerator YieldUntilMultStart()
	{
		while (!this.gc.gameEventsStarted)
		{
			yield return null;
		}
		this.RealStart();
		yield break;
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.didRealStart = true;
		if (this.gc.changeFont)
		{
			this.gc.SetFont(this.myText);
		}
		if (base.name.Contains("ItemButton"))
		{
			return;
		}
		if (this.mainGUI == null)
		{
			this.mainGUI = base.transform.parent.GetComponentInParent<MainGUI>();
		}
		if (this.worldSpaceGUI == null)
		{
			this.worldSpaceGUI = base.transform.parent.GetComponentInParent<WorldSpaceGUI>();
		}
		if (this.worldSpaceGUI == null)
		{
			string name = base.transform.parent.transform.parent.transform.parent.transform.parent.name;
			if (name == "WorldSpaceGUIP1")
			{
				this.worldSpaceGUI = this.gc.playerAgent.worldSpaceGUI;
			}
			else if (name == "WorldSpaceGUIP2")
			{
				this.worldSpaceGUI = this.gc.playerAgent2.worldSpaceGUI;
			}
			else if (name == "WorldSpaceGUIP3")
			{
				this.worldSpaceGUI = this.gc.playerAgent3.worldSpaceGUI;
			}
			else if (name == "WorldSpaceGUIP4")
			{
				this.worldSpaceGUI = this.gc.playerAgent4.worldSpaceGUI;
			}
		}
		if (base.name.Contains("ItemButton"))
		{
			this.isItemButton = true;
		}
		try
		{
			this.agent = this.mainGUI.agent;
		}
		catch
		{
			this.agent = this.worldSpaceGUI.agent;
		}
		if (!base.name.Contains("Scrolling") && !base.name.Contains("CharacterCreation") && (this.gc.coopMode || this.gc.fourPlayerMode))
		{
			if (this.agent.isPlayer == 2)
			{
				this.solidObjectButton = this.gr.gui[24];
				this.solidObjectButton2 = this.gr.gui[19];
				this.buttonEdgesImage.color = new Color32(0, 195, 33, byte.MaxValue);
				if (this.buttonEdges2Image != null)
				{
					this.buttonEdges2Image.color = new Color32(0, 203, 26, byte.MaxValue);
					return;
				}
			}
			else if (this.agent.isPlayer == 3)
			{
				this.solidObjectButton = this.gr.gui[25];
				this.solidObjectButton2 = this.gr.gui[20];
				this.buttonEdgesImage.color = new Color32(195, 0, 190, byte.MaxValue);
				if (this.buttonEdges2Image != null)
				{
					this.buttonEdges2Image.color = new Color32(183, 0, 203, byte.MaxValue);
					return;
				}
			}
			else if (this.agent.isPlayer == 4)
			{
				this.solidObjectButton = this.gr.gui[26];
				this.solidObjectButton2 = this.gr.gui[21];
				this.buttonEdgesImage.color = new Color32(203, 155, 0, byte.MaxValue);
				if (this.buttonEdges2Image != null)
				{
					this.buttonEdges2Image.color = new Color32(195, 157, 0, byte.MaxValue);
				}
			}
		}
	}

	public void RealStartB()
	{
		this.didRealStart = false;
	}

	public void PressedScrollingMenuButtonMouse()
	{
		if (this.gc.coopMode)
		{
			if (Input.GetMouseButtonUp(0) || !this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UISubmit"))
			{
				this.PressedScrollingMenuButton();
				return;
			}
		}
		else if (this.gc.fourPlayerMode)
		{
			if (Input.GetMouseButtonUp(0) || (!this.gc.playerControl.rewiredPlayer[1].GetButtonDown("UISubmit") && !this.gc.playerControl.rewiredPlayer[2].GetButtonDown("UISubmit") && !this.gc.playerControl.rewiredPlayer[3].GetButtonDown("UISubmit")))
			{
				this.PressedScrollingMenuButton();
				return;
			}
		}
		else
		{
			this.PressedScrollingMenuButton();
		}
	}

	public void PressedScrollingMenuButton()
	{
		if (this.scrollingMenu != null)
		{
			if ((this.scrollingMenu.timeOnMenu > 0.75f || Time.timeScale == 0f) && this.scrollingMenu.canPressButtons)
			{
				this.scrollingMenu.PushedButton(this);
				return;
			}
		}
		else
		{
			if (this.gc.levelEditing)
			{
				this.gc.levelEditor.PressedScrollingMenuButton(this);
				return;
			}
			this.PressedCharacterCreationButton();
		}
	}

	public void PressedCharacterCreationButton()
	{
		if ((this.characterCreation.timeOnMenu > 0.75f || Time.timeScale == 0f) && this.characterCreation.canPressButtons)
		{
			this.characterCreation.PushedButton(this);
		}
	}

	public void PushButton()
	{
		string name = base.name;
		if (name != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2554711183U)
			{
				if (num <= 1534220149U)
				{
					if (num <= 1483887292U)
					{
						if (num != 1450332054U)
						{
							if (num != 1483887292U)
							{
								return;
							}
							if (!(name == "ItemButton2"))
							{
								return;
							}
							this.mainGUI.invInterface.PressedItemButton(2);
							return;
						}
						else
						{
							if (!(name == "ItemButton4"))
							{
								return;
							}
							this.mainGUI.invInterface.PressedItemButton(4);
							return;
						}
					}
					else if (num != 1500664911U)
					{
						if (num != 1534220149U)
						{
							return;
						}
						if (!(name == "ItemButton1"))
						{
							return;
						}
						this.mainGUI.invInterface.PressedItemButton(1);
						return;
					}
					else
					{
						if (!(name == "ItemButton3"))
						{
							return;
						}
						this.mainGUI.invInterface.PressedItemButton(3);
						return;
					}
				}
				else if (num <= 2487600707U)
				{
					if (num != 2470823088U)
					{
						if (num != 2487600707U)
						{
							return;
						}
						if (!(name == "ObjectButton3"))
						{
							return;
						}
						this.agent.worldSpaceGUI.PressedButton(3);
						return;
					}
					else
					{
						if (!(name == "ObjectButton2"))
						{
							return;
						}
						this.agent.worldSpaceGUI.PressedButton(2);
						return;
					}
				}
				else if (num != 2521155945U)
				{
					if (num != 2537933564U)
					{
						if (num != 2554711183U)
						{
							return;
						}
						if (!(name == "ObjectButton7"))
						{
							return;
						}
						this.agent.worldSpaceGUI.PressedButton(7);
						return;
					}
					else
					{
						if (!(name == "ObjectButton6"))
						{
							return;
						}
						this.agent.worldSpaceGUI.PressedButton(6);
						return;
					}
				}
				else
				{
					if (!(name == "ObjectButton1"))
					{
						return;
					}
					this.agent.worldSpaceGUI.PressedButton(1);
					return;
				}
			}
			else if (num <= 2655376897U)
			{
				if (num <= 2588266421U)
				{
					if (num != 2571488802U)
					{
						if (num != 2588266421U)
						{
							return;
						}
						if (!(name == "ObjectButton5"))
						{
							return;
						}
						this.agent.worldSpaceGUI.PressedButton(5);
						return;
					}
					else
					{
						if (!(name == "ObjectButton4"))
						{
							return;
						}
						this.agent.worldSpaceGUI.PressedButton(4);
						return;
					}
				}
				else if (num != 2638599278U)
				{
					if (num != 2655376897U)
					{
						return;
					}
					if (!(name == "ObjectButton9"))
					{
						return;
					}
					this.agent.worldSpaceGUI.PressedButton(9);
					return;
				}
				else
				{
					if (!(name == "ObjectButton8"))
					{
						return;
					}
					this.agent.worldSpaceGUI.PressedButton(8);
					return;
				}
			}
			else if (num <= 3307665015U)
			{
				if (num != 2798105313U)
				{
					if (num != 3307665015U)
					{
						return;
					}
					if (!(name == "QuestActionButton"))
					{
						return;
					}
					base.transform.parent.GetComponent<QuestSlot>().PushedButton();
				}
				else
				{
					if (!(name == "TakeAllButton"))
					{
						return;
					}
					this.agent.worldSpaceGUI.TakeAllFromChest();
					return;
				}
			}
			else if (num != 3889952136U)
			{
				if (num != 3906729755U)
				{
					if (num != 3940284993U)
					{
						return;
					}
					if (!(name == "ObjectButton12"))
					{
						return;
					}
					this.agent.worldSpaceGUI.PressedButton(12);
					return;
				}
				else
				{
					if (!(name == "ObjectButton10"))
					{
						return;
					}
					this.agent.worldSpaceGUI.PressedButton(10);
					return;
				}
			}
			else
			{
				if (!(name == "ObjectButton11"))
				{
					return;
				}
				this.agent.worldSpaceGUI.PressedButton(11);
				return;
			}
		}
	}

	public void OnPointerEnter(PointerEventData data)
	{
		if (this.agent.controllerType == "Keyboard")
		{
			this.EnteredSlot();
		}
	}

	public void OnPointerExit(PointerEventData data)
	{
		if (this.agent.controllerType == "Keyboard")
		{
			this.ExitSlot();
		}
	}

	public void EnteredSlot()
	{
		if (this.scrollingMenu != null)
		{
			this.scrollingMenu.ShowDetails(this);
			return;
		}
		if (this.characterCreation != null)
		{
			this.characterCreation.ShowDetails(this);
			return;
		}
		if (this.gc.levelEditing)
		{
			this.gc.levelEditor.ShowDetails(this);
			return;
		}
		if (this.agent.interactionHelper.interactionObjectReal != null && this.agent.interactionHelper.interactionObjectReal.buttonsHaveTooltips)
		{
			this.agent.mainGUI.invInterface.ShowTooltip(Vector3.zero, null, base.name);
		}
	}

	public void ExitSlot()
	{
		this.agent.mainGUI.invInterface.HideTooltip();
	}

	private void Update()
	{
		this.DoUpdate(false);
	}

	private void DoUpdate(bool onlySetImages)
	{
		if (this.hasCanvas && !this.canvas.enabled)
		{
			return;
		}
		if ((!this.gc.gameEventsStarted || !this.realStarted || !this.gc.loadComplete) && !this.gc.mainGUI.openedCharacterCreation)
		{
			return;
		}
		if (!this.realStarted)
		{
			this.RealStart();
		}
		float width = this.myTextRect.rect.width;
		if (!this.isItemButton && !this.isScrollingMenuButton)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.agent == this.gc.playerAgentList[i] && this.agent.localPlayer)
				{
					if (ButtonHelper.revertBiggestSize[i])
					{
						ButtonHelper.revertBiggestSize[i] = false;
						ButtonHelper.biggestSize[i] = 0f;
					}
					if (width > ButtonHelper.biggestSize[i])
					{
						ButtonHelper.biggestSize[i] = width;
					}
				}
			}
		}
		if (this.agent.mainGUI.curSelected != null)
		{
			if (this.agent.mainGUI.curSelected == this.selectable)
			{
				if (!this.scrollingHighlighted && !this.scrollingHighlighted2 && !this.scrollingHighlighted3 && !this.scrollingHighlighted4 && this.button.interactable)
				{
					this.image.sprite = this.solidObjectButton;
				}
				else if (this.scrollingHighlighted)
				{
					this.image.sprite = this.solidObjectButtonSelected;
				}
				else if (this.scrollingHighlighted2)
				{
					this.image.sprite = this.solidObjectButtonLocked;
				}
				else if (this.scrollingHighlighted3)
				{
					this.image.sprite = this.solidObjectButtonRed;
				}
				else if (this.scrollingHighlighted4)
				{
					this.image.sprite = this.solidObjectButtonGrey;
				}
				else
				{
					this.image.color = new Color32(90, 0, 0, 192);
				}
				if (!onlySetImages)
				{
					string text = "";
					if (this.agent.isPlayer != 1)
					{
						text += this.agent.isPlayer.ToString();
					}
					if (this.agent.controllerType != "Keyboard")
					{
						this.EnteredSlot();
					}
					if (this.gc.playerControl.pressButtonDown(this.gc.playerControl.interactStr[this.agent.isPlayer - 1], this.agent) && !GameController.gameController.playerAgent.mainGUI.questSheetScript.canvasEnabled && !this.gc.menuGUI.onMenu)
					{
						if (this.worldSpaceGUI != null)
						{
							if (this.worldSpaceGUI.timeOnObjectButtons <= 0f)
							{
								this.PushButton();
							}
						}
						else
						{
							this.PushButton();
						}
					}
					if (this.gc.playerControl.pressButtonDown("UISubmit", this.agent) && !GameController.gameController.playerAgent.mainGUI.questSheetScript.canvasEnabled && !this.gc.menuGUI.onMenu && this.agent.controllerType != "Keyboard")
					{
						if (this.scrollingMenu != null && this.button.interactable)
						{
							this.PressedScrollingMenuButton();
						}
						else if (this.characterCreation != null && this.button.interactable && !this.gc.mainGUI.characterCreationScript.cantPressButtons)
						{
							this.PressedCharacterCreationButton();
						}
					}
				}
			}
			else if (this.scrollingHighlighted)
			{
				this.image.sprite = this.solidObjectButtonSelected2;
			}
			else if (this.scrollingHighlighted2)
			{
				this.image.sprite = this.solidObjectButtonLocked2;
			}
			else if (this.scrollingHighlighted3)
			{
				this.image.sprite = this.solidObjectButtonRed2;
			}
			else if (this.scrollingHighlighted4)
			{
				this.image.sprite = this.solidObjectButtonGrey2;
			}
			else if (!this.button.interactable)
			{
				this.image.color = new Color32(30, 0, 0, 192);
			}
			else
			{
				this.image.sprite = this.solidObjectButton2;
			}
		}
		else if (this.scrollingHighlighted)
		{
			this.image.sprite = this.solidObjectButtonSelected2;
		}
		else if (this.scrollingHighlighted2)
		{
			this.image.sprite = this.solidObjectButtonLocked2;
		}
		else if (this.scrollingHighlighted3)
		{
			this.image.sprite = this.solidObjectButtonRed2;
		}
		else if (this.scrollingHighlighted4)
		{
			this.image.sprite = this.solidObjectButtonGrey2;
		}
		else if (!this.button.interactable)
		{
			this.image.color = new Color32(30, 0, 0, 192);
		}
		else
		{
			this.image.color = new Color32(1, 0, 30, 192);
			this.image.sprite = this.solidObjectButton2;
		}
		this.image.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 192);
	}

	public void UpdateButtonSize()
	{
		if (this.scrollingMenu == null && this.characterCreation == null && !this.isItemButton && !this.isScrollingMenuButton && base.name != "QuestActionButton")
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.agent == this.gc.playerAgentList[i] && this.agent.localPlayer)
				{
					if (base.name == "TakeAllButton")
					{
						ButtonHelper.biggestSize[i] = this.myTextRect.rect.width;
					}
					if (ButtonHelper.biggestSize[i] > 2000f || this.justOpened)
					{
						ButtonHelper.biggestSize[i] = 62f;
						this.justOpened = false;
					}
					this.myRect.sizeDelta = new Vector2(ButtonHelper.biggestSize[i] * 0.5f + 50f, this.myRect.sizeDelta.y);
					this.buttonEdgesRect.sizeDelta = this.myRect.sizeDelta;
					if (this.buttonEdges2Rect != null)
					{
						this.buttonEdges2Rect.sizeDelta = this.myRect.sizeDelta;
					}
					ButtonHelper.revertBiggestSize[i] = true;
				}
			}
		}
	}

	public override void RefreshCellView()
	{
		base.RefreshCellView();
		string text = this.menuType;
		if (text != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1510512515U)
			{
				if (num != 1410078509U)
				{
					if (num != 1429762865U)
					{
						if (num != 1510512515U)
						{
							return;
						}
						if (!(text == "ScrollingMenu"))
						{
							return;
						}
						this.RefreshContent(this.scrollingMenu.buttonsData[this.dataIndex]);
						return;
					}
					else
					{
						if (!(text == "BigQuest"))
						{
							return;
						}
						this.RefreshContent(this.characterCreation.buttonsDataBigQuests[this.dataIndex]);
						return;
					}
				}
				else
				{
					if (!(text == "Abilities"))
					{
						return;
					}
					this.RefreshContent(this.characterCreation.buttonsDataAbilities[this.dataIndex]);
					return;
				}
			}
			else if (num <= 3505326888U)
			{
				if (num != 1756340745U)
				{
					if (num != 3505326888U)
					{
						return;
					}
					if (!(text == "Traits"))
					{
						return;
					}
					this.RefreshContent(this.characterCreation.buttonsDataTraits[this.dataIndex]);
					return;
				}
				else
				{
					if (!(text == "Load"))
					{
						return;
					}
					this.RefreshContent(this.characterCreation.buttonsDataLoad[this.dataIndex]);
					return;
				}
			}
			else if (num != 3761649711U)
			{
				if (num != 3872033292U)
				{
					return;
				}
				if (!(text == "LevelEditorLoad"))
				{
					return;
				}
				this.RefreshContent(this.gc.levelEditor.buttonsDataLoad[this.dataIndex]);
			}
			else
			{
				if (!(text == "Items"))
				{
					return;
				}
				this.RefreshContent(this.characterCreation.buttonsDataItems[this.dataIndex]);
				return;
			}
		}
	}

	public void RefreshContent(ButtonData myData)
	{
		this.menuType = myData.menuType;
		this.scrollingButtonType = myData.scrollingButtonType;
		base.gameObject.SetActive(myData.isActive);
		this.scrollingHighlighted = myData.scrollingHighlighted;
		this.scrollingHighlighted2 = myData.scrollingHighlighted2;
		this.scrollingHighlighted3 = myData.scrollingHighlighted3;
		this.scrollingHighlighted4 = myData.scrollingHighlighted4;
		this.button.interactable = myData.interactable;
		this.mainGUI = myData.mainGUI;
		this.worldSpaceGUI = myData.worldSpaceGUI;
		this.scrollingMenu = myData.scrollingMenu;
		this.isScrollingMenuButton = true;
		this.characterCreation = myData.characterCreation;
		this.canvas = myData.canvas;
		this.hasCanvas = myData.hasCanvas;
		this.myText.resizeTextForBestFit = myData.resizeTextForBestFit;
		this.scrollingButtonNum = myData.scrollingButtonNum;
		this.agent = myData.agent;
		this.scrollingButtonUnlock = myData.scrollingButtonUnlock;
		this.scrollingButtonItem = myData.scrollingButtonItem;
		this.scrollingButtonTrait = myData.scrollingButtonTrait;
		try
		{
			this.scrollingButtonConfigName = myData.scrollingButtonConfigName;
		}
		catch
		{
		}
		this.scrollingButtonAgentName = myData.scrollingButtonAgentName;
		this.scrollingButtonLevelFeeling = myData.scrollingButtonLevelFeeling;
		base.GetComponent<CanvasGroup>().alpha = (float)myData.canvasGroupAlpha;
		this.myText.text = myData.buttonText;
		this.saveCharacterData = myData.saveCharacterData;
		this.chunkData = myData.chunkData;
		this.levelData = myData.levelData;
		this.campaignData = myData.campaignData;
		this.chunkPackData = myData.chunkPackData;
		if (myData.highlightedSprite == null)
		{
			myData.highlightedSprite = this.gc.mainGUI.scrollingMenuScript.solidObjectButton;
		}
		SpriteState spriteState = default(SpriteState);
		spriteState.highlightedSprite = myData.highlightedSprite;
		this.button.spriteState = spriteState;
		this.DoUpdate(true);
	}

	private void LateUpdate()
	{
		if (this.hasCanvas && !this.canvas.enabled)
		{
			return;
		}
		if (this.gc.gameEventsStarted)
		{
			if (!this.realStarted || !this.didRealStart)
			{
				this.RealStart();
			}
			this.UpdateButtonSize();
		}
	}
}
