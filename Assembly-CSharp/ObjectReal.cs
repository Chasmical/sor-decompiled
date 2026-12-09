using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Light2D;
using UnityEngine;
using UnityEngine.Networking;

public class ObjectReal : PlayfieldObject
{
	public int objectRealID;

	public int chestID;

	[SyncVar]
	public string direction;

	[SyncVar]
	public Vector2 startingBoxColliderSize;

	[SyncVar]
	public Vector2 startingBoxColliderOffset;

	[SyncVar]
	public Vector2 startingSpriteBoxColliderSize;

	[SyncVar]
	public Vector2 startingSpriteBoxColliderOffset;

	[SyncVar]
	public Vector3 startingObjectSpritePosition;

	[SyncVar]
	public bool destroyed;

	[SyncVar]
	public bool cantMakeFollowersAttack;

	[SyncVar]
	public int damageThreshold;

	[SyncVar]
	public float damageTotal;

	[SyncVar]
	public NetworkInstanceId objectAgentID;

	[SyncVar]
	public bool damageAccumulates = true;

	[SyncVar]
	public bool fireProof;

	[SyncVar]
	public string startingObjectSprite;

	[SyncVar]
	public NetworkInstanceId trapSwitch;

	[SyncVar]
	public int prisonObject;

	[SyncVar]
	public bool noLight;

	[SyncVar]
	public int owner;

	[SyncVar]
	public bool usedObject;

	[SyncVar]
	public bool questChest;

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

	public Vector3 particleStoppingPoint;

	public bool destroyedSimpleObject;

	public bool objectWall;

	public bool noDestroyEffects;

	public bool movingObject;

	public bool objectBeingThrown;

	public bool electronic;

	public bool canSpill = true;

	public bool usable;

	public bool plantable;

	public bool destroyableForQuest;

	public bool OnFloor;

	public bool noInterest;

	public bool noWreckage;

	public bool noShadow;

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

	public int chestMoneyTier;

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

	public TileData curTileData;

	public string objectType;

	public string colliderSize;

	public string objectRealRealName;

	public string objectRealRealName2;

	public List<ObjectSprite> extraSprites = new List<ObjectSprite>();

	public int mult_ID;

	public BoxCollider2D objectCollider;

	public BoxCollider2D objectHitbox;

	public MeshRenderer objectMeshRenderer;

	private List<Agent> AgentCollisions = new List<Agent>();

	public List<ObjectReal> potentialTraps = new List<ObjectReal>();

	public List<string> potentialTrapTypes = new List<string>();

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.objectRealID = 0;
		this.chestID = 0;
		this.Networkdirection = string.Empty;
		this.NetworkstartingBoxColliderSize = Vector2.zero;
		this.NetworkstartingBoxColliderOffset = Vector2.zero;
		this.NetworkstartingSpriteBoxColliderSize = Vector2.zero;
		this.NetworkstartingSpriteBoxColliderOffset = Vector2.zero;
		this.NetworkstartingObjectSpritePosition = Vector3.zero;
		this.Networkdestroyed = false;
		this.NetworkcantMakeFollowersAttack = false;
		this.NetworkdamageThreshold = 0;
		this.NetworkdamageTotal = 0f;
		this.NetworkobjectAgentID = NetworkInstanceId.Invalid;
		this.NetworkdamageAccumulates = true;
		this.NetworkfireProof = false;
		this.NetworkstartingObjectSprite = string.Empty;
		this.NetworktrapSwitch = NetworkInstanceId.Invalid;
		this.NetworkprisonObject = 0;
		this.NetworknoLight = false;
		this.Networkowner = 0;
		this.NetworkusedObject = false;
		this.NetworkquestChest = false;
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
		this.particleStoppingPoint = Vector3.zero;
		this.destroyedSimpleObject = false;
		this.objectWall = false;
		this.noDestroyEffects = false;
		this.movingObject = false;
		this.objectBeingThrown = false;
		this.electronic = false;
		this.canSpill = true;
		this.usable = false;
		this.plantable = false;
		this.destroyableForQuest = false;
		this.OnFloor = false;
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
		this.chestType = string.Empty;
		this.lookedInChest = false;
		this.noBrokenSprite = false;
		this.noDestroySound = false;
		this.noDamageSound = false;
		this.noDamageNoise = false;
		this.specialDestroySound = string.Empty;
		this.specialDamageSound = string.Empty;
		this.specialDestroySoundAddition = string.Empty;
		this.allowedToSteal = false;
		this.attachedToWall = false;
		this.pickUppable = false;
		this.notInOriginalLocation = false;
		this.tossedBy = null;
		this.customShadow = false;
		this.customShadowLate = false;
		this.tookTreasure = false;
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
		this.chestMoneyTier = 0;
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
		this.itemObjectStatusEffect = string.Empty;
		this.agentHiding = null;
		this.curTileData = null;
		this.objectType = string.Empty;
		this.colliderSize = string.Empty;
		this.objectRealRealName = string.Empty;
		this.objectRealRealName2 = string.Empty;
		this.extraSprites = new List<ObjectSprite>();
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
		if (this.objectMultObject != null)
		{
			this.objectMultObject.RevertAllVars();
		}
		this.AgentCollisions = new List<Agent>();
		this.potentialTraps = new List<ObjectReal>();
		this.potentialTrapTypes = new List<string>();
		this.tr.localScale = Vector3.one;
		if (this.rb != null)
		{
			this.rb.simulated = true;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		this.objectRealID = this.gc.objectRealCount++;
		this.gc.objectRealList.Add(this);
		this.gc.objectRealListWithDestroyed.Add(this);
		this.isObjectReal = true;
		this.objectCollider = base.GetComponent<BoxCollider2D>();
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
		this.objectRealID = this.gc.objectRealCount++;
		this.gc.objectRealList.Add(this);
		this.gc.objectRealListWithDestroyed.Add(this);
		this.curTileData = this.gc.tileInfo.GetTileData(this.tr.position);
		this.activeObject = false;
		this.Networkdestroyed = false;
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
		if (this.go.activeSelf)
		{
			base.StartCoroutine(this.RecycleStart2());
		}
	}

