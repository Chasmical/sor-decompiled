using System;
using Pathfinding;
using UnityEngine;

public class TestAI : MonoBehaviour
{
	public Vector3 targetPosition;

	public Agent agent;

	public Vector3 myFinalDestPosition;

	public PlayfieldObject myFinalDestObject;

	private Seeker seeker;

	private CharacterController controller;

	public Path path;

	public float nextWaypointDistance = 3f;

	private int currentWaypoint;

	public void Start()
	{
		this.seeker = base.GetComponent<Seeker>();
		this.agent = base.GetComponent<Agent>();
		this.seeker.StartPath(base.transform.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
	}

	public void OnPathComplete(Path p)
	{
		if (!p.error)
		{
			this.path = p;
			this.currentWaypoint = 0;
		}
	}

	public void UpdateTargetPosition()
	{
		if (this.agent.finalDestPosition != Vector3.zero)
		{
			if (this.targetPosition != this.agent.finalDestPosition)
			{
				this.targetPosition = this.myFinalDestPosition;
				this.seeker.StartPath(base.transform.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
				return;
			}
		}
		else if (this.agent.finalDestObject != null)
		{
			if (this.targetPosition != this.agent.transform.position)
			{
				this.targetPosition = this.agent.transform.position;
				this.seeker.StartPath(base.transform.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
				return;
			}
		}
		else
		{
			this.path = null;
		}
	}

	public void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			this.targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
			this.seeker.StartPath(base.transform.position, this.targetPosition, new OnPathDelegate(this.OnPathComplete));
		}
		if (Input.GetMouseButtonDown(1))
		{
			this.path = null;
		}
	}

	public void FixedUpdate()
	{
		if (this.path == null)
		{
			return;
		}
		if (this.currentWaypoint >= this.path.vectorPath.Count)
		{
			return;
		}
		Vector3 vector = (this.path.vectorPath[this.currentWaypoint] - base.transform.position).normalized;
		vector *= (float)this.agent.speedMax;
		if (this.currentWaypoint != 0)
		{
			base.GetComponent<Rigidbody2D>().AddForce(vector);
			float num = Mathf.Atan2(vector.normalized.y, vector.normalized.x) * 57.29578f;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, num);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, quaternion, Time.deltaTime * 10f);
		}
		if (Vector3.Distance(base.transform.position, this.path.vectorPath[this.currentWaypoint]) < this.nextWaypointDistance)
		{
			this.currentWaypoint++;
			return;
		}
	}
}
