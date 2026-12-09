using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
using Mirror;
using Pathfinding;
using UnityEngine;

public class ObjectReal : PlayfieldObject
{
	public int objectRealID;

	public int chestID;

	public bool streamingModified;

	public bool streamingChunkLoaded;

	public string prefabName;

	public Vector2 originalBoxColliderSize;

	public Vector2 originalBoxColliderOffset;

	public bool originalBoxColliderActive;

	public Vector2 originalSpriteBoxColliderSize;

	public Vector2 originalSpriteBoxColliderOffset;

	public bool originalSpriteBoxColliderActive;

	public Vector3 originalObjectSpritePosition;

	public int originalLayer;

	public string originalTag;

	public int originalSpriteLayer;

	public string originalSpriteTag;

	public bool fireDoesntDestroy;

	public bool fireDoesntDamage;

	public bool removeClientVersion;

	public bool dontDestroyImmediateOnClient;

	public bool damageImmediateOnClient;

	public bool canStartFireInObject;

	public bool hasHitbox;

	public bool setInitialActiveness;

	public bool needsObjectCollideStay;

	public bool hasUpdate;

	public bool hasLateUpdate;

	public bool beingAttacked;

	public bool destroyingDisappear;

	public bool needsParticleStoppingPoint;

	public Vector3 particleStoppingPoint;

	public bool destroyedSimpleObject;

	public bool objectWall;

	public bool noDestroyEffects;

	public bool movingObject;

	public bool objectBeingThrown;

	public bool electronic;

	public bool canChargeRobot;

	public bool canExplosiveStimulate;

	public bool canSpill = true;

	public bool usable;

	public bool plantable;

	public bool destroyableForQuest;

	public bool OnFloor;

	public bool OnFloorCanCommandWalk;

	public bool noInterest;

	public bool noWreckage;

	public bool noShadow;

	public bool innerHelperObject;

	public bool faceAwayFromWalls;

	public bool faceAwayFromWallsFlipEW;

	public bool shiftTowardWalls;

	public bool shiftTowardWallsExclusive;

	public bool fourDirection;

	public float shiftAmountN = 99f;

	public float shiftAmountS = 99f;

	public float shiftAmountEW = 99f;

	public bool destroyIfBetweenWalls;

	public bool needsHitBox;

	public bool animates;

	public int maxCount = 999999;

	public bool startedFlashing;

	public string chestType;

	public bool lookedInChest;

	public bool noBrokenSprite;

	public bool noDestroySound;

	public bool noDamageSound;

	public bool noDamageNoise;

	public string specialDestroySound;

	public string specialDamageSound;

	public string specialDestroySoundAddition;

	public bool allowedToSteal;

	public bool attachedToWall;

	public bool pickUppable;

	public bool notInOriginalLocation;

	public Agent tossedBy;

	public bool customShadow;

	public bool customShadowLate;

	public bool tookTreasure;

	public bool modifiedChestStreaming;

	public bool spawnedShadow;

	public bool activeObjectRogueVision;

	public bool aimAtObject;

	public bool attractAutoAim;

	public bool dontAttractMelee;

	public bool objectSpriteNotActive;

	public bool usingObjectColliderChild;

	public bool alwaysVisibleRogueVision;

	public bool dangerousAttackable;

	public bool damageOnTouch;

	public bool chargeSpecialDestroy;

	public bool tempCanOwnCheck;

	public bool simulatedRb;

	public bool isMovieScreen;

	public bool powerBoxShutDown;

	public bool onShadowLayer;

	public bool onPrisonEdge;

	public bool breakForAthleteQuest;

	public bool noMetallicSound;

	public bool noOwnCheck;

	public bool failedUseObject;

	public bool wasSwitch;

	public bool hackExploding;

	public bool didStart;

	public bool didStartOnce;

	public bool isDoor;

	public bool isWindow;

	public bool vendingMachine;

	public int fireDamage;

	public bool destroying;

	public bool justDamaged;

	public bool collidersDontDisappear;

	public bool collidersDontDisappearActiveObject;

	public Agent usedQuestObject;

	public Quest destroyForQuest;

	public Quest useForQuest;

	public bool noStrikesIfDestroyed;

	public bool noStrikesIfHit;

	public bool cantBeDestroyed;

	public bool strikeOnHit;

	public bool spawningStreamingObjectReal;

	public int chestMoneyTier;

	public bool playerAdded;

	public int noiseHitVol = 1;

	public Explosion damagerExplosion;

	public ParticleEffect attachedParticleEffect;

	public Agent lastHitByAgent;

	public Animator animator;

	public bool hasAnimator;

	public tk2dSpriteAnimator tk2dAnimator;

	public tk2dSprite objectShadow;

	public tk2dSprite objectShadowCustom;

	public Agent objectAgent;

	public bool hasObjectAgent;

	public PlayfieldObject dangerHelper;

	public PlayfieldObject pathingHelper;

	public bool activeObject;

	public ParticleSystem myParticleSystem;

	public tk2dSprite attachmentImage;

	public LightSprite lightSprite;

	public string itemObjectStatusEffect;

	public Agent agentHiding;

	public Agent fireAgent;

	public TileData curTileData;

	public Material objectShadowMaterial;

	public Material objectShadowCustomMaterial;

	public string objectType;

	public string colliderSize;

	public string objectRealRealName;

	public string objectRealRealName2;

	public string savedName;

	public List<ObjectSprite> extraSprites = new List<ObjectSprite>();

	public int mult_ID;

	public BoxCollider2D objectCollider;

	public BoxCollider2D objectHitbox;

	public BoxCollider2D extraCollider;

	public MeshRenderer objectMeshRenderer;

	public bool enableWhenSyncVarsAvailable;

	private bool enabledOnce;

	private List<Agent> AgentCollisions = new List<Agent>();

	public List<ObjectReal> potentialTraps = new List<ObjectReal>();

	public List<string> potentialTrapTypes = new List<string>();

	public string direction
	{
		get
		{
			return this.ora.convertIntToDirection(this.ora.direction);
		}
		set
		{
			this.ora.direction = this.ora.convertDirectionToInt(value);
		}
	}

	public Vector2 startingBoxColliderSize
	{
		get
		{
			return this.ora.startingBoxColliderSize;
		}
		set
		{
			this.ora.NetworkstartingBoxColliderSize = value;
		}
	}

	public Vector2 startingBoxColliderOffset
	{
		get
		{
			return this.ora.startingBoxColliderOffset;
		}
		set
		{
			this.ora.NetworkstartingBoxColliderOffset = value;
		}
	}

	public Vector2 startingSpriteBoxColliderSize
	{
		get
		{
			return this.ora.startingSpriteBoxColliderSize;
		}
		set
		{
			this.ora.NetworkstartingSpriteBoxColliderSize = value;
		}
	}

	public Vector2 startingSpriteBoxColliderOffset
	{
		get
		{
			return this.ora.startingSpriteBoxColliderOffset;
		}
		set
		{
			this.ora.NetworkstartingSpriteBoxColliderOffset = value;
		}
	}

	public Vector3 startingObjectSpritePosition
	{
		get
		{
			return this.ora.startingObjectSpritePosition;
		}
		set
		{
			this.ora.NetworkstartingObjectSpritePosition = value;
		}
	}

	public bool destroyed
	{
		get
		{
			return this.ora.destroyed;
		}
		set
		{
			this.ora.destroyed = value;
		}
	}

	public bool cantMakeFollowersAttack
	{
		get
		{
			return this.ora.cantMakeFollowersAttack;
		}
		set
		{
			this.ora.cantMakeFollowersAttack = value;
		}
	}

	public int damageThreshold
	{
		get
		{
			return this.ora.damageThreshold;
		}
		set
		{
			this.ora.damageThreshold = value;
		}
	}

	public float damageTotal
	{
		get
		{
			return this.ora.damageTotal;
		}
		set
		{
			this.ora.NetworkdamageTotal = value;
		}
	}

	public uint objectAgentID
	{
		get
		{
			return this.ora.objectAgentID;
		}
		set
		{
			this.ora.NetworkobjectAgentID = value;
		}
	}

	public bool damageAccumulates
	{
		get
		{
			return this.ora.damageAccumulates;
		}
		set
		{
			this.ora.damageAccumulates = value;
		}
	}

	public bool fireProof
	{
		get
		{
			return this.ora.fireProof;
		}
		set
		{
			this.ora.fireProof = value;
		}
	}

	public string startingObjectSprite
	{
		get
		{
			return this.ora.startingObjectSprite;
		}
		set
		{
			this.ora.NetworkstartingObjectSprite = value;
		}
	}

	public uint trapSwitch
	{
		get
		{
			return this.ora.trapSwitch;
		}
		set
		{
			this.ora.NetworktrapSwitch = value;
		}
	}

	public int prisonObject
	{
		get
		{
			return this.ora.prisonObject;
		}
		set
		{
			this.ora.prisonObject = value;
		}
	}

	public bool noLight
	{
		get
		{
			return this.ora.noLight;
		}
		set
		{
			this.ora.noLight = value;
		}
	}

	public int owner
	{
		get
		{
			return this.ora.owner;
		}
		set
		{
			this.ora.owner = value;
		}
	}

	public bool usedObject
	{
		get
		{
			return this.ora.usedObject;
		}
		set
		{
			this.ora.usedObject = value;
		}
	}

	public bool questChest
	{
		get
		{
			return this.ora.questChest;
		}
		set
		{
			this.ora.questChest = value;
		}
	}

