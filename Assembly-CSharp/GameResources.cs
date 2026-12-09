using System;
using System.Collections.Generic;
using UnityEngine;

public class GameResources : MonoBehaviour
{
	public static GameResources gameResources;

	public GameController gc;

	public bool loadedDics;

	public List<GameObject> wallPrefabList = new List<GameObject>();

	public Dictionary<string, GameObject> wallPrefabDic = new Dictionary<string, GameObject>();

	public List<GameObject> objectPrefabList = new List<GameObject>();

	public Dictionary<string, GameObject> objectPrefabDic = new Dictionary<string, GameObject>();

	public List<Texture2D> mouseCursors = new List<Texture2D>();

	public List<Sprite> gamepadCursors = new List<Sprite>();

	public List<Sprite> gui = new List<Sprite>();

	public List<Sprite> gamepadButtons = new List<Sprite>();

	public List<Sprite> minimapImages = new List<Sprite>();

	public List<Sprite> stateIndicators = new List<Sprite>();

	public List<Sprite> wallList = new List<Sprite>();

	public Dictionary<string, Sprite> wallDic = new Dictionary<string, Sprite>();

	public List<Sprite> floorList = new List<Sprite>();

	public Dictionary<string, Sprite> floorDic = new Dictionary<string, Sprite>();

	public List<Sprite> itemList = new List<Sprite>();

	public Dictionary<string, Sprite> itemDic = new Dictionary<string, Sprite>();

	public List<Sprite> objectList = new List<Sprite>();

	public Dictionary<string, Sprite> objectDic = new Dictionary<string, Sprite>();

	public List<Sprite> bodyList = new List<Sprite>();

	public Dictionary<string, Sprite> bodyDic = new Dictionary<string, Sprite>();

	public List<Sprite> bodyGList = new List<Sprite>();

	public Dictionary<string, Sprite> bodyGDic = new Dictionary<string, Sprite>();

	public List<Sprite> hairList = new List<Sprite>();

	public Dictionary<string, Sprite> hairDic = new Dictionary<string, Sprite>();

	public List<Sprite> facialHairList = new List<Sprite>();

	public Dictionary<string, Sprite> facialHairDic = new Dictionary<string, Sprite>();

	public List<Sprite> eyesList = new List<Sprite>();

	public Dictionary<string, Sprite> eyesDic = new Dictionary<string, Sprite>();

	public List<Sprite> headPiecesList = new List<Sprite>();

	public Dictionary<string, Sprite> headPiecesDic = new Dictionary<string, Sprite>();

	public List<Sprite> headList = new List<Sprite>();

