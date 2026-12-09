using System;
using System.Collections;
using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

public class PathfindingAI : MonoBehaviour
{
	public Vector3 targetPosition;

	public GameController gc;

	public Agent agent;

	public Rigidbody2D rb;

	public Transform tr;

	public Vector2 myFinalDestPosition;

	public PlayfieldObject myFinalDestObject;

	public bool rePath;

	public Vector3 myPosition;

	private Seeker seeker;

	private CharacterController controller;

	public Path path;

	public bool hasPath;

	public float confusedDirTime;

	public Vector2 confusedDir;

	public float waypointDist;

	public bool pathNull;

	public float previousRot_z;

	public bool previousOnCamera;

	public bool mustChangeDirection;

	public int currentWaypoint;

	private bool hasThisPosition;

	public float pickNextWaypointDist = 0.32f;

	protected Vector2 lastFoundWaypointPosition;

	protected float lastFoundWaypointTime = -9999f;

	public void RevertAllVars()
	{
		this.myFinalDestPosition = Vector2.zero;
		this.myFinalDestObject = null;
		this.rePath = false;
		this.myPosition = Vector3.zero;
		this.path = null;
		this.pathNull = true;
		this.previousRot_z = 0f;
		this.previousOnCamera = false;
		this.mustChangeDirection = false;
		base.StopAllCoroutines();
	}

	public void Awake()
	{
		this.gc = GameController.gameController;
		this.waypointDist = 0.1024f;
		this.path = null;
		this.pathNull = true;
		this.targetPosition = Vector2.zero;
		this.rePath = false;
	}

	public void Start()
	{
		this.seeker = base.GetComponent<Seeker>();
		this.agent = base.GetComponent<Agent>();
		this.rb = base.GetComponent<Rigidbody2D>();
		this.tr = base.transform;
		base.StartCoroutine(this.UpdateTargetPosition());
	}

	public void RecycleStart()
	{
		base.StartCoroutine(this.UpdateTargetPosition());
	}

	public void DoMustChangeDirection()
	{
		base.StartCoroutine(this.DoMustChangeDirection2());
	}

	private IEnumerator DoMustChangeDirection2()
	{
		this.mustChangeDirection = true;
		yield return new WaitForSeconds(0.5f);
		this.mustChangeDirection = false;
		yield break;
	}

