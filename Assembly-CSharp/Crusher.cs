using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class Crusher : ObjectReal
{
	public Agent causerAgent;

	public bool crushing;

	public int state;

	private float stateTime;

	[SyncVar]
	public Vector3 originalPosition;

	[SyncVar]
	public Vector3 finalPosition;

	public Vector3 crusherCoilOriginalPosition;

	public Vector3 dangerHelperPosition;

	public Transform crusherCoil;

	public BoxCollider2D crusherCoilCollider;

	public MeshRenderer crusherCoilRenderer;

	public MeshRenderer shadowRenderer;

	private List<PlayfieldObject> myCollisionObjects = new List<PlayfieldObject>();

	public Collider2D movingObjectItemCollider;

	public Rigidbody2D movingObjectItemColliderRb;

	private float crushSpeed;

	public GameObject myBlocker;

	[SyncVar]
	public Vector3 blockerPos;

	public bool continuous;

	[SyncVar]
	public int continuousState;

	public int previousContinuousState;

	public float timeSinceLastPathChange;

	public bool agentsCanMove;

	public float timeToNextstate;

	public float state0Time;

	public float state1Time;

	public int stepCount;

	public GameObject coilColliders;

	public GameObject coilCollider1;

	public GameObject coilCollider2;

	public GameObject coilCollider3;

	public GameObject coilCollider4;

	public GameObject coilCollider5;

	public GameObject coilCollider6;

	public GameObject coilCollider7;

	public GameObject coilCollider8;

	public GameObject coilCollider9;

	public GameObject coilCollider10;

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		base.Networkinteractable = false;
		base.Networkhackable = true;
		this.noInterest = true;
		this.attachedToWall = true;
		this.noWreckage = true;
		base.NetworkfireProof = true;
		base.NetworknoLight = true;
		base.NetworkhazardDamage = 30;
		base.NetworkdamageThreshold = 300;
		base.NetworkdamageAccumulates = false;
		this.collidersDontDisappear = true;
		base.NetworkcantMakeFollowersAttack = true;
		this.agentsCanMove = true;
		this.timeToNextstate = this.state0Time;
		this.needsObjectCollideStay = true;
		this.objectCollider.enabled = false;
		this.movingObjectItemCollider.enabled = false;
		this.crusherCoil.GetComponent<BoxCollider2D>().enabled = false;
		this.coilColliders.gameObject.SetActive(false);
		this.go.isStatic = true;
		this.state = 0;
		this.state0Time = 3.5f;
		this.state1Time = 2f;
		this.crusherCoilOriginalPosition = this.crusherCoil.transform.position;
		this.crushSpeed = 12f;
		this.hasUpdate = true;
		this.powerBoxShutDown = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.causerAgent = null;
		this.crushing = false;
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		this.dangerHelperPosition = Vector3.zero;
		this.myCollisionObjects = new List<PlayfieldObject>();
		this.myBlocker = null;
		this.NetworkblockerPos = Vector3.zero;
		this.continuous = false;
		this.NetworkcontinuousState = 0;
		this.previousContinuousState = 0;
		this.timeSinceLastPathChange = 0f;
		this.stepCount = 0;
		base.StopAllCoroutines();
		this.dangerHelper.RevertAllVars();
		this.pathingHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.movingObjectItemCollider = this.tr.Find("MovingObjectItemCollider").GetComponent<BoxCollider2D>();
		this.movingObjectItemColliderRb = this.movingObjectItemCollider.GetComponent<Rigidbody2D>();
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.crusherCoil = this.tr.Find("CrusherCoil").transform;
		this.crusherCoilCollider = this.crusherCoil.GetComponent<BoxCollider2D>();
		this.crusherCoilRenderer = this.crusherCoil.transform.Find("CrusherCoilSprite").GetComponent<MeshRenderer>();
		this.coilColliders = this.tr.Find("CrusherCoilColliders").gameObject;
		this.coilCollider1 = this.coilColliders.transform.GetChild(0).gameObject;
		this.coilCollider2 = this.coilColliders.transform.GetChild(1).gameObject;
		this.coilCollider3 = this.coilColliders.transform.GetChild(2).gameObject;
		this.coilCollider4 = this.coilColliders.transform.GetChild(3).gameObject;
		this.coilCollider5 = this.coilColliders.transform.GetChild(4).gameObject;
		this.coilCollider6 = this.coilColliders.transform.GetChild(5).gameObject;
		this.coilCollider7 = this.coilColliders.transform.GetChild(6).gameObject;
		this.coilCollider8 = this.coilColliders.transform.GetChild(7).gameObject;
		this.coilCollider9 = this.coilColliders.transform.GetChild(8).gameObject;
		this.coilCollider10 = this.coilColliders.transform.GetChild(9).gameObject;
		this.SetVars();
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.dangerHelper.RecycleAwake();
		this.pathingHelper.RecycleAwake();
	}

	protected override void Start()
	{
		base.Start();
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		if (!this.gc.serverPlayer)
		{
			base.StartCoroutine(this.FindBlockerAfterStart());
		}
		if (this.gc.serverPlayer)
		{
			this.NetworkoriginalPosition = this.tr.position;
			this.FindFinalPosition();
		}
		this.dangerHelper.tr.position = new Vector3((this.originalPosition.x + this.finalPosition.x) / 2f, (this.originalPosition.y + this.finalPosition.y) / 2f, this.dangerHelper.tr.position.z);
		if (this.direction == "N" || this.direction == "S")
		{
			this.crusherCoil.GetComponent<BoxCollider2D>().size = new Vector2(0.64f, 0.64f);
			this.crusherCoil.GetComponent<BoxCollider2D>().offset = new Vector2(0f, 0f);
			this.objectCollider.size = new Vector2(0.64f, 0.64f);
			this.objectCollider.offset = new Vector2(0f, 0f);
			this.objectHitbox.size = new Vector2(0.64f, 0.64f);
			this.objectHitbox.offset = new Vector2(0f, 0f);
			this.dangerHelper.tr.localScale = new Vector3(1f, (float)(this.stepCount - 2), 1f);
			this.crusherCoil.transform.localEulerAngles = Vector3.zero;
			base.ChangeSprite("Crusher");
		}
		else
		{
			this.crusherCoil.GetComponent<BoxCollider2D>().size = new Vector2(0.64f, 0.64f);
			this.crusherCoil.GetComponent<BoxCollider2D>().offset = new Vector2(0f, 0f);
			this.objectCollider.size = new Vector2(0.64f, 0.64f);
			this.objectCollider.offset = new Vector2(0f, 0f);
			this.objectHitbox.size = new Vector2(0.64f, 0.64f);
			this.objectHitbox.offset = new Vector2(0f, 0f);
			this.dangerHelper.tr.localScale = new Vector3((float)(this.stepCount - 2), 1f, 1f);
			this.crusherCoil.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
			if (this.direction == "E")
			{
				base.ChangeSprite("CrusherE");
			}
			else
			{
				base.ChangeSprite("CrusherW");
			}
		}
		this.dangerHelperPosition = this.dangerHelper.tr.position;
		this.crusherCoil.position = new Vector3((this.originalPosition.x + this.tr.position.x) / 2f, (this.originalPosition.y + this.tr.position.y) / 2f, this.tr.position.z - 0.001f);
		this.objectCollider.enabled = false;
		this.movingObjectItemCollider.enabled = false;
		this.crusherCoil.GetComponent<BoxCollider2D>().enabled = false;
		this.coilColliders.gameObject.SetActive(false);
		this.objectSpriteNotActive = true;
		this.objectMeshRenderer.enabled = false;
		this.objectHitbox.enabled = false;
		this.crusherCoilRenderer.enabled = false;
		this.crusherCoilCollider.enabled = false;
		if (this.gc.challenges.Contains("LowHealth"))
		{
			base.NetworkhazardDamage = 20;
		}
		if (this.gc.levelTheme == 1 || this.gc.levelTheme == 2)
		{
			this.continuous = true;
			if (this.gc.serverPlayer)
			{
				this.NetworkcontinuousState = 1;
			}
			base.StartCoroutine(this.ContinuousCrush());
		}
		if (this.gc.serverPlayer && this.continuous)
		{
			try
			{
				this.SetupDanger();
			}
			catch
			{
				Debug.LogError("Couldn't set up danger: " + this);
			}
		}
		base.StartCoroutine(this.GetShadowRenderer());
		yield break;
	}

	private IEnumerator GetShadowRenderer()
	{
		while (this.objectShadow == null)
		{
			yield return null;
		}
		this.shadowRenderer = this.objectShadow.GetComponent<MeshRenderer>();
		this.shadowRenderer.enabled = false;
		yield break;
	}

	public void SetupDanger()
	{
		if (this.myBlocker == null && this.gc.serverPlayer)
		{
			Debug.LogError("Couldn't find Blocker for Crusher");
			base.RemoveMe();
			return;
		}
		Danger danger = this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "FireSpewer", "Varied");
		if (this.direction == "N" || this.direction == "S")
		{
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(0.32f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position));
			this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
		}
		else
		{
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position), 0.32f);
			this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
		}
		this.pathingHelper.transform.SetParent(this.dangerHelper.transform);
		if (this.direction == "N")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(3f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f - 0.16f);
		}
		else if (this.direction == "S")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(3f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.64f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f + 0.32f);
		}
		else if (this.direction == "E")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f, 3f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f - 0.16f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
		}
		else if (this.direction == "W")
		{
			danger.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f, 3f);
			danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f + 0.16f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
		}
		this.objectCollider.offset = new Vector2(0f, -0.06f);
		this.UpdateDanger();
		danger.noFlee = true;
		this.pathingHelper.GetComponent<BoxCollider2D>().enabled = false;
		danger.curPosition = danger.tr.position;
	}

	private IEnumerator ContinuousCrush()
	{
		if (this.gc.serverPlayer)
		{
			float waitTime = global::UnityEngine.Random.Range(0f, 0.5f);
			yield return new WaitForSeconds(waitTime);
			for (;;)
			{
				if (this.functional && !this.destroying && !this.destroyed && this.collidersDontDisappearActiveObject)
				{
					this.Crush(null);
				}
				yield return new WaitForSeconds(6f);
			}
		}
		else
		{
			for (;;)
			{
				if (this.previousContinuousState != this.continuousState)
				{
					if (this.continuousState == 2)
					{
						this.previousContinuousState = 2;
						this.Crush(null);
					}
					else if (this.continuousState == 1)
					{
						this.previousContinuousState = 1;
						this.StopCrushing();
					}
				}
				yield return null;
			}
		}
		yield break;
	}

	private IEnumerator FindBlockerAfterStart()
	{
		while (!this.gc.loadComplete)
		{
			yield return null;
		}
		this.myBlocker = this.gc.tileInfo.IsOverlapping(this.blockerPos, "Wall");
		yield break;
	}

	private void UpdateDanger()
	{
		base.StartCoroutine(this.gc.spawnerMain.UpdateDangerAfterLoad(this.dangerHelper.danger));
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "Crush")
			{
				this.Crush(causerAgent);
			}
		}
		this.noMoreObjectActions = false;
	}

	public void FindFinalPosition()
	{
		bool flag = false;
		while (!flag && this.stepCount < 100)
		{
			this.stepCount++;
			Vector2 zero = Vector2.zero;
			if (this.direction == "E")
			{
				zero = new Vector2(this.tr.position.x + (float)this.stepCount * 0.64f + 0.12f, this.tr.position.y);
			}
			else if (this.direction == "W")
			{
				zero = new Vector2(this.tr.position.x - (float)this.stepCount * 0.64f - 0.12f, this.tr.position.y);
			}
			else if (this.direction == "N")
			{
				zero = new Vector2(this.tr.position.x, this.tr.position.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (this.direction == "S")
			{
				zero = new Vector2(this.tr.position.x, this.tr.position.y - (float)this.stepCount * 0.64f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			if (this.myBlocker == null)
			{
				if (this.direction == "E")
				{
					zero = new Vector2(this.tr.position.x + (float)this.stepCount * 0.64f + 0.24f, this.tr.position.y);
				}
				else if (this.direction == "W")
				{
					zero = new Vector2(this.tr.position.x - (float)this.stepCount * 0.64f - 0.24f, this.tr.position.y);
				}
				else if (this.direction == "N")
				{
					zero = new Vector2(this.tr.position.x, this.tr.position.y + (float)this.stepCount * 0.64f - 0.32f);
				}
				else if (this.direction == "S")
				{
					zero = new Vector2(this.tr.position.x, this.tr.position.y - (float)this.stepCount * 0.64f - 0.12f);
				}
				this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			}
			if (this.myBlocker != null)
			{
				this.NetworkblockerPos = zero;
				flag = true;
				if (this.direction == "E")
				{
					this.NetworkfinalPosition = new Vector3(this.tr.position.x + (float)(this.stepCount - 1) * 0.64f + 0.12f, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
				}
				else if (this.direction == "W")
				{
					this.NetworkfinalPosition = new Vector3(this.tr.position.x - (float)(this.stepCount - 1) * 0.64f - 0.12f, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
				}
				else if (this.direction == "N")
				{
					this.NetworkfinalPosition = new Vector3(this.tr.position.x, this.tr.position.y + (float)(this.stepCount - 1) * 0.64f + 0.08f, -2f + (this.tr.position.y - (float)(this.stepCount - 1) * 0.64f - 0.08f) * 100f / 100000f);
				}
				else if (this.direction == "S")
				{
					this.NetworkfinalPosition = new Vector3(this.tr.position.x, this.tr.position.y - (float)(this.stepCount - 1) * 0.64f - 0.08f, -2f + (this.tr.position.y - (float)(this.stepCount - 1) * 0.64f - 0.08f) * 100f / 100000f);
				}
			}
		}
		if (this.direction == "N")
		{
			Vector3 vector = new Vector3(1f, (this.finalPosition.y - this.originalPosition.y) / 0.64f + 0.64f, 1f);
			this.coilCollider1.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 1f, 1f);
			this.coilCollider1.transform.localPosition = new Vector3(0f, -this.coilCollider1.transform.localScale.y / 2f, 1f);
			this.coilCollider2.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.9f, 1f);
			this.coilCollider2.transform.localPosition = new Vector3(0f, -this.coilCollider2.transform.localScale.y / 2f, 1f);
			this.coilCollider3.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.8f, 1f);
			this.coilCollider3.transform.localPosition = new Vector3(0f, -this.coilCollider3.transform.localScale.y / 2f, 1f);
			this.coilCollider4.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.7f, 1f);
			this.coilCollider4.transform.localPosition = new Vector3(0f, -this.coilCollider4.transform.localScale.y / 2f, 1f);
			this.coilCollider5.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.6f, 1f);
			this.coilCollider5.transform.localPosition = new Vector3(0f, -this.coilCollider5.transform.localScale.y / 2f, 1f);
			this.coilCollider6.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.5f, 1f);
			this.coilCollider6.transform.localPosition = new Vector3(0f, -this.coilCollider6.transform.localScale.y / 2f, 1f);
			this.coilCollider7.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.4f, 1f);
			this.coilCollider7.transform.localPosition = new Vector3(0f, -this.coilCollider7.transform.localScale.y / 2f, 1f);
			this.coilCollider8.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.3f, 1f);
			this.coilCollider8.transform.localPosition = new Vector3(0f, -this.coilCollider8.transform.localScale.y / 2f, 1f);
			this.coilCollider9.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.2f, 1f);
			this.coilCollider9.transform.localPosition = new Vector3(0f, -this.coilCollider9.transform.localScale.y / 2f, 1f);
			this.coilCollider10.transform.localScale = new Vector3(0.64f, vector.y * 0.64f * 0.1f, 1f);
			this.coilCollider10.transform.localPosition = new Vector3(0f, -this.coilCollider10.transform.localScale.y / 2f, 1f);
		}
		else if (this.direction == "E")
		{
			Vector3 vector2 = new Vector3((this.finalPosition.x - this.originalPosition.x) / 0.64f + 0.64f, 1f, 1f);
			this.coilCollider1.transform.localScale = new Vector3(vector2.x * 0.64f * 1f, 0.64f, 1f);
			this.coilCollider1.transform.localPosition = new Vector3(-this.coilCollider1.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider2.transform.localScale = new Vector3(vector2.x * 0.64f * 0.9f, 0.64f, 1f);
			this.coilCollider2.transform.localPosition = new Vector3(-this.coilCollider2.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider3.transform.localScale = new Vector3(vector2.x * 0.64f * 0.8f, 0.64f, 1f);
			this.coilCollider3.transform.localPosition = new Vector3(-this.coilCollider3.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider4.transform.localScale = new Vector3(vector2.x * 0.64f * 0.7f, 0.64f, 1f);
			this.coilCollider4.transform.localPosition = new Vector3(-this.coilCollider4.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider5.transform.localScale = new Vector3(vector2.x * 0.64f * 0.6f, 0.64f, 1f);
			this.coilCollider5.transform.localPosition = new Vector3(-this.coilCollider5.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider6.transform.localScale = new Vector3(vector2.x * 0.64f * 0.5f, 0.64f, 1f);
			this.coilCollider6.transform.localPosition = new Vector3(-this.coilCollider6.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider7.transform.localScale = new Vector3(vector2.x * 0.64f * 0.4f, 0.64f, 1f);
			this.coilCollider7.transform.localPosition = new Vector3(-this.coilCollider7.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider8.transform.localScale = new Vector3(vector2.x * 0.64f * 0.3f, 0.64f, 1f);
			this.coilCollider8.transform.localPosition = new Vector3(-this.coilCollider8.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider9.transform.localScale = new Vector3(vector2.x * 0.64f * 0.2f, 0.64f, 1f);
			this.coilCollider9.transform.localPosition = new Vector3(-this.coilCollider9.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider10.transform.localScale = new Vector3(vector2.x * 0.64f * 0.1f, 0.64f, 1f);
			this.coilCollider10.transform.localPosition = new Vector3(-this.coilCollider10.transform.localScale.x / 2f, 0f, 1f);
		}
		else if (this.direction == "W")
		{
			Vector3 vector3 = new Vector3((this.originalPosition.x - this.finalPosition.x) / 0.64f + 0.64f, 1f, 1f);
			this.coilCollider1.transform.localScale = new Vector3(vector3.x * 0.64f * 1f, 0.64f, 1f);
			this.coilCollider1.transform.localPosition = new Vector3(this.coilCollider1.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider2.transform.localScale = new Vector3(vector3.x * 0.64f * 0.9f, 0.64f, 1f);
			this.coilCollider2.transform.localPosition = new Vector3(this.coilCollider2.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider3.transform.localScale = new Vector3(vector3.x * 0.64f * 0.8f, 0.64f, 1f);
			this.coilCollider3.transform.localPosition = new Vector3(this.coilCollider3.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider4.transform.localScale = new Vector3(vector3.x * 0.64f * 0.7f, 0.64f, 1f);
			this.coilCollider4.transform.localPosition = new Vector3(this.coilCollider4.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider5.transform.localScale = new Vector3(vector3.x * 0.64f * 0.6f, 0.64f, 1f);
			this.coilCollider5.transform.localPosition = new Vector3(this.coilCollider5.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider6.transform.localScale = new Vector3(vector3.x * 0.64f * 0.5f, 0.64f, 1f);
			this.coilCollider6.transform.localPosition = new Vector3(this.coilCollider6.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider7.transform.localScale = new Vector3(vector3.x * 0.64f * 0.4f, 0.64f, 1f);
			this.coilCollider7.transform.localPosition = new Vector3(this.coilCollider7.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider8.transform.localScale = new Vector3(vector3.x * 0.64f * 0.3f, 0.64f, 1f);
			this.coilCollider8.transform.localPosition = new Vector3(this.coilCollider8.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider9.transform.localScale = new Vector3(vector3.x * 0.64f * 0.2f, 0.64f, 1f);
			this.coilCollider9.transform.localPosition = new Vector3(this.coilCollider9.transform.localScale.x / 2f, 0f, 1f);
			this.coilCollider10.transform.localScale = new Vector3(vector3.x * 0.64f * 0.1f, 0.64f, 1f);
			this.coilCollider10.transform.localPosition = new Vector3(this.coilCollider10.transform.localScale.x / 2f, 0f, 1f);
		}
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		if (myAgent != null)
		{
			myAgent.objectMult.ObjectAction(this.objectNetID, "Crush");
		}
		else
		{
			this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "Crush");
		}
		this.Crush(myAgent);
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void InteractFar(Agent agent)
	{
		base.InteractFar(agent);
		this.Crush(this.interactingAgent);
		base.StopInteraction();
	}

	public override void DetermineButtons()
	{
		base.DetermineButtons();
		this.buttons.Add("Crush");
	}

	public override void PressedButton(string buttonText)
	{
		base.PressedButton(buttonText);
		if (buttonText != null)
		{
			if (buttonText == "Crush")
			{
				this.Crush(this.interactingAgent);
				base.StopInteraction();
				return;
			}
		}
		base.StopInteraction();
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		this.MyCollision(collidingObject, isTrigger);
	}

	public override void ObjectCollideStay(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
		this.MyCollision(collidingObject, isTrigger);
	}

	public override void ObjectCollideWall(GameObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideWall(collidingObject, isTrigger);
		this.MyCollision(null, isTrigger);
	}

	public void MyCollision(PlayfieldObject collidingObject, bool isTrigger)
	{
		if (!this.myCollisionObjects.Contains(collidingObject))
		{
			if (!(collidingObject == null))
			{
				if (collidingObject.CompareTag("ObjectReal"))
				{
					if ((this.state == 1 || (this.state == 2 && this.stateTime < 0.1f)) && this.myBlocker != null)
					{
						ObjectReal objectReal = (ObjectReal)collidingObject;
						if (!objectReal.notRealObject && objectReal.movingObject)
						{
							if (objectReal.OnFloor)
							{
								objectReal.ObjectCollide(this, isTrigger);
							}
							else
							{
								objectReal.DestroyMeGeneric(this, null);
							}
						}
					}
				}
				else if (collidingObject.CompareTag("Item"))
				{
					if ((this.state == 1 || (this.state == 2 && this.stateTime < 0.1f)) && this.myBlocker != null)
					{
						Item item = (Item)collidingObject;
						item.Damage(this);
						item.movement.KnockBack(base.gameObject, 200f, this);
						this.gc.audioHandler.Play(item, "ItemHitItem");
					}
				}
				else if (collidingObject.CompareTag("Agent"))
				{
					if ((this.state == 1 || (this.state == 2 && this.stateTime < 0.1f)) && this.myBlocker != null)
					{
						Agent agent = (Agent)collidingObject;
						if (this.gc.serverPlayer && agent.isPlayer > 0 && !agent.localPlayer)
						{
							return;
						}
						if (!this.gc.serverPlayer && !agent.localPlayer)
						{
							return;
						}
						if (!agent.objectAgent && !agent.disappeared && !agent.ghost && !agent.hologram && agent.movement.HasLOSObject360(this))
						{
							this.gc.audioHandler.Play(this, "PushTrapHit");
							agent.Damage(this);
							this.myCollisionObjects.Add(collidingObject);
						}
					}
					else if (this.state == 1)
					{
						Agent agent2 = (Agent)collidingObject;
						if (this.direction == "N" && agent2.tr.position.x > this.tr.position.x - 0.32f && agent2.tr.position.x < this.tr.position.x + 0.32f)
						{
							agent2.tr.position = new Vector3(agent2.tr.position.x, this.tr.position.y + 0.16f, agent2.tr.position.z);
						}
						else if (this.direction == "E" && agent2.tr.position.y > this.tr.position.y - 0.32f && agent2.tr.position.y < this.tr.position.y + 0.32f)
						{
							agent2.tr.position = new Vector3(this.tr.position.x + 0.16f, agent2.tr.position.y, agent2.tr.position.z);
						}
						else if (this.direction == "W" && agent2.tr.position.y > this.tr.position.y - 0.32f && agent2.tr.position.y < this.tr.position.y + 0.32f)
						{
							agent2.tr.position = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y, agent2.tr.position.z);
						}
					}
				}
			}
		}
	}

	public void Crush(Agent myAgent)
	{
		if (!this.crushing && !this.destroyed)
		{
			this.objectCollider.enabled = true;
			this.movingObjectItemCollider.enabled = true;
			this.coilColliders.gameObject.SetActive(true);
			this.objectSpriteNotActive = false;
			this.objectMeshRenderer.enabled = true;
			try
			{
				this.shadowRenderer.enabled = true;
			}
			catch
			{
				if (this.objectShadow != null)
				{
					this.shadowRenderer = this.objectShadow.GetComponent<MeshRenderer>();
					this.shadowRenderer.enabled = true;
				}
			}
			this.objectHitbox.enabled = true;
			this.crusherCoilRenderer.enabled = true;
			this.causerAgent = myAgent;
			base.Networkinteractable = false;
			base.Networkhackable = false;
			this.movingObject = true;
			this.go.isStatic = false;
			this.go.layer = 23;
			this.noBrokenSprite = true;
			this.NetworkcontinuousState = 2;
			this.timeSinceLastPathChange = 0f;
			this.timeToNextstate = this.state1Time;
			this.SimulateRb(true, true);
			this.crushing = true;
			this.state = 1;
			this.damageOnTouch = true;
			if (!this.continuous)
			{
				this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "Major", "Varied");
				this.UpdateDanger();
			}
			this.gc.audioHandler.Play(this, "PushTrap");
		}
	}

	public void StopCrushing()
	{
		this.objectCollider.enabled = false;
		this.movingObjectItemCollider.enabled = false;
		this.crusherCoil.GetComponent<BoxCollider2D>().enabled = false;
		this.coilColliders.gameObject.SetActive(false);
		base.Networkhackable = true;
		this.movingObject = false;
		this.go.isStatic = true;
		this.go.layer = 21;
		this.noBrokenSprite = true;
		this.NetworkcontinuousState = 1;
		this.timeToNextstate = this.state0Time;
		this.SimulateRb(false, true);
		this.crushing = false;
		try
		{
			if (!this.continuous)
			{
				this.dangerHelper.danger.DestroyMe(false);
			}
		}
		catch
		{
		}
		this.myCollisionObjects.Clear();
		this.objectSpriteNotActive = true;
		this.objectMeshRenderer.enabled = false;
		try
		{
			this.shadowRenderer.enabled = false;
		}
		catch
		{
			if (this.objectShadow != null)
			{
				this.shadowRenderer = this.objectShadow.GetComponent<MeshRenderer>();
				this.shadowRenderer.enabled = false;
			}
		}
		this.objectHitbox.enabled = false;
		this.crusherCoilRenderer.enabled = false;
		this.crusherCoilCollider.enabled = false;
		this.gc.audioHandler.Fade(this, "PushTrapRetract");
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)this.damageThreshold)
		{
			foreach (PlayfieldObject playfieldObject in this.myCollisionObjects)
			{
				if (playfieldObject.playfieldObjectType == "Agent")
				{
					Agent agent = (Agent)playfieldObject;
				}
			}
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe()
	{
		this.StopCrushing();
		base.DestroyMe();
		this.SimulateRb(false, true);
	}

	public bool MustStop(Agent myAgent)
	{
		if (myAgent.dontStopForDanger || myAgent.ghost)
		{
			return false;
		}
		base.SetMustStopAgentHelperPos(myAgent, this.direction);
		Vector3 position = myAgent.agentHelperTr.position;
		Vector3 position2 = myAgent.tr.position;
		if (this.direction == "N" || this.direction == "S")
		{
			if (position.x > this.curPosition.x && position2.x < this.curPosition.x - 0.96f)
			{
				return true;
			}
			if (position.x < this.curPosition.x && position2.x > this.curPosition.x + 0.96f)
			{
				return true;
			}
		}
		else
		{
			if (position.y > this.curPosition.y && position2.y < this.curPosition.y - 0.96f)
			{
				return true;
			}
			if (position.y < this.curPosition.y && position2.y > this.curPosition.y + 0.96f)
			{
				return true;
			}
		}
		return false;
	}

	public void ToggleFunctional()
	{
		if (this.functional)
		{
			this.MakeNonFunctional(null);
		}
		else
		{
			this.MakeFunctional();
		}
	}

	public override void MakeFunctional()
	{
		base.MakeFunctional();
		if (!this.functional)
		{
			base.Networkfunctional = true;
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
		}
	}

	public override void SimulateRb(bool isSimulated, bool changeStatus)
	{
		if (changeStatus)
		{
			this.simulatedRb = isSimulated;
		}
		this.movingObjectItemColliderRb.simulated = isSimulated;
		if (!isSimulated)
		{
			this.movingObjectItemColliderRb.Sleep();
		}
		if (this.collidersDontDisappearActiveObject && !this.destroying && !this.destroyed)
		{
			this.rb.simulated = isSimulated;
			this.objectSprite.rb.simulated = isSimulated;
		}
		else
		{
			this.rb.simulated = isSimulated;
			this.objectSprite.rb.simulated = false;
			this.rb.Sleep();
			this.objectSprite.rb.Sleep();
		}
	}

	public void SetCoilCollider(float myScale)
	{
		if (myScale < 0.1f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(true);
		}
		else if (myScale >= 0.1f && myScale < 0.2f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(true);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale < 0.2f && myScale < 0.3f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(true);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale < 0.3f && myScale < 0.4f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(true);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale < 0.4f && myScale < 0.5f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(true);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale < 0.5f && myScale < 0.6f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(true);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale < 0.6f && myScale < 0.7f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(true);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale < 0.7f && myScale < 0.8f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(true);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale < 0.8f && myScale < 0.9f)
		{
			this.coilCollider1.SetActive(false);
			this.coilCollider2.SetActive(true);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
		else if (myScale >= 0.9f)
		{
			this.coilCollider1.SetActive(true);
			this.coilCollider2.SetActive(false);
			this.coilCollider3.SetActive(false);
			this.coilCollider4.SetActive(false);
			this.coilCollider5.SetActive(false);
			this.coilCollider6.SetActive(false);
			this.coilCollider7.SetActive(false);
			this.coilCollider8.SetActive(false);
			this.coilCollider9.SetActive(false);
			this.coilCollider10.SetActive(false);
		}
	}

	public override void ObjectUpdate()
	{
		Vector3 vector = this.tr.position;
		if (this.gc.serverPlayer && this.continuous && this.gc.loadComplete && !this.destroyed && !this.destroying && this.functional)
		{
			bool flag = false;
			if (this.state == 0)
			{
				this.timeToNextstate -= Time.deltaTime;
				if (this.timeToNextstate < 1f)
				{
					flag = true;
				}
				else if (this.timeToNextstate <= this.state0Time - 0.2f && !this.agentsCanMove)
				{
					List<Collider2D> colliderList = this.dangerHelper.danger.colliderList;
					for (int i = 0; i < colliderList.Count; i++)
					{
						Collider2D collider2D = colliderList[i];
						if (collider2D != null && collider2D.CompareTag("AgentSprite"))
						{
							Agent agent = collider2D.GetComponent<ObjectSprite>().agent;
							agent.SetTempDontMove(false);
							agent.SetTempRun(true, 0f);
							agent.tempRun = true;
						}
					}
					this.agentsCanMove = true;
				}
			}
			if (this.state > 0 || flag)
			{
				this.timeToNextstate -= Time.deltaTime;
				this.timeSinceLastPathChange -= Time.deltaTime;
				if (this.timeSinceLastPathChange <= 0f || flag)
				{
					this.timeSinceLastPathChange = 0.2f;
					if (this.dangerHelper != null)
					{
						List<Collider2D> colliderList2 = this.dangerHelper.danger.colliderList;
						for (int j = 0; j < colliderList2.Count; j++)
						{
							Collider2D collider2D2 = colliderList2[j];
							if (collider2D2 != null && collider2D2.CompareTag("AgentSprite"))
							{
								Agent agent2 = collider2D2.GetComponent<ObjectSprite>().agent;
								if (this.MustStop(agent2))
								{
									agent2.SetTempDontMove(true);
								}
								else
								{
									agent2.SetTempDontMove(false);
								}
							}
						}
					}
					this.agentsCanMove = false;
				}
				if (this.timeToNextstate <= 0f)
				{
				}
			}
		}
		if (this.state != 0)
		{
			if (this.state == 1)
			{
				string direction = this.direction;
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
									float num = vector.x - Time.deltaTime * this.crushSpeed;
									this.tr.position = new Vector3(num, vector.y, -2f + vector.y * 100f / 100000f);
								}
							}
							else
							{
								float num = vector.x + Time.deltaTime * this.crushSpeed;
								this.tr.position = new Vector3(num, vector.y, -2f + vector.y * 100f / 100000f);
							}
						}
						else
						{
							float num = vector.y - Time.deltaTime * this.crushSpeed;
							this.tr.position = new Vector3(vector.x, num, -2f + num * 100f / 100000f);
						}
					}
					else
					{
						float num = vector.y + Time.deltaTime * this.crushSpeed;
						this.tr.position = new Vector3(vector.x, num, -2f + num * 100f / 100000f);
					}
				}
				vector = this.tr.position;
				this.dangerHelper.tr.position = this.dangerHelperPosition;
				string direction2 = this.direction;
				if (direction2 != null)
				{
					if (!(direction2 == "N"))
					{
						if (!(direction2 == "S"))
						{
							if (!(direction2 == "E"))
							{
								if (direction2 == "W")
								{
									if (vector.x <= this.finalPosition.x)
									{
										this.tr.position = this.finalPosition;
										vector = this.tr.position;
										this.state = 2;
										this.damageOnTouch = false;
										this.gc.audioHandler.Stop(this, "PushTrap");
										this.gc.audioHandler.Play(this, "PushTrapHitWall");
									}
								}
							}
							else if (vector.x >= this.finalPosition.x)
							{
								this.tr.position = this.finalPosition;
								vector = this.tr.position;
								this.state = 2;
								this.damageOnTouch = false;
								this.gc.audioHandler.Stop(this, "PushTrap");
								this.gc.audioHandler.Play(this, "PushTrapHitWall");
							}
						}
						else if (vector.y <= this.finalPosition.y)
						{
							this.tr.position = this.finalPosition;
							vector = this.tr.position;
							this.state = 2;
							this.damageOnTouch = false;
							this.gc.audioHandler.Stop(this, "PushTrap");
							this.gc.audioHandler.Play(this, "PushTrapHitWall");
						}
					}
					else if (vector.y >= this.finalPosition.y)
					{
						this.tr.position = this.finalPosition;
						vector = this.tr.position;
						this.state = 2;
						this.damageOnTouch = false;
						this.gc.audioHandler.Stop(this, "PushTrap");
						this.gc.audioHandler.Play(this, "PushTrapHitWall");
					}
				}
				float num2 = 0f;
				if (this.direction == "N")
				{
					this.crusherCoil.position = new Vector3((this.originalPosition.x + vector.x) / 2f, (this.originalPosition.y + vector.y) / 2f - 0.16f, vector.z - 0.001f);
					this.crusherCoil.localScale = new Vector3(1f, (vector.y - this.originalPosition.y) / 0.64f + 0.64f, 1f);
					num2 = (vector.y - this.originalPosition.y) / (this.finalPosition.y - this.originalPosition.y);
				}
				else if (this.direction == "E")
				{
					this.crusherCoil.position = new Vector3((this.originalPosition.x + vector.x) / 2f - 0.16f, (this.originalPosition.y + vector.y) / 2f, vector.z + 0.001f);
					this.crusherCoil.localScale = new Vector3(1f, (vector.x - this.originalPosition.x) / 0.64f + 0.96f, 1f);
					num2 = (vector.x - this.originalPosition.x) / (this.finalPosition.x - this.originalPosition.x);
				}
				else if (this.direction == "W")
				{
					this.crusherCoil.position = new Vector3((this.originalPosition.x + vector.x) / 2f + 0.16f, (this.originalPosition.y + vector.y) / 2f, vector.z + 0.001f);
					this.crusherCoil.localScale = new Vector3(1f, (vector.x - this.originalPosition.x) / 0.64f - 0.96f, 1f);
					num2 = (this.originalPosition.x - vector.x) / (this.originalPosition.x - this.finalPosition.x);
				}
				if (this.direction == "N" || this.direction == "S")
				{
					if (this.crusherCoil.localScale.y < 1f)
					{
						this.crusherCoil.localScale = new Vector3(1f, 1f, 1f);
					}
				}
				else if (this.crusherCoil.localScale.x < 1f)
				{
					this.crusherCoil.localScale = new Vector3(1f, 1f, 1f);
				}
				this.SetCoilCollider(num2);
			}
			else if (this.state == 2)
			{
				this.stateTime += Time.deltaTime;
				if (this.stateTime > 2f)
				{
					this.state = 3;
					this.stateTime = 0f;
					this.gc.audioHandler.Play(this, "PushTrapRetract");
					foreach (PlayfieldObject playfieldObject in this.myCollisionObjects)
					{
						if (playfieldObject.playfieldObjectType == "Agent")
						{
							Agent agent3 = (Agent)playfieldObject;
						}
					}
				}
			}
			else if (this.state == 3)
			{
				string direction3 = this.direction;
				if (direction3 != null)
				{
					if (!(direction3 == "N"))
					{
						if (!(direction3 == "S"))
						{
							if (!(direction3 == "E"))
							{
								if (direction3 == "W")
								{
									float num3 = vector.x + Time.deltaTime * this.crushSpeed;
									this.tr.position = new Vector3(num3, vector.y, -2f + vector.y * 100f / 100000f);
								}
							}
							else
							{
								float num3 = vector.x - Time.deltaTime * this.crushSpeed;
								this.tr.position = new Vector3(num3, vector.y, -2f + vector.y * 100f / 100000f);
							}
						}
						else
						{
							float num3 = vector.y + Time.deltaTime * this.crushSpeed;
							this.tr.position = new Vector3(vector.x, num3, -2f + num3 * 100f / 100000f);
						}
					}
					else
					{
						float num3 = vector.y - Time.deltaTime * this.crushSpeed;
						this.tr.position = new Vector3(vector.x, num3, -2f + num3 * 100f / 100000f);
					}
				}
				vector = this.tr.position;
				this.dangerHelper.tr.position = this.dangerHelperPosition;
				string direction4 = this.direction;
				if (direction4 != null)
				{
					if (!(direction4 == "N"))
					{
						if (!(direction4 == "S"))
						{
							if (!(direction4 == "E"))
							{
								if (direction4 == "W")
								{
									if (vector.x >= this.originalPosition.x)
									{
										this.tr.position = this.originalPosition;
										vector = this.tr.position;
										this.state = 0;
									}
								}
							}
							else if (vector.x <= this.originalPosition.x)
							{
								this.tr.position = this.originalPosition;
								vector = this.tr.position;
								this.state = 0;
							}
						}
						else if (vector.y >= this.originalPosition.y)
						{
							this.tr.position = this.originalPosition;
							vector = this.tr.position;
							this.state = 0;
						}
					}
					else if (vector.y <= this.originalPosition.y)
					{
						this.tr.position = this.originalPosition;
						vector = this.tr.position;
						this.state = 0;
					}
				}
				float num4 = 0f;
				if (this.direction == "N")
				{
					this.crusherCoil.position = new Vector3((this.originalPosition.x + vector.x) / 2f, (this.originalPosition.y + vector.y) / 2f - 0.16f, vector.z - 0.001f);
					this.crusherCoil.localScale = new Vector3(1f, (vector.y - this.originalPosition.y) / 0.64f + 0.64f, 1f);
					num4 = (vector.y - this.originalPosition.y) / (this.finalPosition.y - this.originalPosition.y);
				}
				else if (this.direction == "E")
				{
					this.crusherCoil.position = new Vector3((this.originalPosition.x + vector.x) / 2f - 0.16f, (this.originalPosition.y + vector.y) / 2f, vector.z + 0.001f);
					this.crusherCoil.localScale = new Vector3(1f, (vector.x - this.originalPosition.x) / 0.64f + 0.96f, 1f);
					num4 = (vector.x - this.originalPosition.x) / (this.finalPosition.x - this.originalPosition.x);
				}
				else if (this.direction == "W")
				{
					this.crusherCoil.position = new Vector3((this.originalPosition.x + vector.x) / 2f + 0.16f, (this.originalPosition.y + vector.y) / 2f, vector.z + 0.001f);
					this.crusherCoil.localScale = new Vector3(1f, (vector.x - this.originalPosition.x) / 0.64f - 0.96f, 1f);
					num4 = (this.originalPosition.x - vector.x) / (this.originalPosition.x - this.finalPosition.x);
				}
				if (this.direction == "N" || this.direction == "S")
				{
					if (this.crusherCoil.localScale.y < 1f)
					{
						this.crusherCoil.localScale = new Vector3(1f, 1f, 1f);
					}
				}
				else if (this.crusherCoil.localScale.x < 1f)
				{
					this.crusherCoil.localScale = new Vector3(1f, 1f, 1f);
				}
				this.SetCoilCollider(num4);
				if (this.state == 0)
				{
					this.StopCrushing();
				}
			}
		}
	}

	private void UNetVersion()
	{
	}

	public Vector3 NetworkoriginalPosition
	{
		get
		{
			return this.originalPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.originalPosition, 1048576U);
		}
	}

	public Vector3 NetworkfinalPosition
	{
		get
		{
			return this.finalPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.finalPosition, 2097152U);
		}
	}

	public Vector3 NetworkblockerPos
	{
		get
		{
			return this.blockerPos;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.blockerPos, 4194304U);
		}
	}

	public int NetworkcontinuousState
	{
		get
		{
			return this.continuousState;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.continuousState, 8388608U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.originalPosition);
			writer.Write(this.finalPosition);
			writer.Write(this.blockerPos);
			writer.WritePackedUInt32((uint)this.continuousState);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.originalPosition);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.finalPosition);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.blockerPos);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32((uint)this.continuousState);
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
			this.originalPosition = reader.ReadVector3();
			this.finalPosition = reader.ReadVector3();
			this.blockerPos = reader.ReadVector3();
			this.continuousState = (int)reader.ReadPackedUInt32();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.originalPosition = reader.ReadVector3();
		}
		if ((num & 2097152) != 0)
		{
			this.finalPosition = reader.ReadVector3();
		}
		if ((num & 4194304) != 0)
		{
			this.blockerPos = reader.ReadVector3();
		}
		if ((num & 8388608) != 0)
		{
			this.continuousState = (int)reader.ReadPackedUInt32();
		}
	}
}
