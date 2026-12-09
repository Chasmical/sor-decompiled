using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class FireballSpitter : ObjectReal
{
	public float timeToNextstate;

	public float timeSinceLastBullet;

	public float timeSinceLastFlamethrowerFire;

	public float timeSinceLastPathChange;

	private string movementDirection;

	public float state0Time;

	public float state1Time;

	public bool agentsCanMove;

	private Vector3 originalPosition;

	private GameObject myBlocker;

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
		this.noInterest = true;
		this.attachedToWall = true;
		base.damageThreshold = 200;
		base.damageAccumulates = false;
		base.cantMakeFollowersAttack = true;
		this.state0Time = 2f;
		this.state1Time = 2f;
		this.timeToNextstate = this.state0Time;
		this.agentsCanMove = true;
		this.objectCollider.enabled = false;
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
		this.timeSinceLastFlamethrowerFire = 0f;
		this.timeSinceLastPathChange = 0f;
		this.movementDirection = "";
		this.originalPosition = Vector3.zero;
		this.myBlocker = null;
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
		if (this.gc.levelTheme != 1 && this.gc.serverPlayer)
		{
			base.objectName = "FireballSpitter";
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
		if (!this.movingObject)
		{
			bool flag = false;
			int num2 = 0;
			while (!flag && num2 < 100)
			{
				num2++;
				Vector2 zero = Vector2.zero;
				if (base.direction == "E")
				{
					zero = new Vector2(this.originalPosition.x + (float)num2 * 0.64f, this.originalPosition.y);
				}
				else if (base.direction == "W")
				{
					zero = new Vector2(this.originalPosition.x - (float)num2 * 0.64f, this.originalPosition.y);
				}
				else if (base.direction == "N")
				{
					zero = new Vector2(this.originalPosition.x, this.originalPosition.y + (float)num2 * 0.64f + 0.08f);
				}
				else if (base.direction == "S")
				{
					zero = new Vector2(this.originalPosition.x, this.originalPosition.y - (float)num2 * 0.64f);
				}
				this.myBlocker = this.gc.tileInfo.IsOverlappingBlocker(zero);
				if (this.myBlocker != null)
				{
					flag = true;
				}
			}
			if (num2 > 6)
			{
			}
			bool serverPlayer = this.gc.serverPlayer;
		}
		base.StartCoroutine(base.SpawnObjectAgentAtStart());
		yield break;
	}

	public void SetupDanger()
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
		this.objectCollider.offset = new Vector2(0f, -0.06f);
		this.UpdateDanger();
		danger.noFlee = true;
		danger.GetComponent<GraphUpdateScene>().penaltyDelta = 0;
		danger.GetComponent<GraphUpdateScene>().Apply();
		this.gc.tileInfo.RefreshPenalties(this.dangerHelper.danger.tr.position);
		danger.GetComponent<GraphUpdateScene>().setTag = 0;
		danger.GetComponent<GraphUpdateScene>().Apply();
		this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 7;
		this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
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
			this.pathingHelper.GetComponent<GraphUpdateScene>().setTag = 0;
			this.pathingHelper.GetComponent<GraphUpdateScene>().Apply();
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
		if (this.gc.serverPlayer && !this.movingObject)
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

	private IEnumerator SpitFireballsContinuous()
	{
		for (;;)
		{
			if (this.gc.loadComplete && !base.destroyed)
			{
				this.SpitFireball(-1);
			}
			yield return new WaitForSeconds(2f);
		}
		yield break;
	}

	public void SpitFireball(int bulletNetID)
	{
		Bullet bullet = this.gc.spawnerMain.SpawnBullet(this.tr.position, bulletStatus.Fireball, this);
		this.gc.audioHandler.Play(this, "SpitFireball");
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
		bullet.movement.MoveForwardTransform(0.48f);
		if (this.gc.multiplayerMode)
		{
			if (this.gc.serverPlayer)
			{
				bullet.bulletNetID = global::UnityEngine.Random.Range(0, 10000);
				return;
			}
			bullet.bulletNetID = bulletNetID;
		}
	}

	public override void ObjectUpdate()
	{
		if (!base.destroyed && !this.destroying && base.functional && this.movingObject)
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
								vector -= Vector2.right;
							}
						}
						else
						{
							vector += Vector2.right;
						}
					}
					else
					{
						vector -= Vector2.up;
					}
				}
				else
				{
					vector += Vector2.up;
				}
			}
			this.tr.Translate(vector * Time.deltaTime * 3f);
			this.tr.position = new Vector3(this.tr.position.x, this.tr.position.y, -2f + this.tr.position.y * 100f / 100000f);
		}
	}
}
