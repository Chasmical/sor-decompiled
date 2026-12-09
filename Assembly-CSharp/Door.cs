using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
using UnityEngine;

public class Door : ObjectReal
{
	public ObjectReal doorHelper;

	public ObjectReal doorHelper2;

	public CornerCombatHelper cornerCombatHelper;

	public bool outsideDoor;

	public Agent distributedKey;

	public int prisonDoor;

	public bool prisonWallDown;

	public float doorCooldown = -1f;

	public bool doorPaused;

	public bool noEntryCleared;

	public bool openAfterLoad;

	public bool canComeIn;

	public GameObject lightObstacle;

	public static Agent freerAgent;

	public static bool playerFreed;

	public bool openingOwnCheck;

	public Agent doorDetonatorAgent;

	public bool hasLightObstacle;

	public static int freedPrisoners;

	public bool boughtKeyInChunk;

	private bool doorMustBeHard;

	private bool usedTutorialKey;

	private Collider2D[] hitsAlloc;

	private bool destroyingDoor;

	private Vector3 lightObstacleOriginalPosition;

	private bool interactingImmediate;

	public bool locked
	{
		get
		{
			return this.ora.bool1;
		}
		set
		{
			this.ora.bool1 = value;
		}
	}

	public bool wasLocked
	{
		get
		{
			return this.ora.bool2;
		}
		set
		{
			this.ora.bool2 = value;
		}
	}

	public bool open
	{
		get
		{
			return this.ora.bool3;
		}
		set
		{
			this.ora.bool3 = value;
		}
	}

