using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class UnlockNameDB : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[]
		{
			"UnlockedNewCharacter", "UnlockedNewLoadoutItem", "UnlockedNewReward", "UnlockedNewMutator", "UnlockedNewFloor", "NoGuns", "NoMelee", "LowHealth", "EveryoneHatesYou", "TimeLimit",
			"TimeLimit2", "TimeLimitQuestsGiveMoreTime", "SpeedUp", "NoLevelFeelings", "OnlyMoneyRewards", "NewCharacterEveryLevel", "Sandbox", "Endless", "CreateAMutator", "D_NoGuns",
			"D_NoMelee", "D_LowHealth", "D_EveryoneHatesYou", "D_TimeLimit", "D_TimeLimit2", "D_TimeLimitQuestsGiveMoreTime", "D_SpeedUp", "D_NoLevelFeelings", "D_OnlyMoneyRewards", "D_NewCharacterEveryLevel",
			"D_Sandbox", "D_Endless", "D_CreateAMutator", "CompleteAFloor", "D_CompleteAFloor", "CompleteLevel1", "D_CompleteLevel1", "CompleteLevel2", "D_CompleteLevel2", "CompleteLevel3",
			"D_CompleteLevel3", "CompleteLevel4", "D_CompleteLevel4", "CompleteLevel5", "D_CompleteLevel5", "UnlockInvestmentBanker", "UnlockWerewolf", "UnlockBartender", "UnlockAssassin", "UnlockWrestler",
			"UnlockCop", "UnlockShopkeeper", "UnlockGangbangerB", "UnlockComedian", "UnlockZombie", "UnlockEveryoneHatesYou", "UnlockTimeLimit2", "UnlockSpeedUp", "UnlockOnlyMoneyRewards", "UnlockFloor2",
			"UnlockFloor3", "UnlockFloor4", "UnlockFloor5", "Unlocked", "CompleteGame", "CompleteGameWith", "CompleteAllAvailableFloors", "CompleteAnyFloor", "CompleteLevel", "Spend",
			"Find", "ReachSkillLevel", "ReachFloor", "Achieve", "Characters", "KillingEveryone", "WithoutKillingAnyone", "WithoutAlertingAnyone", "WithinTimeLimit", "UsingOnlyFists",
			"WithoutTakingDamage", "TryAllChallenges", "D_TryAllChallenges", "CompleteTutorial", "D_CompleteTutorial", "KilledNoOneLevel", "D_KilledNoOneLevel", "KilledEveryoneLevel", "D_KilledEveryoneLevel", "KillGhost",
			"D_KillGhost", "Prerequisites", "ClickForRequirements", "RocketLaunchers", "D_RocketLaunchers", "RogueVision", "D_RogueVision", "Unlock", "InSingleGame", "FreeFromCage",
			"Destroy", "Purchase", "Kill", "Drink", "Poison", "CurrentProgress", "KillYourself", "KillWith", "KillWithYourselfIncluded", "MakeEveryoneHateYou",
			"AlcoholicBeverages", "WithoutKilling", "WithoutAlerting", "CompleteAnyFloorWith", "CompleteFloor1With", "CompleteFloor2With", "CompleteFloor3With", "CompleteFloor4With", "CompleteFloor5With", "CompleteFloor1",
			"CompleteFloor2", "CompleteFloor3", "CompleteFloor4", "CompleteFloor5", "ClearAll", "D_ClearAll", "LevelFeelingsEveryLevel", "D_LevelFeelingsEveryLevel", "RealisticMode", "D_RealisticMode",
			"UnlockInHomeBase", "NonCustomCharacters", "ZombieMutator", "D_ZombieMutator", "NoSlums", "NoIndustrial", "NoPark", "NoDowntown", "NoUptown", "D_NoSlums",
			"D_NoIndustrial", "D_NoPark", "D_NoDowntown", "D_NoUptown", "RandomLevelThemes", "D_RandomLevelThemes", "ExplodingBodies", "D_ExplodingBodies", "NoCops", "D_NoCops",
			"FullHealth", "D_FullHealth", "InfiniteMeleeDurability", "D_InfiniteMeleeDurability", "InfiniteAmmo", "D_InfiniteAmmo", "InfiniteAmmoNormalWeapons", "D_InfiniteAmmoNormalWeapons", "RandomMutators", "D_RandomMutators",
			"ContinuesMode", "D_ContinuesMode", "MixedUpLevels", "D_MixedUpLevels", "QuickGame", "D_QuickGame", "CompleteBigQuest", "Gangbanger_BQ", "D_Gangbanger_BQ", "D2_Gangbanger_BQ",
			"Zombie_BQ", "D_Zombie_BQ", "D2_Zombie_BQ", "Cop_BQ", "D_Cop_BQ", "D2_Cop_BQ", "Doctor_BQ", "D_Doctor_BQ", "D2_Doctor_BQ", "Businessman_BQ",
			"D_Businessman_BQ", "D2_Businessman_BQ", "ShapeShifter_BQ", "D_ShapeShifter_BQ", "D2_ShapeShifter_BQ", "Hacker_BQ", "D_Hacker_BQ", "D2_Hacker_BQ", "Werewolf_BQ", "D_Werewolf_BQ",
			"D2_Werewolf_BQ", "NoDisasterDescription", "Bartender_BQ", "D_Bartender_BQ", "D2_Bartender_BQ", "Gorilla_BQ", "D_Gorilla_BQ", "D2_Gorilla_BQ", "Thief_BQ", "D_Thief_BQ",
			"D2_Thief_BQ", "Wrestler_BQ", "D_Wrestler_BQ", "D2_Wrestler_BQ", "Athlete_BQ", "D_Athlete_BQ", "D2_Athlete_BQ", "Comedian_BQ", "D_Comedian_BQ", "D2_Comedian_BQ",
			"Slavemaster_BQ", "D_Slavemaster_BQ", "D2_Slavemaster_BQ", "Soldier_BQ", "D_Soldier_BQ", "D2_Soldier_BQ", "Vampire_BQ", "D_Vampire_BQ", "D2_Vampire_BQ", "Cannibal_BQ",
			"D_Cannibal_BQ", "D2_Cannibal_BQ", "Shopkeeper_BQ", "D_Shopkeeper_BQ", "D2_Shopkeeper_BQ", "Hobo_BQ", "D_Hobo_BQ", "D2_Hobo_BQ", "GangbangerB_BQ", "D_GangbangerB_BQ",
			"D2_GangbangerB_BQ", "Assassin_BQ", "D_Assassin_BQ", "D2_Assassin_BQ", "Scientist_BQ", "D_Scientist_BQ", "D2_Scientist_BQ", "BQC_Gangbanger", "BQC_Zombie", "BQC_Cop",
			"BQC_Doctor", "BQC_Businessman", "BQC_ShapeShifter", "BQC_Hacker", "BQC_Werewolf", "BQC_Bartender", "BQC_Gorilla", "BQC_Thief", "BQC_Wrestler", "BQC_Athlete",
			"BQC_Comedian", "BQC_Slavemaster", "BQC_Soldier", "BQC_Cannibal", "NoCops_Chinese", "D_NoCops_Chinese", "D_Cannibal_BQ_Chinese", "D2_Cannibal_BQ_Chinese", "D_Businessman_BQ_Chinese", "dgfdggfdg",
			"gvrrte", "yuuu"
		};

		public List<UnlockNameDBRow> Rows = new List<UnlockNameDBRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new UnlockNameDBRow(input[0], input[1], input[2], input[3], input[4], input[5], input[6], input[7], input[8], input[9]));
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
				google2uRow = this.Rows[(int)Enum.Parse(typeof(UnlockNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(UnlockNameDB.rowIds in_RowID)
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

		public UnlockNameDBRow GetRow(UnlockNameDB.rowIds in_RowID)
		{
			UnlockNameDBRow unlockNameDBRow = null;
			try
			{
				unlockNameDBRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID + " not found: " + ex.Message);
			}
			return unlockNameDBRow;
		}

		public UnlockNameDBRow GetRow(string in_RowString)
		{
			UnlockNameDBRow unlockNameDBRow = null;
			try
			{
				unlockNameDBRow = this.Rows[(int)Enum.Parse(typeof(UnlockNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return unlockNameDBRow;
		}

		public enum rowIds
		{
			UnlockedNewCharacter,
			UnlockedNewLoadoutItem,
			UnlockedNewReward,
			UnlockedNewMutator,
			UnlockedNewFloor,
			NoGuns,
			NoMelee,
			LowHealth,
			EveryoneHatesYou,
			TimeLimit,
			TimeLimit2,
			TimeLimitQuestsGiveMoreTime,
			SpeedUp,
			NoLevelFeelings,
			OnlyMoneyRewards,
			NewCharacterEveryLevel,
			Sandbox,
			Endless,
			CreateAMutator,
			D_NoGuns,
			D_NoMelee,
			D_LowHealth,
			D_EveryoneHatesYou,
			D_TimeLimit,
			D_TimeLimit2,
			D_TimeLimitQuestsGiveMoreTime,
			D_SpeedUp,
			D_NoLevelFeelings,
			D_OnlyMoneyRewards,
			D_NewCharacterEveryLevel,
			D_Sandbox,
			D_Endless,
			D_CreateAMutator,
			CompleteAFloor,
			D_CompleteAFloor,
			CompleteLevel1,
			D_CompleteLevel1,
			CompleteLevel2,
			D_CompleteLevel2,
			CompleteLevel3,
			D_CompleteLevel3,
			CompleteLevel4,
			D_CompleteLevel4,
			CompleteLevel5,
			D_CompleteLevel5,
			UnlockInvestmentBanker,
			UnlockWerewolf,
			UnlockBartender,
			UnlockAssassin,
			UnlockWrestler,
			UnlockCop,
			UnlockShopkeeper,
			UnlockGangbangerB,
			UnlockComedian,
			UnlockZombie,
			UnlockEveryoneHatesYou,
			UnlockTimeLimit2,
			UnlockSpeedUp,
			UnlockOnlyMoneyRewards,
			UnlockFloor2,
			UnlockFloor3,
			UnlockFloor4,
			UnlockFloor5,
			Unlocked,
			CompleteGame,
			CompleteGameWith,
			CompleteAllAvailableFloors,
			CompleteAnyFloor,
			CompleteLevel,
			Spend,
			Find,
			ReachSkillLevel,
			ReachFloor,
			Achieve,
			Characters,
			KillingEveryone,
			WithoutKillingAnyone,
			WithoutAlertingAnyone,
			WithinTimeLimit,
			UsingOnlyFists,
			WithoutTakingDamage,
			TryAllChallenges,
			D_TryAllChallenges,
			CompleteTutorial,
			D_CompleteTutorial,
			KilledNoOneLevel,
			D_KilledNoOneLevel,
			KilledEveryoneLevel,
			D_KilledEveryoneLevel,
			KillGhost,
			D_KillGhost,
			Prerequisites,
			ClickForRequirements,
			RocketLaunchers,
			D_RocketLaunchers,
			RogueVision,
			D_RogueVision,
			Unlock,
			InSingleGame,
			FreeFromCage,
			Destroy,
			Purchase,
			Kill,
			Drink,
			Poison,
			CurrentProgress,
			KillYourself,
			KillWith,
			KillWithYourselfIncluded,
			MakeEveryoneHateYou,
			AlcoholicBeverages,
			WithoutKilling,
			WithoutAlerting,
			CompleteAnyFloorWith,
			CompleteFloor1With,
			CompleteFloor2With,
			CompleteFloor3With,
			CompleteFloor4With,
			CompleteFloor5With,
			CompleteFloor1,
			CompleteFloor2,
			CompleteFloor3,
			CompleteFloor4,
			CompleteFloor5,
			ClearAll,
			D_ClearAll,
			LevelFeelingsEveryLevel,
			D_LevelFeelingsEveryLevel,
			RealisticMode,
			D_RealisticMode,
			UnlockInHomeBase,
			NonCustomCharacters,
			ZombieMutator,
			D_ZombieMutator,
			NoSlums,
			NoIndustrial,
			NoPark,
			NoDowntown,
			NoUptown,
			D_NoSlums,
			D_NoIndustrial,
			D_NoPark,
			D_NoDowntown,
			D_NoUptown,
			RandomLevelThemes,
			D_RandomLevelThemes,
			ExplodingBodies,
			D_ExplodingBodies,
			NoCops,
			D_NoCops,
			FullHealth,
			D_FullHealth,
			InfiniteMeleeDurability,
			D_InfiniteMeleeDurability,
			InfiniteAmmo,
			D_InfiniteAmmo,
			InfiniteAmmoNormalWeapons,
			D_InfiniteAmmoNormalWeapons,
			RandomMutators,
			D_RandomMutators,
			ContinuesMode,
			D_ContinuesMode,
			MixedUpLevels,
			D_MixedUpLevels,
			QuickGame,
			D_QuickGame,
			CompleteBigQuest,
			Gangbanger_BQ,
			D_Gangbanger_BQ,
			D2_Gangbanger_BQ,
			Zombie_BQ,
			D_Zombie_BQ,
			D2_Zombie_BQ,
			Cop_BQ,
			D_Cop_BQ,
			D2_Cop_BQ,
			Doctor_BQ,
			D_Doctor_BQ,
			D2_Doctor_BQ,
			Businessman_BQ,
			D_Businessman_BQ,
			D2_Businessman_BQ,
			ShapeShifter_BQ,
			D_ShapeShifter_BQ,
			D2_ShapeShifter_BQ,
			Hacker_BQ,
			D_Hacker_BQ,
			D2_Hacker_BQ,
			Werewolf_BQ,
			D_Werewolf_BQ,
			D2_Werewolf_BQ,
			NoDisasterDescription,
			Bartender_BQ,
			D_Bartender_BQ,
			D2_Bartender_BQ,
			Gorilla_BQ,
			D_Gorilla_BQ,
			D2_Gorilla_BQ,
			Thief_BQ,
			D_Thief_BQ,
			D2_Thief_BQ,
			Wrestler_BQ,
			D_Wrestler_BQ,
			D2_Wrestler_BQ,
			Athlete_BQ,
			D_Athlete_BQ,
			D2_Athlete_BQ,
			Comedian_BQ,
			D_Comedian_BQ,
			D2_Comedian_BQ,
			Slavemaster_BQ,
			D_Slavemaster_BQ,
			D2_Slavemaster_BQ,
			Soldier_BQ,
			D_Soldier_BQ,
			D2_Soldier_BQ,
			Vampire_BQ,
			D_Vampire_BQ,
			D2_Vampire_BQ,
			Cannibal_BQ,
			D_Cannibal_BQ,
			D2_Cannibal_BQ,
			Shopkeeper_BQ,
			D_Shopkeeper_BQ,
			D2_Shopkeeper_BQ,
			Hobo_BQ,
			D_Hobo_BQ,
			D2_Hobo_BQ,
			GangbangerB_BQ,
			D_GangbangerB_BQ,
			D2_GangbangerB_BQ,
			Assassin_BQ,
			D_Assassin_BQ,
			D2_Assassin_BQ,
			Scientist_BQ,
			D_Scientist_BQ,
			D2_Scientist_BQ,
			BQC_Gangbanger,
			BQC_Zombie,
			BQC_Cop,
			BQC_Doctor,
			BQC_Businessman,
			BQC_ShapeShifter,
			BQC_Hacker,
			BQC_Werewolf,
			BQC_Bartender,
			BQC_Gorilla,
			BQC_Thief,
			BQC_Wrestler,
			BQC_Athlete,
			BQC_Comedian,
			BQC_Slavemaster,
			BQC_Soldier,
			BQC_Cannibal,
			NoCops_Chinese,
			D_NoCops_Chinese,
			D_Cannibal_BQ_Chinese,
			D2_Cannibal_BQ_Chinese,
			D_Businessman_BQ_Chinese,
			dgfdggfdg,
			gvrrte,
			yuuu
		}
	}
}
