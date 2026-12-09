using System;
using System.Collections;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class FireSpewer : ObjectReal
{
	[SyncVar]
	public int state;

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

	[SyncVar]
	private Vector3 firstTrackPosition;

	private Vector3 movingDangerPos;

	private GameObject myBlocker;

	private GameObject myBlockerMoving1;

	private GameObject myBlockerMoving2;

	[SyncVar]
	private float northLimit;

	[SyncVar]
	private float southLimit;

	[SyncVar]
	private float eastLimit;

	[SyncVar]
	private float westLimit;

	public bool clientCanStartMoving;

	protected override void Awake()
	{
		base.Awake();
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.Networkinteractable = false;
		this.hazardType = "NoFlee";
		base.NetworkfireProof = true;
		this.noInterest = true;
		this.attachedToWall = true;
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.state0Time = global::UnityEngine.Random.Range(1f, 3f);
		this.state1Time = global::UnityEngine.Random.Range(1f, 3f);
		this.timeToNextstate = this.state0Time;
		this.agentsCanMove = true;
		this.originalPosition = this.tr.position;
		if (this.gc.levelType == "Tutorial")
		{
			this.spawnChanceSpecial = false;
		}
		else
		{
			this.spawnChanceSpecial = true;
		}
		if (this.gc.serverPlayer)
		{
			this.NetworkeastLimit = 99999f;
			this.NetworknorthLimit = 99999f;
		}
		this.hasUpdate = true;
	}

	protected override void Start()
	{
		base.Start();
		if (this.extraVar == 1)
		{
			this.BecomeMovingObject();
		}
		else
		{
			this.clientCanStartMoving = true;
		}
		float num = 0f;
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
		bool flag = false;
		int num2 = 0;
		while (!flag && num2 < 100)
		{
			num2++;
			Vector2 zero = Vector2.zero;
			if (this.direction == "E")
			{
				zero = new Vector2(this.originalPosition.x + (float)num2 * 0.64f, this.originalPosition.y);
			}
			else if (this.direction == "W")
			{
				zero = new Vector2(this.originalPosition.x - (float)num2 * 0.64f, this.originalPosition.y);
			}
			else if (this.direction == "N")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)num2 * 0.64f + 0.08f);
			}
			else if (this.direction == "S")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)num2 * 0.64f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			this.gc.tileInfo.GetTileData(zero).dangerousToWalk = true;
			if (this.direction == "E" || this.direction == "W")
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
				flag = true;
			}
		}
		if (num2 > 6)
		{
		}
		if (this.movingObject && this.gc.serverPlayer)
		{
			flag = false;
			num2 = 0;
			if (this.direction == "N" || this.direction == "S")
			{
				while (!flag && num2 < 100)
				{
					num2++;
					Vector2 zero2 = Vector2.zero;
					zero2 = new Vector2(this.originalPosition.x + (float)num2 * 0.64f, this.originalPosition.y);
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
					if (this.myBlockerMoving1 == null)
					{
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite");
					}
					float num3 = -0.64f;
					if (this.myBlockerMoving1 == null)
					{
						if (this.direction == "N")
						{
							zero2 = new Vector2(this.originalPosition.x + (float)num2 * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (this.direction == "S")
						{
							zero2 = new Vector2(this.originalPosition.x + (float)num2 * 0.64f, this.originalPosition.y + 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero2, "Wall"))
						{
							if (this.direction == "N")
							{
								zero2 = new Vector2(this.originalPosition.x + (float)(num2 - 1) * 0.64f, this.originalPosition.y - 0.64f);
							}
							else if (this.direction == "S")
							{
								zero2 = new Vector2(this.originalPosition.x + (float)(num2 - 1) * 0.64f, this.originalPosition.y + 0.64f);
							}
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
							num3 = 0f;
						}
					}
					if (this.myBlockerMoving1 != null)
					{
						flag = true;
						this.NetworkeastLimit = this.myBlockerMoving1.transform.position.x + num3;
					}
				}
				flag = false;
				num2 = 0;
				while (!flag && num2 < 100)
				{
					num2++;
					Vector2 zero3 = Vector2.zero;
					zero3 = new Vector2(this.originalPosition.x - (float)num2 * 0.64f, this.originalPosition.y);
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
					if (this.myBlockerMoving2 == null)
					{
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite");
					}
					float num4 = 0.64f;
					if (this.myBlockerMoving2 == null)
					{
						if (this.direction == "N")
						{
							zero3 = new Vector2(this.originalPosition.x - (float)num2 * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (this.direction == "S")
						{
							zero3 = new Vector2(this.originalPosition.x - (float)num2 * 0.64f, this.originalPosition.y + 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero3, "Wall"))
						{
							if (this.direction == "N")
							{
								zero3 = new Vector2(this.originalPosition.x - (float)(num2 - 1) * 0.64f, this.originalPosition.y - 0.64f);
							}
							else if (this.direction == "S")
							{
								zero3 = new Vector2(this.originalPosition.x - (float)(num2 - 1) * 0.64f, this.originalPosition.y + 0.64f);
							}
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
							num4 = 0f;
						}
					}
					if (this.myBlockerMoving2 != null)
					{
						flag = true;
						this.NetworkwestLimit = this.myBlockerMoving2.transform.position.x + num4;
					}
				}
			}
			else
			{
				while (!flag && num2 < 100)
				{
					num2++;
					Vector2 zero4 = Vector2.zero;
					zero4 = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)num2 * 0.64f);
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
					if (this.myBlockerMoving1 == null)
					{
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "ObjectRealSprite");
					}
					float num5 = -0.64f;
					if (this.myBlockerMoving1 == null)
					{
						if (this.direction == "E")
						{
							zero4 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)num2 * 0.64f);
						}
						else if (this.direction == "W")
						{
							zero4 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)num2 * 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero4, "Wall"))
						{
							if (this.direction == "E")
							{
								zero4 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)(num2 - 1) * 0.64f);
							}
							else if (this.direction == "W")
							{
								zero4 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)(num2 - 1) * 0.64f);
							}
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
							num5 = 0f;
						}
					}
					if (this.myBlockerMoving1 != null)
					{
						flag = true;
						this.NetworknorthLimit = this.myBlockerMoving1.transform.position.y + num5;
					}
				}
				flag = false;
				num2 = 0;
				while (!flag && num2 < 100)
				{
					num2++;
					Vector2 zero5 = Vector2.zero;
					zero5 = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)num2 * 0.64f);
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
					if (this.myBlockerMoving2 == null)
					{
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "ObjectRealSprite");
					}
					float num6 = 0.64f;
					if (this.myBlockerMoving2 == null)
					{
						if (this.direction == "E")
						{
							zero5 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)num2 * 0.64f);
						}
						else if (this.direction == "W")
						{
							zero5 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)num2 * 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero5, "Wall"))
						{
							if (this.direction == "E")
							{
								zero5 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)(num2 - 1) * 0.64f);
							}
							else if (this.direction == "W")
							{
								zero5 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)(num2 - 1) * 0.64f);
							}
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
							num6 = 0f;
						}
					}
					if (this.myBlockerMoving2 != null)
					{
						flag = true;
						this.NetworksouthLimit = this.myBlockerMoving2.transform.position.y + num6;
					}
				}
			}
		}
		if (this.gc.serverPlayer)
		{
			this.SetupDanger();
		}
	}

	public void SetupDanger()
	{
		if (this.myBlocker == null)
		{
			float num = 5f;
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num);
			if (this.direction == "S")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num / 2f);
			}
			else if (this.direction == "N")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num / 2f);
			}
			else if (this.direction == "E")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num / 2f, this.tr.position.y);
			}
			else if (this.direction == "W")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num, this.tr.position.y);
			}
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 3;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		}
		else
		{
			Danger danger = this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "FireSpewer", "Varied");
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position));
			this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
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
			if (this.movingObject)
			{
				if (this.direction == "N" || this.direction == "S")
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
			if (!this.movingObject)
			{
				this.UpdateDanger();
				danger.noFlee = true;
				danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
				danger.GetComponent<GraphUpdateScene>().Apply();
				this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
				danger.GetComponent<GraphUpdateScene>().setTag = 0;
				danger.GetComponent<GraphUpdateScene>().Apply();
			}
			if (this.movingObject)
			{
				this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 3;
			}
			else
			{
				this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 7;
			}
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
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
		base.Networkinteractable = false;
		this.go.isStatic = false;
		this.objectCollider.isTrigger = true;
		this.go.layer = 23;
		this.noBrokenSprite = true;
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
				this.NetworkfirstTrackPosition = this.tr.position;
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
		if (damageAmount >= (float)this.damageThreshold)
		{
			this.DestroyMe(damagerObject);
		}
	}

	public override void DestroyMe(PlayfieldObject damagerObject)
	{
		this.gc.audioHandler.Fade(this, "FireSpewerFire");
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
		if (this.dangerHelper.danger != null)
		{
			for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
			{
				if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
				{
					Agent component = this.dangerHelper.danger.colliderList[i].transform.parent.transform.parent.GetComponent<Agent>();
					component.SetTempDontMove(false);
					component.tempRun = false;
				}
			}
		}
		base.DestroyMe(damagerObject);
	}

	private void UpdateDanger()
	{
		this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 100000;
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
		if (myAgent.dontStopForDanger)
		{
			return false;
		}
		base.SetMustStopAgentHelperPos(myAgent, this.direction);
		if (this.direction == "N" || this.direction == "S")
		{
			if (myAgent.agentHelperTr.position.x > this.tr.position.x && myAgent.tr.position.x < this.tr.position.x && this.tr.position.x - myAgent.tr.position.x > 0.96f)
			{
				return true;
			}
			if (myAgent.agentHelperTr.position.x < this.tr.position.x && myAgent.tr.position.x > this.tr.position.x && myAgent.tr.position.x - this.tr.position.x > 0.96f)
			{
				return true;
			}
		}
		else
		{
			if (myAgent.agentHelperTr.position.y > this.tr.position.y && myAgent.tr.position.y < this.tr.position.y && this.tr.position.y - myAgent.tr.position.y > 0.96f)
			{
				return true;
			}
			if (myAgent.agentHelperTr.position.y < this.tr.position.y && myAgent.tr.position.y > this.tr.position.y && myAgent.tr.position.y - this.tr.position.y > 0.96f)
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
			this.Networkstate = 1;
		}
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
			this.SwitchOn();
		}
	}

	public override void MakeNonFunctional(PlayfieldObject damagerObject)
	{
		base.MakeNonFunctional(damagerObject);
		if (this.functional)
		{
			base.Networkfunctional = false;
			this.SwitchOff();
		}
	}

	public void SwitchOff()
	{
		this.gc.audioHandler.Fade(this, "FireSpewerFire");
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
			{
				if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
				{
					Agent component = this.dangerHelper.danger.colliderList[i].transform.parent.transform.parent.GetComponent<Agent>();
					component.SetTempDontMove(false);
					component.tempRun = false;
				}
			}
			this.dangerHelper.danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
			this.dangerHelper.danger.GetComponent<GraphUpdateScene>().Apply();
			this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
			this.dangerHelper.danger.DestroyMe(false);
		}
	}

	public void SwitchOn()
	{
		this.SetupDanger();
	}

	public override void ObjectUpdate()
	{
		if (!this.gc.serverPlayer && !this.clientCanStartMoving)
		{
			return;
		}
		if (!this.destroyed && !this.destroying && this.functional)
		{
			if (this.state == 0)
			{
				if (this.activeObject)
				{
					this.timeToNextstate -= Time.deltaTime;
				}
				if (this.gc.serverPlayer && this.timeToNextstate <= this.state0Time - 0.2f && !this.agentsCanMove && !this.movingObject)
				{
					for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
					{
						if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
						{
							Agent component = this.dangerHelper.danger.colliderList[i].transform.parent.transform.parent.GetComponent<Agent>();
							component.SetTempDontMove(false);
							component.tempRun = true;
						}
					}
					this.agentsCanMove = true;
				}
				if (this.timeToNextstate < 0.5f && this.gc.serverPlayer && !this.movingObject)
				{
					for (int j = 0; j < this.dangerHelper.danger.colliderList.Count; j++)
					{
						if (this.dangerHelper.danger.colliderList[j] != null && this.dangerHelper.danger.colliderList[j].CompareTag("AgentSprite"))
						{
							Agent component2 = this.dangerHelper.danger.colliderList[j].transform.parent.transform.parent.GetComponent<Agent>();
							component2.pathfindingAI.rePath = true;
							if (this.MustStop(component2))
							{
								component2.SetTempDontMove(true);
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
					Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, "Fire", this);
					float num = 0f;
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
						for (int k = 0; k < this.dangerHelper.danger.colliderList.Count; k++)
						{
							if (this.dangerHelper != null && this.dangerHelper.danger.colliderList[k] != null && this.dangerHelper.danger.colliderList[k].CompareTag("AgentSprite"))
							{
								Agent component3 = this.dangerHelper.danger.colliderList[k].transform.parent.transform.parent.GetComponent<Agent>();
								if (this.MustStop(component3))
								{
									component3.SetTempDontMove(true);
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
							this.Networkstate = 0;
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
									if (this.direction == "N")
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
							else if (this.direction == "N")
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
						else if (this.direction == "W")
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
					else if (this.direction == "W")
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
					this.pathingHelper.tr.position = this.movingDangerPos;
				}
			}
		}
	}

	private void UNetVersion()
	{
	}

	public int Networkstate
	{
		get
		{
			return this.state;
		}
		[param: In]
		set
		{
			base.SetSyncVar<int>(value, ref this.state, 1048576U);
		}
	}

	public Vector3 NetworkfirstTrackPosition
	{
		get
		{
			return this.firstTrackPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.firstTrackPosition, 2097152U);
		}
	}

	public float NetworknorthLimit
	{
		get
		{
			return this.northLimit;
		}
		[param: In]
		set
		{
			base.SetSyncVar<float>(value, ref this.northLimit, 4194304U);
		}
	}

	public float NetworksouthLimit
	{
		get
		{
			return this.southLimit;
		}
		[param: In]
		set
		{
			base.SetSyncVar<float>(value, ref this.southLimit, 8388608U);
		}
	}

	public float NetworkeastLimit
	{
		get
		{
			return this.eastLimit;
		}
		[param: In]
		set
		{
			base.SetSyncVar<float>(value, ref this.eastLimit, 16777216U);
		}
	}

	public float NetworkwestLimit
	{
		get
		{
			return this.westLimit;
		}
		[param: In]
		set
		{
			base.SetSyncVar<float>(value, ref this.westLimit, 33554432U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.state);
			writer.Write(this.firstTrackPosition);
			writer.Write(this.northLimit);
			writer.Write(this.southLimit);
			writer.Write(this.eastLimit);
			writer.Write(this.westLimit);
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
			writer.WritePackedUInt32((uint)this.state);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.firstTrackPosition);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.northLimit);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.southLimit);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.eastLimit);
		}
		if ((base.syncVarDirtyBits & 33554432U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.westLimit);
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
			this.state = (int)reader.ReadPackedUInt32();
			this.firstTrackPosition = reader.ReadVector3();
			this.northLimit = reader.ReadSingle();
			this.southLimit = reader.ReadSingle();
			this.eastLimit = reader.ReadSingle();
			this.westLimit = reader.ReadSingle();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.state = (int)reader.ReadPackedUInt32();
		}
		if ((num & 2097152) != 0)
		{
			this.firstTrackPosition = reader.ReadVector3();
		}
		if ((num & 4194304) != 0)
		{
			this.northLimit = reader.ReadSingle();
		}
		if ((num & 8388608) != 0)
		{
			this.southLimit = reader.ReadSingle();
		}
		if ((num & 16777216) != 0)
		{
			this.eastLimit = reader.ReadSingle();
		}
		if ((num & 33554432) != 0)
		{
			this.westLimit = reader.ReadSingle();
		}
	}
}