	public int placedDetonatorInitial
	{
		get
		{
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public string doorType
	{
		get
		{
			return this.ora.objectString1;
		}
		set
		{
			this.ora.NetworkobjectString1 = value;
		}
	}

	public bool doMakeHard
	{
		get
		{
			return this.ora.bool4;
		}
		set
		{
			this.ora.bool4 = value;
		}
	}

	public bool hasDetonator
	{
		get
		{
			return this.ora.bool5;
		}
		set
		{
			this.ora.bool5 = value;
		}
	}

	public Vector3 doorHelperPosition
	{
		get
		{
			return this.ora.vector2_1;
		}
		set
		{
			this.ora.Networkvector2_1 = value;
		}
	}

	public Vector3 doorHelper2Position
	{
		get
		{
			return this.ora.vector2_2;
		}
		set
		{
			this.ora.Networkvector2_2 = value;
		}
	}

	public Vector3 doorHelperScale
	{
		get
		{
			return this.ora.vector2_3;
		}
		set
		{
			this.ora.Networkvector2_3 = value;
		}
	}

	public Vector3 doorHelper2Scale
	{
		get
		{
			return this.ora.vector2_4;
		}
		set
		{
			this.ora.Networkvector2_4 = value;
		}
	}

	public void SetVars()
	{
		this.noShadow = true;
		this.noInterest = true;
		this.hasLightObstacle = true;
		this.hitsAlloc = new Collider2D[100];
		this.collidersDontDisappear = true;
		this.attachmentImage = this.tr.Find("AttachmentImage").GetComponent<tk2dSprite>();
		this.cornerCombatHelper = this.tr.Find("CornerCombatHelper").GetComponent<CornerCombatHelper>();
		this.doorHelper = base.transform.Find("DoorHelper").GetComponent<DoorHelper>();
		this.doorHelper2 = base.transform.Find("DoorHelper2").GetComponent<DoorHelper2>();
		this.importantToClient = true;
		this.alwaysVisibleRogueVision = true;
		this.needsObjectCollideStay = true;
		this.hasUpdate = true;
		this.hasLateUpdate = true;
		base.damageAccumulates = true;
		this.isDoor = true;
		if (!this.gc.streamingWorld && this.doorHelper.transform.localScale != Vector3.one)
		{
			this.doorHelper.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		if (!this.gc.streamingWorld && this.doorHelper2.transform.localScale != Vector3.one)
		{
			this.doorHelper2.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.locked)
		{
			this.locked = false;
		}
		if (this.wasLocked)
		{
			this.wasLocked = false;
		}
		if (this.open)
		{
			this.open = false;
		}
		this.outsideDoor = false;
		if (this.placedDetonatorInitial != 0)
		{
			this.placedDetonatorInitial = 0;
		}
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
		if (this.doorType != "")
		{
			this.doorType = "";
		}
		Door.freerAgent = null;
		Door.playerFreed = false;
		this.openingOwnCheck = false;
		this.doorDetonatorAgent = null;
		if (this.hasDetonator)
		{
			this.hasDetonator = false;
		}
		this.hasLightObstacle = false;
		Door.freedPrisoners = 0;
		this.boughtKeyInChunk = false;
		this.doorMustBeHard = false;
		this.usedTutorialKey = false;
		if (this.doMakeHard)
		{
			this.doMakeHard = false;
		}
		this.destroyingDoor = false;
		if (this.doorHelperPosition != Vector3.zero)
		{
			this.doorHelperPosition = Vector3.zero;
		}
		if (this.doorHelper2Position != Vector3.zero)
		{
			this.doorHelper2Position = Vector3.zero;
		}
		if (this.doorHelperScale != Vector3.zero)
		{
			this.doorHelperScale = Vector3.zero;
		}
		if (this.doorHelper2Scale != Vector3.zero)
		{
			this.doorHelper2Scale = Vector3.zero;
		}
		try
		{
			if (!this.gc.streamingWorld)
			{
				if (this.doorHelper.tr.localScale != Vector3.one)
				{
					this.doorHelper.tr.localScale = Vector3.one;
				}
				if (this.doorHelper.tr.localPosition != Vector3.zero)
				{
					this.doorHelper.tr.localPosition = Vector3.zero;
				}
			}
			this.doorHelper.gameObject.SetActive(true);
			this.doorHelper.RevertAllVars();
		}
		catch
		{
			string text = "Error in RevertAllVars DoorHelper: ";
			string text2 = ((this != null) ? this.ToString() : null);
			string text3 = " - ";
			ObjectReal objectReal = this.doorHelper;
			Debug.LogError(text + text2 + text3 + ((objectReal != null) ? objectReal.ToString() : null));
		}
		try
		{
			if (!this.gc.streamingWorld)
			{
				if (this.doorHelper2.tr.localScale != Vector3.one)
				{
					this.doorHelper2.tr.localScale = Vector3.one;
				}
				if (this.doorHelper2.tr.localPosition != Vector3.zero)
				{
					this.doorHelper2.tr.localPosition = Vector3.zero;
				}
			}
			this.doorHelper2.gameObject.SetActive(true);
			this.doorHelper2.RevertAllVars();
		}
		catch
		{
			string text4 = "Error in RevertAllVars DoorHelper2: ";
			string text5 = ((this != null) ? this.ToString() : null);
			string text6 = " - ";
			ObjectReal objectReal2 = this.doorHelper2;
			Debug.LogError(text4 + text5 + text6 + ((objectReal2 != null) ? objectReal2.ToString() : null));
		}
		try
		{
			this.cornerCombatHelper.RevertAllVars();
		}
		catch
		{
			string text7 = "Error in RevertAllVars cornerCombatHelper: ";
			string text8 = ((this != null) ? this.ToString() : null);
			string text9 = " - ";
			CornerCombatHelper cornerCombatHelper = this.cornerCombatHelper;
			Debug.LogError(text7 + text8 + text9 + ((cornerCombatHelper != null) ? cornerCombatHelper.ToString() : null));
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

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.open || (!this.locked && this.wasLocked) || (this.placedDetonatorInitial != 0 && !this.hasDetonator))
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.boolList[elementPosition] = this.open;
		worldData.boolList2[elementPosition] = this.locked;
		worldData.boolList3[elementPosition] = this.hasDetonator;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.open = worldData.boolList[elementPosition];
		this.locked = worldData.boolList2[elementPosition];
		this.hasDetonator = worldData.boolList3[elementPosition];
		Debug.Log("LOAD: " + ((this != null) ? this.ToString() : null) + " - " + this.open.ToString());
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
		if (base.direction == "N" || base.direction == "S")
		{
			this.customShadow = true;
		}
		else
		{
			this.customShadow = false;
		}
		base.StartCoroutine(this.WaitToStart());
	}

	public void SpawnActions(Vector3 spawnPosition2, Vector3 spawnPosition3, int ownedByID, int myStartingChunk, string tempDir, int myExtraVar, BoxCollider2D boxCollider2D, tk2dTileMap tilemapWalls)
	{
		if (!this.gc.streamingWorld)
		{
			this.doorHelper.transform.position = spawnPosition2;
		}
		this.doorHelper.objectName = "DoorHelper";
		this.doorHelper.owner = ownedByID;
		this.doorHelper.startingChunk = myStartingChunk;
		this.doorHelper.startingPosition = base.transform.position;
		this.doorHelper.transform.SetParent(base.transform);
		if (!this.gc.streamingWorld)
		{
			this.doorHelper2.transform.position = spawnPosition3;
		}
		this.doorHelper2.objectName = "DoorHelper2";
		this.doorHelper2.owner = ownedByID;
		this.doorHelper2.startingChunk = myStartingChunk;
		this.doorHelper2.startingPosition = base.transform.position;
		this.doorHelper2.transform.SetParent(base.transform);
		this.doorHelper.GetComponent<DoorHelper>().door = this;
		this.doorHelper2.GetComponent<DoorHelper2>().door = this;
		base.direction = tempDir;
		if (tempDir == "N" || tempDir == "S")
		{
			if (!this.gc.streamingWorld)
			{
				boxCollider2D.size = new Vector2(0.64f, 0.4f);
				boxCollider2D.offset = new Vector2(0f, 0.12f);
				this.spr.transform.position = new Vector3(this.spr.transform.position.x, this.spr.transform.position.y + 0.12f, this.spr.transform.position.z);
			}
		}
		else if (tempDir == "W" || tempDir == "E")
		{
			if (!this.gc.streamingWorld)
			{
				boxCollider2D.size = new Vector2(0.24f, 0.84f);
				boxCollider2D.offset = new Vector2(0f, -0.1f);
				base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.28f, base.transform.position.z);
			}
			base.ChangeSprite("DoorNS");
		}
		if (myExtraVar == 1 && (this.gc.serverPlayer || this.gc.clientControlling))
		{
			this.Lock();
			this.doMakeHard = true;
		}
		else if (myExtraVar == 7 && (this.gc.serverPlayer || this.gc.clientControlling))
		{
			this.Lock();
			this.doMakeHard = true;
			this.doorMustBeHard = true;
		}
		else if (myExtraVar == 8 && (this.gc.serverPlayer || this.gc.clientControlling))
		{
			this.Lock();
			this.doMakeHard = false;
		}
		if (myExtraVar == 2 && (this.gc.serverPlayer || this.gc.clientControlling))
		{
			string text = "";
			if (base.direction == "E" || base.direction == "W")
			{
				text = "NS";
			}
			base.ChangeSprite("DoorNoEntry" + text);
			this.doorType = "DoorNoEntry";
		}
		if (myExtraVar == 3)
		{
			this.LockOrDetonatorOrNo();
		}
		if (myExtraVar == 4)
		{
			this.DetonatorOrNo();
		}
		if (myExtraVar == 5)
		{
			this.LockOrDetonator();
		}
		if (myExtraVar == 9)
		{
			this.Lock();
			this.doMakeHard = true;
			this.doorType = "DoorAutomatic";
			this.openAfterLoad = true;
		}
		else if (myExtraVar == 10)
		{
			this.Lock();
			this.doMakeHard = true;
			this.doorType = "DoorPanicRoom";
			this.openAfterLoad = true;
		}
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterialOffset = 0;
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterialOffsetTop = 0;
		if (this.gc.streamingWorld && this.open)
		{
			this.gc.tileInfo.GetTileData(this.tr.position).wallMaterial = wallMaterialType.DoorOpen;
			return;
		}
		this.gc.tileInfo.GetTileData(this.tr.position).wallMaterial = wallMaterialType.Door;
	}

	private IEnumerator WaitToStart()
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
		while (this.doorType == "" || this.doorType == null)
		{
			yield return null;
		}
		this.Start2();
		yield break;
	}

	public void Start2()
	{
		if (this.gc.streamingWorld)
		{
			this.gc.loadLevel.ClearDoorWindowWalls("Door", this.tr.position.x, this.tr.position.y);
			if (this.gc.serverPlayer && !this.gc.tileInfo.doorPositions.Contains(new Vector2(this.tr.position.x, this.tr.position.y)))
			{
				this.gc.tileInfo.doorPositions.Add(new Vector2(this.tr.position.x, this.tr.position.y));
			}
		}
		this.attachmentImage.transform.position = new Vector3(this.tr.position.x, this.tr.position.y, this.objectSprite.tr.position.z - 0.0001f);
		if (!this.gc.serverPlayer && !this.gc.clientControlling)
		{
			if (this.tr.Find("DoorHelper") != null)
			{
				this.doorHelper.GetComponent<DoorHelper>().door = this;
				if (!this.gc.streamingWorld)
				{
					this.doorHelper.tr.position = this.doorHelperPosition;
					this.doorHelper.tr.localScale = new Vector3(this.doorHelperScale.x, this.doorHelperScale.y, 1f);
				}
				this.doorHelper.startingChunk = base.startingChunk;
				this.doorHelper.startingChunkReal = this.startingChunkReal;
				this.doorHelper.hasStartingChunkReal = true;
			}
			if (this.tr.Find("DoorHelper2") != null)
			{
				this.doorHelper2.GetComponent<DoorHelper2>().door = this;
				if (!this.gc.streamingWorld)
				{
					this.doorHelper2.tr.position = this.doorHelper2Position;
					this.doorHelper2.tr.localScale = new Vector3(this.doorHelper2Scale.x, this.doorHelper2Scale.y, 1f);
				}
				this.doorHelper2.startingChunk = base.startingChunk;
				this.doorHelper2.startingChunkReal = this.startingChunkReal;
				this.doorHelper.hasStartingChunkReal = true;
			}
			if (this.hasDetonator && !base.destroyed)
			{
				this.AddDetonatorAttachmentImage();
			}
			if (this.placedDetonatorInitial == 1)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorArmed", "Object"));
			}
			else if (this.doorType != "Hard" && this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorLocked", "Object"));
			}
			else if (this.doorType == "Hard" && this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
			else if (this.doorType == "Hard" && !this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorHard", "Object"));
			}
			else if (this.doorType == "DoorNoEntry")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorNoEntry", "Object"));
			}
			else if (this.doorType == "DoorAutomatic")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
			else if (this.doorType == "DoorPanicRoom")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
			else
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"));
			}
			string text = "";
			if (!base.damageAccumulates && this.locked)
			{
				text = "DoorHardLocked";
			}
			else if (!base.damageAccumulates && !this.locked)
			{
				text = "DoorHard";
			}
			else if (base.damageAccumulates && this.locked)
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
			else if (base.damageAccumulates && !this.locked)
			{
				text = "Door";
			}
			if (base.direction == "E" || base.direction == "W")
			{
				text += "NS";
			}
			if (!base.destroyed)
			{
				base.SetObjectSprite(text);
			}
		}
		if (((!this.gc.serverPlayer && !this.gc.clientControlling) || this.gc.streamingWorld) && this.open)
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
		this.distributedKey = null;
		this.doorDetonatorAgent = null;
		this.graphUpdateScene.modifyTag = true;
		if (this.doorType == "" || this.doorType == null)
		{
			this.doorType = "Normal";
		}
		if (this.doorType == "Normal" || this.doorType == "DoorNoEntry")
		{
			base.damageAccumulates = true;
			base.damageThreshold = 30;
		}
		else
		{
			base.damageAccumulates = false;
			base.damageThreshold = 50;
		}
		this.DetermineIfOutsideDoor();
		if (this.doorType == "Normal" && this.outsideDoor && (base.startingChunkRealDescription == "Hideout" || base.startingChunkRealDescription == "Factory" || base.startingChunkRealDescription == "Greenhouse" || base.startingChunkRealDescription == "MilitaryOutpost") && !this.locked && !this.hasDetonator)
		{
			string text2 = "";
			if (base.direction == "E" || base.direction == "W")
			{
				text2 = "NS";
			}
			if (!base.destroyed)
			{
				base.SetObjectSprite("DoorNoEntry" + text2);
			}
			this.doorType = "DoorNoEntry";
		}
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			if (this.placedDetonatorInitial == 1)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorArmed", "Object"));
			}
			else if (this.doorType != "Hard" && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom" && this.locked)
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorLocked", "Object"));
			}
			else if (this.doorType == "DoorNoEntry")
			{
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorNoEntry", "Object"));
				if (this.outsideDoor)
				{
					this.graphUpdateScene.setTag = 8;
				}
			}
		}
		if (this.doorType == "DoorPanicRoom")
		{
			if (this.gc.streamingWorld)
			{
				for (int i = 0; i < this.gc.streamingWorldController.tileArrays.Count; i++)
				{
					StreamingTileArray streamingTileArray = this.gc.streamingWorldController.tileArrays[i];
					if (streamingTileArray.chunkID == base.startingChunk)
					{
						Chunk chunk = streamingTileArray.chunk;
						TileData[,] tileArray = streamingTileArray.tileArray;
						for (int j = 0; j < 16; j++)
						{
							for (int k = 0; k < 16; k++)
							{
								TileData tileData = this.gc.tileInfo.tileArray[j, k];
								if (tileData.prison == this.curTileData.prison && tileData.chunkID == base.startingChunk)
								{
									tileData.panicRoom = true;
								}
							}
						}
					}
				}
			}
			else
			{
				for (int l = 0; l < 160; l++)
				{
					for (int m = 0; m < 160; m++)
					{
						TileData tileData2 = this.gc.tileInfo.tileArray[l, m];
						if (tileData2.prison == this.curTileData.prison && tileData2.chunkID == base.startingChunk)
						{
							tileData2.panicRoom = true;
						}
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
		if (base.direction == "E" || base.direction == "W")
		{
			if (!this.gc.streamingWorld)
			{
				this.objectSprite.objectHitbox.size = new Vector2(0.56f, 1.04f);
			}
			this.lightObstacle.transform.position = new Vector3(this.lightObstacle.transform.position.x, this.lightObstacle.transform.position.y - 0.3f, this.lightObstacle.transform.position.z);
			this.lightObstacle.transform.position = new Vector3(base.transform.position.x + 0.24f, this.lightObstacle.transform.position.y, this.lightObstacle.transform.position.z);
			this.lightObstacle.transform.localScale = new Vector3(0.4f, 1.14f, 1f);
			base.StartCoroutine(this.SetLightObstacleStuff());
		}
		else
		{
			if (!this.gc.streamingWorld)
			{
				this.objectSprite.objectHitbox.size = new Vector2(0.64f, 0.56f);
			}
			this.lightObstacle.transform.position = new Vector3(this.lightObstacle.transform.position.x, this.lightObstacle.transform.position.y - 0.36f + 0.25f, this.lightObstacle.transform.position.z);
			this.lightObstacle.transform.localScale = new Vector3(1.5f, 1.2f, 1f);
			this.lightObstacle.transform.localScale = new Vector3(1.1f, 0.2f, 1f);
			this.lightObstacle.transform.localPosition = new Vector3(0f, 0.54f, 0f);
			base.StartCoroutine(this.SetLightObstacleStuff());
		}
		base.StartCoroutine(this.SetDoorAsWall());
		if (!this.outsideDoor && !this.locked && (this.gc.serverPlayer || this.gc.clientControlling) && !this.gc.streamingWorld)
		{
			if (base.direction == "N" || base.direction == "S")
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
			if (this.doMakeHard && !this.gc.loadLevel.doorsMakeHard.Contains(this))
			{
				this.gc.loadLevel.doorsMakeHard.Add(this);
			}
		}
		this.doorHelperPosition = this.doorHelper.tr.position;
		this.doorHelperScale = this.doorHelper.tr.localScale;
		this.doorHelper2Position = this.doorHelper2.tr.position;
		this.doorHelper2Scale = this.doorHelper2.tr.localScale;
		if (!this.locked && this.doorType != "DoorNoEntry" && !this.hasDetonator)
		{
			this.immediateInteractions = true;
		}
		base.StartCoroutine(this.GraphUpdateLate());
	}

	private IEnumerator GraphUpdateLate()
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
		this.graphUpdateScene.Apply();
		if (this.openAfterLoad)
		{
			this.OpenDoor(null);
		}
		if (base.prisonObject != 0)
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
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
		}
		if (this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x + 0.64f, this.tr.position.y), "ObjectReal", "Bars") || this.gc.tileInfo.IsOverlappingObject(new Vector2(this.tr.position.x - 0.64f, this.tr.position.y), "ObjectReal", "Bars"))
		{
			this.doorMustBeHard = true;
		}
		yield break;
	}

	public IEnumerator SetLightObstacleStuff()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else if (!this.gc.serverPlayer && !this.gc.clientControlling)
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
			Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y + 0.48f, this.tr.position.z);
			Vector3 vector2 = new Vector3(this.tr.position.x, this.tr.position.y - 0.48f, this.tr.position.z);
			Vector3 vector3 = new Vector3(this.tr.position.x + 0.48f, this.tr.position.y, this.tr.position.z);
			Vector3 vector4 = new Vector3(this.tr.position.x - 0.48f, this.tr.position.y, this.tr.position.z);
			if (!this.gc.tileInfo.IsOverlapping(vector, "Wall") && !this.gc.tileInfo.IsOverlapping(vector2, "Wall") && !this.gc.tileInfo.IsOverlapping(vector3, "Wall") && !this.gc.tileInfo.IsOverlapping(vector4, "Wall"))
			{
				this.lightObstacle.SetActive(false);
				this.hasLightObstacle = false;
				this.noShadow = false;
			}
			if ((this.open || base.destroyed || this.destroying) && this.hasLightObstacle && this.lightObstacle.activeSelf)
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
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadCompleteEarly)
			{
				yield return null;
			}
		}
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		tileData.wallSide = wallSideType.Door;
		this.gc.tileInfo.DestroyDoorAloneShadows(tileData.posX, tileData.posY);
		this.gc.tileInfo.settingDoorFirstTime = true;
		if (!base.destroyed)
		{
			if (!this.gc.streamingWorld || !this.gc.serverPlayer)
			{
				this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, false, this.open);
			}
			else
			{
				this.gc.tileInfo.DetermineDoorLightObstacle(this);
			}
		}
		else
		{
			this.gc.tileInfo.DestroyWallTileAtPosition(this.tr.position.x, this.tr.position.y, false, null);
		}
		this.gc.tileInfo.settingDoorFirstTime = false;
		yield break;
	}

	public void MakeDoorHard()
	{
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			int num = this.gc.FindScenarioDifficulty(this);
			if (this.gc.streamingWorld)
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
			}
			else
			{
				global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
			}
			string text = this.gc.rnd.RandomSelect("DoorIsHard" + num.ToString(), "Others");
			if (this.startingChunkReal.quested && this.prisonDoor == 0)
			{
				text = "No";
			}
			if (this.gc.levelType == "Tutorial" || this.gc.levelType == "HomeBase")
			{
				this.doorMustBeHard = true;
			}
			if (text == "Yes" || this.doorMustBeHard)
			{
				if (this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
				{
					this.doorType = "Hard";
				}
				base.cantMakeFollowersAttack = true;
				string text2 = "";
				if (base.direction == "E" || base.direction == "W")
				{
					text2 = "NS";
				}
				base.SetObjectSprite("DoorHardLocked" + text2);
				base.damageAccumulates = false;
				base.damageThreshold = 50;
				base.fireProof = true;
				base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorHardLocked", "Object"));
			}
		}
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
		if (!base.isBroken() && !this.tempNoOperating)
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
			if (this.doorCooldown <= 0f && !this.DoorBlocked(false) && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
			{
				this.CloseDoor(agent);
			}
			base.StopInteraction();
		}
		else
		{
			Agent interactingAgent = this.interactingAgent;
			bool flag = false;
			bool flag2 = false;
			if (base.direction == "E" || base.direction == "W")
			{
				if (Mathf.Abs(this.doorHelper.tr.position.x - agent.tr.position.x) < 0.5f)
				{
					flag2 = true;
				}
			}
			else if (Mathf.Abs(this.doorHelper.tr.position.y - agent.tr.position.y) < 0.5f)
			{
				flag2 = true;
			}
			if (this.locked && this.placedDetonatorInitial == 0 && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
			{
				if (flag2 && this.gc.levelShape == 0 && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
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
						if (this.doorCooldown <= 0f && !this.DoorBlocked(false))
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
				if ((flag2 && this.gc.levelShape == 0) || base.prisonObject != 0 || this.gc.levelType == "Tutorial" || this.gc.levelType == "HomeBase" || !this.outsideDoor)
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
						if (this.doorCooldown <= 0f && !this.DoorBlocked(false))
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
			else if (this.placedDetonatorInitial == 1)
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
			if (this.placedDetonatorInitial == 1)
			{
				this.buttons.Add("AttemptDisarmDoorDetonator");
				this.buttonsExtra.Add(" (" + this.FindDisarmPercentage(false).ToString() + "%)");
				this.buttons.Add("HackExplode");
				this.buttonsExtra.Add("");
				return;
			}
		}
		else if (this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
		{
			if (this.placedDetonatorInitial == 1 && !this.interactingAgent.isHoisting)
			{
				this.buttons.Add("AttemptDisarmDoorDetonator");
				this.buttonsExtra.Add(" (" + this.FindDisarmPercentage(false).ToString() + "%)");
				return;
			}
			if (this.doorType == "DoorNoEntry")
			{
				this.buttons.Add("Open");
				this.buttonsExtra.Add("");
			}
			if (base.prisonObject == 0 && this.gc.levelShape == 0 && this.extraVar != 7 && this.gc.levelType != "Tutorial" && this.gc.levelType != "HomeBase")
			{
				this.buttons.Add("Knock");
				this.buttonsExtra.Add("");
			}
			if (this.doorType == "DoorNoEntry" && this.interactingAgent.inventory.HasItem("DoorDetonator") && !this.hasDetonator && !this.interactingAgent.isHoisting)
			{
				this.buttons.Add("PlaceDetonator");
				this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("DoorDetonator").invItemCount.ToString() + ")");
			}
			if (this.doorType != "DoorNoEntry")
			{
				bool flag = false;
				foreach (InvItem invItem in this.interactingAgent.inventory.InvItemList)
				{
					if ((invItem.invItemName == "Key" || invItem.invItemName == "KeyCard") && (invItem.chunks.Contains(base.startingChunk) || (invItem.sectors.Contains(base.startingSector) && base.startingSector != 0)))
					{
						this.buttons.Add("UseKey");
						this.buttonsExtra.Add("");
						flag = true;
					}
				}
				if (!flag && this.interactingAgent.inventory.HasItem("SkeletonKey"))
				{
					this.buttons.Add("UseSkeletonKey");
					this.buttonsExtra.Add("");
					flag = true;
				}
				if (!flag && this.interactingAgent.inventory.HasItem("Lockpick") && !this.interactingAgent.isHoisting)
				{
					this.buttons.Add("UseLockpick");
					this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Lockpick").invItemCount.ToString() + ")");
				}
				if (!flag && this.interactingAgent.inventory.HasItem("Crowbar") && !this.interactingAgent.isHoisting)
				{
					this.buttons.Add("UseCrowbar");
					this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("Crowbar").invItemCount.ToString() + ") -30");
				}
				if (this.interactingAgent.inventory.HasItem("DoorDetonator") && !this.hasDetonator && !this.interactingAgent.isHoisting)
				{
					this.buttons.Add("PlaceDetonator");
					this.buttonsExtra.Add(" (" + this.interactingAgent.inventory.FindItem("DoorDetonator").invItemCount.ToString() + ")");
				}
			}
		}
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(buttonText);
			if (num <= 1501213651U)
			{
				if (num <= 1147204383U)
				{
					if (num != 26449490U)
					{
						if (num == 1147204383U)
						{
							if (buttonText == "Knock")
							{
								this.KnockOnDoor(this.interactingAgent);
								base.StopInteraction();
								return;
							}
						}
					}
					else if (buttonText == "UseSkeletonKey")
					{
						this.Unlock();
						this.OpenDoor(this.interactingAgent);
						base.StopInteraction();
						return;
					}
				}
				else if (num != 1401622761U)
				{
					if (num == 1501213651U)
					{
						if (buttonText == "UseKey")
						{
							this.Unlock();
							this.OpenDoor(this.interactingAgent);
							base.StopInteraction();
							return;
						}
					}
				}
				else if (buttonText == "Open")
				{
					this.OpenDoor(this.interactingAgent);
					base.StopInteraction();
					return;
				}
			}
			else if (num <= 2228848644U)
			{
				if (num != 2135827384U)
				{
					if (num == 2228848644U)
					{
						if (buttonText == "UseCrowbar")
						{
							base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Crowbar"), 2f, true, "Unlocking"));
							return;
						}
					}
				}
				else if (buttonText == "PlaceDetonator")
				{
					base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("DoorDetonator"), 2f, true, "PlacingDetonator"));
					return;
				}
			}
			else if (num != 2625214837U)
			{
				if (num != 2682003912U)
				{
					if (num == 3934931374U)
					{
						if (buttonText == "UseLockpick")
						{
							base.StartCoroutine(base.Operating(this.interactingAgent, this.interactingAgent.inventory.FindItem("Lockpick"), 2f, true, "Unlocking"));
							return;
						}
					}
				}
				else if (buttonText == "AttemptDisarmDoorDetonator")
				{
					if (this.interactingAgent.interactionHelper.interactingFar)
					{
						this.AttemptDisarm();
						return;
					}
					base.StartCoroutine(base.Operating(this.interactingAgent, null, 2f, true, "DisarmingDetonator"));
					return;
				}
			}
			else if (buttonText == "Unlock")
			{
				base.ShowUseOn("Unlock");
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(myAction);
			if (num <= 2135827384U)
			{
				if (num <= 1135247796U)
				{
					if (num != 36337202U)
					{
						if (num != 543183606U)
						{
							if (num == 1135247796U)
							{
								if (myAction == "CloseDoorClient")
								{
									this.CloseDoorClient(causerAgent);
								}
							}
						}
						else if (myAction == "KnockOnDoor")
						{
							this.KnockOnDoor(causerAgent);
						}
					}
					else if (myAction == "OpenDoorMindControl")
					{
						this.OpenDoor(extraObject.playfieldObjectAgent);
					}
				}
				else if (num <= 1322378004U)
				{
					if (num != 1144116271U)
					{
						if (num == 1322378004U)
						{
							if (myAction == "MindControlInteract")
							{
								this.MindControlInteract(causerAgent, extraObject.playfieldObjectAgent);
							}
						}
					}
					else if (myAction == "UnlockFromHost")
					{
						if (this.doorType == "Hard")
						{
							base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorHard", "Object"));
						}
						else
						{
							base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"));
						}
					}
				}
				else if (num != 1907633506U)
				{
					if (num == 2135827384U)
					{
						if (myAction == "PlaceDetonator")
						{
							this.PlaceDetonator();
						}
					}
				}
				else if (myAction == "Lock")
				{
					this.Lock();
				}
			}
			else if (num <= 3454359927U)
			{
				if (num <= 2625214837U)
				{
					if (num != 2326257390U)
					{
						if (num == 2625214837U)
						{
							if (myAction == "Unlock")
							{
								this.Unlock();
							}
						}
					}
					else if (myAction == "OpenDoorClient")
					{
						this.OpenDoorClient(causerAgent);
					}
				}
				else if (num != 2708452629U)
				{
					if (num == 3454359927U)
					{
						if (myAction == "Disarm")
						{
							this.Disarm();
						}
					}
				}
				else if (myAction == "OpenDoor")
				{
					this.OpenDoor(causerAgent);
				}
			}
			else if (num <= 3927745220U)
			{
				if (num != 3588058878U)
				{
					if (num == 3927745220U)
					{
						if (myAction == "CloseDoorMindControl")
						{
							this.CloseDoor(extraObject.playfieldObjectAgent);
						}
					}
				}
				else if (myAction == "AllowImmediateInteractions")
				{
					this.AllowImmediateInteractions();
				}
			}
			else if (num != 4063243907U)
			{
				if (num == 4118137507U)
				{
					if (myAction == "PlaceDetonatorCountdown")
					{
						this.PlaceDetonatorCountdown(causerAgent);
					}
				}
			}
			else if (myAction == "CloseDoor")
			{
				this.CloseDoor(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public bool MindControlInteract(Agent agent, Agent otherAgent)
	{
		if (this.open)
		{
			if (this.gc.serverPlayer)
			{
				otherAgent.movement.RotateToObject(base.gameObject);
			}
			this.CloseDoor(otherAgent);
			return true;
		}
		if (this.locked)
		{
			if (this.gc.serverPlayer)
			{
				bool flag = false;
				foreach (InvItem invItem in otherAgent.inventory.InvItemList)
				{
					if ((invItem.invItemName == "Key" || invItem.invItemName == "KeyCard") && (invItem.chunks.Contains(base.startingChunk) || (invItem.sectors.Contains(base.startingSector) && base.startingSector != 0)))
					{
						flag = true;
					}
				}
				if ((otherAgent.startingChunk == base.startingChunk && otherAgent.ownerID == base.owner) || flag)
				{
					otherAgent.movement.RotateToObject(base.gameObject);
					this.Unlock();
					this.OpenDoor(otherAgent);
					return true;
				}
				if (base.prisonObject == 0 && this.gc.levelShape == 0 && this.extraVar != 7 && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
				{
					otherAgent.movement.RotateToObject(base.gameObject);
					this.KnockOnDoor(otherAgent);
				}
			}
			else
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "MindControlInteract", otherAgent.objectNetID);
			}
			return false;
		}
		if (this.gc.serverPlayer)
		{
			otherAgent.movement.RotateToObject(base.gameObject);
		}
		this.OpenDoor(otherAgent);
		return true;
	}

	public void DetonatorOrNo()
	{
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
		}
		if (!this.gc.percentChance(75) && !this.startingChunkReal.quested && this.gc.serverPlayer)
		{
			this.PlaceDetonatorInitial();
		}
	}

	public void LockOrDetonatorOrNo()
	{
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
		}
		if (!this.gc.percentChance(50))
		{
			if (this.gc.percentChance(50) && !this.startingChunkReal.quested)
			{
				if (this.gc.serverPlayer)
				{
					this.Lock();
					if (!this.gc.loadLevel.doorsMakeHard.Contains(this))
					{
						this.gc.loadLevel.doorsMakeHard.Add(this);
						return;
					}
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
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
		}
		if (this.gc.percentChance(75))
		{
			if (this.gc.serverPlayer)
			{
				this.Lock();
				if (!this.gc.loadLevel.doorsMakeHard.Contains(this))
				{
					this.gc.loadLevel.doorsMakeHard.Add(this);
					return;
				}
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
			return;
		}
		this.Lock();
	}

	public void Lock()
	{
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			this.locked = true;
			this.wasLocked = true;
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
				if (base.direction == "N" || base.direction == "S")
				{
					base.SetObjectSprite("DoorHardLocked");
				}
				else if (base.direction == "E" || base.direction == "W")
				{
					base.SetObjectSprite("DoorHardLockedNS");
				}
			}
			else if (base.direction == "N" || base.direction == "S")
			{
				base.SetObjectSprite("DoorLocked");
			}
			else if (base.direction == "E" || base.direction == "W")
			{
				base.SetObjectSprite("DoorLockedNS");
			}
			if (this.doorType == "DoorNoEntry")
			{
				this.doorType = "Normal";
			}
			base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorLocked", "Object"));
			return;
		}
		if (this.interactingAgent != null)
		{
			this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "Lock");
			return;
		}
		this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Lock");
	}

	public void Unlock()
	{
		if (this.gc.serverPlayer || this.gc.clientControlling)
		{
			this.locked = false;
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
				if (base.direction == "N" || base.direction == "S")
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
				else if (base.direction == "E" || base.direction == "W")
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
					base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"), this.gc.nameDB.GetName("DoorHard", "Object"));
				}
				else
				{
					base.ChangeObjectRealName(this.gc.nameDB.GetName(base.objectName, "Object"));
				}
			}
			this.gc.tileInfo.RefreshBlockedFromPathingAgents();
			this.gc.playerAgent.SetCheckUseWithItemsAgain(this);
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "AllowImmediateInteractions");
			if (this.gc.serverPlayer && this.gc.multiplayerMode)
			{
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "UnlockFromHost");
				return;
			}
		}
		else if (!this.destroyingDoor)
		{
			if (this.interactingAgent != null)
			{
				this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "Unlock");
				return;
			}
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Unlock");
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
			this.hasDetonator = false;
			this.placedDetonatorInitial = 0;
			base.damageAccumulates = true;
			this.canExplosiveStimulate = true;
			base.hackable = false;
			base.damageThreshold = 30;
			base.RemoveAttachmentImage();
			this.noInterest = true;
			this.timeCountdownClock = -1;
			base.RemoveAgentInterests();
			if (this.doorType != "DoorNoEntry")
			{
				this.Unlock();
				return;
			}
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

	public bool DoorBlocked(bool npcClosing)
	{
		foreach (Collider2D collider2D in Physics2D.OverlapCircleAll(this.tr.position, 0.32f))
		{
			if (collider2D.CompareTag("AgentSprite"))
			{
				Agent agent = collider2D.GetComponent<AgentColliderBox>().objectSprite.agent;
				if (agent != this.interactingAgent)
				{
					return !npcClosing || agent.dead;
				}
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
		bool flag = false;
		if (myAgent != null && myAgent.oma.mindControlled)
		{
			flag = true;
		}
		if (this.gc.serverPlayer || this.gc.clientControlling || (this.immediateInteractions && (this.interactingAgent == this.gc.playerAgent || flag)))
		{
			if (this.hasDetonator)
			{
				if (myAgent.ownerID != base.owner)
				{
					this.doorDetonatorAgent = myAgent;
				}
				this.DoorDetonatorExplode();
			}
			else if (!this.open && !base.destroyed)
			{
				this.open = true;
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
						bool flag2 = false;
						if (myAgent.oma.mindControlled && myAgent.mindControlAgent != null && myAgent.mindControlAgent.localPlayer)
						{
							flag2 = true;
						}
						if (flag2)
						{
							this.gc.audioHandler.Play(this, "DoorOpen");
						}
						else
						{
							this.gc.audioHandler.Play(this, "DoorOpenAI");
						}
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
				this.lowInteractionPriority = true;
				this.doorCooldown = 0.25f;
				if (this.gc.serverPlayer)
				{
					this.gc.spawnerMain.SpawnNoise(this.tr.position, 0.2f, null, null, myAgent);
				}
				bool flag3 = false;
				if (this.prisonDoor > 0)
				{
					flag3 = true;
				}
				if (myAgent != null && !remote && !this.boughtKeyInChunk)
				{
					this.gc.OwnCheck(myAgent, this.go, "Door", 0);
					if (base.prisonObject > 0 || this.doorType == "DoorNoEntry")
					{
						if (this.interactingAgent != null)
						{
							base.StartCoroutine(this.delayedOwnCheck(this.interactingAgent));
							this.openingOwnCheck = true;
						}
						else if (myAgent != null && myAgent.oma.mindControlled)
						{
							base.StartCoroutine(this.delayedOwnCheck(myAgent));
							this.openingOwnCheck = true;
						}
					}
				}
				if ((this.wasLocked || this.doorType == "DoorNoEntry") && this.outsideDoor)
				{
					this.graphUpdateScene.setTag = 8;
					this.graphUpdateScene.Apply();
				}
				if (base.prisonObject > 0)
				{
					if (!this.prisonWallDown)
					{
						Door.freerAgent = myAgent;
					}
					this.FreeFromPrison("Door");
					if (this.locked && this.extraVar != 10)
					{
						this.Unlock();
					}
				}
				if (this.gc.levelType == "Tutorial" && this.interactingAgent == this.gc.playerAgent && this.wasLocked)
				{
					if (this.interactingAgent.inventory.HasItem("Key") && !this.usedTutorialKey && (this.gc.tutorial.tutorialPart == "UseKeyOnDoor" || this.gc.tutorial.tutorialPart == "LoseHealth" || this.gc.tutorial.tutorialPart == "TranquilizeTarget"))
					{
						base.DestroyKeyItem("Key");
						this.gc.tutorial.UseKeyOnDoor();
						this.usedTutorialKey = true;
					}
				}
				else if (this.wasLocked && !this.locked && ((this.prisonDoor > 0 && flag3) || base.startingChunkRealDescription == "Hotel"))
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
				this.gc.tileInfo.GetTileData(this.tr.position).wallSide = wallSideType.None;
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
							if (myAgent.oma.mindControlled)
							{
								this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoorMindControl", myAgent.objectNetID);
							}
							else
							{
								myAgent.objectMult.ObjectAction(this.objectNetID, "OpenDoor");
							}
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
			return;
		}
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

	public void OpenDoorClient(Agent myAgent)
	{
		if (!base.destroyed)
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
						bool flag = false;
						if (myAgent.oma.mindControlled && myAgent.mindControlAgent != null && myAgent.mindControlAgent.localPlayer)
						{
							flag = true;
						}
						if (flag)
						{
							this.gc.audioHandler.Play(this, "DoorOpen");
						}
						else
						{
							this.gc.audioHandler.Play(this, "DoorOpenAI");
						}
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
		bool flag = false;
		if (myAgent != null && myAgent.oma.mindControlled)
		{
			flag = true;
		}
		if (this.gc.serverPlayer || this.gc.clientControlling || (this.immediateInteractions && (this.interactingAgent == this.gc.playerAgent || flag)))
		{
			if (this.open && !base.destroyed)
			{
				this.open = false;
				if (myAgent != null)
				{
					if (myAgent.isPlayer > 0 && myAgent.localPlayer)
					{
						this.gc.audioHandler.Play(this, "DoorClose");
					}
					else
					{
						bool flag2 = false;
						if (myAgent.oma.mindControlled && myAgent.mindControlAgent != null && myAgent.mindControlAgent.localPlayer)
						{
							flag2 = true;
						}
						if (flag2)
						{
							this.gc.audioHandler.Play(this, "DoorClose");
						}
						else
						{
							this.gc.audioHandler.Play(this, "DoorCloseAI");
						}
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
				this.lowInteractionPriority = false;
				this.doorCooldown = 0.25f;
				if (myAgent != null && myAgent.isPlayer > 0 && this.gc.serverPlayer && !this.outsideDoor)
				{
					this.gc.spawnerMain.SpawnNoise(this.tr.position, 0.2f, null, null, myAgent);
				}
				if (this.locked)
				{
					if (base.prisonObject > 0 && !this.prisonWallDown)
					{
						for (int i = 0; i < this.gc.agentList.Count; i++)
						{
							Agent agent = this.gc.agentList[i];
							TileData tileData = this.gc.tileInfo.GetTileData(agent.tr.position);
							if (tileData.chunkID == base.startingChunk && tileData.prison == base.prisonObject && tileData.prison > 0 && !agent.hasEmployer && agent.isPlayer == 0)
							{
								agent.prisoner = base.prisonObject;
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
				this.gc.tileInfo.GetTileData(this.tr.position).wallSide = wallSideType.Door;
				if (this.gc.multiplayerMode && !this.gc.clientControlling)
				{
					if (!this.gc.serverPlayer)
					{
						if (myAgent != null)
						{
							if (myAgent.oma.mindControlled)
							{
								this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoorMindControl", myAgent.objectNetID);
							}
							else
							{
								myAgent.objectMult.ObjectAction(this.objectNetID, "CloseDoor");
							}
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
				return;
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
		if (!base.destroyed)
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
						bool flag = false;
						if (myAgent.oma.mindControlled && myAgent.mindControlAgent != null && myAgent.mindControlAgent.localPlayer)
						{
							flag = true;
						}
						if (flag)
						{
							this.gc.audioHandler.Play(this, "DoorClose");
						}
						else
						{
							this.gc.audioHandler.Play(this, "DoorCloseAI");
						}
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
				if (keyValuePair.Value.playfieldObject == this.doorHelper)
				{
					flag = true;
				}
			}
			if (base.startingChunkRealDescription == "MusicHall" || base.startingChunkRealDescription == "DanceClub" || base.startingChunkRealDescription == "Bar")
			{
				flag = true;
			}
			if (!flag)
			{
				this.gc.spawnerMain.SpawnNoise(this.doorHelper.tr.position, 2f, this.doorHelper, "DoorHelper", this.interactingAgent);
				return;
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
			if (tileData.chunkID == base.startingChunk && tileData.prison == this.prisonDoor && tileData.prison > 0 && !agent.hasEmployer && agent.isPlayer == 0)
			{
				agent.prisoner = tileData.prison;
			}
		}
		if (this.gc.streamingWorld)
		{
			for (int j = 0; j < this.gc.streamingWorldController.tileArrays.Count; j++)
			{
				StreamingTileArray streamingTileArray = this.gc.streamingWorldController.tileArrays[j];
				if (streamingTileArray.chunkID == base.startingChunk)
				{
					Chunk chunk = streamingTileArray.chunk;
					TileData[,] tileArray = streamingTileArray.tileArray;
					for (int k = 0; k < 16; k++)
					{
						for (int l = 0; l < 16; l++)
						{
							if (tileArray[k, l].prison == base.prisonObject && tileArray[k, l].chunkID == base.startingChunk)
							{
								tileArray[k, l].prisonOpened = false;
							}
						}
					}
				}
			}
		}
		else
		{
			for (int m = 0; m < this.gc.loadLevel.levelSizeAxis * 16; m++)
			{
				for (int n = 0; n < this.gc.loadLevel.levelSizeAxis * 16; n++)
				{
					if (this.gc.tileInfo.tileArray[m, n].prison == base.prisonObject && this.gc.tileInfo.tileArray[m, n].chunkID == base.startingChunk)
					{
						this.gc.tileInfo.tileArray[m, n].prisonOpened = false;
					}
				}
			}
		}
		for (int num = 0; num < this.gc.objectRealList.Count; num++)
		{
			ObjectReal objectReal = this.gc.objectRealList[num];
			if (objectReal.startingChunk == base.startingChunk)
			{
				TileData tileData2 = this.gc.tileInfo.GetTileData(objectReal.tr.position);
				if (tileData2.prison > 0 && objectReal != this)
				{
					objectReal.prisonObject = tileData2.prison;
				}
			}
		}
		foreach (KeyValuePair<int, Item> keyValuePair in this.gc.itemDic)
		{
			Item value = keyValuePair.Value;
			if (value.startingChunk == base.startingChunk)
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
		Debug.Log(string.Concat(new string[]
		{
			"FreeFromPrison: ",
			(this != null) ? this.ToString() : null,
			" - ",
			base.prisonObject.ToString(),
			" - ",
			this.prisonWallDown.ToString(),
			" - ",
			base.startingChunkRealDescription
		}));
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.startingChunk == base.startingChunk)
				{
					agent.agentActive = true;
					if (agent.prisoner == base.prisonObject && agent.prisoner != 0)
					{
						this.FreeAgent(agent, false);
					}
				}
			}
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				ObjectReal objectReal = this.gc.objectRealList[j];
				if (objectReal.startingChunk == base.startingChunk && objectReal.prisonObject == base.prisonObject && objectReal != this)
				{
					objectReal.prisonObject = 0;
				}
			}
			foreach (KeyValuePair<int, Item> keyValuePair in this.gc.itemDic)
			{
				Item value = keyValuePair.Value;
				if (value.startingChunk == base.startingChunk && value.prisonObject == base.prisonObject)
				{
					value.prisonObject = 0;
				}
			}
			if (this.gc.streamingWorld)
			{
				for (int k = 0; k < this.gc.streamingWorldController.tileArrays.Count; k++)
				{
					StreamingTileArray streamingTileArray = this.gc.streamingWorldController.tileArrays[k];
					if (streamingTileArray.chunkID == base.startingChunk)
					{
						Chunk chunk = streamingTileArray.chunk;
						TileData[,] tileArray = streamingTileArray.tileArray;
						for (int l = 0; l < 16; l++)
						{
							for (int m = 0; m < 16; m++)
							{
								if (tileArray[l, m].prison == base.prisonObject && tileArray[l, m].chunkID == base.startingChunk)
								{
									tileArray[l, m].prisonOpened = true;
								}
							}
						}
					}
				}
				return;
			}
			for (int n = 0; n < this.gc.loadLevel.levelSizeAxis * 16; n++)
			{
				for (int num = 0; num < this.gc.loadLevel.levelSizeAxis * 16; num++)
				{
					if (this.gc.tileInfo.tileArray[n, num].prison == base.prisonObject && this.gc.tileInfo.tileArray[n, num].chunkID == base.startingChunk)
					{
						this.gc.tileInfo.tileArray[n, num].prisonOpened = true;
					}
				}
			}
		}
	}

	public void FreeAgentNoOpen(Agent myAgent, Agent rescuer)
	{
		Debug.Log(string.Concat(new string[]
		{
			"FreeAgentNoOpen: ",
			(this != null) ? this.ToString() : null,
			" - ",
			base.prisonObject.ToString(),
			" - ",
			this.prisonWallDown.ToString()
		}));
		if (Door.freerAgent == null && rescuer != null)
		{
			Door.freerAgent = rescuer;
			base.StartCoroutine(this.FreeAgentNoOpen2());
		}
		this.FreeAgent(myAgent, true);
	}

	private IEnumerator FreeAgentNoOpen2()
	{
		yield return new WaitForSeconds(0.3f);
		Door.freerAgent = null;
		yield break;
	}

	public void FreeAgent(Agent myAgent, bool teleporting)
	{
		if (myAgent.ownerID == 0 && !myAgent.ghost)
		{
			myAgent.prisoner = 0;
			if (myAgent.zombified)
			{
				myAgent.startingChunk = 0;
			}
			myAgent.prisonEscape = base.prisonObject;
			myAgent.cantSleep = true;
			myAgent.agentActive = true;
			Debug.Log("Free Prisoner: " + ((myAgent != null) ? myAgent.ToString() : null));
			myAgent.SetDefaultGoal("WanderFar");
			myAgent.SetPreviousDefaultGoal(myAgent.defaultGoal);
			myAgent.canGoBetweenLevels = true;
			if (!teleporting)
			{
				Danger danger = this.gc.spawnerMain.SpawnDanger(this, "Prison", "ChunkSizePlus");
				if (danger != null)
				{
					danger.tr.position = this.startingChunkReal.transform.position;
					danger.curPosition = danger.tr.position;
				}
				if (this.gc.percentChance(25) && myAgent.ownerID == 0 && !myAgent.dead && !myAgent.zombified)
				{
					myAgent.SayDialogue("PrisonEscape", true);
				}
			}
			this.FreeAgentSpecialCases(myAgent, teleporting);
			if (Door.freerAgent != null)
			{
				Door.freerAgent.freedAgents.Add(myAgent);
			}
			if (this.gc.levelFeeling == "HarmAtIntervals")
			{
				myAgent.retreatIndoorsCheck = true;
			}
			Door.freedPrisoners++;
			return;
		}
		myAgent.prisoner = 0;
	}

	public void FreeAgentSpecialCases(Agent myAgent, bool teleporting)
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
			string rel = myAgent.relationships.GetRel(Door.freerAgent);
			if (myAgent.agentName == "Gorilla" || myAgent.agentName == "Gangbanger" || myAgent.agentName == "GangbangerB")
			{
				if ((Door.freerAgent.agentName == myAgent.agentName || (myAgent.agentName == "Gorilla" && Door.freerAgent.bigQuest == "Gorilla")) && Door.freerAgent.isPlayer > 0)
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
				if (agent != null && myAgent.relationships.GetRelCode(agent) != relStatus.Hostile)
				{
					if (Door.playerFreed && !myAgent.dead && myAgent.isPlayer == 0 && !teleporting)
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
						myAgent.SetTraversable("");
						myAgent.killsForEmployer = 0;
					}
				}
			}
			if ((rel == "Neutral" || rel == "Friendly") && !myAgent.dead)
			{
				myAgent.relationships.SetRel(Door.freerAgent, "Loyal");
			}
		}
	}

	public override bool UseItemOnObject(InvItem item, int slotNum, string combineType, string useOnType)
	{
		if (item.invItemName == "Key" && item.specificChunk == base.startingChunk)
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
				if (myItem.specificSector == base.startingSector && base.startingSector != 0)
				{
					return true;
				}
				for (int i = 0; i < myItem.chunks.Count; i++)
				{
					if (myItem.chunks[i] == base.startingChunk)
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
			return;
		}
		this.PlaceDetonatorCountdown(this.interactingAgent);
		base.StopInteraction();
	}

	public override void FinishedOperating()
	{
		if (this.interactingAgent.interactionHelper.interactingFar)
		{
			base.ShowObjectButtons();
			return;
		}
		if (this.operatingItem == null)
		{
			if (this.operatingBarType == "DisarmingDetonator")
			{
				this.AttemptDisarm();
				return;
			}
		}
		else
		{
			string invItemName = this.operatingItem.invItemName;
			if (invItemName != null)
			{
				if (!(invItemName == "Lockpick"))
				{
					if (invItemName == "Crowbar")
					{
						this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 30);
						this.Unlock();
						this.operatingAgent.skillPoints.AddPoints("LockpickPoints");
						this.OpenDoor(this.operatingAgent);
						base.StopInteraction();
						return;
					}
					if (!(invItemName == "DoorDetonator"))
					{
						return;
					}
					this.operatingAgent.inventory.SubtractFromItemCount(this.operatingItem, 1);
					this.PlaceDetonatorCountdown(this.interactingAgent);
					this.PlaceDetonator();
					base.StopInteraction();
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
						return;
					}
				}
			}
		}
	}

	public bool DoorIsInFrontOfAgent(Agent myAgent)
	{
		myAgent.agentHelperTr.localPosition = new Vector3(1.28f, 0f, 0f);
		if (base.direction == "E" || base.direction == "W")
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
		this.placedDetonatorInitial = 1;
		this.locked = true;
		this.wasLocked = true;
		this.noInterest = false;
		base.hackable = true;
		this.graphUpdateScene.setTag = 5;
		this.graphUpdateScene.Apply();
		this.PlaceDetonator();
	}

	public void PlaceDetonator()
	{
		if (this.gc.serverPlayer)
		{
			this.hasDetonator = true;
			base.damageAccumulates = true;
			this.canExplosiveStimulate = true;
			base.damageThreshold = 30;
			this.AddDetonatorAttachmentImage();
			return;
		}
		this.interactingAgent.objectMult.ObjectAction(this.objectNetID, "PlaceDetonator");
	}

	public void AddDetonatorAttachmentImage()
	{
		Vector3 localPosition = this.attachmentImage.transform.localPosition;
		if (base.direction == "N" || base.direction == "S")
		{
			base.AddAttachmentImage("DoorDetonator", new Vector3(localPosition.x, localPosition.y + 0.08f, localPosition.z));
			return;
		}
		base.AddAttachmentImage("DoorDetonatorEW", new Vector3(localPosition.x, localPosition.y - 0.128f, localPosition.z));
	}

	public void PlaceDetonatorCountdown(Agent myAgent)
	{
		if (this.gc.serverPlayer)
		{
			this.doorDetonatorAgent = this.interactingAgent;
			if (this.placedDetonatorInitial == 1)
			{
				this.timer = 1f;
				this.gc.spawnerMain.SpawnStatusText(this, "Canceled", "Failed", "Interface");
			}
			else
			{
				this.timer = 10f;
			}
			this.timeCountdownClock = (int)this.timer;
			base.InvokeRepeating("TimeCountdown", 0.01f, 1f);
			return;
		}
		myAgent.objectMult.ObjectAction(this.objectNetID, "PlaceDetonatorCountdown");
	}

	public int FindDisarmPercentage(bool doingCalculation)
	{
		if (this.interactingAgent.statusEffects.hasTrait("TechExpert"))
		{
			return this.interactingAgent.DetermineLuck(100, "DoorDetonator", doingCalculation);
		}
		if (this.interactingAgent.statusEffects.hasTrait("NoTechSkill"))
		{
			return this.interactingAgent.DetermineLuck(20, "DoorDetonator", doingCalculation);
		}
		return this.interactingAgent.DetermineLuck(50, "DoorDetonator", doingCalculation);
	}

	public override void countdownReachedZero()
	{
		this.DoorDetonatorExplode();
	}

	public void DoorDetonatorExplode()
	{
		if (!this.spawnedExplosion)
		{
			this.spawnedExplosion = true;
			new Vector3(this.tr.position.x, this.tr.position.y + 0.02f, this.tr.position.z);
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
				base.StartCoroutine(this.DoorDetonatorExplode2());
			}
			this.doorDetonatorAgent = null;
			this.hasDetonator = false;
			this.canExplosiveStimulate = false;
			base.RemoveAttachmentImage();
			this.FreeFromPrison("Door");
		}
	}

	private IEnumerator DoorDetonatorExplode2()
	{
		yield return null;
		if (!base.destroyed && !this.destroying)
		{
			this.DestroyMe();
		}
		yield break;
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
				return;
			}
			if (!agent.bouncy && (agent.pathing > 0 || agent.inCombat))
			{
				if ((agent.isPlayer == 0 || agent.outOfControl) && this.doorCooldown <= 0f && !this.open && !this.locked)
				{
					bool flag = true;
					if (this.doorType == "DoorNoEntry" && base.startingChunk != agent.startingChunk && agent.brain.Goals[0].goalName != "DoJob" && agent.brain.Goals[0].goalName != "GetElectionResults" && !this.noEntryCleared && !agent.enraged && !agent.oma.rioter && !agent.zombified)
					{
						flag = false;
						if (this.DoorIsInFrontOfAgent(agent))
						{
							flag = true;
						}
					}
					if (agent.brain.Goals[0].goalCode == goalType.Patrol && !agent.runBackToPosition && !agent.goBackToPosition)
					{
						bool flag2 = false;
						if (agent.hasStartingChunkReal && agent.startingChunkReal.userCreated)
						{
							flag2 = true;
						}
						if (!flag2)
						{
							flag = false;
						}
					}
					if (this.hasDetonator && !agent.answeringDoor && agent.mostRecentGoal != "FleeDanger")
					{
						flag = false;
					}
					if (!flag)
					{
						return;
					}
					this.OpenDoor(agent);
					this.doorCooldown = 0.25f;
					using (Dictionary<int, Noise>.Enumerator enumerator = this.gc.noiseDic.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<int, Noise> keyValuePair = enumerator.Current;
							Noise value = keyValuePair.Value;
							if (value.type == "DoorHelper" && value.tr.position == this.doorHelper.tr.position)
							{
								value.timeLeft = 0f;
							}
						}
						return;
					}
				}
				if ((agent.isPlayer == 0 || agent.outOfControl) && this.doorCooldown <= 0f && !this.open && this.locked)
				{
					bool flag3 = false;
					if (base.owner == agent.ownerID && base.startingChunk == agent.startingChunk && this.prisonWallDown)
					{
						flag3 = true;
					}
					else if (base.owner == agent.ownerID && base.startingChunk == agent.startingChunk && ((agent.prisoner == 0 && base.prisonObject == 0) || (agent.prisoner == 0 && this.graphUpdateScene.setTag == 4) || (base.prisonObject != 0 && base.prisonObject == agent.prisoner && agent.mostRecentGoal == "FleeDanger")))
					{
						flag3 = true;
					}
					if (this.outsideDoor && agent.prisoner == 0 && this.prisonDoor == 0 && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom")
					{
						float num = this.tr.position.x;
						float num2 = this.tr.position.y;
						if (this.tr.position.x < agent.tr.position.x)
						{
							num = agent.tr.position.x + 0.32f;
						}
						else if (this.tr.position.x > agent.tr.position.x)
						{
							num = agent.tr.position.x - 0.32f;
						}
						if (this.tr.position.y < agent.tr.position.y)
						{
							num2 = agent.tr.position.y + 0.32f;
						}
						else if (this.tr.position.y > agent.tr.position.y)
						{
							num2 = agent.tr.position.y - 0.32f;
						}
						if (this.gc.tileInfo.IsIndoors(new Vector3(num, num2, agent.tr.position.z)))
						{
							flag3 = true;
						}
					}
					if (!flag3 && base.prisonObject == 0)
					{
						float num3 = 0.08f;
						if (agent.shrunk)
						{
							num3 = 0.12f;
						}
						else if (agent.diminutive)
						{
							num3 = 0.12f;
						}
						int num4 = Physics2D.OverlapCircleNonAlloc(agent.tr.position, num3, this.hitsAlloc);
						for (int i = 0; i < num4; i++)
						{
							if (this.hitsAlloc[i].CompareTag("DoorHelper"))
							{
								flag3 = true;
							}
						}
					}
					if (this.hasDetonator && !agent.answeringDoor && agent.mostRecentGoal != "FleeDanger")
					{
						flag3 = false;
					}
					if (this.doorType == "DoorAutomatic" || this.doorType == "DoorPanicRoom")
					{
						flag3 = false;
					}
					if (this.gc.levelType == "Tutorial")
					{
						flag3 = false;
					}
					if (flag3)
					{
						this.OpenDoor(agent);
						this.doorCooldown = 0.25f;
						using (Dictionary<int, Noise>.Enumerator enumerator = this.gc.noiseDic.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								KeyValuePair<int, Noise> keyValuePair2 = enumerator.Current;
								Noise value2 = keyValuePair2.Value;
								if (value2.type == "DoorHelper" && value2.tr.position == this.doorHelper.tr.position)
								{
									value2.timeLeft = 0f;
								}
							}
							return;
						}
					}
					if (agent.prisoner == 0 && this.prisonDoor == 0 && this.doorType != "DoorAutomatic" && this.doorType != "DoorPanicRoom" && agent.jobCode != jobType.LockpickDoor)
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
			return;
		}
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		if (!this.destroying)
		{
			this.destroyingDoor = true;
			bool flag = false;
			if (this.prisonDoor > 0)
			{
				flag = true;
			}
			if (this.locked && base.prisonObject > 0)
			{
				if (!this.prisonWallDown)
				{
					Door.freerAgent = this.lastHitByAgent;
				}
				this.FreeFromPrison("Door");
			}
			if (this.hasDetonator)
			{
				this.DoorDetonatorExplode();
			}
			this.Unlock();
			this.gc.tileInfo.ToggleDoorAtPosition(this.tr.position.x, this.tr.position.y, true, true);
			this.gc.tileInfo.GetTileData(this.tr.position).wallSide = wallSideType.None;
			if (this.wasLocked && !this.locked && (flag || base.startingChunkRealDescription == "Hotel"))
			{
				base.DestroyKeyItem("Key");
			}
			if (this.doorHelper != null)
			{
				this.gc.playfieldObjectDic.Remove(this.doorHelper.UID);
				this.gc.objectRealList.Remove(this.doorHelper);
				this.gc.objectRealListActive.Remove(this.doorHelper);
				this.gc.objectRealListAnimator.Remove(this.doorHelper);
				this.gc.objectRealListUpdate.Remove(this.doorHelper);
				this.doorHelper.gameObject.SetActive(false);
			}
			if (this.doorHelper2 != null)
			{
				this.gc.playfieldObjectDic.Remove(this.doorHelper2.UID);
				this.gc.objectRealList.Remove(this.doorHelper2);
				this.gc.objectRealListActive.Remove(this.doorHelper2);
				this.gc.objectRealListAnimator.Remove(this.doorHelper2);
				this.gc.objectRealListUpdate.Remove(this.doorHelper2);
				this.gc.objectRealListLateUpdate.Remove(this.doorHelper2);
				this.doorHelper2.gameObject.SetActive(false);
			}
			if (this.lightObstacle != null)
			{
				this.lightObstacle.gameObject.SetActive(false);
			}
			base.DestroyMe(damagerObject);
			if (this.gc.levelType == "Tutorial")
			{
				this.gc.tutorial.DestroyedDoor();
			}
		}
	}

	private IEnumerator FreePrisonerPointsIfNotDead(Agent myAgent, List<Agent> myFreedAgents)
	{
		yield return new WaitForSeconds(0.2f);
		int num = 0;
		for (int i = 0; i < myFreedAgents.Count; i++)
		{
			if (!myFreedAgents[i].dead || myFreedAgents[i].teleporting)
			{
				num++;
			}
			if (myFreedAgents[i].agentName == "Gorilla" && this.gc.serverPlayer && (!myFreedAgents[i].dead || myFreedAgents[i].teleporting))
			{
				this.gc.unlocks.DoUnlock("Gorilla", "Agent");
				if (this.gc.multiplayerMode)
				{
					this.gc.playerAgent.objectMult.CallRpcUnlockAll("Gorilla", "Agent");
				}
			}
		}
		if (num > 0)
		{
			myAgent.skillPoints.AddPoints("FreedPrisoner", num);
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
}
