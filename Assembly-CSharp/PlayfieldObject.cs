using System;
using System.Collections;
using System.Collections.Generic;
using Mirror;
using Pathfinding;
using UnityEngine;

public class PlayfieldObject : MonoBehaviour
{
	public int UID;

	public int curChunk;

	public int curOwnerTile;

	public Chunk startingChunkReal;

	public bool hasStartingChunkReal;

	public string chunkFunctionType;

	public string scenarioChoice;

	public int streamingChunkObjectID;

	public uint objectNetID;

	public string objectName2;

	public bool didAwake;

	public bool dirtyObject;

	public bool fakeActive;

	public bool immediateInteractions;

	public bool justInteractedImmediate;

	public NetworkIdentity networkIdentity;

	public ObjectMult objectMult;

	public ObjectMultExtra objectMultExtra;

	public ObjectMultExtraVars objectMultExtraVars;

	public ObjectMultUnreliable objectMultUnreliable;

	public ObjectMultReliableFragmented objectMultReliableFragmented;

	public ObjectMultObject objectMultObject;

	public ObjectMultItem objectMultItem;

	public ObjectMultPlayfield objectMultPlayfield;

	public ObjectMultAgent objectMultAgent;

	public ObjectMultObject ora;

	public ObjectMultAgent oma;

	public ObjectMultItem oia;

	public ObjectMultFire ofa;

	public ObjectMultGas osa;

	public ObjectMultHole oha;

	public ObjectMultGeneric oga;

	public InvDatabase playerInvDatabase;

	public InvDatabase objectInvDatabase;

	public InvDatabase agentInvDatabase;

	public InvDatabase specialInvDatabase;

	public GameObject specialInvDatabasePrefab;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public PlayfieldObjectInteractions playfieldObjectInteractions;

	public List<string> buttons = new List<string>();

	public List<string> buttonsExtra = new List<string>();

	public List<int> buttonPrices = new List<int>();

	public int buttonsBeforePush;

	public GraphUpdateScene graphUpdateScene;

	public Shader defaultShader;

	public Color defaultColor;

	public NetworkTransformReliable networkTransform;

	public NetworkRigidbodyUnreliable2D networkRigidbody;

	public NetworkLerpRigidbodyCustom networkTransformCustomRb;

	public ParticleEffect particleEffect;

	public bool particleEffectGetsDeattached;

	public bool particleEffectAttached;

	public bool dontDestroyOnLevelEnd;

	public bool fakeStreaming;

	public bool cameFromFakeStreaming;

	public GameController gc;

	public GameResources gr;

	public Transform tr;

	public Rigidbody2D rb;

	public GameObject go;

	public tk2dSprite spr;

	public Transform sprTr;

	public ObjectSprite objectSprite;

	public Danger danger;

	public AudioSource audioSource;

	public GameObject soundHelper;

	public Fire fire;

	public Fire destroyedByFire;

	public LightReal lightReal;

	public LightReal lightRealSpecial;

	public LightTemp lightTemp;

	public QuestMarker questObjectMarker;

	public QuestMarker nonQuestObjectMarker;

	public QuestMarker homeBaseMarker;

	public Agent counterAgent;

	public PlayfieldObject knockedByObject;

	public Agent commander;

	public Vector3 originalLocation;

	public string description;

	public string playfieldObjectType;

	public Agent interactingAgent;

	public TalkText talkText;

	public ObjectInfo[] objectInfo;

	public bool showingObjectInfo;

	public StateIndicator stateIndicator;

	public bool[] visibleToMultPlayer;

	public bool mouseable = true;

	public bool simpleObject;

	public bool tempNoInteractions;

	public bool tempNoMeleeHits;

	public bool notRealObject;

	public bool bulletsCanPass;

	public bool meleeCanPass;

	public bool blocksView;

	public string hazardType;

	public bulletStatus bulletType;

	public float observeDistance;

	public Vector3 observeLocation;

	public float timer = -1f;

	public bool important;

	public bool chestReal;

	public float aimAtAngle;

	public float aimAtDistance;

	public bool spawnChanceSpecial;

	public bool dontSpawn;

	public bool burnt;

	public float hardToSeeFromDistance = 1f;

	public bool makeObjectsHaveColliders;

	public bool hasInteracted;

	public bool rogueVisionInvisible;

	public bool rogueVisionUseFar;

	public bool rogueVisionSeen;

	public bool lowInteractionPriority;

	public string ambientAudio;

	public bool specialCaseAmbient;

	public Vector2 curPosition;

	public Vector2 originalSpawnerPos;

	public Vector2 originalPosReal;

	public bool hasDanger;

	public bool dangerWasEnabled;

	public bool hasTalkText;

	public bool hackingToolUsed;

	public bool hiredHackerHacking;

	public bool justStoppedOperating;

	public bool spawnedExplosion;

	public bool spawnedBigQuestMarkerRecently;

	public int hasStatusText;

	public bool nonLethal;

	public bool buttonsHaveTooltips;

	public byte lightAlpha;

	public int extraVar;

	public string extraVarString;

	public string extraVarString2;

	public string extraVarString3;

	public string extraVarString4;

	public int questTrigger;

	public GameObject audioObject;

	public int damagedAmount;

	public int tickEndDamage;

	public bool tickEndDamageFromClient;

	public int damageThisTick;

	public PlayfieldObject tickEndObject;

	public Bullet tickEndBullet;

	public Quaternion tickEndRotation;

	public bool shotgunHitsThisTick;

	public float recentlyKnockedBack;

	public bool importantToClient;

	public bool onCamera;

	public bool wasOnCamera;

	public bool tempRun;

	public bool hasOptionalQuest;

	public bool noAngerOnHit;

	public List<string> potentialQuestTypes = new List<string>();

	public Agent playfieldObjectAgent;

	public ObjectReal playfieldObjectReal;

	public Item playfieldObjectItem;

	public Bullet playfieldObjectBullet;

	public Melee playfieldObjectMelee;

	public Noise playfieldObjectNoise;

	public Explosion playfieldObjectExplosion;

	public Fire playfieldObjectFire;

	public Gas playfieldObjectGas;

	public bool isAgent;

	public bool isItem;

	public bool isWreckage;

	public bool isObjectReal;

	public bool isBullet;

	public bool isMelee;

	public bool isNoise;

	public bool isExplosion;

	public bool isFire;

	public bool isGas;

	public bool isHole;

	public bool dontRecycleOrDestroy;

	public bool mustDestroyNotRecycle;

	public bool hasObjectAgentFire;

	public bool hasWallFire;

	public Fire objectAgentFire;

	public bool isQuestObject;

	public bool isBigQuestObject;

	public string bigQuestType;

	public bool noBigQuestMarker;

	public bool showBigQuestMarker;

	public bool bigQuestMarkerAlwaysSeen;

	public bool bigQuestMarkerMustBeDiscovered;

	public bool serverSaysStopOperating;

	public bool hasSpecialInvDatabase;

	public bool dontPlayMultAudio;

	public bool exitingRange;

	protected bool noMoreObjectActions;

	private bool removingObjectRealLate;

	public Agent operatingAgent;

	public InvItem operatingItem;

	public string operatingBarType;

	private int firstTicks;

	private float timeOperating;

	public bool justFinishedOperating;

	public bool tempNoOperating;

	public bool mustStopOperating;

	public int timeCountdownClock;

	private bool tickEndShakes = true;

