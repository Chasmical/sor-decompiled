using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Item : PlayfieldObject
{
	public Movement movement;

	public int itemID;

	public int belongsToUID;

	public Agent owner;

	public Agent thrower;

	public Agent throwerReal;

	public Agent hitCauser;

	public PlayfieldObject source;

	public int startingOwner;

	public bool fellInHole;

	public bool canHitOwner = true;

	public int throwDamage;

	public int throwDamageMod;

	public float pause = -50f;

	public bool destroying;

	public int prisonObject;

	public InvItem invItem;

	public bool pickingUp;

	public bool dangerPenalty;

	public bool beingThrown;

	public int dangerPenaltyAmount;

	public bool underwater;

	public bool wasAirborne;

	public bool canCleanUp;

	public bool boomboxPlaying;

	public tk2dSprite itemImage;

	public tk2dSprite itemImageReal;

	public tk2dSprite shadowImage;

	public Transform itemImageTransform;

	public Transform itemImageRealTransform;

	public Renderer shadowRenderer;

	public MeshRenderer itemMeshRenderer;

	public ItemHitbox itemHitbox;

	public CircleCollider2D itemCollider;

	public CircleCollider2D itemHitboxCollider;

	public Collider2D myCollider2D;

	public Transform spriteTr;

	public Transform spriteRealTr;

	public float originalShadowPos;

	public Transform shadowTr;

	public GameObject shadowGO;

	public Explosion containerExplosion;

	public string wallType;

	public Animator animator;

	public ParticleEffect attachedParticleEffect;

	public bool otherDamageMode;

	public bool turnedIntoWreckage2;

	public ObjectReal itemObject;

	public bool overHole;

	public bool destroyedForReal;

	public Transform itemHelperTr;

	public float timeSinceSpawn;

	public Tube cameFromTube;

	public GameObject depthMask;

	public bool onIce;

	public bool isRealItem;

	public bool isGiblet;

	public bool isFactoryItem;

	public bool hasItemObject;

	public TileData curTileData;

	public TileData curTileDataLower;

	public Vector2 previousPosTileDataCheck;

	public bool hasLightTemp;

	public ItemHitboxStay itemHitboxStay;

	public int timeInWall;

	public bool destroySafeguard;

	public bool destroyingFromClient;

	public bool didExplode;

	public bool dontStealFromGround;

	public bool didFakeStart;

	public int lightBrightnessTiming;

	public bool noJump;

	public float timeInLevelAirborne;

	public int justPlayedJumpIntoWater;

	public bool streamingOutOfView;

	public bool streamingItemMoving;

	public Vector2 streamingSavePos;

	private bool awoken;

	private bool doTempAwake;

	private int oldLightAlpha;

	private bool cantExitWater;

	public string itemName
	{
		get
		{
			return this.objectMultItem.itemName;
		}
		set
		{
			this.objectMultItem.NetworkitemName = value;
		}
	}

	public bool cantPickUp
	{
		get
		{
			return this.objectMultItem.cantPickUp;
		}
		set
		{
			this.objectMultItem.NetworkcantPickUp = value;
		}
	}

	public int itemCount
	{
		get
		{
			return this.objectMultItem.itemCount;
		}
		set
		{
			this.objectMultItem.NetworkitemCount = value;
		}
	}

	public string firstContents
	{
		get
		{
			return this.objectMultItem.firstContents;
		}
		set
		{
			this.objectMultItem.NetworkfirstContents = value;
		}
	}

	public bool justSpilled
	{
		get
		{
			return this.objectMultItem.justSpilled;
		}
		set
		{
			this.objectMultItem.NetworkjustSpilled = value;
		}
	}

	public bool dangerous
	{
		get
		{
			return this.objectMultItem.dangerous;
		}
		set
		{
			this.objectMultItem.Networkdangerous = value;
		}
	}

	public bool flashingRepeatedly
	{
		get
		{
			return this.objectMultItem.flashingRepeatedly;
		}
		set
		{
			this.objectMultItem.NetworkflashingRepeatedly = value;
		}
	}

	public bool shaking
	{
		get
		{
			return this.objectMultItem.shaking;
		}
		set
		{
			this.objectMultItem.Networkshaking = value;
		}
	}

	public bool airborne
	{
		get
		{
			return this.objectMultItem.airborne;
		}
		set
		{
			this.objectMultItem.Networkairborne = value;
		}
	}

	public NetworkInstanceId ownerID
	{
		get
		{
			return this.objectMultItem.ownerID;
		}
		set
		{
			this.objectMultItem.NetworkownerID = value;
		}
	}

	public string spriteName
	{
		get
		{
			return this.objectMultItem.spriteName;
		}
		set
		{
			this.objectMultItem.NetworkspriteName = value;
		}
	}

	public bool clientActionsAfterDrop
	{
		get
		{
			return this.objectMultItem.clientActionsAfterDrop;
		}
		set
		{
			this.objectMultItem.NetworkclientActionsAfterDrop = value;
		}
	}

	public virtual void UseItem()
	{
	}

	public void DropItem()
	{
	}

	public void EquipItem()
	{
	}

	protected override void Awake()
	{
		if (!this.awoken)
		{
			this.RealAwake();
		}
	}

	public void RealAwake()
	{
		if (this.awoken)
		{
			return;
		}
		base.Awake();
		if (!this.awoken)
		{
			this.objectSprite.Awake();
		}
		this.awoken = true;
		if (base.CompareTag("Item"))
		{
			this.isItem = true;
			base.functional = true;
		}
		else
		{
			this.isWreckage = true;
		}
		this.itemImageTransform = base.transform.GetChild(0).transform;
		this.itemImageReal = this.itemImageTransform.GetChild(0).GetComponent<tk2dSprite>();
		this.itemImageRealTransform = this.itemImageReal.GetComponent<Transform>();
		this.itemHitbox = this.itemImageTransform.GetComponent<ItemHitbox>();
		this.itemHitboxStay = this.itemHitbox.GetComponent<ItemHitboxStay>();
		this.movement = base.GetComponent<Movement>();
		this.itemCollider = base.GetComponent<CircleCollider2D>();
		if (!this.gc.serverPlayer)
		{
			this.itemCollider.enabled = false;
		}
		this.animator = base.transform.GetChild(0).GetComponent<Animator>();
		this.itemHitboxCollider = base.transform.GetChild(0).GetComponent<CircleCollider2D>();
		this.myCollider2D = base.GetComponent<Collider2D>();
		this.depthMask = base.transform.GetChild(0).transform.Find("DepthMask").gameObject;
		if (base.CompareTag("Item"))
		{
			this.isRealItem = true;
		}
		if (this.isRealItem)
		{
			this.itemHelperTr = this.tr.Find("ItemHelper").transform;
		}
		this.spriteTr = base.transform.GetChild(0).transform;
		this.spriteRealTr = this.spriteTr.GetChild(0).transform;
		this.shadowTr = this.spriteTr.Find("Shadow").transform;
		this.shadowGO = this.spriteTr.Find("Shadow").gameObject;
		this.shadowImage = this.shadowGO.GetComponent<tk2dSprite>();
		try
		{
			this.itemMeshRenderer = this.itemHitbox.GetComponent<MeshRenderer>();
		}
		catch
		{
		}
		this.shadowRenderer = this.shadowGO.GetComponent<Renderer>();
		this.originalShadowPos = this.shadowTr.localPosition.y;
		this.playfieldObjectType = "Item";
		this.objectMultItem = base.GetComponent<ObjectMultItem>();
		this.playfieldObjectItem = this;
		this.animator.enabled = false;
		if (this.gc.activePooling)
		{
			this.animator.enabled = false;
			this.itemCollider.enabled = false;
			this.itemHitboxCollider.enabled = false;
			this.rb.simulated = false;
			this.rb.isKinematic = true;
			this.objectSprite.GetComponent<Rigidbody2D>().simulated = false;
			this.objectSprite.GetComponent<Rigidbody2D>().isKinematic = false;
		}
		if (this.gc.serverPlayer)
		{
			this.TempAwake();
		}
	}

	public void TempAwake()
	{
		if (!this.gc.loadComplete)
		{
			this.doTempAwake = true;
			this.go.SetActive(true);
			base.StartCoroutine(this.TempAwake2());
		}
	}

	private IEnumerator TempAwake2()
	{
		yield return null;
		this.go.SetActive(false);
		this.doTempAwake = false;
		yield break;
	}

	public void RecycleAwakeClient()
	{
		this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
		this.isItem = true;
		this.itemCollider.enabled = false;
		this.animator.enabled = false;
		this.destroyingFromClient = false;
		this.turnedIntoWreckage2 = false;
		this.boomboxPlaying = false;
		this.didExplode = false;
		this.rogueVisionSeen = false;
		this.rogueVisionInvisible = false;
		this.fellInHole = false;
		this.overHole = false;
		this.onIce = false;
		this.burnt = false;
		this.lightBrightnessTiming = 0;
		this.timeSinceSpawn = 0f;
		this.noJump = false;
		this.timeInLevelAirborne = 0f;
		this.justPlayedJumpIntoWater = 0;
		this.streamingOutOfView = false;
		this.streamingItemMoving = false;
		this.streamingSavePos = Vector2.zero;
		this.tr.parent = this.gc.spawnerMain.itemTransform;
		base.name = this.itemName + " (" + this.UID.ToString() + ")";
		if (this.gc.tileInfo.GetTileData(this.tr.position).water)
		{
			this.animator.enabled = true;
			if (!this.gc.loadComplete)
			{
				this.animator.Play("ItemFloat", -1, 0f);
			}
			else
			{
				this.animator.Play("ItemFloat", 0, global::UnityEngine.Random.Range(0f, 1f));
			}
		}
		else
		{
			this.animator.Play("ItemStop", -1, 0f);
		}
		CircleCollider2D component = base.GetComponent<CircleCollider2D>();
		CircleCollider2D component2 = this.spriteTr.GetComponent<CircleCollider2D>();
		string colliderSize = this.invItem.colliderSize;
		if (colliderSize == null || !(colliderSize == "Big"))
		{
			component.radius = 0.16f;
			component.offset = new Vector2(0f, 0f);
			component2.radius = 0.32f;
			component2.offset = new Vector2(0f, 0f);
		}
		this.FakeStart();
	}

	public override void Interact(Agent agent)
	{
		if (!this.go.activeSelf)
		{
			return;
		}
		base.Interact(agent);
		if (!this.cantPickUp && this.invItem.itemType != "NonItem" && !this.airborne)
		{
			bool flag = false;
			bool flag2 = false;
			if (agent.isPlayer != 0 && !agent.localPlayer)
			{
				flag = true;
			}
			if (!agent.inventory.AddItemAtEmptySlot(this.invItem, true, false) && (!this.gc.serverPlayer || agent.isPlayer == 0 || agent.localPlayer))
			{
				flag2 = true;
			}
			Debug.Log(string.Concat(new string[]
			{
				"Attempted Add Item: ",
				this.invItem.invItemName,
				" - ",
				flag2.ToString(),
				" - ",
				agent.inventory.HasItem(this.invItem.invItemName).ToString()
			}));
			if (flag2 && !flag)
			{
				agent.inventory.PlayerFullResponse(agent);
				this.interactingAgent = null;
				base.someoneInteracting = false;
				return;
			}
			if (flag2 && flag)
			{
				Debug.LogError("Added item to failsafe list: " + this.invItem.invItemName);
				agent.inventory.failsafeItemList.Add(this.invItem);
				agent.objectMult.AddItem(this.invItem, 0);
			}
			this.invItem.agent = agent;
			this.invItem.database = agent.inventory;
			if (this.gc.serverPlayer)
			{
				this.invItem.ShowPickingUpText(agent);
			}
			if (this.interactingAgent.localPlayer)
			{
				this.gc.playerControl.pressedInteractTime[this.interactingAgent.isPlayer - 1] = 0f;
			}
			if (!this.invItem.CanSteal(agent))
			{
				this.invItem.stealable = false;
				this.invItem.treasureVal = 0;
			}
			else if (this.invItem.treasureVal > 1)
			{
				if (!this.invItem.questItem)
				{
					agent.skillPoints.AddPoints("FindTreasure", this.invItem.treasureVal);
					agent.skillPoints.RemoveTreasureVal(this.invItem.treasureVal);
				}
				this.invItem.treasureVal = 1;
				this.invItem.stealable = false;
				this.gc.stats.AddToStat(agent, "StoleItems", 1);
			}
			else if (this.invItem.stealable && this.invItem.treasureVal == 0)
			{
				this.invItem.stealable = false;
				if (!this.invItem.questItem)
				{
					if (this.invItem.StealFromInnocent(agent))
					{
						agent.skillPoints.AddPoints("StealPointsNegative", 1);
					}
					else
					{
						agent.skillPoints.AddPoints("StealPoints", 1);
					}
				}
				this.gc.stats.AddToStat(agent, "StoleItems", 1);
			}
			this.pickingUp = true;
			if (this.startingOwner != 0 && (this.startingOwner != 888 || !agent.statusEffects.hasStatusEffect("AboveTheLaw")) && !agent.statusEffects.hasTrait("NoStealPenalty"))
			{
				this.gc.OwnCheck(agent, this.go, "Normal", 0);
			}
			this.DestroyMe();
			agent.inventory.PlayPickupSound(agent, this.invItem);
		}
	}

	private void OnEnable()
	{
		if (!this.gc.serverPlayer && base.CompareTag("Item") && !this.destroyingFromClient)
		{
			this.DoEnable();
		}
	}

	public void DoEnable()
	{
		if (!this.gc.activePooling)
		{
			GameController gc = this.gc;
			int num = gc.itemCount;
			gc.itemCount = num + 1;
			this.itemID = num;
			if (base.CompareTag("Item"))
			{
				this.gc.itemDic.Add(this.itemID, this);
				this.gc.itemList.Add(this);
				this.itemCollider.enabled = true;
				this.itemHitboxCollider.enabled = true;
				this.isRealItem = true;
				this.fakeActive = true;
				if (this.rb.isKinematic)
				{
					this.rb.isKinematic = false;
				}
			}
			else
			{
				this.gc.wreckageList.Add(this);
			}
		}
		if (this.networkTransform != null)
		{
			this.networkTransform.enabled = true;
		}
		this.curPosition = this.tr.position;
		this.destroySafeguard = false;
		this.turnedIntoWreckage2 = false;
		this.burnt = false;
		if (this.gc.serverPlayer)
		{
			try
			{
				base.transform.parent = this.gc.itemsNest.transform;
			}
			catch
			{
			}
			try
			{
				this.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
				this.danger.GetComponent<GraphUpdateScene>().Apply();
				this.gc.tileInfo.RefreshPenalties(this.danger.tr.position);
			}
			catch
			{
			}
			if (!this.gc.activePooling)
			{
				this.itemCollider.enabled = true;
				if (this.objectSprite.itemHitbox != null)
				{
					this.objectSprite.itemHitbox.enabled = true;
				}
			}
			this.fire = null;
			this.animator.enabled = false;
			this.belongsToUID = 0;
			this.owner = null;
			this.thrower = null;
			this.throwerReal = null;
			this.source = null;
			this.startingOwner = 0;
			this.timer = -1f;
			this.cantPickUp = false;
			base.functional = true;
			this.fellInHole = false;
			this.overHole = false;
			this.itemCount = 0;
			this.throwDamage = 0;
			this.throwDamageMod = 0;
			this.pause = -50f;
			this.destroying = false;
			this.prisonObject = 0;
			this.invItem = null;
			this.canHitOwner = true;
			base.interactable = true;
			this.pickingUp = false;
			this.justSpilled = false;
			this.airborne = false;
			this.wasAirborne = false;
			this.beingThrown = false;
			this.dangerPenalty = false;
			this.otherDamageMode = false;
			this.containerExplosion = null;
			this.interactingAgent = null;
			base.someoneInteracting = false;
			this.makeObjectsHaveColliders = false;
			this.important = false;
			this.itemHitbox.item = this;
			this.hazardType = "";
			this.mouseable = true;
			this.overHole = false;
			this.itemObject = null;
			this.hasItemObject = false;
			this.destroyedForReal = false;
			this.rogueVisionSeen = false;
			this.rogueVisionInvisible = false;
			this.cameFromTube = null;
			this.onIce = false;
			this.isRealItem = false;
			this.isGiblet = false;
			this.isWreckage = false;
			this.isFactoryItem = false;
			if (this.rb.isKinematic)
			{
				this.rb.isKinematic = false;
			}
			this.rb.drag = 5f;
			this.danger = null;
			this.hasDanger = false;
			this.canCleanUp = false;
			this.boomboxPlaying = false;
			this.timeInWall = 0;
			this.destroyingFromClient = false;
			this.didExplode = false;
			this.dontStealFromGround = false;
			this.didFakeStart = false;
			this.lightBrightnessTiming = 0;
			this.timeSinceSpawn = 0f;
			this.noJump = false;
			this.timeInLevelAirborne = 0f;
			this.justPlayedJumpIntoWater = 0;
			this.streamingOutOfView = false;
			this.streamingItemMoving = false;
			this.streamingSavePos = Vector2.zero;
			return;
		}
		if (!this.gc.activePooling)
		{
			if (base.CompareTag("Item"))
			{
				this.isRealItem = true;
				return;
			}
		}
		else if (this.gc.loadComplete || !this.gc.debugMode)
		{
			GameController gc2 = this.gc;
			int num = gc2.itemCount;
			gc2.itemCount = num + 1;
			this.itemID = num;
			if (base.CompareTag("Item"))
			{
				this.gc.itemDic.Add(this.itemID, this);
				this.gc.itemList.Add(this);
				this.itemCollider.enabled = true;
				this.itemHitboxCollider.enabled = true;
				this.isRealItem = true;
				this.fakeActive = true;
				return;
			}
			this.gc.wreckageList.Add(this);
		}
	}

	private void OnDisable()
	{
	}

	public override void FakeSetActive()
	{
		base.FakeSetActive();
		GameController gc = this.gc;
		int itemCount = gc.itemCount;
		gc.itemCount = itemCount + 1;
		this.itemID = itemCount;
		if (base.CompareTag("Item"))
		{
			this.gc.itemDic.Add(this.itemID, this);
			this.gc.itemList.Add(this);
		}
		else
		{
			this.gc.wreckageList.Add(this);
		}
		this.itemCollider.enabled = true;
		this.itemHitboxCollider.enabled = true;
		this.shadowRenderer.enabled = true;
		this.OnEnable();
	}

	public override void FakeSetInactive()
	{
		base.FakeSetInactive();
		this.OnDisable();
	}

	private void Start()
	{
		if (!this.gc.serverPlayer)
		{
			this.FakeStart();
		}
	}

	public void FakeStart()
	{
		this.didFakeStart = true;
		if (this.gc.multiplayerMode && base.CompareTag("Item"))
		{
			this.objectNetID = base.GetComponent<NetworkIdentity>().netId;
		}
		if (!this.hasLightTemp)
		{
			this.gc.spawnerMain.SetLighting(this);
		}
		if (this.lightTemp != null)
		{
			this.hasLightTemp = true;
		}
		if (this.itemName == "BearTrapPark" && this.hasLightTemp)
		{
			this.lightTemp.tr.localScale = new Vector3(2f, 2f, 1f);
		}
		else if (this.hasLightTemp)
		{
			this.lightTemp.tr.localScale = Vector3.one;
		}
		if (!base.CompareTag("Wreckage"))
		{
			if (!this.gc.serverPlayer)
			{
				this.invItem = new InvItem();
				this.invItem.invItemName = this.itemName;
				this.invItem.invItemCount = this.itemCount;
				if (this.firstContents != "" && this.firstContents != null && !this.invItem.contents.Contains(this.firstContents))
				{
					this.invItem.contents.Add(this.firstContents);
				}
				this.invItem.SetupDetails(false);
				if (this.invItem.invItemName == "TossItem")
				{
					this.invItem.spriteName = this.spriteName;
					this.itemImageReal.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
					this.itemImageReal.SetSprite(this.gc.spawnerMain.objectSprites, this.invItem.spriteName);
				}
				else
				{
					this.gc.spawnerMain.SpawnItemSprite(this.invItem, this.itemImageReal, this);
				}
				this.itemImageTransform.localPosition = Vector3.zero;
				if (this.justSpilled && base.CompareTag("Item") && !this.underwater && !this.noJump)
				{
					this.animator.enabled = true;
					this.animator.Play("ItemJump 1", -1, 0f);
				}
				else if (this.underwater)
				{
					this.animator.enabled = true;
					if (!this.gc.loadComplete)
					{
						this.animator.Play("ItemFloat", -1, 0f);
					}
					else
					{
						this.animator.Play("ItemFloat", 0, global::UnityEngine.Random.Range(0f, 1f));
					}
				}
				else
				{
					this.animator.enabled = false;
					this.itemImageRealTransform.localPosition = Vector3.zero;
				}
				this.invItem.slotNum = -1;
				if (this.dangerous && !this.invItem.dontFlash)
				{
					this.objectSprite.dangerous = true;
				}
				if (this.flashingRepeatedly)
				{
					this.objectSprite.flashingRepeatedly = true;
				}
				if (this.ownerID != NetworkInstanceId.Invalid)
				{
					GameObject gameObject = ClientScene.FindLocalObject(this.ownerID);
					if (gameObject != null)
					{
						this.owner = gameObject.GetComponent<Agent>();
					}
				}
				if (this.owner != null)
				{
					Physics2D.IgnoreCollision(base.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), this.owner.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), true);
					Physics2D.IgnoreCollision(base.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), this.owner.tr.Find("AgentItemCollider").GetComponent<BoxCollider2D>().GetComponent<Collider2D>(), true);
				}
				if (this.clientActionsAfterDrop)
				{
					this.ActionsAfterDrop();
				}
				if (!this.cantPickUp)
				{
					this.SetCantPickUp(false);
				}
			}
			if (base.CompareTag("Item"))
			{
				if (this.gc.serverPlayer && this.invItem != null)
				{
					if (this.invItem.rechargeAmount > 0 && this.invItem.invItemCount > 1)
					{
						this.RechargeItem();
					}
					if (this.invItem.rechargeAmountInverse > 0 && this.invItem.invItemCount < this.invItem.rechargeAmountInverse)
					{
						this.RechargeItemInverse();
					}
				}
				if (this.invItem.noShadow)
				{
					this.shadowTr.GetComponent<MeshRenderer>().enabled = false;
				}
				else
				{
					this.shadowTr.GetComponent<MeshRenderer>().enabled = true;
				}
				if (this.invItem.itemType == "NonItem")
				{
					this.SetCantPickUp(true);
				}
				if ((this.invItem.invItemName == "Money" || this.invItem.isWeapon) && this.go.activeSelf)
				{
					base.StartCoroutine(this.DetermineIfOnList());
				}
				MeshRenderer component = this.itemImageReal.GetComponent<MeshRenderer>();
				if (!base.RogueVisionCheck())
				{
					this.rogueVisionSeen = false;
					this.rogueVisionInvisible = true;
					component.enabled = false;
					this.shadowTr.GetComponent<MeshRenderer>().enabled = false;
					if (this.lightTemp != null)
					{
						this.lightTemp.GetComponent<MeshRenderer>().enabled = false;
					}
					if (this.lightReal != null)
					{
						this.lightReal.gameObject.SetActive(false);
						return;
					}
				}
				else if (!component.enabled)
				{
					component.enabled = true;
				}
			}
		}
	}

	public IEnumerator DetermineIfOnList()
	{
		yield return new WaitForSeconds(2f);
		if (this.go.activeSelf && !this.fellInHole)
		{
			bool flag = true;
			if (this.source != null && this.source.isAgent && this.source.playfieldObjectAgent.isPlayer != 0)
			{
				flag = false;
			}
			if (flag)
			{
				if (this.invItem.isWeapon && !this.invItem.Categories.Contains("NotRealWeapons") && !this.invItem.Categories.Contains("NPCsCantPickUp") && this.invItem.invItemCount > 0 && !this.cantPickUp)
				{
					if (!this.gc.weaponList.Contains(this))
					{
						this.gc.weaponList.Add(this);
					}
				}
				else if (this.invItem.invItemName == "Money" && !this.gc.moneyList.Contains(this))
				{
					this.gc.moneyList.Add(this);
				}
			}
		}
		yield break;
	}

	public void SetCanHitOwner()
	{
		if (!this.canHitOwner)
		{
			if (this.owner != null)
			{
				Physics2D.IgnoreCollision(this.myCollider2D, this.owner.myCollider2D, false);
				Physics2D.IgnoreCollision(this.myCollider2D, this.owner.agentItemCollider, false);
			}
			this.canHitOwner = true;
		}
	}

	private void OnCollisionEnter2D(Collision2D other)
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		this.SetCanHitOwner();
		if (this.rb.velocity.magnitude > 0.001f && !this.justSpilled && this.isRealItem)
		{
			Noise noise = null;
			if (this.gc.serverPlayer)
			{
				if (this.go.layer == 19)
				{
					noise = this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, null, null, this.thrower);
					if (this.isRealItem)
					{
						if (!other.collider.CompareTag("AgentItemCollider") || !this.invItem.noSoundOnAgentHit)
						{
							this.gc.audioHandler.Play(this, "ItemHitItem");
						}
						this.TouchAnything(null);
					}
				}
				else
				{
					noise = this.gc.spawnerMain.SpawnNoise(this.tr.position, 0f, null, null, this.thrower);
					if (this.isRealItem)
					{
						if (this.rb.velocity.magnitude > 4f && (!other.collider.CompareTag("AgentItemCollider") || !this.invItem.noSoundOnAgentHit) && this.timeSinceSpawn > 0.1f)
						{
							this.gc.audioHandler.Play(this, "ItemHitItem");
						}
						this.TouchAnything(null);
					}
				}
			}
			if (other.collider.CompareTag("Agent"))
			{
				Agent component = other.collider.GetComponent<Agent>();
				if (this.gc.serverPlayer && component.isPlayer > 0 && !component.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !component.localPlayer)
				{
					return;
				}
				if (!component.statusEffects.hasTrait("DontTriggerFloorHazards") && !component.jumped && !component.dead)
				{
					this.TouchMe(component, "Agent");
					return;
				}
			}
			else if (other.collider.CompareTag("ObjectReal") || other.collider.CompareTag("MovingObjectItemCollider"))
			{
				if (!this.gc.serverPlayer)
				{
					return;
				}
				ObjectReal objectReal;
				if (other.collider.CompareTag("ObjectReal"))
				{
					objectReal = other.collider.GetComponent<ObjectReal>();
				}
				else
				{
					objectReal = other.collider.transform.parent.GetComponent<ObjectReal>();
				}
				if (noise != null)
				{
					noise.transform.position = objectReal.FindDamageNoisePos(objectReal.tr.position);
				}
				if (!objectReal.notRealObject && (!objectReal.bulletsCanPass || !(objectReal.objectName != "Window")))
				{
					this.TouchMe(objectReal, "ObjectReal");
					if (this.go.layer == 19)
					{
						objectReal.Damage(this);
						if (objectReal.destroying || objectReal.justDamaged)
						{
							this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", objectReal.tr.position, this.tr.eulerAngles.z);
							if (this.thrower != null && this.thrower.isPlayer > 0 && this.thrower.localPlayer)
							{
								this.gc.ScreenShake(0.2f, 80f, objectReal.tr.position, this.thrower);
								this.gc.FreezeFrames(1);
							}
						}
						if (!objectReal.bulletsCanPass)
						{
							this.Damage(objectReal);
						}
						if (this.thrower != null)
						{
							this.gc.OwnCheck(this.thrower, other.gameObject, "Normal", 1);
							return;
						}
					}
				}
			}
			else if (other.collider.CompareTag("AgentItemCollider"))
			{
				Agent component2 = other.collider.transform.parent.GetComponent<Agent>();
				if (this.gc.serverPlayer && component2.isPlayer > 0 && !component2.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !component2.localPlayer)
				{
					return;
				}
				if (!component2.ghost && this.invItem.itemType != "NonItem")
				{
					bool flag = true;
					if (this.thrower != null)
					{
						flag = this.thrower.DontHitAlignedCheck(component2);
					}
					if (!component2.dead && flag)
					{
						this.TouchMe(component2, "AgentItemCollider");
					}
					if (!component2.dead)
					{
						if (flag)
						{
							component2.Damage(this);
						}
						if (this.isRealItem && !this.invItem.noSoundOnAgentHit)
						{
							this.gc.audioHandler.Play(this, "MeleeHitAgentSmallClients");
						}
						if (this.thrower != null && flag && this.thrower.statusEffects.hasStatusEffect("KillerThrower") && !this.Explode())
						{
							this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
							this.DestroyMeFromClient();
						}
						if (!component2.disappeared && !component2.sleeping && component2.oma.sittingDir == 0)
						{
							if (this.itemObject != null)
							{
								component2.movement.KnockBackItem(this.go, 12f, this);
							}
							else
							{
								component2.movement.KnockBackItem(this.go, 6f, this);
							}
							this.gc.playerControl.Vibrate(component2.isPlayer, 0.1f, 0.075f);
						}
					}
					else if (!component2.disappeared && !component2.sleeping && component2.oma.sittingDir == 0)
					{
						component2.movement.KnockBack(this.go, Mathf.Clamp(this.rb.velocity.magnitude / 4f * 50f, 0f, 150f), component2);
					}
					if (this.owner != null)
					{
						if (component2.justDied && ((component2.isPlayer > 0 && component2.localPlayer) || (this.owner.isPlayer > 0 && this.owner.localPlayer)))
						{
							this.gc.ScreenShake(0.25f, 160f, component2.tr.position, this.thrower);
							this.gc.FreezeFrames(2);
						}
						else if ((component2.isPlayer > 0 && component2.localPlayer) || (this.owner.isPlayer > 0 && this.owner.localPlayer))
						{
							this.gc.ScreenShake(0.2f, 80f, component2.tr.position, this.thrower);
							this.gc.FreezeFrames(1);
						}
					}
					if (flag)
					{
						this.Damage(component2);
					}
					if (!component2.dontHate && component2 != this.thrower && this.thrower != null && component2.isPlayer == 0)
					{
						if (this.gc.levelType == "Tutorial")
						{
							if (this.itemName == "Rock")
							{
								this.gc.tutorial.RockedResistanceLeader(component2);
							}
						}
						else if (!this.thrower.invisible)
						{
							component2.relationships.AddStrikes(this.thrower, 1);
						}
					}
					component2.dontHate = false;
					return;
				}
			}
			else if (other.collider.CompareTag("Wall"))
			{
				if (!this.gc.serverPlayer)
				{
					return;
				}
				if (this.go.layer == 19)
				{
					this.Damage(null);
				}
				if (this.rb.velocity.magnitude > 4f)
				{
					this.gc.audioHandler.Play(this, "ItemHitItem");
					this.TouchAnything(null);
				}
			}
		}
	}

	public override void Damage(PlayfieldObject damagerObject)
	{
		this.Damage(damagerObject, false);
	}

	public override void Damage(PlayfieldObject damagerObject, bool fromClient)
	{
		base.Damage(damagerObject, fromClient);
		if (this.invItem.specialDamage)
		{
			this.SpecialDamage(damagerObject);
		}
		if (this.invItem.incendiaryDamage && damagerObject != null && (this.dangerous || this.objectSprite.flashingRepeatedly) && (damagerObject.CompareTag("Explosion") || damagerObject.CompareTag("Fire") || damagerObject.CompareTag("Bullet")))
		{
			this.IncendiaryDamage(damagerObject);
		}
	}

	public void ThrowAsWeapon()
	{
		this.objectSprite.useWithItemB[0] = false;
		this.objectSprite.useWithItemB[1] = false;
		this.objectSprite.useWithItemB[2] = false;
		this.objectSprite.useWithItemB[3] = false;
		string itemName = this.itemName;
		if (itemName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(itemName);
			if (num <= 2060602153U)
			{
				if (num <= 470250717U)
				{
					if (num != 99416484U)
					{
						if (num != 393202694U)
						{
							if (num == 470250717U)
							{
								if (itemName == "GrenadeEMP")
								{
									this.timer = 1f;
									base.interactable = false;
									this.SetCantPickUp(true);
									this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
									this.hasDanger = true;
									this.dangerPenaltyAmount = 0;
									this.danger.avoidInCombat = false;
									this.objectSprite.flashingRepeatedly = true;
									this.makeObjectsHaveColliders = true;
									this.gc.objectModifyEnvironmentList.Add(this);
								}
							}
						}
						else if (itemName == "BananaPeel")
						{
							base.interactable = false;
							this.SetCantPickUp(true);
							this.objectSprite.dangerous = true;
						}
					}
					else if (itemName == "BearTrap")
					{
						base.interactable = false;
						this.SetCantPickUp(true);
						this.objectSprite.dangerous = true;
					}
				}
				else if (num <= 913360285U)
				{
					if (num != 826438737U)
					{
						if (num == 913360285U)
						{
							if (itemName == "Grenade")
							{
								this.timer = 1f;
								base.interactable = false;
								this.SetCantPickUp(true);
								this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
								this.hasDanger = true;
								this.dangerPenaltyAmount = 0;
								this.danger.avoidInCombat = false;
								this.objectSprite.flashingRepeatedly = true;
								this.makeObjectsHaveColliders = true;
								this.gc.objectModifyEnvironmentList.Add(this);
							}
						}
					}
					else if (itemName == "StickyMine")
					{
						base.interactable = false;
						this.SetCantPickUp(true);
						this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
						this.hasDanger = true;
					}
				}
				else if (num != 1092807015U)
				{
					if (num == 2060602153U)
					{
						if (itemName == "TossItem")
						{
							base.interactable = false;
							this.SetCantPickUp(true);
						}
					}
				}
				else if (itemName == "GrenadeWarp")
				{
					this.timer = 1f;
					base.interactable = false;
					this.SetCantPickUp(true);
					this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
					this.hasDanger = true;
					this.dangerPenaltyAmount = 0;
					this.danger.avoidInCombat = false;
					this.objectSprite.flashingRepeatedly = true;
					this.makeObjectsHaveColliders = true;
					this.gc.objectModifyEnvironmentList.Add(this);
				}
			}
			else if (num <= 3380562620U)
			{
				if (num <= 3034593030U)
				{
					if (num != 2652616719U)
					{
						if (num == 3034593030U)
						{
							if (!(itemName == "Shuriken"))
							{
							}
						}
					}
					else if (itemName == "LandMine")
					{
						base.interactable = false;
						this.SetCantPickUp(true);
						this.objectSprite.dangerous = true;
						this.makeObjectsHaveColliders = true;
						this.gc.objectModifyEnvironmentList.Add(this);
					}
				}
				else if (num != 3125253844U)
				{
					if (num == 3380562620U)
					{
						if (itemName == "GrenadeKnocker")
						{
							this.timer = 1f;
							base.interactable = false;
							this.SetCantPickUp(true);
							this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
							this.hasDanger = true;
							this.dangerPenaltyAmount = 0;
							this.danger.avoidInCombat = false;
							this.objectSprite.flashingRepeatedly = true;
							this.makeObjectsHaveColliders = true;
							this.gc.objectModifyEnvironmentList.Add(this);
						}
					}
				}
				else if (!(itemName == "Rock"))
				{
				}
			}
			else if (num <= 3851879866U)
			{
				if (num != 3674808079U)
				{
					if (num == 3851879866U)
					{
						if (itemName == "ParalyzerTrap")
						{
							base.interactable = false;
							this.SetCantPickUp(true);
							this.objectSprite.dangerous = true;
						}
					}
				}
				else if (itemName == "MolotovCocktail")
				{
					base.interactable = false;
					this.SetCantPickUp(true);
					this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
					this.danger.avoidInCombat = false;
					this.hasDanger = true;
					this.makeObjectsHaveColliders = true;
					this.gc.objectModifyEnvironmentList.Add(this);
				}
			}
			else if (num != 4106657569U)
			{
				if (num == 4247431801U)
				{
					if (itemName == "GrenadeDizzy")
					{
						this.timer = 1f;
						base.interactable = false;
						this.SetCantPickUp(true);
						this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
						this.hasDanger = true;
						this.dangerPenaltyAmount = 0;
						this.danger.avoidInCombat = false;
						this.objectSprite.flashingRepeatedly = true;
						this.makeObjectsHaveColliders = true;
						this.gc.objectModifyEnvironmentList.Add(this);
					}
				}
			}
			else if (itemName == "TripMine")
			{
				base.interactable = false;
				this.SetCantPickUp(true);
				this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Large");
				this.hasDanger = true;
			}
		}
		if (this.objectSprite.dangerous)
		{
			this.dangerous = true;
		}
		if (this.objectSprite.flashingRepeatedly)
		{
			this.flashingRepeatedly = true;
		}
	}

	public void SpecialDamage(PlayfieldObject damagerObject)
	{
		if ((this.invItem.invItemName == "Syringe" || (this.invItem.itemType == "Consumable" && this.invItem.Categories.Contains("Drugs"))) && damagerObject != null)
		{
			if (damagerObject.objectName == "AirConditioner")
			{
				((AirConditioner)damagerObject).CreateGas(this.invItem);
				this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
				this.DestroyMeFromClient();
			}
			else if (damagerObject.objectName == "WaterPump")
			{
				WaterPump waterPump = (WaterPump)damagerObject;
				waterPump.SpreadPoisonStart(this.invItem, false);
				if (waterPump.lake != null)
				{
					waterPump.lake.SpreadPoisonStart(this.invItem, false, this.invItem.agent);
				}
				else if (waterPump.lakeList.Count > 0)
				{
					for (int i = 0; i < waterPump.lakeList.Count; i++)
					{
						waterPump.lakeList[i].SpreadPoisonStart(this.invItem, false, this.invItem.agent);
					}
				}
				this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
				this.DestroyMeFromClient();
			}
		}
		string invItemName = this.invItem.invItemName;
		if (invItemName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
			if (num <= 1538296615U)
			{
				if (num <= 393202694U)
				{
					if (num != 99416484U)
					{
						if (num == 225907190U)
						{
							invItemName == "Syringe";
							return;
						}
						if (num != 393202694U)
						{
							return;
						}
						if (!(invItemName == "BananaPeel"))
						{
							return;
						}
						if (damagerObject != null)
						{
							if (damagerObject.CompareTag("Agent"))
							{
								Agent agent = (Agent)damagerObject;
								if (!agent.dead && !agent.sleeping && agent.oma.sittingDir == 0 && !this.underwater && !agent.underWater)
								{
									agent.Trip(this);
									this.gc.audioHandler.Play(agent, "Slip");
									this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
									this.DestroyMeFromClient();
								}
							}
							damagerObject.CompareTag("Item");
							return;
						}
					}
					else
					{
						if (!(invItemName == "BearTrap"))
						{
							return;
						}
						if (damagerObject != null && damagerObject.CompareTag("Agent"))
						{
							Agent agent2 = (Agent)damagerObject;
							if (!agent2.dead || agent2.justDied)
							{
								this.invItem.addStatusEffect(agent2, this.owner);
								this.gc.audioHandler.Play(agent2, "BearTrapSnap");
								this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
								this.DestroyMeFromClient();
								return;
							}
						}
					}
				}
				else if (num <= 1249126044U)
				{
					if (num == 792042037U)
					{
						invItemName == "Whiskey";
						return;
					}
					if (num != 1249126044U)
					{
						return;
					}
					invItemName == "RagePoison";
					return;
				}
				else
				{
					if (num == 1379998224U)
					{
						invItemName == "Flask";
						return;
					}
					if (num != 1538296615U)
					{
						return;
					}
					invItemName == "ResurrectionShampoo";
					return;
				}
			}
			else if (num <= 2652616719U)
			{
				if (num != 2060602153U)
				{
					if (num != 2312878903U)
					{
						if (num != 2652616719U)
						{
							return;
						}
						if (!(invItemName == "LandMine"))
						{
							return;
						}
						if (this.airborne && damagerObject != null && damagerObject.playfieldObjectType == "Agent")
						{
							this.Explode();
							return;
						}
					}
					else
					{
						if (!(invItemName == "Boombox"))
						{
							return;
						}
						if (this.cantPickUp)
						{
							base.functional = false;
							this.animator.enabled = false;
							if (this.stateIndicator != null)
							{
								this.stateIndicator.StateIndicatorOff();
							}
							for (int j = 0; j < this.gc.noiseList.Count; j++)
							{
								if (this.gc.noiseList[j].playfieldObject != null && this.gc.noiseList[j].playfieldObject.objectName == "Boombox")
								{
									this.gc.noiseList[j].DestroyMe();
								}
							}
							this.StopItemAudio();
							return;
						}
					}
				}
				else
				{
					if (!(invItemName == "TossItem"))
					{
						return;
					}
					bool flag = true;
					if (damagerObject != null && damagerObject.CompareTag("Item"))
					{
						flag = false;
					}
					if (flag)
					{
						if (this.itemObject != null)
						{
							if (damagerObject != null && damagerObject.CompareTag("Agent"))
							{
								Agent agent3 = (Agent)damagerObject;
								if (this.itemObject.objectName == "Gravestone" && agent3.dead && this.thrower != null)
								{
									if (this.thrower.localPlayer && this.thrower.isPlayer != 0)
									{
										this.gc.unlocks.DoUnlockEarly("KillWithGravestone", "Extra");
									}
									else if (this.gc.multiplayerMode && this.thrower.isPlayer != 0)
									{
										this.thrower.objectMult.CallRpcUnlockEarly("KillWithGravestone", "Extra");
									}
								}
								if (this.itemObject.itemObjectStatusEffect != "" && this.itemObject.itemObjectStatusEffect != null)
								{
									agent3.statusEffects.AddStatusEffect(this.itemObject.itemObjectStatusEffect, this.thrower);
								}
								if (this.gc.percentChance(20))
								{
									agent3.statusEffects.AddStatusEffect("Dizzy");
								}
								else if (this.gc.percentChance(5))
								{
									agent3.statusEffects.AddStatusEffect("DizzyB");
								}
							}
							this.itemObject.tr.position = this.tr.position;
							this.itemObject.DestroyMe(this.owner);
							this.gc.OwnCheck(this.owner, this.itemObject.go, "Normal", 1);
							this.itemObject = null;
							this.hasItemObject = false;
						}
						this.gc.spawnerMain.SpawnNoise(this.tr.position, 1f, this, null);
						this.DestroyMeFromClient();
					}
				}
			}
			else if (num <= 3034593030U)
			{
				if (num != 2859225292U)
				{
					if (num != 3034593030U)
					{
						return;
					}
					if (!(invItemName == "Shuriken"))
					{
						return;
					}
					if (damagerObject != null && damagerObject.CompareTag("Agent"))
					{
						Agent agent4 = (Agent)damagerObject;
						this.gc.audioHandler.Play(agent4, "MeleeHitAgentCutSmallClients");
						this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
						if (agent4.inhuman || agent4.mechFilled || agent4.mechEmpty)
						{
							this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellow", agent4.tr.position, this.tr.eulerAngles.z);
							this.gc.playerAgent.objectMultPlayfield.SpawnParticleEffect("BloodHitYellow", agent4.tr.position, this.tr.eulerAngles.z, false, agent4);
						}
						else
						{
							this.gc.spawnerMain.SpawnParticleEffect("BloodHit", agent4.tr.position, this.tr.eulerAngles.z);
							this.gc.playerAgent.objectMultPlayfield.SpawnParticleEffect("BloodHit", agent4.tr.position, this.tr.eulerAngles.z, false, agent4);
						}
						this.DestroyMeFromClient();
						return;
					}
				}
				else
				{
					if (!(invItemName == "BearTrapPark"))
					{
						return;
					}
					if (damagerObject != null && damagerObject.CompareTag("Agent"))
					{
						Agent agent5 = (Agent)damagerObject;
						if (!agent5.dead || agent5.justDied)
						{
							this.invItem.addStatusEffect(agent5, this.owner);
							this.gc.audioHandler.Play(agent5, "BearTrapSnap");
							this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
							this.DestroyMeFromClient();
							return;
						}
					}
				}
			}
			else if (num != 3125253844U)
			{
				if (num != 3851879866U)
				{
					return;
				}
				if (!(invItemName == "ParalyzerTrap"))
				{
					return;
				}
				if (damagerObject != null && damagerObject.CompareTag("Agent"))
				{
					Agent agent6 = (Agent)damagerObject;
					if (!agent6.dead || agent6.justDied)
					{
						this.invItem.addStatusEffect(agent6, this.owner);
						this.gc.audioHandler.Play(agent6, "Paralyzer");
						this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
						if (this.owner != null && agent6.movement.HasLOSAgent360(this.owner) && !this.owner.invisible)
						{
							agent6.relationships.AddRelHate(this.owner, 5);
						}
						this.DestroyMeFromClient();
						return;
					}
				}
			}
			else
			{
				if (!(invItemName == "Rock"))
				{
					return;
				}
				if (damagerObject != null && damagerObject.CompareTag("Agent"))
				{
					Agent agent7 = (Agent)damagerObject;
					this.gc.spawnerMain.SpawnParticleEffect("ObjectDestroyed", this.tr.position, this.tr.eulerAngles.z);
					if (agent7.inhuman || agent7.mechFilled || agent7.mechEmpty)
					{
						this.gc.spawnerMain.SpawnParticleEffect("BloodHitYellow", agent7.tr.position, this.tr.eulerAngles.z);
						this.gc.playerAgent.objectMultPlayfield.SpawnParticleEffect("BloodHitYellow", agent7.tr.position, this.tr.eulerAngles.z, false, agent7);
					}
					else
					{
						this.gc.spawnerMain.SpawnParticleEffect("BloodHit", agent7.tr.position, this.tr.eulerAngles.z);
						this.gc.playerAgent.objectMultPlayfield.SpawnParticleEffect("BloodHit", agent7.tr.position, this.tr.eulerAngles.z, false, agent7);
					}
					this.DestroyMeFromClient();
					return;
				}
			}
		}
	}

	public void StopItemAudio()
	{
		if (this.invItem != null)
		{
			string invItemName = this.invItem.invItemName;
			if (invItemName != null)
			{
				if (invItemName == "Boombox")
				{
					this.gc.audioHandler.StopOnClients(this, "Boombox");
					return;
				}
				if (!(invItemName == "Fireworks"))
				{
					return;
				}
				this.gc.audioHandler.StopOnClients(this, "FireworksLoop");
			}
		}
	}

	public void IncendiaryDamage(PlayfieldObject damagerObject)
	{
		string invItemName = this.invItem.invItemName;
		if (invItemName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
			if (num <= 2652616719U)
			{
				if (num <= 913360285U)
				{
					if (num != 470250717U)
					{
						if (num != 913360285U)
						{
							return;
						}
						if (!(invItemName == "Grenade"))
						{
							return;
						}
						this.Explode();
						return;
					}
					else
					{
						if (!(invItemName == "GrenadeEMP"))
						{
							return;
						}
						this.Explode();
						return;
					}
				}
				else if (num != 1092807015U)
				{
					if (num != 2652616719U)
					{
						return;
					}
					if (!(invItemName == "LandMine"))
					{
						return;
					}
					this.Explode();
					return;
				}
				else
				{
					if (!(invItemName == "GrenadeWarp"))
					{
						return;
					}
					this.Explode();
					return;
				}
			}
			else if (num <= 3477275435U)
			{
				if (num != 3380562620U)
				{
					if (num != 3477275435U)
					{
						return;
					}
					if (!(invItemName == "RemoteBomb"))
					{
						return;
					}
					this.Explode();
					return;
				}
				else
				{
					if (!(invItemName == "GrenadeKnocker"))
					{
						return;
					}
					this.Explode();
					return;
				}
			}
			else if (num != 3674808079U)
			{
				if (num != 4056824405U)
				{
					if (num != 4247431801U)
					{
						return;
					}
					if (!(invItemName == "GrenadeDizzy"))
					{
						return;
					}
					this.Explode();
					return;
				}
				else
				{
					if (!(invItemName == "SlaveHelmet"))
					{
						return;
					}
					this.Explode();
					return;
				}
			}
			else
			{
				if (!(invItemName == "MolotovCocktail"))
				{
					return;
				}
				this.Explode();
			}
		}
	}

	public void TimeRunOut()
	{
		string invItemName = this.invItem.invItemName;
		if (invItemName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
			if (num <= 913360285U)
			{
				if (num <= 470250717U)
				{
					if (num != 222467740U)
					{
						if (num != 470250717U)
						{
							return;
						}
						if (!(invItemName == "GrenadeEMP"))
						{
							return;
						}
						this.Explode();
						return;
					}
					else
					{
						if (!(invItemName == "MonkeyBarrel"))
						{
							return;
						}
						if (this.danger != null)
						{
							this.danger.DestroyMe(false);
						}
						for (int i = 0; i < 3; i++)
						{
							Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(this.tr.position, null, 0f, 0.32f, true, false), null, "Gorilla", "MonkeyBarrel", null);
							agent.SpawnParticleEffect("Spawn", agent.tr.position);
						}
						this.gc.audioHandler.Play(this, "ExplodeMonkeyBarrel");
						this.DestroyMe();
						return;
					}
				}
				else if (num != 776091476U)
				{
					if (num != 913360285U)
					{
						return;
					}
					if (!(invItemName == "Grenade"))
					{
						return;
					}
					this.Explode();
					return;
				}
				else
				{
					if (!(invItemName == "TimeBomb"))
					{
						return;
					}
					this.Explode();
					return;
				}
			}
			else if (num <= 1982138149U)
			{
				if (num != 1092807015U)
				{
					if (num != 1982138149U)
					{
						return;
					}
					if (!(invItemName == "Fireworks"))
					{
						return;
					}
					base.StartCoroutine(this.FireworksDisplay());
				}
				else
				{
					if (!(invItemName == "GrenadeWarp"))
					{
						return;
					}
					this.Explode();
					return;
				}
			}
			else if (num != 3380562620U)
			{
				if (num != 4247431801U)
				{
					return;
				}
				if (!(invItemName == "GrenadeDizzy"))
				{
					return;
				}
				this.Explode();
				return;
			}
			else
			{
				if (!(invItemName == "GrenadeKnocker"))
				{
					return;
				}
				this.Explode();
				return;
			}
		}
	}

	public bool Explode()
	{
		if (!this.didExplode)
		{
			this.didExplode = true;
			string itemName = this.itemName;
			if (itemName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(itemName);
				if (num <= 1092807015U)
				{
					if (num <= 776091476U)
					{
						if (num != 470250717U)
						{
							if (num == 776091476U)
							{
								if (itemName == "TimeBomb")
								{
									Explosion explosion = this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Huge", false, -1, false, true);
									explosion.agent = this.owner;
									explosion.realSource = this;
									this.DestroyMeFromClient();
									return true;
								}
							}
						}
						else if (itemName == "GrenadeEMP")
						{
							this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "EMP", false, -1, false, true).agent = this.owner;
							this.DestroyMeFromClient();
							return true;
						}
					}
					else if (num != 913360285U)
					{
						if (num == 1092807015U)
						{
							if (itemName == "GrenadeWarp")
							{
								this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Warp", false, -1, false, true).agent = this.owner;
								this.DestroyMeFromClient();
								return true;
							}
						}
					}
					else if (itemName == "Grenade")
					{
						this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Normal", false, -1, false, true).agent = this.owner;
						this.DestroyMeFromClient();
						return true;
					}
				}
				else if (num <= 3380562620U)
				{
					if (num != 2652616719U)
					{
						if (num == 3380562620U)
						{
							if (itemName == "GrenadeKnocker")
							{
								this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Knocker", false, -1, false, true).agent = this.owner;
								this.DestroyMeFromClient();
								return true;
							}
						}
					}
					else if (itemName == "LandMine")
					{
						Explosion explosion2;
						if (this.gc.serverPlayer)
						{
							explosion2 = this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Normal", false, -1, false, true);
						}
						else
						{
							explosion2 = this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Normal", false, -1, false, false);
						}
						explosion2.agent = this.owner;
						explosion2.realSource = this;
						this.DestroyMeFromClient();
						return true;
					}
				}
				else if (num != 3477275435U)
				{
					if (num != 3674808079U)
					{
						if (num == 4247431801U)
						{
							if (itemName == "GrenadeDizzy")
							{
								this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Dizzy", false, -1, false, true).agent = this.owner;
								this.DestroyMeFromClient();
								return true;
							}
						}
					}
					else if (itemName == "MolotovCocktail")
					{
						this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "FireBomb", false, -1, false, true).agent = this.owner;
						this.DestroyMeFromClient();
						return true;
					}
				}
				else if (itemName == "RemoteBomb")
				{
					string text = "Normal";
					if (this.owner != null && (this.owner.statusEffects.hasTrait("BigRemoteBombExplosions") || (this.owner.oma.superSpecialAbility && this.owner.agentName == "Demolitionist")))
					{
						text = "Big";
					}
					Explosion explosion3 = this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, text, false, -1, false, true);
					explosion3.agent = this.owner;
					explosion3.realSource = this;
					this.DestroyMeFromClient();
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public IEnumerator HitCauserCoroutine(Agent causerAgent)
	{
		this.hitCauser = causerAgent;
		yield return new WaitForSeconds(2f);
		if (this.hitCauser == causerAgent)
		{
			this.hitCauser = null;
		}
		yield break;
	}

	public void SetCantPickUp(bool type)
	{
		this.cantPickUp = type;
		if (type)
		{
			this.objectSprite.useWithItemB[0] = false;
			this.objectSprite.useWithItemB[1] = false;
			this.objectSprite.useWithItemB[2] = false;
			this.objectSprite.useWithItemB[3] = false;
			return;
		}
		if (!this.gc.objectGlowDisabled)
		{
			this.objectSprite.useWithItemB[0] = true;
			this.objectSprite.useWithItemB[1] = true;
			this.objectSprite.useWithItemB[2] = true;
			this.objectSprite.useWithItemB[3] = true;
		}
	}

	public IEnumerator BoomboxPlay()
	{
		float boomBoxTimer = 1f;
		while (base.functional)
		{
			boomBoxTimer -= Time.deltaTime;
			if (boomBoxTimer <= 0f)
			{
				this.gc.spawnerMain.SpawnNoise(this.tr.position, 3f, this, null).distraction = true;
				boomBoxTimer = 1f;
			}
			yield return null;
		}
		yield break;
	}

	public IEnumerator FireworksDisplay()
	{
		this.StopItemAudio();
		int num;
		for (int i = 0; i < 10; i = num + 1)
		{
			this.FireworksFire(0, 0, null);
			yield return new WaitForSeconds(global::UnityEngine.Random.Range(0.3f, 0.6f));
			num = i;
		}
		Explosion explosion = this.gc.spawnerMain.SpawnExplosion(this, this.tr.position, "Normal", false, -1, false, true);
		explosion.agent = this.owner;
		explosion.realSource = this;
		this.DestroyMeFromClient();
		yield break;
	}

	public void FireworksFire(int bulletNetID, int bulletRotation, Agent fireworksOwner)
	{
		if (fireworksOwner != null)
		{
			this.owner = fireworksOwner;
		}
		Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletStatus.Rocket, this);
		float num;
		if (this.gc.serverPlayer)
		{
			num = (float)global::UnityEngine.Random.Range(0, 359);
		}
		else
		{
			num = (float)bulletRotation;
		}
		bullet.movement.RotateToAngleTransform(num);
		bullet.movement.MoveForwardTransform(0.48f);
		this.gc.audioHandler.Play(this, "FireworksFire");
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			bullet.bulletNetID = global::UnityEngine.Random.Range(0, 10000);
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			if (this.owner != null)
			{
				networkInstanceId = this.owner.objectNetID;
			}
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "FireworksFire", num.ToString(), (float)bulletNetID, networkInstanceId);
		}
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (myAction != null && myAction == "FireworksFire")
		{
			this.FireworksFire((int)extraFloat, int.Parse(extraString), extraObject.playfieldObjectAgent);
		}
	}

	public void TouchMe(PlayfieldObject playfieldObject, string touchType)
	{
		if (this.dangerous && !this.gc.cinematic)
		{
			string invItemName = this.invItem.invItemName;
			if (invItemName != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(invItemName);
				if (num <= 2652616719U)
				{
					if (num != 99416484U)
					{
						if (num != 393202694U)
						{
							if (num != 2652616719U)
							{
								return;
							}
							if (!(invItemName == "LandMine"))
							{
								return;
							}
							if (!this.airborne && (playfieldObject.playfieldObjectType == "Agent" || playfieldObject.playfieldObjectType == "Item" || playfieldObject.playfieldObjectType == "ObjectReal"))
							{
								this.Explode();
								return;
							}
						}
						else
						{
							if (!(invItemName == "BananaPeel"))
							{
								return;
							}
							if (!this.airborne && this.cantPickUp && (playfieldObject.playfieldObjectType == "Agent" || playfieldObject.playfieldObjectType == "Item"))
							{
								this.Damage(playfieldObject);
								return;
							}
						}
					}
					else
					{
						if (!(invItemName == "BearTrap"))
						{
							return;
						}
						if (!this.airborne && this.cantPickUp && playfieldObject.playfieldObjectType == "Agent")
						{
							playfieldObject.Damage(this);
							this.Damage(playfieldObject);
							return;
						}
					}
				}
				else if (num <= 3477275435U)
				{
					if (num != 2859225292U)
					{
						if (num != 3477275435U)
						{
							return;
						}
						if (!(invItemName == "RemoteBomb"))
						{
							return;
						}
						if (!this.airborne && this.cantPickUp && touchType == "MeleeHitbox" && (playfieldObject.playfieldObjectType == "Agent" || playfieldObject.playfieldObjectType == "Item"))
						{
							if (playfieldObject.playfieldObjectType == "Agent" && !this.gc.serverPlayer)
							{
								this.owner = playfieldObject.playfieldObjectAgent;
							}
							this.Explode();
						}
					}
					else
					{
						if (!(invItemName == "BearTrapPark"))
						{
							return;
						}
						if (!this.airborne && this.cantPickUp && playfieldObject.playfieldObjectType == "Agent")
						{
							playfieldObject.Damage(this);
							this.Damage(playfieldObject);
							return;
						}
					}
				}
				else if (num != 3674808079U)
				{
					if (num != 3851879866U)
					{
						return;
					}
					if (!(invItemName == "ParalyzerTrap"))
					{
						return;
					}
					if (!this.airborne && this.cantPickUp && playfieldObject.playfieldObjectType == "Agent")
					{
						playfieldObject.Damage(this);
						this.Damage(playfieldObject);
						return;
					}
				}
				else
				{
					if (!(invItemName == "MolotovCocktail"))
					{
						return;
					}
					if (!this.airborne && this.cantPickUp && (playfieldObject.playfieldObjectType == "Agent" || playfieldObject.playfieldObjectType == "Item"))
					{
						this.Explode();
						return;
					}
				}
			}
		}
	}

	public void TouchAnything(PlayfieldObject playfieldObject)
	{
		if (playfieldObject != null && playfieldObject.objectName == "Window")
		{
			return;
		}
		if (!this.gc.cinematic)
		{
			string invItemName = this.invItem.invItemName;
			if (invItemName != null && invItemName == "MolotovCocktail" && this.cantPickUp)
			{
				this.Explode();
			}
		}
	}

	public void LandOnGround()
	{
		if (!this.gc.cinematic)
		{
			string invItemName = this.invItem.invItemName;
			if (invItemName != null && invItemName == "MolotovCocktail" && this.cantPickUp)
			{
				if (this.gc.tileInfo.GetTileData(this.tr.position).water)
				{
					this.SetCantPickUp(false);
					base.interactable = true;
					return;
				}
				this.Explode();
			}
		}
	}

	public void DestroyMeFromClient()
	{
		if (!this.gc.serverPlayer)
		{
			Debug.Log("CmdDestroyItemFromClient " + ((this != null) ? this.ToString() : null));
			this.gc.playerAgent.objectMult.CallCmdDestroyItemFromClient(this.objectNetID);
			this.destroyingFromClient = true;
			this.go.SetActive(false);
			return;
		}
		this.DestroyMe();
	}

	public override void DestroyMe()
	{
		this.rb.velocity = Vector2.zero;
		if ((this.go.activeSelf || this.destroyingFromClient) && !this.destroySafeguard)
		{
			if (this.destroyingFromClient && !this.go.activeSelf)
			{
				this.go.SetActive(true);
			}
			this.destroySafeguard = true;
			base.StartCoroutine("DestroyMe2");
		}
	}

	public IEnumerator DestroyMe2()
	{
		bool dontDestroyKeyItem = false;
		if (this.gc.serverPlayer && !this.pickingUp && !this.destroyedForReal && this.gc.loadComplete && !this.gc.levelTransitioning && (this.invItem.invItemName == "Key" || this.invItem.invItemName == "KeyCard" || this.invItem.invItemName == "SafeCombination"))
		{
			dontDestroyKeyItem = true;
		}
		if (this.gc.levelTransitioning)
		{
			this.SetupDestroyStuff(false);
		}
		else if (!dontDestroyKeyItem)
		{
			this.SetupDestroyStuff(true);
		}
		this.animator.enabled = false;
		this.itemImageRealTransform.localPosition = Vector3.zero;
		base.CancelInvoke();
		this.StopItemAudio();
		if (this.stateIndicator != null)
		{
			this.stateIndicator.StateIndicatorOff();
		}
		this.itemHitbox.transform.localScale = Vector3.one;
		if (!this.pickingUp && !this.fellInHole && this.gc.serverPlayer && !this.gc.levelTransitioning && !base.CompareTag("Wreckage") && this.itemName != "FactoryObject" && (this.gc.serverPlayer || this.cantPickUp))
		{
			this.objectSprite.Flash();
			yield return new WaitForSeconds(0.05f);
			this.objectSprite.flashTime = 0f;
			this.objectSprite.SetHighlight("Off");
		}
		if (this.invItem.questItem && this.gc.serverPlayer && !this.gc.levelTransitioning)
		{
			foreach (Quest myQuest in this.gc.quests.mainQuestList)
			{
				if (this.invItem.invItemName == myQuest.questTargetName1)
				{
					Debug.Log("Destroyed Quest Item: " + this.invItem.invItemName + " - " + myQuest.questType);
					bool failed = true;
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						string text = "Checking player: ";
						Agent agent = this.gc.playerAgentList[i];
						Debug.Log(text + ((agent != null) ? agent.ToString() : null) + " - " + this.gc.playerAgentList[i].inventory.InvItemList.Count.ToString());
						if (this.gc.playerAgentList[i].inventory.HasItem(this.invItem.invItemName))
						{
							failed = false;
						}
					}
					Debug.Log("Failed? 1: " + failed.ToString());
					if (myQuest.questType == "FindBombs")
					{
						if (failed || !this.pickingUp)
						{
							bool flag = false;
							if (this.owner != null && this.owner.isPlayer > 0)
							{
								myQuest.itemsDestroyed[this.owner.isPlayer - 1]++;
								flag = true;
							}
							if (!flag)
							{
								myQuest.itemsDestroyed[0]++;
							}
						}
						failed = false;
					}
					if (failed)
					{
						if (this.gc.multiplayerMode)
						{
							yield return new WaitForSeconds(1f);
							for (int j = 0; j < this.gc.playerAgentList.Count; j++)
							{
								if (this.gc.playerAgentList[j].inventory.HasItem(this.invItem.invItemName))
								{
									failed = false;
								}
							}
							Debug.Log("Failed? 2: " + failed.ToString());
							if (failed)
							{
								yield return new WaitForSeconds(1f);
								for (int k = 0; k < this.gc.playerAgentList.Count; k++)
								{
									if (this.gc.playerAgentList[k].inventory.HasItem(this.invItem.invItemName))
									{
										failed = false;
									}
								}
								Debug.Log("Failed? 3: " + failed.ToString());
								if (failed)
								{
									yield return new WaitForSeconds(1f);
									for (int l = 0; l < this.gc.playerAgentList.Count; l++)
									{
										if (this.gc.playerAgentList[l].inventory.HasItem(this.invItem.invItemName))
										{
											failed = false;
										}
									}
									Debug.Log("Failed? 4: " + failed.ToString());
								}
							}
						}
						if (failed)
						{
							this.gc.quests.SetQuestProgress(myQuest, "Failed", "FailLostItem");
							this.gc.quests.StartFailedCoroutine(myQuest);
						}
					}
				}
				myQuest = null;
			}
			List<Quest>.Enumerator enumerator = default(List<Quest>.Enumerator);
		}
		if (dontDestroyKeyItem)
		{
			float num = 1000000f;
			Agent agent2 = this.gc.playerAgent;
			for (int m = 0; m < this.gc.playerAgentList.Count; m++)
			{
				if (Vector2.Distance(this.gc.playerAgentList[m].tr.position, this.tr.position) < num && !this.gc.playerAgentList[m].dead && !this.gc.playerAgentList[m].ghost)
				{
					agent2 = this.gc.playerAgentList[m];
					num = Vector2.Distance(agent2.tr.position, this.tr.position);
				}
			}
			Item item = this.gc.spawnerMain.SpawnItem(this.gc.tileInfo.FindLocationNearLocation(agent2.tr.position, agent2, 0.32f, 0.96f, true, false), this.invItem);
			item.SetCantPickUp(false);
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", item.tr.position, 0f);
			this.gc.audioHandler.Play(item, "Spawn");
			base.StartCoroutine(this.EnableCollidersAgain());
		}
		if (this.makeObjectsHaveColliders)
		{
			this.gc.objectModifyEnvironmentList.Remove(this);
		}
		this.itemImageTransform.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.itemsMaterial;
		if (this.itemHitbox != null)
		{
			this.itemHitbox.objectList.Clear();
		}
		if (this.itemHitboxStay != null)
		{
			this.itemHitboxStay.objectList.Clear();
		}
		this.flashingRepeatedly = false;
		this.shaking = false;
		this.dangerous = false;
		if (this.movement != null)
		{
			this.movement.SetPhysics("Normal");
		}
		if (!this.streamingOutOfView)
		{
			this.gc.saveLoadStreaming.UpdateTileItem(this, true);
		}
		else
		{
			this.streamingOutOfView = false;
		}
		base.DestroyMe();
		yield break;
		yield break;
	}

	public IEnumerator EnableCollidersAgain()
	{
		yield return null;
		this.itemCollider.enabled = true;
		this.objectSprite.itemHitbox.enabled = true;
		this.rb.isKinematic = false;
		yield break;
	}

	public void SetupDestroyStuff(bool makeKinematic)
	{
		if (this.hasLightTemp)
		{
			Color32 color = this.lightTemp.fancyLight.Color;
			this.lightTemp.fancyLight.Color = new Color32(color.r, color.g, color.b, 96);
		}
		this.itemCollider.enabled = false;
		this.objectSprite.itemHitbox.enabled = false;
		this.rb.isKinematic = makeKinematic;
		if (this.attachedParticleEffect != null)
		{
			this.attachedParticleEffect.GetComponent<ParticleSystem>().Stop();
		}
		if (this.fire != null && !this.fire.destroying)
		{
			this.fire.tr.SetParent(this.gc.firesNest.transform);
			this.fire.timeLeft = 0f;
			this.fire.DestroyMe();
		}
	}

	public IEnumerator DestroyInSecond()
	{
		yield return new WaitForSeconds(1f);
		if (!this.destroying)
		{
			this.DestroyMe();
		}
		yield break;
	}

	private void SetLightBrightness()
	{
		if (this.onCamera)
		{
			Color32 color = this.lightTemp.fancyLight.Color;
			color = new Color32(color.r, color.g, color.b, 96);
			int num = (int)color.a;
			List<Item> itemList = this.gc.itemList;
			for (int i = 0; i < itemList.Count; i++)
			{
				Item item = itemList[i];
				if (item.itemID != this.itemID && item.onCamera && this.curPosition.x - 3.2f < item.curPosition.x && this.curPosition.x + 3.2f > item.curPosition.x && this.curPosition.y - 3.2f < item.curPosition.y && this.curPosition.y + 3.2f > item.curPosition.y && Vector2.Distance(this.curPosition, item.curPosition) < 1.28f)
				{
					num = (int)Mathf.Clamp((float)color.a / 1.2f, 20f, 100f);
					color = this.lightTemp.fancyLight.Color;
				}
			}
			List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
			for (int j = 0; j < activeBrainAgentList.Count; j++)
			{
				Agent agent = activeBrainAgentList[j];
				if (agent.dead && agent.onCamera && this.curPosition.x - 3.2f < agent.curPosX && this.curPosition.x + 3.2f > agent.curPosX && this.curPosition.y - 3.2f < agent.curPosY && this.curPosition.y + 3.2f > agent.curPosY && Vector2.Distance(this.curPosition, agent.curPosLateUpdate) < 2f)
				{
					Vector2 vector = new Vector3(agent.curPosX, agent.curPosY - 0.28f);
					float num2 = Vector2.Distance(this.curPosition, vector);
					if (this.hasLightTemp)
					{
						color = this.lightTemp.fancyLight.Color;
					}
					float num3 = Mathf.Clamp(num2 * 100f, 20f, 100f);
					num3 = Mathf.Clamp((float)num - Mathf.Abs(num3 - 100f), 20f, 100f);
					num = (int)num3;
					if (this.hasLightTemp)
					{
						color = this.lightTemp.fancyLight.Color;
					}
				}
			}
			List<LightReal> lightRealsAmbientList = this.gc.lightRealsAmbientList;
			for (int k = 0; k < lightRealsAmbientList.Count; k++)
			{
				LightReal lightReal = lightRealsAmbientList[k];
				if (this.curPosition.x - 12f < lightReal.curPosX && this.curPosition.x + 12f > lightReal.curPosX && this.curPosition.y - 12f < lightReal.curPosY && this.curPosition.y + 12f > lightReal.curPosY)
				{
					float num4 = Vector2.Distance(this.curPosition, lightReal.curPosition);
					if (num4 < 12f)
					{
						float num5;
						if (lightReal.tr.localScale.x == 6f)
						{
							num5 = Mathf.Clamp(num4 / 2.5f * 100f, 0f, 96f);
						}
						else
						{
							num5 = Mathf.Clamp(num4 / 5f * 100f, 0f, 96f);
						}
						num5 = Mathf.Clamp((float)num - Mathf.Abs(num5 - 96f), 0f, 96f);
						num = (int)num5;
					}
				}
			}
			if (this.oldLightAlpha != num)
			{
				this.lightTemp.fancyLight.alphaChanged = true;
				this.oldLightAlpha = num;
				this.lightTemp.fancyLight.Color = new Color32(color.r, color.g, color.b, (byte)num);
			}
		}
	}

	public void RechargeItem()
	{
		base.StartCoroutine(this.RechargeItem2());
	}

	private IEnumerator RechargeItem2()
	{
		do
		{
			if (this.invItem.invItemCount > 1)
			{
				yield return new WaitForSeconds(1f);
				if (this.invItem.invItemCount > 1 && !this.pickingUp && !this.destroyedForReal)
				{
					this.gc.mainGUI.invInterface.DirtySlots();
					this.invItem.invItemCount--;
				}
			}
		}
		while (this.invItem.invItemCount > 1 && !this.pickingUp && !this.destroyedForReal);
		yield break;
	}

	public void RechargeItemInverse()
	{
		base.StartCoroutine(this.RechargeItemInverse2());
	}

	private IEnumerator RechargeItemInverse2()
	{
		do
		{
			if (this.invItem.invItemCount < this.invItem.rechargeAmountInverse)
			{
				yield return new WaitForSeconds(1f);
				if (this.invItem.invItemCount < this.invItem.rechargeAmountInverse && !this.pickingUp && !this.destroyedForReal)
				{
					this.gc.mainGUI.invInterface.DirtySlots();
					this.invItem.invItemCount++;
				}
			}
		}
		while (this.invItem.invItemCount < this.invItem.rechargeAmountInverse && !this.pickingUp && !this.destroyedForReal);
		yield break;
	}

	public void FallInHole(Hole myHole)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.objectMultItem.CallRpcFallInHole();
		}
		this.fellInHole = true;
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.TemporarilyStopBeforeFalling(myHole));
		}
		this.SetupDestroyStuff(false);
		this.animator.enabled = true;
		this.animator.Play("ItemFall", 0, 0f);
		if (this.itemObject != null && this.gc.serverPlayer)
		{
			if (this.itemObject.objectInvDatabase != null)
			{
				for (int i = 0; i < this.itemObject.objectInvDatabase.InvItemList.Count; i++)
				{
					InvItem invItem = this.itemObject.objectInvDatabase.InvItemList[i];
					if (invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination" || invItem.questItem)
					{
						this.gc.spawnerMain.SpillItem(this.tr.position, invItem);
					}
				}
			}
			try
			{
				this.itemObject.MakeNonFunctional(null);
			}
			catch
			{
			}
		}
		if (this.cantPickUp)
		{
			this.gc.audioHandler.Play(this, "ItemFallInHoleSmall");
			return;
		}
		this.gc.audioHandler.Play(this, "ItemFallInHole");
	}

	public IEnumerator TemporarilyStopBeforeFalling(PlayfieldObject myHole)
	{
		float originalDrag = this.rb.drag;
		this.rb.drag = 100f;
		yield return null;
		this.rb.drag = originalDrag;
		Vector2 vector = new Vector2(0f, 0f);
		if (this.tr.position.y > myHole.tr.position.y + (myHole.GetComponent<BoxCollider2D>().size.y / 2f - 0.16f))
		{
			vector -= Vector2.up;
			this.rb.AddForce(vector.normalized * 200f);
		}
		else if (this.tr.position.y < myHole.tr.position.y - (myHole.GetComponent<BoxCollider2D>().size.y / 2f - 0.16f))
		{
			vector += Vector2.up;
			this.rb.AddForce(vector.normalized * 20f);
		}
		else if (this.tr.position.x > myHole.tr.position.x + (myHole.GetComponent<BoxCollider2D>().size.x / 2f - 0.32f))
		{
			vector -= Vector2.right;
			this.rb.AddForce(vector.normalized * 50f);
		}
		else if (this.tr.position.x < myHole.tr.position.x - (myHole.GetComponent<BoxCollider2D>().size.x / 2f - 0.32f))
		{
			vector += Vector2.right;
			this.rb.AddForce(vector.normalized * 50f);
		}
		yield break;
	}

	public void ActionsAfterDrop()
	{
		string itemName = this.itemName;
		if (itemName != null)
		{
			if (!(itemName == "Boombox"))
			{
				if (!(itemName == "Fireworks"))
				{
					if (!(itemName == "MonkeyBarrel"))
					{
						if (!(itemName == "TimeBomb"))
						{
							if (itemName == "RemoteBomb")
							{
								base.interactable = false;
								this.SetCantPickUp(true);
								this.objectSprite.dangerous = true;
								this.makeObjectsHaveColliders = true;
								this.gc.objectModifyEnvironmentList.Add(this);
							}
						}
						else
						{
							this.timer = 10f;
							base.interactable = false;
							this.SetCantPickUp(true);
							this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Huge");
							this.hasDanger = true;
							this.dangerPenaltyAmount = 100000;
							this.objectSprite.flashingRepeatedly = true;
							this.timeCountdownClock = (int)this.timer;
							base.InvokeRepeating("TimeCountdown", 0.01f, 1f);
							this.makeObjectsHaveColliders = true;
							this.gc.objectModifyEnvironmentList.Add(this);
						}
					}
					else
					{
						this.timer = 4f;
						base.interactable = false;
						this.SetCantPickUp(true);
						this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Huge");
						this.hasDanger = true;
						this.dangerPenaltyAmount = 100000;
						this.timeCountdownClock = (int)this.timer;
						base.InvokeRepeating("TimeCountdown", 0.01f, 1f);
						this.shaking = true;
					}
				}
				else
				{
					this.timer = 4f;
					base.interactable = false;
					this.SetCantPickUp(true);
					this.gc.audioHandler.Play(this, "UseFireworks");
					this.gc.audioHandler.Play(this, "FireworksLoop");
					this.danger = this.gc.spawnerMain.SpawnDanger(this, "Major", "Huge");
					this.hasDanger = true;
					this.dangerPenaltyAmount = 100000;
					this.timeCountdownClock = (int)this.timer;
					base.InvokeRepeating("TimeCountdown", 0.01f, 1f);
				}
			}
			else if (!this.boomboxPlaying)
			{
				this.clientActionsAfterDrop = true;
				this.boomboxPlaying = true;
				this.gc.audioHandler.Play(this, "Boombox");
				this.gc.spawnerMain.SpawnStateIndicator(this, "MusicNotes");
				this.animator.enabled = true;
				base.interactable = false;
				if (this.gc.serverPlayer)
				{
					this.SetCantPickUp(true);
					base.StartCoroutine(this.BoomboxPlay());
				}
			}
		}
		if (this.objectSprite.dangerous)
		{
			this.dangerous = true;
		}
		if (this.objectSprite.flashingRepeatedly)
		{
			this.flashingRepeatedly = true;
		}
	}

	public void UpdateItem()
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		this.curPosition = this.tr.position;
		if (this.curPosition != this.previousPosTileDataCheck)
		{
			this.previousPosTileDataCheck = this.curPosition;
			this.curTileData = this.gc.tileInfo.GetTileData(this.curPosition);
			this.curTileDataLower = this.gc.tileInfo.GetTileData(new Vector3(this.curPosition.x, this.curPosition.y - 0.2f));
		}
		this.itemImageTransform.rotation = Quaternion.identity;
		float magnitude = this.rb.velocity.magnitude;
		if (this.hasItemObject)
		{
			if ((this.gc.serverPlayer && magnitude <= 8f && (!this.overHole || this.curTileData.conveyorBelt)) || (!this.gc.serverPlayer && (!this.overHole || this.curTileData.conveyorBelt)))
			{
				this.SpecialDamage(null);
			}
		}
		else if (magnitude <= 0f && this.isWreckage && !this.go.isStatic && !this.turnedIntoWreckage2 && !this.underwater)
		{
			GameObject gameObject = this.gc.spawnerMain.wreckage2Prefab.Spawn(this.itemImageReal.transform.position, this.tr.rotation);
			tk2dSprite component = gameObject.GetComponent<tk2dSprite>();
			component.SetSprite(this.itemImageReal.spriteId);
			gameObject.transform.parent = this.gc.wreckageNest.transform;
			this.gc.wreckageList2.Add(gameObject);
			if (this.burnt)
			{
				component.color = this.gc.burntColor;
			}
			this.gc.playfieldObjectDic.Remove(this.UID);
			this.gc.wreckageList.Remove(this);
			this.turnedIntoWreckage2 = true;
			this.go.Recycle();
		}
		else if ((this.gc.serverPlayer && magnitude <= 4f) || (!this.gc.serverPlayer && !this.airborne))
		{
			if (this.airborne)
			{
				this.airborne = false;
				if (this.gc.serverPlayer && !this.overHole)
				{
					this.LandOnGround();
				}
			}
			this.wasAirborne = true;
			this.beingThrown = false;
			if ((this.isRealItem && this.go.layer != 18) || (this.isWreckage && this.go.layer != 16))
			{
				if (this.isRealItem)
				{
					if (this.isFactoryItem)
					{
						this.go.layer = 21;
					}
					else
					{
						this.go.layer = 18;
					}
					if (!this.cantPickUp)
					{
						this.SetCantPickUp(false);
					}
				}
				else if (this.isWreckage)
				{
					this.go.layer = 16;
				}
				this.SetCanHitOwner();
				this.thrower = null;
				this.throwerReal = null;
				this.itemHitbox.objectList.Clear();
				this.rb.collisionDetectionMode = CollisionDetectionMode2D.None;
			}
			if (magnitude <= 0.5f)
			{
				this.source = null;
				if (this.justSpilled)
				{
					this.justSpilled = false;
				}
				if (!this.isRealItem && this.itemCollider.enabled)
				{
					this.itemCollider.enabled = false;
					this.itemHitboxCollider.enabled = false;
				}
				if (!this.gc.serverPlayer)
				{
					this.itemCollider.enabled = false;
				}
			}
			else if (!this.gc.serverPlayer)
			{
				this.itemCollider.enabled = true;
			}
		}
		else if ((this.gc.serverPlayer && magnitude > 4f && this.beingThrown) || (!this.gc.serverPlayer && this.airborne))
		{
			if (!this.airborne)
			{
				this.airborne = true;
			}
			if (this.go.layer != 19)
			{
				this.go.layer = 19;
				this.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
			}
			if (!this.gc.serverPlayer)
			{
				this.itemCollider.enabled = true;
				this.timeInLevelAirborne += Time.deltaTime;
				if (this.timeInLevelAirborne > 1f)
				{
					this.airborne = false;
				}
			}
		}
		if (magnitude < 0.5f && !this.dangerPenalty && this.hasDanger)
		{
			try
			{
				this.danger.GetComponent<GraphUpdateScene>().penaltyDelta = this.dangerPenaltyAmount;
				this.danger.GetComponent<GraphUpdateScene>().Apply();
				this.dangerPenalty = true;
				goto IL_0536;
			}
			catch
			{
				goto IL_0536;
			}
		}
		if (magnitude >= 0.5f && this.dangerPenalty && this.hasDanger)
		{
			try
			{
				this.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
				this.danger.GetComponent<GraphUpdateScene>().Apply();
				this.gc.tileInfo.RefreshPenalties(this.danger.tr.position);
				this.dangerPenalty = false;
			}
			catch
			{
			}
		}
		IL_0536:
		if (this.isRealItem)
		{
			if (this.hasLightTemp)
			{
				bool flag = false;
				if (this.lightBrightnessTiming == 0)
				{
					if (Vector2.Distance(this.curPosition, this.gc.playerAgent.curPosLateUpdate) < 13.44f)
					{
						flag = true;
					}
					if ((this.gc.coopMode || this.gc.fourPlayerMode) && !flag)
					{
						if (Vector2.Distance(this.curPosition, this.gc.playerAgent2.curPosLateUpdate) < 13.44f)
						{
							flag = true;
						}
						if (this.gc.fourPlayerMode)
						{
							if (Vector2.Distance(this.curPosition, this.gc.playerAgent3.curPosLateUpdate) < 13.44f)
							{
								flag = true;
							}
							if (Vector2.Distance(this.curPosition, this.gc.playerAgent4.curPosLateUpdate) < 13.44f)
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						this.SetLightBrightness();
					}
				}
				this.lightBrightnessTiming++;
				if ((this.lightBrightnessTiming > 1 && !this.gc.consoleVersion) || this.lightBrightnessTiming > 3)
				{
					this.lightBrightnessTiming = 0;
				}
			}
			if (this.recentlyKnockedBack > 0f)
			{
				this.recentlyKnockedBack -= Time.deltaTime;
			}
			if (this.gc.streamingWorld)
			{
				if (magnitude > 0.1f)
				{
					this.streamingItemMoving = true;
				}
				else if (this.streamingItemMoving)
				{
					this.streamingItemMoving = false;
					this.gc.saveLoadStreaming.UpdateTileItem(this, true);
					this.streamingSavePos = this.tr.position;
					this.gc.saveLoadStreaming.UpdateTileItem(this, false);
				}
			}
		}
		if (this.timer > 0f && !this.fellInHole && !this.gc.cinematic)
		{
			this.timer -= Time.deltaTime;
			if (this.timer <= 0f)
			{
				this.TimeRunOut();
			}
		}
		this.timeSinceSpawn += Time.deltaTime;
		if (this.go.layer == 19 && this.throwerReal != null)
		{
			this.spriteTr.rotation = Quaternion.Euler(0f, 0f, this.spriteTr.eulerAngles.z + magnitude * 20f + 270f);
		}
		else
		{
			this.spriteTr.rotation = Quaternion.Euler(0f, 0f, 0f);
		}
		this.shadowTr.rotation = Quaternion.Euler(0f, 0f, 0f);
		this.shadowTr.position = new Vector3(this.curPosition.x, this.curPosition.y + this.originalShadowPos + (float)this.invItem.shadowOffset * 0.04f, this.tr.position.z);
	}

	public void EnterWater()
	{
		this.EnterWater(false);
	}

	public void EnterWater(bool comingFromSouth)
	{
		this.underwater = true;
		if (this.wasAirborne && !comingFromSouth)
		{
			this.animator.enabled = true;
			this.animator.Play("ItemFallInWater", -1, 0f);
			this.shadowGO.SetActive(false);
			this.depthMask.SetActive(true);
		}
		else
		{
			this.animator.enabled = true;
			if (comingFromSouth || !this.gc.loadComplete)
			{
				this.animator.Play("ItemFloat", -1, 0f);
			}
			else
			{
				this.animator.Play("ItemFloat", 0, global::UnityEngine.Random.Range(0f, 1f));
			}
			this.shadowGO.SetActive(false);
			this.depthMask.SetActive(true);
		}
		if (!this.isWreckage)
		{
			if (this.justPlayedJumpIntoWater == 0)
			{
				this.gc.audioHandler.Play(this, "JumpIntoWater");
				this.justPlayedJumpIntoWater = 2;
				base.StartCoroutine(this.JustPlayedJumpIntoWater());
			}
			else
			{
				this.justPlayedJumpIntoWater = 2;
			}
		}
		string itemName = this.itemName;
		if (itemName != null && itemName == "BananaPeel" && !base.interactable)
		{
			this.objectSprite.useWithItemB[0] = true;
			this.objectSprite.useWithItemB[1] = true;
			this.objectSprite.useWithItemB[2] = true;
			this.objectSprite.useWithItemB[3] = true;
			base.interactable = true;
			this.SetCantPickUp(false);
			this.objectSprite.dangerous = false;
			this.dangerous = false;
		}
	}

	private IEnumerator JustPlayedJumpIntoWater()
	{
		while (this.justPlayedJumpIntoWater > 0)
		{
			yield return new WaitForSeconds(0.2f);
			this.justPlayedJumpIntoWater--;
		}
		yield break;
	}

	private IEnumerator CantExitWater()
	{
		this.cantExitWater = true;
		yield return new WaitForSeconds(0.1f);
		this.cantExitWater = false;
		yield break;
	}

	public void ExitWater()
	{
		this.underwater = false;
		this.animator.enabled = false;
		this.itemImageRealTransform.localPosition = Vector3.zero;
		this.shadowGO.SetActive(true);
		this.depthMask.SetActive(false);
	}

	private IEnumerator ModifyYInWater(float myAmount)
	{
		this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + myAmount, this.tr.position.z);
		yield return null;
		this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y + myAmount, this.tr.position.z);
		yield break;
	}

	public bool ItemOnCamera()
	{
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

	public void ItemLateUpdate()
	{
		if (this.airborne)
		{
			if (this.underwater)
			{
				this.ExitWater();
			}
		}
		else if (this.curTileData.ice && !this.onIce)
		{
			this.onIce = true;
			this.movement.SetPhysics("Ice");
		}
		else if (!this.curTileData.ice && this.onIce)
		{
			this.onIce = false;
			this.movement.SetPhysics("Normal");
		}
		else if (this.curTileData.incinerator)
		{
			if (this.gc.serverPlayer && !this.pickingUp && !this.destroyedForReal && (this.invItem.invItemName == "Key" || this.invItem.invItemName == "KeyCard" || this.invItem.invItemName == "SafeCombination" || this.invItem.questItem))
			{
				float num = 1000000f;
				Agent agent = this.gc.playerAgent;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (Vector2.Distance(this.gc.playerAgentList[i].tr.position, this.curPosition) < num && !this.gc.playerAgentList[i].dead && !this.gc.playerAgentList[i].ghost)
					{
						agent = this.gc.playerAgentList[i];
						num = Vector2.Distance(agent.tr.position, this.curPosition);
					}
				}
				this.tr.position = this.gc.tileInfo.FindLocationNearLocation(agent.tr.position, agent, 0.32f, 0.96f, true, false);
				this.curPosition = this.tr.position;
				this.curTileData = this.gc.tileInfo.GetTileData(this.curPosition);
				this.rb.velocity = Vector2.zero;
				this.SetCantPickUp(false);
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.curPosition, 0f);
				this.gc.audioHandler.Play(this, "Spawn");
			}
		}
		else if (this.underwater && this.curTileData.water && !this.curTileDataLower.water)
		{
			this.ExitWater();
			if (this.go.activeSelf)
			{
				base.StartCoroutine(this.ModifyYInWater(-0.2f));
			}
		}
		else if (!this.underwater && this.curTileData.water && !this.curTileDataLower.water)
		{
			this.EnterWater(true);
			if (this.go.activeSelf)
			{
				base.StartCoroutine(this.ModifyYInWater(0.2f));
			}
		}
		else if (this.curTileData.water && !this.underwater)
		{
			this.EnterWater();
		}
		else if (!this.curTileData.water && this.underwater)
		{
			this.ExitWater();
		}
		else if (this.isWreckage && (this.curTileData.hole || this.curTileData.conveyorBelt))
		{
			this.DestroyMe();
		}
		if (!this.isWreckage || this.isGiblet)
		{
			Vector3 zero = Vector3.zero;
			float num2 = 1f;
			if (this.airborne)
			{
				zero = new Vector3(this.curPosition.x, this.curPosition.y + 0.08f, -2f + (this.curPosition.y - 1.28f) * 100f / 100000f);
			}
			else if (this.underwater)
			{
				zero = new Vector3(this.curPosition.x, this.curPosition.y + 0.08f, -2f + (this.curPosition.y - 0.08f * num2) * 100f / 100000f);
			}
			else if (this.shaking)
			{
				float num3 = 0f;
				float num4 = 0f;
				if (Time.timeScale != 0f)
				{
					num3 = global::UnityEngine.Random.Range(-0.04f, 0.04f);
					num4 = global::UnityEngine.Random.Range(-0.04f, 0.04f);
				}
				zero = new Vector3(this.curPosition.x + num3, this.curPosition.y + 0.08f + num4, -2f + (this.curPosition.y - 0.08f) * 100f / 100000f);
			}
			else
			{
				zero = new Vector3(this.curPosition.x, this.curPosition.y + 0.08f, -2f + (this.curPosition.y + 0.16f * num2) * 100f / 100000f);
			}
			this.itemImageTransform.position = zero;
		}
		this.wasAirborne = false;
	}
}