	public bool shiftedS
	{
		get
		{
			return this.ora.shiftedS;
		}
		set
		{
			this.ora.shiftedS = value;
		}
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.objectRealID = 0;
		this.chestID = 0;
		this.streamingModified = false;
		this.streamingChunkLoaded = false;
		if (this.direction != "")
		{
			this.direction = "";
		}
		if (this.startingBoxColliderSize != Vector2.zero)
		{
			this.startingBoxColliderSize = Vector2.zero;
		}
		if (this.startingBoxColliderOffset != Vector2.zero)
		{
			this.startingBoxColliderOffset = Vector2.zero;
		}
		if (this.startingSpriteBoxColliderSize != Vector2.zero)
		{
			this.startingSpriteBoxColliderSize = Vector2.zero;
		}
		if (this.startingSpriteBoxColliderOffset != Vector2.zero)
		{
			this.startingSpriteBoxColliderOffset = Vector2.zero;
		}
		if (this.startingObjectSpritePosition != Vector3.zero)
		{
			this.startingObjectSpritePosition = Vector3.zero;
		}
		if (this.destroyed)
		{
			this.destroyed = false;
		}
		if (this.cantMakeFollowersAttack)
		{
			this.cantMakeFollowersAttack = false;
		}
		if (this.damageThreshold != 0)
		{
			this.damageThreshold = 0;
		}
		if (this.damageTotal != 0f)
		{
			this.damageTotal = 0f;
		}
		if (this.objectAgentID != 0U)
		{
			this.objectAgentID = 0U;
		}
		if (!this.damageAccumulates)
		{
			this.damageAccumulates = true;
		}
		if (this.fireProof)
		{
			this.fireProof = false;
		}
		if (this.startingObjectSprite != "")
		{
			this.startingObjectSprite = "";
		}
		if (this.trapSwitch != 0U)
		{
			this.trapSwitch = 0U;
		}
		if (this.prisonObject != 0)
		{
			this.prisonObject = 0;
		}
		if (this.noLight)
		{
			this.noLight = false;
		}
		if (this.owner != 0)
		{
			this.owner = 0;
		}
		if (this.usedObject)
		{
			this.usedObject = false;
		}
		if (this.questChest)
		{
			this.questChest = false;
		}
		if (this.shiftedS)
		{
			this.shiftedS = false;
		}
		this.fireDoesntDestroy = false;
		this.fireDoesntDamage = false;
		this.removeClientVersion = false;
		this.dontDestroyImmediateOnClient = false;
		this.damageImmediateOnClient = false;
		this.canStartFireInObject = false;
		this.setInitialActiveness = false;
		this.needsObjectCollideStay = false;
		this.hasUpdate = false;
		this.hasLateUpdate = false;
		this.beingAttacked = false;
		this.destroyingDisappear = false;
		this.needsParticleStoppingPoint = false;
		this.particleStoppingPoint = Vector3.zero;
		this.destroyedSimpleObject = false;
		this.objectWall = false;
		this.noDestroyEffects = false;
		this.movingObject = false;
		this.objectBeingThrown = false;
		this.electronic = false;
		this.canChargeRobot = false;
		this.canExplosiveStimulate = false;
		this.canSpill = true;
		this.usable = false;
		this.plantable = false;
		this.destroyableForQuest = false;
		this.OnFloor = false;
		this.OnFloorCanCommandWalk = false;
		this.noInterest = false;
		this.noWreckage = false;
		this.noShadow = false;
		this.faceAwayFromWalls = false;
		this.faceAwayFromWallsFlipEW = false;
		this.shiftTowardWalls = false;
		this.shiftTowardWallsExclusive = false;
		this.fourDirection = false;
		this.shiftAmountN = 99f;
		this.shiftAmountS = 99f;
		this.shiftAmountEW = 99f;
		this.destroyIfBetweenWalls = false;
		this.needsHitBox = false;
		this.animates = false;
		this.maxCount = 999999;
		this.startedFlashing = false;
		this.chestType = "";
		this.lookedInChest = false;
		this.noBrokenSprite = false;
		this.noDestroySound = false;
		this.noDamageSound = false;
		this.noDamageNoise = false;
		this.specialDestroySound = "";
		this.specialDamageSound = "";
		this.specialDestroySoundAddition = "";
		this.allowedToSteal = false;
		this.attachedToWall = false;
		this.pickUppable = false;
		this.notInOriginalLocation = false;
		this.tossedBy = null;
		this.customShadow = false;
		this.customShadowLate = false;
		this.tookTreasure = false;
		this.modifiedChestStreaming = false;
		this.spawnedShadow = false;
		this.activeObjectRogueVision = false;
		this.aimAtObject = false;
		this.attractAutoAim = false;
		this.dontAttractMelee = false;
		this.objectSpriteNotActive = false;
		this.usingObjectColliderChild = false;
		this.alwaysVisibleRogueVision = false;
		this.dangerousAttackable = false;
		this.damageOnTouch = false;
		this.chargeSpecialDestroy = false;
		this.tempCanOwnCheck = false;
		this.simulatedRb = false;
		this.isMovieScreen = false;
		this.powerBoxShutDown = false;
		this.onShadowLayer = false;
		this.onPrisonEdge = false;
		this.breakForAthleteQuest = false;
		this.noMetallicSound = false;
		this.noOwnCheck = false;
		this.failedUseObject = false;
		this.wasSwitch = false;
		this.hackExploding = false;
		this.didStart = false;
		this.fireDamage = 0;
		this.destroying = false;
		this.justDamaged = false;
		this.collidersDontDisappear = false;
		this.collidersDontDisappearActiveObject = false;
		this.usedQuestObject = null;
		this.destroyForQuest = null;
		this.useForQuest = null;
		this.noStrikesIfDestroyed = false;
		this.noStrikesIfHit = false;
		this.cantBeDestroyed = false;
		this.strikeOnHit = false;
		this.spawningStreamingObjectReal = false;
		this.chestMoneyTier = 0;
		this.playerAdded = false;
		this.noiseHitVol = 1;
		this.damagerExplosion = null;
		this.attachedParticleEffect = null;
		this.lastHitByAgent = null;
		this.animator = null;
		this.hasAnimator = false;
		this.tk2dAnimator = null;
		this.objectAgent = null;
		this.hasObjectAgent = false;
		this.activeObject = false;
		this.myParticleSystem = null;
		this.itemObjectStatusEffect = "";
		this.agentHiding = null;
		this.fireAgent = null;
		this.curTileData = null;
		this.objectType = "";
		this.colliderSize = "";
		if (!this.gc.streamingWorld)
		{
			this.objectRealRealName = "";
		}
		this.objectRealRealName2 = "";
		this.extraSprites.Clear();
		this.mult_ID = 0;
		this.go.layer = this.originalLayer;
		base.tag = this.originalTag;
		if (this.objectCollider != null)
		{
			this.objectCollider.size = this.originalBoxColliderSize;
			this.objectCollider.offset = this.originalBoxColliderOffset;
			this.objectCollider.enabled = this.originalBoxColliderActive;
		}
		if (this.objectHitbox != null)
		{
			this.objectHitbox.size = this.originalSpriteBoxColliderSize;
			this.objectHitbox.offset = this.originalSpriteBoxColliderOffset;
			this.objectHitbox.enabled = this.originalSpriteBoxColliderActive;
			this.objectHitbox.gameObject.layer = this.originalSpriteLayer;
			this.objectHitbox.tag = this.originalSpriteTag;
		}
		if (this.extraCollider != null)
		{
			this.extraCollider.enabled = false;
			this.extraCollider.gameObject.layer = this.originalLayer;
		}
		if (this.objectMeshRenderer != null)
		{
			this.objectMeshRenderer.enabled = true;
		}
		if (this.objectMultObject != null)
		{
			this.objectMultObject.RevertAllVars();
		}
		this.AgentCollisions.Clear();
		this.potentialTraps.Clear();
		this.potentialTrapTypes.Clear();
		if (this.tr.localScale != Vector3.one)
		{
			this.tr.localScale = Vector3.one;
		}
		if (this.spr != null && this.gc.streamingWorld && this.spr.scale != Vector3.one)
		{
			this.spr.scale = Vector3.one;
		}
		if (this.rb != null)
		{
			this.rb.simulated = true;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		GameController gc = this.gc;
		int objectRealCount = gc.objectRealCount;
		gc.objectRealCount = objectRealCount + 1;
		this.objectRealID = objectRealCount;
		if (!this.gc.loadLevel.settingUpInitialStreamingObjects)
		{
			this.gc.objectRealList.Add(this);
			this.gc.objectRealListWithDestroyed.Add(this);
		}
		this.isObjectReal = true;
		this.damageAccumulates = true;
		base.interactable = true;
		base.functional = true;
		this.objectCollider = base.GetComponent<BoxCollider2D>();
		Transform transform = this.tr.Find("ExtraCollider");
		if (transform != null)
		{
			this.extraCollider = transform.GetComponent<BoxCollider2D>();
		}
		try
		{
			this.objectHitbox = base.transform.GetChild(0).GetComponent<BoxCollider2D>();
		}
		catch
		{
		}
		this.originalLayer = this.go.layer;
		this.originalTag = base.tag;
		if (this.objectCollider != null)
		{
			this.originalBoxColliderSize = this.objectCollider.size;
			this.originalBoxColliderOffset = this.objectCollider.offset;
			this.originalBoxColliderActive = this.objectCollider.enabled;
		}
		if (this.objectHitbox != null)
		{
			this.hasHitbox = true;
			try
			{
				this.objectMeshRenderer = this.objectHitbox.GetComponent<MeshRenderer>();
				if (this.objectHitbox.GetComponent<tk2dSprite>() == null)
				{
					this.objectMeshRenderer = this.objectHitbox.transform.GetChild(0).GetComponent<MeshRenderer>();
				}
			}
			catch
			{
			}
			this.originalSpriteBoxColliderSize = this.objectHitbox.size;
			this.originalSpriteBoxColliderOffset = this.objectHitbox.offset;
			this.originalSpriteBoxColliderActive = this.objectHitbox.enabled;
			this.originalSpriteLayer = this.objectHitbox.gameObject.layer;
			this.originalSpriteTag = this.objectHitbox.tag;
		}
		this.objectMultObject = base.GetComponent<ObjectMultObject>();
		this.playfieldObjectReal = this;
		this.curTileData = this.gc.tileInfo.GetTileData(this.tr.position);
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		GameController gc = this.gc;
		int objectRealCount = gc.objectRealCount;
		gc.objectRealCount = objectRealCount + 1;
		this.objectRealID = objectRealCount;
		this.gc.objectRealList.Add(this);
		this.gc.objectRealListWithDestroyed.Add(this);
		this.curTileData = this.gc.tileInfo.GetTileData(this.tr.position);
		this.activeObject = false;
		this.destroyed = false;
		this.setInitialActiveness = false;
		if (this.objectSprite != null)
		{
			this.objectSprite.RecycleAwake();
		}
		if (this.objectInvDatabase != null)
		{
			this.objectInvDatabase.RecycleAwake();
			this.objectInvDatabase.RecycleStart();
		}
	}

	public void RecycleStart()
	{
		try
		{
			if (this.gc.poolsScene.clientLateEnableObjectLogs)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"RecycleStart: ",
					(this != null) ? this.ToString() : null,
					" - ",
					this.UID.ToString(),
					" - ",
					this.objectNetID.ToString(),
					" - ",
					this.go.activeSelf.ToString(),
					" - ",
					this.didStart.ToString(),
					" - ",
					this.ora.objectName,
					" - ",
					this.ora.startingObjectSprite,
					" - ",
					base.gameObject.activeSelf.ToString()
				}));
			}
		}
		catch
		{
		}
		if (this.go.activeSelf)
		{
			base.StartCoroutine(this.RecycleStart2());
		}
	}

	private IEnumerator RecycleStart2()
	{
		yield return null;
		try
		{
			if (this.gc.poolsScene.clientLateEnableObjectLogs)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"RecycleStart2: ",
					(this != null) ? this.ToString() : null,
					" - ",
					this.UID.ToString(),
					" - ",
					this.objectNetID.ToString(),
					" - ",
					this.go.activeSelf.ToString(),
					" - ",
					this.didStart.ToString(),
					" - ",
					this.ora.objectName,
					" - ",
					this.ora.startingObjectSprite,
					" - ",
					base.gameObject.activeSelf.ToString()
				}));
			}
		}
		catch
		{
		}
		if (!this.didStart)
		{
			this.Start();
			if (this.objectSprite != null)
			{
				this.objectSprite.RecycleStart();
			}
		}
		yield break;
	}

	public void DoStart()
	{
		this.Start();
	}

	private void OnEnable()
	{
		this.gc = GameController.gameController;
		if (this.gc.poolsScene.clientLateEnableObjectLogs)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"ENABLE: ",
				(this != null) ? this.ToString() : null,
				" - ",
				this.UID.ToString(),
				" - ",
				this.objectNetID.ToString(),
				" - ",
				this.go.activeSelf.ToString(),
				" - ",
				this.didStart.ToString(),
				" - ",
				this.ora.objectName,
				" - ",
				this.ora.startingObjectSprite,
				" - ",
				base.gameObject.activeSelf.ToString()
			}));
		}
		if (this.enabledOnce)
		{
			if (!this.gc.serverPlayer && !this.gc.clientControlling && this.gc.levelType != "HomeBase" && base.GetComponent<NetworkIdentity>() != null && !this.gc.poolsScene.IsSimpleObject(base.gameObject) && (base.objectName == "" || base.objectName == null || this.enableWhenSyncVarsAvailable))
			{
				if (this.gc.poolsScene.clientLateEnableObjectLogs)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"DE-ENABLE: ",
						(this != null) ? this.ToString() : null,
						" - ",
						this.UID.ToString(),
						" - ",
						this.objectNetID.ToString(),
						" - ",
						this.go.activeSelf.ToString(),
						" - ",
						this.didStart.ToString(),
						" - ",
						this.ora.objectName,
						" - ",
						this.ora.startingObjectSprite,
						" - ",
						base.gameObject.activeSelf.ToString()
					}));
				}
				base.gameObject.SetActive(false);
				return;
			}
		}
		else
		{
			this.enabledOnce = true;
		}
	}

	private void OnDisable()
	{
		this.gc = GameController.gameController;
		if (this.gc.poolsScene.clientLateEnableObjectLogs)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"ONDISABLE: ",
				(this != null) ? this.ToString() : null,
				" - ",
				this.UID.ToString(),
				" - ",
				this.objectNetID.ToString(),
				" - ",
				this.go.activeSelf.ToString(),
				" - ",
				this.didStart.ToString(),
				" - ",
				this.ora.objectName,
				" - ",
				this.ora.startingObjectSprite,
				" - ",
				base.gameObject.activeSelf.ToString()
			}));
		}
	}

	protected virtual void Start()
	{
		if (this.gc.poolsScene.clientLateEnableObjectLogs)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"Start: ",
				(this != null) ? this.ToString() : null,
				" - ",
				this.UID.ToString(),
				" - ",
				this.objectNetID.ToString(),
				" - ",
				this.go.activeSelf.ToString(),
				" - ",
				this.didStart.ToString(),
				" - ",
				this.ora.objectName,
				" - ",
				this.ora.startingObjectSprite,
				" - ",
				base.gameObject.activeSelf.ToString()
			}));
		}
		this.didStart = true;
		this.didStartOnce = true;
		this.originalLocation = this.tr.position;
		this.curPosition = this.tr.position;
		if (this.gc.multiplayerMode && base.GetComponent<NetworkIdentity>() != null)
		{
			this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
		}
		this.playfieldObjectType = "ObjectReal";
		this.mainGUI = this.gc.mainGUI;
		this.worldSpaceGUI = this.gc.worldSpaceGUI;
		if (this.hasUpdate)
		{
			this.gc.objectRealListUpdate.Add(this);
		}
		if (this.animates)
		{
			this.gc.objectRealListAnimatedSprite.Add(this);
		}
		if (this.hasLateUpdate)
		{
			this.gc.objectRealListLateUpdate.Add(this);
		}
		this.animator = base.GetComponent<Animator>();
		if (this.animator != null)
		{
			this.hasAnimator = true;
			this.animator.enabled = false;
			this.gc.objectRealListAnimator.Add(this);
		}
		if (this.objectSprite != null)
		{
			this.tk2dAnimator = this.objectSprite.GetComponent<tk2dSpriteAnimator>();
		}
		this.objectInvDatabase = base.GetComponent<InvDatabase>();
		if (this.objectInvDatabase != null)
		{
			GameController gc = this.gc;
			int chestCount = gc.chestCount;
			gc.chestCount = chestCount + 1;
			this.chestID = chestCount;
			this.gc.chestDic.Add(this.chestID, this);
			this.gc.chestList.Add(this);
		}
		if (!this.gc.streamingWorld || this.objectRealRealName == "")
		{
			this.objectRealRealName = this.gc.nameDB.GetName(base.objectName, "Object");
			this.description = this.gc.nameDB.GetName(base.objectName, "Description");
		}
		this.objectRealRealName2 = null;
		this.destroyForQuest = null;
		this.useForQuest = null;
		if (!this.removeClientVersion && (!this.gc.streamingWorld || this.gc.serverPlayer || !this.destroyed))
		{
			this.gc.spawnerMain.SetLighting(this);
		}
		if (this.spr != null && !this.destroyed && this.go.activeSelf)
		{
			base.StartCoroutine(this.RefreshShaderAtStart());
		}
		if (this.spr != null && !this.OnFloor && !this.destroyed && this.go.activeSelf)
		{
			base.StartCoroutine(this.SpawnShadow());
		}
		this.curTileData.solidObject = true;
		if (this.OnFloor && this.gc.serverPlayer && (this.curTileData.hole || this.curTileData.conveyorBelt || this.curTileData.water))
		{
			this.RemoveMe();
		}
		if (this.notRealObject)
		{
			this.curTileData.solidObject = false;
			this.curTileData.notRealObject = true;
		}
		if (this.simpleObject && this.gc.serverPlayer)
		{
			this.gc.tileInfo.simpleObjects.Add(base.objectName);
			this.gc.tileInfo.simpleObjectPositions.Add(this.originalLocation);
		}
		if (this.spawningStreamingObjectReal)
		{
			this.gc.poolsScene.streamingChunkObjectRealList.Add(this);
			this.spawningStreamingObjectReal = false;
		}
		if (!this.gc.serverPlayer)
		{
			if (this.objectCollider != null)
			{
				if (this.startingBoxColliderSize != Vector2.zero)
				{
					this.objectCollider.size = this.startingBoxColliderSize;
				}
				this.objectCollider.offset = this.startingBoxColliderOffset;
			}
			if (this.objectHitbox != null)
			{
				if (this.startingSpriteBoxColliderSize != Vector2.zero)
				{
					this.objectHitbox.size = this.startingSpriteBoxColliderSize;
				}
				this.objectHitbox.offset = this.startingSpriteBoxColliderOffset;
			}
			if (this.objectSprite != null)
			{
				this.objectSprite.transform.localPosition = new Vector3(this.startingObjectSpritePosition.x, this.startingObjectSpritePosition.y, -1E-06f);
			}
			if (this.destroyed)
			{
				base.StartCoroutine(this.DestroyObjectExtrasLate());
			}
			if (this.startingObjectSprite != "" && this.startingObjectSprite != null && !this.destroyed && !this.simpleObject)
			{
				this.SetObjectSprite(this.startingObjectSprite);
			}
			if (this.objectAgentID != 0U)
			{
				GameObject objectFromNetID = this.gc.GetObjectFromNetID(this.objectAgentID);
				if (objectFromNetID != null)
				{
					this.objectAgent = objectFromNetID.GetComponent<Agent>();
					this.hasObjectAgent = true;
					base.StartCoroutine(this.SpawnObjectAgent2(this.objectAgent));
					this.objectAgent.assignedObjectReal = this;
				}
			}
			if (this.gc.challenges.Contains("RogueVision") && (!this.gc.playerAgent.movement.HasLOSObject360(this) || this.destroyed) && base.objectName != "Door" && base.objectName != "Window" && base.objectName != "Shelf")
			{
				base.StartCoroutine(this.TurnOffLightReal());
				base.StartCoroutine(this.TurnOffLightTemp());
			}
			if ((this.gc.loadCompleteEarly || (this.gc.levelType == "HomeBase" && !this.gc.streamingWorldController.settingUpPools)) && this.graphUpdateScene != null && this.graphUpdateScene.enabled)
			{
				this.graphUpdateScene.Apply();
			}
			if (this.gc.streamingWorld && this.destroyed)
			{
				bool flag = true;
				if (this.gc.streamingWorldController.curWorldChunk != null && this.gc.streamingWorldController.curWorldChunk.spawnedOnce)
				{
					flag = false;
				}
				if (flag)
				{
					this.gc.spawnerMain.SpawnWreckagePileObject(this.tr.position, base.objectName, false);
				}
			}
		}
		else if (this.gc.streamingWorld && this.destroyed)
		{
			base.StartCoroutine(this.DestroyObjectExtrasLate());
		}
		this.curPosition = this.tr.position;
		base.SpawnNewMapMarker();
	}

	private IEnumerator TurnOffLightReal()
	{
		while (this.lightReal == null)
		{
			yield return null;
		}
		this.lightReal.gameObject.SetActive(false);
		yield break;
	}

	private IEnumerator TurnOffLightTemp()
	{
		while (this.lightTemp == null)
		{
			yield return null;
		}
		this.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = false;
		yield break;
	}

	public IEnumerator DestroyObjectExtrasLate()
	{
		yield return null;
		if (this.gc.streamingWorld)
		{
			while (this.gc.streamingWorldController.spawningScatteredObjects)
			{
				yield return null;
			}
		}
		base.DestroyObjectExtras();
		yield break;
	}

	private void OnCollisionEnter2D(Collision2D other)
	{
		if (!this.usingObjectColliderChild)
		{
			this.CollisionEnter(other.collider, false);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (this.danger == null && !this.usingObjectColliderChild)
		{
			this.CollisionEnter(other, true);
		}
	}

	public void CollisionEnter(Collider2D collider2D, bool isTrigger)
	{
		if (collider2D.CompareTag("Agent"))
		{
			Agent component = collider2D.GetComponent<Agent>();
			if (this.gc.multiplayerMode)
			{
				if (component.oma.mindControlled)
				{
					if (component.mindControlAgent != null && !component.mindControlAgent.localPlayer)
					{
						return;
					}
				}
				else
				{
					if (this.gc.serverPlayer && component.isPlayer != 0 && !component.localPlayer)
					{
						return;
					}
					if (!this.gc.serverPlayer && !component.localPlayer)
					{
						return;
					}
				}
			}
			if (!this.AgentCollisions.Contains(component) && (!this.OnFloor || (!component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.jumped)))
			{
				this.ObjectCollide(component, isTrigger);
				this.AgentCollisions.Add(component);
				base.StartCoroutine(this.AgentCollisionTimer(component));
				return;
			}
		}
		else if (collider2D.CompareTag("ItemImage"))
		{
			if (this.gc.multiplayerMode && !this.gc.serverPlayer)
			{
				return;
			}
			Item component2 = collider2D.transform.parent.GetComponent<Item>();
			this.ObjectCollide(component2, isTrigger);
			return;
		}
		else if (this.movingObject)
		{
			if (collider2D.CompareTag("Wall"))
			{
				this.ObjectCollideWall(collider2D.gameObject, isTrigger);
				return;
			}
			if (collider2D.CompareTag("ObjectRealSprite"))
			{
				ObjectReal objectReal;
				if (collider2D.name.Contains("ExtraSprite"))
				{
					objectReal = collider2D.transform.parent.transform.parent.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = collider2D.transform.parent.GetComponent<ObjectReal>();
				}
				if (this.gc.multiplayerMode && !this.gc.serverPlayer)
				{
					return;
				}
				if (objectReal != this)
				{
					this.ObjectCollide(objectReal, isTrigger);
				}
			}
		}
	}

	private IEnumerator AgentCollisionTimer(Agent myAgent)
	{
		yield return new WaitForSeconds(0.05f);
		this.AgentCollisions.Remove(myAgent);
		yield break;
	}

	private void OnCollisionStay2D(Collision2D other)
	{
		if (this.needsObjectCollideStay && !this.usingObjectColliderChild)
		{
			this.CollisionStay(other.collider, false);
		}
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (this.needsObjectCollideStay && this.danger == null && !this.usingObjectColliderChild)
		{
			this.CollisionStay(other, true);
		}
	}

	public void CollisionStay(Collider2D collider2D, bool isTrigger)
	{
		if (collider2D.CompareTag("Agent"))
		{
			Agent component = collider2D.GetComponent<Agent>();
			if (!this.OnFloor || (!component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.jumped))
			{
				this.ObjectCollideStay(component, isTrigger);
			}
		}
	}

	private void OnCollisionExit2D(Collision2D other)
	{
		if (this.needsObjectCollideStay && !this.usingObjectColliderChild)
		{
			this.CollisionExit(other.collider, false);
		}
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (this.needsObjectCollideStay && this.danger == null && !this.usingObjectColliderChild)
		{
			this.CollisionExit(other, true);
		}
	}

	public void CollisionExit(Collider2D collider2D, bool isTrigger)
	{
		if (collider2D.CompareTag("Agent"))
		{
			Agent component = collider2D.GetComponent<Agent>();
			if (!this.OnFloor || (!component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.jumped))
			{
				this.ObjectExit(component, isTrigger);
			}
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		return false;
	}

	public virtual void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
	}

	public virtual void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
	}

	public virtual void ObjectExit(PlayfieldObject collidingObject, bool isTrigger)
	{
	}

	public virtual void ObjectCollideWall(GameObject collidingObject, bool isTrigger)
	{
	}

	public virtual void Trap(Agent myAgent)
	{
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (myAction == "MakeNonFunctional")
		{
			this.MakeNonFunctional(null);
			this.noMoreObjectActions = true;
			return;
		}
		if (myAction == "MakeFunctional")
		{
			this.MakeFunctional();
			this.noMoreObjectActions = true;
			return;
		}
		if (myAction == "LaptopHack")
		{
			this.LaptopHack(causerAgent);
			this.noMoreObjectActions = true;
			return;
		}
		if (myAction == "HackingToolHack")
		{
			this.HackingToolHack(causerAgent);
			this.noMoreObjectActions = true;
			return;
		}
		if (myAction == "HackExplode")
		{
			this.HackExplode(causerAgent);
			this.noMoreObjectActions = true;
			return;
		}
		if (!(myAction == "CollectPart"))
		{
			return;
		}
		this.CollectPart();
	}

	public void LaptopHack(Agent agent)
	{
		if (agent.gc.serverPlayer)
		{
			if (!agent.oma.superSpecialAbility && !agent.statusEffects.hasTrait("HackingMakesNoSound") && !agent.gc.oneTimeVersion)
			{
				if (!agent.statusEffects.hasTrait("OperateSecretly"))
				{
					base.StartCoroutine(this.HackOwnCheck());
				}
				if (agent.gc.percentChance(50))
				{
					this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, agent, "Normal", agent);
					this.gc.audioHandler.Play(this, "Hack");
					this.SpawnParticleEffect("Hack", this.tr.position);
					this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
					this.gc.OwnCheck(agent, this.go, "Normal", 0);
					return;
				}
			}
		}
		else
		{
			agent.objectMult.ObjectAction(this.objectNetID, "LaptopHack");
		}
	}

	public void HackingToolHack(Agent agent)
	{
		if (agent.gc.serverPlayer)
		{
			if (!agent.statusEffects.hasTrait("OperateSecretly"))
			{
				base.StartCoroutine(this.HackOwnCheck());
				return;
			}
		}
		else
		{
			agent.objectMult.ObjectAction(this.objectNetID, "HackingToolHack");
		}
	}

	public virtual void CollectPart()
	{
		this.gc.audioHandler.Play(this.interactingAgent, "SelectItem");
		if (this.gc.serverPlayer)
		{
			this.MakeNonFunctional(this.interactingAgent);
			this.gc.spawnerMain.SpawnStatusText(this.interactingAgent, "ItemPickup", "ShipPart", "Interface");
			return;
		}
		base.functional = false;
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "CollectPart");
	}

	public virtual bool CollectedPart()
	{
		return false;
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		this.playerInvDatabase = agent.GetComponent<InvDatabase>();
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		this.playerInvDatabase = agent.GetComponent<InvDatabase>();
	}

	public override void Damage(PlayfieldObject damagerObject)
	{
		this.Damage(damagerObject, false);
	}

	public override void Damage(PlayfieldObject damagerObject, bool fromClient)
	{
		base.Damage(damagerObject, fromClient);
		int num = base.FindDamage(damagerObject, false, fromClient);
		if (num != 9999)
		{
			if (this.simpleObject && this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer)
				{
					this.gc.playerAgent.objectMult.RpcDamageSimpleObject(this.tr.position, num);
				}
				else
				{
					this.gc.playerAgent.objectMult.CmdDamageSimpleObject(this.tr.position, num);
				}
			}
			if (!this.damageAccumulates && !fromClient)
			{
				if (this.gc.serverPlayer)
				{
					this.DamagedObject(damagerObject, (float)num);
				}
				if (!this.gc.serverPlayer && this.lastHitByAgent != null && (this.lastHitByAgent.localPlayer || this.lastHitByAgent.mindControlAgent == this.gc.playerAgent))
				{
					if (this.lastHitByAgent.localPlayer)
					{
						this.lastHitByAgent.objectMult.CmdDamageObject(this.objectNetID, num);
					}
					else
					{
						this.gc.playerAgent.objectMult.CmdDamageObjectNPC(this.lastHitByAgent.objectNetID, this.objectNetID, num);
					}
					if (this.damageImmediateOnClient)
					{
						this.DamagedObject(damagerObject, this.damageTotal);
					}
					if (num >= this.damageThreshold && !this.dontDestroyImmediateOnClient && !this.cantBeDestroyed)
					{
						this.DestroyMe();
						return;
					}
				}
			}
			else
			{
				if (num > 0)
				{
					if (damagerObject.bulletType == bulletStatus.GhostBlaster)
					{
						this.objectSprite.Flash("GhostBlaster");
					}
					else if (this.damageAccumulates)
					{
						this.objectSprite.Flash();
					}
				}
				if (!fromClient)
				{
					if (this.gc.serverPlayer)
					{
						this.damageTotal += (float)num;
						this.DamagedObject(damagerObject, this.damageTotal);
					}
					if (!this.gc.serverPlayer && this.lastHitByAgent != null && (this.lastHitByAgent.localPlayer || this.lastHitByAgent.mindControlAgent == this.gc.playerAgent))
					{
						this.damageThisTick += num;
						if (this.lastHitByAgent.localPlayer)
						{
							this.lastHitByAgent.objectMult.CmdDamageObject(this.objectNetID, num);
						}
						else
						{
							this.gc.playerAgent.objectMult.CmdDamageObjectNPC(this.lastHitByAgent.objectNetID, this.objectNetID, num);
						}
						if (this.damageImmediateOnClient)
						{
							this.DamagedObject(damagerObject, (float)num);
						}
						if ((float)num + this.damageTotal >= (float)this.damageThreshold && !this.dontDestroyImmediateOnClient)
						{
							this.DestroyMe(damagerObject);
						}
					}
				}
			}
		}
	}

	public IEnumerator JustDamaged()
	{
		this.justDamaged = true;
		yield return null;
		this.justDamaged = false;
		yield break;
	}

	public virtual void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
	}

	public override void DestroyMe()
	{
		if (!this.destroying)
		{
			this.DestroyMe(null);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			base.StartCoroutine(this.DestroyMe2(damagerObject));
		}
	}

	public void DestroyMeGeneric(PlayfieldObject damagerObject, Agent causerAgent)
	{
		this.Damage(damagerObject);
		if (this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnNoise(base.FindDamageNoisePos(this.tr.position), (float)this.noiseHitVol, null, "Normal", causerAgent);
		}
		if (causerAgent != null)
		{
			this.gc.OwnCheck(causerAgent, this.go, "Normal", 0);
			this.gc.ScreenShake(0.2f, 80f, this.tr.position, causerAgent);
		}
	}

	public IEnumerator DestroyMe2(PlayfieldObject damagerObject)
	{
		this.destroying = true;
		if (this.animator != null)
		{
			this.StopAnim();
		}
		this.objectSprite.Flash();
		this.go.layer = 1;
		if (base.objectName == "Door")
		{
			Door door = (Door)this;
			if ((door.wasLocked || door.doorType == "DoorNoEntry") && door.outsideDoor)
			{
				this.graphUpdateScene.setTag = 8;
			}
			else
			{
				this.graphUpdateScene.setTag = 0;
			}
		}
		else if (base.objectName == "Window")
		{
			this.graphUpdateScene.modifyTag = true;
			this.graphUpdateScene.setTag = 8;
		}
		else
		{
			this.graphUpdateScene.setTag = 0;
		}
		if (this.graphUpdateScene.GetBounds().size != Vector3.zero)
		{
			this.graphUpdateScene.Apply();
		}
		if (this.extraCollider != null)
		{
			GraphUpdateScene component = this.extraCollider.GetComponent<GraphUpdateScene>();
			component.gameObject.layer = 1;
			component.Apply();
		}
		if (this.destroyForQuest != null && this.gc.serverPlayer && this.lastHitByAgent != null && this.lastHitByAgent.isPlayer > 0)
		{
			try
			{
				this.destroyForQuest.playerTally[this.lastHitByAgent.isPlayer - 1]++;
			}
			catch
			{
			}
		}
		if (this.specialDestroySound != "" && this.specialDestroySound != null && !this.destroyingDisappear)
		{
			this.gc.audioHandler.Play(this, this.specialDestroySound);
		}
		else if (!this.noDestroySound && !this.destroyingDisappear)
		{
			this.gc.audioHandler.Play(this, "ObjectDestroy");
		}
		if (this.specialDestroySoundAddition != "" && this.specialDestroySoundAddition != null)
		{
			this.gc.audioHandler.Play(this, this.specialDestroySoundAddition);
		}
		yield return new WaitForSeconds(0.05f);
		if (this.objectInvDatabase != null && this.canSpill && this.gc.serverPlayer)
		{
			foreach (InvItem invItem in this.objectInvDatabase.InvItemList)
			{
				if (invItem.invItemName != null && invItem.doSpill)
				{
					Item item = this.gc.spawnerMain.SpillItem(base.transform.position, invItem);
					string text = "Spill: ";
					string text2 = ((this != null) ? this.ToString() : null);
					string text3 = " - ";
					Item item2 = item;
					Debug.Log(text + text2 + text3 + ((item2 != null) ? item2.ToString() : null));
					item.SetCantPickUp(false);
					item.containerExplosion = this.damagerExplosion;
					item.startingChunk = base.startingChunk;
					item.startingSector = base.startingSector;
					if (invItem.canHaveStartingOwner)
					{
						item.startingOwner = this.owner;
					}
					item.source = this;
				}
			}
			this.objectInvDatabase.DestroyAllItems();
		}
		if (!this.noWreckage && !this.notRealObject && !this.destroyingDisappear)
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = "Wreckage";
			invItem2.SetupDetails(false);
			string text4;
			if (base.objectName == "Door")
			{
				Door door2 = (Door)this;
				if (door2.doorType == "Hard" || door2.doorType == "Automatic" || door2.doorType == "PanicRoom")
				{
					text4 = "DoorHard";
				}
				else if (door2.doorType == "DoorNoEntry")
				{
					text4 = "DoorNoEntry";
				}
				else
				{
					text4 = "Door";
				}
			}
			else if (base.objectName == "SwitchBasic")
			{
				if (((SwitchBasic)this).countdownSwitch)
				{
					text4 = "SwitchBasic2";
				}
				else
				{
					text4 = "SwitchBasic";
				}
			}
			else if (base.objectName == "Turret")
			{
				if (((Turret)this).superTurret)
				{
					text4 = "Turret2";
				}
				else
				{
					text4 = "Turret";
				}
			}
			else
			{
				text4 = base.objectName;
			}
			invItem2.LoadItemSprite(text4 + "Wreckage1");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text4 + "Wreckage2");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text4 + "Wreckage3");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text4 + "Wreckage4");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text4 + "Wreckage5");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyedSmoke", this.tr.position, 0f);
		}
		bool flag = false;
		if (!this.notRealObject && this.lastHitByAgent != null && this.lastHitByAgent.isPlayer > 0 && this.gc.serverPlayer)
		{
			flag = true;
			if (this.lastHitByAgent.localPlayer)
			{
				this.gc.stats.AddToStat(this.lastHitByAgent, "Destruction2", 1);
			}
			else
			{
				this.lastHitByAgent.objectMult.RpcAddToStatInt("Destruction2", 1);
			}
		}
		if (!flag && !this.notRealObject && this.fireAgent != null && this.fireAgent.isPlayer > 0 && this.gc.serverPlayer)
		{
			if (this.fireAgent.localPlayer)
			{
				this.gc.stats.AddToStat(this.fireAgent, "Destruction2", 1);
			}
			else
			{
				this.fireAgent.objectMult.RpcAddToStatInt("Destruction2", 1);
			}
		}
		if (this.attachedParticleEffect != null)
		{
			this.attachedParticleEffect.GetComponent<ParticleSystem>().emission.enabled = false;
			if (!this.destroying && !this.destroyed)
			{
				this.ora.hasParticleEffect = false;
			}
		}
		try
		{
			base.StopInteraction();
		}
		catch
		{
		}
		try
		{
			if (!this.destroyingDisappear)
			{
				this.DestroyMe3();
			}
		}
		catch
		{
			Debug.LogError("Error in DestroyMe3: " + ((this != null) ? this.ToString() : null));
		}
		base.DestroyMe();
		yield break;
	}

	public virtual void DestroyMe3()
	{
	}

	public void SwitchLinkOperate(string type, string state, Agent myAgent)
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			base.StartCoroutine(this.SwitchLinkOperate2(type, state, myAgent, objectReal));
		}
	}

	private IEnumerator SwitchLinkOperate2(string type, string state, Agent myAgent, ObjectReal otherObject)
	{
		yield return null;
		if (otherObject.startingChunk == base.startingChunk || (otherObject.startingSector == base.startingSector && base.startingSector != 0))
		{
			if (otherObject.objectName == "Door" && (type == "Doors" || type == null))
			{
				Door door = (Door)otherObject;
				if (door.wasLocked)
				{
					if (state == null)
					{
						door.ToggleLock();
					}
					else if (state == "On")
					{
						door.Lock();
						door.CloseDoor(myAgent, true);
					}
					else if (state == "Off")
					{
						if (door.placedDetonatorInitial == 1)
						{
							door.Disarm();
						}
						else
						{
							door.Unlock();
						}
						door.OpenDoor(myAgent, true);
					}
				}
			}
			if (otherObject.objectName == "SwitchFloor" && (type == "SwitchFloors" || type == null))
			{
				((SwitchFloor)otherObject).SwitchOn(myAgent);
			}
			if (otherObject.objectName == "GasVent" && (type == "GasVents" || type == null))
			{
				((GasVent)otherObject).Operate(myAgent);
			}
			if (otherObject.objectName == "TrapDoor" && (type == "TrapDoors" || type == null))
			{
				TrapDoor trapDoor = (TrapDoor)otherObject;
				myAgent.objectMult.ObjectAction(trapDoor.objectNetID, "OpenTrapDoor");
				trapDoor.OpenTrapDoor(false, false, true);
			}
			if (otherObject.objectName == "Crusher" && type == "CrushersOperate")
			{
				Crusher crusher = (Crusher)otherObject;
				myAgent.objectMult.ObjectAction(crusher.objectNetID, "Crush");
				crusher.Crush(this.interactingAgent);
			}
			if (otherObject.objectName == "LaserEmitter" && (type == "LaserEmitters" || type == null))
			{
				LaserEmitter laserEmitter = (LaserEmitter)otherObject;
				bool flag = true;
				if (!laserEmitter.isOtherEmitter)
				{
					if (laserEmitter.otherLaserEmitter != null)
					{
						if (laserEmitter.otherLaserEmitter.destroyed)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				else if (laserEmitter.originalLaserEmitter != null)
				{
					if (laserEmitter.originalLaserEmitter.destroyed)
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					if (state == null)
					{
						laserEmitter.ToggleLaser();
					}
					else if (state == "On")
					{
						laserEmitter.LaserOn();
					}
					else if (state == "Off")
					{
						laserEmitter.LaserOff();
					}
				}
			}
			if (otherObject.objectName == "FireSpewer" && (type == "FireSpewers" || type == null))
			{
				FireSpewer fireSpewer = (FireSpewer)otherObject;
				if (state == null)
				{
					fireSpewer.ToggleFunctional();
				}
				else if (state == "On")
				{
					fireSpewer.MakeFunctional();
				}
				else if (state == "Off")
				{
					fireSpewer.MakeNonFunctional(null);
				}
			}
			if (otherObject.objectName == "SecurityCam" && (type == "SecurityCams" || type == null))
			{
				SecurityCam securityCam = (SecurityCam)otherObject;
				if (state == null)
				{
					securityCam.ToggleFunctional();
				}
				else if (state == "On")
				{
					securityCam.MakeFunctional();
				}
				else if (state == "Off")
				{
					securityCam.MakeNonFunctional(null);
				}
			}
			if (otherObject.objectName == "Turret" && (type == "Turrets" || type == null))
			{
				Turret turret = (Turret)otherObject;
				if (state == null)
				{
					turret.ToggleFunctional();
				}
				else if (state == "On")
				{
					turret.MakeFunctional();
				}
				else if (state == "Off")
				{
					turret.MakeNonFunctional(null);
				}
			}
			if (otherObject.objectName == "SawBlade" && (type == "SawBlades" || type == null))
			{
				SawBlade sawBlade = (SawBlade)otherObject;
				if (state == null)
				{
					sawBlade.ToggleFunctional();
				}
				else if (state == "On")
				{
					sawBlade.MakeFunctional();
				}
				else if (state == "Off")
				{
					sawBlade.MakeNonFunctional(null);
				}
			}
			if (otherObject.objectName == "Crusher" && (type == "Crushers" || type == null))
			{
				Crusher crusher2 = (Crusher)otherObject;
				if (state == null)
				{
					crusher2.ToggleFunctional();
				}
				else if (state == "On")
				{
					crusher2.MakeFunctional();
				}
				else if (state == "Off")
				{
					crusher2.MakeNonFunctional(null);
				}
			}
			if (otherObject.objectName == "FlameGrate" && (type == "FlameGrates" || type == null))
			{
				FlameGrate flameGrate = (FlameGrate)otherObject;
				if (state == null)
				{
					flameGrate.ToggleFunctional();
				}
				else if (state == "On")
				{
					flameGrate.MakeFunctional();
				}
				else if (state == "Off")
				{
					flameGrate.MakeNonFunctional(null);
				}
			}
			if (otherObject.objectName == "Safe" && (type == "Safes" || type == null))
			{
				((Safe)otherObject).UnlockSafe();
			}
		}
		yield break;
	}

	public virtual void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "MakeNonFunctional");
		}
	}

	public virtual void MakeFunctional()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "MakeFunctional");
		}
	}

	public void PlayAnim(string animType, Agent causerAgent)
	{
		this.animator.enabled = true;
		this.animator.Play(animType, -1, 0f);
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && causerAgent == null)
			{
				causerAgent = this.gc.playerAgent;
			}
			if (!this.gc.serverPlayer && !causerAgent.localPlayer)
			{
				return;
			}
			causerAgent.objectMult.PlayObjectAnim(this, animType);
		}
	}

	public void StopAnim()
	{
		this.animator.enabled = false;
	}

	public void SetObjectSprite(string newSprite)
	{
		if (!this.destroyed && !this.destroying && this.spr != null)
		{
			try
			{
				if (this.gc.poolsScene.clientLateEnableObjectLogs)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"SetObjectSprite: ",
						(this != null) ? this.ToString() : null,
						" - ",
						this.UID.ToString(),
						" - ",
						this.objectNetID.ToString(),
						" - ",
						newSprite
					}));
				}
			}
			catch
			{
			}
			this.spr.SetSprite(newSprite);
			this.startingObjectSprite = newSprite;
			this.objectSprite.RefreshRenderer();
			if (this.gc.loadCompleteEarly)
			{
				this.RefreshShader();
			}
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				this.objectMultObject.SetObjectSprite(newSprite);
			}
		}
	}

	private IEnumerator RefreshShaderAtStart()
	{
		yield return null;
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		yield return null;
		this.RefreshShader();
		yield break;
	}

	public void RefreshShader()
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		if (!this.gc.streamingWorld)
		{
			this.objectSprite.meshRenderer.material = this.gc.spawnerMain.objectRealsMaterial;
			if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
			{
				this.objectSprite.objectRenderer.sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
				this.objectSprite.objectRenderer.sharedMaterial.shader = this.gc.litShader;
				this.objectSprite.meshRenderer.material.shader = this.gc.litShader;
				return;
			}
			this.objectSprite.objectRenderer.sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
			this.objectSprite.objectRenderer.sharedMaterial.shader = this.gc.normalShader;
			this.objectSprite.meshRenderer.material.shader = this.gc.normalShader;
		}
	}

	public void ChangeSprite(string newSprite)
	{
		try
		{
			if (this.gc.poolsScene.clientLateEnableObjectLogs)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"ChangeSprite: ",
					(this != null) ? this.ToString() : null,
					" - ",
					this.UID.ToString(),
					" - ",
					this.objectNetID.ToString(),
					" - ",
					newSprite
				}));
			}
		}
		catch
		{
		}
		this.spr.SetSprite(newSprite);
		if (this.objectSprite.curHighlight[0] != "Off" || this.objectSprite.curHighlight[1] != "Off" || this.objectSprite.curHighlight[2] != "Off" || this.objectSprite.curHighlight[3] != "Off")
		{
			this.objectSprite.RefreshRenderer();
			this.RefreshShader();
		}
	}

	public void ChangeSpriteByID(int newSpriteID)
	{
		this.spr.SetSprite(newSpriteID);
		if (this.objectSprite.curHighlight[0] != "Off" || this.objectSprite.curHighlight[1] != "Off" || this.objectSprite.curHighlight[2] != "Off" || this.objectSprite.curHighlight[3] != "Off")
		{
			this.objectSprite.RefreshRenderer();
			this.RefreshShader();
		}
	}

	public void SpawnParticleEffect(string effectType, Vector3 particlePosition)
	{
		this.attachedParticleEffect = this.gc.spawnerMain.SpawnParticleEffect(effectType, particlePosition, 0f).GetComponent<ParticleEffect>();
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.objectMultPlayfield.SpawnParticleEffect(effectType, particlePosition, 0f, false, this);
		}
	}

	public void PlayObjectSpriteEffect(string effectType)
	{
		if (effectType == "FlashingRepeatedly")
		{
			this.startedFlashing = true;
			this.objectSprite.flashingRepeatedly = true;
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.objectMultObject.PlayObjectSpriteEffect(effectType);
		}
	}

	public void AddAttachmentImage(string spriteName, Vector3 pos)
	{
		this.attachmentImage = this.tr.Find("AttachmentImage").GetComponent<tk2dSprite>();
		this.attachmentImage.gameObject.SetActive(true);
		this.attachmentImage.SetSprite(this.attachmentImage.GetSpriteIdByName(spriteName));
		this.attachmentImage.transform.localPosition = pos;
		if (this.gc.serverPlayer)
		{
			this.objectMultObject.AddAttachmentImage(spriteName, pos);
		}
	}

	public void RemoveAttachmentImage()
	{
		this.attachmentImage.gameObject.SetActive(false);
		if (this.gc.serverPlayer)
		{
			this.objectMultObject.RemoveAttachmentImage();
		}
	}

	public void ChangeObjectRealName(string realName1)
	{
		this.ChangeObjectRealName(realName1, "");
	}

	public void ChangeObjectRealName(string realName1, string realName2)
	{
		if (realName2 == "")
		{
			this.objectRealRealName = realName1;
			this.objectRealRealName2 = realName1;
			return;
		}
		this.objectRealRealName = realName1 + " " + realName2;
		this.objectRealRealName2 = realName1 + "\n" + realName2;
	}

	public IEnumerator FindTraps()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (base.startingChunk == objectReal.startingChunk || (base.startingSector == objectReal.startingSector && base.startingSector != 0))
			{
				if (objectReal.objectName == "DartTrap" && this.extraVar == objectReal.extraVar)
				{
					this.potentialTrapTypes.Add("DartTrap");
					this.potentialTraps.Add(objectReal);
				}
				else if (objectReal.objectName == "Crusher" && this.extraVar == objectReal.extraVar)
				{
					this.potentialTrapTypes.Add("Crusher");
					this.potentialTraps.Add(objectReal);
				}
				else if (objectReal.objectName == "TrapDoor" && this.extraVar == objectReal.extraVar)
				{
					this.potentialTrapTypes.Add("TrapDoor");
					this.potentialTraps.Add(objectReal);
				}
				else if (objectReal.objectName == "Turret" && this.extraVar == objectReal.extraVar)
				{
					this.potentialTrapTypes.Add("Turret");
					this.potentialTraps.Add(objectReal);
				}
				else if (objectReal.objectName == "FireSpewer" && this.extraVar == objectReal.extraVar)
				{
					this.potentialTrapTypes.Add("FireSpewer");
					this.potentialTraps.Add(objectReal);
				}
				else if (objectReal.objectName == "FlameGrate" && this.extraVar == objectReal.extraVar)
				{
					this.potentialTrapTypes.Add("FlameGrate");
					this.potentialTraps.Add(objectReal);
				}
				else if (objectReal.objectName == "GasVent" && this.extraVar == objectReal.extraVar)
				{
					this.potentialTrapTypes.Add("GasVent");
					this.potentialTraps.Add(objectReal);
				}
			}
		}
		if (base.objectName == "LaserEmitter")
		{
			((LaserEmitter)this).SetupAfterLoadComplete();
		}
		yield break;
	}

	public void TrapOperate(Agent myAgent)
	{
		if (this.potentialTraps.Count > 0)
		{
			string text = this.potentialTrapTypes[Random.Range(0, this.potentialTraps.Count)];
			for (int i = 0; i < this.potentialTraps.Count; i++)
			{
				if (this.potentialTraps[i].objectName == text && !this.potentialTraps[i].destroyed && !this.potentialTraps[i].destroying)
				{
					this.potentialTraps[i].Trap(myAgent);
				}
			}
		}
	}

	public bool isBroken()
	{
		if (base.functional)
		{
			return false;
		}
		this.interactingAgent.SayDialogue("ObjectBroken");
		base.StopInteraction();
		return true;
	}

	public bool isBrokenShowButtons()
	{
		if (base.functional)
		{
			return false;
		}
		this.interactingAgent.SayDialogue("ObjectBroken");
		if (this.CanCollectAlienPart())
		{
			this.buttons.Clear();
			this.buttonPrices.Clear();
			this.buttons.Add("CollectPart");
			this.buttonPrices.Add(0);
			base.ShowObjectButtons();
		}
		else
		{
			base.StopInteraction();
		}
		return true;
	}

	public void ShiftTowardWalls()
	{
		this.ShiftTowardWalls("");
	}

	public void ShiftTowardWalls(string myDir)
	{
		if (this.gc.streamingWorld)
		{
			return;
		}
		try
		{
			if (this.shiftAmountN == 99f)
			{
				this.shiftAmountN = 0.24f;
			}
			if (this.shiftAmountS == 99f)
			{
				this.shiftAmountS = -0.16f;
			}
			if (this.shiftAmountEW == 99f)
			{
				this.shiftAmountEW = 0.12f;
			}
			try
			{
				if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).wallMaterial != wallMaterialType.None && (myDir == "" || myDir == "S"))
				{
					base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + this.shiftAmountN, base.transform.position.z);
				}
			}
			catch
			{
			}
			try
			{
				if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).wallMaterial != wallMaterialType.None && (myDir == "" || myDir == "N"))
				{
					base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y - this.shiftAmountS, base.transform.position.z);
					this.shiftedS = true;
				}
			}
			catch
			{
			}
			try
			{
				if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y)).wallMaterial != wallMaterialType.None && (myDir == "" || myDir == "E"))
				{
					base.transform.position = new Vector3(base.transform.position.x - this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
				}
			}
			catch
			{
			}
			try
			{
				if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y)).wallMaterial != wallMaterialType.None && (myDir == "" || myDir == "W"))
				{
					base.transform.position = new Vector3(base.transform.position.x + this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
				}
			}
			catch
			{
			}
			this.AdjustZ();
		}
		catch
		{
			Debug.LogError("ShiftTowardWalls Error: " + ((this != null) ? this.ToString() : null));
		}
	}

	public void ShiftTowardWallsExclusive(string tempDir)
	{
		if (this.gc.streamingWorld)
		{
			return;
		}
		try
		{
			if (this.shiftAmountN == 99f)
			{
				this.shiftAmountN = 0.24f;
			}
			if (this.shiftAmountS == 99f)
			{
				this.shiftAmountS = -0.16f;
			}
			if (this.shiftAmountEW == 99f)
			{
				this.shiftAmountEW = 0.12f;
			}
			StreamingTilemaps streamingTilemaps = null;
			int num;
			int num2;
			if (this.gc.streamingWorld)
			{
				num = (int)((this.tr.position.x + 0.32f) / 0.64f);
				num2 = (int)((this.tr.position.y + 0.32f) / 0.64f);
				this.gc.tileInfo.GetTileArray(num, num2);
				streamingTilemaps = this.gc.tileInfo.curStreamingTileArray.streamingTileMaps;
				this.gc.tileInfo.tilemapWalls = streamingTilemaps.tilemapWalls;
			}
			this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num, out num2);
			if (this.gc.streamingWorld)
			{
				this.gc.tileInfo.tilemapWalls = streamingTilemaps.tilemapWalls;
				this.gc.tileInfo.tileArray = streamingTilemaps.streamingTileArray.tileArray;
				num = this.gc.tileInfo.CorrectTile(num);
				num2 = this.gc.tileInfo.CorrectTile(num2);
			}
			if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).wallMaterial != wallMaterialType.None && (tempDir == "N" || tempDir == "S"))
			{
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + this.shiftAmountN, base.transform.position.z);
			}
			else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).wallMaterial != wallMaterialType.None && (tempDir == "N" || tempDir == "S"))
			{
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y - this.shiftAmountS, base.transform.position.z);
			}
			else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y)).wallMaterial != wallMaterialType.None && (tempDir == "E" || tempDir == "W"))
			{
				base.transform.position = new Vector3(base.transform.position.x - this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
			}
			else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y)).wallMaterial != wallMaterialType.None && (tempDir == "E" || tempDir == "W"))
			{
				base.transform.position = new Vector3(base.transform.position.x + this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
			}
			this.AdjustZ();
		}
		catch
		{
			Debug.LogError("ShiftTowardWallsExclusive Error: " + ((this != null) ? this.ToString() : null));
		}
	}

	public void AddExtraColliderWallS()
	{
		if (this.shiftedS && this.extraCollider != null)
		{
			this.extraCollider.enabled = true;
		}
	}

	public void AdjustZ()
	{
		try
		{
			if (!this.OnFloor)
			{
				Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -2f + base.transform.position.y * 100f / 100000f);
				base.transform.position = vector;
				base.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
			}
			else
			{
				Vector3 vector;
				if (!this.onShadowLayer)
				{
					this.spr.GetComponent<Renderer>().sortingLayerName = "Floors";
					vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.3f);
				}
				else
				{
					vector = new Vector3(base.transform.position.x, base.transform.position.y, -2f + base.transform.position.y * 100f / 100000f);
				}
				base.transform.position = vector;
				base.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
			}
		}
		catch
		{
		}
	}

	public void AdjustZLight()
	{
		try
		{
			Vector3 localPosition = base.transform.GetChild(0).transform.localPosition;
			Vector3 vector = new Vector3(localPosition.x, localPosition.y, -1E-06f);
			if (base.transform.GetChild(0).transform.localPosition != vector)
			{
				base.transform.GetChild(0).transform.localPosition = vector;
			}
		}
		catch
		{
		}
	}

	public IEnumerator SpawnShadow()
	{
		yield return null;
		if (!this.gc.serverPlayer || this.customShadowLate)
		{
			if (this.gc.streamingWorld)
			{
				while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal) || !this.gc.loadComplete)
				{
					yield return null;
				}
			}
			else
			{
				while (!this.gc.loadComplete)
				{
					yield return null;
				}
			}
			yield return null;
		}
		if (!this.destroyed && !this.destroying)
		{
			if (!this.noShadow)
			{
				if (this.objectShadow == null)
				{
					if (this.gc.streamingWorld)
					{
						if (this.gc.streamingWorldController.shadowIterator >= this.gc.streamingWorldController.shadowCount)
						{
							this.objectShadow = Object.Instantiate<tk2dSprite>(this.gc.spawnerMain.objectShadowPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.spr.transform);
							this.gc.streamingWorldController.shadowList.Add(this.objectShadow);
							this.gc.streamingWorldController.shadowCount++;
						}
						this.gc.streamingWorldController.shadowList[this.gc.streamingWorldController.shadowIterator].gameObject.SetActive(true);
						this.objectShadow = this.gc.streamingWorldController.shadowList[this.gc.streamingWorldController.shadowIterator];
						if (this.objectShadow.transform.position != this.tr.position)
						{
							this.objectShadow.transform.position = this.tr.position;
						}
						if (this.objectShadow.transform.parent != this.spr.transform)
						{
							this.objectShadow.transform.parent = this.spr.transform;
						}
						this.gc.streamingWorldController.shadowIterator++;
						this.objectShadow.color = new Color32(0, 0, 0, 48);
					}
					else
					{
						this.objectShadow = Object.Instantiate<tk2dSprite>(this.gc.spawnerMain.objectShadowPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.spr.transform);
					}
				}
				else
				{
					this.objectShadow.transform.SetParent(this.spr.transform);
				}
				if (this.tr.localScale.x < 0f)
				{
					this.objectShadow.transform.localPosition = new Vector3(-0.04f, 0.04f, 0f);
				}
				else
				{
					this.objectShadow.transform.localPosition = new Vector3(0.04f, 0.04f, 0f);
				}
				if (this.tr.localScale.x < 0f)
				{
					this.objectShadow.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				Material material;
				if (this.gc.streamingWorld)
				{
					if (this.gc.streamingWorldController.shadowMaterialIterator >= this.gc.streamingWorldController.shadowMaterialCount)
					{
						material = Object.Instantiate<Material>(this.gc.spawnerMain.normalObjectShaderMaterial);
						this.gc.streamingWorldController.shadowMaterialList.Add(material);
						this.gc.streamingWorldController.shadowMaterialCount++;
					}
					material = this.gc.streamingWorldController.shadowMaterialList[this.gc.streamingWorldController.shadowMaterialIterator];
					this.gc.streamingWorldController.shadowMaterialIterator++;
				}
				else
				{
					material = Object.Instantiate<Material>(this.gc.spawnerMain.normalObjectShaderMaterial);
				}
				material.shader = this.gc.litShader;
				this.objectShadow.GetComponent<Renderer>().sharedMaterial = material;
				this.objectShadowMaterial = material;
				if (!this.gc.serverPlayer || this.gc.streamingWorld)
				{
					this.objectShadow.SetSprite(this.spr.GetSpriteIdByName("Clear"));
				}
				this.objectShadow.SetSprite(this.spr.GetSpriteIdByName(this.spr.CurrentSprite.name));
			}
			if (this.customShadow)
			{
				if (this.objectShadowCustom == null)
				{
					if (this.gc.streamingWorld)
					{
						if (this.gc.streamingWorldController.shadowIterator >= this.gc.streamingWorldController.shadowCount)
						{
							this.objectShadowCustom = Object.Instantiate<tk2dSprite>(this.gc.spawnerMain.objectShadowPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.spr.transform);
							this.gc.streamingWorldController.shadowList.Add(this.objectShadowCustom);
							this.gc.streamingWorldController.shadowCount++;
						}
						this.gc.streamingWorldController.shadowList[this.gc.streamingWorldController.shadowIterator].gameObject.SetActive(true);
						this.objectShadowCustom = this.gc.streamingWorldController.shadowList[this.gc.streamingWorldController.shadowIterator];
						if (this.objectShadowCustom.transform.position != this.tr.position)
						{
							this.objectShadowCustom.transform.position = this.tr.position;
						}
						if (this.objectShadowCustom.transform.parent != this.spr.transform)
						{
							this.objectShadowCustom.transform.parent = this.spr.transform;
						}
						this.gc.streamingWorldController.shadowIterator++;
					}
					else
					{
						this.objectShadowCustom = Object.Instantiate<tk2dSprite>(this.gc.spawnerMain.objectShadowPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.spr.transform);
					}
				}
				else
				{
					this.objectShadowCustom.transform.SetParent(this.spr.transform);
				}
				this.objectShadowCustom.transform.localPosition = new Vector3(0f, -0.08f, 0f);
				this.objectShadowCustom.color = new Color32(0, 0, 0, 96);
				Material material2;
				if (this.gc.streamingWorld)
				{
					if (this.gc.streamingWorldController.shadowMaterialIterator >= this.gc.streamingWorldController.shadowMaterialCount)
					{
						material2 = Object.Instantiate<Material>(this.gc.spawnerMain.normalObjectShaderMaterial);
						this.gc.streamingWorldController.shadowMaterialList.Add(material2);
						this.gc.streamingWorldController.shadowMaterialCount++;
					}
					material2 = this.gc.streamingWorldController.shadowMaterialList[this.gc.streamingWorldController.shadowMaterialIterator];
					this.gc.streamingWorldController.shadowMaterialIterator++;
				}
				else
				{
					material2 = Object.Instantiate<Material>(this.gc.spawnerMain.normalObjectShaderMaterial);
				}
				material2.shader = this.gc.litShader;
				this.objectShadowCustom.GetComponent<Renderer>().sharedMaterial = material2;
				this.objectShadowCustomMaterial = material2;
				if (!this.gc.serverPlayer || this.gc.streamingWorld)
				{
					this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName("Clear"));
				}
				if (base.objectName == "Door")
				{
					this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName("DoorShadow"));
				}
				else if (this.animates)
				{
					string text = "";
					if (this.direction != "S" && this.fourDirection)
					{
						text = this.direction;
					}
					this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName(base.objectName + text + "Shadow"));
				}
				else
				{
					this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName(this.spr.CurrentSprite.name + "Shadow"));
				}
				if (this.tr.localScale.x < 0f)
				{
					this.objectShadowCustom.transform.localScale = new Vector3(1f, 1f, 1f);
				}
			}
			else if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName("Clear"));
			}
		}
		this.spawnedShadow = true;
		yield break;
	}

	public void RemoveAgentInterests()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			foreach (Interest interest in agent.interests)
			{
				if (interest.playfieldObject == this)
				{
					agent.interests.Remove(interest);
					break;
				}
			}
		}
	}

	public void FillChestAfterQuestAssigned()
	{
		foreach (Quest quest in this.gc.quests.mainQuestList)
		{
			if ((quest.chunkTarget == base.startingChunk && quest.questType != "Retrieve" && quest.questType != "RetrieveDontKill" && quest.questType != "FindBombs") || quest.chunkQuestGiver == base.startingChunk || quest.chunkQuestEnder == base.startingChunk)
			{
				try
				{
					Debug.Log("FillChestAfterQuestAssigned: " + ((this != null) ? this.ToString() : null) + " - " + this.objectInvDatabase.InvItemList[0].invItemName);
				}
				catch
				{
				}
				this.objectInvDatabase.ClearInventory(false);
				this.objectInvDatabase.FillChest(true);
				try
				{
					Debug.Log("FillChestAfterQuestAssigned2: " + ((this != null) ? this.ToString() : null) + " - " + this.objectInvDatabase.InvItemList[0].invItemName);
				}
				catch
				{
				}
			}
		}
	}

	public void RemoveMe()
	{
		this.RemoveAgentInterests();
		this.gc.playfieldObjectDic.Remove(this.UID);
		this.gc.objectRealList.Remove(this);
		this.gc.objectRealListActive.Remove(this);
		this.gc.objectRealListAnimator.Remove(this);
		this.gc.objectRealListAnimatedSprite.Remove(this);
		this.gc.objectRealListUpdate.Remove(this);
		this.gc.objectRealListWithDestroyed.Remove(this);
		this.gc.quests.RemoveObjectFromQuestLists(this);
		this.gc.quests.bigQuestObjectList.Remove(this);
		if (this.graphUpdateScene.GetBounds().center != Vector3.zero)
		{
			this.graphUpdateScene.Apply();
		}
		if (!this.gc.objectPools)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		if (this.gc.streamingWorld)
		{
			ObjectRealPool objectRealPool = this.gc.poolsScene.objectRealPoolDic[this.prefabName];
			this.gc.poolsScene.ResetObjectReal(this, objectRealPool);
			this.gc.poolsScene.ResetObjectRealStreamingExtras(this, objectRealPool);
			return;
		}
		if (!this.gc.multiplayerMode)
		{
			base.gameObject.SetActive(false);
			return;
		}
		if (this.gc.serverPlayer && !this.simpleObject)
		{
			NetworkServer.UnSpawn(this.go);
		}
		Object.Destroy(base.gameObject);
	}

	public void RemoveMeLight()
	{
		this.RemoveAgentInterests();
		this.gc.playfieldObjectDic.Remove(this.UID);
		this.gc.objectRealList.Remove(this);
		this.gc.objectRealListActive.Remove(this);
		this.gc.objectRealListAnimator.Remove(this);
		this.gc.objectRealListAnimatedSprite.Remove(this);
		this.gc.objectRealListUpdate.Remove(this);
		this.gc.quests.RemoveObjectFromQuestLists(this);
		if (this.graphUpdateScene.GetBounds().size != Vector3.zero)
		{
			this.graphUpdateScene.Apply();
		}
		base.DestroyObjectExtras();
		this.spr.SetSprite("Clear");
		try
		{
			this.objectSprite.sprH.gameObject.SetActive(false);
		}
		catch
		{
		}
	}

	protected IEnumerator RemoveAtStartOfLevel()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			do
			{
				yield return null;
			}
			while (!this.gc.loadComplete);
		}
		this.RemoveMe();
		yield break;
	}

	protected IEnumerator RemoveIfChunkHasQuest()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			do
			{
				yield return null;
			}
			while (!this.gc.loadComplete);
		}
		using (List<Quest>.Enumerator enumerator = this.gc.quests.mainQuestList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Quest quest = enumerator.Current;
				if ((quest.chunkTarget == base.startingChunk && quest.questType != "Retrieve" && quest.questType != "RetrieveDontKill" && quest.questType != "FindBombs") || quest.chunkQuestGiver == base.startingChunk || quest.chunkQuestEnder == base.startingChunk)
				{
					for (int i = 0; i < this.gc.agentList.Count; i++)
					{
						Agent agent = this.gc.agentList[i];
						if (agent.startingChunk == base.startingChunk && agent.inventory.HasItem("SafeCombination"))
						{
							InvItem invItem = agent.inventory.FindItem("SafeCombination");
							agent.inventory.DestroyItem(invItem);
						}
					}
					this.RemoveMe();
				}
			}
			yield break;
		}
		yield break;
	}

	protected IEnumerator RemoveUseObjectIfNoQuest()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			do
			{
				yield return null;
			}
			while (!this.gc.loadComplete);
		}
		if (this.useForQuest == null && this.gc.serverPlayer)
		{
			this.RemoveMe();
		}
		yield break;
	}

	protected IEnumerator RemoveDestroyObjectIfNoQuest()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			do
			{
				yield return null;
			}
			while (!this.gc.loadComplete);
		}
		if (this.destroyForQuest == null && this.gc.serverPlayer)
		{
			this.RemoveMe();
		}
		yield break;
	}

	protected IEnumerator RemoveIfNextToObject()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			do
			{
				yield return null;
			}
			while (!this.gc.loadComplete);
		}
		bool flag = false;
		if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.88f, this.tr.position.y), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.88f, this.tr.position.y + 0.32f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.88f, this.tr.position.y - 0.32f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, 0f)))
		{
			flag = true;
		}
		else if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.88f, this.tr.position.y), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.88f, this.tr.position.y + 0.32f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.88f, this.tr.position.y - 0.32f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, 0f)))
		{
			flag = true;
		}
		else if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.32f, this.tr.position.y + 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.32f, this.tr.position.y + 0.64f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x, this.tr.position.y + 0.88f, 0f)))
		{
			flag = true;
		}
		else if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.32f, this.tr.position.y - 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.32f, this.tr.position.y - 0.64f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x, this.tr.position.y - 0.88f, 0f)))
		{
			flag = true;
		}
		if (this.startingChunkReal != null && this.gc.tileInfo.IsIndoors(this.tr.position) && this.startingChunkReal.userCreated)
		{
			flag = false;
		}
		if (flag)
		{
			this.RemoveMe();
		}
		yield break;
	}

	public override bool StreamingDontDisappear(bool secondPass)
	{
		base.StreamingDontDisappear(secondPass);
		return this.isQuestObject;
	}

	public IEnumerator SpawnObjectAgentAtStart()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (this.gc.serverPlayer)
		{
			this.objectAgent = this.gc.spawnerMain.SpawnAgent(this.tr.position, this, "ObjectAgent", this);
			this.hasObjectAgent = true;
		}
		yield break;
	}

	public Agent SpawnObjectAgent()
	{
		if (this.gc.serverPlayer)
		{
			Vector3 vector = this.tr.position;
			if (base.objectName == "Door")
			{
				vector = this.FindDoorObjectAgentPos();
			}
			this.objectAgent = this.gc.spawnerMain.SpawnAgent(vector, this, "ObjectAgent", this);
			this.hasObjectAgent = true;
		}
		return this.objectAgent;
	}

	private IEnumerator SpawnObjectAgent2(Agent objectAgent)
	{
		yield return null;
		objectAgent.brainUpdate.TurnOffCollision();
		yield break;
	}

	public Vector3 FindDoorObjectAgentPos()
	{
		Vector3 position = this.tr.position;
		if (this.direction == "N")
		{
			position = new Vector3(this.tr.position.x, this.tr.position.y - 0.16f, this.tr.position.z);
		}
		else if (this.direction == "S")
		{
			position = new Vector3(this.tr.position.x, this.tr.position.y + 0.4f, this.tr.position.z);
		}
		else if (this.direction == "E")
		{
			position = new Vector3(this.tr.position.x - 0.24f, this.tr.position.y, this.tr.position.z);
		}
		else if (this.direction == "W")
		{
			position = new Vector3(this.tr.position.x + 0.24f, this.tr.position.y, this.tr.position.z);
		}
		return position;
	}

	public void RemoveObjectAgent()
	{
		if (this.objectAgent != null)
		{
			this.objectAgent.dead = true;
			this.objectAgent.DestroyMe();
			this.objectAgent = null;
			this.hasObjectAgent = false;
		}
	}

	public void UseObjectForQuest(Agent myAgent)
	{
		this.usedQuestObject = myAgent;
		this.usedObject = true;
		if (this.usedQuestObject.isPlayer > 0 && this.useForQuest != null)
		{
			this.useForQuest.playerTally[this.usedQuestObject.isPlayer - 1]++;
		}
	}

	public bool QuestInvolvementFull()
	{
		return this.useForQuest != null || this.destroyForQuest != null || this.questChest;
	}

	public IEnumerator HackOwnCheck()
	{
		if (this.interactingAgent != null)
		{
			this.gc.OwnCheck(this.interactingAgent, this.go, "Operating", 0);
		}
		yield return new WaitForSeconds(0.4f);
		yield break;
	}

	public void TreasureBonus(Agent myAgent)
	{
	}

	public virtual void StartFireInObject()
	{
	}

	public virtual void StopFireInObject(Agent myAgent)
	{
	}

	public virtual void StopFireParticles()
	{
		if (this.attachedParticleEffect != null)
		{
			this.attachedParticleEffect.GetComponent<ParticleSystem>().emission.enabled = false;
			this.ora.hasParticleEffect = false;
		}
	}

	public void SetTileOwner()
	{
		base.StartCoroutine(this.SetTileOwner2());
	}

	private IEnumerator SetTileOwner2()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		this.curTileData.owner = this.owner;
		yield break;
	}

	public virtual void TossObjectPickUp()
	{
	}

	public void SetMustStopAgentHelperPos(Agent myAgent, string myDir)
	{
		if (myDir == "N" || myDir == "S")
		{
			if (myAgent.pathfindingAI.path != null)
			{
				Vector3 position = myAgent.tr.position;
				Vector3 vector = Vector3.zero;
				try
				{
					vector = myAgent.pathfindingAI.path.vectorPath[myAgent.pathfindingAI.currentWaypoint + 5];
				}
				catch
				{
					vector = myAgent.pathfindingAI.path.vectorPath[myAgent.pathfindingAI.currentWaypoint];
				}
				if (vector.x > position.x)
				{
					myAgent.agentHelperTr.position = new Vector3(position.x + 3f, position.y);
					return;
				}
				myAgent.agentHelperTr.position = new Vector3(position.x - 3f, position.y);
				return;
			}
			else
			{
				Vector3 position2 = myAgent.tr.position;
				float z = myAgent.tr.eulerAngles.z;
				if (z > 90f && z < 270f)
				{
					myAgent.agentHelperTr.position = new Vector3(position2.x - 3f, position2.y);
					return;
				}
				myAgent.agentHelperTr.position = new Vector3(position2.x + 3f, position2.y);
				return;
			}
		}
		else if (myAgent.pathfindingAI.path != null)
		{
			Vector3 position3 = myAgent.tr.position;
			Vector3 vector2 = Vector3.zero;
			try
			{
				vector2 = myAgent.pathfindingAI.path.vectorPath[myAgent.pathfindingAI.currentWaypoint + 5];
			}
			catch
			{
				vector2 = myAgent.pathfindingAI.path.vectorPath[myAgent.pathfindingAI.currentWaypoint];
			}
			if (vector2.y > position3.y)
			{
				myAgent.agentHelperTr.position = new Vector3(position3.x, position3.y + 3f);
				return;
			}
			myAgent.agentHelperTr.position = new Vector3(position3.x, position3.y - 3f);
			return;
		}
		else
		{
			Vector3 position4 = myAgent.tr.position;
			float z2 = myAgent.tr.eulerAngles.z;
			if (z2 > 0f && z2 < 180f)
			{
				myAgent.agentHelperTr.position = new Vector3(position4.x, position4.y + 3f);
				return;
			}
			myAgent.agentHelperTr.position = new Vector3(position4.x, position4.y - 3f);
			return;
		}
	}

	public void SetSDangerousToWalk(bool surrounding)
	{
		this.gc.tileInfo.GetTileData(this.tr.position).dangerousToWalk = true;
		if (surrounding)
		{
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y + 0.64f)).dangerousToWalk = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y - 0.64f)).dangerousToWalk = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y)).dangerousToWalk = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y + 0.64f)).dangerousToWalk = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y - 0.64f)).dangerousToWalk = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y)).dangerousToWalk = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).dangerousToWalk = true;
			this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).dangerousToWalk = true;
		}
	}

	public bool FindMustSpawnExplosionOnClients(PlayfieldObject damagerObject)
	{
		if (damagerObject != null)
		{
			if (damagerObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)damagerObject;
				if (agent.isPlayer > 0 && !agent.localPlayer)
				{
					return true;
				}
			}
			else if (damagerObject.playfieldObjectType == "Item")
			{
				Item item = (Item)damagerObject;
				Agent agent2 = item.owner;
				if (agent2 == null)
				{
					agent2 = item.hitCauser;
				}
				if (agent2 != null && agent2.isPlayer > 0 && !agent2.localPlayer)
				{
					return true;
				}
			}
			else if (damagerObject.playfieldObjectType == "Explosion")
			{
				Agent agent3 = ((Explosion)damagerObject).agent;
				if (agent3 != null && agent3.isPlayer > 0 && !agent3.localPlayer)
				{
					return true;
				}
			}
		}
		return false;
	}

	public virtual void NPCUseObject(Agent interactingNPC, PlayfieldObject extraObject)
	{
	}

	public bool ObjectRealOnCamera()
	{
		if (!this.activeObject || this.notRealObject)
		{
			this.onCamera = false;
			return false;
		}
		if ((!this.gc.coopMode && !this.gc.fourPlayerMode) || this.gc.splitScreen)
		{
			float num = 13f;
			float num2 = 8f;
			Vector2 vector = this.gc.playerAgent.agentCamera.curPosition;
			if (vector.x > this.curPosition.x - num && vector.x < this.curPosition.x + num && vector.y > this.curPosition.y - num2 && vector.y < this.curPosition.y + num2)
			{
				this.onCamera = true;
				return true;
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				vector = this.gc.playerAgent2.agentCamera.curPosition;
				if (vector.x > this.curPosition.x - num && vector.x < this.curPosition.x + num && vector.y > this.curPosition.y - num2 && vector.y < this.curPosition.y + num2)
				{
					this.onCamera = true;
					return true;
				}
				if (this.gc.fourPlayerMode)
				{
					vector = this.gc.playerAgent3.agentCamera.curPosition;
					if (vector.x > this.curPosition.x - num && vector.x < this.curPosition.x + num && vector.y > this.curPosition.y - num2 && vector.y < this.curPosition.y + num2)
					{
						this.onCamera = true;
						return true;
					}
					if (!this.gc.sessionDataBig.threePlayer)
					{
						vector = this.gc.playerAgent4.agentCamera.curPosition;
						if (vector.x > this.curPosition.x - num && vector.x < this.curPosition.x + num && vector.y > this.curPosition.y - num2 && vector.y < this.curPosition.y + num2)
						{
							this.onCamera = true;
							return true;
						}
					}
				}
			}
		}
		else
		{
			Vector2 vector2 = this.gc.playerAgent.agentCamera.originalCamera.WorldToViewportPoint(this.curPosition);
			if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
			{
				this.onCamera = true;
				return true;
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				vector2 = this.gc.playerAgent2.agentCamera.originalCamera.WorldToViewportPoint(this.curPosition);
				if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
				{
					this.onCamera = true;
					return true;
				}
				if (this.gc.fourPlayerMode)
				{
					vector2 = this.gc.playerAgent3.agentCamera.originalCamera.WorldToViewportPoint(this.curPosition);
					if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
					{
						this.onCamera = true;
						return true;
					}
					if (!this.gc.sessionDataBig.threePlayer)
					{
						vector2 = this.gc.playerAgent4.agentCamera.originalCamera.WorldToViewportPoint(this.curPosition);
						if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
						{
							this.onCamera = true;
							return true;
						}
					}
				}
			}
		}
		this.onCamera = false;
		return false;
	}

	public void ChangePathing()
	{
		List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
		for (int i = 0; i < this.gc.activeBrainAgentList.Count; i++)
		{
			Agent agent = activeBrainAgentList[i];
			if (agent.pathing == 1)
			{
				agent.pathfindingAI.rePath = true;
			}
		}
	}

	public void Say(string myMessage)
	{
		if (!this.destroying && !this.destroyed)
		{
			this.gc.spawnerMain.SpawnTalkText(this, this.gc.nameDB.GetName(myMessage, "Dialogue"), false);
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				this.objectMultObject.RpcSayDialogueObject(myMessage, false);
			}
		}
	}

	public virtual void SetObjectNameDisplay(Agent myAgent)
	{
		myAgent.worldSpaceGUI.objectNameDisplayText.text = this.objectRealRealName;
	}

	public virtual void SimulateRb(bool isSimulated, bool changeStatus)
	{
	}

	public void HackExplode(Agent causerAgent)
	{
		if (this.gc.serverPlayer)
		{
			if (base.objectName == "Door")
			{
				Door door = (Door)this;
				door.doorDetonatorAgent = causerAgent;
				door.DoorDetonatorExplode();
				return;
			}
			if (base.objectName == "Generator" || base.objectName == "Generator2" || base.objectName == "Mine")
			{
				this.DestroyMe(causerAgent);
				return;
			}
			if (!this.spawnedExplosion)
			{
				this.spawnedExplosion = true;
				if (!this.objectSprite.go.activeSelf)
				{
					this.objectSprite.go.SetActive(true);
				}
				this.hackExploding = true;
				bool flag = false;
				if (causerAgent != null && causerAgent.isPlayer > 0 && !causerAgent.localPlayer)
				{
					flag = true;
				}
				this.gc.spawnerMain.SpawnExplosion(causerAgent, this.tr.position, "Hack", false, -1, false, flag).realSource = this;
				return;
			}
		}
		else
		{
			causerAgent.objectMult.ObjectAction(this.objectNetID, "HackExplode");
		}
	}

	public override void PressedButton(string buttonText)
	{
		this.PressedButton(buttonText, 0);
	}

	public override void PressedButton(string buttonText, int buttonPrice)
	{
		base.PressedButton(buttonText, buttonPrice);
		if (buttonText == "HackExplode")
		{
			this.HackExplode(this.interactingAgent);
			return;
		}
		if (!(buttonText == "CollectPart"))
		{
			return;
		}
		base.StartCoroutine(base.Operating(this.interactingAgent, null, 5f, true, "Collecting"));
		if (!this.interactingAgent.statusEffects.hasTrait("OperateSecretly") && base.functional)
		{
			this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, this.interactingAgent, "Normal", this.interactingAgent);
			this.gc.audioHandler.Play(this, "Hack");
			this.SpawnParticleEffect("Hack", this.tr.position);
			this.gc.spawnerMain.SpawnStateIndicator(this, "HighVolume");
			this.gc.OwnCheck(this.interactingAgent, this.go, "Normal", 0);
		}
	}

	public void HackObject(Agent agent)
	{
		if ((agent.agentName == "Hacker" && agent.oma.superSpecialAbility) || agent.statusEffects.hasTrait("HackImmediate"))
		{
			base.ShowObjectButtons();
			return;
		}
		base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
	}

	public void ShowCollectAlienPartButton()
	{
		if (this.CanCollectAlienPart())
		{
			this.buttons.Add("CollectPart");
			this.buttonPrices.Add(0);
		}
	}

	public bool CanCollectAlienPart()
	{
		return this.interactingAgent.bigQuest == "Alien" && this.interactingAgent.oma.bigQuestObjectCount < 3 && !this.interactingAgent.interactionHelper.interactingFar && !this.gc.loadLevel.LevelContainsMayor() && !this.CollectedPart();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
	}

	public override void FinishedOperating()
	{
		base.FinishedOperating();
		if (!this.interactingAgent.interactionHelper.interactingFar && this.operatingBarType == "Collecting")
		{
			this.CollectPart();
			base.StopInteraction();
		}
	}

	public virtual void CheckSaveWorldData()
	{
		if (this.streamingModified || this.damageTotal != 0f || this.destroying || this.playerAdded || this.notInOriginalLocation || !base.functional || this.isQuestObject || this.modifiedChestStreaming)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
		}
	}

	public virtual void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		worldData.objectNameList[elementPosition] = base.objectName;
		worldData.destroyedList[elementPosition] = this.destroying;
		worldData.disappearedList[elementPosition] = this.notInOriginalLocation;
		worldData.functionalList[elementPosition] = base.functional;
		worldData.playerAddedList[elementPosition] = this.playerAdded;
		worldData.damageTotalList[elementPosition] = (int)this.damageTotal;
		if (this.objectInvDatabase != null)
		{
			for (int i = 0; i < 3; i++)
			{
				string invItemName = this.objectInvDatabase.InvItemList[i].invItemName;
				int invItemCount = this.objectInvDatabase.InvItemList[i].invItemCount;
				worldData.invItemList[i][elementPosition] = invItemName;
			}
		}
	}

	public virtual void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		this.streamingModified = true;
		this.notInOriginalLocation = worldData.disappearedList[elementPosition];
		if (worldData.destroyedList[elementPosition])
		{
			this.destroyed = true;
			this.destroying = true;
			bool flag = true;
			if (this.gc.streamingWorldController.curWorldChunk != null && this.gc.streamingWorldController.curWorldChunk.spawnedOnce)
			{
				flag = false;
			}
			if (flag)
			{
				this.gc.spawnerMain.SpawnWreckagePileObject(this.tr.position, base.objectName, false);
			}
		}
		base.functional = worldData.functionalList[elementPosition];
		this.playerAdded = worldData.playerAddedList[elementPosition];
		this.damageTotal = (float)worldData.damageTotalList[elementPosition];
		this.objectInvDatabase = base.GetComponent<InvDatabase>();
		if (this.objectInvDatabase != null)
		{
			List<string> list = new List<string>();
			List<int> list2 = new List<int>();
			for (int i = 0; i < 3; i++)
			{
				list.Add(worldData.invItemList[i][elementPosition]);
				list2.Add(worldData.invItemCountList[i][elementPosition]);
			}
			base.StartCoroutine(this.LoadWorldData2(list, list2));
		}
	}

	private IEnumerator LoadWorldData2(List<string> itemNameList, List<int> itemCountList)
	{
		while (!this.objectInvDatabase.createdInventory)
		{
			yield return null;
		}
		this.objectInvDatabase.ClearInventory(true);
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			string text = itemNameList[i];
			int num = itemCountList[i];
			if (text != "" && text != null)
			{
				this.objectInvDatabase.AddItem(text, num);
				flag = true;
			}
		}
		this.objectInvDatabase.filledChestStreaming = true;
		if (!flag)
		{
			while (this.lightReal == null)
			{
				yield return null;
			}
			base.MakeChestNonInteractable();
		}
		yield break;
	}

	public void SetLightBrightness()
	{
	}

	public virtual void ObjectUpdate()
	{
	}

	public virtual void ObjectLateUpdate()
	{
	}
}
