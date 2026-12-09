using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgentHitbox : MonoBehaviour
{
	public GameController gc;

	public GameObject go;

	public Agent agent;

	public ObjectSprite objectSprite;

	public string curPlayerDir;

	public tk2dSprite hair;

	public tk2dSprite facialHair;

	public tk2dSprite headPiece;

	public tk2dSprite eyes;

	public tk2dSprite head;

	public tk2dSprite body;

	public tk2dSprite arm1;

	public tk2dSprite arm2;

	public tk2dSprite heldItem;

	public tk2dSprite heldItem2;

	public tk2dSprite leg1;

	public tk2dSprite leg2;

	public tk2dSprite footwear1;

	public tk2dSprite footwear2;

	public tk2dSprite meleeArm1;

	public tk2dSprite meleeArm2;

	public tk2dSprite meleeWeapon;

	public tk2dSprite gunArm1;

	public tk2dSprite gunArm2;

	public tk2dSprite gunWeapon;

	public Transform wholeBodyContainer;

	public GameObject wholeBodyGo;

	public Transform hairTR;

	public Transform hairWBTR;

	public Transform headPieceTr;

	public Transform headPieceWBTr;

	public Transform heldItemTR;

	public Transform heldItem2TR;

	public tk2dSprite hairH;

	public tk2dSprite facialHairH;

	public tk2dSprite headPieceH;

	public tk2dSprite eyesH;

	public tk2dSprite headH;

	public tk2dSprite bodyH;

	public tk2dSprite arm1H;

	public tk2dSprite arm2H;

	public tk2dSprite heldItemH;

	public tk2dSprite heldItem2H;

	public tk2dSprite leg1H;

	public tk2dSprite leg2H;

	public tk2dSprite footwear1H;

	public tk2dSprite footwear2H;

	public tk2dSprite meleeArm1H;

	public tk2dSprite meleeArm2H;

	public tk2dSprite meleeWeaponH;

	public tk2dSprite gunArm1H;

	public tk2dSprite gunArm2H;

	public tk2dSprite gunWeaponH;

	public tk2dSprite hairWB;

	public tk2dSprite facialHairWB;

	public tk2dSprite headPieceWB;

	public tk2dSprite eyesWB;

	public tk2dSprite headWB;

	public tk2dSprite bodyWB;

	public tk2dSprite arm1WB;

	public tk2dSprite arm2WB;

	public tk2dSprite leg1WB;

	public tk2dSprite leg2WB;

	public tk2dSprite footwear1WB;

	public tk2dSprite footwear2WB;

	public tk2dSprite heldItemWB;

	public tk2dSprite shadow;

	public tk2dSprite hairWBH;

	public tk2dSprite facialHairWBH;

	public tk2dSprite headPieceWBH;

	public tk2dSprite eyesWBH;

	public tk2dSprite headWBH;

	public tk2dSprite bodyWBH;

	public tk2dSprite arm1WBH;

	public tk2dSprite arm2WBH;

	public tk2dSprite leg1WBH;

	public tk2dSprite leg2WBH;

	public tk2dSprite footwear1WBH;

	public tk2dSprite footwear2WBH;

	public tk2dSprite heldItemWBH;

	public tk2dSprite attachmentImage;

	public GameObject eyesWBGO;

	public GameObject shadowGO;

	public Transform shadowTr;

	public Color32 skinColor;

	public Color32 hairColor;

	public Color32 facialHairColor;

	public Color32 bodyColor;

	public Color32 legsColor;

	public Color32 footwearColor;

	public Color32 eyesColor;

	public string hairColorName;

	public string facialHairColorName;

	public string skinColorName;

	public string hairType;

	public string facialHairType = "None";

	public string headPieceType;

	public bool canHaveFacialHair;

	public bool cantShowHairUnderHeadPiece;

	public float headPiecePosY;

	public bool notHairStyle2;

	public bool hasSetup;

	public List<tk2dSprite> agentSpriteList = new List<tk2dSprite>();

	public List<Renderer> agentSpriteRendererList = new List<Renderer>();

	public List<GameObject> agentSpriteGoList = new List<GameObject>();

	public List<Material> offMaterials = new List<Material>();

	public List<Material> lightUpMaterials = new List<Material>();

	public List<Transform> agentSpriteTrList = new List<Transform>();

	public List<tk2dSprite> agentSpriteListH = new List<tk2dSprite>();

	public List<Renderer> agentSpriteRendererListH = new List<Renderer>();

	public List<GameObject> agentSpriteGoListH = new List<GameObject>();

	public List<Transform> agentSpriteTrListH = new List<Transform>();

	public Vector3 hairPos;

	public Vector3 facialHairPos;

	public Vector3 headPiecePos;

	public Vector3 eyesPos;

	public Vector3 headPos;

	public Vector3 bodyPos;

	public Vector3 arm1Pos;

	public Vector3 arm2Pos;

	public Vector3 heldItemPos;

	public Vector3 heldItem2Pos;

	public Vector3 leg1Pos;

	public Vector3 leg2Pos;

	public Renderer heldItemRenderer;

	public Renderer heldItem2Renderer;

	public Renderer heldItemWBRenderer;

	public Animator headAnim;

	public Animator bodyAnim;

	public Animator armsAnim;

	public Animator legsAnim;

	public Animator wholeBodyAnim;

	public string wholeBodyAnimType;

	public Transform armsTr;

	public Transform legsTr;

	public string prevDir = "None";

	public static bool setColors;

	public static Color32 white;

	public static Color32 black;

	public static Color32 grey;

	public static Color32 brown;

	public static Color32 blonde;

	public static Color32 orange;

	public static Color32 red;

	public static Color32 green;

	public static Color32 pink;

	public static Color32 blue;

	public static Color32 purple;

	public static Color32 yellow;

	public static Color initialColor;

	public static Color32 skinWhite;

	public static Color32 skinPink;

	public static Color32 skinPale;

	public static Color32 skinSuperPale;

	public static Color32 skinMixed;

	public static Color32 skinGold;

	public static Color32 skinLightBlack;

	public static Color32 skinBlack;

	public static Color32 skinGorilla;

	public static Color32 skinRobot;

	public static Color32 skinRobotPlayer;

	public static Color32 skinCopBot;

	public static Color32 skinButlerBot;

	public static Color32 skinWerewolf;

	public static Color32 skinMech;

	public static Color32 skinAlien;

	public static Color32 skinZombie1;

	public static Color32 skinZombie2;

	public static Color32 skinZombie3;

	public static Color32 skinZombie4;

	public static Color32 skinClear;

	public List<string> agentBodyStrings = new List<string>();

	public List<string> headStrings = new List<string>();

	public List<string> eyesStrings = new List<string>();

	public List<string> eyesDeadStrings = new List<string>();

	public List<string> eyesNarrowStrings = new List<string>();

	public List<string> eyesWideStrings = new List<string>();

	public List<Agent> touchRecentlyHitAgents;

	private int walkSpeedHash;

	private int dirHash;

	public int wholeBodyMode;

	public bool didSetup;

	public bool mustRefresh;

	public bool headpieceClear;

	public bool hairClear;

	public bool eyesClear;

	public bool facialHairClear;

	public bool didSpawnMaterials;

	public bool gotRollerSkating;

	public bool rollerSkating;

	private string hitBoxType = "Normal";

	private RandomSelection rnd;

	private string skinColorChoice = "";

	public List<GameObject> objectList = new List<GameObject>();

	public bool dontHitItems = true;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		if (!AgentHitbox.setColors)
		{
			AgentHitbox.setColors = true;
			AgentHitbox.white = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
			AgentHitbox.black = new Color32(70, 70, 70, byte.MaxValue);
			AgentHitbox.grey = new Color32(120, 120, 120, byte.MaxValue);
			AgentHitbox.brown = new Color32(133, 65, 28, byte.MaxValue);
			AgentHitbox.blonde = new Color32(232, 226, 35, byte.MaxValue);
			AgentHitbox.orange = new Color32(199, 70, 0, byte.MaxValue);
			AgentHitbox.red = new Color32(133, 14, 14, byte.MaxValue);
			AgentHitbox.green = new Color32(0, 161, 14, byte.MaxValue);
			AgentHitbox.pink = new Color32(217, 60, 161, byte.MaxValue);
			AgentHitbox.blue = new Color32(60, 81, 217, byte.MaxValue);
			AgentHitbox.purple = new Color32(152, 0, 161, byte.MaxValue);
			AgentHitbox.initialColor = new Color32(152, 0, 160, byte.MaxValue);
			AgentHitbox.yellow = Color.yellow;
			AgentHitbox.skinPink = new Color32(byte.MaxValue, 166, 133, byte.MaxValue);
			AgentHitbox.skinPale = new Color32(249, 197, 158, byte.MaxValue);
			AgentHitbox.skinSuperPale = new Color32(byte.MaxValue, 225, 225, byte.MaxValue);
			AgentHitbox.skinWhite = new Color32(248, 179, 128, byte.MaxValue);
			AgentHitbox.skinGold = new Color32(221, 152, 89, byte.MaxValue);
			AgentHitbox.skinMixed = new Color32(199, 129, 75, byte.MaxValue);
			AgentHitbox.skinLightBlack = new Color32(156, 104, 26, byte.MaxValue);
			AgentHitbox.skinBlack = new Color32(128, 80, 7, byte.MaxValue);
			AgentHitbox.skinGorilla = new Color32(128, 128, 128, byte.MaxValue);
			AgentHitbox.skinRobot = new Color32(23, 76, 90, byte.MaxValue);
			AgentHitbox.skinRobotPlayer = new Color32(100, 150, 150, byte.MaxValue);
			AgentHitbox.skinCopBot = new Color32(64, 87, 111, byte.MaxValue);
			AgentHitbox.skinButlerBot = new Color32(64, 87, 111, byte.MaxValue);
			AgentHitbox.skinWerewolf = new Color32(128, 128, 128, byte.MaxValue);
			AgentHitbox.skinMech = new Color32(41, 108, 87, byte.MaxValue);
			AgentHitbox.skinAlien = new Color32(128, 128, 128, byte.MaxValue);
			AgentHitbox.skinZombie1 = new Color32(60, 195, 73, byte.MaxValue);
			AgentHitbox.skinZombie2 = new Color32(40, 159, 51, byte.MaxValue);
			AgentHitbox.skinZombie3 = new Color32(70, 129, 76, byte.MaxValue);
			AgentHitbox.skinZombie4 = new Color32(47, 96, 51, byte.MaxValue);
			AgentHitbox.skinClear = new Color32(0, 0, 0, 0);
		}
		this.agent = base.transform.parent.transform.parent.GetComponent<Agent>();
		this.GetColorFromString("White", "Eyes");
		this.legsColor = new Color32(64, 64, 64, byte.MaxValue);
		this.footwearColor = new Color32(0, byte.MaxValue, 213, byte.MaxValue);
		this.hair = base.transform.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		this.facialHair = base.transform.GetChild(0).transform.GetChild(1).GetComponent<tk2dSprite>();
		this.headPiece = base.transform.GetChild(0).transform.GetChild(2).GetComponent<tk2dSprite>();
		this.eyes = base.transform.GetChild(0).transform.GetChild(3).GetComponent<tk2dSprite>();
		this.head = base.transform.GetChild(0).transform.GetChild(4).GetComponent<tk2dSprite>();
		this.body = base.transform.GetChild(1).GetComponent<tk2dSprite>();
		this.arm1 = base.transform.GetChild(2).transform.GetChild(0).GetComponent<tk2dSprite>();
		this.arm2 = base.transform.GetChild(2).transform.GetChild(1).GetComponent<tk2dSprite>();
		this.heldItem = this.arm1.transform.GetChild(0).GetComponent<tk2dSprite>();
		this.heldItem2 = this.arm2.transform.GetChild(0).GetComponent<tk2dSprite>();
		this.leg1 = base.transform.GetChild(3).transform.GetChild(0).GetComponent<tk2dSprite>();
		this.leg2 = base.transform.GetChild(3).transform.GetChild(1).GetComponent<tk2dSprite>();
		this.footwear1 = this.leg1.transform.Find("Footwear1").GetComponent<tk2dSprite>();
		this.footwear2 = this.leg2.transform.Find("Footwear2").GetComponent<tk2dSprite>();
		Transform transform = base.transform.Find("MeleeContainer").transform.Find("MeleeContainer2").transform.Find("Melee").transform;
		this.meleeArm1 = transform.Find("MeleeArm1").GetComponent<tk2dSprite>();
		this.meleeArm2 = transform.Find("MeleeArm2").GetComponent<tk2dSprite>();
		this.meleeWeapon = this.meleeArm1.transform.Find("MeleeHitbox").GetComponent<tk2dSprite>();
		Transform transform2 = base.transform.Find("GunContainer").transform.Find("GunContainer2").transform.Find("Gun").transform;
		this.gunArm1 = transform2.Find("GunArm1").GetComponent<tk2dSprite>();
		this.gunArm2 = transform2.Find("GunArm2").GetComponent<tk2dSprite>();
		this.gunWeapon = transform2.Find("GunSprite").GetComponent<tk2dSprite>();
		this.shadowGO = base.transform.Find("Shadow").gameObject;
		this.shadowTr = this.shadowGO.transform;
		this.shadow = this.shadowGO.GetComponent<tk2dSprite>();
		this.hairH = this.hair.transform.Find("HairH").GetComponent<tk2dSprite>();
		this.headH = this.head.transform.Find("HeadH").GetComponent<tk2dSprite>();
		this.facialHairH = this.facialHair.transform.Find("FacialHairH").GetComponent<tk2dSprite>();
		this.headPieceH = this.headPiece.transform.Find("HeadPieceH").GetComponent<tk2dSprite>();
		this.eyesH = this.eyes.transform.Find("EyesH").GetComponent<tk2dSprite>();
		this.bodyH = this.body.transform.Find("BodyH").GetComponent<tk2dSprite>();
		this.arm1H = this.arm1.transform.Find("Arm1H").GetComponent<tk2dSprite>();
		this.arm2H = this.arm2.transform.Find("Arm2H").GetComponent<tk2dSprite>();
		this.heldItemH = this.heldItem.transform.Find("HeldItemH").GetComponent<tk2dSprite>();
		this.heldItem2H = this.heldItem2.transform.Find("HeldItem2H").GetComponent<tk2dSprite>();
		this.leg1H = this.leg1.transform.Find("Leg1H").GetComponent<tk2dSprite>();
		this.leg2H = this.leg2.transform.Find("Leg2H").GetComponent<tk2dSprite>();
		this.footwear1H = this.footwear1.transform.Find("Footwear1H").GetComponent<tk2dSprite>();
		this.footwear2H = this.footwear2.transform.Find("Footwear2H").GetComponent<tk2dSprite>();
		this.meleeArm1H = this.meleeArm1.transform.Find("MeleeArm1H").GetComponent<tk2dSprite>();
		this.meleeArm2H = this.meleeArm2.transform.Find("MeleeArm2H").GetComponent<tk2dSprite>();
		this.meleeWeaponH = this.meleeWeapon.transform.Find("MeleeHitboxH").GetComponent<tk2dSprite>();
		this.gunArm1H = this.gunArm1.transform.Find("GunArm1H").GetComponent<tk2dSprite>();
		this.gunArm2H = this.gunArm2.transform.Find("GunArm2H").GetComponent<tk2dSprite>();
		this.gunWeaponH = this.gunWeapon.transform.Find("GunSpriteH").GetComponent<tk2dSprite>();
		this.skinColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.hairColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.facialHairColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.bodyColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.objectSprite = base.GetComponent<ObjectSprite>();
		this.rnd = this.gc.scriptObject.GetComponent<RandomSelection>();
		this.headAnim = base.transform.GetChild(0).GetComponent<Animator>();
		this.bodyAnim = base.transform.GetChild(1).GetComponent<Animator>();
		this.armsAnim = base.transform.GetChild(2).GetComponent<Animator>();
		this.legsAnim = base.transform.GetChild(3).GetComponent<Animator>();
		this.wholeBodyAnim = base.transform.GetChild(4).GetComponent<Animator>();
		this.wholeBodyContainer = base.transform.Find("WholeBody").transform.Find("WholeBodyContainer").transform;
		this.wholeBodyGo = base.transform.Find("WholeBody").gameObject;
		this.armsTr = this.armsAnim.transform;
		this.legsTr = this.legsAnim.transform;
		Transform transform3 = base.transform.GetChild(4).transform.GetChild(0).transform;
		this.hairWB = transform3.GetChild(0).transform.GetChild(0).GetComponent<tk2dSprite>();
		this.facialHairWB = transform3.GetChild(0).transform.GetChild(1).GetComponent<tk2dSprite>();
		this.headPieceWB = transform3.GetChild(0).transform.GetChild(2).GetComponent<tk2dSprite>();
		this.eyesWB = transform3.GetChild(0).transform.GetChild(3).GetComponent<tk2dSprite>();
		this.headWB = transform3.GetChild(0).transform.GetChild(4).GetComponent<tk2dSprite>();
		this.bodyWB = transform3.GetChild(1).GetComponent<tk2dSprite>();
		this.arm1WB = transform3.GetChild(2).transform.GetChild(0).GetComponent<tk2dSprite>();
		this.arm2WB = transform3.GetChild(2).transform.GetChild(1).GetComponent<tk2dSprite>();
		this.leg1WB = transform3.GetChild(3).transform.GetChild(0).GetComponent<tk2dSprite>();
		this.leg2WB = transform3.GetChild(3).transform.GetChild(1).GetComponent<tk2dSprite>();
		this.footwear1WB = this.leg1WB.transform.Find("Footwear1").GetComponent<tk2dSprite>();
		this.footwear2WB = this.leg2WB.transform.Find("Footwear2").GetComponent<tk2dSprite>();
		this.heldItemWB = this.arm1WB.transform.Find("HeldItem").GetComponent<tk2dSprite>();
		this.hairWBH = this.hairWB.transform.Find("HairH").GetComponent<tk2dSprite>();
		this.facialHairWBH = this.facialHairWB.transform.Find("FacialHairH").GetComponent<tk2dSprite>();
		this.headPieceWBH = this.headPieceWB.transform.Find("HeadPieceH").GetComponent<tk2dSprite>();
		this.eyesWBH = this.eyesWB.transform.Find("EyesH").GetComponent<tk2dSprite>();
		this.headWBH = this.headWB.transform.Find("HeadH").GetComponent<tk2dSprite>();
		this.bodyWBH = this.bodyWB.transform.Find("BodyH").GetComponent<tk2dSprite>();
		this.arm1WBH = this.arm1WB.transform.Find("Arm1H").GetComponent<tk2dSprite>();
		this.arm2WBH = this.arm2WB.transform.Find("Arm2H").GetComponent<tk2dSprite>();
		this.leg1WBH = this.leg1WB.transform.Find("Leg1H").GetComponent<tk2dSprite>();
		this.leg2WBH = this.leg2WB.transform.Find("Leg2H").GetComponent<tk2dSprite>();
		this.footwear1WBH = this.footwear1WB.transform.Find("Footwear1H").GetComponent<tk2dSprite>();
		this.footwear2WBH = this.footwear2WB.transform.Find("Footwear2H").GetComponent<tk2dSprite>();
		this.heldItemWBH = this.heldItemWB.transform.Find("HeldItemH").GetComponent<tk2dSprite>();
		this.attachmentImage = base.transform.Find("AttachmentImage").GetComponent<tk2dSprite>();
		this.eyesWBGO = this.eyesWB.gameObject;
		this.heldItemRenderer = this.heldItem.GetComponent<Renderer>();
		this.heldItem2Renderer = this.heldItem2.GetComponent<Renderer>();
		this.heldItemWBRenderer = this.heldItemWB.GetComponent<Renderer>();
		this.hairTR = this.hair.transform;
		this.hairWBTR = this.hairWB.transform;
		this.headPieceTr = this.headPiece.transform;
		this.headPieceWBTr = this.headPieceWB.transform;
		this.heldItemTR = this.heldItem.transform;
		this.heldItem2TR = this.heldItem2.transform;
		this.headPiecePosY = 0.16f;
	}

	public void RevertAllVars()
	{
		base.gameObject.SetActive(true);
		if (!this.gc.consoleVersion)
		{
			this.agent.agentMouseBoxNormal.gameObject.SetActive(true);
			this.agent.agentMouseBoxDead.gameObject.SetActive(false);
		}
		this.shadowGO.SetActive(true);
		this.eyes.gameObject.SetActive(true);
		this.head.gameObject.SetActive(true);
		this.headPiece.gameObject.SetActive(true);
		this.shadow.GetComponent<MeshRenderer>().enabled = true;
		this.curPlayerDir = "";
		this.hairType = "";
		this.facialHairType = "None";
		this.headPieceType = "";
		this.canHaveFacialHair = false;
		this.cantShowHairUnderHeadPiece = false;
		this.headPiecePosY = 0.16f;
		this.notHairStyle2 = false;
		this.hasSetup = false;
		this.didSetup = false;
		this.hasSetup = false;
		this.prevDir = "None";
		this.walkSpeedHash = 0;
		this.dirHash = 0;
		this.wholeBodyMode = 0;
		this.didSetup = false;
		this.mustRefresh = false;
		this.headpieceClear = false;
		this.hairClear = false;
		this.eyesClear = false;
		this.facialHairClear = false;
		this.ChangeHitBox("Normal");
		this.skinColorChoice = "";
		this.objectList.Clear();
		this.dontHitItems = true;
		this.wholeBodyAnim.transform.localScale = new Vector3(1f, 1f, 1f);
		this.heldItemWB.transform.localScale = new Vector3(1f, 1f, 1f);
		this.headAnim.enabled = true;
		this.armsAnim.enabled = true;
		this.legsAnim.enabled = true;
		this.bodyColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		this.armsAnim.speed = 1f;
		this.legsAnim.speed = 1f;
		this.headAnim.speed = 1f;
		this.bodyAnim.speed = 1f;
		this.gotRollerSkating = false;
		this.rollerSkating = false;
		this.footwear1.gameObject.SetActive(false);
		this.footwear2.gameObject.SetActive(false);
		this.footwear1WB.gameObject.SetActive(false);
		this.footwear2WB.gameObject.SetActive(false);
		this.touchRecentlyHitAgents.Clear();
	}

	private void Start()
	{
		this.Start2();
	}

	public void Start2()
	{
		if (!this.gc.serverPlayer)
		{
			bool setupRandomness = this.gc.rnd.setupRandomness;
		}
		if (!this.didSetup && this.agent.go.activeSelf)
		{
			this.gc.StartCoroutine(this.StartSetup());
		}
	}

	public IEnumerator StartSetup()
	{
		while (!this.gc.rnd.loadedRandomness || (!this.agent.setupStats && !this.gc.loadComplete))
		{
			yield return null;
		}
		if (!this.didSetup)
		{
			this.StartSetup2();
		}
		yield break;
	}

	public void StartSetup2()
	{
		if (this.agent.agentName == "" || (this.agent.agentName == "Playerr" && (!this.gc.debugMode || this.gc.fourPlayerMode)))
		{
			return;
		}
		this.didSetup = true;
		this.agentBodyStrings.Clear();
		this.headStrings.Clear();
		this.eyesStrings.Clear();
		this.eyesDeadStrings.Clear();
		this.eyesNarrowStrings.Clear();
		this.eyesWideStrings.Clear();
		if (this.agent.name != "DummyAgent" && !base.name.Contains("BackupAgent") && !this.agent.name.Contains("Playerr") && this.agent.npcFromPreviousLevel == 0)
		{
			this.SetupFeatures();
		}
		else if (this.gc.multiplayerMode && !this.agent.localPlayer)
		{
			this.SetupFeatures();
		}
		else
		{
			this.gc.StartCoroutine(this.SetupStringsLate());
		}
		if (!this.gc.serverPlayer && this.agent.oma.hidden)
		{
			this.shadow.GetComponent<MeshRenderer>().enabled = false;
		}
		this.SetupBodyStrings();
		this.gc.StartCoroutine(this.SpawnMaterialsLate());
		this.SetWBSprites();
		if (!this.gc.loadComplete)
		{
			this.gc.StartCoroutine(this.PreGameAnimSet());
		}
	}

	private IEnumerator PreGameAnimSet()
	{
		while (!this.gc.loadComplete)
		{
			try
			{
				this.headAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				this.armsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				this.legsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				this.legsAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
				this.wholeBodyAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			}
			catch
			{
			}
			yield return null;
		}
		try
		{
			this.headAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			this.armsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			this.legsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			this.legsAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			this.wholeBodyAnim.cullingMode = AnimatorCullingMode.CullCompletely;
			yield break;
		}
		catch
		{
			yield break;
		}
		yield break;
	}

	public IEnumerator SpawnMaterialsLate()
	{
		if (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (!this.didSpawnMaterials)
		{
			this.agentSpriteList.Add(this.hair);
			this.agentSpriteListH.Add(this.hairH);
			this.agentSpriteGoList.Add(this.hair.gameObject);
			this.agentSpriteGoListH.Add(this.hairH.gameObject);
			this.agentSpriteTrList.Add(this.hair.transform);
			this.agentSpriteTrListH.Add(this.hairH.transform);
			this.agentSpriteRendererList.Add(this.hair.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.hairH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.hairsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.facialHair);
			this.agentSpriteListH.Add(this.facialHairH);
			this.agentSpriteGoList.Add(this.facialHair.gameObject);
			this.agentSpriteGoListH.Add(this.facialHairH.gameObject);
			this.agentSpriteTrList.Add(this.facialHair.transform);
			this.agentSpriteTrListH.Add(this.facialHairH.transform);
			this.agentSpriteRendererList.Add(this.facialHair.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.facialHairH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.facialHairsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.headPiece);
			this.agentSpriteListH.Add(this.headPieceH);
			this.agentSpriteGoList.Add(this.headPiece.gameObject);
			this.agentSpriteGoListH.Add(this.headPieceH.gameObject);
			this.agentSpriteTrList.Add(this.headPiece.transform);
			this.agentSpriteTrListH.Add(this.headPieceH.transform);
			this.agentSpriteRendererList.Add(this.headPiece.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.headPieceH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.headPiecesMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.eyes);
			this.agentSpriteListH.Add(this.eyesH);
			this.agentSpriteGoList.Add(this.eyes.gameObject);
			this.agentSpriteGoListH.Add(this.eyesH.gameObject);
			this.agentSpriteTrList.Add(this.eyes.transform);
			this.agentSpriteTrListH.Add(this.eyesH.transform);
			this.agentSpriteRendererList.Add(this.eyes.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.eyesH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.head);
			this.agentSpriteListH.Add(this.headH);
			this.agentSpriteGoList.Add(this.head.gameObject);
			this.agentSpriteGoListH.Add(this.headH.gameObject);
			this.agentSpriteTrList.Add(this.head.transform);
			this.agentSpriteTrListH.Add(this.headH.transform);
			this.agentSpriteRendererList.Add(this.head.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.headH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.body);
			this.agentSpriteListH.Add(this.bodyH);
			this.agentSpriteGoList.Add(this.body.gameObject);
			this.agentSpriteGoListH.Add(this.bodyH.gameObject);
			this.agentSpriteTrList.Add(this.body.transform);
			this.agentSpriteTrListH.Add(this.bodyH.transform);
			this.agentSpriteRendererList.Add(this.body.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.bodyH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.bodiesMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.arm1);
			this.agentSpriteListH.Add(this.arm1H);
			this.agentSpriteGoList.Add(this.arm1.gameObject);
			this.agentSpriteGoListH.Add(this.arm1H.gameObject);
			this.agentSpriteTrList.Add(this.arm1.transform);
			this.agentSpriteTrListH.Add(this.arm1H.transform);
			this.agentSpriteRendererList.Add(this.arm1.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.arm1H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.arm2);
			this.agentSpriteListH.Add(this.arm2H);
			this.agentSpriteGoList.Add(this.arm2.gameObject);
			this.agentSpriteGoListH.Add(this.arm2H.gameObject);
			this.agentSpriteTrList.Add(this.arm2.transform);
			this.agentSpriteTrListH.Add(this.arm2H.transform);
			this.agentSpriteRendererList.Add(this.arm2.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.arm2H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.heldItem);
			this.agentSpriteListH.Add(this.heldItemH);
			this.agentSpriteGoList.Add(this.heldItem.gameObject);
			this.agentSpriteGoListH.Add(this.heldItemH.gameObject);
			this.agentSpriteTrList.Add(this.heldItem.transform);
			this.agentSpriteTrListH.Add(this.heldItemH.transform);
			this.agentSpriteRendererList.Add(this.heldItem.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.heldItemH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.itemsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.heldItem2);
			this.agentSpriteListH.Add(this.heldItem2H);
			this.agentSpriteGoList.Add(this.heldItem2.gameObject);
			this.agentSpriteGoListH.Add(this.heldItem2H.gameObject);
			this.agentSpriteTrList.Add(this.heldItem2.transform);
			this.agentSpriteTrListH.Add(this.heldItem2H.transform);
			this.agentSpriteRendererList.Add(this.heldItem2.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.heldItem2H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.itemsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.leg1);
			this.agentSpriteListH.Add(this.leg1H);
			this.agentSpriteGoList.Add(this.leg1.gameObject);
			this.agentSpriteGoListH.Add(this.leg1H.gameObject);
			this.agentSpriteTrList.Add(this.leg1.transform);
			this.agentSpriteTrListH.Add(this.leg1H.transform);
			this.agentSpriteRendererList.Add(this.leg1.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.leg1H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.leg2);
			this.agentSpriteListH.Add(this.leg2H);
			this.agentSpriteGoList.Add(this.leg2.gameObject);
			this.agentSpriteGoListH.Add(this.leg2H.gameObject);
			this.agentSpriteTrList.Add(this.leg2.transform);
			this.agentSpriteTrListH.Add(this.leg2H.transform);
			this.agentSpriteRendererList.Add(this.leg2.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.leg2H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.footwear1);
			this.agentSpriteListH.Add(this.footwear1H);
			this.agentSpriteGoList.Add(this.footwear1.gameObject);
			this.agentSpriteGoListH.Add(this.footwear1H.gameObject);
			this.agentSpriteTrList.Add(this.footwear1.transform);
			this.agentSpriteTrListH.Add(this.footwear1H.transform);
			this.agentSpriteRendererList.Add(this.footwear1.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.footwear1H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.footwear2);
			this.agentSpriteListH.Add(this.footwear2H);
			this.agentSpriteGoList.Add(this.footwear2.gameObject);
			this.agentSpriteGoListH.Add(this.footwear2H.gameObject);
			this.agentSpriteTrList.Add(this.footwear2.transform);
			this.agentSpriteTrListH.Add(this.footwear2H.transform);
			this.agentSpriteRendererList.Add(this.footwear2.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.footwear2H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.hairWB);
			this.agentSpriteListH.Add(this.hairWBH);
			this.agentSpriteGoList.Add(this.hairWB.gameObject);
			this.agentSpriteGoListH.Add(this.hairWBH.gameObject);
			this.agentSpriteTrList.Add(this.hairWB.transform);
			this.agentSpriteTrListH.Add(this.hairWBH.transform);
			this.agentSpriteRendererList.Add(this.hairWB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.hairWBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.hairsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.facialHairWB);
			this.agentSpriteListH.Add(this.facialHairWBH);
			this.agentSpriteGoList.Add(this.facialHairWB.gameObject);
			this.agentSpriteGoListH.Add(this.facialHairWBH.gameObject);
			this.agentSpriteTrList.Add(this.facialHairWB.transform);
			this.agentSpriteTrListH.Add(this.facialHairWBH.transform);
			this.agentSpriteRendererList.Add(this.facialHairWB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.facialHairWBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.facialHairsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.headPieceWB);
			this.agentSpriteListH.Add(this.headPieceWBH);
			this.agentSpriteGoList.Add(this.headPieceWB.gameObject);
			this.agentSpriteGoListH.Add(this.headPieceWBH.gameObject);
			this.agentSpriteTrList.Add(this.headPieceWB.transform);
			this.agentSpriteTrListH.Add(this.headPieceWBH.transform);
			this.agentSpriteRendererList.Add(this.headPieceWB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.headPieceWBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.headPiecesMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.eyesWB);
			this.agentSpriteListH.Add(this.eyesWBH);
			this.agentSpriteGoList.Add(this.eyesWB.gameObject);
			this.agentSpriteGoListH.Add(this.eyesWBH.gameObject);
			this.agentSpriteTrList.Add(this.eyesWB.transform);
			this.agentSpriteTrListH.Add(this.eyesWBH.transform);
			this.agentSpriteRendererList.Add(this.eyesWB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.eyesWBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.headWB);
			this.agentSpriteListH.Add(this.headWBH);
			this.agentSpriteGoList.Add(this.headWB.gameObject);
			this.agentSpriteGoListH.Add(this.headWBH.gameObject);
			this.agentSpriteTrList.Add(this.headWB.transform);
			this.agentSpriteTrListH.Add(this.headWBH.transform);
			this.agentSpriteRendererList.Add(this.headWB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.headWBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.bodyWB);
			this.agentSpriteListH.Add(this.bodyWBH);
			this.agentSpriteGoList.Add(this.bodyWB.gameObject);
			this.agentSpriteGoListH.Add(this.bodyWBH.gameObject);
			this.agentSpriteTrList.Add(this.bodyWB.transform);
			this.agentSpriteTrListH.Add(this.bodyWBH.transform);
			this.agentSpriteRendererList.Add(this.bodyWB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.bodyWBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.bodiesMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.arm1WB);
			this.agentSpriteListH.Add(this.arm1WBH);
			this.agentSpriteGoList.Add(this.arm1WB.gameObject);
			this.agentSpriteGoListH.Add(this.arm1WBH.gameObject);
			this.agentSpriteTrList.Add(this.arm1WB.transform);
			this.agentSpriteTrListH.Add(this.arm1WBH.transform);
			this.agentSpriteRendererList.Add(this.arm1WB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.arm1WBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.arm2WB);
			this.agentSpriteListH.Add(this.arm2WBH);
			this.agentSpriteGoList.Add(this.arm2WB.gameObject);
			this.agentSpriteGoListH.Add(this.arm2WBH.gameObject);
			this.agentSpriteTrList.Add(this.arm2WB.transform);
			this.agentSpriteTrListH.Add(this.arm2WBH.transform);
			this.agentSpriteRendererList.Add(this.arm2WB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.arm2WBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.leg1WB);
			this.agentSpriteListH.Add(this.leg1WBH);
			this.agentSpriteGoList.Add(this.leg1WB.gameObject);
			this.agentSpriteGoListH.Add(this.leg1WBH.gameObject);
			this.agentSpriteTrList.Add(this.leg1WB.transform);
			this.agentSpriteTrListH.Add(this.leg1WBH.transform);
			this.agentSpriteRendererList.Add(this.leg1WB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.leg1WBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.leg2WB);
			this.agentSpriteListH.Add(this.leg2WBH);
			this.agentSpriteGoList.Add(this.leg2WB.gameObject);
			this.agentSpriteGoListH.Add(this.leg2WBH.gameObject);
			this.agentSpriteTrList.Add(this.leg2WB.transform);
			this.agentSpriteTrListH.Add(this.leg2WBH.transform);
			this.agentSpriteRendererList.Add(this.leg2WB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.leg2WBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.footwear1WB);
			this.agentSpriteListH.Add(this.footwear1WBH);
			this.agentSpriteGoList.Add(this.footwear1WB.gameObject);
			this.agentSpriteGoListH.Add(this.footwear1WBH.gameObject);
			this.agentSpriteTrList.Add(this.footwear1WB.transform);
			this.agentSpriteTrListH.Add(this.footwear1WBH.transform);
			this.agentSpriteRendererList.Add(this.footwear1WB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.footwear1WBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.footwear2WB);
			this.agentSpriteListH.Add(this.footwear2WBH);
			this.agentSpriteGoList.Add(this.footwear2WB.gameObject);
			this.agentSpriteGoListH.Add(this.footwear2WBH.gameObject);
			this.agentSpriteTrList.Add(this.footwear2WB.transform);
			this.agentSpriteTrListH.Add(this.footwear2WBH.transform);
			this.agentSpriteRendererList.Add(this.footwear2WB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.footwear2WBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.meleeArm1);
			this.agentSpriteListH.Add(this.meleeArm1H);
			this.agentSpriteGoList.Add(this.meleeArm1.gameObject);
			this.agentSpriteGoListH.Add(this.meleeArm1H.gameObject);
			this.agentSpriteTrList.Add(this.meleeArm1.transform);
			this.agentSpriteTrListH.Add(this.meleeArm1H.transform);
			this.agentSpriteRendererList.Add(this.meleeArm1.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.meleeArm1H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.meleeArm2);
			this.agentSpriteListH.Add(this.meleeArm2H);
			this.agentSpriteGoList.Add(this.meleeArm2.gameObject);
			this.agentSpriteGoListH.Add(this.meleeArm2H.gameObject);
			this.agentSpriteTrList.Add(this.meleeArm2.transform);
			this.agentSpriteTrListH.Add(this.meleeArm2H.transform);
			this.agentSpriteRendererList.Add(this.meleeArm2.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.meleeArm2H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.gunArm1);
			this.agentSpriteListH.Add(this.gunArm1H);
			this.agentSpriteGoList.Add(this.gunArm1.gameObject);
			this.agentSpriteGoListH.Add(this.gunArm1H.gameObject);
			this.agentSpriteTrList.Add(this.gunArm1.transform);
			this.agentSpriteTrListH.Add(this.gunArm1H.transform);
			this.agentSpriteRendererList.Add(this.gunArm1.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.gunArm1H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.gunArm2);
			this.agentSpriteListH.Add(this.gunArm2H);
			this.agentSpriteGoList.Add(this.gunArm2.gameObject);
			this.agentSpriteGoListH.Add(this.gunArm2H.gameObject);
			this.agentSpriteTrList.Add(this.gunArm2.transform);
			this.agentSpriteTrListH.Add(this.gunArm2H.transform);
			this.agentSpriteRendererList.Add(this.gunArm2.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.gunArm2H.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.agentsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.meleeWeapon);
			this.agentSpriteListH.Add(this.meleeWeaponH);
			this.agentSpriteGoList.Add(this.meleeWeapon.gameObject);
			this.agentSpriteGoListH.Add(this.meleeWeaponH.gameObject);
			this.agentSpriteTrList.Add(this.meleeWeapon.transform);
			this.agentSpriteTrListH.Add(this.meleeWeaponH.transform);
			this.agentSpriteRendererList.Add(this.meleeWeapon.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.meleeWeaponH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.itemsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.gunWeapon);
			this.agentSpriteListH.Add(this.gunWeaponH);
			this.agentSpriteGoList.Add(this.gunWeapon.gameObject);
			this.agentSpriteGoListH.Add(this.gunWeaponH.gameObject);
			this.agentSpriteTrList.Add(this.gunWeapon.transform);
			this.agentSpriteTrListH.Add(this.gunWeaponH.transform);
			this.agentSpriteRendererList.Add(this.gunWeapon.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.gunWeaponH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.itemsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.agentSpriteList.Add(this.heldItemWB);
			this.agentSpriteListH.Add(this.heldItemWBH);
			this.agentSpriteGoList.Add(this.heldItemWB.gameObject);
			this.agentSpriteGoListH.Add(this.heldItemWBH.gameObject);
			this.agentSpriteTrList.Add(this.heldItemWB.transform);
			this.agentSpriteTrListH.Add(this.heldItemWBH.transform);
			this.agentSpriteRendererList.Add(this.heldItemWB.GetComponent<Renderer>());
			this.agentSpriteRendererListH.Add(this.heldItemWBH.GetComponent<Renderer>());
			if (!this.gc.spawnerMain.setAgentMaterials)
			{
				Material material = this.gc.spawnerMain.itemsMaterial;
				material.shader = this.gc.normalShader;
				this.gc.spawnerMain.offMaterials.Add(material);
				Material material2 = global::UnityEngine.Object.Instantiate<Material>(material);
				material2.shader = this.gc.lightUpShader;
				this.gc.spawnerMain.lightUpMaterials.Add(material2);
			}
			this.didSpawnMaterials = true;
		}
		this.gc.spawnerMain.setAgentMaterials = true;
		for (int i = 0; i < this.gc.spawnerMain.offMaterials.Count; i++)
		{
			this.offMaterials.Add(this.gc.spawnerMain.offMaterials[i]);
		}
		for (int j = 0; j < this.gc.spawnerMain.lightUpMaterials.Count; j++)
		{
			this.lightUpMaterials.Add(this.gc.spawnerMain.lightUpMaterials[j]);
		}
		yield return null;
		if (this.agent.objectAgent)
		{
			base.gameObject.SetActive(false);
			this.agent.agentMouseBoxTr.gameObject.SetActive(false);
			this.shadowGO.SetActive(false);
		}
		if (this.agent.hologram)
		{
			this.eyes.gameObject.SetActive(false);
			this.head.gameObject.SetActive(false);
			this.headPiece.gameObject.SetActive(false);
			this.facialHair.gameObject.SetActive(false);
		}
		yield break;
	}

	public IEnumerator SetupFeaturesLate()
	{
		yield return null;
		this.SetupFeatures();
		this.agent.agentHitboxScript.MustRefresh();
		yield break;
	}

	public IEnumerator SetupStringsLate()
	{
		while (this.gc.playerAgent.agentName == "Playerr")
		{
			yield return null;
		}
		if (this.agent.isPlayer == 2)
		{
			while (this.agent.agentName == "Playerr")
			{
				yield return null;
			}
		}
		if (this.gc.fourPlayerMode)
		{
			if (this.agent.isPlayer != 3)
			{
				if (this.agent.isPlayer != 4)
				{
					goto IL_00F9;
				}
			}
			while (this.agent.agentName == "Playerr")
			{
				yield return null;
			}
		}
		IL_00F9:
		this.SetupBodyStrings();
		yield break;
	}

	public void SetupBodyStrings()
	{
		this.MustRefresh();
		string text = "";
		this.agentBodyStrings.Clear();
		this.eyesStrings.Clear();
		this.eyesDeadStrings.Clear();
		this.eyesNarrowStrings.Clear();
		this.eyesWideStrings.Clear();
		this.headStrings.Clear();
		for (int i = 0; i < 8; i++)
		{
			switch (i)
			{
			case 0:
				text = "N";
				break;
			case 1:
				text = "NE";
				break;
			case 2:
				text = "E";
				break;
			case 3:
				text = "SE";
				break;
			case 4:
				text = "S";
				break;
			case 5:
				text = "SW";
				break;
			case 6:
				text = "W";
				break;
			case 7:
				text = "NW";
				break;
			}
			string text2 = "Eyes";
			if (this.agent.agentName == "Custom" || (this.agent.agentOriginalName == "Custom" && !this.gc.challenges.Contains("NewCharacterEveryLevel")))
			{
				if (!this.agent.isDummy && this.gc.levelType == "HomeBase" && this.agent.isPlayer != 0)
				{
					if (this.agent.customCharacterData == null)
					{
						this.agent.customCharacterData = this.gc.sessionDataBig.homeBaseCustomCharacter[this.agent.isPlayer];
						this.gc.sessionDataBig.homeBaseCustomCharacter[this.agent.isPlayer] = null;
					}
					else if ((this.agent.customCharacterData.bodyType == "" || this.agent.customCharacterData.bodyType == null) && this.gc.sessionDataBig.homeBaseCustomCharacter[this.agent.isPlayer] != null)
					{
						this.agent.customCharacterData = this.gc.sessionDataBig.homeBaseCustomCharacter[this.agent.isPlayer];
						this.gc.sessionDataBig.homeBaseCustomCharacter[this.agent.isPlayer] = null;
					}
				}
				this.agent.agentRealName = this.agent.customCharacterData.characterName;
				this.agentBodyStrings.Add(this.agent.customCharacterData.bodyType + text);
				text2 = this.agent.customCharacterData.eyesType;
			}
			else if (this.agent.agentName == "Zombie")
			{
				if (this.agent.agentOriginalName == "" || this.agent.agentOriginalName == null || this.agent.agentOriginalName.Contains("Playerr"))
				{
					this.agent.agentOriginalName = "Zombie";
				}
				else if (this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0 && !this.gc.loadComplete)
				{
					this.agent.agentOriginalName = "Zombie";
				}
				if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
				{
					this.agentBodyStrings.Add("ShapeShifter" + text);
					this.agent.agentHitboxScript.SetShirtless(true);
					this.agent.agentHitboxScript.SetPantsless(true);
					this.agent.oma.defaultSwimming = true;
				}
				else
				{
					this.agentBodyStrings.Add(this.agent.agentOriginalName + text);
				}
				text2 = "EyesZombie";
			}
			else if (this.agent.agentName == "MechFilled" || this.agent.agentName == "MechEmpty")
			{
				this.agentBodyStrings.Add("Mech" + text);
			}
			else if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
			{
				this.agentBodyStrings.Add("ShapeShifter" + text);
				this.agent.agentHitboxScript.SetShirtless(true);
				this.agent.agentHitboxScript.SetPantsless(true);
				this.agent.oma.defaultSwimming = true;
			}
			else
			{
				if (this.gc.chineseVersion)
				{
					if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
					{
						this.agentBodyStrings.Add(this.agent.agentName + "_Chinese" + text);
					}
					else
					{
						this.agentBodyStrings.Add(this.agent.agentName + text);
					}
				}
				else
				{
					this.agentBodyStrings.Add(this.agent.agentName + text);
				}
				if (this.agent.agentName == "Cannibal")
				{
					text2 = "EyesCannibal";
				}
			}
			if (text2 == "EyesCannibal")
			{
				this.headStrings.Add("HeadCannibal" + text);
			}
			else
			{
				this.headStrings.Add("Head" + text);
			}
			if (text2 == "EyesCannibal")
			{
				this.eyesStrings.Add("EyesCannibal" + text);
			}
			else if (text2 == "EyesZombie")
			{
				this.eyesStrings.Add("EyesZombie" + text);
			}
			else
			{
				this.eyesStrings.Add(text2 + text);
			}
			if (text2 == "EyesCannibal")
			{
				this.eyesDeadStrings.Add("EyesCannibal" + text);
			}
			else if (text2 == "EyesZombie")
			{
				this.eyesDeadStrings.Add("EyesZombie" + text);
			}
			else
			{
				this.eyesDeadStrings.Add("EyesDead" + text);
			}
			if (text2 == "EyesCannibal")
			{
				this.eyesNarrowStrings.Add("EyesCannibal" + text);
			}
			else if (text2 == "EyesZombie")
			{
				this.eyesNarrowStrings.Add("EyesZombie" + text);
			}
			else
			{
				this.eyesNarrowStrings.Add("EyesNarrow" + text);
			}
			if (text2 == "EyesCannibal")
			{
				this.eyesWideStrings.Add("EyesCannibal" + text);
			}
			else if (text2 == "EyesZombie")
			{
				this.eyesWideStrings.Add("EyesZombie" + text);
			}
			else
			{
				this.eyesWideStrings.Add("EyesWide" + text);
			}
		}
	}

	public Color32 chooseSkinColor(string agentName)
	{
		if (this.gc.serverPlayer || this.gc.clientControlling || this.agent.localPlayer || !(this.agent.name != "DummyAgent"))
		{
			if (agentName == "Gorilla" || (agentName != "Zombie" && ((this.gc.levelFeeling == "PlanetOfApes" && this.agent.isPlayer == 0 && !this.agent.isDummy && this.agent.agentName != "MechEmpty") || (this.gc.challenges.Contains("GorillaTown") && this.gc.levelType != "HomeBase" && this.agent.isPlayer == 0 && !this.agent.isDummy && !this.agent.inhuman && this.agent.agentName != "MechEmpty"))))
			{
				this.skinColorChoice = "GorillaSkin";
			}
			else if (agentName == "WerewolfB")
			{
				this.skinColorChoice = "WerewolfSkin";
			}
			else if (agentName == "MechFilled")
			{
				this.skinColorChoice = "MechSkin";
			}
			else if (agentName == "MechEmpty")
			{
				this.skinColorChoice = "MechSkin";
			}
			else if (agentName == "Robot")
			{
				this.skinColorChoice = "RobotSkin";
			}
			else if (agentName == "CopBot")
			{
				this.skinColorChoice = "CopBotSkin";
			}
			else if (agentName == "RobotPlayer")
			{
				this.skinColorChoice = "RobotPlayerSkin";
			}
			else if (agentName == "ButlerBot")
			{
				this.skinColorChoice = "ButlerBotSkin";
			}
			else if (agentName == "Alien")
			{
				this.skinColorChoice = "AlienSkin";
			}
			else if (agentName == "Vampire")
			{
				this.skinColorChoice = this.rnd.RandomSelect("VampireSkinColor", "SkinColors");
			}
			else if (agentName == "Zombie")
			{
				this.skinColorChoice = this.rnd.RandomSelect("ZombieSkinColor", "SkinColors");
			}
			else
			{
				this.skinColorChoice = this.rnd.RandomSelect("SkinColor", "SkinColors");
			}
			this.agent.oma.skinColor = this.agent.oma.convertColorToInt(this.skinColorChoice);
		}
		else
		{
			this.skinColorChoice = this.agent.oma.convertIntToColor(this.agent.oma.skinColor);
		}
		this.GetColorFromString(this.skinColorChoice, "Skin");
		this.skinColorName = this.skinColorChoice;
		return this.skinColor;
	}

	public void GetColorFromString(string colorChoice, string bodyPart)
	{
		Color32 color = Color.white;
		if (colorChoice != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(colorChoice);
			if (num <= 2344092557U)
			{
				if (num <= 1859367309U)
				{
					if (num <= 851310790U)
					{
						if (num <= 655783576U)
						{
							if (num != 45660623U)
							{
								if (num == 655783576U)
								{
									if (colorChoice == "GorillaSkin")
									{
										color = AgentHitbox.skinGorilla;
									}
								}
							}
							else if (colorChoice == "Brown")
							{
								color = AgentHitbox.brown;
							}
						}
						else if (num != 721696580U)
						{
							if (num == 851310790U)
							{
								if (colorChoice == "Grey")
								{
									color = AgentHitbox.grey;
								}
							}
						}
						else if (colorChoice == "Black")
						{
							color = AgentHitbox.black;
						}
					}
					else if (num <= 1769400016U)
					{
						if (num != 1055669224U)
						{
							if (num == 1769400016U)
							{
								if (colorChoice == "PinkSkin")
								{
									color = AgentHitbox.skinPink;
								}
							}
						}
						else if (colorChoice == "PaleSkin")
						{
							color = AgentHitbox.skinPale;
						}
					}
					else if (num != 1827351814U)
					{
						if (num == 1859367309U)
						{
							if (colorChoice == "ButlerBotSkin")
							{
								color = AgentHitbox.skinButlerBot;
							}
						}
					}
					else if (colorChoice == "White")
					{
						color = AgentHitbox.white;
					}
				}
				else if (num <= 2091880013U)
				{
					if (num <= 1920678155U)
					{
						if (num != 1897638649U)
						{
							if (num == 1920678155U)
							{
								if (colorChoice == "Orange")
								{
									color = AgentHitbox.orange;
								}
							}
						}
						else if (colorChoice == "Blonde")
						{
							color = AgentHitbox.blonde;
						}
					}
					else if (num != 2086290502U)
					{
						if (num == 2091880013U)
						{
							if (colorChoice == "WerewolfSkin")
							{
								color = AgentHitbox.skinWerewolf;
							}
						}
					}
					else if (colorChoice == "ZombieSkin4")
					{
						color = AgentHitbox.skinZombie4;
					}
				}
				else if (num <= 2136623359U)
				{
					if (num != 2119845740U)
					{
						if (num == 2136623359U)
						{
							if (colorChoice == "ZombieSkin3")
							{
								color = AgentHitbox.skinZombie3;
							}
						}
					}
					else if (colorChoice == "ZombieSkin2")
					{
						color = AgentHitbox.skinZombie2;
					}
				}
				else if (num != 2170178597U)
				{
					if (num == 2344092557U)
					{
						if (colorChoice == "Pink")
						{
							color = AgentHitbox.pink;
						}
					}
				}
				else if (colorChoice == "ZombieSkin1")
				{
					color = AgentHitbox.skinZombie1;
				}
			}
			else if (num <= 3080402321U)
			{
				if (num <= 3041473597U)
				{
					if (num <= 2840840028U)
					{
						if (num != 2743015548U)
						{
							if (num == 2840840028U)
							{
								if (colorChoice == "Green")
								{
									color = AgentHitbox.green;
								}
							}
						}
						else if (colorChoice == "Red")
						{
							color = AgentHitbox.red;
						}
					}
					else if (num != 3030100443U)
					{
						if (num == 3041473597U)
						{
							if (colorChoice == "AlienSkin")
							{
								color = AgentHitbox.skinAlien;
							}
						}
					}
					else if (colorChoice == "CopBotSkin")
					{
						color = AgentHitbox.skinCopBot;
					}
				}
				else if (num <= 3072329842U)
				{
					if (num != 3062020639U)
					{
						if (num == 3072329842U)
						{
							if (colorChoice == "GoldSkin")
							{
								color = AgentHitbox.skinGold;
							}
						}
					}
					else if (colorChoice == "Purple")
					{
						color = AgentHitbox.purple;
					}
				}
				else if (num != 3080343741U)
				{
					if (num == 3080402321U)
					{
						if (colorChoice == "MixedSkin")
						{
							color = AgentHitbox.skinMixed;
						}
					}
				}
				else if (colorChoice == "SuperPaleSkin")
				{
					color = AgentHitbox.skinSuperPale;
				}
			}
			else if (num <= 3868773078U)
			{
				if (num <= 3654151273U)
				{
					if (num != 3269103069U)
					{
						if (num == 3654151273U)
						{
							if (colorChoice == "Yellow")
							{
								color = AgentHitbox.yellow;
							}
						}
					}
					else if (colorChoice == "MechSkin")
					{
						color = AgentHitbox.skinMech;
					}
				}
				else if (num != 3713311123U)
				{
					if (num == 3868773078U)
					{
						if (colorChoice == "RobotSkin")
						{
							color = AgentHitbox.skinRobot;
						}
					}
				}
				else if (colorChoice == "LightBlackSkin")
				{
					color = AgentHitbox.skinLightBlack;
				}
			}
			else if (num <= 3990898019U)
			{
				if (num != 3923582957U)
				{
					if (num == 3990898019U)
					{
						if (colorChoice == "WhiteSkin")
						{
							color = AgentHitbox.skinWhite;
						}
					}
				}
				else if (colorChoice == "Blue")
				{
					color = AgentHitbox.blue;
				}
			}
			else if (num != 4009631243U)
			{
				if (num == 4072484357U)
				{
					if (colorChoice == "BlackSkin")
					{
						color = AgentHitbox.skinBlack;
					}
				}
			}
			else if (colorChoice == "RobotPlayerSkin")
			{
				color = AgentHitbox.skinRobotPlayer;
			}
		}
		if (bodyPart != null)
		{
			if (bodyPart == "Skin")
			{
				this.skinColor = color;
				return;
			}
			if (bodyPart == "Hair")
			{
				this.hairColor = color;
				return;
			}
			if (bodyPart == "Legs")
			{
				this.legsColor = color;
				return;
			}
			if (bodyPart == "Body")
			{
				this.bodyColor = color;
				return;
			}
			if (!(bodyPart == "Eyes"))
			{
				return;
			}
			this.eyesColor = color;
		}
	}

	public void SetUsesNewHead()
	{
		if (this.hairType == "GorillaHead" || this.hairType == "WerewolfHead" || this.hairType == "RobotHead" || this.hairType == "HologramHead" || this.hairType == "RobotPlayerHead" || this.hairType == "CopBotHead" || this.hairType == "ButlerBotHead" || this.hairType == "AlienHead" || this.agent.agentName == "MechEmpty")
		{
			if (this.hairType == "RobotPlayerHead" || this.hairType == "CopBotHead" || this.hairType == "ButlerBotHead")
			{
				this.headPiecePosY = 0.28f;
			}
			this.agent.usesNewHead = true;
			return;
		}
		this.agent.usesNewHead = false;
	}

	public string chooseHairType(string agentName)
	{
		try
		{
			if (this.gc.serverPlayer || this.gc.clientControlling || this.agent.localPlayer || !(this.agent.name != "DummyAgent"))
			{
				if ((this.gc.levelFeeling == "PlanetOfApes" && this.agent.isPlayer == 0 && !this.agent.isDummy && this.agent.agentName != "MechEmpty") || (this.gc.challenges.Contains("GorillaTown") && this.gc.levelType != "HomeBase" && this.agent.isPlayer == 0 && !this.agent.isDummy && !this.agent.inhuman && this.agent.agentName != "MechEmpty"))
				{
					this.hairType = "GorillaHead";
				}
				else if (this.agent.agentName != "Custom" || !this.agent.localPlayer)
				{
					this.hairType = this.rnd.RandomSelect(agentName + "_HairType", "HairTypes");
				}
				this.agent.oma.hairType = this.agent.oma.convertHairTypeToInt(this.hairType);
			}
			else
			{
				this.hairType = this.agent.oma.convertIntToHairType(this.agent.oma.hairType);
			}
		}
		catch
		{
			this.hairType = "NormalHigh";
		}
		return this.hairType;
	}

	public string chooseFacialHairType(string agentName)
	{
		using (List<RandomElement>.Enumerator enumerator = this.rnd.randomListTableStatic["CanHaveFacialHairStyles"].elementList.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.rName == this.hairType || (this.agent.isPlayer > 0 && this.gc.levelType != "Tutorial" && !this.gc.sessionDataBig.dailyRun && !this.agent.transforming && (!this.gc.fourPlayerMode || !this.agent.justSpawnedFourPlayer)))
				{
					this.canHaveFacialHair = true;
					break;
				}
			}
		}
		if (this.agent.agentName == "RobotPlayer" || this.agent.agentName == "Gorilla" || this.agent.agentName == "Assassin" || this.agent.agentName == "Slavemaster" || this.agent.agentName == "MechEmpty")
		{
			this.canHaveFacialHair = false;
		}
		if (this.canHaveFacialHair)
		{
			if (this.hasSetup)
			{
				goto IL_028B;
			}
			if (this.agent.agentName == "Werewolf")
			{
				this.facialHairType = "Beard";
				goto IL_028B;
			}
			try
			{
				if ((this.gc.serverPlayer || this.gc.clientControlling || this.agent.localPlayer || !(this.agent.name != "DummyAgent")) && this.agent.agentName != "Custom")
				{
					this.facialHairType = this.rnd.RandomSelect("FacialHairStyles", "HairTypes");
					this.agent.oma.facialHairType = this.agent.oma.convertFacialHairTypeToInt(this.facialHairType);
				}
				else
				{
					this.facialHairType = this.agent.oma.convertIntToFacialHairType(this.agent.oma.facialHairType);
				}
				goto IL_028B;
			}
			catch
			{
				this.facialHair.gameObject.SetActive(false);
				this.facialHairWB.gameObject.SetActive(false);
				goto IL_028B;
			}
		}
		this.facialHair.gameObject.SetActive(false);
		this.facialHairWB.gameObject.SetActive(false);
		this.facialHairType = "None";
		IL_028B:
		if (this.facialHairType == "None" || this.facialHairType == "" || this.facialHairType == null)
		{
			this.facialHair.gameObject.SetActive(false);
			this.facialHairWB.gameObject.SetActive(false);
		}
		else
		{
			this.facialHair.gameObject.SetActive(true);
			this.facialHairWB.gameObject.SetActive(true);
		}
		return this.facialHairType;
	}

	public Color32 chooseHairColor(string agentName, bool returnChosenColor)
	{
		string text;
		if (this.gc.serverPlayer || this.gc.clientControlling || this.agent.localPlayer || !(this.agent.name != "DummyAgent"))
		{
			try
			{
				text = this.rnd.RandomSelect(agentName + "_HairColor", "HairColors");
			}
			catch
			{
				text = "Brown";
			}
			if ((this.skinColorChoice == "BlackSkin" || this.skinColorChoice == "LightBlackSkin") && text != "Grey")
			{
				bool flag = true;
				using (List<RandomElement>.Enumerator enumerator = this.rnd.randomListTableStatic["WildColors"].elementList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.rName == text)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					text = "Black";
				}
			}
			this.agent.oma.hairColor = this.agent.oma.convertColorToInt(text);
		}
		else
		{
			text = this.agent.oma.convertIntToColor(this.agent.oma.hairColor);
		}
		this.GetColorFromString(text, "Hair");
		this.hairColorName = text;
		this.facialHairColor = this.hairColor;
		this.facialHairColorName = this.hairColorName;
		if (!returnChosenColor)
		{
			using (List<RandomElement>.Enumerator enumerator = this.rnd.randomListTableStatic["NotHairStyles"].elementList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.rName == this.hairType)
					{
						this.hairColor = AgentHitbox.white;
						this.hairColorName = "White";
						if (this.gc.serverPlayer)
						{
							this.agent.oma.hairColor = this.agent.oma.convertColorToInt("White");
							break;
						}
						break;
					}
				}
			}
		}
		return this.hairColor;
	}

	public void SetCantShowHairUnderHeadPiece()
	{
		this.gc.StartCoroutine(this.SetCantShowHairUnderHeadPiece2());
	}

	private IEnumerator SetCantShowHairUnderHeadPiece2()
	{
		while (!this.gc.randomSelection.loadedRandomness)
		{
			yield return null;
		}
		try
		{
			this.cantShowHairUnderHeadPiece = false;
			using (List<RandomElement>.Enumerator enumerator = this.rnd.randomListTableStatic["CantShowUnderHeadPiece"].elementList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.rName == this.hairType)
					{
						this.cantShowHairUnderHeadPiece = true;
						break;
					}
				}
			}
			foreach (RandomElement randomElement in this.rnd.randomListTableStatic["NotHairStyles"].elementList)
			{
				if (randomElement.rName == this.hairType)
				{
					if (randomElement.rName != "Hoodie" && randomElement.rName != "AssassinMask")
					{
						this.notHairStyle2 = true;
						break;
					}
					break;
				}
			}
			yield break;
		}
		catch
		{
			string text = "Error in SetCantShowHairUnderHeadPiece for ";
			Agent agent = this.agent;
			Debug.LogError(text + ((agent != null) ? agent.ToString() : null) + " - " + this.agent.localPlayer.ToString());
			yield break;
		}
		yield break;
	}

	public void SetupFeatures()
	{
		if (this.gc.streamingWorld && this.agent.isPlayer == 0)
		{
			global::UnityEngine.Random.InitState(this.agent.streamingChunkObjectID);
		}
		this.MustRefresh();
		if (this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0 && this.agent.localPlayer)
		{
			this.hasSetup = false;
		}
		if (this.agent.zombified)
		{
			if (this.agent.wasPossessed)
			{
				this.hasSetup = false;
			}
			if (this.agent.agentOriginalName == "" || this.agent.agentOriginalName == null || this.agent.agentOriginalName.Contains("Playerr"))
			{
				this.agent.agentOriginalName = "Zombie";
			}
			else if (this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0 && !this.gc.loadComplete)
			{
				this.agent.agentOriginalName = "Zombie";
			}
		}
		bool flag = false;
		if (this.agent.agentName == "Custom" && this.agent.customCharacterData != null)
		{
			using (List<RandomElement>.Enumerator enumerator = this.rnd.randomListTableStatic["NotHairStyles"].elementList.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.rName == this.agent.customCharacterData.hairType)
					{
						flag = true;
					}
				}
			}
		}
		if (this.agent.agentName == "Custom")
		{
			this.hasSetup = true;
		}
		if (!this.hasSetup)
		{
			this.canHaveFacialHair = false;
			this.cantShowHairUnderHeadPiece = false;
			if (!(this.agent.agentName == "Custom") || this.agent.isPlayer == 0)
			{
				this.chooseSkinColor(this.agent.agentName);
			}
			if (!(this.agent.agentName == "Custom") || !flag)
			{
				if (!this.agent.zombified || !(this.agent.agentOriginalName != "Zombie"))
				{
					this.chooseHairType(this.agent.agentName);
				}
				else if (this.agent.zombified && this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0 && !this.gc.loadComplete)
				{
					this.chooseHairType(this.agent.agentName);
				}
			}
		}
		if ((this.agent.agentName == "Custom" || (this.agent.agentOriginalName == "Custom" && !this.gc.challenges.Contains("NewCharacterEveryLevel"))) && this.agent.isPlayer != 0)
		{
			this.chooseFacialHairType(this.agent.agentName);
		}
		else if (!this.agent.zombified || !(this.agent.agentOriginalName != "Zombie"))
		{
			this.chooseFacialHairType(this.agent.agentName);
		}
		else if (this.agent.zombified && this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0 && !this.gc.loadComplete)
		{
			this.chooseFacialHairType(this.agent.agentName);
		}
		this.SetCantShowHairUnderHeadPiece();
		if (!this.hasSetup && (!(this.agent.agentName == "Custom") || (!flag && !(this.gc.levelType == "HomeBase"))))
		{
			if (!this.agent.zombified || !(this.agent.agentOriginalName != "Zombie"))
			{
				this.chooseHairColor(this.agent.agentName, false);
			}
			else if (this.agent.zombified && this.gc.challenges.Contains("NewCharacterEveryLevel") && this.agent.isPlayer != 0 && !this.gc.loadComplete)
			{
				this.chooseHairColor(this.agent.agentName, false);
			}
		}
		if (this.agent.isPlayer > 0 && !this.hasSetup && this.agent.localPlayer && !this.gc.fourPlayerMode)
		{
			this.gc.sessionDataBig.hairType[this.agent.isPlayer] = this.hairType;
			this.gc.sessionDataBig.hairColor[this.agent.isPlayer] = this.hairColorName;
			this.gc.sessionDataBig.facialHairColor[this.agent.isPlayer] = this.facialHairColorName;
			this.gc.sessionDataBig.facialHairType[this.agent.isPlayer] = this.facialHairType;
			this.gc.sessionDataBig.skinColor[this.agent.isPlayer] = this.skinColorName;
			this.gc.sessionDataBig.hairColor32[this.agent.isPlayer] = this.hairColor;
			this.gc.sessionDataBig.facialHairColor32[this.agent.isPlayer] = this.facialHairColor;
			this.gc.sessionDataBig.skinColor32[this.agent.isPlayer] = this.skinColor;
		}
		try
		{
			this.objectSprite.SetRenderer("Off");
		}
		catch
		{
		}
		this.SetUsesNewHead();
	}

	public void ChangeHitBox(string myHitboxType)
	{
		if (this.hitBoxType != myHitboxType)
		{
			if (myHitboxType != null)
			{
				if (!(myHitboxType == "Normal"))
				{
					if (myHitboxType == "Dead")
					{
						this.agent.agentColliderNormalGo.SetActive(false);
						this.agent.agentColliderDeadGo.SetActive(true);
						if (!this.gc.consoleVersion)
						{
							this.agent.agentMouseBoxNormal.gameObject.SetActive(false);
							this.agent.agentMouseBoxDead.gameObject.SetActive(true);
						}
					}
				}
				else
				{
					this.agent.agentColliderNormalGo.SetActive(true);
					this.agent.agentColliderDeadGo.SetActive(false);
					if (!this.gc.consoleVersion)
					{
						this.agent.agentMouseBoxNormal.gameObject.SetActive(true);
						this.agent.agentMouseBoxDead.gameObject.SetActive(false);
					}
				}
			}
			this.hitBoxType = myHitboxType;
		}
	}

	public void PlayWholeBodyAnim(string animType)
	{
		this.wholeBodyAnim.enabled = true;
		this.wholeBodyAnim.Play(animType, -1, 0f);
		this.wholeBodyAnimType = animType;
		this.wholeBodyAnim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		if ((animType == "Dead" || animType == "Sleep" || animType == "Sit") && this.gc.loadCompleteReally && this.go.activeSelf)
		{
			base.StartCoroutine(this.PlayWholeBodyAnim2());
		}
	}

	private IEnumerator PlayWholeBodyAnim2()
	{
		yield return null;
		yield return null;
		if (this.wholeBodyAnimType == "Dead" || this.wholeBodyAnimType == "Sleep" || this.wholeBodyAnimType == "Sit")
		{
			this.wholeBodyAnim.enabled = false;
			this.wholeBodyAnim.cullingMode = AnimatorCullingMode.CullCompletely;
		}
		yield break;
	}

	public void MustRefresh()
	{
		this.mustRefresh = true;
	}

	public void UpdateAnim()
	{
		if (!this.didSetup || this.gc.levelEditing)
		{
			return;
		}
		if (!this.agent.dead && (this.prevDir != this.agent.playerDir || this.mustRefresh))
		{
			this.prevDir = this.agent.playerDir;
			if (this.facialHairType == "None")
			{
				if (!this.facialHairClear)
				{
					this.facialHair.SetSprite(this.facialHair.GetSpriteIdByName(this.facialHairType + this.agent.playerDir));
					this.facialHairClear = true;
				}
			}
			else
			{
				this.facialHair.SetSprite(this.facialHair.GetSpriteIdByName(this.facialHairType + this.agent.playerDir));
				this.facialHairClear = false;
			}
			bool flag = false;
			try
			{
				if (this.agent.inventory.equippedArmorHead == null)
				{
					if (this.agent.inventory.defaultArmorHead == null)
					{
						if (!this.headpieceClear)
						{
							this.headPiece.SetSprite("Clear");
							this.headpieceClear = true;
						}
						this.hairClear = false;
					}
					else
					{
						this.headpieceClear = false;
						if (this.gc.chineseVersion)
						{
							if (this.agent.inventory.defaultArmorHead.invItemName == "CopHat" || this.agent.inventory.defaultArmorHead.invItemName == "Cop2Hat")
							{
								this.headPiece.SetSprite(this.headPiece.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "_Chinese" + this.agent.playerDir));
							}
							else
							{
								this.headPiece.SetSprite(this.headPiece.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + this.agent.playerDir));
							}
						}
						else
						{
							this.headPiece.SetSprite(this.headPiece.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + this.agent.playerDir));
						}
						if (this.agent.inventory.defaultArmorHead.behindHair && !this.notHairStyle2)
						{
							this.headPieceTr.position = new Vector3(this.headPieceTr.position.x, this.headPieceTr.position.y, this.hairTR.position.z + 1E-06f);
						}
						else
						{
							this.headPieceTr.position = new Vector3(this.headPieceTr.position.x, this.headPieceTr.position.y, this.hairTR.position.z - 2E-06f);
						}
						if (this.headPiecePosY != 0.16f)
						{
							this.headPieceTr.localPosition = new Vector3(this.headPieceTr.localPosition.x, this.headPiecePosY, this.headPieceTr.localPosition.z);
						}
						if (this.agent.inventory.defaultArmorHead.cantShowHairAtAll)
						{
							flag = true;
							if (!this.hairClear)
							{
								this.hair.SetSprite("Clear");
								this.hairClear = true;
							}
						}
						else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.defaultArmorHead.cantShowHair)
						{
							this.hairClear = false;
							flag = true;
							if (this.hair.GetSpriteIdByName(this.hairType + this.agent.playerDir + "_U") == 0)
							{
								this.hair.SetSprite(this.hair.GetSpriteIdByName(this.hairType + this.agent.playerDir));
							}
							else
							{
								this.hair.SetSprite(this.hair.GetSpriteIdByName(this.hairType + this.agent.playerDir + "_U"));
							}
						}
					}
				}
				else if (this.headPiece.GetSpriteIdByName(this.agent.inventory.equippedArmorHead.invItemName + this.agent.playerDir) == 0)
				{
					if (!this.headpieceClear)
					{
						this.headPiece.SetSprite("Clear");
						this.headpieceClear = true;
					}
				}
				else
				{
					this.headpieceClear = false;
					this.headPiece.SetSprite(this.headPiece.GetSpriteIdByName(this.agent.inventory.equippedArmorHead.invItemName + this.agent.playerDir));
					if (this.agent.inventory.equippedArmorHead.behindHair && !this.notHairStyle2)
					{
						this.headPieceTr.position = new Vector3(this.headPieceTr.position.x, this.headPieceTr.position.y, this.hairTR.position.z + 1E-06f);
					}
					else
					{
						this.headPieceTr.position = new Vector3(this.headPieceTr.position.x, this.headPieceTr.position.y, this.hairTR.position.z - 2E-06f);
					}
					if (this.headPiecePosY != 0.16f)
					{
						this.headPieceTr.localPosition = new Vector3(this.headPieceTr.localPosition.x, this.headPiecePosY, this.headPieceTr.localPosition.z);
					}
					if (this.agent.inventory.equippedArmorHead.cantShowHairAtAll)
					{
						flag = true;
						if (!this.hairClear)
						{
							this.hair.SetSprite("Clear");
							this.hairClear = true;
						}
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.equippedArmorHead.cantShowHair)
					{
						this.hairClear = false;
						flag = true;
						this.hair.SetSprite(this.hair.GetSpriteIdByName(this.hairType + this.agent.playerDir + "_U"));
					}
				}
			}
			catch
			{
				Debug.Log("CATCH?");
			}
			if (!flag)
			{
				this.hair.SetSprite(this.hair.GetSpriteIdByName(this.hairType + this.agent.playerDir));
			}
			int num = 0;
			string text = this.agent.playerDir;
			if (text != null)
			{
				uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num2 <= 1778557231U)
				{
					if (num2 <= 937851900U)
					{
						if (num2 != 702965234U)
						{
							if (num2 == 937851900U)
							{
								if (text == "NE")
								{
									num = 1;
								}
							}
						}
						else if (text == "NW")
						{
							num = 7;
						}
					}
					else if (num2 != 1543670565U)
					{
						if (num2 == 1778557231U)
						{
							if (text == "SW")
							{
								num = 5;
							}
						}
					}
					else if (text == "SE")
					{
						num = 3;
					}
				}
				else if (num2 <= 3406561745U)
				{
					if (num2 != 3222007936U)
					{
						if (num2 == 3406561745U)
						{
							if (text == "N")
							{
								num = 0;
							}
						}
					}
					else if (text == "E")
					{
						num = 2;
					}
				}
				else if (num2 != 3524005078U)
				{
					if (num2 == 3591115554U)
					{
						if (text == "S")
						{
							num = 4;
						}
					}
				}
				else if (text == "W")
				{
					num = 6;
				}
			}
			try
			{
				if (this.agent.objectMult.gettingBitByAgent != null || this.agent.aboutToCombust || this.agent.electrocuted)
				{
					this.eyes.SetSprite(this.eyes.GetSpriteIdByName(this.eyesWideStrings[num]));
					this.eyesClear = false;
				}
				else if (this.agent.bitingAgent != null || this.agent.gettingArrestedByAgent != null)
				{
					this.eyes.SetSprite(this.eyes.GetSpriteIdByName(this.eyesNarrowStrings[num]));
					this.eyesClear = false;
				}
				else
				{
					this.eyes.SetSprite(this.eyes.GetSpriteIdByName(this.eyesStrings[num]));
					this.eyesClear = false;
				}
				if ((this.agent.playerDir == "NE" || this.agent.playerDir == "NW" || this.agent.playerDir == "N") && !this.eyesClear)
				{
					this.eyes.SetSprite(this.eyes.GetSpriteIdByName("Clear"));
					this.eyesClear = true;
				}
				this.head.SetSprite(this.head.GetSpriteIdByName(this.headStrings[num]));
				this.body.SetSprite(this.body.GetSpriteIdByName(this.agentBodyStrings[num]));
				if (this.gc.debugMode && this.agent.agentName.Contains("Playerr"))
				{
					this.body.SetSprite(this.body.GetSpriteIdByName("Generic" + this.agent.playerDir));
				}
				this.ChangeHitBox("Normal");
			}
			catch
			{
				Debug.LogError("Error in EyesString, HeadStrings etc. " + num.ToString());
			}
		}
		int num3 = this.wholeBodyMode;
		if (this.agent.dead)
		{
			if (this.wholeBodyMode != 1 || (this.mustRefresh && !this.agent.onCameraOnce2) || (this.wholeBodyMode == 1 && (this.agent.dancing || this.agent.Tripped() || this.agent.oma.sittingDir != 0 || this.agent.justDied)))
			{
				this.headAnim.gameObject.SetActive(false);
				this.bodyAnim.gameObject.SetActive(false);
				this.armsAnim.gameObject.SetActive(false);
				this.legsAnim.gameObject.SetActive(false);
				this.bodyH.gameObject.SetActive(false);
				if (!this.agent.disappeared)
				{
					this.wholeBodyGo.SetActive(true);
					this.wholeBodyGo.transform.localPosition = Vector3.zero;
				}
				this.SetWBSprites();
				this.agent.dancing = false;
				this.agent.tripped = false;
				this.agent.trippedLocal = false;
				this.agent.oma.sittingDir = 0;
				if (this.agent.tr.eulerAngles.z >= 90f && this.agent.tr.eulerAngles.z < 270f)
				{
					this.wholeBodyAnim.transform.localScale = new Vector3(-1f, 1f, 1f);
				}
				else
				{
					this.wholeBodyAnim.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				if (this.agent.FellInHole())
				{
					if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
					{
						this.agent.playerIdentifier.SetActive(false);
					}
					if ((!this.agent.justDied || this.wholeBodyMode != 1) && !this.agent.disappeared)
					{
						this.wholeBodyGo.SetActive(true);
						this.wholeBodyGo.transform.localPosition = Vector3.zero;
						this.wholeBodyAnim.speed = 0.5f;
						if (this.agent.gun.visibleGun != null)
						{
							this.agent.gun.HideGun();
						}
						this.PlayWholeBodyAnim("Falling");
					}
				}
				else if (this.agent.arrested)
				{
					this.wholeBodyAnim.speed = 1f;
					if (this.agent.KnockedOut())
					{
						this.PlayWholeBodyAnim("ArrestedJump");
					}
					else
					{
						this.PlayWholeBodyAnim("Arrested");
					}
					this.ChangeHitBox("Dead");
				}
				else
				{
					this.wholeBodyAnim.speed = 1f;
					this.PlayWholeBodyAnim("Dead");
					this.ChangeHitBox("Dead");
				}
			}
			this.wholeBodyMode = 1;
		}
		else if (this.agent.sleeping && this.agent.objectMult.gettingBitByAgent == null)
		{
			if (this.wholeBodyMode != 1 || (this.mustRefresh && !this.agent.onCameraOnce2))
			{
				this.wholeBodyMode = 1;
				this.headAnim.gameObject.SetActive(false);
				this.bodyAnim.gameObject.SetActive(false);
				this.armsAnim.gameObject.SetActive(false);
				this.legsAnim.gameObject.SetActive(false);
				this.bodyH.gameObject.SetActive(false);
				this.wholeBodyGo.SetActive(true);
				this.wholeBodyGo.transform.localPosition = Vector3.zero;
				this.SetWBSprites();
				if (this.agent.tr.eulerAngles.z >= 90f && this.agent.tr.eulerAngles.z < 270f)
				{
					this.wholeBodyAnim.transform.localScale = new Vector3(-1f, 1f, 1f);
				}
				else
				{
					this.wholeBodyAnim.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				this.wholeBodyAnim.speed = 1f;
				this.PlayWholeBodyAnim("Sleep");
				this.ChangeHitBox("Dead");
			}
		}
		else if (this.agent.oma.sittingDir != 0 && this.agent.objectMult.gettingBitByAgent == null)
		{
			if (this.wholeBodyMode != 1 || (this.mustRefresh && !this.agent.onCameraOnce2))
			{
				this.wholeBodyMode = 1;
				this.headAnim.gameObject.SetActive(false);
				this.bodyAnim.gameObject.SetActive(false);
				this.armsAnim.gameObject.SetActive(false);
				this.legsAnim.gameObject.SetActive(false);
				this.bodyH.gameObject.SetActive(false);
				this.wholeBodyGo.SetActive(true);
				this.wholeBodyGo.transform.localPosition = Vector3.zero;
				this.SetWBSprites();
				this.wholeBodyAnim.speed = 1f;
				string text2 = "S";
				switch (this.agent.oma.sittingDir)
				{
				case 1:
					text2 = "N";
					break;
				case 2:
					text2 = "S";
					break;
				case 3:
					text2 = "E";
					break;
				case 4:
					text2 = "W";
					break;
				}
				this.PlayWholeBodyAnim("Sit-" + text2);
			}
		}
		else if (this.agent.Tripped())
		{
			if (this.wholeBodyMode != 1 || (this.mustRefresh && !this.agent.onCameraOnce2) || (this.wholeBodyMode == 1 && (this.agent.dancing || this.agent.oma.sittingDir != 0)))
			{
				this.wholeBodyMode = 1;
				this.headAnim.gameObject.SetActive(false);
				this.bodyAnim.gameObject.SetActive(false);
				this.armsAnim.gameObject.SetActive(false);
				this.legsAnim.gameObject.SetActive(false);
				this.bodyH.gameObject.SetActive(false);
				this.wholeBodyGo.SetActive(true);
				this.wholeBodyGo.transform.localPosition = Vector3.zero;
				this.SetWBSprites();
				if (this.agent.tr.eulerAngles.z >= 90f && this.agent.tr.eulerAngles.z < 270f)
				{
					this.wholeBodyAnim.transform.localScale = new Vector3(-1f, 1f, 1f);
				}
				else
				{
					this.wholeBodyAnim.transform.localScale = new Vector3(1f, 1f, 1f);
				}
				this.wholeBodyAnim.speed = 1f;
				this.PlayWholeBodyAnim("BodyFly");
				this.ChangeHitBox("Dead");
			}
		}
		else if (this.agent.dancing && this.agent.objectMult.gettingBitByAgent == null)
		{
			if (this.wholeBodyMode != 1 || (this.mustRefresh && !this.agent.onCameraOnce2) || (this.wholeBodyMode == 1 && this.agent.Tripped()))
			{
				this.wholeBodyMode = 1;
				this.headAnim.gameObject.SetActive(false);
				this.bodyAnim.gameObject.SetActive(false);
				this.armsAnim.gameObject.SetActive(false);
				this.legsAnim.gameObject.SetActive(false);
				this.bodyH.gameObject.SetActive(false);
				this.wholeBodyGo.SetActive(true);
				this.wholeBodyGo.transform.localPosition = Vector3.zero;
				this.SetWBSprites();
				this.wholeBodyAnim.speed = 0.5f;
				this.PlayWholeBodyAnim("Dance");
			}
		}
		else if (this.agent.FellInHole())
		{
			if (this.wholeBodyMode != 1 || (this.mustRefresh && !this.agent.onCameraOnce2))
			{
				this.wholeBodyMode = 1;
				this.headAnim.gameObject.SetActive(false);
				this.bodyAnim.gameObject.SetActive(false);
				this.armsAnim.gameObject.SetActive(false);
				this.legsAnim.gameObject.SetActive(false);
				this.bodyH.gameObject.SetActive(false);
				this.wholeBodyGo.SetActive(true);
				this.wholeBodyGo.SetActive(true);
				this.wholeBodyGo.transform.localPosition = Vector3.zero;
				this.SetWBSprites();
				this.wholeBodyAnim.speed = 0.5f;
				if (this.agent.gun.visibleGun != null)
				{
					this.agent.gun.HideGun();
				}
				this.PlayWholeBodyAnim("Falling");
				if ((this.gc.coopMode || this.gc.fourPlayerMode || this.gc.multiplayerMode) && this.agent.isPlayer > 0 && this.agent.playerIdentifier != null)
				{
					this.agent.playerIdentifier.SetActive(false);
				}
			}
		}
		else if (this.agent.underBox || this.agent.statusEffects.justTempExitedBox)
		{
			this.wholeBodyMode = 1;
			this.headAnim.gameObject.SetActive(false);
			this.bodyAnim.gameObject.SetActive(false);
			this.armsAnim.gameObject.SetActive(false);
			this.legsAnim.gameObject.SetActive(false);
			this.bodyH.gameObject.SetActive(false);
		}
		else if ((this.agent.walking || this.agent.chargingForward) && !this.agent.objectMult.chargingSpecialCharge && (!this.agent.tempDontMove || this.agent.isPlayer != 0))
		{
			if (this.wholeBodyMode == 1)
			{
				this.wholeBodyMode = 2;
				this.headAnim.gameObject.SetActive(true);
				this.bodyAnim.gameObject.SetActive(true);
				this.armsAnim.gameObject.SetActive(true);
				this.legsAnim.gameObject.SetActive(true);
				this.bodyH.gameObject.SetActive(true);
				this.wholeBodyGo.SetActive(false);
			}
			this.legsAnim.SetBool("Walking", true);
			this.headAnim.SetBool("Walking", true);
			if (!this.gotRollerSkating)
			{
				this.gotRollerSkating = true;
				if (this.agent.statusEffects.hasTrait("RollerSkates") || this.agent.statusEffects.hasTrait("RollerSkates2"))
				{
					this.rollerSkating = true;
				}
				else
				{
					this.rollerSkating = false;
				}
			}
			float walkSpeedAnim = this.GetWalkSpeedAnim();
			if (this.agent.isOperating)
			{
				this.armsAnim.SetBool("Operating", true);
				this.armsAnim.SetBool("Walking", false);
				this.armsAnim.speed = 3f;
			}
			else
			{
				this.armsAnim.SetBool("Operating", false);
				this.armsAnim.SetBool("Walking", true);
				this.armsAnim.speed = walkSpeedAnim;
			}
			this.legsAnim.speed = walkSpeedAnim;
			this.headAnim.speed = walkSpeedAnim;
			float num4 = 0f;
			int num5 = 0;
			string text = this.agent.playerDir;
			if (text != null)
			{
				uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num2 <= 1778557231U)
				{
					if (num2 <= 937851900U)
					{
						if (num2 != 702965234U)
						{
							if (num2 == 937851900U)
							{
								if (text == "NE")
								{
									num4 = 1f;
									num5 = 8;
								}
							}
						}
						else if (text == "NW")
						{
							num4 = 0.71428f;
							num5 = 6;
						}
					}
					else if (num2 != 1543670565U)
					{
						if (num2 == 1778557231U)
						{
							if (text == "SW")
							{
								num4 = 0.42857f;
								num5 = 4;
							}
						}
					}
					else if (text == "SE")
					{
						num4 = 0.14285f;
						num5 = 2;
					}
				}
				else if (num2 <= 3406561745U)
				{
					if (num2 != 3222007936U)
					{
						if (num2 == 3406561745U)
						{
							if (text == "N")
							{
								num4 = 0.85714f;
								num5 = 7;
							}
						}
					}
					else if (text == "E")
					{
						num4 = 0f;
						num5 = 1;
					}
				}
				else if (num2 != 3524005078U)
				{
					if (num2 == 3591115554U)
					{
						if (text == "S")
						{
							num4 = 0.28571f;
							num5 = 3;
						}
					}
				}
				else if (text == "W")
				{
					num4 = 0.57142f;
					num5 = 5;
				}
			}
			this.legsAnim.SetFloat("Dir", num4);
			this.armsAnim.SetInteger("Dir2", num5);
			this.ChangeHitBox("Normal");
		}
		else
		{
			if (this.wholeBodyMode == 1)
			{
				this.wholeBodyMode = 2;
				this.headAnim.gameObject.SetActive(true);
				this.bodyAnim.gameObject.SetActive(true);
				this.armsAnim.gameObject.SetActive(true);
				this.legsAnim.gameObject.SetActive(true);
				this.bodyH.gameObject.SetActive(true);
				this.wholeBodyGo.SetActive(false);
			}
			if (this.wholeBodyMode == 0)
			{
				this.legsAnim.SetBool("Walking", false);
				this.armsAnim.SetBool("Walking", false);
				this.headAnim.SetBool("Walking", false);
			}
			if (this.agent.objectMult.chargingSpecialCharge)
			{
				this.armsAnim.SetBool("Walking", true);
				this.armsAnim.speed = 5f;
				this.legsAnim.SetBool("Walking", true);
				this.legsAnim.speed = 5f;
				this.headAnim.SetBool("Walking", true);
				this.headAnim.speed = 5f;
			}
			else if (this.agent.isOperating)
			{
				this.armsAnim.SetBool("Operating", true);
				this.armsAnim.speed = 3f;
			}
			else if (this.wholeBodyMode == 0)
			{
				this.armsAnim.SetBool("Operating", false);
			}
			if (this.agent.talkText != null && this.agent.talkText.go.activeSelf)
			{
				this.headAnim.SetBool("Walking", true);
				if (Time.timeScale != 0f)
				{
					this.headAnim.speed = 5f / Time.timeScale;
				}
				else
				{
					this.headAnim.speed = 5f;
				}
			}
			if (this.gc.dialogueBox.talkingAgent == this.agent || this.agent.bitingAgent != null)
			{
				this.headAnim.SetBool("Walking", true);
				if (Time.timeScale != 0f)
				{
					this.headAnim.speed = 5f / Time.timeScale;
				}
				else
				{
					this.headAnim.speed = 5f;
				}
			}
			float num6 = 0f;
			int num7 = 0;
			string text = this.agent.playerDir;
			if (text != null)
			{
				uint num2 = <PrivateImplementationDetails>.ComputeStringHash(text);
				if (num2 <= 1778557231U)
				{
					if (num2 <= 937851900U)
					{
						if (num2 != 702965234U)
						{
							if (num2 == 937851900U)
							{
								if (text == "NE")
								{
									num6 = 1f;
									num7 = 8;
								}
							}
						}
						else if (text == "NW")
						{
							num6 = 0.71428f;
							num7 = 6;
						}
					}
					else if (num2 != 1543670565U)
					{
						if (num2 == 1778557231U)
						{
							if (text == "SW")
							{
								num6 = 0.42857f;
								num7 = 4;
							}
						}
					}
					else if (text == "SE")
					{
						num6 = 0.14285f;
						num7 = 2;
					}
				}
				else if (num2 <= 3406561745U)
				{
					if (num2 != 3222007936U)
					{
						if (num2 == 3406561745U)
						{
							if (text == "N")
							{
								num6 = 0.85714f;
								num7 = 7;
							}
						}
					}
					else if (text == "E")
					{
						num6 = 0f;
						num7 = 1;
					}
				}
				else if (num2 != 3524005078U)
				{
					if (num2 == 3591115554U)
					{
						if (text == "S")
						{
							num6 = 0.28571f;
							num7 = 3;
						}
					}
				}
				else if (text == "W")
				{
					num6 = 0.57142f;
					num7 = 5;
				}
			}
			if (this.wholeBodyMode == 0)
			{
				this.legsAnim.SetFloat("Dir", num6);
				this.armsAnim.SetInteger("Dir2", num7);
			}
			this.ChangeHitBox("Normal");
		}
		if (this.agent.frozen)
		{
			this.headAnim.speed = 0f;
			this.bodyAnim.speed = 0f;
			this.armsAnim.speed = 0f;
			this.legsAnim.speed = 0f;
		}
		else
		{
			if (this.armsAnim.speed == 0f)
			{
				this.armsAnim.speed = 1f;
			}
			if (this.legsAnim.speed == 0f)
			{
				this.legsAnim.speed = 1f;
			}
			if (this.headAnim.speed == 0f)
			{
				this.headAnim.speed = 1f;
			}
			if (this.bodyAnim.speed == 0f)
			{
				this.bodyAnim.speed = 1f;
			}
		}
		if (num3 == 0 && this.wholeBodyMode == 1 && this.agent.interactingAgent != null && !this.agent.sleeping && this.agent.oma.sittingDir == 0 && !this.agent.dancing)
		{
			this.agent.StopInteraction();
		}
		if (this.wholeBodyMode == 2)
		{
			this.wholeBodyMode = 0;
		}
		if (this.curPlayerDir != this.agent.playerDir || this.mustRefresh)
		{
			this.objectSprite.spriteRendererDirty = true;
			this.objectSprite.RefreshRenderer();
			this.mustRefresh = false;
		}
		this.curPlayerDir = this.agent.playerDir;
	}

	public void SetWBSprites()
	{
		if (this.agent.dancing && !this.agent.dead)
		{
			this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "S"));
			this.facialHairWB.SetSprite(this.facialHair.GetSpriteIdByName(this.facialHairType + "S"));
			if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "_ChineseS"));
				}
				else
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "S"));
				}
			}
			else
			{
				this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "S"));
			}
			string text = "Eyes";
			if (this.agent.agentName == "Custom")
			{
				if (this.agent.customCharacterData != null && this.agent.customCharacterData.eyesType != "" && this.agent.customCharacterData.eyesType != null)
				{
					text = this.agent.customCharacterData.eyesType;
				}
			}
			else if (this.agent.agentName == "Cannibal")
			{
				text = "EyesCannibal";
			}
			else if (this.agent.agentName == "Zombie")
			{
				text = "EyesZombie";
			}
			if (text == "EyesCannibal")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesCannibalS"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadCannibalS"));
			}
			else if (text == "EyesZombie")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesZombieS"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadS"));
			}
			else
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesS"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadS"));
			}
			if (this.agent.agentName == "Custom")
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.customCharacterData.bodyType + "S"));
			}
			else if (this.agent.agentName == "Zombie")
			{
				if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
					this.agent.agentHitboxScript.SetShirtless(true);
					this.agent.agentHitboxScript.SetPantsless(true);
					this.agent.oma.defaultSwimming = true;
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentOriginalName + "S"));
				}
			}
			else if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
				this.agent.agentHitboxScript.SetShirtless(true);
				this.agent.agentHitboxScript.SetPantsless(true);
				this.agent.oma.defaultSwimming = true;
			}
			else if (this.agent.mechFilled)
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName("MechS"));
			}
			else if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "_ChineseS"));
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "S"));
				}
			}
			else
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "S"));
			}
			this.arm1WB.SetSprite(this.arm1.spriteId);
			bool flag = false;
			if (this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
			{
				this.arm2WB.SetSprite(this.arm2WB.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee"));
				if (!this.agent.rogueVisionInvisible && (!this.agent.invisible || this.agent.isPlayer != 0 || this.agent.hasEmployer || this.agent.oma.mindControlled))
				{
					this.arm2WB.color = Color.white;
				}
				flag = true;
			}
			if (!flag)
			{
				this.arm2WB.SetSprite(this.arm2.spriteId);
			}
			this.leg1WB.SetSprite(this.leg1.spriteId);
			this.leg2WB.SetSprite(this.leg2.spriteId);
			this.footwear1WB.SetSprite(this.footwear1.spriteId);
			this.footwear2WB.SetSprite(this.footwear2.spriteId);
		}
		else if (this.agent.oma.sittingDir != 0 && !this.agent.dead)
		{
			string text2 = "S";
			switch (this.agent.oma.sittingDir)
			{
			case 1:
				text2 = "N";
				break;
			case 2:
				text2 = "S";
				break;
			case 3:
				text2 = "E";
				break;
			case 4:
				text2 = "W";
				break;
			}
			this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + text2));
			this.facialHairWB.SetSprite(this.facialHair.GetSpriteIdByName(this.facialHairType + text2));
			if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "_Chinese" + text2));
				}
				else
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + text2));
				}
			}
			else
			{
				this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + text2));
			}
			string text3 = "Eyes";
			if (this.agent.agentName == "Custom")
			{
				if (this.agent.customCharacterData != null && this.agent.customCharacterData.eyesType != "" && this.agent.customCharacterData.eyesType != null)
				{
					text3 = this.agent.customCharacterData.eyesType;
				}
			}
			else if (this.agent.agentName == "Cannibal")
			{
				text3 = "EyesCannibal";
			}
			else if (this.agent.agentName == "Zombie")
			{
				text3 = "EyesZombie";
			}
			if (text3 == "EyesCannibal")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesCannibal" + text2));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadCannibal" + text2));
			}
			else if (text3 == "EyesZombie")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesZombie" + text2));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("Head" + text2));
			}
			else
			{
				if (text2 == "NE" || text2 == "NW" || text2 == "N")
				{
					this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("Clear"));
				}
				else
				{
					this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("Eyes" + text2));
				}
				this.headWB.SetSprite(this.head.GetSpriteIdByName("Head" + text2));
			}
			if (this.agent.agentName == "Custom")
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.customCharacterData.bodyType + text2));
			}
			else if (this.agent.agentName == "Zombie")
			{
				if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
					this.agent.agentHitboxScript.SetShirtless(true);
					this.agent.agentHitboxScript.SetPantsless(true);
					this.agent.oma.defaultSwimming = true;
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentOriginalName + text2));
				}
			}
			else if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
				this.agent.agentHitboxScript.SetShirtless(true);
				this.agent.agentHitboxScript.SetPantsless(true);
				this.agent.oma.defaultSwimming = true;
			}
			else if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "_Chinese" + text2));
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + text2));
				}
			}
			else
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + text2));
			}
			this.arm1WB.SetSprite(this.arm1.spriteId);
			bool flag2 = false;
			if (this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
			{
				this.arm2WB.SetSprite(this.arm2WB.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee"));
				if (!this.agent.rogueVisionInvisible && (!this.agent.invisible || this.agent.isPlayer != 0 || this.agent.hasEmployer || this.agent.oma.mindControlled))
				{
					this.arm2WB.color = Color.white;
				}
				flag2 = true;
			}
			if (!flag2)
			{
				this.arm2WB.SetSprite(this.arm2.spriteId);
			}
			this.leg1WB.SetSprite(this.leg1.spriteId);
			this.leg2WB.SetSprite(this.leg2.spriteId);
			this.footwear1WB.SetSprite(this.footwear1.spriteId);
			this.footwear2WB.SetSprite(this.footwear2.spriteId);
		}
		else if (this.agent.arrested)
		{
			this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "E"));
			this.facialHairWB.SetSprite(this.facialHair.GetSpriteIdByName(this.facialHairType + "E"));
			if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "_ChineseE"));
				}
				else
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "E"));
				}
			}
			else
			{
				this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "E"));
			}
			if (this.agent.agentName == "Cannibal")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesCannibalE"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadCannibalE"));
			}
			else if (this.agent.agentName == "Zombie")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesDeadE"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadE"));
			}
			else if (this.agent.KnockedOut())
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesNarrowE"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadE"));
			}
			else
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesDeadE"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadE"));
			}
			if (this.agent.agentName == "Custom")
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.customCharacterData.bodyType + "E"));
			}
			else if (this.agent.agentName == "Zombie")
			{
				if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
					this.agent.agentHitboxScript.SetShirtless(true);
					this.agent.agentHitboxScript.SetPantsless(true);
					this.agent.oma.defaultSwimming = true;
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentOriginalName + "E"));
				}
			}
			else if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
				this.agent.agentHitboxScript.SetShirtless(true);
				this.agent.agentHitboxScript.SetPantsless(true);
				this.agent.oma.defaultSwimming = true;
			}
			else if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "_ChineseE"));
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "E"));
				}
			}
			else
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "E"));
			}
			this.arm1WB.SetSprite(this.arm1.spriteId);
			bool flag3 = false;
			if (this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
			{
				this.arm2WB.SetSprite(this.arm2WB.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee"));
				if (!this.agent.rogueVisionInvisible && (!this.agent.invisible || this.agent.isPlayer != 0 || this.agent.hasEmployer || this.agent.oma.mindControlled))
				{
					this.arm2WB.color = Color.white;
				}
				flag3 = true;
			}
			if (!flag3)
			{
				this.arm2WB.SetSprite(this.arm2.spriteId);
			}
			this.leg1WB.SetSprite(this.leg1.spriteId);
			this.leg2WB.SetSprite(this.leg2.spriteId);
			this.footwear1WB.SetSprite(this.footwear1.spriteId);
			this.footwear2WB.SetSprite(this.footwear2.spriteId);
			this.wholeBodyContainer.localEulerAngles = new Vector3(0f, 0f, 270f);
		}
		else
		{
			this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "SE"));
			this.facialHairWB.SetSprite(this.facialHair.GetSpriteIdByName(this.facialHairType + "SE"));
			if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "_ChineseSE"));
				}
				else
				{
					this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "SE"));
				}
			}
			else
			{
				this.headPieceWB.SetSprite(this.headPiece.GetSpriteIdByName(this.headPieceType + "SE"));
			}
			if (this.agent.agentName == "Cannibal")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesCannibalSE"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadCannibalSE"));
			}
			else if (this.agent.agentName == "Zombie")
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesDeadSE"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadSE"));
			}
			else
			{
				this.eyesWB.SetSprite(this.eyes.GetSpriteIdByName("EyesDeadSE"));
				this.headWB.SetSprite(this.head.GetSpriteIdByName("HeadSE"));
			}
			if (this.agent.agentName == "Custom")
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.customCharacterData.bodyType + "SE"));
			}
			else if (this.agent.agentName == "Zombie")
			{
				if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
					this.agent.agentHitboxScript.SetShirtless(true);
					this.agent.agentHitboxScript.SetPantsless(true);
					this.agent.oma.defaultSwimming = true;
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentOriginalName + "SE"));
				}
			}
			else if (this.agent.oma.defaultGoalCode == 30 || this.agent.oma.defaultSwimming)
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName("ShapeShifterS"));
				this.agent.agentHitboxScript.SetShirtless(true);
				this.agent.agentHitboxScript.SetPantsless(true);
				this.agent.oma.defaultSwimming = true;
			}
			else if (this.gc.chineseVersion)
			{
				if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "_ChineseSE"));
				}
				else
				{
					this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "SE"));
				}
			}
			else
			{
				this.bodyWB.SetSprite(this.body.GetSpriteIdByName(this.agent.agentName + "SE"));
			}
			this.arm1WB.SetSprite(this.arm1.spriteId);
			bool flag4 = false;
			if (this.agent.inventory.equippedSpecialAbility != null && this.agent.inventory.equippedSpecialAbility.specialMeleeTexture)
			{
				this.arm2WB.SetSprite(this.arm2WB.GetSpriteIdByName(this.agent.inventory.equippedSpecialAbility.invItemName + "Melee"));
				if (!this.agent.rogueVisionInvisible && (!this.agent.invisible || this.agent.isPlayer != 0 || this.agent.hasEmployer || this.agent.oma.mindControlled))
				{
					this.arm2WB.color = Color.white;
				}
				flag4 = true;
			}
			if (!flag4)
			{
				this.arm2WB.SetSprite(this.arm2.spriteId);
			}
			this.leg1WB.SetSprite(this.leg1.spriteId);
			this.leg2WB.SetSprite(this.leg2.spriteId);
			this.footwear1WB.SetSprite(this.footwear1.spriteId);
			this.footwear2WB.SetSprite(this.footwear2.spriteId);
			this.wholeBodyContainer.localEulerAngles = new Vector3(0f, 0f, 90f);
		}
		if (this.agent.dead)
		{
			this.heldItemWBRenderer.enabled = false;
		}
		else
		{
			this.heldItemWBRenderer.enabled = this.heldItemRenderer.enabled;
		}
		this.heldItemWB.SetSprite(this.heldItem.spriteId);
		if (this.agent.dancing)
		{
			if (this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
			{
				if (this.wholeBodyAnim.transform.localScale.x == 1f)
				{
					this.heldItemWB.transform.localPosition = new Vector3(Mathf.Abs(this.heldItem.transform.localPosition.x), this.heldItem.transform.localPosition.y, 1E-06f);
					this.heldItemWB.transform.localEulerAngles = new Vector3(0f, 0f, 295f);
				}
				else
				{
					this.heldItemWB.transform.localPosition = new Vector3(-Mathf.Abs(this.heldItem.transform.localPosition.x), this.heldItem.transform.localPosition.y, 1E-06f);
					this.heldItemWB.transform.localEulerAngles = new Vector3(0f, 0f, -295f);
				}
			}
			else if (this.wholeBodyAnim.transform.localScale.x == 1f)
			{
				this.heldItemWB.transform.localPosition = new Vector3(Mathf.Abs(this.heldItem.transform.localPosition.x), this.heldItem.transform.localPosition.y, 1E-06f);
				this.heldItemWB.transform.localEulerAngles = Vector3.zero;
			}
			else
			{
				this.heldItemWB.transform.localPosition = new Vector3(-Mathf.Abs(this.heldItem.transform.localPosition.x), this.heldItem.transform.localPosition.y, 1E-06f);
				this.heldItemWB.transform.localEulerAngles = Vector3.zero;
			}
			this.heldItemWB.transform.localScale = new Vector3(1f, 1f, 1f);
		}
		else if (this.agent.oma.sittingDir != 0)
		{
			string text4 = "S";
			switch (this.agent.oma.sittingDir)
			{
			case 1:
				text4 = "N";
				break;
			case 2:
				text4 = "S";
				break;
			case 3:
				text4 = "E";
				break;
			case 4:
				text4 = "W";
				break;
			}
			if (this.agent.inventory.equippedWeapon.itemType == "WeaponProjectile")
			{
				if (text4 == "N" || text4 == "W")
				{
					this.heldItemWB.transform.localPosition = new Vector3(-0.08f, this.heldItem.transform.localPosition.y, this.arm1WB.transform.localPosition.z + 1E-05f);
					this.heldItemWB.transform.localEulerAngles = new Vector3(0f, 0f, 65f);
					this.heldItemWB.transform.localScale = new Vector3(-1f, 1f, 1f);
				}
				else
				{
					this.heldItemWB.transform.localPosition = new Vector3(0.08f, this.heldItem.transform.localPosition.y, this.arm1WB.transform.localPosition.z + 1E-05f);
					this.heldItemWB.transform.localEulerAngles = new Vector3(0f, 0f, 295f);
					this.heldItemWB.transform.localScale = new Vector3(1f, 1f, 1f);
				}
			}
			else
			{
				this.heldItemWB.transform.localPosition = new Vector3(this.heldItem.transform.localPosition.x, this.heldItem.transform.localPosition.y, this.arm1WB.transform.localPosition.z + 1E-05f);
				this.heldItemWB.transform.localEulerAngles = Vector3.zero;
				this.heldItemWB.transform.localScale = new Vector3(1f, 1f, 1f);
			}
		}
		else
		{
			this.heldItemWB.transform.localPosition = new Vector3(0.08f, -0.16f, this.heldItemWB.transform.localPosition.z);
			this.heldItemWB.transform.localRotation = Quaternion.Euler(0f, 0f, 225f);
		}
		if (this.agent.arrested && this.agent.KnockedOut() && !this.eyesWBGO.activeSelf)
		{
			this.eyesWBGO.SetActive(true);
		}
		else if ((this.agent.sleeping || this.agent.KnockedOut()) && this.eyesWBGO.activeSelf && !this.agent.arrested)
		{
			this.eyesWBGO.SetActive(false);
		}
		else if (!this.agent.sleeping && !this.agent.KnockedOut() && !this.eyesWBGO.activeSelf)
		{
			this.eyesWBGO.SetActive(true);
		}
		try
		{
			if (this.agent.inventory.equippedArmorHead != null)
			{
				if (this.agent.dancing && !this.agent.dead)
				{
					this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.equippedArmorHead.invItemName + "S"));
					if (this.agent.inventory.equippedArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.equippedArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "S_U"));
					}
				}
				else if (this.agent.oma.sittingDir != 0 && !this.agent.dead)
				{
					string text5 = "S";
					switch (this.agent.oma.sittingDir)
					{
					case 1:
						text5 = "N";
						break;
					case 2:
						text5 = "S";
						break;
					case 3:
						text5 = "E";
						break;
					case 4:
						text5 = "W";
						break;
					}
					this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.equippedArmorHead.invItemName + text5));
					if (this.agent.inventory.equippedArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.equippedArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + text5 + "_U"));
					}
				}
				else if (this.agent.arrested)
				{
					this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.equippedArmorHead.invItemName + "E"));
					if (this.agent.inventory.equippedArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.equippedArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "E_U"));
					}
				}
				else
				{
					this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.equippedArmorHead.invItemName + "SE"));
					if (this.agent.inventory.equippedArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.equippedArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "SE_U"));
					}
				}
				if (this.agent.inventory.defaultArmorHead.behindHair && !this.notHairStyle2)
				{
					this.headPieceWB.transform.position = new Vector3(this.headPieceWBTr.position.x, this.headPieceWBTr.position.y, this.hairWBTR.position.z + 1E-06f);
				}
				else
				{
					this.headPieceWB.transform.position = new Vector3(this.headPieceWBTr.position.x, this.headPieceWBTr.position.y, this.hairWBTR.position.z - 2E-06f);
				}
			}
			else if (this.agent.inventory.defaultArmorHead == null)
			{
				this.headPieceWB.SetSprite("Clear");
			}
			else
			{
				if (this.agent.dancing && !this.agent.dead)
				{
					if (this.gc.chineseVersion)
					{
						if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "_ChineseS"));
						}
						else
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "S"));
						}
					}
					else
					{
						this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "S"));
					}
					if (this.agent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.defaultArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "S_U"));
					}
				}
				else if (this.agent.oma.sittingDir != 0 && !this.agent.dead)
				{
					string text6 = "S";
					switch (this.agent.oma.sittingDir)
					{
					case 1:
						text6 = "N";
						break;
					case 2:
						text6 = "S";
						break;
					case 3:
						text6 = "E";
						break;
					case 4:
						text6 = "W";
						break;
					}
					if (this.gc.chineseVersion)
					{
						if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "_Chinese" + text6));
						}
						else
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + text6));
						}
					}
					else
					{
						this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + text6));
					}
					if (this.agent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.defaultArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + text6 + "_U"));
					}
				}
				else if (this.agent.arrested)
				{
					if (this.gc.chineseVersion)
					{
						if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "_ChineseE"));
						}
						else
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "E"));
						}
					}
					else
					{
						this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "E"));
					}
					if (this.agent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.defaultArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "E_U"));
					}
				}
				else
				{
					if (this.gc.chineseVersion)
					{
						if (this.agent.agentName == "Cop" || this.agent.agentName == "Cop2" || this.agent.agentName == "Thief")
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "_ChineseSE"));
						}
						else
						{
							this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "SE"));
						}
					}
					else
					{
						this.headPieceWB.SetSprite(this.headPieceWB.GetSpriteIdByName(this.agent.inventory.defaultArmorHead.invItemName + "SE"));
					}
					if (this.agent.inventory.defaultArmorHead.cantShowHairAtAll)
					{
						this.hairWB.SetSprite("Clear");
					}
					else if (this.cantShowHairUnderHeadPiece && this.agent.inventory.defaultArmorHead.cantShowHair)
					{
						this.hairWB.SetSprite(this.hairWB.GetSpriteIdByName(this.hairType + "SE_U"));
					}
				}
				if (this.agent.inventory.defaultArmorHead.behindHair && !this.notHairStyle2)
				{
					this.headPieceWB.transform.position = new Vector3(this.headPieceWBTr.position.x, this.headPieceWBTr.position.y, this.hairWBTR.position.z + 1E-06f);
				}
				else
				{
					this.headPieceWB.transform.position = new Vector3(this.headPieceWBTr.position.x, this.headPieceWBTr.position.y, this.hairWBTR.position.z - 2E-06f);
				}
			}
		}
		catch
		{
		}
		this.objectSprite.flashTime = 0f;
	}

	public float GetWalkSpeedAnim()
	{
		if (this.rollerSkating)
		{
			return 1.5f;
		}
		float x = this.agent.agentSpriteTransform.localScale.x;
		if ((this.agent.objectMultPlayfield.clientHasControl || (!this.gc.serverPlayer && !this.agent.localPlayer && !this.gc.clientControlling)) && Time.deltaTime != 0f)
		{
			float num;
			if (this.agent.oma.mindControlled && this.gc.serverPlayer)
			{
				num = Vector2.Distance(this.agent.tr.position, this.agent.previousPositionMindControlled) / Time.deltaTime;
			}
			else
			{
				num = Vector2.Distance(this.agent.tr.position, this.agent.previousPositionTick) / Time.deltaTime;
			}
			return 1f + 1f * num / x;
		}
		return 1f + 1f * this.agent.rb.velocity.magnitude / x;
	}

	public void SetShirtless(bool isShirtless)
	{
		this.agent.shirtless = isShirtless;
		this.agent.oma.shirtless = isShirtless;
	}

	public void SetPantsless(bool isPantsless)
	{
		this.agent.pantsless = isPantsless;
		this.agent.oma.pantsless = isPantsless;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		this.HitAgent(other.gameObject, false);
	}

	public void HitAgent(GameObject hitObject, bool fromClient)
	{
		if (hitObject.CompareTag("AgentSprite"))
		{
			hitObject = hitObject.GetComponent<AgentColliderBox>().objectSprite.go;
			if (!this.objectList.Contains(hitObject) && this.gc.loadComplete && !this.gc.cinematic)
			{
				if (this.gc.serverPlayer && !this.agent.localPlayer && this.agent.isPlayer != 0 && !fromClient)
				{
					return;
				}
				Agent agent = hitObject.GetComponent<ObjectSprite>().agent;
				if (this.gc.multiplayerMode)
				{
					if (this.gc.serverPlayer && this.agent.isPlayer == 0 && agent.isPlayer > 0 && !agent.localPlayer)
					{
						return;
					}
					if (!this.gc.serverPlayer && this.agent.isPlayer == 0 && !agent.localPlayer)
					{
						return;
					}
					if (!this.gc.serverPlayer && this.agent.isPlayer > 0 && !this.agent.localPlayer && !agent.localPlayer)
					{
						return;
					}
				}
				if (agent.shrunk && !this.agent.shrunk && (this.agent.walking || this.agent.chargingForward) && (!agent.dead || agent.justDied) && !this.agent.ghost && !agent.ghost && !this.agent.dead && this.agent.DontHitAlignedCheck(agent))
				{
					if (this.agent.isPlayer != 0 && !this.agent.localPlayer)
					{
						agent.Damage(this.agent, false);
					}
					else
					{
						agent.Damage(this.agent, fromClient);
					}
					this.gc.ScreenShake(0.25f, 160f, this.agent.tr.position, this.agent);
					if ((this.agent.isPlayer > 0 && this.agent.localPlayer) || (agent.isPlayer > 0 && agent.localPlayer))
					{
						this.gc.FreezeFrames(2);
					}
					this.gc.spawnerMain.SpawnNoise(base.transform.position, 1f, null, null, this.agent);
					if (!this.gc.serverPlayer && this.agent.localPlayer)
					{
						this.agent.objectMult.CallCmdAgentTouchAgent(agent.objectNetID);
					}
				}
				else if (this.agent.statusEffects.hasStatusEffect("ElectroTouch"))
				{
					if ((!agent.dead || agent.justDied) && !agent.disappeared && !agent.ghost && this.agent.DontHitAlignedCheck(agent))
					{
						if (this.agent.zombified && agent.isPlayer == 0 && !agent.oma.bodyGuarded)
						{
							agent.zombieWhenDead = true;
						}
						int num;
						if (!this.touchRecentlyHitAgents.Contains(agent) && !fromClient)
						{
							if (this.agent.isPlayer != 0 && !this.agent.localPlayer)
							{
								agent.Damage(this.agent, false);
							}
							else
							{
								agent.Damage(this.agent, fromClient);
							}
							base.StartCoroutine(this.TouchRecentlyHit(agent));
							num = agent.damagedAmount;
						}
						else
						{
							num = agent.FindDamage(this.agent, false, true, false);
						}
						if (!fromClient)
						{
							agent.movement.KnockBackBullet(this.agent.go, (float)(num * 20), true, this.agent);
						}
						if ((this.agent.isPlayer > 0 && this.agent.localPlayer) || (agent.isPlayer > 0 && agent.localPlayer))
						{
							if (num >= 20)
							{
								this.gc.ScreenShake(0.25f, 160f, this.agent.tr.position, this.agent);
							}
							else if (agent.justDied)
							{
								this.gc.ScreenShake(0.25f, 160f, this.agent.tr.position, this.agent);
							}
							else
							{
								this.gc.ScreenShake(0.2f, 80f, this.agent.tr.position, this.agent);
							}
							this.gc.FreezeFrames(1);
						}
						this.gc.audioHandler.Play(this.agent, "ElectroZap");
						this.gc.spawnerMain.SpawnNoise(base.transform.position, 1f, null, null, this.agent);
						if (!this.gc.serverPlayer && this.agent.localPlayer)
						{
							this.agent.objectMultPlayfield.TempDisableNetworkTransform(agent);
							Quaternion localRotation = this.agent.agentHelperTr.localRotation;
							this.agent.agentHelperTr.localPosition = Vector3.zero;
							this.agent.agentHelperTr.localPosition = new Vector3(0f, 10f, 0f);
							Vector3 position = this.agent.agentHelperTr.position;
							this.agent.agentHelperTr.localPosition = Vector3.zero;
							this.agent.objectMult.CallCmdAgentTouchAgent2(agent.objectNetID, position, num * 20, agent.tr.position, agent.rb.velocity);
						}
					}
				}
				else if (this.agent.statusEffects.hasStatusEffect("InvisibleLimited") && !this.agent.oma.superSpecialAbility && !this.agent.statusEffects.hasTrait("BumpsDontEndCamouflage"))
				{
					relStatus relCode = this.agent.relationships.GetRelCode(agent);
					if (!agent.dead && !agent.disappeared && !agent.sleeping && !agent.ghost && !agent.hologram && agent.isPlayer == 0 && !this.agent.melee.attackAnimPlaying && relCode != relStatus.Aligned && relCode != relStatus.Loyal && relCode != relStatus.Friendly && relCode != relStatus.Submissive && !agent.hasEmployer)
					{
						this.agent.statusEffects.RemoveInvisibleLimited();
						this.gc.spawnerMain.SpawnNoise(base.transform.position, 0f, null, null, this.agent);
					}
				}
				else if (this.agent.chargingForward && (!agent.dead || agent.justDied) && !agent.disappeared && !agent.ghost && this.agent.DontHitAlignedCheck(agent))
				{
					if (!this.touchRecentlyHitAgents.Contains(agent) && !fromClient)
					{
						if (this.agent.zombified && agent.isPlayer == 0 && !agent.oma.bodyGuarded)
						{
							agent.zombieWhenDead = true;
						}
						if (this.agent.isPlayer != 0 && !this.agent.localPlayer)
						{
							agent.Damage(this.agent, false);
						}
						else
						{
							agent.Damage(this.agent, fromClient);
						}
						base.StartCoroutine(this.TouchRecentlyHit(agent));
					}
					float num2 = this.gc.Choose<float>(-45f, -135f, Array.Empty<float>());
					if (!fromClient)
					{
						agent.movement.KnockBackSpecificAngleFromPoint(this.agent.go, this.agent.rb.velocity.magnitude * 20f, num2, this.agent);
					}
					if ((this.agent.isPlayer > 0 && this.agent.localPlayer) || (agent.isPlayer > 0 && agent.localPlayer))
					{
						this.gc.ScreenShake(0.25f, 160f, this.agent.tr.position, this.agent);
						this.gc.FreezeFrames(1);
					}
					this.gc.audioHandler.Play(this.agent, "MeleeHitAgentSmall");
					this.gc.spawnerMain.SpawnNoise(base.transform.position, 1f, null, null, this.agent);
					if (!this.gc.serverPlayer && this.agent.localPlayer)
					{
						this.agent.objectMultPlayfield.TempDisableNetworkTransform(agent);
						Quaternion localRotation2 = this.agent.agentHelperTr.localRotation;
						this.agent.agentHelperTr.localPosition = Vector3.zero;
						this.agent.agentHelperTr.localPosition = new Vector3(0f, 10f, 0f);
						Vector3 position2 = this.agent.agentHelperTr.position;
						this.agent.agentHelperTr.localPosition = Vector3.zero;
						this.agent.objectMult.CallCmdAgentTouchAgent3(agent.objectNetID, position2, (int)(this.agent.rb.velocity.magnitude * 20f), agent.tr.position, num2, agent.rb.velocity);
					}
				}
				if (agent.underBox && !this.agent.ghost && !this.agent.hologram)
				{
					string rel = this.agent.relationships.GetRel(agent);
					if (!this.agent.sleeping && !this.agent.dead && (rel == "Hateful" || rel == "Annoyed" || (rel == "Neutral" && this.agent.oma.modProtectsProperty > 0)))
					{
						agent.statusEffects.ExitBox(true);
						this.gc.spawnerMain.SpawnNoise(agent.tr.position, 1f, null, null, agent);
						if (!this.gc.serverPlayer && this.agent.localPlayer)
						{
							this.agent.objectMult.CallCmdAgentTouchAgent(agent.objectNetID);
							return;
						}
					}
				}
			}
		}
		else if (hitObject.CompareTag("ItemImage") && !this.objectList.Contains(hitObject) && this.agent.dead && !this.agent.disappeared && this.agent.rb.velocity.magnitude > 4f && !this.dontHitItems && this.gc.serverPlayer && !this.gc.cinematic)
		{
			this.objectList.Add(hitObject);
			Item item = hitObject.GetComponent<ObjectSprite>().item;
			if (!item.itemHitbox.objectList.Contains(hitObject))
			{
				item.itemHitbox.objectList.Add(item.itemHitbox.gameObject);
				item.movement.KnockBack(this.agent.gameObject, this.agent.rb.velocity.magnitude / 4f * 100f, this.agent);
			}
		}
	}

	public IEnumerator TouchRecentlyHit(Agent myAgent)
	{
		this.touchRecentlyHitAgents.Add(myAgent);
		yield return new WaitForSeconds(0.5f);
		this.touchRecentlyHitAgents.Remove(myAgent);
		yield break;
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		this.TriggerStay(other);
	}

	public void TriggerStay(Collider2D other)
	{
		if (other.CompareTag("AgentSprite"))
		{
			this.agent.movement.ContinueBumping();
			if (this.agent.isPlayer == 0 && !this.agent.ghost && this.gc.serverPlayer && !this.agent.movement.knockBackBumpedRecently)
			{
				Agent agent = other.GetComponent<AgentColliderBox>().objectSprite.agent;
				if ((agent.isPlayer == 0 || this.agent.oma.mindControlled) && !agent.dead && !this.agent.dead && !agent.oma.hidden && !this.agent.oma.hidden && !agent.sleeping && !this.agent.sleeping && agent.oma.sittingDir == 0 && this.agent.oma.sittingDir == 0 && !agent.hasGettingBitByAgent && !this.agent.hasGettingBitByAgent && !agent.hasGettingArrestedByAgent && !this.agent.hasGettingArrestedByAgent && this.agent.mostRecentGoalCode != goalType.Battle && agent.mostRecentGoalCode != goalType.Battle && this.agent.mostRecentGoalCode != goalType.Flee && agent.mostRecentGoalCode != goalType.Flee && this.agent.mostRecentGoalCode != goalType.FleeDanger && agent.mostRecentGoalCode != goalType.FleeDanger && !this.agent.cantBump && !agent.cantBump && this.agent.brain.active && agent.brain.active && (agent.brain.Goals.Count > 0 || agent.oma.mindControlled) && (this.agent.brain.Goals.Count > 0 || this.agent.oma.mindControlled))
				{
					bool flag = false;
					if (this.agent.oma.mindControlled || agent.oma.mindControlled)
					{
						flag = (!this.agent.oma.mindControlled || agent.oma.mindControlled || agent.isPlayer != 0) && (!agent.oma.mindControlled || this.agent.oma.mindControlled || this.agent.isPlayer != 0);
					}
					else if (agent.brain.Goals[0].goalCode != goalType.Guard && this.agent.brain.Goals[0].goalCode != goalType.Guard && (agent.brain.Goals[0].goalCode != goalType.DoJob || this.agent.brain.Goals[0].goalCode == goalType.DoJob) && (agent.brain.Goals[0].goalCode == goalType.DoJob || this.agent.brain.Goals[0].goalCode != goalType.DoJob) && agent.brain.Goals[0].goalCode != goalType.Interact && this.agent.brain.Goals[0].goalCode != goalType.Interact)
					{
						flag = true;
					}
					if (flag)
					{
						if (this.agent.justKnocked > 0f || this.agent.blockedByDoor)
						{
							if (!this.agent.tempDontMove && this.agent.isPlayer == 0)
							{
								if (agent.isPlayer != 0 && this.agent.oma.mindControlled)
								{
									this.agent.movement.KnockBackBump(agent, 3f, agent);
								}
								else
								{
									this.agent.movement.KnockBackBump(agent, 1.5f, agent);
								}
							}
							if (!agent.tempDontMove && (agent.isPlayer == 0 || !this.agent.oma.mindControlled))
							{
								agent.movement.KnockBackBump(this.agent, 10f, this.agent);
								return;
							}
						}
						else
						{
							if (!this.agent.tempDontMove && this.agent.isPlayer == 0)
							{
								if (agent.isPlayer != 0 && this.agent.oma.mindControlled)
								{
									this.agent.movement.KnockBackBump(agent, 3f, agent);
								}
								else
								{
									this.agent.movement.KnockBackBump(agent, 1.5f, agent);
								}
							}
							if (!agent.tempDontMove && (agent.isPlayer == 0 || !this.agent.oma.mindControlled))
							{
								agent.movement.KnockBackBump(this.agent, 1.5f, this.agent);
							}
						}
					}
				}
			}
		}
	}

	public void Landed()
	{
		this.agent.agentSpriteAnimator.cullingMode = AnimatorCullingMode.CullCompletely;
		if (this.gc.tileInfo.GetTileData(this.agent.tr.position).water)
		{
			this.agent.depthMask.SetActive(true);
			this.shadowGO.SetActive(false);
			return;
		}
		this.LandedOnLand();
	}

	public void LandedOnLand()
	{
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Jump", 0, this.agent.isPlayer - 1);
		}
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.agent.objectMult.CallCmdLandOnLand();
		}
		this.agent.pathfindingAI.rePath = true;
		this.agent.jumped = false;
		this.agent.justGotUp = true;
		this.agent.agentSpriteAnimator.Play("AgentSpriteNoAnim");
		base.StartCoroutine(this.SetAgentSpritePosLate());
		if (!this.agent.stomping)
		{
			this.gc.audioHandler.Play(this.agent, "Land");
		}
		this.agent.justLanded = true;
		this.agent.clientRecentlyLandedOnLand = false;
		this.agent.clientRecentlyLandedOnWater = false;
		base.StartCoroutine(this.JustLandedFrame());
		this.agent.SetOverHole(false);
		this.agent.movement.SetPhysics(this.agent.movement.curPhysicsType);
		if (this.agent.localPlayer && this.agent.statusEffects.hasSpecialAbility("Stomp") && this.agent.stomping)
		{
			this.agent.statusEffects.Stomp();
		}
		this.agent.stomping = false;
	}

	public void LandedInWater()
	{
		if (this.agent.isPlayer > 0 && this.agent.localPlayer)
		{
			this.gc.playerControl.SetCantPressGameplayButtons("Jump", 0, this.agent.isPlayer - 1);
		}
		this.agent.pathfindingAI.rePath = true;
		this.agent.jumped = false;
		this.agent.justGotUp = true;
		if (this.agent.overHole)
		{
			if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
			{
				if (this.agent.clientRecentlyLandedOnLand)
				{
					this.LandedOnLand();
				}
				else
				{
					this.EnterWater();
				}
			}
			else
			{
				this.EnterWater();
			}
		}
		else if (this.gc.serverPlayer && this.agent.isPlayer != 0 && !this.agent.localPlayer)
		{
			if (this.agent.clientRecentlyLandedOnWater)
			{
				this.EnterWater();
			}
			else
			{
				this.LandedOnLand();
			}
		}
		else
		{
			this.LandedOnLand();
		}
		this.agent.justLanded = true;
		this.agent.clientRecentlyLandedOnLand = false;
		this.agent.clientRecentlyLandedOnWater = false;
		base.StartCoroutine(this.JustLandedFrame());
		this.agent.movement.SetPhysics(this.agent.movement.curPhysicsType);
		this.agent.stomping = false;
		this.agent.stomping2 = false;
	}

	private IEnumerator JustLandedFrame()
	{
		this.agent.justLandedFrame = true;
		yield return null;
		this.agent.justLandedFrame = false;
		yield break;
	}

	public void EnterWater()
	{
		this.EnterWater(true);
	}

	public void EnterWater(bool playSound)
	{
		if (!this.agent.underWater)
		{
			this.agent.underWater = true;
		}
		if (!this.gc.serverPlayer && this.agent.localPlayer)
		{
			this.agent.objectMult.CallCmdGoUnderwater();
		}
		this.agent.depthMask.SetActive(true);
		this.shadowGO.SetActive(false);
		if (playSound)
		{
			if (this.agent.justPlayedJumpIntoWater == 0)
			{
				this.gc.audioHandler.Play(this.agent, "JumpIntoWater");
				this.agent.justPlayedJumpIntoWater = 2;
				try
				{
					base.StartCoroutine(this.JustPlayedJumpIntoWater());
					goto IL_00C1;
				}
				catch
				{
					this.agent.justPlayedJumpIntoWater = 0;
					goto IL_00C1;
				}
			}
			this.agent.justPlayedJumpIntoWater = 2;
		}
		IL_00C1:
		this.agent.agentSpriteAnimator.enabled = true;
		if (this.agent.dead)
		{
			this.agent.agentSpriteAnimator.Play("AgentSpriteFloatDead");
		}
		else
		{
			this.agent.agentSpriteAnimator.Play("AgentSpriteFloat");
		}
		Vector3 localPosition = this.agent.depthMask.transform.localPosition;
		if (this.agent.agentSpriteTransform.localScale.x > 1f)
		{
			this.agent.depthMask.transform.localPosition = new Vector3(localPosition.x, -1.44f, localPosition.z);
			foreach (tk2dSprite tk2dSprite in this.agent.objectSprite.agentHitbox.agentSpriteList)
			{
				tk2dSprite.gameObject.layer = 25;
			}
			this.agent.melee.arm1Sprite.gameObject.layer = 25;
			this.agent.melee.arm2Sprite.gameObject.layer = 25;
			this.agent.melee.meleeSprite.gameObject.layer = 25;
			this.agent.gun.arm1Sprite.gameObject.layer = 25;
			this.agent.gun.arm2Sprite.gameObject.layer = 25;
			this.agent.gun.gunSprite.gameObject.layer = 25;
			this.agent.melee.meleeHitbox.gameObject.layer = 23;
		}
	}

	private IEnumerator JustPlayedJumpIntoWater()
	{
		while (this.agent.justPlayedJumpIntoWater > 0)
		{
			yield return new WaitForSeconds(0.2f);
			this.agent.justPlayedJumpIntoWater--;
		}
		yield break;
	}

	public void ExitWater()
	{
		this.ExitWater(true);
	}

	public void ExitWater(bool playSound)
	{
		if (playSound && !this.agent.dead)
		{
			if (this.agent.underWater)
			{
				if (!this.agent.teleporting && !this.agent.ghost)
				{
					this.gc.audioHandler.Play(this.agent, "JumpOutWater");
				}
			}
			else
			{
				this.gc.audioHandler.Play(this.agent, "Jump");
			}
		}
		if (this.agent.underWater)
		{
			this.agent.underWater = false;
		}
		this.agent.timeInWater = 0f;
		this.agent.depthMask.SetActive(false);
		if ((!this.gc.challenges.Contains("RogueVision") || !this.agent.rogueVisionInvisible) && (!this.agent.invisible || this.agent.isPlayer != 0) && !this.agent.disappeared)
		{
			this.shadowGO.SetActive(true);
		}
		if (!this.agent.jumped)
		{
			this.agent.agentSpriteAnimator.Play("AgentSpriteNoAnim");
			if (this.go.activeSelf)
			{
				base.StartCoroutine(this.SetAgentSpritePosLate());
			}
		}
		Vector3 localPosition = this.agent.depthMask.transform.localPosition;
		if (this.agent.agentSpriteTransform.localScale.x > 1f)
		{
			foreach (tk2dSprite tk2dSprite in this.agent.objectSprite.agentHitbox.agentSpriteList)
			{
				tk2dSprite.gameObject.layer = 5;
			}
			this.agent.melee.arm1Sprite.gameObject.layer = 5;
			this.agent.melee.arm2Sprite.gameObject.layer = 5;
			this.agent.melee.meleeSprite.gameObject.layer = 5;
			this.agent.gun.arm1Sprite.gameObject.layer = 5;
			this.agent.gun.arm2Sprite.gameObject.layer = 5;
			this.agent.gun.gunSprite.gameObject.layer = 5;
			this.agent.melee.meleeHitbox.gameObject.layer = 23;
		}
	}

	private IEnumerator SetAgentSpritePosLate()
	{
		yield return null;
		yield return null;
		if (!this.agent.jumped)
		{
			this.agent.agentSpriteAnimator.enabled = false;
		}
		yield break;
	}
}
