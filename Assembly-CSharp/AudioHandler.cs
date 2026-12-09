using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Networking;

public class AudioHandler : MonoBehaviour
{
	public static AudioHandler audioHandler;

	public GameController gc;

	public bool loadedDics;

	public SoundHelper soundHelperPrefab;

	public Transform soundHelpersNestTransform;

	public Dictionary<string, AudioClip> audioClipDic = new Dictionary<string, AudioClip>();

	public List<AudioClip> audioClipRealList = new List<AudioClip>();

	public List<AudioClip> musicTrackRealList = new List<AudioClip>();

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

	public float fadeOutMusic;

	public float fadeInMusic;

	public bool readInFiles;

	public bool newCraig;

	public Coroutine musicFadeCoroutine;

	public Coroutine musicFadeInCoroutine;

	private bool playMust;

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		if (AudioHandler.audioHandler != this && AudioHandler.audioHandler != null)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			AudioHandler.audioHandler = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		}
		if (this.gc != null)
		{
			this.soundHelpersNestTransform = this.gc.soundHelpersNest.transform;
		}
	}

	public void SetupDics()
	{
		if (this.loadedDics)
		{
			return;
		}
		this.loadedDics = true;
		if (!this.readInFiles)
		{
			this.audioClipDic.Add("AddTrait", this.audioClipRealList[0]);
			this.audioClipDic.Add("AgentAlert", this.audioClipRealList[1]);
			this.audioClipDic.Add("AgentAnnoyed", this.audioClipRealList[2]);
			this.audioClipDic.Add("AgentArrest", this.audioClipRealList[3]);
			this.audioClipDic.Add("AgentDie", this.audioClipRealList[4]);
			this.audioClipDic.Add("AgentDie1", this.audioClipRealList[5]);
			this.audioClipDic.Add("AgentDie2", this.audioClipRealList[6]);
			this.audioClipDic.Add("AgentDie3", this.audioClipRealList[7]);
			this.audioClipDic.Add("AgentEnslave", this.audioClipRealList[8]);
			this.audioClipDic.Add("AgentFlee", this.audioClipRealList[9]);
			this.audioClipDic.Add("AgentGiant1", this.audioClipRealList[10]);
			this.audioClipDic.Add("AgentGiant2", this.audioClipRealList[11]);
			this.audioClipDic.Add("AgentGiant3", this.audioClipRealList[12]);
			this.audioClipDic.Add("AgentGib", this.audioClipRealList[13]);
			this.audioClipDic.Add("AgentInvestigate", this.audioClipRealList[14]);
			this.audioClipDic.Add("AgentInvestigate2", this.audioClipRealList[15]);
			this.audioClipDic.Add("AgentInvestigate3", this.audioClipRealList[16]);
			this.audioClipDic.Add("AgentJoin", this.audioClipRealList[17]);
			this.audioClipDic.Add("AgentJoin2", this.audioClipRealList[18]);
			this.audioClipDic.Add("AgentJoin3", this.audioClipRealList[19]);
			this.audioClipDic.Add("AgentJoke", this.audioClipRealList[20]);
			this.audioClipDic.Add("AgentKnockOut", this.audioClipRealList[21]);
			this.audioClipDic.Add("AgentKnockOut2", this.audioClipRealList[22]);
			this.audioClipDic.Add("AgentKnockOut3", this.audioClipRealList[23]);
			this.audioClipDic.Add("AgentLaugh", this.audioClipRealList[24]);
			this.audioClipDic.Add("AgentOK", this.audioClipRealList[25]);
			this.audioClipDic.Add("AgentOK2", this.audioClipRealList[26]);
			this.audioClipDic.Add("AgentRevive", this.audioClipRealList[27]);
			this.audioClipDic.Add("AgentReviveZombie", this.audioClipRealList[28]);
			this.audioClipDic.Add("AgentRuckus", this.audioClipRealList[29]);
			this.audioClipDic.Add("AgentRuckus2", this.audioClipRealList[30]);
			this.audioClipDic.Add("AgentRuckus3", this.audioClipRealList[31]);
			this.audioClipDic.Add("AgentShrink", this.audioClipRealList[32]);
			this.audioClipDic.Add("AgentTalk", this.audioClipRealList[33]);
			this.audioClipDic.Add("AgentTalk2", this.audioClipRealList[34]);
			this.audioClipDic.Add("AgentTalk3", this.audioClipRealList[35]);
			this.audioClipDic.Add("AgentTalk4", this.audioClipRealList[36]);
			this.audioClipDic.Add("AgentTalk5", this.audioClipRealList[37]);
			this.audioClipDic.Add("AmmoOut1", this.audioClipRealList[38]);
			this.audioClipDic.Add("AmmoOut2", this.audioClipRealList[39]);
			this.audioClipDic.Add("ArmedMine", this.audioClipRealList[40]);
			this.audioClipDic.Add("ArmorBreak", this.audioClipRealList[41]);
			this.audioClipDic.Add("BearTrapSnap", this.audioClipRealList[42]);
			this.audioClipDic.Add("BeginCombine", this.audioClipRealList[43]);
			this.audioClipDic.Add("BigUnlock", this.audioClipRealList[44]);
			this.audioClipDic.Add("BiteCannibal", this.audioClipRealList[45]);
			this.audioClipDic.Add("BiteCannibal2", this.audioClipRealList[46]);
			this.audioClipDic.Add("BiteCannibal3", this.audioClipRealList[47]);
			this.audioClipDic.Add("BloodSuck", this.audioClipRealList[48]);
			this.audioClipDic.Add("Boombox1", this.audioClipRealList[49]);
			this.audioClipDic.Add("Boombox2", this.audioClipRealList[50]);
			this.audioClipDic.Add("BulletHitAgent", this.audioClipRealList[51]);
			this.audioClipDic.Add("BulletHitIndestructibleObject", this.audioClipRealList[52]);
			this.audioClipDic.Add("BulletHitObject", this.audioClipRealList[53]);
			this.audioClipDic.Add("BulletHitWall", this.audioClipRealList[54]);
			this.audioClipDic.Add("BushDestroy", this.audioClipRealList[55]);
			this.audioClipDic.Add("BuyItem", this.audioClipRealList[56]);
			this.audioClipDic.Add("BuyUnlock", this.audioClipRealList[57]);
			this.audioClipDic.Add("CannibalFinish", this.audioClipRealList[58]);
			this.audioClipDic.Add("CantDo", this.audioClipRealList[59]);
			this.audioClipDic.Add("ChainsawSwing", this.audioClipRealList[60]);
			this.audioClipDic.Add("ChainsawSwing2", this.audioClipRealList[61]);
			this.audioClipDic.Add("ChargeIntoSolidWall", this.audioClipRealList[62]);
			this.audioClipDic.Add("ChargeLand", this.audioClipRealList[63]);
			this.audioClipDic.Add("ChargeLaunch", this.audioClipRealList[64]);
			this.audioClipDic.Add("ChargePrepare", this.audioClipRealList[65]);
			this.audioClipDic.Add("ChestOpen", this.audioClipRealList[66]);
			this.audioClipDic.Add("ChloroformAgent", this.audioClipRealList[67]);
			this.audioClipDic.Add("ChloroformAgent2", this.audioClipRealList[68]);
			this.audioClipDic.Add("ChooseDisaster", this.audioClipRealList[69]);
			this.audioClipDic.Add("ChooseReward", this.audioClipRealList[70]);
			this.audioClipDic.Add("ClickButton", this.audioClipRealList[71]);
			this.audioClipDic.Add("CloseMenu", this.audioClipRealList[72]);
			this.audioClipDic.Add("CombineItem", this.audioClipRealList[73]);
			this.audioClipDic.Add("ConveyorBelt", this.audioClipRealList[74]);
			this.audioClipDic.Add("Countdown", this.audioClipRealList[75]);
			this.audioClipDic.Add("CountdownEnd", this.audioClipRealList[76]);
			this.audioClipDic.Add("Depossess", this.audioClipRealList[77]);
			this.audioClipDic.Add("DialogueTextCrawl1", this.audioClipRealList[78]);
			this.audioClipDic.Add("DialogueTextCrawl2", this.audioClipRealList[79]);
			this.audioClipDic.Add("DialogueTextCrawl3", this.audioClipRealList[80]);
			this.audioClipDic.Add("DialogueTextCrawl4", this.audioClipRealList[81]);
			this.audioClipDic.Add("DialogueTextCrawl5", this.audioClipRealList[82]);
			this.audioClipDic.Add("DialogueTextCrawl6", this.audioClipRealList[83]);
			this.audioClipDic.Add("DialogueTextCrawl7", this.audioClipRealList[84]);
			this.audioClipDic.Add("DialogueTextCrawl8", this.audioClipRealList[85]);
			this.audioClipDic.Add("Dizzy", this.audioClipRealList[86]);
			this.audioClipDic.Add("DoorClose", this.audioClipRealList[87]);
			this.audioClipDic.Add("DoorCloseAI", this.audioClipRealList[88]);
			this.audioClipDic.Add("DoorKnock", this.audioClipRealList[89]);
			this.audioClipDic.Add("DoorOpen", this.audioClipRealList[90]);
			this.audioClipDic.Add("DoorOpenAI", this.audioClipRealList[91]);
			this.audioClipDic.Add("DropItem", this.audioClipRealList[92]);
			this.audioClipDic.Add("ElectroZap", this.audioClipRealList[93]);
			this.audioClipDic.Add("ElectroZap2", this.audioClipRealList[94]);
			this.audioClipDic.Add("EquipArmor", this.audioClipRealList[95]);
			this.audioClipDic.Add("EquipWeapon", this.audioClipRealList[96]);
			this.audioClipDic.Add("ExplodeDizzy", this.audioClipRealList[97]);
			this.audioClipDic.Add("ExplodeGiant", this.audioClipRealList[98]);
			this.audioClipDic.Add("ExplodeSlime", this.audioClipRealList[99]);
			this.audioClipDic.Add("ExplodeWater", this.audioClipRealList[100]);
			this.audioClipDic.Add("Explosion", this.audioClipRealList[101]);
			this.audioClipDic.Add("ExplosionEMP", this.audioClipRealList[102]);
			this.audioClipDic.Add("Fail", this.audioClipRealList[103]);
			this.audioClipDic.Add("FallInHole", this.audioClipRealList[104]);
			this.audioClipDic.Add("FireballHitAgent", this.audioClipRealList[105]);
			this.audioClipDic.Add("FireConstant", this.audioClipRealList[106]);
			this.audioClipDic.Add("FireExtinguisherEnd", this.audioClipRealList[107]);
			this.audioClipDic.Add("FireExtinguisherFire", this.audioClipRealList[108]);
			this.audioClipDic.Add("FireExtinguisherLoop", this.audioClipRealList[109]);
			this.audioClipDic.Add("FireHit", this.audioClipRealList[110]);
			this.audioClipDic.Add("FireHitShort", this.audioClipRealList[111]);
			this.audioClipDic.Add("FireHydrantBreak", this.audioClipRealList[112]);
			this.audioClipDic.Add("FirePersist", this.audioClipRealList[113]);
			this.audioClipDic.Add("FireSpewerFire", this.audioClipRealList[114]);
			this.audioClipDic.Add("FlamethrowerEnd", this.audioClipRealList[115]);
			this.audioClipDic.Add("FlamethrowerFire", this.audioClipRealList[116]);
			this.audioClipDic.Add("FlamethrowerFire-Old", this.audioClipRealList[117]);
			this.audioClipDic.Add("FlamethrowerLoop", this.audioClipRealList[118]);
			this.audioClipDic.Add("FlamingBarrelCrackle", this.audioClipRealList[119]);
			this.audioClipDic.Add("FloorTrap", this.audioClipRealList[120]);
			this.audioClipDic.Add("Freeze", this.audioClipRealList[121]);
			this.audioClipDic.Add("FreezeRayFire", this.audioClipRealList[122]);
			this.audioClipDic.Add("FreezeRayFireOld", this.audioClipRealList[123]);
			this.audioClipDic.Add("GasConstant", this.audioClipRealList[124]);
			this.audioClipDic.Add("GasSpawn", this.audioClipRealList[125]);
			this.audioClipDic.Add("GhostGibberEnd", this.audioClipRealList[126]);
			this.audioClipDic.Add("GhostGibberFire", this.audioClipRealList[127]);
			this.audioClipDic.Add("GhostGibberLoop", this.audioClipRealList[128]);
			this.audioClipDic.Add("GoInvisible", this.audioClipRealList[129]);
			this.audioClipDic.Add("Hack", this.audioClipRealList[130]);
			this.audioClipDic.Add("Hack2", this.audioClipRealList[131]);
			this.audioClipDic.Add("Heal", this.audioClipRealList[132]);
			this.audioClipDic.Add("Hide", this.audioClipRealList[133]);
			this.audioClipDic.Add("HideInterface", this.audioClipRealList[134]);
			this.audioClipDic.Add("HighVolume", this.audioClipRealList[135]);
			this.audioClipDic.Add("Hoist", this.audioClipRealList[136]);
			this.audioClipDic.Add("Hypnotize", this.audioClipRealList[137]);
			this.audioClipDic.Add("IceBreak", this.audioClipRealList[138]);
			this.audioClipDic.Add("ItemFallInHole", this.audioClipRealList[139]);
			this.audioClipDic.Add("ItemFallInHole2", this.audioClipRealList[140]);
			this.audioClipDic.Add("ItemFallInHoleSmall", this.audioClipRealList[141]);
			this.audioClipDic.Add("ItemHitItem", this.audioClipRealList[142]);
			this.audioClipDic.Add("Jump", this.audioClipRealList[143]);
			this.audioClipDic.Add("JumpIntoWater", this.audioClipRealList[144]);
			this.audioClipDic.Add("JumpIntoWater2", this.audioClipRealList[145]);
			this.audioClipDic.Add("JumpIntoWater3", this.audioClipRealList[146]);
			this.audioClipDic.Add("JumpOutWater", this.audioClipRealList[147]);
			this.audioClipDic.Add("KillerPlantBite", this.audioClipRealList[148]);
			this.audioClipDic.Add("KillerPlantSnap", this.audioClipRealList[149]);
			this.audioClipDic.Add("KillerPlantSnap2", this.audioClipRealList[150]);
			this.audioClipDic.Add("KillerPlantSnapOther", this.audioClipRealList[151]);
			this.audioClipDic.Add("LampDestroy", this.audioClipRealList[152]);
			this.audioClipDic.Add("Land", this.audioClipRealList[153]);
			this.audioClipDic.Add("LeafBlowerEnd", this.audioClipRealList[154]);
			this.audioClipDic.Add("LeafBlowerFire", this.audioClipRealList[155]);
			this.audioClipDic.Add("LeafBlowerLoop", this.audioClipRealList[156]);
			this.audioClipDic.Add("LevelUp", this.audioClipRealList[157]);
			this.audioClipDic.Add("LevelWarning", this.audioClipRealList[158]);
			this.audioClipDic.Add("LoseStatusEffect", this.audioClipRealList[159]);
			this.audioClipDic.Add("LungePrepare", this.audioClipRealList[160]);
			this.audioClipDic.Add("LungeSwing", this.audioClipRealList[161]);
			this.audioClipDic.Add("LungeSwing2", this.audioClipRealList[162]);
			this.audioClipDic.Add("MachineGunFire", this.audioClipRealList[163]);
			this.audioClipDic.Add("MeleeHitAgentCutLarge", this.audioClipRealList[164]);
			this.audioClipDic.Add("MeleeHitAgentCutSmall", this.audioClipRealList[165]);
			this.audioClipDic.Add("MeleeHitAgentCutSmall2", this.audioClipRealList[166]);
			this.audioClipDic.Add("MeleeHitAgentLarge", this.audioClipRealList[167]);
			this.audioClipDic.Add("MeleeHitAgentSmall", this.audioClipRealList[168]);
			this.audioClipDic.Add("MeleeHitAgentSmall2", this.audioClipRealList[169]);
			this.audioClipDic.Add("MeleeHitAgentSmall3", this.audioClipRealList[170]);
			this.audioClipDic.Add("MeleeHitMelee", this.audioClipRealList[171]);
			this.audioClipDic.Add("MeleeHitMelee2", this.audioClipRealList[172]);
			this.audioClipDic.Add("MeleeHitMelee2-Old", this.audioClipRealList[173]);
			this.audioClipDic.Add("MeleeHitMelee3", this.audioClipRealList[174]);
			this.audioClipDic.Add("MeleeHitMelee3-Old", this.audioClipRealList[175]);
			this.audioClipDic.Add("MeleeHitMelee4", this.audioClipRealList[176]);
			this.audioClipDic.Add("MeleeHitMelee5", this.audioClipRealList[177]);
			this.audioClipDic.Add("MeleeHitMeleeBlade", this.audioClipRealList[178]);
			this.audioClipDic.Add("MeleeHitMeleeBlade2", this.audioClipRealList[179]);
			this.audioClipDic.Add("MeleeHitMeleeBlade3", this.audioClipRealList[180]);
			this.audioClipDic.Add("MeleeHitMeleeBlade4", this.audioClipRealList[181]);
			this.audioClipDic.Add("MeleeWeaponBreak", this.audioClipRealList[182]);
			this.audioClipDic.Add("MenuMove", this.audioClipRealList[183]);
			this.audioClipDic.Add("MineCart", this.audioClipRealList[184]);
			this.audioClipDic.Add("ObjectDestroy", this.audioClipRealList[185]);
			this.audioClipDic.Add("OpenMenu", this.audioClipRealList[186]);
			this.audioClipDic.Add("OperateTrapDoor", this.audioClipRealList[187]);
			this.audioClipDic.Add("Operating", this.audioClipRealList[188]);
			this.audioClipDic.Add("OperatingArrest", this.audioClipRealList[189]);
			this.audioClipDic.Add("OperatingElectronicsSuccess", this.audioClipRealList[190]);
			this.audioClipDic.Add("Paralyzer", this.audioClipRealList[191]);
			this.audioClipDic.Add("PistolFire", this.audioClipRealList[192]);
			this.audioClipDic.Add("PlayerDeath", this.audioClipRealList[193]);
			this.audioClipDic.Add("PoisonDamage", this.audioClipRealList[194]);
			this.audioClipDic.Add("Poisoned", this.audioClipRealList[195]);
			this.audioClipDic.Add("PolluteWater", this.audioClipRealList[196]);
			this.audioClipDic.Add("Possess", this.audioClipRealList[197]);
			this.audioClipDic.Add("PourOil", this.audioClipRealList[198]);
			this.audioClipDic.Add("PourOil2", this.audioClipRealList[199]);
			this.audioClipDic.Add("PourOil3", this.audioClipRealList[200]);
			this.audioClipDic.Add("PourOil4", this.audioClipRealList[201]);
			this.audioClipDic.Add("PourOil5", this.audioClipRealList[202]);
			this.audioClipDic.Add("PushTrap", this.audioClipRealList[203]);
			this.audioClipDic.Add("PushTrapHit", this.audioClipRealList[204]);
			this.audioClipDic.Add("PushTrapHitWall", this.audioClipRealList[205]);
			this.audioClipDic.Add("PushTrapRetract", this.audioClipRealList[206]);
			this.audioClipDic.Add("QuestAccept", this.audioClipRealList[207]);
			this.audioClipDic.Add("QuestComplete", this.audioClipRealList[208]);
			this.audioClipDic.Add("QuestFail", this.audioClipRealList[209]);
			this.audioClipDic.Add("RadiationBlast", this.audioClipRealList[210]);
			this.audioClipDic.Add("RapOnWindow", this.audioClipRealList[211]);
			this.audioClipDic.Add("Recharge", this.audioClipRealList[212]);
			this.audioClipDic.Add("RobotDeath", this.audioClipRealList[213]);
			this.audioClipDic.Add("RobotWalk", this.audioClipRealList[214]);
			this.audioClipDic.Add("RobotWalk2", this.audioClipRealList[215]);
			this.audioClipDic.Add("RobotWalk3", this.audioClipRealList[216]);
			this.audioClipDic.Add("RobotWalk4", this.audioClipRealList[217]);
			this.audioClipDic.Add("RobotWalkLoop", this.audioClipRealList[218]);
			this.audioClipDic.Add("RocketLauncherFire", this.audioClipRealList[219]);
			this.audioClipDic.Add("RocketLauncherHitIndestructible", this.audioClipRealList[220]);
			this.audioClipDic.Add("SawBladeHit", this.audioClipRealList[221]);
			this.audioClipDic.Add("SawBladeHit2", this.audioClipRealList[222]);
			this.audioClipDic.Add("SawBladeRun", this.audioClipRealList[223]);
			this.audioClipDic.Add("SecurityCamSpot", this.audioClipRealList[224]);
			this.audioClipDic.Add("SecurityCamTurn", this.audioClipRealList[225]);
			this.audioClipDic.Add("SecurityShutdown", this.audioClipRealList[226]);
			this.audioClipDic.Add("SelectCharacter", this.audioClipRealList[227]);
			this.audioClipDic.Add("SelectCharacter2", this.audioClipRealList[228]);
			this.audioClipDic.Add("SelectCharacter3", this.audioClipRealList[229]);
			this.audioClipDic.Add("SelectCharacter4", this.audioClipRealList[230]);
			this.audioClipDic.Add("SelectItem", this.audioClipRealList[231]);
			this.audioClipDic.Add("ShotgunFire", this.audioClipRealList[232]);
			this.audioClipDic.Add("ShowInterface", this.audioClipRealList[233]);
			this.audioClipDic.Add("ShrinkRayFire", this.audioClipRealList[234]);
			this.audioClipDic.Add("SilencedBulletHitObject", this.audioClipRealList[235]);
			this.audioClipDic.Add("SilencedGun", this.audioClipRealList[236]);
			this.audioClipDic.Add("SilencedGun2", this.audioClipRealList[237]);
			this.audioClipDic.Add("SilencedGun3", this.audioClipRealList[238]);
			this.audioClipDic.Add("Singe", this.audioClipRealList[239]);
			this.audioClipDic.Add("Slip", this.audioClipRealList[240]);
			this.audioClipDic.Add("SlipLand", this.audioClipRealList[241]);
			this.audioClipDic.Add("SpitFireball", this.audioClipRealList[242]);
			this.audioClipDic.Add("SplitScreenSwitch", this.audioClipRealList[243]);
			this.audioClipDic.Add("SwingWeaponFist", this.audioClipRealList[244]);
			this.audioClipDic.Add("SwingWeaponLarge", this.audioClipRealList[245]);
			this.audioClipDic.Add("SwingWeaponSmall", this.audioClipRealList[246]);
			this.audioClipDic.Add("TakePicture", this.audioClipRealList[247]);
			this.audioClipDic.Add("TaserFire", this.audioClipRealList[248]);
			this.audioClipDic.Add("TaserFireFail", this.audioClipRealList[249]);
			this.audioClipDic.Add("TaserHitAgent", this.audioClipRealList[250]);
			this.audioClipDic.Add("Teleport", this.audioClipRealList[251]);
			this.audioClipDic.Add("ThrowItem", this.audioClipRealList[252]);
			this.audioClipDic.Add("Train", this.audioClipRealList[253]);
			this.audioClipDic.Add("TranquilizerFire", this.audioClipRealList[254]);
			this.audioClipDic.Add("TranquilizerHitAgent", this.audioClipRealList[255]);
			this.audioClipDic.Add("TrapDoorClose", this.audioClipRealList[256]);
			this.audioClipDic.Add("TreeDestroy", this.audioClipRealList[257]);
			this.audioClipDic.Add("TreeHit", this.audioClipRealList[258]);
			this.audioClipDic.Add("TreeHit2", this.audioClipRealList[259]);
			this.audioClipDic.Add("TripLaser", this.audioClipRealList[260]);
			this.audioClipDic.Add("TripLaser2", this.audioClipRealList[261]);
			this.audioClipDic.Add("UnHide", this.audioClipRealList[262]);
			this.audioClipDic.Add("UseBlindenizer", this.audioClipRealList[263]);
			this.audioClipDic.Add("UseCigaretteLighter", this.audioClipRealList[264]);
			this.audioClipDic.Add("UseCigarettes", this.audioClipRealList[265]);
			this.audioClipDic.Add("UseCocaine", this.audioClipRealList[266]);
			this.audioClipDic.Add("UseCologne", this.audioClipRealList[267]);
			this.audioClipDic.Add("UseDrink", this.audioClipRealList[268]);
			this.audioClipDic.Add("UseEarwarpWhistle", this.audioClipRealList[269]);
			this.audioClipDic.Add("UseFood", this.audioClipRealList[270]);
			this.audioClipDic.Add("UseItemTeleporter", this.audioClipRealList[271]);
			this.audioClipDic.Add("UseItemTeleporter2", this.audioClipRealList[272]);
			this.audioClipDic.Add("UseItemTeleporter3", this.audioClipRealList[273]);
			this.audioClipDic.Add("UseSyringe", this.audioClipRealList[274]);
			this.audioClipDic.Add("WallDestroy", this.audioClipRealList[275]);
			this.audioClipDic.Add("WaterBlastEnd", this.audioClipRealList[276]);
			this.audioClipDic.Add("WaterBlastFire", this.audioClipRealList[277]);
			this.audioClipDic.Add("WaterBlastLoop", this.audioClipRealList[278]);
			this.audioClipDic.Add("WaterFire", this.audioClipRealList[279]);
			this.audioClipDic.Add("WaterHit", this.audioClipRealList[280]);
			this.audioClipDic.Add("WaterPistolFire", this.audioClipRealList[281]);
			this.audioClipDic.Add("WerewolfSlash1", this.audioClipRealList[282]);
			this.audioClipDic.Add("WerewolfSlash1-Old", this.audioClipRealList[283]);
			this.audioClipDic.Add("WerewolfSlash2", this.audioClipRealList[284]);
			this.audioClipDic.Add("WerewolfSlash2-Old", this.audioClipRealList[285]);
			this.audioClipDic.Add("WerewolfTransform", this.audioClipRealList[286]);
			this.audioClipDic.Add("WerewolfTransformBack", this.audioClipRealList[287]);
			this.audioClipDic.Add("Whoosh2", this.audioClipRealList[288]);
			this.audioClipDic.Add("Win", this.audioClipRealList[289]);
			this.audioClipDic.Add("WindowDamage", this.audioClipRealList[290]);
			this.audioClipDic.Add("WithdrawalDamage", this.audioClipRealList[291]);
			this.audioClipDic.Add("WithdrawalStart", this.audioClipRealList[292]);
			this.audioClipDic.Add("ZombieSpitCharge", this.audioClipRealList[293]);
			this.audioClipDic.Add("ZombieSpitFire", this.audioClipRealList[294]);
			this.audioClipDic.Add("Intro_Hit", this.audioClipRealList[295]);
			this.audioClipDic.Add("Intro_Whoosh", this.audioClipRealList[296]);
			this.audioClipDic.Add("TitleScreenLogo", this.audioClipRealList[297]);
			this.audioClipDic.Add("ResearchGunFire", this.audioClipRealList[298]);
			this.audioClipDic.Add("ResearchGunLoop", this.audioClipRealList[299]);
			this.audioClipDic.Add("ResearchGunEnd", this.audioClipRealList[300]);
			this.audioClipDic.Add("InstallMalware", this.audioClipRealList[301]);
			this.audioClipDic.Add("AlarmButton", this.audioClipRealList[302]);
			this.audioClipDic.Add("CopBotDetect", this.audioClipRealList[303]);
			this.audioClipDic.Add("ToiletPurge", this.audioClipRealList[304]);
			this.audioClipDic.Add("UseNecronomicon", this.audioClipRealList[305]);
			this.audioClipDic.Add("Grill", this.audioClipRealList[306]);
			this.audioClipDic.Add("QuestCompleteBig", this.audioClipRealList[307]);
			this.audioClipDic.Add("ButlerBotClean", this.audioClipRealList[308]);
			this.audioClipDic.Add("StatusEffectShift", this.audioClipRealList[309]);
			this.audioClipDic.Add("WaterPistolHitAgent", this.audioClipRealList[310]);
			this.audioClipDic.Add("TakeMoney", this.audioClipRealList[311]);
			this.audioClipDic.Add("SatelliteAdjust", this.audioClipRealList[312]);
			this.audioClipDic.Add("SatelliteBroadcast", this.audioClipRealList[313]);
			this.audioClipDic.Add("LockdownWallUp", this.audioClipRealList[314]);
			this.audioClipDic.Add("LockdownWallDown", this.audioClipRealList[315]);
			this.audioClipDic.Add("SpinRecordSuccess", this.audioClipRealList[316]);
			this.audioClipDic.Add("SpinRecordFail", this.audioClipRealList[317]);
			this.audioClipDic.Add("ToiletTeleportIn", this.audioClipRealList[318]);
			this.audioClipDic.Add("ToiletTeleportOut", this.audioClipRealList[319]);
			this.audioClipDic.Add("ATMDeposit", this.audioClipRealList[320]);
			this.audioClipDic.Add("Rimshot", this.audioClipRealList[321]);
			this.audioClipDic.Add("SlideWhistle", this.audioClipRealList[322]);
			this.audioClipDic.Add("ManholeOpen", this.audioClipRealList[323]);
			this.audioClipDic.Add("GrillOperate", this.audioClipRealList[324]);
			this.audioClipDic.Add("LampPostAmbience", this.audioClipRealList[325]);
			this.audioClipDic.Add("ComputerAmbience", this.audioClipRealList[326]);
			this.audioClipDic.Add("GeneratorAmbience", this.audioClipRealList[327]);
			this.audioClipDic.Add("MakeOffering", this.audioClipRealList[328]);
			this.audioClipDic.Add("PowerBox", this.audioClipRealList[329]);
			this.audioClipDic.Add("GraveyardAmbience", this.audioClipRealList[330]);
			this.audioClipDic.Add("SpaAmbience", this.audioClipRealList[331]);
			this.audioClipDic.Add("CavernAmbience", this.audioClipRealList[332]);
			this.audioClipDic.Add("ParkAmbience", this.audioClipRealList[333]);
			this.audioClipDic.Add("MovieScreen", this.audioClipRealList[334]);
			this.audioClipDic.Add("AirFiltrationAmbience", this.audioClipRealList[335]);
			this.audioClipDic.Add("WallDestroyGlass", this.audioClipRealList[336]);
			this.audioClipDic.Add("WallDestroyGlass1", this.audioClipRealList[337]);
			this.audioClipDic.Add("WallDestroyGlass2", this.audioClipRealList[338]);
			this.audioClipDic.Add("WallDestroyGlass3", this.audioClipRealList[339]);
			this.audioClipDic.Add("SpitMeat", this.audioClipRealList[340]);
			this.audioClipDic.Add("CopBotCam", this.audioClipRealList[341]);
			this.audioClipDic.Add("GeneratorHiss", this.audioClipRealList[342]);
			this.audioClipDic.Add("Success", this.audioClipRealList[343]);
			this.audioClipDic.Add("ClubMusic", this.audioClipRealList[344]);
			this.audioClipDic.Add("ThrowMoneyInWell", this.audioClipRealList[345]);
			this.audioClipDic.Add("RefillWaterCannon", this.audioClipRealList[346]);
			this.audioClipDic.Add("WaterCannonEnd", this.audioClipRealList[347]);
			this.audioClipDic.Add("WaterCannonFire", this.audioClipRealList[348]);
			this.audioClipDic.Add("WaterCannonLoop", this.audioClipRealList[349]);
			this.audioClipDic.Add("MolotovCocktailBreak", this.audioClipRealList[350]);
			this.audioClipDic.Add("EscalatorAmbience", this.audioClipRealList[351]);
			this.audioClipDic.Add("CasinoAmbience", this.audioClipRealList[352]);
			this.audioClipDic.Add("FloorClear", this.audioClipRealList[353]);
			this.audioClipDic.Add("OverclockedGeneratorAmbience", this.audioClipRealList[354]);
			this.audioClipDic.Add("ObjectOnFire", this.audioClipRealList[355]);
			this.audioClipDic.Add("LevelIntro", this.audioClipRealList[356]);
			this.audioClipDic.Add("LaserAmbience", this.audioClipRealList[357]);
			this.audioClipDic.Add("TVAmbience", this.audioClipRealList[358]);
			this.audioClipDic.Add("SpeechEnding", this.audioClipRealList[359]);
			this.audioClipDic.Add("FireworksLoop", this.audioClipRealList[360]);
			this.audioClipDic.Add("FireworksFire1", this.audioClipRealList[361]);
			this.audioClipDic.Add("FireworksFire2", this.audioClipRealList[362]);
			this.audioClipDic.Add("FireworksFire3", this.audioClipRealList[363]);
			this.audioClipDic.Add("UseWalkieTalkie", this.audioClipRealList[364]);
			this.audioClipDic.Add("UseFireworks", this.audioClipRealList[365]);
			this.audioClipDic.Add("RevolverFire1", this.audioClipRealList[366]);
			this.audioClipDic.Add("RevolverFire2", this.audioClipRealList[367]);
			this.audioClipDic.Add("RevolverFire3", this.audioClipRealList[368]);
			this.audioClipDic.Add("UseBooUrn", this.audioClipRealList[369]);
			this.audioClipDic.Add("UseMemoryEraser", this.audioClipRealList[370]);
			this.audioClipDic.Add("ExplodeWarp", this.audioClipRealList[371]);
			this.audioClipDic.Add("ExplodeMonkeyBarrel", this.audioClipRealList[372]);
			this.audioClipDic.Add("UseExplosiveStimulator", this.audioClipRealList[373]);
			this.audioClipDic.Add("MindControlFire", this.audioClipRealList[374]);
			this.audioClipDic.Add("MindControlFire2", this.audioClipRealList[375]);
			this.audioClipDic.Add("MindControlFire3", this.audioClipRealList[376]);
			this.audioClipDic.Add("ExplodeMindControl", this.audioClipRealList[377]);
			this.audioClipDic.Add("ExplodeMindControl2", this.audioClipRealList[378]);
			this.audioClipDic.Add("ExplodeMindControl3", this.audioClipRealList[379]);
			this.audioClipDic.Add("EnterMech", this.audioClipRealList[380]);
			this.audioClipDic.Add("ExitMech", this.audioClipRealList[381]);
			this.audioClipDic.Add("UseDeliveryApp", this.audioClipRealList[382]);
			this.audioClipDic.Add("Stomp", this.audioClipRealList[383]);
			this.audioClipDic.Add("Stomp2", this.audioClipRealList[384]);
			this.audioClipDic.Add("Stomp3", this.audioClipRealList[385]);
			this.audioClipDic.Add("LaserGunFire", this.audioClipRealList[386]);
			this.audioClipDic.Add("LaserGunFire2", this.audioClipRealList[387]);
			this.audioClipDic.Add("LaserGunFire3", this.audioClipRealList[388]);
			this.audioClipDic.Add("MindControlSuccess", this.audioClipRealList[389]);
			this.audioClipDic.Add("MindControlSuccess2", this.audioClipRealList[390]);
			this.audioClipDic.Add("MindControlSuccess3", this.audioClipRealList[391]);
			this.audioClipDic.Add("DeliverPackage", this.audioClipRealList[392]);
			this.audioClipDic.Add("MindControlEnd", this.audioClipRealList[393]);
			this.audioClipDic.Add("AmmoOutLaserGun", this.audioClipRealList[394]);
			this.audioClipDic.Add("LaserGunFireEmpty", this.audioClipRealList[395]);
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
			base.StartCoroutine(this.LoadFile("Hypnotize"));
			base.StartCoroutine(this.LoadFile("OpenMenu"));
			base.StartCoroutine(this.LoadFile("CloseMenu"));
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
			base.StartCoroutine(this.LoadFile("TitleScreenLogo"));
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
			base.StartCoroutine(this.LoadFile("ItemFallInHoleSmall"));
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
			base.StartCoroutine(this.LoadFile("SilencedBulletHitObject"));
			base.StartCoroutine(this.LoadFile("Train"));
			base.StartCoroutine(this.LoadFile("ResearchGunFire"));
			base.StartCoroutine(this.LoadFile("ResearchGunLoop"));
			base.StartCoroutine(this.LoadFile("ResearchGunEnd"));
			base.StartCoroutine(this.LoadFile("InstallMalware"));
			base.StartCoroutine(this.LoadFile("SpinRecordSuccess"));
			base.StartCoroutine(this.LoadFile("SpinRecordFail"));
			base.StartCoroutine(this.LoadFile("AlarmButton"));
			base.StartCoroutine(this.LoadFile("CopBotDetect"));
			base.StartCoroutine(this.LoadFile("ToiletTeleportIn"));
			base.StartCoroutine(this.LoadFile("ToiletTeleportOut"));
			base.StartCoroutine(this.LoadFile("ToiletPurge"));
			base.StartCoroutine(this.LoadFile("UseNecronomicon"));
			base.StartCoroutine(this.LoadFile("Grill"));
			base.StartCoroutine(this.LoadFile("QuestCompleteBig"));
			base.StartCoroutine(this.LoadFile("ButlerBotClean"));
			base.StartCoroutine(this.LoadFile("PowerBox"));
			base.StartCoroutine(this.LoadFile("StatusEffectShift"));
			base.StartCoroutine(this.LoadFile("WaterPistolHitAgent"));
			base.StartCoroutine(this.LoadFile("LockdownWallUp"));
			base.StartCoroutine(this.LoadFile("LockdownWallDown"));
			base.StartCoroutine(this.LoadFile("ClubMusic"));
			base.StartCoroutine(this.LoadFile("BadMusic1"));
			base.StartCoroutine(this.LoadFile("BadMusic2"));
			base.StartCoroutine(this.LoadFile("TakeMoney"));
			base.StartCoroutine(this.LoadFile("SatelliteAdjust"));
			base.StartCoroutine(this.LoadFile("SatelliteBroadcast"));
			base.StartCoroutine(this.LoadFile("MovieScreen"));
			base.StartCoroutine(this.LoadFile("Rimshot"));
			base.StartCoroutine(this.LoadFile("SlideWhistle"));
			base.StartCoroutine(this.LoadFile("ThrowMoneyInWell"));
			base.StartCoroutine(this.LoadFile("ATMDeposit"));
			base.StartCoroutine(this.LoadFile("Rimshot"));
			base.StartCoroutine(this.LoadFile("SlideWhistle"));
			base.StartCoroutine(this.LoadFile("ManholeOpen"));
			base.StartCoroutine(this.LoadFile("GrillOperate"));
			base.StartCoroutine(this.LoadFile("LampPostAmbience"));
			base.StartCoroutine(this.LoadFile("ComputerAmbience"));
			base.StartCoroutine(this.LoadFile("GeneratorAmbience"));
			base.StartCoroutine(this.LoadFile("MakeOffering"));
			base.StartCoroutine(this.LoadFile("GraveyardAmbience"));
			base.StartCoroutine(this.LoadFile("SpaAmbience"));
			base.StartCoroutine(this.LoadFile("CavernAmbience"));
			base.StartCoroutine(this.LoadFile("ParkAmbience"));
			base.StartCoroutine(this.LoadFile("MovieScreen"));
			base.StartCoroutine(this.LoadFile("AirFiltrationAmbience"));
			base.StartCoroutine(this.LoadFile("WallDestroyGlass"));
			base.StartCoroutine(this.LoadFile("WallDestroyGlass1"));
			base.StartCoroutine(this.LoadFile("WallDestroyGlass2"));
			base.StartCoroutine(this.LoadFile("WallDestroyGlass3"));
			base.StartCoroutine(this.LoadFile("SpitMeat"));
			base.StartCoroutine(this.LoadFile("CopBotCam"));
			base.StartCoroutine(this.LoadFile("GeneratorHiss"));
			base.StartCoroutine(this.LoadFile("Success"));
			base.StartCoroutine(this.LoadFile("ClubMusic"));
			base.StartCoroutine(this.LoadFile("RefillWaterCannon"));
			base.StartCoroutine(this.LoadFile("WaterCannonEnd"));
			base.StartCoroutine(this.LoadFile("WaterCannonFire"));
			base.StartCoroutine(this.LoadFile("WaterCannonLoop"));
			base.StartCoroutine(this.LoadFile("MolotovCocktailBreak"));
			base.StartCoroutine(this.LoadFile("EscalatorAmbience"));
			base.StartCoroutine(this.LoadFile("CasinoAmbience"));
			base.StartCoroutine(this.LoadFile("FloorClear"));
			base.StartCoroutine(this.LoadFile("OverclockedGeneratorAmbience"));
			base.StartCoroutine(this.LoadFile("ObjectOnFire"));
			base.StartCoroutine(this.LoadFile("LevelIntro"));
			base.StartCoroutine(this.LoadFile("LaserAmbience"));
			base.StartCoroutine(this.LoadFile("TVAmbience"));
			base.StartCoroutine(this.LoadFile("SpeechEnding"));
			base.StartCoroutine(this.LoadFile("FireworksLoop"));
			base.StartCoroutine(this.LoadFile("FireworksFire1"));
			base.StartCoroutine(this.LoadFile("FireworksFire2"));
			base.StartCoroutine(this.LoadFile("FireworksFire3"));
			base.StartCoroutine(this.LoadFile("UseWalkieTalkie"));
			base.StartCoroutine(this.LoadFile("UseFireworks"));
			base.StartCoroutine(this.LoadFile("RevolverFire1"));
			base.StartCoroutine(this.LoadFile("RevolverFire2"));
			base.StartCoroutine(this.LoadFile("RevolverFire3"));
			base.StartCoroutine(this.LoadFile("UseBooUrn"));
			base.StartCoroutine(this.LoadFile("UseMemoryEraser"));
			base.StartCoroutine(this.LoadFile("ExplodeWarp"));
			base.StartCoroutine(this.LoadFile("ExplodeMonkeyBarrel"));
			base.StartCoroutine(this.LoadFile("UseExplosiveStimulator"));
			base.StartCoroutine(this.LoadFile("MindControlFire"));
			base.StartCoroutine(this.LoadFile("MindControlFire2"));
			base.StartCoroutine(this.LoadFile("MindControlFire3"));
			base.StartCoroutine(this.LoadFile("ExplodeMindControl"));
			base.StartCoroutine(this.LoadFile("ExplodeMindControl2"));
			base.StartCoroutine(this.LoadFile("ExplodeMindControl3"));
			base.StartCoroutine(this.LoadFile("EnterMech"));
			base.StartCoroutine(this.LoadFile("ExitMech"));
			base.StartCoroutine(this.LoadFile("UseDeliveryApp"));
			base.StartCoroutine(this.LoadFile("Stomp"));
			base.StartCoroutine(this.LoadFile("Stomp2"));
			base.StartCoroutine(this.LoadFile("Stomp3"));
			base.StartCoroutine(this.LoadFile("LaserGunFire"));
			base.StartCoroutine(this.LoadFile("LaserGunFire2"));
			base.StartCoroutine(this.LoadFile("LaserGunFire3"));
			base.StartCoroutine(this.LoadFile("MindControlSuccess"));
			base.StartCoroutine(this.LoadFile("MindControlSuccess2"));
			base.StartCoroutine(this.LoadFile("MindControlSuccess3"));
			base.StartCoroutine(this.LoadFile("DeliverPackage"));
			base.StartCoroutine(this.LoadFile("MindControlEnd"));
			base.StartCoroutine(this.LoadFile("AmmoOutLaserGun"));
			base.StartCoroutine(this.LoadFile("LaserGunFireEmpty"));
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
			if (!this.readInFiles || this.readInFiles)
			{
				this.gc.sessionDataBig.musicTrackDic.Add("Level1_1", this.musicTrackRealList[0]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level1_2", this.musicTrackRealList[1]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level1_3", this.musicTrackRealList[2]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level2_1", this.musicTrackRealList[3]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level2_2", this.musicTrackRealList[4]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level2_3", this.musicTrackRealList[5]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level3_1", this.musicTrackRealList[6]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level3_2", this.musicTrackRealList[7]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level3_3", this.musicTrackRealList[8]);
				this.gc.sessionDataBig.musicTrackDic.Add("Intro_Loop", this.musicTrackRealList[9]);
				this.gc.sessionDataBig.musicTrackDic.Add("Track_A_Tutorial_Start", this.musicTrackRealList[10]);
				this.gc.sessionDataBig.musicTrackDic.Add("Home_Base_v2", this.musicTrackRealList[11]);
				this.gc.sessionDataBig.musicTrackDic.Add("Track_Hype_v4", this.musicTrackRealList[12]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level4_1", this.musicTrackRealList[13]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level4_2", this.musicTrackRealList[14]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level4_3", this.musicTrackRealList[15]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level5_1", this.musicTrackRealList[16]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level5_2", this.musicTrackRealList[17]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level5_3", this.musicTrackRealList[18]);
				this.gc.sessionDataBig.musicTrackDic.Add("Level6", this.musicTrackRealList[19]);
				this.gc.sessionDataBig.musicTrackDic.Add("Credits", this.musicTrackRealList[20]);
				this.gc.sessionDataBig.musicTrackDic.Add("SpeechMain", this.musicTrackRealList[21]);
				this.gc.sessionDataBig.musicTrackDic.Add("SpeechEnding", this.musicTrackRealList[22]);
				this.gc.sessionDataBig.musicTrackDic.Add("TitleScreen", this.musicTrackRealList[23]);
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
		if (this.gc.oneTimeVersion)
		{
			if (this.gc.sessionDataBig.curLevel == 2)
			{
				curTrack = 7;
			}
			else if (this.gc.sessionDataBig.curLevel == 3)
			{
				curTrack = 10;
			}
		}
		if (!this.readInFiles || this.readInFiles)
		{
			if (this.gc.customLevel)
			{
				try
				{
					if (this.gc.loadLevel.customLevel.levelMusic != string.Empty && this.gc.loadLevel.customLevel.levelMusic != "None" && this.gc.loadLevel.customLevel.levelMusic != null)
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic[this.gc.loadLevel.customLevel.levelMusic];
					}
				}
				catch
				{
					Debug.LogError("Error loading custom level music");
				}
			}
			else if (this.gc.demoMode)
			{
				if (!this.gc.sessionDataBig.demoAllMusic)
				{
					switch (curTrack)
					{
					case 1:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Track_Hype_v4"];
						break;
					case 2:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_3"];
						break;
					case 3:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_3"];
						break;
					case 4:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level3_3"];
						break;
					case 5:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_3"];
						break;
					case 6:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_3"];
						break;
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
					case 10:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_1"];
						break;
					case 11:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_2"];
						break;
					case 12:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_3"];
						break;
					case 13:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_1"];
						break;
					case 14:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_2"];
						break;
					case 15:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_3"];
						break;
					case 16:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level6"];
						break;
					case 17:
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Track_Hype_v4"];
						break;
					}
				}
			}
			else if (this.gc.challenges.Contains("QuickGame"))
			{
				switch (curTrack)
				{
				case 1:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_1"];
					break;
				case 2:
					if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(true))
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_3"];
					}
					else
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level1_2"];
					}
					break;
				case 3:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_1"];
					break;
				case 4:
					if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(true))
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_3"];
					}
					else
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level2_2"];
					}
					break;
				case 5:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level3_1"];
					break;
				case 6:
					if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(true))
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level3_3"];
					}
					else
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level3_2"];
					}
					break;
				case 7:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_1"];
					break;
				case 8:
					if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(true))
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_3"];
					}
					else
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_2"];
					}
					break;
				case 9:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_1"];
					break;
				case 10:
					if (this.gc.levelFeelingsScript.DoesNextLevelHaveFeeling(true))
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_3"];
					}
					else
					{
						this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_2"];
					}
					break;
				case 11:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level6"];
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
				case 10:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_1"];
					break;
				case 11:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_2"];
					break;
				case 12:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level4_3"];
					break;
				case 13:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_1"];
					break;
				case 14:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_2"];
					break;
				case 15:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level5_3"];
					break;
				case 16:
					this.gc.musicPlayer.clip = this.gc.sessionDataBig.musicTrackDic["Level6"];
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
		}
		this.gc.musicPlayer.loop = true;
		this.gc.musicPlayer.Play();
		if (this.gc.outOfFocus)
		{
			this.gc.musicPlayer.Pause();
		}
		this.SetMusicVol();
		if (!this.gc.demoMode)
		{
			yield break;
		}
		this.gc.sessionDataBig.demoMusicTrack++;
		int num = 5;
		if (this.gc.sessionDataBig.demoAllMusic)
		{
			num = 15;
		}
		if (this.gc.sessionDataBig.demoMusicTrack > num)
		{
			this.gc.sessionDataBig.demoMusicTrack = 0;
			yield break;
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
			this.musicFadeCoroutine = base.StartCoroutine(this.MusicFade2());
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
		this.musicFadeCoroutine = null;
		yield break;
	}

	public void MusicFadeIn()
	{
		if (this.gc.musicOn)
		{
			this.musicFadeInCoroutine = base.StartCoroutine(this.MusicFadeIn2());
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
		this.musicFadeInCoroutine = null;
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
		this.fadeOutMusic = 0f;
		this.fadeInMusic = 0f;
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
		List<SoundHelper> soundHelperList = this.gc.soundHelperList;
		for (int i = 0; i < soundHelperList.Count; i++)
		{
			SoundHelper soundHelper = soundHelperList[i];
			if (soundHelper.clipName == clipName && soundHelper.playfieldObject == playfieldObject)
			{
				soundHelper.clipLength = -1f;
				this.soundsPlaying.Remove(clipName);
				if (soundHelper.currentTime < 0.1f)
				{
					this.soundsPlayingRecently.Remove(clipName);
				}
				if (soundHelper.playOnStop != string.Empty && soundHelper.fadeOut < 0f)
				{
					this.Play(playfieldObject, soundHelper.playOnStop);
				}
				if (!soundHelper.destroying)
				{
					soundHelper.go.Recycle();
				}
			}
		}
	}

	public void StopObjectSounds(PlayfieldObject playfieldObject)
	{
		List<SoundHelper> soundHelperList = this.gc.soundHelperList;
		for (int i = 0; i < soundHelperList.Count; i++)
		{
			SoundHelper soundHelper = soundHelperList[i];
			if (soundHelper.playfieldObject == playfieldObject)
			{
				soundHelper.clipLength = -1f;
				this.soundsPlaying.Remove(soundHelper.clipName);
				this.soundsPlayingRecently.Remove(soundHelper.clipName);
				if (soundHelper.playOnStop != string.Empty && soundHelper.fadeOut < 0f)
				{
					this.Play(playfieldObject, soundHelper.playOnStop);
				}
				if (!soundHelper.destroying)
				{
					soundHelper.go.Recycle();
				}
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
		List<SoundHelper> soundHelperList = this.gc.soundHelperList;
		for (int i = 0; i < soundHelperList.Count; i++)
		{
			SoundHelper soundHelper = soundHelperList[i];
			if (soundHelper.clipName == clipName && soundHelper.playfieldObject == playfieldObject)
			{
				if (soundHelper.playOnStop != string.Empty)
				{
					soundHelper.clipLength = -1f;
					this.soundsPlaying.Remove(clipName);
					if (soundHelper.currentTime < 0.1f)
					{
						this.soundsPlayingRecently.Remove(clipName);
					}
					this.Play(playfieldObject, soundHelper.playOnStop);
					if (!soundHelper.destroying)
					{
						soundHelper.go.Recycle();
					}
				}
				else if (soundHelper.fadeOut == -1f)
				{
					soundHelper.fadeOut = 0f;
				}
			}
		}
	}

	public void StopAllSounds()
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName != "LevelUp" && this.gc.soundHelperList[i].clipName != "QuestFail" && this.gc.soundHelperList[i].clipName != "QuestComplete" && this.gc.soundHelperList[i].clipName != "BigUnlock" && this.gc.soundHelperList[i].clipName != "ExplodeGiant" && this.gc.soundHelperList[i].clipName != "QuestCompleteBig" && this.gc.soundHelperList[i].clipName != "FloorClear" && this.gc.soundHelperList[i].clipName != "LevelIntro")
			{
				this.gc.soundHelperList[i].clipLength = -1f;
				this.soundsPlaying.Remove(this.gc.soundHelperList[i].clipName);
				this.soundsPlayingRecently.Remove(this.gc.soundHelperList[i].clipName);
				if (!this.gc.soundHelperList[i].destroying)
				{
					this.gc.soundHelperList[i].go.Recycle();
				}
			}
		}
		bool flag;
		do
		{
			flag = false;
			for (int j = 0; j < this.gc.soundHelperList.Count; j++)
			{
				if (this.gc.soundHelperList[j].clipName != "LevelUp" && this.gc.soundHelperList[j].clipName != "QuestFail" && this.gc.soundHelperList[j].clipName != "QuestComplete" && this.gc.soundHelperList[j].clipName != "BigUnlock" && this.gc.soundHelperList[j].clipName != "ExplodeGiant" && this.gc.soundHelperList[j].clipName != "QuestCompleteBig" && this.gc.soundHelperList[j].clipName != "FloorClear" && this.gc.soundHelperList[j].clipName != "LevelIntro")
				{
					if (!this.gc.soundHelperList[j].destroying)
					{
						this.gc.soundHelperList[j].go.Recycle();
					}
					flag = true;
				}
			}
		}
		while (flag);
	}

	public void StopSoundsOnDeath(PlayfieldObject myObject)
	{
		List<SoundHelper> soundHelperList = this.gc.soundHelperList;
		for (int i = 0; i < soundHelperList.Count; i++)
		{
			SoundHelper soundHelper = soundHelperList[i];
			if (soundHelper.playfieldObject == myObject && soundHelper.stopOnDeath)
			{
				soundHelper.clipLength = -1f;
				this.soundsPlaying.Remove(soundHelper.clipName);
				this.soundsPlayingRecently.Remove(soundHelper.clipName);
				if (!soundHelper.destroying)
				{
					soundHelper.go.Recycle();
				}
			}
		}
	}

	public void PauseAllSounds()
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			if (this.gc.soundHelperList[i].clipName != "LevelUp" && this.gc.soundHelperList[i].clipName != "QuestFail" && this.gc.soundHelperList[i].clipName != "QuestComplete" && this.gc.soundHelperList[i].clipName != "BigUnlock" && this.gc.soundHelperList[i].clipName != "Spawn" && this.gc.soundHelperList[i].clipName != "SpawnOnClients" && this.gc.soundHelperList[i].clipName != "QuestCompleteBig" && this.gc.soundHelperList[i].clipName != "FloorClear" && this.gc.soundHelperList[i].clipName != "LevelIntro" && this.gc.soundHelperList[i].clipName != "EquipWeapon" && this.gc.soundHelperList[i].clipName != "EquipArmor" && this.gc.soundHelperList[i].clipName != "SelectItem" && this.gc.soundHelperList[i].clipName != "BuyItem" && this.gc.soundHelperList[i].clipName != "SellItem")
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
			if (this.gc.soundHelperList[i].clipName != "LevelUp" && this.gc.soundHelperList[i].clipName != "QuestFail" && this.gc.soundHelperList[i].clipName != "QuestComplete" && this.gc.soundHelperList[i].clipName != "BigUnlock" && this.gc.soundHelperList[i].clipName != "Spawn" && this.gc.soundHelperList[i].clipName != "SpawnOnClients" && this.gc.soundHelperList[i].clipName != "QuestCompleteBig" && this.gc.soundHelperList[i].clipName != "FloorClear" && this.gc.soundHelperList[i].clipName != "LevelIntro" && this.gc.soundHelperList[i].clipName != "EquipWeapon" && this.gc.soundHelperList[i].clipName != "EquipArmor" && this.gc.soundHelperList[i].clipName != "SelectItem" && this.gc.soundHelperList[i].clipName != "BuyItem" && this.gc.soundHelperList[i].clipName != "SellItem")
			{
				this.gc.soundHelperList[i].audioSource.UnPause();
			}
		}
	}

	public void ChangeAllSoundVolumes()
	{
		for (int i = 0; i < this.gc.soundHelperList.Count; i++)
		{
			float num = this.gc.soundHelperList[i].preSettingsVol;
			if (this.gc.debugMode)
			{
				num *= 0.8f;
			}
			else if (this.gc.soundHelperList[i].musicEffect)
			{
				num *= this.gc.musicVolume / 100f;
			}
			else
			{
				num *= this.gc.SFXVolume / 100f;
			}
			num = Mathf.Pow(num, 2f);
			this.gc.soundHelperList[i].audioSource.volume = num;
			this.gc.soundHelperList[i].originalVol = num;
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
		bool flag = false;
		for (int i = 0; i < this.preventPlaying.Count; i++)
		{
			if (this.preventPlaying[i] == clipName)
			{
				flag = true;
				break;
			}
		}
		if (this.gc.SFXOn && (this.gc.loadCompleteReally || (this.gc.loadComplete && this.gc.menuGUI.onMenu) || this.gc.menuGUI.titleScreen || this.playMust) && !flag && !this.gc.levelEnded)
		{
			if (this.gc.sessionDataBig.mustSelectCharacter && !this.playMust)
			{
				return;
			}
			string text = clipName;
			float num = 1f;
			float num2 = 1f;
			bool flag2 = false;
			bool flag3 = false;
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			string text2 = string.Empty;
			string text3 = string.Empty;
			float num3 = 0f;
			int num4 = 25;
			bool flag9 = false;
			switch (clipName)
			{
			case "AlarmButton":
				flag9 = true;
				break;
			case "ArmedMine":
				flag9 = true;
				break;
			case "SecurityCamTurn":
				num4 = 16;
				num2 = 0.8f;
				flag7 = true;
				flag9 = true;
				break;
			case "ClickButton":
				flag9 = true;
				break;
			case "ConveyorBelt":
				flag6 = true;
				num4 = 18;
				flag7 = true;
				break;
			case "EscalatorAmbience":
				flag6 = true;
				num4 = 18;
				flag7 = true;
				break;
			case "DoorKnock":
				num3 = 0.35f;
				flag9 = true;
				break;
			case "FireConstant":
				flag6 = true;
				num4 = 18;
				flag7 = true;
				break;
			case "AirFiltrationAmbience":
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "CavernAmbience":
				flag6 = true;
				num4 = 16;
				break;
			case "CavernAmbience_Long":
				text = "CavernAmbience";
				flag6 = true;
				num4 = 16;
				break;
			case "CavernAmbience_Huge":
				text = "CavernAmbience";
				flag6 = true;
				num4 = 20;
				break;
			case "CopBotCam":
				flag9 = true;
				flag6 = true;
				num4 = 16;
				flag7 = true;
				break;
			case "FlamingBarrelCrackle":
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "GraveyardAmbience":
				flag6 = true;
				num4 = 16;
				break;
			case "GraveyardAmbience_Long":
				text = "GraveyardAmbience";
				flag6 = true;
				num4 = 16;
				break;
			case "GraveyardAmbience_Huge":
				text = "GraveyardAmbience";
				flag6 = true;
				num4 = 20;
				break;
			case "CasinoAmbience":
				flag6 = true;
				num4 = 16;
				break;
			case "CasinoAmbience_Long":
				text = "CasinoAmbience";
				flag6 = true;
				num4 = 16;
				break;
			case "CasinoAmbience_Huge":
				text = "CasinoAmbience";
				flag6 = true;
				num4 = 20;
				break;
			case "GrillOperate":
				flag4 = true;
				flag9 = true;
				break;
			case "LampPostAmbience":
				num2 = 0.7f;
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "ClubMusic":
				flag6 = true;
				num4 = 16;
				break;
			case "ClubMusic_Long":
				text = "ClubMusic";
				flag6 = true;
				num4 = 16;
				break;
			case "ClubMusic_Huge":
				text = "ClubMusic";
				flag6 = true;
				num4 = 20;
				break;
			case "ComputerAmbience":
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "LaserAmbience":
				num2 = 1f;
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "TVAmbience":
				num2 = 0.7f;
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "PowerBox":
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "GeneratorAmbience":
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "OverclockedGeneratorAmbience":
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "GeneratorHiss":
				flag6 = true;
				num4 = 16;
				flag7 = true;
				flag9 = true;
				break;
			case "ParkAmbience":
				flag6 = true;
				num4 = 16;
				break;
			case "ParkAmbience_Long":
				text = "ParkAmbience";
				flag6 = true;
				num4 = 16;
				break;
			case "ParkAmbience_Huge":
				text = "ParkAmbience";
				flag6 = true;
				num4 = 20;
				break;
			case "SawBladeRun":
				num2 = 0.7f;
				flag6 = true;
				num4 = 12;
				flag7 = true;
				break;
			case "SpaAmbience":
				flag6 = true;
				num4 = 16;
				break;
			case "SpaAmbience_Long":
				text = "SpaAmbience";
				flag6 = true;
				num4 = 16;
				break;
			case "SpaAmbience_Huge":
				text = "SpaAmbience";
				flag6 = true;
				num4 = 20;
				break;
			case "FloorTrap":
				flag9 = true;
				break;
			case "GasConstant":
				flag6 = true;
				num4 = 18;
				flag7 = true;
				break;
			case "GasSpawn":
				flag9 = true;
				break;
			case "MovieScreen":
				flag6 = true;
				num4 = 12;
				break;
			case "HighVolume":
				flag9 = true;
				break;
			case "InstallMalware":
				flag4 = true;
				flag9 = true;
				break;
			case "JumpIntoWater":
				text = this.gc.Choose<string>("JumpIntoWater", "JumpIntoWater2", new string[] { "JumpIntoWater3" });
				break;
			case "KillerPlantSnap":
				text = this.gc.Choose<string>("KillerPlantSnap", "KillerPlantSnap2", new string[0]);
				break;
			case "MakeOffering":
				flag4 = true;
				flag9 = true;
				break;
			case "MineCart":
				num2 = 0.6f;
				flag6 = true;
				num4 = 24;
				flag7 = true;
				break;
			case "Train":
				num2 = 3f;
				flag6 = true;
				num4 = 28;
				flag7 = true;
				break;
			case "PolluteWater":
				flag9 = true;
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
			case "RadiationBlast":
				flag3 = true;
				break;
			case "StatusEffectShift":
				flag3 = true;
				break;
			case "LockdownWallUp":
				flag3 = true;
				break;
			case "LockdownWallDown":
				flag3 = true;
				break;
			case "RobotWalk":
				flag6 = true;
				num4 = 18;
				flag7 = true;
				break;
			case "CopBotDetect":
				flag9 = true;
				break;
			case "SatelliteAdjust":
				flag4 = true;
				flag9 = true;
				break;
			case "SatelliteBroadcast":
				flag4 = true;
				flag9 = true;
				break;
			case "SecurityCamSpot":
				flag9 = true;
				break;
			case "SecurityShutdown":
				flag4 = true;
				flag9 = true;
				break;
			case "SpinRecordSuccess":
				flag4 = true;
				flag9 = true;
				break;
			case "SpinRecordFail":
				flag4 = true;
				flag9 = true;
				break;
			case "SpitMeat":
				num2 = 0.5f;
				num4 = 16;
				flag9 = true;
				break;
			case "TripLaser":
				flag4 = true;
				flag9 = true;
				break;
			case "TripLaser2":
				flag4 = true;
				flag9 = true;
				break;
			case "RapOnWindow":
				num3 = 0.35f;
				flag9 = true;
				break;
			case "ToiletTeleportIn":
				flag9 = true;
				break;
			case "ToiletTeleportOut":
				flag9 = true;
				break;
			case "ToiletPurge":
				flag9 = true;
				break;
			case "Boombox":
				text = this.gc.Choose<string>("Boombox1", "Boombox2", new string[0]);
				num4 = 18;
				flag6 = true;
				break;
			case "BadMusic1":
				flag6 = true;
				break;
			case "BadMusic2":
				flag6 = true;
				break;
			case "Jukebox":
				text = this.gc.Choose<string>("Boombox1", "Boombox2", new string[0]);
				flag6 = true;
				break;
			case "ExplodeMonkeyBarrel":
				flag9 = true;
				break;
			case "FireworksLoop":
				num2 = 0.8f;
				num4 = 18;
				flag6 = true;
				break;
			case "UseFireworks":
				num2 = 0.8f;
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "Spawn":
				text = "Teleport";
				if (playfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent = (Agent)playfieldObject;
					if (agent.isPlayer > 0 && agent.localPlayer)
					{
						flag3 = true;
					}
				}
				flag4 = true;
				break;
			case "SpawnOnClients":
				text = "Teleport";
				if (playfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent2 = (Agent)playfieldObject;
					if (agent2.isPlayer > 0 && agent2.localPlayer)
					{
						flag3 = true;
					}
				}
				flag9 = true;
				flag4 = true;
				break;
			case "GhostGibberFire":
				flag5 = true;
				flag7 = true;
				text2 = "GhostGibberLoop";
				break;
			case "GhostGibberLoop":
				flag7 = true;
				text3 = "GhostGibberEnd";
				flag6 = true;
				break;
			case "GhostGibberEnd":
				flag5 = true;
				flag7 = true;
				break;
			case "ResearchGunFire":
				flag5 = true;
				flag7 = true;
				text2 = "ResearchGunLoop";
				break;
			case "ResearchGunLoop":
				flag7 = true;
				text3 = "ResearchGunEnd";
				flag6 = true;
				break;
			case "ResearchGunEnd":
				flag5 = true;
				flag7 = true;
				break;
			case "FireExtinguisherFire":
				flag5 = true;
				flag7 = true;
				text2 = "FireExtinguisherLoop";
				break;
			case "FireExtinguisherLoop":
				flag7 = true;
				text3 = "FireExtinguisherEnd";
				flag6 = true;
				break;
			case "FireExtinguisherEnd":
				flag5 = true;
				flag7 = true;
				break;
			case "WaterCannonFire":
				flag5 = true;
				flag7 = true;
				text2 = "WaterCannonLoop";
				break;
			case "WaterCannonLoop":
				flag7 = true;
				text3 = "WaterCannonEnd";
				flag6 = true;
				break;
			case "WaterCannonEnd":
				flag5 = true;
				flag7 = true;
				break;
			case "FirePersist":
				flag6 = true;
				flag5 = true;
				flag7 = true;
				num4 = 18;
				break;
			case "ObjectOnFire":
				num2 = 0.6f;
				break;
			case "FireSpewerFire":
				num2 = 1.2f;
				flag6 = true;
				flag5 = true;
				flag7 = true;
				num4 = 18;
				break;
			case "FireworksFire":
				text = this.gc.Choose<string>("FireworksFire1", "FireworksFire2", new string[] { "FireworksFire3" });
				num2 = global::UnityEngine.Random.Range(0.6f, 0.8f);
				flag2 = true;
				break;
			case "FlamethrowerFire":
				flag5 = true;
				flag7 = true;
				text2 = "FlamethrowerLoop";
				break;
			case "FlamethrowerLoop":
				flag7 = true;
				text3 = "FlamethrowerEnd";
				flag6 = true;
				break;
			case "FlamethrowerEnd":
				flag5 = true;
				flag7 = true;
				break;
			case "FreezeRayFire":
				flag2 = true;
				break;
			case "LeafBlowerFire":
				flag5 = true;
				flag7 = true;
				text2 = "LeafBlowerLoop";
				break;
			case "LeafBlowerLoop":
				flag7 = true;
				text3 = "LeafBlowerEnd";
				flag6 = true;
				break;
			case "LeafBlowerEnd":
				flag5 = true;
				flag7 = true;
				break;
			case "MachineGun1":
				num = global::UnityEngine.Random.Range(0.85f, 1f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				flag2 = true;
				break;
			case "MachineGunFire":
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				num2 = global::UnityEngine.Random.Range(0.9f, 1f);
				flag2 = true;
				break;
			case "LaserGunFire":
				text = this.gc.Choose<string>("LaserGunFire", "LaserGunFire2", new string[] { "LaserGunFire3" });
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				num2 = global::UnityEngine.Random.Range(0.8f, 0.9f);
				flag2 = true;
				break;
			case "Pistol1":
				num = global::UnityEngine.Random.Range(0.85f, 1f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				flag2 = true;
				break;
			case "PistolFire":
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				num2 = global::UnityEngine.Random.Range(0.9f, 1f);
				flag2 = true;
				break;
			case "PourOil":
				text = this.gc.Choose<string>("PourOil", "PourOil2", new string[] { "PourOil3", "PourOil4", "PourOil5" });
				flag2 = true;
				flag9 = true;
				break;
			case "RocketLauncher1":
				flag2 = true;
				break;
			case "RocketLauncherFire":
				flag2 = true;
				break;
			case "RevolverFire":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				text = this.gc.Choose<string>("RevolverFire1", "RevolverFire2", new string[] { "RevolverFire3" });
				flag2 = true;
				break;
			case "Shotgun1":
				flag2 = true;
				break;
			case "ShotgunFire":
				flag2 = true;
				break;
			case "ShrinkRayFire":
				flag2 = true;
				break;
			case "SilencedGun":
				text = this.gc.Choose<string>("SilencedGun", "SilencedGun2", new string[] { "SilencedGun3" });
				flag2 = true;
				break;
			case "SpitFireball":
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				num2 = global::UnityEngine.Random.Range(0.9f, 1f);
				flag2 = true;
				break;
			case "WaterFire":
				flag6 = true;
				flag5 = true;
				flag7 = true;
				num4 = 18;
				break;
			case "WaterBlastFire":
				flag5 = true;
				flag7 = true;
				text2 = "WaterBlastLoop";
				break;
			case "WaterBlastLoop":
				flag7 = true;
				text3 = "WaterBlastEnd";
				flag6 = true;
				break;
			case "WaterBlastEnd":
				flag5 = true;
				flag7 = true;
				break;
			case "ZombieSpitFire":
				flag2 = true;
				break;
			case "MindControlFire":
				text = this.gc.Choose<string>("MindControlFire", "MindControlFire2", new string[] { "MindControlFire3" });
				flag2 = true;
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
				flag2 = true;
				break;
			case "Whoosh1":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "Whoosh2":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "ButlerBotClean":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "AgentGib":
				flag2 = true;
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
			case "ExplodeBreakWallGlass":
				text = this.gc.Choose<string>("WallDestroyGlass", "WallDestroyGlass1", new string[] { "WallDestroyGlass2", "WallDestroyGlass3" });
				break;
			case "ExplodeBreakWallGlassBig":
				text = this.gc.Choose<string>("WallDestroyGlass", "WallDestroyGlass1", new string[] { "WallDestroyGlass2", "WallDestroyGlass3" });
				num4 = 35;
				break;
			case "ExplodeBreakWallGlassHuge":
				text = this.gc.Choose<string>("WallDestroyGlass", "WallDestroyGlass1", new string[] { "WallDestroyGlass2", "WallDestroyGlass3" });
				num4 = 60;
				break;
			case "ExplodeBreakWallGlassRidiculous":
				text = this.gc.Choose<string>("WallDestroyGlass", "WallDestroyGlass1", new string[] { "WallDestroyGlass2", "WallDestroyGlass3" });
				num4 = 100;
				break;
			case "ExplodeEMP":
				text = "ExplosionEMP";
				break;
			case "ExplodeMindControl":
				text = this.gc.Choose<string>("ExplodeMindControl", "ExplodeMindControl2", new string[] { "ExplodeMindControl3" });
				break;
			case "Stomp":
				text = this.gc.Choose<string>("Stomp", "Stomp2", new string[] { "Stomp3" });
				break;
			case "ExplodeGiant":
				flag4 = true;
				break;
			case "ExplodeWarp":
				num2 = 0.9f;
				break;
			case "IceBreak":
				flag2 = true;
				break;
			case "ManholeOpen":
				flag2 = true;
				break;
			case "MeleeWeaponBreak":
				flag9 = true;
				break;
			case "ArmorBreak":
				flag9 = true;
				break;
			case "CourierPackageBreak":
				text = "MeleeWeaponBreak";
				flag9 = true;
				break;
			case "AmmoOut":
				text = this.gc.Choose<string>("AmmoOut1", "AmmoOut2", new string[0]);
				flag9 = true;
				break;
			case "AmmoOutLaserGun":
				flag9 = true;
				break;
			case "LaserGunFireEmpty":
				flag2 = true;
				flag3 = true;
				break;
			case "BearTrapSnap":
				flag9 = true;
				break;
			case "ChargeLaunch":
				flag9 = true;
				break;
			case "FallInHole":
				flag9 = true;
				break;
			case "ItemFallInHole":
				text = this.gc.Choose<string>("ItemFallInHole", "ItemFallInHole2", new string[0]);
				break;
			case "ItemFallInHoleATM":
				text = this.gc.Choose<string>("ItemFallInHole", "ItemFallInHole2", new string[0]);
				flag2 = true;
				flag3 = true;
				break;
			case "ItemFallInHoleSmall":
				num4 = 18;
				break;
			case "Hack":
				flag9 = true;
				break;
			case "Hack2":
				flag9 = true;
				break;
			case "Hypnotize":
				flag9 = true;
				break;
			case "MindControlSuccess":
				text = this.gc.Choose<string>("MindControlSuccess", "MindControlSuccess2", new string[] { "MindControlSuccess3" });
				flag9 = true;
				break;
			case "MindControlEnd":
				flag9 = true;
				break;
			case "Paralyzer":
				flag9 = true;
				break;
			case "Slip":
				flag9 = true;
				break;
			case "ChargePrepare":
				flag6 = true;
				flag9 = true;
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
			case "Silenced":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "BulletHitWall":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "BushDestroy":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.9f, 1f);
				num3 = 0.1f;
				break;
			case "ElectroZap":
				flag9 = true;
				text = this.gc.Choose<string>("ElectroZap", "ElectroZap2", new string[0]);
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
			case "Singe":
				flag9 = true;
				break;
			case "ItemHitItem":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "LungePrepare":
				flag9 = true;
				break;
			case "ProtectiveShell":
				text = "LungePrepare";
				flag6 = true;
				flag9 = true;
				break;
			case "ZombieSpitCharge":
				flag9 = true;
				break;
			case "LungeSwing":
				text = this.gc.Choose<string>("LungeSwing", "LungeSwing2", new string[0]);
				flag9 = true;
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
			case "MeleeHitAgentSmallClients":
				flag9 = true;
				text = this.gc.Choose<string>("MeleeHitAgentSmall", "MeleeHitAgentSmall2", new string[] { "MeleeHitAgentSmall3" });
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitAgentLarge":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitAgentCutSmall":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "MeleeHitAgentCutSmallClients":
				text = "MeleeHitAgentCutSmall";
				flag9 = true;
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "SawBladeHit":
				text = this.gc.Choose<string>("SawBladeHit", "SawBladeHit2", new string[0]);
				flag9 = true;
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
			case "TrainHitAgent":
				text = "MeleeHitAgentLarge";
				flag9 = true;
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "TrainHitItem":
				text = "BulletHitWall";
				flag9 = true;
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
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
			case "WaterPistolHitAgent":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "WallDestroy":
				num3 = 0.1f;
				break;
			case "WallDestroyOnClients":
				text = "WallDestroy";
				flag9 = true;
				num3 = 0.1f;
				break;
			case "WallDestroyGlass":
				text = this.gc.Choose<string>("WallDestroyGlass", "WallDestroyGlass1", new string[] { "WallDestroyGlass2", "WallDestroyGlass3" });
				num3 = 0.1f;
				break;
			case "WallDestroyGlassOnClients":
				text = this.gc.Choose<string>("WallDestroyGlass", "WallDestroyGlass1", new string[] { "WallDestroyGlass2", "WallDestroyGlass3" });
				flag9 = true;
				num3 = 0.1f;
				break;
			case "WaterHit":
				num = global::UnityEngine.Random.Range(0.85f, 1.15f);
				num2 = global::UnityEngine.Random.Range(0.8f, 1f);
				break;
			case "WindowDamage":
				flag9 = true;
				break;
			case "ChargeIntoSolidWall":
				flag9 = true;
				break;
			case "Bite":
				text = "UseFood";
				break;
			case "BiteCannibal":
			{
				text = this.gc.Choose<string>("BiteCannibal", "BiteCannibal2", new string[] { "BiteCannibal3" });
				flag9 = true;
				Agent agent3 = (Agent)playfieldObject;
				agent3.cannibalizedAmount++;
				break;
			}
			case "BloodSuck":
			{
				flag9 = true;
				Agent agent4 = (Agent)playfieldObject;
				agent4.bloodTaken += 4;
				break;
			}
			case "BeginCombine":
				flag2 = true;
				flag4 = true;
				break;
			case "CombineItem":
				flag2 = true;
				flag4 = true;
				break;
			case "DropItem":
				flag9 = true;
				flag2 = true;
				flag4 = true;
				break;
			case "EquipArmor":
				flag2 = true;
				flag4 = true;
				break;
			case "EquipWeapon":
				flag2 = true;
				flag4 = true;
				break;
			case "GoInvisible":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "Grill":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "Heal":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "LoseStatusEffect":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "Recharge":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "SelectItem":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag2 = true;
				flag4 = true;
				break;
			case "TakeMoney":
				num = global::UnityEngine.Random.Range(0.9f, 1f);
				flag2 = true;
				flag4 = true;
				break;
			case "UseItemTeleporter":
				text = this.gc.Choose<string>("UseItemTeleporter", "UseItemTeleporter2", new string[] { "UseItemTeleporter3" });
				flag2 = true;
				flag4 = true;
				break;
			case "UseBlindenizer":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseBooUrn":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseCigarettes":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseCocaine":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseCologne":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseDeliveryApp":
				num2 = 0.8f;
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "DeliverPackage":
				num2 = 0.8f;
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseDrink":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseEarwarpWhistle":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseExplosiveStimulator":
				num2 = 0.7f;
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseFood":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "OilChangeHealth":
				text = "UseDrink";
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseMemoryEraser":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseNecronomicon":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseSyringe":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "UseCigaretteLighter":
				flag9 = true;
				break;
			case "UseWalkieTalkie":
				num2 = 0.8f;
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "WithdrawalStart":
				flag2 = true;
				flag4 = true;
				break;
			case "WithdrawalDamage":
				num2 = 0.6f;
				flag2 = true;
				flag4 = true;
				break;
			case "Poisoned":
				flag2 = true;
				flag4 = true;
				break;
			case "PoisonDamage":
				num2 = 0.6f;
				flag2 = true;
				flag4 = true;
				break;
			case "ATMDeposit":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "BuyItem":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "BuyUnlock":
				flag2 = true;
				flag4 = true;
				break;
			case "Operating":
				flag4 = true;
				flag9 = true;
				break;
			case "OperatingArrest":
				flag4 = true;
				flag9 = true;
				break;
			case "OperatingElectronicsSuccess":
				flag4 = true;
				flag9 = true;
				break;
			case "ThrowMoneyInWell":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "RefillWaterCannon":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "Win":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "Fail":
				flag2 = true;
				flag4 = true;
				flag9 = true;
				break;
			case "Rimshot":
				flag4 = true;
				break;
			case "SlideWhistle":
				flag4 = true;
				break;
			case "ChatAnnouncement":
				text = "DialogueTextCrawl1";
				flag2 = true;
				flag3 = true;
				break;
			case "ChatMessage":
				text = "DialogueTextCrawl1";
				flag2 = true;
				flag3 = true;
				break;
			case "ChatCommand":
				text = "DialogueTextCrawl1";
				flag2 = true;
				flag3 = true;
				break;
			case "CantDo":
				flag2 = true;
				flag3 = true;
				break;
			case "Success":
				num2 = 0.75f;
				flag2 = true;
				flag3 = true;
				break;
			case "CloseMenu":
				flag2 = true;
				flag3 = true;
				break;
			case "Countdown":
				num2 = 0.7f;
				flag3 = true;
				flag2 = true;
				break;
			case "CountdownEnd":
				num2 = 0.7f;
				flag3 = true;
				flag2 = true;
				break;
			case "DialogueTextCrawl":
				text = "DialogueTextCrawl6";
				num2 = 0.5f;
				flag3 = true;
				break;
			case "HideInterface":
				flag2 = true;
				flag3 = true;
				break;
			case "LevelUp":
				flag4 = true;
				flag9 = true;
				break;
			case "LevelWarning":
				flag3 = true;
				break;
			case "AddTrait":
				flag3 = true;
				break;
			case "ChooseDisaster":
				flag3 = true;
				break;
			case "ChooseReward":
				flag3 = true;
				break;
			case "MenuMove":
				flag2 = true;
				flag3 = true;
				break;
			case "ClickButtonMenu":
				text = "ClickButton";
				flag2 = true;
				flag3 = true;
				break;
			case "PickUp":
				text = this.gc.Choose<string>("PickUp1", "PickUp2", new string[] { "PickUp3" });
				flag2 = true;
				flag3 = true;
				break;
			case "ShowInterface":
				flag2 = true;
				flag3 = true;
				break;
			case "OpenMenu":
				flag2 = true;
				flag3 = true;
				break;
			case "SelectCharacter":
				flag3 = true;
				break;
			case "SelectCharacter2":
				flag3 = true;
				break;
			case "SelectCharacter3":
				flag3 = true;
				break;
			case "SelectCharacter4":
				flag3 = true;
				break;
			case "SplitScreenSwitch":
				flag2 = true;
				flag3 = true;
				break;
			case "QuestComplete":
				flag2 = true;
				flag3 = true;
				flag9 = true;
				break;
			case "QuestCompleteBig":
				flag2 = true;
				flag3 = true;
				flag9 = false;
				break;
			case "QuestAccept":
				flag2 = true;
				flag3 = true;
				flag9 = true;
				break;
			case "QuestFail":
				flag2 = true;
				flag3 = true;
				flag5 = true;
				flag9 = true;
				break;
			case "BigUnlock":
				flag2 = true;
				flag3 = true;
				break;
			case "FloorClear":
				flag2 = true;
				flag3 = true;
				flag9 = false;
				break;
			case "LevelIntro":
				flag2 = true;
				flag3 = true;
				flag9 = false;
				break;
			case "AgentArrest":
				flag4 = true;
				flag9 = true;
				break;
			case "AgentEnslave":
				flag4 = true;
				flag9 = true;
				break;
			case "AgentDie":
				text = this.gc.Choose<string>("AgentDie", "AgentDie1", new string[] { "AgentDie2", "AgentDie3" });
				break;
			case "PlayerDeath":
				flag4 = true;
				break;
			case "AgentAlert":
				flag4 = true;
				flag7 = true;
				break;
			case "AgentAnnoyed":
				flag4 = true;
				flag7 = true;
				flag9 = true;
				break;
			case "AgentFlee":
				flag4 = true;
				flag7 = true;
				break;
			case "AgentGiant":
				text = this.gc.Choose<string>("AgentGiant1", "AgentGiant2", new string[] { "AgentGiant3" });
				flag4 = true;
				break;
			case "AgentInvestigate":
				text = this.gc.Choose<string>("AgentInvestigate", "AgentInvestigate2", new string[] { "AgentInvestigate3" });
				flag4 = true;
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag7 = true;
				break;
			case "AgentJoin":
				text = this.gc.Choose<string>("AgentJoin", "AgentJoin2", new string[] { "AgentJoin3" });
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag4 = true;
				flag7 = true;
				break;
			case "AgentJoke":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag4 = true;
				flag7 = true;
				flag9 = true;
				break;
			case "AgentKnockOut":
				text = this.gc.Choose<string>("AgentKnockOut", "AgentKnockOut2", new string[] { "AgentKnockOut3" });
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag4 = true;
				break;
			case "AgentLaugh":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag4 = true;
				flag7 = true;
				flag9 = true;
				break;
			case "AgentOK":
				text = this.gc.Choose<string>("AgentOK", "AgentOK2", new string[0]);
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag4 = true;
				flag7 = true;
				flag9 = true;
				break;
			case "AgentRevive":
				flag4 = true;
				break;
			case "AgentReviveZombie":
				flag4 = true;
				break;
			case "AgentRuckus":
				text = this.gc.Choose<string>("AgentRuckus", "AgentRuckus2", new string[] { "AgentRuckus3" });
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag4 = true;
				flag7 = true;
				break;
			case "AgentShrink":
				flag4 = true;
				break;
			case "AgentTalk":
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				text = this.gc.Choose<string>("AgentTalk", "AgentTalk2", new string[] { "AgentTalk3", "AgentTalk4", "AgentTalk5" });
				flag4 = true;
				flag5 = true;
				flag7 = true;
				break;
			case "ChloroformAgent":
				text = this.gc.Choose<string>("ChloroformAgent", "ChloroformAgent2", new string[0]);
				num = global::UnityEngine.Random.Range(0.95f, 1.05f);
				flag4 = true;
				flag9 = true;
				break;
			case "Dizzy":
				flag4 = true;
				break;
			case "TitleScreenLogo":
				flag3 = true;
				break;
			case "Intro_Whoosh":
				flag4 = true;
				break;
			case "Intro_Hit":
				flag4 = true;
				break;
			case "SpeechEnding":
				flag4 = true;
				flag8 = true;
				break;
			}
			float num6 = num2;
			if (this.gc.debugMode)
			{
				num2 *= 0.8f;
			}
			else if (flag8)
			{
				num2 *= this.gc.musicVolume / 100f;
			}
			else
			{
				num2 *= this.gc.SFXVolume / 100f;
			}
			num2 = Mathf.Pow(num2, 2f);
			if (this.gc.multiplayerMode && flag9 && !dontPlayOnClients)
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
			bool flag10 = false;
			if (num4 != 25 && playfieldObject != null)
			{
				flag10 = true;
			}
			bool flag11 = false;
			for (int j = 0; j < this.soundList.Count; j++)
			{
				if (this.soundList[j] == clipName)
				{
					flag11 = true;
					break;
				}
			}
			bool flag12 = true;
			if ((!flag11 && flag12) || flag10)
			{
				bool flag13 = true;
				bool flag14 = false;
				for (int k = 0; k < this.soundsPlaying.Count; k++)
				{
					if (this.soundsPlaying[k] == clipName)
					{
						flag14 = true;
						break;
					}
				}
				if (flag5 && flag14)
				{
					for (int l = 0; l < this.gc.soundHelperList.Count; l++)
					{
						if (this.gc.soundHelperList[l].playfieldObject == playfieldObject && this.gc.soundHelperList[l].clipName == clipName && this.gc.soundHelperList[l].fadeOut == -1f)
						{
							flag13 = false;
						}
					}
				}
				if (num3 > 0f)
				{
					for (int m = 0; m < this.gc.soundHelperList.Count; m++)
					{
						if (this.gc.soundHelperList[m].playfieldObject == playfieldObject && this.gc.soundHelperList[m].clipName == clipName && this.gc.soundHelperList[m].fadeOut == -1f && this.gc.soundHelperList[m].delayBeforeOthersCanPlay > 0f)
						{
							flag13 = false;
						}
					}
				}
				if (!flag3 && this.gc.stopThreeDSounds)
				{
					flag13 = false;
				}
				if (playfieldObject == null)
				{
					flag13 = false;
				}
				if (flag13)
				{
					this.soundList.Add(clipName);
					this.soundsPlaying.Add(clipName);
					this.soundsPlayingRecently.Add(clipName);
					if (this.readInFiles)
					{
						try
						{
							this.PlayClipAt(this.audioClipDic[text], clipName, text, playfieldObject.tr.position, num, num2, num6, flag2, flag3, flag4, num3, flag6, flag7, text2, text3, num4, playfieldObject, flag8);
						}
						catch
						{
						}
					}
					else
					{
						this.PlayClipAt(this.audioClipDic[text], clipName, text, playfieldObject.tr.position, num, num2, num6, flag2, flag3, flag4, num3, flag6, flag7, text2, text3, num4, playfieldObject, flag8);
					}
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
		if (www.error == null || www.error == string.Empty)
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
		if (www.error == null || www.error == string.Empty)
		{
			AudioClip audioClip = www.GetAudioClip(true, false, AudioType.WAV);
			this.audioClipDic.Add(clipName, audioClip);
			this.audioClipList.Add(clipName);
		}
		yield break;
	}

	private IEnumerator PlayFile(string clipName, Vector3 pos, float pitch, float vol, float preSettingsVol, bool cancelSameSound, bool twoDSound, bool noSlowdown, float delayBeforeOthersCanPlay, bool looping, bool stopOnDeath, string playOnEnd, string playOnStop, int maxDistance, PlayfieldObject playfieldObject, bool musicEffect)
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
		if (www.error == null || www.error == string.Empty)
		{
			SoundHelper soundHelper = this.soundHelperPrefab.Spawn(pos);
			AudioClip myAudioClip = www.GetAudioClip(true, false, AudioType.WAV);
			soundHelper.audioSource.outputAudioMixerGroup = this.threeDSounds;
			soundHelper.audioSource.clip = myAudioClip;
			soundHelper.audioSource.Play();
			yield return new WaitForSeconds(myAudioClip.length);
			if (!soundHelper.destroying)
			{
				soundHelper.go.Recycle();
			}
		}
		yield break;
	}

	public void PlayClipAt(AudioClip clip, string clipName, string realClipName, Vector3 pos, float pitch, float vol, float preSettingsVol, bool cancelSameSound, bool twoDSound, bool noSlowdown, float delayBeforeOthersCanPlay, bool looping, bool stopOnDeath, string playOnEnd, string playOnStop, int maxDistance, PlayfieldObject playfieldObject, bool musicEffect)
	{
		if (this.gc.splitScreen)
		{
			if (this.gc.coopMode)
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
			else if (this.gc.fourPlayerMode)
			{
				Agent agent = this.gc.playerAgent;
				float num5 = Vector3.Distance(this.gc.playerAgent.tr.position, pos);
				float num6 = num5;
				float num7 = Vector3.Distance(this.gc.playerAgent2.tr.position, pos);
				if (num7 < num6)
				{
					num6 = num7;
					agent = this.gc.playerAgent2;
				}
				float num8 = Vector3.Distance(this.gc.playerAgent3.tr.position, pos);
				if (num8 < num6)
				{
					num6 = num8;
					agent = this.gc.playerAgent3;
				}
				float num9 = Vector3.Distance(this.gc.playerAgent4.tr.position, pos);
				if (num9 < num6)
				{
					num6 = num9;
					agent = this.gc.playerAgent4;
				}
				if (num6 < num5)
				{
					float num10 = pos.x - agent.tr.position.x;
					float num11 = pos.y - agent.tr.position.y;
					pos = new Vector3(this.gc.playerAgent.tr.position.x + num10, this.gc.playerAgent.tr.position.y + num11, 0f);
				}
			}
		}
		SoundHelper soundHelper = this.soundHelperPrefab.Spawn(pos);
		soundHelper.DoEnable();
		soundHelper.audioSource.clip = clip;
		soundHelper.originalPitch = pitch;
		soundHelper.twoDSound = twoDSound;
		soundHelper.noSlowdown = noSlowdown;
		soundHelper.clipName = clipName;
		soundHelper.realClipName = realClipName;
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
		if (!twoDSound && !noSlowdown && Time.timeScale > 0f && Time.timeScale < 0.8f)
		{
			pitch *= Time.timeScale;
		}
		soundHelper.audioSource.pitch = pitch;
		soundHelper.audioSource.volume = vol;
		soundHelper.originalVol = vol;
		soundHelper.preSettingsVol = preSettingsVol;
		soundHelper.musicEffect = musicEffect;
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
			base.StartCoroutine(this.PlayClipAt2(soundHelper));
		}
	}

	private IEnumerator PlayClipAt2(SoundHelper soundHelper)
	{
		while (soundHelper.audioSource.isPlaying)
		{
			yield return null;
		}
		if (!soundHelper.destroying)
		{
			soundHelper.gameObject.Recycle();
		}
		yield break;
	}

	public void AudioHandlerLateUpdate()
	{
		this.soundList.Clear();
		this.preventPlaying.Clear();
	}
}
