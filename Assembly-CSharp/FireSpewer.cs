using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public class FireSpewer : ObjectReal
{
	public float timeToNextstate;

	public float timeSinceLastBullet;

	public float timeSinceLastFlamethrowerFire;

	public float timeSinceLastPathChange;

	private string movementDirection;

	public float state0Time;

	public float state1Time;

	public bool agentsCanMove;

	private Danger movingDanger;

	private Vector3 originalPosition;

	private Vector3 movingDangerPos;

	private GameObject myBlocker;

	private GameObject myBlockerMoving1;

	private GameObject myBlockerMoving2;

	public bool clientCanStartMoving;

	private bool foundWall;

	private int stepCount;

	public int state
	{
		get
		{
			return this.ora.intList[0];
		}
		set
		{
			this.ora.intList[0] = value;
		}
	}

	public Vector3 particleStoppingPointFireSpewer
	{
		get
		{
			return this.ora.vector3_1;
		}
		set
		{
			this.ora.Networkvector3_1 = value;
		}
	}

	public Vector3 firstTrackPosition
	{
		get
		{
			return this.ora.vector3_2;
		}
		set
		{
			this.ora.Networkvector3_2 = value;
		}
	}

	public float northLimit
	{
		get
		{
			return this.ora.floatList[0];
		}
		set
		{
			this.ora.floatList[0] = value;
		}
	}

	public float southLimit
	{
		get
		{
			return this.ora.floatList[1];
		}
		set
		{
			this.ora.floatList[1] = value;
		}
	}

	public float eastLimit
	{
		get
		{
			return this.ora.floatList[2];
		}
		set
		{
			this.ora.floatList[2] = value;
		}
	}

	public float westLimit
	{
		get
		{
			return this.ora.floatList[3];
		}
		set
		{
			this.ora.floatList[3] = value;
		}
	}

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.2f;
		base.interactable = false;
		this.hazardType = "NoFlee";
		base.fireProof = true;
		this.noInterest = true;
		this.attachedToWall = true;
		this.state0Time = 2f;
		this.state1Time = 2f;
		this.timeToNextstate = this.state0Time;
		base.damageThreshold = 15;
		this.agentsCanMove = true;
		if (this.gc.levelType == "Tutorial")
		{
			this.spawnChanceSpecial = false;
		}
		else
		{
			this.spawnChanceSpecial = true;
		}
		this.hasUpdate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		this.state = 0;
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastFlamethrowerFire = 0f;
		this.timeSinceLastPathChange = 0f;
		this.movementDirection = string.Empty;
		this.movingDanger = null;
		this.movingDangerPos = Vector3.zero;
		this.originalPosition = Vector3.zero;
		this.firstTrackPosition = Vector3.zero;
		this.myBlocker = null;
		this.myBlockerMoving1 = null;
		this.myBlockerMoving2 = null;
		this.clientCanStartMoving = false;
		this.foundWall = false;
		this.stepCount = 0;
		base.StopAllCoroutines();
		this.dangerHelper.RevertAllVars();
		this.pathingHelper.RevertAllVars();
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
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
		if (this.gc.serverPlayer)
		{
			this.eastLimit = 99999f;
			this.northLimit = 99999f;
			this.westLimit = 0f;
			this.southLimit = 0f;
		}
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		while (!this.gc.loadLevel.startedSetupMore)
		{
			yield return null;
		}
		this.originalPosition = this.tr.position;
		if (this.extraVar == 1)
		{
			this.BecomeMovingObject();
		}
		else
		{
			this.clientCanStartMoving = true;
		}
		global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
		this.state0Time = global::UnityEngine.Random.Range(1f, 3f);
		this.state1Time = global::UnityEngine.Random.Range(1f, 3f);
		this.timeToNextstate = this.state0Time;
		float myDir = 0f;
		string direction = base.direction;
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
							myDir = 90f;
							this.dangerHelper.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
						}
					}
					else
					{
						myDir = 270f;
						this.dangerHelper.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
					}
				}
				else
				{
					myDir = 180f;
				}
			}
			else
			{
				myDir = 0f;
			}
		}
		this.tr.rotation = Quaternion.Euler(0f, 0f, myDir);
		this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		while (!this.foundWall && this.stepCount < 100)
		{
			this.stepCount++;
			Vector2 zero = Vector2.zero;
			if (base.direction == "E")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f + 0.08f, this.originalPosition.y);
			}
			else if (base.direction == "W")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f - 0.08f, this.originalPosition.y);
			}
			else if (base.direction == "N")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (base.direction == "S")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)this.stepCount * 0.64f - 0.08f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			this.gc.tileInfo.GetTileData(zero).dangerousToWalk = true;
			if (base.direction == "E" || base.direction == "W")
			{
				this.gc.tileInfo.GetTileData(new Vector2(zero.x, zero.y + 0.64f)).dangerousToWalk = true;
				this.gc.tileInfo.GetTileData(new Vector2(zero.x, zero.y - 0.64f)).dangerousToWalk = true;
			}
			else
			{
				this.gc.tileInfo.GetTileData(new Vector2(zero.x + 0.64f, zero.y)).dangerousToWalk = true;
				this.gc.tileInfo.GetTileData(new Vector2(zero.x - 0.64f, zero.y)).dangerousToWalk = true;
			}
			if (this.myBlocker != null)
			{
				this.foundWall = true;
			}
		}
		if (this.stepCount > 6)
		{
			this.stepCount = 6;
		}
		if (this.movingObject && this.gc.serverPlayer)
		{
			this.foundWall = false;
			this.stepCount = 0;
			if (base.direction == "N" || base.direction == "S")
			{
				while (!this.foundWall && this.stepCount < 100)
				{
					this.stepCount++;
					Vector2 zero2 = Vector2.zero;
					zero2 = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y);
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
					if (this.myBlockerMoving1 == null)
					{
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite");
					}
					float num = -0.64f;
					if (this.myBlockerMoving1 == null)
					{
						if (base.direction == "N")
						{
							zero2 = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (base.direction == "S")
						{
							zero2 = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y + 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero2, "Wall"))
						{
							if (base.direction == "N")
							{
								zero2 = new Vector2(this.originalPosition.x + (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y - 0.64f);
							}
							else if (base.direction == "S")
							{
								zero2 = new Vector2(this.originalPosition.x + (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y + 0.64f);
							}
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
							num = 0f;
						}
					}
					if (this.myBlockerMoving1 != null)
					{
						this.foundWall = true;
						this.eastLimit = this.myBlockerMoving1.transform.position.x + num;
					}
				}
				this.foundWall = false;
				this.stepCount = 0;
				while (!this.foundWall && this.stepCount < 100)
				{
					this.stepCount++;
					Vector2 zero3 = Vector2.zero;
					zero3 = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y);
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
					if (this.myBlockerMoving2 == null)
					{
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite");
					}
					float num2 = 0.64f;
					if (this.myBlockerMoving2 == null)
					{
						if (base.direction == "N")
						{
							zero3 = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (base.direction == "S")
						{
							zero3 = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y + 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero3, "Wall"))
						{
							if (base.direction == "N")
							{
								zero3 = new Vector2(this.originalPosition.x - (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y - 0.64f);
							}
							else if (base.direction == "S")
							{
								zero3 = new Vector2(this.originalPosition.x - (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y + 0.64f);
							}
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
							num2 = 0f;
						}
					}
					if (this.myBlockerMoving2 != null)
					{
						this.foundWall = true;
						this.westLimit = this.myBlockerMoving2.transform.position.x + num2;
					}
				}
			}
			else
			{
				while (!this.foundWall && this.stepCount < 100)
				{
					this.stepCount++;
					Vector2 zero4 = Vector2.zero;
					zero4 = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)this.stepCount * 0.64f);
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
					if (this.myBlockerMoving1 == null)
					{
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "ObjectRealSprite");
					}
					float num3 = -0.64f;
					if (this.myBlockerMoving1 == null)
					{
						if (base.direction == "E")
						{
							zero4 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)this.stepCount * 0.64f);
						}
						else if (base.direction == "W")
						{
							zero4 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)this.stepCount * 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero4, "Wall"))
						{
							if (base.direction == "E")
							{
								zero4 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)(this.stepCount - 1) * 0.64f);
							}
							else if (base.direction == "W")
							{
								zero4 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)(this.stepCount - 1) * 0.64f);
							}
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
							num3 = 0f;
						}
					}
					if (this.myBlockerMoving1 != null)
					{
						this.foundWall = true;
						this.northLimit = this.myBlockerMoving1.transform.position.y + num3;
					}
				}
				this.foundWall = false;
				this.stepCount = 0;
				while (!this.foundWall && this.stepCount < 100)
				{
					this.stepCount++;
					Vector2 zero5 = Vector2.zero;
					zero5 = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)this.stepCount * 0.64f);
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
					if (this.myBlockerMoving2 == null)
					{
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "ObjectRealSprite");
					}
					float num4 = 0.64f;
					if (this.myBlockerMoving2 == null)
					{
						if (base.direction == "E")
						{
							zero5 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)this.stepCount * 0.64f);
						}
						else if (base.direction == "W")
						{
							zero5 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)this.stepCount * 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero5, "Wall"))
						{
							if (base.direction == "E")
							{
								zero5 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)(this.stepCount - 1) * 0.64f);
							}
							else if (base.direction == "W")
							{
								zero5 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)(this.stepCount - 1) * 0.64f);
							}
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
							num4 = 0f;
						}
					}
					if (this.myBlockerMoving2 != null)
					{
						this.foundWall = true;
						this.southLimit = this.myBlockerMoving2.transform.position.y + num4;
					}
				}
			}
		}
		base.StartCoroutine(base.SpawnObjectAgentAtStart());
		if (this.gc.serverPlayer)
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
		yield break;
	}

	public void SetupDanger()
	{
		if (this.myBlocker == null)
		{
			float num = 5f;
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num);
			if (base.direction == "S")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num / 2f);
			}
			else if (base.direction == "N")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num / 2f);
			}
			else if (base.direction == "E")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f, this.tr.position.y);
			}
			else if (base.direction == "W")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num, this.tr.position.y);
			}
		}
		else
		{
			Danger danger = this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "FireSpewer", "Varied");
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position));
			this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
			if (base.direction == "N")
			{
				danger.GetComponent<BoxCollider2D>().size = new Vector2(3f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f);
				danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f - 0.16f);
			}
			else if (base.direction == "S")
			{
				danger.GetComponent<BoxCollider2D>().size = new Vector2(3f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.64f);
				danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f + 0.32f);
			}
			else if (base.direction == "E")
			{
				danger.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f, 3f);
				danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f - 0.16f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
			}
			else if (base.direction == "W")
			{
				danger.GetComponent<BoxCollider2D>().size = new Vector2(Vector2.Distance(this.tr.position, this.myBlocker.transform.position) - 0.32f, 3f);
				danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f + 0.16f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
			}
			if (this.movingObject)
			{
				if (base.direction == "N" || base.direction == "S")
				{
					danger.GetComponent<BoxCollider2D>().size = new Vector2(this.eastLimit - this.westLimit, danger.GetComponent<BoxCollider2D>().size.y + 0.64f);
					danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.eastLimit + this.westLimit) / 2f, danger.GetComponent<BoxCollider2D>().transform.position.y);
				}
				else
				{
					danger.GetComponent<BoxCollider2D>().size = new Vector2(danger.GetComponent<BoxCollider2D>().size.x, this.northLimit - this.southLimit);
					danger.GetComponent<BoxCollider2D>().transform.position = new Vector2(danger.GetComponent<BoxCollider2D>().transform.position.x + 0.64f, (this.northLimit + this.southLimit) / 2f);
				}
				this.movingDanger = danger;
				this.movingDangerPos = danger.transform.position;
				this.pathingHelper.GetComponent<BoxCollider2D>().size = this.movingDanger.GetComponent<BoxCollider2D>().size;
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = this.movingDanger.GetComponent<BoxCollider2D>().transform.position;
			}
			this.objectCollider.offset = new Vector2(0f, -0.06f);
			danger.curPosition = danger.tr.position;
			if (!this.movingObject)
			{
				this.UpdateDanger();
				danger.noFlee = true;
			}
		}
	}

	public override void Trap(Agent myAgent)
	{
		base.Trap(myAgent);
		this.StartSpewing();
		if (!this.movingObject)
		{
			this.BecomeMovingObject();
		}
	}

	public override void Interact(Agent agent)
	{
		base.Interact(agent);
	}

	public override void ObjectAction(string myAction, string extraString, float extraFloat, Agent causerAgent, PlayfieldObject extraObject)
	{
		base.ObjectAction(myAction, extraString, extraFloat, causerAgent, extraObject);
		if (!this.noMoreObjectActions && myAction != null)
		{
			if (myAction == "StartMoving")
			{
				if (!this.clientCanStartMoving)
				{
					this.clientCanStartMoving = true;
					this.tr.position = this.firstTrackPosition;
				}
			}
		}
		this.noMoreObjectActions = false;
	}

	public void BecomeMovingObject()
	{
		this.movingObject = true;
		base.interactable = false;
		this.go.isStatic = false;
		this.objectCollider.isTrigger = true;
		this.go.layer = 23;
		this.noBrokenSprite = true;
		string direction = base.direction;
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
							this.movementDirection = "S";
						}
					}
					else
					{
						this.movementDirection = "N";
					}
				}
				else
				{
					this.movementDirection = "W";
				}
			}
			else
			{
				this.movementDirection = "E";
			}
		}
		this.FindColliderSize();
		this.SimulateRb(true, true);
	}

	public new void ChangePathing()
	{
		for (int i = 0; i < this.gc.agentList.Count; i++)
		{
			if (this.gc.agentList[i].pathing == 1)
			{
				this.gc.agentList[i].pathfindingAI.rePath = true;
			}
		}
	}

	public override void ObjectCollide(PlayfieldObject collidingObject, bool isTrigger)
	{
		base.ObjectCollide(collidingObject, isTrigger);
	}

	public override void ObjectCollideWall(GameObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideWall(collidingObject, isTrigger);
	}

	public void MyCollision(PlayfieldObject collidingObject)
	{
		bool flag = false;
		if (collidingObject == null)
		{
			flag = true;
		}
		else if (collidingObject.CompareTag("ObjectReal"))
		{
			ObjectReal objectReal = (ObjectReal)collidingObject;
			if (!objectReal.notRealObject && !objectReal.OnFloor)
			{
				flag = true;
			}
		}
		else if (collidingObject.CompareTag("Agent"))
		{
			Agent agent = (Agent)collidingObject;
			if (!agent.objectAgent)
			{
			}
		}
		if (flag)
		{
			if (this.movementDirection == "N")
			{
				this.movementDirection = "S";
			}
			else if (this.movementDirection == "S")
			{
				this.movementDirection = "N";
			}
			else if (this.movementDirection == "E")
			{
				this.movementDirection = "W";
			}
			else if (this.movementDirection == "W")
			{
				this.movementDirection = "E";
			}
			this.FindColliderSize();
			if (this.gc.serverPlayer && this.gc.multiplayerMode && (this.movementDirection == "N" || this.movementDirection == "E"))
			{
				this.firstTrackPosition = this.tr.position;
				this.gc.playerAgent.objectMult.ObjectAction(this.objectNetID, "StartMoving");
			}
		}
	}

	public void FindColliderSize()
	{
		if (this.movementDirection == "N")
		{
			this.objectCollider.size = new Vector2(0.32f, 0.28f);
			this.objectCollider.offset = new Vector2(0f, 0f);
		}
		else if (this.movementDirection == "S")
		{
			this.objectCollider.size = new Vector2(0.32f, 0.64f);
			this.objectCollider.offset = new Vector2(0f, 0f);
		}
		else
		{
			this.objectCollider.size = new Vector2(0.64f, 0.24f);
			this.objectCollider.offset = new Vector2(0f, 0f);
		}
	}

	public override void DamagedObject(PlayfieldObject damagerObject, float damageAmount)
	{
		base.DamagedObject(damagerObject, damageAmount);
		if (damageAmount >= (float)base.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.gc.audioHandler.Fade(this, "FireSpewerFire");
		if (this.dangerHelper.danger != null)
		{
			List<Collider2D> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				Collider2D collider2D = colliderList[i];
				if (collider2D != null && collider2D.CompareTag("AgentSprite"))
				{
					Agent agent = collider2D.GetComponent<ObjectSprite>().agent;
					agent.SetTempDontMove(false);
					agent.SetTempRun(false, 0f);
				}
			}
		}
		base.DestroyMe(damagerObject);
		this.SimulateRb(false, true);
	}

	private void UpdateDanger()
	{
		base.StartCoroutine(this.gc.spawnerMain.UpdateDangerAfterLoad(this.dangerHelper.danger));
	}

	public IEnumerator StartedFire(Bullet myBullet)
	{
		this.timeSinceLastFlamethrowerFire = 0f;
		yield return new WaitForSeconds(0.15f);
		if (this.timeSinceLastFlamethrowerFire > 0.1f)
		{
			this.gc.audioHandler.Fade(this, "FireSpewerFire");
		}
		yield break;
	}

	public bool MustStop(Agent myAgent)
	{
		if (myAgent.isPlayer != 0 && !myAgent.outOfControl)
		{
			return false;
		}
		if (myAgent.dontStopForDanger || myAgent.ghost)
		{
			return false;
		}
		base.SetMustStopAgentHelperPos(myAgent, base.direction);
		Vector3 position = myAgent.agentHelperTr.position;
		Vector3 position2 = myAgent.tr.position;
		if (base.direction == "N" || base.direction == "S")
		{
			if (position.x > this.curPosition.x && position2.x < this.curPosition.x && this.curPosition.x - position2.x > 0.96f)
			{
				return true;
			}
			if (position.x < this.curPosition.x && position2.x > this.curPosition.x && position2.x - this.curPosition.x > 0.96f)
			{
				return true;
			}
		}
		else
		{
			if (position.y > this.curPosition.y && position2.y < this.curPosition.y && this.curPosition.y - position2.y > 0.96f)
			{
				return true;
			}
			if (position.y < this.curPosition.y && position2.y > this.curPosition.y && position2.y - this.curPosition.y > 0.96f)
			{
				return true;
			}
		}
		return false;
	}

	public void StartSpewing()
	{
		this.timeToNextstate = this.state1Time;
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastPathChange = 0f;
		if (this.gc.serverPlayer)
		{
			this.state = 1;
		}
	}

	public void ToggleFunctional()
	{
		if (base.functional)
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
		if (!base.functional)
		{
			base.functional = true;
			this.SwitchOn();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (base.functional)
		{
			base.functional = false;
			this.SwitchOff();
		}
	}

	public void SwitchOff()
	{
		this.gc.audioHandler.Fade(this, "FireSpewerFire");
		if (this.gc.serverPlayer && this.dangerHelper.danger != null)
		{
			List<Collider2D> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				Collider2D collider2D = colliderList[i];
				if (collider2D != null && collider2D.CompareTag("AgentSprite"))
				{
					Agent agent = collider2D.GetComponent<ObjectSprite>().agent;
					agent.SetTempDontMove(false);
					agent.SetTempRun(false, 0f);
				}
			}
			this.dangerHelper.danger.DestroyMe(false);
		}
	}

	public void SwitchOn()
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

	public override void SimulateRb(bool isSimulated, bool changeStatus)
	{
		if (changeStatus)
		{
			this.simulatedRb = isSimulated;
		}
		if (this.activeObject && !this.destroying && !base.destroyed)
		{
			this.rb.simulated = true;
			this.objectSprite.rb.simulated = true;
		}
		else
		{
			this.rb.simulated = false;
			this.objectSprite.rb.simulated = false;
			this.rb.Sleep();
			this.objectSprite.rb.Sleep();
		}
	}

	public override void ObjectUpdate()
	{
		if (!this.gc.serverPlayer && !this.clientCanStartMoving)
		{
			return;
		}
		if (!base.destroyed && !this.destroying && base.functional)
		{
			if (this.state == 0)
			{
				if (this.activeObject)
				{
					this.timeToNextstate -= Time.deltaTime;
				}
				if (this.gc.serverPlayer && this.timeToNextstate <= this.state0Time - 0.2f && !this.agentsCanMove && !this.movingObject)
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
						}
					}
					this.agentsCanMove = true;
				}
				if (this.timeToNextstate < 0.5f && this.gc.serverPlayer && !this.movingObject)
				{
					List<Collider2D> colliderList2 = this.dangerHelper.danger.colliderList;
					for (int j = 0; j < colliderList2.Count; j++)
					{
						Collider2D collider2D2 = colliderList2[j];
						if (collider2D2 != null && collider2D2.CompareTag("AgentSprite"))
						{
							Agent agent2 = collider2D2.GetComponent<ObjectSprite>().agent;
							agent2.pathfindingAI.rePath = true;
							if (this.MustStop(agent2))
							{
								agent2.SetTempDontMove(true);
							}
						}
					}
				}
				if (this.timeToNextstate <= 0f)
				{
					this.StartSpewing();
				}
			}
			else if (this.state == 1)
			{
				this.timeToNextstate -= Time.deltaTime;
				this.timeSinceLastBullet -= Time.deltaTime;
				this.timeSinceLastPathChange -= Time.deltaTime;
				if (this.timeSinceLastBullet <= 0f)
				{
					this.timeSinceLastBullet = 0.05f;
					Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletStatus.Fire, this);
					float num = 0f;
					string direction = base.direction;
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
										num = 90f;
									}
								}
								else
								{
									num = 270f;
								}
							}
							else
							{
								num = 180f;
							}
						}
						else
						{
							num = 0f;
						}
					}
					bullet.tr.rotation = Quaternion.Euler(0f, 0f, num);
					this.gc.audioHandler.Play(this, "FireSpewerFire");
					base.StartCoroutine(this.StartedFire(bullet));
				}
				if (this.gc.serverPlayer)
				{
					if (this.timeSinceLastPathChange <= 0f)
					{
						this.timeSinceLastPathChange = 0.2f;
						if (this.dangerHelper != null)
						{
							List<Collider2D> colliderList3 = this.dangerHelper.danger.colliderList;
							for (int k = 0; k < colliderList3.Count; k++)
							{
								Collider2D collider2D3 = colliderList3[k];
								if (collider2D3 != null && collider2D3.CompareTag("AgentSprite"))
								{
									Agent agent3 = collider2D3.GetComponent<ObjectSprite>().agent;
									if (this.MustStop(agent3))
									{
										agent3.SetTempDontMove(true);
									}
								}
							}
						}
						this.agentsCanMove = false;
					}
					if (this.timeToNextstate <= 0f)
					{
						this.timeToNextstate = this.state0Time;
						if (this.gc.serverPlayer)
						{
							this.state = 0;
						}
					}
				}
			}
			if (this.timeSinceLastFlamethrowerFire < 5f)
			{
				this.timeSinceLastFlamethrowerFire += Time.deltaTime;
			}
			if (this.movingObject && this.gc.loadComplete)
			{
				if (!this.simulatedRb)
				{
					this.SimulateRb(true, true);
				}
				Vector2 vector = new Vector2(0f, 0f);
				string text = this.movementDirection;
				if (text != null)
				{
					if (!(text == "N"))
					{
						if (!(text == "S"))
						{
							if (!(text == "E"))
							{
								if (text == "W")
								{
									if (base.direction == "N")
									{
										vector -= Vector2.right;
										if (this.tr.position.x < this.westLimit)
										{
											this.MyCollision(null);
										}
									}
									else
									{
										vector += Vector2.right;
										if (this.tr.position.x < this.westLimit)
										{
											this.MyCollision(null);
										}
									}
								}
							}
							else if (base.direction == "N")
							{
								vector += Vector2.right;
								if (this.tr.position.x > this.eastLimit)
								{
									this.MyCollision(null);
								}
							}
							else
							{
								vector -= Vector2.right;
								if (this.tr.position.x > this.eastLimit)
								{
									this.MyCollision(null);
								}
							}
						}
						else if (base.direction == "W")
						{
							vector -= Vector2.right;
							if (this.tr.position.y < this.southLimit)
							{
								this.MyCollision(null);
							}
						}
						else
						{
							vector += Vector2.right;
							if (this.tr.position.y < this.southLimit)
							{
								this.MyCollision(null);
							}
						}
					}
					else if (base.direction == "W")
					{
						vector += Vector2.right;
						if (this.tr.position.y > this.northLimit)
						{
							this.MyCollision(null);
						}
					}
					else
					{
						vector -= Vector2.right;
						if (this.tr.position.y > this.northLimit)
						{
							this.MyCollision(null);
						}
					}
				}
				this.tr.Translate(vector * Time.deltaTime * 3f, Space.World);
				this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
				if (this.movingDanger != null)
				{
					this.movingDanger.tr.position = this.movingDangerPos;
					this.movingDanger.curPosition = this.movingDanger.tr.position;
					this.pathingHelper.tr.position = this.movingDangerPos;
				}
			}
		}
	}

	private void UNetVersion()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2;
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