	public string objectName
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.objectName;
			}
			if (this.isObjectReal)
			{
				return this.ora.objectName;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.objectName;
			}
			if (this.isFire)
			{
				return this.ofa.objectName;
			}
			if (this.isGas)
			{
				return this.osa.objectName;
			}
			if (this.isHole)
			{
				try
				{
					return this.oha.objectName;
				}
				catch
				{
					return "Hole";
				}
			}
			string objectName;
			try
			{
				objectName = this.oga.objectName;
			}
			catch
			{
				objectName = this.objectName2;
			}
			return objectName;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.NetworkobjectName = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.NetworkobjectName = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.NetworkobjectName = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.NetworkobjectName = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.NetworkobjectName = value;
				return;
			}
			if (this.isHole)
			{
				try
				{
					this.oha.NetworkobjectName = value;
					return;
				}
				catch
				{
					this.objectName2 = value;
					return;
				}
			}
			try
			{
				this.oga.NetworkobjectName = value;
			}
			catch
			{
				this.objectName2 = value;
			}
		}
	}

	public int questNum
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.questNum;
			}
			if (this.isObjectReal)
			{
				return this.ora.questNum;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.questNum;
			}
			if (this.isFire)
			{
				return this.ofa.questNum;
			}
			if (this.isGas)
			{
				return this.osa.questNum;
			}
			if (this.isHole)
			{
				return this.oha.questNum;
			}
			return this.oga.questNum;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.questNum = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.questNum = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.questNum = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.questNum = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.questNum = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.questNum = value;
				return;
			}
			this.oga.questNum = value;
		}
	}

	public bool functional
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.functional;
			}
			if (this.isObjectReal)
			{
				return this.ora.functional;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.functional;
			}
			if (this.isFire)
			{
				return this.ofa.functional;
			}
			if (this.isGas)
			{
				return this.osa.functional;
			}
			if (this.isHole)
			{
				return this.oha.functional;
			}
			return this.oga.functional;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.functional = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.functional = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.functional = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.functional = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.functional = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.functional = value;
				return;
			}
			this.oga.functional = value;
		}
	}

	public bool hackable
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.hackable;
			}
			if (this.isObjectReal)
			{
				return this.ora.hackable;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.hackable;
			}
			if (this.isFire)
			{
				return this.ofa.hackable;
			}
			if (this.isGas)
			{
				return this.osa.hackable;
			}
			if (this.isHole)
			{
				return this.oha.hackable;
			}
			return this.oga.hackable;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.hackable = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.hackable = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.hackable = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.hackable = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.hackable = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.hackable = value;
				return;
			}
			this.oga.hackable = value;
		}
	}

	public bool interactable
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.interactable;
			}
			if (this.isObjectReal)
			{
				return this.ora.interactable;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.interactable;
			}
			if (this.isFire)
			{
				return this.ofa.interactable;
			}
			if (this.isGas)
			{
				return this.osa.interactable;
			}
			if (this.isHole)
			{
				return this.oha.interactable;
			}
			return this.oga.interactable;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.interactable = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.interactable = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.interactable = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.interactable = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.interactable = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.interactable = value;
				return;
			}
			this.oga.interactable = value;
		}
	}

	public bool someoneInteracting
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.someoneInteracting;
			}
			if (this.isObjectReal)
			{
				return this.ora.someoneInteracting;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.someoneInteracting;
			}
			if (this.isFire)
			{
				return this.ofa.someoneInteracting;
			}
			if (this.isGas)
			{
				return this.osa.someoneInteracting;
			}
			if (this.isHole)
			{
				return this.oha.someoneInteracting;
			}
			return this.oga.someoneInteracting;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.someoneInteracting = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.someoneInteracting = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.someoneInteracting = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.someoneInteracting = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.someoneInteracting = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.someoneInteracting = value;
				return;
			}
			this.oga.someoneInteracting = value;
		}
	}

	public bool noHighlighting
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.noHighlighting;
			}
			if (this.isObjectReal)
			{
				return this.ora.noHighlighting;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.noHighlighting;
			}
			if (this.isFire)
			{
				return this.ofa.noHighlighting;
			}
			if (this.isGas)
			{
				return this.osa.noHighlighting;
			}
			if (this.isHole)
			{
				return this.oha.noHighlighting;
			}
			return this.oga.noHighlighting;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.noHighlighting = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.noHighlighting = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.noHighlighting = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.noHighlighting = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.noHighlighting = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.noHighlighting = value;
				return;
			}
			this.oga.noHighlighting = value;
		}
	}

	public int startingChunk
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.startingChunk;
			}
			if (this.isObjectReal)
			{
				return this.ora.startingChunk;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.startingChunk;
			}
			if (this.isFire)
			{
				return this.ofa.startingChunk;
			}
			if (this.isGas)
			{
				return this.osa.startingChunk;
			}
			if (this.isHole)
			{
				return this.oha.startingChunk;
			}
			return this.oga.startingChunk;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.startingChunk = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.startingChunk = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.startingChunk = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.startingChunk = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.startingChunk = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.startingChunk = value;
				return;
			}
			this.oga.startingChunk = value;
		}
	}

	public int startingSector
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.startingSector;
			}
			if (this.isObjectReal)
			{
				return this.ora.startingSector;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.startingSector;
			}
			if (this.isFire)
			{
				return this.ofa.startingSector;
			}
			if (this.isGas)
			{
				return this.osa.startingSector;
			}
			if (this.isHole)
			{
				return this.oha.startingSector;
			}
			return this.oga.startingSector;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.startingSector = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.startingSector = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.startingSector = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.startingSector = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.startingSector = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.startingSector = value;
				return;
			}
			this.oga.startingSector = value;
		}
	}

	public int hazardDamage
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.hazardDamage;
			}
			if (this.isObjectReal)
			{
				return this.ora.hazardDamage;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.hazardDamage;
			}
			if (this.isFire)
			{
				return this.ofa.hazardDamage;
			}
			if (this.isGas)
			{
				return this.osa.hazardDamage;
			}
			if (this.isHole)
			{
				return this.oha.hazardDamage;
			}
			return this.oga.hazardDamage;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.hazardDamage = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.hazardDamage = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.hazardDamage = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.hazardDamage = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.hazardDamage = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.hazardDamage = value;
				return;
			}
			this.oga.hazardDamage = value;
		}
	}

	public string startingChunkRealDescription
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.startingChunkRealDescription;
			}
			if (this.isObjectReal)
			{
				return this.ora.startingChunkRealDescription;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.startingChunkRealDescription;
			}
			if (this.isFire)
			{
				return this.ofa.startingChunkRealDescription;
			}
			if (this.isGas)
			{
				return this.osa.startingChunkRealDescription;
			}
			if (this.isHole)
			{
				return this.oha.startingChunkRealDescription;
			}
			return this.oga.startingChunkRealDescription;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.NetworkstartingChunkRealDescription = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.NetworkstartingChunkRealDescription = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.NetworkstartingChunkRealDescription = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.NetworkstartingChunkRealDescription = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.NetworkstartingChunkRealDescription = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.NetworkstartingChunkRealDescription = value;
				return;
			}
			this.oga.NetworkstartingChunkRealDescription = value;
		}
	}

	public Vector2 startingPosition
	{
		get
		{
			if (this.isAgent)
			{
				return this.oma.startingPosition;
			}
			if (this.isObjectReal)
			{
				return this.ora.startingPosition;
			}
			if (this.isItem || this.isWreckage)
			{
				return this.oia.startingPosition;
			}
			if (this.isFire)
			{
				return this.ofa.startingPosition;
			}
			if (this.isGas)
			{
				return this.osa.startingPosition;
			}
			if (this.isHole)
			{
				return this.oha.startingPosition;
			}
			return this.oga.startingPosition;
		}
		set
		{
			if (this.isAgent)
			{
				this.oma.NetworkstartingPosition = value;
				return;
			}
			if (this.isObjectReal)
			{
				this.ora.NetworkstartingPosition = value;
				return;
			}
			if (this.isItem || this.isWreckage)
			{
				this.oia.NetworkstartingPosition = value;
				return;
			}
			if (this.isFire)
			{
				this.ofa.NetworkstartingPosition = value;
				return;
			}
			if (this.isGas)
			{
				this.osa.NetworkstartingPosition = value;
				return;
			}
			if (this.isHole)
			{
				this.oha.NetworkstartingPosition = value;
				return;
			}
			this.oga.NetworkstartingPosition = value;
		}
	}

	public virtual void RevertAllVars()
	{
		this.curChunk = 0;
		this.curOwnerTile = 0;
		this.startingChunkReal = null;
		this.hasStartingChunkReal = false;
		this.chunkFunctionType = "";
		this.scenarioChoice = "";
		this.streamingChunkObjectID = 0;
		if (this.objectMultPlayfield == null)
		{
			this.objectMultPlayfield = base.GetComponent<ObjectMultPlayfield>();
		}
		this.objectNetID = 0U;
		try
		{
			if (this.objectName != "")
			{
				this.objectName = "";
			}
		}
		catch
		{
		}
		if (!this.functional)
		{
			this.functional = true;
		}
		if (this.hackable)
		{
			this.hackable = false;
		}
		if (!this.interactable)
		{
			this.interactable = true;
		}
		if (this.startingChunk != 0)
		{
			this.startingChunk = 0;
		}
		if (this.startingChunkRealDescription != "")
		{
			this.startingChunkRealDescription = "";
		}
		if (this.startingSector != 0)
		{
			this.startingSector = 0;
		}
		if (this.startingPosition != Vector2.zero)
		{
			this.startingPosition = Vector2.zero;
		}
		if (this.hazardDamage != 0)
		{
			this.hazardDamage = 0;
		}
		if (this.someoneInteracting)
		{
			this.someoneInteracting = false;
		}
		if (this.noHighlighting)
		{
			this.noHighlighting = false;
		}
		this.fakeActive = false;
		this.immediateInteractions = false;
		this.justInteractedImmediate = false;
		this.playerInvDatabase = null;
		this.buttons.Clear();
		this.buttonsExtra.Clear();
		this.buttonPrices.Clear();
		this.buttonsBeforePush = 0;
		this.defaultShader = null;
		this.particleEffect = null;
		this.particleEffectGetsDeattached = false;
		this.particleEffectAttached = false;
		this.dontDestroyOnLevelEnd = false;
		this.fakeStreaming = false;
		this.cameFromFakeStreaming = false;
		this.danger = null;
		this.audioSource = null;
		this.soundHelper = null;
		this.fire = null;
		this.destroyedByFire = null;
		this.lightRealSpecial = null;
		this.lightTemp = null;
		this.questObjectMarker = null;
		this.nonQuestObjectMarker = null;
		this.homeBaseMarker = null;
		this.counterAgent = null;
		this.knockedByObject = null;
		this.commander = null;
		this.originalLocation = Vector3.zero;
		this.description = "";
		this.interactingAgent = null;
		this.talkText = null;
		this.objectInfo = new ObjectInfo[4];
		this.showingObjectInfo = false;
		this.stateIndicator = null;
		this.visibleToMultPlayer = new bool[4];
		this.mouseable = true;
		this.simpleObject = false;
		this.tempNoInteractions = false;
		this.tempNoMeleeHits = false;
		this.bulletsCanPass = false;
		this.meleeCanPass = false;
		this.blocksView = false;
		this.hazardType = "";
		this.bulletType = bulletStatus.None;
		this.observeDistance = 0f;
		this.observeLocation = Vector3.zero;
		this.timer = -1f;
		this.important = false;
		this.chestReal = false;
		this.aimAtAngle = 0f;
		this.aimAtDistance = 0f;
		this.spawnChanceSpecial = false;
		this.dontSpawn = false;
		this.burnt = false;
		this.hardToSeeFromDistance = 1f;
		this.makeObjectsHaveColliders = false;
		this.hasInteracted = false;
		this.rogueVisionInvisible = false;
		this.rogueVisionUseFar = false;
		this.rogueVisionSeen = false;
		this.lowInteractionPriority = false;
		this.specialCaseAmbient = false;
		this.curPosition = Vector2.zero;
		this.originalSpawnerPos = Vector2.zero;
		this.originalPosReal = Vector2.zero;
		this.hasDanger = false;
		this.dangerWasEnabled = false;
		this.hasTalkText = false;
		this.hackingToolUsed = false;
		this.hiredHackerHacking = false;
		this.justStoppedOperating = false;
		this.spawnedExplosion = false;
		this.spawnedBigQuestMarkerRecently = false;
		this.hasStatusText = 0;
		this.nonLethal = false;
		this.buttonsHaveTooltips = false;
		this.lightAlpha = 0;
		this.extraVar = 0;
		this.extraVarString = "";
		this.extraVarString2 = "";
		this.extraVarString3 = "";
		this.extraVarString4 = "";
		this.questTrigger = 0;
		this.audioObject = null;
		this.damagedAmount = 0;
		this.tickEndDamage = 0;
		this.tickEndDamageFromClient = false;
		this.damageThisTick = 0;
		this.tickEndObject = null;
		this.tickEndBullet = null;
		this.tickEndRotation = Quaternion.identity;
		this.shotgunHitsThisTick = false;
		this.recentlyKnockedBack = 0f;
		this.onCamera = false;
		this.wasOnCamera = false;
		this.tempRun = false;
		this.hasOptionalQuest = false;
		this.noAngerOnHit = false;
		this.potentialQuestTypes.Clear();
		this.noMoreObjectActions = false;
		this.removingObjectRealLate = false;
		this.operatingAgent = null;
		this.operatingItem = null;
		this.operatingBarType = "";
		this.firstTicks = 0;
		this.justFinishedOperating = false;
		this.timeCountdownClock = -1;
		this.tickEndShakes = false;
		this.hasObjectAgentFire = false;
		this.hasWallFire = false;
		this.objectAgentFire = null;
		this.isQuestObject = false;
		this.isBigQuestObject = false;
		this.noBigQuestMarker = false;
		this.showBigQuestMarker = false;
		this.bigQuestMarkerAlwaysSeen = false;
		this.bigQuestMarkerMustBeDiscovered = false;
		this.hasSpecialInvDatabase = false;
		this.bigQuestType = "";
		this.serverSaysStopOperating = false;
		this.dontPlayMultAudio = false;
		if (this.objectMultPlayfield != null)
		{
			this.objectMultPlayfield.RevertAllVars();
		}
		this.exitingRange = false;
	}

	protected virtual void Awake()
	{
		this.didAwake = true;
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.objectMult = base.GetComponent<ObjectMult>();
		this.objectMultExtra = base.GetComponent<ObjectMultExtra>();
		this.objectMultExtraVars = base.GetComponent<ObjectMultExtraVars>();
		this.objectMultUnreliable = base.GetComponent<ObjectMultUnreliable>();
		this.objectMultReliableFragmented = base.GetComponent<ObjectMultReliableFragmented>();
		this.objectMultPlayfield = base.GetComponent<ObjectMultPlayfield>();
		this.objectMultAgent = base.GetComponent<ObjectMultAgent>();
		this.networkTransform = base.GetComponent<NetworkTransformReliable>();
		this.networkRigidbody = base.GetComponent<NetworkRigidbodyUnreliable2D>();
		this.networkTransformCustomRb = base.GetComponent<NetworkLerpRigidbodyCustom>();
		this.networkIdentity = base.GetComponent<NetworkIdentity>();
		this.oma = base.GetComponent<ObjectMultAgent>();
		this.ora = base.GetComponent<ObjectMultObject>();
		this.oia = base.GetComponent<ObjectMultItem>();
		this.ofa = base.GetComponent<ObjectMultFire>();
		this.osa = base.GetComponent<ObjectMultGas>();
		this.oha = base.GetComponent<ObjectMultHole>();
		this.oga = base.GetComponent<ObjectMultGeneric>();
		if (!this.gc.multiplayerMode)
		{
			if (this.networkTransform != null)
			{
				this.networkTransform.enabled = false;
			}
			if (this.networkTransformCustomRb != null)
			{
				this.networkTransformCustomRb.enabled = false;
			}
			if (this.networkRigidbody != null)
			{
				this.networkRigidbody.enabled = false;
			}
		}
		this.importantToClient = true;
		if (this.mainGUI == null)
		{
			this.mainGUI = this.gc.mainGUI;
		}
		if (this.worldSpaceGUI == null)
		{
			this.worldSpaceGUI = this.gc.worldSpaceGUI;
		}
		GameController gameController = this.gc;
		int uidcount = gameController.UIDCount;
		gameController.UIDCount = uidcount + 1;
		this.UID = uidcount;
		if (base.name != "DummyAgent" && !base.name.Contains("BackupAgent") && !this.gc.loadLevel.settingUpInitialStreamingObjects)
		{
			this.gc.playfieldObjectDic.Add(this.UID, this);
		}
		this.go = base.gameObject;
		this.tr = base.transform;
		this.rb = base.GetComponent<Rigidbody2D>();
		this.objectInfo = new ObjectInfo[4];
		this.visibleToMultPlayer = new bool[4];
		if (!this.gc.serverPlayer && this.gc.loadComplete)
		{
			this.gc.playerAgent.glowDirty = true;
		}
		this.playfieldObjectInteractions = new PlayfieldObjectInteractions();
		this.defaultColor = Color.white;
		try
		{
			this.sprTr = this.tr.GetChild(0).transform;
			this.spr = this.tr.GetChild(0).GetComponent<tk2dSprite>();
			this.objectSprite = this.tr.GetChild(0).GetComponent<ObjectSprite>();
		}
		catch
		{
		}
		try
		{
			if (base.CompareTag("ObjectReal") && base.transform.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>() != null && this.spr == null)
			{
				this.spr = base.transform.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
			}
			if (base.CompareTag("Agent"))
			{
				this.sprTr = this.tr.GetChild(0).transform.GetChild(0).transform;
				this.spr = this.tr.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
				this.objectSprite = this.tr.GetChild(0).transform.GetChild(0).GetComponent<ObjectSprite>();
			}
		}
		catch
		{
		}
		try
		{
			this.graphUpdateScene = base.GetComponent<GraphUpdateScene>();
		}
		catch
		{
		}
	}

	public virtual void RecycleAwake()
	{
		this.functional = true;
		if (!this.gc.serverPlayer && this.gc.loadComplete)
		{
			this.gc.playerAgent.glowDirty = true;
		}
	}

	public virtual void Interact(Agent agent)
	{
		this.interactingAgent = agent;
		this.hasInteracted = true;
		this.someoneInteracting = true;
		this.DetermineButtons();
		if (this.playfieldObjectReal != null)
		{
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this.playfieldObjectReal);
		}
		if (!this.gc.serverPlayer && this.playfieldObjectType == "Agent")
		{
			agent.interactionHelper.boxCollider2D.size = new Vector2(1.7f, 1.7f);
		}
		else
		{
			agent.interactionHelper.boxCollider2D.size = new Vector2(1.3f, 1.3f);
		}
		agent.interactionHelper.interactingLimbo = 0f;
		if (!this.gc.serverPlayer && this.gc.clientControlling)
		{
			agent.interactionHelper.clientInteracting = true;
		}
		if (agent.localPlayer && (agent.statusEffects.hasTrait("RollerSkates") || agent.statusEffects.hasTrait("RollerSkates2")) && !this.isItem)
		{
			agent.rb.velocity = Vector2.zero;
		}
		if (this.playfieldObjectAgent != null && this.gc.serverPlayer && (this.playfieldObjectAgent.movement.curPhysicsType == "Ice" || this.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates") || this.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates2")))
		{
			this.playfieldObjectAgent.rb.velocity = Vector2.zero;
		}
	}

	public virtual void InteractFar(Agent agent)
	{
		this.interactingAgent = agent;
		if (this.gc.multiplayerMode && !this.gc.serverPlayer)
		{
			agent.interactionHelper.clientInteracting = true;
			Debug.Log("CmdInteractFar");
			agent.objectMult.CmdInteractFar(this.objectNetID);
		}
		this.someoneInteracting = true;
		agent.interactionHelper.interactingFar = true;
		this.DetermineButtons();
		if (this.playfieldObjectReal != null)
		{
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this.playfieldObjectReal);
		}
		agent.interactionHelper.interactionObject = this.objectSprite.go;
		agent.worldSpaceGUI.ShowObjectNameDisplay();
		if (this.playfieldObjectType == "ObjectReal")
		{
			agent.worldSpaceGUI.objectNameDisplayText.text = base.GetComponent<ObjectReal>().objectRealRealName;
		}
		else if (this.playfieldObjectType == "Agent")
		{
			agent.worldSpaceGUI.objectNameDisplayText.text = base.GetComponent<Agent>().agentRealName;
		}
		agent.interactionHelper.interactingLimbo = 0f;
	}

	public virtual void InteractImmediate(Agent agent)
	{
	}

	public virtual void Damage(PlayfieldObject damagerObject)
	{
		this.Damage(damagerObject, false);
	}

	public virtual void Damage(PlayfieldObject damagerObject, bool fromClient)
	{
	}

	public int FindDamage(PlayfieldObject damagerObject)
	{
		return this.FindDamage(damagerObject, false, false, false);
	}

	public int FindDamageTestOnly(PlayfieldObject damagerObject)
	{
		return this.FindDamage(damagerObject, false, true, false);
	}

	public int FindDamage(PlayfieldObject damagerObject, bool generic)
	{
		return this.FindDamage(damagerObject, generic, false, false);
	}

	public int FindDamage(PlayfieldObject damagerObject, bool generic, bool fromClient)
	{
		return this.FindDamage(damagerObject, generic, false, fromClient);
	}

	public int FindDamageFromClient(PlayfieldObject damagerObject)
	{
		return this.FindDamage(damagerObject, false, false, true);
	}

	public int FindDamage(PlayfieldObject damagerObject, bool generic, bool testOnly, bool fromClient)
	{
		Agent agent = null;
		ObjectReal objectReal = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = true;
		if (this.isAgent && !generic)
		{
			agent = (Agent)this;
			flag = true;
		}
		else if (this.isObjectReal && !generic)
		{
			objectReal = (ObjectReal)this;
			flag3 = true;
		}
		Agent agent2 = null;
		float num = 0f;
		string text = "";
		bool flag5 = false;
		Item item = null;
		bool flag6 = true;
		bool flag7 = false;
		bool flag8 = false;
		bool flag9 = false;
		if (damagerObject.isAgent)
		{
			agent2 = damagerObject.GetComponent<Agent>();
			flag2 = true;
			if (agent2.statusEffects.hasStatusEffect("Giant"))
			{
				num = 30f;
			}
			else if (agent2.statusEffects.hasStatusEffect("ElectroTouch"))
			{
				num = 15f;
				if (flag)
				{
					if (agent.underWater || this.gc.tileInfo.GetTileData(agent.tr.position).spillWater)
					{
						if (agent.underWater)
						{
							num *= 3f;
						}
						else
						{
							num *= 1.5f;
						}
						if (agent2.localPlayer && agent2.isPlayer != 0)
						{
							this.gc.unlocks.DoUnlockEarly("ElectrocuteInWater", "Extra");
						}
					}
					else if (agent.underWater)
					{
						num *= 3f;
						if (agent2.localPlayer && agent2.isPlayer != 0)
						{
							this.gc.unlocks.DoUnlockEarly("ElectrocuteInWater", "Extra");
						}
					}
					if (!agent.dead && !testOnly)
					{
						agent.deathMethod = "ElectroTouch";
						agent.deathKiller = agent2.agentName;
					}
				}
			}
			else if (agent2.chargingForward)
			{
				if (flag)
				{
					if (!agent2.oma.superSpecialAbility && !agent2.statusEffects.hasTrait("ChargeMorePowerful"))
					{
						num = 10f;
					}
					else
					{
						num = 20f;
					}
					if (!agent.dead && !testOnly)
					{
						agent.deathMethod = "Charge";
						agent.deathKiller = agent2.agentName;
					}
				}
				else
				{
					num = 30f;
				}
			}
			else if (agent2 == agent && agent.Tripped())
			{
				num = 5f;
			}
			else
			{
				num = 30f;
			}
			if (flag && agent.shrunk && !agent2.shrunk)
			{
				num = 200f;
				if (!agent.dead && !testOnly)
				{
					agent.deathMethod = "Stomping";
					agent.deathKiller = agent2.agentName;
				}
			}
			text = "TouchDamage";
		}
		else if (damagerObject.isBullet)
		{
			Bullet component = damagerObject.GetComponent<Bullet>();
			agent2 = component.agent;
			if (component.agent != null)
			{
				flag2 = true;
				if (flag && component.agent.objectAgent && component.bulletType == bulletStatus.Fire && agent.knockedByObject != null && agent.bouncy && agent.knockedByObject.playfieldObjectType == "Agent" && agent.lastHitByAgent != null)
				{
					agent2 = agent.lastHitByAgent;
				}
			}
			num = (float)component.damage;
			text = "Bullet";
			if (component.bulletType == bulletStatus.Fire || component.bulletType == bulletStatus.Fireball)
			{
				text = "Fire";
			}
			if (component.bulletType == bulletStatus.Shotgun && (this.tickEndObject == null || this.tickEndObject.bulletType == bulletStatus.Shotgun))
			{
				flag5 = true;
			}
			if (component.bulletType == bulletStatus.GhostBlaster)
			{
				flag7 = true;
			}
			if (flag)
			{
				if (flag2)
				{
					if (!agent2.objectAgent)
					{
						float num2 = (float)agent2.accuracyStatMod;
						num2 += (float)component.moreAccuracy;
						num *= 0.6f + num2 / 5f;
						float x = agent2.agentSpriteTransform.localScale.x;
						if (x <= 0.65f || x >= 0.67f)
						{
							num *= x;
						}
						if (!agent.dead && !testOnly)
						{
							agent.deathMethodItem = component.cameFromWeapon;
							agent.deathMethodObject = component.cameFromWeapon;
							agent.deathMethod = component.cameFromWeapon;
							if (!agent2.objectAgent)
							{
								agent.deathKiller = agent2.agentName;
							}
						}
					}
					else if (!agent.dead && !testOnly)
					{
						agent.deathMethodItem = component.cameFromWeapon;
						agent.deathMethodObject = component.cameFromWeapon;
						agent.deathMethod = component.cameFromWeapon;
						agent.deathKiller = "Nature";
					}
				}
				else if (!agent.dead && !testOnly)
				{
					if (component.bulletType == bulletStatus.Water || component.bulletType == bulletStatus.Water2)
					{
						agent.deathMethodItem = component.cameFromWeapon;
						agent.deathMethodObject = component.cameFromWeapon;
						agent.deathMethod = component.cameFromWeapon;
						agent.deathKiller = "Nature";
					}
					else
					{
						agent.deathMethodItem = component.cameFromWeapon;
						agent.deathMethodObject = damagerObject.objectName;
						agent.deathMethod = damagerObject.objectName;
						agent.deathKiller = "Nature";
					}
				}
			}
		}
		else if (damagerObject.isMelee)
		{
			Melee melee = damagerObject.playfieldObjectMelee;
			agent2 = melee.agent;
			flag2 = true;
			InvItem invItem;
			if (melee.invItem.weaponCode != weaponType.WeaponMelee)
			{
				invItem = agent2.inventory.fist;
			}
			else
			{
				invItem = melee.invItem;
			}
			num = (float)invItem.meleeDamage;
			num *= 1f + (float)agent2.strengthStatMod / 3f;
			float x2 = agent2.agentSpriteTransform.localScale.x;
			num *= x2;
			text = "Melee";
			if (flag2 && flag)
			{
				if (!agent.dead && !testOnly)
				{
					agent.deathMethodItem = invItem.invItemName;
					agent.deathMethodObject = invItem.invItemName;
					agent.deathMethod = invItem.invItemName;
					agent.deathKiller = agent2.agentName;
				}
			}
			else if (flag && !agent.dead && !testOnly)
			{
				agent.deathMethodItem = invItem.invItemName;
				agent.deathMethodObject = invItem.invItemName;
				agent.deathMethod = invItem.invItemName;
				agent.deathKiller = "Nature";
			}
		}
		else if (damagerObject.isExplosion)
		{
			Explosion explosion = damagerObject.playfieldObjectExplosion;
			agent2 = explosion.agent;
			if (explosion.agent != null)
			{
				flag2 = true;
				if (flag)
				{
					if (explosion.realSource != null && explosion.realSource.isItem && (!agent.movement.HasLOSAgent360(explosion.agent) || Vector2.Distance(agent.curPosition, explosion.agent.curPosition) > explosion.agent.LOSRange / agent.hardToSeeFromDistance))
					{
						flag4 = false;
					}
					if (explosion.sourceObject != null && explosion.sourceObject.isBullet && explosion.sourceObject.playfieldObjectBullet.cameFromWeapon == "Fireworks" && (!agent.movement.HasLOSAgent360(explosion.agent) || Vector2.Distance(agent.curPosition, explosion.agent.curPosition) > explosion.agent.LOSRange / agent.hardToSeeFromDistance))
					{
						flag4 = false;
					}
				}
			}
			num = (float)explosion.damage;
			text = "Explosion";
			if (flag2 && flag)
			{
				if (!agent.dead && !testOnly)
				{
					agent.deathMethod = "Explosion";
					if (agent2 != agent && !agent2.objectAgent)
					{
						agent.deathKiller = agent2.agentName;
					}
					else
					{
						agent.deathKiller = "Self";
					}
				}
			}
			else if (flag && !agent.dead && !testOnly)
			{
				agent.deathMethod = "Explosion";
				agent.deathKiller = "Nature";
			}
		}
		else if (damagerObject.isFire)
		{
			Fire fire = damagerObject.playfieldObjectFire;
			agent2 = fire.agent;
			if (fire.agent != null)
			{
				flag2 = true;
				if (flag && (!agent.movement.HasLOSAgent360(fire.agent) || Vector2.Distance(agent.curPosition, fire.agent.curPosition) > fire.agent.LOSRange / agent.hardToSeeFromDistance))
				{
					flag4 = false;
				}
			}
			num = (float)fire.damage;
			text = "Fire";
			if (flag)
			{
				if (flag2)
				{
					if (!agent.dead && !testOnly)
					{
						agent.deathMethod = "Fire";
						if (!agent2.objectAgent)
						{
							agent.deathKiller = agent2.agentName;
						}
					}
				}
				else if (!agent.dead && !testOnly)
				{
					agent.deathMethod = "Fire";
					agent.deathKiller = "Nature";
				}
			}
		}
		else if (damagerObject.isObjectReal)
		{
			ObjectReal objectReal2 = damagerObject.playfieldObjectReal;
			num = (float)objectReal2.hazardDamage;
			text = "Hazard";
			if (flag && agent.knockedByObject != null && agent.bouncy && agent.knockedByObject.playfieldObjectType == "Agent" && agent.lastHitByAgent != null)
			{
				agent2 = agent.lastHitByAgent;
				flag2 = true;
			}
			if (flag2 && flag)
			{
				if (!agent.dead && !testOnly)
				{
					agent.deathMethodItem = objectReal2.objectName;
					agent.deathMethodObject = objectReal2.objectName;
					agent.deathMethod = objectReal2.objectName;
					if (!agent2.objectAgent)
					{
						agent.deathKiller = agent2.agentName;
					}
				}
			}
			else if (flag)
			{
				if (!agent.dead && !testOnly)
				{
					agent.deathMethodItem = objectReal2.objectName;
					agent.deathMethodObject = objectReal2.objectName;
					agent.deathMethod = objectReal2.objectName;
					agent.deathKiller = "Nature";
				}
			}
			else if (flag3)
			{
				num = 30f;
			}
		}
		else if (damagerObject.isItem)
		{
			item = damagerObject.playfieldObjectItem;
			if (item.invItem.otherDamage > 0 && item.otherDamageMode)
			{
				if (item.hitCauser != null)
				{
					agent2 = item.hitCauser;
					flag2 = true;
				}
				else if (item.owner != null)
				{
					agent2 = item.owner;
					flag2 = true;
					if (flag && (!agent.movement.HasLOSAgent360(item.owner) || Vector2.Distance(agent.curPosition, item.owner.curPosition) > item.owner.LOSRange / agent.hardToSeeFromDistance))
					{
						flag4 = false;
					}
				}
				num = (float)item.invItem.otherDamage;
			}
			else if (item.invItem.touchDamage > 0 && this.playfieldObjectType == "Agent")
			{
				if (item.hitCauser != null)
				{
					agent2 = item.hitCauser;
					flag2 = true;
				}
				else if (item.owner != null)
				{
					agent2 = item.owner;
					flag2 = true;
					if (flag && (!agent.movement.HasLOSAgent360(item.owner) || Vector2.Distance(agent.curPosition, item.owner.curPosition) > item.owner.LOSRange / agent.hardToSeeFromDistance))
					{
						flag4 = false;
					}
				}
				if (item.invItem.touchDamage > 0)
				{
					num = (float)item.invItem.touchDamage;
				}
				else if (item.invItem.otherDamage > 0)
				{
					num = (float)item.invItem.otherDamage;
				}
				if (item.thrower != null)
				{
					text = "Throw";
				}
			}
			else
			{
				if (item.thrower != null && item.invItem.throwDamage != 0)
				{
					agent2 = item.thrower;
					flag2 = true;
				}
				num = (float)item.invItem.throwDamage;
				if (flag2 && item.invItem.invItemName == "TossItem" && (agent2.oma.superSpecialAbility || agent2.statusEffects.hasTrait("GoodThrower")))
				{
					num *= 2f;
				}
				text = "Throw";
			}
			if (!flag2 && item.thrower != null && item.thrower.statusEffects.hasTrait("KillerThrower"))
			{
				agent2 = item.thrower;
				flag2 = true;
				text = "Throw";
			}
			if (flag2 && flag)
			{
				if (!agent.dead && !testOnly)
				{
					agent.deathMethodItem = item.invItem.invItemName;
					agent.deathMethodObject = item.invItem.invItemName;
					agent.deathMethod = item.invItem.invItemName;
					if (!agent2.objectAgent)
					{
						agent.deathKiller = agent2.agentName;
					}
				}
			}
			else if (flag && !agent.dead && !testOnly)
			{
				agent.deathMethodItem = item.invItem.invItemName;
				agent.deathMethodObject = item.invItem.invItemName;
				agent.deathMethod = item.invItem.invItemName;
				agent.deathKiller = "Nature";
			}
		}
		bool flag10 = false;
		if (flag2)
		{
			if (agent2.isPlayer != 0 && !agent2.localPlayer)
			{
				flag10 = true;
			}
			if (flag && agent.isPlayer != 0 && agent2.isPlayer != 0 && !this.gc.pvp)
			{
				flag6 = false;
			}
		}
		if (text == "Melee")
		{
			if (agent2.statusEffects.hasTrait("Strength"))
			{
				num *= 1.5f;
			}
			if (agent2.statusEffects.hasTrait("StrengthSmall"))
			{
				num *= 1.25f;
			}
			if (agent2.statusEffects.hasTrait("Weak"))
			{
				num *= 0.5f;
			}
			if (agent2.statusEffects.hasTrait("Withdrawal"))
			{
				num *= 0.75f;
			}
			if (agent2.melee.specialLunge)
			{
				if (agent2.agentName == "WerewolfB")
				{
					num *= 1.3f;
				}
				else
				{
					num *= 2f;
				}
			}
			if (agent2.inventory.equippedWeapon.invItemName == "Fist" || agent2.inventory.equippedWeapon.itemType == "WeaponProjectile")
			{
				if (agent2.statusEffects.hasTrait("StrongFists2"))
				{
					num *= 1.8f;
				}
				else if (agent2.statusEffects.hasTrait("StrongFists"))
				{
					num *= 1.4f;
				}
				if (agent2.statusEffects.hasTrait("CantAttack") && this.isAgent)
				{
					num = 0f;
					flag8 = true;
				}
				else if (agent2.statusEffects.hasTrait("AttacksOneDamage") && this.isAgent)
				{
					num = 1f;
					flag9 = true;
				}
			}
			if (!flag10 && flag6)
			{
				if (agent2.inventory.equippedArmor != null && !testOnly && (agent2.inventory.equippedArmor.armorDepletionType == "MeleeAttack" && flag) && !agent.dead && !agent.mechEmpty && !agent.butlerBot)
				{
					agent2.inventory.DepleteArmor("Normal", Mathf.Clamp((int)(num / 2f), 0, 12));
				}
				if (agent2.inventory.equippedArmorHead != null && !testOnly && (agent2.inventory.equippedArmorHead.armorDepletionType == "MeleeAttack" && flag) && !agent.dead && !agent.mechEmpty && !agent.butlerBot)
				{
					agent2.inventory.DepleteArmor("Head", Mathf.Clamp((int)(num / 2f), 0, 12));
				}
			}
			if (flag)
			{
				float num3 = num / agent2.agentSpriteTransform.localScale.x;
				if (!agent.dead && !testOnly && !flag10 && flag6 && !agent.butlerBot && !agent.mechEmpty)
				{
					agent2.inventory.DepleteMelee(Mathf.Clamp((int)num3, 0, 15), damagerObject.playfieldObjectMelee.invItem);
				}
				if ((agent2.statusEffects.hasTrait("SleepKiller") || agent2.statusEffects.hasTrait("Backstabber")) && agent.sleeping)
				{
					num = 200f;
					agent.agentHitboxScript.wholeBodyMode = 0;
					agent2.melee.successfullySleepKilled = true;
					if (agent2.statusEffects.hasTrait("Backstabber"))
					{
						agent.statusEffects.CreateBuffText("Backstab", agent.objectNetID);
					}
				}
				else if ((agent2.melee.mustDoBackstab && num != 200f && !agent.dead) || (agent2.statusEffects.hasTrait("Backstabber") && ((agent.mostRecentGoalCode != goalType.Battle && agent.mostRecentGoalCode != goalType.Flee) || agent.frozen) && !agent.movement.HasLOSObjectBehind(agent2) && !agent.sleeping && num != 200f && !agent.dead))
				{
					agent.agentHelperTr.localPosition = new Vector3(-0.64f, 0f, 0f);
					if (!this.gc.tileInfo.IsOverlapping(agent.agentHelperTr.position, "Wall"))
					{
						agent.agentHelperTr.localPosition = Vector3.zero;
						agent.statusEffects.CreateBuffText("Backstab", agent.objectNetID);
						if (agent2.statusEffects.hasStatusEffect("InvisibleLimited") || (agent2.statusEffects.hasStatusEffect("Invisible") && agent2.statusEffects.hasSpecialAbility("InvisibleLimitedItem")))
						{
							num *= 10f;
							agent2.melee.successfullyBackstabbed = true;
							this.gc.OwnCheck(agent2, agent.go, "Normal", 0);
						}
						else
						{
							num *= 2f;
						}
					}
				}
				else if (agent2.statusEffects.hasStatusEffect("InvisibleLimited"))
				{
					bool flag11 = false;
					if (flag && agent.dead)
					{
						flag11 = true;
					}
					if (!flag10 && !flag11 && !agent2.oma.superSpecialAbility && !agent2.statusEffects.hasTrait("FailedAttacksDontEndCamouflage"))
					{
						agent2.statusEffects.RemoveInvisibleLimited();
					}
				}
			}
		}
		else if (text == "Bullet")
		{
			if (flag && !flag7)
			{
				if (agent.statusEffects.hasTrait("ResistBullets"))
				{
					num /= 1.5f;
				}
				if (agent.statusEffects.hasTrait("ResistBulletsSmall"))
				{
					num /= 1.2f;
				}
				if (agent.statusEffects.hasTrait("ResistBulletsTrait2"))
				{
					num /= 2f;
				}
				else if (agent.statusEffects.hasTrait("ResistBulletsTrait"))
				{
					num /= 1.5f;
				}
			}
		}
		else if (text == "Fire")
		{
			if (flag)
			{
				if (agent.statusEffects.hasTrait("ResistFire"))
				{
					num /= 1.5f;
				}
				if ((agent.oma.superSpecialAbility && agent.agentName == "Firefighter") || agent.statusEffects.hasTrait("FireproofSkin2"))
				{
					num = 0f;
					flag8 = true;
				}
				else if (agent.statusEffects.hasTrait("FireproofSkin"))
				{
					num /= 1.5f;
				}
			}
		}
		else if (text == "Throw")
		{
			if (flag2)
			{
				if (agent2.statusEffects.hasTrait("GoodThrower"))
				{
					num *= 2f;
				}
				if (flag && agent2.statusEffects.hasTrait("KillerThrower") && item.throwerReal == item.thrower)
				{
					if (agent != item.thrower)
					{
						if (agent.health >= 100f)
						{
							num = 100f;
						}
						else
						{
							num = 200f;
						}
					}
					else
					{
						num = 20f;
					}
				}
			}
		}
		else if (!(text == "Explosion"))
		{
			text == "Hazard";
		}
		if (flag2 && flag && !testOnly)
		{
			if (agent2.statusEffects.hasTrait("BloodyMess"))
			{
				agent.bloodyMessed = true;
			}
			if ((agent2.invisible && !agent2.oma.hidden) || agent2.ghost)
			{
				agent2.gc.spawnerMain.SpawnDanger(agent2, "Targeted", "Spooked", agent);
				relStatus relCode = agent2.relationships.GetRelCode(agent);
				if (relCode != relStatus.Aligned && relCode != relStatus.Loyal)
				{
					List<Agent> agentList = this.gc.agentList;
					for (int i = 0; i < agentList.Count; i++)
					{
						Agent agent3 = agentList[i];
						if (agent3.employer == agent2)
						{
							relStatus relCode2 = agent3.relationships.GetRelCode(agent);
							if (relCode2 != relStatus.Aligned && relCode2 != relStatus.Loyal)
							{
								agent3.relationships.SetRelHate(agent, 5);
							}
							else if (relCode2 == relStatus.Aligned && agent3.relationships.GetRelCode(agent2) == relStatus.Loyal)
							{
								agent3.relationships.SetRelHate(agent2, 5);
								agent2.agentInteractions.LetGo(agent3, agent2);
							}
						}
					}
				}
			}
		}
		if (flag)
		{
			if (agent.statusEffects.hasTrait("NumbToPain"))
			{
				num /= 3f;
			}
			if (agent.statusEffects.hasTrait("ResistDamageSmall"))
			{
				num /= 1.25f;
			}
			if (agent.statusEffects.hasTrait("ResistDamageMed"))
			{
				num /= 1.5f;
			}
			if (agent.statusEffects.hasTrait("ResistDamageLarge"))
			{
				num /= 2f;
			}
			if (agent.statusEffects.hasTrait("Giant"))
			{
				num /= 3f;
			}
			if (agent.statusEffects.hasTrait("Shrunk"))
			{
				num *= 3f;
			}
			if (agent.statusEffects.hasTrait("Diminutive"))
			{
				num *= 1.5f;
			}
			if (agent.frozen)
			{
				num *= 2f;
			}
			if (agent.statusEffects.hasSpecialAbility("ProtectiveShell") && agent.objectMult.chargingSpecialLunge)
			{
				num /= 8f;
			}
			if (agent.hasEmployer && agent.employer.statusEffects.hasSpecialAbility("ProtectiveShell") && agent.employer.objectMult.chargingSpecialLunge)
			{
				num /= 8f;
			}
			if (agent.oma.mindControlled && agent.mindControlAgent != null && (agent.mindControlAgent.statusEffects.hasTrait("MindControlledResistDamage") || (agent.mindControlAgent.oma.superSpecialAbility && agent.mindControlAgent.agentName == "Alien")))
			{
				num /= 1.5f;
			}
			if (flag2 && flag6 && !agent2.dead)
			{
				if (agent2.statusEffects.hasTrait("MoreDamageWhenHealthLow") && agent2.agentID != agent.agentID)
				{
					int num4 = (int)(agent2.healthMax / 4f);
					if (agent2.health <= (float)num4)
					{
						float num5 = agent2.health / (float)num4;
						num5 = (1f - num5) * num * 1.5f;
						num += num5;
					}
				}
				else if (agent2.statusEffects.hasTrait("MoreDamageWhenHealthLow2") && agent2.agentID != agent.agentID)
				{
					int num6 = (int)(agent2.healthMax / 2f);
					if (agent2.health <= (float)num6)
					{
						float num7 = agent2.health / (float)num6;
						num7 = (1f - num7) * num * 1.5f;
						num += num7;
					}
				}
				if (!testOnly && agent2.agentID != agent.agentID)
				{
					int num8 = agent2.critChance;
					num8 = agent2.DetermineLuck(num8, "CritChance", true);
					if (Random.Range(0, 100) <= num8 - 1 && (!(this.gc.levelType == "Tutorial") || !(text == "Explosion")))
					{
						num *= 2f;
						agent.critted = true;
					}
					if (agent2.statusEffects.hasTrait("ChanceToSlowEnemies2"))
					{
						int num9 = agent2.DetermineLuck(20, "ChanceToSlowEnemies", true);
						if (this.gc.percentChance(num9))
						{
							agent.statusEffects.AddStatusEffect("Slow");
						}
					}
					else if (agent2.statusEffects.hasTrait("ChanceToSlowEnemies"))
					{
						int num10 = agent2.DetermineLuck(8, "ChanceToSlowEnemies", true);
						if (this.gc.percentChance(num10))
						{
							agent.statusEffects.AddStatusEffect("Slow");
						}
					}
				}
				if (agent2.statusEffects.hasTrait("MoreFollowersCauseMoreDamage") || agent2.statusEffects.hasTrait("MoreFollowersCauseMoreDamage2"))
				{
					float num11 = 1.2f;
					if (agent2.statusEffects.hasTrait("MoreFollowersCauseMoreDamage2"))
					{
						num11 = 1.4f;
					}
					float num12 = num;
					int num13 = 0;
					for (int j = 0; j < this.gc.agentList.Count; j++)
					{
						Agent agent4 = this.gc.agentList[j];
						if (agent4.hasEmployer && agent4.employer == agent2 && Vector2.Distance(agent4.tr.position, agent.tr.position) < 10.24f)
						{
							num += num12 * num11 - num12;
							num13++;
							if (num13 >= 3 && !this.gc.challenges.Contains("NoLimits"))
							{
								break;
							}
						}
					}
				}
				if (agent2.oma.mindControlled && agent2.mindControlAgent != null && (agent2.mindControlAgent.statusEffects.hasTrait("MindControlledDamageMore") || (agent2.mindControlAgent.oma.superSpecialAbility && agent2.mindControlAgent.agentName == "Alien")))
				{
					num *= 1.5f;
				}
			}
			int num14 = 0;
			if (agent.inventory.equippedArmor != null && !testOnly && flag6)
			{
				InvItem equippedArmor = agent.inventory.equippedArmor;
				if (equippedArmor.armorDepletionType == "Everything")
				{
					num14++;
				}
				else if (equippedArmor.armorDepletionType == "Bullet" && text == "Bullet")
				{
					num14++;
				}
				else if (equippedArmor.armorDepletionType == "Fire" && text == "Fire")
				{
					num14++;
				}
				else if (equippedArmor.armorDepletionType == "FireAndEverything")
				{
					num14++;
				}
			}
			if (agent.inventory.equippedArmorHead != null && !testOnly && flag6)
			{
				InvItem equippedArmorHead = agent.inventory.equippedArmorHead;
				if (equippedArmorHead.armorDepletionType == "Everything")
				{
					num14++;
				}
				else if (equippedArmorHead.armorDepletionType == "Bullet" && text == "Bullet")
				{
					num14++;
				}
				else if (equippedArmorHead.armorDepletionType == "Fire" && text == "Fire")
				{
					num14++;
				}
				else if (equippedArmorHead.armorDepletionType == "FireAndEverything")
				{
					num14++;
				}
			}
			if (agent.inventory.equippedArmor != null && !testOnly && flag6)
			{
				InvItem equippedArmor2 = agent.inventory.equippedArmor;
				if (equippedArmor2.armorDepletionType == "Everything")
				{
					agent.inventory.DepleteArmor("Normal", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
				else if (equippedArmor2.armorDepletionType == "Bullet" && text == "Bullet")
				{
					agent.inventory.DepleteArmor("Normal", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
				else if (equippedArmor2.armorDepletionType == "Fire" && text == "Fire")
				{
					agent.inventory.DepleteArmor("Normal", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
				else if (equippedArmor2.armorDepletionType == "FireAndEverything")
				{
					agent.inventory.DepleteArmor("Normal", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
			}
			if (agent.inventory.equippedArmorHead != null && !testOnly && flag6)
			{
				InvItem equippedArmorHead2 = agent.inventory.equippedArmorHead;
				if (equippedArmorHead2.armorDepletionType == "Everything")
				{
					agent.inventory.DepleteArmor("Head", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
				else if (equippedArmorHead2.armorDepletionType == "Bullet" && text == "Bullet")
				{
					agent.inventory.DepleteArmor("Head", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
				else if (equippedArmorHead2.armorDepletionType == "Fire" && text == "Fire")
				{
					agent.inventory.DepleteArmor("Head", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
				else if (equippedArmorHead2.armorDepletionType == "FireAndEverything")
				{
					agent.inventory.DepleteArmor("Head", Mathf.Clamp((int)(num * 2f), 0, 12) / num14);
				}
			}
			if (agent.statusEffects.hasTrait("MoreFollowersLessDamageToPlayer") || agent.statusEffects.hasTrait("MoreFollowersLessDamageToPlayer2"))
			{
				int num15 = 0;
				float num16 = 1.2f;
				if (agent.statusEffects.hasTrait("MoreFollowersLessDamageToPlayer2"))
				{
					num16 = 1.4f;
				}
				for (int k = 0; k < this.gc.agentList.Count; k++)
				{
					Agent agent5 = this.gc.agentList[k];
					if (agent5.hasEmployer && agent5.employer == agent && Vector2.Distance(agent5.tr.position, agent.tr.position) < 10.24f)
					{
						num /= num16;
						num15++;
						if (num15 >= 3 && !this.gc.challenges.Contains("NoLimits"))
						{
							break;
						}
					}
				}
			}
			if (!testOnly && flag4)
			{
				agent.attackCooldown = 2f;
			}
		}
		if (flag3 && flag2 && (this.objectName == "Bars" || this.objectName == "BarbedWire"))
		{
			if (agent2.statusEffects.hasTrait("MeleeDestroysWalls2"))
			{
				num = 99f;
			}
			else if (agent2.statusEffects.hasTrait("MeleeDestroysWalls") && this.objectName == "BarbedWire")
			{
				num = 99f;
			}
		}
		if (num > 200f)
		{
			num = 200f;
		}
		int num17 = Mathf.Clamp((int)num, 1, 1000);
		if ((damagerObject.isItem && text == "Throw" && num == 0f) || flag8)
		{
			num17 = 0;
		}
		else if (flag9)
		{
			num17 = 1;
		}
		if (flag2 && flag && !testOnly)
		{
			if ((float)num17 < agent.health)
			{
				Relationship relationship = agent.relationships.GetRelationship(agent2);
				relStatus relStatus = relStatus.Neutral;
				bool flag12 = false;
				if (relationship != null)
				{
					relStatus = relationship.relTypeCode;
					flag12 = relationship.sawBecomeHidden;
				}
				if ((!agent2.invisible || flag12) && flag4)
				{
					if ((agent2.isPlayer <= 0 || agent2.localPlayer || damagerObject.isItem || damagerObject.isExplosion || agent2.statusEffects.hasTrait("CantAttack")) && (!damagerObject.isExplosion || !damagerObject.noAngerOnHit) && !agent.mechEmpty)
					{
						agent.justHitByAgent3 = true;
						agent.relationships.AddRelHate(agent2, Mathf.Clamp(num17, 5, 200));
						agent.justHitByAgent3 = false;
					}
					agent.relationships.PotentialAlignmentCheck(relStatus);
				}
			}
			if (flag4)
			{
				agent.SetJustHitByAgent(agent2);
			}
			agent.justHitByAgent2 = agent2;
			agent.lastHitByAgent = agent2;
			if (!agent2.killerRobot && !agent.killerRobot)
			{
				relStatus relCode3 = agent2.relationships.GetRelCode(agent);
				if (damagerObject.isExplosion)
				{
					Explosion explosion2 = (Explosion)damagerObject;
					if (explosion2.explosionType == "Huge" || explosion2.explosionType == "Ridiculous")
					{
						this.gc.EnforcerAlertAttack(agent2, agent, 10.8f, explosion2.tr.position);
						if (agent2.ownerID != 0 && relCode3 == relStatus.Hostile)
						{
							this.gc.EnforcerAlertAttack(agent, agent2, 10.8f, explosion2.tr.position);
						}
					}
					else
					{
						this.gc.EnforcerAlertAttack(agent2, agent, 10.8f, explosion2.tr.position);
						if (agent2.ownerID != 0 && relCode3 == relStatus.Hostile)
						{
							this.gc.EnforcerAlertAttack(agent, agent2, 10.8f, explosion2.tr.position);
						}
					}
				}
				else
				{
					this.gc.EnforcerAlertAttack(agent2, agent, 7.4f);
					if (agent2.ownerID != 0 && relCode3 == relStatus.Hostile)
					{
						this.gc.EnforcerAlertAttack(agent, agent2, 7.4f);
					}
				}
			}
			agent.damagedAmount = num17;
			if (agent.agentName == "Slave")
			{
				base.StartCoroutine(agent.agentInteractions.OwnCheckSlaveOwners(agent, agent2));
			}
			if (agent.isPlayer == 0 && !agent.hasEmployer && !agent.zombified && !agent.noEnforcerAlert)
			{
				agent2.oma.hasAttacked = true;
			}
		}
		if (flag3)
		{
			if (flag2)
			{
				if (!testOnly)
				{
					objectReal.lastHitByAgent = agent2;
					objectReal.damagedAmount = num17;
					if (objectReal.useForQuest != null || objectReal.destroyForQuest != null)
					{
						this.gc.OwnCheck(agent2, objectReal.gameObject, "Normal", 0);
					}
				}
				if (!agent2.objectAgent && agent2.agentSpriteTransform.localScale.x > 1f)
				{
					num17 = 99;
				}
			}
			else if (!testOnly)
			{
				objectReal.lastHitByAgent = null;
				objectReal.damagedAmount = num17;
			}
		}
		if (!flag5 || flag3 || fromClient)
		{
			return num17;
		}
		this.tickEndDamage += num17;
		this.tickEndObject = damagerObject;
		this.tickEndRotation = damagerObject.tr.rotation;
		if (fromClient)
		{
			this.tickEndDamageFromClient = true;
		}
		else
		{
			this.tickEndDamageFromClient = false;
		}
		if (this.tickEndObject.isBullet)
		{
			this.tickEndBullet = (Bullet)this.tickEndObject;
		}
		return 9999;
	}

	public virtual void DetermineButtons()
	{
		this.buttons.Clear();
		this.buttonsExtra.Clear();
		this.buttonPrices.Clear();
	}

	public void RefreshButtons()
	{
		this.interactingAgent.worldSpaceGUI.RefreshObjectButtons(this);
	}

	public virtual void PressedButton(string buttonText)
	{
		this.PressedButton(buttonText, 0);
	}

	public virtual void PressedButton(string buttonText, int buttonPrice)
	{
		if (this.interactingAgent != null && (this.interactingAgent.controllerType != "Keyboard" || (this.interactingAgent.controllerType == "Keyboard" && this.gc.playerControl.keyCheck(buttonType.Interact, this.interactingAgent))) && this.interactingAgent.localPlayer)
		{
			this.interactingAgent.mainGUI.invInterface.justPressedInteract = true;
		}
	}

	public virtual void EnteredButton(string buttonText)
	{
	}

	public virtual bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		return false;
	}

	public virtual bool playerHasUsableItem(InvItem myItem)
	{
		return false;
	}

	public void ShowChest()
	{
		this.interactingAgent.worldSpaceGUI.ShowChest(this.go, this.objectInvDatabase, this.interactingAgent);
	}

	public void HideChest()
	{
		if (this.interactingAgent != null)
		{
			if (this.interactingAgent.localPlayer && this.interactingAgent.worldSpaceGUI.openedChest)
			{
				if (this.exitingRange)
				{
					this.interactingAgent.mainGUI.HideInventory();
				}
				else
				{
					this.interactingAgent.worldSpaceGUI.HideChest(this.interactingAgent);
				}
			}
			if (this.objectInvDatabase != null && this.chestReal && this.objectInvDatabase.isEmpty() && this.hasInteracted)
			{
				this.MakeChestNonInteractable();
			}
		}
	}

	public void MakeChestNonInteractable()
	{
		ObjectReal component = base.GetComponent<ObjectReal>();
		component.noLight = true;
		this.noHighlighting = true;
		component.objectRealRealName = this.gc.nameDB.GetName(this.objectName, "Object") + " " + this.gc.nameDB.GetName("Empty", "Object");
		component.objectRealRealName2 = this.gc.nameDB.GetName(this.objectName, "Object") + "\n" + this.gc.nameDB.GetName("Empty", "Object");
		if (this.lightReal != null)
		{
			this.lightReal.gameObject.SetActive(false);
			this.gc.spawnerMain.SetLighting(this);
		}
		if (this.nonQuestObjectMarker != null && (!this.isBigQuestObject || !component.breakForAthleteQuest))
		{
			if (this.gc.streamingWorld)
			{
				this.nonQuestObjectMarker.DestroyStreaming(false);
			}
			else
			{
				Object.Destroy(this.nonQuestObjectMarker);
			}
		}
		if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.RpcMakeChestNonInteractable(this.objectNetID);
		}
	}

	public void ShowNPCChest()
	{
		this.ShowNPCChest(this.specialInvDatabase, true);
	}

	public void ShowNPCChest(InvDatabase myDatabase, bool isSpecialDatabase)
	{
		this.interactingAgent.worldSpaceGUI.ShowNPCChest(this.go, myDatabase, this.interactingAgent, isSpecialDatabase);
		this.HideObjectButtons();
	}

	public void HideNPCChest()
	{
		if (this.interactingAgent != null && this.interactingAgent.localPlayer && this.interactingAgent.worldSpaceGUI.openedNPCChest)
		{
			if (this.exitingRange)
			{
				this.interactingAgent.mainGUI.HideInventory();
				return;
			}
			this.interactingAgent.worldSpaceGUI.HideNPCChest(this.interactingAgent);
		}
	}

	public void ShowUseOn(string useOnType)
	{
		this.interactingAgent.mainGUI.ShowUseOnInventory(this.go, this.interactingAgent, useOnType);
		this.HideObjectButtons();
	}

	public void HideUseOn()
	{
		if (this.interactingAgent != null && this.interactingAgent.worldSpaceGUI.openedUseOn && this.interactingAgent.localPlayer)
		{
			this.interactingAgent.mainGUI.HideInventory();
		}
	}

	public void ShowObjectButtons()
	{
		this.interactingAgent.worldSpaceGUI.ShowObjectButtons(this.go, this.buttons, this.buttonsExtra, this.buttonPrices);
	}

	public void HideObjectButtons()
	{
		if (this.interactingAgent != null && this.interactingAgent.localPlayer && this.interactingAgent.worldSpaceGUI.openedObjectButtons)
		{
			this.interactingAgent.worldSpaceGUI.HideObjectButtons();
		}
	}

	public void ShowBigImage(string textName, string imageName, string special)
	{
		this.interactingAgent.mainGUI.ShowBigImage(textName, imageName, special, this);
		this.interactingAgent.worldSpaceGUI.intObject = this.go;
	}

	public void HideBigImage()
	{
		if (this.interactingAgent != null && this.interactingAgent.localPlayer && this.interactingAgent.mainGUI.openedBigImage)
		{
			this.interactingAgent.mainGUI.HideBigImage();
		}
	}

	public void ShowScrollingMenu(string type)
	{
		this.interactingAgent.mainGUI.ShowScrollingMenu(type, this, this.interactingAgent);
		if (this.interactingAgent != null)
		{
			this.interactingAgent.worldSpaceGUI.HideObjectButtons();
		}
	}

	public void HideScrollingMenu()
	{
		if (this.interactingAgent != null && this.interactingAgent.localPlayer && this.interactingAgent.mainGUI.openedScrollingMenu)
		{
			this.interactingAgent.mainGUI.HideScrollingMenu();
		}
	}

	public bool TargetObject(PlayfieldObject otherObject, string combineType)
	{
		return this.playfieldObjectInteractions.TargetObject(this, this.interactingAgent, otherObject, combineType);
	}

	public void SetupSpecialInvDatabase()
	{
		bool flag = true;
		if (this.isAgent && (base.GetComponent<Agent>().isPlayer > 0 || base.GetComponent<Agent>().npcFromPreviousLevel > 0 || (this.gc.loadComplete && (this.gc.serverPlayer || base.GetComponent<Agent>().isPlayer != 0) && this.hasSpecialInvDatabase)))
		{
			flag = false;
		}
		if (flag)
		{
			this.hasSpecialInvDatabase = true;
			if (!(this.specialInvDatabase != null))
			{
				GameObject gameObject = Object.Instantiate<GameObject>(this.gc.spawnerMain.specialInvDatabasePrefab, this.tr);
				gameObject.transform.position = this.tr.position;
				this.specialInvDatabase = gameObject.GetComponent<InvDatabase>();
			}
		}
	}

	public void DestroyKeyItem(string myItemType)
	{
		this.DestroyKeyItem(myItemType, true);
	}

	public void DestroyKeyItem(string myItemType, bool sendToOthers)
	{
		if (this.gc.multiplayerMode && sendToOthers)
		{
			this.gc.playerAgent.objectMultPlayfield.DestroyKeyItem(this, myItemType);
		}
		bool flag = false;
		int i = 0;
		while (i < this.gc.itemList.Count)
		{
			if (this.gc.itemList[i].itemName == myItemType && (this.gc.levelType == "Tutorial" || this.gc.itemList[i].invItem.chunks.Contains(this.startingChunk) || (this.gc.itemList[i].invItem.sectors.Contains(this.startingSector) && this.startingSector != 0)))
			{
				Item item = this.gc.itemList[i];
				item.invItem.chunks.Remove(this.startingChunk);
				item.invItem.sectors.Remove(this.startingSector);
				string text = "";
				if (this.startingChunkReal != null)
				{
					text = this.startingChunkReal.description;
				}
				else
				{
					for (int j = 0; j < this.gc.loadLevel.levelChunks.Count; j++)
					{
						if (this.gc.loadLevel.levelChunks[j].chunkID == this.startingChunk)
						{
							text = this.gc.loadLevel.levelChunks[j].description;
							break;
						}
					}
				}
				item.invItem.contents.Remove(text);
				this.gc.mainGUI.invInterface.DirtySlots();
				item.invItem.invItemCount--;
				if (item.invItem.invItemCount == 0)
				{
					item.destroyedForReal = true;
					item.DestroyMe();
				}
				flag = true;
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.UseKeyOnDoor();
					break;
				}
				break;
			}
			else
			{
				i++;
			}
		}
		if (!flag)
		{
			for (int k = 0; k < this.gc.agentList.Count; k++)
			{
				InvItem invItem = this.gc.agentList[k].inventory.FindItem(myItemType);
				if (invItem != null && (invItem.chunks.Contains(this.startingChunk) || (invItem.sectors.Contains(this.startingSector) && this.startingSector != 0)))
				{
					invItem.chunks.Remove(this.startingChunk);
					invItem.sectors.Remove(this.startingSector);
					string text2 = "";
					if (this.startingChunkReal != null)
					{
						text2 = this.startingChunkReal.description;
					}
					else
					{
						for (int l = 0; l < this.gc.loadLevel.levelChunks.Count; l++)
						{
							if (this.gc.loadLevel.levelChunks[l].chunkID == this.startingChunk)
							{
								text2 = this.gc.loadLevel.levelChunks[l].description;
								break;
							}
						}
					}
					invItem.contents.Remove(text2);
					invItem.database.SubtractFromItemCount(invItem, 1);
					return;
				}
			}
		}
	}

	public void DestroySlaveHelmetRemote(int helmetItemCode)
	{
		this.DestroySlaveHelmetRemote(helmetItemCode, true);
	}

	public void DestroySlaveHelmetRemote(int helmetItemCode, bool sendToOthers)
	{
		if (this.gc.multiplayerMode && sendToOthers)
		{
			this.gc.playerAgent.objectMultPlayfield.DestroySlaveHelmetRemote(this, helmetItemCode);
		}
		bool flag = false;
		for (int i = 0; i < this.gc.itemList.Count; i++)
		{
			if (this.gc.itemList[i].itemName == "SlaveHelmetRemote" && this.gc.itemList[i].invItem.tiedToItemCode == helmetItemCode)
			{
				this.gc.itemList[i].DestroyMe();
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				InvItem invItem = this.gc.agentList[j].inventory.FindItem("SlaveHelmetRemote");
				if (invItem != null && invItem.tiedToItemCode == helmetItemCode && (!this.gc.agentList[j].statusEffects.hasSpecialAbility("Enslave") || this.gc.agentList[j].possessing))
				{
					invItem.database.SubtractFromItemCount(invItem, 1);
					return;
				}
			}
		}
	}

	public Vector3 FindDamageNoisePos(Vector3 originalPos)
	{
		Vector3 vector = originalPos;
		if (this.playfieldObjectType == "ObjectReal")
		{
			ObjectReal objectReal = (ObjectReal)this;
			if (objectReal.prisonObject != 0)
			{
				if (objectReal.objectName == "Window" || objectReal.objectName == "Door" || objectReal.objectWall)
				{
					if (objectReal.direction == "S")
					{
						vector = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y + 0.16f, objectReal.tr.position.z);
					}
					else if (objectReal.direction == "N")
					{
						vector = new Vector3(objectReal.tr.position.x, objectReal.tr.position.y - 0.16f, objectReal.tr.position.z);
					}
					else if (objectReal.direction == "E")
					{
						vector = new Vector3(objectReal.tr.position.x - 0.16f, objectReal.tr.position.y, objectReal.tr.position.z);
					}
					else if (objectReal.direction == "W")
					{
						vector = new Vector3(objectReal.tr.position.x + 0.16f, objectReal.tr.position.y, objectReal.tr.position.z);
					}
				}
				else
				{
					vector = new Vector3(5000f, 5000f, 5000f);
				}
			}
		}
		else if (this.playfieldObjectType == "Agent")
		{
			if (((Agent)this).prisoner > 0)
			{
				vector = new Vector3(5000f, 5000f, 5000f);
			}
		}
		else if (this.playfieldObjectType == "Item" && ((Item)this).prisonObject > 0)
		{
			vector = new Vector3(5000f, 5000f, 5000f);
		}
		return vector;
	}

	public virtual void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
	}

	public void DestroyLightReal()
	{
		if (this.lightReal != null)
		{
			this.lightReal.gameObject.SetActive(false);
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.playfieldObjectType == "ObjectReal")
		{
			this.objectMultObject.RpcDestroyLightReal();
		}
	}

	private IEnumerator RemoveObjectRealLate()
	{
		if (!this.removingObjectRealLate)
		{
			ObjectReal myObjectReal = (ObjectReal)this;
			this.removingObjectRealLate = true;
			this.gc.objectRealListAnimatedSprite.Add(myObjectReal);
			int extraTime = 0;
			if (this.objectName == "Generator" || this.objectName == "Generator2")
			{
				Debug.Log(this.objectName + " RemoveObjectLate 1");
			}
			this.objectSprite.flashingRepeatedly = false;
			if (myObjectReal.animator != null)
			{
				myObjectReal.animator.enabled = false;
			}
			while (this.objectSprite.flashTime > 0f && this.onCamera && extraTime < 10)
			{
				int num = extraTime;
				extraTime = num + 1;
				yield return null;
			}
			if (this.objectName == "Generator" || this.objectName == "Generator2")
			{
				Debug.Log(this.objectName + " RemoveObjectLate2 - " + myObjectReal.destroyed.ToString());
			}
			this.objectSprite.flashTime = 0f;
			this.objectSprite.mustRefreshColor = true;
			this.objectSprite.SetRenderer("Off");
			this.objectSprite.RefreshRenderer();
			myObjectReal.onCamera = false;
			this.gc.playfieldObjectDic.Remove(myObjectReal.UID);
			this.gc.objectRealList.Remove(myObjectReal);
			this.gc.objectRealListActive.Remove(myObjectReal);
			this.gc.objectRealListAnimator.Remove(myObjectReal);
			this.gc.objectRealListAnimatedSprite.Remove(myObjectReal);
			this.gc.objectRealListUpdate.Remove(myObjectReal);
			this.gc.quests.RemoveObjectFromQuestLists(myObjectReal);
			if (this.playfieldObjectReal.extraSprites.Count > 0)
			{
				for (int i = 0; i < this.playfieldObjectReal.extraSprites.Count; i++)
				{
					if (this.playfieldObjectReal.extraSprites[i] != this.playfieldObjectReal.objectSprite)
					{
						this.gc.extraObjectSprites.Remove(this.playfieldObjectReal.extraSprites[i]);
					}
				}
			}
			yield return new WaitForSeconds(1f);
			this.removingObjectRealLate = false;
			if (this.objectName == "Generator" || this.objectName == "Generator2")
			{
				Debug.Log(this.objectName + " RemoveObjectLate3 - " + myObjectReal.destroyed.ToString());
			}
			myObjectReal.destroyed = true;
			myObjectReal = null;
		}
		yield break;
	}

	public virtual void DestroyMe(PlayfieldObject damagerObject)
	{
	}

	public virtual void DestroyMe()
	{
		if (!this.isBullet && this.isNoise)
		{
			this.DestroyNoise();
			return;
		}
		if (!this.isNoise && !this.isBullet)
		{
			if (this.danger != null && this.danger.dangerType != "Prison")
			{
				this.danger.DestroyLate();
			}
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				try
				{
					if (agent.isPlayer != 0 && agent.interactionHelper != null)
					{
						if (agent.interactionHelper.TriggerList.Contains(base.gameObject))
						{
							agent.interactionHelper.TriggerList.Remove(base.gameObject);
						}
						foreach (object obj in this.tr)
						{
							Transform transform = (Transform)obj;
							if (agent.interactionHelper.TriggerList.Contains(transform.gameObject))
							{
								agent.interactionHelper.TriggerList.Remove(transform.gameObject);
							}
						}
					}
				}
				catch
				{
				}
				try
				{
					if (this.isAgent)
					{
						Agent agent2 = this.playfieldObjectAgent;
						for (int j = 0; j < agent2.relationships.RelList.Count; j++)
						{
							Relationship relationship = agent2.relationships.RelList[j];
							try
							{
								if (relationship.agent.agentID == agent2.agentID)
								{
									agent2.relationships.RelList.Remove(relationship);
									break;
								}
							}
							catch
							{
								string text = "Error removing relationship: ";
								string text2 = ((this != null) ? this.ToString() : null);
								string text3 = " - ";
								Relationship relationship2 = relationship;
								Debug.LogError(text + text2 + text3 + ((relationship2 != null) ? relationship2.ToString() : null));
							}
						}
					}
				}
				catch
				{
					Debug.LogError("Error removing relationship: " + ((this != null) ? this.ToString() : null));
				}
			}
		}
		try
		{
			this.gc.playfieldObjectDic.Remove(this.UID);
		}
		catch
		{
			Debug.LogError("Error Removing PlayfieldObjectDic UID");
		}
		if (this.isObjectReal)
		{
			this.playfieldObjectReal.RemoveAgentInterests();
			base.StartCoroutine(this.RemoveObjectRealLate());
			try
			{
				if (this.spr.CurrentSprite.name == "Clear" && !this.playfieldObjectReal.questChest && !this.playfieldObjectReal.destroyableForQuest && !this.playfieldObjectReal.importantToClient)
				{
					this.gc.objectRealListWithDestroyed.Remove((ObjectReal)this);
				}
				goto IL_0449;
			}
			catch
			{
				Debug.LogError("Error removing from objectRealListWithDestroyed: " + ((this != null) ? this.ToString() : null));
				goto IL_0449;
			}
		}
		if (this.isAgent)
		{
			this.DestroyAgentExtras();
		}
		else if (this.isItem)
		{
			this.gc.playfieldObjectDic.Remove(this.UID);
			this.gc.itemDic.Remove(this.playfieldObjectItem.itemID);
			this.gc.itemList.Remove(this.playfieldObjectItem);
			this.gc.moneyList.Remove(this.playfieldObjectItem);
			this.gc.weaponList.Remove(this.playfieldObjectItem);
		}
		else if (this.isWreckage)
		{
			this.gc.wreckageList.Remove(this.playfieldObjectItem);
		}
		else if (this.isBullet)
		{
			this.gc.bulletDic.Remove(this.playfieldObjectBullet.bulletID);
			this.gc.bulletList.Remove(this.playfieldObjectBullet);
		}
		else if (this.isNoise)
		{
			this.gc.noiseDic.Remove(this.playfieldObjectNoise.noiseID);
			this.gc.noiseList.Remove(this.playfieldObjectNoise);
		}
		else if (this.isExplosion)
		{
			this.gc.explosionList.Remove(this.playfieldObjectExplosion);
		}
		else if (!this.isFire)
		{
			bool flag = this.isGas;
		}
		IL_0449:
		if (this.isAgent || this.isObjectReal)
		{
			try
			{
				this.gc.chestDic.Remove(this.playfieldObjectReal.chestID);
				this.gc.chestList.Remove(this.playfieldObjectReal);
			}
			catch
			{
			}
		}
		bool flag2 = true;
		if (this.mainGUI != null)
		{
			if (this.mainGUI.invInterface != null)
			{
				if (!(this.mainGUI.invInterface.cursorTextString != null))
				{
					flag2 = false;
				}
			}
			else
			{
				flag2 = false;
			}
		}
		else
		{
			flag2 = false;
		}
		try
		{
			if (flag2)
			{
				if (this.mainGUI.invInterface.cursorTextString.text == this.objectName)
				{
					this.mainGUI.invInterface.cursorTextString.text = "";
					this.mainGUI.invInterface.HideCursorText();
				}
				else if (this.isObjectReal)
				{
					if (this.mainGUI.invInterface.cursorTextString.text.Contains(this.playfieldObjectReal.objectRealRealName))
					{
						this.mainGUI.invInterface.cursorTextString.text = "";
						this.mainGUI.invInterface.HideCursorText();
					}
				}
				else if (this.isAgent)
				{
					if (this.mainGUI.invInterface.cursorTextString.text.Contains(this.playfieldObjectAgent.agentRealName))
					{
						this.mainGUI.invInterface.cursorTextString.text = "";
						this.mainGUI.invInterface.HideCursorText();
					}
				}
				else if (this.isItem && this.mainGUI.invInterface.cursorTextString.text.Contains(this.playfieldObjectItem.invItem.invItemRealName))
				{
					this.mainGUI.invInterface.cursorTextString.text = "";
					this.mainGUI.invInterface.HideCursorText();
				}
			}
		}
		catch
		{
			Debug.LogError("Destroy Item CanDoInterfaceStuff Error: " + ((this != null) ? this.ToString() : null));
		}
		this.timeCountdownClock = -1;
		if (this.isNoise)
		{
			this.go.Recycle();
			return;
		}
		if (this.isBullet)
		{
			Bullet bullet = this.playfieldObjectBullet;
			if (bullet.bulletType != bulletStatus.Normal && bullet.bulletType != bulletStatus.Shotgun && bullet.bulletType != bulletStatus.Revolver && bullet.bulletType != bulletStatus.Laser)
			{
				bool flag3 = bullet.particleEffectGetsDeattached;
			}
			this.rb.Sleep();
			this.go.Recycle();
			return;
		}
		if (this.isItem || this.isWreckage || this.isExplosion || this.isFire || this.isGas)
		{
			try
			{
				this.tr.Find("LightTemp(Clone)").gameObject.Recycle();
			}
			catch
			{
			}
			try
			{
				this.tr.Find("LightTemp2(Clone)").gameObject.Recycle();
			}
			catch
			{
			}
			try
			{
				if (!this.isFire && !this.isGas)
				{
					this.tr.GetComponentInChildren<ParticleEffect>().gameObject.Recycle();
				}
			}
			catch
			{
			}
			if (this.isItem)
			{
				this.objectSprite.SetHighlight("Off");
				this.objectSprite.flashingRepeatedly = false;
				this.objectSprite.dangerous = false;
				this.objectSprite.useWithItem[0] = false;
				this.objectSprite.useWithItem2[0] = false;
				this.objectSprite.useWithItemB[0] = false;
				this.objectSprite.useWithItem[1] = false;
				this.objectSprite.useWithItem2[1] = false;
				this.objectSprite.useWithItemB[1] = false;
				this.objectSprite.useWithItem[2] = false;
				this.objectSprite.useWithItem2[2] = false;
				this.objectSprite.useWithItemB[2] = false;
				this.objectSprite.useWithItem[3] = false;
				this.objectSprite.useWithItem2[3] = false;
				this.objectSprite.useWithItemB[3] = false;
				this.objectSprite.curShader[0] = "Off";
				this.objectSprite.curHighlight[0] = "Off";
				this.objectSprite.curShader[1] = "Off";
				this.objectSprite.curHighlight[1] = "Off";
				this.objectSprite.curShader[2] = "Off";
				this.objectSprite.curHighlight[2] = "Off";
				this.objectSprite.curShader[3] = "Off";
				this.objectSprite.curHighlight[3] = "Off";
				this.objectSprite.RefreshRenderer();
				this.gc.audioHandler.StopSoundsOnDeath(this);
				if (this.gc.multiplayerMode && this.gc.serverPlayer)
				{
					this.objectMultPlayfield.RpcDestroy(false);
				}
			}
			if (this.isItem || this.isWreckage || this.isExplosion)
			{
				this.rb.Sleep();
			}
			this.go.Recycle();
			return;
		}
		if (this.isObjectReal)
		{
			this.DestroyObjectExtras();
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				ObjectReal objectReal = this.playfieldObjectReal;
				if (this.objectMultPlayfield != null)
				{
					if (objectReal.objectBeingThrown)
					{
						this.objectMultPlayfield.RpcDestroyAtPosition(this.tr.position, objectReal.destroyingDisappear);
					}
					else
					{
						this.objectMultPlayfield.RpcDestroy(objectReal.destroyingDisappear);
					}
				}
				if (objectReal.nonQuestObjectMarker != null && !objectReal.nonQuestObjectMarker.controlledByServer)
				{
					this.gc.playerAgent.objectMult.RpcDestroyQuestMarker(this.objectNetID);
					return;
				}
			}
		}
		else if (this.isAgent)
		{
			Agent agent3 = this.playfieldObjectAgent;
			for (int k = 0; k < agent3.inventory.InvItemList.Count; k++)
			{
				InvItem invItem = agent3.inventory.InvItemList[k];
				if (invItem.questItem)
				{
					for (int l = 0; l < this.gc.quests.mainQuestList.Count; l++)
					{
						Quest quest = this.gc.quests.mainQuestList[l];
						if (invItem.invItemName == quest.questTargetName1)
						{
							this.gc.quests.SetQuestProgress(quest, "Failed", "FailLostItem");
							this.gc.quests.StartFailedCoroutine(quest);
						}
					}
				}
			}
			if (this.gc.agentPools)
			{
				this.gc.poolsScene.RemoveAgent(agent3, true);
				return;
			}
			Object.Destroy(this.go);
			return;
		}
		else
		{
			Object.Destroy(this.go);
		}
	}

	public void DestroyBullet()
	{
		Bullet bullet = this.playfieldObjectBullet;
		this.gc.playfieldObjectDic.Remove(this.UID);
		this.gc.bulletDic.Remove(bullet.bulletID);
		this.gc.bulletList.Remove(bullet);
		try
		{
			this.lightTemp.go.Recycle();
		}
		catch
		{
		}
		try
		{
			bullet.particles.gameObject.Recycle();
		}
		catch
		{
		}
		this.go.Recycle();
	}

	public void DestroyNoise()
	{
		Noise noise = this.playfieldObjectNoise;
		this.gc.playfieldObjectDic.Remove(this.UID);
		this.gc.noiseDic.Remove(noise.noiseID);
		this.gc.noiseList.Remove(noise);
		this.go.Recycle();
	}

	private void OnDestroy()
	{
		if (this.gc.loadLevel.restartingGame)
		{
			return;
		}
		if (this.isObjectReal)
		{
			ObjectReal objectReal = this.playfieldObjectReal;
			if (!(objectReal != null))
			{
				Debug.LogError("Error while removing objectReal, objectReal is null");
				return;
			}
			if (this.gc.objectPools && !objectReal.dontRecycleOrDestroy && !objectReal.mustDestroyNotRecycle)
			{
				try
				{
					ObjectRealPool objectRealPool = this.gc.poolsScene.objectRealPoolDic[objectReal.objectName];
					if (objectRealPool.objectRealList.Contains(objectReal))
					{
						objectRealPool.objectGoList.Remove(base.gameObject);
						objectRealPool.objectRealList.Remove(objectReal);
						if (objectRealPool.objectCount > 0)
						{
							objectRealPool.objectCount--;
						}
						if (objectRealPool.objectIterator > 0)
						{
							objectRealPool.objectIterator--;
						}
					}
				}
				catch
				{
				}
			}
			this.gc.playfieldObjectDic.Remove(objectReal.UID);
			this.gc.objectRealList.Remove(objectReal);
			this.gc.objectRealListActive.Remove(objectReal);
			this.gc.objectRealListAnimator.Remove(objectReal);
			this.gc.objectRealListAnimatedSprite.Remove(objectReal);
			this.gc.objectRealListUpdate.Remove(objectReal);
			this.gc.quests.RemoveObjectFromQuestLists(objectReal);
			this.gc.quests.bigQuestObjectList.Remove(objectReal);
			if (this.playfieldObjectReal.extraSprites.Count > 0)
			{
				for (int i = 0; i < this.playfieldObjectReal.extraSprites.Count; i++)
				{
					if (this.playfieldObjectReal.extraSprites[i] != this.playfieldObjectReal.objectSprite)
					{
						this.gc.extraObjectSprites.Remove(this.playfieldObjectReal.extraSprites[i]);
					}
				}
			}
			if (this.spr != null && this.spr.CurrentSprite.name == "Clear" && !objectReal.questChest && !objectReal.destroyableForQuest && !objectReal.importantToClient)
			{
				this.gc.objectRealListWithDestroyed.Remove(objectReal);
			}
			if (!objectReal.destroyed && !objectReal.destroying)
			{
				this.gc.audioHandler.StopObjectSounds(this);
			}
			QuestMarker componentInChildren = this.tr.GetComponentInChildren<QuestMarker>();
			if (componentInChildren != null && !this.gc.serverPlayer)
			{
				try
				{
					componentInChildren.transform.SetParent(this.gc.questMarkerNest.transform);
				}
				catch
				{
				}
			}
			if (objectReal.attachedParticleEffect != null)
			{
				objectReal.attachedParticleEffect.GetComponent<ParticleSystem>().emission.enabled = false;
				return;
			}
		}
		else if (this.isAgent)
		{
			Agent agent = this.playfieldObjectAgent;
			if (this.gc.agentPools && this.gc.poolsScene != null && this.gc.poolsScene.agentList != null && this.gc.poolsScene.agentList.Contains(agent))
			{
				this.gc.poolsScene.agentListGo.Remove(base.gameObject);
				this.gc.poolsScene.agentList.Remove(agent);
				if (this.gc.poolsScene.agentCount > 0)
				{
					this.gc.poolsScene.agentCount--;
				}
				if (this.gc.poolsScene.agentIterator > 0)
				{
					this.gc.poolsScene.agentIterator--;
				}
			}
			if (this.gc.multiplayerMode && (agent.isPlayer != 0 || !this.gc.serverPlayer))
			{
				if (agent != null)
				{
					if (this.gc.serverPlayer)
					{
						this.objectMultPlayfield.StopAllGiveClientControl();
					}
					if (this.gc.serverPlayer && agent.isPlayer != 0)
					{
						agent.statusEffects.StopInteractionsDead();
					}
					if (this.interactingAgent != null && this.interactingAgent == this.gc.playerAgent)
					{
						this.StopInteraction();
					}
					if (this.gc.serverPlayer && !agent.localPlayer)
					{
						int isPlayer = agent.isPlayer;
					}
					if (this.gc.serverPlayer && !agent.localPlayer && agent.playerUniqueID != "" && agent.playerUniqueID != null && !this.gc.loadLevel.switchingLevel && !this.gc.loadLevel.restartingGame)
					{
						if (agent.clientBeingKicked)
						{
							this.gc.playerAgent.objectMult.SendChatAnnouncement("KickedPlayer2", agent.playerUniqueID, agent.playerColor.ToString() ?? "");
						}
						else if (agent.clientBeingBanned)
						{
							this.gc.playerAgent.objectMult.SendChatAnnouncement("BannedPlayer2", agent.playerUniqueID, agent.playerColor.ToString() ?? "");
						}
						else
						{
							try
							{
								if ((this.gc.networkManagerB.verifiedList[agent.playerColor - 1] || agent.verifiedAgent) && !this.gc.levelTransitioning && !this.gc.levelJustTransitioned)
								{
									this.gc.playerAgent.objectMult.SendChatAnnouncement("LeftGame", agent.playerUniqueID, agent.playerColor.ToString() ?? "");
								}
							}
							catch
							{
							}
						}
					}
					if (agent.isPlayer != 0 && agent.statusEffects.hasTrait("Bodyguard") && this.gc.serverPlayer)
					{
						for (int j = 0; j < this.gc.agentList.Count; j++)
						{
							Agent agent2 = this.gc.agentList[j];
							if (agent2.oma.bodyGuarded && agent2.employer == agent)
							{
								agent2.DestroyMe();
							}
						}
					}
					if (agent.isPlayer != 0 && agent.hasBitingAgent)
					{
						Agent bitingAgent = agent.bitingAgent;
						if (bitingAgent.isPlayer > 0)
						{
							if (bitingAgent.localPlayer)
							{
								this.gc.playerControl.SetCantPressGameplayButtons("Bite", 0, bitingAgent.isPlayer - 1);
							}
							else
							{
								bitingAgent.objectMult.RpcCantPressGameplayButtons(false, "Bite");
							}
						}
						if (!bitingAgent.dead)
						{
							bitingAgent.statusEffects.AddStatusEffect("Dizzy");
						}
						bitingAgent.SetGettingBitByAgent(null);
					}
					if (agent.isPlayer != 0 && agent.hasArrestingAgent)
					{
						agent.arrestingAgent.SetGettingArrestedByAgent(null);
					}
					if (agent.isPlayer != 0)
					{
						this.gc.playerAgentList.Remove(agent);
						try
						{
							this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Remove(agent);
						}
						catch
						{
						}
					}
					try
					{
						if (agent.isPlayer != 1 && !agent.localPlayer)
						{
							this.gc.minimap.SetPlayerMarkerInactive(agent.playerColor);
							this.gc.minimapBig.SetPlayerMarkerInactive(agent.playerColor);
						}
					}
					catch
					{
						string[] array = new string[6];
						array[0] = "Agent OnDestroy minimap error: ";
						int num = 1;
						Agent agent3 = agent;
						array[num] = ((agent3 != null) ? agent3.ToString() : null);
						array[2] = " - ";
						int num2 = 3;
						Minimap minimap = this.gc.minimap;
						array[num2] = ((minimap != null) ? minimap.ToString() : null);
						array[4] = " - ";
						int num3 = 5;
						Minimap minimapBig = this.gc.minimapBig;
						array[num3] = ((minimapBig != null) ? minimapBig.ToString() : null);
						Debug.LogError(string.Concat(array));
					}
					this.DestroyAgentExtras();
					try
					{
						for (int k = 0; k < this.gc.agentList.Count; k++)
						{
							Agent agent4 = this.gc.agentList[k];
							if (agent4 != agent && agent4 != null)
							{
								for (int l = 0; l < agent4.relationships.RelList.Count; l++)
								{
									Relationship relationship = agent4.relationships.RelList[l];
									if (relationship.agent == agent)
									{
										agent4.relationships.RelList.Remove(relationship);
										agent4.relationships.hateList.Remove(agent);
										agent4.relationships.alignedList.Remove(agent);
										agent4.relationships.loyalList.Remove(agent);
										agent4.relationships.alignedLoyalList.Remove(agent);
										break;
									}
								}
							}
						}
					}
					catch
					{
						string text = "Agent OnDestroy relationship error: ";
						Agent agent5 = agent;
						Debug.LogError(text + ((agent5 != null) ? agent5.ToString() : null));
					}
					if (this.gc.serverPlayer)
					{
						goto IL_0A86;
					}
					try
					{
						this.gc.playfieldObjectDic.Remove(agent.UID);
						this.gc.agentDic.Remove(agent.agentID);
						this.gc.agentList.Remove(agent);
						this.gc.activeBrainAgentList.Remove(agent);
						this.gc.activeBrainAgentListIDs.Remove(agent.agentID);
						this.gc.agentFixedUpdateList.Remove(agent);
						this.gc.lastSawAgentList.Remove(agent);
						this.gc.deadAgentList.Remove(agent);
						try
						{
							this.gc.loadLevel.AIOffsetGroups[agent.myAIOffsetGroup].Remove(agent);
						}
						catch
						{
						}
						this.gc.audioHandler.StopObjectSounds(this);
						QuestMarker componentInChildren2 = this.tr.GetComponentInChildren<QuestMarker>();
						if (componentInChildren2 != null)
						{
							try
							{
								componentInChildren2.transform.SetParent(this.gc.questMarkerNest.transform);
							}
							catch
							{
							}
						}
						goto IL_0A86;
					}
					catch
					{
						string text2 = "Agent OnDestroy removal error: ";
						Agent agent6 = agent;
						Debug.LogError(text2 + ((agent6 != null) ? agent6.ToString() : null));
						goto IL_0A86;
					}
				}
				Debug.LogError("Error while removing agent, agent is null");
			}
			IL_0A86:
			if (this.gc.multiplayerMode && agent.isPlayer != 0 && this.gc.serverPlayer && !agent.localPlayer)
			{
				Debug.Log("Destroy Player: " + ((this != null) ? this.ToString() : null) + " - " + agent.isPlayer.ToString());
				agent.clientQuitting = true;
				for (int m = 0; m < this.gc.networkManagerB.agentListSolid.Count; m++)
				{
					if (this.gc.networkManagerB.agentListSolid[m] == agent)
					{
						Debug.Log("Destroy Player DisconnectReal: " + m.ToString());
						this.gc.networkManagerB.DisconnectReal(m);
						break;
					}
				}
			}
			if (agent.isPlayer == 0)
			{
				this.gc.playfieldObjectDic.Remove(agent.UID);
				this.gc.agentDic.Remove(agent.agentID);
				this.gc.agentList.Remove(agent);
				this.gc.activeBrainAgentList.Remove(agent);
				this.gc.activeBrainAgentListIDs.Remove(agent.agentID);
				this.gc.agentFixedUpdateList.Remove(agent);
				this.gc.lastSawAgentList.Remove(agent);
				this.gc.deadAgentList.Remove(agent);
				this.gc.quests.RemoveAgentFromQuestLists(agent);
				this.gc.quests.bigQuestObjectList.Remove(agent);
				return;
			}
		}
		else if (this.isItem)
		{
			Item item = this.playfieldObjectItem;
			if (item != null)
			{
				item.StopItemAudio();
				if (item.stateIndicator != null)
				{
					item.stateIndicator.StateIndicatorOff();
				}
				this.gc.playfieldObjectDic.Remove(this.UID);
				try
				{
					this.gc.itemDic.Remove(item.itemID);
				}
				catch
				{
					string text3 = "Error removing itemID: ";
					Item item2 = item;
					Debug.LogError(text3 + ((item2 != null) ? item2.ToString() : null));
				}
				this.gc.itemList.Remove(item);
				this.gc.moneyList.Remove(item);
				this.gc.weaponList.Remove(item);
				return;
			}
			Debug.LogError("Error while removing item, item is null");
			return;
		}
		else if (this.isWreckage && this.playfieldObjectItem != null)
		{
			this.gc.wreckageList.Remove(this.playfieldObjectItem);
		}
	}

	private IEnumerator Destroying()
	{
		yield return new WaitForSeconds(Time.deltaTime * 60f);
		if (this.isBullet || this.isExplosion || this.isFire || this.isGas || this.isNoise)
		{
			this.go.Recycle();
		}
		else
		{
			Object.Destroy(this.go);
		}
		yield break;
	}

	public void DestroyAgentExtras()
	{
		Agent agent = this.playfieldObjectAgent;
		if (agent.melee != null)
		{
			this.gc.playfieldObjectDic.Remove(agent.melee.UID);
		}
		this.gc.agentDic.Remove(agent.agentID);
		this.gc.agentDicWithBackups.Remove(agent.agentID);
		this.gc.agentList.Remove(agent);
		this.gc.agentListWithBackups.Remove(agent);
		this.gc.activeBrainAgentList.Remove(agent);
		this.gc.activeBrainAgentListIDs.Remove(agent.agentID);
		this.gc.agentFixedUpdateList.Remove(agent);
		this.gc.deadAgentList.Remove(agent);
		this.gc.lastSawAgentList.Remove(agent);
		this.gc.quests.RemoveAgentFromQuestLists(agent);
		this.gc.quests.bigQuestObjectList.Remove(agent);
		if (this.fire != null && !this.fire.destroying)
		{
			this.fire.agentDestroyed = true;
			this.fire.timeLeft = 0f;
			this.fire.DestroyMe();
		}
		agent.relationships.StopAgentsUnderMindControl();
		try
		{
			this.gc.loadLevel.AIOffsetGroups[agent.myAIOffsetGroup].Remove(agent);
		}
		catch
		{
		}
		try
		{
			if (this.danger != null)
			{
				this.danger.DestroyLate();
			}
		}
		catch
		{
			string text = "Destroy Danger Error: ";
			Agent agent2 = agent;
			Debug.LogError(text + ((agent2 != null) ? agent2.ToString() : null));
		}
		if (agent.dead)
		{
			if (agent.questObjectMarker != null)
			{
				try
				{
					agent.questObjectMarker.StartCoroutine(agent.questObjectMarker.DestroyLate());
				}
				catch
				{
				}
			}
			if (agent.nonQuestObjectMarker != null)
			{
				if (this.gc.streamingWorld)
				{
					agent.nonQuestObjectMarker.DestroyStreaming(false);
				}
				else
				{
					Object.Destroy(agent.nonQuestObjectMarker);
				}
			}
		}
		if (agent.talkText != null)
		{
			agent.talkText.DestroyMe();
		}
		if (agent.stateIndicator != null)
		{
			agent.stateIndicator.StateIndicatorOff();
		}
		if (agent.agentHealthBar != null)
		{
			agent.agentHealthBar.DestroyMe();
		}
		for (int i = 0; i < this.gc.statusTextList.Count; i++)
		{
			if (this.gc.statusTextList[i].playfieldObject == this)
			{
				this.gc.statusTextList[i].DestroyMe();
			}
		}
		for (int j = 0; j < this.gc.objectInfoList.Count; j++)
		{
			if (this.gc.objectInfoList[j].playfieldObject == this)
			{
				this.gc.objectInfoList[j].DestroyMe();
			}
		}
		if (this.lightReal != null)
		{
			this.lightReal.gameObject.SetActive(false);
		}
		if (agent.extraLight != null)
		{
			Object.Destroy(agent.extraLight);
		}
		if (agent.isPlayer != 0)
		{
			for (int k = 0; k < this.gc.objectRealList.Count; k++)
			{
				if (this.gc.objectRealList[k].interactingAgent == agent)
				{
					this.gc.objectRealList[k].interactingAgent = null;
					this.gc.objectRealList[k].someoneInteracting = false;
				}
			}
			for (int l = 0; l < this.gc.agentList.Count; l++)
			{
				if (this.gc.agentList[l].interactingAgent == agent)
				{
					this.gc.agentList[l].interactingAgent = null;
					this.gc.agentList[l].someoneInteracting = false;
				}
			}
		}
		if (!this.gc.levelTransitioning)
		{
			for (int m = 0; m < this.gc.agentList.Count; m++)
			{
				Agent agent3 = this.gc.agentList[m];
				if (agent3.hasOpponent && agent3.opponent.agentID == agent.agentID)
				{
					agent3.SetOpponent(null);
				}
			}
		}
		if (this.gc.serverPlayer && !agent.possessingAndDestroying)
		{
			if (this.gc.loadComplete && !this.gc.levelTransitioning)
			{
				for (int n = 0; n < agent.inventory.InvItemList.Count; n++)
				{
					InvItem invItem = agent.inventory.InvItemList[n];
					if (invItem.questItem || invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination")
					{
						agent.inventory.DropItem(invItem);
					}
				}
			}
			if (agent.hoistingObject != null)
			{
				agent.hoistingObject.tr.position = this.tr.position;
				agent.hoistingObject.DestroyMe(null);
			}
		}
		if (agent.hasProtector)
		{
			agent.protectingAgent.hasProtector = false;
		}
		if (agent.statusEffects.destroySoonCoroutine != null)
		{
			agent.statusEffects.StopCoroutine(agent.statusEffects.destroySoonCoroutine);
			agent.statusEffects.destroySoonCoroutine = null;
		}
	}

	public void DestroyObjectExtras()
	{
		ObjectReal component = base.GetComponent<ObjectReal>();
		if (this.objectName == "Generator" || this.objectName == "Generator2")
		{
			Debug.Log(this.objectName + " DestroyObjectExtras1 - " + component.destroyed.ToString());
		}
		try
		{
			if (this.spr.GetSpriteIdByName(this.objectName + "Broken") != 0 && this.objectName != "Window" && !component.noBrokenSprite && !this.gc.tileInfo.GetTileData(component.tr.position).water && !this.gc.tileInfo.GetTileData(component.tr.position).conveyorBelt && !component.destroyingDisappear)
			{
				this.spr.SetSprite(this.objectName + "Broken");
			}
			else
			{
				this.spr.SetSprite("Clear");
			}
		}
		catch
		{
			this.spr.SetSprite("Clear");
		}
		try
		{
			this.tr.Find("LightTemp(Clone)").gameObject.Recycle();
		}
		catch
		{
		}
		try
		{
			this.tr.Find("LightTemp2(Clone)").gameObject.Recycle();
		}
		catch
		{
		}
		try
		{
			this.tr.GetComponentInChildren<ParticleEffect>().gameObject.Recycle();
		}
		catch
		{
		}
		if (component.attachedParticleEffect != null)
		{
			try
			{
				component.attachedParticleEffect.GetComponent<ParticleSystem>().emission.enabled = false;
			}
			catch
			{
			}
		}
		component.noLight = true;
		if (this.lightReal != null)
		{
			this.lightReal.gameObject.SetActive(false);
		}
		if (this.lightTemp != null)
		{
			try
			{
				this.lightTemp.RecycleMe();
			}
			catch
			{
			}
		}
		if (this.lightRealSpecial != null)
		{
			this.lightRealSpecial.gameObject.SetActive(false);
		}
		if (component.lightSprite != null)
		{
			component.lightSprite.gameObject.SetActive(false);
		}
		if (component.talkText != null)
		{
			component.talkText.DestroyMe();
		}
		try
		{
			this.gc.spawnerMain.SetLighting(this);
			component.objectSprite.SetHighlight("Off");
			this.objectSprite.flashingRepeatedly = false;
			component.curTileData.solidObject = false;
			this.gc.tileInfo.DirtyWalls();
			this.objectSprite.dangerous = false;
		}
		catch
		{
			Debug.LogError("Error Destroying Object 1: " + ((this != null) ? this.ToString() : null));
		}
		try
		{
			this.objectSprite.useWithItem[0] = false;
			this.objectSprite.useWithItem2[0] = false;
			this.objectSprite.useWithItemB[0] = false;
			this.objectSprite.useWithItem[1] = false;
			this.objectSprite.useWithItem2[1] = false;
			this.objectSprite.useWithItemB[1] = false;
			this.objectSprite.useWithItem[2] = false;
			this.objectSprite.useWithItem2[2] = false;
			this.objectSprite.useWithItemB[2] = false;
			this.objectSprite.useWithItem[3] = false;
			this.objectSprite.useWithItem2[3] = false;
			this.objectSprite.useWithItemB[3] = false;
			this.objectSprite.curShader[0] = "Off";
			this.objectSprite.curHighlight[0] = "Off";
			this.objectSprite.curShader[1] = "Off";
			this.objectSprite.curHighlight[1] = "Off";
			this.objectSprite.curShader[2] = "Off";
			this.objectSprite.curHighlight[2] = "Off";
			this.objectSprite.curShader[3] = "Off";
			this.objectSprite.curHighlight[3] = "Off";
		}
		catch
		{
		}
		try
		{
			this.objectSprite.RefreshRenderer();
			base.StartCoroutine(this.RemoveObjectRealLate());
			if (this.spr.CurrentSprite.name == "Clear" && !component.questChest && !component.destroyableForQuest && !component.importantToClient)
			{
				this.gc.objectRealListWithDestroyed.Remove(component);
			}
			if (component.objectCollider != null)
			{
				component.objectCollider.enabled = false;
			}
			if (component.extraCollider != null)
			{
				component.extraCollider.enabled = false;
			}
			if (component.tr.Find("MovingObjectItemCollider") != null)
			{
				component.tr.Find("MovingObjectItemCollider").gameObject.SetActive(false);
			}
			try
			{
				if (this.objectSprite.hasObjectMouseBox)
				{
					this.objectSprite.objectMouseBox.gameObject.SetActive(false);
				}
			}
			catch
			{
				Debug.LogError("Error finding MouseBox for object: " + ((this != null) ? this.ToString() : null));
			}
			if (component.isDoor || component.isWindow)
			{
				component.objectMeshRenderer.enabled = false;
			}
			else
			{
				component.objectHitbox.enabled = false;
			}
			if (component.dangerHelper != null && component.dangerHelper.danger != null)
			{
				component.dangerHelper.danger.DestroyLate();
			}
			if ((this.destroyedByFire != null || this.burnt) && !component.fireProof)
			{
				this.spr.color = this.gc.burntColor;
				this.burnt = true;
			}
		}
		catch
		{
			Debug.LogError("Error Destroying Object 2: " + ((this != null) ? this.ToString() : null));
		}
		try
		{
			if (this.stateIndicator != null)
			{
				this.stateIndicator.StateIndicatorOff();
			}
			try
			{
				component.RemoveObjectAgent();
			}
			catch
			{
				string text = "Error Removing ObjectAgent: ";
				ObjectReal objectReal = component;
				string text2 = ((objectReal != null) ? objectReal.ToString() : null);
				string text3 = " - ";
				Agent objectAgent = component.objectAgent;
				Debug.LogError(text + text2 + text3 + ((objectAgent != null) ? objectAgent.ToString() : null));
			}
			if (this.questObjectMarker != null)
			{
				try
				{
					this.questObjectMarker.StartCoroutine(this.questObjectMarker.DestroyLate());
				}
				catch
				{
				}
			}
			if (this.nonQuestObjectMarker != null)
			{
				if (this.gc.streamingWorld)
				{
					this.nonQuestObjectMarker.DestroyStreaming(false);
				}
				else
				{
					Object.Destroy(this.nonQuestObjectMarker);
				}
			}
			if (this.homeBaseMarker != null)
			{
				if (this.gc.streamingWorld)
				{
					this.homeBaseMarker.DestroyStreaming(false);
				}
				else
				{
					Object.Destroy(this.homeBaseMarker);
				}
			}
			this.gc.audioHandler.StopSoundsOnDeath(this);
			if (component.animator != null)
			{
				component.animator.enabled = false;
			}
		}
		catch
		{
			Debug.LogError("Error Destroying Object 3");
		}
		try
		{
			if (this.fire != null && !this.fire.destroying)
			{
				this.fire.timeLeft = 0f;
				this.fire.DestroyMe();
			}
			if (component.objectShadow != null)
			{
				if (this.gc.streamingWorld)
				{
					this.gc.streamingWorldController.shadowIterator--;
					this.gc.streamingWorldController.shadowList.Remove(component.objectShadow);
					this.gc.streamingWorldController.shadowList.Insert(this.gc.streamingWorldController.shadowList.Count, component.objectShadow);
					component.objectShadow.gameObject.SetActive(false);
					component.objectShadow = null;
					if (component.objectShadowMaterial != null)
					{
						this.gc.streamingWorldController.shadowMaterialIterator--;
						this.gc.streamingWorldController.shadowMaterialList.Remove(component.objectShadowMaterial);
						this.gc.streamingWorldController.shadowMaterialList.Insert(this.gc.streamingWorldController.shadowMaterialList.Count, component.objectShadowMaterial);
						component.objectShadowMaterial = null;
					}
				}
				else
				{
					Object.Destroy(component.objectShadow.gameObject);
				}
			}
			if (component.objectShadowCustom != null)
			{
				if (this.gc.streamingWorld)
				{
					this.gc.streamingWorldController.shadowIterator--;
					this.gc.streamingWorldController.shadowList.Remove(component.objectShadowCustom);
					this.gc.streamingWorldController.shadowList.Insert(this.gc.streamingWorldController.shadowList.Count, component.objectShadowCustom);
					component.objectShadowCustom.gameObject.SetActive(false);
					component.objectShadowCustom = null;
					if (component.objectShadowCustomMaterial != null)
					{
						this.gc.streamingWorldController.shadowMaterialIterator--;
						this.gc.streamingWorldController.shadowMaterialList.Remove(component.objectShadowCustomMaterial);
						this.gc.streamingWorldController.shadowMaterialList.Insert(this.gc.streamingWorldController.shadowMaterialList.Count, component.objectShadowCustomMaterial);
						component.objectShadowCustomMaterial = null;
					}
				}
				else
				{
					Object.Destroy(component.objectShadowCustom.gameObject);
				}
			}
			if (component.pathingHelper != null)
			{
				component.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
				component.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			}
			else if (this.tr.Find("PathingHelper") != null)
			{
				component.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
				component.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
				component.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			}
		}
		catch
		{
			Debug.LogError("Error Destroying Object 4");
		}
		try
		{
			if (component.extraSprites.Count > 0)
			{
				for (int i = 0; i < component.extraSprites.Count; i++)
				{
					if (component.extraSprites[i] != component.objectSprite)
					{
						component.extraSprites[i].spr.SetSprite("Clear");
						component.extraSprites[i].SetHighlight("Off");
						component.extraSprites[i].flashingRepeatedly = false;
						component.extraSprites[i].dangerous = false;
						component.extraSprites[i].useWithItem[0] = false;
						component.extraSprites[i].useWithItem2[0] = false;
						component.extraSprites[i].useWithItemB[0] = false;
						component.extraSprites[i].useWithItem[1] = false;
						component.extraSprites[i].useWithItem2[1] = false;
						component.extraSprites[i].useWithItemB[1] = false;
						component.extraSprites[i].useWithItem[2] = false;
						component.extraSprites[i].useWithItem2[2] = false;
						component.extraSprites[i].useWithItemB[2] = false;
						component.extraSprites[i].useWithItem[3] = false;
						component.extraSprites[i].useWithItem2[3] = false;
						component.extraSprites[i].useWithItemB[3] = false;
						component.extraSprites[i].curShader[0] = "Off";
						component.extraSprites[i].curHighlight[0] = "Off";
						component.extraSprites[i].curShader[1] = "Off";
						component.extraSprites[i].curHighlight[1] = "Off";
						component.extraSprites[i].curShader[2] = "Off";
						component.extraSprites[i].curHighlight[2] = "Off";
						component.extraSprites[i].curShader[3] = "Off";
						component.extraSprites[i].curHighlight[3] = "Off";
						component.extraSprites[i].RefreshRenderer();
					}
				}
			}
		}
		catch
		{
		}
		if (this.objectName == "Generator" || this.objectName == "Generator2")
		{
			Debug.Log(this.objectName + " DestroyObjectExtras2 - " + component.destroyed.ToString());
		}
		component.destroyed = true;
		this.go.isStatic = true;
		if (component.simpleObject && !component.destroyedSimpleObject && this.gc.multiplayerMode)
		{
			int num = -1;
			for (int j = 0; j < this.gc.tileInfo.simpleObjectPositions.Count; j++)
			{
				if (this.gc.tileInfo.simpleObjectPositions[j] == new Vector2(this.originalLocation.x, this.originalLocation.y))
				{
					num = j;
					break;
				}
			}
			if (num != -1)
			{
				this.gc.tileInfo.simpleObjects.Remove(this.gc.tileInfo.simpleObjects[num]);
				this.gc.tileInfo.simpleObjectPositions.Remove(this.gc.tileInfo.simpleObjectPositions[num]);
			}
			this.gc.playerAgent.objectMult.DestroyObjectSimple(component);
		}
	}

	public float MoneyCostDurabilityAmmo(InvItem myItem, int moneyAmt, float moneyAmtFloat, string transactionType)
	{
		if (this.objectName != "AmmoDispenser" || this.objectName == "PawnShopMachine" || transactionType == "PortableSellOMatic")
		{
			if (myItem.itemType == "WeaponProjectile" && myItem.rechargeAmount == 0 && myItem.rechargeAmountInverse == 0)
			{
				moneyAmtFloat *= (float)myItem.invItemCount / (float)myItem.maxAmmo;
				if (moneyAmtFloat <= (float)moneyAmt * 0.1f)
				{
					moneyAmtFloat = (float)moneyAmt * 0.1f;
				}
				moneyAmtFloat += (float)(myItem.contents.Count * 30);
			}
			else if (myItem.itemType == "WeaponMelee")
			{
				int num = myItem.invItemCount;
				if (num > myItem.initCount && (transactionType == "AgentItemSale" || transactionType == "ArtOfTheDealSale" || transactionType == "LoadoutMachine"))
				{
					num = myItem.initCount;
				}
				moneyAmtFloat *= (float)num / (float)myItem.initCount;
				if (moneyAmtFloat <= (float)moneyAmt * 0.1f)
				{
					moneyAmtFloat = (float)moneyAmt * 0.1f;
				}
				moneyAmtFloat += (float)(myItem.contents.Count * 30);
			}
			else if (myItem.isArmor)
			{
				moneyAmtFloat *= (float)myItem.invItemCount / (float)myItem.initCount;
				if (moneyAmtFloat <= (float)moneyAmt * 0.1f)
				{
					moneyAmtFloat = (float)moneyAmt * 0.1f;
				}
				moneyAmtFloat += (float)Mathf.Clamp((myItem.contents.Count - 1) * 30, 0, 100);
			}
			else if (myItem.isArmorHead)
			{
				moneyAmtFloat *= (float)myItem.invItemCount / (float)myItem.initCount;
				if (moneyAmtFloat <= (float)moneyAmt * 0.1f)
				{
					moneyAmtFloat = (float)moneyAmt * 0.1f;
				}
				moneyAmtFloat += (float)Mathf.Clamp((myItem.contents.Count - 1) * 30, 0, 100);
			}
			else if (myItem.hasCharges)
			{
				moneyAmtFloat = (float)(myItem.invItemCount * moneyAmt);
				if (moneyAmtFloat <= (float)moneyAmt * 0.1f)
				{
					moneyAmtFloat = (float)moneyAmt * 0.1f;
				}
			}
		}
		return moneyAmtFloat;
	}

	public int determineMoneyCost(int moneyAmt)
	{
		return this.determineMoneyCost(moneyAmt, "");
	}

	public int determineMoneyCost(string transactionType)
	{
		return this.determineMoneyCost(0, transactionType);
	}

	public int determineMoneyCost(InvItem myItem, int moneyAmt, string transactionType)
	{
		float num = (float)moneyAmt;
		num = this.MoneyCostDurabilityAmmo(myItem, moneyAmt, num, transactionType);
		if (myItem.itemType == "WeaponThrown" && transactionType == "LoadoutMachine")
		{
			num *= (float)myItem.invItemCount;
		}
		if (!myItem.isArmor && !myItem.isArmorHead && !myItem.hasCharges && (!myItem.isWeapon || !(myItem.itemType != "WeaponThrown")) && transactionType == "ATMMachine" && myItem.invItemName != "WaterPistol")
		{
			num *= (float)myItem.invItemCount;
		}
		if (this.interactingAgent != null && transactionType == "ArtOfTheDealSale" && this.interactingAgent.bigQuest == "Shopkeeper" && this.interactingAgent.oma.bigQuestTarget1 == myItem.invItemName)
		{
			num /= 2f;
		}
		return this.determineMoneyCost((int)num, transactionType);
	}

	public int determineMoneyCost(int moneyAmt, string transactionType)
	{
		float num = (float)moneyAmt;
		int num2 = this.gc.FindScenarioDifficulty(this);
		int num3 = Mathf.Clamp(this.gc.sessionDataBig.curLevelEndless, 1, 15);
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = true;
		bool flag6 = true;
		uint num4 = <PrivateImplementationDetails>.ComputeStringHash(transactionType);
		if (num4 <= 2146114034U)
		{
			if (num4 <= 1182826721U)
			{
				if (num4 <= 749390156U)
				{
					if (num4 <= 145869397U)
					{
						if (num4 != 85553435U)
						{
							if (num4 == 145869397U)
							{
								if (transactionType == "BribeDeportationItem")
								{
									flag2 = true;
								}
							}
						}
						else if (transactionType == "SlavePurchase")
						{
							num = (float)(30 + (num3 - 1) * 2);
						}
					}
					else if (num4 != 195957688U)
					{
						if (num4 != 703927803U)
						{
							if (num4 == 749390156U)
							{
								if (transactionType == "ATMMachine")
								{
									flag2 = true;
								}
							}
						}
						else if (transactionType == "FundResearch")
						{
							num = 50f;
							flag2 = true;
						}
					}
					else if (transactionType == "HoboAssist")
					{
						num = (float)(20 + (num3 - 1) * 2);
						flag = true;
					}
				}
				else if (num4 <= 987013278U)
				{
					if (num4 != 764661946U)
					{
						if (num4 != 910243265U)
						{
							if (num4 == 987013278U)
							{
								if (transactionType == "AgentItemSale")
								{
									if (this.interactingAgent.usingVoucher)
									{
										num = 0f;
									}
									if (this.interactingAgent.statusEffects.hasTrait("HonorAmongThieves2") && this.playfieldObjectAgent.agentName == "Thief")
									{
										num *= 0.3f;
									}
									else if (this.interactingAgent.statusEffects.hasTrait("GoodTrader2"))
									{
										num *= 0.3f;
									}
									else if (this.interactingAgent.statusEffects.hasTrait("HonorAmongThieves") && this.playfieldObjectAgent.agentName == "Thief")
									{
										num *= 0.65f;
									}
									else if (this.interactingAgent.statusEffects.hasTrait("GoodTrader"))
									{
										if (this.interactingAgent.oma.superSpecialAbility)
										{
											num *= 0.4f;
										}
										else
										{
											num *= 0.65f;
										}
									}
									else if (this.interactingAgent.statusEffects.hasTrait("BadTrader"))
									{
										num *= 1.25f;
									}
									if (this.playfieldObjectAgent.agentName == "Clerk" && this.playfieldObjectAgent.startingChunkRealDescription == "MovieTheater")
									{
										num *= 2.5f;
									}
									flag2 = true;
								}
							}
						}
						else if (transactionType == "BuyRound")
						{
							num *= 10f;
							if (this.interactingAgent.statusEffects.hasTrait("GoodTrader2"))
							{
								num *= 0.3f;
							}
							else if (this.interactingAgent.statusEffects.hasTrait("GoodTrader"))
							{
								if (this.interactingAgent.oma.superSpecialAbility)
								{
									num *= 0.4f;
								}
								else
								{
									num *= 0.65f;
								}
							}
							else if (this.interactingAgent.statusEffects.hasTrait("BadTrader"))
							{
								num *= 1.25f;
							}
							flag2 = true;
						}
					}
					else if (transactionType == "BribeMayorBadge")
					{
						num = 300f;
						flag2 = false;
					}
				}
				else if (num4 != 1130234317U)
				{
					if (num4 != 1166766032U)
					{
						if (num4 == 1182826721U)
						{
							if (transactionType == "CapsuleMachine")
							{
								if (((CapsuleMachine)this).hacked)
								{
									num = 35f;
								}
								else
								{
									num = 50f;
								}
								flag3 = true;
							}
						}
					}
					else if (transactionType == "Mug")
					{
						num = (float)(50 + num3 * 5);
					}
				}
				else if (transactionType == "PlayBadMusic")
				{
					num = 70f;
				}
			}
			else if (num4 <= 1610963372U)
			{
				if (num4 <= 1207996726U)
				{
					if (num4 != 1203452216U)
					{
						if (num4 == 1207996726U)
						{
							if (transactionType == "BribeDeportation")
							{
								num = (float)(50 + num3 * 5);
							}
						}
					}
					else if (transactionType == "ThiefAssist")
					{
						num = (float)(20 + (num3 - 1) * 2);
						flag = true;
					}
				}
				else if (num4 != 1375682625U)
				{
					if (num4 != 1530156108U)
					{
						if (num4 == 1610963372U)
						{
							if (transactionType == "Investment")
							{
								num = (float)this.gc.FindStockMoney(50);
								flag5 = false;
								flag6 = false;
							}
						}
					}
					else if (transactionType == "BecomeUpperCruster")
					{
						num = 600f;
					}
				}
				else if (transactionType == "BuySafeCombination")
				{
					num = 40f;
					flag2 = true;
				}
			}
			else if (num4 <= 1690477740U)
			{
				if (num4 != 1642022109U)
				{
					if (num4 != 1680350057U)
					{
						if (num4 == 1690477740U)
						{
							if (transactionType == "CloneMachineItem")
							{
								num *= 1.25f;
								flag2 = true;
							}
						}
					}
					else if (transactionType == "BuyKeyAndSafeCombination")
					{
						num = 40f;
						flag2 = true;
					}
				}
				else if (transactionType == "BribeQuest")
				{
					num = (float)(40 + num2 * 15);
				}
			}
			else if (num4 != 1749748415U)
			{
				if (num4 != 1762963728U)
				{
					if (num4 == 2146114034U)
					{
						if (transactionType == "PutMoneyTowardHome")
						{
							num = 50f;
							flag5 = false;
							flag2 = false;
							flag6 = false;
						}
					}
				}
				else if (transactionType == "Revive")
				{
					num = 60f;
					flag3 = true;
				}
			}
			else if (transactionType == "ArtOfTheDealSale")
			{
				num *= 2f;
				if (this.interactingAgent.usingVoucher)
				{
					num = 0f;
				}
				if (this.interactingAgent.statusEffects.hasTrait("HonorAmongThieves2") && this.playfieldObjectAgent.agentName == "Thief")
				{
					num *= 0.3f;
				}
				else if (this.interactingAgent.statusEffects.hasTrait("GoodTrader2"))
				{
					num *= 0.3f;
				}
				else if (this.interactingAgent.statusEffects.hasTrait("HonorAmongThieves") && this.playfieldObjectAgent.agentName == "Thief")
				{
					num *= 0.65f;
				}
				else if (this.interactingAgent.statusEffects.hasTrait("GoodTrader"))
				{
					if (this.interactingAgent.oma.superSpecialAbility)
					{
						num *= 0.4f;
					}
					else
					{
						num *= 0.65f;
					}
				}
				else if (this.interactingAgent.statusEffects.hasTrait("BadTrader"))
				{
					num *= 1.25f;
				}
				if (this.playfieldObjectAgent.agentName == "Clerk" && this.playfieldObjectAgent.startingChunkRealDescription == "MovieTheater")
				{
					num *= 2.5f;
				}
				flag2 = true;
			}
		}
		else if (num4 <= 3033614789U)
		{
			if (num4 <= 2375894147U)
			{
				if (num4 <= 2188492377U)
				{
					if (num4 != 2150409664U)
					{
						if (num4 == 2188492377U)
						{
							if (transactionType == "BribeMayorElevator")
							{
								num = 300f;
								flag2 = false;
							}
						}
					}
					else if (transactionType == "ElectionBribe")
					{
						num = 500f;
					}
				}
				else if (num4 != 2238102876U)
				{
					if (num4 != 2261634733U)
					{
						if (num4 == 2375894147U)
						{
							if (transactionType == "QuestSlavePurchase")
							{
								num = (float)(20 + num2 * 30);
							}
						}
					}
					else if (transactionType == "GangbangerHire")
					{
						num = (float)(30 + (num3 - 1) * 2);
						flag = true;
					}
				}
				else if (transactionType == "HackerAssist")
				{
					num = (float)(20 + (num3 - 1) * 2);
					flag = true;
				}
			}
			else if (num4 <= 2614946560U)
			{
				if (num4 != 2403278862U)
				{
					if (num4 != 2495081478U)
					{
						if (num4 == 2614946560U)
						{
							if (transactionType == "LoadoutMachine")
							{
								if (this.interactingAgent.agentName == "Soldier" && this.interactingAgent.oma.superSpecialAbility)
								{
									num = 0f;
								}
								num *= 0.75f;
								flag2 = true;
							}
						}
					}
					else if (transactionType == "BribeItem")
					{
						flag2 = true;
					}
				}
				else if (transactionType == "IdentifySyringe")
				{
					num = 20f;
					flag3 = true;
				}
			}
			else if (num4 != 2615050807U)
			{
				if (num4 != 2827290715U)
				{
					if (num4 == 3033614789U)
					{
						if (transactionType == "Bribe")
						{
							num = (float)(10 + num2 * 15);
						}
					}
				}
				else if (transactionType == "BombMaker")
				{
					if (this.playfieldObjectAgent != null)
					{
						if (this.playfieldObjectAgent.statusEffects.hasTrait("LowerCostRemoteBombs") || (this.playfieldObjectAgent.oma.superSpecialAbility && this.playfieldObjectAgent.agentName == "Demolitionist"))
						{
							num *= 8f;
						}
						else
						{
							num *= 5f;
						}
					}
					else
					{
						num *= 5f;
					}
				}
			}
			else if (transactionType == "SoldierHire")
			{
				num = (float)(30 + (num3 - 1) * 2);
				flag = true;
			}
		}
		else if (num4 <= 3346982292U)
		{
			if (num4 <= 3193117874U)
			{
				if (num4 != 3130472315U)
				{
					if (num4 == 3193117874U)
					{
						if (transactionType == "BuyKey")
						{
							num = 40f;
							flag2 = true;
						}
					}
				}
				else if (transactionType == "Heal")
				{
					if (this.gc.challenges.Contains("DoctorsMoreImportant"))
					{
						num = (float)(30 + num3 * 3);
					}
					else
					{
						num = (float)(55 + num3 * 4);
					}
				}
			}
			else if (num4 != 3328971706U)
			{
				if (num4 != 3345749325U)
				{
					if (num4 == 3346982292U)
					{
						if (transactionType == "PayCops2")
						{
							num = (float)(10 + num3 * 25);
						}
					}
				}
				else if (transactionType == "Investment3")
				{
					num = (float)this.gc.FindStockMoney(200);
					flag5 = false;
					flag6 = false;
				}
			}
			else if (transactionType == "Investment2")
			{
				num = (float)this.gc.FindStockMoney(100);
				flag5 = false;
				flag6 = false;
			}
		}
		else if (num4 <= 3571620082U)
		{
			if (num4 != 3397315149U)
			{
				if (num4 != 3445009976U)
				{
					if (num4 == 3571620082U)
					{
						if (transactionType == "BribeCops")
						{
							num = (float)(40 + num3 * 5);
						}
					}
				}
				else if (transactionType == "CloneMachineAgent")
				{
					num = (float)(30 + (num3 - 1) * 2);
				}
			}
			else if (transactionType == "PayCops1")
			{
				num = (float)(10 + num3 * 25);
			}
		}
		else if (num4 != 3801618276U)
		{
			if (num4 != 4180936566U)
			{
				if (num4 == 4217617599U)
				{
					if (transactionType == "MugItem")
					{
						flag2 = true;
					}
				}
			}
			else if (transactionType == "AmmoDispenser")
			{
				if (((AmmoDispenser)this).hacked == 1)
				{
					num *= 0.5625f;
				}
				else
				{
					num *= 0.75f;
				}
				if ((this.interactingAgent.agentName == "Soldier" || this.interactingAgent.agentName == "Doctor") && this.interactingAgent.oma.superSpecialAbility)
				{
					num = 0f;
				}
				flag2 = true;
			}
		}
		else if (transactionType == "PlayMayorEvidence")
		{
			num = 70f;
		}
		if (flag2)
		{
			float num5 = 1f + (float)(num3 - 1) * 0.075f;
			num *= num5;
		}
		if (flag3)
		{
			float num6 = 1f + (float)(num3 - 1) * 0.05f;
			num *= num6;
		}
		if (flag4)
		{
			float num7 = 1f + (float)(num3 - 1) * 0.03f;
			num *= num7;
		}
		if (this.playfieldObjectType == "Agent" && this.interactingAgent != null)
		{
			if (this.interactingAgent.oma.superSpecialAbility && this.interactingAgent.agentName == "Shopkeeper" && transactionType != "AgentItemSale" && transactionType != "ArtOfTheDealSale")
			{
				num *= 0.6f;
			}
			this.interactingAgent.agentName == "Shopkeeper";
			if (flag)
			{
				if (this.interactingAgent.statusEffects.hasTrait("LowCostJobs"))
				{
					num *= 0.65f;
				}
				else if (this.interactingAgent.statusEffects.hasTrait("LowCostJobs2"))
				{
					num *= 0.3f;
				}
			}
			Agent agent = (Agent)this;
			if (agent.isPlayer == 0 && flag5)
			{
				string rel = agent.relationships.GetRel(this.interactingAgent);
				if (rel == "Friendly")
				{
					num *= 0.9f;
				}
				else if (rel == "Loyal")
				{
					num *= 0.8f;
				}
				else if (rel == "Aligned")
				{
					num *= 0.7f;
				}
				else if (rel == "Submissive")
				{
					num *= 0.6f;
				}
			}
		}
		if (this.gc.challenges.Contains("HighCost") && flag6)
		{
			num *= 1.4f;
		}
		if (this.gc.challenges.Contains("QuickGame") && flag6)
		{
			num *= 0.8f;
		}
		moneyAmt = (int)num;
		return moneyAmt;
	}

	public int determineMoneyCostSelling(InvItem myItem, int moneyAmt)
	{
		return this.determineMoneyCostSelling(myItem, moneyAmt, "");
	}

	public int determineMoneyCostSelling(InvItem myItem, int moneyAmt, string transactionType)
	{
		float num = (float)moneyAmt;
		bool flag = false;
		int num2 = Mathf.Clamp(this.gc.sessionDataBig.curLevel, 1, 15);
		num = this.MoneyCostDurabilityAmmo(myItem, moneyAmt, num, transactionType);
		if (transactionType == "PortableSellOMatic")
		{
			bool flag2 = false;
			if (this.playfieldObjectAgent.bigQuest == "Shopkeeper" && this.playfieldObjectAgent.oma.bigQuestTarget1 == myItem.invItemName)
			{
				num *= 2.5f;
				flag2 = true;
			}
			if ((myItem.itemType == "WeaponProjectile" || myItem.itemType == "WeaponMelee") && !flag2)
			{
				num /= 4f;
			}
			else
			{
				num /= 3f;
			}
			flag = true;
		}
		else if (transactionType == "PawnShopMachine")
		{
			if (myItem.itemType == "WeaponProjectile" || myItem.itemType == "WeaponMelee")
			{
				num /= 4f;
			}
			else
			{
				num /= 2.5f;
			}
			flag = true;
		}
		else if (transactionType == "ATMMachine")
		{
			num /= 2f;
			flag = true;
			if (!myItem.isArmor && !myItem.isArmorHead && !myItem.hasCharges && (!myItem.isWeapon || !(myItem.itemType != "WeaponThrown")) && myItem.invItemName != "WaterPistol")
			{
				num *= (float)myItem.invItemCount;
			}
		}
		else if (this.playfieldObjectType == "Agent")
		{
			if (this.interactingAgent.statusEffects.hasTrait("GoodTrader"))
			{
				if (this.interactingAgent.oma.superSpecialAbility)
				{
					num *= 1.6f;
				}
				else
				{
					num *= 1.3f;
				}
			}
			else if (this.interactingAgent.statusEffects.hasTrait("BadTrader"))
			{
				num *= 0.75f;
			}
			flag = true;
		}
		if (flag)
		{
			float num3 = 1f + (float)(num2 - 1) * 0.1f;
			num *= num3;
		}
		moneyAmt = (int)num;
		return moneyAmt;
	}

	public int DetermineLuck(int originalLuck, string luckType, bool cancelStatusEffects)
	{
		if (originalLuck == 0)
		{
			return 0;
		}
		float num = (float)originalLuck;
		if (this.playfieldObjectAgent != null && this.playfieldObjectAgent.isPlayer != 0)
		{
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			uint num7 = <PrivateImplementationDetails>.ComputeStringHash(luckType);
			if (num7 <= 1513912567U)
			{
				if (num7 <= 839931719U)
				{
					if (num7 <= 673701878U)
					{
						if (num7 != 84664847U)
						{
							if (num7 == 673701878U)
							{
								if (luckType == "FreeShopItem2")
								{
									num2 = 25f;
									num3 = 30f;
									num4 = 25f;
									num5 = 20f;
									num6 = 10f;
								}
							}
						}
						else if (luckType == "DestroyGravestone")
						{
							num2 = -10f;
							num3 = -10f;
							num4 = -10f;
							num5 = -10f;
							num6 = -5f;
						}
					}
					else if (num7 != 687721318U)
					{
						if (num7 == 839931719U)
						{
							if (luckType == "TurnTables")
							{
								num2 = 40f;
								num3 = 20f;
								num4 = 10f;
								num5 = 10f;
								num6 = 10f;
							}
						}
					}
					else if (luckType == "Joke")
					{
						num2 = 40f;
						num3 = 20f;
						num4 = 20f;
						num5 = 10f;
						num6 = 10f;
					}
				}
				else if (num7 <= 1082430025U)
				{
					if (num7 != 1036325024U)
					{
						if (num7 == 1082430025U)
						{
							if (luckType == "CritChance")
							{
								num2 = 20f;
								num3 = 2f;
								num4 = 7f;
								num5 = 2f;
								num6 = 3f;
							}
						}
					}
					else if (luckType == "ChanceAttacksDoZeroDamage")
					{
						num2 = 15f;
						num3 = 4f;
						num4 = 10f;
						num5 = 4f;
						num6 = 4f;
					}
				}
				else if (num7 != 1328376846U)
				{
					if (num7 != 1334440384U)
					{
						if (num7 == 1513912567U)
						{
							if (luckType == "DoorDetonator")
							{
								num2 = 40f;
								num3 = 20f;
								num4 = 10f;
								num5 = 10f;
								num6 = 10f;
							}
						}
					}
					else if (luckType == "FreeShopItem")
					{
						num2 = 50f;
						num3 = 15f;
						num4 = 20f;
						num5 = 10f;
						num6 = 10f;
					}
				}
				else if (luckType == "FindThreat")
				{
					num2 = 40f;
					num3 = 20f;
					num4 = 20f;
					num5 = 10f;
					num6 = 8f;
				}
			}
			else if (num7 <= 2220590234U)
			{
				if (num7 <= 1720572814U)
				{
					if (num7 != 1612093737U)
					{
						if (num7 == 1720572814U)
						{
							if (luckType == "FindAskMayorHatPercentage")
							{
								num2 = 20f;
								num3 = 20f;
								num4 = 10f;
								num5 = 10f;
								num6 = 8f;
							}
						}
					}
					else if (luckType == "ChanceToKnockWeapons")
					{
						num2 = 20f;
						num3 = 7f;
						num4 = 15f;
						num5 = 7f;
						num6 = 5f;
					}
				}
				else if (num7 != 1808458280U)
				{
					if (num7 != 2011731876U)
					{
						if (num7 == 2220590234U)
						{
							if (luckType == "SlotMachine")
							{
								num2 = 16f;
								num3 = 16f;
								num4 = 11f;
								num5 = 11f;
								num6 = 8f;
							}
						}
					}
					else if (luckType == "AttacksDamageAttacker")
					{
						num2 = 30f;
						num3 = 10f;
						num4 = 20f;
						num5 = 10f;
						num6 = 10f;
					}
				}
				else if (luckType == "Hack")
				{
					num2 = 40f;
					num3 = 20f;
					num4 = 10f;
					num5 = 10f;
					num6 = 10f;
				}
			}
			else if (num7 <= 2509935766U)
			{
				if (num7 != 2436160530U)
				{
					if (num7 == 2509935766U)
					{
						if (luckType == "GunAim")
						{
							num2 = 25f;
							num3 = 25f;
							num4 = 25f;
							num5 = 15f;
							num6 = 5f;
						}
					}
				}
				else if (luckType == "SecurityCam")
				{
					num2 = 40f;
					num3 = 20f;
					num4 = 10f;
					num5 = 10f;
					num6 = 10f;
				}
			}
			else if (num7 != 3277497163U)
			{
				if (num7 != 3713460364U)
				{
					if (num7 == 4051320127U)
					{
						if (luckType == "FindAskPercentage")
						{
							num2 = 40f;
							num3 = 20f;
							num4 = 20f;
							num5 = 10f;
							num6 = 8f;
						}
					}
				}
				else if (luckType == "ThiefToolsMayNotSubtract")
				{
					num2 = 40f;
					num3 = 25f;
					num4 = 20f;
					num5 = 15f;
					num6 = 10f;
				}
			}
			else if (luckType == "ChanceToSlowEnemies")
			{
				num2 = 12f;
				num3 = 4f;
				num4 = 8f;
				num5 = 4f;
				num6 = 4f;
			}
			if (this.playfieldObjectAgent.feelingLucky)
			{
				StatusEffect statusEffect = null;
				for (int i = 0; i < this.playfieldObjectAgent.statusEffects.StatusEffectList.Count; i++)
				{
					if (this.playfieldObjectAgent.statusEffects.StatusEffectList[i].statusEffectName == "FeelingLucky")
					{
						statusEffect = this.playfieldObjectAgent.statusEffects.StatusEffectList[i];
						break;
					}
				}
				if (statusEffect.curTime != 0)
				{
					num += num2 * (float)statusEffect.curTime / 60f;
				}
				num += num4;
			}
			else if (this.playfieldObjectAgent.feelingUnlucky)
			{
				StatusEffect statusEffect2 = null;
				for (int j = 0; j < this.playfieldObjectAgent.statusEffects.StatusEffectList.Count; j++)
				{
					if (this.playfieldObjectAgent.statusEffects.StatusEffectList[j].statusEffectName == "FeelingUnlucky")
					{
						statusEffect2 = this.playfieldObjectAgent.statusEffects.StatusEffectList[j];
						break;
					}
				}
				if (statusEffect2.curTime != 0)
				{
					num -= num3 * (float)statusEffect2.curTime / 60f;
				}
				num -= num5;
			}
			if (this.playfieldObjectAgent.inventory.HasItem("FourLeafClover"))
			{
				num += num6;
			}
			if (num > 100f)
			{
				num = 100f;
			}
			else if (num < 0f)
			{
				num = 0f;
			}
		}
		return (int)num;
	}

	public IEnumerator Operating(Agent myAgent, InvItem item, float timeToUnlock, bool makeNoise, string barType)
	{
		if (!this.tempNoOperating)
		{
			bool stoppedOperating = false;
			bool doOwnCheck = true;
			float originalTimeToUnlock = myAgent.FindOperatingTime(this, timeToUnlock);
			timeToUnlock = originalTimeToUnlock;
			float timeToOwnCheck = 0f;
			this.operatingItem = item;
			this.operatingAgent = myAgent;
			this.operatingBarType = barType;
			myAgent.worldSpaceGUI.intObject = this.go;
			ObjectReal myObjectReal = null;
			if (this.playfieldObjectType == "ObjectReal")
			{
				myObjectReal = (ObjectReal)this;
			}
			bool legallyEnslaving = false;
			if (myAgent.statusEffects.hasTrait("LegalEnslavement") || (myAgent.agentName == "Slavemaster" && myAgent.oma.superSpecialAbility))
			{
				legallyEnslaving = true;
			}
			if (barType == "Arresting")
			{
				this.gc.audioHandler.Play(myAgent, "OperatingArrest");
			}
			else if (barType == "Grilling")
			{
				this.gc.audioHandler.Play(myAgent, "GrillOperate");
			}
			else
			{
				this.gc.audioHandler.Play(myAgent, "Operating");
			}
			if (barType == "Grilling" || myAgent.statusEffects.hasTrait("OperateSecretly"))
			{
				doOwnCheck = false;
			}
			else if (barType == "Hacking")
			{
				if (myAgent.agentName == "Hacker" && myAgent.oma.superSpecialAbility)
				{
					doOwnCheck = false;
				}
				else if (this.isAgent && this.playfieldObjectAgent.killerRobot)
				{
					doOwnCheck = false;
				}
			}
			myAgent.isOperating = true;
			if (!this.gc.serverPlayer)
			{
				myAgent.objectMult.CmdStartOperating();
				myAgent.interactionHelper.clientInteracting = true;
			}
			if (myAgent.localPlayer && (myAgent.statusEffects.hasTrait("RollerSkates") || myAgent.statusEffects.hasTrait("RollerSkates2")) && !this.isItem)
			{
				myAgent.rb.velocity = Vector2.zero;
			}
			if (this.playfieldObjectAgent != null && this.gc.serverPlayer && (this.playfieldObjectAgent.movement.curPhysicsType == "Ice" || this.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates") || this.playfieldObjectAgent.statusEffects.hasTrait("RollerSkates2")))
			{
				this.playfieldObjectAgent.rb.velocity = Vector2.zero;
			}
			myAgent.operatingBar.go.GetComponent<Canvas>().enabled = true;
			myAgent.mainGUI.openedOperatingBar = true;
			myAgent.mainGUI.StartCoroutine(myAgent.mainGUI.ShowInterfaceAnim("OperatingBar"));
			myAgent.operatingBar.myText.text = this.gc.nameDB.GetName(barType, "Interface");
			myAgent.mainGUI.HideInventory();
			myAgent.worldSpaceGUI.HideUseOn(myAgent);
			myAgent.worldSpaceGUI.HideObjectButtons();
			if (myAgent.gun.visibleGun != null)
			{
				myAgent.gun.HideGun();
			}
			if (this.isAgent)
			{
				this.objectSprite.SetHighlight("Off", myAgent);
			}
			this.gc.tileInfo.DirtyWalls();
			this.firstTicks = 0;
			this.timeOperating = 0f;
			do
			{
				yield return new WaitForFixedUpdate();
				try
				{
					if (this.gc.serverPlayer || this.isObjectReal)
					{
						if (!myAgent.interactionHelper.TriggerList.Contains(this.objectSprite.go) && !myAgent.interactionHelper.interactingFar)
						{
							stoppedOperating = true;
						}
					}
					else if (Vector2.Distance(myAgent.curPosition, this.curPosition) > 2f && !myAgent.interactionHelper.interactingFar)
					{
						stoppedOperating = true;
					}
					if (myAgent.interactionHelper.interactingFar && Vector2.Distance(myAgent.curPosition, this.curPosition) > 15f)
					{
						stoppedOperating = true;
					}
					if (!this.objectSprite.meshRenderer.enabled && this.playfieldObjectType != "Agent")
					{
						stoppedOperating = true;
					}
					if (myAgent.dead || myAgent.teleporting || myAgent.fellInHole || myAgent.dizzy || myAgent.Tripped() || myAgent.electrocuted)
					{
						stoppedOperating = true;
					}
					if (myAgent.hasGettingArrestedByAgent || myAgent.hasGettingBitByAgent)
					{
						stoppedOperating = true;
					}
					if (this.interactingAgent == null)
					{
						stoppedOperating = true;
					}
					else
					{
						if (this.interactingAgent.mustStopOperating)
						{
							stoppedOperating = true;
						}
						if (this.interactingAgent != myAgent)
						{
							stoppedOperating = true;
						}
					}
					if (myObjectReal != null && (myObjectReal.startedFlashing || myObjectReal.destroyed))
					{
						stoppedOperating = true;
					}
					if (this.playfieldObjectAgent != null && this.playfieldObjectAgent.dead)
					{
						stoppedOperating = true;
					}
					if (this.serverSaysStopOperating)
					{
						stoppedOperating = true;
					}
					timeToUnlock -= Time.deltaTime;
					this.timeOperating = originalTimeToUnlock - timeToUnlock;
					if (doOwnCheck)
					{
						timeToOwnCheck -= Time.deltaTime;
						if (timeToOwnCheck <= 0f)
						{
							if (makeNoise && myAgent.prisoner == 0)
							{
								this.gc.spawnerMain.SpawnNoise(this.tr.position, 0.5f, null, null, myAgent);
							}
							if (this.objectName == "Slave")
							{
								Agent agent = (Agent)this;
								if (this.gc.serverPlayer)
								{
									base.StartCoroutine(agent.agentInteractions.OwnCheckSlaveOwners(agent, agent.operatingAgent));
								}
								else
								{
									myAgent.objectMult.CmdOwnCheckSlaveOwners(agent.objectNetID);
								}
							}
							else if (barType == "Enslaving")
							{
								if (!myAgent.oma.superSpecialAbility)
								{
									Agent agent2 = (Agent)this;
									this.EnslaveAnnoy(myAgent, agent2, legallyEnslaving);
								}
							}
							else if (!myAgent.underBox)
							{
								this.gc.OwnCheck(myAgent, this.go, "Operating", 0);
							}
							timeToOwnCheck = 0.1f;
						}
					}
					float num = timeToUnlock / originalTimeToUnlock;
					myAgent.operatingBar.dTr.localScale = new Vector3(num, myAgent.operatingBar.dTr.localScale.y, myAgent.operatingBar.dTr.localScale.z);
					if (this.timeOperating > 0.8f && (this.gc.playerControl.keyCheck(buttonType.Cancel, myAgent) || this.gc.playerControl.keyCheck(buttonType.SpecialAbility, myAgent) || this.gc.playerControl.keyCheck(buttonType.Attack, myAgent)))
					{
						stoppedOperating = true;
					}
					if (myAgent.mainGUI.showingInterface || myAgent.mainGUI.invInterface.draggedItem.activeSelf)
					{
						stoppedOperating = true;
					}
					this.firstTicks++;
				}
				catch
				{
					Debug.LogError("Operating Bar Error");
					stoppedOperating = true;
				}
			}
			while (!stoppedOperating && timeToUnlock > 0f);
			try
			{
				if (!stoppedOperating)
				{
					if (this.operatingBarType == "Hacking")
					{
						this.gc.audioHandler.Play(myAgent, "OperatingElectronicsSuccess");
					}
					this.gc.sessionData.endStats[myAgent.isPlayer].itemsUsed++;
					this.FinishedOperating();
				}
				else
				{
					this.justStoppedOperating = true;
					this.firstTicks = 50;
					this.StopInteraction();
					myAgent.StopInteraction();
					this.gc.spawnerMain.SpawnStatusText(myAgent, "Canceled", "Canceled", "Interface");
					if (this.operatingBarType == "Arresting")
					{
						Agent agent3 = (Agent)this;
						agent3.agentInteractions.CancelArrest(agent3);
					}
					else if (this.operatingBarType == "Enslaving")
					{
						Agent agent4 = (Agent)this;
						agent4.agentInteractions.CancelEnslave(agent4);
					}
				}
				this.gc.audioHandler.StopOnClients(myAgent, "Operating");
				this.gc.audioHandler.StopOnClients(myAgent, "OperatingArrest");
				this.gc.audioHandler.StopOnClients(myAgent, "GrillOperate");
				myAgent.isOperating = false;
				if (!this.gc.serverPlayer)
				{
					myAgent.objectMult.CmdStopOperating();
				}
				myAgent.mainGUI.openedOperatingBar = false;
				myAgent.mainGUI.StartCoroutine(myAgent.mainGUI.HideInterfaceAnim("OperatingBar"));
				this.firstTicks = 0;
			}
			catch
			{
				try
				{
					this.justStoppedOperating = true;
					Debug.LogError("Operating Bar Error 2");
					this.firstTicks = 50;
					this.StopInteraction();
					myAgent.StopInteraction();
					this.gc.spawnerMain.SpawnStatusText(myAgent, "Canceled", "Canceled", "Interface");
					if (this.operatingBarType == "Arresting")
					{
						Agent agent5 = (Agent)this;
						agent5.agentInteractions.CancelArrest(agent5);
					}
					else if (this.operatingBarType == "Enslaving")
					{
						Agent agent6 = (Agent)this;
						agent6.agentInteractions.CancelEnslave(agent6);
					}
					this.gc.audioHandler.StopOnClients(myAgent, "Operating");
					this.gc.audioHandler.StopOnClients(myAgent, "OperatingArrest");
					this.gc.audioHandler.StopOnClients(myAgent, "GrillOperate");
					myAgent.isOperating = false;
					if (!this.gc.serverPlayer)
					{
						myAgent.objectMult.CmdStopOperating();
					}
					myAgent.mainGUI.openedOperatingBar = false;
					myAgent.mainGUI.StartCoroutine(myAgent.mainGUI.HideInterfaceAnim("OperatingBar"));
					this.firstTicks = 0;
				}
				catch
				{
					this.justStoppedOperating = true;
					Debug.LogError("Error in Operating Bar 3");
					this.gc.audioHandler.StopOnClients(myAgent, "Operating");
					this.gc.audioHandler.StopOnClients(myAgent, "OperatingArrest");
					this.gc.audioHandler.StopOnClients(myAgent, "GrillOperate");
					myAgent.isOperating = false;
					if (!this.gc.serverPlayer)
					{
						myAgent.objectMult.CmdStopOperating();
					}
					myAgent.mainGUI.openedOperatingBar = false;
					myAgent.mainGUI.StartCoroutine(myAgent.mainGUI.HideInterfaceAnim("OperatingBar"));
					this.firstTicks = 0;
					this.StopInteraction();
					if (myAgent.interactingAgent == null)
					{
						myAgent.interactingAgent = this.playfieldObjectAgent;
					}
					myAgent.StopInteraction();
				}
			}
			this.serverSaysStopOperating = false;
			this.justStoppedOperating = false;
			myObjectReal = null;
		}
		yield break;
	}

	public virtual void FinishedOperating()
	{
		base.StartCoroutine(this.FinishedOperating2());
	}

	private IEnumerator FinishedOperating2()
	{
		this.justFinishedOperating = true;
		yield return null;
		this.justFinishedOperating = false;
		yield break;
	}

	public void TempNoOperating()
	{
		base.StartCoroutine(this.TempNoOperating2());
	}

	private IEnumerator TempNoOperating2()
	{
		this.tempNoOperating = true;
		yield return null;
		this.tempNoOperating = false;
		yield break;
	}

	public void MustStopOperating()
	{
		base.StartCoroutine(this.MustStopOperating2());
	}

	private IEnumerator MustStopOperating2()
	{
		this.mustStopOperating = true;
		yield return null;
		this.mustStopOperating = false;
		yield break;
	}

	public IEnumerator ServerSaysStopOperating()
	{
		this.serverSaysStopOperating = true;
		yield return new WaitForSeconds(0.5f);
		this.serverSaysStopOperating = false;
		yield break;
	}

	public virtual bool StreamingDontDisappear(bool secondPass)
	{
		return false;
	}

	public void EnslaveAnnoy(Agent myAgent, Agent enslavingAgent, bool legallyEnslaving)
	{
		if (!this.gc.serverPlayer && myAgent.localPlayer)
		{
			myAgent.objectMult.CmdEnslaveAnnoy(enslavingAgent.objectNetID, legallyEnslaving);
			return;
		}
		if (!legallyEnslaving)
		{
			this.gc.EnforcerAlertAttack(myAgent, enslavingAgent, 7.4f);
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (Vector2.Distance(agent.tr.position, myAgent.tr.position) < agent.LOSRange / myAgent.hardToSeeFromDistance && agent != myAgent && agent != enslavingAgent && agent.agentName != "Slavemaster" && !agent.statusEffects.hasSpecialAbility("Enslave") && (!legallyEnslaving || !agent.enforcer) && !agent.enforcer && !agent.inhuman && !agent.zombified && !agent.ghost && agent.relationships.GetRel(myAgent) == "Neutral" && agent.relationships.GetRelationship(myAgent).hasLOS)
			{
				agent.relationships.SetStrikes(myAgent, 2);
			}
		}
	}

	public void TimeCountdown()
	{
		string text = this.timeCountdownClock.ToString() ?? "";
		bool flag = true;
		if (this.objectName == "Door")
		{
			Door door = (Door)this.playfieldObjectReal;
			if (door.placedDetonatorInitial == 1)
			{
				flag = false;
				door.placedDetonatorInitial = 0;
			}
		}
		if (!this.gc.cinematic)
		{
			if (this.timeCountdownClock == -1)
			{
				base.CancelInvoke();
				return;
			}
			if (this.timeCountdownClock != 0 && flag)
			{
				this.gc.spawnerMain.SpawnStatusText(this, "Countdown", text);
			}
			this.timeCountdownClock--;
			if (this.timeCountdownClock == -1)
			{
				base.CancelInvoke();
				this.countdownReachedZero();
			}
		}
	}

	public IEnumerator WaitToStartAmbientAudio()
	{
		while (!this.gc.loadCompleteReally)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.1f);
		if (this.gc.streamingWorld)
		{
			while (this.gc.mainGUI.faderReal.fadedOutStreaming)
			{
				yield return null;
			}
		}
		if (this.gc.ending.endingState == 0)
		{
			try
			{
				this.gc.audioHandler.Play(this, this.ambientAudio);
				yield break;
			}
			catch
			{
				Debug.LogError("AMBIENT ERR: " + ((this != null) ? this.ToString() : null) + " - " + this.ambientAudio);
				yield break;
			}
		}
		yield break;
	}

	public virtual void countdownReachedZero()
	{
	}

	public bool moneySuccess(int moneyAmt)
	{
		return this.moneySuccess(moneyAmt, true);
	}

	public bool moneySuccess(int moneyAmt, bool countTowardStats)
	{
		if (moneyAmt == 6789)
		{
			if (!this.interactingAgent.inventory.HasItem("Banana"))
			{
				this.interactingAgent.SayDialogue("NeedBananas");
				return false;
			}
			InvItem invItem = null;
			for (int i = 0; i < this.interactingAgent.inventory.InvItemList.Count; i++)
			{
				if (this.interactingAgent.inventory.InvItemList[i].invItemName == "Banana")
				{
					invItem = this.interactingAgent.inventory.InvItemList[i];
					break;
				}
			}
			if (invItem.invItemCount < 1)
			{
				this.interactingAgent.SayDialogue("NeedBananas");
				return false;
			}
			this.interactingAgent.inventory.SubtractFromItemCount(invItem, 1);
			return true;
		}
		else if (moneyAmt == 6666)
		{
			if (this.interactingAgent.inventory.HasItem("HiringVoucher"))
			{
				InvItem invItem2 = null;
				for (int j = 0; j < this.interactingAgent.inventory.InvItemList.Count; j++)
				{
					if (this.interactingAgent.inventory.InvItemList[j].invItemName == "HiringVoucher")
					{
						invItem2 = this.interactingAgent.inventory.InvItemList[j];
						break;
					}
				}
				this.interactingAgent.inventory.SubtractFromItemCount(invItem2, 1);
				return true;
			}
			return false;
		}
		else
		{
			if (this.interactingAgent.inventory.money.invItemCount < moneyAmt)
			{
				this.interactingAgent.SayDialogue("NeedCash");
				this.gc.audioHandler.Play(this.interactingAgent, "CantDo");
				return false;
			}
			if (this.objectName == "Well")
			{
				this.gc.audioHandler.Play(this.mainGUI.agent, "ThrowMoneyInWell");
			}
			else if (this.objectName == "ATMMachine")
			{
				this.gc.audioHandler.Play(this.mainGUI.agent, "ATMDeposit");
			}
			else
			{
				this.gc.audioHandler.Play(this.mainGUI.agent, "BuyItem");
			}
			this.interactingAgent.inventory.SubtractFromItemCount(this.interactingAgent.inventory.money, moneyAmt);
			if (countTowardStats)
			{
				if (this.interactingAgent.isPlayer > 0)
				{
					this.gc.sessionData.endStats[this.interactingAgent.isPlayer].moneySpent += moneyAmt;
				}
				this.gc.unlocks.DoUnlockProgress("Shopkeeper", "Agent", moneyAmt);
			}
			return true;
		}
	}

	public void SpawnNewMapMarker()
	{
		if (base.gameObject.activeSelf)
		{
			if (this.objectName == "Robot" || this.objectName == "Shopkeeper" || this.objectName == "Bartender" || this.objectName == "DrugDealer" || this.objectName == "MechEmpty")
			{
				this.MinimapDisplay();
			}
			base.StartCoroutine(this.SpawnBigQuestMapMarker(false));
		}
	}

	public IEnumerator SpawnBigQuestMapMarker(bool fromClient)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer)
		{
			while (this.gc.playerAgent.oma.bigQuestTarget1 == "")
			{
				yield return null;
			}
		}
		if (this.go.activeSelf && this.gc.quests.CheckIfBigQuestObject(this) && !this.noBigQuestMarker && !fromClient)
		{
			bool flag = true;
			if (this.nonQuestObjectMarker != null)
			{
				if (!this.nonQuestObjectMarker.isBigQuestMarker)
				{
					if (this.gc.streamingWorld)
					{
						this.nonQuestObjectMarker.DestroyStreaming(false);
					}
					else
					{
						Object.Destroy(this.nonQuestObjectMarker.gameObject);
					}
				}
				else
				{
					flag = false;
				}
			}
			if (flag)
			{
				this.MinimapDisplay(true);
				base.StartCoroutine(this.SpawnedBigQuestMarkerRecently());
			}
		}
		yield break;
	}

	private IEnumerator SpawnedBigQuestMarkerRecently()
	{
		this.spawnedBigQuestMarkerRecently = true;
		yield return null;
		this.spawnedBigQuestMarkerRecently = false;
		yield break;
	}

	public bool RogueVisionCheck()
	{
		if (this.gc.sessionDataBig.challenges.Contains("RogueVision"))
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].localPlayer && this.gc.playerAgentList[i].movement.HasLOSObject360(this))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	public void MinimapDisplay()
	{
		this.MinimapDisplay(false);
	}

	public void MinimapDisplay(bool isBigQuest)
	{
		if (this.gc.multiplayerMode && !this.gc.serverPlayer && !isBigQuest)
		{
			for (int i = 0; i < this.gc.questMarkerList.Count; i++)
			{
				if (this.gc.questMarkerList[i].myObjectIDSaved == this.objectNetID)
				{
					return;
				}
			}
		}
		if (this.playfieldObjectType == "ObjectReal")
		{
			this.gc.quests.CreateQuestMarker(this, null, "NonQuestObject");
			return;
		}
		if (this.playfieldObjectType == "Agent")
		{
			this.gc.quests.CreateQuestMarker(this, null, "NonQuestAgent");
		}
	}

	public void StopInteraction()
	{
		this.StopInteraction(false);
	}

	public void StopInteraction(bool dontSend)
	{
		if (this.interactingAgent != null && this.interactingAgent.isOperating && this.interactingAgent.localPlayer && !this.justStoppedOperating && this.timeOperating <= 0.8f)
		{
			return;
		}
		this.HideChest();
		this.HideNPCChest();
		this.HideUseOn();
		this.HideObjectButtons();
		if (this.gc.mainGUI.bigImageScript.otherObject != null && this.mainGUI.bigImageScript.otherObject == this)
		{
			this.gc.mainGUI.bigImageScript.otherObject = null;
			this.gc.mainGUI.HideBigImage();
		}
		if (this.gc.mainGUI.questSheetScript.otherAgent != null && this.gc.mainGUI.questSheetScript.otherAgent == this)
		{
			this.gc.mainGUI.questSheetScript.otherAgent = null;
			this.gc.mainGUI.HideQuestSheet();
		}
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			if (this.gc.mainGUI2.questSheetScript.otherAgent != null && this.gc.mainGUI2.questSheetScript.otherAgent == this)
			{
				this.gc.mainGUI2.questSheetScript.otherAgent = null;
				this.gc.mainGUI2.HideQuestSheet();
			}
			if (this.gc.mainGUI2.bigImageScript.otherObject != null && this.gc.mainGUI2.bigImageScript.otherObject == this)
			{
				this.gc.mainGUI2.bigImageScript.otherObject = null;
				this.gc.mainGUI2.HideBigImage();
			}
			if (this.gc.fourPlayerMode)
			{
				if (this.gc.mainGUI3.questSheetScript.otherAgent != null && this.gc.mainGUI3.questSheetScript.otherAgent == this)
				{
					this.gc.mainGUI3.questSheetScript.otherAgent = null;
					this.gc.mainGUI3.HideQuestSheet();
				}
				if (this.gc.mainGUI3.bigImageScript.otherObject != null && this.gc.mainGUI3.bigImageScript.otherObject == this)
				{
					this.gc.mainGUI3.bigImageScript.otherObject = null;
					this.gc.mainGUI3.HideBigImage();
				}
				if (this.gc.mainGUI4.questSheetScript.otherAgent != null && this.gc.mainGUI4.questSheetScript.otherAgent == this)
				{
					this.gc.mainGUI4.questSheetScript.otherAgent = null;
					this.gc.mainGUI4.HideQuestSheet();
				}
				if (this.gc.mainGUI4.bigImageScript.otherObject != null && this.gc.mainGUI4.bigImageScript.otherObject == this)
				{
					this.gc.mainGUI4.bigImageScript.otherObject = null;
					this.gc.mainGUI4.HideBigImage();
				}
			}
		}
		this.someoneInteracting = false;
		this.hackingToolUsed = false;
		this.hiredHackerHacking = false;
		if (this.interactingAgent != null)
		{
			this.interactingAgent.personalObjectButtonsType = "";
			if (this.interactingAgent.interactionHelper.isActiveAndEnabled)
			{
				this.interactingAgent.StartCoroutine(this.interactingAgent.interactionHelper.RefreshMe());
			}
			if (!this.gc.serverPlayer && this.gc.levelType != "HomeBase" && !dontSend)
			{
				Debug.Log("CmdStopInteract " + ((this != null) ? this.ToString() : null));
				if (this.simpleObject)
				{
					this.interactingAgent.objectMult.CmdStopInteractSimpleObject(this.tr.position);
				}
				else
				{
					this.interactingAgent.objectMult.CmdStopInteract(this.objectNetID);
				}
			}
			if (this.interactingAgent.localPlayer)
			{
				this.gc.playerControl.pressedInteractTime[this.interactingAgent.isPlayer - 1] = 0f;
			}
			this.interactingAgent.interactionHelper.interactionObject = null;
			this.interactingAgent.interactionHelper.interactionAgent = null;
			this.interactingAgent.interactionHelper.interactionObjectReal = null;
			this.interactingAgent.interactionHelper.interactionItem = null;
			this.interactingAgent.interactionHelper.clientInteracting = false;
			this.interactingAgent.interactingUsingItem = null;
			if (this.interactingAgent.localPlayer)
			{
				this.interactingAgent.worldSpaceGUI.HideObjectNameDisplay();
				if (this.gc.levelType != "HomeBase")
				{
					if (this.interactingAgent.mainGUI.openedScrollingMenu)
					{
						this.interactingAgent.mainGUI.HideScrollingMenu();
					}
					else if (this.interactingAgent.mainGUI.openedScrollingMenuPersonal)
					{
						this.interactingAgent.mainGUI.HideScrollingMenuPersonal();
					}
				}
			}
			this.interactingAgent.interactionHelper.boxCollider2D.size = new Vector2(0.98f, 0.98f);
			if (this.interactingAgent.interactionHelper.interactingFar)
			{
				if (!this.interactingAgent.interactionHelper.interactingCounter)
				{
					this.interactingAgent.wasInteractingFar = true;
				}
				else
				{
					this.interactingAgent.wasInteractingFar = true;
					this.interactingAgent.wasInteractingCounter = true;
				}
			}
			else if (!this.justInteractedImmediate)
			{
				this.interactingAgent.melee.meleeContainerMovement.RotateToObjectTr(this.go);
				float z = this.interactingAgent.melee.tr.eulerAngles.z;
				this.interactingAgent.tr.eulerAngles = new Vector3(this.interactingAgent.tr.eulerAngles.x, this.interactingAgent.tr.eulerAngles.y, z);
				this.interactingAgent.playerDir = this.interactingAgent.movement.FindAngle8Dir(z);
			}
			this.interactingAgent.interactionHelper.interactingFar = false;
			this.interactingAgent.interactionHelper.interactingCounter = false;
			this.interactingAgent = null;
		}
		if (this.playfieldObjectReal != null)
		{
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this.playfieldObjectReal);
		}
		this.objectSprite.RefreshRenderer();
	}

	private IEnumerator StopInteraction2()
	{
		yield return new WaitForSeconds(0.1f);
		Agent agent = (Agent)this;
		agent.agentHitboxScript.MustRefresh();
		agent.objectSprite.RefreshRenderer();
		yield break;
	}

	public void EnableNetworkTransform(bool doEnable, Agent myClient)
	{
		if (this.gc.multiplayerMode)
		{
			this.networkRigidbody.enabled = true;
			if (!this.gc.serverPlayer)
			{
				if (doEnable || (this.isAgent && this.oma.networkTransformOff))
				{
					this.networkRigidbody.networkTransformOff = false;
				}
				else
				{
					this.networkRigidbody.networkTransformOff = true;
				}
			}
			if (doEnable || (!this.gc.serverPlayer && this.isAgent && this.oma.networkTransformOff))
			{
				if (!this.isAgent || this.playfieldObjectAgent.isPlayer == 0)
				{
					this.networkRigidbody.syncDirection = SyncDirection.ServerToClient;
					if (this.gc.serverPlayer && this.networkIdentity.connectionToClient != null)
					{
						this.networkIdentity.RemoveClientAuthority();
					}
					if (this.gc.multiplayerLogs)
					{
						Debug.LogError(string.Concat(new string[]
						{
							"CC-EnableNetworkTransform-C: ",
							(this != null) ? this.ToString() : null,
							" - ",
							this.networkRigidbody.syncDirection.ToString(),
							" - ",
							this.rb.isKinematic.ToString(),
							" - ",
							this.networkRigidbody.isOwned.ToString()
						}));
						return;
					}
				}
			}
			else
			{
				this.networkRigidbody.syncDirection = SyncDirection.ClientToServer;
				if (this.gc.serverPlayer)
				{
					if (myClient != null)
					{
						this.networkIdentity.AssignClientAuthority(myClient.networkIdentity.connectionToClient);
					}
					else if (this.networkIdentity.connectionToClient != null)
					{
						this.networkIdentity.RemoveClientAuthority();
					}
				}
				if (this.gc.multiplayerLogs)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"CC-EnableNetworkTransform-D: ",
						(this != null) ? this.ToString() : null,
						" - ",
						this.networkRigidbody.syncDirection.ToString(),
						" - ",
						this.rb.isKinematic.ToString(),
						" - ",
						this.networkRigidbody.isOwned.ToString()
					}));
				}
			}
		}
	}

	private IEnumerator StopTickEndShakes()
	{
		this.tickEndShakes = false;
		yield return null;
		yield return null;
		yield return null;
		this.tickEndShakes = true;
		yield break;
	}

	public void TickEndAftermath(Agent myAgent, int myDamage, Agent bulletAgent, Bullet myBullet, Quaternion myTickEndRotation)
	{
		if (!myAgent.justDied)
		{
			Agent agent = null;
			if (bulletAgent.isPlayer > 0)
			{
				agent = bulletAgent;
			}
			else if (myAgent.isPlayer > 0)
			{
				agent = myAgent;
			}
			if (myAgent != null && this.tickEndShakes)
			{
				if (myDamage >= 10)
				{
					this.gc.ScreenShake(0.2f, 80f, myAgent.tr.position, agent);
					this.gc.FreezeFrames(1);
				}
				else if (myAgent.isPlayer > 0 && myAgent.localPlayer)
				{
					this.gc.ScreenShake(0.2f, 80f, myAgent.tr.position, agent);
					this.gc.FreezeFrames(1);
				}
			}
			if (!this.tickEndDamageFromClient && !myAgent.statusEffects.hasTrait("KnockbackLess2"))
			{
				myAgent.movement.KnockBackBullet(myTickEndRotation, (float)(myDamage * 10), false, myBullet);
			}
		}
		else if (myAgent.isPlayer > 0 || bulletAgent.isPlayer > 0)
		{
			if (myAgent.localPlayer || bulletAgent.localPlayer)
			{
				this.gc.ScreenShake(0.25f, 160f, myAgent.tr.position, bulletAgent);
				this.gc.FreezeFrames(2);
			}
			myAgent.rb.velocity = Vector2.zero;
			myAgent.rb.angularVelocity = 0f;
			if (!this.tickEndDamageFromClient && !myAgent.statusEffects.hasTrait("KnockbackLess2"))
			{
				myAgent.movement.KnockBackBullet(myTickEndRotation, (float)(myDamage * 20), false, myBullet);
			}
		}
		base.StartCoroutine(this.StopTickEndShakes());
	}

	public void TickEndDamage()
	{
		if (this.tickEndDamage > 0)
		{
			if (this.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)this;
				agent.statusEffects.ChangeHealth((float)(-(float)this.tickEndDamage), this.tickEndObject);
				this.tickEndBullet.agent != null;
				if (this.tickEndBullet.agent != null && !this.gc.serverPlayer && (this.tickEndBullet.agent.localPlayer || this.tickEndBullet.agent.mindControlAgent == this.gc.playerAgent) && !agent.localPlayer && this.tickEndBullet.dirHelper != null)
				{
					this.tickEndBullet.agent.objectMultPlayfield.TempDisableNetworkTransform(agent);
					Quaternion localRotation = this.tickEndBullet.dirHelper.localRotation;
					this.tickEndBullet.dirHelper.localPosition = Vector3.zero;
					this.tickEndBullet.dirHelper.localPosition = new Vector3(0f, 10f, 0f);
					Vector3 position = this.tickEndBullet.dirHelper.position;
					this.tickEndBullet.dirHelper.localPosition = Vector3.zero;
					int num;
					if (agent.statusEffects.hasTrait("KnockbackLess2"))
					{
						num = 0;
					}
					else if (!agent.justDied)
					{
						num = this.tickEndDamage * 10;
					}
					else
					{
						num = this.tickEndDamage * 20;
					}
					if (this.tickEndBullet.agent.localPlayer)
					{
						this.tickEndBullet.agent.objectMult.CmdBulletHitAgentTickEnd(agent.objectNetID, this.tickEndBullet.bulletNetID, this.tickEndDamage, position, num, agent.tr.position);
					}
					else
					{
						this.gc.playerAgent.objectMult.CmdBulletHitAgentTickEndNPC(this.tickEndBullet.agent.objectNetID, agent.objectNetID, this.tickEndBullet.bulletNetID, this.tickEndDamage, position, num, agent.tr.position);
					}
				}
				if (this.tickEndShakes && this.tickEndBullet.tr != null)
				{
					if (agent.tickEndDamage < 10)
					{
						if (agent.inhuman || agent.mechFilled || agent.mechEmpty)
						{
							this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellow", agent.tr.position, this.tickEndBullet.tr.eulerAngles.z);
						}
						else
						{
							this.gc.spawnerMain.SpawnParticleEffect("BloodHit", agent.tr.position, this.tickEndBullet.tr.eulerAngles.z);
						}
					}
					else if (agent.tickEndDamage < 15)
					{
						if (agent.inhuman || agent.mechFilled || agent.mechEmpty)
						{
							this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellowMed", agent.tr.position, this.tickEndBullet.tr.eulerAngles.z);
						}
						else
						{
							this.gc.spawnerMain.SpawnParticleEffect("BloodHitMed", agent.tr.position, this.tickEndBullet.tr.eulerAngles.z);
						}
					}
					else if (agent.inhuman || agent.mechFilled || agent.mechEmpty)
					{
						this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellowLarge", agent.tr.position, this.tickEndBullet.tr.eulerAngles.z);
					}
					else
					{
						this.gc.spawnerMain.SpawnParticleEffect("BloodHitLarge", agent.tr.position, this.tickEndBullet.tr.eulerAngles.z);
					}
				}
				this.TickEndAftermath(agent, this.tickEndDamage, this.tickEndBullet.agent, this.tickEndBullet, this.tickEndRotation);
				this.tickEndDamage = 0;
				this.tickEndObject = null;
			}
			else if (this.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal = (ObjectReal)this;
				if (!objectReal.damageAccumulates)
				{
					objectReal.DamagedObject(this.tickEndObject, (float)this.tickEndDamage);
					if (objectReal.damageTotal >= (float)objectReal.damageThreshold && !objectReal.dontDestroyImmediateOnClient)
					{
						this.DestroyMe();
					}
				}
				else
				{
					this.objectSprite.Flash();
					objectReal.damageTotal += (float)this.tickEndDamage;
					objectReal.DamagedObject(this.tickEndObject, objectReal.damageTotal);
					if ((float)this.tickEndDamage + objectReal.damageTotal >= (float)objectReal.damageThreshold && !objectReal.dontDestroyImmediateOnClient)
					{
						this.DestroyMe();
					}
				}
				if (this.tickEndObject.isBullet)
				{
					this.gc.OwnCheck(this.tickEndObject.GetComponent<Bullet>().agent, objectReal.gameObject, "Normal", 1);
				}
				this.tickEndDamage = 0;
				this.tickEndObject = null;
			}
		}
		if (this.shotgunHitsThisTick)
		{
			this.gc.OwnCheck(this.tickEndBullet.agent, this.go, "Normal", 1);
			this.shotgunHitsThisTick = false;
			ObjectReal objectReal2 = (ObjectReal)this;
			if (!objectReal2.damageAccumulates)
			{
				if (objectReal2.damageImmediateOnClient)
				{
					objectReal2.DamagedObject(this.tickEndObject, objectReal2.damageTotal);
				}
				if (objectReal2.damageTotal >= (float)objectReal2.damageThreshold && !objectReal2.dontDestroyImmediateOnClient)
				{
					this.gc.ScreenShake(0.2f, 80f, this.tickEndBullet.agent.tr.position, this.tickEndBullet.agent);
					this.gc.FreezeFrames(1);
					this.DestroyMe();
				}
			}
			else
			{
				if (objectReal2.damageImmediateOnClient)
				{
					objectReal2.DamagedObject(this.tickEndObject, objectReal2.damageTotal);
				}
				if ((float)this.damageThisTick + objectReal2.damageTotal >= (float)objectReal2.damageThreshold && !objectReal2.dontDestroyImmediateOnClient)
				{
					this.gc.ScreenShake(0.2f, 80f, this.tickEndBullet.agent.tr.position, this.tickEndBullet.agent);
					this.gc.FreezeFrames(1);
					this.DestroyMe();
				}
			}
		}
		this.damageThisTick = 0;
	}

	public virtual void FakeSetActive()
	{
		this.fakeActive = true;
	}

	public virtual void FakeSetInactive()
	{
		this.fakeActive = false;
	}
}
