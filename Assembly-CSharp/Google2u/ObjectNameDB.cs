using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class ObjectNameDB : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[]
		{
			"AmmoDispenser", "AirConditioner", "Altar", "Anvil", "ArcadeGame", "Ash", "Barbecue", "BarbedWire", "Bars", "BarStool",
			"Bathtub", "Bed", "Beehive", "Billboard", "Boulder", "BulletinBoard", "Bush", "Cactus", "Campfire", "CapsuleMachine",
			"Chair", "Chair2", "ChessSet", "ChestBasic", "CloneMachine", "Column", "Computer", "ConveyorBelt", "Crate", "Crusher",
			"DartTrap", "Door", "DoorHard", "DoorLocked", "DoorHardLocked", "DoorNoEntry", "DoorArmed", "Dresser", "Easel", "ElectronicsPanel",
			"Elevator", "ElevatorLevelSkip", "ExitPoint", "ExplodingBarrel", "Fan", "FileCabinet", "FireHydrant", "Fireplace", "FireSpewer", "FishTank",
			"FlameGrate", "FlamingBarrel", "Fountain", "GasVent", "Generator", "GrandfatherClock", "Gravestone", "HotTub", "Incinerator", "IndoorLamp",
			"Jukebox", "Lamp", "Laser", "LaserEmitter", "Mattress", "MeatGrinder", "Mine", "Piano", "PinballTable", "Pipe",
			"Plant", "PoolTable", "Puddle", "RecordPlayer", "Refrigerator", "Safe", "SatelliteDish", "Sculpture", "Server", "Shelf",
			"Sign", "SecurityCam", "SlotMachine", "Speaker", "StartingPoint", "Statue", "Stove", "SwitchBasic", "SwitchFloor", "Table",
			"TableBig", "Television", "Toilet", "ToolDrawers", "Transmogrifier", "TrapDoor", "TrashCan", "Tree", "Turntables", "Turret",
			"WaterFountain", "Well", "Window", "PawnShopMachine", "AugmentationBooth", "ChallengeSetter", "WasteBasket", "WineBarrel", "WoodBurningStove", "Workbench",
			"BoulderSmall", "Generator2", "FireballSpitter", "SlimeBarrel", "SlimePuddle", "MineCart", "SawBlade", "Tube", "KillerPlant", "Bench",
			"WaterPump", "Train", "PoliceBox", "PowerBox", "PlasticSurgeryMachine", "AlarmButton", "VendorCart", "Manhole", "ATMMachine", "Dumpster",
			"Fire", "PoliceBox_Chinese", "LoadoutMachine", "Desk", "Podium", "Turret2", "Apartments", "Alley", "Arcade", "Arena",
			"Armory", "Bank", "Bar", "Bathroom", "Bridge", "ButcherShop", "Casino", "Cave", "Church", "CityHall",
			"ConstructionSite", "Courthouse", "Crypt", "Cult", "Docks", "DrugDen", "Factory", "Farm", "FireStation", "Fortress",
			"GarbagePlant", "Graveyard", "GovernmentBuilding", "Gym", "Hideout", "Hospital", "House", "Lab", "Library", "Mall",
			"Marketplace", "MilitaryBase", "Motel", "MovieTheater", "Museum", "NightClub", "OfficeBuilding", "PoliceStation", "Pool", "PowerPlant",
			"Prison", "ResistanceBase", "Restaurant", "Shack", "Shop", "SlaveShop", "Stadium", "Tunnel", "TVStation", "Warehouse",
			"Zoo", "Empty", "MilitaryOutpost", "Greenhouse", "Cabin", "HedgeMaze", "Hotel", "DanceClub", "IceRink", "CityPark",
			"GunShop", "TrainStation", "MusicHall", "JewelryStore", "ChokePoint", "HouseUptown", "PrivateClub", "Bathhouse", "Mansion", "GatedCommunity",
			"DeportationCenter", "ConfiscationCenter", "PoliceOutpost", "TargetRange", "MayorOffice", "GuardPost", "DrugDen_Chinese", "PoliceStation_Chinese", "Prison_Chinese", "Hole",
			"bvcb"
		};

		public List<ObjectNameDBRow> Rows = new List<ObjectNameDBRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new ObjectNameDBRow(input[0], input[1], input[2], input[3], input[4], input[5], input[6], input[7], input[8], input[9]));
		}

		public override void Clear()
		{
			this.Rows.Clear();
		}

		public IGoogle2uRow GetGenRow(string in_RowString)
		{
			IGoogle2uRow google2uRow = null;
			try
			{
				google2uRow = this.Rows[(int)Enum.Parse(typeof(ObjectNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(ObjectNameDB.rowIds in_RowID)
		{
			IGoogle2uRow google2uRow = null;
			try
			{
				google2uRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID + " not found: " + ex.Message);
			}
			return google2uRow;
		}

		public ObjectNameDBRow GetRow(ObjectNameDB.rowIds in_RowID)
		{
			ObjectNameDBRow objectNameDBRow = null;
			try
			{
				objectNameDBRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID + " not found: " + ex.Message);
			}
			return objectNameDBRow;
		}

		public ObjectNameDBRow GetRow(string in_RowString)
		{
			ObjectNameDBRow objectNameDBRow = null;
			try
			{
				objectNameDBRow = this.Rows[(int)Enum.Parse(typeof(ObjectNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return objectNameDBRow;
		}

		public enum rowIds
		{
			AmmoDispenser,
			AirConditioner,
			Altar,
			Anvil,
			ArcadeGame,
			Ash,
			Barbecue,
			BarbedWire,
			Bars,
			BarStool,
			Bathtub,
			Bed,
			Beehive,
			Billboard,
			Boulder,
			BulletinBoard,
			Bush,
			Cactus,
			Campfire,
			CapsuleMachine,
			Chair,
			Chair2,
			ChessSet,
			ChestBasic,
			CloneMachine,
			Column,
			Computer,
			ConveyorBelt,
			Crate,
			Crusher,
			DartTrap,
			Door,
			DoorHard,
			DoorLocked,
			DoorHardLocked,
			DoorNoEntry,
			DoorArmed,
			Dresser,
			Easel,
			ElectronicsPanel,
			Elevator,
			ElevatorLevelSkip,
			ExitPoint,
			ExplodingBarrel,
			Fan,
			FileCabinet,
			FireHydrant,
			Fireplace,
			FireSpewer,
			FishTank,
			FlameGrate,
			FlamingBarrel,
			Fountain,
			GasVent,
			Generator,
			GrandfatherClock,
			Gravestone,
			HotTub,
			Incinerator,
			IndoorLamp,
			Jukebox,
			Lamp,
			Laser,
			LaserEmitter,
			Mattress,
			MeatGrinder,
			Mine,
			Piano,
			PinballTable,
			Pipe,
			Plant,
			PoolTable,
			Puddle,
			RecordPlayer,
			Refrigerator,
			Safe,
			SatelliteDish,
			Sculpture,
			Server,
			Shelf,
			Sign,
			SecurityCam,
			SlotMachine,
			Speaker,
			StartingPoint,
			Statue,
			Stove,
			SwitchBasic,
			SwitchFloor,
			Table,
			TableBig,
			Television,
			Toilet,
			ToolDrawers,
			Transmogrifier,
			TrapDoor,
			TrashCan,
			Tree,
			Turntables,
			Turret,
			WaterFountain,
			Well,
			Window,
			PawnShopMachine,
			AugmentationBooth,
			ChallengeSetter,
			WasteBasket,
			WineBarrel,
			WoodBurningStove,
			Workbench,
			BoulderSmall,
			Generator2,
			FireballSpitter,
			SlimeBarrel,
			SlimePuddle,
			MineCart,
			SawBlade,
			Tube,
			KillerPlant,
			Bench,
			WaterPump,
			Train,
			PoliceBox,
			PowerBox,
			PlasticSurgeryMachine,
			AlarmButton,
			VendorCart,
			Manhole,
			ATMMachine,
			Dumpster,
			Fire,
			PoliceBox_Chinese,
			LoadoutMachine,
			Desk,
			Podium,
			Turret2,
			Apartments,
			Alley,
			Arcade,
			Arena,
			Armory,
			Bank,
			Bar,
			Bathroom,
			Bridge,
			ButcherShop,
			Casino,
			Cave,
			Church,
			CityHall,
			ConstructionSite,
			Courthouse,
			Crypt,
			Cult,
			Docks,
			DrugDen,
			Factory,
			Farm,
			FireStation,
			Fortress,
			GarbagePlant,
			Graveyard,
			GovernmentBuilding,
			Gym,
			Hideout,
			Hospital,
			House,
			Lab,
			Library,
			Mall,
			Marketplace,
			MilitaryBase,
			Motel,
			MovieTheater,
			Museum,
			NightClub,
			OfficeBuilding,
			PoliceStation,
			Pool,
			PowerPlant,
			Prison,
			ResistanceBase,
			Restaurant,
			Shack,
			Shop,
			SlaveShop,
			Stadium,
			Tunnel,
			TVStation,
			Warehouse,
			Zoo,
			Empty,
			MilitaryOutpost,
			Greenhouse,
			Cabin,
			HedgeMaze,
			Hotel,
			DanceClub,
			IceRink,
			CityPark,
			GunShop,
			TrainStation,
			MusicHall,
			JewelryStore,
			ChokePoint,
			HouseUptown,
			PrivateClub,
			Bathhouse,
			Mansion,
			GatedCommunity,
			DeportationCenter,
			ConfiscationCenter,
			PoliceOutpost,
			TargetRange,
			MayorOffice,
			GuardPost,
			DrugDen_Chinese,
			PoliceStation_Chinese,
			Prison_Chinese,
			Hole,
			bvcb
		}
	}
}
