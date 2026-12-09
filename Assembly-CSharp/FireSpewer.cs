using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

	private Vector2 myBlockerPos;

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
			return this.ora.objectInt1;
		}
		set
		{
			this.ora.objectInt1 = value;
		}
	}

	public Vector3 particleStoppingPointFireSpewer
	{
		get
		{
			return this.ora.vector2_1;
		}
		set
		{
			this.ora.Networkvector2_1 = value;
		}
	}

	public Vector3 firstTrackPosition
	{
		get
		{
			return this.ora.vector2_2;
		}
		set
		{
			this.ora.Networkvector2_2 = value;
		}
	}

	public float limit1
	{
		get
		{
			return this.ora.objectFloat1;
		}
		set
		{
			this.ora.NetworkobjectFloat1 = value;
		}
	}

	public float limit2
	{
		get
		{
			return this.ora.objectFloat2;
		}
		set
		{
			this.ora.NetworkobjectFloat2 = value;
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
		this.needsParticleStoppingPoint = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.state != 0)
		{
			this.state = 0;
		}
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastFlamethrowerFire = 0f;
		this.timeSinceLastPathChange = 0f;
		this.movementDirection = "";
		this.movingDanger = null;
		if (this.particleStoppingPointFireSpewer != Vector3.zero)
		{
			this.particleStoppingPointFireSpewer = Vector3.zero;
		}
		this.movingDangerPos = Vector3.zero;
		this.myBlockerPos = Vector2.zero;
		this.originalPosition = Vector3.zero;
		if (this.firstTrackPosition != Vector3.zero)
		{
			this.firstTrackPosition = Vector3.zero;
		}
		if (this.limit1 != 99999f)
		{
			this.limit1 = 99999f;
		}
		if (this.limit2 != 0f)
		{
			this.limit2 = 0f;
		}
		this.myBlocker = null;
		this.myBlockerMoving1 = null;
		this.myBlockerMoving2 = null;
		this.clientCanStartMoving = false;
		this.foundWall = false;
		this.stepCount = 0;
		base.StopAllCoroutines();
		this.dangerHelper.RevertAllVars();
		if (!this.gc.streamingWorld)
		{
			this.pathingHelper.RevertAllVars();
		}
		this.objectSprite.rb.simulated = true;
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		if (this.gc.streamingWorld)
		{
			this.pathingHelper.gameObject.SetActive(false);
		}
	}

	public override void RecycleAwake()
	{
		base.RecycleAwake();
		this.SetVars();
		this.dangerHelper.RecycleAwake();
		if (!this.gc.streamingWorld)
		{
			this.pathingHelper.RecycleAwake();
		}
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.serverPlayer)
		{
			this.limit1 = 99999f;
			this.limit2 = 0f;
		}
		base.StartCoroutine(this.StartLate());
	}

	private IEnumerator StartLate()
	{
		if (this.gc.streamingWorld)
		{
			while (!this.gc.streamingWorldController.StreamingLoaded(base.startingChunk, this.startingChunkReal))
			{
				yield return null;
			}
		}
		else
		{
			while (!this.gc.loadLevel.startedSetupMore)
			{
				yield return null;
			}
		}
		this.originalPosition = this.tr.position;
		this.clientCanStartMoving = true;
		if (this.gc.streamingWorld)
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.streamingChunkObjectID);
		}
		else
		{
			global::UnityEngine.Random.InitState(this.gc.loadLevel.randomSeedNum + this.gc.sessionDataBig.curLevelEndless + this.objectRealID);
		}
		this.state0Time = global::UnityEngine.Random.Range(1f, 3f);
		this.state1Time = global::UnityEngine.Random.Range(1f, 3f);
		this.timeToNextstate = this.state0Time;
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
							this.dangerHelper.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
						}
					}
					else
					{
						num = 270f;
						this.dangerHelper.tr.rotation = Quaternion.Euler(0f, 0f, 90f);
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
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
		this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		this.StartSetupDanger();
		yield break;
	}

	public void StartSetupDanger()
	{
		Vector2 vector = Vector2.zero;
		this.stepCount = 0;
		this.foundWall = false;
		while (!this.foundWall && this.stepCount < 7)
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
				this.myBlockerPos = this.myBlocker.transform.position;
			}
			vector = zero;
		}
		if (this.stepCount > 6)
		{
			this.stepCount = 6;
			this.myBlockerPos = vector;
		}
		if (this.movingObject && this.gc.serverPlayer)
		{
			this.foundWall = false;
			this.stepCount = 0;
			if (!(base.direction == "N"))
			{
				if (!(base.direction == "S"))
				{
					while (!this.foundWall && this.stepCount < 100)
					{
						this.stepCount++;
						Vector2 zero2 = Vector2.zero;
						zero2 = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)this.stepCount * 0.64f);
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
						if (this.myBlockerMoving1 == null)
						{
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite");
						}
						float num = -0.64f;
						if (this.myBlockerMoving1 == null)
						{
							if (base.direction == "E")
							{
								zero2 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)this.stepCount * 0.64f);
							}
							else if (base.direction == "W")
							{
								zero2 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)this.stepCount * 0.64f);
							}
							if (!this.gc.tileInfo.IsOverlapping(zero2, "Wall"))
							{
								if (base.direction == "E")
								{
									zero2 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)(this.stepCount - 1) * 0.64f);
								}
								else if (base.direction == "W")
								{
									zero2 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)(this.stepCount - 1) * 0.64f);
								}
								this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
								num = 0f;
							}
						}
						if (this.myBlockerMoving1 != null)
						{
							this.foundWall = true;
							this.limit1 = this.myBlockerMoving1.transform.position.y + num;
						}
					}
					this.foundWall = false;
					this.stepCount = 0;
					while (!this.foundWall && this.stepCount < 100)
					{
						this.stepCount++;
						Vector2 zero3 = Vector2.zero;
						zero3 = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)this.stepCount * 0.64f);
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
						if (this.myBlockerMoving2 == null)
						{
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite");
						}
						float num2 = 0.64f;
						if (this.myBlockerMoving2 == null)
						{
							if (base.direction == "E")
							{
								zero3 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)this.stepCount * 0.64f);
							}
							else if (base.direction == "W")
							{
								zero3 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)this.stepCount * 0.64f);
							}
							if (!this.gc.tileInfo.IsOverlapping(zero3, "Wall"))
							{
								if (base.direction == "E")
								{
									zero3 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)(this.stepCount - 1) * 0.64f);
								}
								else if (base.direction == "W")
								{
									zero3 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)(this.stepCount - 1) * 0.64f);
								}
								this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
								num2 = 0f;
							}
						}
						if (this.myBlockerMoving2 != null)
						{
							this.foundWall = true;
							this.limit2 = this.myBlockerMoving2.transform.position.y + num2;
						}
					}
					goto IL_0C45;
				}
			}
			while (!this.foundWall && this.stepCount < 100)
			{
				this.stepCount++;
				Vector2 zero4 = Vector2.zero;
				zero4 = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y);
				this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
				if (this.myBlockerMoving1 == null)
				{
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "ObjectRealSprite");
				}
				float num3 = -0.64f;
				if (this.myBlockerMoving1 == null)
				{
					if (base.direction == "N")
					{
						zero4 = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y - 0.64f);
					}
					else if (base.direction == "S")
					{
						zero4 = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y + 0.64f);
					}
					if (!this.gc.tileInfo.IsOverlapping(zero4, "Wall"))
					{
						if (base.direction == "N")
						{
							zero4 = new Vector2(this.originalPosition.x + (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (base.direction == "S")
						{
							zero4 = new Vector2(this.originalPosition.x + (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y + 0.64f);
						}
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
						num3 = 0f;
					}
				}
				if (this.myBlockerMoving1 != null)
				{
					this.foundWall = true;
					this.limit1 = this.myBlockerMoving1.transform.position.x + num3;
				}
			}
			this.foundWall = false;
			this.stepCount = 0;
			while (!this.foundWall)
			{
				if (this.stepCount >= 100)
				{
					break;
				}
				this.stepCount++;
				Vector2 zero5 = Vector2.zero;
				zero5 = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y);
				this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
				if (this.myBlockerMoving2 == null)
				{
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "ObjectRealSprite");
				}
				float num4 = 0.64f;
				if (this.myBlockerMoving2 == null)
				{
					if (base.direction == "N")
					{
						zero5 = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y - 0.64f);
					}
					else if (base.direction == "S")
					{
						zero5 = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y + 0.64f);
					}
					if (!this.gc.tileInfo.IsOverlapping(zero5, "Wall"))
					{
						if (base.direction == "N")
						{
							zero5 = new Vector2(this.originalPosition.x - (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (base.direction == "S")
						{
							zero5 = new Vector2(this.originalPosition.x - (float)(this.stepCount - 1) * 0.64f, this.originalPosition.y + 0.64f);
						}
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
						num4 = 0f;
					}
				}
				if (this.myBlockerMoving2 != null)
				{
					this.foundWall = true;
					this.limit2 = this.myBlockerMoving2.transform.position.x + num4;
				}
			}
		}
		IL_0C45:
		base.StartCoroutine(base.SpawnObjectAgentAtStart());
		if (this.gc.serverPlayer)
		{
			try
			{
				this.SetupDanger();
			}
			catch
			{
				Debug.LogError("Couldn't set up danger: " + ((this != null) ? this.ToString() : null));
			}
		}
	}

	public void SetupDanger()
	{
		if (this.myBlockerPos == Vector2.zero)
		{
			float num = 5f;
			if (!this.gc.streamingWorld)
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num);
				if (base.direction == "S")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num / 2f);
					return;
				}
				if (base.direction == "N")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num / 2f);
					return;
				}
				if (base.direction == "E")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f, this.tr.position.y);
					return;
				}
				if (base.direction == "W")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num, this.tr.position.y);
					return;
				}
			}
		}
		else
		{
			Danger danger;
			if (this.dangerHelper.danger != null)
			{
				danger = this.dangerHelper.danger;
			}
			else
			{
				danger = this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "FireSpewer", "Varied");
			}
			float num2 = Vector2.Distance(this.tr.position, this.myBlockerPos);
			BoxCollider2D component = danger.GetComponent<BoxCollider2D>();
			if (!this.gc.streamingWorld)
			{
				BoxCollider2D component2 = this.pathingHelper.GetComponent<BoxCollider2D>();
				if (component2.size.y != num2)
				{
					component2.size = new Vector2(1f, num2);
					component2.transform.position = new Vector2((this.tr.position.x + this.myBlockerPos.x) / 2f, (this.tr.position.y + this.myBlockerPos.y) / 2f);
				}
			}
			if (base.direction == "N")
			{
				float num3 = num2 - 0.32f;
				if (num3 != component.size.y)
				{
					component.size = new Vector2(3f, num3);
					component.transform.position = new Vector2((this.tr.position.x + this.myBlockerPos.x) / 2f, (this.tr.position.y + this.myBlockerPos.y) / 2f - 0.16f);
				}
			}
			else if (base.direction == "S")
			{
				float num4 = num2 - 0.64f;
				if (num4 != component.size.y)
				{
					component.size = new Vector2(3f, num4);
					component.transform.position = new Vector2((this.tr.position.x + this.myBlockerPos.x) / 2f, (this.tr.position.y + this.myBlockerPos.y) / 2f + 0.32f);
				}
			}
			else if (base.direction == "E")
			{
				float num5 = num2 - 0.32f;
				if (num5 != component.size.x)
				{
					component.size = new Vector2(num5, 3f);
					component.transform.position = new Vector2((this.tr.position.x + this.myBlockerPos.x) / 2f - 0.16f, (this.tr.position.y + this.myBlockerPos.y) / 2f);
				}
			}
			else if (base.direction == "W")
			{
				float num6 = num2 - 0.32f;
				if (num6 != component.size.y)
				{
					component.size = new Vector2(num6, 3f);
					component.transform.position = new Vector2((this.tr.position.x + this.myBlockerPos.x) / 2f + 0.16f, (this.tr.position.y + this.myBlockerPos.y) / 2f);
				}
			}
			if (this.movingObject)
			{
				if (base.direction == "N" || base.direction == "S")
				{
					danger.GetComponent<BoxCollider2D>().size = new Vector2(this.limit1 - this.limit2, danger.GetComponent<BoxCollider2D>().size.y + 0.64f);
					danger.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.limit1 + this.limit2) / 2f, danger.GetComponent<BoxCollider2D>().transform.position.y);
				}
				else
				{
					danger.GetComponent<BoxCollider2D>().size = new Vector2(danger.GetComponent<BoxCollider2D>().size.x, this.limit1 - this.limit2);
					danger.GetComponent<BoxCollider2D>().transform.position = new Vector2(danger.GetComponent<BoxCollider2D>().transform.position.x + 0.64f, (this.limit1 + this.limit2) / 2f);
				}
				this.movingDanger = danger;
				this.movingDangerPos = danger.transform.position;
				if (!this.gc.streamingWorld)
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().size = this.movingDanger.GetComponent<BoxCollider2D>().size;
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = this.movingDanger.GetComponent<BoxCollider2D>().transform.position;
				}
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
		if (!this.noMoreObjectActions && myAction != null && myAction == "StartMoving" && !this.clientCanStartMoving)
		{
			this.clientCanStartMoving = true;
			this.tr.position = this.firstTrackPosition;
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
			bool objectAgent = ((Agent)collidingObject).objectAgent;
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
			return;
		}
		if (this.movementDirection == "S")
		{
			this.objectCollider.size = new Vector2(0.32f, 0.64f);
			this.objectCollider.offset = new Vector2(0f, 0f);
			return;
		}
		this.objectCollider.size = new Vector2(0.64f, 0.24f);
		this.objectCollider.offset = new Vector2(0f, 0f);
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
		if (!this.destroying)
		{
			this.gc.audioHandler.Fade(this, "FireSpewerFire");
			if (this.dangerHelper.danger != null)
			{
				List<GameObject> colliderList = this.dangerHelper.danger.colliderList;
				for (int i = 0; i < colliderList.Count; i++)
				{
					GameObject gameObject = colliderList[i];
					if (gameObject != null && gameObject.CompareTag("AgentSprite"))
					{
						Agent agent = gameObject.GetComponent<ObjectSprite>().agent;
						agent.SetTempDontMove(false);
						agent.SetTempRun(false, 0f);
					}
				}
			}
			base.DestroyMe(damagerObject);
			this.SimulateRb(false, true);
		}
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
			return;
		}
		this.MakeFunctional();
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
			List<GameObject> colliderList = this.dangerHelper.danger.colliderList;
			for (int i = 0; i < colliderList.Count; i++)
			{
				GameObject gameObject = colliderList[i];
				if (gameObject != null && gameObject.CompareTag("AgentSprite"))
				{
					Agent agent = gameObject.GetComponent<ObjectSprite>().agent;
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
			Debug.LogError("Couldn't set up danger: " + ((this != null) ? this.ToString() : null));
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
			return;
		}
		this.rb.simulated = false;
		this.objectSprite.rb.simulated = false;
		this.rb.Sleep();
		this.objectSprite.rb.Sleep();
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
					List<GameObject> colliderList = this.dangerHelper.danger.colliderList;
					for (int i = 0; i < colliderList.Count; i++)
					{
						GameObject gameObject = colliderList[i];
						if (gameObject != null && gameObject.CompareTag("AgentSprite"))
						{
							Agent agent = gameObject.GetComponent<ObjectSprite>().agent;
							agent.SetTempDontMove(false);
							agent.SetTempRun(true, 0f);
						}
					}
					this.agentsCanMove = true;
				}
				if (this.timeToNextstate < 0.5f && this.gc.serverPlayer && !this.movingObject)
				{
					List<GameObject> colliderList2 = this.dangerHelper.danger.colliderList;
					for (int j = 0; j < colliderList2.Count; j++)
					{
						GameObject gameObject2 = colliderList2[j];
						if (gameObject2 != null && gameObject2.CompareTag("AgentSprite"))
						{
							Agent agent2 = gameObject2.GetComponent<ObjectSprite>().agent;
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
							List<GameObject> colliderList3 = this.dangerHelper.danger.colliderList;
							for (int k = 0; k < colliderList3.Count; k++)
							{
								GameObject gameObject3 = colliderList3[k];
								if (gameObject3 != null && gameObject3.CompareTag("AgentSprite"))
								{
									Agent agent3 = gameObject3.GetComponent<ObjectSprite>().agent;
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
				string direction = this.movementDirection;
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
									if (base.direction == "N")
									{
										vector -= Vector2.right;
										if (this.tr.position.x < this.limit2)
										{
											this.MyCollision(null);
										}
									}
									else
									{
										vector += Vector2.right;
										if (this.tr.position.x < this.limit2)
										{
											this.MyCollision(null);
										}
									}
								}
							}
							else if (base.direction == "N")
							{
								vector += Vector2.right;
								if (this.tr.position.x > this.limit1)
								{
									this.MyCollision(null);
								}
							}
							else
							{
								vector -= Vector2.right;
								if (this.tr.position.x > this.limit1)
								{
									this.MyCollision(null);
								}
							}
						}
						else if (base.direction == "W")
						{
							vector -= Vector2.right;
							if (this.tr.position.y < this.limit2)
							{
								this.MyCollision(null);
							}
						}
						else
						{
							vector += Vector2.right;
							if (this.tr.position.y < this.limit2)
							{
								this.MyCollision(null);
							}
						}
					}
					else if (base.direction == "W")
					{
						vector += Vector2.right;
						if (this.tr.position.y > this.limit1)
						{
							this.MyCollision(null);
						}
					}
					else
					{
						vector -= Vector2.right;
						if (this.tr.position.y > this.limit1)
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
}
