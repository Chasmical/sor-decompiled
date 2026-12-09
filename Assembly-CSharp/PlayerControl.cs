using System;
using System.Collections;
using System.Collections.Generic;
using Rewired;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour
{
	private GameController gc;

	public GameResources gr;

	public int players;

	public int playersWithClients;

	public GameObject[] inventory;

	public MainGUI[] mainGUI;

	public WorldSpaceGUI[] worldSpaceGUI;

	public InvInterface[] invInterface;

	public Agent[] player;

	public Agent keyboardPlayer;

	public CameraScript myCamera;

	public string controller1;

	public string controller2;

	public string controller3;

	public string controller4;

	public ControllerScheme keyboard;

	public ControllerScheme xbox1;

	public ControllerScheme xbox2;

	public ControllerScheme xbox3;

	public ControllerScheme xbox4;

	public bool[] pressedAttack;

	public bool[] releasedAttack;

	public bool[] heldAttack;

	public bool[] pressedCancel;

	public bool[] releasedCancel;

	public bool[] heldCancel;

	public bool[] pressedSpecialAbility;

	public bool[] releasedSpecialAbility;

	public bool[] heldSpecialAbility;

	public bool[] pressedInteract;

	public bool[] releasedInteract;

	public bool[] heldInteract;

	public bool[] pressedInventory;

	public bool[] releasedInventory;

	public bool[] heldInventory;

	public bool[] pressedQuests;

	public bool[] releasedQuests;

	public bool[] heldQuests;

	public bool[] pressedStats;

	public bool[] releasedStats;

	public bool[] heldStats;

	public bool[] pressedUseItem;

	public bool[] releasedUseItem;

	public bool[] heldUseItem;

	public bool[] pressedUseHealth;

	public bool[] releasedUseHealth;

	public bool[] heldUseHealth;

	public bool[] pressedItemA;

	public bool[] releasedItemA;

	public bool[] heldItemA;

	public bool[] pressedItemB;

	public bool[] releasedItemB;

	public bool[] heldItemB;

	public bool[] pressedItemX;

	public bool[] releasedItemX;

	public bool[] heldItemX;

	public bool[] pressedItemY;

	public bool[] releasedItemY;

	public bool[] heldItemY;

	public bool[] pressedItem1;

	public bool[] releasedItem1;

	public bool[] heldItem1;

	public bool[] pressedItem2;

	public bool[] releasedItem2;

	public bool[] heldItem2;

	public bool[] pressedItem3;

	public bool[] releasedItem3;

	public bool[] heldItem3;

	public bool[] pressedItem4;

	public bool[] releasedItem4;

	public bool[] heldItem4;

	public bool[] pressedItem5;

	public bool[] releasedItem5;

	public bool[] heldItem5;

	public bool[] pressedMenu;

	public bool[] releasedMenu;

	public bool[] heldMenu;

	public bool[] pressedChat;

	public bool[] pressedChatA;

	public bool[] pressedSelectUp;

	public bool[] pressedSelectDown;

	public bool[] pressedSelectLeft;

	public bool[] pressedSelectRight;

	public bool[] pressedSelectNext;

	public bool[] pressedSelectPrev;

	public bool[] heldLeftK;

	public bool[] heldRightK;

	public bool[] heldUpK;

	public bool[] heldDownK;

	public float[] heldAxisX;

	public float[] heldAxisY;

	public bool pressedShift;

	public bool pressedExtraInfo;

	public bool pressedTeleportToObjective;

	public bool pressed1;

	public bool pressed2;

	public bool pressed3;

	public bool pressed4;

	public bool pressed5;

	public bool pressed6;

	public bool pressed7;

	public bool pressed8;

	public bool pressed9;

	public bool pressed0;

	public bool pressedR;

	public bool cycleUp;

	public bool cycleDown;

	public string[] leftStr;

	public string[] rightStr;

	public string[] downStr;

	public string[] upStr;

	public string[] aimLeftStr;

	public string[] aimRightStr;

	public string[] aimDownStr;

	public string[] aimUpStr;

	public string[] selectLeftStr;

	public string[] selectRightStr;

	public string[] selectDownStr;

	public string[] selectUpStr;

	public string[] selectNextStr;

	public string[] selectPrevStr;

	public string[] attackStr;

	public string[] cancelStr;

	public string[] specialAbilityStr;

	public string[] interactStr;

	public string[] inventoryStr;

	public string[] questsStr;

	public string[] statsStr;

	public string[] useItemStr;

	public string[] useHealthStr;

	public string[] itemAStr;

	public string[] itemBStr;

	public string[] itemXStr;

	public string[] itemYStr;

	public string[] item1Str;

	public string[] item2Str;

	public string[] item3Str;

	public string[] item4Str;

	public string[] item5Str;

	public string[] menuJStr;

	public string[] chatStr;

	public string[] chatAStr;

	public bool rightClickSuccess;

	public bool[] justMovedToToolbar;

	public string[] rightTriggerKey;

	public float[] lastRightTriggerVal;

	public string[] leftTriggerKey;

	public float[] lastLeftTriggerVal;

	public float holdTime = 0.25f;

	public float[] pressedInteractTime;

	public float[] pressedCancelTime;

	public float[] pressedQuestsTime;

	public float[] pressedSpecialAbilityTime;

	public float[] heldItemATime;

	public float[] heldItemBTime;

	public float[] heldItemXTime;

	public float[] heldItemYTime;

	public bool[] initialPressAttackTrigger;

	public bool[] initialPressSpecialAbilityTrigger;

	public string[] analogNEWSDir;

	public float[] analogNEWSTime;

	public bool pressedTeleport;

	public bool pressedTeleport2;

	public bool pressedZoomIn;

	public bool pressedZoomOut;

	public bool pressedPause;

	public bool pressedSlowMo1;

	public bool pressedSlowMo2;

	public bool pressedInvincible;

	public bool pressedInterfaceOff;

	public bool pressedNextLevel;

	public bool pressedIncreaseMusicVol;

	public bool pressedDecreaseMusicVol;

	public bool cantPressButtons;

	public int cantPressGameplayButtons;

	public int[] cantPressGameplayButtonsP;

	public int[] cantPressGameplayButtonsPB;

	public int[] cantPressGameplayButtonsDead;

	public int[] cantPressGameplayButtonsFrozen;

	public int[] cantPressGameplayButtonsEnraged;

	public int[] cantPressGameplayButtonsDizzy;

	public int[] cantPressGameplayButtonsDizzyB;

	public int[] cantPressGameplayButtonsElectrocuted;

	public int[] cantPressGameplayButtonsBite;

	public int[] cantPressGameplayButtonsTeleport;

	public int[] cantPressGameplayButtonsTrip;

	public int[] cantPressGameplayButtonsJump;

	public int[] cantPressGameplayButtonsFellInHole;

	public int[] cantPressGameplayButtonsCharge;

	public int[] cantPressGameplayButtonsCinematics;

	public int[] cantPressGameplayButtonsChatlog;

	public int[] cantPressGameplayButtonsAttract;

	public Sprite buttonA;

	public Sprite buttonB;

	public Sprite buttonX;

	public Sprite buttonY;

	public Sprite buttonDPad;

	public Sprite buttonAnalogL;

	public Sprite buttonAnalogR;

	public Sprite buttonStart;

	public Sprite buttonBack;

	public Sprite buttonRB;

	public Sprite buttonLB;

	public Sprite buttonRT;

	public Sprite buttonLT;

	public Sprite buttonClear;

	public float timeUntilTimeout;

	private bool[] doAnalogNewsChange;

	private bool[] analogNewsUpdateHelperRunning;

	private bool[] startedNewAnalogNEWS;

	public Player systemPlayer;

	public Player[] rewiredPlayer;

	public bool resetControls;

	public float timeSinceLastRightClick;

	public bool cantRightClick;

	public bool changingKeyboardGamepad;

	public bool applicationJustFocused;

	private bool realStarted;

	public bool analogNewsUpdating1;

	public bool analogNewsUpdating2;

	public bool analogNewsUpdating3;

	public bool analogNewsUpdating4;

	private Coroutine analogNewsUpdateHelperCoroutine;

	private Coroutine analogNewsUpdateHelper2Coroutine;

	private Coroutine analogNewsUpdateHelper3Coroutine;

	private Coroutine analogNewsUpdateHelper4Coroutine;

	private bool alternativeTriggerMode;

	private float soundEffectVol;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
	}

	public void RealAwake()
	{
		base.StartCoroutine(this.RealAwake2());
	}

	private IEnumerator RealAwake2()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		if (!this.gc.coopMode)
		{
			if (!this.gc.fourPlayerMode)
			{
				goto IL_00BF;
			}
		}
		while (this.gc.playerAgent2 == null)
		{
			yield return null;
		}
		IL_00BF:
		if (this.gc.fourPlayerMode)
		{
			while (this.gc.playerAgent3 == null)
			{
				yield return null;
			}
			while (this.gc.playerAgent4 == null)
			{
				yield return null;
			}
		}
		this.rewiredPlayer = new Player[4];
		this.systemPlayer = ReInput.players.SystemPlayer;
		this.rewiredPlayer[0] = ReInput.players.GetPlayer(0);
		this.rewiredPlayer[1] = ReInput.players.GetPlayer(1);
		this.rewiredPlayer[2] = ReInput.players.GetPlayer(2);
		this.rewiredPlayer[3] = ReInput.players.GetPlayer(3);
		foreach (InputAction inputAction in ReInput.mapping.Actions)
		{
		}
		this.players = 4;
		this.playersWithClients = 5;
		this.inventory = new GameObject[this.players];
		this.mainGUI = new MainGUI[this.players];
		this.worldSpaceGUI = new WorldSpaceGUI[this.players];
		this.invInterface = new InvInterface[this.players];
		this.player = new Agent[this.players];
		this.pressedAttack = new bool[this.players];
		this.releasedAttack = new bool[this.players];
		this.heldAttack = new bool[this.players];
		this.pressedCancel = new bool[this.players];
		this.releasedCancel = new bool[this.players];
		this.heldCancel = new bool[this.players];
		this.pressedSpecialAbility = new bool[this.players];
		this.releasedSpecialAbility = new bool[this.players];
		this.heldSpecialAbility = new bool[this.players];
		this.pressedInteract = new bool[this.players];
		this.releasedInteract = new bool[this.players];
		this.heldInteract = new bool[this.players];
		this.pressedInventory = new bool[this.players];
		this.releasedInventory = new bool[this.players];
		this.heldInventory = new bool[this.players];
		this.pressedQuests = new bool[this.players];
		this.releasedQuests = new bool[this.players];
		this.heldQuests = new bool[this.players];
		this.pressedStats = new bool[this.players];
		this.releasedStats = new bool[this.players];
		this.heldStats = new bool[this.players];
		this.pressedUseItem = new bool[this.players];
		this.releasedUseItem = new bool[this.players];
		this.heldUseItem = new bool[this.players];
		this.pressedUseHealth = new bool[this.players];
		this.releasedUseHealth = new bool[this.players];
		this.heldUseHealth = new bool[this.players];
		this.pressedItemA = new bool[this.players];
		this.releasedItemA = new bool[this.players];
		this.heldItemA = new bool[this.players];
		this.pressedItemB = new bool[this.players];
		this.releasedItemB = new bool[this.players];
		this.heldItemB = new bool[this.players];
		this.pressedItemX = new bool[this.players];
		this.releasedItemX = new bool[this.players];
		this.heldItemX = new bool[this.players];
		this.pressedItemY = new bool[this.players];
		this.releasedItemY = new bool[this.players];
		this.heldItemY = new bool[this.players];
		this.pressedItem1 = new bool[this.players];
		this.releasedItem1 = new bool[this.players];
		this.heldItem1 = new bool[this.players];
		this.pressedItem2 = new bool[this.players];
		this.releasedItem2 = new bool[this.players];
		this.heldItem2 = new bool[this.players];
		this.pressedItem3 = new bool[this.players];
		this.releasedItem3 = new bool[this.players];
		this.heldItem3 = new bool[this.players];
		this.pressedItem4 = new bool[this.players];
		this.releasedItem4 = new bool[this.players];
		this.heldItem4 = new bool[this.players];
		this.pressedItem5 = new bool[this.players];
		this.releasedItem5 = new bool[this.players];
		this.heldItem5 = new bool[this.players];
		this.pressedMenu = new bool[this.players];
		this.releasedMenu = new bool[this.players];
		this.heldMenu = new bool[this.players];
		this.pressedChat = new bool[this.players];
		this.pressedChatA = new bool[this.players];
		this.pressedSelectUp = new bool[this.players];
		this.pressedSelectDown = new bool[this.players];
		this.pressedSelectLeft = new bool[this.players];
		this.pressedSelectRight = new bool[this.players];
		this.pressedSelectNext = new bool[this.players];
		this.pressedSelectPrev = new bool[this.players];
		this.heldLeftK = new bool[this.players];
		this.heldRightK = new bool[this.players];
		this.heldUpK = new bool[this.players];
		this.heldDownK = new bool[this.players];
		this.heldAxisX = new float[this.players];
		this.heldAxisY = new float[this.players];
		this.justMovedToToolbar = new bool[this.players];
		this.rightTriggerKey = new string[this.players];
		this.lastRightTriggerVal = new float[this.players];
		this.leftTriggerKey = new string[this.players];
		this.lastLeftTriggerVal = new float[this.players];
		this.pressedInteractTime = new float[this.players];
		this.pressedCancelTime = new float[this.players];
		this.pressedQuestsTime = new float[this.players];
		this.pressedSpecialAbilityTime = new float[this.players];
		this.heldItemATime = new float[this.players];
		this.heldItemBTime = new float[this.players];
		this.heldItemXTime = new float[this.players];
		this.heldItemYTime = new float[this.players];
		this.initialPressAttackTrigger = new bool[this.players];
		this.initialPressSpecialAbilityTrigger = new bool[this.players];
		this.analogNEWSDir = new string[this.players];
		this.analogNEWSTime = new float[this.players];
		this.cantPressGameplayButtonsP = new int[this.playersWithClients];
		this.cantPressGameplayButtonsPB = new int[this.playersWithClients];
		this.cantPressGameplayButtonsDead = new int[this.playersWithClients];
		this.cantPressGameplayButtonsFrozen = new int[this.playersWithClients];
		this.cantPressGameplayButtonsEnraged = new int[this.playersWithClients];
		this.cantPressGameplayButtonsDizzy = new int[this.playersWithClients];
		this.cantPressGameplayButtonsDizzyB = new int[this.playersWithClients];
		this.cantPressGameplayButtonsElectrocuted = new int[this.playersWithClients];
		this.cantPressGameplayButtonsBite = new int[this.playersWithClients];
		this.cantPressGameplayButtonsTeleport = new int[this.playersWithClients];
		this.cantPressGameplayButtonsTrip = new int[this.playersWithClients];
		this.cantPressGameplayButtonsJump = new int[this.playersWithClients];
		this.cantPressGameplayButtonsFellInHole = new int[this.playersWithClients];
		this.cantPressGameplayButtonsCharge = new int[this.playersWithClients];
		this.cantPressGameplayButtonsCinematics = new int[this.playersWithClients];
		this.cantPressGameplayButtonsChatlog = new int[this.playersWithClients];
		this.cantPressGameplayButtonsAttract = new int[this.playersWithClients];
		this.keyboard = new ControllerScheme();
		this.xbox1 = new ControllerScheme();
		this.xbox2 = new ControllerScheme();
		this.xbox3 = new ControllerScheme();
		this.xbox4 = new ControllerScheme();
		this.keyboard.leftKey = "A";
		this.keyboard.rightKey = "D";
		this.keyboard.downKey = "S";
		this.keyboard.upKey = "W";
		this.keyboard.aimLeftKey = "";
		this.keyboard.aimRightKey = "";
		this.keyboard.aimDownKey = "";
		this.keyboard.aimUpKey = "";
		this.keyboard.selectLeftKey = "";
		this.keyboard.selectRightKey = "";
		this.keyboard.selectDownKey = "";
		this.keyboard.selectUpKey = "";
		this.keyboard.selectNext = "Mouse Wheel Down";
		this.keyboard.selectPrev = "Mouse Wheel Up";
		this.keyboard.attack = "Mouse0";
		this.keyboard.cancel = "Mouse1";
		this.keyboard.specialAbility = "Mouse1";
		this.keyboard.interact = "E";
		this.keyboard.inventory = "Q";
		this.keyboard.quests = "Tab";
		this.keyboard.stats = "R";
		this.keyboard.useItem = "";
		this.keyboard.useHealth = "F";
		this.keyboard.itemA = "";
		this.keyboard.itemB = "";
		this.keyboard.itemX = "";
		this.keyboard.itemY = "";
		this.keyboard.item1 = "Alpha1";
		this.keyboard.item2 = "Alpha2";
		this.keyboard.item3 = "Alpha3";
		this.keyboard.item4 = "Alpha4";
		this.keyboard.item5 = "Alpha5";
		this.xbox1.leftKey = Keys.Xbox1LStickLeft;
		this.xbox1.rightKey = Keys.Xbox1LStickRight;
		this.xbox1.downKey = Keys.Xbox1LStickDown;
		this.xbox1.upKey = Keys.Xbox1LStickUp;
		this.xbox1.aimLeftKey = Keys.Xbox1RStickLeft;
		this.xbox1.aimRightKey = Keys.Xbox1RStickRight;
		this.xbox1.aimDownKey = Keys.Xbox1RStickDown;
		this.xbox1.aimUpKey = Keys.Xbox1RStickUp;
		this.xbox1.selectLeftKey = Keys.Xbox1DPadLeft;
		this.xbox1.selectRightKey = Keys.Xbox1DPadRight;
		this.xbox1.selectDownKey = Keys.Xbox1DPadDown;
		this.xbox1.selectUpKey = Keys.Xbox1DPadUp;
		this.xbox1.attack = Keys.Xbox1TriggerRight;
		this.xbox1.cancel = Keys.Xbox1B;
		this.xbox1.interact = Keys.Xbox1A;
		this.xbox1.inventory = Keys.Xbox1X;
		this.xbox1.quests = Keys.Xbox1Y;
		this.xbox1.stats = Keys.Xbox1Back;
		this.xbox1.useItem = "";
		this.xbox1.specialAbility = Keys.Xbox1TriggerLeft;
		this.xbox1.itemA = Keys.Xbox1A;
		this.xbox1.itemB = Keys.Xbox1B;
		this.xbox1.itemX = Keys.Xbox1X;
		this.xbox1.itemY = Keys.Xbox1Y;
		this.xbox1.menu = Keys.Xbox1Start;
		this.xbox1.item1 = "";
		this.xbox1.item2 = "";
		this.xbox1.item3 = "";
		this.xbox1.item4 = "";
		this.xbox1.item5 = "";
		this.xbox1.selectNext = Keys.Xbox1BumperRight;
		this.xbox1.selectPrev = Keys.Xbox1BumperLeft;
		this.xbox2.leftKey = Keys.Xbox2LStickLeft;
		this.xbox2.rightKey = Keys.Xbox2LStickRight;
		this.xbox2.downKey = Keys.Xbox2LStickDown;
		this.xbox2.upKey = Keys.Xbox2LStickUp;
		this.xbox2.aimLeftKey = Keys.Xbox2RStickLeft;
		this.xbox2.aimRightKey = Keys.Xbox2RStickRight;
		this.xbox2.aimDownKey = Keys.Xbox2RStickDown;
		this.xbox2.aimUpKey = Keys.Xbox2RStickUp;
		this.xbox2.selectLeftKey = Keys.Xbox2DPadLeft;
		this.xbox2.selectRightKey = Keys.Xbox2DPadRight;
		this.xbox2.selectDownKey = Keys.Xbox2DPadDown;
		this.xbox2.selectUpKey = Keys.Xbox2DPadUp;
		this.xbox2.attack = Keys.Xbox2TriggerRight;
		this.xbox2.cancel = Keys.Xbox2B;
		this.xbox2.interact = Keys.Xbox2A;
		this.xbox2.inventory = Keys.Xbox2X;
		this.xbox2.quests = Keys.Xbox2Y;
		this.xbox2.stats = Keys.Xbox2Back;
		this.xbox2.useItem = "";
		this.xbox2.specialAbility = Keys.Xbox2TriggerLeft;
		this.xbox2.itemA = Keys.Xbox2A;
		this.xbox2.itemB = Keys.Xbox2B;
		this.xbox2.itemX = Keys.Xbox2X;
		this.xbox2.itemY = Keys.Xbox2Y;
		this.xbox2.menu = Keys.Xbox2Start;
		this.xbox2.item1 = "";
		this.xbox2.item2 = "";
		this.xbox2.item3 = "";
		this.xbox2.item4 = "";
		this.xbox2.item5 = "";
		this.xbox2.selectNext = Keys.Xbox2BumperRight;
		this.xbox2.selectPrev = Keys.Xbox2BumperLeft;
		this.xbox3.leftKey = Keys.Xbox3LStickLeft;
		this.xbox3.rightKey = Keys.Xbox3LStickRight;
		this.xbox3.downKey = Keys.Xbox3LStickDown;
		this.xbox3.upKey = Keys.Xbox3LStickUp;
		this.xbox3.aimLeftKey = Keys.Xbox3RStickLeft;
		this.xbox3.aimRightKey = Keys.Xbox3RStickRight;
		this.xbox3.aimDownKey = Keys.Xbox3RStickDown;
		this.xbox3.aimUpKey = Keys.Xbox3RStickUp;
		this.xbox3.selectLeftKey = Keys.Xbox3DPadLeft;
		this.xbox3.selectRightKey = Keys.Xbox3DPadRight;
		this.xbox3.selectDownKey = Keys.Xbox3DPadDown;
		this.xbox3.selectUpKey = Keys.Xbox3DPadUp;
		this.xbox3.attack = Keys.Xbox3TriggerRight;
		this.xbox3.cancel = Keys.Xbox3B;
		this.xbox3.interact = Keys.Xbox3A;
		this.xbox3.inventory = Keys.Xbox3X;
		this.xbox3.quests = Keys.Xbox3Y;
		this.xbox3.stats = Keys.Xbox3Back;
		this.xbox3.useItem = "";
		this.xbox3.specialAbility = Keys.Xbox3TriggerLeft;
		this.xbox3.itemA = Keys.Xbox3A;
		this.xbox3.itemB = Keys.Xbox3B;
		this.xbox3.itemX = Keys.Xbox3X;
		this.xbox3.itemY = Keys.Xbox3Y;
		this.xbox3.menu = Keys.Xbox3Start;
		this.xbox3.item1 = "";
		this.xbox3.item2 = "";
		this.xbox3.item3 = "";
		this.xbox3.item4 = "";
		this.xbox3.item5 = "";
		this.xbox3.selectNext = Keys.Xbox3BumperRight;
		this.xbox3.selectPrev = Keys.Xbox3BumperLeft;
		this.xbox4.leftKey = Keys.Xbox4LStickLeft;
		this.xbox4.rightKey = Keys.Xbox4LStickRight;
		this.xbox4.downKey = Keys.Xbox4LStickDown;
		this.xbox4.upKey = Keys.Xbox4LStickUp;
		this.xbox4.aimLeftKey = Keys.Xbox4RStickLeft;
		this.xbox4.aimRightKey = Keys.Xbox4RStickRight;
		this.xbox4.aimDownKey = Keys.Xbox4RStickDown;
		this.xbox4.aimUpKey = Keys.Xbox4RStickUp;
		this.xbox4.selectLeftKey = Keys.Xbox4DPadLeft;
		this.xbox4.selectRightKey = Keys.Xbox4DPadRight;
		this.xbox4.selectDownKey = Keys.Xbox4DPadDown;
		this.xbox4.selectUpKey = Keys.Xbox4DPadUp;
		this.xbox4.attack = Keys.Xbox4TriggerRight;
		this.xbox4.cancel = Keys.Xbox4B;
		this.xbox4.interact = Keys.Xbox4A;
		this.xbox4.inventory = Keys.Xbox4X;
		this.xbox4.quests = Keys.Xbox4Y;
		this.xbox4.stats = Keys.Xbox4Back;
		this.xbox4.useItem = "";
		this.xbox4.specialAbility = Keys.Xbox4TriggerLeft;
		this.xbox4.itemA = Keys.Xbox4A;
		this.xbox4.itemB = Keys.Xbox4B;
		this.xbox4.itemX = Keys.Xbox4X;
		this.xbox4.itemY = Keys.Xbox4Y;
		this.xbox4.menu = Keys.Xbox4Start;
		this.xbox4.item1 = "";
		this.xbox4.item2 = "";
		this.xbox4.item3 = "";
		this.xbox4.item4 = "";
		this.xbox4.item5 = "";
		this.xbox4.selectNext = Keys.Xbox4BumperRight;
		this.xbox4.selectPrev = Keys.Xbox4BumperLeft;
		this.SetInGameControllers();
		if (this.gc.sessionDataBig.player1Controller == null)
		{
			if (this.gc.consoleVersion)
			{
				this.gc.sessionDataBig.player1Controller = "Gamepad";
			}
			else
			{
				this.gc.sessionDataBig.player1Controller = "Keyboard";
			}
		}
		if (this.gc.sessionDataBig.player2Controller == null)
		{
			this.gc.sessionDataBig.player2Controller = "Gamepad";
		}
		if (this.gc.sessionDataBig.player1Keyboard == null)
		{
			this.gc.sessionDataBig.player1Keyboard = this.TransferToMyScheme(this.keyboard);
		}
		if (this.gc.sessionDataBig.player1Gamepad == null)
		{
			this.gc.sessionDataBig.player1Gamepad = this.TransferToMyScheme(this.xbox1);
		}
		if (this.gc.sessionDataBig.player2Gamepad == null)
		{
			this.gc.sessionDataBig.player2Gamepad = this.TransferToMyScheme(this.xbox2);
		}
		if (this.gc.fourPlayerMode)
		{
			this.gc.sessionDataBig.player3Gamepad = this.TransferToMyScheme(this.xbox3);
			this.gc.sessionDataBig.player4Gamepad = this.TransferToMyScheme(this.xbox4);
		}
		this.rightTriggerKey[0] = "AttackJ";
		this.rightTriggerKey[1] = "AttackJ";
		this.rightTriggerKey[2] = "AttackJ";
		this.rightTriggerKey[3] = "AttackJ";
		this.leftTriggerKey[0] = "SpecialAbilityJ";
		this.leftTriggerKey[1] = "SpecialAbilityJ";
		this.leftTriggerKey[2] = "SpecialAbilityJ";
		this.leftTriggerKey[3] = "SpecialAbilityJ";
		this.player[0] = this.gc.playerAgent;
		this.player[1] = this.gc.playerAgent2;
		this.player[2] = this.gc.playerAgent3;
		this.player[3] = this.gc.playerAgent4;
		this.buttonA = this.buttonClear;
		this.buttonB = this.buttonClear;
		this.buttonX = this.buttonClear;
		this.buttonY = this.buttonClear;
		this.buttonDPad = this.buttonClear;
		this.buttonAnalogL = this.buttonClear;
		this.buttonAnalogR = this.buttonClear;
		this.buttonStart = this.buttonClear;
		this.buttonBack = this.buttonClear;
		this.buttonLB = this.buttonClear;
		this.buttonRB = this.buttonClear;
		this.buttonLT = this.buttonClear;
		this.buttonRT = this.buttonClear;
		if (this.gc.switchVersion)
		{
			this.buttonA = this.gr.gamepadButtons[14];
			this.buttonB = this.gr.gamepadButtons[15];
			this.buttonX = this.gr.gamepadButtons[16];
			this.buttonY = this.gr.gamepadButtons[17];
			this.buttonDPad = this.gr.gamepadButtons[38];
			this.buttonAnalogL = this.gr.gamepadButtons[6];
			this.buttonAnalogR = this.gr.gamepadButtons[7];
			this.buttonStart = this.gr.gamepadButtons[19];
			this.buttonBack = this.gr.gamepadButtons[18];
			this.buttonLB = this.gr.gamepadButtons[20];
			this.buttonRB = this.gr.gamepadButtons[21];
			this.buttonLT = this.gr.gamepadButtons[22];
			this.buttonRT = this.gr.gamepadButtons[23];
		}
		else if (this.gc.sessionDataBig.buttonImagesG1 == "NintendoSwitch")
		{
			this.buttonA = this.gr.gamepadButtons[15];
			this.buttonB = this.gr.gamepadButtons[14];
			this.buttonX = this.gr.gamepadButtons[17];
			this.buttonY = this.gr.gamepadButtons[16];
			this.buttonDPad = this.gr.gamepadButtons[38];
			this.buttonAnalogL = this.gr.gamepadButtons[6];
			this.buttonAnalogR = this.gr.gamepadButtons[7];
			this.buttonStart = this.gr.gamepadButtons[19];
			this.buttonBack = this.gr.gamepadButtons[18];
			this.buttonLB = this.gr.gamepadButtons[20];
			this.buttonRB = this.gr.gamepadButtons[21];
			this.buttonLT = this.gr.gamepadButtons[22];
			this.buttonRT = this.gr.gamepadButtons[23];
		}
		else if (this.gc.ps4Version || this.gc.sessionDataBig.buttonImagesG1 == "PlayStation")
		{
			this.buttonA = this.gr.gamepadButtons[24];
			this.buttonB = this.gr.gamepadButtons[25];
			this.buttonX = this.gr.gamepadButtons[26];
			this.buttonY = this.gr.gamepadButtons[27];
			this.buttonDPad = this.gr.gamepadButtons[41];
			this.buttonAnalogL = this.gr.gamepadButtons[6];
			this.buttonAnalogR = this.gr.gamepadButtons[7];
			this.buttonStart = this.gr.gamepadButtons[29];
			this.buttonBack = this.gr.gamepadButtons[28];
			this.buttonLB = this.gr.gamepadButtons[30];
			this.buttonRB = this.gr.gamepadButtons[31];
			this.buttonLT = this.gr.gamepadButtons[32];
			this.buttonRT = this.gr.gamepadButtons[33];
		}
		else if (this.gc.xboxVersion || this.gc.sessionDataBig.buttonImagesG1 == "XboxOne")
		{
			this.buttonA = this.gr.gamepadButtons[34];
			this.buttonB = this.gr.gamepadButtons[35];
			this.buttonX = this.gr.gamepadButtons[36];
			this.buttonY = this.gr.gamepadButtons[37];
			this.buttonDPad = this.gr.gamepadButtons[4];
			this.buttonAnalogL = this.gr.gamepadButtons[6];
			this.buttonAnalogR = this.gr.gamepadButtons[7];
			this.buttonStart = this.gr.gamepadButtons[40];
			this.buttonBack = this.gr.gamepadButtons[39];
			this.buttonLB = this.gr.gamepadButtons[10];
			this.buttonRB = this.gr.gamepadButtons[11];
			this.buttonLT = this.gr.gamepadButtons[12];
			this.buttonRT = this.gr.gamepadButtons[13];
		}
		else
		{
			this.buttonA = this.gr.gamepadButtons[0];
			this.buttonB = this.gr.gamepadButtons[1];
			this.buttonX = this.gr.gamepadButtons[2];
			this.buttonY = this.gr.gamepadButtons[3];
			this.buttonDPad = this.gr.gamepadButtons[4];
			this.buttonAnalogL = this.gr.gamepadButtons[6];
			this.buttonAnalogR = this.gr.gamepadButtons[7];
			this.buttonStart = this.gr.gamepadButtons[9];
			this.buttonBack = this.gr.gamepadButtons[8];
			this.buttonLB = this.gr.gamepadButtons[10];
			this.buttonRB = this.gr.gamepadButtons[11];
			this.buttonLT = this.gr.gamepadButtons[12];
			this.buttonRT = this.gr.gamepadButtons[13];
		}
		this.buttonClear = this.gr.gui[0];
		this.leftStr = new string[this.players];
		this.rightStr = new string[this.players];
		this.downStr = new string[this.players];
		this.upStr = new string[this.players];
		this.aimLeftStr = new string[this.players];
		this.aimRightStr = new string[this.players];
		this.aimDownStr = new string[this.players];
		this.aimUpStr = new string[this.players];
		this.selectLeftStr = new string[this.players];
		this.selectRightStr = new string[this.players];
		this.selectDownStr = new string[this.players];
		this.selectUpStr = new string[this.players];
		this.selectNextStr = new string[this.players];
		this.selectPrevStr = new string[this.players];
		this.attackStr = new string[this.players];
		this.cancelStr = new string[this.players];
		this.specialAbilityStr = new string[this.players];
		this.interactStr = new string[this.players];
		this.inventoryStr = new string[this.players];
		this.questsStr = new string[this.players];
		this.statsStr = new string[this.players];
		this.useItemStr = new string[this.players];
		this.useHealthStr = new string[this.players];
		this.itemAStr = new string[this.players];
		this.itemBStr = new string[this.players];
		this.itemXStr = new string[this.players];
		this.itemYStr = new string[this.players];
		this.item1Str = new string[this.players];
		this.item2Str = new string[this.players];
		this.item3Str = new string[this.players];
		this.item4Str = new string[this.players];
		this.item5Str = new string[this.players];
		this.menuJStr = new string[this.players];
		this.chatStr = new string[this.players];
		this.chatAStr = new string[this.players];
		for (int i = 0; i < this.players; i++)
		{
			string text;
			if (i == 0)
			{
				if (this.gc.playerAgent.controllerTypeSpecific == "Keyboard")
				{
					text = "K";
				}
				else
				{
					text = "J";
				}
			}
			else
			{
				text = "J";
			}
			this.leftStr[i] = "Left" + text;
			this.rightStr[i] = "Right" + text;
			this.downStr[i] = "Down" + text;
			this.upStr[i] = "Up" + text;
			this.aimLeftStr[i] = "AimLeft" + text;
			this.aimRightStr[i] = "AimRight" + text;
			this.aimDownStr[i] = "AimDown" + text;
			this.aimUpStr[i] = "AimUp" + text;
			this.selectLeftStr[i] = "SelectLeftJ";
			this.selectRightStr[i] = "SelectRightJ";
			this.selectDownStr[i] = "SelectDownJ";
			this.selectUpStr[i] = "SelectUpJ";
			this.selectNextStr[i] = "SelectNext" + text;
			this.selectPrevStr[i] = "SelectPrev" + text;
			this.attackStr[i] = "Attack" + text;
			this.cancelStr[i] = "Cancel" + text;
			this.specialAbilityStr[i] = "SpecialAbility" + text;
			this.interactStr[i] = "Interact" + text;
			this.inventoryStr[i] = "Inventory" + text;
			this.questsStr[i] = "Quests" + text;
			this.statsStr[i] = "Stats" + text;
			this.useItemStr[i] = "UseItem" + text;
			this.useHealthStr[i] = "UseHealth" + text;
			this.itemAStr[i] = "ItemA" + text;
			this.itemBStr[i] = "ItemB" + text;
			this.itemXStr[i] = "ItemX" + text;
			this.itemYStr[i] = "ItemY" + text;
			this.item1Str[i] = "Item1" + text;
			this.item2Str[i] = "Item2" + text;
			this.item3Str[i] = "Item3" + text;
			this.item4Str[i] = "Item4" + text;
			this.item5Str[i] = "Item5" + text;
			this.menuJStr[i] = "MenuJ" + text;
			this.chatStr[i] = "Chat" + text;
			this.chatAStr[i] = "ChatA" + text;
		}
		this.doAnalogNewsChange = new bool[4];
		this.analogNewsUpdateHelperRunning = new bool[4];
		this.startedNewAnalogNEWS = new bool[4];
		yield break;
	}

	public void RealAwakeB()
	{
		base.StartCoroutine(this.RealAwakeB2());
	}

	private IEnumerator RealAwakeB2()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		if (!this.gc.coopMode)
		{
			if (!this.gc.fourPlayerMode)
			{
				goto IL_00A3;
			}
		}
		while (this.gc.playerAgent2 == null)
		{
			yield return null;
		}
		IL_00A3:
		if (this.gc.fourPlayerMode)
		{
			while (this.gc.playerAgent3 == null)
			{
				yield return null;
			}
			while (this.gc.playerAgent4 == null)
			{
				yield return null;
			}
		}
		this.player[0] = this.gc.playerAgent;
		this.player[1] = this.gc.playerAgent2;
		this.player[2] = this.gc.playerAgent3;
		this.player[3] = this.gc.playerAgent4;
		yield break;
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		this.realStarted = true;
		for (int i = 0; i < this.players; i++)
		{
			if (i == 0 || (this.gc.coopMode && i <= 1) || this.gc.fourPlayerMode)
			{
				this.ChangeKeys(i + 1, this.player[i].controllerTypeSpecific, false);
				this.inventory[i] = this.player[i].inventory.gameObject;
				this.mainGUI[i] = this.player[i].mainGUI;
				this.worldSpaceGUI[i] = this.player[i].worldSpaceGUI;
				this.invInterface[i] = this.mainGUI[i].invInterface;
			}
		}
		this.myCamera = this.gc.cameraScript;
		if (this.keyboardPlayer != null)
		{
			foreach (object obj in this.keyboardPlayer.mainGUI.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.gameObject.name == "InvButton" || transform.gameObject.name == "QuestButton" || transform.gameObject.name == "CharacterButton")
				{
					transform.GetComponent<Button>().interactable = true;
				}
			}
		}
	}

	public void SetTitleControllers()
	{
		if (ReInput.controllers.joystickCount > 0 && ReInput.controllers.Joysticks[0] != null)
		{
			this.rewiredPlayer[0].controllers.AddController(ReInput.controllers.Joysticks[0], true);
		}
		this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
		this.rewiredPlayer[1].controllers.ClearAllControllers();
		if (ReInput.controllers.joystickCount > 1 && ReInput.controllers.Joysticks[1] != null)
		{
			this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[1], true);
		}
		this.rewiredPlayer[1].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
		this.rewiredPlayer[2].controllers.ClearAllControllers();
		if (ReInput.controllers.joystickCount > 2 && ReInput.controllers.Joysticks[2] != null)
		{
			this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[2], true);
		}
		this.rewiredPlayer[2].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
		this.rewiredPlayer[3].controllers.ClearAllControllers();
		if (ReInput.controllers.joystickCount > 3 && ReInput.controllers.Joysticks[3] != null)
		{
			this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[3], true);
		}
		this.rewiredPlayer[3].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
	}

	public void SetInGameControllers()
	{
		base.StartCoroutine(this.SetInGameControllers2());
	}

	private IEnumerator SetInGameControllers2()
	{
		bool usingFix = false;
		if (!this.gc.menuGUI.titleScreen)
		{
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
		}
		while (this.rewiredPlayer[0] == null)
		{
			yield return null;
		}
		this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(false, ControllerType.Keyboard, "Default", "Default");
		this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Default", "Default");
		if (this.gc.playerAgent.controllerTypeSpecific == "Keyboard" || this.gc.sessionDataBig.player1Controller == "Keyboard")
		{
			if (usingFix)
			{
				Debug.Log("F1");
			}
			this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(true, ControllerType.Keyboard, "Keyboard", "Default");
			this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
			if (this.gc.debugMode)
			{
				this.gc.playerAgent.controllerTypeSpecific = "Keyboard";
				this.gc.sessionDataBig.player1Controller = "Keyboard";
			}
		}
		else
		{
			if (usingFix)
			{
				Debug.Log("F2");
			}
			this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(false, ControllerType.Keyboard, "Keyboard", "Default");
			this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
			if (this.gc.debugMode)
			{
				this.gc.playerAgent.controllerTypeSpecific = "Gamepad";
				this.gc.sessionDataBig.player1Controller = "Gamepad";
			}
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode || this.gc.menuGUI.titleScreen || !this.gc.coopMode)
		{
			bool flag = false;
			if (usingFix)
			{
				Debug.Log("F3");
			}
			if (this.gc.playerAgent.controllerTypeSpecific == "Keyboard" || this.gc.sessionDataBig.player1Controller == "Keyboard")
			{
				this.rewiredPlayer[1].controllers.ClearAllControllers();
				if (usingFix)
				{
					Debug.Log("F4");
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[0])
				{
					if (usingFix)
					{
						Debug.Log("F5");
					}
					if (ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]] != null && !usingFix)
					{
						this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]], true);
						ReInput.userDataStore.Load();
						flag = true;
					}
					else if (ReInput.controllers.Joysticks.Count > 1 && ReInput.controllers.Joysticks[1] != null)
					{
						if (usingFix)
						{
							Debug.Log("F6");
						}
						this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[1], true);
						ReInput.userDataStore.Load();
						flag = true;
					}
				}
				if (this.gc.fourPlayerMode)
				{
					if (usingFix)
					{
						Debug.Log("F7");
					}
					this.rewiredPlayer[2].controllers.ClearAllControllers();
					if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[1])
					{
						if (usingFix)
						{
							Debug.Log("F8");
						}
						if (ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]] != null && !usingFix)
						{
							this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]], true);
							ReInput.userDataStore.Load();
							flag = true;
						}
						else if (ReInput.controllers.Joysticks.Count > 2 && ReInput.controllers.Joysticks[2] != null)
						{
							if (usingFix)
							{
								Debug.Log("F9");
							}
							this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[2], true);
							ReInput.userDataStore.Load();
							flag = true;
						}
					}
					this.rewiredPlayer[3].controllers.ClearAllControllers();
					if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[2])
					{
						if (usingFix)
						{
							Debug.Log("F10");
						}
						if (ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]] != null && !usingFix)
						{
							this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]], true);
							ReInput.userDataStore.Load();
							flag = true;
						}
						else if (ReInput.controllers.Joysticks.Count > 3 && ReInput.controllers.Joysticks[3] != null)
						{
							if (usingFix)
							{
								Debug.Log("F11");
							}
							this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[3], true);
							ReInput.userDataStore.Load();
							flag = true;
						}
					}
				}
			}
			else if (usingFix && !this.gc.menuGUI.titleScreen)
			{
				if (usingFix)
				{
					Debug.Log("F12");
				}
				this.rewiredPlayer[0].controllers.ClearAllControllers();
				if (ReInput.controllers.Joysticks.Count > this.gc.sessionDataBig.joystickAssignments[0] && ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]] != null)
				{
					if (usingFix)
					{
						Debug.Log("F13");
					}
					this.rewiredPlayer[0].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]], true);
					ReInput.userDataStore.Load();
				}
				this.rewiredPlayer[1].controllers.ClearAllControllers();
				if (ReInput.controllers.Joysticks.Count > this.gc.sessionDataBig.joystickAssignments[1] && ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]] != null)
				{
					if (usingFix)
					{
						Debug.Log("F14");
					}
					this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]], true);
					ReInput.userDataStore.Load();
				}
				if (this.gc.fourPlayerMode)
				{
					this.rewiredPlayer[2].controllers.ClearAllControllers();
					if (ReInput.controllers.Joysticks.Count > this.gc.sessionDataBig.joystickAssignments[2] && ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]] != null)
					{
						if (usingFix)
						{
							Debug.Log("F15");
						}
						this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]], true);
						ReInput.userDataStore.Load();
					}
					if (ReInput.controllers.Joysticks.Count > this.gc.sessionDataBig.joystickAssignments[3])
					{
						this.rewiredPlayer[3].controllers.ClearAllControllers();
						if (ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[3]] != null)
						{
							if (usingFix)
							{
								Debug.Log("F16");
							}
							this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[3]], true);
							ReInput.userDataStore.Load();
						}
					}
				}
			}
			if (!flag && this.gc.menuGUI.titleScreen)
			{
				if (usingFix)
				{
					Debug.Log("F17");
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[0])
				{
					this.rewiredPlayer[0].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[1])
				{
					this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[2])
				{
					this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[3])
				{
					this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[3]], true);
				}
				ReInput.userDataStore.Load();
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode || !this.gc.coopMode)
			{
				if (usingFix)
				{
					Debug.Log("F18");
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[0])
				{
					this.rewiredPlayer[0].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[1])
				{
					this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[2])
				{
					this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[3])
				{
					this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[3]], true);
				}
				ReInput.userDataStore.Load();
				this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
				this.rewiredPlayer[1].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
				if (this.gc.fourPlayerMode)
				{
					if (usingFix)
					{
						Debug.Log("F19");
					}
					this.rewiredPlayer[2].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
					this.rewiredPlayer[3].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
				}
				if (this.gc.playerAgent.controllerTypeSpecific == "Keyboard" || this.gc.sessionDataBig.player1Controller == "Keyboard")
				{
					this.rewiredPlayer[0].controllers.ClearControllersOfType<Joystick>();
				}
				if (this.changingKeyboardGamepad)
				{
					if (this.gc.playerAgent.controllerTypeSpecific == "Keyboard" || this.gc.sessionDataBig.player1Controller == "Keyboard")
					{
						this.rewiredPlayer[0].controllers.ClearControllersOfType<Joystick>();
						this.rewiredPlayer[1].controllers.ClearControllersOfType<Joystick>();
						this.rewiredPlayer[2].controllers.ClearControllersOfType<Joystick>();
						this.rewiredPlayer[3].controllers.ClearControllersOfType<Joystick>();
						if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[1])
						{
							this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]], true);
						}
						if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[2])
						{
							this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]], true);
						}
						if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[3])
						{
							this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[3]], true);
						}
					}
					else
					{
						this.rewiredPlayer[0].controllers.ClearControllersOfType<Joystick>();
						this.rewiredPlayer[1].controllers.ClearControllersOfType<Joystick>();
						this.rewiredPlayer[2].controllers.ClearControllersOfType<Joystick>();
						this.rewiredPlayer[3].controllers.ClearControllersOfType<Joystick>();
						if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[0])
						{
							this.rewiredPlayer[0].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]], true);
						}
						if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[1])
						{
							this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]], true);
						}
						if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[2])
						{
							this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]], true);
						}
						if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[3])
						{
							this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[3]], true);
						}
					}
				}
			}
		}
		else
		{
			if (usingFix)
			{
				Debug.Log("F20");
			}
			if (this.gc.playerAgent.controllerTypeSpecific != "Keyboard" || this.gc.sessionDataBig.player1Controller != "Keyboard")
			{
				if (usingFix)
				{
					Debug.Log("F21");
				}
				this.rewiredPlayer[0].controllers.ClearAllControllers();
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[0])
				{
					if (usingFix)
					{
						Debug.Log("F22");
					}
					if (ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]] != null && !usingFix)
					{
						this.rewiredPlayer[0].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[0]], true);
						ReInput.userDataStore.Load();
						Debug.Log("Normal");
					}
					else if (ReInput.controllers.Joysticks.Count > 1)
					{
						if (usingFix)
						{
							Debug.Log("F23");
						}
						if (ReInput.controllers.Joysticks[1] != null)
						{
							if (usingFix)
							{
								Debug.Log("F24");
							}
							this.rewiredPlayer[0].controllers.AddController(ReInput.controllers.Joysticks[1], true);
							ReInput.userDataStore.Load();
							Debug.Log("Other");
						}
					}
				}
				this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(true, ControllerType.Joystick, "Gamepad", "Default");
				this.rewiredPlayer[1].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
				this.rewiredPlayer[2].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
				this.rewiredPlayer[3].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
			}
			else
			{
				this.rewiredPlayer[0].controllers.ClearAllControllers();
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[1])
				{
					this.rewiredPlayer[1].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[1]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[2])
				{
					this.rewiredPlayer[2].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[2]], true);
				}
				if (ReInput.controllers.joystickCount > this.gc.sessionDataBig.joystickAssignments[3])
				{
					this.rewiredPlayer[3].controllers.AddController(ReInput.controllers.Joysticks[this.gc.sessionDataBig.joystickAssignments[3]], true);
				}
				ReInput.userDataStore.Load();
				if (usingFix)
				{
					Debug.Log("F25");
				}
				this.rewiredPlayer[0].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
				this.rewiredPlayer[1].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
				this.rewiredPlayer[2].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
				this.rewiredPlayer[3].controllers.maps.SetMapsEnabled(false, ControllerType.Joystick, "Gamepad", "Default");
			}
		}
		if (this.gc.demoMode)
		{
			this.rewiredPlayer[0].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
			this.rewiredPlayer[1].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
			this.rewiredPlayer[2].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
			this.rewiredPlayer[3].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
		}
		else if (this.resetControls && !this.gc.demoMode)
		{
			Debug.Log("RESET CONTROLS");
			this.rewiredPlayer[0].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
			this.rewiredPlayer[0].controllers.maps.LoadDefaultMaps(ControllerType.Keyboard);
			this.rewiredPlayer[0].controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
			this.rewiredPlayer[1].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
			this.rewiredPlayer[1].controllers.maps.LoadDefaultMaps(ControllerType.Keyboard);
			this.rewiredPlayer[1].controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
			this.rewiredPlayer[2].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
			this.rewiredPlayer[2].controllers.maps.LoadDefaultMaps(ControllerType.Keyboard);
			this.rewiredPlayer[2].controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
			this.rewiredPlayer[3].controllers.maps.LoadDefaultMaps(ControllerType.Joystick);
			this.rewiredPlayer[3].controllers.maps.LoadDefaultMaps(ControllerType.Keyboard);
			this.rewiredPlayer[3].controllers.maps.LoadDefaultMaps(ControllerType.Mouse);
		}
		yield break;
	}

	public ControllerScheme TransferToMyScheme(ControllerScheme existingScheme)
	{
		return new ControllerScheme
		{
			leftKey = existingScheme.leftKey,
			rightKey = existingScheme.rightKey,
			downKey = existingScheme.downKey,
			upKey = existingScheme.upKey,
			aimLeftKey = existingScheme.aimLeftKey,
			aimRightKey = existingScheme.aimRightKey,
			aimDownKey = existingScheme.aimDownKey,
			aimUpKey = existingScheme.aimUpKey,
			selectLeftKey = existingScheme.selectLeftKey,
			selectRightKey = existingScheme.selectRightKey,
			selectDownKey = existingScheme.selectDownKey,
			selectUpKey = existingScheme.selectUpKey,
			selectNext = existingScheme.selectNext,
			selectPrev = existingScheme.selectPrev,
			attack = existingScheme.attack,
			cancel = existingScheme.cancel,
			specialAbility = existingScheme.specialAbility,
			interact = existingScheme.interact,
			inventory = existingScheme.inventory,
			quests = existingScheme.quests,
			stats = existingScheme.stats,
			useItem = existingScheme.useItem,
			useHealth = existingScheme.useHealth,
			itemA = existingScheme.itemA,
			itemB = existingScheme.itemB,
			itemX = existingScheme.itemX,
			itemY = existingScheme.itemY,
			menu = existingScheme.menu,
			chat = existingScheme.chat,
			chatA = existingScheme.chatA,
			item1 = existingScheme.item1,
			item2 = existingScheme.item2,
			item3 = existingScheme.item3,
			item4 = existingScheme.item4,
			item5 = existingScheme.item5,
			selectNext = existingScheme.selectNext,
			selectPrev = existingScheme.selectPrev
		};
	}

	public void ChangeKeys(int playerNum, string playerScheme, bool reset)
	{
		ControllerScheme controllerScheme = this.TransferToMyScheme(this.keyboard);
		if (this.gc.sessionDataBig.player1Keyboard != null && !this.gc.debugMode)
		{
			if (playerNum == 1)
			{
				if (this.gc.sessionDataBig.player1Controller == "Keyboard" || this.gc.levelEditing || this.gc.wasLevelEditing)
				{
					this.player[0].controllerType = "Keyboard";
					this.controller1 = "Keyboard";
					this.keyboardPlayer = this.player[0];
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.keyboard);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player1Keyboard);
					return;
				}
				else if (this.gc.sessionDataBig.player1Controller == "Gamepad")
				{
					this.player[0].controllerType = "Gamepad";
					this.controller1 = "Xbox";
					this.keyboardPlayer = null;
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.xbox1);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player1Gamepad);
					return;
				}
			}
			else if (playerNum == 2)
			{
				if (this.player[1] != null)
				{
					this.player[1].controllerType = "Gamepad";
				}
				this.controller2 = "Xbox";
				if (this.gc.sessionDataBig.player1Controller == "Keyboard")
				{
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.xbox1);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player1Gamepad);
					return;
				}
				else
				{
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.xbox2);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player2Gamepad);
					return;
				}
			}
			else if (playerNum == 3)
			{
				if (this.player[2] != null)
				{
					this.player[2].controllerType = "Gamepad";
				}
				this.controller3 = "Xbox";
				if (this.gc.sessionDataBig.player1Controller == "Keyboard")
				{
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.xbox2);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player2Gamepad);
					return;
				}
				else
				{
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.xbox3);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player3Gamepad);
					return;
				}
			}
			else if (playerNum == 4)
			{
				if (this.player[3] != null)
				{
					this.player[3].controllerType = "Gamepad";
				}
				this.controller4 = "Xbox";
				if (this.gc.sessionDataBig.player1Controller == "Keyboard")
				{
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.xbox3);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player3Gamepad);
					return;
				}
				else
				{
					if (reset)
					{
						controllerScheme = this.TransferToMyScheme(this.xbox4);
						return;
					}
					controllerScheme = this.TransferToMyScheme(this.gc.sessionDataBig.player4Gamepad);
					return;
				}
			}
		}
		else
		{
			if (playerScheme == "Xbox")
			{
				if (playerNum == 1)
				{
					controllerScheme = this.xbox1;
				}
				if (playerNum == 2)
				{
					if (this.controller1 == "Xbox")
					{
						controllerScheme = this.xbox2;
					}
					else
					{
						controllerScheme = this.xbox1;
					}
				}
				else if (playerNum == 3)
				{
					if (this.controller1 == "Xbox")
					{
						controllerScheme = this.xbox3;
					}
					else
					{
						controllerScheme = this.xbox2;
					}
				}
				else if (playerNum == 4)
				{
					if (this.controller1 == "Xbox")
					{
						controllerScheme = this.xbox4;
					}
					else
					{
						controllerScheme = this.xbox3;
					}
				}
			}
			else if (playerScheme == "Keyboard")
			{
				controllerScheme = this.keyboard;
			}
			if (controllerScheme == this.keyboard)
			{
				if (playerNum == 1)
				{
					this.controller1 = "Keyboard";
					this.player[0].controllerType = "Keyboard";
					this.keyboardPlayer = this.player[0];
					return;
				}
				if (playerNum == 2)
				{
					this.controller2 = "Keyboard";
					this.player[1].controllerType = "Keyboard";
					this.keyboardPlayer = this.player[1];
					return;
				}
			}
			else if (controllerScheme == this.xbox1 || controllerScheme == this.xbox2 || controllerScheme == this.xbox3 || controllerScheme == this.xbox4)
			{
				if (playerNum == 1)
				{
					this.controller1 = "Xbox";
					this.player[0].controllerType = "Gamepad";
					return;
				}
				if (playerNum == 2)
				{
					this.controller2 = "Xbox";
					this.player[1].controllerType = "Gamepad";
					return;
				}
				if (playerNum == 3)
				{
					this.controller3 = "Xbox";
					this.player[2].controllerType = "Gamepad";
					return;
				}
				if (playerNum == 4)
				{
					this.controller4 = "Xbox";
					this.player[3].controllerType = "Gamepad";
				}
			}
		}
	}

	public void SetCantPressGameplayButtons(string myType, int myStatus, int playerNum)
	{
		bool flag = false;
		if (myType != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myType);
			if (num <= 1697539806U)
			{
				if (num <= 482366791U)
				{
					if (num <= 236909357U)
					{
						if (num != 12978010U)
						{
							if (num == 236909357U)
							{
								if (myType == "Jump")
								{
									this.cantPressGameplayButtonsJump[playerNum] = myStatus;
									flag = true;
								}
							}
						}
						else if (myType == "Menu")
						{
							this.cantPressGameplayButtonsPB[playerNum] = myStatus;
						}
					}
					else if (num != 240024604U)
					{
						if (num == 482366791U)
						{
							if (myType == "Dead")
							{
								this.cantPressGameplayButtonsDead[playerNum] = myStatus;
								flag = true;
							}
						}
					}
					else if (myType == "Electrocuted")
					{
						this.cantPressGameplayButtonsElectrocuted[playerNum] = myStatus;
						flag = true;
					}
				}
				else if (num <= 512753349U)
				{
					if (num != 498879471U)
					{
						if (num == 512753349U)
						{
							if (myType == "FellInHole")
							{
								this.cantPressGameplayButtonsFellInHole[playerNum] = myStatus;
								flag = true;
							}
						}
					}
					else if (myType == "Bite")
					{
						this.cantPressGameplayButtonsBite[playerNum] = myStatus;
						flag = true;
					}
				}
				else if (num != 907767495U)
				{
					if (num != 1267838558U)
					{
						if (num == 1697539806U)
						{
							if (myType == "Teleport")
							{
								this.cantPressGameplayButtonsTeleport[playerNum] = myStatus;
								flag = true;
							}
						}
					}
					else if (myType == "Attract")
					{
						this.cantPressGameplayButtonsAttract[playerNum] = myStatus;
						flag = true;
					}
				}
				else if (myType == "Cinematics")
				{
					this.cantPressGameplayButtonsCinematics[playerNum] = myStatus;
					flag = true;
				}
			}
			else if (num <= 2806277909U)
			{
				if (num <= 2124726453U)
				{
					if (num != 1974461284U)
					{
						if (num == 2124726453U)
						{
							if (myType == "Enraged")
							{
								this.cantPressGameplayButtonsEnraged[playerNum] = myStatus;
								flag = true;
							}
						}
					}
					else if (myType == "All")
					{
						if (myStatus == 0)
						{
							this.cantPressButtons = false;
						}
						else
						{
							this.cantPressButtons = true;
						}
					}
				}
				else if (num != 2596344995U)
				{
					if (num == 2806277909U)
					{
						if (myType == "Gameplay")
						{
							this.cantPressGameplayButtonsP[playerNum] = myStatus;
						}
					}
				}
				else if (myType == "Frozen")
				{
					this.cantPressGameplayButtonsFrozen[playerNum] = myStatus;
					flag = true;
				}
			}
			else if (num <= 4039147530U)
			{
				if (num != 3985696913U)
				{
					if (num == 4039147530U)
					{
						if (myType == "Trip")
						{
							this.cantPressGameplayButtonsTrip[playerNum] = myStatus;
							flag = true;
						}
					}
				}
				else if (myType == "Charge")
				{
					this.cantPressGameplayButtonsCharge[playerNum] = myStatus;
					flag = true;
				}
			}
			else if (num != 4111629937U)
			{
				if (num != 4233618715U)
				{
					if (num == 4280068681U)
					{
						if (myType == "DizzyB")
						{
							this.cantPressGameplayButtonsDizzyB[playerNum] = myStatus;
							flag = true;
						}
					}
				}
				else if (myType == "Chatlog")
				{
					this.cantPressGameplayButtonsChatlog[playerNum] = myStatus;
					flag = true;
				}
			}
			else if (myType == "Dizzy")
			{
				this.cantPressGameplayButtonsDizzy[playerNum] = myStatus;
				flag = true;
			}
		}
		if (flag)
		{
			this.cantPressGameplayButtonsP[playerNum] = 0;
			if (this.cantPressGameplayButtonsDead[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsFrozen[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsEnraged[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsDizzy[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsDizzyB[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsElectrocuted[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsBite[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsTeleport[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsTrip[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsJump[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsFellInHole[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsCharge[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsCinematics[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsChatlog[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
			if (this.cantPressGameplayButtonsAttract[playerNum] == 1)
			{
				this.cantPressGameplayButtonsP[playerNum] = 1;
			}
		}
	}

	public void SetCanPressAllButtons()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			this.cantPressGameplayButtonsDead[i] = 0;
			this.cantPressGameplayButtonsFrozen[i] = 0;
			this.cantPressGameplayButtonsEnraged[i] = 0;
			this.cantPressGameplayButtonsDizzy[i] = 0;
			this.cantPressGameplayButtonsDizzyB[i] = 0;
			this.cantPressGameplayButtonsElectrocuted[i] = 0;
			this.cantPressGameplayButtonsBite[i] = 0;
			this.cantPressGameplayButtonsTeleport[i] = 0;
			this.cantPressGameplayButtonsTrip[i] = 0;
			this.cantPressGameplayButtonsJump[i] = 0;
			this.cantPressGameplayButtonsFellInHole[i] = 0;
			this.cantPressGameplayButtonsCharge[i] = 0;
			this.cantPressGameplayButtonsCinematics[i] = 0;
			this.cantPressGameplayButtonsChatlog[i] = 0;
			this.cantPressGameplayButtonsAttract[i] = 0;
			this.cantPressGameplayButtonsP[i] = 0;
			this.cantPressGameplayButtonsPB[i] = 0;
		}
	}

	private void Update()
	{
		if (this.gc.levelTransitioning)
		{
			return;
		}
		if (this.player.Length != 0)
		{
			if (this.player[0].controllerType == "Keyboard")
			{
				if (this.rewiredPlayer[0].GetButtonDown(this.chatStr[0]))
				{
					this.pressedChat[0] = true;
				}
			}
			else if (Input.GetButtonDown("Chat"))
			{
				this.pressedChat[0] = true;
			}
			if (this.gc.chatLog.chatting && Input.GetButtonDown("Menu"))
			{
				this.pressedMenu[0] = true;
			}
		}
		if (!this.cantPressButtons && !this.gc.finishedLevel)
		{
			if (Input.GetButtonDown("Menu"))
			{
				this.pressedMenu[0] = true;
			}
			if (Input.anyKeyDown)
			{
				this.timeUntilTimeout = 0f;
			}
			if (Input.GetKeyDown("r"))
			{
				this.pressedR = true;
			}
			if (this.gc.debugControls)
			{
				if (Input.GetKeyDown(KeyCode.F1))
				{
					this.gc.sessionDataBig.curLevel = 0;
					this.gc.sessionDataBig.curLevelEndless = 0;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F2))
				{
					this.gc.sessionDataBig.curLevel = 1;
					this.gc.sessionDataBig.curLevelEndless = 1;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F3))
				{
					this.gc.sessionDataBig.curLevel = 2;
					this.gc.sessionDataBig.curLevelEndless = 2;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F4))
				{
					this.gc.sessionDataBig.curLevel = 3;
					this.gc.sessionDataBig.curLevelEndless = 3;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F5))
				{
					this.gc.sessionDataBig.curLevel = 4;
					this.gc.sessionDataBig.curLevelEndless = 4;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F6))
				{
					this.gc.sessionDataBig.curLevel = 5;
					this.gc.sessionDataBig.curLevelEndless = 5;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F7))
				{
					this.gc.sessionDataBig.curLevel = 6;
					this.gc.sessionDataBig.curLevelEndless = 6;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F8))
				{
					this.gc.sessionDataBig.curLevel = 7;
					this.gc.sessionDataBig.curLevelEndless = 7;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F9))
				{
					this.gc.sessionDataBig.curLevel = 8;
					this.gc.sessionDataBig.curLevelEndless = 8;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F10))
				{
					this.gc.sessionDataBig.curLevel = 9;
					this.gc.sessionDataBig.curLevelEndless = 9;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F11))
				{
					this.gc.sessionDataBig.curLevel = 10;
					this.gc.sessionDataBig.curLevelEndless = 10;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.F12))
				{
					this.gc.sessionDataBig.curLevel = 11;
					this.gc.sessionDataBig.curLevelEndless = 11;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.Keypad7))
				{
					this.gc.sessionDataBig.curLevel = 12;
					this.gc.sessionDataBig.curLevelEndless = 12;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.Keypad8))
				{
					this.gc.sessionDataBig.curLevel = 13;
					this.gc.sessionDataBig.curLevelEndless = 13;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.Keypad9))
				{
					this.gc.sessionDataBig.curLevel = 14;
					this.gc.sessionDataBig.curLevelEndless = 14;
					this.gc.loadLevel.NextLevel();
				}
				else if (Input.GetKeyDown(KeyCode.KeypadPlus))
				{
					this.gc.sessionDataBig.curLevel = 15;
					this.gc.sessionDataBig.curLevelEndless = 15;
					this.gc.loadLevel.NextLevel();
				}
			}
			if (this.gc.demoMode)
			{
				if (Input.GetKey("m") && Input.GetKey("l") && Input.GetKey("i"))
				{
					if (!this.gc.sessionDataBig.extraLifeMode)
					{
						this.gc.sessionDataBig.extraLifeMode = true;
						Debug.Log("Extra Life Mode On");
						this.gc.loadLevel.LoadScene("BetweenLevels");
					}
					else
					{
						this.gc.sessionDataBig.extraLifeMode = false;
						Debug.Log("Extra Life Mode Off");
						this.gc.loadLevel.LoadScene("BetweenLevels");
					}
				}
				if (Input.GetKeyDown("."))
				{
					if (this.gc.sessionDataBig.musicVolume < 100)
					{
						this.gc.sessionDataBig.musicVolume += 10;
					}
					Debug.Log("Music Vol: " + this.gc.sessionDataBig.musicVolume.ToString());
					this.gc.musicVolume = (float)this.gc.sessionDataBig.musicVolume;
					this.gc.audioHandler.SetMusicVol();
				}
				if (Input.GetKeyDown(","))
				{
					if (this.gc.sessionDataBig.musicVolume > 0)
					{
						this.gc.sessionDataBig.musicVolume -= 10;
					}
					Debug.Log("Music Vol: " + this.gc.sessionDataBig.musicVolume.ToString());
					this.gc.musicVolume = (float)this.gc.sessionDataBig.musicVolume;
					this.gc.audioHandler.SetMusicVol();
				}
			}
			for (int i = 0; i < this.players; i++)
			{
				if (i == 0 || (this.gc.coopMode && i <= 1) || this.gc.fourPlayerMode)
				{
					string text = "";
					if (i > 0)
					{
						text += (i + 1).ToString();
					}
					if (this.gc.demoMode && this.rewiredPlayer[i].GetAnyButtonDown())
					{
						this.timeUntilTimeout = 0f;
						if (this.gc.fourPlayerMode && this.gc.demoMode)
						{
							this.player[i].mainGUI.arcadeGUIScript.gameTimeOut = this.player[i].mainGUI.arcadeGUIScript.gameTimeOutStandard;
						}
					}
					if (this.player[i].controllerType != "Keyboard")
					{
						if (this.rewiredPlayer[i].GetButtonDown(this.menuJStr[i]))
						{
							this.pressedMenu[i] = true;
						}
						this.heldAxisX[i] = this.rewiredPlayer[i].GetAxis("MoveXJ");
						this.heldAxisY[i] = this.rewiredPlayer[i].GetAxis("MoveYJ");
					}
					else
					{
						this.heldLeftK[i] = false;
						this.heldRightK[i] = false;
						this.heldUpK[i] = false;
						this.heldDownK[i] = false;
						if (this.rewiredPlayer[i].GetButton("MoveLeftK"))
						{
							this.heldLeftK[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton("MoveRightK"))
						{
							this.heldRightK[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton("MoveUpK"))
						{
							this.heldUpK[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton("MoveDownK"))
						{
							this.heldDownK[i] = true;
						}
					}
					if (!this.player[i].dead && !this.player[i].FellInHole() && !this.gc.mainGUI.menuGUI.onMenu && this.cantPressGameplayButtonsP[i] == 0 && this.cantPressGameplayButtonsPB[i] == 0)
					{
						if (this.rewiredPlayer[i].GetButtonDown(this.item1Str[i]))
						{
							this.pressedItem1[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.item2Str[i]))
						{
							this.pressedItem2[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.item3Str[i]))
						{
							this.pressedItem3[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.item4Str[i]))
						{
							this.pressedItem4[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.item5Str[i]))
						{
							this.pressedItem5[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.attackStr[i]))
						{
							this.pressedAttack[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonUp(this.attackStr[i]))
						{
							this.releasedAttack[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton(this.attackStr[i]))
						{
							this.heldAttack[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.cancelStr[i]))
						{
							this.pressedCancel[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonUp(this.cancelStr[i]))
						{
							this.releasedCancel[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton(this.cancelStr[i]))
						{
							this.heldCancel[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.specialAbilityStr[i]))
						{
							this.pressedSpecialAbility[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonUp(this.specialAbilityStr[i]))
						{
							this.releasedSpecialAbility[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton(this.specialAbilityStr[i]))
						{
							this.heldSpecialAbility[i] = true;
						}
						if (!this.rewiredPlayer[i].GetButton(this.specialAbilityStr[i]) && !this.rewiredPlayer[i].GetButton(this.attackStr[i]))
						{
							this.mainGUI[i].invInterface.justPressedAttackOnInterface = false;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.interactStr[i]))
						{
							this.pressedInteract[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonUp(this.interactStr[i]))
						{
							this.releasedInteract[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton(this.interactStr[i]))
						{
							this.heldInteract[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.inventoryStr[i]))
						{
							this.pressedInventory[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.questsStr[i]))
						{
							this.pressedQuests[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonUp(this.questsStr[i]))
						{
							this.releasedQuests[i] = true;
						}
						if (this.rewiredPlayer[i].GetButton(this.questsStr[i]))
						{
							this.heldQuests[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.chatAStr[i]))
						{
							this.pressedChatA[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.statsStr[i]))
						{
							this.pressedStats[i] = true;
						}
						if (this.keyCheck(buttonType.UseHealth, this.player[i]))
						{
							this.pressedUseHealth[i] = true;
						}
						else if (this.rewiredPlayer[i].GetButtonDown(this.useHealthStr[i]))
						{
							this.pressedUseHealth[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.selectUpStr[i]))
						{
							this.pressedSelectUp[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.selectDownStr[i]))
						{
							this.pressedSelectDown[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.selectLeftStr[i]))
						{
							this.pressedSelectLeft[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.selectRightStr[i]))
						{
							this.pressedSelectRight[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.selectNextStr[i]))
						{
							this.pressedSelectNext[i] = true;
						}
						if (this.rewiredPlayer[i].GetButtonDown(this.selectPrevStr[i]))
						{
							this.pressedSelectPrev[i] = true;
						}
						if (i == 0)
						{
							if (this.rewiredPlayer[0].GetButton("ModifierK"))
							{
								this.pressedShift = true;
							}
							if (this.rewiredPlayer[0].GetButton("ExtraInfo"))
							{
								this.pressedExtraInfo = true;
							}
							if (this.rewiredPlayer[0].GetButtonDown("TeleportToObjective"))
							{
								this.pressedTeleportToObjective = true;
							}
						}
						if (this.gc.debugControls && !this.gc.levelEditing)
						{
							if (Input.GetButtonDown("Teleport"))
							{
								this.pressedTeleport = true;
							}
							if (Input.GetButtonDown("Teleport2"))
							{
								this.pressedTeleport2 = true;
							}
							if (Input.GetButtonDown("ZoomIn"))
							{
								this.pressedZoomIn = true;
							}
							if (Input.GetButtonDown("ZoomOut"))
							{
								this.pressedZoomOut = true;
							}
							if (Input.GetButtonDown("Pause"))
							{
								this.pressedPause = true;
							}
							if (Input.GetButtonDown("SlowMo1"))
							{
								this.pressedSlowMo1 = true;
							}
							if (Input.GetButtonDown("SlowMo2"))
							{
								this.pressedSlowMo2 = true;
							}
							if (Input.GetButtonDown("Invincible"))
							{
								this.pressedInvincible = true;
							}
							if (Input.GetButtonDown("InterfaceOff"))
							{
								this.pressedInterfaceOff = true;
							}
							if (Input.GetButtonDown("NextLevel"))
							{
								this.pressedNextLevel = true;
							}
							if (Input.GetButtonDown("IncreaseMusicVol"))
							{
								this.pressedIncreaseMusicVol = true;
							}
							if (Input.GetButtonDown("DecreaseMusicVol"))
							{
								this.pressedDecreaseMusicVol = true;
							}
							if (this.rewiredPlayer[0].GetButtonDown("NextLevel") && this.gc.consoleVersion)
							{
								this.gc.loadLevel.NextLevel();
							}
						}
						if (this.player[i].controllerType == "Keyboard")
						{
							if (this.invInterface[i].RightClickInvInterface() && !this.rightClickSuccess)
							{
								this.rightClickSuccess = true;
							}
							if (this.worldSpaceGUI[i].RightClickWorldSpaceGUI() && !this.rightClickSuccess)
							{
								this.rightClickSuccess = true;
							}
							foreach (InvSlot invSlot in this.invInterface[i].Slots)
							{
								if (invSlot.isActiveAndEnabled)
								{
									int num = -1;
									if (this.pressedItem1[i] && this.pressedShift && invSlot.overSlot)
									{
										this.pressedItem1[i] = false;
										num = 0;
									}
									if (this.pressedItem2[i] && this.pressedShift && invSlot.overSlot)
									{
										this.pressedItem2[i] = false;
										num = 1;
									}
									if (this.pressedItem3[i] && this.pressedShift && invSlot.overSlot)
									{
										this.pressedItem3[i] = false;
										num = 2;
									}
									if (this.pressedItem4[i] && this.pressedShift && invSlot.overSlot)
									{
										this.pressedItem4[i] = false;
										num = 3;
									}
									if (this.pressedItem5[i] && this.pressedShift && invSlot.overSlot)
									{
										this.pressedItem5[i] = false;
										num = 4;
									}
									if (num != -1 && invSlot.slotType != "Chest" && invSlot.slotType != "NPCChest" && invSlot.slotType != "UseOn" && (!this.gc.fourPlayerMode || !this.mainGUI[i].fourPlayerNoToolbar))
									{
										invSlot.database.MoveItemToToolbarSlot(invSlot.slotNumber, invSlot.database.playerInvSlots + num);
										base.StartCoroutine(this.invInterface[i].SwitchTooltip(invSlot));
									}
									if (invSlot.rightClickSlot() && !this.rightClickSuccess)
									{
										this.rightClickSuccess = true;
									}
								}
							}
							if (!Input.GetMouseButtonDown(1) || this.cantRightClick || ((this.mainGUI[i].overInterface || this.worldSpaceGUI[i].overInterface || this.rightClickSuccess) && !this.mainGUI[i].openedQuestSheet))
							{
								goto IL_1697;
							}
							if (this.gc.mainGUI.questSheetScript.openedByPlayer != null)
							{
								if (!(this.gc.mainGUI.questSheetScript.openedByPlayer == this.gc.playerAgent))
								{
									goto IL_1697;
								}
								if (this.mainGUI[i].openedQuestSheet)
								{
									this.mainGUI[i].invInterface.justPressedAttackOnInterface = true;
									this.mainGUI[i].HideQuestSheet();
								}
								if (!(this.player[i].interactionHelper.interactionObject != null))
								{
									goto IL_1697;
								}
								try
								{
									this.player[i].interactionHelper.interactionObject.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
									goto IL_1697;
								}
								catch
								{
									this.player[i].interactionHelper.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
									goto IL_1697;
								}
							}
							if (this.mainGUI[i].openedInventory)
							{
								this.mainGUI[i].invInterface.justPressedAttackOnInterface = true;
								this.mainGUI[i].HideInventory();
							}
							if (this.mainGUI[i].openedCharacterSheet)
							{
								this.mainGUI[i].invInterface.justPressedAttackOnInterface = true;
								this.mainGUI[i].HideCharacterSheet();
							}
							if (this.mainGUI[i].openedBigImage)
							{
								this.mainGUI[i].invInterface.justPressedAttackOnInterface = true;
								this.mainGUI[i].HideBigImage();
							}
							if (this.mainGUI[i].openedSetSeed)
							{
								this.mainGUI[i].invInterface.justPressedAttackOnInterface = true;
								this.mainGUI[i].HideSetSeed();
							}
							if (!(this.player[i].interactionHelper.interactionObject != null))
							{
								goto IL_1697;
							}
							try
							{
								this.player[i].interactionHelper.interactionObject.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
								goto IL_1697;
							}
							catch
							{
								try
								{
									this.player[i].interactionHelper.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
								}
								catch
								{
									this.player[i].interactionHelper.interactionObject.GetComponent<PlayfieldObject>().StopInteraction();
								}
								goto IL_1697;
							}
						}
						using (List<InvSlot>.Enumerator enumerator = this.invInterface[i].Slots.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								InvSlot invSlot2 = enumerator.Current;
								if (invSlot2.isActiveAndEnabled)
								{
									int num2 = -1;
									if (invSlot2.overSlot && this.rewiredPlayer[i].GetButtonDown(this.selectUpStr[i]))
									{
										num2 = 0;
										this.heldItemYTime[i] = 0f;
									}
									if (invSlot2.overSlot && this.rewiredPlayer[i].GetButtonDown(this.selectLeftStr[i]))
									{
										num2 = 1;
										this.heldItemXTime[i] = 0f;
									}
									if (invSlot2.overSlot && this.rewiredPlayer[i].GetButtonDown(this.selectRightStr[i]))
									{
										num2 = 2;
										this.heldItemBTime[i] = 0f;
									}
									if (invSlot2.overSlot && this.rewiredPlayer[i].GetButtonDown(this.selectDownStr[i]))
									{
										num2 = 3;
										this.heldItemATime[i] = 0f;
									}
									if (num2 != -1 && invSlot2.slotType != "Chest" && invSlot2.slotType != "NPCChest" && invSlot2.slotType != "UseOn" && this.mainGUI[i].openedInventory && !this.mainGUI[i].invInterface.transparentInventory && (!this.gc.fourPlayerMode || !this.mainGUI[i].fourPlayerNoToolbar))
									{
										invSlot2.database.MoveItemToToolbarSlot(invSlot2.slotNumber, invSlot2.database.playerInvSlots + num2);
										base.StartCoroutine(this.invInterface[i].SwitchTooltip(invSlot2));
										this.justMovedToToolbar[i] = true;
									}
									invSlot2.rightClickSlot();
								}
							}
							goto IL_1697;
						}
						goto IL_153B;
					}
					goto IL_153B;
					IL_1697:
					this.invInterface[i].preventRightClicks = false;
					goto IL_16A5;
					IL_153B:
					if (this.pressedSpecialAbilityTime[i] > 0f)
					{
						this.pressedSpecialAbilityTime[i] = 0f;
						this.player[i].statusEffects.ReleasedSpecialAbility();
					}
					if (this.player[i].dead || this.player[i].FellInHole() || this.gc.mainGUI.menuGUI.onMenu || this.cantPressGameplayButtonsPB[i] != 0 || this.gc.cinematic || this.gc.chatLog.chatting)
					{
						goto IL_1697;
					}
					if (i == 0 && this.rewiredPlayer[0].GetButton("ExtraInfo"))
					{
						this.pressedExtraInfo = true;
					}
					if (this.rewiredPlayer[i].GetButtonDown(this.interactStr[i]))
					{
						this.pressedInteract[i] = true;
					}
					if (this.rewiredPlayer[i].GetButtonUp(this.interactStr[i]))
					{
						this.releasedInteract[i] = true;
					}
					if (this.rewiredPlayer[i].GetButton(this.interactStr[i]))
					{
						this.heldInteract[i] = true;
					}
					if (this.rewiredPlayer[i].GetButtonDown(this.statsStr[i]))
					{
						this.pressedStats[i] = true;
					}
					if (this.rewiredPlayer[i].GetButtonDown(this.questsStr[i]))
					{
						this.pressedQuests[i] = true;
						goto IL_1697;
					}
					goto IL_1697;
				}
				IL_16A5:;
			}
			if (this.gc.demoMode)
			{
				if (Time.timeScale != 0f)
				{
					this.timeUntilTimeout += Time.deltaTime * (1f / Time.timeScale);
				}
				if (this.timeUntilTimeout >= 90f && this.gc.levelType != "Attract")
				{
					this.gc.loadLevel.RestartGame(201);
				}
			}
		}
		if (this.gc.finishedLevel)
		{
			if (!this.gc.loadLevel.switchingLevel && !this.gc.loadLevel.restartingGame && !this.gc.loadLevel.quittingToMainMenu)
			{
				if (Input.GetButtonDown("Menu") && !this.gc.playerAgent.mainGUI.invInterface.justClosedMainMenu && !this.gc.mainGUI.menuGUI.gameObject.activeSelf)
				{
					this.gc.mainGUI.ShowMainMenu();
				}
				for (int j = 0; j < this.players; j++)
				{
					if (this.rewiredPlayer[j].GetButtonDown(this.menuJStr[j]) && !this.gc.playerAgent.mainGUI.invInterface.justClosedMainMenu && !this.gc.mainGUI.menuGUI.gameObject.activeSelf)
					{
						this.gc.mainGUI.ShowMainMenu();
					}
				}
			}
			if ((!this.gc.multiplayerMode || !this.gc.mainGUI.justOpenedClosedMenuMult) && !this.gc.mainGUI.menuGUI.gameObject.activeSelf && this.gc.mainGUI.menuGUI.onMenu && !this.gc.mainGUI.closingMenu)
			{
				base.StartCoroutine(this.gc.mainGUI.ClosingMenu());
			}
		}
		for (int k = 0; k < this.players; k++)
		{
			if (k == 0 || (this.gc.coopMode && k <= 1) || this.gc.fourPlayerMode)
			{
				string text2 = "";
				if (k > 0)
				{
					text2 += (k + 1).ToString();
				}
				if ((this.rewiredPlayer[k].GetButtonDown("UISubmit") || this.rewiredPlayer[k].GetButtonDown("UISubmit2")) && !this.gc.mainGUI.openedCharacterSelect && !this.gc.mainGUI.menuGUI.onMenu && !this.gc.chatLog.chatting)
				{
					if (this.gc.mainGUI.questNotification.showingWinMessage)
					{
						if (this.gc.mainGUI.openedBigMessage)
						{
							this.gc.mainGUI.questNotification.showingWinMessage = false;
							this.gc.mainGUI.HideBigMessage();
						}
					}
					else if (this.gc.finishedLevel)
					{
						this.player[k].mainGUI.statsScreenScript.Continue();
					}
					else if (this.player[0].dead && !this.player[0].fakeDead && !this.gc.coopMode && !this.gc.fourPlayerMode && this.gc.mainGUI.questNotification.deathAnimationComplete)
					{
						if (this.gc.demoMode)
						{
							this.gc.mainGUI.questNotification.GetComponent<CanvasGroup>().alpha = 0f;
							this.gc.playerAgent.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
							if (this.gc.coopMode)
							{
								this.gc.playerAgent2.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
							}
							if (this.gc.fourPlayerMode)
							{
								this.gc.playerAgent2.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
								this.gc.playerAgent3.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
								this.gc.playerAgent4.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
							}
							this.gc.worldSpaceGUI.HideEverything();
							this.gc.mainGUI.ShowMainMenu();
						}
						else if (this.gc.sessionDataBig.dailyRun)
						{
							this.gc.loadLevel.RestartGame(1);
						}
						else if (this.gc.wasLevelEditing)
						{
							this.gc.loadLevel.RestartGame(1);
						}
						else if (this.gc.mainGUI.questNotification.continues > 0)
						{
							if (this.gc.serverPlayer)
							{
								this.gc.loadLevel.ContinueGame();
							}
						}
						else if (this.gc.customCampaign)
						{
							if (this.gc.usingCustomCampaignCharacters)
							{
								this.gc.loadLevel.RestartGame(1);
							}
							else
							{
								if (this.mainGUI[k].openedCharacterSelect)
								{
									this.gc.mainGUI.HideCharacterSelect();
								}
								this.gc.mainGUI.ShowCharacterSelect();
							}
						}
						else
						{
							if (this.mainGUI[k].openedCharacterSelect)
							{
								this.gc.mainGUI.HideCharacterSelect();
							}
							this.gc.mainGUI.ShowCharacterSelect();
						}
					}
					else if (this.gc.coopMode)
					{
						if (((this.player[0].dead && !this.player[0].fakeDead) || this.player[0].ghost) && this.gc.mainGUI.questNotification.deathAnimationComplete && ((this.player[1].dead && !this.player[1].fakeDead) || this.player[1].ghost))
						{
							if (this.gc.demoMode)
							{
								this.gc.mainGUI.questNotification.GetComponent<CanvasGroup>().alpha = 0f;
								this.gc.playerAgent.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
								if (this.gc.coopMode)
								{
									this.gc.playerAgent2.mainGUI.statsScreen.GetComponent<CanvasGroup>().alpha = 0f;
								}
								this.gc.worldSpaceGUI.HideEverything();
								this.gc.mainGUI.ShowMainMenu();
							}
							else if (this.gc.mainGUI.questNotification.continues > 0)
							{
								if (this.gc.serverPlayer)
								{
									this.gc.loadLevel.ContinueGame();
								}
							}
							else
							{
								this.gc.mainGUI.ShowCharacterSelect();
							}
						}
					}
					else if (this.gc.fourPlayerMode && this.gc.mainGUI.questNotification.deathAnimationComplete)
					{
						if (this.gc.demoMode)
						{
							this.gc.loadLevel.RestartGame(201);
						}
						else if (this.gc.mainGUI.questNotification.continues > 0)
						{
							if (this.gc.serverPlayer)
							{
								this.gc.loadLevel.ContinueGame();
							}
						}
						else
						{
							this.gc.mainGUI.ShowCharacterSelect();
						}
					}
				}
				if (this.rewiredPlayer[k].GetButtonDown("UIExtra") && !this.gc.mainGUI.openedCharacterSelect && !this.gc.mainGUI.menuGUI.onMenu && !this.gc.mainGUI.questNotification.showingWinMessage)
				{
					if (this.player[0].dead && !this.player[0].fakeDead && !this.gc.coopMode && !this.gc.fourPlayerMode && this.gc.mainGUI.questNotification.deathAnimationComplete && !this.gc.loadLevel.restartingGame)
					{
						if ((!this.gc.alphasMode || !this.gc.freeVersion) && !this.gc.demoMode)
						{
							if (this.gc.sessionDataBig.dailyRun)
							{
								this.gc.loadLevel.QuitToMainMenu("DidDailyRun");
							}
							else if (this.gc.wasLevelEditing)
							{
								this.gc.levelEditor.ReturnToLevelEditor();
							}
							else if (this.gc.customCampaign)
							{
								this.gc.loadLevel.QuitToMainMenu("CustomCampaign");
							}
							else if (this.gc.serverPlayer)
							{
								this.gc.loadLevel.RestartGame(0);
							}
						}
					}
					else if ((this.gc.coopMode || this.gc.fourPlayerMode) && ((this.player[0].dead && !this.player[0].fakeDead) || this.player[0].ghost) && ((this.player[1].dead && !this.player[1].fakeDead) || this.player[1].ghost) && this.gc.mainGUI.questNotification.deathAnimationComplete && !this.gc.loadLevel.restartingGame && (!this.gc.alphasMode || !this.gc.freeVersion) && !this.gc.demoMode)
					{
						if (this.gc.customCampaign)
						{
							this.gc.loadLevel.QuitToMainMenu("CustomCampaign");
						}
						else
						{
							this.gc.loadLevel.RestartGame(0);
						}
					}
				}
				if (!this.mainGUI[k].noInterfaceControl && !this.mainGUI[k].noGameplayControl && this.cantPressGameplayButtons == 0 && !this.gc.levelEditing)
				{
					bool flag = this.releasedInventory[k];
					if (this.pressedInventory[k] && this.useItemCheck(buttonType.Inventory, k + 1) && !this.mainGUI[k].characterSelectScript.canvas.enabled)
					{
						this.mainGUI[k].ToggleInventory();
					}
					if (this.pressedStats[k] && this.useItemCheck(buttonType.Stats, k + 1) && !this.mainGUI[k].characterSelectScript.canvas.enabled)
					{
						this.mainGUI[k].ToggleCharacterSheet();
					}
					if (!this.SomeoneOpenedQuestSheet())
					{
						if (this.pressedSelectPrev[k] && !this.player[k].mainGUI.openedScrollingMenu && !this.player[k].mainGUI.openedScrollingMenuPersonal && this.gc.levelType != "HomeBase" && (!(this.player[k].controllerType == "Keyboard") || !this.player[k].mainGUI.openedCharacterSheet || !this.player[k].mainGUI.overInterface))
						{
							this.player[k].inventory.cycleWeapon("Up");
						}
						if (this.pressedSelectNext[k] && !this.player[k].mainGUI.openedScrollingMenu && !this.player[k].mainGUI.openedScrollingMenuPersonal && this.gc.levelType != "HomeBase" && (!(this.player[k].controllerType == "Keyboard") || !this.player[k].mainGUI.openedCharacterSheet || !this.player[k].mainGUI.overInterface))
						{
							this.player[k].inventory.cycleWeapon("Down");
						}
						if (this.pressedSelectUp[k] && (!this.mainGUI[k].showingInterface || this.mainGUI[k].invInterface.transparentInventory) && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots].OperateItem();
							}
							else
							{
								this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots].OperateItem();
							}
						}
						if (this.pressedSelectDown[k] && (!this.mainGUI[k].showingInterface || this.mainGUI[k].invInterface.transparentInventory) && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots + 3].OperateItem();
							}
							else
							{
								this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots + 3].OperateItem();
							}
						}
						if (this.pressedSelectLeft[k] && (!this.mainGUI[k].showingInterface || this.mainGUI[k].invInterface.transparentInventory) && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots + 1].OperateItem();
							}
							else
							{
								this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots + 1].OperateItem();
							}
						}
						if (this.pressedSelectRight[k] && (!this.mainGUI[k].showingInterface || this.mainGUI[k].invInterface.transparentInventory) && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots + 2].OperateItem();
							}
							else
							{
								this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots + 2].OperateItem();
							}
						}
						if (this.pressedUseItem[k] && (!this.mainGUI[k].showingInterface || this.mainGUI[k].invInterface.transparentInventory))
						{
							if (InvSlot.autoSort)
							{
								this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots + 4].OperateItem();
							}
							else
							{
								this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots + 4].OperateItem();
							}
						}
						bool flag2 = this.pressedSelectNext[k];
						bool flag3 = this.pressedSelectPrev[k];
						if (this.heldItemA[k] && this.heldItemATime[k] > 0f)
						{
							this.heldItemATime[k] += Time.deltaTime;
						}
						if (this.releasedItemA[k])
						{
							this.heldItemATime[k] = 0f;
						}
						if (this.pressedItemA[k])
						{
							if (!this.justMovedToToolbar[k] && this.heldUseItem[k] && (!this.mainGUI[k].openedInventory || this.mainGUI[k].invInterface.transparentInventory))
							{
								if (InvSlot.autoSort)
								{
									this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots + 3].OperateItem();
								}
								else
								{
									this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots + 3].OperateItem();
								}
							}
							this.heldItemATime[k] = 0.01f;
						}
						if (this.heldItemB[k] && this.heldItemBTime[k] > 0f)
						{
							this.heldItemBTime[k] += Time.deltaTime;
						}
						if (this.releasedItemB[k])
						{
							this.heldItemBTime[k] = 0f;
						}
						if (this.pressedItemB[k])
						{
							if (!this.justMovedToToolbar[k] && this.heldUseItem[k] && (!this.mainGUI[k].openedInventory || this.mainGUI[k].invInterface.transparentInventory))
							{
								if (InvSlot.autoSort)
								{
									this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots + 2].OperateItem();
								}
								else
								{
									this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots + 2].OperateItem();
								}
							}
							this.heldItemBTime[k] = 0.01f;
						}
						if (this.heldItemX[k] && this.heldItemXTime[k] > 0f)
						{
							this.heldItemXTime[k] += Time.deltaTime;
						}
						if (this.releasedItemX[k])
						{
							this.heldItemXTime[k] = 0f;
						}
						if (this.pressedItemX[k])
						{
							if (!this.justMovedToToolbar[k] && this.heldUseItem[k] && (!this.mainGUI[k].openedInventory || this.mainGUI[k].invInterface.transparentInventory))
							{
								if (InvSlot.autoSort)
								{
									this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots + 1].OperateItem();
								}
								else
								{
									this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots + 1].OperateItem();
								}
							}
							this.heldItemXTime[k] = 0.01f;
						}
						if (this.heldItemY[k] && this.heldItemYTime[k] > 0f)
						{
							this.heldItemYTime[k] += Time.deltaTime;
						}
						if (this.releasedItemY[k])
						{
							this.heldItemYTime[k] = 0f;
						}
						if (this.pressedItemY[k])
						{
							if (!this.justMovedToToolbar[k] && this.heldUseItem[k] && (!this.mainGUI[k].openedInventory || this.mainGUI[k].invInterface.transparentInventory))
							{
								if (InvSlot.autoSort)
								{
									this.player[k].inventory.sortedItemList[this.player[k].inventory.playerInvSlots].OperateItem();
								}
								else
								{
									this.player[k].inventory.InvItemList[this.player[k].inventory.playerInvSlots].OperateItem();
								}
							}
							this.heldItemYTime[k] = 0.01f;
						}
						bool flag4 = this.pressedItem1[k];
						bool flag5 = this.pressedItem2[k];
						bool flag6 = this.pressedItem3[k];
						bool flag7 = this.pressedItem4[k];
						bool flag8 = this.pressedItem5[k];
					}
					if (this.pressedAttack[k])
					{
						this.pressedSpecialAbilityTime[k] = 0f;
						this.player[k].statusEffects.ReleasedSpecialAbility();
					}
					if (this.pressedSpecialAbility[k])
					{
						bool flag9 = false;
						if (this.mainGUI[k].showingTarget)
						{
							flag9 = true;
							if (this.mainGUI[k].targetItem != null && this.mainGUI[k].targetItem.invItemName == "Laptop")
							{
								flag9 = false;
							}
						}
						if ((!(this.player[k].controllerType == "Keyboard") || (!this.mainGUI[k].overInterface && !this.worldSpaceGUI[k].overInterface && !this.cantRightClick)) && !this.mainGUI[k].showingInterface && !this.player[k].isOperating && !flag9 && !this.mainGUI[k].invInterface.justPressedAttackOnInterface && Time.timeScale > 0f && this.pressedSpecialAbilityTime[k] == 0f)
						{
							this.pressedSpecialAbilityTime[k] += Time.deltaTime;
							if (this.player[k].statusEffects.PressedSpecialAbility())
							{
								this.pressedAttack[k] = false;
								this.heldAttack[k] = false;
								this.releasedAttack[k] = true;
							}
						}
					}
					if (this.heldSpecialAbility[k])
					{
						bool flag10 = false;
						if (this.mainGUI[k].showingTarget)
						{
							flag10 = true;
							if (this.mainGUI[k].targetItem != null && this.mainGUI[k].targetItem.invItemName == "Laptop")
							{
								flag10 = false;
							}
						}
						if (Time.timeScale > 0f)
						{
							if (!this.mainGUI[k].showingInterface && !this.player[k].isOperating && !flag10 && !this.mainGUI[k].invInterface.justPressedAttackOnInterface && this.pressedSpecialAbilityTime[k] > 0f)
							{
								this.pressedSpecialAbilityTime[k] += Time.deltaTime;
								this.player[k].statusEffects.HeldSpecialAbility();
							}
							else
							{
								this.pressedSpecialAbilityTime[k] = 0f;
								this.player[k].statusEffects.ReleasedSpecialAbility();
							}
						}
					}
					if (this.releasedSpecialAbility[k])
					{
						this.pressedSpecialAbilityTime[k] = 0f;
						this.player[k].statusEffects.ReleasedSpecialAbility();
					}
					if (this.pressedChatA[k] && this.gc.multiplayerMode && !this.gc.mainGUI.openedCharacterSelect && this.gc.loadCompleteReally)
					{
						this.gc.mainGUI.HideEverything();
						this.gc.playerAgent.mainGUI.invInterface.SetTooltipPosition("LowImmediate", "Under");
						this.player[k].interactionHelper.interactionObject = this.player[k].go;
						this.player[k].worldSpaceGUI.objectNameDisplayText.text = this.gc.nameDB.GetName("Emote", "Interface");
						this.player[k].personalObjectButtonsType = "Emote";
						this.player[k].Interact(this.player[k]);
						this.gc.chatLog.OpenedChatNoInput();
					}
					if (this.heldQuests[k] && this.player[k].controllerType != "Keyboard" && !this.mainGUI[k].showingInterface && this.pressedQuestsTime[k] > 0f && Time.timeScale > 0f && this.player[k].controllerType != "Keyboard" && !this.player[k].teleporting && !this.gc.arcadeMode)
					{
						this.pressedQuestsTime[k] += Time.deltaTime * (1f / Time.timeScale);
						if (this.pressedQuestsTime[k] > 0.4f)
						{
							this.player[k].TeleportToObjective();
							this.pressedQuestsTime[k] = 0f;
						}
					}
					if (this.releasedQuests[k])
					{
						if (this.player[k].controllerType != "Keyboard" && this.useItemCheck(buttonType.Quests, k + 1) && (this.mainGUI[k].questSheetScript.openedByPlayer == null || this.mainGUI[k].questSheetScript.openedByPlayer == this.mainGUI[k].agent) && !this.mainGUI[k].characterSelectScript.canvas.enabled && this.pressedQuestsTime[k] > 0f && !this.gc.arcadeMode && !this.mainGUI[k].noGameplayControl && !this.mainGUI[k].openedQuestSheet)
						{
							this.mainGUI[k].ToggleQuestSheet();
						}
						this.pressedQuestsTime[k] = 0f;
					}
					if (this.pressedQuests[k])
					{
						if (this.player[k].controllerType == "Keyboard" || this.mainGUI[k].openedBigImage || this.mainGUI[k].openedCharacterSheet || this.mainGUI[k].openedInventory || this.worldSpaceGUI[k].openedObjectButtons)
						{
							if (this.useItemCheck(buttonType.Quests, k + 1) && (this.mainGUI[k].questSheetScript.openedByPlayer == null || this.mainGUI[k].questSheetScript.openedByPlayer == this.mainGUI[k].agent) && !this.mainGUI[k].characterSelectScript.canvas.enabled && !this.mainGUI[k].noGameplayControl)
							{
								this.mainGUI[k].ToggleQuestSheet();
							}
						}
						else
						{
							if (this.gc.multiplayerMode && this.mainGUI[k].openedQuestSheet)
							{
								this.mainGUI[k].HideQuestSheet();
							}
							if (this.gc.arcadeMode)
							{
								this.mainGUI[k].ToggleQuestSheet();
							}
							else if (!this.mainGUI[k].showingInterface && !this.player[k].isOperating && Time.timeScale > 0f && !this.mainGUI[k].justClosedQuestSheet && !this.player[k].teleporting && this.player[k].controllerType != "Keyboard")
							{
								this.pressedQuestsTime[k] += Time.deltaTime * (1f / Time.timeScale);
							}
						}
					}
					bool flag11 = this.heldCancel[k];
					if (this.releasedCancel[k])
					{
						this.pressedCancelTime[k] = 0f;
					}
					if (this.pressedCancel[k])
					{
						if (!this.mainGUI[k].showingInterface && !this.player[k].isOperating && !this.mainGUI[k].showingTarget && Time.timeScale > 0f)
						{
							this.player[k].inventory.ChooseHealthItem();
						}
						if (!this.mainGUI[k].showingInterface)
						{
							this.mainGUI[k].invInterface.HideThrownItem();
						}
						if (this.mainGUI[k].showingTarget && this.player[k].controllerType != "Keyboard")
						{
							this.gc.audioHandler.Play(this.player[k], "BeginCombine");
							this.mainGUI[k].invInterface.HideTarget();
						}
						if (this.useItemCheck(buttonType.Cancel, k + 1) && this.player[k].controllerType != "Keyboard")
						{
							this.CancelThings(k);
						}
						if (!this.mainGUI[k].showingInterface && !this.player[k].isOperating && Time.timeScale > 0f && this.player[k].controllerType != "Keyboard")
						{
							this.pressedCancelTime[k] += Time.deltaTime * (1f / Time.timeScale);
						}
					}
					if (this.heldInteract[k] && !this.mainGUI[k].showingInterface && this.pressedInteractTime[k] > 0f && Time.timeScale > 0f && this.player[k].controllerType != "Keyboard")
					{
						this.pressedInteractTime[k] += Time.deltaTime * (1f / Time.timeScale);
						if (this.pressedInteractTime[k] > 0.25f)
						{
							this.mainGUI[k].HeldExtraInfo();
						}
					}
					if (this.releasedInteract[k])
					{
						this.mainGUI[k].invInterface.justClosedInterface = false;
						this.mainGUI[k].invInterface.justPressedInteract = false;
						if (this.pressedInteractTime[k] > 0.25f && this.player[k].controllerType != "Keyboard")
						{
							this.mainGUI[k].ReleasedExtraInfo();
						}
						this.pressedInteractTime[k] = 0f;
					}
					if (this.pressedInteract[k])
					{
						if (this.mainGUI[k].openedBigImage && this.mainGUI[k].interfaceAnimsPlaying == 0)
						{
							this.mainGUI[k].HideBigImage();
							this.mainGUI[k].invInterface.justClosedInterface = true;
						}
						if (!this.mainGUI[k].showingInterface && !this.mainGUI[k].showingTarget && Time.timeScale > 0f && this.player[k].controllerType != "Keyboard")
						{
							this.pressedInteractTime[k] += Time.deltaTime * (1f / Time.timeScale);
						}
					}
					if (k == 0 && this.player[k].controllerType == "Keyboard")
					{
						if (this.pressedExtraInfo)
						{
							if (Time.timeScale > 0f)
							{
								this.gc.mainGUI.HeldExtraInfo();
							}
						}
						else if (this.gc.mainGUI.openedExtraInfo)
						{
							this.gc.mainGUI.ReleasedExtraInfo();
						}
						if (this.pressedTeleportToObjective && !this.player[k].teleporting && !this.player[k].justEndedTeleport && this.gc.staticChunk == "" && !this.gc.arcadeMode)
						{
							this.player[k].TeleportToObjective();
						}
					}
					bool flag12 = this.heldUseHealth[k];
					bool flag13 = this.releasedUseHealth[k];
					if (this.pressedUseHealth[k])
					{
						this.player[k].inventory.ChooseHealthItem();
					}
					bool flag14 = this.heldMenu[k];
					bool flag15 = this.releasedMenu[k];
					if (!this.pressedMenu[k] || !this.gc.mainGUI.menuGUI.titleScreen)
					{
						if (this.pressedMenu[k] && this.gc.chatLog.chatting)
						{
							EventSystem.current.SetSelectedGameObject(null);
						}
						else if (this.pressedMenu[k] && !this.gc.mainGUI.menuGUI.onMenu && !this.gc.mainGUI.openedCharacterCreation && !this.gc.mainGUI.justClosedCharacterCreation)
						{
							if (this.gc.mainGUI.menuGUI.gameObject.activeSelf)
							{
								this.gc.mainGUI.HideMainMenu();
							}
							else if ((this.player[k].mainGUI.showingInterface || this.player[k].mainGUI.showingTarget) && !this.rewiredPlayer[k].GetButton(this.menuJStr[k]))
							{
								this.CancelThings(k);
								if (this.gc.mainGUI.questNotification.deathSequenceBegan && !this.gc.mainGUI.openedCharacterSelect && !this.gc.mainGUI.openedCharacterCreation && !this.player[k].disappearedArcade)
								{
									this.gc.mainGUI.ShowMainMenu();
								}
								if (this.mainGUI[k].openedCharacterSelect && !this.mainGUI[k].openedCharacterCreation)
								{
									this.mainGUI[k].HideCharacterSelect();
								}
							}
							else if (!this.player[k].disappearedArcade)
							{
								this.gc.mainGUI.ShowMainMenu();
							}
							if (!this.gc.multiplayerMode || !this.gc.mainGUI.justOpenedClosedMenuMult)
							{
								base.StartCoroutine(this.gc.mainGUI.ClosingMenu());
							}
						}
					}
					if (this.gc.multiplayerMode && !this.gc.mainGUI.openedSetSeed && !this.gc.mainGUI.justClosedSetSeed && this.gc.playerAgent.playerColor != 0)
					{
						if (EventSystem.current.currentSelectedGameObject == this.gc.chatLog.inputField.gameObject && Input.GetKeyDown(KeyCode.Return))
						{
							this.gc.chatLog.PlayerEntersInput();
						}
						else if (this.pressedChat[k])
						{
							bool flag16 = true;
							if (this.gc.mainGUI.openedCharacterCreation && (EventSystem.current.currentSelectedGameObject == this.gc.mainGUI.characterCreationScript.characterNameField.gameObject || EventSystem.current.currentSelectedGameObject == this.gc.mainGUI.characterCreationScript.descriptionField.gameObject))
							{
								flag16 = false;
							}
							if (flag16)
							{
								this.gc.chatLog.inputField.gameObject.SetActive(true);
								this.gc.chatLog.inputField.Select();
							}
						}
					}
					if ((this.pressedItem1[k] || this.pressedItem2[k] || this.pressedItem3[k] || this.pressedItem4[k] || this.pressedItem5[k]) && this.keyboardPlayer.worldSpaceGUI.openedObjectButtons)
					{
						if (this.keyboardPlayer.interactionHelper.interactionObjectReal != null)
						{
							this.keyboardPlayer.interactionHelper.interactionObjectReal.StopInteraction();
						}
						else if (this.keyboardPlayer.interactionHelper.interactionAgent != null)
						{
							this.keyboardPlayer.interactionHelper.interactionAgent.StopInteraction();
						}
					}
					if (!this.SomeoneOpenedQuestSheet())
					{
						if (this.pressedItem1[k] && !this.player[k].worldSpaceGUI.openedUseOn && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.keyboardPlayer.inventory.sortedItemList[this.keyboardPlayer.inventory.playerInvSlots].OperateItem();
							}
							else
							{
								this.keyboardPlayer.inventory.InvItemList[this.keyboardPlayer.inventory.playerInvSlots].OperateItem();
							}
						}
						if (this.pressedItem2[k] && !this.player[k].worldSpaceGUI.openedUseOn && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.keyboardPlayer.inventory.sortedItemList[this.keyboardPlayer.inventory.playerInvSlots + 1].OperateItem();
							}
							else
							{
								this.keyboardPlayer.inventory.InvItemList[this.keyboardPlayer.inventory.playerInvSlots + 1].OperateItem();
							}
						}
						if (this.pressedItem3[k] && !this.player[k].worldSpaceGUI.openedUseOn && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.keyboardPlayer.inventory.sortedItemList[this.keyboardPlayer.inventory.playerInvSlots + 2].OperateItem();
							}
							else
							{
								this.keyboardPlayer.inventory.InvItemList[this.keyboardPlayer.inventory.playerInvSlots + 2].OperateItem();
							}
						}
						if (this.pressedItem4[k] && !this.player[k].worldSpaceGUI.openedUseOn && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.keyboardPlayer.inventory.sortedItemList[this.keyboardPlayer.inventory.playerInvSlots + 3].OperateItem();
							}
							else
							{
								this.keyboardPlayer.inventory.InvItemList[this.keyboardPlayer.inventory.playerInvSlots + 3].OperateItem();
							}
						}
						if (this.pressedItem5[k] && !this.player[k].worldSpaceGUI.openedUseOn && (!this.gc.fourPlayerMode || !this.mainGUI[k].fourPlayerNoToolbar))
						{
							if (InvSlot.autoSort)
							{
								this.keyboardPlayer.inventory.sortedItemList[this.keyboardPlayer.inventory.playerInvSlots + 4].OperateItem();
							}
							else
							{
								this.keyboardPlayer.inventory.InvItemList[this.keyboardPlayer.inventory.playerInvSlots + 4].OperateItem();
							}
						}
						bool flag17 = this.pressed6;
						bool flag18 = this.pressed7;
						bool flag19 = this.pressed8;
						bool flag20 = this.pressed9;
						bool flag21 = this.pressed0;
					}
					bool flag22 = this.pressedR;
					if (this.pressedTeleport && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						this.player[0].movement.SetPositionToMouse(this.player[0].agentCamera.actualCamera);
						this.player[0].rb.velocity = Vector2.zero;
						if (this.gc.scaledDown)
						{
							this.myCamera.zoomLevel = 1.5f;
						}
						else
						{
							this.myCamera.zoomLevel = 0.9f;
							if (this.gc.coopMode && this.gc.splitScreen)
							{
								this.gc.cameraScriptS1.zoomLevel = 0.8f;
								this.gc.cameraScriptS2.zoomLevel = 0.8f;
							}
							else if (this.gc.fourPlayerMode && this.gc.splitScreen)
							{
								this.gc.cameraScriptS1.zoomLevel = 0.6f;
								this.gc.cameraScriptS2.zoomLevel = 0.6f;
								this.gc.cameraScriptS3.zoomLevel = 0.6f;
								this.gc.cameraScriptS4.zoomLevel = 0.6f;
							}
						}
						this.player[0].agentCamera.fastLerpTime = 1f;
						if (this.gc.fourPlayerMode)
						{
							this.player[1].movement.SetPositionToMouse(this.player[0].agentCamera.actualCamera);
							this.player[1].rb.velocity = Vector2.zero;
							this.player[2].movement.SetPositionToMouse(this.player[0].agentCamera.actualCamera);
							this.player[2].rb.velocity = Vector2.zero;
							if (!this.gc.sessionDataBig.threePlayer)
							{
								this.player[3].movement.SetPositionToMouse(this.player[0].agentCamera.actualCamera);
								this.player[3].rb.velocity = Vector2.zero;
							}
						}
						this.gc.tileInfo.DirtyWalls();
					}
					if (this.pressedTeleport2 && this.gc.debugControls && this.gc.coopMode && !this.gc.mainGUI.openedCharacterCreation)
					{
						this.player[1].movement.SetPositionToMouse(this.player[1].agentCamera.actualCamera);
						this.player[1].rb.velocity = Vector2.zero;
						if (this.gc.scaledDown)
						{
							this.myCamera.zoomLevel = 1.5f;
						}
						else
						{
							this.myCamera.zoomLevel = 0.9f;
							if (this.gc.coopMode && this.gc.splitScreen)
							{
								this.gc.cameraScriptS1.zoomLevel = 0.8f;
								this.gc.cameraScriptS2.zoomLevel = 0.8f;
							}
							else if (this.gc.fourPlayerMode && this.gc.splitScreen)
							{
								this.gc.cameraScriptS1.zoomLevel = 0.6f;
								this.gc.cameraScriptS2.zoomLevel = 0.6f;
								this.gc.cameraScriptS3.zoomLevel = 0.6f;
								this.gc.cameraScriptS4.zoomLevel = 0.6f;
							}
						}
						this.player[1].agentCamera.fastLerpTime = 1f;
						this.gc.tileInfo.DirtyWalls();
					}
					if (this.pressedZoomIn && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						this.myCamera.zoomLevel += 0.1f;
						if (this.gc.coopMode && this.gc.splitScreen)
						{
							this.gc.cameraScriptS1.zoomLevel += 0.1f;
							this.gc.cameraScriptS2.zoomLevel += 0.1f;
						}
						else if (this.gc.fourPlayerMode && this.gc.splitScreen)
						{
							this.gc.cameraScriptS1.zoomLevel += 0.1f;
							this.gc.cameraScriptS2.zoomLevel += 0.1f;
							this.gc.cameraScriptS3.zoomLevel += 0.1f;
							this.gc.cameraScriptS4.zoomLevel += 0.1f;
						}
					}
					if (this.pressedZoomOut && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						this.myCamera.zoomLevel -= 0.1f;
						if (this.gc.coopMode && this.gc.splitScreen)
						{
							this.gc.cameraScriptS1.zoomLevel -= 0.1f;
							this.gc.cameraScriptS2.zoomLevel -= 0.1f;
						}
						else if (this.gc.fourPlayerMode && this.gc.splitScreen)
						{
							this.gc.cameraScriptS1.zoomLevel -= 0.1f;
							this.gc.cameraScriptS2.zoomLevel -= 0.1f;
							this.gc.cameraScriptS3.zoomLevel -= 0.1f;
							this.gc.cameraScriptS4.zoomLevel -= 0.1f;
						}
					}
					if (this.pressedPause && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						if (Time.timeScale == 0f)
						{
							this.gc.mainTimeScale = this.gc.selectedTimeScale;
						}
						else
						{
							this.gc.SetTimeScaleZero();
						}
					}
					if (this.pressedSlowMo1 && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						if (Time.timeScale == 0.2f)
						{
							this.gc.mainTimeScale = this.gc.selectedTimeScale;
						}
						else
						{
							this.gc.mainTimeScale = 0.2f;
						}
					}
					if (this.pressedSlowMo2 && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						if (Time.timeScale == 0.4f)
						{
							this.gc.mainTimeScale = this.gc.selectedTimeScale;
						}
						else
						{
							this.gc.mainTimeScale = 0.4f;
						}
					}
					if (this.pressedInvincible && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						if (this.gc.playerAgent.statusEffects.hasStatusEffect("Invincible"))
						{
							this.gc.playerAgent.statusEffects.RemoveStatusEffect("Invincible");
						}
						else
						{
							this.gc.playerAgent.statusEffects.AddStatusEffect("Invincible");
						}
					}
					if (this.pressedInterfaceOff && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						if (this.gc.mainGUI.toolbar.activeSelf)
						{
							this.gc.mainGUI.toolbar.SetActive(false);
							this.gc.nonClickableGUI.HideGUI();
							this.gc.versionText2.gameObject.SetActive(false);
							this.gc.dailyRunText.gameObject.SetActive(false);
							this.gc.fpsCounter.gameObject.SetActive(false);
							if (this.gc.coopMode || this.gc.fourPlayerMode)
							{
								this.gc.mainGUI2.toolbar.SetActive(false);
								this.gc.nonClickableGUI2.HideGUI();
								if (this.gc.fourPlayerMode)
								{
									this.gc.mainGUI3.toolbar.SetActive(false);
									this.gc.nonClickableGUI3.HideGUI();
									this.gc.mainGUI4.toolbar.SetActive(false);
									this.gc.nonClickableGUI4.HideGUI();
								}
							}
						}
						else
						{
							this.gc.mainGUI.toolbar.SetActive(true);
							this.gc.nonClickableGUI.ShowGUI();
							this.gc.versionText2.gameObject.SetActive(true);
							this.gc.dailyRunText.gameObject.SetActive(true);
							this.gc.fpsCounter.gameObject.SetActive(true);
							if (this.gc.coopMode || this.gc.fourPlayerMode)
							{
								this.gc.mainGUI2.toolbar.SetActive(true);
								this.gc.nonClickableGUI2.ShowGUI();
								if (this.gc.fourPlayerMode)
								{
									this.gc.mainGUI3.toolbar.SetActive(true);
									this.gc.nonClickableGUI3.ShowGUI();
									this.gc.mainGUI4.toolbar.SetActive(true);
									this.gc.nonClickableGUI4.ShowGUI();
								}
							}
						}
					}
					if (this.pressedNextLevel && this.gc.debugControls && !this.gc.mainGUI.openedCharacterCreation)
					{
						this.gc.loadLevel.NextLevel();
					}
				}
				if (Time.timeScale == 0f && this.gc.freezeFrame == -1f && !this.gc.justEndedFreezeFrame && this.pressedSpecialAbilityTime[k] > 0f)
				{
					this.pressedSpecialAbilityTime[k] = 0f;
					this.player[k].statusEffects.ReleasedSpecialAbility();
				}
			}
			this.pressedCancel[k] = false;
			this.releasedCancel[k] = false;
			this.heldCancel[k] = false;
			this.pressedInteract[k] = false;
			this.releasedInteract[k] = false;
			this.heldInteract[k] = false;
			this.pressedInventory[k] = false;
			this.releasedInventory[k] = false;
			this.heldInventory[k] = false;
			this.pressedQuests[k] = false;
			this.releasedQuests[k] = false;
			this.heldQuests[k] = false;
			this.pressedStats[k] = false;
			this.releasedStats[k] = false;
			this.heldStats[k] = false;
			this.pressedUseItem[k] = false;
			this.releasedUseItem[k] = false;
			this.heldUseItem[k] = false;
			this.pressedUseHealth[k] = false;
			this.releasedUseHealth[k] = false;
			this.heldUseHealth[k] = false;
			this.pressedItemA[k] = false;
			this.releasedItemA[k] = false;
			this.heldItemA[k] = false;
			this.pressedItemB[k] = false;
			this.releasedItemB[k] = false;
			this.heldItemB[k] = false;
			this.pressedItemX[k] = false;
			this.releasedItemX[k] = false;
			this.heldItemX[k] = false;
			this.pressedItemY[k] = false;
			this.releasedItemY[k] = false;
			this.heldItemY[k] = false;
			this.pressedItem1[k] = false;
			this.releasedItem1[k] = false;
			this.heldItem1[k] = false;
			this.pressedItem2[k] = false;
			this.releasedItem2[k] = false;
			this.heldItem2[k] = false;
			this.pressedItem3[k] = false;
			this.releasedItem3[k] = false;
			this.heldItem3[k] = false;
			this.pressedItem4[k] = false;
			this.releasedItem4[k] = false;
			this.heldItem4[k] = false;
			this.pressedItem5[k] = false;
			this.releasedItem5[k] = false;
			this.heldItem5[k] = false;
			this.pressedMenu[k] = false;
			this.releasedMenu[k] = false;
			this.heldMenu[k] = false;
			this.pressedChat[k] = false;
			this.pressedChatA[k] = false;
			this.pressedSelectUp[k] = false;
			this.pressedSelectDown[k] = false;
			this.pressedSelectLeft[k] = false;
			this.pressedSelectRight[k] = false;
			this.pressedSelectNext[k] = false;
			this.pressedSelectPrev[k] = false;
			this.pressedShift = false;
			this.pressedExtraInfo = false;
			this.pressedTeleportToObjective = false;
			this.pressed1 = false;
			this.pressed2 = false;
			this.pressed3 = false;
			this.pressed4 = false;
			this.pressed5 = false;
			this.pressed6 = false;
			this.pressed7 = false;
			this.pressed8 = false;
			this.pressed9 = false;
			this.pressed0 = false;
			this.pressedR = false;
			this.cycleUp = false;
			this.cycleDown = false;
			this.rightClickSuccess = false;
			this.pressedTeleport = false;
			this.pressedTeleport2 = false;
			this.pressedZoomIn = false;
			this.pressedZoomOut = false;
			this.pressedPause = false;
			this.pressedSlowMo1 = false;
			this.pressedSlowMo2 = false;
			this.pressedInvincible = false;
			this.pressedInterfaceOff = false;
			this.pressedNextLevel = false;
			this.pressedIncreaseMusicVol = false;
			this.pressedDecreaseMusicVol = false;
			this.justMovedToToolbar[k] = false;
			if (k == 0 && this.gc.playerAgent.controllerType == "Keyboard")
			{
				if (this.timeSinceLastRightClick > 0f && Time.timeScale > 0f)
				{
					this.timeSinceLastRightClick -= Time.deltaTime * (1f / Time.timeScale);
					if (this.timeSinceLastRightClick <= 0f)
					{
						this.cantRightClick = false;
					}
				}
				else if (this.mouseButtonDown(1) && Time.timeScale > 0f)
				{
					this.timeSinceLastRightClick = 0.1f;
					this.cantRightClick = true;
				}
			}
		}
	}

	public IEnumerator analogNEWSUpdate(int i)
	{
		bool canDoUpdate = true;
		if (i == 0)
		{
			if (this.analogNewsUpdating1)
			{
				canDoUpdate = false;
			}
			else
			{
				this.analogNewsUpdating1 = true;
			}
		}
		else if (i == 1)
		{
			if (this.analogNewsUpdating2)
			{
				canDoUpdate = false;
			}
			else
			{
				this.analogNewsUpdating2 = true;
			}
		}
		else if (i == 3)
		{
			if (this.analogNewsUpdating3)
			{
				canDoUpdate = false;
			}
			else
			{
				this.analogNewsUpdating3 = true;
			}
		}
		else if (i == 4)
		{
			if (this.analogNewsUpdating4)
			{
				canDoUpdate = false;
			}
			else
			{
				this.analogNewsUpdating4 = true;
			}
		}
		while (canDoUpdate)
		{
			string text = this.analogNEWSDir[i];
			this.analogNEWSDir[i] = "None";
			float num = 0.02f;
			string analogNEWS = this.GetAnalogNEWS(i + 1);
			if (analogNEWS != "None" || this.startedNewAnalogNEWS[i])
			{
				if (this.analogNEWSTime[i] == 0f)
				{
					this.analogNEWSTime[i] += num;
					this.analogNewsUpdateHelperRunning[i] = false;
					if (i == 0)
					{
						if (this.analogNewsUpdateHelperCoroutine != null)
						{
							base.StopCoroutine(this.analogNewsUpdateHelperCoroutine);
						}
						this.analogNewsUpdateHelperCoroutine = base.StartCoroutine("analogNEWSUpdateHelper");
					}
					else if (i == 1)
					{
						if (this.analogNewsUpdateHelper2Coroutine != null)
						{
							base.StopCoroutine(this.analogNewsUpdateHelper2Coroutine);
						}
						this.analogNewsUpdateHelper2Coroutine = base.StartCoroutine("analogNEWSUpdateHelper2");
					}
					else if (i == 2)
					{
						if (this.analogNewsUpdateHelper3Coroutine != null)
						{
							base.StopCoroutine(this.analogNewsUpdateHelper3Coroutine);
						}
						this.analogNewsUpdateHelper3Coroutine = base.StartCoroutine("analogNEWSUpdateHelper3");
					}
					else if (i == 3)
					{
						if (this.analogNewsUpdateHelper4Coroutine != null)
						{
							base.StopCoroutine(this.analogNewsUpdateHelper4Coroutine);
						}
						this.analogNewsUpdateHelper4Coroutine = base.StartCoroutine("analogNEWSUpdateHelper4");
					}
					this.startedNewAnalogNEWS[i] = true;
				}
				else
				{
					if (text == "None" && this.startedNewAnalogNEWS[i])
					{
						this.analogNEWSDir[i] = analogNEWS;
						this.startedNewAnalogNEWS[i] = false;
					}
					this.analogNEWSTime[i] += num;
					if (this.doAnalogNewsChange[i])
					{
						this.analogNEWSDir[i] = analogNEWS;
						this.analogNEWSTime[i] = 0.0001f;
						this.doAnalogNewsChange[i] = false;
					}
				}
			}
			else
			{
				this.analogNEWSTime[i] = 0f;
			}
			yield return null;
		}
		yield break;
	}

	public IEnumerator analogNEWSUpdateHelper()
	{
		this.analogNewsUpdateHelperRunning[0] = true;
		while (this.analogNEWSTime[0] != 0f)
		{
			yield return new WaitForSecondsRealtime(0.17f);
			if (this.analogNewsUpdateHelperRunning[0])
			{
				this.doAnalogNewsChange[0] = true;
			}
		}
		this.analogNewsUpdateHelperRunning[0] = false;
		yield break;
	}

	public IEnumerator analogNEWSUpdateHelper2()
	{
		this.analogNewsUpdateHelperRunning[1] = true;
		while (this.analogNEWSTime[1] != 0f)
		{
			yield return new WaitForSecondsRealtime(0.17f);
			if (this.analogNewsUpdateHelperRunning[1])
			{
				this.doAnalogNewsChange[1] = true;
			}
		}
		this.analogNewsUpdateHelperRunning[1] = false;
		yield break;
	}

	public IEnumerator analogNEWSUpdateHelper3()
	{
		this.analogNewsUpdateHelperRunning[2] = true;
		while (this.analogNEWSTime[2] != 0f)
		{
			yield return new WaitForSecondsRealtime(0.17f);
			if (this.analogNewsUpdateHelperRunning[2])
			{
				this.doAnalogNewsChange[2] = true;
			}
		}
		this.analogNewsUpdateHelperRunning[2] = false;
		yield break;
	}

	public IEnumerator analogNEWSUpdateHelper4()
	{
		this.analogNewsUpdateHelperRunning[3] = true;
		while (this.analogNEWSTime[3] != 0f)
		{
			yield return new WaitForSecondsRealtime(0.17f);
			if (this.analogNewsUpdateHelperRunning[3])
			{
				this.doAnalogNewsChange[3] = true;
			}
		}
		this.analogNewsUpdateHelperRunning[3] = false;
		yield break;
	}

	public string GetAnalogNEWS(int playerNum)
	{
		Vector2 vector = new Vector2(0f, 0f);
		float num = 0.35f;
		if (this.gc.menuGUI.titleScreen && playerNum > 1)
		{
			string text = "";
			string text2 = "";
			if (playerNum == 2)
			{
				text = "Joy2 Axis 1";
				text2 = "Joy2 Axis 2";
			}
			else if (playerNum == 3)
			{
				text = "Joy3 Axis 1";
				text2 = "Joy3 Axis 2";
			}
			else if (playerNum == 4)
			{
				text = "Joy4 Axis 1";
				text2 = "Joy4 Axis 2";
			}
			vector = new Vector2(Input.GetAxis(text), Input.GetAxis(text2));
			float axis = this.rewiredPlayer[playerNum - 1].GetAxis("UIHorizontal2");
			float axis2 = this.rewiredPlayer[playerNum - 1].GetAxis("UIVertical2");
			vector = new Vector2(axis, axis2);
			if (vector != Vector2.zero)
			{
				float num2 = Mathf.Atan2(vector.normalized.y, vector.normalized.x) * 57.29578f;
				if (num2 > -135f && num2 <= -45f && axis2 < -num)
				{
					return "S";
				}
				if ((num2 > 135f || num2 <= -135f) && axis < -num)
				{
					return "W";
				}
				if (num2 > 45f && num2 <= 135f && axis2 > num)
				{
					return "N";
				}
				if (num2 > -45f && num2 <= 45f && axis > num)
				{
					return "E";
				}
			}
			return "None";
		}
		Agent agent;
		if (playerNum == 1)
		{
			agent = this.player[0];
		}
		else if (playerNum == 2)
		{
			agent = this.player[1];
		}
		else if (playerNum == 3)
		{
			agent = this.player[2];
		}
		else
		{
			if (playerNum != 4)
			{
				return "None";
			}
			agent = this.player[3];
		}
		if (agent == null)
		{
			return "None";
		}
		if (agent.controllerType != "Keyboard")
		{
			float axis3 = this.rewiredPlayer[playerNum - 1].GetAxis("UIHorizontal2");
			float axis4 = this.rewiredPlayer[playerNum - 1].GetAxis("UIVertical2");
			vector = new Vector2(axis3, axis4);
			if (vector != Vector2.zero)
			{
				float num3 = Mathf.Atan2(vector.normalized.y, vector.normalized.x) * 57.29578f;
				if (num3 > -135f && num3 <= -45f && axis4 < -num)
				{
					return "S";
				}
				if ((num3 > 135f || num3 <= -135f) && axis3 < -num)
				{
					return "W";
				}
				if (num3 > 45f && num3 <= 135f && axis4 > num)
				{
					return "N";
				}
				if (num3 > -45f && num3 <= 45f && axis3 > num)
				{
					return "E";
				}
			}
			if (this.gc.menuGUI.onMenu || this.gc.mainGUI.openedCharacterSelect || this.gc.mainGUI.openedScrollingMenu || agent.mainGUI.openedScrollingMenuPersonal || agent.worldSpaceGUI.openedObjectButtons || this.SomeoneOpenedQuestSheet() || agent.mainGUI.openedCharacterSheet)
			{
				if (this.rewiredPlayer[playerNum - 1].GetButton("MenuUpJ"))
				{
					return "N";
				}
				if (this.rewiredPlayer[playerNum - 1].GetButton("MenuDownJ"))
				{
					return "S";
				}
				if (this.rewiredPlayer[playerNum - 1].GetButton("MenuLeftJ"))
				{
					return "W";
				}
				if (this.rewiredPlayer[playerNum - 1].GetButton("MenuRightJ"))
				{
					return "E";
				}
			}
		}
		else if (agent.isPlayer == 1)
		{
			if (this.rewiredPlayer[0].GetButton("MoveUpK"))
			{
				return "N";
			}
			if (this.rewiredPlayer[0].GetButton("MoveDownK"))
			{
				return "S";
			}
		}
		else
		{
			int isPlayer = agent.isPlayer;
		}
		return "None";
	}

	public bool pressButtonDown(string buttonName, Agent myAgent)
	{
		return (!this.cantPressButtons || this.gc.mainGUI.openedScrollingMenu || myAgent.mainGUI.openedScrollingMenuPersonal) && myAgent.isPlayer != 0 && this.rewiredPlayer[myAgent.isPlayer - 1].GetButtonDown(buttonName);
	}

	public bool mouseButtonDown(int buttonNum)
	{
		return !this.cantPressButtons && Input.GetMouseButtonDown(buttonNum) && (buttonNum != 1 || !this.cantRightClick);
	}

	public bool mouseButtonUp(int buttonNum)
	{
		return !this.cantPressButtons && Input.GetMouseButtonUp(buttonNum);
	}

	public bool SomeoneOpenedQuestSheet()
	{
		if (this.gc.mainGUI.openedQuestSheet)
		{
			return true;
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.gc.mainGUI2.openedQuestSheet)
		{
			return true;
		}
		if (this.gc.fourPlayerMode)
		{
			if (this.gc.mainGUI3.openedQuestSheet)
			{
				return true;
			}
			if (this.gc.mainGUI4.openedQuestSheet)
			{
				return true;
			}
		}
		return false;
	}

	public bool keyCheck(buttonType button, Agent myAgent)
	{
		if (myAgent.isPlayer > 0 && myAgent.localPlayer && !myAgent.mainGUI.noInterfaceControl && !myAgent.mainGUI.noGameplayControl && !this.cantPressButtons && this.cantPressGameplayButtonsP[myAgent.isPlayer - 1] == 0 && this.cantPressGameplayButtonsPB[myAgent.isPlayer - 1] == 0 && !myAgent.FellInHole())
		{
			int isPlayer = myAgent.isPlayer;
			if (isPlayer == 0)
			{
				return false;
			}
			float num = 0f;
			bool flag = false;
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				flag = true;
			}
			if (isPlayer == 1)
			{
				if (!flag)
				{
					num = Input.GetAxis("Joy1 Axis 3");
				}
			}
			else if (isPlayer == 2)
			{
				if (!flag)
				{
					num = Input.GetAxis("Joy2 Axis 3");
				}
			}
			else if (isPlayer == 3)
			{
				if (!flag)
				{
					num = Input.GetAxis("Joy3 Axis 3");
				}
			}
			else if (isPlayer == 4 && !flag)
			{
				num = Input.GetAxis("Joy4 Axis 3");
			}
			bool flag2 = isPlayer == 1 && this.gc.playerAgent.controllerTypeSpecific == "Keyboard";
			if (this.mainGUI[isPlayer - 1].invInterface.justPressedAttackOnInterface)
			{
				return false;
			}
			string text = "";
			switch (button)
			{
			case buttonType.Attack:
				if (flag2)
				{
					text = "AttackK";
				}
				else
				{
					text = "AttackJ";
				}
				break;
			case buttonType.Interact:
				if (flag2)
				{
					text = "InteractK";
				}
				else
				{
					text = "InteractJ";
				}
				break;
			case buttonType.UseHealth:
				if (flag2)
				{
					text = "UseHealthK";
				}
				else
				{
					text = "UseHealthJ";
				}
				break;
			case buttonType.Cancel:
				if (flag2)
				{
					text = "CancelK";
				}
				else
				{
					text = "CancelJ";
				}
				break;
			case buttonType.SpecialAbility:
				if (flag2)
				{
					text = "SpecialAbilityK";
				}
				else
				{
					text = "SpecialAbilityJ";
				}
				break;
			}
			if (this.alternativeTriggerMode)
			{
				bool buttonDown = this.rewiredPlayer[myAgent.isPlayer - 1].GetButtonDown(text);
				if (button == buttonType.Attack && (num < -0.01f || buttonDown) && this.useItemCheck(button, isPlayer))
				{
					if (myAgent.inventory.weaponSelectImageList[0].parentCanvasGroup.alpha != 0f && !myAgent.mainGUI.invInterface.itemButtons.activeSelf)
					{
						for (int i = 0; i < myAgent.inventory.weaponSelectImageList.Count; i++)
						{
							myAgent.inventory.weaponSelectImageList[i].timeLeft = 0.01f;
							if (this.gc.mainGUI.CanSpeedUp())
							{
								this.gc.mainTimeScale = this.gc.selectedTimeScale;
								this.gc.SetTimeScale();
							}
						}
						if (button == buttonType.Attack)
						{
							this.initialPressAttackTrigger[isPlayer - 1] = true;
						}
						return true;
					}
					if (myAgent.mainGUI.invInterface.thrownItem != null)
					{
						if (button == buttonType.Attack)
						{
							this.initialPressAttackTrigger[isPlayer - 1] = true;
						}
						return true;
					}
					if (myAgent.mainGUI.showingTarget)
					{
						if (button == buttonType.Attack)
						{
							this.initialPressAttackTrigger[isPlayer - 1] = true;
						}
						this.lastRightTriggerVal[isPlayer - 1] = 0.31f;
						this.lastLeftTriggerVal[isPlayer - 1] = 0.31f;
						return true;
					}
				}
				if (buttonDown && this.useItemCheck(button, isPlayer - 1) && ((button != buttonType.Attack && button != buttonType.UseHealth) || !(myAgent.controllerType != "Keyboard")))
				{
					return true;
				}
				if (button == buttonType.Attack && num < -0.3f && !this.initialPressAttackTrigger[isPlayer - 1] && num <= this.lastRightTriggerVal[isPlayer - 1] && this.useItemCheck(button, isPlayer - 1))
				{
					this.initialPressAttackTrigger[isPlayer - 1] = true;
					return true;
				}
				if (button == buttonType.UseHealth && num > 0.3f && !this.initialPressSpecialAbilityTrigger[isPlayer - 1] && num >= this.lastLeftTriggerVal[isPlayer - 1] && this.useItemCheck(button, isPlayer - 1))
				{
					this.initialPressSpecialAbilityTrigger[isPlayer - 1] = true;
					return true;
				}
				if (num > this.lastRightTriggerVal[isPlayer - 1])
				{
					this.initialPressAttackTrigger[isPlayer - 1] = false;
				}
				else if (num < this.lastLeftTriggerVal[isPlayer - 1])
				{
					this.initialPressSpecialAbilityTrigger[isPlayer - 1] = false;
				}
				if (text == this.rightTriggerKey[isPlayer - 1] && myAgent.controllerType != "Keyboard")
				{
					if (num < -0.3f && this.lastRightTriggerVal[isPlayer - 1] >= -0.3f && !this.initialPressAttackTrigger[isPlayer - 1])
					{
						this.lastRightTriggerVal[isPlayer - 1] = num;
						return true;
					}
					this.lastRightTriggerVal[isPlayer - 1] = num;
					return false;
				}
				else if (text == this.leftTriggerKey[isPlayer - 1] && myAgent.controllerType != "Keyboard")
				{
					if (num > 0.3f && this.lastLeftTriggerVal[isPlayer - 1] <= 0.3f && !this.initialPressSpecialAbilityTrigger[isPlayer - 1])
					{
						this.lastLeftTriggerVal[isPlayer - 1] = num;
						return true;
					}
					this.lastLeftTriggerVal[isPlayer - 1] = num;
					return false;
				}
			}
			else
			{
				bool flag3 = false;
				bool buttonDown2 = this.rewiredPlayer[myAgent.isPlayer - 1].GetButtonDown(text);
				if (buttonDown2 && this.useItemCheck(button, isPlayer) && myAgent.inventory.weaponSelectImageList[0].parentCanvasGroup != null)
				{
					if (myAgent.inventory.weaponSelectImageList[0].parentCanvasGroup.alpha != 0f && !myAgent.mainGUI.invInterface.itemButtons.activeSelf)
					{
						for (int j = 0; j < myAgent.inventory.weaponSelectImageList.Count; j++)
						{
							myAgent.inventory.weaponSelectImageList[j].timeLeft = 0.01f;
							if (this.gc.mainGUI.CanSpeedUp())
							{
								this.gc.mainTimeScale = this.gc.selectedTimeScale;
								this.gc.SetTimeScale();
							}
						}
						if (button == buttonType.Attack && !flag3)
						{
							this.initialPressAttackTrigger[isPlayer - 1] = true;
						}
						return true;
					}
					if (myAgent.mainGUI.invInterface.thrownItem != null)
					{
						if (button == buttonType.Attack && !flag3)
						{
							this.initialPressAttackTrigger[isPlayer - 1] = true;
						}
						return true;
					}
					if (myAgent.mainGUI.showingTarget)
					{
						if (button == buttonType.Attack && !flag3)
						{
							this.initialPressAttackTrigger[isPlayer - 1] = true;
						}
						this.lastRightTriggerVal[isPlayer - 1] = 0.31f;
						this.lastLeftTriggerVal[isPlayer - 1] = 0.31f;
						return true;
					}
				}
				if (buttonDown2 && this.useItemCheck(button, isPlayer - 1) && (button != buttonType.Attack || !(myAgent.controllerType != "Keyboard")))
				{
					return true;
				}
				if (buttonDown2 && this.useItemCheck(button, isPlayer - 1))
				{
					if (button == buttonType.Attack)
					{
						this.initialPressAttackTrigger[isPlayer - 1] = true;
					}
					return true;
				}
				float axis = this.rewiredPlayer[myAgent.isPlayer - 1].GetAxis("AttackTriggerJ");
				if (axis < this.lastRightTriggerVal[isPlayer - 1])
				{
					this.initialPressAttackTrigger[isPlayer - 1] = false;
				}
				if (text == this.rightTriggerKey[isPlayer - 1] && myAgent.controllerType != "Keyboard")
				{
					if (axis > 0.3f && this.lastRightTriggerVal[isPlayer - 1] <= 0.3f && !this.initialPressAttackTrigger[isPlayer - 1])
					{
						this.lastRightTriggerVal[isPlayer - 1] = axis;
						return true;
					}
					this.lastRightTriggerVal[isPlayer - 1] = axis;
					return false;
				}
			}
		}
		return false;
	}

	public bool keyCheckHeld(buttonType button, Agent myAgent)
	{
		int isPlayer = myAgent.isPlayer;
		float num = 0f;
		if (isPlayer == 0 || !myAgent.localPlayer)
		{
			return false;
		}
		bool flag = false;
		if (this.gc.playerAgent.controllerType == "Keyboard")
		{
			flag = true;
		}
		if (isPlayer == 1)
		{
			if (!flag)
			{
				num = Input.GetAxis("Joy1 Axis 3");
			}
		}
		else if (isPlayer == 2)
		{
			if (!flag)
			{
				num = Input.GetAxis("Joy2 Axis 3");
			}
		}
		else if (isPlayer == 3)
		{
			if (!flag)
			{
				num = Input.GetAxis("Joy3 Axis 3");
			}
		}
		else if (isPlayer == 4 && !flag)
		{
			num = Input.GetAxis("Joy4 Axis 3");
		}
		bool flag2 = isPlayer == 1 && this.gc.playerAgent.controllerTypeSpecific == "Keyboard";
		if (this.mainGUI[isPlayer - 1].invInterface.justPressedAttackOnInterface)
		{
			return false;
		}
		string text = "";
		switch (button)
		{
		case buttonType.Attack:
			if (flag2)
			{
				text = "AttackK";
			}
			else
			{
				text = "AttackJ";
			}
			break;
		case buttonType.Interact:
			if (flag2)
			{
				text = "InteractK";
			}
			else
			{
				text = "InteractJ";
			}
			break;
		case buttonType.UseHealth:
			if (flag2)
			{
				text = "UseHealthK";
			}
			else
			{
				text = "UseHealthJ";
			}
			break;
		case buttonType.Cancel:
			if (flag2)
			{
				text = "CancelK";
			}
			else
			{
				text = "CancelJ";
			}
			break;
		case buttonType.SpecialAbility:
			if (flag2)
			{
				text = "SpecialAbilityK";
			}
			else
			{
				text = "SpecialAbilityJ";
			}
			break;
		}
		if (this.alternativeTriggerMode)
		{
			if (text == this.rightTriggerKey[isPlayer - 1] && !flag && num < -0.3f)
			{
				return true;
			}
			if (this.rewiredPlayer[myAgent.isPlayer - 1].GetButton(text) && this.useItemCheck(button, isPlayer) && this.heldAttack[isPlayer - 1])
			{
				return true;
			}
			if (this.rewiredPlayer[myAgent.isPlayer - 1].GetButton(text) && this.heldSpecialAbility[isPlayer - 1])
			{
				return true;
			}
		}
		else
		{
			if (text == this.rightTriggerKey[isPlayer - 1] && !flag && this.rewiredPlayer[myAgent.isPlayer - 1].GetAxis("AttackTriggerJ") > 0.3f)
			{
				return true;
			}
			if (text == this.leftTriggerKey[isPlayer - 1] && !flag && this.rewiredPlayer[myAgent.isPlayer - 1].GetAxis("LeftTrigger") > 0.3f)
			{
				return true;
			}
			if (this.rewiredPlayer[myAgent.isPlayer - 1].GetButton(text) && this.useItemCheck(button, isPlayer) && this.heldAttack[isPlayer - 1])
			{
				return true;
			}
			if (this.rewiredPlayer[myAgent.isPlayer - 1].GetButton(text) && this.heldSpecialAbility[isPlayer - 1])
			{
				return true;
			}
		}
		return false;
	}

	public bool useItemCheck(buttonType button, int playerNum)
	{
		return true;
	}

	public void Vibrate(int playerNum, float intensity, float seconds)
	{
		if (playerNum == 1 && this.gc.playerAgent.controllerType != "Keyboard")
		{
			if (this.gc.sessionDataBig.vibrationG1 == 50)
			{
				intensity *= 0.5f;
			}
			if (this.gc.sessionDataBig.vibrationG1 != 0)
			{
				this.DoVibration(1, intensity);
				base.StartCoroutine(this.Vibrate2(playerNum, intensity, seconds));
				return;
			}
		}
		else if (playerNum == 2)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				if (this.gc.sessionDataBig.vibrationG1 == 50)
				{
					intensity *= 0.5f;
				}
				if (this.gc.sessionDataBig.vibrationG1 != 0)
				{
					this.DoVibration(2, intensity);
					base.StartCoroutine(this.Vibrate2(playerNum, intensity, seconds));
					return;
				}
			}
			else
			{
				if (this.gc.sessionDataBig.vibrationG2 == 50)
				{
					intensity *= 0.5f;
				}
				if (this.gc.sessionDataBig.vibrationG2 != 0)
				{
					this.DoVibration(2, intensity);
					base.StartCoroutine(this.Vibrate2(playerNum, intensity, seconds));
					return;
				}
			}
		}
		else if (playerNum == 3)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				if (this.gc.sessionDataBig.vibrationG2 == 50)
				{
					intensity *= 0.5f;
				}
				if (this.gc.sessionDataBig.vibrationG2 != 0)
				{
					this.DoVibration(3, intensity);
					base.StartCoroutine(this.Vibrate2(playerNum, intensity, seconds));
					return;
				}
			}
			else
			{
				if (this.gc.sessionDataBig.vibrationG3 == 50)
				{
					intensity *= 0.5f;
				}
				if (this.gc.sessionDataBig.vibrationG3 != 0)
				{
					this.DoVibration(3, intensity);
					base.StartCoroutine(this.Vibrate2(playerNum, intensity, seconds));
					return;
				}
			}
		}
		else if (playerNum == 4)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				if (this.gc.sessionDataBig.vibrationG3 == 50)
				{
					intensity *= 0.5f;
				}
				if (this.gc.sessionDataBig.vibrationG3 != 0)
				{
					this.DoVibration(4, intensity);
					base.StartCoroutine(this.Vibrate2(playerNum, intensity, seconds));
					return;
				}
			}
			else
			{
				if (this.gc.sessionDataBig.vibrationG4 == 50)
				{
					intensity *= 0.5f;
				}
				if (this.gc.sessionDataBig.vibrationG4 != 0)
				{
					this.DoVibration(4, intensity);
					base.StartCoroutine(this.Vibrate2(playerNum, intensity, seconds));
				}
			}
		}
	}

	private IEnumerator Vibrate2(int playerNum, float intensity, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (playerNum == 1 && this.gc.playerAgent.controllerType != "Keyboard")
		{
			this.DoVibration(1, 0f);
		}
		else if (playerNum == 2)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.DoVibration(2, 0f);
			}
			else
			{
				this.DoVibration(2, 0f);
			}
		}
		else if (playerNum == 3)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.DoVibration(3, 0f);
			}
			else
			{
				this.DoVibration(3, 0f);
			}
		}
		else if (playerNum == 4)
		{
			if (this.gc.playerAgent.controllerType == "Keyboard")
			{
				this.DoVibration(4, 0f);
			}
			else
			{
				this.DoVibration(4, 0f);
			}
		}
		yield break;
	}

	public void DoVibration(int playerNum, float intensity)
	{
		if (this.rewiredPlayer != null && this.rewiredPlayer[playerNum - 1].controllers.Joysticks.Count > 0 && this.rewiredPlayer[playerNum - 1].controllers.Joysticks[0].supportsVibration)
		{
			this.rewiredPlayer[playerNum - 1].controllers.Joysticks[0].SetVibration(intensity, intensity);
		}
	}

	public void StopVibration()
	{
		if (this.rewiredPlayer != null)
		{
			if (this.rewiredPlayer[0].controllers.Joysticks.Count > 0 && this.rewiredPlayer[0].controllers.Joysticks[0].supportsVibration)
			{
				this.rewiredPlayer[0].controllers.Joysticks[0].StopVibration();
			}
			if (this.gc.coopMode && this.rewiredPlayer[1].controllers.Joysticks.Count > 0 && this.rewiredPlayer[1].controllers.Joysticks[0].supportsVibration)
			{
				this.rewiredPlayer[1].controllers.Joysticks[0].StopVibration();
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.rewiredPlayer[1].controllers.Joysticks.Count > 0 && this.rewiredPlayer[1].controllers.Joysticks[0].supportsVibration)
				{
					this.rewiredPlayer[1].controllers.Joysticks[0].StopVibration();
				}
				if (this.rewiredPlayer[2].controllers.Joysticks.Count > 0 && this.rewiredPlayer[2].controllers.Joysticks[0].supportsVibration)
				{
					this.rewiredPlayer[2].controllers.Joysticks[0].StopVibration();
				}
				if (this.rewiredPlayer[3].controllers.Joysticks.Count > 0 && this.rewiredPlayer[3].controllers.Joysticks[0].supportsVibration)
				{
					this.rewiredPlayer[3].controllers.Joysticks[0].StopVibration();
				}
			}
		}
	}

	private void OnApplicationFocus(bool focusStatus)
	{
		if (this.gc != null && this.gc.didSetSoundEffectVol && !focusStatus)
		{
			this.StopVibration();
			Debug.Log("Window Lose Focus");
			this.gc.outOfFocus = true;
			if (!this.gc.soundWhenUnfocused)
			{
				this.gc.musicPlayer.Pause();
			}
			this.soundEffectVol = this.gc.SFXVolume;
			if (this.gc.SFXVolume != 0f && !this.gc.soundWhenUnfocused)
			{
				this.gc.SFXVolume = 0f;
				this.gc.audioHandler.ChangeAllSoundVolumes();
			}
		}
		if (focusStatus)
		{
			Debug.Log("Window Gain Focus");
			this.gc.outOfFocus = false;
			this.gc.musicPlayer.UnPause();
			if (this.soundEffectVol != 0f)
			{
				this.gc.SFXVolume = this.soundEffectVol;
				this.gc.audioHandler.ChangeAllSoundVolumes();
			}
		}
		if (this.gc != null && this.gc.playerAgent != null)
		{
			if (this.gc.playerAgent.controllerTypeSpecific == "Keyboard")
			{
				this.gc.mainGUI.invInterface.HideTooltip();
				base.StartCoroutine(this.ApplicationJustFocused());
			}
			if (!this.gc.playerAgent.mainGUI.openedCharacterSelect && !this.gc.playerAgent.mainGUI.openedCharacterCreation)
			{
				this.gc.playerAgent.mainGUI.overInterface = false;
			}
			if (this.gc.multiplayerMode)
			{
				base.StartCoroutine(this.gc.chatLog.RetainCurrentVal());
			}
		}
	}

	private IEnumerator ApplicationJustFocused()
	{
		this.gc.mainGUI.preventClicks = true;
		this.applicationJustFocused = true;
		yield return new WaitForSeconds(0.1f);
		yield return null;
		this.applicationJustFocused = false;
		yield break;
	}

	private void OnApplicationQuit()
	{
		if (!this.gc.consoleVersion)
		{
			this.gc.alienFX.ReleaseAlienFX();
		}
	}

	public void CancelThings(int i)
	{
		if (this.mainGUI[i].openedItemButtons)
		{
			this.gc.audioHandler.Play(this.player[i], "HideInterface");
			this.mainGUI[i].invInterface.HideItemButtons();
			return;
		}
		if (this.mainGUI[i].invInterface.draggedInvItem != null)
		{
			this.gc.audioHandler.Play(this.player[i], "BeginCombine");
			this.mainGUI[i].invInterface.PutDraggedItemBack();
			return;
		}
		if (this.mainGUI[i].showingTarget)
		{
			this.mainGUI[i].invInterface.HideTarget();
			return;
		}
		if (!this.mainGUI[i].openedCharacterSelect)
		{
			if (!this.mainGUI[i].showingInterface && this.player[i].underBox)
			{
				this.player[i].statusEffects.ExitBox(false);
				this.player[i].statusEffects.RemoveInvisibleLimited();
			}
			if (this.mainGUI[i].openedInventory)
			{
				this.mainGUI[i].HideInventory();
			}
			if (this.mainGUI[i].openedQuestSheet)
			{
				this.mainGUI[i].HideQuestSheet();
			}
			if (this.mainGUI[i].openedBigImage)
			{
				this.mainGUI[i].HideBigImage();
			}
			if (this.mainGUI[i].openedSetSeed)
			{
				this.mainGUI[i].HideSetSeed();
			}
			if (this.mainGUI[i].openedCharacterSheet)
			{
				this.mainGUI[i].HideCharacterSheet();
			}
			if (this.player[i].interactionHelper.interactionObject != null)
			{
				try
				{
					this.player[i].interactionHelper.interactionObject.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
				}
				catch
				{
					try
					{
						this.player[i].interactionHelper.interactionObject.transform.parent.transform.parent.GetComponent<PlayfieldObject>().StopInteraction();
					}
					catch
					{
						try
						{
							this.player[i].StopInteraction();
						}
						catch
						{
						}
					}
				}
			}
		}
	}

	private void FixedUpdate()
	{
		if (!this.gc.gameEventsStarted)
		{
			return;
		}
		for (int i = 0; i < this.players; i++)
		{
			if (i == 0 || (this.gc.coopMode && i <= 1) || this.gc.fourPlayerMode)
			{
				string text = "";
				if (i > 0)
				{
					text += (i + 1).ToString();
				}
				bool flag = this.pressedAttack[i];
				bool flag2 = this.heldAttack[i];
				if (this.releasedAttack[i] || this.releasedSpecialAbility[i])
				{
					this.mainGUI[i].invInterface.justPressedAttackOnInterface = false;
				}
			}
		}
		this.pressedAttack[0] = false;
		this.releasedAttack[0] = false;
		this.heldAttack[0] = false;
		this.pressedSpecialAbility[0] = false;
		this.releasedSpecialAbility[0] = false;
		this.heldSpecialAbility[0] = false;
		if (this.gc.coopMode)
		{
			this.pressedAttack[1] = false;
			this.releasedAttack[1] = false;
			this.heldAttack[1] = false;
			this.pressedSpecialAbility[1] = false;
			this.releasedSpecialAbility[1] = false;
			this.heldSpecialAbility[1] = false;
		}
		if (this.gc.fourPlayerMode)
		{
			this.pressedAttack[1] = false;
			this.releasedAttack[1] = false;
			this.heldAttack[1] = false;
			this.pressedAttack[2] = false;
			this.releasedAttack[2] = false;
			this.heldAttack[2] = false;
			this.pressedAttack[3] = false;
			this.releasedAttack[3] = false;
			this.heldAttack[3] = false;
			this.pressedSpecialAbility[1] = false;
			this.releasedSpecialAbility[1] = false;
			this.heldSpecialAbility[1] = false;
			this.pressedSpecialAbility[2] = false;
			this.releasedSpecialAbility[2] = false;
			this.heldSpecialAbility[2] = false;
			this.pressedSpecialAbility[3] = false;
			this.releasedSpecialAbility[3] = false;
			this.heldSpecialAbility[3] = false;
		}
		if (this.cantPressGameplayButtons == 1)
		{
			this.cantPressGameplayButtons = 2;
			return;
		}
		if (this.cantPressGameplayButtons == 2)
		{
			this.cantPressGameplayButtons = 0;
		}
	}
}
