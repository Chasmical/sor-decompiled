using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class ItemNameDB : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[]
		{
			"Money", "BaconCheeseburger", "Banana", "Beer", "FirstAidKit", "HamSandwich", "Whiskey", "Cigarettes", "Cocaine", "Flask",
			"Steroids", "Syringe", "BalletShoes", "BraceletStrength", "BulletproofVest", "CodPiece", "FireproofSuit", "GasMask", "MoodRing", "SlaveHelmet",
			"SoldierHelmet", "HardHat", "Note", "Newspaper", "Map", "BananaPeel", "Rag", "Rock", "CigaretteLighter", "Crowbar",
			"OilContainer", "GrapplingHook", "HackingTool", "ItemTeleporter", "Jackhammer", "Key", "KeyCard", "Laptop", "Lockpick", "MagicLamp",
			"Matches", "MindReaderDevice", "MiniFridge", "RemoteControl", "Rope", "SafeCombination", "SafeCrackingTool", "Saw", "Shovel", "Teleporter",
			"Translator", "VisionDetector", "VoodooDoll", "Wrench", "ZombieReanimator", "AccuracyMod", "Silencer", "BFG", "FireExtinguisher", "Flamethrower",
			"FreezeRay", "GuidedMissileLauncher", "LeafBlower", "MachineGun", "Pistol", "RocketLauncher", "Shotgun", "SniperRifle", "WaterPistol", "Axe",
			"BaseballBat", "Blowtorch", "Chainsaw", "Fist", "Knife", "KnockerMelee", "PoliceBaton", "Sledgehammer", "Sword", "FlamingSword",
			"DartPoison", "Grenade", "GrenadeEMP", "GrenadeKnocker", "GrenadeDizzy", "LandMine", "MolotovCocktail", "StickyMine", "TripMine", "SlaveHelmetRemote",
			"RagePoison", "HologramItem", "SkeletonKey", "ResurrectionShampoo", "TimeBomb", "QuickEscapeTeleporter", "WindowCutter", "ChloroformHankie", "TranquilizerGun", "FoodProcessor",
			"AmmoProcessor", "Boombox", "WarpZoner", "PropertyDeed", "WallBypasser", "HearingBlocker", "LaserBlazer", "SlaveHelmetRemover", "ArmorDurabilityDoubler", "MeleeDurabilityDoubler",
			"CritterUpper", "ElectroPill", "Giantizer", "FourLeafClover", "FiveLeafClover", "SixLeafClover", "Hypnotizer", "Hypnotizer2", "Haterator", "StealingGlove",
			"FreeItemVoucher", "KillProfiter", "PowerDrill", "KillerThrower", "CubeOfLampey", "AmmoStealer", "Empty", "AugmentationCanister", "SafeBuster", "CircuitBoard",
			"HardDrive", "Tooth", "Will", "Blueprints", "Evidence", "IncriminatingPhoto", "SignedBaseball", "MacguffinMuffin", "Briefcase", "Cologne",
			"Shrinker", "ShrinkRay", "BodyVanisher", "DoorDetonator", "FriendPhone", "BearTrap", "CardboardBox", "IdentifyWand", "BigBomb", "Lunge",
			"WerewolfLunge", "Handcuffs", "GhostBlaster", "Charge", "Bite", "Cocktail", "DrinkMixer", "PortableSellOMatic", "Joke", "InvisibleLimitedItem",
			"Possess", "Depossessor", "Toss", "Shuriken", "PlasmaSword", "Necronomicon", "ForceField", "HiringVoucher", "CyanidePill", "KillProfiterAmmo",
			"KillProfiterHealth", "Blindenizer", "ParalyzerTrap", "WerewolfTransform", "TwitchMystery", "AcidSpit", "Nugget", "Nuggets", "StreetCred", "StreetCreds",
			"TopHat", "TutorialAbility", "XRaySpecs", "ClearAllItems", "BearTrapPark", "Cannibalize", "Fud", "Taser", "Enslave", "ZombieSpit",
			"MayorHat", "MayorBadge", "ResearchGun", "HotFud", "MayorEvidence", "WaterCannon", "ReRollLoadouts", "MonkeyBarrel", "AmmoCapacityMod", "RateOfFireMod",
			"BodySwapper", "ExplosiveStimulator", "Fireworks", "WalkieTalkie", "MemoryEraser", "GrenadeWarp", "BloodBag", "RubberBulletsMod", "Antidote", "BooUrn",
			"Revolver", "PoliceBaton_Chinese", "SlaveHelmet_Chinese", "SlaveHelmetRemote_Chinese", "Cigarettes_Chinese", "Syringe_Chinese", "CigaretteLighter_Chinese", "Cannibalize_Chinese", "Enslave_Chinese", "ZombieSpit_Chinese",
			"NEEDSTRANSLATION", "PowerSap", "BodyguardTether", "BloodTransfusionKit", "Stomp", "DeliveryApp", "CourierPackage", "CourierPackageBroken", "MindControl", "BombMaker",
			"BombTrigger", "RemoteBomb", "LaserGun", "MechTransform", "MechTransformItem", "testitem"
		};

		public List<ItemNameDBRow> Rows = new List<ItemNameDBRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new ItemNameDBRow(input[0], input[1], input[2], input[3], input[4], input[5], input[6], input[7], input[8], input[9]));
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
				google2uRow = this.Rows[(int)Enum.Parse(typeof(ItemNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(ItemNameDB.rowIds in_RowID)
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

		public ItemNameDBRow GetRow(ItemNameDB.rowIds in_RowID)
		{
			ItemNameDBRow itemNameDBRow = null;
			try
			{
				itemNameDBRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID + " not found: " + ex.Message);
			}
			return itemNameDBRow;
		}

		public ItemNameDBRow GetRow(string in_RowString)
		{
			ItemNameDBRow itemNameDBRow = null;
			try
			{
				itemNameDBRow = this.Rows[(int)Enum.Parse(typeof(ItemNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return itemNameDBRow;
		}

		public enum rowIds
		{
			Money,
			BaconCheeseburger,
			Banana,
			Beer,
			FirstAidKit,
			HamSandwich,
			Whiskey,
			Cigarettes,
			Cocaine,
			Flask,
			Steroids,
			Syringe,
			BalletShoes,
			BraceletStrength,
			BulletproofVest,
			CodPiece,
			FireproofSuit,
			GasMask,
			MoodRing,
			SlaveHelmet,
			SoldierHelmet,
			HardHat,
			Note,
			Newspaper,
			Map,
			BananaPeel,
			Rag,
			Rock,
			CigaretteLighter,
			Crowbar,
			OilContainer,
			GrapplingHook,
			HackingTool,
			ItemTeleporter,
			Jackhammer,
			Key,
			KeyCard,
			Laptop,
			Lockpick,
			MagicLamp,
			Matches,
			MindReaderDevice,
			MiniFridge,
			RemoteControl,
			Rope,
			SafeCombination,
			SafeCrackingTool,
			Saw,
			Shovel,
			Teleporter,
			Translator,
			VisionDetector,
			VoodooDoll,
			Wrench,
			ZombieReanimator,
			AccuracyMod,
			Silencer,
			BFG,
			FireExtinguisher,
			Flamethrower,
			FreezeRay,
			GuidedMissileLauncher,
			LeafBlower,
			MachineGun,
			Pistol,
			RocketLauncher,
			Shotgun,
			SniperRifle,
			WaterPistol,
			Axe,
			BaseballBat,
			Blowtorch,
			Chainsaw,
			Fist,
			Knife,
			KnockerMelee,
			PoliceBaton,
			Sledgehammer,
			Sword,
			FlamingSword,
			DartPoison,
			Grenade,
			GrenadeEMP,
			GrenadeKnocker,
			GrenadeDizzy,
			LandMine,
			MolotovCocktail,
			StickyMine,
			TripMine,
			SlaveHelmetRemote,
			RagePoison,
			HologramItem,
			SkeletonKey,
			ResurrectionShampoo,
			TimeBomb,
			QuickEscapeTeleporter,
			WindowCutter,
			ChloroformHankie,
			TranquilizerGun,
			FoodProcessor,
			AmmoProcessor,
			Boombox,
			WarpZoner,
			PropertyDeed,
			WallBypasser,
			HearingBlocker,
			LaserBlazer,
			SlaveHelmetRemover,
			ArmorDurabilityDoubler,
			MeleeDurabilityDoubler,
			CritterUpper,
			ElectroPill,
			Giantizer,
			FourLeafClover,
			FiveLeafClover,
			SixLeafClover,
			Hypnotizer,
			Hypnotizer2,
			Haterator,
			StealingGlove,
			FreeItemVoucher,
			KillProfiter,
			PowerDrill,
			KillerThrower,
			CubeOfLampey,
			AmmoStealer,
			Empty,
			AugmentationCanister,
			SafeBuster,
			CircuitBoard,
			HardDrive,
			Tooth,
			Will,
			Blueprints,
			Evidence,
			IncriminatingPhoto,
			SignedBaseball,
			MacguffinMuffin,
			Briefcase,
			Cologne,
			Shrinker,
			ShrinkRay,
			BodyVanisher,
			DoorDetonator,
			FriendPhone,
			BearTrap,
			CardboardBox,
			IdentifyWand,
			BigBomb,
			Lunge,
			WerewolfLunge,
			Handcuffs,
			GhostBlaster,
			Charge,
			Bite,
			Cocktail,
			DrinkMixer,
			PortableSellOMatic,
			Joke,
			InvisibleLimitedItem,
			Possess,
			Depossessor,
			Toss,
			Shuriken,
			PlasmaSword,
			Necronomicon,
			ForceField,
			HiringVoucher,
			CyanidePill,
			KillProfiterAmmo,
			KillProfiterHealth,
			Blindenizer,
			ParalyzerTrap,
			WerewolfTransform,
			TwitchMystery,
			AcidSpit,
			Nugget,
			Nuggets,
			StreetCred,
			StreetCreds,
			TopHat,
			TutorialAbility,
			XRaySpecs,
			ClearAllItems,
			BearTrapPark,
			Cannibalize,
			Fud,
			Taser,
			Enslave,
			ZombieSpit,
			MayorHat,
			MayorBadge,
			ResearchGun,
			HotFud,
			MayorEvidence,
			WaterCannon,
			ReRollLoadouts,
			MonkeyBarrel,
			AmmoCapacityMod,
			RateOfFireMod,
			BodySwapper,
			ExplosiveStimulator,
			Fireworks,
			WalkieTalkie,
			MemoryEraser,
			GrenadeWarp,
			BloodBag,
			RubberBulletsMod,
			Antidote,
			BooUrn,
			Revolver,
			PoliceBaton_Chinese,
			SlaveHelmet_Chinese,
			SlaveHelmetRemote_Chinese,
			Cigarettes_Chinese,
			Syringe_Chinese,
			CigaretteLighter_Chinese,
			Cannibalize_Chinese,
			Enslave_Chinese,
			ZombieSpit_Chinese,
			NEEDSTRANSLATION,
			PowerSap,
			BodyguardTether,
			BloodTransfusionKit,
			Stomp,
			DeliveryApp,
			CourierPackage,
			CourierPackageBroken,
			MindControl,
			BombMaker,
			BombTrigger,
			RemoteBomb,
			LaserGun,
			MechTransform,
			MechTransformItem,
			testitem
		}
	}
}
