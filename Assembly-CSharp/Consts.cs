using System;

public class Consts
{
	public const float tileSize = 0.64f;

	public const float halfTileSize = 0.32f;

	public const float defaultZoom = 0.9f;

	public const float splitScreenZoom = 0.8f;

	public const float splitScreenFourPlayerZoom = 0.6f;

	public const float inactiveDistance = 13.44f;

	public const float inactiveDistanceAgents = 16f;

	public const float inactiveDistanceChunks = 16f;

	public const float inactiveDistanceSendIntervals = 16f;

	public const float inactiveDistanceClients = 16f;

	public const float inactiveDistanceObjects = 18f;

	public const float interestDistance = 10.24f;

	public const float partyBenefitDistance = 10.24f;

	public const float wanderDistance = 5.4f;

	public const float canTeleportDistance = 10.24f;

	public const float objectInfoDistanceCoopFull = 30f;

	public const float bulletDisappearDistance = 13f;

	public const float lineOfSightRange = 13.44f;

	public const float lineOfSightCone = 96f;

	public const float cameraSightRange = 9f;

	public const float cameraSightCone = 50f;

	public const float securityBotSightRange = 5.4f;

	public const float securityBotSightCone = 50f;

	public const float cameraRotationAmount = 45f;

	public const float aimAssistCone = 45f;

	public const float inVisionDistX = 12f;

	public const float inVisionDistY = 7.5f;

	public const float fleeDistance = 21.6f;

	public const float leashGuardDistance = 20f;

	public const float leashFollowDistance = 8f;

	public const float dangerMinorRange = 12f;

	public const float hearingDistanceSoft = 1.28f;

	public const float hearingDistanceSoftish = 1.92f;

	public const float hearingDistanceSoftMed = 4.7f;

	public const float hearingDistanceMed = 7.4f;

	public const float hearingDistanceLoud = 10.8f;

	public const float hearingDistanceLoudest = 24f;

	public const float hearingRange = 100f;

	public const float zombieNoticeDistance = 6.72f;

	public const float hackDistance = 15f;

	public const int gamepadAttackDirectionThreshold = 60;

	public const float hardAttackTime = 0.75f;

	public const float hardAttackThreshold = 0.35f;

	public const float defaultAISpeed = 0.1f;

	public const float slowAISpeed = 0.4f;

	public const int dangerPrisonTime = 15;

	public const int dangerHauntingTime = 10;

	public const int dangerMinorTime = 7;

	public const int dangerReallyMinorTime = 3;

	public const int annoyedCountdown = 10;

	public const int interestValueMax = 50;

	public const int defaultHate = 5;

	public const int extraHate = 15;

	public const int lotsOfHate = 25;

	public const int ridiculousHate = 500;

	public const int strengthMaxDefault = 20;

	public const int speedMaxDefault = 1750;

	public const int healthMaxDefault = 100;

	public const int wallBreakSpeedWeak = 17;

	public const int wallBreakSpeedNormal = 22;

	public const int objectBreakSpeed = 17;

	public const int holeFallSpeed = 8;

	public const int numWallsCanBeBroken = 5;

	public const int damageAmtSmall = 5;

	public const int damageAmtSmallMed = 10;

	public const int damageAmtMed = 15;

	public const int damageAmtLarge = 30;

	public const int damageAmtLarger = 50;

	public const float zWorldSpaceButtons = 0f;

	public const float zTalkText = -8f;

	public const float zStatusText = -7f;

	public const float zQuestMarker = -6f;

	public const float zLightReal = -0.5f;

	public const float zOverlayTiles = -5f;

	public const float zObjects = -2f;

	public const float zShadowTiles = -0.3f;

	public const float zWallTopTiles = -0.2f;

	public const float zWallTiles = -0.2f;

	public const float zFloorTiles = -0.002f;

	public const float zFloorTiles2 = -0.001f;

	public const float zFloorTiles3 = -0.003f;

	public const float zFloorTiles4 = -0.005f;

	public const float zFloorTilesLiquid = -0.007f;

	public const float flashLengthAgent = 0.075f;

	public const float flashLengthObject = 0.05f;

	public const int penaltyDangerMajor = 100000;

	public const int penaltyDangerMedium = 2000;

	public const int penaltyDangerMinor = 50;

	public const int penaltyPrivateProperty = 0;

	public const int offsetNormal = 0;

	public const int offsetNormalTop = 0;

	public const int offsetWood = 36;

	public const int offsetWoodTop = 70;

	public const int offsetBorder = 72;

	public const int offsetBorderTop = 140;

	public const int offsetSteel = 108;

	public const int offsetSteelTop = 210;

	public const int offsetNormalIndustrial = 116;

	public const int offsetNormalTopIndustrial = 259;

	public const int offsetWoodIndustrial = 130;

	public const int offsetWoodTopIndustrial = 539;

	public const int offsetBorderIndustrial = 244;

	public const int offsetBorderTopIndustrial = 1015;

	public const int offsetSteelIndustrial = 138;

	public const int offsetSteelTopIndustrial = 819;

	public const int offsetNormalOutdoor = 148;

	public const int offsetNormalTopOutdoor = 329;

	public const int offsetWoodOutdoor = 172;

	public const int offsetWoodTopOutdoor = 609;

	public const int offsetBorderOutdoor = 220;

	public const int offsetBorderTopOutdoor = 1085;

	public const int offsetSteelOutdoor = 196;

	public const int offsetSteelTopOutdoor = 868;

	public const int offsetNormalDowntown = 156;

	public const int offsetNormalTopDowntown = 399;

	public const int offsetWoodDowntown = 180;

	public const int offsetWoodTopDowntown = 679;

	public const int offsetBorderDowntown = 228;

	public const int offsetBorderTopDowntown = 1155;

	public const int offsetSteelDowntown = 204;

	public const int offsetSteelTopDowntown = 917;

	public const int offsetNormalWealthy = 164;

	public const int offsetNormalTopWealthy = 469;

	public const int offsetWoodWealthy = 188;

	public const int offsetWoodTopWealthy = 749;

	public const int offsetBorderWealthy = 236;

	public const int offsetBorderTopWealthy = 1225;

	public const int offsetSteelWealthy = 212;

	public const int offsetSteelTopWealthy = 966;

	public const int offsetNormalFinalFloor = 292;

	public const int offsetNormalTopFinalFloor = 1603;

	public const int offsetWoodFinalFloor = 276;

	public const int offsetWoodTopFinalFloor = 1484;

	public const int offsetBorderFinalFloor = 300;

	public const int offsetBorderTopFinalFloor = 1673;

	public const int offsetSteelFinalFloor = 284;

	public const int offsetSteelTopFinalFloor = 1554;

	public const int offsetHedge = 260;

	public const int offsetCave = 252;

	public const int offsetGlass = 268;

	public const int offsetHedgeTop = 1365;

	public const int offsetCaveTop = 1295;

	public const int offsetGlassTop = 1435;

	public const int talkTextTime = 3;

	public const int talkTextTimeLong = 5;

	public const float cameraSpeedFast = 0.3f;

	public const float cameraSpeedNormal = 0.1f;

	public const float cameraSpeedSlow = 0.025f;

	public const int agentIDLimit = 150;

	public const int nuggetLimit = 99;

	public const int playerInvSlotsTotal = 25;

	public const int playerInvSlots = 20;

	public const int toolbarSlots = 5;

	public const int playerSlotRows = 5;

	public const int playerSlotCols = 5;
}
