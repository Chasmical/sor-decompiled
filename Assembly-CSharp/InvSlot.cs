using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InvSlot : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IEventSystemHandler
{
	private GameController gc;

	public GameResources gr;

	public Transform tr;

	public GameObject go;

	public InvItem item;

	public Agent slotAgent;

	public ObjectReal slotObject;

	public InvDatabase database;

	public Agent agent;

	public ObjectReal objectReal;

	public InvInterface invInterface;

	public Transform invInterfaceTr;

	public MainGUI mainGUI;

	public int slotNumber;

	public int totalSlotNumber;

	public int realTotalSlotNumber;

	public string slotType;

	public string formerSlotType;

	public string slotObjectType;

	public Text itemNameText;

	public Image myImage;

	public Image itemImage;

	public Image backgroundImage2;

	public Selectable mySelectable;

	public Text toolbarNumText;

	public Image toolbarArrowImage;

	public GameObject toolbarNumTextGo;

	public GameObject toolbarArrowImageGo;

	public string formerToolbarNumText;

	private Text itemText;

	private Image draggedImage;

	public static bool autoSort;

	public List<InvItem> curItemList = new List<InvItem>();

	public Agent previousUseItemAgent;

	public string characterSelectType;

	public InvItem previousItem;

	public int previousItemCount;

	public int previousPrice;

	public bool overSlot;

	public bool slotReady;

	public bool leftClickAsRight;

	public byte standardAlpha;

	public byte brightAlpha;

	public byte fadedItemAlpha;

	public byte br;

	public Color32 whiteVisible;

	public Color32 whiteTransparent;

	public Color32 yellowVisible;

	public Color32 yellowTransparent;

	public Sprite invBoxNormal;

	public Sprite invBoxEquipped;

	public Sprite invBoxCanUse;

	public bool slotTypePlayer;

	public bool slotTypeToolbar;

	public bool slotTypeNPCChest;

	public bool slotTypeChest;

	public bool slotTypeUseOn;

	public bool slotTypeCharacterSelect;

	public bool slotTypeQuestItem;

	public Canvas canvas;

	public Texture2D cursorTexture;

	private bool realStarted;

	public bool preventRightClicksSlot;

	private List<InvItem> toolbarItems = new List<InvItem>();

	private List<InvItem> useItems = new List<InvItem>();

	private List<InvItem> nonUseItems = new List<InvItem>();

	private List<InvItem> combineableItems = new List<InvItem>();

	private List<InvItem> nonUseTools = new List<InvItem>();

	private List<InvItem> passiveItems = new List<InvItem>();

	private List<InvItem> consumables = new List<InvItem>();

	private List<InvItem> firstAidItems = new List<InvItem>();

	private List<InvItem> foodItems = new List<InvItem>();

	private List<InvItem> projectileWeapons = new List<InvItem>();

	private List<InvItem> meleeWeapons = new List<InvItem>();

	private List<InvItem> thrownWeapons = new List<InvItem>();

	private List<InvItem> armorItems = new List<InvItem>();

	private List<InvItem> armorHeadItems = new List<InvItem>();

	private List<InvItem> questItems = new List<InvItem>();

	private List<InvItem> junkItems = new List<InvItem>();

	private InvItem blankItem = new InvItem();

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.standardAlpha = 192;
		this.brightAlpha = 224;
		this.fadedItemAlpha = 40;
		this.br = 160;
		this.invInterface = GameObject.FindGameObjectWithTag("Inventory").GetComponent<InvInterface>();
		if (base.gameObject.transform.Find("SlotBackground"))
		{
			this.backgroundImage2 = base.gameObject.transform.Find("SlotBackground").GetComponent<Image>();
		}
		this.myImage = base.GetComponent<Image>();
		this.mySelectable = base.GetComponent<Selectable>();
		this.toolbarNumText = base.transform.Find("ToolbarSlotNum").GetComponent<Text>();
		this.toolbarNumTextGo = this.toolbarNumText.gameObject;
		if (base.transform.Find("ToolbarArrowImage"))
		{
			this.toolbarArrowImage = base.transform.Find("ToolbarArrowImage").GetComponent<Image>();
			this.toolbarArrowImageGo = this.toolbarArrowImage.gameObject;
		}
		this.itemImage = base.gameObject.transform.Find("InvItemIcon").GetComponent<Image>();
		this.itemText = base.gameObject.transform.Find("InvItemCount").GetComponent<Text>();
		try
		{
			this.itemNameText = base.gameObject.transform.Find("ItemName").GetComponent<Text>();
		}
		catch
		{
		}
		this.whiteVisible = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.whiteTransparent = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.fadedItemAlpha);
		this.yellowVisible = new Color32(byte.MaxValue, 237, 0, byte.MaxValue);
		this.yellowTransparent = new Color32(byte.MaxValue, 237, 0, this.fadedItemAlpha);
		if (base.name.Contains("Quest"))
		{
			this.canvas = this.tr.parent.transform.parent.GetComponent<Canvas>();
		}
		else if (base.name == "FakeSlot")
		{
			this.canvas = this.tr.parent.GetComponent<Canvas>();
			if (this.canvas == null)
			{
				this.canvas = this.tr.parent.transform.parent.GetComponent<Canvas>();
			}
		}
		else if (base.name == "CharacterSelectBigSlot" || base.name == "CharacterCreationBigSlot")
		{
			this.canvas = this.tr.parent.transform.parent.GetComponent<Canvas>();
		}
	}

	private void Start()
	{
		base.StartCoroutine(this.YieldUntilMultStart());
	}

	private void OnEnable()
	{
		if (this.gc.loadComplete)
		{
			this.gc.mainGUI.invInterface.DirtySlots();
		}
	}

	public IEnumerator YieldUntilMultStart()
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
		try
		{
			this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
			this.database = this.agent.GetComponent<InvDatabase>();
			this.mainGUI = this.agent.mainGUI;
			this.invInterface = this.agent.mainGUI.invInterface;
		}
		catch
		{
			this.agent = base.transform.GetComponentInParent<WorldSpaceGUI>().agent;
			this.database = this.agent.GetComponent<InvDatabase>();
			this.mainGUI = this.agent.mainGUI;
			this.invInterface = this.agent.mainGUI.invInterface;
		}
		this.invInterfaceTr = this.invInterface.transform;
		this.slotReady = true;
		this.SetupCurItemList();
		if (this.mainGUI.agent.isPlayer == 1)
		{
			this.invBoxNormal = this.gr.gui[43];
			this.invBoxEquipped = this.gr.gui[44];
			this.invBoxCanUse = this.gr.gui[45];
		}
		else
		{
			this.invBoxNormal = this.gr.gui[46];
			this.invBoxEquipped = this.gr.gui[47];
			this.invBoxCanUse = this.gr.gui[48];
		}
		if (this.gc.changeFont)
		{
			Text[] componentsInChildren = this.tr.GetComponentsInChildren<Text>(true);
			foreach (Text text in componentsInChildren)
			{
				this.gc.SetFont(text);
			}
		}
		base.StartCoroutine(this.SetThingsDelay());
	}

	public void RealStartB()
	{
		this.gc = GameController.gameController;
		try
		{
			this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
			this.database = this.agent.GetComponent<InvDatabase>();
			this.mainGUI = this.agent.mainGUI;
			this.invInterface = this.agent.mainGUI.invInterface;
		}
		catch
		{
			this.agent = base.transform.GetComponentInParent<WorldSpaceGUI>().agent;
			this.database = this.agent.GetComponent<InvDatabase>();
			this.mainGUI = this.agent.mainGUI;
			this.invInterface = this.agent.mainGUI.invInterface;
		}
		this.SetupCurItemList();
	}

	private IEnumerator SetThingsDelay()
	{
		yield return null;
		try
		{
			if (this.agent.controllerType != "Keyboard")
			{
				Navigation navigation = this.mySelectable.navigation;
				navigation.mode = Navigation.Mode.None;
				this.mySelectable.navigation = navigation;
			}
			else
			{
				Navigation navigation2 = this.mySelectable.navigation;
				navigation2.mode = Navigation.Mode.None;
				this.mySelectable.navigation = navigation2;
			}
		}
		catch
		{
		}
		if (this.agent.controllerType != "Keyboard")
		{
			this.mySelectable.transition = Selectable.Transition.None;
		}
		yield break;
	}

	public void SetupCurItemList()
	{
		if (this.gc.autoSortInventory)
		{
			InvSlot.autoSort = true;
		}
		else
		{
			InvSlot.autoSort = false;
		}
		if (this.slotType == "Player" || this.slotType == "Toolbar")
		{
			if (InvSlot.autoSort)
			{
				this.curItemList = this.database.sortedItemList;
			}
			else
			{
				this.curItemList = this.database.InvItemList;
			}
		}
		else if (this.slotType == "Usable")
		{
			this.curItemList = this.database.newUsableItemList;
		}
		else
		{
			this.curItemList = this.database.InvItemList;
		}
	}

	public void OnPointerDown(PointerEventData data)
	{
		if (data.button == PointerEventData.InputButton.Left)
		{
			this.ClickInvBox(data, false);
		}
	}

	public void ClickInvBox(PointerEventData data)
	{
		this.ClickInvBox(data, false);
	}

	public void ClickInvBox(PointerEventData data, bool rightClicked)
	{
		if (this.agent == null)
		{
			return;
		}
		if (this.gc.playerControl.cantPressGameplayButtonsP[this.agent.isPlayer - 1] == 0 && this.gc.playerControl.cantPressGameplayButtonsPB[this.agent.isPlayer - 1] == 0 && !this.agent.isHoisting && ((this.gc.playerControl.mouseButtonDown(0) && this.mainGUI.agent.controllerType == "Keyboard" && this.overSlot) || this.mainGUI.agent.controllerType != "Keyboard" || rightClicked) && (!this.mainGUI.showingTarget || this.mainGUI.targetItem != null))
		{
			InvDatabase invDatabase = null;
			InvItem invItem = null;
			if (this.slotType == "Player" || this.slotType == "Toolbar" || this.slotType == "UseOn")
			{
				invDatabase = this.database;
				invItem = this.curItemList[this.slotNumber];
			}
			else if (this.slotType == "Chest" || this.slotType == "NPCChest")
			{
				invDatabase = this.invInterface.chestDatabase;
				invItem = this.invInterface.chestDatabase.InvItemList[this.slotNumber];
			}
			if (this.slotType == "Player" || this.slotType == "Toolbar")
			{
				if (!invItem.CantDrop(this.agent) || ((!(this.agent.controllerType == "Keyboard") || this.mainGUI.targetItem != null) && (!(this.agent.controllerType != "Keyboard") || this.invInterface.draggedInvItem != null)))
				{
					if (this.invInterface.draggedInvItem != null)
					{
						if (invItem.invItemName == null)
						{
							if (this.agent.controllerType == "Keyboard")
							{
								if (this.slotType == "Chest" || this.slotType == "NPCChest")
								{
									if ((this.invInterface.draggedInvItem.isWeapon && this.invInterface.draggedInvItem.equipped) || (invItem.isWeapon && invItem.equipped))
									{
										this.database.UnequipWeapon();
									}
									if ((this.invInterface.draggedInvItem.isArmor && this.invInterface.draggedInvItem.equipped) || (invItem.isArmor && invItem.equipped))
									{
										this.database.UnequipArmor();
									}
									if ((this.invInterface.draggedInvItem.isArmorHead && this.invInterface.draggedInvItem.equipped) || (invItem.isArmorHead && invItem.equipped))
									{
										this.database.UnequipArmorHead();
									}
								}
								if (this.slotNumber >= 20)
								{
									this.invInterface.draggedInvItem.autoSortToolbarSlot = this.slotNumber - 20;
								}
								else
								{
									this.invInterface.draggedInvItem.autoSortToolbarSlot = -1;
								}
								this.invInterface.draggedInvItem.agent = this.agent;
								this.invInterface.draggedInvItem.database = this.agent.inventory;
								if (this.invInterface.draggedInvItem.invItemName == "Money" && invDatabase.money == invDatabase.moneyEmpty)
								{
									invDatabase.money = this.invInterface.draggedInvItem;
								}
								if (InvSlot.autoSort)
								{
									invDatabase.AddItemAtEmptySlot(this.invInterface.draggedInvItem, true, true);
								}
								else
								{
									invDatabase.AddItem(this.invInterface.draggedInvItem, this.slotNumber, true);
								}
								this.invInterface.justPressedAttackOnInterface = true;
								this.invInterface.HideDraggedItem();
								this.invInterface.HideTooltip();
								this.invInterface.HideCursorText();
							}
						}
						else if (this.slotType != "Toolbar")
						{
							if (InvSlot.autoSort)
							{
								int i;
								for (i = 0; i < this.database.InvItemList.Count; i++)
								{
									if (invItem == this.database.InvItemList[i])
									{
										break;
									}
								}
								if (this.agent.controllerType != "Keyboard")
								{
									if (this.invInterface.draggedInvItem.CombineItems(invItem, i, "Combine", this.agent))
									{
										this.invInterface.HideTooltip();
										this.invInterface.HideCursorText();
									}
									else
									{
										this.gc.audioHandler.Play(this.agent, "CantDo");
									}
								}
								else
								{
									this.gc.audioHandler.Play(this.agent, "CantDo");
								}
							}
							else if (this.agent.controllerType != "Keyboard")
							{
								if (this.invInterface.draggedInvItem.CombineItems(invItem, this.slotNumber, "Combine", this.agent))
								{
									this.invInterface.HideTooltip();
									this.invInterface.HideCursorText();
								}
								else
								{
									this.gc.audioHandler.Play(this.agent, "CantDo");
								}
							}
						}
						else if (invItem.invItemName != null)
						{
							if (!invDatabase.MoveItemFromToolbar(this.slotNumber))
							{
								invDatabase.PlayerFullResponse(this.agent);
							}
							else
							{
								invItem.autoSortToolbarSlot = -1;
								if (this.slotNumber >= 20)
								{
									this.invInterface.draggedInvItem.autoSortToolbarSlot = this.slotNumber - 20;
								}
								this.invInterface.draggedInvItem.agent = this.agent;
								this.invInterface.draggedInvItem.database = this.agent.inventory;
								if (this.invInterface.draggedInvItem.invItemName == "Money" && invDatabase.money == invDatabase.moneyEmpty)
								{
									invDatabase.money = this.invInterface.draggedInvItem;
								}
								if (InvSlot.autoSort)
								{
									invDatabase.AddItemAtEmptySlot(this.invInterface.draggedInvItem, true, true);
								}
								else
								{
									invDatabase.AddItem(this.invInterface.draggedInvItem, this.slotNumber, true);
								}
								this.invInterface.justPressedAttackOnInterface = true;
								this.invInterface.HideDraggedItem();
								this.invInterface.HideTooltip();
								this.invInterface.HideCursorText();
							}
						}
						if (this.mainGUI.CanSpeedUp())
						{
							this.gc.mainTimeScale = this.gc.selectedTimeScale;
						}
					}
					else if (invItem.invItemName != null)
					{
						if (this.mainGUI.targetItem != null)
						{
							if (this.mainGUI.targetItem.CombineItems(invItem, this.slotNumber, "Combine", this.agent))
							{
								this.invInterface.HideTooltip();
								this.invInterface.HideCursorText();
							}
							else
							{
								this.gc.audioHandler.Play(this.agent, "CantDo");
							}
						}
						else if (Input.GetKey("left shift") || Input.GetKey("left alt"))
						{
							if (this.slotType != "Chest" && this.slotType != "NPCChest")
							{
								InvItem invItem2;
								if (InvSlot.autoSort)
								{
									invItem2 = this.database.sortedItemList[this.slotNumber];
								}
								else
								{
									invItem2 = invDatabase.InvItemList[this.slotNumber];
								}
								if (invItem2 != null)
								{
									if (Input.GetKey("left shift"))
									{
										invDatabase.DropItem(invItem2);
									}
									else if (invItem2.CanSplitStack())
									{
										invDatabase.DropItemAmount(invItem2, invItem2.invItemCount / 2);
									}
									else
									{
										invDatabase.DropItem(invItem2);
									}
								}
								this.invInterface.HideTooltip();
								if (!this.agent.worldSpaceGUI.openedObjectButtons)
								{
									if (!this.agent.isOperating)
									{
										goto IL_09D2;
									}
								}
								try
								{
									base.StartCoroutine(this.agent.worldSpaceGUI.interactionObject.GetComponent<PlayfieldObject>().ServerSaysStopOperating());
								}
								catch
								{
									try
									{
										base.StartCoroutine(this.agent.interactionHelper.interactionObjectReal.GetComponent<PlayfieldObject>().ServerSaysStopOperating());
									}
									catch
									{
										try
										{
											base.StartCoroutine(this.agent.interactionHelper.interactionObject.GetComponent<ObjectSprite>().playFieldObject.ServerSaysStopOperating());
										}
										catch
										{
										}
									}
								}
								try
								{
									this.agent.worldSpaceGUI.interactionObject.GetComponent<PlayfieldObject>().StopInteraction();
								}
								catch
								{
									try
									{
										this.agent.interactionHelper.interactionObjectReal.GetComponent<PlayfieldObject>().StopInteraction();
									}
									catch
									{
										try
										{
											this.agent.interactionHelper.interactionObject.GetComponent<ObjectSprite>().playFieldObject.StopInteraction();
										}
										catch
										{
										}
									}
								}
							}
							IL_09D2:;
						}
						else if (!this.mainGUI.agent.dead && !this.gc.mainGUI.openedQuestSheet && ((!invItem.stackable && !invItem.stackableContents) || invItem.itemType == "WeaponProjectile" || invItem.itemType == "WeaponMelee"))
						{
							this.invInterface.ShowDraggedItem(invItem);
							this.invInterface.HideTooltip();
							this.invInterface.HideCursorText();
							if (InvSlot.autoSort)
							{
								invDatabase.DestroyItem(this.database.sortedItemList[this.slotNumber], false);
							}
							else
							{
								invDatabase.DestroyItem(this.slotNumber, false);
							}
						}
						else if (!this.mainGUI.agent.dead && !this.gc.mainGUI.openedQuestSheet)
						{
							InvItem invItem3 = new InvItem();
							invItem3.invItemName = invItem.invItemName;
							if (invItem.invItemCount == 1)
							{
								invItem3.chunks = invItem.chunks;
							}
							invItem3.invItemCount = 1;
							invItem3.contents = invItem.contents;
							invItem3.SetupDetails(true);
							this.invInterface.ShowDraggedItem(invItem3);
							this.invInterface.HideTooltip();
							this.invInterface.HideCursorText();
							if (InvSlot.autoSort)
							{
								invDatabase.SubtractFromItemCount(this.database.sortedItemList[this.slotNumber], 1, false);
							}
							else
							{
								invDatabase.SubtractFromItemCount(this.slotNumber, 1, false);
							}
						}
					}
					else if (this.invInterface.draggedInvItem != null)
					{
						this.gc.audioHandler.Play(this.agent, "CantDo");
					}
				}
			}
			else if (this.slotType == "UseOn" && this.invInterface.draggedInvItem == null)
			{
				if (Input.GetKey("left shift"))
				{
					if (this.item != null && !this.item.CantDrop(this.agent))
					{
						invDatabase.DropItem(this.database.newUsableItemList[this.slotNumber]);
						this.invInterface.HideTooltip();
						if (!this.agent.worldSpaceGUI.openedObjectButtons)
						{
							if (!this.agent.isOperating)
							{
								goto IL_0C9B;
							}
						}
						try
						{
							base.StartCoroutine(this.agent.worldSpaceGUI.interactionObject.GetComponent<PlayfieldObject>().ServerSaysStopOperating());
						}
						catch
						{
						}
						try
						{
							this.agent.worldSpaceGUI.interactionObject.GetComponent<PlayfieldObject>().StopInteraction();
						}
						catch
						{
						}
					}
					IL_0C9B:;
				}
				else
				{
					this.UseOnSlot();
				}
			}
			else if (this.slotType == "Chest" && this.invInterface.draggedInvItem == null)
			{
				this.leftClickAsRight = true;
				this.rightClickSlot();
				this.leftClickAsRight = false;
			}
			else if (this.slotType == "NPCChest" && this.invInterface.draggedInvItem == null)
			{
				this.BuyItem();
			}
			else if (this.slotType == "CharacterSelect" && Cursor.visible)
			{
				bool flag = false;
				if (this.slotNumber >= 32 && (this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32] == string.Empty || this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32] == null))
				{
					this.gc.mainGUI.ShowCharacterCreation(null, this.agent.gc.playerAgent, this.slotNumber);
					flag = true;
				}
				if (!flag)
				{
					if (this.agent.mainGUI.characterSelectScript.selectedInvSlot[0] == this)
					{
						this.agent.mainGUI.characterSelectScript.AcceptChoice();
					}
					else
					{
						this.agent.mainGUI.characterSelectScript.SetupSlotAgent(48, this.characterSelectType, this.agent);
						if (this.characterSelectType != string.Empty && this.characterSelectType != null)
						{
							this.agent.mainGUI.characterSelectScript.slotAgentAnimator[this.agent.isPlayer - 1].Play("SlotAgentUp", 0, 0f);
						}
						if (this.agent.mainGUI.characterSelectScript.choiceAccepted[this.agent.isPlayer - 1])
						{
							this.agent.mainGUI.characterSelectScript.UnAcceptChoice(this.agent.isPlayer - 1);
						}
						else if (this.characterSelectType != string.Empty && this.characterSelectType != null)
						{
							this.gc.audioHandler.PlayMust(this.agent, "MenuMove");
						}
					}
				}
			}
		}
	}

	public void OnPointerEnter(PointerEventData data)
	{
		if (this.gc.loadComplete && this.agent != null && this.agent.controllerType == "Keyboard")
		{
			if (this.invInterface.onPlayer2QuestSheet())
			{
				return;
			}
			this.EnteredSlot();
		}
	}

	public void EnteredSlot()
	{
		if (this.slotType == "Player" || this.slotType == "UseOn")
		{
			if (!this.mainGUI.interfaceAnimPlaying && this.item != null)
			{
				this.invInterface.ShowTooltip(this.invInterface.Slots[this.slotNumber].GetComponent<RectTransform>().localPosition, this);
			}
		}
		else if (this.slotType == "Toolbar")
		{
			if (this.item != null)
			{
				this.invInterface.ShowTooltip(this.invInterface.Slots[this.slotNumber].GetComponent<RectTransform>().localPosition, this);
			}
		}
		else if (this.slotType == "Chest" || this.slotType == "NPCChest")
		{
			if (this.item != null)
			{
				this.invInterface.ShowTooltip(this.invInterface.Slots[this.slotNumber].GetComponent<RectTransform>().localPosition, this);
			}
		}
		else if (this.slotType == "QuestItem")
		{
			if (!this.mainGUI.interfaceAnimPlaying)
			{
				bool flag = false;
				if (this.item != null && this.item.invItemName != string.Empty && this.item.invItemName != null)
				{
					this.invInterface.ShowTooltip(this.invInterface.Slots[this.slotNumber].GetComponent<RectTransform>().localPosition, this);
					flag = true;
				}
				if (!flag)
				{
					if (this.slotAgent != null)
					{
						this.invInterface.ShowCursorText(this.slotAgent.agentRealName);
					}
					else if (this.slotObject != null)
					{
						this.invInterface.ShowCursorText(this.slotObject.objectRealRealName);
					}
				}
			}
		}
		else if (this.slotType == "CharacterSelect" && !this.mainGUI.interfaceAnimPlaying)
		{
			if (this.slotNumber >= 32)
			{
				if (this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32] == string.Empty || this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32] == null)
				{
					if (this.gc.freeVersion)
					{
						this.invInterface.ShowCursorText(this.gc.nameDB.GetName("CharacterCreation", "Interface"), "SteamOnly");
					}
					else
					{
						this.invInterface.ShowCursorText(this.gc.nameDB.GetName("ClickToCreateCharacter", "Interface"));
					}
				}
				else
				{
					bool flag2 = false;
					if (this.gc.multiplayerMode && !this.gc.sessionDataBig.passwordProtection && !Input.GetMouseButtonDown(1) && this.gc.sessionDataBig.customCharacterSlotsDetails[this.slotNumber - 32] != null)
					{
						flag2 = this.gc.sessionDataBig.customCharacterSlotsDetails[this.slotNumber - 32].exceededPoints;
					}
					if (this.gc.multiplayerMode && flag2 && !this.gc.debugMode)
					{
						this.invInterface.ShowCursorText(this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32], "OnlyPasswordProtected");
					}
					else if (this.gc.freeVersion)
					{
						this.invInterface.ShowCursorText(this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32], "SteamOnly");
					}
					else
					{
						this.invInterface.ShowCursorText(this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32], "RightClickToChangeCharacter");
						if (Input.GetMouseButtonDown(1))
						{
							this.gc.mainGUI.ShowCharacterCreation(null, this.agent.gc.playerAgent, this.slotNumber);
							base.StartCoroutine(this.PreventRightClicksSlot());
						}
					}
				}
			}
			else if (this.characterSelectType != string.Empty && this.characterSelectType != null)
			{
				if (this.gc.freeVersion && !this.gc.mainGUI.characterSelectScript.unlockedInFreeVersion.Contains(this.characterSelectType))
				{
					this.invInterface.ShowCursorText(this.gc.nameDB.GetName(this.characterSelectType, "Agent"), "SteamOnlyShort");
				}
				else if (!this.gc.freeVersion && !this.gc.unlocks.IsUnlocked(this.characterSelectType, "Agent"))
				{
					this.invInterface.ShowCursorText(this.gc.nameDB.GetName(this.characterSelectType, "Agent"), "ClickForRequirements");
				}
				else
				{
					this.invInterface.ShowCursorText(this.gc.nameDB.GetName(this.characterSelectType, "Agent"));
				}
			}
		}
		if ((this.slotType == "Player" || this.slotType == "UseOn" || this.slotType == "Toolbar") && this.mainGUI.targetItem != null && this.item != null)
		{
			if (this.mainGUI.targetItem.CombineItems(this.item, this.slotNumber, string.Empty, this.agent))
			{
				this.invInterface.cursorHighlight = true;
			}
			else
			{
				this.invInterface.cursorHighlight = false;
			}
		}
		if (this.item == null)
		{
			this.invInterface.HideTooltip();
		}
		foreach (InvSlot invSlot in this.invInterface.Slots)
		{
			invSlot.overSlot = false;
		}
		this.overSlot = true;
	}

	public void OnPointerExit(PointerEventData data)
	{
		if (this.invInterface.onPlayer2QuestSheet())
		{
			return;
		}
		this.ExitSlot();
	}

	public void ExitSlot()
	{
		if (this.mainGUI == null)
		{
			return;
		}
		if (this.slotType == "Player" || this.slotType == "Toolbar" || this.slotType == "UseOn" || this.slotType == "QuestItem")
		{
			if (this.item != null || this.slotAgent != null || this.slotObject != null)
			{
				this.invInterface.HideTooltip();
				this.invInterface.HideCursorText();
			}
			if (this.mainGUI.targetItem != null)
			{
				this.invInterface.cursorHighlight = false;
			}
		}
		else if (this.slotType == "Chest" || this.slotType == "NPCChest")
		{
			if (this.item != null)
			{
				this.invInterface.HideTooltip();
				this.invInterface.HideCursorText();
			}
		}
		else if (this.slotType == "CharacterSelect")
		{
			this.invInterface.HideCursorText();
		}
		this.overSlot = false;
	}

	public void OnDrag(PointerEventData data)
	{
	}

	public void SetColor()
	{
		InvDatabase invDatabase = null;
		if (this.slotType == "Player" || this.slotType == "Toolbar" || this.slotType == "UseOn")
		{
			invDatabase = this.database;
		}
		else if (this.slotType == "Chest" || this.slotType == "NPCChest")
		{
			invDatabase = this.invInterface.chestDatabase;
		}
		if (this.agent.outOfControl)
		{
			this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
			this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.fadedItemAlpha);
			this.myImage.sprite = this.invBoxNormal;
			this.itemText.color = this.whiteTransparent;
		}
		else if (this.invInterface.draggedInvItem != null && (this.slotType == "Player" || this.slotType == "Toolbar" || this.slotType == "Chest" || this.slotType == "NPCChest"))
		{
			if (this.curItemList[this.slotNumber].invItemName != null)
			{
				if (this.slotType == "Toolbar" && this.mainGUI.openedInventory)
				{
					this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
					this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
					this.myImage.sprite = this.invBoxNormal;
					if (this.itemText.color != Color.red)
					{
						this.itemText.color = this.whiteVisible;
					}
				}
				else if (this.invInterface.draggedInvItem.CombineItems(this.curItemList[this.slotNumber], this.slotNumber, string.Empty, this.agent) && this.slotType != "NPCChest" && this.agent.controllerType != "Keyboard")
				{
					this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
					this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
					this.myImage.sprite = this.invBoxCanUse;
					if (this.itemText.color != Color.red)
					{
						this.itemText.color = this.whiteVisible;
					}
					if (this.slotType == "Player" && this.invInterface.draggedInvItem.invItemName == "PortableSellOMatic")
					{
						this.toolbarNumTextGo.SetActive(true);
						int num = this.agent.determineMoneyCostSelling(this.item, this.item.itemValue, "PortableSellOMatic");
						this.toolbarNumText.text = "$" + num;
						this.toolbarArrowImageGo.SetActive(false);
					}
					else if (this.slotType == "Player" && this.invInterface.draggedInvItem.invItemName == "BombMaker")
					{
						if (this.item.invItemName == "BombMaker")
						{
							this.toolbarNumTextGo.SetActive(false);
						}
						else
						{
							this.toolbarNumTextGo.SetActive(true);
							int num2 = this.agent.determineMoneyCost(this.item, this.item.itemValue, "BombMaker");
							this.toolbarNumText.text = num2.ToString();
							this.toolbarArrowImageGo.SetActive(false);
						}
					}
				}
				else if (this.slotType != "NPCChest")
				{
					this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
					this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.fadedItemAlpha);
					this.myImage.sprite = this.invBoxNormal;
					this.itemText.color = this.whiteTransparent;
					if (this.slotType == "Player" && this.agent.controllerType != "Keyboard")
					{
						this.toolbarNumTextGo.SetActive(false);
						if (this.invInterface.draggedInvItem.invItemName == "PortableSellOMatic" || this.invInterface.draggedInvItem.invItemName == "BombMaker")
						{
							this.toolbarArrowImageGo.SetActive(false);
						}
					}
				}
			}
			else if (this.curItemList[this.realTotalSlotNumber].invItemName == null && this.slotType != "NPCChest")
			{
				if (this.agent.controllerType != "Keyboard")
				{
					this.toolbarNumTextGo.SetActive(false);
				}
				this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
				this.myImage.sprite = this.invBoxNormal;
			}
			else if (this.slotType == "Player" && this.agent.controllerType != "Keyboard" && this.slotType != "NPCChest")
			{
				this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
				this.toolbarNumTextGo.SetActive(false);
				if (this.invInterface.draggedInvItem.invItemName == "PortableSellOMatic" || this.invInterface.draggedInvItem.invItemName == "BombMaker")
				{
					this.toolbarArrowImageGo.SetActive(false);
				}
			}
			else if (this.slotType == "NPCChest")
			{
				this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
			}
			else
			{
				if (this.overSlot)
				{
					this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
				}
				else
				{
					this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
				}
				this.myImage.sprite = this.invBoxNormal;
				if (this.itemText.color != Color.red)
				{
					this.itemText.color = this.whiteVisible;
				}
			}
			if (this.mainGUI.curSelected == this.mySelectable && this.agent.controllerType != "Keyboard")
			{
				this.invInterface.OnSelectionBox(this.slotType, this.tr.position);
			}
		}
		else if (this.mainGUI.targetItem != null && (this.slotType == "Player" || this.slotType == "Toolbar" || this.slotType == "Chest" || this.slotType == "NPCChest"))
		{
			if (this.curItemList[this.slotNumber].invItemName != null && this.mainGUI.targetItem.itemType == "Combine")
			{
				if (this.mainGUI.targetItem.CombineItems(this.curItemList[this.slotNumber], this.slotNumber, string.Empty, this.agent) && this.slotType != "NPCChest")
				{
					this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
					this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
					this.myImage.sprite = this.invBoxCanUse;
					if (this.itemText.color != Color.red)
					{
						this.itemText.color = this.whiteVisible;
					}
					if (this.mainGUI.targetItem.invItemName == "PortableSellOMatic" && this.slotType != "NPCChest" && this.slotType != "Chest")
					{
						this.toolbarNumTextGo.SetActive(true);
						int num3 = this.agent.determineMoneyCostSelling(this.item, this.item.itemValue, "PortableSellOMatic");
						this.toolbarNumText.text = "$" + num3;
					}
					else if (this.mainGUI.targetItem.invItemName == "BombMaker" && this.slotType != "NPCChest" && this.slotType != "Chest")
					{
						if (this.item.invItemName == "BombMaker")
						{
							this.toolbarNumTextGo.SetActive(false);
						}
						else
						{
							this.toolbarNumTextGo.SetActive(true);
							int num4 = this.agent.determineMoneyCost(this.item, this.item.itemValue, "BombMaker");
							this.toolbarNumText.text = num4.ToString();
						}
					}
				}
				else if ((!(this.slotType == "Toolbar") || this.mainGUI.openedInventory) && this.slotType != "NPCChest")
				{
					this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
					this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.fadedItemAlpha);
					this.myImage.sprite = this.invBoxNormal;
					this.itemText.color = this.whiteTransparent;
					if (this.mainGUI.targetItem.invItemName == "PortableSellOMatic" || this.mainGUI.targetItem.invItemName == "BombMaker")
					{
						this.toolbarNumTextGo.SetActive(false);
					}
				}
			}
			else if (this.curItemList[this.slotNumber].invItemName == null && this.mainGUI.targetItem.itemType == "Combine")
			{
				this.toolbarNumTextGo.SetActive(false);
				this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
				this.myImage.sprite = this.invBoxNormal;
			}
			else if (this.slotType == "NPCChest")
			{
				this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
			}
			else
			{
				if (this.overSlot)
				{
					this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
				}
				else
				{
					this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
				}
				this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
				this.myImage.sprite = this.invBoxNormal;
				if (this.itemText.color != Color.red)
				{
					this.itemText.color = this.whiteVisible;
				}
				if (this.slotType == "Toolbar" && (this.mainGUI.targetItem.invItemName == "PortableSellOMatic" || this.mainGUI.targetItem.invItemName == "BombMaker"))
				{
					this.toolbarNumTextGo.SetActive(false);
				}
			}
			if (this.mainGUI.curSelected == this.mySelectable && this.agent.controllerType != "Keyboard")
			{
				this.invInterface.OnSelectionBox(this.slotType, this.tr.position);
			}
		}
		else if (this.slotType == "UseOn" && this.database.newUsableItemList[this.slotNumber].invItemName != null)
		{
			try
			{
				if (this.objectReal.UseItemOnObject(this.item, this.slotNumber, string.Empty, this.invInterface.useOnType))
				{
					this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
					this.myImage.sprite = this.invBoxCanUse;
					this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
					if (this.itemText.color != Color.red)
					{
						this.itemText.color = this.whiteVisible;
					}
				}
				else
				{
					this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
					this.myImage.sprite = this.invBoxNormal;
					this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.fadedItemAlpha);
					this.itemText.color = this.whiteTransparent;
					this.toolbarNumTextGo.SetActive(false);
				}
			}
			catch
			{
				if (this.agent.interactionHelper.interactionAgent != null)
				{
					if (this.agent.interactionHelper.interactionAgent.UseItemOnObject(this.item, this.slotNumber, string.Empty, this.invInterface.useOnType))
					{
						this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
						this.myImage.sprite = this.invBoxCanUse;
						this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
						if (this.itemText.color != Color.red)
						{
							this.itemText.color = this.whiteVisible;
						}
					}
					else
					{
						this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
						this.myImage.sprite = this.invBoxNormal;
						this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.fadedItemAlpha);
						this.itemText.color = this.whiteTransparent;
					}
				}
			}
			if (this.mainGUI.curSelected == this.mySelectable && this.agent.controllerType != "Keyboard")
			{
				this.invInterface.OnSelectionBox(this.slotType, this.tr.position);
			}
		}
		else if (this.slotType == "NPCChest")
		{
			if (this.overSlot)
			{
				this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
			}
			else
			{
				this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
			}
			this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			if (this.item != null && ((this.item.questItem && !this.item.questItemCanBuy) || this.item.invItemName == "Money" || this.item.itemValue == 0))
			{
				this.myImage.color = new Color32(this.br, 0, this.br, this.standardAlpha);
				this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.fadedItemAlpha);
			}
			this.myImage.sprite = this.invBoxNormal;
			if (this.mainGUI.curSelected == this.mySelectable && this.agent.controllerType != "Keyboard")
			{
				this.invInterface.OnSelectionBox(this.slotType, this.tr.position);
			}
		}
		else if (this.slotType == "QuestItem")
		{
			this.myImage.color = new Color32(192, 192, 192, 128);
			this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			if (this.mainGUI.curSelected == this.mySelectable && this.agent.controllerType != "Keyboard")
			{
				this.invInterface.OnSelectionBox(this.slotType, this.tr.position);
			}
			else if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				if (this.gc.playerAgent2.mainGUI.curSelected == this.mySelectable)
				{
					this.gc.playerAgent2.mainGUI.invInterface.OnSelectionBox(this.slotType, this.tr.position);
				}
				else if (this.gc.fourPlayerMode)
				{
					if (this.gc.playerAgent3.mainGUI.curSelected == this.mySelectable)
					{
						this.gc.playerAgent3.mainGUI.invInterface.OnSelectionBox(this.slotType, this.tr.position);
					}
					else if (this.gc.playerAgent4.mainGUI.curSelected == this.mySelectable)
					{
						this.gc.playerAgent4.mainGUI.invInterface.OnSelectionBox(this.slotType, this.tr.position);
					}
				}
			}
		}
		else if (this.slotType == "CharacterSelect")
		{
			this.myImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, this.standardAlpha);
			this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				if (this.gc.playerAgent2.mainGUI.curSelected == this.mySelectable)
				{
					this.gc.playerAgent2.mainGUI.invInterface.OnSelectionBox(this.slotType, this.tr.position);
					if (this.gc.playerAgent2.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent2.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP2"))
					{
						this.gc.playerAgent2.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP2", -1, 0f);
					}
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.gc.playerAgent3.mainGUI.curSelected == this.mySelectable)
					{
						this.gc.playerAgent3.mainGUI.invInterface.OnSelectionBox(this.slotType, this.tr.position);
						if (this.gc.playerAgent3.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent3.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP3"))
						{
							this.gc.playerAgent3.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP3", -1, 0f);
						}
					}
					if (this.gc.playerAgent4.mainGUI.curSelected == this.mySelectable)
					{
						this.gc.playerAgent4.mainGUI.invInterface.OnSelectionBox(this.slotType, this.tr.position);
						if (this.gc.playerAgent4.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent4.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP4"))
						{
							this.gc.playerAgent4.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP4", -1, 0f);
						}
					}
				}
			}
			if (this.gc.playerAgent.mainGUI.curSelected == this.mySelectable)
			{
				this.gc.playerAgent.mainGUI.invInterface.OnSelectionBox(this.slotType, this.tr.position);
				if (this.gc.playerAgent.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP1"))
				{
					this.gc.playerAgent.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP1", -1, 0f);
				}
			}
		}
		else
		{
			if (this.overSlot)
			{
				this.myImage.color = new Color32(0, this.br, this.br, this.standardAlpha);
			}
			else
			{
				this.myImage.color = new Color32(this.br, this.br, this.br, this.standardAlpha);
			}
			this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			this.myImage.sprite = this.invBoxNormal;
			if (this.itemText.color != Color.red)
			{
				this.itemText.color = this.whiteVisible;
			}
			if (this.slotType == "Player")
			{
				this.toolbarNumTextGo.SetActive(false);
				if (this.agent.controllerType != "Keyboard" && this.slotNumber > 19 && this.slotNumber < 24)
				{
					if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
					{
						this.toolbarArrowImageGo.SetActive(true);
					}
					else
					{
						this.toolbarArrowImageGo.SetActive(false);
					}
				}
			}
			else if (this.slotType == "Toolbar" && this.agent.controllerType == "Keyboard")
			{
				if (!this.gc.fourPlayerMode || !this.mainGUI.fourPlayerNoToolbar)
				{
					this.toolbarNumTextGo.SetActive(true);
					this.toolbarNumText.text = string.Empty + (this.slotNumber - 19);
				}
				else
				{
					this.toolbarNumTextGo.SetActive(false);
				}
			}
			if (this.mainGUI.curSelected == this.mySelectable && this.agent.controllerType != "Keyboard")
			{
				this.invInterface.OnSelectionBox(this.slotType, this.tr.position);
			}
		}
		if (invDatabase != null && (this.slotType == "Player" || this.slotType == "Toolbar") && this.curItemList[this.slotNumber].equipped)
		{
			this.myImage.color = new Color32(byte.MaxValue, 0, 0, byte.MaxValue);
			if (this.invInterface.draggedInvItem == null)
			{
				this.myImage.sprite = this.invBoxEquipped;
			}
			if (this.mainGUI.curSelected == this.mySelectable && this.agent.controllerType != "Keyboard")
			{
				this.invInterface.OnSelectionBox(this.slotType, this.tr.position);
			}
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.playerAgent2.mainGUI.curSelected == this.mySelectable && this.gc.playerAgent2.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent2.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP2"))
			{
				this.gc.playerAgent2.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP2", -1, 0f);
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.playerAgent3.mainGUI.curSelected == this.mySelectable && this.gc.playerAgent3.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent3.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP3"))
				{
					this.gc.playerAgent3.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP3", -1, 0f);
				}
				if (this.gc.playerAgent4.mainGUI.curSelected == this.mySelectable && this.gc.playerAgent4.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent4.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP4"))
				{
					this.gc.playerAgent4.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP4", -1, 0f);
				}
			}
			if (this.gc.playerAgent.mainGUI.curSelected == this.mySelectable && this.gc.playerAgent.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP1"))
			{
				this.gc.playerAgent.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP1", -1, 0f);
			}
		}
		else if (this.gc.playerAgent.mainGUI.curSelected == this.mySelectable && this.gc.playerAgent.mainGUI.invInterface.selectionBoxMainCanvas.enabled && !this.gc.playerAgent.mainGUI.invInterface.selectionBoxAnimator.GetCurrentAnimatorStateInfo(0).IsName("SelectionBoxP1"))
		{
			this.gc.playerAgent.mainGUI.invInterface.selectionBoxAnimator.Play("SelectionBoxP1", -1, 0f);
		}
	}

	public void UseSlot()
	{
		if (!this.agent.inventory.HasItem(this.item.invItemName))
		{
			return;
		}
		if (this.item.isWeapon)
		{
			if (!this.item.equipped)
			{
				this.database.EquipWeapon(this.item);
				if (this.slotNumber < this.database.playerInvSlots && (!(this.item.itemType == "WeaponProjectile") || !this.agent.statusEffects.hasTrait("CantUseGuns")) && (!this.agent.statusEffects.hasTrait("CantUseWeapons") || this.item.Categories.Contains("NonViolent")) && (!this.agent.statusEffects.hasTrait("CantUseWeapons2") || !this.item.isWeapon) && (!this.agent.statusEffects.hasTrait("CantAttack") || !this.item.isWeapon) && (!this.agent.statusEffects.hasTrait("AttacksOneDamage") || !this.item.isWeapon) && this.curItemList[this.slotNumber].invItemName == null)
				{
					this.invInterface.HideTooltip();
				}
			}
			else
			{
				this.database.UnequipWeapon();
				this.database.EquipWeapon(this.database.fist);
			}
		}
		else if (this.item.isArmor)
		{
			if (!this.item.equipped)
			{
				this.database.EquipArmor(this.item);
			}
			else
			{
				this.database.UnequipArmor();
			}
		}
		else if (this.item.isArmorHead)
		{
			if (!this.item.equipped)
			{
				this.database.EquipArmorHead(this.item);
			}
			else
			{
				this.database.UnequipArmorHead();
			}
		}
		else if (this.item.itemType == "Consumable" || this.item.Categories.Contains("Usable") || this.item.itemType == "Food")
		{
			this.item.UseItem();
			if (this.curItemList[this.slotNumber].invItemName == null)
			{
				this.invInterface.HideTooltip();
			}
			this.invInterface.DirtySlotsMoreTime();
		}
		else if (this.item.itemType == "Combine")
		{
			this.gc.audioHandler.Play(this.agent, "BeginCombine");
			if (this.mainGUI.agent.controllerType == "Keyboard")
			{
				this.invInterface.ShowTarget(this.item);
			}
			else
			{
				this.invInterface.CombineItem(this.item, this.slotNumber);
			}
		}
		if (this.invInterface.tooltip.gameObject.activeSelf)
		{
			base.StartCoroutine(this.invInterface.SwitchTooltip(this));
		}
	}

	public void UseOnSlot()
	{
		if (this.item != null)
		{
			try
			{
				if (this.objectReal.UseItemOnObject(this.item, this.slotNumber, "Combine", this.invInterface.useOnType))
				{
					this.invInterface.HideTooltip();
					this.invInterface.HideCursorText();
					this.agent.mainGUI.preventClicks = true;
				}
			}
			catch
			{
				if (this.agent.interactionHelper.interactionAgent.UseItemOnObject(this.item, this.slotNumber, "Combine", this.invInterface.useOnType))
				{
					this.invInterface.HideTooltip();
					this.invInterface.HideCursorText();
					this.agent.mainGUI.preventClicks = true;
				}
			}
		}
	}

	public bool rightClickSlot()
	{
		if (!this.canvas.enabled)
		{
			return false;
		}
		if (this.gc.playerControl.mouseButtonDown(1) && this.gc.playerControl.cantRightClick && this.agent.isPlayer == 1 && Time.timeScale > 0f)
		{
			return false;
		}
		if (this.agent != null && this.agent.isHoisting)
		{
			return false;
		}
		if (this.slotReady)
		{
			if ((this.gc.playerControl.mouseButtonDown(1) || this.leftClickAsRight) && this.mainGUI.agent.controllerType == "Keyboard" && this.mainGUI.openedItemButtons && this.invInterface.itemButtonSlot == this.slotNumber && (this.slotType == "Player" || this.slotType == "Toolbar") && !this.invInterface.preventRightClicks)
			{
				return true;
			}
			if ((this.slotType == "Player" || this.slotType == "Toolbar" || (this.agent.controllerType != "Keyboard" && this.slotType == "UseOn")) && !this.invInterface.preventRightClicks)
			{
				if ((this.gc.playerControl.mouseButtonDown(1) || this.leftClickAsRight) && this.mainGUI.agent.controllerType == "Keyboard" && this.overSlot && this.invInterface.draggedInvItem == null && this.curItemList[this.slotNumber].invItemName != null)
				{
					this.UseSlot();
					return true;
				}
				if (this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.controllerType == "Gamepad" && this.gc.mainGUI.interfaceAnimsPlaying == 0 && this.overSlot && !this.invInterface.transparentInventory && this.mySelectable == this.mainGUI.curSelected && !this.mainGUI.invInterface.justPressedInteract)
				{
					if (this.mainGUI.invInterface.draggedInvItem != null)
					{
						this.ClickInvBox(null);
					}
					else if (this.slotType == "UseOn")
					{
						if (this.database.newUsableItemList[this.slotNumber].invItemName != null)
						{
							this.UseOnSlot();
						}
					}
					else if (this.curItemList[this.slotNumber].invItemName != null)
					{
						this.UseSlot();
					}
				}
				else if (this.mainGUI.openedInventory && (this.gc.playerControl.pressedAttack[this.mainGUI.agent.isPlayer - 1] || this.gc.playerControl.pressedSpecialAbility[this.mainGUI.agent.isPlayer - 1]) && this.mainGUI.agent.controllerType == "Gamepad" && this.overSlot && !this.invInterface.transparentInventory && this.mySelectable == this.mainGUI.curSelected && !this.mainGUI.invInterface.justPressedAttackOnInterface)
				{
					InvItem invItem = null;
					if (this.mainGUI.invInterface.draggedInvItem == null)
					{
						if (this.slotType == "UseOn")
						{
							if (this.database.newUsableItemList[this.slotNumber].invItemName != null)
							{
							}
							if (this.database.newUsableItemList[this.slotNumber].invItemName != null && !this.database.newUsableItemList[this.slotNumber].CantDrop(this.agent))
							{
								invItem = this.database.newUsableItemList[this.slotNumber];
							}
						}
						else if (this.curItemList[this.slotNumber].invItemName != null && !this.curItemList[this.slotNumber].CantDrop(this.agent))
						{
							invItem = this.curItemList[this.slotNumber];
						}
					}
					if (invItem != null)
					{
						if (this.gc.playerControl.pressedAttack[this.mainGUI.agent.isPlayer - 1])
						{
							this.database.DropItem(invItem);
						}
						else if (invItem.CanSplitStack())
						{
							this.database.DropItemAmount(invItem, invItem.invItemCount / 2);
						}
						else
						{
							this.database.DropItem(invItem);
						}
					}
				}
			}
			else if ((this.slotType == "Chest" || this.slotType == "NPCChest") && !this.invInterface.preventRightClicks)
			{
				if (((this.gc.playerControl.mouseButtonDown(1) || this.leftClickAsRight) && this.mainGUI.agent.controllerType == "Keyboard" && this.overSlot && this.invInterface.chestDatabase.InvItemList[this.slotNumber].invItemName != null) || (((this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 1 && this.mainGUI.agent.controllerType == "Gamepad") || (this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 2 && this.mainGUI.agent.controllerType == "Gamepad") || (this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 3) || (this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 4)) && this.overSlot && this.invInterface.chestDatabase.InvItemList[this.slotNumber].invItemName != null))
				{
					if (this.slotType == "Chest")
					{
						bool flag = this.MoveFromChestToInventory();
						if (this.item != null && flag)
						{
							this.agent.objectMult.TakeItemFromChest(this.agent.interactionHelper.interactionObject.transform.parent.GetComponent<ObjectReal>(), this.item.invItemName);
							if (this.item.canHaveStartingOwner)
							{
								ObjectReal component = this.agent.interactionHelper.interactionObject.transform.parent.GetComponent<ObjectReal>();
								if (!component.allowedToSteal && !this.agent.statusEffects.hasTrait("NoStealPenalty") && component.objectName != "TrashCan" && this.item.stealable)
								{
									this.gc.OwnCheck(this.agent, this.invInterface.chestDatabase.gameObject, "Normal", 0);
								}
								if (!this.item.CanSteal(this.agent))
								{
									this.item.stealable = false;
									this.item.treasureVal = 0;
								}
								else if (this.item.treasureVal > 1)
								{
									if (!this.item.questItem)
									{
										this.agent.skillPoints.AddPoints("FindTreasure", this.item.treasureVal);
										this.agent.skillPoints.RemoveTreasureVal(this.item.treasureVal);
									}
									this.item.treasureVal = 1;
									this.item.stealable = false;
									component.tookTreasure = true;
									this.gc.stats.AddToStat(this.agent, "StoleItems", 1);
								}
								else if (this.item.stealable && this.item.treasureVal == 0)
								{
									this.item.stealable = false;
									if (!this.item.questItem)
									{
										if (this.agent.inventory.stoleFromInnocent(component.owner, this.agent.interactionHelper.interactionObjectReal.startingChunk))
										{
											this.agent.skillPoints.AddPoints("StealPointsNegative", 1);
										}
										else
										{
											this.agent.skillPoints.AddPoints("StealPoints", 1);
										}
									}
									this.gc.stats.AddToStat(this.agent, "StoleItems", 1);
								}
							}
						}
						return flag;
					}
					if (this.slotType == "NPCChest")
					{
						return this.BuyItem();
					}
				}
			}
			else if (this.slotType == "CharacterSelect" && !this.invInterface.preventRightClicks && !this.preventRightClicksSlot && ((this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 1 && this.mainGUI.agent.controllerType == "Gamepad") || (this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 2) || (this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 3) || (this.gc.playerControl.pressedInteract[this.mainGUI.agent.isPlayer - 1] && this.mainGUI.agent.isPlayer == 4)) && this.overSlot && this.slotNumber >= 32 && (this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32] == string.Empty || this.gc.sessionDataBig.customCharacterSlots[this.slotNumber - 32] == null || this.mainGUI.agent.controllerType == "Keyboard"))
			{
				this.gc.mainGUI.ShowCharacterCreation(null, this.agent.gc.playerAgent, this.slotNumber);
				base.StartCoroutine(this.PreventRightClicksSlot());
			}
		}
		return false;
	}

	private IEnumerator PreventRightClicksSlot()
	{
		this.preventRightClicksSlot = true;
		yield return null;
		this.preventRightClicksSlot = false;
		yield break;
	}

	public bool MoveFromChestToInventory()
	{
		if (this.database.hasEmptySlotForItem(this.invInterface.chestDatabase.InvItemList[this.slotNumber]) && this.invInterface.chestDatabase.InvItemList[this.slotNumber].equipped)
		{
			if (this.invInterface.chestDatabase.InvItemList[this.slotNumber].isWeapon)
			{
				this.invInterface.chestDatabase.UnequipWeapon();
			}
			else if (this.invInterface.chestDatabase.InvItemList[this.slotNumber].isArmor)
			{
				this.invInterface.chestDatabase.UnequipArmor();
			}
			else if (this.invInterface.chestDatabase.InvItemList[this.slotNumber].isArmorHead)
			{
				this.invInterface.chestDatabase.UnequipArmorHead();
			}
		}
		if (!this.database.AddItemAtEmptySlot(this.invInterface.chestDatabase.InvItemList[this.slotNumber], true, false))
		{
			if (this.item != null)
			{
				this.invInterface.chestDatabase.PlayerFullResponse(this.agent);
				return false;
			}
		}
		else if (this.item != null && this.agent.localPlayer)
		{
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				this.gc.spawnerMain.SpawnUIAnim("UseItem", this.gc.cameraScript.actualCamera.ScreenCamera.WorldToScreenPoint(this.tr.position), this.itemImage.sprite, this.mainGUI);
			}
			else
			{
				this.gc.spawnerMain.SpawnUIAnim("UseItem", this.tr.position, this.itemImage.sprite, this.mainGUI);
			}
			this.invInterface.chestDatabase.DestroyItem(this.slotNumber, false);
			this.invInterface.HideTooltip();
			this.invInterface.HideCursorText();
		}
		return true;
	}

	public bool BuyItem()
	{
		if (this.item != null && (!this.item.questItem || this.item.questItemCanBuy) && this.item.invItemName != "Money" && this.item.itemValue != 0)
		{
			InvItem invItem = null;
			if (this.agent.usingVoucher)
			{
				invItem = this.agent.inventory.FindItem("FreeItemVoucher");
			}
			bool flag = true;
			bool flag2 = false;
			if (this.agent.interactionHelper.interactionObjectReal != null && this.agent.interactionHelper.interactionObjectReal.objectName == "ATMMachine")
			{
				ATMMachine component = this.agent.interactionHelper.interactionObjectReal.GetComponent<ATMMachine>();
				if (component.destroyingItem)
				{
					flag2 = true;
				}
				if (this.item.invItemName != this.agent.interactionHelper.interactionObjectReal.objectInvDatabase.SwapWeaponTypes(this.item.invItemName))
				{
					flag = false;
				}
			}
			if (!this.agent.inventory.hasEmptySlotForItem(this.item, invItem) && !flag2)
			{
				this.agent.inventory.PlayerFullResponse(this.agent);
			}
			else if (this.agent.interactionHelper.interactionAgent != null)
			{
				string text = "AgentItemSale";
				if (this.agent.interactionHelper.interactionAgent.inventory == this.invInterface.chestDatabase)
				{
					text = "ArtOfTheDealSale";
				}
				int num = this.agent.interactionHelper.interactionAgent.determineMoneyCost(this.item, this.item.itemValue, text);
				if (this.agent.interactionHelper.interactionAgent.moneySuccess(num))
				{
					bool flag3 = false;
					if (this.agent.NPCChestIsSpecial)
					{
						flag3 = true;
					}
					bool flag4 = false;
					if (this.agent.usingVoucher)
					{
						InvItem invItem2 = this.agent.inventory.FindItem("FreeItemVoucher");
						this.agent.inventory.SubtractFromItemCount(invItem2, 1);
						if (!this.agent.inventory.HasItem("FreeItemVoucher"))
						{
							this.agent.usingVoucher = false;
						}
					}
					else if (this.agent.statusEffects.hasTrait("ChanceFreeShopItem2"))
					{
						int num2 = this.agent.DetermineLuck(50, "FreeShopItem2", true);
						if (this.gc.percentChance(num2))
						{
							InvItem invItem3 = new InvItem();
							invItem3.invItemName = "Money";
							invItem3.invItemCount = num;
							invItem3.ItemSetup(true);
							this.agent.inventory.AddItem(invItem3);
							flag4 = true;
						}
					}
					else if (this.agent.statusEffects.hasTrait("ChanceFreeShopItem"))
					{
						int num3 = this.agent.DetermineLuck(25, "FreeShopItem", true);
						if (this.gc.percentChance(num3))
						{
							InvItem invItem4 = new InvItem();
							invItem4.invItemName = "Money";
							invItem4.invItemCount = num;
							invItem4.ItemSetup(true);
							this.agent.inventory.AddItem(invItem4);
							flag4 = true;
						}
					}
					if (flag4)
					{
						this.agent.interactionHelper.interactionAgent.SayDialogue("GotFreeItem");
					}
					else
					{
						this.agent.interactionHelper.interactionAgent.SayDialogue("Bought");
					}
					this.agent.interactionHelper.interactionAgent.SetChangeElectionPoints(this.agent);
					bool flag5 = this.MoveFromChestToInventory();
					if (this.item.invItemName == "MayorHat")
					{
						this.gc.ending.SetMayorTurnover("BoughtHat");
					}
					if (flag5)
					{
						this.agent.objectMult.TakeItemFromShop(this.agent.interactionHelper.interactionObject.GetComponent<ObjectSprite>().agent, this.item.invItemName, flag3);
					}
					return flag5;
				}
			}
			else if (this.agent.interactionHelper.interactionObjectReal != null)
			{
				if (flag2)
				{
					this.invInterface.chestDatabase.DestroyItem(this.slotNumber, false);
					this.invInterface.HideTooltip();
					this.invInterface.HideCursorText();
					this.gc.audioHandler.Play(this.agent, "ItemFallInHoleATM");
					this.gc.unlocks.SaveUnlockData(true);
					return true;
				}
				if (flag)
				{
					if (this.agent.interactionHelper.interactionObjectReal.moneySuccess(this.agent.interactionHelper.interactionObjectReal.determineMoneyCost(this.item, this.item.itemValue, this.agent.interactionHelper.interactionObjectReal.objectName)))
					{
						bool flag6 = this.MoveFromChestToInventory();
						if (flag6 && this.agent.interactionHelper.interactionObject.transform.parent.GetComponent<ObjectReal>().objectName != "LoadoutMachine")
						{
							this.agent.objectMult.TakeItemFromChest(this.agent.interactionHelper.interactionObject.transform.parent.GetComponent<ObjectReal>(), this.item.invItemName);
						}
						if (this.agent.interactionHelper.interactionObjectReal.objectName == "ATMMachine")
						{
							InvDatabase specialInvDatabase = this.agent.interactionHelper.interactionObjectReal.specialInvDatabase;
							for (int i = 0; i < specialInvDatabase.InvItemList.Count; i++)
							{
								if (i == 0)
								{
									this.gc.sessionDataBig.storedItem = this.gc.saveGame.GetItemLight(specialInvDatabase.InvItemList[i]);
								}
								else if (i == 1)
								{
									this.gc.sessionDataBig.storedItem2 = this.gc.saveGame.GetItemLight(specialInvDatabase.InvItemList[i]);
								}
								else if (i == 2)
								{
									this.gc.sessionDataBig.storedItem3 = this.gc.saveGame.GetItemLight(specialInvDatabase.InvItemList[i]);
								}
								else if (i == 3)
								{
									this.gc.sessionDataBig.storedItem4 = this.gc.saveGame.GetItemLight(specialInvDatabase.InvItemList[i]);
								}
								else if (i == 4)
								{
									this.gc.sessionDataBig.storedItem5 = this.gc.saveGame.GetItemLight(specialInvDatabase.InvItemList[i]);
								}
							}
							this.gc.unlocks.SaveUnlockData(true);
						}
						return flag6;
					}
				}
				else
				{
					this.gc.audioHandler.Play(this.agent, "CantDo");
				}
			}
		}
		return false;
	}

	public void ResetSortedItems()
	{
		if (this.database != null)
		{
			this.database.invItemListCreated = false;
			this.database.usableItemListCreated = false;
		}
	}

	public void SortItems()
	{
		this.database.sortedItemList.Clear();
		this.toolbarItems.Clear();
		this.useItems.Clear();
		this.nonUseItems.Clear();
		this.combineableItems.Clear();
		this.nonUseTools.Clear();
		this.passiveItems.Clear();
		this.consumables.Clear();
		this.firstAidItems.Clear();
		this.foodItems.Clear();
		this.projectileWeapons.Clear();
		this.meleeWeapons.Clear();
		this.thrownWeapons.Clear();
		this.armorItems.Clear();
		this.armorHeadItems.Clear();
		this.questItems.Clear();
		this.junkItems.Clear();
		for (int i = 0; i < this.database.InvItemList.Count; i++)
		{
			InvItem invItem = this.database.InvItemList[i];
			if (invItem.invItemName != null && invItem.invItemName != string.Empty && invItem.autoSortToolbarSlot != -1)
			{
				this.toolbarItems.Add(invItem);
			}
		}
		for (int j = 0; j < this.database.InvItemList.Count; j++)
		{
			InvItem invItem2 = this.database.InvItemList[j];
			if (invItem2.invItemName != null && invItem2.invItemName != string.Empty && !this.toolbarItems.Contains(invItem2))
			{
				if (invItem2.goesInToolbar)
				{
					if (this.toolbarItems.Count < 5)
					{
						this.toolbarItems.Add(invItem2);
					}
					else
					{
						this.useItems.Add(invItem2);
					}
				}
				else
				{
					this.nonUseItems.Add(invItem2);
					if (invItem2.itemType == "WeaponProjectile" || invItem2.weaponToBeLoaded)
					{
						this.projectileWeapons.Add(invItem2);
					}
					else if (invItem2.itemType == "Combine")
					{
						this.combineableItems.Add(invItem2);
					}
					else if (invItem2.Categories.Contains("NonUsableTool"))
					{
						this.nonUseTools.Add(invItem2);
					}
					else if (invItem2.Categories.Contains("Passive"))
					{
						this.passiveItems.Add(invItem2);
					}
					else if (invItem2.itemType == "Consumable")
					{
						this.consumables.Add(invItem2);
					}
					else if (invItem2.Categories.Contains("Health"))
					{
						this.firstAidItems.Add(invItem2);
					}
					else if (invItem2.itemType == "Food")
					{
						this.foodItems.Add(invItem2);
					}
					else if (invItem2.itemType == "WeaponMelee")
					{
						this.meleeWeapons.Add(invItem2);
					}
					else if (invItem2.itemType == "WeaponThrown")
					{
						this.thrownWeapons.Add(invItem2);
					}
					else if (invItem2.isArmor)
					{
						this.armorItems.Add(invItem2);
					}
					else if (invItem2.isArmorHead)
					{
						this.armorHeadItems.Add(invItem2);
					}
					else if (invItem2.questItem)
					{
						this.questItems.Add(invItem2);
					}
					else if (invItem2.Categories.Contains("Junk"))
					{
						this.junkItems.Add(invItem2);
					}
				}
			}
		}
		for (int k = 0; k < this.database.playerInvSlots + this.database.toolbarSlots; k++)
		{
			this.database.sortedItemList.Add(this.blankItem);
		}
		int num = 20;
		for (int l = 0; l < 5; l++)
		{
			bool flag = false;
			foreach (InvItem invItem3 in this.toolbarItems)
			{
				if (invItem3.autoSortToolbarSlot == l)
				{
					flag = true;
					this.database.sortedItemList[num] = invItem3;
					break;
				}
			}
			if (!flag)
			{
				foreach (InvItem invItem4 in this.toolbarItems)
				{
					if (invItem4.autoSortToolbarSlot == -1)
					{
						invItem4.autoSortToolbarSlot = l;
						this.database.sortedItemList[num] = invItem4;
						break;
					}
				}
			}
			num++;
		}
		num = 0;
		for (int m = 0; m < this.useItems.Count; m++)
		{
			InvItem invItem5 = this.useItems[m];
			this.database.sortedItemList[num] = invItem5;
			num++;
			bool flag2 = false;
			while (num != 25 && !flag2)
			{
				if (this.database.sortedItemList[num].invItemName != null && this.database.sortedItemList[num].invItemName != string.Empty)
				{
					num++;
				}
				else
				{
					flag2 = true;
				}
			}
			if (num == 25)
			{
				num = 0;
			}
		}
		for (int n = 0; n < 13; n++)
		{
			List<InvItem> list = null;
			switch (n)
			{
			case 0:
				list = this.combineableItems;
				break;
			case 1:
				list = this.nonUseTools;
				break;
			case 2:
				list = this.passiveItems;
				break;
			case 3:
				list = this.consumables;
				break;
			case 4:
				list = this.firstAidItems;
				break;
			case 5:
				list = this.foodItems;
				break;
			case 6:
				list = this.projectileWeapons;
				break;
			case 7:
				list = this.meleeWeapons;
				break;
			case 8:
				list = this.thrownWeapons;
				break;
			case 9:
				list = this.armorItems;
				break;
			case 10:
				list = this.armorHeadItems;
				break;
			case 11:
				list = this.questItems;
				break;
			case 12:
				list = this.junkItems;
				break;
			}
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				InvItem invItem6 = list[num2];
				this.database.sortedItemList[num] = invItem6;
				num++;
				bool flag3 = false;
				while (num != 25 && !flag3)
				{
					if (this.database.sortedItemList[num].invItemName != null && this.database.sortedItemList[num].invItemName != string.Empty)
					{
						num++;
					}
					else
					{
						flag3 = true;
					}
				}
				if (num == 25)
				{
					num = 0;
				}
			}
			this.database.invItemListCreated = true;
		}
	}

	public void SortUseItems()
	{
		this.database.sortedUseItemList.Clear();
		this.toolbarItems.Clear();
		this.useItems.Clear();
		this.nonUseItems.Clear();
		this.combineableItems.Clear();
		this.nonUseTools.Clear();
		this.passiveItems.Clear();
		this.consumables.Clear();
		this.firstAidItems.Clear();
		this.foodItems.Clear();
		this.projectileWeapons.Clear();
		this.meleeWeapons.Clear();
		this.thrownWeapons.Clear();
		this.armorItems.Clear();
		this.armorHeadItems.Clear();
		this.questItems.Clear();
		this.junkItems.Clear();
		for (int i = 0; i < this.database.InvItemList.Count; i++)
		{
			InvItem invItem = this.database.InvItemList[i];
			if (invItem.invItemName != null && invItem.invItemName != string.Empty && !this.toolbarItems.Contains(invItem))
			{
				this.nonUseItems.Add(invItem);
				if (invItem.itemType == "WeaponProjectile" || invItem.weaponToBeLoaded)
				{
					this.projectileWeapons.Add(invItem);
				}
				else if (invItem.itemType == "Combine")
				{
					this.combineableItems.Add(invItem);
				}
				else if (invItem.Categories.Contains("NonUsableTool"))
				{
					this.nonUseTools.Add(invItem);
				}
				else if (invItem.Categories.Contains("Passive"))
				{
					this.passiveItems.Add(invItem);
				}
				else if (invItem.itemType == "Consumable")
				{
					this.consumables.Add(invItem);
				}
				else if (invItem.Categories.Contains("Health"))
				{
					this.firstAidItems.Add(invItem);
				}
				else if (invItem.itemType == "Food")
				{
					this.foodItems.Add(invItem);
				}
				else if (invItem.itemType == "WeaponMelee")
				{
					this.meleeWeapons.Add(invItem);
				}
				else if (invItem.itemType == "WeaponThrown")
				{
					this.thrownWeapons.Add(invItem);
				}
				else if (invItem.isArmor)
				{
					this.armorItems.Add(invItem);
				}
				else if (invItem.isArmorHead)
				{
					this.armorHeadItems.Add(invItem);
				}
				else if (invItem.questItem)
				{
					this.questItems.Add(invItem);
				}
				else if (invItem.Categories.Contains("Junk"))
				{
					this.junkItems.Add(invItem);
				}
				else if (invItem.goesInToolbar)
				{
					this.useItems.Add(invItem);
					this.nonUseItems.Remove(invItem);
				}
			}
		}
		for (int j = 0; j < this.database.playerInvSlots + this.database.toolbarSlots; j++)
		{
			this.database.sortedUseItemList.Add(this.blankItem);
		}
		int num = 0;
		for (int k = 0; k < this.useItems.Count; k++)
		{
			InvItem invItem2 = this.useItems[k];
			this.database.sortedUseItemList[num] = invItem2;
			num++;
			bool flag = false;
			while (num != 25 && !flag)
			{
				if (this.database.sortedUseItemList[num].invItemName != null && this.database.sortedUseItemList[num].invItemName != string.Empty)
				{
					num++;
				}
				else
				{
					flag = true;
				}
			}
			if (num == 25)
			{
				num = 0;
			}
		}
		for (int l = 0; l < 13; l++)
		{
			List<InvItem> list = null;
			switch (l)
			{
			case 0:
				list = this.combineableItems;
				break;
			case 1:
				list = this.nonUseTools;
				break;
			case 2:
				list = this.passiveItems;
				break;
			case 3:
				list = this.consumables;
				break;
			case 4:
				list = this.firstAidItems;
				break;
			case 5:
				list = this.foodItems;
				break;
			case 6:
				list = this.projectileWeapons;
				break;
			case 7:
				list = this.meleeWeapons;
				break;
			case 8:
				list = this.thrownWeapons;
				break;
			case 9:
				list = this.armorItems;
				break;
			case 10:
				list = this.armorHeadItems;
				break;
			case 11:
				list = this.questItems;
				break;
			case 12:
				list = this.junkItems;
				break;
			}
			for (int m = 0; m < list.Count; m++)
			{
				InvItem invItem3 = list[m];
				this.database.sortedUseItemList[num] = invItem3;
				num++;
				bool flag2 = false;
				while (num != 25 && !flag2)
				{
					if (this.database.sortedUseItemList[num].invItemName != null && this.database.sortedUseItemList[num].invItemName != string.Empty)
					{
						num++;
					}
					else
					{
						flag2 = true;
					}
				}
				if (num == 25)
				{
					num = 0;
				}
			}
		}
	}

	public void unSortItems()
	{
		for (int i = 0; i < this.database.InvItemList.Count; i++)
		{
			this.invInterface.Slots[i].item = this.database.InvItemList[i];
		}
	}

	public void beforeSortItemsFirst()
	{
		for (int i = 0; i < this.database.InvItemList.Count; i++)
		{
			this.database.InvItemList[i].autoSortToolbarSlot = -1;
		}
	}

	public void UpdateInvSlot()
	{
		if (this.curItemList.Count == 0)
		{
			this.SetupCurItemList();
		}
		if (this.slotType == "Player" || this.slotType == "Toolbar")
		{
			if (InvSlot.autoSort && !this.database.invItemListCreated && this.database.InvItemList != null)
			{
				this.SortItems();
			}
			if (this.curItemList.Count == 0)
			{
				return;
			}
			if (this.curItemList[this.slotNumber].invItemName != null)
			{
				this.item = this.curItemList[this.slotNumber];
				this.item.slotNum = this.slotNumber;
				if (this.slotNumber >= 20 && this.previousItem.invItemName == string.Empty)
				{
					this.item.autoSortToolbarSlot = this.slotNumber - 20;
				}
				this.itemImage.enabled = true;
				this.itemImage.sprite = this.curItemList[this.slotNumber].itemIcon;
				this.itemText.enabled = true;
				if (this.item.invItemCount != this.previousItemCount || this.item != this.previousItem)
				{
					if (this.item.rechargeAmount > 0)
					{
						if (this.item.invItemCount == this.item.rechargeAmount)
						{
							this.itemText.text = string.Empty + (this.item.rechargeAmount - 1);
							this.itemText.color = Color.red;
						}
						else if (this.item.invItemCount != 1)
						{
							this.itemText.text = (this.item.invItemCount - 1).ToString();
							this.itemText.color = Color.red;
						}
						else
						{
							this.itemText.text = string.Empty;
						}
					}
					else if ((this.item.stackable || this.item.stackableContents || this.item.itemType == "WeaponProjectile" || this.item.itemType == "WeaponMelee" || this.item.isArmor || this.item.isArmorHead) && !this.item.noCountText)
					{
						this.itemText.text = this.item.invItemCount.ToString();
						this.itemText.color = Color.white;
					}
					else
					{
						this.itemText.text = string.Empty;
					}
				}
				this.previousItem = this.item;
				this.previousItemCount = this.item.invItemCount;
			}
			else
			{
				this.item = null;
				this.itemImage.enabled = false;
				this.itemText.enabled = false;
			}
		}
		else if (this.slotType == "Chest")
		{
			if (this.invInterface.chestDatabase.InvItemList[this.slotNumber].invItemName != null)
			{
				this.item = this.invInterface.chestDatabase.InvItemList[this.slotNumber];
				this.itemImage.enabled = true;
				this.itemImage.sprite = this.invInterface.chestDatabase.InvItemList[this.slotNumber].itemIcon;
				this.itemText.enabled = true;
				if (this.item.invItemCount != this.previousItemCount || this.item != this.previousItem)
				{
					if (this.item.rechargeAmount > 0)
					{
						if (this.item.invItemCount == this.item.rechargeAmount)
						{
							this.itemText.text = string.Empty + (this.item.rechargeAmount - 1);
							this.itemText.color = Color.red;
						}
						else if (this.item.invItemCount != 1)
						{
							this.itemText.text = (this.item.invItemCount - 1).ToString();
							this.itemText.color = Color.red;
						}
						else
						{
							this.itemText.text = string.Empty;
						}
					}
					else if (this.item.stackable || this.item.stackableContents || this.item.itemType == "WeaponProjectile" || this.item.itemType == "WeaponMelee" || this.item.isArmor || this.item.isArmorHead)
					{
						this.itemText.color = Color.white;
						this.itemText.text = this.item.invItemCount.ToString();
					}
					else
					{
						this.itemText.text = string.Empty;
					}
				}
				this.previousItem = this.item;
				this.previousItemCount = this.item.invItemCount;
			}
			else
			{
				this.item = null;
				this.itemImage.enabled = false;
				this.itemText.enabled = false;
			}
		}
		else if (this.slotType == "NPCChest")
		{
			if (this.invInterface.chestDatabase.InvItemList[this.slotNumber].invItemName != null)
			{
				if (this.agent.usingVoucher && !this.agent.inventory.HasItem("FreeItemVoucher"))
				{
					this.agent.usingVoucher = false;
				}
				this.item = this.invInterface.chestDatabase.InvItemList[this.slotNumber];
				this.itemImage.enabled = true;
				this.itemImage.sprite = this.invInterface.chestDatabase.InvItemList[this.slotNumber].itemIcon;
				this.itemText.enabled = true;
				if (this.itemText.color != Color.red)
				{
					this.itemText.color = this.whiteVisible;
				}
				this.toolbarNumText.enabled = true;
				if ((this.item.questItem && !this.item.questItemCanBuy) || this.item.invItemName == "Money" || this.item.itemValue == 0)
				{
					this.toolbarNumText.enabled = false;
					this.itemText.color = this.whiteTransparent;
				}
				if (this.agent.interactionHelper.interactionAgent != null && this.agent.worldSpaceGUI.openedNPCChest)
				{
					string text = "AgentItemSale";
					if (this.agent.interactionHelper.interactionAgent.inventory == this.invInterface.chestDatabase)
					{
						text = "ArtOfTheDealSale";
					}
					int num = this.agent.interactionHelper.interactionAgent.determineMoneyCost(this.item, this.item.itemValue, text);
					if (num != this.previousPrice)
					{
						this.toolbarNumText.text = "$" + num;
					}
					if (num == 0)
					{
						this.toolbarNumText.text = "$" + num;
					}
					this.previousPrice = num;
				}
				else if (this.agent.interactionHelper.interactionObjectReal != null && this.agent.worldSpaceGUI.openedNPCChest)
				{
					if (this.agent.interactionHelper.interactionObjectReal.objectName == "LoadoutMachine")
					{
						int num2 = this.agent.interactionHelper.interactionObjectReal.determineMoneyCost(this.item, this.item.itemValue, "LoadoutMachine");
						if (this.agent.oma.superSpecialAbility && this.agent.agentName == "Soldier")
						{
							num2 = 0;
						}
						if (num2 != this.previousPrice)
						{
							this.toolbarNumText.text = "$" + num2;
						}
						if (num2 == 0)
						{
							this.toolbarNumText.text = "$" + num2;
						}
						this.previousPrice = num2;
					}
					else if (this.agent.interactionHelper.interactionObjectReal.objectName == "ATMMachine")
					{
						ATMMachine component = this.agent.interactionHelper.interactionObjectReal.GetComponent<ATMMachine>();
						if (component.destroyingItem)
						{
							this.toolbarNumText.text = string.Empty;
							this.previousPrice = -1;
						}
						else
						{
							int num3 = this.agent.interactionHelper.interactionObjectReal.determineMoneyCost(this.item, this.item.itemValue, "ATMMachine");
							if (num3 != this.previousPrice)
							{
								this.toolbarNumText.text = "$" + num3;
							}
							if (num3 == 0)
							{
								this.toolbarNumText.text = "$" + num3;
							}
							this.previousPrice = num3;
						}
					}
				}
				if (this.item.invItemCount != this.previousItemCount || this.item != this.previousItem)
				{
					if (this.item.rechargeAmount > 0)
					{
						if (this.item.invItemCount == this.item.rechargeAmount)
						{
							this.itemText.text = string.Empty + (this.item.rechargeAmount - 1);
							this.itemText.color = Color.red;
						}
						else if (this.item.invItemCount != 1)
						{
							this.itemText.text = (this.item.invItemCount - 1).ToString();
							this.itemText.color = Color.red;
						}
						else
						{
							this.itemText.text = string.Empty;
						}
					}
					else if (this.item.stackable || this.item.stackableContents || this.item.itemType == "WeaponProjectile" || this.item.itemType == "WeaponMelee" || this.item.isArmor || this.item.isArmorHead)
					{
						this.itemText.color = Color.white;
						this.itemText.text = this.item.invItemCount.ToString();
					}
					else
					{
						this.itemText.text = string.Empty;
					}
				}
				this.previousItem = this.item;
				this.previousItemCount = this.item.invItemCount;
			}
			else
			{
				this.item = null;
				this.itemImage.enabled = false;
				this.itemText.enabled = false;
				this.toolbarNumText.enabled = false;
			}
		}
		else if (this.slotType == "CharacterSelect")
		{
			if (this.slotNumber >= 32)
			{
				if (this.characterSelectType == string.Empty)
				{
					this.itemImage.gameObject.SetActive(true);
				}
				else
				{
					this.itemImage.gameObject.SetActive(false);
				}
			}
			else if (this.gc.unlocks.isBigQuestCompleted(this.characterSelectType) || this.characterSelectType == "UpperCruster")
			{
				if (!this.backgroundImage2.enabled)
				{
					this.backgroundImage2.enabled = true;
					this.backgroundImage2.color = new Color32(0, byte.MaxValue, 0, 32);
				}
			}
			else if (this.backgroundImage2.enabled)
			{
				this.backgroundImage2.enabled = false;
			}
		}
		else if (this.slotType == "UseOn")
		{
			if (!this.database.usableItemListCreated)
			{
				if (InvSlot.autoSort && this.database.InvItemList != null)
				{
					this.SortUseItems();
				}
				this.database.newUsableItemList.Clear();
				List<InvItem> list = new List<InvItem>();
				List<InvItem> list2 = new List<InvItem>();
				List<InvItem> list3 = this.database.sortedUseItemList;
				if (!InvSlot.autoSort)
				{
					list3 = this.database.InvItemList;
				}
				foreach (InvItem invItem in list3)
				{
					if (invItem.invItemName != null)
					{
						try
						{
							if (this.objectReal.UseItemOnObject(invItem, this.slotNumber, string.Empty, this.invInterface.useOnType))
							{
								list.Add(invItem);
							}
							else
							{
								list2.Add(invItem);
							}
						}
						catch
						{
							Agent interactionAgent;
							if (this.agent.interactionHelper.interactionAgent != null)
							{
								interactionAgent = this.agent.interactionHelper.interactionAgent;
								this.previousUseItemAgent = interactionAgent;
							}
							else
							{
								interactionAgent = this.previousUseItemAgent;
							}
							if (interactionAgent != null)
							{
								if (interactionAgent.UseItemOnObject(invItem, this.slotNumber, string.Empty, this.invInterface.useOnType))
								{
									list.Add(invItem);
								}
								else
								{
									list2.Add(invItem);
								}
							}
						}
					}
				}
				for (int i = 0; i < this.agent.inventory.playerInvSlots + this.agent.inventory.toolbarSlots; i++)
				{
					this.database.newUsableItemList.Add(new InvItem());
				}
				int num4 = 20;
				if (this.agent.controllerType == "Keyboard")
				{
					num4 = 0;
				}
				foreach (InvItem invItem2 in list)
				{
					this.database.newUsableItemList[num4] = invItem2;
					num4++;
					if (num4 == 25)
					{
						num4 = 0;
					}
				}
				foreach (InvItem invItem3 in list2)
				{
					this.database.newUsableItemList[num4] = invItem3;
					num4++;
					if (num4 == 25)
					{
						num4 = 0;
					}
				}
				this.database.usableItemListCreated = true;
			}
			if (this.database.newUsableItemList[this.slotNumber].invItemName != null)
			{
				this.item = this.database.newUsableItemList[this.slotNumber];
				this.itemImage.enabled = true;
				this.itemImage.sprite = this.item.itemIcon;
				this.itemText.enabled = true;
				this.toolbarNumTextGo.SetActive(true);
				if (this.agent.interactionHelper.interactionObjectReal != null)
				{
					if (this.agent.interactionHelper.interactionObjectReal.objectName == "CloneMachine")
					{
						int num5 = this.agent.interactionHelper.interactionObjectReal.determineMoneyCost(this.item, this.item.itemValue, "CloneMachineItem");
						if (this.previousPrice != num5)
						{
							this.toolbarNumText.text = "$" + num5;
						}
						this.previousPrice = num5;
					}
					else if (this.agent.interactionHelper.interactionObjectReal.objectName == "AmmoDispenser")
					{
						AmmoDispenser ammoDispenser = (AmmoDispenser)this.agent.interactionHelper.interactionObjectReal;
						float num6 = (float)this.item.invItemCount / (float)this.item.maxAmmo * (float)this.item.itemValue;
						if (ammoDispenser.hacked == 1)
						{
						}
						int num7 = Mathf.Clamp(this.agent.interactionHelper.interactionObjectReal.determineMoneyCost(this.item, (int)((float)this.item.itemValue - num6), "AmmoDispenser"), 0, 9999);
						if (num7 == 0 && this.item.invItemCount != this.item.maxAmmo)
						{
							num7 = 1;
						}
						if (num7 <= this.agent.inventory.money.invItemCount || num7 != 1)
						{
						}
						if (this.agent.oma.superSpecialAbility && (this.agent.agentName == "Soldier" || this.agent.agentName == "Doctor"))
						{
							num7 = 0;
						}
						if (this.previousPrice != num7)
						{
							this.toolbarNumText.text = "$" + num7;
						}
						this.previousPrice = num7;
					}
					else if (this.agent.interactionHelper.interactionObjectReal.objectName == "Transmogrifier")
					{
						this.toolbarNumText.text = "$20";
						this.previousPrice = 20;
					}
					else if (this.agent.interactionHelper.interactionObjectReal.objectName == "PawnShopMachine")
					{
						int num8 = this.agent.interactionHelper.interactionObjectReal.determineMoneyCostSelling(this.item, this.item.itemValue, "PawnShopMachine");
						PawnShopMachine pawnShopMachine = (PawnShopMachine)this.agent.interactionHelper.interactionObjectReal;
						if (pawnShopMachine.hacked == 1)
						{
							num8 = (int)((float)num8 * 1.5f);
						}
						if (this.previousPrice != num8)
						{
							this.toolbarNumText.text = "$" + num8;
						}
						this.previousPrice = num8;
					}
					else if (this.agent.interactionHelper.interactionObjectReal.objectName == "ATMMachine")
					{
						int num9 = this.agent.interactionHelper.interactionObjectReal.determineMoneyCostSelling(this.item, this.item.itemValue, "ATMMachine");
						if (this.previousPrice != num9)
						{
							this.toolbarNumText.text = "$" + num9;
						}
						this.previousPrice = num9;
					}
					else
					{
						this.toolbarNumTextGo.SetActive(false);
					}
				}
				else
				{
					this.toolbarNumTextGo.SetActive(false);
				}
				if (this.item.invItemCount != this.previousItemCount || this.item != this.previousItem)
				{
					if (this.item.rechargeAmount > 0)
					{
						if (this.item.invItemCount == this.item.rechargeAmount)
						{
							this.itemText.text = string.Empty + (this.item.rechargeAmount - 1);
							this.itemText.color = Color.red;
						}
						else if (this.item.invItemCount != 1)
						{
							this.itemText.text = (this.item.invItemCount - 1).ToString();
							this.itemText.color = Color.red;
						}
						else
						{
							this.itemText.text = string.Empty;
						}
					}
					else if (this.item.stackable || this.item.stackableContents || this.item.itemType == "WeaponProjectile" || this.item.itemType == "WeaponMelee" || this.item.isArmor || this.item.isArmorHead)
					{
						this.itemText.color = Color.white;
						this.itemText.text = this.item.invItemCount.ToString();
					}
					else
					{
						this.itemText.text = string.Empty;
					}
				}
				this.previousItem = this.item;
				this.previousItemCount = this.item.invItemCount;
			}
			else
			{
				this.item = null;
				this.itemImage.enabled = false;
				this.itemText.enabled = false;
				this.toolbarNumTextGo.SetActive(false);
			}
		}
		else if (this.slotType == "QuestItem")
		{
			if (this.item != null)
			{
				this.itemImage.enabled = true;
				if (this.gc.playerAgent.mainGUI.openedQuestSheet)
				{
					this.itemImage.sprite = this.item.itemIcon;
				}
				else if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.gc.playerAgent2.mainGUI.openedQuestSheet)
					{
						this.itemImage.sprite = this.item.itemIcon;
					}
					else if (this.gc.fourPlayerMode)
					{
						if (this.gc.playerAgent3.mainGUI.openedQuestSheet)
						{
							this.itemImage.sprite = this.item.itemIcon;
						}
						else if (this.gc.playerAgent4.mainGUI.openedQuestSheet)
						{
							this.itemImage.sprite = this.item.itemIcon;
						}
					}
				}
				this.itemText.enabled = true;
				if ((this.item.stackable || this.item.stackableContents || this.item.itemType == "WeaponProjectile" || this.item.itemType == "WeaponMelee" || this.item.isArmor || this.item.isArmorHead) && this.item.invItemCount > 1)
				{
					this.itemText.text = this.item.invItemCount.ToString();
				}
				else
				{
					this.itemText.text = string.Empty;
				}
				this.previousItem = this.item;
				this.previousItemCount = this.item.invItemCount;
			}
			else
			{
				this.itemImage.enabled = false;
				this.itemText.enabled = false;
			}
		}
		if (this.mySelectable == this.mainGUI.curSelected && this.agent.controllerType == "Gamepad" && this.gc.loadCompleteEarly)
		{
			this.overSlot = true;
		}
		else if (this.agent.controllerType == "Gamepad")
		{
			this.overSlot = false;
		}
		if (this.invInterfaceTr.localScale != Vector3.one && this.slotType == "Player")
		{
			this.overSlot = false;
		}
		this.SetColor();
	}

	private void LateUpdate()
	{
		if (this.gc.gameEventsStarted && this.realStarted && this.canvas.enabled && (this.gc.mainGUI.invInterface.slotsDirty || this.gc.mainGUI.openedCharacterSelect || this.mainGUI.openedInventory || !this.gc.loadComplete))
		{
			this.UpdateInvSlot();
		}
	}
}
