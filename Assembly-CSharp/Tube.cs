using System;
using System.Collections;
using System.Runtime.InteropServices;
using Pathfinding;
using UnityEngine;
using UnityEngine.Networking;

public class Tube : ObjectReal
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

	private Vector3 movingDangerPos;

	private GameObject myBlocker;

	private GameObject myBlockerMoving1;

	private GameObject myBlockerMoving2;

	private float northLimit;

	private float southLimit;

	private float eastLimit;

	private float westLimit;

	private float conveyorBeltDist;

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
		base.NetworkdamageThreshold = 200;
		base.NetworkdamageAccumulates = false;
		this.noInterest = true;
		this.attachedToWall = true;
		base.NetworkcantMakeFollowersAttack = true;
		this.dangerHelper = this.tr.Find("DangerHelper").GetComponent<PlayfieldObject>();
		this.pathingHelper = this.tr.Find("PathingHelper").GetComponent<PlayfieldObject>();
		this.state0Time = global::UnityEngine.Random.Range(1f, 3f);
		this.state1Time = global::UnityEngine.Random.Range(1f, 3f);
		this.timeToNextstate = this.state0Time;
		this.agentsCanMove = true;
		this.originalPosition = this.tr.position;
		this.eastLimit = 99999f;
		this.northLimit = 99999f;
		this.objectCollider.enabled = false;
		this.bulletsCanPass = true;
		if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2)
		{
			base.RemoveMe();
		}
		this.hasUpdate = true;
	}

	protected override void Start()
	{
		base.Start();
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
					this.objectSprite.tr.position = new Vector3(this.objectSprite.tr.position.x, this.objectSprite.tr.position.y - 0.16f, this.objectSprite.tr.position.z);
				}
			}
			else
			{
				num = 0f;
				this.objectSprite.tr.position = new Vector3(this.objectSprite.tr.position.x, this.objectSprite.tr.position.y, this.objectSprite.tr.position.z - 0.16f);
			}
		}
		this.tr.rotation = Quaternion.Euler(0f, 0f, num);
		this.spr.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		this.FindConveyorBelt();
		if (this.gc.serverPlayer)
		{
			base.InvokeRepeating("SpitItem", -0.1f, 3f);
		}
	}

	public void FindConveyorBelt()
	{
		TileData tileData = this.gc.tileInfo.GetTileData(this.tr.position);
		this.conveyorBeltDist = 4f;
		if (this.direction == "N")
		{
			if (this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 1].conveyorBelt)
			{
				this.conveyorBeltDist = 1f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 2].conveyorBelt)
			{
				this.conveyorBeltDist = 2f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX, tileData.posY + 3].conveyorBelt)
			{
				this.conveyorBeltDist = 3f;
			}
		}
		else if (this.direction == "S")
		{
			if (this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 1].conveyorBelt)
			{
				this.conveyorBeltDist = 1f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 2].conveyorBelt)
			{
				this.conveyorBeltDist = 2f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX, tileData.posY - 3].conveyorBelt)
			{
				this.conveyorBeltDist = 3f;
			}
		}
		else if (this.direction == "E")
		{
			if (this.gc.tileInfo.tileArray[tileData.posX + 1, tileData.posY].conveyorBelt)
			{
				this.conveyorBeltDist = 1f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX + 2, tileData.posY].conveyorBelt)
			{
				this.conveyorBeltDist = 2f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX + 3, tileData.posY].conveyorBelt)
			{
				this.conveyorBeltDist = 3f;
			}
			this.conveyorBeltDist += 0.5f;
		}
		else if (this.direction == "W")
		{
			if (this.gc.tileInfo.tileArray[tileData.posX - 1, tileData.posY].conveyorBelt)
			{
				this.conveyorBeltDist = 1f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX - 2, tileData.posY].conveyorBelt)
			{
				this.conveyorBeltDist = 2f;
			}
			else if (this.gc.tileInfo.tileArray[tileData.posX - 3, tileData.posY].conveyorBelt)
			{
				this.conveyorBeltDist = 3f;
			}
			this.conveyorBeltDist += 0.5f;
		}
	}

	public void SetupDanger()
	{
		bool flag = false;
		int num = 0;
		while (!flag && num < 100)
		{
			num++;
			Vector2 zero = Vector2.zero;
			if (this.direction == "E")
			{
				zero = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y);
			}
			else if (this.direction == "W")
			{
				zero = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y);
			}
			else if (this.direction == "N")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)num * 0.64f + 0.08f);
			}
			else if (this.direction == "S")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)num * 0.64f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			if (this.myBlocker != null)
			{
				flag = true;
			}
		}
		if (num > 6)
		{
		}
		if (this.movingObject)
		{
			flag = false;
			num = 0;
			if (this.direction == "N" || this.direction == "S")
			{
				while (!flag && num < 100)
				{
					num++;
					Vector2 zero2 = Vector2.zero;
					zero2 = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y);
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
					if (this.myBlockerMoving1 == null)
					{
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite");
					}
					float num2 = -0.64f;
					if (this.myBlockerMoving1 == null)
					{
						if (this.direction == "N")
						{
							zero2 = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (this.direction == "S")
						{
							zero2 = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y + 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero2, "Wall"))
						{
							if (this.direction == "N")
							{
								zero2 = new Vector2(this.originalPosition.x + (float)(num - 1) * 0.64f, this.originalPosition.y - 0.64f);
							}
							else if (this.direction == "S")
							{
								zero2 = new Vector2(this.originalPosition.x + (float)(num - 1) * 0.64f, this.originalPosition.y + 0.64f);
							}
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
							num2 = 0f;
						}
					}
					if (this.myBlockerMoving1 != null)
					{
						flag = true;
						this.eastLimit = this.myBlockerMoving1.transform.position.x + num2;
					}
				}
				flag = false;
				num = 0;
				while (!flag && num < 100)
				{
					num++;
					Vector2 zero3 = Vector2.zero;
					zero3 = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y);
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
					if (this.myBlockerMoving2 == null)
					{
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite");
					}
					float num3 = 0.64f;
					if (this.myBlockerMoving2 == null)
					{
						if (this.direction == "N")
						{
							zero3 = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (this.direction == "S")
						{
							zero3 = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y + 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero3, "Wall"))
						{
							if (this.direction == "N")
							{
								zero3 = new Vector2(this.originalPosition.x - (float)(num - 1) * 0.64f, this.originalPosition.y - 0.64f);
							}
							else if (this.direction == "S")
							{
								zero3 = new Vector2(this.originalPosition.x - (float)(num - 1) * 0.64f, this.originalPosition.y + 0.64f);
							}
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
							num3 = 0f;
						}
					}
					if (this.myBlockerMoving2 != null)
					{
						flag = true;
						this.westLimit = this.myBlockerMoving2.transform.position.x + num3;
					}
				}
			}
			else
			{
				while (!flag && num < 100)
				{
					num++;
					Vector2 zero4 = Vector2.zero;
					zero4 = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)num * 0.64f);
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
					if (this.myBlockerMoving1 == null)
					{
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "ObjectRealSprite");
					}
					float num4 = -0.64f;
					if (this.myBlockerMoving1 == null)
					{
						if (this.direction == "E")
						{
							zero4 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)num * 0.64f);
						}
						else if (this.direction == "W")
						{
							zero4 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)num * 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero4, "Wall"))
						{
							if (this.direction == "E")
							{
								zero4 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)(num - 1) * 0.64f);
							}
							else if (this.direction == "W")
							{
								zero4 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)(num - 1) * 0.64f);
							}
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
							num4 = 0f;
						}
					}
					if (this.myBlockerMoving1 != null)
					{
						flag = true;
						this.northLimit = this.myBlockerMoving1.transform.position.y + num4;
					}
				}
				flag = false;
				num = 0;
				while (!flag && num < 100)
				{
					num++;
					Vector2 zero5 = Vector2.zero;
					zero5 = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)num * 0.64f);
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
					if (this.myBlockerMoving2 == null)
					{
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "ObjectRealSprite");
					}
					float num5 = 0.64f;
					if (this.myBlockerMoving2 == null)
					{
						if (this.direction == "E")
						{
							zero5 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)num * 0.64f);
						}
						else if (this.direction == "W")
						{
							zero5 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)num * 0.64f);
						}
						if (!this.gc.tileInfo.IsOverlapping(zero5, "Wall"))
						{
							if (this.direction == "E")
							{
								zero5 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)(num - 1) * 0.64f);
							}
							else if (this.direction == "W")
							{
								zero5 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)(num - 1) * 0.64f);
							}
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
							num5 = 0f;
						}
					}
					if (this.myBlockerMoving2 != null)
					{
						flag = true;
						this.southLimit = this.myBlockerMoving2.transform.position.y + num5;
					}
				}
			}
		}
		if (this.myBlocker == null)
		{
			float num6 = 5f;
			this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num6);
			if (this.direction == "S")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num6 / 2f);
			}
			else if (this.direction == "N")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num6 / 2f);
			}
			else if (this.direction == "E")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num6 / 2f, this.tr.position.y);
			}
			else if (this.direction == "W")
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num6, this.tr.position.y);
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
		base.CancelInvoke();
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
		if (this.gc.serverPlayer && !this.movingObject)
		{
			for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
			{
				if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
				{
					Agent component = this.dangerHelper.danger.colliderList[i].transform.parent.transform.parent.GetComponent<Agent>();
					component.pathfindingAI.rePath = true;
					if (this.MustStop(component))
					{
						component.SetTempDontMove(true);
					}
				}
			}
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

	public void SpitItem()
	{
		int num = 0;
		for (int i = 0; i < this.gc.itemList.Count; i++)
		{
			if (this.gc.itemList[i].cameFromTube == this)
			{
				num++;
			}
		}
		if (num >= 10)
		{
			return;
		}
		InvItem invItem = new InvItem();
		invItem.invItemName = "FactoryObject";
		invItem.SetupDetails(false);
		Vector3 zero = Vector3.zero;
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
							zero = new Vector3(this.tr.position.x - 0.16f, this.tr.position.y, 0f);
						}
					}
					else
					{
						zero = new Vector3(this.tr.position.x + 0.16f, this.tr.position.y, 0f);
					}
				}
				else
				{
					zero = new Vector3(this.tr.position.x, this.tr.position.y - 0.16f, 0f);
				}
			}
			else
			{
				zero = new Vector3(this.tr.position.x, this.tr.position.y + 0.16f, 0f);
			}
		}
		Item item = this.gc.spawnerMain.SpawnItem(zero, invItem);
		item.movement.KnockBackBullet(this.go, 60f * this.conveyorBeltDist, false, this);
		item.cameFromTube = this;
	}

	public override void ObjectUpdate()
	{
		if (!this.destroyed && !this.destroying && this.functional)
		{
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
				this.tr.Translate(vector * Time.deltaTime * 3f);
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

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.WritePackedUInt32((uint)this.state);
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
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1048576) != 0)
		{
			this.state = (int)reader.ReadPackedUInt32();
		}
	}
}
