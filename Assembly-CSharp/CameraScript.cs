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

	public GameObject cameraHelper;

	public GameObject cameraHelperS1;

	public GameObject cameraHelperS2;

	public GameObject bumpHelper;

	public GameObject bumpHelperS1;

	public GameObject bumpHelperS2;

	public Agent playerAgent;

	public GameObject otherObject;

	public Movement cameraHelperMovement;

	public Movement bumpHelperMovement;

	public Camera originalCamera;

	public tk2dCamera actualCamera;

	public tk2dCamera worldSpaceCamera;

	public Rigidbody2D containerRigidbody;

	public Transform tr;

	public Transform shakeHelper;

	public GameObject go;

	public Image dividerImage;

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

	public float previousZoomFactor;

	public Vector2 curPosition;

	public int shakeNum;

	public float decreaseFactor = 1f;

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
	}

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		this.containerRigidbody = base.transform.parent.GetComponent<Rigidbody2D>();
		this.movement = base.GetComponent<Movement>();
		this.actualCamera = base.GetComponent<tk2dCamera>();
		this.worldSpaceCamera = base.transform.GetChild(1).GetComponent<tk2dCamera>();
		this.originalCamera = base.GetComponent<Camera>();
		this.shakeHelper = this.containerRigidbody.transform.Find("ShakeHelper").transform;
		this.dividerImage = this.gc.mainGUI.transform.Find("Divider").GetComponent<Image>();
		this.audioListener = base.GetComponent<AudioListener>();
		this.dividerImage.enabled = false;
		this.targetHome1 = true;
		this.targetHome2 = true;
		this.targetHome3 = true;
		this.targetHome4 = true;
		this.zoomLevel = 1f;
		this.cameraOffset = 0f;
		this.cameraMaxDist = 2;
		this.cameraSpeed = 0.1f;
		if ((this.gc.coopMode || this.gc.fourPlayerMode) && base.name != "CameraS1" && base.name != "CameraS2")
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
					this.gc.playerAgent4.agentCamera = this;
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
			if (!this.gc.coopMode || !(this.gc.sessionDataBig.splitScreenMode == "Split"))
			{
				this.zoomLevel = 0.8f;
				this.actualCamera.ZoomFactor = 0.8f;
			}
			this.targetTr = base.transform.parent.transform.parent.transform.Find("Target1").transform;
			this.targetMovement = this.targetTr.GetComponent<Movement>();
		}
		else if (base.name == "CameraS2" && this.gc.coopMode)
		{
			this.cameraHelper = base.transform.parent.transform.parent.transform.Find("CameraHelperS2").gameObject;
			this.bumpHelper = base.transform.parent.transform.parent.transform.Find("CameraBumpHelperS2").gameObject;
			this.playerAgent = this.gc.playerAgent2;
			if (base.gameObject.activeSelf)
			{
				this.playerAgent.agentCamera = this;
			}
			if (!this.gc.coopMode || !(this.gc.sessionDataBig.splitScreenMode == "Split"))
			{
				this.zoomLevel = 0.8f;
				this.actualCamera.ZoomFactor = 0.8f;
			}
			this.targetTr = base.transform.parent.transform.parent.transform.Find("Target2").transform;
			this.targetMovement = this.targetTr.GetComponent<Movement>();
		}
		this.cameraHelperMovement = this.cameraHelper.GetComponent<Movement>();
		this.lightingSystem = base.GetComponent<LightingSystem>();
		this.SetLighting();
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
		if (this.gc.coopMode)
		{
			this.cameraScriptS1 = this.tr.parent.transform.parent.transform.Find("CameraContainerS1").transform.GetChild(0).GetComponent<CameraScript>();
			this.cameraScriptS2 = this.tr.parent.transform.parent.transform.Find("CameraContainerS2").transform.GetChild(0).GetComponent<CameraScript>();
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
		if (!this.gc.screenShakeDisabled)
		{
			this.shakeTime = time;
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
					Vector3 vector = new Vector3(this.tr.position.x, this.tr.position.y, -10f);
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
		}
		else
		{
			this.lightingSystem.enabled = false;
			RenderSettings.ambientLight = Color.white;
		}
	}

	public void StartScreenBump(float bumpTimeTotal, int bumpOffset, Agent myAgent)
	{
		if (!this.gc.screenShakeDisabled)
		{
			this.bumping = true;
			this.bumpAgent = myAgent;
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
				float num = 100000f;
				foreach (KeyValuePair<int, PlayfieldObject> keyValuePair in this.gc.playfieldObjectDic)
				{
					PlayfieldObject value = keyValuePair.Value;
					bool flag = false;
					if (myAgent.mainGUI.targetObject != null)
					{
						if (myAgent.mainGUI.invInterface.cursorHighlightTargetObjects)
						{
							myAgent.targetImage.tr.localScale = new Vector3(2f, 2f, 1f);
						}
						if (myAgent.mainGUI.targetObject.TargetObject(value, string.Empty))
						{
							flag = true;
						}
					}
					else if (myAgent.mainGUI.targetItem != null)
					{
						if (myAgent.mainGUI.invInterface.cursorHighlightTargetObjects)
						{
							myAgent.targetImage.tr.localScale = new Vector3(2f, 2f, 1f);
						}
						if (myAgent.mainGUI.targetItem.TargetObject(value, string.Empty))
						{
							flag = true;
						}
					}
					if (myAgent.targetImage == null)
					{
						flag = false;
					}
					if (value == null)
					{
						flag = false;
					}
					if (flag)
					{
						float num2 = Vector2.Distance(myAgent.targetImage.tr.position, value.tr.position);
						if (num2 < 0.64f && num2 < num)
						{
							myAgent.target.playfieldObject = value;
							break;
						}
						value.objectSprite.SetHighlight("Off", myAgent);
					}
				}
			}
			else
			{
				myAgent.targetImage.spr.SetSprite(myAgent.targetImage.spr.GetSpriteIdByName("Target"));
				myAgent.target.targetOffset = 0f;
			}
			if (myAgent.targetImage.spr.CurrentSprite.name != "TargetHighlight")
			{
				myAgent.target.playfieldObject = null;
			}
			string empty = string.Empty;
			string empty2 = string.Empty;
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
					if (this.gc.playerAgent.controllerType == "Keyboard")
					{
					}
				}
			}
			this.cameraHelperMovement.SetPositionToObject(myAgent.gameObject);
			float axis = this.gc.playerControl.rewiredPlayer[myAgent.isPlayer - 1].GetAxis("AimXJ");
			float axis2 = this.gc.playerControl.rewiredPlayer[myAgent.isPlayer - 1].GetAxis("AimYJ");
			this.cameraHelper.transform.position = new Vector3(this.cameraHelper.transform.position.x + axis * 2f, this.cameraHelper.transform.position.y + axis2 * 2f, this.cameraHelper.transform.position.z);
			Vector2 vector = new Vector2(axis, axis2);
			this.followTarget = true;
			float num3 = 0.19f;
			if (vector.magnitude < num3 || this.gc.playerControl.cantPressButtons)
			{
				vector = Vector2.zero;
			}
			else
			{
				vector = vector.normalized * ((vector.magnitude - num3) / (1f - num3));
			}
			float num4 = Mathf.Atan2(vector.x, vector.y);
			if (!myAgent.mainGUI.showingTarget)
			{
				myAgent.target.tr.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, myAgent.target.tr.position.z);
			}
			this.targetHelperItemPos = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, myAgent.target.tr.position.z);
			if (vector.magnitude >= num3)
			{
				myAgent.target.tr.rotation = Quaternion.Euler(0f, 0f, -num4 * 57.29578f);
			}
			if (vector.magnitude >= num3)
			{
				myAgent.target.magnitude = vector.magnitude;
			}
			else
			{
				myAgent.target.magnitude = 0f;
			}
			if (myAgent.mainGUI.showingTarget)
			{
				float num5 = (myAgent.target.tr.position.x - myAgent.tr.position.x) * 0.7f;
				float num6 = (myAgent.target.tr.position.y - myAgent.tr.position.y) * 0.58f;
				if (this.gc.splitScreen)
				{
					num5 = (myAgent.target.tr.position.x - myAgent.tr.position.x) * 0.45f;
					num6 = (myAgent.target.tr.position.y - myAgent.tr.position.y) * 0.66f;
				}
				this.targetHelperItemPos = new Vector3(myAgent.target.tr.position.x - num5, myAgent.target.tr.position.y - num6, myAgent.target.tr.position.z);
				float num7 = Time.deltaTime;
				if (num7 != 0f)
				{
					num7 *= 1f / Time.timeScale;
				}
				float num8 = myAgent.target.tr.localPosition.x + vector.x / 4.5f * num7 * 60f;
				float num9 = myAgent.target.tr.localPosition.y + vector.y / 4.5f * num7 * 60f;
				float num10 = 12f;
				float num11 = 9.5f;
				if (num8 > myAgent.tr.position.x + num10)
				{
					num8 = myAgent.tr.position.x + num10;
				}
				else if (num8 < myAgent.tr.position.x - num10)
				{
					num8 = myAgent.tr.position.x - num10;
				}
				if (num9 > myAgent.tr.position.y + num11)
				{
					num9 = myAgent.tr.position.y + num11;
				}
				else if (num9 < myAgent.tr.position.y - num11)
				{
					num9 = myAgent.tr.position.y - num11;
				}
				myAgent.target.tr.position = new Vector3(num8, num9, myAgent.target.tr.position.z);
				this.justTargetedWithGamepad = true;
			}
			if (vector.magnitude >= num3)
			{
				if (!myAgent.mainGUI.showingTarget)
				{
					if (myAgent.inventory.equippedWeapon.itemType == "WeaponThrown" || myAgent.mainGUI.invInterface.thrownItem != null)
					{
						myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistanceItem, myAgent.target.targetOffset + vector.magnitude * 4f, 0.2f));
						this.targetHelperItemPos = myAgent.target.tr.position;
						myAgent.target.tr.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, myAgent.target.tr.position.z);
						myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistance, myAgent.target.targetOffset + vector.magnitude * (float)myAgent.inventory.equippedWeapon.throwDistance, 0.2f));
					}
					else
					{
						myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistance, myAgent.target.targetOffset + vector.magnitude * 4f, 0.2f));
					}
				}
			}
			else if (!myAgent.mainGUI.showingTarget)
			{
				if (myAgent.inventory.equippedWeapon.itemType == "WeaponThrown" || myAgent.mainGUI.invInterface.thrownItem != null)
				{
					myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistanceItem, myAgent.target.targetOffset + vector.magnitude * 4f, 0.01f));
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
					myAgent.target.movement.MoveForwardTransform(Mathf.Lerp(myAgent.target.curTargetDistance, myAgent.target.targetOffset + vector.magnitude * 4f, 0.01f));
				}
			}
			myAgent.target.curTargetDistance = Vector2.Distance(myAgent.tr.position, myAgent.target.tr.position);
			myAgent.target.curTargetDistanceItem = Vector2.Distance(myAgent.tr.position, this.targetHelperItemPos);
			if (vector.magnitude >= num3 || myAgent.mainGUI.showingTarget)
			{
				myAgent.targetImage.alphaVal = 255;
				myAgent.targetImage.spr.color = Color.white;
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
			else if ((myAgent.isPlayer == 1 && !this.targetHome1) || (myAgent.isPlayer == 2 && !this.targetHome2) || (myAgent.isPlayer == 3 && !this.targetHome3) || (myAgent.isPlayer == 4 && !this.targetHome4) || myAgent.mainGUI.invInterface.thrownItem != null)
			{
				myAgent.targetImage.alphaVal = Mathf.Clamp((int)((Vector2.Distance(myAgent.tr.position, myAgent.targetImage.tr.position) + 0.8f) * 100f), 0, 255);
				myAgent.targetImage.spr.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)myAgent.targetImage.alphaVal);
			}
			else
			{
				myAgent.targetImage.alphaVal = 0;
				myAgent.targetImage.spr.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 0);
			}
			if (Vector2.Distance(myAgent.tr.position, myAgent.targetImage.tr.position) < 1f && Vector2.Distance(myAgent.tr.position, myAgent.targetImage.tr.position) < 1f)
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
			float num12 = myAgent.target.tr.position.x;
			float num13 = myAgent.target.tr.position.y;
			if (myAgent.inventory.equippedWeapon.itemType == "WeaponMelee" && myAgent.mainGUI.invInterface.thrownItem == null && !myAgent.mainGUI.showingTarget)
			{
				num12 = (myAgent.target.tr.position.x + myAgent.tr.position.x) / 2f;
				num13 = (myAgent.target.tr.position.y + myAgent.tr.position.y) / 2f;
			}
			if (Time.timeScale > 0f)
			{
				if (vector.magnitude > num3 || myAgent.mainGUI.showingTarget || myAgent.mainGUI.invInterface.thrownItem != null)
				{
					myAgent.targetImage.tr.position = Vector3.Lerp(myAgent.targetImage.transform.position, new Vector3(num12, num13, -8f), 0.35f * Time.deltaTime * 60f * (1f / Time.timeScale));
				}
				else
				{
					myAgent.targetImage.tr.position = Vector3.Lerp(myAgent.targetImage.transform.position, new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, -8f), 0.35f * Time.deltaTime * 60f * (1f / Time.timeScale));
				}
			}
			if ((myAgent.inventory.equippedWeapon.itemType == "WeaponThrown" || myAgent.mainGUI.invInterface.thrownItem != null || myAgent.inventory.equippedWeapon.itemType == "WeaponProjectile") && !myAgent.mainGUI.showingTarget)
			{
				myAgent.targetImageThrow.tr.position = (myAgent.tr.position + myAgent.target.tr.position) / 2f;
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
	}

	public void RevertTarget(Agent myAgent)
	{
		if (myAgent.controllerType == "Gamepad")
		{
			myAgent.target.tr.position = new Vector3(myAgent.tr.position.x, myAgent.tr.position.y, myAgent.target.tr.position.z);
			myAgent.targetImage.transform.position = new Vector3(myAgent.target.tr.position.x, myAgent.target.tr.position.y, -8f);
			myAgent.targetImage.alphaVal = 0;
			myAgent.targetImage.spr.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)myAgent.targetImage.alphaVal);
			myAgent.target.curTargetDistance = 0f;
			myAgent.targetImageThrow.meshRenderer.enabled = false;
			myAgent.mainGUI.invInterface.HideCursorText();
			this.followTarget = false;
		}
	}

	private void Update()
	{
		if (!this.gc.gameEventsStarted || this.playerAgent == null)
		{
			return;
		}
		foreach (Agent agent in this.gc.playerAgentList)
		{
			if (agent.localPlayer)
			{
				if (agent.controllerType == "Gamepad" && !this.gc.mainGUI.menuGUI.onMenu && (!this.gc.splitScreen || agent.agentCamera == this) && (!agent.ghost || (!this.gc.coopMode && !this.gc.fourPlayerMode)) && (!agent.dead || (!this.gc.coopMode && !this.gc.fourPlayerMode && !this.gc.multiplayerMode)))
				{
					this.Targeter(agent);
				}
				else if (agent.dead && (this.gc.coopMode || this.gc.fourPlayerMode) && !agent.finishedLevel)
				{
					this.RevertTarget(agent);
				}
			}
		}
		if (this.gc.playerControl.mouseButtonDown(0))
		{
		}
		if (this.gc.cinematic)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.transform.position = new Vector3(this.gc.cinematics.cameraFocus.position.x, this.gc.cinematics.cameraFocus.position.y, this.cameraHelperMovement.transform.position.z);
		}
		else if (this.gc.multiplayerMode && !this.playerAgent.localPlayer)
		{
			if (this.playerAgent == null)
			{
				this.gc.exitPoint.SwitchCameraMult(this.gc.playerAgent);
			}
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
		}
		else if (this.gc.mainGUI.questSheet.activeSelf && this.gc.mainGUI.questSheetScript.otherAgent != null && this.gc.mainGUI.questSheetScript.openedByPlayer == this.playerAgent)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.gc.mainGUI.questSheetScript.otherAgent.gameObject);
		}
		else if (this.playerAgent.interactionHelper.interactionObject != null && this.playerAgent.interactionHelper.interactingFar && !this.playerAgent.interactionHelper.interactingCounter && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheet.activeSelf && (this.gc.serverPlayer || this.playerAgent.interactionHelper.clientInteracting))
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.interactionHelper.interactionObject);
			this.cameraHelperMovement.RotateToObjectOffset(this.playerAgent.gameObject);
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
				this.zoomLevel = 0.6f;
			}
		}
		else if (this.playerAgent.interactionHelper.interactionObject != null && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheet.activeSelf && (this.gc.serverPlayer || this.playerAgent.interactionHelper.clientInteracting))
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.interactionHelper.interactionObject);
			float num3 = -1.5f;
			float num4 = 0f;
			if (this.playerAgent.isPlayer == 2)
			{
				num3 = 1.5f;
			}
			if ((base.name != "Camera" && !this.playerAgent.worldSpaceGUI.openedObjectButtons && !this.playerAgent.isOperating) || this.gc.mainGUI.openedBigImage)
			{
				this.cameraHelperMovement.transform.position = new Vector3(this.cameraHelperMovement.transform.position.x + num3, this.cameraHelperMovement.transform.position.y + num4, this.cameraHelperMovement.transform.position.z);
			}
		}
		else if ((this.playerAgent.worldSpaceGUI.openedChest || this.playerAgent.worldSpaceGUI.openedNPCChest) && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheet.activeSelf)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.mainGUI.invInterface.chestDatabase.gameObject);
		}
		else if (this.playerAgent.disappeared && !this.playerAgent.finishedLevel && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)))
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
		}
		else if ((this.playerAgent.mainGUI.openedCharacterSheet || this.playerAgent.mainGUI.openedInventory || this.playerAgent.mainGUI.openedBigImage || this.gc.mainGUI.openedCharacterSelect || this.playerAgent.mainGUI.openedCharacterCreation || this.playerAgent.mainGUI.openedScrollingMenu || this.playerAgent.mainGUI.openedScrollingMenuPersonal || this.playerAgent.dead) && (((!this.gc.coopMode || !(this.gc.ghostPlayer == null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() != null))) || this.gc.splitScreen || !(this.gc.finishedLevelPlayer == null)) && !this.gc.mainGUI.questSheet.activeSelf)
		{
			this.RevertTarget(this.playerAgent);
			this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
			float num5 = -1.5f;
			float num6 = -4.5f;
			float num7 = 0f;
			if (this.playerAgent.isPlayer == 1 && this.gc.splitScreen)
			{
				num6 = 0f;
			}
			if (this.playerAgent.isPlayer == 2)
			{
				num5 = 1.5f;
				if (this.gc.splitScreen)
				{
					num6 = 0f;
				}
				else
				{
					num6 = 4.5f;
				}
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
						this.cameraHelperMovement.RotateToMouse(this.actualCamera);
						this.cameraHelperMovement.MoveForwardTransform(Mathf.Clamp(this.cameraHelperMovement.GetDistanceMouse(base.gameObject, this.actualCamera) / 4f, 0f, (float)this.cameraMaxDist));
					}
				}
				else
				{
					this.RevertTarget(this.playerAgent);
					this.cameraHelperMovement.SetPositionToObject(this.playerAgent.gameObject);
				}
			}
			else if (this.playerAgent.controllerType == "Gamepad")
			{
			}
			float num8 = (this.cameraHelper.transform.position - this.playerAgent.tr.position).y * 1f;
			if (!this.playerAgent.mainGUI.menuGUI.onMenu)
			{
				this.cameraHelper.transform.position = new Vector3(this.cameraHelper.transform.position.x, this.cameraHelper.transform.position.y + num8, this.cameraHelper.transform.position.z);
			}
			if ((this.gc.coopMode || this.gc.fourPlayerMode) && Time.timeScale > 0f)
			{
				int num9 = 0;
				for (int i = 0; i < this.gc.playerAgentList.Count; i++)
				{
					Agent agent2 = this.gc.playerAgentList[i];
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
						for (int j = 0; j < this.gc.playerAgentList.Count; j++)
						{
							Agent agent3 = this.gc.playerAgentList[j];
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
									num18 = this.gc.playerAgentList[j].tr.position.x;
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
					if (!this.gc.fourPlayerMode && this.gc.levelType != "HomeBase" && (((num14 > num10 || num15 > num12) && !this.gc.splitScreen && this.gc.splitScreenMode == "FullAndSplit") || (this.gc.splitScreenMode == "Split" && !this.gc.splitScreen)))
					{
						this.cameraScriptS1.GetComponent<LightingSystem>().enabled = false;
						this.cameraScript.gameObject.SetActive(false);
						if (this.gc.playerAgent.controllerType == "Keyboard")
						{
							this.cameraScriptS1.gameObject.SetActive(true);
							this.cameraScriptS2.gameObject.SetActive(true);
						}
						else
						{
							this.cameraScriptS2.gameObject.SetActive(true);
							this.cameraScriptS1.gameObject.SetActive(true);
						}
						this.cameraScriptS1.containerRigidbody.transform.position = new Vector3(this.gc.playerAgent.tr.position.x, this.gc.playerAgent.tr.position.y, this.cameraScriptS1.transform.parent.transform.position.z);
						this.cameraScriptS2.containerRigidbody.transform.position = new Vector3(this.gc.playerAgent2.tr.position.x, this.gc.playerAgent2.tr.position.y, this.cameraScriptS2.transform.parent.transform.position.z);
						this.gc.playerAgent.agentCamera = this.cameraScriptS1;
						this.gc.playerAgent2.agentCamera = this.cameraScriptS2;
						this.dividerImage.enabled = true;
						this.gc.splitScreen = true;
						this.cameraScriptS2.GetComponent<LightingSystem>().enabled = false;
						this.cameraScriptS1.GetComponent<LightingSystem>().enabled = false;
						this.cameraScriptS1.GetComponent<LightingSystem>().enabled = true;
						this.cameraScriptS2.GetComponent<LightingSystem>().enabled = true;
						if (this.gc.loadComplete)
						{
							if (!this.gc.multiplayerMode)
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
							}
							this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadeSplit", 0, 0f);
							this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.DisplayPlayerIndicator(0.6f));
							this.gc.playerAgent2.StartCoroutine(this.gc.playerAgent2.DisplayPlayerIndicator(0.6f));
							this.gc.audioHandler.Play(this.gc.playerAgent, "SplitScreenSwitch");
						}
					}
					else if (this.gc.coopMode)
					{
						if ((num14 > num10 || num15 > num12) && (this.gc.splitScreenMode == "Full" || this.gc.levelType == "HomeBase"))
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
					else if (this.gc.fourPlayerMode)
					{
						for (int k = 0; k < this.gc.playerAgentList.Count; k++)
						{
							Agent agent4 = this.gc.playerAgentList[k];
							bool flag = false;
							Vector3 vector = agent4.agentCamera.originalCamera.WorldToScreenPoint(agent4.tr.position);
							if (vector.x < 0f || vector.y < 0f || vector.x > (float)Screen.width || vector.y > (float)Screen.height)
							{
								flag = true;
							}
							if (flag && !agent4.dead)
							{
								float num20 = 10000f;
								Agent agent5 = null;
								for (int l = 0; l < this.gc.playerAgentList.Count; l++)
								{
									Agent agent6 = this.gc.playerAgentList[l];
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
					if (!this.gc.fourPlayerMode && this.gc.levelType != "HomeBase" && num14 < num11 && num15 < num13 && this.gc.splitScreen && (this.gc.splitScreenMode == "FullAndSplit" || this.gc.splitScreenMode == "Full"))
					{
						this.cameraScript.gameObject.SetActive(true);
						this.cameraScriptS1.gameObject.SetActive(false);
						this.cameraScriptS2.gameObject.SetActive(false);
						this.cameraScript.containerRigidbody.transform.position = new Vector3((this.gc.playerAgent.tr.position.x + this.gc.playerAgent2.tr.position.x) / 2f, (this.gc.playerAgent.tr.position.y + this.gc.playerAgent2.tr.position.y) / 2f, this.cameraHelper.transform.position.z);
						this.gc.playerAgent.agentCamera = this.cameraScript;
						this.gc.playerAgent2.agentCamera = this.cameraScript;
						this.dividerImage.enabled = false;
						this.gc.splitScreen = false;
						this.cameraScript.GetComponent<LightingSystem>().enabled = false;
						this.cameraScript.GetComponent<LightingSystem>().enabled = true;
						if (this.gc.loadComplete)
						{
							if (!this.gc.multiplayerMode)
							{
								this.gc.StartCoroutine(this.gc.SetSecondaryTimeScale(0.3f, 0.55f));
							}
							this.gc.mainGUI.fader.GetComponent<Animator>().Play("FadeSplit", 0, 0f);
							this.gc.playerAgent.StartCoroutine(this.gc.playerAgent.DisplayPlayerIndicator(2f));
							this.gc.playerAgent2.StartCoroutine(this.gc.playerAgent2.DisplayPlayerIndicator(2f));
							this.gc.audioHandler.Play(this.gc.playerAgent, "SplitScreenSwitch");
						}
						this.gc.playerAgent.playerIndicator.tr.position = new Vector3(this.cameraScript.containerRigidbody.transform.position.x - this.cameraScript.originalCamera.orthographicSize, this.cameraScript.containerRigidbody.transform.position.y - this.cameraScript.originalCamera.orthographicSize, this.gc.playerAgent.playerIndicator.tr.position.z);
						this.gc.playerAgent2.playerIndicator.tr.position = this.gc.playerAgent.playerIndicator.tr.position;
					}
					if (base.name == "Camera" && !this.gc.splitScreen)
					{
						float num22 = 0f;
						if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							if (num14 > 2f || num15 > 1f)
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
						bool flag2 = false;
						bool flag3 = false;
						bool flag4 = false;
						bool flag5 = false;
						bool flag6 = false;
						if ((this.gc.playerAgent.mainGUI.openedInventory && this.gc.playerAgent.controllerType == "Gamepad") || this.gc.playerAgent.mainGUI.openedBigImage)
						{
							if (this.gc.coopMode)
							{
								num23 -= 2f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag2 = true;
								flag4 = true;
							}
							if (!flag6)
							{
								num22 -= 0.1f;
							}
							flag6 = true;
						}
						else if (this.gc.playerAgent.mainGUI.openedCharacterSheet)
						{
							if (this.gc.coopMode)
							{
								num23 -= 4.6f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag2 = true;
								flag4 = true;
							}
							if (!flag6)
							{
								num22 -= 0.1f;
							}
							flag6 = true;
						}
						else if (this.gc.playerAgent.mainGUI.openedScrollingMenuPersonal && (this.gc.coopMode || this.gc.fourPlayerMode))
						{
							flag2 = true;
							flag4 = true;
							if (!flag6)
							{
								num22 -= 0.1f;
							}
							flag6 = true;
						}
						if (this.gc.playerAgent2.mainGUI.openedInventory || this.gc.playerAgent2.mainGUI.openedBigImage)
						{
							if (this.gc.coopMode)
							{
								num23 += 2f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag3 = true;
								flag4 = true;
							}
							if (!flag6)
							{
								num22 -= 0.1f;
							}
							flag6 = true;
						}
						else if (this.gc.playerAgent2.mainGUI.openedCharacterSheet)
						{
							if (this.gc.coopMode)
							{
								num23 += 4.6f;
							}
							if (this.gc.fourPlayerMode)
							{
								flag3 = true;
								flag4 = true;
							}
							if (!flag6)
							{
								num22 -= 0.1f;
							}
							flag6 = true;
						}
						else if (this.gc.playerAgent2.mainGUI.openedScrollingMenuPersonal && (this.gc.coopMode || this.gc.fourPlayerMode))
						{
							flag3 = true;
							flag4 = true;
							if (!flag6)
							{
								num22 -= 0.1f;
							}
							flag6 = true;
						}
						if (this.gc.fourPlayerMode)
						{
							if (this.gc.playerAgent3.mainGUI.openedInventory || this.gc.playerAgent3.mainGUI.openedBigImage)
							{
								flag2 = true;
								flag5 = true;
								if (!flag6)
								{
									num22 -= 0.1f;
								}
								flag6 = true;
							}
							else if (this.gc.playerAgent3.mainGUI.openedCharacterSheet)
							{
								flag2 = true;
								flag5 = true;
								if (!flag6)
								{
									num22 -= 0.1f;
								}
								flag6 = true;
							}
							else if (this.gc.playerAgent3.mainGUI.openedScrollingMenuPersonal && this.gc.fourPlayerMode)
							{
								flag2 = true;
								flag5 = true;
								if (!flag6)
								{
									num22 -= 0.1f;
								}
								flag6 = true;
							}
							if (this.gc.playerAgent4.mainGUI.openedInventory || this.gc.playerAgent4.mainGUI.openedBigImage)
							{
								flag3 = true;
								flag5 = true;
								if (!flag6)
								{
									num22 -= 0.1f;
								}
							}
							else if (this.gc.playerAgent4.mainGUI.openedCharacterSheet)
							{
								flag3 = true;
								flag5 = true;
								if (!flag6)
								{
									num22 -= 0.1f;
								}
							}
							else if (this.gc.playerAgent4.mainGUI.openedScrollingMenuPersonal && this.gc.fourPlayerMode)
							{
								flag3 = true;
								flag5 = true;
								if (!flag6)
								{
									num22 -= 0.1f;
								}
							}
						}
						if (this.gc.coopMode || this.gc.fourPlayerMode)
						{
							if (flag2)
							{
								num23 -= 2f;
							}
							if (flag3)
							{
								num23 += 2f;
							}
							if (flag4)
							{
								num24 += 1.12f;
							}
							if (flag5)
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
							this.cameraHelper.transform.position = new Vector3((this.gc.playerAgent.tr.position.x + this.gc.playerAgent2.tr.position.x) / 2f + num23, (this.gc.playerAgent.tr.position.y + this.gc.playerAgent2.tr.position.y) / 2f, this.cameraHelper.transform.position.z);
						}
						else if (this.gc.fourPlayerMode)
						{
							this.cameraHelper.transform.position = new Vector3(zero.x + num23, zero.y + num24, this.cameraHelper.transform.position.z);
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
				else
				{
					if (this.gc.splitScreen)
					{
						this.cameraScript.gameObject.SetActive(true);
						this.cameraScriptS1.gameObject.SetActive(false);
						this.cameraScriptS2.gameObject.SetActive(false);
						if (this.gc.playerAgent.ghost || this.gc.playerAgent.finishedLevel)
						{
							this.cameraScript.containerRigidbody.transform.position = this.gc.playerAgent2.tr.position;
						}
						else if (this.gc.playerAgent2.ghost || this.gc.playerAgent2.finishedLevel)
						{
							this.cameraScript.containerRigidbody.transform.position = this.gc.playerAgent.tr.position;
						}
						this.gc.playerAgent.agentCamera = this.cameraScript;
						this.gc.playerAgent2.agentCamera = this.cameraScript;
						this.dividerImage.enabled = false;
						this.gc.splitScreen = false;
						this.cameraScript.GetComponent<LightingSystem>().enabled = false;
						this.cameraScript.GetComponent<LightingSystem>().enabled = true;
					}
					if (base.name == "Camera")
					{
						this.cameraScript.zoomLevel = 0.9f;
					}
				}
				if (this.gc.splitScreen && base.name != "Camera" && !this.gc.debugControls)
				{
					this.zoomLevel = 0.8f;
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
		if (this.playerAgent.controllerType == "Keyboard" || this.playerAgent.controllerType == string.Empty || this.playerAgent.controllerType == null || !this.followTarget || ((this.gc.coopMode || this.gc.fourPlayerMode) && !this.gc.splitScreen && (!this.gc.coopMode || !(this.gc.ghostPlayer != null)) && (!this.gc.fourPlayerMode || !(this.playerAgent.mainGUI.arcadeGUIScript.CanGiveCamera() == null)) && this.gc.finishedLevelPlayer == null))
		{
			float num27 = this.gc.sessionDataBig.cameraSpeedKeyboard;
			if (num27 == 0f)
			{
				num27 = 0.1f;
			}
			if (this.fastLerpTime > 0f || this.gc.debugMode)
			{
				this.containerRigidbody.transform.position = Vector3.Lerp(this.containerRigidbody.transform.position, this.cameraHelper.transform.position, 0.1f * Time.deltaTime * 60f);
			}
			else
			{
				this.containerRigidbody.transform.position = Vector3.Lerp(this.containerRigidbody.transform.position, this.cameraHelper.transform.position, num27 * Time.deltaTime * 60f);
			}
		}
		else if (this.fastLerpTime > 0f)
		{
			this.containerRigidbody.transform.position = Vector3.Lerp(this.containerRigidbody.transform.position, new Vector3(this.playerAgent.target.tr.position.x + this.playerAgent.rb.velocity.x / num26, this.playerAgent.target.tr.position.y + this.playerAgent.rb.velocity.y / num26, this.playerAgent.target.tr.position.z), 0.1f * Time.deltaTime * 60f);
		}
		else if (this.playerAgent.mainGUI.invInterface.thrownItem != null || this.playerAgent.mainGUI.showingTarget)
		{
			this.containerRigidbody.transform.position = Vector3.Lerp(this.containerRigidbody.transform.position, new Vector3(this.targetHelperItemPos.x + this.playerAgent.rb.velocity.x / num26, this.targetHelperItemPos.y + this.playerAgent.rb.velocity.y / num26, this.targetHelperItemPos.z), 0.1f * Time.deltaTime * 60f);
		}
		else if (this.playerAgent.inventory.equippedWeapon.itemType == "WeaponThrown")
		{
			float num28 = num25;
			if (num28 == 0f)
			{
				num28 = 0.025f;
			}
			this.containerRigidbody.transform.position = Vector3.Lerp(this.containerRigidbody.transform.position, new Vector3(this.targetHelperItemPos.x + this.playerAgent.rb.velocity.x / num26, this.targetHelperItemPos.y + this.playerAgent.rb.velocity.y / num26, this.targetHelperItemPos.z), num28 * Time.deltaTime * 60f);
		}
		else
		{
			float num29 = num25;
			Vector3 vector2 = this.playerAgent.target.tr.position;
			if (num29 == 0f)
			{
				num29 = 0.025f;
				vector2 = this.playerAgent.tr.position;
			}
			this.containerRigidbody.transform.position = Vector3.Lerp(this.containerRigidbody.transform.position, new Vector3(vector2.x + this.playerAgent.rb.velocity.x / num26, vector2.y + this.playerAgent.rb.velocity.y / num26, this.playerAgent.target.tr.position.z), num29 * Time.deltaTime * 60f);
		}
		if (this.bumping)
		{
			if (this.bumpTime > 0f)
			{
				this.bumpHelperMovement.SetPositionToObject(this.containerRigidbody.gameObject);
				if (this.bumpAgent.controllerType == "Keyboard")
				{
					this.bumpHelperMovement.RotateToMouse(this.actualCamera);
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
				this.containerRigidbody.transform.position = this.bumpHelper.transform.position;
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
		this.actualCamera.ZoomFactor = Mathf.Lerp(this.actualCamera.ZoomFactor, this.zoomLevel, this.zoomSpeed * Time.deltaTime * 60f);
		this.worldSpaceCamera.ZoomFactor = this.actualCamera.ZoomFactor;
		this.originalCamera.orthographicSize = 5.4f / this.actualCamera.ZoomFactor;
		this.curPosition = this.tr.position;
	}
}
