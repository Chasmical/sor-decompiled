using System;
using System.Collections.Generic;
using UnityEngine;

namespace Google2u
{
	public class StatusEffectNameDB : Google2uComponentBase, IGoogle2uDB
	{
		public string[] rowNames = new string[]
		{
			"AboveTheLaw", "Accurate", "Acid", "AlwaysCrit", "Attractive", "BadHearing", "BadVision", "Backstabber", "BananaLover", "BananaLover2",
			"BigBullets", "BigMelee", "BloodyMess", "BulletForceField", "CanSpeakAllLanguages", "CantSpeakEnglish", "CantUseGuns", "CantUseWeapons", "CantUseWeapons2", "DontTriggerFloorHazards",
			"Drunk", "ElectroTouch", "Enraged", "Enraged_B", "Fast", "FastLunge", "FastMelee", "FastMelee2", "GoodThrower", "GoodTrader",
			"GoodTrader2", "BadTrader", "GunKnockback", "HearingBlocked", "IdentifyScience", "IncreasedCritChance", "IncreasedCritChance2", "IncreaseAllStats", "DecreaseAllStats", "IgnoreLasers",
			"IncreaseStrength", "IncreaseEndurance", "IncreaseAccuracy", "IncreaseSpeed", "DecreaseStrength", "DecreaseEndurance", "DecreaseAccuracy", "DecreaseSpeed", "Giant", "HatesGorilla",
			"HatesScientist", "HatesRivalGang", "Invincible", "Invisible", "InvisibleLimited", "InvisibleToCameras", "InvisibleToHumans", "KillerThrower", "KnockbackLess", "KnockbackMore",
			"LessDamageAligned", "Likeable", "Likeable2", "Unlikeable", "LowCostJobs", "LowCostJobs2", "HighCostJobs", "NoCostJobs", "MedicalProfessional", "MoreFollowers",
			"NoFollowers", "NiceSmelling", "Nicotine", "NoEffect", "NumbToPain", "OnFire", "Paralyzed", "Pickpocket", "Poisoned", "RegenerateHealth",
			"RegenerateHealthWhenLow", "RegenerateHealthWhenLow2", "ResistDamageSmall", "ResistDamageMed", "ResistDamageLarge", "ResistBullets", "ResistBulletsSmall", "ResistFire", "ResistGas", "Resurrection",
			"ScienceExpert", "Shrunk", "Frozen", "SleepKiller", "Slow", "StatusEffectsLonger", "StatusEffectsLonger2", "StatusEffectsShorter", "Strength", "StrengthPlus1",
			"Weak", "StrongLunge", "SuperchargeHealth", "TechExpert", "NoTechSkill", "TheLaw", "TouchDamage", "Tranquilized", "Loud", "Confused",
			"MoreKnockingThroughWalls", "MoreKnockingThroughWalls2", "StrongFists", "StrongFists2", "StartWithFollowers", "StartWithFollowers2", "NoOwnCheckOnBreak", "GenericAgentsAligned", "LongLunge", "LongLunge2",
			"HardToShoot", "HardToShoot2", "DontHitAligned", "BloodRestoresHealth", "ServeDrinks", "ArtOfTheDeal", "Recharged", "Dizzy", "DizzyB", "FullHealth",
			"Diminutive", "Naked_Old", "Naked", "ExtraLife", "Backstab", "Ghost", "Suspicious", "Cyanide", "MeleeMobility", "MeleeMobility2",
			"MeleeLastLonger", "MeleeLastLonger2", "MapFilled", "OperateQuickly", "MoreSkillPoints", "MoreSkillPoints2", "MoreTraitChoices", "MoreTraitChoices2", "FastWhenHealthLow", "FastWhenHealthLow2",
			"MoreDamageWhenHealthLow", "MoreDamageWhenHealthLow2", "ScareEnemiesEasier", "ScareEnemiesEasier2", "FollowersExtraHealth", "FollowersExtraHealth2", "ChanceToSlowEnemies", "ChanceToSlowEnemies2", "NoStealPenalty", "HardToSeeFromDistance",
			"HardToSeeFromDistance2", "ChanceToKnockWeapons", "Scary", "Addict", "DroppedWeapon", "Withdrawal", "FeelingGood", "WerewolfEffect", "Bloodlust", "Bloodlust2",
			"IncreaseStatEvery2Levels", "InDebt", "InDebt2", "InDebt3", "CanBorrowMoney", "CantInteract", "Hypnotized", "Haterated", "TutorialAbility", "Zombify",
			"ZombieArmy", "EveryoneHatesZombie", "GoodHealth", "Flatulence", "Wealth", "Wanted", "BigMuscles", "RoidRage", "SteroidWithdrawal", "UnlockedDoors",
			"FindMoreGuns", "StrengthSmall", "ClearAllTraits", "KnockedOut", "KnockbackLess2", "KnockWeapons", "DestructionXP", "Electrocuted", "Wet", "CannibalizeRestoresHealth",
			"OperateSlowly", "RandomPeopleSecretHate", "ZombieSpirit", "DontHitOwnKind", "FleshFeast", "FleshFeast2", "HatesBlahds", "HatesCrepes", "UpperCrusty", "FleshFeast_Chinese",
			"Zombify_Chinese", "Bloodlust_Chinese", "Addict_Chinese", "Withdrawal_Chinese", "Nicotine_Chinese", "AboveTheLaw_Chinese", "CannibalizeRestoresHealth_Chinese", "ResistBulletsTrait", "ResistBulletsTrait2", "HonorAmongThieves",
			"HonorAmongThieves2", "Ooze", "Euphoric", "WerewolfAwareness", "FeelingLucky", "FeelingUnlucky", "ChanceAttacksDoZeroDamage", "ChanceAttacksDoZeroDamage2", "AttacksDamageAttacker", "AttacksDamageAttacker2",
			"MeleeDestroysBullets", "CauseBiggerKnockback", "BlocksSometimesHit", "BlocksSometimesHit2", "MeleeHoldDeflectsBullets", "MeleeHoldDeflectsBullets2", "MeleeDestroysWalls", "MeleeDestroysWalls2", "ExplosionsDontDamageCauser", "ExplosionsBreakEverything",
			"MoreAmmoInDroppedWeapons", "MoreAmmoInDroppedWeapons2", "ReloadWeaponsNewLevel", "BulletsCauseFire", "BulletsPassThroughObjects", "BulletsDestroyOtherBullets", "OperateSecretly", "TeleportAnytime", "HitObjectsNoNoise", "ThiefToolsMayNotSubtract",
			"ThiefToolsMayNotSubtract2", "RegenerateHealthFaster", "RegenerateHealthFaster2", "RandomPeopleAligned", "RandomPeopleAligned2", "MoreFollowersLessDamageToPlayer", "MoreFollowersLessDamageToPlayer2", "MoreFollowersCauseMoreDamage", "MoreFollowersCauseMoreDamage2", "AgentsFollowToNextLevel",
			"HealthItemsGiveFollowersExtraHealth", "HealthItemsGiveFollowersExtraHealth2", "CannibalsNeutral", "MafiaAligned", "ChanceFreeShopItem", "ChanceFreeShopItem2", "MoneyAtLevelStart", "MoneyAtLevelStart2", "VendorsDropShopItem", "VendorsDropShopItem2",
			"BumpsDontEndCamouflage", "FailedAttacksDontEndCamouflage", "FasterCharge", "ChargeMorePowerful", "ChargeNoTrip", "ChargeNoHealthLoss", "CannibalizeFaster", "CannibalizeMoreHealth", "CannibalizeNoAnnoy", "JokesNeverCauseHate",
			"JokesMoreSuccessful", "JokesAlwaysSuccessful", "LessArrestXPLoss", "NoArrestXPLoss", "FasterLunge", "HackImmediate", "HackingMakesNoSound", "HacksBlowUpObjects", "PossessShorterCooldown", "NoDepossessHealthLoss",
			"NoPossessHate", "SlavesDontMutiny", "BiggerSlaveHelmetExplosions", "LegalEnslavement", "AgentsDontSeePickpocket", "BiteFaster", "BiteGainMoreHealth", "BiteNoAnnoy", "BiteFullHealth", "WerewolfLastLonger",
			"WerewolfShorterCooldown", "WerewolfNoDizzy", "FasterZombieSpitCharge", "NoZombieSpitHealthLoss", "NoChloroformCooldown", "ZombiesFaster", "ZombiesStronger", "EnduranceTrait", "SpeedTrait", "AccuracyTrait",
			"StrengthTrait", "CannibalizeFaster_Chinese", "CannibalizeMoreHealth_Chinese", "CannibalizeNoAnnoy_Chinese"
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
			BananaLover2,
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
			FastMelee2,
			GoodThrower,
			GoodTrader,
			GoodTrader2,
			BadTrader,
			GunKnockback,
			HearingBlocked,
			IdentifyScience,
			IncreasedCritChance,
			IncreasedCritChance2,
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
			Likeable2,
			Unlikeable,
			LowCostJobs,
			LowCostJobs2,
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
			RegenerateHealthWhenLow2,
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
			StatusEffectsLonger2,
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
			MoreKnockingThroughWalls2,
			StrongFists,
			StrongFists2,
			StartWithFollowers,
			StartWithFollowers2,
			NoOwnCheckOnBreak,
			GenericAgentsAligned,
			LongLunge,
			LongLunge2,
			HardToShoot,
			HardToShoot2,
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
			MeleeMobility2,
			MeleeLastLonger,
			MeleeLastLonger2,
			MapFilled,
			OperateQuickly,
			MoreSkillPoints,
			MoreSkillPoints2,
			MoreTraitChoices,
			MoreTraitChoices2,
			FastWhenHealthLow,
			FastWhenHealthLow2,
			MoreDamageWhenHealthLow,
			MoreDamageWhenHealthLow2,
			ScareEnemiesEasier,
			ScareEnemiesEasier2,
			FollowersExtraHealth,
			FollowersExtraHealth2,
			ChanceToSlowEnemies,
			ChanceToSlowEnemies2,
			NoStealPenalty,
			HardToSeeFromDistance,
			HardToSeeFromDistance2,
			ChanceToKnockWeapons,
			Scary,
			Addict,
			DroppedWeapon,
			Withdrawal,
			FeelingGood,
			WerewolfEffect,
			Bloodlust,
			Bloodlust2,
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
			FleshFeast2,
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
			ResistBulletsTrait2,
			HonorAmongThieves,
			HonorAmongThieves2,
			Ooze,
			Euphoric,
			WerewolfAwareness,
			FeelingLucky,
			FeelingUnlucky,
			ChanceAttacksDoZeroDamage,
			ChanceAttacksDoZeroDamage2,
			AttacksDamageAttacker,
			AttacksDamageAttacker2,
			MeleeDestroysBullets,
			CauseBiggerKnockback,
			BlocksSometimesHit,
			BlocksSometimesHit2,
			MeleeHoldDeflectsBullets,
			MeleeHoldDeflectsBullets2,
			MeleeDestroysWalls,
			MeleeDestroysWalls2,
			ExplosionsDontDamageCauser,
			ExplosionsBreakEverything,
			MoreAmmoInDroppedWeapons,
			MoreAmmoInDroppedWeapons2,
			ReloadWeaponsNewLevel,
			BulletsCauseFire,
			BulletsPassThroughObjects,
			BulletsDestroyOtherBullets,
			OperateSecretly,
			TeleportAnytime,
			HitObjectsNoNoise,
			ThiefToolsMayNotSubtract,
			ThiefToolsMayNotSubtract2,
			RegenerateHealthFaster,
			RegenerateHealthFaster2,
			RandomPeopleAligned,
			RandomPeopleAligned2,
			MoreFollowersLessDamageToPlayer,
			MoreFollowersLessDamageToPlayer2,
			MoreFollowersCauseMoreDamage,
			MoreFollowersCauseMoreDamage2,
			AgentsFollowToNextLevel,
			HealthItemsGiveFollowersExtraHealth,
			HealthItemsGiveFollowersExtraHealth2,
			CannibalsNeutral,
			MafiaAligned,
			ChanceFreeShopItem,
			ChanceFreeShopItem2,
			MoneyAtLevelStart,
			MoneyAtLevelStart2,
			VendorsDropShopItem,
			VendorsDropShopItem2,
			BumpsDontEndCamouflage,
			FailedAttacksDontEndCamouflage,
			FasterCharge,
			ChargeMorePowerful,
			ChargeNoTrip,
			ChargeNoHealthLoss,
			CannibalizeFaster,
			CannibalizeMoreHealth,
			CannibalizeNoAnnoy,
			JokesNeverCauseHate,
			JokesMoreSuccessful,
			JokesAlwaysSuccessful,
			LessArrestXPLoss,
			NoArrestXPLoss,
			FasterLunge,
			HackImmediate,
			HackingMakesNoSound,
			HacksBlowUpObjects,
			PossessShorterCooldown,
			NoDepossessHealthLoss,
			NoPossessHate,
			SlavesDontMutiny,
			BiggerSlaveHelmetExplosions,
			LegalEnslavement,
			AgentsDontSeePickpocket,
			BiteFaster,
			BiteGainMoreHealth,
			BiteNoAnnoy,
			BiteFullHealth,
			WerewolfLastLonger,
			WerewolfShorterCooldown,
			WerewolfNoDizzy,
			FasterZombieSpitCharge,
			NoZombieSpitHealthLoss,
			NoChloroformCooldown,
			ZombiesFaster,
			ZombiesStronger,
			EnduranceTrait,
			SpeedTrait,
			AccuracyTrait,
			StrengthTrait,
			CannibalizeFaster_Chinese,
			CannibalizeMoreHealth_Chinese,
			CannibalizeNoAnnoy_Chinese
		}
	}
}