	public Dictionary<string, Sprite> headDic = new Dictionary<string, Sprite>();

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		if (GameResources.gameResources != this && GameResources.gameResources != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		GameResources.gameResources = this;
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	public void SetupDics()
	{
		if (this.loadedDics)
		{
			return;
		}
		this.gc = GameController.gameController;
		this.loadedDics = true;
		this.wallPrefabDic.Add("WallBorder", this.wallPrefabList[0]);
		this.wallPrefabDic.Add("WallBorderFront", this.wallPrefabList[1]);
		this.wallPrefabDic.Add("WallGlass", this.wallPrefabList[2]);
		this.wallPrefabDic.Add("WallGlassFront", this.wallPrefabList[3]);
		this.wallPrefabDic.Add("WallNormal", this.wallPrefabList[4]);
		this.wallPrefabDic.Add("WallNormalFront", this.wallPrefabList[5]);
		this.wallPrefabDic.Add("WallSteel", this.wallPrefabList[6]);
		this.wallPrefabDic.Add("WallSteelFront", this.wallPrefabList[7]);
		this.wallPrefabDic.Add("WallWood", this.wallPrefabList[8]);
		this.wallPrefabDic.Add("WallWoodFront", this.wallPrefabList[9]);
		this.objectPrefabDic.Add("AirConditioner", this.objectPrefabList[0]);
		this.objectPrefabDic.Add("AlarmButton", this.objectPrefabList[1]);
		this.objectPrefabDic.Add("Altar", this.objectPrefabList[2]);
		this.objectPrefabDic.Add("AmmoDispenser", this.objectPrefabList[3]);
		this.objectPrefabDic.Add("ArcadeGame", this.objectPrefabList[4]);
		this.objectPrefabDic.Add("Ash", this.objectPrefabList[5]);
		this.objectPrefabDic.Add("AugmentationBooth", this.objectPrefabList[6]);
		this.objectPrefabDic.Add("Barbecue", this.objectPrefabList[7]);
		this.objectPrefabDic.Add("BarbedWire", this.objectPrefabList[8]);
		this.objectPrefabDic.Add("Bars", this.objectPrefabList[9]);
		this.objectPrefabDic.Add("BarStool", this.objectPrefabList[10]);
		this.objectPrefabDic.Add("Bathtub", this.objectPrefabList[11]);
		this.objectPrefabDic.Add("Bed", this.objectPrefabList[12]);
		this.objectPrefabDic.Add("Bench", this.objectPrefabList[13]);
		this.objectPrefabDic.Add("Billboard", this.objectPrefabList[14]);
		this.objectPrefabDic.Add("Boulder", this.objectPrefabList[15]);
		this.objectPrefabDic.Add("BoulderSmall", this.objectPrefabList[16]);
		this.objectPrefabDic.Add("Bush", this.objectPrefabList[17]);
		this.objectPrefabDic.Add("Campfire", this.objectPrefabList[18]);
		this.objectPrefabDic.Add("CapsuleMachine", this.objectPrefabList[19]);
		this.objectPrefabDic.Add("Chair", this.objectPrefabList[20]);
		this.objectPrefabDic.Add("Chair2", this.objectPrefabList[21]);
		this.objectPrefabDic.Add("ChallengeSetter", this.objectPrefabList[22]);
		this.objectPrefabDic.Add("ChestBasic", this.objectPrefabList[23]);
		this.objectPrefabDic.Add("CloneMachine", this.objectPrefabList[24]);
		this.objectPrefabDic.Add("Computer", this.objectPrefabList[25]);
		this.objectPrefabDic.Add("CornerCombatHelper", this.objectPrefabList[26]);
		this.objectPrefabDic.Add("CornStalk", this.objectPrefabList[27]);
		this.objectPrefabDic.Add("Counter", this.objectPrefabList[28]);
		this.objectPrefabDic.Add("Crate", this.objectPrefabList[29]);
		this.objectPrefabDic.Add("Crusher", this.objectPrefabList[30]);
		this.objectPrefabDic.Add("DartTrap", this.objectPrefabList[31]);
		this.objectPrefabDic.Add("Door", this.objectPrefabList[32]);
		this.objectPrefabDic.Add("Elevator", this.objectPrefabList[33]);
		this.objectPrefabDic.Add("ExitPoint", this.objectPrefabList[34]);
		this.objectPrefabDic.Add("ExplodingBarrel", this.objectPrefabList[35]);
		this.objectPrefabDic.Add("Fan", this.objectPrefabList[36]);
		this.objectPrefabDic.Add("FanMoving", this.objectPrefabList[37]);
		this.objectPrefabDic.Add("FireballSpitter", this.objectPrefabList[38]);
		this.objectPrefabDic.Add("FireHydrant", this.objectPrefabList[39]);
		this.objectPrefabDic.Add("Fireplace", this.objectPrefabList[40]);
		this.objectPrefabDic.Add("FireSpewer", this.objectPrefabList[41]);
		this.objectPrefabDic.Add("FlameGrate", this.objectPrefabList[42]);
		this.objectPrefabDic.Add("FlamingBarrel", this.objectPrefabList[43]);
		this.objectPrefabDic.Add("FloorPenalty", this.objectPrefabList[44]);
		this.objectPrefabDic.Add("FreeItemMachine", this.objectPrefabList[45]);
		this.objectPrefabDic.Add("GasVent", this.objectPrefabList[46]);
		this.objectPrefabDic.Add("Generator", this.objectPrefabList[47]);
		this.objectPrefabDic.Add("Generator2", this.objectPrefabList[48]);
		this.objectPrefabDic.Add("Gravestone", this.objectPrefabList[49]);
		this.objectPrefabDic.Add("Jukebox", this.objectPrefabList[50]);
		this.objectPrefabDic.Add("KillerPlant", this.objectPrefabList[51]);
		this.objectPrefabDic.Add("Lamp", this.objectPrefabList[52]);
		this.objectPrefabDic.Add("Laser", this.objectPrefabList[53]);
		this.objectPrefabDic.Add("LaserEmitter", this.objectPrefabList[54]);
		this.objectPrefabDic.Add("LockedDoor", this.objectPrefabList[55]);
		this.objectPrefabDic.Add("Manhole", this.objectPrefabList[56]);
		this.objectPrefabDic.Add("Mine", this.objectPrefabList[57]);
		this.objectPrefabDic.Add("MineCart", this.objectPrefabList[58]);
		this.objectPrefabDic.Add("PawnShopMachine", this.objectPrefabList[59]);
		this.objectPrefabDic.Add("Pipe", this.objectPrefabList[60]);
		this.objectPrefabDic.Add("Plant", this.objectPrefabList[61]);
		this.objectPrefabDic.Add("PoliceBox", this.objectPrefabList[62]);
		this.objectPrefabDic.Add("PoolTable", this.objectPrefabList[63]);
		this.objectPrefabDic.Add("PowerBox", this.objectPrefabList[64]);
		this.objectPrefabDic.Add("Refrigerator", this.objectPrefabList[65]);
		this.objectPrefabDic.Add("Safe", this.objectPrefabList[66]);
		this.objectPrefabDic.Add("SatelliteDish", this.objectPrefabList[67]);
		this.objectPrefabDic.Add("SawBlade", this.objectPrefabList[68]);
		this.objectPrefabDic.Add("SecurityCam", this.objectPrefabList[69]);
		this.objectPrefabDic.Add("Shelf", this.objectPrefabList[70]);
		this.objectPrefabDic.Add("Sign", this.objectPrefabList[71]);
		this.objectPrefabDic.Add("SlimeBarrel", this.objectPrefabList[72]);
		this.objectPrefabDic.Add("SlimePuddle", this.objectPrefabList[73]);
		this.objectPrefabDic.Add("SlotMachine", this.objectPrefabList[74]);
		this.objectPrefabDic.Add("Speaker", this.objectPrefabList[75]);
		this.objectPrefabDic.Add("StartingPoint", this.objectPrefabList[76]);
		this.objectPrefabDic.Add("Stove", this.objectPrefabList[77]);
		this.objectPrefabDic.Add("SwitchBasic", this.objectPrefabList[78]);
		this.objectPrefabDic.Add("SwitchFloor", this.objectPrefabList[79]);
		this.objectPrefabDic.Add("Table", this.objectPrefabList[80]);
		this.objectPrefabDic.Add("TableBig", this.objectPrefabList[81]);
		this.objectPrefabDic.Add("Television", this.objectPrefabList[82]);
		this.objectPrefabDic.Add("Toilet", this.objectPrefabList[83]);
		this.objectPrefabDic.Add("Train", this.objectPrefabList[84]);
		this.objectPrefabDic.Add("Transmogrifier", this.objectPrefabList[85]);
		this.objectPrefabDic.Add("TrapDoor", this.objectPrefabList[86]);
		this.objectPrefabDic.Add("TrashCan", this.objectPrefabList[87]);
		this.objectPrefabDic.Add("Tree", this.objectPrefabList[88]);
		this.objectPrefabDic.Add("Tube", this.objectPrefabList[89]);
		this.objectPrefabDic.Add("Turntables", this.objectPrefabList[90]);
		this.objectPrefabDic.Add("Turret", this.objectPrefabList[91]);
		this.objectPrefabDic.Add("Unlocker", this.objectPrefabList[92]);
		this.objectPrefabDic.Add("WasteBasket", this.objectPrefabList[93]);
		this.objectPrefabDic.Add("WaterPump", this.objectPrefabList[94]);
		this.objectPrefabDic.Add("Well", this.objectPrefabList[95]);
		this.objectPrefabDic.Add("Window", this.objectPrefabList[96]);
		this.objectPrefabDic.Add("WindowBulletproof", this.objectPrefabList[97]);
		this.objectPrefabDic.Add("BridgeObject", this.objectPrefabList[98]);
		this.objectPrefabDic.Add("EventTriggerFloor", this.objectPrefabList[99]);
		this.objectPrefabDic.Add("MovieScreen", this.objectPrefabList[100]);
		this.objectPrefabDic.Add("LoadoutMachine", this.objectPrefabList[101]);
		this.objectPrefabDic.Add("VendorCart", this.objectPrefabList[102]);
		this.objectPrefabDic.Add("Fountain", this.objectPrefabList[103]);
		this.objectPrefabDic.Add("Statue", this.objectPrefabList[104]);
		this.objectPrefabDic.Add("LockdownWall", this.objectPrefabList[105]);
		this.objectPrefabDic.Add("ATMMachine", this.objectPrefabList[106]);
		this.objectPrefabDic.Add("SecurityBot", this.objectPrefabList[107]);
		this.objectPrefabDic.Add("Desk", this.objectPrefabList[108]);
		this.objectPrefabDic.Add("Podium", this.objectPrefabList[109]);
		this.objectPrefabDic.Add("AmbientObject", this.objectPrefabList[110]);
		this.objectPrefabDic.Add("LightObject", this.objectPrefabList[111]);
		this.wallDic.Add("Normal", this.wallList[0]);
		this.wallDic.Add("Border", this.wallList[1]);
		this.wallDic.Add("Wood", this.wallList[2]);
		this.wallDic.Add("Steel", this.wallList[3]);
		this.wallDic.Add("Cave", this.wallList[4]);
		this.wallDic.Add("Hedge", this.wallList[5]);
		this.wallDic.Add("Glass", this.wallList[6]);
		this.floorDic.Add("Bathhouse", this.floorList[0]);
		this.floorDic.Add("BathroomTile", this.floorList[1]);
		this.floorDic.Add("BlueRug", this.floorList[2]);
		this.floorDic.Add("BrickIndoor", this.floorList[3]);
		this.floorDic.Add("Canal", this.floorList[4]);
		this.floorDic.Add("CasinoFloor", this.floorList[5]);
		this.floorDic.Add("CaveFloor", this.floorList[6]);
		this.floorDic.Add("Checkerboard", this.floorList[7]);
		this.floorDic.Add("Checkerboard2", this.floorList[8]);
		this.floorDic.Add("CityParkFloor", this.floorList[9]);
		this.floorDic.Add("CleanTiles", this.floorList[10]);
		this.floorDic.Add("CleanTilesRaised", this.floorList[11]);
		this.floorDic.Add("ConveyorBelt", this.floorList[12]);
		this.floorDic.Add("DanceFloor", this.floorList[13]);
		this.floorDic.Add("DanceFloorRaised", this.floorList[14]);
		this.floorDic.Add("DarkBlueRug", this.floorList[15]);
		this.floorDic.Add("DirtFloor", this.floorList[16]);
		this.floorDic.Add("DirtyTiles", this.floorList[17]);
		this.floorDic.Add("DrugDenFloor", this.floorList[18]);
		this.floorDic.Add("ElectronicPlates", this.floorList[19]);
		this.floorDic.Add("Facility", this.floorList[20]);
		this.floorDic.Add("FactoryFloor", this.floorList[21]);
		this.floorDic.Add("GreenRug", this.floorList[22]);
		this.floorDic.Add("Gym", this.floorList[23]);
		this.floorDic.Add("HideoutFloor", this.floorList[24]);
		this.floorDic.Add("Hole", this.floorList[25]);
		this.floorDic.Add("HospitalFloor", this.floorList[26]);
		this.floorDic.Add("Ice", this.floorList[27]);
		this.floorDic.Add("IceRink", this.floorList[28]);
		this.floorDic.Add("Mall", this.floorList[29]);
		this.floorDic.Add("MetalFloor", this.floorList[30]);
		this.floorDic.Add("MetalPlates", this.floorList[31]);
		this.floorDic.Add("Muted", this.floorList[32]);
		this.floorDic.Add("Normal", this.floorList[33]);
		this.floorDic.Add("OfficeFloor", this.floorList[34]);
		this.floorDic.Add("Pool", this.floorList[35]);
		this.floorDic.Add("Posh", this.floorList[36]);
		this.floorDic.Add("PrisonFloor", this.floorList[37]);
		this.floorDic.Add("PurpleRug", this.floorList[38]);
		this.floorDic.Add("RedRug", this.floorList[39]);
		this.floorDic.Add("SmallTiles", this.floorList[40]);
		this.floorDic.Add("SolidPlates", this.floorList[41]);
		this.floorDic.Add("Water", this.floorList[42]);
		this.floorDic.Add("WoodClean", this.floorList[43]);
		this.floorDic.Add("WoodSlats", this.floorList[44]);
		this.floorDic.Add("FlamePit", this.floorList[45]);
		this.floorDic.Add("ArmoryFloor", this.floorList[46]);
		this.floorDic.Add("PoliceStationFloor", this.floorList[47]);
		this.floorDic.Add("BankFloor", this.floorList[48]);
		this.itemDic.Add("AccuracyMod", this.itemList[0]);
		this.itemDic.Add("AmmoProcessor", this.itemList[1]);
		this.itemDic.Add("AmmoStealer", this.itemList[2]);
		this.itemDic.Add("ArmorDurabilityDoubler", this.itemList[3]);
		this.itemDic.Add("AugmentationCanister", this.itemList[4]);
		this.itemDic.Add("Axe", this.itemList[5]);
		this.itemDic.Add("BaconCheeseburger", this.itemList[6]);
		this.itemDic.Add("Banana", this.itemList[7]);
		this.itemDic.Add("BananaPeel", this.itemList[8]);
		this.itemDic.Add("BaseballBat", this.itemList[9]);
		this.itemDic.Add("BearTrap", this.itemList[10]);
		this.itemDic.Add("BearTrapPark", this.itemList[11]);
		this.itemDic.Add("Beer", this.itemList[12]);
		this.itemDic.Add("BFG", this.itemList[13]);
		this.itemDic.Add("BigBomb", this.itemList[14]);
		this.itemDic.Add("Bite", this.itemList[15]);
		this.itemDic.Add("Blindenizer", this.itemList[16]);
		this.itemDic.Add("Blueprints", this.itemList[17]);
		this.itemDic.Add("BodyVanisher", this.itemList[18]);
		this.itemDic.Add("Boombox", this.itemList[19]);
		this.itemDic.Add("BraceletStrength", this.itemList[20]);
		this.itemDic.Add("Briefcase", this.itemList[21]);
		this.itemDic.Add("BulletproofVest", this.itemList[22]);
		this.itemDic.Add("Cannibalize", this.itemList[23]);
		this.itemDic.Add("CardboardBox", this.itemList[24]);
		this.itemDic.Add("Chainsaw", this.itemList[25]);
		this.itemDic.Add("Charge", this.itemList[26]);
		this.itemDic.Add("ChloroformHankie", this.itemList[27]);
		this.itemDic.Add("ChloroformHankieMelee", this.itemList[28]);
		this.itemDic.Add("CigaretteLighter", this.itemList[29]);
		this.itemDic.Add("Cigarettes", this.itemList[30]);
		this.itemDic.Add("CircuitBoard", this.itemList[31]);
		this.itemDic.Add("Cocaine", this.itemList[32]);
		this.itemDic.Add("Cocktail", this.itemList[33]);
		this.itemDic.Add("CodPiece", this.itemList[34]);
		this.itemDic.Add("Cologne", this.itemList[35]);
		this.itemDic.Add("CreateACharacter", this.itemList[36]);
		this.itemDic.Add("CritterUpper", this.itemList[37]);
		this.itemDic.Add("Crowbar", this.itemList[38]);
		this.itemDic.Add("CubeOfLampey", this.itemList[39]);
		this.itemDic.Add("CyanidePill", this.itemList[40]);
		this.itemDic.Add("Depossessor", this.itemList[41]);
		this.itemDic.Add("DoorDetonator", this.itemList[42]);
		this.itemDic.Add("DoorDetonatorEW", this.itemList[43]);
		this.itemDic.Add("DrinkMixer", this.itemList[44]);
		this.itemDic.Add("ElectroPill", this.itemList[45]);
		this.itemDic.Add("Enslave", this.itemList[46]);
		this.itemDic.Add("Evidence", this.itemList[47]);
		this.itemDic.Add("FireExtinguisher", this.itemList[48]);
		this.itemDic.Add("FireproofSuit", this.itemList[49]);
		this.itemDic.Add("FirstAidKit", this.itemList[50]);
		this.itemDic.Add("FirstAidKit2", this.itemList[51]);
		this.itemDic.Add("Fist", this.itemList[52]);
		this.itemDic.Add("FiveLeafClover", this.itemList[53]);
		this.itemDic.Add("Flamethrower", this.itemList[54]);
		this.itemDic.Add("Flask", this.itemList[55]);
		this.itemDic.Add("FoodProcessor", this.itemList[56]);
		this.itemDic.Add("ForceField", this.itemList[57]);
		this.itemDic.Add("FourLeafClover", this.itemList[58]);
		this.itemDic.Add("FreeItemVoucher", this.itemList[59]);
		this.itemDic.Add("FreezeRay", this.itemList[60]);
		this.itemDic.Add("FriendPhone", this.itemList[61]);
		this.itemDic.Add("Fud", this.itemList[62]);
		this.itemDic.Add("GasMask", this.itemList[63]);
		this.itemDic.Add("GhostBlaster", this.itemList[64]);
		this.itemDic.Add("Giantizer", this.itemList[65]);
		this.itemDic.Add("Giblet1", this.itemList[66]);
		this.itemDic.Add("Giblet2", this.itemList[67]);
		this.itemDic.Add("Giblet3", this.itemList[68]);
		this.itemDic.Add("Giblet4", this.itemList[69]);
		this.itemDic.Add("Giblet5", this.itemList[70]);
		this.itemDic.Add("GibletGhost1", this.itemList[71]);
		this.itemDic.Add("GibletGhost2", this.itemList[72]);
		this.itemDic.Add("GibletGhost3", this.itemList[73]);
		this.itemDic.Add("GibletGhost4", this.itemList[74]);
		this.itemDic.Add("GibletGhost5", this.itemList[75]);
		this.itemDic.Add("GibletIce1", this.itemList[76]);
		this.itemDic.Add("GibletIce2", this.itemList[77]);
		this.itemDic.Add("GrapplingHook", this.itemList[78]);
		this.itemDic.Add("Grenade", this.itemList[79]);
		this.itemDic.Add("GrenadeDizzy", this.itemList[80]);
		this.itemDic.Add("GrenadeEMP", this.itemList[81]);
		this.itemDic.Add("GrenadeKnocker", this.itemList[82]);
		this.itemDic.Add("HackingTool", this.itemList[83]);
		this.itemDic.Add("HamSandwich", this.itemList[84]);
		this.itemDic.Add("HandBasic", this.itemList[85]);
		this.itemDic.Add("Handcuffs", this.itemList[86]);
		this.itemDic.Add("HandcuffsMelee", this.itemList[87]);
		this.itemDic.Add("HardDrive", this.itemList[88]);
		this.itemDic.Add("HardHat", this.itemList[89]);
		this.itemDic.Add("Haterator", this.itemList[90]);
		this.itemDic.Add("HearingBlocker", this.itemList[91]);
		this.itemDic.Add("HiringVoucher", this.itemList[92]);
		this.itemDic.Add("HologramItem", this.itemList[93]);
		this.itemDic.Add("Hypnotizer", this.itemList[94]);
		this.itemDic.Add("Hypnotizer2", this.itemList[95]);
		this.itemDic.Add("IdentifyWand", this.itemList[96]);
		this.itemDic.Add("IncriminatingPhoto", this.itemList[97]);
		this.itemDic.Add("InvisibleLimitedItem", this.itemList[98]);
		this.itemDic.Add("ItemTeleporter", this.itemList[99]);
		this.itemDic.Add("Joke", this.itemList[100]);
		this.itemDic.Add("Key", this.itemList[101]);
		this.itemDic.Add("KeyCard", this.itemList[102]);
		this.itemDic.Add("KillerThrower", this.itemList[103]);
		this.itemDic.Add("KillProfiter", this.itemList[104]);
		this.itemDic.Add("KillProfiterAmmo", this.itemList[105]);
		this.itemDic.Add("KillProfiterHealth", this.itemList[106]);
		this.itemDic.Add("Knife", this.itemList[107]);
		this.itemDic.Add("LandMine", this.itemList[108]);
		this.itemDic.Add("Laptop", this.itemList[109]);
		this.itemDic.Add("LeafBlower", this.itemList[110]);
		this.itemDic.Add("Lockpick", this.itemList[111]);
		this.itemDic.Add("Lunge", this.itemList[112]);
		this.itemDic.Add("MacguffinMuffin", this.itemList[113]);
		this.itemDic.Add("MachineGun", this.itemList[114]);
		this.itemDic.Add("MagicLamp", this.itemList[115]);
		this.itemDic.Add("MeleeDurabilityDoubler", this.itemList[116]);
		this.itemDic.Add("MiniFridge", this.itemList[117]);
		this.itemDic.Add("Money", this.itemList[118]);
		this.itemDic.Add("MoneyA", this.itemList[119]);
		this.itemDic.Add("MoneyB", this.itemList[120]);
		this.itemDic.Add("MoneyC", this.itemList[121]);
		this.itemDic.Add("MoneySign", this.itemList[122]);
		this.itemDic.Add("MoodRing", this.itemList[123]);
		this.itemDic.Add("Necronomicon", this.itemList[124]);
		this.itemDic.Add("Note", this.itemList[125]);
		this.itemDic.Add("Nugget", this.itemList[126]);
		this.itemDic.Add("OilContainer", this.itemList[127]);
		this.itemDic.Add("ParalyzerTrap", this.itemList[128]);
		this.itemDic.Add("Pistol", this.itemList[129]);
		this.itemDic.Add("PlasmaSword", this.itemList[130]);
		this.itemDic.Add("PoliceBaton", this.itemList[131]);
		this.itemDic.Add("PortableSellOMatic", this.itemList[132]);
		this.itemDic.Add("Possess", this.itemList[133]);
		this.itemDic.Add("PropertyDeed", this.itemList[134]);
		this.itemDic.Add("QuickEscapeTeleporter", this.itemList[135]);
		this.itemDic.Add("Rag", this.itemList[136]);
		this.itemDic.Add("RagePoison", this.itemList[137]);
		this.itemDic.Add("RemoteControl", this.itemList[138]);
		this.itemDic.Add("ResurrectionShampoo", this.itemList[139]);
		this.itemDic.Add("Rock", this.itemList[140]);
		this.itemDic.Add("Rocket", this.itemList[141]);
		this.itemDic.Add("RocketLauncher", this.itemList[142]);
		this.itemDic.Add("RocketLauncherInf", this.itemList[143]);
		this.itemDic.Add("SafeBuster", this.itemList[144]);
		this.itemDic.Add("SafeCombination", this.itemList[145]);
		this.itemDic.Add("SafeCrackingTool", this.itemList[146]);
		this.itemDic.Add("Shotgun", this.itemList[147]);
		this.itemDic.Add("Shovel", this.itemList[148]);
		this.itemDic.Add("Shrinker", this.itemList[149]);
		this.itemDic.Add("ShrinkRay", this.itemList[150]);
		this.itemDic.Add("Shuriken", this.itemList[151]);
		this.itemDic.Add("SignedBaseball", this.itemList[152]);
		this.itemDic.Add("Silencer", this.itemList[153]);
		this.itemDic.Add("SixLeafClover", this.itemList[154]);
		this.itemDic.Add("SkeletonKey", this.itemList[155]);
		this.itemDic.Add("Slash", this.itemList[156]);
		this.itemDic.Add("SlaveHelmet", this.itemList[157]);
		this.itemDic.Add("SlaveHelmetRemote", this.itemList[158]);
		this.itemDic.Add("SlaveHelmetRemover", this.itemList[159]);
		this.itemDic.Add("Sledgehammer", this.itemList[160]);
		this.itemDic.Add("SniperRifle", this.itemList[161]);
		this.itemDic.Add("SoldierHelmet", this.itemList[162]);
		this.itemDic.Add("StealingGlove", this.itemList[163]);
		this.itemDic.Add("StealingGloveMelee", this.itemList[164]);
		this.itemDic.Add("Steroids", this.itemList[165]);
		this.itemDic.Add("Sword", this.itemList[166]);
		this.itemDic.Add("Syringe", this.itemList[167]);
		this.itemDic.Add("SyringeBlack", this.itemList[168]);
		this.itemDic.Add("SyringeBlue", this.itemList[169]);
		this.itemDic.Add("SyringeBrown", this.itemList[170]);
		this.itemDic.Add("SyringeCyan", this.itemList[171]);
		this.itemDic.Add("SyringeGreen", this.itemList[172]);
		this.itemDic.Add("SyringeGrey", this.itemList[173]);
		this.itemDic.Add("SyringeOrange", this.itemList[174]);
		this.itemDic.Add("SyringePink", this.itemList[175]);
		this.itemDic.Add("SyringePurple", this.itemList[176]);
		this.itemDic.Add("SyringeRed", this.itemList[177]);
		this.itemDic.Add("SyringeWhite", this.itemList[178]);
		this.itemDic.Add("SyringeYellow", this.itemList[179]);
		this.itemDic.Add("Taser", this.itemList[180]);
		this.itemDic.Add("Teleporter", this.itemList[181]);
		this.itemDic.Add("TimeBomb", this.itemList[182]);
		this.itemDic.Add("Tooth", this.itemList[183]);
		this.itemDic.Add("Toss", this.itemList[184]);
		this.itemDic.Add("TranquilizerGun", this.itemList[185]);
		this.itemDic.Add("Translator", this.itemList[186]);
		this.itemDic.Add("TripMine", this.itemList[187]);
		this.itemDic.Add("TutorialAbility", this.itemList[188]);
		this.itemDic.Add("TwitchMystery", this.itemList[189]);
		this.itemDic.Add("VoodooDoll", this.itemList[190]);
		this.itemDic.Add("WallBypasser", this.itemList[191]);
		this.itemDic.Add("WarpZoner", this.itemList[192]);
		this.itemDic.Add("WaterPistol", this.itemList[193]);
		this.itemDic.Add("WerewolfLunge", this.itemList[194]);
		this.itemDic.Add("WerewolfTransform", this.itemList[195]);
		this.itemDic.Add("Whiskey", this.itemList[196]);
		this.itemDic.Add("Will", this.itemList[197]);
		this.itemDic.Add("WindowCutter", this.itemList[198]);
		this.itemDic.Add("Wrench", this.itemList[199]);
		this.itemDic.Add("ZombieSpit", this.itemList[200]);
		this.itemDic.Add("FireHelmet", this.itemList[201]);
		this.itemDic.Add("Duster", this.itemList[202]);
		this.itemDic.Add("MayorHat", this.itemList[203]);
		this.itemDic.Add("MayorBadge", this.itemList[204]);
		this.itemDic.Add("ResearchGun", this.itemList[205]);
		this.itemDic.Add("HotFud", this.itemList[206]);
		this.itemDic.Add("MayorEvidence", this.itemList[207]);
		this.itemDic.Add("WaterCannon", this.itemList[208]);
		this.itemDic.Add("WaterCannonMelee", this.itemList[209]);
		this.itemDic.Add("MolotovCocktail", this.itemList[210]);
		this.itemDic.Add("Arm", this.itemList[211]);
		this.itemDic.Add("MonkeyBarrel", this.itemList[212]);
		this.itemDic.Add("AmmoCapacityMod", this.itemList[213]);
		this.itemDic.Add("RateOfFireMod", this.itemList[214]);
		this.itemDic.Add("BodySwapper", this.itemList[215]);
		this.itemDic.Add("ExplosiveStimulator", this.itemList[216]);
		this.itemDic.Add("Fireworks", this.itemList[217]);
		this.itemDic.Add("WalkieTalkie", this.itemList[218]);
		this.itemDic.Add("MemoryEraser", this.itemList[219]);
		this.itemDic.Add("GrenadeWarp", this.itemList[220]);
		this.itemDic.Add("BloodBag", this.itemList[221]);
		this.itemDic.Add("RubberBulletsMod", this.itemList[222]);
		this.itemDic.Add("Antidote", this.itemList[223]);
		this.itemDic.Add("BooUrn", this.itemList[224]);
		this.itemDic.Add("Revolver", this.itemList[225]);
		this.itemDic.Add("PowerSap", this.itemList[226]);
		this.itemDic.Add("Stomp", this.itemList[227]);
		this.itemDic.Add("BodyguardTether", this.itemList[228]);
		this.itemDic.Add("BloodTransfusionKit", this.itemList[229]);
		this.itemDic.Add("CourierPackage", this.itemList[230]);
		this.itemDic.Add("DeliveryApp", this.itemList[231]);
		this.itemDic.Add("CourierPackageBroken", this.itemList[232]);
		this.itemDic.Add("MindControl", this.itemList[233]);
		this.itemDic.Add("MechTransform", this.itemList[234]);
		this.itemDic.Add("BombTrigger", this.itemList[235]);
		this.itemDic.Add("BombMaker", this.itemList[236]);
		this.itemDic.Add("RemoteBomb", this.itemList[237]);
		this.itemDic.Add("LaserGun", this.itemList[238]);
		this.itemDic.Add("MechTransformIndicator", this.itemList[239]);
		this.itemDic.Add("LaserGunMelee", this.itemList[240]);
		this.itemDic.Add("MechTransformItem", this.itemList[241]);
		this.objectDic.Add("AirConditioner", this.objectList[0]);
		this.objectDic.Add("AlarmButton", this.objectList[1]);
		this.objectDic.Add("Altar", this.objectList[2]);
		this.objectDic.Add("AmmoDispenser", this.objectList[3]);
		this.objectDic.Add("ArcadeGame", this.objectList[4]);
		this.objectDic.Add("Barbecue", this.objectList[5]);
		this.objectDic.Add("BarbedWire", this.objectList[6]);
		this.objectDic.Add("Bars", this.objectList[7]);
		this.objectDic.Add("BarStool", this.objectList[8]);
		this.objectDic.Add("Bathtub", this.objectList[9]);
		this.objectDic.Add("Bed", this.objectList[10]);
		this.objectDic.Add("Bench", this.objectList[11]);
		this.objectDic.Add("Billboard", this.objectList[12]);
		this.objectDic.Add("Boulder", this.objectList[13]);
		this.objectDic.Add("BoulderSmall", this.objectList[14]);
		this.objectDic.Add("BoulderSmall2", this.objectList[15]);
		this.objectDic.Add("Bush", this.objectList[16]);
		this.objectDic.Add("Campfire", this.objectList[17]);
		this.objectDic.Add("CapsuleMachine", this.objectList[18]);
		this.objectDic.Add("Chair", this.objectList[19]);
		this.objectDic.Add("Chair2", this.objectList[20]);
		this.objectDic.Add("ChestBasic", this.objectList[21]);
		this.objectDic.Add("CloneMachine", this.objectList[22]);
		this.objectDic.Add("Computer", this.objectList[23]);
		this.objectDic.Add("CornStalk", this.objectList[24]);
		this.objectDic.Add("Counter", this.objectList[25]);
		this.objectDic.Add("Crate", this.objectList[26]);
		this.objectDic.Add("Crusher", this.objectList[27]);
		this.objectDic.Add("Door", this.objectList[28]);
		this.objectDic.Add("DoorLocked", this.objectList[29]);
		this.objectDic.Add("DoorNoEntry", this.objectList[30]);
		this.objectDic.Add("Elevator", this.objectList[31]);
		this.objectDic.Add("ExplodingBarrel", this.objectList[32]);
		this.objectDic.Add("FireballSpitter", this.objectList[33]);
		this.objectDic.Add("FireHydrant", this.objectList[34]);
		this.objectDic.Add("Fireplace", this.objectList[35]);
		this.objectDic.Add("FireSpewer", this.objectList[36]);
		this.objectDic.Add("FlameGrate", this.objectList[37]);
		this.objectDic.Add("FlamingBarrel", this.objectList[38]);
		this.objectDic.Add("FreeItemMachine", this.objectList[39]);
		this.objectDic.Add("GasVent", this.objectList[40]);
		this.objectDic.Add("Generator", this.objectList[41]);
		this.objectDic.Add("Generator2", this.objectList[42]);
		this.objectDic.Add("Gravestone", this.objectList[43]);
		this.objectDic.Add("Jukebox", this.objectList[44]);
		this.objectDic.Add("KillerPlant", this.objectList[45]);
		this.objectDic.Add("Lamp", this.objectList[46]);
		this.objectDic.Add("Laser", this.objectList[47]);
		this.objectDic.Add("LaserEmitter", this.objectList[48]);
		this.objectDic.Add("Manhole", this.objectList[49]);
		this.objectDic.Add("MetalDetector", this.objectList[50]);
		this.objectDic.Add("Mine", this.objectList[51]);
		this.objectDic.Add("MineCart", this.objectList[52]);
		this.objectDic.Add("PawnShopMachine", this.objectList[53]);
		this.objectDic.Add("Pipe", this.objectList[54]);
		this.objectDic.Add("Plant", this.objectList[55]);
		this.objectDic.Add("PoliceBox", this.objectList[56]);
		this.objectDic.Add("PoolTable", this.objectList[57]);
		this.objectDic.Add("PowerBox", this.objectList[58]);
		this.objectDic.Add("Refrigerator", this.objectList[59]);
		this.objectDic.Add("Safe", this.objectList[60]);
		this.objectDic.Add("SatelliteDish", this.objectList[61]);
		this.objectDic.Add("SawBlade", this.objectList[62]);
		this.objectDic.Add("SecurityCam", this.objectList[63]);
		this.objectDic.Add("Shelf", this.objectList[64]);
		this.objectDic.Add("Sign", this.objectList[65]);
		this.objectDic.Add("SlimeBarrel", this.objectList[66]);
		this.objectDic.Add("SlimePuddle", this.objectList[67]);
		this.objectDic.Add("SlotMachine", this.objectList[68]);
		this.objectDic.Add("Speaker", this.objectList[69]);
		this.objectDic.Add("Stove", this.objectList[70]);
		this.objectDic.Add("SwitchBasic", this.objectList[71]);
		this.objectDic.Add("SwitchFloor", this.objectList[72]);
		this.objectDic.Add("Table", this.objectList[73]);
		this.objectDic.Add("TableBig", this.objectList[74]);
		this.objectDic.Add("Television", this.objectList[75]);
		this.objectDic.Add("Toilet", this.objectList[76]);
		this.objectDic.Add("Train", this.objectList[77]);
		this.objectDic.Add("TrapDoor", this.objectList[78]);
		this.objectDic.Add("TrashCan", this.objectList[79]);
		this.objectDic.Add("Tree", this.objectList[80]);
		this.objectDic.Add("Tube", this.objectList[81]);
		this.objectDic.Add("Turntables", this.objectList[82]);
		this.objectDic.Add("Turret", this.objectList[83]);
		this.objectDic.Add("WasteBasket", this.objectList[84]);
		this.objectDic.Add("Well", this.objectList[85]);
		this.objectDic.Add("Window", this.objectList[86]);
		this.objectDic.Add("WaterPump", this.objectList[87]);
		this.objectDic.Add("LoadoutMachine", this.objectList[88]);
		this.objectDic.Add("VendorCart", this.objectList[89]);
		this.objectDic.Add("Fountain", this.objectList[90]);
		this.objectDic.Add("Statue", this.objectList[91]);
		this.objectDic.Add("LockdownWall", this.objectList[92]);
		this.objectDic.Add("ATMMachine", this.objectList[93]);
		this.objectDic.Add("SecurityBot", this.objectList[94]);
		this.objectDic.Add("DeportationCenter", this.objectList[95]);
		this.objectDic.Add("ConfiscationCenter", this.objectList[96]);
		this.objectDic.Add("Desk", this.objectList[97]);
		this.objectDic.Add("Podium", this.objectList[98]);
		this.objectDic.Add("SwitchBasic2", this.objectList[99]);
		this.objectDic.Add("AugmentationBooth", this.objectList[100]);
		this.objectDic.Add("MovieScreen", this.objectList[101]);
		this.objectDic.Add("EventTriggerFloor", this.objectList[102]);
		this.bodyDic.Add("AssassinS", this.bodyList[0]);
		this.bodyDic.Add("AthleteS", this.bodyList[1]);
		this.bodyDic.Add("BartenderS", this.bodyList[2]);
		this.bodyDic.Add("BouncerS", this.bodyList[3]);
		this.bodyDic.Add("BusinessmanS", this.bodyList[4]);
		this.bodyDic.Add("CannibalS", this.bodyList[5]);
		this.bodyDic.Add("ComedianS", this.bodyList[6]);
		if (this.gc.chineseVersion)
		{
			this.bodyDic.Add("CopS", this.bodyList[74]);
		}
		else
		{
			this.bodyDic.Add("CopS", this.bodyList[7]);
		}
		this.bodyDic.Add("DoctorS", this.bodyList[8]);
		this.bodyDic.Add("DrugDealerS", this.bodyList[9]);
		this.bodyDic.Add("GangbangerS", this.bodyList[10]);
		this.bodyDic.Add("GangbangerBS", this.bodyList[11]);
		this.bodyDic.Add("GenericS", this.bodyList[12]);
		this.bodyDic.Add("GorillaS", this.bodyList[13]);
		this.bodyDic.Add("GuardS", this.bodyList[14]);
		this.bodyDic.Add("HackerS", this.bodyList[15]);
		this.bodyDic.Add("HoboS", this.bodyList[16]);
		this.bodyDic.Add("HologramS", this.bodyList[17]);
		this.bodyDic.Add("OfficeDroneS", this.bodyList[18]);
		this.bodyDic.Add("ResistanceLeaderS", this.bodyList[19]);
		this.bodyDic.Add("RobotS", this.bodyList[20]);
		this.bodyDic.Add("ScientistS", this.bodyList[21]);
		this.bodyDic.Add("ShapeShifterS", this.bodyList[22]);
		this.bodyDic.Add("ShopkeeperS", this.bodyList[23]);
		this.bodyDic.Add("SlaveS", this.bodyList[24]);
		this.bodyDic.Add("SlavemasterS", this.bodyList[25]);
		this.bodyDic.Add("SoldierS", this.bodyList[26]);
		if (this.gc.chineseVersion)
		{
			this.bodyDic.Add("ThiefS", this.bodyList[78]);
		}
		else
		{
			this.bodyDic.Add("ThiefS", this.bodyList[27]);
		}
		this.bodyDic.Add("VampireS", this.bodyList[28]);
		this.bodyDic.Add("WerewolfS", this.bodyList[29]);
		this.bodyDic.Add("WerewolfBS", this.bodyList[30]);
		this.bodyDic.Add("WorkerS", this.bodyList[31]);
		this.bodyDic.Add("WrestlerS", this.bodyList[32]);
		this.bodyDic.Add("ZombieS", this.bodyList[33]);
		this.bodyDic.Add("AssassinSE", this.bodyList[34]);
		this.bodyDic.Add("AthleteSE", this.bodyList[35]);
		this.bodyDic.Add("BartenderSE", this.bodyList[36]);
		this.bodyDic.Add("BouncerSE", this.bodyList[37]);
		this.bodyDic.Add("BusinessmanSE", this.bodyList[38]);
		this.bodyDic.Add("CannibalSE", this.bodyList[39]);
		this.bodyDic.Add("ComedianSE", this.bodyList[40]);
		if (this.gc.chineseVersion)
		{
			this.bodyDic.Add("CopSE", this.bodyList[75]);
		}
		else
		{
			this.bodyDic.Add("CopSE", this.bodyList[41]);
		}
		this.bodyDic.Add("DoctorSE", this.bodyList[42]);
		this.bodyDic.Add("DrugDealerSE", this.bodyList[43]);
		this.bodyDic.Add("GangbangerSE", this.bodyList[44]);
		this.bodyDic.Add("GangbangerBSE", this.bodyList[45]);
		this.bodyDic.Add("GenericSE", this.bodyList[46]);
		this.bodyDic.Add("GorillaSE", this.bodyList[47]);
		this.bodyDic.Add("GuardSE", this.bodyList[48]);
		this.bodyDic.Add("HackerSE", this.bodyList[49]);
		this.bodyDic.Add("HoboSE", this.bodyList[50]);
		this.bodyDic.Add("HologramSE", this.bodyList[51]);
		this.bodyDic.Add("OfficeDroneSE", this.bodyList[52]);
		this.bodyDic.Add("ResistanceLeaderSE", this.bodyList[53]);
		this.bodyDic.Add("RobotSE", this.bodyList[54]);
		this.bodyDic.Add("ScientistSE", this.bodyList[55]);
		this.bodyDic.Add("ShapeShifterSE", this.bodyList[56]);
		this.bodyDic.Add("ShopkeeperSE", this.bodyList[57]);
		this.bodyDic.Add("SlaveSE", this.bodyList[58]);
		this.bodyDic.Add("SlavemasterSE", this.bodyList[59]);
		this.bodyDic.Add("SoldierSE", this.bodyList[60]);
		if (this.gc.chineseVersion)
		{
			this.bodyDic.Add("ThiefSE", this.bodyList[79]);
		}
		else
		{
			this.bodyDic.Add("ThiefSE", this.bodyList[61]);
		}
		this.bodyDic.Add("VampireSE", this.bodyList[62]);
		this.bodyDic.Add("WerewolfSE", this.bodyList[63]);
		this.bodyDic.Add("WerewolfBSE", this.bodyList[64]);
		this.bodyDic.Add("WorkerSE", this.bodyList[65]);
		this.bodyDic.Add("WrestlerSE", this.bodyList[66]);
		this.bodyDic.Add("ZombieSE", this.bodyList[67]);
		this.bodyDic.Add("MafiaS", this.bodyList[68]);
		this.bodyDic.Add("MafiaSE", this.bodyList[69]);
		if (this.gc.chineseVersion)
		{
			this.bodyDic.Add("Cop2S", this.bodyList[76]);
			this.bodyDic.Add("Cop2SE", this.bodyList[77]);
		}
		else
		{
			this.bodyDic.Add("Cop2S", this.bodyList[70]);
			this.bodyDic.Add("Cop2SE", this.bodyList[71]);
		}
		this.bodyDic.Add("UpperCrusterS", this.bodyList[72]);
		this.bodyDic.Add("UpperCrusterSE", this.bodyList[73]);
		this.bodyDic.Add("MusicianS", this.bodyList[80]);
		this.bodyDic.Add("MusicianSE", this.bodyList[81]);
		this.bodyDic.Add("ClerkS", this.bodyList[82]);
		this.bodyDic.Add("ClerkSE", this.bodyList[83]);
		this.bodyDic.Add("ButlerBotS", this.bodyList[84]);
		this.bodyDic.Add("ButlerBotSE", this.bodyList[85]);
		this.bodyDic.Add("CopBotS", this.bodyList[86]);
		this.bodyDic.Add("CopBotSE", this.bodyList[87]);
		this.bodyDic.Add("AlienS", this.bodyList[88]);
		this.bodyDic.Add("AlienSE", this.bodyList[89]);
		this.bodyDic.Add("CultistS", this.bodyList[90]);
		this.bodyDic.Add("CultistSE", this.bodyList[91]);
		this.bodyDic.Add("FirefighterS", this.bodyList[92]);
		this.bodyDic.Add("FirefighterSE", this.bodyList[93]);
		this.bodyDic.Add("MayorS", this.bodyList[94]);
		this.bodyDic.Add("MayorSE", this.bodyList[95]);
		this.bodyDic.Add("Guard2S", this.bodyList[96]);
		this.bodyDic.Add("Guard2SE", this.bodyList[97]);
		this.bodyDic.Add("GhostS", this.bodyList[98]);
		this.bodyDic.Add("GhostSE", this.bodyList[99]);
		this.bodyDic.Add("RobotPlayerS", this.bodyList[100]);
		this.bodyDic.Add("RobotPlayerSE", this.bodyList[101]);
		this.bodyDic.Add("CourierS", this.bodyList[102]);
		this.bodyDic.Add("CourierSE", this.bodyList[103]);
		this.bodyDic.Add("MechPilotS", this.bodyList[104]);
		this.bodyDic.Add("MechPilotSE", this.bodyList[105]);
		this.bodyDic.Add("MechFilledS", this.bodyList[106]);
		this.bodyDic.Add("MechFilledSE", this.bodyList[107]);
		this.bodyDic.Add("MechEmptyS", this.bodyList[106]);
		this.bodyDic.Add("MechEmptySE", this.bodyList[107]);
		this.bodyDic.Add("DemolitionistS", this.bodyList[108]);
		this.bodyDic.Add("DemolitionistSE", this.bodyList[109]);
		this.bodyGDic.Add("G_AssassinS", this.bodyGList[0]);
		this.bodyGDic.Add("G_AthleteS", this.bodyGList[1]);
		this.bodyGDic.Add("G_BartenderS", this.bodyGList[2]);
		this.bodyGDic.Add("G_BouncerS", this.bodyGList[3]);
		this.bodyGDic.Add("G_BusinessmanS", this.bodyGList[4]);
		this.bodyGDic.Add("G_CannibalS", this.bodyGList[5]);
		this.bodyGDic.Add("G_ComedianS", this.bodyGList[6]);
		this.bodyGDic.Add("G_CopS", this.bodyGList[7]);
		this.bodyGDic.Add("G_DoctorS", this.bodyGList[8]);
		this.bodyGDic.Add("G_DrugDealerS", this.bodyGList[9]);
		this.bodyGDic.Add("G_GangbangerS", this.bodyGList[10]);
		this.bodyGDic.Add("G_GenericS", this.bodyGList[11]);
		this.bodyGDic.Add("G_GorillaS", this.bodyGList[12]);
		this.bodyGDic.Add("G_GuardS", this.bodyGList[13]);
		this.bodyGDic.Add("G_HackerS", this.bodyGList[14]);
		this.bodyGDic.Add("G_HoboS", this.bodyGList[15]);
		this.bodyGDic.Add("G_OfficeDroneS", this.bodyGList[16]);
		this.bodyGDic.Add("G_ResistanceLeaderS", this.bodyGList[17]);
		this.bodyGDic.Add("G_RobotS", this.bodyGList[18]);
		this.bodyGDic.Add("G_ScientistS", this.bodyGList[19]);
		this.bodyGDic.Add("G_ShopkeeperS", this.bodyGList[20]);
		this.bodyGDic.Add("G_SlaveS", this.bodyGList[21]);
		this.bodyGDic.Add("G_SlavemasterS", this.bodyGList[22]);
		this.bodyGDic.Add("G_SoldierS", this.bodyGList[23]);
		this.bodyGDic.Add("G_ThiefS", this.bodyGList[24]);
		this.bodyGDic.Add("G_VampireS", this.bodyGList[25]);
		this.bodyGDic.Add("G_WerewolfBS", this.bodyGList[26]);
		this.bodyGDic.Add("G_WorkerS", this.bodyGList[27]);
		this.bodyGDic.Add("G_WrestlerS", this.bodyGList[28]);
		this.bodyGDic.Add("G_MafiaS", this.bodyGList[29]);
		this.bodyGDic.Add("G_Cop2S", this.bodyGList[30]);
		this.bodyGDic.Add("G_UpperCrusterS", this.bodyGList[31]);
		this.bodyGDic.Add("G_MusicianS", this.bodyGList[32]);
		this.bodyGDic.Add("G_ClerkS", this.bodyGList[33]);
		this.bodyGDic.Add("G_ButlerBotS", this.bodyGList[34]);
		this.bodyGDic.Add("G_CopBotS", this.bodyGList[35]);
		this.bodyGDic.Add("G_CultistS", this.bodyGList[36]);
		this.bodyGDic.Add("G_FirefighterS", this.bodyGList[37]);
		this.bodyGDic.Add("G_MayorS", this.bodyGList[38]);
		this.bodyGDic.Add("G_RobotPlayerS", this.bodyGList[39]);
		this.bodyGDic.Add("G_CourierPlayerS", this.bodyGList[40]);
		this.bodyGDic.Add("G_MechPilotS", this.bodyGList[41]);
		this.bodyGDic.Add("G_MechFilledS", this.bodyGList[42]);
		this.bodyGDic.Add("G_MechEmptyS", this.bodyGList[42]);
		this.bodyGDic.Add("G_DemolitionistS", this.bodyGList[43]);
		this.hairDic.Add("AfroS", this.hairList[0]);
		this.hairDic.Add("AfroS_U", this.hairList[1]);
		this.hairDic.Add("AssassinMaskS", this.hairList[2]);
		this.hairDic.Add("BaldS", this.hairList[3]);
		this.hairDic.Add("BaldingS", this.hairList[4]);
		this.hairDic.Add("BangsLongS", this.hairList[5]);
		this.hairDic.Add("BangsLongS_U", this.hairList[6]);
		this.hairDic.Add("BangsMediumS", this.hairList[7]);
		this.hairDic.Add("BangsMediumS_U", this.hairList[8]);
		this.hairDic.Add("CurtainsS", this.hairList[9]);
		this.hairDic.Add("CutoffS", this.hairList[10]);
		this.hairDic.Add("CutoffS_U", this.hairList[11]);
		this.hairDic.Add("FlatLongS", this.hairList[12]);
		this.hairDic.Add("FlatLongS_U", this.hairList[13]);
		this.hairDic.Add("GorillaHeadS", this.hairList[14]);
		this.hairDic.Add("HoboBeardS", this.hairList[15]);
		this.hairDic.Add("HologramHeadS", this.hairList[16]);
		this.hairDic.Add("HoodieS", this.hairList[17]);
		this.hairDic.Add("LeiaS", this.hairList[18]);
		this.hairDic.Add("LeiaS_U", this.hairList[19]);
		this.hairDic.Add("MessyLongS", this.hairList[20]);
		this.hairDic.Add("MessyLongS_U", this.hairList[21]);
		this.hairDic.Add("MilitaryS", this.hairList[22]);
		this.hairDic.Add("MohawkS", this.hairList[23]);
		this.hairDic.Add("MohawkS_U", this.hairList[24]);
		this.hairDic.Add("NormalS", this.hairList[25]);
		this.hairDic.Add("NormalHighS", this.hairList[26]);
		this.hairDic.Add("PompadourS", this.hairList[27]);
		this.hairDic.Add("PompadourS_U", this.hairList[28]);
		this.hairDic.Add("PonytailS", this.hairList[29]);
		this.hairDic.Add("PonytailS_U", this.hairList[30]);
		this.hairDic.Add("PuffyLongS", this.hairList[31]);
		this.hairDic.Add("PuffyLongS_U", this.hairList[32]);
		this.hairDic.Add("PuffyShortS", this.hairList[33]);
		this.hairDic.Add("PuffyShortS_U", this.hairList[34]);
		this.hairDic.Add("RobotHeadS", this.hairList[35]);
		this.hairDic.Add("SidewinderS", this.hairList[36]);
		this.hairDic.Add("SlavemasterMaskS", this.hairList[37]);
		this.hairDic.Add("SpikyS", this.hairList[38]);
		this.hairDic.Add("SpikyS_U", this.hairList[39]);
		this.hairDic.Add("SpikyShortS", this.hairList[40]);
		this.hairDic.Add("SpikyShortS_U", this.hairList[41]);
		this.hairDic.Add("SuaveS", this.hairList[42]);
		this.hairDic.Add("WaveS", this.hairList[43]);
		this.hairDic.Add("WaveS_U", this.hairList[44]);
		this.hairDic.Add("WerewolfHeadS", this.hairList[45]);
		this.hairDic.Add("AfroSE", this.hairList[46]);
		this.hairDic.Add("AfroSE_U", this.hairList[47]);
		this.hairDic.Add("AssassinMaskSE", this.hairList[48]);
		this.hairDic.Add("BaldSE", this.hairList[49]);
		this.hairDic.Add("BaldingSE", this.hairList[50]);
		this.hairDic.Add("BangsLongSE", this.hairList[51]);
		this.hairDic.Add("BangsLongSE_U", this.hairList[52]);
		this.hairDic.Add("BangsMediumSE", this.hairList[53]);
		this.hairDic.Add("BangsMediumSE_U", this.hairList[54]);
		this.hairDic.Add("CurtainsSE", this.hairList[55]);
		this.hairDic.Add("CutoffSE", this.hairList[56]);
		this.hairDic.Add("CutoffSE_U", this.hairList[57]);
		this.hairDic.Add("FlatLongSE", this.hairList[58]);
		this.hairDic.Add("FlatLongSE_U", this.hairList[59]);
		this.hairDic.Add("GorillaHeadSE", this.hairList[60]);
		this.hairDic.Add("HoboBeardSE", this.hairList[61]);
		this.hairDic.Add("HoodieSE", this.hairList[62]);
		this.hairDic.Add("LeiaSE", this.hairList[63]);
		this.hairDic.Add("LeiaSE_U", this.hairList[64]);
		this.hairDic.Add("MessyLongSE", this.hairList[65]);
		this.hairDic.Add("MessyLongSE_U", this.hairList[66]);
		this.hairDic.Add("MilitarySE", this.hairList[67]);
		this.hairDic.Add("MohawkSE", this.hairList[68]);
		this.hairDic.Add("MohawkSE_U", this.hairList[69]);
		this.hairDic.Add("NormalSE", this.hairList[70]);
		this.hairDic.Add("NormalHighSE", this.hairList[71]);
		this.hairDic.Add("PompadourSE", this.hairList[72]);
		this.hairDic.Add("PompadourSE_U", this.hairList[73]);
		this.hairDic.Add("PonytailSE", this.hairList[74]);
		this.hairDic.Add("PonytailSE_U", this.hairList[75]);
		this.hairDic.Add("PuffyLongSE", this.hairList[76]);
		this.hairDic.Add("PuffyLongSE_U", this.hairList[77]);
		this.hairDic.Add("PuffyShortSE", this.hairList[78]);
		this.hairDic.Add("PuffyShortSE_U", this.hairList[79]);
		this.hairDic.Add("RobotHeadSE", this.hairList[80]);
		this.hairDic.Add("SidewinderSE", this.hairList[81]);
		this.hairDic.Add("SlavemasterMaskSE", this.hairList[82]);
		this.hairDic.Add("SpikySE", this.hairList[83]);
		this.hairDic.Add("SpikySE_U", this.hairList[84]);
		this.hairDic.Add("SpikyShortSE", this.hairList[85]);
		this.hairDic.Add("SpikyShortSE_U", this.hairList[86]);
		this.hairDic.Add("SuaveSE", this.hairList[87]);
		this.hairDic.Add("WaveSE", this.hairList[88]);
		this.hairDic.Add("WaveSE_U", this.hairList[89]);
		this.hairDic.Add("WerewolfHeadSE", this.hairList[90]);
		this.hairDic.Add("ButlerBotHeadS", this.hairList[91]);
		this.hairDic.Add("ButlerBotHeadSE", this.hairList[92]);
		this.hairDic.Add("CopBotHeadS", this.hairList[93]);
		this.hairDic.Add("CopBotHeadSE", this.hairList[94]);
		this.hairDic.Add("AlienHeadS", this.hairList[95]);
		this.hairDic.Add("AlienHeadSE", this.hairList[96]);
		this.hairDic.Add("SlavemasterMaskSpecialS", this.hairList[97]);
		this.hairDic.Add("RobotPlayerHeadS", this.hairList[98]);
		this.hairDic.Add("RobotPlayerHeadSE", this.hairList[99]);
		this.facialHairDic.Add("BeardS", this.facialHairList[0]);
		this.facialHairDic.Add("MustacheS", this.facialHairList[1]);
		this.facialHairDic.Add("MustacheCircusS", this.facialHairList[2]);
		this.facialHairDic.Add("MustacheRedneckS", this.facialHairList[3]);
		this.facialHairDic.Add("BeardSE", this.facialHairList[4]);
		this.facialHairDic.Add("MustacheSE", this.facialHairList[5]);
		this.facialHairDic.Add("MustacheCircusSE", this.facialHairList[6]);
		this.facialHairDic.Add("MustacheRedneckSE", this.facialHairList[7]);
		this.facialHairDic.Add("NoneS", this.facialHairList[8]);
		this.facialHairDic.Add("NoneSE", this.facialHairList[9]);
		this.eyesDic.Add("EyesCannibalS", this.eyesList[0]);
		this.eyesDic.Add("EyesDeadS", this.eyesList[1]);
		this.eyesDic.Add("EyesS", this.eyesList[2]);
		this.eyesDic.Add("EyesWideS", this.eyesList[3]);
		this.eyesDic.Add("EyesZombieS", this.eyesList[4]);
		this.eyesDic.Add("EyesCannibalSE", this.eyesList[5]);
		this.eyesDic.Add("EyesDeadSE", this.eyesList[6]);
		this.eyesDic.Add("EyesSE", this.eyesList[7]);
		this.eyesDic.Add("EyesWideSE", this.eyesList[8]);
		this.eyesDic.Add("EyesZombieSE", this.eyesList[9]);
		this.eyesDic.Add("EyesNarrowS", this.eyesList[10]);
		this.eyesDic.Add("EyesNarrowSE", this.eyesList[11]);
		if (this.gc.chineseVersion)
		{
			this.headPiecesDic.Add("CopHatS", this.headPiecesList[26]);
		}
		else
		{
			this.headPiecesDic.Add("CopHatS", this.headPiecesList[0]);
		}
		this.headPiecesDic.Add("DoctorHeadLampS", this.headPiecesList[1]);
		this.headPiecesDic.Add("GasMaskS", this.headPiecesList[2]);
		this.headPiecesDic.Add("HackerGlassesS", this.headPiecesList[3]);
		this.headPiecesDic.Add("HardHatS", this.headPiecesList[4]);
		this.headPiecesDic.Add("HatBlueS", this.headPiecesList[5]);
		this.headPiecesDic.Add("HatRedS", this.headPiecesList[6]);
		this.headPiecesDic.Add("SlaveHelmetS", this.headPiecesList[7]);
		this.headPiecesDic.Add("SoldierHelmetS", this.headPiecesList[8]);
		this.headPiecesDic.Add("SunglassesS", this.headPiecesList[9]);
		this.headPiecesDic.Add("ThiefHatS", this.headPiecesList[10]);
		if (this.gc.chineseVersion)
		{
			this.headPiecesDic.Add("CopHatSE", this.headPiecesList[27]);
		}
		else
		{
			this.headPiecesDic.Add("CopHatSE", this.headPiecesList[11]);
		}
		this.headPiecesDic.Add("DoctorHeadLampSE", this.headPiecesList[12]);
		this.headPiecesDic.Add("GasMaskSE", this.headPiecesList[13]);
		this.headPiecesDic.Add("HackerGlassesSE", this.headPiecesList[14]);
		this.headPiecesDic.Add("HardHatSE", this.headPiecesList[15]);
		this.headPiecesDic.Add("HatBlueSE", this.headPiecesList[16]);
		this.headPiecesDic.Add("HatRedSE", this.headPiecesList[17]);
		this.headPiecesDic.Add("SlaveHelmetSE", this.headPiecesList[18]);
		this.headPiecesDic.Add("SoldierHelmetSE", this.headPiecesList[19]);
		this.headPiecesDic.Add("SunglassesSE", this.headPiecesList[20]);
		this.headPiecesDic.Add("ThiefHatSE", this.headPiecesList[21]);
		this.headPiecesDic.Add("FedoraS", this.headPiecesList[22]);
		this.headPiecesDic.Add("FedoraSE", this.headPiecesList[23]);
		if (this.gc.chineseVersion)
		{
			this.headPiecesDic.Add("Cop2HatS", this.headPiecesList[28]);
			this.headPiecesDic.Add("Cop2HatSE", this.headPiecesList[29]);
		}
		else
		{
			this.headPiecesDic.Add("Cop2HatS", this.headPiecesList[24]);
			this.headPiecesDic.Add("Cop2HatSE", this.headPiecesList[25]);
		}
		this.headPiecesDic.Add("HeadphonesS", this.headPiecesList[30]);
		this.headPiecesDic.Add("HeadphonesSE", this.headPiecesList[31]);
		this.headPiecesDic.Add("FireHelmetS", this.headPiecesList[32]);
		this.headPiecesDic.Add("FireHelmetSE", this.headPiecesList[33]);
		this.headPiecesDic.Add("MayorHatS", this.headPiecesList[34]);
		this.headPiecesDic.Add("MayorHatSE", this.headPiecesList[35]);
		this.headDic.Add("Head", this.headList[0]);
		this.headDic.Add("HeadCannibal", this.headList[1]);
		this.headDic.Add("HeadSE", this.headList[2]);
		this.headDic.Add("HeadCannibalSE", this.headList[3]);
	}
}
