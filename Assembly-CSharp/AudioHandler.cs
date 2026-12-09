using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Networking;

public class AudioHandler : MonoBehaviour
{
	private GameController gc;

	public SoundHelper soundHelperPrefab;

	public Transform soundHelpersNestTransform;

	public Dictionary<string, AudioClip> audioClipDic = new Dictionary<string, AudioClip>();

	public List<string> audioClipList = new List<string>();

	public List<string> soundList = new List<string>();

	public List<string> musicTracks = new List<string>();

	public List<string> soundsPlaying = new List<string>();

	public List<string> soundsPlayingRecently = new List<string>();

	public List<string> preventPlaying = new List<string>();

	public AudioMixer audioMixer;

	public AudioMixerGroup twoDSounds;

	public AudioMixerGroup threeDSounds;

	public AudioMixerGroup explosions;

	public bool readInFiles;

	public bool stopThreeDSounds;

	public bool newCraig;

	private float fadeOutMusic;

	private float fadeInMusic;

	private bool playMust;

	private void Awake()
	{
		this.gc = GameController.gameController;
	}

	private void Start()
	{
		this.soundHelpersNestTransform = this.gc.soundHelpersNest.transform;
		if (!this.readInFiles)
		{
			this.audioClipDic.Add("Explode", Resources.Load<AudioClip>("SFX_explode"));
			this.audioClipDic.Add("Clank", Resources.Load<AudioClip>("SFX_clank"));
			this.audioClipDic.Add("GlassShatter", Resources.Load<AudioClip>("SFX_GlassShatter"));
			this.audioClipDic.Add("MachineGun1", Resources.Load<AudioClip>("SFX_MachineGun1"));
			this.audioClipDic.Add("ObjectHit", Resources.Load<AudioClip>("SFX_ObjectHit"));
			this.audioClipDic.Add("PickUp1", Resources.Load<AudioClip>("SFX_PickUp1"));
			this.audioClipDic.Add("PickUp2", Resources.Load<AudioClip>("SFX_PickUp2"));
			this.audioClipDic.Add("PickUp3", Resources.Load<AudioClip>("SFX_PickUp3"));
			this.audioClipDic.Add("Pistol1", Resources.Load<AudioClip>("SFX_Pistol1"));
			this.audioClipDic.Add("Punch1", Resources.Load<AudioClip>("SFX_Punch1"));
			this.audioClipDic.Add("Punch2", Resources.Load<AudioClip>("SFX_Punch2"));
			this.audioClipDic.Add("Punch3", Resources.Load<AudioClip>("SFX_Punch3"));
			this.audioClipDic.Add("RocketLauncher1", Resources.Load<AudioClip>("SFX_RocketLauncher1"));
			this.audioClipDic.Add("Shotgun1", Resources.Load<AudioClip>("SFX_Shotgun1"));
			this.audioClipDic.Add("Splat1", Resources.Load<AudioClip>("SFX_Splat1"));
			this.audioClipDic.Add("Whoosh1", Resources.Load<AudioClip>("SFX_Whoosh1"));
			this.audioClipDic.Add("Whoosh2", Resources.Load<AudioClip>("SFX_Whoosh2"));
			this.audioClipDic.Add("Operating", Resources.Load<AudioClip>("Operating"));
			this.audioClipDic.Add("OperatingArrest", Resources.Load<AudioClip>("OperatingArrest"));
			this.audioClipDic.Add("OperatingElectronicsSuccess", Resources.Load<AudioClip>("OperatingElectronicsSuccess"));
			this.audioClipDic.Add("ShowInterface", Resources.Load<AudioClip>("ShowInterface"));
			this.audioClipDic.Add("HideInterface", Resources.Load<AudioClip>("HideInterface"));
			this.audioClipDic.Add("ClickButton", Resources.Load<AudioClip>("ClickButton"));
			this.audioClipDic.Add("SelectItem", Resources.Load<AudioClip>("SelectItem"));
			this.audioClipDic.Add("BuyItem", Resources.Load<AudioClip>("BuyItem"));
			this.audioClipDic.Add("SellItem", Resources.Load<AudioClip>("SellItem"));
			this.audioClipDic.Add("LevelUp", Resources.Load<AudioClip>("LevelUp"));
			this.audioClipDic.Add("AddTrait", Resources.Load<AudioClip>("AddTrait"));
			this.audioClipDic.Add("ThrowItem", Resources.Load<AudioClip>("ThrowItem"));
			this.audioClipDic.Add("DropItem", Resources.Load<AudioClip>("DropItem"));
			this.audioClipDic.Add("EquipWeapon", Resources.Load<AudioClip>("EquipWeapon"));
			this.audioClipDic.Add("EquipArmor", Resources.Load<AudioClip>("EquipArmor"));
			this.audioClipDic.Add("CombineItem", Resources.Load<AudioClip>("CombineItem"));
			this.audioClipDic.Add("AgentDie", Resources.Load<AudioClip>("AgentDie"));
			this.audioClipDic.Add("AgentDie1", Resources.Load<AudioClip>("AgentDie1"));
			this.audioClipDic.Add("AgentDie2", Resources.Load<AudioClip>("AgentDie2"));
			this.audioClipDic.Add("AgentDie3", Resources.Load<AudioClip>("AgentDie3"));
			this.audioClipDic.Add("PlayerDeath", Resources.Load<AudioClip>("PlayerDeath"));
			this.audioClipDic.Add("AgentGib", Resources.Load<AudioClip>("AgentGib"));
			this.audioClipDic.Add("ObjectDestroy", Resources.Load<AudioClip>("ObjectDestroy"));
			this.audioClipDic.Add("DoorOpen", Resources.Load<AudioClip>("DoorOpen"));
			this.audioClipDic.Add("DoorClose", Resources.Load<AudioClip>("DoorClose"));
			this.audioClipDic.Add("DoorOpenAI", Resources.Load<AudioClip>("DoorOpenAI"));
			this.audioClipDic.Add("DoorCloseAI", Resources.Load<AudioClip>("DoorCloseAI"));
			this.audioClipDic.Add("DoorKnock", Resources.Load<AudioClip>("DoorKnock"));
			this.audioClipDic.Add("RapOnWindow", Resources.Load<AudioClip>("RapOnWindow"));
			this.audioClipDic.Add("Boombox1", Resources.Load<AudioClip>("Boombox1"));
			this.audioClipDic.Add("Boombox2", Resources.Load<AudioClip>("Boombox2"));
			this.audioClipDic.Add("Teleport", Resources.Load<AudioClip>("Teleport"));
			this.audioClipDic.Add("WallDestroy", Resources.Load<AudioClip>("WallDestroy"));
			this.audioClipDic.Add("WindowDamage", Resources.Load<AudioClip>("WindowDamage"));
			this.audioClipDic.Add("Explosion", Resources.Load<AudioClip>("Explosion"));
			this.audioClipDic.Add("RocketLauncherHitIndestructible", Resources.Load<AudioClip>("RocketLauncherHitIndestructible"));
			this.audioClipDic.Add("SwingWeaponFist", Resources.Load<AudioClip>("SwingWeaponFist"));
			this.audioClipDic.Add("SwingWeaponSmall", Resources.Load<AudioClip>("SwingWeaponSmall"));
			this.audioClipDic.Add("SwingWeaponLarge", Resources.Load<AudioClip>("SwingWeaponLarge"));
			this.audioClipDic.Add("MeleeWeaponBreak", Resources.Load<AudioClip>("MeleeWeaponBreak"));
			this.audioClipDic.Add("ArmorBreak", Resources.Load<AudioClip>("ArmorBreak"));
			this.audioClipDic.Add("AmmoOut1", Resources.Load<AudioClip>("AmmoOut1"));
			this.audioClipDic.Add("AmmoOut2", Resources.Load<AudioClip>("AmmoOut2"));
			this.audioClipDic.Add("FlamethrowerFire", Resources.Load<AudioClip>("FlamethrowerFire"));
			this.audioClipDic.Add("FlamethrowerLoop", Resources.Load<AudioClip>("FlamethrowerLoop"));
			this.audioClipDic.Add("FlamethrowerEnd", Resources.Load<AudioClip>("FlamethrowerEnd"));
			this.audioClipDic.Add("FreezeRayFire", Resources.Load<AudioClip>("FreezeRayFire"));
			this.audioClipDic.Add("ShrinkRayFire", Resources.Load<AudioClip>("ShrinkRayFire"));
			this.audioClipDic.Add("MachineGunFire", Resources.Load<AudioClip>("MachineGunFire"));
			this.audioClipDic.Add("PistolFire", Resources.Load<AudioClip>("PistolFire"));
			this.audioClipDic.Add("RocketLauncherFire", Resources.Load<AudioClip>("RocketLauncherFire"));
			this.audioClipDic.Add("ShotgunFire", Resources.Load<AudioClip>("ShotgunFire"));
			this.audioClipDic.Add("TranquilizerFire", Resources.Load<AudioClip>("TranquilizerFire"));
			this.audioClipDic.Add("BulletHitAgent", Resources.Load<AudioClip>("BulletHitAgent"));
			this.audioClipDic.Add("BulletHitIndestructibleObject", Resources.Load<AudioClip>("BulletHitIndestructibleObject"));
			this.audioClipDic.Add("BulletHitObject", Resources.Load<AudioClip>("BulletHitObject"));
			this.audioClipDic.Add("BulletHitWall", Resources.Load<AudioClip>("BulletHitWall"));
			this.audioClipDic.Add("MeleeHitMelee", Resources.Load<AudioClip>("MeleeHitMelee"));
			this.audioClipDic.Add("MeleeHitMelee2", Resources.Load<AudioClip>("MeleeHitMelee2"));
			this.audioClipDic.Add("MeleeHitMelee3", Resources.Load<AudioClip>("MeleeHitMelee3"));
			this.audioClipDic.Add("MeleeHitMelee4", Resources.Load<AudioClip>("MeleeHitMelee4"));
			this.audioClipDic.Add("MeleeHitMelee5", Resources.Load<AudioClip>("MeleeHitMelee5"));
			this.audioClipDic.Add("MeleeHitAgentSmall", Resources.Load<AudioClip>("MeleeHitAgentSmall"));
			this.audioClipDic.Add("MeleeHitAgentSmall2", Resources.Load<AudioClip>("MeleeHitAgentSmall2"));
			this.audioClipDic.Add("MeleeHitAgentSmall3", Resources.Load<AudioClip>("MeleeHitAgentSmall3"));
			this.audioClipDic.Add("MeleeHitAgentLarge", Resources.Load<AudioClip>("MeleeHitAgentLarge"));
			this.audioClipDic.Add("MeleeHitAgentCutSmall", Resources.Load<AudioClip>("MeleeHitAgentCutSmall"));
			this.audioClipDic.Add("MeleeHitAgentCutLarge", Resources.Load<AudioClip>("MeleeHitAgentCutLarge"));
			this.audioClipDic.Add("ChloroformAgent", Resources.Load<AudioClip>("ChloroformAgent"));
			this.audioClipDic.Add("ChloroformAgent2", Resources.Load<AudioClip>("ChloroformAgent2"));
			this.audioClipDic.Add("TranquilizerHitAgent", Resources.Load<AudioClip>("TranquilizerHitAgent"));
			this.audioClipDic.Add("UseFood", Resources.Load<AudioClip>("UseFood"));
			this.audioClipDic.Add("UseDrink", Resources.Load<AudioClip>("UseDrink"));
			this.audioClipDic.Add("UseSyringe", Resources.Load<AudioClip>("UseSyringe"));
			this.audioClipDic.Add("QuestAccept", Resources.Load<AudioClip>("QuestAccept"));
			this.audioClipDic.Add("QuestComplete", Resources.Load<AudioClip>("QuestComplete"));
			this.audioClipDic.Add("QuestFail", Resources.Load<AudioClip>("QuestFail"));
			this.audioClipDic.Add("AgentTalk", Resources.Load<AudioClip>("AgentTalk"));
			this.audioClipDic.Add("AgentTalk2", Resources.Load<AudioClip>("AgentTalk2"));
			this.audioClipDic.Add("AgentTalk3", Resources.Load<AudioClip>("AgentTalk3"));
			this.audioClipDic.Add("AgentTalk4", Resources.Load<AudioClip>("AgentTalk4"));
			this.audioClipDic.Add("AgentTalk5", Resources.Load<AudioClip>("AgentTalk5"));
			this.audioClipDic.Add("AgentAlert", Resources.Load<AudioClip>("AgentAlert"));
			this.audioClipDic.Add("AgentAnnoyed", Resources.Load<AudioClip>("AgentAnnoyed"));
			this.audioClipDic.Add("AgentInvestigate", Resources.Load<AudioClip>("AgentInvestigate"));
			this.audioClipDic.Add("AgentInvestigate2", Resources.Load<AudioClip>("AgentInvestigate2"));
			this.audioClipDic.Add("AgentInvestigate3", Resources.Load<AudioClip>("AgentInvestigate3"));
			this.audioClipDic.Add("AgentFlee", Resources.Load<AudioClip>("AgentFlee"));
			this.audioClipDic.Add("AgentJoin", Resources.Load<AudioClip>("AgentJoin"));
			this.audioClipDic.Add("AgentJoin2", Resources.Load<AudioClip>("AgentJoin2"));
			this.audioClipDic.Add("AgentJoin3", Resources.Load<AudioClip>("AgentJoin3"));
			this.audioClipDic.Add("AgentOK", Resources.Load<AudioClip>("AgentOK"));
			this.audioClipDic.Add("AgentOK2", Resources.Load<AudioClip>("AgentOK2"));
			this.audioClipDic.Add("AgentRuckus", Resources.Load<AudioClip>("AgentRuckus"));
			this.audioClipDic.Add("AgentRuckus2", Resources.Load<AudioClip>("AgentRuckus2"));
			this.audioClipDic.Add("AgentRuckus3", Resources.Load<AudioClip>("AgentRuckus3"));
			this.audioClipDic.Add("AgentKnockOut", Resources.Load<AudioClip>("AgentKnockOut"));
			this.audioClipDic.Add("AgentKnockOut2", Resources.Load<AudioClip>("AgentKnockOut2"));
			this.audioClipDic.Add("AgentKnockOut3", Resources.Load<AudioClip>("AgentKnockOut3"));
			this.audioClipDic.Add("AgentGiant1", Resources.Load<AudioClip>("AgentGiant1"));
			this.audioClipDic.Add("AgentGiant2", Resources.Load<AudioClip>("AgentGiant2"));
			this.audioClipDic.Add("AgentGiant3", Resources.Load<AudioClip>("AgentGiant3"));
			this.audioClipDic.Add("AgentShrink", Resources.Load<AudioClip>("AgentShrink"));
			this.audioClipDic.Add("AgentJoke", Resources.Load<AudioClip>("AgentJoke"));
			this.audioClipDic.Add("ChestOpen", Resources.Load<AudioClip>("ChestOpen"));
			this.audioClipDic.Add("CantDo", Resources.Load<AudioClip>("CantDo"));
			this.audioClipDic.Add("Fail", Resources.Load<AudioClip>("Fail"));
			this.audioClipDic.Add("Win", Resources.Load<AudioClip>("Win"));
			this.audioClipDic.Add("BeginCombine", Resources.Load<AudioClip>("BeginCombine"));
			this.audioClipDic.Add("Hypnotize", Resources.Load<AudioClip>("Hypnotize"));
			this.audioClipDic.Add("OpenMenu", Resources.Load<AudioClip>("OpenMenu"));
			this.audioClipDic.Add("CloseMenu", Resources.Load<AudioClip>("CloseMenu"));
			this.audioClipDic.Add("MenuChangeOption", Resources.Load<AudioClip>("MenuChangeOption"));
			this.audioClipDic.Add("MenuMove", Resources.Load<AudioClip>("MenuMove"));
			this.audioClipDic.Add("SplitScreenSwitch", Resources.Load<AudioClip>("SplitScreenSwitch"));
			this.audioClipDic.Add("ItemHitItem", Resources.Load<AudioClip>("ItemHitItem"));
			this.audioClipDic.Add("GasSpawn", Resources.Load<AudioClip>("GasSpawn"));
			this.audioClipDic.Add("RadiationBlast", Resources.Load<AudioClip>("RadiationBlast"));
			this.audioClipDic.Add("Freeze", Resources.Load<AudioClip>("Freeze"));
			this.audioClipDic.Add("IceBreak", Resources.Load<AudioClip>("IceBreak"));
			this.audioClipDic.Add("LungePrepare", Resources.Load<AudioClip>("LungePrepare"));
			this.audioClipDic.Add("LungeSwing", Resources.Load<AudioClip>("LungeSwing"));
			this.audioClipDic.Add("LungeSwing2", Resources.Load<AudioClip>("LungeSwing2"));
			this.audioClipDic.Add("ChargePrepare", Resources.Load<AudioClip>("ChargePrepare"));
			this.audioClipDic.Add("ChargeIntoSolidWall", Resources.Load<AudioClip>("ChargeIntoSolidWall"));
			this.audioClipDic.Add("GhostGibberFire", Resources.Load<AudioClip>("GhostGibberFire"));
			this.audioClipDic.Add("GhostGibberLoop", Resources.Load<AudioClip>("GhostGibberLoop"));
			this.audioClipDic.Add("GhostGibberEnd", Resources.Load<AudioClip>("GhostGibberEnd"));
			this.audioClipDic.Add("GoInvisible", Resources.Load<AudioClip>("GoInvisible"));
			this.audioClipDic.Add("LoseStatusEffect", Resources.Load<AudioClip>("LoseStatusEffect"));
			this.audioClipDic.Add("HighVolume", Resources.Load<AudioClip>("HighVolume"));
			this.audioClipDic.Add("Hack", Resources.Load<AudioClip>("Hack"));
			this.audioClipDic.Add("Hack2", Resources.Load<AudioClip>("Hack2"));
			this.audioClipDic.Add("FloorTrap", Resources.Load<AudioClip>("FloorTrap"));
			this.audioClipDic.Add("OperateTrapDoor", Resources.Load<AudioClip>("OperateTrapDoor"));
			this.audioClipDic.Add("TrapDoorClose", Resources.Load<AudioClip>("TrapDoorClose"));
			this.audioClipDic.Add("FirePersist", Resources.Load<AudioClip>("FirePersist"));
			this.audioClipDic.Add("FireSpewerFire", Resources.Load<AudioClip>("FireSpewerFire"));
			this.audioClipDic.Add("FireHit", Resources.Load<AudioClip>("FireHit"));
			this.audioClipDic.Add("FireHitShort", Resources.Load<AudioClip>("FireHitShort"));
			this.audioClipDic.Add("Singe", Resources.Load<AudioClip>("Singe"));
			this.audioClipDic.Add("SecurityCamSpot", Resources.Load<AudioClip>("SecurityCamSpot"));
			this.audioClipDic.Add("TripLaser", Resources.Load<AudioClip>("TripLaser"));
			this.audioClipDic.Add("TripLaser2", Resources.Load<AudioClip>("TripLaser2"));
			this.audioClipDic.Add("SecurityShutdown", Resources.Load<AudioClip>("SecurityShutdown"));
			this.audioClipDic.Add("FallInHole", Resources.Load<AudioClip>("FallInHole"));
			this.audioClipDic.Add("Slip", Resources.Load<AudioClip>("Slip"));
			this.audioClipDic.Add("SlipLand", Resources.Load<AudioClip>("SlipLand"));
			this.audioClipDic.Add("MeleeHitMeleeBlade", Resources.Load<AudioClip>("MeleeHitMeleeBlade"));
			this.audioClipDic.Add("MeleeHitMeleeBlade2", Resources.Load<AudioClip>("MeleeHitMeleeBlade2"));
			this.audioClipDic.Add("MeleeHitMeleeBlade3", Resources.Load<AudioClip>("MeleeHitMeleeBlade3"));
			this.audioClipDic.Add("MeleeHitMeleeBlade4", Resources.Load<AudioClip>("MeleeHitMeleeBlade4"));
			this.audioClipDic.Add("BearTrapSnap", Resources.Load<AudioClip>("BearTrapSnap"));
			this.audioClipDic.Add("AgentRevive", Resources.Load<AudioClip>("AgentRevive"));
			this.audioClipDic.Add("AgentArrest", Resources.Load<AudioClip>("AgentArrest"));
			this.audioClipDic.Add("Heal", Resources.Load<AudioClip>("Heal"));
			this.audioClipDic.Add("FireExtinguisherFire", Resources.Load<AudioClip>("FireExtinguisherFire"));
			this.audioClipDic.Add("FireExtinguisherLoop", Resources.Load<AudioClip>("FireExtinguisherLoop"));
			this.audioClipDic.Add("FireExtinguisherEnd", Resources.Load<AudioClip>("FireExtinguisherEnd"));
			this.audioClipDic.Add("LeafBlowerFire", Resources.Load<AudioClip>("LeafBlowerFire"));
			this.audioClipDic.Add("LeafBlowerLoop", Resources.Load<AudioClip>("LeafBlowerLoop"));
			this.audioClipDic.Add("LeafBlowerEnd", Resources.Load<AudioClip>("LeafBlowerEnd"));
			this.audioClipDic.Add("WaterBlastFire", Resources.Load<AudioClip>("WaterBlastFire"));
			this.audioClipDic.Add("WaterBlastLoop", Resources.Load<AudioClip>("WaterBlastLoop"));
			this.audioClipDic.Add("WaterBlastEnd", Resources.Load<AudioClip>("WaterBlastEnd"));
			this.audioClipDic.Add("ExplosionEMP", Resources.Load<AudioClip>("ExplosionEMP"));
			this.audioClipDic.Add("WaterPistolFire", Resources.Load<AudioClip>("WaterPistolFire"));
			this.audioClipDic.Add("WaterHit", Resources.Load<AudioClip>("WaterHit"));
			this.audioClipDic.Add("ChainsawSwing", Resources.Load<AudioClip>("ChainsawSwing"));
			this.audioClipDic.Add("ChainsawSwing2", Resources.Load<AudioClip>("ChainsawSwing2"));
			this.audioClipDic.Add("Possess", Resources.Load<AudioClip>("Possess"));
			this.audioClipDic.Add("Depossess", Resources.Load<AudioClip>("Depossess"));
			this.audioClipDic.Add("Hoist", Resources.Load<AudioClip>("Hoist"));
			this.audioClipDic.Add("TakePicture", Resources.Load<AudioClip>("TakePicture"));
			this.audioClipDic.Add("DialogueTextCrawl1", Resources.Load<AudioClip>("DialogueTextCrawl1"));
			this.audioClipDic.Add("DialogueTextCrawl2", Resources.Load<AudioClip>("DialogueTextCrawl2"));
			this.audioClipDic.Add("DialogueTextCrawl3", Resources.Load<AudioClip>("DialogueTextCrawl3"));
			this.audioClipDic.Add("DialogueTextCrawl4", Resources.Load<AudioClip>("DialogueTextCrawl4"));
			this.audioClipDic.Add("DialogueTextCrawl5", Resources.Load<AudioClip>("DialogueTextCrawl5"));
			this.audioClipDic.Add("DialogueTextCrawl6", Resources.Load<AudioClip>("DialogueTextCrawl6"));
			this.audioClipDic.Add("DialogueTextCrawl7", Resources.Load<AudioClip>("DialogueTextCrawl7"));
			this.audioClipDic.Add("DialogueTextCrawl8", Resources.Load<AudioClip>("DialogueTextCrawl8"));
			this.audioClipDic.Add("BloodSuck", Resources.Load<AudioClip>("BloodSuck"));
			this.audioClipDic.Add("LevelWarning", Resources.Load<AudioClip>("LevelWarning"));
			this.audioClipDic.Add("Recharge", Resources.Load<AudioClip>("Recharge"));
			this.audioClipDic.Add("ChargeLand", Resources.Load<AudioClip>("ChargeLand"));
			this.audioClipDic.Add("ChargeLaunch", Resources.Load<AudioClip>("ChargeLaunch"));
			this.audioClipDic.Add("AgentLaugh", Resources.Load<AudioClip>("AgentLaugh"));
			this.audioClipDic.Add("PushTrap", Resources.Load<AudioClip>("PushTrap"));
			this.audioClipDic.Add("PushTrapHit", Resources.Load<AudioClip>("PushTrapHit"));
			this.audioClipDic.Add("PushTrapHitWall", Resources.Load<AudioClip>("PushTrapHitWall"));
			this.audioClipDic.Add("PushTrapRetract", Resources.Load<AudioClip>("PushTrapRetract"));
			this.audioClipDic.Add("Dizzy", Resources.Load<AudioClip>("Dizzy"));
			this.audioClipDic.Add("WerewolfSlash1", Resources.Load<AudioClip>("WerewolfSlash1"));
			this.audioClipDic.Add("WerewolfSlash2", Resources.Load<AudioClip>("WerewolfSlash2"));
			this.audioClipDic.Add("Intro_Whoosh", Resources.Load<AudioClip>("Intro_Whoosh"));
			this.audioClipDic.Add("Intro_Hit", Resources.Load<AudioClip>("Intro_Hit"));
			this.audioClipDic.Add("BigUnlock", Resources.Load<AudioClip>("BigUnlock"));
			this.audioClipDic.Add("BuyUnlock", Resources.Load<AudioClip>("BuyUnlock"));
			this.audioClipDic.Add("SelectCharacter", Resources.Load<AudioClip>("SelectCharacter"));
			this.audioClipDic.Add("SelectCharacter2", Resources.Load<AudioClip>("SelectCharacter2"));
			this.audioClipDic.Add("SelectCharacter3", Resources.Load<AudioClip>("SelectCharacter3"));
			this.audioClipDic.Add("SelectCharacter4", Resources.Load<AudioClip>("SelectCharacter4"));
			this.audioClipDic.Add("UseCocaine", Resources.Load<AudioClip>("UseCocaine"));
			this.audioClipDic.Add("ArmedMine", Resources.Load<AudioClip>("ArmedMine"));
			this.audioClipDic.Add("ExplodeDizzy", Resources.Load<AudioClip>("ExplodeDizzy"));
			this.audioClipDic.Add("WerewolfTransform", Resources.Load<AudioClip>("WerewolfTransform"));
			this.audioClipDic.Add("WerewolfTransformBack", Resources.Load<AudioClip>("WerewolfTransformBack"));
			this.audioClipDic.Add("ElectroZap", Resources.Load<AudioClip>("ElectroZap"));
			this.audioClipDic.Add("ElectroZap2", Resources.Load<AudioClip>("ElectroZap2"));
			this.audioClipDic.Add("PourOil", Resources.Load<AudioClip>("PourOil"));
			this.audioClipDic.Add("PourOil2", Resources.Load<AudioClip>("PourOil2"));
			this.audioClipDic.Add("PourOil3", Resources.Load<AudioClip>("PourOil3"));
			this.audioClipDic.Add("PourOil4", Resources.Load<AudioClip>("PourOil4"));
			this.audioClipDic.Add("PourOil5", Resources.Load<AudioClip>("PourOil5"));
			this.audioClipDic.Add("ExplodeWater", Resources.Load<AudioClip>("ExplodeWater"));
			this.audioClipDic.Add("ExplodeSlime", Resources.Load<AudioClip>("ExplodeSlime"));
			this.audioClipDic.Add("ExplodeGiant", Resources.Load<AudioClip>("ExplodeGiant"));
			this.audioClipDic.Add("UseCigaretteLighter", Resources.Load<AudioClip>("UseCigaretteLighter"));
			this.audioClipDic.Add("ItemFallInHole", Resources.Load<AudioClip>("ItemFallInHole"));
			this.audioClipDic.Add("ItemFallInHole2", Resources.Load<AudioClip>("ItemFallInHole2"));
			this.audioClipDic.Add("FireHydrantBreak", Resources.Load<AudioClip>("FireHydrantBreak"));
			this.audioClipDic.Add("BushDestroy", Resources.Load<AudioClip>("BushDestroy"));
			this.audioClipDic.Add("PolluteWater", Resources.Load<AudioClip>("PolluteWater"));
			this.audioClipDic.Add("Hide", Resources.Load<AudioClip>("Hide"));
			this.audioClipDic.Add("UnHide", Resources.Load<AudioClip>("UnHide"));
			this.audioClipDic.Add("BiteCannibal", Resources.Load<AudioClip>("BiteCannibal"));
			this.audioClipDic.Add("BiteCannibal2", Resources.Load<AudioClip>("BiteCannibal2"));
			this.audioClipDic.Add("BiteCannibal3", Resources.Load<AudioClip>("BiteCannibal3"));
			this.audioClipDic.Add("CannibalFinish", Resources.Load<AudioClip>("CannibalFinish"));
			this.audioClipDic.Add("JumpIntoWater", Resources.Load<AudioClip>("JumpIntoWater"));
			this.audioClipDic.Add("JumpIntoWater2", Resources.Load<AudioClip>("JumpIntoWater2"));
			this.audioClipDic.Add("JumpIntoWater3", Resources.Load<AudioClip>("JumpIntoWater3"));
			this.audioClipDic.Add("JumpOutWater", Resources.Load<AudioClip>("JumpOutWater"));
			this.audioClipDic.Add("Jump", Resources.Load<AudioClip>("Jump"));
			this.audioClipDic.Add("Land", Resources.Load<AudioClip>("Land"));
			this.audioClipDic.Add("SilencedGun", Resources.Load<AudioClip>("SilencedGun"));
			this.audioClipDic.Add("SilencedGun2", Resources.Load<AudioClip>("SilencedGun2"));
			this.audioClipDic.Add("SilencedGun3", Resources.Load<AudioClip>("SilencedGun3"));
			this.audioClipDic.Add("AgentEnslave", Resources.Load<AudioClip>("AgentEnslave"));
			this.audioClipDic.Add("UseBlindenizer", Resources.Load<AudioClip>("UseBlindenizer"));
			this.audioClipDic.Add("UseEarwarpWhistle", Resources.Load<AudioClip>("UseEarwarpWhistle"));
			this.audioClipDic.Add("Paralyzer", Resources.Load<AudioClip>("Paralyzer"));
			this.audioClipDic.Add("SawBladeHit", Resources.Load<AudioClip>("SawBladeHit"));
			this.audioClipDic.Add("SawBladeHit2", Resources.Load<AudioClip>("SawBladeHit2"));
			this.audioClipDic.Add("TaserFire", Resources.Load<AudioClip>("TaserFire"));
			this.audioClipDic.Add("TaserFireFail", Resources.Load<AudioClip>("TaserFireFail"));
			this.audioClipDic.Add("TaserHitAgent", Resources.Load<AudioClip>("TaserHitAgent"));
			this.audioClipDic.Add("KillerPlantBite", Resources.Load<AudioClip>("KillerPlantBite"));
			this.audioClipDic.Add("KillerPlantSnap", Resources.Load<AudioClip>("KillerPlantSnap"));
			this.audioClipDic.Add("KillerPlantSnap2", Resources.Load<AudioClip>("KillerPlantSnap2"));
			this.audioClipDic.Add("KillerPlantSnapOther", Resources.Load<AudioClip>("KillerPlantSnapOther"));
			this.audioClipDic.Add("SpitFireball", Resources.Load<AudioClip>("SpitFireball"));
			this.audioClipDic.Add("FireballHitAgent", Resources.Load<AudioClip>("FireballHitAgent"));
			this.audioClipDic.Add("WaterFire", Resources.Load<AudioClip>("WaterFire"));
			this.audioClipDic.Add("WithdrawalStart", Resources.Load<AudioClip>("WithdrawalStart"));
			this.audioClipDic.Add("MineCart", Resources.Load<AudioClip>("MineCart"));
			this.audioClipDic.Add("SecurityCamTurn", Resources.Load<AudioClip>("SecurityCamTurn"));
			this.audioClipDic.Add("FlamingBarrelCrackle", Resources.Load<AudioClip>("FlamingBarrelCrackle"));
			this.audioClipDic.Add("SawBladeRun", Resources.Load<AudioClip>("SawBladeRun"));
			this.audioClipDic.Add("GasConstant", Resources.Load<AudioClip>("GasConstant"));
			this.audioClipDic.Add("FireConstant", Resources.Load<AudioClip>("FireConstant"));
			this.audioClipDic.Add("RobotWalk", Resources.Load<AudioClip>("RobotWalk"));
			this.audioClipDic.Add("Countdown", Resources.Load<AudioClip>("Countdown"));
			this.audioClipDic.Add("CountdownEnd", Resources.Load<AudioClip>("CountdownEnd"));
			this.audioClipDic.Add("AgentReviveZombie", Resources.Load<AudioClip>("AgentReviveZombie"));
			this.audioClipDic.Add("ZombieSpitCharge", Resources.Load<AudioClip>("ZombieSpitCharge"));
			this.audioClipDic.Add("ZombieSpitFire", Resources.Load<AudioClip>("ZombieSpitFire"));
			this.audioClipDic.Add("UseCigarettes", Resources.Load<AudioClip>("UseCigarettes"));
			this.audioClipDic.Add("UseItemTeleporter", Resources.Load<AudioClip>("UseItemTeleporter"));
			this.audioClipDic.Add("UseItemTeleporter2", Resources.Load<AudioClip>("UseItemTeleporter2"));
			this.audioClipDic.Add("UseItemTeleporter3", Resources.Load<AudioClip>("UseItemTeleporter3"));
			this.audioClipDic.Add("UseCologne", Resources.Load<AudioClip>("UseCologne"));
			this.audioClipDic.Add("WithdrawalDamage", Resources.Load<AudioClip>("WithdrawalDamage"));
			this.audioClipDic.Add("Poisoned", Resources.Load<AudioClip>("Poisoned"));
			this.audioClipDic.Add("PoisonDamage", Resources.Load<AudioClip>("PoisonDamage"));
			this.audioClipDic.Add("LampDestroy", Resources.Load<AudioClip>("LampDestroy"));
			this.audioClipDic.Add("ChooseDisaster", Resources.Load<AudioClip>("ChooseDisaster"));
			this.audioClipDic.Add("ChooseReward", Resources.Load<AudioClip>("ChooseReward"));
			this.audioClipDic.Add("TreeDestroy", Resources.Load<AudioClip>("TreeDestroy"));
			this.audioClipDic.Add("RobotDeath", Resources.Load<AudioClip>("RobotDeath"));
			this.audioClipDic.Add("ConveyorBelt", Resources.Load<AudioClip>("ConveyorBelt"));
		}
		else
		{
			base.StartCoroutine(this.LoadFile("Operating"));
			base.StartCoroutine(this.LoadFile("OperatingArrest"));
			base.StartCoroutine(this.LoadFile("OperatingElectronicsSuccess"));
			base.StartCoroutine(this.LoadFile("ShowInterface"));
			base.StartCoroutine(this.LoadFile("HideInterface"));
			base.StartCoroutine(this.LoadFile("ClickButton"));
			base.StartCoroutine(this.LoadFile("SelectItem"));
			base.StartCoroutine(this.LoadFile("BuyItem"));
			base.StartCoroutine(this.LoadFile("SellItem"));
			base.StartCoroutine(this.LoadFile("LevelUp"));
			base.StartCoroutine(this.LoadFile("AddTrait"));
			base.StartCoroutine(this.LoadFile("ThrowItem"));
			base.StartCoroutine(this.LoadFile("DropItem"));
			base.StartCoroutine(this.LoadFile("EquipWeapon"));
			base.StartCoroutine(this.LoadFile("EquipArmor"));
			base.StartCoroutine(this.LoadFile("CombineItem"));
			base.StartCoroutine(this.LoadFile("AgentDie"));
			base.StartCoroutine(this.LoadFile("AgentDie1"));
			base.StartCoroutine(this.LoadFile("AgentDie2"));
			base.StartCoroutine(this.LoadFile("AgentDie3"));
			base.StartCoroutine(this.LoadFile("PlayerDeath"));
			base.StartCoroutine(this.LoadFile("AgentGib"));
			base.StartCoroutine(this.LoadFile("ObjectDestroy"));
			base.StartCoroutine(this.LoadFile("DoorOpen"));
			base.StartCoroutine(this.LoadFile("DoorCloseAI"));
			base.StartCoroutine(this.LoadFile("DoorOpenAI"));
			base.StartCoroutine(this.LoadFile("DoorClose"));
			base.StartCoroutine(this.LoadFile("DoorKnock"));
			base.StartCoroutine(this.LoadFile("RapOnWindow"));
			base.StartCoroutine(this.LoadFile("Boombox1"));
			base.StartCoroutine(this.LoadFile("Boombox2"));
			base.StartCoroutine(this.LoadFile("Teleport"));
			base.StartCoroutine(this.LoadFile("WallDestroy"));
			base.StartCoroutine(this.LoadFile("WindowDamage"));
			base.StartCoroutine(this.LoadFile("Explosion"));
			base.StartCoroutine(this.LoadFile("RocketLauncherHitIndestructible"));
			base.StartCoroutine(this.LoadFile("SwingWeaponFist"));
			base.StartCoroutine(this.LoadFile("SwingWeaponSmall"));
			base.StartCoroutine(this.LoadFile("SwingWeaponLarge"));
			base.StartCoroutine(this.LoadFile("MeleeWeaponBreak"));
			base.StartCoroutine(this.LoadFile("ArmorBreak"));
			base.StartCoroutine(this.LoadFile("AmmoOut1"));
			base.StartCoroutine(this.LoadFile("AmmoOut2"));
			base.StartCoroutine(this.LoadFile("FlamethrowerFire"));
			base.StartCoroutine(this.LoadFile("FlamethrowerLoop"));
			base.StartCoroutine(this.LoadFile("FlamethrowerEnd"));
			base.StartCoroutine(this.LoadFile("FreezeRayFire"));
			base.StartCoroutine(this.LoadFile("ShrinkRayFire"));
			base.StartCoroutine(this.LoadFile("MachineGunFire"));
			base.StartCoroutine(this.LoadFile("PistolFire"));
			base.StartCoroutine(this.LoadFile("RocketLauncherFire"));
			base.StartCoroutine(this.LoadFile("ShotgunFire"));
			base.StartCoroutine(this.LoadFile("TranquilizerFire"));
			base.StartCoroutine(this.LoadFile("BulletHitAgent"));
			base.StartCoroutine(this.LoadFile("BulletHitIndestructibleObject"));
			base.StartCoroutine(this.LoadFile("BulletHitObject"));
			base.StartCoroutine(this.LoadFile("BulletHitWall"));
			base.StartCoroutine(this.LoadFile("MeleeHitMelee"));
			base.StartCoroutine(this.LoadFile("MeleeHitMelee2"));
			base.StartCoroutine(this.LoadFile("MeleeHitMelee3"));
			base.StartCoroutine(this.LoadFile("MeleeHitMelee4"));
			base.StartCoroutine(this.LoadFile("MeleeHitMelee5"));
			base.StartCoroutine(this.LoadFile("MeleeHitAgentSmall"));
			base.StartCoroutine(this.LoadFile("MeleeHitAgentSmall2"));
			base.StartCoroutine(this.LoadFile("MeleeHitAgentSmall3"));
			base.StartCoroutine(this.LoadFile("MeleeHitAgentLarge"));
			base.StartCoroutine(this.LoadFile("MeleeHitAgentCutSmall"));
			base.StartCoroutine(this.LoadFile("MeleeHitAgentCutLarge"));
			base.StartCoroutine(this.LoadFile("ChloroformAgent"));
			base.StartCoroutine(this.LoadFile("ChloroformAgent2"));
			base.StartCoroutine(this.LoadFile("TranquilizerHitAgent"));
			base.StartCoroutine(this.LoadFile("UseFood"));
			base.StartCoroutine(this.LoadFile("UseDrink"));
			base.StartCoroutine(this.LoadFile("UseSyringe"));
			base.StartCoroutine(this.LoadFile("QuestAccept"));
			base.StartCoroutine(this.LoadFile("QuestComplete"));
			base.StartCoroutine(this.LoadFile("QuestFail"));
			base.StartCoroutine(this.LoadFile("AgentTalk"));
			base.StartCoroutine(this.LoadFile("AgentTalk2"));
			base.StartCoroutine(this.LoadFile("AgentTalk3"));
			base.StartCoroutine(this.LoadFile("AgentTalk4"));
			base.StartCoroutine(this.LoadFile("AgentTalk5"));
			base.StartCoroutine(this.LoadFile("AgentAlert"));
			base.StartCoroutine(this.LoadFile("AgentAnnoyed"));
			base.StartCoroutine(this.LoadFile("AgentInvestigate"));
			base.StartCoroutine(this.LoadFile("AgentInvestigate2"));
			base.StartCoroutine(this.LoadFile("AgentInvestigate3"));
			base.StartCoroutine(this.LoadFile("AgentFlee"));
			base.StartCoroutine(this.LoadFile("AgentJoin"));
			base.StartCoroutine(this.LoadFile("AgentJoin2"));
			base.StartCoroutine(this.LoadFile("AgentJoin3"));
			base.StartCoroutine(this.LoadFile("AgentOK"));
			base.StartCoroutine(this.LoadFile("AgentOK2"));
			base.StartCoroutine(this.LoadFile("AgentRuckus"));
			base.StartCoroutine(this.LoadFile("AgentRuckus2"));
			base.StartCoroutine(this.LoadFile("AgentRuckus3"));
			base.StartCoroutine(this.LoadFile("AgentKnockOut"));
			base.StartCoroutine(this.LoadFile("AgentKnockOut2"));
			base.StartCoroutine(this.LoadFile("AgentKnockOut3"));
			base.StartCoroutine(this.LoadFile("AgentGiant1"));
			base.StartCoroutine(this.LoadFile("AgentGiant2"));
			base.StartCoroutine(this.LoadFile("AgentGiant3"));
			base.StartCoroutine(this.LoadFile("AgentShrink"));
			base.StartCoroutine(this.LoadFile("AgentJoke"));
			base.StartCoroutine(this.LoadFile("ChestOpen"));
			base.StartCoroutine(this.LoadFile("CantDo"));
			base.StartCoroutine(this.LoadFile("Fail"));
			base.StartCoroutine(this.LoadFile("Win"));
			base.StartCoroutine(this.LoadFile("BeginCombine"));
			base.StartCoroutine(this.LoadFile("OpenMenu"));
			base.StartCoroutine(this.LoadFile("CloseMenu"));
			base.StartCoroutine(this.LoadFile("MenuChangeOption"));
			base.StartCoroutine(this.LoadFile("MenuMove"));
			base.StartCoroutine(this.LoadFile("SplitScreenSwitch"));
			base.StartCoroutine(this.LoadFile("ItemHitItem"));
			base.StartCoroutine(this.LoadFile("GasSpawn"));
			base.StartCoroutine(this.LoadFile("RadiationBlast"));
			base.StartCoroutine(this.LoadFile("Freeze"));
			base.StartCoroutine(this.LoadFile("IceBreak"));
			base.StartCoroutine(this.LoadFile("LungePrepare"));
			base.StartCoroutine(this.LoadFile("LungeSwing"));
			base.StartCoroutine(this.LoadFile("LungeSwing2"));
			base.StartCoroutine(this.LoadFile("ChargePrepare"));
			base.StartCoroutine(this.LoadFile("ChargeIntoSolidWall"));
			base.StartCoroutine(this.LoadFile("GhostGibberFire"));
			base.StartCoroutine(this.LoadFile("GhostGibberLoop"));
			base.StartCoroutine(this.LoadFile("GhostGibberEnd"));
			base.StartCoroutine(this.LoadFile("GoInvisible"));
			base.StartCoroutine(this.LoadFile("LoseStatusEffect"));
			base.StartCoroutine(this.LoadFile("HighVolume"));
			base.StartCoroutine(this.LoadFile("Hack"));
			base.StartCoroutine(this.LoadFile("Hack2"));
			base.StartCoroutine(this.LoadFile("FloorTrap"));
			base.StartCoroutine(this.LoadFile("OperateTrapDoor"));
			base.StartCoroutine(this.LoadFile("TrapDoorClose"));
			base.StartCoroutine(this.LoadFile("FirePersist"));
			base.StartCoroutine(this.LoadFile("FireSpewerFire"));
			base.StartCoroutine(this.LoadFile("FireHit"));
			base.StartCoroutine(this.LoadFile("FireHitShort"));
			base.StartCoroutine(this.LoadFile("Singe"));
			base.StartCoroutine(this.LoadFile("SecurityCamSpot"));
			base.StartCoroutine(this.LoadFile("TripLaser"));
			base.StartCoroutine(this.LoadFile("TripLaser2"));
			base.StartCoroutine(this.LoadFile("SecurityShutdown"));
			base.StartCoroutine(this.LoadFile("FallInHole"));
			base.StartCoroutine(this.LoadFile("Slip"));
			base.StartCoroutine(this.LoadFile("SlipLand"));
			base.StartCoroutine(this.LoadFile("MeleeHitMeleeBlade"));
			base.StartCoroutine(this.LoadFile("MeleeHitMeleeBlade2"));
			base.StartCoroutine(this.LoadFile("MeleeHitMeleeBlade3"));
			base.StartCoroutine(this.LoadFile("MeleeHitMeleeBlade4"));
			base.StartCoroutine(this.LoadFile("BearTrapSnap"));
			base.StartCoroutine(this.LoadFile("AgentRevive"));
			base.StartCoroutine(this.LoadFile("AgentArrest"));
			base.StartCoroutine(this.LoadFile("Heal"));
			base.StartCoroutine(this.LoadFile("FireExtinguisherFire"));
			base.StartCoroutine(this.LoadFile("FireExtinguisherLoop"));
			base.StartCoroutine(this.LoadFile("FireExtinguisherEnd"));
			base.StartCoroutine(this.LoadFile("LeafBlowerFire"));
			base.StartCoroutine(this.LoadFile("LeafBlowerLoop"));
			base.StartCoroutine(this.LoadFile("LeafBlowerEnd"));
			base.StartCoroutine(this.LoadFile("WaterBlastFire"));
			base.StartCoroutine(this.LoadFile("WaterBlastLoop"));
			base.StartCoroutine(this.LoadFile("WaterBlastEnd"));
			base.StartCoroutine(this.LoadFile("ExplosionEMP"));
			base.StartCoroutine(this.LoadFile("WaterPistolFire"));
			base.StartCoroutine(this.LoadFile("WaterHit"));
			base.StartCoroutine(this.LoadFile("ChainsawSwing"));
			base.StartCoroutine(this.LoadFile("ChainsawSwing2"));
			base.StartCoroutine(this.LoadFile("Possess"));
			base.StartCoroutine(this.LoadFile("Depossess"));
			base.StartCoroutine(this.LoadFile("Hoist"));
			base.StartCoroutine(this.LoadFile("TakePicture"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl1"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl2"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl3"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl4"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl5"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl6"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl7"));
			base.StartCoroutine(this.LoadFile("DialogueTextCrawl8"));
			base.StartCoroutine(this.LoadFile("BloodSuck"));
			base.StartCoroutine(this.LoadFile("LevelWarning"));
			base.StartCoroutine(this.LoadFile("Recharge"));
			base.StartCoroutine(this.LoadFile("ChargeLand"));
			base.StartCoroutine(this.LoadFile("ChargeLaunch"));
			base.StartCoroutine(this.LoadFile("AgentLaugh"));
			base.StartCoroutine(this.LoadFile("PushTrap"));
			base.StartCoroutine(this.LoadFile("PushTrapHit"));
			base.StartCoroutine(this.LoadFile("PushTrapHitWall"));
			base.StartCoroutine(this.LoadFile("PushTrapRetract"));
			base.StartCoroutine(this.LoadFile("Dizzy"));
			base.StartCoroutine(this.LoadFile("WerewolfSlash1"));
			base.StartCoroutine(this.LoadFile("WerewolfSlash2"));
			base.StartCoroutine(this.LoadFile("Intro_Whoosh"));
			base.StartCoroutine(this.LoadFile("Intro_Hit"));
			base.StartCoroutine(this.LoadFile("BigUnlock"));
			base.StartCoroutine(this.LoadFile("BuyUnlock"));
			base.StartCoroutine(this.LoadFile("SelectCharacter"));
			base.StartCoroutine(this.LoadFile("SelectCharacter2"));
			base.StartCoroutine(this.LoadFile("SelectCharacter3"));
			base.StartCoroutine(this.LoadFile("SelectCharacter4"));
			base.StartCoroutine(this.LoadFile("UseCocaine"));
			base.StartCoroutine(this.LoadFile("ArmedMine"));
			base.StartCoroutine(this.LoadFile("ExplodeDizzy"));
			base.StartCoroutine(this.LoadFile("WerewolfTransform"));
			base.StartCoroutine(this.LoadFile("WerewolfTransformBack"));
			base.StartCoroutine(this.LoadFile("ElectroZap"));
			base.StartCoroutine(this.LoadFile("ElectroZap2"));
			base.StartCoroutine(this.LoadFile("PourOil"));
			base.StartCoroutine(this.LoadFile("PourOil2"));
			base.StartCoroutine(this.LoadFile("PourOil3"));
			base.StartCoroutine(this.LoadFile("PourOil4"));
			base.StartCoroutine(this.LoadFile("PourOil5"));
			base.StartCoroutine(this.LoadFile("ExplodeWater"));
			base.StartCoroutine(this.LoadFile("ExplodeSlime"));
			base.StartCoroutine(this.LoadFile("ExplodeGiant"));
			base.StartCoroutine(this.LoadFile("UseCigaretteLighter"));
			base.StartCoroutine(this.LoadFile("ItemFallInHole"));
			base.StartCoroutine(this.LoadFile("ItemFallInHole2"));
			base.StartCoroutine(this.LoadFile("FireHydrantBreak"));
			base.StartCoroutine(this.LoadFile("BushDestroy"));
			base.StartCoroutine(this.LoadFile("PolluteWater"));
			base.StartCoroutine(this.LoadFile("Hide"));
			base.StartCoroutine(this.LoadFile("UnHide"));
			base.StartCoroutine(this.LoadFile("BiteCannibal"));
			base.StartCoroutine(this.LoadFile("BiteCannibal2"));
			base.StartCoroutine(this.LoadFile("BiteCannibal3"));
			base.StartCoroutine(this.LoadFile("CannibalFinish"));
			base.StartCoroutine(this.LoadFile("JumpIntoWater"));
			base.StartCoroutine(this.LoadFile("JumpIntoWater2"));
			base.StartCoroutine(this.LoadFile("JumpIntoWater3"));
			base.StartCoroutine(this.LoadFile("JumpOutWater"));
			base.StartCoroutine(this.LoadFile("Jump"));
			base.StartCoroutine(this.LoadFile("Land"));
			base.StartCoroutine(this.LoadFile("SilencedGun"));
			base.StartCoroutine(this.LoadFile("SilencedGun2"));
			base.StartCoroutine(this.LoadFile("SilencedGun3"));
			base.StartCoroutine(this.LoadFile("AgentEnslave"));
			base.StartCoroutine(this.LoadFile("UseBlindenizer"));
			base.StartCoroutine(this.LoadFile("UseEarwarpWhistle"));
			base.StartCoroutine(this.LoadFile("Paralyzer"));
			base.StartCoroutine(this.LoadFile("SawBladeHit"));
			base.StartCoroutine(this.LoadFile("SawBladeHit2"));
			base.StartCoroutine(this.LoadFile("TaserFire"));
			base.StartCoroutine(this.LoadFile("TaserFireFail"));
			base.StartCoroutine(this.LoadFile("TaserHitAgent"));
			base.StartCoroutine(this.LoadFile("KillerPlantBite"));
			base.StartCoroutine(this.LoadFile("KillerPlantSnap"));
			base.StartCoroutine(this.LoadFile("KillerPlantSnap2"));
			base.StartCoroutine(this.LoadFile("KillerPlantSnapOther"));
			base.StartCoroutine(this.LoadFile("SpitFireball"));
			base.StartCoroutine(this.LoadFile("FireballHitAgent"));
			base.StartCoroutine(this.LoadFile("WaterFire"));
			base.StartCoroutine(this.LoadFile("WithdrawalStart"));
			base.StartCoroutine(this.LoadFile("MineCart"));
			base.StartCoroutine(this.LoadFile("SecurityCamTurn"));
			base.StartCoroutine(this.LoadFile("FlamingBarrelCrackle"));
			base.StartCoroutine(this.LoadFile("SawBladeRun"));
			base.StartCoroutine(this.LoadFile("GasConstant"));
			base.StartCoroutine(this.LoadFile("FireConstant"));
			base.StartCoroutine(this.LoadFile("RobotWalk"));
			base.StartCoroutine(this.LoadFile("Countdown"));
			base.StartCoroutine(this.LoadFile("CountdownEnd"));
			base.StartCoroutine(this.LoadFile("AgentReviveZombie"));
			base.StartCoroutine(this.LoadFile("ZombieSpitCharge"));
			base.StartCoroutine(this.LoadFile("ZombieSpitFire"));
			base.StartCoroutine(this.LoadFile("UseCigarettes"));
			base.StartCoroutine(this.LoadFile("UseItemTeleporter"));
			base.StartCoroutine(this.LoadFile("UseItemTeleporter2"));
			base.StartCoroutine(this.LoadFile("UseItemTeleporter3"));
			base.StartCoroutine(this.LoadFile("UseCologne"));
			base.StartCoroutine(this.LoadFile("WithdrawalDamage"));
			base.StartCoroutine(this.LoadFile("Poisoned"));
			base.StartCoroutine(this.LoadFile("PoisonDamage"));
			base.StartCoroutine(this.LoadFile("LampDestroy"));
			base.StartCoroutine(this.LoadFile("ChooseDisaster"));
			base.StartCoroutine(this.LoadFile("ChooseReward"));
			base.StartCoroutine(this.LoadFile("TreeDestroy"));
			base.StartCoroutine(this.LoadFile("RobotDeath"));
			base.StartCoroutine(this.LoadFile("ConveyorBelt"));
		}
		foreach (KeyValuePair<string, AudioClip> keyValuePair in this.audioClipDic)
		{
			this.audioClipList.Add(keyValuePair.Key);
		}
	}

	public void MusicLoad()
	{
		this.musicTracks = this.gc.sessionDataBig.musicTracks;
		if (this.gc.sessionDataBig.musicTrackDic.Count == 0)
		{
			if (!this.readInFiles)
			{
				this.gc.sessionDataBig.musicTrackDic.Add("Level1_1", Resources.Load<AudioClip>("Level1_1"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level1_2", Resources.Load<AudioClip>("Level1_2"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level1_3", Resources.Load<AudioClip>("Level1_3"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level2_1", Resources.Load<AudioClip>("Level2_1"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level2_2", Resources.Load<AudioClip>("Level2_2"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level2_3", Resources.Load<AudioClip>("Level2_3"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level3_1", Resources.Load<AudioClip>("Level3_1"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level3_2", Resources.Load<AudioClip>("Level3_2"));
				this.gc.sessionDataBig.musicTrackDic.Add("Level3_3", Resources.Load<AudioClip>("Level3_3"));
				this.gc.sessionDataBig.musicTrackDic.Add("Intro_Loop", Resources.Load<AudioClip>("Intro_Loop"));
				this.gc.sessionDataBig.musicTrackDic.Add("Track_A_Tutorial_Start", Resources.Load<AudioClip>("Track_A_Tutorial_Start"));
				this.gc.sessionDataBig.musicTrackDic.Add("Home_Base_v2", Resources.Load<AudioClip>("Home_Base_v2"));
				this.gc.sessionDataBig.musicTrackDic.Add("Track_Hype_v4", Resources.Load<AudioClip>("Track_Hype_v4"));
				this.gc.sessionDataBig.musicTracks = this.musicTracks;
			}
			else
			{
				base.StartCoroutine(this.LoadMusicFile("Track1"));
				base.StartCoroutine(this.LoadMusicFile("Track2"));
				base.StartCoroutine(this.LoadMusicFile("Track3"));
				base.StartCoroutine(this.LoadMusicFile("Track4"));
				base.StartCoroutine(this.LoadMusicFile("Track5"));
				base.StartCoroutine(this.LoadMusicFile("Track6"));
				base.StartCoroutine(this.LoadMusicFile("Track7"));
				base.StartCoroutine(this.LoadMusicFile("Track8"));
				base.StartCoroutine(this.LoadMusicFile("Track9"));
				base.StartCoroutine(this.LoadMusicFile("Track10"));
			}
			base.StartCoroutine(this.MusicLoad2());
		}
		else
		{
			if (this.readInFiles)
			{
				base.StartCoroutine(this.LoadMusicFile(this.musicTracks[0]));
			}
			base.StartCoroutine(this.MusicLoad2());
		}
	}

	private IEnumerator MusicLoad2()
	{
		yield return new WaitForSeconds(0.1f);
		int curTrack = 0;
		if (this.gc.demoMode)
		{
			curTrack = this.gc.sessionDataBig.demoMusicTrack + 1;
		}
		else if (this.gc.levelType == "Tutorial")
		{
			curTrack = -10;
		}
		else if (this.gc.levelType == "HomeBase")
		{
			curTrack = -9;
		}
		else
		{
			curTrack = this.gc.sessionDataBig.curLevel;
		}
		if (!this.readInFiles)
		{
			if (this.gc.demoMode)
			{
				if (curTrack != 1)
				{
					if (curTrack != 2)
					{
						if (curTrack == 3)
						{
							this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_3"];
						}
					}
					else
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_3"];
					}
				}
				else
				{
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Track_Hype_v4"];
				}
			}
			else
			{
				switch (curTrack)
				{
				case 1:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_1"];
					break;
				case 2:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_2"];
					break;
				case 3:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_3"];
					break;
				case 4:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_1"];
					break;
				case 5:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_2"];
					break;
				case 6:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_3"];
					break;
				case 7:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level3_1"];
					break;
				case 8:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level3_2"];
					break;
				case 9:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level3_3"];
					break;
				default:
					if (curTrack != -10)
					{
						if (curTrack == -9)
						{
							this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Home_Base_v2"];
						}
					}
					else
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Intro_Loop"];
					}
					break;
				}
			}
		}
		else if (this.gc.sessionDataBig.musicTrackDic.Count > 0)
		{
			this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic[this.musicTracks[0]];
			this.musicTracks.RemoveAt(0);
			this.gc.sessionDataBig.musicTracks = this.musicTracks;
		}
		yield break;
	}

	public void MusicPlay()
	{
		if (this.gc.musicOn)
		{
			base.StartCoroutine(this.MusicPlay2());
		}
	}

	private IEnumerator MusicPlay2()
	{
		if (this.readInFiles)
		{
			yield return new WaitForSeconds(1f);
		}
		this.gc.musicPlayer.Play();
		this.SetMusicVol();
		if (this.gc.demoMode)
		{
			this.gc.sessionDataBig.demoMusicTrack++;
			if (this.gc.sessionDataBig.demoMusicTrack > 2)
			{
				this.gc.sessionDataBig.demoMusicTrack = 0;
			}
		}
		yield break;
	}

	public void MusicStop()
	{
		if (this.gc.musicOn)
		{
			this.gc.musicPlayer.Stop();
		}
	}

	public void MusicFade()
	{
		if (this.gc.musicOn)
		{
			base.StartCoroutine(this.MusicFade2());
		}
	}

	public IEnumerator MusicFade2()
	{
		do
		{
			float vol = 1f;
			if (this.gc.debugMode)
			{
				vol *= 0.8f;
			}
			else
			{
				vol *= this.gc.musicVolume / 100f;
			}
			this.gc.musicPlayer.volume -= vol * 0.07f;
			this.fadeOutMusic += 1f;
			if (this.fadeOutMusic >= 20f)
			{
				this.gc.musicPlayer.Stop();
			}
			yield return null;
		}
		while (this.fadeOutMusic < 20f);
		yield break;
	}

	public void MusicFadeIn()
	{
		if (this.gc.musicOn)
		{
			base.StartCoroutine(this.MusicFadeIn2());
		}
	}

	public IEnumerator MusicFadeIn2()
	{
		float myVol = this.gc.musicPlayer.volume;
		this.gc.musicPlayer.volume = 0f;
		if (this.gc.debugMode)
		{
			myVol = 0.8f;
		}
		do
		{
			float vol = 1f;
			if (this.gc.debugMode)
			{
				vol *= 0.8f;
			}
			else
			{
				vol *= this.gc.musicVolume / 100f;
			}
			this.gc.musicPlayer.volume += vol * 0.01f;
			yield return null;
		}
		while (this.gc.musicPlayer.volume < myVol);
		this.gc.musicPlayer.volume = myVol;
		yield break;
	}

	public void SetMusicVol()
	{
		float num = 1f;
		if (this.gc.debugMode)
		{
			num *= 0.7f;
		}
		else
		{
			num *= this.gc.musicVolume / 100f;
		}
		num = Mathf.Pow(num, 2f);
		this.gc.musicPlayer.volume = num;
	}

	public bool IsPlaying(PlayfieldObject playfieldObject, string clipName)
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName == clipName && this.gc.soundHelperList[i].playfieldObject == playfieldObject)
			{
				return true;
			}
		}
		return false;
	}

	public bool JustStartedPlaying(PlayfieldObject playfieldObject, string clipName)
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName == clipName && this.gc.soundHelperList[i].playfieldObject == playfieldObject && this.gc.soundHelperList[i].clipTicks == 0)
			{
				return true;
			}
		}
		return false;
	}

	public void AccountForFreezeFrames(int frames)
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].playOnEndTime > 0f)
			{
				this.gc.soundHelperList[i].playOnEndTime -= (float)(frames + 1) * Time.deltaTime;
			}
		}
	}

	public void StopOnClients(PlayfieldObject playfieldObject, string clipName)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMultPlayfield.CallRpcStopAudio(playfieldObject.objectNetID, this.FindClipNum(clipName));
			}
			else
			{
				this.gc.playerAgent.objectMultPlayfield.CallCmdStopAudio(playfieldObject.objectNetID, this.FindClipNum(clipName));
			}
		}
		this.Stop(playfieldObject, clipName);
	}

	public void Stop(PlayfieldObject playfieldObject, string clipName)
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName == clipName && this.gc.soundHelperList[i].playfieldObject == playfieldObject)
			{
				this.gc.soundHelperList[i].clipLength = -1f;
				this.soundsPlaying.Remove(clipName);
				this.soundsPlayingRecently.Remove(clipName);
				if (this.gc.soundHelperList[i].playOnStop != string.Empty && this.gc.soundHelperList[i].fadeOut < 0f)
				{
					this.Play(playfieldObject, this.gc.soundHelperList[i].playOnStop);
				}
				this.gc.soundHelperList[i].go.Recycle();
			}
		}
	}

	public void StopObjectSounds(PlayfieldObject playfieldObject)
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].playfieldObject == playfieldObject)
			{
				this.gc.soundHelperList[i].clipLength = -1f;
				this.soundsPlaying.Remove(this.gc.soundHelperList[i].clipName);
				this.soundsPlayingRecently.Remove(this.gc.soundHelperList[i].clipName);
				if (this.gc.soundHelperList[i].playOnStop != string.Empty && this.gc.soundHelperList[i].fadeOut < 0f)
				{
					this.Play(playfieldObject, this.gc.soundHelperList[i].playOnStop);
				}
				this.gc.soundHelperList[i].go.Recycle();
			}
		}
	}

	public void FadeOnClients(PlayfieldObject playfieldObject, string clipName)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMultPlayfield.CallRpcFadeAudio(playfieldObject.objectNetID, this.FindClipNum(clipName));
			}
			else
			{
				this.gc.playerAgent.objectMultPlayfield.CallCmdFadeAudio(playfieldObject.objectNetID, this.FindClipNum(clipName));
			}
		}
		this.Fade(playfieldObject, clipName);
	}

	public void Fade(PlayfieldObject playfieldObject, string clipName)
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName == clipName && this.gc.soundHelperList[i].playfieldObject == playfieldObject)
			{
				if (this.gc.soundHelperList[i].playOnStop != string.Empty)
				{
					this.gc.soundHelperList[i].clipLength = -1f;
					this.soundsPlaying.Remove(clipName);
					this.soundsPlayingRecently.Remove(clipName);
					this.Play(playfieldObject, this.gc.soundHelperList[i].playOnStop);
					this.gc.soundHelperList[i].go.Recycle();
				}
				else if (this.gc.soundHelperList[i].fadeOut == -1f)
				{
					this.gc.soundHelperList[i].fadeOut = 0f;
				}
			}
		}
	}

	public void StopAllSounds()
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName != "LevelUp" && this.gc.soundHelperList[i].clipName != "QuestFail" && this.gc.soundHelperList[i].clipName != "QuestComplete" && this.gc.soundHelperList[i].clipName != "BigUnlock")
			{
				this.gc.soundHelperList[i].clipLength = -1f;
				this.soundsPlaying.Remove(this.gc.soundHelperList[i].clipName);
				this.soundsPlayingRecently.Remove(this.gc.soundHelperList[i].clipName);
				this.gc.soundHelperList[i].go.Recycle();
			}
		}
	}

	public void StopSoundsOnDeath(PlayfieldObject myObject)
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].playfieldObject == myObject && this.gc.soundHelperList[i].stopOnDeath)
			{
				this.gc.soundHelperList[i].clipLength = -1f;
				this.soundsPlaying.Remove(this.gc.soundHelperList[i].clipName);
				this.soundsPlayingRecently.Remove(this.gc.soundHelperList[i].clipName);
				this.gc.soundHelperList[i].go.Recycle();
			}
		}
	}

	public void PauseAllSounds()
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName != "LevelUp" && this.gc.soundHelperList[i].clipName != "QuestFail" && this.gc.soundHelperList[i].clipName != "QuestComplete" && this.gc.soundHelperList[i].clipName != "BigUnlock")
			{
				if (this.gc.soundHelperList[i].fadeOut >= 0f)
				{
					this.Stop(this.gc.soundHelperList[i].playfieldObject, this.gc.soundHelperList[i].clipName);
				}
				else
				{
					this.gc.soundHelperList[i].audioSource.Pause();
				}
			}
		}
	}

	public void UnPauseAllSounds()
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName != "LevelUp" && this.gc.soundHelperList[i].clipName != "QuestFail" && this.gc.soundHelperList[i].clipName != "QuestComplete" && this.gc.soundHelperList[i].clipName != "BigUnlock")
			{
				this.gc.soundHelperList[i].audioSource.UnPause();
			}
		}
	}

	public void Play(PlayfieldObject playfieldObject, string clipName)
	{
		NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
		if (this.gc.multiplayerMode && playfieldObject.playfieldObjectType == "Agent")
		{
			Agent agent = (Agent)playfieldObject;
			networkInstanceId = agent.objectMult.IsFromClient();
		}
		this.Play(playfieldObject, clipName, networkInstanceId, false);
	}

	public void Play(PlayfieldObject playfieldObject, string clipName, NetworkInstanceId cameFromClient)
	{
		this.Play(playfieldObject, clipName, cameFromClient, false);
	}

	public void PlayMust(PlayfieldObject playfieldObject, string clipName)
	{
		if (!this.gc.menuGUI.titleScreen)
		{
			this.playMust = true;
			this.Play(playfieldObject, clipName, NetworkInstanceId.Invalid, false);
			this.playMust = false;
		}
		else
		{
			this.Play(playfieldObject, clipName, NetworkInstanceId.Invalid, false);
		}
	}

	public void Play(PlayfieldObject playfieldObject, string clipName, NetworkInstanceId cameFromClient, bool dontPlayOnClients)
	{
		if (this.gc.SFXOn && (this.gc.loadCompleteReally || (this.gc.loadComplete && this.gc.menuGUI.onMenu) || this.gc.menuGUI.titleScreen || this.playMust) && !this.preventPlaying.Contains(clipName))
		{
			if (this.gc.sessionDataBig.mustSelectCharacter && !this.playMust)
			{
				return;
			}
			string text = clipName;
			float num = 1f;
			float num2 = 1f;
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			string text2 = string.Empty;
			string text3 = string.Empty;
			float num3 = 0f;
			int num4 = 25;
			bool flag7 = false;
			switch (clipName)
			{
			case "ArmedMine":
				if (!this.newCraig)
				{
					text = "FloorTrap";
				}
				flag7 = true;
				break;
			case "SecurityCamTurn":
				num4 = 16;
				num2 = 0.8f;
				flag6 = true;
				break;
			case "ClickButton":
				flag7 = true;
				break;
			case "ConveyorBelt":
				flag5 = true;
				num4 = 18;
				flag6 = true;
				break;
			case "DoorKnock":
				num3 = 0.35f;
				flag7 = true;
				break;
			case "FireConstant":
				flag5 = true;
				num4 = 18;
				flag6 = true;
				break;
			case "FireHydrantBreak":
				if (!this.newCraig)
				{
					text = "ObjectDestroy";
				}
				flag7 = true;
				break;
			case "FlamingBarrelCrackle":
				num2 = 0.8f;
				flag5 = true;
				num4 = 12;
				flag6 = true;
				break;
			case "SawBladeRun":
				num2 = 0.7f;
				flag5 = true;
				num4 = 12;
				flag6 = true;
				break;
			case "FloorTrap":
				flag7 = true;
				break;
			case "GasConstant":
				flag5 = true;
				num4 = 18;
				flag6 = true;
				break;
			case "GasSpawn":
				flag7 = true;
				break;
			case "HighVolume":
				flag7 = true;
				break;
			case "JumpIntoWater":
				text = this.gc.Choose<string>("JumpIntoWater", "JumpIntoWater2", new string[] { "JumpIntoWater3" });
				break;
			case "KillerPlantBite":
				if (!this.newCraig)
				{
					text = "UseFood";
				}
				break;
			case "KillerPlantSnap":
				text = this.gc.Choose<string>("KillerPlantSnap", "KillerPlantSnap2", new string[0]);
				break;
			case "MineCart":
				num2 = 0.8f;
				flag5 = true;
				num4 = 27;
				flag6 = true;
				break;
			case "PolluteWater":
				flag7 = true;
				break;
			case "PushTrap":
				num4 = 18;
				break;
			case "PushTrapHitWall":
				num4 = 18;
				break;
			case "PushTrapRetract":
				num4 = 18;
				break;
			case "RobotWalk":
				flag5 = true;
				num4 = 18;
				flag6 = true;
				break;
			case "SecurityCamSpot":
				flag7 = true;
				break;
			case "SecurityShutdown":
				flag3 = true;
				flag7 = true;
				break;
			case "TripLaser":
				flag3 = true;
				flag7 = true;
				break;
			case "TripLaser2":
				flag3 = true;
				flag7 = true;
				break;
			case "RapOnWindow":
				num3 = 0.35f;
				flag7 = true;
				break;
			case "Boombox":
				text = this.gc.Choose<string>("Boombox1", "Boombox2", new string[0]);
				flag5 = true;
				break;
			case "Spawn":
				text = "Teleport";
				if (playfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent = (Agent)playfieldObject;
					if (agent.isPlayer > 0 && agent.localPlayer)
					{
						flag2 = true;
					}
				}
				flag3 = true;
				break;
			case "SpawnOnClients":
				text = "Teleport";
				if (playfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent2 = (Agent)playfieldObject;
					if (agent2.isPlayer > 0 && agent2.localPlayer)
					{
						flag2 = true;
					}
				}
				flag7 = true;
				flag3 = true;
				break;
			case "GhostGibberFire":
				flag4 = true;
				flag6 = true;
				text2 = "GhostGibberLoop";
				break;
			case "GhostGibberLoop":
				flag6 = true;
				text3 = "GhostGibberEnd";
				flag5 = true;
				break;
			case "GhostGibberEnd":
				flag4 = true;
				flag6 = true;
				break;
			case "FireExtinguisherFire":
				flag4 = true;
				flag6 = true;
				text2 = "FireExtinguisherLoop";
				break;
			case "FireExtinguisherLoop":
				flag6 = true;
				text3 = "FireExtinguisherEnd";
				flag5 = true;
				break;
			case "FireExtinguisherEnd":
				flag4 = true;
				flag6 = true;
				break;
			case "FirePersist":
				flag4 = true;
				flag6 = true;
				num4 = 18;
				break;
			case "FireSpewerFire":
				num2 = 1.2f;
				flag5 = true;
				flag4 = true;
				flag6 = true;
				num4 = 18;
				break;
			case "FlamethrowerFire":
				flag4 = true;
				flag6 = true;
				text2 = "FlamethrowerLoop";
				break;
			case "FlamethrowerLoop":
				flag6 = true;
				text3 = "FlamethrowerEnd";
				flag5 = true;
				break;
			case "FlamethrowerEnd":
				flag4 = true;
				flag6 = true;
				break;
			case "FreezeRayFire":
				flag = true;
				break;
			case "LeafBlowerFire":
				flag4 = true;
				flag6 = true;
				text2 = "LeafBlowerLoop";
				break;
			case "LeafBlowerLoop":
				flag6 = true;
				text3 = "LeafBlowerEnd";
				flag5 = true;
				break;
			case "LeafBlowerEnd":
				flag4 = true;
				flag6 = true;
				break;
			case "MachineGun1":
				num = global::UnityEngine.Random.Range(0.85f, 1f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				flag = true;
				break;
			case "MachineGunFire":
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				num2 = global::UnityEngine.Random.Range(0.9f, 1f);
				flag = true;
				break;
			case "Pistol1":
				num = global::UnityEngine.Random.Range(0.85f, 1f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				flag = true;
				break;
			case "PistolFire":
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				num2 = global::UnityEngine.Random.Range(0.9f, 1f);
				flag = true;
				break;
			case "PourOil":
				text = this.gc.Choose<string>("PourOil", "PourOil2", new string[] { "PourOil3", "PourOil4", "PourOil5" });
				flag = true;
				flag7 = true;
				break;
			case "RocketLauncher1":
				flag = true;
				break;
			case "RocketLauncherFire":
				flag = true;
				break;
			case "Shotgun1":
				flag = true;
				break;
			case "ShotgunFire":
				flag = true;
				break;
			case "ShrinkRayFire":
				flag = true;
				break;
			case "SilencedGun":
				text = this.gc.Choose<string>("SilencedGun", "SilencedGun2", new string[] { "SilencedGun3" });
				flag = true;
				break;
			case "SpitFireball":
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				num2 = global::UnityEngine.Random.Range(0.9f, 1f);
				flag = true;
				break;
			case "TaserFire":
				if (!this.newCraig)
				{
					text = "TranquilizerFire";
				}
				break;
			case "WaterFire":
				flag5 = true;
				flag4 = true;
				flag6 = true;
				num4 = 18;
				break;
			case "WaterBlastFire":
				flag4 = true;
				flag6 = true;
				text2 = "WaterBlastLoop";
				break;
			case "WaterBlastLoop":
				flag6 = true;
				text3 = "WaterBlastEnd";
				flag5 = true;
				break;
			case "WaterBlastEnd":
				flag4 = true;
				flag6 = true;
				break;
			case "ZombieSpitFire":
				flag = true;
				break;
			case "ChainsawSwing":
				text = "ChainsawSwing2";
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "SwingWeaponFist":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "SwingWeaponLarge":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "SwingWeaponSmall":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "ThrowItem":
				flag = true;
				break;
			case "Whoosh1":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "Whoosh2":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "AgentGib":
				flag = true;
				break;
			case "Explode":
				text = "Explosion";
				break;
			case "ExplodeBig":
				text = "Explosion";
				num4 = 35;
				break;
			case "ExplodeHuge":
				text = "Explosion";
				num4 = 60;
				break;
			case "ExplodeRidiculous":
				text = "Explosion";
				num4 = 100;
				break;
			case "ExplodeBreakWall":
				text = "WallDestroy";
				break;
			case "ExplodeBreakWallBig":
				text = "WallDestroy";
				num4 = 35;
				break;
			case "ExplodeBreakWallHuge":
				text = "WallDestroy";
				num4 = 60;
				break;
			case "ExplodeBreakWallRidiculous":
				text = "WallDestroy";
				num4 = 100;
				break;
			case "ExplodeHitSteel":
				text = "RocketLauncherHitIndestructible";
				break;
			case "ExplodeHitSteelBig":
				text = "RocketLauncherHitIndestructible";
				num4 = 35;
				break;
			case "ExplodeHitSteelHuge":
				text = "RocketLauncherHitIndestructible";
				num4 = 60;
				break;
			case "ExplodeHitSteelRidiculous":
				text = "RocketLauncherHitIndestructible";
				num4 = 100;
				break;
			case "ExplodeDizzy":
				if (!this.newCraig)
				{
					text = "ExplosionEMP";
				}
				break;
			case "ExplodeEMP":
				text = "ExplosionEMP";
				break;
			case "ExplodeGiant":
				flag3 = true;
				break;
			case "ExplodeWater":
				if (!this.newCraig)
				{
					text = "AgentGib";
				}
				break;
			case "ExplodeSlime":
				if (!this.newCraig)
				{
					text = "AgentGib";
				}
				break;
			case "IceBreak":
				flag = true;
				break;
			case "AmmoOut":
				text = this.gc.Choose<string>("AmmoOut1", "AmmoOut2", new string[0]);
				flag7 = true;
				break;
			case "ItemFallInHole":
				text = this.gc.Choose<string>("ItemFallInHole", "ItemFallInHole2", new string[0]);
				break;
			case "Hack":
				flag7 = true;
				break;
			case "Hack2":
				flag7 = true;
				break;
			case "Hypnotize":
				flag7 = true;
				break;
			case "WerewolfTransform":
				if (!this.newCraig)
				{
					text = "Possess";
				}
				break;
			case "WerewolfTransformBack":
				if (!this.newCraig)
				{
					text = "Depossess";
				}
				break;
			case "ChargePrepare":
				flag5 = true;
				break;
			case "BulletHitAgent":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "BulletHitIndestructibleObject":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "BulletHitObject":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "BulletHitWall":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "BushDestroy":
				num3 = 0.1f;
				break;
			case "ElectroZap":
				text = this.gc.Choose<string>("ElectroZap", "ElectroZap2", new string[0]);
				if (!this.newCraig)
				{
					text = "MeleeHitAgentLarge";
				}
				break;
			case "FireballHitAgent":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "FireHit":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "FireHitShort":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "ItemHitItem":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "LungePrepare":
				flag7 = true;
				break;
			case "ZombieSpitCharge":
				flag7 = true;
				break;
			case "LungeSwing":
				text = this.gc.Choose<string>("LungeSwing", "LungeSwing2", new string[0]);
				flag7 = true;
				this.Stop(playfieldObject, "LungePrepare");
				break;
			case "WerewolfSlash":
				text = this.gc.Choose<string>("WerewolfSlash1", "WerewolfSlash2", new string[0]);
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitAgentSmall":
				text = this.gc.Choose<string>("MeleeHitAgentSmall", "MeleeHitAgentSmall2", new string[] { "MeleeHitAgentSmall3" });
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitAgentCutSmall":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitAgentCutSmallClients":
				text = "MeleeHitAgentCutSmall";
				flag7 = true;
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "SawBladeHit":
				text = this.gc.Choose<string>("SawBladeHit", "SawBladeHit2", new string[0]);
				if (!this.newCraig)
				{
					text = "MeleeHitAgentCutSmall";
				}
				flag7 = true;
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitAgentCutLarge":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitMelee":
				text = this.gc.Choose<string>("MeleeHitMelee", "MeleeHitMelee2", new string[] { "MeleeHitMelee3", "MeleeHitMelee4", "MeleeHitMelee5" });
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitMeleeBlade":
				text = this.gc.Choose<string>("MeleeHitMeleeBlade", "MeleeHitMeleeBlade2", new string[] { "MeleeHitMeleeBlade3", "MeleeHitMeleeBlade4" });
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "LampDestroy":
				num3 = 0.1f;
				break;
			case "ObjectDestroy":
				num3 = 0.1f;
				break;
			case "TreeDestroy":
				num3 = 0.1f;
				break;
			case "ObjectHit":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "Punch":
				text = this.gc.Choose<string>("Punch1", "Punch2", new string[] { "Punch3" });
				break;
			case "Splat1":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "TranquilizerHitAgent":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "TaserHitAgent":
				if (!this.newCraig)
				{
					clipName = "TranquilizerHitAgent";
				}
				break;
			case "WallDestroy":
				num3 = 0.1f;
				break;
			case "WaterHit":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "WindowDamage":
				flag7 = true;
				break;
			case "Bite":
				text = "UseFood";
				break;
			case "BiteCannibal":
			{
				text = this.gc.Choose<string>("BiteCannibal", "BiteCannibal2", new string[] { "BiteCannibal3" });
				if (!this.newCraig)
				{
					text = "UseFood";
				}
				flag7 = true;
				Agent agent3 = (Agent)playfieldObject;
				agent3.cannibalizedAmount++;
				break;
			}
			case "BloodSuck":
			{
				flag7 = true;
				Agent agent4 = (Agent)playfieldObject;
				agent4.bloodTaken += 4;
				break;
			}
			case "BeginCombine":
				flag = true;
				flag3 = true;
				break;
			case "CombineItem":
				flag = true;
				flag3 = true;
				break;
			case "DropItem":
				flag7 = true;
				flag = true;
				flag3 = true;
				break;
			case "EquipArmor":
				flag = true;
				flag3 = true;
				break;
			case "EquipWeapon":
				flag = true;
				flag3 = true;
				break;
			case "GoInvisible":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "Heal":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "LoseStatusEffect":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "Recharge":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "SelectItem":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag = true;
				flag3 = true;
				break;
			case "UseItemTeleporter":
				text = this.gc.Choose<string>("UseItemTeleporter", "UseItemTeleporter2", new string[] { "UseItemTeleporter3" });
				flag = true;
				flag3 = true;
				break;
			case "UseBlindenizer":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseCigarettes":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseCocaine":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseCologne":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseDrink":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseEarwarpWhistle":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseFood":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseSyringe":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "UseCigaretteLighter":
				flag7 = true;
				break;
			case "WithdrawalStart":
				flag = true;
				flag3 = true;
				break;
			case "WithdrawalDamage":
				num2 = 0.6f;
				flag = true;
				flag3 = true;
				break;
			case "Poisoned":
				flag = true;
				flag3 = true;
				break;
			case "PoisonDamage":
				num2 = 0.6f;
				flag = true;
				flag3 = true;
				break;
			case "BuyItem":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "BuyUnlock":
				flag = true;
				flag3 = true;
				break;
			case "Operating":
				flag3 = true;
				flag7 = true;
				break;
			case "OperatingArrest":
				flag3 = true;
				flag7 = true;
				break;
			case "OperatingElectronicsSuccess":
				flag3 = true;
				flag7 = true;
				break;
			case "SellItem":
				text = "BuyItem";
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "Win":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "Fail":
				flag = true;
				flag3 = true;
				flag7 = true;
				break;
			case "ChatAnnouncement":
				text = "DialogueTextCrawl1";
				flag = true;
				flag2 = true;
				break;
			case "ChatMessage":
				text = "DialogueTextCrawl1";
				flag = true;
				flag2 = true;
				break;
			case "ChatCommand":
				text = "DialogueTextCrawl1";
				flag = true;
				flag2 = true;
				break;
			case "CantDo":
				flag = true;
				flag2 = true;
				break;
			case "CloseMenu":
				flag = true;
				flag2 = true;
				break;
			case "Countdown":
				num2 = 0.7f;
				flag2 = true;
				flag = true;
				break;
			case "CountdownEnd":
				num2 = 0.7f;
				flag2 = true;
				flag = true;
				break;
			case "DialogueTextCrawl":
				text = "DialogueTextCrawl6";
				num2 = 0.5f;
				flag2 = true;
				break;
			case "HideInterface":
				flag = true;
				flag2 = true;
				break;
			case "LevelUp":
				flag3 = true;
				flag7 = true;
				break;
			case "LevelWarning":
				flag2 = true;
				break;
			case "AddTrait":
				flag2 = true;
				break;
			case "ChooseDisaster":
				flag2 = true;
				break;
			case "ChooseReward":
				flag2 = true;
				break;
			case "MenuChangeOption":
				text = "MenuMove";
				flag = true;
				flag2 = true;
				break;
			case "MenuMove":
				flag = true;
				flag2 = true;
				break;
			case "PickUp":
				text = this.gc.Choose<string>("PickUp1", "PickUp2", new string[] { "PickUp3" });
				flag = true;
				flag2 = true;
				break;
			case "ShowInterface":
				flag = true;
				flag2 = true;
				break;
			case "OpenMenu":
				flag = true;
				flag2 = true;
				break;
			case "SelectCharacter":
				flag2 = true;
				break;
			case "SelectCharacter2":
				flag2 = true;
				break;
			case "SelectCharacter3":
				flag2 = true;
				break;
			case "SelectCharacter4":
				flag2 = true;
				break;
			case "SplitScreenSwitch":
				flag = true;
				flag2 = true;
				break;
			case "SwitchCharacter":
				text = "MenuMove";
				flag = true;
				flag2 = true;
				break;
			case "QuestComplete":
				flag = true;
				flag2 = true;
				flag7 = true;
				break;
			case "QuestAccept":
				flag = true;
				flag2 = true;
				flag7 = true;
				break;
			case "QuestFail":
				flag = true;
				flag2 = true;
				flag4 = true;
				flag7 = true;
				break;
			case "BigUnlock":
				flag = true;
				flag2 = true;
				break;
			case "AgentArrest":
				flag3 = true;
				flag7 = true;
				break;
			case "AgentEnslave":
				if (!this.newCraig)
				{
					text = "AgentArrest";
				}
				flag3 = true;
				flag7 = true;
				break;
			case "AgentDie":
				text = this.gc.Choose<string>("AgentDie", "AgentDie1", new string[] { "AgentDie2", "AgentDie3" });
				break;
			case "PlayerDeath":
				flag3 = true;
				break;
			case "AgentAlert":
				flag3 = true;
				flag6 = true;
				break;
			case "AgentAnnoyed":
				flag3 = true;
				flag6 = true;
				flag7 = true;
				break;
			case "AgentFlee":
				flag3 = true;
				flag6 = true;
				break;
			case "AgentGiant":
				text = this.gc.Choose<string>("AgentGiant1", "AgentGiant2", new string[] { "AgentGiant3" });
				flag3 = true;
				break;
			case "AgentInvestigate":
				text = this.gc.Choose<string>("AgentInvestigate", "AgentInvestigate2", new string[] { "AgentInvestigate3" });
				flag3 = true;
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag6 = true;
				break;
			case "AgentJoin":
				text = this.gc.Choose<string>("AgentJoin", "AgentJoin2", new string[] { "AgentJoin3" });
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag3 = true;
				flag6 = true;
				break;
			case "AgentJoke":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag3 = true;
				flag6 = true;
				flag7 = true;
				break;
			case "AgentKnockOut":
				text = this.gc.Choose<string>("AgentKnockOut", "AgentKnockOut2", new string[] { "AgentKnockOut3" });
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag3 = true;
				break;
			case "AgentLaugh":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag3 = true;
				flag6 = true;
				break;
			case "AgentOK":
				text = this.gc.Choose<string>("AgentOK", "AgentOK2", new string[0]);
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag3 = true;
				flag6 = true;
				flag7 = true;
				break;
			case "AgentRevive":
				flag3 = true;
				break;
			case "AgentReviveZombie":
				flag3 = true;
				break;
			case "AgentRuckus":
				text = this.gc.Choose<string>("AgentRuckus", "AgentRuckus2", new string[] { "AgentRuckus3" });
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag3 = true;
				flag6 = true;
				break;
			case "AgentShrink":
				flag3 = true;
				break;
			case "AgentTalk":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				text = this.gc.Choose<string>("AgentTalk", "AgentTalk2", new string[] { "AgentTalk3", "AgentTalk4", "AgentTalk5" });
				flag3 = true;
				flag4 = true;
				flag6 = true;
				break;
			case "ChloroformAgent":
				text = this.gc.Choose<string>("ChloroformAgent", "ChloroformAgent2", new string[0]);
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag3 = true;
				flag7 = true;
				break;
			case "Dizzy":
				flag3 = true;
				break;
			case "Intro_Whoosh":
				flag3 = true;
				break;
			case "Intro_Hit":
				flag3 = true;
				break;
			}
			if (this.gc.debugMode)
			{
				num2 *= 0.8f;
			}
			else
			{
				num2 *= this.gc.SFXVolume / 100f;
			}
			num2 = Mathf.Pow(num2, 2f);
			if (this.gc.multiplayerMode && flag7 && !dontPlayOnClients)
			{
				if (playfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent5 = (Agent)playfieldObject;
					if (!this.gc.serverPlayer)
					{
						if (agent5.localPlayer && cameFromClient == agent5.objectNetID)
						{
							agent5.objectMultPlayfield.CallCmdPlayAudioPlayer(this.FindClipNum(text), cameFromClient);
						}
					}
					else if (this.gc.serverPlayer)
					{
						if (agent5.localPlayer)
						{
							agent5.objectMultPlayfield.CallRpcPlayAudioPlayer(this.FindClipNum(text), cameFromClient);
						}
						else
						{
							agent5.objectMultPlayfield.CallRpcPlayAudioPlayer(this.FindClipNum(text), cameFromClient);
						}
					}
				}
				else if (this.gc.serverPlayer)
				{
					this.gc.playerAgent.objectMultPlayfield.CallRpcPlayAudioObject(playfieldObject.objectNetID, this.FindClipNum(text), cameFromClient);
				}
			}
			bool flag8 = false;
			if (num4 != 25 && playfieldObject != null)
			{
				flag8 = true;
			}
			if ((!this.soundList.Contains(text) && this.audioClipList.Contains(text)) || flag8)
			{
				bool flag9 = true;
				if (flag4 && this.soundsPlaying.Contains(text))
				{
					for (int i = 0; i < this.gc.soundHelperList.Count; i++)
					{
						if (this.gc.soundHelperList[i].playfieldObject == playfieldObject && this.gc.soundHelperList[i].clipName == clipName && this.gc.soundHelperList[i].fadeOut == -1f)
						{
							flag9 = false;
						}
					}
				}
				if (num3 > 0f)
				{
					for (int j = 0; j < this.gc.soundHelperList.Count; j++)
					{
						if (this.gc.soundHelperList[j].playfieldObject == playfieldObject && this.gc.soundHelperList[j].clipName == clipName && this.gc.soundHelperList[j].fadeOut == -1f && this.gc.soundHelperList[j].delayBeforeOthersCanPlay > 0f)
						{
							flag9 = false;
						}
					}
				}
				if (!flag2 && this.stopThreeDSounds)
				{
					flag9 = false;
				}
				if (playfieldObject == null)
				{
					flag9 = false;
				}
				if (flag9)
				{
					this.soundList.Add(text);
					this.soundsPlaying.Add(text);
					this.soundsPlayingRecently.Add(text);
					base.StartCoroutine(this.PlayClipAt(this.audioClipDic[text], clipName, playfieldObject.tr.position, num, num2, flag, flag2, flag3, num3, flag5, flag6, text2, text3, num4, playfieldObject));
				}
			}
		}
	}

	public int FindClipNum(string clipName)
	{
		for (int i = 0; i < this.audioClipList.Count; i++)
		{
			if (clipName == this.audioClipList[i])
			{
				return i;
			}
		}
		return 0;
	}

	public string FindClipName(int clipNum)
	{
		return this.audioClipList[clipNum];
	}

	private IEnumerator LoadMusicFile(string clipName)
	{
		WWW www = new WWW(string.Concat(new string[]
		{
			"file://",
			Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/")),
			"/",
			clipName,
			".wav"
		}));
		yield return www;
		if (www.error == null)
		{
			AudioClip audioClip = www.GetAudioClip(false, true, AudioType.WAV);
			this.gc.sessionDataBig.musicTrackDic.Add(clipName, audioClip);
			if (!this.musicTracks.Contains(clipName))
			{
				this.musicTracks.Add(clipName);
			}
		}
		yield break;
	}

	private IEnumerator LoadFile(string clipName)
	{
		WWW www = new WWW(string.Concat(new string[]
		{
			"file://",
			Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/")),
			"/",
			clipName,
			".wav"
		}));
		yield return www;
		if (www.error == null)
		{
			AudioClip audioClip = www.GetAudioClip(true, false, AudioType.WAV);
			this.audioClipDic.Add(clipName, audioClip);
			this.audioClipList.Add(clipName);
		}
		yield break;
	}

	private IEnumerator PlayFile(string clipName, Vector3 pos, float pitch, float vol, bool cancelSameSound, bool twoDSound, bool noSlowdown, float delayBeforeOthersCanPlay, bool looping, bool stopOnDeath, string playOnEnd, string playOnStop, int maxDistance, PlayfieldObject playfieldObject)
	{
		WWW www = new WWW(string.Concat(new string[]
		{
			"file://",
			Application.dataPath.Substring(0, Application.dataPath.LastIndexOf("/")),
			"/",
			clipName,
			".wav"
		}));
		yield return www;
		if (www.error == null)
		{
			SoundHelper soundHelper = this.soundHelperPrefab.Spawn(pos);
			AudioClip myAudioClip = www.GetAudioClip(true, false, AudioType.WAV);
			soundHelper.audioSource.outputAudioMixerGroup = this.threeDSounds;
			soundHelper.audioSource.clip = myAudioClip;
			soundHelper.audioSource.Play();
			yield return new WaitForSeconds(myAudioClip.length);
			soundHelper.go.Recycle();
		}
		yield break;
	}

	private IEnumerator PlayClipAt(AudioClip clip, string clipName, Vector3 pos, float pitch, float vol, bool cancelSameSound, bool twoDSound, bool noSlowdown, float delayBeforeOthersCanPlay, bool looping, bool stopOnDeath, string playOnEnd, string playOnStop, int maxDistance, PlayfieldObject playfieldObject)
	{
		if (this.gc.splitScreen)
		{
			float num = Vector3.Distance(this.gc.playerAgent.tr.position, pos);
			float num2 = Vector3.Distance(this.gc.playerAgent2.tr.position, pos);
			if (num2 < num)
			{
				float num3 = pos.x - this.gc.playerAgent2.tr.position.x;
				float num4 = pos.y - this.gc.playerAgent2.tr.position.y;
				pos = new Vector3(this.gc.playerAgent.tr.position.x + num3, this.gc.playerAgent.tr.position.y + num4, 0f);
			}
		}
		SoundHelper soundHelper = this.soundHelperPrefab.Spawn(pos);
		soundHelper.audioSource.clip = clip;
		soundHelper.originalPitch = pitch;
		soundHelper.twoDSound = twoDSound;
		soundHelper.noSlowdown = noSlowdown;
		soundHelper.clipName = clipName;
		soundHelper.playfieldObject = playfieldObject;
		soundHelper.looping = looping;
		soundHelper.stopOnDeath = stopOnDeath;
		soundHelper.playOnEnd = playOnEnd;
		soundHelper.playOnStop = playOnStop;
		soundHelper.delayBeforeOthersCanPlay = delayBeforeOthersCanPlay;
		soundHelper.audioSource.maxDistance = (float)maxDistance;
		if (clip != null)
		{
			soundHelper.clipLength = clip.length;
		}
		if (twoDSound)
		{
			soundHelper.audioSource.outputAudioMixerGroup = this.twoDSounds;
		}
		else
		{
			soundHelper.audioSource.outputAudioMixerGroup = this.threeDSounds;
		}
		if (!twoDSound && !noSlowdown && Time.timeScale > 0f && Time.timeScale <= 1f)
		{
			pitch *= Time.timeScale;
		}
		soundHelper.audioSource.pitch = pitch;
		soundHelper.audioSource.volume = vol;
		soundHelper.originalVol = vol;
		soundHelper.tr.parent = this.soundHelpersNestTransform;
		if (twoDSound)
		{
			soundHelper.audioSource.spatialBlend = 0f;
		}
		else
		{
			soundHelper.audioSource.spatialBlend = 1f;
		}
		soundHelper.audioSource.Play();
		if (playOnEnd != string.Empty)
		{
			soundHelper.playOnEndTime = soundHelper.clipLength - Time.deltaTime;
		}
		if (looping)
		{
			soundHelper.audioSource.loop = true;
		}
		else
		{
			soundHelper.audioSource.loop = false;
		}
		if (Time.timeScale == 0f)
		{
			while (soundHelper.audioSource.isPlaying)
			{
				yield return null;
			}
			soundHelper.gameObject.Recycle();
		}
		yield return null;
		yield break;
	}

	private void LateUpdate()
	{
		this.soundList.Clear();
		this.preventPlaying.Clear();
	}
}