	private IEnumerator RecycleStart2()
	{
		yield return null;
		this.Start();
		if (this.objectSprite != null)
		{
			this.objectSprite.RecycleStart();
		}
		yield break;
	}

	public void DoStart()
	{
		this.Start();
	}

	protected virtual void Start()
	{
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
			this.chestID = this.gc.chestCount++;
			this.gc.chestDic.Add(this.chestID, this);
			this.gc.chestList.Add(this);
		}
		this.objectRealRealName = this.gc.nameDB.GetName(this.objectName, "Object");
		this.objectRealRealName2 = null;
		this.description = this.gc.nameDB.GetName(this.objectName, "Description");
		this.destroyForQuest = null;
		this.useForQuest = null;
		if (!this.removeClientVersion)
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
			this.gc.tileInfo.simpleObjects.Add(this.objectName);
			this.gc.tileInfo.simpleObjectPositions.Add(this.originalLocation);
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
				this.objectSprite.transform.localPosition = this.startingObjectSpritePosition;
			}
			if (this.destroyed)
			{
				base.StartCoroutine(this.DestroyObjectExtrasLate());
			}
			if (this.startingObjectSprite != string.Empty && this.startingObjectSprite != null && !this.destroyed && !this.simpleObject)
			{
				this.SetObjectSprite(this.startingObjectSprite);
			}
			if (this.objectAgentID != NetworkInstanceId.Invalid)
			{
				GameObject gameObject = ClientScene.FindLocalObject(this.objectAgentID);
				if (gameObject != null)
				{
					this.objectAgent = gameObject.GetComponent<Agent>();
					this.hasObjectAgent = true;
					base.StartCoroutine(this.SpawnObjectAgent2(this.objectAgent));
					this.objectAgent.assignedObjectReal = this;
				}
			}
			if (this.gc.challenges.Contains("RogueVision") && (!this.gc.playerAgent.movement.HasLOSObject360(this) || this.destroyed) && this.objectName != "Door" && this.objectName != "Window" && this.objectName != "Shelf")
			{
				base.StartCoroutine(this.TurnOffLightReal());
				base.StartCoroutine(this.TurnOffLightTemp());
			}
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
				if (this.gc.serverPlayer && component.isPlayer != 0 && !component.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !component.localPlayer)
				{
					return;
				}
			}
			if (!this.AgentCollisions.Contains(component) && (!this.OnFloor || (!component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.jumped)))
			{
				this.ObjectCollide(component, isTrigger);
				this.AgentCollisions.Add(component);
				base.StartCoroutine(this.AgentCollisionTimer(component));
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
		}
		else if (this.movingObject)
		{
			if (collider2D.CompareTag("Wall"))
			{
				this.ObjectCollideWall(collider2D.gameObject, isTrigger);
			}
			else if (collider2D.CompareTag("ObjectRealSprite"))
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
		if (myAction != null)
		{
			if (!(myAction == "MakeNonFunctional"))
			{
				if (!(myAction == "MakeFunctional"))
				{
					if (!(myAction == "LaptopHack"))
					{
						if (!(myAction == "HackingToolHack"))
						{
							if (myAction == "HackExplode")
							{
								this.HackExplode(causerAgent);
								this.noMoreObjectActions = true;
							}
						}
						else
						{
							this.HackingToolHack(causerAgent);
							this.noMoreObjectActions = true;
						}
					}
					else
					{
						this.LaptopHack(causerAgent);
						this.noMoreObjectActions = true;
					}
				}
				else
				{
					this.MakeFunctional();
					this.noMoreObjectActions = true;
				}
			}
			else
			{
				this.MakeNonFunctional(null);
				this.noMoreObjectActions = true;
			}
		}
	}

	public void LaptopHack(Agent agent)
	{
		if (agent.gc.serverPlayer)
		{
			if (!agent.objectMultExtraVars.superSpecialAbility && !agent.statusEffects.hasTrait("HackingMakesNoSound"))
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
			base.StartCoroutine(this.HackOwnCheck());
		}
		else
		{
			agent.objectMult.ObjectAction(this.objectNetID, "HackingToolHack");
		}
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
					this.gc.playerAgent.objectMult.CallRpcDamageSimpleObject(this.tr.position, num);
				}
				else
				{
					this.gc.playerAgent.objectMult.CallCmdDamageSimpleObject(this.tr.position, num);
				}
			}
			if (!this.damageAccumulates && !fromClient)
			{
				if (this.gc.serverPlayer)
				{
					this.DamagedObject(damagerObject, (float)num);
				}
				if (!this.gc.serverPlayer && this.lastHitByAgent != null && this.lastHitByAgent.localPlayer)
				{
					this.lastHitByAgent.objectMult.CallCmdDamageObject(this.objectNetID, num);
					if (this.damageImmediateOnClient)
					{
						this.DamagedObject(damagerObject, this.damageTotal);
					}
					if (num >= this.damageThreshold && !this.dontDestroyImmediateOnClient && !this.cantBeDestroyed)
					{
						this.DestroyMe();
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
						this.NetworkdamageTotal = this.damageTotal + (float)num;
						this.DamagedObject(damagerObject, this.damageTotal);
					}
					if (!this.gc.serverPlayer && this.lastHitByAgent != null && this.lastHitByAgent.localPlayer)
					{
						this.damageThisTick += num;
						this.lastHitByAgent.objectMult.CallCmdDamageObject(this.objectNetID, num);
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
		if (this.objectName == "Door")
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
		else if (this.objectName == "Window")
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
		if (this.destroyForQuest != null && this.gc.serverPlayer && this.lastHitByAgent != null && this.lastHitByAgent.isPlayer > 0)
		{
			this.destroyForQuest.playerTally[this.lastHitByAgent.isPlayer - 1]++;
		}
		if (this.specialDestroySound != string.Empty && this.specialDestroySound != null)
		{
			this.gc.audioHandler.Play(this, this.specialDestroySound);
		}
		else if (!this.noDestroySound)
		{
			this.gc.audioHandler.Play(this, "ObjectDestroy");
		}
		if (this.specialDestroySoundAddition != string.Empty && this.specialDestroySoundAddition != null)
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
					item.SetCantPickUp(false);
					item.containerExplosion = this.damagerExplosion;
					item.NetworkstartingChunk = this.startingChunk;
					item.NetworkstartingSector = this.startingSector;
					if (invItem.canHaveStartingOwner)
					{
						item.startingOwner = this.owner;
					}
					item.source = this;
				}
			}
			this.objectInvDatabase.DestroyAllItems();
		}
		if (!this.noWreckage && !this.notRealObject)
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = "Wreckage";
			invItem2.SetupDetails(false);
			string text;
			if (this.objectName == "Door")
			{
				Door door2 = (Door)this;
				if (door2.doorType == "Hard" || door2.doorType == "Automatic" || door2.doorType == "PanicRoom")
				{
					text = "DoorHard";
				}
				else if (door2.doorType == "DoorNoEntry")
				{
					text = "DoorNoEntry";
				}
				else
				{
					text = "Door";
				}
			}
			else if (this.objectName == "SwitchBasic")
			{
				SwitchBasic switchBasic = (SwitchBasic)this;
				if (switchBasic.countdownSwitch)
				{
					text = "SwitchBasic2";
				}
				else
				{
					text = "SwitchBasic";
				}
			}
			else if (this.objectName == "Turret")
			{
				Turret turret = (Turret)this;
				if (turret.superTurret)
				{
					text = "Turret2";
				}
				else
				{
					text = "Turret";
				}
			}
			else
			{
				text = this.objectName;
			}
			invItem2.LoadItemSprite(text + "Wreckage1");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text + "Wreckage2");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text + "Wreckage3");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text + "Wreckage4");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			invItem2.LoadItemSprite(text + "Wreckage5");
			this.gc.spawnerMain.SpawnWreckage(this.tr.position, invItem2, this, damagerObject, false);
			this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyedSmoke", this.tr.position, 0f);
		}
		if (!this.notRealObject && this.lastHitByAgent != null && this.lastHitByAgent.isPlayer > 0 && this.lastHitByAgent.localPlayer)
		{
			this.gc.stats.AddToStat(this.lastHitByAgent, "Destruction2", 1);
		}
		if (this.attachedParticleEffect != null)
		{
			ParticleSystem component = this.attachedParticleEffect.GetComponent<ParticleSystem>();
			component.emission.enabled = false;
			if (!this.destroying && !this.destroyed)
			{
				this.objectMultObject.NetworkhasParticleEffect = false;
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
			this.DestroyMe3();
		}
		catch
		{
			Debug.LogError("Error in DestroyMe3: " + this);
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
		if (otherObject.startingChunk == this.startingChunk || (otherObject.startingSector == this.startingSector && this.startingSector != 0))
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
						if (door.placedDetonatorInitial)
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
				SwitchFloor switchFloor = (SwitchFloor)otherObject;
				switchFloor.SwitchOn(myAgent);
			}
			if (otherObject.objectName == "GasVent" && (type == "GasVents" || type == null))
			{
				GasVent gasVent = (GasVent)otherObject;
				gasVent.Operate(myAgent);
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
				Safe safe = (Safe)otherObject;
				safe.UnlockSafe();
			}
		}
		yield break;
	}

	public virtual void MakeNonFunctional(PlayfieldObject damagerObject)
	{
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
			this.spr.SetSprite(newSprite);
			this.NetworkstartingObjectSprite = newSprite;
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
		this.objectSprite.meshRenderer.material = this.gc.spawnerMain.objectRealsMaterial;
		if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			this.objectSprite.objectRenderer.sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
			this.objectSprite.objectRenderer.sharedMaterial.shader = this.gc.litShader;
			this.objectSprite.meshRenderer.material.shader = this.gc.litShader;
		}
		else
		{
			this.objectSprite.objectRenderer.sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
			this.objectSprite.objectRenderer.sharedMaterial.shader = this.gc.normalShader;
			this.objectSprite.meshRenderer.material.shader = this.gc.normalShader;
		}
	}

	public void ChangeSprite(string newSprite)
	{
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
		if (effectType != null)
		{
			if (effectType == "FlashingRepeatedly")
			{
				this.startedFlashing = true;
				this.objectSprite.flashingRepeatedly = true;
			}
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
		this.ChangeObjectRealName(realName1, string.Empty);
	}

	public void ChangeObjectRealName(string realName1, string realName2)
	{
		if (realName2 == string.Empty)
		{
			this.objectRealRealName = realName1;
			this.objectRealRealName2 = realName1;
		}
		else
		{
			this.objectRealRealName = realName1 + " " + realName2;
			this.objectRealRealName2 = realName1 + "\n" + realName2;
		}
	}

	public IEnumerator FindTraps()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			ObjectReal objectReal = this.gc.objectRealList[i];
			if (this.startingChunk == objectReal.startingChunk || (this.startingSector == objectReal.startingSector && this.startingSector != 0))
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
		if (this.objectName == "LaserEmitter")
		{
			LaserEmitter laserEmitter = (LaserEmitter)this;
			laserEmitter.SetupAfterLoadComplete();
		}
		yield break;
	}

	public void TrapOperate(Agent myAgent)
	{
		if (this.potentialTraps.Count > 0)
		{
			string text = this.potentialTrapTypes[global::UnityEngine.Random.Range(0, this.potentialTraps.Count)];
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
		if (this.functional)
		{
			return false;
		}
		this.interactingAgent.SayDialogue("ObjectBroken");
		base.StopInteraction();
		return true;
	}

	public void ShiftTowardWalls()
	{
		this.ShiftTowardWalls(string.Empty);
	}

	public void ShiftTowardWalls(string myDir)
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
		int num;
		int num2;
		this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num, out num2);
		if (this.gc.tileInfo.tileArray[num, num2 + 1].wallMaterial != wallMaterialType.None && (myDir == string.Empty || myDir == "S"))
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + this.shiftAmountN, base.transform.position.z);
		}
		if (this.gc.tileInfo.tileArray[num, num2 - 1].wallMaterial != wallMaterialType.None && (myDir == string.Empty || myDir == "N"))
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y - this.shiftAmountS, base.transform.position.z);
		}
		if (this.gc.tileInfo.tileArray[num - 1, num2].wallMaterial != wallMaterialType.None && (myDir == string.Empty || myDir == "E"))
		{
			base.transform.position = new Vector3(base.transform.position.x - this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
		}
		if (this.gc.tileInfo.tileArray[num + 1, num2].wallMaterial != wallMaterialType.None && (myDir == string.Empty || myDir == "W"))
		{
			base.transform.position = new Vector3(base.transform.position.x + this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
		}
		this.AdjustZ();
	}

	public void ShiftTowardWallsExclusive(string tempDir)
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
		int num;
		int num2;
		this.gc.tileInfo.tilemapWalls.GetTileAtPosition(new Vector2(base.transform.position.x, base.transform.position.y), out num, out num2);
		if (this.gc.tileInfo.tileArray[num, num2 + 1].wallMaterial != wallMaterialType.None && (tempDir == "N" || tempDir == "S"))
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + this.shiftAmountN, base.transform.position.z);
		}
		else if (this.gc.tileInfo.tileArray[num, num2 - 1].wallMaterial != wallMaterialType.None && (tempDir == "N" || tempDir == "S"))
		{
			base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y - this.shiftAmountS, base.transform.position.z);
		}
		else if (this.gc.tileInfo.tileArray[num - 1, num2].wallMaterial != wallMaterialType.None && (tempDir == "E" || tempDir == "W"))
		{
			base.transform.position = new Vector3(base.transform.position.x - this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
		}
		else if (this.gc.tileInfo.tileArray[num + 1, num2].wallMaterial != wallMaterialType.None && (tempDir == "E" || tempDir == "W"))
		{
			base.transform.position = new Vector3(base.transform.position.x + this.shiftAmountEW, base.transform.position.y, base.transform.position.z);
		}
		this.AdjustZ();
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
				this.spr.GetComponent<Renderer>().sortingLayerName = "Floors";
				Vector3 vector = new Vector3(base.transform.position.x, base.transform.position.y, -0.3f);
				base.transform.position = vector;
				base.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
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
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
			yield return null;
		}
		if (!this.destroyed && !this.destroying)
		{
			if (!this.noShadow)
			{
				if (this.objectShadow == null)
				{
					this.objectShadow = global::UnityEngine.Object.Instantiate<tk2dSprite>(this.gc.spawnerMain.objectShadowPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.spr.transform);
				}
				else
				{
					this.objectShadow.transform.SetParent(this.spr.transform);
				}
				this.objectShadow.transform.localPosition = new Vector3(0.04f, 0.04f, 0f);
				this.objectShadow.SetSprite(this.spr.GetSpriteIdByName(this.spr.CurrentSprite.name));
				if (this.tr.localScale.x < 0f)
				{
					this.objectShadow.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				Material material = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.normalObjectShaderMaterial);
				material.shader = this.gc.litShader;
				this.objectShadow.GetComponent<Renderer>().sharedMaterial = material;
			}
			if (this.customShadow)
			{
				if (this.objectShadowCustom == null)
				{
					this.objectShadowCustom = global::UnityEngine.Object.Instantiate<tk2dSprite>(this.gc.spawnerMain.objectShadowPrefab, this.tr.position, Quaternion.Euler(0f, 0f, 0f), this.spr.transform);
				}
				else
				{
					this.objectShadowCustom.transform.SetParent(this.spr.transform);
				}
				this.objectShadowCustom.transform.localPosition = new Vector3(0f, -0.08f, 0f);
				this.objectShadowCustom.color = new Color32(0, 0, 0, 96);
				if (this.objectName == "Door")
				{
					this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName("DoorShadow"));
				}
				else if (this.animates)
				{
					string empty = string.Empty;
					if (this.direction != "S" && this.fourDirection)
					{
						empty = this.direction;
					}
					this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName(this.objectName + empty + "Shadow"));
				}
				else
				{
					this.objectShadowCustom.SetSprite(this.spr.GetSpriteIdByName(this.spr.CurrentSprite.name + "Shadow"));
				}
				if (this.tr.localScale.x < 0f)
				{
					this.objectShadowCustom.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(this.gc.spawnerMain.normalObjectShaderMaterial);
				material2.shader = this.gc.litShader;
				this.objectShadowCustom.GetComponent<Renderer>().sharedMaterial = material2;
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
			if ((quest.chunkTarget == this.startingChunk && quest.questType != "Retrieve" && quest.questType != "RetrieveDontKill" && quest.questType != "FindBombs") || quest.chunkQuestGiver == this.startingChunk || quest.chunkQuestEnder == this.startingChunk)
			{
				this.objectInvDatabase.ClearInventory(false);
				this.objectInvDatabase.FillChest(true);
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
		if (this.graphUpdateScene.GetBounds().center != Vector3.zero)
		{
			this.graphUpdateScene.Apply();
		}
		if (this.gc.objectPools)
		{
			if (this.gc.poolsScene.CanPoolObject(this.objectName) && !this.gc.multiplayerMode)
			{
				base.gameObject.SetActive(false);
			}
			else
			{
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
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
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		this.RemoveMe();
		yield break;
	}

	protected IEnumerator RemoveIfChunkHasQuest()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		foreach (Quest quest in this.gc.quests.mainQuestList)
		{
			if ((quest.chunkTarget == this.startingChunk && quest.questType != "Retrieve" && quest.questType != "RetrieveDontKill" && quest.questType != "FindBombs") || quest.chunkQuestGiver == this.startingChunk || quest.chunkQuestEnder == this.startingChunk)
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.startingChunk == this.startingChunk && agent.inventory.HasItem("SafeCombination"))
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

	protected IEnumerator RemoveUseObjectIfNoQuest()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		if (this.useForQuest == null && this.gc.serverPlayer)
		{
			this.RemoveMe();
		}
		yield break;
	}

	protected IEnumerator RemoveDestroyObjectIfNoQuest()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		if (this.destroyForQuest == null && this.gc.serverPlayer)
		{
			this.RemoveMe();
		}
		yield break;
	}

	protected IEnumerator RemoveIfNextToObject()
	{
		do
		{
			yield return null;
		}
		while (!this.gc.loadComplete);
		bool doRemove = false;
		if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.88f, this.tr.position.y), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.88f, this.tr.position.y + 0.32f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.88f, this.tr.position.y - 0.32f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, 0f)))
		{
			doRemove = true;
		}
		else if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.88f, this.tr.position.y), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.88f, this.tr.position.y + 0.32f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.88f, this.tr.position.y - 0.32f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, 0f)))
		{
			doRemove = true;
		}
		else if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.32f, this.tr.position.y + 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.32f, this.tr.position.y + 0.64f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x, this.tr.position.y + 0.88f, 0f)))
		{
			doRemove = true;
		}
		else if ((this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.32f, this.tr.position.y - 0.64f), "ObjectReal", "Any") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.32f, this.tr.position.y - 0.64f), "ObjectReal", "Any")) && !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x, this.tr.position.y - 0.88f, 0f)))
		{
			doRemove = true;
		}
		if (doRemove)
		{
			this.RemoveMe();
		}
		yield break;
	}

	public IEnumerator SpawnObjectAgentAtStart()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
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
			if (this.objectName == "Door")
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
			this.objectAgent.Networkdead = true;
			this.objectAgent.DestroyMe();
			this.objectAgent = null;
			this.hasObjectAgent = false;
		}
	}

	public void UseObjectForQuest(Agent myAgent)
	{
		this.usedQuestObject = myAgent;
		this.NetworkusedObject = true;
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
			ParticleSystem component = this.attachedParticleEffect.GetComponent<ParticleSystem>();
			component.emission.enabled = false;
			this.objectMultObject.NetworkhasParticleEffect = false;
		}
	}

	public void SetTileOwner()
	{
		base.StartCoroutine(this.SetTileOwner2());
	}

	private IEnumerator SetTileOwner2()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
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
				}
				else
				{
					myAgent.agentHelperTr.position = new Vector3(position.x - 3f, position.y);
				}
			}
			else
			{
				Vector3 position2 = myAgent.tr.position;
				float z = myAgent.tr.eulerAngles.z;
				if (z > 90f && z < 270f)
				{
					myAgent.agentHelperTr.position = new Vector3(position2.x - 3f, position2.y);
				}
				else
				{
					myAgent.agentHelperTr.position = new Vector3(position2.x + 3f, position2.y);
				}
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
			}
			else
			{
				myAgent.agentHelperTr.position = new Vector3(position3.x, position3.y - 3f);
			}
		}
		else
		{
			Vector3 position4 = myAgent.tr.position;
			float z2 = myAgent.tr.eulerAngles.z;
			if (z2 > 0f && z2 < 180f)
			{
				myAgent.agentHelperTr.position = new Vector3(position4.x, position4.y + 3f);
			}
			else
			{
				myAgent.agentHelperTr.position = new Vector3(position4.x, position4.y - 3f);
			}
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
			if (damagerObject.playfieldObjectType == "Item")
			{
				Item item = (Item)damagerObject;
				Agent hitCauser = item.owner;
				if (hitCauser == null)
				{
					hitCauser = item.hitCauser;
				}
				if (hitCauser != null && hitCauser.isPlayer > 0 && !hitCauser.localPlayer)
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
				this.objectMultObject.CallRpcSayDialogueObject(myMessage, false);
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
			this.hackExploding = true;
			bool flag = false;
			if (causerAgent != null && causerAgent.isPlayer > 0 && !causerAgent.localPlayer)
			{
				flag = true;
			}
			Explosion explosion = this.gc.spawnerMain.SpawnExplosion(null, this.tr.position, "Normal", false, -1, false, flag);
			explosion.realSource = this;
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
		if (buttonText != null)
		{
			if (buttonText == "HackExplode")
			{
				this.HackExplode(this.interactingAgent);
			}
		}
	}

	public void HackObject(Agent agent)
	{
		if (agent.agentName == "Hacker" && (agent.objectMultExtraVars.superSpecialAbility || agent.statusEffects.hasTrait("HackImmediate")))
		{
			base.ShowObjectButtons();
		}
		else
		{
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.interactingUsingItem, 2f, false, "Hacking"));
		}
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

	private void UNetVersion()
	{
	}

	public string Networkdirection
	{
		get
		{
			return this.direction;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.direction, 2048U);
		}
	}

	public Vector2 NetworkstartingBoxColliderSize
	{
		get
		{
			return this.startingBoxColliderSize;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.startingBoxColliderSize, 4096U);
		}
	}

	public Vector2 NetworkstartingBoxColliderOffset
	{
		get
		{
			return this.startingBoxColliderOffset;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.startingBoxColliderOffset, 8192U);
		}
	}

	public Vector2 NetworkstartingSpriteBoxColliderSize
	{
		get
		{
			return this.startingSpriteBoxColliderSize;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.startingSpriteBoxColliderSize, 16384U);
		}
	}

	public Vector2 NetworkstartingSpriteBoxColliderOffset
	{
		get
		{
			return this.startingSpriteBoxColliderOffset;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.startingSpriteBoxColliderOffset, 32768U);
		}
	}

	public Vector3 NetworkstartingObjectSpritePosition
	{
		get
		{
			return this.startingObjectSpritePosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.startingObjectSpritePosition, 65536U);
		}
	}

	public bool Networkdestroyed
	{
		get
		{
			return this.destroyed;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.destroyed, 131072U);
		}
	}

	public bool NetworkcantMakeFollowersAttack
	{
		get
		{
			return this.cantMakeFollowersAttack;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.cantMakeFollowersAttack, 262144U);
		}
	}

	public int NetworkdamageThreshold
	{
		get
		{
			return this.damageThreshold;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.damageThreshold, 524288U);
		}
	}

	public float NetworkdamageTotal
	{
		get
		{
			return this.damageTotal;
		}
		[param: In]
		set
		{
			base.SetSyncVar<float>(value, ref this.damageTotal, 1048576U);
		}
	}

	public NetworkInstanceId NetworkobjectAgentID
	{
		get
		{
			return this.objectAgentID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.objectAgentID, 2097152U);
		}
	}

	public bool NetworkdamageAccumulates
	{
		get
		{
			return this.damageAccumulates;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.damageAccumulates, 4194304U);
		}
	}

	public bool NetworkfireProof
	{
		get
		{
			return this.fireProof;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.fireProof, 8388608U);
		}
	}

	public string NetworkstartingObjectSprite
	{
		get
		{
			return this.startingObjectSprite;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.startingObjectSprite, 16777216U);
		}
	}

	public NetworkInstanceId NetworktrapSwitch
	{
		get
		{
			return this.trapSwitch;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.trapSwitch, 33554432U);
		}
	}

	public int NetworkprisonObject
	{
		get
		{
			return this.prisonObject;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.prisonObject, 67108864U);
		}
	}

	public bool NetworknoLight
	{
		get
		{
			return this.noLight;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.noLight, 134217728U);
		}
	}

	public int Networkowner
	{
		get
		{
			return this.owner;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.owner, 268435456U);
		}
	}

	public bool NetworkusedObject
	{
		get
		{
			return this.usedObject;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.usedObject, 536870912U);
		}
	}

	public bool NetworkquestChest
	{
		get
		{
			return this.questChest;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.questChest, 1073741824U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.direction);
			writer.Write(this.startingBoxColliderSize);
			writer.Write(this.startingBoxColliderOffset);
			writer.Write(this.startingSpriteBoxColliderSize);
			writer.Write(this.startingSpriteBoxColliderOffset);
			writer.Write(this.startingObjectSpritePosition);
			writer.Write(this.destroyed);
			writer.Write(this.cantMakeFollowersAttack);
			writer.WritePackedUInt32((uint)this.damageThreshold);
			writer.Write(this.damageTotal);
			writer.Write(this.objectAgentID);
			writer.Write(this.damageAccumulates);
			writer.Write(this.fireProof);
			writer.Write(this.startingObjectSprite);
			writer.Write(this.trapSwitch);
			writer.WritePackedUInt32((uint)this.prisonObject);
			writer.Write(this.noLight);
			writer.WritePackedUInt32((uint)this.owner);
			writer.Write(this.usedObject);
			writer.Write(this.questChest);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.direction);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingBoxColliderSize);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingBoxColliderOffset);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingSpriteBoxColliderSize);
		}
		if ((base.syncVarDirtyBits & 32768U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingSpriteBoxColliderOffset);
		}
		if ((base.syncVarDirtyBits & 65536U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingObjectSpritePosition);
		}
		if ((base.syncVarDirtyBits & 131072U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.destroyed);
		}
		if ((base.syncVarDirtyBits & 262144U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.cantMakeFollowersAttack);
		}
		if ((base.syncVarDirtyBits & 524288U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.damageThreshold);
		}
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.damageTotal);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectAgentID);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.damageAccumulates);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.fireProof);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingObjectSprite);
		}
		if ((base.syncVarDirtyBits & 33554432U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.trapSwitch);
		}
		if ((base.syncVarDirtyBits & 67108864U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.prisonObject);
		}
		if ((base.syncVarDirtyBits & 134217728U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.noLight);
		}
		if ((base.syncVarDirtyBits & 268435456U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.owner);
		}
		if ((base.syncVarDirtyBits & 536870912U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.usedObject);
		}
		if ((base.syncVarDirtyBits & 1073741824U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.questChest);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.direction = reader.ReadString();
			this.startingBoxColliderSize = reader.ReadVector2();
			this.startingBoxColliderOffset = reader.ReadVector2();
			this.startingSpriteBoxColliderSize = reader.ReadVector2();
			this.startingSpriteBoxColliderOffset = reader.ReadVector2();
			this.startingObjectSpritePosition = reader.ReadVector3();
			this.destroyed = reader.ReadBoolean();
			this.cantMakeFollowersAttack = reader.ReadBoolean();
			this.damageThreshold = (int)reader.ReadPackedUInt32();
			this.damageTotal = reader.ReadSingle();
			this.objectAgentID = reader.ReadNetworkId();
			this.damageAccumulates = reader.ReadBoolean();
			this.fireProof = reader.ReadBoolean();
			this.startingObjectSprite = reader.ReadString();
			this.trapSwitch = reader.ReadNetworkId();
			this.prisonObject = (int)reader.ReadPackedUInt32();
			this.noLight = reader.ReadBoolean();
			this.owner = (int)reader.ReadPackedUInt32();
			this.usedObject = reader.ReadBoolean();
			this.questChest = reader.ReadBoolean();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 2048) != 0)
		{
			this.direction = reader.ReadString();
		}
		if ((num & 4096) != 0)
		{
			this.startingBoxColliderSize = reader.ReadVector2();
		}
		if ((num & 8192) != 0)
		{
			this.startingBoxColliderOffset = reader.ReadVector2();
		}
		if ((num & 16384) != 0)
		{
			this.startingSpriteBoxColliderSize = reader.ReadVector2();
		}
		if ((num & 32768) != 0)
		{
			this.startingSpriteBoxColliderOffset = reader.ReadVector2();
		}
		if ((num & 65536) != 0)
		{
			this.startingObjectSpritePosition = reader.ReadVector3();
		}
		if ((num & 131072) != 0)
		{
			this.destroyed = reader.ReadBoolean();
		}
		if ((num & 262144) != 0)
		{
			this.cantMakeFollowersAttack = reader.ReadBoolean();
		}
		if ((num & 524288) != 0)
		{
			this.damageThreshold = (int)reader.ReadPackedUInt32();
		}
		if ((num & 1048576) != 0)
		{
			this.damageTotal = reader.ReadSingle();
		}
		if ((num & 2097152) != 0)
		{
			this.objectAgentID = reader.ReadNetworkId();
		}
		if ((num & 4194304) != 0)
		{
			this.damageAccumulates = reader.ReadBoolean();
		}
		if ((num & 8388608) != 0)
		{
			this.fireProof = reader.ReadBoolean();
		}
		if ((num & 16777216) != 0)
		{
			this.startingObjectSprite = reader.ReadString();
		}
		if ((num & 33554432) != 0)
		{
			this.trapSwitch = reader.ReadNetworkId();
		}
		if ((num & 67108864) != 0)
		{
			this.prisonObject = (int)reader.ReadPackedUInt32();
		}
		if ((num & 134217728) != 0)
		{
			this.noLight = reader.ReadBoolean();
		}
		if ((num & 268435456) != 0)
		{
			this.owner = (int)reader.ReadPackedUInt32();
		}
		if ((num & 536870912) != 0)
		{
			this.usedObject = reader.ReadBoolean();
		}
		if ((num & 1073741824) != 0)
		{
			this.questChest = reader.ReadBoolean();
		}
	}
}
