using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class Tube : ObjectReal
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

	private float northLimit;

	private float southLimit;

	private float eastLimit;

	private float westLimit;

	private float conveyorBeltDist;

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

	public void SetVars()
	{
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.interactable = false;
		this.hazardType = "NoFlee";
		base.fireProof = true;
		base.damageThreshold = 200;
		base.damageAccumulates = false;
		this.noInterest = true;
		this.attachedToWall = true;
		base.cantMakeFollowersAttack = true;
		this.state0Time = global::UnityEngine.Random.Range(1f, 3f);
		this.state1Time = global::UnityEngine.Random.Range(1f, 3f);
		this.timeToNextstate = this.state0Time;
		this.agentsCanMove = true;
		this.eastLimit = 99999f;
		this.northLimit = 99999f;
		this.westLimit = 0f;
		this.southLimit = 0f;
		this.objectCollider.enabled = false;
		this.bulletsCanPass = true;
		this.hasUpdate = true;
		this.powerBoxShutDown = true;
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
		this.movingDangerPos = Vector3.zero;
		this.originalPosition = Vector3.zero;
		this.myBlocker = null;
		this.myBlockerMoving1 = null;
		this.myBlockerMoving2 = null;
		this.conveyorBeltDist = 0f;
		base.StopAllCoroutines();
		base.CancelInvoke();
		if (!this.gc.streamingWorld)
		{
			this.pathingHelper.RevertAllVars();
		}
	}

	public override void CheckSaveWorldData()
	{
		if (this.streamingModified || this.state != 0)
		{
			this.gc.saveLoadStreaming.UpdateTileObject(this);
			return;
		}
		base.CheckSaveWorldData();
	}

	public override void SaveWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.SaveWorldData(worldData, elementPosition);
		worldData.intList[elementPosition] = this.state;
	}

	public override void LoadWorldData(WorldDataObject worldData, int elementPosition)
	{
		base.LoadWorldData(worldData, elementPosition);
		this.state = worldData.intList[elementPosition];
	}

	protected override void Awake()
	{
		base.Awake();
		this.SetVars();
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
		if (!this.gc.streamingWorld)
		{
			this.pathingHelper.RecycleAwake();
		}
	}

	protected override void Start()
	{
		base.Start();
		if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2)
		{
			base.objectName = "Tube";
			base.RemoveMe();
			return;
		}
		this.originalPosition = this.tr.position;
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
		this.conveyorBeltDist = 4f;
		if (base.direction == "N")
		{
			if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).conveyorBelt)
			{
				this.conveyorBeltDist = 1f;
				return;
			}
			if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 1.28f)).conveyorBelt)
			{
				this.conveyorBeltDist = 2f;
				return;
			}
			if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 1.92f)).conveyorBelt)
			{
				this.conveyorBeltDist = 3f;
				return;
			}
		}
		else if (base.direction == "S")
		{
			if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).conveyorBelt)
			{
				this.conveyorBeltDist = 1f;
				return;
			}
			if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 1.28f)).conveyorBelt)
			{
				this.conveyorBeltDist = 2f;
				return;
			}
			if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 1.92f)).conveyorBelt)
			{
				this.conveyorBeltDist = 3f;
				return;
			}
		}
		else
		{
			if (base.direction == "E")
			{
				if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 0.64f)).conveyorBelt)
				{
					this.conveyorBeltDist = 1f;
				}
				else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 1.28f)).conveyorBelt)
				{
					this.conveyorBeltDist = 2f;
				}
				else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y + 1.92f)).conveyorBelt)
				{
					this.conveyorBeltDist = 3f;
				}
				this.conveyorBeltDist += 0.5f;
				return;
			}
			if (base.direction == "W")
			{
				if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 0.64f)).conveyorBelt)
				{
					this.conveyorBeltDist = 1f;
				}
				else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 1.28f)).conveyorBelt)
				{
					this.conveyorBeltDist = 2f;
				}
				else if (this.gc.tileInfo.GetTileData(new Vector2(this.tr.position.x, this.tr.position.y - 1.92f)).conveyorBelt)
				{
					this.conveyorBeltDist = 3f;
				}
				this.conveyorBeltDist += 0.5f;
			}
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
			if (base.direction == "E")
			{
				zero = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "W")
			{
				zero = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "N")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)num * 0.64f + 0.08f);
			}
			else if (base.direction == "S")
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
			if (!(base.direction == "N"))
			{
				if (!(base.direction == "S"))
				{
					while (!flag && num < 100)
					{
						num++;
						Vector2 zero2 = Vector2.zero;
						zero2 = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)num * 0.64f);
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
						if (this.myBlockerMoving1 == null)
						{
							this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "ObjectRealSprite");
						}
						float num2 = -0.64f;
						if (this.myBlockerMoving1 == null)
						{
							if (base.direction == "E")
							{
								zero2 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)num * 0.64f);
							}
							else if (base.direction == "W")
							{
								zero2 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)num * 0.64f);
							}
							if (!this.gc.tileInfo.IsOverlapping(zero2, "Wall"))
							{
								if (base.direction == "E")
								{
									zero2 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y + (float)(num - 1) * 0.64f);
								}
								else if (base.direction == "W")
								{
									zero2 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y + (float)(num - 1) * 0.64f);
								}
								this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero2, "Wall");
								num2 = 0f;
							}
						}
						if (this.myBlockerMoving1 != null)
						{
							flag = true;
							this.northLimit = this.myBlockerMoving1.transform.position.y + num2;
						}
					}
					flag = false;
					num = 0;
					while (!flag && num < 100)
					{
						num++;
						Vector2 zero3 = Vector2.zero;
						zero3 = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)num * 0.64f);
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
						if (this.myBlockerMoving2 == null)
						{
							this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "ObjectRealSprite");
						}
						float num3 = 0.64f;
						if (this.myBlockerMoving2 == null)
						{
							if (base.direction == "E")
							{
								zero3 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)num * 0.64f);
							}
							else if (base.direction == "W")
							{
								zero3 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)num * 0.64f);
							}
							if (!this.gc.tileInfo.IsOverlapping(zero3, "Wall"))
							{
								if (base.direction == "E")
								{
									zero3 = new Vector2(this.originalPosition.x - 0.64f, this.originalPosition.y - (float)(num - 1) * 0.64f);
								}
								else if (base.direction == "W")
								{
									zero3 = new Vector2(this.originalPosition.x + 0.64f, this.originalPosition.y - (float)(num - 1) * 0.64f);
								}
								this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero3, "Wall");
								num3 = 0f;
							}
						}
						if (this.myBlockerMoving2 != null)
						{
							flag = true;
							this.southLimit = this.myBlockerMoving2.transform.position.y + num3;
						}
					}
					goto IL_09C9;
				}
			}
			while (!flag && num < 100)
			{
				num++;
				Vector2 zero4 = Vector2.zero;
				zero4 = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y);
				this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
				if (this.myBlockerMoving1 == null)
				{
					this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "ObjectRealSprite");
				}
				float num4 = -0.64f;
				if (this.myBlockerMoving1 == null)
				{
					if (base.direction == "N")
					{
						zero4 = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y - 0.64f);
					}
					else if (base.direction == "S")
					{
						zero4 = new Vector2(this.originalPosition.x + (float)num * 0.64f, this.originalPosition.y + 0.64f);
					}
					if (!this.gc.tileInfo.IsOverlapping(zero4, "Wall"))
					{
						if (base.direction == "N")
						{
							zero4 = new Vector2(this.originalPosition.x + (float)(num - 1) * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (base.direction == "S")
						{
							zero4 = new Vector2(this.originalPosition.x + (float)(num - 1) * 0.64f, this.originalPosition.y + 0.64f);
						}
						this.myBlockerMoving1 = this.gc.tileInfo.IsOverlapping(zero4, "Wall");
						num4 = 0f;
					}
				}
				if (this.myBlockerMoving1 != null)
				{
					flag = true;
					this.eastLimit = this.myBlockerMoving1.transform.position.x + num4;
				}
			}
			flag = false;
			num = 0;
			while (!flag)
			{
				if (num >= 100)
				{
					break;
				}
				num++;
				Vector2 zero5 = Vector2.zero;
				zero5 = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y);
				this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
				if (this.myBlockerMoving2 == null)
				{
					this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "ObjectRealSprite");
				}
				float num5 = 0.64f;
				if (this.myBlockerMoving2 == null)
				{
					if (base.direction == "N")
					{
						zero5 = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y - 0.64f);
					}
					else if (base.direction == "S")
					{
						zero5 = new Vector2(this.originalPosition.x - (float)num * 0.64f, this.originalPosition.y + 0.64f);
					}
					if (!this.gc.tileInfo.IsOverlapping(zero5, "Wall"))
					{
						if (base.direction == "N")
						{
							zero5 = new Vector2(this.originalPosition.x - (float)(num - 1) * 0.64f, this.originalPosition.y - 0.64f);
						}
						else if (base.direction == "S")
						{
							zero5 = new Vector2(this.originalPosition.x - (float)(num - 1) * 0.64f, this.originalPosition.y + 0.64f);
						}
						this.myBlockerMoving2 = this.gc.tileInfo.IsOverlapping(zero5, "Wall");
						num5 = 0f;
					}
				}
				if (this.myBlockerMoving2 != null)
				{
					flag = true;
					this.westLimit = this.myBlockerMoving2.transform.position.x + num5;
				}
			}
		}
		IL_09C9:
		if (this.myBlocker == null)
		{
			if (!this.gc.streamingWorld)
			{
				float num6 = 5f;
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num6);
				if (base.direction == "S")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num6 / 2f);
				}
				else if (base.direction == "N")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num6 / 2f);
				}
				else if (base.direction == "E")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num6 / 2f, this.tr.position.y);
				}
				else if (base.direction == "W")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num6, this.tr.position.y);
				}
				this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 3;
				this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
				return;
			}
		}
		else
		{
			Danger danger = this.gc.spawnerMain.SpawnDanger(this.dangerHelper, "FireSpewer", "Varied");
			if (!this.gc.streamingWorld)
			{
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, Vector2.Distance(this.tr.position, this.myBlocker.transform.position));
				this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2((this.tr.position.x + this.myBlocker.transform.position.x) / 2f, (this.tr.position.y + this.myBlocker.transform.position.y) / 2f);
			}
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
				if (!this.gc.streamingWorld)
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().size = this.movingDanger.GetComponent<BoxCollider2D>().size;
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = this.movingDanger.GetComponent<BoxCollider2D>().transform.position;
				}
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
				danger.curPosition = danger.tr.position;
			}
			if (!this.gc.streamingWorld)
			{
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
			if (!this.gc.streamingWorld)
			{
				this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
				this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
			}
			base.CancelInvoke();
			base.DestroyMe(damagerObject);
		}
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
		if (myAgent.dontStopForDanger || myAgent.ghost)
		{
			return false;
		}
		base.SetMustStopAgentHelperPos(myAgent, base.direction);
		if (base.direction == "N" || base.direction == "S")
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

	public void SpitItem()
	{
		if (!base.functional || !this.gc.loadComplete || !this.activeObject)
		{
			return;
		}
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
		this.gc.audioHandler.Play(this, "SpitMeat");
	}

	public override void ObjectUpdate()
	{
		if (!base.destroyed && !this.destroying && base.functional)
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
				this.tr.Translate(vector * Time.deltaTime * 3f);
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
