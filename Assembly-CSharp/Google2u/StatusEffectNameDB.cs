using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class StatusEffectNameDB : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[]
		{
			"AboveTheLaw", "Accurate", "Acid", "AlwaysCrit", "Attractive", "BadHearing", "BadVision", "Backstabber", "BananaLover", "BigBullets",
			"BigMelee", "BloodyMess", "BulletForceField", "CanSpeakAllLanguages", "CantSpeakEnglish", "CantUseGuns", "CantUseWeapons", "CantUseWeapons2", "DontTriggerFloorHazards", "Drunk",
			"ElectroTouch", "Enraged", "Enraged_B", "Fast", "FastLunge", "FastMelee", "GoodThrower", "GoodTrader", "BadTrader", "GunKnockback",
			"HearingBlocked", "IdentifyScience", "IncreasedCritChance", "IncreaseAllStats", "DecreaseAllStats", "IgnoreLasers", "IncreaseStrength", "IncreaseEndurance", "IncreaseAccuracy", "IncreaseSpeed",
			"DecreaseStrength", "DecreaseEndurance", "DecreaseAccuracy", "DecreaseSpeed", "Giant", "HatesGorilla", "HatesScientist", "HatesRivalGang", "Invincible", "Invisible",
			"InvisibleLimited", "InvisibleToCameras", "InvisibleToHumans", "KillerThrower", "KnockbackLess", "KnockbackMore", "LessDamageAligned", "Likeable", "Unlikeable", "LowCostJobs",
			"HighCostJobs", "NoCostJobs", "MedicalProfessional", "MoreFollowers", "NoFollowers", "NiceSmelling", "Nicotine", "NoEffect", "NumbToPain", "OnFire",
			"Paralyzed", "Pickpocket", "Poisoned", "RegenerateHealth", "RegenerateHealthWhenLow", "ResistDamageSmall", "ResistDamageMed", "ResistDamageLarge", "ResistBullets", "ResistBulletsSmall",
			"ResistFire", "ResistGas", "Resurrection", "ScienceExpert", "Shrunk", "Frozen", "SleepKiller", "Slow", "StatusEffectsLonger", "StatusEffectsShorter",
			"Strength", "StrengthPlus1", "Weak", "StrongLunge", "SuperchargeHealth", "TechExpert", "NoTechSkill", "TheLaw", "TouchDamage", "Tranquilized",
			"Loud", "Confused", "MoreKnockingThroughWalls", "StrongFists", "StartWithFollowers", "NoOwnCheckOnBreak", "GenericAgentsAligned", "LongLunge", "HardToShoot", "DontHitAligned",
			"BloodRestoresHealth", "ServeDrinks", "ArtOfTheDeal", "Recharged", "Dizzy", "DizzyB", "FullHealth", "Diminutive", "Naked_Old", "Naked",
			"ExtraLife", "Backstab", "Ghost", "Suspicious", "Cyanide", "MeleeMobility", "MeleeLastLonger", "MapFilled", "OperateQuickly", "MoreSkillPoints",
			"MoreSkillPoints2", "MoreTraitChoices", "FastWhenHealthLow", "MoreDamageWhenHealthLow", "ScareEnemiesEasier", "FollowersExtraHealth", "ChanceToSlowEnemies", "NoStealPenalty", "HardToSeeFromDistance", "ChanceToKnockWeapons",
			"Scary", "Addict", "DroppedWeapon", "Withdrawal", "FeelingGood", "WerewolfEffect", "Bloodlust", "IncreaseStatEvery2Levels", "InDebt", "InDebt2",
			"InDebt3", "CanBorrowMoney", "CantInteract", "Hypnotized", "Haterated", "TutorialAbility", "Zombify", "ZombieArmy", "EveryoneHatesZombie", "GoodHealth",
			"Flatulence", "Wealth", "Wanted", "BigMuscles", "RoidRage", "SteroidWithdrawal", "UnlockedDoors", "FindMoreGuns", "StrengthSmall", "ClearAllTraits",
			"KnockedOut", "KnockbackLess2", "KnockWeapons", "DestructionXP", "Electrocuted", "Wet", "CannibalizeRestoresHealth", "OperateSlowly", "RandomPeopleSecretHate", "ZombieSpirit",
			"DontHitOwnKind", "FleshFeast", "HatesBlahds", "HatesCrepes", "UpperCrusty", "FleshFeast_Chinese", "Zombify_Chinese", "Bloodlust_Chinese", "Addict_Chinese", "Withdrawal_Chinese",
			"Nicotine_Chinese", "AboveTheLaw_Chinese", "CannibalizeRestoresHealth_Chinese", "ResistBulletsTrait", "HonorAmongThieves", "Ooze", "Euphoric", "WerewolfAwareness", "GoodTrader2", "FeelingLucky",
			"FeelingUnlucky", "fdfds"
		};

		public List<StatusEffectNameDBRow> Rows = new List<StatusEffectNameDBRow>();

		public override void AddRowGeneric(List<string> input)
		{
			this.Rows.Add(new StatusEffectNameDBRow(input[0], input[1], input[2], input[3], input[4], input[5], input[6], input[7], input[8], input[9]));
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
				google2uRow = this.Rows[(int)Enum.Parse(typeof(StatusEffectNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return google2uRow;
		}

		public IGoogle2uRow GetGenRow(StatusEffectNameDB.rowIds in_RowID)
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

		public StatusEffectNameDBRow GetRow(StatusEffectNameDB.rowIds in_RowID)
		{
			StatusEffectNameDBRow statusEffectNameDBRow = null;
			try
			{
				statusEffectNameDBRow = this.Rows[(int)in_RowID];
			}
			catch (KeyNotFoundException ex)
			{
				Debug.LogError(in_RowID + " not found: " + ex.Message);
			}
			return statusEffectNameDBRow;
		}

		public StatusEffectNameDBRow GetRow(string in_RowString)
		{
			StatusEffectNameDBRow statusEffectNameDBRow = null;
			try
			{
				statusEffectNameDBRow = this.Rows[(int)Enum.Parse(typeof(StatusEffectNameDB.rowIds), in_RowString)];
			}
			catch (ArgumentException)
			{
				Debug.LogError(in_RowString + " is not a member of the rowIds enumeration.");
			}
			return statusEffectNameDBRow;
		}

		public enum rowIds
		{
			AboveTheLaw,
			Accurate,
			Acid,
			AlwaysCrit,
			Attractive,
			BadHearing,
			BadVision,
			Backstabber,
			BananaLover,
			BigBullets,
			BigMelee,
			BloodyMess,
			BulletForceField,
			CanSpeakAllLanguages,
			CantSpeakEnglish,
			CantUseGuns,
			CantUseWeapons,
			CantUseWeapons2,
			DontTriggerFloorHazards,
			Drunk,
			ElectroTouch,
			Enraged,
			Enraged_B,
			Fast,
			FastLunge,
			FastMelee,
			GoodThrower,
			GoodTrader,
			BadTrader,
			GunKnockback,
			HearingBlocked,
			IdentifyScience,
			IncreasedCritChance,
			IncreaseAllStats,
			DecreaseAllStats,
			IgnoreLasers,
			IncreaseStrength,
			IncreaseEndurance,
			IncreaseAccuracy,
			IncreaseSpeed,
			DecreaseStrength,
			DecreaseEndurance,
			DecreaseAccuracy,
			DecreaseSpeed,
			Giant,
			HatesGorilla,
			HatesScientist,
			HatesRivalGang,
			Invincible,
			Invisible,
			InvisibleLimited,
			InvisibleToCameras,
			InvisibleToHumans,
			KillerThrower,
			KnockbackLess,
			KnockbackMore,
			LessDamageAligned,
			Likeable,
			Unlikeable,
			LowCostJobs,
			HighCostJobs,
			NoCostJobs,
			MedicalProfessional,
			MoreFollowers,
			NoFollowers,
			NiceSmelling,
			Nicotine,
			NoEffect,
			NumbToPain,
			OnFire,
			Paralyzed,
			Pickpocket,
			Poisoned,
			RegenerateHealth,
			RegenerateHealthWhenLow,
			ResistDamageSmall,
			ResistDamageMed,
			ResistDamageLarge,
			ResistBullets,
			ResistBulletsSmall,
			ResistFire,
			ResistGas,
			Resurrection,
			ScienceExpert,
			Shrunk,
			Frozen,
			SleepKiller,
			Slow,
			StatusEffectsLonger,
			StatusEffectsShorter,
			Strength,
			StrengthPlus1,
			Weak,
			StrongLunge,
			SuperchargeHealth,
			TechExpert,
			NoTechSkill,
			TheLaw,
			TouchDamage,
			Tranquilized,
			Loud,
			Confused,
			MoreKnockingThroughWalls,
			StrongFists,
			StartWithFollowers,
			NoOwnCheckOnBreak,
			GenericAgentsAligned,
			LongLunge,
			HardToShoot,
			DontHitAligned,
			BloodRestoresHealth,
			ServeDrinks,
			ArtOfTheDeal,
			Recharged,
			Dizzy,
			DizzyB,
			FullHealth,
			Diminutive,
			Naked_Old,
			Naked,
			ExtraLife,
			Backstab,
			Ghost,
			Suspicious,
			Cyanide,
			MeleeMobility,
			MeleeLastLonger,
			MapFilled,
			OperateQuickly,
			MoreSkillPoints,
			MoreSkillPoints2,
			MoreTraitChoices,
			FastWhenHealthLow,
			MoreDamageWhenHealthLow,
			ScareEnemiesEasier,
			FollowersExtraHealth,
			ChanceToSlowEnemies,
			NoStealPenalty,
			HardToSeeFromDistance,
			ChanceToKnockWeapons,
			Scary,
			Addict,
			DroppedWeapon,
			Withdrawal,
			FeelingGood,
			WerewolfEffect,
			Bloodlust,
			IncreaseStatEvery2Levels,
			InDebt,
			InDebt2,
			InDebt3,
			CanBorrowMoney,
			CantInteract,
			Hypnotized,
			Haterated,
			TutorialAbility,
			Zombify,
			ZombieArmy,
			EveryoneHatesZombie,
			GoodHealth,
			Flatulence,
			Wealth,
			Wanted,
			BigMuscles,
			RoidRage,
			SteroidWithdrawal,
			UnlockedDoors,
			FindMoreGuns,
			StrengthSmall,
			ClearAllTraits,
			KnockedOut,
			KnockbackLess2,
			KnockWeapons,
			DestructionXP,
			Electrocuted,
			Wet,
			CannibalizeRestoresHealth,
			OperateSlowly,
			RandomPeopleSecretHate,
			ZombieSpirit,
			DontHitOwnKind,
			FleshFeast,
			HatesBlahds,
			HatesCrepes,
			UpperCrusty,
			FleshFeast_Chinese,
			Zombify_Chinese,
			Bloodlust_Chinese,
			Addict_Chinese,
			Withdrawal_Chinese,
			Nicotine_Chinese,
			AboveTheLaw_Chinese,
			CannibalizeRestoresHealth_Chinese,
			ResistBulletsTrait,
			HonorAmongThieves,
			Ooze,
			Euphoric,
			WerewolfAwareness,
			GoodTrader2,
			FeelingLucky,
			FeelingUnlucky,
			fdfds
		}
	}
}
