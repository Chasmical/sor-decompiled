using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class InvDatabase : MonoBehaviour
{
	private GameController gc;

	public Agent agent;

	public Transform tr;

	public GameObject go;

	public ObjectReal objectReal;

	public GameObject itemPrefab;

	public RandomSelection rnd;

	public BuffDisplay buffDisplay;

	public List<InvItem> InvItemList = new List<InvItem>();

	public List<InvItem> failsafeItemList = new List<InvItem>();

	public List<InvItem> sortedItemList = new List<InvItem>();

	public List<InvItem> sortedUseItemList = new List<InvItem>();

	public List<InvItem> newUsableItemList = new List<InvItem>();

	public List<InvItem> weaponList = new List<InvItem>();

	public List<WeaponSelectImage> weaponSelectImageList = new List<WeaponSelectImage>();

	public GameObject weaponSelectionGO;

	public bool invItemListCreated;

	public bool usableItemListCreated;

	public int playerInvSlots;

	public int toolbarSlots;

	public int npcInvSlots;

	public int chestInvSlots;

	public InvItem equippedWeapon;

	public InvItem equippedSpecialAbility;

	public InvItem equippedArmor;

	public InvItem equippedArmorHead;

	public InvItem defaultArmorHead;

	public InvItem tempSlot;

	public string startingHeadPiece;

	public bool addingStartingHeadPiece;

	public bool addingStartingArmor;

	public InvItem money;

	public InvItem moneyEmpty;

	public InvItem fist;

	public InvItem mechWeapon;

	public InvInterface invInterface;

	public InvItem lastEquippedWeapon;

	public string lastEquippedWeaponType;

	public bool justPlayedPickup;

	public bool createdInventory;

	public int createdInventoryInitial;

	public Text weaponSelectText;

	public bool hasPropertyDeed;

	public bool isSpecialInventory;

	public bool filledSpecialInv;

	public bool dontPlayPickupSound;

	public bool dontPlayPickupSound2;

	public bool justEquippedSlaveHelmet;

	public bool filledChestStreaming;

	private Coroutine rechargeItemInverseCoroutine;

	public bool cycledWeapon;

	public bool updatingWeaponList;

	public void RevertAllVars()
	{
		if (!this.gc.streamingWorld)
		{
			this.InvItemList.Clear();
			this.failsafeItemList.Clear();
			this.sortedItemList.Clear();
			this.sortedUseItemList.Clear();
			this.newUsableItemList.Clear();
			this.weaponList.Clear();
		}
		this.invItemListCreated = false;
		this.usableItemListCreated = false;
		this.playerInvSlots = 20;
		this.toolbarSlots = 5;
		this.npcInvSlots = 5;
		this.chestInvSlots = 3;
		this.equippedSpecialAbility = null;
		this.equippedArmor = null;
		this.equippedArmorHead = null;
		this.defaultArmorHead = null;
		this.startingHeadPiece = "";
		this.addingStartingHeadPiece = false;
		this.addingStartingArmor = false;
		this.invInterface = null;
		if (this.agent != null)
		{
			this.equippedWeapon = this.fist;
			this.lastEquippedWeapon = this.fist;
			this.lastEquippedWeaponType = this.fist.itemType;
		}
		else
		{
			this.equippedWeapon = null;
			this.lastEquippedWeapon = null;
			this.lastEquippedWeaponType = "";
		}
		this.justPlayedPickup = false;
		this.createdInventory = false;
		this.hasPropertyDeed = false;
		this.filledSpecialInv = false;
		this.dontPlayPickupSound = false;
		this.dontPlayPickupSound2 = false;
		this.updatingWeaponList = false;
		this.justEquippedSlaveHelmet = false;
		this.filledChestStreaming = false;
	}

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.rnd = this.gc.rnd;
		if (base.CompareTag("Agent"))
		{
			this.agent = base.GetComponent<Agent>();
		}
		else if (base.CompareTag("ObjectReal"))
		{
			this.objectReal = base.GetComponent<ObjectReal>();
		}
		this.equippedWeapon = null;
		this.equippedSpecialAbility = null;
		this.equippedArmor = null;
		this.equippedArmorHead = null;
		this.defaultArmorHead = null;
		this.startingHeadPiece = "";
		this.fist = new InvItem();
		this.fist.invItemName = "Fist";
		this.fist.SetupDetails(false);
		this.fist.invItemCount = 1;
		this.equippedWeapon = this.fist;
		this.lastEquippedWeapon = this.fist;
		this.lastEquippedWeaponType = this.fist.itemType;
		if (this.agent != null)
		{
			if (this.gc.serverPlayer)
			{
				this.agent.oma.NetworkequippedWeapon = "Fist";
			}
			if (this.gc.serverPlayer)
			{
				this.agent.oma.equippedArmor = 0;
			}
			if (this.gc.serverPlayer)
			{
				this.agent.oma.equippedArmorHead = 0;
			}
		}
		this.weaponList.Add(this.fist);
		this.moneyEmpty = new InvItem();
		this.money.invItemName = "Money";
		this.money.SetupDetails(false);
		this.tempSlot = new InvItem();
		this.playerInvSlots = 20;
		this.toolbarSlots = 5;
		this.npcInvSlots = 5;
		this.chestInvSlots = 3;
	}

	public void RecycleAwake()
	{
		this.Awake();
	}

	private void Start()
	{
		if (base.CompareTag("Agent") && this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			try
			{
				if (this.agent.isPlayer == 1)
				{
					this.weaponSelectionGO = this.gc.weaponSelectionGO;
				}
				else if (this.agent.isPlayer == 2)
				{
					this.weaponSelectionGO = this.gc.weaponSelectionGO2;
				}
				else if (this.agent.isPlayer == 3)
				{
					this.weaponSelectionGO = this.gc.weaponSelectionGO3;
				}
				else if (this.agent.isPlayer == 4)
				{
					this.weaponSelectionGO = this.gc.weaponSelectionGO4;
				}
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.agent.isPlayer == 1)
					{
						this.weaponSelectionGO.transform.SetParent(this.gc.worldSpaceGUIP1Tr.transform.Find("Scaler").transform);
						this.weaponSelectionGO.gameObject.layer = this.gc.worldSpaceGUIP1Tr.gameObject.layer;
					}
					else if (this.agent.isPlayer == 2)
					{
						this.weaponSelectionGO.transform.SetParent(this.gc.worldSpaceGUIP2Tr.transform.Find("Scaler").transform);
						this.weaponSelectionGO.gameObject.layer = this.gc.worldSpaceGUIP2Tr.gameObject.layer;
					}
					else if (this.gc.fourPlayerMode)
					{
						if (this.agent.isPlayer == 3)
						{
							this.weaponSelectionGO.transform.SetParent(this.gc.worldSpaceGUIP3Tr.transform.Find("Scaler").transform);
							this.weaponSelectionGO.gameObject.layer = this.gc.worldSpaceGUIP3Tr.gameObject.layer;
						}
						else if (this.agent.isPlayer == 4)
						{
							this.weaponSelectionGO.transform.SetParent(this.gc.worldSpaceGUIP4Tr.transform.Find("Scaler").transform);
							this.weaponSelectionGO.gameObject.layer = this.gc.worldSpaceGUIP4Tr.gameObject.layer;
						}
					}
				}
			}
			catch
			{
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (this.agent.isPlayer == 1)
					{
						this.weaponSelectionGO = this.gc.weaponSelectionGO;
					}
					else if (this.agent.isPlayer == 2)
					{
						this.weaponSelectionGO = this.gc.weaponSelectionGO2;
					}
					else if (this.agent.isPlayer == 3)
					{
						this.weaponSelectionGO = this.gc.weaponSelectionGO3;
					}
					else if (this.agent.isPlayer == 4)
					{
						this.weaponSelectionGO = this.gc.weaponSelectionGO4;
					}
					if (this.agent.isPlayer == 1)
					{
						this.weaponSelectionGO = this.gc.worldSpaceGUIP1Tr.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
					}
					else if (this.agent.isPlayer == 2)
					{
						this.weaponSelectionGO = this.gc.worldSpaceGUIP2Tr.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
					}
					else if (this.gc.fourPlayerMode)
					{
						if (this.agent.isPlayer == 3)
						{
							this.weaponSelectionGO = this.gc.worldSpaceGUIP3Tr.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
						}
						else if (this.agent.isPlayer == 4)
						{
							this.weaponSelectionGO = this.gc.worldSpaceGUIP4Tr.transform.Find("Scaler").transform.Find("WeaponSelection").gameObject;
						}
					}
				}
			}
			foreach (object obj in this.weaponSelectionGO.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name != "WeaponSelectBox")
				{
					this.weaponSelectImageList.Add(transform.GetComponent<WeaponSelectImage>());
					transform.GetComponent<WeaponSelectImage>().agent = this.agent;
				}
				else
				{
					this.weaponSelectText = transform.transform.Find("Text").GetComponent<Text>();
				}
			}
		}
		if (base.CompareTag("SpecialInvDatabase"))
		{
			this.agent = this.tr.parent.GetComponent<Agent>();
			this.objectReal = this.tr.parent.GetComponent<ObjectReal>();
			this.isSpecialInventory = true;
		}
		if (!this.createdInventory)
		{
			this.CreateInventory();
		}
		if (!this.gc.multiplayerMode)
		{
			this.AddAgentTestItems();
		}
		if (base.CompareTag("ObjectReal"))
		{
			this.objectReal.objectName == "TrashCan";
		}
		if (base.CompareTag("SpecialInvDatabase") && this.agent != null)
		{
			this.FillSpecialInv();
		}
		if (this.agent != null && !base.CompareTag("SpecialInvDatabase"))
		{
			base.StartCoroutine(this.RetrieveInventory());
			this.SetBuffDisplayRef();
		}
	}

	public void RecycleStart()
	{
		this.Start();
	}

	public void RecycleStartAgent()
	{
		base.StartCoroutine(this.RetrieveInventory());
	}

	public IEnumerator RetrieveInventory()
	{
		if (!this.gc.serverPlayer && this.agent.playerColor == 1)
		{
			while (this.agent.playerColor == 1 && (!this.gc.loadLevel.creatingMultPlayerAgent || !this.gc.loadLevel.passedFirstLevelClient))
			{
				yield return null;
			}
		}
		if (this.gc.multiplayerMode && this.agent.playerColor != 0 && (this.gc.sessionData.gotData || (this.gc.clientRestoringCharacter && this.agent == this.gc.playerAgent)) && this.gc.sessionData.filled[this.agent.playerColor])
		{
			this.gc.sessionData.RetrieveInventory(this.agent.playerColor, this.agent);
		}
		else if (this.agent.isPlayer > 0 && this.gc.sessionData.gotData && this.agent.localPlayer && (!this.gc.fourPlayerMode || this.gc.sessionData.fourPlayerActive[this.agent.isPlayer - 1]))
		{
			this.gc.sessionData.RetrieveInventory(this.agent.isPlayer, null);
		}
		else if (this.agent.npcFromPreviousLevel > 0)
		{
			this.gc.sessionData.RetrieveInventory(this.agent.npcFromPreviousLevel, this.agent);
		}
		yield break;
	}

	public void SetBuffDisplayRef()
	{
		if (this.agent == this.gc.playerAgent)
		{
			this.buffDisplay = this.gc.nonClickableGUI.GetComponentInChildren<BuffDisplay>();
			return;
		}
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && this.agent == this.gc.playerAgent2)
		{
			this.buffDisplay = this.gc.nonClickableGUI2.GetComponentInChildren<BuffDisplay>();
			return;
		}
		if (this.gc.fourPlayerMode && this.agent == this.gc.playerAgent3)
		{
			this.buffDisplay = this.gc.nonClickableGUI3.GetComponentInChildren<BuffDisplay>();
			return;
		}
		if (this.gc.fourPlayerMode && this.agent == this.gc.playerAgent4)
		{
			this.buffDisplay = this.gc.nonClickableGUI4.GetComponentInChildren<BuffDisplay>();
		}
	}

	public void AddAgentTestItems()
	{
		if (base.CompareTag("Agent") && this.gc.debugMode)
		{
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.AddItem("Sword", 100);
				this.AddItem("Silencer", 1);
				this.AddItem("Hypnotizer", 3);
				this.AddItem("FreezeRay", 100);
				this.AddItem("GhostBlaster", 1000);
				this.AddItem("Flamethrower", 1000);
				this.AddItem("BananaPeel", 10);
				this.AddItem("MolotovCocktail", 10);
				this.AddItem("FirstAidKit", 10);
				this.AddItem("Rock", 10);
				this.AddItem("MachineGun", 100);
				this.AddItem("Shotgun", 100);
				this.AddItem("RocketLauncher", 100);
				this.AddItem("ResurrectionShampoo", 100);
				this.AddItem("Money", 1500);
				this.AddItem("ShrinkRay", 10);
				this.AddItem("Sledgehammer", 1000);
				this.AddItem("FriendPhone", 1000);
				if (!this.HasItem("ItemTeleporter"))
				{
					this.AddItem("ItemTeleporter", 1);
				}
			}
			int isPlayer = this.agent.isPlayer;
			return;
		}
		if (base.CompareTag("Agent") && (this.gc.debugControls || this.gc.wasLevelEditingChunk || this.gc.wasLevelEditingLevel || this.gc.wasLevelEditingCampaign) && this.agent.isPlayer > 0 && this.agent.localPlayer && !this.HasItem("ItemTeleporter"))
		{
			this.AddItem("ItemTeleporter", 1);
		}
	}

	public void CreateInventory()
	{
		if (!this.createdInventory)
		{
			this.createdInventory = true;
			if (base.CompareTag("Agent"))
			{
				if (this.gc.serverPlayer && this.agent.playerColor != 0 && this.agent != this.gc.playerAgent)
				{
					this.playerInvSlots = 200;
				}
				if (this.agent.isPlayer > 0 || this.agent.name == "DummyAgent")
				{
					if (this.createdInventoryInitial == 1)
					{
						for (int i = 0; i < this.InvItemList.Count; i++)
						{
							this.InvItemList[i].RevertInvItem();
						}
					}
					else
					{
						if (this.gc.streamingWorld)
						{
							this.InvItemList.Clear();
						}
						for (int j = 0; j < this.playerInvSlots + this.toolbarSlots; j++)
						{
							this.InvItemList.Add(new InvItem());
						}
						if (this.gc.streamingWorld)
						{
							this.createdInventoryInitial = 1;
						}
					}
				}
				else
				{
					if (this.createdInventoryInitial == 2)
					{
						for (int k = 0; k < this.InvItemList.Count; k++)
						{
							this.InvItemList[k].RevertInvItem();
						}
					}
					else
					{
						if (this.gc.streamingWorld)
						{
							this.InvItemList.Clear();
						}
						for (int l = 0; l < this.npcInvSlots; l++)
						{
							this.InvItemList.Add(new InvItem());
						}
					}
					if (this.gc.streamingWorld)
					{
						this.createdInventoryInitial = 2;
					}
				}
				if (this.createdInventoryInitial == 1 || this.createdInventoryInitial == 2)
				{
					for (int m = 0; m < this.sortedItemList.Count; m++)
					{
						this.sortedItemList[m].RevertInvItem();
					}
					for (int n = 0; n < this.sortedUseItemList.Count; n++)
					{
						this.sortedUseItemList[n].RevertInvItem();
					}
					return;
				}
				if (this.gc.streamingWorld)
				{
					this.sortedItemList.Clear();
					this.sortedUseItemList.Clear();
				}
				for (int num = 0; num < this.playerInvSlots + this.toolbarSlots; num++)
				{
					this.sortedItemList.Add(new InvItem());
				}
				for (int num2 = 0; num2 < this.playerInvSlots + this.toolbarSlots; num2++)
				{
					this.sortedUseItemList.Add(new InvItem());
				}
				return;
			}
			else if (base.CompareTag("ObjectReal"))
			{
				if (this.createdInventoryInitial == 3)
				{
					for (int num3 = 0; num3 < this.InvItemList.Count; num3++)
					{
						this.InvItemList[num3].RevertInvItem();
					}
				}
				else
				{
					if (this.gc.streamingWorld)
					{
						this.InvItemList.Clear();
					}
					for (int num4 = 0; num4 < this.chestInvSlots; num4++)
					{
						this.InvItemList.Add(new InvItem());
					}
				}
				if (this.gc.streamingWorld)
				{
					this.createdInventoryInitial = 3;
					return;
				}
			}
			else if (base.CompareTag("SpecialInvDatabase"))
			{
				if (this.createdInventoryInitial == 4)
				{
					for (int num5 = 0; num5 < this.InvItemList.Count; num5++)
					{
						this.InvItemList[num5].RevertInvItem();
					}
				}
				else
				{
					if (this.gc.streamingWorld)
					{
						this.InvItemList.Clear();
					}
					for (int num6 = 0; num6 < this.npcInvSlots; num6++)
					{
						this.InvItemList.Add(new InvItem());
					}
				}
				if (this.gc.streamingWorld)
				{
					this.createdInventoryInitial = 4;
				}
			}
		}
	}

	public void ClearInventory(bool reallyEverything)
	{
		if (base.CompareTag("Agent"))
		{
			if (this.agent.isPlayer > 0 || this.agent.name == "DummyAgent")
			{
				for (int i = 0; i < this.playerInvSlots + this.toolbarSlots; i++)
				{
					try
					{
						if (!this.InvItemList[i].CantDrop(this.agent) || reallyEverything)
						{
							if (this.gc.streamingWorld)
							{
								this.InvItemList[i].RevertInvItem();
							}
							else
							{
								this.InvItemList[i] = new InvItem();
							}
							this.UpdateWeaponList();
						}
					}
					catch
					{
					}
				}
				return;
			}
			for (int j = 0; j < this.npcInvSlots; j++)
			{
				try
				{
					if (this.gc.streamingWorld)
					{
						this.InvItemList[j].RevertInvItem();
					}
					else
					{
						this.InvItemList[j] = new InvItem();
					}
				}
				catch
				{
				}
			}
			return;
		}
		else
		{
			if (base.CompareTag("ObjectReal"))
			{
				for (int k = 0; k < this.chestInvSlots; k++)
				{
					if (this.gc.streamingWorld)
					{
						this.InvItemList[k].RevertInvItem();
					}
					else
					{
						this.InvItemList[k] = new InvItem();
					}
				}
				return;
			}
			if (base.CompareTag("SpecialInvDatabase"))
			{
				for (int l = 0; l < this.npcInvSlots; l++)
				{
					if (this.gc.streamingWorld)
					{
						this.InvItemList[l].RevertInvItem();
					}
					else
					{
						this.InvItemList[l] = new InvItem();
					}
				}
			}
			return;
		}
	}

	public void FillAgent()
	{
		if (this.filledChestStreaming)
		{
			return;
		}
		if (this.gc.levelType == "HomeBase")
		{
			return;
		}
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.agent.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.agent.agentID);
		}
		int num = 0;
		if (this.agent.ownerID > 0 && this.agent.prisoner == 0 && (!this.gc.loadComplete || (this.gc.streamingWorld && !this.gc.streamingWorldController.StreamingLoaded(this.agent.startingChunk, this.agent.startingChunkReal))))
		{
			bool flag = false;
			bool flag2 = false;
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				ObjectReal objectReal = this.gc.objectRealList[i];
				if ((this.gc.levelShape == 0 && (objectReal.owner == this.agent.ownerID || (this.agent.agentName == "Clerk" && this.agent.startingChunkRealDescription == "Hotel") || this.agent.ownerID == 99) && objectReal.startingChunk == this.agent.startingChunk) || (this.gc.levelShape == 2 && objectReal.startingSector == this.agent.startingSector))
				{
					if (this.gc.levelShape == 0 && objectReal.objectName == "Door" && (objectReal.prisonObject > 0 || (this.agent.agentName == "Clerk" && this.agent.startingChunkRealDescription == "Hotel")))
					{
						Door door = (Door)objectReal;
						if (!door.hasDetonator && door.extraVar != 10)
						{
							if (flag)
							{
								door.distributedKey = this.agent;
							}
							else if (door.distributedKey == null && door.locked)
							{
								bool flag3 = true;
								if (this.agent.agentName == "Guard" || this.agent.agentName == "Guard2" || this.agent.agentName == "Bouncer")
								{
									for (int j = 0; j < this.gc.agentList.Count; j++)
									{
										Agent agent = this.gc.agentList[j];
										if (agent != this.agent && agent.ownerID == this.agent.ownerID && agent.startingChunk == this.agent.startingChunk && agent.agentName != "Guard" && agent.agentName != "Guard2" && agent.agentName != "Bouncer" && agent.prisoner == 0 && !agent.objectAgent && (agent.prisoner == 0 || agent.prisoner != door.prisonObject))
										{
											flag3 = false;
										}
									}
								}
								if (flag3)
								{
									InvItem invItem = this.AddItem("Key", 1);
									invItem.specificChunk = door.startingChunk;
									invItem.specificSector = door.startingSector;
									invItem.chunks.Add(door.startingChunk);
									invItem.sectors.Add(door.startingChunk);
									string text = door.startingChunkRealDescription;
									if (text == "Generic")
									{
										text = "GuardPost";
									}
									invItem.contents.Add(text);
									door.distributedKey = this.agent;
									num++;
									flag = true;
									this.agent.oma.hasKey = true;
								}
							}
						}
					}
					else if (this.gc.levelShape == 2 && objectReal.objectName == "Door" && objectReal.prisonObject == 0)
					{
						Door door2 = (Door)objectReal;
						if (flag)
						{
							door2.distributedKey = this.agent;
						}
						else if (door2.distributedKey == null && door2.locked)
						{
							bool flag4 = false;
							if (this.agent.chunkFunctionType == "Key")
							{
								flag4 = true;
							}
							if (this.agent.agentName == "Guard" || this.agent.agentName == "Guard2" || this.agent.agentName == "Bouncer")
							{
								for (int k = 0; k < this.gc.agentList.Count; k++)
								{
									Agent agent2 = this.gc.agentList[k];
									if (agent2 != this.agent && agent2.ownerID == this.agent.ownerID && agent2.startingSector == this.agent.startingSector && agent2.chunkFunctionType == "Key" && agent2.agentName != "Guard" && agent2.agentName != "Guard2" && agent2.agentName != "Bouncer" && !agent2.objectAgent && (agent2.prisoner == 0 || agent2.prisoner != door2.prisonObject))
									{
										flag4 = false;
									}
								}
							}
							if (flag4)
							{
								InvItem invItem2 = this.AddItem("Key", 1);
								invItem2.specificChunk = door2.startingChunk;
								invItem2.specificSector = door2.startingSector;
								invItem2.chunks.Add(door2.startingChunk);
								invItem2.sectors.Add(door2.startingChunk);
								string text2 = door2.startingChunkRealDescription;
								if (text2 == "Generic")
								{
									text2 = "GuardPost";
								}
								invItem2.contents.Add(text2);
								door2.distributedKey = this.agent;
								num++;
								flag = true;
								this.agent.oma.hasKey = true;
							}
						}
					}
					else if (objectReal.objectName == "Safe")
					{
						Safe safe = (Safe)objectReal;
						if (flag2)
						{
							safe.distributedKey = this.agent;
						}
						else if (safe.distributedKey == null)
						{
							bool flag5 = true;
							if (this.agent.agentName == "Guard" || this.agent.agentName == "Guard2" || this.agent.agentName == "Bouncer")
							{
								for (int l = 0; l < this.gc.agentList.Count; l++)
								{
									Agent agent3 = this.gc.agentList[l];
									if (agent3 != this.agent && agent3.ownerID == this.agent.ownerID && agent3.startingChunk == this.agent.startingChunk && agent3.agentName != "Guard" && agent3.agentName != "Guard2" && agent3.agentName != "Bouncer" && agent3.prisoner == 0 && !agent3.objectAgent && (agent3.prisoner == 0 || agent3.prisoner != safe.prisonObject))
									{
										flag5 = false;
									}
								}
							}
							if (flag5)
							{
								InvItem invItem3 = this.AddItem("SafeCombination", 1);
								invItem3.specificChunk = safe.startingChunk;
								invItem3.specificSector = safe.startingSector;
								invItem3.chunks.Add(safe.startingChunk);
								invItem3.sectors.Add(safe.startingChunk);
								invItem3.contents.Add(safe.startingChunkRealDescription);
								safe.distributedKey = this.agent;
								num++;
								flag2 = true;
								this.agent.oma.hasSafeCombination = true;
							}
						}
					}
				}
			}
			if (flag2 || flag)
			{
				this.agent.wontFlee = true;
			}
		}
		if (this.agent.agentName == "Clerk" && this.agent.startingChunkRealDescription == "MayorOffice")
		{
			this.AddItem("MayorBadge", 1);
			this.agent.oma.hasMayorBadge = true;
			num++;
		}
		int num2 = 1;
		int num3;
		if (this.agent.lowerItemChance)
		{
			num3 = int.Parse(this.rnd.RandomSelect("AgentSecondItemChanceLower", "Others"));
		}
		else
		{
			num3 = int.Parse(this.rnd.RandomSelect("AgentSecondItemChance", "Others"));
			num2 = int.Parse(this.rnd.RandomSelect("AgentThirdItemChance", "Others"));
		}
		if ((this.agent.extraVarString == "" || this.agent.extraVarString == null || this.agent.extraVarString == "Randomized") && (this.agent.extraVarString2 == "" || this.agent.extraVarString2 == null || this.agent.extraVarString2 == "Randomized") && (this.agent.extraVarString3 == "" || this.agent.extraVarString3 == null || this.agent.extraVarString3 == "Randomized"))
		{
			this.AddRandWeapon();
			num++;
			if ((num3 == 0 && num < 3) || this.agent.agentName == "Ghost" || this.agent.agentName == "Robot")
			{
				this.AddRandItem("1");
				num++;
				if ((num2 == 0 && num < 3) || this.agent.agentName == "Robot")
				{
					this.AddRandItem("2");
					num++;
				}
				if (this.agent.agentName == "Robot")
				{
					this.AddRandItem("3");
					num++;
				}
			}
			int num4 = this.FindMoneyAmt(false);
			if ((num4 != 0 && num < 3 && this.agent.agentName != "Robot") || this.agent.agentName == "Ghost")
			{
				this.AddItem("Money", num4);
			}
			if (this.startingHeadPiece != "")
			{
				this.AddStartingHeadPiece(this.startingHeadPiece);
				return;
			}
		}
		else
		{
			if (this.agent.extraVarString != "" && this.agent.extraVarString != null && this.agent.extraVarString != "Randomized" && this.agent.extraVarString != "None")
			{
				string text3 = this.SwapWeaponTypes(this.agent.extraVarString);
				this.AddItemReal(text3);
			}
			if (this.agent.extraVarString2 != "" && this.agent.extraVarString2 != null && this.agent.extraVarString2 != "Randomized" && this.agent.extraVarString2 != "None")
			{
				string text4 = this.SwapWeaponTypes(this.agent.extraVarString2);
				this.AddItemReal(text4);
			}
			if (this.agent.extraVarString3 != "" && this.agent.extraVarString3 != null && this.agent.extraVarString3 != "Randomized" && this.agent.extraVarString3 != "None")
			{
				string text5 = this.SwapWeaponTypes(this.agent.extraVarString3);
				this.AddItemReal(text5);
			}
		}
	}

	public void FillChest()
	{
		this.FillChest(false);
	}

	public void FillChest(bool afterQuestAssigned)
	{
		if (this.filledChestStreaming)
		{
			return;
		}
		ObjectReal component = base.GetComponent<ObjectReal>();
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + component.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + component.objectRealID);
		}
		if (!this.gc.serverPlayer)
		{
			bool flag = false;
			if (component.ora.chestItem1 != "" && component.ora.chestItem1 != null)
			{
				this.AddItem(component.ora.chestItem1, 1);
				flag = true;
			}
			if (component.ora.chestItem2 != "" && component.ora.chestItem2 != null)
			{
				this.AddItem(component.ora.chestItem2, 1);
				flag = true;
			}
			if (component.ora.chestItem3 != "" && component.ora.chestItem3 != null)
			{
				this.AddItem(component.ora.chestItem3, 1);
				flag = true;
			}
			if (!flag && this.objectReal.chestReal)
			{
				this.objectReal.MakeChestNonInteractable();
			}
			return;
		}
		int num = int.Parse(this.rnd.RandomSelect("ObjectSecondItemChance", "Others"));
		int num2 = int.Parse(this.rnd.RandomSelect("ObjectThirdItemChance", "Others"));
		bool flag2 = false;
		InvItem invItem = null;
		InvItem invItem2 = null;
		InvItem invItem3 = null;
		if (component.objectName == "Crate" && component.GetComponent<Crate>().supplyCrate != "")
		{
			component.GetComponent<Crate>().AddSupplies();
			return;
		}
		if (component.startingChunkRealDescription == "MayorOffice" && (component.objectName == "Safe" || component.objectName == "ChestBasic"))
		{
			InvItem invItem4 = new InvItem();
			invItem4.invItemName = "MayorEvidence";
			invItem4.SetupDetails(false);
			this.AddItem(invItem4);
			return;
		}
		if (this.gc.levelType == "Tutorial")
		{
			if (component.objectName == "ChestBasic")
			{
				InvItem invItem5 = new InvItem();
				invItem5.invItemName = "Lockpick";
				invItem5.invItemCount = 1;
				invItem5.SetupDetails(false);
				this.AddItem(invItem5);
				return;
			}
		}
		else
		{
			bool flag3 = false;
			if (component.startingChunkReal != null && component.chestType == "Treasure" && (component.startingChunkRealDescription == "Bank" || component.startingChunkRealDescription == "Casino"))
			{
				flag3 = true;
			}
			if ((component.extraVarString == "" || component.extraVarString == null) && (component.extraVarString2 == "" || component.extraVarString2 == null) && (component.extraVarString3 == "" || component.extraVarString3 == null))
			{
				if (!afterQuestAssigned && !flag3)
				{
					invItem = this.AddRandItem("1");
					if (component.owner > 0 && invItem != null)
					{
						invItem.stealable = true;
					}
					if (num == 0 && invItem != null)
					{
						invItem2 = this.AddRandItem("2");
						if (component.owner > 0 && invItem2 != null)
						{
							invItem2.stealable = true;
						}
						if (num2 == 0 && invItem2 != null)
						{
							invItem3 = this.AddRandItem("3");
							if (component.owner > 0 && invItem3 != null)
							{
								invItem3.stealable = true;
							}
							flag2 = true;
						}
					}
				}
			}
			else
			{
				if (component.extraVarString != "" && component.extraVarString != null)
				{
					string text = this.SwapWeaponTypes(component.extraVarString);
					invItem = this.AddItemReal(text);
					if (component.owner > 0)
					{
						invItem.stealable = true;
					}
				}
				if (component.extraVarString2 != "" && component.extraVarString2 != null)
				{
					string text2 = this.SwapWeaponTypes(component.extraVarString2);
					invItem2 = this.AddItemReal(text2);
					if (component.owner > 0)
					{
						invItem2.stealable = true;
					}
				}
				if (component.extraVarString3 != "" && component.extraVarString3 != null)
				{
					string text3 = this.SwapWeaponTypes(component.extraVarString3);
					invItem3 = this.AddItemReal(text3);
					if (component.owner > 0)
					{
						invItem3.stealable = true;
					}
					flag2 = true;
				}
			}
			int num3 = global::UnityEngine.Random.Range(2, 999999);
			if (component.chestType == "Treasure")
			{
				if (invItem != null)
				{
					invItem.treasureVal = num3;
				}
				if (invItem2 != null)
				{
					invItem2.treasureVal = num3;
				}
				if (invItem3 != null)
				{
					invItem3.treasureVal = num3;
				}
			}
			if (invItem != null)
			{
				invItem.startingChunk = component.startingChunk;
				invItem.ownerID = component.owner;
			}
			if (invItem2 != null)
			{
				invItem2.startingChunk = component.startingChunk;
				invItem2.ownerID = component.owner;
			}
			if (invItem3 != null)
			{
				invItem3.startingChunk = component.startingChunk;
				invItem3.ownerID = component.owner;
			}
			bool flag4 = true;
			if (!(component.objectName == "Lamp") && component.objectName == "Gravestone" && this.gc.percentChance(75))
			{
				flag4 = false;
			}
			if (invItem == null && invItem2 == null && invItem3 == null && flag4 && !flag2)
			{
				int num4 = this.FindMoneyAmt(afterQuestAssigned);
				if (num4 != 0)
				{
					InvItem invItem6 = this.AddItem("Money", num4);
					invItem6.startingChunk = component.startingChunk;
					invItem6.ownerID = component.owner;
					if (component.owner > 0)
					{
						invItem6.stealable = true;
					}
					if (component.chestType == "Treasure")
					{
						invItem6.treasureVal = num3;
					}
				}
			}
		}
	}

	public void FillSpecialInv()
	{
		if (!this.filledSpecialInv)
		{
			this.filledSpecialInv = true;
			if (this.gc.levelType == "Tutorial")
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = "HackingTool";
				invItem.invItemCount = 1;
				invItem.SetupDetails(false);
				this.AddItem(invItem);
				return;
			}
			if (this.objectReal != null)
			{
				if (this.objectReal.objectName == "LoadoutMachine")
				{
					List<string> list = new List<string>();
					List<string> list2 = new List<string>();
					Agent agent = this.gc.playerAgent;
					if (base.name == "SpecialInventory1")
					{
						list = this.gc.sessionDataBig.loadoutsForMachine1;
						list2 = this.gc.sessionDataBig.characterStartingItems1;
						agent = this.gc.playerAgent;
					}
					else if (base.name == "SpecialInventory2")
					{
						list = this.gc.sessionDataBig.loadoutsForMachine2;
						list2 = this.gc.sessionDataBig.characterStartingItems2;
						agent = this.gc.playerAgent2;
					}
					else if (base.name == "SpecialInventory3")
					{
						list = this.gc.sessionDataBig.loadoutsForMachine3;
						list2 = this.gc.sessionDataBig.characterStartingItems3;
						agent = this.gc.playerAgent3;
					}
					else if (base.name == "SpecialInventory4")
					{
						list = this.gc.sessionDataBig.loadoutsForMachine4;
						list2 = this.gc.sessionDataBig.characterStartingItems4;
						agent = this.gc.playerAgent4;
					}
					if (agent != null)
					{
						int num = 5;
						for (int i = 0; i < list.Count; i++)
						{
							if (list[i] != "Money")
							{
								InvItem invItem2 = new InvItem();
								invItem2.invItemName = this.SwapWeaponTypes(list[i]);
								invItem2.ItemSetup(false);
								if (!invItem2.CantDrop(agent) && !invItem2.permanentHeadPiece && !invItem2.notInLoadoutMachine)
								{
									if (invItem2.itemType == "WeaponProjectile" || invItem2.itemType == "WeaponMelee" || invItem2.itemType == "WeaponThrown" || invItem2.isArmor || invItem2.isArmorHead)
									{
										invItem2.invItemCount = invItem2.initCount;
									}
									else
									{
										invItem2.invItemCount = 1;
									}
									InvItem invItem3 = this.AddItem(invItem2);
									if (invItem3.itemType == "WeaponMelee")
									{
										invItem3.invItemCount = 200;
									}
									num--;
								}
							}
						}
						List<string> list3 = new List<string>();
						List<string> list4 = new List<string>();
						for (int j = 0; j < list2.Count; j++)
						{
							if (list2[j] != "Money")
							{
								list3.Add(list2[j]);
							}
						}
						while (num > 0 && list3.Count > 0)
						{
							string text = list3[global::UnityEngine.Random.Range(0, list3.Count)];
							list3.Remove(text);
							InvItem invItem4 = new InvItem();
							invItem4.invItemName = text;
							invItem4.ItemSetup(false);
							bool flag = false;
							for (int k = 0; k < list.Count; k++)
							{
								if (list[k] == text)
								{
									flag = true;
								}
							}
							if ((!invItem4.CantDrop(agent) || invItem4.invItemName == "OilContainer") && !invItem4.permanentHeadPiece && !invItem4.notInLoadoutMachine && !flag)
							{
								list4.Add(text);
								num--;
							}
						}
						for (int l = 0; l < list4.Count; l++)
						{
							InvItem invItem5 = new InvItem();
							invItem5.invItemName = list4[l];
							invItem5.ItemSetup(false);
							if ((!invItem5.CantDrop(agent) || invItem5.invItemName == "OilContainer") && !invItem5.permanentHeadPiece && !invItem5.notInLoadoutMachine)
							{
								if (invItem5.itemType == "WeaponProjectile" || invItem5.itemType == "WeaponMelee" || invItem5.itemType == "WeaponThrown" || invItem5.isArmor || invItem5.isArmorHead)
								{
									invItem5.invItemCount = invItem5.initCount;
								}
								else
								{
									invItem5.invItemCount = 1;
								}
								InvItem invItem6 = this.AddItem(invItem5);
								if (invItem6.itemType == "WeaponMelee")
								{
									invItem6.invItemCount = 200;
								}
							}
						}
						return;
					}
				}
				else if (this.objectReal.objectName == "ATMMachine")
				{
					if (this.gc.sessionDataBig.storedItem != null)
					{
						InvItem item = this.gc.saveGame.GetItem(this.gc.sessionDataBig.storedItem);
						if (item != null && item.invItemName != "" && item.invItemName != null)
						{
							this.AddItem(item);
						}
					}
					if (this.gc.sessionDataBig.storedItem2 != null)
					{
						InvItem item2 = this.gc.saveGame.GetItem(this.gc.sessionDataBig.storedItem2);
						if (item2 != null && item2.invItemName != "" && item2.invItemName != null)
						{
							this.AddItem(item2);
						}
					}
					if (this.gc.sessionDataBig.storedItem3 != null)
					{
						InvItem item3 = this.gc.saveGame.GetItem(this.gc.sessionDataBig.storedItem3);
						if (item3 != null && item3.invItemName != "" && item3.invItemName != null)
						{
							this.AddItem(item3);
						}
					}
					if (this.gc.sessionDataBig.storedItem4 != null)
					{
						InvItem item4 = this.gc.saveGame.GetItem(this.gc.sessionDataBig.storedItem4);
						if (item4 != null && item4.invItemName != "" && item4.invItemName != null)
						{
							this.AddItem(item4);
						}
					}
					if (this.gc.sessionDataBig.storedItem5 != null)
					{
						InvItem item5 = this.gc.saveGame.GetItem(this.gc.sessionDataBig.storedItem5);
						if (item5 != null && item5.invItemName != "" && item5.invItemName != null)
						{
							this.AddItem(item5);
							return;
						}
					}
				}
			}
			else
			{
				int num2 = 5;
				if (this.agent != null)
				{
					string agentName = this.agent.agentName;
					if (agentName != null && agentName == "Bartender")
					{
						num2 = global::UnityEngine.Random.Range(3, 6);
					}
					if (this.agent.clonedAgent)
					{
						num2 = global::UnityEngine.Random.Range(2, 4);
					}
				}
				for (int m = 0; m < num2; m++)
				{
					this.DontPlayPickupSounds(true);
					this.AddRandItem("");
				}
			}
		}
	}

	public InvItem AddRandItem(string itemNum)
	{
		string text = "";
		string text2 = "";
		if (base.CompareTag("Agent"))
		{
			text = this.agent.agentName + itemNum;
		}
		else if (base.CompareTag("ObjectReal"))
		{
			text = this.objectReal.objectName + itemNum;
			if (this.objectReal.objectName == "Refrigerator")
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.ownerID != 0 && agent.startingChunk == this.objectReal.startingChunk)
					{
						if (agent.agentName == "Cannibal")
						{
							text = "RefrigeratorCannibal" + itemNum;
							break;
						}
						if (agent.agentName == "Vampire")
						{
							text = "RefrigeratorVampire" + itemNum;
							break;
						}
						if (agent.agentName == "Gorilla")
						{
							text = "RefrigeratorGorilla" + itemNum;
							break;
						}
					}
				}
			}
		}
		else if (base.CompareTag("SpecialInvDatabase"))
		{
			if (this.agent != null)
			{
				if (this.gc.challenges.Contains("MoneyRewards"))
				{
					if (this.agent.agentName == "Shopkeeper")
					{
						text = "ShopkeeperMoneyRewardsSpecialInv";
					}
					else
					{
						text = this.agent.agentName + "SpecialInv";
					}
				}
				else
				{
					text = this.agent.agentName + "SpecialInv";
				}
			}
			else
			{
				text = this.objectReal.objectName + "SpecialInv";
			}
		}
		int num = 0;
		bool flag = false;
		do
		{
			try
			{
				text2 = this.rnd.RandomSelect(text, "Items");
				text2 = this.SwapWeaponTypes(text2);
				if (text2 != "")
				{
					flag = true;
				}
			}
			catch
			{
				text2 = "Empty";
			}
			foreach (InvItem invItem in this.InvItemList)
			{
				if (invItem.invItemName == text2 && !invItem.canRepeatInShop)
				{
					flag = false;
				}
			}
			if (text2 == "FreeItemVoucher")
			{
				flag = false;
			}
			num++;
		}
		while (!flag && num < 100);
		if (num == 100)
		{
			text2 = "Empty";
		}
		if (text2 != "Empty" && text2 != "")
		{
			return this.AddItemReal(text2);
		}
		return null;
	}

	private InvItem AddItemReal(string randItem)
	{
		InvItem invItem = this.AddItem(randItem, 1);
		int num;
		if (invItem.invItemName == "Money")
		{
			num = this.FindMoneyAmt(false);
		}
		else if (invItem.itemType == "WeaponMelee" && base.CompareTag("Agent"))
		{
			if (this.gc.challenges.Contains("InfiniteMeleeDurability"))
			{
				num = 100;
			}
			else
			{
				num = int.Parse(this.rnd.RandomSelect("AgentMeleeDurability", "Others"));
			}
		}
		else if (invItem.itemType == "WeaponMelee" && base.CompareTag("SpecialInvDatabase") && this.agent != null)
		{
			num = 200;
		}
		else
		{
			num = invItem.initCount;
		}
		invItem.invItemCount = num;
		return invItem;
	}

	public InvItem AddRandWeapon()
	{
		if (this.gc.levelType == "Tutorial")
		{
			return null;
		}
		int num = 1;
		if (this.agent.ownerID > 0 || this.agent.killForQuest != null)
		{
			num = this.gc.FindScenarioDifficulty(this.agent);
		}
		else
		{
			num = this.gc.FindScenarioDifficulty(this.agent);
		}
		InvItem invItem = null;
		int num2 = 1;
		if (this.agent.agentName == "Cop2" || this.agent.agentName == "Firefighter")
		{
			num2 = 2;
		}
		int i = 0;
		while (i < num2)
		{
			invItem = null;
			string text = "Empty";
			if (i != 0)
			{
				goto IL_0213;
			}
			if (this.agent.warZoneAgent)
			{
				if (!this.agent.butlerBot)
				{
					text = this.rnd.RandomSelect(this.agent.agentName + "WeaponWarZone", "AgentWeapons");
				}
			}
			else if (this.agent.bountyHunter)
			{
				text = this.rnd.RandomSelect("BountyHunterWeapon" + num.ToString(), "AgentWeapons");
			}
			else if (this.agent.guardSequence)
			{
				text = this.rnd.RandomSelect("InvaderWeapon" + num.ToString(), "AgentWeapons");
			}
			else if (this.agent.mechPilotTarget)
			{
				text = this.rnd.RandomSelect("MechPilotTargetWeapon" + num.ToString(), "AgentWeapons");
			}
			else if (this.agent.agentName != "Custom")
			{
				try
				{
					text = this.rnd.RandomSelect(this.agent.agentName + "Weapon" + num.ToString(), "AgentWeapons");
					goto IL_0244;
				}
				catch
				{
					string text2 = "Error finding weapon for agent: ";
					Agent agent = this.agent;
					Debug.LogError(text2 + ((agent != null) ? agent.ToString() : null) + " - " + this.agent.agentName);
					text = "Empty";
					goto IL_0244;
				}
				goto IL_0213;
			}
			IL_0244:
			text = this.SwapWeaponTypes(text);
			if (this.gc.challenges.Contains("RocketLaunchers") && this.agent.agentName != "Robot" && this.agent.agentName != "ButlerBot" && !this.agent.arenaBattler)
			{
				text = "RocketLauncher";
			}
			if (text != "Empty" && text != "")
			{
				invItem = this.AddItem(text, 1);
				int num3;
				if (invItem.itemType == "WeaponMelee" && base.CompareTag("Agent"))
				{
					if (this.gc.challenges.Contains("InfiniteMeleeDurability"))
					{
						num3 = 100;
					}
					else
					{
						num3 = int.Parse(this.rnd.RandomSelect("AgentMeleeDurability", "Others"));
					}
				}
				else if (invItem.itemType == "WeaponProjectile" && base.CompareTag("Agent"))
				{
					float num4 = (float)int.Parse(this.rnd.RandomSelect("AgentProjectileBullets", "Others")) / 10f;
					if (this.gc.challenges.Contains("InfiniteAmmo"))
					{
						num3 = invItem.initCount;
					}
					else if (this.gc.challenges.Contains("InfiniteAmmoNormalWeapons") && !invItem.Categories.Contains("NonStandardWeapons") && !invItem.Categories.Contains("NonStandardWeapons2"))
					{
						num3 = invItem.initCount;
					}
					else if (this.agent.warZoneAgent)
					{
						num3 = invItem.initCount;
					}
					else
					{
						num3 = (int)((float)invItem.initCountAI * num4);
					}
				}
				else
				{
					num3 = invItem.initCount;
				}
				invItem.invItemCount = num3;
				if (this.agent.warZoneAgent)
				{
					invItem.cantDropNPC = true;
				}
			}
			i++;
			continue;
			IL_0213:
			text = this.rnd.RandomSelect(this.agent.agentName + "Weapon" + 1.ToString(), "AgentWeapons");
			goto IL_0244;
		}
		return invItem;
	}

	public int FindMoneyAmt(bool afterQuestAssigned)
	{
		string text = "";
		if (base.CompareTag("Agent"))
		{
			text = this.agent.moneyTier.ToString();
		}
		else if (base.CompareTag("ObjectReal"))
		{
			text = this.objectReal.chestMoneyTier.ToString();
		}
		string text2 = "";
		try
		{
			text2 = this.rnd.RandomSelect("MoneyTier" + text, "Items");
		}
		catch
		{
			text2 = "MoneyAmt0";
		}
		if (this.agent != null && this.agent.lowerItemChance && this.gc.percentChance(50))
		{
			text2 = "MoneyAmt0";
		}
		int num = 0;
		if (text2 != null)
		{
			if (!(text2 == "MoneyAmt0"))
			{
				if (!(text2 == "MoneyAmt1"))
				{
					if (!(text2 == "MoneyAmt2"))
					{
						if (!(text2 == "MoneyAmt3"))
						{
							if (!(text2 == "MoneyAmt4"))
							{
								if (text2 == "MoneyAmt5")
								{
									num = global::UnityEngine.Random.Range(41, 61);
								}
							}
							else
							{
								num = global::UnityEngine.Random.Range(26, 41);
							}
						}
						else
						{
							num = global::UnityEngine.Random.Range(11, 26);
						}
					}
					else
					{
						num = global::UnityEngine.Random.Range(6, 11);
					}
				}
				else
				{
					num = global::UnityEngine.Random.Range(1, 6);
				}
			}
			else
			{
				num = 0;
			}
		}
		if (afterQuestAssigned)
		{
			num = (int)((float)num * 0.66666f);
		}
		return this.MoneyAdjustForPlayers(num);
	}

	public int MoneyAdjustForPlayers(int moneyAmt)
	{
		float num = (float)moneyAmt;
		int num2 = 0;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			num2++;
		}
		if (num2 == 2)
		{
			num *= 1.5f;
		}
		else if (num2 == 3)
		{
			num *= 1.8f;
		}
		else if (num2 == 4)
		{
			num *= 2f;
		}
		moneyAmt = (int)num;
		return moneyAmt;
	}

	public void PickUpItem()
	{
	}

	public string SwapWeaponTypes(string originalItem)
	{
		if (!this.gc.challenges.Contains("NoGuns") || !this.gc.challenges.Contains("NoMelee"))
		{
			if (this.gc.challenges.Contains("NoGuns"))
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = originalItem;
				invItem.SetupDetails(false);
				if (this.agent != null && (invItem.CharacterExclusiveSpecificCharacter(this.agent) || (this.agent.isDummy && this.agent.agentName == "Custom")))
				{
					return originalItem;
				}
				if (originalItem != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(originalItem);
					if (num <= 1892656820U)
					{
						if (num <= 626195061U)
						{
							if (num <= 383921422U)
							{
								if (num != 141218842U)
								{
									if (num == 383921422U)
									{
										if (originalItem == "FreezeRay")
										{
											return "Sword";
										}
									}
								}
								else if (originalItem == "BFG")
								{
									return "Knife";
								}
							}
							else if (num != 557795617U)
							{
								if (num == 626195061U)
								{
									if (originalItem == "Shotgun")
									{
										return "Sword";
									}
								}
							}
							else if (originalItem == "RocketLauncher")
							{
								return "Sledgehammer";
							}
						}
						else if (num <= 950799972U)
						{
							if (num != 731742070U)
							{
								if (num == 950799972U)
								{
									if (originalItem == "Taser")
									{
										return "Knife";
									}
								}
							}
							else if (originalItem == "Pistol")
							{
								return "BaseballBat";
							}
						}
						else if (num != 1183256710U)
						{
							if (num == 1892656820U)
							{
								if (originalItem == "ShrinkRay")
								{
									return "Sword";
								}
							}
						}
						else if (originalItem == "LaserGun")
						{
							return "Sword";
						}
					}
					else if (num <= 3042427187U)
					{
						if (num <= 2423464380U)
						{
							if (num != 2112484714U)
							{
								if (num == 2423464380U)
								{
									if (originalItem == "MachineGun")
									{
										return "Sword";
									}
								}
							}
							else if (originalItem == "LeafBlower")
							{
								return "Sledgehammer";
							}
						}
						else if (num != 2534471568U)
						{
							if (num == 3042427187U)
							{
								if (originalItem == "GuidedMissileLauncher")
								{
									return "Knife";
								}
							}
						}
						else if (originalItem == "SniperRifle")
						{
							return "Knife";
						}
					}
					else if (num <= 3371870767U)
					{
						if (num != 3292238774U)
						{
							if (num == 3371870767U)
							{
								if (originalItem == "Flamethrower")
								{
									return "Sledgehammer";
								}
							}
						}
						else if (originalItem == "Revolver")
						{
							return "Sword";
						}
					}
					else if (num != 3956415794U)
					{
						if (num != 4072388139U)
						{
							if (num == 4171928941U)
							{
								if (originalItem == "GhostBlaster")
								{
									return "Sword";
								}
							}
						}
						else if (originalItem == "TranquilizerGun")
						{
							return "Knife";
						}
					}
					else if (originalItem == "FireExtinguisher")
					{
						return "Sword";
					}
				}
				if (invItem.Categories.Contains("GunAccessory") && invItem.invItemName != "BombMaker")
				{
					return "";
				}
			}
			else if (this.gc.challenges.Contains("NoMelee"))
			{
				if (originalItem != null)
				{
					uint num = <PrivateImplementationDetails>.ComputeStringHash(originalItem);
					if (num <= 2587637399U)
					{
						if (num <= 1011320423U)
						{
							if (num != 213595888U)
							{
								if (num != 264454281U)
								{
									if (num == 1011320423U)
									{
										if (originalItem == "Crowbar")
										{
											return "Pistol";
										}
									}
								}
								else if (originalItem == "Sledgehammer")
								{
									return "MachineGun";
								}
							}
							else if (originalItem == "ChloroformHankie")
							{
								return "Pistol";
							}
						}
						else if (num <= 1933255657U)
						{
							if (num != 1132362106U)
							{
								if (num == 1933255657U)
								{
									if (originalItem == "Handcuffs")
									{
										return "Pistol";
									}
								}
							}
							else if (originalItem == "Knife")
							{
								return "Pistol";
							}
						}
						else if (num != 2037134567U)
						{
							if (num == 2587637399U)
							{
								if (originalItem == "Chainsaw")
								{
									return "MachineGun";
								}
							}
						}
						else if (originalItem == "PoliceBaton")
						{
							return "Pistol";
						}
					}
					else if (num <= 3076743958U)
					{
						if (num != 2665595067U)
						{
							if (num != 2805208460U)
							{
								if (num == 3076743958U)
								{
									if (originalItem == "Shovel")
									{
										return "Pistol";
									}
								}
							}
							else if (originalItem == "PlasmaSword")
							{
								return "Shotgun";
							}
						}
						else if (originalItem == "Axe")
						{
							return "Shotgun";
						}
					}
					else if (num <= 3440297014U)
					{
						if (num != 3175587640U)
						{
							if (num == 3440297014U)
							{
								if (originalItem == "Sword")
								{
									return "Shotgun";
								}
							}
						}
						else if (originalItem == "FlamingSword")
						{
							return "Shotgun";
						}
					}
					else if (num != 3777641808U)
					{
						if (num == 3899362068U)
						{
							if (originalItem == "Wrench")
							{
								return "Pistol";
							}
						}
					}
					else if (originalItem == "BaseballBat")
					{
						return "Pistol";
					}
				}
				InvItem invItem2 = new InvItem();
				invItem2.invItemName = originalItem;
				invItem2.SetupDetails(false);
				if (invItem2.Categories.Contains("MeleeAccessory"))
				{
					return "";
				}
			}
			return originalItem;
		}
		InvItem invItem3 = new InvItem();
		invItem3.invItemName = originalItem;
		invItem3.SetupDetails(false);
		if (this.agent != null && (invItem3.CharacterExclusiveSpecificCharacter(this.agent) || (this.agent.isDummy && this.agent.agentName == "Custom")))
		{
			return originalItem;
		}
		if ((invItem3.itemType == "WeaponProjectile" || invItem3.itemType == "WeaponMelee" || invItem3.Categories.Contains("GunAccessory") || invItem3.Categories.Contains("MeleeAccessory")) && invItem3.invItemName != "StealingGlove" && !invItem3.Categories.Contains("NotRealWeapons") && invItem3.invItemName != "WaterPistol" && invItem3.invItemName != "WaterCannon")
		{
			return "";
		}
		return originalItem;
	}

	public bool stoleFromInnocent(int ownerID, int startingChunk)
	{
		bool flag = false;
		if (this.agent.statusEffects.hasTrait("TheLaw"))
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				if (ownerID == this.gc.agentList[i].ownerID && ownerID != 0 && startingChunk == this.gc.agentList[i].startingChunk && startingChunk != 0)
				{
					flag = true;
					if (this.gc.agentList[i].statusEffects.IsInnocent(this.agent))
					{
						return true;
					}
				}
			}
			return !flag;
		}
		return false;
	}

	public void AddItemPlayerStart(string itemName, int itemCount)
	{
		if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
		{
			return;
		}
		if (!this.gc.serverPlayer && !this.agent.localPlayer && !this.gc.dummyAgent)
		{
			return;
		}
		if (((this.agent.isPlayer >= 1 && this.gc.levelType == "Normal") || this.agent.name == "DummyAgent") && !base.name.Contains("BackupAgent") && !this.agent.possessing && !this.agent.transforming)
		{
			itemName = this.SwapWeaponTypes(itemName);
			if (itemName != "Empty" && itemName != "")
			{
				InvItem invItem = this.AddItem(itemName, itemCount);
				invItem.startingItem = true;
				if (this.gc.challenges.Contains("NewCharacterEveryLevel") && invItem.CantDrop(this.agent) && this.agent.localPlayer)
				{
					invItem.justAddedForNewCharacterEveryLevel = true;
				}
				if (itemCount == 0)
				{
					if (invItem.itemType == "WeaponMelee" && invItem.rewardCount == 200)
					{
						invItem.invItemCount = 200;
					}
					else
					{
						invItem.invItemCount = invItem.initCount;
					}
				}
				else if (itemCount == -1)
				{
					invItem.invItemCount = invItem.rewardCount;
				}
				if (invItem.goesInToolbar && this.agent.isPlayer > 0 && this.agent.localPlayer)
				{
					for (int i = 0; i < this.playerInvSlots; i++)
					{
						if (this.InvItemList[i] == invItem)
						{
							this.MoveItemToToolbar(i);
							break;
						}
					}
				}
				this.SaveStartingItemSessionData(itemName);
			}
		}
		if (this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0)
		{
			this.SaveStartingItemSessionData(itemName);
		}
	}

	public void AddStartingHeadPiece(string itemName)
	{
		this.AddStartingHeadPiece(itemName, false);
	}

	public void AddStartingHeadPiece(string itemName, bool mustAddHeadPiece)
	{
		if (itemName == "" || itemName == null)
		{
			return;
		}
		if (base.GetComponent<Agent>().name == "DummyAgent")
		{
			this.AddStartingHeadPiece2(itemName);
		}
		if ((!this.addingStartingHeadPiece && !this.agent.possessing && !this.agent.transforming) || mustAddHeadPiece)
		{
			this.addingStartingHeadPiece = true;
			base.StartCoroutine(this.AddStartingHeadPieceWait(itemName));
		}
		if (this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0)
		{
			this.SaveStartingItemSessionData(itemName);
		}
	}

	private IEnumerator AddStartingHeadPieceWait(string itemName)
	{
		while (this.InvItemList.Count == 0)
		{
			yield return null;
		}
		if (this.agent.localPlayer && this.buffDisplay == null)
		{
			this.SetBuffDisplayRef();
		}
		this.AddStartingHeadPiece2(itemName);
		yield break;
	}

	public void AddStartingHeadPiece2(string itemName)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.SetupDetails(false);
		if (this.gc.challenges.Contains("NewCharacterEveryLevel") && (this.agent.isPlayer != 0 || this.agent.playerColor != 0) && this.gc.sessionData.gotData && !invItem.permanentHeadPiece)
		{
			return;
		}
		if (this.gc.percentChance(invItem.chanceToWear) || this.agent.isPlayer != 0)
		{
			if (invItem.permanentHeadPiece)
			{
				this.defaultArmorHead = invItem;
			}
			else if (!this.gc.loadComplete || (this.gc.streamingWorld && !this.agent.streamingChunkLoaded) || base.GetComponent<Agent>().name == "DummyAgent" || (this.gc.fourPlayerMode && this.agent.justSpawnedFourPlayer))
			{
				invItem = this.AddItem(itemName, 1);
				invItem.invItemCount = invItem.initCount;
			}
			if (!this.gc.loadComplete || (this.gc.streamingWorld && !this.agent.streamingChunkLoaded))
			{
				this.EquipArmorHead(invItem);
			}
		}
		if (this.gc.serverPlayer && this.agent.isPlayer != 0)
		{
			this.agent.oma.startingHeadPiece = this.agent.oma.convertArmorHeadToInt(itemName);
		}
		this.SaveStartingItemSessionData(itemName);
		this.agent.agentHitboxScript.MustRefresh();
		this.agent.agentHitboxScript.UpdateAnim();
		base.StartCoroutine(this.NotAddingHeadPiece());
	}

	private IEnumerator NotAddingHeadPiece()
	{
		if (this.gc.streamingWorld)
		{
			if (!this.agent.streamingChunkLoaded)
			{
				while (!this.agent.streamingChunkLoaded)
				{
					yield return null;
				}
			}
			else
			{
				yield return new WaitForSeconds(5f);
			}
		}
		else if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		else
		{
			yield return new WaitForSeconds(5f);
		}
		this.addingStartingHeadPiece = false;
		yield break;
	}

	public void AddStartingArmor(string itemName)
	{
		if (this.gc.challenges.Contains("NewCharacterEveryLevel") && (this.agent.isPlayer != 0 || this.agent.playerColor != 0) && this.gc.sessionData.gotData)
		{
			return;
		}
		if (base.GetComponent<Agent>().name == "DummyAgent")
		{
			this.AddStartingArmor2(itemName);
		}
		if (!this.addingStartingArmor && !this.agent.possessing && !this.agent.transforming)
		{
			this.addingStartingArmor = true;
			base.StartCoroutine(this.AddStartingArmorWait(itemName));
		}
		if (this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0)
		{
			this.SaveStartingItemSessionData(itemName);
		}
	}

	private IEnumerator AddStartingArmorWait(string itemName)
	{
		while (this.InvItemList.Count == 0)
		{
			yield return null;
		}
		if (this.agent.localPlayer && this.buffDisplay == null)
		{
			this.SetBuffDisplayRef();
		}
		this.AddStartingArmor2(itemName);
		yield break;
	}

	public void AddStartingArmor2(string itemName)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.SetupDetails(false);
		if (this.gc.percentChance(invItem.chanceToWear) || this.agent.isPlayer != 0)
		{
			if (!this.gc.loadComplete || (this.gc.streamingWorld && !this.agent.streamingChunkLoaded) || base.GetComponent<Agent>().name == "DummyAgent" || (this.gc.fourPlayerMode && this.agent.justSpawnedFourPlayer))
			{
				invItem = this.AddItem(itemName, 1);
				invItem.invItemCount = invItem.initCount;
			}
			if (!this.gc.loadComplete || (this.gc.streamingWorld && !this.agent.streamingChunkLoaded))
			{
				this.EquipArmor(invItem);
			}
		}
		this.SaveStartingItemSessionData(itemName);
		base.StartCoroutine(this.NotAddingArmor());
	}

	private IEnumerator NotAddingArmor()
	{
		if (this.gc.streamingWorld)
		{
			if (!this.agent.streamingChunkLoaded)
			{
				while (!this.agent.streamingChunkLoaded)
				{
					yield return null;
				}
			}
			else
			{
				yield return new WaitForSeconds(5f);
			}
		}
		else if (!this.gc.loadComplete)
		{
			while (!this.gc.loadComplete)
			{
				yield return null;
			}
		}
		else
		{
			yield return new WaitForSeconds(5f);
		}
		this.addingStartingArmor = false;
		yield break;
	}

	public void SaveStartingItemSessionData(string itemName)
	{
		if (this.agent.isPlayer == 1)
		{
			if (this.gc.sessionDataBig.characterStartingItems1 != null && !this.gc.sessionDataBig.characterStartingItems1.Contains(itemName))
			{
				this.gc.sessionDataBig.characterStartingItems1.Add(itemName);
				return;
			}
		}
		else if (this.agent.isPlayer == 2)
		{
			if (this.gc.sessionDataBig.characterStartingItems2 != null && !this.gc.sessionDataBig.characterStartingItems2.Contains(itemName))
			{
				this.gc.sessionDataBig.characterStartingItems2.Add(itemName);
				return;
			}
		}
		else if (this.agent.isPlayer == 3)
		{
			if (this.gc.sessionDataBig.characterStartingItems3 != null && !this.gc.sessionDataBig.characterStartingItems3.Contains(itemName))
			{
				this.gc.sessionDataBig.characterStartingItems3.Add(itemName);
				return;
			}
		}
		else if (this.agent.isPlayer == 4 && this.gc.sessionDataBig.characterStartingItems4 != null && !this.gc.sessionDataBig.characterStartingItems4.Contains(itemName))
		{
			this.gc.sessionDataBig.characterStartingItems4.Add(itemName);
		}
	}

	public bool MoveItemToToolbar(int slotNum)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		for (int i = this.playerInvSlots; i < this.playerInvSlots + this.toolbarSlots; i++)
		{
			if (this.InvItemList[i].invItemName == null || this.InvItemList[i].invItemName == "")
			{
				this.InvItemList[i] = this.InvItemList[slotNum];
				this.InvItemList[i].agent = this.agent;
				this.InvItemList[i].database = this;
				if (InvSlot.autoSort && this.invInterface != null)
				{
					for (int j = this.playerInvSlots; j < this.playerInvSlots + this.toolbarSlots; j++)
					{
						if (this.sortedItemList[j].invItemName == null || this.sortedItemList[j].invItemName == "")
						{
							this.sortedItemList[j] = this.InvItemList[slotNum];
							this.sortedItemList[j].agent = this.agent;
							this.sortedItemList[j].database = this;
							this.sortedItemList[j].autoSortToolbarSlot = j - 20;
							break;
						}
					}
				}
				base.StartCoroutine(this.EquipItemAnim(this.InvItemList[i]));
				this.DestroyItem(slotNum, false);
				this.MoneyCheck();
				return true;
			}
		}
		return false;
	}

	public void PlayPickupSound(PlayfieldObject myObject, InvItem myItem)
	{
		if (myItem.invItemName == "Money")
		{
			this.gc.audioHandler.Play(myObject, "BuyItem");
			return;
		}
		this.gc.audioHandler.Play(myObject, "SelectItem");
	}

	public void MoveItemToToolbarSlot(int slotNum, int toolbarSlotNum)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		InvItem invItem = null;
		if (InvSlot.autoSort && this.invInterface != null)
		{
			if (!this.sortedItemList[slotNum].questItem && this.sortedItemList[slotNum].itemType != "Combine" && !this.sortedItemList[slotNum].Categories.Contains("NonUsableTool") && !this.sortedItemList[slotNum].Categories.Contains("Passive") && this.sortedItemList[slotNum].invItemName != "" && this.sortedItemList[slotNum].invItemName != null)
			{
				if (!this.justPlayedPickup && !this.dontPlayPickupSound)
				{
					this.PlayPickupSound(this.agent, this.sortedItemList[slotNum]);
					base.StartCoroutine(this.JustPlayedPickupTimer());
				}
				if (this.sortedItemList[toolbarSlotNum].invItemName != null && this.sortedItemList[toolbarSlotNum].invItemName != "" && this.sortedItemList[slotNum].invItemName != null && this.sortedItemList[slotNum].invItemName != "")
				{
					invItem = this.sortedItemList[toolbarSlotNum];
				}
				this.sortedItemList[toolbarSlotNum] = this.sortedItemList[slotNum];
				if (invItem != null)
				{
					invItem.autoSortToolbarSlot = -1;
				}
				this.sortedItemList[toolbarSlotNum].autoSortToolbarSlot = toolbarSlotNum - 20;
			}
		}
		else if (!this.InvItemList[slotNum].questItem && this.InvItemList[slotNum].itemType != "Combine" && !this.InvItemList[slotNum].Categories.Contains("NonUsableTool") && !this.InvItemList[slotNum].Categories.Contains("Passive") && this.InvItemList[slotNum].invItemName != "" && this.InvItemList[slotNum].invItemName != null)
		{
			if (!this.justPlayedPickup && !this.dontPlayPickupSound)
			{
				this.PlayPickupSound(this.agent, this.InvItemList[slotNum]);
				base.StartCoroutine(this.JustPlayedPickupTimer());
			}
			if (this.InvItemList[toolbarSlotNum].invItemName != null && this.InvItemList[toolbarSlotNum].invItemName != "" && this.InvItemList[slotNum].invItemName != null && this.InvItemList[slotNum].invItemName != "")
			{
				invItem = this.InvItemList[toolbarSlotNum];
			}
			this.InvItemList[toolbarSlotNum] = this.InvItemList[slotNum];
			if (InvSlot.autoSort && this.invInterface != null)
			{
				if (invItem != null)
				{
					invItem.autoSortToolbarSlot = -1;
				}
				this.InvItemList[toolbarSlotNum].autoSortToolbarSlot = toolbarSlotNum - 20;
			}
			this.DestroyItem(slotNum, false);
		}
		if (invItem != null && !InvSlot.autoSort)
		{
			if (slotNum >= this.playerInvSlots)
			{
				this.InvItemList[slotNum] = invItem;
				this.InvItemList[slotNum].agent = this.agent;
				this.InvItemList[slotNum].database = this;
				this.MoneyCheck();
				return;
			}
			for (int i = 0; i < this.playerInvSlots; i++)
			{
				if (this.InvItemList[i].invItemName == null || this.InvItemList[i].invItemName == "")
				{
					this.InvItemList[i] = invItem;
					this.InvItemList[i].agent = this.agent;
					this.InvItemList[i].database = this;
					this.MoneyCheck();
					return;
				}
			}
		}
	}

	public bool MoveItemFromToolbar(int slotNum)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		bool flag = false;
		if (InvSlot.autoSort && this.invInterface != null)
		{
			int i = 0;
			while (i < this.playerInvSlots + this.toolbarSlots)
			{
				if (this.sortedItemList[i].invItemName == null || this.sortedItemList[i].invItemName == "")
				{
					this.sortedItemList[i] = this.sortedItemList[slotNum];
					this.sortedItemList[i].agent = this.agent;
					this.sortedItemList[i].database = this;
					flag = true;
					if (i >= 20)
					{
						this.sortedItemList[i].autoSortToolbarSlot = i - 20;
						break;
					}
					this.sortedItemList[i].autoSortToolbarSlot = -1;
					break;
				}
				else
				{
					i++;
				}
			}
		}
		else
		{
			for (int j = 0; j < this.playerInvSlots + this.toolbarSlots; j++)
			{
				if (this.InvItemList[j].invItemName == null || this.InvItemList[j].invItemName == "")
				{
					this.InvItemList[j] = this.InvItemList[slotNum];
					this.InvItemList[j].agent = this.agent;
					this.InvItemList[j].database = this;
					this.InvItemList[j].autoSortToolbarSlot = -1;
					this.DestroyItem(slotNum, false);
					this.MoneyCheck();
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	public void CopyAllFromOtherAgent(Agent otherAgent)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		for (int i = 0; i < otherAgent.inventory.InvItemList.Count; i++)
		{
			InvItem invItem = otherAgent.inventory.InvItemList[i];
			if (invItem != null && invItem.invItemName != "" && invItem.invItemName != null)
			{
				if (!this.agent.inventory.hasEmptySlotForItem(invItem) && invItem.invItemName == "SlaveHelmet")
				{
					for (int j = 0; j < this.InvItemList.Count; j++)
					{
						InvItem invItem2 = this.InvItemList[j];
						if (!invItem2.CantDrop(this.agent))
						{
							this.agent.inventory.DropItem(invItem2);
							break;
						}
					}
					this.DontPlayPickupSounds(true);
					invItem.equipped = false;
					this.AddItem(invItem);
					this.DontPlayPickupSounds(false);
				}
				else if (!this.agent.inventory.hasEmptySlotForItem(invItem))
				{
					otherAgent.inventory.DropItem(invItem);
				}
				else
				{
					this.DontPlayPickupSounds(true);
					invItem.equipped = false;
					this.AddItem(invItem);
					this.DontPlayPickupSounds(false);
				}
			}
		}
	}

	public bool TakeAll()
	{
		bool flag = false;
		bool flag2 = false;
		int num = 0;
		foreach (InvSlot invSlot in this.agent.mainGUI.invInterface.Slots)
		{
			if (invSlot.slotType == "Chest" && invSlot.item != null)
			{
				if (!invSlot.MoveFromChestToInventory())
				{
					flag2 = true;
					break;
				}
				if (this.agent.interactionHelper.interactionObject != null)
				{
					this.agent.objectMult.TakeItemFromChest(this.agent.interactionHelper.interactionObject.transform.parent.GetComponent<ObjectReal>(), invSlot.item.invItemName);
				}
				else if (this.agent.interactionHelper.previousInteractionObject != null)
				{
					try
					{
						this.agent.objectMult.TakeItemFromChest(this.agent.interactionHelper.previousInteractionObject.transform.parent.GetComponent<ObjectReal>(), invSlot.item.invItemName);
					}
					catch
					{
					}
				}
				if (!invSlot.item.CanSteal(this.agent))
				{
					invSlot.item.stealable = false;
					invSlot.item.treasureVal = 1;
				}
				else if (invSlot.item.canHaveStartingOwner)
				{
					flag = true;
					if (invSlot.item.treasureVal > 1)
					{
						invSlot.item.treasureVal = 1;
					}
					if (invSlot.item.stealable)
					{
						invSlot.item.stealable = false;
						this.gc.stats.AddToStat(this.agent, "StoleItems", 1);
						if (!invSlot.item.questItem)
						{
							num++;
						}
					}
				}
			}
		}
		if (this.agent.interactionHelper.interactionObjectReal != null)
		{
			if (this.agent.interactionHelper.interactionObjectReal.chestType == "Steal")
			{
				if (this.stoleFromInnocent(this.agent.interactionHelper.interactionObjectReal.owner, this.agent.interactionHelper.interactionObjectReal.startingChunk))
				{
					if (num == 1)
					{
						this.agent.skillPoints.AddPoints("StealPointsNegative", 1);
					}
					else if (num == 2)
					{
						this.agent.skillPoints.AddPoints("StealPointsNegative", 2);
					}
					else if (num == 3)
					{
						this.agent.skillPoints.AddPoints("StealPointsNegative", 3);
					}
				}
				else if (num == 1)
				{
					this.agent.skillPoints.AddPoints("StealPoints", 1);
				}
				else if (num == 2)
				{
					this.agent.skillPoints.AddPoints("StealPoints", 2);
				}
				else if (num == 3)
				{
					this.agent.skillPoints.AddPoints("StealPoints", 3);
				}
			}
			else if (this.agent.interactionHelper.interactionObjectReal.chestType == "Treasure" && !this.agent.interactionHelper.interactionObjectReal.tookTreasure && num > 0)
			{
				this.agent.skillPoints.AddPoints("FindTreasure", 0);
				this.agent.interactionHelper.interactionObjectReal.tookTreasure = true;
			}
		}
		if (flag && num > 0 && !this.invInterface.chestDatabase.gameObject.GetComponent<ObjectReal>().allowedToSteal && !this.agent.statusEffects.hasTrait("NoStealPenalty"))
		{
			this.gc.OwnCheck(this.agent, this.invInterface.chestDatabase.gameObject, "Normal", 0);
		}
		return !flag2;
	}

	public bool AddItemAtEmptySlot(InvItem item, bool showAnim, bool puttingBack)
	{
		return this.AddItemAtEmptySlot(item, showAnim, puttingBack, 0, item.itemNetID);
	}

	public bool AddItemAtEmptySlot(InvItem item, bool showAnim, bool puttingBack, int fromClientOrServer, int itemNetID)
	{
		if (this.QuestItemCheck(item.invItemName) && !this.hasEmptySlot())
		{
			this.tempSlot = item;
			if (this.gc.loadComplete && !this.justPlayedPickup && !this.agent.isDummy && !this.dontPlayPickupSound)
			{
				if (this.agent != null)
				{
					this.PlayPickupSound(this.agent, item);
				}
				else if (this.objectReal != null)
				{
					this.PlayPickupSound(this.objectReal, item);
				}
				base.StartCoroutine(this.JustPlayedPickupTimer());
			}
			if (this.agent != null && this.gc.multiplayerMode)
			{
				item.itemNetID = itemNetID;
				if (this.gc.serverPlayer && this.gc.loadComplete)
				{
					this.agent.objectMult.AddItem(item, fromClientOrServer);
				}
				else if (!this.gc.serverPlayer && this.agent.localPlayer && this.gc.loadComplete && fromClientOrServer == 0)
				{
					this.agent.objectMult.AddItem(item, fromClientOrServer);
				}
			}
			return true;
		}
		if (this.gc.mainGUI != null && this.gc.mainGUI.invInterface != null)
		{
			this.gc.mainGUI.invInterface.DirtySlots();
		}
		if (item.canHaveExtraAmmo && this.agent != null)
		{
			if (this.agent.statusEffects.hasTrait("MoreAmmoInDroppedWeapons2"))
			{
				item.invItemCount = Mathf.Clamp(item.invItemCount + (int)((float)item.maxAmmo / 1.5f), 0, item.maxAmmo);
			}
			else if (this.agent.statusEffects.hasTrait("MoreAmmoInDroppedWeapons"))
			{
				item.invItemCount = Mathf.Clamp(item.invItemCount + item.maxAmmo / 3, 0, item.maxAmmo);
			}
			item.canHaveExtraAmmo = false;
		}
		bool flag = false;
		bool flag2 = false;
		if ((item.stackable || item.stackableContents) && (!this.isSpecialInventory || !item.nonStackableInShop))
		{
			for (int i = 0; i < this.InvItemList.Count; i++)
			{
				if (this.InvItemList[i].invItemName == item.invItemName)
				{
					bool flag3 = false;
					int num = 0;
					int num2 = 0;
					if (this.InvItemList[i].invItemCount > this.InvItemList[i].maxAmmo)
					{
						num = this.InvItemList[i].invItemCount;
					}
					if (this.InvItemList[i].maxAmmo < item.maxAmmo)
					{
						this.InvItemList[i].maxAmmo = item.maxAmmo;
						this.InvItemList[i].itemValue = item.itemValue;
					}
					if (item.invItemCount > item.maxAmmo)
					{
						num2 = item.invItemCount;
					}
					if (item.stackable)
					{
						this.InvItemList[i].invItemCount += item.invItemCount;
						for (int j = 0; j < item.chunks.Count; j++)
						{
							this.InvItemList[i].chunks.Add(item.chunks[j]);
						}
						for (int k = 0; k < item.sectors.Count; k++)
						{
							this.InvItemList[i].sectors.Add(item.sectors[k]);
						}
						if (item.invItemName == "Key" || item.invItemName == "KeyCard" || item.invItemName == "SafeCombination")
						{
							foreach (string text in item.contents)
							{
								if (!this.InvItemList[i].contents.Contains(text))
								{
									this.InvItemList[i].contents.Add(text);
								}
							}
						}
						if (item.autoSortToolbarSlot >= 0 && item.autoSortToolbarSlot <= 4)
						{
							this.InvItemList[i].autoSortToolbarSlot = item.autoSortToolbarSlot;
						}
						if (this.agent != null)
						{
							this.InvItemList[i].invInterface = this.agent.mainGUI.invInterface;
						}
						flag3 = true;
					}
					else if (item.stackableContents && item.contents[0] == this.InvItemList[i].contents[0])
					{
						this.InvItemList[i].invItemCount += item.invItemCount;
						for (int l = 0; l < item.chunks.Count; l++)
						{
							this.InvItemList[i].chunks.Add(item.chunks[l]);
						}
						for (int m = 0; m < item.sectors.Count; m++)
						{
							this.InvItemList[i].sectors.Add(item.sectors[m]);
						}
						if (item.autoSortToolbarSlot >= 0 && item.autoSortToolbarSlot <= 4)
						{
							this.InvItemList[i].autoSortToolbarSlot = item.autoSortToolbarSlot;
						}
						if (this.agent != null)
						{
							this.InvItemList[i].invInterface = this.agent.mainGUI.invInterface;
						}
						flag3 = true;
					}
					if (this.InvItemList[i].itemType == "WeaponProjectile" || this.InvItemList[i].itemType == "WeaponMelee")
					{
						if (num > 0 && num2 < num)
						{
							this.InvItemList[i].invItemCount = num;
						}
						else if (num2 > 0)
						{
							this.InvItemList[i].invItemCount = num2;
						}
						else if (this.InvItemList[i].invItemCount > this.InvItemList[i].maxAmmo)
						{
							this.InvItemList[i].invItemCount = this.InvItemList[i].maxAmmo;
						}
						if (this.InvItemList[i].invItemName != "WaterPistol")
						{
							foreach (string text2 in item.contents)
							{
								if (!this.InvItemList[i].contents.Contains(text2))
								{
									this.InvItemList[i].contents.Add(text2);
								}
							}
						}
					}
					if (flag3)
					{
						flag = true;
						flag2 = true;
						if (this.agent != null && this.agent.isPlayer == 0 && this.gc.loadComplete && !puttingBack && !base.CompareTag("SpecialInvDatabase"))
						{
							base.StartCoroutine(this.ChooseAfterPickup(this.InvItemList[i]));
						}
						if (showAnim)
						{
							base.StartCoroutine(this.EquipItemAnim(this.InvItemList[i]));
							break;
						}
						break;
					}
				}
			}
		}
		if (!flag && !flag2)
		{
			for (int n = 0; n < this.InvItemList.Count; n++)
			{
				if (this.InvItemList[n].invItemName == null || this.InvItemList[n].invItemName == "")
				{
					this.InvItemList[n] = item;
					this.InvItemList[n].agent = this.agent;
					if (this.agent != null)
					{
						this.InvItemList[n].invInterface = this.agent.mainGUI.invInterface;
					}
					this.InvItemList[n].database = this;
					if (InvSlot.autoSort && this.invInterface != null)
					{
						for (int num3 = 0; num3 < this.InvItemList.Count; num3++)
						{
							if (this.sortedItemList[num3].invItemName == null || this.sortedItemList[num3].invItemName == "")
							{
								this.sortedItemList[num3] = item;
								this.sortedItemList[num3].agent = this.agent;
								this.sortedItemList[num3].database = this;
								break;
							}
						}
					}
					flag2 = true;
					base.StartCoroutine(this.EquipItemAnim(item));
					if (this.gc.multiplayerMode && this.gc.serverPlayer && this.objectReal != null)
					{
						if (n == 0)
						{
							this.objectReal.ora.NetworkchestItem1 = item.invItemName;
						}
						else if (n == 1)
						{
							this.objectReal.ora.NetworkchestItem2 = item.invItemName;
						}
						else if (n == 2)
						{
							this.objectReal.ora.NetworkchestItem3 = item.invItemName;
						}
					}
					this.UpdateWeaponList();
					if (this.gc.loadComplete && !puttingBack && !base.CompareTag("SpecialInvDatabase"))
					{
						base.StartCoroutine(this.ChooseAfterPickup(this.InvItemList[n]));
					}
					this.MoneyCheck();
					break;
				}
			}
		}
		if (flag2 && item.invItemName == "Money")
		{
			this.AddToMoneyCount(item);
		}
		if (item.invItemName == "PropertyDeed")
		{
			this.hasPropertyDeed = true;
		}
		if (item.invItemName == "OilContainer")
		{
			this.SwitchOilContainer();
		}
		bool flag4 = false;
		bool flag5 = false;
		if (this.agent != null && this.agent.isDummy)
		{
			flag4 = true;
		}
		if (this.gc.streamingWorld)
		{
			if (this.agent != null)
			{
				if (!this.gc.streamingWorldController.StreamingLoaded(this.agent.startingChunk, this.agent.startingChunkReal) && this.agent.isPlayer == 0)
				{
					flag5 = true;
				}
			}
			else if (this.objectReal != null && !this.gc.streamingWorldController.StreamingLoaded(this.objectReal.startingChunk, this.objectReal.startingChunkReal))
			{
				flag5 = true;
			}
		}
		if (flag2 && this.gc.loadComplete && !this.justPlayedPickup && !flag4 && !this.dontPlayPickupSound2 && !flag5)
		{
			if (this.agent != null)
			{
				this.PlayPickupSound(this.agent, item);
			}
			else if (this.objectReal != null)
			{
				this.PlayPickupSound(this.objectReal, item);
			}
			base.StartCoroutine(this.JustPlayedPickupTimer());
		}
		this.dontPlayPickupSound2 = false;
		if (item.rechargeAmount > 0 && item.invItemCount > 1)
		{
			this.RechargeItem(item, false);
		}
		if (item.rechargeAmountInverse > 0 && item.invItemCount < item.rechargeAmountInverse)
		{
			this.RechargeItemInverse(item, false);
		}
		item.itemNetID = itemNetID;
		if (flag2 && this.agent != null && this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && this.gc.loadComplete)
			{
				this.agent.objectMult.AddItem(item, fromClientOrServer);
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer && this.gc.loadComplete && fromClientOrServer == 0)
			{
				this.agent.objectMult.AddItem(item, fromClientOrServer);
			}
		}
		return flag2;
	}

	private IEnumerator JustPlayedPickupTimer()
	{
		this.justPlayedPickup = true;
		yield return new WaitForSeconds(0.05f);
		this.justPlayedPickup = false;
		yield break;
	}

	public bool hasEmptySlotForItem(InvItem item)
	{
		return this.hasEmptySlotForItem(item, null);
	}

	public bool hasEmptySlotForItem(InvItem item, InvItem replacingItem)
	{
		bool flag = false;
		bool flag2 = false;
		if (item == null)
		{
			return false;
		}
		if (this.InvItemList != null)
		{
			if (item.stackable)
			{
				for (int i = 0; i < this.InvItemList.Count; i++)
				{
					if (this.InvItemList[i].invItemName == item.invItemName)
					{
						flag = true;
						flag2 = true;
						break;
					}
				}
			}
			if (item.stackableContents)
			{
				for (int j = 0; j < this.InvItemList.Count; j++)
				{
					if (this.InvItemList[j].invItemName == item.invItemName && this.InvItemList[j].contents[0] == item.contents[0])
					{
						flag = true;
						flag2 = true;
						break;
					}
				}
			}
			if (!flag)
			{
				for (int k = 0; k < this.InvItemList.Count; k++)
				{
					if (this.InvItemList[k].invItemName == null || this.InvItemList[k].invItemName == "")
					{
						flag2 = true;
						break;
					}
				}
			}
			if (flag2 && item.invItemName == "Money")
			{
				this.AddToMoneyCount(item);
			}
		}
		if (!flag2)
		{
			flag2 = this.QuestItemCheck(item.invItemName);
		}
		if (!flag2 && replacingItem != null && (replacingItem.invItemCount == 1 || replacingItem.hasCharges || replacingItem.itemType == "WeaponProjectile" || replacingItem.itemType == "WeaponMelee" || replacingItem.isArmor || replacingItem.isArmorHead))
		{
			flag2 = true;
		}
		return flag2;
	}

	public bool QuestItemCheck(string itemName)
	{
		for (int i = 0; i < this.gc.quests.mainQuestList.Count; i++)
		{
			Quest quest = this.gc.quests.mainQuestList[i];
			if (!quest.hasQuestGiver && quest.questTargetName1 == itemName && quest.questType != "FindBombs" && quest.questType != "MayorQuest")
			{
				return true;
			}
		}
		return false;
	}

	public bool hasEmptySlot()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].invItemName == null || this.InvItemList[i].invItemName == "")
			{
				return true;
			}
		}
		return false;
	}

	public bool hasEmptySlots(int numSlots)
	{
		int num = 0;
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].invItemName == null || this.InvItemList[i].invItemName == "")
			{
				num++;
			}
		}
		return num >= numSlots;
	}

	public bool isEmpty()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].invItemName != null && this.InvItemList[i].invItemName != "")
			{
				return false;
			}
		}
		return true;
	}

	public Item DropItem(int slotNum)
	{
		return this.DropItem(slotNum, false);
	}

	public Item DropItem(int slotNum, bool actionsAfterDrop)
	{
		return this.DropItem(this.InvItemList[slotNum]);
	}

	public Item DropItem(InvItem item)
	{
		return this.DropItem(item, false, Vector2.zero, false);
	}

	public Item DropItem(InvItem item, bool actionsAfterDrop)
	{
		return this.DropItem(item, actionsAfterDrop, Vector2.zero, false);
	}

	public Item DropItem(InvItem item, bool actionsAfterDrop, Vector2 teleportingItemLocation)
	{
		return this.DropItem(item, actionsAfterDrop, teleportingItemLocation, false);
	}

	public Item DropItem(InvItem item, bool actionsAfterDrop, Vector2 teleportingItemLocation, bool specialCaseDrop)
	{
		if (this.agent.localPlayer && !specialCaseDrop && !this.HasItem(item.invItemName))
		{
			return null;
		}
		Debug.Log("DropItem: " + item.invItemName);
		if (item.equipped && item.isWeapon)
		{
			this.UnequipWeapon();
		}
		if (item.equipped && item.isArmor)
		{
			this.UnequipArmor();
		}
		if (item.equipped && item.isArmorHead)
		{
			this.UnequipArmorHead();
		}
		if (this.agent.underBox && item.invItemName == "CardboardBox")
		{
			this.agent.statusEffects.ExitBox(false);
		}
		Item item2 = null;
		if (this.gc.serverPlayer)
		{
			Vector2 vector = this.tr.position;
			if (teleportingItemLocation != Vector2.zero)
			{
				vector = teleportingItemLocation;
			}
			Vector3 vector2 = new Vector3(vector.x + global::UnityEngine.Random.Range(0f, 0.08f), vector.y + global::UnityEngine.Random.Range(0f, 0.08f), this.tr.position.z);
			item2 = this.gc.spawnerMain.SpawnItem(vector2, item, actionsAfterDrop, base.GetComponent<Agent>());
			if (!actionsAfterDrop)
			{
				item2.SetCantPickUp(false);
			}
			if (teleportingItemLocation != Vector2.zero)
			{
				base.StartCoroutine(this.PlaySpawnSoundLate(item2));
				this.gc.spawnerMain.SpawnParticleEffect("Spawn", vector2, 0f);
			}
		}
		else
		{
			this.agent.objectMult.DropItem(item, 0, actionsAfterDrop, teleportingItemLocation);
		}
		item.autoSortToolbarSlot = -1;
		this.DestroyItem(item, false, true);
		this.MoneyCheck();
		if (this.gc.serverPlayer && item2.owner != null && item2.owner.isPlayer > 0 && item2.owner.localPlayer)
		{
			item2.owner.mainGUI.invInterface.justPressedAttackOnInterface = true;
		}
		if (this.gc.serverPlayer && teleportingItemLocation == Vector2.zero)
		{
			this.gc.audioHandler.Play(this.agent, "DropItem");
		}
		if (this.agent.copBotAccosting != -1 && teleportingItemLocation == Vector2.zero)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				if (this.gc.agentList[i].agentID == this.agent.copBotAccosting)
				{
					this.gc.agentList[i].agentSecurityBeams.DroppedItem(item, this.agent);
				}
			}
		}
		if (this.equippedWeapon != null && item.invItemName == this.equippedWeapon.invItemName)
		{
			this.EquipWeapon(this.fist);
		}
		return item2;
	}

	private IEnumerator PlaySpawnSoundLate(Item newItem)
	{
		yield return null;
		this.gc.audioHandler.Play(newItem, "Spawn");
		yield break;
	}

	public Item DropItemAmount(InvItem item, int amount)
	{
		return this.DropItemAmount(item, amount, false, Vector2.zero);
	}

	public Item DropItemAmount(InvItem item, int amount, bool actionsAfterDrop)
	{
		return this.DropItemAmount(item, amount, actionsAfterDrop, Vector2.zero);
	}

	public Item DropItemAmount(InvItem item, int amount, bool actionsAfterDrop, Vector2 teleportingItemLocation)
	{
		Item item2 = null;
		if (this.gc.serverPlayer)
		{
			Vector2 vector = this.tr.position;
			if (teleportingItemLocation != Vector2.zero)
			{
				vector = teleportingItemLocation;
			}
			Vector3 vector2 = new Vector3(vector.x + global::UnityEngine.Random.Range(0f, 0.08f), vector.y + global::UnityEngine.Random.Range(0f, 0.08f), this.tr.position.z);
			item2 = this.gc.spawnerMain.SpawnItem(vector2, item, actionsAfterDrop, base.GetComponent<Agent>());
			if (!actionsAfterDrop)
			{
				item2.SetCantPickUp(false);
			}
			InvItem invItem = new InvItem();
			invItem.invItemName = item.invItemName;
			invItem.invItemCount = amount;
			invItem.contents = item.contents;
			invItem.itemType = item.itemType;
			invItem.isWeapon = item.isWeapon;
			invItem.autoSortToolbarSlot = -1;
			invItem.SetupDetails(true);
			item2.invItem = invItem;
		}
		else
		{
			this.agent.objectMult.DropItem(item, amount, actionsAfterDrop, teleportingItemLocation);
		}
		this.SubtractFromItemCount(item, amount);
		if (this.gc.serverPlayer && item2.owner != null && item2.owner.isPlayer > 0 && item2.owner.localPlayer)
		{
			item2.owner.mainGUI.invInterface.justPressedAttackOnInterface = true;
		}
		if (this.gc.serverPlayer && teleportingItemLocation == Vector2.zero)
		{
			this.gc.audioHandler.Play(this.agent, "DropItem");
		}
		return item2;
	}

	public Item DropNewItem(InvItem item)
	{
		Item item2 = null;
		if (this.gc.serverPlayer)
		{
			Vector3 vector = new Vector3(this.tr.position.x + global::UnityEngine.Random.Range(0f, 0.08f), this.tr.position.y + global::UnityEngine.Random.Range(0f, 0.08f), this.tr.position.z);
			item2 = this.gc.spawnerMain.SpawnItem(vector, item);
			item2.owner = base.GetComponent<Agent>();
			item2.SetCantPickUp(false);
		}
		else
		{
			this.agent.objectMult.DropItem(item, 0, false, Vector2.zero);
		}
		item.autoSortToolbarSlot = -1;
		if (this.gc.serverPlayer)
		{
			if (item2.owner != null && item2.owner.isPlayer > 0 && item2.owner.localPlayer)
			{
				item2.owner.mainGUI.invInterface.justPressedAttackOnInterface = true;
			}
			if (!this.gc.loadCompleteEarly)
			{
				this.DropItemAtStart(item2);
			}
		}
		return item2;
	}

	public void DropItemAtStart(Item myItem)
	{
		base.StartCoroutine(this.DropItemAtStart2(myItem));
	}

	private IEnumerator DropItemAtStart2(Item myItem)
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		if (this.gc.streamingWorld)
		{
			while (!this.agent.streamingChunkLoaded)
			{
				yield return null;
			}
		}
		myItem.tr.position = this.agent.tr.position;
		yield break;
	}

	public void GiveItem(InvItem myItem, Agent otherAgent)
	{
		if (!this.gc.serverPlayer)
		{
			this.agent.objectMult.GiveItem(myItem, otherAgent);
		}
		InvItem invItem = null;
		if (myItem.equipped && myItem.isWeapon)
		{
			this.UnequipWeapon();
		}
		if (myItem.equipped && myItem.isArmor)
		{
			this.UnequipArmor();
		}
		if (myItem.equipped && myItem.isArmorHead)
		{
			this.UnequipArmorHead();
		}
		if (this.agent.underBox && myItem.invItemName == "CardboardBox")
		{
			this.agent.statusEffects.ExitBox(false);
		}
		if (myItem.invItemName == "Syringe")
		{
			this.agent.statusEffects.IdentifySyringe(myItem.contents[0]);
		}
		if (myItem.invItemName == "Cocktail" && otherAgent.employer != this.agent)
		{
			if (this.gc.serverPlayer)
			{
				myItem.addStatusEffectFromContents(otherAgent, this.agent);
				this.gc.audioHandler.Play(otherAgent, "UseDrink");
			}
			this.agent.statusEffects.IdentifySyringe(myItem.contents[0]);
			this.SubtractFromItemCount(myItem, 1);
			this.agent.mainGUI.HideInventory();
		}
		else if (myItem.itemType != "WeaponProjectile" && myItem.itemType != "WeaponMelee" && !myItem.isArmor && !myItem.isArmorHead && !myItem.hasCharges && (myItem.stackable || myItem.stackableContents))
		{
			if (this.gc.serverPlayer)
			{
				invItem = otherAgent.inventory.AddItem(myItem.invItemName, 1, myItem.contents, myItem.chunks, myItem.sectors, -1, true, false, 0, myItem.itemNetID, false, "", false, 0, false, 0, 0, -1, 0, 0, false);
			}
			if (invItem != null)
			{
				invItem.autoSortToolbarSlot = -1;
			}
			this.SubtractFromItemCount(myItem, 1);
		}
		else
		{
			if (this.gc.serverPlayer)
			{
				invItem = otherAgent.inventory.AddItem(myItem);
			}
			this.DestroyItem(myItem);
		}
		this.MoneyCheck();
		if ((otherAgent.employer == this.agent || otherAgent.previousEmployer == this.agent || otherAgent.formerEmployer == this.agent || otherAgent.mindControlAgent == this.agent) && this.gc.serverPlayer)
		{
			bool flag = true;
			if (myItem.isWeapon && myItem.invItemName != otherAgent.inventory.equippedWeapon.invItemName)
			{
				otherAgent.inventory.ChooseWeapon();
			}
			else if (myItem.isArmor && myItem.invItemName != otherAgent.inventory.equippedArmor.invItemName)
			{
				otherAgent.inventory.ChooseArmor();
			}
			else if (myItem.isArmorHead && myItem.invItemName != otherAgent.inventory.equippedArmorHead.invItemName)
			{
				otherAgent.inventory.ChooseArmorHead();
			}
			else if (myItem.itemType == "Food" || myItem.itemType == "Consumable")
			{
				invItem.UseItem();
			}
			else
			{
				for (int i = 0; i < this.gc.soundHelperList.Count; i++)
				{
					if ((this.gc.soundHelperList[i].clipName == "EquipWeapon" || this.gc.soundHelperList[i].clipName == "EquipArmor") && this.gc.soundHelperList[i].clipTicks == 0)
					{
						flag = false;
					}
				}
				if (flag && !this.justPlayedPickup)
				{
					this.PlayPickupSound(this.agent, myItem);
					base.StartCoroutine(this.JustPlayedPickupTimer());
				}
			}
			if (flag)
			{
				this.PlayPickupSound(this.agent, myItem);
			}
		}
	}

	public void SubtractFromItemCount(int slotNum, int amount)
	{
		this.SubtractFromItemCount(slotNum, amount, true);
	}

	public void SubtractFromItemCount(int slotNum, int amount, bool toolbarMove)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		this.InvItemList[slotNum].invItemCount = this.InvItemList[slotNum].invItemCount - amount;
		if (this.InvItemList[slotNum].invItemCount < 1)
		{
			try
			{
				if (this.InvItemList[slotNum].equipped && this.InvItemList[slotNum].isWeapon)
				{
					this.UnequipWeapon();
					this.SpecificWeaponsOut(this.InvItemList[slotNum]);
				}
				if (this.InvItemList[slotNum].equipped && this.InvItemList[slotNum].isArmor)
				{
					this.UnequipArmor();
				}
				if (this.InvItemList[slotNum].equipped && this.InvItemList[slotNum].isArmorHead)
				{
					this.UnequipArmorHead();
				}
				if (this.agent.underBox && this.InvItemList[slotNum].invItemName == "CardboardBox")
				{
					this.agent.statusEffects.ExitBox(false);
				}
			}
			catch
			{
				Debug.LogError("Error in SubtractFromItemCount 1: " + this.InvItemList[slotNum].invItemName);
			}
			this.DestroyItem(slotNum, toolbarMove);
			this.MoneyCheck();
		}
	}

	public void SubtractFromItemCount(InvItem invItem, int amount)
	{
		this.SubtractFromItemCount(invItem, amount, true);
	}

	public void SubtractFromItemCount(InvItem invItem, int amount, bool toolbarMove)
	{
		if (invItem != null && invItem != this.fist)
		{
			this.gc.mainGUI.invInterface.DirtySlots();
			invItem.invItemCount -= amount;
			if (invItem.equipped && invItem.invItemName == "WaterPistol")
			{
				this.UnequipWeapon();
				this.SpecificWeaponsOut(invItem);
			}
			if (invItem.invItemCount < 1)
			{
				try
				{
					if (invItem.equipped && invItem.isWeapon)
					{
						this.UnequipWeapon();
					}
					if (invItem.equipped && invItem.isArmor)
					{
						this.UnequipArmor();
					}
					if (invItem.equipped && invItem.isArmorHead)
					{
						this.UnequipArmorHead();
					}
					if (this.agent != null && this.agent.underBox && invItem.invItemName == "CardboardBox")
					{
						this.agent.statusEffects.ExitBox(false);
					}
				}
				catch
				{
					Debug.LogError("Error in SubtractFromItemCount 2: " + invItem.invItemName);
				}
				this.DestroyItem(invItem, toolbarMove);
				this.MoneyCheck();
			}
		}
	}

	public void SpecificWeaponsOut(InvItem myItem)
	{
		string invItemName = myItem.invItemName;
		if (invItemName != null)
		{
			if (invItemName == "WaterPistol")
			{
				myItem.contents.Clear();
				myItem.itemType = "Combine";
				myItem.isWeapon = false;
				return;
			}
			if (invItemName == "FireExtinguisher")
			{
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.objectAgent)
					{
						bool flag = false;
						if (agent.hasObjectAgentFire)
						{
							flag = true;
						}
						else if (agent.assignedObjectReal.ora.onFire)
						{
							flag = true;
						}
						if (flag)
						{
							this.agent.relationships.SetRel(agent, "Neutral");
							this.agent.relationships.SetRelHate(agent, 0);
						}
					}
				}
				return;
			}
			if (!(invItemName == "WaterCannon"))
			{
				return;
			}
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent2 = this.gc.agentList[j];
				if (agent2.objectAgent)
				{
					bool flag2 = false;
					if (agent2.hasObjectAgentFire)
					{
						flag2 = true;
					}
					else if (agent2.assignedObjectReal.ora.onFire)
					{
						flag2 = true;
					}
					if (flag2)
					{
						this.agent.relationships.SetRel(agent2, "Neutral");
						this.agent.relationships.SetRelHate(agent2, 0);
					}
				}
			}
		}
	}

	public InvItem StealItem(bool playerStealing, bool testing)
	{
		InvItem invItem = null;
		List<InvItem> list = new List<InvItem>();
		string text = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		foreach (InvItem invItem2 in this.InvItemList)
		{
			if (!(invItem2.invItemName == "WaterPistol") && (!invItem2.isWeapon || (this.agent.isPlayer != 0 && !invItem2.equipped)) && ((!invItem2.isArmor && !(invItem2.invItemName == "SlaveHelmet")) || (this.agent.isPlayer != 0 && !invItem2.equipped) || !(invItem2.invItemName != "MayorBadge")) && !invItem2.CharacterExclusiveSpecificCharacter(this.agent) && !invItem2.CantDrop(this.agent) && (this.agent.isPlayer == 0 || playerStealing || !invItem2.thiefCantSteal))
			{
				if (invItem2.invItemName == "MayorBadge")
				{
					if (playerStealing)
					{
						flag4 = true;
					}
				}
				else if (invItem2.questItem)
				{
					if (playerStealing)
					{
						text = invItem2.invItemName;
					}
				}
				else if (invItem2.invItemName == "SafeCombination")
				{
					if (playerStealing)
					{
						flag = true;
					}
				}
				else if (invItem2.invItemName == "Key")
				{
					if (playerStealing)
					{
						flag2 = true;
					}
				}
				else if (invItem2.isArmorHead && invItem2.equipped)
				{
					if (invItem2.invItemName != "SlaveHelmet" && invItem2.invItemName != "GasMask" && playerStealing)
					{
						flag3 = true;
					}
				}
				else if (invItem2.invItemName != "" && invItem2.invItemName != null)
				{
					list.Add(invItem2);
				}
			}
		}
		if (text != null)
		{
			invItem = this.FindItem(text);
		}
		else if (flag4)
		{
			invItem = this.FindItem("MayorBadge");
		}
		else if (flag)
		{
			invItem = this.FindItem("SafeCombination");
		}
		else if (flag2)
		{
			invItem = this.FindItem("Key");
		}
		else if (flag3)
		{
			invItem = this.equippedArmorHead;
		}
		else if (list.Count > 0)
		{
			if (list.Count > 1)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].invItemName == "Money")
					{
						list.Remove(list[i]);
						break;
					}
				}
			}
			string invItemName = list[global::UnityEngine.Random.Range(0, list.Count)].invItemName;
			invItem = this.FindItem(invItemName);
		}
		if (!testing)
		{
			this.agent.MustStopOperating();
		}
		return invItem;
	}

	public void DepleteArmor(string armorType, int amount)
	{
		InvItem invItem = null;
		if (armorType == "Normal")
		{
			invItem = this.equippedArmor;
		}
		else if (armorType == "Head")
		{
			invItem = this.equippedArmorHead;
		}
		this.gc.mainGUI.invInterface.DirtySlots();
		invItem.invItemCount -= amount;
		if (invItem.invItemCount <= 0)
		{
			string invItemName = invItem.invItemName;
			invItem.invItemCount = 0;
			if (armorType == "Normal")
			{
				if (invItem.canFix)
				{
					this.UnequipArmor();
				}
				else
				{
					this.DestroyItem(invItem);
				}
			}
			else if (armorType == "Head")
			{
				if (invItem.canFix)
				{
					this.UnequipArmorHead();
				}
				else
				{
					this.DestroyItem(invItem);
				}
			}
			this.gc.audioHandler.Play(this.agent, "ArmorBreak");
			this.gc.spawnerMain.SpawnStatusText(this.agent, "OutOfArmor", invItem.invItemName, "Item");
			if (!this.gc.serverPlayer && this.agent.isPlayer > 0)
			{
				this.agent.objectMultPlayfield.SpawnStatusText("OutOfArmor", invItem.invItemName, "Item", this.agent.objectNetID, "", "");
			}
			if (armorType == "Normal")
			{
				this.ChooseArmor(invItemName);
				return;
			}
			if (armorType == "Head")
			{
				this.ChooseArmorHead(invItemName);
			}
		}
	}

	public void DepleteMelee(int amount)
	{
		this.DepleteMelee(amount, this.equippedWeapon);
	}

	public void DepleteMelee(int amount, InvItem myMelee)
	{
		if (this.gc.challenges.Contains("InfiniteMeleeDurability"))
		{
			return;
		}
		if (myMelee.invItemName != "Fist" && myMelee.invItemName != "ChloroformHankie" && myMelee.invItemName != "StealingGlove" && myMelee.invItemName != "Handcuffs" && !this.agent.melee.depletedDuringThisAttack && myMelee.itemType == "WeaponMelee" && myMelee.invItemCount != 0)
		{
			if (!this.gc.serverPlayer && this.agent.isPlayer == 0 && this.agent.combat.clientBattle)
			{
				this.gc.playerAgent.objectMult.CallCmdDepleteMelee(this.agent.objectNetID, amount);
			}
			float num = (float)amount;
			if (this.agent.statusEffects.hasTrait("MeleeLastLonger2"))
			{
				num *= 0.3f;
			}
			else if (this.agent.statusEffects.hasTrait("MeleeLastLonger"))
			{
				num *= 0.6f;
			}
			if (this.agent.statusEffects.hasStatusEffect("Giant"))
			{
				num /= 4f;
			}
			amount = (int)num;
			this.gc.mainGUI.invInterface.DirtySlots();
			myMelee.invItemCount -= amount;
			this.agent.melee.depletedDuringThisAttack = true;
			this.agent.melee.depletedDuringThisAttackAmount = amount;
			if (myMelee.invItemCount <= 0)
			{
				myMelee.invItemCount = 0;
				this.gc.audioHandler.Play(this.agent, "MeleeWeaponBreak");
				this.gc.spawnerMain.SpawnStatusText(this.agent, "OutOfAmmo", myMelee.invItemName, "Item");
				if (!this.gc.serverPlayer && this.agent.isPlayer > 0)
				{
					this.agent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", myMelee.invItemName, "Item", this.agent.objectNetID, "", "");
				}
				this.DestroyItem(myMelee);
				if (myMelee.canFix)
				{
					this.ChooseWeapon();
				}
				else
				{
					this.ChooseWeapon();
					this.DestroyItem(myMelee);
				}
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.OutOfMelee();
				}
			}
		}
	}

	public void RechargeItem(InvItem myItem, bool restartCount)
	{
		if (!myItem.rechargingItem)
		{
			myItem.rechargingItem = true;
			if (restartCount)
			{
				myItem.invItemCount = myItem.rechargeAmount;
			}
			base.StartCoroutine(this.RechargeItem2(myItem));
		}
	}

	private IEnumerator RechargeItem2(InvItem myItem)
	{
		do
		{
			if (myItem.invItemCount > 1)
			{
				yield return new WaitForSeconds(1f);
				if ((this.InvItemList.Contains(myItem) || this.agent.mainGUI.invInterface.draggedInvItem == myItem) && !this.agent.dead && !this.agent.FellInHole() && !this.agent.teleporting && !this.agent.KnockedOut() && this.gc.loadComplete && !this.agent.finishedLevel && !this.agent.finishedLevelImmediate && !this.agent.finishedLevelRealMult && myItem.invItemCount > 1 && (this.InvItemList.Contains(myItem) || this.agent.mainGUI.invInterface.draggedInvItem == myItem))
				{
					this.gc.mainGUI.invInterface.DirtySlots();
					myItem.invItemCount--;
					if (myItem.invItemCount == 1)
					{
						this.agent.statusEffects.CreateBuffText("Recharged", this.agent.objectNetID);
						this.gc.audioHandler.Play(this.agent, "Recharge");
					}
				}
			}
		}
		while (myItem.invItemCount > 1 && (this.InvItemList.Contains(myItem) || this.agent.mainGUI.invInterface.draggedInvItem == myItem));
		myItem.rechargingItem = false;
		yield break;
	}

	public void RechargeItemInverse(InvItem myItem, bool restartCount)
	{
		if (this.rechargeItemInverseCoroutine != null)
		{
			base.StopCoroutine(this.rechargeItemInverseCoroutine);
			this.rechargeItemInverseCoroutine = null;
			myItem.rechargingItem = false;
		}
		if (!myItem.rechargingItem)
		{
			myItem.rechargingItem = true;
			if (restartCount)
			{
				myItem.invItemCount = myItem.rechargeAmount;
			}
			this.rechargeItemInverseCoroutine = base.StartCoroutine(this.RechargeItemInverse2(myItem));
		}
	}

	private IEnumerator RechargeItemInverse2(InvItem myItem)
	{
		yield return new WaitForSeconds(2f);
		do
		{
			if (myItem.invItemCount < myItem.rechargeAmountInverse)
			{
				yield return new WaitForSeconds(0.25f);
				if (!this.agent.dead && !this.agent.FellInHole() && !this.agent.teleporting && !this.agent.KnockedOut() && this.gc.loadComplete && !this.agent.finishedLevel && !this.agent.finishedLevelImmediate && !this.agent.finishedLevelRealMult && myItem.invItemCount < myItem.rechargeAmountInverse && (this.InvItemList.Contains(myItem) || this.agent.mainGUI.invInterface.draggedInvItem == myItem))
				{
					this.gc.mainGUI.invInterface.DirtySlots();
					myItem.invItemCount++;
				}
			}
		}
		while (myItem.invItemCount < myItem.rechargeAmountInverse && (this.InvItemList.Contains(myItem) || this.agent.mainGUI.invInterface.draggedInvItem == myItem));
		myItem.rechargingItem = false;
		yield break;
	}

	public void RechargeItemsFully()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			InvItem invItem = this.InvItemList[i];
			if (invItem.rechargingItem)
			{
				invItem.invItemCount = 1;
				invItem.rechargingItem = false;
			}
		}
	}

	public IEnumerator ChooseWeaponAfterMeleeAttack()
	{
		do
		{
			yield return null;
		}
		while (this.agent.melee.attackAnimPlaying);
		InvItem invItem = this.equippedWeapon;
		if (invItem.canFix)
		{
			this.ChooseWeapon();
		}
		else
		{
			this.ChooseWeapon();
			this.DestroyItem(invItem);
		}
		yield break;
	}

	public void ThrowItem(InvItem item, bool gamepadChanges)
	{
		if (item.equipped && item.isWeapon)
		{
			this.UnequipWeapon();
		}
		if (item.equipped && item.isArmor)
		{
			this.UnequipArmor();
		}
		if (item.equipped && item.isArmorHead)
		{
			this.UnequipArmorHead();
		}
		this.agent.agentHitboxScript.prevDir = "X";
		this.agent.agentHitboxScript.MustRefresh();
		Item item2;
		if (gamepadChanges)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = item.invItemName;
			invItem.invItemCount = 1;
			invItem.contents = item.contents;
			invItem.itemType = item.itemType;
			invItem.isWeapon = item.isWeapon;
			invItem.autoSortToolbarSlot = -1;
			invItem.SetupDetails(true);
			this.SubtractFromItemCount(this.agent.mainGUI.invInterface.thrownItem, 1);
			item2 = this.gc.spawnerMain.SpawnItem(this.tr.position, invItem);
		}
		else
		{
			item2 = this.gc.spawnerMain.SpawnItem(this.tr.position, item);
		}
		this.MoneyCheck();
		item2.owner = base.GetComponent<Agent>();
		item2.thrower = item2.owner;
		item2.beingThrown = true;
		item2.throwerReal = item2.owner;
		item2.canHitOwner = false;
		item2.go.layer = 19;
		item2.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
		Movement component = item2.GetComponent<Movement>();
		if (this.agent.isPlayer > 0)
		{
			if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
			{
				component.RotateToMouse(this.agent.agentCamera.actualCamera);
			}
			else
			{
				component.RotateToObjectOffset(this.agent.target.gameObject);
			}
		}
		else if (this.agent.opponent != null)
		{
			component.RotateToObject(this.agent.opponent.go);
		}
		float num;
		if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
		{
			num = component.GetDistanceMouse(this.go, this.agent.agentCamera.actualCamera);
		}
		else
		{
			num = Vector2.Distance(this.tr.position, this.agent.targetImage.transform.position);
		}
		Physics2D.IgnoreCollision(item2.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), this.agent.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), true);
		Physics2D.IgnoreCollision(item2.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), this.agent.tr.Find("AgentItemCollider").GetComponent<BoxCollider2D>().GetComponent<Collider2D>(), true);
		component.Throw(num);
		this.agent.melee.Throw();
		if (this.agent.isPlayer > 0)
		{
			this.agent.interactionHelper.justThrewItem = true;
		}
		if (item.itemType == "WeaponThrown")
		{
			item2.ThrowAsWeapon();
		}
	}

	public Item ThrowWeapon(bool gamepadChanges, bool specialAbility, float clientDist, string thrownItemName)
	{
		InvItem invItem = null;
		bool flag = false;
		if (specialAbility)
		{
			invItem = this.equippedSpecialAbility;
		}
		else
		{
			invItem = this.equippedWeapon;
		}
		if (gamepadChanges)
		{
			new InvItem
			{
				invItemName = invItem.invItemName,
				invItemCount = 1,
				contents = invItem.contents,
				itemType = invItem.itemType,
				isWeapon = invItem.isWeapon,
				autoSortToolbarSlot = -1
			}.SetupDetails(true);
		}
		Item item = null;
		int num = 0;
		if (this.gc.serverPlayer)
		{
			if (thrownItemName != "")
			{
				InvItem invItem2 = new InvItem();
				invItem2.invItemName = thrownItemName;
				invItem2.invItemCount = 1;
				invItem2.SetupDetails(true);
				try
				{
					item = this.gc.spawnerMain.SpawnItemWeapon(this.tr.position, invItem2, this.agent.hoistingObject, base.GetComponent<Agent>());
					num = invItem2.throwDistance;
					goto IL_01E3;
				}
				catch
				{
					Debug.LogError("ThrowWeapon Safeguard 3");
					this.EquipWeapon(this.fist, false);
					return null;
				}
			}
			if (invItem.invItemName == "TossItem" && this.agent.hoistingObject == null)
			{
				Debug.LogError("ThrowWeapon Safeguard 1");
				try
				{
					if (item != null)
					{
						item.DestroyMe();
					}
				}
				catch
				{
				}
				this.agent.isHoisting = false;
				this.EquipWeapon(this.fist, false);
				return null;
			}
			try
			{
				item = this.gc.spawnerMain.SpawnItemWeapon(this.tr.position, invItem, this.agent.hoistingObject, base.GetComponent<Agent>());
				num = invItem.throwDistance;
			}
			catch
			{
				Debug.LogError("ThrowWeapon Safeguard 4");
				try
				{
					if (item != null)
					{
						item.DestroyMe();
					}
				}
				catch
				{
				}
				this.agent.hoistingObject = null;
				this.agent.isHoisting = false;
				this.EquipWeapon(this.fist, false);
				return null;
			}
			IL_01E3:
			try
			{
				item.thrower = item.owner;
				item.beingThrown = true;
				item.throwerReal = item.owner;
				item.canHitOwner = false;
				item.go.layer = 19;
				item.rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
			}
			catch
			{
				Debug.LogError("ThrowWeapon Safeguard 5");
				try
				{
					if (item != null)
					{
						item.DestroyMe();
					}
				}
				catch
				{
				}
				this.agent.hoistingObject = null;
				this.agent.isHoisting = false;
				this.EquipWeapon(this.fist, false);
				return null;
			}
		}
		bool flag2 = false;
		bool flag3 = false;
		if (invItem.invItemCount <= 1)
		{
			if (invItem.invItemName != "TossItem")
			{
				this.gc.spawnerMain.SpawnStatusText(this.agent, "OutOfAmmo", invItem.invItemName, "Item");
				if (this.gc.serverPlayer && this.agent.arsonist && invItem.invItemName == "MolotovCocktail" && this.agent.isPlayer == 0)
				{
					if (this.agent.nonQuestObjectMarker != null)
					{
						global::UnityEngine.Object.Destroy(this.agent.nonQuestObjectMarker.gameObject);
					}
					if (this.gc.multiplayerMode)
					{
						this.gc.playerAgent.objectMult.CallRpcDestroyQuestMarker(this.agent.objectNetID);
					}
				}
				if (!this.gc.serverPlayer && this.agent.isPlayer > 0)
				{
					this.agent.objectMultPlayfield.SpawnStatusText("OutOfAmmo", invItem.invItemName, "Item", this.agent.objectNetID, "", "");
				}
				this.SubtractFromItemCount(invItem, 1);
				flag = true;
				goto IL_0533;
			}
			try
			{
				flag3 = true;
				flag2 = true;
				if (this.gc.serverPlayer)
				{
					item.itemObject = this.agent.hoistingObject;
					item.hasItemObject = true;
					item.mouseable = false;
				}
				this.agent.hoistingObject = null;
				this.agent.isHoisting = false;
				this.agent.agentHitboxScript.heldItem2Renderer.sharedMaterial = this.gc.spawnerMain.itemsMaterial;
				this.agent.agentHitboxScript.heldItem2.SetSprite(this.gc.spawnerMain.itemSprites, this.agent.melee.meleeSprite.GetSpriteIdByName(invItem.spriteName));
				if (invItem.particleSystem != null && this.gc.serverPlayer)
				{
					Vector3 localPosition = invItem.particleSystem.transform.localPosition;
					invItem.particleSystem.transform.SetParent(item.transform);
					invItem.particleSystem.transform.localPosition = localPosition;
					invItem.particleSystem.transform.localEulerAngles = Vector3.zero;
				}
				goto IL_0533;
			}
			catch
			{
				Debug.LogError("ThrowWeapon Safeguard 6");
				try
				{
					if (item != null)
					{
						item.DestroyMe();
					}
				}
				catch
				{
				}
				this.agent.hoistingObject = null;
				this.agent.isHoisting = false;
				this.EquipWeapon(this.fist, false);
				return null;
			}
		}
		if (invItem.invItemName != "TossItem")
		{
			this.SubtractFromItemCount(invItem, 1);
			flag = true;
		}
		IL_0533:
		if (this.gc.serverPlayer)
		{
			Movement component = item.GetComponent<Movement>();
			float num2;
			if (this.agent.isPlayer > 0 && !this.agent.localPlayer)
			{
				component.RotateToPositionOffsetTr(this.agent.melee.attackPosition);
				num2 = clientDist;
			}
			else
			{
				if (this.agent.isPlayer > 0)
				{
					if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
					{
						component.RotateToMouseTr(this.agent.agentCamera.actualCamera);
					}
					else if (this.agent.target.AttackTowardTarget())
					{
						item.transform.rotation = Quaternion.Euler(0f, 0f, this.agent.target.transform.eulerAngles.z);
					}
					else
					{
						item.transform.rotation = Quaternion.Euler(0f, 0f, this.agent.gun.FindWeaponAngleGamepad() - 90f);
					}
				}
				else if (this.agent.opponent != null)
				{
					component.RotateToObjectOffsetTr(this.agent.opponent.go);
				}
				else if (this.agent.oma.mindControlled)
				{
					component.transform.rotation = Quaternion.Euler(0f, 0f, this.agent.tr.eulerAngles.z - 90f);
				}
				if (this.agent.controllerType == "Keyboard" && !this.gc.sessionDataBig.trackpadMode)
				{
					num2 = component.GetDistanceMouse(this.go, this.agent.agentCamera.actualCamera);
				}
				else if (this.agent.isPlayer > 0)
				{
					if (this.agent.target.AttackTowardTarget())
					{
						num2 = Vector2.Distance(this.tr.position, this.agent.targetImage.transform.position);
					}
					else
					{
						num2 = (float)num;
					}
				}
				else if (this.agent.opponent != null)
				{
					num2 = Vector2.Distance(this.agent.tr.position, this.agent.opponent.tr.position) + 2f;
				}
				else
				{
					num2 = (float)num;
				}
			}
			if (num2 > (float)num)
			{
				num2 = (float)num;
			}
			if (flag3 || invItem.throwExtraDist)
			{
				num2 += 3f;
			}
			Physics2D.IgnoreCollision(item.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), this.agent.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), true);
			Physics2D.IgnoreCollision(item.GetComponent<CircleCollider2D>().GetComponent<Collider2D>(), this.agent.tr.Find("AgentItemCollider").GetComponent<BoxCollider2D>().GetComponent<Collider2D>(), true);
			component.Throw(num2);
		}
		this.agent.melee.Throw(flag, invItem);
		if (flag2)
		{
			this.lastEquippedWeapon.equipped = false;
			this.EquipWeapon(this.lastEquippedWeapon, false);
			if (this.equippedWeapon.invItemName == "TossItem")
			{
				Debug.LogError("ThrowWeapon Safeguard 2");
				this.EquipWeapon(this.fist, false);
			}
		}
		return item;
	}

	public void DestroyItem(int slotNum)
	{
		this.DestroyItem(slotNum, true);
	}

	public void DestroyItem(int slotNum, bool toolbarMove)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		InvItem invItem = this.InvItemList[slotNum];
		try
		{
			if (invItem.equipped && invItem.isWeapon)
			{
				this.UnequipWeapon();
			}
			if (invItem.equipped && invItem.isArmor)
			{
				this.UnequipArmor();
			}
			if (invItem.equipped && invItem.isArmorHead)
			{
				this.UnequipArmorHead();
			}
			if (this.lastEquippedWeapon == invItem)
			{
				this.lastEquippedWeapon = this.fist;
				this.lastEquippedWeaponType = this.fist.itemType;
			}
		}
		catch
		{
			Debug.LogError("Error in DestroyItem 1");
		}
		if (this.agent != null && this.agent.underBox && invItem.invItemName == "CardboardBox")
		{
			this.agent.statusEffects.ExitBox(false);
		}
		if (invItem.invItemName == "Key")
		{
			this.agent.oma.hasKey = false;
		}
		if (invItem.invItemName == "SafeCombination")
		{
			this.agent.oma.hasSafeCombination = false;
		}
		if (invItem.invItemName == "MayorBadge")
		{
			this.agent.oma.hasMayorBadge = false;
		}
		if (invItem.invItemName == "PropertyDeed")
		{
			this.hasPropertyDeed = false;
		}
		this.InvItemList[slotNum] = new InvItem();
		this.UpdateWeaponList();
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.objectReal != null)
		{
			if (slotNum == 0)
			{
				this.objectReal.ora.NetworkchestItem1 = "";
			}
			else if (slotNum == 1)
			{
				this.objectReal.ora.NetworkchestItem2 = "";
			}
			else if (slotNum == 2)
			{
				this.objectReal.ora.NetworkchestItem3 = "";
			}
		}
		if (toolbarMove && slotNum >= this.playerInvSlots && slotNum < this.playerInvSlots + this.toolbarSlots)
		{
			for (int i = 0; i < this.playerInvSlots; i++)
			{
				if (this.InvItemList[i].goesInToolbar)
				{
					this.MoveItemToToolbar(i);
					break;
				}
			}
		}
		this.MoneyCheck();
		if (this.gc.streamingWorld)
		{
			if (this.objectReal != null)
			{
				this.objectReal.modifiedChestStreaming = true;
				return;
			}
			if (this.agent != null)
			{
				this.agent.modifiedChestStreaming = true;
			}
		}
	}

	public void DestroyItem(InvItem item)
	{
		this.DestroyItem(item, true, false);
	}

	public void DestroyItem(InvItem item, bool toolbarMove)
	{
		this.DestroyItem(item, toolbarMove, false);
	}

	public void DestroyItem(InvItem item, bool toolbarMove, bool droppingItem)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		if (item == null)
		{
			return;
		}
		try
		{
			if (item.equipped && item.isWeapon)
			{
				this.UnequipWeapon();
			}
			if (item.equipped && item.isArmor)
			{
				this.UnequipArmor();
			}
			if (item.equipped && item.isArmorHead)
			{
				this.UnequipArmorHead();
			}
			if (this.lastEquippedWeapon == item)
			{
				this.lastEquippedWeapon = this.fist;
				this.lastEquippedWeaponType = this.fist.itemType;
			}
		}
		catch
		{
			Debug.LogError("Error in DestroyItem 2");
		}
		if (this.agent != null && this.agent.underBox && item.invItemName == "CardboardBox")
		{
			this.agent.statusEffects.ExitBox(false);
		}
		if (item.invItemName == "Key" && this.agent != null)
		{
			this.agent.oma.hasKey = false;
		}
		if (item.invItemName == "SafeCombination" && this.agent != null)
		{
			this.agent.oma.hasSafeCombination = false;
		}
		if (item.invItemName == "MayorBadge")
		{
			this.agent.oma.hasMayorBadge = false;
		}
		if (item.questItem && this.agent != null)
		{
			this.agent.oma.hasQuestItem = false;
		}
		if (item.invItemName == "PropertyDeed")
		{
			this.hasPropertyDeed = false;
		}
		int num = 0;
		bool flag = false;
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i] == item)
			{
				this.InvItemList[i] = new InvItem();
				this.UpdateWeaponList();
				num = i;
				break;
			}
		}
		if (this.tempSlot == item)
		{
			this.tempSlot = new InvItem();
			flag = true;
		}
		List<InvItem> list;
		if (this.agent != null)
		{
			if (InvSlot.autoSort && this.agent.isPlayer > 0)
			{
				list = this.sortedItemList;
			}
			else
			{
				list = this.InvItemList;
			}
		}
		else
		{
			list = this.InvItemList;
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.objectReal != null)
		{
			if (num == 0)
			{
				this.objectReal.ora.NetworkchestItem1 = "";
			}
			else if (num == 1)
			{
				this.objectReal.ora.NetworkchestItem2 = "";
			}
			else if (num == 2)
			{
				this.objectReal.ora.NetworkchestItem3 = "";
			}
		}
		if (toolbarMove && !flag && num >= this.playerInvSlots && num < this.playerInvSlots + this.toolbarSlots)
		{
			for (int j = 0; j < this.playerInvSlots; j++)
			{
				if (list[j].goesInToolbar)
				{
					this.MoveItemToToolbar(j);
					break;
				}
			}
		}
		this.MoneyCheck();
		if (this.gc.multiplayer && !droppingItem && base.CompareTag("Agent"))
		{
			this.agent.objectMult.DestroyInvItem(item);
		}
		this.failsafeItemList.Remove(item);
		if (this.gc.streamingWorld)
		{
			if (this.objectReal != null)
			{
				this.objectReal.modifiedChestStreaming = true;
				return;
			}
			if (this.agent != null)
			{
				this.agent.modifiedChestStreaming = true;
			}
		}
	}

	public void DestroyAllItems()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			this.InvItemList[i] = new InvItem();
			this.UpdateWeaponList();
		}
		this.failsafeItemList.Clear();
		if (this.gc.streamingWorld)
		{
			if (this.objectReal != null)
			{
				this.objectReal.modifiedChestStreaming = true;
				return;
			}
			if (this.agent != null)
			{
				this.agent.modifiedChestStreaming = true;
			}
		}
	}

	public void ReplaceItem(InvItem item, int slotNum)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		this.InvItemList[slotNum] = item;
		this.InvItemList[slotNum].agent = this.agent;
		this.InvItemList[slotNum].database = this;
	}

	public void ChangeItemCount(InvItem item, int countChange)
	{
		item.invItemCount += countChange;
		if (item.invItemCount <= 0)
		{
			this.DestroyItem(item);
		}
	}

	public void EquipWeapon(InvItem item)
	{
		this.EquipWeapon(item, true);
	}

	public void EquipWeapon(InvItem item, bool sfx)
	{
		if (this.gc.mainGUI.invInterface != null)
		{
			this.gc.mainGUI.invInterface.DirtySlots();
		}
		if (item == null)
		{
			item = this.fist;
		}
		if (item.invItemName == "Fist")
		{
			bool flag = true;
			for (int i = 0; i < this.gc.soundHelperList.Count; i++)
			{
				if (this.gc.soundHelperList[i].clipName == "AmmoOut" && this.gc.soundHelperList[i].clipTicks == 0)
				{
					flag = false;
				}
			}
			if (flag && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats && !this.dontPlayPickupSound)
			{
				this.gc.audioHandler.Play(this.agent, "EquipWeapon");
			}
		}
		if (this.DetermineIfCanUseWeapon(item))
		{
			if (!item.equipped && item.invItemCount > 0)
			{
				this.UnequipWeapon(sfx, true);
				item.equipped = true;
				base.StartCoroutine(this.EnsureEquippedWeapon());
				this.equippedWeapon = item;
				if (this.gc.serverPlayer)
				{
					this.agent.oma.NetworkequippedWeapon = item.invItemName;
				}
				bool flag2 = true;
				for (int j = 0; j < this.gc.soundHelperList.Count; j++)
				{
					if (this.gc.soundHelperList[j].clipName == "AmmoOut" && this.gc.soundHelperList[j].clipTicks == 0)
					{
						flag2 = false;
					}
				}
				if (flag2 && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats && !this.dontPlayPickupSound)
				{
					this.gc.audioHandler.Play(this.agent, "EquipWeapon");
				}
				if (this.equippedWeapon != this.fist)
				{
					this.fist.equipped = false;
				}
				base.StartCoroutine(this.EquipItemAnim(item));
				if (item.invItemName != "TossItem")
				{
					this.lastEquippedWeapon = item;
					this.lastEquippedWeaponType = item.itemType;
				}
				if (this.gc.multiplayerMode)
				{
					this.agent.objectMult.EquipItem(item, sfx);
				}
				this.agent.melee.refreshWeapon = true;
				this.agent.gun.holdingAttack = false;
				return;
			}
			if (this.agent.isPlayer != 0 && this.agent.localPlayer && item != this.fist)
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
				return;
			}
		}
		else
		{
			if (this.agent.statusEffects.hasTrait("CantAttack") || this.agent.statusEffects.hasTrait("AttacksOneDamage"))
			{
				this.agent.SayDialogue("CantAttack");
			}
			else if (this.agent.agentName == "Gorilla" || this.agent.agentName == "Zombie")
			{
				this.agent.SayDialogue("CantUseGuns");
			}
			else if (this.agent.agentName == "Doctor" || this.agent.agentName == "WerewolfB")
			{
				this.agent.SayDialogue("CantUseWeapons");
			}
			else if (this.agent.statusEffects.hasTrait("CantUseWeapons"))
			{
				this.agent.SayDialogue("CantUseWeapons");
			}
			else if (this.agent.statusEffects.hasTrait("CantUseWeapons2"))
			{
				this.agent.SayDialogue("CantUseWeapons2");
			}
			else if (this.agent.statusEffects.hasTrait("CantUseGuns"))
			{
				this.agent.SayDialogue("CantUseGuns");
			}
			if (this.agent.isPlayer != 0 && this.agent.localPlayer)
			{
				this.gc.audioHandler.Play(this.agent, "CantDo");
			}
		}
	}

	public bool DetermineIfCanUseWeapon(InvItem item)
	{
		return ((!(item.itemType == "WeaponProjectile") || !this.agent.statusEffects.hasTrait("CantUseGuns") || item.Categories.Contains("NotRealWeapons")) && (!(item.invItemName != "Fist") || item.Categories.Contains("NonViolent") || item.Categories.Contains("NotRealWeapons") || !this.agent.statusEffects.hasTrait("CantUseWeapons")) && (!(item.invItemName != "Fist") || !this.agent.statusEffects.hasTrait("CantUseWeapons2")) && (!(item.invItemName != "Fist") || !this.agent.statusEffects.hasTrait("CantAttack")) && (!(item.invItemName != "Fist") || !this.agent.statusEffects.hasTrait("AttacksOneDamage"))) || (this.agent.isPlayer != 0 && !this.agent.localPlayer);
	}

	public void EquipArmor(InvItem item)
	{
		this.EquipArmor(item, true);
	}

	public void EquipArmor(InvItem item, bool sfx)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		if (item == null)
		{
			return;
		}
		if (!item.equipped && item.invItemCount > 0)
		{
			if (this.equippedArmor != null)
			{
				this.UnequipArmor(sfx, true);
			}
			item.equipped = true;
			this.equippedArmor = item;
			if (this.gc.serverPlayer)
			{
				this.agent.oma.equippedArmor = this.agent.oma.convertArmorToInt(item.invItemName);
			}
			base.StartCoroutine(this.EnsureEquippedArmor());
			bool flag = true;
			for (int i = 0; i < this.gc.soundHelperList.Count; i++)
			{
				if (this.gc.soundHelperList[i].clipName == "ArmorBreak" && this.gc.soundHelperList[i].clipTicks == 0)
				{
					flag = false;
				}
			}
			if (flag && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats)
			{
				this.gc.audioHandler.Play(this.agent, "EquipArmor");
			}
			item.itemFunctions.EquipArmor(item, this.agent);
			this.agent.agentHitboxScript.prevDir = "";
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.buffDisplay.AddArmor("Armor");
			}
			base.StartCoroutine(this.EquipItemAnim(item));
			if (this.gc.multiplayerMode && !this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.agent.objectMult.EquipItem(item, sfx);
			}
		}
	}

	public void EquipArmorHead(InvItem item)
	{
		this.EquipArmorHead(item, true);
	}

	public void EquipArmorHead(InvItem item, bool sfx)
	{
		try
		{
			this.gc.mainGUI.invInterface.DirtySlots();
		}
		catch
		{
		}
		if (item == null)
		{
			return;
		}
		if (!item.equipped && item.invItemCount > 0)
		{
			if (this.equippedArmorHead != null && (!(this.equippedArmorHead.invItemName == "SlaveHelmet") || !(item.invItemName == "SlaveHelmet")))
			{
				this.UnequipArmorHead(sfx, true);
			}
			item.equipped = true;
			this.equippedArmorHead = item;
			if (this.gc.serverPlayer)
			{
				this.agent.oma.equippedArmorHead = this.agent.oma.convertArmorHeadToInt(item.invItemName);
			}
			base.StartCoroutine(this.EnsureEquippedArmorHead());
			bool flag = true;
			for (int i = 0; i < this.gc.soundHelperList.Count; i++)
			{
				if (this.gc.soundHelperList[i].clipName == "ArmorBreak" && this.gc.soundHelperList[i].clipTicks == 0)
				{
					flag = false;
				}
			}
			if (flag && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats)
			{
				this.gc.audioHandler.Play(this.agent, "EquipArmor");
			}
			item.itemFunctions.EquipArmor(item, this.agent);
			this.agent.agentHitboxScript.prevDir = "";
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				this.buffDisplay.AddArmor("ArmorHead");
			}
			base.StartCoroutine(this.EquipItemAnim(item));
			if (item.invItemName == "SlaveHelmet" && this.gc.multiplayerMode)
			{
				base.StartCoroutine(this.EquippingSlaveHelmet());
			}
			if (this.gc.multiplayerMode && !this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.agent.objectMult.EquipItem(item, sfx);
			}
		}
	}

	private IEnumerator EnsureEquippedWeapon()
	{
		yield return null;
		if (this.equippedWeapon != null)
		{
			this.equippedWeapon.equipped = true;
		}
		yield break;
	}

	private IEnumerator EnsureEquippedArmor()
	{
		yield return null;
		if (this.equippedArmor != null)
		{
			this.equippedArmor.equipped = true;
		}
		yield break;
	}

	private IEnumerator EnsureEquippedArmorHead()
	{
		yield return null;
		if (this.equippedArmorHead != null)
		{
			this.equippedArmorHead.equipped = true;
		}
		yield break;
	}

	private IEnumerator EquippingSlaveHelmet()
	{
		this.justEquippedSlaveHelmet = true;
		yield return new WaitForSeconds(2f);
		this.justEquippedSlaveHelmet = false;
		yield break;
	}

	public void UnequipWeapon()
	{
		this.UnequipWeapon(true, false);
	}

	public void UnequipWeapon(bool sfx)
	{
		this.UnequipWeapon(sfx, false);
	}

	public void UnequipWeapon(bool sfx, bool dontUnequipMulti)
	{
		if (this.gc.mainGUI.invInterface != null)
		{
			this.gc.mainGUI.invInterface.DirtySlots();
		}
		if (this.agent != null)
		{
			bool flag = true;
			for (int i = 0; i < this.gc.soundHelperList.Count; i++)
			{
				if (this.gc.soundHelperList[i].clipName == "AmmoOut" && this.gc.soundHelperList[i].clipTicks == 0)
				{
					flag = false;
				}
			}
			if (flag && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats && !this.dontPlayPickupSound)
			{
				this.gc.audioHandler.Play(this.agent, "EquipWeapon");
			}
			try
			{
				foreach (InvItem invItem in this.InvItemList)
				{
					if (invItem.equipped && invItem.isWeapon)
					{
						if (invItem.agent == this.agent)
						{
							invItem.equipped = false;
							if (this.gc.multiplayerMode && !dontUnequipMulti)
							{
								this.agent.objectMult.UnequipItem(invItem);
							}
						}
						this.equippedWeapon = this.fist;
						if (this.gc.serverPlayer)
						{
							this.agent.oma.NetworkequippedWeapon = "Fist";
						}
						if (!this.gc.serverPlayer && this.agent.localPlayer)
						{
							this.agent.objectMult.EquipItem(this.fist, sfx);
						}
					}
				}
			}
			catch
			{
				Debug.LogError("UnequipWeapon Error");
			}
			this.agent.melee.refreshWeapon = true;
			this.agent.gun.holdingAttack = false;
			if (this.agent.isPlayer > 0 && this.agent.localPlayer && this.invInterface.draggedItem.activeSelf && this.invInterface.draggedInvItem.equipped && this.invInterface.draggedInvItem.isWeapon)
			{
				this.invInterface.draggedInvItem.equipped = false;
				this.equippedWeapon = this.fist;
				if (this.gc.serverPlayer)
				{
					this.agent.oma.NetworkequippedWeapon = "Fist";
				}
				if (this.gc.multiplayerMode && !dontUnequipMulti)
				{
					this.agent.objectMult.UnequipItem(this.invInterface.draggedInvItem);
				}
			}
		}
	}

	public void UnequipArmor()
	{
		this.UnequipArmor(true, false);
	}

	public void UnequipArmor(bool sfx)
	{
		this.UnequipArmor(sfx, false);
	}

	public void UnequipArmor(bool sfx, bool dontUnequipMulti)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		if (this.agent != null)
		{
			InvItem invItem = null;
			foreach (InvItem invItem2 in this.InvItemList)
			{
				if (invItem2.equipped && invItem2.isArmor)
				{
					invItem = invItem2;
					break;
				}
			}
			if (invItem == null)
			{
				invItem = this.equippedArmor;
			}
			if (invItem != null)
			{
				if (invItem.agent == this.agent)
				{
					invItem.equipped = false;
				}
				this.equippedArmor = null;
				if (this.gc.serverPlayer)
				{
					this.agent.oma.equippedArmor = 0;
				}
				invItem.itemFunctions.UnequipArmor(invItem, this.agent);
				this.agent.agentHitboxScript.prevDir = "";
				if (this.agent.isPlayer > 0 && this.agent.localPlayer)
				{
					this.buffDisplay.RemoveArmor("Armor");
				}
				bool flag = true;
				for (int i = 0; i < this.gc.soundHelperList.Count; i++)
				{
					if (this.gc.soundHelperList[i].clipName == "ArmorBreak" && this.gc.soundHelperList[i].clipTicks == 0)
					{
						flag = false;
					}
				}
				if (flag && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats)
				{
					this.gc.audioHandler.Play(this.agent, "EquipArmor");
				}
				if (this.gc.multiplayerMode && !dontUnequipMulti && !this.gc.serverPlayer && this.agent.localPlayer)
				{
					this.agent.objectMult.UnequipItem(invItem);
				}
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer && this.invInterface.draggedItem.activeSelf && this.invInterface.draggedInvItem.equipped && this.invInterface.draggedInvItem.isArmor)
			{
				if (this.gc.multiplayerMode && !dontUnequipMulti)
				{
					this.agent.objectMult.UnequipItem(this.invInterface.draggedInvItem);
				}
				this.invInterface.draggedInvItem.equipped = false;
				this.equippedArmor = null;
				if (this.gc.serverPlayer)
				{
					this.agent.oma.equippedArmor = 0;
				}
				bool flag2 = true;
				for (int j = 0; j < this.gc.soundHelperList.Count; j++)
				{
					if (this.gc.soundHelperList[j].clipName == "ArmorBreak" && this.gc.soundHelperList[j].clipTicks == 0)
					{
						flag2 = false;
					}
				}
				if (flag2 && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats)
				{
					this.gc.audioHandler.Play(this.agent, "EquipArmor");
				}
				this.invInterface.draggedInvItem.itemFunctions.UnequipArmor(this.invInterface.draggedInvItem, this.agent);
				if (this.agent.isPlayer > 0)
				{
					this.buffDisplay.RemoveArmor("Armor");
				}
			}
		}
	}

	public void UnequipArmorHead()
	{
		this.UnequipArmorHead(true, false);
	}

	public void UnequipArmorHead(bool sfx)
	{
		this.UnequipArmorHead(sfx, false);
	}

	public void UnequipArmorHead(bool sfx, bool dontUnequipMulti)
	{
		this.gc.mainGUI.invInterface.DirtySlots();
		if (this.agent != null)
		{
			InvItem invItem = null;
			foreach (InvItem invItem2 in this.InvItemList)
			{
				if (invItem2.equipped && invItem2.isArmorHead)
				{
					invItem = invItem2;
					break;
				}
			}
			if (invItem == null)
			{
				invItem = this.equippedArmorHead;
			}
			if (invItem != null)
			{
				if (invItem.agent == this.agent)
				{
					invItem.equipped = false;
				}
				this.equippedArmorHead = null;
				if (this.gc.serverPlayer)
				{
					this.agent.oma.equippedArmorHead = 0;
				}
				invItem.itemFunctions.UnequipArmor(invItem, this.agent);
				this.agent.agentHitboxScript.prevDir = "";
				this.agent.agentHitboxScript.SetWBSprites();
				if (this.agent.isPlayer > 0 && this.agent.localPlayer)
				{
					this.buffDisplay.RemoveArmor("ArmorHead");
				}
				bool flag = true;
				for (int i = 0; i < this.gc.soundHelperList.Count; i++)
				{
					if (this.gc.soundHelperList[i].clipName == "ArmorBreak" && this.gc.soundHelperList[i].clipTicks == 0)
					{
						flag = false;
					}
				}
				if (flag && this.gc.loadComplete && sfx && this.agent.timeSinceSpawn > 1f && !this.agent.currentlySettingUpStats)
				{
					this.gc.audioHandler.Play(this.agent, "EquipArmor");
				}
				if (this.gc.multiplayerMode && !dontUnequipMulti && !this.gc.serverPlayer && this.agent.localPlayer)
				{
					this.agent.objectMult.UnequipItem(invItem);
				}
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer && this.invInterface.draggedItem.activeSelf && this.invInterface.draggedInvItem.equipped && this.invInterface.draggedInvItem.isArmorHead)
			{
				if (this.gc.multiplayerMode && !dontUnequipMulti)
				{
					this.agent.objectMult.UnequipItem(this.invInterface.draggedInvItem);
				}
				this.invInterface.draggedInvItem.equipped = false;
				this.equippedArmorHead = null;
				if (this.gc.serverPlayer)
				{
					this.agent.oma.equippedArmorHead = 0;
				}
				bool flag2 = true;
				for (int j = 0; j < this.gc.soundHelperList.Count; j++)
				{
					if (this.gc.soundHelperList[j].clipName == "ArmorBreak" && this.gc.soundHelperList[j].clipTicks == 0)
					{
						flag2 = false;
					}
				}
				if (flag2 && this.gc.loadComplete && sfx)
				{
					this.gc.audioHandler.Play(this.agent, "EquipArmor");
				}
				this.invInterface.draggedInvItem.itemFunctions.UnequipArmor(this.invInterface.draggedInvItem, this.agent);
				if (this.agent.isPlayer > 0)
				{
					this.buffDisplay.RemoveArmor("ArmorHead");
				}
			}
		}
	}

	public IEnumerator EquipItemAnim(InvItem item)
	{
		if (this.gc.loadComplete)
		{
			yield return null;
			bool flag = true;
			if (this.agent != null && !this.agent.localPlayer)
			{
				flag = false;
			}
			if (flag && item.slotNum != -1)
			{
				InvSlot invSlot = this.agent.mainGUI.invInterface.Slots[item.slotNum];
				if (!this.agent.worldSpaceGUI.openedUseOn)
				{
					if (!(invSlot.slotType == "Player") || this.agent.mainGUI.openedInventory)
					{
						this.agent.gc.spawnerMain.SpawnUIAnim("EquipItem", invSlot.tr.position, invSlot.itemImage.sprite, this.agent.mainGUI);
					}
					if (item.slotNum >= 20 && this.agent.controllerType != "Keyboard" && !this.agent.mainGUI.openedInventory && (!this.gc.fourPlayerMode || !this.gc.mainGUI.fourPlayerNoToolbar))
					{
						InvSlot invSlot2 = this.agent.mainGUI.invInterface.Slots[item.slotNum + 5];
						this.agent.gc.spawnerMain.SpawnUIAnim("EquipItem", invSlot2.tr.position, invSlot2.itemImage.sprite, this.agent.mainGUI);
					}
				}
			}
		}
		else
		{
			yield return null;
		}
		yield break;
	}

	public void UpdateWeaponSelectImages()
	{
		if (this.gc.loadComplete)
		{
			using (List<WeaponSelectImage>.Enumerator enumerator = this.weaponSelectImageList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.curPos == 0)
					{
						int num = 0;
						using (List<InvItem>.Enumerator enumerator2 = this.weaponList.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								if (enumerator2.Current == this.equippedWeapon)
								{
									break;
								}
								num++;
							}
						}
						int num2 = 4;
						int num3 = num;
						this.weaponSelectImageList.Sort();
						for (int i = 0; i < 5; i++)
						{
							if (num2 > 8)
							{
								num2 = 0;
							}
							if (num >= this.weaponList.Count)
							{
								num = 0;
							}
							this.weaponSelectImageList[num2].item = this.weaponList[num];
							this.weaponSelectImageList[num2].SwitchImage();
							num2++;
							num++;
						}
						num2 = 3;
						num = num3 - 1;
						for (int j = 8; j > 4; j--)
						{
							if (num2 < 0)
							{
								num2 = 8;
							}
							if (num < 0)
							{
								num = this.weaponList.Count - 1;
							}
							this.weaponSelectImageList[num2].item = this.weaponList[num];
							this.weaponSelectImageList[num2].SwitchImage();
							num2--;
							num--;
						}
						break;
					}
				}
			}
		}
	}

	public void cycleWeapon(string type)
	{
		if (!this.agent.isHoisting)
		{
			if (this.agent.melee.attackAnimPlaying)
			{
				base.StartCoroutine(this.CycleWeaponAfterAttack(type));
				return;
			}
			if (!this.cycledWeapon)
			{
				this.cycledWeapon = true;
				this.cycleWeapon("Down");
				this.cycleWeapon("Up");
			}
			if (!this.agent.dead && !this.agent.ghost)
			{
				this.UpdateWeaponList();
				int num = 0;
				using (List<InvItem>.Enumerator enumerator = this.weaponList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.invItemName == this.equippedWeapon.invItemName)
						{
							break;
						}
						num++;
					}
				}
				if (type == "Up")
				{
					foreach (WeaponSelectImage weaponSelectImage in this.weaponSelectImageList)
					{
						weaponSelectImage.SelectUp();
					}
					if (num == 0)
					{
						try
						{
							this.EquipWeapon(this.weaponList[this.weaponList.Count - 1]);
							goto IL_01E1;
						}
						catch
						{
							Debug.LogError("1 - weaponIndex: " + num.ToString() + " weaponList.Count: " + this.weaponList.Count.ToString());
							this.gc.audioHandler.Play(this.agent, "EquipWeapon");
							goto IL_01E1;
						}
					}
					try
					{
						this.EquipWeapon(this.weaponList[num - 1]);
					}
					catch
					{
						Debug.LogError("2 - weaponIndex: " + num.ToString() + " weaponList.Count: " + this.weaponList.Count.ToString());
						this.gc.audioHandler.Play(this.agent, "EquipWeapon");
					}
					IL_01E1:
					this.UpdateWeaponSelectImages();
				}
				if (type == "Down")
				{
					foreach (WeaponSelectImage weaponSelectImage2 in this.weaponSelectImageList)
					{
						weaponSelectImage2.SelectDown();
					}
					if (num == this.weaponList.Count - 1)
					{
						this.EquipWeapon(this.weaponList[0]);
					}
					else
					{
						try
						{
							this.EquipWeapon(this.weaponList[num + 1]);
						}
						catch
						{
							Debug.LogError("3 - weaponIndex: " + num.ToString() + " weaponList.Count: " + this.weaponList.Count.ToString());
							this.gc.audioHandler.Play(this.agent, "EquipWeapon");
						}
					}
					this.UpdateWeaponSelectImages();
				}
				this.weaponSelectText.text = this.equippedWeapon.invItemRealName;
				if (false)
				{
					int num2 = 0;
					if (this.equippedWeapon == this.fist)
					{
						if (type == "Up")
						{
							num2 = this.playerInvSlots + this.toolbarSlots;
						}
						else if (type == "Down")
						{
							num2 = this.playerInvSlots - 1;
						}
					}
					else
					{
						for (int i = 0; i < this.playerInvSlots + this.toolbarSlots; i++)
						{
							if (this.InvItemList[i] == this.equippedWeapon)
							{
								if (type == "Up")
								{
									num2 = i;
								}
								else if (type == "Down")
								{
									num2 = i;
									if (i < this.playerInvSlots)
									{
										num2 = this.playerInvSlots;
									}
								}
							}
						}
					}
					bool flag = false;
					if (type == "Up")
					{
						int j = num2;
						while (j >= this.playerInvSlots)
						{
							j--;
							if (this.InvItemList[j].isWeapon && this.InvItemList[j].invItemCount > 0)
							{
								this.EquipWeapon(this.InvItemList[j]);
								flag = true;
								break;
							}
						}
					}
					else if (type == "Down")
					{
						int k = num2;
						while (k < this.playerInvSlots + this.toolbarSlots - 1)
						{
							k++;
							if (this.InvItemList[k].isWeapon && this.InvItemList[k].invItemCount > 0)
							{
								this.EquipWeapon(this.InvItemList[k]);
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						this.UnequipWeapon();
					}
				}
				if (this.gc.levelType == "Tutorial")
				{
					this.gc.tutorial.CycleWeapon();
				}
			}
		}
	}

	public IEnumerator CycleWeaponAfterAttack(string type)
	{
		do
		{
			yield return null;
		}
		while (this.agent.melee.attackAnimPlaying);
		yield return null;
		this.cycleWeapon(type);
		yield break;
	}

	public IEnumerator ChooseAfterPickup(InvItem newItem)
	{
		if (this.agent != null && (this.gc.sessionDataBig.autoEquipWeapons || this.agent.isPlayer == 0 || newItem.isArmor || newItem.isArmorHead))
		{
			if (newItem.goesInToolbar && ((this.agent.isPlayer > 0 && this.agent.localPlayer) || this.agent.name == "DummyAgent"))
			{
				for (int i = 0; i < this.playerInvSlots; i++)
				{
					if (this.InvItemList[i] == newItem)
					{
						this.MoveItemToToolbar(i);
						break;
					}
				}
			}
			if (newItem.isWeapon && this.equippedWeapon.invItemName == "Fist" && (!newItem.dontAutomaticallySelect || this.agent.isPlayer <= 0) && this.gc.loadComplete && (!(newItem.itemType == "WeaponProjectile") || !this.agent.statusEffects.hasTrait("CantUseGuns") || newItem.Categories.Contains("NotRealWeapons")) && (!this.agent.statusEffects.hasTrait("CantUseWeapons") || newItem.Categories.Contains("NonViolent")) && !this.agent.statusEffects.hasTrait("CantUseWeapons2") && !this.agent.statusEffects.hasTrait("CantAttack") && !this.agent.statusEffects.hasTrait("AttacksOneDamage") && (!newItem.dontSelectNPC || this.agent.isPlayer != 0) && newItem.invItemCount > 0)
			{
				this.EquipWeapon(newItem);
			}
			else if (newItem.isArmor && this.equippedArmor == null && this.gc.loadComplete && (!newItem.dontAutomaticallySelect || this.agent.isPlayer <= 0) && (!newItem.dontSelectNPC || this.agent.isPlayer != 0))
			{
				this.EquipArmor(newItem);
			}
			else if (newItem.isArmorHead && this.equippedArmorHead == null && this.gc.loadComplete && (!newItem.dontAutomaticallySelect || this.agent.isPlayer <= 0) && (!newItem.dontSelectNPC || this.agent.isPlayer != 0))
			{
				this.EquipArmorHead(newItem);
			}
		}
		yield return null;
		yield break;
	}

	public void ChooseWeapon()
	{
		this.ChooseWeapon(false);
	}

	public void ChooseWeapon(bool noGuns)
	{
		if (this.agent.isPlayer > 0)
		{
			this.UpdateWeaponList();
		}
		InvItem invItem = null;
		InvItem invItem2 = null;
		float num = 0f;
		float num2 = 0f;
		bool flag = false;
		bool flag2 = noGuns;
		bool flag3 = false;
		if (this.agent.statusEffects.hasTrait("CantUseGuns"))
		{
			noGuns = true;
		}
		if (this.agent.challengedToFight > 0)
		{
			noGuns = true;
		}
		if (this.agent.statusEffects.hasTrait("CantUseWeapons"))
		{
			flag2 = true;
			flag3 = true;
		}
		if (this.agent.statusEffects.hasTrait("CantUseWeapons2"))
		{
			noGuns = true;
			flag = true;
		}
		if (this.agent.statusEffects.hasTrait("CantAttack"))
		{
			noGuns = true;
			flag = true;
		}
		if (this.agent.statusEffects.hasTrait("AttacksOneDamage"))
		{
			noGuns = true;
			flag = true;
		}
		foreach (InvItem invItem3 in this.InvItemList)
		{
			if (invItem3.itemType == "WeaponProjectile" && invItem3.hierarchy2 > num && (!noGuns || invItem3.Categories.Contains("NotRealWeapons")) && (!flag2 || invItem3.Categories.Contains("NonViolent")) && invItem3.invItemCount > 0 && (!invItem3.dontAutomaticallySelect || this.agent.isPlayer <= 0) && (this.agent.isPlayer <= 0 || !(invItem3.itemType != this.lastEquippedWeaponType)) && (!invItem3.dontSelectNPC || this.agent.isPlayer != 0))
			{
				invItem = invItem3;
				num = invItem3.hierarchy2;
			}
			if (invItem3.itemType == "WeaponMelee" && invItem3.hierarchy2 > num2 && !flag && (!flag3 || invItem3.Categories.Contains("NonViolent")) && invItem3.invItemCount > 0 && (!invItem3.dontAutomaticallySelect || this.agent.isPlayer <= 0) && (!invItem3.dontSelectNPC || this.agent.isPlayer != 0))
			{
				invItem2 = invItem3;
				num2 = invItem3.hierarchy2;
			}
		}
		if (invItem != null && (this.agent.isPlayer <= 0 || !(this.equippedWeapon.itemType == "WeaponMelee") || this.equippedWeapon == this.fist) && !this.equippedWeapon.Categories.Contains("NonViolent"))
		{
			this.EquipWeapon(invItem);
			return;
		}
		if (invItem2 != null)
		{
			this.EquipWeapon(invItem2);
			return;
		}
		this.EquipWeapon(this.fist);
	}

	public void ChooseArmor()
	{
		this.ChooseArmor("");
	}

	public void ChooseArmor(string previousArmorName)
	{
		InvItem invItem = null;
		float num = 0f;
		foreach (InvItem invItem2 in this.InvItemList)
		{
			if (invItem2.invItemName == previousArmorName)
			{
				invItem = invItem2;
				break;
			}
			if (invItem2.isArmor && invItem2.hierarchy > num && invItem2.invItemCount > 0 && (!invItem2.dontAutomaticallySelect || this.agent.isPlayer <= 0) && (!invItem2.dontSelectNPC || this.agent.isPlayer != 0))
			{
				invItem = invItem2;
				num = invItem2.hierarchy;
			}
		}
		if (invItem != null)
		{
			this.EquipArmor(invItem);
		}
	}

	public void ChooseArmorHead()
	{
		this.ChooseArmorHead("");
	}

	public void ChooseArmorHead(string previousArmorName)
	{
		InvItem invItem = null;
		float num = 0f;
		if (this.equippedArmorHead != null && this.equippedArmorHead.invItemName == "SlaveHelmet")
		{
			return;
		}
		foreach (InvItem invItem2 in this.InvItemList)
		{
			if (invItem2.invItemName == previousArmorName)
			{
				invItem = invItem2;
				break;
			}
			if (invItem2.isArmorHead && invItem2.hierarchy > num && invItem2.invItemCount > 0 && (!invItem2.dontAutomaticallySelect || this.agent.isPlayer <= 0) && (!invItem2.dontSelectNPC || this.agent.isPlayer != 0))
			{
				invItem = invItem2;
				num = invItem2.hierarchy;
			}
		}
		if (invItem != null)
		{
			this.EquipArmorHead(invItem);
		}
	}

	public void ChooseHealthItem()
	{
		List<InvItem> list = new List<InvItem>();
		foreach (InvItem invItem in this.InvItemList)
		{
			if (this.agent.statusEffects.hasTrait("OilRestoresHealth"))
			{
				if (invItem.invItemName == "OilContainer")
				{
					int num = (int)(this.agent.healthMax - this.agent.health);
					float health = this.agent.health;
					int invItemCount = invItem.invItemCount;
					float num2 = 1.5f;
					if (this.agent.statusEffects.hasTrait("OilRestoresMoreHealth") || this.agent.oma.superSpecialAbility)
					{
						num2 = 3f;
					}
					num = (int)((float)num / num2);
					if (num <= 0)
					{
						return;
					}
					if (invItemCount > 0)
					{
						if (num >= invItemCount)
						{
							this.agent.statusEffects.ChangeHealth((float)invItemCount * num2);
							invItem.invItemCount = 0;
						}
						else if (num < invItemCount)
						{
							this.agent.statusEffects.ChangeHealth(this.agent.healthMax);
							invItem.invItemCount -= num;
						}
						this.gc.audioHandler.Play(this.agent, "OilChangeHealth");
						this.gc.mainGUI.invInterface.DirtySlots();
					}
					return;
				}
			}
			else if (this.agent.statusEffects.hasTrait("BloodRestoresHealth"))
			{
				if (invItem.invItemName == "BloodBag")
				{
					list.Add(invItem);
				}
			}
			else if ((!this.agent.statusEffects.hasTrait("CannibalizeRestoresHealth") || !invItem.Categories.Contains("Food")) && (!this.agent.electronic || (!invItem.Categories.Contains("Food") && !invItem.Categories.Contains("Health"))) && (!this.agent.statusEffects.hasTrait("CantInteract") || !(invItem.itemType != "Food")) && (!(invItem.invItemName == "BloodBag") || this.agent.statusEffects.hasTrait("MedicalProfessional")) && (invItem.itemType == "Food" || invItem.Categories.Contains("Health")))
			{
				list.Add(invItem);
			}
		}
		InvItem invItem2 = null;
		InvItem invItem3 = null;
		int num3 = 0;
		int num4 = 9999;
		if (this.agent.health != this.agent.healthMax)
		{
			bool flag = false;
			if (this.agent.bigQuest == "Bartender")
			{
				if (this.gc.challenges.Contains("LowHealth"))
				{
					using (List<InvItem>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							InvItem invItem4 = enumerator.Current;
							if (!invItem4.Categories.Contains("Alcohol"))
							{
								int num5 = invItem4.itemFunctions.DetermineHealthChange(invItem4, this.agent);
								flag = true;
								if (this.agent.health <= this.agent.healthMax - (float)num5)
								{
									if (num5 > num3)
									{
										invItem2 = invItem4;
										num3 = num5;
									}
								}
								else if (num5 < num4)
								{
									invItem3 = invItem4;
									num4 = num5;
								}
							}
						}
						goto IL_040B;
					}
				}
				foreach (InvItem invItem5 in list)
				{
					if (!invItem5.Categories.Contains("Alcohol"))
					{
						int num6 = invItem5.itemFunctions.DetermineHealthChange(invItem5, this.agent);
						flag = true;
						if (this.agent.health <= this.agent.healthMax - (float)num6 && num6 > num3)
						{
							invItem2 = invItem5;
							num3 = num6;
						}
					}
				}
			}
			IL_040B:
			if (!flag)
			{
				if (this.gc.challenges.Contains("LowHealth"))
				{
					using (List<InvItem>.Enumerator enumerator = list.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							InvItem invItem6 = enumerator.Current;
							int num7 = invItem6.itemFunctions.DetermineHealthChange(invItem6, this.agent);
							bool flag2 = false;
							if (num3 == num7 && num3 != 0)
							{
								if (invItem6.Categories.Contains("Alcohol"))
								{
									flag2 = true;
								}
								if (invItem2 != null && invItem2.Categories.Contains("Alcohol"))
								{
									invItem2 = null;
									num3 = 0;
								}
							}
							if (!flag2)
							{
								if (this.agent.health <= this.agent.healthMax - (float)num7)
								{
									if (num7 > num3)
									{
										invItem2 = invItem6;
										num3 = num7;
									}
								}
								else if (num7 < num4)
								{
									invItem3 = invItem6;
									num4 = num7;
								}
							}
						}
						goto IL_0598;
					}
				}
				foreach (InvItem invItem7 in list)
				{
					int num8 = invItem7.itemFunctions.DetermineHealthChange(invItem7, this.agent);
					bool flag3 = false;
					if (num3 == num8 && num3 != 0)
					{
						if (invItem7.Categories.Contains("Alcohol"))
						{
							flag3 = true;
						}
						if (invItem2 != null && invItem2.Categories.Contains("Alcohol"))
						{
							invItem2 = null;
							num3 = 0;
						}
					}
					if (!flag3 && this.agent.health <= this.agent.healthMax - (float)num8 && num8 > num3)
					{
						invItem2 = invItem7;
						num3 = num8;
					}
				}
			}
		}
		IL_0598:
		if (invItem2 != null)
		{
			this.gc.spawnerMain.SpawnStatusText(this.agent, "UseItem", invItem2.invItemName, "Item");
			invItem2.UseItem();
			return;
		}
		if (invItem3 != null)
		{
			this.gc.spawnerMain.SpawnStatusText(this.agent, "UseItem", invItem3.invItemName, "Item");
			invItem3.UseItem();
		}
	}

	public void PlayerFullResponse(Agent myAgent)
	{
		if ((myAgent.localPlayer && myAgent.isPlayer != 0) || myAgent.isPlayer == 0)
		{
			myAgent.SayDialogue("InventoryFull");
			this.gc.audioHandler.Play(myAgent, "CantDo");
		}
	}

	public void MoneyCheck()
	{
		bool flag = false;
		foreach (InvItem invItem in this.InvItemList)
		{
			if (invItem.invItemName == "Money")
			{
				if (this.agent != null)
				{
					int isPlayer = this.agent.isPlayer;
				}
				this.money = invItem;
				flag = true;
			}
		}
		if (!flag)
		{
			this.money = this.moneyEmpty;
		}
		if (this.agent != null && this.gc.serverPlayer)
		{
			if (this.StealItem(true, true) == null)
			{
				this.agent.objectMultAgent.emptyInventoryPickpocket = true;
				return;
			}
			this.agent.objectMultAgent.emptyInventoryPickpocket = false;
		}
	}

	public void AddToMoneyCount(InvItem item)
	{
		if (this.agent != null && !item.addedToMoneyCount && this.gc.loadComplete)
		{
			bool flag = false;
			if (this.agent.isPlayer > 0)
			{
				if (item.agent == null)
				{
					flag = true;
				}
				else if (item.agent.isPlayer == 0)
				{
					flag = true;
				}
			}
			if (flag && this.agent.localPlayer)
			{
				this.gc.sessionData.endStats[this.agent.isPlayer].moneyFound += item.invItemCount;
				item.addedToMoneyCount = true;
			}
			if (this.agent.isPlayer > 0 && this.agent.localPlayer)
			{
				InvItem invItem = this.FindItem("Money");
				if (invItem != null && invItem.invItemCount >= 500)
				{
					this.gc.unlocks.DoUnlock("Businessman", "Agent");
				}
			}
		}
	}

	public void SwitchOilContainer()
	{
		if (this.agent != null)
		{
			for (int i = 0; i < this.InvItemList.Count; i++)
			{
				InvItem invItem = this.InvItemList[i];
				if (invItem.invItemName == "OilContainer")
				{
					if (this.agent.statusEffects.hasTrait("OilRestoresHealth"))
					{
						invItem.isWeapon = false;
						invItem.Categories.Add("Usable");
						invItem.cantDropSpecificCharacter = "MechFilled";
						invItem.characterExclusiveSpecificCharacter = "MechFilled";
					}
					else
					{
						invItem.isWeapon = true;
						invItem.Categories.Remove("Usable");
						invItem.cantDropSpecificCharacter = "";
						invItem.characterExclusiveSpecificCharacter = "";
					}
				}
			}
		}
	}

	public bool HasItem(string itemName)
	{
		try
		{
			for (int i = 0; i < this.InvItemList.Count; i++)
			{
				if (this.InvItemList[i].invItemName == itemName)
				{
					return true;
				}
			}
		}
		catch
		{
			string text = "HasItem didn't work: ";
			List<InvItem> invItemList = this.InvItemList;
			Debug.LogError(text + ((invItemList != null) ? invItemList.ToString() : null));
		}
		if (this.tempSlot.invItemName == itemName)
		{
			return true;
		}
		for (int j = 0; j < this.failsafeItemList.Count; j++)
		{
			if (this.failsafeItemList[j].invItemName == itemName)
			{
				return true;
			}
		}
		return false;
	}

	public InvItem FindItem(string itemName)
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].invItemName == itemName)
			{
				return this.InvItemList[i];
			}
		}
		if (this.tempSlot.invItemName == itemName)
		{
			return this.tempSlot;
		}
		for (int j = 0; j < this.failsafeItemList.Count; j++)
		{
			if (this.failsafeItemList[j].invItemName == itemName)
			{
				return this.failsafeItemList[j];
			}
		}
		return null;
	}

	public InvItem FindItem(string itemName, List<string> itemContents)
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			bool flag = true;
			if (this.InvItemList[i].contents.Count > 0)
			{
				for (int j = 0; j < itemContents.Count; j++)
				{
					if (!this.InvItemList[i].contents.Contains(itemContents[j]))
					{
						flag = false;
					}
				}
			}
			if (this.InvItemList[i].invItemName == itemName && flag)
			{
				return this.InvItemList[i];
			}
		}
		if (this.tempSlot.invItemName == itemName)
		{
			return this.tempSlot;
		}
		return null;
	}

	public InvItem FindQuestItem()
	{
		foreach (InvItem invItem in this.InvItemList)
		{
			if (invItem.questItem)
			{
				return invItem;
			}
		}
		return null;
	}

	public bool HasWeapons()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].IsRealWeapon(this.agent))
			{
				return true;
			}
		}
		return false;
	}

	public void DropWeapons()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].IsRealWeapon(this.agent))
			{
				this.DropItem(i);
			}
		}
	}

	public bool HasDrugsAndAlcohol()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].Categories.Contains("Drugs") || this.InvItemList[i].Categories.Contains("Alcohol"))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasNonStandardWeapons()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].Categories.Contains("NonStandardWeapons"))
			{
				return true;
			}
		}
		return false;
	}

	public void TeleportDrugsAlcohol()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].Categories.Contains("Drugs") || this.InvItemList[i].Categories.Contains("Alcohol"))
			{
				Vector2 vector = this.FindTeleportItemLocation();
				if (vector != Vector2.zero)
				{
					this.DropItem(this.InvItemList[i], false, vector);
				}
				else
				{
					this.DropItem(this.InvItemList[i], false);
				}
			}
		}
	}

	public void TeleportNonStandardWeapons()
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].Categories.Contains("NonStandardWeapons"))
			{
				Vector2 vector = this.FindTeleportItemLocation();
				if (vector != Vector2.zero)
				{
					this.DropItem(this.InvItemList[i], false, vector);
				}
				else
				{
					this.DropItem(this.InvItemList[i], false);
				}
			}
		}
	}

	public Vector2 FindTeleportItemLocation()
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (this.gc.objectRealList[i].objectName == "EventTriggerFloor")
			{
				EventTriggerFloor eventTriggerFloor = (EventTriggerFloor)this.gc.objectRealList[i];
				if (eventTriggerFloor.triggerType == "ConfiscationCenter")
				{
					return eventTriggerFloor.tr.position;
				}
			}
		}
		return Vector2.zero;
	}

	public InvItem FindItemWithCount(string itemName, int itemCount)
	{
		for (int i = 0; i < this.InvItemList.Count; i++)
		{
			if (this.InvItemList[i].invItemName == itemName && this.InvItemList[i].invItemCount == itemCount)
			{
				return this.InvItemList[i];
			}
		}
		return null;
	}

	public void UpdateWeaponList()
	{
		if (this.agent != null && !this.updatingWeaponList && this.agent.isPlayer > 0)
		{
			this.updatingWeaponList = true;
			base.StartCoroutine(this.UpdateWeaponList2());
		}
	}

	private IEnumerator UpdateWeaponList2()
	{
		if (!this.gc.loadComplete)
		{
			yield return new WaitForEndOfFrame();
		}
		this.updatingWeaponList = false;
		this.agent.statusEffects.hasTrait("CantUseGuns");
		this.agent.statusEffects.hasTrait("CantUseWeapons");
		this.agent.statusEffects.hasTrait("CantUseWeapons2");
		this.agent.statusEffects.hasTrait("CantAttack");
		this.agent.statusEffects.hasTrait("AttacksOneDamage");
		this.weaponList.Clear();
		this.weaponList.Add(this.fist);
		List<string> list = new List<string>();
		foreach (InvItem invItem in this.InvItemList)
		{
			if (invItem.isWeapon && invItem.invItemCount > 0 && this.DetermineIfCanUseWeapon(invItem) && !list.Contains(invItem.invItemName))
			{
				list.Add(invItem.invItemName);
				this.weaponList.Add(invItem);
			}
		}
		this.weaponList.Sort();
		this.UpdateWeaponSelectImages();
		yield break;
	}

	public void AddItemOrDrop(string itemName, int itemCount)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.invItemCount = itemCount;
		invItem.contents.Clear();
		invItem.SetupDetails(false);
		if (this.hasEmptySlotForItem(invItem))
		{
			this.AddItem(invItem);
			return;
		}
		this.DropNewItem(invItem);
	}

	public void AddItemOrDrop(InvItem item)
	{
		this.AddItemOrDrop(item, 0);
	}

	public void AddItemOrDrop(InvItem item, int fromClientOrServer)
	{
		if (this.hasEmptySlotForItem(item))
		{
			this.AddItem(item, fromClientOrServer);
			return;
		}
		this.DropNewItem(item);
	}

	public InvItem AddItem(InvItem item)
	{
		return this.AddItem(item, 0);
	}

	public InvItem AddItem(InvItem item, int fromClientOrServer)
	{
		return this.AddItem(item.invItemName, item.invItemCount, item.contents, item.chunks, item.sectors, -1, true, false, fromClientOrServer, item.itemNetID, item.equipped, item.itemType, item.isWeapon, item.tiedToItemCode, item.identifiedContents, item.specificChunk, item.specificSector, item.autoSortToolbarSlot, item.maxAmmo, item.itemValue, true);
	}

	public InvItem AddItem(InvItem item, int slotNum, bool puttingBack)
	{
		return this.AddItem(item.invItemName, item.invItemCount, item.contents, item.chunks, item.sectors, slotNum, true, puttingBack, 0, item.itemNetID, item.equipped, item.itemType, item.isWeapon, item.tiedToItemCode, item.identifiedContents, item.specificChunk, item.specificSector, item.autoSortToolbarSlot, item.maxAmmo, item.itemValue, true);
	}

	public InvItem AddItem(string itemName, int itemCount)
	{
		int num = 0;
		if (this.gc.serverPlayer)
		{
			num = InvItem.totalInvItems++;
		}
		else if (!this.gc.serverPlayer)
		{
			num = global::UnityEngine.Random.Range(10000, 100000);
		}
		return this.AddItem(itemName, itemCount, null, null, null, -1, false, false, 0, num, false, "", false, 0, false, 0, 0, -1, 0, 0, false);
	}

	public void DontPlayPickupSounds(bool yesNo)
	{
		this.dontPlayPickupSound = yesNo;
		this.dontPlayPickupSound2 = yesNo;
	}

	public InvItem AddItem(string itemName, int itemCount, List<string> contents, List<int> chunks, List<int> sectors, int slotNumber, bool notNew, bool puttingBack, int fromClientOrServer, int itemNetID, bool equipped, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, int autoSortToolbarSlot, int maxAmmo, int itemValue, bool itemAlreadyExists)
	{
		if (this.gc.mainGUI != null && this.gc.mainGUI.invInterface != null)
		{
			this.gc.mainGUI.invInterface.DirtySlots();
		}
		if (itemName == "Nugget")
		{
			this.gc.unlocks.AddNuggets(itemCount);
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.CallRpcAddNuggets(itemCount);
			}
			return null;
		}
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.invItemCount = itemCount;
		if (contents != null)
		{
			invItem.contents = contents;
		}
		if (base.CompareTag("Agent"))
		{
			invItem.agent = this.agent;
		}
		else if (base.CompareTag("ObjectReal"))
		{
			invItem.objectReal = this.objectReal;
		}
		if (this.agent != null)
		{
			invItem.invInterface = this.agent.mainGUI.invInterface;
		}
		else if (this.objectReal != null)
		{
			invItem.invInterface = this.objectReal.mainGUI.invInterface;
		}
		invItem.ItemSetup(notNew);
		if (this.QuestItemCheck(invItem.invItemName) && !this.hasEmptySlot())
		{
			this.tempSlot = invItem;
			if (this.gc.loadComplete && !this.justPlayedPickup && !this.agent.isDummy && !this.dontPlayPickupSound)
			{
				if (this.agent != null)
				{
					this.PlayPickupSound(this.agent, invItem);
				}
				else if (this.objectReal != null)
				{
					this.PlayPickupSound(this.objectReal, invItem);
				}
				base.StartCoroutine(this.JustPlayedPickupTimer());
			}
			if (this.agent != null && this.gc.multiplayerMode)
			{
				invItem.itemNetID = itemNetID;
				if (this.gc.serverPlayer && this.gc.loadComplete)
				{
					this.agent.objectMult.AddItem(invItem, fromClientOrServer);
				}
				else if (!this.gc.serverPlayer && this.agent.localPlayer && this.gc.loadComplete && fromClientOrServer == 0)
				{
					this.agent.objectMult.AddItem(invItem, fromClientOrServer);
				}
			}
			return invItem;
		}
		if (maxAmmo > invItem.maxAmmo)
		{
			invItem.maxAmmo = maxAmmo;
		}
		if (itemValue != 0)
		{
			invItem.itemValue = itemValue;
		}
		bool flag = false;
		InvItem invItem2 = invItem;
		if ((invItem.stackable || invItem.stackableContents) && (!this.isSpecialInventory || !invItem.nonStackableInShop))
		{
			for (int i = 0; i < this.InvItemList.Count; i++)
			{
				if (this.InvItemList[i].invItemName == itemName)
				{
					bool flag2 = false;
					int num = 0;
					int num2 = 0;
					if (this.InvItemList[i].invItemCount > this.InvItemList[i].maxAmmo)
					{
						num = this.InvItemList[i].invItemCount;
					}
					if (invItem.invItemCount > invItem.maxAmmo)
					{
						num2 = invItem.invItemCount;
					}
					if (invItem.stackable)
					{
						this.InvItemList[i].invItemCount += invItem.invItemCount;
						if (chunks != null)
						{
							for (int j = 0; j < chunks.Count; j++)
							{
								this.InvItemList[i].chunks.Add(chunks[j]);
							}
						}
						if (sectors != null)
						{
							for (int k = 0; k < sectors.Count; k++)
							{
								this.InvItemList[i].sectors.Add(sectors[k]);
							}
						}
						if (invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination")
						{
							foreach (string text in invItem.contents)
							{
								if (!this.InvItemList[i].contents.Contains(text))
								{
									this.InvItemList[i].contents.Add(text);
								}
							}
						}
						invItem2 = this.InvItemList[i];
						flag2 = true;
					}
					else if (invItem.stackableContents && invItem.contents[0] == this.InvItemList[i].contents[0])
					{
						this.InvItemList[i].invItemCount += invItem.invItemCount;
						if (chunks != null)
						{
							for (int l = 0; l < chunks.Count; l++)
							{
								this.InvItemList[i].chunks.Add(chunks[l]);
							}
						}
						if (sectors != null)
						{
							for (int m = 0; m < sectors.Count; m++)
							{
								this.InvItemList[i].sectors.Add(sectors[m]);
							}
						}
						invItem2 = this.InvItemList[i];
						flag2 = true;
					}
					if (this.InvItemList[i].itemType == "WeaponProjectile" || this.InvItemList[i].itemType == "WeaponMelee")
					{
						if (num > 0 && num2 < num)
						{
							this.InvItemList[i].invItemCount = num;
						}
						else if (num2 > 0)
						{
							this.InvItemList[i].invItemCount = num2;
						}
						else
						{
							if (this.InvItemList[i].invItemCount > this.InvItemList[i].maxAmmo)
							{
								this.InvItemList[i].invItemCount = this.InvItemList[i].maxAmmo;
							}
							if (this.InvItemList[i].invItemName != "WaterPistol")
							{
								foreach (string text2 in invItem.contents)
								{
									if (!this.InvItemList[i].contents.Contains(text2))
									{
										this.InvItemList[i].contents.Add(text2);
									}
								}
							}
						}
					}
					if (flag2)
					{
						flag = true;
						if (this.agent != null && this.agent.isPlayer > 0 && InvSlot.autoSort && !this.agent.worldSpaceGUI.openedUseOn)
						{
							base.StartCoroutine(this.EquipItemAnim(this.InvItemList[i]));
						}
						if (slotNumber != i && slotNumber != -1)
						{
							this.InvItemList[slotNumber] = this.InvItemList[i];
							this.DestroyItem(i, false);
							break;
						}
						break;
					}
				}
			}
		}
		invItem.itemNetID = itemNetID;
		if (itemAlreadyExists)
		{
			invItem.equipped = equipped;
			invItem.itemType = itemType;
			invItem.isWeapon = isWeapon;
			invItem.tiedToItemCode = tiedToItemCode;
			invItem.identifiedContents = identifiedContents;
			invItem.specificChunk = specificChunk;
			invItem.specificSector = specificSector;
			if (chunks != null)
			{
				for (int n = 0; n < chunks.Count; n++)
				{
					invItem.chunks.Add(chunks[n]);
				}
			}
			if (sectors != null)
			{
				for (int num3 = 0; num3 < sectors.Count; num3++)
				{
					invItem.sectors.Add(sectors[num3]);
				}
			}
			if (invItem.invItemName == "Key" || invItem.invItemName == "KeyCard" || invItem.invItemName == "SafeCombination")
			{
				foreach (string text3 in invItem.contents)
				{
					if (!invItem.contents.Contains(text3))
					{
						invItem.contents.Add(text3);
					}
				}
			}
		}
		bool flag3 = false;
		if ((!invItem.stackable && !invItem.stackableContents) || !flag)
		{
			if (slotNumber == -1)
			{
				this.AddItemAtEmptySlot(invItem, true, puttingBack, fromClientOrServer, itemNetID);
				flag3 = true;
			}
			else
			{
				this.InvItemList[slotNumber] = invItem;
			}
		}
		this.UpdateWeaponList();
		this.MoneyCheck();
		if (itemName == "Money" && this.agent != null)
		{
			invItem.agent = null;
			this.AddToMoneyCount(invItem);
			invItem.agent = this.agent;
		}
		if (itemName == "PropertyDeed")
		{
			this.hasPropertyDeed = true;
		}
		if (itemName == "OilContainer")
		{
			this.SwitchOilContainer();
		}
		if (this.gc.loadComplete && !puttingBack && !base.CompareTag("SpecialInvDatabase") && !flag)
		{
			base.StartCoroutine(this.ChooseAfterPickup(invItem2));
		}
		if (this.agent != null)
		{
			bool flag4 = false;
			if (this.gc.streamingWorld && !this.gc.streamingWorldController.StreamingLoaded(this.agent.startingChunk, this.agent.startingChunkReal))
			{
				flag4 = true;
			}
			if (this.gc.loadComplete && !this.justPlayedPickup && !this.agent.isDummy && !this.dontPlayPickupSound && !flag4)
			{
				if (this.agent != null)
				{
					this.PlayPickupSound(this.agent, invItem);
				}
				else if (this.objectReal != null)
				{
					this.PlayPickupSound(this.objectReal, invItem);
				}
				base.StartCoroutine(this.JustPlayedPickupTimer());
			}
		}
		this.dontPlayPickupSound = false;
		if (invItem.rechargeAmount > 0 && invItem.invItemCount > 1)
		{
			this.RechargeItem(invItem, false);
		}
		if (invItem.rechargeAmountInverse > 0 && invItem.invItemCount < invItem.rechargeAmountInverse)
		{
			this.RechargeItemInverse(invItem, false);
		}
		if (this.agent != null && !flag3 && this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && this.gc.loadComplete)
			{
				this.agent.objectMult.AddItem(invItem, fromClientOrServer);
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer && this.gc.loadComplete && fromClientOrServer == 0)
			{
				this.agent.objectMult.AddItem(invItem, fromClientOrServer);
			}
		}
		return invItem;
	}
}
