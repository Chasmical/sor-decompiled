using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class SpawnerMain : MonoBehaviour
{
	public GameController gc;

	public GameResources gr;

	public Transform tr;

	public GameObject go;

	public GameObject agentPrefab;

	public GameObject objectAgentPrefab;

	public GameObject agentPlayerPrefab;

	public Bullet bulletPrefab;

	public Bullet bulletNormalPrefab;

	public Bullet bulletShotgunPrefab;

	public Bullet bulletRevolverPrefab;

	public Bullet bulletWaterPrefab;

	public Bullet bulletWater2Prefab;

	public Bullet bulletFireExtinguisherPrefab;

	public Bullet bulletLeafBlowerPrefab;

	public Bullet bulletResearchGunPrefab;

	public Bullet bulletFirePrefab;

	public Bullet bulletTaserPrefab;

	public Bullet bulletWaterPistolPrefab;

	public Bullet bulletFreezeRayPrefab;

	public Bullet bulletLaserPrefab;

	public Bullet bulletShrinkPrefab;

	public Bullet bulletZombieSpitPrefab;

	public Bullet bulletMindControlPrefab;

	public Bullet bulletRocketPrefab;

	public Bullet bulletTranquilizerPrefab;

	public Bullet bulletGhostBlasterPrefab;

	public Bullet bulletPrefab_S;

	public Bullet bulletNormalPrefab_S;

	public Bullet bulletShotgunPrefab_S;

	public Bullet bulletRevolverPrefab_S;

	public Bullet bulletWaterPrefab_S;

	public Bullet bulletWater2Prefab_S;

	public Bullet bulletFireExtinguisherPrefab_S;

	public Bullet bulletLeafBlowerPrefab_S;

	public Bullet bulletResearchGunPrefab_S;

	public Bullet bulletFirePrefab_S;

	public Bullet bulletTaserPrefab_S;

	public Bullet bulletWaterPistolPrefab_S;

	public Bullet bulletFreezeRayPrefab_S;

	public Bullet bulletLaserPrefab_S;

	public Bullet bulletShrinkPrefab_S;

	public Bullet bulletZombieSpitPrefab_S;

	public Bullet bulletMindControlPrefab_S;

	public Bullet bulletRocketPrefab_S;

	public Bullet bulletTranquilizerPrefab_S;

	public Bullet bulletGhostBlasterPrefab_S;

	public Bullet bulletPrefab_M;

	public Bullet bulletNormalPrefab_M;

	public Bullet bulletShotgunPrefab_M;

	public Bullet bulletRevolverPrefab_M;

	public Bullet bulletWaterPrefab_M;

	public Bullet bulletWater2Prefab_M;

	public Bullet bulletFireExtinguisherPrefab_M;

	public Bullet bulletLeafBlowerPrefab_M;

	public Bullet bulletResearchGunPrefab_M;

	public Bullet bulletFirePrefab_M;

	public Bullet bulletTaserPrefab_M;

	public Bullet bulletWaterPistolPrefab_M;

	public Bullet bulletFreezeRayPrefab_M;

	public Bullet bulletLaserPrefab_M;

	public Bullet bulletShrinkPrefab_M;

	public Bullet bulletZombieSpitPrefab_M;

	public Bullet bulletMindControlPrefab_M;

	public Bullet bulletRocketPrefab_M;

	public Bullet bulletTranquilizerPrefab_M;

	public Bullet bulletGhostBlasterPrefab_M;

	public Bullet bulletPrefab_B;

	public Bullet bulletNormalPrefab_B;

	public Bullet bulletShotgunPrefab_B;

	public Bullet bulletRevolverPrefab_B;

	public Bullet bulletWaterPrefab_B;

	public Bullet bulletWater2Prefab_B;

	public Bullet bulletFireExtinguisherPrefab_B;

	public Bullet bulletLeafBlowerPrefab_B;

	public Bullet bulletResearchGunPrefab_B;

	public Bullet bulletFirePrefab_B;

	public Bullet bulletTaserPrefab_B;

	public Bullet bulletWaterPistolPrefab_B;

	public Bullet bulletFreezeRayPrefab_B;

	public Bullet bulletLaserPrefab_B;

	public Bullet bulletShrinkPrefab_B;

	public Bullet bulletZombieSpitPrefab_B;

	public Bullet bulletMindControlPrefab_B;

	public Bullet bulletRocketPrefab_B;

	public Bullet bulletTranquilizerPrefab_B;

	public Bullet bulletGhostBlasterPrefab_B;

	public Explosion explosionPrefab;

	public Fire firePrefab;

	public Gas gasPrefab;

	public BombFalling bombFallingPrefab;

	public Item itemPrefab;

	public Item wreckagePrefab;

	public Item factoryObjectPrefab;

	public GameObject wreckage2Prefab;

	public Noise noisePrefab;

	public Danger dangerPrefab;

	public Danger dangerBoxColliderPrefab;

	public Danger dangerCircleColliderPrefab;

	public GameObject floorDecalPrefab;

	public GameObject lightRealPrefab;

	public GameObject lightReal2Prefab;

	public GameObject lightReal2MedPrefab;

	public GameObject lightRealFirePrefab;

	public GameObject lightRobotPrefab;

	public LightTemp lightTempPrefab;

	public LightTemp lightTemp2Prefab;

	public UIAnim uiAnimPrefab;

	public StatusText statusTextPrefab;

	public TalkText talkTextPrefab;

	public ObjectInfo objectInfoPrefab;

	public GameObject agentHealthBarPrefab;

	public GameObject operatingBarPrefab;

	public GameObject playerIndicatorPrefab;

	public StateIndicator stateIndicatorPrefab;

	public GameObject dizzyStarsPrefab;

	public GameObject dizzyBStarsPrefab;

	public SoundHelper soundHelperPrefab;

	public GameObject specialInvDatabasePrefab;

	public tk2dSprite objectShadowPrefab;

	public GameObject statusEffectDisplayPiecePrefab;

	public GameObject pathingHelperTilePrefab;

	public GameObject particleAirParticlesPrefab;

	public GameObject particleBloodExplosionPrefab;

	public GameObject particleBloodExplosionGhostPrefab;

	public GameObject particleBloodHitPrefab;

	public GameObject particleBloodHitMedPrefab;

	public GameObject particleBloodHitLargePrefab;

	public GameObject particleBloodHitYellowPrefab;

	public GameObject particleBloodHitYellowMedPrefab;

	public GameObject particleBloodHitYellowLargePrefab;

	public GameObject particleBloodTrailPrefab;

	public GameObject particleSlimeExplosionPrefab;

	public GameObject particleOozeExplosionPrefab;

	public GameObject particleWaterExplosionPrefab;

	public GameObject particleBulletHitPrefab;

	public GameObject particleBulletHitTranquilizerPrefab;

	public GameObject particleBulletHitTaserPrefab;

	public GameObject particleBulletHitShrinkRayPrefab;

	public GameObject particleBulletHitFreezeRayPrefab;

	public GameObject particleBulletHitLaserPrefab;

	public GameObject particleBulletHitZombieSpitPrefab;

	public GameObject particleBulletHitMindControlPrefab;

	public GameObject particleBulletTrailPrefab;

	public GameObject particleBulletTrailTranquilizerPrefab;

	public GameObject particleBulletTrailTaserPrefab;

	public GameObject particleBulletTrailShrinkRayPrefab;

	public GameObject particleBulletTrailFreezeRayPrefab;

	public GameObject particleBulletTrailLaserPrefab;

	public GameObject particleBulletTrailZombieSpitPrefab;

	public GameObject particleBulletTrailMindControlPrefab;

	public GameObject particleBulletTrailGhostBlasterPrefab;

	public GameObject particleBulletTrailClearPrefab;

	public GameObject particleElectrocutionPrefab;

	public GameObject particleExplosionPrefab;

	public GameObject particleExplosionBigPrefab;

	public GameObject particleExplosionHugePrefab;

	public GameObject particleExplosionRidiculousPrefab;

	public GameObject particleExplosionEMPPrefab;

	public GameObject particleExplosionDizzyPrefab;

	public GameObject particleExplosionWarpPrefab;

	public GameObject particleExplosionPowerSapPrefab;

	public GameObject particleExplosionStompPrefab;

	public GameObject particleExplosionMindControlPrefab;

	public GameObject particleFirePrefab;

	public GameObject particleFireBarrelPrefab;

	public GameObject particleFireExtinguisherPrefab;

	public GameObject particleFlamethrowerPrefab;

	public GameObject particleWaterSprayPrefab;

	public GameObject particleLeafBlowerPrefab;

	public GameObject particleResearchGunPrefab;

	public GameObject particleGasPrefab;

	public GameObject particleMeleeTrailPrefab;

	public GameObject particleMusicNotesPrefab;

	public GameObject particleObjectDestroyedPrefab;

	public GameObject particleObjectDestroyedSmokePrefab;

	public GameObject particleSecurityCamBeamPrefab;

	public GameObject particleSecurityCamBeam2Prefab;

	public GameObject particleSecurityCamBeam3Prefab;

	public GameObject particleSecurityCamBeam4Prefab;

	public GameObject particleSecurityCamBeam5Prefab;

	public GameObject particleSecurityCamBeam6Prefab;

	public GameObject particleSmokePrefab;

	public GameObject particleSmokePuffsPrefab;

	public GameObject particleHackPrefab;

	public GameObject particleHack2Prefab;

	public GameObject particleSpawnPrefab;

	public GameObject particleWallDestroyedPrefab;

	public GameObject ownerPropertyColliderPrefab;

	public GameObject floorPenaltyPrefab;

	public GameObject holePrefab;

	public GameObject holeNetworkPrefab;

	public GameObject waterPrefab;

	public GameObject conveyorBeltPrefab;

	public GameObject conveyorBeltImagePrefab;

	public GameObject lineObjectPrefab;

	public Transform agentTransform;

	public Transform bulletTransform;

	public Transform explosionTransform;

	public Transform fireTransform;

	public Transform gasTransform;

	public Transform bombsFallingTransform;

	public Transform itemTransform;

	public Transform wreckageTransform;

	public Transform noiseTransform;

	public Transform lightTransform;

	public Transform particleEffectTransform;

	public Transform UIAnimTransform;

	public Material agentsMaterial;

	public Material headPiecesMaterial;

	public Material facialHairsMaterial;

	public Material hairsMaterial;

	public Material bodiesMaterial;

	public Material objectRealsMaterial;

	public Material itemsMaterial;

	public bool setAgentMaterials;

	public bool setObjectRealMaterials;

	public bool setItemMaterials;

	public bool setGunMaterials;

	public bool setMeleeMaterials;

	public List<Material> offMaterials = new List<Material>();

	public List<Material> lightUpMaterials = new List<Material>();

	public Material itemOff;

	public Material itemLightUp;

	public Material objectOff;

	public Material objectLightUp;

	public Material gunArm1Off;

	public Material gunArm2Off;

	public Material gunOff;

	public Material gunArm1LightUp;

	public Material gunArm2LightUp;

	public Material gunLightUp;

	public Material meleeArm1Off;

	public Material meleeArm2Off;

	public Material meleeOff;

	public Material meleeArm1LightUp;

	public Material meleeArm2LightUp;

	public Material meleeLightUp;

	public tk2dSpriteCollectionData objectSprites;

	public tk2dSpriteCollectionData itemSprites;

	public tk2dSpriteCollectionData floorSprites;

	private Color32 defaultColor;

	private Color32 labColor;

	private Color32 homeColor;

	private Color32 homeColorMayorVillage;

	private Color32 whiteColor;

	private Color32 redColor;

	private Color32 pinkColor;

	private Color32 pinkWhiteColor;

	private Color32 purpleColor;

	private Color32 blueColor;

	private Color32 cyanColor;

	private Color32 greenColor;

	private Color32 cyanGreenColor;

	private Color32 poolColor;

	private Color32 poolColorLighter;

	private Color32 zooColor;

	private Color32 lightBlueColor;

	private Color32 lightBlueColorMayorVillage;

	private Color32 homeColorUptown;

	private Color32 fireStationColor;

	private Color32 arenaRingColor;

	private Color32 lakeColor;

	private Color32 privateClubColor;

	private Color32 mallColor;

	private bool sortingLayerNameFloors;

	public bool changingOilFirePathing;

	public List<Fire> oilFiresPathApply = new List<Fire>();

	private List<GameObject> pathingHelpers = new List<GameObject>();

	public Material normalObjectShaderMaterial;

	public Material litObjectShaderMaterial;

	public bool setObjectLightingMaterials;

	public Material normalItemShaderMaterial;

	public Material litItemShaderMaterial;

	public bool setItemLightingMaterials;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.gr = this.gc.gameResources;
		this.tr = base.transform;
		this.go = base.gameObject;
	}

	private void Start()
	{
		this.bulletPrefab.CreatePool(30);
		this.bulletNormalPrefab.CreatePool(30);
		this.bulletShotgunPrefab.CreatePool(30);
		this.bulletRevolverPrefab.CreatePool(5);
		this.bulletWaterPrefab.CreatePool(30);
		this.bulletWater2Prefab.CreatePool(30);
		this.bulletFireExtinguisherPrefab.CreatePool(30);
		this.bulletLeafBlowerPrefab.CreatePool(30);
		this.bulletResearchGunPrefab.CreatePool(30);
		this.bulletFirePrefab.CreatePool(30);
		this.bulletTaserPrefab.CreatePool(5);
		this.bulletWaterPistolPrefab.CreatePool(5);
		this.bulletFreezeRayPrefab.CreatePool(5);
		this.bulletLaserPrefab.CreatePool(10);
		this.bulletShrinkPrefab.CreatePool(5);
		this.bulletZombieSpitPrefab.CreatePool(5);
		this.bulletMindControlPrefab.CreatePool(5);
		this.bulletRocketPrefab.CreatePool(5);
		this.bulletTranquilizerPrefab.CreatePool(5);
		this.bulletGhostBlasterPrefab.CreatePool(5);
		this.bulletPrefab_S.CreatePool(10);
		this.bulletNormalPrefab_S.CreatePool(10);
		this.bulletShotgunPrefab_S.CreatePool(10);
		this.bulletRevolverPrefab_S.CreatePool(5);
		this.bulletWaterPrefab_S.CreatePool(10);
		this.bulletWater2Prefab_S.CreatePool(10);
		this.bulletFireExtinguisherPrefab_S.CreatePool(10);
		this.bulletLeafBlowerPrefab_S.CreatePool(10);
		this.bulletResearchGunPrefab_S.CreatePool(10);
		this.bulletFirePrefab_S.CreatePool(10);
		this.bulletTaserPrefab_S.CreatePool(3);
		this.bulletWaterPistolPrefab_S.CreatePool(3);
		this.bulletFreezeRayPrefab_S.CreatePool(3);
		this.bulletLaserPrefab_S.CreatePool(3);
		this.bulletShrinkPrefab_S.CreatePool(3);
		this.bulletZombieSpitPrefab_S.CreatePool(3);
		this.bulletMindControlPrefab_S.CreatePool(3);
		this.bulletRocketPrefab_S.CreatePool(3);
		this.bulletTranquilizerPrefab_S.CreatePool(3);
		this.bulletPrefab_M.CreatePool(10);
		this.bulletNormalPrefab_M.CreatePool(10);
		this.bulletShotgunPrefab_M.CreatePool(10);
		this.bulletRevolverPrefab_M.CreatePool(5);
		this.bulletWaterPrefab_M.CreatePool(10);
		this.bulletWater2Prefab_M.CreatePool(10);
		this.bulletFireExtinguisherPrefab_M.CreatePool(10);
		this.bulletLeafBlowerPrefab_M.CreatePool(10);
		this.bulletResearchGunPrefab_M.CreatePool(10);
		this.bulletFirePrefab_M.CreatePool(10);
		this.bulletTaserPrefab_M.CreatePool(3);
		this.bulletWaterPistolPrefab_M.CreatePool(3);
		this.bulletFreezeRayPrefab_M.CreatePool(3);
		this.bulletLaserPrefab_M.CreatePool(3);
		this.bulletShrinkPrefab_M.CreatePool(3);
		this.bulletZombieSpitPrefab_M.CreatePool(3);
		this.bulletMindControlPrefab_M.CreatePool(3);
		this.bulletRocketPrefab_M.CreatePool(3);
		this.bulletTranquilizerPrefab_M.CreatePool(3);
		this.bulletPrefab_B.CreatePool(10);
		this.bulletNormalPrefab_B.CreatePool(10);
		this.bulletShotgunPrefab_B.CreatePool(10);
		this.bulletRevolverPrefab_B.CreatePool(5);
		this.bulletWaterPrefab_B.CreatePool(10);
		this.bulletWater2Prefab_B.CreatePool(10);
		this.bulletFireExtinguisherPrefab_B.CreatePool(10);
		this.bulletLeafBlowerPrefab_B.CreatePool(10);
		this.bulletResearchGunPrefab_B.CreatePool(10);
		this.bulletFirePrefab_B.CreatePool(10);
		this.bulletTaserPrefab_B.CreatePool(3);
		this.bulletWaterPistolPrefab_B.CreatePool(3);
		this.bulletFreezeRayPrefab_B.CreatePool(3);
		this.bulletLaserPrefab_B.CreatePool(3);
		this.bulletShrinkPrefab_B.CreatePool(3);
		this.bulletZombieSpitPrefab_B.CreatePool(3);
		this.bulletMindControlPrefab_B.CreatePool(3);
		this.bulletRocketPrefab_B.CreatePool(3);
		this.bulletTranquilizerPrefab_B.CreatePool(3);
		this.explosionPrefab.CreatePool(10);
		this.firePrefab.CreatePool(50);
		this.gasPrefab.CreatePool(20);
		this.itemPrefab.CreatePool(100);
		this.factoryObjectPrefab.CreatePool(30);
		this.wreckagePrefab.CreatePool(100);
		this.wreckage2Prefab.CreatePool(400);
		this.noisePrefab.CreatePool(100);
		this.dangerPrefab.CreatePool(60);
		this.dangerCircleColliderPrefab.CreatePool(20);
		this.dangerBoxColliderPrefab.CreatePool(20);
		this.floorDecalPrefab.CreatePool(50);
		this.lightTempPrefab.CreatePool(80);
		this.lightTemp2Prefab.CreatePool(80);
		this.uiAnimPrefab.CreatePool(10);
		this.statusTextPrefab.CreatePool(40);
		this.talkTextPrefab.CreatePool(15);
		this.objectInfoPrefab.CreatePool(15);
		this.dizzyStarsPrefab.CreatePool(30);
		this.dizzyBStarsPrefab.CreatePool(30);
		this.stateIndicatorPrefab.CreatePool(20);
		this.agentHealthBarPrefab.CreatePool(150);
		this.soundHelperPrefab.CreatePool(50);
		this.statusEffectDisplayPiecePrefab.CreatePool(20);
		this.particleAirParticlesPrefab.CreatePool(10);
		this.particleBloodExplosionPrefab.CreatePool(10);
		this.particleBloodExplosionGhostPrefab.CreatePool(5);
		this.particleBloodHitPrefab.CreatePool(30);
		this.particleBloodHitMedPrefab.CreatePool(30);
		this.particleBloodHitLargePrefab.CreatePool(30);
		this.particleBloodHitYellowPrefab.CreatePool(30);
		this.particleBloodHitYellowMedPrefab.CreatePool(30);
		this.particleBloodHitYellowLargePrefab.CreatePool(30);
		this.particleBloodTrailPrefab.CreatePool(10);
		this.particleSlimeExplosionPrefab.CreatePool(5);
		this.particleOozeExplosionPrefab.CreatePool(1);
		this.particleWaterExplosionPrefab.CreatePool(5);
		this.particleBulletHitPrefab.CreatePool(30);
		this.particleBulletHitTranquilizerPrefab.CreatePool(10);
		this.particleBulletHitTaserPrefab.CreatePool(10);
		this.particleBulletHitShrinkRayPrefab.CreatePool(10);
		this.particleBulletHitFreezeRayPrefab.CreatePool(10);
		this.particleBulletHitLaserPrefab.CreatePool(10);
		this.particleBulletHitZombieSpitPrefab.CreatePool(10);
		this.particleBulletHitMindControlPrefab.CreatePool(10);
		this.particleBulletTrailPrefab.CreatePool(10);
		this.particleBulletTrailTranquilizerPrefab.CreatePool(10);
		this.particleBulletTrailTaserPrefab.CreatePool(10);
		this.particleBulletTrailShrinkRayPrefab.CreatePool(10);
		this.particleBulletTrailFreezeRayPrefab.CreatePool(10);
		this.particleBulletTrailLaserPrefab.CreatePool(10);
		this.particleBulletTrailZombieSpitPrefab.CreatePool(10);
		this.particleBulletTrailMindControlPrefab.CreatePool(10);
		this.particleBulletTrailGhostBlasterPrefab.CreatePool(5);
		this.particleBulletTrailClearPrefab.CreatePool(10);
		this.particleElectrocutionPrefab.CreatePool(10);
		this.particleExplosionPrefab.CreatePool(10);
		this.particleExplosionEMPPrefab.CreatePool(10);
		this.particleExplosionDizzyPrefab.CreatePool(10);
		this.particleExplosionWarpPrefab.CreatePool(10);
		this.particleExplosionPowerSapPrefab.CreatePool(5);
		this.particleExplosionStompPrefab.CreatePool(5);
		this.particleExplosionMindControlPrefab.CreatePool(10);
		this.particleFirePrefab.CreatePool(30);
		this.particleFireExtinguisherPrefab.CreatePool(20);
		this.particleFlamethrowerPrefab.CreatePool(30);
		this.particleWaterSprayPrefab.CreatePool(30);
		this.particleLeafBlowerPrefab.CreatePool(30);
		this.particleResearchGunPrefab.CreatePool(30);
		this.particleGasPrefab.CreatePool(30);
		this.particleMeleeTrailPrefab.CreatePool(20);
		this.particleObjectDestroyedPrefab.CreatePool(20);
		this.particleSecurityCamBeamPrefab.CreatePool(30);
		this.particleSecurityCamBeam2Prefab.CreatePool(48);
		this.particleSecurityCamBeam3Prefab.CreatePool(30);
		this.particleSecurityCamBeam4Prefab.CreatePool(30);
		this.particleSecurityCamBeam5Prefab.CreatePool(30);
		this.particleSecurityCamBeam6Prefab.CreatePool(30);
		this.particleObjectDestroyedSmokePrefab.CreatePool(20);
		this.particleSmokePrefab.CreatePool(10);
		this.particleSmokePuffsPrefab.CreatePool(5);
		this.particleHackPrefab.CreatePool(5);
		this.particleHack2Prefab.CreatePool(5);
		this.particleSpawnPrefab.CreatePool(10);
		this.particleWallDestroyedPrefab.CreatePool(20);
		this.agentTransform = this.gc.agentsNest.transform;
		this.bulletTransform = this.gc.bulletsNest.transform;
		this.explosionTransform = this.gc.explosionsNest.transform;
		this.fireTransform = this.gc.firesNest.transform;
		this.gasTransform = this.gc.gasesNest.transform;
		this.bombsFallingTransform = this.gc.bombsFallingNest.transform;
		this.itemTransform = this.gc.itemsNest.transform;
		this.wreckageTransform = this.gc.wreckageNest.transform;
		this.noiseTransform = this.gc.noisesNest.transform;
		this.lightTransform = this.gc.lightsNest.transform;
		this.particleEffectTransform = this.gc.particleEffectsNest.transform;
		this.UIAnimTransform = GameObject.Find("UIAnimNest").transform;
		this.defaultColor = new Color32(161, 161, 161, 105);
		this.labColor = new Color32(0, 213, byte.MaxValue, 105);
		this.labColor = new Color32(0, 213, byte.MaxValue, 64);
		this.labColor = new Color32(64, 224, byte.MaxValue, 180);
		this.homeColor = new Color32(129, 67, 0, 149);
		this.homeColor = new Color32(227, 163, 23, 149);
		this.homeColor = new Color32(199, 174, 120, 60);
		this.homeColor = new Color32(199, 174, 120, 160);
		this.whiteColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 120);
		this.redColor = new Color32(159, 0, 0, 200);
		this.pinkColor = new Color32(159, 0, 148, 200);
		this.pinkWhiteColor = new Color32(208, 163, byte.MaxValue, 120);
		this.purpleColor = new Color32(111, 0, 159, 200);
		this.blueColor = new Color32(62, 62, byte.MaxValue, 200);
		this.cyanColor = new Color32(0, 113, 159, 200);
		this.greenColor = new Color32(0, 159, 60, 200);
		this.cyanGreenColor = new Color32(0, 180, 143, 200);
		this.poolColor = new Color32(0, 213, byte.MaxValue, 85);
		this.poolColorLighter = new Color32(144, 237, byte.MaxValue, 85);
		this.zooColor = new Color32(0, byte.MaxValue, 181, 85);
		this.lightBlueColor = new Color32(124, 151, 189, 180);
		this.lightBlueColorMayorVillage = new Color32(44, 106, 193, 180);
		this.homeColorUptown = new Color32(205, 173, 219, 85);
		this.homeColorMayorVillage = new Color32(212, 122, 244, 160);
		this.fireStationColor = new Color32(125, 87, 248, 111);
		this.arenaRingColor = new Color32(69, 93, 116, 200);
		this.arenaRingColor = new Color32(167, 76, 134, 200);
		this.lakeColor = new Color32(0, 213, byte.MaxValue, 85);
		this.privateClubColor = new Color32(163, 178, 110, 160);
		this.mallColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 80);
	}

	public Agent SpawnAgent(Vector3 agentPos, string agentType, int playerColor)
	{
		return this.SpawnAgent(agentPos, null, agentType, 0, null, true, string.Empty, null, playerColor, null, false);
	}

	public Agent SpawnAgent(Vector3 agentPos, string agentType, int playerColor, bool superSpecial)
	{
		return this.SpawnAgent(agentPos, null, agentType, 0, null, true, string.Empty, null, playerColor, null, superSpecial);
	}

	public Agent SpawnAgent(Vector3 agentPos, PlayfieldObject agentSource, string agentType)
	{
		return this.SpawnAgent(agentPos, agentSource, agentType, 0, null, false, string.Empty, null, 0, null, false);
	}

	public Agent SpawnAgent(Vector3 agentPos, PlayfieldObject agentSource, string agentType, string spawnType, Agent cameFromAgent)
	{
		return this.SpawnAgent(agentPos, agentSource, agentType, 0, null, false, spawnType, cameFromAgent, 0, null, false);
	}

	public Agent SpawnAgent(Vector3 agentPos, PlayfieldObject agentSource, string agentType, ObjectReal assignedObjectReal)
	{
		return this.SpawnAgent(agentPos, agentSource, agentType, 0, assignedObjectReal, false, string.Empty, null, 0, null, false);
	}

	public Agent SpawnAgent(Vector3 agentPos, PlayfieldObject agentSource, string agentType, Fire assignedFire)
	{
		return this.SpawnAgent(agentPos, agentSource, agentType, 0, null, false, string.Empty, null, 0, assignedFire, false);
	}

	public Agent SpawnAgent(Vector3 agentPos, PlayfieldObject agentSource, string agentType, int fromPreviousLevel)
	{
		return this.SpawnAgent(agentPos, agentSource, agentType, fromPreviousLevel, null, false, string.Empty, null, 0, null, false);
	}

	public Agent SpawnAgent(Vector3 agentPos, PlayfieldObject agentSource, string agentType, int fromPreviousLevel, ObjectReal assignedObjectReal, bool multPlayer, string spawnType, Agent cameFromAgent, int playerColor, Fire assignedFire, bool superSpecial)
	{
		if (!this.gc.serverPlayer && this.gc.levelType != "HomeBase" && !this.gc.loadLevel.spawningAgentPool)
		{
			this.gc.playerAgent.objectMult.CallCmdSpawnAgent(agentPos, cameFromAgent.objectNetID, agentType, spawnType);
			return null;
		}
		Vector3 vector = new Vector3(agentPos.x, agentPos.y, 0f);
		bool flag = false;
		GameObject gameObject = this.agentPrefab;
		if (agentType == "ObjectAgent")
		{
			gameObject = this.objectAgentPrefab;
			flag = true;
		}
		if (playerColor != 0)
		{
			gameObject = this.agentPlayerPrefab;
		}
		GameObject gameObject2;
		if (this.gc.agentPools && playerColor == 0)
		{
			gameObject2 = this.gc.poolsScene.SpawnAgent(agentType, vector);
		}
		else if (this.gc.networkManagerB.agentListSolid[playerColor - 1] != null)
		{
			gameObject2 = this.gc.networkManagerB.agentListSolid[playerColor - 1].gameObject;
			Agent component = gameObject2.GetComponent<Agent>();
			component.transform.position = vector;
			gameObject2.SetActive(true);
			component.RecycleAwake();
			component.RecycleStart();
		}
		else
		{
			gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 270f));
		}
		Agent component2 = gameObject2.GetComponent<Agent>();
		gameObject2.name = string.Concat(new object[] { agentType, " (", component2.UID, ")" });
		component2.agentName = agentType;
		component2.canHaveSuperSpecialAbility = superSpecial;
		if (agentType == "Custom" && cameFromAgent != null)
		{
			if (cameFromAgent.customCharacterData != null)
			{
				component2.customCharacterData = cameFromAgent.customCharacterData;
			}
			else if (cameFromAgent.statusEffects.agentInMechCustomCharacterData != null)
			{
				component2.customCharacterData = cameFromAgent.statusEffects.agentInMechCustomCharacterData;
			}
		}
		component2.objectName = agentType;
		if (playerColor != 0)
		{
			component2.playerColor = playerColor;
		}
		component2.mult_NotPlayer = false;
		component2.startingChunk = 0;
		component2.startingPosition = component2.tr.position;
		component2.startingChunkReal = null;
		component2.hasStartingChunkReal = false;
		component2.npcFromPreviousLevel = fromPreviousLevel;
		component2.SetTraversable("Normal");
		if (spawnType == "WarZoneHero" || spawnType == "WarZoneOpponent")
		{
			component2.warZoneAgent = true;
		}
		component2.curQuest = null;
		component2.questGiverQuest = null;
		component2.questEnderQuest = null;
		component2.killForQuest = null;
		component2.rescueForQuest = null;
		Relationships component3 = component2.GetComponent<Relationships>();
		if (agentType != "ObjectAgent" && component2.startingChunk != 0)
		{
			component3.SetupInterests();
		}
		if (!multPlayer && !flag)
		{
			component2.transform.Find("InteractionHelper").gameObject.SetActive(false);
		}
		component2.StartCoroutine(component2.JustSpawned());
		component3.SetupRelationshipList();
		component3.SetupRelationshipList2();
		if (!flag)
		{
			component2.objectSprite.agentColorDirty = true;
		}
		if (fromPreviousLevel == 0 && !multPlayer && !flag)
		{
			component2.SetupAgentStats(string.Empty);
		}
		if (flag)
		{
			if (!(assignedFire != null))
			{
				if (assignedObjectReal != null)
				{
					component2.assignedObjectReal = assignedObjectReal;
					component2.ownerID = assignedObjectReal.owner;
				}
			}
		}
		if (agentType == "Hologram")
		{
			component2.hologramTime = 30f;
			component2.EnableHitboxes(false);
		}
		if (agentType != "ObjectAgent")
		{
			base.StartCoroutine(this.SetRelsLate(component2, component3));
		}
		if (!multPlayer)
		{
			float num = this.gc.loadLevel.totalAISpeedOffset;
			if (agentSource != null && agentSource.objectName == "Gravestone")
			{
				num = 0f;
			}
			if (spawnType == "PoliceBox" || spawnType == "InstallMalware" || spawnType == "MayorTrigger")
			{
				num = 0f;
			}
			if (!component2.brainUpdate.startedBrain)
			{
				if (this.gc.loadComplete)
				{
					base.StartCoroutine(component2.GetComponent<BrainUpdate>().StartBrain(num));
				}
				else
				{
					base.StartCoroutine(component2.GetComponent<BrainUpdate>().StartBrain(this.gc.loadLevel.totalAISpeedOffset));
				}
			}
		}
		if (spawnType == "DepossessedAgent" && cameFromAgent != null && cameFromAgent.oma.defaultSwimming)
		{
			component2.oma.defaultSwimming = true;
			component2.SetDefaultGoal("Swim");
		}
		component2.SetBrainActive(true);
		this.gc.tileInfo.DirtyWalls(1.5f);
		if (this.gc.multiplayerMode && !multPlayer)
		{
			if (!component2.objectMult.didSetRelPlayer2)
			{
				component2.objectMult.SetRelPlayer(2, 4);
			}
			if (!component2.objectMult.didSetRelPlayer3)
			{
				component2.objectMult.SetRelPlayer(3, 4);
			}
			if (!component2.objectMult.didSetRelPlayer4)
			{
				component2.objectMult.SetRelPlayer(4, 4);
			}
			if (this.gc.serverPlayer && this.gc.levelType != "HomeBase")
			{
				if (this.gc.agentPools)
				{
					if (playerColor != 0)
					{
						NetworkServer.Spawn(gameObject2);
					}
					else if (!component2.objectAgent)
					{
						NetworkServer.Spawn(gameObject2, this.gc.poolsScene.agentAssetId);
					}
				}
				else
				{
					NetworkServer.Spawn(gameObject2);
				}
			}
		}
		if (spawnType != string.Empty && spawnType != null)
		{
			this.ActionsAfterAgentSpawn(component2, agentSource, cameFromAgent, spawnType);
		}
		if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMultAgent.RefreshAll();
		}
		if (component2.recyclingAgent)
		{
			component2.recyclingAgent = false;
			component2.RecycleStart();
		}
		return component2;
	}

	private IEnumerator Testt(GameObject agentInstance)
	{
		Agent myAgent = agentInstance.GetComponent<Agent>();
		yield return null;
		NetworkServer.Spawn(agentInstance, this.gc.poolsScene.agentAssetId);
		Debug.LogError(string.Concat(new object[]
		{
			"2: ",
			agentInstance.GetComponent<NetworkIdentity>().netId,
			" - ",
			agentInstance,
			" - ",
			myAgent.objectNetID
		}));
		yield break;
	}

	public IEnumerator SetRelsLate(Agent agent, Relationships rel)
	{
		agent.settingRelsLate = true;
		yield return null;
		if (this.gc.serverPlayer && agent.playerColor != 0 && !agent.localPlayer)
		{
			while (!agent.readyToEnterLevel)
			{
				yield return null;
			}
		}
		rel.SetupRelationshipList();
		rel.SetupRelationshipList2();
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			Agent agent2 = this.gc.agentList[i];
			if (agent != agent2)
			{
				rel.SetupRelationshipOriginal(agent2);
				agent2.relationships.SetupRelationshipOriginal(agent);
			}
		}
		agent.settingRelsLate = false;
		yield break;
	}

	private IEnumerator SetRelsLate2(string transformationType, Agent myAgent)
	{
		myAgent.settingRelsLate = true;
		if (myAgent.playerColor != 0 && !myAgent.localPlayer)
		{
			yield return null;
			while (!myAgent.readyToEnterLevel)
			{
				yield return null;
			}
		}
		if (transformationType == "Transforming" || transformationType == string.Empty)
		{
			Relationships component = myAgent.GetComponent<Relationships>();
			component.SetupRelationshipList();
			component.SetupRelationshipList2();
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (myAgent != agent)
				{
					component.SetupRelationshipOriginal(agent);
					agent.relationships.SetupRelationshipOriginal(myAgent);
				}
			}
			base.StartCoroutine(myAgent.SpawnDangerMajorMinorLateMoreChecks());
		}
		this.gc.tileInfo.DirtyWalls();
		myAgent.settingRelsLate = false;
		yield break;
	}

	public void TransformAgent(Agent myAgent, string agentType)
	{
		this.TransformAgent(myAgent, agentType, string.Empty);
	}

	public void TransformAgent(Agent myAgent, string agentType, string transformationType)
	{
		try
		{
			if (transformationType != "Possessing" && transformationType != "Transforming")
			{
				for (int i = myAgent.statusEffects.TraitList.Count; i > 0; i--)
				{
					myAgent.statusEffects.RemoveTrait(myAgent.statusEffects.TraitList[i - 1].traitName);
				}
			}
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "TransformAgent Error in RemoveTrait: ", myAgent, " - ", agentType, " - ", transformationType }));
		}
		myAgent.StartCoroutine(myAgent.JustSpawned());
		myAgent.agentName = agentType;
		if (myAgent.isPlayer != 0 && myAgent.localPlayer && transformationType != "Possessing")
		{
			try
			{
				SaveCharacterData saveCharacterData = null;
				if (this.gc.sessionDataBig.customData1 != null && myAgent.isPlayer == 1)
				{
					saveCharacterData = this.gc.sessionDataBig.customData1;
				}
				else if (this.gc.sessionDataBig.customData2 != null && myAgent.isPlayer == 2)
				{
					saveCharacterData = this.gc.sessionDataBig.customData2;
				}
				else if (this.gc.sessionDataBig.customData3 != null && myAgent.isPlayer == 3)
				{
					saveCharacterData = this.gc.sessionDataBig.customData3;
				}
				else if (this.gc.sessionDataBig.customData4 != null && myAgent.isPlayer == 4)
				{
					saveCharacterData = this.gc.sessionDataBig.customData4;
				}
				myAgent.customCharacterData = saveCharacterData;
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "TransformAgent SessionData Error: ", myAgent, " - ", agentType, " - ", transformationType }));
			}
		}
		myAgent.SetupAgentStats(transformationType);
		myAgent.agentHitboxScript.prevDir = string.Empty;
		myAgent.agentHitboxScript.SetupFeatures();
		try
		{
			if (myAgent.isPlayer > 0 && myAgent.localPlayer && myAgent.healthBar.gameObject.activeSelf && this.gc.nonClickableGUI.gameObject.activeSelf)
			{
				myAgent.healthBar.StartCoroutine(myAgent.healthBar.SetupFaceAfterTick());
			}
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "TransformAgent HealthBar Error: ", myAgent, " - ", agentType, " - ", transformationType }));
		}
		try
		{
			if (myAgent.localPlayer && myAgent.agentName != "Custom")
			{
				foreach (RandomElement randomElement in this.gc.rnd.randomListTableStatic["NotHairStyles"].elementList)
				{
					if (randomElement.rName == myAgent.agentHitboxScript.hairType)
					{
						myAgent.agentHitboxScript.hairColor = AgentHitbox.white;
						myAgent.agentHitboxScript.hairColorName = "White";
						myAgent.oma.hairColor = myAgent.oma.convertColorToInt("White");
						break;
					}
				}
			}
		}
		catch
		{
			Debug.LogError(string.Concat(new object[] { "TransformAgent HairColor Error: ", myAgent, " - ", agentType, " - ", transformationType }));
		}
		if (this.gc.serverPlayer)
		{
			base.StartCoroutine(this.SetRelsLate2(transformationType, myAgent));
		}
	}

	private void ActionsAfterAgentSpawn(Agent myAgent, PlayfieldObject agentSource, Agent cameFromAgent, string spawnType)
	{
		switch (spawnType)
		{
		case "ButlerBot":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			break;
		case "CloneMachine":
			myAgent.clonedAgent = true;
			myAgent.agentInteractions.HireUnofficially(myAgent, cameFromAgent);
			myAgent.SayDialogue("CloneMachineAgent");
			if (this.gc.multiplayerMode)
			{
				base.StartCoroutine(this.SayDialogueAfterSpawn(myAgent, "CloneMachineAgent"));
			}
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			myAgent.canGoBetweenLevels = true;
			myAgent.SetDefaultGoal("WanderFar");
			myAgent.inventory.DontPlayPickupSounds(true);
			myAgent.inventory.AddRandWeapon();
			myAgent.inventory.DontPlayPickupSounds(false);
			break;
		case "DepossessedAgent":
			if (this.gc.multiplayerMode)
			{
				base.StartCoroutine(this.StateIndicatorAfterSpawn(myAgent, "DizzyStarsHigh"));
			}
			break;
		case "FriendPhone":
		{
			myAgent.clonedAgent = true;
			myAgent.agentInteractions.HireUnofficially(myAgent, cameFromAgent);
			myAgent.SayDialogue("CloneMachineAgent");
			if (this.gc.multiplayerMode)
			{
				base.StartCoroutine(this.SayDialogueAfterSpawn(myAgent, "CloneMachineAgent"));
			}
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			myAgent.canGoBetweenLevels = true;
			for (int i = 0; i < this.gc.agentList.Count; i++)
			{
				Agent agent = this.gc.agentList[i];
				if (agent.opponent == cameFromAgent)
				{
					myAgent.relationships.SetRelHate(agent, 5);
				}
			}
			myAgent.inventory.DontPlayPickupSounds(true);
			myAgent.inventory.AddRandWeapon();
			myAgent.inventory.DontPlayPickupSounds(false);
			break;
		}
		case "Gravestone":
		{
			Relationships component = myAgent.GetComponent<Relationships>();
			if (cameFromAgent != null && !cameFromAgent.statusEffects.hasTrait("NoOwnCheckOnBreak"))
			{
				myAgent.relationships.SetRelHate(cameFromAgent, 5);
			}
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			myAgent.SetDefaultGoal("Wander");
			ObjectReal objectReal = (ObjectReal)agentSource;
			myAgent.ownerID = objectReal.owner;
			myAgent.startingChunk = objectReal.startingChunk;
			myAgent.startingChunkReal = objectReal.startingChunkReal;
			myAgent.hasStartingChunkReal = true;
			myAgent.startingSector = objectReal.startingSector;
			if (cameFromAgent != null)
			{
				myAgent.movement.RotateToObject(cameFromAgent);
			}
			myAgent.modLeashes = 1;
			foreach (Agent agent2 in this.gc.agentList)
			{
				if (agent2.startingChunk == myAgent.startingChunk)
				{
					agent2.relationships.SetRelInitial(myAgent, "Aligned");
					myAgent.relationships.SetRelInitial(agent2, "Aligned");
				}
			}
			break;
		}
		case "BooUrn":
		{
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			myAgent.oma.effectsOnSpawn = true;
			myAgent.SetDefaultGoal("WanderInOwnedProperty");
			TileData tileData = this.gc.tileInfo.GetTileData(myAgent.tr.position);
			myAgent.ownerID = tileData.owner;
			foreach (Chunk chunk in this.gc.loadLevel.levelChunks)
			{
				if (chunk.chunkID == tileData.chunkID)
				{
					myAgent.startingChunkReal = chunk;
					myAgent.startingChunk = chunk.chunkID;
					myAgent.hasStartingChunkReal = true;
				}
			}
			if (cameFromAgent != null)
			{
				myAgent.movement.RotateToObject(cameFromAgent);
			}
			myAgent.modLeashes = 1;
			break;
		}
		case "Hologram":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			break;
		case "MonkeyBarrel":
			myAgent.barrelMonkey = true;
			myAgent.statusEffects.AddTrait("Diminutive");
			myAgent.statusEffects.AddStatusEffect("Enraged");
			myAgent.brainUpdate.activeNextUpdate = true;
			break;
		case "Necronomicon":
		{
			myAgent.agentInteractions.HireUnofficially(myAgent, cameFromAgent);
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			myAgent.oma.effectsOnSpawn = true;
			myAgent.canGoBetweenLevels = true;
			for (int j = 0; j < this.gc.agentList.Count; j++)
			{
				Agent agent3 = this.gc.agentList[j];
				if (agent3.opponent == cameFromAgent)
				{
					myAgent.relationships.SetRelHate(agent3, 5);
				}
			}
			break;
		}
		case "PoliceBox":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			break;
		case "InstallMalware":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			break;
		case "MayorTrigger":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			break;
		case "WarZoneHero":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			break;
		case "SatelliteDish":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			myAgent.canGoBetweenLevels = true;
			myAgent.SetDefaultGoal("WanderFar");
			break;
		case "SecretShapeshifter":
		{
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.oma.effectsOnSpawn = true;
			myAgent.canGoBetweenLevels = true;
			myAgent.mustFlee = true;
			myAgent.SetDefaultGoal("WanderFar");
			myAgent.alwaysRun = true;
			myAgent.oma.mustBeGuilty = true;
			myAgent.noEnforcerAlert = true;
			myAgent.StartCoroutine(myAgent.JustSpawnedNoHitbox());
			InvItem invItem = new InvItem();
			invItem.invItemName = "Money";
			invItem.invItemCount = global::UnityEngine.Random.Range(80, 101);
			invItem.ItemSetup(false);
			myAgent.inventory.DontPlayPickupSounds(true);
			myAgent.inventory.AddItem(invItem);
			myAgent.inventory.DontPlayPickupSounds(false);
			for (int k = 0; k < this.gc.playerAgentList.Count; k++)
			{
				myAgent.relationships.SetRelHate(this.gc.playerAgentList[k], 5);
			}
			break;
		}
		case "GuardSequence":
			myAgent.SpawnParticleEffect("Spawn", myAgent.tr.position);
			this.gc.audioHandler.Play(myAgent, "Spawn");
			myAgent.guardSequence = true;
			myAgent.inventory.DontPlayPickupSounds(true);
			myAgent.inventory.AddRandWeapon();
			myAgent.inventory.DontPlayPickupSounds(false);
			break;
		}
	}

	private IEnumerator SayDialogueAfterSpawn(Agent myAgent, string myDialogue)
	{
		yield return null;
		myAgent.SayDialogue(myDialogue);
		yield return new WaitForSeconds(1f);
		myAgent.SayDialogue(myDialogue);
		yield break;
	}

	private IEnumerator StateIndicatorAfterSpawn(Agent myAgent, string myStateIndicator)
	{
		yield return null;
		yield return new WaitForSeconds(1f);
		if (myAgent.dizzy)
		{
			this.SpawnStateIndicator(myAgent, "DizzyStarsHigh");
		}
		yield break;
	}

	public void SpawnEnforcer(Agent criminal, Agent causerAgent, ObjectReal spawnedFromObject, string spawnType, Vector3 alternatePos)
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = new Vector3(spawnedFromObject.tr.position.x, spawnedFromObject.tr.position.y - 0.64f, spawnedFromObject.tr.position.z);
		Vector3 vector3 = new Vector3(spawnedFromObject.tr.position.x, spawnedFromObject.tr.position.y + 0.64f, spawnedFromObject.tr.position.z);
		Vector3 vector4 = new Vector3(spawnedFromObject.tr.position.x + 0.64f, spawnedFromObject.tr.position.y, spawnedFromObject.tr.position.z);
		Vector3 vector5 = new Vector3(spawnedFromObject.tr.position.x - 0.64f, spawnedFromObject.tr.position.y, spawnedFromObject.tr.position.z);
		TileData tileData = this.gc.tileInfo.GetTileData(vector2);
		TileData tileData2 = this.gc.tileInfo.GetTileData(vector3);
		TileData tileData3 = this.gc.tileInfo.GetTileData(vector4);
		TileData tileData4 = this.gc.tileInfo.GetTileData(vector5);
		if (tileData.wallMaterial == wallMaterialType.None)
		{
			vector = vector2;
		}
		else if (tileData2.wallMaterial == wallMaterialType.None)
		{
			vector = vector3;
		}
		else if (tileData3.wallMaterial == wallMaterialType.None)
		{
			vector = vector4;
		}
		else if (tileData4.wallMaterial == wallMaterialType.None)
		{
			vector = vector5;
		}
		string text = string.Empty;
		List<Agent> list = new List<Agent>();
		int num = 1;
		if (spawnType == "PoliceBox")
		{
			text = "Cop2";
		}
		else if (spawnType == "InstallMalware")
		{
			text = "CopBot";
			num = 4;
		}
		else if (spawnType == "MayorTrigger")
		{
			text = "CopBot";
			num = 6;
		}
		for (int i = 0; i < num; i++)
		{
			list.Add(this.gc.spawnerMain.SpawnAgent(vector, spawnedFromObject, text, spawnType, causerAgent));
			string text2 = list[i].oma.convertIntToSecurityType(list[i].oma.securityType);
			if (spawnType == "InstallMalware")
			{
				list[i].oma.securityType = list[i].oma.convertSecurityTypeToInt("Laptop");
			}
			else if (spawnType == "MayorTrigger")
			{
				list[i].oma.securityType = list[i].oma.convertSecurityTypeToInt("MayorTrigger");
			}
		}
		bool flag = false;
		if (spawnedFromObject.objectName == "PoliceBox")
		{
			PoliceBox policeBox = (PoliceBox)spawnedFromObject;
			flag = policeBox.hackedParameters;
		}
		if (flag)
		{
			for (int j = 0; j < list.Count; j++)
			{
				list[j].statusEffects.ChangeHealth(-200f);
			}
		}
		else if (criminal != null)
		{
			for (int k = 0; k < list.Count; k++)
			{
				list[k].investigationTarget = criminal;
				if (k == 0)
				{
					list[k].investigatePosition = criminal.tr.position;
					list[k].SetDefaultGoal("Investigate");
					list[k].investigation = 1;
				}
				else if (k == 1 && alternatePos != Vector3.zero)
				{
					list[k].investigatePosition = alternatePos;
					list[k].SetDefaultGoal("Investigate");
					list[k].investigation = 1;
				}
				else
				{
					list[k].investigatePosition = criminal.tr.position;
					list[k].SetDefaultGoal("WanderFar");
				}
				if (spawnType == "PoliceBox")
				{
					list[k].relationships.SetRelHate(criminal, 5);
					criminal.relationships.SetRelHate(list[k], 5);
				}
				if (spawnType == "InstallMalware" || spawnType == "MayorTrigger")
				{
					list[k].alwaysActiveWanderFar = true;
					list[k].agentActive = true;
				}
				list[k].inventory.DontPlayPickupSounds(true);
				list[k].inventory.AddRandWeapon();
				list[k].inventory.DontPlayPickupSounds(false);
			}
		}
		else if (causerAgent != null && spawnType != "MayorTrigger" && causerAgent.isPlayer != 0)
		{
			for (int l = 0; l < list.Count; l++)
			{
				list[l].relationships.StartCoroutine(list[l].relationships.joinPartyDelay(causerAgent, "HireAsProtection"));
				list[l].relationships.LeavePartyAfterSeconds(10f);
				list[l].protectingAgent = causerAgent;
				causerAgent.hasProtector = true;
				list[l].SetDefaultGoal("Investigate");
				list[l].investigation = 5;
				list[l].inventory.DontPlayPickupSounds(true);
				list[l].inventory.AddRandWeapon();
				list[l].inventory.DontPlayPickupSounds(false);
			}
		}
		if (this.gc.levelFeeling == "Lockdown")
		{
			for (int m = 0; m < list.Count; m++)
			{
				list[m].oma.modProtectsProperty = 1;
			}
		}
	}

	private IEnumerator SetSecurityType(Agent myAgent, string spawnType)
	{
		yield return null;
		string mySecurityType = myAgent.oma.convertIntToSecurityType(myAgent.oma.securityType);
		if (spawnType == "InstallMalware")
		{
			myAgent.oma.securityType = myAgent.oma.convertSecurityTypeToInt("Laptop");
		}
		else if (spawnType == "MayorTrigger")
		{
			myAgent.oma.securityType = myAgent.oma.convertSecurityTypeToInt("MayorTrigger");
		}
		yield break;
	}

	public void SpawnButlerBot()
	{
		Vector3 vector = new Vector3(this.gc.elevatorDown.tr.position.x, this.gc.elevatorDown.tr.position.y - 0.64f, this.gc.elevatorDown.tr.position.z);
		Agent agent = this.SpawnAgent(vector, null, "ButlerBot", "ButlerBot", null);
		this.gc.butlerBotList.Add(agent);
		agent.inventory.DontPlayPickupSounds(true);
		agent.inventory.AddRandWeapon();
		agent.inventory.DontPlayPickupSounds(false);
		agent.brainUpdate.activeNextUpdate = true;
	}

	public float AdjustZObject(Vector2 myPos, bool onFloor, bool onShadowLayer, bool beneathPlayer)
	{
		float num = 0f;
		try
		{
			if (beneathPlayer)
			{
				num = -2f + (myPos.y + 1.28f) * 100f / 100000f;
			}
			else if (!onFloor)
			{
				num = -2f + myPos.y * 100f / 100000f;
			}
			else if (!onShadowLayer)
			{
				this.sortingLayerNameFloors = true;
				num = -0.3f;
			}
			else
			{
				num = -2f + myPos.y * 100f / 100000f;
			}
		}
		catch
		{
		}
		return num;
	}

	public ObjectReal spawnObjectReal(Vector3 objectPos, PlayfieldObject objectSource, string objectType)
	{
		return this.spawnObjectReal(objectPos, objectSource, objectType, string.Empty);
	}

	public ObjectReal spawnObjectReal(Vector3 objectPos, PlayfieldObject objectSource, string objectType, string myDir)
	{
		Vector3 vector = new Vector3(objectPos.x, objectPos.y, 0f);
		Vector2 zero = Vector2.zero;
		GameObject gameObject = this.gr.objectPrefabDic[objectType];
		string text = objectType;
		if (this.gc.streamingWorld)
		{
			StreamingTileArray streamingTileArray = null;
			if (this.gc.loadComplete)
			{
				int num = (int)((objectPos.x + 0.32f) / 0.64f);
				int num2 = (int)((objectPos.y + 0.32f) / 0.64f);
				this.gc.tileInfo.GetTileArray(num, num2);
				streamingTileArray = this.gc.tileInfo.curStreamingTileArray;
				tk2dTileMap tilemapWalls = streamingTileArray.streamingTileMaps.tilemapWalls;
				TileData[,] tileArray = streamingTileArray.tileArray;
				this.gc.tileInfo.curStreamingTileArray = null;
			}
			TileData tileData = this.gc.tileInfo.GetTileData32(objectPos);
			zero = new Vector2((float)tileData.posX, (float)tileData.posY);
			Vector2 vector2 = Vector2.zero;
			bool flag = false;
			for (int i = 0; i < this.gc.streamingWorldController.chunksLoaded.Count; i++)
			{
				Chunk chunk = this.gc.streamingWorldController.chunksLoaded[i];
				if (chunk.chunkID == tileData.chunkID)
				{
					flag = true;
					vector2 = chunk.worldChunkPos;
					break;
				}
			}
			if (!this.gc.buildMode.buildingObject && streamingTileArray != null)
			{
				WorldDataObject chunkWorldDataObject = this.gc.saveLoadStreaming.GetChunkWorldDataObject((int)streamingTileArray.worldChunkPos.x, (int)streamingTileArray.worldChunkPos.y);
				if (chunkWorldDataObject != null && flag)
				{
					int objectElementInWorldDataObject = this.gc.saveLoadStreaming.GetObjectElementInWorldDataObject(chunkWorldDataObject, tileData.posX, tileData.posY);
					if (objectElementInWorldDataObject != -99 && chunkWorldDataObject.destroyedList[objectElementInWorldDataObject])
					{
						return null;
					}
				}
			}
			objectPos = new Vector2(objectPos.x - 0.64f, objectPos.y - 0.64f);
			ObjectVar objectVar = this.gc.objectVars.objectVarDic[objectType];
			Vector2 vector3 = this.gc.objectVars.SetInitialPos(objectPos, Vector2.zero, objectType, string.Empty, 0, 0, 0);
			vector = new Vector2(objectPos.x + vector3.x, objectPos.y + vector3.y);
			text = this.gc.poolsScene.GetObjectPrefabName(objectType, objectPos, string.Empty, 0);
			gameObject = this.gr.objectPrefabDic[text];
			float num3 = this.AdjustZObject(vector, objectVar.onFloor, objectVar.onShadowLayer, objectVar.beneathPlayer);
			vector = new Vector3(vector.x, vector.y, num3);
		}
		GameObject gameObject2;
		if (this.gc.objectPools)
		{
			gameObject2 = this.gc.poolsScene.SpawnObjectReal(objectType, gameObject, vector);
		}
		else
		{
			gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
		}
		ObjectReal component = gameObject2.GetComponent<ObjectReal>();
		gameObject2.name = string.Concat(new object[] { objectType, " (", component.UID, ")" });
		component.objectName = objectType;
		component.startingChunk = 0;
		component.startingPosition = component.tr.position;
		component.startingChunkReal = null;
		component.hasStartingChunkReal = false;
		component.originalSpawnerPos = zero;
		component.originalPosReal = objectPos;
		component.prefabName = text;
		if (!component.movingObject)
		{
			component.gameObject.isStatic = true;
		}
		if (component.blocksView)
		{
			component.gameObject.layer = 8;
		}
		if (myDir == string.Empty || myDir == null)
		{
			component.direction = "S";
		}
		else
		{
			component.direction = myDir;
		}
		TileData tileData2 = this.gc.tileInfo.GetTileData(objectPos);
		component.startingChunk = tileData2.chunkID;
		Vector3 vector4 = new Vector3(component.transform.position.x, component.transform.position.y, -2f + component.transform.position.y * 100f / 100000f);
		component.transform.position = vector4;
		if (this.sortingLayerNameFloors)
		{
			component.spr.GetComponent<Renderer>().sortingLayerName = "Floors";
			this.sortingLayerNameFloors = false;
		}
		if (component.OnFloor)
		{
			if (!component.onShadowLayer)
			{
				component.spr.GetComponent<Renderer>().sortingLayerName = "Floors";
			}
			vector4 = new Vector3(component.transform.position.x, component.transform.position.y, -0.3f);
		}
		if (component.transform.childCount != 0)
		{
			component.transform.GetChild(0).transform.localPosition = new Vector3(0f, 0f, -1E-06f);
		}
		if (!this.gc.loadLevel.settingUpInitialStreamingObjects)
		{
			this.gc.tileInfo.DirtyWalls(1.5f);
		}
		if (component.objectCollider != null)
		{
			component.startingBoxColliderSize = component.objectCollider.size;
			component.startingBoxColliderOffset = component.objectCollider.offset;
		}
		if (component.objectHitbox != null)
		{
			component.startingSpriteBoxColliderSize = component.objectHitbox.size;
			component.startingSpriteBoxColliderOffset = component.objectHitbox.offset;
		}
		component.startingObjectSprite = component.objectName;
		if (this.gc.multiplayerMode && this.gc.serverPlayer && !component.simpleObject && !this.gc.loadLevel.settingUpInitialStreamingObjects)
		{
			if (this.gc.objectPools)
			{
				NetworkServer.Spawn(gameObject2, gameObject2.GetComponent<NetworkIdentity>().assetId);
			}
			else
			{
				NetworkServer.Spawn(gameObject2);
			}
			if (this.gc.loadCompleteReally)
			{
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					if (!this.gc.playerAgentList[j].localPlayer)
					{
						this.gc.playerAgentList[j].objectMultAgent.RefreshAll();
					}
				}
			}
		}
		return component;
	}

	public Bullet SpawnBullet(Vector3 bulletPos, bulletStatus bulletType, PlayfieldObject myPlayfieldObject)
	{
		return this.SpawnBullet(bulletPos, bulletType, myPlayfieldObject, -1);
	}

	public Bullet SpawnBullet(Vector3 bulletPos, bulletStatus bulletType, PlayfieldObject myPlayfieldObject, int bulletNetID)
	{
		Bullet bullet = null;
		Agent agent = null;
		Item item = null;
		ObjectReal objectReal = null;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		float num = 1f;
		if (myPlayfieldObject != null)
		{
			if (myPlayfieldObject.playfieldObjectType == "Agent")
			{
				flag = true;
				agent = myPlayfieldObject.playfieldObjectAgent;
				float x = agent.sprTr.localScale.x;
				if (agent.agentSpriteTransform.localScale.x > 0.65f && agent.agentSpriteTransform.localScale.x < 0.67f)
				{
					flag3 = true;
				}
				if (x > 1f)
				{
					num = 3f;
				}
				else if (x < 1f && !flag3)
				{
					num = 0.333333f;
				}
				else if (agent.statusEffects.hasTrait("BigBullets"))
				{
					num = 2f;
				}
				else
				{
					num = 1f;
				}
			}
			if (myPlayfieldObject.playfieldObjectType == "Item")
			{
				flag2 = true;
				item = myPlayfieldObject.playfieldObjectItem;
			}
			else
			{
				objectReal = myPlayfieldObject.playfieldObjectReal;
			}
		}
		switch (bulletType)
		{
		case bulletStatus.Normal:
			if (num == 3f)
			{
				bullet = this.bulletNormalPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletNormalPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletNormalPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletNormalPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Shotgun:
			if (num == 3f)
			{
				bullet = this.bulletShotgunPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletShotgunPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletShotgunPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletShotgunPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Fire:
			if (num == 3f)
			{
				bullet = this.bulletFirePrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletFirePrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletFirePrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletFirePrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = true;
			goto IL_0A9E;
		case bulletStatus.GhostBlaster:
			bullet = this.bulletGhostBlasterPrefab.Spawn(bulletPos);
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Rocket:
			if (num == 3f)
			{
				bullet = this.bulletRocketPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletRocketPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletRocketPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletRocketPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Tranquilizer:
			if (num == 3f)
			{
				bullet = this.bulletTranquilizerPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletTranquilizerPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletTranquilizerPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletTranquilizerPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Taser:
			if (num == 3f)
			{
				bullet = this.bulletTaserPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletTaserPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletTaserPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletTaserPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Dart:
			if (num == 3f)
			{
				bullet = this.bulletTranquilizerPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletTranquilizerPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletTranquilizerPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletTranquilizerPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Shrink:
			if (num == 3f)
			{
				bullet = this.bulletShrinkPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletShrinkPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletShrinkPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletShrinkPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.FreezeRay:
			if (num == 3f)
			{
				bullet = this.bulletFreezeRayPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletFreezeRayPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletFreezeRayPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletFreezeRayPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Water:
			if (num == 3f)
			{
				bullet = this.bulletWaterPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletWaterPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletWaterPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletWaterPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = true;
			goto IL_0A9E;
		case bulletStatus.Water2:
			if (num == 3f)
			{
				bullet = this.bulletWater2Prefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletWater2Prefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletWater2Prefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletWater2Prefab.Spawn(bulletPos);
			}
			bullet.streamBullet = true;
			goto IL_0A9E;
		case bulletStatus.WaterPistol:
			if (num == 3f)
			{
				bullet = this.bulletWaterPistolPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletWaterPistolPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletWaterPistolPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletWaterPistolPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.LeafBlower:
			if (num == 3f)
			{
				bullet = this.bulletLeafBlowerPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletLeafBlowerPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletLeafBlowerPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletLeafBlowerPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = true;
			goto IL_0A9E;
		case bulletStatus.ZombieSpit:
			if (num == 3f)
			{
				bullet = this.bulletZombieSpitPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletZombieSpitPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletZombieSpitPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletZombieSpitPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.FireExtinguisher:
			if (num == 3f)
			{
				bullet = this.bulletFireExtinguisherPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletFireExtinguisherPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletFireExtinguisherPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletFireExtinguisherPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = true;
			goto IL_0A9E;
		case bulletStatus.ResearchGun:
			if (num == 3f)
			{
				bullet = this.bulletResearchGunPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletResearchGunPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletResearchGunPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletResearchGunPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = true;
			goto IL_0A9E;
		case bulletStatus.Revolver:
			if (num == 3f)
			{
				bullet = this.bulletRevolverPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletRevolverPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletRevolverPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletRevolverPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.MindControl:
			if (num == 3f)
			{
				bullet = this.bulletMindControlPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletMindControlPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletMindControlPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletMindControlPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		case bulletStatus.Laser:
			if (num == 3f)
			{
				bullet = this.bulletLaserPrefab_B.Spawn(bulletPos);
			}
			else if (num == 2f)
			{
				bullet = this.bulletLaserPrefab_M.Spawn(bulletPos);
			}
			else if (num == 0.333333f)
			{
				bullet = this.bulletLaserPrefab_S.Spawn(bulletPos);
			}
			else
			{
				bullet = this.bulletLaserPrefab.Spawn(bulletPos);
			}
			bullet.streamBullet = false;
			goto IL_0A9E;
		}
		if (num == 3f)
		{
			bullet = this.bulletPrefab_B.Spawn(bulletPos);
		}
		else if (num == 2f)
		{
			bullet = this.bulletPrefab_M.Spawn(bulletPos);
		}
		else if (num == 0.333333f)
		{
			bullet = this.bulletPrefab_S.Spawn(bulletPos);
		}
		else
		{
			bullet = this.bulletPrefab.Spawn(bulletPos);
		}
		bullet.streamBullet = false;
		IL_0A9E:
		bullet.DoEnable();
		bullet.bulletType = bulletType;
		bullet.spr = bullet.bulletSprite;
		bullet.bulletNetID = bulletNetID;
		if (flag)
		{
			bullet.agent = agent;
			bullet.cameFromCollider = agent.agentColliderNormal;
			if (bullet.bulletType == bulletStatus.Water2 || bullet.bulletType == bulletStatus.ZombieSpit || bullet.bulletType == bulletStatus.Laser)
			{
				bullet.cameFromWeapon = agent.inventory.equippedSpecialAbility.invItemName;
			}
			else
			{
				bullet.cameFromWeapon = agent.inventory.equippedWeapon.invItemName;
			}
		}
		else if (flag2)
		{
			bullet.item = item;
			bullet.explosionOwner = item.owner;
			bullet.cameFromCollider = item.itemHitboxCollider;
			bullet.cameFromWeapon = myPlayfieldObject.objectName;
		}
		else
		{
			bullet.objectReal = objectReal;
			bullet.cameFromCollider = objectReal.objectHitbox;
			bullet.cameFromWeapon = myPlayfieldObject.objectName;
			if (objectReal.hasObjectAgent)
			{
				bullet.agent = objectReal.objectAgent;
			}
		}
		bullet.SetupBullet();
		if (bulletType == bulletStatus.Fire)
		{
			GameObject gameObject = null;
			try
			{
				gameObject = bullet.tr.Find("P_Flamethrower").gameObject;
				gameObject.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			}
			catch
			{
				try
				{
					gameObject = bullet.particles;
					gameObject.transform.SetParent(bullet.tr);
					gameObject.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject.transform.localEulerAngles = Vector3.zero;
				}
				catch
				{
					gameObject = this.SpawnParticleEffect("Flamethrower", bulletPos, bullet.tr.eulerAngles.z);
					gameObject.transform.SetParent(bullet.tr);
					gameObject.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject.transform.localEulerAngles = Vector3.zero;
				}
			}
			if (flag)
			{
				bullet.myParticleScale = num;
				gameObject.transform.localScale = new Vector3(num, num, num);
			}
			bullet.particles = gameObject;
			bullet.FloorChecks();
			ParticleEffect component = bullet.particles.GetComponent<ParticleEffect>();
			component.hasAttachedToObject = true;
			component.attachedToObject = bullet;
			component.attachedToObjectTr = bullet.tr;
			component.ps.Play();
			bullet.particleEffectGetsDeattached = true;
			try
			{
				bullet.lightTemp.fancyLightRenderer.enabled = true;
			}
			catch
			{
			}
		}
		else if (bulletType == bulletStatus.Water)
		{
			GameObject gameObject2 = null;
			try
			{
				gameObject2 = bullet.tr.Find("P_WaterSpray").gameObject;
				gameObject2.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			}
			catch
			{
				try
				{
					gameObject2 = bullet.particles;
					gameObject2.transform.SetParent(bullet.tr);
					gameObject2.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject2.transform.localEulerAngles = Vector3.zero;
				}
				catch
				{
					gameObject2 = this.SpawnParticleEffect("WaterSpray", bulletPos, bullet.tr.eulerAngles.z);
					gameObject2.transform.SetParent(bullet.tr);
					gameObject2.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject2.transform.localEulerAngles = Vector3.zero;
				}
			}
			if (agent != null)
			{
				bullet.myParticleScale = num;
				gameObject2.transform.localScale = new Vector3(num, num, num);
			}
			bullet.particles = gameObject2;
			bullet.FloorChecks();
			ParticleEffect component2 = bullet.particles.GetComponent<ParticleEffect>();
			component2.hasAttachedToObject = true;
			component2.attachedToObject = bullet;
			component2.attachedToObjectTr = bullet.tr;
			component2.ps.Play();
			bullet.particleEffectGetsDeattached = true;
		}
		else if (bulletType == bulletStatus.Water2)
		{
			GameObject gameObject3 = null;
			try
			{
				gameObject3 = bullet.tr.Find("P_WaterSpray").gameObject;
				gameObject3.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			}
			catch
			{
				try
				{
					gameObject3 = bullet.particles;
					gameObject3.transform.SetParent(bullet.tr);
					gameObject3.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject3.transform.localEulerAngles = Vector3.zero;
				}
				catch
				{
					gameObject3 = this.SpawnParticleEffect("WaterSpray", bulletPos, bullet.tr.eulerAngles.z);
					gameObject3.transform.SetParent(bullet.tr);
					gameObject3.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject3.transform.localEulerAngles = Vector3.zero;
				}
			}
			if (agent != null)
			{
				bullet.myParticleScale = num;
				gameObject3.transform.localScale = new Vector3(num, num, num);
			}
			bullet.particles = gameObject3;
			bullet.FloorChecks();
			ParticleEffect component3 = bullet.particles.GetComponent<ParticleEffect>();
			component3.hasAttachedToObject = true;
			component3.attachedToObject = bullet;
			component3.attachedToObjectTr = bullet.tr;
			component3.ps.Play();
			bullet.particleEffectGetsDeattached = true;
		}
		else if (bulletType == bulletStatus.FireExtinguisher)
		{
			GameObject gameObject4 = null;
			try
			{
				gameObject4 = bullet.tr.Find("P_FireExtinguisher").gameObject;
				gameObject4.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			}
			catch
			{
				try
				{
					gameObject4 = bullet.particles;
					gameObject4.transform.SetParent(bullet.tr);
					gameObject4.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject4.transform.localEulerAngles = Vector3.zero;
				}
				catch
				{
					gameObject4 = this.SpawnParticleEffect("FireExtinguisher", bulletPos, bullet.tr.eulerAngles.z);
					gameObject4.transform.SetParent(bullet.tr);
					gameObject4.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject4.transform.localEulerAngles = Vector3.zero;
				}
			}
			if (agent != null)
			{
				bullet.myParticleScale = num;
				gameObject4.transform.localScale = new Vector3(num, num, num);
			}
			bullet.particles = gameObject4;
			bullet.FloorChecks();
			ParticleEffect component4 = bullet.particles.GetComponent<ParticleEffect>();
			component4.hasAttachedToObject = true;
			component4.attachedToObject = bullet;
			component4.attachedToObjectTr = bullet.tr;
			component4.ps.Play();
			bullet.particleEffectGetsDeattached = true;
		}
		else if (bulletType == bulletStatus.Fireball)
		{
			GameObject gameObject5 = this.SpawnParticleEffect("Flamethrower", bulletPos, bullet.tr.eulerAngles.z);
			gameObject5.transform.SetParent(bullet.tr);
			gameObject5.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			if (agent != null)
			{
				bullet.myParticleScale = num;
				gameObject5.transform.localScale = new Vector3(num, num, num);
			}
			bullet.particles = gameObject5;
			bullet.FloorChecks();
		}
		else if (bulletType == bulletStatus.LeafBlower)
		{
			GameObject gameObject6 = null;
			try
			{
				gameObject6 = bullet.tr.Find("P_LeafBlower").gameObject;
				gameObject6.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			}
			catch
			{
				try
				{
					gameObject6 = bullet.particles;
					gameObject6.transform.SetParent(bullet.tr);
					gameObject6.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject6.transform.localEulerAngles = Vector3.zero;
				}
				catch
				{
					gameObject6 = this.SpawnParticleEffect("LeafBlower", bulletPos, bullet.tr.eulerAngles.z);
					gameObject6.transform.SetParent(bullet.tr);
					gameObject6.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject6.transform.localEulerAngles = Vector3.zero;
				}
			}
			if (agent != null)
			{
				bullet.myParticleScale = num * 3f;
				gameObject6.transform.localScale = new Vector3(num * 3f, num * 3f, num * 3f);
			}
			bullet.particles = gameObject6;
			ParticleEffect component5 = bullet.particles.GetComponent<ParticleEffect>();
			component5.hasAttachedToObject = true;
			component5.attachedToObject = bullet;
			component5.attachedToObjectTr = bullet.tr;
			component5.ps.Play();
			bullet.particleEffectGetsDeattached = true;
		}
		else if (bulletType == bulletStatus.ResearchGun)
		{
			GameObject gameObject7 = null;
			try
			{
				gameObject7 = bullet.tr.Find("P_ResearchGun").gameObject;
				gameObject7.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			}
			catch
			{
				try
				{
					gameObject7 = bullet.particles;
					gameObject7.transform.SetParent(bullet.tr);
					gameObject7.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject7.transform.localEulerAngles = Vector3.zero;
				}
				catch
				{
					gameObject7 = this.SpawnParticleEffect("ResearchGun", bulletPos, bullet.tr.eulerAngles.z);
					gameObject7.transform.SetParent(bullet.tr);
					gameObject7.transform.localPosition = new Vector3(0f, 0.16f, 0f);
					gameObject7.transform.localEulerAngles = Vector3.zero;
				}
			}
			if (agent != null)
			{
				bullet.myParticleScale = num;
				gameObject7.transform.localScale = new Vector3(num, num, num);
			}
			bullet.particles = gameObject7;
			bullet.FloorChecks();
			ParticleEffect component6 = bullet.particles.GetComponent<ParticleEffect>();
			component6.hasAttachedToObject = true;
			component6.attachedToObject = bullet;
			component6.attachedToObjectTr = bullet.tr;
			component6.ps.Play();
			bullet.particleEffectGetsDeattached = true;
		}
		else if (bulletType == bulletStatus.GhostBlaster)
		{
			GameObject gameObject8 = null;
			try
			{
				gameObject8 = bullet.tr.Find("P_BulletTrail").gameObject;
				gameObject8.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			}
			catch
			{
				gameObject8 = this.SpawnParticleEffect("BulletTrailGhostBlaster", bulletPos, bullet.tr.eulerAngles.z);
				gameObject8.transform.SetParent(bullet.tr);
			}
			gameObject8.transform.localPosition = new Vector3(0f, 0.16f, 0f);
			gameObject8.transform.localRotation = Quaternion.Euler(270f, 90f, 0f);
			gameObject8.transform.localScale = Vector3.one;
			bullet.tr.localScale = Vector3.one;
			bullet.myParticleScale = 1f;
			gameObject8.GetComponent<ParticleSystem>().emissionRate = 0f;
			gameObject8.GetComponent<ParticleSystem>().shape.length = 0f;
			bullet.particles = gameObject8;
		}
		else
		{
			GameObject gameObject9 = null;
			try
			{
				gameObject9 = bullet.tr.Find("P_BulletTrail").gameObject;
				gameObject9.transform.localPosition = new Vector3(0f, -0.32f, 0f);
				gameObject9.transform.localScale = new Vector3(num, num, num);
			}
			catch
			{
				try
				{
					if (bullet.particles == null)
					{
						string text = "BulletTrail";
						if (bulletType == bulletStatus.Tranquilizer)
						{
							text = "BulletTrailTranquilizer";
						}
						else if (bulletType == bulletStatus.Taser)
						{
							text = "BulletTrailTaser";
						}
						else if (bulletType == bulletStatus.Dart)
						{
							text = "BulletTrailTranquilizer";
						}
						else if (bulletType == bulletStatus.WaterPistol)
						{
							text = "BulletTrailTranquilizer";
						}
						else if (bulletType == bulletStatus.Shrink)
						{
							text = "BulletTrailShrinkRay";
						}
						else if (bulletType == bulletStatus.FreezeRay)
						{
							text = "BulletTrailFreezeRay";
						}
						else if (bulletType == bulletStatus.Laser)
						{
							text = "BulletTrailLaser";
						}
						else if (bulletType == bulletStatus.Fire)
						{
							text = "BulletTrailClear";
						}
						if (bulletType == bulletStatus.Water)
						{
							text = "BulletTrailClear";
						}
						else if (bulletType == bulletStatus.Fireball)
						{
							text = "BulletTrailClear";
						}
						else if (bulletType == bulletStatus.ZombieSpit)
						{
							text = "BulletTrailZombieSpit";
						}
						else if (bulletType == bulletStatus.MindControl)
						{
							text = "BulletTrailMindControl";
						}
						gameObject9 = bullet.tr.Find("P_" + text).gameObject;
					}
					else
					{
						gameObject9 = bullet.particles;
					}
					gameObject9.transform.SetParent(bullet.tr);
					gameObject9.transform.localPosition = new Vector3(0f, -0.32f, 0f);
					gameObject9.transform.localEulerAngles = Vector3.zero;
					gameObject9.transform.localScale = new Vector3(num, num, num);
				}
				catch
				{
					string text2 = "BulletTrail";
					if (bulletType == bulletStatus.Tranquilizer)
					{
						text2 = "BulletTrailTranquilizer";
					}
					else if (bulletType == bulletStatus.Taser)
					{
						text2 = "BulletTrailTaser";
					}
					else if (bulletType == bulletStatus.Dart)
					{
						text2 = "BulletTrailTranquilizer";
					}
					else if (bulletType == bulletStatus.WaterPistol)
					{
						text2 = "BulletTrailTranquilizer";
					}
					else if (bulletType == bulletStatus.Shrink)
					{
						text2 = "BulletTrailShrinkRay";
					}
					else if (bulletType == bulletStatus.FreezeRay)
					{
						text2 = "BulletTrailFreezeRay";
					}
					else if (bulletType == bulletStatus.Laser)
					{
						text2 = "BulletTrailLaser";
					}
					else if (bulletType == bulletStatus.Fire)
					{
						text2 = "BulletTrailClear";
					}
					if (bulletType == bulletStatus.Water)
					{
						text2 = "BulletTrailClear";
					}
					else if (bulletType == bulletStatus.Fireball)
					{
						text2 = "BulletTrailClear";
					}
					else if (bulletType == bulletStatus.ZombieSpit)
					{
						text2 = "BulletTrailZombieSpit";
					}
					else if (bulletType == bulletStatus.MindControl)
					{
						text2 = "BulletTrailMindControl";
					}
					gameObject9 = this.SpawnParticleEffect(text2, bulletPos, bullet.tr.eulerAngles.z);
					gameObject9.transform.SetParent(bullet.tr);
					gameObject9.transform.localPosition = new Vector3(0f, -0.32f, 0f);
					gameObject9.transform.localEulerAngles = Vector3.zero;
					gameObject9.transform.localScale = new Vector3(num, num, num);
				}
			}
			if (bulletType != bulletStatus.Normal && bulletType != bulletStatus.Shotgun && bulletType != bulletStatus.Revolver && bulletType != bulletStatus.Laser)
			{
				gameObject9.transform.SetParent(bullet.tr);
				gameObject9.transform.localPosition = new Vector3(0f, -0.32f, 0f);
				bullet.particles = gameObject9;
				ParticleEffect component7 = bullet.particles.GetComponent<ParticleEffect>();
				component7.hasAttachedToObject = true;
				component7.attachedToObject = bullet;
				component7.attachedToObjectTr = bullet.tr;
				component7.ps.Play();
				try
				{
					bullet.lightTemp.fancyLightRenderer.enabled = true;
					bullet.lightTemp.fancyLight.bulletChanges = true;
				}
				catch
				{
				}
			}
			else if (bulletType == bulletStatus.Laser)
			{
				try
				{
					bullet.lightTemp.fancyLightRenderer.enabled = true;
					bullet.lightTemp.fancyLight.bulletChanges = true;
				}
				catch
				{
				}
			}
			else
			{
				bullet.particles = gameObject9;
				ParticleEffect component8 = bullet.particles.GetComponent<ParticleEffect>();
				component8.hasAttachedToObject = true;
				component8.attachedToObject = bullet;
				component8.attachedToObjectTr = bullet.tr;
				component8.ps.Play();
				bullet.particleEffectGetsDeattached = true;
				try
				{
					bullet.lightTemp.fancyLightRenderer.enabled = true;
					bullet.lightTemp.fancyLight.bulletChanges = true;
				}
				catch
				{
					Debug.LogError("Bullet has no LightTemp: " + bullet);
				}
			}
			bullet.particles = gameObject9;
		}
		MeshRenderer component9 = bullet.spr.GetComponent<MeshRenderer>();
		if (this.gc.challenges.Contains("RogueVision"))
		{
			if (bullet.agent != null)
			{
				if (!bullet.agent.rogueVisionInvisible)
				{
					component9.enabled = true;
					if (bullet.lightTemp != null)
					{
						bullet.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = true;
					}
					if (bullet.lightReal != null)
					{
						bullet.lightReal.gameObject.SetActive(true);
					}
					if (bullet.particles != null)
					{
						bullet.particles.gameObject.SetActive(true);
					}
				}
				else
				{
					component9.enabled = false;
					if (bullet.lightTemp != null)
					{
						bullet.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = false;
					}
					if (bullet.lightReal != null)
					{
						bullet.lightReal.gameObject.SetActive(false);
					}
					if (bullet.particles != null)
					{
						bullet.particles.gameObject.SetActive(false);
					}
				}
			}
		}
		else if (!component9.enabled)
		{
			component9.enabled = true;
			if (bullet.lightTemp != null)
			{
				bullet.lightTemp.tr.Find("LightFancy").GetComponent<MeshRenderer>().enabled = true;
			}
			if (bullet.lightReal != null)
			{
				bullet.lightReal.gameObject.SetActive(true);
			}
			if (bullet.particles != null)
			{
				bullet.particles.gameObject.SetActive(true);
			}
		}
		return bullet;
	}

	public Explosion SpawnExplosion(PlayfieldObject sourceObject, Vector3 explosionPos, string explosionType)
	{
		return this.SpawnExplosion(sourceObject, explosionPos, explosionType, false, -1, false, false, null);
	}

	public Explosion SpawnExplosion(PlayfieldObject sourceObject, Vector3 explosionPos, string explosionType, bool immediateHit)
	{
		return this.SpawnExplosion(sourceObject, explosionPos, explosionType, immediateHit, -1, false, false, null);
	}

	public Explosion SpawnExplosion(PlayfieldObject sourceObject, Vector3 explosionPos, string explosionType, bool immediateHit, bool hitMultPlayer)
	{
		return this.SpawnExplosion(sourceObject, explosionPos, explosionType, immediateHit, -1, hitMultPlayer, false, null);
	}

	public Explosion SpawnExplosion(PlayfieldObject sourceObject, Vector3 explosionPos, string explosionType, bool immediateHit, int explosionNetID, bool hitMultPlayer)
	{
		return this.SpawnExplosion(sourceObject, explosionPos, explosionType, immediateHit, explosionNetID, hitMultPlayer, false, null);
	}

	public Explosion SpawnExplosion(PlayfieldObject sourceObject, Vector3 explosionPos, string explosionType, bool immediateHit, int explosionNetID, bool hitMultPlayer, bool mustSpawnOnClients)
	{
		return this.SpawnExplosion(sourceObject, explosionPos, explosionType, immediateHit, explosionNetID, hitMultPlayer, mustSpawnOnClients, null);
	}

	public Explosion SpawnExplosion(PlayfieldObject sourceObject, Vector3 explosionPos, string explosionType, bool immediateHit, int explosionNetID, bool hitMultPlayer, bool mustSpawnOnClients, Agent explosionOwner)
	{
		Vector3 vector = new Vector3(explosionPos.x, explosionPos.y, -0.8f);
		Explosion explosion = this.explosionPrefab.Spawn(vector);
		if (explosionType == "Hack")
		{
			explosionType = "Normal";
			explosion.noAngerOnHit = true;
		}
		explosion.DoEnable();
		explosion.explosionType = explosionType;
		explosion.immediateHit = immediateHit;
		explosion.tr.parent = this.explosionTransform;
		if (explosionOwner != null)
		{
			explosion.agent = explosionOwner;
			mustSpawnOnClients = true;
		}
		else
		{
			explosion.agent = this.FindSourceAgent(sourceObject);
		}
		explosion.sourceObject = sourceObject;
		explosion.explosionNetID = explosionNetID;
		explosion.mustSpawnOnClients = mustSpawnOnClients;
		if (hitMultPlayer)
		{
			explosion.mustHitOnServer = true;
		}
		Debug.Log("SpawnExplosion " + explosionNetID);
		this.gc.alienFX.ExplosionHit(null);
		this.gc.ScreenShake(0.5f, 40f, explosion.tr.position, null);
		explosion.SetupExplosion();
		return explosion;
	}

	public Fire SpawnFire(PlayfieldObject sourceObject, GameObject burningObject)
	{
		return this.SpawnFire(sourceObject, burningObject, Vector3.zero, false, false, -1, false, false);
	}

	public Fire SpawnFire(PlayfieldObject sourceObject, Vector3 firePos)
	{
		return this.SpawnFire(sourceObject, null, firePos, true, false, -1, false, false);
	}

	public Fire SpawnFire(PlayfieldObject sourceObject, Vector3 firePos, bool oilFire)
	{
		return this.SpawnFire(sourceObject, null, firePos, true, false, -1, oilFire, false);
	}

	public Fire SpawnFire(PlayfieldObject sourceObject, Vector3 firePos, bool oilFire, bool neverGoOut)
	{
		return this.SpawnFire(sourceObject, null, firePos, true, false, -1, oilFire, neverGoOut);
	}

	public Fire SpawnFire(PlayfieldObject sourceObject, GameObject burningObject, Vector3 firePos, bool noObject)
	{
		return this.SpawnFire(sourceObject, burningObject, firePos, noObject, false, -1, false, false);
	}

	public Fire SpawnFire(PlayfieldObject sourceObject, GameObject burningObject, Vector3 firePos, bool noObject, bool spawnOnClients)
	{
		return this.SpawnFire(sourceObject, burningObject, firePos, noObject, spawnOnClients, -1, false, false);
	}

	public Fire SpawnFire(PlayfieldObject sourceObject, GameObject burningObject, Vector3 firePos, bool noObject, bool spawnOnClients, int fireNetID, bool oilFire, bool neverGoOut)
	{
		if (!this.gc.serverPlayer && !spawnOnClients)
		{
			Agent agent = this.FindSourceAgent(sourceObject);
			if (agent != null && agent.localPlayer)
			{
				this.gc.playerAgent.objectMult.SpawnFire(null, agent, firePos, burningObject, noObject, oilFire, neverGoOut);
			}
			return null;
		}
		if (this.gc.levelTransitioning || !this.gc.loadLevel.startedSetupMore)
		{
			return null;
		}
		bool flag = false;
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < this.gc.firesList.Count; i++)
		{
			Fire fire = this.gc.firesList[i];
			if (burningObject != null)
			{
				if (fire.tr.position == burningObject.transform.position)
				{
					flag = true;
				}
			}
			else if (fire.tr.position == firePos)
			{
				flag = true;
			}
		}
		foreach (Fire fire2 in this.gc.firesList)
		{
			if (fire2.burningObject == burningObject && burningObject != null)
			{
				flag = true;
			}
		}
		if (burningObject != null)
		{
			if (burningObject.CompareTag("Wall"))
			{
				TileData tileData = this.gc.tileInfo.GetTileData(burningObject.transform.position);
				if (tileData.wallMaterial != wallMaterialType.Wood)
				{
					flag = true;
				}
				num = tileData.owner;
				num2 = tileData.chunkID;
			}
			else if (burningObject.CompareTag("ObjectReal"))
			{
				ObjectReal component = burningObject.GetComponent<ObjectReal>();
				if (component.fireProof)
				{
					flag = true;
				}
				if (component.canStartFireInObject)
				{
					flag = true;
					component.StartFireInObject();
				}
			}
		}
		if (!flag)
		{
			Vector3 zero = Vector3.zero;
			Fire fire3 = null;
			if (burningObject == null)
			{
				zero = new Vector3(firePos.x, firePos.y, -0.8f);
			}
			else
			{
				zero = new Vector3(burningObject.transform.position.x, burningObject.transform.position.y, -0.8f);
			}
			fire3 = this.firePrefab.Spawn(zero);
			fire3.DoEnable();
			fire3.agent = this.FindSourceAgent(sourceObject);
			if (fire3.agent != null)
			{
				fire3.hasAgent = true;
			}
			fire3.fireNetID = fireNetID;
			fire3.wallOwner = num;
			fire3.wallStartingChunk = num2;
			fire3.burningObject = burningObject;
			if (fire3.burningObject != null)
			{
				fire3.hasBurningObject = true;
				fire3.DetermineBurningObjectType();
				if (burningObject.CompareTag("Agent") || burningObject.CompareTag("Item"))
				{
					fire3.tr.SetParent(burningObject.transform);
				}
			}
			fire3.sourceObject = sourceObject;
			if (burningObject != null && (burningObject.CompareTag("ObjectReal") || burningObject.CompareTag("Item") || burningObject.CompareTag("Agent")))
			{
				if (burningObject.CompareTag("Item"))
				{
					fire3.itemFire = true;
					fire3.go.layer = 21;
				}
				PlayfieldObject component2 = burningObject.transform.GetComponent<PlayfieldObject>();
				component2.fire = fire3;
				if (component2.objectMultObject != null)
				{
					component2.ora.onFire = true;
					if (component2.playfieldObjectReal.objectAgent != null)
					{
						component2.playfieldObjectReal.objectAgent.onFireServer = true;
					}
				}
				component2.burnt = true;
				if (burningObject.CompareTag("Agent"))
				{
					burningObject.GetComponent<Agent>().objectSprite.agentColorDirty = true;
				}
				fire3.burningObjectID = burningObject.transform.GetComponent<PlayfieldObject>().objectNetID;
			}
			bool flag2 = false;
			bool flag3 = false;
			if (burningObject != null)
			{
				if (burningObject.CompareTag("ObjectReal"))
				{
					flag2 = true;
					ObjectReal component3 = burningObject.GetComponent<ObjectReal>();
					fire3.objectReal = component3;
					component3.fireAgent = fire3.agent;
					if (fire3.objectReal.objectAgent == null)
					{
						fire3.objectReal.SpawnObjectAgent();
					}
					else
					{
						for (int j = 0; j < this.gc.agentList.Count; j++)
						{
							this.gc.agentList[j].relationships.SetRel(fire3.objectReal.objectAgent, "Neutral");
							this.gc.agentList[j].relationships.SetRelHate(fire3.objectReal.objectAgent, 0);
						}
					}
					for (int k = 0; k < this.gc.agentList.Count; k++)
					{
						if (this.gc.agentList[k].firefighter)
						{
							InvItem invItem = this.gc.agentList[k].inventory.FindItem("FireExtinguisher");
							bool flag4 = true;
							if (invItem != null && invItem.invItemCount != 0)
							{
								flag4 = false;
								this.gc.agentList[k].brainUpdate.activeNextUpdate = true;
								this.gc.agentList[k].relationships.SetRel(fire3.objectReal.objectAgent, "Hateful");
								this.gc.agentList[k].relationships.SetRelHate(fire3.objectReal.objectAgent, 5);
							}
							if (flag4)
							{
								InvItem equippedSpecialAbility = this.gc.agentList[k].inventory.equippedSpecialAbility;
								if (equippedSpecialAbility != null && equippedSpecialAbility.invItemCount != 0)
								{
									this.gc.agentList[k].brainUpdate.activeNextUpdate = true;
									this.gc.agentList[k].relationships.SetRel(fire3.objectReal.objectAgent, "Hateful");
									this.gc.agentList[k].relationships.SetRelHate(fire3.objectReal.objectAgent, 5);
								}
							}
						}
					}
				}
				else if (burningObject.CompareTag("Agent"))
				{
					fire3.tr.position = new Vector3(fire3.tr.position.x, fire3.tr.position.y - 0.1f, fire3.tr.position.z);
					burningObject.GetComponent<Agent>().objectSprite.burnt = true;
					base.StartCoroutine(this.SetAgentColorDirtyLate(burningObject.GetComponent<Agent>()));
				}
				else if (burningObject.CompareTag("Item"))
				{
					flag3 = true;
				}
				else if (burningObject.CompareTag("Wall"))
				{
					fire3.burningObjectWallGo = burningObject;
				}
			}
			if (!flag2 && !flag3 && !neverGoOut)
			{
				bool flag5 = true;
				if (oilFire)
				{
					flag5 = false;
				}
				fire3.SpawnObjectAgent(flag5);
				for (int l = 0; l < this.gc.agentList.Count; l++)
				{
					if (this.gc.agentList[l].agentName == "Firefighter")
					{
						bool flag6 = true;
						InvItem invItem2 = this.gc.agentList[l].inventory.FindItem("FireExtinguisher");
						if (invItem2 != null && invItem2.invItemCount != 0)
						{
							flag6 = false;
							this.gc.agentList[l].brainUpdate.activeNextUpdate = true;
							this.gc.agentList[l].relationships.SetRel(fire3.objectAgent, "Hateful");
							this.gc.agentList[l].relationships.SetRelHate(fire3.objectAgent, 5);
						}
						if (flag6)
						{
							InvItem equippedSpecialAbility2 = this.gc.agentList[l].inventory.equippedSpecialAbility;
							if (equippedSpecialAbility2 != null && equippedSpecialAbility2.invItemCount != 0)
							{
								this.gc.agentList[l].brainUpdate.activeNextUpdate = true;
								this.gc.agentList[l].relationships.SetRel(fire3.objectAgent, "Hateful");
								this.gc.agentList[l].relationships.SetRelHate(fire3.objectAgent, 5);
							}
						}
					}
				}
			}
			if (sourceObject != null)
			{
				fire3.fireParticlesPosition = sourceObject.tr.position;
			}
			else
			{
				fire3.fireParticlesPosition = firePos;
			}
			fire3.SetParticlesAndLight();
			fire3.noObject = noObject;
			if (sourceObject != null)
			{
				fire3.ownCheckWallHelper = sourceObject.tr;
			}
			TileData tileData2;
			if (burningObject != null)
			{
				tileData2 = this.gc.tileInfo.GetTileData(burningObject.transform.position);
			}
			else
			{
				tileData2 = this.gc.tileInfo.GetTileData(fire3.tr.position);
			}
			fire3.startingChunk = tileData2.chunkID;
			if (fire3.startingChunkReal == null)
			{
				foreach (Chunk chunk in this.gc.loadLevel.levelChunks)
				{
					if (chunk.chunkID == tileData2.chunkID)
					{
						fire3.startingChunkReal = chunk;
						fire3.startingChunk = chunk.chunkID;
						fire3.hasStartingChunkReal = true;
					}
				}
			}
			if (fire3.startingChunkReal == null)
			{
				fire3.startingChunkReal = this.gc.loadLevel.staticChunk;
			}
			fire3.hasStartingChunkReal = true;
			if (oilFire)
			{
				fire3.oilFireTime = 2;
			}
			if (neverGoOut)
			{
				fire3.neverGoOut = true;
			}
			bool flag7 = false;
			bool flag8 = false;
			if (burningObject == null)
			{
				if (sourceObject != null)
				{
					if (oilFire)
					{
						fire3.pathingHelper.gameObject.SetActive(true);
						fire3.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 1;
						fire3.pathingHelper.go.layer = 21;
						fire3.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
						for (int m = 0; m < this.gc.agentList.Count; m++)
						{
							if (this.gc.agentList[m].pathing == 1)
							{
								this.gc.agentList[m].pathfindingAI.rePath = true;
							}
						}
						if (this.gc.tileInfo.IsIndoors(fire3.tr.position))
						{
							flag8 = true;
						}
					}
					else if (sourceObject.objectName != "FlameGrate")
					{
						try
						{
							Danger danger = this.SpawnDanger(fire3, "Major", "Normal");
							danger.noFlee = true;
						}
						catch
						{
							Debug.LogError("Fire SpawnDanger Error 1: " + fire3);
						}
					}
					else if (sourceObject.objectName == "FlameGrate")
					{
						fire3.canSpread = false;
					}
				}
				else
				{
					try
					{
						fire3.pathingHelper.gameObject.SetActive(true);
						fire3.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 1;
						fire3.pathingHelper.go.layer = 21;
						fire3.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
						for (int n = 0; n < this.gc.agentList.Count; n++)
						{
							if (this.gc.agentList[n].pathing == 1)
							{
								this.gc.agentList[n].pathfindingAI.rePath = true;
							}
						}
					}
					catch
					{
						Debug.LogError("Fire SpawnDanger Error 2: " + fire3);
					}
				}
			}
			else if (burningObject.CompareTag("Agent"))
			{
				try
				{
					Danger danger = this.SpawnDanger(fire3, "Major", "Normal");
				}
				catch
				{
					Debug.LogError("Fire SpawnDanger Error 3: " + fire3);
				}
			}
			else if (!burningObject.CompareTag("Item"))
			{
				flag8 = true;
			}
			if (flag8)
			{
				flag7 = true;
				for (int num3 = 0; num3 < this.gc.dangerList.Count; num3++)
				{
					if (this.gc.dangerList[num3].dangerType == "Fire" && this.gc.dangerList[num3].dangerSize == "ChunkSize" && this.gc.dangerList[num3].startingChunk == fire3.startingChunk)
					{
						flag7 = false;
						break;
					}
				}
				if (fire3.startingChunkReal != null)
				{
					if (fire3.startingChunkReal.description == "Factory" || fire3.startingChunkReal.description == "Hideout")
					{
						flag7 = false;
						try
						{
							Danger danger = this.SpawnDanger(fire3, "Major", "Normal");
						}
						catch
						{
							Debug.LogError("Fire SpawnDanger Error 4: " + fire3);
						}
					}
				}
				else
				{
					fire3.hasStartingChunkReal = false;
				}
				fire3.getOut = true;
				if (fire3.startingChunk != 0)
				{
					for (int num4 = 0; num4 < this.gc.agentList.Count; num4++)
					{
						if (this.gc.agentList[num4].startingChunk == fire3.startingChunk)
						{
							this.gc.agentList[num4].fireChunkTime = 10000f;
						}
					}
				}
			}
			if (flag7 && fire3.startingChunkReal != null)
			{
				try
				{
					Danger danger = this.SpawnDanger(fire3, "Fire", "ChunkSize");
					danger.tr.position = fire3.startingChunkReal.transform.position;
					danger.curPosition = danger.tr.position;
					fire3.danger = danger;
				}
				catch
				{
					Debug.LogError("Fire SpawnDanger Error 5: " + fire3);
				}
			}
			else
			{
				fire3.hasStartingChunkReal = false;
			}
			if (!noObject)
			{
				this.SpawnNoise(zero, 1f, null, null, fire3.agent);
			}
			if (!fire3.itemFire && fire3.burningObject != null && fire3.hasAgent)
			{
				fire3.StartCoroutine(fire3.DoOwnChecks());
			}
			else if (!oilFire || this.gc.tileInfo.IsIndoors(fire3.tr.position))
			{
			}
			base.StartCoroutine(this.SetFireAngleLate(fire3));
			if (this.gc.multiplayerMode && this.gc.serverPlayer)
			{
				NetworkServer.Spawn(fire3.gameObject, fire3.GetComponent<NetworkIdentity>().assetId);
			}
			return fire3;
		}
		return null;
	}

	public IEnumerator ChangeOilFirePathing()
	{
		this.changingOilFirePathing = true;
		yield return new WaitForSeconds(1f);
		for (int i = 0; i < this.oilFiresPathApply.Count; i++)
		{
			Fire fire = this.oilFiresPathApply[i];
			if (fire != null)
			{
				fire.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			}
		}
		for (int j = 0; j < this.gc.activeBrainAgentList.Count; j++)
		{
			if (this.gc.activeBrainAgentList[j].pathing == 1)
			{
				this.gc.activeBrainAgentList[j].pathfindingAI.rePath = true;
			}
		}
		Debug.LogError("CHANGE OIL FIRE PATHING");
		this.oilFiresPathApply.Clear();
		this.changingOilFirePathing = false;
		yield break;
	}

	private IEnumerator SetFireAngleLate(Fire fire)
	{
		fire.tr.eulerAngles = Vector3.zero;
		yield return null;
		fire.tr.eulerAngles = Vector3.zero;
		yield break;
	}

	private IEnumerator SetAgentColorDirtyLate(Agent myAgent)
	{
		yield return null;
		myAgent.objectSprite.agentColorDirty = true;
		yield break;
	}

	public Gas SpawnGas(PlayfieldObject sourceObject, Vector3 gasPos, List<string> contents, Agent myAgent)
	{
		return this.SpawnGas(sourceObject, gasPos, contents, myAgent, false);
	}

	public Gas SpawnGas(PlayfieldObject sourceObject, Vector3 gasPos, List<string> contents, Agent myAgent, bool spawnOnClients)
	{
		if (!this.gc.serverPlayer && !spawnOnClients)
		{
			if (myAgent != null && myAgent.localPlayer)
			{
				this.gc.playerAgent.objectMult.SpawnGas(null, sourceObject, gasPos, contents, myAgent);
			}
			return null;
		}
		Vector3 vector = new Vector3(gasPos.x, gasPos.y, -0.8f);
		Gas gas = this.gasPrefab.Spawn(vector);
		gas.DoEnable();
		gas.tr.parent = this.gasTransform;
		gas.agent = myAgent;
		foreach (string text in contents)
		{
			gas.contents.Add(text);
		}
		gas.gasEffect = contents[0];
		gas.gasParticlesPosition = sourceObject.tr.position;
		gas.SetParticles();
		gas.sourceObject = (ObjectReal)sourceObject;
		gas.startingChunk = sourceObject.startingChunk;
		gas.startingChunkReal = sourceObject.startingChunkReal;
		if (gas.startingChunkReal == null)
		{
			gas.startingChunkReal = this.gc.loadLevel.staticChunk;
		}
		if (gas.startingChunkReal != null)
		{
			gas.hasStartingChunkReal = true;
		}
		else
		{
			gas.hasStartingChunkReal = false;
		}
		bool flag = true;
		for (int i = 0; i < this.gc.dangerList.Count; i++)
		{
			if (this.gc.dangerList[i].dangerType == "Gas" && this.gc.dangerList[i].startingChunk == sourceObject.startingChunk)
			{
				flag = false;
			}
		}
		if (flag)
		{
			Danger danger = this.SpawnDanger(gas, "Gas", "ChunkSize");
			try
			{
				danger.tr.position = sourceObject.startingChunkReal.transform.position;
				danger.curPosition = danger.tr.position;
			}
			catch
			{
				Debug.LogError(string.Concat(new object[] { "Gas SourceObject Error: ", sourceObject, " - ", sourceObject.startingChunkReal, " - ", danger }));
				try
				{
					danger.DestroyMe(false);
				}
				catch
				{
					Debug.LogError("Error destroying myDanger");
					try
					{
						global::UnityEngine.Object.Destroy(danger.gameObject);
					}
					catch
					{
					}
				}
			}
			if (sourceObject != null && sourceObject.objectName == "GasVent" && danger == null)
			{
				return null;
			}
		}
		this.SpawnNoise(vector, 1f, null, null, gas.agent);
		if (sourceObject.objectName == "GasVent")
		{
			GasVent gasVent = (GasVent)sourceObject;
			gasVent.contents.Clear();
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			NetworkServer.Spawn(gas.gameObject, gas.GetComponent<NetworkIdentity>().assetId);
		}
		return gas;
	}

	public BombFalling SpawnBombFalling(Vector3 bombPos, string bombType)
	{
		Vector3 vector = new Vector3(bombPos.x, bombPos.y, -0.8f);
		BombFalling bombFalling = this.bombFallingPrefab.Spawn(vector);
		bombFalling.DoEnable();
		bombFalling.tr.parent = this.bombsFallingTransform;
		bombFalling.curPosition = vector;
		bombFalling.objectName = "BombFalling";
		Danger danger = this.SpawnDanger(bombFalling, "Major", "Huge");
		bombFalling.danger = null;
		danger.tr.position = bombFalling.tr.position;
		danger.curPosition = danger.tr.position;
		danger.tr.parent = this.gc.dangersNest.transform;
		danger.timer = 5f;
		if (this.gc.serverPlayer && this.gc.multiplayerMode)
		{
			this.gc.playerAgent.objectMult.CallRpcSpawnBombFalling(bombPos);
		}
		return bombFalling;
	}

	public Item SpawnItem(Vector3 itemPos, string itemName)
	{
		InvItem invItem = new InvItem();
		invItem.invItemName = itemName;
		invItem.invItemCount = 1;
		invItem.ItemSetup(false);
		return this.SpawnItem(itemPos, invItem, false, null, true);
	}

	public Item SpawnItem(Vector3 itemPos, InvItem item)
	{
		return this.SpawnItem(itemPos, item, false, null, true);
	}

	public Item SpawnItem(Vector3 itemPos, InvItem item, bool actionsAfterDrop)
	{
		return this.SpawnItem(itemPos, item, actionsAfterDrop, null, true);
	}

	public Item SpawnItem(Vector3 itemPos, InvItem item, bool actionsAfterDrop, Agent owner)
	{
		return this.SpawnItem(itemPos, item, actionsAfterDrop, owner, true);
	}

	public Item SpawnItem(Vector3 itemPos, InvItem item, bool actionsAfterDrop, Agent owner, bool streamingSave)
	{
		Vector3 vector = new Vector3(itemPos.x, itemPos.y, 0f);
		Item item2;
		if (item.invItemName == "FactoryObject")
		{
			item2 = this.factoryObjectPrefab.Spawn(vector);
		}
		else
		{
			item2 = this.itemPrefab.Spawn(vector);
		}
		item2.DoEnable();
		tk2dSprite component = item2.tr.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		item2.tr.parent = this.itemTransform;
		item2.name = string.Concat(new object[] { item.invItemName, " (", item2.UID, ")" });
		item2.invItem = item;
		item2.itemName = item.invItemName;
		item2.itemCount = item.invItemCount;
		item2.objectName = item.invItemName;
		item2.owner = owner;
		if (item.contents.Count > 0)
		{
			item2.firstContents = item.contents[0];
		}
		if (this.gc.scaledDown)
		{
			item2.transform.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		this.SpawnItemSprite(item, component, item2);
		item2.spriteName = item2.invItem.spriteName;
		component.transform.localPosition = Vector3.zero;
		TileData tileData = this.gc.tileInfo.GetTileData(item2.tr.position);
		if (tileData.water)
		{
			item2.animator.enabled = true;
			item2.animator.Play("ItemFloat", 0, global::UnityEngine.Random.Range(0f, 1f));
		}
		else
		{
			item2.animator.Play("ItemStop", -1, 0f);
		}
		item.slotNum = -1;
		if (item.invItemName != "Wreckage" && item.invItemName != "Giblet")
		{
			item2.isRealItem = true;
			if (item.invItemName == "FactoryObject")
			{
				item2.isFactoryItem = true;
			}
		}
		else
		{
			item2.isWreckage = true;
			if (item.invItemName == "Giblet")
			{
				item2.isGiblet = true;
			}
		}
		CircleCollider2D component2 = item2.GetComponent<CircleCollider2D>();
		CircleCollider2D component3 = item2.spriteTr.GetComponent<CircleCollider2D>();
		string colliderSize = item2.invItem.colliderSize;
		if (colliderSize != null)
		{
			if (colliderSize == "Big")
			{
				goto IL_02E2;
			}
		}
		component2.radius = 0.16f;
		component2.offset = new Vector2(0f, 0f);
		component3.radius = 0.32f;
		component3.offset = new Vector2(0f, 0f);
		IL_02E2:
		if (actionsAfterDrop)
		{
			item2.ActionsAfterDrop();
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			NetworkServer.Spawn(item2.gameObject, item2.GetComponent<NetworkIdentity>().assetId);
			this.gc.playerAgent.objectMultAgent.RefreshAll();
		}
		item2.FakeStart();
		if (this.gc.streamingWorld && !item2.cantPickUp)
		{
			item2.streamingSavePos = vector;
			if (streamingSave)
			{
				this.gc.saveLoadStreaming.UpdateTileItem(item2, false);
			}
		}
		return item2;
	}

	private IEnumerator Testt2(GameObject myObject)
	{
		yield return null;
		Debug.LogError(string.Concat(new object[]
		{
			"SPAWN: ",
			myObject,
			" - ",
			myObject.GetComponent<NetworkIdentity>().netId
		}));
		yield break;
	}

	public Item SpillItem(Vector3 itemPos, InvItem item)
	{
		return this.SpillItem(itemPos, item, null, true);
	}

	public Item SpillItem(Vector3 itemPos, InvItem item, PlayfieldObject spillTowardObject)
	{
		return this.SpillItem(itemPos, item, spillTowardObject, true);
	}

	public Item SpillItem(Vector3 itemPos, InvItem item, PlayfieldObject spillTowardObject, bool doBounce)
	{
		Vector3 vector = new Vector3(itemPos.x, itemPos.y, 0f);
		Item item2 = this.itemPrefab.Spawn(vector);
		try
		{
			item2.DoEnable();
		}
		catch
		{
			Debug.LogError("Error in newItem DoEnable");
		}
		tk2dSprite component = item2.tr.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		item2.tr.parent = this.itemTransform;
		item2.name = string.Concat(new object[] { item.invItemName, " (", item2.UID, ")" });
		item2.invItem = item;
		item.equipped = false;
		item.autoSortToolbarSlot = -1;
		item2.itemName = item.invItemName;
		item2.objectName = item.invItemName;
		item2.itemCount = item.invItemCount;
		if (item.contents.Count > 0)
		{
			item2.firstContents = item.contents[0];
		}
		if (this.gc.scaledDown)
		{
			item2.transform.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		this.SpawnItemSprite(item, component, item2);
		item2.spriteName = item2.invItem.spriteName;
		component.transform.localPosition = Vector3.zero;
		if (doBounce)
		{
			item2.animator.enabled = true;
			item2.animator.Play("ItemJump 1", -1, 0f);
		}
		else
		{
			item2.noJump = true;
		}
		if (!item2.justSpilled)
		{
			item2.justSpilled = true;
		}
		int num = 40;
		if (item.invItemName == "Wreckage" || item.invItemName == "Giblet")
		{
			item2.tag = "Wreckage";
			item2.isWreckage = true;
			if (item.invItemName == "Giblet")
			{
				item2.isGiblet = true;
			}
			num = 160;
		}
		else
		{
			item2.isRealItem = true;
		}
		if (spillTowardObject == null)
		{
			item2.GetComponent<Movement>().Spill((float)num, null, null);
		}
		else
		{
			item2.GetComponent<Movement>().Spill((float)num, spillTowardObject.go, null);
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			NetworkServer.Spawn(item2.gameObject, item2.GetComponent<NetworkIdentity>().assetId);
			this.gc.playerAgent.objectMultAgent.RefreshAll();
		}
		item2.FakeStart();
		return item2;
	}

	public void SpawnItemSprite(InvItem item, tk2dSprite itemImage, Item newItem)
	{
		itemImage.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.itemsMaterial;
		try
		{
			itemImage.SetSprite(this.gc.spawnerMain.itemSprites, item.spriteName);
		}
		catch
		{
		}
		try
		{
			if (!this.gc.serverPlayer)
			{
				this.itemLightUp = global::UnityEngine.Object.Instantiate<Material>(this.itemsMaterial);
				this.itemLightUp.shader = this.gc.lightUpShader;
			}
			newItem.objectSprite.sprH.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.itemsMaterial;
			if (!this.gc.serverPlayer)
			{
				newItem.objectSprite.sprH.SetSprite(newItem.objectSprite.sprH.GetSpriteIdByName("Clear"));
			}
			newItem.objectSprite.sprH.SetSprite(itemImage.spriteId);
		}
		catch
		{
			try
			{
				try
				{
					newItem.objectSprite.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.itemsMaterial;
				}
				catch
				{
					Debug.LogError("Couldn't set highlight for item 1: " + newItem);
				}
				try
				{
					newItem.objectSprite.spr.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.itemsMaterial;
				}
				catch
				{
					Debug.LogError("Couldn't set highlight for item 2: " + newItem);
				}
				try
				{
					newItem.objectSprite.sprH.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.itemsMaterial;
				}
				catch
				{
					Debug.LogError("Couldn't set highlight for item 3: " + newItem);
				}
				newItem.objectSprite.transform.Find("Highlight").GetComponent<tk2dSprite>().SetSprite(itemImage.spriteId);
				Debug.LogError("SPAWNN");
			}
			catch
			{
				Debug.LogError("Couldn't set highlight for item 4: " + newItem);
			}
		}
		if (item.invItemName == "Money")
		{
			if (item.invItemCount == 1)
			{
				itemImage.SetSprite(itemImage.GetSpriteIdByName("MoneyA"));
				item.shadowOffset = 6;
			}
			else if (item.invItemCount > 1 && item.invItemCount <= 5)
			{
				itemImage.SetSprite(itemImage.GetSpriteIdByName("MoneyB"));
				item.shadowOffset = 4;
			}
			else if (item.invItemCount > 5 && item.invItemCount < 10)
			{
				itemImage.SetSprite(itemImage.GetSpriteIdByName("MoneyC"));
				item.shadowOffset = 4;
			}
			else
			{
				item.shadowOffset = 3;
			}
		}
	}

	public Item SpawnWreckage(Vector3 itemPos, InvItem item, PlayfieldObject sourceObject, PlayfieldObject spillAwayObject, bool burntWall)
	{
		Vector3 vector = new Vector3(itemPos.x, itemPos.y, global::UnityEngine.Random.Range(-0.78f, -1.82f));
		Item item2 = this.wreckagePrefab.Spawn(vector);
		item2.DoEnable();
		tk2dSprite component = item2.tr.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		item2.name = string.Concat(new object[] { item.invItemName, " (", item2.UID, ")" });
		item2.invItem = item;
		item.equipped = false;
		item2.itemName = item.invItemName;
		item2.isWreckage = true;
		if (this.gc.scaledDown)
		{
			item2.transform.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		component.SetSprite(component.GetSpriteIdByName(item.spriteName));
		component.transform.localPosition = Vector3.zero;
		component.color = Color.white;
		if (sourceObject != null && sourceObject.burnt && sourceObject.playfieldObjectType != "Agent")
		{
			component.color = this.gc.burntColor;
			item2.burnt = true;
		}
		if (burntWall)
		{
			component.color = this.gc.burntColor;
			item2.burnt = true;
		}
		if (item.spriteName.Contains("Wall"))
		{
			item2.animator.enabled = true;
			item2.animator.Play("ItemJump 2", -1, 0f);
		}
		else
		{
			item2.animator.Play("ItemStop", -1, 0f);
		}
		if (!item2.justSpilled)
		{
			item2.justSpilled = true;
		}
		item2.source = sourceObject;
		int num = global::UnityEngine.Random.Range(70, 90);
		if (spillAwayObject == null)
		{
			item2.GetComponent<Movement>().Spill((float)num, null, null);
		}
		else
		{
			item2.GetComponent<Movement>().Spill((float)num, null, spillAwayObject.go);
		}
		item2.FakeStart();
		return item2;
	}

	public Item SpawnItemWeapon(Vector3 itemPos, InvItem item, ObjectReal objectItem, Agent owner)
	{
		Vector3 vector = new Vector3(itemPos.x, itemPos.y, 0f);
		Item item2 = this.itemPrefab.Spawn(vector);
		try
		{
			item2.DoEnable();
		}
		catch
		{
			Debug.LogError("Error in newItem DoEnable");
		}
		tk2dSprite component = item2.tr.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		item2.tr.parent = this.itemTransform;
		item2.name = string.Concat(new object[] { item.invItemName, " (", item2.UID, ")" });
		item2.owner = owner;
		if (this.gc.multiplayerMode)
		{
			item2.ownerID = owner.objectNetID;
		}
		InvItem invItem = new InvItem();
		invItem.invItemName = item.invItemName;
		invItem.invItemCount = 1;
		invItem.ItemSetup(false);
		item2.invItem = invItem;
		item2.itemName = item.invItemName;
		item2.itemCount = item.invItemCount;
		item2.isRealItem = true;
		if (item.contents.Count > 0)
		{
			item2.firstContents = item.contents[0];
		}
		if (this.gc.scaledDown)
		{
			item2.transform.localScale = new Vector3(0.66f, 0.66f, 1f);
		}
		if (invItem.invItemName == "TossItem")
		{
			invItem.spriteName = objectItem.objectName;
			item2.spriteName = objectItem.objectName;
			component.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.objectRealsMaterial;
			component.SetSprite(this.gc.spawnerMain.objectSprites, invItem.spriteName);
		}
		else
		{
			component.GetComponent<Renderer>().sharedMaterial = this.gc.spawnerMain.itemsMaterial;
			component.SetSprite(this.gc.spawnerMain.itemSprites, item.spriteName);
		}
		component.transform.localPosition = Vector3.zero;
		item2.animator.Play("ItemStop", -1, 0f);
		if (this.gc.serverPlayer)
		{
			item2.ThrowAsWeapon();
		}
		item2.airborne = true;
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			NetworkServer.Spawn(item2.gameObject, item2.GetComponent<NetworkIdentity>().assetId);
			this.gc.playerAgent.objectMultAgent.RefreshAll();
		}
		item2.FakeStart();
		return item2;
	}

	public void SpawnFloorDecal(Vector3 decalPos, string decalType)
	{
		Vector3 vector = new Vector3(decalPos.x, decalPos.y, 0f);
		GameObject gameObject = this.floorDecalPrefab.Spawn(vector);
		tk2dSprite component = gameObject.GetComponent<tk2dSprite>();
		this.gc.floorDecalsList.Add(gameObject);
		if (decalType != null)
		{
			if (!(decalType == "Explosion"))
			{
				if (!(decalType == "BloodExplosion"))
				{
					if (decalType == "BloodExplosionGhost")
					{
						component.SetSprite("BloodGhostDecal");
						int num = global::UnityEngine.Random.Range(0, 4);
						gameObject.transform.rotation = Quaternion.Euler(0f, 0f, (float)(num * 90));
					}
				}
				else
				{
					component.SetSprite("BloodDecal");
					int num = global::UnityEngine.Random.Range(0, 4);
					gameObject.transform.rotation = Quaternion.Euler(0f, 0f, (float)(num * 90));
				}
			}
			else
			{
				component.SetSprite("ExplosionDecal");
				int num = global::UnityEngine.Random.Range(0, 4);
				gameObject.transform.rotation = Quaternion.Euler(0f, 0f, (float)(num * 90));
			}
		}
	}

	public Noise SpawnNoise(Vector3 noisePos, float noiseVolume, PlayfieldObject sourceObject, string noiseType)
	{
		return this.SpawnNoise(noisePos, noiseVolume, sourceObject, noiseType, null, false, null);
	}

	public Noise SpawnNoise(Vector3 noisePos, float noiseVolume, PlayfieldObject sourceObject, string noiseType, Agent searchAgentSource)
	{
		return this.SpawnNoise(noisePos, noiseVolume, sourceObject, noiseType, searchAgentSource, false, null);
	}

	public Noise SpawnNoise(Vector3 noisePos, float noiseVolume, PlayfieldObject sourceObject, string noiseType, Agent searchAgentSource, bool dontAttract)
	{
		return this.SpawnNoise(noisePos, noiseVolume, sourceObject, noiseType, searchAgentSource, dontAttract, null);
	}

	public Noise SpawnNoise(Vector3 noisePos, float noiseVolume, PlayfieldObject sourceObject, string noiseType, Agent searchAgentSource, bool dontAttract, Agent targetAgent)
	{
		if (!this.gc.serverPlayer)
		{
			NetworkInstanceId networkInstanceId = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId2 = NetworkInstanceId.Invalid;
			NetworkInstanceId networkInstanceId3 = NetworkInstanceId.Invalid;
			if (sourceObject != null)
			{
				networkInstanceId = sourceObject.objectNetID;
			}
			if (searchAgentSource != null)
			{
				networkInstanceId2 = searchAgentSource.objectNetID;
			}
			if (targetAgent != null)
			{
				networkInstanceId3 = targetAgent.objectNetID;
			}
			this.gc.playerAgent.objectMult.SpawnNoise(noisePos, noiseVolume, networkInstanceId, noiseType, networkInstanceId2, dontAttract, networkInstanceId3);
		}
		Vector3 vector = new Vector3(noisePos.x, noisePos.y, -5f);
		Noise noise = this.noisePrefab.Spawn(vector);
		noise.DoEnable();
		noise.tr = noise.transform;
		noise.playfieldObject = sourceObject;
		if (sourceObject != null)
		{
			noise.playfieldObjectPos = sourceObject.tr.position;
		}
		if (searchAgentSource != null)
		{
			noise.searchAgentSource = searchAgentSource;
		}
		noise.dontAttract = dontAttract;
		noise.targetAgent = targetAgent;
		noise.volume = noiseVolume;
		noise.type = noiseType;
		noise.curPosition = noisePos;
		noise.SetupNoise();
		return noise;
	}

	public IEnumerator SpawnHoleLate(PlayfieldObject playfieldObject, Vector3 holePos, Vector3 holeScale, Quaternion holeRot, bool spawnDanger, bool networkHole)
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		this.SpawnHole(playfieldObject, holePos, holeScale, holeRot, spawnDanger, networkHole);
		yield break;
	}

	public Hole SpawnHole(PlayfieldObject playfieldObject, Vector3 holePos, Vector3 holeScale, Quaternion holeRot, bool spawnDanger, bool networkHole)
	{
		Vector3 vector = new Vector3(holePos.x, holePos.y, -0.7f);
		GameObject gameObject = this.gc.spawnerMain.holePrefab;
		if (networkHole)
		{
			gameObject = this.gc.spawnerMain.holeNetworkPrefab;
		}
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
		Hole component = gameObject2.GetComponent<Hole>();
		BoxCollider2D component2 = gameObject2.GetComponent<BoxCollider2D>();
		if (holeRot.z > 0f)
		{
			component2.size = new Vector2(holeScale.y * 0.64f - 0.64f, holeScale.x * 0.64f - 0.48f);
		}
		else
		{
			component2.size = new Vector2(holeScale.x * 0.64f - 0.64f, holeScale.y * 0.64f - 0.48f);
		}
		gameObject2.transform.position = new Vector3(gameObject2.transform.position.x, gameObject2.transform.position.y + 0.24f, gameObject2.transform.position.z);
		component.noWalkZone.size = new Vector2(gameObject2.GetComponent<BoxCollider2D>().size.x + 0.64f, gameObject2.GetComponent<BoxCollider2D>().size.y + 0.64f);
		component.playfieldObject = playfieldObject;
		if (spawnDanger)
		{
			component.danger = this.gc.spawnerMain.SpawnDanger(component, "Hole", "HoleSize");
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer && networkHole)
		{
			component.objectHoleType = playfieldObject.objectName;
			NetworkServer.Spawn(component.gameObject);
		}
		return component;
	}

	public Water SpawnWater(PlayfieldObject playfieldObject, Vector3 waterPos, Vector3 waterScale, Quaternion waterRot, bool spawnDanger, Chunk myChunk)
	{
		Vector3 vector = new Vector3(waterPos.x, waterPos.y, -0.7f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.waterPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		Water component = gameObject.GetComponent<Water>();
		BoxCollider2D component2 = gameObject.GetComponent<BoxCollider2D>();
		if (waterRot.z > 0f)
		{
			component2.size = new Vector2(waterScale.y * 0.64f + 1.28f, waterScale.x * 0.64f + 0.64f);
		}
		else
		{
			component2.size = new Vector2(waterScale.x * 0.64f + 1.28f, waterScale.y * 0.64f + 0.64f);
		}
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 0.24f, gameObject.transform.position.z);
		BoxCollider2D component3 = gameObject.transform.Find("WaterNoWalkZone").GetComponent<BoxCollider2D>();
		component3.gameObject.SetActive(false);
		component.playfieldObject = playfieldObject;
		if (myChunk != null)
		{
			component.hasStartingChunkReal = true;
			component.startingChunk = myChunk.chunkID;
			component.startingChunkReal = myChunk;
		}
		return component;
	}

	public ConveyorBelt SpawnConveyorBelt(PlayfieldObject playfieldObject, Vector3 beltPos, Vector3 beltScale, Quaternion beltRot, string myDir, bool spawnDanger, Chunk myChunk)
	{
		Vector3 vector = new Vector3(beltPos.x, beltPos.y, -0.7f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.gc.spawnerMain.conveyorBeltPrefab, vector, Quaternion.Euler(0f, 0f, 0f));
		ConveyorBelt component = gameObject.GetComponent<ConveyorBelt>();
		BoxCollider2D component2 = gameObject.GetComponent<BoxCollider2D>();
		if (beltRot.z > 0f)
		{
			component2.size = new Vector2(beltScale.y * 0.64f - 0.32f, beltScale.x * 0.64f - 0.32f);
		}
		else
		{
			component2.size = new Vector2(beltScale.x * 0.64f - 0.32f, beltScale.y * 0.64f - 0.32f);
		}
		component.minX = beltPos.x - component2.size.x / 2f;
		component.maxX = beltPos.x + component2.size.x / 2f;
		component.minY = beltPos.y - component2.size.y / 2f;
		component.maxY = beltPos.y + component2.size.y / 2f;
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 0.24f, gameObject.transform.position.z);
		component.direction = myDir;
		BoxCollider2D component3 = gameObject.transform.Find("BeltNoWalkZone").GetComponent<BoxCollider2D>();
		string direction = component.direction;
		if (direction != null)
		{
			if (!(direction == "N"))
			{
				if (!(direction == "S"))
				{
					if (!(direction == "E"))
					{
						if (direction == "W")
						{
							TileData tileData = this.gc.tileInfo.GetTileData(new Vector3(gameObject.GetComponent<BoxCollider2D>().bounds.min.x - 0.32f, gameObject.transform.position.y, 0f));
							if (tileData.dangerousToWalk || tileData.hole)
							{
								component3.size = new Vector2(1.92f, gameObject.GetComponent<BoxCollider2D>().size.y + 0.64f);
								component3.transform.position = new Vector2(component3.transform.position.x - gameObject.GetComponent<BoxCollider2D>().size.x / 2f + 0.96f, component3.transform.position.y);
							}
							else
							{
								component3.enabled = false;
								spawnDanger = false;
							}
						}
					}
					else
					{
						TileData tileData = this.gc.tileInfo.GetTileData(new Vector3(gameObject.GetComponent<BoxCollider2D>().bounds.max.x + 0.32f, gameObject.transform.position.y, 0f));
						if (tileData.dangerousToWalk || tileData.hole)
						{
							component3.size = new Vector2(1.92f, gameObject.GetComponent<BoxCollider2D>().size.y + 0.64f);
							component3.transform.position = new Vector2(component3.transform.position.x + gameObject.GetComponent<BoxCollider2D>().size.x / 2f - 0.96f, component3.transform.position.y);
						}
						else
						{
							component3.enabled = false;
							spawnDanger = false;
						}
					}
				}
				else
				{
					TileData tileData = this.gc.tileInfo.GetTileData(new Vector3(gameObject.transform.position.x, gameObject.GetComponent<BoxCollider2D>().bounds.min.y - 0.32f, 0f));
					if (tileData.dangerousToWalk || tileData.hole)
					{
						component3.size = new Vector2(gameObject.GetComponent<BoxCollider2D>().size.x + 0.64f, 1.92f);
						component3.transform.position = new Vector2(component3.transform.position.x, component3.transform.position.y - gameObject.GetComponent<BoxCollider2D>().size.y / 2f + 0.96f);
					}
					else
					{
						component3.enabled = false;
						spawnDanger = false;
					}
				}
			}
			else
			{
				TileData tileData = this.gc.tileInfo.GetTileData(new Vector3(gameObject.transform.position.x, gameObject.GetComponent<BoxCollider2D>().bounds.max.y + 0.32f, 0f));
				if (tileData.dangerousToWalk || tileData.hole)
				{
					component3.size = new Vector2(gameObject.GetComponent<BoxCollider2D>().size.x + 0.64f, 1.92f);
					component3.transform.position = new Vector2(component3.transform.position.x, component3.transform.position.y + gameObject.GetComponent<BoxCollider2D>().size.y / 2f - 0.96f);
				}
				else
				{
					component3.enabled = false;
					spawnDanger = false;
				}
			}
		}
		component.startingChunk = myChunk.chunkID;
		component.startingChunkReal = myChunk;
		component.startingChunkRealDescription = myChunk.description;
		if (component.startingChunkRealDescription == "Mall")
		{
			component3.enabled = false;
			spawnDanger = false;
		}
		component.playfieldObject = playfieldObject;
		component.noWalkZone = component3;
		if (spawnDanger)
		{
			base.StartCoroutine(this.SpawnConveyorBeltDanger(component));
		}
		return component;
	}

	private IEnumerator SpawnConveyorBeltDanger(ConveyorBelt conveyorBelt)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		Danger myDanger = this.gc.spawnerMain.SpawnDanger(conveyorBelt, "ConveyorBelt", "ConveyorBeltSize");
		myDanger.noFlee = true;
		conveyorBelt.danger = myDanger;
		yield break;
	}

	public Danger SpawnDanger(PlayfieldObject playfieldObject, string dangerType, string dangerSize)
	{
		return this.SpawnDanger(playfieldObject, dangerType, dangerSize, null);
	}

	private IEnumerator SpawnDangerLate(PlayfieldObject playfieldObject, string dangerType, string dangerSize, Agent dangerTarget)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.SpawnDanger(playfieldObject, dangerType, dangerSize, dangerTarget);
		yield break;
	}

	public Danger SpawnDanger(PlayfieldObject playfieldObject, string dangerType, string dangerSize, Agent dangerTarget)
	{
		bool flag = false;
		if (playfieldObject.hasDanger)
		{
			if (dangerSize == "Spooked")
			{
				if (playfieldObject.danger.dangerSize == "Spooked" && !playfieldObject.danger.dangerTargets.Contains(dangerTarget))
				{
					playfieldObject.danger.dangerTargets.Add(dangerTarget);
				}
				else if (playfieldObject.danger.dangerSize != "Spooked")
				{
					flag = true;
				}
			}
			if (dangerSize == "AnnoyedAgent")
			{
				if (playfieldObject.danger.dangerSize == "AnnoyedAgent" && !playfieldObject.danger.dangerTargets.Contains(dangerTarget))
				{
					playfieldObject.danger.dangerTargets.Add(dangerTarget);
				}
				else if (playfieldObject.danger.dangerSize != "AnnoyedAgent")
				{
					flag = true;
				}
			}
			try
			{
				if (playfieldObject.danger.dangerTypeCode == dangerStatus.MajorMinor)
				{
					flag = false;
				}
			}
			catch
			{
				playfieldObject.hasDanger = false;
			}
		}
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		if (!playfieldObject.hasDanger || flag)
		{
			dangerStatus dangerStatus = dangerStatus.None;
			dangerSizeType dangerSizeType = dangerSizeType.None;
			float num = 0f;
			switch (dangerType)
			{
			case "Stop":
				dangerStatus = dangerStatus.Stop;
				break;
			case "ReallyMinor":
				dangerStatus = dangerStatus.ReallyMinor;
				num = 0.1f;
				flag2 = true;
				break;
			case "Minor":
				dangerStatus = dangerStatus.Minor;
				num = 0.1f;
				flag2 = true;
				break;
			case "MajorMinor":
				dangerStatus = dangerStatus.MajorMinor;
				num = 0.1f;
				flag2 = true;
				break;
			case "Major":
				dangerStatus = dangerStatus.Major;
				num = 0.02f;
				flag4 = true;
				if (playfieldObject.isItem)
				{
					if (playfieldObject.playfieldObjectItem.itemName == "TimeBomb")
					{
						flag2 = true;
						flag5 = true;
					}
				}
				else if (playfieldObject.objectName == "BombFalling")
				{
					flag2 = true;
				}
				break;
			case "Gas":
				dangerStatus = dangerStatus.Gas;
				num = 0.02f;
				flag2 = true;
				break;
			case "BadMusic1":
				dangerStatus = dangerStatus.BadMusic1;
				num = 0.02f;
				flag2 = true;
				break;
			case "BadMusic2":
				dangerStatus = dangerStatus.BadMusic2;
				num = 0.02f;
				flag2 = true;
				break;
			case "Fire":
				dangerStatus = dangerStatus.Fire;
				num = 0.02f;
				flag2 = true;
				break;
			case "Prison":
				dangerStatus = dangerStatus.Prison;
				num = 0.06f;
				flag2 = true;
				break;
			case "Haunting":
				dangerStatus = dangerStatus.Haunting;
				num = 0.06f;
				flag2 = true;
				break;
			case "Targeted":
				dangerStatus = dangerStatus.Targeted;
				num = 0.06f;
				flag2 = true;
				break;
			case "Hole":
				dangerStatus = dangerStatus.Hole;
				num = 0.06f;
				break;
			case "Water":
				dangerStatus = dangerStatus.Water;
				num = 0.06f;
				flag2 = true;
				break;
			case "ConveyorBelt":
				dangerStatus = dangerStatus.ConveyorBelt;
				num = 0.06f;
				break;
			case "Tracks":
				dangerStatus = dangerStatus.Tracks;
				num = 0.06f;
				break;
			case "FireSpewer":
				dangerStatus = dangerStatus.FireSpewer;
				num = 0.06f;
				break;
			case "SawBlade":
				dangerStatus = dangerStatus.SawBlade;
				num = 0.06f;
				break;
			}
			switch (dangerSize)
			{
			case "None":
				dangerSizeType = dangerSizeType.None;
				break;
			case "Normal":
				dangerSizeType = dangerSizeType.Normal;
				break;
			case "Medium":
				dangerSizeType = dangerSizeType.Medium;
				break;
			case "Large":
				dangerSizeType = dangerSizeType.Large;
				break;
			case "Huge":
				dangerSizeType = dangerSizeType.Huge;
				break;
			case "Spooked":
				dangerSizeType = dangerSizeType.Spooked;
				break;
			case "AnnoyedAgent":
				dangerSizeType = dangerSizeType.AnnoyedAgent;
				break;
			case "ChunkSize":
				dangerSizeType = dangerSizeType.ChunkSize;
				break;
			case "ChunkSizePlus":
				dangerSizeType = dangerSizeType.ChunkSizePlus;
				break;
			case "HoleSize":
				dangerSizeType = dangerSizeType.HoleSize;
				break;
			case "ConveyorBeltSize":
				dangerSizeType = dangerSizeType.ConveyorBeltSize;
				break;
			case "Varied":
				dangerSizeType = dangerSizeType.Varied;
				break;
			}
			Vector3 vector = new Vector3(playfieldObject.tr.position.x, playfieldObject.tr.position.y, num);
			Danger danger = this.dangerPrefab;
			if (dangerSize == "AnnoyedAgent" || dangerSize == "ChunkSize" || dangerSize == "ChunkSizePlus" || dangerSize == "HoleSize" || dangerSize == "ConveyorBeltSize" || dangerSize == "TrackSize" || dangerSize == "Varied")
			{
				danger = this.dangerBoxColliderPrefab;
				flag3 = true;
			}
			else if (flag4)
			{
				danger = this.dangerCircleColliderPrefab;
			}
			Danger danger2 = danger.Spawn(vector);
			if (dangerType == "Prison")
			{
				danger2.tr.SetParent(GameObject.Find("Dangers").transform);
			}
			else
			{
				danger2.tr.SetParent(playfieldObject.tr);
			}
			danger2.usingBox = flag3;
			danger2.usingCircle = flag4;
			danger2.DoEnable();
			danger2.playfieldObject = playfieldObject;
			danger2.dangerType = dangerType;
			danger2.dangerTypeCode = dangerStatus;
			danger2.dangerSize = dangerSize;
			danger2.dangerSizeCode = dangerSizeType;
			danger2.startingChunk = playfieldObject.startingChunk;
			if (playfieldObject.danger != null)
			{
				if (playfieldObject.danger.dangerSize != "Spooked" && playfieldObject.danger.dangerSize != "AnnoyedAgent" && playfieldObject.danger.dangerType != "MajorMinor")
				{
					playfieldObject.danger = danger2;
					playfieldObject.hasDanger = true;
				}
			}
			else
			{
				playfieldObject.danger = danger2;
				playfieldObject.hasDanger = true;
			}
			danger2.agent = this.FindSourceAgent(playfieldObject);
			if (playfieldObject.hazardType == "NoFlee" && dangerType != "Haunting")
			{
				danger2.noFlee = true;
			}
			if (playfieldObject.CompareTag("Agent"))
			{
				danger2.agent = (Agent)playfieldObject;
			}
			else if (playfieldObject.CompareTag("ObjectReal"))
			{
				danger2.objectReal = (ObjectReal)playfieldObject;
			}
			else if (playfieldObject.CompareTag("Item"))
			{
				danger2.item = (Item)playfieldObject;
			}
			if (flag2)
			{
				if ((flag3 || flag4) && !flag5)
				{
					danger2.GetComponent<Collider2D>().enabled = false;
				}
				else if (flag5)
				{
					danger2.GetComponent<Collider2D>().enabled = true;
				}
				this.gc.dangerListNoCollider.Add(danger2);
			}
			else if (flag3 || flag4)
			{
				danger2.GetComponent<Collider2D>().enabled = true;
			}
			switch (dangerSize)
			{
			case "Normal":
				danger2.dangerRadius = 0.76f;
				if (!flag2 || flag5)
				{
					danger2.GetComponent<CircleCollider2D>().radius = danger2.dangerRadius;
				}
				break;
			case "Medium":
				danger2.dangerRadius = 1f;
				if (!flag2 || flag5)
				{
					danger2.GetComponent<CircleCollider2D>().radius = danger2.dangerRadius;
				}
				break;
			case "Large":
				danger2.dangerRadius = 1.6f;
				if (!flag2 || flag5)
				{
					danger2.GetComponent<CircleCollider2D>().radius = danger2.dangerRadius;
				}
				break;
			case "Huge":
				danger2.dangerRadius = 6f;
				if (!flag2 || flag5)
				{
					danger2.GetComponent<CircleCollider2D>().radius = danger2.dangerRadius;
				}
				break;
			case "Spooked":
				danger2.dangerRadius = 10.24f;
				if (!flag2 || flag5)
				{
					danger2.GetComponent<CircleCollider2D>().radius = danger2.dangerRadius;
				}
				break;
			case "AnnoyedAgent":
				if (playfieldObject.startingChunkReal.shape < 5)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(10.24f, 10.24f);
				}
				else if (playfieldObject.startingChunkReal.shape == 5 && playfieldObject.startingChunkReal.chunkRotate == 0)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(10.24f, 20.48f);
				}
				else if (playfieldObject.startingChunkReal.shape == 5 && playfieldObject.startingChunkReal.chunkRotate == 1)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(20.48f, 10.24f);
				}
				else if (playfieldObject.startingChunkReal.shape == 6)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(20.48f, 20.48f);
				}
				danger2.tr.position = playfieldObject.startingChunkReal.transform.position;
				danger2.dangerHalfWidth = danger2.GetComponent<BoxCollider2D>().size.x / 2f;
				danger2.dangerHalfHeight = danger2.GetComponent<BoxCollider2D>().size.y / 2f;
				break;
			case "ChunkSize":
			{
				if (playfieldObject.startingChunkReal.shape < 5)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(10.24f, 10.24f);
				}
				else if (playfieldObject.startingChunkReal.shape == 5 && playfieldObject.startingChunkReal.chunkRotate == 0)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(10.24f, 20.48f);
				}
				else if (playfieldObject.startingChunkReal.shape == 5 && playfieldObject.startingChunkReal.chunkRotate == 1)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(20.48f, 10.24f);
				}
				else if (playfieldObject.startingChunkReal.shape == 6)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(20.48f, 20.48f);
				}
				danger2.dangerHalfWidth = danger2.GetComponent<BoxCollider2D>().size.x / 2f;
				danger2.dangerHalfHeight = danger2.GetComponent<BoxCollider2D>().size.y / 2f;
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					if (this.gc.agentList[i].startingChunk == playfieldObject.startingChunk)
					{
						this.gc.agentList[i].brainUpdate.activeNextUpdate = true;
					}
				}
				break;
			}
			case "ChunkSizePlus":
			{
				if (playfieldObject.startingChunkReal.shape < 5)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(20.24f, 20.24f);
				}
				else if (playfieldObject.startingChunkReal.shape == 5 && playfieldObject.startingChunkReal.chunkRotate == 0)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(20.24f, 30.48f);
				}
				else if (playfieldObject.startingChunkReal.shape == 5 && playfieldObject.startingChunkReal.chunkRotate == 1)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(30.48f, 20.24f);
				}
				else if (playfieldObject.startingChunkReal.shape == 6)
				{
					danger2.GetComponent<BoxCollider2D>().size = new Vector2(30.48f, 30.48f);
				}
				danger2.dangerHalfWidth = danger2.GetComponent<BoxCollider2D>().size.x / 2f;
				danger2.dangerHalfHeight = danger2.GetComponent<BoxCollider2D>().size.y / 2f;
				for (int j = 0; j < this.gc.agentList.Count; j++)
				{
					if (this.gc.agentList[j].startingChunk == playfieldObject.startingChunk)
					{
						this.gc.agentList[j].brainUpdate.activeNextUpdate = true;
					}
				}
				break;
			}
			case "HoleSize":
				danger2.GetComponent<BoxCollider2D>().size = new Vector2(playfieldObject.GetComponent<BoxCollider2D>().size.x + 1.28f, playfieldObject.GetComponent<BoxCollider2D>().size.y + 1.28f);
				danger2.dangerHalfWidth = danger2.GetComponent<BoxCollider2D>().size.x / 2f;
				danger2.dangerHalfHeight = danger2.GetComponent<BoxCollider2D>().size.y / 2f;
				break;
			case "ConveyorBeltSize":
			{
				ConveyorBelt conveyorBelt = (ConveyorBelt)playfieldObject;
				danger2.GetComponent<BoxCollider2D>().size = new Vector2(conveyorBelt.noWalkZone.size.x, conveyorBelt.noWalkZone.size.y);
				danger2.transform.position = conveyorBelt.noWalkZone.transform.position;
				danger2.dangerHalfWidth = danger2.GetComponent<BoxCollider2D>().size.x / 2f;
				danger2.dangerHalfHeight = danger2.GetComponent<BoxCollider2D>().size.y / 2f;
				break;
			}
			case "TrackSize":
				danger2.GetComponent<BoxCollider2D>().size = new Vector2(this.gc.loadLevel.levelSizePixels, 1.28f);
				danger2.tr.position = new Vector2(this.gc.loadLevel.levelSizePixels / 2f, playfieldObject.tr.position.y);
				danger2.dangerHalfWidth = danger2.GetComponent<BoxCollider2D>().size.x / 2f;
				danger2.dangerHalfHeight = danger2.GetComponent<BoxCollider2D>().size.y / 2f;
				break;
			case "Varied":
				danger2.GetComponent<BoxCollider2D>().size = new Vector2(playfieldObject.tr.localScale.x, playfieldObject.tr.localScale.y);
				danger2.dangerHalfWidth = danger2.GetComponent<BoxCollider2D>().size.x / 2f;
				danger2.dangerHalfHeight = danger2.GetComponent<BoxCollider2D>().size.y / 2f;
				break;
			}
			danger2.curPosition = danger2.tr.position;
			switch (dangerType)
			{
			case "ReallyMinor":
				danger2.timer = 3f;
				break;
			case "Minor":
				danger2.timer = 7f;
				break;
			case "Major":
				danger2.dangerHate = 5;
				if (danger2.item == null)
				{
					base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				}
				else if (danger2.item.itemName == "TimeBomb")
				{
					danger2.dangerHate = 0;
				}
				break;
			case "Gas":
				danger2.dangerHate = 5;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "BadMusic1":
				danger2.dangerHate = 5;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "BadMusic2":
				danger2.dangerHate = 5;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "Fire":
				danger2.dangerHate = 5;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "Prison":
			{
				danger2.timer = 15f;
				ObjectReal objectReal = (ObjectReal)playfieldObject;
				danger2.prison = objectReal.prisonObject;
				break;
			}
			case "Haunting":
				danger2.timer = 10f;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "Targeted":
				danger2.timer = 15f;
				if (dangerSize == "Spooked")
				{
					int num3 = 2;
					if (playfieldObject.playfieldObjectAgent != null && playfieldObject.playfieldObjectAgent.ghost)
					{
						num3 = 60;
					}
					danger2.timer = (float)num3;
				}
				else if (dangerSize == "AnnoyedAgent")
				{
					danger2.timer = 10f;
				}
				danger2.dangerTargets.Add(dangerTarget);
				break;
			case "Hole":
				danger2.GetComponent<GraphUpdateScene>().penaltyDelta = 100000;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "Water":
				danger2.GetComponent<GraphUpdateScene>().penaltyDelta = 100000;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "ConveyorBelt":
				danger2.GetComponent<GraphUpdateScene>().penaltyDelta = 100000;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "FireSpewer":
				danger2.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "SawBlade":
				danger2.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			case "Tracks":
				danger2.GetComponent<GraphUpdateScene>().penaltyDelta = 2000;
				base.StartCoroutine(this.UpdateDangerAfterLoad(danger2));
				break;
			}
			if (!this.gc.loadComplete && danger2 == null)
			{
				Debug.LogError(string.Concat(new object[] { "Returning Null Danger 1: ", playfieldObject, " - ", playfieldObject.hasDanger, " - ", playfieldObject.danger }));
			}
			return danger2;
		}
		if (playfieldObject.danger.dangerSizeCode != dangerSizeType.Spooked && playfieldObject.danger.dangerSizeCode != dangerSizeType.AnnoyedAgent && playfieldObject.danger.dangerTypeCode != dangerStatus.MajorMinor)
		{
			if (dangerType == "Minor" || dangerType == "ReallyMinor")
			{
				if (dangerType == "Minor")
				{
					playfieldObject.danger.timer = 7f;
				}
				else if (dangerType == "ReallyMinor" && playfieldObject.danger.timer < 3f)
				{
					playfieldObject.danger.timer = 3f;
				}
				if (dangerSize != playfieldObject.danger.dangerSize && dangerSize == "Huge")
				{
					playfieldObject.danger.dangerRadius = 6f;
					CircleCollider2D component = playfieldObject.danger.GetComponent<CircleCollider2D>();
					if (component != null)
					{
						component.radius = 6f;
					}
					playfieldObject.danger.dangerSize = "Huge";
					playfieldObject.danger.dangerSizeCode = dangerSizeType.Huge;
				}
				if (dangerType != playfieldObject.danger.dangerType && dangerType == "Minor")
				{
					playfieldObject.danger.dangerType = "Minor";
					playfieldObject.danger.dangerTypeCode = dangerStatus.Minor;
				}
				Collider2D component2 = playfieldObject.danger.GetComponent<Collider2D>();
				if (component2 != null)
				{
					component2.enabled = false;
				}
				if (!this.gc.dangerListNoCollider.Contains(playfieldObject.danger))
				{
					this.gc.dangerListNoCollider.Add(playfieldObject.danger);
				}
			}
			if (!this.gc.loadComplete)
			{
				Debug.LogError(string.Concat(new object[] { "Returning Null Danger 2: ", playfieldObject, " - ", playfieldObject.hasDanger, " - ", playfieldObject.danger }));
			}
			return null;
		}
		if (!this.gc.loadComplete)
		{
			Debug.LogError(string.Concat(new object[] { "Returning Null Danger 3: ", playfieldObject, " - ", playfieldObject.hasDanger, " - ", playfieldObject.danger }));
		}
		return null;
	}

	public IEnumerator UpdateDangerAfterLoad(Danger danger)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		yield return null;
		if (danger != null)
		{
			GraphUpdateScene component = danger.GetComponent<GraphUpdateScene>();
			if (component != null)
			{
				component.Apply();
			}
		}
		yield break;
	}

	public void SpawnPathingHelperTile(Vector3 spawnPosition)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.pathingHelperTilePrefab, spawnPosition, Quaternion.Euler(0f, 0f, 0f), this.gc.dangersNest.transform);
		this.pathingHelpers.Add(gameObject);
		if (this.pathingHelpers.Count >= 50)
		{
			for (int i = 0; i < this.pathingHelpers.Count; i++)
			{
				this.pathingHelpers[i].GetComponent<GraphUpdateScene>().Apply();
			}
			this.pathingHelpers.Clear();
		}
	}

	public LightReal SpawnLightReal(Vector3 lightPos, PlayfieldObject playfieldObject, int lightRange)
	{
		Vector3 vector = new Vector3(lightPos.x, lightPos.y, -0.5f);
		GameObject gameObject = this.lightRealPrefab;
		bool flag = false;
		if (playfieldObject != null && playfieldObject.objectName == "LightObject")
		{
			gameObject = this.lightReal2Prefab;
			flag = true;
		}
		GameObject gameObject2;
		if (this.gc.streamingWorld)
		{
			if (!flag)
			{
				if (this.gc.streamingWorldController.lightRealIterator >= this.gc.streamingWorldController.lightRealCount)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
					this.gc.streamingWorldController.lightRealList.Add(gameObject2);
					this.gc.streamingWorldController.lightRealCount++;
				}
				this.gc.streamingWorldController.lightRealList[this.gc.streamingWorldController.lightRealIterator].SetActive(true);
				gameObject2 = this.gc.streamingWorldController.lightRealList[this.gc.streamingWorldController.lightRealIterator];
				if (gameObject2.transform.position != vector)
				{
					gameObject2.transform.position = vector;
				}
				this.gc.streamingWorldController.lightRealIterator++;
			}
			else
			{
				if (this.gc.streamingWorldController.lightReal2Iterator >= this.gc.streamingWorldController.lightReal2Count)
				{
					gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
					this.gc.streamingWorldController.lightReal2List.Add(gameObject2);
					this.gc.streamingWorldController.lightReal2Count++;
				}
				this.gc.streamingWorldController.lightReal2List[this.gc.streamingWorldController.lightReal2Iterator].SetActive(true);
				gameObject2 = this.gc.streamingWorldController.lightReal2List[this.gc.streamingWorldController.lightReal2Iterator];
				if (gameObject2.transform.position != vector)
				{
					gameObject2.transform.position = vector;
				}
				this.gc.streamingWorldController.lightReal2Iterator++;
			}
		}
		else
		{
			gameObject2 = global::UnityEngine.Object.Instantiate<GameObject>(gameObject, vector, Quaternion.Euler(0f, 0f, 0f));
		}
		LightReal component = gameObject2.GetComponent<LightReal>();
		if (playfieldObject != null)
		{
			if (playfieldObject.playfieldObjectType == "Agent")
			{
				component.tr.SetParent(playfieldObject.tr.GetChild(0).transform.Find("AgentSprite").transform);
			}
			else
			{
				component.tr.SetParent(playfieldObject.tr);
			}
			playfieldObject.lightReal = component;
			component.startingChunk = playfieldObject.startingChunk;
			if (playfieldObject.objectName == "LightObject")
			{
				LightObject lightObject = (LightObject)playfieldObject;
				this.SetLightRealDetails(component, lightObject.gameObject, lightObject.startingChunk, lightObject.startingChunkReal, lightObject.lightSize, lightObject.lightSizeMedX, lightObject.lightSizeMedY, lightObject.lightColor);
			}
			if (playfieldObject.lightAlpha != 0)
			{
				component.fancyLight.Color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, playfieldObject.lightAlpha);
			}
		}
		component.lightRange = lightRange;
		if (this.gc.streamingWorld)
		{
			component.StartLight();
		}
		return component;
	}

	public LightTemp SpawnLightTemp(Vector3 lightPos, PlayfieldObject playfieldObject, string lightType)
	{
		if (this.gc.lightingType != "None")
		{
			Vector3 vector = new Vector3(lightPos.x, lightPos.y, -0.5f);
			LightTemp lightTemp;
			if (lightType == "Explosion" || lightType.Contains("Bullet") || lightType == "GunFlash" || lightType == "Lamp" || lightType == "Fire" || lightType == "PowerSap")
			{
				lightTemp = this.lightTemp2Prefab.Spawn(vector);
			}
			else
			{
				lightTemp = this.lightTempPrefab.Spawn(vector);
			}
			lightTemp.FakeSetActive();
			lightTemp.lightType = lightType;
			if (playfieldObject != null)
			{
				if (lightType == "Item")
				{
					lightTemp.tr.SetParent(playfieldObject.tr.Find("ItemImage").transform.Find("RealImage").transform);
				}
				else
				{
					lightTemp.tr.SetParent(playfieldObject.tr);
				}
				playfieldObject.lightTemp = lightTemp;
			}
			else
			{
				lightTemp.tr.parent = this.lightTransform;
			}
			lightTemp.SetupLight();
			return lightTemp;
		}
		return null;
	}

	public void SetLightRealDetails(LightReal lightReal, GameObject lightRealInstance, int startingChunk, Chunk myChunk, int lightSize, int lightSizeMedX, int lightSizeMedY, string lightRealName)
	{
		lightRealInstance.name = string.Concat(new object[] { lightRealName, " (", lightReal.lightRealID, ")" });
		lightReal.startingChunk = startingChunk;
		lightReal.startingChunkReal = myChunk;
		this.gc.lightRealsAmbientList.Add(lightReal);
		lightReal.curPosition = lightReal.transform.position;
		lightReal.curPosX = lightReal.curPosition.x;
		lightReal.curPosY = lightReal.curPosition.y;
		if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			LightSprite componentInChildren = lightReal.GetComponentInChildren<LightSprite>();
			if (lightSize == 0)
			{
				lightSize = 2;
			}
			lightReal.lightSize = lightSize;
			lightReal.lightSizeMedX = lightSizeMedX;
			lightReal.lightSizeMedY = lightSizeMedY;
			Color lightColor = this.GetLightColor(lightRealName);
			lightReal.lightReal2Color = lightColor;
			if (lightRealName == "FarmLight")
			{
				lightReal.fancyLight.Sprite = lightReal.pointLightSpecial;
			}
		}
	}

	public Color GetLightColor(string lightRealName)
	{
		LightReal lightReal = new LightReal();
		switch (lightRealName)
		{
		case "DefaultLight":
			lightReal.lightReal2Color = this.defaultColor;
			break;
		case "RedLight":
			lightReal.lightReal2Color = this.redColor;
			break;
		case "WhiteLight":
			lightReal.lightReal2Color = this.whiteColor;
			break;
		case "PinkLight":
			lightReal.lightReal2Color = this.pinkColor;
			break;
		case "PinkWhiteLight":
			lightReal.lightReal2Color = this.pinkWhiteColor;
			break;
		case "BlueLight":
			lightReal.lightReal2Color = this.blueColor;
			break;
		case "PurpleLight":
			lightReal.lightReal2Color = this.purpleColor;
			break;
		case "CyanLight":
			lightReal.lightReal2Color = this.cyanColor;
			break;
		case "GreenLight":
			lightReal.lightReal2Color = this.greenColor;
			break;
		case "CyanGreenLight":
			lightReal.lightReal2Color = this.cyanGreenColor;
			break;
		case "LabLight":
			lightReal.lightReal2Color = this.labColor;
			break;
		case "HomeLight":
			if (this.gc.levelTheme == 4)
			{
				lightReal.lightReal2Color = this.homeColorUptown;
			}
			else if (this.gc.levelTheme == 5)
			{
				lightReal.lightReal2Color = this.homeColorMayorVillage;
			}
			else
			{
				lightReal.lightReal2Color = this.homeColor;
			}
			break;
		case "KitchenLight":
			lightReal.lightReal2Color = this.whiteColor;
			break;
		case "OfficeLight":
			lightReal.lightReal2Color = this.whiteColor;
			break;
		case "HospitalLight":
			if (this.gc.levelTheme == 5)
			{
				lightReal.lightReal2Color = this.homeColorMayorVillage;
			}
			else
			{
				lightReal.lightReal2Color = this.whiteColor;
			}
			break;
		case "BankLight":
			lightReal.lightReal2Color = this.whiteColor;
			break;
		case "GraveyardLight":
			lightReal.lightReal2Color = this.cyanColor;
			break;
		case "FarmLight":
			lightReal.lightReal2Color = this.homeColor;
			break;
		case "PoolLight":
			if (this.gc.levelTheme == 5)
			{
				lightReal.lightReal2Color = this.poolColorLighter;
			}
			else
			{
				lightReal.lightReal2Color = this.poolColor;
			}
			break;
		case "ZooLight":
			lightReal.lightReal2Color = this.zooColor;
			break;
		case "PrivateClubLight":
			lightReal.lightReal2Color = this.privateClubColor;
			break;
		case "LightBlueLight":
			if (this.gc.levelTheme == 5)
			{
				lightReal.lightReal2Color = this.lightBlueColorMayorVillage;
			}
			else
			{
				lightReal.lightReal2Color = this.lightBlueColor;
			}
			break;
		case "FireStationLight":
			lightReal.lightReal2Color = this.fireStationColor;
			break;
		case "ArenaRingLight":
			lightReal.lightReal2Color = this.arenaRingColor;
			break;
		case "LakeLight":
			lightReal.lightReal2Color = this.lakeColor;
			break;
		case "MallLight":
			lightReal.lightReal2Color = this.mallColor;
			break;
		case "TVStationLight":
			lightReal.lightReal2Color = this.mallColor;
			break;
		}
		return lightReal.lightReal2Color;
	}

	public void SetLightRange(Light myLight, int lightRange, bool fancyLight)
	{
		if (lightRange != 0)
		{
			if (lightRange == 1)
			{
				myLight.range = 10f;
			}
		}
		else
		{
			myLight.range = 5f;
		}
	}

	public GameObject SpawnParticleEffect(string effectType, Vector3 particleEffectPos, float angle)
	{
		return this.SpawnParticleEffect(effectType, particleEffectPos, angle, null);
	}

	public GameObject SpawnParticleEffect(string effectType, Vector3 particleEffectPos, float angle, Transform myParent)
	{
		GameObject gameObject = null;
		bool flag = false;
		string text = string.Empty;
		float num = 0f;
		switch (effectType)
		{
		case "AirParticles":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleAirParticlesPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "BloodExplosion":
			if (this.gc.bloodEnabled)
			{
				Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
				gameObject = this.particleBloodExplosionPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			}
			break;
		case "BloodExplosionGhost":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBloodExplosionGhostPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "BloodHit":
			if (this.gc.bloodEnabled)
			{
				Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
				gameObject = this.particleBloodHitPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			}
			break;
		case "BloodHitMed":
			if (this.gc.bloodEnabled)
			{
				Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
				gameObject = this.particleBloodHitMedPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			}
			break;
		case "BloodHitLarge":
			if (this.gc.bloodEnabled)
			{
				Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
				gameObject = this.particleBloodHitLargePrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			}
			break;
		case "BloodHitYellow":
			if (this.gc.bloodEnabled)
			{
				Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
				gameObject = this.particleBloodHitYellowPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			}
			break;
		case "BloodHitYellowMed":
			if (this.gc.bloodEnabled)
			{
				Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
				gameObject = this.particleBloodHitYellowMedPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			}
			break;
		case "BloodHitYellowLarge":
			if (this.gc.bloodEnabled)
			{
				Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
				gameObject = this.particleBloodHitYellowLargePrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			}
			break;
		case "BloodTrail":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBloodTrailPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHit":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHitTranquilizer":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitTranquilizerPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHitTaser":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitTaserPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHitShrinkRay":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitShrinkRayPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHitFreezeRay":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitFreezeRayPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHitLaser":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitLaserPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHitZombieSpit":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitZombieSpitPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletHitMindControl":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletHitMindControlPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "BulletTrail":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailTranquilizer":
		{
			Debug.LogError("TRANQ");
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailTranquilizerPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailTaser":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailTaserPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailShrinkRay":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailShrinkRayPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailFreezeRay":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailFreezeRayPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailLaser":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailLaserPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailZombieSpit":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailZombieSpitPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailMindControl":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailMindControlPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailGhostBlaster":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailGhostBlasterPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "BulletTrailClear":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleBulletTrailClearPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			flag = true;
			text = "BulletTrail";
			break;
		}
		case "Electrocution":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleElectrocutionPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "Explosion":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionBig":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionBigPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionHuge":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionHugePrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionRidiculous":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionRidiculousPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionEMP":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionEMPPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionDizzy":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionDizzyPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionWarp":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionWarpPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionPowerSap":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionPowerSapPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionStomp":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionStompPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ExplosionMindControl":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleExplosionMindControlPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "Fire":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleFirePrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "FireBarrel":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleFireBarrelPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "FireExtinguisher":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleFireExtinguisherPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "Flamethrower":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleFlamethrowerPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "Gas":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleGasPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "LeafBlower":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleLeafBlowerPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ResearchGun":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleResearchGunPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "MeleeTrail":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleMeleeTrailPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, angle));
			break;
		}
		case "MusicNotes":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleMusicNotesPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ObjectDestroyed":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleObjectDestroyedPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "ObjectDestroyedSmoke":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleObjectDestroyedSmokePrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SecurityCamBeam":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSecurityCamBeamPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SecurityCamBeam2":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSecurityCamBeam2Prefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SecurityCamBeam3":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSecurityCamBeam3Prefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SecurityCamBeam4":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSecurityCamBeam4Prefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SecurityCamBeam5":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSecurityCamBeam5Prefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SecurityCamBeam6":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSecurityCamBeam6Prefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SlimeExplosion":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSlimeExplosionPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "OozeExplosion":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleOozeExplosionPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "WaterSpray":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleWaterSprayPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "WaterExplosion":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleWaterExplosionPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "Smoke":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSmokePrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "SmokePuffs":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSmokePuffsPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "Hack":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleHackPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "Hack2":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleHack2Prefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "Spawn":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleSpawnPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		case "WallDestroyed":
		{
			Vector3 vector = new Vector3(particleEffectPos.x, particleEffectPos.y, num);
			gameObject = this.particleWallDestroyedPrefab.Spawn(vector, Quaternion.Euler(0f, 0f, 0f));
			break;
		}
		}
		if (gameObject != null)
		{
			this.gc.particleEffectsList.Add(gameObject.GetComponent<ParticleEffect>());
			if (myParent == null)
			{
				gameObject.transform.parent = this.particleEffectTransform;
			}
			else
			{
				ParticleEffect component = gameObject.GetComponent<ParticleEffect>();
				component.hasParent = true;
				gameObject.transform.parent = myParent;
			}
			gameObject.transform.localScale = Vector3.one;
			if (flag)
			{
				gameObject.name = text;
			}
			if (this.gc.scaledDown)
			{
				gameObject.transform.localScale = new Vector3(0.666f, 0.666f, 1f);
			}
		}
		return gameObject;
	}

	public UIAnim SpawnUIAnim(string animType, Vector3 animPos, Sprite mySprite, MainGUI myMainGUI)
	{
		Vector3 vector = new Vector3(animPos.x, animPos.y, 1f);
		UIAnim uianim = this.uiAnimPrefab.Spawn(vector);
		if (!uianim.hasSetParent)
		{
			uianim.tr.SetParent(this.UIAnimTransform);
			uianim.hasSetParent = true;
		}
		if (animType != null)
		{
			if (!(animType == "UseItem"))
			{
				if (animType == "EquipItem")
				{
					uianim.image.sprite = null;
					uianim.animator.speed = 5f;
				}
			}
			else
			{
				uianim.image.sprite = mySprite;
				uianim.animator.speed = 4f;
			}
		}
		uianim.animator.Play(animType);
		return uianim;
	}

	public bool PositionOnCamera(Vector2 pos)
	{
		if ((!this.gc.coopMode && !this.gc.fourPlayerMode) || this.gc.splitScreen)
		{
			float num = 13f;
			float num2 = 8f;
			Vector2 vector = this.gc.playerAgent.agentCamera.curPosition;
			if (vector.x > pos.x - num && vector.x < pos.x + num && vector.y > pos.y - num2 && vector.y < pos.y + num2)
			{
				return true;
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				vector = this.gc.playerAgent2.agentCamera.curPosition;
				if (vector.x > pos.x - num && vector.x < pos.x + num && vector.y > pos.y - num2 && vector.y < pos.y + num2)
				{
					return true;
				}
				if (this.gc.fourPlayerMode)
				{
					vector = this.gc.playerAgent3.agentCamera.curPosition;
					if (vector.x > pos.x - num && vector.x < pos.x + num && vector.y > pos.y - num2 && vector.y < pos.y + num2)
					{
						return true;
					}
					if (!this.gc.sessionDataBig.threePlayer)
					{
						vector = this.gc.playerAgent4.agentCamera.curPosition;
						if (vector.x > pos.x - num && vector.x < pos.x + num && vector.y > pos.y - num2 && vector.y < pos.y + num2)
						{
							return true;
						}
					}
				}
			}
		}
		else
		{
			Vector2 vector2 = this.gc.playerAgent.agentCamera.originalCamera.WorldToViewportPoint(pos);
			if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
			{
				return true;
			}
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				vector2 = this.gc.playerAgent2.agentCamera.originalCamera.WorldToViewportPoint(pos);
				if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
				{
					return true;
				}
				if (this.gc.fourPlayerMode)
				{
					vector2 = this.gc.playerAgent3.agentCamera.originalCamera.WorldToViewportPoint(pos);
					if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
					{
						return true;
					}
					if (!this.gc.sessionDataBig.threePlayer)
					{
						vector2 = this.gc.playerAgent4.agentCamera.originalCamera.WorldToViewportPoint(pos);
						if (vector2.x > -0.1f && vector2.x < 1.1f && vector2.y > -0.1f && vector2.y < 1.1f)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText)
	{
		return this.SpawnStatusText(myPlayfieldObject, textType, myText, string.Empty, NetworkInstanceId.Invalid, string.Empty, string.Empty);
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText, string extraText1, string extraText2)
	{
		return this.SpawnStatusText(myPlayfieldObject, textType, myText, string.Empty, NetworkInstanceId.Invalid, extraText1, extraText2);
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText, string textDB)
	{
		return this.SpawnStatusText(myPlayfieldObject, textType, myText, textDB, NetworkInstanceId.Invalid, string.Empty, string.Empty);
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText, string textDB, string extraText1, string extraText2)
	{
		return this.SpawnStatusText(myPlayfieldObject, textType, myText, textDB, NetworkInstanceId.Invalid, extraText1, extraText2);
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText, NetworkInstanceId cameFromClient)
	{
		return this.SpawnStatusText(myPlayfieldObject, textType, myText, string.Empty, cameFromClient, string.Empty, string.Empty);
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText, NetworkInstanceId cameFromClient, string extraText1, string extraText2)
	{
		return this.SpawnStatusText(myPlayfieldObject, textType, myText, string.Empty, cameFromClient, extraText1, extraText2);
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText, string textDB, NetworkInstanceId cameFromClient)
	{
		return this.SpawnStatusText(myPlayfieldObject, textType, myText, textDB, cameFromClient, string.Empty, string.Empty);
	}

	public StatusText SpawnStatusText(PlayfieldObject myPlayfieldObject, string textType, string myText, string textDB, NetworkInstanceId cameFromClient, string extraText1, string extraText2)
	{
		if (!this.gc.loadComplete)
		{
			return null;
		}
		StatusText statusText = null;
		bool flag = true;
		bool flag2 = false;
		string text = myText;
		switch (extraText1)
		{
		case "ItemPickUp":
			myText = this.gc.nameDB.GetName(myText, "Item");
			if (extraText2 != string.Empty)
			{
				myText = myText + " (" + extraText2 + ")";
			}
			goto IL_044A;
		case "ItemPickUpSyringe":
			myText = this.gc.nameDB.GetName(textDB, "Item");
			myText += this.gc.mainGUI.invInterface.AddSyringeStatusText(text);
			if (extraText2 != string.Empty)
			{
				myText = myText + " (" + extraText2 + ")";
			}
			goto IL_044A;
		case "ItemPickUpCocktailIdentified":
			myText = this.gc.nameDB.GetName(textDB, "Item");
			myText = myText + " (" + this.gc.nameDB.GetName(text, "StatusEffect") + ")";
			if (extraText2 != string.Empty)
			{
				myText = myText + " (" + extraText2 + ")";
			}
			goto IL_044A;
		case "ItemPickUpCocktailUnidentified":
			myText = this.gc.nameDB.GetName(textDB, "Item");
			myText += " (????)";
			if (extraText2 != string.Empty)
			{
				myText = myText + " (" + extraText2 + ")";
			}
			goto IL_044A;
		case "ItemPickUpKey":
			myText = this.gc.nameDB.GetName(textDB, "Item");
			myText = myText + " (" + this.gc.nameDB.GetName(text, "Object") + ")";
			if (myText.Contains("E_"))
			{
				myText = this.gc.nameDB.GetName(textDB, "Item");
			}
			if (extraText2 != string.Empty && extraText2 != "None")
			{
				myText = myText + " (" + extraText2 + ")";
			}
			goto IL_044A;
		case "AddMoreTime":
			myText = this.gc.nameDB.GetName("Time", "Interface") + " +" + myText;
			goto IL_044A;
		case "Add2Nuggets":
			myText = "+2 " + this.gc.nameDB.GetName("Nuggets", "Item");
			goto IL_044A;
		case "Add3Nuggets":
			myText = "+3 " + this.gc.nameDB.GetName("Nuggets", "Item");
			goto IL_044A;
		case "BuffSpecial":
			myText = this.gc.nameDB.GetName(myText, "Interface") + " +1";
			goto IL_044A;
		case "SkillPointsUp":
			myText = this.gc.nameDB.GetName(myText, "Interface");
			myText = myText + " +" + extraText2;
			goto IL_044A;
		case "SkillPointsDown":
			myText = this.gc.nameDB.GetName(myText, "Interface");
			myText = myText + " " + extraText2;
			goto IL_044A;
		}
		if (textDB != string.Empty)
		{
			myText = this.gc.nameDB.GetName(myText, textDB);
		}
		IL_044A:
		if ((myPlayfieldObject.isAgent || myPlayfieldObject.isItem || myPlayfieldObject.isObjectReal) && !myPlayfieldObject.onCamera)
		{
			flag = false;
		}
		else if (!this.PositionOnCamera(myPlayfieldObject.curPosition))
		{
			flag = false;
		}
		else if (this.gc.damageNumbersDisabled && (textType == "PlayerHealthDown" || textType == "PlayerHealthDownCrit" || textType == "NPCHealthDown" || textType == "NPCHealthDownCrit" || textType == "HealthUp" || textType == "HealthUpSlow" || textType == "HealthUpSlower"))
		{
			flag = false;
		}
		if (flag)
		{
			Vector3 vector = new Vector3(myPlayfieldObject.tr.position.x, myPlayfieldObject.tr.position.y + 0.36f * (float)(myPlayfieldObject.hasStatusText + 1), -7f);
			statusText = this.statusTextPrefab.Spawn(vector);
			statusText.FakeSetActive();
			if (!statusText.hasSetParent)
			{
				statusText.tr.SetParent(this.gc.worldSpaceGUI.statusEffectTextNest.transform);
				statusText.hasSetParent = true;
			}
			statusText.myText.text = myText;
			statusText.playfieldObject = myPlayfieldObject;
			statusText.tr.localScale = Vector3.one;
			statusText.animator.speed = 0.75f;
			switch (textType)
			{
			case "ItemPickup":
				statusText.myText.color = Color.white;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "ItemPickupSlow":
				statusText.myText.color = Color.white;
				statusText.animator.Play("StatusTextRiseSlow", -1, 0f);
				break;
			case "ItemPickupSlower":
				statusText.myText.color = Color.white;
				statusText.animator.Play("StatusTextRiseSlower", -1, 0f);
				break;
			case "BigQuestCompleted":
				statusText.myText.color = new Color32(126, byte.MaxValue, 135, byte.MaxValue);
				statusText.animator.Play("StatusTextRiseSlow", -1, 0f);
				statusText.myText.text = "+ " + myText;
				break;
			case "BigQuestCompletedSlower":
				statusText.myText.color = new Color32(126, byte.MaxValue, 135, byte.MaxValue);
				statusText.animator.Play("StatusTextRiseSlower", -1, 0f);
				statusText.myText.text = "+ " + myText;
				break;
			case "BigQuestFailed":
				statusText.myText.color = new Color32(byte.MaxValue, 86, 86, byte.MaxValue);
				statusText.animator.Play("StatusTextRiseSlow", -1, 0f);
				statusText.myText.text = "- " + myText;
				break;
			case "BigQuestFailedSlower":
				statusText.myText.color = new Color32(byte.MaxValue, 86, 86, byte.MaxValue);
				statusText.animator.Play("StatusTextRiseSlower", -1, 0f);
				statusText.myText.text = "- " + myText;
				break;
			case "Canceled":
				statusText.myText.color = Color.red;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "PlayerHealthDown":
				statusText.myText.color = Color.red;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "PlayerHealthDownCrit":
				statusText.myText.color = Color.red;
				statusText.animator.Play("StatusTextRiseCrit", -1, 0f);
				break;
			case "Countdown":
				statusText.myText.color = Color.yellow;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "NPCHealthDown":
				statusText.myText.color = Color.yellow;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "NPCHealthDownCrit":
				statusText.myText.color = Color.yellow;
				statusText.animator.Play("StatusTextRiseCrit", -1, 0f);
				break;
			case "HealthUp":
				statusText.myText.color = Color.green;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "HealthUpSlow":
				statusText.myText.color = Color.green;
				statusText.animator.Play("StatusTextRiseSlow", -1, 0f);
				break;
			case "HealthUpSlower":
				statusText.myText.color = Color.green;
				statusText.animator.Play("StatusTextRiseSlower", -1, 0f);
				break;
			case "Buff":
				statusText.myText.color = Color.cyan;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "PrivateBuff":
				statusText.myText.color = Color.cyan;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				flag2 = true;
				break;
			case "BuffSend":
				statusText.myText.color = Color.cyan;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				break;
			case "Debuff":
				statusText.myText.color = Color.magenta;
				statusText.animator.Play("StatusTextRise", -1, 0f);
				statusText.myText.text = "- " + myText;
				break;
			case "BuffSpecial":
				statusText.myText.color = Color.cyan;
				statusText.animator.Play("StatusTextRiseSlower", -1, 0f);
				break;
			case "OutOfArmor":
				statusText.myText.color = new Color32(byte.MaxValue, 132, 0, byte.MaxValue);
				statusText.animator.Play("StatusTextRise", -1, 0f);
				statusText.myText.text = "- " + myText;
				break;
			case "OutOfAmmo":
				statusText.myText.color = new Color32(byte.MaxValue, 132, 0, byte.MaxValue);
				statusText.animator.Play("StatusTextRise", -1, 0f);
				statusText.myText.text = "- " + myText;
				break;
			case "UseItem":
				statusText.myText.color = new Color32(byte.MaxValue, 132, 0, byte.MaxValue);
				statusText.animator.Play("StatusTextRise", -1, 0f);
				statusText.myText.text = "- " + myText;
				break;
			case "LevelUp":
				statusText.myText.color = new Color32(byte.MaxValue, 241, 129, byte.MaxValue);
				statusText.animator.Play("StatusTextRiseCritSlower", -1, 0f);
				break;
			case "SkillPointsUp":
				statusText.myText.color = new Color32(byte.MaxValue, 241, 129, byte.MaxValue);
				if (!this.gc.finishedLevel)
				{
					statusText.animator.Play("StatusTextRiseSlow", -1, 0f);
				}
				else
				{
					statusText.animator.Play("StatusTextRiseSlower", -1, 0f);
				}
				break;
			case "SkillPointsDown":
				statusText.myText.color = Color.red;
				statusText.animator.Play("StatusTextRiseSlow", -1, 0f);
				break;
			}
			myPlayfieldObject.hasStatusText++;
			statusText.textOffset = myPlayfieldObject.hasStatusText;
			base.StartCoroutine(this.StatusTextSpawned(myPlayfieldObject));
			this.gc.statusTextList.Add(statusText);
		}
		if (this.gc.multiplayerMode && !flag2)
		{
			if (this.gc.serverPlayer)
			{
				if (myPlayfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent = (Agent)myPlayfieldObject;
					if (textType == "PlayerHealthDown")
					{
						textType = "NPCHealthDown";
					}
					if (textType == "PlayerHealthDownCrit")
					{
						textType = "NPCHealthDownCrit";
					}
					Debug.Log(string.Concat(new object[]
					{
						"Server SpawnStatusText ", textType, " - ", text, " - ", textDB, " - ", cameFromClient, " - ", agent,
						" - ", extraText1, " - ", extraText2
					}));
					agent.objectMultPlayfield.CallRpcSpawnStatusText(textType, text, textDB, cameFromClient, extraText1, extraText2);
				}
				else
				{
					Debug.Log(string.Concat(new object[]
					{
						"Server SpawnStatusText ", textType, " - ", text, " - ", textDB, " - ", cameFromClient, " - ", myPlayfieldObject,
						" - ", extraText1, " - ", extraText2
					}));
					myPlayfieldObject.objectMultPlayfield.CallRpcSpawnStatusText(textType, text, textDB, cameFromClient, extraText1, extraText2);
				}
			}
			else if (textType == "BuffSend" || textType == "BuffSpecial" || textType == "LevelUp")
			{
				myPlayfieldObject.objectMultPlayfield.SpawnStatusText(textType, text, textDB, myPlayfieldObject.objectNetID, extraText1, extraText2);
			}
		}
		return statusText;
	}

	public IEnumerator StatusTextSpawned(PlayfieldObject myPlayfieldObject)
	{
		yield return null;
		myPlayfieldObject.hasStatusText = 0;
		yield break;
	}

	public TalkText SpawnTalkText(PlayfieldObject myPlayfieldObject, string myText)
	{
		return this.SpawnTalkText(myPlayfieldObject, myText, false);
	}

	public TalkText SpawnTalkText(PlayfieldObject myPlayfieldObject, string myText, bool important)
	{
		if (myPlayfieldObject.talkText != null)
		{
			if (myPlayfieldObject.talkText.importantText && !important)
			{
				return null;
			}
			if (myText != string.Empty)
			{
				myPlayfieldObject.talkText.myText.text = myText;
				myPlayfieldObject.talkText.justSpawnedNewText = true;
				if (this.gc.cinematic)
				{
					myPlayfieldObject.talkText.textTimer = 5f;
				}
				else
				{
					myPlayfieldObject.talkText.textTimer = 3f;
				}
				myPlayfieldObject.talkText.isActive = true;
				myPlayfieldObject.talkText.importantText = important;
				return myPlayfieldObject.talkText;
			}
			myPlayfieldObject.talkText.textTimer = 0.0001f;
			return null;
		}
		else
		{
			if (myText != string.Empty)
			{
				Vector3 vector = new Vector3(0f, 0f, 0f);
				TalkText talkText = this.talkTextPrefab.Spawn(vector);
				if (!talkText.hasSetParent)
				{
					talkText.tr.SetParent(this.gc.worldSpaceGUI.talkTextNest.transform);
					talkText.hasSetParent = true;
					talkText.canvas.enabled = true;
					talkText.isActive = true;
					talkText.fakeActive = true;
					talkText.setTalkTextTime = false;
					if (this.gc.cinematic)
					{
						talkText.textTimer = 5f;
					}
					else
					{
						talkText.textTimer = 3f;
					}
				}
				talkText.myText.text = myText;
				talkText.justSpawnedNewText = true;
				talkText.playfieldObject = myPlayfieldObject;
				talkText.importantText = important;
				myPlayfieldObject.talkText = talkText;
				myPlayfieldObject.hasTalkText = true;
				return talkText;
			}
			return null;
		}
	}

	public void SpawnAllObjectInfo(Agent myAgent)
	{
		List<Agent> activeBrainAgentList = this.gc.activeBrainAgentList;
		for (int i = 0; i < activeBrainAgentList.Count; i++)
		{
			Agent agent = activeBrainAgentList[i];
			if (!agent.dead && (agent.isPlayer == 0 || (this.gc.multiplayerMode && agent.isPlayer != 1)) && agent.objectInfo[myAgent.isPlayer - 1] == null && !agent.objectAgent && ((!agent.invisible && !agent.rogueVisionInvisible) || agent.isPlayer != 0))
			{
				if (this.gc.coopMode && !this.gc.splitScreen)
				{
					if (agent.onCamera)
					{
						try
						{
							this.gc.spawnerMain.SpawnObjectInfo(agent, myAgent);
						}
						catch
						{
							Debug.LogError(string.Concat(new object[] { "Error in SpawnObjectInfo: ", agent, " - ", myAgent }));
						}
					}
				}
				else if (this.gc.fourPlayerMode && !this.gc.splitScreen)
				{
					if (agent.onCamera)
					{
						try
						{
							this.gc.spawnerMain.SpawnObjectInfo(agent, myAgent);
						}
						catch
						{
							Debug.LogError(string.Concat(new object[] { "Error in SpawnObjectInfo2: ", agent, " - ", myAgent }));
						}
					}
				}
				else if (agent.onCamera)
				{
					try
					{
						this.gc.spawnerMain.SpawnObjectInfo(agent, myAgent);
					}
					catch
					{
						Debug.LogError(string.Concat(new object[] { "Error in SpawnObjectInfo3: ", agent, " - ", myAgent }));
					}
				}
			}
		}
	}

	public void RemoveAllObjectInfo(Agent myAgent)
	{
		for (int i = 0; i < this.gc.objectInfoList.Count; i++)
		{
			if (this.gc.objectInfoList[i].myAgent == myAgent)
			{
				this.gc.objectInfoList[i].isActive = false;
			}
		}
	}

	public ObjectInfo SpawnObjectInfo(PlayfieldObject myPlayfieldObject, Agent myAgent)
	{
		Vector3 vector = new Vector3(0f, 0f, 0f);
		ObjectInfo objectInfo = this.objectInfoPrefab.Spawn(vector);
		if (myAgent.isPlayer == 1)
		{
			if (objectInfo.currentlyOnPlayer != 1 || !objectInfo.hasSetParent)
			{
				objectInfo.currentlyOnPlayer = 1;
				objectInfo.transform.SetParent(this.gc.objectInfoNestP1.transform);
				objectInfo.gameObject.layer = this.gc.objectInfoNestP1.layer;
				objectInfo.hasSetParent = true;
				objectInfo.canvas.enabled = true;
				objectInfo.isActive = true;
				objectInfo.fakeActive = true;
			}
		}
		else if (myAgent.isPlayer == 2)
		{
			if (objectInfo.currentlyOnPlayer != 2 || !objectInfo.hasSetParent)
			{
				objectInfo.currentlyOnPlayer = 2;
				objectInfo.transform.SetParent(this.gc.objectInfoNestP2.transform);
				objectInfo.gameObject.layer = this.gc.objectInfoNestP2.layer;
				objectInfo.hasSetParent = true;
				objectInfo.canvas.enabled = true;
				objectInfo.isActive = true;
				objectInfo.fakeActive = true;
			}
		}
		else if (this.gc.fourPlayerMode)
		{
			if (myAgent.isPlayer == 3)
			{
				if (objectInfo.currentlyOnPlayer != 3 || !objectInfo.hasSetParent)
				{
					objectInfo.currentlyOnPlayer = 3;
					objectInfo.transform.SetParent(this.gc.objectInfoNestP3.transform);
					objectInfo.gameObject.layer = this.gc.objectInfoNestP3.layer;
					objectInfo.hasSetParent = true;
					objectInfo.canvas.enabled = true;
					objectInfo.isActive = true;
					objectInfo.fakeActive = true;
				}
			}
			else if (myAgent.isPlayer == 4 && (objectInfo.currentlyOnPlayer != 4 || !objectInfo.hasSetParent))
			{
				objectInfo.currentlyOnPlayer = 4;
				objectInfo.transform.SetParent(this.gc.objectInfoNestP4.transform);
				objectInfo.gameObject.layer = this.gc.objectInfoNestP4.layer;
				objectInfo.hasSetParent = true;
				objectInfo.canvas.enabled = true;
				objectInfo.isActive = true;
				objectInfo.fakeActive = true;
			}
		}
		objectInfo.playfieldObject = myPlayfieldObject;
		objectInfo.myAgent = myAgent;
		myPlayfieldObject.objectInfo[myAgent.isPlayer - 1] = objectInfo;
		myPlayfieldObject.showingObjectInfo = true;
		this.gc.objectInfoList.Add(objectInfo);
		if (myPlayfieldObject.playfieldObjectType == "Agent")
		{
			Agent agent = (Agent)myPlayfieldObject;
			if (this.gc.levelType == "Normal" && agent.agentHealthBar != null)
			{
				if (this.gc.splitScreen)
				{
					if (agent.AgentOnCameraQuick(myAgent))
					{
						agent.agentHealthBar.ChangeHealth(true, false);
					}
				}
				else
				{
					agent.agentHealthBar.ChangeHealth(true, false);
				}
			}
			objectInfo.otherAgent = agent;
			objectInfo.objectReal = null;
		}
		else
		{
			objectInfo.objectReal = (ObjectReal)myPlayfieldObject;
			objectInfo.otherAgent = null;
		}
		return objectInfo;
	}

	public StateIndicator SpawnStateIndicator(PlayfieldObject myPlayfieldObject, string myIndicator)
	{
		bool flag = true;
		if (myPlayfieldObject.stateIndicator != null)
		{
			if ((myPlayfieldObject.stateIndicator.curAnim == "Search" || myPlayfieldObject.stateIndicator.curAnim == "SearchStatic" || myPlayfieldObject.stateIndicator.curAnim == "StartBattle") && myIndicator == "Search")
			{
				flag = false;
			}
			if (myPlayfieldObject.stateIndicator.curAnim != string.Empty && myPlayfieldObject.stateIndicator.curAnim != "NoAnim" && (myIndicator == "DizzyStarsHigh" || myIndicator == "Electrocuted"))
			{
				flag = false;
			}
		}
		else if (myIndicator == string.Empty || myIndicator == "NoAnim")
		{
			flag = false;
		}
		if (flag && myPlayfieldObject.playfieldObjectType == "Agent")
		{
			Agent agent = (Agent)myPlayfieldObject;
			if (agent.invisible && agent.isPlayer == 0 && !agent.KnockedOut() && myIndicator != "NoAnim" && myIndicator != string.Empty && myIndicator != "Sleep")
			{
				flag = false;
			}
			if (myIndicator == "DizzyStarsHigh" && !agent.dizzy)
			{
				flag = false;
			}
			else if (myIndicator == "Electrocuted" && !agent.electrocuted)
			{
				flag = false;
			}
			else if (!agent.onCamera && !this.gc.multiplayerMode && (myIndicator == "StartBattle" || myIndicator == "Flee"))
			{
				flag = false;
			}
			bool flag2 = true;
			if (agent.dead && (myIndicator == "StartBattle" || myIndicator == "Flee" || myIndicator == "Search" || myIndicator == "SearchStatic" || myIndicator == "WerewolfAwareness" || myIndicator == "Electrocuted"))
			{
				flag = false;
				flag2 = false;
			}
			if (flag2 && myIndicator != null)
			{
				if (!(myIndicator == "StartBattle"))
				{
					if (myIndicator == "Search")
					{
						this.gc.audioHandler.Play(myPlayfieldObject, "AgentInvestigate");
					}
				}
				else
				{
					this.gc.audioHandler.Play(myPlayfieldObject, "AgentAlert");
				}
			}
		}
		if (flag)
		{
			Vector3 vector = new Vector3(myPlayfieldObject.tr.position.x, myPlayfieldObject.tr.position.y + 0.36f * (float)(myPlayfieldObject.hasStatusText + 1), -7f);
			StateIndicator stateIndicator = this.stateIndicatorPrefab.Spawn(vector);
			stateIndicator.DoEnable();
			if (!stateIndicator.hasSetParent)
			{
				stateIndicator.transform.SetParent(this.gc.worldSpaceGUI.stateIndicatorNest.transform);
				stateIndicator.hasSetParent = true;
			}
			stateIndicator.transform.localScale = new Vector3(1f, 1f, 1f);
			stateIndicator.SetupStateIndicator();
			stateIndicator.playfieldObject = myPlayfieldObject;
			if (myPlayfieldObject.stateIndicator != null)
			{
				myPlayfieldObject.stateIndicator.StateIndicatorOff();
			}
			myPlayfieldObject.stateIndicator = stateIndicator;
			stateIndicator.PlayAnim(myIndicator);
			return stateIndicator;
		}
		return null;
	}

	public Agent FindSourceAgent(PlayfieldObject sourceObject)
	{
		if (sourceObject != null)
		{
			if (sourceObject.CompareTag("Melee"))
			{
				Melee melee = (Melee)sourceObject;
				return melee.agent;
			}
			if (sourceObject.CompareTag("Bullet"))
			{
				Bullet bullet = (Bullet)sourceObject;
				return bullet.agent;
			}
			if (sourceObject.CompareTag("Item"))
			{
				Item item = (Item)sourceObject;
				return item.owner;
			}
			if (sourceObject.CompareTag("Explosion"))
			{
				Explosion explosion = (Explosion)sourceObject;
				return explosion.agent;
			}
			if (sourceObject.CompareTag("Fire"))
			{
				Fire fire = (Fire)sourceObject;
				return fire.agent;
			}
			if (sourceObject.CompareTag("Gas"))
			{
				Gas gas = (Gas)sourceObject;
				return gas.agent;
			}
			if (sourceObject.CompareTag("Agent"))
			{
				return (Agent)sourceObject;
			}
			if (sourceObject.CompareTag("BombFalling"))
			{
				return null;
			}
		}
		return null;
	}

	public void SetLighting(PlayfieldObject myObject)
	{
		if (this.gc.serverPlayer || !myObject.CompareTag("ObjectReal"))
		{
			this.SetLighting2(myObject);
		}
		else
		{
			base.StartCoroutine(this.WaitToSetLighting(myObject));
		}
	}

	private IEnumerator WaitToSetLighting(PlayfieldObject myObject)
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (myObject != null)
		{
			this.SetLighting2(myObject);
		}
		yield break;
	}

	public void SetLighting2(PlayfieldObject myObject)
	{
		if (myObject.CompareTag("ObjectReal"))
		{
			ObjectReal objectReal = (ObjectReal)myObject;
			try
			{
				if (!this.setObjectLightingMaterials)
				{
					this.normalObjectShaderMaterial = objectReal.spr.GetComponent<Renderer>().material;
					this.normalObjectShaderMaterial.shader = this.gc.normalShader;
					this.litObjectShaderMaterial = global::UnityEngine.Object.Instantiate<Material>(this.normalObjectShaderMaterial);
					this.litObjectShaderMaterial.shader = this.gc.litShader;
					this.setObjectLightingMaterials = true;
				}
				if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
				{
					if (!objectReal.noLight)
					{
						objectReal.spr.GetComponent<Renderer>().sharedMaterial = this.objectRealsMaterial;
						objectReal.defaultShader = this.gc.litShader;
						base.StartCoroutine(this.SetLightingLater(objectReal));
					}
					else
					{
						objectReal.spr.GetComponent<Renderer>().sharedMaterial = this.objectRealsMaterial;
						objectReal.defaultShader = this.gc.litShader;
					}
				}
				else
				{
					objectReal.spr.GetComponent<Renderer>().sharedMaterial = this.objectRealsMaterial;
					objectReal.defaultShader = this.gc.normalShader;
				}
			}
			catch
			{
			}
		}
		else if (myObject.CompareTag("Item") || myObject.CompareTag("Wreckage"))
		{
			Item item = (Item)myObject;
			if (!this.setItemLightingMaterials)
			{
				this.normalItemShaderMaterial = item.spriteTr.GetComponent<Renderer>().material;
				this.normalItemShaderMaterial.shader = this.gc.normalShader;
				this.litItemShaderMaterial = global::UnityEngine.Object.Instantiate<Material>(this.normalItemShaderMaterial);
				this.litItemShaderMaterial.shader = this.gc.litShader;
				this.setItemLightingMaterials = true;
			}
			if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
			{
				if (item.invItem.itemType != "NonItem")
				{
					item.spriteTr.GetComponent<Renderer>().sharedMaterial = this.itemsMaterial;
					LightTemp lightTemp = this.SpawnLightTemp(myObject.transform.position, myObject, "Item");
					myObject.defaultShader = this.gc.normalShader;
				}
				else
				{
					item.spriteTr.GetComponent<Renderer>().sharedMaterial = this.itemsMaterial;
					myObject.defaultShader = this.gc.litShader;
				}
			}
			else
			{
				item.spriteTr.GetComponent<Renderer>().sharedMaterial = this.itemsMaterial;
				myObject.defaultShader = this.gc.normalShader;
			}
		}
		else if (myObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)myObject;
			if (!agent.objectAgent)
			{
				if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
				{
					myObject.defaultShader = this.gc.litShader;
					LightReal component = agent.agentSpriteTransform.Find("LightRealAgent").GetComponent<LightReal>();
					component.agentLight = true;
					component.tr.localScale = new Vector3(4f, 4f, 1f);
					if (agent.dead)
					{
						component.tr.localPosition = new Vector3(0f, -0.2f, 0f);
					}
					if (agent.isPlayer > 0)
					{
						component.transform.position = new Vector3(component.transform.position.x, component.transform.position.y, component.transform.position.z - 0.5f);
					}
					myObject.lightReal = component;
					if (agent.invisible || agent.rogueVisionInvisible)
					{
						component.gameObject.SetActive(false);
					}
				}
				else
				{
					myObject.defaultShader = this.gc.normalShader;
				}
			}
		}
	}

	private IEnumerator SetLightingLater(ObjectReal objectReal)
	{
		yield return null;
		if (objectReal != null && objectReal.lightReal == null && objectReal.gameObject.activeSelf)
		{
			if (this.gc.tileInfo.IsIndoors(objectReal.tr.position))
			{
				LightReal lightReal = this.SpawnLightReal(objectReal.transform.position, objectReal, 1);
				lightReal.tr.localScale = new Vector3(3f, 3f, 1f);
				objectReal.lightReal = lightReal;
			}
			else
			{
				this.SpawnLightReal(objectReal.transform.position, objectReal, 1);
			}
		}
		yield break;
	}
}
