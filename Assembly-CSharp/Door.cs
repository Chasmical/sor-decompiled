using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Light2D;
using UnityEngine;
using UnityEngine.Networking;

public class Door : ObjectReal
{
	public ObjectReal doorHelper;

	public ObjectReal doorHelper2;

	public CornerCombatHelper cornerCombatHelper;

	[SyncVar]
	public bool locked;

	[SyncVar]
	public bool wasLocked;

	[SyncVar]
	public bool open;

	public bool outsideDoor;

	[SyncVar]
	public bool placedDetonatorInitial;

	public Agent distributedKey;

	public int prisonDoor;

	public bool prisonWallDown;

	public float doorCooldown = -1f;

	public bool doorPaused;

	public bool noEntryCleared;

	public bool openAfterLoad;

	public bool canComeIn;

	public GameObject lightObstacle;

	[SyncVar]
	public string doorType;

	public static Agent freerAgent;

	public static bool playerFreed;

	public bool openingOwnCheck;

	public Agent doorDetonatorAgent;

	[SyncVar]
	public bool hasDetonator;

	public bool hasLightObstacle;

	public static int freedPrisoners;

	public bool boughtKeyInChunk;

	private bool doorMustBeHard;

	private bool usedTutorialKey;

	[SyncVar]
	public bool doMakeHard;

	private Collider2D[] hitsAlloc;

	private bool destroyingDoor;

	[SyncVar]
	public Vector3 doorHelperPosition;

	[SyncVar]
	public Vector3 doorHelper2Position;

	[SyncVar]
	public Vector3 doorHelperScale;

	[SyncVar]
	public Vector3 doorHelper2Scale;

	private Vector3 lightObstacleOriginalPosition;

	private bool interactingImmediate;

