using System;
using System.Collections;
using System.Collections.Generic;
using Light2D;
using UnityEngine;
using UnityEngine.UI;

public class CameraScript : MonoBehaviour
{
	private GameController gc;

	public Movement movement;

	public MainGUI mainGUI;

	public WorldSpaceGUI worldSpaceGUI;

	public CameraScript cameraScript;

	public CameraScript cameraScriptS1;

	public CameraScript cameraScriptS2;

	public CameraScript cameraScriptS3;

	public CameraScript cameraScriptS4;

	public GameObject cameraHelper;

	public GameObject cameraHelperS1;

	public GameObject cameraHelperS2;

	public GameObject cameraHelperS3;

	public GameObject cameraHelperS4;

	public GameObject bumpHelper;

	public GameObject bumpHelperS1;

	public GameObject bumpHelperS2;

	public GameObject bumpHelperS3;

	public GameObject bumpHelperS4;

	public Agent playerAgent;

	public GameObject otherObject;

	public Movement cameraHelperMovement;

	public Movement bumpHelperMovement;

	public Camera originalCamera;

	public tk2dCamera actualCamera;

	public tk2dCamera worldSpaceCamera;

	public Transform containerTr;

	public Transform tr;

	public Transform shakeHelper;

	public GameObject go;

	public Image dividerImage;

	public Image dividerImage2;

	public Image player4Blocker;

	public Vector3 lastPosition;

	public Transform targetTr;

	public Movement targetMovement;

	public bool followTarget;

	public Vector3 targetHelperItemPos;

	public LightingSystem lightingSystem;

	public AudioListener audioListener;

	public float fastLerpTime;

	public bool justTargetedWithGamepad;

	public bool targetHome1;

	public bool targetHome2;

	public bool targetHome3;

	public bool targetHome4;

	public float zoomLevel;

	public float cameraOffset;

	private int cameraMaxDist;

	public float cameraSpeed;

	public float zoomSpeed;

	public Vector2 curPosition;

	public int shakeNum;

	public float decreaseFactor = 1f;

	public float cameraZPos;

	public Vector3 originalHealthBarPos1 = Vector3.zero;

	public Vector3 originalHealthBarPos2 = Vector3.zero;

	public Vector3 originalHealthBarPos3 = Vector3.zero;

	public Vector3 originalHealthBarPos4 = Vector3.zero;

	public Vector3 originalBuffDisplayPos1 = Vector3.zero;

	public Vector3 originalBuffDisplayPos2 = Vector3.zero;

	public Vector3 originalBuffDisplayPos3 = Vector3.zero;

	public Vector3 originalBuffDisplayPos4 = Vector3.zero;

	private bool realStarted;

	public float shakeTime;

	private float bumpTime;

	private bool bumping;

	private int bumpAmount;

	private Agent bumpAgent;

	public float followSpeed = 1f;

	public float minZoomSpeed = 20f;

	public float maxZoomSpeed = 40f;

