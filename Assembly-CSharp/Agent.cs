using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class Agent : PlayfieldObject
{
	public static int gangCount;

	public AgentInteractions agentInteractions;

	public StatusEffects statusEffects;

	public Relationships relationships;

	public InvDatabase inventory;

	public Movement movement;

	public SkillPoints skillPoints;

	public InteractionHelper interactionHelper;

	public BoxCollider2D agentItemCollider;

	public Rigidbody2D agentItemColliderRb;

	public Collider2D myCollider2D;

	public Transform agentItemColliderTr;

	public Brain brain;

	public BrainUpdate brainUpdate;

	public Combat combat;

	public GoalDetails goalDetails;

	public PathfindingAI pathfindingAI;

	public Gun gun;

	public Melee melee;

	public Target target;

	public TargetImage targetImage;

	public TargetImage targetImageThrow;

	public Rigidbody2D rigidBody2D;

	public AgentHealthBar agentHealthBar;

	public GameObject playerIdentifier;

	public Transform playerIdentifierTr;

	public LightSprite rogueLight;

	public Transform agentSpriteContainer;

	public Animator agentSpriteAnimator;

	public AgentSecurityBeams agentSecurityBeams;

	public SimpleSmoothModifier simpleSmoothModifier;

	public goalType mostRecentGoalCode;

	public string playerUniqueIDLocal;

	public float rotationThreshold;

	public Quaternion previousRotation;

	public bool previousWalking;

	public float lerpRateRot;

	public int previousInfluenceAngle;

	public ulong steamID;

	public float health = 100f;

	public bool walking;

	public string agentOriginalName;

	public bool jumped;

	public bool ghost;

	public bool frozen;

	public bool zombified;

	public bool customZombified;

	public string mostRecentGoal;

	public int previousMostRecentGoalByte;

	public string job;

	public jobType jobCode;

	public int prisoner;

	public bool dismissed;

	public bool preventsMindControl;

	public bool preventStatusEffects;

	public bool multExitedLevel;

	public string multNextCharacter;

	public int clientPing;

	public NetworkVisibilityPlayer networkVisibilityPlayer;

	public NetworkVisibility2 networkVisibility2;

	public SaveCharacterData customCharacterData;

	public bool recyclingAgent;

	public int agentID;

	public bool streamingModified;

	public string agentRealName;

	public bool agentActive;

	public bool waitingToRemove;

	public int isPlayer;

	public bool localPlayer;

	public int npcFromPreviousLevel;

	public string controllerType;

	public string controllerTypeSpecific;

	public CameraScript agentCamera;

	public SpecialAbilityIndicator specialAbilityIndicator;

	public string playerDir;

	public string previousPlayerDir;

	public string startingDir;

	public string firstName;

	public string lastName;

	public string gender;

	public float healthMax;

	public int enduranceStatMod;

	public int speedMax;

	public int speedStatMod;

	public int specialWalkSpeed;

	public int strength = 20;

	public int strengthMax = 20;

	public int strengthStatMod;

	public int accuracyStatMod;

	public int critChance = 2;

	public string specialAbility;

	public float LOSRange;

	public float LOSCone;

	public float hearingRange;

	public int modMeleeSkill;

	public int modGunSkill;

	public int modLeashes = 99;

	public int modVigilant;

	public int modToughness;

	public int tiredness;

	public int moneyTier = 1;

	public string weapon;

	public string weaponType;

	public string armor;

	public int finalDestX;

	public int finalDestY;

	public Vector3 finalDestPosition;

	public Vector3 previousFinalDestPosition;

	public PlayfieldObject finalDestObject;

	public bool hasFinalDestPosition;

	public bool hasFinalDestObject;

	public bool newTargetPosition;

	public ObjectReal blockedByDoor;

	public bool isBlockedByDoor;

	public float blockedByDoorTime;

	public Vector3 assignedPos;

	public Agent assignedAgent;

	public ObjectReal assignedObject;

	public Interest interest;

	public PatrolPointInterest patrolPointInterest;

	public Bed chosenBed;

	public Chair chosenChair;

	public BarStool chosenBarStool;

	public int curPatrolPoint = -1;

	public int totalPatrolPoints;

	public int weaponUID;

	public int armorUID;

	public int weaponInvSlot;

	public bool invisible;

	public bool enraged;

	public bool outOfControl;

	public bool clientOutOfControl;

	public bool suicided;

	public bool justDied;

	public bool justDied2;

	public bool diedOnClient;

	public bool sleepKnockedOut;

	public bool knockedOutLocal;

	public bool resurrect;

	public bool quickResurrect;

	public bool dontHate;

	public bool haterated;

	public bool fakeDead;

	public bool bodyVanished;

	public bool finishedLevel;

	public bool finishedLevelImmediate;

	public bool finishedLevelImmediateMult;

	public bool finishedLevelRealMult;

	public bool stopTime;

	public bool overHole;

	public bool overWall;

	public bool overDanger;

	public bool shrunk;

	public bool underBox;

	public bool wantsToExit;

	public bool reachedExit;

	public bool slaveWantsToExit;

	public bool wasInteractingFar;

	public bool wasInteractingCounter;

	public bool doorFollow;

	public bool answeringDoor;

	public bool canGoBetweenLevels;

	public bool cinematic;

	public bool alwaysRun;

	public bool lowerItemChance;

	public bool addedEndLevelTrait;

	public bool teleporting;

	public bool justTeleported;

	public bool justTeleportedLonger;

	public bool aboveTheLaw;

	public bool copsDontCare;

	public bool upperCrusty;

	public bool objectAgent;

	public bool tempDontMove;

	public bool tempDontMoveIncludingPlayer;

	public bool reversePatrol;

	public bool confused;

	public bool dizzy;

	public bool electrocuted;

	public bool shapeShifter;

	public bool possessing;

	public bool beingPossessed;

	public bool transforming;

	public bool wasTransforming;

	public bool wasPossessing;

	public bool wasPossessed;

	public bool wasPossessed2;

	public bool possessingAndDestroying;

	public bool possessingChanging;

	public bool inhuman;

	public bool beast;

	public bool enforcer;

	public bool shirtless;

	public bool pantsless;

	public bool settingNewHealth;

	public bool scary;

	public bool scary2;

	public bool usesNewHead;

	public bool retrievedAllData;

	public bool finalCheckBeforSceneChangeMult;

	public bool inactivePlayer;

	public bool disappearedArcade;

	public bool aboutToCombust;

	public bool glowDirty;

	public bool currentlySettingUpStats;

	public bool readyForObjects;

	public bool isHoisting;

	public bool slippedOnBananaPeel;

	public bool clientQuitting;

	public bool clientBeingKicked;

	public bool clientBeingBanned;

	public bool rogueVisionSeenDead;

	public bool dontStopForDanger;

	public bool spawnedInChunk;

	public bool enslavedByPlayer;

	public bool enslavedByPlayerLight;

	public bool mutinous;

	public bool hasSecretHate;

	public bool choseSecretHate;

	public bool choseRandomAligned;

	public bool cannotSecretHate;

	public bool onIce;

	public bool zombieWhenDead;

	public bool hasLight;

	public bool checkedRogueVision;

	public bool hasRogueVision;

	public bool nearWater;

	public bool agentHealthBarIsActive;

	public bool notMovedSinceLastAIUpdate;

	public bool deadFiveSeconds;

	public bool lightingTypeMedNon;

	public bool loud;

	public bool needsCurAngle;

	public bool gangLeader;

	public bool hasMugged;

	public bool arenaBattler;

	public bool arenaBattleStarted;

	public bool arenaFighting;

	public bool sitAndListenToJoke;

	public bool guardingSomething;

	public bool didStartReal;

	public bool wanderRepath;

	public bool killerRobot;

	public bool electronic;

	public bool copBot;

	public bool butlerBot;

	public bool hasDangerMajorMinor;

	public bool justStartedGameClient;

	public bool gotAdministerTreatment;

	public bool startedLocalPlayer;

	public bool firefighter;

	public bool fightsFires;

	public bool onFireServer;

	public bool initializingForPool;

	public bool retreatedIndoors;

	public bool retreatedDesperate;

	public bool retreatIndoorsCheck;

	public bool warZoneAgent;

	public bool warZoneHero;

	public bool warZoneOpponent;

	public bool dontChangeRelationships;

	public bool bountyHunter;

	public bool bountyHunterProjectileWeapon;

	public bool showingCursorText;

	public bool hasSecretKiller;

	public bool destroySlaveHelmetNoCauser;

	public bool spawnedAnotherButlerBot;

	public bool setUpBigQuestDetails;

	public bool justEndedTeleport;

	public bool alwaysActiveWanderFar;

	public bool noEnforcerAlert;

	public bool canChallengeToFight;

	public bool cantChallengeToFight;

	public bool originalWerewolf;

	public bool cantCannibalize;

	public bool AICanGo;

	public bool NPCChestIsSpecial;

	public bool readyToEnterLevel;

	public bool recentlyAddedStatusEffect;

	public bool onCameraOnce;

	public bool onCameraOnce2;

	public bool guardingMayor;

	public bool angryAtMayor;

	public bool isMayor;

	public bool dontWalkGang;

	public bool canHaveSuperSpecialAbility;

	public bool losCheckAtIntervals;

	public bool fleeDontMakeNoise;

	public bool specialAbilityAttack;

	public bool availableBackupAgent;

	public bool feelingLucky;

	public bool feelingUnlucky;

	public bool removedBigQuestMarkerSpecial;

	public bool settingRelsLate;

	public bool cantBump;

	public bool currentlyCannibalizing;

	public bool revertingAgent;

	public bool justHypnotized;

	public bool toiletTeleporting;

	public bool stoleStuff;

	public bool verifiedAgent;

	public bool dontRetrieveSessionData;

	public bool arsonist;

	public bool formerArsonist;

	public bool activeArsonist;

	public bool didArson;

	public bool hasSpecialAbilityArm2;

	public bool mustSpillMoney;

	public bool dontPickUpWeapons;

	public bool diminutive;

	public bool updateNetworkVisibilityPlayer;

	public bool noRandomPeopleAligned;

	public bool usedAlarmButton;

	public bool fellInHoleLocal;

	public bool fellInHoleWhileDead;

	public bool trippedLocal;

	public bool didShopDrops;

	public bool useQuickEscapeTeleporter;

	public bool usingAugmentationBooth;

	public bool secretShapeShifter;

	public bool sentJoinedGame;

	public bool blockWalking;

	public bool canStealProperty;

	public bool gibbed;

	public bool clientSpawnedAssassins;

	public bool clientRecentlyLandedOnLand;

	public bool clientRecentlyLandedOnWater;

	public bool turnOnCollisionMult2Running;

	public bool turnOnCollisionMult2RunAgain;

	public bool memoryErasing;

	public bool barrelMonkey;

	public bool clonedAgent;

	public bool haunted;

	public bool finishedBigQuestRun;

	public bool startedDeliveries;

	public bool ownersNotHostile;

	public bool guardTargetKill;

	public bool mechEmpty;

	public bool mechFilled;

	public bool bigCollider;

	public bool guardSequence;

	public bool stomping;

	public bool stomping2;

	public bool mechPilotTarget;

	public bool cantBeBountyHunter;

	public bool reenabledRendererHead;

	public bool reenabledRendererArm1;

	public bool reenabledRendererArm2;

	public bool reenabledRendererLeg1;

	public bool reenabledRendererLeg2;

	public bool fullHealthAfterResurrect;

	public bool enteringBuilding;

	public bool fakeNotActiveStreaming;

	public bool hasQuestGiverQuest;

	public bool hasQuestEnderQuest;

	public bool gdkPlayer;

	public bool walkingToPlayerFirstTime;

	public bool modifiedChestStreaming;

	public bool attackTarget;

	public bool checkBlockedFromPathing;

	public int doorStuck;

	public int deliveriesMade;

	public int laserAmmo = -1;

	public int previousIdentifierAgentID;

	public float previousIdentifierTime;

	public float courierPackageDamage;

	public int pickpocketedTimes;

	public bool didPickpocket;

	public int justPlayedJumpIntoWater;

	public int stunLocked;

	public int lightBrightnessTiming;

	public int losCheckAtIntervalsTime;

	public int streamingWanderTimer;

	public int researchedAmount;

	public bool researchedFully;

	public bool researchedStatusEffect;

	public int needArsonist;

	public float needArsonistTime;

	public float arsonistAppearance;

	public float bodyguardedNeedTime;

	public float bodyguardedAnnoyThresholdTime;

	public float bodyguardedFanTime;

	public float bodyguardedFanTimeWindow;

	public float bodyguardedFanTimeWindow2;

	public string bodyguardedNeed;

	public bool bodyguardedFilledNeed;

	public bool bodyguardedWantsRevenge;

	public bool bodyguardedSecondWarning;

	public int bodyguardedNeedNumber;

	public int bodyguardedNeedsTotal;

	public int bodyguardedReward;

	public int bodyguardedDisobey;

	public bool noRecognizeMusician;

	public bool becameFan;

	public bool bodyguardedSetNonFans;

	public List<string> bodyguardedCompleted = new List<string>();

	public float distanceFromMayor = 99f;

	public int clientTeamSize;

	public int clientOtherTeamSize;

	public float fillWaterPistolClientTime;

	public bool hasLosMayor;

	public float fireChunkTime;

	public bool setInitialCategories;

	public string category1;

	public string category2;

	public string category3;

	public int gaveBlood;

	public string bigQuest;

	public int bigQuestObjectCountTemp;

	public int bigQuestObjectCountTotalTemp;

	public bool completedBigQuestLevel;

	public bool completingBigQuestLevel;

	public bool failingBigQuestLevel;

	public string previousStatusEffectChange;

	public float timeSinceCleaned;

	public float timeSinceWerewolfAlert;

	public int quitOnLevel;

	public Agent zombieSpiritAgent;

	public bool hasProtector;

	public int spawnedSupercops;

	public Agent protectingAgent;

	public string zombieReaction;

	public float timeSinceSpawn;

	public int bloodTaken;

	public int cannibalizedAmount;

	public int countdownToInvisible;

	public float timeSinceLastTookDrugs;

	public int challengedToFight;

	public int challengedToFightAgentID;

	public Agent challengedToFightAgent;

	public Agent shookDownAgent;

	public int shakedownAmount;

	public ObjectReal hiddenInObject;

	public ObjectReal hiddenInBush;

	public InvItem interactingUsingItem;

	public PlayfieldObject wantsToExitLocation;

	public Agent bitingAgent;

	public Agent bitingTarget;

	public Agent cannibalizingTarget;

	public Agent arrestingAgent;

	public Agent gettingArrestedByAgent;

	public Agent stealingFromAgent;

	public Agent formerPossessor;

	public Agent listeningToAgentsJoke;

	public Agent listeningToAgentsJokeNPC;

	public Item goGettingTarget;

	public ObjectReal hoistingObject;

	public Vector2 lastTeleportedLocation;

	public Quest lastTeleportedQuest;

	public string curTraversable;

	public float deadTime;

	public float knockedOutTime;

	public float healthBeforeKnockout;

	public int tranqTime;

	public Agent tranqer;

	public int mechTiedToPlayer;

	public float hologramTime;

	public bool hologram;

	public bool usingVoucher;

	public float pause;

	public int timeInWall;

	public int stealAttempts;

	public int investigation;

	public Agent investigationTarget;

	public int investigateX;

	public int investigateY;

	public Vector3 investigatePosition;

	public bool investigatingCrime;

	public float crimeInvestigationTime;

	public int ownerID;

	public int initialOwnerID;

	public int initialStartingChunk;

	public int patrolNum;

	public Agent following;

	public Agent previousFollowing;

	public Agent employer;

	public Agent previousEmployer;

	public Agent formerEmployer;

	public float attackCooldown;

	public float weaponCooldown;

	public string jobBig;

	public jobType jobBigCode;

	public bool jobTransitioning;

	public Agent canWarn;

	public int justWarnedID;

	public float canWarnBestDist;

	public float curNoiseVol;

	public int windowClaim;

	public int prisonEscape;

	public int changeElectionPoints;

	public int changeElectionPoints2;

	public int changeElectionPoints3;

	public int changeElectionPoints4;

	public bool missionElectionBonus;

	public List<Agent> losCheckAtIntervalsList = new List<Agent>();

	public List<Agent> slaveOwners = new List<Agent>();

	public List<Agent> formerSlaveOwners = new List<Agent>();

	public List<Agent> slavesOwned = new List<Agent>();

	public List<Agent> gangMembers = new List<Agent>();

	public List<Agent> playersReceivedPoints = new List<Agent>();

	public List<int> hectoredAgents = new List<int>();

	public Agent formerSlaveOwner;

	public bool hasFormerSlaveOwner;

	public Vector3 podiumPos;

	public bool gaveFreeSlave;

	public bool gotSlaveLegit;

	public int gang;

	public int gangStalking;

	public int gangMugging;

	public int formerGang;

	public int doingMugging = -1;

	public int copBotAccosting = -1;

	public bool inCombat;

	public bool inCombatRecently;

	public float inCombatRecentlyTime;

	public bool isBattling;

	public bool inFleeCombat;

	public bool wontFlee;

	public bool mustFlee;

	public bool dontLeavePost;

	public Agent opponent;

	public int opponentID;

	public Agent previousOpponent;

	public Agent mindControlAgent;

	public Agent recentMindControlAgent;

	public Agent recentMindControlAgentInHole;

	public bool bloodyMessed;

	public Vector3 wanderFarDest;

	public bool critted;

	public Vector3 hitByRocket = Vector3.zero;

	public bool setInitialJustHitByAgent;

	public Agent justHitByAgent;

	public Agent justHitByAgent2;

	public bool justHitByAgent3;

	public Agent justHitByAgentClientMindControl;

	public Agent lastHitByAgent;

	public Agent killedByAgent;

	public Agent killedByAgentIndirect;

	public Agent zombifiedByAgent;

	public Agent myBackupAgent;

	public bool killedOnClient;

	public int killsForEmployer;

	public bool cantSleep;

	public bool battlingBeforeTrip;

	public bool justGotUp;

	public bool hasWindow;

	public bool runBackToPosition;

	public bool goBackToPosition;

	public bool hasFled;

	public bool normalEndurance;

	public bool halfEndurance;

	public bool halfEndurancePlus;

	public bool halfEndurancePlus2;

	public bool halfEndurancePlus3;

	public bool chargingForward;

	public bool bouncy;

	public bool setupStats;

	public bool justSpawned;

	public bool justSpawnedFourPlayer;

	public bool justSpawnedMult;

	public bool hasMindControl;

	public bool mindControlling;

	public bool justUnderMindControl;

	public Agent justUnderMindControlAgent;

	public int myAIOffsetGroup;

	public float justKnocked;

	public Vector3 mostRecentLandPos;

	public Vector3 mostRecentLandPos2;

	public Vector3 mostRecentLandPosLight;

	public Vector3 mostRecentLandPosLight2;

	public Vector2 previousPosTileDataCheck;

	public Vector2 curWallDestroyVelocity;

	public bool isDummy;

	public bool isBackup;

	public bool previousActiveState;

	public Vector2 curRightAngle;

	public float curPosX;

	public float curPosY;

	public Vector2 curPosLateUpdate;

	public Vector2 previousPosition;

	public Vector3 previousPositionTick;

	public Vector3 previousPositionMindControlled;

	public Vector2 chargeDirection;

	public Vector2 jumpDirection;

	public Vector3 jumpEuler;

	public float jumpSpeed;

	public bool justLanded;

	public bool justLandedFrame;

	public float curAngle;

	public float previousAngle;

	public float previousPreviousAngle;

	public string deathMethod;

	public string deathMethodItem;

	public string deathMethodObject;

	public string deathKiller;

	public string mindControlRel;

	public float mindControlHate;

	public relStatus identifierRel;

	public EventTriggerFloor assignedEventTrigger;

	public EventTriggerFloor assignedEventTrigger2;

	public ObjectReal assignedObjectReal;

	public Vector3 knockBackFrom;

	public List<Agent> freedAgents = new List<Agent>();

	public List<Agent> tattledOnAgents = new List<Agent>();

	public List<Agent> sawBiteList = new List<Agent>();

	public int lastDamageVal;

	public float cantShowHealthBar;

	public Water swimWater;

	public int swimWaterID;

	public float oozeTime;

	public float timeInWater;

	public string personalObjectButtonsType;

	public ObjectReal curArsonTarget;

	public List<ObjectReal> arsonTargets = new List<ObjectReal>();

	public int pathing;

	public bool turning;

	public string agentFamily;

	public List<Desire> Desires = new List<Desire>();

	public List<Job> Jobs = new List<Job>();

	public List<Interest> interests = new List<Interest>();

	public List<PatrolPointInterest> patrolPointInterests = new List<PatrolPointInterest>();

	public List<DangerRel> dangerRels = new List<DangerRel>();

	public List<Danger> dangers = new List<Danger>();

	public List<Danger> dangersAvoid = new List<Danger>();

	public List<string> categories = new List<string>();

	public List<int> nearbyChunks = new List<int>();

	public List<string> agentCategories = new List<string>();

	public List<Vector3> streamingLoadChunkWorldDataList = new List<Vector3>();

	public int startingAngle;

	public string defaultGoal;

	public goalType defaultGoalCode;

	public string previousDefaultGoal;

	public goalType previousDefaultGoalCode;

	public Noise mostRecentNoise;

	public PlayfieldObject mostRecentCleaningFocus;

	public int AISpeedOffset;

	public int hue;

	public int enduranceStatDefault;

	public int strengthStatDefault;

	public int speedStatDefault;

	public int accuracyStatDefault;

	public List<Quest> myQuests = new List<Quest>();

	public Quest curQuest;

	public Quest questGiverQuest;

	public Quest questEnderQuest;

	public Quest killForQuest;

	public Quest rescueForQuest;

	private List<string> myDialogueList = new List<string>();

	private List<string> myDialogueType = new List<string>();

	public string annoyedGetOut;

	public string strike1;

	public string strike2;

	public string strike2Owner;

	public string mugMayor;

	public bool streamingChunkLoaded;

	public int startingChunkWander;

	public Chunk startingChunkWanderReal;

	public int mult_PeerID;

	public int mult_ID;

	public int mult_MadePlayer;

	public int mult_LookAtX;

	public int mult_LookAtY;

	public int mult_Inputs;

	public int mult_FirstShot;

	public int mult_NoAI;

	public bool mult_NotPlayer;

	public bool mult_IsPlayer;

	public int mult_BulletAngle;

	public int mult_GhostID;

	public int mult_Moving;

	public GameObject agentHitboxGo;

	public GameObject agentColliderNormalGo;

	public GameObject agentColliderDeadGo;

	public BoxCollider2D agentColliderNormal;

	public BoxCollider2D agentColliderDead;

	public Rigidbody2D agentColliderNormalRb;

	public Rigidbody2D agentColliderDeadRb;

	public CircleCollider2D agentCollider;

	public WallDestroyDetector wallDestroyDetector;

	public AgentHitbox agentHitboxScript;

	public Transform agentSpriteTransform;

	public Transform agentHeadTransform;

	public Transform agentHeadTransformWB;

	public Transform agentMouseBoxTr;

	public AgentMouseBox agentMouseBoxNormal;

	public Rigidbody2D agentMouseBoxNormalRb;

	public AgentMouseBox agentMouseBoxDead;

	public Rigidbody2D agentMouseBoxDeadRb;

	public Transform agentHelperTr;

	public Seeker pathSeeker;

	public Seeker noiseSeeker;

	public NoiseSeeker noiseSeekerScript;

	public HealthBar healthBar;

	public SkillBar skillBar;

	public OperatingBar operatingBar;

	public PlayerIndicator playerIndicator;

	public WholeBody wholeBody;

	public CircleCollider2D dangerDetector;

	public CircleCollider2D wallDestroyDetectorCollider;

	public GameObject depthMask;

	public TileData curTileData;

	public GameObject extraLight;

	private Color32 legsColorSoldier = new Color32(66, 101, 61, byte.MaxValue);

	private Color32 legsColorGrey = new Color32(96, 96, 96, byte.MaxValue);

	private Color32 legsColorDarkGrey = new Color32(81, 81, 81, byte.MaxValue);

	private Color32 legsColorBlue = new Color32(47, 95, 173, byte.MaxValue);

	private Color32 legsColorDarkBlue = new Color32(0, 73, 190, byte.MaxValue);

	private Color32 legsColorBrown = new Color32(82, 74, 35, byte.MaxValue);

	private Color32 legsColorLightBrown = new Color32(99, 87, 38, byte.MaxValue);

	private Color32 legsColorRed = new Color32(142, 31, 31, byte.MaxValue);

	private Color32 legsColorZombie = new Color32(71, 82, 35, byte.MaxValue);

	private Color32 legsColorPurple = new Color32(94, 0, 94, byte.MaxValue);

	private Color32 legsColorCyan = new Color32(33, 106, 100, byte.MaxValue);

	public bool testingNewWallDestroy;

	public bool testingNewClientLerps;

	public goalType testGoal;

	private Coroutine tempDontMoveCoroutine;

	private int teleportQuestNum;

	private int teleportFailTries;

	private bool teleportToOptionalQuest;

	public bool suiciding;

	public bool hasOpponent;

	public bool hasPreviousOpponent;

	public bool hasEmployer;

	public bool hasPreviousEmployer;

	public bool hasFormerEmployer;

	public bool hasJustHitByAgent;

	public bool hasArrestingAgent;

	public bool hasBitingAgent;

	public bool hasGettingArrestedByAgent;

	public bool hasGettingBitByAgent;

	public bool hasStealingFromAgent;

	public bool hasBitingTarget;

	public bool hasCannibalizingTarget;

	public bool hasGoGettingTarget;

	public bool hasFollowing;

	public int followingNum;

	private int oldLightAlpha;

	public bool lightFadingIn;

	public bool lightFadingOut;

	public bool checkUseWithItemsAgain;

	public List<ObjectReal> objectRealCheckList = new List<ObjectReal>();

	public List<InvItem> prevItemList = new List<InvItem>();

	public List<InvItem> prevItemList2 = new List<InvItem>();

	public List<InvItem> prevItemList3 = new List<InvItem>();

	public List<InvItem> prevItemList4 = new List<InvItem>();

	public string playerUniqueID
	{
		get
		{
			return this.objectMultAgent.playerUniqueID;
		}
		set
		{
			this.objectMultAgent.NetworkplayerUniqueID = value;
		}
	}

	public int playerUniqueNum
	{
		get
		{
			return this.objectMultAgent.playerUniqueNum;
		}
		set
		{
			this.objectMultAgent.NetworkplayerUniqueNum = value;
		}
	}

	public int syncAngle
	{
		get
		{
			return this.objectMultAgent.syncAngle;
		}
		set
		{
			this.objectMultAgent.syncAngle = value;
		}
	}

	public int influenceAngle
	{
		get
		{
			return this.oma.influenceAngle;
		}
		set
		{
			this.oma.influenceAngle = value;
		}
	}

	public bool multWalking
	{
		get
		{
			return this.objectMultAgent.multWalking;
		}
		set
		{
			this.objectMultAgent.multWalking = value;
		}
	}

	public string agentName
	{
		get
		{
			return this.objectMultAgent.agentName;
		}
		set
		{
			this.objectMultAgent.NetworkagentName = value;
		}
	}

	public bool dead
	{
		get
		{
			return this.objectMultAgent.dead;
		}
		set
		{
			this.objectMultAgent.dead = value;
		}
	}

	public bool knockedOut
	{
		get
		{
			return this.objectMultAgent.knockedOut;
		}
		set
		{
			this.objectMultAgent.knockedOut = value;
		}
	}

	public bool sleeping
	{
		get
		{
			return this.objectMultAgent.sleeping;
		}
		set
		{
			this.objectMultAgent.sleeping = value;
		}
	}

	public bool tripped
	{
		get
		{
			return this.objectMultAgent.tripped;
		}
		set
		{
			this.objectMultAgent.tripped = value;
		}
	}

	public bool underWater
	{
		get
		{
			return this.objectMultAgent.underWater;
		}
		set
		{
			this.objectMultAgent.underWater = value;
		}
	}

	public bool dancing
	{
		get
		{
			return this.objectMultAgent.dancing;
		}
		set
		{
			this.objectMultAgent.dancing = value;
		}
	}

	public bool arrested
	{
		get
		{
			return this.objectMultAgent.arrested;
		}
		set
		{
			this.objectMultAgent.arrested = value;
		}
	}

	public bool fellInHole
	{
		get
		{
			return this.objectMultAgent.fellInHole;
		}
		set
		{
			this.objectMultAgent.fellInHole = value;
		}
	}

	public bool disappeared
	{
		get
		{
			return this.objectMultAgent.disappeared;
		}
		set
		{
			this.objectMultAgent.disappeared = value;
		}
	}

	public int mostRecentGoalByte
	{
		get
		{
			return this.objectMultAgent.mostRecentGoalByte;
		}
		set
		{
			this.objectMultAgent.mostRecentGoalByte = value;
		}
	}

	public int playerColor
	{
		get
		{
			return this.objectMultAgent.playerColor;
		}
		set
		{
			this.objectMultAgent.playerColor = value;
		}
	}

	public NetworkInstanceId assignedObjectRealID
	{
		get
		{
			return this.objectMultAgent.assignedObjectRealID;
		}
		set
		{
			this.objectMultAgent.NetworkassignedObjectRealID = value;
		}
	}

	public bool isOperating
	{
		get
		{
			return this.objectMultAgent.isOperating;
		}
		set
		{
			this.objectMultAgent.isOperating = value;
		}
	}

	public int currentHealth
	{
		get
		{
			return this.objectMultAgent.currentHealth;
		}
		set
		{
			this.objectMultAgent.NetworkcurrentHealth = value;
		}
	}

	public new void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.playerUniqueID != "")
		{
			this.playerUniqueID = "";
		}
		if (this.playerUniqueIDLocal != "")
		{
			this.playerUniqueIDLocal = "";
		}
		if (this.playerUniqueNum != 0)
		{
			this.playerUniqueNum = 0;
		}
		if (this.syncAngle != 0)
		{
			this.syncAngle = 0;
		}
		if (this.previousRotation != Quaternion.identity)
		{
			this.previousRotation = Quaternion.identity;
		}
		if (this.previousWalking)
		{
			this.previousWalking = false;
		}
		if (this.influenceAngle != 0)
		{
			this.influenceAngle = 0;
		}
		if (this.previousInfluenceAngle != 0)
		{
			this.previousInfluenceAngle = 0;
		}
		if (this.hasSpecialInvDatabase)
		{
			this.hasSpecialInvDatabase = false;
		}
		if (this.health != 100f)
		{
			this.health = 100f;
		}
		if (this.walking)
		{
			this.walking = false;
		}
		if (this.multWalking)
		{
			this.multWalking = false;
		}
		if (this.agentName != "")
		{
			this.agentName = "";
		}
		if (this.agentOriginalName != "")
		{
			this.agentOriginalName = "";
		}
		if (this.diedOnClient)
		{
			this.diedOnClient = false;
		}
		if (this.dead)
		{
			this.dead = false;
		}
		if (this.knockedOut)
		{
			this.knockedOut = false;
		}
		if (this.knockedOutLocal)
		{
			this.knockedOutLocal = false;
		}
		if (this.sleeping)
		{
			this.sleeping = false;
		}
		if (this.tripped)
		{
			this.tripped = false;
		}
		if (this.trippedLocal)
		{
			this.trippedLocal = false;
		}
		if (this.jumped)
		{
			this.jumped = false;
		}
		if (this.slippedOnBananaPeel)
		{
			this.slippedOnBananaPeel = false;
		}
		if (this.dancing)
		{
			this.dancing = false;
		}
		if (this.arrested)
		{
			this.arrested = false;
		}
		if (this.fellInHole)
		{
			this.fellInHole = false;
		}
		if (this.fellInHoleLocal)
		{
			this.fellInHoleLocal = false;
		}
		if (this.fellInHoleWhileDead)
		{
			this.fellInHoleWhileDead = false;
		}
		if (this.ghost)
		{
			this.ghost = false;
		}
		if (this.frozen)
		{
			this.frozen = false;
		}
		if (this.zombified)
		{
			this.zombified = false;
		}
		this.customZombified = false;
		if (this.disappeared)
		{
			this.disappeared = false;
		}
		if (this.mostRecentGoal != "")
		{
			this.mostRecentGoal = "";
		}
		if (this.mostRecentGoalCode != goalType.None)
		{
			this.mostRecentGoalCode = goalType.None;
		}
		if (this.mostRecentGoalByte != 0)
		{
			this.mostRecentGoalByte = 0;
		}
		if (this.previousMostRecentGoalByte != 0)
		{
			this.previousMostRecentGoalByte = 0;
		}
		if (this.job != "")
		{
			this.job = "";
		}
		if (this.jobCode != jobType.None)
		{
			this.jobCode = jobType.None;
		}
		if (this.prisoner != 0)
		{
			this.prisoner = 0;
		}
		if (this.dismissed)
		{
			this.dismissed = false;
		}
		if (this.playerColor != 0)
		{
			this.playerColor = 0;
		}
		if (this.assignedObjectRealID != NetworkInstanceId.Invalid)
		{
			this.assignedObjectRealID = NetworkInstanceId.Invalid;
		}
		if (this.preventsMindControl)
		{
			this.preventsMindControl = false;
		}
		if (this.preventStatusEffects)
		{
			this.preventStatusEffects = false;
		}
		if (this.isOperating)
		{
			this.isOperating = false;
		}
		if (this.currentHealth != 0)
		{
			this.currentHealth = 0;
		}
		if (this.multExitedLevel)
		{
			this.multExitedLevel = false;
		}
		if (this.multNextCharacter != "")
		{
			this.multNextCharacter = "";
		}
		if (this.clientPing != 0)
		{
			this.clientPing = 0;
		}
		this.streamingModified = false;
		this.agentRealName = "";
		this.agentActive = false;
		this.npcFromPreviousLevel = 0;
		this.playerDir = "";
		this.previousPlayerDir = "";
		this.startingDir = "";
		this.firstName = "";
		this.lastName = "";
		this.gender = "";
		this.healthMax = 0f;
		this.enduranceStatMod = 0;
		this.speedMax = 0;
		this.speedStatMod = 0;
		this.specialWalkSpeed = 0;
		this.strength = 20;
		this.strengthMax = 20;
		this.strengthStatMod = 0;
		this.accuracyStatMod = 0;
		this.critChance = 2;
		this.specialAbility = "";
		this.LOSRange = 13.44f;
		this.LOSCone = 96f;
		this.hearingRange = 100f;
		this.modMeleeSkill = 0;
		this.modGunSkill = 0;
		this.modLeashes = 99;
		this.modVigilant = 0;
		this.modToughness = 0;
		this.tiredness = 0;
		this.moneyTier = 1;
		this.weapon = "";
		this.weaponType = "";
		this.armor = "";
		this.finalDestX = 0;
		this.finalDestY = 0;
		this.teleportQuestNum = 0;
		this.teleportFailTries = 0;
		this.teleportToOptionalQuest = false;
		this.finalDestPosition = Vector3.zero;
		this.previousFinalDestPosition = Vector3.zero;
		this.finalDestObject = null;
		this.hasFinalDestPosition = false;
		this.hasFinalDestObject = false;
		this.newTargetPosition = false;
		this.blockedByDoor = null;
		this.isBlockedByDoor = false;
		this.blockedByDoorTime = 0f;
		this.assignedPos = Vector3.zero;
		this.assignedAgent = null;
		this.assignedObject = null;
		this.interest = null;
		this.patrolPointInterest = null;
		this.chosenBed = null;
		this.chosenChair = null;
		this.chosenBarStool = null;
		this.curPatrolPoint = -1;
		this.totalPatrolPoints = 0;
		this.weaponUID = 0;
		this.armorUID = 0;
		this.weaponInvSlot = 0;
		this.invisible = false;
		this.enraged = false;
		this.outOfControl = false;
		this.clientOutOfControl = false;
		this.suicided = false;
		this.justDied = false;
		this.justDied2 = false;
		this.sleepKnockedOut = false;
		this.resurrect = false;
		this.quickResurrect = false;
		this.dontHate = false;
		this.haterated = false;
		this.fakeDead = false;
		this.bodyVanished = false;
		this.finishedLevel = false;
		this.finishedLevelImmediate = false;
		this.finishedLevelImmediateMult = false;
		this.finishedLevelRealMult = false;
		this.stopTime = false;
		this.overHole = false;
		this.overWall = false;
		this.overDanger = false;
		this.shrunk = false;
		this.underBox = false;
		this.wantsToExit = false;
		this.reachedExit = false;
		this.slaveWantsToExit = false;
		this.wasInteractingFar = false;
		this.wasInteractingCounter = false;
		this.doorFollow = false;
		this.answeringDoor = false;
		this.canGoBetweenLevels = false;
		this.cinematic = false;
		this.alwaysRun = false;
		this.lowerItemChance = false;
		this.addedEndLevelTrait = false;
		this.teleporting = false;
		this.justTeleported = false;
		this.justTeleportedLonger = false;
		this.aboveTheLaw = false;
		this.copsDontCare = false;
		this.upperCrusty = false;
		this.tempDontMove = false;
		this.tempDontMoveIncludingPlayer = false;
		this.tempRun = false;
		this.reversePatrol = false;
		this.confused = false;
		this.dizzy = false;
		this.electrocuted = false;
		this.shapeShifter = false;
		this.possessing = false;
		this.beingPossessed = false;
		this.wasTransforming = false;
		this.transforming = false;
		this.wasPossessing = false;
		this.wasPossessed = false;
		this.wasPossessed2 = false;
		this.possessingAndDestroying = false;
		this.possessingChanging = false;
		this.inhuman = false;
		this.beast = false;
		this.enforcer = false;
		this.shirtless = false;
		this.pantsless = false;
		this.settingNewHealth = false;
		this.scary = false;
		this.scary2 = false;
		this.usesNewHead = false;
		this.retrievedAllData = false;
		this.finalCheckBeforSceneChangeMult = false;
		this.inactivePlayer = false;
		this.disappearedArcade = false;
		this.aboutToCombust = false;
		this.glowDirty = false;
		this.currentlySettingUpStats = false;
		this.readyForObjects = false;
		this.isHoisting = false;
		this.clientQuitting = false;
		this.clientBeingKicked = false;
		this.clientBeingBanned = false;
		this.enslavedByPlayer = false;
		this.enslavedByPlayerLight = false;
		this.mutinous = false;
		this.hasSecretHate = false;
		this.choseSecretHate = false;
		this.choseRandomAligned = false;
		this.cannotSecretHate = false;
		this.onIce = false;
		this.hasLight = false;
		this.checkedRogueVision = false;
		this.hasRogueVision = false;
		this.lightingTypeMedNon = false;
		this.killerRobot = false;
		this.electronic = false;
		this.copBot = false;
		this.butlerBot = false;
		this.hasDangerMajorMinor = false;
		this.justStartedGameClient = false;
		this.gotAdministerTreatment = false;
		this.startedLocalPlayer = false;
		this.firefighter = false;
		this.fightsFires = false;
		this.onFireServer = false;
		this.initializingForPool = false;
		this.retreatedIndoors = false;
		this.retreatedDesperate = false;
		this.retreatIndoorsCheck = false;
		this.warZoneAgent = false;
		this.warZoneHero = false;
		this.warZoneOpponent = false;
		this.dontChangeRelationships = false;
		this.bountyHunter = false;
		this.bountyHunterProjectileWeapon = false;
		this.showingCursorText = false;
		this.hasSecretKiller = false;
		this.destroySlaveHelmetNoCauser = false;
		this.spawnedAnotherButlerBot = false;
		this.setUpBigQuestDetails = false;
		this.justEndedTeleport = false;
		this.alwaysActiveWanderFar = false;
		this.noEnforcerAlert = false;
		this.canChallengeToFight = false;
		this.cantChallengeToFight = false;
		this.originalWerewolf = false;
		this.cantCannibalize = false;
		this.AICanGo = false;
		this.NPCChestIsSpecial = false;
		this.readyToEnterLevel = false;
		this.recentlyAddedStatusEffect = false;
		this.onCameraOnce = false;
		this.onCameraOnce2 = false;
		this.guardingMayor = false;
		this.angryAtMayor = false;
		this.isMayor = false;
		this.dontWalkGang = false;
		this.canHaveSuperSpecialAbility = false;
		this.losCheckAtIntervals = false;
		this.fleeDontMakeNoise = false;
		this.specialAbilityAttack = false;
		this.feelingLucky = false;
		this.feelingUnlucky = false;
		this.removedBigQuestMarkerSpecial = false;
		this.settingRelsLate = false;
		this.cantBump = false;
		this.currentlyCannibalizing = false;
		this.justHypnotized = false;
		this.toiletTeleporting = false;
		this.stoleStuff = false;
		this.verifiedAgent = false;
		this.dontRetrieveSessionData = false;
		this.arsonist = false;
		this.activeArsonist = false;
		this.didArson = false;
		this.hasSpecialAbilityArm2 = false;
		this.mustSpillMoney = false;
		this.dontPickUpWeapons = false;
		this.diminutive = false;
		this.updateNetworkVisibilityPlayer = true;
		this.noRandomPeopleAligned = false;
		this.usedAlarmButton = false;
		this.didShopDrops = false;
		this.useQuickEscapeTeleporter = false;
		this.usingAugmentationBooth = false;
		this.secretShapeShifter = false;
		this.blockWalking = false;
		this.canStealProperty = false;
		this.gibbed = false;
		this.clientSpawnedAssassins = false;
		this.clientRecentlyLandedOnLand = false;
		this.clientRecentlyLandedOnWater = false;
		this.turnOnCollisionMult2Running = false;
		this.turnOnCollisionMult2RunAgain = false;
		this.memoryErasing = false;
		this.barrelMonkey = false;
		this.clonedAgent = false;
		this.haunted = false;
		this.finishedBigQuestRun = false;
		this.startedDeliveries = false;
		this.ownersNotHostile = false;
		this.guardTargetKill = false;
		this.mechEmpty = false;
		this.mechFilled = false;
		this.bigCollider = false;
		this.guardSequence = false;
		this.stomping = false;
		this.stomping2 = false;
		this.mechPilotTarget = false;
		this.cantBeBountyHunter = false;
		this.reenabledRendererHead = false;
		this.reenabledRendererArm1 = false;
		this.reenabledRendererArm2 = false;
		this.reenabledRendererLeg1 = false;
		this.reenabledRendererLeg2 = false;
		this.fullHealthAfterResurrect = false;
		this.enteringBuilding = false;
		this.fakeNotActiveStreaming = false;
		this.hasQuestGiverQuest = false;
		this.hasQuestEnderQuest = false;
		this.gdkPlayer = false;
		this.walkingToPlayerFirstTime = false;
		this.modifiedChestStreaming = false;
		this.attackTarget = false;
		this.checkBlockedFromPathing = false;
		this.doorStuck = 0;
		this.deliveriesMade = 0;
		this.laserAmmo = -1;
		this.previousIdentifierAgentID = 0;
		this.previousIdentifierTime = 0f;
		this.didPickpocket = false;
		this.courierPackageDamage = 0f;
		this.pickpocketedTimes = 0;
		this.justPlayedJumpIntoWater = 0;
		this.stunLocked = 0;
		this.lightBrightnessTiming = 0;
		this.losCheckAtIntervalsTime = 0;
		this.streamingWanderTimer = 0;
		this.researchedAmount = 0;
		this.researchedFully = false;
		this.researchedStatusEffect = false;
		this.needArsonist = 0;
		this.needArsonistTime = 0f;
		this.arsonistAppearance = 0f;
		this.bodyguardedNeedTime = 0f;
		this.bodyguardedAnnoyThresholdTime = 0f;
		this.bodyguardedFanTime = 0f;
		this.bodyguardedFanTimeWindow = 0f;
		this.bodyguardedFanTimeWindow2 = 0f;
		this.bodyguardedNeed = "";
		this.bodyguardedFilledNeed = false;
		this.bodyguardedWantsRevenge = false;
		this.bodyguardedSecondWarning = false;
		this.bodyguardedNeedNumber = 0;
		this.bodyguardedNeedsTotal = 0;
		this.bodyguardedReward = 0;
		this.bodyguardedDisobey = 0;
		this.noRecognizeMusician = false;
		this.becameFan = false;
		this.bodyguardedSetNonFans = false;
		this.bodyguardedCompleted.Clear();
		this.availableBackupAgent = true;
		this.distanceFromMayor = 99f;
		this.clientTeamSize = 0;
		this.clientOtherTeamSize = 0;
		this.fillWaterPistolClientTime = 0f;
		this.hasLosMayor = false;
		this.fireChunkTime = 0f;
		this.setInitialCategories = false;
		this.category1 = "";
		this.category2 = "";
		this.category3 = "";
		this.gaveBlood = 0;
		this.bigQuest = "";
		this.bigQuestObjectCountTemp = 0;
		this.bigQuestObjectCountTotalTemp = 0;
		this.completingBigQuestLevel = false;
		this.failingBigQuestLevel = false;
		this.completedBigQuestLevel = false;
		this.previousStatusEffectChange = "";
		this.timeSinceCleaned = 0f;
		this.timeSinceWerewolfAlert = 0f;
		this.quitOnLevel = 0;
		this.zombieSpiritAgent = null;
		this.hasProtector = false;
		this.spawnedSupercops = 0;
		this.protectingAgent = null;
		this.zombieReaction = "";
		this.timeSinceSpawn = 0f;
		this.bloodTaken = 0;
		this.cannibalizedAmount = 0;
		this.countdownToInvisible = 0;
		this.timeSinceLastTookDrugs = 0f;
		this.challengedToFight = 0;
		this.challengedToFightAgentID = 0;
		this.challengedToFightAgent = null;
		this.shookDownAgent = null;
		this.shakedownAmount = 0;
		this.hiddenInObject = null;
		this.hiddenInBush = null;
		this.interactingUsingItem = null;
		this.wantsToExitLocation = null;
		this.bitingAgent = null;
		this.hasBitingAgent = false;
		this.bitingTarget = null;
		this.hasBitingTarget = false;
		this.cannibalizingTarget = null;
		this.hasCannibalizingTarget = false;
		this.arrestingAgent = null;
		this.hasArrestingAgent = false;
		this.gettingArrestedByAgent = null;
		this.hasGettingArrestedByAgent = false;
		this.stealingFromAgent = null;
		this.hasStealingFromAgent = false;
		this.formerPossessor = null;
		this.listeningToAgentsJoke = null;
		this.listeningToAgentsJokeNPC = null;
		this.goGettingTarget = null;
		this.hasGoGettingTarget = false;
		this.hoistingObject = null;
		this.rogueVisionSeenDead = false;
		this.dontStopForDanger = false;
		this.spawnedInChunk = false;
		if (this.underWater)
		{
			this.underWater = false;
		}
		this.lastTeleportedLocation = Vector2.zero;
		this.lastTeleportedQuest = null;
		this.curTraversable = "";
		this.deadTime = 0f;
		this.knockedOutTime = 0f;
		this.healthBeforeKnockout = 0f;
		this.tranqTime = 0;
		this.tranqer = null;
		this.mechTiedToPlayer = 0;
		this.hologramTime = 0f;
		this.hologram = false;
		this.usingVoucher = false;
		this.pause = 0f;
		this.timeInWall = 0;
		this.stealAttempts = 0;
		this.investigation = 0;
		this.investigationTarget = null;
		this.investigateX = 0;
		this.investigateY = 0;
		this.investigatePosition = Vector3.zero;
		this.investigatingCrime = false;
		this.crimeInvestigationTime = 0f;
		this.ownerID = 0;
		this.initialOwnerID = 0;
		this.initialStartingChunk = 0;
		this.patrolNum = 0;
		this.following = null;
		this.hasFollowing = false;
		this.previousFollowing = null;
		this.employer = null;
		this.hasEmployer = false;
		this.previousEmployer = null;
		this.hasPreviousEmployer = false;
		this.formerEmployer = null;
		this.hasFormerEmployer = false;
		this.attackCooldown = 0f;
		this.weaponCooldown = 0f;
		this.jobBig = "";
		this.jobBigCode = jobType.None;
		this.jobTransitioning = false;
		this.canWarn = null;
		this.justWarnedID = -1;
		this.canWarnBestDist = 0f;
		this.curNoiseVol = 0f;
		this.windowClaim = 0;
		this.prisonEscape = 0;
		this.changeElectionPoints = 0;
		this.changeElectionPoints2 = 0;
		this.changeElectionPoints3 = 0;
		this.changeElectionPoints4 = 0;
		this.missionElectionBonus = false;
		this.losCheckAtIntervalsList.Clear();
		this.slaveOwners.Clear();
		this.formerSlaveOwners.Clear();
		this.slavesOwned.Clear();
		this.gangMembers.Clear();
		this.playersReceivedPoints.Clear();
		this.hectoredAgents.Clear();
		this.formerSlaveOwner = null;
		this.hasFormerSlaveOwner = false;
		this.podiumPos = Vector3.zero;
		this.gaveFreeSlave = false;
		this.gotSlaveLegit = false;
		this.gang = 0;
		this.gangStalking = 0;
		this.gangMugging = 0;
		this.formerGang = 0;
		this.doingMugging = -1;
		this.copBotAccosting = -1;
		this.inCombat = false;
		this.inCombatRecently = false;
		this.inCombatRecentlyTime = 0f;
		this.isBattling = false;
		this.inFleeCombat = false;
		this.wontFlee = false;
		this.mustFlee = false;
		this.dontLeavePost = false;
		this.opponent = null;
		this.opponentID = -1;
		this.hasOpponent = false;
		this.previousOpponent = null;
		this.mindControlAgent = null;
		this.recentMindControlAgent = null;
		this.recentMindControlAgentInHole = null;
		this.hasPreviousOpponent = false;
		this.bloodyMessed = false;
		this.wanderFarDest = Vector3.zero;
		this.critted = false;
		this.hitByRocket = Vector3.zero;
		this.setInitialJustHitByAgent = false;
		this.justHitByAgent = this.gc.dummyAgent;
		this.justHitByAgent2 = null;
		this.justHitByAgent3 = false;
		this.justHitByAgentClientMindControl = null;
		this.hasJustHitByAgent = false;
		this.lastHitByAgent = null;
		this.killedByAgent = null;
		this.killedByAgentIndirect = null;
		this.zombifiedByAgent = null;
		this.myBackupAgent = null;
		this.killedOnClient = false;
		this.killsForEmployer = 0;
		this.cantSleep = false;
		this.battlingBeforeTrip = false;
		this.justGotUp = false;
		this.hasWindow = false;
		this.runBackToPosition = false;
		this.goBackToPosition = false;
		this.hasFled = false;
		this.normalEndurance = false;
		this.halfEndurance = false;
		this.halfEndurancePlus = false;
		this.halfEndurancePlus2 = false;
		this.halfEndurancePlus3 = false;
		this.chargingForward = false;
		this.bouncy = false;
		this.setupStats = false;
		this.justSpawned = false;
		this.justSpawnedFourPlayer = false;
		this.justSpawnedMult = false;
		this.hasMindControl = false;
		this.mindControlling = false;
		this.justUnderMindControl = false;
		this.justUnderMindControlAgent = null;
		this.myAIOffsetGroup = 0;
		this.justKnocked = 0f;
		this.mostRecentLandPos = Vector3.zero;
		this.mostRecentLandPos2 = Vector3.zero;
		this.mostRecentLandPosLight = Vector3.zero;
		this.mostRecentLandPosLight2 = Vector3.zero;
		this.previousPosTileDataCheck = Vector3.zero;
		this.curWallDestroyVelocity = Vector2.zero;
		this.isDummy = false;
		this.previousActiveState = false;
		this.curRightAngle = Vector2.zero;
		this.curPosLateUpdate = Vector2.zero;
		this.zombieWhenDead = false;
		this.nearWater = false;
		this.agentHealthBarIsActive = false;
		this.notMovedSinceLastAIUpdate = false;
		this.deadFiveSeconds = false;
		this.loud = false;
		this.needsCurAngle = false;
		this.gangLeader = false;
		this.hasMugged = false;
		this.arenaBattler = false;
		this.arenaBattleStarted = false;
		this.arenaFighting = false;
		this.sitAndListenToJoke = false;
		this.guardingSomething = false;
		this.didStartReal = false;
		this.wanderRepath = false;
		this.curPosition = Vector2.zero;
		this.curPosX = 0f;
		this.curPosY = 0f;
		this.previousPosition = Vector2.zero;
		this.previousPositionTick = Vector3.zero;
		this.previousPositionMindControlled = Vector3.zero;
		this.chargeDirection = Vector2.zero;
		this.jumpDirection = Vector2.zero;
		this.jumpEuler = Vector3.zero;
		this.jumpSpeed = 0f;
		this.justLanded = false;
		this.justLandedFrame = false;
		this.curAngle = 0f;
		this.previousAngle = 0f;
		this.previousPreviousAngle = 0f;
		this.deathMethod = "";
		this.deathMethodItem = "";
		this.deathMethodObject = "";
		this.deathKiller = "";
		this.mindControlRel = "";
		this.mindControlHate = 0f;
		this.identifierRel = relStatus.Neutral;
		this.assignedEventTrigger = null;
		this.assignedEventTrigger2 = null;
		this.assignedObjectReal = null;
		this.knockBackFrom = Vector3.zero;
		this.freedAgents.Clear();
		this.tattledOnAgents.Clear();
		this.sawBiteList.Clear();
		this.lastDamageVal = 0;
		this.cantShowHealthBar = 1f;
		this.swimWater = null;
		this.swimWaterID = 0;
		this.oozeTime = 0f;
		this.timeInWater = 0f;
		this.personalObjectButtonsType = "";
		this.curArsonTarget = null;
		this.arsonTargets.Clear();
		this.pathing = 0;
		this.turning = false;
		this.curQuest = null;
		this.questGiverQuest = null;
		this.questEnderQuest = null;
		this.killForQuest = null;
		this.rescueForQuest = null;
		this.agentFamily = "";
		this.Desires.Clear();
		this.Jobs.Clear();
		this.interests.Clear();
		this.patrolPointInterests.Clear();
		this.dangerRels.Clear();
		this.dangers.Clear();
		this.dangersAvoid.Clear();
		this.categories.Clear();
		this.nearbyChunks.Clear();
		this.streamingLoadChunkWorldDataList.Clear();
		this.startingAngle = 0;
		this.defaultGoal = "";
		this.defaultGoalCode = goalType.None;
		this.mostRecentNoise = null;
		this.mostRecentCleaningFocus = null;
		this.AISpeedOffset = 0;
		this.hue = 0;
		this.enduranceStatDefault = 0;
		this.strengthStatDefault = 0;
		this.speedStatDefault = 0;
		this.accuracyStatDefault = 0;
		this.myDialogueList.Clear();
		this.myDialogueType.Clear();
		this.annoyedGetOut = "";
		this.strike1 = "";
		this.strike2 = "";
		this.strike2Owner = "";
		this.mugMayor = "";
		this.streamingChunkLoaded = false;
		this.startingChunkWander = 0;
		this.startingChunkWanderReal = null;
		if (this.isPlayer == 0 || !this.gc.demoMode)
		{
			this.brain.RevertAllVars();
			this.statusEffects.RevertAllVars();
			this.pathfindingAI.RevertAllVars();
			this.relationships.RevertAllVars();
			this.brainUpdate.RevertAllVars();
			this.objectMult.RevertAllVars();
			if (!this.objectAgent)
			{
				this.agentSecurityBeams.RevertAllVars();
				this.inventory.RevertAllVars();
				if (this.specialInvDatabase != null)
				{
					this.specialInvDatabase.RevertAllVars();
				}
				this.objectSprite.RevertAllVars();
				this.combat.RevertAllVars();
				this.agentHitboxScript.RevertAllVars();
				this.melee.RevertAllVars();
				this.melee.meleeHitbox.RevertAllVars();
				this.gun.RevertAllVars();
				this.wallDestroyDetector.RevertAllVars();
			}
		}
		this.movement.RevertAllVars();
		if (!this.objectAgent)
		{
			base.GetComponent<Rigidbody2D>().isKinematic = false;
			this.EnableHitboxes(true);
			this.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
			this.agentSpriteTransform.localScale = Vector3.one;
			this.agentHeadTransform.localScale = Vector3.one;
			this.agentHeadTransformWB.localScale = Vector3.one;
			this.extraLight = null;
			this.melee.realArm2Sprite.SetSprite(this.melee.realArm2Sprite.GetSpriteIdByName("Arm"));
			this.melee.realArm2HSprite.SetSprite(this.melee.realArm2HSprite.GetSpriteIdByName("Arm"));
			this.myCollider2D.enabled = true;
			this.rb.simulated = true;
			this.EnableHitboxes(true);
			this.agentColliderNormalRb.simulated = true;
			this.agentColliderDeadRb.simulated = true;
			this.agentItemCollider.enabled = true;
			this.agentItemColliderRb.simulated = true;
			this.agentItemColliderTr.gameObject.SetActive(true);
			if (!this.gc.consoleVersion)
			{
				this.SimulateMouseboxesRb(true);
			}
			this.dangerDetector.enabled = false;
			this.wallDestroyDetectorCollider.enabled = false;
			this.wallDestroyDetector.rb.simulated = true;
			this.wallDestroyDetector.mySmallerDetectorCollider.enabled = false;
			this.SetGettingArrestedByAgent(null);
			this.SetGettingBitByAgent(null);
			this.SetEmployer(null);
			this.SetPreviousEmployer(null);
			this.SetFormerEmployer(null);
			this.go.layer = 20;
			this.interactionHelper.RevertAllVars();
			this.skillPoints.RevertAllVars();
		}
	}

	public void CheckSaveWorldData()
	{
		if (this.streamingModified || this.dead || this.health != this.healthMax || this.startingChunkWander != 0 || this.isQuestObject || this.modifiedChestStreaming)
		{
			this.gc.saveLoadStreaming.UpdateTileAgent(this);
			return;
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (this.streamingChunkObjectID != agent.streamingChunkObjectID && (agent.streamingChunkLoaded || agent.isPlayer != 0 || agent.hasEmployer))
			{
				Relationship relationship = this.relationships.GetRelationship(agent);
				if (relationship.relTypeCode != relationship.initialRelTypeCode)
				{
					this.gc.saveLoadStreaming.UpdateTileAgent(this);
					return;
				}
			}
		}
	}

	public void SaveWorldData(WorldDataAgent worldData, int elementPosition)
	{
		worldData.saveToFile[elementPosition] = false;
		if (this.dead || this.health != this.healthMax || this.isQuestObject)
		{
			worldData.saveToFile[elementPosition] = true;
		}
		else
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (this.streamingChunkObjectID != agent.streamingChunkObjectID && (agent.streamingChunkLoaded || agent.isPlayer != 0 || agent.hasEmployer))
				{
					Relationship relationship = this.relationships.GetRelationship(agent);
					if (relationship.relTypeCode != relationship.initialRelTypeCode)
					{
						worldData.saveToFile[elementPosition] = true;
						break;
					}
				}
			}
		}
		worldData.agentNameList[elementPosition] = this.agentName;
		worldData.deadList[elementPosition] = this.dead;
		worldData.disappearedList[elementPosition] = this.disappeared;
		worldData.healthList[elementPosition] = (int)this.health;
		if (this.startingChunkWander != 0)
		{
			worldData.wandererList[elementPosition] = true;
			worldData.originalPosListX[elementPosition] = this.gc.streamingWorldController.SetWorldActualPos(base.startingPosition.x);
			worldData.originalPosListY[elementPosition] = this.gc.streamingWorldController.SetWorldActualPos(base.startingPosition.y);
			worldData.streamingChunkObjectIDList[elementPosition] = this.streamingChunkObjectID;
		}
		if (this.dead)
		{
			worldData.newPosListX[elementPosition] = this.gc.streamingWorldController.SetWorldActualPos(this.tr.position.x - base.startingPosition.x);
			worldData.newPosListY[elementPosition] = this.gc.streamingWorldController.SetWorldActualPos(this.tr.position.y - base.startingPosition.y);
			worldData.angleList[elementPosition] = (int)this.tr.eulerAngles.z;
		}
		else
		{
			worldData.newPosListX[elementPosition] = 0f;
			worldData.newPosListY[elementPosition] = 0f;
		}
		for (int j = 0; j < 5; j++)
		{
			string invItemName = this.inventory.InvItemList[j].invItemName;
			int invItemCount = this.inventory.InvItemList[j].invItemCount;
			worldData.invItemList[j][elementPosition] = invItemName;
		}
		this.relationships.SaveWorldDataRels(worldData, elementPosition);
	}

	public void LoadWorldData(WorldDataAgent worldData, int elementPosition)
	{
		Debug.Log(string.Concat(new string[]
		{
			"LOAD AGENT: ",
			(this != null) ? this.ToString() : null,
			" - ",
			worldData.xList[elementPosition].ToString(),
			",",
			worldData.yList[elementPosition].ToString()
		}));
		this.streamingModified = true;
		if (worldData.wandererList[elementPosition])
		{
			this.agentName = worldData.agentNameList[elementPosition];
			base.startingPosition = this.gc.streamingWorldController.GetWorldActualPos(new Vector2(worldData.originalPosListX[elementPosition], worldData.originalPosListY[elementPosition]));
			this.streamingChunkObjectID = worldData.streamingChunkObjectIDList[elementPosition];
		}
		this.dead = worldData.deadList[elementPosition];
		if (worldData.disappearedList[elementPosition])
		{
			this.statusEffects.Disappear();
			bool flag = true;
			if (this.gc.streamingWorldController.curWorldChunk != null && this.gc.streamingWorldController.curWorldChunk.spawnedOnce)
			{
				flag = false;
			}
			if (flag)
			{
				this.gc.spawnerMain.SpawnWreckagePileGibs(this.tr.position, false);
			}
		}
		this.health = (float)worldData.healthList[elementPosition];
		if (this.dead)
		{
			this.tr.position = this.gc.streamingWorldController.GetWorldActualPos(new Vector2(worldData.newPosListX[elementPosition] + base.startingPosition.x, worldData.newPosListY[elementPosition] + base.startingPosition.y));
			this.tr.eulerAngles = new Vector3(0f, 0f, (float)worldData.angleList[elementPosition]);
		}
		this.relationships.LoadWorldDataRels(worldData, elementPosition);
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < 5; i++)
		{
			list.Add(worldData.invItemList[i][elementPosition]);
			list2.Add(worldData.invItemCountList[i][elementPosition]);
		}
		base.StartCoroutine(this.LoadWorldData2(list, list2));
	}

	private IEnumerator LoadWorldData2(List<string> itemNameList, List<int> itemCountList)
	{
		while (!this.inventory.createdInventory)
		{
			yield return null;
		}
		this.inventory.ClearInventory(true);
		for (int i = 0; i < 5; i++)
		{
			string text = itemNameList[i];
			int num = itemCountList[i];
			if (text != "" && text != null)
			{
				this.inventory.AddItem(text, num);
			}
		}
		this.inventory.filledChestStreaming = true;
		yield break;
	}

	protected override void Awake()
	{
		base.Awake();
		if (base.name != "DummyAgent" && !base.name.Contains("BackupAgent"))
		{
			GameController gc = this.gc;
			int agentCount = gc.agentCount;
			gc.agentCount = agentCount + 1;
			this.agentID = agentCount;
			this.gc.agentList.Add(this);
			this.gc.agentListWithBackups.Add(this);
		}
		else if (base.name != "DummyAgent")
		{
			this.gc.agentDicWithBackups.Add(this.agentID, this);
			this.gc.agentListWithBackups.Add(this);
		}
		else
		{
			this.gc.dummyAgent = this;
			this.isDummy = true;
		}
		if (base.name.Contains("ObjectAgent"))
		{
			this.objectAgent = true;
		}
		this.isAgent = true;
		this.relationships = base.GetComponent<Relationships>();
		this.LOSRange = 13.44f;
		this.LOSCone = 96f;
		this.hearingRange = 100f;
		this.statusEffects = base.GetComponent<StatusEffects>();
		this.relationships = base.GetComponent<Relationships>();
		this.inventory = base.GetComponent<InvDatabase>();
		this.agentInvDatabase = base.GetComponent<InvDatabase>();
		this.movement = base.GetComponent<Movement>();
		this.skillPoints = base.GetComponent<SkillPoints>();
		this.agentCollider = base.GetComponent<CircleCollider2D>();
		this.myCollider2D = base.GetComponent<Collider2D>();
		this.agentInteractions = new AgentInteractions();
		this.networkVisibility2 = base.GetComponent<NetworkVisibility2>();
		this.agentSecurityBeams = base.GetComponent<AgentSecurityBeams>();
		base.interactable = true;
		base.functional = true;
		this.wasOnCamera = true;
		if (!this.objectAgent)
		{
			this.agentHitboxScript = this.tr.GetChild(0).transform.GetChild(0).GetComponent<AgentHitbox>();
			this.agentHitboxGo = this.tr.GetChild(0).transform.GetChild(0).gameObject;
			this.agentColliderNormalGo = this.agentHitboxScript.transform.Find("AgentHitboxColliders").transform.Find("AgentColliderNormal").gameObject;
			this.agentColliderDeadGo = this.agentHitboxScript.transform.Find("AgentHitboxColliders").transform.Find("AgentColliderDead").gameObject;
			this.agentColliderNormal = this.agentColliderNormalGo.GetComponent<BoxCollider2D>();
			this.agentColliderDead = this.agentColliderDeadGo.GetComponent<BoxCollider2D>();
			this.agentColliderNormalRb = this.agentColliderNormalGo.GetComponent<Rigidbody2D>();
			this.agentColliderDeadRb = this.agentColliderDeadGo.GetComponent<Rigidbody2D>();
			this.dangerDetector = this.tr.Find("DangerDetector").GetComponent<CircleCollider2D>();
			this.wallDestroyDetectorCollider = this.tr.Find("WallDestroyDetector").GetComponent<CircleCollider2D>();
			this.agentSpriteContainer = this.tr.GetChild(0);
			this.wallDestroyDetector = base.GetComponentInChildren<WallDestroyDetector>();
			this.agentMouseBoxTr = this.tr.Find("MouseBox").transform;
			this.agentMouseBoxNormal = this.agentMouseBoxTr.Find("MouseBoxNormal").GetComponent<AgentMouseBox>();
			this.agentMouseBoxDead = this.agentMouseBoxTr.Find("MouseBoxDead").GetComponent<AgentMouseBox>();
			this.interactionHelper = this.tr.GetChild(1).GetComponent<InteractionHelper>();
			this.agentItemCollider = this.tr.GetChild(2).GetComponent<BoxCollider2D>();
			this.agentItemColliderRb = this.agentItemCollider.GetComponent<Rigidbody2D>();
			this.agentItemColliderTr = this.tr.GetChild(2).transform;
			this.depthMask = this.tr.GetChild(0).Find("DepthMask").gameObject;
			this.agentHelperTr = this.tr.Find("AgentHelper").transform;
			this.rogueLight = this.agentHitboxScript.transform.Find("RogueLight").GetComponent<LightSprite>();
			this.rogueLight.rogueLight = true;
			this.wholeBody = this.agentHitboxGo.transform.Find("WholeBody").GetComponent<WholeBody>();
			this.wholeBody.gc = this.gc;
			this.wholeBody.agent = this;
			this.playerIdentifier = this.sprTr.Find("PlayerIdentifier").gameObject;
			this.playerIdentifierTr = this.playerIdentifier.transform;
			this.agentSpriteTransform = this.tr.GetChild(0).transform.GetChild(0).transform;
			this.agentHeadTransform = this.agentSpriteTransform.transform.GetChild(0).transform;
			this.agentHeadTransformWB = this.agentSpriteTransform.Find("WholeBody").Find("WholeBodyContainer").GetChild(0)
				.transform;
			this.agentSpriteAnimator = this.agentSpriteTransform.GetComponent<Animator>();
			base.StartCoroutine(this.TurnOffAnimatorLate());
			this.agentMouseBoxNormalRb = this.agentMouseBoxNormal.GetComponent<Rigidbody2D>();
			this.agentMouseBoxDeadRb = this.agentMouseBoxNormal.GetComponent<Rigidbody2D>();
			this.simpleSmoothModifier = base.GetComponent<SimpleSmoothModifier>();
		}
		this.playfieldObjectType = "Agent";
		this.playfieldObjectAgent = this;
		if (this.gc.lightingType == "Med" || this.gc.lightingType == "None")
		{
			this.lightingTypeMedNon = true;
		}
		this.brain = base.GetComponent<Brain>();
		this.brainUpdate = base.GetComponent<BrainUpdate>();
		this.combat = base.GetComponent<Combat>();
		this.goalDetails = base.GetComponent<GoalDetails>();
		this.pathfindingAI = base.GetComponent<PathfindingAI>();
		this.gun = base.GetComponentInChildren<Gun>();
		this.melee = base.GetComponentInChildren<Melee>();
		this.rigidBody2D = base.GetComponent<Rigidbody2D>();
		this.pathSeeker = base.GetComponent<Seeker>();
		this.rotationThreshold = 1f;
		this.lerpRateRot = 15f;
		if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			this.hasLight = true;
		}
	}

	public new void RecycleAwake()
	{
		base.RecycleAwake();
		if (base.name != "DummyAgent" && !base.name.Contains("BackupAgent"))
		{
			GameController gc = this.gc;
			int agentCount = gc.agentCount;
			gc.agentCount = agentCount + 1;
			this.agentID = agentCount;
			this.gc.agentList.Add(this);
			this.gc.agentListWithBackups.Add(this);
		}
		else if (base.name != "DummyAgent")
		{
			this.gc.agentDicWithBackups.Add(this.agentID, this);
			this.gc.agentListWithBackups.Add(this);
		}
		else
		{
			this.gc.dummyAgent = this;
			this.isDummy = true;
		}
		if (base.name.Contains("ObjectAgent"))
		{
			this.objectAgent = true;
		}
		this.wasOnCamera = true;
		if (!this.objectAgent)
		{
			this.agentHitboxScript.shadowGO.SetActive(true);
			if (this.rogueVisionInvisible)
			{
				this.rogueVisionInvisible = false;
				this.objectSprite.agentColorDirty = true;
				this.objectSprite.SetRenderer("Off");
			}
			this.melee.meleeColliders.go.SetActive(false);
			if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
			{
				this.hasLight = true;
			}
			base.StartCoroutine(this.TurnOffAnimatorLate());
		}
		try
		{
			this.curTileData = this.gc.tileInfo.GetTileData(this.tr.position);
		}
		catch
		{
		}
	}

	private void Start()
	{
		if (this.initializingForPool)
		{
			this.initializingForPool = false;
			return;
		}
		this.testingNewWallDestroy = true;
		this.testingNewClientLerps = false;
		if (!this.objectAgent && !this.dead)
		{
			this.wholeBody.gameObject.SetActive(false);
		}
		NetworkIdentity component = base.GetComponent<NetworkIdentity>();
		bool flag = false;
		if (component != null && component.isLocalPlayer)
		{
			flag = true;
		}
		if ((this.agentName == "" || this.agentName == null) && !this.gc.streamingWorldController.settingUpPools)
		{
			Debug.Log(string.Concat(new string[]
			{
				"Start PlayerAgent: ",
				(this != null) ? this.ToString() : null,
				" - ",
				this.gc.serverPlayer.ToString(),
				" - ",
				this.startedLocalPlayer.ToString(),
				" - ",
				this.UID.ToString(),
				" - ",
				this.playerColor.ToString(),
				" - ",
				this.isPlayer.ToString(),
				" - ",
				flag.ToString()
			}));
		}
		this.StartReal();
	}

	private IEnumerator Testt()
	{
		NetworkIdentity tempNetIdentity = base.GetComponent<NetworkIdentity>();
		bool localAuthority = false;
		for (;;)
		{
			if (this.isPlayer != 0 && this.playerColor != 1)
			{
				if (tempNetIdentity != null && tempNetIdentity.isLocalPlayer)
				{
					localAuthority = true;
				}
				Debug.Log(string.Concat(new string[]
				{
					"ARR: ",
					(this != null) ? this.ToString() : null,
					" - ",
					this.isPlayer.ToString(),
					" - ",
					this.playerColor.ToString(),
					" - ",
					this.UID.ToString(),
					" - ",
					this.objectMult.localPlayerAuthority.ToString(),
					" - ",
					localAuthority.ToString()
				}));
			}
			yield return null;
		}
		yield break;
	}

	private IEnumerator StartRealWait()
	{
		Debug.LogError(string.Concat(new string[]
		{
			"STARTREALWAIT ",
			(this != null) ? this.ToString() : null,
			" - ",
			this.UID.ToString(),
			" - ",
			this.playerColor.ToString()
		}));
		this.gc.saveGame.LoadClient3();
		while (this.gc.clientRestoringCharacter && !this.gc.loadedClientData)
		{
			yield return null;
		}
		Debug.LogError(string.Concat(new string[]
		{
			"STARTREALFINISHED ",
			(this != null) ? this.ToString() : null,
			" - ",
			this.UID.ToString(),
			" - ",
			this.playerColor.ToString()
		}));
		this.StartReal();
		yield break;
	}

	public void StartReal()
	{
		this.dirtyObject = true;
		if (!this.gc.serverPlayer && (this.agentName == "" || this.agentName == null) && !this.localPlayer)
		{
			this.gc.StartCoroutine(this.StartReal2());
			return;
		}
		this.StartReal3();
	}

	private IEnumerator StartReal2()
	{
		this.agentSpriteContainer.gameObject.SetActive(false);
		while ((this.agentName == "" || this.agentName == null) && !this.localPlayer)
		{
			yield return null;
		}
		if (!this.didStartReal)
		{
			this.StartReal3();
		}
		yield break;
	}

	public void StartReal3()
	{
		if (this.agentSpriteContainer != null && !this.agentSpriteContainer.gameObject.activeSelf)
		{
			this.agentSpriteContainer.gameObject.SetActive(true);
		}
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		this.currentlySettingUpStats = true;
		if (this.gc.multiplayerMode)
		{
			this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
			if (this.oma.hostPlayer)
			{
				this.gc.hostPlayer = this;
			}
			if (this.gc.serverPlayer && this.gc.multiplayerMode && this.localPlayer)
			{
				try
				{
					this.objectMult.StartCoroutine(this.objectMult.WaitForEveryoneToFinishLevel());
					this.objectMult.WaitForEveryoneToDie();
				}
				catch
				{
					Debug.LogError("Agent Initialization Error 1");
				}
			}
			if (!this.localPlayer)
			{
				int playerColor = this.playerColor;
			}
			if (!this.gc.serverPlayer)
			{
				if (this.playerColor != 0 && !this.gc.playerAgentList.Contains(this))
				{
					this.gc.playerAgentList.Add(this);
				}
				if (this.playerUniqueID.Contains("Playerr") && this.isPlayer == 0)
				{
					this.isPlayer = this.playerColor + 2;
					base.name = this.playerUniqueID;
				}
				string agentName = this.agentName;
				if (agentName != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(agentName);
					if (num <= 503018864U)
					{
						if (num != 292450146U)
						{
							if (num != 500517340U)
							{
								if (num == 503018864U)
								{
									if (agentName == "Ghost")
									{
										this.ghost = true;
									}
								}
							}
							else if (agentName == "ButlerBot")
							{
								this.butlerBot = true;
								this.inhuman = true;
							}
						}
						else if (agentName == "Hologram")
						{
							this.hologram = true;
							this.inhuman = true;
						}
					}
					else if (num <= 1943090559U)
					{
						if (num != 673974798U)
						{
							if (num == 1943090559U)
							{
								if (agentName == "Robot")
								{
									this.killerRobot = true;
									this.inhuman = true;
								}
							}
						}
						else if (agentName == "CopBot")
						{
							this.copBot = true;
							this.inhuman = true;
						}
					}
					else if (num != 2203525375U)
					{
						if (num == 3276011069U)
						{
							if (agentName == "MechEmpty")
							{
								this.mechEmpty = true;
							}
						}
					}
					else if (agentName == "Zombie")
					{
						this.zombified = true;
					}
				}
				if (base.name != "DummyAgent")
				{
					try
					{
						this.relationships.SetupRelationshipList();
					}
					catch
					{
						Debug.LogError("Agent Initialization Error 2a " + ((this != null) ? this.ToString() : null));
					}
					try
					{
						this.relationships.SetupRelationshipList2();
					}
					catch
					{
						Debug.LogError("Agent Initialization Error 2b " + ((this != null) ? this.ToString() : null));
					}
					try
					{
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent = this.gc.agentList[i];
							if (this != agent)
							{
								try
								{
									this.relationships.SetupRelationshipOriginal(agent);
								}
								catch
								{
									string text = "Agent Initialization Error 2d ";
									string text2 = ((this != null) ? this.ToString() : null);
									string text3 = " - ";
									Agent agent2 = agent;
									Debug.LogError(text + text2 + text3 + ((agent2 != null) ? agent2.ToString() : null));
								}
								try
								{
									agent.relationships.SetupRelationshipOriginal(this);
								}
								catch
								{
									string text4 = "Agent Initialization Error 2e ";
									string text5 = ((this != null) ? this.ToString() : null);
									string text6 = " - ";
									Agent agent3 = agent;
									Debug.LogError(text4 + text5 + text6 + ((agent3 != null) ? agent3.ToString() : null));
								}
							}
						}
					}
					catch
					{
						Debug.LogError("Agent Initialization Error 2c " + ((this != null) ? this.ToString() : null));
					}
				}
				if (this.oma.notReadyToEnterLevel)
				{
					try
					{
						this.SetInvisible(true);
						this.statusEffects.Disappear(true);
					}
					catch
					{
						Debug.LogError("Agent Initialization Error 3");
					}
				}
				if (this.dead && !this.teleporting && !this.FellInHole())
				{
					this.bulletsCanPass = true;
				}
				if (this.oma.hidden)
				{
					this.agentHitboxScript.shadow.GetComponent<MeshRenderer>().enabled = false;
				}
				if (this.oma.effectsOnSpawn && this.playerColor == 0)
				{
					this.SpawnParticleEffect("Spawn", this.tr.position);
					this.gc.audioHandler.Play(this, "Spawn");
				}
				base.StartCoroutine(this.SpawnSyncvarsFailSafe(this.oma.hostPlayer, this.oma.notReadyToEnterLevel, this.oma.hidden, this.oma.effectsOnSpawn));
				if (this.dead)
				{
					this.gun.HideGun();
					this.melee.HideMelee();
				}
			}
			if (this.disappeared && this.dead)
			{
				try
				{
					base.StartCoroutine(this.statusEffects.DisappearOnClient());
				}
				catch
				{
					Debug.LogError("Agent Initialization Error 4");
				}
				if (this.gc.streamingWorld)
				{
					bool flag = true;
					if (this.gc.streamingWorldController.curWorldChunk != null && this.gc.streamingWorldController.curWorldChunk.spawnedOnce)
					{
						flag = false;
					}
					if (flag)
					{
						this.gc.spawnerMain.SpawnWreckagePileGibs(this.tr.position, false);
					}
				}
			}
		}
		if (this.gc.multiplayerMode && this.isPlayer == 0)
		{
			try
			{
				this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
				if (base.GetComponent<NetworkIdentity>().localPlayerAuthority)
				{
					base.GetComponent<NetworkIdentity>().localPlayerAuthority = false;
					Debug.Log("Set LocalPlayerAuthority False: " + ((this != null) ? this.ToString() : null) + " - " + this.playerColor.ToString());
				}
			}
			catch
			{
				Debug.LogError("Agent Initialization Error 5");
			}
		}
		if (this.gc.multiplayerMode)
		{
			try
			{
				if ((this.gc.serverPlayer && !this.localPlayer && this.isPlayer != 0) || (!this.gc.serverPlayer && !this.localPlayer))
				{
					this.agentCollider.enabled = false;
				}
			}
			catch
			{
				Debug.LogError("Agent Initialization Error 6");
			}
		}
		if (this.gc.multiplayerMode && (base.name == "Agent(Clone)" || base.name == "AgentPlayer(Clone)" || base.name == ""))
		{
			try
			{
				this.objectMultAgent.SetIdentity();
				this.gc.AddMultPlayerDetails(base.gameObject, this.gc.playerAgentList.Count + 2);
			}
			catch
			{
				Debug.LogError("Agent Initialization Error 7");
			}
		}
		if (!this.gc.sessionDataBig.loadedDialogue && this.agentID != 0)
		{
			try
			{
				this.LoadDialogue();
				this.gc.sessionDataBig.loadedDialogue = true;
			}
			catch
			{
				Debug.LogError("Agent Initialization Error 8");
			}
		}
		try
		{
			this.description = this.gc.nameDB.GetName(this.agentName, "Description");
		}
		catch
		{
			Debug.LogError("Agent Initialization Error 9");
		}
		if (!this.objectAgent)
		{
			try
			{
				tk2dSprite component = this.playerIdentifier.GetComponent<tk2dSprite>();
				if (this.isPlayer > 0)
				{
					if (this.gc.coopMode || this.gc.fourPlayerMode)
					{
						if (this.isPlayer == 1)
						{
							component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier1"));
						}
						else if (this.isPlayer == 2)
						{
							component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier2"));
						}
						else if (this.isPlayer == 3)
						{
							component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier3"));
						}
						else if (this.isPlayer == 4)
						{
							component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier4"));
						}
						else if (this.isPlayer == 5)
						{
							component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier4"));
						}
					}
					else if (this.gc.multiplayerMode)
					{
						base.StartCoroutine(this.WaitToSetPlayerIdentifier());
					}
					else if (this.gc.sessionDataBig.showPlayerIdentifier)
					{
						component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier1"));
					}
					else if (this.identifierRel == relStatus.Neutral)
					{
						component.gameObject.SetActive(false);
					}
				}
				else if (this.identifierRel == relStatus.Neutral)
				{
					component.gameObject.SetActive(false);
				}
			}
			catch
			{
				Debug.LogError("Agent Initialization Error 10");
			}
			try
			{
				base.StartCoroutine(this.GetJustHitByAgentWhenPossible());
			}
			catch
			{
				Debug.LogError("Agent Initialization Error 11");
			}
		}
		if (this.isPlayer != 0)
		{
			base.StartCoroutine(this.SetBigQuestStatus());
		}
		if (!this.fakeStreaming && !this.cameFromFakeStreaming)
		{
			this.interest = null;
			this.patrolPointInterest = null;
			this.danger = null;
			this.curQuest = null;
			this.questGiverQuest = null;
			this.questEnderQuest = null;
			this.killForQuest = null;
			this.rescueForQuest = null;
			this.hasQuestGiverQuest = false;
			this.hasQuestEnderQuest = false;
		}
		if (this.agentName == "ObjectAgent" || this.agentName == "Hologram")
		{
			if (!this.objectAgent)
			{
				base.GetComponent<Rigidbody2D>().isKinematic = true;
				this.EnableHitboxes(false);
				this.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = false;
				if (this.agentName == "ObjectAgent")
				{
					this.melee.meleeHitbox.GetComponent<BoxCollider2D>().enabled = false;
				}
			}
			this.bulletsCanPass = true;
			this.meleeCanPass = true;
		}
		if (!this.setupStats && !this.objectAgent)
		{
			this.SetupAgentStats("");
		}
		if (this.isPlayer == 0 || !this.localPlayer)
		{
			AgentHealthBar component2 = this.gc.spawnerMain.agentHealthBarPrefab.Spawn(this.tr.position).GetComponent<AgentHealthBar>();
			component2.agent = this;
			component2.playfieldObject = this;
			component2.SetupStuff();
			this.agentHealthBar = component2;
		}
		else
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.operatingBarPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f));
			OperatingBar component3 = gameObject.GetComponent<OperatingBar>();
			if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				gameObject.transform.SetParent(this.gc.operatingBarNest.transform);
			}
			else if (this.isPlayer == 1)
			{
				gameObject.transform.SetParent(this.gc.worldSpaceGUIP1Tr.transform.Find("Scaler").transform.Find("OperatingBarNest"));
				gameObject.layer = 1;
			}
			else if (this.isPlayer == 2)
			{
				gameObject.transform.SetParent(this.gc.worldSpaceGUIP2Tr.transform.Find("Scaler").transform.Find("OperatingBarNest"));
				gameObject.layer = 2;
			}
			else if (this.gc.fourPlayerMode)
			{
				if (this.isPlayer == 3)
				{
					gameObject.transform.SetParent(this.gc.worldSpaceGUIP3Tr.transform.Find("Scaler").transform.Find("OperatingBarNest"));
					gameObject.layer = 2;
				}
				else if (this.isPlayer == 4)
				{
					gameObject.transform.SetParent(this.gc.worldSpaceGUIP4Tr.transform.Find("Scaler").transform.Find("OperatingBarNest"));
					gameObject.layer = 2;
				}
			}
			component3.agent = this;
			component3.playfieldObject = this;
			this.operatingBar = component3;
			PlayerIndicator component4 = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.playerIndicatorPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.gc.playerIndicatorNest.transform).GetComponent<PlayerIndicator>();
			component4.agent = this;
			component4.playfieldObject = this;
			this.playerIndicator = component4;
			if (this.gc.multiplayerMode)
			{
				if (this.playerColor == 1)
				{
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.cyan;
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.playerUniqueID;
					this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[8];
				}
				else if (this.playerColor == 2)
				{
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.green;
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.playerUniqueID;
					this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[10];
				}
				else if (this.playerColor == 3)
				{
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.magenta;
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.playerUniqueID;
					this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[9];
				}
				else if (this.playerColor == 4)
				{
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.yellow;
					this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.playerUniqueID;
					this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[7];
				}
			}
			else if (this.isPlayer == 2)
			{
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.green;
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Player2", "Interface");
				this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[10];
			}
			else if (this.isPlayer == 3)
			{
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.magenta;
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Player3", "Interface");
				this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[9];
			}
			else if (this.isPlayer == 4)
			{
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.yellow;
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Player4", "Interface");
				this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[7];
			}
			else
			{
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().color = Color.cyan;
				this.playerIndicator.transform.Find("Text").GetComponent<Text>().text = this.gc.nameDB.GetName("Player1", "Interface");
				this.playerIndicator.transform.Find("Image").GetComponent<Image>().sprite = this.gr.minimapImages[8];
			}
		}
		if (this.gc.multiplayerMode)
		{
			if (this.objectMultAgent.isLocalPlayer)
			{
				this.objectMult.InvokeRepeating("ProvideRotationToServer", 0.01f, 0.1f);
				if (!this.gc.serverPlayer)
				{
					this.objectMult.InvokeRepeating("ProvideWalkingToServer", 0.01f, 0.1f);
				}
				Debug.Log(string.Concat(new string[]
				{
					"UNIQUEID: ",
					this.playerUniqueID,
					" - ",
					this.playerUniqueIDLocal,
					" - ",
					this.playerColor.ToString()
				}));
				if (!this.sentJoinedGame)
				{
					this.objectMult.SendChatAnnouncement("JoinedGame", this.playerUniqueIDLocal, "");
					this.sentJoinedGame = true;
				}
				else
				{
					this.objectMult.SendChatAnnouncement("JoinedLevel", this.playerUniqueIDLocal, "");
				}
			}
			else if (this.gc.serverPlayer)
			{
				this.objectMult.InvokeRepeating("ProvideRotationToServer", 0.01f, 0.1f);
			}
		}
		this.gc.spawnerMain.SetLighting(this);
		if (this.gc.multiplayerMode && !this.brainUpdate.startedBrain && ((this.gc.serverPlayer && !this.localPlayer && this.isPlayer != 0) || !this.gc.serverPlayer))
		{
			this.SetBrainActive(true);
			if (!this.brainUpdate.startedBrain)
			{
				base.StartCoroutine(this.brainUpdate.StartBrain(this.gc.loadLevel.totalAISpeedOffset));
			}
		}
		if (!this.transforming && !this.possessing && !this.wasPossessing && !this.localPlayer && this.agentHealthBar != null && this.playerColor == 0 && !this.isDummy && !base.name.Contains("Backup") && this.gc.multiplayerMode)
		{
			this.cantShowHealthBar = 1f;
			if (!this.gc.serverPlayer)
			{
				this.health = (float)this.currentHealth;
			}
			this.agentHealthBar.ChangeHealth();
			string agentName2 = this.agentName;
			string text7 = " (";
			NetworkInstanceId objectNetID = this.objectNetID;
			base.name = agentName2 + text7 + objectNetID.ToString() + ")";
		}
		if (this.KnockedOut() && !this.arrested && !this.disappeared)
		{
			this.gc.spawnerMain.SpawnStateIndicator(this, "DizzyStars");
		}
		else if (this.sleeping)
		{
			this.gc.spawnerMain.SpawnStateIndicator(this, "Sleep");
		}
		if (this.agentName == "CopBot")
		{
			this.agentSecurityBeams.enabled = true;
			this.tr.Find("AgentSecurityBeams").gameObject.SetActive(true);
			this.agentSecurityBeams.SetupParticleStuff();
		}
		else if (!this.objectAgent)
		{
			this.agentSecurityBeams.enabled = false;
			this.tr.Find("AgentSecurityBeams").gameObject.SetActive(false);
		}
		if (!this.objectAgent)
		{
			this.objectSprite.agentColorDirty = true;
		}
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.DoVisualStuffWhenLoaded());
		}
		if (!this.gc.serverPlayer && this.playerColor == 0 && !this.objectAgent)
		{
			this.interactionHelper.gameObject.SetActive(false);
		}
		this.currentlySettingUpStats = false;
		this.didStartReal = true;
		if (this.gc.multiplayerMode && this.playerColor != 0)
		{
			Debug.Log(string.Concat(new string[]
			{
				"DIDSTARTREAL: ",
				(this != null) ? this.ToString() : null,
				" - ",
				this.playerUniqueID,
				" - ",
				this.playerUniqueIDLocal,
				" - ",
				this.playerColor.ToString(),
				" - ",
				this.isPlayer.ToString(),
				" - ",
				this.UID.ToString()
			}));
		}
	}

	private IEnumerator SpawnSyncvarsFailSafe(bool myHostPlayer, bool myNotReadyToEnterLevel, bool myHidden, bool myEffectsOnSpawn)
	{
		yield return null;
		yield return null;
		if (!myHostPlayer && this.oma.hostPlayer)
		{
			this.gc.hostPlayer = this;
		}
		if (!myNotReadyToEnterLevel && this.oma.notReadyToEnterLevel)
		{
			try
			{
				this.SetInvisible(true);
				this.statusEffects.Disappear(true);
			}
			catch
			{
				Debug.LogError("Agent Initialization Error 3");
			}
		}
		if (!myHidden && this.oma.hidden)
		{
			this.agentHitboxScript.shadow.GetComponent<MeshRenderer>().enabled = false;
		}
		if (!myEffectsOnSpawn && this.oma.effectsOnSpawn && this.playerColor == 0)
		{
			this.SpawnParticleEffect("Spawn", this.tr.position);
			this.gc.audioHandler.Play(this, "Spawn");
		}
		yield break;
	}

	public void RecycleStart()
	{
		base.StartCoroutine(this.RecycleStart2());
	}

	private IEnumerator RecycleStart2()
	{
		yield return null;
		this.Start();
		this.brain.RecycleStart();
		this.brainUpdate.RecycleStart();
		this.pathfindingAI.RecycleStart();
		if (!this.objectAgent)
		{
			this.objectSprite.RecycleStart();
			this.combat.RecycleStart();
			this.inventory.RecycleStartAgent();
			this.statusEffects.RecycleStart();
			yield return null;
			if (this.hasSpecialInvDatabase)
			{
				this.specialInvDatabase.agent = this;
				this.specialInvDatabase.FillSpecialInv();
			}
		}
		yield break;
	}

	private IEnumerator DoVisualStuffWhenLoaded()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (this.curTileData.water)
		{
			this.agentHitboxScript.EnterWater();
		}
		if (this.sleeping || this.oma.sittingDir != 0 || this.dancing || this.dead)
		{
			if (this.sleeping)
			{
				this.gc.spawnerMain.SpawnStateIndicator(this, "Sleep");
			}
			this.agentHitboxScript.wholeBodyMode = 0;
		}
		this.agentHitboxScript.MustRefresh();
		yield break;
	}

	private IEnumerator TurnOffAnimatorLate()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.agentSpriteAnimator.enabled = false;
		yield break;
	}

	private IEnumerator GetJustHitByAgentWhenPossible()
	{
		while (this.gc.dummyAgent == null)
		{
			yield return null;
		}
		this.SetJustHitByAgent(this.gc.dummyAgent);
		yield break;
	}

	private IEnumerator TestStatusEffect()
	{
		yield return new WaitForSeconds(0.1f);
		yield break;
	}

	private IEnumerator WaitToGetNewClientInfo()
	{
		while (this.playerUniqueNum == 0 && (this.playerUniqueID == "" || this.playerUniqueID == null))
		{
			yield return null;
		}
		if (!this.gc.playerAgentList.Contains(this))
		{
			this.gc.playerAgentList.Add(this);
		}
		this.isPlayer = this.playerColor + 2;
		base.name = this.playerUniqueID;
		base.GetComponent<NetworkVisibilityPlayer>();
		this.SetPlayerIdentifier();
		yield break;
	}

	private IEnumerator WaitToSetPlayerIdentifier()
	{
		while (this.playerUniqueNum == 0 && (this.playerUniqueID == "" || this.playerUniqueID == null))
		{
			yield return null;
		}
		this.SetPlayerIdentifier();
		yield break;
	}

	public void SetPlayerIdentifier()
	{
		Debug.Log("SetPlayerIdentifier " + ((this != null) ? this.ToString() : null) + " - " + this.playerColor.ToString());
		tk2dSprite component = this.sprTr.Find("PlayerIdentifier").GetComponent<tk2dSprite>();
		component.gameObject.SetActive(true);
		switch (this.playerColor)
		{
		case 1:
			component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier1"));
			break;
		case 2:
			component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier2"));
			break;
		case 3:
			component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier3"));
			break;
		case 4:
			component.SetSprite(component.GetSpriteIdByName("PlayerIdentifier4"));
			break;
		}
		this.gc.minimap.SetPlayerMarkerActive(this, this.playerColor);
		this.gc.minimapBig.SetPlayerMarkerActive(this, this.playerColor);
		base.StartCoroutine(this.WaitToRetrieveTraits());
		base.InvokeRepeating("GetPing", -0.1f, 1f);
	}

	private IEnumerator SetBigQuestStatus()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		bool flag = this.gc.challenges.Contains("QuickGame");
		if ((!flag && !this.gc.serverPlayer && (this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] == "" || this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] == null || (this.gc.sessionDataBig.curLevel != this.quitOnLevel && this.quitOnLevel != 0)) && this.gc.sessionDataBig.curLevel != 1 && this.gc.sessionDataBig.curLevel != 4 && this.gc.sessionDataBig.curLevel != 7 && this.gc.sessionDataBig.curLevel != 10 && this.gc.sessionDataBig.curLevel != 13) || (flag && !this.gc.serverPlayer && (this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] == "" || this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] == null || (this.gc.sessionDataBig.curLevel != this.quitOnLevel && this.quitOnLevel != 0)) && this.gc.sessionDataBig.curLevel != 1 && this.gc.sessionDataBig.curLevel != 3 && this.gc.sessionDataBig.curLevel != 5 && this.gc.sessionDataBig.curLevel != 7 && this.gc.sessionDataBig.curLevel != 9))
		{
			this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] = "QuestWaitForNextArea";
		}
		else if ((!flag && this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] != "QuestCompleted" && (this.gc.sessionDataBig.curLevel == 1 || this.gc.sessionDataBig.curLevel == 4 || this.gc.sessionDataBig.curLevel == 7 || this.gc.sessionDataBig.curLevel == 10 || this.gc.sessionDataBig.curLevel == 13)) || (flag && this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] != "QuestCompleted" && (this.gc.sessionDataBig.curLevel == 1 || this.gc.sessionDataBig.curLevel == 3 || this.gc.sessionDataBig.curLevel == 5 || this.gc.sessionDataBig.curLevel == 7 || this.gc.sessionDataBig.curLevel == 9)))
		{
			this.gc.sessionData.bigQuestStatusTheme[this.isPlayer - 1] = "QuestInProgress";
			this.gc.sessionData.bigQuestCountTheme[this.isPlayer - 1] = 0;
		}
		Debug.Log(string.Concat(new string[]
		{
			"SetBigQuestStatus ",
			(this != null) ? this.ToString() : null,
			" - ",
			this.gc.serverPlayer.ToString(),
			" - ",
			this.gc.sessionData.bigQuestStatusGame[this.isPlayer - 1],
			" - ",
			this.gc.sessionDataBig.curLevel.ToString(),
			" - ",
			this.quitOnLevel.ToString()
		}));
		if ((!this.gc.serverPlayer || this.gc.loadLevel.didComeFromElevator) && (this.gc.sessionData.bigQuestStatusGame[this.isPlayer - 1] == "" || this.gc.sessionData.bigQuestStatusGame[this.isPlayer - 1] == null || (this.gc.sessionDataBig.curLevel != this.quitOnLevel && this.quitOnLevel != 0)) && this.gc.sessionDataBig.curLevel != 1)
		{
			if (this.gc.loadLevel.didComeFromElevator)
			{
				this.gc.sessionData.bigQuestStatusGame[this.isPlayer - 1] = "QuestStartFromBeginning";
			}
			else
			{
				this.gc.sessionData.bigQuestStatusGame[this.isPlayer - 1] = "QuestWaitForNextGame";
			}
		}
		else if (this.gc.sessionData.bigQuestStatusGame[this.isPlayer - 1] != "QuestCompleted" && this.gc.sessionDataBig.curLevel == 1)
		{
			this.gc.sessionData.bigQuestStatusGame[this.isPlayer - 1] = "QuestInProgress";
			this.gc.sessionData.bigQuestCountGame[this.isPlayer - 1] = 0;
		}
		yield break;
	}

	public void GetPing()
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < NetworkServer.connections.Count; i++)
			{
				NetworkConnection networkConnection = NetworkServer.connections[i];
				if (networkConnection != null)
				{
					byte b;
					this.clientPing = NetworkTransport.GetCurrentRtt(NetworkServer.serverHostId, networkConnection.connectionId, out b);
				}
			}
			return;
		}
		this.clientPing = this.gc.networkManagerUWP.client.GetRTT();
	}

	private IEnumerator WaitToRetrieveTraits()
	{
		while (this.gc.playerAgent == null)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer && !this.localPlayer)
		{
			this.gc.playerAgent.objectMult.CallCmdRetrieveTraits(this.objectNetID);
		}
		yield break;
	}

	public void SetupAgentStats(string transformationType)
	{
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.agentID);
		}
		if (this.isDummy)
		{
			this.oma.superSpecialAbility = false;
		}
		if ((this.isPlayer != 0 || this.isDummy) && (!this.gc.challenges.Contains("NewCharacterEveryLevel") || !this.gc.multiplayerMode) && this.gc.challenges.Contains("SuperSpecialCharacters") && ((this.gc.unlocks.isBigQuestCompleted(this.agentName) && (this.localPlayer || this.isDummy)) || (this.canHaveSuperSpecialAbility && !this.possessing)))
		{
			this.oma.superSpecialAbility = true;
			if (!this.gc.serverPlayer)
			{
				this.objectMult.CallCmdSetSuperSpecial(true);
			}
		}
		if (this.oma.superSpecialAbility && !this.possessing)
		{
			if (this.agentName == "Cop")
			{
				this.agentName = "Cop2";
			}
			else if (this.agentName == "Guard")
			{
				this.agentName = "Guard2";
			}
			else if (this.agentName == "Hobo")
			{
				this.agentName = "UpperCruster";
			}
		}
		if (this.agentName == "Hologram")
		{
			this.hologram = true;
		}
		this.mechFilled = false;
		this.mechEmpty = false;
		if (this.gc.streamingWorld && this.isPlayer != 0)
		{
			this.streamingChunkObjectID = 100000000 + this.isPlayer;
		}
		if (!this.agentHitboxScript.didSetup && (!this.invisible || !this.gc.serverPlayer))
		{
			this.agentHitboxScript.Start2();
		}
		if (!this.inventory.createdInventory)
		{
			this.inventory.CreateInventory();
		}
		if (this.specialInvDatabase != null && !this.specialInvDatabase.createdInventory)
		{
			this.specialInvDatabase.CreateInventory();
		}
		this.setupStats = true;
		if (this.agentName != "Custom")
		{
			this.agentRealName = this.gc.nameDB.GetName(this.agentName, "Agent");
		}
		if (this.objectMult.firstCharacter == "" || this.objectMult.firstCharacter == null)
		{
			if (this.agentName == "Custom")
			{
				this.objectMult.firstCharacter = this.agentRealName;
			}
			else
			{
				this.objectMult.firstCharacter = this.agentName;
			}
		}
		if (this.isPlayer > 0 && this.gc.debugMode && !this.possessing)
		{
			base.StartCoroutine(this.TestStatusEffect());
		}
		transformationType == "Possessing";
		if (!this.transforming && !this.possessing && !this.wasPossessing)
		{
			this.cantShowHealthBar = 1f;
		}
		this.agentHitboxScript.GetColorFromString("White", "Eyes");
		bool flag = false;
		if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
		{
			if (this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Count == 0)
			{
				foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
				{
					if (this.gc.sessionDataBig.dailyRun)
					{
						if (unlock.unlockType == "Agent" && unlock.unlockName != "Cop2" && unlock.unlockName != "Guard2" && unlock.unlockName != "UpperCruster" && unlock.unlockName != "Bouncer" && unlock.unlockName != "Courier" && unlock.unlockName != "Alien" && unlock.unlockName != "Guard" && unlock.unlockName != "Demolitionist" && unlock.unlockName != "MechPilot")
						{
							this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Add(unlock.unlockName);
						}
					}
					else if (unlock.unlockType == "Agent" && unlock.unlocked && unlock.unlockName != "Cop2" && unlock.unlockName != "Guard2" && unlock.unlockName != "UpperCruster")
					{
						this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Add(unlock.unlockName);
					}
				}
			}
			if (!this.gc.sessionData.gotData)
			{
				this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Remove(this.agentName);
			}
		}
		if (((this.isPlayer > 0 && this.localPlayer) || (this.gc.serverPlayer && this.npcFromPreviousLevel > 0) || this.gc.sessionData.filled[this.playerColor]) && (this.gc.sessionData.gotData || (this.gc.clientRestoringCharacter && this == this.gc.playerAgent)) && !this.transforming && !this.possessing && !this.wasPossessing)
		{
			flag = true;
			if (this.gc.fourPlayerMode && this.isPlayer > 0)
			{
				flag = false;
			}
			if ((this.isPlayer > 0 || this.playerColor != 0) && this.gc.challenges.Contains("NewCharacterEveryLevel"))
			{
				if (!this.gc.multiplayerMode || this.gc.saveGame.loadingSavedGame)
				{
					List<string> list = new List<string>();
					foreach (Unlock unlock2 in this.gc.sessionDataBig.unlocks)
					{
						if (this.gc.sessionDataBig.dailyRun)
						{
							if (unlock2.unlockType == "Agent" && this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Contains(unlock2.unlockName))
							{
								list.Add(unlock2.unlockName);
							}
						}
						else if (unlock2.unlockType == "Agent" && unlock2.unlocked && this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Contains(unlock2.unlockName))
						{
							list.Add(unlock2.unlockName);
						}
					}
					this.agentName = list[global::UnityEngine.Random.Range(0, list.Count)];
					if (this.gc.challenges.Contains("SuperSpecialCharacters") && ((this.gc.unlocks.isBigQuestCompleted(this.agentName) && (this.localPlayer || this.isDummy)) || (this.canHaveSuperSpecialAbility && !this.possessing)))
					{
						this.oma.superSpecialAbility = true;
						if (!this.gc.serverPlayer)
						{
							this.objectMult.CallCmdSetSuperSpecial(true);
						}
					}
					if (this.oma.superSpecialAbility && !this.possessing)
					{
						if (this.agentName == "Cop")
						{
							this.agentName = "Cop2";
						}
						else if (this.agentName == "Guard")
						{
							this.agentName = "Guard2";
						}
						else if (this.agentName == "Hobo")
						{
							this.agentName = "UpperCruster";
						}
					}
					this.agentRealName = this.gc.nameDB.GetName(this.agentName, "Agent");
					if (!this.gc.fourPlayerMode || !this.gc.sessionDataBig.threePlayer || this.isPlayer != 4)
					{
						this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Remove(this.agentName);
					}
				}
				flag = false;
			}
		}
		if (!flag)
		{
			if ((this.gc.challenges.Contains("Sandbox") || this.gc.oneTimeVersion) && this.isPlayer != 0 && !this.inventory.HasItem("ItemTeleporter") && !this.gc.sessionData.gotData)
			{
				this.inventory.AddItemPlayerStart("ItemTeleporter", 0);
			}
			if (this.gc.challenges.Contains("RocketLaunchers") && this.isPlayer != 0 && this.agentName != "Robot" && !this.inventory.HasItem("RocketLauncher") && !this.gc.sessionData.gotData)
			{
				this.inventory.AddItemPlayerStart("RocketLauncher", 0);
			}
		}
		if (this.gc.challenges.Contains("FullHealth"))
		{
			this.normalEndurance = true;
		}
		else if (this.gc.challenges.Contains("HalfHealth") && (this.isPlayer == 0 || this.possessing))
		{
			this.halfEndurance = true;
			this.normalEndurance = false;
		}
		else
		{
			this.halfEndurance = false;
			this.normalEndurance = false;
		}
		this.firefighter = false;
		this.inventory.startingHeadPiece = "";
		if (!flag)
		{
			if (this.agentName == "Custom")
			{
				this.agentRealName = this.customCharacterData.characterName;
				this.SetStrength(this.customCharacterData.strength);
				this.SetEndurance(this.customCharacterData.endurance);
				this.SetAccuracy(this.customCharacterData.accuracy);
				this.SetSpeed(this.customCharacterData.speed);
				if (this.customCharacterData.specialAbility != "" && this.customCharacterData.specialAbility != null && (!(this.customCharacterData.specialAbility == "LaserGun") || !this.gc.challenges.Contains("NoGuns")))
				{
					this.statusEffects.GiveSpecialAbility(this.customCharacterData.specialAbility);
				}
				if (this.customCharacterData.bigQuest != "" && this.customCharacterData.bigQuest != null && !this.possessing && !this.wasPossessing)
				{
					this.bigQuest = this.customCharacterData.bigQuest;
				}
				if (!this.transforming && !this.wasTransforming)
				{
					foreach (string text in this.customCharacterData.traits)
					{
						this.statusEffects.AddTrait(text);
					}
				}
				if (this.statusEffects.hasSpecialAbility("Possess") && (!this.shapeShifter || this.isDummy))
				{
					this.inventory.AddItemPlayerStart("Depossessor", 0);
					this.shapeShifter = true;
				}
				if (this.statusEffects.hasSpecialAbility("MechTransform") && ((!this.mechEmpty && !this.mechFilled) || this.isDummy))
				{
					this.inventory.AddItemPlayerStart("MechTransformItem", 0);
				}
				if (this.bigQuest == "Scientist" && !this.wasPossessing && !this.wasTransforming)
				{
					this.inventory.AddItemPlayerStart("ResearchGun", 0);
				}
				else if (this.bigQuest == "Courier" && !this.wasPossessing && !this.wasTransforming)
				{
					this.inventory.AddItemPlayerStart("DeliveryApp", 0);
				}
				if (this.statusEffects.hasTrait("Bodyguard") && !this.wasPossessing && !this.wasTransforming)
				{
					this.inventory.AddItemPlayerStart("BodyguardTether", 0);
					this.inventory.AddItemPlayerStart("BloodTransfusionKit", 0);
				}
				if ((this.statusEffects.hasTrait("Shakedowner") || this.statusEffects.hasTrait("Shakedowner2")) && !this.isDummy && !this.possessing && !this.wasPossessing && this.isPlayer != 0 && !this.gc.challenges.Contains("NewCharacterEveryLevel"))
				{
					this.statusEffects.AddStatusEffect("Revenue", false, true);
				}
				foreach (string text2 in this.customCharacterData.items)
				{
					this.inventory.AddItemPlayerStart(text2, -1);
					if (text2 == "SlaveHelmetRemote" && this.isPlayer != 0 && !this.possessing)
					{
						InvItem invItem = this.inventory.FindItem("SlaveHelmetRemote");
						if (invItem != null)
						{
							invItem.invItemCount = 3;
						}
					}
					if (text2 == "BombMaker" && (this.isPlayer != 0 || this.isDummy) && !this.possessing)
					{
						if (!this.inventory.HasItem("BombTrigger"))
						{
							this.inventory.AddItemPlayerStart("BombTrigger", 0);
						}
						this.inventory.AddItemPlayerStart("RemoteBomb", 0);
					}
				}
				this.agentHitboxScript.GetColorFromString(this.customCharacterData.bodyColorName, "Body");
				this.agentHitboxScript.GetColorFromString(this.customCharacterData.legsColorName, "Legs");
				this.agentHitboxScript.GetColorFromString(this.customCharacterData.eyesColorName, "Eyes");
				this.inventory.startingHeadPiece = this.customCharacterData.startingHeadPiece;
				this.agentHitboxScript.hairType = this.customCharacterData.hairType;
				this.agentHitboxScript.hairColorName = this.customCharacterData.hairColorName;
				this.agentHitboxScript.GetColorFromString(this.customCharacterData.hairColorName, "Hair");
				this.agentHitboxScript.skinColorName = this.customCharacterData.skinColorName;
				this.agentHitboxScript.GetColorFromString(this.customCharacterData.skinColorName, "Skin");
				this.agentHitboxScript.facialHairType = this.customCharacterData.facialHair;
				this.agentHitboxScript.facialHairColorName = this.agentHitboxScript.hairColorName;
				this.agentHitboxScript.facialHairColor = this.agentHitboxScript.hairColor;
				if (this.agentHitboxScript.hairType != "")
				{
					this.oma.hairType = this.oma.convertHairTypeToInt(this.agentHitboxScript.hairType);
				}
				if (this.agentHitboxScript.facialHairType != "" && this.agentHitboxScript.facialHairType != "None")
				{
					this.agentHitboxScript.facialHair.gameObject.SetActive(true);
					this.agentHitboxScript.facialHairWB.gameObject.SetActive(true);
					this.oma.facialHairType = this.oma.convertFacialHairTypeToInt(this.agentHitboxScript.facialHairType);
				}
				if (!this.gc.serverPlayer && this.localPlayer)
				{
					this.oma.skinColor = this.oma.convertColorToInt("X");
				}
				this.agentHitboxScript.SetUsesNewHead();
				this.agentHitboxScript.SetCantShowHairUnderHeadPiece();
			}
			else if (this.agentName == "Alien")
			{
				this.SetStrength(0);
				this.SetEndurance(2);
				this.SetAccuracy(0);
				this.SetSpeed(2);
				if (this.gc.dcContentReady)
				{
					this.statusEffects.GiveSpecialAbility("MindControl");
				}
				this.statusEffects.AddTrait("AttacksOneDamage");
				this.statusEffects.AddTrait("CantSpeakEnglish");
				this.statusEffects.AddTrait("HardToShoot");
				this.statusEffects.AddTrait("FireproofSkin");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.AddDesire("Money");
				this.usesNewHead = true;
				this.preventsMindControl = true;
				this.cantChallengeToFight = true;
				this.beast = true;
				this.cantCannibalize = true;
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.agentCategories.Clear();
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Movement");
			}
			else if (this.agentName == "Assassin")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(1);
				this.SetSpeed(3);
				this.statusEffects.GiveSpecialAbility("InvisibleLimitedItem");
				this.statusEffects.AddTrait("Backstabber");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.inventory.AddItemPlayerStart("Sword", 0);
				this.inventory.AddItemPlayerStart("Shuriken", 10);
				this.inventory.AddItemPlayerStart("HearingBlocker", 0);
				this.inventory.AddItemPlayerStart("QuickEscapeTeleporter", 0);
				this.cantChallengeToFight = true;
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.agentCategories.Clear();
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Movement");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Athlete")
			{
				this.SetStrength(3);
				this.SetEndurance(3);
				this.SetAccuracy(0);
				this.SetSpeed(2);
				this.statusEffects.GiveSpecialAbility("Charge");
				this.statusEffects.AddTrait("DestructionXP");
				this.statusEffects.AddTrait("NoTechSkill");
				this.statusEffects.AddTrait("BadTrader");
				this.statusEffects.AddTrait("Loud");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.AddDesire("Food");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("BaseballBat", 0);
				this.inventory.AddItemPlayerStart("Steroids", 0);
				this.canChallengeToFight = true;
				this.agentHitboxScript.legsColor = new Color32(135, 135, 135, byte.MaxValue);
				this.agentCategories.Clear();
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Movement");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Bartender")
			{
				this.SetStrength(1);
				this.SetEndurance(2);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("ServeDrinks");
				this.statusEffects.AddTrait("Likeable");
				this.statusEffects.AddTrait("MoreFollowers");
				this.statusEffects.AddTrait("IdentifyScience");
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 1;
				this.modVigilant = 2;
				this.AddDesire("Alcohol");
				this.AddDesire("Sex");
				this.inventory.AddItemPlayerStart("DrinkMixer", 0);
				this.inventory.AddItemPlayerStart("Whiskey", 0);
				this.inventory.AddItemPlayerStart("Beer", 0);
				this.inventory.AddItemPlayerStart("Hypnotizer2", 3);
				this.inventory.AddItemPlayerStart("Haterator", 3);
				this.inventory.AddItemPlayerStart("Cigarettes", 3);
				base.SetupSpecialInvDatabase();
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Trade");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Bouncer")
			{
				this.SetStrength(2);
				if (this.gc.levelType == "Tutorial")
				{
					this.SetEndurance(5);
				}
				else
				{
					this.SetEndurance(3);
				}
				this.SetAccuracy(2);
				this.SetSpeed(1);
				if (this.gc.dcContentReady)
				{
					this.statusEffects.GiveSpecialAbility("Stomp");
				}
				if ((this.isPlayer != 0 && !this.possessing && this.gc.levelType != "HomeBase") || this.isDummy)
				{
					this.statusEffects.AddTrait("Bodyguard");
				}
				if (this.isPlayer != 0 || this.isDummy)
				{
					this.statusEffects.AddTrait("DontHitAligned");
				}
				this.statusEffects.AddTrait("KnockbackLess");
				this.statusEffects.AddTrait("ScareEnemiesEasier");
				this.statusEffects.AddTrait("ChanceToSlowEnemies");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.dontLeavePost = true;
				this.AddJob("Bribe", 5);
				this.AddDesire("Weapons");
				this.inventory.AddItemPlayerStart("BodyguardTether", 0);
				this.inventory.AddItemPlayerStart("BloodTransfusionKit", 0);
				this.inventory.AddItemPlayerStart("MiniFridge", 0);
				this.inventory.AddItemPlayerStart("BaseballBat", 0);
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("Guard");
				}
				this.canChallengeToFight = true;
				this.agentHitboxScript.legsColor = this.legsColorPurple;
				this.agentCategories.Clear();
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Guns");
			}
			else if (this.agentName == "Businessman")
			{
				this.SetStrength(2);
				this.SetEndurance(1);
				this.SetAccuracy(2);
				this.SetSpeed(2);
				if ((this.gc.levelType != "HomeBase" || this.isDummy) && (this.isPlayer != 0 || this.isDummy))
				{
					this.statusEffects.AddTrait("Addict");
				}
				this.statusEffects.AddTrait("IdentifyScience");
				this.statusEffects.AddTrait("StatusEffectsLonger");
				this.statusEffects.AddTrait("CanBorrowMoney");
				this.statusEffects.AddTrait("GoodTrader");
				this.modMeleeSkill = 0;
				this.modGunSkill = 1;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddDesire("Sex");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Money", 300);
				this.inventory.AddItemPlayerStart("Cocaine", 0);
				this.inventory.AddItemPlayerStart("CigaretteLighter", 0);
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Trade");
				this.agentCategories.Add("Guns");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "ButlerBot")
			{
				this.SetStrength(0);
				this.SetEndurance(90);
				this.SetAccuracy(0);
				this.SetSpeed(3);
				this.statusEffects.AddTrait("KnockbackLess");
				this.statusEffects.AddTrait("Electronic");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.moneyTier = 0;
				this.butlerBot = true;
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("RobotClean");
				}
				this.AddDesire("Supplies");
				this.AddDesire("Technology");
				this.agentHitboxScript.legsColor = new Color32(64, 87, 111, byte.MaxValue);
				this.inhuman = true;
				this.usesNewHead = true;
				this.dontChangeRelationships = true;
				this.cantChallengeToFight = true;
			}
			else if (this.agentName == "Cannibal")
			{
				this.SetStrength(2);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(1);
				this.statusEffects.GiveSpecialAbility("Cannibalize");
				this.statusEffects.AddTrait("CannibalizeRestoresHealth");
				this.statusEffects.AddTrait("Suspicious");
				this.statusEffects.AddTrait("NoFollowers");
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 2;
				this.modVigilant = 2;
				this.inventory.AddItemPlayerStart("Axe", 0);
				this.inventory.AddItemPlayerStart("BearTrap", 5);
				this.cantChallengeToFight = true;
				if (!this.warZoneAgent && this.gc.levelType != "HomeBase")
				{
					this.losCheckAtIntervals = true;
				}
				this.agentCategories.Clear();
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Movement");
				this.setInitialCategories = true;
				this.agentHitboxScript.legsColor = this.legsColorBlue;
			}
			else if (this.agentName == "Clerk")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				this.modMeleeSkill = 0;
				this.modGunSkill = 1;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Pistol", 0);
				this.inventory.AddItemPlayerStart("Beer", 0);
				this.inventory.AddItemPlayerStart("HamSandwich", 0);
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				if (base.startingChunkRealDescription == "MovieTheater")
				{
					base.SetupSpecialInvDatabase();
				}
			}
			else if (this.agentName == "Comedian")
			{
				this.SetStrength(1);
				this.SetEndurance(0);
				this.SetAccuracy(1);
				this.SetSpeed(1);
				this.statusEffects.GiveSpecialAbility("Joke");
				this.statusEffects.AddTrait("KnockbackMore");
				this.statusEffects.AddTrait("MoreFollowers");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.inventory.AddItemPlayerStart("Cocaine", 0);
				this.inventory.AddItemPlayerStart("BaconCheeseburger", 0);
				this.inventory.AddItemPlayerStart("Whiskey", 0);
				this.inventory.AddItemPlayerStart("Cigarettes", 0);
				this.agentHitboxScript.legsColor = this.legsColorBlue;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Stealth");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Cop")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				if (this.isPlayer != 0 || this.isDummy)
				{
					this.statusEffects.GiveSpecialAbility("Handcuffs");
				}
				this.enforcer = true;
				this.statusEffects.AddTrait("TheLaw");
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.modLeashes = 1;
				this.AddJob("IgnoreCrimes", 5);
				this.AddDesire("Weapons");
				this.AddDesire("Supplies");
				this.inventory.AddItemPlayerStart("PoliceBaton", 0);
				this.inventory.AddItemPlayerStart("Pistol", 0);
				this.inventory.AddItemPlayerStart("GrenadeDizzy", 0);
				this.inventory.startingHeadPiece = "CopHat";
				this.canChallengeToFight = true;
				if ((this.defaultGoal == "" || this.defaultGoal == "None") && this.ownerID == 0)
				{
					this.SetDefaultGoal("Wander");
				}
				if (this.gc.chineseVersion)
				{
					this.agentHitboxScript.legsColor = new Color32(97, 18, 105, byte.MaxValue);
				}
				else
				{
					this.agentHitboxScript.legsColor = this.legsColorDarkBlue;
				}
				this.agentCategories.Clear();
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Cop2")
			{
				if (!this.transforming)
				{
					this.SetStrength(2);
					this.SetEndurance(3);
					this.SetAccuracy(3);
					this.SetSpeed(2);
					if (this.isPlayer != 0 || this.isDummy)
					{
						this.statusEffects.GiveSpecialAbility("Handcuffs");
					}
					this.enforcer = true;
					this.statusEffects.AddTrait("TheLaw");
					this.modMeleeSkill = 2;
					this.modGunSkill = 2;
					this.modToughness = 1;
					this.modVigilant = 3;
				}
				this.AddJob("IgnoreCrimes", 5);
				this.AddDesire("Weapons");
				this.AddDesire("Supplies");
				if (!this.transforming)
				{
					this.inventory.AddItemPlayerStart("PoliceBaton", 0);
					this.inventory.AddItemPlayerStart("Pistol", 0);
					this.inventory.AddItemPlayerStart("GrenadeDizzy", 0);
				}
				this.inventory.startingHeadPiece = "Cop2Hat";
				this.canChallengeToFight = true;
				if (this.gc.chineseVersion)
				{
					this.agentHitboxScript.legsColor = new Color32(97, 18, 105, byte.MaxValue);
				}
				else
				{
					this.agentHitboxScript.legsColor = this.legsColorDarkBlue;
				}
				this.agentCategories.Clear();
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "CopBot")
			{
				this.SetStrength(2);
				this.SetEndurance(0);
				this.SetAccuracy(3);
				this.SetSpeed(0);
				this.enforcer = true;
				this.statusEffects.AddTrait("TheLaw");
				this.statusEffects.AddTrait("Electronic");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.moneyTier = 0;
				this.copBot = true;
				base.hackable = true;
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("Wander");
				}
				this.AddDesire("Supplies");
				this.AddDesire("Technology");
				this.agentHitboxScript.legsColor = new Color32(64, 87, 111, byte.MaxValue);
				this.inhuman = true;
				this.usesNewHead = true;
				this.wontFlee = true;
				this.cantChallengeToFight = true;
				this.ambientAudio = "CopBotCam";
			}
			else if (this.agentName == "Courier")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(0);
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.statusEffects.AddTrait("RollerSkates");
				this.statusEffects.AddTrait("DontTriggerFloorHazards");
				this.inventory.AddItemPlayerStart("DeliveryApp", 0);
				this.inventory.AddItemPlayerStart("WalkieTalkie", 0);
				this.inventory.AddItemPlayerStart("QuickEscapeTeleporter", 0);
				this.agentHitboxScript.legsColor = this.legsColorLightBrown;
				this.agentCategories.Clear();
				this.agentCategories.Add("Movement");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Stealth");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Demolitionist")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("ExplosionsDontDamageCauser");
				this.statusEffects.AddTrait("DestructionXP");
				this.statusEffects.AddTrait("TechExpert");
				this.inventory.AddItemPlayerStart("BombMaker", 0);
				this.inventory.AddItemPlayerStart("BombTrigger", 0);
				this.inventory.AddItemPlayerStart("RemoteBomb", 0);
				this.inventory.AddItemPlayerStart("LandMine", 3);
				this.inventory.AddItemPlayerStart("DoorDetonator", 3);
				this.inventory.AddItemPlayerStart("ExplosiveStimulator", 0);
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.agentHitboxScript.legsColor = this.legsColorLightBrown;
				this.agentCategories.Clear();
				this.agentCategories.Add("Trade");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Guns");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Doctor")
			{
				this.SetStrength(0);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(1);
				this.statusEffects.GiveSpecialAbility("ChloroformHankie");
				this.statusEffects.AddTrait("CantUseWeapons");
				this.statusEffects.AddTrait("MedicalProfessional");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddJob("Heal", 5);
				this.AddDesire("Supplies");
				this.AddDesire("Technology");
				this.inventory.AddItemPlayerStart("TranquilizerGun", 0);
				this.inventory.AddItemPlayerStart("FirstAidKit", 0);
				this.inventory.AddItemPlayerStart("HearingBlocker", 3);
				this.inventory.startingHeadPiece = "DoctorHeadLamp";
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.agentCategories.Clear();
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Social");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "DrugDealer")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(3);
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.statusEffects.AddTrait("IdentifyScience");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Cocaine", 0);
				this.inventory.AddItemPlayerStart("Steroids", 0);
				this.inventory.AddItemPlayerStart("Syringe", 0);
				this.inventory.AddItemPlayerStart("Syringe", 0);
				this.inventory.AddItemPlayerStart("Syringe", 0);
				base.SetupSpecialInvDatabase();
				this.agentHitboxScript.legsColor = this.legsColorBlue;
				this.combat.canTakeDrugs = true;
				this.oma.mustBeGuilty = true;
			}
			else if (this.agentName == "Firefighter")
			{
				this.SetStrength(1);
				this.SetEndurance(2);
				this.SetAccuracy(1);
				this.SetSpeed(2);
				this.statusEffects.AddTrait("FightsFires");
				this.statusEffects.AddTrait("FireproofSkin");
				this.statusEffects.AddTrait("FireExtinguishXP");
				this.statusEffects.AddTrait("MoreFollowers");
				this.statusEffects.GiveSpecialAbility("WaterCannon");
				this.modMeleeSkill = 1;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.AddDesire("Supplies");
				this.inventory.startingHeadPiece = "FireHelmet";
				this.inventory.AddItemPlayerStart("FireExtinguisher", 0);
				this.inventory.AddItemPlayerStart("Flamethrower", 0);
				this.inventory.AddItemPlayerStart("OilContainer", 0);
				this.inventory.AddItemPlayerStart("CigaretteLighter", 0);
				this.inventory.AddItemPlayerStart("MolotovCocktail", 0);
				this.agentCategories.Clear();
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Movement");
				this.agentCategories.Add("Social");
				this.firefighter = true;
				this.canChallengeToFight = true;
				this.agentHitboxScript.legsColor = this.legsColorRed;
			}
			else if (this.agentName == "Gangbanger")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("HatesBlahds");
				this.statusEffects.AddTrait("MoreFollowers");
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.AddJob("Recruit", 5);
				this.AddDesire("Weapons");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Knife", 0);
				this.inventory.AddItemPlayerStart("Pistol", 0);
				this.inventory.AddItemPlayerStart("FriendPhone", 2);
				this.inventory.AddItemPlayerStart("Boombox", 0);
				this.inventory.startingHeadPiece = "HatBlue";
				this.canChallengeToFight = true;
				this.agentHitboxScript.legsColor = this.legsColorBlue;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "GangbangerB")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("HatesCrepes");
				this.statusEffects.AddTrait("MoreFollowers");
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.AddJob("Recruit", 5);
				this.AddDesire("Weapons");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Knife", 0);
				this.inventory.AddItemPlayerStart("Pistol", 0);
				this.inventory.AddItemPlayerStart("FriendPhone", 2);
				this.inventory.AddItemPlayerStart("Boombox", 0);
				this.inventory.startingHeadPiece = "HatRed";
				this.canChallengeToFight = true;
				this.agentHitboxScript.legsColor = this.legsColorRed;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Ghost")
			{
				this.SetStrength(2);
				this.SetEndurance(3);
				this.SetAccuracy(0);
				this.SetSpeed(0);
				this.statusEffects.AddTrait("MoreFollowers");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.moneyTier = 13;
				this.AddDesire("Weird");
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("Wander");
				}
				this.ghost = true;
				this.objectSprite.agentColorDirty = true;
				this.cantChallengeToFight = true;
				this.agentItemColliderTr.gameObject.SetActive(false);
			}
			else if (this.agentName == "Gorilla")
			{
				this.SetStrength(3);
				this.SetEndurance(3);
				this.SetAccuracy(0);
				this.SetSpeed(3);
				this.statusEffects.GiveSpecialAbility("Lunge");
				this.statusEffects.AddTrait("CantSpeakEnglish");
				this.statusEffects.AddTrait("Unlikeable");
				this.statusEffects.AddTrait("CantUseGuns");
				this.statusEffects.AddTrait("MoreFollowers");
				this.statusEffects.AddTrait("KnockbackLess");
				this.statusEffects.AddTrait("HatesScientist");
				this.statusEffects.AddTrait("BananaLover");
				if (this.oma.superSpecialAbility)
				{
					this.statusEffects.AddTrait("FollowersExtraHealth");
				}
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 2;
				this.modVigilant = 0;
				this.AddJob("Recruit", 5);
				this.AddDesire("Money");
				this.inventory.AddItemPlayerStart("Banana", 2);
				if (base.startingChunkRealDescription == "Mall")
				{
					base.SetupSpecialInvDatabase();
				}
				this.cantChallengeToFight = true;
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
				this.usesNewHead = true;
				this.beast = true;
				this.cantCannibalize = true;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Guard")
			{
				this.SetStrength(2);
				this.SetEndurance(1);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				if (this.gc.dcContentReady)
				{
					this.statusEffects.AddTrait("OwnersNotHostile");
					if (this.isPlayer != 0 || this.isDummy)
					{
						this.statusEffects.AddTrait("DontHitAligned");
					}
					if (this.oma.superSpecialAbility)
					{
						this.hardToSeeFromDistance = 2.5f;
					}
				}
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 2;
				this.AddJob("Bribe", 5);
				this.AddDesire("Weapons");
				this.inventory.AddItemPlayerStart("Pistol", 0);
				this.inventory.AddItemPlayerStart("Knife", 0);
				this.inventory.AddItemPlayerStart("KillProfiterAmmo", 1);
				this.inventory.startingHeadPiece = "Sunglasses";
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("Guard");
				}
				this.canChallengeToFight = true;
				this.agentCategories.Clear();
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
			}
			else if (this.agentName == "Guard2")
			{
				this.SetStrength(2);
				this.SetEndurance(2);
				this.SetAccuracy(3);
				this.SetSpeed(2);
				if (this.gc.dcContentReady)
				{
					this.statusEffects.AddTrait("OwnersNotHostile");
					if (this.isPlayer != 0 || this.isDummy)
					{
						this.statusEffects.AddTrait("DontHitAligned");
					}
					if (this.oma.superSpecialAbility)
					{
						this.hardToSeeFromDistance = 2.5f;
					}
				}
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 2;
				this.AddJob("Bribe", 5);
				this.AddDesire("Weapons");
				this.inventory.AddItemPlayerStart("Pistol", 0);
				this.inventory.AddItemPlayerStart("Knife", 0);
				this.inventory.AddItemPlayerStart("KillProfiterAmmo", 1);
				this.inventory.startingHeadPiece = "Sunglasses";
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("Guard");
				}
				this.canChallengeToFight = true;
				this.agentCategories.Clear();
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
			}
			else if (this.agentName == "Hacker")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(1);
				this.SetSpeed(2);
				this.statusEffects.GiveSpecialAbility("Laptop");
				this.statusEffects.AddTrait("TechExpert");
				this.statusEffects.AddTrait("KnockbackMore");
				this.modMeleeSkill = 0;
				this.modGunSkill = 1;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddJob("Hack", 5);
				this.inventory.AddItemPlayerStart("Translator", 0);
				this.inventory.AddItemPlayerStart("QuickEscapeTeleporter", 0);
				this.inventory.AddItemPlayerStart("HologramItem", 3);
				if (this.gc.version == "Alpha E3")
				{
					this.inventory.AddItemPlayerStart("BaseballBat", 0);
					this.inventory.AddItemPlayerStart("Pistol", 0);
				}
				if (this.gc.oneTimeVersion)
				{
					this.inventory.AddItemPlayerStart("MolotovCocktail", 5);
					this.inventory.AddItemPlayerStart("RagePoison", 2);
					this.inventory.AddItemPlayerStart("FriendPhone", 5);
				}
				this.inventory.startingHeadPiece = "HackerGlasses";
				this.agentHitboxScript.legsColor = this.legsColorBlue;
				this.agentCategories.Clear();
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Movement");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Hobo")
			{
				if (this.gc.levelType == "Tutorial")
				{
					this.SetStrength(0);
					this.SetEndurance(0);
					this.SetAccuracy(0);
					this.SetSpeed(0);
					this.modMeleeSkill = 0;
					this.modGunSkill = 0;
					this.modToughness = 0;
					this.modVigilant = 0;
					this.agentHitboxScript.legsColor = this.legsColorBrown;
				}
				else
				{
					this.SetStrength(0);
					this.SetEndurance(1);
					this.SetAccuracy(1);
					this.SetSpeed(1);
					this.statusEffects.AddTrait("MoreSkillPoints2");
					this.statusEffects.AddTrait("MoreTraitChoices");
					if (!this.possessing)
					{
						this.statusEffects.AddTrait("IncreaseStatEvery2Levels");
					}
					this.modMeleeSkill = 0;
					this.modGunSkill = 0;
					this.modToughness = 0;
					this.modVigilant = 0;
					this.AddJob("Ruckus", 5);
					this.AddDesire("Food");
					this.AddDesire("Drugs");
					this.AddDesire("Alcohol");
					this.inventory.AddItemPlayerStart("Whiskey", 0);
					this.agentHitboxScript.legsColor = this.legsColorBrown;
					if (this.gc.levelType != "HomeBase")
					{
						this.losCheckAtIntervals = true;
					}
				}
			}
			else if (this.agentName == "Hologram")
			{
				this.hologram = true;
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(0);
				this.SetSpeed(0);
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.preventsMindControl = true;
				this.preventStatusEffects = true;
				this.inhuman = true;
				this.cantChallengeToFight = true;
			}
			else if (this.agentName == "Mafia")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				if (!this.shapeShifter || this.isDummy)
				{
					this.statusEffects.AddTrait("Shakedowner");
					if (!this.gc.challenges.Contains("NewCharacterEveryLevel"))
					{
						this.statusEffects.AddTrait("MustPayCops");
					}
				}
				this.statusEffects.AddTrait("Mugger");
				this.statusEffects.AddTrait("MafiaAligned");
				this.statusEffects.AddTrait("MoreFollowers");
				if (!this.isDummy && !this.shapeShifter && this.isPlayer != 0 && !this.gc.challenges.Contains("NewCharacterEveryLevel"))
				{
					this.statusEffects.AddStatusEffect("Revenue", false, true);
				}
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.inventory.AddItemPlayerStart("BaseballBat", 0);
				this.inventory.AddItemPlayerStart("MiniFridge", 0);
				this.inventory.AddItemPlayerStart("FriendPhone", 2);
				this.inventory.startingHeadPiece = "Fedora";
				this.canChallengeToFight = true;
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Mayor")
			{
				this.SetStrength(0);
				this.SetEndurance(3);
				this.SetAccuracy(0);
				this.SetSpeed(2);
				this.statusEffects.AddTrait("UpperCrusty");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.mustFlee = true;
				this.moneyTier = 11;
				this.inventory.AddItemPlayerStart("Whiskey", 0);
				base.SetupSpecialInvDatabase();
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.inventory.startingHeadPiece = "MayorHat";
				this.isMayor = true;
			}
			else if (this.agentName == "MechPilot")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(0);
				this.SetSpeed(3);
				this.statusEffects.GiveSpecialAbility("MechTransform");
				if (!this.transforming)
				{
					this.statusEffects.AddTrait("BadTrader");
					this.statusEffects.AddTrait("KnockbackMore");
				}
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.canGoBetweenLevels = true;
				this.AddJob("Recruit", 5);
				this.AddDesire("Money");
				this.inventory.AddItemPlayerStart("OilContainer", 0);
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
				this.usesNewHead = false;
				this.agentCategories.Clear();
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Trade");
				this.setInitialCategories = true;
				this.inventory.AddItemPlayerStart("MechTransformItem", 0);
			}
			else if (this.agentName == "MechFilled")
			{
				this.mechFilled = true;
				this.SetStrength(4);
				this.SetEndurance(4);
				this.SetAccuracy(4);
				this.SetSpeed(0);
				if (!this.gc.challenges.Contains("NoGuns"))
				{
					this.statusEffects.GiveSpecialAbility("LaserGun");
				}
				this.statusEffects.AddTrait("OilRestoresHealth");
				this.statusEffects.AddTrait("BigCollider");
				this.statusEffects.AddTrait("MechHateTrait");
				this.statusEffects.AddTrait("CopsDontCare");
				this.statusEffects.AddTrait("KnockbackLess");
				this.statusEffects.AddTrait("Loud");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 2;
				this.modVigilant = 0;
				this.preventsMindControl = true;
				this.agentHitboxScript.legsColor = AgentHitbox.skinMech;
				this.wontFlee = true;
				this.cantChallengeToFight = true;
				this.inventory.mechWeapon = new InvItem();
				this.inventory.mechWeapon.SetupDetails(false);
				this.inventory.mechWeapon.invItemCount = this.inventory.mechWeapon.initCount;
				this.inventory.DontPlayPickupSounds(true);
				this.inventory.AddItem(this.inventory.mechWeapon);
				this.inventory.DontPlayPickupSounds(false);
			}
			else if (this.agentName == "MechEmpty")
			{
				this.mechEmpty = true;
				this.SetStrength(4);
				this.SetEndurance(4);
				this.SetAccuracy(0);
				this.SetSpeed(0);
				if (!this.gc.challenges.Contains("NoGuns"))
				{
					this.statusEffects.GiveSpecialAbility("LaserGun");
				}
				this.statusEffects.AddTrait("OilRestoresHealth");
				this.statusEffects.AddTrait("BigCollider");
				this.statusEffects.AddTrait("CopsDontCare");
				this.statusEffects.AddTrait("KnockbackLess");
				this.statusEffects.AddTrait("Loud");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 2;
				this.modVigilant = 0;
				this.preventsMindControl = true;
				this.preventStatusEffects = true;
				this.agentHitboxScript.legsColor = AgentHitbox.skinMech;
				this.usesNewHead = true;
				this.cantChallengeToFight = true;
			}
			else if (this.agentName == "Musician")
			{
				this.SetStrength(0);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("MoreFollowers");
				this.modMeleeSkill = 0;
				this.modGunSkill = 1;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddJob("Ruckus", 5);
				this.AddDesire("Food");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.inventory.startingHeadPiece = "Headphones";
			}
			else if (this.agentName == "ObjectAgent")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(0);
				this.SetSpeed(0);
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.objectAgent = true;
				this.cantChallengeToFight = true;
			}
			else if (this.agentName == "OfficeDrone")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("MoreFollowers");
				this.modMeleeSkill = 0;
				this.modGunSkill = 1;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Pistol", 0);
				this.inventory.AddItemPlayerStart("Beer", 0);
				this.inventory.AddItemPlayerStart("HamSandwich", 0);
				this.agentHitboxScript.legsColor = this.legsColorGrey;
			}
			else if (this.agentName == "ResistanceLeader")
			{
				this.SetStrength(0);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(2);
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.dontLeavePost = true;
				this.agentHitboxScript.legsColor = new Color32(68, 0, 68, byte.MaxValue);
			}
			else if (this.agentName == "Robot")
			{
				this.SetStrength(3);
				this.SetEndurance(90);
				this.SetAccuracy(90);
				this.SetSpeed(90);
				this.statusEffects.AddTrait("KnockbackLess2");
				this.statusEffects.AddTrait("Electronic");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 3;
				this.modVigilant = 0;
				this.killerRobot = true;
				base.hackable = true;
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("RobotFollow");
				}
				this.AddDesire("Supplies");
				this.AddDesire("Technology");
				this.agentHitboxScript.legsColor = new Color32(22, 70, 83, byte.MaxValue);
				this.hasDangerMajorMinor = true;
				if (!this.dead)
				{
					this.extraLight = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.lightRobotPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 270f), this.tr);
				}
				this.inhuman = true;
				this.usesNewHead = true;
				this.dontStopForDanger = true;
				this.cantChallengeToFight = true;
				if (this.isPlayer == 0)
				{
					this.importantToClient = true;
				}
			}
			else if (this.agentName == "RobotPlayer")
			{
				this.SetStrength(2);
				this.SetEndurance(2);
				this.SetAccuracy(2);
				this.SetSpeed(2);
				this.statusEffects.GiveSpecialAbility("PowerSap");
				if ((this.gc.levelType != "HomeBase" || this.isDummy) && (this.isPlayer != 0 || this.isDummy))
				{
					this.statusEffects.AddTrait("Rechargeable");
				}
				this.statusEffects.AddTrait("Electronic");
				this.statusEffects.AddTrait("ExplosionsDontDamageCauser");
				this.statusEffects.AddTrait("ExplosionsBreakEverything");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.moneyTier = 0;
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("Wander");
				}
				this.AddDesire("Supplies");
				this.AddDesire("Technology");
				this.inventory.AddItemPlayerStart("RocketLauncher", 0);
				this.inventory.AddItemPlayerStart("Sledgehammer", 0);
				this.inventory.AddItemPlayerStart("Beer", 5);
				this.agentHitboxScript.legsColor = new Color32(100, 150, 150, byte.MaxValue);
				this.inhuman = true;
				this.usesNewHead = true;
				this.wontFlee = true;
				this.cantChallengeToFight = true;
				this.agentCategories.Clear();
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Scientist")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(1);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("TechExpert");
				this.statusEffects.AddTrait("IdentifyScience");
				this.statusEffects.AddTrait("HatesGorilla");
				this.statusEffects.AddTrait("KnockbackMore");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddDesire("Technology");
				this.AddDesire("Supplies");
				this.inventory.AddItemPlayerStart("ResearchGun", 0);
				this.inventory.AddItemPlayerStart("LeafBlower", 0);
				this.inventory.AddItemPlayerStart("ShrinkRay", 0);
				this.inventory.AddItemPlayerStart("FreezeRay", 0);
				this.inventory.AddItemPlayerStart("WaterPistol", 0);
				this.inventory.AddItemPlayerStart("GhostBlaster", 0);
				this.inventory.AddItemPlayerStart("Giantizer", 2);
				this.inventory.AddItemPlayerStart("RagePoison", 3);
				if (this.oma.superSpecialAbility)
				{
					this.inventory.AddItemPlayerStart("CritterUpper", 3);
					this.inventory.AddItemPlayerStart("CyanidePill", 3);
					this.inventory.AddItemPlayerStart("ElectroPill", 3);
					this.inventory.AddItemPlayerStart("Giantizer", 3);
					this.inventory.AddItemPlayerStart("RagePoison", 3);
					this.inventory.AddItemPlayerStart("KillerThrower", 3);
					this.inventory.AddItemPlayerStart("Shrinker", 3);
					this.inventory.AddItemPlayerStart("Steroids", 3);
				}
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.agentCategories.Clear();
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Stealth");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "ShapeShifter")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(0);
				this.SetSpeed(3);
				this.statusEffects.GiveSpecialAbility("Possess");
				if (!this.wasPossessing && !this.possessing)
				{
					this.statusEffects.AddTrait("Naked", true);
					this.statusEffects.AddTrait("Diminutive", true);
					this.statusEffects.AddTrait("NoFollowers");
				}
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.agentHitboxScript.SetShirtless(true);
				this.agentHitboxScript.SetPantsless(true);
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.agentHitboxScript.GetColorFromString("Red", "Eyes");
				this.cantChallengeToFight = true;
				if (!this.shapeShifter || this.isDummy)
				{
					this.inventory.AddItemPlayerStart("Depossessor", 0);
					this.shapeShifter = true;
				}
			}
			else if (this.agentName == "Shopkeeper")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(3);
				this.SetSpeed(1);
				this.statusEffects.AddTrait("ArtOfTheDeal");
				this.statusEffects.AddTrait("GoodTrader");
				if (this.gc.levelType != "Tutorial")
				{
					this.modMeleeSkill = 1;
					this.modGunSkill = 1;
					this.modToughness = 1;
					this.modVigilant = 1;
				}
				this.AddJob("Recruit", 5);
				this.AddDesire("Supplies");
				this.AddDesire("Technology");
				this.AddDesire("Weapons");
				this.inventory.AddItemPlayerStart("PortableSellOMatic", 0);
				this.inventory.AddItemPlayerStart("Shotgun", 0);
				this.inventory.AddItemPlayerStart("MiniFridge", 0);
				this.inventory.AddItemPlayerStart("FreeItemVoucher", 0);
				base.SetupSpecialInvDatabase();
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal(this.gc.Choose<string>("Guard", "CuriousObject", Array.Empty<string>()));
				}
				this.agentHitboxScript.legsColor = this.legsColorLightBrown;
				this.agentCategories.Clear();
				this.agentCategories.Add("Trade");
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Social");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Slave")
			{
				this.SetStrength(2);
				this.SetEndurance(0);
				this.SetAccuracy(1);
				this.SetSpeed(2);
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.canGoBetweenLevels = true;
				this.AddDesire("Food");
				this.inventory.startingHeadPiece = "SlaveHelmet";
				if (this.defaultGoal == "" || this.defaultGoal == "None")
				{
					this.SetDefaultGoal("Guard");
				}
				this.agentHitboxScript.legsColor = this.legsColorCyan;
			}
			else if (this.agentName == "Slavemaster")
			{
				this.SetStrength(1);
				this.SetEndurance(1);
				this.SetAccuracy(2);
				this.SetSpeed(1);
				this.statusEffects.GiveSpecialAbility("Enslave");
				if ((this.isPlayer != 0 || this.isDummy) && !this.possessing && !this.oma.superSpecialAbility)
				{
					this.statusEffects.AddTrait("RandomPeopleSecretHate");
				}
				this.statusEffects.AddTrait("MoreFollowers");
				this.statusEffects.AddTrait("OperateSlowly");
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 1;
				this.modVigilant = 1;
				this.AddJob("Purchase", 5);
				this.AddDesire("Weapons");
				this.inventory.AddItemPlayerStart("Taser", 0);
				this.inventory.AddItemPlayerStart("SlaveHelmetRemote", 0);
				this.inventory.AddItemPlayerStart("Axe", 0);
				this.canChallengeToFight = true;
				if (this.isPlayer != 0 && !this.possessing)
				{
					InvItem invItem2 = this.inventory.FindItem("SlaveHelmetRemote");
					if (invItem2 != null)
					{
						invItem2.invItemCount = 3;
					}
				}
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Guns");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Soldier")
			{
				this.SetStrength(2);
				this.SetEndurance(1);
				if (this.oma.superSpecialAbility)
				{
					this.SetAccuracy(4);
				}
				else
				{
					this.SetAccuracy(3);
				}
				this.SetSpeed(1);
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 2;
				this.modVigilant = 1;
				this.statusEffects.AddTrait("RegenerateHealthWhenLow");
				this.AddJob("Recruit", 5);
				this.AddDesire("Weapons");
				this.AddDesire("Supplies");
				this.canChallengeToFight = true;
				if (this.inventory.startingHeadPiece == "" || this.inventory.startingHeadPiece == null)
				{
					if (this.isPlayer != 0 || this.isDummy)
					{
						this.inventory.startingHeadPiece = "SoldierHelmet";
					}
					else
					{
						try
						{
							string text3 = this.gc.rnd.RandomSelect("SoldierArmor" + this.gc.FindScenarioDifficulty(this).ToString(), "AgentWeapons");
							if (text3 != "Empty")
							{
								this.inventory.startingHeadPiece = text3;
							}
						}
						catch
						{
						}
					}
				}
				this.inventory.AddItemPlayerStart("MachineGun", 0);
				this.inventory.AddItemPlayerStart("Grenade", 5);
				this.inventory.AddItemPlayerStart("DoorDetonator", 3);
				this.inventory.AddItemPlayerStart("LandMine", 3);
				this.inventory.AddItemPlayerStart("KillProfiterAmmo", 1);
				if (base.startingChunkRealDescription == "Mall")
				{
					base.SetupSpecialInvDatabase();
				}
				this.agentHitboxScript.legsColor = this.legsColorSoldier;
				this.agentCategories.Clear();
				this.agentCategories.Add("Guns");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Thief")
			{
				this.SetStrength(1);
				this.SetEndurance(0);
				this.SetAccuracy(1);
				this.SetSpeed(3);
				this.statusEffects.GiveSpecialAbility("StealingGlove");
				this.statusEffects.AddTrait("HonorAmongThieves");
				this.statusEffects.AddTrait("Suspicious");
				this.statusEffects.AddTrait("HardToShoot");
				this.modMeleeSkill = 1;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.AddJob("Lockpick", 5);
				this.AddDesire("Supplies");
				this.inventory.AddItemPlayerStart("Crowbar", 0);
				if (this.oma.superSpecialAbility)
				{
					this.inventory.AddItemPlayerStart("SkeletonKey", 1);
					this.inventory.AddItemPlayerStart("SafeCrackingTool", 1);
				}
				else
				{
					this.inventory.AddItemPlayerStart("Lockpick", 3);
					this.inventory.AddItemPlayerStart("SafeBuster", 3);
				}
				this.inventory.AddItemPlayerStart("CardboardBox", 3);
				this.inventory.AddItemPlayerStart("WallBypasser", 5);
				this.inventory.AddItemPlayerStart("WindowCutter", 3);
				this.inventory.startingHeadPiece = "ThiefHat";
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
				base.SetupSpecialInvDatabase();
				this.agentCategories.Clear();
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Movement");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "UpperCruster")
			{
				this.SetStrength(0);
				this.SetEndurance(2);
				this.SetAccuracy(0);
				this.SetSpeed(2);
				this.statusEffects.AddTrait("UpperCrusty");
				this.statusEffects.AddTrait("MoreSkillPoints2");
				this.statusEffects.AddTrait("MoreTraitChoices");
				this.statusEffects.AddTrait("IncreaseStatEvery2Levels");
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.mustFlee = true;
				this.moneyTier = 11;
				this.AddJob("Ruckus", 5);
				this.AddDesire("Food");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Money", 300);
				this.inventory.AddItemPlayerStart("WalkieTalkie", 3);
				if (base.startingChunkRealDescription == "Mall")
				{
					base.SetupSpecialInvDatabase();
				}
				this.agentHitboxScript.legsColor = this.legsColorGrey;
			}
			else if (this.agentName == "Vampire")
			{
				this.SetStrength(2);
				this.SetEndurance(1);
				this.SetAccuracy(1);
				this.SetSpeed(3);
				this.statusEffects.GiveSpecialAbility("Bite");
				this.statusEffects.AddTrait("BloodRestoresHealth");
				this.statusEffects.AddTrait("InvisibleToCameras");
				this.statusEffects.AddTrait("WerewolfAwareness");
				this.modMeleeSkill = 1;
				this.modGunSkill = 2;
				this.modToughness = 1;
				this.modVigilant = 0;
				this.AddDesire("Weird");
				this.AddDesire("Sex");
				this.canChallengeToFight = true;
				this.inventory.AddItemPlayerStart("Cologne", 1);
				this.inventory.AddItemPlayerStart("BloodBag", 2);
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
				if (this.gc.levelType != "HomeBase")
				{
					this.losCheckAtIntervals = true;
				}
				this.agentCategories.Clear();
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Werewolf")
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(0);
				this.SetSpeed(0);
				this.statusEffects.GiveSpecialAbility("WerewolfTransform");
				if (!this.transforming)
				{
					this.statusEffects.AddTrait("NoFollowers");
					this.statusEffects.AddTrait("BadTrader");
					this.statusEffects.AddTrait("KnockbackMore");
				}
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.canGoBetweenLevels = true;
				this.AddJob("Recruit", 5);
				this.AddDesire("Money");
				this.inventory.AddItemPlayerStart("HamSandwich", 1);
				this.agentHitboxScript.legsColor = this.legsColorDarkGrey;
				this.usesNewHead = false;
				this.originalWerewolf = true;
				this.agentCategories.Clear();
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Stealth");
				this.agentCategories.Add("Trade");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "WerewolfB")
			{
				if (this.oma.superSpecialAbility)
				{
					this.SetStrength(7);
				}
				else
				{
					this.SetStrength(5);
				}
				if ((this.originalWerewolf || this.isPlayer != 0) && !this.oma.superSpecialAbility)
				{
					this.SetEndurance(0);
				}
				else
				{
					this.SetEndurance(4);
				}
				this.SetAccuracy(0);
				if (this.oma.superSpecialAbility)
				{
					this.SetSpeed(9);
				}
				else
				{
					this.SetSpeed(7);
				}
				this.statusEffects.GiveSpecialAbility("WerewolfLunge");
				if (this.oma.superSpecialAbility)
				{
					this.statusEffects.AddStatusEffect("ResistDamageLarge");
				}
				this.statusEffects.AddTrait("Bloodlust");
				this.statusEffects.AddTrait("LongLunge");
				this.statusEffects.AddTrait("CantInteract");
				this.statusEffects.AddTrait("CantSpeakEnglish");
				this.statusEffects.AddTrait("Unlikeable");
				this.statusEffects.AddTrait("CantUseWeapons2");
				this.statusEffects.AddTrait("KnockbackLess2");
				this.statusEffects.AddTrait("KnockWeapons");
				this.modMeleeSkill = 2;
				this.modGunSkill = 2;
				this.modToughness = 2;
				this.modVigilant = 0;
				this.canGoBetweenLevels = true;
				this.preventsMindControl = true;
				this.AddJob("Recruit", 5);
				this.AddDesire("Money");
				this.agentHitboxScript.legsColor = new Color32(108, 108, 108, byte.MaxValue);
				this.usesNewHead = true;
				this.beast = true;
				this.wontFlee = true;
			}
			else if (this.agentName == "Worker")
			{
				this.SetStrength(2);
				this.SetEndurance(1);
				this.SetAccuracy(0);
				this.SetSpeed(1);
				this.modMeleeSkill = 1;
				this.modGunSkill = 1;
				this.modToughness = 0;
				this.modVigilant = 0;
				this.AddJob("Recruit", 5);
				this.AddDesire("Supplies");
				this.AddDesire("Alcohol");
				this.inventory.AddItemPlayerStart("Wrench", 0);
				this.inventory.AddItemPlayerStart("Saw", 0);
				this.canChallengeToFight = true;
				if (this.inventory.startingHeadPiece == "" || this.inventory.startingHeadPiece == null)
				{
					if (this.isPlayer != 0 || this.isDummy)
					{
						this.inventory.startingHeadPiece = "HardHat";
					}
					else
					{
						try
						{
							string text4 = this.gc.rnd.RandomSelect("WorkerArmor" + this.gc.FindScenarioDifficulty(this).ToString(), "AgentWeapons");
							if (text4 != "Empty")
							{
								this.inventory.startingHeadPiece = text4;
							}
						}
						catch
						{
						}
					}
				}
				this.agentHitboxScript.legsColor = this.legsColorBlue;
			}
			else if (this.agentName == "Wrestler")
			{
				this.SetStrength(3);
				this.SetEndurance(3);
				this.SetAccuracy(0);
				this.SetSpeed(0);
				this.statusEffects.GiveSpecialAbility("Toss");
				this.statusEffects.AddTrait("NoTechSkill");
				this.statusEffects.AddTrait("KnockbackLess");
				this.statusEffects.AddTrait("Loud");
				this.modMeleeSkill = 2;
				this.modGunSkill = 0;
				this.modToughness = 2;
				this.modVigilant = 0;
				if (!(this.gc.levelType == "HomeBase") || this.isPlayer != 0 || this.isDummy)
				{
					this.inventory.AddStartingArmor("CodPiece");
				}
				this.inventory.AddItemPlayerStart("Steroids", 0);
				this.agentHitboxScript.legsColor = this.legsColorGrey;
				this.agentHitboxScript.SetShirtless(true);
				this.agentCategories.Clear();
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.agentCategories.Add("Social");
				this.setInitialCategories = true;
			}
			else if (this.agentName == "Zombie")
			{
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].agentName == "Zombie" && this.gc.playerAgentList[i].oma.superSpecialAbility)
					{
						flag2 = true;
					}
					if (this.gc.playerAgentList[i].statusEffects.hasTrait("ZombiesStronger"))
					{
						flag3 = true;
					}
					if (this.gc.playerAgentList[i].statusEffects.hasTrait("ZombiesFaster"))
					{
						flag4 = true;
					}
				}
				if (this.gc.multiplayerMode && this.gc.serverPlayer)
				{
					for (int j = 0; j < this.gc.networkManagerB.nextCharacter.Count; j++)
					{
						try
						{
							if (this.gc.networkManagerB.nextCharacter[j] == "Zombie" && this.gc.networkManagerB.nextCharacterSuperSpecial[j] && this.gc.challenges.Contains("SuperSpecialCharacters"))
							{
								flag2 = true;
							}
						}
						catch
						{
						}
					}
				}
				if (this.isPlayer != 0 && this.oma.superSpecialAbility)
				{
					flag2 = true;
				}
				if (flag2)
				{
					this.SetStrength(3);
					this.SetEndurance(2);
					this.SetAccuracy(0);
					this.SetSpeed(2);
				}
				else
				{
					if (flag3)
					{
						this.SetStrength(3);
					}
					else
					{
						this.SetStrength(2);
					}
					this.SetEndurance(0);
					this.SetAccuracy(0);
					if (flag4)
					{
						this.SetSpeed(2);
					}
					else
					{
						this.SetSpeed(0);
					}
				}
				this.statusEffects.GiveSpecialAbility("ZombieSpit");
				this.statusEffects.AddTrait("Zombify");
				this.statusEffects.AddTrait("FleshFeast");
				if (!this.gc.challenges.Contains("ZombiesWelcome"))
				{
					this.statusEffects.AddTrait("EveryoneHatesZombie");
				}
				this.statusEffects.AddTrait("DontHitOwnKind");
				this.statusEffects.AddTrait("ZombieArmy");
				this.statusEffects.AddTrait("CantSpeakEnglish");
				this.statusEffects.AddTrait("CantUseGuns");
				this.statusEffects.AddTrait("ResistBulletsTrait");
				if (this.agentOriginalName == "" || this.agentOriginalName == null || this.agentOriginalName.Contains("Playerr"))
				{
					this.agentOriginalName = "Zombie";
				}
				this.objectSprite.agentColorDirty = true;
				this.canGoBetweenLevels = true;
				this.modMeleeSkill = 0;
				this.modGunSkill = 0;
				this.modToughness = 3;
				this.modVigilant = 0;
				this.modLeashes = 99;
				this.AddJob("Recruit", 5);
				this.AddDesire("Weapons");
				this.AddDesire("Drugs");
				this.AddDesire("Alcohol");
				this.agentHitboxScript.GetColorFromString("Yellow", "Eyes");
				this.agentHitboxScript.legsColor = this.legsColorZombie;
				this.cantChallengeToFight = true;
				this.zombified = true;
				this.agentCategories.Clear();
				this.agentCategories.Add("Social");
				this.agentCategories.Add("Melee");
				this.agentCategories.Add("Defense");
				this.setInitialCategories = true;
			}
			else
			{
				this.SetStrength(0);
				this.SetEndurance(0);
				this.SetAccuracy(0);
				this.SetSpeed(0);
			}
		}
		if (this.gc.streamingWorld)
		{
			this.inventory.AddItemPlayerStart("FriendPhone", 0);
		}
		if (this.gc.oneTimeVersion)
		{
			this.inventory.AddItemPlayerStart("Money", 500);
			this.inventory.AddItemPlayerStart("Beer", 5);
			this.inventory.AddItemPlayerStart("Banana", 5);
			this.inventory.AddItemPlayerStart("FirstAidKit", 5);
		}
		if (this.gc.sessionDataBig.curLevelActual == 1 && this.isPlayer != 0 && this.localPlayer)
		{
			if (this.statusEffects.hasTrait("MoneyAtLevelStart") || this.statusEffects.hasTrait("MoneyAtLevelStart2"))
			{
				this.AddMoneyAtPlayerStart();
			}
			if (this.statusEffects.hasStatusEffect("Revenue"))
			{
				this.AddRevenueAtPlayerStart();
			}
		}
		if (this.transforming || this.possessing || this.gc.challenges.Contains("NewCharacterEveryLevel"))
		{
			this.setInitialCategories = false;
		}
		else if (this.setInitialCategories)
		{
			try
			{
				this.category1 = this.agentCategories[0];
				this.category2 = this.agentCategories[1];
				this.category3 = this.agentCategories[2];
			}
			catch
			{
			}
			this.agentCategories.Clear();
		}
		if (this.gc.testAddTrait != "" && this.isPlayer != 0)
		{
			this.statusEffects.AddTrait(this.gc.testAddTrait);
		}
		if (!this.streamingModified)
		{
			this.health = this.healthMax;
		}
		if (this.gc.serverPlayer)
		{
			this.currentHealth = (int)this.healthMax;
		}
		if (this.gc.serverPlayer && this.hasDangerMajorMinor && !this.isDummy)
		{
			base.StartCoroutine(this.SpawnDangerMajorMinorLate());
		}
		if (this.gc.serverPlayer && (this.isPlayer == 0 || this.possessing) && !this.isDummy && this.gc.levelTheme >= 4 && !this.statusEffects.hasTrait("UpperCrusty") && (!this.gc.loadComplete || this.possessing) && this.employer == null)
		{
			using (List<RandomElement>.Enumerator enumerator3 = this.gc.rnd.randomListTableStatic["UptownAgent"].elementList.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					if (enumerator3.Current.rName == this.agentName)
					{
						this.statusEffects.AddTrait("UpperCrusty");
						break;
					}
				}
			}
		}
		if (this.agentName != "Zombie")
		{
			this.agentOriginalName = this.agentName;
		}
		if (this.agentName != "Custom" && !this.agentName.Contains("Playerr") && this.isPlayer != 0 && !this.possessing && !this.transforming && !this.gc.freeVersion && !this.gc.demoMode && !this.gc.arcadeMode)
		{
			if (this.bigQuest == "" || this.bigQuest == null)
			{
				this.bigQuest = this.agentName;
			}
			if (this.agentName == "Cop2")
			{
				this.bigQuest = "Cop";
			}
			else if (this.agentName == "Guard2")
			{
				this.bigQuest = "Guard";
			}
			else if (this.agentName == "UpperCruster")
			{
				this.bigQuest = "Hobo";
			}
			Debug.Log("Set BigQuest: " + this.bigQuest);
		}
		if ((this.gc.levelFeeling == "PlanetOfApes" && this.isPlayer == 0 && !this.isDummy && !this.mechEmpty) || (this.gc.challenges.Contains("GorillaTown") && this.gc.levelType != "HomeBase" && this.isPlayer == 0 && !this.isDummy && !this.inhuman && !this.mechEmpty))
		{
			this.usesNewHead = true;
		}
		if (this.isPlayer > 0 && this.localPlayer && this.inventory.equippedSpecialAbility != null)
		{
			if (this == this.gc.playerAgent)
			{
				this.inventory.buffDisplay = this.gc.nonClickableGUI.GetComponentInChildren<BuffDisplay>();
			}
			else if ((this.gc.coopMode || this.gc.fourPlayerMode) && this == this.gc.playerAgent2)
			{
				this.inventory.buffDisplay = this.gc.nonClickableGUI2.GetComponentInChildren<BuffDisplay>();
			}
			else if (this.gc.fourPlayerMode && this == this.gc.playerAgent3)
			{
				this.inventory.buffDisplay = this.gc.nonClickableGUI3.GetComponentInChildren<BuffDisplay>();
			}
			else if (this.gc.fourPlayerMode && this == this.gc.playerAgent4)
			{
				this.inventory.buffDisplay = this.gc.nonClickableGUI4.GetComponentInChildren<BuffDisplay>();
			}
			this.inventory.buffDisplay.AddSpecialAbility();
		}
		if (this.gc.multiplayerMode)
		{
			string text5 = this.oma.convertIntToArmorHead(this.oma.startingHeadPiece);
			if (text5 != "" && text5 != null)
			{
				this.inventory.startingHeadPiece = text5;
			}
		}
		if (this.inventory.startingHeadPiece != "" && (this.inventory.equippedArmorHead == null || base.name == "DummyAgent"))
		{
			this.inventory.AddStartingHeadPiece(this.inventory.startingHeadPiece);
		}
		if (this.isPlayer != 0 || this.playerColor != 0)
		{
			Debug.Log(string.Concat(new string[]
			{
				"Player Info: ",
				(this != null) ? this.ToString() : null,
				" - ",
				this.agentName,
				" - ",
				this.playerColor.ToString(),
				" - ",
				this.localPlayer.ToString(),
				" - ",
				this.playerUniqueID,
				" - ",
				this.UID.ToString()
			}));
		}
		if (transformationType == "" && !this.wasPossessing && !this.dontRetrieveSessionData)
		{
			if (this.gc.multiplayerMode && this.playerColor != 0 && (this.gc.sessionData.gotData || (this.gc.clientRestoringCharacter && this == this.gc.playerAgent)) && this.gc.sessionData.filled[this.playerColor])
			{
				this.gc.sessionData.RetrieveStats(this.playerColor, null);
			}
			else if (this.isPlayer > 0 && this.gc.sessionData.gotData && this.localPlayer && (!this.gc.fourPlayerMode || this.gc.sessionData.fourPlayerActive[this.isPlayer - 1]))
			{
				this.gc.sessionData.RetrieveStats(this.isPlayer, null);
			}
			else if (this.npcFromPreviousLevel > 0 && !this.transforming && !this.possessing)
			{
				this.gc.sessionData.RetrieveStats(this.npcFromPreviousLevel, this);
			}
			else if (this.isPlayer == 1 && this.gc.sessionDataBig.hairType[1] != null && this.gc.sessionDataBig.hairType[1] != "")
			{
				this.gc.sessionDataBig.RetrieveInitialStats(this.isPlayer);
			}
			else if (this.isPlayer == 2 && this.gc.sessionDataBig.hairType[2] != null && this.gc.sessionDataBig.hairType[2] != "")
			{
				this.gc.sessionDataBig.RetrieveInitialStats(this.isPlayer);
			}
			else if (this.gc.fourPlayerMode)
			{
				if (this.isPlayer == 3 && this.gc.sessionDataBig.hairType[3] != null && this.gc.sessionDataBig.hairType[3] != "")
				{
					this.gc.sessionDataBig.RetrieveInitialStats(this.isPlayer);
				}
				else if (this.isPlayer == 4 && this.gc.sessionDataBig.hairType[4] != null && this.gc.sessionDataBig.hairType[4] != "")
				{
					this.gc.sessionDataBig.RetrieveInitialStats(this.isPlayer);
				}
			}
			if (this.gc.sessionDataBig.curLevelEndless >= 1 && !this.agentName.Contains("Playerr"))
			{
				if (this.isPlayer == 1)
				{
					for (int k = 0; k < this.gc.sessionDataBig.loadouts1.Count; k++)
					{
						bool flag5 = true;
						InvItem invItem3 = this.inventory.FindItem(this.gc.sessionDataBig.loadouts1[k]);
						if (invItem3 != null && invItem3.CantDrop(this))
						{
							flag5 = false;
						}
						if (flag5)
						{
							if (invItem3 != null)
							{
								this.inventory.AddItem(this.gc.sessionDataBig.loadouts1[k], invItem3.rewardCount);
							}
							else
							{
								this.inventory.AddItemPlayerStart(this.gc.sessionDataBig.loadouts1[k], -1);
							}
							if (this.gc.sessionDataBig.loadouts1[k] == "BombMaker" && !this.inventory.HasItem("BombTrigger"))
							{
								this.inventory.AddItemPlayerStart("BombTrigger", 0);
							}
						}
					}
					for (int l = 0; l < this.gc.sessionDataBig.loadouts1.Count; l++)
					{
						this.gc.sessionDataBig.loadoutsForMachine1.Add(this.gc.sessionDataBig.loadouts1[l]);
					}
					this.gc.sessionDataBig.loadouts1.Clear();
				}
				if (this.isPlayer == 2)
				{
					for (int m = 0; m < this.gc.sessionDataBig.loadouts2.Count; m++)
					{
						bool flag6 = true;
						InvItem invItem4 = this.inventory.FindItem(this.gc.sessionDataBig.loadouts2[m]);
						if (invItem4 != null && invItem4.CantDrop(this))
						{
							flag6 = false;
						}
						if (flag6)
						{
							if (invItem4 != null)
							{
								this.inventory.AddItem(this.gc.sessionDataBig.loadouts2[m], invItem4.rewardCount);
							}
							else
							{
								this.inventory.AddItemPlayerStart(this.gc.sessionDataBig.loadouts2[m], -1);
							}
							if (this.gc.sessionDataBig.loadouts2[m] == "BombMaker" && !this.inventory.HasItem("BombTrigger"))
							{
								this.inventory.AddItemPlayerStart("BombTrigger", 0);
							}
						}
					}
					for (int n = 0; n < this.gc.sessionDataBig.loadouts2.Count; n++)
					{
						this.gc.sessionDataBig.loadoutsForMachine2.Add(this.gc.sessionDataBig.loadouts2[n]);
					}
					this.gc.sessionDataBig.loadouts2.Clear();
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.isPlayer == 3)
					{
						for (int num = 0; num < this.gc.sessionDataBig.loadouts3.Count; num++)
						{
							bool flag7 = true;
							InvItem invItem5 = this.inventory.FindItem(this.gc.sessionDataBig.loadouts3[num]);
							if (invItem5 != null && invItem5.CantDrop(this))
							{
								flag7 = false;
							}
							if (flag7)
							{
								if (invItem5 != null)
								{
									this.inventory.AddItem(this.gc.sessionDataBig.loadouts3[num], invItem5.rewardCount);
								}
								else
								{
									this.inventory.AddItemPlayerStart(this.gc.sessionDataBig.loadouts3[num], -1);
								}
								if (this.gc.sessionDataBig.loadouts3[num] == "BombMaker" && !this.inventory.HasItem("BombTrigger"))
								{
									this.inventory.AddItemPlayerStart("BombTrigger", 0);
								}
							}
						}
						for (int num2 = 0; num2 < this.gc.sessionDataBig.loadouts3.Count; num2++)
						{
							this.gc.sessionDataBig.loadoutsForMachine3.Add(this.gc.sessionDataBig.loadouts3[num2]);
						}
						this.gc.sessionDataBig.loadouts3.Clear();
					}
					if (this.isPlayer == 4)
					{
						for (int num3 = 0; num3 < this.gc.sessionDataBig.loadouts4.Count; num3++)
						{
							bool flag8 = true;
							InvItem invItem6 = this.inventory.FindItem(this.gc.sessionDataBig.loadouts4[num3]);
							if (invItem6 != null && invItem6.CantDrop(this))
							{
								flag8 = false;
							}
							if (flag8)
							{
								if (invItem6 != null)
								{
									this.inventory.AddItem(this.gc.sessionDataBig.loadouts4[num3], invItem6.rewardCount);
								}
								else
								{
									this.inventory.AddItemPlayerStart(this.gc.sessionDataBig.loadouts4[num3], -1);
								}
								if (this.gc.sessionDataBig.loadouts4[num3] == "BombMaker" && !this.inventory.HasItem("BombTrigger"))
								{
									this.inventory.AddItemPlayerStart("BombTrigger", 0);
								}
							}
						}
						for (int num4 = 0; num4 < this.gc.sessionDataBig.loadouts4.Count; num4++)
						{
							this.gc.sessionDataBig.loadoutsForMachine4.Add(this.gc.sessionDataBig.loadouts4[num4]);
						}
						this.gc.sessionDataBig.loadouts4.Clear();
					}
				}
			}
		}
		if (this.agentName == "Custom")
		{
			this.agentHitboxScript.SetUsesNewHead();
		}
		if (this.gc.multiplayerMode && this.playerColor != 0 && !this.possessing && !this.wasPossessing && !this.transforming && !this.gc.sessionData.gotData)
		{
			this.inventory.AddAgentTestItems();
			this.objectMult.AddItemsPlayerStart();
			if (this.agentName == "Custom")
			{
				this.objectMult.AddTraitsPlayerStart();
			}
		}
		if (this.defaultGoal == "Patrol")
		{
			bool flag9 = true;
			for (int num5 = 0; num5 < this.gc.agentList.Count; num5++)
			{
				if (this.gc.agentList[num5].startingChunk == base.startingChunk && this.gc.agentList[num5].patrolNum > 0 && this.gc.agentList[num5].patrolNum == this.patrolNum && this.gc.agentList[num5].defaultGoal == "Patrol" && this.gc.agentList[num5] != this)
				{
					flag9 = false;
				}
			}
			if (this.gc.percentChance(50) && flag9)
			{
				this.reversePatrol = true;
			}
		}
		if (this.oma.modProtectsProperty > 0 && this.modToughness == 0)
		{
			this.modToughness = 1;
		}
		if (this.ownerID > 0 && this.modVigilant == 0 && this.agentName != "Bouncer" && this.agentName != "Musician")
		{
			this.modVigilant = 2;
		}
		if ((this.ownerID > 0 || this.defaultGoal == "Guard") && this.npcFromPreviousLevel == 0)
		{
			this.modLeashes = 1;
		}
		if (this.defaultGoal == "" || this.defaultGoalCode == goalType.ListenToJokeNPC)
		{
			base.StartCoroutine(this.SetBedAndChair());
		}
		if (base.name != "DummyAgent" && !base.name.Contains("BackupAgent"))
		{
			if ((this.defaultGoal == "" || this.defaultGoal == "None") && this.ownerID > 0)
			{
				this.SetDefaultGoal(this.gc.Choose<string>("Guard", "CuriousObject", Array.Empty<string>()));
				if (this.startingChunkReal != null && base.startingChunkRealDescription == "Hideout")
				{
					this.SetDefaultGoal(this.gc.Choose<string>("Guard", "CuriousObject", Array.Empty<string>()));
				}
			}
			else if ((this.defaultGoal == "" || this.defaultGoal == "None") && this.ownerID == 0 && this.gc.tileInfo.IsIndoors(this.tr.position))
			{
				this.SetDefaultGoal(this.gc.Choose<string>("Idle", "CuriousObject", Array.Empty<string>()));
			}
			else if ((this.defaultGoal == "" || this.defaultGoal == "None") && this.ownerID == 0 && this.gc.levelShape == 0)
			{
				this.SetDefaultGoal("WanderFar");
			}
			else if (this.defaultGoal == "" || this.defaultGoal == "None")
			{
				this.SetDefaultGoal("Idle");
			}
			this.curTileData = this.gc.tileInfo.GetTileData(this.tr.position);
			if (this.curTileData.arenaFloor)
			{
				this.arenaBattler = true;
			}
			this.annoyedGetOut = this.gc.nameDB.GetName(this.agentName + "_AnnoyedGetOut", "Dialogue");
			this.strike1 = this.gc.nameDB.GetName(this.agentName + "_Strike1", "Dialogue");
			this.strike2 = this.gc.nameDB.GetName(this.agentName + "_Strike2", "Dialogue");
			this.strike2Owner = this.gc.nameDB.GetName(this.agentName + "_Strike2Owner", "Dialogue");
			this.mugMayor = this.gc.nameDB.GetName("NA_MugMayor", "Dialogue");
		}
		this.objectSprite.RefreshRenderer();
		if (this.isPlayer == 0 && this.playerColor == 0 && !this.zombified)
		{
			base.SpawnNewMapMarker();
		}
		if (this.isPlayer > 0 && this.localPlayer)
		{
			this.healthBar.UpdateHealthText();
		}
		if (!(this.bigQuest == "Comedian") && !(this.bigQuest == "Werewolf") && !(this.bigQuest == "Athlete") && !(this.bigQuest == "Thief") && !(this.bigQuest == "Businessman"))
		{
			this.bigQuest == "Shopkeeper";
		}
	}

	public void AddMoneyAtPlayerStart()
	{
		if (!this.gc.sessionDataBig.restoringClientGame)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = "Money";
			if (this.statusEffects.hasTrait("MoneyAtLevelStart2"))
			{
				invItem.invItemCount = 80;
			}
			else
			{
				invItem.invItemCount = 40;
			}
			invItem.ItemSetup(true);
			if (this.gc.sessionDataBig.curLevelActual == 1 && this.isPlayer != 0)
			{
				this.inventory.AddItemPlayerStart("Money", invItem.invItemCount);
				return;
			}
			this.inventory.DontPlayPickupSounds(true);
			this.inventory.AddItem(invItem);
			this.inventory.DontPlayPickupSounds(false);
		}
	}

	public void AddRevenueAtPlayerStart()
	{
		if (!this.gc.sessionDataBig.restoringClientGame && !this.wasPossessing && !this.possessing && !this.wasTransforming && !this.transforming)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = "Money";
			invItem.invItemCount = this.gc.sessionData.revenueAmount[this.isPlayer - 1];
			invItem.ItemSetup(true);
			if (this.gc.sessionDataBig.curLevelActual == 1 && this.isPlayer != 0)
			{
				if (invItem.invItemCount != 0)
				{
					this.inventory.AddItemPlayerStart("Money", invItem.invItemCount);
					return;
				}
			}
			else
			{
				this.inventory.DontPlayPickupSounds(true);
				this.inventory.AddItem(invItem);
				this.inventory.DontPlayPickupSounds(false);
			}
		}
	}

	private IEnumerator SetBedAndChair()
	{
		string myDefaultGoal = this.defaultGoal;
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (objectReal.objectName == "Bed" && this.gc.levelType != "HomeBase")
			{
				Bed bed = (Bed)objectReal;
				if (bed.sleeperAgent == null && Vector2.Distance(this.tr.position, objectReal.tr.position) < 1.28f && this.movement.HasLOSObject360(objectReal) && (this.ownerID == bed.owner || this.ownerID == 0) && this.prisoner == bed.prisonObject && base.startingChunk != 0)
				{
					this.gc.Choose<string>("NotSleep", "Sleep", Array.Empty<string>());
					if ("Sleep" == "Sleep" && (myDefaultGoal == "" || myDefaultGoal == "None"))
					{
						this.SetDefaultGoal("Sleep");
						base.startingPosition = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, 0f);
						this.originalLocation = base.startingPosition;
						this.tr.position = base.startingPosition;
						bed.SetSleeperAgent(this);
						this.chosenBed = bed;
						break;
					}
					break;
				}
			}
			if ((objectReal.objectName == "Chair" || objectReal.objectName == "Chair2") && this.gc.levelType != "HomeBase")
			{
				Chair chair = (Chair)objectReal;
				if (chair.sitterAgent == null && Vector2.Distance(this.tr.position, objectReal.tr.position) < 1.28f && this.movement.HasLOSObject360(objectReal) && (this.ownerID == chair.owner || this.ownerID == 0 || !(base.startingChunkRealDescription != "MovieTheater")) && this.prisoner == chair.prisonObject && base.startingChunk != 0)
				{
					this.gc.Choose<string>("NotSit", "Sit", Array.Empty<string>());
					if ("Sit" == "Sit" && (myDefaultGoal == "" || myDefaultGoal == "None" || myDefaultGoal == "ListenToJokeNPC"))
					{
						if (this.defaultGoalCode == goalType.ListenToJokeNPC)
						{
							this.sitAndListenToJoke = true;
						}
						else
						{
							this.SetDefaultGoal("Sit");
						}
						base.startingPosition = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, 0f);
						this.originalLocation = base.startingPosition;
						this.tr.position = base.startingPosition;
						string text = objectReal.direction;
						if (text != null)
						{
							if (!(text == "N"))
							{
								if (!(text == "S"))
								{
									if (!(text == "E"))
									{
										if (text == "W")
										{
											this.startingAngle = 180;
										}
									}
									else
									{
										this.startingAngle = 0;
									}
								}
								else
								{
									this.startingAngle = 270;
								}
							}
							else
							{
								this.startingAngle = 90;
							}
						}
						chair.SetSitterAgent(this);
						this.chosenChair = chair;
						this.startingDir = chair.direction;
						break;
					}
					break;
				}
			}
			if (objectReal.objectName == "BarStool" && this.gc.levelType != "HomeBase" && this.agentName == "Mayor")
			{
				BarStool barStool = (BarStool)objectReal;
				if (barStool.sitterAgent == null && Vector2.Distance(this.tr.position, objectReal.tr.position) < 1.28f && this.movement.HasLOSObject360(objectReal) && (this.ownerID == barStool.owner || this.ownerID == 0 || !(base.startingChunkRealDescription != "Bar")) && this.prisoner == barStool.prisonObject && base.startingChunk != 0)
				{
					this.gc.Choose<string>("NotSit", "Sit", Array.Empty<string>());
					if ("Sit" == "Sit" && (myDefaultGoal == "" || myDefaultGoal == "None" || myDefaultGoal == "ListenToJokeNPC"))
					{
						if (this.defaultGoalCode == goalType.ListenToJokeNPC)
						{
							this.sitAndListenToJoke = true;
						}
						else
						{
							this.SetDefaultGoal("Sit");
						}
						base.startingPosition = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y, 0f);
						this.originalLocation = base.startingPosition;
						this.tr.position = base.startingPosition;
						string text = objectReal.direction;
						if (text != null)
						{
							if (!(text == "N"))
							{
								if (!(text == "S"))
								{
									if (!(text == "E"))
									{
										if (text == "W")
										{
											this.startingAngle = 180;
										}
									}
									else
									{
										this.startingAngle = 0;
									}
								}
								else
								{
									this.startingAngle = 270;
								}
							}
							else
							{
								this.startingAngle = 90;
							}
						}
						barStool.SetSitterAgent(this);
						this.chosenBarStool = barStool;
						this.startingDir = barStool.direction;
						break;
					}
					break;
				}
			}
		}
		yield break;
	}

	public IEnumerator SpawnDangerMajorMinorLate()
	{
		while (!this.gc.loadComplete || !this.didStartReal)
		{
			yield return null;
		}
		this.gc.spawnerMain.SpawnDanger(this, "MajorMinor", "Huge");
		yield break;
	}

	public IEnumerator SpawnDangerMajorMinorLateMoreChecks()
	{
		if (this.gc.loadComplete)
		{
			if (this.didStartReal)
			{
				yield return null;
				goto IL_0085;
			}
		}
		while (!this.gc.loadComplete || !this.didStartReal)
		{
			yield return null;
		}
		IL_0085:
		if (this.hasDangerMajorMinor && this.danger == null)
		{
			this.gc.spawnerMain.SpawnDanger(this, "MajorMinor", "Huge");
		}
		yield break;
	}

	public void SetDefaultGoal(string myGoal)
	{
		if (this.gc.serverPlayer)
		{
			this.defaultGoal = myGoal;
			this.defaultGoalCode = this.GetGoalCode(myGoal);
			this.oma.defaultGoalCode = (int)this.defaultGoalCode;
			if (this.gc.levelFeeling == "HarmAtIntervals" && !this.ghost && this.gc.loadComplete && myGoal == "WanderFar" && !this.retreatedIndoors && this.prisonEscape == 0)
			{
				this.RetreatIndoors();
			}
			if (myGoal == "WanderFar")
			{
				this.modLeashes = 0;
				if (this.gc.streamingWorld && this.startingChunkWander == 0)
				{
					this.startingChunkWander = base.startingChunk;
					this.startingChunkWanderReal = this.startingChunkReal;
				}
			}
		}
	}

	public void SetPreviousDefaultGoal(string myGoal)
	{
		if (this.previousDefaultGoal != myGoal)
		{
			this.previousDefaultGoal = myGoal;
			this.previousDefaultGoalCode = this.GetGoalCode(myGoal);
		}
	}

	public goalType GetGoalCode(string myGoal)
	{
		if (myGoal != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myGoal);
			if (num <= 1907784964U)
			{
				if (num <= 1019379486U)
				{
					if (num <= 506378735U)
					{
						if (num <= 345883730U)
						{
							if (num != 218537937U)
							{
								if (num == 345883730U)
								{
									if (myGoal == "IceSkate")
									{
										return goalType.IceSkate;
									}
								}
							}
							else if (myGoal == "WaitForDangerEnd")
							{
								return goalType.WaitForDangerEnd;
							}
						}
						else if (num != 498879471U)
						{
							if (num == 506378735U)
							{
								if (myGoal == "Interact")
								{
									return goalType.Interact;
								}
							}
						}
						else if (myGoal == "Bite")
						{
							return goalType.Bite;
						}
					}
					else if (num <= 687721318U)
					{
						if (num != 683420671U)
						{
							if (num == 687721318U)
							{
								if (myGoal == "Joke")
								{
									return goalType.Joke;
								}
							}
						}
						else if (myGoal == "Sit")
						{
							return goalType.Sit;
						}
					}
					else if (num != 799419560U)
					{
						if (num != 943659276U)
						{
							if (num == 1019379486U)
							{
								if (myGoal == "FindFire")
								{
									return goalType.FindFire;
								}
							}
						}
						else if (myGoal == "InitialGoal")
						{
							return goalType.InitialGoal;
						}
					}
					else if (myGoal == "Sleep")
					{
						return goalType.Sleep;
					}
				}
				else if (num <= 1611542561U)
				{
					if (num <= 1168775091U)
					{
						if (num != 1148330256U)
						{
							if (num == 1168775091U)
							{
								if (myGoal == "Idle")
								{
									return goalType.Idle;
								}
							}
						}
						else if (myGoal == "NoiseReact")
						{
							return goalType.NoiseReact;
						}
					}
					else if (num != 1323004386U)
					{
						if (num != 1328214101U)
						{
							if (num == 1611542561U)
							{
								if (myGoal == "Flee")
								{
									return goalType.Flee;
								}
							}
						}
						else if (myGoal == "WanderInOwnedProperty")
						{
							return goalType.WanderInOwnedProperty;
						}
					}
					else if (myGoal == "RobotFollow")
					{
						return goalType.RobotFollow;
					}
				}
				else if (num <= 1733076351U)
				{
					if (num != 1728706612U)
					{
						if (num == 1733076351U)
						{
							if (myGoal == "ListenToJokeNPC")
							{
								return goalType.ListenToJokeNPC;
							}
						}
					}
					else if (myGoal == "Wander")
					{
						return goalType.Wander;
					}
				}
				else if (num != 1777000705U)
				{
					if (num != 1899504005U)
					{
						if (num == 1907784964U)
						{
							if (myGoal == "RobotClean")
							{
								return goalType.RobotClean;
							}
						}
					}
					else if (myGoal == "GoGet")
					{
						return goalType.GoGet;
					}
				}
				else if (myGoal == "Tattle")
				{
					return goalType.Tattle;
				}
			}
			else if (num <= 2895700795U)
			{
				if (num <= 2166136261U)
				{
					if (num <= 2061591163U)
					{
						if (num != 2051115897U)
						{
							if (num == 2061591163U)
							{
								if (myGoal == "Cannibalize")
								{
									return goalType.Cannibalize;
								}
							}
						}
						else if (myGoal == "WalkToExit")
						{
							return goalType.WalkToExit;
						}
					}
					else if (num != 2093736698U)
					{
						if (num != 2115708535U)
						{
							if (num == 2166136261U)
							{
								if (myGoal != null)
								{
									if (myGoal.Length == 0)
									{
										return goalType.None;
									}
								}
							}
						}
						else if (myGoal == "DoJob")
						{
							return goalType.DoJob;
						}
					}
					else if (myGoal == "FleeDanger")
					{
						return goalType.FleeDanger;
					}
				}
				else if (num <= 2508183895U)
				{
					if (num != 2326625680U)
					{
						if (num == 2508183895U)
						{
							if (myGoal == "Battle")
							{
								return goalType.Battle;
							}
						}
					}
					else if (myGoal == "Follow")
					{
						return goalType.Follow;
					}
				}
				else if (num != 2710493437U)
				{
					if (num != 2781077588U)
					{
						if (num == 2895700795U)
						{
							if (myGoal == "Patrol")
							{
								return goalType.Patrol;
							}
						}
					}
					else if (myGoal == "Investigate")
					{
						return goalType.Investigate;
					}
				}
				else if (myGoal == "CommitArson")
				{
					return goalType.CommitArson;
				}
			}
			else if (num <= 3743428946U)
			{
				if (num <= 3226267150U)
				{
					if (num != 3040901632U)
					{
						if (num == 3226267150U)
						{
							if (myGoal == "Cinematic")
							{
								return goalType.Cinematic;
							}
						}
					}
					else if (myGoal == "Steal")
					{
						return goalType.Steal;
					}
				}
				else if (num != 3390024508U)
				{
					if (num != 3515770382U)
					{
						if (num == 3743428946U)
						{
							if (myGoal == "CuriousObject")
							{
								return goalType.CuriousObject;
							}
						}
					}
					else if (myGoal == "Guard")
					{
						return goalType.Guard;
					}
				}
				else if (myGoal == "Dance")
				{
					return goalType.Dance;
				}
			}
			else if (num <= 4060504109U)
			{
				if (num != 3775691725U)
				{
					if (num == 4060504109U)
					{
						if (myGoal == "Swim")
						{
							return goalType.Swim;
						}
					}
				}
				else if (myGoal == "Hide")
				{
					return goalType.Hide;
				}
			}
			else if (num != 4062457541U)
			{
				if (num != 4067749446U)
				{
					if (num == 4126991905U)
					{
						if (myGoal == "DoNothing")
						{
							return goalType.DoNothing;
						}
					}
				}
				else if (myGoal == "GetElectionResults")
				{
					return goalType.GetElectionResults;
				}
			}
			else if (myGoal == "WanderFar")
			{
				return goalType.WanderFar;
			}
		}
		return goalType.None;
	}

	public void FindCategories()
	{
		if (!this.setInitialCategories)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < this.statusEffects.TraitList.Count; i++)
			{
				Trait trait = this.statusEffects.TraitList[i];
				Unlock unlock = this.gc.unlocks.GetUnlock(trait.traitName, "Trait");
				if (unlock != null)
				{
					for (int j = 0; j < unlock.categories.Count; j++)
					{
						list.Add(unlock.categories[j]);
					}
				}
			}
			if (this.speedStatMod == 2)
			{
				list.Add("Movement");
			}
			else if (this.speedStatMod == 3)
			{
				list.Add("Movement");
				list.Add("Movement");
			}
			if (this.strengthStatMod == 2)
			{
				list.Add("Melee");
			}
			else if (this.strengthStatMod == 3)
			{
				list.Add("Melee");
				list.Add("Melee");
			}
			if (this.accuracyStatMod == 2)
			{
				list.Add("Guns");
			}
			else if (this.accuracyStatMod == 3)
			{
				list.Add("Guns");
				list.Add("Guns");
			}
			if (this.enduranceStatMod == 2)
			{
				list.Add("Defense");
			}
			else if (this.enduranceStatMod == 3)
			{
				list.Add("Defense");
				list.Add("Defense");
			}
			string text = this.specialAbility;
			if (text != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num <= 2056724609U)
				{
					if (num <= 687721318U)
					{
						if (num <= 375072429U)
						{
							if (num != 213595888U)
							{
								if (num == 375072429U)
								{
									if (text == "WaterCannon")
									{
										list.Add("Defense");
									}
								}
							}
							else if (text == "ChloroformHankie")
							{
								list.Add("Stealth");
							}
						}
						else if (num != 498879471U)
						{
							if (num != 545708802U)
							{
								if (num == 687721318U)
								{
									if (text == "Joke")
									{
										list.Add("Social");
									}
								}
							}
							else if (text == "MindControl")
							{
								list.Add("Social");
							}
						}
						else if (text == "Bite")
						{
							list.Add("Defense");
						}
					}
					else if (num <= 1624700090U)
					{
						if (num != 897408417U)
						{
							if (num != 1183256710U)
							{
								if (num == 1624700090U)
								{
									if (text == "Stomp")
									{
										list.Add("Defense");
									}
								}
							}
							else if (text == "LaserGun")
							{
								list.Add("Guns");
							}
						}
						else if (text == "Enslave")
						{
							list.Add("Social");
						}
					}
					else if (num != 1741773036U)
					{
						if (num != 1933255657U)
						{
							if (num == 2056724609U)
							{
								if (text == "ZombieSpit")
								{
									list.Add("Social");
								}
							}
						}
						else if (text == "Handcuffs")
						{
							list.Add("Social");
						}
					}
					else if (text == "Lunge")
					{
						list.Add("Melee");
					}
				}
				else if (num <= 3200209426U)
				{
					if (num <= 2288292173U)
					{
						if (num != 2061591163U)
						{
							if (num == 2288292173U)
							{
								if (text == "Laptop")
								{
									list.Add("Stealth");
								}
							}
						}
						else if (text == "Cannibalize")
						{
							list.Add("Defense");
						}
					}
					else if (num != 2391385820U)
					{
						if (num != 2703190414U)
						{
							if (num == 3200209426U)
							{
								if (text == "Toss")
								{
									list.Add("Melee");
								}
							}
						}
						else if (text == "PowerSap")
						{
							list.Add("Defense");
						}
					}
					else if (text == "ProtectiveShell")
					{
						list.Add("Defense");
					}
				}
				else if (num <= 3474116847U)
				{
					if (num != 3293489385U)
					{
						if (num != 3329130761U)
						{
							if (num == 3474116847U)
							{
								if (text == "Possess")
								{
									list.Add("Social");
								}
							}
						}
						else if (text == "StealingGlove")
						{
							list.Add("Stealth");
							list.Add("Trade");
						}
					}
					else if (text == "InvisibleLimitedItem")
					{
						list.Add("Stealth");
					}
				}
				else if (num != 3863828683U)
				{
					if (num != 3985696913U)
					{
						if (num == 4245105032U)
						{
							if (text == "WerewolfTransform")
							{
								list.Add("Melee");
							}
						}
					}
					else if (text == "Charge")
					{
						list.Add("Melee");
					}
				}
				else if (text == "WerewolfLunge")
				{
					list.Add("Melee");
				}
			}
			List<string> list2 = new List<string>();
			list2.Add("Melee");
			list2.Add("Guns");
			list2.Add("Defense");
			list2.Add("Movement");
			list2.Add("Trade");
			list2.Add("Social");
			list2.Add("Stealth");
			for (int k = 0; k < list2.Count; k++)
			{
				string text2 = list2[k];
				int num2 = global::UnityEngine.Random.Range(k, list2.Count);
				list2[k] = list2[num2];
				list2[num2] = text2;
			}
			List<string> list3 = new List<string>();
			List<int> list4 = new List<int>();
			list3.Add("");
			list3.Add("");
			list3.Add("");
			list4.Add(0);
			list4.Add(0);
			list4.Add(0);
			for (int l = 0; l < 7; l++)
			{
				int num3 = 0;
				string text3 = list2[l];
				for (int m = 0; m < list.Count; m++)
				{
					if (list[m] == text3)
					{
						num3++;
					}
				}
				if (num3 > list4[0])
				{
					list3[2] = list3[1];
					list4[2] = list4[1];
					list3[1] = list3[0];
					list4[1] = list4[0];
					list3[0] = text3;
					list4[0] = num3;
				}
				else if (num3 > list4[1])
				{
					list3[2] = list3[1];
					list4[2] = list4[1];
					list3[1] = text3;
					list4[1] = num3;
				}
				else if (num3 > list4[2])
				{
					list3[2] = text3;
					list4[2] = num3;
				}
			}
			Debug.Log(string.Concat(new string[]
			{
				(this != null) ? this.ToString() : null,
				" - ",
				list3[0],
				" - ",
				list4[0].ToString()
			}));
			Debug.Log(string.Concat(new string[]
			{
				(this != null) ? this.ToString() : null,
				" - ",
				list3[1],
				" - ",
				list4[1].ToString()
			}));
			Debug.Log(string.Concat(new string[]
			{
				(this != null) ? this.ToString() : null,
				" - ",
				list3[2],
				" - ",
				list4[2].ToString()
			}));
			this.category1 = list3[0];
			this.category2 = list3[1];
			this.category3 = list3[2];
		}
	}

	public void AddDesire(string desireName)
	{
		new Desire().desireName = desireName;
	}

	public void AddJob(string jobName, int jobValue)
	{
		Job job = new Job();
		job.jobName = jobName;
		job.jobValue = jobValue;
	}

	public void SetStrength(int strengthNum)
	{
		this.SetStrength(strengthNum, false);
	}

	public void SetStrength(int strengthNum, bool doOnline)
	{
		this.strengthStatMod = strengthNum;
		if (doOnline)
		{
			this.objectMult.SetStrength(strengthNum);
		}
	}

	public void SetEndurance(int enduranceNum)
	{
		this.SetEndurance(enduranceNum, false);
	}

	public void SetEndurance(int enduranceNum, bool doOnline)
	{
		this.enduranceStatMod = enduranceNum;
		if (enduranceNum == 90)
		{
			this.healthMax = 3000f;
		}
		else
		{
			this.healthMax = (float)(80 + this.enduranceStatMod * 20);
		}
		if (((this.isPlayer == 0 && !this.normalEndurance && !this.halfEndurance && !this.halfEndurancePlus && !this.halfEndurancePlus2 && !this.halfEndurancePlus3 && !this.mechEmpty) || (this.possessing && !this.normalEndurance)) && !this.isBackup && !this.gc.challenges.Contains("HalfHealth"))
		{
			this.healthMax = Mathf.Round(this.healthMax / 3f);
			if (this.gc.challenges.Contains("EveryoneHatesYou") && !this.gc.challenges.Contains("LowHealth"))
			{
				this.healthMax = Mathf.Round(this.healthMax / 3f);
			}
		}
		else if (this.halfEndurance && !this.normalEndurance)
		{
			this.healthMax = Mathf.Round(this.healthMax / 2f);
			if (this.gc.challenges.Contains("EveryoneHatesYou") && !this.gc.challenges.Contains("LowHealth"))
			{
				this.healthMax = Mathf.Round(this.healthMax / 2f);
			}
		}
		else if (this.halfEndurancePlus && !this.normalEndurance)
		{
			this.healthMax = Mathf.Round(this.healthMax / 1.5f);
			if (this.gc.challenges.Contains("EveryoneHatesYou") && !this.gc.challenges.Contains("LowHealth"))
			{
				this.healthMax = Mathf.Round(this.healthMax / 2f);
			}
		}
		else if (this.halfEndurancePlus2 && !this.normalEndurance)
		{
			this.healthMax = Mathf.Round(this.healthMax / 1.3f);
			if (this.gc.challenges.Contains("EveryoneHatesYou") && !this.gc.challenges.Contains("LowHealth"))
			{
				this.healthMax = Mathf.Round(this.healthMax / 2f);
			}
		}
		else if (this.halfEndurancePlus3 && !this.normalEndurance)
		{
			this.healthMax = Mathf.Round(this.healthMax / 1.15f);
			if (this.gc.challenges.Contains("EveryoneHatesYou") && !this.gc.challenges.Contains("LowHealth"))
			{
				this.healthMax = Mathf.Round(this.healthMax / 2f);
			}
		}
		if (this.gc.challenges.Contains("LowHealth"))
		{
			this.healthMax = Mathf.Round(this.healthMax / 4f);
		}
		if (this.health > this.healthMax)
		{
			this.health = this.healthMax;
		}
		if (this.isPlayer > 0 && this.localPlayer)
		{
			this.healthBar.UpdateHealthText();
			if (this.gc.loadComplete)
			{
				this.healthBar.StartChange();
			}
		}
		this.objectMult.ChangeHealthMax();
		if (doOnline)
		{
			this.objectMult.SetEndurance(enduranceNum);
		}
	}

	public void ChangedHealth(float newVal)
	{
		if (!this.localPlayer)
		{
			this.health = newVal;
			if (this.agentHealthBar != null)
			{
				this.agentHealthBar.ChangeHealth();
			}
		}
	}

	public void SetAccuracy(int accuracyNum)
	{
		this.SetAccuracy(accuracyNum, false);
	}

	public void SetAccuracy(int accuracyNum, bool doOnline)
	{
		this.accuracyStatMod = accuracyNum;
		if (doOnline)
		{
			this.objectMult.SetAccuracy(accuracyNum);
		}
	}

	public void SetSpeed(int speedNum)
	{
		this.SetSpeed(speedNum, false);
	}

	public void SetSpeed(int speedNum, bool doOnline)
	{
		this.speedStatMod = speedNum;
		this.FindSpeed();
		if (doOnline)
		{
			this.objectMult.SetSpeed(speedNum);
		}
	}

	public IEnumerator SetHealthDelay(float newAmount)
	{
		yield return new WaitForSeconds(0.3f);
		this.health = newAmount;
		if (this.agentHealthBar != null)
		{
			this.agentHealthBar.ChangeHealth();
		}
		this.settingNewHealth = false;
		yield break;
	}

	public int FindSpeed()
	{
		float num;
		if (this.speedStatMod == 90)
		{
			num = 500f;
		}
		else
		{
			num = (float)(1750 + this.speedStatMod * 250);
		}
		if (this.gc.scaledDown)
		{
			num *= 0.666f;
		}
		if (this.statusEffects.hasStatusEffect("Fast") && !this.statusEffects.hasTrait("BigCollider"))
		{
			if (this.statusEffects.hasTrait("RollerSkates") || this.statusEffects.hasTrait("RollerSkates2"))
			{
				num *= 1.2f;
			}
			else
			{
				num *= 1.5f;
			}
		}
		if (this.statusEffects.hasStatusEffect("Slow"))
		{
			num /= 1.5f;
		}
		if (this.statusEffects.hasStatusEffect("Withdrawal"))
		{
			num /= 1.25f;
		}
		if (this.statusEffects.hasTrait("FastWhenHealthLow") && (!this.ghost || this.health > 0f) && !this.statusEffects.hasTrait("BigCollider"))
		{
			int num2 = (int)(this.healthMax / 4f);
			if (this.health <= (float)num2)
			{
				float num3 = this.health / (float)num2;
				num3 = (1f - num3) * num * 1.5f;
				num += num3;
			}
		}
		else if (this.statusEffects.hasTrait("FastWhenHealthLow2") && (!this.ghost || this.health > 0f) && !this.statusEffects.hasTrait("BigCollider"))
		{
			int num4 = (int)(this.healthMax / 2f);
			if (this.health <= (float)num4)
			{
				float num5 = this.health / (float)num4;
				num5 = (1f - num5) * num * 1.5f;
				num += num5;
			}
		}
		if (this.statusEffects.hasStatusEffect("Paralyzed"))
		{
			num = 0f;
		}
		this.speedMax = (int)num;
		return this.speedMax;
	}

	public float GetCurSpeed()
	{
		return this.GetCurSpeed(false);
	}

	public float GetCurSpeed(bool ignoreWater)
	{
		float num = (float)this.speedMax * 0.01f;
		if (this.specialWalkSpeed != 0 && (this.mostRecentGoalCode == goalType.WanderFar || this.mostRecentGoalCode == goalType.GetElectionResults))
		{
			num = (float)this.specialWalkSpeed * 0.01f;
		}
		if (this.isPlayer > 0 && this.isOperating)
		{
			bool interactingFar = this.interactionHelper.interactingFar;
		}
		if (this.objectMultAgent._tripped)
		{
			num = 0f;
		}
		else if (this.tempDontMove && this.isPlayer == 0)
		{
			num = 0f;
		}
		else if (this.tempDontMoveIncludingPlayer)
		{
			num = 0f;
		}
		else if (this.electrocuted)
		{
			num = 0f;
		}
		else if (this.dizzy)
		{
			num *= 0.1f;
		}
		else if (this.mostRecentGoalCode == goalType.IceSkate && this.curTileData.ice)
		{
			num = 7f;
		}
		else if (this.hasBitingAgent || this.hasArrestingAgent)
		{
			num = 4f;
		}
		else if (this.objectMult.chargingSpecialLunge)
		{
			num /= 2f;
		}
		else if (this.objectMult.chargingSpecialCharge)
		{
			num = 0f;
		}
		else if (this.objectMultAgent._underWater && !this.ghost && !ignoreWater)
		{
			num *= 0.6f;
		}
		return num;
	}

	public void SetTempDontMove(bool myType)
	{
		if ((this.zombified && this.employer == null) || this.ghost || this.oma.mindControlled)
		{
			this.tempDontMove = false;
		}
		else
		{
			this.tempDontMove = myType;
		}
		if (this.tempDontMove)
		{
			if (this.tempDontMoveCoroutine == null)
			{
				this.tempDontMoveCoroutine = base.StartCoroutine(this.TempDontMoveTimer());
				return;
			}
		}
		else if (this.tempDontMoveCoroutine != null)
		{
			base.StopCoroutine(this.tempDontMoveCoroutine);
			this.tempDontMoveCoroutine = null;
		}
	}

	private IEnumerator TempDontMoveTimer()
	{
		yield return new WaitForSeconds(8f);
		if (this.gc.loadComplete)
		{
			this.SetTempDontMove(false);
		}
		this.tempDontMoveCoroutine = null;
		yield break;
	}

	public float FindOperatingTime(PlayfieldObject operatingOnObject, float timeToUnlock)
	{
		if (this.interactionHelper.interactingFar)
		{
			timeToUnlock = 5f;
			if (this.interactingUsingItem != null && this.interactingUsingItem.invItemName == "HackingTool")
			{
				timeToUnlock = 2f;
			}
		}
		if (this.statusEffects.hasTrait("OperateQuickly"))
		{
			timeToUnlock *= 0.4f;
		}
		if (this.statusEffects.hasTrait("OperateSlowly"))
		{
			timeToUnlock *= 1.75f;
		}
		return timeToUnlock;
	}

	public void SetImageAngle()
	{
		if (!this.gc.multiplayerMode || ((!this.gc.serverPlayer || this.localPlayer || this.isPlayer <= 0 || this.enraged || this.dizzy) && (this.gc.serverPlayer || this.localPlayer || (this.isPlayer == 0 && this.gun.meshRenderer.enabled && this.mostRecentGoalCode == goalType.Flee))))
		{
			float num = 0f;
			bool flag = false;
			bool flag2 = false;
			int num2 = 0;
			int num3 = 0;
			if (this.gun.meshRenderer.enabled)
			{
				if (this.isPlayer > 0)
				{
					num3 = 1;
				}
				else if (this.hasOpponent)
				{
					try
					{
						if (this.relationships.GetRelationship(this.opponent).hasLOS360)
						{
							num3 = 1;
						}
					}
					catch
					{
						this.SetOpponent(null);
					}
				}
			}
			if (this.isPlayer == 0 && !this.dead && this.gun.meshRenderer.enabled && this.mostRecentGoalCode == goalType.Flee)
			{
				num3 = 1;
			}
			if (this.melee.attackAnimPlaying)
			{
				num3 = 2;
			}
			else if (this.objectMult.chargingSpecialLunge || this.objectMult.chargingSpecialCharge)
			{
				if (this.isPlayer != 0)
				{
					num3 = 3;
				}
				else
				{
					num3 = 4;
				}
			}
			if (num3 == 0)
			{
				num = this.tr.eulerAngles.z;
			}
			else if (num3 == 1)
			{
				num = this.gun.gunContainerTr.eulerAngles.z;
				flag2 = true;
			}
			else if (num3 == 2)
			{
				num = this.melee.meleeContainerTr.eulerAngles.z;
				flag2 = true;
			}
			else if (num3 == 3)
			{
				PlayfieldObject playfieldObject = this.movement.FindAimTarget(false, bulletStatus.None);
				if (this.isPlayer > 0 && this.localPlayer)
				{
					if (this.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
					{
						this.melee.meleeContainerMovement.RotateToMouseTrOffset(this.agentCamera.actualCamera);
					}
					else if (this.target.AttackTowardTarget())
					{
						if (playfieldObject != null)
						{
							this.melee.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
						}
						else
						{
							this.melee.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.target.tr.eulerAngles.z + 90f);
						}
					}
					else if (playfieldObject != null)
					{
						this.melee.meleeContainerMovement.RotateToObjectTr(playfieldObject.gameObject);
					}
					else
					{
						this.melee.meleeContainerTr.rotation = Quaternion.Euler(0f, 0f, this.gun.FindWeaponAngleGamepad());
					}
					num = this.melee.meleeContainerTr.eulerAngles.z;
					flag2 = true;
				}
			}
			else if (num3 == 4)
			{
				num = this.combat.chargingAngle;
				flag2 = true;
			}
			if (this.isPlayer > 0)
			{
				if (this.interactionHelper.interactionObject != null && !this.interactionHelper.interactingFar && !this.oma.hidden)
				{
					this.melee.meleeContainerMovement.RotateToObjectTr(this.interactionHelper.interactionObject);
					num = this.melee.tr.eulerAngles.z;
					flag2 = true;
				}
				if (this.bitingAgent != null)
				{
					this.melee.meleeContainerMovement.RotateToObjectTr(this.bitingAgent.go);
					num = this.melee.tr.eulerAngles.z;
					flag2 = true;
				}
			}
			if (this.gettingArrestedByAgent != null && this.gettingArrestedByAgent.statusEffects.hasSpecialAbility("Handcuffs"))
			{
				this.melee.meleeContainerMovement.RotateToObjectTr(this.gettingArrestedByAgent.go);
				Vector3 eulerAngles = this.melee.tr.eulerAngles;
				this.melee.tr.eulerAngles = new Vector3(eulerAngles.x, eulerAngles.y, eulerAngles.z + 180f);
				num = this.melee.tr.eulerAngles.z;
				flag2 = true;
				Vector3 eulerAngles2 = this.tr.eulerAngles;
				this.tr.eulerAngles = new Vector3(eulerAngles2.x, eulerAngles2.y, num);
			}
			if (!flag)
			{
				this.playerDir = this.movement.FindAngle8Dir(num);
				if (this.gc.multiplayerMode && flag2)
				{
					string text = this.playerDir;
					if (text != null)
					{
						uint num4 = <PrivateImplementationDetails>.ComputeStringHash(text);
						if (num4 <= 1778557231U)
						{
							if (num4 <= 937851900U)
							{
								if (num4 != 702965234U)
								{
									if (num4 == 937851900U)
									{
										if (text == "NE")
										{
											num2 = 2;
										}
									}
								}
								else if (text == "NW")
								{
									num2 = 8;
								}
							}
							else if (num4 != 1543670565U)
							{
								if (num4 == 1778557231U)
								{
									if (text == "SW")
									{
										num2 = 6;
									}
								}
							}
							else if (text == "SE")
							{
								num2 = 4;
							}
						}
						else if (num4 <= 3406561745U)
						{
							if (num4 != 3222007936U)
							{
								if (num4 == 3406561745U)
								{
									if (text == "N")
									{
										num2 = 1;
									}
								}
							}
							else if (text == "E")
							{
								num2 = 3;
							}
						}
						else if (num4 != 3524005078U)
						{
							if (num4 == 3591115554U)
							{
								if (text == "S")
								{
									num2 = 5;
								}
							}
						}
						else if (text == "W")
						{
							num2 = 7;
						}
					}
				}
			}
			if (this.influenceAngle != num2)
			{
				this.influenceAngle = num2;
			}
			return;
		}
		if (this.melee.attackAnimPlaying)
		{
			this.playerDir = this.movement.FindAngle8Dir(this.melee.meleeContainerTr.eulerAngles.z);
			return;
		}
		if (this.combat.clientBattle && this.hasOpponent && this.oma.combatCanSee)
		{
			if (this.opponent != null)
			{
				this.movement.RotateToObject(this.opponent.go);
				this.playerDir = this.movement.FindAngle8Dir(this.tr.eulerAngles.z);
				this.agentSpriteContainer.rotation = Quaternion.identity;
				this.agentSpriteTransform.rotation = Quaternion.identity;
				this.agentItemColliderTr.rotation = Quaternion.identity;
				if (!this.gc.consoleVersion)
				{
					this.agentMouseBoxTr.rotation = Quaternion.identity;
					return;
				}
			}
		}
		else
		{
			if (this.influenceAngle == 0)
			{
				this.playerDir = this.movement.FindAngle8Dir(this.tr.eulerAngles.z);
				return;
			}
			this.playerDir = this.movement.FindAngleFromByte(this.influenceAngle);
		}
	}

	public override void Interact(Agent otherAgent)
	{
		if (!this.go.activeSelf)
		{
			return;
		}
		base.Interact(otherAgent);
		if (this.relationships.GetRelCode(this.interactingAgent) == relStatus.Annoyed && (this.relationships.GetStrikes(this.interactingAgent) > 1f || !this.gc.serverPlayer) && (this.gang != this.interactingAgent.gangMugging || this.gang == 0) && this.doingMugging != this.interactingAgent.agentID && this.isPlayer == 0 && !this.interactingAgent.statusEffects.hasTrait("Mugger") && !this.interactingAgent.statusEffects.hasTrait("Mugger2"))
		{
			if (this.gc.tileInfo.GetTileData(otherAgent.tr.position).owner != this.ownerID || this.ownerID == 0)
			{
				this.SayDialogue("AnnoyedWontTalk");
				this.gc.audioHandler.Play(this, "AgentAnnoyed");
			}
			base.StopInteraction();
			return;
		}
		otherAgent.statusEffects.TempExitBox();
		otherAgent.statusEffects.RemoveInvisibleLimited();
		if (this.interactingAgent != null)
		{
			base.ShowObjectButtons();
		}
		if (this.interactingAgent != null)
		{
			base.StartCoroutine(this.TemporarilyStop());
		}
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.agentInteractions.DetermineButtons(this, this.interactingAgent, this.buttons, this.buttonsExtra, this.buttonPrices);
	}

	public override void PressedButton(string buttonText)
	{
		this.PressedButton(buttonText, 0);
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		this.agentInteractions.PressedButton(this, this.interactingAgent, buttonText, buttonPrice);
	}

	public IEnumerator TemporarilyStop()
	{
		float originalDrag = this.rb.drag;
		this.rb.drag = 100f;
		yield return null;
		this.rb.drag = originalDrag;
		yield break;
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		return this.agentInteractions.UseItemOnObject(this, this.interactingAgent, item, slotNum, combineType, useOnType);
	}

	public int FindNumFollowing(Agent myAgent)
	{
		int num = 0;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.hasFollowing && agent.following == myAgent && agent.challengedToFightAgent != myAgent)
			{
				num++;
			}
		}
		return num;
	}

	public bool CanCommandAttack(Agent curAgent, Agent otherAgent)
	{
		relStatus relCode = curAgent.relationships.GetRelCode(otherAgent);
		return (!curAgent.mustFlee || curAgent.slaveOwners.Count != 0 || this.zombified) && (curAgent.following == otherAgent && (relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Submissive) && !curAgent.oma.bodyGuarded);
	}

	public int FindNumFollowingCanAttack(Agent myAgent)
	{
		int num = 0;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (this.CanCommandAttack(agent, myAgent))
			{
				num++;
			}
		}
		return num;
	}

	public bool CanCommandStandGuard(Agent curAgent, Agent otherAgent)
	{
		relStatus relCode = curAgent.relationships.GetRelCode(otherAgent);
		return (curAgent.following == otherAgent || curAgent.employer == otherAgent) && (relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Submissive) && !curAgent.oma.bodyGuarded;
	}

	public int FindNumFollowingCanStandGuard(Agent myAgent)
	{
		int num = 0;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (this.CanCommandStandGuard(agent, myAgent))
			{
				num++;
			}
		}
		return num;
	}

	public int FindNumFollowingCanFollow(Agent myAgent)
	{
		int num = 0;
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			agent.relationships.GetRel(myAgent);
			if (agent.employer == myAgent && agent.job == "GoHere")
			{
				num++;
			}
		}
		return num;
	}

	public bool CanShakeDown()
	{
		if (this.oma.shookDown)
		{
			return false;
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.startingChunk == base.startingChunk && agent.ownerID == this.ownerID && agent.ownerID != 255 && agent.ownerID != 99 && this.ownerID != 0 && agent.oma.shookDown)
			{
				return false;
			}
		}
		return !this.gc.loadLevel.LevelContainsMayor() && (((!this.oma.shookDown && this.ownerID != 0) || this.agentName == "DrugDealer") && this.isPlayer == 0 && !this.zombified && !this.dead && this.prisoner == 0 && (this.agentName == "Shopkeeper" || this.agentName == "Bartender" || (this.agentName == "Clerk" && base.startingChunkRealDescription != "DeportationCenter") || this.agentName == "DrugDealer" || this.agentName == "Athlete" || this.agentName == "Slavemaster" || (base.startingChunkRealDescription == "Mall" && this.hasSpecialInvDatabase)));
	}

	public int CalculateDebt()
	{
		int num = this.gc.sessionData.debtAmount[this.isPlayer - 1];
		if (this.statusEffects.hasStatusEffect("InDebt"))
		{
			if (this.statusEffects.hasTrait("CanBorrowMoney"))
			{
				num = (int)((float)num * 1.1f);
			}
			else
			{
				num = (int)((float)num * 1.25f);
			}
		}
		else if (this.statusEffects.hasStatusEffect("InDebt2"))
		{
			if (this.statusEffects.hasTrait("CanBorrowMoney"))
			{
				num = (int)((float)num * 1.2f);
			}
			else
			{
				num = (int)((float)num * 1.5f);
			}
		}
		else if (this.statusEffects.hasStatusEffect("InDebt3"))
		{
			if (this.statusEffects.hasTrait("CanBorrowMoney"))
			{
				num = (int)((float)num * 1.3f);
			}
			else
			{
				num = (int)((float)num * 1.75f);
			}
		}
		return num;
	}

	public override void Damage(PlayfieldObject damagerObject)
	{
		this.Damage(damagerObject, false);
	}

	public override void Damage(PlayfieldObject damagerObject, bool fromClient)
	{
		base.Damage(damagerObject, fromClient);
		int num = base.FindDamage(damagerObject, false, fromClient);
		this.lastDamageVal = num;
		if (num != 9999 && this.gc.levelType != "HomeBase" && !fromClient)
		{
			this.statusEffects.ChangeHealth((float)(-(float)num), damagerObject);
		}
	}

	public void LoadDialogue()
	{
		for (int i = 0; i < 67; i++)
		{
			DialogueType dialogueType = new DialogueType();
			this.gc.sessionDataBig.dialogueTypes.Add(dialogueType);
			switch (i)
			{
			case 0:
				dialogueType.className = "Actor";
				break;
			case 1:
				dialogueType.className = "Alien";
				break;
			case 2:
				dialogueType.className = "Artist";
				break;
			case 3:
				dialogueType.className = "Athlete";
				break;
			case 4:
				dialogueType.className = "Bartender";
				break;
			case 5:
				dialogueType.className = "Bouncer";
				break;
			case 6:
				dialogueType.className = "Businessman";
				break;
			case 7:
				dialogueType.className = "Cannibal";
				break;
			case 8:
				dialogueType.className = "Caveman";
				break;
			case 9:
				dialogueType.className = "Celebrity";
				break;
			case 10:
				dialogueType.className = "Cop";
				break;
			case 11:
				dialogueType.className = "Cop2";
				break;
			case 12:
				dialogueType.className = "Doctor";
				break;
			case 13:
				dialogueType.className = "DrugDealer";
				break;
			case 14:
				dialogueType.className = "Farmer";
				break;
			case 15:
				dialogueType.className = "Firefighter";
				break;
			case 16:
				dialogueType.className = "Gangbanger";
				break;
			case 17:
				dialogueType.className = "GangbangerB";
				break;
			case 18:
				dialogueType.className = "Ghost";
				break;
			case 19:
				dialogueType.className = "Gorilla";
				break;
			case 20:
				dialogueType.className = "Guard";
				break;
			case 21:
				dialogueType.className = "Hacker";
				break;
			case 22:
				dialogueType.className = "Hobo";
				break;
			case 23:
				dialogueType.className = "Janitor";
				break;
			case 24:
				dialogueType.className = "Judge";
				break;
			case 25:
				dialogueType.className = "Lawyer";
				break;
			case 26:
				dialogueType.className = "Magician";
				break;
			case 27:
				dialogueType.className = "Mortician";
				break;
			case 28:
				dialogueType.className = "Musician";
				break;
			case 29:
				dialogueType.className = "OfficeDrone";
				break;
			case 30:
				dialogueType.className = "Pastor";
				break;
			case 31:
				dialogueType.className = "Pimp";
				break;
			case 32:
				dialogueType.className = "Politician";
				break;
			case 33:
				dialogueType.className = "Prostitute";
				break;
			case 34:
				dialogueType.className = "Reporter";
				break;
			case 35:
				dialogueType.className = "Robot";
				break;
			case 36:
				dialogueType.className = "Scientist";
				break;
			case 37:
				dialogueType.className = "Shopkeeper";
				break;
			case 38:
				dialogueType.className = "Slave";
				break;
			case 39:
				dialogueType.className = "Slavemaster";
				break;
			case 40:
				dialogueType.className = "Soldier";
				break;
			case 41:
				dialogueType.className = "Thief";
				break;
			case 42:
				dialogueType.className = "Vampire";
				break;
			case 43:
				dialogueType.className = "Worker";
				break;
			case 44:
				dialogueType.className = "Zombie";
				break;
			case 45:
				dialogueType.className = "Wrestler";
				break;
			case 46:
				dialogueType.className = "ShapeShifter";
				break;
			case 47:
				dialogueType.className = "Assassin";
				break;
			case 48:
				dialogueType.className = "Comedian";
				break;
			case 49:
				dialogueType.className = "Werewolf";
				break;
			case 50:
				dialogueType.className = "WerewolfB";
				break;
			case 51:
				dialogueType.className = "ResistanceLeader";
				break;
			case 52:
				dialogueType.className = "UpperCruster";
				break;
			case 53:
				dialogueType.className = "Mafia";
				break;
			case 54:
				dialogueType.className = "Clerk";
				break;
			case 55:
				dialogueType.className = "ButlerBot";
				break;
			case 56:
				dialogueType.className = "CopBot";
				break;
			case 57:
				dialogueType.className = "Cultist";
				break;
			case 58:
				dialogueType.className = "Mayor";
				break;
			case 59:
				dialogueType.className = "Guard2";
				break;
			case 60:
				dialogueType.className = "Generic";
				break;
			case 61:
				dialogueType.className = "RobotPlayer";
				break;
			case 62:
				dialogueType.className = "Courier";
				break;
			case 63:
				dialogueType.className = "MechPilot";
				break;
			case 64:
				dialogueType.className = "MechFilled";
				break;
			case 65:
				dialogueType.className = "MechEmpty";
				break;
			case 66:
				dialogueType.className = "Demolitionist";
				break;
			}
			this.RefreshDialogue(dialogueType, "StartBattle");
			this.RefreshDialogue(dialogueType, "FleeBattle");
			this.RefreshDialogue(dialogueType, "FleeDanger");
			this.RefreshDialogue(dialogueType, "Interact");
			this.RefreshDialogue(dialogueType, "InteractB");
			this.RefreshDialogue(dialogueType, "InteractC");
			this.RefreshDialogue(dialogueType, "InteractHB");
			this.RefreshDialogue(dialogueType, "NoiseReact");
			this.RefreshDialogue(dialogueType, "Idle");
		}
	}

	public void RefreshDialogue(DialogueType myDialogueClass, string dialogueTypeName)
	{
		List<string> list = new List<string>();
		if (dialogueTypeName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(dialogueTypeName);
			if (num <= 814631767U)
			{
				if (num <= 773518099U)
				{
					if (num != 506378735U)
					{
						if (num == 773518099U)
						{
							if (dialogueTypeName == "FleeBattle")
							{
								list = myDialogueClass.dialogueFleeBattle;
							}
						}
					}
					else if (dialogueTypeName == "Interact")
					{
						list = myDialogueClass.dialogueInteract;
					}
				}
				else if (num != 797854148U)
				{
					if (num == 814631767U)
					{
						if (dialogueTypeName == "InteractB")
						{
							list = myDialogueClass.dialogueInteractB;
						}
					}
				}
				else if (dialogueTypeName == "InteractC")
				{
					list = myDialogueClass.dialogueInteractC;
				}
			}
			else if (num <= 1168775091U)
			{
				if (num != 1148330256U)
				{
					if (num == 1168775091U)
					{
						if (dialogueTypeName == "Idle")
						{
							list = myDialogueClass.dialogueIdle;
						}
					}
				}
				else if (dialogueTypeName == "NoiseReact")
				{
					list = myDialogueClass.dialogueNoiseReact;
				}
			}
			else if (num != 2093736698U)
			{
				if (num != 2767280613U)
				{
					if (num == 2989652141U)
					{
						if (dialogueTypeName == "StartBattle")
						{
							list = myDialogueClass.dialogueStartBattle;
						}
					}
				}
				else if (dialogueTypeName == "InteractHB")
				{
					list = myDialogueClass.dialogueInteractHB;
				}
			}
			else if (dialogueTypeName == "FleeDanger")
			{
				list = myDialogueClass.dialogueFleeDanger;
			}
		}
		for (int i = 1; i < 10; i++)
		{
			string name = this.gc.nameDB.GetName(string.Concat(new string[]
			{
				myDialogueClass.className,
				"_",
				dialogueTypeName,
				"_",
				i.ToString()
			}), "Dialogue");
			if (name != "E_NoDialog")
			{
				list.Add(name);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			string text = list[j];
			int num2 = global::UnityEngine.Random.Range(j, list.Count);
			list[j] = list[num2];
			list[num2] = text;
		}
	}

	public string SayDialogue(string type)
	{
		return this.SayDialogue(false, type, false, NetworkInstanceId.Invalid);
	}

	public string SayDialogue(bool playerSayToAll, string type)
	{
		return this.SayDialogue(playerSayToAll, type, false, NetworkInstanceId.Invalid);
	}

	public string SayDialogue(string type, bool importantText)
	{
		return this.SayDialogue(false, type, importantText, NetworkInstanceId.Invalid);
	}

	public string SayDialogue(string type, bool importantText, NetworkInstanceId myNetID)
	{
		return this.SayDialogue(false, type, importantText, myNetID);
	}

	public string SayDialogue(bool playerSayToAll, string type, bool importantText)
	{
		return this.SayDialogue(playerSayToAll, type, importantText, NetworkInstanceId.Invalid);
	}

	public string SayDialogue(bool playerSayToAll, string type, bool importantText, NetworkInstanceId myNetID)
	{
		DialogueType dialogueType = null;
		for (int i = 0; i < this.gc.sessionDataBig.dialogueTypes.Count; i++)
		{
			DialogueType dialogueType2 = this.gc.sessionDataBig.dialogueTypes[i];
			if (dialogueType2.className == this.agentName)
			{
				dialogueType = dialogueType2;
				break;
			}
		}
		if (this.slaveOwners.Count > 0 && type.Contains("Interact"))
		{
			type = "SlaveInteraction";
		}
		if (type.Contains("Teleport") && this.agentName == "WerewolfB")
		{
			type = "CantInteract";
		}
		List<string> list = new List<string>();
		bool flag = false;
		bool flag2 = true;
		bool flag3 = true;
		string text = "";
		if ((this.agentName == "Custom" || this.agentName == "Playerr" || this.frozen) && this.isPlayer == 0 && !type.Contains("Joke") && !type.Contains("Laugh"))
		{
			flag2 = false;
			flag3 = false;
		}
		else if (type != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
			if (num <= 814631767U)
			{
				if (num <= 773518099U)
				{
					if (num != 506378735U)
					{
						if (num == 773518099U)
						{
							if (type == "FleeBattle")
							{
								int num2 = 20;
								if (list.Count == 0)
								{
									for (int j = 0; j < this.gc.sessionDataBig.dialogueTypes.Count; j++)
									{
										DialogueType dialogueType2 = this.gc.sessionDataBig.dialogueTypes[j];
										if (dialogueType2.className == "Generic")
										{
											dialogueType = dialogueType2;
											num2 = 10;
											break;
										}
									}
								}
								if (this.gc.percentChance(num2) && this.gc.levelType != "Tutorial")
								{
									list = dialogueType.dialogueFleeBattle;
								}
								else
								{
									flag2 = false;
								}
								flag = true;
							}
						}
					}
					else if (type == "Interact")
					{
						list = dialogueType.dialogueInteract;
						flag = true;
					}
				}
				else if (num != 797854148U)
				{
					if (num == 814631767U)
					{
						if (type == "InteractB")
						{
							list = dialogueType.dialogueInteractB;
							flag = true;
						}
					}
				}
				else if (type == "InteractC")
				{
					list = dialogueType.dialogueInteractC;
					flag = true;
				}
			}
			else if (num <= 1168775091U)
			{
				if (num != 1148330256U)
				{
					if (num == 1168775091U)
					{
						if (type == "Idle")
						{
							list = dialogueType.dialogueIdle;
							flag = true;
						}
					}
				}
				else if (type == "NoiseReact")
				{
					if (this.gc.percentChance(20))
					{
						list = dialogueType.dialogueNoiseReact;
					}
					else
					{
						flag2 = false;
					}
					flag = true;
				}
			}
			else if (num != 2093736698U)
			{
				if (num != 2767280613U)
				{
					if (num == 2989652141U)
					{
						if (type == "StartBattle")
						{
							if (this.gc.percentChance(20) && this.gc.levelType != "Tutorial")
							{
								list = dialogueType.dialogueStartBattle;
							}
							else
							{
								flag2 = false;
							}
							flag = true;
						}
					}
				}
				else if (type == "InteractHB")
				{
					list = dialogueType.dialogueInteractHB;
					flag = true;
				}
			}
			else if (type == "FleeDanger")
			{
				if (this.gc.percentChance(20))
				{
					list = dialogueType.dialogueFleeDanger;
				}
				else
				{
					flag2 = false;
				}
				flag = true;
			}
		}
		bool flag4 = true;
		if (this.isPlayer == 0 && this.statusEffects.hasTrait("CantSpeakEnglish") && !this.gc.ending.enabled)
		{
			flag4 = false;
			if (this.CanUnderstandEachOther(this.gc.playerAgent, true, false))
			{
				flag4 = true;
			}
			if (!flag4 && (this.gc.coopMode || this.gc.fourPlayerMode))
			{
				if (this.CanUnderstandEachOther(this.gc.playerAgent2, true, false))
				{
					flag4 = true;
				}
				if (this.gc.fourPlayerMode)
				{
					if (this.CanUnderstandEachOther(this.gc.playerAgent3, true, false))
					{
						flag4 = true;
					}
					else if (this.CanUnderstandEachOther(this.gc.playerAgent4, true, false))
					{
						flag4 = true;
					}
				}
			}
		}
		if (this.oma.mindControlled)
		{
			string text2 = this.gc.nameDB.GetName(this.gc.Choose<string>("NA_MindControlInteract", "NA_MindControlInteract2", Array.Empty<string>()), "Dialogue");
			text = text2;
			this.Say(text2, importantText);
		}
		else if (!flag4 && flag3 && flag2)
		{
			string text2 = this.gc.nameDB.GetName(this.agentName + "_NonEnglish", "Dialogue");
			text = text2;
			this.Say(text2, importantText);
		}
		else if (list.Count > 0 && flag2 && flag3)
		{
			int num3 = global::UnityEngine.Random.Range(0, list.Count - 1);
			string text2 = list[num3];
			list.Remove(text2);
			if (list.Count == 0)
			{
				this.RefreshDialogue(dialogueType, type);
			}
			text = text2;
			this.Say(text2, importantText);
		}
		else if (!flag && flag3)
		{
			string text2 = this.gc.nameDB.GetName(this.agentName + "_" + type, "Dialogue");
			if (text2 != "E_NoDialog")
			{
				text = text2;
				this.Say(text2, importantText);
			}
			else
			{
				text2 = this.gc.nameDB.GetName("NA_" + type, "Dialogue");
				if (text2 != "E_NoDialog")
				{
					text = text2;
					this.Say(text2, importantText);
				}
				else
				{
					text = "E_" + type;
					this.Say("E_" + type, importantText);
				}
			}
		}
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && ((this.isPlayer == 0 && !this.gc.cinematic) || playerSayToAll))
			{
				if (myNetID == NetworkInstanceId.Invalid)
				{
					myNetID = this.gc.playerAgent.objectNetID;
				}
				this.objectMult.CallRpcSayDialogue(type, importantText, myNetID);
			}
			else if (myNetID == NetworkInstanceId.Invalid && !this.gc.serverPlayer && ((this.isPlayer == 0 && !this.gc.cinematic) || playerSayToAll))
			{
				this.gc.playerAgent.objectMult.CallCmdSayDialogue(type, importantText, this.objectNetID);
			}
		}
		return text;
	}

	public bool SomeoneSaying(string myMessage)
	{
		List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
		for (int i = 0; i < activeBrainAgentList.Count; i++)
		{
			Agent agent = activeBrainAgentList[i];
			if (agent.hasTalkText && agent.startingChunk == base.startingChunk && agent.ownerID == this.ownerID && (this.ownerID != 0 || myMessage == "MugMayor") && myMessage != null)
			{
				if (!(myMessage == "AnnoyedGetOut"))
				{
					if (!(myMessage == "Strike1"))
					{
						if (!(myMessage == "Strike2"))
						{
							if (!(myMessage == "Strike2Owner"))
							{
								if (myMessage == "MugMayor")
								{
									if (agent.talkText.myText.text == agent.mugMayor)
									{
										return true;
									}
								}
							}
							else if (agent.talkText.myText.text != agent.strike2Owner)
							{
								return true;
							}
						}
						else if (agent.talkText.myText.text != agent.strike2)
						{
							return true;
						}
					}
					else if (agent.talkText.myText.text != agent.strike1)
					{
						return true;
					}
				}
				else if (agent.talkText.myText.text != agent.annoyedGetOut)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void Say(string myMessage)
	{
		this.Say(myMessage, false);
	}

	public void Say(string myMessage, bool importantText)
	{
		if (!this.dead || myMessage == "")
		{
			this.gc.spawnerMain.SpawnTalkText(this, myMessage, importantText);
			if (this.gc.multiplayerMode && myMessage == "" && (this.gc.serverPlayer && this.isPlayer == 0 && importantText))
			{
				this.objectMult.CallRpcSay("", importantText);
			}
		}
	}

	public bool CanUnderstandEachOther(Agent otherAgent, bool nonEnglishSpeakingCheck, bool okIfQuestGiver)
	{
		if (this.gc.levelType == "HomeBase" || this.gc.ending.enabled)
		{
			return true;
		}
		if (this.oma.bodyGuarded && otherAgent.statusEffects.hasTrait("Bodyguard") && this.employer == otherAgent && this.dead && !this.resurrect)
		{
			return true;
		}
		if (this.mechEmpty || otherAgent.mechEmpty)
		{
			return true;
		}
		if (this.statusEffects.hasStatusEffect("HearingBlocked"))
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (this.statusEffects.hasTrait("CantSpeakEnglish"))
		{
			flag2 = true;
		}
		else if (otherAgent.statusEffects.hasTrait("CantSpeakEnglish"))
		{
			flag3 = true;
		}
		if (nonEnglishSpeakingCheck && flag2)
		{
			flag = true;
		}
		else if (!nonEnglishSpeakingCheck && (flag2 || flag3))
		{
			flag = true;
		}
		return !flag || this.statusEffects.hasTrait("CanSpeakAllLanguages") || otherAgent.statusEffects.hasTrait("CanSpeakAllLanguages") || this.inventory.HasItem("Translator") || otherAgent.inventory.HasItem("Translator") || (this.agentName == "Gorilla" && otherAgent.agentName == "Gorilla") || (this.agentName == "Alien" && otherAgent.agentName == "Alien") || (this.agentName == "Zombie" && otherAgent.agentName == "Zombie") || (this.zombified && otherAgent.zombified) || (this.agentName == "WerewolfB" && otherAgent.agentName == "WerewolfB") || (this.agentName == "Custom" && otherAgent.agentName == "Custom" && this.agentRealName == otherAgent.agentRealName) || this.oma.mindControlled || otherAgent.oma.mindControlled || this.copBotAccosting == otherAgent.agentID || otherAgent.copBotAccosting == this.agentID || (this.isPlayer != 0 && otherAgent.isPlayer != 0) || (otherAgent.questGiverQuest != null && okIfQuestGiver) || (otherAgent.questEnderQuest != null && okIfQuestGiver) || (this.questGiverQuest != null && okIfQuestGiver) || (this.questEnderQuest != null && okIfQuestGiver);
	}

	public bool CanHaveMoreFollowers(bool sayCantJoin)
	{
		return this.CanHaveMoreFollowers(sayCantJoin, false, false);
	}

	public bool CanHaveMoreFollowers(bool sayCantJoin, bool atLeastOne)
	{
		return this.CanHaveMoreFollowers(sayCantJoin, atLeastOne, false);
	}

	public bool CanHaveMoreFollowers(bool sayCantJoin, bool atLeastOne, bool swappingFollowers)
	{
		bool flag = false;
		int num = this.FindNumFollowing(this);
		if (swappingFollowers)
		{
			if (this.statusEffects.hasTrait("MoreFollowers") && num < 4)
			{
				flag = true;
			}
			else if (this.statusEffects.hasTrait("ZombieArmy") && num < 6)
			{
				flag = true;
			}
			else if (this.statusEffects.hasTrait("NoFollowers") && !atLeastOne)
			{
				flag = false;
			}
			else if (num < 2)
			{
				flag = true;
			}
		}
		else if (this.statusEffects.hasTrait("MoreFollowers") && num < 3)
		{
			flag = true;
		}
		else if (this.statusEffects.hasTrait("ZombieArmy") && num < 5)
		{
			flag = true;
		}
		else if (this.statusEffects.hasTrait("NoFollowers") && !atLeastOne)
		{
			flag = false;
		}
		else if (num < 1)
		{
			flag = true;
		}
		if (sayCantJoin && !flag)
		{
			this.SayDialogue("TooManyFollowers");
		}
		return flag;
	}

	public IEnumerator DisplayPlayerIndicator(float displayTime)
	{
		if (!this.finishedLevel && this.isPlayer > 0 && this.localPlayer)
		{
			this.playerIndicator.GetComponent<CanvasGroup>().alpha = 1f;
			this.playerIndicator.animator.enabled = true;
			this.playerIndicator.lerpAmount = this.playerIndicator.standardLerp;
			if (this.gc.multiplayerMode)
			{
				if (this.ghost || this.KnockedOut())
				{
					this.playerIndicator.myText.text = this.gc.nameDB.GetName("PlayerMultRevive", "Interface");
				}
			}
			else if (this.gc.coopMode)
			{
				if (this.isPlayer == 1)
				{
					if (this.ghost || this.KnockedOut())
					{
						this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player2Revive", "Interface");
					}
					else
					{
						this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player1", "Interface");
					}
				}
				else if (this.ghost || this.KnockedOut())
				{
					this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player1Revive", "Interface");
				}
				else
				{
					this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player2", "Interface");
				}
			}
			else if (this.gc.fourPlayerMode)
			{
				if (this.ghost || this.KnockedOut())
				{
					this.playerIndicator.myText.text = this.gc.nameDB.GetName("PlayerMultRevive", "Interface");
				}
				else
				{
					if (this.isPlayer == 1)
					{
						this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player1", "Interface");
					}
					if (this.isPlayer == 2)
					{
						this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player2", "Interface");
					}
					if (this.isPlayer == 3)
					{
						this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player3", "Interface");
					}
					if (this.isPlayer == 4)
					{
						this.playerIndicator.myText.text = this.gc.nameDB.GetName("Player4", "Interface");
					}
				}
			}
			yield return new WaitForSeconds(displayTime);
			if ((!this.gc.coopMode && !this.gc.fourPlayerMode) || !this.teleporting)
			{
				this.playerIndicator.GetComponent<CanvasGroup>().alpha = 0f;
				this.playerIndicator.animator.enabled = false;
			}
		}
		yield break;
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myAction);
			if (num <= 2275350455U)
			{
				if (num <= 1385255245U)
				{
					if (num <= 602768305U)
					{
						if (num <= 213452872U)
						{
							if (num <= 146582489U)
							{
								if (num != 58830611U)
								{
									if (num != 76147087U)
									{
										if (num == 146582489U)
										{
											if (myAction == "ArrestAgent")
											{
												this.agentInteractions.ArrestAgent(this);
											}
										}
									}
									else if (myAction == "PayBackDebt")
									{
										this.agentInteractions.PayBackDebt(this, causerAgent);
									}
								}
								else if (myAction == "PayOutFight")
								{
									this.agentInteractions.PayOutFight(this, causerAgent);
								}
							}
							else if (num != 151015598U)
							{
								if (num != 206742820U)
								{
									if (num == 213452872U)
									{
										if (myAction == "BouncerTurnOffLaserEmitter")
										{
											this.agentInteractions.BouncerTurnOffLaserEmitter(this, causerAgent, true);
										}
									}
								}
								else if (myAction == "BorrowMoney")
								{
									this.agentInteractions.BorrowMoney(this, causerAgent);
								}
							}
							else if (myAction == "PayCops")
							{
								this.agentInteractions.PayCops(this, causerAgent);
							}
						}
						else if (num <= 330101202U)
						{
							if (num != 215504467U)
							{
								if (num != 235534485U)
								{
									if (num == 330101202U)
									{
										if (myAction == "BribeMayorBadgeMoney")
										{
											this.agentInteractions.BribeMayorBadgeMoney(this, causerAgent);
										}
									}
								}
								else if (myAction == "MugWeapons")
								{
									this.agentInteractions.MugWeapons(this, causerAgent);
								}
							}
							else if (myAction == "LockpickDoor")
							{
								this.agentInteractions.LockpickDoor(this, causerAgent, extraObject);
							}
						}
						else if (num != 510575147U)
						{
							if (num != 573792774U)
							{
								if (num == 602768305U)
								{
									if (myAction == "BlowUpHelmet")
									{
										this.agentInteractions.BlowUpHelmet(this, causerAgent);
									}
								}
							}
							else if (myAction == "ThreatenMoney")
							{
								this.agentInteractions.ThreatenMoney(this, causerAgent);
							}
						}
						else if (myAction == "SuccessfulBribe")
						{
							this.agentInteractions.SuccessfulBribe(this, causerAgent);
						}
					}
					else if (num <= 1058165052U)
					{
						if (num <= 716936589U)
						{
							if (num != 687297315U)
							{
								if (num != 703927803U)
								{
									if (num == 716936589U)
									{
										if (myAction == "OfferOfficeDrone")
										{
											this.agentInteractions.OfferOfficeDrone(this, causerAgent);
										}
									}
								}
								else if (myAction == "FundResearch")
								{
									this.agentInteractions.FundResearch(this, causerAgent);
								}
							}
							else if (myAction == "GetCourierPackageBroken")
							{
								this.agentInteractions.GetCourierPackage(this, causerAgent, (int)extraFloat, true);
							}
						}
						else if (num != 764661946U)
						{
							if (num != 910243265U)
							{
								if (num == 1058165052U)
								{
									if (myAction == "UseAmmoStealer2")
									{
										this.agentInteractions.UseAmmoStealer2(this, causerAgent, extraFloat);
									}
								}
							}
							else if (myAction == "BuyRound")
							{
								this.agentInteractions.BuyRound(this, causerAgent);
							}
						}
						else if (myAction == "BribeMayorBadge")
						{
							this.agentInteractions.BribeMayorBadge(this, causerAgent);
						}
					}
					else if (num <= 1316904851U)
					{
						if (num != 1093081518U)
						{
							if (num != 1130234317U)
							{
								if (num == 1316904851U)
								{
									if (myAction == "ChallengeToFight")
									{
										this.agentInteractions.ChallengeToFight(this, causerAgent);
									}
								}
							}
							else if (myAction == "PlayBadMusic")
							{
								this.agentInteractions.PlayBadMusic(this, causerAgent);
							}
						}
						else if (myAction == "FinishedRemovingSlaveHelmet")
						{
							this.agentInteractions.FinishedRemovingSlaveHelmet(this, causerAgent);
						}
					}
					else if (num != 1344315147U)
					{
						if (num != 1375682625U)
						{
							if (num == 1385255245U)
							{
								if (myAction == "MugID")
								{
									this.agentInteractions.MugID(this, causerAgent);
								}
							}
						}
						else if (myAction == "BuySafeCombination")
						{
							this.agentInteractions.BuySafeCombination(this, causerAgent);
						}
					}
					else if (myAction == "PromoteMeToSupercop")
					{
						this.agentInteractions.PromoteMeToSupercop(this, causerAgent);
					}
				}
				else if (num <= 1686336489U)
				{
					if (num <= 1530156108U)
					{
						if (num <= 1444616178U)
						{
							if (num != 1412054123U)
							{
								if (num != 1438416630U)
								{
									if (num == 1444616178U)
									{
										if (myAction == "CancelArrest")
										{
											this.agentInteractions.CancelArrest(this);
										}
									}
								}
								else if (myAction == "UseHaterator")
								{
									this.agentInteractions.UseHaterator(this, causerAgent);
								}
							}
							else if (myAction == "MayorGiveHat")
							{
								this.agentInteractions.MayorGiveHat(this, causerAgent);
							}
						}
						else if (num != 1446802172U)
						{
							if (num != 1492995556U)
							{
								if (num == 1530156108U)
								{
									if (myAction == "BecomeUpperCruster")
									{
										this.agentInteractions.BecomeUpperCruster(this, causerAgent);
									}
								}
							}
							else if (myAction == "HireAsProtection")
							{
								this.agentInteractions.HireAsProtection(this, causerAgent);
							}
						}
						else if (myAction == "YouCanGo")
						{
							this.agentInteractions.YouCanGo(this, causerAgent);
						}
					}
					else if (num <= 1623653705U)
					{
						if (num != 1570366073U)
						{
							if (num != 1586108822U)
							{
								if (num == 1623653705U)
								{
									if (myAction == "OfferDrink")
									{
										this.agentInteractions.OfferDrink(this, extraString, causerAgent);
									}
								}
							}
							else if (myAction == "GiveMeSafeCombination")
							{
								this.agentInteractions.GiveMeSafeCombination(this, causerAgent);
							}
						}
						else if (myAction == "CureAddiction")
						{
							this.agentInteractions.CureAddiction(this, causerAgent);
						}
					}
					else if (num != 1658030386U)
					{
						if (num != 1680350057U)
						{
							if (num == 1686336489U)
							{
								if (myAction == "SecurityBeamRemoveThenSpawnParticles")
								{
									this.agentSecurityBeams.RemoveThenSpawnParticles(extraString);
								}
							}
						}
						else if (myAction == "BuyKeyAndSafeCombination")
						{
							this.agentInteractions.BuyKeyAndSafeCombination(this, causerAgent);
						}
					}
					else if (myAction == "GetCourierPackage")
					{
						this.agentInteractions.GetCourierPackage(this, causerAgent, (int)extraFloat, false);
					}
				}
				else if (num <= 2041799823U)
				{
					if (num <= 1920680873U)
					{
						if (num != 1717202880U)
						{
							if (num != 1732432986U)
							{
								if (num == 1920680873U)
								{
									if (myAction == "AskLeaveTown")
									{
										this.agentInteractions.AskLeaveTown(this, causerAgent);
									}
								}
							}
							else if (myAction == "EnslaveAgent")
							{
								this.agentInteractions.EnslaveAgent(this);
							}
						}
						else if (myAction == "RemoveSlaveHelmetHack")
						{
							this.agentInteractions.RemoveSlaveHelmetHack(this, causerAgent);
						}
					}
					else if (num != 1930137655U)
					{
						if (num != 2003513967U)
						{
							if (num == 2041799823U)
							{
								if (myAction == "SecurityBeamRemoveParticles")
								{
									this.agentSecurityBeams.RemoveParticles(true, false);
								}
							}
						}
						else if (myAction == "CancelEnslave")
						{
							this.agentInteractions.CancelEnslave(this);
						}
					}
					else if (myAction == "DeliverPackageBroken")
					{
						this.agentInteractions.DeliverPackageBroken(this, causerAgent);
					}
				}
				else if (num <= 2146114034U)
				{
					if (num != 2099211638U)
					{
						if (num != 2117926449U)
						{
							if (num == 2146114034U)
							{
								if (myAction == "PutMoneyTowardHome")
								{
									this.agentInteractions.PutMoneyTowardHome(this, causerAgent);
								}
							}
						}
						else if (myAction == "ReviveBodyguard")
						{
							this.agentInteractions.ReviveBodyguard(this, causerAgent);
						}
					}
					else if (myAction == "SignUpToFight")
					{
						this.agentInteractions.SignUpToFight(this, causerAgent);
					}
				}
				else if (num <= 2169001998U)
				{
					if (num != 2150409664U)
					{
						if (num == 2169001998U)
						{
							if (myAction == "BouncerTurnOffLaserEmitter2")
							{
								this.agentInteractions.BouncerTurnOffLaserEmitter(this, causerAgent, false);
							}
						}
					}
					else if (myAction == "ElectionBribe")
					{
						this.agentInteractions.ElectionBribe(this, causerAgent);
					}
				}
				else if (num != 2188492377U)
				{
					if (num == 2275350455U)
					{
						if (myAction == "AskMayorHat")
						{
							this.agentInteractions.AskMayorHat(this, causerAgent);
						}
					}
				}
				else if (myAction == "BribeMayorElevator")
				{
					this.agentInteractions.BribeMayorElevator(this, causerAgent);
				}
			}
			else if (num <= 3347234790U)
			{
				if (num <= 2659803215U)
				{
					if (num <= 2384754885U)
					{
						if (num <= 2303787001U)
						{
							if (num != 2293838290U)
							{
								if (num != 2299462713U)
								{
									if (num == 2303787001U)
									{
										if (myAction == "AdministerTreatment")
										{
											this.agentInteractions.AdministerTreatment(this, causerAgent);
										}
									}
								}
								else if (myAction == "GiveMeKey")
								{
									this.agentInteractions.GiveMeKey(this, causerAgent);
								}
							}
							else if (myAction == "UseBodySwapper")
							{
								this.agentInteractions.UseBodySwapper(this, causerAgent);
							}
						}
						else if (num != 2341528400U)
						{
							if (num != 2381796613U)
							{
								if (num == 2384754885U)
								{
									if (myAction == "RunForOffice")
									{
										this.agentInteractions.RunForOffice(this, causerAgent, (int)extraFloat);
									}
								}
							}
							else if (myAction == "ThreatenLeaveTown")
							{
								this.agentInteractions.ThreatenLeaveTown(this, causerAgent);
							}
						}
						else if (myAction == "AlignWithMe")
						{
							this.agentInteractions.AlignWithMe(this, causerAgent);
						}
					}
					else if (num <= 2501219290U)
					{
						if (num != 2459380434U)
						{
							if (num != 2476770004U)
							{
								if (num == 2501219290U)
								{
									if (myAction == "ThreatenMayor")
									{
										this.agentInteractions.ThreatenMayor(this, causerAgent);
									}
								}
							}
							else if (myAction == "MugMoney")
							{
								this.agentInteractions.MugMoney(this, causerAgent);
							}
						}
						else if (myAction == "UseHypnotizer")
						{
							this.agentInteractions.UseHypnotizer(this, causerAgent);
						}
					}
					else if (num != 2506527965U)
					{
						if (num != 2604343329U)
						{
							if (num == 2659803215U)
							{
								if (myAction == "MugDrugsAlcohol")
								{
									this.agentInteractions.MugDrugsAlcohol(this, causerAgent);
								}
							}
						}
						else if (myAction == "FinishedHackingSlave")
						{
							this.agentInteractions.FinishedHackingSlave(this, causerAgent);
						}
					}
					else if (myAction == "ThreatenKey")
					{
						this.agentInteractions.ThreatenKey(this, causerAgent);
					}
				}
				else if (num <= 3057274387U)
				{
					if (num <= 2773602337U)
					{
						if (num != 2704866867U)
						{
							if (num != 2750971552U)
							{
								if (num == 2773602337U)
								{
									if (myAction == "AllFollow")
									{
										this.agentInteractions.AllFollow(this, causerAgent);
									}
								}
							}
							else if (myAction == "UseHypnotizer2")
							{
								this.agentInteractions.UseHypnotizer2(this, causerAgent);
							}
						}
						else if (myAction == "GiveMeQuestItem")
						{
							this.agentInteractions.GiveMeQuestItem(this, causerAgent);
						}
					}
					else if (num != 2800833891U)
					{
						if (num != 2878408337U)
						{
							if (num == 3057274387U)
							{
								if (myAction == "YoureFree")
								{
									this.agentInteractions.YoureFree(this, causerAgent);
								}
							}
						}
						else if (myAction == "ThreatenMayorBadge")
						{
							this.agentInteractions.ThreatenMayorBadge(this, causerAgent);
						}
					}
					else if (myAction == "MugSlave")
					{
						this.agentInteractions.MugSlave(this, causerAgent);
					}
				}
				else if (num <= 3149338788U)
				{
					if (num != 3065545818U)
					{
						if (num != 3076290807U)
						{
							if (num == 3149338788U)
							{
								if (myAction == "PayOutFightClient")
								{
									this.agentInteractions.PayOutFightClient(this, causerAgent);
								}
							}
						}
						else if (myAction == "BribeQuestMoney")
						{
							this.agentInteractions.BribeQuestMoney(this, causerAgent);
						}
					}
					else if (myAction == "HireUnofficially")
					{
						this.agentInteractions.HireUnofficially(this, causerAgent);
					}
				}
				else if (num != 3153287644U)
				{
					if (num != 3193117874U)
					{
						if (num == 3347234790U)
						{
							if (myAction == "Threaten")
							{
								this.agentInteractions.Threaten(this, causerAgent);
							}
						}
					}
					else if (myAction == "BuyKey")
					{
						this.agentInteractions.BuyKey(this, causerAgent);
					}
				}
				else if (myAction == "HackSomething")
				{
					this.agentInteractions.HackSomething(this, causerAgent, extraObject);
				}
			}
			else if (num <= 3816709139U)
			{
				if (num <= 3605281887U)
				{
					if (num <= 3436074226U)
					{
						if (num != 3359758014U)
						{
							if (num != 3365878950U)
							{
								if (num == 3436074226U)
								{
									if (myAction == "SecurityBeamSpawnParticles")
									{
										this.agentSecurityBeams.SpawnParticles(false);
									}
								}
							}
							else if (myAction == "GiveMeKeyAndSafeCombination")
							{
								this.agentInteractions.GiveMeKeyAndSafeCombination(this, causerAgent);
							}
						}
						else if (myAction == "TieSlaveHelmetToRemote")
						{
							this.agentInteractions.TieSlaveHelmetToRemote(this, causerAgent, extraFloat);
						}
					}
					else if (num != 3451063366U)
					{
						if (num != 3571620082U)
						{
							if (num == 3605281887U)
							{
								if (myAction == "GuardSequence")
								{
									this.agentInteractions.GuardSequence(this, causerAgent);
								}
							}
						}
						else if (myAction == "BribeCops")
						{
							this.agentInteractions.BribeCops(this, causerAgent);
						}
					}
					else if (myAction == "AlignWithMeAndFriends")
					{
						this.agentInteractions.AlignWithMeAndFriends(this, causerAgent, true, false);
					}
				}
				else if (num <= 3700742558U)
				{
					if (num != 3638095818U)
					{
						if (num != 3655108837U)
						{
							if (num == 3700742558U)
							{
								if (myAction == "BribeQuestItem")
								{
									this.agentInteractions.BribeQuestItem(this, causerAgent);
								}
							}
						}
						else if (myAction == "GiveMeMayorBadge")
						{
							this.agentInteractions.GiveMeMayorBadge(this, causerAgent);
						}
					}
					else if (myAction == "ThreatenKeyAndSafeCombination")
					{
						this.agentInteractions.ThreatenKeyAndSafeCombination(this, causerAgent);
					}
				}
				else if (num != 3748103216U)
				{
					if (num != 3801618276U)
					{
						if (num == 3816709139U)
						{
							if (myAction == "FinishedHackingKillerRobot")
							{
								this.agentInteractions.FinishedHackingKillerRobot(this, causerAgent);
							}
						}
					}
					else if (myAction == "PlayMayorEvidence")
					{
						this.agentInteractions.PlayMayorEvidence(this, causerAgent);
					}
				}
				else if (myAction == "LaptopHack")
				{
					this.agentInteractions.LaptopHack(this, causerAgent);
				}
			}
			else if (num <= 4085630313U)
			{
				if (num <= 4054394295U)
				{
					if (num != 3892614862U)
					{
						if (num != 3988943180U)
						{
							if (num == 4054394295U)
							{
								if (myAction == "UseWalkieTalkie")
								{
									this.agentInteractions.UseWalkieTalkie(this, causerAgent);
								}
							}
						}
						else if (myAction == "TransfuseBlood")
						{
							this.agentInteractions.TransfuseBlood(this, causerAgent, (int)extraFloat);
						}
					}
					else if (myAction == "GetSlave")
					{
						this.agentInteractions.GetSlave(this, causerAgent);
					}
				}
				else if (num != 4067749446U)
				{
					if (num != 4079417995U)
					{
						if (num == 4085630313U)
						{
							if (myAction == "RobotEnrage")
							{
								this.agentInteractions.RobotEnrage(this, causerAgent);
							}
						}
					}
					else if (myAction == "HackingToolHack")
					{
						this.agentInteractions.HackingToolHack(this, causerAgent);
					}
				}
				else if (myAction == "GetElectionResults")
				{
					this.agentInteractions.GetElectionResults(this, causerAgent);
				}
			}
			else if (num <= 4195122949U)
			{
				if (num != 4091368102U)
				{
					if (num != 4110524401U)
					{
						if (num == 4195122949U)
						{
							if (myAction == "Shakedown")
							{
								this.agentInteractions.Shakedown(this, causerAgent);
							}
						}
					}
					else if (myAction == "TamperRobotAim")
					{
						this.agentInteractions.TamperRobotAim(this, causerAgent);
					}
				}
				else if (myAction == "FollowMe")
				{
					this.agentInteractions.FollowMe(this, causerAgent);
				}
			}
			else if (num <= 4203570098U)
			{
				if (num != 4198178662U)
				{
					if (num == 4203570098U)
					{
						if (myAction == "ThreatenSafeCombination")
						{
							this.agentInteractions.ThreatenSafeCombination(this, causerAgent);
						}
					}
				}
				else if (myAction == "UseAmmoStealer")
				{
					this.agentInteractions.UseAmmoStealer(this, causerAgent);
				}
			}
			else if (num != 4217617599U)
			{
				if (num == 4226129076U)
				{
					if (myAction == "AssistMe")
					{
						this.agentInteractions.AssistMe(this, causerAgent);
					}
				}
			}
			else if (myAction == "MugItem")
			{
				this.agentInteractions.MugItem(this, causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public GameObject SpawnParticleEffect(string effectType, Vector3 particlePosition)
	{
		return this.SpawnParticleEffect(effectType, particlePosition, 0f, true);
	}

	public GameObject SpawnParticleEffect(string effectType, Vector3 particlePosition, float myAngle)
	{
		return this.SpawnParticleEffect(effectType, particlePosition, myAngle, true);
	}

	public GameObject SpawnParticleEffect(string effectType, Vector3 particlePosition, bool doParent)
	{
		return this.SpawnParticleEffect(effectType, particlePosition, 0f, doParent);
	}

	public GameObject SpawnParticleEffect(string effectType, Vector3 particlePosition, float myAngle, bool doParent)
	{
		GameObject gameObject = this.gc.spawnerMain.SpawnParticleEffect(effectType, particlePosition, myAngle);
		if (this.gc.multiplayerMode)
		{
			this.objectMultPlayfield.SpawnParticleEffect(effectType, particlePosition, myAngle, doParent, this);
		}
		return gameObject;
	}

	public void Teleport(Vector3 pos)
	{
		this.Teleport(pos, false, false);
	}

	public void Teleport(Vector3 pos, bool bringOthers, bool immediate)
	{
		if (this.finishedLevel || this.finishedLevelImmediate || this.finishedLevelImmediateMult)
		{
			return;
		}
		if (!this.teleporting)
		{
			if (immediate)
			{
				if (!this.toiletTeleporting)
				{
					this.gc.audioHandler.Play(this, "Spawn");
				}
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.tr.position, 0f);
				this.tr.position = pos;
				this.rb.velocity = Vector2.zero;
				this.movement.StopChargingForward();
				this.SetBitingAgent(null);
				this.gc.audioHandler.Play(this, "Spawn");
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.tr.position, 0f);
				this.gc.tileInfo.DirtyWalls();
				this.mainGUI.invInterface.HideTarget();
				if (this.controllerType == "Keyboard")
				{
					this.mainGUI.invInterface.PutDraggedItemBack();
				}
				else
				{
					this.mainGUI.invInterface.HideThrownItem();
				}
			}
			else
			{
				if (this.isPlayer > 0 && this.localPlayer)
				{
					this.mainGUI.HideEverything();
					this.mainGUI.invInterface.HideTarget();
					this.worldSpaceGUI.HideEverything();
					this.mainGUI.invInterface.HideDraggedItem();
				}
				if (this.gc.multiplayerMode)
				{
					if ((this.isPlayer > 0 || !this.gc.serverPlayer) && !this.localPlayer)
					{
						if (this.gc.streamingWorld && this.enteringBuilding && !this.gc.streamingGen.filledMapChunksTest)
						{
							this.gc.streamingGen.CreateTestTeleportMap();
							this.gc.streamingWorldController.RemoveChunksAroundPosition(this.objectMult.tempTeleportOldPos);
							this.gc.streamingWorldController.SetupChunksAroundPosition(null, pos, false);
						}
					}
					else
					{
						this.objectMult.Teleport(pos, this.tr.position, bringOthers, this.enteringBuilding);
						base.StartCoroutine(this.Teleport2(pos));
					}
				}
				else
				{
					base.StartCoroutine(this.Teleport2(pos));
				}
			}
			if (this.localPlayer && this.inventory.HasItem("CourierPackage"))
			{
				this.inventory.DestroyItem(this.inventory.FindItem("CourierPackage"));
				InvItem invItem = new InvItem();
				invItem.invItemName = "CourierPackageBroken";
				invItem.SetupDetails(false);
				this.gc.audioHandler.Play(this, "CourierPackageBreak");
				this.gc.spawnerMain.SpawnStatusText(this, "OutOfAmmo", "CourierPackage", "Item");
				this.inventory.DontPlayPickupSounds(true);
				this.inventory.AddItemOrDrop(invItem);
				this.inventory.DontPlayPickupSounds(false);
			}
			this.relationships.StopAgentsUnderMindControl();
			if (bringOthers && this.gc.serverPlayer)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if ((Vector2.Distance(this.tr.position, agent.tr.position) < 6f || agent.oma.bodyGuarded) && !agent.dead && agent != this)
					{
						bool flag = false;
						if (agent.employer == this)
						{
							flag = true;
							if (agent.mostRecentGoalCode == goalType.DoJob && agent.jobCode != jobType.None && agent.jobCode != jobType.Follow)
							{
								flag = false;
							}
						}
						if (flag)
						{
							agent.Teleport(this.gc.tileInfo.FindLocationNearLocation(pos, null, 0.32f, 1.28f, true, true, false, true), true, false);
						}
					}
				}
			}
		}
	}

	public void TeleportEffects(Vector3 pos)
	{
		if (this.gc.multiplayerMode)
		{
			this.objectMult.TeleportEffects(pos);
		}
		this.Say("");
		if (!this.toiletTeleporting)
		{
			this.gc.audioHandler.Play(this, "Spawn");
		}
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", pos, 0f);
		this.rb.velocity = Vector2.zero;
		this.movement.StopChargingForward();
		if (this.stateIndicator != null)
		{
			this.stateIndicator.StateIndicatorDisappear();
		}
		this.gc.tileInfo.DirtyWalls();
		this.mainGUI.invInterface.justClosedInterface = false;
		this.mainGUI.invInterface.justPressedInteract = false;
		this.pathing = 0;
		this.movement.PathStop();
		if (this.isPlayer > 0)
		{
			if (this.localPlayer)
			{
				this.mainGUI.invInterface.HideTarget();
				if (this.controllerType == "Keyboard")
				{
					this.mainGUI.invInterface.PutDraggedItemBack();
				}
				else
				{
					this.mainGUI.invInterface.HideThrownItem();
				}
			}
		}
		else if (this.gc.serverPlayer)
		{
			this.SetBrainActive(false);
			if (this.brain.Goals.Count > 0)
			{
				this.brain.RemoveAllSubgoals(this.brain.Goals[0]);
			}
			if (this.brain.Goals.Count > 0)
			{
				this.brain.Goals[0].Terminate();
			}
			this.brain.Goals.Clear();
			this.inCombat = false;
			this.inFleeCombat = false;
		}
		this.agentHitboxScript.wholeBodyMode = 0;
		base.GetComponent<CircleCollider2D>().enabled = false;
		this.statusEffects.Disappear();
		base.GetComponent<Rigidbody2D>().isKinematic = false;
		if (this.isPlayer != 0 && this.localPlayer)
		{
			this.mainGUI.invInterface.PutDraggedItemBack();
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent != this)
			{
				Relationship relationship = agent.relationships.GetRelationship(this);
				relationship.hasLOS = false;
				relationship.hasLOS360 = false;
			}
		}
		this.justDied = true;
		this.justDied2 = true;
		this.statusEffects.StartCoroutine(this.statusEffects.JustDiedChange());
		this.gun.gunContainerTr.transform.Find("GunContainer2").transform.localPosition = Vector3.zero;
		if (this.gun.visibleGun != null)
		{
			this.gun.HideGun();
		}
		this.statusEffects.ExitBox(false);
		this.statusEffects.RemoveInvisibleLimited();
		this.melee.meleeHitbox.SetDisabled();
		this.bulletsCanPass = true;
		this.meleeCanPass = true;
		this.fakeDead = true;
		this.agentSpriteTransform.gameObject.SetActive(true);
		this.teleporting = true;
		this.justTeleportedLonger = true;
	}

	public void TeleportReturnEffects(Vector3 pos)
	{
		if (this.gc.multiplayerMode)
		{
			this.objectMult.TeleportReturnEffects(pos);
		}
		if (this.toiletTeleporting)
		{
			this.gc.audioHandler.Play(this, "ToiletTeleportOut");
			this.toiletTeleporting = false;
		}
		else
		{
			this.gc.audioHandler.Play(this, "Spawn");
		}
		this.gc.spawnerMain.SpawnParticleEffect("Spawn", pos, 0f);
		if (this.stateIndicator != null)
		{
			this.stateIndicator.StateIndicatorReappear();
		}
		this.gc.tileInfo.DirtyWalls();
		this.bulletsCanPass = false;
		this.meleeCanPass = false;
		this.statusEffects.Reappear();
		this.gun.enabled = true;
		this.melee.enabled = true;
		this.bodyVanished = false;
		this.agentHitboxScript.wholeBodyMode = 1;
		this.wholeBody.transform.Find("WholeBodyContainer").transform.localScale = Vector3.one;
		if (this.isPlayer != 0)
		{
			this.tr.eulerAngles = new Vector3(0f, 0f, 270f);
		}
		this.fakeDead = false;
		this.teleporting = false;
		this.UnTrip();
		this.UnJump();
		this.SetOverHole(false);
		this.movement.SetPhysics("Normal");
		this.fellInHole = false;
		this.fellInHoleLocal = false;
		this.fellInHoleWhileDead = false;
		this.overWall = false;
		if (this.gc.tileInfo.GetTileData(this.tr.position).water)
		{
			this.agentHitboxScript.EnterWater(false);
		}
	}

	private IEnumerator Teleport2(Vector3 pos)
	{
		Debug.Log("Teleport");
		this.TeleportEffects(this.tr.position);
		if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.isPlayer > 0)
		{
			yield return null;
			yield return null;
			if (Time.timeScale != 0f)
			{
				yield return new WaitForSeconds(0.5f * Time.timeScale);
			}
			else
			{
				yield return new WaitForSeconds(0.5f);
			}
		}
		else
		{
			yield return new WaitForSeconds(0.5f);
		}
		this.melee.meleeHitbox.SetDisabled();
		if (this.gc.streamingWorld)
		{
			if (this.isPlayer == 0)
			{
				this.tr.position = pos;
				if (this.employer != null)
				{
					Fader myFader = this.gc.mainGUI.faderReal;
					if (this.gc.streamingWorld)
					{
						myFader = this.gc.mainGUI.faderP1Real;
					}
					while (!myFader.fadingInStreaming)
					{
						yield return null;
					}
					while (myFader.fadingInStreaming)
					{
						yield return null;
					}
					if (this.employer != null)
					{
						this.tr.position = this.gc.tileInfo.FindLocationNearLocation(this.employer.tr.position, this.employer, 0.32f, 0.96f, true, false);
					}
					myFader = null;
				}
			}
			else if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
				Fader myFader = this.gc.mainGUI.faderP1Real;
				myFader.FadeOutStreaming();
				while (myFader.fadingOutStreaming)
				{
					yield return null;
				}
				this.justTeleported = true;
				if (this.enteringBuilding)
				{
					this.gc.streamingGen.CreateTestTeleportMap();
					while (this.gc.streamingGen.fillingMapChunks)
					{
						yield return null;
					}
					this.enteringBuilding = false;
				}
				Vector2 vector = this.tr.position;
				this.tr.position = pos;
				this.gc.streamingWorldController.RemoveChunksAroundPosition(vector);
				this.gc.streamingWorldController.SetupChunksAroundPosition(this, this.tr.position, true);
				while (this.gc.streamingWorldController.quickLoadChunks)
				{
					yield return null;
				}
				yield return new WaitForSeconds(0.2f);
				myFader.FadeInStreaming();
				while (myFader.fadingInStreaming)
				{
					yield return null;
				}
				myFader = null;
			}
			else if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				Fader myFader = null;
				if (this.gc.coopMode)
				{
					if (this.isPlayer == 1)
					{
						myFader = this.gc.mainGUI.faderP1CoopReal;
					}
					else
					{
						myFader = this.gc.mainGUI.faderP2CoopReal;
					}
				}
				else if (this.isPlayer == 1)
				{
					myFader = this.gc.mainGUI.faderP1FourPlayerReal;
				}
				else if (this.isPlayer == 2)
				{
					myFader = this.gc.mainGUI.faderP2FourPlayerReal;
				}
				else if (this.isPlayer == 3)
				{
					myFader = this.gc.mainGUI.faderP3FourPlayerReal;
				}
				else if (this.isPlayer == 4)
				{
					myFader = this.gc.mainGUI.faderP4FourPlayerReal;
				}
				if (this.gc.splitScreen)
				{
					myFader.FadeOutStreaming();
					while (myFader.fadingOutStreaming)
					{
						yield return null;
					}
				}
				this.justTeleported = true;
				if (this.enteringBuilding && !this.gc.streamingGen.filledMapChunksTest)
				{
					this.gc.streamingGen.CreateTestTeleportMap();
					while (this.gc.streamingGen.fillingMapChunks)
					{
						yield return null;
					}
					this.enteringBuilding = false;
				}
				Vector2 vector2 = this.tr.position;
				this.tr.position = pos;
				this.gc.streamingWorldController.RemoveChunksAroundPosition(vector2);
				this.gc.streamingWorldController.SetupChunksAroundPosition(this, this.tr.position, false);
				yield return null;
				if (this.gc.splitScreen)
				{
					myFader.FadedOutStreaming();
					this.agentCamera.cameraHelperMovement.SetPositionToObject(base.gameObject);
					this.agentCamera.containerTr.position = new Vector3(this.tr.position.x, this.tr.position.y, this.agentCamera.cameraZPos);
					this.agentCamera.cameraHelper.transform.position = new Vector3(this.tr.position.x, this.tr.position.y, this.agentCamera.cameraZPos);
					this.agentCamera.bumpHelper.transform.position = new Vector3(this.tr.position.x, this.tr.position.y, this.agentCamera.cameraZPos);
				}
				else
				{
					myFader.FadedInStreaming();
				}
				while (this.gc.streamingWorldController.loadChunksAroundPositionQueue.Count > 0)
				{
					if ((!this.gc.splitScreen || (this.gc.coopMode && this.gc.mainGUI.faderP1CoopReal.fadedOutStreaming && this.gc.mainGUI.faderP2CoopReal.fadedOutStreaming) || (this.gc.fourPlayerMode && this.gc.mainGUI.faderP1FourPlayerReal.fadedOutStreaming && this.gc.mainGUI.faderP2FourPlayerReal.fadedOutStreaming && this.gc.mainGUI.faderP3FourPlayerReal.fadedOutStreaming && this.gc.mainGUI.faderP4FourPlayerReal.fadedOutStreaming)) && !this.gc.streamingWorldController.quickLoadChunks)
					{
						this.gc.streamingWorldController.quickLoadChunks = true;
					}
					yield return null;
				}
				yield return new WaitForSeconds(0.2f);
				Debug.LogError("GO " + this.isPlayer.ToString() + " - " + this.tr.position.ToString());
				if (this.gc.splitScreen)
				{
					if (myFader.fadedOutStreaming)
					{
						myFader.FadeInStreaming();
						while (myFader.fadingInStreaming)
						{
							yield return null;
						}
					}
				}
				else if (this.gc.mainGUI.faderP1Real.fadedOutStreaming)
				{
					this.gc.mainGUI.faderP1Real.FadeInStreaming();
					while (this.gc.mainGUI.faderP1Real.fadingInStreaming)
					{
						yield return null;
					}
				}
				myFader = null;
			}
		}
		else
		{
			this.tr.position = pos;
		}
		if (this.gc.loadComplete && (this.gc.coopMode || this.gc.fourPlayerMode))
		{
			base.StartCoroutine(this.DisplayPlayerIndicator(3f));
		}
		if ((this.gc.coopMode || this.gc.multiplayerMode) && this.isPlayer > 0)
		{
			yield return null;
			yield return null;
			if (Time.timeScale != 0f)
			{
				yield return new WaitForSeconds(0.7f * Time.timeScale);
			}
			else
			{
				yield return new WaitForSeconds(0.7f);
			}
		}
		else
		{
			yield return new WaitForSeconds(0.7f);
		}
		this.justTeleported = false;
		if (this.gc.streamingWorld && this.gc.coopMode)
		{
			if (!this.gc.mainGUI.faderP1Real.fadingOutStreaming && !this.gc.mainGUI.faderP1Real.fadedOutStreaming)
			{
				if (!this.gc.mainGUI.faderP1Real.fadingInStreaming)
				{
					goto IL_0BFB;
				}
			}
			while (this.gc.mainGUI.faderP1Real.fadingOutStreaming || this.gc.mainGUI.faderP1Real.fadedOutStreaming || this.gc.mainGUI.faderP1Real.fadingInStreaming)
			{
				yield return null;
			}
			yield return null;
			yield return null;
			if (Time.timeScale != 0f)
			{
				yield return new WaitForSeconds(0.7f * Time.timeScale);
			}
			else
			{
				yield return new WaitForSeconds(0.7f);
			}
		}
		IL_0BFB:
		if (!this.finishedLevel)
		{
			this.TeleportReturnEffects(pos);
			if (this.isPlayer > 0 && this.localPlayer)
			{
				this.RemoveTypicalCantPressGameplayButtons();
			}
			base.StartCoroutine(this.TeleportEndFailSafe());
			if (this.localPlayer)
			{
				if (this.isPlayer == 1 && !this.teleporting)
				{
					yield return new WaitForSeconds(2f);
					this.gc.mainGUI.HideMinimap(true);
				}
				else if (this.isPlayer == 2 && !this.teleporting && (this.gc.playerAgent.dead || this.gc.playerAgent.ghost) && !this.gc.playerAgent.teleporting)
				{
					yield return new WaitForSeconds(2f);
					this.gc.mainGUI.HideMinimap(true);
				}
			}
			if (this.isPlayer == 0)
			{
				this.brainUpdate.activeNextUpdate = true;
				this.SetBrainActive(true);
				this.AgentOnCamera();
				this.AgentLateUpdate();
			}
			if (!this.teleporting)
			{
				this.justTeleportedLonger = false;
			}
		}
		yield break;
	}

	public void RemoveTypicalCantPressGameplayButtons()
	{
		this.gc.playerControl.SetCantPressGameplayButtons("Teleport", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Trip", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Jump", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("FellInHole", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Charge", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Bite", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Frozen", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Electrocuted", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("Dizzy", 0, this.isPlayer - 1);
		this.gc.playerControl.SetCantPressGameplayButtons("All", 0, this.isPlayer - 1);
	}

	private IEnumerator TeleportEndFailSafe()
	{
		this.justEndedTeleport = true;
		this.melee.meleeHitbox.SetDisabled();
		yield return null;
		if (this.isPlayer > 0 && this.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Teleport", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Trip", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Jump", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("FellInHole", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Charge", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Bite", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Frozen", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Electrocuted", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("Dizzy", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("DizzyB", 0, this.isPlayer - 1);
			this.gc.playerControl.SetCantPressGameplayButtons("All", 0, this.isPlayer - 1);
		}
		this.teleporting = false;
		yield return null;
		this.justEndedTeleport = false;
		if (this.isPlayer > 0 && this.localPlayer)
		{
			Debug.Log(string.Concat(new string[]
			{
				"Teleport End 1: ",
				(this != null) ? this.ToString() : null,
				this.gc.playerControl.cantPressGameplayButtonsP[this.isPlayer - 1].ToString(),
				this.gc.playerControl.cantPressGameplayButtons.ToString(),
				" - ",
				this.teleporting.ToString(),
				" - ",
				this.dead.ToString()
			}));
		}
		yield return null;
		if (this.isPlayer > 0 && this.localPlayer)
		{
			Debug.Log(string.Concat(new string[]
			{
				"Teleport End 2: ",
				(this != null) ? this.ToString() : null,
				this.gc.playerControl.cantPressGameplayButtonsP[this.isPlayer - 1].ToString(),
				this.gc.playerControl.cantPressGameplayButtons.ToString(),
				" - ",
				this.teleporting.ToString(),
				" - ",
				this.dead.ToString()
			}));
		}
		yield return null;
		if (this.isPlayer > 0 && this.localPlayer)
		{
			string[] array = new string[8];
			array[0] = "Teleport End 3: ";
			array[1] = ((this != null) ? this.ToString() : null);
			int num = 2;
			int num2 = this.gc.playerControl.cantPressGameplayButtonsP[this.isPlayer - 1];
			array[num] = num2.ToString();
			array[3] = this.gc.playerControl.cantPressGameplayButtons.ToString();
			array[4] = " - ";
			array[5] = this.teleporting.ToString();
			array[6] = " - ";
			array[7] = this.dead.ToString();
			Debug.Log(string.Concat(array));
		}
		yield break;
	}

	public void TeleportToOtherPlayer()
	{
		this.TeleportToOtherPlayer(null);
	}

	public void TeleportToOtherPlayer(Agent specificOtherAgent)
	{
		Agent agent = null;
		if (this.gc.coopMode)
		{
			if (this.isPlayer == 1)
			{
				agent = this.gc.playerAgent2;
			}
			else if (this.isPlayer == 2)
			{
				agent = this.gc.playerAgent;
			}
		}
		else if (this.gc.fourPlayerMode || this.gc.multiplayerMode)
		{
			agent = specificOtherAgent;
			if (agent == null)
			{
				float num = 9999f;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					Agent agent2 = this.gc.playerAgentList[i];
					float num2 = Vector2.Distance(this.tr.position, agent2.tr.position);
					if (agent2 != this && !agent2.dead && !agent2.ghost && num2 < num)
					{
						agent = agent2;
						break;
					}
				}
				if (agent == null)
				{
					num = 9999f;
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						Agent agent3 = this.gc.playerAgentList[j];
						float num3 = Vector2.Distance(this.tr.position, agent3.tr.position);
						if (agent3 != this && num3 < num)
						{
							agent = agent3;
							break;
						}
					}
				}
			}
		}
		if (this.playerIndicator != null && agent != null)
		{
			this.playerIndicator.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, 0f);
			this.Teleport(this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 0.96f, true, false, false, true), false, true);
			if (this.gc.loadComplete)
			{
				base.StartCoroutine(this.DisplayPlayerIndicator(3f));
			}
		}
	}

	public string CanTeleport(bool sayDialogue)
	{
		string text = "Yes";
		if (this.statusEffects.hasTrait("CantTeleport") && !this.oma.superSpecialAbility)
		{
			text = "CantTeleportTrait";
		}
		if (this.dead || this.FellInHole() || this.gc.mainGUI.menuGUI.onMenu || this.gc.playerControl.cantPressGameplayButtonsP[this.isPlayer - 1] != 0 || this.gc.playerControl.cantPressGameplayButtonsPB[this.isPlayer - 1] != 0)
		{
			text = "CantTeleportWhileIncapacitated";
		}
		if (this.gc.customLevel && this.gc.loadLevel.customLevel.allowTeleport)
		{
			if (sayDialogue)
			{
				this.SayDialogue("CantTeleportCustom");
			}
			text = "CantTeleportCustom";
		}
		if (!this.statusEffects.hasTrait("TeleportAnytime"))
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				if (this.gc.agentList[i].rescueForQuest != null && this.gc.agentList[i].employer == this && this.gc.agentList[i].mostRecentGoalCode != goalType.DoJob)
				{
					if (this.gc.agentList[i].rescueForQuest.questStatus != "Failed" && this.gc.agentList[i].rescueForQuest.questStatus != "Done")
					{
						if (sayDialogue)
						{
							this.SayDialogue("CantTeleportRescuing");
						}
						text = "CantTeleportRescuing";
						break;
					}
				}
				else if (!this.gc.serverPlayer && this.gc.agentList[i].oma.rescuingForQuest && this.gc.agentList[i].employer == this && this.gc.agentList[i].mostRecentGoalCode != goalType.DoJob)
				{
					if (sayDialogue)
					{
						this.SayDialogue("CantTeleportRescuing");
					}
					text = "CantTeleportRescuing";
					break;
				}
			}
		}
		if (this.bigQuest == "Slavemaster")
		{
			int bigQuestObjectCount = this.oma.bigQuestObjectCount;
		}
		bool flag = false;
		if (this.gc.levelFeeling == "Killer")
		{
			flag = true;
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				if (this.gc.agentList[j].agentName == "Robot" && !this.gc.agentList[j].dead)
				{
					flag = false;
				}
			}
		}
		else if (this.gc.levelFeeling == "Zombies")
		{
			if (this.statusEffects.hasTrait("Zombify"))
			{
				flag = true;
			}
			bool flag2 = false;
			for (int k = 0; k < this.gc.agentList.Count; k++)
			{
				if (this.gc.agentList[k].zombified && !this.gc.agentList[k].dead)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				flag = true;
			}
		}
		else if (this.gc.levelFeeling == "Lockdown")
		{
			bool flag3 = false;
			for (int l = 0; l < this.gc.agentList.Count; l++)
			{
				if (this.gc.agentList[l].enforcer && !this.gc.agentList[l].dead)
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				flag = true;
			}
		}
		bool flag4 = false;
		if (this.bigQuest == "Hacker")
		{
			for (int m = 0; m < this.gc.agentList.Count; m++)
			{
				if (this.gc.agentList[m].copBot && !this.gc.agentList[m].dead)
				{
					flag4 = true;
					break;
				}
			}
		}
		if (!(text != "Yes") && !this.ghost)
		{
			if (this.bigQuest == "Hacker" && this.oma.bigQuestObjectCount > 0 && !this.statusEffects.hasTrait("TeleportAnytime") && flag4)
			{
				if (sayDialogue)
				{
					this.SayDialogue("CantTeleportDangerousLevel");
				}
				text = "CantTeleportDangerousLevel2";
			}
			else if (this.gc.levelFeeling != "" && this.gc.levelFeeling != null && (!(this.gc.levelFeeling == "FindBombs") || this.gc.quests.mainQuestList.Count != 0) && !flag && !this.statusEffects.hasTrait("TeleportAnytime"))
			{
				if (sayDialogue)
				{
					this.SayDialogue("CantTeleportDangerousLevel");
				}
				text = "CantTeleportDangerousLevel";
			}
			else if (this.tr == null)
			{
				text = "No";
				sayDialogue = false;
			}
			else if (this.gc.tileInfo.IsIndoors(this.tr.position, false) && !this.statusEffects.hasTrait("TeleportAnytime"))
			{
				if (sayDialogue)
				{
					this.SayDialogue("CantTeleportIndoors");
				}
				text = "CantTeleportIndoors";
			}
			else if (this.gc.lockdown && !this.statusEffects.hasTrait("TeleportAnytime"))
			{
				if (sayDialogue)
				{
					this.SayDialogue("CantTeleportLockdown");
				}
				text = "CantTeleportLockdown";
			}
			else if (this.gc.loadLevel.LevelContainsMayor() && !this.statusEffects.hasTrait("TeleportAnytime"))
			{
				if (sayDialogue)
				{
					this.SayDialogue("CantTeleportMayor");
				}
				text = "CantTeleportMayor";
			}
			else
			{
				for (int n = 0; n < this.gc.agentList.Count; n++)
				{
					if (this.gc.agentList[n].relationships.GetRel(this) == "Hateful" && !this.gc.agentList[n].dead && (Vector2.Distance(this.tr.position, this.gc.agentList[n].tr.position) < 10.24f || this.gc.levelType == "Tutorial") && (this.gc.agentList[n].mostRecentGoal == "Battle" || this.gc.agentList[n].mostRecentGoal == "Flee" || this.gc.agentList[n].mostRecentGoal == "FleeDanger" || this.gc.agentList[n].mostRecentGoal == "Follow" || this.gc.agentList[n].mostRecentGoal == "DoJob" || this.gc.agentList[n].mostRecentGoal == "NoiseReact" || this.gc.agentList[n].mostRecentGoal == "WaitForDangerEnd" || this.gc.agentList[n].mostRecentGoal == "Investigate" || this.gc.agentList[n].mostRecentGoal == "Trip" || this.gc.agentList[n].mostRecentGoal == "RobotFollow" || this.gc.agentList[n].mostRecentGoal == "RobotClean" || this.gc.agentList[n].tripped))
					{
						if (sayDialogue)
						{
							this.SayDialogue("CantTeleportHatefulClose");
						}
						text = "CantTeleportHatefulClose";
						break;
					}
				}
			}
		}
		if (this.gangMugging != 0)
		{
			for (int num = 0; num < this.gc.agentList.Count; num++)
			{
				Agent agent = this.gc.agentList[num];
				if (agent.gang == this.gangMugging && !agent.becameFan && !agent.oma.mindControlled && Vector2.Distance(agent.curPosition, this.curPosition) < 13.44f)
				{
					if (sayDialogue)
					{
						this.SayDialogue("CantTeleportHatefulClose");
					}
					text = "CantTeleportHatefulClose";
					break;
				}
			}
		}
		else if (this.copBotAccosting != -1)
		{
			for (int num2 = 0; num2 < this.gc.agentList.Count; num2++)
			{
				Agent agent2 = this.gc.agentList[num2];
				if (agent2.agentID == this.copBotAccosting && Vector2.Distance(agent2.curPosition, this.curPosition) < 13.44f)
				{
					if (sayDialogue)
					{
						this.SayDialogue("CantTeleportHatefulClose");
					}
					text = "CantTeleportHatefulClose";
					break;
				}
			}
		}
		if (text != "Yes" && sayDialogue)
		{
			this.gc.audioHandler.Play(this, "CantDo");
		}
		return text;
	}

	public string CanTeleportToObject(PlayfieldObject myObject, bool sayDialogue)
	{
		string text = "Yes";
		if (myObject == null)
		{
			return text;
		}
		if (myObject == this)
		{
			if (sayDialogue)
			{
				this.SayDialogue("CantTeleportToSelf");
			}
			text = "CantTeleportToSelf";
		}
		else if (Vector2.Distance(myObject.tr.position, this.tr.position) < 7f)
		{
			if (sayDialogue)
			{
				this.SayDialogue("CantTeleportTooCloseObject");
			}
			text = "CantTeleportTooCloseObject";
		}
		if (myObject.playfieldObjectType == "Agent" && myObject.playfieldObjectAgent.ghost)
		{
			text = "CantTeleportGhost";
		}
		if (text != "Yes" && sayDialogue)
		{
			this.gc.audioHandler.Play(this, "CantDo");
		}
		return text;
	}

	public Vector2 FindTeleportLocation(Vector3 myLocation, string myDir)
	{
		bool flag = false;
		int num = 0;
		Vector2 vector = Vector2.zero;
		do
		{
			vector = this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 0.32f, 3f, true, true, false, true);
			if (vector.x == myLocation.x && vector.y == myLocation.y)
			{
				vector = this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 3f, 7f, true, true, false, true);
				if (vector.x == myLocation.x && vector.y == myLocation.y)
				{
					vector = this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 7f, 11f, true, true, false, true);
					if (vector.x == myLocation.x && vector.y == myLocation.y)
					{
						vector = this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 11f, 15f, true, true, false, true);
					}
				}
			}
			if (myDir != "")
			{
				if (myDir == "S")
				{
					if (vector.y < myLocation.y - 1f && vector.x > myLocation.x - 2f && vector.x < myLocation.x + 2f)
					{
						flag = true;
					}
				}
				else if (myDir == "N" && vector.y > myLocation.y + 1f && vector.x > myLocation.x - 2f && vector.x < myLocation.x + 2f)
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
			num++;
		}
		while (!flag && num < 50);
		return vector;
	}

	public void TeleportToObject(PlayfieldObject myObject)
	{
		if (this.CanTeleport(true) == "Yes")
		{
			bool flag = true;
			if (this.gc.splitScreenMode == "Full" && this.gc.coopMode)
			{
				Agent agent = this.gc.playerAgent2;
				if (this.isPlayer == 2)
				{
					agent = this.gc.playerAgent;
				}
				if (agent.CanTeleport(true) != "Yes")
				{
					flag = false;
				}
			}
			if (flag && this.CanTeleportToObject(myObject, true) == "Yes")
			{
				Vector2 vector = Vector2.zero;
				if (myObject.isObjectReal)
				{
					vector = myObject.startingPosition;
				}
				if (vector == Vector2.zero)
				{
					vector = myObject.tr.position;
				}
				TileData tileData = this.gc.tileInfo.GetTileData(vector);
				string text = "";
				if (myObject == this.gc.startingPoint)
				{
					text = "N";
				}
				else if (myObject == this.gc.exitPoint)
				{
					text = "S";
				}
				if (this.gc.tileInfo.IsIndoors(vector))
				{
					vector = this.FindClosestDoor(tileData.chunkID, vector);
				}
				Vector2 vector2 = this.FindTeleportLocation(vector, text);
				if (this.gc.levelType == "Tutorial")
				{
					if (myObject.objectName == "Generator")
					{
						vector2 = new Vector2(47.3f, 66.2f);
					}
				}
				else if (this.gc.levelTheme == 5 && (!this.gc.customLevel || this.gc.customRandomLevel))
				{
					if (myObject == this.gc.startingPoint)
					{
						vector2 = new Vector2(this.gc.startingPoint.tr.position.x, this.gc.startingPoint.tr.position.y + 0.96f);
					}
					else if (myObject.objectName == "PawnShopMachine" && myObject.startingChunkReal != null && myObject.startingChunkReal.name.Contains("MayorChunkStart"))
					{
						vector2 = new Vector2(myObject.tr.position.x, myObject.tr.position.y - 0.96f);
					}
				}
				this.Teleport(vector2, true, false);
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.TeleportMultiple(vector2);
				}
			}
		}
	}

	public Vector2 FindClosestDoor(int chunkID, Vector2 originalPos)
	{
		if (this.gc.levelType == "Tutorial")
		{
			return originalPos;
		}
		List<ObjectReal> list = new List<ObjectReal>();
		for (int i = 0; i < this.gc.objectRealListWithDestroyed.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealListWithDestroyed[i];
			if (objectReal.objectName == "Door" && objectReal.startingChunk == chunkID)
			{
				list.Add(objectReal);
			}
		}
		if (list.Count > 0)
		{
			float num = 9999f;
			ObjectReal objectReal2 = null;
			for (int j = 0; j < list.Count; j++)
			{
				Door door = (Door)list[j];
				if (door.outsideDoor)
				{
					float num2 = Vector2.Distance(originalPos, door.tr.position);
					if (num2 < num)
					{
						num = num2;
						objectReal2 = door;
					}
				}
			}
			if (objectReal2 != null)
			{
				return objectReal2.tr.position;
			}
		}
		return originalPos;
	}

	public void TeleportToObjective()
	{
		if (this.gc.levelType == "HomeBase")
		{
			return;
		}
		if (this.CanTeleport(true) == "Yes")
		{
			bool flag = false;
			Quest quest = null;
			Vector2 vector = Vector2.zero;
			Vector2 vector2 = Vector2.zero;
			if (this.gc.multiplayerMode && this.ghost)
			{
				Agent agent = null;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					Agent agent2 = this.gc.playerAgentList[i];
					if (agent2 != this && !agent2.dead && !agent2.ghost && Vector2.Distance(this.tr.position, agent2.tr.position) > 13.44f)
					{
						agent = agent2;
						break;
					}
				}
				if (agent == null)
				{
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						Agent agent3 = this.gc.playerAgentList[j];
						if (agent3 != this && Vector2.Distance(this.tr.position, agent3.tr.position) > 13.44f)
						{
							agent = agent3;
							break;
						}
					}
				}
				if (agent == null)
				{
					this.gc.audioHandler.Play(this, "CantDo");
					this.SayDialogue("CantTeleportTooCloseObject");
					return;
				}
				if (agent.teleporting)
				{
					vector2 = agent.lastTeleportedLocation;
				}
				else
				{
					vector2 = agent.tr.position;
				}
				if (Vector2.Distance(this.tr.position, vector2) > 13.44f)
				{
					this.Teleport(this.gc.tileInfo.FindLocationNearLocation(vector2, null, 0.32f, 1.28f, true, false, false, true), true, false);
					this.teleportFailTries = 0;
					return;
				}
				this.gc.audioHandler.Play(this, "CantDo");
				this.SayDialogue("CantTeleportTooCloseObject");
				return;
			}
			else
			{
				if (this.gc.coopMode || (this.gc.fourPlayerMode && this.gc.splitScreenMode == "Split"))
				{
					for (int k = 0; k < this.gc.playerAgentList.Count; k++)
					{
						Agent agent4 = this.gc.playerAgentList[k];
						if (agent4 != this)
						{
							if (this.ghost)
							{
								if (agent4.teleporting)
								{
									vector2 = agent4.lastTeleportedLocation;
								}
								else
								{
									vector2 = agent4.tr.position;
								}
								if (Vector2.Distance(this.tr.position, vector2) > 2f)
								{
									this.Teleport(this.gc.tileInfo.FindLocationNearLocation(vector2, null, 0.32f, 1.28f, true, false, false, true), true, true);
									this.teleportFailTries = 0;
									return;
								}
								this.gc.audioHandler.Play(this, "CantDo");
								this.SayDialogue("CantTeleportTooCloseObject");
								return;
							}
							else
							{
								if ((!agent4.dead && !agent4.ghost) || agent4.teleporting)
								{
									if (agent4.teleporting)
									{
										if (agent4.lastTeleportedLocation != Vector2.zero)
										{
											vector2 = agent4.lastTeleportedLocation;
										}
										else
										{
											vector2 = agent4.tr.position;
										}
									}
									else
									{
										vector2 = agent4.tr.position;
									}
									if ((this.gc.splitScreen && this.gc.splitScreenMode == "FullAndSplit") || (this.gc.splitScreen && this.gc.coopMode && this.gc.splitScreenMode == "Split" && Vector2.Distance(this.tr.position, vector2) > 13.44f) || (this.gc.splitScreen && this.gc.fourPlayerMode && this.gc.splitScreenMode == "Split" && Vector2.Distance(this.tr.position, vector2) > 13.44f))
									{
										this.Teleport(this.gc.tileInfo.FindLocationNearLocation(vector2, agent4, 0.32f, 1.28f, true, false, false, true), true, false);
										this.teleportFailTries = 0;
										return;
									}
									if (((this.gc.coopMode && this.gc.splitScreenMode == "Full") || (this.gc.fourPlayerMode && this.gc.splitScreenModeFourPlayer == "Full")) && agent4.CanTeleport(true) != "Yes")
									{
										return;
									}
								}
								vector2 = Vector2.zero;
							}
						}
					}
				}
				bool flag2 = false;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					this.playerIndicator.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, 0f);
				}
				for (int l = 0; l < this.gc.quests.mainQuestList.Count; l++)
				{
					Quest quest2 = this.gc.quests.mainQuestList[l];
					if (quest2 != null && quest2.questGiver == null && quest2.questStatus != "Done" && quest2.questStatus != "Failed")
					{
						flag2 = true;
					}
				}
				if (quest == null)
				{
					for (int m = 0; m < this.gc.quests.mainQuestList.Count; m++)
					{
						try
						{
							Quest quest3 = this.gc.quests.mainQuestList[this.teleportQuestNum];
							if (quest3.discovered && quest3.questStatus != "Done" && quest3.questStatus != "Failed")
							{
								quest = quest3;
								this.teleportQuestNum++;
								if (this.teleportQuestNum == this.gc.quests.mainQuestList.Count)
								{
									this.teleportQuestNum = 0;
								}
								break;
							}
							this.teleportQuestNum++;
							if (this.teleportQuestNum == this.gc.quests.mainQuestList.Count)
							{
								this.teleportQuestNum = 0;
							}
						}
						catch
						{
						}
					}
				}
				if (quest != null)
				{
					if (quest.chosenChunk != null)
					{
						float num;
						if (quest.chosenChunk.shape == 6)
						{
							num = 11f;
						}
						else
						{
							num = 7f;
						}
						if (!flag2)
						{
							if (!this.teleportToOptionalQuest)
							{
								quest = null;
								this.teleportToOptionalQuest = true;
							}
							else
							{
								this.teleportToOptionalQuest = false;
							}
						}
						if (quest != null)
						{
							if (quest.questGiver != null)
							{
								if (quest.questStatus == "NotAccepted" || quest.questStatus == "Completed")
								{
									if (Vector2.Distance(quest.questGiver.tr.position, this.tr.position) < num + 3f)
									{
										if (this.gc.quests.mainQuestList.Count > 0 && this.teleportFailTries < this.gc.quests.mainQuestList.Count)
										{
											this.teleportFailTries++;
											this.TeleportToObjective();
											return;
										}
										this.teleportFailTries = 0;
										this.gc.audioHandler.Play(this, "CantDo");
										this.SayDialogue("CantTeleportTooCloseObject");
										return;
									}
									else
									{
										if (vector2 != Vector2.zero)
										{
											vector = this.gc.tileInfo.FindLocationNearLocation(vector2, null, 0.32f, 1.28f, true, true, false, true);
										}
										else
										{
											this.lastTeleportedQuest = quest;
											Vector2 vector3 = quest.questGiver.tr.position;
											if (this.gc.tileInfo.IsIndoors(vector3))
											{
												TileData tileData = this.gc.tileInfo.GetTileData(quest.questGiver.tr.position);
												vector3 = this.FindClosestDoor(tileData.chunkID, quest.questGiver.tr.position);
											}
											this.lastTeleportedLocation = this.FindTeleportLocation(vector3, "");
											vector = this.lastTeleportedLocation;
										}
										this.Teleport(vector, true, false);
										flag = true;
									}
								}
								else if (Vector2.Distance(quest.chosenChunk.transform.position, this.tr.position) < num + 3f)
								{
									if (this.gc.quests.mainQuestList.Count > 0 && this.teleportFailTries < this.gc.quests.mainQuestList.Count)
									{
										this.teleportFailTries++;
										this.TeleportToObjective();
										return;
									}
									this.teleportFailTries = 0;
									this.gc.audioHandler.Play(this, "CantDo");
									this.SayDialogue("CantTeleportTooCloseObject");
									return;
								}
								else
								{
									if (vector2 != Vector2.zero)
									{
										vector = this.gc.tileInfo.FindLocationNearLocation(vector2, null, 0.32f, 1.28f, true, true, false, true);
									}
									else
									{
										this.lastTeleportedQuest = quest;
										Vector2 vector4 = this.FindClosestDoor(quest.chosenChunkID, quest.chosenChunk.transform.position);
										this.lastTeleportedLocation = this.FindTeleportLocation(vector4, "");
										vector = this.lastTeleportedLocation;
									}
									this.Teleport(vector, true, false);
									flag = true;
								}
							}
							else if (Vector2.Distance(quest.chosenChunk.transform.position, this.tr.position) < num + 3f)
							{
								if (this.gc.quests.mainQuestList.Count > 0 && this.teleportFailTries < this.gc.quests.mainQuestList.Count)
								{
									this.teleportFailTries++;
									this.TeleportToObjective();
									return;
								}
								this.teleportFailTries = 0;
								this.gc.audioHandler.Play(this, "CantDo");
								this.SayDialogue("CantTeleportTooCloseObject");
								return;
							}
							else
							{
								if (vector2 != Vector2.zero)
								{
									vector = this.gc.tileInfo.FindLocationNearLocation(vector2, null, 0.32f, 1.28f, true, true, false, true);
								}
								else
								{
									this.lastTeleportedQuest = quest;
									Vector2 vector5 = this.FindClosestDoor(quest.chosenChunkID, quest.chosenChunk.transform.position);
									this.lastTeleportedLocation = this.FindTeleportLocation(vector5, "");
									vector = this.lastTeleportedLocation;
								}
								this.Teleport(vector, true, false);
								flag = true;
							}
						}
					}
					else if (this.gc.loadLevel.LevelContainsMayor())
					{
						this.lastTeleportedQuest = quest;
						Vector2 vector6 = quest.questTarget1.tr.position;
						if (this.gc.tileInfo.IsIndoors(vector6))
						{
							TileData tileData2 = this.gc.tileInfo.GetTileData(quest.questTarget1.tr.position);
							vector6 = this.FindClosestDoor(tileData2.chunkID, quest.questTarget1.tr.position);
						}
						this.lastTeleportedLocation = this.FindTeleportLocation(vector6, "");
						vector = this.lastTeleportedLocation;
						this.Teleport(vector, true, false);
						flag = true;
					}
				}
				if (quest == null && !flag2 && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
				{
					float num = 3f;
					if (Vector2.Distance(this.gc.exitPoint.tr.position, this.tr.position) < num + 3f)
					{
						if (this.gc.quests.mainQuestList.Count > 0 && this.teleportFailTries < this.gc.quests.mainQuestList.Count)
						{
							this.teleportFailTries++;
							this.TeleportToObjective();
							return;
						}
						this.teleportFailTries = 0;
						this.gc.audioHandler.Play(this, "CantDo");
						this.SayDialogue("CantTeleportTooCloseObject");
						return;
					}
					else
					{
						if (vector2 != Vector2.zero)
						{
							vector = this.gc.tileInfo.FindLocationNearLocation(vector2, null, 0.32f, 1.28f, true, true, false, true);
						}
						else
						{
							this.lastTeleportedQuest = quest;
							this.lastTeleportedLocation = this.FindTeleportLocation(this.gc.exitPoint.tr.position, "S");
							vector = this.lastTeleportedLocation;
						}
						this.Teleport(vector, true, false);
						flag = true;
					}
				}
				this.teleportFailTries = 0;
				if (this.gc.levelType == "Tutorial")
				{
					if (this.gc.tutorial.tutorialPart == "QuickTeleport" || this.gc.tutorial.tutorialPart == "CompleteMission")
					{
						for (int n = 0; n < this.gc.objectRealList.Count; n++)
						{
							if (this.gc.objectRealList[n].objectName == "Generator" && Vector2.Distance(this.tr.position, this.gc.objectRealList[n].tr.position) > 8f)
							{
								quest = this.gc.quests.unchangingQuestList[0];
								this.Teleport(new Vector2(47.3f, 66.2f));
								return;
							}
						}
					}
					this.gc.audioHandler.Play(this, "CantDo");
					return;
				}
				if (flag && (this.gc.coopMode || this.gc.fourPlayerMode) && vector != Vector2.zero)
				{
					this.TeleportMultiple(vector);
				}
				if (!flag)
				{
					this.gc.audioHandler.Play(this, "CantDo");
					this.SayDialogue("CantTeleportNoDiscoveries");
				}
			}
		}
	}

	public void TeleportMultiple(Vector2 myLocation)
	{
		if (this.gc.coopMode)
		{
			if (this.isPlayer == 1 && this.gc.splitScreenMode == "Full")
			{
				this.gc.playerAgent2.Teleport(this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 0.32f, 1.28f, true, true, false, true), true, false);
				return;
			}
			if (this.isPlayer == 2 && this.gc.splitScreenMode == "Full")
			{
				this.gc.playerAgent.Teleport(this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 0.32f, 1.28f, true, true, false, true), true, false);
				return;
			}
			if (this.isPlayer == 1 && this.gc.playerAgent2.ghost)
			{
				this.gc.playerAgent2.Teleport(this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 0.32f, 1.28f, true, true, false, true), true, false);
				return;
			}
			if (this.isPlayer == 2 && this.gc.playerAgent.ghost)
			{
				this.gc.playerAgent.Teleport(this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 0.32f, 1.28f, true, true, false, true), true, false);
				return;
			}
		}
		else if (this.gc.fourPlayerMode)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent != this)
				{
					if (this.gc.splitScreenModeFourPlayer == "Full")
					{
						agent.Teleport(this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 0.32f, 1.28f, true, true, false, true), true, false);
					}
					else if (agent.ghost)
					{
						agent.Teleport(this.gc.tileInfo.FindLocationNearLocation(myLocation, null, 0.32f, 1.28f, true, true, false, true), true, false);
					}
				}
			}
		}
	}

	public void SetTeleportQuest(Quest myQuest)
	{
		for (int i = 0; i < this.gc.quests.mainQuestList.Count; i++)
		{
			if (myQuest == this.gc.quests.mainQuestList[i])
			{
				this.teleportQuestNum = i;
				if (myQuest.questGiver != null)
				{
					this.teleportToOptionalQuest = true;
				}
			}
		}
	}

	public void ResetTeleportQuest()
	{
		this.teleportQuestNum = 0;
	}

	public void ExitLevelNPC()
	{
		for (int i = 0; i < this.inventory.InvItemList.Count; i++)
		{
			InvItem invItem = this.inventory.InvItemList[i];
			if (invItem.questItem || invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination")
			{
				this.inventory.DropItem(invItem);
			}
		}
		this.reachedExit = true;
		if (this.slaveWantsToExit && this.slaveOwners.Count > 0)
		{
			this.gc.quests.AddBigQuestPoints(this.slaveOwners[0], "DeliverSlave");
		}
		if (this.nonQuestObjectMarker != null)
		{
			global::UnityEngine.Object.Destroy(this.nonQuestObjectMarker.gameObject);
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(this.objectNetID);
			}
		}
		this.statusEffects.RemoveAllStatusEffectsNotBetweenLevels();
		this.SpawnParticleEffect("Spawn", this.tr.position);
		this.gc.audioHandler.Play(this, "SpawnOnClients");
		base.GetComponent<CircleCollider2D>().enabled = false;
		this.statusEffects.FreeSlavesOnDeath();
		this.statusEffects.Disappear();
		this.objectMult.Disappear();
		this.gc.exitPoint.EmployeesExit(this);
		if (this.gc.serverPlayer && this.danger != null)
		{
			this.danger.DestroyLate();
		}
		this.fakeDead = true;
	}

	public void SetFinalDestPosition(Vector3 myPos)
	{
		this.hasFinalDestPosition = true;
		this.finalDestPosition = myPos;
		if (this.previousFinalDestPosition != myPos)
		{
			this.previousFinalDestPosition = this.finalDestPosition;
			this.newTargetPosition = true;
		}
	}

	public void SetFinalDestObject(PlayfieldObject myObject)
	{
		this.finalDestObject = myObject;
		if (myObject == null)
		{
			this.hasFinalDestObject = false;
			return;
		}
		this.hasFinalDestObject = true;
		if (this.previousFinalDestPosition.x != myObject.curPosition.x && this.previousFinalDestPosition.y != myObject.curPosition.y)
		{
			this.previousFinalDestPosition = myObject.curPosition;
			this.newTargetPosition = true;
		}
	}

	public void SetSimpleSmoothModifier()
	{
		bool flag = true;
		if (this.warZoneAgent || this.inCombat || this.hasFollowing)
		{
			flag = false;
		}
		if (this.isPlayer != 0)
		{
			flag = true;
		}
		if (flag)
		{
			if (!this.simpleSmoothModifier.enabled)
			{
				this.simpleSmoothModifier.enabled = true;
				return;
			}
		}
		else if (this.simpleSmoothModifier.enabled)
		{
			this.simpleSmoothModifier.enabled = false;
		}
	}

	public void SetFleeDontMakeNoise()
	{
		base.StartCoroutine(this.SetFleeDontMakeNoise2());
	}

	private IEnumerator SetFleeDontMakeNoise2()
	{
		this.fleeDontMakeNoise = true;
		yield return new WaitForSeconds(0.2f);
		this.fleeDontMakeNoise = false;
		yield break;
	}

	public IEnumerator JustTeleportedToOtherPlayer()
	{
		yield return new WaitForSeconds(0.1f);
		base.StartCoroutine(this.DisplayPlayerIndicator(3f));
		yield break;
	}

	public IEnumerator JustSpawned()
	{
		this.justSpawned = true;
		yield return new WaitForSeconds(0.2f);
		this.justSpawned = false;
		yield break;
	}

	public IEnumerator JustSpawnedFourPlayer()
	{
		this.justSpawnedFourPlayer = true;
		yield return new WaitForSeconds(0.2f);
		this.justSpawnedFourPlayer = false;
		yield break;
	}

	public IEnumerator JustSpawnedNoHitbox()
	{
		this.EnableHitboxes(false);
		yield return new WaitForSeconds(0.3f);
		this.EnableHitboxes(true);
		yield break;
	}

	public IEnumerator StartedFire(bulletStatus bulletType)
	{
		this.gun.timeSinceLastExtendedFire = 0f;
		yield return new WaitForSeconds(0.15f);
		float num = 0.1f;
		if (!this.localPlayer && (!this.gc.serverPlayer || this.isPlayer != 0) && bulletType == bulletStatus.GhostBlaster)
		{
			num = 0.2f;
		}
		if (this.gun.timeSinceLastExtendedFire > num || this.disappeared || this.teleporting)
		{
			this.gc.audioHandler.Fade(this, "FlamethrowerFire");
			this.gc.audioHandler.Fade(this, "FlamethrowerLoop");
			this.gc.audioHandler.Fade(this, "GhostGibberFire");
			this.gc.audioHandler.Fade(this, "GhostGibberLoop");
			this.gc.audioHandler.Fade(this, "LeafBlowerFire");
			this.gc.audioHandler.Fade(this, "LeafBlowerLoop");
			this.gc.audioHandler.Fade(this, "FireExtinguisherFire");
			this.gc.audioHandler.Fade(this, "FireExtinguisherLoop");
			this.gc.audioHandler.Fade(this, "WaterCannonFire");
			this.gc.audioHandler.Fade(this, "WaterCannonLoop");
			this.gc.audioHandler.Fade(this, "ResearchGunFire");
			this.gc.audioHandler.Fade(this, "ResearchGunLoop");
		}
		yield break;
	}

	public IEnumerator ChangeJobBig(string newJob)
	{
		yield return new WaitForSeconds(0.3f);
		this.jobBig = newJob;
		this.jobBigCode = this.GetJobCode(this.jobBig);
		yield break;
	}

	public jobType GetJobCode(string jobString)
	{
		jobType jobType = jobType.None;
		if (jobString != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(jobString);
			if (num <= 2326625680U)
			{
				if (num <= 2074503819U)
				{
					if (num != 215504467U)
					{
						if (num != 1598447720U)
						{
							if (num == 2074503819U)
							{
								if (jobString == "GetDrink")
								{
									jobType = jobType.GetDrink;
								}
							}
						}
						else if (jobString == "GetSupplies")
						{
							jobType = jobType.GetSupplies;
						}
					}
					else if (jobString == "LockpickDoor")
					{
						jobType = jobType.LockpickDoor;
					}
				}
				else if (num != 2090451681U)
				{
					if (num != 2166136261U)
					{
						if (num == 2326625680U)
						{
							if (jobString == "Follow")
							{
								jobType = jobType.Follow;
							}
						}
					}
					else if (jobString != null)
					{
						if (jobString.Length == 0)
						{
							jobType = jobType.None;
						}
					}
				}
				else if (jobString == "UseToilet")
				{
					jobType = jobType.UseToilet;
				}
			}
			else if (num <= 3049840629U)
			{
				if (num != 2343121693U)
				{
					if (num != 2627622646U)
					{
						if (num == 3049840629U)
						{
							if (jobString == "GoHere")
							{
								jobType = jobType.GoHere;
							}
						}
					}
					else if (jobString == "GetDrugs")
					{
						jobType = jobType.GetDrugs;
					}
				}
				else if (jobString == "Attack")
				{
					jobType = jobType.Attack;
				}
			}
			else if (num != 3153287644U)
			{
				if (num != 3944069668U)
				{
					if (num == 4165557246U)
					{
						if (jobString == "Ruckus")
						{
							jobType = jobType.Ruckus;
						}
					}
				}
				else if (jobString == "UseATM")
				{
					jobType = jobType.UseATM;
				}
			}
			else if (jobString == "HackSomething")
			{
				jobType = jobType.HackSomething;
			}
		}
		return jobType;
	}

	public string GetCodeFromJob(int jobInt)
	{
		string text = "";
		switch (jobInt)
		{
		case 0:
			text = "None";
			break;
		case 1:
			text = "Follow";
			break;
		case 2:
			text = "GoHere";
			break;
		case 3:
			text = "Ruckus";
			break;
		case 4:
			text = "Attack";
			break;
		case 5:
			text = "LockpickDoor";
			break;
		case 6:
			text = "HackSomething";
			break;
		case 7:
			text = "UseToilet";
			break;
		case 8:
			text = "GetSupplies";
			break;
		case 9:
			text = "GetDrugs";
			break;
		case 10:
			text = "GetDrink";
			break;
		case 11:
			text = "UseATM";
			break;
		}
		return text;
	}

	public void ClearSlaveOwners()
	{
		for (int i = 0; i < this.slaveOwners.Count; i++)
		{
			if (this.slaveOwners[i] != null)
			{
				this.slaveOwners[i].slavesOwned.Remove(this);
			}
		}
		this.slaveOwners.Clear();
	}

	public void CauseLockdown()
	{
		float num = 99999f;
		AlarmButton alarmButton = null;
		for (int i = 0; i < this.gc.objectRealListWithDestroyed.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealListWithDestroyed[i];
			if (objectReal.objectName == "AlarmButton" && objectReal != null)
			{
				AlarmButton alarmButton2 = (AlarmButton)objectReal;
				float num2 = Vector2.Distance(this.curPosition, objectReal.curPosition);
				if (num2 < num && !alarmButton2.noLockdown)
				{
					alarmButton = alarmButton2;
					num = num2;
				}
			}
		}
		if (alarmButton != null)
		{
			alarmButton.DoLockdown(false);
		}
	}

	public void SetChangeElectionPoints(Agent myPlayer)
	{
		if (this.gc.serverPlayer && !myPlayer.localPlayer)
		{
			myPlayer.objectMult.CallRpcChangeElectionPoints(this.objectNetID);
		}
		if (this.gc.multiplayerMode)
		{
			this.changeElectionPoints = 1;
			return;
		}
		if (myPlayer.isPlayer == 1)
		{
			this.changeElectionPoints = 1;
			return;
		}
		if (myPlayer.isPlayer == 2)
		{
			this.changeElectionPoints2 = 1;
			return;
		}
		if (myPlayer.isPlayer == 3)
		{
			this.changeElectionPoints3 = 1;
			return;
		}
		if (myPlayer.isPlayer == 4)
		{
			this.changeElectionPoints4 = 1;
		}
	}

	public void ChangeMainElectionScore(int numPoints)
	{
		if (this.gc.serverPlayer && !this.localPlayer)
		{
			this.objectMult.CallRpcChangeMainElectionScore(numPoints);
		}
		this.gc.sessionData.electionScore[this.isPlayer] += numPoints;
	}

	public Quest GetCurrentQuest()
	{
		Quest quest = null;
		if (this.startingChunkReal != null)
		{
			quest = this.startingChunkReal.finalQuest;
		}
		else
		{
			if (this.killForQuest != null)
			{
				quest = this.killForQuest;
			}
			else if (this.rescueForQuest != null)
			{
				quest = this.rescueForQuest;
			}
			else if (this.questGiverQuest != null)
			{
				quest = this.questGiverQuest;
			}
			else if (this.questEnderQuest != null)
			{
				quest = this.questEnderQuest;
			}
			if (quest == null)
			{
				for (int i = 0; i < this.gangMembers.Count; i++)
				{
					Agent agent = this.gangMembers[i];
					if (agent.killForQuest != null)
					{
						quest = agent.killForQuest;
					}
					else if (agent.rescueForQuest != null)
					{
						quest = agent.rescueForQuest;
					}
					else if (agent.questGiverQuest != null)
					{
						quest = agent.questGiverQuest;
					}
					else if (agent.questEnderQuest != null)
					{
						quest = agent.questEnderQuest;
					}
				}
			}
		}
		return quest;
	}

	public bool QuestInvolvementFull()
	{
		return this.questGiverQuest != null || this.questEnderQuest != null || this.rescueForQuest != null || this.killForQuest != null;
	}

	public override bool StreamingDontDisappear(bool secondPass)
	{
		base.StreamingDontDisappear(secondPass);
		if (this.isQuestObject || this.hasQuestGiverQuest || this.hasQuestEnderQuest || this.hasEmployer)
		{
			return true;
		}
		if (!secondPass)
		{
			for (int i = 0; i < this.gangMembers.Count; i++)
			{
				if (this.gangMembers[i].StreamingDontDisappear(true))
				{
					return true;
				}
			}
			for (int j = 0; j < this.slaveOwners.Count; j++)
			{
				if (this.slaveOwners[j].StreamingDontDisappear(true))
				{
					return true;
				}
			}
			for (int k = 0; k < this.slavesOwned.Count; k++)
			{
				if (this.slavesOwned[k].StreamingDontDisappear(true))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SetGangMuggingOff()
	{
		if (this.gang != 0)
		{
			bool flag = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].gangMugging == this.gang)
				{
					this.gc.playerAgentList[i].gangMugging = 0;
					flag = true;
				}
			}
			if (flag)
			{
				for (int j = 0; j < this.gangMembers.Count; j++)
				{
					this.gangMembers[j].hasMugged = true;
					this.gangMembers[j].doingMugging = -1;
				}
				this.objectMult.SetGangMuggingOff();
			}
		}
	}

	public void Trip(Item causerObject)
	{
		if (!this.Tripped() && this.agentHitboxScript.wholeBodyMode == 0 && !this.butlerBot && !this.mechEmpty)
		{
			this.agentHitboxScript.MustRefresh();
			this.statusEffects.ExitBox(false);
			this.SetBitingAgent(null);
			this.agentHitboxScript.wholeBodyMode = 2;
			this.movement.StopChargingForward();
			this.tripped = true;
			this.trippedLocal = true;
			this.wholeBody.damagerItem = causerObject;
			if (this.isPlayer > 0)
			{
				if (this.localPlayer)
				{
					this.gc.playerControl.SetCantPressGameplayButtons("Trip", 1, this.isPlayer - 1);
					return;
				}
			}
			else if (this.mostRecentGoal == "Battle")
			{
				this.battlingBeforeTrip = true;
			}
		}
	}

	public void UnTrip()
	{
		if (this.Tripped())
		{
			this.tripped = false;
			this.trippedLocal = false;
		}
		if (this.isPlayer > 0 && this.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Trip", 0, this.isPlayer - 1);
		}
	}

	public void UnJump()
	{
		if (this.jumped)
		{
			this.jumped = false;
			this.stomping = false;
			this.stomping2 = false;
		}
		if (this.isPlayer > 0 && this.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Jump", 0, this.isPlayer - 1);
		}
	}

	public void Jump()
	{
		if (this.jumped)
		{
			return;
		}
		this.agentHitboxScript.MustRefresh();
		this.objectMult.Jump(this.stomping);
		if (this.stomping)
		{
			this.gun.HideGun();
		}
		this.statusEffects.ExitBox(false);
		this.SetBitingAgent(null);
		this.movement.StopChargingForward();
		Quaternion.AngleAxis(this.tr.rotation.z - 90f, Vector3.forward) * Vector3.up;
		this.jumped = true;
		this.agentHitboxScript.ExitWater();
	}

	public void Suicide()
	{
		Debug.Log(string.Concat(new string[]
		{
			"Suicide ",
			this.gc.playerAgent.dead.ToString(),
			" - ",
			this.gc.playerAgent.finishedLevelImmediate.ToString(),
			" - ",
			this.gc.playerAgent.suicided.ToString()
		}));
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				if (((!this.gc.playerAgent.dead && !this.gc.playerAgent.teleporting) || this.gc.playerAgent.finishedLevelImmediate) && !this.gc.playerAgent.suicided)
				{
					this.gc.playerAgent.objectMult.SendChatAnnouncement("Suicided", "", "");
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						if (this.gc.playerAgentList[i] != this.gc.playerAgent)
						{
							this.gc.playerAgentList[i].objectMult.CallRpcSuicide(this.gc.menuGUI.demoOver);
							this.gc.playerAgentList[i].finishedLevel = false;
							this.gc.playerAgentList[i].finishedLevelImmediate = false;
							this.gc.playerAgentList[i].finishedLevelImmediateMult = false;
							this.gc.playerAgentList[i].fakeDead = false;
							this.gc.playerAgentList[i].suicided = true;
						}
					}
					this.SuicideMult();
					return;
				}
				if (!this.gc.playerAgent.suiciding && this.gc.playerAgent.teleporting)
				{
					this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.SuicideWhenPossible());
					return;
				}
			}
		}
		else
		{
			if (((!this.gc.playerAgent.dead && !this.gc.playerAgent.teleporting) || this.gc.playerAgent.finishedLevelImmediate) && !this.gc.playerAgent.suicided)
			{
				this.gc.playerAgent.finishedLevel = false;
				this.gc.playerAgent.finishedLevelImmediate = false;
				this.gc.playerAgent.fakeDead = false;
				this.gc.finishedLevel = false;
				this.gc.playerAgent.suicided = true;
				this.gc.playerAgent.statusEffects.RemoveStatusEffect("Invincible", false);
				if (!this.gc.playerAgent.ghost)
				{
					if (this.gc.levelFeelingsScript.giantBombsExploded)
					{
						this.gc.playerAgent.deathMethod = "GiantBomb";
						this.gc.playerAgent.deathKiller = "Self";
					}
					else
					{
						this.gc.playerAgent.deathMethod = "Suicide";
						this.gc.playerAgent.deathKiller = "Self";
					}
				}
				this.gc.playerAgent.statusEffects.ChangeHealth(-200f);
				this.gc.ScreenShake(0.5f, 40f, this.gc.playerAgent.tr.position, null);
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 3f, null, null, this);
			}
			else if (!this.gc.playerAgent.suiciding)
			{
				this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.SuicideWhenPossible());
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					Agent agent = this.gc.playerAgentList[j];
					string[] array = new string[10];
					array[0] = "Suicide Coop: ";
					int num = 1;
					Agent agent2 = agent;
					array[num] = ((agent2 != null) ? agent2.ToString() : null);
					array[2] = " - ";
					array[3] = agent.dead.ToString();
					array[4] = " - ";
					array[5] = agent.finishedLevelImmediate.ToString();
					array[6] = " - ";
					array[7] = agent.suicided.ToString();
					array[8] = " - ";
					array[9] = agent.isPlayer.ToString();
					Debug.Log(string.Concat(array));
					if (((!agent.dead && !agent.teleporting) || agent.finishedLevelImmediate) && !agent.suicided)
					{
						agent.finishedLevel = false;
						agent.finishedLevelImmediate = false;
						agent.fakeDead = false;
						this.gc.finishedLevel = false;
						agent.suicided = true;
						if (agent.isPlayer > 1)
						{
							agent.statusEffects.RemoveStatusEffect("Invincible", false);
							if (!agent.ghost)
							{
								if (this.gc.levelFeelingsScript.giantBombsExploded)
								{
									agent.deathMethod = "GiantBomb";
									agent.deathKiller = "Self";
								}
								else
								{
									agent.deathMethod = "Suicide";
									agent.deathKiller = "Self";
								}
							}
							agent.statusEffects.ChangeHealth(-200f);
							this.gc.ScreenShake(0.5f, 40f, agent.tr.position, null);
							this.gc.spawnerMain.SpawnNoise(agent.tr.position, 3f, null, null, agent);
						}
					}
					else if (!agent.suiciding && agent.isPlayer > 1)
					{
						agent.StartCoroutine(agent.SuicideWhenPossible());
					}
				}
			}
		}
	}

	public void SuicideMult()
	{
		Debug.Log("SuicideMult " + this.gc.playerAgent.suicided.ToString() + " - " + this.gc.playerAgent.suiciding.ToString());
		if (!this.gc.playerAgent.suicided)
		{
			this.gc.playerAgent.finishedLevel = false;
			this.gc.playerAgent.finishedLevelImmediate = false;
			this.gc.playerAgent.finishedLevelImmediateMult = false;
			this.gc.playerAgent.fakeDead = false;
			this.gc.finishedLevel = false;
			this.gc.playerAgent.suicided = true;
			this.gc.playerAgent.statusEffects.RemoveStatusEffect("Invincible", false);
			this.gc.playerAgent.resurrect = false;
			if (!this.gc.playerAgent.ghost)
			{
				if (this.gc.levelFeelingsScript.giantBombsExploded)
				{
					this.gc.playerAgent.deathMethod = "GiantBomb";
					this.gc.playerAgent.deathKiller = "Self";
				}
				else
				{
					this.gc.playerAgent.deathMethod = "Suicide";
					this.gc.playerAgent.deathKiller = "Self";
				}
			}
			this.gc.playerAgent.statusEffects.ChangeHealth(-200f);
			this.gc.ScreenShake(0.5f, 40f, this.gc.playerAgent.tr.position, null);
			this.gc.spawnerMain.SpawnNoise(this.tr.position, 3f, null, null, this);
			if (this.gc.serverPlayer)
			{
				this.objectMult.AllDead(true);
			}
			base.StartCoroutine(this.QuestNotificationFailSafe());
			return;
		}
		if (!this.gc.playerAgent.suiciding)
		{
			this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.SuicideWhenPossible());
		}
	}

	private IEnumerator QuestNotificationFailSafe()
	{
		yield return new WaitForSeconds(3f);
		if (!this.mainGUI.questNotification.gameIsOver)
		{
			base.StartCoroutine(this.gc.mainGUI.questNotification.Dead());
		}
		yield break;
	}

	private IEnumerator SuicideWhenPossible()
	{
		this.suiciding = true;
		while (this.dead || this.ghost)
		{
			yield return null;
		}
		if (!this.gc.mainGUI.questNotification.gameIsOver)
		{
			this.Suicide();
		}
		yield break;
	}

	public void SetBrainActive(bool isActive)
	{
		if (isActive)
		{
			if (!this.brain.active && this.go != null)
			{
				this.brain.active = true;
				this.gc.activeBrainAgentListIDs.Add(this.agentID);
				this.gc.activeBrainAgentList.Add(this);
				if (!this.gc.agentFixedUpdateList.Contains(this))
				{
					this.gc.agentFixedUpdateList.Add(this);
				}
				this.gc.lastSawAgentList.Add(this);
				return;
			}
		}
		else if (this.brain.active)
		{
			this.brain.active = false;
			this.gc.activeBrainAgentListIDs.Remove(this.agentID);
			this.gc.activeBrainAgentList.Remove(this);
			if (!this.dead || this.deadFiveSeconds || this.warZoneAgent)
			{
				this.gc.agentFixedUpdateList.Remove(this);
			}
			if ((!this.dead || this.teleporting || this.FellInHole()) && !this.frozen)
			{
				this.gc.lastSawAgentList.Remove(this);
			}
			List<Relationship> relList = this.relationships.RelList;
			for (int i = 0; i < relList.Count; i++)
			{
				relList[i].hasLOS = false;
				relList[i].hasLOS360 = false;
			}
		}
	}

	public void TattleOnAgent(Agent myAgent)
	{
		base.StartCoroutine(this.TattleOnAgent2(myAgent));
	}

	private IEnumerator TattleOnAgent2(Agent myAgent)
	{
		this.tattledOnAgents.Add(myAgent);
		yield return new WaitForSeconds(30f);
		while (this.gc.lockdown)
		{
			yield return null;
		}
		this.tattledOnAgents.Remove(myAgent);
		yield break;
	}

	public void SetOpponent(Agent myOpponent)
	{
		if (myOpponent == null)
		{
			this.hasOpponent = false;
			this.opponentID = -1;
		}
		else
		{
			this.hasOpponent = true;
			this.SetInCombatRecently();
			myOpponent.SetInCombatRecently();
			this.opponentID = myOpponent.agentID;
		}
		this.opponent = myOpponent;
	}

	public void SetPreviousOpponent(Agent myPreviousOpponent)
	{
		if (myPreviousOpponent == null)
		{
			this.hasPreviousOpponent = false;
		}
		else
		{
			this.hasPreviousOpponent = true;
		}
		this.previousOpponent = myPreviousOpponent;
	}

	public void SetEmployer(Agent myEmployer)
	{
		if (myEmployer == null)
		{
			this.hasEmployer = false;
			this.employer = null;
			this.oma.cantDoMoreTasks = false;
			return;
		}
		if (this.relationships.CanJoinParty(myEmployer))
		{
			this.hasEmployer = true;
			this.employer = myEmployer;
		}
	}

	public void SetEmployerNullLate()
	{
		base.StartCoroutine(this.SetEmployerNullLate2());
	}

	private IEnumerator SetEmployerNullLate2()
	{
		yield return null;
		this.SetEmployer(null);
		yield break;
	}

	public void SetPreviousEmployer(Agent myPreviousEmployer)
	{
		if (myPreviousEmployer == null)
		{
			this.hasPreviousEmployer = false;
		}
		else
		{
			this.hasPreviousEmployer = true;
		}
		this.previousEmployer = myPreviousEmployer;
	}

	public void SetFormerEmployer(Agent myFormerEmployer)
	{
		if (myFormerEmployer == null)
		{
			this.hasFormerEmployer = false;
		}
		else
		{
			this.hasFormerEmployer = true;
		}
		this.formerEmployer = myFormerEmployer;
	}

	public void SetJustHitByAgent(Agent myJustHitByAgent)
	{
		if (myJustHitByAgent == null)
		{
			this.hasJustHitByAgent = false;
			myJustHitByAgent = this.gc.dummyAgent;
			return;
		}
		if (myJustHitByAgent == this.gc.dummyAgent)
		{
			this.hasJustHitByAgent = false;
		}
		else
		{
			this.hasJustHitByAgent = true;
		}
		this.justHitByAgent = myJustHitByAgent;
	}

	public void SetArrestingAgent(Agent myArrestingAgent)
	{
		if (myArrestingAgent == null)
		{
			this.hasArrestingAgent = false;
		}
		else
		{
			this.hasArrestingAgent = true;
		}
		this.arrestingAgent = myArrestingAgent;
	}

	public void SetBitingAgent(Agent myBitingAgent)
	{
		if (myBitingAgent == null)
		{
			this.hasBitingAgent = false;
		}
		else
		{
			this.hasBitingAgent = true;
		}
		this.bitingAgent = myBitingAgent;
	}

	public void SetGettingArrestedByAgent(Agent myGettingArrestedByAgent)
	{
		if (myGettingArrestedByAgent == null)
		{
			this.hasGettingArrestedByAgent = false;
			this.melee.meleeContainerAnim.enabled = false;
		}
		else
		{
			this.hasGettingArrestedByAgent = true;
			this.melee.meleeContainerAnim.enabled = true;
		}
		this.gettingArrestedByAgent = myGettingArrestedByAgent;
	}

	public void SetGettingBitByAgent(Agent myGettingBitByAgent)
	{
		if (myGettingBitByAgent == null)
		{
			this.hasGettingBitByAgent = false;
		}
		else
		{
			this.hasGettingBitByAgent = true;
		}
		this.objectMult.gettingBitByAgent = myGettingBitByAgent;
	}

	public void SetStealingFromAgent(Agent myStealingFromAgent)
	{
		if (myStealingFromAgent == null)
		{
			this.hasStealingFromAgent = false;
		}
		else
		{
			this.hasStealingFromAgent = true;
		}
		this.stealingFromAgent = myStealingFromAgent;
	}

	public void SetBitingTarget(Agent myBitingTarget)
	{
		if (myBitingTarget == null)
		{
			this.hasBitingTarget = false;
		}
		else
		{
			this.hasBitingTarget = true;
		}
		this.bitingTarget = myBitingTarget;
	}

	public void SetCannibalizingTarget(Agent myCannibalizingTarget)
	{
		if (myCannibalizingTarget == null)
		{
			this.hasCannibalizingTarget = false;
		}
		else
		{
			this.hasCannibalizingTarget = true;
		}
		this.cannibalizingTarget = myCannibalizingTarget;
	}

	public void SetGoGettingTarget(Item myGoGettingTarget)
	{
		if (myGoGettingTarget == null)
		{
			this.hasGoGettingTarget = false;
		}
		else
		{
			this.hasGoGettingTarget = true;
		}
		this.goGettingTarget = myGoGettingTarget;
	}

	public void SetFollowing(Agent myFollowing)
	{
		if (myFollowing == null)
		{
			this.hasFollowing = false;
			this.followingNum = 0;
		}
		else
		{
			this.hasFollowing = true;
			this.followingNum = myFollowing.agentID;
		}
		this.following = myFollowing;
	}

	public void SetTempRun(bool isOn, float runTime)
	{
		if (runTime != 0f && !this.tempRun && isOn)
		{
			base.StartCoroutine(this.SetTempRun2(runTime));
		}
		this.tempRun = isOn;
	}

	private IEnumerator SetTempRun2(float runTime)
	{
		yield return new WaitForSeconds(runTime);
		this.tempRun = false;
		yield break;
	}

	public bool AgentOnCamera()
	{
		if (this.isPlayer != 0)
		{
			this.onCamera = true;
			return true;
		}
		if (this.gc.serverPlayer)
		{
			if ((!this.brain.active && !this.oma._dead && !this.frozen && !this.wasPossessed2 && this.gc.serverPlayer && this.gc.loadCompleteReally && !this.gc.loadLevel.recentlyStartedLevel && !this.oma.mindControlled) || this.objectAgent)
			{
				this.onCamera = false;
				return false;
			}
		}
		else if ((!this.brain.active && !this.dead && !this.frozen && !this.wasPossessed2 && this.gc.serverPlayer && this.gc.loadCompleteReally && !this.gc.loadLevel.recentlyStartedLevel) || this.objectAgent)
		{
			this.onCamera = false;
			return false;
		}
		Vector2 vector = this.tr.position;
		Vector2 vector2 = this.gc.playerAgent.agentCamera.originalCamera.WorldToViewportPoint(vector);
		if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
		{
			this.onCamera = true;
			return true;
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			vector2 = this.gc.playerAgent2.agentCamera.originalCamera.WorldToViewportPoint(vector);
			if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
			{
				this.onCamera = true;
				return true;
			}
			if (this.gc.fourPlayerMode)
			{
				vector2 = this.gc.playerAgent3.agentCamera.originalCamera.WorldToViewportPoint(vector);
				if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
				{
					this.onCamera = true;
					return true;
				}
				if (!this.gc.sessionDataBig.threePlayer)
				{
					vector2 = this.gc.playerAgent4.agentCamera.originalCamera.WorldToViewportPoint(vector);
					if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
					{
						this.onCamera = true;
						return true;
					}
				}
			}
		}
		this.onCamera = false;
		return false;
	}

	public bool AgentOnCameraQuick(Agent playerAgent)
	{
		if (this.gc.serverPlayer)
		{
			if ((!this.brain.active && !this.oma._dead && !this.frozen && !this.wasPossessed2 && this.gc.serverPlayer) || this.objectAgent)
			{
				return false;
			}
		}
		else if ((!this.brain.active && !this.dead && !this.frozen && !this.wasPossessed2 && this.gc.serverPlayer) || this.objectAgent)
		{
			return false;
		}
		Vector2 vector = this.tr.position;
		Vector2 vector2 = this.gc.playerAgent.agentCamera.originalCamera.WorldToViewportPoint(vector);
		switch (playerAgent.isPlayer)
		{
		case 2:
			vector2 = playerAgent.agentCamera.originalCamera.WorldToViewportPoint(vector);
			break;
		case 3:
			vector2 = playerAgent.agentCamera.originalCamera.WorldToViewportPoint(vector);
			break;
		case 4:
			vector2 = playerAgent.agentCamera.originalCamera.WorldToViewportPoint(vector);
			break;
		}
		return vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f;
	}

	public void OnCameraFirstTime()
	{
		this.onCameraOnce = true;
		base.StartCoroutine(this.OnCameraFirstTime2());
	}

	private IEnumerator OnCameraFirstTime2()
	{
		this.agentHitboxScript.headAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		this.agentHitboxScript.armsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		this.agentHitboxScript.legsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		this.agentHitboxScript.legsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		this.objectSprite.MouseOrTargetExit(this);
		yield return null;
		this.onCameraOnce2 = true;
		yield return null;
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.agentHitboxScript.headAnim.cullingMode = AnimatorCullingMode.CullCompletely;
		this.agentHitboxScript.armsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
		this.agentHitboxScript.legsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
		this.agentHitboxScript.legsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
		yield break;
	}

	public void SetLightBrightness(bool isDead)
	{
		if ((this.brain.active || isDead) && !this.isDummy && this.onCamera)
		{
			int num = 96;
			Vector2 vector = this.curPosLateUpdate;
			List<LightReal> lightRealsAmbientList = this.gc.lightRealsAmbientList;
			int count = lightRealsAmbientList.Count;
			for (int i = 0; i < count; i++)
			{
				LightReal lightReal = lightRealsAmbientList[i];
				if (lightReal.startingChunk == this.curTileData.chunkID && this.curPosX - 12f < lightReal.curPosX && this.curPosX + 12f > lightReal.curPosX && this.curPosY - 12f < lightReal.curPosY && this.curPosY + 12f > lightReal.curPosY)
				{
					float num2 = Vector2.Distance(vector, lightReal.curPosition);
					if (num2 < 12f)
					{
						float num3;
						if (lightReal.tr.localScale.x == 6f)
						{
							num3 = Mathf.Clamp(num2 / 2.5f * 100f, 0f, 96f);
						}
						else
						{
							num3 = Mathf.Clamp(num2 / 5f * 100f, 0f, 96f);
						}
						num3 = Mathf.Clamp((float)num - Mathf.Abs(num3 - 96f), 0f, 96f);
						num = (int)num3;
					}
				}
			}
			int num4 = 0;
			List<Agent> agentList = this.gc.agentList;
			int count2 = agentList.Count;
			for (int j = 0; j < count2; j++)
			{
				Agent agent = agentList[j];
				if (!agent.invisible && !agent.objectAgent && this.agentID != agent.agentID && agent.onCamera && this.curPosX - 3.2f < agent.curPosX && this.curPosX + 3.2f > agent.curPosX && this.curPosY - 3.2f < agent.curPosY && this.curPosY + 3.2f > agent.curPosY)
				{
					LightReal lightReal2 = agent.lightReal;
					float num5 = Vector2.Distance(vector, agent.curPosLateUpdate);
					if (num5 < 2.56f)
					{
						num4++;
						float num6 = Mathf.Clamp(num5 / 2f * 100f, 0f, (float)num);
						num6 = Mathf.Clamp((float)num - Mathf.Abs(num6 - (float)num), (float)(num - num4 * 6), (float)num);
						num = (int)num6;
					}
				}
			}
			if (this.isPlayer != 0 && this.localPlayer)
			{
				if (!this.checkedRogueVision && this.gc.loadComplete)
				{
					if (this.gc.challenges.Contains("RogueVision") && this.gc.levelType != "HomeBase")
					{
						this.hasRogueVision = true;
					}
					this.checkedRogueVision = true;
				}
				if (this.hasRogueVision)
				{
					this.rogueLight.Color = new Color(this.rogueLight.Color.r, this.rogueLight.Color.g, this.rogueLight.Color.b, Mathf.Clamp((float)num / 255f * 0.75f, 0.175f, 0.25f));
				}
			}
			if (this.oldLightAlpha != num)
			{
				this.lightReal.fancyLight.alphaChanged = true;
				this.oldLightAlpha = num;
				Color32 color = this.lightReal.fancyLight.Color;
				this.lightReal.fancyLight.Color = new Color32(color.r, color.g, color.b, (byte)num);
			}
		}
	}

	public override void FinishedOperating()
	{
		base.FinishedOperating();
		this.agentInteractions.FinishedOperating(this);
	}

	public void RetreatIndoors()
	{
		if (this.zombified || this.ghost || this.inhuman)
		{
			return;
		}
		Vector3 vector = base.startingPosition;
		bool flag = false;
		int startingChunk = base.startingChunk;
		if (this.ownerID != 0)
		{
			base.startingPosition = this.gc.tileInfo.FindSafeIndoorChunk(this, 0);
			if (base.startingPosition != Vector2.zero)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			base.startingPosition = this.gc.tileInfo.FindSafeIndoorChunk(this, 1);
		}
		if (base.startingPosition == Vector2.zero)
		{
			base.startingPosition = this.gc.tileInfo.FindSafeIndoorChunk(this, 2);
		}
		if (base.startingPosition == Vector2.zero)
		{
			base.startingPosition = this.gc.tileInfo.FindSafeIndoorChunk(this, 3);
			if (base.startingPosition != Vector2.zero)
			{
				this.retreatedDesperate = true;
			}
		}
		if (base.startingPosition == Vector2.zero)
		{
			this.retreatedIndoors = true;
			this.retreatIndoorsCheck = false;
			this.SetDefaultGoal("WanderFar");
			return;
		}
		this.initialStartingChunk = base.startingChunk;
		base.startingChunk = this.gc.tileInfo.GetTileData(base.startingPosition).chunkID;
		this.SetDefaultGoal("WanderInOwnedProperty");
		this.spawnedInChunk = true;
		this.retreatedIndoors = true;
		this.retreatIndoorsCheck = false;
		if (this.ownerID != 0 && base.startingChunkRealDescription == "HedgeMaze" && !this.gc.tileInfo.IsIndoors(vector, false))
		{
			if (this.ownerID != 0)
			{
				this.initialOwnerID = this.ownerID;
			}
			this.ownerID = 0;
			if (this.mostRecentGoalCode == goalType.WanderInOwnedProperty)
			{
				this.pathing = 2;
			}
		}
		if (this.ownerID != 0 && base.startingChunk != startingChunk)
		{
			this.initialOwnerID = this.ownerID;
			this.ownerID = 0;
		}
		this.prisoner = 0;
		if (this.gang != 0)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.gang == this.gang)
				{
					agent.initialStartingChunk = agent.startingChunk;
					agent.startingChunk = base.startingChunk;
					agent.startingPosition = base.startingPosition;
					agent.SetDefaultGoal("WanderInOwnedProperty");
					agent.spawnedInChunk = true;
					agent.retreatedIndoors = true;
					agent.retreatIndoorsCheck = false;
				}
			}
		}
	}

	public void SetRunBackToPosition(bool runBack)
	{
		if (runBack)
		{
			this.runBackToPosition = true;
			return;
		}
		if (!(this.gc.levelFeeling == "HarmAtIntervals") || this.ghost)
		{
			this.runBackToPosition = false;
			return;
		}
		if (!this.gc.tileInfo.IsIndoors(this.tr.position))
		{
			this.runBackToPosition = true;
			return;
		}
		this.runBackToPosition = false;
	}

	public void SetTraversable(string type)
	{
		int num = 1;
		int num2 = 2;
		int num3 = 4;
		int num4 = 8;
		int num5 = 16;
		int num6 = 32;
		int num7 = 64;
		int num8 = 128;
		int num9 = 256;
		int num10 = 512;
		int num11 = 1024;
		int num12 = 2048;
		int num13 = 0;
		if (type == "" && (this.curTraversable == "" || this.curTraversable == null))
		{
			type = "Normal";
		}
		else if (type == "")
		{
			type = this.curTraversable;
		}
		this.curTraversable = type;
		if (type != null)
		{
			uint num14 = <PrivateImplementationDetails>.ComputeStringHash(type);
			if (num14 <= 1269245059U)
			{
				if (num14 <= 575162590U)
				{
					if (num14 != 389688290U)
					{
						if (num14 == 575162590U)
						{
							if (type == "TraverseAll")
							{
								num13 = num | num2 | num3 | num9 | num5 | num4 | num7 | num8 | num6 | num10 | num11 | num12;
							}
						}
					}
					else if (type == "AvoidFireSpewer")
					{
						if (this.ownerID == 0 && this.employer == null)
						{
							num13 = num | num2 | num3 | num9 | num4 | num7 | num10 | num11 | num12;
						}
						else
						{
							num13 = num | num2 | num3 | num9 | num5 | num4 | num7 | num10 | num11 | num12;
						}
					}
				}
				else if (num14 != 817315518U)
				{
					if (num14 == 1269245059U)
					{
						if (type == "IgnoreFireSpewer")
						{
							if (this.ownerID == 0 && this.employer == null)
							{
								num13 = num | num2 | num3 | num9 | num8 | num10 | num11;
							}
							else
							{
								num13 = num | num2 | num3 | num9 | num5 | num8 | num10 | num11;
							}
						}
					}
				}
				else if (type == "AttackingDangerousObject")
				{
					num13 = num | num2 | num3 | num9 | num5 | num7 | num8 | num10 | num11 | num12;
				}
			}
			else if (num14 <= 1978093951U)
			{
				if (num14 != 1490954098U)
				{
					if (num14 == 1978093951U)
					{
						if (type == "NoDoors")
						{
							num13 = num | num2 | num3 | num9 | num5 | num7 | num8 | num10 | num11;
						}
					}
				}
				else if (type == "Normal")
				{
					if (this.mostRecentGoalCode == goalType.WalkToExit)
					{
						if (this.enforcer)
						{
							num13 = num | num2 | num3 | num9 | num5 | num6 | num11;
						}
						else
						{
							num13 = num | num2 | num3;
						}
					}
					else if (this.walkingToPlayerFirstTime)
					{
						num13 = num | num2 | num3 | num9 | num5 | num7 | num8 | num10 | num11;
					}
					else if (this.ownerID == 0 && this.employer == null && !this.zombified && (this.prisoner != 0 || this.spawnedInChunk || this.gc.levelType == "HomeBase" || this.curTileData.owner != 0))
					{
						if (this.firefighter || this.retreatedDesperate)
						{
							num13 = num | num2 | num3 | num9 | num5 | num6 | num11 | num10;
						}
						else if (this.retreatedIndoors)
						{
							num13 = num | num2 | num3 | num9 | num5 | num11 | num10;
						}
						else if (this.defaultGoalCode == goalType.Swim)
						{
							num13 = num | num2 | num3 | num11 | num10;
						}
						else
						{
							num13 = num | num2 | num3 | num11;
						}
					}
					else if (this.ownerID == 0 && this.employer == null && !this.zombified && !this.isMayor && !this.guardingMayor)
					{
						if (this.firefighter && this.mostRecentGoalCode == goalType.FindFire)
						{
							num13 = num | num2 | num3 | num9 | num5 | num6 | num11;
						}
						else if (this.defaultGoalCode == goalType.Swim)
						{
							num13 = num | num2 | num3 | num10;
						}
						else
						{
							num13 = num | num2 | num3;
						}
					}
					else if (this.employer != null || (this.zombified && this.employer != null))
					{
						if (this.enforcer)
						{
							num13 = num | num2 | num3 | num9 | num5 | num6 | num8 | num10 | num11;
						}
						else
						{
							num13 = num | num2 | num3 | num9 | num8 | num10 | num11;
						}
					}
					else if ((this.zombified && this.employer == null) || this.ghost)
					{
						num13 = num | num2 | num3 | num9 | num8 | num10 | num11 | num12;
					}
					else if (this.defaultGoalCode == goalType.Swim)
					{
						num13 = num | num2 | num3 | num9 | num5 | num11 | num10;
					}
					else
					{
						num13 = num | num2 | num3 | num9 | num5 | num11;
					}
				}
			}
			else if (num14 != 3680667918U)
			{
				if (num14 == 3793897641U)
				{
					if (type == "AttackFlee")
					{
						num13 = num | num2 | num3 | num9 | num5 | num7 | num8 | num10 | num11;
					}
				}
			}
			else if (type == "NoLasers")
			{
				if (this.ownerID == 0 && this.employer == null)
				{
					num13 = num | num2 | num3 | num9 | num4 | num7 | num8 | num10 | num11 | num12;
				}
				else
				{
					num13 = num | num2 | num3 | num9 | num5 | num6 | num4 | num7 | num8 | num10 | num11 | num12;
				}
			}
		}
		this.pathSeeker.traversableTags = num13;
	}

	public void EnableColliderIfPossible()
	{
		if ((this.gc.serverPlayer && (this.localPlayer || this.isPlayer == 0)) || (!this.gc.serverPlayer && this.localPlayer))
		{
			this.agentCollider.enabled = true;
		}
	}

	public void SetInvisible(bool isInvisible)
	{
		if (isInvisible)
		{
			this.invisible = true;
		}
		else
		{
			this.invisible = false;
		}
		if (!this.objectAgent)
		{
			this.objectSprite.agentColorDirty = true;
		}
	}

	public void SetRogueVisionInvisible(bool isInvisible)
	{
		if (isInvisible)
		{
			this.rogueVisionInvisible = true;
		}
		else
		{
			this.rogueVisionInvisible = false;
		}
		if (!this.objectAgent)
		{
			this.objectSprite.agentColorDirty = true;
		}
	}

	public void SetInCombatRecently()
	{
		this.inCombatRecently = true;
		this.inCombatRecentlyTime = 6f;
	}

	public void SetOverHole(bool isOver)
	{
		if (isOver)
		{
			this.overHole = true;
			return;
		}
		this.overHole = false;
	}

	public bool KnockedOut()
	{
		if (!this.gc.serverPlayer && this.localPlayer)
		{
			return this.knockedOutLocal;
		}
		return this.knockedOut;
	}

	public bool Tripped()
	{
		if (!this.gc.serverPlayer && this.localPlayer)
		{
			return this.trippedLocal;
		}
		return this.tripped;
	}

	public bool FellInHole()
	{
		if (!this.gc.serverPlayer && this.localPlayer)
		{
			return this.fellInHoleLocal;
		}
		return this.fellInHole;
	}

	public IEnumerator SetWalkingToPlayerFirstTime()
	{
		this.walkingToPlayerFirstTime = true;
		yield return new WaitForSeconds(8f);
		this.SetTraversable(this.curTraversable);
		this.walkingToPlayerFirstTime = false;
		yield break;
	}

	public IEnumerator AgentFell(Hole myHole, TrapDoor trapDoor)
	{
		if (this.isPlayer > 0)
		{
			Debug.Log("AgentFell: " + ((this != null) ? this.ToString() : null) + " - " + this.health.ToString());
		}
		bool canTakeHealth = true;
		if (this.health <= 0f && this.resurrect)
		{
			canTakeHealth = false;
		}
		yield return new WaitForSeconds(1.5f);
		if (myHole != null)
		{
			myHole.agentsInHole--;
		}
		if (this.isPlayer > 0 && !this.finishedLevel)
		{
			Debug.Log("AgentFell2: " + ((this != null) ? this.ToString() : null) + " - " + this.health.ToString());
			if (this.health > 0f)
			{
				this.deathMethod = "FellInHole";
				this.deathKiller = "Self";
			}
			if (canTakeHealth)
			{
				if (this.gc.challenges.Contains("LowHealth"))
				{
					this.statusEffects.ChangeHealth(-15f);
				}
				else
				{
					this.statusEffects.ChangeHealth(-30f);
				}
			}
			this.fakeDead = false;
			if (this.ghost)
			{
				this.SetOverHole(false);
				this.fellInHole = false;
				this.fellInHoleLocal = false;
				this.fellInHoleWhileDead = false;
			}
			if ((this.health > 0f || this.mechFilled) && !this.gc.mainGUI.questNotification.gameIsOver)
			{
				this.bulletsCanPass = false;
				this.meleeCanPass = false;
				base.GetComponent<Rigidbody2D>().isKinematic = false;
				this.EnableColliderIfPossible();
				this.EnableHitboxes(true);
				this.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
				if (!this.gc.consoleVersion)
				{
					this.EnableMouseboxes(true);
				}
				this.disappeared = false;
				this.agentSpriteTransform.gameObject.SetActive(true);
				this.agentHitboxScript.wholeBodyAnim.gameObject.SetActive(false);
				this.agentHitboxScript.shadowGO.SetActive(true);
				if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.isPlayer > 0 && this.playerIdentifier != null)
				{
					this.playerIdentifier.SetActive(true);
				}
				if (this.lightReal != null)
				{
					this.lightReal.gameObject.SetActive(true);
				}
				this.gun.enabled = true;
				this.melee.enabled = true;
				this.dead = false;
				this.bodyVanished = false;
				this.wholeBody.transform.Find("WholeBodyContainer").transform.localScale = Vector3.one;
				this.melee.meleeHitbox.SetDisabled();
				this.SetOverHole(false);
				this.fellInHole = false;
				this.fellInHoleLocal = false;
				this.movement.SetPhysics("Normal");
				try
				{
					if (trapDoor != null && myHole != null)
					{
						if (this.gc.serverPlayer)
						{
							for (int i = 0; i < trapDoor.switchFloor.myTraps.Count; i++)
							{
								TrapDoor trapDoor2 = (TrapDoor)trapDoor.switchFloor.myTraps[i];
								if (trapDoor2.opened && myHole.agentsInHole == 0)
								{
									trapDoor2.CloseTrapDoor();
								}
							}
						}
						else
						{
							for (int j = 0; j < this.gc.objectRealList.Count; j++)
							{
								if (this.gc.objectRealList[j].objectName == "TrapDoor")
								{
									TrapDoor trapDoor3 = (TrapDoor)this.gc.objectRealList[j];
									if (trapDoor3.opened && myHole.agentsInHole == 0)
									{
										trapDoor3.CloseTrapDoor();
									}
								}
							}
						}
					}
				}
				catch
				{
					Debug.LogError("Trap Door FellInHole Error");
				}
				if (this.gc.tileInfo.GetTileData(this.mostRecentLandPos2).hole || this.gc.tileInfo.IsOverlapping(this.mostRecentLandPos2, "Hole"))
				{
					this.tr.position = this.gc.tileInfo.FindLocationNearLocation(this.mostRecentLandPos2, this, 2f, 5f, true, false);
				}
				else
				{
					this.tr.position = this.mostRecentLandPos2;
				}
				if (this.mechFilled && this.health <= 0f)
				{
					if (this.gc.serverPlayer)
					{
						this.statusEffects.MechTransformBackStart(true);
						this.objectMult.SpecialAbility("MechTransformBackDead", null);
					}
					else
					{
						this.objectMult.SpecialAbility("MechTransformBackStartDead", null);
					}
				}
				this.curPosLateUpdate = this.tr.position;
				this.curTileData = this.gc.tileInfo.GetTileDataAndNearWater(this, this.curPosLateUpdate);
				if (this.curTileData.ice)
				{
					this.onIce = true;
					this.movement.SetPhysics("Ice");
				}
				else if ((!this.curTileData.ice || this.ghost) && this.onIce)
				{
					this.onIce = false;
					this.movement.SetPhysics("Normal");
				}
				if (canTakeHealth)
				{
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.tr.position, 0f);
					this.gc.audioHandler.Play(this, "SpawnOnClients");
				}
			}
		}
		else if (this.isPlayer == 0 && (this.oma.bodyGuarded || this.mechEmpty) && !this.finishedLevel)
		{
			if (this.gc.multiplayerMode)
			{
				this.objectMult.CallRpcFellInHoleReturnNPC();
			}
			if (this.health > 0f)
			{
				this.deathMethod = "FellInHole";
				this.deathKiller = "Self";
			}
			if (canTakeHealth)
			{
				if (this.gc.challenges.Contains("LowHealth"))
				{
					this.statusEffects.ChangeHealth(-15f);
				}
				else
				{
					this.statusEffects.ChangeHealth(-30f);
				}
			}
			this.FellInHoleReturnNPC();
			try
			{
				if (trapDoor != null && myHole != null)
				{
					if (this.gc.serverPlayer)
					{
						for (int k = 0; k < trapDoor.switchFloor.myTraps.Count; k++)
						{
							TrapDoor trapDoor4 = (TrapDoor)trapDoor.switchFloor.myTraps[k];
							if (trapDoor4.opened && myHole.agentsInHole == 0)
							{
								trapDoor4.CloseTrapDoor();
							}
						}
					}
					else
					{
						for (int l = 0; l < this.gc.objectRealList.Count; l++)
						{
							if (this.gc.objectRealList[l].objectName == "TrapDoor")
							{
								TrapDoor trapDoor5 = (TrapDoor)this.gc.objectRealList[l];
								if (trapDoor5.opened && myHole.agentsInHole == 0)
								{
									trapDoor5.CloseTrapDoor();
								}
							}
						}
					}
				}
			}
			catch
			{
				Debug.LogError("Trap Door FellInHole Error");
			}
			if (this.gc.tileInfo.GetTileData(this.mostRecentLandPos2).hole || this.gc.tileInfo.IsOverlapping(this.mostRecentLandPos2, "Hole"))
			{
				if (this.mechEmpty && this.mostRecentLandPos2 == Vector3.zero)
				{
					Agent agent = null;
					float num = 9999f;
					for (int m = 0; m < this.gc.playerAgentList.Count; m++)
					{
						float num2 = Vector2.Distance(this.tr.position, this.gc.playerAgentList[m].tr.position);
						if (num2 < num)
						{
							agent = this.gc.playerAgentList[m];
							num = num2;
						}
					}
					if (agent != null)
					{
						this.tr.position = this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, this, 2f, 5f, true, false);
					}
				}
				else
				{
					this.tr.position = this.gc.tileInfo.FindLocationNearLocation(this.mostRecentLandPos2, this, 2f, 5f, true, false);
				}
			}
			else
			{
				this.tr.position = this.mostRecentLandPos2;
			}
			this.curPosLateUpdate = this.tr.position;
			this.curTileData = this.gc.tileInfo.GetTileDataAndNearWater(this, this.curPosLateUpdate);
			if (this.curTileData.ice)
			{
				this.onIce = true;
				this.movement.SetPhysics("Ice");
			}
			else if ((!this.curTileData.ice || this.ghost) && this.onIce)
			{
				this.onIce = false;
				this.movement.SetPhysics("Normal");
			}
			if (canTakeHealth)
			{
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.tr.position, 0f);
				this.gc.audioHandler.Play(this, "SpawnOnClients");
			}
		}
		else if (this.go != null && this.go.activeSelf)
		{
			if (this.health > 0f)
			{
				this.deathMethod = "FellInHole";
				this.deathKiller = "Self";
			}
			this.justHitByAgent2 = this.lastHitByAgent;
			if (this.health > 0f)
			{
				this.statusEffects.ChangeHealth(-2000f);
			}
			this.fakeDead = false;
			this.dead = true;
			this.agentHitboxScript.headAnim.gameObject.SetActive(false);
			this.agentHitboxScript.bodyAnim.gameObject.SetActive(false);
			this.agentHitboxScript.armsAnim.gameObject.SetActive(false);
			this.agentHitboxScript.legsAnim.gameObject.SetActive(false);
			this.agentHitboxScript.bodyH.gameObject.SetActive(false);
			if (this.butlerBot)
			{
				this.gc.butlerBotList.Remove(this);
				this.gc.spawnerMain.SpawnButlerBot();
			}
			for (int n = 0; n < this.inventory.InvItemList.Count; n++)
			{
				InvItem invItem = this.inventory.InvItemList[n];
				if (invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination")
				{
					float num3 = 1000000f;
					Agent agent2 = this.gc.playerAgent;
					for (int num4 = 0; num4 < this.gc.playerAgentList.Count; num4++)
					{
						if (Vector2.Distance(this.gc.playerAgentList[num4].tr.position, this.tr.position) < num3 && !this.gc.playerAgentList[num4].dead && !this.gc.playerAgentList[num4].ghost)
						{
							agent2 = this.gc.playerAgentList[num4];
							num3 = Vector2.Distance(agent2.tr.position, this.tr.position);
						}
					}
					Item item = this.gc.spawnerMain.SpawnItem(this.gc.tileInfo.FindLocationNearLocation(agent2.tr.position, agent2, 0.32f, 0.96f, true, false), invItem);
					item.SetCantPickUp(false);
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", item.tr.position, 0f);
					this.gc.audioHandler.Play(item, "Spawn");
					item.StartCoroutine(item.EnableCollidersAgain());
				}
			}
		}
		yield break;
	}

	public void FellInHoleReturnNPC()
	{
		this.fakeDead = false;
		if (this.health > 0f)
		{
			this.bulletsCanPass = false;
			this.meleeCanPass = false;
			base.GetComponent<Rigidbody2D>().isKinematic = false;
			this.EnableColliderIfPossible();
			this.EnableHitboxes(true);
			this.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
			if (!this.gc.consoleVersion)
			{
				this.EnableMouseboxes(true);
			}
			this.disappeared = false;
			this.agentSpriteTransform.gameObject.SetActive(true);
			this.agentHitboxScript.wholeBodyAnim.gameObject.SetActive(false);
			this.agentHitboxScript.shadowGO.SetActive(true);
			if (this.lightReal != null)
			{
				this.lightReal.gameObject.SetActive(true);
			}
			this.gun.enabled = true;
			this.melee.enabled = true;
			this.dead = false;
			this.bodyVanished = false;
			this.wholeBody.transform.Find("WholeBodyContainer").transform.localScale = Vector3.one;
			this.melee.meleeHitbox.SetDisabled();
		}
		else
		{
			base.GetComponent<Rigidbody2D>().isKinematic = false;
			this.EnableColliderIfPossible();
			this.EnableHitboxes(true);
			this.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
			if (!this.gc.consoleVersion)
			{
				this.EnableMouseboxes(true);
			}
			this.disappeared = false;
			this.agentSpriteTransform.gameObject.SetActive(true);
			this.agentHitboxScript.wholeBodyAnim.gameObject.SetActive(false);
			this.agentHitboxScript.shadowGO.SetActive(true);
			if (this.lightReal != null)
			{
				this.lightReal.gameObject.SetActive(true);
			}
			this.bodyVanished = false;
			this.wholeBody.transform.Find("WholeBodyContainer").transform.localScale = Vector3.one;
			if (this.resurrect)
			{
				this.quickResurrect = true;
			}
		}
		this.SetOverHole(false);
		this.fellInHole = false;
		this.fellInHoleLocal = false;
		this.fellInHoleWhileDead = false;
	}

	public void ResetBodyguarded()
	{
		if (this.bodyguardedNeedNumber < this.bodyguardedNeedsTotal)
		{
			this.bodyguardedNeedTime = 0f;
			this.bodyguardedAnnoyThresholdTime = 0f;
			this.bodyguardedNeed = "";
			this.bodyguardedFilledNeed = false;
			this.bodyguardedWantsRevenge = false;
			this.bodyguardedSecondWarning = false;
			this.bodyguardedNeedNumber = 0;
			this.bodyguardedDisobey = 0;
		}
	}

	public void BodyguardedSorryMutiny()
	{
		this.relationships.SetRel(this.employer, "Aligned");
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.hasEmployer && agent.employer == this)
			{
				agent.relationships.SetRel(this.employer, "Loyal");
				agent.relationships.SetRelHate(this.employer, 0);
			}
		}
		for (int j = 0; j < this.gc.agentList.Count; j++)
		{
			Agent agent2 = this.gc.agentList[j];
			agent2.relationships.GetRelCode(this);
			relStatus relCode = agent2.relationships.GetRelCode(this.employer);
			if (agent2.isPlayer != 0)
			{
				this.relationships.SetRel(agent2, "Aligned");
				this.relationships.SetRelHate(agent2, 0);
			}
			else if (relCode == relStatus.Aligned || relCode == relStatus.Loyal)
			{
				if (this.relationships.GetRelCode(agent2) != relStatus.Aligned)
				{
					if (agent2.hasEmployer)
					{
						this.relationships.SetRel(agent2, "Loyal");
					}
					else
					{
						this.relationships.SetRel(agent2, "Neutral");
					}
				}
				this.relationships.SetRelHate(agent2, 0);
				if (agent2.relationships.GetRelCode(this) != relStatus.Aligned && agent2.relationships.GetRelCode(this) != relStatus.Loyal)
				{
					if (agent2.hasEmployer)
					{
						agent2.relationships.SetRel(this, "Loyal");
					}
					else
					{
						agent2.relationships.SetRel(this, "Neutral");
					}
				}
				agent2.relationships.SetRelHate(this, 0);
			}
		}
		if (this.bodyguardedWantsRevenge)
		{
			this.bodyguardedWantsRevenge = false;
			this.SayDialogue("BodyguardedSorryMutiny", true);
			this.ResetBodyguarded();
		}
	}

	public IEnumerator JobTransition()
	{
		this.jobTransitioning = true;
		yield return null;
		this.jobTransitioning = false;
		yield break;
	}

	public bool ModProtectsProperty2Check(Agent otherAgent)
	{
		bool flag = false;
		if (otherAgent.hasEmployer && otherAgent.employer.ownersNotHostile)
		{
			flag = true;
		}
		return this.oma.modProtectsProperty == 2 || (this.oma.modProtectsProperty == 1 && (otherAgent.ownersNotHostile || flag)) || (this.curTileData.prison > 0 && otherAgent.curTileData.prison > 0 && (!this.curTileData.panicRoom || otherAgent.mostRecentGoalCode == goalType.Follow) && base.startingChunk != otherAgent.startingChunk && ((!this.ownersNotHostile && !flag) || otherAgent.startingChunk == 0) && !this.guardingMayor && !this.isMayor);
	}

	public bool DontHitAlignedCheck(Agent otherAgent)
	{
		return this.DontHitAlignedCheck(otherAgent, bulletStatus.None, "");
	}

	public bool DontHitAlignedCheck(Agent otherAgent, bulletStatus bulletType)
	{
		return this.DontHitAlignedCheck(otherAgent, bulletType, "");
	}

	public bool DontHitAlignedCheck(Agent otherAgent, bulletStatus bulletType, string statusEffectName)
	{
		bool flag = true;
		bool flag2 = this.statusEffects.hasTrait("DontHitAligned");
		bool flag3 = otherAgent.statusEffects.hasTrait("DontHitAligned");
		relStatus relCode = this.relationships.GetRelCode(otherAgent);
		relStatus relCode2 = otherAgent.relationships.GetRelCode(this);
		bool flag4 = false;
		if (otherAgent.killForQuest != null && otherAgent.killForQuest.questStatusCode != questStatusType.Completed && otherAgent.killForQuest.questStatusCode != questStatusType.Done && !otherAgent.zombified)
		{
			flag4 = true;
		}
		if (statusEffectName != "" && statusEffectName != null && this.statusEffects.isPositiveStatusEffect(statusEffectName))
		{
			return true;
		}
		if (bulletType == bulletStatus.Taser && this.oma.bigQuestTarget1 == otherAgent.agentName && this.oma.bigQuestObjectCount == 0)
		{
			return true;
		}
		if ((otherAgent.arsonist && (this.firefighter || this.bigQuest == "Firefighter")) || ((otherAgent.firefighter || otherAgent.bigQuest == "Firefighter") && this.arsonist))
		{
			return true;
		}
		if (this.oma.mindControlled || otherAgent.oma.mindControlled)
		{
			return true;
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.hasEmployer && agent.employer == this && otherAgent.relationships.GetRelCode(agent) == relStatus.Hostile)
			{
				return true;
			}
		}
		if (this.gc.serverPlayer)
		{
			if ((otherAgent.guardTargetKill && this.bigQuest == "Guard") || (this.guardTargetKill && otherAgent.bigQuest == "Guard"))
			{
				return true;
			}
		}
		else if ((otherAgent.guardTargetKill && !otherAgent.oma.guardTarget && this.bigQuest == "Guard") || (this.guardTargetKill && !this.oma.guardTarget && otherAgent.bigQuest == "Guard"))
		{
			return true;
		}
		if ((otherAgent.bigQuestType == "MechPilot" && this.bigQuest == "MechPilot") || (this.bigQuestType == "MechPilot" && otherAgent.bigQuest == "MechPilot"))
		{
			return true;
		}
		if ((this.agentName == otherAgent.agentName || (this.zombified && otherAgent.zombified)) && !otherAgent.dead)
		{
			bool flag5 = true;
			if (this.agentName == "Custom" && this.agentRealName != otherAgent.agentRealName && (!this.zombified || !otherAgent.zombified))
			{
				flag5 = false;
			}
			if (flag5 && (this.statusEffects.hasTrait("DontHitOwnKind") || otherAgent.statusEffects.hasTrait("DontHitOwnKind")) && ((!flag4 && (relCode != relStatus.Hostile || this.isPlayer != 0) && (relCode2 != relStatus.Hostile || otherAgent.isPlayer != 0)) || (this.isPlayer != 0 && otherAgent.isPlayer != 0)))
			{
				return false;
			}
		}
		if (this.isBigQuestObject && ((this.bigQuestType == "Gangbanger" && otherAgent.agentName != "GangbangerB") || (this.bigQuestType == "GangbangerB" && otherAgent.agentName != "Gangbanger") || this.bigQuestType == "Vampire" || this.bigQuestType == "Assassin"))
		{
			return true;
		}
		if (otherAgent.isBigQuestObject && ((otherAgent.bigQuestType == "Gangbanger" && this.agentName != "GangbangerB") || (otherAgent.bigQuestType == "GangbangerB" && this.agentName != "Gangbanger") || otherAgent.bigQuestType == "Vampire" || otherAgent.bigQuestType == "Assassin"))
		{
			return true;
		}
		if ((flag2 || flag3) && !otherAgent.dead)
		{
			if (this.zombified && otherAgent.zombified && (flag2 || flag3) && (relCode != relStatus.Hostile || this.isPlayer != 0) && (relCode2 != relStatus.Hostile || this.isPlayer == 0))
			{
				flag = false;
			}
			else if ((relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Submissive || (this.isPlayer != 0 && otherAgent.isPlayer != 0)) && (flag2 || flag3) && !flag4 && (relCode2 != relStatus.Hostile || otherAgent.isPlayer != 0))
			{
				flag = false;
			}
			else if ((relCode2 == relStatus.Aligned || relCode2 == relStatus.Loyal || relCode2 == relStatus.Submissive || (this.isPlayer != 0 && otherAgent.isPlayer != 0)) && (flag2 || flag3) && !flag4 && (relCode != relStatus.Hostile || this.isPlayer != 0))
			{
				flag = false;
			}
		}
		if (this.employer != null && flag && (relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Submissive || (this.isPlayer != 0 && otherAgent.isPlayer != 0)) && this.employer.statusEffects.hasTrait("DontHitAligned") && !flag4 && (relCode2 != relStatus.Hostile || otherAgent.isPlayer != 0))
		{
			flag = false;
		}
		return flag;
	}

	public void SetCheckUseWithItemsAgain(ObjectReal myObjectReal)
	{
		this.objectRealCheckList.Add(myObjectReal);
	}

	public void DestroyLate()
	{
		base.StartCoroutine(this.DestroyLate2());
	}

	private IEnumerator DestroyLate2()
	{
		yield return new WaitForSeconds(1.5f);
		this.DestroyMe();
		yield break;
	}

	private IEnumerator RecentlyAddedStatusEffect()
	{
		this.recentlyAddedStatusEffect = true;
		yield return new WaitForSeconds(1f);
		this.recentlyAddedStatusEffect = false;
		yield break;
	}

	public void EnableHitboxes(bool isEnabled)
	{
		this.agentColliderNormal.enabled = isEnabled;
		this.agentColliderDead.enabled = isEnabled;
	}

	public void EnableMouseboxes(bool isEnabled)
	{
		this.agentMouseBoxNormal.mouseBoxCollider.enabled = isEnabled;
		this.agentMouseBoxDead.mouseBoxCollider.enabled = isEnabled;
	}

	public void SimulateMouseboxesRb(bool isSimulated)
	{
		this.agentMouseBoxNormalRb.simulated = isSimulated;
		this.agentMouseBoxDeadRb.simulated = isSimulated;
	}

	public void AgentUpdate()
	{
		if (this.isPlayer > 0)
		{
			bool streamingWorld = this.gc.streamingWorld;
		}
		if (this.gc.multiplayerMode)
		{
			if (this.isPlayer > 0)
			{
				if (this.playerUniqueNum != 0 && base.name == "PlayerrX")
				{
					base.name = "Playerr" + this.playerUniqueNum.ToString();
				}
			}
			else
			{
				if (!this.gc.serverPlayer)
				{
					if (this.playerColor != 0 && base.name == "PlayerrX")
					{
						if (!this.gc.playerAgentList.Contains(this))
						{
							this.gc.playerAgentList.Add(this);
						}
						this.isPlayer = 99;
						base.StartCoroutine(this.WaitToGetNewClientInfo());
					}
					else if (base.name == "PlayerrX")
					{
						string agentName = this.agentName;
						string text = " (";
						NetworkInstanceId objectNetID = this.objectNetID;
						base.name = agentName + text + objectNetID.ToString() + ")";
					}
				}
				if (this.gc.serverPlayer && this.oma.mindControlled && !this.mindControlAgent.localPlayer)
				{
					if (Vector2.Distance(this.tr.position, this.previousPositionMindControlled) / Time.deltaTime > 0.1f)
					{
						this.walking = true;
					}
					else
					{
						this.walking = false;
					}
				}
			}
			if (this.gc.serverPlayer)
			{
				if (this.multWalking != this.walking)
				{
					this.multWalking = this.walking;
				}
				if (this.mechEmpty && this.mechTiedToPlayer != 0)
				{
					bool flag = false;
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						if (this.gc.playerAgentList[i].isPlayer == this.mechTiedToPlayer)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						this.DestroyMe();
						return;
					}
				}
			}
			if (!this.gc.serverPlayer && !this.localPlayer && (this.playerColor != 0 || !this.gc.clientControlling))
			{
				this.walking = this.multWalking;
			}
		}
		this.timeSinceSpawn += Time.deltaTime;
		if (this.pause >= 0f)
		{
			this.pause -= Time.deltaTime;
		}
		if (this.recentlyKnockedBack > 0f)
		{
			this.recentlyKnockedBack -= Time.deltaTime;
		}
		if (this.cantShowHealthBar > 0f)
		{
			this.cantShowHealthBar -= Time.deltaTime;
		}
		if (this.investigatingCrime)
		{
			this.crimeInvestigationTime += Time.deltaTime;
		}
		if (this.justKnocked > 0f)
		{
			this.justKnocked -= Time.deltaTime;
		}
		if (this.fireChunkTime > 0f)
		{
			this.fireChunkTime -= Time.deltaTime;
		}
		bool flag2 = this.oma._dead;
		if (!this.gc.serverPlayer)
		{
			flag2 = this.dead;
		}
		if (this.needArsonist > 0 && this.gc.serverPlayer)
		{
			if (this.arsonistAppearance > 0f)
			{
				this.arsonistAppearance -= Time.deltaTime;
			}
			if (this.needArsonist < 3 && this.arsonistAppearance <= 0f && !this.gc.loadLevel.LevelContainsMayor())
			{
				this.needArsonistTime += Time.deltaTime;
				if (this.needArsonistTime >= 5f)
				{
					this.needArsonistTime = 0f;
					if (!this.gc.tileInfo.IsIndoors(this.curPosition))
					{
						List<Agent> list = new List<Agent>();
						for (int j = 0; j < this.gc.activeBrainAgentList.Count; j++)
						{
							Agent agent = this.gc.activeBrainAgentList[j];
							relStatus relCode = agent.relationships.GetRelCode(this);
							if (agent.isPlayer == 0 && !agent.dead && !agent.objectAgent && !agent.oma.rioter && !agent.ghost && !agent.inhuman && !agent.beast && !agent.zombified && !agent.mechFilled && !agent.mechEmpty && !agent.oma.hidden && !agent.arsonist && !agent.oma.secretWerewolf && agent.ownerID == 0 && agent.startingChunk == 0 && !agent.enforcer && !agent.arsonist && !agent.activeArsonist && !agent.firefighter && !agent.hasEmployer && relCode != relStatus.Aligned && relCode != relStatus.Loyal && relCode != relStatus.Submissive && agent.slaveOwners.Count == 0 && !this.disappeared && !this.teleporting && !this.finishedLevel && !agent.statusEffects.hasTrait("CantUseWeapons") && !agent.statusEffects.hasTrait("CantUseWeapons2") && !agent.statusEffects.hasTrait("AttacksOneDamage") && (!this.localPlayer || agent.onCamera) && !agent.QuestInvolvementFull() && Vector2.Distance(agent.curPosition, this.curPosition) < 5f)
							{
								list.Add(agent);
							}
						}
						if (list.Count > 0)
						{
							int num = global::UnityEngine.Random.Range(0, list.Count);
							Agent agent2 = list[num];
							agent2.arsonist = true;
							this.needArsonist++;
							this.arsonistAppearance = (float)global::UnityEngine.Random.Range(30, 75);
							agent2.mustFlee = false;
							this.oma.NetworkbigQuestTarget1 = "x";
							if (!this.gc.quests.bigQuestObjectList.Contains(agent2))
							{
								this.gc.quests.bigQuestObjectList.Add(agent2);
							}
							agent2.isBigQuestObject = true;
							agent2.bigQuestType = this.bigQuest;
							bool flag3 = false;
							for (int k = 0; k < this.gc.playerAgentList.Count; k++)
							{
								if ((this.gc.playerAgentList[k].firefighter || this.gc.playerAgentList[k].bigQuest == "Firefighter") && this.gc.playerAgentList[k].localPlayer)
								{
									flag3 = true;
									break;
								}
							}
							if (flag3)
							{
								agent2.noBigQuestMarker = false;
								agent2.showBigQuestMarker = true;
								agent2.bigQuestMarkerAlwaysSeen = true;
								agent2.SpawnNewMapMarker();
							}
							agent2.activeArsonist = true;
							agent2.noEnforcerAlert = true;
							agent2.oma.mustBeGuilty = true;
							InvItem invItem = new InvItem();
							invItem.invItemName = "MolotovCocktail";
							invItem.SetupDetails(false);
							invItem.invItemCount = 3;
							agent2.inventory.DontPlayPickupSounds(true);
							agent2.inventory.AddItem(invItem);
							agent2.inventory.DontPlayPickupSounds(false);
							if (this.gc.multiplayerMode)
							{
								this.gc.playerAgent.objectMult.CallRpcCreateBigQuestMarker(agent2.objectNetID, "Firefighter", false);
							}
							string text2 = "Set Arsonist: ";
							Agent agent3 = agent2;
							Debug.Log(text2 + ((agent3 != null) ? agent3.ToString() : null));
						}
					}
				}
			}
		}
		if (this.oma.bodyGuarded && this.gc.serverPlayer && this.employer != null && !this.gc.loadLevel.LevelContainsMayor() && !this.employer.dead && !this.dead)
		{
			if (this.bodyguardedFanTime <= 0f && this.bodyguardedFanTimeWindow <= 0f)
			{
				if (this.FindNumFollowing(this) == 0)
				{
					this.bodyguardedFanTime = (float)global::UnityEngine.Random.Range(10, 90);
				}
				else
				{
					this.bodyguardedFanTime = (float)global::UnityEngine.Random.Range(40, 120);
				}
				this.bodyguardedFanTimeWindow = (float)global::UnityEngine.Random.Range(10, 20);
				this.bodyguardedSetNonFans = false;
			}
			else if (this.FindNumFollowing(this) < 2 && !this.bodyguardedWantsRevenge && this.bodyguardedDisobey == 0)
			{
				this.bodyguardedFanTime -= Time.deltaTime;
				if (this.bodyguardedFanTime <= 0f)
				{
					this.bodyguardedFanTimeWindow -= Time.deltaTime;
					this.bodyguardedFanTimeWindow2 -= Time.deltaTime;
					if (this.bodyguardedFanTimeWindow2 <= 0f)
					{
						if (!this.bodyguardedSetNonFans)
						{
							for (int l = 0; l < this.gc.agentList.Count; l++)
							{
								Agent agent4 = this.gc.agentList[l];
								if (this.movement.InVisionBounds(agent4) && agent4.movement.HasLOSAgent(this))
								{
									agent4.noRecognizeMusician = true;
								}
							}
							this.bodyguardedSetNonFans = true;
						}
						this.bodyguardedFanTimeWindow2 = 0.4f;
						for (int m = 0; m < this.gc.agentList.Count; m++)
						{
							Agent agent5 = this.gc.agentList[m];
							if (!agent5.dead && !agent5.zombified && !agent5.inCombat && !this.invisible && !agent5.invisible && !agent5.electronic && !agent5.mechEmpty && !agent5.beast && agent5.isPlayer == 0 && !agent5.hasEmployer && !agent5.isMayor && !agent5.ghost && this.prisoner == agent5.prisoner && agent5.questGiverQuest == null && agent5.questEnderQuest == null && agent5.rescueForQuest == null && agent5.slaveOwners.Count == 0 && !agent5.inhuman && !agent5.noRecognizeMusician && !agent5.oma.secretWerewolf && agent5.jobCode == jobType.None && agent5.investigation == 0)
							{
								relStatus relCode2 = agent5.relationships.GetRelCode(this);
								relStatus relCode3 = agent5.relationships.GetRelCode(this.employer);
								if (relCode2 != relStatus.Hostile && relCode2 != relStatus.Annoyed && relCode2 != relStatus.Submissive && relCode3 != relStatus.Hostile && relCode3 != relStatus.Annoyed && relCode3 != relStatus.Submissive && Vector2.Distance(this.curPosition, agent5.curPosition) < agent5.LOSRange / this.hardToSeeFromDistance && agent5 != this && !agent5.relationships.GetRelationship(this).secretHate && !agent5.relationships.GetRelationship(this.employer).secretHate && agent5.agentName != "Slavemaster" && agent5.movement.HasLOSAgent(this) && agent5.CanUnderstandEachOther(this, true, false))
								{
									agent5.relationships.SetRel(this, "Aligned");
									agent5.relationships.SetRel(this.employer, "Loyal");
									agent5.relationships.StartCoroutine(agent5.relationships.joinPartyDelay(this, ""));
									agent5.SayDialogue("FanJoinParty");
									this.gc.audioHandler.Play(agent5, "AgentJoin");
									this.bodyguardedFanTimeWindow = 0f;
									this.bodyguardedFanTimeWindow2 = 0f;
									agent5.StartCoroutine(agent5.SetWalkingToPlayerFirstTime());
									agent5.becameFan = true;
									break;
								}
							}
						}
					}
				}
			}
			if (this.bodyguardedReward != 0 && Vector2.Distance(this.curPosition, this.employer.curPosition) < 2f && !this.walking && !this.inCombat)
			{
				this.SayDialogue("BodyguardedReward");
				string text3 = "";
				int num2 = 0;
				switch (this.bodyguardedReward)
				{
				case 1:
					text3 = "Money";
					num2 = global::UnityEngine.Random.Range(10, 50);
					break;
				case 2:
				{
					int num3 = 0;
					do
					{
						text3 = this.gc.rnd.RandomSelect("ShopkeeperRewards", "Items");
						text3 = this.inventory.SwapWeaponTypes(text3);
						num3++;
					}
					while (text3 == "" && num3 < 10);
					num2 = 0;
					break;
				}
				case 3:
					text3 = this.gc.Choose<string>("Syringe", this.gc.rnd.RandomSelect(this.gc.Choose<string>("Drugs2", "Drugs3", Array.Empty<string>()), "Items"), new string[] { this.gc.rnd.RandomSelect(this.gc.Choose<string>("Drugs2", "Drugs3", Array.Empty<string>()), "Items") });
					num2 = 1;
					break;
				case 4:
					text3 = this.gc.Choose<string>("Beer", "Whiskey", new string[] { "Cocktail" });
					num2 = 1;
					break;
				}
				if (text3 == "")
				{
					text3 = "Money";
					num2 = global::UnityEngine.Random.Range(10, 50);
				}
				this.bodyguardedReward = 0;
				InvItem invItem2 = new InvItem();
				invItem2.invItemName = text3;
				invItem2.ItemSetup(false);
				if (num2 == 0)
				{
					invItem2.invItemCount = invItem2.initCount;
				}
				else
				{
					invItem2.invItemCount = num2;
				}
				this.inventory.DropItem(invItem2).tr.position = this.gc.tileInfo.FindLocationNearLocation(this.tr.position, this, 0.32f, 0.64f, true, false);
			}
			if (this.relationships.GetRelCode(this.employer) == relStatus.Hostile && !this.bodyguardedWantsRevenge)
			{
				this.bodyguardedFilledNeed = true;
				this.bodyguardedNeed = "";
				this.relationships.SetRel(this.employer, "Hateful");
				this.relationships.AddRelHate(this.employer, 5);
				for (int n = 0; n < this.gc.agentList.Count; n++)
				{
					Agent agent6 = this.gc.agentList[n];
					if (agent6.hasEmployer && agent6.employer == this)
					{
						agent6.relationships.SetRel(this.employer, "Hateful");
						agent6.relationships.AddRelHate(this.employer, 5);
					}
				}
				this.wontFlee = true;
				this.haterated = false;
				this.bodyguardedWantsRevenge = true;
			}
			if (this.bodyguardedNeedTime == 0f)
			{
				if (this.bodyguardedWantsRevenge)
				{
					this.bodyguardedNeedTime = -1f;
					this.bodyguardedSecondWarning = true;
					this.bodyguardedAnnoyThresholdTime = (float)global::UnityEngine.Random.Range(-10, -15);
				}
				else
				{
					this.bodyguardedFilledNeed = true;
					this.bodyguardedNeed = "";
					this.bodyguardedNeedTime = (float)global::UnityEngine.Random.Range(30, 75);
					if (this.bodyguardedNeedNumber > 0)
					{
						this.bodyguardedNeedTime += 20f;
					}
				}
				if (this.bodyguardedNeedsTotal == 0)
				{
					this.bodyguardedNeedsTotal = global::UnityEngine.Random.Range(1, 4);
				}
				this.bodyguardedNeedNumber++;
			}
			else if (this.bodyguardedNeedTime > 0f)
			{
				if (this.mostRecentGoalCode != goalType.Battle && this.mostRecentGoalCode != goalType.Flee && this.mostRecentGoalCode != goalType.FleeDanger && !this.employer.finishedLevel)
				{
					this.bodyguardedNeedTime -= Time.deltaTime;
				}
				if (this.bodyguardedNeedTime <= 0f)
				{
					this.bodyguardedNeedTime = -1f;
					this.bodyguardedNeed = "";
					int num4 = 0;
					do
					{
						this.bodyguardedNeed = this.gc.Choose<string>("UseToilet", "GetSupplies", new string[] { "GetDrugs", "GetDrink", "UseATM" });
						num4++;
						if (this.bodyguardedNeed == "UseToilet" || this.bodyguardedNeed == "UseATM")
						{
							bool flag4 = false;
							string text4 = "";
							if (this.bodyguardedNeed == "UseToilet")
							{
								text4 = "Toilet";
							}
							else if (this.bodyguardedNeed == "UseATM")
							{
								text4 = "ATMMachine";
							}
							int num5 = 0;
							while (num5 < this.gc.objectRealList.Count)
							{
								ObjectReal objectReal = this.gc.objectRealList[num5];
								if (objectReal.objectName == text4 && !objectReal.destroyed && objectReal.functional)
								{
									if (Vector2.Distance(objectReal.tr.position, this.tr.position) > 10f)
									{
										flag4 = true;
										break;
									}
									break;
								}
								else
								{
									num5++;
								}
							}
							if (!flag4)
							{
								this.bodyguardedNeed = "";
							}
							if (this.bodyguardedCompleted.Contains(this.bodyguardedNeed))
							{
								this.bodyguardedNeed = "";
							}
						}
						else if (this.bodyguardedNeed == "GetSupplies" || this.bodyguardedNeed == "GetDrugs" || this.bodyguardedNeed == "GetDrink")
						{
							bool flag5 = false;
							string text5 = "";
							bool flag6 = false;
							if (this.bodyguardedNeed == "GetSupplies")
							{
								text5 = "Shopkeeper";
							}
							else if (this.bodyguardedNeed == "GetDrugs")
							{
								text5 = "DrugDealer";
							}
							else if (this.bodyguardedNeed == "GetDrink")
							{
								text5 = "Bartender";
							}
							for (int num6 = 0; num6 < this.gc.agentList.Count; num6++)
							{
								Agent agent7 = this.gc.agentList[num6];
								if (agent7.agentName == text5 && agent7.hasEmployer)
								{
									flag6 = true;
									break;
								}
							}
							if (!flag6)
							{
								for (int num7 = 0; num7 < this.gc.agentList.Count; num7++)
								{
									Agent agent8 = this.gc.agentList[num7];
									if (agent8.agentName == text5 && !agent8.dead && agent8.prisoner == 0 && agent8.startingChunkRealDescription != "DeportationCenter")
									{
										relStatus relCode4 = this.relationships.GetRelCode(agent8);
										relStatus relCode5 = this.employer.relationships.GetRelCode(agent8);
										if (relCode4 != relStatus.Annoyed && relCode4 != relStatus.Hostile && relCode5 != relStatus.Annoyed && relCode5 != relStatus.Hostile)
										{
											if (Vector2.Distance(agent8.tr.position, this.tr.position) > 10f)
											{
												flag5 = true;
												break;
											}
											break;
										}
									}
								}
							}
							if (!flag5)
							{
								this.bodyguardedNeed = "";
							}
							if (this.bodyguardedCompleted.Contains(this.bodyguardedNeed))
							{
								this.bodyguardedNeed = "";
							}
						}
					}
					while (this.bodyguardedNeed == "" && num4 < 50);
					if (this.bodyguardedNeed != "")
					{
						this.SayDialogue("BodyguardedNeed" + this.bodyguardedNeed);
						this.gc.audioHandler.Play(this, "AgentAnnoyed");
						this.bodyguardedFilledNeed = false;
						this.bodyguardedAnnoyThresholdTime = (float)global::UnityEngine.Random.Range(-45, -60);
						this.bodyguardedCompleted.Add(this.bodyguardedNeed);
					}
				}
			}
			else if (!this.bodyguardedFilledNeed)
			{
				if (this.bodyguardedNeed == "UseToilet" || this.bodyguardedNeed == "UseATM")
				{
					ObjectReal objectReal2 = null;
					float num8 = 9999f;
					string text6 = "";
					if (this.bodyguardedNeed == "UseToilet")
					{
						text6 = "Toilet";
					}
					else if (this.bodyguardedNeed == "UseATM")
					{
						text6 = "ATMMachine";
					}
					for (int num9 = 0; num9 < this.gc.objectRealList.Count; num9++)
					{
						ObjectReal objectReal3 = this.gc.objectRealList[num9];
						if (objectReal3.objectName == text6 && !objectReal3.destroyed && objectReal3.functional)
						{
							float num10 = Vector2.Distance(this.tr.position, objectReal3.tr.position);
							if (num10 < num8 && (num10 < 6f || this.bodyguardedDisobey == 1))
							{
								bool flag7 = true;
								if (this.gc.tileInfo.IsIndoors(objectReal3.curPosition))
								{
									for (int num11 = 0; num11 < this.gc.agentList.Count; num11++)
									{
										Agent agent9 = this.gc.agentList[num11];
										if (agent9.startingChunk == objectReal3.startingChunk && agent9.ownerID == objectReal3.owner && agent9.oma.modProtectsProperty != 0)
										{
											relStatus relCode6 = agent9.relationships.GetRelCode(this);
											if ((relCode6 == relStatus.Neutral || relCode6 == relStatus.Annoyed || relCode6 == relStatus.Hostile) && (objectReal3.curTileData.chunkID != this.curTileData.chunkID || !this.gc.tileInfo.IsIndoors(this.curPosition)))
											{
												flag7 = false;
												break;
											}
										}
									}
								}
								if (flag7)
								{
									num8 = num10;
									objectReal2 = objectReal3;
								}
							}
						}
					}
					if (num8 < 6f || (this.bodyguardedDisobey == 1 && objectReal2 != null))
					{
						this.job = this.bodyguardedNeed;
						if (this.bodyguardedNeed == "UseToilet")
						{
							this.jobCode = jobType.UseToilet;
						}
						else if (this.bodyguardedNeed == "UseATM")
						{
							this.jobCode = jobType.UseATM;
						}
						base.StartCoroutine(this.ChangeJobBig(""));
						this.assignedPos = objectReal2.tr.position;
						this.assignedAgent = null;
						this.assignedObject = objectReal2.playfieldObjectReal;
						this.bodyguardedFilledNeed = true;
						this.bodyguardedNeed = "";
						if (this.bodyguardedDisobey == 1)
						{
							this.bodyguardedDisobey = 2;
						}
					}
					else if (this.bodyguardedDisobey == 1)
					{
						this.bodyguardedDisobey = 0;
					}
				}
				else if (this.bodyguardedNeed == "GetSupplies" || this.bodyguardedNeed == "GetDrugs" || this.bodyguardedNeed == "GetDrink")
				{
					Agent agent10 = null;
					float num12 = 9999f;
					string text7 = "";
					if (this.bodyguardedNeed == "GetSupplies")
					{
						text7 = "Shopkeeper";
					}
					else if (this.bodyguardedNeed == "GetDrugs")
					{
						text7 = "DrugDealer";
					}
					else if (this.bodyguardedNeed == "GetDrink")
					{
						text7 = "Bartender";
					}
					for (int num13 = 0; num13 < this.gc.agentList.Count; num13++)
					{
						Agent agent11 = this.gc.agentList[num13];
						if (agent11.agentName == text7 && !agent11.dead && agent11.prisoner == 0 && agent11.startingChunkRealDescription != "DeportationCenter")
						{
							relStatus relCode7 = this.relationships.GetRelCode(agent11);
							relStatus relCode8 = this.employer.relationships.GetRelCode(agent11);
							if (relCode7 != relStatus.Annoyed && relCode7 != relStatus.Hostile && relCode8 != relStatus.Annoyed && relCode8 != relStatus.Hostile)
							{
								float num14 = Vector2.Distance(this.tr.position, agent11.tr.position);
								if (num14 < num12 && (num14 < 6f || this.bodyguardedDisobey == 1))
								{
									num12 = num14;
									agent10 = agent11;
								}
							}
						}
					}
					if (num12 < 6f || (this.bodyguardedDisobey == 1 && agent10 != null))
					{
						this.job = this.bodyguardedNeed;
						if (this.bodyguardedNeed == "GetSupplies")
						{
							this.jobCode = jobType.GetSupplies;
						}
						else if (this.bodyguardedNeed == "GetDrugs")
						{
							this.jobCode = jobType.GetDrugs;
						}
						else if (this.bodyguardedNeed == "GetDrink")
						{
							this.jobCode = jobType.GetDrink;
						}
						base.StartCoroutine(this.ChangeJobBig(""));
						this.assignedPos = agent10.tr.position;
						this.assignedObject = null;
						this.assignedAgent = agent10.playfieldObjectAgent;
						this.bodyguardedFilledNeed = true;
						this.bodyguardedNeed = "";
						if (this.bodyguardedDisobey == 1)
						{
							this.bodyguardedDisobey = 2;
						}
						if (agent10.oma.modProtectsProperty > 0)
						{
							this.agentInteractions.BecomeFriendlyWithAlliesAllInChunk(agent10, this);
						}
					}
					else if (this.bodyguardedDisobey == 1)
					{
						this.bodyguardedDisobey = 0;
					}
				}
				if (!this.bodyguardedFilledNeed)
				{
					if (this.mostRecentGoalCode != goalType.Battle && this.mostRecentGoalCode != goalType.Flee && this.mostRecentGoalCode != goalType.FleeDanger && !this.employer.finishedLevel)
					{
						this.bodyguardedNeedTime -= Time.deltaTime;
					}
					if (this.bodyguardedNeedTime < this.bodyguardedAnnoyThresholdTime)
					{
						if (this.gc.percentChance(50))
						{
							this.bodyguardedFilledNeed = true;
							this.bodyguardedNeed = "";
							this.relationships.SetRel(this.employer, "Hateful");
							this.relationships.AddRelHate(this.employer, 5);
							for (int num15 = 0; num15 < this.gc.agentList.Count; num15++)
							{
								Agent agent12 = this.gc.agentList[num15];
								if (agent12.hasEmployer && agent12.employer == this)
								{
									agent12.relationships.SetRel(this.employer, "Hateful");
									agent12.relationships.AddRelHate(this.employer, 5);
								}
							}
							this.SayDialogue("BodyguardedMutiny", true);
							this.wontFlee = true;
							this.bodyguardedWantsRevenge = true;
						}
						else
						{
							this.bodyguardedDisobey = 1;
							this.SayDialogue("BodyguardedDisobey");
							this.gc.audioHandler.Play(this, "AgentAnnoyed");
						}
					}
					else if (this.bodyguardedNeedTime < this.bodyguardedAnnoyThresholdTime / 2f && !this.bodyguardedSecondWarning && this.bodyguardedNeed != "")
					{
						this.SayDialogue("BodyguardedNeed" + this.bodyguardedNeed + "2");
						this.gc.audioHandler.Play(this, "AgentAnnoyed");
						this.bodyguardedSecondWarning = true;
					}
				}
			}
		}
		if (this.butlerBot && this.gc.serverPlayer)
		{
			this.timeSinceCleaned += Time.deltaTime;
			if (this.timeSinceCleaned > 20f && !this.spawnedAnotherButlerBot && !this.fellInHole && !this.disappeared)
			{
				this.gc.spawnerMain.SpawnButlerBot();
				this.spawnedAnotherButlerBot = true;
				this.SpawnParticleEffect("Spawn", this.tr.position);
				this.gc.audioHandler.Play(this, "SpawnOnClients");
				this.DestroyMe();
			}
		}
		bool flag8 = this.oma._secretWerewolf;
		if (!this.gc.serverPlayer)
		{
			flag8 = this.oma.secretWerewolf;
		}
		if (flag8 && !flag2 && !this.transforming && !this.gc.cinematic && !this.zombified)
		{
			List<Agent> playerAgentList = this.gc.playerAgentList;
			for (int num16 = 0; num16 < playerAgentList.Count; num16++)
			{
				Agent agent13 = playerAgentList[num16];
				if (agent13.statusEffects.hasTrait("WerewolfAwareness") && agent13.localPlayer && !agent13.dead && !agent13.ghost)
				{
					this.timeSinceWerewolfAlert += Time.deltaTime;
					float num17 = Vector2.Distance(agent13.curPosition, this.curPosition);
					if (num17 < 9f && this.timeSinceWerewolfAlert >= Mathf.Clamp(num17 / 3f, 0.5f, 5f))
					{
						this.gc.spawnerMain.SpawnStateIndicator(agent13, "WerewolfAwareness");
						this.timeSinceWerewolfAlert = 0f;
					}
				}
			}
		}
		if (this.retreatIndoorsCheck && !this.gc.tileInfo.IsIndoors(this.curPosition, false))
		{
			this.RetreatIndoors();
			if (this.mostRecentGoal == "FleeDanger" && this.retreatedIndoors)
			{
				this.finalDestPosition = base.startingPosition;
				this.pathfindingAI.rePath = true;
			}
		}
		if (this.curTileData.spillOoze)
		{
			if (!this.ghost && !this.disappeared && !this.preventStatusEffects && !this.jumped && (this.isPlayer == 0 || this.localPlayer) && (this.gc.serverPlayer || this.localPlayer))
			{
				this.oozeTime += Time.deltaTime;
				if (this.isPlayer == 0 && this.gc.serverPlayer)
				{
					this.tempRun = true;
					this.agentActive = true;
					if (base.startingChunk == 0 || !this.gc.tileInfo.IsIndoors(base.startingPosition, false))
					{
						this.RetreatIndoors();
					}
				}
				if (this.oozeTime > 1f)
				{
					this.lastHitByAgent = null;
					this.justHitByAgent2 = null;
					if (!this.dead)
					{
						this.deathMethod = "Ooze";
						this.deathKiller = "Nature";
					}
					if (this.gc.challenges.Contains("LowHealth"))
					{
						this.statusEffects.ChangeHealth(-1f);
					}
					else
					{
						this.statusEffects.ChangeHealth(-3f);
					}
					this.gc.audioHandler.Play(this, "WithdrawalDamage");
					this.oozeTime = 0f;
				}
			}
		}
		else
		{
			if (this.retreatedIndoors)
			{
				if (this.gc.tileInfo.IsIndoors(this.curPosition, false))
				{
					this.tempRun = false;
				}
				else
				{
					this.tempRun = true;
				}
			}
			if (this.oozeTime > 0f)
			{
				this.tempRun = false;
			}
			this.oozeTime = 0f;
		}
		if (this.inCombatRecentlyTime > 0f)
		{
			this.inCombatRecentlyTime -= Time.deltaTime;
			if (this.inCombatRecentlyTime <= 0f)
			{
				this.inCombatRecently = false;
			}
		}
		if (this.hologram && this.gc.serverPlayer)
		{
			this.hologramTime -= Time.deltaTime;
			if (this.hologramTime <= 0f && !this.dead)
			{
				this.dead = true;
				this.statusEffects.Disappear();
				if (this.gc.multiplayerMode)
				{
					this.objectMult.Disappear();
				}
				this.SpawnParticleEffect("Spawn", this.tr.position);
				this.gc.audioHandler.Play(this, "SpawnOnClients");
			}
		}
		bool flag9 = this.oma._ghost;
		if (!this.gc.serverPlayer)
		{
			flag9 = this.ghost;
		}
		if (flag9)
		{
			if (this.tr.position.x < 0f)
			{
				this.tr.position = new Vector3(0f, this.tr.position.y, this.tr.position.z);
			}
			else if (this.tr.position.x > this.gc.loadLevel.levelSizePixels)
			{
				this.tr.position = new Vector3(this.gc.loadLevel.levelSizePixels, this.tr.position.y, this.tr.position.z);
			}
			if (this.tr.position.y < 0f)
			{
				this.tr.position = new Vector3(this.tr.position.x, 0f, this.tr.position.z);
			}
			else if (this.tr.position.y > this.gc.loadLevel.levelSizePixels)
			{
				this.tr.position = new Vector3(this.tr.position.x, this.gc.loadLevel.levelSizePixels, this.tr.position.z);
			}
		}
		if (this.ghost && this.isPlayer > 0)
		{
			if (this.gc.coopMode)
			{
				Agent agent14 = null;
				if (this.isPlayer == 1)
				{
					agent14 = this.gc.playerAgent2;
				}
				else if (this.isPlayer == 2)
				{
					agent14 = this.gc.playerAgent;
				}
				if (Vector2.Distance(this.tr.position, agent14.tr.position) > 13.44f && !this.finishedLevel && !agent14.finishedLevel)
				{
					this.TeleportToOtherPlayer();
				}
			}
			if (this.tr.position.x > 104f || this.tr.position.x < -3f || this.tr.position.y > 104f || this.tr.position.y < -3f)
			{
				this.TeleportToOtherPlayer();
			}
		}
		if (this.isPlayer == 1 && !this.gc.objectGlowDisabled)
		{
			if (this.prevItemList.Count == 0)
			{
				for (int num18 = 0; num18 < this.inventory.InvItemList.Count; num18++)
				{
					this.prevItemList.Add(this.inventory.InvItemList[num18]);
				}
				this.checkUseWithItemsAgain = true;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					for (int num19 = 0; num19 < this.gc.playerAgent2.inventory.InvItemList.Count; num19++)
					{
						this.prevItemList2.Add(this.gc.playerAgent2.inventory.InvItemList[num19]);
					}
					this.checkUseWithItemsAgain = true;
					if (this.gc.fourPlayerMode)
					{
						for (int num20 = 0; num20 < this.gc.playerAgent3.inventory.InvItemList.Count; num20++)
						{
							this.prevItemList3.Add(this.gc.playerAgent3.inventory.InvItemList[num20]);
						}
						this.checkUseWithItemsAgain = true;
						for (int num21 = 0; num21 < this.gc.playerAgent4.inventory.InvItemList.Count; num21++)
						{
							this.prevItemList4.Add(this.gc.playerAgent4.inventory.InvItemList[num21]);
						}
						this.checkUseWithItemsAgain = true;
					}
				}
			}
			for (int num22 = 0; num22 < this.inventory.InvItemList.Count; num22++)
			{
				if (this.inventory.InvItemList[num22].invItemName != this.prevItemList[num22].invItemName)
				{
					this.checkUseWithItemsAgain = true;
				}
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				for (int num23 = 0; num23 < this.inventory.InvItemList.Count; num23++)
				{
					if (this.gc.playerAgent2.inventory.InvItemList[num23].invItemName != this.prevItemList2[num23].invItemName)
					{
						this.checkUseWithItemsAgain = true;
					}
					if (this.gc.fourPlayerMode)
					{
						if (this.gc.playerAgent3.inventory.InvItemList[num23].invItemName != this.prevItemList3[num23].invItemName)
						{
							this.checkUseWithItemsAgain = true;
						}
						if (this.gc.playerAgent4.inventory.InvItemList[num23].invItemName != this.prevItemList4[num23].invItemName)
						{
							this.checkUseWithItemsAgain = true;
						}
					}
				}
			}
			if (this.gc.multiplayerMode && !this.gc.serverPlayer && this.glowDirty)
			{
				this.checkUseWithItemsAgain = true;
			}
			bool flag10 = false;
			if (!this.checkUseWithItemsAgain && this.objectRealCheckList.Count != 0)
			{
				this.checkUseWithItemsAgain = true;
				flag10 = true;
			}
			if (this.checkUseWithItemsAgain)
			{
				List<ObjectReal> objectRealList = this.gc.objectRealList;
				int num24 = objectRealList.Count;
				if (flag10)
				{
					objectRealList = this.objectRealCheckList;
					num24 = this.objectRealCheckList.Count;
				}
				List<InvItem> invItemList = this.inventory.InvItemList;
				int count = invItemList.Count;
				for (int num25 = 0; num25 < num24; num25++)
				{
					ObjectReal objectReal4 = objectRealList[num25];
					if (objectReal4.objectSprite != null && !objectReal4.destroyed && objectReal4.fire == null && objectReal4.interactingAgent == null)
					{
						objectReal4.objectSprite.useWithItem[0] = false;
						objectReal4.objectSprite.useWithItemB[0] = false;
						objectReal4.objectSprite.useWithItem[1] = false;
						objectReal4.objectSprite.useWithItemB[1] = false;
						bool flag11 = false;
						bool flag12 = false;
						bool flag13 = false;
						bool flag14 = false;
						if (objectReal4.objectName == "Door")
						{
							flag13 = true;
						}
						else if (objectReal4.objectName == "Safe")
						{
							flag14 = true;
						}
						for (int num26 = 0; num26 < count; num26++)
						{
							InvItem invItem3 = invItemList[num26];
							if (objectReal4.playerHasUsableItem(invItem3))
							{
								objectReal4.objectSprite.useWithItem[0] = true;
								flag11 = true;
								if (flag13)
								{
									if (invItem3.isKey)
									{
										objectReal4.objectSprite.useWithItemB[0] = true;
										flag12 = true;
										break;
									}
								}
								else
								{
									if (!flag14)
									{
										break;
									}
									if (invItem3.isSafeCombination)
									{
										objectReal4.objectSprite.useWithItemB[0] = true;
										flag12 = true;
										break;
									}
								}
							}
						}
						if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							for (int num27 = 0; num27 < this.gc.playerAgentList.Count; num27++)
							{
								Agent agent15 = this.gc.playerAgentList[num27];
								if (agent15.isPlayer != 1)
								{
									List<InvItem> invItemList2 = agent15.inventory.InvItemList;
									int count2 = invItemList2.Count;
									for (int num28 = 0; num28 < count2; num28++)
									{
										InvItem invItem4 = invItemList2[num28];
										if (objectReal4.playerHasUsableItem(invItem4))
										{
											objectReal4.objectSprite.useWithItem[1] = true;
											flag11 = true;
											if (flag13)
											{
												if (invItem4.isKey)
												{
													objectReal4.objectSprite.useWithItemB[1] = true;
													flag12 = true;
													break;
												}
											}
											else
											{
												if (!flag14)
												{
													break;
												}
												if (invItem4.isSafeCombination)
												{
													objectReal4.objectSprite.useWithItemB[1] = true;
													flag12 = true;
													break;
												}
											}
										}
									}
								}
							}
						}
						if (!flag11 && !flag12 && (objectReal4.objectSprite.curShader[0] == "UseWithItem" || objectReal4.objectSprite.curShader[0] == "UseWithItemB"))
						{
							objectReal4.objectSprite.mustRefreshColor = true;
							objectReal4.objectSprite.curShader[0] = "Off";
							objectReal4.objectSprite.RefreshRenderer();
						}
						if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							if (!flag11 && !flag12 && (objectReal4.objectSprite.curShader[1] == "UseWithItem" || objectReal4.objectSprite.curShader[1] == "UseWithItemB"))
							{
								objectReal4.objectSprite.mustRefreshColor = true;
								objectReal4.objectSprite.curShader[1] = "Off";
								objectReal4.objectSprite.RefreshRenderer();
							}
							if (this.gc.fourPlayerMode)
							{
								if (!flag11 && !flag12 && (objectReal4.objectSprite.curShader[2] == "UseWithItem" || objectReal4.objectSprite.curShader[2] == "UseWithItemB"))
								{
									objectReal4.objectSprite.mustRefreshColor = true;
									objectReal4.objectSprite.curShader[2] = "Off";
									objectReal4.objectSprite.RefreshRenderer();
								}
								if (!flag11 && !flag12 && (objectReal4.objectSprite.curShader[3] == "UseWithItem" || objectReal4.objectSprite.curShader[3] == "UseWithItemB"))
								{
									objectReal4.objectSprite.mustRefreshColor = true;
									objectReal4.objectSprite.curShader[3] = "Off";
									objectReal4.objectSprite.RefreshRenderer();
								}
							}
						}
					}
				}
			}
			if (this.objectRealCheckList.Count != 0)
			{
				this.objectRealCheckList.Clear();
			}
			this.checkUseWithItemsAgain = false;
			this.glowDirty = false;
			this.prevItemList.Clear();
			for (int num29 = 0; num29 < this.inventory.InvItemList.Count; num29++)
			{
				this.prevItemList.Add(this.inventory.InvItemList[num29]);
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.prevItemList2.Clear();
				for (int num30 = 0; num30 < this.gc.playerAgent2.inventory.InvItemList.Count; num30++)
				{
					this.prevItemList2.Add(this.gc.playerAgent2.inventory.InvItemList[num30]);
				}
				if (this.gc.fourPlayerMode)
				{
					this.prevItemList3.Clear();
					for (int num31 = 0; num31 < this.gc.playerAgent3.inventory.InvItemList.Count; num31++)
					{
						this.prevItemList3.Add(this.gc.playerAgent3.inventory.InvItemList[num31]);
					}
					this.prevItemList4.Clear();
					for (int num32 = 0; num32 < this.gc.playerAgent4.inventory.InvItemList.Count; num32++)
					{
						this.prevItemList4.Add(this.gc.playerAgent4.inventory.InvItemList[num32]);
					}
				}
			}
		}
		if (this.objectAgent)
		{
			if (this.gc.serverPlayer && this.assignedObjectReal != null && this.assignedObjectReal.movingObject)
			{
				this.tr.position = this.assignedObjectReal.tr.position;
			}
			if (this.gc.multiplayerMode && !this.hasObjectAgentFire)
			{
				if (this.gc.serverPlayer)
				{
					this.assignedObjectReal.objectAgentID = this.objectNetID;
					this.assignedObjectRealID = this.assignedObjectReal.objectNetID;
				}
				else
				{
					GameObject gameObject = ClientScene.FindLocalObject(this.assignedObjectRealID);
					if (gameObject != null)
					{
						this.assignedObjectReal = gameObject.GetComponent<ObjectReal>();
						this.assignedObjectReal.objectAgent = this;
						this.assignedObjectReal.hasObjectAgent = true;
					}
				}
			}
		}
		if (this.gc.multiplayerMode && ((this.gc.serverPlayer && !this.localPlayer && this.isPlayer != 0) || (!this.gc.serverPlayer && !this.localPlayer && (!this.gc.clientControlling || this.isPlayer != 0))))
		{
			this.rb.rotation = this.movement.FindRotationFromByte(this.syncAngle);
		}
		bool flag15 = this.oma._underWater;
		if (!this.gc.serverPlayer)
		{
			flag15 = this.underWater;
		}
		if (this.jumped)
		{
			this.agentSpriteAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			this.agentSpriteAnimator.enabled = true;
			if (this.stomping)
			{
				this.agentSpriteAnimator.Play("AgentSpriteStomp");
			}
			else
			{
				this.agentSpriteAnimator.Play("AgentSpriteJump");
			}
		}
		else if (flag15 && !this.depthMask.activeSelf && !this.jumped)
		{
			this.agentHitboxScript.EnterWater();
		}
		else if (!flag15 && this.depthMask.activeSelf && !this.jumped)
		{
			this.agentHitboxScript.ExitWater();
		}
		else if (flag15 && this.depthMask.activeSelf && !this.jumped && this.gc.multiplayerMode && this.agentSpriteAnimator.GetCurrentAnimatorStateInfo(0).IsName("AgentSpriteNoAnim") && this.onCamera)
		{
			this.agentHitboxScript.EnterWater(false);
		}
		if (flag2 && this.agentHitboxScript.dontHitItems && this.rb.velocity.magnitude <= 4f)
		{
			this.agentHitboxScript.objectList.Clear();
			this.agentHitboxScript.dontHitItems = false;
		}
		if (!this.setInitialJustHitByAgent)
		{
			if (this.justHitByAgent == null && this.gc.dummyAgent != null)
			{
				this.justHitByAgent = this.gc.dummyAgent;
			}
			this.setInitialJustHitByAgent = true;
		}
		if (this.combat.specialAttackTime > 0f)
		{
			this.statusEffects.HeldSpecialAbility();
		}
	}

	public void AgentFixedUpdate()
	{
		bool flag = this.oma._dead;
		if (!this.gc.serverPlayer)
		{
			flag = this.dead;
		}
		if (this.brain.active || (flag && this.deadTime < 1f))
		{
			if (!this.ghost)
			{
				if (this.bouncy || this.chargingForward)
				{
					this.curWallDestroyVelocity = this.rb.velocity;
					float magnitude = this.curWallDestroyVelocity.magnitude;
					if (magnitude > (float)(17 - this.wallDestroyDetector.breakSpeedModifier) || this.wallDestroyDetector.previousMagnitude > (float)(17 - this.wallDestroyDetector.breakSpeedModifier) || this.wallDestroyDetector.previousPreviousMagnitude > (float)(17 - this.wallDestroyDetector.breakSpeedModifier) || this.wallDestroyDetector.revertingMagnitude > (float)(17 - this.wallDestroyDetector.breakSpeedModifier))
					{
						this.wallDestroyDetector.RaycastCollisions();
					}
					this.wallDestroyDetector.previousPreviousPosition = this.previousPosition;
					this.wallDestroyDetector.previousPosition = this.tr.position;
					if ((magnitude > 17f || this.chargingForward) && !this.melee.specialLunge)
					{
						if (!this.wallDestroyDetector.wallsStop)
						{
							if (!this.testingNewWallDestroy)
							{
								this.go.layer = 10;
							}
							this.wallDestroyDetectorCollider.enabled = true;
							this.wallDestroyDetector.rb.simulated = true;
							this.wallDestroyDetector.mySmallerDetectorCollider.enabled = true;
							if ((this.gc.serverPlayer && !this.localPlayer && this.isPlayer != 0 && this.recentlyKnockedBack > 0f) || (!this.gc.serverPlayer && !this.localPlayer && this.recentlyKnockedBack > 0f))
							{
								this.agentCollider.enabled = true;
							}
							this.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
						}
						else
						{
							this.go.layer = 20;
							this.wallDestroyDetector.DisableIfPossible();
							base.StartCoroutine(this.wallDestroyDetector.RevertWallDestroyDetector(false));
						}
					}
					else if (this.wallDestroyDetector.wallsStop || this.go.layer == 10 || this.wallDestroyDetectorCollider.enabled)
					{
						this.wallDestroyDetector.wallsStop = false;
						this.go.layer = 20;
						this.wallDestroyDetector.DisableIfPossible();
						base.StartCoroutine(this.wallDestroyDetector.RevertWallDestroyDetector(false));
					}
				}
				else if (this.go.layer == 10)
				{
					this.go.layer = 20;
					this.wallDestroyDetector.DisableIfPossible();
					base.StartCoroutine(this.wallDestroyDetector.RevertWallDestroyDetector(false));
				}
			}
			if (this.dizzy && !flag && !this.fakeDead && !this.frozen && !this.hasGettingArrestedByAgent && !this.hasGettingBitByAgent && (this.gc.serverPlayer || this.clientOutOfControl))
			{
				this.movement.DizzyMovement();
				return;
			}
			if (this.isPlayer > 0 && !flag && !this.fakeDead && this.localPlayer)
			{
				this.movement.PlayerMovement();
				return;
			}
			if (this.isPlayer == 0 && this.gc.serverPlayer && this.chargingForward)
			{
				Vector2 vector = (Quaternion.AngleAxis(this.tr.eulerAngles.z - 90f, Vector3.forward) * Vector3.up).normalized;
				this.rb.AddForce(this.chargeDirection * 54f);
				this.chargeDirection = vector;
			}
		}
	}

	private void OnCollisionEnter2D(Collision2D other)
	{
		if ((this.wallDestroyDetector.rb.simulated || this.oma.mindControlled) && this.go.layer != 10)
		{
			if (other.collider.CompareTag("Wall"))
			{
				this.wallDestroyDetector.collided(other.collider, false, true);
				return;
			}
			if (other.collider.CompareTag("ObjectReal") || other.collider.CompareTag("ObjectRealSprite"))
			{
				this.wallDestroyDetector.collided(other.collider, false, true);
			}
		}
	}

	public void AgentLateUpdate()
	{
		this.curPosLateUpdate = this.tr.position;
		this.overWall = false;
		bool flag = this.oma._dead;
		if (!this.gc.serverPlayer)
		{
			flag = this.dead;
		}
		if ((this.brain.active || flag) && (this.brainUpdate.slowAIWait == 0 || this.agentActive) && this.curPosLateUpdate != this.previousPosTileDataCheck)
		{
			this.previousPosTileDataCheck = this.curPosLateUpdate;
			this.curTileData = this.gc.tileInfo.GetTileDataAndNearWater(this, this.curPosLateUpdate);
			this.curChunk = this.curTileData.chunkID;
			this.curOwnerTile = this.curTileData.owner;
		}
		if (this.objectAgent)
		{
			return;
		}
		if (this.onCamera)
		{
			if (this.agentHitboxScript.armsTr.localPosition != Vector3.zero)
			{
				this.agentHitboxScript.armsTr.localPosition = Vector3.zero;
			}
			if (this.agentHitboxScript.armsTr.transform.localRotation != Quaternion.identity)
			{
				this.agentHitboxScript.armsTr.transform.localRotation = Quaternion.identity;
			}
			if (this.agentHitboxScript.legsTr.localPosition != Vector3.zero)
			{
				this.agentHitboxScript.legsTr.transform.localPosition = Vector3.zero;
			}
			if (this.agentHitboxScript.legsTr.transform.localRotation != Quaternion.identity)
			{
				this.agentHitboxScript.legsTr.transform.localRotation = Quaternion.identity;
			}
		}
		bool flag2 = this.oma._underWater;
		if (!this.gc.serverPlayer)
		{
			flag2 = this.underWater;
		}
		if (this.hasLight && this.onCamera && !this.objectAgent)
		{
			if (this.lightBrightnessTiming == 0)
			{
				this.SetLightBrightness(flag);
			}
			this.lightBrightnessTiming++;
			if ((this.lightBrightnessTiming > 1 && !this.gc.consoleVersion) || this.lightBrightnessTiming > 3)
			{
				this.lightBrightnessTiming = 0;
			}
		}
		bool flag3 = true;
		if (this.ghost && this.isPlayer != 0)
		{
			flag3 = false;
		}
		if (!this.nearWater && !flag2)
		{
			flag3 = false;
		}
		bool flag4 = false;
		if (this.oma.mindControlled)
		{
			if (this.gc.serverPlayer)
			{
				flag4 = true;
			}
			else if (!this.gc.serverPlayer && this.mindControlAgent != null && this.mindControlAgent.localPlayer)
			{
				flag4 = true;
			}
		}
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && this.isPlayer != 0 && !this.localPlayer && !this.combat.clientBattle)
			{
				flag3 = false;
			}
			if (!this.gc.serverPlayer && !this.localPlayer && !this.combat.clientBattle && !flag4)
			{
				flag3 = false;
			}
			if (!this.brain.active)
			{
				flag3 = false;
			}
		}
		if (flag || (!this.gc.serverPlayer && !this.localPlayer && !this.jumped && !this.combat.clientBattle && !flag4))
		{
			if (this.curTileData.water && !flag2)
			{
				if (!this.ghost || this.isPlayer == 0)
				{
					if (this.teleporting)
					{
						this.agentHitboxScript.EnterWater(false);
					}
					else
					{
						this.agentHitboxScript.EnterWater();
					}
				}
				this.SetOverHole(true);
			}
			else if (!this.curTileData.water && flag2)
			{
				if (!this.ghost || this.isPlayer == 0)
				{
					this.agentHitboxScript.ExitWater();
				}
				this.SetOverHole(false);
			}
		}
		else if (flag3)
		{
			TileData tileData = this.gc.tileInfo.GetTileData(new Vector3(this.curPosLateUpdate.x, this.curPosLateUpdate.y - 0.32f, 0f));
			TileData tileData2 = this.gc.tileInfo.GetTileData(new Vector3(this.curPosLateUpdate.x - 0.32f, this.curPosLateUpdate.y, 0f));
			TileData tileData3 = this.gc.tileInfo.GetTileData(new Vector3(this.curPosLateUpdate.x + 0.32f, this.curPosLateUpdate.y, 0f));
			if (flag2 && !this.jumped && !this.Tripped())
			{
				tileData = this.gc.tileInfo.GetTileData(new Vector3(this.curPosLateUpdate.x, this.curPosLateUpdate.y - 0.48f, 0f));
				if (!tileData.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x, this.curPosLateUpdate.y + 0.32f);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
				else if (!this.curTileData.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x, this.curPosLateUpdate.y - 0.32f);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
				else if (!tileData2.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x + 0.32f, this.curPosLateUpdate.y);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
				else if (!tileData3.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x - 0.32f, this.curPosLateUpdate.y);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
			}
			else if (!this.jumped && !this.Tripped())
			{
				if (tileData.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x, this.curPosLateUpdate.y + 0.32f);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
				else if (this.curTileData.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x, this.curPosLateUpdate.y - 0.32f);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
				else if (tileData2.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x + 0.32f, this.curPosLateUpdate.y);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
				else if (tileData3.water)
				{
					if (this.justLanded)
					{
						this.curPosLateUpdate = new Vector3(this.curPosLateUpdate.x - 0.32f, this.curPosLateUpdate.y);
						this.tr.position = this.curPosLateUpdate;
					}
					else
					{
						this.Jump();
					}
				}
			}
		}
		if (flag2 && !flag && !this.ghost && !this.objectAgent && !this.hologram && this.brain.active)
		{
			bool flag5 = false;
			if (this.curTileData.waterReal != null)
			{
				foreach (string text in this.curTileData.waterReal.syringeContents)
				{
					flag5 = true;
					bool flag6 = false;
					using (List<StatusEffect>.Enumerator enumerator2 = this.statusEffects.StatusEffectList.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.statusEffectName == text)
							{
								flag6 = true;
							}
						}
					}
					if (this.preventStatusEffects)
					{
						flag6 = true;
					}
					if (!flag6)
					{
						bool flag7 = true;
						if (this.statusEffects.hasStatusEffect("BlockDebuffs") && this.statusEffects.IsAntidoteEffect(text))
						{
							flag7 = !this.gc.syringesIdentified.Contains(text);
						}
						if (flag7)
						{
							this.statusEffects.AddStatusEffectSpecial(text, null, this.curTileData.waterReal.causerAgent, false);
						}
						if (this.curTileData.waterReal != null)
						{
							for (int i = 0; i < this.curTileData.waterReal.syringeContents.Count; i++)
							{
								this.statusEffects.IdentifySyringe(this.curTileData.waterReal.syringeContents[i]);
							}
						}
					}
					if (this.isPlayer != 0)
					{
						InvItem invItem = this.inventory.FindItem("WaterPistol");
						if (invItem != null)
						{
							if (this.localPlayer)
							{
								if (!invItem.isWeapon && this.curTileData.waterReal != null)
								{
									invItem.itemFunctions.AddToWaterPistol(invItem, this, this.curTileData.waterReal.syringeContents[0], true, true);
								}
							}
							else if (this.fillWaterPistolClientTime <= 0f || this.justLanded)
							{
								this.objectMult.CallRpcFillWaterPistol(this.curTileData.waterReal.syringeContents[0]);
								this.fillWaterPistolClientTime = 1f;
							}
							else
							{
								this.fillWaterPistolClientTime -= Time.deltaTime;
							}
						}
					}
				}
				foreach (string text2 in this.curTileData.waterReal.effectContents)
				{
					flag5 = true;
					bool flag8 = false;
					using (List<StatusEffect>.Enumerator enumerator2 = this.statusEffects.StatusEffectList.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							if (enumerator2.Current.statusEffectName == text2)
							{
								flag8 = true;
							}
						}
					}
					if (this.preventStatusEffects)
					{
						flag8 = true;
					}
					if (this.recentlyAddedStatusEffect)
					{
						flag8 = true;
					}
					if (!flag8 && (!this.statusEffects.hasStatusEffect("BlockDebuffs") || !this.statusEffects.IsAntidoteEffect(text2)))
					{
						if (this.gc.multiplayer && this.gc.serverPlayer && this.playerColor != 0 && !this.localPlayer)
						{
							this.objectMult.CallRpcAddStatusEffectSpecial(text2, this.objectNetID, true, NetworkInstanceId.Invalid, false);
							base.StartCoroutine(this.RecentlyAddedStatusEffect());
						}
						else
						{
							this.statusEffects.AddStatusEffectSpecial(text2, null, this.curTileData.waterReal.causerAgent, false);
						}
					}
					if (this.isPlayer != 0)
					{
						InvItem invItem2 = this.inventory.FindItem("WaterPistol");
						if (invItem2 != null)
						{
							if (this.localPlayer)
							{
								if (!invItem2.isWeapon && this.curTileData.waterReal != null)
								{
									invItem2.itemFunctions.AddToWaterPistol(invItem2, this, this.curTileData.waterReal.effectContents[0], true, true);
								}
							}
							else if (this.fillWaterPistolClientTime <= 0f || this.justLanded)
							{
								this.objectMult.CallRpcFillWaterPistol(this.curTileData.waterReal.effectContents[0]);
								this.fillWaterPistolClientTime = 1f;
							}
							else
							{
								this.fillWaterPistolClientTime -= Time.deltaTime;
							}
						}
					}
				}
			}
			if (this.statusEffects.hasSpecialAbility("WaterCannon") && !flag5 && this.inventory.equippedSpecialAbility != null)
			{
				this.inventory.equippedSpecialAbility.invItemCount = this.inventory.equippedSpecialAbility.initCount;
			}
		}
		if (this.curTileData != null)
		{
			if (this.curTileData.water)
			{
				this.SetOverHole(true);
			}
			if (this.curTileData.dangerousToWalk || this.curTileData.hole || this.curTileData.conveyorBelt || this.curTileData.incinerator || this.curTileData.futureHole)
			{
				this.overDanger = true;
			}
			else
			{
				this.overDanger = false;
			}
			if (this.curTileData.ice && !this.onIce && !this.ghost && !this.teleporting)
			{
				this.onIce = true;
				this.movement.SetPhysics("Ice");
			}
			else if ((!this.curTileData.ice || this.ghost) && this.onIce)
			{
				this.onIce = false;
				this.movement.SetPhysics("Normal");
			}
			this.justLanded = false;
			if ((!this.gc.debugMode || this.isPlayer == 0) && (this.gc.serverPlayer || this.localPlayer) && (!this.gc.serverPlayer || this.isPlayer == 0 || this.localPlayer) && (this.brainUpdate.collidersEnabled || this.curTileData.wallMaterial == wallMaterialType.LockdownWall))
			{
				if (this.curTileData.wallMaterial != wallMaterialType.None && !this.curTileData.destroyedWall)
				{
					if (this.curTileData.wallMaterial == wallMaterialType.Normal || this.curTileData.wallMaterial == wallMaterialType.Border || this.curTileData.wallMaterial == wallMaterialType.Wood || this.curTileData.wallMaterial == wallMaterialType.Steel || this.curTileData.wallMaterial == wallMaterialType.Glass || this.curTileData.wallMaterial == wallMaterialType.LockdownWall)
					{
						bool flag9 = false;
						if (this.curTileData.posY != 0 && this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).destroyedWindow)
						{
							flag9 = true;
						}
						if (flag9)
						{
							goto IL_12DC;
						}
						this.overWall = true;
						if (this.ghost || (this.curTileData.wallMaterial == wallMaterialType.LockdownWall && !this.curTileData.lockdownWallJustWentUp))
						{
							goto IL_12DC;
						}
						this.timeInWall++;
						if (Time.timeScale == 0f)
						{
							goto IL_12DC;
						}
						int num = 5;
						if (this.curTileData.wallMaterial == wallMaterialType.Border)
						{
							num = 60;
						}
						if ((float)this.timeInWall < (float)num * (1f / Time.timeScale) || !(this.mostRecentLandPosLight2 != Vector3.zero))
						{
							goto IL_12DC;
						}
						try
						{
							TileData tileData4 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x + 0.64f, this.tr.position.y + 0.64f, this.tr.position.z));
							TileData tileData5 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x + 0.64f, this.tr.position.y - 0.64f, this.tr.position.z));
							TileData tileData6 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, this.tr.position.z));
							TileData tileData7 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, this.tr.position.z));
							TileData tileData8 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x, this.tr.position.y - 0.64f, this.tr.position.z));
							TileData tileData9 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x - 0.64f, this.tr.position.y + 0.64f, this.tr.position.z));
							TileData tileData10 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x - 0.64f, this.tr.position.y - 0.64f, this.tr.position.z));
							TileData tileData11 = this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, this.tr.position.z));
							if (tileData4.wallMaterial != wallMaterialType.None && !tileData4.destroyedWall && tileData5.wallMaterial != wallMaterialType.None && !tileData5.destroyedWall && tileData6.wallMaterial != wallMaterialType.None && !tileData6.destroyedWall && tileData7.wallMaterial != wallMaterialType.None && !tileData7.destroyedWall && tileData8.wallMaterial != wallMaterialType.None && !tileData8.destroyedWall && tileData9.wallMaterial != wallMaterialType.None && !tileData9.destroyedWall && tileData10.wallMaterial != wallMaterialType.None && !tileData10.destroyedWall && tileData11.wallMaterial != wallMaterialType.None && !tileData11.destroyedWall)
							{
								this.tr.position = this.mostRecentLandPosLight2;
								this.curPosLateUpdate = this.mostRecentLandPosLight2;
							}
							goto IL_12DC;
						}
						catch
						{
							goto IL_12DC;
						}
					}
					this.timeInWall = 0;
				}
				else
				{
					this.timeInWall = 0;
				}
			}
			IL_12DC:
			if ((this.copBot || this.killerRobot || this.electronic) && (this.localPlayer || (this.gc.serverPlayer && this.isPlayer == 0)) && !this.dead && !this.ghost && !this.jumped && !this.disappeared)
			{
				if (flag2)
				{
					this.timeInWater += Time.deltaTime;
					if (Time.timeScale != 0f && this.timeInWater > 1f)
					{
						this.lastHitByAgent = null;
						this.justHitByAgent2 = null;
						if (!this.dead)
						{
							this.deathMethod = "Water";
							this.deathKiller = "Nature";
						}
						if (this.gc.challenges.Contains("LowHealth"))
						{
							this.statusEffects.ChangeHealth(-1f);
						}
						else
						{
							this.statusEffects.ChangeHealth(-2f);
						}
						this.gc.audioHandler.Play(this, "WithdrawalDamage");
						this.timeInWater = 0f;
					}
				}
				else if (this.curTileData.spillWater)
				{
					this.timeInWater += Time.deltaTime;
					if (Time.timeScale != 0f && this.timeInWater > 1f)
					{
						this.lastHitByAgent = null;
						this.justHitByAgent2 = null;
						if (!this.dead)
						{
							this.deathMethod = "Water";
							this.deathKiller = "Nature";
						}
						if (this.gc.challenges.Contains("LowHealth"))
						{
							this.statusEffects.ChangeHealth(-1f);
						}
						else
						{
							this.statusEffects.ChangeHealth(-1f);
						}
						this.gc.audioHandler.Play(this, "WithdrawalDamage");
						this.timeInWater = 0f;
					}
				}
			}
		}
		if (!this.objectAgent && (this.onCamera || this.mostRecentGoalCode == goalType.Battle || !this.gc.loadCompleteReally) && this.agentSpriteContainer.rotation != Quaternion.identity)
		{
			this.agentSpriteContainer.rotation = Quaternion.identity;
			this.agentSpriteTransform.rotation = Quaternion.identity;
			this.agentItemColliderTr.rotation = Quaternion.identity;
			if (!this.gc.consoleVersion)
			{
				this.agentMouseBoxTr.rotation = Quaternion.identity;
			}
			if (this.isPlayer > 0)
			{
				this.interactionHelper.tr.rotation = Quaternion.identity;
			}
		}
		this.previousPositionTick = this.curPosLateUpdate;
		if (!this.objectAgent && this.onCamera)
		{
			try
			{
				float num2 = 0f;
				float num3 = 0f;
				if ((this.objectMult.chargingSpecialLunge || this.objectMult.gettingBitByAgent != null || this.aboutToCombust || this.electrocuted) && !flag && !this.zombified && !this.frozen && !this.hasGettingArrestedByAgent && Time.timeScale != 0f)
				{
					num2 = global::UnityEngine.Random.Range(-0.04f, 0.04f);
					num3 = global::UnityEngine.Random.Range(-0.04f, 0.04f);
				}
				Vector3 vector = new Vector3(this.curPosLateUpdate.x + num2, this.curPosLateUpdate.y + 0.08f + num3 + (this.agentSpriteTransform.localScale.x / 3f - 0.33333f), -2f + (this.curPosLateUpdate.y - 0.08f) * 100f / 100000f);
				this.agentSpriteContainer.position = vector;
				if (!this.gc.consoleVersion)
				{
					if (this.agentSpriteTransform.localScale.x > 1f)
					{
						this.agentMouseBoxTr.position = new Vector3(this.curPosLateUpdate.x + num2, this.curPosLateUpdate.y + 0.08f + num3 + (this.agentSpriteTransform.localScale.x / 3f - 0.33333f), this.agentSpriteContainer.position.z - 0.02f);
						this.agentMouseBoxTr.localScale = this.agentSpriteTransform.localScale;
					}
					else
					{
						this.agentMouseBoxTr.position = new Vector3(this.curPosLateUpdate.x + num2, this.curPosLateUpdate.y + 0.08f + num3, this.agentSpriteContainer.position.z - 0.02f);
						this.agentMouseBoxTr.localScale = Vector3.one;
					}
				}
			}
			catch
			{
			}
			if (this.isPlayer == 0 && !this.gc.sessionDataBig.noShowNPCIdentifier)
			{
				Agent agent = this.gc.playerAgent;
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					float num4 = 9999f;
					Agent agent2 = null;
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						Agent agent3 = this.gc.playerAgentList[j];
						float num5 = Vector2.Distance(this.curPosition, agent3.curPosition);
						if (num5 < num4)
						{
							agent2 = agent3;
							num4 = num5;
						}
					}
					if (num4 != 9999f)
					{
						if (agent2.agentID != this.previousIdentifierAgentID)
						{
							if (this.previousIdentifierTime > 0f)
							{
								this.previousIdentifierTime -= Time.deltaTime;
							}
							else
							{
								agent = agent2;
								this.previousIdentifierAgentID = agent2.agentID;
								this.previousIdentifierTime = 2f;
							}
						}
						else
						{
							agent = agent2;
							this.previousIdentifierAgentID = agent2.agentID;
							this.previousIdentifierTime = 2f;
						}
					}
				}
				relStatus relCode = this.relationships.GetRelCode(agent);
				if ((relCode != relStatus.Hostile && relCode != relStatus.Aligned && relCode != relStatus.Loyal && relCode != relStatus.Submissive) || this.dead || this.FellInHole() || this.disappeared || this.gc.cinematic || this.invisible || this.rogueVisionInvisible)
				{
					if (this.identifierRel != relStatus.Neutral)
					{
						this.identifierRel = relStatus.Neutral;
						this.playerIdentifier.SetActive(false);
					}
				}
				else if (relCode == relStatus.Hostile)
				{
					if (this.identifierRel != relStatus.Hostile)
					{
						this.identifierRel = relStatus.Hostile;
						this.playerIdentifier.SetActive(true);
						tk2dSprite component = this.playerIdentifier.GetComponent<tk2dSprite>();
						component.SetSprite(component.GetSpriteIdByName("PlayerIdentifierHostile"));
					}
				}
				else if ((relCode == relStatus.Aligned || relCode == relStatus.Loyal || relCode == relStatus.Submissive) && this.identifierRel != relStatus.Aligned)
				{
					this.identifierRel = relStatus.Aligned;
					this.playerIdentifier.SetActive(true);
					tk2dSprite component2 = this.playerIdentifier.GetComponent<tk2dSprite>();
					component2.SetSprite(component2.GetSpriteIdByName("PlayerIdentifierAligned"));
				}
			}
		}
		if (!this.objectAgent && (this.onCamera || this.gc.multiplayerMode) && this.gc.loadComplete && !flag && (this.brain.active || !this.gc.serverPlayer))
		{
			this.SetImageAngle();
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.isPlayer == 0)
		{
			if (this.opponent != this.previousOpponent)
			{
				this.SetPreviousOpponent(this.opponent);
				if (this.opponent == null)
				{
					this.oma.NetworkopponentID = NetworkInstanceId.Invalid;
				}
				else
				{
					this.oma.NetworkopponentID = this.opponent.objectNetID;
				}
			}
			if (this.employer != this.previousEmployer)
			{
				this.previousEmployer = this.employer;
				if (this.employer == null)
				{
					this.oma.NetworkemployerID = NetworkInstanceId.Invalid;
				}
				else
				{
					this.oma.NetworkemployerID = this.employer.objectNetID;
				}
			}
			if (this.following != this.previousFollowing)
			{
				this.previousFollowing = this.following;
				if (this.following == null)
				{
					this.oma.NetworkfollowingID = NetworkInstanceId.Invalid;
					return;
				}
				this.oma.NetworkfollowingID = this.following.objectNetID;
			}
		}
	}

	public void StreamingWanderUpdate()
	{
		this.streamingWanderTimer++;
		if (this.streamingWanderTimer == 6 && !this.teleporting)
		{
			this.streamingWanderTimer = 0;
			bool flag = false;
			if (this.curTileData != null)
			{
				Vector2 chunkWorldDataPos = this.gc.saveLoadStreaming.GetChunkWorldDataPos(this.curPosition);
				int num = (int)chunkWorldDataPos.x;
				int num2 = (int)chunkWorldDataPos.y;
				for (int i = 0; i < this.gc.streamingWorldController.tilemaps.Count; i++)
				{
					Vector2 worldChunkPos = this.gc.streamingWorldController.tilemaps[i].worldChunkPos;
					this.gc.streamingWorldController.tilemaps[i].chunk.transform.position;
					if (worldChunkPos == new Vector2((float)num, (float)num2))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag && this.streamingChunkLoaded && !this.fakeNotActiveStreaming)
			{
				if (this.startingChunkWander != 0 || this.defaultGoalCode == goalType.WanderFar)
				{
					if (this.employer != null && (this.jobCode != jobType.GoHere || this.jobBigCode != jobType.GoHere))
					{
						this.tr.position = this.gc.tileInfo.FindLocationNearLocation(this.employer.tr.position, this.employer, 0.32f, 0.96f, true, false);
						this.SpawnParticleEffect("Spawn", this.tr.position);
						this.gc.audioHandler.Play(this, "SpawnOnClients");
						return;
					}
					if (this.startingChunkWander == 0)
					{
						this.startingChunkWander = 1;
					}
					if (this.startingChunkWanderReal == this.gc.streamingWorldController.destroyingChunkReal && this.startingChunkWanderReal != null)
					{
						return;
					}
					this.originalPosReal = this.tr.position;
					TileData tileData = this.gc.tileInfo.GetTileData32(this.tr.position);
					this.originalSpawnerPos = new Vector2((float)tileData.posX, (float)tileData.posY);
				}
				else if (this.startingChunkReal == this.gc.streamingWorldController.destroyingChunkReal)
				{
					return;
				}
				if (this.StreamingDontDisappear(false))
				{
					this.fakeNotActiveStreaming = true;
					if (!this.dead)
					{
						this.rb.velocity = Vector2.zero;
						this.movement.StopChargingForward();
						this.pathing = 0;
						this.movement.PathStop();
						if (this.startingChunkWander == 0)
						{
							this.tr.position = base.startingPosition;
						}
					}
					this.CheckSaveWorldData();
					return;
				}
				string[] array = new string[12];
				array[0] = "Agent went out of bounds: ";
				array[1] = ((this != null) ? this.ToString() : null);
				array[2] = " - ";
				array[3] = this.tr.position.ToString();
				array[4] = " - ";
				array[5] = this.startingChunkWander.ToString();
				array[6] = " - ";
				int num3 = 7;
				Chunk chunk = this.startingChunkWanderReal;
				array[num3] = ((chunk != null) ? chunk.ToString() : null);
				array[8] = " - ";
				int num4 = 9;
				Chunk destroyingChunkReal = this.gc.streamingWorldController.destroyingChunkReal;
				array[num4] = ((destroyingChunkReal != null) ? destroyingChunkReal.ToString() : null);
				array[10] = " - ";
				array[11] = (this.startingChunkWanderReal == this.gc.streamingWorldController.destroyingChunkReal).ToString();
				Debug.LogError(string.Concat(array));
				this.CheckSaveWorldData();
				this.brainUpdate.TurnOnCollision();
				this.gc.poolsScene.ResetAgent(this);
				this.gc.poolsScene.agentList.Remove(this);
				this.gc.poolsScene.agentList.Insert(this.gc.poolsScene.agentList.Count, this);
				this.gc.poolsScene.agentListGo.Remove(this.go);
				this.gc.poolsScene.agentListGo.Insert(this.gc.poolsScene.agentListGo.Count, this.go);
				this.gc.poolsScene.ResetAgentRemoveFromLists(this);
			}
		}
	}
}
