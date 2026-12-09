using System;
using System.Collections;
using Pathfinding;
using UnityEngine;

public class PathfindingAI : MonoBehaviour
{
	public Vector3 targetPosition;

	public GameController gc;

	public Agent agent;

	public Rigidbody2D rb;

	public Transform tr;

	public Vector3 myFinalDestPosition;

	public PlayfieldObject myFinalDestObject;

	public bool rePath;

	private Seeker seeker;

	private CharacterController controller;

	public Path path;

	public bool hasPath;

	public float confusedDirTime;

	public Vector3 confusedDir;

	public int currentWaypoint;

	public float pickNextWaypointDist = 0.32f;

	protected Vector3 lastFoundWaypointPosition;

	protected float lastFoundWaypointTime = -9999f;

	public void Awake()
	{
		this.gc = GameController.gameController;
	}

	public void Start()
	{
		this.seeker = base.GetComponent<Seeker>();
		this.agent = base.GetComponent<Agent>();
		this.rb = base.GetComponent<Rigidbody2D>();
		this.tr = base.transform;
		base.StartCoroutine(this.UpdateTargetPosition());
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
			this.currentWaypoint = 0;
		}
		else
		{
			this.agent.pathing = 2;
			this.agent.movement.PathStop();
		}
	}

	public IEnumerator UpdateTargetPosition()
	{
		for (;;)
		{
			if (this.agent.finalDestPosition != Vector3.zero)
			{
				if (this.targetPosition != this.agent.finalDestPosition || this.rePath)
				{
					this.targetPosition = this.agent.finalDestPosition;
					this.seeker.StartPath(base.transform.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
				}
			}
			else if (this.agent.finalDestObject != null)
			{
				if (this.targetPosition != this.agent.finalDestObject.transform.position || this.rePath)
				{
					this.targetPosition = this.agent.finalDestObject.transform.position;
					this.seeker.StartPath(base.transform.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
				}
			}
			else
			{
				this.path = null;
				this.targetPosition = Vector2.zero;
			}
			this.rePath = false;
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
		if (this.agent.blockedByDoor != null && this.gc.serverPlayer)
		{
			this.agent.blockedByDoorTime += Time.deltaTime;
			if (this.agent.blockedByDoorTime > 10f)
			{
				this.agent.brain.RemoveAllSubgoals(this.agent.brain.Goals[0]);
				this.agent.wanderFarDest = this.agent.gc.tileInfo.FindRandLocation(this.agent, false);
				this.agent.blockedByDoor = null;
			}
		}
		if (this.agent.confused && this.gc.serverPlayer)
		{
			this.confusedDirTime -= Time.deltaTime;
			if (this.confusedDirTime <= 0f)
			{
				this.confusedDir = new Vector3(global::UnityEngine.Random.Range(-1f, 1f), global::UnityEngine.Random.Range(-1f, 1f), 0f);
				this.confusedDirTime = global::UnityEngine.Random.Range(1f, 2.5f);
			}
		}
	}

	protected float XYSqrMagnitude(Vector3 a, Vector3 b)
	{
		float num = b.x - a.x;
		float num2 = b.y - a.y;
		return num * num + num2 * num2;
	}

	public void FixedUpdate()
	{
		if (!this.gc.serverPlayer && !this.agent.combat.clientBattle && !this.gc.clientControlling)
		{
			return;
		}
		if (this.path == null || this.agent.pathing == 0 || this.agent.blockedByDoor != null)
		{
			this.hasPath = false;
			if (this.agent.isPlayer == 0 && !this.agent.inCombat && !this.agent.dizzy && this.agent.walking)
			{
				this.agent.walking = false;
			}
			if (this.agent.blockedByDoor != null)
			{
				this.agent.blockedByDoor.ObjectCollide(this.agent, false);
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
		while (this.currentWaypoint < this.path.vectorPath.Count - 1)
		{
			float num = this.XYSqrMagnitude(this.path.vectorPath[this.currentWaypoint], base.transform.position);
			if (num < 0.1024f)
			{
				this.lastFoundWaypointPosition = base.transform.position;
				this.lastFoundWaypointTime = Time.time;
				this.currentWaypoint++;
			}
			else
			{
				if (!this.agent.dizzy && this.agent.walking)
				{
					this.agent.walking = false;
				}
				IL_0220:
				if (this.agent.jumped)
				{
					this.rb.AddForce(this.agent.jumpDirection * this.agent.jumpSpeed);
					this.agent.tr.eulerAngles = this.agent.jumpEuler;
					return;
				}
				Vector3 vector = this.path.vectorPath[this.currentWaypoint] - base.transform.position;
				vector = new Vector3(vector.x, vector.y, vector.z * 0.01f);
				Vector3 normalized = vector.normalized;
				if (!this.agent.bouncy && !this.agent.dead && this.agent.melee.canMove)
				{
					string mostRecentGoal = this.agent.mostRecentGoal;
					bool flag = false;
					if (this.agent.tempRun)
					{
						flag = (!(mostRecentGoal == "Patrol") || this.agent.runBackToPosition || this.agent.goBackToPosition) && (!this.agent.zombified || !(this.agent.employer == null));
					}
					if (this.agent.confused)
					{
						normalized = new Vector3(this.confusedDir.x, this.confusedDir.y, normalized.z);
					}
					if (mostRecentGoal == "Follow" && this.agent.following != null)
					{
						if (Vector2.Distance(this.agent.tr.position, this.agent.following.tr.position) < 2.56f && this.agent.speedMax > this.agent.following.speedMax)
						{
							this.rb.AddForce(normalized * this.agent.following.GetCurSpeed());
						}
						else
						{
							this.rb.AddForce(normalized * this.agent.GetCurSpeed());
						}
					}
					else if (!this.agent.alwaysRun && !this.agent.enraged && !flag && ((mostRecentGoal == "Patrol" && !this.agent.runBackToPosition) || (mostRecentGoal == "CuriousObject" && (!this.agent.runBackToPosition || this.agent.ownerID <= 0)) || (mostRecentGoal == "Wander" && !this.agent.runBackToPosition) || mostRecentGoal == "WanderFar" || mostRecentGoal == "WanderInOwnedProperty"))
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
					this.agent.jumpEuler = this.agent.tr.eulerAngles;
				}
				float num2 = Mathf.Atan2(normalized.normalized.y, normalized.normalized.x) * 57.29578f;
				Quaternion quaternion = Quaternion.Euler(0f, 0f, num2);
				if (!this.agent.turning)
				{
					this.tr.rotation = Quaternion.Slerp(this.tr.rotation, quaternion, Time.deltaTime * 10f);
				}
				if (this.currentWaypoint >= this.path.vectorPath.Count - 1 && Vector2.Distance(this.agent.tr.position, this.targetPosition) < 0.32f)
				{
					this.path = null;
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
		goto IL_0220;
	}
}