	public void Blah()
	{
		if (this.agent.isPlayer > 0)
		{
			this.targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			this.seeker.StartPath(base.transform.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
		}
	}

	public void OnPathComplete(Path p)
	{
		if (!p.error)
		{
			this.path = p;
			this.pathNull = false;
			this.currentWaypoint = 0;
		}
		else
		{
			this.pathNull = true;
			this.agent.pathing = 2;
			this.agent.movement.PathStop();
		}
	}

	public IEnumerator UpdateTargetPosition()
	{
		for (;;)
		{
			if (this.agent.brain.active)
			{
				if (this.agent.hasFinalDestPosition)
				{
					if (this.agent.newTargetPosition || this.rePath)
					{
						this.targetPosition = this.agent.finalDestPosition;
						this.seeker.StartPath(this.tr.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
						if (this.agent.UID == 155)
						{
							Debug.LogError(string.Concat(new object[]
							{
								"U1: ",
								this.agent,
								" - ",
								this.hasPath,
								" - ",
								this.agent.pathing,
								" - ",
								this.pathNull,
								" - ",
								this.agent.newTargetPosition,
								" - ",
								this.rePath
							}));
						}
					}
					this.agent.newTargetPosition = false;
				}
				else if (this.agent.hasFinalDestObject)
				{
					if (this.agent.newTargetPosition || this.rePath)
					{
						this.targetPosition = this.agent.finalDestObject.curPosition;
						this.seeker.StartPath(this.myPosition, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
					}
					this.agent.newTargetPosition = false;
				}
				else
				{
					this.path = null;
					this.pathNull = true;
					this.targetPosition = Vector2.zero;
				}
				this.rePath = false;
			}
			yield return new WaitForSeconds(0.1f);
		}
		yield break;
	}

	public void UpdatePathfindingAI()
	{
		if (!this.gc.serverPlayer && !this.agent.combat.clientBattle && !this.gc.clientControlling)
		{
			return;
		}
		if (this.agent.isBlockedByDoor && this.gc.serverPlayer)
		{
			this.agent.blockedByDoorTime += Time.deltaTime;
			if (this.agent.blockedByDoorTime > 10f)
			{
				this.agent.brain.RemoveAllSubgoals(this.agent.brain.Goals[0]);
				this.agent.wanderFarDest = this.agent.gc.tileInfo.FindRandLocation(this.agent, false);
				this.agent.blockedByDoor = null;
				this.agent.isBlockedByDoor = false;
			}
		}
		if (this.agent.confused && this.gc.serverPlayer)
		{
			this.confusedDirTime -= Time.deltaTime;
			if (this.confusedDirTime <= 0f)
			{
				this.confusedDir = new Vector2(global::UnityEngine.Random.Range(-1f, 1f), global::UnityEngine.Random.Range(-1f, 1f));
				this.confusedDirTime = global::UnityEngine.Random.Range(1f, 2.5f);
			}
		}
	}

	protected float XYSqrMagnitude(Vector2 a, Vector2 b)
	{
		float num = b.x - a.x;
		float num2 = b.y - a.y;
		return num * num + num2 * num2;
	}

	public void FixedUpdatePathfindingAI()
	{
		if (!this.gc.loadComplete)
		{
			return;
		}
		if ((!this.gc.serverPlayer && !this.agent.combat.clientBattle && !this.gc.clientControlling) || !this.agent.brain.active)
		{
			return;
		}
		if (this.agent.pathing == 0 || this.agent.isBlockedByDoor || this.pathNull)
		{
			this.hasPath = false;
			if (this.agent.isPlayer == 0 && !this.agent.inCombat && !this.agent.dizzy && this.agent.walking)
			{
				this.agent.walking = false;
			}
			if (this.agent.isBlockedByDoor)
			{
				try
				{
					this.agent.blockedByDoor.ObjectCollide(this.agent, false);
				}
				catch
				{
					this.agent.isBlockedByDoor = false;
				}
			}
			return;
		}
		this.hasPath = true;
		if (this.currentWaypoint >= this.path.vectorPath.Count)
		{
			this.currentWaypoint = this.path.vectorPath.Count - 1;
		}
		if (this.currentWaypoint <= 1)
		{
			this.currentWaypoint = 1;
		}
		this.myPosition = this.agent.tr.position;
		List<Vector3> vectorPath = this.path.vectorPath;
		while (this.currentWaypoint < vectorPath.Count - 1)
		{
			float num = this.XYSqrMagnitude(vectorPath[this.currentWaypoint], this.myPosition);
			if (num < this.waypointDist)
			{
				this.lastFoundWaypointPosition = this.myPosition;
				this.lastFoundWaypointTime = Time.time;
				this.currentWaypoint++;
			}
			else
			{
				if (!this.agent.dizzy && this.agent.walking)
				{
					this.agent.walking = false;
				}
				IL_0265:
				if (this.agent.jumped)
				{
					this.rb.AddForce(this.agent.jumpDirection * this.agent.jumpSpeed);
					return;
				}
				Vector2 vector = this.path.vectorPath[this.currentWaypoint] - this.myPosition;
				vector = new Vector2(vector.x, vector.y);
				Vector2 normalized = vector.normalized;
				if (!this.agent.bouncy && !this.agent.dead && this.agent.melee.canMove)
				{
					goalType mostRecentGoalCode = this.agent.mostRecentGoalCode;
					bool flag = false;
					if (this.agent.tempRun)
					{
						flag = (mostRecentGoalCode != goalType.Patrol || this.agent.runBackToPosition || this.agent.goBackToPosition) && (!this.agent.zombified || this.agent.hasEmployer);
					}
					if (this.agent.confused)
					{
						normalized = new Vector2(this.confusedDir.x, this.confusedDir.y);
					}
					if (mostRecentGoalCode == goalType.Follow && this.agent.hasFollowing)
					{
						if (Vector2.Distance(this.agent.curPosition, this.agent.following.curPosition) < 2.56f && this.agent.speedMax > this.agent.following.speedMax)
						{
							this.rb.AddForce(normalized * this.agent.following.GetCurSpeed());
						}
						else
						{
							this.rb.AddForce(normalized * this.agent.GetCurSpeed());
						}
					}
					else if (!this.agent.alwaysRun && !this.agent.enraged && !flag && ((mostRecentGoalCode == goalType.Patrol && !this.agent.runBackToPosition) || (mostRecentGoalCode == goalType.CuriousObject && (!this.agent.runBackToPosition || this.agent.ownerID <= 0)) || (mostRecentGoalCode == goalType.Wander && !this.agent.runBackToPosition) || mostRecentGoalCode == goalType.WanderFar || mostRecentGoalCode == goalType.WanderInOwnedProperty))
					{
						this.rb.AddForce(normalized * (this.agent.GetCurSpeed() / 2f));
					}
					else
					{
						this.rb.AddForce(normalized * this.agent.GetCurSpeed());
					}
				}
				if (!this.agent.walking)
				{
					this.agent.walking = true;
				}
				if (this.agent.walking && !this.agent.jumped)
				{
					this.agent.jumpDirection = normalized;
					if (this.agent.chargingForward)
					{
						this.agent.jumpSpeed = 54f;
					}
					else if (this.agent.bouncy)
					{
						this.agent.jumpSpeed = 0f;
					}
					else
					{
						bool underWater = this.agent.underWater;
						if (underWater)
						{
							this.agent.NetworkunderWater = false;
						}
						this.agent.jumpSpeed = this.agent.GetCurSpeed();
						if (underWater)
						{
							this.agent.NetworkunderWater = true;
						}
					}
				}
				if (this.agent.onCamera || this.gc.multiplayerMode)
				{
					float num2 = Mathf.Atan2(normalized.y, normalized.x) * 57.29578f;
					if (!this.previousOnCamera)
					{
						this.DoMustChangeDirection();
					}
					if (Mathf.Abs(num2 - this.previousRot_z) > 0.0001f || !this.previousOnCamera || this.mustChangeDirection || this.gc.multiplayerMode)
					{
						this.previousRot_z = num2;
						Quaternion quaternion = Quaternion.Euler(0f, 0f, num2);
						if (!this.agent.turning)
						{
							this.rb.rotation = Mathf.LerpAngle(this.rb.rotation, num2, Time.deltaTime * 10f);
						}
					}
					this.previousOnCamera = true;
				}
				else
				{
					this.previousOnCamera = false;
				}
				if (this.currentWaypoint >= this.path.vectorPath.Count - 1 && Vector2.Distance(this.myPosition, this.targetPosition) < 0.32f)
				{
					this.path = null;
					this.pathNull = true;
					if (!this.agent.dizzy && this.agent.walking)
					{
						this.agent.walking = false;
					}
					return;
				}
				return;
			}
		}
		if (!this.agent.dizzy && this.agent.walking)
		{
			this.agent.walking = false;
		}
		goto IL_0265;
	}
}
