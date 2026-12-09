using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class Pipe : ObjectReal
{
	public float timeSinceLastBullet;

	public float timeSinceLastPipeFire;

	public float timeSinceLastPathChange;

	private string movementDirection;

	public bool agentsCanMove;

	private Vector3 originalPosition;

	private GameObject myBlocker;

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

	public void SetVars()
	{
		base.damageThreshold = 50;
		this.shiftTowardWalls = true;
		this.faceAwayFromWalls = true;
		this.fourDirection = true;
		this.shiftAmountEW = 0.2f;
		this.shiftAmountN = 0.36f;
		base.interactable = false;
		this.hazardType = "NoFlee";
		base.fireProof = true;
		this.noInterest = true;
		this.attachedToWall = true;
		this.agentsCanMove = true;
		this.bulletsCanPass = true;
		this.hasUpdate = true;
	}

	public override void RevertAllVars()
	{
		base.RevertAllVars();
		if (this.state != 0)
		{
			this.state = 0;
		}
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastPipeFire = 0f;
		this.timeSinceLastPathChange = 0f;
		this.movementDirection = "";
		this.originalPosition = Vector3.zero;
		this.myBlocker = null;
		this.foundWall = false;
		this.stepCount = 0;
		base.StopAllCoroutines();
		this.dangerHelper.RevertAllVars();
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
		if (this.gc.levelTheme != 1 && this.gc.levelTheme != 2)
		{
			base.objectName = "Pipe";
			base.RemoveMe();
			return;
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
		while (!this.foundWall && this.stepCount < 100)
		{
			this.stepCount++;
			Vector2 zero = Vector2.zero;
			if (base.direction == "E")
			{
				zero = new Vector2(this.originalPosition.x + (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "W")
			{
				zero = new Vector2(this.originalPosition.x - (float)this.stepCount * 0.64f, this.originalPosition.y);
			}
			else if (base.direction == "N")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)this.stepCount * 0.64f + 0.08f);
			}
			else if (base.direction == "S")
			{
				zero = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)this.stepCount * 0.64f);
			}
			this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
			if (this.myBlocker != null)
			{
				this.foundWall = true;
			}
		}
		if (this.stepCount > 6)
		{
			this.stepCount = 6;
		}
		yield break;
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
		if (this.myBlocker == null)
		{
			if (!this.gc.streamingWorld)
			{
				float num2 = 5f;
				this.pathingHelper.GetComponent<BoxCollider2D>().size = new Vector2(1f, num2);
				if (base.direction == "S")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y - num2 / 2f);
				}
				else if (base.direction == "N")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x, this.tr.position.y + num2 / 2f);
				}
				else if (base.direction == "E")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x + num2 / 2f, this.tr.position.y);
				}
				else if (base.direction == "W")
				{
					this.pathingHelper.GetComponent<BoxCollider2D>().transform.position = new Vector2(this.tr.position.x - num2, this.tr.position.y);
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
			this.objectCollider.offset = new Vector2(0f, -0.06f);
			this.UpdateDanger();
			danger.noFlee = true;
			danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
			danger.GetComponent<GraphUpdateScene>().Apply();
			this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
			danger.GetComponent<GraphUpdateScene>().setTag = 0;
			danger.GetComponent<GraphUpdateScene>().Apply();
			danger.curPosition = danger.tr.position;
			if (!this.gc.streamingWorld)
			{
				this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 7;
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
		this.MyCollision(collidingObject);
	}

	public override void ObjectCollideWall(GameObject collidingObject, bool isTrigger)
	{
		base.ObjectCollideWall(collidingObject, isTrigger);
		this.MyCollision(null);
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
		if (damageAmount >= 5f && this.state == 0)
		{
			this.state = 1;
			base.SetObjectSprite("PipeBroken");
			this.gc.audioHandler.Play(this, "ObjectDestroy");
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
			base.StartCoroutine(this.SetupBrokenPipe());
		}
	}

	private IEnumerator SetupBrokenPipe()
	{
		yield return null;
		base.damageAccumulates = false;
		yield break;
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
			if (this.dangerHelper.danger != null)
			{
				for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
				{
					if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
					{
						Agent agent = this.dangerHelper.danger.colliderList[i].GetComponent<ObjectSprite>().agent;
						agent.SetTempDontMove(false);
						agent.SetTempRun(false, 0f);
					}
				}
			}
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
		this.timeSinceLastPipeFire = 0f;
		yield return new WaitForSeconds(0.15f);
		if (this.timeSinceLastPipeFire > 0.1f)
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
		this.timeSinceLastBullet = 0f;
		this.timeSinceLastPathChange = 0f;
		if (this.gc.serverPlayer)
		{
			this.state = 1;
		}
		if (this.gc.serverPlayer)
		{
			for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
			{
				if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
				{
					Agent agent = this.dangerHelper.danger.colliderList[i].GetComponent<ObjectSprite>().agent;
					agent.pathfindingAI.rePath = true;
					if (this.MustStop(agent))
					{
						agent.SetTempDontMove(true);
					}
				}
			}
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
			for (int i = 0; i < this.dangerHelper.danger.colliderList.Count; i++)
			{
				if (this.dangerHelper.danger.colliderList[i] != null && this.dangerHelper.danger.colliderList[i].CompareTag("AgentSprite"))
				{
					Agent agent = this.dangerHelper.danger.colliderList[i].GetComponent<ObjectSprite>().agent;
					agent.SetTempDontMove(false);
					agent.SetTempRun(false, 0f);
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
		try
		{
			this.SetupDanger();
		}
		catch
		{
			Debug.LogError("Couldn't set up danger: " + ((this != null) ? this.ToString() : null));
		}
	}

	public override void ObjectUpdate()
	{
		if (!base.destroyed && !this.destroying && base.functional && this.state == 1)
		{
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
			if (this.gc.serverPlayer && this.timeSinceLastPathChange <= 0f)
			{
				this.timeSinceLastPathChange = 0.2f;
			}
		}
	}
}
