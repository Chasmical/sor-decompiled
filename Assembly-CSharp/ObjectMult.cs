using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Crosstales.BWF;
using Light2D;
using Steamworks;
using Unity;
using UnityEngine;
using UnityEngine.Networking;

public class ObjectMult : ObjectMultPlayfield
{
	[SyncVar]
	public ulong intsPack;

	[SyncVar]
	public ulong intsPack5;

	[SyncVar]
	public uint boolsPack2;

	[SyncVar]
	public string objectName;

	[SyncVar]
	public string startingChunkRealDescription;

	[SyncVar]
	public Vector2 startingPosition;

	[SyncVar]
	public ulong intsPack2;

	[SyncVar]
	public ulong intsPack3;

	[SyncVar]
	public ulong intsPack4;

	[SyncVar]
	public ulong intsPack6;

	[SyncVar]
	public uint boolsPack;

	[SyncVar]
	public string equippedWeapon;

	[SyncVar]
	public NetworkInstanceId employerID;

	[SyncVar]
	public NetworkInstanceId followingID;

	[SyncVar]
	public NetworkInstanceId opponentID;

	[SyncVar]
	public string randomSeedLetter;

	[SyncVar]
	public int randomSeedNum;

	[SyncVar]
	public string serverVersion;

	[SyncVar]
	public Vector2 multPos;

	[SyncVar]
	public string gameCode;

	[SyncVar]
	public string bigQuestTarget1;

	[SyncVar]
	public string bigQuestTarget2;

	[SyncVar]
	public string originalName;

	[SyncVar]
	public string playerUniqueID;

	[SyncVar]
	public string agentName;

	[SyncVar]
	public NetworkInstanceId assignedObjectRealID;

	[SyncVar]
	public int currentHealth;

	[SyncVar]
	public string bodyType;

	[SyncVar]
	public string realName;

	[SyncVar]
	public int playerUniqueNum;

	[SyncVar]
	public int bigQuestObjectCount;

	public NetworkInstanceId previousEmployerID;

	public NetworkInstanceId previousFollowingID;

	public NetworkInstanceId previousOpponentID;

	public int previousOwnerID;

	public bool previousGhost;

	public bool previousFrozen;

	public bool previousBurnt;

	public bool previousShrunk;

	public jobType previousJob;

	public int previousPrisoner;

	public string previousQuestStatus1;

	public string previousQuestStatus2;

	public string previousQuestStatus3;

	public string previousQuestStatus4;

	public bool previousDiminutive;

	public bool previousShirtless;

	public bool previousPantsless;

	public bool previousKnockedOut;

	public bool previousArrested;

	public bool previousChargingSpecialLunge;

	public bool chargingSpecialLunge;

	public bool previousChargingSpecialCharge;

	public bool chargingSpecialCharge;

	public Agent gettingBitByAgent;

	public Agent mindControlOpponent;

	public bool previousTripped;

	public bool previousJumped;

	public bool previousFellInHole;

	public float previousHealth;

	public float previousHealthMax;

	public bool previousHidden;

	public bool previousNetworkTransformOff;

	public bool retrievedLoadLevelStuff;

	public bool gotReadyForObjects;

	public bool gotPlayerReady;

	public bool gotLoadLevelStuff3;

	public bool gotLoadLevelStuff4;

	public bool gotLoadLevelStuff5;

	public bool completedRebuildChangedObjectsOverTime;

	public int provideRotationCount;

	private Coroutine operatingFailSafe;

	private InvItem endOfFrameWeapon;

	private InvItem endOfFrameArmor;

	private InvItem endOfFrameArmorHead;

	private bool equipSfx;

	private bool destroyingWallsEndOfFrame;

	private bool destroyingWallsBurntDown;

	private bool destroyingWallsMakeNoise;

	private float timeDestroyingWallsEndOfFrame;

	private Agent destroyingWallsAgentBody;

	private List<Vector2> destroyingWallsPos = new List<Vector2>();

	private List<Vector2> destroyingWallsObjectPos = new List<Vector2>();

	private List<CSteamID> steamFriendList = new List<CSteamID>();

	private bool gotGameState;

	public bool setupRetrieveLoadLevelStuff3;

	public bool setupRetrieveLoadLevelStuff4;

	private int totalQuests;

	private int questsRetrieved;

	private int questsRetrievedStarting;

	public bool gotAllQuests;

	private bool[] retrievedQuestGiver;

	private bool[] retrievedQuestEnder;

	private bool[] retrievedQuestTarget1;

	private bool[] retrievedQuestTarget2;

	private bool[] retrievedQuestTarget3;

	private bool startedWaitForEveryoneToFinishLevelTimeout;

	public bool finishedLevelAll;

	public bool waitingForClientCharacterSelection;

	public List<Agent> pauseEndLevelCountdowns = new List<Agent>();

	public string firstCharacter;

	public bool doingFinalCheckBeforeSceneChange;

	private bool waitingForEveryoneToDie;

	public bool allDead;

	public string setNewChar1;

	public string setNewChar2;

	public string setNewChar3;

	public string setNewChar4;

	private int timeLimitForPing = 30;

	public bool didSetRelPlayer2;

	public bool didSetRelPlayer3;

	public bool didSetRelPlayer4;

	private static int kCmdCmdProvideWalkingToServer = -1245200475;

	private static int kCmdCmdProvideRotationToServer;

	private static int kCmdCmdProvideInfluenceAngleToServer;

	private static int kCmdCmdAttackMeleeObject;

	private static int kCmdCmdNPCAttackMeleeObject;

	private static int kRpcRpcAttackMeleeObject;

	private static int kCmdCmdAttackMeleePos;

	private static int kCmdCmdNPCAttackMeleePos;

	private static int kRpcRpcAttackMeleePos;

	private static int kCmdCmdAttackProjectileObject;

	private static int kCmdCmdAttackProjectileObjectNPC;

	private static int kRpcRpcAttackProjectileObject;

	private static int kCmdCmdAttackProjectilePos;

	private static int kCmdCmdNPCAttackProjectilePos;

	private static int kCmdCmdNPCAttackProjectilePosMore;

	private static int kRpcRpcAttackProjectilePos;

	private static int kRpcRpcStartedFireGhostBlaster;

	private static int kCmdCmdAttackProjectilePosMore;

	private static int kRpcRpcAttackProjectilePosMore;

	private static int kCmdCmdStopHoldAttack;

	private static int kRpcRpcStopHoldAttack;

	private static int kCmdCmdSendHoldAttackAimPoint;

	private static int kRpcRpcSendHoldAttackAimPoint;

	private static int kRpcRpcThrowItemAtObject;

	private static int kRpcRpcThrowItemAtPos;

	private static int kCmdCmdThrowItem;

	private static int kCmdCmdNPCThrowItem;

	private static int kCmdCmdMeleeHitAgent;

	private static int kCmdCmdMeleeHitAgentNPC;

	private static int kCmdCmdMeleeHitMelee;

	private static int kCmdCmdMeleeHitMeleeNPC;

	private static int kCmdCmdMeleeHitObjectReal;

	private static int kCmdCmdMeleeHitObjectRealNPC;

	private static int kCmdCmdMeleeHitItem;

	private static int kCmdCmdMeleeHitItemNPC;

	private static int kCmdCmdMeleeHitWall;

	private static int kCmdCmdMeleeHitWallNPC;

	private static int kRpcRpcMeleeHitObjectFake;

	private static int kCmdCmdMeleeHitAftermath;

	private static int kRpcRpcMeleeHitAftermath;

	private static int kCmdCmdBulletHitAgent;

	private static int kCmdCmdBulletHitAgentNPC;

	private static int kCmdCmdBulletHitAgentTickEnd;

	private static int kCmdCmdBulletHitAgentTickEndNPC;

	private static int kCmdCmdBulletHitObjectReal;

	private static int kCmdCmdBulletHitObjectRealNPC;

	private static int kCmdCmdBulletHitItem;

	private static int kCmdCmdBulletHitItemNPC;

	private static int kCmdCmdBulletHitFire;

	private static int kCmdCmdBulletHitFireNPC;

	private static int kCmdCmdBulletHitWall;

	private static int kCmdCmdAgentTouchAgent;

	private static int kCmdCmdAgentTouchAgent2;

	private static int kCmdCmdAgentTouchAgent3;

	private static int kCmdCmdDestroyObjectSimple;

	private static int kRpcRpcDestroyObjectSimple;

	private static int kCmdCmdDestroyHoistingObject;

	private static int kRpcRpcStopBushShaking;

	private static int kCmdCmdAgentJump;

	private static int kCmdCmdAgentJumpBattle;

	private static int kRpcRpcAgentJump;

	private static int kCmdCmdGoUnderwater;

	private static int kCmdCmdLandOnLand;

	private static int kCmdCmdKnockBack;

	private static int kRpcRpcKnockBack;

	private static int kRpcRpcTurnOffLights;

	private static int kCmdCmdInteract;

	private static int kCmdCmdInteractSimpleObject;

	private static int kCmdCmdInteractFar;

	private static int kCmdCmdStopInteract;

	private static int kCmdCmdStopInteractSimpleObject;

	private static int kRpcRpcInteractSuccess;

	private static int kRpcRpcStopInteract;

	private static int kRpcRpcInteractSuccessSimpleObject;

	private static int kCmdCmdBecomeHidden;

	private static int kRpcRpcBecomeHidden;

	private static int kCmdCmdBecomeNotHidden;

	private static int kRpcRpcInteractSuccessLoadItemsFromChest;

	private static int kRpcRpcInteractSuccessLoadItemsFromInventory;

	private static int kRpcRpcInteractSuccessLoadItemsFromChestAndInventory;

	private static int kRpcRpcInteractFail;

	private static int kCmdCmdNPCPickUp;

	private static int kRpcRpcInteractFar;

	private static int kCmdCmdStartOperating;

	private static int kCmdCmdStopOperating;

	private static int kRpcRpcObjectActionAll;

	private static int kCmdCmdObjectAction;

	private static int kRpcRpcObjectAction;

	private static int kCmdCmdObjectActionExtraString;

	private static int kRpcRpcObjectActionExtraString;

	private static int kCmdCmdObjectActionExtraFloat;

	private static int kRpcRpcObjectActionExtraFloat;

	private static int kRpcRpcObjectActionExtraFloatAndString;

	private static int kCmdCmdObjectActionExtraObjectID;

	private static int kRpcRpcObjectActionExtraObjectID;

	private static int kRpcRpcObjectActionExtraObjectIDAndFloat;

	private static int kCmdCmdSpecialAbility;

	private static int kRpcRpcStopSpecialAbility;

	private static int kRpcRpcSpecialAbility;

	private static int kCmdCmdEnslaveAnnoy;

	private static int kCmdCmdClientUseItem;

	private static int kCmdCmdGiveFollowersHealth;

	private static int kRpcRpcItemFunction;

	private static int kCmdCmdAgentGoHere;

	private static int kCmdCmdAgentAttack;

	private static int kTargetRpcTargetRetrieveAllSlaveOwners;

	private static int kRpcRpcChangeSlaveOwners;

	private static int kCmdCmdTakeItemFromChest;

	private static int kRpcRpcTakeItemFromChest;

	private static int kRpcRpcMakeChestNonInteractable;

	private static int kCmdCmdTakeItemFromShop;

	private static int kRpcRpcTakeItemFromShop;

	private static int kCmdCmdTakeItemFromAgent;

	private static int kRpcRpcTakeItemFromAgent;

	private static int kCmdCmdSpawnExplosion;

	private static int kRpcRpcSpawnExplosion;

	private static int kCmdCmdExplosionHitObject;

	private static int kCmdCmdExplosionHitObject2;

	private static int kCmdCmdFireAddTimesDamaged;

	private static int kCmdCmdDestroyFire;

	private static int kCmdCmdSpawnFire;

	private static int kCmdCmdSpawnFireSimple;

	private static int kCmdCmdSpawnGas;

	private static int kRpcRpcSpawnParticleEffect;

	private static int kRpcRpcDestroyQuestMarker;

	private static int kCmdCmdMakeNonFunctional;

	private static int kCmdCmdDestroyItemFromClient;

	private static int kRpcRpcSubtractFromItemCount;

	private static int kCmdCmdAddItemsPlayerStart;

	private static int kCmdCmdAddTraitsPlayerStart;

	private static int kCmdCmdAddItem;

	private static int kRpcRpcAddItem;

	private static int kCmdCmdGiveItem;

	private static int kCmdCmdTakeItemFromPlayer;

	private static int kCmdCmdTakeItemFromPlayerFail;

	private static int kRpcRpcTakeItemFromPlayer;

	private static int kCmdCmdDropItem;

	private static int kCmdCmdSpillItem;

	private static int kCmdCmdSpillMultipleItems;

	private static int kCmdCmdDestroyInvItem;

	private static int kRpcRpcDestroyInvItem;

	private static int kCmdCmdDestroyInvItemByName;

	private static int kRpcRpcDestroyInvItemByName;

	private static int kCmdCmdDepleteMelee;

	private static int kCmdCmdEquipItem;

	private static int kRpcRpcEquipItem;

	private static int kCmdCmdEquipItemWithContent;

	private static int kRpcRpcEquipItemWithContent;

	private static int kCmdCmdEquipTossItem;

	private static int kRpcRpcEquipTossItem;

	private static int kCmdCmdUnequipArmor;

	private static int kRpcRpcUnequipArmor;

	private static int kCmdCmdUnequipArmorHead;

	private static int kRpcRpcUnequipArmorHead;

	private static int kRpcRpcIdentifySyringe;

	private static int kCmdCmdHideGun;

	private static int kRpcRpcHideGun;

	private static int kRpcRpcFillWaterPistol;

	private static int kRpcRpcDestroyExtraLight;

	private static int kRpcRpcSetStrength;

	private static int kCmdCmdSetStrength;

	private static int kRpcRpcSetStrengthBackup;

	private static int kCmdCmdSetStrengthBackup;

	private static int kRpcRpcSetAccuracy;

	private static int kCmdCmdSetAccuracy;

	private static int kRpcRpcSetAccuracyBackup;

	private static int kCmdCmdSetAccuracyBackup;

	private static int kRpcRpcSetEndurance;

	private static int kCmdCmdSetEndurance;

	private static int kRpcRpcSetEnduranceBackup;

	private static int kCmdCmdSetEnduranceBackup;

	private static int kRpcRpcSetSpeed;

	private static int kCmdCmdSetSpeed;

	private static int kRpcRpcSetSpeedBackup;

	private static int kCmdCmdSetSpeedBackup;

	private static int kCmdCmdChangeHealth;

	private static int kCmdCmdChangeHealthNPC;

	private static int kCmdCmdChangePlayerHealthBar;

	private static int kRpcRpcChangePlayerHealthBar;

	private static int kRpcRpcChangeHealth;

	private static int kRpcRpcChangeHealthFromServer;

	private static int kCmdCmdChangeHealthMax;

	private static int kRpcRpcChangeHealthMax;

	private static int kCmdCmdDamageObject;

	private static int kCmdCmdDamageObjectNPC;

	private static int kCmdCmdDamageSimpleObject;

	private static int kRpcRpcDamageSimpleObject;

	private static int kCmdCmdAddSpecialAbility;

	private static int kCmdCmdAddTrait;

	private static int kRpcRpcAddTrait;

	private static int kCmdCmdRemoveTrait;

	private static int kRpcRpcRemoveTrait;

	private static int kCmdCmdRetrieveTraits;

	private static int kTargetRpcTargetRetrieveTraits;

	private static int kCmdCmdAddStatusEffect;

	private static int kCmdCmdAddStatusEffectNPC;

	private static int kRpcRpcAddStatusEffect;

	private static int kRpcRpcAddStatusEffectSpecial;

	private static int kCmdCmdRemoveStatusEffect;

	private static int kRpcRpcRemoveStatusEffect;

	private static int kCmdCmdBecomeSuperSpecial;

	private static int kCmdCmdSetSuperSpecial;

	private static int kRpcRpcAddShakedownPerson;

	private static int kRpcRpcRemoveShakedownPerson;

	private static int kCmdCmdEnterBox;

	private static int kRpcRpcEnterBox;

	private static int kCmdCmdExitBox;

	private static int kRpcRpcExitBox;

	private static int kCmdCmdTeleport;

	private static int kCmdCmdTeleportEffects;

	private static int kRpcRpcTeleportEffects;

	private static int kCmdCmdTeleportReturnEffects;

	private static int kRpcRpcTeleportReturnEffects;

	private static int kRpcRpcTeleportToLocation;

	private static int kCmdCmdGib;

	private static int kRpcRpcGib;

	private static int kCmdCmdDisappearEndOfLevel;

	private static int kCmdCmdDisappear;

	private static int kCmdCmdDisappearNoDead;

	private static int kRpcRpcDisappear;

	private static int kRpcRpcDisappearNoDead;

	private static int kRpcRpcDisappearWarZoneSpecial;

	private static int kCmdCmdMechDisappear;

	private static int kCmdCmdSetupDeath;

	private static int kCmdCmdSetupDeathNPC;

	private static int kRpcRpcSetupDeath;

	private static int kCmdCmdDieAfterKnockout;

	private static int kCmdCmdRespawnAsGhost;

	private static int kRpcRpcRespawnAsGhost;

	private static int kCmdCmdReturnFromGhost;

	private static int kCmdCmdReturnFromGhost2;

	private static int kRpcRpcReturnFromGhost;

	private static int kCmdCmdResurrectFromKnockout;

	private static int kRpcRpcResurrectFromKnockout;

	private static int kCmdCmdResurrect;

	private static int kRpcRpcResurrect;

	private static int kCmdCmdFellInHole;

	private static int kRpcRpcFellInHole;

	private static int kRpcRpcFellInHoleReturnNPC;

	private static int kCmdCmdFreeSlave;

	private static int kCmdCmdRetrieveUsedChunks;

	private static int kTargetRpcTargetRetrieveUsedChunks;

	private static int kCmdCmdDestroyWall;

	private static int kRpcRpcDestroyWall;

	private static int kRpcRpcSpillLiquid;

	private static int kRpcRpcSpillOoze;

	private static int kRpcRpcAgentSpillOil;

	private static int kRpcRpcDestroyWindow;

	private static int kRpcRpcSay;

	private static int kRpcRpcSayDialogue;

	private static int kCmdCmdSayDialogue;

	private static int kCmdCmdSendChatAnnouncement;

	private static int kRpcRpcSendChatAnnouncement;

	private static int kCmdCmdSendChatMessage;

	private static int kRpcRpcSendChatMessage;

	private static int kCmdCmdSendChatMessageEmote;

	private static int kRpcRpcSendChatMessageEmote;

	private static int kRpcRpcLoadedMutators;

	private static int kRpcRpcSetRel;

	private static int kCmdCmdOwnCheckPosition;

	private static int kCmdCmdOwnCheck;

	private static int kCmdCmdOwnCheckWall;

	private static int kCmdCmdOwnCheckSlaveOwners;

	private static int kCmdCmdFollowerAlert;

	private static int kCmdCmdMindControl;

	private static int kCmdCmdStopMindControl;

	private static int kRpcRpcStopMindControl;

	private static int kCmdCmdStopAgentsUnderMindControl;

	private static int kRpcRpcSetGangMugging;

	private static int kRpcRpcSetGangMuggingOff;

	private static int kRpcRpcSetCopBotAccosting;

	private static int kRpcRpcSetCopBotAccostingOff;

	private static int kCmdCmdSpawnNoise;

	private static int kCmdCmdSpawnAgent;

	private static int kCmdCmdSpawnAssassins;

	private static int kCmdCmdPlayObjectAnim;

	private static int kRpcRpcPlayObjectAnim;

	private static int kCmdCmdAgentFlash;

	private static int kRpcRpcAgentFlash;

	private static int kCmdCmdScreenEffect;

	private static int kRpcRpcScreenEffect;

	private static int kRpcRpcChangeLakeColor;

	private static int kRpcRpcChangeLakeColor2;

	private static int kCmdCmdRetrieveLoadLevelStuff;

	private static int kTargetRpcTargetRetrieveLoadLevelStuff;

	private static int kCmdCmdRetrieveLoadLevelStuff3;

	private static int kTargetRpcTargetRetrieveLoadLevelStuff3;

	private static int kCmdCmdRetrieveLoadLevelStuff4;

	private static int kTargetRpcTargetRetrieveLoadLevelStuff4;

	private static int kCmdCmdRetrieveLoadLevelStuff5;

	private static int kTargetRpcTargetRetrieveLoadLevelStuff5;

	private static int kTargetRpcTargetGotAllQuests;

	private static int kTargetRpcTargetRetrieveQuests;

	private static int kCmdCmdAcceptQuest;

	private static int kRpcRpcAcceptQuest;

	private static int kCmdCmdCompleteQuest;

	private static int kRpcRpcPlayQuestNotification;

	private static int kRpcRpcUpdateQuest;

	private static int kRpcRpcCreateBigQuestMarker;

	private static int kRpcRpcRecreateQuestMarker;

	private static int kRpcRpcUnlock;

	private static int kRpcRpcUnlockEarly;

	private static int kRpcRpcUnlockAll;

	private static int kRpcRpcUnlockAllEarly;

	private static int kRpcRpcUnlockProgressAll;

	private static int kRpcRpcAddNuggets;

	private static int kRpcRpcAddSkillPoints;

	private static int kRpcRpcAddToStatInt;

	private static int kRpcRpcAddToStatBool;

	private static int kCmdCmdAddBigQuestPoints;

	private static int kRpcRpcChangeElectionPoints;

	private static int kRpcRpcChangeMainElectionScore;

	private static int kRpcRpcGiveMissionElectionBonus;

	private static int kRpcRpcLevelFeelingEvent;

	private static int kRpcRpcSpawnBombFalling;

	private static int kRpcRpcEndLevelFeeling;

	private static int kRpcRpcStopClock;

	private static int kRpcRpcWaitForEveryoneToFinishLevelTimeout;

	private static int kCmdCmdFinishLevel;

	private static int kRpcRpcFinishLevel;

	private static int kRpcRpcFinishLevelAll;

	private static int kCmdCmdFinishLevelRealMult;

	private static int kCmdCmdLoadSavedClient;

	private static int kRpcRpcLoadSavedClient;

	private static int kCmdCmdCharacterSelected;

	private static int kCmdCmdCharacterSelectedCustom;

	private static int kCmdCmdCharacterSelectedInitial;

	private static int kCmdCmdCharacterSelectedInitialCustom;

	private static int kRpcRpcCharacterSelected;

	private static int kRpcRpcCharacterSelectedCustom;

	private static int kRpcRpcCharactersExceed;

	private static int kCmdCmdForceShowCharacterSelect;

	private static int kRpcRpcForceShowCharacterSelect;

	private static int kCmdCmdForceHideCharacterSelect;

	private static int kRpcRpcForceHideCharacterSelect;

	private static int kCmdCmdCheckIfOnHomeBaseCharacterSelect;

	private static int kTargetRpcTargetCheckIfOnHomeBaseCharacterSelect;

	private static int kRpcRpcFinalCheckBeforSceneChange;

	private static int kCmdCmdFinalCheckBeforSceneChange;

	private static int kRpcRpcCancelFinalCheckBeforeSceneChange;

	private static int kRpcRpcLevelTransition;

	private static int kCmdCmdPlayerReady;

	private static int kTargetRpcTargetPlayerReady;

	private static int kRpcRpcPlayerReady;

	private static int kCmdCmdReadyForObjects;

	private static int kTargetRpcTargetReadyForObjects;

	private static int kRpcRpcRealAwake;

	private static int kCmdCmdSwitchCameraAtExit;

	private static int kRpcRpcSwitchCameraAtExit;

	private static int kCmdCmdSwitchCameraForNetworkVisibility;

	private static int kRpcRpcAllDead;

	private static int kCmdCmdDemoOver;

	private static int kRpcRpcSuicide;

	private static int kCmdCmdGetContinues;

	private static int kRpcRpcGiveContinues;

	private static int kRpcRpcFadeOut;

	private static int kRpcRpcNextLevel;

	private static int kRpcRpcContinueGame;

	private static int kRpcRpcFloorComplete;

	private static int kRpcRpcRestartGame;

	private static int kCmdCmdQuitToMainMenu;

	private static int kRpcRpcQuitToMainMenu;

	private static int kRpcRpcQuitToMainMenuThisAgent;

	private static int kCmdCmdExitLevel;

	private static int kTargetRpcTargetSetNewCharacterEveryLevel;

	private static int kCmdCmdStartWithFollowers;

	private static int kCmdCmdStartWithFollowers2;

	private static int kCmdCmdStartWithFollowersBodyguard;

	private static int kCmdCmdStartWithFollowersMech;

	private static int kCmdCmdBodyguardedDialogue;

	private static int kRpcRpcBodyguardedDialogue;

	private static int kCmdCmdRetrieveSyringes;

	private static int kTargetRpcTargetRetrieveSyringes;

	private static int kRpcRpcSetMindControlOpponent;

	private static int kRpcRpcSetMindControlOpponentNull;

	private static int kRpcRpcCantPressGameplayButtons;

	private static int kRpcRpcClearPlayerData;

	private static int kCmdCmdOpenQuestSheet;

	private static int kCmdCmdCloseQuestSheet;

	private static int kCmdCmdSetBool;

	private static int kRpcRpcSetBool;

	private static int kCmdCmdSetString;

	private static int kRpcRpcSetString;

	private static int kRpcRpcDisconnectNotify;

	private static int kRpcRpcDisconnectNotify2;

	private static int kCmdCmdDontDisconnectMe;

	private static int kRpcRpcSuccessfulReconnect;

	private static int kRpcRpcServerQuit;

	private static int kCmdCmdPingServer;

	private static int kRpcRpcStartEndingCinematic;

	private static int kRpcRpcStartEndingCinematic2;

	private static int kCmdCmdSetMayorTurnover;

	private static int kRpcRpcDoOnStartHost;

	private static int kRpcRpcDoOnStartClient;

	public new void RevertAllVars()
	{
		this.oma.hostPlayer = false;
		this.oma.NetworkequippedWeapon = string.Empty;
		this.oma.equippedArmor = 0;
		this.oma.equippedArmorHead = 0;
		this.oma.NetworkemployerID = NetworkInstanceId.Invalid;
		this.oma.previousEmployerID = NetworkInstanceId.Invalid;
		this.oma.NetworkfollowingID = NetworkInstanceId.Invalid;
		this.oma.previousFollowingID = NetworkInstanceId.Invalid;
		this.oma.NetworkopponentID = NetworkInstanceId.Invalid;
		this.oma.previousOpponentID = NetworkInstanceId.Invalid;
		this.oma.ownerID = 0;
		this.oma.previousOwnerID = 0;
		this.oma.ghost = false;
		this.oma.previousGhost = false;
		this.oma.frozen = false;
		this.oma.previousFrozen = false;
		this.oma.burnt = false;
		this.oma.previousBurnt = false;
		this.oma.shrunk = false;
		this.oma.previousShrunk = false;
		this.oma.job = 0;
		this.oma.previousJob = jobType.None;
		this.oma.prisoner = 0;
		this.oma.previousPrisoner = 0;
		this.oma.skinColor = 0;
		this.oma.hairColor = 0;
		this.oma.hairType = 0;
		this.oma.facialHairType = 0;
		this.oma.questStatus1 = 0;
		this.oma.previousQuestStatus1 = string.Empty;
		this.oma.questStatus2 = 0;
		this.oma.previousQuestStatus2 = string.Empty;
		this.oma.questStatus3 = 0;
		this.oma.previousQuestStatus3 = string.Empty;
		this.oma.questStatus4 = 0;
		this.oma.previousQuestStatus4 = string.Empty;
		this.oma.hasKey = false;
		this.oma.hasSafeCombination = false;
		this.oma.hasQuestItem = false;
		this.oma.hasAttacked = false;
		this.oma.rescuingForQuest = false;
		this.oma.modProtectsProperty = 0;
		this.oma.mustBeGuilty = false;
		this.oma.mustBeInnocent = false;
		this.oma.rioter = false;
		this.previousKnockedOut = false;
		this.previousArrested = false;
		this.previousChargingSpecialLunge = false;
		this.chargingSpecialLunge = false;
		this.previousChargingSpecialCharge = false;
		this.chargingSpecialCharge = false;
		this.gettingBitByAgent = null;
		this.mindControlOpponent = null;
		this.previousTripped = false;
		this.previousJumped = false;
		this.previousFellInHole = false;
		this.previousHealth = 0f;
		this.previousHealthMax = 0f;
		this.previousHidden = false;
		this.retrievedLoadLevelStuff = false;
		this.gotReadyForObjects = false;
		this.gotPlayerReady = false;
		this.gotLoadLevelStuff3 = false;
		this.gotLoadLevelStuff4 = false;
		this.gotLoadLevelStuff5 = false;
		this.completedRebuildChangedObjectsOverTime = false;
		this.setupRetrieveLoadLevelStuff3 = false;
		this.setupRetrieveLoadLevelStuff4 = false;
		base.CancelInvoke();
		base.StopAllCoroutines();
		this.didSetRelPlayer2 = false;
		this.didSetRelPlayer3 = false;
		this.didSetRelPlayer4 = false;
		this.oma.NetworkrandomSeedLetter = string.Empty;
		this.oma.NetworkrandomSeedNum = 0;
		this.oma.clientDifficulty = 0;
		this.oma.curLevel = 0;
		this.oma.curLevelEndless = 0;
		this.oma.levelFeeling = 0;
		this.oma.levelType = 0;
		this.oma.hasTracks = false;
		this.oma.quickGame = false;
		this.oma.NetworkserverVersion = string.Empty;
		this.oma.pvp = false;
		this.oma.serverInitiallyFull = false;
		this.oma.notReadyToEnterLevel = false;
		this.oma.finishedLevel = false;
		this.oma.NetworkmultPos = Vector2.zero;
		this.oma.hidden = false;
		this.oma.sittingDir = 0;
		this.oma.didAsk = false;
		this.oma.clockTime = 0;
		this.oma.relPlayer2 = 0;
		this.oma.relPlayer3 = 0;
		this.oma.relPlayer4 = 0;
		this.oma.bodyColor = 0;
		this.oma.NetworkbodyType = string.Empty;
		this.oma.legsColor = 0;
		this.oma.eyesType = 0;
		this.oma.eyesColor = 0;
		this.oma.startingHeadPiece = 0;
		this.oma.NetworkrealName = string.Empty;
		this.oma.effectsOnSpawn = false;
		this.oma.NetworkgameCode = string.Empty;
		this.oma.levelTheme = -1;
		this.oma.NetworkbigQuestObjectCount = 0;
		this.oma.bigQuestObjectCountTotal = 0;
		this.oma.NetworkbigQuestTarget1 = string.Empty;
		this.oma.NetworkbigQuestTarget2 = string.Empty;
		this.oma.continues = 0;
		this.oma.NetworkoriginalName = string.Empty;
		this.oma.hasMayorBadge = false;
		this.oma.secretWerewolf = false;
		this.oma.assassinTarget = false;
		this.oma.assassinTargetExtra = false;
		this.oma.offeredOfficeDrone = false;
		this.oma.cantDoMoreTasks = false;
		this.oma.endingCrowdAgent = 0;
		this.oma.mayorTurnover = 0;
		this.oma.defaultGoalCode = 0;
		this.oma.superSpecialAbility = false;
		this.oma.equippedSpecialAbility = 0;
		this.oma.diminutive = false;
		this.oma.previousDiminutive = false;
		this.oma.shirtless = false;
		this.oma.previousShirtless = false;
		this.oma.pantsless = false;
		this.oma.previousPantsless = false;
		this.oma.offeredDrink = false;
		this.oma.defaultSwimming = false;
		this.oma.networkTransformOff = false;
		this.oma.secretShapeShifter = false;
		this.oma.explosiveStimulatorRunning = false;
		this.oma.emptyInventoryPickpocket = false;
		this.oma.shookDown = false;
		this.oma.bodyGuarded = false;
		this.oma.hasCourierPackage = false;
		this.oma.previouslyHadCourierPackage = false;
		this.oma.guardTarget = false;
		this.oma.mindControlled = false;
		this.previousEmployerID = NetworkInstanceId.Invalid;
		this.previousFollowingID = NetworkInstanceId.Invalid;
		this.previousOpponentID = NetworkInstanceId.Invalid;
		this.previousOwnerID = 0;
		this.previousGhost = false;
		this.previousFrozen = false;
		this.previousBurnt = false;
		this.previousShrunk = false;
		this.previousJob = jobType.None;
		this.previousPrisoner = 0;
		this.previousQuestStatus1 = string.Empty;
		this.previousQuestStatus2 = string.Empty;
		this.previousQuestStatus3 = string.Empty;
		this.previousQuestStatus4 = string.Empty;
		this.previousDiminutive = false;
		this.previousShirtless = false;
		this.previousPantsless = false;
		this.previousKnockedOut = false;
		this.previousArrested = false;
		this.previousChargingSpecialCharge = false;
		this.previousChargingSpecialLunge = false;
		this.chargingSpecialLunge = false;
		this.chargingSpecialCharge = false;
		this.gettingBitByAgent = null;
		this.previousTripped = false;
		this.previousJumped = false;
		this.previousFellInHole = false;
		this.previousHealth = 0f;
		this.previousHidden = false;
		this.previousNetworkTransformOff = false;
		this.provideRotationCount = 0;
		this.endOfFrameWeapon = null;
		this.endOfFrameArmor = null;
		this.endOfFrameArmorHead = null;
		this.equipSfx = false;
		this.gotGameState = false;
		this.provideRotationCount = 0;
		this.totalQuests = 0;
		this.questsRetrieved = 0;
		this.questsRetrievedStarting = 0;
		this.gotAllQuests = false;
		this.retrievedQuestGiver = new bool[4];
		this.retrievedQuestEnder = new bool[4];
		this.retrievedQuestTarget1 = new bool[4];
		this.retrievedQuestTarget2 = new bool[4];
		this.retrievedQuestTarget3 = new bool[4];
		this.startedWaitForEveryoneToFinishLevelTimeout = false;
		this.finishedLevelAll = false;
		this.waitingForClientCharacterSelection = false;
		this.pauseEndLevelCountdowns = new List<Agent>();
		this.firstCharacter = string.Empty;
		this.doingFinalCheckBeforeSceneChange = false;
		this.waitingForEveryoneToDie = false;
		this.allDead = false;
		this.setNewChar1 = string.Empty;
		this.setNewChar2 = string.Empty;
		this.setNewChar3 = string.Empty;
		this.setNewChar4 = string.Empty;
		this.timeLimitForPing = 30;
		this.didSetRelPlayer2 = false;
		this.didSetRelPlayer3 = false;
		this.didSetRelPlayer4 = false;
		this.oma.netAgent = this.agent;
		this.destroyingWallsEndOfFrame = false;
		this.timeDestroyingWallsEndOfFrame = 0f;
		this.destroyingWallsBurntDown = false;
		this.destroyingWallsMakeNoise = false;
		this.destroyingWallsAgentBody = null;
		this.destroyingWallsPos.Clear();
		this.destroyingWallsObjectPos.Clear();
		this.operatingFailSafe = null;
	}

	public NetworkInstanceId IsFromClient()
	{
		bool flag = false;
		if (this.gc.multiplayerMode && !this.gc.serverPlayer && this.agent.localPlayer)
		{
			flag = true;
		}
		if (flag)
		{
			return this.agent.objectNetID;
		}
		return NetworkInstanceId.Invalid;
	}

	private void ProvideWalkingToServer()
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			if (this.agent.walking && !this.agent.previousWalking)
			{
				this.CallCmdProvideWalkingToServer(true);
				this.agent.previousWalking = true;
			}
			else if (!this.agent.walking && this.agent.previousWalking)
			{
				this.CallCmdProvideWalkingToServer(false);
				this.agent.previousWalking = false;
			}
		}
	}

	[Command]
	private void CmdProvideWalkingToServer(bool isWalking)
	{
		if (isWalking != this.agent.walking)
		{
			this.agent.walking = isWalking;
		}
	}

	private void ProvideRotationToServer()
	{
		if (!this.gc.loadComplete && !this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.provideRotationCount++;
			if (this.provideRotationCount == 10)
			{
				this.provideRotationCount = 0;
				this.agent.rb.rotation = 270f;
				this.agent.previousPlayerDir = "S";
				this.agent.playerDir = "S";
				this.CallCmdProvideRotationToServer((int)this.agent.movement.FindByteFromPlayerDir(this.agent.playerDir));
			}
			return;
		}
		if (this.agent.previousPlayerDir != this.agent.playerDir)
		{
			if (!this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.agent.previousPlayerDir = this.agent.playerDir;
				this.CallCmdProvideRotationToServer((int)this.agent.movement.FindByteFromPlayerDir(this.agent.playerDir));
			}
			else if (this.gc.serverPlayer && (this.agent.localPlayer || (this.agent.isPlayer == 0 && this.agent.brainUpdate.collidersEnabled)))
			{
				this.agent.syncAngle = (int)this.agent.movement.FindByteFromPlayerDir(this.agent.playerDir);
				this.agent.previousPlayerDir = this.agent.playerDir;
			}
		}
		if (this.agent.previousInfluenceAngle != this.agent.influenceAngle && !this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.agent.previousInfluenceAngle = this.agent.influenceAngle;
			this.CallCmdProvideInfluenceAngleToServer(this.agent.influenceAngle);
		}
	}

	[Command]
	private void CmdProvideRotationToServer(int myRotation)
	{
		this.agent.syncAngle = myRotation;
	}

	[Command]
	private void CmdProvideInfluenceAngleToServer(int myInfluence)
	{
		this.agent.influenceAngle = myInfluence;
	}

	public void MultAttackMelee(PlayfieldObject aimObject, bool specialAbility)
	{
		this.MultAttackMelee(aimObject, specialAbility, false);
	}

	public void MultAttackMelee(PlayfieldObject aimObject, bool specialAbility, bool specialLunge)
	{
		if (this.gc.multiplayerMode)
		{
			if (aimObject != null)
			{
				Agent component = aimObject.GetComponent<Agent>();
				if (component != null)
				{
					ObjectReal assignedObjectReal = component.assignedObjectReal;
					if (assignedObjectReal != null)
					{
						aimObject = assignedObjectReal;
					}
				}
				if (this.gc.serverPlayer)
				{
					this.CallRpcAttackMeleeObject(aimObject.objectNetID, specialAbility, specialLunge);
				}
				else if (this.agent.localPlayer)
				{
					this.CallCmdAttackMeleeObject(aimObject.objectNetID, specialAbility, specialLunge);
				}
				else
				{
					this.gc.playerAgent.objectMult.CallCmdNPCAttackMeleeObject(this.agent.objectNetID, aimObject.objectNetID, specialLunge);
				}
			}
			else
			{
				Vector2 vector = Vector2.zero;
				Vector3 localPosition = this.agent.melee.meleeContainer2Tr.localPosition;
				this.agent.melee.meleeContainer2Tr.localPosition = new Vector3(localPosition.x + 10f, localPosition.y, localPosition.z);
				vector = this.agent.melee.meleeContainer2Tr.position;
				this.agent.melee.meleeContainer2Tr.localPosition = localPosition;
				if (this.gc.serverPlayer)
				{
					this.CallRpcAttackMeleePos(vector, specialAbility, specialLunge);
				}
				else if (this.agent.localPlayer)
				{
					this.CallCmdAttackMeleePos(vector, specialAbility, specialLunge);
				}
				else
				{
					this.gc.playerAgent.objectMult.CallCmdNPCAttackMeleePos(this.agent.objectNetID, vector, specialLunge);
				}
			}
		}
	}

	public void AttackMeleeObject(NetworkInstanceId attackObjectID, bool specialAbility, bool specialLunge)
	{
		GameObject gameObject = ClientScene.FindLocalObject(attackObjectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			this.agent.melee.attackObject = component;
			if (this.agent.melee.attackAnimPlaying)
			{
				this.agent.melee.didAttackAgain = true;
				this.agent.melee.didAttackAgainSpecial = specialAbility;
			}
			else
			{
				this.agent.melee.specialLunge = specialLunge;
				this.agent.melee.Attack(specialAbility);
			}
		}
	}

	[Command]
	public void CmdAttackMeleeObject(NetworkInstanceId attackObjectID, bool specialAbility, bool specialLunge)
	{
		this.AttackMeleeObject(attackObjectID, specialAbility, specialLunge);
		this.CallRpcAttackMeleeObject(attackObjectID, specialAbility, specialLunge);
	}

	[Command]
	public void CmdNPCAttackMeleeObject(NetworkInstanceId myAgentID, NetworkInstanceId attackObjectID, bool specialLunge)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (!component.dead)
			{
				component.objectMult.AttackMeleeObject(attackObjectID, false, specialLunge);
				component.objectMult.CallRpcAttackMeleeObject(attackObjectID, false, specialLunge);
			}
		}
	}

	[ClientRpc]
	public void RpcAttackMeleeObject(NetworkInstanceId attackObjectID, bool specialAbility, bool specialLunge)
	{
		if (!base.isLocalPlayer && !this.gc.serverPlayer && !this.agent.combat.clientMelee && !this.agent.diedOnClient && this.agent.mindControlAgent != this.gc.playerAgent)
		{
			this.AttackMeleeObject(attackObjectID, specialAbility, specialLunge);
		}
	}

	public void AttackMeleePos(Vector2 aimPosition, bool specialAbility, bool specialLunge)
	{
		this.agent.melee.attackObject = null;
		this.agent.melee.attackPosition = aimPosition;
		if (this.agent.melee.attackAnimPlaying)
		{
			this.agent.melee.didAttackAgain = true;
			this.agent.melee.didAttackAgainSpecial = specialAbility;
		}
		else
		{
			this.agent.melee.specialLunge = specialLunge;
			this.agent.melee.Attack(specialAbility);
		}
	}

	[Command]
	public void CmdAttackMeleePos(Vector2 aimPosition, bool specialAbility, bool specialLunge)
	{
		this.AttackMeleePos(aimPosition, specialAbility, specialLunge);
		this.CallRpcAttackMeleePos(aimPosition, specialAbility, specialLunge);
	}

	[Command]
	public void CmdNPCAttackMeleePos(NetworkInstanceId myAgentID, Vector2 aimPosition, bool specialLunge)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (!component.dead)
			{
				component.objectMult.AttackMeleePos(aimPosition, false, specialLunge);
				component.objectMult.CallRpcAttackMeleePos(aimPosition, false, specialLunge);
			}
		}
	}

	[ClientRpc]
	public void RpcAttackMeleePos(Vector2 aimPosition, bool specialAbility, bool specialLunge)
	{
		bool flag = false;
		if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent)
		{
			flag = true;
		}
		if (!base.isLocalPlayer && !this.gc.serverPlayer && !this.agent.combat.clientMelee && !this.agent.diedOnClient && !flag)
		{
			this.AttackMeleePos(aimPosition, specialAbility, specialLunge);
		}
	}

	public void MultAttackProjectile(PlayfieldObject aimObject, Bullet bullet, bool specialAbility, bool silenced, bool rubber, int NPCAngle)
	{
		if (this.gc.multiplayerMode && this.gc.loadComplete)
		{
			bullet.bulletNetID = global::UnityEngine.Random.Range(0, 10000);
			if (aimObject != null && bullet.bulletType != bulletStatus.Rocket && bullet.bulletType != bulletStatus.MindControl && bullet.bulletType != bulletStatus.Water2 && bullet.bulletType != bulletStatus.FireExtinguisher)
			{
				Agent component = aimObject.GetComponent<Agent>();
				if (component != null)
				{
					ObjectReal assignedObjectReal = component.assignedObjectReal;
					if (assignedObjectReal != null)
					{
						aimObject = assignedObjectReal;
					}
				}
				if (this.gc.serverPlayer)
				{
					this.CallRpcAttackProjectileObject(aimObject.objectNetID, specialAbility, silenced, rubber, bullet.bulletNetID, bullet.statusEffect, NPCAngle);
				}
				else if (this.agent.localPlayer)
				{
					this.CallCmdAttackProjectileObject(aimObject.objectNetID, specialAbility, silenced, rubber, bullet.bulletNetID, bullet.statusEffect);
				}
				else
				{
					this.gc.playerAgent.objectMult.CallCmdAttackProjectileObjectNPC(this.agent.objectNetID, aimObject.objectNetID, specialAbility, silenced, rubber, bullet.bulletNetID, bullet.statusEffect);
				}
			}
			else
			{
				Vector2 vector = Vector2.zero;
				Vector3 localPosition = bullet.dirHelper.localPosition;
				bullet.dirHelper.localPosition = new Vector3(localPosition.x, localPosition.y + 10f, localPosition.z);
				vector = bullet.dirHelper.position;
				bullet.dirHelper.localPosition = localPosition;
				if (this.gc.serverPlayer)
				{
					this.CallRpcAttackProjectilePos(vector, specialAbility, silenced, rubber, bullet.bulletNetID, bullet.statusEffect);
				}
				else if (this.agent.localPlayer)
				{
					this.CallCmdAttackProjectilePos(vector, specialAbility, silenced, rubber, bullet.bulletNetID, bullet.statusEffect);
				}
				else
				{
					this.gc.playerAgent.objectMult.CallCmdNPCAttackProjectilePos(this.agent.objectNetID, vector, specialAbility, silenced, rubber, bullet.bulletNetID, bullet.statusEffect);
				}
			}
		}
	}

	public void MultAttackProjectileMore(PlayfieldObject aimObject, List<Bullet> bulletList, bool specialAbility, bool silenced, bool rubber)
	{
		if (this.gc.multiplayerMode && this.gc.loadComplete)
		{
			int num = 3;
			int[] array = new int[num];
			Vector2[] array2 = new Vector2[num];
			for (int i = 0; i < num; i++)
			{
				bulletList[i].bulletNetID = global::UnityEngine.Random.Range(0, 10000);
				array[i] = bulletList[i].bulletNetID;
			}
			for (int j = 0; j < num; j++)
			{
				Vector3 localPosition = bulletList[j].dirHelper.localPosition;
				bulletList[j].dirHelper.localPosition = new Vector3(localPosition.x, localPosition.y + 10f, localPosition.z);
				array2[j] = bulletList[j].dirHelper.position;
				bulletList[j].dirHelper.localPosition = localPosition;
			}
			if (this.gc.serverPlayer)
			{
				this.CallRpcAttackProjectilePosMore(array2, specialAbility, silenced, rubber, array);
			}
			else if (this.agent.localPlayer)
			{
				this.CallCmdAttackProjectilePosMore(array2, specialAbility, silenced, rubber, array);
			}
			else
			{
				this.gc.playerAgent.objectMult.CallCmdNPCAttackProjectilePosMore(this.agent.objectNetID, array2, specialAbility, silenced, rubber, array);
			}
		}
	}

	public void AttackProjectileObject(NetworkInstanceId attackObjectID, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect, int NPCAngle)
	{
		GameObject gameObject = ClientScene.FindLocalObject(attackObjectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			this.agent.melee.attackObject = component;
			this.agent.gun.clientNPCAngle = NPCAngle;
			this.agent.gun.Shoot(specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
			this.agent.gun.holdAttackAimPoint = component.tr.position;
			this.agent.gun.clientNPCAngle = 0;
		}
	}

	[Command]
	public void CmdAttackProjectileObject(NetworkInstanceId attackObjectID, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		Debug.Log("CmdAttackProjectileObject " + bulletNetID);
		this.AttackProjectileObject(attackObjectID, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect, 0);
		this.CallRpcAttackProjectileObject(attackObjectID, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect, 0);
	}

	[Command]
	public void CmdAttackProjectileObjectNPC(NetworkInstanceId myAgentID, NetworkInstanceId attackObjectID, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log("CmdAttackProjectileObject " + bulletNetID);
			component.objectMult.AttackProjectileObject(attackObjectID, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect, 0);
			component.objectMult.CallRpcAttackProjectileObject(attackObjectID, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect, 0);
		}
	}

	[ClientRpc]
	public void RpcAttackProjectileObject(NetworkInstanceId attackObjectID, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect, int NPCAngle)
	{
		if (!base.isLocalPlayer && !this.gc.serverPlayer && this.agent.mindControlAgent != this.gc.playerAgent)
		{
			this.AttackProjectileObject(attackObjectID, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect, NPCAngle);
		}
	}

	public void AttackProjectilePos(Vector2 aimPosition, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		if (this.gc.debugMode)
		{
			Debug.Log("AimPosition: " + aimPosition);
		}
		this.agent.melee.attackObject = null;
		this.agent.melee.attackPosition = aimPosition;
		if (specialAbility)
		{
			if (this.agent.agentName == "Zombie" || this.agent.statusEffects.hasSpecialAbility("ZombieSpit"))
			{
				this.agent.gun.spawnBullet(bulletStatus.ZombieSpit, null, bulletNetID, true);
				this.gc.audioHandler.Stop(this.agent, "ZombieSpitCharge");
				this.gc.audioHandler.Play(this.agent, "ZombieSpitFire");
			}
			else if (this.agent.statusEffects.hasSpecialAbility("MindControl"))
			{
				this.agent.gun.spawnBullet(bulletStatus.MindControl, null, bulletNetID, true);
				this.gc.audioHandler.Play(this.agent, "MindControlFire");
			}
			else if (this.agent.statusEffects.hasSpecialAbility("WaterCannon") || this.agent.statusEffects.hasSpecialAbility("LaserGun"))
			{
				this.agent.gun.Shoot(specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
			}
		}
		else
		{
			this.agent.gun.Shoot(specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
		}
		this.agent.gun.holdAttackAimPoint = aimPosition;
	}

	[Command]
	public void CmdAttackProjectilePos(Vector2 aimPosition, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		Debug.Log("CmdAttackProjectilePos " + bulletNetID);
		this.AttackProjectilePos(aimPosition, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
		this.CallRpcAttackProjectilePos(aimPosition, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
	}

	[Command]
	public void CmdNPCAttackProjectilePos(NetworkInstanceId myAgentID, Vector2 aimPosition, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (!component.dead)
			{
				component.objectMult.AttackProjectilePos(aimPosition, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
			}
		}
	}

	[Command]
	public void CmdNPCAttackProjectilePosMore(NetworkInstanceId myAgentID, Vector2[] aimPosition, bool specialAbility, bool silenced, bool rubber, int[] bulletNetID)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (!component.dead)
			{
				component.objectMult.AttackProjectilePosMore(aimPosition, specialAbility, silenced, rubber, bulletNetID);
			}
		}
	}

	[ClientRpc]
	public void RpcAttackProjectilePos(Vector2 aimPosition, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		bool flag = false;
		if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent)
		{
			flag = true;
		}
		if (!base.isLocalPlayer && !this.gc.serverPlayer && !flag)
		{
			this.AttackProjectilePos(aimPosition, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
		}
	}

	[ClientRpc]
	public void RpcStartedFireGhostBlaster()
	{
		if (!this.gc.serverPlayer)
		{
			this.agent.StartCoroutine(this.agent.StartedFire(bulletStatus.GhostBlaster));
		}
	}

	public void AttackProjectilePosMore(Vector2[] aimPosition, bool specialAbility, bool silenced, bool rubber, int[] bulletNetID)
	{
		if (this.gc.debugMode)
		{
			Debug.Log("AimPosition: " + aimPosition[0]);
		}
		this.agent.melee.attackObject = null;
		for (int i = 0; i < aimPosition.Length; i++)
		{
			this.agent.melee.attackPositionList.Add(aimPosition[i]);
			this.agent.gun.bulletNetIDList.Add(bulletNetID[i]);
		}
		if (!specialAbility)
		{
			this.agent.gun.Shoot(specialAbility, silenced, rubber);
		}
		this.agent.gun.bulletNetIDList.Clear();
		this.agent.melee.attackPositionList.Clear();
	}

	[Command]
	public void CmdAttackProjectilePosMore(Vector2[] aimPosition, bool specialAbility, bool silenced, bool rubber, int[] bulletNetID)
	{
		Debug.Log("CmdAttackProjectilePosMore " + bulletNetID[0]);
		this.AttackProjectilePosMore(aimPosition, specialAbility, silenced, rubber, bulletNetID);
		this.CallRpcAttackProjectilePosMore(aimPosition, specialAbility, silenced, rubber, bulletNetID);
	}

	[ClientRpc]
	public void RpcAttackProjectilePosMore(Vector2[] aimPosition, bool specialAbility, bool silenced, bool rubber, int[] bulletNetID)
	{
		bool flag = false;
		if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent)
		{
			flag = true;
		}
		if (!base.isLocalPlayer && !this.gc.serverPlayer && !flag)
		{
			this.AttackProjectilePosMore(aimPosition, specialAbility, silenced, rubber, bulletNetID);
		}
	}

	public void StopHoldAttack()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcStopHoldAttack();
			}
			else
			{
				this.CallCmdStopHoldAttack();
			}
		}
	}

	[Command]
	public void CmdStopHoldAttack()
	{
		this.CallRpcStopHoldAttack();
		this.agent.gun.stopHoldAttack = true;
	}

	[ClientRpc]
	public void RpcStopHoldAttack()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.gun.stopHoldAttack = true;
		}
	}

	public void SendHoldAttackAimPoint(Vector2 myAimPoint)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcSendHoldAttackAimPoint(myAimPoint);
			}
			else
			{
				this.CallCmdSendHoldAttackAimPoint(myAimPoint);
			}
		}
	}

	[Command]
	public void CmdSendHoldAttackAimPoint(Vector2 myAimPoint)
	{
		this.CallRpcSendHoldAttackAimPoint(myAimPoint);
		this.agent.gun.holdAttackAimPoint = myAimPoint;
	}

	[ClientRpc]
	public void RpcSendHoldAttackAimPoint(Vector2 myAimPoint)
	{
		if (!this.gc.serverPlayer)
		{
			this.agent.gun.holdAttackAimPoint = myAimPoint;
		}
	}

	public void ThrowItem(PlayfieldObject aimObject, bool noMoreLeft, InvItem myItem)
	{
		if (this.gc.multiplayerMode)
		{
			if (aimObject != null)
			{
				Agent component = aimObject.GetComponent<Agent>();
				if (component != null)
				{
					ObjectReal assignedObjectReal = component.assignedObjectReal;
					if (assignedObjectReal != null)
					{
						aimObject = assignedObjectReal;
					}
				}
				if (this.gc.serverPlayer)
				{
					this.CallRpcThrowItemAtObject(aimObject.objectNetID);
				}
			}
			else
			{
				Vector2 vector = Vector2.zero;
				Vector3 localPosition = this.agent.melee.meleeContainer2Tr.localPosition;
				this.agent.melee.meleeContainer2Tr.localPosition = new Vector3(localPosition.x + 10f, localPosition.y, localPosition.z);
				vector = this.agent.melee.meleeContainer2Tr.position;
				this.agent.melee.meleeContainer2Tr.localPosition = localPosition;
				float num;
				if (this.agent.controllerType == "Keyboard")
				{
					num = this.agent.movement.GetDistanceMouse(this.agent.go, this.agent.agentCamera.actualCamera);
				}
				else if (this.agent.localPlayer)
				{
					if (this.agent.target.AttackTowardTarget())
					{
						num = Vector2.Distance(this.agent.tr.position, this.agent.targetImage.transform.position);
					}
					else
					{
						num = (float)myItem.throwDistance;
					}
				}
				else
				{
					num = (float)myItem.throwDistance;
				}
				if (this.gc.serverPlayer)
				{
					this.CallRpcThrowItemAtPos(vector);
				}
				else if (this.agent.localPlayer)
				{
					this.CallCmdThrowItem(myItem.invItemName, vector, myItem.itemNetID, noMoreLeft, num);
				}
				else
				{
					this.gc.playerAgent.objectMult.CallCmdNPCThrowItem(this.agent.objectNetID, myItem.invItemName, vector, myItem.itemNetID, noMoreLeft, num);
				}
			}
		}
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
			}
			if (!this.gc.serverPlayer)
			{
			}
		}
	}

	[ClientRpc]
	public void RpcThrowItemAtObject(NetworkInstanceId attackObjectID)
	{
		if (!base.isLocalPlayer && !this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(attackObjectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				this.agent.melee.attackObject = component;
				this.agent.melee.Throw();
			}
		}
	}

	[ClientRpc]
	public void RpcThrowItemAtPos(Vector2 aimPosition)
	{
		bool flag = false;
		if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent)
		{
			flag = true;
		}
		if (!base.isLocalPlayer && !this.gc.serverPlayer && !flag)
		{
			this.agent.melee.attackObject = null;
			this.agent.melee.attackPosition = aimPosition;
			this.agent.melee.Throw();
		}
	}

	[Command]
	public void CmdThrowItem(string itemName, Vector2 aimPosition, int itemNetID, bool noMoreLeft, float throwDist)
	{
		this.agent.melee.attackPosition = aimPosition;
		Item item = this.agent.inventory.ThrowWeapon(true, false, throwDist, itemName);
		if (noMoreLeft)
		{
			this.DestroyItem(itemNetID);
		}
	}

	[Command]
	public void CmdNPCThrowItem(NetworkInstanceId myAgentID, string itemName, Vector2 aimPosition, int itemNetID, bool noMoreLeft, float throwDist)
	{
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (!component.dead)
			{
				component.melee.attackPosition = aimPosition;
				Item item = component.inventory.ThrowWeapon(true, false, throwDist, itemName);
				if (noMoreLeft)
				{
					this.DestroyItem(itemNetID);
				}
			}
		}
	}

	[Command]
	public void CmdMeleeHitAgent(NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log(string.Concat(new object[] { "CmdMeleeHitAgent ", this.agent, " - ", component }));
			this.MeleeHitAgent(this.agent, component, knockToPosition, knockBackStrength, otherAgentPos);
		}
	}

	[Command]
	public void CmdMeleeHitAgentNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(otherAgentNetID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				Debug.Log(string.Concat(new object[] { "CmdMeleeHitAgentNPC ", component, " - ", component2 }));
				this.MeleeHitAgent(component, component2, knockToPosition, knockBackStrength, otherAgentPos);
			}
		}
	}

	public void MeleeHitAgent(Agent myAgent, Agent otherAgent, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		otherAgent.SetJustHitByAgent(myAgent);
		otherAgent.justHitByAgent2 = myAgent;
		otherAgent.lastHitByAgent = myAgent;
		otherAgent.tr.position = otherAgentPos;
		Vector2 vector = knockToPosition - new Vector2(otherAgent.tr.position.x, otherAgent.tr.position.y);
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		Quaternion quaternion = Quaternion.Euler(0f, 0f, num - 90f);
		Debug.Log(string.Concat(new object[]
		{
			"Agent KnockToPosition: ",
			knockToPosition,
			" - ",
			knockBackStrength,
			" - ",
			otherAgent.tr.position
		}));
		myAgent.melee.meleeHitbox.HitObject(otherAgent.agentSpriteTransform.gameObject, true);
		if (!otherAgent.testingNewClientLerps)
		{
			otherAgent.movement.KnockBackBullet(quaternion, (float)knockBackStrength, true, myAgent);
		}
	}

	[Command]
	public void CmdMeleeHitMelee(NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log(string.Concat(new object[] { "CmdMeleeHitMelee", this.agent, " - ", component, " - " }));
			this.MeleeHitMelee(this.agent, component, knockToPosition, knockBackStrength, otherAgentPos);
		}
	}

	[Command]
	public void CmdMeleeHitMeleeNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(otherAgentNetID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				Debug.Log(string.Concat(new object[] { "CmdMeleeHitMeleeNPC: ", component, " - ", component2, " - " }));
				this.MeleeHitMelee(component, component2, knockToPosition, knockBackStrength, otherAgentPos);
			}
		}
	}

	public void MeleeHitMelee(Agent myAgent, Agent otherAgent, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		otherAgent.SetJustHitByAgent(myAgent);
		otherAgent.justHitByAgent2 = myAgent;
		otherAgent.lastHitByAgent = myAgent;
		otherAgent.tr.position = otherAgentPos;
		Vector2 vector = knockToPosition - new Vector2(otherAgent.tr.position.x, otherAgent.tr.position.y);
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		Quaternion quaternion = Quaternion.Euler(0f, 0f, num - 90f);
		Debug.Log(string.Concat(new object[]
		{
			"CmdMeleeHitMelee KnockToPosition: ",
			knockToPosition,
			" - ",
			otherAgent.tr.position
		}));
		myAgent.melee.meleeHitbox.HitObject(otherAgent.melee.meleeHitbox.meleeColliderBox.gameObject, true);
		otherAgent.movement.KnockBackBullet(quaternion, (float)knockBackStrength, true, myAgent);
	}

	[Command]
	public void CmdMeleeHitObjectReal(NetworkInstanceId otherObjectNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherObjectNetID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			component.lastHitByAgent = this.agent;
			Debug.Log("Server CmdMeleeHitObjectReal " + component);
			this.agent.melee.meleeHitbox.HitObject(component.objectSprite.go, true);
		}
	}

	[Command]
	public void CmdMeleeHitObjectRealNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId otherObjectNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherObjectNetID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(myAgentNetID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				component.lastHitByAgent = component2;
				Debug.Log("Server CmdMeleeHitObjectRealNPC " + component);
				component2.melee.meleeHitbox.HitObject(component.objectSprite.go, true);
			}
		}
	}

	[Command]
	public void CmdMeleeHitItem(NetworkInstanceId itemNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 itemPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(itemNetID);
		if (gameObject != null)
		{
			Item component = gameObject.GetComponent<Item>();
			this.MeleeHitItem(this.agent, component, knockToPosition, knockBackStrength, itemPos);
		}
	}

	[Command]
	public void CmdMeleeHitItemNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId itemNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 itemPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(itemNetID);
		if (gameObject != null)
		{
			Item component = gameObject.GetComponent<Item>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(myAgentNetID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				this.MeleeHitItem(component2, component, knockToPosition, knockBackStrength, itemPos);
			}
		}
	}

	public void MeleeHitItem(Agent myAgent, Item item, Vector2 knockToPosition, int knockBackStrength, Vector2 itemPos)
	{
		item.tr.position = itemPos;
		Vector2 vector = knockToPosition - new Vector2(item.tr.position.x, item.tr.position.y);
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		Quaternion quaternion = Quaternion.Euler(0f, 0f, num - 90f);
		Debug.Log(string.Concat(new object[]
		{
			"Item KnockToPosition: ",
			knockToPosition,
			" - ",
			item.tr.position
		}));
		myAgent.melee.meleeHitbox.HitObject(item.objectSprite.go, true);
		item.movement.KnockBackBullet(quaternion, (float)knockBackStrength, true, myAgent);
	}

	[Command]
	public void CmdMeleeHitWall(Vector2 wallPos)
	{
		GameObject gameObject = this.gc.tileInfo.IsOverlapping(wallPos, "Wall");
		if (gameObject != null)
		{
			this.agent.melee.meleeHitbox.HitObject(gameObject, true);
		}
	}

	[Command]
	public void CmdMeleeHitWallNPC(NetworkInstanceId myAgentNetID, Vector2 wallPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			GameObject gameObject2 = this.gc.tileInfo.IsOverlapping(wallPos, "Wall");
			if (gameObject2 != null)
			{
				component.melee.meleeHitbox.HitObject(gameObject2, true);
			}
		}
	}

	[ClientRpc]
	public void RpcMeleeHitObjectFake(NetworkInstanceId objectID)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				this.agent.melee.meleeHitbox.FakeHit(component.objectSprite.go);
			}
		}
	}

	[Command]
	public void CmdMeleeHitAftermath(NetworkInstanceId otherAgentNetID, string meleeType)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			this.agent.melee.meleeHitbox.HitAftermath(component.objectSprite.go, true, component, meleeType);
		}
	}

	[ClientRpc]
	public void RpcMeleeHitAftermath(NetworkInstanceId otherAgentNetID, string meleeType)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(otherAgentNetID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				this.agent.melee.meleeHitbox.HitAftermath(component.objectSprite.go, true, component, meleeType);
			}
		}
	}

	[Command]
	public void CmdBulletHitAgent(NetworkInstanceId otherAgentNetID, int bulletNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			this.BulletHitAgent(this.agent, component, bulletNetID, knockToPosition, knockBackStrength, otherAgentPos);
		}
	}

	[Command]
	public void CmdBulletHitAgentNPC(NetworkInstanceId myAgentID, NetworkInstanceId otherAgentNetID, int bulletNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(myAgentID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				this.BulletHitAgent(component2, component, bulletNetID, knockToPosition, knockBackStrength, otherAgentPos);
			}
		}
	}

	public void BulletHitAgent(Agent myAgent, Agent otherAgent, int bulletNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		Bullet bullet = null;
		for (int i = 0; i < this.gc.bulletList.Count; i++)
		{
			if (this.gc.bulletList[i].bulletNetID == bulletNetID)
			{
				bullet = this.gc.bulletList[i];
				break;
			}
		}
		Debug.Log(string.Concat(new object[] { "CmdBulletHitAgent ", bulletNetID, " - ", bullet }));
		if (bullet != null)
		{
			otherAgent.SetJustHitByAgent(myAgent);
			otherAgent.justHitByAgent2 = myAgent;
			otherAgent.lastHitByAgent = myAgent;
			if (knockBackStrength != 0)
			{
				otherAgent.tr.position = otherAgentPos;
			}
			Vector3 vector = knockToPosition - new Vector2(otherAgent.tr.position.x, otherAgent.tr.position.y);
			vector.Normalize();
			float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, num);
			bullet.bulletHitboxScript.HitObject(otherAgent.agentSpriteTransform.gameObject, true);
			if (knockBackStrength != 0)
			{
				otherAgent.movement.KnockBackBullet(quaternion, (float)knockBackStrength, true, myAgent);
			}
		}
		else
		{
			Debug.Log("Couldn't find bullet");
		}
	}

	[Command]
	public void CmdBulletHitAgentTickEnd(NetworkInstanceId otherAgentNetID, int bulletNetID, int tickEndDamage, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			this.BulletHitAgentTickEnd(this.agent, component, bulletNetID, tickEndDamage, knockToPosition, knockBackStrength, otherAgentPos);
		}
	}

	[Command]
	public void CmdBulletHitAgentTickEndNPC(NetworkInstanceId myAgentID, NetworkInstanceId otherAgentNetID, int bulletNetID, int tickEndDamage, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(myAgentID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				this.BulletHitAgentTickEnd(component2, component, bulletNetID, tickEndDamage, knockToPosition, knockBackStrength, otherAgentPos);
			}
		}
	}

	public void BulletHitAgentTickEnd(Agent myAgent, Agent otherAgent, int bulletNetID, int tickEndDamage, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		Bullet bullet = null;
		for (int i = 0; i < this.gc.bulletList.Count; i++)
		{
			if (this.gc.bulletList[i].bulletNetID == bulletNetID)
			{
				bullet = this.gc.bulletList[i];
				break;
			}
		}
		Debug.Log(string.Concat(new object[] { "CmdBulletHitAgentTickEnd ", bulletNetID, " - ", bullet }));
		otherAgent.SetJustHitByAgent(this.agent);
		otherAgent.justHitByAgent2 = this.agent;
		otherAgent.lastHitByAgent = this.agent;
		otherAgent.tr.position = otherAgentPos;
		Vector2 vector = knockToPosition - new Vector2(otherAgent.tr.position.x, otherAgent.tr.position.y);
		vector.Normalize();
		float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
		Quaternion quaternion = Quaternion.Euler(0f, 0f, num - 90f);
		otherAgent.tickEndDamageFromClient = false;
		otherAgent.TickEndAftermath(otherAgent, tickEndDamage, this.agent, bullet, quaternion);
	}

	[Command]
	public void CmdBulletHitObjectReal(NetworkInstanceId otherObjectNetID, int bulletNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherObjectNetID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			this.BulletHitObjectReal(this.agent, component, bulletNetID);
		}
	}

	[Command]
	public void CmdBulletHitObjectRealNPC(NetworkInstanceId myAgentID, NetworkInstanceId otherObjectNetID, int bulletNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherObjectNetID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(myAgentID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				this.BulletHitObjectReal(component2, component, bulletNetID);
			}
		}
	}

	public void BulletHitObjectReal(Agent myAgent, ObjectReal otherObject, int bulletNetID)
	{
		Bullet bullet = null;
		for (int i = 0; i < this.gc.bulletList.Count; i++)
		{
			if (this.gc.bulletList[i].bulletNetID == bulletNetID)
			{
				bullet = this.gc.bulletList[i];
				break;
			}
		}
		Debug.Log(string.Concat(new object[] { "CmdBulletHitObjectReal ", bulletNetID, " - ", bullet, " - ", myAgent }));
		if (bullet != null)
		{
			otherObject.lastHitByAgent = myAgent;
			bullet.bulletHitboxScript.HitObject(otherObject.objectSprite.go, true);
		}
	}

	[Command]
	public void CmdBulletHitItem(NetworkInstanceId itemNetID, int bulletNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(itemNetID);
		if (gameObject != null)
		{
			Item component = gameObject.GetComponent<Item>();
			this.BulletHitItemNPC(this.agent, component, bulletNetID);
		}
	}

	[Command]
	public void CmdBulletHitItemNPC(NetworkInstanceId myAgentID, NetworkInstanceId itemNetID, int bulletNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(itemNetID);
		if (gameObject != null)
		{
			Item component = gameObject.GetComponent<Item>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(myAgentID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				this.BulletHitItemNPC(component2, component, bulletNetID);
			}
		}
	}

	public void BulletHitItemNPC(Agent myAgent, Item item, int bulletNetID)
	{
		Bullet bullet = null;
		for (int i = 0; i < this.gc.bulletList.Count; i++)
		{
			if (this.gc.bulletList[i].bulletNetID == bulletNetID)
			{
				bullet = this.gc.bulletList[i];
				break;
			}
		}
		if (bullet != null)
		{
			bullet.bulletHitboxScript.HitObject(item.objectSprite.go, true);
		}
	}

	[Command]
	public void CmdBulletHitFire(NetworkInstanceId fireNetID, int bulletNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(fireNetID);
		if (gameObject != null)
		{
			Fire component = gameObject.GetComponent<Fire>();
			this.BulletHitFire(this.agent, component, bulletNetID);
		}
	}

	[Command]
	public void CmdBulletHitFireNPC(NetworkInstanceId myAgentID, NetworkInstanceId fireNetID, int bulletNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(fireNetID);
		if (gameObject != null)
		{
			Fire component = gameObject.GetComponent<Fire>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(myAgentID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				this.BulletHitFire(component2, component, bulletNetID);
			}
		}
	}

	public void BulletHitFire(Agent myAgent, Fire fire, int bulletNetID)
	{
		Bullet bullet = null;
		for (int i = 0; i < this.gc.bulletList.Count; i++)
		{
			if (this.gc.bulletList[i].bulletNetID == bulletNetID)
			{
				bullet = this.gc.bulletList[i];
				break;
			}
		}
		Debug.Log(string.Concat(new object[] { "CmdBulletHitFire ", bulletNetID, " - ", bullet, " - ", fire, " - ", myAgent }));
		if (bullet != null)
		{
			bullet.bulletHitboxScript.HitObject(fire.go, true);
		}
		else if (fire != null)
		{
			fire.puttingOutFire = true;
			fire.DestroyMe();
		}
	}

	[Command]
	public void CmdBulletHitWall(NetworkInstanceId wallNetID, int bulletNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(wallNetID);
		if (gameObject != null)
		{
			Bullet bullet = null;
			for (int i = 0; i < this.gc.bulletList.Count; i++)
			{
				if (this.gc.bulletList[i].bulletNetID == bulletNetID)
				{
					bullet = this.gc.bulletList[i];
					break;
				}
			}
			if (bullet != null)
			{
				bullet.bulletHitboxScript.HitObject(gameObject, true);
			}
		}
	}

	[Command]
	public void CmdAgentTouchAgent(NetworkInstanceId otherAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			this.agent.agentHitboxScript.HitAgent(component.agentColliderNormalGo, true);
		}
	}

	[Command]
	public void CmdAgentTouchAgent2(NetworkInstanceId otherAgentID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.tr.position = otherAgentPos;
			Vector3 vector = knockToPosition - new Vector2(component.tr.position.x, component.tr.position.y);
			vector.Normalize();
			float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, num - 90f);
			this.agent.agentHitboxScript.HitAgent(component.agentColliderNormalGo, true);
			component.movement.KnockBackBullet(quaternion, (float)knockBackStrength, true, this.agent);
		}
	}

	[Command]
	public void CmdAgentTouchAgent3(NetworkInstanceId otherAgentID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos, float specificAngle)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.tr.position = otherAgentPos;
			Vector3 vector = knockToPosition - new Vector2(component.tr.position.x, component.tr.position.y);
			vector.Normalize();
			float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, num - 90f);
			this.agent.agentHitboxScript.HitAgent(component.agentColliderNormalGo, true);
			component.movement.KnockBackSpecificAngleFromPoint(quaternion, (float)knockBackStrength, specificAngle, this.agent);
		}
	}

	public void DestroyObjectSimple(ObjectReal myObjectReal)
	{
		if (this.gc.serverPlayer)
		{
			this.CallRpcDestroyObjectSimple(myObjectReal.tr.position);
		}
		else
		{
			this.CallCmdDestroyObjectSimple(myObjectReal.tr.position);
		}
	}

	[Command]
	public void CmdDestroyObjectSimple(Vector2 objectPos)
	{
		for (int i = 0; i < this.gc.objectRealList.Count; i++)
		{
			if (new Vector2(this.gc.objectRealList[i].tr.position.x, this.gc.objectRealList[i].tr.position.y) == objectPos)
			{
				this.gc.objectRealList[i].DestroyMe();
			}
		}
	}

	[ClientRpc]
	public void RpcDestroyObjectSimple(Vector2 objectPos)
	{
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (new Vector2(this.gc.objectRealList[i].tr.position.x, this.gc.objectRealList[i].tr.position.y) == objectPos && !this.gc.objectRealList[i].destroyed)
				{
					this.gc.objectRealList[i].destroyedSimpleObject = true;
					this.gc.objectRealList[i].DestroyMe();
				}
			}
		}
	}

	[Command]
	public void CmdDestroyHoistingObject(NetworkInstanceId myObjectID)
	{
		if (this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myObjectID);
			if (gameObject != null)
			{
				ObjectReal component = gameObject.GetComponent<ObjectReal>();
				Debug.Log("CmdDestroyHoistingObject - " + component);
				component.tr.position = this.agent.tr.position;
				this.agent.hoistingObject = null;
				this.agent.isHoisting = false;
				component.DestroyMe();
			}
		}
	}

	[ClientRpc]
	public void RpcStopBushShaking(Vector2 objectPos)
	{
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.objectRealList.Count; i++)
			{
				if (new Vector2(this.gc.objectRealList[i].tr.position.x, this.gc.objectRealList[i].tr.position.y) == objectPos && !this.gc.objectRealList[i].destroyed)
				{
					Bush component = this.gc.objectRealList[i].GetComponent<Bush>();
					if (component != null)
					{
						component.TurnOffShake();
					}
				}
			}
		}
	}

	public void Jump(bool stomping)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer))
			{
				this.CallRpcAgentJump(stomping);
			}
			else if (!this.gc.serverPlayer && this.agent.combat.clientBattle)
			{
				this.gc.playerAgent.objectMult.CallCmdAgentJumpBattle(this.agent.objectNetID);
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.CallCmdAgentJump(stomping);
			}
		}
	}

	[Command]
	public void CmdAgentJump(bool stomping)
	{
		this.agent.stomping = stomping;
		this.agent.Jump();
	}

	[Command]
	public void CmdAgentJumpBattle(NetworkInstanceId myAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.Jump();
		}
	}

	[ClientRpc]
	public void RpcAgentJump(bool stomping)
	{
		if (!this.gc.serverPlayer && this.agent != this.gc.playerAgent)
		{
			this.agent.stomping = stomping;
			this.agent.Jump();
		}
	}

	[Command]
	public void CmdGoUnderwater()
	{
		this.agent.underWater = true;
		if (this.agent.jumped)
		{
			this.agent.clientRecentlyLandedOnWater = true;
		}
	}

	[Command]
	public void CmdLandOnLand()
	{
		this.agent.underWater = false;
		if (this.agent.jumped)
		{
			this.agent.clientRecentlyLandedOnLand = true;
		}
	}

	[Command]
	public void CmdKnockBack(NetworkInstanceId otherAgentNetID, Quaternion myAngle, int damageAmount)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log(string.Concat(new object[] { this.agent, " - ", component, " - ", damageAmount, " - ", myAngle }));
			component.movement.KnockBackBullet(myAngle, (float)damageAmount, true, this.agent);
		}
	}

	[ClientRpc]
	public void RpcKnockBack(Quaternion myAngle, float strength, bool offset, NetworkInstanceId otherAgentNetID)
	{
		if (!this.gc.serverPlayer && !this.agent.networkTransform.enabled)
		{
			GameObject gameObject = ClientScene.FindLocalObject(otherAgentNetID);
			Agent agent = null;
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
			Debug.Log(string.Concat(new object[] { "RpcKnockBack: ", this.agent, " - ", agent, " - ", strength, " - ", myAngle }));
			this.agent.movement.KnockBackBullet(myAngle, strength, offset, agent);
		}
	}

	[ClientRpc]
	public void RpcTurnOffLights(int chunkID, bool onlyIndoors)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.tileInfo.TurnOffLights(chunkID, onlyIndoors);
		}
	}

	[Command]
	public void CmdInteract(NetworkInstanceId myNetID)
	{
		Debug.Log("CmdInteract");
		Debug.Log(NetworkServer.FindLocalObject(myNetID));
		GameObject gameObject = NetworkServer.FindLocalObject(myNetID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			this.agent.interactionHelper.ClientInteract(component);
		}
		else
		{
			this.CallRpcInteractFail(myNetID);
		}
	}

	[Command]
	public void CmdInteractSimpleObject(Vector2 objectPos)
	{
		Debug.Log("CmdInteractSimpleObject");
		GameObject gameObject = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectReal");
		if (gameObject == null)
		{
			GameObject gameObject2 = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectRealSprite");
			if (gameObject2 != null)
			{
				ObjectSprite component = gameObject2.GetComponent<ObjectSprite>();
				if (component != null)
				{
					gameObject = component.playFieldObject.go;
				}
			}
		}
		if (gameObject != null)
		{
			PlayfieldObject component2 = gameObject.GetComponent<PlayfieldObject>();
			this.agent.interactionHelper.ClientInteract(component2);
		}
		else
		{
			this.CallRpcInteractFail(NetworkInstanceId.Invalid);
		}
	}

	[Command]
	public void CmdInteractFar(NetworkInstanceId myNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myNetID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			Debug.Log("CmdInteractFar - " + component);
			component.someoneInteracting = true;
		}
		else
		{
			this.CallRpcInteractFail(myNetID);
		}
	}

	public void InteractSuccess(PlayfieldObject myObject)
	{
		if (this.gc.multiplayerMode)
		{
			Debug.Log("InteractSuccess " + myObject);
			bool flag = false;
			bool flag2 = false;
			string[] array = null;
			string[] array2 = null;
			bool[] array3 = null;
			bool[] array4 = null;
			string[] array5 = null;
			string[] array6 = null;
			bool[] array7 = null;
			bool[] array8 = null;
			int[] array9 = null;
			bool flag3 = false;
			int num = 1;
			int num2 = 1;
			string text = string.Empty;
			if (myObject.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal = (ObjectReal)myObject;
				if (objectReal.simpleObject)
				{
					flag3 = true;
				}
				if (objectReal.chestReal)
				{
					flag = true;
					array = new string[objectReal.objectInvDatabase.chestInvSlots];
					array2 = new string[objectReal.objectInvDatabase.chestInvSlots];
					array3 = new bool[objectReal.objectInvDatabase.chestInvSlots];
					array4 = new bool[objectReal.objectInvDatabase.chestInvSlots];
					array9 = new int[objectReal.objectInvDatabase.chestInvSlots];
					for (int i = 0; i < objectReal.objectInvDatabase.InvItemList.Count; i++)
					{
						array[i] = objectReal.objectInvDatabase.InvItemList[i].invItemName;
						if (objectReal.objectInvDatabase.InvItemList[i].contents.Count > 0)
						{
							array2[i] = objectReal.objectInvDatabase.InvItemList[i].contents[0];
						}
						array3[i] = objectReal.objectInvDatabase.InvItemList[i].stealable;
						array4[i] = objectReal.objectInvDatabase.InvItemList[i].questItem;
						array9[i] = objectReal.objectInvDatabase.InvItemList[i].invItemCount;
					}
				}
				if (objectReal.counterAgent != null)
				{
					if (this.agent.statusEffects.hasTrait("ArtOfTheDeal") || this.agent.statusEffects.hasTrait("Mugger") || this.agent.statusEffects.hasTrait("Mugger2"))
					{
						flag2 = true;
						array5 = new string[myObject.counterAgent.agentInvDatabase.npcInvSlots];
						array6 = new string[myObject.counterAgent.agentInvDatabase.npcInvSlots];
						array7 = new bool[myObject.counterAgent.agentInvDatabase.npcInvSlots];
						array8 = new bool[myObject.counterAgent.agentInvDatabase.npcInvSlots];
						array9 = new int[myObject.counterAgent.agentInvDatabase.npcInvSlots];
						for (int j = 0; j < myObject.counterAgent.agentInvDatabase.InvItemList.Count; j++)
						{
							array5[j] = myObject.counterAgent.agentInvDatabase.InvItemList[j].invItemName;
							if (myObject.counterAgent.agentInvDatabase.InvItemList[j].contents.Count > 0)
							{
								array6[j] = myObject.counterAgent.agentInvDatabase.InvItemList[j].contents[0];
							}
							array7[j] = myObject.counterAgent.agentInvDatabase.InvItemList[j].stealable;
							array8[j] = myObject.counterAgent.agentInvDatabase.InvItemList[j].questItem;
							array9[j] = myObject.counterAgent.agentInvDatabase.InvItemList[j].invItemCount;
						}
					}
					if (myObject.counterAgent.specialInvDatabase != null && myObject.counterAgent.hasSpecialInvDatabase)
					{
						flag = true;
						array = new string[objectReal.counterAgent.specialInvDatabase.npcInvSlots];
						array2 = new string[objectReal.counterAgent.specialInvDatabase.npcInvSlots];
						array3 = new bool[objectReal.counterAgent.specialInvDatabase.npcInvSlots];
						array4 = new bool[objectReal.counterAgent.specialInvDatabase.npcInvSlots];
						for (int k = 0; k < objectReal.counterAgent.specialInvDatabase.InvItemList.Count; k++)
						{
							array[k] = objectReal.counterAgent.specialInvDatabase.InvItemList[k].invItemName;
							if (objectReal.counterAgent.specialInvDatabase.InvItemList[k].contents.Count > 0)
							{
								array2[k] = objectReal.counterAgent.specialInvDatabase.InvItemList[k].contents[0];
							}
							array3[k] = objectReal.counterAgent.specialInvDatabase.InvItemList[k].stealable;
							array4[k] = objectReal.counterAgent.specialInvDatabase.InvItemList[k].questItem;
						}
					}
					num = objectReal.counterAgent.relationships.GetTeamSize(false);
					num2 = this.agent.relationships.GetTeamSize(false);
				}
			}
			else if (myObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)myObject;
				if ((this.agent.statusEffects.hasTrait("ArtOfTheDeal") || this.agent.statusEffects.hasTrait("Mugger") || this.agent.statusEffects.hasTrait("Mugger2")) && agent.isPlayer == 0)
				{
					flag2 = true;
					array5 = new string[agent.agentInvDatabase.npcInvSlots];
					array6 = new string[agent.agentInvDatabase.npcInvSlots];
					array7 = new bool[agent.agentInvDatabase.npcInvSlots];
					array8 = new bool[agent.agentInvDatabase.npcInvSlots];
					array9 = new int[agent.agentInvDatabase.npcInvSlots];
					for (int l = 0; l < agent.agentInvDatabase.InvItemList.Count; l++)
					{
						array5[l] = agent.agentInvDatabase.InvItemList[l].invItemName;
						if (agent.agentInvDatabase.InvItemList[l].contents.Count > 0)
						{
							array6[l] = agent.agentInvDatabase.InvItemList[l].contents[0];
						}
						array7[l] = agent.agentInvDatabase.InvItemList[l].stealable;
						array8[l] = agent.agentInvDatabase.InvItemList[l].questItem;
						array9[l] = agent.agentInvDatabase.InvItemList[l].invItemCount;
					}
				}
				if (agent.specialInvDatabase != null && agent.hasSpecialInvDatabase)
				{
					flag = true;
					array = new string[agent.specialInvDatabase.npcInvSlots];
					array2 = new string[agent.specialInvDatabase.npcInvSlots];
					array3 = new bool[agent.specialInvDatabase.npcInvSlots];
					array4 = new bool[agent.specialInvDatabase.npcInvSlots];
					for (int m = 0; m < agent.specialInvDatabase.InvItemList.Count; m++)
					{
						array[m] = agent.specialInvDatabase.InvItemList[m].invItemName;
						if (agent.specialInvDatabase.InvItemList[m].contents.Count > 0)
						{
							array2[m] = agent.specialInvDatabase.InvItemList[m].contents[0];
						}
						array3[m] = agent.specialInvDatabase.InvItemList[m].stealable;
						array4[m] = agent.specialInvDatabase.InvItemList[m].questItem;
					}
				}
				num = agent.relationships.GetTeamSize(false);
				num2 = this.agent.relationships.GetTeamSize(false);
				text = agent.extraVarString4;
			}
			if (flag3)
			{
				this.agent.objectMult.CallRpcInteractSuccessSimpleObject(myObject.tr.position);
			}
			else if (flag && flag2)
			{
				this.agent.objectMult.CallRpcInteractSuccessLoadItemsFromChestAndInventory(myObject.objectNetID, num, num2, array, array3, array4, array5, array7, array8, array9, array2, array6, text);
			}
			else if (flag)
			{
				this.agent.objectMult.CallRpcInteractSuccessLoadItemsFromChest(myObject.objectNetID, num, num2, array, array3, array4, array9, array2, array6, text);
			}
			else if (flag2)
			{
				this.agent.objectMult.CallRpcInteractSuccessLoadItemsFromInventory(myObject.objectNetID, num, num2, array5, array7, array8, array9, array2, array6, text);
			}
			else
			{
				this.agent.objectMult.CallRpcInteractSuccess(myObject.objectNetID, num, num2, text);
			}
		}
	}

	public void InteractFail(PlayfieldObject myObject)
	{
		Debug.Log("InteractFAIL " + myObject);
		if (this.gc.multiplayerMode)
		{
			this.agent.objectMult.CallRpcInteractFail(myObject.objectNetID);
		}
	}

	[Command]
	public void CmdStopInteract(NetworkInstanceId myNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myNetID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			Debug.Log("CmdStopInteract " + component);
			component.StopInteraction();
		}
	}

	[Command]
	public void CmdStopInteractSimpleObject(Vector2 objectPos)
	{
		GameObject gameObject = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectReal");
		if (gameObject == null)
		{
			GameObject gameObject2 = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectRealSprite");
			if (gameObject2 != null)
			{
				ObjectSprite component = gameObject2.GetComponent<ObjectSprite>();
				if (component != null)
				{
					gameObject = component.playFieldObject.go;
				}
			}
		}
		if (gameObject != null)
		{
			PlayfieldObject component2 = gameObject.GetComponent<PlayfieldObject>();
			Debug.Log("CmdStopInteract " + component2);
			component2.StopInteraction();
		}
	}

	[ClientRpc]
	public void RpcInteractSuccess(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string talkString)
	{
		if (this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myNetID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				Debug.Log(string.Concat(new object[] { "RPCSUCCESS + ", component, " - ", this.agent }));
				if (this.agent.interactionHelper.TriggerList.Contains(component.objectSprite.gameObject))
				{
					this.agent.interactionHelper.clientInteracting = true;
					if (component.playfieldObjectType == "Agent")
					{
						component.GetComponent<Agent>().clientTeamSize = teamSize;
						component.GetComponent<Agent>().clientOtherTeamSize = otherTeamSize;
						component.GetComponent<Agent>().extraVarString4 = talkString;
					}
					else if (component.counterAgent != null)
					{
						component.counterAgent.clientTeamSize = teamSize;
						component.counterAgent.clientOtherTeamSize = otherTeamSize;
						component.counterAgent.extraVarString4 = talkString;
					}
					component.Interact(this.agent);
					this.agent.interactionHelper.AfterInteract(component);
				}
				else if (component.immediateInteractions)
				{
					this.CallCmdStopInteract(myNetID);
				}
			}
			else
			{
				this.agent.interactionHelper.interactionObject = null;
			}
		}
	}

	[ClientRpc]
	public void RpcStopInteract()
	{
		if (this.agent.localPlayer && !this.gc.serverPlayer && this.agent.interactionHelper.interactionObject != null)
		{
			this.agent.interactionHelper.ExitRangeStopInteract();
		}
	}

	[ClientRpc]
	public void RpcInteractSuccessSimpleObject(Vector2 objectPos)
	{
		if (this.agent.localPlayer)
		{
			GameObject gameObject = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectReal");
			if (gameObject == null)
			{
				GameObject gameObject2 = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectRealSprite");
				if (gameObject2 != null)
				{
					ObjectSprite component = gameObject2.GetComponent<ObjectSprite>();
					if (component != null)
					{
						gameObject = component.playFieldObject.go;
					}
				}
			}
			if (gameObject != null)
			{
				PlayfieldObject component2 = gameObject.GetComponent<PlayfieldObject>();
				Debug.Log(string.Concat(new object[] { "RPCSUCCESS + ", component2, " - ", this.agent }));
				if (this.agent.interactionHelper.TriggerList.Contains(component2.objectSprite.gameObject))
				{
					this.agent.interactionHelper.clientInteracting = true;
					component2.Interact(this.agent);
					this.agent.interactionHelper.AfterInteract(component2);
				}
			}
			else
			{
				this.agent.interactionHelper.interactionObject = null;
			}
		}
	}

	public void BecomeHidden()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcBecomeHidden();
			}
			else if (this.agent == this.gc.playerAgent)
			{
				this.CallCmdBecomeHidden();
			}
		}
	}

	[Command]
	public void CmdBecomeHidden()
	{
		this.agent.statusEffects.BecomeHidden(null);
	}

	[ClientRpc]
	public void RpcBecomeHidden()
	{
		if (!this.gc.serverPlayer && this.agent != this.gc.playerAgent)
		{
			this.agent.statusEffects.BecomeHidden(null);
		}
	}

	public void BecomeNotHidden()
	{
		if (this.gc.multiplayerMode)
		{
			if (!this.gc.serverPlayer)
			{
				if (this.agent == this.gc.playerAgent)
				{
					this.CallCmdBecomeNotHidden();
				}
			}
		}
	}

	[Command]
	public void CmdBecomeNotHidden()
	{
		this.agent.statusEffects.BecomeNotHidden();
	}

	public void LoadItems(InvDatabase myInvDatabase, string[] itemArray, bool[] stealableArray, bool[] questItemArray, int[] invItemCountArray, string[] contentsArray)
	{
		for (int i = 0; i < myInvDatabase.InvItemList.Count; i++)
		{
			myInvDatabase.InvItemList[i] = new InvItem();
		}
		for (int j = 0; j < itemArray.Length; j++)
		{
			if (itemArray[j] != string.Empty && itemArray[j] != null)
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = itemArray[j];
				invItem.stealable = stealableArray[j];
				invItem.questItem = questItemArray[j];
				if (contentsArray[j] != string.Empty && contentsArray[j] != null)
				{
					invItem.contents.Add(contentsArray[j]);
				}
				if (myInvDatabase.objectReal != null)
				{
					invItem.startingChunk = myInvDatabase.objectReal.startingChunk;
					invItem.ownerID = myInvDatabase.objectReal.owner;
				}
				else if (myInvDatabase.agent != null)
				{
					invItem.startingChunk = myInvDatabase.agent.startingChunk;
					invItem.ownerID = myInvDatabase.agent.ownerID;
				}
				invItem.SetupDetails(true);
				if (invItemCountArray != null)
				{
					if (invItemCountArray.Length > j)
					{
						invItem.invItemCount = invItemCountArray[j];
					}
					else
					{
						invItem.invItemCount = invItem.initCount;
					}
				}
				else
				{
					invItem.invItemCount = invItem.initCount;
				}
				myInvDatabase.InvItemList[j] = invItem;
			}
		}
	}

	[ClientRpc]
	public void RpcInteractSuccessLoadItemsFromChest(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string[] itemArray, bool[] stealableArray, bool[] questItemArray, int[] invItemCountArray, string[] contentsArray, string[] invContentsArray, string talkString)
	{
		if (this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myNetID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				InvDatabase invDatabase = null;
				if (component.playfieldObjectType == "ObjectReal")
				{
					if (component.counterAgent != null)
					{
						invDatabase = component.counterAgent.specialInvDatabase;
					}
					else
					{
						invDatabase = component.objectInvDatabase;
					}
				}
				else if (component.playfieldObjectType == "Agent")
				{
					invDatabase = component.specialInvDatabase;
				}
				Debug.Log(component + " - " + component.specialInvDatabase);
				if (this.agent.interactionHelper.TriggerList.Contains(component.objectSprite.gameObject))
				{
					this.LoadItems(invDatabase, itemArray, stealableArray, questItemArray, invItemCountArray, contentsArray);
					this.agent.interactionHelper.clientInteracting = true;
					if (component.playfieldObjectType == "Agent")
					{
						component.GetComponent<Agent>().clientTeamSize = teamSize;
						component.GetComponent<Agent>().clientOtherTeamSize = otherTeamSize;
						component.GetComponent<Agent>().extraVarString4 = talkString;
					}
					else if (component.counterAgent != null)
					{
						component.counterAgent.clientTeamSize = teamSize;
						component.counterAgent.clientOtherTeamSize = otherTeamSize;
						component.counterAgent.extraVarString4 = talkString;
					}
					component.Interact(this.agent);
					this.agent.interactionHelper.AfterInteract(component);
				}
			}
		}
		else
		{
			this.agent.interactionHelper.interactionObject = null;
		}
	}

	[ClientRpc]
	public void RpcInteractSuccessLoadItemsFromInventory(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string[] itemArray, bool[] stealableArray, bool[] questItemArray, int[] invItemCountArray, string[] contentsArray, string[] invContentsArray, string talkString)
	{
		if (this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myNetID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				InvDatabase invDatabase = null;
				if (component.playfieldObjectType == "ObjectReal")
				{
					if (component.counterAgent != null)
					{
						invDatabase = component.counterAgent.agentInvDatabase;
					}
					else
					{
						invDatabase = component.objectInvDatabase;
					}
				}
				else if (component.playfieldObjectType == "Agent")
				{
					invDatabase = component.agentInvDatabase;
				}
				if (this.agent.interactionHelper.TriggerList.Contains(component.objectSprite.gameObject))
				{
					this.LoadItems(invDatabase, itemArray, stealableArray, questItemArray, invItemCountArray, invContentsArray);
					this.agent.interactionHelper.clientInteracting = true;
					if (component.playfieldObjectType == "Agent")
					{
						component.GetComponent<Agent>().clientTeamSize = teamSize;
						component.GetComponent<Agent>().clientOtherTeamSize = otherTeamSize;
						component.GetComponent<Agent>().extraVarString4 = talkString;
					}
					else if (component.counterAgent != null)
					{
						component.counterAgent.clientTeamSize = teamSize;
						component.counterAgent.clientOtherTeamSize = otherTeamSize;
						component.counterAgent.extraVarString4 = talkString;
					}
					component.Interact(this.agent);
					this.agent.interactionHelper.AfterInteract(component);
				}
			}
		}
		else
		{
			this.agent.interactionHelper.interactionObject = null;
		}
	}

	[ClientRpc]
	public void RpcInteractSuccessLoadItemsFromChestAndInventory(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string[] itemArray, bool[] stealableArray, bool[] questItemArray, string[] invItemArray, bool[] invStealableArray, bool[] invQuestItemArray, int[] invItemCountArray, string[] contentsArray, string[] invContentsArray, string talkString)
	{
		if (this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myNetID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				InvDatabase invDatabase = null;
				if (component.playfieldObjectType == "ObjectReal")
				{
					if (component.counterAgent != null)
					{
						invDatabase = component.counterAgent.agentInvDatabase;
					}
					else
					{
						invDatabase = component.objectInvDatabase;
					}
				}
				else if (component.playfieldObjectType == "Agent")
				{
					invDatabase = component.agentInvDatabase;
				}
				this.LoadItems(invDatabase, invItemArray, invStealableArray, invQuestItemArray, invItemCountArray, invContentsArray);
				invDatabase = null;
				if (component.playfieldObjectType == "ObjectReal")
				{
					if (component.counterAgent != null)
					{
						invDatabase = component.counterAgent.specialInvDatabase;
					}
					else
					{
						invDatabase = component.objectInvDatabase;
					}
				}
				else if (component.playfieldObjectType == "Agent")
				{
					invDatabase = component.specialInvDatabase;
				}
				if (this.agent.interactionHelper.TriggerList.Contains(component.objectSprite.gameObject))
				{
					this.LoadItems(invDatabase, itemArray, stealableArray, questItemArray, null, contentsArray);
					this.agent.interactionHelper.clientInteracting = true;
					if (component.playfieldObjectType == "Agent")
					{
						component.GetComponent<Agent>().clientTeamSize = teamSize;
						component.GetComponent<Agent>().clientOtherTeamSize = otherTeamSize;
						component.GetComponent<Agent>().extraVarString4 = talkString;
					}
					else if (component.counterAgent != null)
					{
						component.counterAgent.clientTeamSize = teamSize;
						component.counterAgent.clientOtherTeamSize = otherTeamSize;
						component.counterAgent.extraVarString4 = talkString;
					}
					component.Interact(this.agent);
					this.agent.interactionHelper.AfterInteract(component);
				}
			}
		}
		else
		{
			this.agent.interactionHelper.interactionObject = null;
		}
	}

	[ClientRpc]
	public void RpcInteractFail(NetworkInstanceId myNetID)
	{
		if (this.agent.localPlayer)
		{
			PlayfieldObject playfieldObject = null;
			GameObject gameObject = ClientScene.FindLocalObject(myNetID);
			if (gameObject != null)
			{
				playfieldObject = ClientScene.FindLocalObject(myNetID).GetComponent<PlayfieldObject>();
			}
			Debug.Log(string.Concat(new object[] { "RPCFAIL ", playfieldObject, " - ", this.agent }));
			this.agent.interactionHelper.interactionObject = null;
		}
	}

	[Command]
	public void CmdNPCPickUp(NetworkInstanceId agentID, NetworkInstanceId itemID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		GameObject gameObject2 = NetworkServer.FindLocalObject(itemID);
		if (gameObject != null && gameObject2 != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Item component2 = gameObject2.GetComponent<Item>();
			component2.Interact(component);
		}
	}

	[ClientRpc]
	public void RpcInteractFar(NetworkInstanceId myNetID, bool tempNoOperating)
	{
		if (this.agent.localPlayer && !this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myNetID);
			if (gameObject != null)
			{
				if (gameObject.GetComponent<PlayfieldObject>().isObjectReal)
				{
					ObjectReal component = gameObject.GetComponent<ObjectReal>();
					component.hiredHackerHacking = true;
					if (tempNoOperating)
					{
						component.TempNoOperating();
					}
					component.InteractFar(this.agent);
					component.FinishedOperating();
				}
				else
				{
					Agent component2 = gameObject.GetComponent<Agent>();
					component2.hiredHackerHacking = true;
					component2.FinishedOperating();
					component2.InteractFar(this.agent);
					component2.DetermineButtons();
					component2.ShowObjectButtons();
				}
			}
		}
	}

	[Command]
	public void CmdStartOperating()
	{
		this.agent.isOperating = true;
		if (this.operatingFailSafe != null)
		{
			base.StopCoroutine(this.operatingFailSafe);
			this.operatingFailSafe = null;
		}
		this.operatingFailSafe = base.StartCoroutine(this.OperatingFailSafe());
	}

	private IEnumerator OperatingFailSafe()
	{
		yield return new WaitForSeconds(10f);
		if (this.agent.isOperating)
		{
			Debug.LogError("OperatingFailSafe: " + this.agent);
			this.agent.isOperating = false;
		}
		yield break;
	}

	[Command]
	public void CmdStopOperating()
	{
		this.agent.isOperating = false;
	}

	public void ObjectAction(NetworkInstanceId objectID, string myAction)
	{
		this.ObjectAction(objectID, myAction, string.Empty, -999f, NetworkInstanceId.Invalid);
	}

	public void ObjectAction(NetworkInstanceId objectID, string myAction, string extraString)
	{
		this.ObjectAction(objectID, myAction, extraString, -999f, NetworkInstanceId.Invalid);
	}

	public void ObjectAction(NetworkInstanceId objectID, string myAction, float extraFloat)
	{
		this.ObjectAction(objectID, myAction, string.Empty, extraFloat, NetworkInstanceId.Invalid);
	}

	public void ObjectAction(NetworkInstanceId objectID, string myAction, NetworkInstanceId extraObjectID)
	{
		this.ObjectAction(objectID, myAction, string.Empty, -999f, extraObjectID);
	}

	public void ObjectAction(NetworkInstanceId objectID, string myAction, float extraFloat, NetworkInstanceId extraObjectID)
	{
		this.ObjectAction(objectID, myAction, string.Empty, extraFloat, extraObjectID);
	}

	public void ObjectAction(NetworkInstanceId objectID, string myAction, string extraString, float extraFloat, NetworkInstanceId extraObjectID)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				if (extraObjectID != NetworkInstanceId.Invalid && extraFloat != -999f && extraString != string.Empty && extraString != null)
				{
					this.CallRpcObjectActionAll(objectID, myAction, extraString, extraFloat, extraObjectID);
				}
				else if (extraObjectID != NetworkInstanceId.Invalid && extraFloat != -999f)
				{
					this.CallRpcObjectActionExtraObjectIDAndFloat(objectID, myAction, extraObjectID, extraFloat);
				}
				else if (extraFloat != -999f && extraString != string.Empty && extraString != null)
				{
					this.CallRpcObjectActionExtraFloatAndString(objectID, myAction, extraFloat, extraString);
				}
				else if (extraFloat != -999f)
				{
					this.CallRpcObjectActionExtraFloat(objectID, myAction, extraFloat);
				}
				else if (extraString != string.Empty && extraString != null)
				{
					this.CallRpcObjectActionExtraString(objectID, myAction, extraString);
				}
				else if (extraObjectID != NetworkInstanceId.Invalid)
				{
					this.CallRpcObjectActionExtraObjectID(objectID, myAction, extraObjectID);
				}
				else
				{
					this.CallRpcObjectAction(objectID, myAction);
				}
			}
			else if (extraFloat != -999f)
			{
				this.CallCmdObjectActionExtraFloat(objectID, myAction, extraFloat);
			}
			else if (extraString != string.Empty && extraString != null)
			{
				this.CallCmdObjectActionExtraString(objectID, myAction, extraString);
			}
			else if (extraObjectID != NetworkInstanceId.Invalid)
			{
				this.CallCmdObjectActionExtraObjectID(objectID, myAction, extraObjectID);
			}
			else
			{
				this.CallCmdObjectAction(objectID, myAction);
			}
		}
	}

	[ClientRpc]
	public void RpcObjectActionAll(NetworkInstanceId objectID, string myAction, string extraString, float extraFloat, NetworkInstanceId extraObjectID)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				GameObject gameObject2 = ClientScene.FindLocalObject(extraObjectID);
				if (gameObject2 != null)
				{
					PlayfieldObject component2 = gameObject2.GetComponent<PlayfieldObject>();
					Debug.Log(string.Concat(new object[] { "RpcObjectActionAll - ", component2, " - ", myAction, " - ", extraObjectID }));
					component.ObjectAction(myAction, extraString, extraFloat, this.agent, component2);
				}
			}
		}
	}

	[Command]
	public void CmdObjectAction(NetworkInstanceId objectID, string myAction)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			Debug.Log(string.Concat(new object[] { "CmdObjectAction - ", component, " - ", myAction }));
			component.ObjectAction(myAction, string.Empty, -999f, this.agent, null);
		}
	}

	[ClientRpc]
	public void RpcObjectAction(NetworkInstanceId objectID, string myAction)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				Debug.Log(string.Concat(new object[] { "RpcObjectAction - ", component, " - ", myAction }));
				component.ObjectAction(myAction, string.Empty, -999f, this.agent, null);
			}
		}
	}

	[Command]
	public void CmdObjectActionExtraString(NetworkInstanceId objectID, string myAction, string extraString)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			Debug.Log(string.Concat(new object[] { "CmdObjectActionExtraString - ", component, " - ", myAction, " - ", extraString }));
			component.ObjectAction(myAction, extraString, -999f, this.agent, null);
		}
	}

	[ClientRpc]
	public void RpcObjectActionExtraString(NetworkInstanceId objectID, string myAction, string extraString)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				Debug.Log(string.Concat(new object[] { "RpcObjectActionExtraString - ", component, " - ", myAction, " - ", extraString }));
				component.ObjectAction(myAction, extraString, -999f, this.agent, null);
			}
		}
	}

	[Command]
	public void CmdObjectActionExtraFloat(NetworkInstanceId objectID, string myAction, float extraFloat)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			Debug.Log(string.Concat(new object[] { "CmdObjectActionExtraFloat - ", component, " - ", myAction, " - ", extraFloat }));
			component.ObjectAction(myAction, string.Empty, extraFloat, this.agent, null);
		}
	}

	[ClientRpc]
	public void RpcObjectActionExtraFloat(NetworkInstanceId objectID, string myAction, float extraFloat)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				Debug.Log(string.Concat(new object[] { "RpcObjectActionExtraFloat - ", component, " - ", myAction, " - ", extraFloat }));
				component.ObjectAction(myAction, string.Empty, extraFloat, this.agent, null);
			}
		}
	}

	[ClientRpc]
	public void RpcObjectActionExtraFloatAndString(NetworkInstanceId objectID, string myAction, float extraFloat, string extraString)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				Debug.Log(string.Concat(new object[] { "RpcObjectActionExtraFloatAndString - ", component, " - ", myAction, " - ", extraFloat, " - ", extraString }));
				component.ObjectAction(myAction, extraString, extraFloat, this.agent, null);
			}
		}
	}

	[Command]
	public void CmdObjectActionExtraObjectID(NetworkInstanceId objectID, string myAction, NetworkInstanceId extraObjectID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		if (gameObject != null)
		{
			PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(extraObjectID);
			if (gameObject2 != null)
			{
				PlayfieldObject component2 = gameObject2.GetComponent<PlayfieldObject>();
				Debug.Log(string.Concat(new object[] { "CmdObjectActionExtraObjectID - ", component2, " - ", myAction, " - ", extraObjectID }));
				component.ObjectAction(myAction, string.Empty, -999f, this.agent, component2);
			}
		}
	}

	[ClientRpc]
	public void RpcObjectActionExtraObjectID(NetworkInstanceId objectID, string myAction, NetworkInstanceId extraObjectID)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				GameObject gameObject2 = ClientScene.FindLocalObject(extraObjectID);
				if (gameObject2 != null)
				{
					PlayfieldObject component2 = gameObject2.GetComponent<PlayfieldObject>();
					Debug.Log(string.Concat(new object[] { "RpcObjectActionExtraFloat - ", component2, " - ", myAction, " - ", extraObjectID }));
					component.ObjectAction(myAction, string.Empty, -999f, this.agent, component2);
				}
			}
		}
	}

	[ClientRpc]
	public void RpcObjectActionExtraObjectIDAndFloat(NetworkInstanceId objectID, string myAction, NetworkInstanceId extraObjectID, float extraFloat)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				GameObject gameObject2 = ClientScene.FindLocalObject(extraObjectID);
				if (gameObject2 != null)
				{
					PlayfieldObject component2 = gameObject2.GetComponent<PlayfieldObject>();
					Debug.Log(string.Concat(new object[] { "RpcObjectActionExtraFloat - ", component2, " - ", myAction, " - ", extraObjectID }));
					component.ObjectAction(myAction, string.Empty, extraFloat, this.agent, component2);
				}
			}
		}
	}

	public void SpecialAbility(string myAction, PlayfieldObject affectedObject)
	{
		this.SpecialAbility(myAction, affectedObject, string.Empty);
	}

	public void SpecialAbility(string myAction, PlayfieldObject affectedObject, string extraString)
	{
		if (this.gc.multiplayerMode)
		{
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			if (affectedObject != null)
			{
				networkInstanceId = affectedObject.objectNetID;
			}
			if (this.gc.serverPlayer)
			{
				this.CallRpcSpecialAbility(myAction, networkInstanceId, extraString);
			}
			else
			{
				this.CallCmdSpecialAbility(myAction, networkInstanceId);
			}
		}
	}

	[Command]
	public void CmdSpecialAbility(string myAction, NetworkInstanceId affectedObjectID)
	{
		PlayfieldObject playfieldObject = null;
		if (affectedObjectID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(affectedObjectID);
			if (!(gameObject != null))
			{
				return;
			}
			playfieldObject = gameObject.GetComponent<PlayfieldObject>();
		}
		switch (myAction)
		{
		case "Bite":
		{
			Agent agent = (Agent)playfieldObject;
			if (this.agent.bitingAgent == null)
			{
				if (agent.dead || agent.gettingArrestedByAgent != null || agent.objectMult.gettingBitByAgent != null)
				{
					this.CallRpcStopSpecialAbility(myAction);
				}
				else
				{
					this.agent.statusEffects.StartBiting(agent);
					this.agent.statusEffects.StartCoroutine(this.agent.statusEffects.Bite(agent));
				}
			}
			break;
		}
		case "Cannibalize":
		{
			Agent agent = (Agent)playfieldObject;
			if (this.agent.bitingAgent == null)
			{
				if (agent.disappeared)
				{
					this.CallRpcStopSpecialAbility(myAction);
				}
				else
				{
					this.agent.statusEffects.StartCannibalizing(agent);
					this.agent.statusEffects.StartCoroutine(this.agent.statusEffects.Cannibalize(agent));
				}
			}
			break;
		}
		case "Joke":
			if (!this.agent.statusEffects.makingJoke)
			{
				this.agent.statusEffects.StartCoroutine(this.agent.statusEffects.Joke());
			}
			break;
		case "Arrest":
		{
			Agent agent = (Agent)playfieldObject;
			if (this.agent.arrestingAgent == null)
			{
				if (agent.arrested || agent.gettingArrestedByAgent != null || agent.objectMult.gettingBitByAgent != null)
				{
					this.CallRpcStopSpecialAbility(myAction);
				}
				else
				{
					this.agent.statusEffects.StartArrest(agent);
					this.agent.statusEffects.StartCoroutine(this.agent.statusEffects.Arrest());
				}
			}
			break;
		}
		case "Enslave":
		{
			Agent agent = (Agent)playfieldObject;
			if (this.agent.arrestingAgent == null && agent.slaveOwners.Count == 0)
			{
				if (agent.slaveOwners.Count != 0 || agent.gettingArrestedByAgent != null || agent.objectMult.gettingBitByAgent != null)
				{
					this.CallRpcStopSpecialAbility(myAction);
				}
				else
				{
					this.agent.statusEffects.StartEnslave(agent);
					this.agent.statusEffects.StartCoroutine(this.agent.statusEffects.Enslave());
				}
			}
			break;
		}
		case "InvisibleLimited":
			if (!this.agent.invisible)
			{
				this.agent.statusEffects.StartInvisibleLimited();
			}
			break;
		case "Toss":
			if (this.agent.hoistingObject == null)
			{
				this.agent.statusEffects.Toss((ObjectReal)playfieldObject);
			}
			break;
		case "WerewolfTransform":
			this.agent.statusEffects.WerewolfTransform();
			this.SpecialAbility("WerewolfTransform", null);
			break;
		case "WerewolfTransformStart":
			if (!this.agent.transforming)
			{
				this.agent.statusEffects.WerewolfTransformStart();
			}
			break;
		case "WerewolfTransformBackStart":
			this.agent.statusEffects.WerewolfTransformBackStart(false);
			this.SpecialAbility("WerewolfTransformBack", null);
			break;
		case "WerewolfTransformBackStartDead":
			this.agent.statusEffects.WerewolfTransformBackStart(true);
			this.SpecialAbility("WerewolfTransformBackDead", null);
			break;
		case "WerewolfTransformBack":
			this.agent.statusEffects.WerewolfTransformBack(false);
			this.SpecialAbility("WerewolfTransformBack", null);
			break;
		case "WerewolfTransformBackDead":
			this.agent.statusEffects.WerewolfTransformBack(true);
			this.SpecialAbility("WerewolfTransformBackDead", null);
			break;
		case "MechTransform":
		{
			Agent agent = (Agent)playfieldObject;
			this.agent.statusEffects.MechTransform(agent);
			this.SpecialAbility("MechTransform", null);
			break;
		}
		case "MechTransformStart":
		{
			Agent agent = (Agent)playfieldObject;
			if (!this.agent.transforming)
			{
				this.agent.statusEffects.MechTransformStart(agent);
			}
			break;
		}
		case "MechTransformBackStart":
			this.agent.statusEffects.MechTransformBackStart(false);
			this.SpecialAbility("MechTransformBack", null);
			break;
		case "MechTransformBackStartDead":
			this.agent.statusEffects.MechTransformBackStart(true);
			this.SpecialAbility("MechTransformBackDead", null);
			break;
		case "MechTransformBackStartExit":
			this.agent.finishedLevelImmediate = true;
			this.agent.statusEffects.MechTransformBackStart(false);
			this.SpecialAbility("MechTransformBack", null);
			break;
		case "MechTransformBack":
			this.agent.statusEffects.MechTransformBack(false);
			this.SpecialAbility("MechTransformBack", null);
			break;
		case "MechTransformBackDead":
			this.agent.statusEffects.MechTransformBack(true);
			this.SpecialAbility("MechTransformBackDead", null);
			break;
		case "PossessStart":
		{
			Agent agent = (Agent)playfieldObject;
			if (!this.agent.possessing)
			{
				this.agent.statusEffects.PossessStart(agent);
			}
			break;
		}
		case "DepossessStart":
			this.agent.statusEffects.DepossessStart(null, false);
			this.SpecialAbility("Depossess", playfieldObject);
			break;
		case "DepossessStartDead":
			this.agent.statusEffects.DepossessStart(null, true);
			this.SpecialAbility("DepossessDead", playfieldObject);
			break;
		case "DepossessDead":
			this.agent.statusEffects.Depossess(null, true);
			this.SpecialAbility("DepossessDead", playfieldObject);
			break;
		case "ZombieSwitchStart":
		{
			Agent agent = (Agent)playfieldObject;
			this.agent.statusEffects.ZombieSwitchStart(agent);
			break;
		}
		case "SupercopTransform":
			this.agent.statusEffects.SupercopTransform();
			this.SpecialAbility("SupercopTransform", null);
			break;
		case "SupercopTransformStart":
			if (!this.agent.transforming)
			{
				this.agent.statusEffects.SupercopTransformStart();
			}
			break;
		}
	}

	[ClientRpc]
	public void RpcStopSpecialAbility(string myAction)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer && myAction != null)
		{
			if (!(myAction == "Bite"))
			{
				if (!(myAction == "Cannibalize"))
				{
					if (!(myAction == "Arrest"))
					{
						if (myAction == "Enslave")
						{
							this.agent.StartCoroutine(this.agent.ServerSaysStopOperating());
							this.agent.SetArrestingAgent(null);
						}
					}
					else
					{
						this.agent.StartCoroutine(this.agent.ServerSaysStopOperating());
						this.agent.SetArrestingAgent(null);
					}
				}
			}
			else
			{
				this.agent.SetBitingAgent(null);
			}
		}
	}

	[ClientRpc]
	public void RpcSpecialAbility(string myAction, NetworkInstanceId affectedObjectID, string extraString)
	{
		if (!this.gc.serverPlayer)
		{
			PlayfieldObject playfieldObject = null;
			if (affectedObjectID != NetworkInstanceId.Invalid)
			{
				GameObject gameObject = ClientScene.FindLocalObject(affectedObjectID);
				if (!(gameObject != null))
				{
					if (myAction != null)
					{
						if (myAction == "Possess")
						{
							this.agent.statusEffects.PossessClientLight(extraString);
						}
					}
					return;
				}
				playfieldObject = gameObject.GetComponent<PlayfieldObject>();
			}
			switch (myAction)
			{
			case "StartBiting":
				if (!this.agent.localPlayer)
				{
					this.agent.statusEffects.StartBiting((Agent)playfieldObject);
				}
				break;
			case "StopBiting":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.StopBiting((Agent)playfieldObject);
				}
				break;
			case "StopCannibalizing":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.StopCannibalizing((Agent)playfieldObject, true);
				}
				break;
			case "StopCannibalizingNoGibs":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.StopCannibalizing((Agent)playfieldObject, false);
				}
				break;
			case "StartArrest":
				if (!this.agent.localPlayer)
				{
					this.agent.statusEffects.StartArrest((Agent)playfieldObject);
				}
				break;
			case "StartEnslave":
				if (!this.agent.localPlayer)
				{
					this.agent.statusEffects.StartEnslave((Agent)playfieldObject);
				}
				break;
			case "CantGoInvisible":
				this.agent.statusEffects.CantGoInvisible();
				break;
			case "CanGoInvisible":
				this.agent.statusEffects.CanGoInvisible();
				break;
			case "Toss":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.Toss((ObjectReal)playfieldObject);
				}
				break;
			case "WerewolfTransform":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.WerewolfTransform();
				}
				break;
			case "WerewolfTransformBack":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.WerewolfTransformBack(false);
				}
				break;
			case "WerewolfTransformBackDead":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.WerewolfTransformBack(true);
				}
				break;
			case "MechTransform":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.MechTransform((Agent)playfieldObject);
				}
				break;
			case "MechTransformBack":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.MechTransformBack(false);
				}
				break;
			case "MechTransformBackDead":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.MechTransformBack(true);
				}
				break;
			case "Possess":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.Possess((Agent)playfieldObject);
				}
				break;
			case "Depossess":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.Depossess(null, false);
				}
				break;
			case "DepossessDead":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.Depossess(null, true);
				}
				break;
			case "CantPossess":
				if (this.agent.localPlayer)
				{
					this.agent.statusEffects.CantPossess();
				}
				break;
			case "Bloodlust":
				if (this.agent.localPlayer)
				{
					this.agent.statusEffects.ActivateBloodlust(10);
				}
				break;
			case "Bloodlust2":
				if (this.agent.localPlayer)
				{
					this.agent.statusEffects.ActivateBloodlust(15);
				}
				break;
			case "ZombieSwitch":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.ZombieSwitch((Agent)playfieldObject);
				}
				break;
			case "SupercopTransform":
				if (!this.gc.serverPlayer)
				{
					this.agent.statusEffects.SupercopTransform();
				}
				break;
			}
		}
	}

	[Command]
	public void CmdEnslaveAnnoy(NetworkInstanceId agentNetID, bool legallyEnslaving)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (component != null)
			{
				this.agent.EnslaveAnnoy(this.agent, component, legallyEnslaving);
			}
		}
	}

	[Command]
	public void CmdClientUseItem(int itemNetID, string itemName)
	{
		InvItem invItem = null;
		for (int i = 0; i < this.agent.inventory.InvItemList.Count; i++)
		{
			if (this.agent.inventory.InvItemList[i].itemNetID == itemNetID)
			{
				invItem = this.agent.inventory.InvItemList[i];
				break;
			}
		}
		if (invItem == null)
		{
			invItem = new InvItem();
			invItem.invItemName = itemName;
			invItem.SetupDetails(false);
		}
		invItem.itemFunctions.UseItem(invItem, this.agent);
	}

	[Command]
	public void CmdGiveFollowersHealth(int healthNum)
	{
		this.agent.inventory.fist.itemFunctions.GiveFollowersHealth(this.agent, healthNum);
	}

	[ClientRpc]
	public void RpcItemFunction(string myItemName)
	{
		if (!this.gc.serverPlayer && myItemName != null)
		{
			if (!(myItemName == "KillProfiterAmmo"))
			{
				if (myItemName == "KillProfiterHealth")
				{
					this.agent.statusEffects.ActivateKillProfiterHealth();
				}
			}
			else
			{
				this.agent.statusEffects.ActivateKillProfiterAmmo();
			}
		}
	}

	[Command]
	public void CmdAgentGoHere(NetworkInstanceId agentID, Vector2 goPos, string jobType)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log(string.Concat(new object[] { "CmdAgentGoHere - ", this.agent, " - ", component, " - ", goPos, " - ", jobType }));
			if (jobType == "GoHere" || jobType == "StandGuard")
			{
				component.agentInteractions.GoHere(component, this.agent, goPos);
			}
			else if (jobType == "Ruckus")
			{
				component.agentInteractions.CauseRuckus(component, this.agent, goPos);
			}
		}
	}

	[Command]
	public void CmdAgentAttack(NetworkInstanceId agentID, NetworkInstanceId enemyID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			PlayfieldObject component2 = NetworkServer.FindLocalObject(enemyID).GetComponent<PlayfieldObject>();
			if (component2.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal = (ObjectReal)component2;
				if (objectReal.objectAgent == null)
				{
					objectReal.SpawnObjectAgent();
				}
			}
			Debug.Log(string.Concat(new object[] { "CmdAgentAttack - ", this.agent, " - ", component, " - ", component2 }));
			component.agentInteractions.Attack(component, this.agent, component2, false);
		}
	}

	[TargetRpc]
	public void TargetRetrieveAllSlaveOwners(NetworkConnection targetConnection, NetworkInstanceId myAgentID, NetworkInstanceId[] slaveOwnerArray)
	{
		if (this.gc.serverPlayer)
		{
			return;
		}
		base.StartCoroutine(this.WaitForSlaveToSpawn(myAgentID, slaveOwnerArray));
	}

	private IEnumerator WaitForSlaveToSpawn(NetworkInstanceId myAgentID, NetworkInstanceId[] slaveOwnerArray)
	{
		Agent myAgent = null;
		do
		{
			GameObject myGo = ClientScene.FindLocalObject(myAgentID);
			if (myGo != null)
			{
				myAgent = myGo.GetComponent<Agent>();
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (myAgent == null);
		for (int i = 0; i < slaveOwnerArray.Length; i++)
		{
			base.StartCoroutine(this.WaitForSlaveOwnerToSpawn(myAgent, slaveOwnerArray[i]));
		}
		yield break;
	}

	private IEnumerator WaitForSlaveOwnerToSpawn(Agent myAgent, NetworkInstanceId mySlaveOwnerID)
	{
		Agent mySlaveOwner = null;
		do
		{
			GameObject myGo = ClientScene.FindLocalObject(mySlaveOwnerID);
			if (myGo != null)
			{
				mySlaveOwner = myGo.GetComponent<Agent>();
			}
			yield return new WaitForSeconds(0.1f);
		}
		while (mySlaveOwner == null);
		myAgent.slaveOwners.Add(mySlaveOwner);
		yield break;
	}

	public void ChangeSlaveOwners(Agent myAgent)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			NetworkInstanceId[] array = new NetworkInstanceId[myAgent.slaveOwners.Count];
			for (int i = 0; i < myAgent.slaveOwners.Count; i++)
			{
				array[i] = myAgent.slaveOwners[i].objectNetID;
			}
			this.CallRpcChangeSlaveOwners(myAgent.objectNetID, array);
		}
	}

	[ClientRpc]
	public void RpcChangeSlaveOwners(NetworkInstanceId myAgentID, NetworkInstanceId[] slaveOwnerArray)
	{
		if (!this.gc.serverPlayer)
		{
			Agent agent = null;
			GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
			if (agent != null)
			{
				agent.slaveOwners.Clear();
				for (int i = 0; i < slaveOwnerArray.Length; i++)
				{
					gameObject = ClientScene.FindLocalObject(slaveOwnerArray[i]);
					if (gameObject != null)
					{
						agent.slaveOwners.Add(gameObject.GetComponent<Agent>());
					}
				}
			}
		}
	}

	public void TakeItemFromChest(ObjectReal myChest, string itemName)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				if (myChest.objectInvDatabase.isEmpty())
				{
					this.CallRpcTakeItemFromChest(myChest.objectNetID, itemName);
				}
			}
			else
			{
				this.CallCmdTakeItemFromChest(myChest.objectNetID, itemName);
			}
		}
	}

	[Command]
	public void CmdTakeItemFromChest(NetworkInstanceId chestID, string itemName)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(chestID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			if (component != null)
			{
				component.objectInvDatabase.DestroyItem(component.objectInvDatabase.FindItem(itemName));
				if (component.objectInvDatabase.isEmpty())
				{
					component.MakeChestNonInteractable();
					this.CallRpcTakeItemFromChest(chestID, itemName);
				}
			}
		}
	}

	[ClientRpc]
	public void RpcTakeItemFromChest(NetworkInstanceId chestID, string itemName)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(chestID);
			if (gameObject != null)
			{
				ObjectReal component = gameObject.GetComponent<ObjectReal>();
				if (component != null)
				{
					InvItem invItem = component.objectInvDatabase.FindItem(itemName);
					if (invItem != null)
					{
						component.objectInvDatabase.DestroyItem(invItem);
					}
					if (component.objectInvDatabase.isEmpty())
					{
						component.MakeChestNonInteractable();
					}
				}
			}
		}
	}

	[ClientRpc]
	public void RpcMakeChestNonInteractable(NetworkInstanceId chestID)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(chestID);
			if (gameObject != null)
			{
				ObjectReal component = gameObject.GetComponent<ObjectReal>();
				if (component != null)
				{
					component.MakeChestNonInteractable();
				}
			}
		}
	}

	public void TakeItemFromShop(Agent myAgent, string itemName, bool specialDatabase)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcTakeItemFromShop(myAgent.objectNetID, itemName, specialDatabase);
			}
			else
			{
				this.CallCmdTakeItemFromShop(myAgent.objectNetID, itemName, specialDatabase);
			}
		}
	}

	[Command]
	public void CmdTakeItemFromShop(NetworkInstanceId agentID, string itemName, bool specialDatabase)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (specialDatabase)
			{
				component.specialInvDatabase.DestroyItem(component.specialInvDatabase.FindItem(itemName));
			}
			else
			{
				component.inventory.DestroyItem(component.inventory.FindItem(itemName));
			}
			this.CallRpcTakeItemFromShop(agentID, itemName, specialDatabase);
		}
	}

	[ClientRpc]
	public void RpcTakeItemFromShop(NetworkInstanceId agentID, string itemName, bool specialDatabase)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(agentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				if (component != null)
				{
					if (specialDatabase)
					{
						if (component.specialInvDatabase != null)
						{
							InvItem invItem = component.specialInvDatabase.FindItem(itemName);
							if (invItem != null)
							{
								component.specialInvDatabase.DestroyItem(invItem);
							}
						}
						else
						{
							Debug.LogError("RpcTakeItemFromShop: Couldn't find SpecialInvDatabase");
						}
					}
					else
					{
						InvItem invItem2 = component.inventory.FindItem(itemName);
						if (invItem2 != null)
						{
							component.inventory.DestroyItem(invItem2);
						}
					}
				}
				else
				{
					Debug.LogError("RpcTakeItemFromShop: Couldn't find Agent");
				}
			}
		}
	}

	public void TakeItemFromAgent(Agent myAgent, string itemName)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcTakeItemFromAgent(myAgent.objectNetID, itemName);
			}
			else
			{
				this.CallCmdTakeItemFromAgent(myAgent.objectNetID, itemName);
			}
		}
	}

	[Command]
	public void CmdTakeItemFromAgent(NetworkInstanceId agentID, string itemName)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.inventory.DestroyItem(component.inventory.FindItem(itemName));
			this.CallRpcTakeItemFromAgent(agentID, itemName);
		}
	}

	[ClientRpc]
	public void RpcTakeItemFromAgent(NetworkInstanceId agentID, string itemName)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(agentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				if (component != null)
				{
					InvItem invItem = component.inventory.FindItem(itemName);
					if (invItem != null)
					{
						component.inventory.DestroyItem(component.inventory.FindItem(itemName));
					}
				}
			}
		}
	}

	public void SpawnExplosion(Explosion myExplosion)
	{
		if (this.gc.multiplayerMode && this.gc.loadComplete)
		{
			byte b = 0;
			if (myExplosion.explosionNetID == -1)
			{
				myExplosion.explosionNetID = global::UnityEngine.Random.Range(0, 10000);
			}
			string explosionType = myExplosion.explosionType;
			switch (explosionType)
			{
			case "Normal":
				b = 1;
				break;
			case "Big":
				b = 2;
				break;
			case "Huge":
				b = 3;
				break;
			case "Ridiculous":
				b = 4;
				break;
			case "EMP":
				b = 5;
				break;
			case "Knocker":
				b = 6;
				break;
			case "Dizzy":
				b = 7;
				break;
			case "Water":
				b = 8;
				break;
			case "Slime":
				b = 9;
				break;
			case "FireBomb":
				b = 10;
				break;
			case "Warp":
				b = 11;
				break;
			case "PowerSap":
				b = 12;
				break;
			case "MindControl":
				b = 13;
				break;
			case "Stomp":
				b = 14;
				break;
			}
			if (this.gc.serverPlayer)
			{
				Debug.Log(string.Concat(new object[] { "RpcSpawnExplosion normal ", myExplosion.explosionNetID, " - ", myExplosion.mustHitOnServer }));
				if (myExplosion.agent != null)
				{
					this.CallRpcSpawnExplosion(myExplosion.agent.objectNetID, myExplosion.tr.position, b, myExplosion.immediateHit, myExplosion.explosionNetID, myExplosion.mustHitOnServer, myExplosion.mustSpawnOnClients);
				}
				else
				{
					this.CallRpcSpawnExplosion(NetworkInstanceId.Invalid, myExplosion.tr.position, b, myExplosion.immediateHit, myExplosion.explosionNetID, myExplosion.mustHitOnServer, myExplosion.mustSpawnOnClients);
				}
			}
			else if (myExplosion.agent != null)
			{
				if (myExplosion.agent.localPlayer && !myExplosion.mustSpawnOnClients)
				{
					Debug.Log("CmdSpawnExplosion normal " + myExplosion.explosionNetID);
					this.CallCmdSpawnExplosion(myExplosion.agent.objectNetID, myExplosion.tr.position, b, myExplosion.immediateHit, myExplosion.explosionNetID, myExplosion.mustHitOnServer);
				}
				else if (myExplosion.mustHitOnServer && !myExplosion.mustSpawnOnClients)
				{
					Debug.Log("CmdSpawnExplosion mustHitOnServer " + myExplosion.explosionNetID);
					this.CallCmdSpawnExplosion(myExplosion.agent.objectNetID, myExplosion.tr.position, b, myExplosion.immediateHit, myExplosion.explosionNetID, false);
				}
			}
		}
	}

	private string GetExplosionType(byte explosionTypeByte)
	{
		string text = string.Empty;
		switch (explosionTypeByte)
		{
		case 1:
			text = "Normal";
			break;
		case 2:
			text = "Big";
			break;
		case 3:
			text = "Huge";
			break;
		case 4:
			text = "Ridiculous";
			break;
		case 5:
			text = "EMP";
			break;
		case 6:
			text = "Knocker";
			break;
		case 7:
			text = "Dizzy";
			break;
		case 8:
			text = "Water";
			break;
		case 9:
			text = "Slime";
			break;
		case 10:
			text = "FireBomb";
			break;
		case 11:
			text = "Warp";
			break;
		case 12:
			text = "PowerSap";
			break;
		case 13:
			text = "MindControl";
			break;
		case 14:
			text = "Stomp";
			break;
		}
		return text;
	}

	[Command]
	public void CmdSpawnExplosion(NetworkInstanceId agentID, Vector2 explosionPos, byte explosionTypeByte, bool immediateHit, int explosionNetID, bool mustHitOnServer)
	{
		Agent agent = null;
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		if (gameObject != null)
		{
			agent = gameObject.GetComponent<Agent>();
		}
		string explosionType = this.GetExplosionType(explosionTypeByte);
		Debug.Log(string.Concat(new object[] { "CmdSpawnExplosion ", explosionNetID, " - ", this.agent }));
		Explosion explosion = this.gc.spawnerMain.SpawnExplosion(agent, explosionPos, explosionType, immediateHit, explosionNetID, mustHitOnServer);
	}

	[ClientRpc]
	public void RpcSpawnExplosion(NetworkInstanceId agentID, Vector2 explosionPos, byte explosionTypeByte, bool immediateHit, int explosionNetID, bool mustHitOnServer, bool mustSpawnOnClients)
	{
		Agent agent = null;
		bool flag = false;
		Debug.Log("RpcSpawnExplosion " + explosionNetID);
		if (agentID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(agentID);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
				if (agent.localPlayer)
				{
					flag = true;
				}
			}
		}
		for (int i = 0; i < this.gc.explosionList.Count; i++)
		{
			if (this.gc.explosionList[i].explosionNetID == explosionNetID)
			{
				return;
			}
		}
		if (!this.gc.serverPlayer && (!flag || mustSpawnOnClients))
		{
			string explosionType = this.GetExplosionType(explosionTypeByte);
			this.gc.spawnerMain.SpawnExplosion(agent, explosionPos, explosionType, immediateHit, explosionNetID, mustHitOnServer, mustSpawnOnClients);
		}
		else if (!this.gc.serverPlayer && flag && mustHitOnServer)
		{
			string explosionType2 = this.GetExplosionType(explosionTypeByte);
			Explosion explosion = this.gc.spawnerMain.SpawnExplosion(agent, explosionPos, explosionType2, false, explosionNetID, mustHitOnServer, mustSpawnOnClients);
			explosion.circleCollider2D.gameObject.SetActive(false);
		}
	}

	[Command]
	public void CmdExplosionHitObject(NetworkInstanceId objectID, int explosionNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		PlayfieldObject playfieldObject = null;
		if (gameObject != null)
		{
			playfieldObject = gameObject.GetComponent<PlayfieldObject>();
		}
		Explosion explosion = null;
		for (int i = 0; i < this.gc.explosionList.Count; i++)
		{
			try
			{
				Debug.Log(string.Concat(new object[]
				{
					"Explosion[",
					i,
					"] ",
					this.gc.explosionList[i].explosionNetID
				}));
				if (this.gc.explosionList[i].explosionNetID == explosionNetID)
				{
					explosion = this.gc.explosionList[i];
					break;
				}
			}
			catch
			{
				Debug.LogError("CmdExplosionHitObject Error: " + this.gc.explosionList[i]);
			}
		}
		Debug.Log(string.Concat(new object[]
		{
			"CmdExplosionHitObject ",
			explosionNetID,
			" - ",
			explosion,
			" - ",
			playfieldObject,
			" - ",
			this.gc.explosionList.Count
		}));
		if (playfieldObject != null)
		{
			if (playfieldObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)playfieldObject;
				agent.SetJustHitByAgent(this.agent);
				agent.justHitByAgent2 = this.agent;
				agent.lastHitByAgent = this.agent;
			}
			else if (playfieldObject.playfieldObjectType == "ObjectReal")
			{
				ObjectReal objectReal = (ObjectReal)playfieldObject;
				objectReal.lastHitByAgent = this.agent;
			}
			explosion.ExplosionHit(playfieldObject.objectSprite.go, true);
		}
		else if (gameObject != null)
		{
			explosion.ExplosionHit(gameObject, true);
		}
	}

	[Command]
	public void CmdExplosionHitObject2(NetworkInstanceId objectID, int explosionNetID, Vector3 knockToPosition, int knockBackStrength, Vector3 otherObjectPos)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		PlayfieldObject playfieldObject = null;
		if (gameObject != null)
		{
			playfieldObject = gameObject.GetComponent<PlayfieldObject>();
		}
		Explosion explosion = null;
		for (int i = 0; i < this.gc.explosionList.Count; i++)
		{
			try
			{
				Debug.Log(string.Concat(new object[]
				{
					"Explosion[",
					i,
					"] ",
					this.gc.explosionList[i].explosionNetID
				}));
				if (this.gc.explosionList[i].explosionNetID == explosionNetID)
				{
					explosion = this.gc.explosionList[i];
					break;
				}
			}
			catch
			{
				Debug.LogError("CmdExplosionHitObject2 Error: " + this.gc.explosionList[i]);
			}
		}
		Debug.Log(string.Concat(new object[]
		{
			"CmdExplosionHitObject2 ",
			explosionNetID,
			" - ",
			explosion,
			" - ",
			playfieldObject,
			" - ",
			this.gc.explosionList.Count
		}));
		if (playfieldObject != null)
		{
			if (playfieldObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)playfieldObject;
				agent.SetJustHitByAgent(this.agent);
				agent.justHitByAgent2 = this.agent;
				agent.lastHitByAgent = this.agent;
				agent.tr.position = otherObjectPos;
				Vector3 vector = knockToPosition - agent.tr.position;
				vector.Normalize();
				float num = Mathf.Atan2(vector.y, vector.x) * 57.29578f;
				Quaternion quaternion = Quaternion.Euler(0f, 0f, num);
				Debug.Log(string.Concat(new object[]
				{
					"Agent KnockToPosition: ",
					knockToPosition,
					" - ",
					agent.tr.position,
					" - ",
					agent
				}));
				bool flag = true;
				if (explosion != null && explosion.explosionType == "MindControl")
				{
					flag = false;
				}
				if (this.agent.DontHitAlignedCheck(agent) && flag)
				{
					agent.movement.KnockBackBullet(quaternion, (float)knockBackStrength, true, this.agent);
				}
			}
			else if (playfieldObject.playfieldObjectType == "Item")
			{
				Item item = (Item)playfieldObject;
				item.tr.position = otherObjectPos;
				Vector3 vector2 = knockToPosition - item.tr.position;
				vector2.Normalize();
				float num2 = Mathf.Atan2(vector2.y, vector2.x) * 57.29578f;
				Quaternion quaternion2 = Quaternion.Euler(0f, 0f, num2);
				Debug.Log(string.Concat(new object[]
				{
					"Item KnockToPosition: ",
					knockToPosition,
					" - ",
					item.tr.position,
					" - ",
					quaternion2
				}));
				item.movement.KnockBackBullet(quaternion2, (float)knockBackStrength, true, this.agent);
			}
			explosion.ExplosionHit(playfieldObject.objectSprite.go, true);
		}
		else if (gameObject != null)
		{
			explosion.ExplosionHit(gameObject, true);
		}
	}

	[Command]
	public void CmdFireAddTimesDamaged(NetworkInstanceId fireID, int myTimes)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(fireID);
		if (gameObject != null)
		{
			Fire component = gameObject.GetComponent<Fire>();
			component.AddTimesDamaged(this.agent, myTimes);
		}
	}

	[Command]
	public void CmdDestroyFire(NetworkInstanceId fireID, bool puttingOut)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(fireID);
		if (gameObject != null)
		{
			Fire component = gameObject.GetComponent<Fire>();
			this.gc.audioHandler.Play(component, "Singe");
			component.puttingOutFire = puttingOut;
			component.DestroyMe();
		}
	}

	public void SpawnFire(Fire myFire, Agent fireAgent, Vector2 firePos, GameObject burningObject, bool noObject, bool oilFire, bool neverGoOut)
	{
		if (this.gc.multiplayerMode && this.gc.loadComplete)
		{
			int num = global::UnityEngine.Random.Range(0, 10000);
			if (myFire != null)
			{
				myFire.fireNetID = num;
			}
			NetworkInstanceId invalid = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			if (burningObject != null)
			{
				NetworkIdentity component = burningObject.GetComponent<NetworkIdentity>();
				if (component != null)
				{
					networkInstanceId = component.netId;
				}
				else if (!burningObject.CompareTag("Wall"))
				{
					networkInstanceId = burningObject.transform.parent.GetComponent<NetworkIdentity>().netId;
				}
			}
			if (!this.gc.serverPlayer)
			{
				if (fireAgent != null && fireAgent.localPlayer)
				{
					bool flag = false;
					if (burningObject != null)
					{
						if (burningObject.CompareTag("ObjectReal"))
						{
							ObjectReal component2 = burningObject.GetComponent<ObjectReal>();
							if (component2.simpleObject)
							{
								flag = true;
								this.gc.playerAgent.objectMult.CallCmdSpawnFireSimple(component2.tr.position, num);
							}
						}
						if (!flag)
						{
							this.CallCmdSpawnFire(firePos, networkInstanceId, noObject, num, oilFire, neverGoOut);
						}
					}
				}
			}
		}
	}

	[Command]
	public void CmdSpawnFire(Vector2 firePos, NetworkInstanceId burningObjectID, bool noObject, int fireNetID, bool oilFire, bool neverGoOut)
	{
		GameObject gameObject = null;
		if (burningObjectID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject2 = ClientScene.FindLocalObject(burningObjectID);
			if (gameObject2 != null)
			{
				gameObject = gameObject2.gameObject;
			}
		}
		Fire fire = this.gc.spawnerMain.SpawnFire(this.agent, gameObject, firePos, noObject, true, fireNetID, oilFire, neverGoOut);
	}

	[Command]
	public void CmdSpawnFireSimple(Vector2 firePos, int fireNetID)
	{
		GameObject gameObject = this.gc.tileInfo.IsOverlapping(firePos, "ObjectReal");
		if (gameObject == null)
		{
			GameObject gameObject2 = this.gc.tileInfo.IsOverlapping(firePos, "ObjectRealSprite");
			if (gameObject2 != null)
			{
				ObjectSprite component = gameObject2.GetComponent<ObjectSprite>();
				if (component != null)
				{
					gameObject = component.playFieldObject.go;
				}
			}
		}
		if (gameObject != null)
		{
			Fire fire = this.gc.spawnerMain.SpawnFire(this.agent, gameObject, firePos, false, true, fireNetID, false, false);
		}
	}

	public void SpawnGas(Gas myGas, PlayfieldObject gasObject, Vector2 gasPos, List<string> gasContents, Agent gasAgent)
	{
		if (this.gc.multiplayerMode)
		{
			string[] array = new string[10];
			int num = 0;
			foreach (string text in gasContents)
			{
				array[num] = text;
				num++;
			}
			NetworkInstanceId invalid = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			if (gasObject != null)
			{
				NetworkIdentity component = gasObject.GetComponent<NetworkIdentity>();
				networkInstanceId = component.netId;
			}
			if (!this.gc.serverPlayer)
			{
				if (gasAgent != null && gasAgent.localPlayer)
				{
					this.CallCmdSpawnGas(networkInstanceId, gasPos, array);
				}
			}
		}
	}

	[Command]
	public void CmdSpawnGas(NetworkInstanceId gasObjectID, Vector2 gasPos, string[] gasContentsArray)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < gasContentsArray.Length; i++)
		{
			if (gasContentsArray[i] != string.Empty && gasContentsArray[i] != null)
			{
				list.Add(gasContentsArray[i]);
			}
		}
		PlayfieldObject playfieldObject = null;
		if (gasObjectID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(gasObjectID);
			if (gameObject != null)
			{
				playfieldObject = gameObject.GetComponent<PlayfieldObject>();
			}
		}
		Gas gas = this.gc.spawnerMain.SpawnGas(playfieldObject, gasPos, list, this.agent);
	}

	[ClientRpc]
	public void RpcSpawnParticleEffect(string effectName, Vector2 effectPos)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnParticleEffect(effectName, new Vector3(effectPos.x, effectPos.y, 0f), 0f);
		}
	}

	[ClientRpc]
	public void RpcDestroyQuestMarker(NetworkInstanceId questMarkerObjectID)
	{
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.questMarkerList.Count; i++)
			{
				if (this.gc.questMarkerList[i].myObjectIDSaved == questMarkerObjectID)
				{
					global::UnityEngine.Object.Destroy(this.gc.questMarkerList[i]);
				}
			}
		}
	}

	[Command]
	public void CmdMakeNonFunctional(NetworkInstanceId objectID)
	{
		if (objectID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				ObjectReal component = gameObject.GetComponent<ObjectReal>();
				component.lastHitByAgent = this.agent;
				component.MakeNonFunctional(this.agent);
			}
		}
	}

	public void LoadItemsFromChest(PlayfieldObject myObject)
	{
	}

	public InvItem ReCreateItem(int k, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool canHaveExtraAmmo)
	{
		int[] array = new int[10];
		int[] array2 = new int[10];
		for (int i = 0; i < 10; i++)
		{
			try
			{
				if (chunksArray[k * 10 + i] != 0)
				{
					array[i] = chunksArray[k * 10 + i];
				}
			}
			catch
			{
			}
		}
		for (int j = 0; j < 10; j++)
		{
			try
			{
				if (sectorsArray[k * 10 + j] != 0)
				{
					array2[j] = sectorsArray[k * 10 + j];
				}
			}
			catch
			{
			}
		}
		return this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, array, array2, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
	}

	public InvItem ReCreateItem(int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool canHaveExtraAmmo)
	{
		List<string> list = new List<string>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		for (int i = 0; i < contentsArray.Length; i++)
		{
			if (contentsArray[i] != string.Empty && contentsArray[i] != null)
			{
				list.Add(contentsArray[i]);
			}
		}
		for (int j = 0; j < chunksArray.Length; j++)
		{
			if (chunksArray[j] != 0)
			{
				list2.Add(chunksArray[j]);
			}
		}
		for (int k = 0; k < sectorsArray.Length; k++)
		{
			if (sectorsArray[k] != 0)
			{
				list3.Add(sectorsArray[k]);
			}
		}
		InvItem invItem = new InvItem();
		invItem.itemNetID = itemNetID;
		invItem.invItemName = itemName;
		invItem.invItemCount = itemCount;
		invItem.contents = list;
		invItem.SetupDetails(notNew);
		invItem.canHaveExtraAmmo = canHaveExtraAmmo;
		invItem.chunks = list2;
		invItem.sectors = list3;
		invItem.slotNum = slotNumber;
		invItem.itemType = itemType;
		invItem.isWeapon = isWeapon;
		invItem.tiedToItemCode = tiedToItemCode;
		invItem.identifiedContents = identifiedContents;
		invItem.specificChunk = specificChunk;
		invItem.specificSector = specificSector;
		if (invItem.contents.Contains("AmmoCapacityMod") && invItem.initCount == invItem.maxAmmo)
		{
			invItem.maxAmmo = (int)((float)invItem.maxAmmo * 1.4f);
			invItem.itemValue = (int)((float)invItem.itemValue * 1.4f);
		}
		return invItem;
	}

	[Command]
	public void CmdDestroyItemFromClient(NetworkInstanceId itemID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(itemID);
		if (gameObject != null)
		{
			Item component = gameObject.GetComponent<Item>();
			component.DestroyMe();
		}
	}

	[ClientRpc]
	public void RpcSubtractFromItemCount(string itemName, int amount)
	{
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.agent.inventory.InvItemList.Count; i++)
			{
				InvItem invItem = this.agent.inventory.InvItemList[i];
				if (invItem.invItemName == itemName)
				{
					if (invItem.hasCharges)
					{
						if (invItem.invItemCount == 1)
						{
							invItem.invItemCount = 0;
						}
						else
						{
							this.agent.inventory.SubtractFromItemCount(invItem, amount);
						}
					}
					else
					{
						this.agent.inventory.SubtractFromItemCount(invItem, amount);
					}
					break;
				}
			}
		}
	}

	public void SubtractFromItemCount(int itemNetID, int amount)
	{
		for (int i = 0; i < this.agent.inventory.InvItemList.Count; i++)
		{
			InvItem invItem = this.agent.inventory.InvItemList[i];
			if (invItem.itemNetID == itemNetID)
			{
				if (invItem.hasCharges)
				{
					if (invItem.invItemCount == 1)
					{
						invItem.invItemCount = 0;
					}
					else
					{
						this.agent.inventory.SubtractFromItemCount(invItem, amount);
					}
				}
				else
				{
					this.agent.inventory.SubtractFromItemCount(invItem, amount);
				}
				break;
			}
		}
	}

	public void AddItemsPlayerStart()
	{
		if (this.gc.multiplayerMode && !this.agent.isDummy && !this.gc.serverPlayer)
		{
			string[] array = new string[25];
			int[] array2 = new int[25];
			for (int i = 0; i < this.agent.inventory.InvItemList.Count; i++)
			{
				array[i] = this.agent.inventory.InvItemList[i].invItemName;
				this.agent.inventory.InvItemList[i].itemNetID = global::UnityEngine.Random.Range(0, 10000);
				array2[i] = this.agent.inventory.InvItemList[i].itemNetID;
			}
			if (this.agent.localPlayer)
			{
				this.CallCmdAddItemsPlayerStart(array, array2);
			}
		}
	}

	[Command]
	public void CmdAddItemsPlayerStart(string[] itemArray, int[] itemNetIDArray)
	{
		if (!this.agent.inventory.createdInventory)
		{
			this.agent.inventory.CreateInventory();
		}
		for (int i = 0; i < itemArray.Length; i++)
		{
			if (itemArray[i] != string.Empty && itemArray[i] != null)
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = itemArray[i];
				invItem.SetupDetails(false);
				invItem.invItemCount = invItem.initCount;
				invItem.itemNetID = itemNetIDArray[i];
				invItem.startingItem = true;
				this.agent.inventory.InvItemList[i] = invItem;
			}
		}
	}

	public void AddTraitsPlayerStart()
	{
		if (this.gc.multiplayerMode && !this.agent.isDummy && !this.gc.serverPlayer)
		{
			string[] array = new string[this.agent.statusEffects.TraitList.Count];
			for (int i = 0; i < this.agent.statusEffects.TraitList.Count; i++)
			{
				if (!this.agent.statusEffects.hasStatusEffect(array[i]))
				{
					array[i] = this.agent.statusEffects.TraitList[i].traitName;
				}
			}
			if (this.agent.localPlayer)
			{
				this.CallCmdAddTraitsPlayerStart(array, this.agent.strengthStatMod, this.agent.enduranceStatMod, this.agent.accuracyStatMod, this.agent.speedStatMod);
			}
		}
	}

	[Command]
	public void CmdAddTraitsPlayerStart(string[] traitArray, int strength, int endurance, int accuracy, int speed)
	{
		for (int i = 0; i < traitArray.Length; i++)
		{
			if (traitArray[i] != string.Empty && traitArray[i] != null)
			{
				this.agent.statusEffects.AddTrait(traitArray[i]);
			}
		}
		this.agent.strengthStatMod = strength;
		this.agent.enduranceStatMod = endurance;
		this.agent.accuracyStatMod = accuracy;
		this.agent.speedStatMod = speed;
	}

	public void AddItem(InvItem invItem, int fromClientOrServer)
	{
		if (this.gc.multiplayerMode && !this.agent.isDummy)
		{
			bool flag = false;
			if (fromClientOrServer == 1)
			{
				flag = true;
			}
			if (fromClientOrServer == 2)
			{
			}
			string[] array = new string[10];
			int[] array2 = new int[10];
			int[] array3 = new int[10];
			int num = 0;
			foreach (string text in invItem.contents)
			{
				array[num] = text;
				num++;
			}
			num = 0;
			foreach (int num2 in invItem.sectors)
			{
				array2[num] = num2;
				num++;
			}
			num = 0;
			foreach (int num3 in invItem.chunks)
			{
				array3[num] = num3;
				num++;
			}
			if (this.gc.serverPlayer)
			{
				Debug.Log(string.Concat(new object[] { "RpcAddItem ", invItem.invItemName, " - ", invItem.itemNetID }));
				this.CallRpcAddItem(invItem.itemNetID, invItem.invItemName, invItem.invItemCount, array, array3, array2, invItem.slotNum, true, false, invItem.itemType, invItem.isWeapon, invItem.tiedToItemCode, invItem.identifiedContents, invItem.specificChunk, invItem.specificSector, flag, invItem.canHaveExtraAmmo);
			}
			else
			{
				Debug.Log(string.Concat(new object[] { "CmdAddItem ", invItem.invItemName, " - ", invItem.itemNetID }));
				this.CallCmdAddItem(invItem.itemNetID, invItem.invItemName, invItem.invItemCount, array, array3, array2, invItem.slotNum, true, false, invItem.itemType, invItem.isWeapon, invItem.tiedToItemCode, invItem.identifiedContents, invItem.specificChunk, invItem.specificSector, invItem.canHaveExtraAmmo);
			}
		}
	}

	[Command]
	public void CmdAddItem(int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool canHaveExtraAmmo)
	{
		InvItem invItem = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
		Debug.Log(string.Concat(new object[] { this.agent, " ADD ITEM ", invItem.invItemName, " (", invItem.itemNetID, ")" }));
		this.agent.inventory.AddItem(invItem, 1);
		invItem.agent = this.agent;
		invItem.database = this.agent.inventory;
	}

	[ClientRpc]
	public void RpcAddItem(int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool fromClient, bool canHaveExtraAmmo)
	{
		if (!this.gc.serverPlayer && (!fromClient || !this.agent.localPlayer))
		{
			InvItem invItem = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
			Debug.Log(string.Concat(new object[] { this.agent, " ADD ITEM ", invItem.invItemName, " (", invItem.itemNetID, ")" }));
			this.agent.inventory.AddItemOrDrop(invItem, 2);
			invItem.agent = this.agent;
			invItem.database = this.agent.inventory;
		}
	}

	public void GiveItem(InvItem invItem, Agent otherAgent)
	{
		string[] array = new string[10];
		int[] array2 = new int[10];
		int[] array3 = new int[10];
		int num = 0;
		foreach (string text in invItem.contents)
		{
			array[num] = text;
			num++;
		}
		num = 0;
		foreach (int num2 in invItem.sectors)
		{
			array2[num] = num2;
			num++;
		}
		num = 0;
		foreach (int num3 in invItem.chunks)
		{
			array3[num] = num3;
			num++;
		}
		int invItemCount = invItem.invItemCount;
		Debug.Log(string.Concat(new object[] { "CmdGiveItem (Client): ", invItem.itemNetID, " - ", invItem.invItemName, " - ", invItemCount }));
		this.CallCmdGiveItem(invItemCount, invItem.itemNetID, invItem.invItemName, invItem.invItemCount, array, array3, array2, invItem.slotNum, true, false, invItem.itemType, invItem.isWeapon, invItem.tiedToItemCode, invItem.identifiedContents, invItem.specificChunk, invItem.specificSector, otherAgent.objectNetID, invItem.canHaveExtraAmmo);
	}

	[Command]
	public void CmdGiveItem(int amountAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, NetworkInstanceId otherAgentID, bool canHaveExtraAmmo)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			InvItem invItem = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
			Debug.Log("CmdGiveItem " + itemName);
			this.agent.inventory.GiveItem(invItem, component);
		}
	}

	public void TakeItemFromPlayer(InvItem invItem, int stoleItemCount, Agent otherAgent)
	{
		string[] array = new string[10];
		int[] array2 = new int[10];
		int[] array3 = new int[10];
		int num = 0;
		foreach (string text in invItem.contents)
		{
			array[num] = text;
			num++;
		}
		num = 0;
		foreach (int num2 in invItem.sectors)
		{
			array2[num] = num2;
			num++;
		}
		num = 0;
		foreach (int num3 in invItem.chunks)
		{
			array3[num] = num3;
			num++;
		}
		int invItemCount = invItem.invItemCount;
		if (!this.gc.serverPlayer)
		{
			Debug.Log(string.Concat(new object[] { "CmdTakeItemFromPlayer: ", invItem.itemNetID, " - ", invItem.invItemName, " - ", invItemCount }));
			this.CallCmdTakeItemFromPlayer(invItemCount, invItem.itemNetID, invItem.invItemName, invItem.invItemCount, array, array3, array2, invItem.slotNum, true, false, invItem.itemType, invItem.isWeapon, invItem.tiedToItemCode, invItem.identifiedContents, invItem.specificChunk, invItem.specificSector, otherAgent.objectNetID, stoleItemCount, invItem.canHaveExtraAmmo);
		}
		else
		{
			this.CallRpcTakeItemFromPlayer(invItemCount, invItem.itemNetID, invItem.invItemName, invItem.invItemCount, array, array3, array2, invItem.slotNum, true, false, invItem.itemType, invItem.isWeapon, invItem.tiedToItemCode, invItem.identifiedContents, invItem.specificChunk, invItem.specificSector, otherAgent.objectNetID, stoleItemCount, invItem.canHaveExtraAmmo);
		}
	}

	[Command]
	public void CmdTakeItemFromPlayer(int amountAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, NetworkInstanceId otherAgentID, int stoleItemCount, bool canHaveExtraAmmo)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			InvItem invItem = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
			invItem.invItemCount = stoleItemCount;
			invItem.ShowPickingUpText(component);
			component.inventory.AddItem(invItem);
			this.agent.inventory.SubtractFromItemCount(this.agent.inventory.FindItem(itemName), itemCount);
			if (component.isPlayer == 0)
			{
				component.SetStealingFromAgent(this.agent);
				if (component.relationships.GetRel(this.agent) != "Hateful")
				{
					component.relationships.SetRel(this.agent, "Hateful");
					component.relationships.AddRelHate(this.agent, 5);
				}
			}
		}
	}

	[Command]
	public void CmdTakeItemFromPlayerFail(NetworkInstanceId otherAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.SetStealingFromAgent(this.agent);
			if (component.relationships.GetRel(this.agent) != "Hateful")
			{
				component.relationships.SetRel(this.agent, "Hateful");
				component.relationships.AddRelHate(this.agent, 5);
			}
		}
	}

	[ClientRpc]
	public void RpcTakeItemFromPlayer(int amountAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, NetworkInstanceId otherAgentID, int stoleItemCount, bool canHaveExtraAmmo)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				InvItem invItem = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
				invItem.invItemCount = stoleItemCount;
				invItem.ShowPickingUpText(component);
				component.inventory.AddItem(invItem);
				this.agent.inventory.SubtractFromItemCount(this.agent.inventory.FindItem(itemName), itemCount);
				if (component.isPlayer == 0)
				{
					component.SetStealingFromAgent(this.agent);
					if (component.relationships.GetRel(this.agent) != "Hateful")
					{
						component.relationships.SetRel(this.agent, "Hateful");
						component.relationships.AddRelHate(this.agent, 5);
					}
				}
			}
		}
		else
		{
			GameObject gameObject2 = NetworkServer.FindLocalObject(otherAgentID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				InvItem invItem2 = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
				invItem2.invItemCount = stoleItemCount;
				invItem2.ShowPickingUpText(component2);
			}
		}
	}

	public void DropItem(InvItem invItem, int amountToDrop, bool actionsAfterDrop, Vector2 teleportingItemLocation)
	{
		string[] array = new string[10];
		int[] array2 = new int[10];
		int[] array3 = new int[10];
		int num = 0;
		foreach (string text in invItem.contents)
		{
			array[num] = text;
			num++;
		}
		num = 0;
		foreach (int num2 in invItem.sectors)
		{
			array2[num] = num2;
			num++;
		}
		num = 0;
		foreach (int num3 in invItem.chunks)
		{
			array3[num] = num3;
			num++;
		}
		int num4 = invItem.invItemCount - amountToDrop;
		Debug.Log(string.Concat(new object[] { "CmdDropItem (Client): ", invItem.itemNetID, " - ", invItem.invItemName, " - ", amountToDrop, " - ", num4 }));
		this.CallCmdDropItem(amountToDrop, num4, actionsAfterDrop, invItem.itemNetID, invItem.invItemName, invItem.invItemCount, array, array3, array2, invItem.slotNum, true, false, invItem.itemType, invItem.isWeapon, invItem.tiedToItemCode, invItem.identifiedContents, invItem.specificChunk, invItem.specificSector, teleportingItemLocation, invItem.canHaveExtraAmmo);
	}

	[Command]
	public void CmdDropItem(int amountToDrop, int amountAfterDrop, bool actionsAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, Vector2 teleportingItemLocation, bool canHaveExtraAmmo)
	{
		InvItem invItem = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
		Debug.Log("CmdDropItem");
		if (amountToDrop == 0)
		{
			this.DestroyItem(itemNetID);
			Item item = this.agent.inventory.DropItem(invItem, actionsAfterDrop, teleportingItemLocation);
			Debug.Log(string.Concat(new object[] { "Item: ", itemNetID, " - ", item.itemName }));
		}
		else
		{
			if (amountAfterDrop <= 0)
			{
				this.DestroyItem(itemNetID);
			}
			Item item = this.agent.inventory.DropItemAmount(invItem, amountToDrop, actionsAfterDrop, teleportingItemLocation);
			Debug.Log(string.Concat(new object[] { "Item: ", itemNetID, " - ", item.itemName, " - ", amountToDrop }));
		}
	}

	public void SpillItem(InvItem invItem)
	{
		string[] array = new string[10];
		int[] array2 = new int[10];
		int[] array3 = new int[10];
		int num = 0;
		foreach (string text in invItem.contents)
		{
			array[num] = text;
			num++;
		}
		num = 0;
		foreach (int num2 in invItem.sectors)
		{
			array2[num] = num2;
			num++;
		}
		num = 0;
		foreach (int num3 in invItem.chunks)
		{
			array3[num] = num3;
			num++;
		}
		Debug.Log(string.Concat(new object[] { "CmdDropItem (Client): ", invItem.itemNetID, " - ", invItem.invItemName }));
		this.CallCmdSpillItem(invItem.itemNetID, invItem.invItemName, invItem.invItemCount, array, array3, array2, invItem.slotNum, true, false, invItem.itemType, invItem.isWeapon, invItem.tiedToItemCode, invItem.identifiedContents, invItem.specificChunk, invItem.specificSector, invItem.canHaveExtraAmmo);
	}

	public void SpillMultipleItems(List<InvItem> invItemList)
	{
		int[] array = new int[25];
		string[] array2 = new string[25];
		int[] array3 = new int[25];
		int[] array4 = new int[25];
		string[] array5 = new string[25];
		bool[] array6 = new bool[25];
		int[] array7 = new int[25];
		bool[] array8 = new bool[25];
		int[] array9 = new int[25];
		int[] array10 = new int[25];
		bool[] array11 = new bool[25];
		string[] array12 = new string[25];
		string[] array13 = new string[25];
		string[] array14 = new string[25];
		int[] array15 = new int[250];
		int[] array16 = new int[250];
		for (int i = 0; i < invItemList.Count; i++)
		{
			int num = 0;
			foreach (int num2 in invItemList[i].sectors)
			{
				array15[i * 10 + num] = num2;
				num++;
			}
			num = 0;
			foreach (int num3 in invItemList[i].chunks)
			{
				array16[i * 10 + num] = num3;
				num++;
			}
			if (invItemList[i].contents.Count > 0)
			{
				array12[i] = invItemList[i].contents[0];
			}
			if (invItemList[i].contents.Count > 1)
			{
				array13[i] = invItemList[i].contents[1];
			}
			if (invItemList[i].contents.Count > 2)
			{
				array14[i] = invItemList[i].contents[2];
			}
			array[i] = invItemList[i].itemNetID;
			array2[i] = invItemList[i].invItemName;
			array3[i] = invItemList[i].invItemCount;
			array4[i] = invItemList[i].slotNum;
			array5[i] = invItemList[i].itemType;
			array6[i] = invItemList[i].isWeapon;
			array7[i] = invItemList[i].tiedToItemCode;
			array8[i] = invItemList[i].identifiedContents;
			array9[i] = invItemList[i].specificChunk;
			array10[i] = invItemList[i].specificSector;
			array11[i] = invItemList[i].canHaveExtraAmmo;
		}
		this.CallCmdSpillMultipleItems(array, array2, array3, array12, array13, array14, array16, array15, array4, true, false, array5, array6, array7, array8, array9, array10, array11);
	}

	[Command]
	public void CmdSpillItem(int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool canHaveExtraAmmo)
	{
		InvItem invItem = this.ReCreateItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
		Debug.Log("CmdSpillItem " + itemName);
		this.DestroyItem(itemNetID);
		Vector2 vector = this.agent.tr.position;
		if (this.agent.FellInHole())
		{
			vector = this.gc.tileInfo.FindLocationNearLocation(this.agent.mostRecentLandPos2, null, 0.96f, 1.6f, false, false);
		}
		if (invItem.invItemName != string.Empty && invItem.invItemName != null && !invItem.CantDrop(this.agent))
		{
			Item item = this.gc.spawnerMain.SpillItem(vector, invItem);
			item.SetCantPickUp(false);
			item.source = this.agent;
		}
	}

	[Command]
	public void CmdSpillMultipleItems(int[] itemNetID, string[] itemName, int[] itemCount, string[] contentsArray, string[] contentsArray2, string[] contentsArray3, int[] chunksArray, int[] sectorsArray, int[] slotNumber, bool notNew, bool puttingBack, string[] itemType, bool[] isWeapon, int[] tiedToItemCode, bool[] identifiedContents, int[] specificChunk, int[] specificSector, bool[] canHaveExtraAmmo)
	{
		for (int i = 0; i < itemNetID.Length; i++)
		{
			string[] array = new string[]
			{
				contentsArray[i],
				contentsArray2[i],
				contentsArray3[i]
			};
			InvItem invItem = this.ReCreateItem(i, itemNetID[i], itemName[i], itemCount[i], array, chunksArray, sectorsArray, slotNumber[i], notNew, puttingBack, itemType[i], isWeapon[i], tiedToItemCode[i], identifiedContents[i], specificChunk[i], specificSector[i], canHaveExtraAmmo[i]);
			this.DestroyItem(itemNetID[i]);
			Vector2 vector = this.agent.tr.position;
			if (this.agent.FellInHole())
			{
				vector = this.gc.tileInfo.FindLocationNearLocation(this.agent.mostRecentLandPos2, null, 0.96f, 1.6f, false, false);
			}
			if (invItem.invItemName != string.Empty && invItem.invItemName != null && !invItem.CantDrop(this.agent))
			{
				Item item = this.gc.spawnerMain.SpillItem(vector, invItem);
				item.SetCantPickUp(false);
				item.source = this.agent;
				item.dontStealFromGround = true;
			}
		}
	}

	public void DestroyInvItem(InvItem myItem)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcDestroyInvItem(myItem.itemNetID);
			}
			else if (this.agent.localPlayer)
			{
				this.CallCmdDestroyInvItem(myItem.itemNetID);
			}
		}
	}

	public void DestroyItem(int itemNetID)
	{
		if (this.agent.inventory != null && this.agent.inventory.InvItemList != null)
		{
			for (int i = 0; i < this.agent.inventory.InvItemList.Count; i++)
			{
				if (this.agent.inventory.InvItemList[i].itemNetID == itemNetID)
				{
					this.agent.inventory.DestroyItem(this.agent.inventory.InvItemList[i]);
					break;
				}
			}
		}
	}

	[Command]
	public void CmdDestroyInvItem(int itemNetID)
	{
		this.DestroyItem(itemNetID);
	}

	[ClientRpc]
	public void RpcDestroyInvItem(int itemNetID)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.DestroyItem(itemNetID);
		}
	}

	public void DestroyInvItemByName(InvItem myItem)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcDestroyInvItemByName(myItem.invItemName);
			}
			else if (this.agent.localPlayer)
			{
				this.CallCmdDestroyInvItemByName(myItem.invItemName);
			}
		}
	}

	[Command]
	public void CmdDestroyInvItemByName(string invItemName)
	{
		bool flag = false;
		foreach (InvItem invItem in this.agent.inventory.InvItemList)
		{
			if (invItem.invItemName == invItemName && !flag)
			{
				flag = true;
				this.agent.inventory.DestroyItem(invItem);
			}
		}
	}

	[ClientRpc]
	public void RpcDestroyInvItemByName(string invItemName)
	{
		if (!this.gc.serverPlayer)
		{
			bool flag = false;
			foreach (InvItem invItem in this.agent.inventory.InvItemList)
			{
				if (invItem.invItemName == invItemName && !flag)
				{
					flag = true;
					this.agent.inventory.DestroyItem(invItem);
				}
			}
		}
	}

	public void EquipItem(InvItem invItem, bool sfx)
	{
		if (this.gc.multiplayerMode)
		{
			this.equipSfx = sfx;
			if (!this.gc.loadComplete)
			{
				this.equipSfx = false;
			}
			if (this.endOfFrameWeapon == null && this.endOfFrameArmor == null && this.endOfFrameArmorHead == null)
			{
				base.StartCoroutine(this.EquipItemB());
			}
			if (invItem.isWeapon)
			{
				this.endOfFrameWeapon = invItem;
			}
			else if (invItem.isArmor)
			{
				this.endOfFrameArmor = invItem;
			}
			else if (invItem.isArmorHead)
			{
				this.endOfFrameArmorHead = invItem;
			}
		}
	}

	private IEnumerator EquipItemB()
	{
		yield return new WaitForEndOfFrame();
		if (this.endOfFrameWeapon != null)
		{
			this.EquipItemC(this.endOfFrameWeapon);
		}
		if (this.endOfFrameArmor != null)
		{
			this.EquipItemC(this.endOfFrameArmor);
		}
		if (this.endOfFrameArmorHead != null)
		{
			this.EquipItemC(this.endOfFrameArmorHead);
		}
		this.endOfFrameWeapon = null;
		this.endOfFrameArmor = null;
		this.endOfFrameArmorHead = null;
		yield break;
	}

	public void EquipItemC(InvItem invItem)
	{
		if (!(invItem.invItemName == "TossItem"))
		{
			if (invItem.contents.Count == 0)
			{
				if (this.gc.serverPlayer)
				{
					if (this.agent.localPlayer || this.gc.loadComplete)
					{
						this.CallRpcEquipItem(invItem.invItemName, this.equipSfx);
					}
				}
				else if (this.agent.localPlayer)
				{
					this.CallCmdEquipItem(invItem.invItemName, this.equipSfx);
				}
			}
			else
			{
				string[] array = new string[10];
				int num = 0;
				foreach (string text in invItem.contents)
				{
					array[num] = text;
					num++;
				}
				if (this.gc.serverPlayer)
				{
					this.CallRpcEquipItemWithContent(invItem.invItemName, array, this.equipSfx);
				}
				else if (this.agent.localPlayer)
				{
					Debug.Log(string.Concat(new object[] { "CmdEquipItemWithContents ", invItem.invItemName, " - ", this.agent }));
					this.CallCmdEquipItemWithContent(invItem.invItemName, array, this.equipSfx);
				}
			}
		}
	}

	public void EquipItem2(string itemName, string[] itemContent, string spriteName, NetworkInstanceId hoistingObjectID, bool sfx)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.invItemCount = 1000;
		if (itemContent != null)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < itemContent.Length; i++)
			{
				if (itemContent[i] != string.Empty && itemContent[i] != null)
				{
					list.Add(itemContent[i]);
				}
			}
			invItem.contents = list;
		}
		invItem.SetupDetails(false);
		if (spriteName != null && spriteName != string.Empty)
		{
			invItem.spriteName = spriteName;
		}
		if (hoistingObjectID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = NetworkServer.FindLocalObject(hoistingObjectID);
			if (gameObject != null)
			{
				this.agent.hoistingObject = gameObject.GetComponent<ObjectReal>();
				this.agent.isHoisting = true;
			}
		}
		if (invItem.invItemName == "WaterPistol")
		{
			invItem.itemType = "WeaponProjectile";
			invItem.isWeapon = true;
			invItem.invItemCount = 100;
		}
		if (invItem.isWeapon)
		{
			this.agent.inventory.EquipWeapon(invItem, sfx);
		}
		else if (invItem.isArmor)
		{
			this.agent.inventory.EquipArmor(invItem, sfx);
		}
		else if (invItem.isArmorHead)
		{
			this.agent.inventory.EquipArmorHead(invItem, sfx);
		}
	}

	[Command]
	public void CmdDepleteMelee(NetworkInstanceId agentID, int amount)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.inventory.DepleteMelee(amount);
		}
	}

	public void LoadEquippedWeaponContent()
	{
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent != this.agent && agent.inventory.equippedWeapon != null && agent.inventory.equippedWeapon.contents.Count > 0)
			{
				string[] array = new string[10];
				int num = 0;
				foreach (string text in agent.inventory.equippedWeapon.contents)
				{
					array[num] = text;
					num++;
				}
				agent.objectMult.CallRpcEquipItemWithContent(agent.inventory.equippedWeapon.invItemName, array, false);
			}
		}
	}

	[Command]
	public void CmdEquipItem(string itemName, bool sfx)
	{
		this.EquipItem2(itemName, null, string.Empty, NetworkInstanceId.Invalid, sfx);
	}

	[ClientRpc]
	public void RpcEquipItem(string itemName, bool sfx)
	{
		if (!this.gc.serverPlayer && !base.isLocalPlayer)
		{
			this.EquipItem2(itemName, null, string.Empty, NetworkInstanceId.Invalid, sfx);
		}
	}

	[Command]
	public void CmdEquipItemWithContent(string itemName, string[] itemContent, bool sfx)
	{
		this.EquipItem2(itemName, itemContent, string.Empty, NetworkInstanceId.Invalid, sfx);
	}

	[ClientRpc]
	public void RpcEquipItemWithContent(string itemName, string[] itemContent, bool sfx)
	{
		if (!this.gc.serverPlayer && !base.isLocalPlayer)
		{
			this.EquipItem2(itemName, itemContent, string.Empty, NetworkInstanceId.Invalid, sfx);
		}
	}

	[Command]
	public void CmdEquipTossItem(string itemName, string spriteName, NetworkInstanceId hoistingObjectID)
	{
		this.EquipItem2(itemName, null, spriteName, hoistingObjectID, true);
	}

	[ClientRpc]
	public void RpcEquipTossItem(string itemName, string spriteName, NetworkInstanceId hoistingObjectID)
	{
		if (!this.gc.serverPlayer && !base.isLocalPlayer)
		{
			this.EquipItem2(itemName, null, spriteName, hoistingObjectID, true);
		}
	}

	public void UnequipItem(InvItem invItem)
	{
		if (this.gc.serverPlayer)
		{
			if (invItem.isArmor)
			{
				this.CallRpcUnequipArmor();
			}
			else if (invItem.isArmorHead)
			{
				this.CallRpcUnequipArmorHead();
			}
		}
		else if (this.agent.localPlayer)
		{
			if (invItem.isArmor)
			{
				this.CallCmdUnequipArmor();
			}
			else if (invItem.isArmorHead)
			{
				this.CallCmdUnequipArmorHead();
			}
		}
	}

	[Command]
	public void CmdUnequipArmor()
	{
		this.agent.inventory.UnequipArmor();
	}

	[ClientRpc]
	public void RpcUnequipArmor()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.inventory.UnequipArmor();
		}
	}

	[Command]
	public void CmdUnequipArmorHead()
	{
		this.agent.inventory.UnequipArmorHead();
	}

	[ClientRpc]
	public void RpcUnequipArmorHead()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.inventory.UnequipArmorHead();
		}
	}

	[ClientRpc]
	public void RpcIdentifySyringe(string myEffect)
	{
		if (this.agent.localPlayer)
		{
			this.agent.statusEffects.IdentifySyringe(myEffect);
		}
	}

	public void HideGun()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				if (this.agent.localPlayer || this.gc.loadComplete)
				{
					this.CallRpcHideGun();
				}
			}
			else if (this.agent.localPlayer)
			{
				this.CallCmdHideGun();
			}
		}
	}

	[Command]
	public void CmdHideGun()
	{
		this.agent.gun.HideGun();
	}

	[ClientRpc]
	public void RpcHideGun()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.gun.HideGun();
		}
	}

	[ClientRpc]
	public void RpcFillWaterPistol(string myStatusEffect)
	{
		if (this.agent.localPlayer)
		{
			InvItem invItem = this.agent.inventory.FindItem("WaterPistol");
			if (invItem != null && !invItem.isWeapon)
			{
				invItem.itemFunctions.AddToWaterPistol(invItem, this.agent, myStatusEffect, true, true);
			}
		}
	}

	[ClientRpc]
	public void RpcDestroyExtraLight()
	{
		if (!this.gc.serverPlayer && this.agent.extraLight != null)
		{
			global::UnityEngine.Object.Destroy(this.agent.extraLight);
		}
	}

	public void SetStrength(int strengthNum)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.agent.isBackup)
			{
				try
				{
					Agent fromBackupAgent = this.GetFromBackupAgent();
					if (this.gc.serverPlayer)
					{
						fromBackupAgent.objectMult.CallRpcSetStrengthBackup(strengthNum);
					}
					else
					{
						fromBackupAgent.objectMult.CallCmdSetStrengthBackup(strengthNum);
					}
				}
				catch
				{
				}
			}
			else if (this.gc.serverPlayer)
			{
				this.CallRpcSetStrength(strengthNum);
			}
			else
			{
				this.CallCmdSetStrength(strengthNum);
			}
		}
	}

	[ClientRpc]
	public void RpcSetStrength(int strengthNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.SetStrength(strengthNum);
		}
	}

	[Command]
	public void CmdSetStrength(int strengthNum)
	{
		this.agent.SetStrength(strengthNum);
		this.CallRpcSetStrength(strengthNum);
	}

	[ClientRpc]
	public void RpcSetStrengthBackup(int strengthNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			try
			{
				Agent backupAgent = this.GetBackupAgent();
				backupAgent.SetStrength(strengthNum);
			}
			catch
			{
			}
		}
	}

	[Command]
	public void CmdSetStrengthBackup(int strengthNum)
	{
		try
		{
			Agent backupAgent = this.GetBackupAgent();
			backupAgent.SetStrength(strengthNum);
			this.CallRpcSetStrengthBackup(strengthNum);
		}
		catch
		{
		}
	}

	public void SetAccuracy(int accuracyNum)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.agent.isBackup)
			{
				try
				{
					Agent fromBackupAgent = this.GetFromBackupAgent();
					if (this.gc.serverPlayer)
					{
						fromBackupAgent.objectMult.CallRpcSetAccuracyBackup(accuracyNum);
					}
					else
					{
						fromBackupAgent.objectMult.CallCmdSetAccuracyBackup(accuracyNum);
					}
				}
				catch
				{
				}
			}
			else if (this.gc.serverPlayer)
			{
				this.CallRpcSetAccuracy(accuracyNum);
			}
			else
			{
				this.CallCmdSetAccuracy(accuracyNum);
			}
		}
	}

	[ClientRpc]
	public void RpcSetAccuracy(int accuracyNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.SetAccuracy(accuracyNum);
		}
	}

	[Command]
	public void CmdSetAccuracy(int accuracyNum)
	{
		this.agent.SetAccuracy(accuracyNum);
		this.CallRpcSetAccuracy(accuracyNum);
	}

	[ClientRpc]
	public void RpcSetAccuracyBackup(int accuracyNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			try
			{
				Agent backupAgent = this.GetBackupAgent();
				backupAgent.SetAccuracy(accuracyNum);
			}
			catch
			{
			}
		}
	}

	[Command]
	public void CmdSetAccuracyBackup(int accuracyNum)
	{
		try
		{
			Agent backupAgent = this.GetBackupAgent();
			backupAgent.SetAccuracy(accuracyNum);
			this.CallRpcSetAccuracyBackup(accuracyNum);
		}
		catch
		{
		}
	}

	public void SetEndurance(int enduranceNum)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.agent.isBackup)
			{
				try
				{
					Agent fromBackupAgent = this.GetFromBackupAgent();
					if (this.gc.serverPlayer)
					{
						fromBackupAgent.objectMult.CallRpcSetEnduranceBackup(enduranceNum);
					}
					else
					{
						fromBackupAgent.objectMult.CallCmdSetEnduranceBackup(enduranceNum);
					}
				}
				catch
				{
				}
			}
			else if (this.gc.serverPlayer)
			{
				this.CallRpcSetEndurance(enduranceNum);
			}
			else
			{
				this.CallCmdSetEndurance(enduranceNum);
			}
		}
	}

	[ClientRpc]
	public void RpcSetEndurance(int enduranceNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.SetEndurance(enduranceNum);
		}
	}

	[Command]
	public void CmdSetEndurance(int enduranceNum)
	{
		this.agent.SetEndurance(enduranceNum);
		this.CallRpcSetEndurance(enduranceNum);
	}

	[ClientRpc]
	public void RpcSetEnduranceBackup(int enduranceNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			try
			{
				Agent backupAgent = this.GetBackupAgent();
				backupAgent.SetEndurance(enduranceNum);
			}
			catch
			{
			}
		}
	}

	[Command]
	public void CmdSetEnduranceBackup(int enduranceNum)
	{
		try
		{
			Agent backupAgent = this.GetBackupAgent();
			backupAgent.SetEndurance(enduranceNum);
			this.CallRpcSetEnduranceBackup(enduranceNum);
		}
		catch
		{
		}
	}

	public void SetSpeed(int speedNum)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.agent.isBackup)
			{
				try
				{
					Agent fromBackupAgent = this.GetFromBackupAgent();
					if (this.gc.serverPlayer)
					{
						fromBackupAgent.objectMult.CallRpcSetSpeedBackup(speedNum);
					}
					else
					{
						fromBackupAgent.objectMult.CallCmdSetSpeedBackup(speedNum);
					}
				}
				catch
				{
				}
			}
			else if (this.gc.serverPlayer)
			{
				this.CallRpcSetSpeed(speedNum);
			}
			else
			{
				this.CallCmdSetSpeed(speedNum);
			}
		}
	}

	[ClientRpc]
	public void RpcSetSpeed(int speedNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.SetSpeed(speedNum);
		}
	}

	[Command]
	public void CmdSetSpeed(int speedNum)
	{
		this.agent.SetSpeed(speedNum);
		this.CallRpcSetSpeed(speedNum);
	}

	[ClientRpc]
	public void RpcSetSpeedBackup(int speedNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			try
			{
				Agent backupAgent = this.GetBackupAgent();
				backupAgent.SetSpeed(speedNum);
			}
			catch
			{
			}
		}
	}

	[Command]
	public void CmdSetSpeedBackup(int speedNum)
	{
		try
		{
			Agent backupAgent = this.GetBackupAgent();
			backupAgent.SetSpeed(speedNum);
			this.CallRpcSetSpeedBackup(speedNum);
		}
		catch
		{
		}
	}

	public Agent GetBackupAgent()
	{
		if (this.agent.playerColor == 1)
		{
			return this.gc.backupAgent1;
		}
		if (this.agent.playerColor == 2)
		{
			return this.gc.backupAgent2;
		}
		if (this.agent.playerColor == 3)
		{
			return this.gc.backupAgent3;
		}
		if (this.agent.playerColor == 4)
		{
			return this.gc.backupAgent4;
		}
		return null;
	}

	public Agent GetFromBackupAgent()
	{
		int num = 0;
		if (this.agent == this.gc.backupAgent1)
		{
			num = 1;
		}
		if (this.agent == this.gc.backupAgent2)
		{
			num = 2;
		}
		if (this.agent == this.gc.backupAgent3)
		{
			num = 3;
		}
		if (this.agent == this.gc.backupAgent4)
		{
			num = 4;
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].playerColor == num)
			{
				return this.gc.playerAgentList[i];
			}
		}
		return null;
	}

	public void ChangeHealth(float healthNum, PlayfieldObject damagerObject, NetworkInstanceId cameFromClient, float finalHealthNum)
	{
		if (this.gc.multiplayerMode)
		{
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			string text = string.Empty;
			byte b = 0;
			if (!this.gc.serverPlayer && (this.gc.playerAgent.melee.successfullyBackstabbed || this.gc.playerAgent.melee.successfullySleepKilled))
			{
				b = 1;
			}
			if (damagerObject != null)
			{
				networkInstanceId = damagerObject.objectNetID;
				text = damagerObject.objectName;
				if (damagerObject.bulletType == bulletStatus.ZombieSpit)
				{
					text = "ZombieSpit";
				}
				if (damagerObject.isBullet && damagerObject.playfieldObjectBullet.rubber)
				{
					b = 2;
				}
			}
			if (!this.gc.serverPlayer && this.agent.objectMultAgent.isLocalPlayer && cameFromClient != NetworkInstanceId.Invalid)
			{
				Debug.Log(string.Concat(new object[] { "CmdChangeHealth ", healthNum, " - ", finalHealthNum }));
				this.CallCmdChangeHealth((int)healthNum, text, (int)finalHealthNum, b);
			}
			else if (!this.gc.serverPlayer && this.agent.isPlayer == 0)
			{
				NetworkInstanceId networkInstanceId2 = NetworkInstanceId.Invalid;
				if (this.agent.justHitByAgent2 != null)
				{
					networkInstanceId2 = this.agent.justHitByAgent2.objectNetID;
				}
				this.gc.playerAgent.objectMult.CallCmdChangeHealthNPC(this.agent.objectNetID, (int)healthNum, text, (int)finalHealthNum, b, networkInstanceId2, this.agent.deathMethod);
			}
			else if (this.gc.serverPlayer)
			{
				this.agent.objectMult.CallRpcChangeHealth(this.agent.healthMax);
			}
		}
	}

	[Command]
	public void CmdChangeHealth(int healthNum, string damagerObjectName, int finalHealthNum, byte extraVar)
	{
		Debug.Log(string.Concat(new object[] { "CmdChangeHealth ", healthNum, " - ", finalHealthNum }));
		this.agent.statusEffects.ChangeHealth((float)healthNum, null, this.agent.objectNetID, (float)finalHealthNum, damagerObjectName, extraVar);
	}

	[Command]
	public void CmdChangeHealthNPC(NetworkInstanceId agentID, int healthNum, string damagerObjectName, int finalHealthNum, byte extraVar, NetworkInstanceId justHitByID, string deathMethod)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(justHitByID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				component.SetJustHitByAgent(component2);
				component.justHitByAgent2 = component2;
				component.lastHitByAgent = component2;
				if (((damagerObjectName == "Melee" && component2.zombified) || damagerObjectName == "ZombieSpit") && component.isPlayer == 0 && !component.oma.bodyGuarded)
				{
					component.zombieWhenDead = true;
				}
			}
			if (deathMethod != string.Empty)
			{
				component.deathMethod = deathMethod;
			}
			component.statusEffects.ChangeHealth((float)healthNum, null, justHitByID, (float)finalHealthNum, damagerObjectName, extraVar);
		}
	}

	public void ChangePlayerHealthBar()
	{
		if (this.agent.go.activeSelf)
		{
			base.StartCoroutine(this.ChangePlayerHealthBar2());
		}
	}

	private IEnumerator ChangePlayerHealthBar2()
	{
		yield return new WaitForEndOfFrame();
		if (this.gc.serverPlayer)
		{
			this.CallRpcChangePlayerHealthBar(this.agent.health);
		}
		else
		{
			this.CallCmdChangePlayerHealthBar(this.agent.health);
		}
		yield break;
	}

	[Command]
	public void CmdChangePlayerHealthBar(float myHealth)
	{
		this.agent.health = myHealth;
		if (this.agent.agentHealthBar != null)
		{
			this.agent.agentHealthBar.ChangeHealth(true);
		}
		this.CallRpcChangePlayerHealthBar(this.agent.health);
	}

	[ClientRpc]
	public void RpcChangePlayerHealthBar(float myHealth)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.health = myHealth;
			if (this.agent.agentHealthBar != null)
			{
				this.agent.agentHealthBar.ChangeHealth(true);
			}
		}
	}

	[ClientRpc]
	public void RpcChangeHealth(float healthMax)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.healthMax = healthMax;
			this.agent.oma.healthMax = (int)healthMax;
			if (this.agent.agentHealthBar != null)
			{
				this.agent.agentHealthBar.ChangeHealth();
			}
		}
	}

	[ClientRpc]
	public void RpcChangeHealthFromServer(int healthNum)
	{
		if (this.agent.localPlayer)
		{
			this.agent.statusEffects.ChangeHealth((float)healthNum);
		}
	}

	public void ChangeHealthMax()
	{
		if (this.gc.multiplayerMode && !this.agent.isDummy)
		{
			this.oma.healthMax = (int)this.agent.healthMax;
			if (this.gc.serverPlayer)
			{
				if (this.agent.localPlayer || this.gc.loadComplete)
				{
					this.CallRpcChangeHealthMax((int)this.agent.healthMax);
				}
			}
			else if (this.agent.localPlayer)
			{
				this.CallCmdChangeHealthMax((int)this.agent.healthMax);
			}
		}
	}

	[Command]
	public void CmdChangeHealthMax(int healthMax)
	{
		this.agent.healthMax = (float)healthMax;
		this.agent.oma.healthMax = healthMax;
		this.CallRpcChangeHealthMax(healthMax);
	}

	[ClientRpc]
	public void RpcChangeHealthMax(int healthMax)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.healthMax = (float)healthMax;
			this.agent.oma.healthMax = healthMax;
		}
	}

	[Command]
	public void CmdDamageObject(NetworkInstanceId objectID, int damageVal)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			Debug.Log(string.Concat(new object[] { "CmdDamageObject - ", component, " - ", damageVal }));
			component.lastHitByAgent = this.agent;
			if (!component.damageAccumulates)
			{
				component.DamagedObject(this.agent, (float)damageVal);
			}
			else
			{
				component.damageTotal += (float)damageVal;
				component.DamagedObject(this.agent, component.damageTotal);
			}
		}
	}

	[Command]
	public void CmdDamageObjectNPC(NetworkInstanceId agentID, NetworkInstanceId objectID, int damageVal)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			GameObject gameObject2 = NetworkServer.FindLocalObject(objectID);
			if (gameObject2 != null)
			{
				Agent component2 = gameObject2.GetComponent<Agent>();
				Debug.Log(string.Concat(new object[] { "CmdDamageObjectNPC - ", component, " - ", damageVal }));
				component.lastHitByAgent = component2;
				if (!component.damageAccumulates)
				{
					component.DamagedObject(component2, (float)damageVal);
				}
				else
				{
					component.damageTotal += (float)damageVal;
					component.DamagedObject(component2, component.damageTotal);
				}
			}
		}
	}

	[Command]
	public void CmdDamageSimpleObject(Vector2 objectPos, int damageVal)
	{
		GameObject gameObject = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectReal");
		if (gameObject == null)
		{
			GameObject gameObject2 = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectRealSprite");
			if (gameObject2 != null)
			{
				ObjectSprite component = gameObject2.GetComponent<ObjectSprite>();
				if (component != null)
				{
					gameObject = component.playFieldObject.go;
				}
			}
		}
		if (gameObject != null)
		{
			ObjectReal component2 = gameObject.GetComponent<ObjectReal>();
			component2.lastHitByAgent = this.agent;
			if (!component2.damageAccumulates)
			{
				component2.DamagedObject(this.agent, (float)damageVal);
			}
			else
			{
				component2.damageTotal += (float)damageVal;
				component2.DamagedObject(this.agent, component2.damageTotal);
				this.CallRpcDamageSimpleObject(objectPos, damageVal);
				this.gc.OwnCheck(this.agent, gameObject, "Normal", 1);
			}
		}
	}

	[ClientRpc]
	public void RpcDamageSimpleObject(Vector2 objectPos, int damageVal)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectReal");
			if (gameObject == null)
			{
				GameObject gameObject2 = this.gc.tileInfo.IsOverlapping(objectPos, "ObjectRealSprite");
				if (gameObject2 != null)
				{
					ObjectSprite component = gameObject2.GetComponent<ObjectSprite>();
					if (component != null)
					{
						gameObject = component.playFieldObject.go;
					}
				}
			}
			if (gameObject != null)
			{
				ObjectReal component2 = gameObject.GetComponent<ObjectReal>();
				component2.lastHitByAgent = this.agent;
				if (!component2.damageAccumulates)
				{
					component2.DamagedObject(this.agent, (float)damageVal);
				}
				else
				{
					component2.damageTotal += (float)damageVal;
					component2.DamagedObject(this.agent, component2.damageTotal);
				}
			}
		}
	}

	[Command]
	public void CmdAddSpecialAbility(string abilityName)
	{
		this.agent.statusEffects.GiveSpecialAbility(abilityName);
	}

	public void AddTrait(string traitName)
	{
		if (this.gc.multiplayerMode && !this.agent.isDummy)
		{
			if (this.gc.serverPlayer && (this.agent.localPlayer || this.agent.isPlayer == 0))
			{
				this.CallRpcAddTrait(traitName);
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.CallCmdAddTrait(traitName);
			}
		}
	}

	[Command]
	public void CmdAddTrait(string traitName)
	{
		this.agent.statusEffects.AddTrait(traitName);
		this.CallRpcAddTrait(traitName);
	}

	[ClientRpc]
	public void RpcAddTrait(string traitName)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.statusEffects.AddTrait(traitName);
		}
	}

	public void RemoveTrait(string traitName)
	{
		if (this.gc.multiplayerMode && (traitName != "Diminutive" || this.agent.usingAugmentationBooth))
		{
			if (this.gc.serverPlayer && (this.agent.localPlayer || this.agent.isPlayer == 0))
			{
				this.CallRpcRemoveTrait(traitName);
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer && traitName != "DeliverPackage")
			{
				this.CallCmdRemoveTrait(traitName);
			}
		}
	}

	[Command]
	public void CmdRemoveTrait(string traitName)
	{
		this.agent.statusEffects.RemoveTrait(traitName);
		this.CallRpcRemoveTrait(traitName);
	}

	[ClientRpc]
	public void RpcRemoveTrait(string traitName)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.statusEffects.RemoveTrait(traitName);
		}
	}

	[Command]
	public void CmdRetrieveTraits(NetworkInstanceId myAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			string[] array = new string[component.statusEffects.TraitList.Count];
			for (int i = 0; i < component.statusEffects.TraitList.Count; i++)
			{
				try
				{
					if (!component.statusEffects.hasStatusEffect(component.statusEffects.TraitList[i].traitName))
					{
						array[i] = component.statusEffects.TraitList[i].traitName;
					}
				}
				catch
				{
					Debug.LogError("CmdRetrieveTraits Error" + component);
				}
			}
			this.CallTargetRetrieveTraits(base.connectionToClient, myAgentID, array);
		}
	}

	[TargetRpc]
	public void TargetRetrieveTraits(NetworkConnection targetConnection, NetworkInstanceId myAgentID, string[] traitArray)
	{
		if (this.gc.serverPlayer)
		{
			return;
		}
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			for (int i = 0; i < traitArray.Length; i++)
			{
				if (!component.statusEffects.hasTrait(traitArray[i]) && traitArray[i] != null && traitArray[i] != string.Empty)
				{
					component.statusEffects.AddTrait(traitArray[i]);
				}
			}
		}
	}

	public void AddStatusEffect(string statusEffectName, bool showText, Agent causingAgent, NetworkInstanceId cameFromClient, bool dontPrevent, int specificTime)
	{
		if (this.gc.multiplayerMode && !this.agent.isDummy)
		{
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			if (causingAgent != null)
			{
				networkInstanceId = causingAgent.objectNetID;
			}
			if (!this.gc.serverPlayer && this.agent.objectMultAgent.isLocalPlayer && cameFromClient != NetworkInstanceId.Invalid)
			{
				this.agent.objectMult.CallCmdAddStatusEffect(statusEffectName, networkInstanceId, showText, dontPrevent, specificTime);
				Debug.Log("CmdAddStatusEffect: " + statusEffectName);
			}
			else if (this.gc.serverPlayer)
			{
				this.CallRpcAddStatusEffect(statusEffectName, networkInstanceId, showText, cameFromClient, dontPrevent, specificTime);
				Debug.Log("RpcAddStatusEffect: " + statusEffectName);
			}
		}
	}

	[Command]
	public void CmdAddStatusEffect(string statusEffectName, NetworkInstanceId causingAgentID, bool showText, bool dontPrevent, int specificTime)
	{
		Agent agent = null;
		if (causingAgentID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = NetworkServer.FindLocalObject(causingAgentID);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
				this.agent.SetJustHitByAgent(agent);
				this.agent.justHitByAgent2 = agent;
				this.agent.lastHitByAgent = agent;
			}
		}
		this.agent.statusEffects.AddStatusEffect(statusEffectName, showText, agent, this.agent.objectNetID, dontPrevent, specificTime);
	}

	[Command]
	public void CmdAddStatusEffectNPC(NetworkInstanceId agentID, string statusEffectName, NetworkInstanceId causingAgentID, bool showText, bool dontPrevent, int specificTime)
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdAddStatusEffectNPC - ", agentID, " - ", statusEffectName, " - ", causingAgentID, " - ", showText, " - ", dontPrevent,
			" - ", specificTime
		}));
		if (causingAgentID != NetworkInstanceId.Invalid && agentID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = NetworkServer.FindLocalObject(causingAgentID);
			GameObject gameObject2 = NetworkServer.FindLocalObject(agentID);
			if (gameObject != null && gameObject2 != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				Agent component2 = gameObject2.GetComponent<Agent>();
				component2.SetJustHitByAgent(component);
				component2.justHitByAgent2 = component;
				component2.lastHitByAgent = component;
				component2.statusEffects.AddStatusEffect(statusEffectName, showText, component, NetworkInstanceId.Invalid, dontPrevent, specificTime);
				if (statusEffectName == "ZombieSpirit" && !component2.oma.bodyGuarded)
				{
					component2.zombieWhenDead = true;
				}
			}
		}
	}

	[ClientRpc]
	public void RpcAddStatusEffect(string statusEffectName, NetworkInstanceId causingAgentID, bool showText, NetworkInstanceId cameFromClient, bool dontPrevent, int specificTime)
	{
		Agent agent = null;
		if (cameFromClient != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(cameFromClient);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			Agent agent2 = null;
			if (causingAgentID != NetworkInstanceId.Invalid)
			{
				GameObject gameObject2 = ClientScene.FindLocalObject(causingAgentID);
				if (gameObject2 != null)
				{
					agent2 = gameObject2.GetComponent<Agent>();
				}
			}
			this.agent.statusEffects.AddStatusEffect(statusEffectName, false, agent2, NetworkInstanceId.Invalid, dontPrevent, specificTime);
		}
	}

	[ClientRpc]
	public void RpcAddStatusEffectSpecial(string statusEffectName, NetworkInstanceId causingAgentID, bool showText, NetworkInstanceId cameFromClient, bool dontPrevent)
	{
		Agent agent = null;
		if (cameFromClient != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(cameFromClient);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			Agent agent2 = null;
			if (causingAgentID != NetworkInstanceId.Invalid)
			{
				GameObject gameObject2 = ClientScene.FindLocalObject(causingAgentID);
				if (gameObject2 != null)
				{
					agent2 = gameObject2.GetComponent<Agent>();
				}
			}
			this.agent.statusEffects.AddStatusEffectSpecial(statusEffectName, null, agent2, false);
		}
	}

	public void RemoveStatusEffect(string statusEffectName, bool showText, NetworkInstanceId cameFromClient)
	{
		if (this.gc.multiplayerMode && !this.agent.isDummy)
		{
			if (!this.gc.serverPlayer && this.agent.objectMultAgent.isLocalPlayer && cameFromClient != NetworkInstanceId.Invalid)
			{
				this.agent.objectMult.CallCmdRemoveStatusEffect(statusEffectName, showText);
			}
			else if (this.gc.serverPlayer)
			{
				this.agent.objectMult.CallRpcRemoveStatusEffect(statusEffectName, showText, cameFromClient);
			}
		}
	}

	[Command]
	public void CmdRemoveStatusEffect(string statusEffectName, bool showText)
	{
		this.agent.statusEffects.RemoveStatusEffect(statusEffectName, showText, this.agent.objectNetID);
	}

	[ClientRpc]
	public void RpcRemoveStatusEffect(string statusEffectName, bool showText, NetworkInstanceId cameFromClient)
	{
		Agent agent = null;
		if (cameFromClient != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(cameFromClient);
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
		}
		bool flag = false;
		if (agent != null && agent.localPlayer)
		{
			flag = true;
		}
		if (!this.gc.serverPlayer && !flag)
		{
			this.agent.statusEffects.RemoveStatusEffect(statusEffectName, false, NetworkInstanceId.Invalid);
		}
	}

	[Command]
	public void CmdBecomeSuperSpecial()
	{
		this.agent.oma.superSpecialAbility = true;
		if (this.agent.agentName == "Cop")
		{
			this.agent.agentName = "Cop2";
			this.agent.inventory.defaultArmorHead.invItemName = "Cop2Hat";
		}
		else if (this.agent.agentName == "Guard")
		{
			this.agent.agentName = "Guard2";
		}
		else if (this.agent.agentName == "Hobo")
		{
			this.agent.agentName = "UpperCruster";
		}
		this.gc.networkManagerExtra.nextCharacter[this.agent.playerColor - 1] = this.agent.agentName;
		this.gc.networkManagerExtra.nextCharacterSuperSpecial[this.agent.playerColor - 1] = true;
	}

	[Command]
	public void CmdSetSuperSpecial(bool isSuperSpecial)
	{
		this.agent.oma.superSpecialAbility = isSuperSpecial;
	}

	public int FindShakedownAmount(int shookDownNum)
	{
		int num = 10;
		if (this.agent.statusEffects.hasTrait("Shakedowner2") || (this.agent.agentName == "Mafia" && this.agent.oma.superSpecialAbility))
		{
			num = 20;
		}
		if (shookDownNum >= 3)
		{
			num = (int)((float)num * 0.5f);
		}
		return num;
	}

	public void AddShakedownPerson(Agent shookDownAgent, int shakedownAmount, bool playSound)
	{
		if (this.gc.serverPlayer)
		{
			shookDownAgent.shakedownAmount = shakedownAmount;
		}
		if (this.agent.localPlayer)
		{
			this.gc.sessionData.revenueAmount[this.agent.isPlayer - 1] += shakedownAmount;
			this.agent.skillPoints.AddPoints("ShakedownPoints");
			this.agent.statusEffects.myStatusEffectDisplay.RefreshStatusEffectText();
			if (playSound)
			{
				base.StartCoroutine(this.AddShakedownPerson2());
			}
		}
		else if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			this.CallRpcAddShakedownPerson(shookDownAgent.objectNetID, shakedownAmount, playSound);
		}
	}

	private IEnumerator AddShakedownPerson2()
	{
		yield return new WaitForSeconds(0.1f);
		this.agent.gc.audioHandler.Play(this.agent, "Success");
		yield break;
	}

	[ClientRpc]
	public void RpcAddShakedownPerson(NetworkInstanceId myAgentID, int shookDownNum, bool playSound)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				this.AddShakedownPerson(component, shookDownNum, playSound);
			}
		}
	}

	public void RemoveShakedownPerson(Agent shookDownAgent, int shakedownAmount)
	{
		if (this.agent.localPlayer)
		{
			this.agent.gc.sessionData.revenueAmount[this.agent.isPlayer - 1] -= shakedownAmount;
			this.agent.skillPoints.AddPoints("ShakedownFailPoints");
			this.agent.statusEffects.myStatusEffectDisplay.RefreshStatusEffectText();
		}
		else if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			this.CallRpcRemoveShakedownPerson(shookDownAgent.objectNetID, shakedownAmount);
		}
	}

	[ClientRpc]
	public void RpcRemoveShakedownPerson(NetworkInstanceId myAgentID, int shakedownAmount)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				this.RemoveShakedownPerson(component, shakedownAmount);
			}
		}
	}

	public void EnterBox()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcEnterBox();
			}
			else
			{
				this.CallCmdEnterBox();
			}
		}
	}

	[Command]
	public void CmdEnterBox()
	{
		this.CallRpcEnterBox();
	}

	[ClientRpc]
	public void RpcEnterBox()
	{
		if (!this.agent.localPlayer)
		{
			this.agent.statusEffects.EnterBox();
		}
	}

	public void ExitBox()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcExitBox();
			}
			else
			{
				this.CallCmdExitBox();
			}
		}
	}

	[Command]
	public void CmdExitBox()
	{
		this.CallRpcExitBox();
	}

	[ClientRpc]
	public void RpcExitBox()
	{
		if (!this.agent.localPlayer)
		{
			this.agent.statusEffects.ExitBox(false);
		}
	}

	public void Teleport(Vector3 pos, bool bringOthers)
	{
		if (this.gc.multiplayerMode)
		{
			if (!this.gc.serverPlayer)
			{
				if (this.agent.localPlayer)
				{
					Debug.Log("CmdTeleport");
					this.CallCmdTeleport(pos, bringOthers);
				}
			}
		}
	}

	[Command]
	public void CmdTeleport(Vector3 pos, bool bringOthers)
	{
		Debug.Log("CmdTeleport");
		this.agent.Teleport(pos, bringOthers, false);
	}

	public void TeleportEffects(Vector3 pos)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Debug.Log("RpcTeleportEffects " + pos);
				this.CallRpcTeleportEffects(pos);
			}
			else if (this.agent.localPlayer)
			{
				Debug.Log("CmdTeleportEffects " + pos);
				this.CallCmdTeleportEffects(pos);
			}
		}
	}

	[Command]
	public void CmdTeleportEffects(Vector3 pos)
	{
		Debug.Log("CmdTeleportEffects " + pos);
		this.agent.TeleportEffects(pos);
	}

	[ClientRpc]
	public void RpcTeleportEffects(Vector3 pos)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			Debug.Log("RpcTeleportEffects " + pos);
			this.agent.TeleportEffects(pos);
		}
	}

	public void TeleportReturnEffects(Vector3 pos)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Debug.Log("RpcTeleportReturnEffects " + pos);
				this.CallRpcTeleportReturnEffects(pos);
			}
			else if (this.agent.localPlayer)
			{
				Debug.Log("CmdTeleportReturnEffects " + pos);
				this.CallCmdTeleportReturnEffects(pos);
			}
		}
	}

	[Command]
	public void CmdTeleportReturnEffects(Vector3 pos)
	{
		Debug.Log("RpcTeleportReturnEffects " + pos);
		this.agent.TeleportReturnEffects(pos);
	}

	[ClientRpc]
	public void RpcTeleportReturnEffects(Vector3 pos)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			Debug.Log("RpcTeleportReturnEffects " + pos);
			this.agent.TeleportReturnEffects(pos);
		}
	}

	[ClientRpc]
	public void RpcTeleportToLocation(Vector3 pos)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			Debug.Log("RpcTeleportToLocation " + pos);
			this.agent.gc.audioHandler.Play(this.agent, "Spawn");
			this.agent.SpawnParticleEffect("Spawn", this.agent.tr.position);
			this.agent.Teleport(new Vector3(pos.x, pos.y, this.agent.tr.position.z), false, true);
			this.agent.rb.velocity = Vector2.zero;
			this.agent.SpawnParticleEffect("Spawn", this.agent.tr.position, false);
		}
	}

	public void Gib(int gibType)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcGib(gibType);
			}
			else
			{
				this.CallCmdGib(gibType);
			}
		}
	}

	[Command]
	public void CmdGib(int gibType)
	{
		if (gibType == 0)
		{
			this.agent.statusEffects.NormalGib();
		}
		else if (gibType == 1)
		{
			this.agent.statusEffects.IceGib();
		}
		else if (gibType == 2)
		{
			this.agent.statusEffects.GhostGib();
		}
		this.CallRpcGib(gibType);
	}

	[ClientRpc]
	public void RpcGib(int gibType)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			if (gibType == 0)
			{
				this.agent.statusEffects.NormalGib();
			}
			else if (gibType == 1)
			{
				this.agent.statusEffects.IceGib();
			}
			else if (gibType == 2)
			{
				this.agent.statusEffects.GhostGib();
			}
		}
	}

	public void Disappear()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcDisappear();
			}
			else
			{
				this.CallCmdDisappear();
			}
		}
	}

	public void DisappearEndOfLevel()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcDisappear();
			}
			else
			{
				this.CallCmdDisappearEndOfLevel();
			}
		}
	}

	[Command]
	public void CmdDisappearEndOfLevel()
	{
		this.agent.finishedLevel = true;
		this.agent.finishedLevelImmediate = true;
		this.agent.fakeDead = true;
		this.agent.statusEffects.Disappear();
		this.CallRpcDisappear();
	}

	[Command]
	public void CmdDisappear()
	{
		this.agent.statusEffects.Disappear();
		this.CallRpcDisappear();
	}

	[Command]
	public void CmdDisappearNoDead()
	{
		this.agent.statusEffects.Disappear(true);
		this.CallRpcDisappearNoDead();
	}

	[ClientRpc]
	public void RpcDisappear()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.statusEffects.Disappear();
		}
	}

	[ClientRpc]
	public void RpcDisappearNoDead()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.statusEffects.Disappear(true);
		}
	}

	[ClientRpc]
	public new void RpcDisappearWarZoneSpecial()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.statusEffects.Disappear(false, true);
		}
	}

	public void MechDisappear()
	{
		if (this.gc.serverPlayer)
		{
			Agent agent = null;
			float num = 9999f;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent2 = this.gc.agentList[i];
				if (agent2.mechEmpty)
				{
					float num2 = Vector2.Distance(agent2.tr.position, this.agent.tr.position);
					if (num2 < num)
					{
						agent = agent2;
						num = num2;
					}
				}
			}
			if (agent != null)
			{
				agent.SpawnParticleEffect("Spawn", agent.tr.position);
				agent.GetComponent<CircleCollider2D>().enabled = false;
				agent.statusEffects.Disappear();
				agent.objectMult.Disappear();
				agent.fakeDead = true;
			}
		}
		else
		{
			this.CallCmdMechDisappear();
		}
	}

	[Command]
	public void CmdMechDisappear()
	{
		this.MechDisappear();
	}

	public void SetupDeath(bool knockedOut, bool arrested, bool resurrect)
	{
		this.SetupDeath(knockedOut, arrested, resurrect, false);
	}

	public void SetupDeath(bool knockedOut, bool arrested, bool resurrect, bool noSFX)
	{
		Debug.Log(string.Concat(new object[]
		{
			"SetupDeath: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			knockedOut,
			" - ",
			arrested,
			" - ",
			resurrect,
			" - ",
			noSFX
		}));
		if (this.gc.multiplayerMode)
		{
			bool flag = false;
			if (!this.gc.serverPlayer && this.agent.justHitByAgent2 != null && this.agent.isPlayer == 0 && !knockedOut && this.agent.justHitByAgent2 != null && (this.agent.justHitByAgent2.localPlayer || this.agent.justHitByAgent2.mindControlAgent == this.gc.playerAgent))
			{
				flag = true;
			}
			if (this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer))
			{
				this.CallRpcSetupDeath(knockedOut, arrested, resurrect, noSFX);
			}
			else if (!this.gc.serverPlayer && (this.agent.localPlayer || flag))
			{
				if (this.agent.localPlayer)
				{
					this.CallCmdSetupDeath(knockedOut, arrested, resurrect);
				}
				else
				{
					Debug.Log("CmdSetupDeathNPC");
					this.gc.playerAgent.objectMult.CallCmdSetupDeathNPC(this.agent.objectNetID, knockedOut, arrested, resurrect);
				}
			}
		}
	}

	[Command]
	public void CmdSetupDeath(bool knockedOut, bool arrested, bool resurrect)
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdSetupDeath: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			knockedOut,
			" - ",
			arrested,
			" - ",
			resurrect
		}));
		this.CallRpcSetupDeath(knockedOut, arrested, resurrect, false);
	}

	[Command]
	public void CmdSetupDeathNPC(NetworkInstanceId myAgentID, bool knockedOut, bool arrested, bool resurrect)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log(string.Concat(new object[]
			{
				"CmdSetupDeathNPC: ",
				component,
				" - ",
				component.localPlayer,
				" - ",
				this.gc.serverPlayer,
				" - ",
				component.isPlayer,
				" - ",
				knockedOut,
				" - ",
				arrested,
				" - ",
				resurrect,
				" - ",
				component.dead,
				" - ",
				component.health
			}));
			if (!component.dead && component.health > 0f)
			{
				Debug.LogError("CmdSetupDeathNPC Real");
				component.statusEffects.ChangeHealth(-component.health);
			}
		}
	}

	[ClientRpc]
	public void RpcSetupDeath(bool knockedOut, bool arrested, bool resurrect, bool noSFX)
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcSetupDeath: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			this.agent.killedOnClient,
			" - ",
			knockedOut,
			" - ",
			arrested,
			" - ",
			resurrect,
			" - ",
			noSFX
		}));
		if (!this.agent.localPlayer && (!this.gc.serverPlayer || this.agent.isPlayer != 0) && !this.agent.killedOnClient)
		{
			if (knockedOut)
			{
				if (!this.gc.audioHandler.soundsPlaying.Contains("ChloroformAgent") && !arrested)
				{
					this.gc.audioHandler.Play(this.agent, "AgentKnockOut");
				}
				if (!arrested)
				{
					this.gc.spawnerMain.SpawnStateIndicator(this.agent, "DizzyStars");
				}
			}
			else
			{
				if (!noSFX)
				{
					this.gc.audioHandler.Play(this.agent, "AgentDie");
				}
				if (this.agent.isPlayer != 0)
				{
					this.gc.audioHandler.Play(this.agent, "PlayerDeath");
				}
			}
			if (resurrect)
			{
				this.agent.resurrect = true;
			}
			if (this.agent.lightReal != null)
			{
				this.agent.lightReal.tr.localPosition = new Vector3(0f, -0.2f, 0f);
			}
			this.agent.Say(string.Empty, true);
			this.agent.dead = true;
			this.agent.justDied = true;
			this.agent.justDied2 = true;
			base.StartCoroutine(this.agent.statusEffects.JustDiedChange());
			this.gc.audioHandler.StopSoundsOnDeath(this.agent);
			base.StartCoroutine(this.agent.statusEffects.EndJustHitByAgent());
			this.agent.bulletsCanPass = true;
			this.agent.gun.gunContainerTr.transform.Find("GunContainer2").transform.localPosition = Vector3.zero;
			this.agent.gun.HideGun();
			if (this.agent.gun.thrownItemTarget != null)
			{
				this.agent.gun.thrownItemTarget.SetActive(false);
			}
			this.agent.melee.meleeHitbox.SetDisabled();
			this.agent.agentItemColliderTr.gameObject.SetActive(false);
			this.agent.UnTrip();
			this.agent.UnJump();
			this.agent.statusEffects.FreeSlavesOnDeath();
			if (this.gc.serverPlayer && this.agent.danger != null)
			{
				this.agent.danger.DestroyLate();
			}
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (!agent.warZoneAgent && agent.isPlayer == 0 && !agent.objectAgent && !agent.ghost && !agent.hologram && !agent.dead)
				{
					break;
				}
			}
			if (!resurrect)
			{
				this.agent.statusEffects.ExplodeAfterDeathChecks();
			}
		}
		this.agent.killedOnClient = false;
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			Agent agent2 = this.gc.playerAgentList[j];
			if (agent2.localPlayer && agent2.interactionHelper.isActiveAndEnabled)
			{
				agent2.interactionHelper.StartCoroutine(agent2.interactionHelper.RefreshMe());
			}
		}
	}

	public void RespawnAsGhost()
	{
		Debug.Log(string.Concat(new object[]
		{
			"RespawnAsGhost: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer))
			{
				this.CallRpcRespawnAsGhost();
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.CallCmdRespawnAsGhost();
			}
		}
	}

	[Command]
	public void CmdDieAfterKnockout()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdDieAfterKnockout: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			this.agent.KnockedOut()
		}));
		if (this.agent.KnockedOut())
		{
		}
		this.agent.knockedOut = false;
		this.agent.knockedOutLocal = false;
		this.agent.sleepKnockedOut = false;
		this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
		this.agent.agentHitboxScript.eyesWBGO.SetActive(true);
		this.agent.agentHitboxScript.wholeBodyMode = 0;
		this.agent.agentHitboxScript.SetWBSprites();
	}

	[Command]
	public void CmdRespawnAsGhost()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdRespawnAsGhost: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		this.CallRpcRespawnAsGhost();
	}

	[ClientRpc]
	public void RpcRespawnAsGhost()
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcRespawnAsGhost: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		if (!this.agent.localPlayer && (!this.gc.serverPlayer || this.agent.isPlayer != 0))
		{
			this.agent.dead = false;
			this.agent.bodyVanished = false;
			this.agent.bulletsCanPass = true;
			this.agent.meleeCanPass = true;
			this.agent.knockedOut = false;
			this.agent.knockedOutLocal = false;
			this.agent.gibbed = false;
			this.agent.gun.enabled = true;
			this.agent.melee.enabled = true;
			this.agent.SetOverHole(false);
			this.agent.fellInHole = false;
			this.agent.fellInHoleWhileDead = false;
			this.agent.agentHitboxScript.dontHitItems = true;
			this.agent.burnt = false;
			this.agent.ghost = true;
			this.agent.objectSprite.flashingRepeatedly = false;
			this.agent.statusEffects.RemoveAllStatusEffects(false);
			this.agent.statusEffects.AddStatusEffect("Ghost", false);
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.health = 0f;
			this.agent.interactingAgent = null;
			this.agent.agentHitboxScript.ExitWater(false);
			if (!this.gc.challenges.Contains("RogueVision") || !this.agent.rogueVisionInvisible)
			{
				this.agent.agentHitboxScript.shadowGO.SetActive(true);
			}
			this.agent.objectSprite.SetRenderer("Off");
			if (this.agent.lightReal != null)
			{
				this.agent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
			}
			this.agent.go.layer = 17;
			this.agent.agentItemColliderTr.gameObject.SetActive(false);
			this.agent.GetComponent<Rigidbody2D>().isKinematic = false;
			this.agent.EnableColliderIfPossible();
			this.agent.EnableHitboxes(true);
			this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
			if (!this.gc.consoleVersion)
			{
				this.agent.EnableMouseboxes(true);
			}
			this.agent.disappeared = false;
			this.agent.agentSpriteTransform.gameObject.SetActive(true);
			if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
			{
				this.agent.playerIdentifier.gameObject.SetActive(true);
			}
			this.agent.agentHitboxScript.shadowGO.SetActive(true);
			if (this.agent.lightReal != null)
			{
				this.agent.lightReal.gameObject.SetActive(true);
			}
			this.agent.agentHitboxScript.UpdateAnim();
			this.agent.inventory.equippedWeapon = this.agent.inventory.fist;
		}
	}

	public void ReturnFromGhost(int myHealth)
	{
		Debug.Log(string.Concat(new object[]
		{
			"ReturnFromGhost: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcReturnFromGhost(myHealth);
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.CallCmdReturnFromGhost(myHealth);
			}
			else if (!this.gc.serverPlayer && !this.agent.localPlayer)
			{
				this.gc.playerAgent.objectMult.CallCmdReturnFromGhost2(this.agent.objectNetID, myHealth);
			}
		}
	}

	[Command]
	public void CmdReturnFromGhost(int myHealth)
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdReturnFromGhost: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		this.CallRpcReturnFromGhost(myHealth);
	}

	[Command]
	public void CmdReturnFromGhost2(NetworkInstanceId myAgentID, int myHealth)
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdReturnFromGhost2: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.objectMult.CallRpcReturnFromGhost(myHealth);
		}
	}

	[ClientRpc]
	public void RpcReturnFromGhost(int myHealth)
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcReturnFromGhost: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		if (!this.agent.localPlayer && (!this.gc.serverPlayer || this.agent.isPlayer != 0))
		{
			this.agent.bulletsCanPass = false;
			this.agent.meleeCanPass = false;
			this.agent.ghost = false;
			this.agent.statusEffects.RemoveStatusEffect("Ghost", false);
			this.agent.objectSprite.agentColorDirty = true;
			this.gc.audioHandler.Play(this.agent, "AgentRevive");
			this.agent.objectSprite.SetRenderer("Off");
			this.agent.go.layer = 20;
			this.agent.agentItemColliderTr.gameObject.SetActive(true);
			if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
			{
				this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
			}
		}
		if (this.agent.localPlayer)
		{
			this.agent.statusEffects.ReturnFromGhost(myHealth);
		}
	}

	public void Resurrect()
	{
		Debug.Log(string.Concat(new object[]
		{
			"Resurrect: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			(int)this.agent.health,
			" - ",
			this.agent.zombified
		}));
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer))
			{
				this.CallRpcResurrect(false, (int)this.agent.health, this.agent.zombified);
			}
			else if (!this.gc.serverPlayer && this.agent.localPlayer)
			{
				this.CallCmdResurrect(false, (int)this.agent.health, this.agent.zombified);
			}
		}
	}

	public void ResurrectFromKnockout(Agent myAgent)
	{
		Debug.Log(string.Concat(new object[]
		{
			"ResurrectFromKnockout: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			myAgent
		}));
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcResurrectFromKnockout(myAgent.objectNetID);
			}
			else if (!this.gc.serverPlayer)
			{
				Debug.Log("CmdResurrectFromKnockout");
				this.CallCmdResurrectFromKnockout(myAgent.objectNetID);
			}
		}
	}

	[Command]
	public void CmdResurrectFromKnockout(NetworkInstanceId myAgentID)
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdResurrectFromKnockout: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log("CmdResurrectFromKnockout " + component);
			component.statusEffects.Resurrect(true);
		}
	}

	[ClientRpc]
	public void RpcResurrectFromKnockout(NetworkInstanceId myAgentID)
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcResurrectFromKnockout: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (!this.gc.serverPlayer && component.localPlayer)
			{
				component.statusEffects.Resurrect(true);
				Debug.Log("RpcResurrectFromKnockout - " + component);
			}
		}
	}

	[Command]
	public void CmdResurrect(bool wasKnockedOut, int agentHealth, bool isZombie)
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdResurrect: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			wasKnockedOut,
			" - ",
			agentHealth,
			" - ",
			isZombie
		}));
		this.CallRpcResurrect(wasKnockedOut, agentHealth, isZombie);
	}

	[ClientRpc]
	public void RpcResurrect(bool wasKnockedOut, int agentHealth, bool isZombie)
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcResurrect ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.agent.isPlayer,
			" - ",
			wasKnockedOut,
			" - ",
			agentHealth,
			" - ",
			isZombie
		}));
		if (!this.agent.localPlayer && (!this.gc.serverPlayer || this.agent.isPlayer != 0))
		{
			if (this.agent.finishedLevel || (this.agent.isPlayer != 0 && this.gc.mainGUI.questNotification.gameIsOver))
			{
				return;
			}
			this.agent.diedOnClient = false;
			this.agent.dead = false;
			if (agentHealth > 0)
			{
				this.agent.health = (float)agentHealth;
			}
			this.agent.bodyVanished = false;
			this.agent.resurrect = false;
			this.agent.gibbed = false;
			if (!this.gc.serverPlayer)
			{
				this.agent.networkTransform.enabled = true;
			}
			this.agent.knockedOutTime = 0f;
			this.agent.deadTime = 0f;
			this.agent.gun.enabled = true;
			this.agent.melee.enabled = true;
			this.agent.bulletsCanPass = false;
			this.agent.meleeCanPass = false;
			this.agent.objectSprite.flashingRepeatedly = false;
			bool flag = false;
			if (!this.gc.agentFixedUpdateList.Contains(this.agent))
			{
				this.gc.agentFixedUpdateList.Add(this.agent);
			}
			if (this.agent.FellInHole())
			{
				this.agent.SetOverHole(false);
				this.agent.fellInHole = false;
				this.agent.fellInHoleWhileDead = false;
				this.agent.agentHitboxScript.PlayWholeBodyAnim("Dead");
				this.agent.wholeBody.transform.Find("WholeBodyContainer").transform.localScale = Vector3.one;
				if (flag)
				{
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
				}
			}
			if (this.agent.zombified || isZombie)
			{
				this.gc.audioHandler.Play(this.agent, "AgentReviveZombie");
				this.agent.objectSprite.agentColorDirty = true;
				if (!this.gc.serverPlayer)
				{
					if (!(this.agent.agentName == "Custom") || !this.agent.statusEffects.hasTrait("Zombify"))
					{
						this.agent.agentRealName = this.gc.nameDB.GetName("Zombie", "Agent");
					}
					this.agent.statusEffects.AddTrait("Zombify");
					this.agent.statusEffects.AddTrait("FleshFeast");
					if (!this.gc.challenges.Contains("ZombiesWelcome"))
					{
						this.agent.statusEffects.AddTrait("EveryoneHatesZombie");
					}
					this.agent.statusEffects.AddTrait("DontHitOwnKind");
					this.agent.statusEffects.AddTrait("ZombieArmy");
					this.agent.statusEffects.AddTrait("CantSpeakEnglish");
					this.agent.statusEffects.AddTrait("CantUseGuns");
					this.agent.statusEffects.AddTrait("ResistBulletsTrait");
					this.agent.modMeleeSkill = 0;
					this.agent.modGunSkill = 0;
					this.agent.modToughness = 3;
					this.agent.modVigilant = 0;
					this.agent.cantChallengeToFight = true;
					this.agent.zombified = true;
				}
			}
			else
			{
				this.gc.audioHandler.Play(this.agent, "AgentRevive");
			}
			this.agent.objectSprite.SetRenderer("Off");
			this.agent.pathfindingAI.DoMustChangeDirection();
			this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
			if (this.agent.lightReal != null)
			{
				this.agent.lightReal.tr.localPosition = new Vector3(0f, 0f, 1f);
			}
			if (this.gc.serverPlayer && this.agent.hasDangerMajorMinor)
			{
				this.gc.spawnerMain.SpawnDanger(this.agent, "MajorMinor", "Huge");
			}
			this.agent.EnableColliderIfPossible();
			this.agent.EnableHitboxes(true);
			this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = true;
			if (!this.gc.consoleVersion)
			{
				this.agent.EnableMouseboxes(true);
			}
			this.agent.disappeared = false;
			this.agent.agentSpriteTransform.gameObject.SetActive(true);
			if (this.agent.RogueVisionCheck())
			{
				if (!this.agent.underWater)
				{
					this.agent.agentHitboxScript.shadowGO.SetActive(true);
				}
				if (this.agent.lightReal != null)
				{
					this.agent.lightReal.gameObject.SetActive(true);
				}
			}
			if (this.agent.underWater)
			{
				this.agent.agentSpriteAnimator.enabled = true;
				this.agent.agentSpriteAnimator.Play("AgentSpriteFloat", -1, 0f);
				if (this.agent.depthMask.activeSelf)
				{
					this.agent.depthMask.SetActive(false);
					this.agent.depthMask.SetActive(true);
				}
			}
			this.agent.SetJustHitByAgent(this.gc.dummyAgent);
			if (this.agent.stateIndicator != null && this.agent.stateIndicator.curAnim == "Sleep")
			{
				this.gc.spawnerMain.SpawnStateIndicator(this.agent, "NoAnim");
			}
			this.agent.knockedOut = false;
			this.agent.knockedOutLocal = false;
			this.gc.tileInfo.DirtyWalls();
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent.localPlayer && agent.interactionHelper.isActiveAndEnabled)
				{
					agent.interactionHelper.StartCoroutine(agent.interactionHelper.RefreshMe());
				}
			}
		}
	}

	public void FellInHole()
	{
		Debug.Log(string.Concat(new object[]
		{
			"FellInHole: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcFellInHole();
			}
			else
			{
				this.CallCmdFellInHole();
			}
		}
	}

	[Command]
	public void CmdFellInHole()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdFellInHole: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		this.gc.audioHandler.Fade(this.agent, "FlamethrowerFire");
		this.gc.audioHandler.Fade(this.agent, "FlamethrowerLoop");
		this.gc.audioHandler.Fade(this.agent, "GhostGibberFire");
		this.gc.audioHandler.Fade(this.agent, "GhostGibberLoop");
		this.gc.audioHandler.Fade(this.agent, "LeafBlowerFire");
		this.gc.audioHandler.Fade(this.agent, "LeafBlowerLoop");
		this.gc.audioHandler.Fade(this.agent, "FireExtinguisherFire");
		this.gc.audioHandler.Fade(this.agent, "FireExtinguisherLoop");
		this.gc.audioHandler.Fade(this.agent, "WaterCannonFire");
		this.gc.audioHandler.Fade(this.agent, "WaterCannonLoop");
		this.gc.audioHandler.Fade(this.agent, "ResearchGunFire");
		this.gc.audioHandler.Fade(this.agent, "ResearchGunLoop");
		this.agent.agentHitboxScript.shadowGO.SetActive(false);
		if (this.agent.lightReal != null)
		{
			this.agent.lightReal.gameObject.SetActive(false);
		}
	}

	[ClientRpc]
	public void RpcFellInHole()
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcFellInHole: ",
			this.agent,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.isPlayer
		}));
		if (!this.gc.serverPlayer)
		{
			this.gc.audioHandler.Fade(this.agent, "FlamethrowerFire");
			this.gc.audioHandler.Fade(this.agent, "FlamethrowerLoop");
			this.gc.audioHandler.Fade(this.agent, "GhostGibberFire");
			this.gc.audioHandler.Fade(this.agent, "GhostGibberLoop");
			this.gc.audioHandler.Fade(this.agent, "LeafBlowerFire");
			this.gc.audioHandler.Fade(this.agent, "LeafBlowerLoop");
			this.gc.audioHandler.Fade(this.agent, "FireExtinguisherFire");
			this.gc.audioHandler.Fade(this.agent, "FireExtinguisherLoop");
			this.gc.audioHandler.Fade(this.agent, "WaterCannonFire");
			this.gc.audioHandler.Fade(this.agent, "WaterCannonLoop");
			this.gc.audioHandler.Fade(this.agent, "ResearchGunFire");
			this.gc.audioHandler.Fade(this.agent, "ResearchGunLoop");
			this.agent.agentHitboxScript.shadowGO.SetActive(false);
			if (this.agent.lightReal != null)
			{
				this.agent.lightReal.gameObject.SetActive(false);
			}
			if (!this.agent.localPlayer)
			{
				this.agent.fellInHole = true;
				this.agent.agentHitboxScript.wholeBodyMode = 0;
				if (this.agent.isPlayer == 0)
				{
					this.agent.GetComponent<CircleCollider2D>().enabled = false;
					if (!this.gc.consoleVersion)
					{
						this.agent.EnableMouseboxes(false);
					}
					this.agent.EnableHitboxes(false);
					this.agent.agentItemColliderTr.GetComponent<BoxCollider2D>().enabled = false;
				}
				this.agent.agentHitboxScript.MustRefresh();
			}
		}
	}

	[ClientRpc]
	public void RpcFellInHoleReturnNPC()
	{
		if (!this.gc.serverPlayer)
		{
			this.agent.FellInHoleReturnNPC();
		}
	}

	[Command]
	public void CmdFreeSlave(NetworkInstanceId myAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(myAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			Debug.Log("CmdFreeSlave " + component);
			if (component != null && this.agent != null && component.relationships.GetRel(this.agent) != "Aligned" && component.isPlayer == 0)
			{
				component.relationships.SetRel(this.agent, "Friendly");
			}
			foreach (Agent agent in component.slaveOwners)
			{
				if (agent.movement.HasLOSObjectNormal(this.agent))
				{
					agent.relationships.SetRel(this.agent, "Hateful");
					agent.relationships.SetRelHate(this.agent, 5);
				}
				agent.gc.spawnerMain.SpawnDanger(agent, "Targeted", "Huge", component);
				agent.relationships.SetRel(component, "Hateful");
				agent.relationships.SetRelHate(component, 5);
				component.relationships.SetRel(agent, "Neutral");
			}
			component.agentInteractions.FreeSlave(component);
			foreach (InvItem invItem in component.inventory.InvItemList)
			{
				if (invItem.invItemName == "SlaveHelmet")
				{
					component.inventory.DestroyItem(invItem);
					break;
				}
			}
			this.gc.audioHandler.Play(component, "Hack");
			this.gc.spawnerMain.SpawnParticleEffect("Hack", component.tr.position, 0f);
		}
	}

	[Command]
	public void CmdRetrieveUsedChunks()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdRetrieveUsedChunks: ",
			this.agent,
			" - ",
			this.agent.playerUniqueID
		}));
		short[] array = new short[this.gc.loadLevel.usedChunksBeforeLevelLoad.Count];
		for (int i = 0; i < this.gc.loadLevel.usedChunksBeforeLevelLoad.Count; i++)
		{
			array[i] = (short)this.gc.loadLevel.usedChunksBeforeLevelLoad[i];
		}
		this.CallTargetRetrieveUsedChunks(base.connectionToClient, array);
	}

	[TargetRpc]
	public void TargetRetrieveUsedChunks(NetworkConnection targetConnection, short[] usedChunksArray)
	{
		if (!this.gc.loadLevel.startedLoadStuff2)
		{
			Debug.Log("TargetRetrieveUsedChunks - " + usedChunksArray.Length);
			if (this.gc.serverPlayer)
			{
				return;
			}
			this.gc.sessionData.usedChunks.Clear();
			for (int i = 0; i < usedChunksArray.Length; i++)
			{
				this.gc.sessionData.usedChunks.Add((int)usedChunksArray[i]);
			}
			this.gc.loadLevel.StartCoroutine(this.gc.loadLevel.loadStuff2());
		}
	}

	private IEnumerator WaitToSetupMore2()
	{
		while (!this.gotGameState || !this.gc.loadLevel.readyForSetupMore2)
		{
			yield return null;
		}
		this.gc.loadLevel.SetupMore2();
		yield break;
	}

	public void DestroyWall(Vector2 wallPos, Vector3 objectPos, bool burntDown, bool makeNoise, Agent agentBody)
	{
		if (!this.gc.serverPlayer && this.gc.tileInfo.destroyingWallRpc)
		{
			return;
		}
		if (!this.destroyingWallsEndOfFrame || this.timeDestroyingWallsEndOfFrame > 3f)
		{
			base.StartCoroutine(this.DestroyWallsEndOfFrame());
		}
		this.destroyingWallsPos.Add(wallPos);
		this.destroyingWallsObjectPos.Add(objectPos);
		this.destroyingWallsBurntDown = burntDown;
		this.destroyingWallsMakeNoise = makeNoise;
		this.destroyingWallsAgentBody = agentBody;
	}

	private IEnumerator DestroyWallsEndOfFrame()
	{
		Debug.Log("DestroyWallsEndOfFrame: " + this);
		this.destroyingWallsEndOfFrame = true;
		yield return null;
		yield return new WaitForEndOfFrame();
		this.destroyingWallsEndOfFrame = false;
		this.timeDestroyingWallsEndOfFrame = 0f;
		Vector2[] destroyingWallsPosArray = new Vector2[this.destroyingWallsPos.Count];
		Vector2[] destroyingWallsObjectPosArray = new Vector2[this.destroyingWallsObjectPos.Count];
		for (int i = 0; i < this.destroyingWallsPos.Count; i++)
		{
			destroyingWallsPosArray[i] = this.destroyingWallsPos[i];
		}
		for (int j = 0; j < this.destroyingWallsObjectPos.Count; j++)
		{
			destroyingWallsObjectPosArray[j] = this.destroyingWallsObjectPos[j];
		}
		Debug.Log(string.Concat(new object[] { "DestroyWallsEndOfFrame 2: ", this, " - ", destroyingWallsPosArray.Length, " - ", destroyingWallsObjectPosArray.Length }));
		NetworkInstanceId agentBodyID = NetworkInstanceId.Invalid;
		if (this.destroyingWallsAgentBody != null)
		{
			agentBodyID = this.destroyingWallsAgentBody.objectNetID;
		}
		if (this.gc.serverPlayer)
		{
			this.CallRpcDestroyWall(destroyingWallsPosArray, destroyingWallsObjectPosArray, this.destroyingWallsBurntDown, this.destroyingWallsMakeNoise, agentBodyID);
		}
		else
		{
			this.CallCmdDestroyWall(destroyingWallsPosArray, destroyingWallsObjectPosArray, this.destroyingWallsBurntDown, this.destroyingWallsMakeNoise, agentBodyID);
		}
		this.destroyingWallsBurntDown = false;
		this.destroyingWallsMakeNoise = false;
		this.destroyingWallsAgentBody = null;
		this.destroyingWallsPos.Clear();
		this.destroyingWallsObjectPos.Clear();
		yield break;
	}

	[Command]
	public void CmdDestroyWall(Vector2[] wallPos, Vector2[] objectPos, bool burntDown, bool makeNoise, NetworkInstanceId myAgentID)
	{
		Debug.Log(string.Concat(new object[] { "CmdDestroyWall: ", this, " - ", wallPos.Length }));
		GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
		Agent agent = null;
		if (gameObject != null)
		{
			agent = gameObject.GetComponent<Agent>();
		}
		for (int i = 0; i < wallPos.Length; i++)
		{
			try
			{
				if (objectPos.Length == wallPos.Length)
				{
					this.gc.tileInfo.DestroyWallTileAtPosition(wallPos[i].x, wallPos[i].y, objectPos[i], true, this.agent, burntDown, makeNoise, true, agent);
				}
				else
				{
					this.gc.tileInfo.DestroyWallTileAtPosition(wallPos[i].x, wallPos[i].y, Vector3.zero, true, this.agent, burntDown, makeNoise, true, agent);
				}
			}
			catch
			{
				Debug.LogError(string.Concat(new object[]
				{
					"Error Destroying Wall: ",
					wallPos.Length,
					" - ",
					wallPos[i].x,
					" - ",
					wallPos[i].y,
					" - ",
					objectPos[i],
					" - ",
					burntDown,
					" - ",
					makeNoise,
					" - ",
					agent
				}));
			}
		}
	}

	[ClientRpc]
	public void RpcDestroyWall(Vector2[] wallPos, Vector2[] objectPos, bool burntDown, bool makeNoise, NetworkInstanceId myAgentID)
	{
		if (!this.gc.serverPlayer)
		{
			Debug.Log(string.Concat(new object[] { "RpcDestroyWall: ", this, " - ", wallPos.Length }));
			GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
			Agent agent = null;
			if (gameObject != null)
			{
				agent = gameObject.GetComponent<Agent>();
			}
			this.gc.tileInfo.destroyingWallRpc = true;
			for (int i = 0; i < wallPos.Length; i++)
			{
				try
				{
					if (objectPos.Length == wallPos.Length)
					{
						this.gc.tileInfo.DestroyWallTileAtPosition(wallPos[i].x, wallPos[i].y, objectPos[i], false, null, burntDown, makeNoise, true, agent);
					}
					else
					{
						this.gc.tileInfo.DestroyWallTileAtPosition(wallPos[i].x, wallPos[i].y, Vector3.zero, false, null, burntDown, makeNoise, true, agent);
					}
				}
				catch
				{
					Debug.LogError(string.Concat(new object[]
					{
						"Error Destroying Wall: ",
						wallPos.Length,
						" - ",
						wallPos[i].x,
						" - ",
						wallPos[i].y,
						" - ",
						objectPos.Length,
						" - ",
						burntDown,
						" - ",
						makeNoise,
						" - ",
						agent
					}));
				}
			}
			this.gc.tileInfo.destroyingWallRpc = false;
		}
	}

	[ClientRpc]
	public void RpcSpillLiquid(Vector2 pos, string liquidType)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.tileInfo.SpillLiquid(pos, liquidType, false);
		}
	}

	[ClientRpc]
	public void RpcSpillOoze(Vector2 pos)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.tileInfo.SpillOoze(pos);
		}
	}

	[ClientRpc]
	public void RpcAgentSpillOil(Vector2 pos)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.tileInfo.SpillLiquid(pos, "Oil", false);
			InvItem invItem = this.agent.inventory.FindItem("OilContainer");
			if (invItem != null && !this.gc.challenges.Contains("InfiniteAmmo"))
			{
				this.agent.gun.SubtractBullets(1, invItem);
				if (this.agent.localPlayer)
				{
					this.gc.mainGUI.invInterface.DirtySlots();
				}
				this.gc.audioHandler.Play(this.agent, "PourOil");
				if (invItem.invItemCount <= 0 && this.agent.localPlayer)
				{
					this.agent.inventory.EquipWeapon(this.agent.inventory.fist);
				}
			}
		}
	}

	[ClientRpc]
	public void RpcDestroyWindow(int posX, int posY)
	{
		this.gc.tileInfo.tileArray[posX, posY].destroyedWindow = true;
		this.gc.tileInfo.tileArray[posX, posY + 1].destroyedWindow = true;
		this.gc.tileInfo.tileArray[posX, posY - 1].destroyedWindow = true;
	}

	public string GetChatPlayerColor(int myPlayerColor)
	{
		string text = string.Empty;
		switch (myPlayerColor)
		{
		case 1:
			text = "cyan";
			break;
		case 2:
			text = "lime";
			break;
		case 3:
			text = "magenta";
			break;
		case 4:
			text = "orange";
			break;
		}
		return text;
	}

	[ClientRpc]
	public void RpcSay(string myDialogue, bool importantText)
	{
		if (!this.gc.serverPlayer)
		{
			this.agent.Say(myDialogue, importantText);
		}
	}

	[ClientRpc]
	public void RpcSayDialogue(string type, bool importantText, NetworkInstanceId myNetID)
	{
		if (!this.gc.serverPlayer && myNetID != this.gc.playerAgent.objectNetID)
		{
			this.agent.SayDialogue(type, importantText, myNetID);
		}
	}

	[Command]
	public void CmdSayDialogue(string type, bool importantText, NetworkInstanceId agentNetID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(agentNetID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			if (component != null)
			{
				component.SayDialogue(type, importantText, this.agent.objectNetID);
			}
		}
	}

	public void SendChatAnnouncement(string myMessage, string myMessage2, string myMessage3)
	{
		this.SendChatAnnouncement(myMessage, myMessage2, myMessage3, 0);
	}

	public void SendChatAnnouncement(string myMessage, string myMessage2, string myMessage3, int myMessage4)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcSendChatAnnouncement(myMessage, myMessage2, myMessage3, myMessage4);
			}
			else
			{
				this.CallCmdSendChatAnnouncement(myMessage, myMessage2, myMessage3, myMessage4);
			}
		}
	}

	[Command]
	public void CmdSendChatAnnouncement(string myMessage, string myMessage2, string myMessage3, int myMessage4)
	{
		this.CallRpcSendChatAnnouncement(myMessage, myMessage2, myMessage3, myMessage4);
	}

	[ClientRpc]
	public void RpcSendChatAnnouncement(string myMessage, string myMessage2, string myMessage3, int myMessage4)
	{
		if (this.gc.chatLog.scrollBar == null || this.gc.chatLog.scrollBarGo == null)
		{
			Debug.Log("Too Early to send Chat Message " + myMessage);
			return;
		}
		bool flag = true;
		if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
		{
			flag = false;
		}
		string text = this.GetChatPlayerColor(this.agent.playerColor);
		if (myMessage == "LeftGame" || myMessage == "KickedPlayer2" || myMessage == "BannedPlayer2")
		{
			text = this.GetChatPlayerColor(int.Parse(myMessage3));
		}
		else if (myMessage == "RevivedAgent")
		{
			text = this.GetChatPlayerColor(int.Parse(myMessage3));
		}
		string text2 = string.Empty;
		switch (myMessage)
		{
		case "DiedAgent":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_DiedAgent", "Interface"),
				"</color><color=white> ",
				this.gc.nameDB.GetName(myMessage2, "Agent"),
				"</color><color=yellow> ",
				this.gc.nameDB.GetName("MultMsg_DiedAgent2", "Interface"),
				" </color><color=white>",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "DiedPlayer":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_DiedPlayer", "Interface"),
				"</color><color=white> ",
				myMessage2,
				"</color><color=yellow> ",
				this.gc.nameDB.GetName("MultMsg_DiedPlayer2", "Interface"),
				" </color><color=white>",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "DiedOther":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_DiedOther", "Interface"),
				"</color><color=white> ",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "DiedSelf":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_DiedSelf", "Interface"),
				"</color><color=white> ",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "KnockedOutAgent":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_KnockedOutAgent", "Interface"),
				"</color><color=white> ",
				this.gc.nameDB.GetName(myMessage2, "Agent"),
				"</color><color=yellow> ",
				this.gc.nameDB.GetName("MultMsg_KnockedOutAgent2", "Interface"),
				" </color><color=white>",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "KnockedOutPlayer":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage3, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_KnockedOutPlayer", "Interface"),
				"</color><color=white> ",
				myMessage2,
				"</color><color=yellow> ",
				this.gc.nameDB.GetName("MultMsg_KnockedOutPlayer2", "Interface"),
				" </color><color=white>",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "KnockedOutOther":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_KnockedOutOther", "Interface"),
				"</color><color=white> ",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "KnockedOutSelf":
		{
			string text3;
			if (myMessage4 == 0)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Interface");
			}
			else if (myMessage4 == 1)
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Item");
			}
			else
			{
				text3 = this.gc.nameDB.GetName(myMessage2, "Object");
			}
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_KnockedOutSelf", "Interface"),
				"</color><color=white> ",
				text3,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		case "Suicided":
			text2 = "<color=yellow>* " + this.gc.nameDB.GetName("MultMsg_Suicided", "Interface") + "</color>";
			goto IL_2833;
		case "RevivedAgent":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				myMessage2,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_RevivedAgent", "Interface"),
				"</color><color=white> ",
				this.agent.playerUniqueID,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "AcceptedQuest":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_AcceptedQuest", "Interface"),
				"</color><color=white> \"",
				this.gc.nameDB.GetName(myMessage2, "Interface"),
				"\"</color>"
			});
			goto IL_2833;
		case "CompletedQuest":
			if (this.gc.multiplayerMode && myMessage3 == "Nugget")
			{
				text2 = string.Concat(new string[]
				{
					"<color=",
					text,
					">",
					this.agent.playerUniqueID,
					" </color><color=yellow>",
					this.gc.nameDB.GetName("MultMsg_CompletedQuest", "Interface"),
					"</color><color=white> \"",
					this.gc.nameDB.GetName(myMessage2, "Interface"),
					"\"</color><color=yellow> ",
					this.gc.nameDB.GetName("MultMsg_CompletedQuest2Everyone", "Interface"),
					" </color><color=white>",
					this.gc.nameDB.GetName(myMessage3, "Item"),
					"</color>"
				});
				if (myMessage4 > 1)
				{
					string text4 = text2;
					text2 = string.Concat(new object[] { text4, " (", myMessage4, ")" });
				}
			}
			else
			{
				text2 = string.Concat(new string[]
				{
					"<color=",
					text,
					">",
					this.agent.playerUniqueID,
					" </color><color=yellow>",
					this.gc.nameDB.GetName("MultMsg_CompletedQuest", "Interface"),
					"</color><color=white> \"",
					this.gc.nameDB.GetName(myMessage2, "Interface"),
					"\"</color><color=yellow> ",
					this.gc.nameDB.GetName("MultMsg_CompletedQuest2", "Interface"),
					" </color><color=white>",
					this.gc.nameDB.GetName(myMessage3, "Item"),
					"</color>"
				});
				if (myMessage4 > 1)
				{
					string text4 = text2;
					text2 = string.Concat(new object[] { text4, " (", myMessage4, ")" });
				}
			}
			goto IL_2833;
		case "FailedQuest":
			text2 = string.Concat(new string[]
			{
				"<color=yellow>",
				this.gc.nameDB.GetName("MultMsg_FailedQuest", "Interface"),
				"</color><color=white> \"",
				this.gc.nameDB.GetName(myMessage2, "Interface"),
				"\" - ",
				this.gc.nameDB.GetName(myMessage3, "Interface"),
				"</color>"
			});
			goto IL_2833;
		case "CompletedBigQuest":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_CompletedBigQuest", "Interface"),
				"</color>"
			});
			goto IL_2833;
		case "FailedBigQuest":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_FailedBigQuest", "Interface"),
				"</color>"
			});
			goto IL_2833;
		case "AllQuestsComplete":
			text2 = "<color=yellow>* " + this.gc.nameDB.GetName("MultMsg_AllQuestsComplete", "Interface") + "</color>";
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "JoinedGame":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				myMessage2,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_JoinedGame", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "JoinedLevel":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				myMessage2,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_JoinedLevel", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "LeftGame":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				myMessage2,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_LeftGame", "Interface"),
				"</color>"
			});
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			if (this.gc.playerAgent.playerColor == int.Parse(myMessage3))
			{
				Debug.Log("Disconnected, but not really?");
				if (!this.gc.loadLevel.restartingGame)
				{
					this.gc.loadLevel.QuitToMainMenu("Disconnected");
				}
			}
			goto IL_2833;
		case "SelectedCharacter":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_SelectedCharacter", "Interface"),
				"</color><color=white> \"",
				this.gc.nameDB.GetName(myMessage2, "Agent"),
				"\"</color>"
			});
			if (text2.Contains("E_"))
			{
				text2 = string.Concat(new string[]
				{
					"<color=",
					text,
					">",
					this.agent.playerUniqueID,
					" </color><color=yellow>",
					this.gc.nameDB.GetName("MultMsg_SelectedCharacter", "Interface"),
					"</color><color=white> \"",
					myMessage2,
					"\"</color>"
				});
			}
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "SelectedCharacterCustom":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_SelectedCharacter", "Interface"),
				"</color><color=white> \"",
				myMessage2,
				"\"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "DeselectedCharacter":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_DeselectedCharacter", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			if (this.gc.serverPlayer)
			{
				if (this.agent.customCharacterData != null)
				{
					this.agent.customCharacterData.exceededPoints = false;
				}
				base.StartCoroutine(this.ExceedCheckLate());
			}
			goto IL_2833;
		case "WantsToGo":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_WantsToGo", "Interface"),
				"</color>"
			});
			if (myMessage2 != string.Empty)
			{
				text2 = text2 + " (" + this.gc.nameDB.GetName(myMessage2 + "Name", "Interface") + ")";
				if (this.gc.serverPlayer)
				{
					bool flag2 = this.gc.challenges.Contains("QuickGame");
					if (myMessage2 != null)
					{
						if (!(myMessage2 == "Floor1"))
						{
							if (!(myMessage2 == "Floor2"))
							{
								if (!(myMessage2 == "Floor3"))
								{
									if (!(myMessage2 == "Floor4"))
									{
										if (myMessage2 == "Floor5")
										{
											if (flag2)
											{
												this.gc.sessionDataBig.elevatorLevel = 9;
											}
											else
											{
												this.gc.sessionDataBig.elevatorLevel = 13;
											}
										}
									}
									else if (flag2)
									{
										this.gc.sessionDataBig.elevatorLevel = 7;
									}
									else
									{
										this.gc.sessionDataBig.elevatorLevel = 10;
									}
								}
								else if (flag2)
								{
									this.gc.sessionDataBig.elevatorLevel = 5;
								}
								else
								{
									this.gc.sessionDataBig.elevatorLevel = 7;
								}
							}
							else if (flag2)
							{
								this.gc.sessionDataBig.elevatorLevel = 3;
							}
							else
							{
								this.gc.sessionDataBig.elevatorLevel = 4;
							}
						}
						else
						{
							this.gc.sessionDataBig.elevatorLevel = 1;
						}
					}
				}
			}
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "NeedsMoreTime":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_NeedsMoreTime", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "FinishedLevel":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_FinishedLevel", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "LevelUp":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_LevelUp", "Interface"),
				"</color><color=white> ",
				myMessage2,
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "ReadyForNextLevel":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_ReadyForNextLevel", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		case "ChoseTrait":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_ChoseTrait", "Interface"),
				"</color><color=white> \"",
				this.gc.nameDB.GetName(myMessage2, "StatusEffect"),
				"\" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_ChoseTrait2", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			base.StartCoroutine(this.DoPauseLevelEndCountdowns());
			goto IL_2833;
		case "KickedPlayer":
			if (this.agent == this.gc.playerAgent)
			{
				this.gc.loadLevel.QuitToMainMenu("Kicked");
			}
			else
			{
				text2 = string.Concat(new string[]
				{
					"<color=",
					text,
					">",
					this.agent.playerUniqueID,
					" </color><color=yellow>",
					this.gc.nameDB.GetName("MultMsg_KickedPlayer", "Interface"),
					"</color>"
				});
				if (this.agent != this.gc.playerAgent)
				{
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
				}
			}
			goto IL_2833;
		case "KickedPlayer2":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				myMessage2,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_KickedPlayer", "Interface"),
				"</color>"
			});
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			if (this.gc.playerAgent.playerColor == int.Parse(myMessage3) && !this.gc.loadLevel.restartingGame)
			{
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
			}
			goto IL_2833;
		case "BannedPlayer":
			if (this.agent == this.gc.playerAgent)
			{
				this.gc.loadLevel.QuitToMainMenu("Banned");
			}
			else
			{
				text2 = string.Concat(new string[]
				{
					"<color=",
					text,
					">",
					this.agent.playerUniqueID,
					" </color><color=yellow>",
					this.gc.nameDB.GetName("MultMsg_BannedPlayer", "Interface"),
					"</color>"
				});
				if (this.agent != this.gc.playerAgent)
				{
					this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
				}
			}
			goto IL_2833;
		case "BannedPlayer2":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				myMessage2,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_BannedPlayer", "Interface"),
				"</color>"
			});
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			if (this.gc.playerAgent.playerColor == int.Parse(myMessage3) && !this.gc.loadLevel.restartingGame)
			{
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
			}
			goto IL_2833;
		case "ChangedPVPMode":
			text2 = string.Concat(new string[]
			{
				"<color=yellow>* ",
				this.gc.nameDB.GetName("MultMsg_ChangedPVPMode", "Interface"),
				": ",
				this.gc.nameDB.GetName(myMessage2, "Interface"),
				"</color>"
			});
			if (!this.gc.serverPlayer)
			{
				if (myMessage2 == "Off")
				{
					this.gc.pvp = false;
				}
				else
				{
					this.gc.pvp = true;
				}
			}
			goto IL_2833;
		case "AddedChallenge":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_AddedChallenge", "Interface"),
				"</color><color=white> \"",
				this.gc.unlocks.GetChallengeName(myMessage2),
				"\"</color>"
			});
			if (!this.gc.challenges.Contains(myMessage2))
			{
				this.gc.challenges.Add(myMessage2);
				this.gc.originalChallenges.Add(myMessage2);
				this.gc.sessionDataBig.challenges = this.gc.challenges;
				this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
				this.gc.SetDailyRunText();
				this.gc.mainGUI.scrollingMenuScript.UpdateOtherVisibleMenus("Challenges");
				if (myMessage2 == "SuperSpecialCharacters" && !this.gc.serverPlayer)
				{
					try
					{
						this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
					}
					catch
					{
					}
				}
			}
			goto IL_2833;
		case "RemovedChallenge":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_RemovedChallenge", "Interface"),
				"</color><color=white> \"",
				this.gc.unlocks.GetChallengeName(myMessage2),
				"\"</color>"
			});
			if (this.gc.challenges.Contains(myMessage2))
			{
				this.gc.challenges.Remove(myMessage2);
				this.gc.originalChallenges.Remove(myMessage2);
				this.gc.sessionDataBig.challenges = this.gc.challenges;
				this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
				this.gc.SetDailyRunText();
				this.gc.mainGUI.scrollingMenuScript.UpdateOtherVisibleMenus("Challenges");
				if (myMessage2 == "SuperSpecialCharacters" && !this.gc.serverPlayer)
				{
					try
					{
						this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
					}
					catch
					{
					}
				}
			}
			goto IL_2833;
		case "ClearedAllChallenges":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_ClearedAllChallenges", "Interface"),
				"</color>"
			});
			this.gc.challenges.Clear();
			this.gc.originalChallenges.Clear();
			this.gc.sessionDataBig.challenges = this.gc.challenges;
			this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
			this.gc.SetDailyRunText();
			this.gc.mainGUI.scrollingMenuScript.UpdateOtherVisibleMenus("Challenges");
			if (!this.gc.serverPlayer)
			{
				try
				{
					this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
				}
				catch
				{
				}
			}
			goto IL_2833;
		case "LoadedNewChallenges":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_LoadedNewChallenges", "Interface"),
				"</color>"
			});
			goto IL_2833;
		case "AddedSeed":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_AddedSeed", "Interface"),
				": </color><color=white>",
				myMessage2,
				"</color>"
			});
			this.gc.sessionDataBig.userSetSeed = myMessage2;
			this.gc.SetDailyRunText();
			goto IL_2833;
		case "RemovedSeed":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_RemovedSeed", "Interface"),
				"</color>"
			});
			this.gc.sessionDataBig.userSetSeed = string.Empty;
			this.gc.SetDailyRunText();
			goto IL_2833;
		case "WaitingForTwitchVoteDisasters":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_WaitingForTwitchVoteDisasters", "Interface"),
				"</color>"
			});
			this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Add(this.agent);
			goto IL_2833;
		case "WaitingForTwitchVoteTraits":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_WaitingForTwitchVoteTraits", "Interface"),
				"</color>"
			});
			this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Add(this.agent);
			goto IL_2833;
		case "ChoseDisaster":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_ChoseDisaster", "Interface"),
				"</color><color=white> \"",
				this.gc.nameDB.GetName("LevelFeeling" + myMessage2 + "_Name", "Interface"),
				"\" </color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			base.StartCoroutine(this.DoPauseLevelEndCountdowns());
			goto IL_2833;
		case "WonGame":
			text2 = string.Concat(new string[]
			{
				"<color=",
				text,
				">",
				myMessage2,
				" </color><color=yellow>",
				this.gc.nameDB.GetName("MultMsg_WonGame", "Interface"),
				"</color>"
			});
			if (this.agent != this.gc.playerAgent)
			{
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatAnnouncement");
			}
			goto IL_2833;
		}
		text2 = "<color=yellow>" + this.gc.nameDB.GetName("MultMsg_" + myMessage, "Interface") + "</color> ";
		IL_2833:
		Debug.Log(text2);
		this.gc.chatLog.AddChatlogText(text2, flag);
	}

	private IEnumerator DoPauseLevelEndCountdowns()
	{
		yield return new WaitForSeconds(5f);
		this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Remove(this.agent);
		yield break;
	}

	public void ShowChatMessage(string myMessage)
	{
		bool flag = true;
		if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
		{
			flag = false;
		}
		string chatPlayerColor = this.GetChatPlayerColor(this.agent.playerColor);
		if (!this.agent.localPlayer && this.gc.sessionDataBig.profanityFilter)
		{
			myMessage = BWFManager.ReplaceAll(myMessage, this.gc.bwfMask, this.gc.bwfSources);
		}
		string text = string.Concat(new string[]
		{
			"<color=",
			chatPlayerColor,
			">",
			this.agent.playerUniqueID,
			"</color> ",
			myMessage
		});
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatMessage");
		this.gc.chatLog.AddChatlogText(text, flag);
		if (!this.gc.ending.enabled && !this.agent.oma.notReadyToEnterLevel)
		{
			this.agent.Say(myMessage);
		}
	}

	public void ShowChatMessagePersonal(string myMessage)
	{
		bool flag = true;
		if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
		{
			flag = false;
		}
		this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatMessage");
		this.gc.chatLog.AddChatlogText(myMessage, flag);
	}

	public void ShowChatCommand(string myMessage)
	{
		string chatPlayerColor = this.GetChatPlayerColor(this.agent.playerColor);
		string text = string.Empty;
		switch (myMessage)
		{
		case "Welcome":
			if (this.gc.consoleVersion)
			{
				if (this.gc.switchVersion)
				{
					text = this.gc.nameDB.GetName("Chat_Welcome_Switch", "Interface");
				}
				else if (this.gc.xboxVersion)
				{
					text = this.gc.nameDB.GetName("Chat_Welcome_Xbox", "Interface");
				}
				else if (this.gc.ps4Version)
				{
					text = this.gc.nameDB.GetName("Chat_Welcome_PS4", "Interface");
				}
			}
			else
			{
				text = this.gc.nameDB.GetName("Chat_Welcome", "Interface");
			}
			break;
		case "/help":
			text = string.Concat(new string[]
			{
				string.Empty,
				this.gc.nameDB.GetName("Chat_HelpKick", "Interface"),
				"\n",
				this.gc.nameDB.GetName("Chat_HelpBan", "Interface"),
				"\n",
				this.gc.nameDB.GetName("Chat_HelpMe", "Interface"),
				"\n",
				this.gc.nameDB.GetName("Chat_HelpWho", "Interface"),
				"\n",
				this.gc.nameDB.GetName("Chat_HelpInvite", "Interface")
			});
			break;
		case "/ping":
			text = this.gc.playerAgent.clientPing.ToString();
			break;
		case "/who":
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				string chatPlayerColor2 = this.GetChatPlayerColor(this.gc.playerAgentList[i].playerColor);
				if (i > 0)
				{
					text += "\n";
				}
				string text2 = text;
				text = string.Concat(new string[]
				{
					text2,
					"<color=",
					chatPlayerColor2,
					">",
					this.gc.playerAgentList[i].playerUniqueID,
					"</color>"
				});
				if (this.gc.playerAgentList[i].agentRealName != "E_" && this.gc.playerAgentList[i].agentRealName != string.Empty && this.gc.playerAgentList[i].agentRealName != null)
				{
					text = text + " (" + this.gc.playerAgentList[i].agentRealName + ")";
				}
			}
			break;
		}
		case "/invite":
			if (this.gc.sessionDataBig.usingSteam && this.gc.sessionDataBig.multGameType == "Internet" && this.gc.steamGog.Initialized())
			{
				if (this.gc.usingGalaxy)
				{
					if (this.gc.usingGog)
					{
						this.gc.steamGog.ShowOverlayInviteDialog();
					}
					else
					{
						this.steamFriendList.Clear();
						for (int j = 0; j < SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagAll); j++)
						{
							CSteamID friendByIndex = SteamFriends.GetFriendByIndex(j, EFriendFlags.k_EFriendFlagAll);
							if (SteamFriends.GetFriendPersonaState(friendByIndex) != EPersonaState.k_EPersonaStateOffline)
							{
								this.steamFriendList.Add(friendByIndex);
							}
						}
						for (int k = 0; k < this.steamFriendList.Count; k++)
						{
							string friendPersonaName = SteamFriends.GetFriendPersonaName(this.steamFriendList[k]);
							string text2 = text;
							text = string.Concat(new object[]
							{
								text2,
								k + 1,
								". ",
								friendPersonaName,
								" "
							});
						}
						text = text + "\n* " + this.gc.nameDB.GetName("WhichPlayerInvite", "Interface");
					}
				}
				else
				{
					SteamFriends.ActivateGameOverlay("LobbyInvite");
				}
			}
			break;
		case "/cheat":
			if (!this.gc.sessionDataBig.cheatMode)
			{
			}
			break;
		case "/kick":
			if (this.gc.serverPlayer)
			{
				text += this.gc.nameDB.GetName("WhichPlayerKick", "Interface");
				bool flag = false;
				for (int l = 0; l < this.gc.playerAgentList.Count; l++)
				{
					Agent agent = this.gc.playerAgentList[l];
					if (agent != this.agent.gc.playerAgent)
					{
						flag = true;
						string chatPlayerColor3 = this.GetChatPlayerColor(this.gc.playerAgentList[l].playerColor);
						if (l > 0)
						{
							text += "\n";
						}
						string text2 = text;
						text = string.Concat(new object[]
						{
							text2,
							"<color=",
							chatPlayerColor3,
							">",
							this.gc.playerAgentList[l].playerColor,
							". ",
							this.gc.playerAgentList[l].playerUniqueID,
							"</color>"
						});
						if (this.gc.playerAgentList[l].agentRealName != "E_" && this.gc.playerAgentList[l].agentRealName != string.Empty && this.gc.playerAgentList[l].agentRealName != null)
						{
							text = text + " (" + this.gc.playerAgentList[l].agentRealName + ")";
						}
					}
				}
				if (!flag)
				{
					text = text + "\n" + this.gc.nameDB.GetName("NoPlayersToKick", "Interface");
				}
			}
			break;
		case "/kick 1":
			this.KickPlayerNum(1, false);
			break;
		case "/kick 2":
			this.KickPlayerNum(2, false);
			break;
		case "/kick 3":
			this.KickPlayerNum(3, false);
			break;
		case "/kick 4":
			this.KickPlayerNum(4, false);
			break;
		case "/ban":
			if (this.gc.serverPlayer)
			{
				text += this.gc.nameDB.GetName("WhichPlayerBan", "Interface");
				bool flag2 = false;
				for (int m = 0; m < this.gc.playerAgentList.Count; m++)
				{
					Agent agent2 = this.gc.playerAgentList[m];
					if (agent2 != this.agent.gc.playerAgent)
					{
						flag2 = true;
						string chatPlayerColor4 = this.GetChatPlayerColor(this.gc.playerAgentList[m].playerColor);
						if (m > 0)
						{
							text += "\n";
						}
						string text2 = text;
						text = string.Concat(new object[]
						{
							text2,
							"<color=",
							chatPlayerColor4,
							">",
							this.gc.playerAgentList[m].playerColor,
							". ",
							this.gc.playerAgentList[m].playerUniqueID,
							"</color>"
						});
						if (this.gc.playerAgentList[m].agentRealName != "E_" && this.gc.playerAgentList[m].agentRealName != string.Empty && this.gc.playerAgentList[m].agentRealName != null)
						{
							text = text + " (" + this.gc.playerAgentList[m].agentRealName + ")";
						}
					}
				}
				if (!flag2)
				{
					text = text + "\n" + this.gc.nameDB.GetName("NoPlayersToBan", "Interface");
				}
			}
			break;
		case "/ban 1":
			this.KickPlayerNum(1, true);
			break;
		case "/ban 2":
			this.KickPlayerNum(2, true);
			break;
		case "/ban 3":
			this.KickPlayerNum(3, true);
			break;
		case "/ban 4":
			this.KickPlayerNum(4, true);
			break;
		}
		if (myMessage.Contains("/me "))
		{
			string text3 = myMessage.Substring(4);
			text = string.Concat(new string[]
			{
				"<color=",
				chatPlayerColor,
				">",
				this.agent.playerUniqueID,
				" </color><color=yellow>",
				text3,
				"</color>"
			});
		}
		else if (myMessage.Contains("/kick ") && this.gc.serverPlayer)
		{
			this.KickPlayer(myMessage, false);
		}
		else if (myMessage.Contains("/ban ") && this.gc.serverPlayer)
		{
			this.KickPlayer(myMessage, true);
		}
		else if (myMessage.Contains("/invite ") && this.gc.usingGalaxy && !this.gc.usingGog)
		{
			bool flag3 = false;
			for (int n = 0; n < SteamFriends.GetFriendCount(EFriendFlags.k_EFriendFlagAll); n++)
			{
				string friendPersonaName2 = SteamFriends.GetFriendPersonaName(SteamFriends.GetFriendByIndex(n, EFriendFlags.k_EFriendFlagAll));
				if (myMessage.ToLower().Contains(friendPersonaName2.ToLower()))
				{
					CSteamID friendByIndex2 = SteamFriends.GetFriendByIndex(n, EFriendFlags.k_EFriendFlagAll);
					string text4 = "lobby_" + this.gc.networkManagerExtra.myLobby.ToString();
					SteamFriends.InviteUserToGame(friendByIndex2, text4);
					flag3 = true;
					Debug.Log("Invite: " + friendPersonaName2 + " - " + text4);
					text = string.Concat(new string[]
					{
						"<color=yellow>",
						this.gc.nameDB.GetName("Invited", "Interface"),
						" ",
						friendPersonaName2,
						"</color>"
					});
					break;
				}
			}
			if (!flag3)
			{
				try
				{
					string[] array = new string[] { " " };
					string[] array2 = myMessage.Split(array, 2, StringSplitOptions.RemoveEmptyEntries);
					int num2 = int.Parse(array2[1]) - 1;
					CSteamID csteamID = CSteamID.Nil;
					try
					{
						csteamID = this.steamFriendList[num2];
					}
					catch
					{
					}
					if (csteamID.m_SteamID != 0UL)
					{
						string text5 = "lobby_" + this.gc.networkManagerExtra.myLobby.ToString();
						SteamFriends.InviteUserToGame(csteamID, text5);
						string friendPersonaName3 = SteamFriends.GetFriendPersonaName(csteamID);
						flag3 = true;
						Debug.Log(string.Concat(new object[] { "Invite: ", friendPersonaName3, " - ", text5, " - ", csteamID }));
						text = string.Concat(new string[]
						{
							"<color=yellow>",
							this.gc.nameDB.GetName("Invited", "Interface"),
							" ",
							friendPersonaName3,
							"</color>"
						});
					}
				}
				catch
				{
				}
			}
			if (!flag3)
			{
				text = "<color=yellow>" + this.gc.nameDB.GetName("InviteNotSent", "Interface") + "</color>";
			}
		}
		if (text != string.Empty)
		{
			bool flag4 = true;
			if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
			{
				flag4 = false;
			}
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatCommand");
			this.gc.chatLog.AddChatlogText(text, flag4);
		}
	}

	public void SendChatMessage(string myMessage)
	{
		if (myMessage.ToCharArray()[0] == '/')
		{
			this.ShowChatCommand(myMessage);
		}
		else
		{
			myMessage = myMessage.Replace("<", string.Empty);
			myMessage = myMessage.Replace(">", string.Empty);
			this.ShowChatMessage(myMessage);
			if (this.gc.multiplayerMode)
			{
				if (this.gc.serverPlayer)
				{
					this.gc.playerAgent.objectMult.CallRpcSendChatMessage(myMessage);
				}
				else
				{
					this.gc.playerAgent.objectMult.CallCmdSendChatMessage(myMessage);
				}
			}
		}
	}

	[Command]
	public void CmdSendChatMessage(string myMessage)
	{
		this.ShowChatMessage(myMessage);
		this.CallRpcSendChatMessage(myMessage);
	}

	[ClientRpc]
	public void RpcSendChatMessage(string myMessage)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.ShowChatMessage(myMessage);
		}
	}

	public void SendChatMessageEmote(string myMessage)
	{
		this.ShowChatMessage(this.gc.nameDB.GetName(myMessage, "Interface"));
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.gc.playerAgent.objectMult.CallRpcSendChatMessageEmote(myMessage);
			}
			else
			{
				this.gc.playerAgent.objectMult.CallCmdSendChatMessageEmote(myMessage);
			}
		}
	}

	[Command]
	public void CmdSendChatMessageEmote(string myMessage)
	{
		this.ShowChatMessage(this.gc.nameDB.GetName(myMessage, "Interface"));
		this.CallRpcSendChatMessageEmote(myMessage);
	}

	[ClientRpc]
	public void RpcSendChatMessageEmote(string myMessage)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.ShowChatMessage(this.gc.nameDB.GetName(myMessage, "Interface"));
		}
	}

	public void KickPlayer(string myMessage, bool isBanned)
	{
		Agent agent = null;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (myMessage.ToLower().Contains(this.gc.playerAgentList[i].playerUniqueID.ToLower()))
			{
				agent = this.gc.playerAgentList[i];
			}
		}
		if (agent != null && agent != this.gc.playerAgent)
		{
			agent.clientQuitting = true;
			if (isBanned)
			{
				for (int j = 0; j < this.gc.networkManagerExtra.agentListSolid.Count; j++)
				{
					if (this.gc.networkManagerExtra.agentListSolid[j] == agent)
					{
						try
						{
							if (!this.gc.sessionDataBig.banList.Contains(this.gc.networkManagerExtra.networkConnectionList[j].address))
							{
								this.gc.sessionDataBig.banList.Add(this.gc.networkManagerExtra.networkConnectionList[j].address);
							}
							break;
						}
						catch
						{
						}
					}
				}
				if (!this.gc.sessionDataBig.banList.Contains(agent.playerUniqueID))
				{
					this.gc.sessionDataBig.banList.Add(agent.playerUniqueID);
				}
				if (!this.gc.sessionDataBig.banList2.Contains(agent.steamID))
				{
					this.gc.sessionDataBig.banList2.Add(agent.steamID);
				}
				agent.clientBeingBanned = true;
			}
			else
			{
				agent.clientBeingKicked = true;
			}
			for (int k = 0; k < this.gc.networkManagerExtra.agentListSolid.Count; k++)
			{
				if (this.gc.networkManagerExtra.agentListSolid[k] == agent)
				{
					this.gc.networkManagerExtra.DisconnectReal(k);
					break;
				}
			}
		}
	}

	public void KickPlayerNum(int myNum, bool isBanned)
	{
		Agent agent = null;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent2 = this.gc.playerAgentList[i];
			if (agent2 != this.agent.gc.playerAgent && agent2.playerColor == myNum)
			{
				agent = agent2;
				break;
			}
		}
		if (agent != null && agent != this.gc.playerAgent)
		{
			agent.clientQuitting = true;
			if (isBanned)
			{
				if (!this.gc.sessionDataBig.banList.Contains(agent.playerUniqueID))
				{
					this.gc.sessionDataBig.banList.Add(agent.playerUniqueID);
				}
				if (!this.gc.sessionDataBig.banList2.Contains(agent.steamID))
				{
					this.gc.sessionDataBig.banList2.Add(agent.steamID);
				}
				agent.clientBeingBanned = true;
			}
			else
			{
				agent.clientBeingKicked = true;
			}
			for (int j = 0; j < this.gc.networkManagerExtra.agentListSolid.Count; j++)
			{
				if (this.gc.networkManagerExtra.agentListSolid[j] == agent)
				{
					this.gc.networkManagerExtra.DisconnectReal(j);
					break;
				}
			}
		}
	}

	public void LoadedMutators()
	{
		string[] array = new string[this.gc.challenges.Count];
		for (int i = 0; i < this.gc.challenges.Count; i++)
		{
			array[i] = this.gc.challenges[i];
		}
		this.CallRpcLoadedMutators(array);
	}

	[ClientRpc]
	public void RpcLoadedMutators(string[] challengesArray)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.challenges.Clear();
			this.gc.originalChallenges.Clear();
			for (int i = 0; i < challengesArray.Length; i++)
			{
				this.gc.challenges.Add(challengesArray[i]);
				this.gc.originalChallenges.Add(challengesArray[i]);
			}
			this.gc.sessionDataBig.challenges = this.gc.challenges;
			this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
			this.gc.SetDailyRunText();
			this.gc.mainGUI.scrollingMenuScript.UpdateOtherVisibleMenus("Challenges");
			try
			{
				this.gc.mainGUI.characterSelectScript.RefreshSuperSpecials();
			}
			catch
			{
			}
		}
	}

	public void SetRel(Agent otherAgent, string newRel)
	{
		this.SetRel(otherAgent, newRel, false);
	}

	public void SetRel(Agent otherAgent, string newRel, bool mustSendToClient)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer && !this.agent.isDummy)
		{
			if (!this.gc.loadComplete)
			{
				if (this.agent.playerColor == 0 || otherAgent.playerColor == 0)
				{
					if (!(this.agent.employer != null) && !(otherAgent.employer != null))
					{
						return;
					}
				}
			}
			if (this.agent.playerColor == 0 && otherAgent.playerColor == 0)
			{
				if (!(this.agent.employer != null) && !(otherAgent.employer != null))
				{
					if (!(this.agent.mindControlAgent != null) && !(otherAgent.mindControlAgent != null))
					{
						if ((!this.agent.objectAgent && !otherAgent.objectAgent) || this.gc.loadLevel.recentlyStartedLevel)
						{
							return;
						}
					}
				}
			}
			if (newRel != this.agent.relationships.GetRel(otherAgent) || mustSendToClient)
			{
				int num = 0;
				switch (newRel)
				{
				case "Aligned":
					num = 0;
					break;
				case "Loyal":
					num = 1;
					break;
				case "Friendly":
					num = 2;
					break;
				case "Submissive":
					num = 3;
					break;
				case "Neutral":
					num = 4;
					break;
				case "Annoyed":
					num = 5;
					break;
				case "Hateful":
					num = 6;
					break;
				}
				if (otherAgent.playerColor > 1)
				{
					this.agent.objectMult.SetRelPlayer(otherAgent.playerColor, num);
				}
				this.CallRpcSetRel(otherAgent.objectNetID, num, this.agent.justHitByAgent3);
			}
		}
	}

	public string GetRelFromInt(int relType)
	{
		switch (relType)
		{
		case 0:
			return "Aligned";
		case 1:
			return "Loyal";
		case 2:
			return "Friendly";
		case 3:
			return "Submissive";
		case 4:
			return "Neutral";
		case 5:
			return "Annoyed";
		case 6:
			return "Hateful";
		default:
			return "Neutral";
		}
	}

	[ClientRpc]
	public void RpcSetRel(NetworkInstanceId otherAgentID, int relType, bool justHitByAgent3)
	{
		if (!this.gc.serverPlayer)
		{
			string relFromInt = this.GetRelFromInt(relType);
			base.StartCoroutine(this.SetRelWhenAgentSpawned(otherAgentID, relFromInt, justHitByAgent3));
		}
	}

	private IEnumerator SetRelWhenAgentSpawned(NetworkInstanceId otherAgentID, string newRel, bool justHitByAgent3)
	{
		float timeWaited = 0f;
		GameObject otherAgentGo = null;
		do
		{
			otherAgentGo = ClientScene.FindLocalObject(otherAgentID);
			timeWaited += Time.deltaTime;
			yield return null;
		}
		while (otherAgentGo == null && timeWaited < 5f);
		if (otherAgentGo != null)
		{
			Agent otherAgent = otherAgentGo.GetComponent<Agent>();
			if (!this.agent.didStartReal || !otherAgent.didStartReal)
			{
				do
				{
					if (!this.agent.didStartReal || !otherAgent.didStartReal)
					{
						yield return null;
					}
				}
				while (!this.agent.didStartReal || !otherAgent.didStartReal);
			}
			if (justHitByAgent3)
			{
				this.agent.justHitByAgent3 = true;
			}
			this.agent.relationships.SetRel(otherAgent, newRel, true);
			this.agent.justHitByAgent3 = false;
		}
		yield break;
	}

	public void OwnCheckPosition(Vector2 myPosition, int strikes)
	{
		Debug.Log(string.Concat(new object[] { "CmdOwnCheckPosition: ", myPosition, " - ", strikes }));
		this.CallCmdOwnCheckPosition(myPosition, strikes);
	}

	[Command]
	public void CmdOwnCheckPosition(Vector2 myPosition, int strikes)
	{
		this.gc.OwnCheckPosition(this.agent, myPosition, strikes);
	}

	public void OwnCheck(GameObject affectedGameObject, string ownCheckType, int strikes, Fire fire)
	{
		int num = 0;
		switch (ownCheckType)
		{

			num = 0;
			break;
		case "AgentBody":
			num = 1;
			break;
		case "Door":
			num = 2;
			break;
		case "Fire":
			num = 3;
			break;
		case "Explosion":
			num = 4;
			break;
		case "Security":
			num = 5;
			break;
		case "Agent":
			num = 6;
			break;
		case "Operating":
			num = 7;
			break;
		}
		int num3 = -1;
		if (fire != null)
		{
			num3 = fire.fireNetID;
		}
		Debug.Log(string.Concat(new object[] { "CmdOwnCheck: ", affectedGameObject, " - ", ownCheckType, " - ", strikes, " - ", num3 }));
		NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
		if (affectedGameObject.CompareTag("ObjectRealSprite"))
		{
			networkInstanceId = affectedGameObject.GetComponent<ObjectSprite>().playFieldObject.objectNetID;
		}
		else if (affectedGameObject.CompareTag("ObjectReal"))
		{
			networkInstanceId = affectedGameObject.GetComponent<ObjectReal>().objectNetID;
		}
		else if (affectedGameObject.CompareTag("Item"))
		{
			networkInstanceId = affectedGameObject.GetComponent<Item>().objectNetID;
		}
		else
		{
			if (affectedGameObject.CompareTag("Wall"))
			{
				this.CallCmdOwnCheckWall(affectedGameObject.transform.position, num, strikes, num3);
				return;
			}
			if (affectedGameObject.CompareTag("AgentSprite"))
			{
				networkInstanceId = affectedGameObject.GetComponent<ObjectSprite>().playFieldObject.objectNetID;
			}
			else if (affectedGameObject.CompareTag("Agent"))
			{
				networkInstanceId = affectedGameObject.GetComponent<Agent>().objectNetID;
			}
		}
		this.CallCmdOwnCheck(networkInstanceId, num, strikes, num3);
	}

	[Command]
	public void CmdOwnCheck(NetworkInstanceId affectedGameObjectID, int ownCheckNum, int strikes, int fireID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(affectedGameObjectID);
		this.CmdOwnCheck2(gameObject, ownCheckNum, strikes, fireID);
	}

	[Command]
	public void CmdOwnCheckWall(Vector2 wallPos, int ownCheckNum, int strikes, int fireID)
	{
		GameObject gameObject = this.gc.tileInfo.IsOverlapping(wallPos, "Wall");
		this.CmdOwnCheck2(gameObject, ownCheckNum, strikes, fireID);
	}

	public void CmdOwnCheck2(GameObject affectedGameObject, int ownCheckNum, int strikes, int fireID)
	{
		Fire fire = null;
		if (fireID != -1)
		{
			for (int i = 0; i < this.gc.firesList.Count; i++)
			{
				if (this.gc.firesList[i].fireNetID == fireID)
				{
					fire = this.gc.firesList[i];
					break;
				}
			}
		}
		string text = string.Empty;
		switch (ownCheckNum)
		{
		case 0:
			text = string.Empty;
			break;
		case 1:
			text = "AgentBody";
			break;
		case 2:
			text = "Door";
			break;
		case 3:
			text = "Fire";
			break;
		case 4:
			text = "Explosion";
			break;
		case 5:
			text = "Security";
			break;
		case 6:
			text = "Agent";
			break;
		case 7:
			text = "Operating";
			break;
		}
		if (affectedGameObject != null)
		{
			this.gc.OwnCheck(this.agent, affectedGameObject, text, strikes, fire);
		}
	}

	[Command]
	public void CmdOwnCheckSlaveOwners(NetworkInstanceId slaveID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(slaveID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			base.StartCoroutine(component.agentInteractions.OwnCheckSlaveOwners(component, this.agent));
		}
	}

	[Command]
	public void CmdFollowerAlert(NetworkInstanceId otherAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			this.agent.relationships.FollowerAlert(component);
		}
	}

	[Command]
	public void CmdMindControl(NetworkInstanceId otherAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.relationships.MindControl(this.agent);
		}
	}

	[Command]
	public void CmdStopMindControl(NetworkInstanceId otherAgentID)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(otherAgentID);
		if (gameObject != null)
		{
			Agent component = gameObject.GetComponent<Agent>();
			component.relationships.StopMindControl();
		}
	}

	[ClientRpc]
	public void RpcStopMindControl(NetworkInstanceId otherAgentID)
	{
		if (!this.gc.serverPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(otherAgentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				component.relationships.StopMindControlLight();
			}
		}
	}

	[Command]
	public void CmdStopAgentsUnderMindControl()
	{
		this.agent.relationships.StopAgentsUnderMindControl();
	}

	public void SetGangMugging()
	{
		if (this.gc.multiplayerMode)
		{
			this.CallRpcSetGangMugging(this.agent.gang);
		}
	}

	[ClientRpc]
	public void RpcSetGangMugging(int myGang)
	{
		if (!this.gc.serverPlayer)
		{
			this.agent.gang = myGang;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].gangMugging = myGang;
			}
		}
	}

	public void SetGangMuggingOff()
	{
		if (this.gc.multiplayerMode)
		{
			this.CallRpcSetGangMuggingOff();
		}
	}

	[ClientRpc]
	public void RpcSetGangMuggingOff()
	{
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].gangMugging = 0;
			}
		}
	}

	public void SetCopBotAccosting()
	{
		if (this.gc.multiplayerMode)
		{
			this.CallRpcSetCopBotAccosting();
		}
	}

	[ClientRpc]
	public void RpcSetCopBotAccosting()
	{
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].copBotAccosting = this.agent.agentID;
			}
		}
	}

	public void SetCopBotAccostingOff()
	{
		if (this.gc.multiplayerMode)
		{
			this.CallRpcSetCopBotAccostingOff();
		}
	}

	[ClientRpc]
	public void RpcSetCopBotAccostingOff()
	{
		if (!this.gc.serverPlayer)
		{
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].copBotAccosting = -1;
			}
		}
	}

	public void SpawnNoise(Vector3 noisePos, float noiseVolume, NetworkInstanceId sourceObjectID, string noiseType, NetworkInstanceId searchAgentSourceID, bool dontAttract, NetworkInstanceId targetAgentID)
	{
		Debug.Log(string.Concat(new object[] { "CmdSpawnNoise ", sourceObjectID, " - ", noiseType, " - ", searchAgentSourceID, " - ", targetAgentID }));
		this.CallCmdSpawnNoise(noisePos, noiseVolume, sourceObjectID, noiseType, searchAgentSourceID, dontAttract, targetAgentID);
	}

	[Command]
	public void CmdSpawnNoise(Vector2 noisePos, float noiseVolume, NetworkInstanceId sourceObjectID, string noiseType, NetworkInstanceId searchAgentSourceID, bool dontAttract, NetworkInstanceId targetAgentID)
	{
		PlayfieldObject playfieldObject = null;
		Agent agent = null;
		Agent agent2 = null;
		if (sourceObjectID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = NetworkServer.FindLocalObject(sourceObjectID);
			if (gameObject != null)
			{
				playfieldObject = gameObject.GetComponent<PlayfieldObject>();
			}
		}
		if (searchAgentSourceID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject2 = NetworkServer.FindLocalObject(searchAgentSourceID);
			if (gameObject2 != null)
			{
				agent = gameObject2.GetComponent<Agent>();
			}
		}
		if (targetAgentID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject3 = NetworkServer.FindLocalObject(targetAgentID);
			if (gameObject3 != null)
			{
				agent2 = gameObject3.GetComponent<Agent>();
			}
		}
		this.gc.spawnerMain.SpawnNoise(noisePos, noiseVolume, playfieldObject, noiseType, agent, dontAttract, agent2);
	}

	[Command]
	public void CmdSpawnAgent(Vector2 spawnLocation, NetworkInstanceId cameFromAgentID, string agentType, string spawnType)
	{
		Agent agent = null;
		GameObject gameObject = NetworkServer.FindLocalObject(cameFromAgentID);
		if (gameObject != null)
		{
			agent = gameObject.GetComponent<Agent>();
		}
		this.gc.spawnerMain.SpawnAgent(spawnLocation, null, agentType, spawnType, agent);
	}

	[Command]
	public void CmdSpawnAssassins(int myDebt)
	{
		Debug.Log(string.Concat(new object[] { "CmdSpawnAssassins ", this, " - ", myDebt }));
		this.gc.loadLevel.SpawnAssassins(this.agent, myDebt);
	}

	public void PlayObjectAnim(ObjectReal myObject, string animType)
	{
		int num = 0;
		if (animType != null)
		{
			if (!(animType == "MachineOperate"))
			{
				if (animType == "MachineGoingToExplode")
				{
					num = 1;
				}
			}
			else
			{
				num = 0;
			}
		}
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcPlayObjectAnim(myObject.objectNetID, num);
			}
			else
			{
				this.CallCmdPlayObjectAnim(myObject.objectNetID, num);
			}
		}
	}

	private string GetAnimType(int animNum)
	{
		string text = string.Empty;
		if (animNum != 0)
		{
			if (animNum == 1)
			{
				text = "MachineGoingToExplode";
			}
		}
		else
		{
			text = "MachineOperate";
		}
		return text;
	}

	[Command]
	public void CmdPlayObjectAnim(NetworkInstanceId objectID, int animNum)
	{
		GameObject gameObject = NetworkServer.FindLocalObject(objectID);
		if (gameObject != null)
		{
			ObjectReal component = gameObject.GetComponent<ObjectReal>();
			string animType = this.GetAnimType(animNum);
			component.PlayAnim(animType, this.agent);
		}
	}

	[ClientRpc]
	public void RpcPlayObjectAnim(NetworkInstanceId objectID, int animNum)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				ObjectReal component = gameObject.GetComponent<ObjectReal>();
				string animType = this.GetAnimType(animNum);
				component.PlayAnim(animType, this.agent);
			}
		}
	}

	public void AgentFlash()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcAgentFlash();
			}
			else
			{
				this.CallCmdAgentFlash();
			}
		}
	}

	[Command]
	public void CmdAgentFlash()
	{
		this.agent.objectSprite.Flash();
		this.CallRpcAgentFlash();
	}

	[ClientRpc]
	public void RpcAgentFlash()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.agent.objectSprite.Flash();
		}
	}

	public void SpawnScreenEffect(string effectName)
	{
		if (this.gc.multiplayerMode)
		{
			byte b = 0;
			if (effectName != null)
			{
				if (!(effectName == "RadiationBlast"))
				{
					if (!(effectName == "Blindenizer"))
					{
						if (effectName == "GiantExplosion")
						{
							b = 3;
						}
					}
					else
					{
						b = 2;
					}
				}
				else
				{
					b = 1;
				}
			}
			if (this.gc.serverPlayer)
			{
				this.CallRpcScreenEffect(b);
			}
			else
			{
				this.CallCmdScreenEffect(b);
			}
		}
	}

	[Command]
	public void CmdScreenEffect(byte effectNameByte)
	{
		this.CallRpcScreenEffect(effectNameByte);
	}

	[ClientRpc]
	public void RpcScreenEffect(byte effectNameByte)
	{
		if (!this.agent.localPlayer)
		{
			if (effectNameByte != 1)
			{
				if (effectNameByte != 2)
				{
					if (effectNameByte == 3)
					{
						this.gc.levelFeelingsScript.PlayGiantBombAnimation();
					}
				}
				else
				{
					this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
				}
			}
			else
			{
				this.gc.levelFeelingsScript.HarmAtInterval();
			}
		}
	}

	public void ChangeLakeColor(Water myLake, string lakeColor)
	{
		if (this.gc.multiplayerMode)
		{
			Vector2[] array = new Vector2[myLake.waterTiles.Count];
			for (int i = 0; i < myLake.waterTiles.Count; i++)
			{
				array[i] = myLake.waterTiles[i];
			}
			if (this.gc.watersList[0].poisonedWholeLevel && lakeColor == "Clean")
			{
				lakeColor = "Green";
			}
			this.CallRpcChangeLakeColor(array, lakeColor);
		}
	}

	[ClientRpc]
	public void RpcChangeLakeColor(Vector2[] lakeArray, string lakeColor)
	{
		if (!this.gc.serverPlayer)
		{
			if (!this.gc.loadComplete)
			{
				base.StartCoroutine(this.ChangeLakeColorClientWait(lakeArray, lakeColor, false));
			}
			else
			{
				this.ChangeLakeColorClient(lakeArray, lakeColor);
			}
		}
	}

	private IEnumerator ChangeLakeColorClientWait(Vector2[] changedLakeColorArray, string lakeColor, bool setAtStart)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (!setAtStart)
		{
			yield return null;
		}
		this.ChangeLakeColorClient(changedLakeColorArray, lakeColor);
		yield break;
	}

	public void ChangeLakeColorClient(Vector2[] lakeArray, string lakeColor)
	{
		for (int i = 0; i < lakeArray.Length; i++)
		{
			int tile = this.gc.tileInfo.tilemapFloors4.GetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0);
			if (lakeColor == "Clean")
			{
				if (tile >= 776 && tile <= 799)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile - 88);
				}
				else if (tile >= 1284 && tile <= 1303)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile - 260);
				}
			}
			else if (lakeColor == "Green")
			{
				if (tile >= 688 && tile <= 711)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile + 112);
				}
				else if (tile >= 776 && tile <= 799)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile + 24);
				}
			}
			else if (tile >= 688 && tile <= 711)
			{
				this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile + 88);
			}
			else if (tile >= 1024 && tile <= 1043)
			{
				this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile + 260);
			}
			else if (tile >= 800 && tile <= 823)
			{
				this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile - 24);
			}
		}
		this.gc.tileInfo.tilemapFloors4.Build();
	}

	public void ChangeLakeColor2()
	{
		if (this.gc.multiplayerMode)
		{
			Vector2[] array = new Vector2[this.gc.tileInfo.changedLakeColorTiles.Count];
			for (int i = 0; i < this.gc.tileInfo.changedLakeColorTiles.Count; i++)
			{
				array[i] = this.gc.tileInfo.changedLakeColorTiles[i];
			}
			byte[] array2 = new byte[this.gc.tileInfo.changedLakeColor.Count];
			for (int j = 0; j < this.gc.tileInfo.changedLakeColor.Count; j++)
			{
				array2[j] = this.gc.tileInfo.changedLakeColor[j];
			}
			this.CallRpcChangeLakeColor2(array, array2);
		}
	}

	[ClientRpc]
	public void RpcChangeLakeColor2(Vector2[] lakeArray, byte[] lakeArrayByte)
	{
		if (!this.gc.serverPlayer)
		{
			if (!this.gc.loadComplete)
			{
				base.StartCoroutine(this.ChangeLakeColorClientWait2(lakeArray, lakeArrayByte, false));
			}
			else
			{
				this.ChangeLakeColorClient2(lakeArray, lakeArrayByte);
			}
		}
	}

	private IEnumerator ChangeLakeColorClientWait2(Vector2[] changedLakeColorArray, byte[] changedLakeColorByteArray, bool setAtStart)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (!setAtStart)
		{
			yield return null;
		}
		this.ChangeLakeColorClient2(changedLakeColorArray, changedLakeColorByteArray);
		yield break;
	}

	public void ChangeLakeColorClient2(Vector2[] lakeArray, byte[] changedLakeColorByteArray)
	{
		for (int i = 0; i < lakeArray.Length; i++)
		{
			int tile = this.gc.tileInfo.tilemapFloors4.GetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0);
			if (changedLakeColorByteArray[i] == 0)
			{
				if (tile >= 776 && tile <= 799)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile - 88);
				}
			}
			else if (changedLakeColorByteArray[i] == 2)
			{
				if (tile >= 688 && tile <= 711)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile + 112);
				}
				else if (tile >= 776 && tile <= 799)
				{
					this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile + 24);
				}
			}
			else if (tile >= 688 && tile <= 711)
			{
				this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile + 88);
			}
			else if (tile >= 800 && tile <= 823)
			{
				this.gc.tileInfo.tilemapFloors4.SetTile((int)lakeArray[i].x, (int)lakeArray[i].y, 0, tile - 24);
			}
		}
		this.gc.tileInfo.tilemapFloors4.Build();
	}

	[Command]
	public void CmdRetrieveLoadLevelStuff()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdRetrieveLoadLevelStuff ",
			this.agent,
			" - ",
			this.agent.playerUniqueID
		}));
		if (this.agent.verifiedAgent)
		{
			this.RetrieveLoadLevelStuff(base.connectionToClient);
		}
		else
		{
			Debug.Log("Agent Unverified: " + this.agent);
		}
	}

	public void RetrieveLoadLevelStuff(NetworkConnection conn)
	{
		int num = 0;
		if (this.gc.networkManagerExtra.waitingForClientsToExitLevel)
		{
			this.agent.multExitedLevel = true;
		}
		else if (this.gc.ending.endingState != 0)
		{
			num = 4;
		}
		else if (this.gc.playerAgent.objectMult.allDead)
		{
			num = 1;
		}
		else if (this.gc.playerAgent.objectMult.finishedLevelAll)
		{
			num = 2;
		}
		else if (this.gc.quests.floorComplete)
		{
			num = 3;
		}
		Vector2[] array = new Vector2[this.gc.tileInfo.destroyedWalls.Count];
		Vector2[] array2 = new Vector2[this.gc.tileInfo.lakeTiles.Count];
		Vector2[] array3 = new Vector2[this.gc.tileInfo.lakeLightLocations.Count];
		Vector2[] array4 = new Vector2[this.gc.tileInfo.changedLakeColorTiles.Count];
		byte[] array5 = new byte[this.gc.tileInfo.changedLakeColor.Count];
		Vector2[] array6 = new Vector2[this.gc.tileInfo.waterTiles.Count];
		Vector2[] array7 = new Vector2[this.gc.tileInfo.oilTiles.Count];
		Vector2[] array8 = new Vector2[this.gc.tileInfo.oozeTiles.Count];
		Vector2[] array9 = new Vector2[this.gc.tileInfo.doorPositions.Count];
		Vector2[] array10 = new Vector2[this.gc.tileInfo.windowPositionsNS.Count];
		Vector2[] array11 = new Vector2[this.gc.tileInfo.windowPositionsEW.Count];
		string[] array12 = new string[this.gc.tileInfo.simpleObjects.Count];
		Vector2[] array13 = new Vector2[this.gc.tileInfo.simpleObjectPositions.Count];
		Vector2[] array14 = new Vector2[this.gc.tileInfo.bushShakingPositions.Count];
		int[] array15 = new int[this.gc.tileInfo.lightsOffList.Count];
		string[] array16 = new string[this.gc.challenges.Count];
		string userSetSeed = this.gc.sessionDataBig.userSetSeed;
		bool charactersExceed = this.gc.sessionData.charactersExceed;
		for (int i = 0; i < this.gc.tileInfo.destroyedWalls.Count; i++)
		{
			array[i] = this.gc.tileInfo.destroyedWalls[i];
		}
		for (int j = 0; j < this.gc.tileInfo.lakeTiles.Count; j++)
		{
			array2[j] = this.gc.tileInfo.lakeTiles[j];
		}
		for (int k = 0; k < this.gc.tileInfo.lakeLightLocations.Count; k++)
		{
			array3[k] = this.gc.tileInfo.lakeLightLocations[k];
		}
		for (int l = 0; l < this.gc.tileInfo.changedLakeColorTiles.Count; l++)
		{
			array4[l] = this.gc.tileInfo.changedLakeColorTiles[l];
		}
		for (int m = 0; m < this.gc.tileInfo.changedLakeColor.Count; m++)
		{
			array5[m] = this.gc.tileInfo.changedLakeColor[m];
		}
		for (int n = 0; n < this.gc.tileInfo.waterTiles.Count; n++)
		{
			array6[n] = this.gc.tileInfo.waterTiles[n];
		}
		for (int num2 = 0; num2 < this.gc.tileInfo.oilTiles.Count; num2++)
		{
			array7[num2] = this.gc.tileInfo.oilTiles[num2];
		}
		for (int num3 = 0; num3 < this.gc.tileInfo.oozeTiles.Count; num3++)
		{
			array8[num3] = this.gc.tileInfo.oozeTiles[num3];
		}
		for (int num4 = 0; num4 < this.gc.tileInfo.doorPositions.Count; num4++)
		{
			array9[num4] = this.gc.tileInfo.doorPositions[num4];
		}
		for (int num5 = 0; num5 < this.gc.tileInfo.windowPositionsNS.Count; num5++)
		{
			array10[num5] = this.gc.tileInfo.windowPositionsNS[num5];
		}
		for (int num6 = 0; num6 < this.gc.tileInfo.windowPositionsEW.Count; num6++)
		{
			array11[num6] = this.gc.tileInfo.windowPositionsEW[num6];
		}
		for (int num7 = 0; num7 < this.gc.tileInfo.simpleObjects.Count; num7++)
		{
			array12[num7] = this.gc.tileInfo.simpleObjects[num7];
		}
		for (int num8 = 0; num8 < this.gc.tileInfo.simpleObjectPositions.Count; num8++)
		{
			array13[num8] = this.gc.tileInfo.simpleObjectPositions[num8];
		}
		for (int num9 = 0; num9 < this.gc.tileInfo.bushShakingPositions.Count; num9++)
		{
			array14[num9] = this.gc.tileInfo.bushShakingPositions[num9];
		}
		for (int num10 = 0; num10 < this.gc.tileInfo.lightsOffList.Count; num10++)
		{
			array15[num10] = this.gc.tileInfo.lightsOffList[num10];
		}
		for (int num11 = 0; num11 < this.gc.challenges.Count; num11++)
		{
			array16[num11] = this.gc.challenges[num11];
		}
		try
		{
			Debug.Log(string.Concat(new object[]
			{
				"TargetRetrieveLoadLevelStuff: ",
				conn,
				" - ",
				this.gc.networkManagerExtra.networkConnectionList[this.agent.playerColor - 1],
				" - ",
				this.agent
			}));
		}
		catch
		{
			Debug.Log(string.Concat(new object[] { "TargetRetrieveLoadLevelStuff: ", conn, " -  - ", this.agent }));
		}
		this.CallTargetRetrieveLoadLevelStuff3(conn, num, array, array2, array3, array4, array5);
		for (int num12 = 0; num12 < this.gc.agentList.Count; num12++)
		{
			if (this.gc.agentList[num12].slaveOwners.Count > 0)
			{
				Agent agent = this.gc.agentList[num12];
				NetworkInstanceId[] array17 = new NetworkInstanceId[agent.slaveOwners.Count];
				for (int num13 = 0; num13 < agent.slaveOwners.Count; num13++)
				{
					array17[num13] = agent.slaveOwners[num13].objectNetID;
				}
				this.CallTargetRetrieveAllSlaveOwners(base.connectionToClient, agent.objectNetID, array17);
			}
		}
		if (this.gc.quests.unchangingQuestList.Count == 0)
		{
			this.CallTargetGotAllQuests(base.connectionToClient);
		}
		for (int num14 = 0; num14 < this.gc.quests.unchangingQuestList.Count; num14++)
		{
			Quest quest = this.gc.quests.unchangingQuestList[num14];
			string text = string.Empty;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string empty = string.Empty;
			string empty2 = string.Empty;
			string empty3 = string.Empty;
			int num15 = 0;
			int num16 = 0;
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId2 = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId3 = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId4 = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId5 = NetworkInstanceId.Invalid;
			if (quest.startingItem1 != null)
			{
				text = quest.startingItem1.invItemName;
				num15 = quest.startingItem1.invItemCount;
			}
			if (quest.reward1 != null)
			{
				text2 = quest.reward1.invItemName;
				num16 = quest.reward1.invItemCount;
			}
			if (quest.targetItem != null)
			{
				text3 = quest.targetItem.invItemName;
			}
			if (quest.questGiver != null)
			{
				networkInstanceId = quest.questGiver.objectNetID;
			}
			if (quest.questEnder != null)
			{
				networkInstanceId2 = quest.questEnder.objectNetID;
			}
			if (quest.questTarget1 != null)
			{
				networkInstanceId3 = quest.questTarget1.objectNetID;
			}
			if (quest.questTarget2 != null)
			{
				networkInstanceId4 = quest.questTarget2.objectNetID;
			}
			if (quest.questTarget3 != null)
			{
				networkInstanceId5 = quest.questTarget3.objectNetID;
			}
			this.CallTargetRetrieveQuests(base.connectionToClient, this.gc.quests.unchangingQuestList.Count, quest.questType, networkInstanceId, networkInstanceId2, networkInstanceId3, networkInstanceId4, networkInstanceId5, quest.questTargetName1, quest.questTargetName2, quest.questTargetName3, text, text2, text3, quest.questSlotNum, num15, num16, quest.chunkTarget, quest.chosenChunkID, quest.triggerPoint, quest.extraVar);
		}
		if (this.gc.challenges.Contains("NewCharacterEveryLevel"))
		{
			this.CallTargetSetNewCharacterEveryLevel(base.connectionToClient, this.gc.playerAgent.objectMult.setNewChar1, this.gc.playerAgent.objectMult.setNewChar2, this.gc.playerAgent.objectMult.setNewChar3, this.gc.playerAgent.objectMult.setNewChar4);
		}
	}

	[TargetRpc]
	public void TargetRetrieveLoadLevelStuff(NetworkConnection targetConnection, int gameState, Vector2[] destroyedWallArray, Vector2[] lakeArray, Vector2[] lakeLightArray, Vector2[] changedLakeColorArray, byte[] changedLakeColorByteArray, Vector2[] waterArray, Vector2[] oilArray, Vector2[] oozeArray, Vector2[] doorPositionsArray, Vector2[] windowPositionsNSArray, Vector2[] windowPositionsEWArray, string[] simpleObjectArray, Vector2[] simpleObjectPositionArray, Vector2[] bushShakingArray, int[] lightsOffArray, string[] challengesArray, string userSetSeed, bool charactersExceed, float stockPrice, bool hasLakes)
	{
		Debug.Log("TARGETRETRIEVELOADLEVELSTUFF " + this.gc.serverPlayer);
		if (this.gc.serverPlayer)
		{
			return;
		}
		base.StartCoroutine(this.RetrieveLoadLevelStuff2(targetConnection, gameState, destroyedWallArray, lakeArray, lakeLightArray, changedLakeColorArray, changedLakeColorByteArray, waterArray, oilArray, oozeArray, doorPositionsArray, windowPositionsNSArray, windowPositionsEWArray, simpleObjectArray, simpleObjectPositionArray, bushShakingArray, lightsOffArray, challengesArray, userSetSeed, charactersExceed, stockPrice, hasLakes));
	}

	[Command]
	public void CmdRetrieveLoadLevelStuff3()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdRetrieveLoadLevelStuff3 ",
			this.agent,
			" - ",
			this.agent.playerUniqueID
		}));
		int num = 0;
		if (this.gc.networkManagerExtra.waitingForClientsToExitLevel)
		{
			this.agent.multExitedLevel = true;
		}
		else if (this.gc.ending.endingState != 0)
		{
			num = 4;
		}
		else if (this.gc.playerAgent.objectMult.allDead)
		{
			num = 1;
		}
		else if (this.gc.playerAgent.objectMult.finishedLevelAll)
		{
			num = 2;
		}
		else if (this.gc.quests.floorComplete)
		{
			num = 3;
		}
		Vector2[] array = new Vector2[this.gc.tileInfo.destroyedWalls.Count];
		Vector2[] array2 = new Vector2[this.gc.tileInfo.lakeTiles.Count];
		Vector2[] array3 = new Vector2[this.gc.tileInfo.lakeLightLocations.Count];
		Vector2[] array4 = new Vector2[this.gc.tileInfo.changedLakeColorTiles.Count];
		byte[] array5 = new byte[this.gc.tileInfo.changedLakeColor.Count];
		for (int i = 0; i < this.gc.tileInfo.destroyedWalls.Count; i++)
		{
			array[i] = this.gc.tileInfo.destroyedWalls[i];
		}
		for (int j = 0; j < this.gc.tileInfo.lakeTiles.Count; j++)
		{
			array2[j] = this.gc.tileInfo.lakeTiles[j];
		}
		for (int k = 0; k < this.gc.tileInfo.lakeLightLocations.Count; k++)
		{
			array3[k] = this.gc.tileInfo.lakeLightLocations[k];
		}
		for (int l = 0; l < this.gc.tileInfo.changedLakeColorTiles.Count; l++)
		{
			array4[l] = this.gc.tileInfo.changedLakeColorTiles[l];
		}
		for (int m = 0; m < this.gc.tileInfo.changedLakeColor.Count; m++)
		{
			array5[m] = this.gc.tileInfo.changedLakeColor[m];
		}
		this.CallTargetRetrieveLoadLevelStuff3(base.connectionToClient, num, array, array2, array3, array4, array5);
	}

	[TargetRpc]
	public void TargetRetrieveLoadLevelStuff3(NetworkConnection targetConnection, int gameState, Vector2[] destroyedWallArray, Vector2[] lakeArray, Vector2[] lakeLightArray, Vector2[] changedLakeColorArray, byte[] changedLakeColorByteArray)
	{
		Debug.Log("TARGETRETRIEVELOADLEVELSTUFF3 " + this.gc.serverPlayer);
		if (this.gc.serverPlayer)
		{
			return;
		}
		base.StartCoroutine(this.RetrieveLoadLevelStuff3(targetConnection, gameState, destroyedWallArray, lakeArray, lakeLightArray, changedLakeColorArray, changedLakeColorByteArray));
	}

	[Command]
	public void CmdRetrieveLoadLevelStuff4()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdRetrieveLoadLevelStuff4 ",
			this.agent,
			" - ",
			this.agent.playerUniqueID
		}));
		Vector2[] array = new Vector2[this.gc.tileInfo.waterTiles.Count];
		Vector2[] array2 = new Vector2[this.gc.tileInfo.oilTiles.Count];
		Vector2[] array3 = new Vector2[this.gc.tileInfo.oozeTiles.Count];
		Vector2[] array4 = new Vector2[this.gc.tileInfo.doorPositions.Count];
		Vector2[] array5 = new Vector2[this.gc.tileInfo.windowPositionsNS.Count];
		Vector2[] array6 = new Vector2[this.gc.tileInfo.windowPositionsEW.Count];
		for (int i = 0; i < this.gc.tileInfo.waterTiles.Count; i++)
		{
			array[i] = this.gc.tileInfo.waterTiles[i];
		}
		for (int j = 0; j < this.gc.tileInfo.oilTiles.Count; j++)
		{
			array2[j] = this.gc.tileInfo.oilTiles[j];
		}
		for (int k = 0; k < this.gc.tileInfo.oozeTiles.Count; k++)
		{
			array3[k] = this.gc.tileInfo.oozeTiles[k];
		}
		for (int l = 0; l < this.gc.tileInfo.doorPositions.Count; l++)
		{
			array4[l] = this.gc.tileInfo.doorPositions[l];
		}
		for (int m = 0; m < this.gc.tileInfo.windowPositionsNS.Count; m++)
		{
			array5[m] = this.gc.tileInfo.windowPositionsNS[m];
		}
		for (int n = 0; n < this.gc.tileInfo.windowPositionsEW.Count; n++)
		{
			array6[n] = this.gc.tileInfo.windowPositionsEW[n];
		}
		this.CallTargetRetrieveLoadLevelStuff4(base.connectionToClient, array, array2, array3, array4, array5, array6);
	}

	[TargetRpc]
	public void TargetRetrieveLoadLevelStuff4(NetworkConnection targetConnection, Vector2[] waterArray, Vector2[] oilArray, Vector2[] oozeArray, Vector2[] doorPositionsArray, Vector2[] windowPositionsNSArray, Vector2[] windowPositionsEWArray)
	{
		Debug.Log("TARGETRETRIEVELOADLEVELSTUFF4 " + this.gc.serverPlayer);
		if (this.gc.serverPlayer)
		{
			return;
		}
		base.StartCoroutine(this.RetrieveLoadLevelStuff4(waterArray, oilArray, oozeArray, doorPositionsArray, windowPositionsNSArray, windowPositionsEWArray));
	}

	[Command]
	public void CmdRetrieveLoadLevelStuff5()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdRetrieveLoadLevelStuff5 ",
			this.agent,
			" - ",
			this.agent.playerUniqueID
		}));
		string[] array = new string[this.gc.tileInfo.simpleObjects.Count];
		Vector2[] array2 = new Vector2[this.gc.tileInfo.simpleObjectPositions.Count];
		Vector2[] array3 = new Vector2[this.gc.tileInfo.bushShakingPositions.Count];
		int[] array4 = new int[this.gc.tileInfo.lightsOffList.Count];
		string[] array5 = new string[this.gc.challenges.Count];
		string userSetSeed = this.gc.sessionDataBig.userSetSeed;
		bool charactersExceed = this.gc.sessionData.charactersExceed;
		for (int i = 0; i < this.gc.tileInfo.simpleObjects.Count; i++)
		{
			array[i] = this.gc.tileInfo.simpleObjects[i];
		}
		for (int j = 0; j < this.gc.tileInfo.simpleObjectPositions.Count; j++)
		{
			array2[j] = this.gc.tileInfo.simpleObjectPositions[j];
		}
		for (int k = 0; k < this.gc.tileInfo.bushShakingPositions.Count; k++)
		{
			array3[k] = this.gc.tileInfo.bushShakingPositions[k];
		}
		for (int l = 0; l < this.gc.tileInfo.lightsOffList.Count; l++)
		{
			array4[l] = this.gc.tileInfo.lightsOffList[l];
		}
		for (int m = 0; m < this.gc.challenges.Count; m++)
		{
			array5[m] = this.gc.challenges[m];
		}
		this.CallTargetRetrieveLoadLevelStuff5(base.connectionToClient, array, array2, array3, array4, array5, userSetSeed, charactersExceed, this.gc.sessionData.stockPrice, this.gc.loadLevel.hasLakes);
	}

	[TargetRpc]
	public void TargetRetrieveLoadLevelStuff5(NetworkConnection targetConnection, string[] simpleObjectArray, Vector2[] simpleObjectPositionArray, Vector2[] bushShakingArray, int[] lightsOffArray, string[] challengesArray, string userSetSeed, bool charactersExceed, float stockPrice, bool hasLakes)
	{
		Debug.Log("TARGETRETRIEVELOADLEVELSTUFF " + this.gc.serverPlayer);
		if (this.gc.serverPlayer)
		{
			return;
		}
		base.StartCoroutine(this.RetrieveLoadLevelStuff5(simpleObjectArray, simpleObjectPositionArray, bushShakingArray, lightsOffArray, challengesArray, userSetSeed, charactersExceed, stockPrice, hasLakes));
	}

	private IEnumerator RetrieveLoadLevelStuff2(NetworkConnection targetConnection, int gameState, Vector2[] destroyedWallArray, Vector2[] lakeArray, Vector2[] lakeLightArray, Vector2[] changedLakeColorArray, byte[] changedLakeColorByteArray, Vector2[] waterArray, Vector2[] oilArray, Vector2[] oozeArray, Vector2[] doorPositionsArray, Vector2[] windowPositionsNSArray, Vector2[] windowPositionsEWArray, string[] simpleObjectArray, Vector2[] simpleObjectPositionArray, Vector2[] bushShakingArray, int[] lightsOffArray, string[] challengesArray, string userSetSeed, bool charactersExceed, float stockPrice, bool hasLakes)
	{
		Debug.Log(string.Concat(new object[]
		{
			"RetrieveLoadLevelStuff2 - ",
			gameState,
			" - ",
			this.gc.loadLevel.readyForSetupMore2,
			" - ",
			this
		}));
		if (!this.retrievedLoadLevelStuff)
		{
			this.retrievedLoadLevelStuff = true;
			while (!this.gc.loadLevel.readyForSetupMore2)
			{
				yield return null;
			}
			Debug.Log(string.Concat(new object[] { "RetrieveLoadLevelStuff2 (2) - ", gameState, " - ", destroyedWallArray.Length }));
			this.gotGameState = true;
			base.StartCoroutine(this.RetrieveGameState2(gameState));
			for (int i = 0; i < destroyedWallArray.Length; i++)
			{
				this.gc.tileInfo.DestroyWallTileAtPosition(destroyedWallArray[i].x, destroyedWallArray[i].y, Vector3.zero, false, null, false, false, true, null);
			}
			for (int j = 0; j < lakeArray.Length; j++)
			{
				string text = "Water";
				if (this.gc.loadLevel.WaterToIce())
				{
					text = "Ice";
				}
				this.gc.tileInfo.CreateLakeTile(new Vector2(lakeArray[j].x * 0.64f, lakeArray[j].y * 0.64f), text);
			}
			for (int k = 0; k < lakeLightArray.Length; k++)
			{
				LightReal lightReal = this.gc.spawnerMain.SpawnLightReal(new Vector3(lakeLightArray[k].x, lakeLightArray[k].y, 0f), null, 2);
				lightReal.name = "LakeLight";
				lightReal.tr.localScale = new Vector3(8f, 8f, 1f);
				lightReal.GetComponent<LightSprite>().Color = new Color32(0, 213, byte.MaxValue, 85);
				lightReal.GetComponent<LightSprite>().Sprite = lightReal.pointLightSpecial;
				this.gc.tileInfo.lakeLightLocations.Add(lakeLightArray[k]);
			}
			base.StartCoroutine(this.ChangeLakeColorClientWait2(changedLakeColorArray, changedLakeColorByteArray, true));
			for (int l = 0; l < waterArray.Length; l++)
			{
				this.gc.tileInfo.SpillLiquid(new Vector2(waterArray[l].x * 0.64f, waterArray[l].y * 0.64f), "Water", false);
			}
			for (int m = 0; m < oilArray.Length; m++)
			{
				this.gc.tileInfo.SpillLiquid(new Vector2(oilArray[m].x * 0.64f, oilArray[m].y * 0.64f), "Oil", false);
			}
			for (int n = 0; n < oozeArray.Length; n++)
			{
				this.gc.tileInfo.SpillOoze(new Vector2(oozeArray[n].x * 0.64f, oozeArray[n].y * 0.64f));
			}
			for (int num = 0; num < doorPositionsArray.Length; num++)
			{
				this.gc.loadLevel.ClearDoorWindowWalls("Door", doorPositionsArray[num].x, doorPositionsArray[num].y);
			}
			for (int num2 = 0; num2 < windowPositionsNSArray.Length; num2++)
			{
				this.gc.loadLevel.ClearDoorWindowWalls("WindowNS", windowPositionsNSArray[num2].x, windowPositionsNSArray[num2].y);
			}
			for (int num3 = 0; num3 < windowPositionsEWArray.Length; num3++)
			{
				this.gc.loadLevel.ClearDoorWindowWalls("WindowEW", windowPositionsEWArray[num3].x, windowPositionsEWArray[num3].y);
			}
			for (int num4 = 0; num4 < simpleObjectArray.Length; num4++)
			{
				this.gc.tileInfo.simpleObjects.Add(simpleObjectArray[num4]);
			}
			for (int num5 = 0; num5 < simpleObjectPositionArray.Length; num5++)
			{
				this.gc.tileInfo.simpleObjectPositions.Add(simpleObjectPositionArray[num5]);
			}
			for (int num6 = 0; num6 < bushShakingArray.Length; num6++)
			{
				this.gc.tileInfo.bushShakingPositions.Add(bushShakingArray[num6]);
			}
			for (int num7 = 0; num7 < lightsOffArray.Length; num7++)
			{
				this.gc.tileInfo.TurnOffLights(lightsOffArray[num7], true);
			}
			this.gc.sessionDataBig.challenges.Clear();
			this.gc.sessionDataBig.originalChallenges.Clear();
			for (int num8 = 0; num8 < challengesArray.Length; num8++)
			{
				if (!this.gc.sessionDataBig.challenges.Contains(challengesArray[num8]))
				{
					this.gc.challenges.Add(challengesArray[num8]);
					this.gc.originalChallenges.Add(challengesArray[num8]);
					this.gc.sessionDataBig.challenges = this.gc.challenges;
					this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
				}
			}
			this.gc.SetDailyRunText();
			this.gc.sessionDataBig.userSetSeed = userSetSeed;
			this.gc.sessionData.charactersExceed = charactersExceed;
			this.gc.sessionData.stockPrice = stockPrice;
			this.gc.loadLevel.hasLakes = hasLakes;
			this.gc.SetDailyRunText();
			base.StartCoroutine(this.WaitToSetupMore2());
		}
		yield break;
	}

	private IEnumerator RetrieveLoadLevelStuff3(NetworkConnection targetConnection, int gameState, Vector2[] destroyedWallArray, Vector2[] lakeArray, Vector2[] lakeLightArray, Vector2[] changedLakeColorArray, byte[] changedLakeColorByteArray)
	{
		if (!this.gotLoadLevelStuff3)
		{
			this.gotLoadLevelStuff3 = true;
			Debug.Log(string.Concat(new object[]
			{
				"RetrieveLoadLevelStuff3 - ",
				gameState,
				" - ",
				this.gc.loadLevel.readyForSetupMore2,
				" - ",
				this
			}));
			while (!this.gc.loadLevel.readyForSetupMore2)
			{
				yield return null;
			}
			Debug.Log(string.Concat(new object[] { "RetrieveLoadLevelStuff3 (2) - ", gameState, " - ", destroyedWallArray.Length }));
			this.gotGameState = true;
			base.StartCoroutine(this.RetrieveGameState2(gameState));
			for (int i = 0; i < destroyedWallArray.Length; i++)
			{
				this.gc.tileInfo.DestroyWallTileAtPosition(destroyedWallArray[i].x, destroyedWallArray[i].y, Vector3.zero, false, null, false, false, true, null);
			}
			for (int j = 0; j < lakeArray.Length; j++)
			{
				string text = "Water";
				if (this.gc.loadLevel.WaterToIce())
				{
					text = "Ice";
				}
				this.gc.tileInfo.CreateLakeTile(new Vector2(lakeArray[j].x * 0.64f, lakeArray[j].y * 0.64f), text);
			}
			for (int k = 0; k < lakeLightArray.Length; k++)
			{
				LightReal lightReal = this.gc.spawnerMain.SpawnLightReal(new Vector3(lakeLightArray[k].x, lakeLightArray[k].y, 0f), null, 2);
				lightReal.name = "LakeLight";
				lightReal.tr.localScale = new Vector3(8f, 8f, 1f);
				lightReal.GetComponent<LightSprite>().Color = new Color32(0, 213, byte.MaxValue, 85);
				lightReal.GetComponent<LightSprite>().Sprite = lightReal.pointLightSpecial;
				this.gc.tileInfo.lakeLightLocations.Add(lakeLightArray[k]);
			}
			base.StartCoroutine(this.ChangeLakeColorClientWait2(changedLakeColorArray, changedLakeColorByteArray, true));
			this.setupRetrieveLoadLevelStuff3 = true;
			this.CallCmdRetrieveLoadLevelStuff4();
			this.gc.multFailSafes.StartCoroutine(this.gc.multFailSafes.RetryLoadLevelStuff4(this.agent));
		}
		yield break;
	}

	private IEnumerator RetrieveLoadLevelStuff4(Vector2[] waterArray, Vector2[] oilArray, Vector2[] oozeArray, Vector2[] doorPositionsArray, Vector2[] windowPositionsNSArray, Vector2[] windowPositionsEWArray)
	{
		if (!this.gotLoadLevelStuff4)
		{
			Debug.Log(string.Concat(new object[]
			{
				"RetrieveLoadLevelStuff4 - ",
				this.gc.loadLevel.readyForSetupMore2,
				" - ",
				this
			}));
			this.gotLoadLevelStuff4 = true;
			while (!this.gc.loadLevel.readyForSetupMore2)
			{
				yield return null;
			}
			Debug.Log("RetrieveLoadLevelStuff4 (2)");
			for (int i = 0; i < waterArray.Length; i++)
			{
				this.gc.tileInfo.SpillLiquid(new Vector2(waterArray[i].x * 0.64f, waterArray[i].y * 0.64f), "Water", false);
			}
			for (int j = 0; j < oilArray.Length; j++)
			{
				this.gc.tileInfo.SpillLiquid(new Vector2(oilArray[j].x * 0.64f, oilArray[j].y * 0.64f), "Oil", false);
			}
			for (int k = 0; k < oozeArray.Length; k++)
			{
				this.gc.tileInfo.SpillOoze(new Vector2(oozeArray[k].x * 0.64f, oozeArray[k].y * 0.64f));
			}
			for (int l = 0; l < doorPositionsArray.Length; l++)
			{
				this.gc.loadLevel.ClearDoorWindowWalls("Door", doorPositionsArray[l].x, doorPositionsArray[l].y);
			}
			for (int m = 0; m < windowPositionsNSArray.Length; m++)
			{
				this.gc.loadLevel.ClearDoorWindowWalls("WindowNS", windowPositionsNSArray[m].x, windowPositionsNSArray[m].y);
			}
			for (int n = 0; n < windowPositionsEWArray.Length; n++)
			{
				this.gc.loadLevel.ClearDoorWindowWalls("WindowEW", windowPositionsEWArray[n].x, windowPositionsEWArray[n].y);
			}
			this.setupRetrieveLoadLevelStuff4 = true;
			this.CallCmdRetrieveLoadLevelStuff5();
			this.gc.multFailSafes.StartCoroutine(this.gc.multFailSafes.RetryLoadLevelStuff5(this.agent));
		}
		yield break;
	}

	private IEnumerator RetrieveLoadLevelStuff5(string[] simpleObjectArray, Vector2[] simpleObjectPositionArray, Vector2[] bushShakingArray, int[] lightsOffArray, string[] challengesArray, string userSetSeed, bool charactersExceed, float stockPrice, bool hasLakes)
	{
		if (!this.gotLoadLevelStuff5)
		{
			Debug.Log(string.Concat(new object[]
			{
				"RetrieveLoadLevelStuff5 - ",
				this.gc.loadLevel.readyForSetupMore2,
				" - ",
				this
			}));
			this.gotLoadLevelStuff5 = true;
			while (!this.gc.loadLevel.readyForSetupMore2)
			{
				yield return null;
			}
			Debug.Log("RetrieveLoadLevelStuff5 (2) - ");
			if (!this.gc.clientControlling)
			{
				for (int i = 0; i < simpleObjectArray.Length; i++)
				{
					this.gc.tileInfo.simpleObjects.Add(simpleObjectArray[i]);
				}
				for (int j = 0; j < simpleObjectPositionArray.Length; j++)
				{
					this.gc.tileInfo.simpleObjectPositions.Add(simpleObjectPositionArray[j]);
				}
			}
			for (int k = 0; k < bushShakingArray.Length; k++)
			{
				this.gc.tileInfo.bushShakingPositions.Add(bushShakingArray[k]);
			}
			for (int l = 0; l < lightsOffArray.Length; l++)
			{
				this.gc.tileInfo.TurnOffLights(lightsOffArray[l], true);
			}
			this.gc.sessionDataBig.challenges.Clear();
			this.gc.sessionDataBig.originalChallenges.Clear();
			for (int m = 0; m < challengesArray.Length; m++)
			{
				if (!this.gc.sessionDataBig.challenges.Contains(challengesArray[m]))
				{
					this.gc.challenges.Add(challengesArray[m]);
					this.gc.originalChallenges.Add(challengesArray[m]);
					this.gc.sessionDataBig.challenges = this.gc.challenges;
					this.gc.sessionDataBig.originalChallenges = this.gc.originalChallenges;
				}
			}
			this.gc.SetDailyRunText();
			this.gc.sessionDataBig.userSetSeed = userSetSeed;
			this.gc.sessionData.charactersExceed = charactersExceed;
			this.gc.sessionData.stockPrice = stockPrice;
			this.gc.loadLevel.hasLakes = hasLakes;
			this.gc.SetDailyRunText();
			while (!this.setupRetrieveLoadLevelStuff3 || !this.setupRetrieveLoadLevelStuff4)
			{
				yield return null;
			}
			this.setupRetrieveLoadLevelStuff3 = false;
			this.setupRetrieveLoadLevelStuff4 = false;
			Debug.Log("Ready to WaitToSetupMore2");
			base.StartCoroutine(this.WaitToSetupMore2());
		}
		yield break;
	}

	public IEnumerator RetrieveGameState2(int gameState)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		Debug.Log("GameState: " + gameState);
		if (this.gc.playerAgent.objectMult.waitingForClientCharacterSelection)
		{
			gameState = 2;
		}
		if (gameState == 1)
		{
			yield return new WaitForSeconds(1f);
			this.agent.SuicideMult();
			this.agent.stopTime = true;
			this.agent.fakeDead = false;
			base.StartCoroutine(this.gc.mainGUI.questNotification.Dead());
			this.allDead = true;
		}
		else if (gameState == 2)
		{
			yield return new WaitForSeconds(1f);
			this.agent.tr.position = new Vector3(this.gc.exitPoint.tr.position.x, this.gc.exitPoint.tr.position.y, this.agent.tr.position.z);
			this.gc.quests.floorComplete = true;
			this.agent.finishedLevel = true;
			this.agent.finishedLevelImmediate = true;
			this.agent.finishedLevelImmediateMult = true;
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
			this.gc.audioHandler.Play(this.agent, "Spawn");
			this.agent.GetComponent<CircleCollider2D>().enabled = false;
			this.agent.statusEffects.Disappear();
			this.CallCmdDisappearNoDead();
			this.agent.stopTime = true;
			this.agent.fakeDead = true;
			this.gc.playerAgent.mainGUI.statsScreenScript.dontGiveBonuses = true;
			base.StartCoroutine(this.gc.playerAgent.mainGUI.ShowStatsScreenDelayed());
			this.finishedLevelAll = true;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				this.gc.playerAgentList[i].fakeDead = true;
				this.gc.playerAgentList[i].finishedLevel = true;
				this.gc.playerAgentList[i].finishedLevelImmediate = true;
			}
		}
		else if (gameState == 3)
		{
			this.gc.quests.floorComplete = true;
		}
		else if (gameState == 4)
		{
			yield return new WaitForSeconds(1f);
			this.gc.quests.floorComplete = true;
			this.agent.finishedLevel = true;
			this.agent.finishedLevelImmediate = true;
			this.agent.finishedLevelImmediateMult = true;
			this.agent.stopTime = true;
			this.finishedLevelAll = true;
			this.gc.ending.enabled = true;
			float closestDist = 9999f;
			Agent closestAgent = null;
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				if (this.gc.objectRealList[j].objectName == "Podium")
				{
					for (int k = 0; k < this.gc.playerAgentList.Count; k++)
					{
						float num = Vector2.Distance(this.gc.agentList[k].tr.position, this.gc.objectRealList[j].tr.position);
						if (num < closestDist)
						{
							closestDist = num;
							closestAgent = this.gc.playerAgentList[k];
						}
					}
					break;
				}
			}
			if (closestAgent != null)
			{
				this.gc.ending.StartCinematics(closestAgent);
			}
		}
		yield break;
	}

	[TargetRpc]
	public void TargetGotAllQuests(NetworkConnection targetConnection)
	{
		if (this.gc.serverPlayer)
		{
			return;
		}
		this.gotAllQuests = true;
	}

	[TargetRpc]
	public void TargetRetrieveQuests(NetworkConnection targetConnection, int totalNumQuests, string questType, NetworkInstanceId questGiverID, NetworkInstanceId questEnderID, NetworkInstanceId questTarget1ID, NetworkInstanceId questTarget2ID, NetworkInstanceId questTarget3ID, string questTargetName1, string questTargetName2, string questTargetName3, string startingItemName, string rewardItemName, string targetItemName, int questSlotNum, int startingItemCount, int rewardItemCount, int chunkTarget, int chosenChunkID, int triggerPoint, int extraVar)
	{
		if (this.gc.serverPlayer)
		{
			return;
		}
		if (this.totalQuests == 0)
		{
			this.retrievedQuestGiver = new bool[4];
			this.retrievedQuestEnder = new bool[4];
			this.retrievedQuestTarget1 = new bool[4];
			this.retrievedQuestTarget2 = new bool[4];
			this.retrievedQuestTarget3 = new bool[4];
		}
		this.totalQuests = totalNumQuests;
		Quest quest = new Quest();
		quest.questNum = this.questsRetrievedStarting;
		this.questsRetrievedStarting++;
		this.gc.quests.mainQuestList.Add(quest);
		this.gc.quests.unchangingQuestList.Add(quest);
		quest.questType = questType;
		quest.questTargetName1 = questTargetName1;
		quest.questTargetName2 = questTargetName2;
		quest.questTargetName3 = questTargetName3;
		quest.chunkTarget = chunkTarget;
		quest.chosenChunkID = chosenChunkID;
		base.StartCoroutine(this.GotAllQuestsWait(targetConnection, totalNumQuests, questType, questGiverID, questEnderID, questTarget1ID, questTarget2ID, questTarget3ID, questTargetName1, questTargetName2, questTargetName3, startingItemName, rewardItemName, targetItemName, questSlotNum, startingItemCount, rewardItemCount, chunkTarget, chosenChunkID, triggerPoint, extraVar, quest));
	}

	private IEnumerator GotAllQuestsWait(NetworkConnection targetConnection, int totalNumQuests, string questType, NetworkInstanceId questGiverID, NetworkInstanceId questEnderID, NetworkInstanceId questTarget1ID, NetworkInstanceId questTarget2ID, NetworkInstanceId questTarget3ID, string questTargetName1, string questTargetName2, string questTargetName3, string startingItemName, string rewardItemName, string targetItemName, int questSlotNum, int startingItemCount, int rewardItemCount, int chunkTarget, int chosenChunkID, int triggerPoint, int extraVar, Quest newQuest)
	{
		while (!this.gc.loadLevel.allChunksFilled)
		{
			yield return null;
		}
		for (int i = 0; i < this.gc.loadLevel.levelChunks.Count; i++)
		{
			if (this.gc.loadLevel.levelChunks[i].chunkID == chosenChunkID)
			{
				newQuest.chosenChunk = this.gc.loadLevel.levelChunks[i];
			}
		}
		if (questGiverID == NetworkInstanceId.Invalid)
		{
			this.retrievedQuestGiver[newQuest.questNum] = true;
		}
		if (questEnderID == NetworkInstanceId.Invalid)
		{
			this.retrievedQuestEnder[newQuest.questNum] = true;
		}
		if (questTarget1ID == NetworkInstanceId.Invalid)
		{
			this.retrievedQuestTarget1[newQuest.questNum] = true;
		}
		if (questTarget2ID == NetworkInstanceId.Invalid)
		{
			this.retrievedQuestTarget2[newQuest.questNum] = true;
		}
		if (questTarget3ID == NetworkInstanceId.Invalid)
		{
			this.retrievedQuestTarget3[newQuest.questNum] = true;
		}
		if (questGiverID != NetworkInstanceId.Invalid)
		{
			base.StartCoroutine(this.RetrieveQuestsWaitForObject(questGiverID, "QuestGiver", newQuest));
		}
		if (questEnderID != NetworkInstanceId.Invalid)
		{
			base.StartCoroutine(this.RetrieveQuestsWaitForObject(questEnderID, "QuestEnder", newQuest));
		}
		if (questTarget1ID != NetworkInstanceId.Invalid)
		{
			base.StartCoroutine(this.RetrieveQuestsWaitForObject(questTarget1ID, "QuestTarget1", newQuest));
		}
		if (questTarget2ID != NetworkInstanceId.Invalid)
		{
			base.StartCoroutine(this.RetrieveQuestsWaitForObject(questTarget2ID, "QuestTarget2", newQuest));
		}
		if (questTarget3ID != NetworkInstanceId.Invalid)
		{
			base.StartCoroutine(this.RetrieveQuestsWaitForObject(questTarget3ID, "QuestTarget3", newQuest));
		}
		if (questType == "FindBombs")
		{
			newQuest.discovered = true;
		}
		if (startingItemName != string.Empty && startingItemName != null)
		{
			InvItem invItem = new InvItem();
			invItem.invItemName = startingItemName;
			invItem.SetupDetails(false);
			invItem.invItemCount = startingItemCount;
			newQuest.startingItem1 = invItem;
			newQuest.startingItem1Sprite = this.gr.itemDic[startingItemName];
		}
		if (rewardItemName != string.Empty && rewardItemName != null)
		{
			InvItem invItem2 = new InvItem();
			invItem2.invItemName = rewardItemName;
			invItem2.SetupDetails(false);
			invItem2.invItemCount = rewardItemCount;
			newQuest.reward1 = invItem2;
			newQuest.reward1Sprite = this.gr.itemDic[rewardItemName];
		}
		if (targetItemName != string.Empty && targetItemName != null)
		{
			InvItem invItem3 = new InvItem();
			invItem3.invItemName = targetItemName;
			invItem3.SetupDetails(false);
			newQuest.targetItem = invItem3;
			newQuest.targetItemSprite = this.gr.itemDic[targetItemName];
		}
		if (questSlotNum != 3 || newQuest.questStatus != "NotAccepted")
		{
			this.agent.mainGUI.questSheetScript.questSlot[questSlotNum].myQuest = newQuest;
		}
		if (questSlotNum != 3 && newQuest.questStatus == "NotAccepted")
		{
			newQuest.questStatus = "Accepted";
		}
		newQuest.questSlot = this.agent.mainGUI.questSheetScript.questSlot[questSlotNum];
		newQuest.triggerPoint = triggerPoint;
		newQuest.extraVar = extraVar;
		yield break;
	}

	private IEnumerator RetrieveQuestsWaitForObject(NetworkInstanceId objectID, string purpose, Quest newQuest)
	{
		GameObject myGo = null;
		do
		{
			myGo = ClientScene.FindLocalObject(objectID);
			yield return new WaitForSeconds(0.1f);
		}
		while (myGo == null);
		if (purpose != null)
		{
			if (!(purpose == "QuestGiver"))
			{
				if (!(purpose == "QuestEnder"))
				{
					if (!(purpose == "QuestTarget1"))
					{
						if (!(purpose == "QuestTarget2"))
						{
							if (purpose == "QuestTarget3")
							{
								newQuest.questTarget3 = myGo.GetComponent<PlayfieldObject>();
								this.retrievedQuestTarget3[newQuest.questNum] = true;
							}
						}
						else
						{
							newQuest.questTarget2 = myGo.GetComponent<PlayfieldObject>();
							this.retrievedQuestTarget2[newQuest.questNum] = true;
						}
					}
					else
					{
						newQuest.questTarget1 = myGo.GetComponent<PlayfieldObject>();
						this.retrievedQuestTarget1[newQuest.questNum] = true;
					}
				}
				else
				{
					newQuest.questEnder = myGo.GetComponent<Agent>();
					if (newQuest.questEnder != null)
					{
						newQuest.hasQuestEnder = true;
					}
					this.retrievedQuestEnder[newQuest.questNum] = true;
					myGo.GetComponent<Agent>().questEnderQuest = newQuest;
				}
			}
			else
			{
				newQuest.questGiver = myGo.GetComponent<Agent>();
				if (newQuest.questGiver != null)
				{
					newQuest.hasQuestGiver = true;
				}
				this.retrievedQuestGiver[newQuest.questNum] = true;
				myGo.GetComponent<Agent>().questGiverQuest = newQuest;
			}
		}
		if (this.retrievedQuestGiver[newQuest.questNum] && this.retrievedQuestEnder[newQuest.questNum] && this.retrievedQuestTarget1[newQuest.questNum] && this.retrievedQuestTarget2[newQuest.questNum] && this.retrievedQuestTarget3[newQuest.questNum])
		{
			Debug.Log(string.Concat(new object[]
			{
				"Retrieved All? ",
				this.retrievedQuestGiver[newQuest.questNum],
				" - ",
				this.retrievedQuestEnder[newQuest.questNum],
				" - ",
				this.retrievedQuestTarget1[newQuest.questNum]
			}));
			this.gc.quests.SetupQuestSheetSprites(newQuest);
			this.questsRetrieved++;
			if (this.questsRetrieved == this.totalQuests)
			{
				this.gotAllQuests = true;
				Debug.Log("Got All Quests");
			}
		}
		while (!this.gc.loadComplete || !this.retrievedQuestGiver[newQuest.questNum] || !this.retrievedQuestEnder[newQuest.questNum] || !this.retrievedQuestTarget1[newQuest.questNum] || !this.retrievedQuestTarget2[newQuest.questNum] || !this.retrievedQuestTarget3[newQuest.questNum])
		{
			yield return null;
		}
		yield return null;
		if (!newQuest.setupQuestMarkers)
		{
			this.gc.quests.SetupQuestMarkers(newQuest);
		}
		if (newQuest.questNum == 3 && newQuest.questStatus != "NotAccepted")
		{
			this.agent.mainGUI.questSheetScript.questSlot[3].myQuest = newQuest;
		}
		yield break;
	}

	public void AcceptQuest()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcAcceptQuest();
				Quest quest = null;
				for (int i = 0; i < this.gc.quests.unchangingQuestList.Count; i++)
				{
					if (this.gc.quests.unchangingQuestList[i].questGiver != null)
					{
						quest = this.gc.quests.unchangingQuestList[i];
					}
				}
				this.agent.objectMult.SendChatAnnouncement("AcceptedQuest", quest.questType, string.Empty);
			}
			else
			{
				this.CallCmdAcceptQuest();
			}
		}
	}

	[Command]
	public void CmdAcceptQuest()
	{
		Quest quest = null;
		for (int i = 0; i < this.gc.quests.unchangingQuestList.Count; i++)
		{
			if (this.gc.quests.unchangingQuestList[i].questGiver != null)
			{
				quest = this.gc.quests.unchangingQuestList[i];
			}
		}
		this.gc.quests.AddQuestLight(this.agent, quest);
		this.agent.mainGUI.questSheetScript.questSlot[3].myQuest = quest;
		this.CallRpcAcceptQuest();
	}

	[ClientRpc]
	public void RpcAcceptQuest()
	{
		if (!this.gc.serverPlayer)
		{
			Quest quest = null;
			for (int i = 0; i < this.gc.quests.unchangingQuestList.Count; i++)
			{
				if (this.gc.quests.unchangingQuestList[i].questGiver != null)
				{
					quest = this.gc.quests.unchangingQuestList[i];
				}
			}
			this.agent.mainGUI.questSheetScript.questSlot[3].myQuest = quest;
			this.agent.objectMult.SendChatAnnouncement("AcceptedQuest", quest.questType, string.Empty);
		}
	}

	public void CompleteQuest()
	{
		if (this.gc.multiplayerMode && !this.gc.serverPlayer)
		{
			this.CallCmdCompleteQuest();
		}
	}

	[Command]
	public void CmdCompleteQuest()
	{
		Quest quest = null;
		for (int i = 0; i < this.gc.quests.unchangingQuestList.Count; i++)
		{
			if (this.gc.quests.unchangingQuestList[i].questGiver != null)
			{
				quest = this.gc.quests.unchangingQuestList[i];
			}
		}
		this.gc.quests.CompleteQuest(this.agent, quest);
	}

	public void CheckForQuestMarkerTransition(Quest quest)
	{
		base.StartCoroutine(this.CheckForQuestMarkerTransition2(quest));
	}

	private IEnumerator CheckForQuestMarkerTransition2(Quest quest)
	{
		if (quest != null && (quest.questType == "Retrieve" || quest.questType == "KillAndRetrieve" || quest.questType == "DestroyAndRetrieve" || quest.questType == "FindBombs" || quest.questType == "MayorQuest"))
		{
			bool createdMarker = false;
			do
			{
				for (int i = 0; i < this.gc.itemList.Count; i++)
				{
					Item item = this.gc.itemList[i];
					if (item.invItem.invItemName == quest.questTargetName1)
					{
						this.gc.quests.CreateQuestMarker(item, quest, "QuestTarget");
						createdMarker = true;
						break;
					}
				}
				yield return null;
			}
			while (!createdMarker);
		}
		yield break;
	}

	public void PlayQuestNotification(string notificationType, Quest myQuest, Agent myPlayer, string extraString)
	{
		if (this.gc.serverPlayer)
		{
			int num = -1;
			if (myQuest != null)
			{
				num = myQuest.questSlotNum;
			}
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			if (myPlayer != null)
			{
				networkInstanceId = myPlayer.objectNetID;
			}
			this.CallRpcPlayQuestNotification(notificationType, num, networkInstanceId, extraString);
		}
	}

	[ClientRpc]
	public void RpcPlayQuestNotification(string notificationType, int myQuestNum, NetworkInstanceId myPlayerID, string extraString)
	{
		if (!this.gc.serverPlayer)
		{
			Quest quest = null;
			Agent agent = null;
			if (myQuestNum != -1)
			{
				quest = this.gc.quests.unchangingQuestList[myQuestNum];
			}
			if (myPlayerID != NetworkInstanceId.Invalid)
			{
				GameObject gameObject = ClientScene.FindLocalObject(myPlayerID);
				if (gameObject != null)
				{
					agent = gameObject.GetComponent<Agent>();
				}
			}
			if (notificationType != null)
			{
				if (!(notificationType == "MissionComplete"))
				{
					if (!(notificationType == "MissionFailed"))
					{
						if (notificationType == "FloorComplete")
						{
							base.StartCoroutine(this.gc.mainGUI.questNotification.FloorComplete());
						}
					}
					else
					{
						base.StartCoroutine(this.gc.mainGUI.questNotification.MissionFailed(extraString, quest));
						this.gc.playerAgent.mainGUI.HideQuestSheet();
					}
				}
				else
				{
					base.StartCoroutine(this.gc.mainGUI.questNotification.MissionComplete(quest.reward1, quest.reward2, agent, quest));
					this.gc.playerAgent.mainGUI.HideQuestSheet();
				}
			}
		}
	}

	[ClientRpc]
	public void RpcUpdateQuest(string newState)
	{
		if (!this.gc.serverPlayer)
		{
			if (newState == "CreatePodium")
			{
				for (int i = 0; i < this.gc.quests.mainQuestList.Count; i++)
				{
					Quest quest = this.gc.quests.mainQuestList[i];
					if (quest.questType == "MayorQuest")
					{
						quest.triggerPoint = 2;
						ObjectReal objectReal = null;
						for (int j = 0; j < this.gc.objectRealList.Count; j++)
						{
							if (this.gc.objectRealList[j].objectName == "Podium")
							{
								objectReal = this.gc.objectRealList[j];
								break;
							}
						}
						if (objectReal != null)
						{
							this.gc.quests.CreateQuestMarker(objectReal, quest, "QuestTarget");
						}
					}
				}
			}
			else if (newState == "DestroyPodium")
			{
				for (int k = 0; k < this.gc.quests.mainQuestList.Count; k++)
				{
					Quest quest2 = this.gc.quests.mainQuestList[k];
					if (quest2.questType == "MayorQuest")
					{
						quest2.triggerPoint = 3;
						ObjectReal objectReal2 = null;
						for (int l = 0; l < this.gc.objectRealList.Count; l++)
						{
							if (this.gc.objectRealList[l].objectName == "Podium")
							{
								objectReal2 = this.gc.objectRealList[l];
								break;
							}
						}
						if (objectReal2 != null && objectReal2.questObjectMarker != null)
						{
							global::UnityEngine.Object.Destroy(objectReal2.questObjectMarker.gameObject);
						}
					}
				}
			}
		}
	}

	[ClientRpc]
	public void RpcCreateBigQuestMarker(NetworkInstanceId myPlayerID, string questMarkerType, bool extraVar)
	{
		if (!this.gc.serverPlayer)
		{
			if (questMarkerType == "Assassin")
			{
				if (this.gc.playerAgent.bigQuest == "Assassin" && myPlayerID != NetworkInstanceId.Invalid)
				{
					GameObject gameObject = ClientScene.FindLocalObject(myPlayerID);
					if (gameObject != null)
					{
						Agent component = gameObject.GetComponent<Agent>();
						component.oma.assassinTargetExtra = true;
						if (!this.gc.quests.bigQuestObjectList.Contains(component))
						{
							this.gc.quests.bigQuestObjectList.Add(component);
						}
						component.isBigQuestObject = true;
						component.bigQuestType = "Assassin";
						component.showBigQuestMarker = true;
						component.bigQuestMarkerAlwaysSeen = true;
						component.SpawnNewMapMarker();
						component.bigQuestObjectCountTotalTemp++;
					}
				}
			}
			else if (questMarkerType == "MechPilot")
			{
				if (this.gc.playerAgent.bigQuest == "MechPilot" && myPlayerID != NetworkInstanceId.Invalid)
				{
					GameObject gameObject2 = ClientScene.FindLocalObject(myPlayerID);
					if (gameObject2 != null)
					{
						Agent component2 = gameObject2.GetComponent<Agent>();
						component2.isBigQuestObject = true;
						component2.bigQuestType = "MechPilot";
						component2.showBigQuestMarker = true;
						component2.bigQuestMarkerAlwaysSeen = true;
						component2.bigQuestMarkerMustBeDiscovered = true;
						component2.SpawnNewMapMarker();
					}
				}
			}
			else if (questMarkerType == "Guard")
			{
				base.StartCoroutine(this.RpcCreateBigQuestMarker2(myPlayerID, questMarkerType, extraVar));
			}
			else if (questMarkerType == "Firefighter")
			{
				if (this.gc.playerAgent.bigQuest == "Firefighter" && myPlayerID != NetworkInstanceId.Invalid)
				{
					GameObject gameObject3 = ClientScene.FindLocalObject(myPlayerID);
					if (gameObject3 != null)
					{
						Agent component3 = gameObject3.GetComponent<Agent>();
						component3.isBigQuestObject = true;
						component3.bigQuestType = "Firefighter";
						component3.showBigQuestMarker = true;
						component3.bigQuestMarkerAlwaysSeen = true;
						component3.MinimapDisplay();
						if (this.gc.playerAgent.needArsonist <= 1)
						{
							this.gc.playerAgent.needArsonist = 2;
						}
					}
				}
			}
			else if (questMarkerType == "Courier" && this.gc.playerAgent.bigQuest == "Courier" && myPlayerID != NetworkInstanceId.Invalid)
			{
				GameObject gameObject4 = ClientScene.FindLocalObject(myPlayerID);
				if (gameObject4 != null)
				{
					Agent component4 = gameObject4.GetComponent<Agent>();
					ObjectReal component5 = gameObject4.GetComponent<ObjectReal>();
					if (component4 != null)
					{
						if (!this.gc.quests.bigQuestObjectList.Contains(component4))
						{
							this.gc.quests.bigQuestObjectList.Add(component4);
						}
						component4.isBigQuestObject = true;
						component4.bigQuestType = "Courier";
						component4.showBigQuestMarker = true;
						component4.bigQuestMarkerAlwaysSeen = true;
						component4.oma.hasCourierPackage = true;
						component4.SpawnNewMapMarker();
					}
					else if (component5 != null)
					{
						if (!this.gc.quests.bigQuestObjectList.Contains(component5))
						{
							this.gc.quests.bigQuestObjectList.Add(component5);
						}
						component5.isBigQuestObject = true;
						component5.bigQuestType = "Courier";
						component5.showBigQuestMarker = true;
						component5.bigQuestMarkerAlwaysSeen = true;
						component5.GetComponent<ATMMachine>().readyForDelivery = true;
						component5.SpawnNewMapMarker();
					}
				}
			}
		}
	}

	private IEnumerator RpcCreateBigQuestMarker2(NetworkInstanceId myPlayerID, string questMarkerType, bool extraVar)
	{
		if (questMarkerType == "Guard" && this.gc.playerAgent.bigQuest == "Guard" && myPlayerID != NetworkInstanceId.Invalid)
		{
			GameObject myGo = null;
			myGo = ClientScene.FindLocalObject(myPlayerID);
			while (myGo == null)
			{
				yield return null;
				myGo = ClientScene.FindLocalObject(myPlayerID);
			}
			this.gc.playerAgent.oma.NetworkbigQuestTarget1 = "x";
			Agent myPlayer = myGo.GetComponent<Agent>();
			if (extraVar)
			{
				myPlayer.guardTargetKill = true;
			}
			else
			{
				myPlayer.bigQuestMarkerMustBeDiscovered = true;
				myPlayer.guardTargetKill = true;
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					if (agent.oma.guardTarget && agent != myPlayer)
					{
						agent.guardTargetKill = false;
						agent.oma.guardTarget = false;
						myPlayer.bigQuestMarkerMustBeDiscovered = false;
					}
				}
			}
			if (!this.gc.quests.bigQuestObjectList.Contains(myPlayer))
			{
				this.gc.quests.bigQuestObjectList.Add(myPlayer);
			}
			myPlayer.isBigQuestObject = true;
			myPlayer.bigQuestType = "Guard";
			myPlayer.showBigQuestMarker = true;
			myPlayer.bigQuestMarkerAlwaysSeen = true;
			myPlayer.SpawnNewMapMarker();
			myPlayer.bigQuestObjectCountTotalTemp++;
		}
		yield break;
	}

	[ClientRpc]
	public void RpcRecreateQuestMarker(NetworkInstanceId objectID)
	{
		if (!this.gc.serverPlayer && objectID != NetworkInstanceId.Invalid)
		{
			GameObject gameObject = ClientScene.FindLocalObject(objectID);
			if (gameObject != null)
			{
				PlayfieldObject component = gameObject.GetComponent<PlayfieldObject>();
				if (component.nonQuestObjectMarker != null)
				{
					global::UnityEngine.Object.Destroy(component.nonQuestObjectMarker);
				}
				for (int i = 0; i < this.gc.questMarkerList.Count; i++)
				{
					if (this.gc.questMarkerList[i].myObjectIDSaved == component.objectNetID)
					{
						this.gc.questMarkerList.RemoveAt(i);
					}
				}
				component.isBigQuestObject = false;
				component.MinimapDisplay();
			}
		}
	}

	[ClientRpc]
	public void RpcUnlock(string unlockName, string unlockType)
	{
		if (!this.gc.serverPlayer && this.agent == this.gc.playerAgent)
		{
			Debug.Log(string.Concat(new object[] { "DO UNLOCK: ", this.agent, " - ", unlockName, " - ", unlockType }));
			this.gc.unlocks.DoUnlock(unlockName, unlockType);
		}
	}

	[ClientRpc]
	public void RpcUnlockEarly(string unlockName, string unlockType)
	{
		if (!this.gc.serverPlayer && this.agent == this.gc.playerAgent)
		{
			Debug.Log(string.Concat(new object[] { "DO UNLOCK: ", this.agent, " - ", unlockName, " - ", unlockType }));
			this.gc.unlocks.DoUnlockEarly(unlockName, unlockType);
		}
	}

	[ClientRpc]
	public void RpcUnlockAll(string unlockName, string unlockType)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.unlocks.DoUnlock(unlockName, unlockType);
		}
	}

	[ClientRpc]
	public void RpcUnlockAllEarly(string unlockName, string unlockType)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.unlocks.DoUnlockEarly(unlockName, unlockType);
		}
	}

	[ClientRpc]
	public void RpcUnlockProgressAll(string unlockName, string unlockType)
	{
		if (!this.gc.serverPlayer)
		{
			if (unlockName == "GangbangerB" && unlockType == "Agent")
			{
				this.gc.sessionData.gangbangersKilled++;
				if (this.gc.sessionData.gangbangersKilled >= this.gc.unlocks.gangbangerUnlockAmount)
				{
					this.gc.unlocks.DoUnlock("GangbangerB", "Agent");
				}
			}
			else if (unlockName == "ManyWerewolf" && unlockType == "Challenge")
			{
				this.gc.unlocks.DoUnlockProgress("ManyWerewolf", "Challenge", 1);
			}
		}
	}

	[ClientRpc]
	public void RpcAddNuggets(int nuggetNum)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.unlocks.AddNuggets(nuggetNum);
		}
	}

	[ClientRpc]
	public void RpcAddSkillPoints(string pointsType, int extraNum)
	{
		if (!this.gc.serverPlayer)
		{
			this.agent.skillPoints.AddPoints(pointsType, extraNum);
		}
	}

	[ClientRpc]
	public void RpcAddToStatInt(string statName, int numPoints)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.stats.AddToStat(this.agent, statName, numPoints);
		}
	}

	[ClientRpc]
	public void RpcAddToStatBool(string statName, bool trueFalse)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.stats.AddToStat(this.agent, statName, trueFalse);
		}
	}

	[Command]
	public void CmdAddBigQuestPoints(string pointsType)
	{
		if (pointsType == "Destruction")
		{
			this.gc.stats.AddDestructionQuestPoints();
		}
		else
		{
			this.gc.quests.AddBigQuestPoints(this.agent, pointsType);
		}
	}

	[ClientRpc]
	public void RpcChangeElectionPoints(NetworkInstanceId myAgentID)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			GameObject gameObject = ClientScene.FindLocalObject(myAgentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				component.SetChangeElectionPoints(this.agent);
			}
		}
	}

	[ClientRpc]
	public void RpcChangeMainElectionScore(int numPoints)
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.agent.ChangeMainElectionScore(numPoints);
		}
	}

	[ClientRpc]
	public void RpcGiveMissionElectionBonus()
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.agent.missionElectionBonus = true;
			Debug.Log("BONUS " + this.agent);
		}
	}

	public void LevelFeelingEvent(int eventNum)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcLevelFeelingEvent(eventNum);
		}
	}

	[ClientRpc]
	public void RpcLevelFeelingEvent(int eventNum)
	{
		if (!this.gc.serverPlayer)
		{
			if (eventNum != 0)
			{
				if (eventNum == 1)
				{
					if (this.gc.loadComplete)
					{
						base.StartCoroutine(this.gc.levelFeelingsScript.StatusEffectChangeEffect());
					}
				}
			}
			else if (this.gc.loadComplete)
			{
				this.gc.levelFeelingsScript.HarmAtInterval();
			}
		}
	}

	[ClientRpc]
	public void RpcSpawnBombFalling(Vector3 bombPos)
	{
		if (!this.gc.serverPlayer)
		{
			BombFalling bombFalling = this.gc.spawnerMain.SpawnBombFalling(bombPos, "Normal");
			base.StartCoroutine(bombFalling.DropBomb());
		}
	}

	[ClientRpc]
	public void RpcEndLevelFeeling()
	{
		this.gc.levelFeeling = string.Empty;
	}

	public void StopClock()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcStopClock();
		}
	}

	[ClientRpc]
	public void RpcStopClock()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.clock.StopClock();
		}
	}

	public void FinishLevel()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.agent.finishedLevel = true;
				this.agent.finishedLevelImmediate = true;
				this.CallRpcFinishLevel();
			}
			else
			{
				this.agent.finishedLevelImmediateMult = true;
				this.CallCmdFinishLevel();
			}
		}
	}

	public void WaitForEveryoneToFinishLevelTimeout(bool fullTime)
	{
		if (!this.startedWaitForEveryoneToFinishLevelTimeout)
		{
			this.startedWaitForEveryoneToFinishLevelTimeout = true;
			if (this.gc.serverPlayer)
			{
				this.CallRpcWaitForEveryoneToFinishLevelTimeout();
			}
		}
		base.StartCoroutine(this.WaitForEveryoneToFinishLevelTimeout2(fullTime));
	}

	[ClientRpc]
	public void RpcWaitForEveryoneToFinishLevelTimeout()
	{
		if (!this.gc.serverPlayer)
		{
			this.WaitForEveryoneToFinishLevelTimeout(true);
		}
	}

	public bool CheckIfSuicided()
	{
		bool flag = false;
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].suicided)
			{
				if (this.gc.serverPlayer)
				{
					this.CallRpcAllDead(true);
				}
				flag = true;
				this.gc.playerAgent.suiciding = true;
				break;
			}
		}
		return flag;
	}

	private IEnumerator WaitForEveryoneToFinishLevelTimeout2(bool fullTime)
	{
		if (fullTime)
		{
			if (this.gc.ending.endingState == 0)
			{
				this.ShowChatMessagePersonal(this.gc.nameDB.GetName("MultMsg_WaitForFinishTimeout2", "Interface"));
			}
			else
			{
				this.ShowChatMessagePersonal(this.gc.nameDB.GetName("MultMsg_LevelEndTimeout2", "Interface"));
			}
		}
		yield return new WaitForSeconds(15f);
		if (!this.CheckIfSuicided() && (!this.finishedLevelAll || this.gc.ending.endingState != 0))
		{
			if (this.gc.ending.endingState == 0)
			{
				this.ShowChatMessagePersonal(this.gc.nameDB.GetName("MultMsg_WaitForFinishTimeout3", "Interface"));
			}
			else
			{
				this.ShowChatMessagePersonal(this.gc.nameDB.GetName("MultMsg_LevelEndTimeout3", "Interface"));
			}
		}
		yield return new WaitForSeconds(15f);
		if (this.gc.serverPlayer)
		{
			bool canProceed = true;
			bool mustYield = false;
			do
			{
				mustYield = false;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].oma.notReadyToEnterLevel)
					{
					}
					if (this.gc.playerAgentList[i].KnockedOut() || (this.gc.playerAgentList[i].dead && this.gc.playerAgentList[i].possessing))
					{
						mustYield = true;
					}
				}
				if (mustYield)
				{
					yield return null;
				}
			}
			while (mustYield);
			if (canProceed)
			{
				if (!this.CheckIfSuicided() && !this.finishedLevelAll)
				{
					this.CallRpcFinishLevelAll();
				}
			}
			else
			{
				this.WaitForEveryoneToFinishLevelTimeout(false);
			}
		}
		yield break;
	}

	public IEnumerator WaitForEveryoneToFinishLevel()
	{
		bool everyoneFinished = false;
		bool atLeastOneFinished = false;
		bool canExit = false;
		do
		{
			everyoneFinished = true;
			atLeastOneFinished = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (agent.finishedLevel)
				{
					atLeastOneFinished = true;
				}
				if (((!agent.dead || agent.resurrect) && !agent.ghost && !agent.finishedLevel) || agent.teleporting || (agent.FellInHole() && agent.health > 0f) || agent.KnockedOut())
				{
					everyoneFinished = false;
				}
			}
			if (this.gc.playerAgent.finishedLevel && !this.startedWaitForEveryoneToFinishLevelTimeout && this.gc.ending.endingState == 0 && this.gc.sessionDataBig.endLevelTimer)
			{
				this.WaitForEveryoneToFinishLevelTimeout(true);
			}
			yield return new WaitForSeconds(0.1f);
			if (everyoneFinished && atLeastOneFinished)
			{
				canExit = true;
			}
		}
		while (!canExit);
		bool didSuicide = false;
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			if (this.gc.playerAgentList[j].suicided)
			{
				this.CallRpcAllDead(true);
				didSuicide = true;
				this.gc.playerAgent.suiciding = true;
				break;
			}
		}
		if (!didSuicide && !this.finishedLevelAll)
		{
			this.CallRpcFinishLevelAll();
		}
		yield break;
	}

	[Command]
	public void CmdFinishLevel()
	{
		this.agent.finishedLevel = true;
		this.agent.finishedLevelImmediate = true;
		this.agent.fakeDead = true;
		this.gc.exitPoint.EmployeesExit(this.agent);
		this.CallRpcFinishLevel();
	}

	[ClientRpc]
	public void RpcFinishLevel()
	{
		this.gc.minimap.SetPlayerMarkerInactive(this.agent.playerColor);
		this.gc.minimapBig.SetPlayerMarkerInactive(this.agent.playerColor);
		if (this.gc.serverPlayer)
		{
			this.agent.oma.finishedLevel = true;
			this.agent.objectMult.SendChatAnnouncement("FinishedLevel", string.Empty, string.Empty);
		}
		if (!this.gc.serverPlayer)
		{
			this.agent.finishedLevel = true;
			this.agent.finishedLevelImmediate = true;
			this.agent.finishedLevelImmediateMult = true;
			this.agent.fakeDead = true;
		}
	}

	[ClientRpc]
	public void RpcFinishLevelAll()
	{
		if (this.gc.mainGUI.doingInitialCharacterSelect || this.gc.playerAgent.oma.notReadyToEnterLevel)
		{
			this.LevelEndTimeout(true);
			this.gc.playerAgent.objectMult.waitingForClientCharacterSelection = true;
			return;
		}
		base.StartCoroutine(this.FinishLevelAll2());
	}

	private IEnumerator FinishLevelAll2()
	{
		while (this.gc.ending.endingState == 1 || this.gc.ending.endingState == 2)
		{
			yield return null;
		}
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.oma.bodyGuarded)
			{
				if (agent.dead && !agent.fakeDead && !agent.teleporting && this.gc.serverPlayer)
				{
					agent.statusEffects.Resurrect(false);
				}
				agent.ExitLevelNPC();
			}
		}
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			Agent agent2 = this.gc.playerAgentList[j];
			if ((agent2.ghost || agent2.KnockedOut() || (!agent2.finishedLevel && !agent2.finishedLevelImmediate)) && this.gc.ending.endingState == 0)
			{
				if (!agent2.disappeared)
				{
					this.gc.spawnerMain.SpawnParticleEffect("Spawn", agent2.tr.position, 0f);
					this.gc.audioHandler.Play(agent2, "Spawn");
				}
				this.gc.spawnerMain.SpawnStateIndicator(agent2, "NoAnim");
				if (agent2.localPlayer)
				{
					agent2.tr.position = new Vector3(this.gc.exitPoint.tr.position.x, this.gc.exitPoint.tr.position.y, agent2.tr.position.z);
				}
				agent2.GetComponent<CircleCollider2D>().enabled = false;
				agent2.statusEffects.Disappear();
				agent2.stopTime = true;
				if (agent2.localPlayer)
				{
					if (agent2.possessing)
					{
						if (this.gc.serverPlayer)
						{
							agent2.statusEffects.DepossessStart(agent2.inventory.FindItem("Depossessor"), false);
							agent2.objectMult.SpecialAbility("Depossess", null);
						}
						else
						{
							agent2.objectMult.SpecialAbility("DepossessStart", null);
						}
					}
					if (agent2.agentName == "MechFilled")
					{
						if (this.gc.serverPlayer)
						{
							agent2.statusEffects.MechTransformBackStart(false);
							agent2.objectMult.SpecialAbility("MechTransformBack", null);
						}
						else
						{
							agent2.objectMult.SpecialAbility("MechTransformBackStartExit", null);
						}
					}
					else if (agent2.agentName == "MechPilot")
					{
						agent2.objectMult.MechDisappear();
					}
					try
					{
						agent2.mainGUI.invInterface.HideTarget();
						agent2.mainGUI.invInterface.PutDraggedItemBack();
					}
					catch
					{
						Debug.LogError("FinishLevelAll2 Error");
					}
				}
				if (!agent2.ghost && !agent2.KnockedOut())
				{
					agent2.mainGUI.HideEverything();
					agent2.statusEffects.ExitBox(false);
					agent2.statusEffects.RechargeSpecialAbilityImmediate();
					agent2.statusEffects.RemoveAllStatusEffectsNotBetweenLevels();
					agent2.fakeDead = true;
				}
			}
			agent2.finishedLevel = true;
			agent2.finishedLevelImmediate = true;
			agent2.finishedLevelImmediateMult = true;
		}
		base.StartCoroutine(this.gc.playerAgent.mainGUI.ShowStatsScreenDelayed());
		this.finishedLevelAll = true;
		this.LevelEndTimeout(true);
		yield break;
	}

	public void LevelEndTimeout(bool fullTime)
	{
		base.StartCoroutine(this.LevelEndTimeout2(fullTime));
	}

	private IEnumerator LevelEndTimeout2(bool fullTime)
	{
		if (fullTime)
		{
			this.ShowChatMessagePersonal(this.gc.nameDB.GetName("MultMsg_LevelEndTimeout", "Interface"));
			yield return new WaitForSeconds(15f);
			while (this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Count > 0)
			{
				yield return null;
			}
			this.ShowChatMessagePersonal(this.gc.nameDB.GetName("MultMsg_LevelEndTimeout2", "Interface"));
			yield return new WaitForSeconds(15f);
		}
		while (this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Count > 0)
		{
			yield return null;
		}
		this.ShowChatMessagePersonal(this.gc.nameDB.GetName("MultMsg_LevelEndTimeout3", "Interface"));
		yield return new WaitForSeconds(15f);
		while (this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Count > 0)
		{
			yield return null;
		}
		if (this.gc.serverPlayer)
		{
			bool canProceed = true;
			bool fiveMoreSeconds = false;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				if (this.gc.playerAgentList[i].oma.notReadyToEnterLevel)
				{
					if (fullTime)
					{
						canProceed = false;
						this.SendChatAnnouncement("WaitingForCharacterSelections", string.Empty, string.Empty);
					}
					else
					{
						try
						{
							if (this.gc.playerAgentList[i].playerColor != 0)
							{
								this.gc.networkManagerExtra.networkConnectionList[this.gc.playerAgentList[i].playerColor - 1].Disconnect();
							}
							fiveMoreSeconds = true;
						}
						catch
						{
							fiveMoreSeconds = true;
							try
							{
								Debug.LogError("Error disconnecting someone at end of level 1: " + this.gc.playerAgentList[i]);
							}
							catch
							{
								Debug.LogError("Error disconnecting someone at end of level 1");
							}
						}
					}
				}
			}
			if (fiveMoreSeconds)
			{
				yield return new WaitForSeconds(5f);
				while (this.gc.playerAgent.objectMult.pauseEndLevelCountdowns.Count > 0)
				{
					yield return null;
				}
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					try
					{
						if (this.gc.playerAgentList[j].oma.notReadyToEnterLevel && this.gc.playerAgentList[j].playerColor != 0)
						{
							this.gc.networkManagerExtra.networkConnectionList[this.gc.playerAgentList[j].playerColor - 1].Disconnect();
						}
					}
					catch
					{
						try
						{
							Debug.LogError("Error disconnecting someone at end of level 2: " + this.gc.playerAgentList[j]);
						}
						catch
						{
							Debug.LogError("Error disconnecting someone at end of level 2");
						}
					}
				}
				if (this.gc.loadComplete && !this.gc.loadLevel.restartingGame && !this.gc.loadLevel.switchingLevel)
				{
					this.gc.loadLevel.NextLevel();
				}
			}
			else if (canProceed)
			{
				yield return new WaitForSeconds(1f);
				for (int k = 0; k < this.gc.playerAgentList.Count; k++)
				{
					try
					{
						if (this.gc.playerAgentList[k].oma.notReadyToEnterLevel && this.gc.playerAgentList[k].playerColor != 0)
						{
							this.gc.networkManagerExtra.networkConnectionList[this.gc.playerAgentList[k].playerColor - 1].Disconnect();
						}
					}
					catch
					{
						try
						{
							Debug.LogError("Error disconnecting someone at end of level 3: " + this.gc.playerAgentList[k]);
						}
						catch
						{
							Debug.LogError("Error disconnecting someone at end of level 3");
						}
					}
				}
				if (this.gc.loadComplete && !this.gc.loadLevel.restartingGame && !this.gc.loadLevel.switchingLevel)
				{
					this.gc.loadLevel.NextLevel();
				}
			}
			else
			{
				this.LevelEndTimeout(false);
			}
		}
		yield break;
	}

	[Command]
	public void CmdFinishLevelRealMult()
	{
		this.agent.finishedLevelRealMult = true;
	}

	public void CharacterSelected(string characterName)
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				if (!this.gc.mainGUI.doingInitialCharacterSelect)
				{
					this.agent.multNextCharacter = characterName;
				}
				this.gc.networkManagerExtra.nextCharacter[this.agent.playerColor - 1] = characterName;
				this.gc.networkManagerExtra.nextCharacterSuperSpecial[this.agent.playerColor - 1] = this.gc.unlocks.isBigQuestCompleted(characterName);
				if (characterName == "Custom")
				{
					string[] array = new string[this.gc.sessionDataBig.customData1.traits.Count];
					for (int i = 0; i < this.gc.sessionDataBig.customData1.traits.Count; i++)
					{
						array[i] = this.gc.sessionDataBig.customData1.traits[i];
					}
					this.CallRpcCharacterSelectedCustom(characterName, this.gc.sessionDataBig.customData1.characterName, this.gc.sessionDataBig.customData1.bodyType, this.gc.sessionDataBig.customData1.bodyColorName, this.gc.sessionDataBig.customData1.hairType, this.gc.sessionDataBig.customData1.hairColorName, this.gc.sessionDataBig.customData1.facialHair, this.gc.sessionDataBig.customData1.skinColorName, this.gc.sessionDataBig.customData1.legsColorName, this.gc.sessionDataBig.customData1.eyesType, this.gc.sessionDataBig.customData1.eyesColorName, this.gc.sessionDataBig.customData1.startingHeadPiece, this.gc.sessionDataBig.customData1.exceededPoints, array, null, this.gc.sessionDataBig.customData1.strength, this.gc.sessionDataBig.customData1.endurance, this.gc.sessionDataBig.customData1.accuracy, this.gc.sessionDataBig.customData1.speed, this.gc.sessionDataBig.customData1.bigQuest);
				}
				else
				{
					this.CallRpcCharacterSelected(characterName, this.gc.unlocks.isBigQuestCompleted(characterName));
				}
			}
			else if (characterName == "Custom")
			{
				string[] array2 = new string[this.gc.sessionDataBig.customData1.traits.Count];
				for (int j = 0; j < this.gc.sessionDataBig.customData1.traits.Count; j++)
				{
					array2[j] = this.gc.sessionDataBig.customData1.traits[j];
				}
				if (!this.gc.mainGUI.doingInitialCharacterSelect)
				{
					this.CallCmdCharacterSelectedCustom(characterName, this.gc.sessionDataBig.customData1.characterName, this.gc.sessionDataBig.customData1.bodyType, this.gc.sessionDataBig.customData1.bodyColorName, this.gc.sessionDataBig.customData1.hairType, this.gc.sessionDataBig.customData1.hairColorName, this.gc.sessionDataBig.customData1.facialHair, this.gc.sessionDataBig.customData1.skinColorName, this.gc.sessionDataBig.customData1.legsColorName, this.gc.sessionDataBig.customData1.eyesType, this.gc.sessionDataBig.customData1.eyesColorName, this.gc.sessionDataBig.customData1.startingHeadPiece, this.gc.sessionDataBig.customData1.exceededPoints, array2, null, this.gc.sessionDataBig.customData1.strength, this.gc.sessionDataBig.customData1.endurance, this.gc.sessionDataBig.customData1.accuracy, this.gc.sessionDataBig.customData1.speed, this.gc.sessionDataBig.customData1.bigQuest);
				}
				else
				{
					this.CallCmdCharacterSelectedInitialCustom(characterName, this.gc.sessionDataBig.customData1.characterName, this.gc.sessionDataBig.customData1.bodyType, this.gc.sessionDataBig.customData1.bodyColorName, this.gc.sessionDataBig.customData1.hairType, this.gc.sessionDataBig.customData1.hairColorName, this.gc.sessionDataBig.customData1.facialHair, this.gc.sessionDataBig.customData1.skinColorName, this.gc.sessionDataBig.customData1.legsColorName, this.gc.sessionDataBig.customData1.eyesType, this.gc.sessionDataBig.customData1.eyesColorName, this.gc.sessionDataBig.customData1.startingHeadPiece, this.gc.sessionDataBig.customData1.exceededPoints, array2, this.gc.sessionDataBig.customData1.strength, this.gc.sessionDataBig.customData1.endurance, this.gc.sessionDataBig.customData1.accuracy, this.gc.sessionDataBig.customData1.speed, this.gc.sessionDataBig.customData1.bigQuest);
				}
			}
			else if (!this.gc.mainGUI.doingInitialCharacterSelect)
			{
				this.CallCmdCharacterSelected(characterName, this.gc.unlocks.isBigQuestCompleted(characterName));
			}
			else
			{
				this.CallCmdCharacterSelectedInitial(characterName, this.gc.unlocks.isBigQuestCompleted(characterName));
			}
		}
	}

	public void LoadSavedClient()
	{
		int playerColor = this.agent.playerColor;
		string[] array = new string[this.agent.statusEffects.TraitList.Count];
		List<string> list = new List<string>();
		for (int i = 0; i < this.agent.inventory.InvItemList.Count; i++)
		{
			if (this.agent.inventory.InvItemList[i].invItemName != string.Empty && this.agent.inventory.InvItemList[i].invItemName != null)
			{
				list.Add(this.agent.inventory.InvItemList[i].invItemName);
			}
		}
		string[] array2 = new string[list.Count];
		for (int j = 0; j < this.agent.statusEffects.TraitList.Count; j++)
		{
			array[j] = this.agent.statusEffects.TraitList[j].traitName;
		}
		string[] array3 = new string[this.agent.statusEffects.StatusEffectList.Count];
		for (int k = 0; k < this.agent.statusEffects.StatusEffectList.Count; k++)
		{
			array3[k] = this.agent.statusEffects.StatusEffectList[k].statusEffectName;
		}
		for (int l = 0; l < list.Count; l++)
		{
			array2[l] = list[l];
		}
		if (this.agent.agentName == "Custom")
		{
			this.CallCmdCharacterSelectedCustom(this.agent.agentName, this.gc.sessionData.customCharacterData[playerColor].characterName, this.gc.sessionData.customCharacterData[playerColor].bodyType, this.gc.sessionData.customCharacterData[playerColor].bodyColorName, this.gc.sessionData.customCharacterData[playerColor].hairType, this.gc.sessionData.customCharacterData[playerColor].hairColorName, this.gc.sessionData.customCharacterData[playerColor].facialHair, this.gc.sessionData.customCharacterData[playerColor].skinColorName, this.gc.sessionData.customCharacterData[playerColor].legsColorName, this.gc.sessionData.customCharacterData[playerColor].eyesType, this.gc.sessionData.customCharacterData[playerColor].eyesColorName, this.gc.sessionData.customCharacterData[playerColor].startingHeadPiece, this.gc.sessionData.customCharacterData[playerColor].exceededPoints, array, array3, this.gc.sessionData.customCharacterData[playerColor].strength, this.gc.sessionData.customCharacterData[playerColor].endurance, this.gc.sessionData.customCharacterData[playerColor].accuracy, this.gc.sessionData.customCharacterData[playerColor].speed, this.gc.sessionData.customCharacterData[playerColor].bigQuest);
		}
		else
		{
			this.CallCmdLoadSavedClient(this.agent.agentName, array, array3, array2, this.gc.unlocks.isBigQuestCompleted(this.agent.agentName));
		}
		this.AddItemsPlayerStart();
	}

	[Command]
	public void CmdLoadSavedClient(string characterName, string[] traitArray, string[] statusEffectArray, string[] invItemArray, bool superSpecial)
	{
		Debug.Log(string.Concat(new object[] { "CmdLoadSavedClient: ", characterName, " - ", traitArray.Length, " - ", statusEffectArray.Length }));
		if (!this.gc.mainGUI.questNotification.gameIsOver)
		{
			this.agent.multNextCharacter = characterName;
		}
		this.gc.networkManagerExtra.nextCharacter[this.agent.playerColor - 1] = characterName;
		this.gc.networkManagerExtra.nextCharacterSuperSpecial[this.agent.playerColor - 1] = superSpecial;
		this.CallRpcLoadSavedClient(characterName, traitArray, statusEffectArray, invItemArray);
	}

	[ClientRpc]
	public void RpcLoadSavedClient(string characterName, string[] traitArray, string[] statusEffectArray, string[] invItemArray)
	{
		Debug.Log(string.Concat(new object[] { "RpcLoadSavedClient: ", characterName, " - ", traitArray.Length, " - ", statusEffectArray.Length }));
		this.agent.agentRealName = this.gc.nameDB.GetName(characterName, "Agent");
		if (this.agent.agentRealName.Contains("E_"))
		{
			this.agent.agentRealName = characterName;
		}
		base.StartCoroutine(this.AddTraitsLate(traitArray));
		base.StartCoroutine(this.AddStatusEffectsLate(statusEffectArray));
		if (!this.agent.localPlayer)
		{
			base.StartCoroutine(this.AddItemsLate(invItemArray));
		}
		if (this.gc.loadCompleteEarly && (!this.agent.dead || this.agent.finishedLevel || this.agent.finishedLevelImmediate) && this.agent != this.gc.playerAgent)
		{
			this.agent.justStartedGameClient = true;
			this.gc.spawnerMain.TransformAgent(this.agent, characterName);
			this.agent.justStartedGameClient = false;
		}
	}

	[Command]
	public void CmdCharacterSelected(string characterName, bool finishedBigQuest)
	{
		if (!this.gc.loadLevel.restartingGame)
		{
			this.agent.multNextCharacter = characterName;
			this.gc.networkManagerExtra.nextCharacter[this.agent.playerColor - 1] = characterName;
			this.gc.networkManagerExtra.nextCharacterSuperSpecial[this.agent.playerColor - 1] = finishedBigQuest;
			this.CallRpcCharacterSelected(characterName, finishedBigQuest);
		}
	}

	[Command]
	public void CmdCharacterSelectedCustom(string characterName, string realName, string bodyType, string bodyColorName, string myHairType, string hairColorName, string facialHair, string skinColorName, string legsColorName, string eyesType, string eyesColorName, string startingHeadPiece, bool exceededPoints, string[] traitArray, string[] statusEffectArray, int strength, int endurance, int accuracy, int speed, string bigQuest)
	{
		if (!this.gc.loadLevel.restartingGame)
		{
			this.agent.multNextCharacter = characterName;
			this.gc.networkManagerExtra.nextCharacter[this.agent.playerColor - 1] = characterName;
			this.CallRpcCharacterSelectedCustom(characterName, realName, bodyType, bodyColorName, myHairType, hairColorName, facialHair, skinColorName, legsColorName, eyesType, eyesColorName, startingHeadPiece, exceededPoints, traitArray, statusEffectArray, strength, endurance, accuracy, speed, bigQuest);
		}
	}

	[Command]
	public void CmdCharacterSelectedInitial(string characterName, bool finishedBigQuest)
	{
		if (!this.gc.loadLevel.restartingGame)
		{
			this.gc.networkManagerExtra.nextCharacter[this.agent.playerColor - 1] = characterName;
			this.gc.networkManagerExtra.nextCharacterSuperSpecial[this.agent.playerColor - 1] = finishedBigQuest;
			this.CallRpcCharacterSelected(characterName, finishedBigQuest);
		}
	}

	[Command]
	public void CmdCharacterSelectedInitialCustom(string characterName, string realName, string bodyType, string bodyColorName, string myHairType, string hairColorName, string facialHair, string skinColorName, string legsColorName, string eyesType, string eyesColorName, string startingHeadPiece, bool exceededPoints, string[] traitArray, int strength, int endurance, int accuracy, int speed, string bigQuest)
	{
		if (!this.gc.loadLevel.restartingGame)
		{
			this.gc.networkManagerExtra.nextCharacter[this.agent.playerColor - 1] = characterName;
			this.CallRpcCharacterSelectedCustom(characterName, realName, bodyType, bodyColorName, myHairType, hairColorName, facialHair, skinColorName, legsColorName, eyesType, eyesColorName, startingHeadPiece, exceededPoints, traitArray, null, strength, endurance, accuracy, speed, bigQuest);
		}
	}

	[ClientRpc]
	public void RpcCharacterSelected(string characterName, bool finishedBigQuest)
	{
		if (characterName == string.Empty)
		{
			characterName = this.firstCharacter;
		}
		if (!this.agent.localPlayer)
		{
			this.agent.agentRealName = this.gc.nameDB.GetName(characterName, "Agent");
		}
		if (this.agent.agentRealName.Contains("E_"))
		{
			this.agent.agentRealName = characterName;
		}
		if (this.gc.loadCompleteEarly && (!this.agent.dead || this.agent.finishedLevel || this.agent.finishedLevelImmediate) && this.agent != this.gc.playerAgent)
		{
			this.agent.justStartedGameClient = true;
			this.agent.canHaveSuperSpecialAbility = finishedBigQuest;
			this.gc.spawnerMain.TransformAgent(this.agent, characterName);
			this.agent.justStartedGameClient = false;
		}
	}

	[ClientRpc]
	public void RpcCharacterSelectedCustom(string characterName, string realName, string bodyType, string bodyColorName, string myHairType, string hairColorName, string facialHair, string skinColorName, string legsColorName, string eyesType, string eyesColorName, string startingHeadPiece, bool exceededPoints, string[] traitArray, string[] statusEffectArray, int strength, int endurance, int accuracy, int speed, string bigQuest)
	{
		if (characterName == string.Empty)
		{
			characterName = this.firstCharacter;
		}
		if (characterName == "Custom")
		{
			this.agent.agentRealName = realName;
		}
		else
		{
			this.agent.agentRealName = this.gc.nameDB.GetName(characterName, "Agent");
		}
		this.agent.customCharacterData = new SaveCharacterData();
		this.agent.customCharacterData.characterName = realName;
		this.agent.customCharacterData.bodyType = bodyType;
		this.agent.customCharacterData.bodyColorName = bodyColorName;
		this.agent.customCharacterData.hairType = myHairType;
		this.agent.customCharacterData.hairColorName = hairColorName;
		this.agent.customCharacterData.facialHair = facialHair;
		this.agent.customCharacterData.skinColorName = skinColorName;
		this.agent.customCharacterData.legsColorName = legsColorName;
		this.agent.customCharacterData.eyesType = eyesType;
		this.agent.customCharacterData.eyesColorName = eyesColorName;
		this.agent.customCharacterData.startingHeadPiece = startingHeadPiece;
		this.agent.customCharacterData.exceededPoints = exceededPoints;
		this.agent.customCharacterData.bigQuest = bigQuest;
		this.agent.customCharacterData.strength = strength;
		this.agent.customCharacterData.endurance = endurance;
		this.agent.customCharacterData.accuracy = accuracy;
		this.agent.customCharacterData.speed = speed;
		this.agent.SetStrength(strength);
		this.agent.SetEndurance(endurance);
		this.agent.SetAccuracy(accuracy);
		this.agent.SetSpeed(speed);
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.ExceedCheckLate());
		}
		this.agent.agentHitboxScript.hairColorName = this.agent.customCharacterData.hairColorName;
		this.agent.agentHitboxScript.skinColorName = this.agent.customCharacterData.skinColorName;
		this.agent.agentHitboxScript.GetColorFromString(this.agent.customCharacterData.hairColorName, "Hair");
		this.agent.agentHitboxScript.GetColorFromString(this.agent.customCharacterData.skinColorName, "Skin");
		this.agent.agentHitboxScript.facialHairColor = this.agent.agentHitboxScript.hairColor;
		this.agent.agentHitboxScript.hairType = this.agent.customCharacterData.hairType;
		this.agent.agentHitboxScript.facialHairType = this.agent.customCharacterData.facialHair;
		this.oma.skinColor = this.oma.convertColorToInt(skinColorName);
		this.oma.hairType = this.oma.convertHairTypeToInt(myHairType);
		this.oma.hairColor = this.oma.convertColorToInt(hairColorName);
		this.oma.facialHairType = this.agent.oma.convertFacialHairTypeToInt(facialHair);
		this.oma.bodyColor = this.oma.convertColorToInt(bodyColorName);
		this.oma.NetworkbodyType = bodyType;
		this.oma.legsColor = this.oma.convertColorToInt(legsColorName);
		this.oma.eyesType = this.oma.convertEyesTypeToInt(eyesType);
		this.oma.eyesColor = this.oma.convertColorToInt(eyesColorName);
		this.agent.inventory.AddStartingHeadPiece(startingHeadPiece);
		this.agent.agentHitboxScript.SetUsesNewHead();
		base.StartCoroutine(this.AddTraitsLate(traitArray));
		if (statusEffectArray != null)
		{
			base.StartCoroutine(this.AddStatusEffectsLate(statusEffectArray));
		}
		if (this.gc.loadCompleteEarly && (!this.agent.dead || this.agent.finishedLevel || this.agent.finishedLevelImmediate) && this.agent != this.gc.playerAgent)
		{
			this.gc.spawnerMain.TransformAgent(this.agent, characterName);
		}
	}

	private IEnumerator AddTraitsLate(string[] traitArray)
	{
		yield return null;
		for (int i = 0; i < traitArray.Length; i++)
		{
			if (!this.agent.statusEffects.hasTrait(traitArray[i]) && traitArray[i] != null && traitArray[i] != string.Empty)
			{
				this.agent.statusEffects.AddTrait(traitArray[i]);
			}
			try
			{
				if (!this.agent.customCharacterData.traits.Contains(traitArray[i]) && traitArray[i] != null && traitArray[i] != string.Empty)
				{
					this.agent.customCharacterData.traits.Add(traitArray[i]);
				}
			}
			catch
			{
			}
		}
		yield break;
	}

	private IEnumerator AddStatusEffectsLate(string[] statusEffectArray)
	{
		yield return null;
		for (int i = 0; i < statusEffectArray.Length; i++)
		{
			if (!this.agent.statusEffects.hasStatusEffect(statusEffectArray[i]) && statusEffectArray[i] != null && statusEffectArray[i] != string.Empty)
			{
				this.agent.statusEffects.AddStatusEffect(statusEffectArray[i]);
			}
		}
		yield break;
	}

	private IEnumerator AddItemsLate(string[] invItemArray)
	{
		yield return null;
		this.agent.inventory.ClearInventory(true);
		for (int i = 0; i < invItemArray.Length; i++)
		{
			if (invItemArray[i] != string.Empty && invItemArray[i] != null)
			{
				InvItem invItem = new InvItem();
				invItem.invItemName = invItemArray[i];
				invItem.SetupDetails(false);
				invItem.invItemCount = invItem.initCount;
				invItem.startingItem = true;
				this.agent.inventory.InvItemList[i] = invItem;
			}
		}
		yield break;
	}

	public IEnumerator ExceedCheckLate()
	{
		yield return null;
		bool doesExceed = this.gc.unlocks.CharactersExceed();
		if (doesExceed != this.gc.sessionData.charactersExceed)
		{
			this.CallRpcCharactersExceed(doesExceed);
		}
		yield break;
	}

	[ClientRpc]
	public void RpcCharactersExceed(bool exceeds)
	{
		this.gc.sessionData.charactersExceed = exceeds;
		this.gc.SetDailyRunText();
	}

	[Command]
	public void CmdForceShowCharacterSelect(string floorName)
	{
		this.gc.mainGUI.ShowCharacterSelect();
		this.CallRpcForceShowCharacterSelect();
		this.SendChatAnnouncement("WantsToGo", floorName, string.Empty);
	}

	[ClientRpc]
	public void RpcForceShowCharacterSelect()
	{
		if (!this.gc.serverPlayer && this.agent != this.gc.playerAgent)
		{
			this.gc.mainGUI.ShowCharacterSelect();
		}
	}

	[Command]
	public void CmdForceHideCharacterSelect()
	{
		this.gc.mainGUI.HideCharacterSelect();
		this.CallRpcForceHideCharacterSelect();
		this.SendChatAnnouncement("NeedsMoreTime", string.Empty, string.Empty);
	}

	[ClientRpc]
	public void RpcForceHideCharacterSelect()
	{
		if (!this.gc.serverPlayer && this.agent != this.gc.playerAgent)
		{
			this.gc.mainGUI.HideCharacterSelect();
		}
	}

	[Command]
	public void CmdCheckIfOnHomeBaseCharacterSelect()
	{
		if (this.gc.mainGUI.openedCharacterSelect)
		{
			this.CallTargetCheckIfOnHomeBaseCharacterSelect(base.connectionToClient);
		}
	}

	[TargetRpc]
	public void TargetCheckIfOnHomeBaseCharacterSelect(NetworkConnection targetConnection)
	{
		if (this.gc.serverPlayer)
		{
			return;
		}
		this.gc.mainGUI.ShowCharacterSelect();
	}

	[ClientRpc]
	public void RpcFinalCheckBeforSceneChange()
	{
		if (!this.gc.serverPlayer)
		{
			if (this.gc.mainGUI.characterSelectScript.choiceAccepted[0])
			{
				this.gc.playerAgent.objectMult.doingFinalCheckBeforeSceneChange = true;
				bool flag = true;
				if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
				{
					flag = false;
				}
				this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatCommand");
				this.gc.chatLog.AddChatlogText(this.gc.nameDB.GetName("MultMsg_ExitingLevel", "Interface"), flag);
				if (!this.gc.serverPlayer)
				{
					this.gc.playerAgent.objectMult.CallCmdFinalCheckBeforSceneChange();
				}
			}
		}
	}

	[Command]
	public void CmdFinalCheckBeforSceneChange()
	{
		this.agent.finalCheckBeforSceneChangeMult = true;
		Debug.Log("FINALCHECK");
	}

	[ClientRpc]
	public void RpcCancelFinalCheckBeforeSceneChange()
	{
		this.gc.playerAgent.objectMult.doingFinalCheckBeforeSceneChange = false;
		Debug.Log("CANCELFINALCHECK");
	}

	[ClientRpc]
	public void RpcLevelTransition()
	{
		if (!this.gc.serverPlayer)
		{
			Debug.Log("RpcLevelTransition");
			this.gc.levelTransition.ChangeLevel();
		}
	}

	[Command]
	public void CmdPlayerReady(float myHealth, bool myGhost)
	{
		Debug.Log(string.Concat(new object[] { "CmdPlayerReady ", this, " - ", this.gotPlayerReady, " - ", myHealth, " - ", myGhost }));
		if (!this.gotPlayerReady)
		{
			this.gotPlayerReady = true;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				base.StartCoroutine(this.gc.agentList[i].SpawnBigQuestMapMarker(true));
			}
			for (int j = 0; j < this.gc.objectRealList.Count; j++)
			{
				base.StartCoroutine(this.gc.objectRealList[j].SpawnBigQuestMapMarker(true));
			}
			for (int k = 0; k < this.gc.itemList.Count; k++)
			{
				base.StartCoroutine(this.gc.itemList[k].SpawnBigQuestMapMarker(true));
			}
			this.agent.health = myHealth;
			if (!myGhost)
			{
				this.agent.statusEffects.StopRespawnAsGhost();
				this.agent.ghost = false;
				this.agent.objectSprite.agentColorDirty = true;
			}
			else
			{
				this.agent.statusEffects.RestartRespawnAsGhost();
			}
			this.CallRpcPlayerReady();
		}
		this.CallTargetPlayerReady(base.connectionToClient);
	}

	[TargetRpc]
	public void TargetPlayerReady(NetworkConnection targetConnection)
	{
		Debug.Log("TargetPlayerReady");
		this.gotPlayerReady = true;
	}

	[ClientRpc]
	public void RpcPlayerReady()
	{
		if (!this.agent.localPlayer)
		{
			base.StartCoroutine(this.PlayerReadyWait());
		}
	}

	[Command]
	public void CmdReadyForObjects()
	{
		this.agent.readyForObjects = true;
		this.CallTargetReadyForObjects(base.connectionToClient);
	}

	[TargetRpc]
	public void TargetReadyForObjects(NetworkConnection targetConnection)
	{
		Debug.Log("TargetReadyForObjects");
		this.gotReadyForObjects = true;
	}

	private IEnumerator ReadyForObjects2()
	{
		yield return new WaitForSeconds(10f);
		this.agent.readyForObjects = true;
		yield break;
	}

	[ClientRpc]
	public void RpcRealAwake()
	{
		Debug.Log("RpcRealAwake");
		if (!this.gc.playerAgent.setupStats)
		{
			this.gc.playerAgent.StartReal();
			this.gc.RealAwake();
			this.gc.AwakenObjects();
		}
	}

	private IEnumerator PlayerReadyWait()
	{
		while (!this.gc.loadCompleteEarly)
		{
			yield return null;
		}
		if (!false)
		{
			this.agent.SetInvisible(false);
			this.agent.statusEffects.Reappear();
			this.agent.agentHitboxScript.hasSetup = false;
			this.agent.agentHitboxScript.StartSetup2();
			this.agent.agentHitboxScript.prevDir = string.Empty;
			this.gc.spawnerMain.SpawnParticleEffect("Spawn", this.agent.tr.position, 0f);
			this.gc.audioHandler.Play(this.agent, "Spawn");
			this.agent.SetBrainActive(true);
			this.agent.AgentOnCamera();
			this.agent.AgentLateUpdate();
			this.agent.oma.notReadyToEnterLevel = false;
			this.agent.readyToEnterLevel = true;
			this.agent.agentHitboxScript.SetCantShowHairUnderHeadPiece();
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.objectSprite.SetRenderer("Off");
			this.LoadEquippedWeaponContent();
			this.agent.justSpawnedMult = true;
			yield return new WaitForSeconds(1f);
			this.agent.justSpawnedMult = false;
		}
		yield break;
	}

	public void SwitchCameraAtExit()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				this.CallRpcSwitchCameraAtExit();
			}
			else
			{
				this.CallCmdSwitchCameraAtExit();
			}
		}
	}

	[Command]
	public void CmdSwitchCameraAtExit()
	{
		this.CallRpcSwitchCameraAtExit();
	}

	[ClientRpc]
	public void RpcSwitchCameraAtExit()
	{
		if (this.gc.cameraScript.playerAgent == this.agent)
		{
			this.gc.exitPoint.SwitchCameraMult(this.gc.playerAgent);
		}
	}

	[Command]
	public void CmdSwitchCameraForNetworkVisibility(int myPlayerColor)
	{
		Debug.Log("COMMAND SWITCH");
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			if (this.gc.playerAgentList[i].playerColor == myPlayerColor)
			{
				this.agent.objectMultAgent.netAgent = this.gc.playerAgentList[i];
				Debug.Log("SWITCH: " + this.gc.playerAgentList[i]);
			}
		}
	}

	public void WaitForEveryoneToDie()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.agent.localPlayer && !this.waitingForEveryoneToDie)
		{
			this.waitingForEveryoneToDie = true;
			base.StartCoroutine(this.WaitForEveryoneToDie2());
		}
	}

	public IEnumerator WaitForEveryoneToDie2()
	{
		int everyoneDied = 0;
		do
		{
			yield return new WaitForSeconds(0.1f);
			everyoneDied++;
			for (int i = 0; i < this.gc.playerAgentList.Count; i++)
			{
				Agent agent = this.gc.playerAgentList[i];
				if (!(agent == null))
				{
					if ((agent.dead || agent.ghost) && !agent.KnockedOut() && !agent.resurrect && !agent.teleporting && (!agent.FellInHole() || agent.health <= 0f) && ((!agent.finishedLevel && !agent.finishedLevelImmediate) || agent.suicided))
					{
						if (agent.fakeDead && !agent.suicided && (agent.finishedLevelImmediate || agent.finishedLevel) && agent.health > 0f)
						{
							everyoneDied = 0;
						}
					}
					else
					{
						everyoneDied = 0;
					}
				}
			}
			if (this.gc.playerAgentList.Count != this.gc.networkManagerExtra.FindNumPlayers())
			{
				everyoneDied = 0;
			}
		}
		while (everyoneDied < 10);
		if (!this.gc.playerAgent.suicided)
		{
			this.CallRpcAllDead(this.gc.playerAgent.suicided);
		}
		yield break;
	}

	[ClientRpc]
	public void RpcAllDead(bool suicided)
	{
		this.AllDead(suicided);
	}

	public void AllDead(bool suicided)
	{
		base.StartCoroutine(this.AllDead2(suicided));
	}

	private IEnumerator AllDead2(bool suicided)
	{
		while (!this.gc.loadCompleteReally)
		{
			yield return null;
		}
		for (int i = 0; i < this.gc.playerAgentList.Count; i++)
		{
			Agent agent = this.gc.playerAgentList[i];
			if (agent == this.gc.playerAgent)
			{
				if (agent.ghost && !suicided)
				{
					agent.statusEffects.GhostGib();
					this.gc.ScreenShake(0.5f, 40f, agent.tr.position, null);
				}
				else if (!agent.dead)
				{
					Debug.Log("AllDead Failsafe");
					agent.finishedLevel = false;
					agent.finishedLevelImmediate = false;
					agent.finishedLevelImmediateMult = false;
					agent.fakeDead = false;
					this.gc.finishedLevel = false;
					agent.statusEffects.RemoveStatusEffect("Invincible", false);
					agent.statusEffects.ChangeHealth(-200f);
					this.gc.ScreenShake(0.5f, 40f, agent.tr.position, null);
					this.gc.spawnerMain.SpawnNoise(agent.tr.position, 3f, null, null, agent);
				}
			}
			else if (agent.ghost && !suicided)
			{
				agent.statusEffects.GhostGib();
				this.gc.ScreenShake(0.5f, 40f, agent.tr.position, null);
			}
			agent.stopTime = true;
			agent.fakeDead = false;
		}
		for (int j = 0; j < this.gc.playerAgentList.Count; j++)
		{
			this.gc.playerAgentList[j].multNextCharacter = string.Empty;
		}
		base.StartCoroutine(this.gc.mainGUI.questNotification.Dead());
		this.allDead = true;
		yield break;
	}

	[Command]
	public void CmdDemoOver()
	{
		if (!this.gc.menuGUI.demoOver)
		{
			this.gc.menuGUI.endedGame = true;
			this.gc.menuGUI.demoOver = true;
			this.gc.mainGUI.statsScreenScript.DoStatsScreenUnlocks(this.agent.isPlayer);
			this.gc.exitPoint.DoExitUnlocks();
			this.gc.playerAgent.Suicide();
		}
	}

	[ClientRpc]
	public void RpcSuicide(bool demoOver)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.menuGUI.endedGame = true;
			if (demoOver)
			{
				this.gc.menuGUI.demoOver = true;
				this.gc.exitPoint.DoExitUnlocks();
			}
			this.gc.mainGUI.doingInitialCharacterSelect = false;
			if (this.gc.mainGUI.openedCharacterSelect)
			{
				this.gc.loadLevel.QuitToMainMenu("Disconnected");
			}
			else if (this.agent.teleporting)
			{
				base.StartCoroutine(this.ClientSuicide2());
			}
			else
			{
				this.ClientSuicide3();
			}
		}
	}

	private IEnumerator ClientSuicide2()
	{
		while (this.agent.teleporting)
		{
			yield return null;
		}
		this.ClientSuicide3();
		yield break;
	}

	private void ClientSuicide3()
	{
		this.agent.SuicideMult();
		this.AllDead(true);
	}

	[Command]
	public void CmdGetContinues()
	{
		base.StartCoroutine(this.GetContinuesCoroutine());
	}

	private IEnumerator GetContinuesCoroutine()
	{
		while (this.gc.mainGUI.questNotification.setContinues == -99)
		{
			yield return null;
		}
		this.CallRpcGiveContinues(this.gc.mainGUI.questNotification.setContinues);
		yield break;
	}

	[ClientRpc]
	public void RpcGiveContinues(int setContinues)
	{
		this.gc.mainGUI.questNotification.setContinues = setContinues;
	}

	[ClientRpc]
	public void RpcFadeOut()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.clientLevelChange = true;
			this.gc.audioHandler.MusicFade();
			this.gc.mainGUI.fader.GetComponent<Fader>().CurtainsClose();
		}
	}

	public void NextLevel()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.multExitedLevel = true;
			this.CallRpcNextLevel();
		}
	}

	[ClientRpc]
	public void RpcNextLevel()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.loadLevel.NextLevel();
		}
	}

	public void ContinueGame()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.multExitedLevel = true;
			this.CallRpcContinueGame();
		}
	}

	[ClientRpc]
	public void RpcContinueGame()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.loadLevel.ContinueGame();
		}
	}

	[ClientRpc]
	public void RpcFloorComplete()
	{
		this.gc.quests.floorComplete = true;
	}

	public void RestartGame(int myLevel)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.gc.playerAgent.multExitedLevel = true;
			this.CallRpcRestartGame(myLevel);
		}
	}

	[ClientRpc]
	public void RpcRestartGame(int myLevel)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.loadLevel.RestartGame(myLevel);
		}
	}

	public void QuitToMainMenu()
	{
		if (this.gc.multiplayerMode)
		{
			if (!this.gc.serverPlayer)
			{
				this.CallCmdQuitToMainMenu();
			}
		}
	}

	[Command]
	public void CmdQuitToMainMenu()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdQuitToMainMenu: ",
			this.agent,
			" - ",
			this.agent.playerUniqueID
		}));
		this.agent.clientQuitting = true;
		for (int i = 0; i < this.gc.networkManagerExtra.agentListSolid.Count; i++)
		{
			if (this.gc.networkManagerExtra.agentListSolid[i] == this.agent)
			{
				this.gc.networkManagerExtra.DisconnectReal(i);
				break;
			}
		}
	}

	[ClientRpc]
	public void RpcQuitToMainMenu()
	{
		if (!this.gc.serverPlayer)
		{
		}
	}

	[ClientRpc]
	public void RpcQuitToMainMenuThisAgent()
	{
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.gc.loadLevel.QuitToMainMenu("Disconnected");
		}
	}

	[Command]
	public void CmdExitLevel()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CmdExitLevel: ",
			this.agent,
			" - ",
			this.agent.playerUniqueID
		}));
		this.agent.multExitedLevel = true;
	}

	public void SetNewCharacterEveryLevel()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.challenges.Contains("NewCharacterEveryLevel"))
		{
			if (this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Count == 0)
			{
				foreach (Unlock unlock in this.gc.sessionDataBig.unlocks)
				{
					if (unlock.unlockType == "Agent" && unlock.unlocked && unlock.unlockName != "Cop2" && unlock.unlockName != "Guard2" && unlock.unlockName != "UpperCruster")
					{
						this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Add(unlock.unlockName);
					}
				}
			}
			List<string> list = new List<string>();
			foreach (Unlock unlock2 in this.gc.sessionDataBig.unlocks)
			{
				if (unlock2.unlockType == "Agent" && unlock2.unlocked && this.gc.sessionData.availableAgentsNewCharacterEveryLevel.Contains(unlock2.unlockName))
				{
					list.Add(unlock2.unlockName);
				}
			}
			this.setNewChar1 = list[global::UnityEngine.Random.Range(0, list.Count)];
			this.setNewChar2 = list[global::UnityEngine.Random.Range(0, list.Count)];
			this.setNewChar3 = list[global::UnityEngine.Random.Range(0, list.Count)];
			this.setNewChar4 = list[global::UnityEngine.Random.Range(0, list.Count)];
		}
	}

	[TargetRpc]
	public void TargetSetNewCharacterEveryLevel(NetworkConnection targetConnection, string player1Char, string player2Char, string player3Char, string player4Char)
	{
		if (this.gc.serverPlayer)
		{
			return;
		}
		base.StartCoroutine(this.WaitToSetNewCharacter(player1Char, player2Char, player3Char, player4Char));
	}

	private IEnumerator WaitToSetNewCharacter(string player1Char, string player2Char, string player3Char, string player4Char)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.setNewChar1 = player1Char;
		this.setNewChar2 = player2Char;
		this.setNewChar3 = player3Char;
		this.setNewChar4 = player4Char;
		yield break;
	}

	public void StartWithFollowers()
	{
		base.StartCoroutine(this.StartWithFollowersA());
	}

	private IEnumerator StartWithFollowersA()
	{
		yield return null;
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.96f, 1.8f, true, false), this.agent, this.agent.agentName, string.Empty, this.agent);
				agent.agentInteractions.HireUnofficially(agent, this.agent);
				agent.canGoBetweenLevels = true;
				agent.inventory.DontPlayPickupSounds(true);
				agent.inventory.AddRandWeapon();
				agent.inventory.DontPlayPickupSounds(false);
				if (this.agent.statusEffects.hasTrait("MoneyAtLevelStart") || this.agent.statusEffects.hasTrait("MoneyAtLevelStart2"))
				{
					agent.AddMoneyAtPlayerStart();
				}
				if (this.agent.statusEffects.hasStatusEffect("Revenue"))
				{
					agent.AddRevenueAtPlayerStart();
				}
			}
			else
			{
				this.CallCmdStartWithFollowers();
			}
		}
		yield break;
	}

	public void StartWithFollowers2()
	{
		base.StartCoroutine(this.StartWithFollowers2A());
	}

	private IEnumerator StartWithFollowers2A()
	{
		yield return null;
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				for (int i = 0; i < 2; i++)
				{
					Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.96f, 1.8f, true, false), this.agent, this.agent.agentName, string.Empty, this.agent);
					agent.agentInteractions.HireUnofficially(agent, this.agent);
					agent.canGoBetweenLevels = true;
					agent.inventory.DontPlayPickupSounds(true);
					agent.inventory.AddRandWeapon();
					agent.inventory.DontPlayPickupSounds(false);
					if (agent.statusEffects.hasTrait("MoneyAtLevelStart") || agent.statusEffects.hasTrait("MoneyAtLevelStart2"))
					{
						agent.AddMoneyAtPlayerStart();
					}
					if (agent.statusEffects.hasStatusEffect("Revenue"))
					{
						agent.AddRevenueAtPlayerStart();
					}
				}
			}
			else
			{
				this.CallCmdStartWithFollowers2();
			}
		}
		yield break;
	}

	public void StartWithFollowersBodyguard()
	{
		base.StartCoroutine(this.StartWithFollowersBodyguardA());
	}

	private IEnumerator StartWithFollowersBodyguardA()
	{
		yield return null;
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.96f, 1.8f, true, false), this.agent, "Musician", string.Empty, this.agent);
				agent.agentInteractions.HireUnofficially(agent, this.agent);
				agent.canGoBetweenLevels = true;
				agent.inventory.DontPlayPickupSounds(true);
				agent.inventory.AddRandWeapon();
				agent.inventory.DontPlayPickupSounds(false);
				if (this.agent.statusEffects.hasTrait("MoneyAtLevelStart") || this.agent.statusEffects.hasTrait("MoneyAtLevelStart2"))
				{
					agent.AddMoneyAtPlayerStart();
				}
				if (this.agent.statusEffects.hasStatusEffect("Revenue"))
				{
					agent.AddRevenueAtPlayerStart();
				}
				agent.oma.bodyGuarded = true;
				agent.wontFlee = true;
				agent.SpawnNewMapMarker();
			}
			else
			{
				this.CallCmdStartWithFollowersBodyguard();
			}
		}
		yield break;
	}

	public void StartWithFollowersMech()
	{
		base.StartCoroutine(this.StartWithFollowersMechA());
	}

	private IEnumerator StartWithFollowersMechA()
	{
		yield return null;
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				Agent agent = this.gc.spawnerMain.SpawnAgent(this.gc.tileInfo.FindLocationNearLocation(this.agent.tr.position, this.agent, 0.96f, 1.8f, true, false), this.agent, "MechEmpty", string.Empty, this.agent);
				agent.SpawnNewMapMarker();
				agent.mechTiedToPlayer = this.agent.isPlayer;
				try
				{
					if (this.gc.sessionData.mechHealth[this.agent.isPlayer] != 0)
					{
						agent.health = (float)this.gc.sessionData.mechHealth[this.agent.isPlayer];
					}
				}
				catch
				{
				}
			}
			else
			{
				this.CallCmdStartWithFollowersMech();
			}
		}
		yield break;
	}

	[Command]
	public void CmdStartWithFollowers()
	{
		this.StartWithFollowers();
	}

	[Command]
	public void CmdStartWithFollowers2()
	{
		this.StartWithFollowers2();
	}

	[Command]
	public void CmdStartWithFollowersBodyguard()
	{
		this.StartWithFollowersBodyguard();
	}

	[Command]
	public void CmdStartWithFollowersMech()
	{
		this.StartWithFollowersMech();
	}

	public void BodyguardedDialogue(Agent bodyguardedAgent)
	{
		if (this.agent.localPlayer && this.gc.serverPlayer)
		{
			if (bodyguardedAgent.bodyguardedFilledNeed)
			{
				bodyguardedAgent.SayDialogue("InteractB");
			}
			else if (bodyguardedAgent.bodyguardedNeed != string.Empty)
			{
				bodyguardedAgent.SayDialogue("BodyguardedNeed" + bodyguardedAgent.bodyguardedNeed);
			}
			else
			{
				bodyguardedAgent.SayDialogue("InteractB");
			}
		}
		else if (this.gc.serverPlayer)
		{
			this.CallRpcBodyguardedDialogue(bodyguardedAgent.bodyguardedNeed);
		}
		else
		{
			this.CallCmdBodyguardedDialogue();
		}
	}

	[Command]
	public void CmdBodyguardedDialogue()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent = this.gc.agentList[i];
			if (agent.oma.bodyGuarded && agent.employer == this.agent)
			{
				this.BodyguardedDialogue(agent);
				break;
			}
		}
	}

	[ClientRpc]
	public void RpcBodyguardedDialogue(string bodyguardedNeed)
	{
		if (this.agent.statusEffects.hasTrait("Bodyguard") && this.agent.localPlayer)
		{
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.oma.bodyGuarded && agent.employer == this.agent)
				{
					if (bodyguardedNeed == string.Empty)
					{
						agent.SayDialogue("InteractB");
					}
					else if (bodyguardedNeed != string.Empty)
					{
						agent.SayDialogue("BodyguardedNeed" + bodyguardedNeed);
					}
					else
					{
						agent.SayDialogue("InteractB");
					}
					break;
				}
			}
		}
	}

	[Command]
	public void CmdRetrieveSyringes()
	{
		string[] array = new string[this.gc.syringeReferences.Count];
		string[] array2 = new string[this.gc.syringeReferences.Count];
		for (int i = 0; i < this.gc.syringeReferences.Count; i++)
		{
			array[i] = this.gc.syringeReferences[i].myColor;
			array2[i] = this.gc.syringeReferences[i].myEffect;
		}
		this.CallTargetRetrieveSyringes(base.connectionToClient, array, array2);
	}

	[TargetRpc]
	public void TargetRetrieveSyringes(NetworkConnection targetConnection, string[] colorArray, string[] effectArray)
	{
		if (this.gc.serverPlayer)
		{
			return;
		}
		for (int i = 0; i < colorArray.Length; i++)
		{
			SyringeReference syringeReference = new SyringeReference();
			syringeReference.myColor = colorArray[i];
			syringeReference.myEffect = effectArray[i];
			this.gc.syringeReferences.Add(syringeReference);
		}
	}

	[ClientRpc]
	public void RpcSetMindControlOpponent(NetworkInstanceId agentID)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			Debug.Log("RpcSetMindControlOpponent");
			GameObject gameObject = ClientScene.FindLocalObject(agentID);
			if (gameObject != null)
			{
				Agent component = gameObject.GetComponent<Agent>();
				if (component != null)
				{
					this.mindControlOpponent = component;
				}
			}
		}
	}

	[ClientRpc]
	public void RpcSetMindControlOpponentNull()
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			Debug.Log("RpcSetMindControlOpponentNull");
			this.mindControlOpponent = null;
		}
	}

	[ClientRpc]
	public void RpcCantPressGameplayButtons(bool cantPress, string myType)
	{
		if (this.agent.localPlayer)
		{
			if (cantPress)
			{
				this.agent.mainGUI.HideEverything();
				this.agent.worldSpaceGUI.HideEverything();
				this.agent.mainGUI.invInterface.HideTarget();
				this.gc.playerControl.SetCantPressGameplayButtons(myType, 1, this.agent.isPlayer - 1);
			}
			else
			{
				this.gc.playerControl.SetCantPressGameplayButtons(myType, 0, this.agent.isPlayer - 1);
			}
		}
	}

	[ClientRpc]
	public void RpcClearPlayerData(int playerColor)
	{
		this.gc.sessionData.ClearNormalData(playerColor);
	}

	public void SetBool(byte boolType, bool setting)
	{
		switch (boolType)
		{
		case 0:
			this.chargingSpecialLunge = setting;
			break;
		case 1:
			this.chargingSpecialCharge = setting;
			break;
		case 2:
			this.agent.tripped = setting;
			if (!this.agent.tripped && this.agent.localPlayer)
			{
				this.gc.playerControl.SetCantPressGameplayButtons("Trip", 0, this.agent.isPlayer - 1);
			}
			break;
		case 3:
			this.agent.fellInHole = setting;
			if (!this.agent.fellInHole)
			{
				if (this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
				{
					this.agent.playerIdentifier.SetActive(true);
				}
				this.agent.agentHitboxScript.shadowGO.SetActive(true);
				if (this.agent.lightReal != null)
				{
					this.agent.lightReal.gameObject.SetActive(true);
				}
			}
			break;
		case 4:
			this.agent.knockedOut = setting;
			break;
		}
	}

	[Command]
	public void CmdOpenQuestSheet()
	{
		this.gc.mainGUI.questSheetScript.clientsShowingQuestSheet++;
	}

	[Command]
	public void CmdCloseQuestSheet()
	{
		if (this.gc.mainGUI.questSheetScript.clientsShowingQuestSheet > 0)
		{
			this.gc.mainGUI.questSheetScript.clientsShowingQuestSheet--;
		}
	}

	[Command]
	public void CmdSetBool(byte boolType, bool setting)
	{
		this.SetBool(boolType, setting);
	}

	[ClientRpc]
	public void RpcSetBool(byte boolType, bool setting)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.SetBool(boolType, setting);
		}
	}

	public void SetString(byte stringType, string setting)
	{
		switch (stringType)
		{
		case 0:
			this.oma.skinColor = this.oma.convertColorToInt(setting);
			this.agent.agentHitboxScript.skinColorName = this.oma.convertIntToColor(this.oma.skinColor);
			if (this.agent.agentName == "Custom")
			{
				this.agent.customCharacterData.skinColorName = this.oma.convertIntToColor(this.oma.skinColor);
			}
			this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.skinColor), "Skin");
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 1:
			this.oma.hairColor = this.oma.convertColorToInt(setting);
			this.agent.agentHitboxScript.hairColorName = this.agent.oma.convertIntToColor(this.oma.hairColor);
			if (this.agent.agentName == "Custom")
			{
				this.agent.customCharacterData.hairColorName = this.agent.oma.convertIntToColor(this.oma.hairColor);
			}
			this.agent.agentHitboxScript.facialHairColorName = this.agent.oma.convertIntToColor(this.oma.hairColor);
			this.agent.agentHitboxScript.GetColorFromString(this.agent.oma.convertIntToColor(this.oma.hairColor), "Hair");
			this.agent.agentHitboxScript.facialHairColor = this.agent.agentHitboxScript.hairColor;
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 2:
			this.oma.hairType = this.oma.convertHairTypeToInt(setting);
			this.agent.agentHitboxScript.hairType = this.oma.convertIntToHairType(this.oma.hairType);
			if (this.agent.agentName == "Custom")
			{
				this.agent.customCharacterData.hairType = this.oma.convertIntToHairType(this.oma.hairType);
			}
			this.agent.agentHitboxScript.SetUsesNewHead();
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.objectSprite.spriteRendererDirty = true;
			this.agent.agentHitboxScript.SetCantShowHairUnderHeadPiece();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 3:
			this.oma.facialHairType = this.oma.convertFacialHairTypeToInt(setting);
			this.agent.agentHitboxScript.facialHairType = this.oma.convertIntToFacialHairType(this.oma.facialHairType);
			if (this.agent.agentName == "Custom")
			{
				this.agent.customCharacterData.facialHair = this.oma.convertIntToFacialHairType(this.oma.facialHairType);
			}
			this.agent.objectSprite.spriteRendererDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			if (this.oma.facialHairType == this.oma.convertFacialHairTypeToInt("None"))
			{
				this.agent.agentHitboxScript.facialHair.gameObject.SetActive(false);
				this.agent.agentHitboxScript.facialHairWB.gameObject.SetActive(false);
			}
			else
			{
				this.agent.agentHitboxScript.facialHair.gameObject.SetActive(true);
				this.agent.agentHitboxScript.facialHairWB.gameObject.SetActive(true);
			}
			break;
		case 4:
			this.oma.bodyColor = this.oma.convertColorToInt(setting);
			this.agent.customCharacterData.bodyColorName = this.oma.convertIntToColor(this.oma.bodyColor);
			this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.bodyColor), "Body");
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 5:
			this.oma.NetworkbodyType = setting;
			this.agent.customCharacterData.bodyType = this.oma.bodyType;
			this.agent.agentHitboxScript.SetupBodyStrings();
			this.agent.objectSprite.spriteRendererDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 6:
			this.oma.legsColor = this.oma.convertColorToInt(setting);
			this.agent.customCharacterData.legsColorName = this.oma.convertIntToColor(this.oma.legsColor);
			this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.legsColor), "Legs");
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 7:
			this.oma.eyesType = this.oma.convertEyesTypeToInt(setting);
			this.agent.customCharacterData.eyesType = this.oma.convertIntToEyesType(this.oma.eyesType);
			this.agent.agentHitboxScript.SetupBodyStrings();
			this.agent.objectSprite.spriteRendererDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 8:
			this.oma.eyesColor = this.oma.convertColorToInt(setting);
			this.agent.customCharacterData.eyesColorName = this.oma.convertIntToColor(this.oma.eyesColor);
			this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.eyesColor), "Eyes");
			this.agent.objectSprite.agentColorDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 9:
			this.agent.oma.startingHeadPiece = this.agent.oma.convertArmorHeadToInt(setting);
			this.agent.customCharacterData.startingHeadPiece = this.oma.convertIntToArmorHead(this.oma.startingHeadPiece);
			this.agent.inventory.AddStartingHeadPiece(this.oma.convertIntToArmorHead(this.oma.startingHeadPiece));
			this.agent.objectSprite.spriteRendererDirty = true;
			this.agent.agentHitboxScript.MustRefresh();
			this.agent.agentHitboxScript.UpdateAnim();
			break;
		case 10:
			this.oma.NetworkrealName = setting;
			this.agent.customCharacterData.characterName = this.oma.realName;
			this.agent.agentRealName = this.oma.realName;
			if (this.agent.isPlayer == 0 && !this.agent.isDummy)
			{
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					if (this.gc.playerAgentList[i].customCharacterData.characterName == this.agent.customCharacterData.characterName)
					{
						this.SetCustomAgentData(this.gc.playerAgentList[i]);
						break;
					}
				}
			}
			else if (this.agent.isPlayer != 0 && !this.agent.isDummy)
			{
				if (this.agent.inventory.equippedSpecialAbility != null)
				{
					this.agent.customCharacterData.specialAbility = this.agent.inventory.equippedSpecialAbility.invItemName;
				}
				this.agent.customCharacterData.bigQuest = this.agent.bigQuest;
				this.agent.customCharacterData.strength = this.agent.strengthStatMod;
				this.agent.customCharacterData.endurance = this.agent.enduranceStatMod;
				this.agent.customCharacterData.accuracy = this.agent.accuracyStatMod;
				this.agent.customCharacterData.speed = this.agent.speedStatMod;
				foreach (Trait trait in this.agent.statusEffects.TraitList)
				{
					if (!this.agent.customCharacterData.traits.Contains(trait.traitName))
					{
						this.agent.customCharacterData.traits.Add(trait.traitName);
					}
				}
			}
			break;
		}
	}

	public void SetCustomAgentData(Agent otherAgent)
	{
		this.agent.customCharacterData = otherAgent.customCharacterData;
		this.agent.agentRealName = this.agent.customCharacterData.characterName;
		this.agent.SetStrength(this.agent.customCharacterData.strength);
		this.agent.SetEndurance(this.agent.customCharacterData.endurance);
		this.agent.SetAccuracy(this.agent.customCharacterData.accuracy);
		this.agent.SetSpeed(this.agent.customCharacterData.speed);
		if (this.agent.customCharacterData.specialAbility != string.Empty && this.agent.customCharacterData.specialAbility != null)
		{
			this.agent.statusEffects.GiveSpecialAbility(this.agent.customCharacterData.specialAbility);
		}
		foreach (string text in this.agent.customCharacterData.traits)
		{
			this.agent.statusEffects.AddTrait(text);
		}
	}

	[Command]
	public void CmdSetString(byte stringType, string setting)
	{
		this.SetString(stringType, setting);
		this.CallRpcSetString(stringType, setting);
	}

	[ClientRpc]
	public void RpcSetString(byte stringType, string setting)
	{
		if (!this.gc.serverPlayer && !this.agent.localPlayer)
		{
			this.SetString(stringType, setting);
		}
	}

	[ClientRpc]
	public void RpcDisconnectNotify(string playerUniqueID)
	{
		if (this.gc.playerAgent.playerUniqueID == playerUniqueID)
		{
			Debug.Log("RpcDisconnectNotify Called: " + playerUniqueID);
		}
		if (this.gc.playerAgent.playerUniqueID == playerUniqueID && !this.gc.serverPlayer)
		{
			Debug.Log("Disconnect Notification: " + playerUniqueID);
			if (this.gc.sessionDataBig.quitToMainMenuReason == string.Empty || this.gc.sessionDataBig.quitToMainMenuReason == "Disconnect")
			{
				Debug.Log("Sending back Reconnect notification");
				this.CallCmdDontDisconnectMe(playerUniqueID);
			}
		}
	}

	[ClientRpc]
	public void RpcDisconnectNotify2(string playerUniqueID)
	{
		if (this.gc.playerAgent.playerUniqueID == playerUniqueID)
		{
			Debug.Log("RpcDisconnectNotify2 Called: " + playerUniqueID);
		}
		if (this.gc.playerAgent.playerUniqueID == playerUniqueID && !this.gc.serverPlayer)
		{
			Debug.Log("Disconnect Notification 2: " + playerUniqueID);
			if (this.gc.sessionDataBig.quitToMainMenuReason == string.Empty || this.gc.sessionDataBig.quitToMainMenuReason == "Disconnect")
			{
				Debug.Log("Sending back Reconnect notification (2)");
				this.CallCmdDontDisconnectMe(playerUniqueID);
			}
		}
	}

	[Command]
	public void CmdDontDisconnectMe(string playerUniqueID)
	{
		Debug.Log("Received DontDisconnect: " + playerUniqueID);
		if (this.gc.networkManagerExtra.disconnectingIDs.Contains(playerUniqueID) && !this.gc.networkManagerExtra.dontDisconnectIDs.Contains(playerUniqueID))
		{
			this.gc.networkManagerExtra.dontDisconnectIDs.Add(playerUniqueID);
		}
	}

	[ClientRpc]
	public void RpcSuccessfulReconnect(string playerUniqueID, int methodUsed)
	{
		if (this.gc.playerAgent.playerUniqueID == playerUniqueID)
		{
			Debug.Log(string.Concat(new object[] { "RpcSuccessfulReconnect Called: ", playerUniqueID, " - ", methodUsed }));
		}
		if (this.gc.playerAgent.playerUniqueID == playerUniqueID && !this.gc.serverPlayer)
		{
			bool flag = true;
			if (this.gc.chatLog.scrollBar.value != 0f && this.gc.chatLog.scrollBarGo.activeSelf)
			{
				flag = false;
			}
			string chatPlayerColor = this.GetChatPlayerColor(this.agent.playerColor);
			string text = "<color=red>Code #" + methodUsed + ": If you see this message, does your game get 'weird' in any way?  Let Matt know in the feedback form.</color> ";
			this.gc.audioHandler.PlayMust(this.gc.playerAgent, "ChatMessage");
			this.gc.chatLog.AddChatlogText(text, flag);
		}
	}

	[ClientRpc]
	public void RpcServerQuit()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.loadLevel.QuitToMainMenu("ServerQuit");
		}
	}

	public void CheckTimeSinceLastPing()
	{
		Debug.Log(string.Concat(new object[]
		{
			"CheckTimeSinceLastPing ",
			this.agent,
			" - ",
			this.agent.playerColor,
			" - ",
			this.agent.playerUniqueID
		}));
		this.gc.networkManagerExtra.timeSinceLastPing[this.agent.playerColor - 1] = 0f;
		base.StartCoroutine(this.CheckTimeSinceLastPing2());
	}

	private IEnumerator CheckTimeSinceLastPing2()
	{
		int i = this.agent.playerColor - 1;
		while (this.gc.networkManagerExtra.timeSinceLastPing[i] < (float)this.timeLimitForPing && this.gc.networkManagerExtra.timeSinceLastPing[i] >= 0f)
		{
			if (this.gc.loadComplete && !this.gc.networkManagerExtra.waitingForClientsToExitLevel && !this.gc.loadLevel.restartingGame && !this.gc.loadLevel.switchingLevel)
			{
				List<float> timeSinceLastPing;
				int num;
				(timeSinceLastPing = this.gc.networkManagerExtra.timeSinceLastPing)[num = i] = timeSinceLastPing[num] + Time.deltaTime;
			}
			yield return null;
		}
		if (this.gc.networkManagerExtra.timeSinceLastPing[i] >= 0f)
		{
			try
			{
				Debug.Log(string.Concat(new object[]
				{
					this.agent,
					" - ",
					i,
					" - ",
					this.agent.playerUniqueID,
					" - ",
					this.agent.isPlayer,
					" - ",
					this.agent.playerColor,
					" - ",
					this.agent.localPlayer,
					" - ",
					this.gc.networkManagerExtra.agentList[i],
					" - Too long since last ping, disconnecting"
				}));
			}
			catch
			{
				Debug.Log(string.Concat(new object[]
				{
					this.agent,
					" - ",
					i,
					" - ",
					this.agent.playerUniqueID,
					" - ",
					this.agent.isPlayer,
					" - ",
					this.agent.playerColor,
					" - ",
					this.agent.localPlayer,
					" -  - Too long since last ping, disconnecting"
				}));
			}
			if (this.agent != this.gc.playerAgent && this.agent.name != "Playerr" && this.agent.isPlayer != 1 && !this.agent.localPlayer)
			{
				this.agent.clientQuitting = true;
			}
			for (int j = 0; j < this.gc.networkManagerExtra.agentListSolid.Count; j++)
			{
				if (this.agent == this.gc.networkManagerExtra.agentListSolid[j])
				{
					this.gc.networkManagerExtra.DisconnectReal(j);
				}
			}
		}
		else
		{
			this.gc.networkManagerExtra.timeSinceLastPing[i] = -1f;
		}
		yield break;
	}

	[Command]
	public void CmdPingServer()
	{
		if (this.agent.playerColor != 0)
		{
			this.gc.networkManagerExtra.timeSinceLastPing[this.agent.playerColor - 1] = 0f;
		}
		this.timeLimitForPing = 20;
	}

	public void PingServerRegularly()
	{
		base.StartCoroutine(this.PingServerRegularly2());
	}

	private IEnumerator PingServerRegularly2()
	{
		float myPingTime = 0f;
		for (;;)
		{
			myPingTime += Time.deltaTime;
			if (myPingTime >= 5f)
			{
				this.gc.playerAgent.objectMult.CallCmdPingServer();
				myPingTime = 0f;
			}
			yield return null;
		}
		yield break;
	}

	[ClientRpc]
	public void RpcStartEndingCinematic()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.ending.enabled = true;
			this.gc.ending.StartCinematics(this.agent);
		}
	}

	[ClientRpc]
	public void RpcStartEndingCinematic2()
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.ending.enabled = true;
			this.gc.ending.StartCinematics2(this.agent);
		}
	}

	[Command]
	public void CmdSetMayorTurnover(string myTurnover)
	{
		this.gc.ending.SetMayorTurnover(myTurnover);
	}

	[ClientRpc]
	public void RpcDoOnStartHost()
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcDoOnStartHost ",
			this.gc.serverPlayer,
			" - ",
			this.agent.localPlayer
		}));
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.DoOnStartHost2());
		}
	}

	private IEnumerator DoOnStartHost2()
	{
		while (this.agent.agentName == string.Empty || this.agent.agentName == null)
		{
			yield return null;
		}
		Debug.Log(string.Concat(new object[]
		{
			"DoOnStartHost2 ",
			this.gc.serverPlayer,
			" - ",
			this.agent.localPlayer
		}));
		yield return null;
		if (!this.agent.didStartReal)
		{
			this.agent.RecycleAwake();
			this.agent.RecycleStart();
		}
		yield break;
	}

	[ClientRpc]
	public void RpcDoOnStartClient(Vector3 spawnPosition)
	{
		Debug.Log(string.Concat(new object[]
		{
			"RpcDoOnStartClient ",
			this.agent,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.localPlayer,
			" - ",
			this.agent.agentName
		}));
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.DoOnStartClient2(spawnPosition));
		}
	}

	private IEnumerator DoOnStartClient2(Vector3 spawnPosition)
	{
		while (this.agent.agentName == string.Empty || this.agent.agentName == null)
		{
			yield return null;
		}
		Debug.Log(string.Concat(new object[]
		{
			"DoOnStartClient2 ",
			this.agent,
			" - ",
			this.agent.agentName,
			" - ",
			this.gc.serverPlayer,
			" - ",
			this.agent.localPlayer
		}));
		yield return null;
		if (!this.agent.didStartReal)
		{
			this.agent.transform.position = spawnPosition;
			this.agent.RecycleAwake();
			if (this.agent.localPlayer)
			{
				this.agent.objectMultAgent.OnStartLocalPlayer();
			}
			this.agent.RecycleStart();
		}
		yield break;
	}

	public void SetRelPlayer(int myPlayerNum, int myRel)
	{
		if (myPlayerNum == 2)
		{
			this.oma.relPlayer2 = myRel;
			this.didSetRelPlayer2 = true;
		}
		if (myPlayerNum == 3)
		{
			this.oma.relPlayer3 = myRel;
			this.didSetRelPlayer3 = true;
		}
		if (myPlayerNum == 4)
		{
			this.oma.relPlayer4 = myRel;
			this.didSetRelPlayer4 = true;
		}
	}

	public void UpdateObjectMult()
	{
		if (this.gc.multiplayerMode)
		{
			if (this.isAgent)
			{
				if (this.agent.isDummy)
				{
					return;
				}
				if ((this.gc.serverPlayer && (this.agent.isPlayer == 0 || this.agent.localPlayer)) || (!this.gc.serverPlayer && this.agent.localPlayer))
				{
					if (this.chargingSpecialLunge != this.previousChargingSpecialLunge)
					{
						this.previousChargingSpecialLunge = this.chargingSpecialLunge;
						if (this.gc.serverPlayer)
						{
							this.CallRpcSetBool(0, this.chargingSpecialLunge);
						}
						else
						{
							this.CallCmdSetBool(0, this.chargingSpecialLunge);
						}
					}
					if (this.chargingSpecialCharge != this.previousChargingSpecialCharge)
					{
						this.previousChargingSpecialCharge = this.chargingSpecialCharge;
						if (this.gc.serverPlayer)
						{
							this.CallRpcSetBool(1, this.chargingSpecialCharge);
						}
						else
						{
							this.CallCmdSetBool(1, this.chargingSpecialCharge);
						}
					}
					if (this.agent.Tripped() != this.previousTripped)
					{
						this.previousTripped = this.agent.tripped;
						if (this.gc.serverPlayer)
						{
							this.CallRpcSetBool(2, this.agent.tripped);
						}
						else
						{
							this.CallCmdSetBool(2, this.agent.tripped);
						}
					}
					if (this.agent.FellInHole() != this.previousFellInHole)
					{
						this.previousFellInHole = this.agent.FellInHole();
						if (this.gc.serverPlayer)
						{
							this.CallRpcSetBool(3, this.agent.FellInHole());
						}
						else
						{
							this.CallCmdSetBool(3, this.agent.FellInHole());
						}
					}
					if (this.agent.KnockedOut() != this.previousKnockedOut)
					{
						this.previousKnockedOut = this.agent.knockedOut;
						if (this.gc.serverPlayer)
						{
							this.CallRpcSetBool(4, this.agent.knockedOut);
						}
						else
						{
							this.CallCmdSetBool(4, this.agent.knockedOut);
						}
						this.agent.agentHitboxScript.wholeBodyMode = 0;
						this.agent.agentHitboxScript.SetWBSprites();
					}
					if (this.agent.agentHitboxScript.skinColorName != this.oma.convertIntToColor(this.oma.skinColor) && this.agent.agentHitboxScript.skinColorName != string.Empty)
					{
						this.oma.skinColor = this.oma.convertColorToInt(this.agent.agentHitboxScript.skinColorName);
						if (!this.gc.serverPlayer)
						{
							this.CallCmdSetString(0, this.oma.convertIntToColor(this.oma.skinColor));
						}
					}
					if (this.agent.agentHitboxScript.hairColorName != this.agent.oma.convertIntToColor(this.oma.hairColor) && this.agent.agentHitboxScript.hairColorName != string.Empty)
					{
						this.oma.hairColor = this.agent.oma.convertColorToInt(this.agent.agentHitboxScript.hairColorName);
						if (!this.gc.serverPlayer)
						{
							this.CallCmdSetString(1, this.agent.oma.convertIntToColor(this.oma.hairColor));
						}
					}
					if (this.agent.agentHitboxScript.hairType != this.oma.convertIntToHairType(this.oma.hairType) && this.agent.agentHitboxScript.hairType != string.Empty)
					{
						this.oma.hairType = this.oma.convertHairTypeToInt(this.agent.agentHitboxScript.hairType);
						if (!this.gc.serverPlayer)
						{
							this.CallCmdSetString(2, this.oma.convertIntToHairType(this.oma.hairType));
						}
					}
					if (this.agent.agentHitboxScript.facialHairType != this.oma.convertIntToFacialHairType(this.oma.facialHairType) && this.agent.agentHitboxScript.facialHairType != string.Empty)
					{
						this.oma.facialHairType = this.oma.convertFacialHairTypeToInt(this.agent.agentHitboxScript.facialHairType);
						if (!this.gc.serverPlayer)
						{
							this.CallCmdSetString(3, this.oma.convertIntToFacialHairType(this.oma.facialHairType));
						}
					}
					if (this.agent.agentName == "Custom")
					{
						if (this.agent.customCharacterData.bodyColorName != this.oma.convertIntToColor(this.oma.bodyColor) && this.agent.customCharacterData.bodyColorName != string.Empty)
						{
							this.oma.bodyColor = this.oma.convertColorToInt(this.agent.customCharacterData.bodyColorName);
							if (!this.gc.serverPlayer)
							{
								this.CallCmdSetString(4, this.oma.convertIntToColor(this.oma.bodyColor));
							}
						}
						if (this.agent.customCharacterData.bodyType != this.oma.bodyType && this.agent.customCharacterData.bodyType != string.Empty)
						{
							this.oma.NetworkbodyType = this.agent.customCharacterData.bodyType;
							if (!this.gc.serverPlayer)
							{
								this.CallCmdSetString(5, this.oma.bodyType);
							}
						}
						if (this.agent.customCharacterData.legsColorName != this.oma.convertIntToColor(this.oma.legsColor) && this.agent.customCharacterData.legsColorName != string.Empty)
						{
							this.oma.legsColor = this.oma.convertColorToInt(this.agent.customCharacterData.legsColorName);
							if (!this.gc.serverPlayer)
							{
								this.CallCmdSetString(6, this.oma.convertIntToColor(this.oma.legsColor));
							}
						}
						if (this.agent.customCharacterData.eyesType != this.oma.convertIntToEyesType(this.oma.eyesType) && this.agent.customCharacterData.eyesType != string.Empty)
						{
							this.oma.eyesType = this.oma.convertEyesTypeToInt(this.agent.customCharacterData.eyesType);
							if (!this.gc.serverPlayer)
							{
								this.CallCmdSetString(7, this.oma.convertIntToEyesType(this.oma.eyesType));
							}
						}
						if (this.agent.customCharacterData.eyesColorName != this.oma.convertIntToColor(this.oma.eyesColor) && this.agent.customCharacterData.eyesColorName != string.Empty)
						{
							this.oma.eyesColor = this.oma.convertColorToInt(this.agent.customCharacterData.eyesColorName);
							if (!this.gc.serverPlayer)
							{
								this.CallCmdSetString(8, this.oma.convertIntToColor(this.oma.eyesColor));
							}
						}
						if (this.agent.customCharacterData.startingHeadPiece != this.oma.convertIntToArmorHead(this.agent.oma.startingHeadPiece))
						{
							this.agent.oma.startingHeadPiece = this.oma.convertArmorHeadToInt(this.agent.customCharacterData.startingHeadPiece);
							if (!this.gc.serverPlayer)
							{
								this.CallCmdSetString(9, this.oma.convertIntToArmorHead(this.agent.oma.startingHeadPiece));
							}
						}
						if (this.agent.customCharacterData.characterName != this.oma.realName && this.agent.customCharacterData.characterName != string.Empty)
						{
							this.oma.NetworkrealName = this.agent.customCharacterData.characterName;
							if (!this.gc.serverPlayer)
							{
								this.CallCmdSetString(10, this.oma.realName);
							}
						}
					}
					else if (this.agent.shapeShifter && this.agent.agentHitboxScript.headPieceType != this.oma.convertIntToArmorHead(this.agent.oma.startingHeadPiece))
					{
						this.oma.startingHeadPiece = this.oma.convertArmorHeadToInt(this.agent.agentHitboxScript.headPieceType);
						if (!this.gc.serverPlayer)
						{
							this.CallCmdSetString(9, this.oma.convertIntToArmorHead(this.agent.oma.startingHeadPiece));
						}
					}
				}
				if (this.gc.serverPlayer)
				{
					if (this.oma.ownerID != this.agent.ownerID)
					{
						this.oma.ownerID = this.agent.ownerID;
					}
					if (this.oma.frozen != this.agent.frozen)
					{
						this.oma.frozen = this.agent.frozen;
					}
					if (this.oma.ghost != this.agent.ghost)
					{
						this.oma.ghost = this.agent.ghost;
					}
					if (this.oma.job != (int)this.agent.jobCode)
					{
						this.oma.job = (int)this.agent.jobCode;
					}
					if (this.oma.burnt != this.agent.objectSprite.burnt)
					{
						this.oma.burnt = this.agent.objectSprite.burnt;
					}
					if (this.oma.shrunk != this.agent.shrunk)
					{
						this.oma.shrunk = this.agent.shrunk;
					}
					float num = 1.5f;
					if (this.agent.isPlayer == 0)
					{
						bool flag = false;
						if (this.agent.oma.mindControlled && !this.agent.mindControlAgent.localPlayer)
						{
							flag = true;
							if (!this.clientHasControl && !this.givingClientControl)
							{
								this.giveClientControlCoroutine = base.StartCoroutine(base.GiveClientControl(this.agent.mindControlAgent));
							}
						}
						if (this.agent.opponent != null && !flag)
						{
							Agent agent = null;
							if (this.agent.opponent.oma.mindControlled && this.agent.opponent.mindControlAgent != null && !this.agent.opponent.mindControlAgent.localPlayer)
							{
								agent = this.agent.opponent;
							}
							if (!this.agent.opponent.localPlayer && (this.agent.opponent.isPlayer != 0 || agent != null) && this.agent.inventory.equippedWeapon.itemType == "WeaponMelee" && !this.agent.combat.onSearch && !this.agent.opponent.invisible)
							{
								if (this.agent.opponent.isPlayer == 0)
								{
									this.agent.oma.combatMeleeOpponentNum = -1;
								}
								else
								{
									this.agent.oma.combatMeleeOpponentNum = this.agent.opponent.playerColor;
								}
								if (!this.clientHasControl && !this.givingClientControl && (this.agent.mostRecentGoalCode == goalType.Battle || (this.agent.dead && this.agent.deadTime < num)))
								{
									if (agent != null)
									{
										this.CallRpcSetMindControlOpponent(agent.objectNetID);
										this.mindControlOpponent = agent;
										this.giveClientControlCoroutine = base.StartCoroutine(base.GiveClientControl(agent.mindControlAgent));
									}
									else
									{
										this.giveClientControlCoroutine = base.StartCoroutine(base.GiveClientControl(this.agent.opponent));
									}
								}
								else if (this.clientHasControl && this.agent.mostRecentGoalCode != goalType.Battle && (!this.agent.dead || this.agent.deadTime >= num))
								{
									if (this.mindControlOpponent != null)
									{
										this.CallRpcSetMindControlOpponentNull();
										this.mindControlOpponent = null;
									}
									base.StopGiveClientControl(false);
								}
								else if (this.agent.dead && this.agent.deadTime >= num && this.clientHasControl)
								{
									if (this.mindControlOpponent != null)
									{
										this.CallRpcSetMindControlOpponentNull();
										this.mindControlOpponent = null;
									}
									base.StopGiveClientControl(false);
								}
							}
							else if (this.agent.oma.combatMeleeOpponentNum != 0 && (!this.agent.dead || this.agent.deadTime >= num))
							{
								this.agent.oma.combatMeleeOpponentNum = 0;
								if (this.clientHasControl)
								{
									if (this.mindControlOpponent != null)
									{
										this.CallRpcSetMindControlOpponentNull();
										this.mindControlOpponent = null;
									}
									base.StopGiveClientControl(false);
								}
							}
						}
						else if (this.agent.oma.combatMeleeOpponentNum != 0 && (!this.agent.dead || this.agent.deadTime >= num) && !flag)
						{
							this.agent.oma.combatMeleeOpponentNum = 0;
							if (this.clientHasControl)
							{
								if (this.mindControlOpponent != null)
								{
									this.CallRpcSetMindControlOpponentNull();
									this.mindControlOpponent = null;
								}
								base.StopGiveClientControl(false);
							}
						}
						if (this.agent.dead && this.agent.deadTime >= num && this.clientHasControl)
						{
							if (this.mindControlOpponent != null)
							{
								this.CallRpcSetMindControlOpponentNull();
								this.mindControlOpponent = null;
							}
							base.StopGiveClientControl(false);
						}
						if (this.agent.finalDestPosition != this.agent.previousFinalDestPosition)
						{
						}
					}
					else if (this.destroyingWallsEndOfFrame)
					{
						this.timeDestroyingWallsEndOfFrame += 1f;
					}
				}
				else
				{
					if (this.agent.oma.mindControlled && this.agent.mindControlAgent == this.gc.playerAgent)
					{
						TileData tileData = this.gc.tileInfo.GetTileData(this.agent.tr.position);
						bool flag2 = true;
						if (!this.agent.dead)
						{
							if (tileData.wallMaterial == wallMaterialType.None || tileData.destroyedWall)
							{
								this.agent.networkTransform.enabled = false;
							}
							else
							{
								flag2 = false;
							}
						}
						if (flag2)
						{
							this.gc.playerAgent.objectMultPlayfield.CallCmdSetMultPosAndAngle(this.agent.objectNetID, this.agent.curPosLateUpdate, this.agent.movement.mostRecentTargetRot);
						}
						this.agent.agentCollider.enabled = true;
					}
					if (this.gc.playerAgent != null && this.gc.loadComplete)
					{
						if (this.agent.oma.combatMeleeOpponentNum == this.gc.playerAgent.playerColor)
						{
							if (!this.agent.oma.mindControlled)
							{
								this.agent.SetOpponent(this.gc.playerAgent);
								this.agent.combat.ClientMelee();
								if (this.agent.combat.clientBattle)
								{
									this.agent.agentCollider.enabled = true;
								}
							}
						}
						else if (this.agent.opponent == this.gc.playerAgent)
						{
							this.agent.SetOpponent(null);
							this.agent.agentCollider.enabled = false;
						}
						else if (this.mindControlOpponent != null)
						{
							this.agent.SetOpponent(this.mindControlOpponent);
							this.agent.combat.ClientMelee();
							if (this.agent.combat.clientBattle)
							{
								this.agent.agentCollider.enabled = true;
							}
						}
					}
					if (this.oma.networkTransformOff != this.oma.previousNetworkTransformOff && this.gc.loadComplete && this.agent.isPlayer == 0)
					{
						TileData tileData2 = this.gc.tileInfo.GetTileData(this.agent.tr.position);
						if (tileData2.wallMaterial == wallMaterialType.None || tileData2.destroyedWall || !this.oma.networkTransformOff)
						{
							this.oma.previousNetworkTransformOff = this.oma.networkTransformOff;
							this.agent.networkTransform.enabled = !this.oma.networkTransformOff;
						}
					}
				}
				if (this.gc.serverPlayer || !this.agent.localPlayer)
				{
					if (this.oma.ghost != this.oma.previousGhost)
					{
						this.oma.previousGhost = this.oma.ghost;
						this.agent.ghost = this.oma.ghost;
						if (this.oma.ghost)
						{
							this.agent.go.layer = 17;
						}
						else
						{
							this.agent.go.layer = 20;
						}
					}
					if (this.oma.ghost && this.agent.go.layer != 17)
					{
						this.agent.go.layer = 17;
					}
					if ((float)this.oma.healthMax != this.oma.previousHealthMax && !this.gc.loadComplete && !this.gc.serverPlayer && !this.agent.killerRobot && !this.agent.statusEffects.hasTrait("ActualGiant"))
					{
						this.oma.previousHealthMax = (float)this.oma.healthMax;
						this.agent.healthMax = (float)this.oma.healthMax;
						if (this.agent.agentHealthBar != null)
						{
							this.agent.agentHealthBar.ChangeHealth();
						}
					}
					if ((float)this.currentHealth != this.previousHealth && (!this.gc.loadComplete || this.agent.isPlayer != 0) && !this.gc.serverPlayer)
					{
						this.previousHealth = (float)this.currentHealth;
						this.agent.health = (float)this.currentHealth;
						if (this.agent.agentHealthBar != null)
						{
							this.agent.agentHealthBar.ChangeHealth();
						}
					}
					if (this.agent.health != this.previousHealth)
					{
						if (this.gc.serverPlayer)
						{
							this.agent.currentHealth = (int)this.agent.health;
						}
						this.previousHealth = this.agent.health;
						if (this.agent.agentHealthBar != null)
						{
							this.agent.agentHealthBar.ChangeHealth();
						}
						if (this.agent.localPlayer || (this.gc.serverPlayer && this.agent.isPlayer == 0))
						{
							this.ChangePlayerHealthBar();
						}
					}
					if (!this.gc.loadComplete && this.oma.secretShapeShifter && !this.agent.secretShapeShifter)
					{
						this.agent.secretShapeShifter = true;
						this.agent.agentHitboxScript.GetColorFromString("Red", "Eyes");
					}
					if (this.agent.onCamera || this.gc.serverPlayer)
					{
						if (!this.gc.serverPlayer && this.oma.hidden != this.previousHidden)
						{
							this.previousHidden = this.oma.hidden;
							if (this.oma.hidden)
							{
								this.agent.SetInvisible(true);
								if (this.agent.lightReal != null && this.agent.isPlayer == 0)
								{
									this.agent.lightReal.gameObject.SetActive(false);
								}
							}
							else
							{
								this.agent.statusEffects.BecomeNotHidden();
							}
						}
						if (this.oma.frozen != this.oma.previousFrozen)
						{
							this.oma.previousFrozen = this.oma.frozen;
							this.agent.frozen = this.oma.frozen;
							if (this.oma.frozen)
							{
								this.agent.objectSprite.frozen = true;
							}
							else
							{
								this.agent.objectSprite.frozen = false;
								this.agent.objectSprite.SetRenderer("Off");
							}
							this.agent.objectSprite.agentColorDirty = true;
						}
						if (this.oma.burnt != this.oma.previousBurnt)
						{
							this.oma.previousBurnt = this.oma.burnt;
							this.agent.objectSprite.burnt = this.oma.burnt;
							this.agent.objectSprite.agentColorDirty = true;
						}
						if (this.oma.shrunk != this.oma.previousShrunk)
						{
							this.oma.previousShrunk = this.oma.shrunk;
							this.agent.shrunk = this.oma.shrunk;
						}
						if (this.oma.diminutive != this.oma.previousDiminutive)
						{
							this.oma.previousDiminutive = this.oma.diminutive;
							this.agent.diminutive = this.oma.diminutive;
							if (this.agent.diminutive)
							{
								this.agent.agentSpriteTransform.localScale = new Vector3(0.666666f, 0.666666f, this.agent.agentSpriteTransform.localScale.z);
							}
							else
							{
								this.agent.agentSpriteTransform.localScale = Vector3.one;
							}
						}
						if (this.oma.shirtless != this.oma.previousShirtless)
						{
							this.oma.previousShirtless = this.oma.shirtless;
							this.agent.shirtless = this.oma.shirtless;
						}
						if (this.oma.pantsless != this.oma.previousPantsless)
						{
							this.oma.previousPantsless = this.oma.pantsless;
							this.agent.pantsless = this.oma.pantsless;
						}
					}
					if (this.gc.serverPlayer)
					{
						if (this.oma.prisoner != this.agent.prisoner)
						{
							this.oma.prisoner = this.agent.prisoner;
						}
					}
					else if (!this.gc.serverPlayer)
					{
						if (this.oma.job != (int)this.oma.previousJob)
						{
							this.oma.previousJob = (jobType)this.oma.job;
							this.agent.job = this.agent.GetCodeFromJob(this.oma.job);
							this.agent.jobCode = this.agent.GetJobCode(this.agent.job);
						}
						if (this.oma.prisoner != this.oma.previousPrisoner)
						{
							this.oma.previousPrisoner = this.oma.prisoner;
							this.agent.prisoner = this.oma.prisoner;
						}
						if (this.agent.mostRecentGoalByte != this.agent.previousMostRecentGoalByte)
						{
							if (this.agent.previousMostRecentGoalByte == 4 || this.agent.previousMostRecentGoalByte == 8)
							{
								this.agent.brainUpdate.CancelSearchStaticStateIndicator();
							}
							this.agent.previousMostRecentGoalByte = this.agent.mostRecentGoalByte;
							this.agent.brainUpdate.RetrieveMostRecentGoalByte();
						}
					}
				}
			}
			if (!this.gc.serverPlayer && this.isAgent && this.gc.loadCompleteEarly)
			{
				if (!this.agent.localPlayer && (!this.gc.clientControlling || this.agent.playerColor != 0))
				{
					if (this.agent.inventory.equippedWeapon.invItemName != this.oma.equippedWeapon && this.oma.equippedWeapon != string.Empty && this.oma.equippedWeapon != null)
					{
						this.EquipItem2(this.oma.equippedWeapon, null, string.Empty, NetworkInstanceId.Invalid, false);
					}
					string text = this.oma.convertIntToSpecialAbility(this.oma.equippedSpecialAbility);
					if (text != string.Empty && text != null)
					{
						if (this.agent.inventory.equippedSpecialAbility == null)
						{
							this.agent.statusEffects.GiveSpecialAbility(text);
						}
						else if (this.agent.inventory.equippedSpecialAbility.invItemName != text)
						{
							this.agent.statusEffects.GiveSpecialAbility(text);
						}
					}
					if (this.agent.inventory.equippedArmor == null)
					{
						string text2 = this.oma.convertIntToArmor(this.oma.equippedArmor);
						if (text2 != string.Empty && text2 != null)
						{
							this.EquipItem2(text2, null, string.Empty, NetworkInstanceId.Invalid, false);
						}
					}
					else
					{
						string text3 = this.oma.convertIntToArmor(this.oma.equippedArmor);
						if (text3 == string.Empty || text3 == null)
						{
							this.agent.inventory.UnequipArmor();
						}
						else if (this.agent.inventory.equippedArmor.invItemName != text3 && text3 != string.Empty && text3 != null)
						{
							this.EquipItem2(text3, null, string.Empty, NetworkInstanceId.Invalid, false);
						}
					}
					if (this.agent.inventory.equippedArmorHead == null)
					{
						string text4 = this.oma.convertIntToArmorHead(this.oma.equippedArmorHead);
						if (text4 != string.Empty && text4 != null)
						{
							this.EquipItem2(text4, null, string.Empty, NetworkInstanceId.Invalid, false);
						}
					}
					else
					{
						string text5 = this.oma.convertIntToArmorHead(this.oma.equippedArmorHead);
						if (text5 == string.Empty || text5 == null)
						{
							if (!this.agent.inventory.justEquippedSlaveHelmet)
							{
								this.agent.inventory.UnequipArmorHead();
							}
						}
						else if (this.agent.inventory.equippedArmorHead.invItemName != text5 && text5 != string.Empty && text5 != null)
						{
							this.EquipItem2(text5, null, string.Empty, NetworkInstanceId.Invalid, false);
						}
					}
					if (this.oma.opponentID != this.oma.previousOpponentID)
					{
						this.oma.previousOpponentID = this.oma.opponentID;
						if (this.oma.opponentID == NetworkInstanceId.Invalid)
						{
							this.agent.SetOpponent(null);
						}
						else
						{
							GameObject gameObject = ClientScene.FindLocalObject(this.oma.opponentID);
							if (gameObject != null)
							{
								this.agent.SetOpponent(gameObject.GetComponent<Agent>());
							}
							else
							{
								this.agent.SetOpponent(null);
							}
						}
					}
					if (this.oma.employerID != this.oma.previousEmployerID)
					{
						this.oma.previousEmployerID = this.oma.employerID;
						if (this.oma.employerID == NetworkInstanceId.Invalid)
						{
							this.agent.SetEmployer(null);
						}
						else
						{
							GameObject gameObject2 = ClientScene.FindLocalObject(this.oma.employerID);
							if (gameObject2 != null)
							{
								this.agent.SetEmployer(gameObject2.GetComponent<Agent>());
							}
							else
							{
								this.agent.SetEmployer(null);
							}
						}
					}
					if (this.oma.followingID != this.oma.previousFollowingID)
					{
						this.oma.previousFollowingID = this.oma.followingID;
						if (this.oma.followingID == NetworkInstanceId.Invalid)
						{
							this.agent.SetFollowing(null);
						}
						else
						{
							GameObject gameObject3 = ClientScene.FindLocalObject(this.oma.followingID);
							if (gameObject3 != null)
							{
								this.agent.SetFollowing(gameObject3.GetComponent<Agent>());
							}
							else
							{
								this.agent.SetFollowing(null);
							}
						}
					}
					if (this.oma.ownerID != this.oma.previousOwnerID)
					{
						this.oma.previousOwnerID = this.oma.ownerID;
						this.agent.ownerID = this.oma.ownerID;
					}
					if (this.agent.onCamera)
					{
						if (this.previousKnockedOut != this.agent.KnockedOut())
						{
							this.previousKnockedOut = this.agent.knockedOut;
							this.agent.agentHitboxScript.wholeBodyMode = 0;
							this.agent.agentHitboxScript.SetWBSprites();
						}
						if (this.previousArrested != this.agent.arrested)
						{
							this.previousArrested = this.agent.arrested;
							this.agent.agentHitboxScript.wholeBodyMode = 0;
							this.agent.agentHitboxScript.SetWBSprites();
						}
					}
					if (!this.agent.isBackup && !this.agent.isDummy && this.agent.onCamera)
					{
						bool flag3 = false;
						if (this.agent.agentHitboxScript.skinColorName != this.oma.convertIntToColor(this.oma.skinColor) && this.oma.convertIntToColor(this.oma.skinColor) != string.Empty)
						{
							this.agent.agentHitboxScript.skinColorName = this.oma.convertIntToColor(this.oma.skinColor);
							if (this.agent.agentName == "Custom")
							{
								this.agent.customCharacterData.skinColorName = this.oma.convertIntToColor(this.oma.skinColor);
							}
							this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.skinColor), "Skin");
							flag3 = true;
						}
						if (this.agent.agentHitboxScript.hairColorName != this.agent.oma.convertIntToColor(this.oma.hairColor) && this.agent.oma.convertIntToColor(this.oma.hairColor) != string.Empty)
						{
							this.agent.agentHitboxScript.hairColorName = this.agent.oma.convertIntToColor(this.oma.hairColor);
							this.agent.agentHitboxScript.facialHairColorName = this.agent.oma.convertIntToColor(this.oma.hairColor);
							if (this.agent.agentName == "Custom")
							{
								this.agent.customCharacterData.hairColorName = this.agent.oma.convertIntToColor(this.oma.hairColor);
							}
							this.agent.agentHitboxScript.GetColorFromString(this.agent.oma.convertIntToColor(this.oma.hairColor), "Hair");
							this.agent.agentHitboxScript.facialHairColor = this.agent.agentHitboxScript.hairColor;
							flag3 = true;
						}
						if (this.agent.agentHitboxScript.hairType != this.oma.convertIntToHairType(this.oma.hairType) && this.oma.convertIntToHairType(this.oma.hairType) != string.Empty)
						{
							this.agent.agentHitboxScript.hairType = this.oma.convertIntToHairType(this.oma.hairType);
							if (this.agent.agentName == "Custom")
							{
								this.agent.customCharacterData.hairType = this.oma.convertIntToHairType(this.oma.hairType);
							}
							this.agent.objectSprite.spriteRendererDirty = true;
							this.agent.agentHitboxScript.SetUsesNewHead();
							this.agent.objectSprite.SetRenderer("Off");
							this.agent.objectSprite.RefreshRenderer();
							flag3 = true;
						}
						if (this.agent.agentHitboxScript.facialHairType != this.oma.convertIntToFacialHairType(this.oma.facialHairType) && this.oma.convertIntToFacialHairType(this.oma.facialHairType) != string.Empty)
						{
							this.agent.agentHitboxScript.facialHairType = this.oma.convertIntToFacialHairType(this.oma.facialHairType);
							if (this.agent.agentName == "Custom")
							{
								this.agent.customCharacterData.facialHair = this.oma.convertIntToFacialHairType(this.oma.facialHairType);
							}
							flag3 = true;
							if (this.oma.facialHairType == this.oma.convertFacialHairTypeToInt("None"))
							{
								this.agent.agentHitboxScript.facialHair.gameObject.SetActive(false);
								this.agent.agentHitboxScript.facialHairWB.gameObject.SetActive(false);
							}
							else
							{
								this.agent.agentHitboxScript.facialHair.gameObject.SetActive(true);
								this.agent.agentHitboxScript.facialHairWB.gameObject.SetActive(true);
							}
						}
						string text6 = this.oma.convertIntToArmorHead(this.oma.startingHeadPiece);
						if (this.agent.inventory.startingHeadPiece != text6)
						{
							this.agent.inventory.startingHeadPiece = text6;
							if (this.agent.agentName == "Custom")
							{
								this.agent.customCharacterData.startingHeadPiece = text6;
							}
							this.agent.inventory.AddStartingHeadPiece(this.agent.inventory.startingHeadPiece);
						}
						if (this.agent.agentName == "Custom")
						{
							if (this.agent.customCharacterData.bodyColorName != this.oma.convertIntToColor(this.oma.bodyColor) && this.oma.convertIntToColor(this.oma.bodyColor) != string.Empty)
							{
								this.agent.customCharacterData.bodyColorName = this.oma.convertIntToColor(this.oma.bodyColor);
								this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.bodyColor), "Body");
								flag3 = true;
							}
							if (this.agent.customCharacterData.bodyType != this.oma.bodyType && this.oma.bodyType != string.Empty)
							{
								this.agent.customCharacterData.bodyType = this.oma.bodyType;
								this.agent.agentHitboxScript.SetupBodyStrings();
								this.agent.objectSprite.SetRenderer("Off");
								this.agent.objectSprite.RefreshRenderer();
								flag3 = true;
							}
							if (this.agent.customCharacterData.legsColorName != this.oma.convertIntToColor(this.oma.legsColor) && this.oma.convertIntToColor(this.oma.legsColor) != string.Empty)
							{
								this.agent.customCharacterData.legsColorName = this.oma.convertIntToColor(this.oma.legsColor);
								this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.legsColor), "Legs");
								flag3 = true;
							}
							if (this.agent.customCharacterData.eyesType != this.oma.convertIntToEyesType(this.oma.eyesType) && this.oma.convertIntToEyesType(this.oma.eyesType) != string.Empty)
							{
								this.agent.customCharacterData.eyesType = this.oma.convertIntToEyesType(this.oma.eyesType);
								this.agent.agentHitboxScript.SetupBodyStrings();
								flag3 = true;
							}
							if (this.agent.customCharacterData.eyesColorName != this.oma.convertIntToColor(this.oma.eyesColor) && this.oma.convertIntToColor(this.oma.eyesColor) != string.Empty)
							{
								this.agent.customCharacterData.eyesColorName = this.oma.convertIntToColor(this.oma.eyesColor);
								this.agent.agentHitboxScript.GetColorFromString(this.oma.convertIntToColor(this.oma.eyesColor), "Eyes");
								flag3 = true;
							}
							string text7 = this.oma.convertIntToArmorHead(this.agent.oma.startingHeadPiece);
							if (this.agent.customCharacterData.startingHeadPiece != text7)
							{
								this.agent.customCharacterData.startingHeadPiece = text7;
								this.agent.inventory.AddStartingHeadPiece(text7);
								flag3 = true;
							}
						}
						if (flag3)
						{
							this.agent.objectSprite.agentColorDirty = true;
							this.agent.agentHitboxScript.MustRefresh();
							this.agent.agentHitboxScript.UpdateAnim();
						}
						if (this.agent.customCharacterData.characterName != this.oma.realName && this.oma.realName != string.Empty)
						{
							this.agent.customCharacterData.characterName = this.oma.realName;
							this.agent.agentRealName = this.oma.realName;
							if (this.agent.isPlayer == 0 && !this.agent.isDummy)
							{
								for (int i = 0; i < this.gc.playerAgentList.Count; i++)
								{
									if (this.gc.playerAgentList[i].customCharacterData != null && this.gc.playerAgentList[i].customCharacterData.characterName == this.agent.customCharacterData.characterName)
									{
										this.SetCustomAgentData(this.gc.playerAgentList[i]);
										break;
									}
								}
							}
							else if (this.agent.isPlayer != 0 && !this.agent.isDummy)
							{
								if (this.agent.inventory.equippedSpecialAbility != null)
								{
									this.agent.customCharacterData.specialAbility = this.agent.inventory.equippedSpecialAbility.invItemName;
								}
								this.agent.customCharacterData.bigQuest = this.agent.bigQuest;
								this.agent.customCharacterData.strength = this.agent.strengthStatMod;
								this.agent.customCharacterData.endurance = this.agent.enduranceStatMod;
								this.agent.customCharacterData.accuracy = this.agent.accuracyStatMod;
								this.agent.customCharacterData.speed = this.agent.speedStatMod;
								foreach (Trait trait in this.agent.statusEffects.TraitList)
								{
									if (!this.agent.customCharacterData.traits.Contains(trait.traitName))
									{
										this.agent.customCharacterData.traits.Add(trait.traitName);
									}
								}
							}
						}
					}
				}
				else if (this.agent.localPlayer)
				{
					try
					{
						if (this.gc.hostPlayer == null)
						{
							for (int j = 0; j < this.gc.playerAgentList.Count; j++)
							{
								if (this.gc.playerAgentList[j].oma.hostPlayer)
								{
									this.gc.hostPlayer = this.gc.playerAgentList[j];
									break;
								}
							}
						}
					}
					catch
					{
					}
					if (this.gc.hostPlayer != null)
					{
						string text8 = this.oma.convertIntToQuestStatus(this.gc.hostPlayer.oma.questStatus1);
						string text9 = this.oma.convertIntToQuestStatus(this.gc.hostPlayer.oma.questStatus2);
						string text10 = this.oma.convertIntToQuestStatus(this.gc.hostPlayer.oma.questStatus3);
						string text11 = this.oma.convertIntToQuestStatus(this.gc.hostPlayer.oma.questStatus4);
						try
						{
							if (text8 != this.oma.previousQuestStatus1 && text8 != string.Empty && text8 != null)
							{
								this.oma.previousQuestStatus1 = text8;
								this.gc.quests.unchangingQuestList[0].questStatus = text8;
								this.gc.quests.unchangingQuestList[0].questStatusCode = this.gc.quests.GetQuestStatusCode(text8);
							}
						}
						catch
						{
						}
						try
						{
							if (text9 != this.oma.previousQuestStatus2 && text9 != string.Empty && text9 != null)
							{
								this.oma.previousQuestStatus2 = text9;
								this.gc.quests.unchangingQuestList[1].questStatus = text9;
								this.gc.quests.unchangingQuestList[1].questStatusCode = this.gc.quests.GetQuestStatusCode(text9);
							}
						}
						catch
						{
						}
						try
						{
							if (text10 != this.oma.previousQuestStatus3 && text10 != string.Empty && text10 != null)
							{
								this.oma.previousQuestStatus3 = text10;
								this.gc.quests.unchangingQuestList[2].questStatus = text10;
								this.gc.quests.unchangingQuestList[2].questStatusCode = this.gc.quests.GetQuestStatusCode(text10);
							}
						}
						catch
						{
						}
						try
						{
							if (text11 != this.oma.previousQuestStatus4 && text11 != string.Empty && text11 != null)
							{
								this.oma.previousQuestStatus4 = text11;
								this.gc.quests.unchangingQuestList[3].questStatus = text11;
								this.gc.quests.unchangingQuestList[3].questStatusCode = this.gc.quests.GetQuestStatusCode(text11);
							}
						}
						catch
						{
						}
					}
				}
			}
		}
	}

	public override bool OnRebuildObservers(HashSet<NetworkConnection> observers, bool initial)
	{
		return base.DoRebuildObservers(observers, initial);
	}

	public override bool OnCheckObserver(NetworkConnection newObserver)
	{
		return base.DoCheckObserver(newObserver);
	}

	private void UNetVersion()
	{
	}

	public ulong NetworkintsPack
	{
		get
		{
			return this.intsPack;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack, 1U);
		}
	}

	public ulong NetworkintsPack5
	{
		get
		{
			return this.intsPack5;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack5, 2U);
		}
	}

	public uint NetworkboolsPack2
	{
		get
		{
			return this.boolsPack2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<uint>(value, ref this.boolsPack2, 4U);
		}
	}

	public string NetworkobjectName
	{
		get
		{
			return this.objectName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.objectName, 8U);
		}
	}

	public string NetworkstartingChunkRealDescription
	{
		get
		{
			return this.startingChunkRealDescription;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.startingChunkRealDescription, 16U);
		}
	}

	public Vector2 NetworkstartingPosition
	{
		get
		{
			return this.startingPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.startingPosition, 32U);
		}
	}

	public ulong NetworkintsPack2
	{
		get
		{
			return this.intsPack2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack2, 64U);
		}
	}

	public ulong NetworkintsPack3
	{
		get
		{
			return this.intsPack3;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack3, 128U);
		}
	}

	public ulong NetworkintsPack4
	{
		get
		{
			return this.intsPack4;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack4, 256U);
		}
	}

	public ulong NetworkintsPack6
	{
		get
		{
			return this.intsPack6;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack6, 512U);
		}
	}

	public uint NetworkboolsPack
	{
		get
		{
			return this.boolsPack;
		}
		[param: In]
		set
		{
			base.SetSyncVar<uint>(value, ref this.boolsPack, 1024U);
		}
	}

	public string NetworkequippedWeapon
	{
		get
		{
			return this.equippedWeapon;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.equippedWeapon, 2048U);
		}
	}

	public NetworkInstanceId NetworkemployerID
	{
		get
		{
			return this.employerID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.employerID, 4096U);
		}
	}

	public NetworkInstanceId NetworkfollowingID
	{
		get
		{
			return this.followingID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.followingID, 8192U);
		}
	}

	public NetworkInstanceId NetworkopponentID
	{
		get
		{
			return this.opponentID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.opponentID, 16384U);
		}
	}

	public string NetworkrandomSeedLetter
	{
		get
		{
			return this.randomSeedLetter;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.randomSeedLetter, 32768U);
		}
	}

	public int NetworkrandomSeedNum
	{
		get
		{
			return this.randomSeedNum;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.randomSeedNum, 65536U);
		}
	}

	public string NetworkserverVersion
	{
		get
		{
			return this.serverVersion;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.serverVersion, 131072U);
		}
	}

	public Vector2 NetworkmultPos
	{
		get
		{
			return this.multPos;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.multPos, 262144U);
		}
	}

	public string NetworkgameCode
	{
		get
		{
			return this.gameCode;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.gameCode, 524288U);
		}
	}

	public string NetworkbigQuestTarget1
	{
		get
		{
			return this.bigQuestTarget1;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.bigQuestTarget1, 1048576U);
		}
	}

	public string NetworkbigQuestTarget2
	{
		get
		{
			return this.bigQuestTarget2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.bigQuestTarget2, 2097152U);
		}
	}

	public string NetworkoriginalName
	{
		get
		{
			return this.originalName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.originalName, 4194304U);
		}
	}

	public string NetworkplayerUniqueID
	{
		get
		{
			return this.playerUniqueID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.playerUniqueID, 8388608U);
		}
	}

	public string NetworkagentName
	{
		get
		{
			return this.agentName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.agentName, 16777216U);
		}
	}

	public NetworkInstanceId NetworkassignedObjectRealID
	{
		get
		{
			return this.assignedObjectRealID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.assignedObjectRealID, 33554432U);
		}
	}

	public int NetworkcurrentHealth
	{
		get
		{
			return this.currentHealth;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.currentHealth, 67108864U);
		}
	}

	public string NetworkbodyType
	{
		get
		{
			return this.bodyType;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.bodyType, 134217728U);
		}
	}

	public string NetworkrealName
	{
		get
		{
			return this.realName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.realName, 268435456U);
		}
	}

	public int NetworkplayerUniqueNum
	{
		get
		{
			return this.playerUniqueNum;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.playerUniqueNum, 536870912U);
		}
	}

	public int NetworkbigQuestObjectCount
	{
		get
		{
			return this.bigQuestObjectCount;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.bigQuestObjectCount, 1073741824U);
		}
	}

	protected static void InvokeCmdCmdProvideWalkingToServer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdProvideWalkingToServer called on client.");
			return;
		}
		((ObjectMult)obj).CmdProvideWalkingToServer(reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdProvideRotationToServer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdProvideRotationToServer called on client.");
			return;
		}
		((ObjectMult)obj).CmdProvideRotationToServer((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdProvideInfluenceAngleToServer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdProvideInfluenceAngleToServer called on client.");
			return;
		}
		((ObjectMult)obj).CmdProvideInfluenceAngleToServer((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdAttackMeleeObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttackMeleeObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdAttackMeleeObject(reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdNPCAttackMeleeObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdNPCAttackMeleeObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdNPCAttackMeleeObject(reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdAttackMeleePos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttackMeleePos called on client.");
			return;
		}
		((ObjectMult)obj).CmdAttackMeleePos(reader.ReadVector2(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdNPCAttackMeleePos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdNPCAttackMeleePos called on client.");
			return;
		}
		((ObjectMult)obj).CmdNPCAttackMeleePos(reader.ReadNetworkId(), reader.ReadVector2(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdAttackProjectileObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttackProjectileObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdAttackProjectileObject(reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdAttackProjectileObjectNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttackProjectileObjectNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdAttackProjectileObjectNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdAttackProjectilePos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttackProjectilePos called on client.");
			return;
		}
		((ObjectMult)obj).CmdAttackProjectilePos(reader.ReadVector2(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdNPCAttackProjectilePos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdNPCAttackProjectilePos called on client.");
			return;
		}
		((ObjectMult)obj).CmdNPCAttackProjectilePos(reader.ReadNetworkId(), reader.ReadVector2(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdNPCAttackProjectilePosMore(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdNPCAttackProjectilePosMore called on client.");
			return;
		}
		((ObjectMult)obj).CmdNPCAttackProjectilePosMore(reader.ReadNetworkId(), GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), GeneratedNetworkCode._ReadArrayInt32_None(reader));
	}

	protected static void InvokeCmdCmdAttackProjectilePosMore(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAttackProjectilePosMore called on client.");
			return;
		}
		((ObjectMult)obj).CmdAttackProjectilePosMore(GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), GeneratedNetworkCode._ReadArrayInt32_None(reader));
	}

	protected static void InvokeCmdCmdStopHoldAttack(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopHoldAttack called on client.");
			return;
		}
		((ObjectMult)obj).CmdStopHoldAttack();
	}

	protected static void InvokeCmdCmdSendHoldAttackAimPoint(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendHoldAttackAimPoint called on client.");
			return;
		}
		((ObjectMult)obj).CmdSendHoldAttackAimPoint(reader.ReadVector2());
	}

	protected static void InvokeCmdCmdThrowItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdThrowItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdThrowItem(reader.ReadString(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadSingle());
	}

	protected static void InvokeCmdCmdNPCThrowItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdNPCThrowItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdNPCThrowItem(reader.ReadNetworkId(), reader.ReadString(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadSingle());
	}

	protected static void InvokeCmdCmdMeleeHitAgent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitAgent called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitAgent(reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitAgentNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitAgentNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitAgentNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitMelee(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitMelee called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitMelee(reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitMeleeNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitMeleeNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitMeleeNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitObjectReal(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitObjectReal called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitObjectReal(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdMeleeHitObjectRealNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitObjectRealNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitObjectRealNPC(reader.ReadNetworkId(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdMeleeHitItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitItem(reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitItemNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitItemNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitItemNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitWall(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitWall called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitWall(reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitWallNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitWallNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitWallNPC(reader.ReadNetworkId(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdMeleeHitAftermath(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMeleeHitAftermath called on client.");
			return;
		}
		((ObjectMult)obj).CmdMeleeHitAftermath(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeCmdCmdBulletHitAgent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitAgent called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitAgent(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdBulletHitAgentNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitAgentNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitAgentNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdBulletHitAgentTickEnd(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitAgentTickEnd called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitAgentTickEnd(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdBulletHitAgentTickEndNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitAgentTickEndNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitAgentTickEndNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdBulletHitObjectReal(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitObjectReal called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitObjectReal(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdBulletHitObjectRealNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitObjectRealNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitObjectRealNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdBulletHitItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitItem(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdBulletHitItemNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitItemNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitItemNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdBulletHitFire(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitFire called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitFire(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdBulletHitFireNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitFireNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitFireNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdBulletHitWall(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBulletHitWall called on client.");
			return;
		}
		((ObjectMult)obj).CmdBulletHitWall(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdAgentTouchAgent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentTouchAgent called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentTouchAgent(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdAgentTouchAgent2(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentTouchAgent2 called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentTouchAgent2(reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2());
	}

	protected static void InvokeCmdCmdAgentTouchAgent3(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentTouchAgent3 called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentTouchAgent3(reader.ReadNetworkId(), reader.ReadVector2(), (int)reader.ReadPackedUInt32(), reader.ReadVector2(), reader.ReadSingle());
	}

	protected static void InvokeCmdCmdDestroyObjectSimple(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyObjectSimple called on client.");
			return;
		}
		((ObjectMult)obj).CmdDestroyObjectSimple(reader.ReadVector2());
	}

	protected static void InvokeCmdCmdDestroyHoistingObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyHoistingObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdDestroyHoistingObject(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdAgentJump(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentJump called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentJump(reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdAgentJumpBattle(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentJumpBattle called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentJumpBattle(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdGoUnderwater(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdGoUnderwater called on client.");
			return;
		}
		((ObjectMult)obj).CmdGoUnderwater();
	}

	protected static void InvokeCmdCmdLandOnLand(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdLandOnLand called on client.");
			return;
		}
		((ObjectMult)obj).CmdLandOnLand();
	}

	protected static void InvokeCmdCmdKnockBack(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdKnockBack called on client.");
			return;
		}
		((ObjectMult)obj).CmdKnockBack(reader.ReadNetworkId(), reader.ReadQuaternion(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdInteract(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdInteract called on client.");
			return;
		}
		((ObjectMult)obj).CmdInteract(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdInteractSimpleObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdInteractSimpleObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdInteractSimpleObject(reader.ReadVector2());
	}

	protected static void InvokeCmdCmdInteractFar(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdInteractFar called on client.");
			return;
		}
		((ObjectMult)obj).CmdInteractFar(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdStopInteract(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopInteract called on client.");
			return;
		}
		((ObjectMult)obj).CmdStopInteract(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdStopInteractSimpleObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopInteractSimpleObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdStopInteractSimpleObject(reader.ReadVector2());
	}

	protected static void InvokeCmdCmdBecomeHidden(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBecomeHidden called on client.");
			return;
		}
		((ObjectMult)obj).CmdBecomeHidden();
	}

	protected static void InvokeCmdCmdBecomeNotHidden(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBecomeNotHidden called on client.");
			return;
		}
		((ObjectMult)obj).CmdBecomeNotHidden();
	}

	protected static void InvokeCmdCmdNPCPickUp(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdNPCPickUp called on client.");
			return;
		}
		((ObjectMult)obj).CmdNPCPickUp(reader.ReadNetworkId(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdStartOperating(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStartOperating called on client.");
			return;
		}
		((ObjectMult)obj).CmdStartOperating();
	}

	protected static void InvokeCmdCmdStopOperating(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopOperating called on client.");
			return;
		}
		((ObjectMult)obj).CmdStopOperating();
	}

	protected static void InvokeCmdCmdObjectAction(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdObjectAction called on client.");
			return;
		}
		((ObjectMult)obj).CmdObjectAction(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeCmdCmdObjectActionExtraString(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdObjectActionExtraString called on client.");
			return;
		}
		((ObjectMult)obj).CmdObjectActionExtraString(reader.ReadNetworkId(), reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeCmdCmdObjectActionExtraFloat(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdObjectActionExtraFloat called on client.");
			return;
		}
		((ObjectMult)obj).CmdObjectActionExtraFloat(reader.ReadNetworkId(), reader.ReadString(), reader.ReadSingle());
	}

	protected static void InvokeCmdCmdObjectActionExtraObjectID(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdObjectActionExtraObjectID called on client.");
			return;
		}
		((ObjectMult)obj).CmdObjectActionExtraObjectID(reader.ReadNetworkId(), reader.ReadString(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdSpecialAbility(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpecialAbility called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpecialAbility(reader.ReadString(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdEnslaveAnnoy(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdEnslaveAnnoy called on client.");
			return;
		}
		((ObjectMult)obj).CmdEnslaveAnnoy(reader.ReadNetworkId(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdClientUseItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdClientUseItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdClientUseItem((int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdGiveFollowersHealth(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdGiveFollowersHealth called on client.");
			return;
		}
		((ObjectMult)obj).CmdGiveFollowersHealth((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdAgentGoHere(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentGoHere called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentGoHere(reader.ReadNetworkId(), reader.ReadVector2(), reader.ReadString());
	}

	protected static void InvokeCmdCmdAgentAttack(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentAttack called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentAttack(reader.ReadNetworkId(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdTakeItemFromChest(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTakeItemFromChest called on client.");
			return;
		}
		((ObjectMult)obj).CmdTakeItemFromChest(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeCmdCmdTakeItemFromShop(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTakeItemFromShop called on client.");
			return;
		}
		((ObjectMult)obj).CmdTakeItemFromShop(reader.ReadNetworkId(), reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdTakeItemFromAgent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTakeItemFromAgent called on client.");
			return;
		}
		((ObjectMult)obj).CmdTakeItemFromAgent(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeCmdCmdSpawnExplosion(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnExplosion called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpawnExplosion(reader.ReadNetworkId(), reader.ReadVector2(), (byte)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdExplosionHitObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdExplosionHitObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdExplosionHitObject(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdExplosionHitObject2(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdExplosionHitObject2 called on client.");
			return;
		}
		((ObjectMult)obj).CmdExplosionHitObject2(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadVector3(), (int)reader.ReadPackedUInt32(), reader.ReadVector3());
	}

	protected static void InvokeCmdCmdFireAddTimesDamaged(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFireAddTimesDamaged called on client.");
			return;
		}
		((ObjectMult)obj).CmdFireAddTimesDamaged(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdDestroyFire(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyFire called on client.");
			return;
		}
		((ObjectMult)obj).CmdDestroyFire(reader.ReadNetworkId(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdSpawnFire(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnFire called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpawnFire(reader.ReadVector2(), reader.ReadNetworkId(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdSpawnFireSimple(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnFireSimple called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpawnFireSimple(reader.ReadVector2(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSpawnGas(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnGas called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpawnGas(reader.ReadNetworkId(), reader.ReadVector2(), GeneratedNetworkCode._ReadArrayString_None(reader));
	}

	protected static void InvokeCmdCmdMakeNonFunctional(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMakeNonFunctional called on client.");
			return;
		}
		((ObjectMult)obj).CmdMakeNonFunctional(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdDestroyItemFromClient(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyItemFromClient called on client.");
			return;
		}
		((ObjectMult)obj).CmdDestroyItemFromClient(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdAddItemsPlayerStart(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddItemsPlayerStart called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddItemsPlayerStart(GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader));
	}

	protected static void InvokeCmdCmdAddTraitsPlayerStart(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddTraitsPlayerStart called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddTraitsPlayerStart(GeneratedNetworkCode._ReadArrayString_None(reader), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdAddItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddItem((int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadString(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdGiveItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdGiveItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdGiveItem((int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadString(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadNetworkId(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdTakeItemFromPlayer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTakeItemFromPlayer called on client.");
			return;
		}
		((ObjectMult)obj).CmdTakeItemFromPlayer((int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadString(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdTakeItemFromPlayerFail(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTakeItemFromPlayerFail called on client.");
			return;
		}
		((ObjectMult)obj).CmdTakeItemFromPlayerFail(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdDropItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDropItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdDropItem((int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadString(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadVector2(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdSpillItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpillItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpillItem((int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadString(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdSpillMultipleItems(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpillMultipleItems called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpillMultipleItems(GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), reader.ReadBoolean(), reader.ReadBoolean(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader));
	}

	protected static void InvokeCmdCmdDestroyInvItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyInvItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdDestroyInvItem((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdDestroyInvItemByName(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyInvItemByName called on client.");
			return;
		}
		((ObjectMult)obj).CmdDestroyInvItemByName(reader.ReadString());
	}

	protected static void InvokeCmdCmdDepleteMelee(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDepleteMelee called on client.");
			return;
		}
		((ObjectMult)obj).CmdDepleteMelee(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdEquipItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdEquipItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdEquipItem(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdEquipItemWithContent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdEquipItemWithContent called on client.");
			return;
		}
		((ObjectMult)obj).CmdEquipItemWithContent(reader.ReadString(), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdEquipTossItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdEquipTossItem called on client.");
			return;
		}
		((ObjectMult)obj).CmdEquipTossItem(reader.ReadString(), reader.ReadString(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdUnequipArmor(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdUnequipArmor called on client.");
			return;
		}
		((ObjectMult)obj).CmdUnequipArmor();
	}

	protected static void InvokeCmdCmdUnequipArmorHead(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdUnequipArmorHead called on client.");
			return;
		}
		((ObjectMult)obj).CmdUnequipArmorHead();
	}

	protected static void InvokeCmdCmdHideGun(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdHideGun called on client.");
			return;
		}
		((ObjectMult)obj).CmdHideGun();
	}

	protected static void InvokeCmdCmdSetStrength(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetStrength called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetStrength((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSetStrengthBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetStrengthBackup called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetStrengthBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSetAccuracy(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetAccuracy called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetAccuracy((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSetAccuracyBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetAccuracyBackup called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetAccuracyBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSetEndurance(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetEndurance called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetEndurance((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSetEnduranceBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetEnduranceBackup called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetEnduranceBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSetSpeed(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetSpeed called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetSpeed((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSetSpeedBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetSpeedBackup called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetSpeedBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdChangeHealth(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdChangeHealth called on client.");
			return;
		}
		((ObjectMult)obj).CmdChangeHealth((int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), (byte)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdChangeHealthNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdChangeHealthNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdChangeHealthNPC(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), (byte)reader.ReadPackedUInt32(), reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeCmdCmdChangePlayerHealthBar(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdChangePlayerHealthBar called on client.");
			return;
		}
		((ObjectMult)obj).CmdChangePlayerHealthBar(reader.ReadSingle());
	}

	protected static void InvokeCmdCmdChangeHealthMax(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdChangeHealthMax called on client.");
			return;
		}
		((ObjectMult)obj).CmdChangeHealthMax((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdDamageObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDamageObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdDamageObject(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdDamageObjectNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDamageObjectNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdDamageObjectNPC(reader.ReadNetworkId(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdDamageSimpleObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDamageSimpleObject called on client.");
			return;
		}
		((ObjectMult)obj).CmdDamageSimpleObject(reader.ReadVector2(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdAddSpecialAbility(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddSpecialAbility called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddSpecialAbility(reader.ReadString());
	}

	protected static void InvokeCmdCmdAddTrait(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddTrait called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddTrait(reader.ReadString());
	}

	protected static void InvokeCmdCmdRemoveTrait(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRemoveTrait called on client.");
			return;
		}
		((ObjectMult)obj).CmdRemoveTrait(reader.ReadString());
	}

	protected static void InvokeCmdCmdRetrieveTraits(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRetrieveTraits called on client.");
			return;
		}
		((ObjectMult)obj).CmdRetrieveTraits(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdAddStatusEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddStatusEffect called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddStatusEffect(reader.ReadString(), reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdAddStatusEffectNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddStatusEffectNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddStatusEffectNPC(reader.ReadNetworkId(), reader.ReadString(), reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdRemoveStatusEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRemoveStatusEffect called on client.");
			return;
		}
		((ObjectMult)obj).CmdRemoveStatusEffect(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdBecomeSuperSpecial(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBecomeSuperSpecial called on client.");
			return;
		}
		((ObjectMult)obj).CmdBecomeSuperSpecial();
	}

	protected static void InvokeCmdCmdSetSuperSpecial(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetSuperSpecial called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetSuperSpecial(reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdEnterBox(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdEnterBox called on client.");
			return;
		}
		((ObjectMult)obj).CmdEnterBox();
	}

	protected static void InvokeCmdCmdExitBox(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdExitBox called on client.");
			return;
		}
		((ObjectMult)obj).CmdExitBox();
	}

	protected static void InvokeCmdCmdTeleport(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTeleport called on client.");
			return;
		}
		((ObjectMult)obj).CmdTeleport(reader.ReadVector3(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdTeleportEffects(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTeleportEffects called on client.");
			return;
		}
		((ObjectMult)obj).CmdTeleportEffects(reader.ReadVector3());
	}

	protected static void InvokeCmdCmdTeleportReturnEffects(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdTeleportReturnEffects called on client.");
			return;
		}
		((ObjectMult)obj).CmdTeleportReturnEffects(reader.ReadVector3());
	}

	protected static void InvokeCmdCmdGib(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdGib called on client.");
			return;
		}
		((ObjectMult)obj).CmdGib((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdDisappearEndOfLevel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDisappearEndOfLevel called on client.");
			return;
		}
		((ObjectMult)obj).CmdDisappearEndOfLevel();
	}

	protected static void InvokeCmdCmdDisappear(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDisappear called on client.");
			return;
		}
		((ObjectMult)obj).CmdDisappear();
	}

	protected static void InvokeCmdCmdDisappearNoDead(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDisappearNoDead called on client.");
			return;
		}
		((ObjectMult)obj).CmdDisappearNoDead();
	}

	protected static void InvokeCmdCmdMechDisappear(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMechDisappear called on client.");
			return;
		}
		((ObjectMult)obj).CmdMechDisappear();
	}

	protected static void InvokeCmdCmdSetupDeath(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetupDeath called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetupDeath(reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdSetupDeathNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetupDeathNPC called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetupDeathNPC(reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdDieAfterKnockout(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDieAfterKnockout called on client.");
			return;
		}
		((ObjectMult)obj).CmdDieAfterKnockout();
	}

	protected static void InvokeCmdCmdRespawnAsGhost(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRespawnAsGhost called on client.");
			return;
		}
		((ObjectMult)obj).CmdRespawnAsGhost();
	}

	protected static void InvokeCmdCmdReturnFromGhost(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdReturnFromGhost called on client.");
			return;
		}
		((ObjectMult)obj).CmdReturnFromGhost((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdReturnFromGhost2(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdReturnFromGhost2 called on client.");
			return;
		}
		((ObjectMult)obj).CmdReturnFromGhost2(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdResurrectFromKnockout(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdResurrectFromKnockout called on client.");
			return;
		}
		((ObjectMult)obj).CmdResurrectFromKnockout(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdResurrect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdResurrect called on client.");
			return;
		}
		((ObjectMult)obj).CmdResurrect(reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdFellInHole(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFellInHole called on client.");
			return;
		}
		((ObjectMult)obj).CmdFellInHole();
	}

	protected static void InvokeCmdCmdFreeSlave(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFreeSlave called on client.");
			return;
		}
		((ObjectMult)obj).CmdFreeSlave(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdRetrieveUsedChunks(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRetrieveUsedChunks called on client.");
			return;
		}
		((ObjectMult)obj).CmdRetrieveUsedChunks();
	}

	protected static void InvokeCmdCmdDestroyWall(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDestroyWall called on client.");
			return;
		}
		((ObjectMult)obj).CmdDestroyWall(GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdSayDialogue(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSayDialogue called on client.");
			return;
		}
		((ObjectMult)obj).CmdSayDialogue(reader.ReadString(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdSendChatAnnouncement(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendChatAnnouncement called on client.");
			return;
		}
		((ObjectMult)obj).CmdSendChatAnnouncement(reader.ReadString(), reader.ReadString(), reader.ReadString(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdSendChatMessage(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendChatMessage called on client.");
			return;
		}
		((ObjectMult)obj).CmdSendChatMessage(reader.ReadString());
	}

	protected static void InvokeCmdCmdSendChatMessageEmote(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendChatMessageEmote called on client.");
			return;
		}
		((ObjectMult)obj).CmdSendChatMessageEmote(reader.ReadString());
	}

	protected static void InvokeCmdCmdOwnCheckPosition(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdOwnCheckPosition called on client.");
			return;
		}
		((ObjectMult)obj).CmdOwnCheckPosition(reader.ReadVector2(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdOwnCheck(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdOwnCheck called on client.");
			return;
		}
		((ObjectMult)obj).CmdOwnCheck(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdOwnCheckWall(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdOwnCheckWall called on client.");
			return;
		}
		((ObjectMult)obj).CmdOwnCheckWall(reader.ReadVector2(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdOwnCheckSlaveOwners(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdOwnCheckSlaveOwners called on client.");
			return;
		}
		((ObjectMult)obj).CmdOwnCheckSlaveOwners(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdFollowerAlert(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFollowerAlert called on client.");
			return;
		}
		((ObjectMult)obj).CmdFollowerAlert(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdMindControl(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdMindControl called on client.");
			return;
		}
		((ObjectMult)obj).CmdMindControl(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdStopMindControl(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopMindControl called on client.");
			return;
		}
		((ObjectMult)obj).CmdStopMindControl(reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdStopAgentsUnderMindControl(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStopAgentsUnderMindControl called on client.");
			return;
		}
		((ObjectMult)obj).CmdStopAgentsUnderMindControl();
	}

	protected static void InvokeCmdCmdSpawnNoise(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnNoise called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpawnNoise(reader.ReadVector2(), reader.ReadSingle(), reader.ReadNetworkId(), reader.ReadString(), reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeCmdCmdSpawnAgent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnAgent called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpawnAgent(reader.ReadVector2(), reader.ReadNetworkId(), reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeCmdCmdSpawnAssassins(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSpawnAssassins called on client.");
			return;
		}
		((ObjectMult)obj).CmdSpawnAssassins((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdPlayObjectAnim(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdPlayObjectAnim called on client.");
			return;
		}
		((ObjectMult)obj).CmdPlayObjectAnim(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdAgentFlash(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAgentFlash called on client.");
			return;
		}
		((ObjectMult)obj).CmdAgentFlash();
	}

	protected static void InvokeCmdCmdScreenEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdScreenEffect called on client.");
			return;
		}
		((ObjectMult)obj).CmdScreenEffect((byte)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdRetrieveLoadLevelStuff(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRetrieveLoadLevelStuff called on client.");
			return;
		}
		((ObjectMult)obj).CmdRetrieveLoadLevelStuff();
	}

	protected static void InvokeCmdCmdRetrieveLoadLevelStuff3(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRetrieveLoadLevelStuff3 called on client.");
			return;
		}
		((ObjectMult)obj).CmdRetrieveLoadLevelStuff3();
	}

	protected static void InvokeCmdCmdRetrieveLoadLevelStuff4(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRetrieveLoadLevelStuff4 called on client.");
			return;
		}
		((ObjectMult)obj).CmdRetrieveLoadLevelStuff4();
	}

	protected static void InvokeCmdCmdRetrieveLoadLevelStuff5(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRetrieveLoadLevelStuff5 called on client.");
			return;
		}
		((ObjectMult)obj).CmdRetrieveLoadLevelStuff5();
	}

	protected static void InvokeCmdCmdAcceptQuest(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAcceptQuest called on client.");
			return;
		}
		((ObjectMult)obj).CmdAcceptQuest();
	}

	protected static void InvokeCmdCmdCompleteQuest(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdCompleteQuest called on client.");
			return;
		}
		((ObjectMult)obj).CmdCompleteQuest();
	}

	protected static void InvokeCmdCmdAddBigQuestPoints(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdAddBigQuestPoints called on client.");
			return;
		}
		((ObjectMult)obj).CmdAddBigQuestPoints(reader.ReadString());
	}

	protected static void InvokeCmdCmdFinishLevel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFinishLevel called on client.");
			return;
		}
		((ObjectMult)obj).CmdFinishLevel();
	}

	protected static void InvokeCmdCmdFinishLevelRealMult(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFinishLevelRealMult called on client.");
			return;
		}
		((ObjectMult)obj).CmdFinishLevelRealMult();
	}

	protected static void InvokeCmdCmdLoadSavedClient(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdLoadSavedClient called on client.");
			return;
		}
		((ObjectMult)obj).CmdLoadSavedClient(reader.ReadString(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdCharacterSelected(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdCharacterSelected called on client.");
			return;
		}
		((ObjectMult)obj).CmdCharacterSelected(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdCharacterSelectedCustom(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdCharacterSelectedCustom called on client.");
			return;
		}
		((ObjectMult)obj).CmdCharacterSelectedCustom(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadBoolean(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdCharacterSelectedInitial(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdCharacterSelectedInitial called on client.");
			return;
		}
		((ObjectMult)obj).CmdCharacterSelectedInitial(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdCharacterSelectedInitialCustom(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdCharacterSelectedInitialCustom called on client.");
			return;
		}
		((ObjectMult)obj).CmdCharacterSelectedInitialCustom(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadBoolean(), GeneratedNetworkCode._ReadArrayString_None(reader), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdForceShowCharacterSelect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdForceShowCharacterSelect called on client.");
			return;
		}
		((ObjectMult)obj).CmdForceShowCharacterSelect(reader.ReadString());
	}

	protected static void InvokeCmdCmdForceHideCharacterSelect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdForceHideCharacterSelect called on client.");
			return;
		}
		((ObjectMult)obj).CmdForceHideCharacterSelect();
	}

	protected static void InvokeCmdCmdCheckIfOnHomeBaseCharacterSelect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdCheckIfOnHomeBaseCharacterSelect called on client.");
			return;
		}
		((ObjectMult)obj).CmdCheckIfOnHomeBaseCharacterSelect();
	}

	protected static void InvokeCmdCmdFinalCheckBeforSceneChange(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdFinalCheckBeforSceneChange called on client.");
			return;
		}
		((ObjectMult)obj).CmdFinalCheckBeforSceneChange();
	}

	protected static void InvokeCmdCmdPlayerReady(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdPlayerReady called on client.");
			return;
		}
		((ObjectMult)obj).CmdPlayerReady(reader.ReadSingle(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdReadyForObjects(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdReadyForObjects called on client.");
			return;
		}
		((ObjectMult)obj).CmdReadyForObjects();
	}

	protected static void InvokeCmdCmdSwitchCameraAtExit(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSwitchCameraAtExit called on client.");
			return;
		}
		((ObjectMult)obj).CmdSwitchCameraAtExit();
	}

	protected static void InvokeCmdCmdSwitchCameraForNetworkVisibility(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSwitchCameraForNetworkVisibility called on client.");
			return;
		}
		((ObjectMult)obj).CmdSwitchCameraForNetworkVisibility((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeCmdCmdDemoOver(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDemoOver called on client.");
			return;
		}
		((ObjectMult)obj).CmdDemoOver();
	}

	protected static void InvokeCmdCmdGetContinues(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdGetContinues called on client.");
			return;
		}
		((ObjectMult)obj).CmdGetContinues();
	}

	protected static void InvokeCmdCmdQuitToMainMenu(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdQuitToMainMenu called on client.");
			return;
		}
		((ObjectMult)obj).CmdQuitToMainMenu();
	}

	protected static void InvokeCmdCmdExitLevel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdExitLevel called on client.");
			return;
		}
		((ObjectMult)obj).CmdExitLevel();
	}

	protected static void InvokeCmdCmdStartWithFollowers(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStartWithFollowers called on client.");
			return;
		}
		((ObjectMult)obj).CmdStartWithFollowers();
	}

	protected static void InvokeCmdCmdStartWithFollowers2(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStartWithFollowers2 called on client.");
			return;
		}
		((ObjectMult)obj).CmdStartWithFollowers2();
	}

	protected static void InvokeCmdCmdStartWithFollowersBodyguard(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStartWithFollowersBodyguard called on client.");
			return;
		}
		((ObjectMult)obj).CmdStartWithFollowersBodyguard();
	}

	protected static void InvokeCmdCmdStartWithFollowersMech(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdStartWithFollowersMech called on client.");
			return;
		}
		((ObjectMult)obj).CmdStartWithFollowersMech();
	}

	protected static void InvokeCmdCmdBodyguardedDialogue(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdBodyguardedDialogue called on client.");
			return;
		}
		((ObjectMult)obj).CmdBodyguardedDialogue();
	}

	protected static void InvokeCmdCmdRetrieveSyringes(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdRetrieveSyringes called on client.");
			return;
		}
		((ObjectMult)obj).CmdRetrieveSyringes();
	}

	protected static void InvokeCmdCmdOpenQuestSheet(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdOpenQuestSheet called on client.");
			return;
		}
		((ObjectMult)obj).CmdOpenQuestSheet();
	}

	protected static void InvokeCmdCmdCloseQuestSheet(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdCloseQuestSheet called on client.");
			return;
		}
		((ObjectMult)obj).CmdCloseQuestSheet();
	}

	protected static void InvokeCmdCmdSetBool(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetBool called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetBool((byte)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeCmdCmdSetString(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetString called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetString((byte)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeCmdCmdDontDisconnectMe(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdDontDisconnectMe called on client.");
			return;
		}
		((ObjectMult)obj).CmdDontDisconnectMe(reader.ReadString());
	}

	protected static void InvokeCmdCmdPingServer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdPingServer called on client.");
			return;
		}
		((ObjectMult)obj).CmdPingServer();
	}

	protected static void InvokeCmdCmdSetMayorTurnover(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSetMayorTurnover called on client.");
			return;
		}
		((ObjectMult)obj).CmdSetMayorTurnover(reader.ReadString());
	}

	public void CallCmdProvideWalkingToServer(bool isWalking)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdProvideWalkingToServer called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdProvideWalkingToServer(isWalking);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdProvideWalkingToServer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(isWalking);
		base.SendCommandInternal(networkWriter, 0, "CmdProvideWalkingToServer");
	}

	public void CallCmdProvideRotationToServer(int myRotation)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdProvideRotationToServer called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdProvideRotationToServer(myRotation);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdProvideRotationToServer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myRotation);
		base.SendCommandInternal(networkWriter, 0, "CmdProvideRotationToServer");
	}

	public void CallCmdProvideInfluenceAngleToServer(int myInfluence)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdProvideInfluenceAngleToServer called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdProvideInfluenceAngleToServer(myInfluence);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdProvideInfluenceAngleToServer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myInfluence);
		base.SendCommandInternal(networkWriter, 0, "CmdProvideInfluenceAngleToServer");
	}

	public void CallCmdAttackMeleeObject(NetworkInstanceId attackObjectID, bool specialAbility, bool specialLunge)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAttackMeleeObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAttackMeleeObject(attackObjectID, specialAbility, specialLunge);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAttackMeleeObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(attackObjectID);
		networkWriter.Write(specialAbility);
		networkWriter.Write(specialLunge);
		base.SendCommandInternal(networkWriter, 0, "CmdAttackMeleeObject");
	}

	public void CallCmdNPCAttackMeleeObject(NetworkInstanceId myAgentID, NetworkInstanceId attackObjectID, bool specialLunge)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdNPCAttackMeleeObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdNPCAttackMeleeObject(myAgentID, attackObjectID, specialLunge);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdNPCAttackMeleeObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(attackObjectID);
		networkWriter.Write(specialLunge);
		base.SendCommandInternal(networkWriter, 0, "CmdNPCAttackMeleeObject");
	}

	public void CallCmdAttackMeleePos(Vector2 aimPosition, bool specialAbility, bool specialLunge)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAttackMeleePos called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAttackMeleePos(aimPosition, specialAbility, specialLunge);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAttackMeleePos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(specialLunge);
		base.SendCommandInternal(networkWriter, 0, "CmdAttackMeleePos");
	}

	public void CallCmdNPCAttackMeleePos(NetworkInstanceId myAgentID, Vector2 aimPosition, bool specialLunge)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdNPCAttackMeleePos called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdNPCAttackMeleePos(myAgentID, aimPosition, specialLunge);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdNPCAttackMeleePos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(aimPosition);
		networkWriter.Write(specialLunge);
		base.SendCommandInternal(networkWriter, 0, "CmdNPCAttackMeleePos");
	}

	public void CallCmdAttackProjectileObject(NetworkInstanceId attackObjectID, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAttackProjectileObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAttackProjectileObject(attackObjectID, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAttackProjectileObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(attackObjectID);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(bulletStatusEffect);
		base.SendCommandInternal(networkWriter, 0, "CmdAttackProjectileObject");
	}

	public void CallCmdAttackProjectileObjectNPC(NetworkInstanceId myAgentID, NetworkInstanceId attackObjectID, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAttackProjectileObjectNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAttackProjectileObjectNPC(myAgentID, attackObjectID, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAttackProjectileObjectNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(attackObjectID);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(bulletStatusEffect);
		base.SendCommandInternal(networkWriter, 0, "CmdAttackProjectileObjectNPC");
	}

	public void CallCmdAttackProjectilePos(Vector2 aimPosition, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAttackProjectilePos called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAttackProjectilePos(aimPosition, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAttackProjectilePos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(bulletStatusEffect);
		base.SendCommandInternal(networkWriter, 0, "CmdAttackProjectilePos");
	}

	public void CallCmdNPCAttackProjectilePos(NetworkInstanceId myAgentID, Vector2 aimPosition, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdNPCAttackProjectilePos called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdNPCAttackProjectilePos(myAgentID, aimPosition, specialAbility, silenced, rubber, bulletNetID, bulletStatusEffect);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdNPCAttackProjectilePos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(bulletStatusEffect);
		base.SendCommandInternal(networkWriter, 0, "CmdNPCAttackProjectilePos");
	}

	public void CallCmdNPCAttackProjectilePosMore(NetworkInstanceId myAgentID, Vector2[] aimPosition, bool specialAbility, bool silenced, bool rubber, int[] bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdNPCAttackProjectilePosMore called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdNPCAttackProjectilePosMore(myAgentID, aimPosition, specialAbility, silenced, rubber, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdNPCAttackProjectilePosMore);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdNPCAttackProjectilePosMore");
	}

	public void CallCmdAttackProjectilePosMore(Vector2[] aimPosition, bool specialAbility, bool silenced, bool rubber, int[] bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAttackProjectilePosMore called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAttackProjectilePosMore(aimPosition, specialAbility, silenced, rubber, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAttackProjectilePosMore);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdAttackProjectilePosMore");
	}

	public void CallCmdStopHoldAttack()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopHoldAttack called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopHoldAttack();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStopHoldAttack);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStopHoldAttack");
	}

	public void CallCmdSendHoldAttackAimPoint(Vector2 myAimPoint)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSendHoldAttackAimPoint called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSendHoldAttackAimPoint(myAimPoint);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSendHoldAttackAimPoint);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAimPoint);
		base.SendCommandInternal(networkWriter, 0, "CmdSendHoldAttackAimPoint");
	}

	public void CallCmdThrowItem(string itemName, Vector2 aimPosition, int itemNetID, bool noMoreLeft, float throwDist)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdThrowItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdThrowItem(itemName, aimPosition, itemNetID, noMoreLeft, throwDist);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdThrowItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		networkWriter.Write(aimPosition);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(noMoreLeft);
		networkWriter.Write(throwDist);
		base.SendCommandInternal(networkWriter, 0, "CmdThrowItem");
	}

	public void CallCmdNPCThrowItem(NetworkInstanceId myAgentID, string itemName, Vector2 aimPosition, int itemNetID, bool noMoreLeft, float throwDist)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdNPCThrowItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdNPCThrowItem(myAgentID, itemName, aimPosition, itemNetID, noMoreLeft, throwDist);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdNPCThrowItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(itemName);
		networkWriter.Write(aimPosition);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(noMoreLeft);
		networkWriter.Write(throwDist);
		base.SendCommandInternal(networkWriter, 0, "CmdNPCThrowItem");
	}

	public void CallCmdMeleeHitAgent(NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitAgent called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitAgent(otherAgentNetID, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitAgent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitAgent");
	}

	public void CallCmdMeleeHitAgentNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitAgentNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitAgentNPC(myAgentNetID, otherAgentNetID, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitAgentNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentNetID);
		networkWriter.Write(otherAgentNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitAgentNPC");
	}

	public void CallCmdMeleeHitMelee(NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitMelee called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitMelee(otherAgentNetID, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitMelee);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitMelee");
	}

	public void CallCmdMeleeHitMeleeNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId otherAgentNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitMeleeNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitMeleeNPC(myAgentNetID, otherAgentNetID, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitMeleeNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentNetID);
		networkWriter.Write(otherAgentNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitMeleeNPC");
	}

	public void CallCmdMeleeHitObjectReal(NetworkInstanceId otherObjectNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitObjectReal called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitObjectReal(otherObjectNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitObjectReal);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherObjectNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitObjectReal");
	}

	public void CallCmdMeleeHitObjectRealNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId otherObjectNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitObjectRealNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitObjectRealNPC(myAgentNetID, otherObjectNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitObjectRealNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentNetID);
		networkWriter.Write(otherObjectNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitObjectRealNPC");
	}

	public void CallCmdMeleeHitItem(NetworkInstanceId itemNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 itemPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitItem(itemNetID, knockToPosition, knockBackStrength, itemPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(itemPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitItem");
	}

	public void CallCmdMeleeHitItemNPC(NetworkInstanceId myAgentNetID, NetworkInstanceId itemNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 itemPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitItemNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitItemNPC(myAgentNetID, itemNetID, knockToPosition, knockBackStrength, itemPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitItemNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentNetID);
		networkWriter.Write(itemNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(itemPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitItemNPC");
	}

	public void CallCmdMeleeHitWall(Vector2 wallPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitWall called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitWall(wallPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitWall);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(wallPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitWall");
	}

	public void CallCmdMeleeHitWallNPC(NetworkInstanceId myAgentNetID, Vector2 wallPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitWallNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitWallNPC(myAgentNetID, wallPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitWallNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentNetID);
		networkWriter.Write(wallPos);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitWallNPC");
	}

	public void CallCmdMeleeHitAftermath(NetworkInstanceId otherAgentNetID, string meleeType)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMeleeHitAftermath called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMeleeHitAftermath(otherAgentNetID, meleeType);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMeleeHitAftermath);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentNetID);
		networkWriter.Write(meleeType);
		base.SendCommandInternal(networkWriter, 0, "CmdMeleeHitAftermath");
	}

	public void CallCmdBulletHitAgent(NetworkInstanceId otherAgentNetID, int bulletNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitAgent called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitAgent(otherAgentNetID, bulletNetID, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitAgent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitAgent");
	}

	public void CallCmdBulletHitAgentNPC(NetworkInstanceId myAgentID, NetworkInstanceId otherAgentNetID, int bulletNetID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitAgentNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitAgentNPC(myAgentID, otherAgentNetID, bulletNetID, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitAgentNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(otherAgentNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitAgentNPC");
	}

	public void CallCmdBulletHitAgentTickEnd(NetworkInstanceId otherAgentNetID, int bulletNetID, int tickEndDamage, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitAgentTickEnd called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitAgentTickEnd(otherAgentNetID, bulletNetID, tickEndDamage, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitAgentTickEnd);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.WritePackedUInt32((uint)tickEndDamage);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitAgentTickEnd");
	}

	public void CallCmdBulletHitAgentTickEndNPC(NetworkInstanceId myAgentID, NetworkInstanceId otherAgentNetID, int bulletNetID, int tickEndDamage, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitAgentTickEndNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitAgentTickEndNPC(myAgentID, otherAgentNetID, bulletNetID, tickEndDamage, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitAgentTickEndNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(otherAgentNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.WritePackedUInt32((uint)tickEndDamage);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitAgentTickEndNPC");
	}

	public void CallCmdBulletHitObjectReal(NetworkInstanceId otherObjectNetID, int bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitObjectReal called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitObjectReal(otherObjectNetID, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitObjectReal);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherObjectNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitObjectReal");
	}

	public void CallCmdBulletHitObjectRealNPC(NetworkInstanceId myAgentID, NetworkInstanceId otherObjectNetID, int bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitObjectRealNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitObjectRealNPC(myAgentID, otherObjectNetID, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitObjectRealNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(otherObjectNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitObjectRealNPC");
	}

	public void CallCmdBulletHitItem(NetworkInstanceId itemNetID, int bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitItem(itemNetID, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitItem");
	}

	public void CallCmdBulletHitItemNPC(NetworkInstanceId myAgentID, NetworkInstanceId itemNetID, int bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitItemNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitItemNPC(myAgentID, itemNetID, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitItemNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(itemNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitItemNPC");
	}

	public void CallCmdBulletHitFire(NetworkInstanceId fireNetID, int bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitFire called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitFire(fireNetID, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitFire);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(fireNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitFire");
	}

	public void CallCmdBulletHitFireNPC(NetworkInstanceId myAgentID, NetworkInstanceId fireNetID, int bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitFireNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitFireNPC(myAgentID, fireNetID, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitFireNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(fireNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitFireNPC");
	}

	public void CallCmdBulletHitWall(NetworkInstanceId wallNetID, int bulletNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBulletHitWall called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBulletHitWall(wallNetID, bulletNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBulletHitWall);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(wallNetID);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdBulletHitWall");
	}

	public void CallCmdAgentTouchAgent(NetworkInstanceId otherAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentTouchAgent called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentTouchAgent(otherAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentTouchAgent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentTouchAgent");
	}

	public void CallCmdAgentTouchAgent2(NetworkInstanceId otherAgentID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentTouchAgent2 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentTouchAgent2(otherAgentID, knockToPosition, knockBackStrength, otherAgentPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentTouchAgent2);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentTouchAgent2");
	}

	public void CallCmdAgentTouchAgent3(NetworkInstanceId otherAgentID, Vector2 knockToPosition, int knockBackStrength, Vector2 otherAgentPos, float specificAngle)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentTouchAgent3 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentTouchAgent3(otherAgentID, knockToPosition, knockBackStrength, otherAgentPos, specificAngle);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentTouchAgent3);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherAgentPos);
		networkWriter.Write(specificAngle);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentTouchAgent3");
	}

	public void CallCmdDestroyObjectSimple(Vector2 objectPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyObjectSimple called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyObjectSimple(objectPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDestroyObjectSimple);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyObjectSimple");
	}

	public void CallCmdDestroyHoistingObject(NetworkInstanceId myObjectID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyHoistingObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyHoistingObject(myObjectID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDestroyHoistingObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myObjectID);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyHoistingObject");
	}

	public void CallCmdAgentJump(bool stomping)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentJump called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentJump(stomping);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentJump);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(stomping);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentJump");
	}

	public void CallCmdAgentJumpBattle(NetworkInstanceId myAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentJumpBattle called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentJumpBattle(myAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentJumpBattle);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentJumpBattle");
	}

	public void CallCmdGoUnderwater()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdGoUnderwater called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdGoUnderwater();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdGoUnderwater);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdGoUnderwater");
	}

	public void CallCmdLandOnLand()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdLandOnLand called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdLandOnLand();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdLandOnLand);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdLandOnLand");
	}

	public void CallCmdKnockBack(NetworkInstanceId otherAgentNetID, Quaternion myAngle, int damageAmount)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdKnockBack called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdKnockBack(otherAgentNetID, myAngle, damageAmount);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdKnockBack);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentNetID);
		networkWriter.Write(myAngle);
		networkWriter.WritePackedUInt32((uint)damageAmount);
		base.SendCommandInternal(networkWriter, 0, "CmdKnockBack");
	}

	public void CallCmdInteract(NetworkInstanceId myNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdInteract called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdInteract(myNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdInteract);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdInteract");
	}

	public void CallCmdInteractSimpleObject(Vector2 objectPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdInteractSimpleObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdInteractSimpleObject(objectPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdInteractSimpleObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		base.SendCommandInternal(networkWriter, 0, "CmdInteractSimpleObject");
	}

	public void CallCmdInteractFar(NetworkInstanceId myNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdInteractFar called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdInteractFar(myNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdInteractFar);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdInteractFar");
	}

	public void CallCmdStopInteract(NetworkInstanceId myNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopInteract called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopInteract(myNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStopInteract);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdStopInteract");
	}

	public void CallCmdStopInteractSimpleObject(Vector2 objectPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopInteractSimpleObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopInteractSimpleObject(objectPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStopInteractSimpleObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		base.SendCommandInternal(networkWriter, 0, "CmdStopInteractSimpleObject");
	}

	public void CallCmdBecomeHidden()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBecomeHidden called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBecomeHidden();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBecomeHidden);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdBecomeHidden");
	}

	public void CallCmdBecomeNotHidden()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBecomeNotHidden called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBecomeNotHidden();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBecomeNotHidden);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdBecomeNotHidden");
	}

	public void CallCmdNPCPickUp(NetworkInstanceId agentID, NetworkInstanceId itemID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdNPCPickUp called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdNPCPickUp(agentID, itemID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdNPCPickUp);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(itemID);
		base.SendCommandInternal(networkWriter, 0, "CmdNPCPickUp");
	}

	public void CallCmdStartOperating()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStartOperating called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStartOperating();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStartOperating);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStartOperating");
	}

	public void CallCmdStopOperating()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopOperating called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopOperating();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStopOperating);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStopOperating");
	}

	public void CallCmdObjectAction(NetworkInstanceId objectID, string myAction)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdObjectAction called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdObjectAction(objectID, myAction);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdObjectAction);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		base.SendCommandInternal(networkWriter, 0, "CmdObjectAction");
	}

	public void CallCmdObjectActionExtraString(NetworkInstanceId objectID, string myAction, string extraString)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdObjectActionExtraString called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdObjectActionExtraString(objectID, myAction, extraString);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdObjectActionExtraString);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraString);
		base.SendCommandInternal(networkWriter, 0, "CmdObjectActionExtraString");
	}

	public void CallCmdObjectActionExtraFloat(NetworkInstanceId objectID, string myAction, float extraFloat)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdObjectActionExtraFloat called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdObjectActionExtraFloat(objectID, myAction, extraFloat);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdObjectActionExtraFloat);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraFloat);
		base.SendCommandInternal(networkWriter, 0, "CmdObjectActionExtraFloat");
	}

	public void CallCmdObjectActionExtraObjectID(NetworkInstanceId objectID, string myAction, NetworkInstanceId extraObjectID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdObjectActionExtraObjectID called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdObjectActionExtraObjectID(objectID, myAction, extraObjectID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdObjectActionExtraObjectID);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraObjectID);
		base.SendCommandInternal(networkWriter, 0, "CmdObjectActionExtraObjectID");
	}

	public void CallCmdSpecialAbility(string myAction, NetworkInstanceId affectedObjectID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpecialAbility called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpecialAbility(myAction, affectedObjectID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpecialAbility);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAction);
		networkWriter.Write(affectedObjectID);
		base.SendCommandInternal(networkWriter, 0, "CmdSpecialAbility");
	}

	public void CallCmdEnslaveAnnoy(NetworkInstanceId agentNetID, bool legallyEnslaving)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdEnslaveAnnoy called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdEnslaveAnnoy(agentNetID, legallyEnslaving);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdEnslaveAnnoy);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentNetID);
		networkWriter.Write(legallyEnslaving);
		base.SendCommandInternal(networkWriter, 0, "CmdEnslaveAnnoy");
	}

	public void CallCmdClientUseItem(int itemNetID, string itemName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdClientUseItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdClientUseItem(itemNetID, itemName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdClientUseItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		base.SendCommandInternal(networkWriter, 0, "CmdClientUseItem");
	}

	public void CallCmdGiveFollowersHealth(int healthNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdGiveFollowersHealth called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdGiveFollowersHealth(healthNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdGiveFollowersHealth);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)healthNum);
		base.SendCommandInternal(networkWriter, 0, "CmdGiveFollowersHealth");
	}

	public void CallCmdAgentGoHere(NetworkInstanceId agentID, Vector2 goPos, string jobType)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentGoHere called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentGoHere(agentID, goPos, jobType);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentGoHere);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(goPos);
		networkWriter.Write(jobType);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentGoHere");
	}

	public void CallCmdAgentAttack(NetworkInstanceId agentID, NetworkInstanceId enemyID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentAttack called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentAttack(agentID, enemyID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentAttack);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(enemyID);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentAttack");
	}

	public void CallCmdTakeItemFromChest(NetworkInstanceId chestID, string itemName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTakeItemFromChest called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTakeItemFromChest(chestID, itemName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTakeItemFromChest);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(chestID);
		networkWriter.Write(itemName);
		base.SendCommandInternal(networkWriter, 0, "CmdTakeItemFromChest");
	}

	public void CallCmdTakeItemFromShop(NetworkInstanceId agentID, string itemName, bool specialDatabase)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTakeItemFromShop called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTakeItemFromShop(agentID, itemName, specialDatabase);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTakeItemFromShop);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(itemName);
		networkWriter.Write(specialDatabase);
		base.SendCommandInternal(networkWriter, 0, "CmdTakeItemFromShop");
	}

	public void CallCmdTakeItemFromAgent(NetworkInstanceId agentID, string itemName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTakeItemFromAgent called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTakeItemFromAgent(agentID, itemName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTakeItemFromAgent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(itemName);
		base.SendCommandInternal(networkWriter, 0, "CmdTakeItemFromAgent");
	}

	public void CallCmdSpawnExplosion(NetworkInstanceId agentID, Vector2 explosionPos, byte explosionTypeByte, bool immediateHit, int explosionNetID, bool mustHitOnServer)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnExplosion called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnExplosion(agentID, explosionPos, explosionTypeByte, immediateHit, explosionNetID, mustHitOnServer);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpawnExplosion);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(explosionPos);
		networkWriter.WritePackedUInt32((uint)explosionTypeByte);
		networkWriter.Write(immediateHit);
		networkWriter.WritePackedUInt32((uint)explosionNetID);
		networkWriter.Write(mustHitOnServer);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnExplosion");
	}

	public void CallCmdExplosionHitObject(NetworkInstanceId objectID, int explosionNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdExplosionHitObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdExplosionHitObject(objectID, explosionNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdExplosionHitObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.WritePackedUInt32((uint)explosionNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdExplosionHitObject");
	}

	public void CallCmdExplosionHitObject2(NetworkInstanceId objectID, int explosionNetID, Vector3 knockToPosition, int knockBackStrength, Vector3 otherObjectPos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdExplosionHitObject2 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdExplosionHitObject2(objectID, explosionNetID, knockToPosition, knockBackStrength, otherObjectPos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdExplosionHitObject2);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.WritePackedUInt32((uint)explosionNetID);
		networkWriter.Write(knockToPosition);
		networkWriter.WritePackedUInt32((uint)knockBackStrength);
		networkWriter.Write(otherObjectPos);
		base.SendCommandInternal(networkWriter, 0, "CmdExplosionHitObject2");
	}

	public void CallCmdFireAddTimesDamaged(NetworkInstanceId fireID, int myTimes)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFireAddTimesDamaged called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFireAddTimesDamaged(fireID, myTimes);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdFireAddTimesDamaged);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(fireID);
		networkWriter.WritePackedUInt32((uint)myTimes);
		base.SendCommandInternal(networkWriter, 0, "CmdFireAddTimesDamaged");
	}

	public void CallCmdDestroyFire(NetworkInstanceId fireID, bool puttingOut)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyFire called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyFire(fireID, puttingOut);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDestroyFire);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(fireID);
		networkWriter.Write(puttingOut);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyFire");
	}

	public void CallCmdSpawnFire(Vector2 firePos, NetworkInstanceId burningObjectID, bool noObject, int fireNetID, bool oilFire, bool neverGoOut)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnFire called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnFire(firePos, burningObjectID, noObject, fireNetID, oilFire, neverGoOut);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpawnFire);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(firePos);
		networkWriter.Write(burningObjectID);
		networkWriter.Write(noObject);
		networkWriter.WritePackedUInt32((uint)fireNetID);
		networkWriter.Write(oilFire);
		networkWriter.Write(neverGoOut);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnFire");
	}

	public void CallCmdSpawnFireSimple(Vector2 firePos, int fireNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnFireSimple called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnFireSimple(firePos, fireNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpawnFireSimple);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(firePos);
		networkWriter.WritePackedUInt32((uint)fireNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnFireSimple");
	}

	public void CallCmdSpawnGas(NetworkInstanceId gasObjectID, Vector2 gasPos, string[] gasContentsArray)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnGas called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnGas(gasObjectID, gasPos, gasContentsArray);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpawnGas);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(gasObjectID);
		networkWriter.Write(gasPos);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, gasContentsArray);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnGas");
	}

	public void CallCmdMakeNonFunctional(NetworkInstanceId objectID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMakeNonFunctional called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMakeNonFunctional(objectID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMakeNonFunctional);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		base.SendCommandInternal(networkWriter, 0, "CmdMakeNonFunctional");
	}

	public void CallCmdDestroyItemFromClient(NetworkInstanceId itemID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyItemFromClient called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyItemFromClient(itemID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDestroyItemFromClient);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemID);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyItemFromClient");
	}

	public void CallCmdAddItemsPlayerStart(string[] itemArray, int[] itemNetIDArray)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddItemsPlayerStart called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddItemsPlayerStart(itemArray, itemNetIDArray);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddItemsPlayerStart);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, itemNetIDArray);
		base.SendCommandInternal(networkWriter, 0, "CmdAddItemsPlayerStart");
	}

	public void CallCmdAddTraitsPlayerStart(string[] traitArray, int strength, int endurance, int accuracy, int speed)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddTraitsPlayerStart called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddTraitsPlayerStart(traitArray, strength, endurance, accuracy, speed);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddTraitsPlayerStart);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, traitArray);
		networkWriter.WritePackedUInt32((uint)strength);
		networkWriter.WritePackedUInt32((uint)endurance);
		networkWriter.WritePackedUInt32((uint)accuracy);
		networkWriter.WritePackedUInt32((uint)speed);
		base.SendCommandInternal(networkWriter, 0, "CmdAddTraitsPlayerStart");
	}

	public void CallCmdAddItem(int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool canHaveExtraAmmo)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		networkWriter.WritePackedUInt32((uint)slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		networkWriter.Write(itemType);
		networkWriter.Write(isWeapon);
		networkWriter.WritePackedUInt32((uint)tiedToItemCode);
		networkWriter.Write(identifiedContents);
		networkWriter.WritePackedUInt32((uint)specificChunk);
		networkWriter.WritePackedUInt32((uint)specificSector);
		networkWriter.Write(canHaveExtraAmmo);
		base.SendCommandInternal(networkWriter, 0, "CmdAddItem");
	}

	public void CallCmdGiveItem(int amountAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, NetworkInstanceId otherAgentID, bool canHaveExtraAmmo)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdGiveItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdGiveItem(amountAfterDrop, itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, otherAgentID, canHaveExtraAmmo);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdGiveItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)amountAfterDrop);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		networkWriter.WritePackedUInt32((uint)slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		networkWriter.Write(itemType);
		networkWriter.Write(isWeapon);
		networkWriter.WritePackedUInt32((uint)tiedToItemCode);
		networkWriter.Write(identifiedContents);
		networkWriter.WritePackedUInt32((uint)specificChunk);
		networkWriter.WritePackedUInt32((uint)specificSector);
		networkWriter.Write(otherAgentID);
		networkWriter.Write(canHaveExtraAmmo);
		base.SendCommandInternal(networkWriter, 0, "CmdGiveItem");
	}

	public void CallCmdTakeItemFromPlayer(int amountAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, NetworkInstanceId otherAgentID, int stoleItemCount, bool canHaveExtraAmmo)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTakeItemFromPlayer called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTakeItemFromPlayer(amountAfterDrop, itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, otherAgentID, stoleItemCount, canHaveExtraAmmo);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTakeItemFromPlayer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)amountAfterDrop);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		networkWriter.WritePackedUInt32((uint)slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		networkWriter.Write(itemType);
		networkWriter.Write(isWeapon);
		networkWriter.WritePackedUInt32((uint)tiedToItemCode);
		networkWriter.Write(identifiedContents);
		networkWriter.WritePackedUInt32((uint)specificChunk);
		networkWriter.WritePackedUInt32((uint)specificSector);
		networkWriter.Write(otherAgentID);
		networkWriter.WritePackedUInt32((uint)stoleItemCount);
		networkWriter.Write(canHaveExtraAmmo);
		base.SendCommandInternal(networkWriter, 0, "CmdTakeItemFromPlayer");
	}

	public void CallCmdTakeItemFromPlayerFail(NetworkInstanceId otherAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTakeItemFromPlayerFail called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTakeItemFromPlayerFail(otherAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTakeItemFromPlayerFail);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdTakeItemFromPlayerFail");
	}

	public void CallCmdDropItem(int amountToDrop, int amountAfterDrop, bool actionsAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, Vector2 teleportingItemLocation, bool canHaveExtraAmmo)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDropItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDropItem(amountToDrop, amountAfterDrop, actionsAfterDrop, itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, teleportingItemLocation, canHaveExtraAmmo);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDropItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)amountToDrop);
		networkWriter.WritePackedUInt32((uint)amountAfterDrop);
		networkWriter.Write(actionsAfterDrop);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		networkWriter.WritePackedUInt32((uint)slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		networkWriter.Write(itemType);
		networkWriter.Write(isWeapon);
		networkWriter.WritePackedUInt32((uint)tiedToItemCode);
		networkWriter.Write(identifiedContents);
		networkWriter.WritePackedUInt32((uint)specificChunk);
		networkWriter.WritePackedUInt32((uint)specificSector);
		networkWriter.Write(teleportingItemLocation);
		networkWriter.Write(canHaveExtraAmmo);
		base.SendCommandInternal(networkWriter, 0, "CmdDropItem");
	}

	public void CallCmdSpillItem(int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool canHaveExtraAmmo)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpillItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpillItem(itemNetID, itemName, itemCount, contentsArray, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpillItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		networkWriter.WritePackedUInt32((uint)slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		networkWriter.Write(itemType);
		networkWriter.Write(isWeapon);
		networkWriter.WritePackedUInt32((uint)tiedToItemCode);
		networkWriter.Write(identifiedContents);
		networkWriter.WritePackedUInt32((uint)specificChunk);
		networkWriter.WritePackedUInt32((uint)specificSector);
		networkWriter.Write(canHaveExtraAmmo);
		base.SendCommandInternal(networkWriter, 0, "CmdSpillItem");
	}

	public void CallCmdSpillMultipleItems(int[] itemNetID, string[] itemName, int[] itemCount, string[] contentsArray, string[] contentsArray2, string[] contentsArray3, int[] chunksArray, int[] sectorsArray, int[] slotNumber, bool notNew, bool puttingBack, string[] itemType, bool[] isWeapon, int[] tiedToItemCode, bool[] identifiedContents, int[] specificChunk, int[] specificSector, bool[] canHaveExtraAmmo)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpillMultipleItems called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpillMultipleItems(itemNetID, itemName, itemCount, contentsArray, contentsArray2, contentsArray3, chunksArray, sectorsArray, slotNumber, notNew, puttingBack, itemType, isWeapon, tiedToItemCode, identifiedContents, specificChunk, specificSector, canHaveExtraAmmo);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpillMultipleItems);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, itemNetID);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemName);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray2);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray3);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemType);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, isWeapon);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, tiedToItemCode);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, identifiedContents);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, specificChunk);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, specificSector);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, canHaveExtraAmmo);
		base.SendCommandInternal(networkWriter, 0, "CmdSpillMultipleItems");
	}

	public void CallCmdDestroyInvItem(int itemNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyInvItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyInvItem(itemNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDestroyInvItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyInvItem");
	}

	public void CallCmdDestroyInvItemByName(string invItemName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyInvItemByName called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyInvItemByName(invItemName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDestroyInvItemByName);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(invItemName);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyInvItemByName");
	}

	public void CallCmdDepleteMelee(NetworkInstanceId agentID, int amount)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDepleteMelee called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDepleteMelee(agentID, amount);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDepleteMelee);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.WritePackedUInt32((uint)amount);
		base.SendCommandInternal(networkWriter, 0, "CmdDepleteMelee");
	}

	public void CallCmdEquipItem(string itemName, bool sfx)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdEquipItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdEquipItem(itemName, sfx);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdEquipItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		networkWriter.Write(sfx);
		base.SendCommandInternal(networkWriter, 0, "CmdEquipItem");
	}

	public void CallCmdEquipItemWithContent(string itemName, string[] itemContent, bool sfx)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdEquipItemWithContent called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdEquipItemWithContent(itemName, itemContent, sfx);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdEquipItemWithContent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemContent);
		networkWriter.Write(sfx);
		base.SendCommandInternal(networkWriter, 0, "CmdEquipItemWithContent");
	}

	public void CallCmdEquipTossItem(string itemName, string spriteName, NetworkInstanceId hoistingObjectID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdEquipTossItem called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdEquipTossItem(itemName, spriteName, hoistingObjectID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdEquipTossItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		networkWriter.Write(spriteName);
		networkWriter.Write(hoistingObjectID);
		base.SendCommandInternal(networkWriter, 0, "CmdEquipTossItem");
	}

	public void CallCmdUnequipArmor()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdUnequipArmor called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdUnequipArmor();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdUnequipArmor);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdUnequipArmor");
	}

	public void CallCmdUnequipArmorHead()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdUnequipArmorHead called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdUnequipArmorHead();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdUnequipArmorHead);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdUnequipArmorHead");
	}

	public void CallCmdHideGun()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdHideGun called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdHideGun();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdHideGun);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdHideGun");
	}

	public void CallCmdSetStrength(int strengthNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetStrength called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetStrength(strengthNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetStrength);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)strengthNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetStrength");
	}

	public void CallCmdSetStrengthBackup(int strengthNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetStrengthBackup called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetStrengthBackup(strengthNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetStrengthBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)strengthNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetStrengthBackup");
	}

	public void CallCmdSetAccuracy(int accuracyNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetAccuracy called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetAccuracy(accuracyNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetAccuracy);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)accuracyNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetAccuracy");
	}

	public void CallCmdSetAccuracyBackup(int accuracyNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetAccuracyBackup called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetAccuracyBackup(accuracyNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetAccuracyBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)accuracyNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetAccuracyBackup");
	}

	public void CallCmdSetEndurance(int enduranceNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetEndurance called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetEndurance(enduranceNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetEndurance);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)enduranceNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetEndurance");
	}

	public void CallCmdSetEnduranceBackup(int enduranceNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetEnduranceBackup called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetEnduranceBackup(enduranceNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetEnduranceBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)enduranceNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetEnduranceBackup");
	}

	public void CallCmdSetSpeed(int speedNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetSpeed called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetSpeed(speedNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetSpeed);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)speedNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetSpeed");
	}

	public void CallCmdSetSpeedBackup(int speedNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetSpeedBackup called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetSpeedBackup(speedNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetSpeedBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)speedNum);
		base.SendCommandInternal(networkWriter, 0, "CmdSetSpeedBackup");
	}

	public void CallCmdChangeHealth(int healthNum, string damagerObjectName, int finalHealthNum, byte extraVar)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdChangeHealth called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdChangeHealth(healthNum, damagerObjectName, finalHealthNum, extraVar);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdChangeHealth);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)healthNum);
		networkWriter.Write(damagerObjectName);
		networkWriter.WritePackedUInt32((uint)finalHealthNum);
		networkWriter.WritePackedUInt32((uint)extraVar);
		base.SendCommandInternal(networkWriter, 0, "CmdChangeHealth");
	}

	public void CallCmdChangeHealthNPC(NetworkInstanceId agentID, int healthNum, string damagerObjectName, int finalHealthNum, byte extraVar, NetworkInstanceId justHitByID, string deathMethod)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdChangeHealthNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdChangeHealthNPC(agentID, healthNum, damagerObjectName, finalHealthNum, extraVar, justHitByID, deathMethod);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdChangeHealthNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.WritePackedUInt32((uint)healthNum);
		networkWriter.Write(damagerObjectName);
		networkWriter.WritePackedUInt32((uint)finalHealthNum);
		networkWriter.WritePackedUInt32((uint)extraVar);
		networkWriter.Write(justHitByID);
		networkWriter.Write(deathMethod);
		base.SendCommandInternal(networkWriter, 0, "CmdChangeHealthNPC");
	}

	public void CallCmdChangePlayerHealthBar(float myHealth)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdChangePlayerHealthBar called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdChangePlayerHealthBar(myHealth);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdChangePlayerHealthBar);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myHealth);
		base.SendCommandInternal(networkWriter, 0, "CmdChangePlayerHealthBar");
	}

	public void CallCmdChangeHealthMax(int healthMax)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdChangeHealthMax called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdChangeHealthMax(healthMax);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdChangeHealthMax);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)healthMax);
		base.SendCommandInternal(networkWriter, 0, "CmdChangeHealthMax");
	}

	public void CallCmdDamageObject(NetworkInstanceId objectID, int damageVal)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDamageObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDamageObject(objectID, damageVal);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDamageObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.WritePackedUInt32((uint)damageVal);
		base.SendCommandInternal(networkWriter, 0, "CmdDamageObject");
	}

	public void CallCmdDamageObjectNPC(NetworkInstanceId agentID, NetworkInstanceId objectID, int damageVal)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDamageObjectNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDamageObjectNPC(agentID, objectID, damageVal);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDamageObjectNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(objectID);
		networkWriter.WritePackedUInt32((uint)damageVal);
		base.SendCommandInternal(networkWriter, 0, "CmdDamageObjectNPC");
	}

	public void CallCmdDamageSimpleObject(Vector2 objectPos, int damageVal)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDamageSimpleObject called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDamageSimpleObject(objectPos, damageVal);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDamageSimpleObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		networkWriter.WritePackedUInt32((uint)damageVal);
		base.SendCommandInternal(networkWriter, 0, "CmdDamageSimpleObject");
	}

	public void CallCmdAddSpecialAbility(string abilityName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddSpecialAbility called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddSpecialAbility(abilityName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddSpecialAbility);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(abilityName);
		base.SendCommandInternal(networkWriter, 0, "CmdAddSpecialAbility");
	}

	public void CallCmdAddTrait(string traitName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddTrait called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddTrait(traitName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddTrait);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(traitName);
		base.SendCommandInternal(networkWriter, 0, "CmdAddTrait");
	}

	public void CallCmdRemoveTrait(string traitName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRemoveTrait called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRemoveTrait(traitName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRemoveTrait);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(traitName);
		base.SendCommandInternal(networkWriter, 0, "CmdRemoveTrait");
	}

	public void CallCmdRetrieveTraits(NetworkInstanceId myAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRetrieveTraits called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRetrieveTraits(myAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRetrieveTraits);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdRetrieveTraits");
	}

	public void CallCmdAddStatusEffect(string statusEffectName, NetworkInstanceId causingAgentID, bool showText, bool dontPrevent, int specificTime)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddStatusEffect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddStatusEffect(statusEffectName, causingAgentID, showText, dontPrevent, specificTime);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddStatusEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(statusEffectName);
		networkWriter.Write(causingAgentID);
		networkWriter.Write(showText);
		networkWriter.Write(dontPrevent);
		networkWriter.WritePackedUInt32((uint)specificTime);
		base.SendCommandInternal(networkWriter, 0, "CmdAddStatusEffect");
	}

	public void CallCmdAddStatusEffectNPC(NetworkInstanceId agentID, string statusEffectName, NetworkInstanceId causingAgentID, bool showText, bool dontPrevent, int specificTime)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddStatusEffectNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddStatusEffectNPC(agentID, statusEffectName, causingAgentID, showText, dontPrevent, specificTime);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddStatusEffectNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(statusEffectName);
		networkWriter.Write(causingAgentID);
		networkWriter.Write(showText);
		networkWriter.Write(dontPrevent);
		networkWriter.WritePackedUInt32((uint)specificTime);
		base.SendCommandInternal(networkWriter, 0, "CmdAddStatusEffectNPC");
	}

	public void CallCmdRemoveStatusEffect(string statusEffectName, bool showText)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRemoveStatusEffect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRemoveStatusEffect(statusEffectName, showText);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRemoveStatusEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(statusEffectName);
		networkWriter.Write(showText);
		base.SendCommandInternal(networkWriter, 0, "CmdRemoveStatusEffect");
	}

	public void CallCmdBecomeSuperSpecial()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBecomeSuperSpecial called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBecomeSuperSpecial();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBecomeSuperSpecial);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdBecomeSuperSpecial");
	}

	public void CallCmdSetSuperSpecial(bool isSuperSpecial)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetSuperSpecial called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetSuperSpecial(isSuperSpecial);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetSuperSpecial);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(isSuperSpecial);
		base.SendCommandInternal(networkWriter, 0, "CmdSetSuperSpecial");
	}

	public void CallCmdEnterBox()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdEnterBox called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdEnterBox();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdEnterBox);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdEnterBox");
	}

	public void CallCmdExitBox()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdExitBox called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdExitBox();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdExitBox);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdExitBox");
	}

	public void CallCmdTeleport(Vector3 pos, bool bringOthers)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTeleport called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTeleport(pos, bringOthers);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTeleport);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		networkWriter.Write(bringOthers);
		base.SendCommandInternal(networkWriter, 0, "CmdTeleport");
	}

	public void CallCmdTeleportEffects(Vector3 pos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTeleportEffects called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTeleportEffects(pos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTeleportEffects);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		base.SendCommandInternal(networkWriter, 0, "CmdTeleportEffects");
	}

	public void CallCmdTeleportReturnEffects(Vector3 pos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdTeleportReturnEffects called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdTeleportReturnEffects(pos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdTeleportReturnEffects);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		base.SendCommandInternal(networkWriter, 0, "CmdTeleportReturnEffects");
	}

	public void CallCmdGib(int gibType)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdGib called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdGib(gibType);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdGib);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)gibType);
		base.SendCommandInternal(networkWriter, 0, "CmdGib");
	}

	public void CallCmdDisappearEndOfLevel()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDisappearEndOfLevel called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDisappearEndOfLevel();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDisappearEndOfLevel);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdDisappearEndOfLevel");
	}

	public void CallCmdDisappear()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDisappear called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDisappear();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDisappear);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdDisappear");
	}

	public void CallCmdDisappearNoDead()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDisappearNoDead called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDisappearNoDead();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDisappearNoDead);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdDisappearNoDead");
	}

	public void CallCmdMechDisappear()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMechDisappear called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMechDisappear();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMechDisappear);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdMechDisappear");
	}

	public void CallCmdSetupDeath(bool knockedOut, bool arrested, bool resurrect)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetupDeath called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetupDeath(knockedOut, arrested, resurrect);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetupDeath);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(knockedOut);
		networkWriter.Write(arrested);
		networkWriter.Write(resurrect);
		base.SendCommandInternal(networkWriter, 0, "CmdSetupDeath");
	}

	public void CallCmdSetupDeathNPC(NetworkInstanceId myAgentID, bool knockedOut, bool arrested, bool resurrect)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetupDeathNPC called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetupDeathNPC(myAgentID, knockedOut, arrested, resurrect);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetupDeathNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.Write(knockedOut);
		networkWriter.Write(arrested);
		networkWriter.Write(resurrect);
		base.SendCommandInternal(networkWriter, 0, "CmdSetupDeathNPC");
	}

	public void CallCmdDieAfterKnockout()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDieAfterKnockout called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDieAfterKnockout();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDieAfterKnockout);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdDieAfterKnockout");
	}

	public void CallCmdRespawnAsGhost()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRespawnAsGhost called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRespawnAsGhost();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRespawnAsGhost);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdRespawnAsGhost");
	}

	public void CallCmdReturnFromGhost(int myHealth)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdReturnFromGhost called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdReturnFromGhost(myHealth);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdReturnFromGhost);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myHealth);
		base.SendCommandInternal(networkWriter, 0, "CmdReturnFromGhost");
	}

	public void CallCmdReturnFromGhost2(NetworkInstanceId myAgentID, int myHealth)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdReturnFromGhost2 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdReturnFromGhost2(myAgentID, myHealth);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdReturnFromGhost2);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.WritePackedUInt32((uint)myHealth);
		base.SendCommandInternal(networkWriter, 0, "CmdReturnFromGhost2");
	}

	public void CallCmdResurrectFromKnockout(NetworkInstanceId myAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdResurrectFromKnockout called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdResurrectFromKnockout(myAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdResurrectFromKnockout);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdResurrectFromKnockout");
	}

	public void CallCmdResurrect(bool wasKnockedOut, int agentHealth, bool isZombie)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdResurrect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdResurrect(wasKnockedOut, agentHealth, isZombie);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdResurrect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(wasKnockedOut);
		networkWriter.WritePackedUInt32((uint)agentHealth);
		networkWriter.Write(isZombie);
		base.SendCommandInternal(networkWriter, 0, "CmdResurrect");
	}

	public void CallCmdFellInHole()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFellInHole called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFellInHole();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdFellInHole);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdFellInHole");
	}

	public void CallCmdFreeSlave(NetworkInstanceId myAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFreeSlave called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFreeSlave(myAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdFreeSlave);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdFreeSlave");
	}

	public void CallCmdRetrieveUsedChunks()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRetrieveUsedChunks called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRetrieveUsedChunks();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRetrieveUsedChunks);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdRetrieveUsedChunks");
	}

	public void CallCmdDestroyWall(Vector2[] wallPos, Vector2[] objectPos, bool burntDown, bool makeNoise, NetworkInstanceId myAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDestroyWall called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDestroyWall(wallPos, objectPos, burntDown, makeNoise, myAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDestroyWall);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, wallPos);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, objectPos);
		networkWriter.Write(burntDown);
		networkWriter.Write(makeNoise);
		networkWriter.Write(myAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdDestroyWall");
	}

	public void CallCmdSayDialogue(string type, bool importantText, NetworkInstanceId agentNetID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSayDialogue called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSayDialogue(type, importantText, agentNetID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSayDialogue);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(type);
		networkWriter.Write(importantText);
		networkWriter.Write(agentNetID);
		base.SendCommandInternal(networkWriter, 0, "CmdSayDialogue");
	}

	public void CallCmdSendChatAnnouncement(string myMessage, string myMessage2, string myMessage3, int myMessage4)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSendChatAnnouncement called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSendChatAnnouncement(myMessage, myMessage2, myMessage3, myMessage4);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSendChatAnnouncement);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myMessage);
		networkWriter.Write(myMessage2);
		networkWriter.Write(myMessage3);
		networkWriter.WritePackedUInt32((uint)myMessage4);
		base.SendCommandInternal(networkWriter, 0, "CmdSendChatAnnouncement");
	}

	public void CallCmdSendChatMessage(string myMessage)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSendChatMessage called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSendChatMessage(myMessage);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSendChatMessage);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myMessage);
		base.SendCommandInternal(networkWriter, 0, "CmdSendChatMessage");
	}

	public void CallCmdSendChatMessageEmote(string myMessage)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSendChatMessageEmote called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSendChatMessageEmote(myMessage);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSendChatMessageEmote);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myMessage);
		base.SendCommandInternal(networkWriter, 0, "CmdSendChatMessageEmote");
	}

	public void CallCmdOwnCheckPosition(Vector2 myPosition, int strikes)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdOwnCheckPosition called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdOwnCheckPosition(myPosition, strikes);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdOwnCheckPosition);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myPosition);
		networkWriter.WritePackedUInt32((uint)strikes);
		base.SendCommandInternal(networkWriter, 0, "CmdOwnCheckPosition");
	}

	public void CallCmdOwnCheck(NetworkInstanceId affectedGameObjectID, int ownCheckNum, int strikes, int fireID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdOwnCheck called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdOwnCheck(affectedGameObjectID, ownCheckNum, strikes, fireID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdOwnCheck);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(affectedGameObjectID);
		networkWriter.WritePackedUInt32((uint)ownCheckNum);
		networkWriter.WritePackedUInt32((uint)strikes);
		networkWriter.WritePackedUInt32((uint)fireID);
		base.SendCommandInternal(networkWriter, 0, "CmdOwnCheck");
	}

	public void CallCmdOwnCheckWall(Vector2 wallPos, int ownCheckNum, int strikes, int fireID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdOwnCheckWall called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdOwnCheckWall(wallPos, ownCheckNum, strikes, fireID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdOwnCheckWall);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(wallPos);
		networkWriter.WritePackedUInt32((uint)ownCheckNum);
		networkWriter.WritePackedUInt32((uint)strikes);
		networkWriter.WritePackedUInt32((uint)fireID);
		base.SendCommandInternal(networkWriter, 0, "CmdOwnCheckWall");
	}

	public void CallCmdOwnCheckSlaveOwners(NetworkInstanceId slaveID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdOwnCheckSlaveOwners called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdOwnCheckSlaveOwners(slaveID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdOwnCheckSlaveOwners);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(slaveID);
		base.SendCommandInternal(networkWriter, 0, "CmdOwnCheckSlaveOwners");
	}

	public void CallCmdFollowerAlert(NetworkInstanceId otherAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFollowerAlert called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFollowerAlert(otherAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdFollowerAlert);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdFollowerAlert");
	}

	public void CallCmdMindControl(NetworkInstanceId otherAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdMindControl called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdMindControl(otherAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdMindControl);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdMindControl");
	}

	public void CallCmdStopMindControl(NetworkInstanceId otherAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopMindControl called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopMindControl(otherAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStopMindControl);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdStopMindControl");
	}

	public void CallCmdStopAgentsUnderMindControl()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStopAgentsUnderMindControl called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStopAgentsUnderMindControl();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStopAgentsUnderMindControl);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStopAgentsUnderMindControl");
	}

	public void CallCmdSpawnNoise(Vector2 noisePos, float noiseVolume, NetworkInstanceId sourceObjectID, string noiseType, NetworkInstanceId searchAgentSourceID, bool dontAttract, NetworkInstanceId targetAgentID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnNoise called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnNoise(noisePos, noiseVolume, sourceObjectID, noiseType, searchAgentSourceID, dontAttract, targetAgentID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpawnNoise);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(noisePos);
		networkWriter.Write(noiseVolume);
		networkWriter.Write(sourceObjectID);
		networkWriter.Write(noiseType);
		networkWriter.Write(searchAgentSourceID);
		networkWriter.Write(dontAttract);
		networkWriter.Write(targetAgentID);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnNoise");
	}

	public void CallCmdSpawnAgent(Vector2 spawnLocation, NetworkInstanceId cameFromAgentID, string agentType, string spawnType)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnAgent called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnAgent(spawnLocation, cameFromAgentID, agentType, spawnType);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpawnAgent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(spawnLocation);
		networkWriter.Write(cameFromAgentID);
		networkWriter.Write(agentType);
		networkWriter.Write(spawnType);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnAgent");
	}

	public void CallCmdSpawnAssassins(int myDebt)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSpawnAssassins called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSpawnAssassins(myDebt);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSpawnAssassins);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myDebt);
		base.SendCommandInternal(networkWriter, 0, "CmdSpawnAssassins");
	}

	public void CallCmdPlayObjectAnim(NetworkInstanceId objectID, int animNum)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdPlayObjectAnim called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdPlayObjectAnim(objectID, animNum);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdPlayObjectAnim);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.WritePackedUInt32((uint)animNum);
		base.SendCommandInternal(networkWriter, 0, "CmdPlayObjectAnim");
	}

	public void CallCmdAgentFlash()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAgentFlash called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAgentFlash();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAgentFlash);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdAgentFlash");
	}

	public void CallCmdScreenEffect(byte effectNameByte)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdScreenEffect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdScreenEffect(effectNameByte);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdScreenEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)effectNameByte);
		base.SendCommandInternal(networkWriter, 0, "CmdScreenEffect");
	}

	public void CallCmdRetrieveLoadLevelStuff()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRetrieveLoadLevelStuff called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRetrieveLoadLevelStuff();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRetrieveLoadLevelStuff);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdRetrieveLoadLevelStuff");
	}

	public void CallCmdRetrieveLoadLevelStuff3()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRetrieveLoadLevelStuff3 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRetrieveLoadLevelStuff3();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRetrieveLoadLevelStuff3);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdRetrieveLoadLevelStuff3");
	}

	public void CallCmdRetrieveLoadLevelStuff4()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRetrieveLoadLevelStuff4 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRetrieveLoadLevelStuff4();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRetrieveLoadLevelStuff4);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdRetrieveLoadLevelStuff4");
	}

	public void CallCmdRetrieveLoadLevelStuff5()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRetrieveLoadLevelStuff5 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRetrieveLoadLevelStuff5();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRetrieveLoadLevelStuff5);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdRetrieveLoadLevelStuff5");
	}

	public void CallCmdAcceptQuest()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAcceptQuest called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAcceptQuest();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAcceptQuest);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdAcceptQuest");
	}

	public void CallCmdCompleteQuest()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdCompleteQuest called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdCompleteQuest();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdCompleteQuest);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdCompleteQuest");
	}

	public void CallCmdAddBigQuestPoints(string pointsType)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdAddBigQuestPoints called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdAddBigQuestPoints(pointsType);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdAddBigQuestPoints);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pointsType);
		base.SendCommandInternal(networkWriter, 0, "CmdAddBigQuestPoints");
	}

	public void CallCmdFinishLevel()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFinishLevel called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFinishLevel();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdFinishLevel);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdFinishLevel");
	}

	public void CallCmdFinishLevelRealMult()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFinishLevelRealMult called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFinishLevelRealMult();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdFinishLevelRealMult);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdFinishLevelRealMult");
	}

	public void CallCmdLoadSavedClient(string characterName, string[] traitArray, string[] statusEffectArray, string[] invItemArray, bool superSpecial)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdLoadSavedClient called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdLoadSavedClient(characterName, traitArray, statusEffectArray, invItemArray, superSpecial);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdLoadSavedClient);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, traitArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, statusEffectArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, invItemArray);
		networkWriter.Write(superSpecial);
		base.SendCommandInternal(networkWriter, 0, "CmdLoadSavedClient");
	}

	public void CallCmdCharacterSelected(string characterName, bool finishedBigQuest)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdCharacterSelected called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdCharacterSelected(characterName, finishedBigQuest);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdCharacterSelected);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		networkWriter.Write(finishedBigQuest);
		base.SendCommandInternal(networkWriter, 0, "CmdCharacterSelected");
	}

	public void CallCmdCharacterSelectedCustom(string characterName, string realName, string bodyType, string bodyColorName, string myHairType, string hairColorName, string facialHair, string skinColorName, string legsColorName, string eyesType, string eyesColorName, string startingHeadPiece, bool exceededPoints, string[] traitArray, string[] statusEffectArray, int strength, int endurance, int accuracy, int speed, string bigQuest)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdCharacterSelectedCustom called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdCharacterSelectedCustom(characterName, realName, bodyType, bodyColorName, myHairType, hairColorName, facialHair, skinColorName, legsColorName, eyesType, eyesColorName, startingHeadPiece, exceededPoints, traitArray, statusEffectArray, strength, endurance, accuracy, speed, bigQuest);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdCharacterSelectedCustom);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		networkWriter.Write(realName);
		networkWriter.Write(bodyType);
		networkWriter.Write(bodyColorName);
		networkWriter.Write(myHairType);
		networkWriter.Write(hairColorName);
		networkWriter.Write(facialHair);
		networkWriter.Write(skinColorName);
		networkWriter.Write(legsColorName);
		networkWriter.Write(eyesType);
		networkWriter.Write(eyesColorName);
		networkWriter.Write(startingHeadPiece);
		networkWriter.Write(exceededPoints);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, traitArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, statusEffectArray);
		networkWriter.WritePackedUInt32((uint)strength);
		networkWriter.WritePackedUInt32((uint)endurance);
		networkWriter.WritePackedUInt32((uint)accuracy);
		networkWriter.WritePackedUInt32((uint)speed);
		networkWriter.Write(bigQuest);
		base.SendCommandInternal(networkWriter, 0, "CmdCharacterSelectedCustom");
	}

	public void CallCmdCharacterSelectedInitial(string characterName, bool finishedBigQuest)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdCharacterSelectedInitial called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdCharacterSelectedInitial(characterName, finishedBigQuest);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdCharacterSelectedInitial);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		networkWriter.Write(finishedBigQuest);
		base.SendCommandInternal(networkWriter, 0, "CmdCharacterSelectedInitial");
	}

	public void CallCmdCharacterSelectedInitialCustom(string characterName, string realName, string bodyType, string bodyColorName, string myHairType, string hairColorName, string facialHair, string skinColorName, string legsColorName, string eyesType, string eyesColorName, string startingHeadPiece, bool exceededPoints, string[] traitArray, int strength, int endurance, int accuracy, int speed, string bigQuest)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdCharacterSelectedInitialCustom called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdCharacterSelectedInitialCustom(characterName, realName, bodyType, bodyColorName, myHairType, hairColorName, facialHair, skinColorName, legsColorName, eyesType, eyesColorName, startingHeadPiece, exceededPoints, traitArray, strength, endurance, accuracy, speed, bigQuest);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdCharacterSelectedInitialCustom);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		networkWriter.Write(realName);
		networkWriter.Write(bodyType);
		networkWriter.Write(bodyColorName);
		networkWriter.Write(myHairType);
		networkWriter.Write(hairColorName);
		networkWriter.Write(facialHair);
		networkWriter.Write(skinColorName);
		networkWriter.Write(legsColorName);
		networkWriter.Write(eyesType);
		networkWriter.Write(eyesColorName);
		networkWriter.Write(startingHeadPiece);
		networkWriter.Write(exceededPoints);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, traitArray);
		networkWriter.WritePackedUInt32((uint)strength);
		networkWriter.WritePackedUInt32((uint)endurance);
		networkWriter.WritePackedUInt32((uint)accuracy);
		networkWriter.WritePackedUInt32((uint)speed);
		networkWriter.Write(bigQuest);
		base.SendCommandInternal(networkWriter, 0, "CmdCharacterSelectedInitialCustom");
	}

	public void CallCmdForceShowCharacterSelect(string floorName)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdForceShowCharacterSelect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdForceShowCharacterSelect(floorName);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdForceShowCharacterSelect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(floorName);
		base.SendCommandInternal(networkWriter, 0, "CmdForceShowCharacterSelect");
	}

	public void CallCmdForceHideCharacterSelect()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdForceHideCharacterSelect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdForceHideCharacterSelect();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdForceHideCharacterSelect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdForceHideCharacterSelect");
	}

	public void CallCmdCheckIfOnHomeBaseCharacterSelect()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdCheckIfOnHomeBaseCharacterSelect called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdCheckIfOnHomeBaseCharacterSelect();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdCheckIfOnHomeBaseCharacterSelect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdCheckIfOnHomeBaseCharacterSelect");
	}

	public void CallCmdFinalCheckBeforSceneChange()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdFinalCheckBeforSceneChange called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdFinalCheckBeforSceneChange();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdFinalCheckBeforSceneChange);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdFinalCheckBeforSceneChange");
	}

	public void CallCmdPlayerReady(float myHealth, bool myGhost)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdPlayerReady called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdPlayerReady(myHealth, myGhost);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdPlayerReady);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myHealth);
		networkWriter.Write(myGhost);
		base.SendCommandInternal(networkWriter, 0, "CmdPlayerReady");
	}

	public void CallCmdReadyForObjects()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdReadyForObjects called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdReadyForObjects();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdReadyForObjects);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdReadyForObjects");
	}

	public void CallCmdSwitchCameraAtExit()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSwitchCameraAtExit called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSwitchCameraAtExit();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSwitchCameraAtExit);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdSwitchCameraAtExit");
	}

	public void CallCmdSwitchCameraForNetworkVisibility(int myPlayerColor)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSwitchCameraForNetworkVisibility called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSwitchCameraForNetworkVisibility(myPlayerColor);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSwitchCameraForNetworkVisibility);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myPlayerColor);
		base.SendCommandInternal(networkWriter, 0, "CmdSwitchCameraForNetworkVisibility");
	}

	public void CallCmdDemoOver()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDemoOver called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDemoOver();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDemoOver);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdDemoOver");
	}

	public void CallCmdGetContinues()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdGetContinues called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdGetContinues();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdGetContinues);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdGetContinues");
	}

	public void CallCmdQuitToMainMenu()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdQuitToMainMenu called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdQuitToMainMenu();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdQuitToMainMenu);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdQuitToMainMenu");
	}

	public void CallCmdExitLevel()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdExitLevel called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdExitLevel();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdExitLevel);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdExitLevel");
	}

	public void CallCmdStartWithFollowers()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStartWithFollowers called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStartWithFollowers();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStartWithFollowers);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStartWithFollowers");
	}

	public void CallCmdStartWithFollowers2()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStartWithFollowers2 called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStartWithFollowers2();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStartWithFollowers2);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStartWithFollowers2");
	}

	public void CallCmdStartWithFollowersBodyguard()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStartWithFollowersBodyguard called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStartWithFollowersBodyguard();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStartWithFollowersBodyguard);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStartWithFollowersBodyguard");
	}

	public void CallCmdStartWithFollowersMech()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdStartWithFollowersMech called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdStartWithFollowersMech();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdStartWithFollowersMech);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdStartWithFollowersMech");
	}

	public void CallCmdBodyguardedDialogue()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdBodyguardedDialogue called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdBodyguardedDialogue();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdBodyguardedDialogue);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdBodyguardedDialogue");
	}

	public void CallCmdRetrieveSyringes()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdRetrieveSyringes called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdRetrieveSyringes();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdRetrieveSyringes);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdRetrieveSyringes");
	}

	public void CallCmdOpenQuestSheet()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdOpenQuestSheet called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdOpenQuestSheet();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdOpenQuestSheet);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdOpenQuestSheet");
	}

	public void CallCmdCloseQuestSheet()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdCloseQuestSheet called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdCloseQuestSheet();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdCloseQuestSheet);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdCloseQuestSheet");
	}

	public void CallCmdSetBool(byte boolType, bool setting)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetBool called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetBool(boolType, setting);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetBool);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)boolType);
		networkWriter.Write(setting);
		base.SendCommandInternal(networkWriter, 0, "CmdSetBool");
	}

	public void CallCmdSetString(byte stringType, string setting)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetString called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetString(stringType, setting);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetString);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)stringType);
		networkWriter.Write(setting);
		base.SendCommandInternal(networkWriter, 0, "CmdSetString");
	}

	public void CallCmdDontDisconnectMe(string playerUniqueID)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdDontDisconnectMe called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdDontDisconnectMe(playerUniqueID);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdDontDisconnectMe);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playerUniqueID);
		base.SendCommandInternal(networkWriter, 0, "CmdDontDisconnectMe");
	}

	public void CallCmdPingServer()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdPingServer called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdPingServer();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdPingServer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdPingServer");
	}

	public void CallCmdSetMayorTurnover(string myTurnover)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSetMayorTurnover called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSetMayorTurnover(myTurnover);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kCmdCmdSetMayorTurnover);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myTurnover);
		base.SendCommandInternal(networkWriter, 0, "CmdSetMayorTurnover");
	}

	protected static void InvokeRpcRpcAttackMeleeObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAttackMeleeObject called on server.");
			return;
		}
		((ObjectMult)obj).RpcAttackMeleeObject(reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcAttackMeleePos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAttackMeleePos called on server.");
			return;
		}
		((ObjectMult)obj).RpcAttackMeleePos(reader.ReadVector2(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcAttackProjectileObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAttackProjectileObject called on server.");
			return;
		}
		((ObjectMult)obj).RpcAttackProjectileObject(reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAttackProjectilePos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAttackProjectilePos called on server.");
			return;
		}
		((ObjectMult)obj).RpcAttackProjectilePos(reader.ReadVector2(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeRpcRpcStartedFireGhostBlaster(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStartedFireGhostBlaster called on server.");
			return;
		}
		((ObjectMult)obj).RpcStartedFireGhostBlaster();
	}

	protected static void InvokeRpcRpcAttackProjectilePosMore(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAttackProjectilePosMore called on server.");
			return;
		}
		((ObjectMult)obj).RpcAttackProjectilePosMore(GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), GeneratedNetworkCode._ReadArrayInt32_None(reader));
	}

	protected static void InvokeRpcRpcStopHoldAttack(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopHoldAttack called on server.");
			return;
		}
		((ObjectMult)obj).RpcStopHoldAttack();
	}

	protected static void InvokeRpcRpcSendHoldAttackAimPoint(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSendHoldAttackAimPoint called on server.");
			return;
		}
		((ObjectMult)obj).RpcSendHoldAttackAimPoint(reader.ReadVector2());
	}

	protected static void InvokeRpcRpcThrowItemAtObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcThrowItemAtObject called on server.");
			return;
		}
		((ObjectMult)obj).RpcThrowItemAtObject(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcThrowItemAtPos(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcThrowItemAtPos called on server.");
			return;
		}
		((ObjectMult)obj).RpcThrowItemAtPos(reader.ReadVector2());
	}

	protected static void InvokeRpcRpcMeleeHitObjectFake(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcMeleeHitObjectFake called on server.");
			return;
		}
		((ObjectMult)obj).RpcMeleeHitObjectFake(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcMeleeHitAftermath(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcMeleeHitAftermath called on server.");
			return;
		}
		((ObjectMult)obj).RpcMeleeHitAftermath(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeRpcRpcDestroyObjectSimple(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyObjectSimple called on server.");
			return;
		}
		((ObjectMult)obj).RpcDestroyObjectSimple(reader.ReadVector2());
	}

	protected static void InvokeRpcRpcStopBushShaking(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopBushShaking called on server.");
			return;
		}
		((ObjectMult)obj).RpcStopBushShaking(reader.ReadVector2());
	}

	protected static void InvokeRpcRpcAgentJump(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAgentJump called on server.");
			return;
		}
		((ObjectMult)obj).RpcAgentJump(reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcKnockBack(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcKnockBack called on server.");
			return;
		}
		((ObjectMult)obj).RpcKnockBack(reader.ReadQuaternion(), reader.ReadSingle(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcTurnOffLights(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTurnOffLights called on server.");
			return;
		}
		((ObjectMult)obj).RpcTurnOffLights((int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcInteractSuccess(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcInteractSuccess called on server.");
			return;
		}
		((ObjectMult)obj).RpcInteractSuccess(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeRpcRpcStopInteract(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopInteract called on server.");
			return;
		}
		((ObjectMult)obj).RpcStopInteract();
	}

	protected static void InvokeRpcRpcInteractSuccessSimpleObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcInteractSuccessSimpleObject called on server.");
			return;
		}
		((ObjectMult)obj).RpcInteractSuccessSimpleObject(reader.ReadVector2());
	}

	protected static void InvokeRpcRpcBecomeHidden(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcBecomeHidden called on server.");
			return;
		}
		((ObjectMult)obj).RpcBecomeHidden();
	}

	protected static void InvokeRpcRpcInteractSuccessLoadItemsFromChest(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcInteractSuccessLoadItemsFromChest called on server.");
			return;
		}
		((ObjectMult)obj).RpcInteractSuccessLoadItemsFromChest(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadString());
	}

	protected static void InvokeRpcRpcInteractSuccessLoadItemsFromInventory(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcInteractSuccessLoadItemsFromInventory called on server.");
			return;
		}
		((ObjectMult)obj).RpcInteractSuccessLoadItemsFromInventory(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadString());
	}

	protected static void InvokeRpcRpcInteractSuccessLoadItemsFromChestAndInventory(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcInteractSuccessLoadItemsFromChestAndInventory called on server.");
			return;
		}
		((ObjectMult)obj).RpcInteractSuccessLoadItemsFromChestAndInventory(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayBoolean_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadString());
	}

	protected static void InvokeRpcRpcInteractFail(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcInteractFail called on server.");
			return;
		}
		((ObjectMult)obj).RpcInteractFail(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcInteractFar(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcInteractFar called on server.");
			return;
		}
		((ObjectMult)obj).RpcInteractFar(reader.ReadNetworkId(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcObjectActionAll(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcObjectActionAll called on server.");
			return;
		}
		((ObjectMult)obj).RpcObjectActionAll(reader.ReadNetworkId(), reader.ReadString(), reader.ReadString(), reader.ReadSingle(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcObjectAction(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcObjectAction called on server.");
			return;
		}
		((ObjectMult)obj).RpcObjectAction(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeRpcRpcObjectActionExtraString(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcObjectActionExtraString called on server.");
			return;
		}
		((ObjectMult)obj).RpcObjectActionExtraString(reader.ReadNetworkId(), reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeRpcRpcObjectActionExtraFloat(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcObjectActionExtraFloat called on server.");
			return;
		}
		((ObjectMult)obj).RpcObjectActionExtraFloat(reader.ReadNetworkId(), reader.ReadString(), reader.ReadSingle());
	}

	protected static void InvokeRpcRpcObjectActionExtraFloatAndString(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcObjectActionExtraFloatAndString called on server.");
			return;
		}
		((ObjectMult)obj).RpcObjectActionExtraFloatAndString(reader.ReadNetworkId(), reader.ReadString(), reader.ReadSingle(), reader.ReadString());
	}

	protected static void InvokeRpcRpcObjectActionExtraObjectID(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcObjectActionExtraObjectID called on server.");
			return;
		}
		((ObjectMult)obj).RpcObjectActionExtraObjectID(reader.ReadNetworkId(), reader.ReadString(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcObjectActionExtraObjectIDAndFloat(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcObjectActionExtraObjectIDAndFloat called on server.");
			return;
		}
		((ObjectMult)obj).RpcObjectActionExtraObjectIDAndFloat(reader.ReadNetworkId(), reader.ReadString(), reader.ReadNetworkId(), reader.ReadSingle());
	}

	protected static void InvokeRpcRpcStopSpecialAbility(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopSpecialAbility called on server.");
			return;
		}
		((ObjectMult)obj).RpcStopSpecialAbility(reader.ReadString());
	}

	protected static void InvokeRpcRpcSpecialAbility(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpecialAbility called on server.");
			return;
		}
		((ObjectMult)obj).RpcSpecialAbility(reader.ReadString(), reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeRpcRpcItemFunction(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcItemFunction called on server.");
			return;
		}
		((ObjectMult)obj).RpcItemFunction(reader.ReadString());
	}

	protected static void InvokeRpcRpcChangeSlaveOwners(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeSlaveOwners called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeSlaveOwners(reader.ReadNetworkId(), GeneratedNetworkCode._ReadArrayNetworkInstanceId_None(reader));
	}

	protected static void InvokeRpcRpcTakeItemFromChest(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTakeItemFromChest called on server.");
			return;
		}
		((ObjectMult)obj).RpcTakeItemFromChest(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeRpcRpcMakeChestNonInteractable(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcMakeChestNonInteractable called on server.");
			return;
		}
		((ObjectMult)obj).RpcMakeChestNonInteractable(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcTakeItemFromShop(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTakeItemFromShop called on server.");
			return;
		}
		((ObjectMult)obj).RpcTakeItemFromShop(reader.ReadNetworkId(), reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcTakeItemFromAgent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTakeItemFromAgent called on server.");
			return;
		}
		((ObjectMult)obj).RpcTakeItemFromAgent(reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeRpcRpcSpawnExplosion(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnExplosion called on server.");
			return;
		}
		((ObjectMult)obj).RpcSpawnExplosion(reader.ReadNetworkId(), reader.ReadVector2(), (byte)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected new static void InvokeRpcRpcSpawnParticleEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnParticleEffect called on server.");
			return;
		}
		((ObjectMult)obj).RpcSpawnParticleEffect(reader.ReadString(), reader.ReadVector2());
	}

	protected static void InvokeRpcRpcDestroyQuestMarker(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyQuestMarker called on server.");
			return;
		}
		((ObjectMult)obj).RpcDestroyQuestMarker(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcSubtractFromItemCount(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSubtractFromItemCount called on server.");
			return;
		}
		((ObjectMult)obj).RpcSubtractFromItemCount(reader.ReadString(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAddItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddItem called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddItem((int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadString(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcTakeItemFromPlayer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTakeItemFromPlayer called on server.");
			return;
		}
		((ObjectMult)obj).RpcTakeItemFromPlayer((int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadString(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcDestroyInvItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyInvItem called on server.");
			return;
		}
		((ObjectMult)obj).RpcDestroyInvItem((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcDestroyInvItemByName(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyInvItemByName called on server.");
			return;
		}
		((ObjectMult)obj).RpcDestroyInvItemByName(reader.ReadString());
	}

	protected static void InvokeRpcRpcEquipItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcEquipItem called on server.");
			return;
		}
		((ObjectMult)obj).RpcEquipItem(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcEquipItemWithContent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcEquipItemWithContent called on server.");
			return;
		}
		((ObjectMult)obj).RpcEquipItemWithContent(reader.ReadString(), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcEquipTossItem(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcEquipTossItem called on server.");
			return;
		}
		((ObjectMult)obj).RpcEquipTossItem(reader.ReadString(), reader.ReadString(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcUnequipArmor(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUnequipArmor called on server.");
			return;
		}
		((ObjectMult)obj).RpcUnequipArmor();
	}

	protected static void InvokeRpcRpcUnequipArmorHead(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUnequipArmorHead called on server.");
			return;
		}
		((ObjectMult)obj).RpcUnequipArmorHead();
	}

	protected static void InvokeRpcRpcIdentifySyringe(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcIdentifySyringe called on server.");
			return;
		}
		((ObjectMult)obj).RpcIdentifySyringe(reader.ReadString());
	}

	protected static void InvokeRpcRpcHideGun(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcHideGun called on server.");
			return;
		}
		((ObjectMult)obj).RpcHideGun();
	}

	protected static void InvokeRpcRpcFillWaterPistol(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFillWaterPistol called on server.");
			return;
		}
		((ObjectMult)obj).RpcFillWaterPistol(reader.ReadString());
	}

	protected static void InvokeRpcRpcDestroyExtraLight(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyExtraLight called on server.");
			return;
		}
		((ObjectMult)obj).RpcDestroyExtraLight();
	}

	protected static void InvokeRpcRpcSetStrength(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetStrength called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetStrength((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetStrengthBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetStrengthBackup called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetStrengthBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetAccuracy(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetAccuracy called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetAccuracy((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetAccuracyBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetAccuracyBackup called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetAccuracyBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetEndurance(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetEndurance called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetEndurance((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetEnduranceBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetEnduranceBackup called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetEnduranceBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetSpeed(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetSpeed called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetSpeed((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetSpeedBackup(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetSpeedBackup called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetSpeedBackup((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcChangePlayerHealthBar(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangePlayerHealthBar called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangePlayerHealthBar(reader.ReadSingle());
	}

	protected static void InvokeRpcRpcChangeHealth(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeHealth called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeHealth(reader.ReadSingle());
	}

	protected static void InvokeRpcRpcChangeHealthFromServer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeHealthFromServer called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeHealthFromServer((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcChangeHealthMax(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeHealthMax called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeHealthMax((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcDamageSimpleObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDamageSimpleObject called on server.");
			return;
		}
		((ObjectMult)obj).RpcDamageSimpleObject(reader.ReadVector2(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAddTrait(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddTrait called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddTrait(reader.ReadString());
	}

	protected static void InvokeRpcRpcRemoveTrait(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRemoveTrait called on server.");
			return;
		}
		((ObjectMult)obj).RpcRemoveTrait(reader.ReadString());
	}

	protected static void InvokeRpcRpcAddStatusEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddStatusEffect called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddStatusEffect(reader.ReadString(), reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadNetworkId(), reader.ReadBoolean(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAddStatusEffectSpecial(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddStatusEffectSpecial called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddStatusEffectSpecial(reader.ReadString(), reader.ReadNetworkId(), reader.ReadBoolean(), reader.ReadNetworkId(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcRemoveStatusEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRemoveStatusEffect called on server.");
			return;
		}
		((ObjectMult)obj).RpcRemoveStatusEffect(reader.ReadString(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcAddShakedownPerson(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddShakedownPerson called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddShakedownPerson(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcRemoveShakedownPerson(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRemoveShakedownPerson called on server.");
			return;
		}
		((ObjectMult)obj).RpcRemoveShakedownPerson(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcEnterBox(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcEnterBox called on server.");
			return;
		}
		((ObjectMult)obj).RpcEnterBox();
	}

	protected static void InvokeRpcRpcExitBox(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcExitBox called on server.");
			return;
		}
		((ObjectMult)obj).RpcExitBox();
	}

	protected static void InvokeRpcRpcTeleportEffects(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTeleportEffects called on server.");
			return;
		}
		((ObjectMult)obj).RpcTeleportEffects(reader.ReadVector3());
	}

	protected static void InvokeRpcRpcTeleportReturnEffects(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTeleportReturnEffects called on server.");
			return;
		}
		((ObjectMult)obj).RpcTeleportReturnEffects(reader.ReadVector3());
	}

	protected static void InvokeRpcRpcTeleportToLocation(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcTeleportToLocation called on server.");
			return;
		}
		((ObjectMult)obj).RpcTeleportToLocation(reader.ReadVector3());
	}

	protected static void InvokeRpcRpcGib(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcGib called on server.");
			return;
		}
		((ObjectMult)obj).RpcGib((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcDisappear(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDisappear called on server.");
			return;
		}
		((ObjectMult)obj).RpcDisappear();
	}

	protected static void InvokeRpcRpcDisappearNoDead(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDisappearNoDead called on server.");
			return;
		}
		((ObjectMult)obj).RpcDisappearNoDead();
	}

	protected new static void InvokeRpcRpcDisappearWarZoneSpecial(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDisappearWarZoneSpecial called on server.");
			return;
		}
		((ObjectMult)obj).RpcDisappearWarZoneSpecial();
	}

	protected static void InvokeRpcRpcSetupDeath(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetupDeath called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetupDeath(reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcRespawnAsGhost(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRespawnAsGhost called on server.");
			return;
		}
		((ObjectMult)obj).RpcRespawnAsGhost();
	}

	protected static void InvokeRpcRpcReturnFromGhost(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcReturnFromGhost called on server.");
			return;
		}
		((ObjectMult)obj).RpcReturnFromGhost((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcResurrectFromKnockout(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcResurrectFromKnockout called on server.");
			return;
		}
		((ObjectMult)obj).RpcResurrectFromKnockout(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcResurrect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcResurrect called on server.");
			return;
		}
		((ObjectMult)obj).RpcResurrect(reader.ReadBoolean(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcFellInHole(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFellInHole called on server.");
			return;
		}
		((ObjectMult)obj).RpcFellInHole();
	}

	protected static void InvokeRpcRpcFellInHoleReturnNPC(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFellInHoleReturnNPC called on server.");
			return;
		}
		((ObjectMult)obj).RpcFellInHoleReturnNPC();
	}

	protected static void InvokeRpcRpcDestroyWall(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyWall called on server.");
			return;
		}
		((ObjectMult)obj).RpcDestroyWall(GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcSpillLiquid(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpillLiquid called on server.");
			return;
		}
		((ObjectMult)obj).RpcSpillLiquid(reader.ReadVector2(), reader.ReadString());
	}

	protected static void InvokeRpcRpcSpillOoze(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpillOoze called on server.");
			return;
		}
		((ObjectMult)obj).RpcSpillOoze(reader.ReadVector2());
	}

	protected static void InvokeRpcRpcAgentSpillOil(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAgentSpillOil called on server.");
			return;
		}
		((ObjectMult)obj).RpcAgentSpillOil(reader.ReadVector2());
	}

	protected static void InvokeRpcRpcDestroyWindow(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyWindow called on server.");
			return;
		}
		((ObjectMult)obj).RpcDestroyWindow((int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSay(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSay called on server.");
			return;
		}
		((ObjectMult)obj).RpcSay(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcSayDialogue(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSayDialogue called on server.");
			return;
		}
		((ObjectMult)obj).RpcSayDialogue(reader.ReadString(), reader.ReadBoolean(), reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcSendChatAnnouncement(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSendChatAnnouncement called on server.");
			return;
		}
		((ObjectMult)obj).RpcSendChatAnnouncement(reader.ReadString(), reader.ReadString(), reader.ReadString(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSendChatMessage(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSendChatMessage called on server.");
			return;
		}
		((ObjectMult)obj).RpcSendChatMessage(reader.ReadString());
	}

	protected static void InvokeRpcRpcSendChatMessageEmote(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSendChatMessageEmote called on server.");
			return;
		}
		((ObjectMult)obj).RpcSendChatMessageEmote(reader.ReadString());
	}

	protected static void InvokeRpcRpcLoadedMutators(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcLoadedMutators called on server.");
			return;
		}
		((ObjectMult)obj).RpcLoadedMutators(GeneratedNetworkCode._ReadArrayString_None(reader));
	}

	protected static void InvokeRpcRpcSetRel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetRel called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetRel(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcStopMindControl(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopMindControl called on server.");
			return;
		}
		((ObjectMult)obj).RpcStopMindControl(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcSetGangMugging(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetGangMugging called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetGangMugging((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetGangMuggingOff(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetGangMuggingOff called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetGangMuggingOff();
	}

	protected static void InvokeRpcRpcSetCopBotAccosting(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetCopBotAccosting called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetCopBotAccosting();
	}

	protected static void InvokeRpcRpcSetCopBotAccostingOff(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetCopBotAccostingOff called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetCopBotAccostingOff();
	}

	protected static void InvokeRpcRpcPlayObjectAnim(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayObjectAnim called on server.");
			return;
		}
		((ObjectMult)obj).RpcPlayObjectAnim(reader.ReadNetworkId(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAgentFlash(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAgentFlash called on server.");
			return;
		}
		((ObjectMult)obj).RpcAgentFlash();
	}

	protected static void InvokeRpcRpcScreenEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcScreenEffect called on server.");
			return;
		}
		((ObjectMult)obj).RpcScreenEffect((byte)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcChangeLakeColor(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeLakeColor called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeLakeColor(GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadString());
	}

	protected static void InvokeRpcRpcChangeLakeColor2(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeLakeColor2 called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeLakeColor2(GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBytesAndSize());
	}

	protected static void InvokeRpcRpcAcceptQuest(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAcceptQuest called on server.");
			return;
		}
		((ObjectMult)obj).RpcAcceptQuest();
	}

	protected static void InvokeRpcRpcPlayQuestNotification(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayQuestNotification called on server.");
			return;
		}
		((ObjectMult)obj).RpcPlayQuestNotification(reader.ReadString(), (int)reader.ReadPackedUInt32(), reader.ReadNetworkId(), reader.ReadString());
	}

	protected static void InvokeRpcRpcUpdateQuest(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUpdateQuest called on server.");
			return;
		}
		((ObjectMult)obj).RpcUpdateQuest(reader.ReadString());
	}

	protected static void InvokeRpcRpcCreateBigQuestMarker(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcCreateBigQuestMarker called on server.");
			return;
		}
		((ObjectMult)obj).RpcCreateBigQuestMarker(reader.ReadNetworkId(), reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcRecreateQuestMarker(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRecreateQuestMarker called on server.");
			return;
		}
		((ObjectMult)obj).RpcRecreateQuestMarker(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcUnlock(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUnlock called on server.");
			return;
		}
		((ObjectMult)obj).RpcUnlock(reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeRpcRpcUnlockEarly(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUnlockEarly called on server.");
			return;
		}
		((ObjectMult)obj).RpcUnlockEarly(reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeRpcRpcUnlockAll(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUnlockAll called on server.");
			return;
		}
		((ObjectMult)obj).RpcUnlockAll(reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeRpcRpcUnlockAllEarly(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUnlockAllEarly called on server.");
			return;
		}
		((ObjectMult)obj).RpcUnlockAllEarly(reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeRpcRpcUnlockProgressAll(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcUnlockProgressAll called on server.");
			return;
		}
		((ObjectMult)obj).RpcUnlockProgressAll(reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeRpcRpcAddNuggets(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddNuggets called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddNuggets((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAddSkillPoints(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddSkillPoints called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddSkillPoints(reader.ReadString(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAddToStatInt(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddToStatInt called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddToStatInt(reader.ReadString(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcAddToStatBool(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddToStatBool called on server.");
			return;
		}
		((ObjectMult)obj).RpcAddToStatBool(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcChangeElectionPoints(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeElectionPoints called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeElectionPoints(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcChangeMainElectionScore(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcChangeMainElectionScore called on server.");
			return;
		}
		((ObjectMult)obj).RpcChangeMainElectionScore((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcGiveMissionElectionBonus(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcGiveMissionElectionBonus called on server.");
			return;
		}
		((ObjectMult)obj).RpcGiveMissionElectionBonus();
	}

	protected static void InvokeRpcRpcLevelFeelingEvent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcLevelFeelingEvent called on server.");
			return;
		}
		((ObjectMult)obj).RpcLevelFeelingEvent((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSpawnBombFalling(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSpawnBombFalling called on server.");
			return;
		}
		((ObjectMult)obj).RpcSpawnBombFalling(reader.ReadVector3());
	}

	protected static void InvokeRpcRpcEndLevelFeeling(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcEndLevelFeeling called on server.");
			return;
		}
		((ObjectMult)obj).RpcEndLevelFeeling();
	}

	protected static void InvokeRpcRpcStopClock(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStopClock called on server.");
			return;
		}
		((ObjectMult)obj).RpcStopClock();
	}

	protected static void InvokeRpcRpcWaitForEveryoneToFinishLevelTimeout(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcWaitForEveryoneToFinishLevelTimeout called on server.");
			return;
		}
		((ObjectMult)obj).RpcWaitForEveryoneToFinishLevelTimeout();
	}

	protected static void InvokeRpcRpcFinishLevel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFinishLevel called on server.");
			return;
		}
		((ObjectMult)obj).RpcFinishLevel();
	}

	protected static void InvokeRpcRpcFinishLevelAll(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFinishLevelAll called on server.");
			return;
		}
		((ObjectMult)obj).RpcFinishLevelAll();
	}

	protected static void InvokeRpcRpcLoadSavedClient(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcLoadSavedClient called on server.");
			return;
		}
		((ObjectMult)obj).RpcLoadSavedClient(reader.ReadString(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader));
	}

	protected static void InvokeRpcRpcCharacterSelected(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcCharacterSelected called on server.");
			return;
		}
		((ObjectMult)obj).RpcCharacterSelected(reader.ReadString(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcCharacterSelectedCustom(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcCharacterSelectedCustom called on server.");
			return;
		}
		((ObjectMult)obj).RpcCharacterSelectedCustom(reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadBoolean(), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeRpcRpcCharactersExceed(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcCharactersExceed called on server.");
			return;
		}
		((ObjectMult)obj).RpcCharactersExceed(reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcForceShowCharacterSelect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcForceShowCharacterSelect called on server.");
			return;
		}
		((ObjectMult)obj).RpcForceShowCharacterSelect();
	}

	protected static void InvokeRpcRpcForceHideCharacterSelect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcForceHideCharacterSelect called on server.");
			return;
		}
		((ObjectMult)obj).RpcForceHideCharacterSelect();
	}

	protected static void InvokeRpcRpcFinalCheckBeforSceneChange(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFinalCheckBeforSceneChange called on server.");
			return;
		}
		((ObjectMult)obj).RpcFinalCheckBeforSceneChange();
	}

	protected static void InvokeRpcRpcCancelFinalCheckBeforeSceneChange(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcCancelFinalCheckBeforeSceneChange called on server.");
			return;
		}
		((ObjectMult)obj).RpcCancelFinalCheckBeforeSceneChange();
	}

	protected static void InvokeRpcRpcLevelTransition(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcLevelTransition called on server.");
			return;
		}
		((ObjectMult)obj).RpcLevelTransition();
	}

	protected static void InvokeRpcRpcPlayerReady(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayerReady called on server.");
			return;
		}
		((ObjectMult)obj).RpcPlayerReady();
	}

	protected static void InvokeRpcRpcRealAwake(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRealAwake called on server.");
			return;
		}
		((ObjectMult)obj).RpcRealAwake();
	}

	protected static void InvokeRpcRpcSwitchCameraAtExit(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSwitchCameraAtExit called on server.");
			return;
		}
		((ObjectMult)obj).RpcSwitchCameraAtExit();
	}

	protected static void InvokeRpcRpcAllDead(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAllDead called on server.");
			return;
		}
		((ObjectMult)obj).RpcAllDead(reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcSuicide(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSuicide called on server.");
			return;
		}
		((ObjectMult)obj).RpcSuicide(reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcGiveContinues(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcGiveContinues called on server.");
			return;
		}
		((ObjectMult)obj).RpcGiveContinues((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcFadeOut(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFadeOut called on server.");
			return;
		}
		((ObjectMult)obj).RpcFadeOut();
	}

	protected static void InvokeRpcRpcNextLevel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcNextLevel called on server.");
			return;
		}
		((ObjectMult)obj).RpcNextLevel();
	}

	protected static void InvokeRpcRpcContinueGame(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcContinueGame called on server.");
			return;
		}
		((ObjectMult)obj).RpcContinueGame();
	}

	protected static void InvokeRpcRpcFloorComplete(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcFloorComplete called on server.");
			return;
		}
		((ObjectMult)obj).RpcFloorComplete();
	}

	protected static void InvokeRpcRpcRestartGame(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRestartGame called on server.");
			return;
		}
		((ObjectMult)obj).RpcRestartGame((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcQuitToMainMenu(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcQuitToMainMenu called on server.");
			return;
		}
		((ObjectMult)obj).RpcQuitToMainMenu();
	}

	protected static void InvokeRpcRpcQuitToMainMenuThisAgent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcQuitToMainMenuThisAgent called on server.");
			return;
		}
		((ObjectMult)obj).RpcQuitToMainMenuThisAgent();
	}

	protected static void InvokeRpcRpcBodyguardedDialogue(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcBodyguardedDialogue called on server.");
			return;
		}
		((ObjectMult)obj).RpcBodyguardedDialogue(reader.ReadString());
	}

	protected static void InvokeRpcRpcSetMindControlOpponent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetMindControlOpponent called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetMindControlOpponent(reader.ReadNetworkId());
	}

	protected static void InvokeRpcRpcSetMindControlOpponentNull(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetMindControlOpponentNull called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetMindControlOpponentNull();
	}

	protected static void InvokeRpcRpcCantPressGameplayButtons(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcCantPressGameplayButtons called on server.");
			return;
		}
		((ObjectMult)obj).RpcCantPressGameplayButtons(reader.ReadBoolean(), reader.ReadString());
	}

	protected static void InvokeRpcRpcClearPlayerData(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcClearPlayerData called on server.");
			return;
		}
		((ObjectMult)obj).RpcClearPlayerData((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetBool(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetBool called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetBool((byte)reader.ReadPackedUInt32(), reader.ReadBoolean());
	}

	protected static void InvokeRpcRpcSetString(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetString called on server.");
			return;
		}
		((ObjectMult)obj).RpcSetString((byte)reader.ReadPackedUInt32(), reader.ReadString());
	}

	protected static void InvokeRpcRpcDisconnectNotify(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDisconnectNotify called on server.");
			return;
		}
		((ObjectMult)obj).RpcDisconnectNotify(reader.ReadString());
	}

	protected static void InvokeRpcRpcDisconnectNotify2(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDisconnectNotify2 called on server.");
			return;
		}
		((ObjectMult)obj).RpcDisconnectNotify2(reader.ReadString());
	}

	protected static void InvokeRpcRpcSuccessfulReconnect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSuccessfulReconnect called on server.");
			return;
		}
		((ObjectMult)obj).RpcSuccessfulReconnect(reader.ReadString(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcServerQuit(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcServerQuit called on server.");
			return;
		}
		((ObjectMult)obj).RpcServerQuit();
	}

	protected static void InvokeRpcRpcStartEndingCinematic(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStartEndingCinematic called on server.");
			return;
		}
		((ObjectMult)obj).RpcStartEndingCinematic();
	}

	protected static void InvokeRpcRpcStartEndingCinematic2(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcStartEndingCinematic2 called on server.");
			return;
		}
		((ObjectMult)obj).RpcStartEndingCinematic2();
	}

	protected static void InvokeRpcRpcDoOnStartHost(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDoOnStartHost called on server.");
			return;
		}
		((ObjectMult)obj).RpcDoOnStartHost();
	}

	protected static void InvokeRpcRpcDoOnStartClient(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDoOnStartClient called on server.");
			return;
		}
		((ObjectMult)obj).RpcDoOnStartClient(reader.ReadVector3());
	}

	protected static void InvokeRpcTargetRetrieveAllSlaveOwners(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveAllSlaveOwners called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveAllSlaveOwners(ClientScene.readyConnection, reader.ReadNetworkId(), GeneratedNetworkCode._ReadArrayNetworkInstanceId_None(reader));
	}

	protected static void InvokeRpcTargetRetrieveTraits(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveTraits called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveTraits(ClientScene.readyConnection, reader.ReadNetworkId(), GeneratedNetworkCode._ReadArrayString_None(reader));
	}

	protected static void InvokeRpcTargetRetrieveUsedChunks(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveUsedChunks called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveUsedChunks(ClientScene.readyConnection, GeneratedNetworkCode._ReadArrayInt16_None(reader));
	}

	protected static void InvokeRpcTargetRetrieveLoadLevelStuff(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveLoadLevelStuff called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveLoadLevelStuff(ClientScene.readyConnection, (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBytesAndSize(), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadString(), reader.ReadBoolean(), reader.ReadSingle(), reader.ReadBoolean());
	}

	protected static void InvokeRpcTargetRetrieveLoadLevelStuff3(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveLoadLevelStuff3 called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveLoadLevelStuff3(ClientScene.readyConnection, (int)reader.ReadPackedUInt32(), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), reader.ReadBytesAndSize());
	}

	protected static void InvokeRpcTargetRetrieveLoadLevelStuff4(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveLoadLevelStuff4 called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveLoadLevelStuff4(ClientScene.readyConnection, GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader));
	}

	protected static void InvokeRpcTargetRetrieveLoadLevelStuff5(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveLoadLevelStuff5 called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveLoadLevelStuff5(ClientScene.readyConnection, GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayVector2_None(reader), GeneratedNetworkCode._ReadArrayInt32_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader), reader.ReadString(), reader.ReadBoolean(), reader.ReadSingle(), reader.ReadBoolean());
	}

	protected static void InvokeRpcTargetGotAllQuests(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetGotAllQuests called on server.");
			return;
		}
		((ObjectMult)obj).TargetGotAllQuests(ClientScene.readyConnection);
	}

	protected static void InvokeRpcTargetRetrieveQuests(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveQuests called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveQuests(ClientScene.readyConnection, (int)reader.ReadPackedUInt32(), reader.ReadString(), reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadNetworkId(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32(), (int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcTargetCheckIfOnHomeBaseCharacterSelect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetCheckIfOnHomeBaseCharacterSelect called on server.");
			return;
		}
		((ObjectMult)obj).TargetCheckIfOnHomeBaseCharacterSelect(ClientScene.readyConnection);
	}

	protected static void InvokeRpcTargetPlayerReady(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetPlayerReady called on server.");
			return;
		}
		((ObjectMult)obj).TargetPlayerReady(ClientScene.readyConnection);
	}

	protected static void InvokeRpcTargetReadyForObjects(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetReadyForObjects called on server.");
			return;
		}
		((ObjectMult)obj).TargetReadyForObjects(ClientScene.readyConnection);
	}

	protected static void InvokeRpcTargetSetNewCharacterEveryLevel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetSetNewCharacterEveryLevel called on server.");
			return;
		}
		((ObjectMult)obj).TargetSetNewCharacterEveryLevel(ClientScene.readyConnection, reader.ReadString(), reader.ReadString(), reader.ReadString(), reader.ReadString());
	}

	protected static void InvokeRpcTargetRetrieveSyringes(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("TargetRPC TargetRetrieveSyringes called on server.");
			return;
		}
		((ObjectMult)obj).TargetRetrieveSyringes(ClientScene.readyConnection, GeneratedNetworkCode._ReadArrayString_None(reader), GeneratedNetworkCode._ReadArrayString_None(reader));
	}

	public void CallRpcAttackMeleeObject(NetworkInstanceId attackObjectID, bool specialAbility, bool specialLunge)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAttackMeleeObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAttackMeleeObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(attackObjectID);
		networkWriter.Write(specialAbility);
		networkWriter.Write(specialLunge);
		this.SendRPCInternal(networkWriter, 0, "RpcAttackMeleeObject");
	}

	public void CallRpcAttackMeleePos(Vector2 aimPosition, bool specialAbility, bool specialLunge)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAttackMeleePos called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAttackMeleePos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(specialLunge);
		this.SendRPCInternal(networkWriter, 0, "RpcAttackMeleePos");
	}

	public void CallRpcAttackProjectileObject(NetworkInstanceId attackObjectID, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect, int NPCAngle)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAttackProjectileObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAttackProjectileObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(attackObjectID);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(bulletStatusEffect);
		networkWriter.WritePackedUInt32((uint)NPCAngle);
		this.SendRPCInternal(networkWriter, 0, "RpcAttackProjectileObject");
	}

	public void CallRpcAttackProjectilePos(Vector2 aimPosition, bool specialAbility, bool silenced, bool rubber, int bulletNetID, string bulletStatusEffect)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAttackProjectilePos called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAttackProjectilePos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		networkWriter.WritePackedUInt32((uint)bulletNetID);
		networkWriter.Write(bulletStatusEffect);
		this.SendRPCInternal(networkWriter, 0, "RpcAttackProjectilePos");
	}

	public void CallRpcStartedFireGhostBlaster()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStartedFireGhostBlaster called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStartedFireGhostBlaster);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcStartedFireGhostBlaster");
	}

	public void CallRpcAttackProjectilePosMore(Vector2[] aimPosition, bool specialAbility, bool silenced, bool rubber, int[] bulletNetID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAttackProjectilePosMore called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAttackProjectilePosMore);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, aimPosition);
		networkWriter.Write(specialAbility);
		networkWriter.Write(silenced);
		networkWriter.Write(rubber);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, bulletNetID);
		this.SendRPCInternal(networkWriter, 0, "RpcAttackProjectilePosMore");
	}

	public void CallRpcStopHoldAttack()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStopHoldAttack called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStopHoldAttack);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcStopHoldAttack");
	}

	public void CallRpcSendHoldAttackAimPoint(Vector2 myAimPoint)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSendHoldAttackAimPoint called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSendHoldAttackAimPoint);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAimPoint);
		this.SendRPCInternal(networkWriter, 0, "RpcSendHoldAttackAimPoint");
	}

	public void CallRpcThrowItemAtObject(NetworkInstanceId attackObjectID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcThrowItemAtObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcThrowItemAtObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(attackObjectID);
		this.SendRPCInternal(networkWriter, 0, "RpcThrowItemAtObject");
	}

	public void CallRpcThrowItemAtPos(Vector2 aimPosition)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcThrowItemAtPos called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcThrowItemAtPos);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(aimPosition);
		this.SendRPCInternal(networkWriter, 0, "RpcThrowItemAtPos");
	}

	public void CallRpcMeleeHitObjectFake(NetworkInstanceId objectID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcMeleeHitObjectFake called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcMeleeHitObjectFake);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		this.SendRPCInternal(networkWriter, 0, "RpcMeleeHitObjectFake");
	}

	public void CallRpcMeleeHitAftermath(NetworkInstanceId otherAgentNetID, string meleeType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcMeleeHitAftermath called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcMeleeHitAftermath);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentNetID);
		networkWriter.Write(meleeType);
		this.SendRPCInternal(networkWriter, 0, "RpcMeleeHitAftermath");
	}

	public void CallRpcDestroyObjectSimple(Vector2 objectPos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyObjectSimple called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDestroyObjectSimple);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyObjectSimple");
	}

	public void CallRpcStopBushShaking(Vector2 objectPos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStopBushShaking called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStopBushShaking);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		this.SendRPCInternal(networkWriter, 0, "RpcStopBushShaking");
	}

	public void CallRpcAgentJump(bool stomping)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAgentJump called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAgentJump);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(stomping);
		this.SendRPCInternal(networkWriter, 0, "RpcAgentJump");
	}

	public void CallRpcKnockBack(Quaternion myAngle, float strength, bool offset, NetworkInstanceId otherAgentNetID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcKnockBack called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcKnockBack);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAngle);
		networkWriter.Write(strength);
		networkWriter.Write(offset);
		networkWriter.Write(otherAgentNetID);
		this.SendRPCInternal(networkWriter, 0, "RpcKnockBack");
	}

	public void CallRpcTurnOffLights(int chunkID, bool onlyIndoors)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTurnOffLights called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTurnOffLights);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)chunkID);
		networkWriter.Write(onlyIndoors);
		this.SendRPCInternal(networkWriter, 0, "RpcTurnOffLights");
	}

	public void CallRpcInteractSuccess(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string talkString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcInteractSuccess called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcInteractSuccess);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		networkWriter.WritePackedUInt32((uint)teamSize);
		networkWriter.WritePackedUInt32((uint)otherTeamSize);
		networkWriter.Write(talkString);
		this.SendRPCInternal(networkWriter, 0, "RpcInteractSuccess");
	}

	public void CallRpcStopInteract()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStopInteract called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStopInteract);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcStopInteract");
	}

	public void CallRpcInteractSuccessSimpleObject(Vector2 objectPos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcInteractSuccessSimpleObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcInteractSuccessSimpleObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		this.SendRPCInternal(networkWriter, 0, "RpcInteractSuccessSimpleObject");
	}

	public void CallRpcBecomeHidden()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcBecomeHidden called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcBecomeHidden);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcBecomeHidden");
	}

	public void CallRpcInteractSuccessLoadItemsFromChest(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string[] itemArray, bool[] stealableArray, bool[] questItemArray, int[] invItemCountArray, string[] contentsArray, string[] invContentsArray, string talkString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcInteractSuccessLoadItemsFromChest called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcInteractSuccessLoadItemsFromChest);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		networkWriter.WritePackedUInt32((uint)teamSize);
		networkWriter.WritePackedUInt32((uint)otherTeamSize);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, stealableArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, questItemArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, invItemCountArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, invContentsArray);
		networkWriter.Write(talkString);
		this.SendRPCInternal(networkWriter, 0, "RpcInteractSuccessLoadItemsFromChest");
	}

	public void CallRpcInteractSuccessLoadItemsFromInventory(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string[] itemArray, bool[] stealableArray, bool[] questItemArray, int[] invItemCountArray, string[] contentsArray, string[] invContentsArray, string talkString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcInteractSuccessLoadItemsFromInventory called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcInteractSuccessLoadItemsFromInventory);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		networkWriter.WritePackedUInt32((uint)teamSize);
		networkWriter.WritePackedUInt32((uint)otherTeamSize);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, stealableArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, questItemArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, invItemCountArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, invContentsArray);
		networkWriter.Write(talkString);
		this.SendRPCInternal(networkWriter, 0, "RpcInteractSuccessLoadItemsFromInventory");
	}

	public void CallRpcInteractSuccessLoadItemsFromChestAndInventory(NetworkInstanceId myNetID, int teamSize, int otherTeamSize, string[] itemArray, bool[] stealableArray, bool[] questItemArray, string[] invItemArray, bool[] invStealableArray, bool[] invQuestItemArray, int[] invItemCountArray, string[] contentsArray, string[] invContentsArray, string talkString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcInteractSuccessLoadItemsFromChestAndInventory called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcInteractSuccessLoadItemsFromChestAndInventory);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		networkWriter.WritePackedUInt32((uint)teamSize);
		networkWriter.WritePackedUInt32((uint)otherTeamSize);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, stealableArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, questItemArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, invItemArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, invStealableArray);
		GeneratedNetworkCode._WriteArrayBoolean_None(networkWriter, invQuestItemArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, invItemCountArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, invContentsArray);
		networkWriter.Write(talkString);
		this.SendRPCInternal(networkWriter, 0, "RpcInteractSuccessLoadItemsFromChestAndInventory");
	}

	public void CallRpcInteractFail(NetworkInstanceId myNetID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcInteractFail called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcInteractFail);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		this.SendRPCInternal(networkWriter, 0, "RpcInteractFail");
	}

	public void CallRpcInteractFar(NetworkInstanceId myNetID, bool tempNoOperating)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcInteractFar called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcInteractFar);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myNetID);
		networkWriter.Write(tempNoOperating);
		this.SendRPCInternal(networkWriter, 0, "RpcInteractFar");
	}

	public void CallRpcObjectActionAll(NetworkInstanceId objectID, string myAction, string extraString, float extraFloat, NetworkInstanceId extraObjectID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcObjectActionAll called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcObjectActionAll);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraString);
		networkWriter.Write(extraFloat);
		networkWriter.Write(extraObjectID);
		this.SendRPCInternal(networkWriter, 0, "RpcObjectActionAll");
	}

	public void CallRpcObjectAction(NetworkInstanceId objectID, string myAction)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcObjectAction called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcObjectAction);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		this.SendRPCInternal(networkWriter, 0, "RpcObjectAction");
	}

	public void CallRpcObjectActionExtraString(NetworkInstanceId objectID, string myAction, string extraString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcObjectActionExtraString called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcObjectActionExtraString);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraString);
		this.SendRPCInternal(networkWriter, 0, "RpcObjectActionExtraString");
	}

	public void CallRpcObjectActionExtraFloat(NetworkInstanceId objectID, string myAction, float extraFloat)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcObjectActionExtraFloat called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcObjectActionExtraFloat);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraFloat);
		this.SendRPCInternal(networkWriter, 0, "RpcObjectActionExtraFloat");
	}

	public void CallRpcObjectActionExtraFloatAndString(NetworkInstanceId objectID, string myAction, float extraFloat, string extraString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcObjectActionExtraFloatAndString called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcObjectActionExtraFloatAndString);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraFloat);
		networkWriter.Write(extraString);
		this.SendRPCInternal(networkWriter, 0, "RpcObjectActionExtraFloatAndString");
	}

	public void CallRpcObjectActionExtraObjectID(NetworkInstanceId objectID, string myAction, NetworkInstanceId extraObjectID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcObjectActionExtraObjectID called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcObjectActionExtraObjectID);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraObjectID);
		this.SendRPCInternal(networkWriter, 0, "RpcObjectActionExtraObjectID");
	}

	public void CallRpcObjectActionExtraObjectIDAndFloat(NetworkInstanceId objectID, string myAction, NetworkInstanceId extraObjectID, float extraFloat)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcObjectActionExtraObjectIDAndFloat called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcObjectActionExtraObjectIDAndFloat);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.Write(myAction);
		networkWriter.Write(extraObjectID);
		networkWriter.Write(extraFloat);
		this.SendRPCInternal(networkWriter, 0, "RpcObjectActionExtraObjectIDAndFloat");
	}

	public void CallRpcStopSpecialAbility(string myAction)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStopSpecialAbility called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStopSpecialAbility);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAction);
		this.SendRPCInternal(networkWriter, 0, "RpcStopSpecialAbility");
	}

	public void CallRpcSpecialAbility(string myAction, NetworkInstanceId affectedObjectID, string extraString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpecialAbility called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSpecialAbility);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAction);
		networkWriter.Write(affectedObjectID);
		networkWriter.Write(extraString);
		this.SendRPCInternal(networkWriter, 0, "RpcSpecialAbility");
	}

	public void CallRpcItemFunction(string myItemName)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcItemFunction called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcItemFunction);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myItemName);
		this.SendRPCInternal(networkWriter, 0, "RpcItemFunction");
	}

	public void CallRpcChangeSlaveOwners(NetworkInstanceId myAgentID, NetworkInstanceId[] slaveOwnerArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeSlaveOwners called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeSlaveOwners);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		GeneratedNetworkCode._WriteArrayNetworkInstanceId_None(networkWriter, slaveOwnerArray);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeSlaveOwners");
	}

	public void CallRpcTakeItemFromChest(NetworkInstanceId chestID, string itemName)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTakeItemFromChest called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTakeItemFromChest);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(chestID);
		networkWriter.Write(itemName);
		this.SendRPCInternal(networkWriter, 0, "RpcTakeItemFromChest");
	}

	public void CallRpcMakeChestNonInteractable(NetworkInstanceId chestID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcMakeChestNonInteractable called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcMakeChestNonInteractable);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(chestID);
		this.SendRPCInternal(networkWriter, 0, "RpcMakeChestNonInteractable");
	}

	public void CallRpcTakeItemFromShop(NetworkInstanceId agentID, string itemName, bool specialDatabase)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTakeItemFromShop called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTakeItemFromShop);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(itemName);
		networkWriter.Write(specialDatabase);
		this.SendRPCInternal(networkWriter, 0, "RpcTakeItemFromShop");
	}

	public void CallRpcTakeItemFromAgent(NetworkInstanceId agentID, string itemName)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTakeItemFromAgent called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTakeItemFromAgent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(itemName);
		this.SendRPCInternal(networkWriter, 0, "RpcTakeItemFromAgent");
	}

	public void CallRpcSpawnExplosion(NetworkInstanceId agentID, Vector2 explosionPos, byte explosionTypeByte, bool immediateHit, int explosionNetID, bool mustHitOnServer, bool mustSpawnOnClients)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpawnExplosion called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSpawnExplosion);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		networkWriter.Write(explosionPos);
		networkWriter.WritePackedUInt32((uint)explosionTypeByte);
		networkWriter.Write(immediateHit);
		networkWriter.WritePackedUInt32((uint)explosionNetID);
		networkWriter.Write(mustHitOnServer);
		networkWriter.Write(mustSpawnOnClients);
		this.SendRPCInternal(networkWriter, 0, "RpcSpawnExplosion");
	}

	public void CallRpcSpawnParticleEffect(string effectName, Vector2 effectPos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpawnParticleEffect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSpawnParticleEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(effectName);
		networkWriter.Write(effectPos);
		this.SendRPCInternal(networkWriter, 0, "RpcSpawnParticleEffect");
	}

	public void CallRpcDestroyQuestMarker(NetworkInstanceId questMarkerObjectID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyQuestMarker called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDestroyQuestMarker);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(questMarkerObjectID);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyQuestMarker");
	}

	public void CallRpcSubtractFromItemCount(string itemName, int amount)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSubtractFromItemCount called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSubtractFromItemCount);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)amount);
		this.SendRPCInternal(networkWriter, 0, "RpcSubtractFromItemCount");
	}

	public void CallRpcAddItem(int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, bool fromClient, bool canHaveExtraAmmo)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddItem called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		networkWriter.WritePackedUInt32((uint)slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		networkWriter.Write(itemType);
		networkWriter.Write(isWeapon);
		networkWriter.WritePackedUInt32((uint)tiedToItemCode);
		networkWriter.Write(identifiedContents);
		networkWriter.WritePackedUInt32((uint)specificChunk);
		networkWriter.WritePackedUInt32((uint)specificSector);
		networkWriter.Write(fromClient);
		networkWriter.Write(canHaveExtraAmmo);
		this.SendRPCInternal(networkWriter, 0, "RpcAddItem");
	}

	public void CallRpcTakeItemFromPlayer(int amountAfterDrop, int itemNetID, string itemName, int itemCount, string[] contentsArray, int[] chunksArray, int[] sectorsArray, int slotNumber, bool notNew, bool puttingBack, string itemType, bool isWeapon, int tiedToItemCode, bool identifiedContents, int specificChunk, int specificSector, NetworkInstanceId otherAgentID, int stoleItemCount, bool canHaveExtraAmmo)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTakeItemFromPlayer called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTakeItemFromPlayer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)amountAfterDrop);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		networkWriter.Write(itemName);
		networkWriter.WritePackedUInt32((uint)itemCount);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, contentsArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, chunksArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, sectorsArray);
		networkWriter.WritePackedUInt32((uint)slotNumber);
		networkWriter.Write(notNew);
		networkWriter.Write(puttingBack);
		networkWriter.Write(itemType);
		networkWriter.Write(isWeapon);
		networkWriter.WritePackedUInt32((uint)tiedToItemCode);
		networkWriter.Write(identifiedContents);
		networkWriter.WritePackedUInt32((uint)specificChunk);
		networkWriter.WritePackedUInt32((uint)specificSector);
		networkWriter.Write(otherAgentID);
		networkWriter.WritePackedUInt32((uint)stoleItemCount);
		networkWriter.Write(canHaveExtraAmmo);
		this.SendRPCInternal(networkWriter, 0, "RpcTakeItemFromPlayer");
	}

	public void CallRpcDestroyInvItem(int itemNetID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyInvItem called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDestroyInvItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)itemNetID);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyInvItem");
	}

	public void CallRpcDestroyInvItemByName(string invItemName)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyInvItemByName called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDestroyInvItemByName);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(invItemName);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyInvItemByName");
	}

	public void CallRpcEquipItem(string itemName, bool sfx)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcEquipItem called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcEquipItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		networkWriter.Write(sfx);
		this.SendRPCInternal(networkWriter, 0, "RpcEquipItem");
	}

	public void CallRpcEquipItemWithContent(string itemName, string[] itemContent, bool sfx)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcEquipItemWithContent called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcEquipItemWithContent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, itemContent);
		networkWriter.Write(sfx);
		this.SendRPCInternal(networkWriter, 0, "RpcEquipItemWithContent");
	}

	public void CallRpcEquipTossItem(string itemName, string spriteName, NetworkInstanceId hoistingObjectID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcEquipTossItem called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcEquipTossItem);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(itemName);
		networkWriter.Write(spriteName);
		networkWriter.Write(hoistingObjectID);
		this.SendRPCInternal(networkWriter, 0, "RpcEquipTossItem");
	}

	public void CallRpcUnequipArmor()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUnequipArmor called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUnequipArmor);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcUnequipArmor");
	}

	public void CallRpcUnequipArmorHead()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUnequipArmorHead called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUnequipArmorHead);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcUnequipArmorHead");
	}

	public void CallRpcIdentifySyringe(string myEffect)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcIdentifySyringe called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcIdentifySyringe);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myEffect);
		this.SendRPCInternal(networkWriter, 0, "RpcIdentifySyringe");
	}

	public void CallRpcHideGun()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcHideGun called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcHideGun);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcHideGun");
	}

	public void CallRpcFillWaterPistol(string myStatusEffect)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFillWaterPistol called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFillWaterPistol);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myStatusEffect);
		this.SendRPCInternal(networkWriter, 0, "RpcFillWaterPistol");
	}

	public void CallRpcDestroyExtraLight()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyExtraLight called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDestroyExtraLight);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyExtraLight");
	}

	public void CallRpcSetStrength(int strengthNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetStrength called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetStrength);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)strengthNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetStrength");
	}

	public void CallRpcSetStrengthBackup(int strengthNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetStrengthBackup called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetStrengthBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)strengthNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetStrengthBackup");
	}

	public void CallRpcSetAccuracy(int accuracyNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetAccuracy called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetAccuracy);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)accuracyNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetAccuracy");
	}

	public void CallRpcSetAccuracyBackup(int accuracyNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetAccuracyBackup called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetAccuracyBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)accuracyNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetAccuracyBackup");
	}

	public void CallRpcSetEndurance(int enduranceNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetEndurance called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetEndurance);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)enduranceNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetEndurance");
	}

	public void CallRpcSetEnduranceBackup(int enduranceNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetEnduranceBackup called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetEnduranceBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)enduranceNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetEnduranceBackup");
	}

	public void CallRpcSetSpeed(int speedNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetSpeed called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetSpeed);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)speedNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetSpeed");
	}

	public void CallRpcSetSpeedBackup(int speedNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetSpeedBackup called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetSpeedBackup);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)speedNum);
		this.SendRPCInternal(networkWriter, 0, "RpcSetSpeedBackup");
	}

	public void CallRpcChangePlayerHealthBar(float myHealth)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangePlayerHealthBar called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangePlayerHealthBar);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myHealth);
		this.SendRPCInternal(networkWriter, 0, "RpcChangePlayerHealthBar");
	}

	public void CallRpcChangeHealth(float healthMax)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeHealth called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeHealth);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(healthMax);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeHealth");
	}

	public void CallRpcChangeHealthFromServer(int healthNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeHealthFromServer called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeHealthFromServer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)healthNum);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeHealthFromServer");
	}

	public void CallRpcChangeHealthMax(int healthMax)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeHealthMax called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeHealthMax);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)healthMax);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeHealthMax");
	}

	public void CallRpcDamageSimpleObject(Vector2 objectPos, int damageVal)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDamageSimpleObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDamageSimpleObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectPos);
		networkWriter.WritePackedUInt32((uint)damageVal);
		this.SendRPCInternal(networkWriter, 0, "RpcDamageSimpleObject");
	}

	public void CallRpcAddTrait(string traitName)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddTrait called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddTrait);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(traitName);
		this.SendRPCInternal(networkWriter, 0, "RpcAddTrait");
	}

	public void CallRpcRemoveTrait(string traitName)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRemoveTrait called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcRemoveTrait);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(traitName);
		this.SendRPCInternal(networkWriter, 0, "RpcRemoveTrait");
	}

	public void CallRpcAddStatusEffect(string statusEffectName, NetworkInstanceId causingAgentID, bool showText, NetworkInstanceId cameFromClient, bool dontPrevent, int specificTime)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddStatusEffect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddStatusEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(statusEffectName);
		networkWriter.Write(causingAgentID);
		networkWriter.Write(showText);
		networkWriter.Write(cameFromClient);
		networkWriter.Write(dontPrevent);
		networkWriter.WritePackedUInt32((uint)specificTime);
		this.SendRPCInternal(networkWriter, 0, "RpcAddStatusEffect");
	}

	public void CallRpcAddStatusEffectSpecial(string statusEffectName, NetworkInstanceId causingAgentID, bool showText, NetworkInstanceId cameFromClient, bool dontPrevent)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddStatusEffectSpecial called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddStatusEffectSpecial);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(statusEffectName);
		networkWriter.Write(causingAgentID);
		networkWriter.Write(showText);
		networkWriter.Write(cameFromClient);
		networkWriter.Write(dontPrevent);
		this.SendRPCInternal(networkWriter, 0, "RpcAddStatusEffectSpecial");
	}

	public void CallRpcRemoveStatusEffect(string statusEffectName, bool showText, NetworkInstanceId cameFromClient)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRemoveStatusEffect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcRemoveStatusEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(statusEffectName);
		networkWriter.Write(showText);
		networkWriter.Write(cameFromClient);
		this.SendRPCInternal(networkWriter, 0, "RpcRemoveStatusEffect");
	}

	public void CallRpcAddShakedownPerson(NetworkInstanceId myAgentID, int shookDownNum, bool playSound)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddShakedownPerson called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddShakedownPerson);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.WritePackedUInt32((uint)shookDownNum);
		networkWriter.Write(playSound);
		this.SendRPCInternal(networkWriter, 0, "RpcAddShakedownPerson");
	}

	public void CallRpcRemoveShakedownPerson(NetworkInstanceId myAgentID, int shakedownAmount)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRemoveShakedownPerson called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcRemoveShakedownPerson);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		networkWriter.WritePackedUInt32((uint)shakedownAmount);
		this.SendRPCInternal(networkWriter, 0, "RpcRemoveShakedownPerson");
	}

	public void CallRpcEnterBox()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcEnterBox called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcEnterBox);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcEnterBox");
	}

	public void CallRpcExitBox()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcExitBox called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcExitBox);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcExitBox");
	}

	public void CallRpcTeleportEffects(Vector3 pos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTeleportEffects called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTeleportEffects);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		this.SendRPCInternal(networkWriter, 0, "RpcTeleportEffects");
	}

	public void CallRpcTeleportReturnEffects(Vector3 pos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTeleportReturnEffects called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTeleportReturnEffects);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		this.SendRPCInternal(networkWriter, 0, "RpcTeleportReturnEffects");
	}

	public void CallRpcTeleportToLocation(Vector3 pos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcTeleportToLocation called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcTeleportToLocation);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		this.SendRPCInternal(networkWriter, 0, "RpcTeleportToLocation");
	}

	public void CallRpcGib(int gibType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcGib called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcGib);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)gibType);
		this.SendRPCInternal(networkWriter, 0, "RpcGib");
	}

	public void CallRpcDisappear()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDisappear called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDisappear);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDisappear");
	}

	public void CallRpcDisappearNoDead()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDisappearNoDead called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDisappearNoDead);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDisappearNoDead");
	}

	public new void CallRpcDisappearWarZoneSpecial()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDisappearWarZoneSpecial called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDisappearWarZoneSpecial);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDisappearWarZoneSpecial");
	}

	public void CallRpcSetupDeath(bool knockedOut, bool arrested, bool resurrect, bool noSFX)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetupDeath called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetupDeath);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(knockedOut);
		networkWriter.Write(arrested);
		networkWriter.Write(resurrect);
		networkWriter.Write(noSFX);
		this.SendRPCInternal(networkWriter, 0, "RpcSetupDeath");
	}

	public void CallRpcRespawnAsGhost()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRespawnAsGhost called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcRespawnAsGhost);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcRespawnAsGhost");
	}

	public void CallRpcReturnFromGhost(int myHealth)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcReturnFromGhost called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcReturnFromGhost);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myHealth);
		this.SendRPCInternal(networkWriter, 0, "RpcReturnFromGhost");
	}

	public void CallRpcResurrectFromKnockout(NetworkInstanceId myAgentID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcResurrectFromKnockout called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcResurrectFromKnockout);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		this.SendRPCInternal(networkWriter, 0, "RpcResurrectFromKnockout");
	}

	public void CallRpcResurrect(bool wasKnockedOut, int agentHealth, bool isZombie)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcResurrect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcResurrect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(wasKnockedOut);
		networkWriter.WritePackedUInt32((uint)agentHealth);
		networkWriter.Write(isZombie);
		this.SendRPCInternal(networkWriter, 0, "RpcResurrect");
	}

	public void CallRpcFellInHole()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFellInHole called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFellInHole);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFellInHole");
	}

	public void CallRpcFellInHoleReturnNPC()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFellInHoleReturnNPC called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFellInHoleReturnNPC);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFellInHoleReturnNPC");
	}

	public void CallRpcDestroyWall(Vector2[] wallPos, Vector2[] objectPos, bool burntDown, bool makeNoise, NetworkInstanceId myAgentID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyWall called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDestroyWall);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, wallPos);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, objectPos);
		networkWriter.Write(burntDown);
		networkWriter.Write(makeNoise);
		networkWriter.Write(myAgentID);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyWall");
	}

	public void CallRpcSpillLiquid(Vector2 pos, string liquidType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpillLiquid called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSpillLiquid);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		networkWriter.Write(liquidType);
		this.SendRPCInternal(networkWriter, 0, "RpcSpillLiquid");
	}

	public void CallRpcSpillOoze(Vector2 pos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpillOoze called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSpillOoze);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		this.SendRPCInternal(networkWriter, 0, "RpcSpillOoze");
	}

	public void CallRpcAgentSpillOil(Vector2 pos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAgentSpillOil called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAgentSpillOil);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		this.SendRPCInternal(networkWriter, 0, "RpcAgentSpillOil");
	}

	public void CallRpcDestroyWindow(int posX, int posY)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyWindow called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDestroyWindow);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)posX);
		networkWriter.WritePackedUInt32((uint)posY);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyWindow");
	}

	public void CallRpcSay(string myDialogue, bool importantText)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSay called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSay);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myDialogue);
		networkWriter.Write(importantText);
		this.SendRPCInternal(networkWriter, 0, "RpcSay");
	}

	public void CallRpcSayDialogue(string type, bool importantText, NetworkInstanceId myNetID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSayDialogue called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSayDialogue);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(type);
		networkWriter.Write(importantText);
		networkWriter.Write(myNetID);
		this.SendRPCInternal(networkWriter, 0, "RpcSayDialogue");
	}

	public void CallRpcSendChatAnnouncement(string myMessage, string myMessage2, string myMessage3, int myMessage4)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSendChatAnnouncement called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSendChatAnnouncement);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myMessage);
		networkWriter.Write(myMessage2);
		networkWriter.Write(myMessage3);
		networkWriter.WritePackedUInt32((uint)myMessage4);
		this.SendRPCInternal(networkWriter, 0, "RpcSendChatAnnouncement");
	}

	public void CallRpcSendChatMessage(string myMessage)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSendChatMessage called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSendChatMessage);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myMessage);
		this.SendRPCInternal(networkWriter, 0, "RpcSendChatMessage");
	}

	public void CallRpcSendChatMessageEmote(string myMessage)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSendChatMessageEmote called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSendChatMessageEmote);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myMessage);
		this.SendRPCInternal(networkWriter, 0, "RpcSendChatMessageEmote");
	}

	public void CallRpcLoadedMutators(string[] challengesArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcLoadedMutators called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcLoadedMutators);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, challengesArray);
		this.SendRPCInternal(networkWriter, 0, "RpcLoadedMutators");
	}

	public void CallRpcSetRel(NetworkInstanceId otherAgentID, int relType, bool justHitByAgent3)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetRel called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetRel);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		networkWriter.WritePackedUInt32((uint)relType);
		networkWriter.Write(justHitByAgent3);
		this.SendRPCInternal(networkWriter, 0, "RpcSetRel");
	}

	public void CallRpcStopMindControl(NetworkInstanceId otherAgentID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStopMindControl called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStopMindControl);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(otherAgentID);
		this.SendRPCInternal(networkWriter, 0, "RpcStopMindControl");
	}

	public void CallRpcSetGangMugging(int myGang)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetGangMugging called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetGangMugging);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myGang);
		this.SendRPCInternal(networkWriter, 0, "RpcSetGangMugging");
	}

	public void CallRpcSetGangMuggingOff()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetGangMuggingOff called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetGangMuggingOff);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcSetGangMuggingOff");
	}

	public void CallRpcSetCopBotAccosting()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetCopBotAccosting called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetCopBotAccosting);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcSetCopBotAccosting");
	}

	public void CallRpcSetCopBotAccostingOff()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetCopBotAccostingOff called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetCopBotAccostingOff);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcSetCopBotAccostingOff");
	}

	public void CallRpcPlayObjectAnim(NetworkInstanceId objectID, int animNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcPlayObjectAnim called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcPlayObjectAnim);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		networkWriter.WritePackedUInt32((uint)animNum);
		this.SendRPCInternal(networkWriter, 0, "RpcPlayObjectAnim");
	}

	public void CallRpcAgentFlash()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAgentFlash called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAgentFlash);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcAgentFlash");
	}

	public void CallRpcScreenEffect(byte effectNameByte)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcScreenEffect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcScreenEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)effectNameByte);
		this.SendRPCInternal(networkWriter, 0, "RpcScreenEffect");
	}

	public void CallRpcChangeLakeColor(Vector2[] lakeArray, string lakeColor)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeLakeColor called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeLakeColor);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, lakeArray);
		networkWriter.Write(lakeColor);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeLakeColor");
	}

	public void CallRpcChangeLakeColor2(Vector2[] lakeArray, byte[] lakeArrayByte)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeLakeColor2 called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeLakeColor2);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, lakeArray);
		networkWriter.WriteBytesFull(lakeArrayByte);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeLakeColor2");
	}

	public void CallRpcAcceptQuest()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAcceptQuest called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAcceptQuest);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcAcceptQuest");
	}

	public void CallRpcPlayQuestNotification(string notificationType, int myQuestNum, NetworkInstanceId myPlayerID, string extraString)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcPlayQuestNotification called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcPlayQuestNotification);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(notificationType);
		networkWriter.WritePackedUInt32((uint)myQuestNum);
		networkWriter.Write(myPlayerID);
		networkWriter.Write(extraString);
		this.SendRPCInternal(networkWriter, 0, "RpcPlayQuestNotification");
	}

	public void CallRpcUpdateQuest(string newState)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUpdateQuest called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUpdateQuest);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(newState);
		this.SendRPCInternal(networkWriter, 0, "RpcUpdateQuest");
	}

	public void CallRpcCreateBigQuestMarker(NetworkInstanceId myPlayerID, string questMarkerType, bool extraVar)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcCreateBigQuestMarker called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcCreateBigQuestMarker);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myPlayerID);
		networkWriter.Write(questMarkerType);
		networkWriter.Write(extraVar);
		this.SendRPCInternal(networkWriter, 0, "RpcCreateBigQuestMarker");
	}

	public void CallRpcRecreateQuestMarker(NetworkInstanceId objectID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRecreateQuestMarker called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcRecreateQuestMarker);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(objectID);
		this.SendRPCInternal(networkWriter, 0, "RpcRecreateQuestMarker");
	}

	public void CallRpcUnlock(string unlockName, string unlockType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUnlock called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUnlock);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(unlockName);
		networkWriter.Write(unlockType);
		this.SendRPCInternal(networkWriter, 0, "RpcUnlock");
	}

	public void CallRpcUnlockEarly(string unlockName, string unlockType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUnlockEarly called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUnlockEarly);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(unlockName);
		networkWriter.Write(unlockType);
		this.SendRPCInternal(networkWriter, 0, "RpcUnlockEarly");
	}

	public void CallRpcUnlockAll(string unlockName, string unlockType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUnlockAll called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUnlockAll);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(unlockName);
		networkWriter.Write(unlockType);
		this.SendRPCInternal(networkWriter, 0, "RpcUnlockAll");
	}

	public void CallRpcUnlockAllEarly(string unlockName, string unlockType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUnlockAllEarly called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUnlockAllEarly);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(unlockName);
		networkWriter.Write(unlockType);
		this.SendRPCInternal(networkWriter, 0, "RpcUnlockAllEarly");
	}

	public void CallRpcUnlockProgressAll(string unlockName, string unlockType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcUnlockProgressAll called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcUnlockProgressAll);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(unlockName);
		networkWriter.Write(unlockType);
		this.SendRPCInternal(networkWriter, 0, "RpcUnlockProgressAll");
	}

	public void CallRpcAddNuggets(int nuggetNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddNuggets called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddNuggets);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)nuggetNum);
		this.SendRPCInternal(networkWriter, 0, "RpcAddNuggets");
	}

	public void CallRpcAddSkillPoints(string pointsType, int extraNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddSkillPoints called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddSkillPoints);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pointsType);
		networkWriter.WritePackedUInt32((uint)extraNum);
		this.SendRPCInternal(networkWriter, 0, "RpcAddSkillPoints");
	}

	public void CallRpcAddToStatInt(string statName, int numPoints)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddToStatInt called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddToStatInt);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(statName);
		networkWriter.WritePackedUInt32((uint)numPoints);
		this.SendRPCInternal(networkWriter, 0, "RpcAddToStatInt");
	}

	public void CallRpcAddToStatBool(string statName, bool trueFalse)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddToStatBool called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAddToStatBool);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(statName);
		networkWriter.Write(trueFalse);
		this.SendRPCInternal(networkWriter, 0, "RpcAddToStatBool");
	}

	public void CallRpcChangeElectionPoints(NetworkInstanceId myAgentID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeElectionPoints called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeElectionPoints);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeElectionPoints");
	}

	public void CallRpcChangeMainElectionScore(int numPoints)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcChangeMainElectionScore called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcChangeMainElectionScore);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)numPoints);
		this.SendRPCInternal(networkWriter, 0, "RpcChangeMainElectionScore");
	}

	public void CallRpcGiveMissionElectionBonus()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcGiveMissionElectionBonus called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcGiveMissionElectionBonus);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcGiveMissionElectionBonus");
	}

	public void CallRpcLevelFeelingEvent(int eventNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcLevelFeelingEvent called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcLevelFeelingEvent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)eventNum);
		this.SendRPCInternal(networkWriter, 0, "RpcLevelFeelingEvent");
	}

	public void CallRpcSpawnBombFalling(Vector3 bombPos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSpawnBombFalling called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSpawnBombFalling);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(bombPos);
		this.SendRPCInternal(networkWriter, 0, "RpcSpawnBombFalling");
	}

	public void CallRpcEndLevelFeeling()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcEndLevelFeeling called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcEndLevelFeeling);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcEndLevelFeeling");
	}

	public void CallRpcStopClock()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStopClock called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStopClock);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcStopClock");
	}

	public void CallRpcWaitForEveryoneToFinishLevelTimeout()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcWaitForEveryoneToFinishLevelTimeout called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcWaitForEveryoneToFinishLevelTimeout);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcWaitForEveryoneToFinishLevelTimeout");
	}

	public void CallRpcFinishLevel()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFinishLevel called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFinishLevel);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFinishLevel");
	}

	public void CallRpcFinishLevelAll()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFinishLevelAll called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFinishLevelAll);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFinishLevelAll");
	}

	public void CallRpcLoadSavedClient(string characterName, string[] traitArray, string[] statusEffectArray, string[] invItemArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcLoadSavedClient called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcLoadSavedClient);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, traitArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, statusEffectArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, invItemArray);
		this.SendRPCInternal(networkWriter, 0, "RpcLoadSavedClient");
	}

	public void CallRpcCharacterSelected(string characterName, bool finishedBigQuest)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcCharacterSelected called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcCharacterSelected);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		networkWriter.Write(finishedBigQuest);
		this.SendRPCInternal(networkWriter, 0, "RpcCharacterSelected");
	}

	public void CallRpcCharacterSelectedCustom(string characterName, string realName, string bodyType, string bodyColorName, string myHairType, string hairColorName, string facialHair, string skinColorName, string legsColorName, string eyesType, string eyesColorName, string startingHeadPiece, bool exceededPoints, string[] traitArray, string[] statusEffectArray, int strength, int endurance, int accuracy, int speed, string bigQuest)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcCharacterSelectedCustom called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcCharacterSelectedCustom);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(characterName);
		networkWriter.Write(realName);
		networkWriter.Write(bodyType);
		networkWriter.Write(bodyColorName);
		networkWriter.Write(myHairType);
		networkWriter.Write(hairColorName);
		networkWriter.Write(facialHair);
		networkWriter.Write(skinColorName);
		networkWriter.Write(legsColorName);
		networkWriter.Write(eyesType);
		networkWriter.Write(eyesColorName);
		networkWriter.Write(startingHeadPiece);
		networkWriter.Write(exceededPoints);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, traitArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, statusEffectArray);
		networkWriter.WritePackedUInt32((uint)strength);
		networkWriter.WritePackedUInt32((uint)endurance);
		networkWriter.WritePackedUInt32((uint)accuracy);
		networkWriter.WritePackedUInt32((uint)speed);
		networkWriter.Write(bigQuest);
		this.SendRPCInternal(networkWriter, 0, "RpcCharacterSelectedCustom");
	}

	public void CallRpcCharactersExceed(bool exceeds)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcCharactersExceed called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcCharactersExceed);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(exceeds);
		this.SendRPCInternal(networkWriter, 0, "RpcCharactersExceed");
	}

	public void CallRpcForceShowCharacterSelect()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcForceShowCharacterSelect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcForceShowCharacterSelect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcForceShowCharacterSelect");
	}

	public void CallRpcForceHideCharacterSelect()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcForceHideCharacterSelect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcForceHideCharacterSelect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcForceHideCharacterSelect");
	}

	public void CallRpcFinalCheckBeforSceneChange()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFinalCheckBeforSceneChange called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFinalCheckBeforSceneChange);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFinalCheckBeforSceneChange");
	}

	public void CallRpcCancelFinalCheckBeforeSceneChange()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcCancelFinalCheckBeforeSceneChange called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcCancelFinalCheckBeforeSceneChange);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcCancelFinalCheckBeforeSceneChange");
	}

	public void CallRpcLevelTransition()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcLevelTransition called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcLevelTransition);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcLevelTransition");
	}

	public void CallRpcPlayerReady()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcPlayerReady called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcPlayerReady);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcPlayerReady");
	}

	public void CallRpcRealAwake()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRealAwake called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcRealAwake);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcRealAwake");
	}

	public void CallRpcSwitchCameraAtExit()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSwitchCameraAtExit called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSwitchCameraAtExit);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcSwitchCameraAtExit");
	}

	public void CallRpcAllDead(bool suicided)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAllDead called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcAllDead);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(suicided);
		this.SendRPCInternal(networkWriter, 0, "RpcAllDead");
	}

	public void CallRpcSuicide(bool demoOver)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSuicide called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSuicide);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(demoOver);
		this.SendRPCInternal(networkWriter, 0, "RpcSuicide");
	}

	public void CallRpcGiveContinues(int setContinues)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcGiveContinues called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcGiveContinues);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)setContinues);
		this.SendRPCInternal(networkWriter, 0, "RpcGiveContinues");
	}

	public void CallRpcFadeOut()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFadeOut called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFadeOut);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFadeOut");
	}

	public void CallRpcNextLevel()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcNextLevel called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcNextLevel);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcNextLevel");
	}

	public void CallRpcContinueGame()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcContinueGame called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcContinueGame);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcContinueGame");
	}

	public void CallRpcFloorComplete()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcFloorComplete called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcFloorComplete);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcFloorComplete");
	}

	public void CallRpcRestartGame(int myLevel)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRestartGame called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcRestartGame);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)myLevel);
		this.SendRPCInternal(networkWriter, 0, "RpcRestartGame");
	}

	public void CallRpcQuitToMainMenu()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcQuitToMainMenu called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcQuitToMainMenu);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcQuitToMainMenu");
	}

	public void CallRpcQuitToMainMenuThisAgent()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcQuitToMainMenuThisAgent called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcQuitToMainMenuThisAgent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcQuitToMainMenuThisAgent");
	}

	public void CallRpcBodyguardedDialogue(string bodyguardedNeed)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcBodyguardedDialogue called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcBodyguardedDialogue);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(bodyguardedNeed);
		this.SendRPCInternal(networkWriter, 0, "RpcBodyguardedDialogue");
	}

	public void CallRpcSetMindControlOpponent(NetworkInstanceId agentID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetMindControlOpponent called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetMindControlOpponent);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(agentID);
		this.SendRPCInternal(networkWriter, 0, "RpcSetMindControlOpponent");
	}

	public void CallRpcSetMindControlOpponentNull()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetMindControlOpponentNull called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetMindControlOpponentNull);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcSetMindControlOpponentNull");
	}

	public void CallRpcCantPressGameplayButtons(bool cantPress, string myType)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcCantPressGameplayButtons called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcCantPressGameplayButtons);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(cantPress);
		networkWriter.Write(myType);
		this.SendRPCInternal(networkWriter, 0, "RpcCantPressGameplayButtons");
	}

	public void CallRpcClearPlayerData(int playerColor)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcClearPlayerData called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcClearPlayerData);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)playerColor);
		this.SendRPCInternal(networkWriter, 0, "RpcClearPlayerData");
	}

	public void CallRpcSetBool(byte boolType, bool setting)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetBool called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetBool);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)boolType);
		networkWriter.Write(setting);
		this.SendRPCInternal(networkWriter, 0, "RpcSetBool");
	}

	public void CallRpcSetString(byte stringType, string setting)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetString called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSetString);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)stringType);
		networkWriter.Write(setting);
		this.SendRPCInternal(networkWriter, 0, "RpcSetString");
	}

	public void CallRpcDisconnectNotify(string playerUniqueID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDisconnectNotify called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDisconnectNotify);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playerUniqueID);
		this.SendRPCInternal(networkWriter, 0, "RpcDisconnectNotify");
	}

	public void CallRpcDisconnectNotify2(string playerUniqueID)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDisconnectNotify2 called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDisconnectNotify2);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playerUniqueID);
		this.SendRPCInternal(networkWriter, 0, "RpcDisconnectNotify2");
	}

	public void CallRpcSuccessfulReconnect(string playerUniqueID, int methodUsed)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSuccessfulReconnect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcSuccessfulReconnect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(playerUniqueID);
		networkWriter.WritePackedUInt32((uint)methodUsed);
		this.SendRPCInternal(networkWriter, 0, "RpcSuccessfulReconnect");
	}

	public void CallRpcServerQuit()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcServerQuit called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcServerQuit);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcServerQuit");
	}

	public void CallRpcStartEndingCinematic()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStartEndingCinematic called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStartEndingCinematic);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcStartEndingCinematic");
	}

	public void CallRpcStartEndingCinematic2()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcStartEndingCinematic2 called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcStartEndingCinematic2);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcStartEndingCinematic2");
	}

	public void CallRpcDoOnStartHost()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDoOnStartHost called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDoOnStartHost);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDoOnStartHost");
	}

	public void CallRpcDoOnStartClient(Vector3 spawnPosition)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDoOnStartClient called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kRpcRpcDoOnStartClient);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(spawnPosition);
		this.SendRPCInternal(networkWriter, 0, "RpcDoOnStartClient");
	}

	public void CallTargetRetrieveAllSlaveOwners(NetworkConnection targetConnection, NetworkInstanceId myAgentID, NetworkInstanceId[] slaveOwnerArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveAllSlaveOwners called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveAllSlaveOwners called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveAllSlaveOwners);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		GeneratedNetworkCode._WriteArrayNetworkInstanceId_None(networkWriter, slaveOwnerArray);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveAllSlaveOwners");
	}

	public void CallTargetRetrieveTraits(NetworkConnection targetConnection, NetworkInstanceId myAgentID, string[] traitArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveTraits called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveTraits called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveTraits);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(myAgentID);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, traitArray);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveTraits");
	}

	public void CallTargetRetrieveUsedChunks(NetworkConnection targetConnection, short[] usedChunksArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveUsedChunks called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveUsedChunks called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveUsedChunks);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayInt16_None(networkWriter, usedChunksArray);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveUsedChunks");
	}

	public void CallTargetRetrieveLoadLevelStuff(NetworkConnection targetConnection, int gameState, Vector2[] destroyedWallArray, Vector2[] lakeArray, Vector2[] lakeLightArray, Vector2[] changedLakeColorArray, byte[] changedLakeColorByteArray, Vector2[] waterArray, Vector2[] oilArray, Vector2[] oozeArray, Vector2[] doorPositionsArray, Vector2[] windowPositionsNSArray, Vector2[] windowPositionsEWArray, string[] simpleObjectArray, Vector2[] simpleObjectPositionArray, Vector2[] bushShakingArray, int[] lightsOffArray, string[] challengesArray, string userSetSeed, bool charactersExceed, float stockPrice, bool hasLakes)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)gameState);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, destroyedWallArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, lakeArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, lakeLightArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, changedLakeColorArray);
		networkWriter.WriteBytesFull(changedLakeColorByteArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, waterArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, oilArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, oozeArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, doorPositionsArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, windowPositionsNSArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, windowPositionsEWArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, simpleObjectArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, simpleObjectPositionArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, bushShakingArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, lightsOffArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, challengesArray);
		networkWriter.Write(userSetSeed);
		networkWriter.Write(charactersExceed);
		networkWriter.Write(stockPrice);
		networkWriter.Write(hasLakes);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveLoadLevelStuff");
	}

	public void CallTargetRetrieveLoadLevelStuff3(NetworkConnection targetConnection, int gameState, Vector2[] destroyedWallArray, Vector2[] lakeArray, Vector2[] lakeLightArray, Vector2[] changedLakeColorArray, byte[] changedLakeColorByteArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff3 called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff3 called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff3);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)gameState);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, destroyedWallArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, lakeArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, lakeLightArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, changedLakeColorArray);
		networkWriter.WriteBytesFull(changedLakeColorByteArray);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveLoadLevelStuff3");
	}

	public void CallTargetRetrieveLoadLevelStuff4(NetworkConnection targetConnection, Vector2[] waterArray, Vector2[] oilArray, Vector2[] oozeArray, Vector2[] doorPositionsArray, Vector2[] windowPositionsNSArray, Vector2[] windowPositionsEWArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff4 called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff4 called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff4);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, waterArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, oilArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, oozeArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, doorPositionsArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, windowPositionsNSArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, windowPositionsEWArray);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveLoadLevelStuff4");
	}

	public void CallTargetRetrieveLoadLevelStuff5(NetworkConnection targetConnection, string[] simpleObjectArray, Vector2[] simpleObjectPositionArray, Vector2[] bushShakingArray, int[] lightsOffArray, string[] challengesArray, string userSetSeed, bool charactersExceed, float stockPrice, bool hasLakes)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff5 called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveLoadLevelStuff5 called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff5);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, simpleObjectArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, simpleObjectPositionArray);
		GeneratedNetworkCode._WriteArrayVector2_None(networkWriter, bushShakingArray);
		GeneratedNetworkCode._WriteArrayInt32_None(networkWriter, lightsOffArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, challengesArray);
		networkWriter.Write(userSetSeed);
		networkWriter.Write(charactersExceed);
		networkWriter.Write(stockPrice);
		networkWriter.Write(hasLakes);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveLoadLevelStuff5");
	}

	public void CallTargetGotAllQuests(NetworkConnection targetConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetGotAllQuests called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetGotAllQuests called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetGotAllQuests);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetGotAllQuests");
	}

	public void CallTargetRetrieveQuests(NetworkConnection targetConnection, int totalNumQuests, string questType, NetworkInstanceId questGiverID, NetworkInstanceId questEnderID, NetworkInstanceId questTarget1ID, NetworkInstanceId questTarget2ID, NetworkInstanceId questTarget3ID, string questTargetName1, string questTargetName2, string questTargetName3, string startingItemName, string rewardItemName, string targetItemName, int questSlotNum, int startingItemCount, int rewardItemCount, int chunkTarget, int chosenChunkID, int triggerPoint, int extraVar)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveQuests called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveQuests called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveQuests);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)totalNumQuests);
		networkWriter.Write(questType);
		networkWriter.Write(questGiverID);
		networkWriter.Write(questEnderID);
		networkWriter.Write(questTarget1ID);
		networkWriter.Write(questTarget2ID);
		networkWriter.Write(questTarget3ID);
		networkWriter.Write(questTargetName1);
		networkWriter.Write(questTargetName2);
		networkWriter.Write(questTargetName3);
		networkWriter.Write(startingItemName);
		networkWriter.Write(rewardItemName);
		networkWriter.Write(targetItemName);
		networkWriter.WritePackedUInt32((uint)questSlotNum);
		networkWriter.WritePackedUInt32((uint)startingItemCount);
		networkWriter.WritePackedUInt32((uint)rewardItemCount);
		networkWriter.WritePackedUInt32((uint)chunkTarget);
		networkWriter.WritePackedUInt32((uint)chosenChunkID);
		networkWriter.WritePackedUInt32((uint)triggerPoint);
		networkWriter.WritePackedUInt32((uint)extraVar);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveQuests");
	}

	public void CallTargetCheckIfOnHomeBaseCharacterSelect(NetworkConnection targetConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetCheckIfOnHomeBaseCharacterSelect called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetCheckIfOnHomeBaseCharacterSelect called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetCheckIfOnHomeBaseCharacterSelect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetCheckIfOnHomeBaseCharacterSelect");
	}

	public void CallTargetPlayerReady(NetworkConnection targetConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetPlayerReady called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetPlayerReady called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetPlayerReady);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetPlayerReady");
	}

	public void CallTargetReadyForObjects(NetworkConnection targetConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetReadyForObjects called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetReadyForObjects called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetReadyForObjects);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetReadyForObjects");
	}

	public void CallTargetSetNewCharacterEveryLevel(NetworkConnection targetConnection, string player1Char, string player2Char, string player3Char, string player4Char)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetSetNewCharacterEveryLevel called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetSetNewCharacterEveryLevel called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetSetNewCharacterEveryLevel);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(player1Char);
		networkWriter.Write(player2Char);
		networkWriter.Write(player3Char);
		networkWriter.Write(player4Char);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetSetNewCharacterEveryLevel");
	}

	public void CallTargetRetrieveSyringes(NetworkConnection targetConnection, string[] colorArray, string[] effectArray)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveSyringes called on client.");
			return;
		}
		if (targetConnection is ULocalConnectionToServer)
		{
			Debug.LogError("TargetRPC Function TargetRetrieveSyringes called on connection to server");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMult.kTargetRpcTargetRetrieveSyringes);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, colorArray);
		GeneratedNetworkCode._WriteArrayString_None(networkWriter, effectArray);
		this.SendTargetRPCInternal(targetConnection, networkWriter, 0, "TargetRetrieveSyringes");
	}

	static ObjectMult()
	{
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdProvideWalkingToServer, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdProvideWalkingToServer));
		ObjectMult.kCmdCmdProvideRotationToServer = 361686926;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdProvideRotationToServer, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdProvideRotationToServer));
		ObjectMult.kCmdCmdProvideInfluenceAngleToServer = 209907054;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdProvideInfluenceAngleToServer, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdProvideInfluenceAngleToServer));
		ObjectMult.kCmdCmdAttackMeleeObject = 1299706556;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAttackMeleeObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAttackMeleeObject));
		ObjectMult.kCmdCmdNPCAttackMeleeObject = -9086055;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdNPCAttackMeleeObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdNPCAttackMeleeObject));
		ObjectMult.kCmdCmdAttackMeleePos = -994583561;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAttackMeleePos, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAttackMeleePos));
		ObjectMult.kCmdCmdNPCAttackMeleePos = -195205062;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdNPCAttackMeleePos, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdNPCAttackMeleePos));
		ObjectMult.kCmdCmdAttackProjectileObject = 2142008127;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAttackProjectileObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAttackProjectileObject));
		ObjectMult.kCmdCmdAttackProjectileObjectNPC = -2059895006;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAttackProjectileObjectNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAttackProjectileObjectNPC));
		ObjectMult.kCmdCmdAttackProjectilePos = 1466425940;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAttackProjectilePos, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAttackProjectilePos));
		ObjectMult.kCmdCmdNPCAttackProjectilePos = 2142144497;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdNPCAttackProjectilePos, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdNPCAttackProjectilePos));
		ObjectMult.kCmdCmdNPCAttackProjectilePosMore = 1954272998;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdNPCAttackProjectilePosMore, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdNPCAttackProjectilePosMore));
		ObjectMult.kCmdCmdAttackProjectilePosMore = -1049933879;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAttackProjectilePosMore, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAttackProjectilePosMore));
		ObjectMult.kCmdCmdStopHoldAttack = -580299048;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStopHoldAttack, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStopHoldAttack));
		ObjectMult.kCmdCmdSendHoldAttackAimPoint = 68322377;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSendHoldAttackAimPoint, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSendHoldAttackAimPoint));
		ObjectMult.kCmdCmdThrowItem = -1995189142;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdThrowItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdThrowItem));
		ObjectMult.kCmdCmdNPCThrowItem = -1788712377;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdNPCThrowItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdNPCThrowItem));
		ObjectMult.kCmdCmdMeleeHitAgent = -792571497;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitAgent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitAgent));
		ObjectMult.kCmdCmdMeleeHitAgentNPC = -2062163510;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitAgentNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitAgentNPC));
		ObjectMult.kCmdCmdMeleeHitMelee = -781542394;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitMelee, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitMelee));
		ObjectMult.kCmdCmdMeleeHitMeleeNPC = 88329467;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitMeleeNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitMeleeNPC));
		ObjectMult.kCmdCmdMeleeHitObjectReal = 506918443;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitObjectReal, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitObjectReal));
		ObjectMult.kCmdCmdMeleeHitObjectRealNPC = 502400182;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitObjectRealNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitObjectRealNPC));
		ObjectMult.kCmdCmdMeleeHitItem = -856599999;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitItem));
		ObjectMult.kCmdCmdMeleeHitItemNPC = 1725180128;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitItemNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitItemNPC));
		ObjectMult.kCmdCmdMeleeHitWall = -856200968;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitWall, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitWall));
		ObjectMult.kCmdCmdMeleeHitWallNPC = 727810761;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitWallNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitWallNPC));
		ObjectMult.kCmdCmdMeleeHitAftermath = -1076284298;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMeleeHitAftermath, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMeleeHitAftermath));
		ObjectMult.kCmdCmdBulletHitAgent = -1271286877;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitAgent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitAgent));
		ObjectMult.kCmdCmdBulletHitAgentNPC = 114340926;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitAgentNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitAgentNPC));
		ObjectMult.kCmdCmdBulletHitAgentTickEnd = 1958974683;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitAgentTickEnd, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitAgentTickEnd));
		ObjectMult.kCmdCmdBulletHitAgentTickEndNPC = -200759290;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitAgentTickEndNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitAgentTickEndNPC));
		ObjectMult.kCmdCmdBulletHitObjectReal = 478608287;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitObjectReal, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitObjectReal));
		ObjectMult.kCmdCmdBulletHitObjectRealNPC = -1071867198;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitObjectRealNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitObjectRealNPC));
		ObjectMult.kCmdCmdBulletHitItem = -1287684427;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitItem));
		ObjectMult.kCmdCmdBulletHitItemNPC = 1241200620;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitItemNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitItemNPC));
		ObjectMult.kCmdCmdBulletHitFire = -1287783976;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitFire, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitFire));
		ObjectMult.kCmdCmdBulletHitFireNPC = -1724463639;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitFireNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitFireNPC));
		ObjectMult.kCmdCmdBulletHitWall = -1287285396;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBulletHitWall, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBulletHitWall));
		ObjectMult.kCmdCmdAgentTouchAgent = 187572348;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentTouchAgent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentTouchAgent));
		ObjectMult.kCmdCmdAgentTouchAgent2 = 1519775542;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentTouchAgent2, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentTouchAgent2));
		ObjectMult.kCmdCmdAgentTouchAgent3 = 1519775543;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentTouchAgent3, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentTouchAgent3));
		ObjectMult.kCmdCmdDestroyObjectSimple = -457485572;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDestroyObjectSimple, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDestroyObjectSimple));
		ObjectMult.kCmdCmdDestroyHoistingObject = -528158359;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDestroyHoistingObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDestroyHoistingObject));
		ObjectMult.kCmdCmdAgentJump = 1854849572;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentJump, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentJump));
		ObjectMult.kCmdCmdAgentJumpBattle = 729994236;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentJumpBattle, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentJumpBattle));
		ObjectMult.kCmdCmdGoUnderwater = 1497989462;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdGoUnderwater, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdGoUnderwater));
		ObjectMult.kCmdCmdLandOnLand = -1048037628;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdLandOnLand, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdLandOnLand));
		ObjectMult.kCmdCmdKnockBack = 236556588;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdKnockBack, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdKnockBack));
		ObjectMult.kCmdCmdInteract = 1793492677;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdInteract, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdInteract));
		ObjectMult.kCmdCmdInteractSimpleObject = 301403894;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdInteractSimpleObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdInteractSimpleObject));
		ObjectMult.kCmdCmdInteractFar = 547248658;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdInteractFar, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdInteractFar));
		ObjectMult.kCmdCmdStopInteract = 2145317223;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStopInteract, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStopInteract));
		ObjectMult.kCmdCmdStopInteractSimpleObject = -1567975784;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStopInteractSimpleObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStopInteractSimpleObject));
		ObjectMult.kCmdCmdBecomeHidden = -1331311776;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBecomeHidden, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBecomeHidden));
		ObjectMult.kCmdCmdBecomeNotHidden = -1251936025;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBecomeNotHidden, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBecomeNotHidden));
		ObjectMult.kCmdCmdNPCPickUp = 1719160366;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdNPCPickUp, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdNPCPickUp));
		ObjectMult.kCmdCmdStartOperating = 915015758;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStartOperating, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStartOperating));
		ObjectMult.kCmdCmdStopOperating = -1054416848;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStopOperating, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStopOperating));
		ObjectMult.kCmdCmdObjectAction = 935687012;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdObjectAction, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdObjectAction));
		ObjectMult.kCmdCmdObjectActionExtraString = 781812285;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdObjectActionExtraString, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdObjectActionExtraString));
		ObjectMult.kCmdCmdObjectActionExtraFloat = -1926690128;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdObjectActionExtraFloat, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdObjectActionExtraFloat));
		ObjectMult.kCmdCmdObjectActionExtraObjectID = -2002182202;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdObjectActionExtraObjectID, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdObjectActionExtraObjectID));
		ObjectMult.kCmdCmdSpecialAbility = -1530887296;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpecialAbility, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpecialAbility));
		ObjectMult.kCmdCmdEnslaveAnnoy = 1603808876;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdEnslaveAnnoy, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdEnslaveAnnoy));
		ObjectMult.kCmdCmdClientUseItem = -433486912;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdClientUseItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdClientUseItem));
		ObjectMult.kCmdCmdGiveFollowersHealth = 819316625;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdGiveFollowersHealth, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdGiveFollowersHealth));
		ObjectMult.kCmdCmdAgentGoHere = 6473070;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentGoHere, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentGoHere));
		ObjectMult.kCmdCmdAgentAttack = -159377730;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentAttack, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentAttack));
		ObjectMult.kCmdCmdTakeItemFromChest = 359502510;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTakeItemFromChest, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTakeItemFromChest));
		ObjectMult.kCmdCmdTakeItemFromShop = -1511946839;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTakeItemFromShop, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTakeItemFromShop));
		ObjectMult.kCmdCmdTakeItemFromAgent = 357625522;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTakeItemFromAgent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTakeItemFromAgent));
		ObjectMult.kCmdCmdSpawnExplosion = 1543906089;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpawnExplosion, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpawnExplosion));
		ObjectMult.kCmdCmdExplosionHitObject = 3753708;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdExplosionHitObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdExplosionHitObject));
		ObjectMult.kCmdCmdExplosionHitObject2 = 116364998;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdExplosionHitObject2, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdExplosionHitObject2));
		ObjectMult.kCmdCmdFireAddTimesDamaged = 1383004907;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdFireAddTimesDamaged, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdFireAddTimesDamaged));
		ObjectMult.kCmdCmdDestroyFire = 1015320161;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDestroyFire, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDestroyFire));
		ObjectMult.kCmdCmdSpawnFire = -1112192606;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpawnFire, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpawnFire));
		ObjectMult.kCmdCmdSpawnFireSimple = -1775688204;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpawnFireSimple, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpawnFireSimple));
		ObjectMult.kCmdCmdSpawnGas = -1005707795;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpawnGas, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpawnGas));
		ObjectMult.kCmdCmdMakeNonFunctional = -1811476045;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMakeNonFunctional, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMakeNonFunctional));
		ObjectMult.kCmdCmdDestroyItemFromClient = -1319269901;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDestroyItemFromClient, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDestroyItemFromClient));
		ObjectMult.kCmdCmdAddItemsPlayerStart = 144052467;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddItemsPlayerStart, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddItemsPlayerStart));
		ObjectMult.kCmdCmdAddTraitsPlayerStart = -1141199862;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddTraitsPlayerStart, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddTraitsPlayerStart));
		ObjectMult.kCmdCmdAddItem = 1522954469;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddItem));
		ObjectMult.kCmdCmdGiveItem = -1778623917;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdGiveItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdGiveItem));
		ObjectMult.kCmdCmdTakeItemFromPlayer = -1364564780;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTakeItemFromPlayer, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTakeItemFromPlayer));
		ObjectMult.kCmdCmdTakeItemFromPlayerFail = -693819886;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTakeItemFromPlayerFail, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTakeItemFromPlayerFail));
		ObjectMult.kCmdCmdDropItem = 790232881;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDropItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDropItem));
		ObjectMult.kCmdCmdSpillItem = 1376201392;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpillItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpillItem));
		ObjectMult.kCmdCmdSpillMultipleItems = -885969773;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpillMultipleItems, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpillMultipleItems));
		ObjectMult.kCmdCmdDestroyInvItem = 756882073;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDestroyInvItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDestroyInvItem));
		ObjectMult.kCmdCmdDestroyInvItemByName = -1704401029;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDestroyInvItemByName, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDestroyInvItemByName));
		ObjectMult.kCmdCmdDepleteMelee = 1969038282;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDepleteMelee, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDepleteMelee));
		ObjectMult.kCmdCmdEquipItem = 336519348;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdEquipItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdEquipItem));
		ObjectMult.kCmdCmdEquipItemWithContent = 454156159;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdEquipItemWithContent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdEquipItemWithContent));
		ObjectMult.kCmdCmdEquipTossItem = 1108377839;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdEquipTossItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdEquipTossItem));
		ObjectMult.kCmdCmdUnequipArmor = -458089641;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdUnequipArmor, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdUnequipArmor));
		ObjectMult.kCmdCmdUnequipArmorHead = -1122444841;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdUnequipArmorHead, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdUnequipArmorHead));
		ObjectMult.kCmdCmdHideGun = -710517201;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdHideGun, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdHideGun));
		ObjectMult.kCmdCmdSetStrength = -1811152940;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetStrength, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetStrength));
		ObjectMult.kCmdCmdSetStrengthBackup = -1180749130;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetStrengthBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetStrengthBackup));
		ObjectMult.kCmdCmdSetAccuracy = -1439209332;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetAccuracy, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetAccuracy));
		ObjectMult.kCmdCmdSetAccuracyBackup = -787009170;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetAccuracyBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetAccuracyBackup));
		ObjectMult.kCmdCmdSetEndurance = -1722108716;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetEndurance, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetEndurance));
		ObjectMult.kCmdCmdSetEnduranceBackup = -732813386;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetEnduranceBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetEnduranceBackup));
		ObjectMult.kCmdCmdSetSpeed = -1667518060;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetSpeed, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetSpeed));
		ObjectMult.kCmdCmdSetSpeedBackup = -1231907722;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetSpeedBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetSpeedBackup));
		ObjectMult.kCmdCmdChangeHealth = -1968337093;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdChangeHealth, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdChangeHealth));
		ObjectMult.kCmdCmdChangeHealthNPC = 458232230;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdChangeHealthNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdChangeHealthNPC));
		ObjectMult.kCmdCmdChangePlayerHealthBar = 631915575;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdChangePlayerHealthBar, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdChangePlayerHealthBar));
		ObjectMult.kCmdCmdChangeHealthMax = 458231849;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdChangeHealthMax, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdChangeHealthMax));
		ObjectMult.kCmdCmdDamageObject = 2011274397;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDamageObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDamageObject));
		ObjectMult.kCmdCmdDamageObjectNPC = -1213107964;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDamageObjectNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDamageObjectNPC));
		ObjectMult.kCmdCmdDamageSimpleObject = -1894371729;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDamageSimpleObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDamageSimpleObject));
		ObjectMult.kCmdCmdAddSpecialAbility = -260845181;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddSpecialAbility, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddSpecialAbility));
		ObjectMult.kCmdCmdAddTrait = -22956420;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddTrait, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddTrait));
		ObjectMult.kCmdCmdRemoveTrait = -1600598789;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRemoveTrait, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRemoveTrait));
		ObjectMult.kCmdCmdRetrieveTraits = 1759799504;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRetrieveTraits, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRetrieveTraits));
		ObjectMult.kCmdCmdAddStatusEffect = 152648693;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddStatusEffect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddStatusEffect));
		ObjectMult.kCmdCmdAddStatusEffectNPC = -813075796;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddStatusEffectNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddStatusEffectNPC));
		ObjectMult.kCmdCmdRemoveStatusEffect = 1976739990;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRemoveStatusEffect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRemoveStatusEffect));
		ObjectMult.kCmdCmdBecomeSuperSpecial = 374056436;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBecomeSuperSpecial, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBecomeSuperSpecial));
		ObjectMult.kCmdCmdSetSuperSpecial = -827668783;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetSuperSpecial, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetSuperSpecial));
		ObjectMult.kCmdCmdEnterBox = -882810782;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdEnterBox, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdEnterBox));
		ObjectMult.kCmdCmdExitBox = 1356435806;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdExitBox, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdExitBox));
		ObjectMult.kCmdCmdTeleport = -137107526;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTeleport, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTeleport));
		ObjectMult.kCmdCmdTeleportEffects = -1009916952;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTeleportEffects, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTeleportEffects));
		ObjectMult.kCmdCmdTeleportReturnEffects = -24919016;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdTeleportReturnEffects, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdTeleportReturnEffects));
		ObjectMult.kCmdCmdGib = -553893423;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdGib, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdGib));
		ObjectMult.kCmdCmdDisappearEndOfLevel = 1729604262;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDisappearEndOfLevel, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDisappearEndOfLevel));
		ObjectMult.kCmdCmdDisappear = -916500236;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDisappear, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDisappear));
		ObjectMult.kCmdCmdDisappearNoDead = -278238247;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDisappearNoDead, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDisappearNoDead));
		ObjectMult.kCmdCmdMechDisappear = -1409976073;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMechDisappear, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMechDisappear));
		ObjectMult.kCmdCmdSetupDeath = -382175546;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetupDeath, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetupDeath));
		ObjectMult.kCmdCmdSetupDeathNPC = 566688315;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetupDeathNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetupDeathNPC));
		ObjectMult.kCmdCmdDieAfterKnockout = 2109753573;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDieAfterKnockout, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDieAfterKnockout));
		ObjectMult.kCmdCmdRespawnAsGhost = -2062584700;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRespawnAsGhost, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRespawnAsGhost));
		ObjectMult.kCmdCmdReturnFromGhost = -1589086650;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdReturnFromGhost, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdReturnFromGhost));
		ObjectMult.kCmdCmdReturnFromGhost2 = -2017045844;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdReturnFromGhost2, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdReturnFromGhost2));
		ObjectMult.kCmdCmdResurrectFromKnockout = -828805930;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdResurrectFromKnockout, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdResurrectFromKnockout));
		ObjectMult.kCmdCmdResurrect = 1742124018;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdResurrect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdResurrect));
		ObjectMult.kCmdCmdFellInHole = 638720947;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdFellInHole, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdFellInHole));
		ObjectMult.kCmdCmdFreeSlave = -1183555556;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdFreeSlave, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdFreeSlave));
		ObjectMult.kCmdCmdRetrieveUsedChunks = -411742994;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRetrieveUsedChunks, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRetrieveUsedChunks));
		ObjectMult.kCmdCmdDestroyWall = 1015818741;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDestroyWall, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDestroyWall));
		ObjectMult.kCmdCmdSayDialogue = 797372404;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSayDialogue, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSayDialogue));
		ObjectMult.kCmdCmdSendChatAnnouncement = -1576958346;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSendChatAnnouncement, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSendChatAnnouncement));
		ObjectMult.kCmdCmdSendChatMessage = 851477880;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSendChatMessage, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSendChatMessage));
		ObjectMult.kCmdCmdSendChatMessageEmote = 1250932448;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSendChatMessageEmote, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSendChatMessageEmote));
		ObjectMult.kCmdCmdOwnCheckPosition = -1982220806;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdOwnCheckPosition, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdOwnCheckPosition));
		ObjectMult.kCmdCmdOwnCheck = -1440417359;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdOwnCheck, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdOwnCheck));
		ObjectMult.kCmdCmdOwnCheckWall = -1226326245;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdOwnCheckWall, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdOwnCheckWall));
		ObjectMult.kCmdCmdOwnCheckSlaveOwners = 1145559654;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdOwnCheckSlaveOwners, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdOwnCheckSlaveOwners));
		ObjectMult.kCmdCmdFollowerAlert = 1277357231;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdFollowerAlert, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdFollowerAlert));
		ObjectMult.kCmdCmdMindControl = 796969404;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdMindControl, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdMindControl));
		ObjectMult.kCmdCmdStopMindControl = -2013150246;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStopMindControl, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStopMindControl));
		ObjectMult.kCmdCmdStopAgentsUnderMindControl = -1687200174;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStopAgentsUnderMindControl, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStopAgentsUnderMindControl));
		ObjectMult.kCmdCmdSpawnNoise = -110673618;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpawnNoise, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpawnNoise));
		ObjectMult.kCmdCmdSpawnAgent = -122921703;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpawnAgent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpawnAgent));
		ObjectMult.kCmdCmdSpawnAssassins = -1884010590;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSpawnAssassins, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSpawnAssassins));
		ObjectMult.kCmdCmdPlayObjectAnim = 1503994259;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdPlayObjectAnim, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdPlayObjectAnim));
		ObjectMult.kCmdCmdAgentFlash = 1661788346;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAgentFlash, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAgentFlash));
		ObjectMult.kCmdCmdScreenEffect = 655390252;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdScreenEffect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdScreenEffect));
		ObjectMult.kCmdCmdRetrieveLoadLevelStuff = -48002047;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRetrieveLoadLevelStuff, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRetrieveLoadLevelStuff));
		ObjectMult.kCmdCmdRetrieveLoadLevelStuff3 = -1488063406;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRetrieveLoadLevelStuff3, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRetrieveLoadLevelStuff3));
		ObjectMult.kCmdCmdRetrieveLoadLevelStuff4 = -1488063405;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRetrieveLoadLevelStuff4, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRetrieveLoadLevelStuff4));
		ObjectMult.kCmdCmdRetrieveLoadLevelStuff5 = -1488063404;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRetrieveLoadLevelStuff5, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRetrieveLoadLevelStuff5));
		ObjectMult.kCmdCmdAcceptQuest = -681023029;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAcceptQuest, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAcceptQuest));
		ObjectMult.kCmdCmdCompleteQuest = -533339142;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdCompleteQuest, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdCompleteQuest));
		ObjectMult.kCmdCmdAddBigQuestPoints = 160961175;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdAddBigQuestPoints, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdAddBigQuestPoints));
		ObjectMult.kCmdCmdFinishLevel = 33100738;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdFinishLevel, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdFinishLevel));
		ObjectMult.kCmdCmdFinishLevelRealMult = 967095760;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdFinishLevelRealMult, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdFinishLevelRealMult));
		ObjectMult.kCmdCmdLoadSavedClient = -1380244227;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdLoadSavedClient, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdLoadSavedClient));
		ObjectMult.kCmdCmdCharacterSelected = -1575741131;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdCharacterSelected, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdCharacterSelected));
		ObjectMult.kCmdCmdCharacterSelectedCustom = -1417472762;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdCharacterSelectedCustom, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdCharacterSelectedCustom));
		ObjectMult.kCmdCmdCharacterSelectedInitial = -171573169;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdCharacterSelectedInitial, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdCharacterSelectedInitial));
		ObjectMult.kCmdCmdCharacterSelectedInitialCustom = -716324704;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdCharacterSelectedInitialCustom, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdCharacterSelectedInitialCustom));
		ObjectMult.kCmdCmdForceShowCharacterSelect = 1789441644;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdForceShowCharacterSelect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdForceShowCharacterSelect));
		ObjectMult.kCmdCmdForceHideCharacterSelect = 89801095;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdForceHideCharacterSelect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdForceHideCharacterSelect));
		ObjectMult.kCmdCmdCheckIfOnHomeBaseCharacterSelect = -1106686720;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdCheckIfOnHomeBaseCharacterSelect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdCheckIfOnHomeBaseCharacterSelect));
		ObjectMult.kCmdCmdFinalCheckBeforSceneChange = -1044470281;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdFinalCheckBeforSceneChange, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdFinalCheckBeforSceneChange));
		ObjectMult.kCmdCmdPlayerReady = -752155565;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdPlayerReady, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdPlayerReady));
		ObjectMult.kCmdCmdReadyForObjects = 1658778271;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdReadyForObjects, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdReadyForObjects));
		ObjectMult.kCmdCmdSwitchCameraAtExit = 1859489433;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSwitchCameraAtExit, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSwitchCameraAtExit));
		ObjectMult.kCmdCmdSwitchCameraForNetworkVisibility = 144627391;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSwitchCameraForNetworkVisibility, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSwitchCameraForNetworkVisibility));
		ObjectMult.kCmdCmdDemoOver = 2079585766;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDemoOver, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDemoOver));
		ObjectMult.kCmdCmdGetContinues = -1959793915;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdGetContinues, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdGetContinues));
		ObjectMult.kCmdCmdQuitToMainMenu = -1309703343;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdQuitToMainMenu, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdQuitToMainMenu));
		ObjectMult.kCmdCmdExitLevel = -2126309801;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdExitLevel, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdExitLevel));
		ObjectMult.kCmdCmdStartWithFollowers = -1263946116;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStartWithFollowers, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStartWithFollowers));
		ObjectMult.kCmdCmdStartWithFollowers2 = -527623882;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStartWithFollowers2, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStartWithFollowers2));
		ObjectMult.kCmdCmdStartWithFollowersBodyguard = -972517593;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStartWithFollowersBodyguard, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStartWithFollowersBodyguard));
		ObjectMult.kCmdCmdStartWithFollowersMech = 1138139289;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdStartWithFollowersMech, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdStartWithFollowersMech));
		ObjectMult.kCmdCmdBodyguardedDialogue = -759132629;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdBodyguardedDialogue, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdBodyguardedDialogue));
		ObjectMult.kCmdCmdRetrieveSyringes = -388534609;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdRetrieveSyringes, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdRetrieveSyringes));
		ObjectMult.kCmdCmdOpenQuestSheet = -857618218;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdOpenQuestSheet, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdOpenQuestSheet));
		ObjectMult.kCmdCmdCloseQuestSheet = 1760646726;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdCloseQuestSheet, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdCloseQuestSheet));
		ObjectMult.kCmdCmdSetBool = 361343997;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetBool, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetBool));
		ObjectMult.kCmdCmdSetString = -149366684;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetString, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetString));
		ObjectMult.kCmdCmdDontDisconnectMe = -395361516;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdDontDisconnectMe, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdDontDisconnectMe));
		ObjectMult.kCmdCmdPingServer = -638957532;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdPingServer, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdPingServer));
		ObjectMult.kCmdCmdSetMayorTurnover = 600905030;
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMult), ObjectMult.kCmdCmdSetMayorTurnover, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeCmdCmdSetMayorTurnover));
		ObjectMult.kRpcRpcAttackMeleeObject = -1601751642;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAttackMeleeObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAttackMeleeObject));
		ObjectMult.kRpcRpcAttackMeleePos = 1874301261;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAttackMeleePos, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAttackMeleePos));
		ObjectMult.kRpcRpcAttackProjectileObject = -316378475;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAttackProjectileObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAttackProjectileObject));
		ObjectMult.kRpcRpcAttackProjectilePos = 598872766;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAttackProjectilePos, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAttackProjectilePos));
		ObjectMult.kRpcRpcStartedFireGhostBlaster = 1454896648;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStartedFireGhostBlaster, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStartedFireGhostBlaster));
		ObjectMult.kRpcRpcAttackProjectilePosMore = 49492787;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAttackProjectilePosMore, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAttackProjectilePosMore));
		ObjectMult.kRpcRpcStopHoldAttack = -2006381522;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStopHoldAttack, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStopHoldAttack));
		ObjectMult.kRpcRpcSendHoldAttackAimPoint = 1904903071;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSendHoldAttackAimPoint, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSendHoldAttackAimPoint));
		ObjectMult.kRpcRpcThrowItemAtObject = 239721158;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcThrowItemAtObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcThrowItemAtObject));
		ObjectMult.kRpcRpcThrowItemAtPos = 1373372461;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcThrowItemAtPos, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcThrowItemAtPos));
		ObjectMult.kRpcRpcMeleeHitObjectFake = 755666488;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcMeleeHitObjectFake, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcMeleeHitObjectFake));
		ObjectMult.kRpcRpcMeleeHitAftermath = 317224800;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcMeleeHitAftermath, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcMeleeHitAftermath));
		ObjectMult.kRpcRpcDestroyObjectSimple = -1325038746;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDestroyObjectSimple, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDestroyObjectSimple));
		ObjectMult.kRpcRpcStopBushShaking = 287806420;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStopBushShaking, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStopBushShaking));
		ObjectMult.kRpcRpcAgentJump = 261918478;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAgentJump, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAgentJump));
		ObjectMult.kRpcRpcKnockBack = -1356374506;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcKnockBack, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcKnockBack));
		ObjectMult.kRpcRpcTurnOffLights = 223161642;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTurnOffLights, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTurnOffLights));
		ObjectMult.kRpcRpcInteractSuccess = 486739688;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcInteractSuccess, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcInteractSuccess));
		ObjectMult.kRpcRpcStopInteract = -2066217923;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStopInteract, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStopInteract));
		ObjectMult.kRpcRpcInteractSuccessSimpleObject = -1317963111;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcInteractSuccessSimpleObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcInteractSuccessSimpleObject));
		ObjectMult.kRpcRpcBecomeHidden = -1247879626;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcBecomeHidden, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcBecomeHidden));
		ObjectMult.kRpcRpcInteractSuccessLoadItemsFromChest = -1095241435;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcInteractSuccessLoadItemsFromChest, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcInteractSuccessLoadItemsFromChest));
		ObjectMult.kRpcRpcInteractSuccessLoadItemsFromInventory = 629830016;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcInteractSuccessLoadItemsFromInventory, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcInteractSuccessLoadItemsFromInventory));
		ObjectMult.kRpcRpcInteractSuccessLoadItemsFromChestAndInventory = -1873242358;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcInteractSuccessLoadItemsFromChestAndInventory, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcInteractSuccessLoadItemsFromChestAndInventory));
		ObjectMult.kRpcRpcInteractFail = -131728807;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcInteractFail, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcInteractFail));
		ObjectMult.kRpcRpcInteractFar = -1251175300;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcInteractFar, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcInteractFar));
		ObjectMult.kRpcRpcObjectActionAll = -544794361;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcObjectActionAll, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcObjectActionAll));
		ObjectMult.kRpcRpcObjectAction = 1019119162;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcObjectAction, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcObjectAction));
		ObjectMult.kRpcRpcObjectActionExtraString = 1881238951;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcObjectActionExtraString, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcObjectActionExtraString));
		ObjectMult.kRpcRpcObjectActionExtraFloat = -90109434;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcObjectActionExtraFloat, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcObjectActionExtraFloat));
		ObjectMult.kRpcRpcObjectActionExtraFloatAndString = -1997683358;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcObjectActionExtraFloatAndString, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcObjectActionExtraFloatAndString));
		ObjectMult.kRpcRpcObjectActionExtraObjectID = -2015110992;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcObjectActionExtraObjectID, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcObjectActionExtraObjectID));
		ObjectMult.kRpcRpcObjectActionExtraObjectIDAndFloat = 1801704341;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcObjectActionExtraObjectIDAndFloat, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcObjectActionExtraObjectIDAndFloat));
		ObjectMult.kRpcRpcStopSpecialAbility = -53737736;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStopSpecialAbility, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStopSpecialAbility));
		ObjectMult.kRpcRpcSpecialAbility = 1337997526;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSpecialAbility, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSpecialAbility));
		ObjectMult.kRpcRpcItemFunction = 546026480;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcItemFunction, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcItemFunction));
		ObjectMult.kRpcRpcChangeSlaveOwners = -1150525886;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeSlaveOwners, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeSlaveOwners));
		ObjectMult.kRpcRpcTakeItemFromChest = 1753011608;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTakeItemFromChest, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTakeItemFromChest));
		ObjectMult.kRpcRpcMakeChestNonInteractable = -383611345;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcMakeChestNonInteractable, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcMakeChestNonInteractable));
		ObjectMult.kRpcRpcTakeItemFromShop = -1882636929;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTakeItemFromShop, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTakeItemFromShop));
		ObjectMult.kRpcRpcTakeItemFromAgent = 1751134620;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTakeItemFromAgent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTakeItemFromAgent));
		ObjectMult.kRpcRpcSpawnExplosion = 117823615;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSpawnExplosion, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSpawnExplosion));
		ObjectMult.kRpcRpcSpawnParticleEffect = -379599731;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSpawnParticleEffect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSpawnParticleEffect));
		ObjectMult.kRpcRpcDestroyQuestMarker = 980087687;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDestroyQuestMarker, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDestroyQuestMarker));
		ObjectMult.kRpcRpcSubtractFromItemCount = -735378375;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSubtractFromItemCount, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSubtractFromItemCount));
		ObjectMult.kRpcRpcAddItem = -2723761;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddItem));
		ObjectMult.kRpcRpcTakeItemFromPlayer = -1115455702;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTakeItemFromPlayer, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTakeItemFromPlayer));
		ObjectMult.kRpcRpcDestroyInvItem = -669200401;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDestroyInvItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDestroyInvItem));
		ObjectMult.kRpcRpcDestroyInvItemByName = 1466221649;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDestroyInvItemByName, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDestroyInvItemByName));
		ObjectMult.kRpcRpcEquipItem = -1256411746;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcEquipItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcEquipItem));
		ObjectMult.kRpcRpcEquipItemWithContent = -670188459;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcEquipItemWithContent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcEquipItemWithContent));
		ObjectMult.kRpcRpcEquipTossItem = -600192807;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcEquipTossItem, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcEquipTossItem));
		ObjectMult.kRpcRpcUnequipArmor = -374657491;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUnequipArmor, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUnequipArmor));
		ObjectMult.kRpcRpcUnequipArmorHead = -1493134931;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUnequipArmorHead, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUnequipArmorHead));
		ObjectMult.kRpcRpcIdentifySyringe = 769414878;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcIdentifySyringe, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcIdentifySyringe));
		ObjectMult.kRpcRpcHideGun = 2058771865;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcHideGun, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcHideGun));
		ObjectMult.kRpcRpcFillWaterPistol = -1623982618;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFillWaterPistol, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFillWaterPistol));
		ObjectMult.kRpcRpcDestroyExtraLight = -1044346437;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDestroyExtraLight, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDestroyExtraLight));
		ObjectMult.kRpcRpcSetStrength = 685390398;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetStrength, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetStrength));
		ObjectMult.kRpcRpcSetStrengthBackup = 212759968;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetStrengthBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetStrengthBackup));
		ObjectMult.kRpcRpcSetAccuracy = 1057334006;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetAccuracy, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetAccuracy));
		ObjectMult.kRpcRpcSetAccuracyBackup = 606499928;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetAccuracyBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetAccuracyBackup));
		ObjectMult.kRpcRpcSetEndurance = -1638676566;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetEndurance, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetEndurance));
		ObjectMult.kRpcRpcSetEnduranceBackup = -483704308;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetEnduranceBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetEnduranceBackup));
		ObjectMult.kRpcRpcSetSpeed = -1718902934;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetSpeed, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetSpeed));
		ObjectMult.kRpcRpcSetSpeedBackup = 1636977100;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetSpeedBackup, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetSpeedBackup));
		ObjectMult.kRpcRpcChangePlayerHealthBar = 136970785;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangePlayerHealthBar, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangePlayerHealthBar));
		ObjectMult.kRpcRpcChangeHealth = -1884904943;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeHealth, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeHealth));
		ObjectMult.kRpcRpcChangeHealthFromServer = 1259546750;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeHealthFromServer, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeHealthFromServer));
		ObjectMult.kRpcRpcChangeHealthMax = -800651885;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeHealthMax, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeHealthMax));
		ObjectMult.kRpcRpcDamageSimpleObject = -1645262651;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDamageSimpleObject, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDamageSimpleObject));
		ObjectMult.kRpcRpcAddTrait = -74341294;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddTrait, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddTrait));
		ObjectMult.kRpcRpcRemoveTrait = 895944549;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcRemoveTrait, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcRemoveTrait));
		ObjectMult.kRpcRpcAddStatusEffect = -1106235041;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddStatusEffect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddStatusEffect));
		ObjectMult.kRpcRpcAddStatusEffectSpecial = -510120358;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddStatusEffectSpecial, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddStatusEffectSpecial));
		ObjectMult.kRpcRpcRemoveStatusEffect = -2069118228;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcRemoveStatusEffect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcRemoveStatusEffect));
		ObjectMult.kRpcRpcAddShakedownPerson = 550213473;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddShakedownPerson, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddShakedownPerson));
		ObjectMult.kRpcRpcRemoveShakedownPerson = 1383759540;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcRemoveShakedownPerson, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcRemoveShakedownPerson));
		ObjectMult.kRpcRpcEnterBox = -934195656;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcEnterBox, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcEnterBox));
		ObjectMult.kRpcRpcExitBox = -169242424;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcExitBox, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcExitBox));
		ObjectMult.kRpcRpcTeleportEffects = 2026166610;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTeleportEffects, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTeleportEffects));
		ObjectMult.kRpcRpcTeleportReturnEffects = -519863806;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTeleportReturnEffects, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTeleportReturnEffects));
		ObjectMult.kRpcRpcTeleportToLocation = 223438080;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcTeleportToLocation, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcTeleportToLocation));
		ObjectMult.kRpcRpcGib = -1644657093;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcGib, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcGib));
		ObjectMult.kRpcRpcDisappear = 1785535966;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDisappear, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDisappear));
		ObjectMult.kRpcRpcDisappearNoDead = -1537121981;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDisappearNoDead, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDisappearNoDead));
		ObjectMult.kRpcRpcDisappearWarZoneSpecial = 1595688163;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDisappearWarZoneSpecial, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDisappearWarZoneSpecial));
		ObjectMult.kRpcRpcSetupDeath = 1776568092;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetupDeath, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetupDeath));
		ObjectMult.kRpcRpcRespawnAsGhost = 806300122;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcRespawnAsGhost, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcRespawnAsGhost));
		ObjectMult.kRpcRpcReturnFromGhost = 1446996912;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcReturnFromGhost, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcReturnFromGhost));
		ObjectMult.kRpcRpcResurrectFromKnockout = -1323750720;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcResurrectFromKnockout, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcResurrectFromKnockout));
		ObjectMult.kRpcRpcResurrect = 149192924;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcResurrect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcResurrect));
		ObjectMult.kRpcRpcFellInHole = -1497502711;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFellInHole, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFellInHole));
		ObjectMult.kRpcRpcFellInHoleReturnNPC = 687231368;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFellInHoleReturnNPC, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFellInHoleReturnNPC));
		ObjectMult.kRpcRpcDestroyWall = -782605217;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDestroyWall, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDestroyWall));
		ObjectMult.kRpcRpcSpillLiquid = -2042716157;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSpillLiquid, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSpillLiquid));
		ObjectMult.kRpcRpcSpillOoze = -216555118;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSpillOoze, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSpillOoze));
		ObjectMult.kRpcRpcAgentSpillOil = 1494503654;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAgentSpillOil, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAgentSpillOil));
		ObjectMult.kRpcRpcDestroyWindow = -456893115;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDestroyWindow, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDestroyWindow));
		ObjectMult.kRpcRpcSay = -1644645786;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSay, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSay));
		ObjectMult.kRpcRpcSayDialogue = -1001051554;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSayDialogue, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSayDialogue));
		ObjectMult.kRpcRpcSendChatAnnouncement = 1593664332;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSendChatAnnouncement, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSendChatAnnouncement));
		ObjectMult.kRpcRpcSendChatMessage = -407405854;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSendChatMessage, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSendChatMessage));
		ObjectMult.kRpcRpcSendChatMessageEmote = 126587830;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSendChatMessageEmote, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSendChatMessageEmote));
		ObjectMult.kRpcRpcLoadedMutators = -558094501;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcLoadedMutators, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcLoadedMutators));
		ObjectMult.kRpcRpcSetRel = 1347929212;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetRel, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetRel));
		ObjectMult.kRpcRpcStopMindControl = 1022933316;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStopMindControl, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStopMindControl));
		ObjectMult.kRpcRpcSetGangMugging = -1285246038;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetGangMugging, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetGangMugging));
		ObjectMult.kRpcRpcSetGangMuggingOff = 868804965;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetGangMuggingOff, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetGangMuggingOff));
		ObjectMult.kRpcRpcSetCopBotAccosting = -304917613;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetCopBotAccosting, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetCopBotAccosting));
		ObjectMult.kRpcRpcSetCopBotAccostingOff = 55301340;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetCopBotAccostingOff, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetCopBotAccostingOff));
		ObjectMult.kRpcRpcPlayObjectAnim = 77911785;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcPlayObjectAnim, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcPlayObjectAnim));
		ObjectMult.kRpcRpcAgentFlash = -474435312;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAgentFlash, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAgentFlash));
		ObjectMult.kRpcRpcScreenEffect = 738822402;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcScreenEffect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcScreenEffect));
		ObjectMult.kRpcRpcChangeLakeColor = -2077124801;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeLakeColor, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeLakeColor));
		ObjectMult.kRpcRpcChangeLakeColor2 = 33640659;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeLakeColor2, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeLakeColor2));
		ObjectMult.kRpcRpcAcceptQuest = 1815520309;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAcceptQuest, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAcceptQuest));
		ObjectMult.kRpcRpcPlayQuestNotification = -1321720876;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcPlayQuestNotification, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcPlayQuestNotification));
		ObjectMult.kRpcRpcUpdateQuest = 613372180;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUpdateQuest, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUpdateQuest));
		ObjectMult.kRpcRpcCreateBigQuestMarker = 1928553885;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcCreateBigQuestMarker, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcCreateBigQuestMarker));
		ObjectMult.kRpcRpcRecreateQuestMarker = 1214519240;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcRecreateQuestMarker, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcRecreateQuestMarker));
		ObjectMult.kRpcRpcUnlock = 1413288681;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUnlock, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUnlock));
		ObjectMult.kRpcRpcUnlockEarly = 313622010;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUnlockEarly, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUnlockEarly));
		ObjectMult.kRpcRpcUnlockAll = -281241096;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUnlockAll, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUnlockAll));
		ObjectMult.kRpcRpcUnlockAllEarly = -152631221;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUnlockAllEarly, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUnlockAllEarly));
		ObjectMult.kRpcRpcUnlockProgressAll = -1194439285;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcUnlockProgressAll, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcUnlockProgressAll));
		ObjectMult.kRpcRpcAddNuggets = 633764001;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddNuggets, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddNuggets));
		ObjectMult.kRpcRpcAddSkillPoints = 956645848;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddSkillPoints, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddSkillPoints));
		ObjectMult.kRpcRpcAddToStatInt = -866659772;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddToStatInt, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddToStatInt));
		ObjectMult.kRpcRpcAddToStatBool = -1096856779;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAddToStatBool, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAddToStatBool));
		ObjectMult.kRpcRpcChangeElectionPoints = 1540210961;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeElectionPoints, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeElectionPoints));
		ObjectMult.kRpcRpcChangeMainElectionScore = -542290453;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcChangeMainElectionScore, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcChangeMainElectionScore));
		ObjectMult.kRpcRpcGiveMissionElectionBonus = 429897328;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcGiveMissionElectionBonus, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcGiveMissionElectionBonus));
		ObjectMult.kRpcRpcLevelFeelingEvent = -103631779;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcLevelFeelingEvent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcLevelFeelingEvent));
		ObjectMult.kRpcRpcSpawnBombFalling = -1532510097;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSpawnBombFalling, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSpawnBombFalling));
		ObjectMult.kRpcRpcEndLevelFeeling = -1508488498;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcEndLevelFeeling, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcEndLevelFeeling));
		ObjectMult.kRpcRpcStopClock = -727678105;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStopClock, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStopClock));
		ObjectMult.kRpcRpcWaitForEveryoneToFinishLevelTimeout = -414209787;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcWaitForEveryoneToFinishLevelTimeout, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcWaitForEveryoneToFinishLevelTimeout));
		ObjectMult.kRpcRpcFinishLevel = -1765323220;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFinishLevel, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFinishLevel));
		ObjectMult.kRpcRpcFinishLevelAll = 1130558421;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFinishLevelAll, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFinishLevelAll));
		ObjectMult.kRpcRpcLoadSavedClient = 1655839335;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcLoadSavedClient, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcLoadSavedClient));
		ObjectMult.kRpcRpcCharacterSelected = -182232033;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcCharacterSelected, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcCharacterSelected));
		ObjectMult.kRpcRpcCharacterSelectedCustom = -318046096;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcCharacterSelectedCustom, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcCharacterSelectedCustom));
		ObjectMult.kRpcRpcCharactersExceed = -1605809117;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcCharactersExceed, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcCharactersExceed));
		ObjectMult.kRpcRpcForceShowCharacterSelect = 1511929922;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcForceShowCharacterSelect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcForceShowCharacterSelect));
		ObjectMult.kRpcRpcForceHideCharacterSelect = -187710627;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcForceHideCharacterSelect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcForceHideCharacterSelect));
		ObjectMult.kRpcRpcFinalCheckBeforSceneChange = -1445262771;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFinalCheckBeforSceneChange, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFinalCheckBeforSceneChange));
		ObjectMult.kRpcRpcCancelFinalCheckBeforeSceneChange = -635627092;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcCancelFinalCheckBeforeSceneChange, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcCancelFinalCheckBeforeSceneChange));
		ObjectMult.kRpcRpcLevelTransition = -1119918604;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcLevelTransition, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcLevelTransition));
		ObjectMult.kRpcRpcPlayerReady = 1744387773;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcPlayerReady, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcPlayerReady));
		ObjectMult.kRpcRpcRealAwake = 1051226306;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcRealAwake, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcRealAwake));
		ObjectMult.kRpcRpcSwitchCameraAtExit = 2108598511;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSwitchCameraAtExit, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSwitchCameraAtExit));
		ObjectMult.kRpcRpcAllDead = 233534112;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcAllDead, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcAllDead));
		ObjectMult.kRpcRpcSuicide = -715449559;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSuicide, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSuicide));
		ObjectMult.kRpcRpcGiveContinues = -260286122;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcGiveContinues, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcGiveContinues));
		ObjectMult.kRpcRpcFadeOut = 54738989;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFadeOut, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFadeOut));
		ObjectMult.kRpcRpcNextLevel = -1132466548;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcNextLevel, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcNextLevel));
		ObjectMult.kRpcRpcContinueGame = 2077582622;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcContinueGame, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcContinueGame));
		ObjectMult.kRpcRpcFloorComplete = 417220128;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcFloorComplete, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcFloorComplete));
		ObjectMult.kRpcRpcRestartGame = 2002979356;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcRestartGame, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcRestartGame));
		ObjectMult.kRpcRpcQuitToMainMenu = 1559181479;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcQuitToMainMenu, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcQuitToMainMenu));
		ObjectMult.kRpcRpcQuitToMainMenuThisAgent = -2131285472;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcQuitToMainMenuThisAgent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcQuitToMainMenuThisAgent));
		ObjectMult.kRpcRpcBodyguardedDialogue = -1626685803;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcBodyguardedDialogue, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcBodyguardedDialogue));
		ObjectMult.kRpcRpcSetMindControlOpponent = -630191861;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetMindControlOpponent, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetMindControlOpponent));
		ObjectMult.kRpcRpcSetMindControlOpponentNull = -1576811214;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetMindControlOpponentNull, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetMindControlOpponentNull));
		ObjectMult.kRpcRpcCantPressGameplayButtons = 707117281;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcCantPressGameplayButtons, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcCantPressGameplayButtons));
		ObjectMult.kRpcRpcClearPlayerData = 757371475;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcClearPlayerData, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcClearPlayerData));
		ObjectMult.kRpcRpcSetBool = -1164334233;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetBool, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetBool));
		ObjectMult.kRpcRpcSetString = -1742297778;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSetString, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSetString));
		ObjectMult.kRpcRpcDisconnectNotify = 151822442;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDisconnectNotify, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDisconnectNotify));
		ObjectMult.kRpcRpcDisconnectNotify2 = 411528456;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDisconnectNotify2, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDisconnectNotify2));
		ObjectMult.kRpcRpcSuccessfulReconnect = -2079916456;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcSuccessfulReconnect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcSuccessfulReconnect));
		ObjectMult.kRpcRpcServerQuit = -1094564521;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcServerQuit, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcServerQuit));
		ObjectMult.kRpcRpcStartEndingCinematic = 2099072185;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStartEndingCinematic, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStartEndingCinematic));
		ObjectMult.kRpcRpcStartEndingCinematic2 = 646728345;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcStartEndingCinematic2, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcStartEndingCinematic2));
		ObjectMult.kRpcRpcDoOnStartHost = -738809541;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDoOnStartHost, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDoOnStartHost));
		ObjectMult.kRpcRpcDoOnStartClient = -1472590178;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kRpcRpcDoOnStartClient, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcRpcDoOnStartClient));
		ObjectMult.kTargetRpcTargetRetrieveAllSlaveOwners = -212937004;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveAllSlaveOwners, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveAllSlaveOwners));
		ObjectMult.kTargetRpcTargetRetrieveTraits = -802987901;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveTraits, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveTraits));
		ObjectMult.kTargetRpcTargetRetrieveUsedChunks = 574305057;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveUsedChunks, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveUsedChunks));
		ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff = -111861580;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveLoadLevelStuff));
		ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff3 = 827258367;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff3, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveLoadLevelStuff3));
		ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff4 = 827258368;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff4, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveLoadLevelStuff4));
		ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff5 = 827258369;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveLoadLevelStuff5, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveLoadLevelStuff5));
		ObjectMult.kTargetRpcTargetGotAllQuests = 2097197864;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetGotAllQuests, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetGotAllQuests));
		ObjectMult.kTargetRpcTargetRetrieveQuests = -885976017;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveQuests, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveQuests));
		ObjectMult.kTargetRpcTargetCheckIfOnHomeBaseCharacterSelect = 1144708595;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetCheckIfOnHomeBaseCharacterSelect, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetCheckIfOnHomeBaseCharacterSelect));
		ObjectMult.kTargetRpcTargetPlayerReady = 1623679360;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetPlayerReady, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetPlayerReady));
		ObjectMult.kTargetRpcTargetReadyForObjects = -478219956;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetReadyForObjects, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetReadyForObjects));
		ObjectMult.kTargetRpcTargetSetNewCharacterEveryLevel = -1691967438;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetSetNewCharacterEveryLevel, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetSetNewCharacterEveryLevel));
		ObjectMult.kTargetRpcTargetRetrieveSyringes = 2083997090;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMult), ObjectMult.kTargetRpcTargetRetrieveSyringes, new NetworkBehaviour.CmdDelegate(ObjectMult.InvokeRpcTargetRetrieveSyringes));
		NetworkCRC.RegisterBehaviour("ObjectMult", 0);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt64(this.intsPack);
			writer.WritePackedUInt64(this.intsPack5);
			writer.WritePackedUInt32(this.boolsPack2);
			writer.Write(this.objectName);
			writer.Write(this.startingChunkRealDescription);
			writer.Write(this.startingPosition);
			writer.WritePackedUInt64(this.intsPack2);
			writer.WritePackedUInt64(this.intsPack3);
			writer.WritePackedUInt64(this.intsPack4);
			writer.WritePackedUInt64(this.intsPack6);
			writer.WritePackedUInt32(this.boolsPack);
			writer.Write(this.equippedWeapon);
			writer.Write(this.employerID);
			writer.Write(this.followingID);
			writer.Write(this.opponentID);
			writer.Write(this.randomSeedLetter);
			writer.WritePackedUInt32((uint)this.randomSeedNum);
			writer.Write(this.serverVersion);
			writer.Write(this.multPos);
			writer.Write(this.gameCode);
			writer.Write(this.bigQuestTarget1);
			writer.Write(this.bigQuestTarget2);
			writer.Write(this.originalName);
			writer.Write(this.playerUniqueID);
			writer.Write(this.agentName);
			writer.Write(this.assignedObjectRealID);
			writer.WritePackedUInt32((uint)this.currentHealth);
			writer.Write(this.bodyType);
			writer.Write(this.realName);
			writer.WritePackedUInt32((uint)this.playerUniqueNum);
			writer.WritePackedUInt32((uint)this.bigQuestObjectCount);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack5);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32(this.boolsPack2);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectName);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingChunkRealDescription);
		}
		if ((base.syncVarDirtyBits & 32U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingPosition);
		}
		if ((base.syncVarDirtyBits & 64U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack2);
		}
		if ((base.syncVarDirtyBits & 128U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack3);
		}
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack4);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack6);
		}
		if ((base.syncVarDirtyBits & 1024U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32(this.boolsPack);
		}
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.equippedWeapon);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.employerID);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.followingID);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.opponentID);
		}
		if ((base.syncVarDirtyBits & 32768U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.randomSeedLetter);
		}
		if ((base.syncVarDirtyBits & 65536U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.randomSeedNum);
		}
		if ((base.syncVarDirtyBits & 131072U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.serverVersion);
		}
		if ((base.syncVarDirtyBits & 262144U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.multPos);
		}
		if ((base.syncVarDirtyBits & 524288U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.gameCode);
		}
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.bigQuestTarget1);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.bigQuestTarget2);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.originalName);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.playerUniqueID);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.agentName);
		}
		if ((base.syncVarDirtyBits & 33554432U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.assignedObjectRealID);
		}
		if ((base.syncVarDirtyBits & 67108864U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.currentHealth);
		}
		if ((base.syncVarDirtyBits & 134217728U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.bodyType);
		}
		if ((base.syncVarDirtyBits & 268435456U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.realName);
		}
		if ((base.syncVarDirtyBits & 536870912U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.playerUniqueNum);
		}
		if ((base.syncVarDirtyBits & 1073741824U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.bigQuestObjectCount);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.intsPack = reader.ReadPackedUInt64();
			this.intsPack5 = reader.ReadPackedUInt64();
			this.boolsPack2 = reader.ReadPackedUInt32();
			this.objectName = reader.ReadString();
			this.startingChunkRealDescription = reader.ReadString();
			this.startingPosition = reader.ReadVector2();
			this.intsPack2 = reader.ReadPackedUInt64();
			this.intsPack3 = reader.ReadPackedUInt64();
			this.intsPack4 = reader.ReadPackedUInt64();
			this.intsPack6 = reader.ReadPackedUInt64();
			this.boolsPack = reader.ReadPackedUInt32();
			this.equippedWeapon = reader.ReadString();
			this.employerID = reader.ReadNetworkId();
			this.followingID = reader.ReadNetworkId();
			this.opponentID = reader.ReadNetworkId();
			this.randomSeedLetter = reader.ReadString();
			this.randomSeedNum = (int)reader.ReadPackedUInt32();
			this.serverVersion = reader.ReadString();
			this.multPos = reader.ReadVector2();
			this.gameCode = reader.ReadString();
			this.bigQuestTarget1 = reader.ReadString();
			this.bigQuestTarget2 = reader.ReadString();
			this.originalName = reader.ReadString();
			this.playerUniqueID = reader.ReadString();
			this.agentName = reader.ReadString();
			this.assignedObjectRealID = reader.ReadNetworkId();
			this.currentHealth = (int)reader.ReadPackedUInt32();
			this.bodyType = reader.ReadString();
			this.realName = reader.ReadString();
			this.playerUniqueNum = (int)reader.ReadPackedUInt32();
			this.bigQuestObjectCount = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.intsPack = reader.ReadPackedUInt64();
		}
		if ((num & 2) != 0)
		{
			this.intsPack5 = reader.ReadPackedUInt64();
		}
		if ((num & 4) != 0)
		{
			this.boolsPack2 = reader.ReadPackedUInt32();
		}
		if ((num & 8) != 0)
		{
			this.objectName = reader.ReadString();
		}
		if ((num & 16) != 0)
		{
			this.startingChunkRealDescription = reader.ReadString();
		}
		if ((num & 32) != 0)
		{
			this.startingPosition = reader.ReadVector2();
		}
		if ((num & 64) != 0)
		{
			this.intsPack2 = reader.ReadPackedUInt64();
		}
		if ((num & 128) != 0)
		{
			this.intsPack3 = reader.ReadPackedUInt64();
		}
		if ((num & 256) != 0)
		{
			this.intsPack4 = reader.ReadPackedUInt64();
		}
		if ((num & 512) != 0)
		{
			this.intsPack6 = reader.ReadPackedUInt64();
		}
		if ((num & 1024) != 0)
		{
			this.boolsPack = reader.ReadPackedUInt32();
		}
		if ((num & 2048) != 0)
		{
			this.equippedWeapon = reader.ReadString();
		}
		if ((num & 4096) != 0)
		{
			this.employerID = reader.ReadNetworkId();
		}
		if ((num & 8192) != 0)
		{
			this.followingID = reader.ReadNetworkId();
		}
		if ((num & 16384) != 0)
		{
			this.opponentID = reader.ReadNetworkId();
		}
		if ((num & 32768) != 0)
		{
			this.randomSeedLetter = reader.ReadString();
		}
		if ((num & 65536) != 0)
		{
			this.randomSeedNum = (int)reader.ReadPackedUInt32();
		}
		if ((num & 131072) != 0)
		{
			this.serverVersion = reader.ReadString();
		}
		if ((num & 262144) != 0)
		{
			this.multPos = reader.ReadVector2();
		}
		if ((num & 524288) != 0)
		{
			this.gameCode = reader.ReadString();
		}
		if ((num & 1048576) != 0)
		{
			this.bigQuestTarget1 = reader.ReadString();
		}
		if ((num & 2097152) != 0)
		{
			this.bigQuestTarget2 = reader.ReadString();
		}
		if ((num & 4194304) != 0)
		{
			this.originalName = reader.ReadString();
		}
		if ((num & 8388608) != 0)
		{
			this.playerUniqueID = reader.ReadString();
		}
		if ((num & 16777216) != 0)
		{
			this.agentName = reader.ReadString();
		}
		if ((num & 33554432) != 0)
		{
			this.assignedObjectRealID = reader.ReadNetworkId();
		}
		if ((num & 67108864) != 0)
		{
			this.currentHealth = (int)reader.ReadPackedUInt32();
		}
		if ((num & 134217728) != 0)
		{
			this.bodyType = reader.ReadString();
		}
		if ((num & 268435456) != 0)
		{
			this.realName = reader.ReadString();
		}
		if ((num & 536870912) != 0)
		{
			this.playerUniqueNum = (int)reader.ReadPackedUInt32();
		}
		if ((num & 1073741824) != 0)
		{
			this.bigQuestObjectCount = (int)reader.ReadPackedUInt32();
		}
	}
}