	public void SetVars()
	{
		this.noShadow = true;
		this.noInterest = true;
		this.hasLightObstacle = true;
		this.hitsAlloc = new Collider2D[100];
		this.collidersDontDisappear = true;
		this.attachmentImage = this.tr.Find("AttachmentImage").GetComponent<tk2dSprite>();
		this.cornerCombatHelper = this.tr.Find("CornerCombatHelper").GetComponent<CornerCombatHelper>();
		this.importantToClient = true;
		this.alwaysVisibleRogueVision = true;
		this.needsObjectCollideStay = true;
		this.hasUpdate = true;
		this.hasLateUpdate = true;
		base.NetworkdamageAccumulates = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.Networklocked = false;
		this.NetworkwasLocked = false;
		this.Networkopen = false;
		this.outsideDoor = false;
		this.NetworkplacedDetonatorInitial = false;
		this.distributedKey = null;
		this.prisonDoor = 0;
		this.prisonWallDown = false;
		this.doorCooldown = -1f;
		this.doorPaused = false;
		this.noEntryCleared = false;
		this.openAfterLoad = false;
		this.canComeIn = false;
		if (this.lightObstacle != null)
		{
			this.lightObstacle.gameObject.SetActive(true);
		}
		this.lightObstacle = null;
		this.NetworkdoorType = string.Empty;
		Door.freerAgent = null;
		Door.playerFreed = false;
		this.openingOwnCheck = false;
		this.doorDetonatorAgent = null;
		this.NetworkhasDetonator = false;
		this.hasLightObstacle = false;
		Door.freedPrisoners = 0;
		this.boughtKeyInChunk = false;
		this.doorMustBeHard = false;
		this.usedTutorialKey = false;
		this.NetworkdoMakeHard = false;
		this.destroyingDoor = false;
		this.NetworkdoorHelperPosition = Vector3.zero;
		this.NetworkdoorHelper2Position = Vector3.zero;
		this.NetworkdoorHelperScale = Vector3.zero;
		this.NetworkdoorHelper2Scale = Vector3.zero;
		try
		{
			this.doorHelper.tr.localScale = Vector3.one;
			this.doorHelper.tr.localPosition = Vector3.zero;
			this.doorHelper.gameObject.SetActive(true);
			this.doorHelper.RevertAllVars();
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "Error in RevertAllVars DoorHelper: ", this, " - ", this.doorHelper }));
		}
		try
		{
			this.doorHelper2.tr.localScale = Vector3.one;
			this.doorHelper2.tr.localPosition = Vector3.zero;
			this.doorHelper2.gameObject.SetActive(true);
			this.doorHelper2.RevertAllVars();
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "Error in RevertAllVars DoorHelper2: ", this, " - ", this.doorHelper2 }));
		}
		try
		{
			this.cornerCombatHelper.RevertAllVars();
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "Error in RevertAllVars cornerCombatHelper: ", this, " - ", this.cornerCombatHelper }));
		}
		if (this.attachmentImage != null)
		{
			this.attachmentImage.gameObject.SetActive(false);
		}
		if (this.doorHelper != null)
		{
			this.doorHelper.name = "DoorHelper";
		}
		if (this.doorHelper2 != null)
		{
			this.doorHelper2.name = "DoorHelper2";
		}
		if (this.objectHitbox != null)
		{
			this.objectHitbox.GetComponent<MeshRenderer>().enabled = true;
		}
		this.interactingImmediate = false;
		this.graphUpdateScene.setTag = 2;
		base.StopAllCoroutines();
		base.CancelInvoke();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.doorHelper.RecycleAwake();
		this.doorHelper2.RecycleAwake();
		this.cornerCombatHelper.RecycleAwake();
		base.StartCoroutine(this.SetupDoorHelperStarts());
	}

	private IEnumerator SetupDoorHelperStarts()
	{
		yield return null;
		this.doorHelper.DoStart();
		this.doorHelper2.DoStart();
		this.cornerCombatHelper.DoStart();
		yield break;
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.WaitToStart());
	}

	private IEnumerator WaitToStart()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		if (!this.gc.serverPlayer && !this.gc.clientControlling)
		{
			base.StartCoroutine(this.WaitForDetails());
		}
		else
		{
			this.Start2();
		}
		yield break;
	}

	private IEnumerator WaitForDetails()
	{
		while (this.doorType == string.Empty || this.doorType == null)
		{
			yield return null;
		}
		this.Start2();
		yield break;
	}

	public void Start2()
	{
		this.attachmentImage.transform.position = new Vector3(this.tr.position.x, this.tr.position.y, this.objectSprite.tr.position.z - 0.0001f);
		if (!this.gc.serverPlayer && !this.gc.clientControlling)
		{
			if (this.tr.Find("DoorHelper") != null)
			{
				this.doorHelper = this.tr.Find("DoorHelper").GetComponent<ObjectReal>();
				this.doorHelper.GetComponent<DoorHelper>().door = this;
				this.doorHelper.tr.position = this.doorHelperPosition;
				this.doorHelper.tr.localScale = this.doorHelperScale;
				this.doorHelper.NetworkstartingChunk = this.startingChunk;
				this.doorHelper.startingChunkReal = this.startingChunkReal;
				this.doorHelper.hasStartingChunkReal = true;
			}
			if (this.tr.Find("DoorHelper2") != null)
			{
				this.doorHelper2 = this.tr.Find("DoorHelper2").GetComponent<ObjectReal>();
				this.doorHelper2.GetComponent<DoorHelper2>().door = this;
				this.doorHelper2.tr.position = this.doorHelper2Position;
				this.doorHelper2.tr.localScale = this.doorHelper2Scale;
				this.doorHelper2.NetworkstartingChunk = this.startingChunk;
				this.doorHelper2.startingChunkReal = this.startingChunkReal;
				this.doorHelper.hasStartingChunkReal = true;
			}
			if (this.hasDetonator && !this.destroyed)
			{
				this.AddDetonatorAttachmentImage();
			}
			if (this.placedDetonatorInitial)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorArmed", "Object"));
			}
			else if (this.doorType != "Hard" && this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorLocked", "Object"));
			}
			else if (this.doorType == "Hard" && this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
			else if (this.doorType == "Hard" && !this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorHard", "Object"));
			}
			else if (this.doorType == "DoorNoEntry")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorNoEntry", "Object"));
			}
			else if (this.doorType == "DoorAutomatic")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
			else if (this.doorType == "DoorPanicRoom")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
			else
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"));
			}
			string text = string.Empty;
			if (!this.damageAccumulates && this.locked)
			{
				text = "DoorHardLocked";
			}
			else if (!this.damageAccumulates && !this.locked)
			{
				text = "DoorHard";
			}
			else if (this.damageAccumulates && this.locked)
			{
				text = "DoorLocked";
			}
			else if (this.doorType == "DoorNoEntry")
			{
				text = "DoorNoEntry";
			}
			else if (this.doorType == "DoorAutomatic")
			{
				text = "DoorHardLocked";
			}
			else if (this.doorType == "DoorPanicRoom")
			{
				text = "DoorHardLocked";
			}
			else if (this.damageAccumulates && !this.locked)
			{
				text = "Door";
			}
			if (this.direction == "E" || this.direction == "W")
			{
				text += "NS";
			}
			if (!this.destroyed)
			{
				base.SetObjectSprite(text);
			}
			if (this.open)
			{
				base.GetComponent<BoxCollider2D>().enabled = false;
				this.objectHitbox.GetComponent<MeshRenderer>().enabled = false;
				if (this.lightObstacle == null)
				{
					this.lightObstacle = this.tr.Find("LightObstacle").gameObject;
				}
				this.bulletsCanPass = true;
				this.meleeCanPass = true;
			}
		}
		this.distributedKey = null;
		this.doorDetonatorAgent = null;
		this.graphUpdateScene.modifyTag = true;
		if (this.doorType == string.Empty || this.doorType == null)
		{
			this.NetworkdoorType = "Normal";
		}
		if (this.doorType == "Normal" || this.doorType == "DoorNoEntry")
		{
			base.NetworkdamageAccumulates = true;
			base.NetworkdamageThreshold = 30;
		}
		else
		{
			base.NetworkdamageAccumulates = false;
			base.NetworkdamageThreshold = 50;
		}
		if (this.direction == "N" || this.direction == "S")
		{
			this.customShadow = true;
		}
		else
		{
			this.customShadow = false;
		}
		this.DetermineIfOutsideDoor();
		if (this.doorType == "Normal" && this.outsideDoor && (this.startingChunkRealDescription == "Hideout" || this.startingChunkRealDescription == "Factory" || this.startingChunkRealDescription == "Greenhouse" || this.startingChunkRealDescription == "MilitaryOutpost") && !this.locked && !this.hasDetonator)
		{
			string text2 = string.Empty;
			if (this.direction == "E" || this.direction == "W")
			{
				text2 = "NS";
			}
			if (!this.destroyed)
			{
				base.SetObjectSprite("DoorNoEntry" + text2);
			}
			this.NetworkdoorType = "DoorNoEntry";
		}
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			if (this.placedDetonatorInitial)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorArmed", "Object"));
			}
			else if (this.doorType != "Hard" && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom" && this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorLocked", "Object"));
			}
			else if (this.doorType == "DoorNoEntry")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorNoEntry", "Object"));
				if (this.outsideDoor)
				{
					this.graphUpdateScene.setTag = 8;
				}
			}
		}
		if (this.doorType == "DoorPanicRoom")
		{
			for (int i = 0; i < 160; i++)
			{
				for (int j = 0; j < 160; j++)
				{
					TileData tileData = this.gc.tileInfo.tileArray[i, j];
					if (tileData.prison == this.curTileData.prison && tileData.chunkID == this.startingChunk)
					{
						tileData.panicRoom = true;
					}
				}
			}
		}
		this.noStrikesIfDestroyed = true;
		this.lightObstacle = this.tr.Find("LightObstacle").gameObject;
		if (this.lightObstacleOriginalPosition == Vector3.zero)
		{
			this.lightObstacleOriginalPosition = this.lightObstacle.transform.localPosition;
		}
		else
		{
			this.lightObstacle.transform.localPosition = this.lightObstacleOriginalPosition;
		}
		this.lightObstacle.SetActive(true);
		if (this.direction == "E" || this.direction == "W")
		{
			this.objectSprite.objectHitbox.size = new Vector2(0.56f, 1.04f);
			this.lightObstacle.transform.position = new Vector3(this.lightObstacle.transform.position.x, this.lightObstacle.transform.position.y - 0.3f, this.lightObstacle.transform.position.z);
			this.lightObstacle.transform.position = new Vector3(base.transform.position.x + 0.24f, this.lightObstacle.transform.position.y, this.lightObstacle.transform.position.z);
			this.lightObstacle.transform.localScale = new Vector3(0.4f, 1.14f, 1f);
			base.StartCoroutine(this.SetLightObstacleStuff());
		}
		else
		{
			this.objectSprite.objectHitbox.size = new Vector2(0.64f, 0.56f);
			this.lightObstacle.transform.position = new Vector3(this.lightObstacle.transform.position.x, this.lightObstacle.transform.position.y - 0.36f + 0.25f, this.lightObstacle.transform.position.z);
			this.lightObstacle.transform.localScale = new Vector3(1.5f, 1.2f, 1f);
			this.lightObstacle.transform.localScale = new Vector3(1.1f, 0.2f, 1f);
			this.lightObstacle.transform.localPosition = new Vector3(0f, 0.54f, 0f);
			base.StartCoroutine(this.SetLightObstacleStuff());
		}
		base.StartCoroutine(this.SetDoorAsWall());
		if (!this.outsideDoor && !this.locked && (this.gc.serverPlayer || this.gc.clientControlling))
		{
			if (this.direction == "N" || this.direction == "S")
			{
				this.doorHelper.tr.localPosition = new Vector3(0f, this.doorHelper2.tr.localPosition.y, 0f);
				this.doorHelper.tr.localScale = new Vector3(1f, 2f, 1f);
			}
			else
			{
				this.doorHelper.tr.localPosition = new Vector3(this.doorHelper2.tr.localPosition.x, 0f, 0f);
				this.doorHelper.tr.localScale = new Vector3(2f, 1f, 1f);
			}
		}
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			if (this.doorType != "Hard")
			{
				base.StartCoroutine(this.HardIfBars());
			}
			if (this.doMakeHard)
			{
				base.StartCoroutine(this.MakeDoorHard());
			}
		}
		this.NetworkdoorHelperPosition = this.doorHelper.tr.position;
		this.NetworkdoorHelperScale = this.doorHelper.tr.localScale;
		this.NetworkdoorHelper2Position = this.doorHelper2.tr.position;
		this.NetworkdoorHelper2Scale = this.doorHelper2.tr.localScale;
		if (!this.locked && this.doorType != "DoorNoEntry" && !this.hasDetonator)
		{
			this.immediateInteractions = true;
		}
		base.StartCoroutine(this.GraphUpdateLate());
	}

	private IEnumerator GraphUpdateLate()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.graphUpdateScene.Apply();
		if (this.openAfterLoad)
		{
			this.OpenDoor(null);
		}
		if (this.prisonObject != 0)
		{
			if (this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, this.tr.position.z)).prison == 0)
			{
				this.onPrisonEdge = true;
			}
			else if (this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, this.tr.position.z)).prison == 0)
			{
				this.onPrisonEdge = true;
			}
			else if (this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, this.tr.position.z)).prison == 0)
			{
				this.onPrisonEdge = true;
			}
			else if (this.gc.tileInfo.GetTileData(new Vector3(this.tr.position.x, this.tr.position.y - 0.64f, this.tr.position.z)).prison == 0)
			{
				this.onPrisonEdge = true;
			}
		}
		yield break;
	}

	public IEnumerator HardIfBars()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Bars"))
		{
			this.doorMustBeHard = true;
		}
		yield break;
	}

	public IEnumerator SetLightObstacleStuff()
	{
		if (!this.gc.serverPlayer && !this.gc.clientControlling)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		else
		{
			yield return null;
		}
		if (this.lightObstacle != null)
		{
			this.lightObstacle.SetActive(true);
			yield return null;
			this.lightObstacle.transform.GetChild(0).GetComponent<LightObstacleSprite>().Color = new Color32(0, 0, 0, 0);
			this.lightObstacle.transform.GetChild(0).GetComponent<LightObstacleSprite>().AdditiveColor = new Color32(128, 128, 128, 79);
			Vector3 checkSidesN = new Vector3(this.tr.position.x, this.tr.position.y + 0.48f, this.tr.position.z);
			Vector3 checkSidesS = new Vector3(this.tr.position.x, this.tr.position.y - 0.48f, this.tr.position.z);
			Vector3 checkSidesE = new Vector3(this.tr.position.x + 0.48f, this.tr.position.y, this.tr.position.z);
			Vector3 checkSidesW = new Vector3(this.tr.position.x - 0.48f, this.tr.position.y, this.tr.position.z);
			if (!this.gc.tileInfo.IsOverlapping(checkSidesN, "Wall") && !this.gc.tileInfo.IsOverlapping(checkSidesS, "Wall") && !this.gc.tileInfo.IsOverlapping(checkSidesE, "Wall") && !this.gc.tileInfo.IsOverlapping(checkSidesW, "Wall"))
			{
				this.lightObstacle.SetActive(false);
				this.hasLightObstacle = false;
				this.noShadow = false;
			}
			if ((this.open || this.destroyed || this.destroying) && this.hasLightObstacle && this.lightObstacle.activeSelf)
			{
				this.lightObstacle.SetActive(false);
			}
		}
		if (this.open)
		{
			this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, false, true);
			if (this.objectShadow != null)
			{
				this.objectShadow.gameObject.SetActive(false);
			}
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.gameObject.SetActive(false);
			}
		}
		this.lightObstacle.SetActive(false);
		yield return null;
		if (!this.open && this.hasLightObstacle)
		{
			this.lightObstacle.SetActive(true);
		}
		yield break;
	}

	public IEnumerator SetDoorAsWall()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.Door;
		this.gc.tileInfo.DestroyDoorAloneShadows(tileData.posX, tileData.posY);
		if (!this.destroyed)
		{
			this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, false, this.open);
		}
		else
		{
			this.gc.tileInfo.DestroyWallTileAtPosition(this.tr.position.x, this.tr.position.y, false, null);
		}
		yield break;
	}

	public IEnumerator MakeDoorHard()
	{
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
			int myDifficulty = this.gc.FindScenarioDifficulty(this);
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			string doorIsHard = this.gc.rnd.RandomSelect("DoorIsHard" + myDifficulty, "Others");
			if (this.startingChunkReal.quested && this.prisonDoor == 0)
			{
				doorIsHard = "No";
			}
			if (this.gc.levelType == "Tutorial" || this.gc.levelType == "HomeBase")
			{
				this.doorMustBeHard = true;
			}
			if (doorIsHard == "Yes" || this.doorMustBeHard)
			{
				if (this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
				{
					this.NetworkdoorType = "Hard";
				}
				base.NetworkcantMakeFollowersAttack = true;
				string text = string.Empty;
				if (this.direction == "E" || this.direction == "W")
				{
					text = "NS";
				}
				base.SetObjectSprite("DoorHardLocked" + text);
				base.NetworkdamageAccumulates = false;
				base.NetworkdamageThreshold = 50;
				base.NetworkfireProof = true;
				base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
		}
		yield break;
	}

	public void DetermineIfOutsideDoor()
	{
		if (!this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x, this.tr.position.y + 0.64f, this.tr.position.z)) || !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x, this.tr.position.y - 0.64f, this.tr.position.z)) || !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x + 0.64f, this.tr.position.y, this.tr.position.z)) || !this.gc.tileInfo.IsIndoors(new Vector3(this.tr.position.x - 0.64f, this.tr.position.y, this.tr.position.z)))
		{
			this.outsideDoor = true;
		}
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		if (!base.isBroken())
		{
			base.HackObject(agent);
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
		if (this.justInteractedImmediate)
		{
			base.StopInteraction();
			this.justInteractedImmediate = false;
			return;
		}
		if (this.open)
		{
			if (this.doorCooldown <= 0f && !this.DoorBlocked() && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
			{
				this.CloseDoor(agent);
			}
			base.StopInteraction();
		}
		else
		{
			Agent interactingAgent = this.interactingAgent;
			bool flag = false;
			if (this.locked && !this.placedDetonatorInitial && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
			{
				if (agent.interactionHelper.TriggerList.Contains(this.doorHelper.tr.Find("ObjectSprite").gameObject) && this.gc.levelShape == 0 && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
				{
					if (!this.open)
					{
						if (this.doorCooldown <= 0f)
						{
							this.OpenDoor(agent);
						}
						base.StopInteraction();
					}
					else if (this.open)
					{
						if (this.doorCooldown <= 0f && !this.DoorBlocked())
						{
							this.CloseDoor(agent);
						}
						base.StopInteraction();
					}
				}
				else
				{
					base.ShowObjectButtons();
				}
			}
			else if (this.doorType == "DoorNoEntry")
			{
				if ((agent.interactionHelper.TriggerList.Contains(this.doorHelper.tr.Find("ObjectSprite").gameObject) && this.gc.levelShape == 0) || this.prisonObject != 0 || this.gc.levelType == "Tutorial" || this.gc.levelType == "HomeBase")
				{
					if (!this.open)
					{
						if (this.doorCooldown <= 0f)
						{
							this.OpenDoor(agent);
						}
						base.StopInteraction();
					}
					else if (this.open)
					{
						if (this.doorCooldown <= 0f && !this.DoorBlocked())
						{
							this.CloseDoor(agent);
						}
						base.StopInteraction();
					}
				}
				else
				{
					base.ShowObjectButtons();
				}
			}
			else if (this.doorType == "DoorAutomatic" || (this.doorType == "DoorPanicRoom" && !interactingAgent.curTileData.panicRoom))
			{
				base.StopInteraction();
			}
			else if (this.placedDetonatorInitial)
			{
				base.ShowObjectButtons();
			}
			else
			{
				if (this.doorCooldown <= 0f)
				{
					flag = true;
					this.OpenDoor(agent);
				}
				base.StopInteraction();
			}
			if (((this.buttons.Count == 0 && this.locked) || this.doorType == "DoorAutomatic" || this.doorType == "DoorPanicRoom") && !flag && !this.open)
			{
				interactingAgent.SayDialogue("CantOpenDoor");
			}
		}
		if (this.gc.levelType == "Tutorial")
		{
			this.gc.tutorial.InteractedDoor();
		}
	}

	public override void InteractImmediate(Agent agent)
	{
		this.interactingImmediate = true;
		this.Interact(agent);
		this.interactingImmediate = false;
		this.justInteractedImmediate = true;
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			if (this.placedDetonatorInitial)
			{
				this.buttons.Add("AttemptDisarmDoorDetonator");
				this.buttonsExtra.Add(" (" + this.FindDisarmPercentage(false) + "%)");
				if ((this.interactingAgent.objectMultExtraVars.superSpecialAbility && this.interactingAgent.agentName == "Hacker") || this.interactingAgent.statusEffects.hasTrait("HacksBlowUpObjects"))
				{
					this.buttons.Add("HackExplode");
					this.buttonsExtra.Add(string.Empty);
				}
			}
		}
		else if (this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
		{
			if (this.placedDetonatorInitial)
			{
				this.buttons.Add("AttemptDisarmDoorDetonator");
				this.buttonsExtra.Add(" (" + this.FindDisarmPercentage(false) + "%)");
			}
			else
			{
				if (this.doorType == "DoorNoEntry")
				{
					this.buttons.Add("Open");
					this.buttonsExtra.Add(string.Empty);
				}
				if (this.prisonObject == 0 && this.gc.levelShape == 0 && this.extraVar != 7 && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
				{
					this.buttons.Add("Knock");
					this.buttonsExtra.Add(string.Empty);
				}
				if (this.doorType == "DoorNoEntry" && this.interactingAgent.inventory.HasItem("DoorDetonator") && !this.hasDetonator)
				{
					this.buttons.Add("PlaceDetonator");
					this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("DoorDetonator").invItemCount + ")");
				}
				if (this.doorType != "DoorNoEntry")
				{
					bool flag = false;
					foreach (InvItem invItem in this.interactingAgent.inventory.InvItemList)
					{
						if ((invItem.invItemName == "Key" || invItem.invItemName == "KeyCard") && (invItem.chunks.Contains(this.startingChunk) || (invItem.sectors.Contains(this.startingSector) && this.startingSector != 0)))
						{
							this.buttons.Add("UseKey");
							this.buttonsExtra.Add(string.Empty);
							flag = true;
						}
					}
					if (!flag && this.interactingAgent.inventory.HasItem("SkeletonKey"))
					{
						this.buttons.Add("UseSkeletonKey");
						this.buttonsExtra.Add(string.Empty);
						flag = true;
					}
					if (!flag && this.interactingAgent.inventory.HasItem("Lockpick"))
					{
						this.buttons.Add("UseLockpick");
						this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Lockpick").invItemCount + ")");
					}
					if (!flag && this.interactingAgent.inventory.HasItem("Crowbar"))
					{
						this.buttons.Add("UseCrowbar");
						this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Crowbar").invItemCount + ") -30");
					}
					if (this.interactingAgent.inventory.HasItem("DoorDetonator") && !this.hasDetonator)
					{
						this.buttons.Add("PlaceDetonator");
						this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("DoorDetonator").invItemCount + ")");
					}
				}
			}
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		switch (buttonText)
		{
		case "Knock":
			this.KnockOnDoor(this.interactingAgent);
			base.StopInteraction();
			return;
		case "Unlock":
			base.ShowUseOn("Unlock");
			return;
		case "PlaceDetonator":
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("DoorDetonator"), 2f, true, "PlacingDetonator"));
			return;
		case "UseKey":
			this.Unlock();
			this.OpenDoor(this.interactingAgent);
			base.StopInteraction();
			return;
		case "UseLockpick":
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Lockpick"), 2f, true, "Unlocking"));
			return;
		case "UseCrowbar":
			base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Crowbar"), 2f, true, "Unlocking"));
			return;
		case "UseSkeletonKey":
			this.Unlock();
			this.OpenDoor(this.interactingAgent);
			base.StopInteraction();
			return;
		case "Open":
			this.OpenDoor(this.interactingAgent);
			base.StopInteraction();
			return;
		case "AttemptDisarmDoorDetonator":
			if (this.interactingAgent.interactionHelper.interactingFar)
			{
				this.AttemptDisarm();
			}
			else
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, null, 2f, true, "DisarmingDetonator"));
			}
			return;
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (Door.<>f__switch$map5D == null)
			{
				Door.<>f__switch$map5D = new Dictionary<string, int>(12)
				{
					{ "OpenDoor", 0 },
					{ "CloseDoor", 1 },
					{ "OpenDoorClient", 2 },
					{ "CloseDoorClient", 3 },
					{ "KnockOnDoor", 4 },
					{ "Lock", 5 },
					{ "Unlock", 6 },
					{ "UnlockFromHost", 7 },
					{ "PlaceDetonator", 8 },
					{ "PlaceDetonatorCountdown", 9 },
					{ "Disarm", 10 },
					{ "AllowImmediateInteractions", 11 }
				};
			}
			int num;
			if (Door.<>f__switch$map5D.TryGetValue(myAction, out num))
			{
				switch (num)
				{
				case 0:
					this.OpenDoor(causerAgent);
					break;
				case 1:
					this.CloseDoor(causerAgent);
					break;
				case 2:
					this.OpenDoorClient(causerAgent);
					break;
				case 3:
					this.CloseDoorClient(causerAgent);
					break;
				case 4:
					this.KnockOnDoor(causerAgent);
					break;
				case 5:
					this.Lock();
					break;
				case 6:
					this.Unlock();
					break;
				case 7:
					if (this.doorType == "Hard")
					{
						base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorHard", "Object"));
					}
					else
					{
						base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"));
					}
					break;
				case 8:
					this.PlaceDetonator();
					break;
				case 9:
					this.PlaceDetonatorCountdown(causerAgent);
					break;
				case 10:
					this.Disarm();
					break;
				case 11:
					this.AllowImmediateInteractions();
					break;
				}
			}
		}
		this.noMoreObjectActions = false;
	}

	public void DetonatorOrNo()
	{
		if (!this.gc.percentChance(75))
		{
			if (!this.startingChunkReal.quested && this.gc.serverPlayer)
			{
				this.PlaceDetonatorInitial();
			}
		}
	}

	public void LockOrDetonatorOrNo()
	{
		if (!this.gc.percentChance(50))
		{
			if (this.gc.percentChance(50) && !this.startingChunkReal.quested)
			{
				if (this.gc.serverPlayer)
				{
					this.Lock();
					base.StartCoroutine(this.MakeDoorHard());
				}
			}
			else if (!this.startingChunkReal.quested && this.gc.serverPlayer)
			{
				this.PlaceDetonatorInitial();
			}
		}
	}

	public void LockOrDetonator()
	{
		if (this.gc.percentChance(75))
		{
			if (this.gc.serverPlayer)
			{
				this.Lock();
				base.StartCoroutine(this.MakeDoorHard());
			}
		}
		else if (this.gc.serverPlayer)
		{
			this.PlaceDetonatorInitial();
		}
	}

	public void ToggleLock()
	{
		if (this.locked)
		{
			this.Unlock();
		}
		else
		{
			this.Lock();
		}
	}

	public void Lock()
	{
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			this.Networklocked = true;
			this.NetworkwasLocked = true;
			if (this.prisonDoor > 0)
			{
				this.graphUpdateScene.setTag = 5;
				this.graphUpdateScene.Apply();
			}
			else
			{
				this.graphUpdateScene.setTag = 4;
				this.graphUpdateScene.Apply();
			}
			if (this.extraVar == 9 || this.extraVar == 10 || this.doorType == "Hard")
			{
				if (this.direction == "N" || this.direction == "S")
				{
					base.SetObjectSprite("DoorHardLocked");
				}
				else if (this.direction == "E" || this.direction == "W")
				{
					base.SetObjectSprite("DoorHardLockedNS");
				}
			}
			else if (this.direction == "N" || this.direction == "S")
			{
				base.SetObjectSprite("DoorLocked");
			}
			else if (this.direction == "E" || this.direction == "W")
			{
				base.SetObjectSprite("DoorLockedNS");
			}
			if (this.doorType == "DoorNoEntry")
			{
				this.NetworkdoorType = "Normal";
			}
			base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorLocked", "Object"));
		}
		else if (this.interactingAgent != null)
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "Lock");
		}
		else
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Lock");
		}
	}

	public void Unlock()
	{
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			this.Networklocked = false;
			if (this.prisonDoor > 0 && !this.open)
			{
				this.graphUpdateScene.setTag = 2;
				this.graphUpdateScene.Apply();
			}
			if (this.interactingAgent != null && !this.boughtKeyInChunk)
			{
				base.StartCoroutine(this.delayedOwnCheck(this.interactingAgent));
			}
			if (!this.destroyingDoor)
			{
				if (this.direction == "N" || this.direction == "S")
				{
					if (this.doorType == "Hard")
					{
						base.SetObjectSprite("DoorHard");
					}
					else
					{
						base.SetObjectSprite("Door");
					}
				}
				else if (this.direction == "E" || this.direction == "W")
				{
					if (this.doorType == "Hard")
					{
						base.SetObjectSprite("DoorHardNS");
					}
					else
					{
						base.SetObjectSprite("DoorNS");
					}
				}
				if (this.doorType == "Hard")
				{
					base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"), this.gc.nameDB.GetName("DoorHard", "Object"));
				}
				else
				{
					base.ChangeObjectRealName(this.gc.nameDB.GetName(this.objectName, "Object"));
				}
			}
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "AllowImmediateInteractions");
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "UnlockFromHost");
			}
		}
		else if (!this.destroyingDoor)
		{
			if (this.interactingAgent != null)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "Unlock");
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Unlock");
			}
		}
	}

	public void AllowImmediateInteractions()
	{
		this.immediateInteractions = true;
	}

	public void Disarm()
	{
		if (this.gc.serverPlayer)
		{
			this.NetworkhasDetonator = false;
			this.NetworkplacedDetonatorInitial = false;
			base.NetworkdamageAccumulates = true;
			base.Networkhackable = false;
			base.NetworkdamageThreshold = 30;
			base.RemoveAttachmentImage();
			this.noInterest = true;
			this.timeCountdownClock = -1;
			base.RemoveAgentInterests();
			this.Unlock();
		}
		else
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Disarm");
		}
	}

	public IEnumerator delayedOwnCheck(Agent myAgent)
	{
		yield return new WaitForSeconds(0.1f);
		this.gc.OwnCheck(myAgent, this.go, "Door", 0);
		this.openingOwnCheck = false;
		this.gc.tileInfo.DirtyWalls();
		yield break;
	}

	public bool DoorBlocked()
	{
		Collider2D[] array = Physics2D.OverlapCircleAll(this.tr.position, 0.32f);
		foreach (Collider2D collider2D in array)
		{
			if (collider2D.CompareTag("AgentSprite") && collider2D.transform.parent.transform.parent.GetComponent<Agent>() != this.interactingAgent)
			{
				return true;
			}
		}
		return false;
	}

	public void OpenDoor(Agent myAgent)
	{
		this.OpenDoor(myAgent, false);
	}

	public void OpenDoor(Agent myAgent, bool remote)
	{
		if (this.gc.serverPlayer || this.gc.clientControlling || (this.immediateInteractions && this.interactingAgent == this.gc.playerAgent))
		{
			if (this.hasDetonator)
			{
				if (myAgent.ownerID != this.owner)
				{
					this.doorDetonatorAgent = myAgent;
				}
				this.DoorDetonatorExplode();
			}
			else if (!this.open && !this.destroyed)
			{
				this.Networkopen = true;
				if (myAgent != null)
				{
					if (myAgent.isPlayer > 0)
					{
						this.noEntryCleared = true;
					}
				}
				else
				{
					this.noEntryCleared = true;
				}
				base.RemoveObjectAgent();
				if (myAgent != null)
				{
					if (myAgent.isPlayer > 0 && myAgent.localPlayer)
					{
						this.gc.audioHandler.Play(this, "DoorOpen");
					}
					else
					{
						this.gc.audioHandler.Play(this, "DoorOpenAI");
					}
				}
				else if (this.gc.loadCompleteReally)
				{
					this.gc.audioHandler.Play(this, "DoorOpen");
				}
				if (this.graphUpdateScene.setTag != 2)
				{
					this.graphUpdateScene.setTag = 2;
					this.graphUpdateScene.Apply();
				}
				this.gc.tileInfo.DirtyWalls();
				this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, false, true);
				base.StartCoroutine(this.OpenDoorAnim());
				if (this.objectShadow != null)
				{
					this.objectShadow.gameObject.SetActive(false);
				}
				if (this.objectShadowCustom != null)
				{
					this.objectShadowCustom.gameObject.SetActive(false);
				}
				base.GetComponent<BoxCollider2D>().enabled = false;
				this.objectSprite.sprH.color = ObjectSprite.clearColor;
				this.bulletsCanPass = true;
				this.meleeCanPass = true;
				this.doorCooldown = 0.25f;
				if (this.gc.serverPlayer)
				{
					this.gc.spawnerMain.SpawnNoise(this.tr.position, 0.2f, null, null, myAgent);
				}
				bool flag = false;
				if (this.prisonDoor > 0)
				{
					flag = true;
				}
				if (myAgent != null && !remote && !this.boughtKeyInChunk)
				{
					this.gc.OwnCheck(myAgent, this.go, "Door", 0);
					if ((this.prisonObject > 0 || this.doorType == "DoorNoEntry") && this.interactingAgent != null)
					{
						base.StartCoroutine(this.delayedOwnCheck(this.interactingAgent));
						this.openingOwnCheck = true;
					}
				}
				if ((this.wasLocked || this.doorType == "DoorNoEntry") && this.outsideDoor)
				{
					this.graphUpdateScene.setTag = 8;
					this.graphUpdateScene.Apply();
				}
				if (this.prisonObject > 0 && !this.prisonWallDown)
				{
					Door.freerAgent = myAgent;
					this.FreeFromPrison("Door");
					if (this.locked && this.extraVar != 10)
					{
						this.Unlock();
					}
				}
				if (this.gc.levelType == "Tutorial" && this.interactingAgent == this.gc.playerAgent && this.wasLocked)
				{
					if (this.interactingAgent.inventory.HasItem("Key") && !this.usedTutorialKey)
					{
						base.DestroyKeyItem("Key");
						this.gc.tutorial.UseKeyOnDoor();
						this.usedTutorialKey = true;
					}
				}
				else if (this.wasLocked && !this.locked && ((this.prisonDoor > 0 && flag) || this.startingChunkRealDescription == "Hotel"))
				{
					base.DestroyKeyItem("Key");
				}
				try
				{
					if (this.lightObstacle == null)
					{
						this.lightObstacle = this.tr.Find("LightObstacle").gameObject;
					}
					if (this.hasLightObstacle && this.lightObstacle.activeSelf)
					{
						this.lightObstacle.SetActive(false);
					}
				}
				catch
				{
				}
				TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
				tileData.wallSide = wallSideType.None;
				base.StopInteraction();
				if (this.fire != null && !this.fire.destroying)
				{
					this.fire.timeLeft = 0f;
					this.fire.DestroyMe();
				}
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].blockedByDoor == this)
					{
						this.gc.agentList[i].blockedByDoor = null;
						this.gc.agentList[i].isBlockedByDoor = false;
					}
				}
				if (this.gc.multiplayerMode && !this.gc.clientControlling)
				{
					if (!this.gc.serverPlayer)
					{
						if (myAgent != null)
						{
							myAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoor");
						}
						else
						{
							this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoor");
						}
					}
					else if (myAgent != null)
					{
						myAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoorClient");
					}
					else
					{
						this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoorClient");
					}
				}
				if (this.gc.levelType == "HomeBase")
				{
					if (this.extraVar == 30)
					{
						for (int j = 0; j < this.gc.agentList.Count; j++)
						{
							if (this.gc.agentList[j].agentName == "ResistanceLeader" && this.gc.agentList[j].extraVar == 30)
							{
								this.gc.agentList[j].Say(this.gc.nameDB.GetName("Tut_BathroomLine_1", "Dialogue"));
								this.gc.audioHandler.Play(this.gc.agentList[j], "AgentAnnoyed");
								this.gc.cinematics.wentInBathroom = true;
							}
						}
					}
					else if (this.extraVar == 31 && !this.gc.cinematics.playedResistanceLeaderIntro && this.gc.justFinishedTutorial)
					{
						this.gc.cinematics.ResistanceLeaderIntro();
					}
				}
			}
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				Agent agent = this.gc.playerAgentList[k];
				if (agent.localPlayer && agent.interactionHelper.gameObject.activeSelf)
				{
					agent.interactionHelper.StartCoroutine(agent.interactionHelper.RefreshMe());
				}
			}
		}
		else
		{
			if (myAgent != null)
			{
				myAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoor");
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoor");
			}
			base.StopInteraction();
		}
	}

	public void OpenDoorClient(Agent myAgent)
	{
		if (!this.destroyed)
		{
			base.GetComponent<BoxCollider2D>().enabled = false;
			this.objectHitbox.GetComponent<MeshRenderer>().enabled = false;
			if (this.objectShadow != null)
			{
				this.objectShadow.gameObject.SetActive(false);
			}
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.gameObject.SetActive(false);
			}
			try
			{
				if (this.lightObstacle == null)
				{
					this.lightObstacle = this.tr.Find("LightObstacle").gameObject;
				}
				if (this.hasLightObstacle && this.lightObstacle.activeSelf)
				{
					this.lightObstacle.SetActive(false);
				}
			}
			catch
			{
			}
			if (!this.open)
			{
				if (myAgent != null)
				{
					if (myAgent.isPlayer > 0 && myAgent.localPlayer)
					{
						this.gc.audioHandler.Play(this, "DoorOpen");
					}
					else
					{
						this.gc.audioHandler.Play(this, "DoorOpenAI");
					}
				}
				else
				{
					this.gc.audioHandler.Play(this, "DoorOpen");
				}
				this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, false, true);
			}
			if (this.gc.serverPlayer && !this.gc.clientControlling)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoorClient");
			}
			base.StopInteraction();
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent.localPlayer && agent.interactionHelper.gameObject.activeSelf)
				{
					agent.interactionHelper.StartCoroutine(agent.interactionHelper.RefreshMe());
				}
			}
		}
	}

	public void CloseDoor(Agent myAgent)
	{
		this.CloseDoor(myAgent, false);
	}

	public void CloseDoor(Agent myAgent, bool remote)
	{
		if (this.gc.serverPlayer || this.gc.clientControlling || (this.immediateInteractions && this.interactingAgent == this.gc.playerAgent))
		{
			if (this.open && !this.destroyed)
			{
				this.Networkopen = false;
				if (myAgent != null)
				{
					if (myAgent.isPlayer > 0 && myAgent.localPlayer)
					{
						this.gc.audioHandler.Play(this, "DoorClose");
					}
					else
					{
						this.gc.audioHandler.Play(this, "DoorCloseAI");
					}
				}
				else
				{
					this.gc.audioHandler.Play(this, "DoorClose");
				}
				if (this.prisonDoor > 0 && this.locked)
				{
					this.graphUpdateScene.setTag = 5;
					this.graphUpdateScene.Apply();
				}
				else if (this.locked)
				{
					this.graphUpdateScene.setTag = 4;
					this.graphUpdateScene.Apply();
				}
				this.gc.tileInfo.DirtyWalls();
				base.StartCoroutine(this.CloseDoorAnim());
				if (this.objectShadow != null)
				{
					this.objectShadow.gameObject.SetActive(true);
				}
				if (this.objectShadowCustom != null)
				{
					this.objectShadowCustom.gameObject.SetActive(true);
				}
				base.GetComponent<BoxCollider2D>().enabled = true;
				this.bulletsCanPass = false;
				this.meleeCanPass = false;
				this.doorCooldown = 0.25f;
				if (myAgent != null)
				{
					if (myAgent.isPlayer > 0 && this.gc.serverPlayer)
					{
						this.gc.spawnerMain.SpawnNoise(this.tr.position, 0.2f, null, null, myAgent);
					}
					if (!remote && !this.boughtKeyInChunk)
					{
						this.gc.OwnCheck(myAgent, this.go, "Door", 0);
					}
				}
				if (this.locked)
				{
					if (this.prisonObject > 0 && !this.prisonWallDown)
					{
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent = this.gc.agentList[i];
							TileData tileData = this.gc.tileInfo.GetTileData(agent.tr.position);
							if (tileData.chunkID == agent.startingChunk && tileData.prison == agent.prisoner && tileData.prison > 0)
							{
								agent.prisoner = this.prisonObject;
							}
						}
					}
					if (this.prisonDoor > 0)
					{
						this.graphUpdateScene.setTag = 5;
						this.PlaceInPrison();
						this.graphUpdateScene.Apply();
					}
					else
					{
						this.graphUpdateScene.setTag = 4;
						this.graphUpdateScene.Apply();
					}
				}
				else if ((this.wasLocked || this.doorType == "DoorNoEntry") && this.outsideDoor)
				{
					this.graphUpdateScene.setTag = 8;
					this.graphUpdateScene.Apply();
				}
				this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, false, false);
				try
				{
					if (this.lightObstacle == null)
					{
						this.lightObstacle = this.tr.Find("LightObstacle").gameObject;
					}
					if (this.hasLightObstacle && this.lightObstacle != null)
					{
						this.lightObstacle.SetActive(true);
					}
				}
				catch
				{
				}
				TileData tileData2 = this.gc.tileInfo.GetTileData(this.tr.position);
				tileData2.wallSide = wallSideType.Door;
				if (this.gc.multiplayerMode && !this.gc.clientControlling)
				{
					if (!this.gc.serverPlayer)
					{
						if (myAgent != null)
						{
							myAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoor");
						}
						else
						{
							this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoor");
						}
					}
					else if (myAgent != null)
					{
						myAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoorClient");
					}
					else
					{
						this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoorClient");
					}
				}
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					Agent agent2 = this.gc.playerAgentList[j];
					if (agent2.localPlayer && agent2.interactionHelper.gameObject.activeSelf)
					{
						agent2.interactionHelper.StartCoroutine(agent2.interactionHelper.RefreshMe());
					}
				}
			}
		}
		else
		{
			if (myAgent != null)
			{
				myAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoor");
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoor");
			}
			base.StopInteraction();
		}
	}

	public void CloseDoorClient(Agent myAgent)
	{
		if (!this.destroyed)
		{
			base.GetComponent<BoxCollider2D>().enabled = true;
			this.objectHitbox.GetComponent<MeshRenderer>().enabled = true;
			if (this.objectShadow != null)
			{
				this.objectShadow.gameObject.SetActive(true);
			}
			if (this.objectShadowCustom != null)
			{
				this.objectShadowCustom.gameObject.SetActive(true);
			}
			try
			{
				if (this.lightObstacle == null)
				{
					this.lightObstacle = this.tr.Find("LightObstacle").gameObject;
				}
				if (this.hasLightObstacle && this.lightObstacle != null)
				{
					this.lightObstacle.SetActive(true);
				}
			}
			catch
			{
			}
			if (this.open)
			{
				if (myAgent != null)
				{
					if (myAgent.isPlayer > 0 && myAgent.localPlayer)
					{
						this.gc.audioHandler.Play(this, "DoorClose");
					}
					else
					{
						this.gc.audioHandler.Play(this, "DoorCloseAI");
					}
				}
				this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, false, false);
			}
			base.StopInteraction();
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent.localPlayer && agent.interactionHelper.gameObject.activeSelf)
				{
					agent.interactionHelper.StartCoroutine(agent.interactionHelper.RefreshMe());
				}
			}
		}
	}

	public void KnockOnDoor(Agent myAgent)
	{
		if (this.gc.serverPlayer)
		{
			if (!myAgent.blockedByDoor)
			{
				this.gc.audioHandler.Play(this, "DoorKnock");
			}
			bool flag = false;
			foreach (KeyValuePair<int, Noise> keyValuePair in this.gc.noiseDic)
			{
				Noise value = keyValuePair.Value;
				if (value.playfieldObject == this.doorHelper)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				this.gc.spawnerMain.SpawnNoise(this.doorHelper.tr.position, 2f, this.doorHelper, "DoorHelper", this.interactingAgent);
			}
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "KnockOnDoor");
		}
	}

	public void PlaceInPrison()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			TileData tileData = this.gc.tileInfo.GetTileData(agent.tr.position);
			if (tileData.chunkID == agent.curTileData.chunkID && tileData.prison > 0)
			{
				agent.prisoner = tileData.prison;
			}
		}
		for (int j = 0; j < this.gc.loadLevel.levelSizeAxis * 16; j++)
		{
			for (int k = 0; k < this.gc.loadLevel.levelSizeAxis * 16; k++)
			{
				if (this.gc.tileInfo.tileArray[j, k].prison == this.prisonObject && this.gc.tileInfo.tileArray[j, k].chunkID == this.startingChunk)
				{
					this.gc.tileInfo.tileArray[j, k].prisonOpened = false;
				}
			}
		}
		for (int l = 0; l < this.gc.objectRealList.Count; l++)
		{
			ObjectReal objectReal = this.gc.objectRealList[l];
			if (objectReal.startingChunk == this.startingChunk)
			{
				TileData tileData2 = this.gc.tileInfo.GetTileData(objectReal.tr.position);
				if (tileData2.prison > 0 && objectReal != this)
				{
					objectReal.NetworkprisonObject = tileData2.prison;
				}
			}
		}
		foreach (KeyValuePair<int, Item> keyValuePair in this.gc.itemDic)
		{
			Item value = keyValuePair.Value;
			if (value.startingChunk == this.startingChunk)
			{
				TileData tileData3 = this.gc.tileInfo.GetTileData(value.tr.position);
				if (tileData3.prison > 0)
				{
					value.prisonObject = tileData3.prison;
				}
			}
		}
	}

	public void FreeFromPrison(string openedType)
	{
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == this.startingChunk)
				{
					agent.agentActive = true;
					if (agent.prisoner == this.prisonObject)
					{
						if (agent.ownerID == 0)
						{
							agent.prisoner = 0;
							if (agent.zombified)
							{
								agent.NetworkstartingChunk = 0;
							}
							agent.prisonEscape = this.prisonObject;
							agent.cantSleep = true;
							agent.agentActive = true;
							agent.SetDefaultGoal("WanderFar");
							agent.canGoBetweenLevels = true;
							Danger danger = this.gc.spawnerMain.SpawnDanger(this, "Prison", "ChunkSizePlus");
							if (danger != null)
							{
								danger.tr.position = this.startingChunkReal.transform.position;
								danger.curPosition = danger.tr.position;
							}
							if (this.gc.percentChance(25) && agent.ownerID == 0 && !agent.dead)
							{
								agent.SayDialogue("PrisonEscape");
							}
							this.FreeAgentSpecialCases(agent);
							if (Door.freerAgent != null)
							{
								Door.freerAgent.freedAgents.Add(agent);
							}
							Door.freedPrisoners++;
						}
						else
						{
							agent.prisoner = 0;
						}
					}
				}
			}
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				ObjectReal objectReal = this.gc.objectRealList[j];
				if (objectReal.startingChunk == this.startingChunk && objectReal.prisonObject == this.prisonObject && objectReal != this)
				{
					objectReal.NetworkprisonObject = 0;
				}
			}
			foreach (KeyValuePair<int, Item> keyValuePair in this.gc.itemDic)
			{
				Item value = keyValuePair.Value;
				if (value.startingChunk == this.startingChunk && value.prisonObject == this.prisonObject)
				{
					value.prisonObject = 0;
				}
			}
			for (int k = 0; k < this.gc.loadLevel.levelSizeAxis * 16; k++)
			{
				for (int l = 0; l < this.gc.loadLevel.levelSizeAxis * 16; l++)
				{
					if (this.gc.tileInfo.tileArray[k, l].prison == this.prisonObject && this.gc.tileInfo.tileArray[k, l].chunkID == this.startingChunk)
					{
						this.gc.tileInfo.tileArray[k, l].prisonOpened = true;
					}
				}
			}
		}
	}

	public void FreeAgentSpecialCases(Agent myAgent)
	{
		bool flag = false;
		if (Door.freerAgent == null)
		{
			flag = true;
		}
		else if (Door.freerAgent.isPlayer == 0)
		{
			flag = true;
		}
		if (flag)
		{
			if (myAgent.agentName == "Gorilla")
			{
				if (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)
				{
					Door.freerAgent = this.gc.playerAgent;
				}
				else
				{
					float num = 100000f;
					for (int i = 0; i < this.gc.playerAgentList.Count; i++)
					{
						float num2 = Vector2.Distance(myAgent.tr.position, this.gc.playerAgentList[i].tr.position);
						if (num2 < num)
						{
							Door.freerAgent = this.gc.playerAgentList[i];
							num = num2;
						}
					}
				}
			}
		}
		else
		{
			Door.playerFreed = true;
		}
		if (Door.freerAgent != null)
		{
			Agent agent = null;
			if (myAgent.agentName == "Gorilla" || myAgent.agentName == "Gangbanger" || myAgent.agentName == "GangbangerB")
			{
				if (Door.freerAgent.agentName == myAgent.agentName && Door.freerAgent.isPlayer > 0)
				{
					agent = Door.freerAgent;
				}
				else
				{
					float num3 = 100000f;
					for (int j = 0; j < this.gc.playerAgentList.Count; j++)
					{
						float num4 = Vector2.Distance(myAgent.tr.position, this.gc.playerAgentList[j].tr.position);
						if (myAgent.agentName == this.gc.playerAgentList[j].agentName && num4 < num3)
						{
							agent = this.gc.playerAgentList[j];
							num3 = num4;
						}
					}
				}
				if (agent != null)
				{
					if (Door.playerFreed && !myAgent.dead)
					{
						myAgent.SayDialogue("Rescue");
					}
					if (agent.CanHaveMoreFollowers(false))
					{
						myAgent.relationships.JoinParty(agent);
						myAgent.job = "Follow";
						myAgent.jobCode = jobType.Follow;
						myAgent.SetFollowing(agent);
						myAgent.SetEmployer(agent);
						myAgent.SetTraversable(string.Empty);
						myAgent.killsForEmployer = 0;
					}
				}
			}
			string rel = myAgent.relationships.GetRel(Door.freerAgent);
			if (rel == "Neutral" || rel == "Friendly")
			{
				myAgent.relationships.SetRel(Door.freerAgent, "Loyal");
			}
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "Key" && item.specificChunk == this.startingChunk)
		{
			if (combineType == "Combine")
			{
				this.playerInvDatabase.SubtractFromItemCount(item, 1);
				this.Unlock();
				this.OpenDoor(this.interactingAgent);
				base.StopInteraction();
			}
			return true;
		}
		if (item.invItemName == "SkeletonKey")
		{
			if (combineType == "Combine")
			{
				this.Unlock();
				this.OpenDoor(this.interactingAgent);
				base.StopInteraction();
			}
			return true;
		}
		if (item.invItemName == "Crowbar")
		{
			if (combineType == "Combine")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, item, 2f, true, "Unlocking"));
			}
			return true;
		}
		if (item.invItemName == "Lockpick")
		{
			if (combineType == "Combine")
			{
				base.StartCoroutine(base.Operating(this.interactingAgent, item, 2f, true, "Unlocking"));
			}
			return true;
		}
		return false;
	}

	public override bool playerHasUsableItem(InvItem myItem)
	{
		if (this.locked)
		{
			if (myItem.canBeUsedOnDoor)
			{
				return true;
			}
			if (myItem.isKey)
			{
				if (myItem.specificSector == this.startingSector && this.startingSector != 0)
				{
					return true;
				}
				for (int i = 0; i < myItem.chunks.Count; i++)
				{
					if (myItem.chunks[i] == this.startingChunk)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public void AttemptDisarm()
	{
		if (this.gc.percentChance(this.FindDisarmPercentage(true)))
		{
			this.Disarm();
			this.OpenDoor(this.operatingAgent);
			this.operatingAgent.skillPoints.AddPoints("DisarmDetonatorPoints");
			base.StopInteraction();
		}
		else
		{
			this.PlaceDetonatorCountdown(this.interactingAgent);
			base.StopInteraction();
		}
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
		}
		else if (this.operatingItem == null)
		{
			if (this.operatingBarType == "DisarmingDetonator")
			{
				this.AttemptDisarm();
			}
		}
		else
		{
			string invItemName = this.operatingItem.invItemName;
			if (invItemName != null)
			{
				if (!(invItemName == "Lockpick"))
				{
					if (!(invItemName == "Crowbar"))
					{
						if (invItemName == "DoorDetonator")
						{
							this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 1);
							this.PlaceDetonatorCountdown(this.interactingAgent);
							this.PlaceDetonator();
							base.StopInteraction();
						}
					}
					else
					{
						this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 30);
						this.Unlock();
						this.operatingAgent.skillPoints.AddPoints("LockpickPoints");
						this.OpenDoor(this.operatingAgent);
						base.StopInteraction();
					}
				}
				else
				{
					bool flag = true;
					if (this.operatingAgent.statusEffects.hasTrait("ThiefToolsMayNotSubtract2"))
					{
						if (this.gc.percentChance(this.operatingAgent.DetermineLuck(80, "ThiefToolsMayNotSubtract", true)))
						{
							flag = false;
						}
					}
					else if (this.operatingAgent.statusEffects.hasTrait("ThiefToolsMayNotSubtract") && this.gc.percentChance(this.operatingAgent.DetermineLuck(40, "ThiefToolsMayNotSubtract", true)))
					{
						flag = false;
					}
					if (flag)
					{
						this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 1);
					}
					this.Unlock();
					this.OpenDoor(this.operatingAgent);
					this.operatingAgent.skillPoints.AddPoints("LockpickPoints");
					base.StopInteraction();
					if (this.gc.levelType == "Tutorial")
					{
						this.gc.tutorial.OpenedDoor();
					}
				}
			}
		}
	}

	public bool DoorIsInFrontOfAgent(Agent myAgent)
	{
		myAgent.agentHelperTr.localPosition = new Vector3(1.28f, 0f, 0f);
		if (this.direction == "E" || this.direction == "W")
		{
			if (myAgent.agentHelperTr.position.x > this.tr.position.x && myAgent.tr.position.x < this.tr.position.x)
			{
				return true;
			}
			if (myAgent.agentHelperTr.position.x < this.tr.position.x && myAgent.tr.position.x > this.tr.position.x)
			{
				return true;
			}
		}
		else
		{
			if (myAgent.agentHelperTr.position.y > this.tr.position.y && myAgent.tr.position.y < this.tr.position.y)
			{
				return true;
			}
			if (myAgent.agentHelperTr.position.y < this.tr.position.y && myAgent.tr.position.y > this.tr.position.y)
			{
				return true;
			}
		}
		return false;
	}

	public void PlaceDetonatorInitial()
	{
		this.NetworkplacedDetonatorInitial = true;
		this.Networklocked = true;
		this.NetworkwasLocked = true;
		this.noInterest = false;
		base.Networkhackable = true;
		this.graphUpdateScene.setTag = 5;
		this.graphUpdateScene.Apply();
		this.PlaceDetonator();
	}

	public void PlaceDetonator()
	{
		if (this.gc.serverPlayer)
		{
			this.NetworkhasDetonator = true;
			base.NetworkdamageAccumulates = true;
			base.NetworkdamageThreshold = 30;
			this.AddDetonatorAttachmentImage();
		}
		else
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlaceDetonator");
		}
	}

	public void AddDetonatorAttachmentImage()
	{
		Vector3 localPosition = this.attachmentImage.transform.localPosition;
		if (this.direction == "N" || this.direction == "S")
		{
			base.AddAttachmentImage("DoorDetonator", new Vector3(localPosition.x, localPosition.y + 0.08f, localPosition.z));
		}
		else
		{
			base.AddAttachmentImage("DoorDetonatorEW", new Vector3(localPosition.x, localPosition.y - 0.128f, localPosition.z));
		}
	}

	public void PlaceDetonatorCountdown(Agent myAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.doorDetonatorAgent = this.interactingAgent;
			if (this.placedDetonatorInitial)
			{
				this.timer = 1f;
				this.gc.spawnerMain.SpawnStatusText(this, "Canceled", this.gc.nameDB.GetName("Failed", "Interface"));
			}
			else
			{
				this.timer = 10f;
			}
			this.timeCountdownClock = (int)this.timer;
			base.InvokeRepeating("TimeCountdown", 0.01f, 1f);
		}
		else
		{
			myAgent.objectMult.ObjectAction(this.objectNetID, "PlaceDetonatorCountdown");
		}
	}

	public int FindDisarmPercentage(bool doingCalculation)
	{
		if (this.interactingAgent.statusEffects.hasTrait("TechExpert"))
		{
			return this.interactingAgent.DetermineLuck(100, "DoorDetonator", doingCalculation);
		}
		return this.interactingAgent.DetermineLuck(50, "DoorDetonator", doingCalculation);
	}

	public override void countdownReachedZero()
	{
		this.DoorDetonatorExplode();
	}

	public void DoorDetonatorExplode()
	{
		Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y + 0.02f, this.tr.position.z);
		if (this.doorDetonatorAgent == null)
		{
			this.doorDetonatorAgent = this.lastHitByAgent;
		}
		if (this.gc.serverPlayer)
		{
			bool flag = false;
			if (this.doorDetonatorAgent != null && this.doorDetonatorAgent.isPlayer > 0 && !this.doorDetonatorAgent.localPlayer)
			{
				flag = true;
			}
			this.gc.spawnerMain.SpawnExplosion(this.doorDetonatorAgent, this.tr.position, "Big", false, -1, false, flag);
		}
		this.doorDetonatorAgent = null;
		this.NetworkhasDetonator = false;
		base.RemoveAttachmentImage();
		this.FreeFromPrison("Door");
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer && agent.isPlayer != 0 && !agent.localPlayer)
				{
					return;
				}
				if (!this.gc.serverPlayer && !agent.localPlayer)
				{
					return;
				}
			}
			if ((agent.killerRobot || agent.butlerBot) && !this.open)
			{
				this.DamagedObject(agent, 300f);
			}
			if (this.fire != null && !this.fire.destroying)
			{
				this.fire.OnTriggerEnter2D(agent.agentCollider);
			}
			else if (!agent.bouncy && (agent.pathing > 0 || agent.inCombat))
			{
				if ((agent.isPlayer == 0 || agent.outOfControl) && this.doorCooldown <= 0f && !this.open && !this.locked)
				{
					bool flag = true;
					if (this.doorType == "DoorNoEntry" && this.startingChunk != agent.startingChunk && agent.brain.Goals[0].goalName != "DoJob" && agent.brain.Goals[0].goalName != "GetElectionResults" && !this.noEntryCleared && !agent.enraged && !agent.objectMult.rioter && !agent.zombified)
					{
						flag = false;
						if (this.DoorIsInFrontOfAgent(agent))
						{
							flag = true;
						}
					}
					if (agent.brain.Goals[0].goalName == "Patrol" && !agent.runBackToPosition && !agent.goBackToPosition)
					{
						flag = false;
					}
					if (this.hasDetonator && !agent.answeringDoor && agent.mostRecentGoal != "FleeDanger")
					{
						flag = false;
					}
					if (flag)
					{
						this.OpenDoor(agent);
						this.doorCooldown = 0.25f;
						foreach (KeyValuePair<int, Noise> keyValuePair in this.gc.noiseDic)
						{
							Noise value = keyValuePair.Value;
							if (value.type == "DoorHelper" && value.tr.position == this.doorHelper.tr.position)
							{
								value.timeLeft = 0f;
							}
						}
					}
				}
				else if ((agent.isPlayer == 0 || agent.outOfControl) && this.doorCooldown <= 0f && !this.open && this.locked)
				{
					bool flag2 = false;
					if (this.owner == agent.ownerID && this.startingChunk == agent.startingChunk && this.prisonWallDown)
					{
						flag2 = true;
					}
					else if (this.owner == agent.ownerID && this.startingChunk == agent.startingChunk && ((agent.prisoner == 0 && this.prisonObject == 0) || (agent.prisoner == 0 && this.graphUpdateScene.setTag == 4) || (this.prisonObject != 0 && this.prisonObject == agent.prisoner && agent.mostRecentGoal == "FleeDanger")))
					{
						flag2 = true;
					}
					if (!flag2 && this.prisonObject == 0)
					{
						int num = Physics2D.OverlapCircleNonAlloc(agent.tr.position, 0.08f, this.hitsAlloc);
						for (int i = 0; i < num; i++)
						{
							Collider2D collider2D = this.hitsAlloc[i];
							if (collider2D.CompareTag("DoorHelper"))
							{
								flag2 = true;
							}
						}
					}
					if (this.hasDetonator && !agent.answeringDoor && agent.mostRecentGoal != "FleeDanger")
					{
						flag2 = false;
					}
					if (this.doorType == "DoorAutomatic" || this.doorType == "DoorPanicRoom")
					{
						flag2 = false;
					}
					if (flag2)
					{
						this.OpenDoor(agent);
						this.doorCooldown = 0.25f;
						foreach (KeyValuePair<int, Noise> keyValuePair2 in this.gc.noiseDic)
						{
							Noise value2 = keyValuePair2.Value;
							if (value2.type == "DoorHelper" && value2.tr.position == this.doorHelper.tr.position)
							{
								value2.timeLeft = 0f;
							}
						}
					}
					else if (agent.prisoner == 0 && this.prisonDoor == 0 && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom" && agent.jobCode != jobType.LockpickDoor)
					{
						agent.justKnocked = 0.2f;
						this.KnockOnDoor(agent);
						if (agent.blockedByDoor == null)
						{
							agent.pathing = 0;
							agent.movement.PathStop();
							agent.blockedByDoorTime = 0.01f;
							agent.blockedByDoor = this;
							agent.isBlockedByDoor = true;
						}
					}
				}
			}
		}
	}

	public override void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideStay(collidingObject, isTrigger);
		if (collidingObject.CompareTag("Agent") && this.doorCooldown <= 0f)
		{
			Agent agent = (Agent)collidingObject;
			if (agent.walking)
			{
				this.ObjectCollide(agent, false);
			}
		}
	}

	private IEnumerator OpenDoorAnim()
	{
		this.objectHitbox.GetComponent<MeshRenderer>().enabled = false;
		yield return new WaitForSeconds(0.02f);
		yield break;
	}

	private IEnumerator CloseDoorAnim()
	{
		this.objectHitbox.GetComponent<MeshRenderer>().enabled = true;
		yield return new WaitForSeconds(0.02f);
		yield break;
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (this.hasDetonator)
		{
			this.DoorDetonatorExplode();
		}
		else if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.destroyingDoor = true;
		bool flag = false;
		if (this.prisonDoor > 0)
		{
			flag = true;
		}
		if (this.locked && this.prisonObject > 0 && !this.prisonWallDown)
		{
			Door.freerAgent = this.lastHitByAgent;
			this.FreeFromPrison("Door");
		}
		if (this.hasDetonator)
		{
			this.DoorDetonatorExplode();
		}
		this.Unlock();
		this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, true, true);
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.None;
		if (this.wasLocked && !this.locked && (flag || this.startingChunkRealDescription == "Hotel"))
		{
			base.DestroyKeyItem("Key");
		}
		this.gc.playfieldObjectDic.Remove(this.doorHelper.UID);
		this.gc.playfieldObjectDic.Remove(this.doorHelper2.UID);
		this.gc.objectRealList.Remove(this.doorHelper);
		this.gc.objectRealList.Remove(this.doorHelper2);
		this.gc.objectRealListActive.Remove(this.doorHelper);
		this.gc.objectRealListAnimator.Remove(this.doorHelper);
		this.gc.objectRealListUpdate.Remove(this.doorHelper);
		this.gc.objectRealListActive.Remove(this.doorHelper2);
		this.gc.objectRealListAnimator.Remove(this.doorHelper2);
		this.gc.objectRealListUpdate.Remove(this.doorHelper2);
		this.gc.objectRealListLateUpdate.Remove(this.doorHelper2);
		this.doorHelper.gameObject.SetActive(false);
		this.doorHelper2.gameObject.SetActive(false);
		this.lightObstacle.gameObject.SetActive(false);
		base.DestroyMe(damagerObject);
		if (this.gc.levelType == "Tutorial")
		{
			this.gc.tutorial.DestroyedDoor();
		}
	}

	private IEnumerator FreePrisonerPointsIfNotDead(Agent myAgent, List<Agent> myFreedAgents)
	{
		yield return new WaitForSeconds(0.2f);
		int numFreedAgents = 0;
		for (int i = 0; i < myFreedAgents.Count; i++)
		{
			if (!myFreedAgents[i].dead)
			{
				numFreedAgents++;
			}
			if (myFreedAgents[i].agentName == "Gorilla" && this.gc.serverPlayer)
			{
				this.gc.unlocks.DoUnlock("Gorilla", "Agent");
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcUnlockAll("Gorilla", "Agent");
				}
			}
		}
		if (numFreedAgents > 0)
		{
			myAgent.skillPoints.AddPoints("FreedPrisoner", numFreedAgents);
		}
		yield break;
	}

	public override void ObjectUpdate()
	{
		if (!this.doorPaused && this.doorCooldown > 0f)
		{
			this.doorCooldown -= Time.deltaTime;
		}
	}

	public override void ObjectLateUpdate()
	{
		base.ObjectLateUpdate();
		if (Door.freedPrisoners > 0)
		{
			if (Door.freerAgent != null && Door.playerFreed)
			{
				List<Agent> list = new List<Agent>();
				for (int i = 0; i < Door.freerAgent.freedAgents.Count; i++)
				{
					list.Add(Door.freerAgent.freedAgents[i]);
				}
				base.StartCoroutine(this.FreePrisonerPointsIfNotDead(Door.freerAgent, list));
			}
			Door.freedPrisoners = 0;
			if (Door.freerAgent != null)
			{
				Door.freerAgent.freedAgents.Clear();
			}
		}
	}

	private void UNetVersion()
	{
	}

	public bool Networklocked
	{
		get
		{
			return this.locked;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.locked, 1048576U);
		}
	}

	public bool NetworkwasLocked
	{
		get
		{
			return this.wasLocked;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.wasLocked, 2097152U);
		}
	}

	public bool Networkopen
	{
		get
		{
			return this.open;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.open, 4194304U);
		}
	}

	public bool NetworkplacedDetonatorInitial
	{
		get
		{
			return this.placedDetonatorInitial;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.placedDetonatorInitial, 8388608U);
		}
	}

	public string NetworkdoorType
	{
		get
		{
			return this.doorType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.doorType, 16777216U);
		}
	}

	public bool NetworkhasDetonator
	{
		get
		{
			return this.hasDetonator;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.hasDetonator, 33554432U);
		}
	}

	public bool NetworkdoMakeHard
	{
		get
		{
			return this.doMakeHard;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.doMakeHard, 67108864U);
		}
	}

	public Vector3 NetworkdoorHelperPosition
	{
		get
		{
			return this.doorHelperPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.doorHelperPosition, 134217728U);
		}
	}

	public Vector3 NetworkdoorHelper2Position
	{
		get
		{
			return this.doorHelper2Position;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.doorHelper2Position, 268435456U);
		}
	}

	public Vector3 NetworkdoorHelperScale
	{
		get
		{
			return this.doorHelperScale;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.doorHelperScale, 536870912U);
		}
	}

	public Vector3 NetworkdoorHelper2Scale
	{
		get
		{
			return this.doorHelper2Scale;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.doorHelper2Scale, 1073741824U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.locked);
			writer.Write(this.wasLocked);
			writer.Write(this.open);
			writer.Write(this.placedDetonatorInitial);
			writer.Write(this.doorType);
			writer.Write(this.hasDetonator);
			writer.Write(this.doMakeHard);
			writer.Write(this.doorHelperPosition);
			writer.Write(this.doorHelper2Position);
			writer.Write(this.doorHelperScale);
			writer.Write(this.doorHelper2Scale);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.locked);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.wasLocked);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.open);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.placedDetonatorInitial);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.doorType);
		}
		if ((base.syncVarDirtyBits & 33554432U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.hasDetonator);
		}
		if ((base.syncVarDirtyBits & 67108864U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.doMakeHard);
		}
		if ((base.syncVarDirtyBits & 134217728U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.doorHelperPosition);
		}
		if ((base.syncVarDirtyBits & 268435456U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.doorHelper2Position);
		}
		if ((base.syncVarDirtyBits & 536870912U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.doorHelperScale);
		}
		if ((base.syncVarDirtyBits & 1073741824U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.doorHelper2Scale);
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
			this.locked = reader.ReadBoolean();
			this.wasLocked = reader.ReadBoolean();
			this.open = reader.ReadBoolean();
			this.placedDetonatorInitial = reader.ReadBoolean();
			this.doorType = reader.ReadString();
			this.hasDetonator = reader.ReadBoolean();
			this.doMakeHard = reader.ReadBoolean();
			this.doorHelperPosition = reader.ReadVector3();
			this.doorHelper2Position = reader.ReadVector3();
			this.doorHelperScale = reader.ReadVector3();
			this.doorHelper2Scale = reader.ReadVector3();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.locked = reader.ReadBoolean();
		}
		if ((num & 2097152) != 0)
		{
			this.wasLocked = reader.ReadBoolean();
		}
		if ((num & 4194304) != 0)
		{
			this.open = reader.ReadBoolean();
		}
		if ((num & 8388608) != 0)
		{
			this.placedDetonatorInitial = reader.ReadBoolean();
		}
		if ((num & 16777216) != 0)
		{
			this.doorType = reader.ReadString();
		}
		if ((num & 33554432) != 0)
		{
			this.hasDetonator = reader.ReadBoolean();
		}
		if ((num & 67108864) != 0)
		{
			this.doMakeHard = reader.ReadBoolean();
		}
		if ((num & 134217728) != 0)
		{
			this.doorHelperPosition = reader.ReadVector3();
		}
		if ((num & 268435456) != 0)
		{
			this.doorHelper2Position = reader.ReadVector3();
		}
		if ((num & 536870912) != 0)
		{
			this.doorHelperScale = reader.ReadVector3();
		}
		if ((num & 1073741824) != 0)
		{
			this.doorHelper2Scale = reader.ReadVector3();
		}
	}
}
