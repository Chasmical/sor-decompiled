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

	private Agent pathDistAgent;

	private string curSpecialFindDist;

	private int effectTime;

	private bool findingCourierPath;

	private Vector3 curMyPos;

	private bool brokenPackage;

	private bool hasThisPosition;

	public float pickNextWaypointDist = 0.32f;

	public Vector2 lastFoundWaypointPosition;

	public float lastFoundWaypointTime = -9999f;

	public Vector2 dir;

	public Vector3 myVectorPath;

	public Vector2 dirTest;

	public Vector2 lastAddForce;

	private int offscreenTimer;

	public void RevertAllVars()
	{
		this.targetPosition = Vector2.zero;
		this.myFinalDestPosition = Vector2.zero;
		this.myFinalDestObject = null;
		this.rePath = false;
		this.myPosition = Vector3.zero;
		this.path = null;
		this.hasPath = false;
		this.confusedDirTime = 0f;
		this.confusedDir = Vector2.zero;
		this.pathNull = true;
		this.previousRot_z = 0f;
		this.previousOnCamera = false;
		this.mustChangeDirection = false;
		this.findingCourierPath = false;
		this.currentWaypoint = 0;
		this.lastFoundWaypointTime = -9999f;
		this.lastFoundWaypointPosition = Vector2.zero;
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
		this.seeker = base.GetComponent<Seeker>();
		this.agent = base.GetComponent<Agent>();
		this.rb = base.GetComponent<Rigidbody2D>();
		this.tr = base.transform;
	}

	public void Start()
	{
	}

	public void RecycleStart()
	{
	}

	public void DoMustChangeDirection()
	{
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

	public GraphMask GetNavGraphStreaming()
	{
		float num = 99999f;
		int num2 = 0;
		for (int i = 0; i < this.gc.pathStreaming.gridGraphList.Count; i++)
		{
			GridGraph gridGraph = this.gc.pathStreaming.gridGraphList[i];
			float num3 = Vector2.Distance(this.agent.tr.position, gridGraph.center);
			if (num3 < num)
			{
				num = num3;
				num2 = i;
			}
		}
		return this.gc.pathStreaming.graphMaskList[num2];
	}

	public void FindPathDist(Vector3 myPos, Agent otherAgent, string specialFindDist, int myEffectTime, bool myBrokenPackage)
	{
		this.findingCourierPath = true;
		this.pathDistAgent = otherAgent;
		this.curSpecialFindDist = specialFindDist;
		this.effectTime = myEffectTime;
		this.brokenPackage = myBrokenPackage;
		this.agent.SetTraversable("AttackFlee");
		this.curMyPos = myPos;
		if (!this.gc.streamingWorld)
		{
			this.seeker.StartPath(this.tr.position, myPos, new OnPathDelegate(this.OnPathCompleteFindDist));
			return;
		}
		if ((this.gc.multiplayerMode && this.gc.serverPlayer) || this.gc.coopMode || this.gc.fourPlayerMode)
		{
			GraphMask navGraphStreaming = this.GetNavGraphStreaming();
			this.seeker.StartPath(this.tr.position, myPos, new OnPathDelegate(this.OnPathCompleteFindDist), navGraphStreaming);
			return;
		}
		this.seeker.StartPath(this.tr.position, myPos, new OnPathDelegate(this.OnPathCompleteFindDist));
	}

	public void OnPathCompleteFindDist(Path p)
	{
		if (p.error)
		{
			Debug.LogError("OnPathCompleteFindDist Error");
			float num = Vector3.Distance(this.tr.position, this.curMyPos);
			if (this.curSpecialFindDist == "AtDeliveryAgent")
			{
				this.agent.agentInteractions.FoundCourierPackageDistance(num, this.pathDistAgent, false, this.effectTime, this.brokenPackage);
			}
			else if (this.curSpecialFindDist == "AtATM")
			{
				this.agent.agentInteractions.FoundCourierPackageDistance(num, this.pathDistAgent, true, this.effectTime, this.brokenPackage);
			}
		}
		else if (this.curSpecialFindDist == "AtDeliveryAgent")
		{
			this.agent.agentInteractions.FoundCourierPackageDistance(p.GetTotalLength(), this.pathDistAgent, false, this.effectTime, this.brokenPackage);
		}
		else if (this.curSpecialFindDist == "AtATM")
		{
			this.agent.agentInteractions.FoundCourierPackageDistance(p.GetTotalLength(), this.pathDistAgent, true, this.effectTime, this.brokenPackage);
		}
		this.findingCourierPath = false;
	}

	public void OnPathComplete(Path p)
	{
		if (!p.error)
		{
			this.path = p;
			this.pathNull = false;
			this.currentWaypoint = 0;
			return;
		}
		this.pathNull = true;
		this.agent.pathing = 2;
		this.agent.movement.PathStop();
	}

	public void UpdateTargetPosition()
	{
		if (this.agent.brain.active && !this.findingCourierPath)
		{
			if (this.agent.hasFinalDestPosition)
			{
				if (this.agent.newTargetPosition || this.rePath)
				{
					this.agent.SetSimpleSmoothModifier();
					this.targetPosition = this.agent.finalDestPosition;
					if (this.gc.streamingWorld)
					{
						if ((this.gc.multiplayerMode && this.gc.serverPlayer) || this.gc.coopMode || this.gc.fourPlayerMode)
						{
							GraphMask navGraphStreaming = this.GetNavGraphStreaming();
							this.seeker.StartPath(this.tr.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete), navGraphStreaming);
						}
						else
						{
							this.seeker.StartPath(this.tr.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
						}
					}
					else
					{
						this.seeker.StartPath(this.tr.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
					}
				}
				this.agent.newTargetPosition = false;
			}
			else if (this.agent.hasFinalDestObject)
			{
				if (this.agent.newTargetPosition || this.rePath)
				{
					this.agent.SetSimpleSmoothModifier();
					this.targetPosition = this.agent.finalDestObject.curPosition;
					if (this.gc.streamingWorld)
					{
						if ((this.gc.multiplayerMode && this.gc.serverPlayer) || this.gc.coopMode || this.gc.fourPlayerMode)
						{
							GraphMask navGraphStreaming2 = this.GetNavGraphStreaming();
							this.seeker.StartPath(this.myPosition, this.targetPosition, new OnPathDelegate(this.OnPathComplete), navGraphStreaming2);
						}
						else
						{
							this.seeker.StartPath(this.myPosition, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
						}
					}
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
	}

	public void UpdatePathfindingAI()
	{
		if (!this.gc.serverPlayer && !this.agent.combat.clientBattle && !this.gc.clientControlling && !this.agent.clientOutOfControl)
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
		if (this.agent.confused && (this.gc.serverPlayer || (!this.gc.serverPlayer && (this.agent.combat.clientBattle || this.gc.clientControlling || this.agent.clientOutOfControl))))
		{
			this.confusedDirTime -= Time.deltaTime;
			if (this.confusedDirTime <= 0f)
			{
				this.confusedDir = new Vector2(global::UnityEngine.Random.Range(-1f, 1f), global::UnityEngine.Random.Range(-1f, 1f));
				this.confusedDirTime = global::UnityEngine.Random.Range(1f, 2.5f);
			}
		}
		if (this.hasPath && !this.agent.jumped && (this.agent.onCamera || this.gc.multiplayerMode))
		{
			float num = Mathf.Atan2(this.dir.y, this.dir.x) * 57.29578f;
			this.previousRot_z = num;
			Quaternion.Euler(0f, 0f, num);
			if (!this.agent.turning && !this.agent.oma.mindControlled)
			{
				this.rb.rotation = Mathf.LerpAngle(this.rb.rotation, num, Time.deltaTime * 10f);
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
		if ((!this.gc.serverPlayer && !this.agent.combat.clientBattle && !this.gc.clientControlling && !this.agent.clientOutOfControl) || !this.agent.brain.active || this.agent.chargingForward)
		{
			return;
		}
		if (this.agent.pathing == 0 || this.agent.isBlockedByDoor || this.pathNull || this.agent.dontWalkGang)
		{
			this.hasPath = false;
			if (this.agent.isPlayer == 0 && !this.agent.inCombat && !this.agent.dizzy && !this.agent.oma.mindControlled && this.agent.walking)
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
			if (this.XYSqrMagnitude(vectorPath[this.currentWaypoint], this.myPosition) < this.waypointDist)
			{
				this.lastFoundWaypointPosition = this.myPosition;
				this.lastFoundWaypointTime = Time.time;
				this.currentWaypoint++;
			}
			else
			{
				if (!this.agent.dizzy && !this.agent.oma.mindControlled && this.agent.walking)
				{
					this.agent.walking = false;
				}
				IL_026C:
				if (this.agent.jumped)
				{
					this.lastAddForce = this.agent.jumpDirection * this.agent.jumpSpeed;
					this.rb.AddForce(this.lastAddForce);
					return;
				}
				this.dirTest = this.path.vectorPath[this.currentWaypoint] - this.myPosition;
				this.dirTest = new Vector2(this.dirTest.x, this.dirTest.y);
				this.dir = this.dirTest.normalized;
				this.myVectorPath = this.path.vectorPath[this.currentWaypoint];
				if (!this.agent.bouncy && !this.agent.objectMultAgent._dead && this.agent.melee.canMove)
				{
					goalType mostRecentGoalCode = this.agent.mostRecentGoalCode;
					bool flag = false;
					if (this.agent.tempRun)
					{
						flag = (mostRecentGoalCode != goalType.Patrol || this.agent.runBackToPosition || this.agent.goBackToPosition) && (!this.agent.zombified || this.agent.hasEmployer);
					}
					if (this.agent.confused)
					{
						this.dir = new Vector2(this.confusedDir.x, this.confusedDir.y);
					}
					if (mostRecentGoalCode == goalType.Follow && this.agent.hasFollowing)
					{
						if (Vector2.Distance(this.agent.curPosition, this.agent.following.curPosition) < 2.56f && this.agent.speedMax > this.agent.following.speedMax)
						{
							this.lastAddForce = this.dir * this.agent.following.GetCurSpeed();
							this.rb.AddForce(this.lastAddForce);
						}
						else
						{
							this.lastAddForce = this.dir * this.agent.GetCurSpeed();
							this.rb.AddForce(this.lastAddForce);
						}
					}
					else if (!this.agent.alwaysRun && !this.agent.enraged && !flag && ((mostRecentGoalCode == goalType.Patrol && !this.agent.runBackToPosition) || (mostRecentGoalCode == goalType.CuriousObject && (!this.agent.runBackToPosition || (this.agent.ownerID <= 0 && !this.agent.guardingMayor))) || (mostRecentGoalCode == goalType.Wander && !this.agent.runBackToPosition) || (mostRecentGoalCode == goalType.WanderFar && !this.agent.warZoneAgent) || mostRecentGoalCode == goalType.WanderInOwnedProperty || mostRecentGoalCode == goalType.GetElectionResults))
					{
						this.lastAddForce = this.dir * (this.agent.GetCurSpeed() / 2f);
						this.rb.AddForce(this.lastAddForce);
					}
					else
					{
						this.lastAddForce = this.dir * this.agent.GetCurSpeed();
						this.rb.AddForce(this.lastAddForce);
					}
				}
				if (!this.agent.walking)
				{
					this.agent.walking = true;
				}
				if (!this.agent.jumped)
				{
					this.agent.jumpDirection = this.dir;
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
						this.agent.jumpSpeed = this.agent.GetCurSpeed(true);
					}
				}
				if (this.currentWaypoint >= this.path.vectorPath.Count - 1 && Vector2.Distance(this.myPosition, this.targetPosition) < 0.32f)
				{
					this.path = null;
					this.pathNull = true;
					if (!this.agent.dizzy && !this.agent.oma.mindControlled && this.agent.walking)
					{
						this.agent.walking = false;
					}
					return;
				}
				return;
			}
		}
		if (!this.agent.dizzy && !this.agent.oma.mindControlled && this.agent.walking)
		{
			this.agent.walking = false;
			goto IL_026C;
		}
		goto IL_026C;
	}
}