	public float maxZoomFactor = 0.6f;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.cameraZPos = -10f;
	}

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		this.containerTr = base.transform.parent.transform;
		this.movement = base.GetComponent<Movement>();
		this.actualCamera = base.GetComponent<tk2dCamera>();
		this.worldSpaceCamera = base.transform.GetChild(1).GetComponent<tk2dCamera>();
		this.originalCamera = base.GetComponent<Camera>();
		this.shakeHelper = this.containerTr.Find("ShakeHelper").transform;
		this.dividerImage = GameObject.Find("Divider").GetComponent<Image>();
		this.dividerImage2 = GameObject.Find("Divider2").GetComponent<Image>();
		this.player4Blocker = GameObject.Find("Player4Blocker").GetComponent<Image>();
		this.audioListener = base.GetComponent<AudioListener>();
		this.dividerImage.enabled = false;
		this.dividerImage2.enabled = false;
		this.player4Blocker.enabled = false;
		this.targetHome1 = true;
		this.targetHome2 = true;
		this.targetHome3 = true;
		this.targetHome4 = true;
		this.zoomLevel = 1f;
		this.cameraOffset = 0f;
		this.cameraMaxDist = 2;
		this.cameraSpeed = 0.1f;
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && base.name != "CameraS1" && base.name != "CameraS2" && base.name != "CameraS3" && base.name != "CameraS4")
		{
			this.zoomSpeed = 0.05f;
		}
		else
		{
			this.zoomSpeed = 0.1f;
		}
		if (base.name == "Camera")
		{
			this.cameraHelper = base.transform.parent.transform.parent.transform.Find("CameraHelper").gameObject;
			this.bumpHelper = base.transform.parent.transform.parent.transform.Find("CameraBumpHelper").gameObject;
			this.playerAgent = this.gc.playerAgent;
			this.gc.playerAgent.agentCamera = this;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.agentCamera = this;
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.agentCamera = this;
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.gc.playerAgent4.agentCamera = this;
					}
				}
			}
			this.targetTr = base.transform.parent.transform.parent.transform.Find("Target1").transform;
			this.targetMovement = this.targetTr.GetComponent<Movement>();
		}
		else if (base.name == "CameraS1")
		{
			this.cameraHelper = base.transform.parent.transform.parent.transform.Find("CameraHelperS1").gameObject;
			this.bumpHelper = base.transform.parent.transform.parent.transform.Find("CameraBumpHelperS1").gameObject;
			this.playerAgent = this.gc.playerAgent;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
			}
			if ((!this.gc.coopMode || !(this.gc.sessionDataBig.splitScreenMode == "Split")) && (!this.gc.fourPlayerMode || !(this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split")))
			{
				if (this.gc.coopMode)
				{
					this.zoomLevel = 0.8f;
					this.actualCamera.ZoomFactor = 0.8f;
				}
				else if (this.gc.fourPlayerMode)
				{
					this.zoomLevel = 0.6f;
					this.actualCamera.ZoomFactor = 0.6f;
				}
			}
			this.targetTr = base.transform.parent.transform.parent.transform.Find("Target1").transform;
			this.targetMovement = this.targetTr.GetComponent<Movement>();
			if (this.gc.fourPlayerMode)
			{
				Rect rect = this.actualCamera.CameraSettings.rect;
				rect.x = 0f;
				rect.y = 0.505f;
				rect.width = 0.495f;
				rect.height = 0.495f;
				this.actualCamera.CameraSettings.rect = rect;
				this.worldSpaceCamera.CameraSettings.rect = rect;
			}
			else
			{
				Rect rect2 = this.actualCamera.CameraSettings.rect;
				rect2.x = 0f;
				rect2.y = 0f;
				rect2.width = 0.495f;
				rect2.height = 1f;
				this.actualCamera.CameraSettings.rect = rect2;
				this.worldSpaceCamera.CameraSettings.rect = rect2;
			}
		}
		else if (base.name == "CameraS2" && (this.gc.coopMode || this.gc.fourPlayerMode))
		{
			this.cameraHelper = base.transform.parent.transform.parent.transform.Find("CameraHelperS2").gameObject;
			this.bumpHelper = base.transform.parent.transform.parent.transform.Find("CameraBumpHelperS2").gameObject;
			this.playerAgent = this.gc.playerAgent2;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
			}
			if ((!this.gc.coopMode || !(this.gc.sessionDataBig.splitScreenMode == "Split")) && (!this.gc.fourPlayerMode || !(this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split")))
			{
				if (this.gc.coopMode)
				{
					this.zoomLevel = 0.8f;
					this.actualCamera.ZoomFactor = 0.8f;
				}
				else if (this.gc.fourPlayerMode)
				{
					this.zoomLevel = 0.6f;
					this.actualCamera.ZoomFactor = 0.6f;
				}
			}
			this.targetTr = base.transform.parent.transform.parent.transform.Find("Target2").transform;
			this.targetMovement = this.targetTr.GetComponent<Movement>();
			if (this.gc.fourPlayerMode)
			{
				Rect rect3 = this.actualCamera.CameraSettings.rect;
				rect3.x = 0.505f;
				rect3.y = 0.505f;
				rect3.width = 0.495f;
				rect3.height = 0.495f;
				this.actualCamera.CameraSettings.rect = rect3;
				this.worldSpaceCamera.CameraSettings.rect = rect3;
			}
			else
			{
				Rect rect4 = this.actualCamera.CameraSettings.rect;
				rect4.x = 0.505f;
				rect4.y = 0f;
				rect4.width = 0.495f;
				rect4.height = 1f;
				this.actualCamera.CameraSettings.rect = rect4;
				this.worldSpaceCamera.CameraSettings.rect = rect4;
			}
		}
		else if (base.name == "CameraS3" && this.gc.fourPlayerMode)
		{
			this.cameraHelper = base.transform.parent.transform.parent.transform.Find("CameraHelperS3").gameObject;
			this.bumpHelper = base.transform.parent.transform.parent.transform.Find("CameraBumpHelperS3").gameObject;
			this.playerAgent = this.gc.playerAgent3;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
			}
			if ((!this.gc.coopMode || !(this.gc.sessionDataBig.splitScreenMode == "Split")) && (!this.gc.fourPlayerMode || !(this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split")))
			{
				if (this.gc.coopMode)
				{
					this.zoomLevel = 0.8f;
					this.actualCamera.ZoomFactor = 0.8f;
				}
				else if (this.gc.fourPlayerMode)
				{
					this.zoomLevel = 0.6f;
					this.actualCamera.ZoomFactor = 0.6f;
				}
			}
			this.targetTr = base.transform.parent.transform.parent.transform.Find("Target3").transform;
			this.targetMovement = this.targetTr.GetComponent<Movement>();
			Rect rect5 = this.actualCamera.CameraSettings.rect;
			rect5.x = 0f;
			rect5.y = 0f;
			rect5.width = 0.495f;
			rect5.height = 0.495f;
			this.actualCamera.CameraSettings.rect = rect5;
			this.worldSpaceCamera.CameraSettings.rect = rect5;
		}
		else if (base.name == "CameraS4" && this.gc.fourPlayerMode)
		{
			this.cameraHelper = base.transform.parent.transform.parent.transform.Find("CameraHelperS4").gameObject;
			this.bumpHelper = base.transform.parent.transform.parent.transform.Find("CameraBumpHelperS4").gameObject;
			this.playerAgent = this.gc.playerAgent4;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
			}
			if ((!this.gc.coopMode || !(this.gc.sessionDataBig.splitScreenMode == "Split")) && (!this.gc.fourPlayerMode || !(this.gc.sessionDataBig.splitScreenModeFourPlayer == "Split")))
			{
				if (this.gc.coopMode)
				{
					this.zoomLevel = 0.8f;
					this.actualCamera.ZoomFactor = 0.8f;
				}
				else if (this.gc.fourPlayerMode)
				{
					this.zoomLevel = 0.6f;
					this.actualCamera.ZoomFactor = 0.6f;
				}
			}
			this.targetTr = base.transform.parent.transform.parent.transform.Find("Target4").transform;
			this.targetMovement = this.targetTr.GetComponent<Movement>();
			Rect rect6 = this.actualCamera.CameraSettings.rect;
			rect6.x = 0.505f;
			rect6.y = 0f;
			rect6.width = 0.495f;
			rect6.height = 0.495f;
			this.actualCamera.CameraSettings.rect = rect6;
			this.worldSpaceCamera.CameraSettings.rect = rect6;
		}
		this.cameraHelperMovement = this.cameraHelper.GetComponent<Movement>();
		this.lightingSystem = base.GetComponent<LightingSystem>();
		this.SetLighting();
	}

	public void RealAwakeB()
	{
		if (base.name == "Camera")
		{
			this.playerAgent = this.gc.playerAgent;
			this.gc.playerAgent.agentCamera = this;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.agentCamera = this;
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.agentCamera = this;
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.gc.playerAgent4.agentCamera = this;
						return;
					}
				}
			}
		}
		else if (base.name == "CameraS1")
		{
			this.playerAgent = this.gc.playerAgent;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
				return;
			}
		}
		else if (base.name == "CameraS2" && (this.gc.coopMode || this.gc.fourPlayerMode))
		{
			this.playerAgent = this.gc.playerAgent2;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
				return;
			}
		}
		else if (base.name == "CameraS3" && this.gc.fourPlayerMode)
		{
			this.playerAgent = this.gc.playerAgent3;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
				return;
			}
		}
		else if (base.name == "CameraS4" && this.gc.fourPlayerMode)
		{
			this.playerAgent = this.gc.playerAgent4;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
			}
		}
	}

	public void ChangeInterfaceSizes()
	{
		if (this.originalHealthBarPos1 == Vector3.zero)
		{
			this.originalHealthBarPos1 = this.gc.playerAgent.healthBar.GetComponent<RectTransform>().localPosition;
			this.originalBuffDisplayPos1 = this.gc.playerAgent.inventory.buffDisplay.GetComponent<RectTransform>().localPosition;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.originalHealthBarPos2 = this.gc.playerAgent2.healthBar.GetComponent<RectTransform>().localPosition;
				this.originalBuffDisplayPos2 = this.gc.playerAgent2.inventory.buffDisplay.GetComponent<RectTransform>().localPosition;
				if (this.gc.fourPlayerMode)
				{
					this.originalHealthBarPos3 = this.gc.playerAgent3.healthBar.GetComponent<RectTransform>().localPosition;
					this.originalBuffDisplayPos3 = this.gc.playerAgent3.inventory.buffDisplay.GetComponent<RectTransform>().localPosition;
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.originalHealthBarPos4 = this.gc.playerAgent4.healthBar.GetComponent<RectTransform>().localPosition;
						this.originalBuffDisplayPos4 = this.gc.playerAgent4.inventory.buffDisplay.GetComponent<RectTransform>().localPosition;
					}
				}
			}
		}
		if (this.gc.fourPlayerMode && this.gc.splitScreen && !this.gc.menuGUI.titleScreen)
		{
			Vector3 vector = new Vector3(0.8f, 0.8f, 1f);
			Vector3 vector2 = new Vector3(0.9f, 0.9f, 1f);
			this.gc.minimap.SetMinimapPosition();
			this.gc.playerAgent.mainGUI.invInterface.cursorTextHolder.localScale = vector;
			this.gc.playerAgent2.mainGUI.invInterface.cursorTextHolder.localScale = vector;
			this.gc.playerAgent3.mainGUI.invInterface.cursorTextHolder.localScale = vector;
			this.gc.playerAgent.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent2.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent3.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent.healthBar.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent2.healthBar.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent3.healthBar.GetComponent<RectTransform>().localScale = vector;
			Vector3 vector3 = this.gc.playerAgent.healthBar.GetComponent<RectTransform>().localPosition;
			this.gc.playerAgent.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(vector3.x - 70f, vector3.y, vector3.z);
			vector3 = this.gc.playerAgent2.healthBar.GetComponent<RectTransform>().localPosition;
			this.gc.playerAgent2.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(vector3.x + 120f, vector3.y, vector3.z);
			vector3 = this.gc.playerAgent3.healthBar.GetComponent<RectTransform>().localPosition;
			this.gc.playerAgent3.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(vector3.x - 70f, vector3.y, vector3.z);
			this.gc.playerAgent.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent2.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent3.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent.statusEffects.myStatusEffectDisplay.SetupPosition();
			this.gc.playerAgent2.statusEffects.myStatusEffectDisplay.SetupPosition();
			this.gc.playerAgent3.statusEffects.myStatusEffectDisplay.SetupPosition();
			this.gc.playerAgent.inventory.buffDisplay.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent2.inventory.buffDisplay.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent3.inventory.buffDisplay.GetComponent<RectTransform>().localScale = vector;
			this.gc.playerAgent.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = new Vector3(-260f, 100f, 0f);
			this.gc.playerAgent2.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = new Vector3(640f, 100f, 0f);
			this.gc.playerAgent3.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = new Vector3(-260f, -760f, 0f);
			this.gc.playerAgent.healthBar.face.GetComponent<RectTransform>().localScale = vector2;
			this.gc.playerAgent2.healthBar.face.GetComponent<RectTransform>().localScale = vector2;
			this.gc.playerAgent3.healthBar.face.GetComponent<RectTransform>().localScale = vector2;
			this.gc.playerAgent.healthBar.face.GetComponent<Canvas>().enabled = false;
			this.gc.playerAgent2.healthBar.face.GetComponent<Canvas>().enabled = false;
			this.gc.playerAgent3.healthBar.face.GetComponent<Canvas>().enabled = false;
			if (!this.gc.sessionDataBig.threePlayer)
			{
				this.gc.playerAgent4.mainGUI.invInterface.cursorTextHolder.localScale = vector;
				this.gc.playerAgent4.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = vector;
				this.gc.playerAgent4.healthBar.GetComponent<RectTransform>().localScale = vector;
				vector3 = this.gc.playerAgent4.healthBar.GetComponent<RectTransform>().localPosition;
				this.gc.playerAgent4.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(vector3.x + 120f, vector3.y, vector3.z);
				this.gc.playerAgent4.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = vector;
				this.gc.playerAgent4.statusEffects.myStatusEffectDisplay.SetupPosition();
				this.gc.playerAgent4.inventory.buffDisplay.GetComponent<RectTransform>().localScale = vector;
				this.gc.playerAgent4.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = new Vector3(640f, -760f, 0f);
				this.gc.playerAgent4.healthBar.face.GetComponent<RectTransform>().localScale = vector2;
				this.gc.playerAgent4.healthBar.face.GetComponent<Canvas>().enabled = false;
				return;
			}
		}
		else
		{
			this.gc.minimap.SetMinimapPosition();
			this.gc.playerAgent.mainGUI.invInterface.cursorTextHolder.localScale = Vector3.one;
			this.gc.playerAgent.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = Vector3.one;
			this.gc.playerAgent.healthBar.GetComponent<RectTransform>().localScale = new Vector3(0.9f, 0.9f, 1f);
			Vector3 localPosition = this.gc.playerAgent.healthBar.GetComponent<RectTransform>().localPosition;
			this.gc.playerAgent.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(this.originalHealthBarPos1.x, this.originalHealthBarPos1.y, this.originalHealthBarPos1.z);
			this.gc.playerAgent.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
			this.gc.playerAgent.statusEffects.myStatusEffectDisplay.SetupPosition();
			this.gc.playerAgent.inventory.buffDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
			this.gc.playerAgent.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = this.originalBuffDisplayPos1;
			this.gc.playerAgent.healthBar.face.GetComponent<RectTransform>().localScale = Vector3.one;
			this.gc.playerAgent.healthBar.face.GetComponent<Canvas>().enabled = true;
			if (this.gc.coopMode || this.gc.fourPlayerMode)
			{
				this.gc.playerAgent2.mainGUI.invInterface.cursorTextHolder.localScale = Vector3.one;
				this.gc.playerAgent2.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = Vector3.one;
				this.gc.playerAgent2.healthBar.GetComponent<RectTransform>().localScale = new Vector3(0.9f, 0.9f, 1f);
				Vector3 localPosition2 = this.gc.playerAgent2.healthBar.GetComponent<RectTransform>().localPosition;
				this.gc.playerAgent2.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(this.originalHealthBarPos2.x, this.originalHealthBarPos2.y, this.originalHealthBarPos2.z);
				this.gc.playerAgent2.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
				this.gc.playerAgent2.statusEffects.myStatusEffectDisplay.SetupPosition();
				this.gc.playerAgent2.inventory.buffDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
				this.gc.playerAgent2.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = this.originalBuffDisplayPos2;
				this.gc.playerAgent2.healthBar.face.GetComponent<RectTransform>().localScale = Vector3.one;
				this.gc.playerAgent2.healthBar.face.GetComponent<Canvas>().enabled = true;
				if (this.gc.fourPlayerMode)
				{
					this.gc.playerAgent3.mainGUI.invInterface.cursorTextHolder.localScale = Vector3.one;
					this.gc.playerAgent3.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = Vector3.one;
					this.gc.playerAgent3.healthBar.GetComponent<RectTransform>().localScale = new Vector3(0.9f, 0.9f, 1f);
					Vector3 localPosition3 = this.gc.playerAgent3.healthBar.GetComponent<RectTransform>().localPosition;
					this.gc.playerAgent3.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(this.originalHealthBarPos3.x, this.originalHealthBarPos3.y, this.originalHealthBarPos3.z);
					this.gc.playerAgent3.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
					this.gc.playerAgent3.statusEffects.myStatusEffectDisplay.SetupPosition();
					this.gc.playerAgent3.inventory.buffDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
					this.gc.playerAgent3.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = this.originalBuffDisplayPos3;
					this.gc.playerAgent3.healthBar.face.GetComponent<RectTransform>().localScale = Vector3.one;
					this.gc.playerAgent3.healthBar.face.GetComponent<Canvas>().enabled = true;
					if (!this.gc.sessionDataBig.threePlayer)
					{
						this.gc.playerAgent4.mainGUI.invInterface.cursorTextHolder.localScale = Vector3.one;
						this.gc.playerAgent4.inventory.weaponSelectionGO.GetComponent<RectTransform>().localScale = Vector3.one;
						this.gc.playerAgent4.healthBar.GetComponent<RectTransform>().localScale = new Vector3(0.9f, 0.9f, 1f);
						Vector3 localPosition4 = this.gc.playerAgent4.healthBar.GetComponent<RectTransform>().localPosition;
						this.gc.playerAgent4.healthBar.GetComponent<RectTransform>().localPosition = new Vector3(this.originalHealthBarPos4.x, this.originalHealthBarPos4.y, this.originalHealthBarPos4.z);
						this.gc.playerAgent4.statusEffects.myStatusEffectDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
						this.gc.playerAgent4.statusEffects.myStatusEffectDisplay.SetupPosition();
						this.gc.playerAgent4.inventory.buffDisplay.GetComponent<RectTransform>().localScale = Vector3.one;
						this.gc.playerAgent4.inventory.buffDisplay.GetComponent<RectTransform>().localPosition = this.originalBuffDisplayPos4;
						this.gc.playerAgent4.healthBar.face.GetComponent<RectTransform>().localScale = Vector3.one;
						this.gc.playerAgent4.healthBar.face.GetComponent<Canvas>().enabled = true;
					}
				}
			}
		}
	}

	public void ChangeLayers(bool doChangeInterfaceSizes)
	{
		if (this.gc == null)
		{
			return;
		}
		if (this.gc.splitScreen)
		{
			this.gc.cameraScriptS1.StartCoroutine(this.gc.cameraScriptS1.ChangeLayers2(doChangeInterfaceSizes));
			return;
		}
		this.gc.cameraScript.StartCoroutine(this.gc.cameraScript.ChangeLayers2(doChangeInterfaceSizes));
	}

	private IEnumerator ChangeLayers2(bool doChangeInterfaceSizes)
	{
		if (!this.gc.coopMode)
		{
			if (!this.gc.fourPlayerMode)
			{
				goto IL_025F;
			}
		}
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		if (this.gc.splitScreen)
		{
			RectTransform[] array = this.gc.worldSpaceGUIP1Tr.GetComponentsInChildren<RectTransform>(true);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].gameObject.layer = 14;
			}
			array = this.gc.worldSpaceGUIP2Tr.GetComponentsInChildren<RectTransform>(true);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].gameObject.layer = 15;
			}
			array = this.gc.worldSpaceGUIP3Tr.GetComponentsInChildren<RectTransform>(true);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].gameObject.layer = 16;
			}
			array = this.gc.worldSpaceGUIP4Tr.GetComponentsInChildren<RectTransform>(true);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].gameObject.layer = 17;
			}
			this.gc.playerAgent.targetImage.spr.gameObject.layer = 14;
			this.gc.playerAgent.targetImageThrow.spr.gameObject.layer = 14;
			this.gc.playerAgent2.targetImage.spr.gameObject.layer = 15;
			this.gc.playerAgent2.targetImageThrow.spr.gameObject.layer = 15;
			if (this.gc.fourPlayerMode)
			{
				this.gc.playerAgent3.targetImage.spr.gameObject.layer = 16;
				this.gc.playerAgent3.targetImageThrow.spr.gameObject.layer = 16;
				if (!this.gc.sessionDataBig.threePlayer)
				{
					this.gc.playerAgent4.targetImage.spr.gameObject.layer = 17;
					this.gc.playerAgent4.targetImageThrow.spr.gameObject.layer = 17;
				}
			}
		}
		else
		{
			this.ChangeLayersBack();
		}
		IL_025F:
		if (doChangeInterfaceSizes)
		{
			this.gc.cameraScript.ChangeInterfaceSizes();
		}
		yield break;
	}

	public void ChangeLayersBack()
	{
		RectTransform[] array = this.gc.worldSpaceGUIP1Tr.GetComponentsInChildren<RectTransform>(true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = 5;
		}
		array = this.gc.worldSpaceGUIP2Tr.GetComponentsInChildren<RectTransform>(true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = 5;
		}
		array = this.gc.worldSpaceGUIP3Tr.GetComponentsInChildren<RectTransform>(true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = 5;
		}
		array = this.gc.worldSpaceGUIP4Tr.GetComponentsInChildren<RectTransform>(true);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].gameObject.layer = 5;
		}
		this.gc.playerAgent.targetImage.spr.gameObject.layer = 5;
		if (this.gc.coopMode)
		{
			this.gc.playerAgent2.targetImage.spr.gameObject.layer = 5;
		}
		if (this.gc.fourPlayerMode)
		{
			this.gc.playerAgent3.targetImage.spr.gameObject.layer = 5;
			if (!this.gc.sessionDataBig.threePlayer)
			{
				this.gc.playerAgent4.targetImage.spr.gameObject.layer = 5;
			}
		}
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.go = base.gameObject;
		this.tr = base.transform;
		this.bumpHelperMovement = this.bumpHelper.GetComponent<Movement>();
		this.otherObject = this.gc.playerAgent.gameObject;
		this.cameraScript = this.tr.parent.transform.parent.transform.Find("CameraContainer").transform.GetChild(0).GetComponent<CameraScript>();
		if (this.gc.coopMode || this.gc.fourPlayerMode)
		{
			this.cameraScriptS1 = this.tr.parent.transform.parent.transform.Find("CameraContainerS1").transform.GetChild(0).GetComponent<CameraScript>();
			this.cameraScriptS2 = this.tr.parent.transform.parent.transform.Find("CameraContainerS2").transform.GetChild(0).GetComponent<CameraScript>();
			this.cameraScriptS3 = this.tr.parent.transform.parent.transform.Find("CameraContainerS3").transform.GetChild(0).GetComponent<CameraScript>();
			this.cameraScriptS4 = this.tr.parent.transform.parent.transform.Find("CameraContainerS4").transform.GetChild(0).GetComponent<CameraScript>();
		}
	}

	public void StartScreenShake(float time, float offset)
	{
		if ((double)this.shakeTime < 0.2 || (double)time > 0.3)
		{
			base.StartCoroutine(this.ScreenShake(time, offset));
		}
	}

	private IEnumerator ScreenShake(float time, float offset)
	{
		if (!this.gc.screenShakeDisabled && this.gc.loadComplete)
		{
			this.shakeTime = time;
			if (this.gc.screenShakeHalved)
			{
				this.shakeTime *= 0.7f;
				offset *= 0.7f;
			}
			this.shakeNum++;
			int myShakeNum = this.shakeNum;
			while (this.shakeTime > 0f && this.shakeNum == myShakeNum)
			{
				if (Time.timeScale != 0f)
				{
					this.shakeHelper.localPosition = Vector2.zero;
					this.shakeHelper.rotation = Quaternion.Euler(0f, 0f, (float)global::UnityEngine.Random.Range(0, 360));
					this.shakeHelper.Translate(Vector2.up * 1f, Space.Self);
					this.tr.localPosition = this.shakeHelper.localPosition * offset * this.shakeTime * 0.01f;
					Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y, this.cameraZPos);
					this.tr.position = vector;
					this.shakeTime -= Time.deltaTime * this.decreaseFactor * (1f / Time.timeScale);
				}
				yield return null;
			}
		}
		yield break;
	}

	public void SetLighting()
	{
		if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
		{
			this.lightingSystem.enabled = true;
			this.lightingSystem.LoopAmbientLight(1);
			return;
		}
		this.lightingSystem.enabled = false;
		RenderSettings.ambientLight = Color.white;
	}

	public void StartScreenBump(float bumpTimeTotal, int bumpOffset, Agent myAgent)
	{
		if (!this.gc.screenShakeDisabled)
		{
			this.bumping = true;
			this.bumpAgent = myAgent;
			if (this.gc.screenShakeHalved)
			{
				bumpOffset = (int)((float)bumpOffset * 0.7f);
				bumpTimeTotal *= 0.7f;
			}
			this.bumpTime = bumpTimeTotal / 60f;
			this.bumpAmount = bumpOffset;
		}
	}

	private IEnumerator ScreenBump(int bumpTime, int bumpOffset, int angle)
	{
		this.bumpAmount = bumpOffset;
		yield return new WaitForSeconds(0.0001f);
		yield return new WaitForSeconds((float)(bumpTime / 60));
		yield break;
	}

	public void Targeter(Agent myAgent)
	{
		myAgent.targetImage.tr.localScale = Vector3.one;
		if (myAgent.controllerType == "Gamepad")
		{
			if (myAgent.mainGUI.invInterface.thrownItem != null)
			{
				myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName(myAgent.mainGUI.invInterface.thrownItem.spriteName));
				myAgent.target.targetOffset = 1f;
			}
			else if (myAgent.mainGUI.showingTarget)
			{
				if (!myAgent.mainGUI.invInterface.cursorHighlight)
				{
					myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("Target2"));
					myAgent.mainGUI.invInterface.cursorTextBackgroundImage2.color = myAgent.mainGUI.invInterface.backgroundColorRed;
				}
				else
				{
					myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("TargetHighlight"));
					myAgent.mainGUI.invInterface.cursorTextBackgroundImage2.color = myAgent.mainGUI.invInterface.backgroundColorGreen;
				}
				myAgent.target.targetOffset = 1f;
				bool flag = false;
				bool flag2 = false;
				if (myAgent.mainGUI.targetObject != null)
				{
					flag = true;
					if (myAgent.mainGUI.invInterface.cursorHighlightTargetObjects)
					{
						myAgent.targetImage.tr.localScale = new Vector3(2f, 2f, 1f);
					}
				}
				else if (myAgent.mainGUI.targetItem != null)
				{
					flag2 = true;
					if (myAgent.mainGUI.invInterface.cursorHighlightTargetObjects)
					{
						myAgent.targetImage.tr.localScale = new Vector3(2f, 2f, 1f);
					}
				}
				float num = 100000f;
				for (int i = 0; i < this.gc.agentList.Count; i++)
				{
					Agent agent = this.gc.agentList[i];
					bool flag3 = false;
					if (flag)
					{
						if (myAgent.mainGUI.targetObject.TargetObject(agent, ""))
						{
							flag3 = true;
						}
					}
					else if (flag2 && myAgent.mainGUI.targetItem.TargetObject(agent, ""))
					{
						flag3 = true;
					}
					if (myAgent.targetImage == null)
					{
						flag3 = false;
					}
					if (agent == null)
					{
						flag3 = false;
					}
					if (flag3)
					{
						float num2 = Vector2.Distance(myAgent.targetImage.tr.position, agent.tr.position);
						if (num2 < 0.64f && num2 < num)
						{
							myAgent.target.playfieldObject = agent;
							num = num2;
							break;
						}
						if (!agent.objectAgent)
						{
							agent.objectSprite.SetHighlight("Off", myAgent);
						}
					}
				}
				for (int j = 0; j < this.gc.objectRealList.Count; j++)
				{
					ObjectReal objectReal = this.gc.objectRealList[j];
					bool flag4 = false;
					if (flag)
					{
						if (myAgent.mainGUI.targetObject.TargetObject(objectReal, ""))
						{
							flag4 = true;
						}
					}
					else if (flag2 && myAgent.mainGUI.targetItem.TargetObject(objectReal, ""))
					{
						flag4 = true;
					}
					if (myAgent.targetImage == null)
					{
						flag4 = false;
					}
					if (objectReal == null)
					{
						flag4 = false;
					}
					if (flag4)
					{
						float num3 = Vector2.Distance(myAgent.targetImage.tr.position, objectReal.tr.position);
						if (num3 < 0.64f && num3 < num)
						{
							myAgent.target.playfieldObject = objectReal;
							num = num3;
							break;
						}
						if (objectReal.objectSprite != null)
						{
							objectReal.objectSprite.SetHighlight("Off", myAgent);
						}
					}
				}
				for (int k = 0; k < this.gc.itemList.Count; k++)
				{
					Item item = this.gc.itemList[k];
					bool flag5 = false;
					if (flag)
					{
						if (myAgent.mainGUI.targetObject.TargetObject(item, ""))
						{
							flag5 = true;
						}
					}
					else if (flag2 && myAgent.mainGUI.targetItem.TargetObject(item, ""))
					{
						flag5 = true;
					}
					if (myAgent.targetImage == null)
					{
						flag5 = false;
					}
					if (item == null)
					{
						flag5 = false;
					}
					if (flag5)
					{
						float num4 = Vector2.Distance(myAgent.targetImage.tr.position, item.tr.position);
						if (num4 < 0.64f && num4 < num)
						{
							myAgent.target.playfieldObject = item;
							break;
						}
						item.objectSprite.SetHighlight("Off", myAgent);
					}
				}
			}
			else
			{
				if (this.gc.coopMode || this.gc.fourPlayerMode)
				{
					if (myAgent.isPlayer == 1)
					{
						myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("TargetP1"));
					}
					else if (myAgent.isPlayer == 2)
					{
						myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("TargetP2"));
					}
					else if (myAgent.isPlayer == 3)
					{
						myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("TargetP3"));
					}
					else if (myAgent.isPlayer == 4)
					{
						myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("TargetP4"));
					}
				}
				else
				{
					myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("Target"));
				}
				myAgent.target.targetOffset = 0f;
			}
			if (myAgent.targetImage.spr.CurrentSprite.name != "TargetHighlight")
			{
				myAgent.target.playfieldObject = null;
			}
			if (myAgent.isPlayer != 1)
			{
				if (myAgent.isPlayer == 2)
				{
					if (this.gc.playerAgent.controllerType == "Keyboard")
					{
					}
				}
				else if (myAgent.isPlayer == 3)
				{
					if (this.gc.playerAgent.controllerType == "Keyboard")
					{
					}
				}
				else if (myAgent.isPlayer == 4)
				{
					this.gc.playerAgent.controllerType == "Keyboard";
				}
			}
			this.cameraHelperMovement.SetPositionToObject(myAgent.gameObject);
			float axis = this.gc.playerControl.rewiredPlayer[myAgent.isPlayer - 1].GetAxis("AimXJ");
			float axis2 = this.gc.playerControl.rewiredPlayer[myAgent.isPlayer - 1].GetAxis("AimYJ");
			Vector3 position = this.cameraHelper.transform.position;
			this.cameraHelper.transform.position = new Vector3(position.x + axis * 2f, position.y + axis2 * 2f, this.cameraZPos);
			Vector2 vector = new Vector2(axis, axis2);
			this.followTarget = true;
			float num5 = 0.19f;
			float num6 = vector.magnitude;
			if (this.gc.mainGUI.openedQuestSheet)
			{
				num6 = 0f;
			}
			if (num6 < num5 || this.gc.playerControl.cantPressButtons)
			{
				vector = Vector2.zero;
			}
			else
			{
				vector = vector.normalized * ((num6 - num5) / (1f - num5));
			}
			float num7 = Mathf.Atan2(vector.x, vector.y);
			Vector3 position2 = myAgent.tr.position;
			float z = myAgent.target.tr.position.z;
			if (!myAgent.mainGUI.showingTarget)
			{
				myAgent.target.tr.position = new Vector3(position2.x, position2.y, z);
			}
			this.targetHelperItemPos = new Vector3(position2.x, position2.y, z);
			if (num6 >= num5)
			{
				myAgent.target.tr.rotation = Quaternion.Euler(0f, 0f, -num7 * 57.29578f);
			}
			if (num6 >= num5)
			{
				myAgent.target.magnitude = num6;
			}
			else
			{
				myAgent.target.magnitude = 0f;
			}
			Vector3 vector2 = myAgent.target.tr.position;
			if (myAgent.mainGUI.showingTarget)
			{
				Vector3 localPosition = myAgent.target.tr.localPosition;
				float num8 = (vector2.x - position2.x) * 0.7f;
				float num9 = (vector2.y - position2.y) * 0.58f;
				if (this.gc.splitScreen)
				{
					num8 = (vector2.x - position2.x) * 0.45f;
					num9 = (vector2.y - position2.y) * 0.66f;
				}
				this.targetHelperItemPos = new Vector3(vector2.x - num8, vector2.y - num9, vector2.z);
				float num10 = Time.deltaTime;
				if (num10 != 0f)
				{
					num10 *= 1f / Time.timeScale;
				}
				float num11 = localPosition.x + vector.x / 4.5f * num10 * 60f;
				float num12 = localPosition.y + vector.y / 4.5f * num10 * 60f;
				float num13 = 12f;
				float num14 = 9.5f;
				if (num11 > position2.x + num13)
				{
					num11 = position2.x + num13;
				}
				else if (num11 < position2.x - num13)
				{
					num11 = position2.x - num13;
				}
				if (num12 > position2.y + num14)
				{
					num12 = position2.y + num14;
				}
				else if (num12 < position2.y - num14)
				{
					num12 = position2.y - num14;
				}
				myAgent.target.tr.position = new Vector3(num11, num12, vector2.z);
				this.justTargetedWithGamepad = true;
			}
			vector2 = myAgent.target.tr.position;
			bool flag6 = false;
			float num15 = 0f;
			if (num6 >= num5)
			{
				if (!myAgent.mainGUI.showingTarget)
				{
					if (myAgent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown || myAgent.mainGUI.invInterface.thrownItem != null)
					{
						myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistanceItem, myAgent.target.targetOffset + num6 * 4f, 0.2f));
						this.targetHelperItemPos = myAgent.target.tr.position;
						myAgent.target.tr.position = new Vector3(position2.x, position2.y, vector2.z);
						myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistance, myAgent.target.targetOffset + num6 * (float)myAgent.inventory.equippedWeapon.throwDistance, 0.2f));
						num15 = num6 * (float)myAgent.inventory.equippedWeapon.throwDistance;
						flag6 = true;
					}
					else
					{
						myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistance, myAgent.target.targetOffset + num6 * 4f, 0.2f));
					}
				}
			}
			else if (!myAgent.mainGUI.showingTarget)
			{
				if (myAgent.inventory.equippedWeapon.weaponCode == weaponType.WeaponThrown || myAgent.mainGUI.invInterface.thrownItem != null)
				{
					myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistanceItem, myAgent.target.targetOffset + num6 * 4f, 0.01f));
					this.targetHelperItemPos = myAgent.target.tr.position;
				}
				else if (this.justTargetedWithGamepad)
				{
					this.justTargetedWithGamepad = false;
					this.RevertTarget(myAgent);
					myAgent.mainGUI.invInterface.HideCursorText();
				}
				else
				{
					myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistance, myAgent.target.targetOffset + num6 * 4f, 0.01f));
				}
			}
			vector2 = myAgent.target.tr.position;
			myAgent.target.curTargetDistance = Vector2.Distance(position2, vector2);
			myAgent.target.curTargetDistanceItem = Vector2.Distance(position2, this.targetHelperItemPos);
			if ((num6 >= num5 || myAgent.mainGUI.showingTarget) && this.gc.mainTimeScale != 0f)
			{
				myAgent.targetImage.alphaVal = 255;
				myAgent.targetImage.spr.color = Color.white;
				myAgent.targetImage.collider.enabled = true;
				if (myAgent.isPlayer == 1)
				{
					this.targetHome1 = false;
				}
				else if (myAgent.isPlayer == 2)
				{
					this.targetHome2 = false;
				}
				else if (this.gc.fourPlayerMode)
				{
					if (myAgent.isPlayer == 3)
					{
						this.targetHome3 = false;
					}
					else if (myAgent.isPlayer == 4)
					{
						this.targetHome4 = false;
					}
				}
			}
			else if (this.gc.mainTimeScale != 0f)
			{
				if ((myAgent.isPlayer == 1 && !this.targetHome1) || (myAgent.isPlayer == 2 && !this.targetHome2) || (myAgent.isPlayer == 3 && !this.targetHome3) || (myAgent.isPlayer == 4 && !this.targetHome4) || myAgent.mainGUI.invInterface.thrownItem != null)
				{
					myAgent.targetImage.alphaVal = Mathf.Clamp((int)((Vector2.Distance(position2, vector2) + 0.8f) * 100f), 0, 255);
					myAgent.targetImage.spr.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)myAgent.targetImage.alphaVal);
					myAgent.targetImage.collider.enabled = true;
				}
				else
				{
					myAgent.targetImage.alphaVal = 0;
					myAgent.targetImage.spr.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
					myAgent.targetImage.collider.enabled = false;
				}
			}
			if (Vector2.Distance(position2, myAgent.targetImage.tr.position) < 1f && Vector2.Distance(position2, myAgent.targetImage.tr.position) < 1f)
			{
				if (myAgent.isPlayer == 1)
				{
					this.targetHome1 = true;
				}
				else if (myAgent.isPlayer == 2)
				{
					this.targetHome2 = true;
				}
				else if (myAgent.isPlayer == 3)
				{
					this.targetHome3 = true;
				}
				else if (myAgent.isPlayer == 4)
				{
					this.targetHome4 = true;
				}
			}
			float num16 = vector2.x;
			float num17 = vector2.y;
			if (myAgent.inventory.equippedWeapon.itemType == "WeaponMelee" && myAgent.mainGUI.invInterface.thrownItem == null && !myAgent.mainGUI.showingTarget)
			{
				num16 = (vector2.x + position2.x) / 2f;
				num17 = (vector2.y + position2.y) / 2f;
			}
			if (Time.timeScale > 0f)
			{
				if (num6 > num5 || myAgent.mainGUI.showingTarget || myAgent.mainGUI.invInterface.thrownItem != null)
				{
					myAgent.targetImage.tr.position = Vector3.Lerp(myAgent.targetImage.transform.position, new Vector3(num16, num17, -8f), 0.35f * Time.deltaTime * 60f * (1f / Time.timeScale));
				}
				else
				{
					myAgent.targetImage.tr.position = Vector3.Lerp(myAgent.targetImage.transform.position, new Vector3(position2.x, position2.y, -8f), 0.35f * Time.deltaTime * 60f * (1f / Time.timeScale));
				}
				if ((myAgent.inventory.equippedWeapon.itemType == "WeaponThrown" || myAgent.mainGUI.invInterface.thrownItem != null || myAgent.inventory.equippedWeapon.itemType == "WeaponProjectile") && !myAgent.mainGUI.showingTarget)
				{
					myAgent.targetImageThrow.tr.position = (position2 + vector2) / 2f;
					if ((myAgent.isPlayer == 1 && this.targetHome1) || (myAgent.isPlayer == 2 && this.targetHome2) || (myAgent.isPlayer == 3 && this.targetHome3) || (myAgent.isPlayer == 4 && this.targetHome4))
					{
						myAgent.targetImageThrow.meshRenderer.enabled = false;
					}
					else
					{
						myAgent.targetImageThrow.meshRenderer.enabled = true;
					}
				}
				else
				{
					myAgent.targetImageThrow.meshRenderer.enabled = false;
				}
			}
			if (flag6)
			{
				myAgent.target.tr.position = new Vector3(position2.x, position2.y, vector2.z);
				myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistanceItem, myAgent.target.targetOffset + Mathf.Clamp(num15, 0f, 12f), 0.2f));
			}
		}
	}

	public void RevertTarget(Agent myAgent)
	{
		if (myAgent.controllerType == "Gamepad")
		{
			myAgent.target.tr.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, myAgent.target.tr.position.z);
			myAgent.targetImage.transform.position = new Vector3(myAgent.target.tr.position.x, myAgent.target.tr.position.y, -8f);
			myAgent.targetImage.alphaVal = 0;
			myAgent.targetImage.spr.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)myAgent.targetImage.alphaVal);
			myAgent.targetImage.collider.enabled = false;
			myAgent.target.curTargetDistance = 0f;
			myAgent.targetImageThrow.meshRenderer.enabled = false;
			myAgent.mainGUI.invInterface.HideCursorText();
			this.followTarget = false;
		}
	}

	public void HideQuestSheet()
	{
		if (this.gc.playerAgent.mainGUI.openedQuestSheet)
		{
			this.gc.playerAgent.mainGUI.HideQuestSheet();
			return;
		}
		if (this.gc.playerAgent2 != null && this.gc.playerAgent2.mainGUI.openedQuestSheet)
		{
			this.gc.playerAgent2.mainGUI.HideQuestSheet();
		}
		if (this.gc.playerAgent3 != null && this.gc.playerAgent3.mainGUI.openedQuestSheet)
		{
			this.gc.playerAgent3.mainGUI.HideQuestSheet();
		}
		if (this.gc.playerAgent4 != null && this.gc.playerAgent4.mainGUI.openedQuestSheet)
		{
			this.gc.playerAgent4.mainGUI.HideQuestSheet();
		}
	}

	private void Update()
	{
		if (!this.gc.gameEventsStarted || this.playerAgent == null)
		{
			return;
		}
		List<Agent> playerAgentList = this.gc.playerAgentList;
		for (int i = 0; i < playerAgentList.Count; i++)
		{
			Agent agent = playerAgentList[i];
			if (agent.localPlayer)
			{
				if (agent.controllerType == "Gamepad" && !this.gc.mainGUI.menuGUI.onMenu && (!this.gc.splitScreen || agent.agentCamera == this) && (!agent.ghost || !this.gc.coopMode) && (!agent.dead || (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)))
				{
					this.Targeter(agent);
				}
				else if (agent.dead && (this.gc.coopMode || this.gc.fourPlayerMode) && !agent.finishedLevel)
				{
					this.RevertTarget(agent);
				}
			}
		}
		this.gc.playerControl.mouseButtonDown(0);
		bool flag = false;
		if (this.gc.streamingWorld && this.gc.coopMode && this.gc.playerAgent.justTeleported && this.gc.playerAgent2.justTeleported)
		{
			flag = true;
		}
		if (this.gc.cinematic && !this.gc.splitScreen)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.transform.position = new Vector3(this.gc.cinematics.cameraFocus.position.x, this.gc.cinematics.cameraFocus.position.y, this.cameraHelperMovement.transform.position.z);
			this.zoomLevel = 0.9f;
			if (this.gc.mainGUI.openedCreditsList)
			{
				this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x - 4.1f, this.cameraHelperMovement.transform.position.y, this.cameraHelperMovement.transform.position.z);
			}
		}
		else if (this.gc.multiplayerMode && !this.playerAgent.localPlayer)
		{
			if (this.playerAgent == null)
			{
				this.gc.exitPoint.SwitchCameraMult(this.gc.playerAgent);
			}
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
		}
		else if (this.gc.mainGUI.questSheetScript.canvasEnabled && this.gc.mainGUI.questSheetScript.otherAgent != null && this.gc.mainGUI.questSheetScript.openedByPlayer == this.playerAgent)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.gc.mainGUI.questSheetScript.otherAgent.gameObject);
		}
		else if (this.playerAgent.interactionHelper.interactionObject != null && this.playerAgent.interactionHelper.interactingFar && !this.playerAgent.interactionHelper.interactingCounter && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheetScript.canvasEnabled && (this.gc.serverPlayer || this.playerAgent.interactionHelper.clientInteracting))
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.interactionHelper.interactionObject);
			this.cameraHelperMovement.RotateToObjectOffsetTr(this.playerAgent.gameObject);
			if (base.name != "Camera" && this.gc.splitScreen)
			{
				this.cameraHelperMovement.MoveForwardTransform(Mathf.Clamp(this.cameraHelperMovement.GetDistance(this.playerAgent.gameObject, this.playerAgent.interactionHelper.interactionObject) / 2f, 0f, (float)(this.cameraMaxDist * 2)));
			}
			else
			{
				this.cameraHelperMovement.MoveForwardTransform(Mathf.Clamp(this.cameraHelperMovement.GetDistance(this.playerAgent.gameObject, this.playerAgent.interactionHelper.interactionObject) / 4f, 0f, (float)this.cameraMaxDist));
			}
			float num = -1.5f;
			float num2 = 0f;
			if (this.playerAgent.isPlayer == 2)
			{
				num = 1.5f;
			}
			if ((base.name != "Camera" && !this.playerAgent.worldSpaceGUI.openedObjectButtons && !this.playerAgent.isOperating) || this.gc.mainGUI.openedBigImage)
			{
				this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x + num, this.cameraHelperMovement.transform.position.y + num2, this.cameraHelperMovement.transform.position.z);
			}
			if (base.name != "Camera" && this.gc.splitScreen)
			{
				if (this.gc.coopMode)
				{
					this.zoomLevel = 0.6f;
				}
				else if (this.gc.fourPlayerMode)
				{
					this.zoomLevel = 0.40000004f;
				}
			}
			else if (!this.gc.coopMode && !this.gc.fourPlayerMode)
			{
			}
		}
		else if (this.playerAgent.interactionHelper.interactionObject != null && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheetScript.canvasEnabled && (this.gc.serverPlayer || this.playerAgent.interactionHelper.clientInteracting))
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.interactionHelper.interactionObject);
			float num3 = -1.5f;
			float num4 = 0f;
			if (this.playerAgent.isPlayer == 2)
			{
				num3 = 1.5f;
			}
			if ((base.name != "Camera" && !this.playerAgent.worldSpaceGUI.openedObjectButtons && !this.playerAgent.isOperating) || this.gc.mainGUI.openedBigImage || this.gc.mainGUI.openedSetSeed)
			{
				this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x + num3, this.cameraHelperMovement.transform.position.y + num4, this.cameraHelperMovement.transform.position.z);
			}
			else if (this.gc.fourPlayerMode && this.playerAgent.worldSpaceGUI.openedObjectButtons)
			{
				if (base.name != "Camera")
				{
					if (this.playerAgent.isPlayer == 1 || this.playerAgent.isPlayer == 3)
					{
						num3 = -1.5f;
						num4 = -1.5f;
					}
					else
					{
						num3 = 1.5f;
						num4 = -1.5f;
					}
				}
				else
				{
					num3 = 0f;
					num4 = 0f;
				}
				this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x + num3, this.cameraHelperMovement.transform.position.y + num4, this.cameraHelperMovement.transform.position.z);
			}
		}
		else if ((this.playerAgent.worldSpaceGUI.openedChest || this.playerAgent.worldSpaceGUI.openedNPCChest) && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheetScript.canvasEnabled)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.mainGUI.invInterface.chestDatabase.gameObject);
		}
		else if (this.playerAgent.disappeared && !this.playerAgent.finishedLevel && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !flag)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
		}
		else if ((this.playerAgent.mainGUI.openedCharacterSheet || this.playerAgent.mainGUI.openedInventory || this.playerAgent.mainGUI.openedBigImage || this.gc.mainGUI.openedCharacterSelect || this.playerAgent.mainGUI.openedCharacterCreation || this.playerAgent.mainGUI.openedScrollingMenu || this.playerAgent.mainGUI.openedScrollingMenuPersonal || this.playerAgent.mainGUI.openedSetSeed || this.playerAgent.dead || this.playerAgent.FellInHole() || this.gc.levelEditing) && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheetScript.canvasEnabled && !flag)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
			float num5 = -1.5f;
			float num6 = -4.5f;
			float num7 = 0f;
			if (this.playerAgent.isPlayer == 1 || this.playerAgent.isPlayer == 3)
			{
				if (this.gc.splitScreen)
				{
					num5 = 0f;
					num6 = 0f;
				}
			}
			else if (this.playerAgent.isPlayer == 2 || this.playerAgent.isPlayer == 4)
			{
				if (this.gc.splitScreen)
				{
					num5 = 0f;
					num6 = 0f;
				}
				else
				{
					num5 = 1.5f;
					num6 = 4.5f;
				}
			}
			if (this.gc.levelEditing)
			{
				num5 = -1.5f;
			}
			if (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null))
			{
				if (this.playerAgent.mainGUI.openedInventory && this.playerAgent.controllerType == "Gamepad")
				{
					this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x + num5, this.cameraHelperMovement.transform.position.y + num7, this.cameraHelperMovement.transform.position.z);
				}
				else if (this.playerAgent.mainGUI.openedCharacterSheet)
				{
					this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x + num6, this.cameraHelperMovement.transform.position.y + num7, this.cameraHelperMovement.transform.position.z);
				}
			}
			else if (base.name != "Camera")
			{
				this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x + num5, this.cameraHelperMovement.transform.position.y + num7, this.cameraHelperMovement.transform.position.z);
			}
		}
		else
		{
			if (this.playerAgent.controllerType == "Keyboard")
			{
				if (!this.gc.multiplayerMode || (!this.gc.mainGUI.openedQuestSheet && !this.gc.menuGUI.onMenu))
				{
					this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
					if (this.gc.sessionDataBig.cameraSpeedKeyboard != 0f || this.gc.debugMode)
					{
						this.cameraHelperMovement.RotateToMouseTr(this.actualCamera);
						this.cameraHelperMovement.MoveForwardTransform(Mathf.Clamp(this.cameraHelperMovement.GetDistanceMouse(base.gameObject, this.actualCamera) / 4f, 0f, (float)this.cameraMaxDist));
					}
				}
				else
				{
					this.RevertTarget(this.playerAgent);
					this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
				}
			}
			else
			{
				this.playerAgent.controllerType == "Gamepad";
			}
			float num8 = (this.cameraHelper.transform.position - this.playerAgent.tr.position).y * 1f;
			if (!this.playerAgent.mainGUI.menuGUI.onMenu)
			{
				this.cameraHelper.transform.position = new Vector3(this.cameraHelper.transform.position.x, this.cameraHelper.transform.position.y + num8, this.cameraZPos);
			}
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && Time.timeScale > 0f)
			{
				int num9 = 0;
				for (int j = 0; j < this.gc.playerAgentList.Count; j++)
				{
					Agent agent2 = this.gc.playerAgentList[j];
					if ((!agent2.ghost && !agent2.finishedLevel) || (this.gc.fourPlayerMode && !this.gc.arcadeMode && !agent2.finishedLevel))
					{
						num9++;
					}
				}
				if (num9 > 1)
				{
					float num10 = 24f;
					float num11 = 20f;
					float num12 = 13.5f;
					float num13 = 11.5f;
					float num14 = 0f;
					float num15 = 0f;
					Vector2 zero = Vector2.zero;
					if (this.gc.coopMode)
					{
						num14 = Mathf.Abs(this.gc.playerAgent.tr.position.x - this.gc.playerAgent2.tr.position.x);
						num15 = Mathf.Abs(this.gc.playerAgent.tr.position.y - this.gc.playerAgent2.tr.position.y);
					}
					else if (this.gc.fourPlayerMode)
					{
						float num16 = 10000f;
						float num17 = 10000f;
						float num18 = 0f;
						float num19 = 0f;
						for (int k = 0; k < this.gc.playerAgentList.Count; k++)
						{
							Agent agent3 = this.gc.playerAgentList[k];
							if (!agent3.ghost && !agent3.finishedLevel && !agent3.disappearedArcade)
							{
								if (agent3.tr.position.x < num16)
								{
									num16 = agent3.tr.position.x;
								}
								if (agent3.tr.position.y < num17)
								{
									num17 = agent3.tr.position.y;
								}
								if (agent3.tr.position.x > num18)
								{
									num18 = this.gc.playerAgentList[k].tr.position.x;
								}
								if (agent3.tr.position.y > num19)
								{
									num19 = agent3.tr.position.y;
								}
							}
						}
						zero = new Vector2((num18 + num16) / 2f, (num19 + num17) / 2f);
						num14 = Mathf.Abs(num16 - num18);
						num15 = Mathf.Abs(num17 - num19);
					}
					if (!this.gc.fourPlayerMode && this.gc.levelType != "HomeBase" && (((num14 > num10 || num15 > num12) && !this.gc.noCameraSwitch && !this.gc.splitScreen && this.gc.splitScreenMode == "FullAndSplit") || (this.gc.splitScreenMode == "Split" && !this.gc.splitScreen)) && !this.gc.loadLevel.restartingGame && !this.gc.cinematic)
					{
						this.cameraScriptS1.GetComponent<LightingSystem>().enabled = false;
						this.cameraScript.gameObject.SetActive(false);
						if (this.gc.playerAgent.controllerType == "Keyboard")
						{
							this.cameraScriptS2.gameObject.SetActive(false);
							this.cameraScriptS2.gameObject.SetActive(true);
							this.cameraScriptS1.gameObject.SetActive(true);
						}
						else
						{
							this.cameraScriptS2.gameObject.SetActive(true);
							this.cameraScriptS1.gameObject.SetActive(true);
						}
						this.cameraScriptS1.containerTr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y, this.cameraZPos);
						this.cameraScriptS2.containerTr.position = new Vector3(this.gc.playerAgent2.tr.position.x, this.gc.playerAgent2.tr.position.y, this.cameraZPos);
						this.cameraScriptS1.cameraHelper.transform.position = new Vector3(this.cameraScriptS1.containerTr.position.x, this.cameraScriptS1.containerTr.position.y, this.cameraZPos);
						this.cameraScriptS2.cameraHelper.transform.position = new Vector3(this.cameraScriptS2.containerTr.position.x, this.cameraScriptS2.containerTr.position.y, this.cameraZPos);
						this.gc.playerAgent.agentCamera = this.cameraScriptS1;
						this.gc.playerAgent2.agentCamera = this.cameraScriptS2;
						this.dividerImage.enabled = true;
						this.gc.splitScreen = true;
						this.ChangeLayers(true);
						if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
						{
							this.cameraScriptS2.GetComponent<LightingSystem>().enabled = false;
							this.cameraScriptS1.GetComponent<LightingSystem>().enabled = false;
							this.cameraScriptS1.GetComponent<LightingSystem>().enabled = true;
							this.cameraScriptS2.GetComponent<LightingSystem>().enabled = true;
						}
						this.HideQuestSheet();
						if (this.gc.loadComplete)
						{
							if (!this.gc.multiplayerMode)
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
							}
							if (this.gc.streamingWorld)
							{
								this.gc.mainGUI.faderP1.GetComponent<Fader>().FadeSplit();
							}
							else
							{
								this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
							}
							this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.DisplayPlayerIndicator(0.6f));
							this.gc.playerAgent2.StartCoroutine(this.gc.playerAgent2.DisplayPlayerIndicator(0.6f));
							this.gc.minimap.SetMinimapPosition();
							this.gc.audioHandler.Play(this.gc.playerAgent, "SplitScreenSwitch");
							if (!this.gc.playerAgent.teleporting && !this.gc.playerAgent2.teleporting)
							{
								this.gc.CameraSwitch();
							}
						}
					}
					else if (this.gc.fourPlayerMode && this.gc.levelType != "HomeBase" && this.gc.splitScreenModeFourPlayer == "Split" && !this.gc.splitScreen && !this.gc.loadLevel.restartingGame && !this.gc.cinematic)
					{
						this.cameraScriptS1.GetComponent<LightingSystem>().enabled = false;
						this.cameraScript.gameObject.SetActive(false);
						if (this.gc.playerAgent.controllerType == "Keyboard")
						{
							this.cameraScriptS2.gameObject.SetActive(false);
							this.cameraScriptS2.gameObject.SetActive(true);
							this.cameraScriptS3.gameObject.SetActive(false);
							this.cameraScriptS3.gameObject.SetActive(true);
							if (!this.gc.sessionDataBig.threePlayer)
							{
								this.cameraScriptS4.gameObject.SetActive(false);
								this.cameraScriptS4.gameObject.SetActive(true);
							}
							this.cameraScriptS1.gameObject.SetActive(true);
						}
						else
						{
							this.cameraScriptS2.gameObject.SetActive(true);
							this.cameraScriptS1.gameObject.SetActive(true);
							this.cameraScriptS3.gameObject.SetActive(true);
							if (!this.gc.sessionDataBig.threePlayer)
							{
								this.cameraScriptS4.gameObject.SetActive(true);
							}
						}
						this.cameraScriptS1.containerTr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y, this.cameraZPos);
						this.cameraScriptS2.containerTr.position = new Vector3(this.gc.playerAgent2.tr.position.x, this.gc.playerAgent2.tr.position.y, this.cameraZPos);
						this.cameraScriptS3.containerTr.position = new Vector3(this.gc.playerAgent3.tr.position.x, this.gc.playerAgent3.tr.position.y, this.cameraZPos);
						this.cameraScriptS1.cameraHelper.transform.position = new Vector3(this.cameraScriptS1.containerTr.position.x, this.cameraScriptS1.containerTr.position.y, this.cameraZPos);
						this.cameraScriptS2.cameraHelper.transform.position = new Vector3(this.cameraScriptS2.containerTr.position.x, this.cameraScriptS2.containerTr.position.y, this.cameraZPos);
						this.cameraScriptS3.cameraHelper.transform.position = new Vector3(this.cameraScriptS3.containerTr.position.x, this.cameraScriptS3.containerTr.position.y, this.cameraZPos);
						if (!this.gc.sessionDataBig.threePlayer)
						{
							this.cameraScriptS4.containerTr.position = new Vector3(this.gc.playerAgent4.tr.position.x, this.gc.playerAgent4.tr.position.y, this.cameraZPos);
							this.cameraScriptS4.cameraHelper.transform.position = new Vector3(this.cameraScriptS4.containerTr.position.x, this.cameraScriptS4.containerTr.position.y, this.cameraZPos);
						}
						this.gc.playerAgent.agentCamera = this.cameraScriptS1;
						this.gc.playerAgent2.agentCamera = this.cameraScriptS2;
						this.gc.playerAgent3.agentCamera = this.cameraScriptS3;
						if (!this.gc.sessionDataBig.threePlayer)
						{
							this.gc.playerAgent4.agentCamera = this.cameraScriptS4;
						}
						this.dividerImage.enabled = true;
						this.dividerImage2.enabled = true;
						if (this.gc.sessionDataBig.threePlayer)
						{
							this.player4Blocker.enabled = true;
						}
						this.gc.splitScreen = true;
						this.ChangeLayers(true);
						if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
						{
							this.cameraScriptS2.GetComponent<LightingSystem>().enabled = false;
							this.cameraScriptS3.GetComponent<LightingSystem>().enabled = false;
							this.cameraScriptS4.GetComponent<LightingSystem>().enabled = false;
							this.cameraScriptS1.GetComponent<LightingSystem>().enabled = false;
							this.cameraScriptS1.GetComponent<LightingSystem>().enabled = true;
							this.cameraScriptS2.GetComponent<LightingSystem>().enabled = true;
							this.cameraScriptS3.GetComponent<LightingSystem>().enabled = true;
							this.cameraScriptS4.GetComponent<LightingSystem>().enabled = true;
						}
						this.HideQuestSheet();
						if (this.gc.loadComplete)
						{
							if (!this.gc.multiplayerMode)
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
							}
							if (this.gc.streamingWorld)
							{
								this.gc.mainGUI.faderP1.GetComponent<Fader>().FadeSplit();
							}
							else
							{
								this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
							}
							this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.DisplayPlayerIndicator(0.6f));
							this.gc.playerAgent2.StartCoroutine(this.gc.playerAgent2.DisplayPlayerIndicator(0.6f));
							this.gc.playerAgent3.StartCoroutine(this.gc.playerAgent3.DisplayPlayerIndicator(0.6f));
							if (!this.gc.sessionDataBig.threePlayer)
							{
								this.gc.playerAgent4.StartCoroutine(this.gc.playerAgent4.DisplayPlayerIndicator(0.6f));
							}
							this.gc.audioHandler.Play(this.gc.playerAgent, "SplitScreenSwitch");
						}
					}
					else if (this.gc.coopMode)
					{
						if ((num14 > num10 || num15 > num12) && (this.gc.splitScreenMode == "Full" || this.gc.levelType == "HomeBase") && !this.gc.cinematic)
						{
							this.gc.playerAgent2.TeleportToOtherPlayer();
							if (this.gc.loadComplete && !this.gc.playerAgent.teleporting)
							{
								if (!this.gc.multiplayerMode)
								{
									this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
								}
								this.gc.playerAgent2.StartCoroutine(this.gc.playerAgent2.DisplayPlayerIndicator(0.6f));
							}
						}
					}
					else if (this.gc.fourPlayerMode && (this.gc.splitScreenModeFourPlayer == "Full" || this.gc.levelType == "HomeBase") && !this.gc.cinematic)
					{
						for (int l = 0; l < this.gc.playerAgentList.Count; l++)
						{
							Agent agent4 = this.gc.playerAgentList[l];
							bool flag2 = false;
							Vector3 vector = Vector3.zero;
							try
							{
								vector = agent4.agentCamera.originalCamera.WorldToScreenPoint(agent4.tr.position);
								if (vector.x < 0f || vector.y < 0f || vector.x > (float)Screen.width || vector.y > (float)Screen.height)
								{
									flag2 = true;
								}
							}
							catch
							{
							}
							if (flag2 && !agent4.dead)
							{
								float num20 = 10000f;
								Agent agent5 = null;
								for (int m = 0; m < this.gc.playerAgentList.Count; m++)
								{
									Agent agent6 = this.gc.playerAgentList[m];
									if (agent6 != agent4 && !agent6.disappearedArcade)
									{
										float num21 = Vector2.Distance(agent6.tr.position, zero);
										if (num21 < num20)
										{
											agent5 = agent6;
											num20 = num21;
										}
									}
								}
								if (agent5 != null)
								{
									agent4.TeleportToOtherPlayer(agent5);
									if (this.gc.loadComplete)
									{
										agent4.StartCoroutine(agent4.DisplayPlayerIndicator(2f));
									}
								}
							}
						}
					}
					if (!this.gc.fourPlayerMode && ((num14 < num11 && num15 < num13 && !this.gc.noCameraSwitch) || this.gc.cinematic) && this.gc.splitScreen && (this.gc.splitScreenMode == "FullAndSplit" || this.gc.splitScreenMode == "Full" || this.gc.levelType == "HomeBase" || this.gc.cinematic) && !this.gc.loadLevel.restartingGame)
					{
						this.cameraScript.gameObject.SetActive(true);
						this.cameraScriptS1.gameObject.SetActive(false);
						this.cameraScriptS2.gameObject.SetActive(false);
						this.cameraScript.containerTr.position = new Vector3((this.gc.playerAgent.tr.position.x + this.gc.playerAgent2.tr.position.x) / 2f, (this.gc.playerAgent.tr.position.y + this.gc.playerAgent2.tr.position.y) / 2f, this.cameraZPos);
						this.cameraScript.cameraHelper.transform.position = new Vector3(this.cameraScript.containerTr.position.x, this.cameraScript.containerTr.position.y, this.cameraZPos);
						this.gc.playerAgent.agentCamera = this.cameraScript;
						this.gc.playerAgent2.agentCamera = this.cameraScript;
						this.dividerImage.enabled = false;
						this.gc.splitScreen = false;
						this.ChangeLayers(true);
						if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
						{
							this.cameraScript.GetComponent<LightingSystem>().enabled = false;
							this.cameraScript.GetComponent<LightingSystem>().enabled = true;
						}
						this.HideQuestSheet();
						if (this.gc.loadComplete)
						{
							if (!this.gc.multiplayerMode && !this.gc.cinematic)
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
							}
							bool flag3 = true;
							if (this.gc.streamingWorld && this.gc.playerAgent.teleporting && this.gc.playerAgent2.teleporting && this.gc.mainGUI.faderP1CoopReal.fadedOutStreaming && this.gc.mainGUI.faderP2CoopReal.fadedOutStreaming)
							{
								this.gc.mainGUI.faderP1CoopReal.FadedInStreaming();
								this.gc.mainGUI.faderP2CoopReal.FadedInStreaming();
								this.gc.mainGUI.faderP1Real.FadedOutStreaming();
								flag3 = false;
							}
							if (flag3)
							{
								if (this.gc.streamingWorld)
								{
									this.gc.mainGUI.faderP1.GetComponent<Fader>().FadeSplit();
								}
								else
								{
									this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
								}
							}
							if (this.gc.cinematic)
							{
								this.gc.cameraScript.containerTr.position = new Vector3(this.gc.cameraScript.playerAgent.tr.position.x, this.gc.cameraScript.playerAgent.tr.position.y, this.cameraZPos);
							}
							else
							{
								this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.DisplayPlayerIndicator(2f));
								this.gc.playerAgent2.StartCoroutine(this.gc.playerAgent2.DisplayPlayerIndicator(2f));
							}
							this.gc.minimap.SetMinimapPosition();
							this.gc.audioHandler.Play(this.gc.playerAgent, "SplitScreenSwitch");
						}
						this.gc.playerAgent.playerIndicator.tr.position = new Vector3(this.cameraScript.containerTr.position.x - this.cameraScript.originalCamera.orthographicSize, this.cameraScript.containerTr.position.y - this.cameraScript.originalCamera.orthographicSize, this.gc.playerAgent.playerIndicator.tr.position.z);
						this.gc.playerAgent2.playerIndicator.tr.position = this.gc.playerAgent.playerIndicator.tr.position;
					}
					else if (this.gc.fourPlayerMode && this.gc.splitScreen && (this.gc.splitScreenModeFourPlayer == "Full" || this.gc.levelType == "HomeBase" || this.gc.cinematic) && !this.gc.loadLevel.restartingGame)
					{
						this.cameraScript.gameObject.SetActive(true);
						this.cameraScriptS1.gameObject.SetActive(false);
						this.cameraScriptS2.gameObject.SetActive(false);
						this.cameraScriptS3.gameObject.SetActive(false);
						this.cameraScriptS4.gameObject.SetActive(false);
						if (!this.gc.cinematic)
						{
							this.gc.playerAgent2.TeleportToOtherPlayer(this.gc.playerAgent);
							this.gc.playerAgent3.TeleportToOtherPlayer(this.gc.playerAgent);
							if (!this.gc.sessionDataBig.threePlayer)
							{
								this.gc.playerAgent4.TeleportToOtherPlayer(this.gc.playerAgent);
							}
						}
						if (this.gc.sessionDataBig.threePlayer)
						{
							this.cameraScript.containerTr.position = new Vector3((this.gc.playerAgent.tr.position.x + this.gc.playerAgent2.tr.position.x + this.gc.playerAgent3.tr.position.x) / 3f, (this.gc.playerAgent.tr.position.y + this.gc.playerAgent2.tr.position.y + this.gc.playerAgent3.tr.position.y) / 3f, this.cameraHelper.transform.position.z);
						}
						else
						{
							this.cameraScript.containerTr.position = new Vector3((this.gc.playerAgent.tr.position.x + this.gc.playerAgent2.tr.position.x + this.gc.playerAgent3.tr.position.x + this.gc.playerAgent4.tr.position.x) / 4f, (this.gc.playerAgent.tr.position.y + this.gc.playerAgent2.tr.position.y + this.gc.playerAgent3.tr.position.y + this.gc.playerAgent4.tr.position.y) / 4f, this.cameraHelper.transform.position.z);
						}
						this.cameraScript.cameraHelper.transform.position = new Vector3(this.cameraScript.containerTr.position.x, this.cameraScript.containerTr.position.y, this.cameraZPos);
						this.gc.playerAgent.agentCamera = this.cameraScript;
						this.gc.playerAgent2.agentCamera = this.cameraScript;
						this.gc.playerAgent3.agentCamera = this.cameraScript;
						if (!this.gc.sessionDataBig.threePlayer)
						{
							this.gc.playerAgent4.agentCamera = this.cameraScript;
						}
						this.dividerImage.enabled = false;
						this.dividerImage2.enabled = false;
						this.player4Blocker.enabled = false;
						this.gc.splitScreen = false;
						this.ChangeLayers(true);
						if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
						{
							this.cameraScript.GetComponent<LightingSystem>().enabled = false;
							this.cameraScript.GetComponent<LightingSystem>().enabled = true;
						}
						this.HideQuestSheet();
						if (this.gc.loadComplete)
						{
							if (!this.gc.multiplayerMode && !this.gc.cinematic)
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
							}
							if (this.gc.streamingWorld)
							{
								this.gc.mainGUI.faderP1.GetComponent<Fader>().FadeSplit();
							}
							else
							{
								this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
							}
							if (this.gc.cinematic)
							{
								this.gc.cameraScript.containerTr.position = new Vector3(this.gc.cameraScript.playerAgent.tr.position.x, this.gc.cameraScript.playerAgent.tr.position.y, this.cameraZPos);
							}
							else
							{
								this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.DisplayPlayerIndicator(2f));
								this.gc.playerAgent2.StartCoroutine(this.gc.playerAgent2.DisplayPlayerIndicator(2f));
								this.gc.playerAgent3.StartCoroutine(this.gc.playerAgent3.DisplayPlayerIndicator(2f));
								if (!this.gc.sessionDataBig.threePlayer)
								{
									this.gc.playerAgent4.StartCoroutine(this.gc.playerAgent4.DisplayPlayerIndicator(2f));
								}
							}
							this.gc.audioHandler.Play(this.gc.playerAgent, "SplitScreenSwitch");
						}
						this.gc.playerAgent.playerIndicator.tr.position = new Vector3(this.cameraScript.containerTr.position.x - this.cameraScript.originalCamera.orthographicSize, this.cameraScript.containerTr.position.y - this.cameraScript.originalCamera.orthographicSize, this.gc.playerAgent.playerIndicator.tr.position.z);
						this.gc.playerAgent2.playerIndicator.tr.position = this.gc.playerAgent.playerIndicator.tr.position;
						this.gc.playerAgent3.playerIndicator.tr.position = this.gc.playerAgent.playerIndicator.tr.position;
						if (!this.gc.sessionDataBig.threePlayer)
						{
							this.gc.playerAgent4.playerIndicator.tr.position = this.gc.playerAgent.playerIndicator.tr.position;
						}
					}
					if (base.name == "Camera" && !this.gc.splitScreen)
					{
						float num22 = 0f;
						if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							if ((num14 > 2f || num15 > 1f) && !this.gc.cinematic)
							{
								num22 = Mathf.Clamp(0.9f - (num14 - 2f + (num15 - 0.9f) * 2f) / 40f, 0.72f, 0.9f);
							}
							else
							{
								num22 = 0.9f;
							}
						}
						float num23 = 0f;
						float num24 = 0f;
						bool flag4 = false;
						bool flag5 = false;
						bool flag6 = false;
						bool flag7 = false;
						bool flag8 = false;
						if ((this.gc.playerAgent.mainGUI.openedInventory && this.gc.playerAgent.controllerType == "Gamepad") || this.gc.playerAgent.mainGUI.openedBigImage)
						{
							if (this.gc.coopMode)
							{
								num23 -= 2f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag4 = true;
								flag6 = true;
							}
							if (!flag8)
							{
								num22 -= 0.1f;
							}
							flag8 = true;
						}
						else if (this.gc.playerAgent.mainGUI.openedCharacterSheet)
						{
							if (this.gc.coopMode)
							{
								num23 -= 4.6f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag4 = true;
								flag6 = true;
							}
							if (!flag8)
							{
								num22 -= 0.1f;
							}
							flag8 = true;
						}
						else if (this.gc.playerAgent.mainGUI.openedScrollingMenuPersonal && (this.gc.coopMode || this.gc.fourPlayerMode))
						{
							flag4 = true;
							flag6 = true;
							if (!flag8)
							{
								num22 -= 0.1f;
							}
							flag8 = true;
						}
						if (this.gc.playerAgent2.mainGUI.openedInventory || this.gc.playerAgent2.mainGUI.openedBigImage)
						{
							if (this.gc.coopMode)
							{
								num23 += 2f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag5 = true;
								flag6 = true;
							}
							if (!flag8)
							{
								num22 -= 0.1f;
							}
							flag8 = true;
						}
						else if (this.gc.playerAgent2.mainGUI.openedCharacterSheet)
						{
							if (this.gc.coopMode)
							{
								num23 += 4.6f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag5 = true;
								flag6 = true;
							}
							if (!flag8)
							{
								num22 -= 0.1f;
							}
							flag8 = true;
						}
						else if (this.gc.playerAgent2.mainGUI.openedScrollingMenuPersonal && (this.gc.coopMode || this.gc.fourPlayerMode))
						{
							flag5 = true;
							flag6 = true;
							if (!flag8)
							{
								num22 -= 0.1f;
							}
							flag8 = true;
						}
						if (this.gc.fourPlayerMode)
						{
							if (this.gc.playerAgent3.mainGUI.openedInventory || this.gc.playerAgent3.mainGUI.openedBigImage)
							{
								flag4 = true;
								flag7 = true;
								if (!flag8)
								{
									num22 -= 0.1f;
								}
								flag8 = true;
							}
							else if (this.gc.playerAgent3.mainGUI.openedCharacterSheet)
							{
								flag4 = true;
								flag7 = true;
								if (!flag8)
								{
									num22 -= 0.1f;
								}
								flag8 = true;
							}
							else if (this.gc.playerAgent3.mainGUI.openedScrollingMenuPersonal && this.gc.fourPlayerMode)
							{
								flag4 = true;
								flag7 = true;
								if (!flag8)
								{
									num22 -= 0.1f;
								}
								flag8 = true;
							}
							if (this.gc.playerAgent4.mainGUI.openedInventory || this.gc.playerAgent4.mainGUI.openedBigImage)
							{
								flag5 = true;
								flag7 = true;
								if (!flag8)
								{
									num22 -= 0.1f;
								}
							}
							else if (this.gc.playerAgent4.mainGUI.openedCharacterSheet)
							{
								flag5 = true;
								flag7 = true;
								if (!flag8)
								{
									num22 -= 0.1f;
								}
							}
							else if (this.gc.playerAgent4.mainGUI.openedScrollingMenuPersonal && this.gc.fourPlayerMode)
							{
								flag5 = true;
								flag7 = true;
								if (!flag8)
								{
									num22 -= 0.1f;
								}
							}
						}
						if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							if (flag4)
							{
								num23 -= 2f;
							}
							if (flag5)
							{
								num23 += 2f;
							}
							if (flag6)
							{
								num24 += 1.12f;
							}
							if (flag7)
							{
								num24 -= 1.12f;
							}
						}
						if (this.gc.timeSinceLoad > 1.5f || this.gc.debugMode)
						{
							this.zoomLevel = num22;
							this.zoomSpeed = 0.05f;
						}
						else
						{
							this.zoomSpeed = 0.1f;
						}
						if (this.gc.coopMode)
						{
							this.cameraHelper.transform.position = new Vector3((this.gc.playerAgent.tr.position.x + this.gc.playerAgent2.tr.position.x) / 2f + num23, (this.gc.playerAgent.tr.position.y + this.gc.playerAgent2.tr.position.y) / 2f, this.cameraZPos);
						}
						else if (this.gc.fourPlayerMode)
						{
							this.cameraHelper.transform.position = new Vector3(zero.x + num23, zero.y + num24, this.cameraZPos);
						}
						if (this.gc.playerAgent.controllerType == "Gamepad" && ((this.gc.playerAgent.interactionHelper.interactionObject != null && (this.gc.serverPlayer || this.gc.playerAgent.interactionHelper.clientInteracting)) || this.gc.playerAgent.mainGUI.showingInterface))
						{
							this.RevertTarget(this.gc.playerAgent);
						}
						if (this.gc.playerAgent2.controllerType == "Gamepad" && ((this.gc.playerAgent2.interactionHelper.interactionObject != null && (this.gc.serverPlayer || this.gc.playerAgent2.interactionHelper.clientInteracting)) || this.gc.playerAgent2.mainGUI.showingInterface))
						{
							this.RevertTarget(this.gc.playerAgent2);
						}
					}
				}
				else if (!this.gc.fourPlayerMode || !(this.gc.levelType != "HomeBase") || !(this.gc.splitScreenModeFourPlayer == "Split") || this.gc.cinematic)
				{
					if (this.gc.splitScreen)
					{
						this.cameraScript.gameObject.SetActive(true);
						this.cameraScriptS1.gameObject.SetActive(false);
						this.cameraScriptS2.gameObject.SetActive(false);
						if (this.gc.playerAgent.ghost || this.gc.playerAgent.finishedLevel)
						{
							this.cameraScript.containerTr.position = new Vector3(this.gc.playerAgent2.tr.position.x, this.gc.playerAgent2.tr.position.y, this.cameraZPos);
						}
						else if (this.gc.playerAgent2.ghost || this.gc.playerAgent2.finishedLevel)
						{
							this.cameraScript.containerTr.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y, this.cameraZPos);
						}
						this.gc.playerAgent.agentCamera = this.cameraScript;
						this.gc.playerAgent2.agentCamera = this.cameraScript;
						this.dividerImage.enabled = false;
						this.player4Blocker.enabled = false;
						this.gc.splitScreen = false;
						this.ChangeLayers(true);
						this.gc.cameraScript.actualCamera.ZoomFactor = 0.49999997f;
						if (this.gc.streamingWorld)
						{
							this.gc.mainGUI.faderP1.GetComponent<Fader>().FadeSplit();
						}
						else
						{
							this.gc.mainGUI.fader.GetComponent<Fader>().FadeSplit();
						}
						if (this.gc.lightingType == "Full" || this.gc.lightingType == "Med")
						{
							this.cameraScript.GetComponent<LightingSystem>().enabled = false;
							this.cameraScript.GetComponent<LightingSystem>().enabled = true;
						}
						this.HideQuestSheet();
					}
					if (base.name == "Camera")
					{
						this.cameraScript.zoomLevel = 0.9f;
					}
				}
				if (this.gc.splitScreen && base.name != "Camera" && !this.gc.debugControls)
				{
					if (this.gc.coopMode)
					{
						this.zoomLevel = 0.8f;
					}
					else if (this.gc.fourPlayerMode)
					{
						this.zoomLevel = 0.6f;
					}
				}
			}
		}
		float num25 = 0f;
		float num26 = 3f;
		if (this.playerAgent.controllerType == "Gamepad")
		{
			if (this.gc.debugMode)
			{
				num25 = 0.025f;
			}
			else if (!this.gc.fourPlayerMode)
			{
				if (this.playerAgent.isPlayer == 1)
				{
					num25 = this.gc.sessionDataBig.cameraSpeedG1;
				}
				if (this.gc.coopMode && this.playerAgent.isPlayer == 2)
				{
					if (this.gc.playerAgent.controllerType == "Keyboard")
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG1;
					}
					else
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG2;
					}
				}
			}
			else if (this.gc.fourPlayerMode)
			{
				if (this.playerAgent.isPlayer == 1)
				{
					num25 = this.gc.sessionDataBig.cameraSpeedG1;
				}
				if (this.playerAgent.isPlayer == 2)
				{
					if (this.gc.playerAgent.controllerType == "Keyboard")
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG1;
					}
					else
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG2;
					}
				}
				else if (this.playerAgent.isPlayer == 3)
				{
					if (this.gc.playerAgent.controllerType == "Keyboard")
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG2;
					}
					else
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG3;
					}
				}
				else if (this.playerAgent.isPlayer == 4)
				{
					if (this.gc.playerAgent.controllerType == "Keyboard")
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG3;
					}
					else
					{
						num25 = this.gc.sessionDataBig.cameraSpeedG4;
					}
				}
			}
			if (num25 == 0.025f)
			{
				num26 = 2f;
			}
			else if (num25 == 0.3f)
			{
				num26 = 5f;
			}
		}
		if (this.playerAgent.controllerType == "Keyboard" || this.playerAgent.controllerType == "" || this.playerAgent.controllerType == null || !this.followTarget || ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen && (!this.gc.coopMode || !(this.gc.ghostPlayer != null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() == null)) && this.gc.finishedLevelPlayer == null))
		{
			float num27 = this.gc.sessionDataBig.cameraSpeedKeyboard;
			if (num27 == 0f)
			{
				num27 = 0.1f;
			}
			if (this.fastLerpTime > 0f || this.gc.debugMode)
			{
				this.containerTr.position = Vector3.Lerp(this.containerTr.position, this.cameraHelper.transform.position, 0.1f * Time.deltaTime * 60f);
			}
			else
			{
				this.containerTr.position = Vector3.Lerp(this.containerTr.position, this.cameraHelper.transform.position, num27 * Time.deltaTime * 60f);
			}
		}
		else if (this.fastLerpTime > 0f)
		{
			this.containerTr.position = Vector3.Lerp(this.containerTr.position, new Vector3(this.playerAgent.target.tr.position.x + this.playerAgent.rb.velocity.x / num26, this.playerAgent.target.tr.position.y + this.playerAgent.rb.velocity.y / num26, this.cameraZPos), 0.1f * Time.deltaTime * 60f);
		}
		else if (this.playerAgent.mainGUI.showingTarget)
		{
			this.containerTr.position = Vector3.Lerp(this.containerTr.position, new Vector3(this.targetHelperItemPos.x + this.playerAgent.rb.velocity.x / num26, this.targetHelperItemPos.y + this.playerAgent.rb.velocity.y / num26, this.cameraZPos), 0.1f * Time.deltaTime * 60f);
		}
		else
		{
			float num28 = num25;
			Vector3 vector2 = this.playerAgent.target.tr.position;
			if (num28 == 0f)
			{
				num28 = 0.025f;
				vector2 = this.playerAgent.tr.position;
			}
			this.containerTr.position = Vector3.Lerp(this.containerTr.position, new Vector3(vector2.x + this.playerAgent.rb.velocity.x / num26, vector2.y + this.playerAgent.rb.velocity.y / num26, this.cameraZPos), num28 * Time.deltaTime * 60f);
		}
		if (this.bumping)
		{
			if (this.bumpTime > 0f)
			{
				this.bumpHelperMovement.SetPositionToObject(this.containerTr.gameObject);
				if (this.bumpAgent.controllerType == "Keyboard")
				{
					this.bumpHelperMovement.RotateToMouseTr(this.actualCamera);
				}
				else if (this.bumpAgent.target.AttackTowardTarget())
				{
					this.bumpHelper.transform.rotation = Quaternion.Euler(0f, 0f, this.bumpAgent.target.transform.eulerAngles.z);
				}
				else
				{
					this.bumpHelper.transform.rotation = Quaternion.Euler(0f, 0f, this.bumpAgent.tr.eulerAngles.z - 90f);
				}
				this.bumpHelperMovement.MoveForwardTransform((float)(-(float)this.bumpAmount) * 0.01f);
				this.bumpTime -= Time.deltaTime;
				this.containerTr.position = new Vector3(this.bumpHelper.transform.position.x, this.bumpHelper.transform.position.y, this.cameraZPos);
				this.bumping = false;
			}
			else
			{
				this.bumping = false;
				this.tr.localPosition = new Vector2(0f, 0f);
			}
		}
		if (this.fastLerpTime > 0f)
		{
			this.fastLerpTime -= Time.deltaTime;
		}
		if ((this.containerTr.position.x < -30f || this.containerTr.position.x > 130f || this.containerTr.position.y < -30f || this.containerTr.position.y > 130f) && !this.gc.streamingWorld)
		{
			this.containerTr.position = new Vector3(this.playerAgent.tr.position.x, this.playerAgent.tr.position.y, this.cameraZPos);
			this.cameraHelper.transform.position = new Vector3(this.playerAgent.tr.position.x, this.playerAgent.tr.position.y, this.cameraZPos);
			this.bumpHelper.transform.position = new Vector3(this.playerAgent.tr.position.x, this.playerAgent.tr.position.y, this.cameraZPos);
		}
		if (this.gc.streamingWorld && !this.gc.coopMode && !this.gc.fourPlayerMode && this.gc.playerAgent.justTeleported)
		{
			this.containerTr.position = new Vector3(this.playerAgent.tr.position.x, this.playerAgent.tr.position.y, this.cameraZPos);
			this.cameraHelper.transform.position = new Vector3(this.playerAgent.tr.position.x, this.playerAgent.tr.position.y, this.cameraZPos);
			this.bumpHelper.transform.position = new Vector3(this.playerAgent.tr.position.x, this.playerAgent.tr.position.y, this.cameraZPos);
		}
		this.actualCamera.ZoomFactor = Mathf.Lerp(this.actualCamera.ZoomFactor, this.zoomLevel, this.zoomSpeed * Time.deltaTime * 60f);
		this.worldSpaceCamera.ZoomFactor = this.actualCamera.ZoomFactor;
		this.originalCamera.orthographicSize = 5.4f / this.actualCamera.ZoomFactor;
		this.curPosition = this.tr.position;
	}
}
