using System;
using System.Collections.Generic;
using UnityEngine;

public class LineOfSight : MonoBehaviour
{
	public Agent agent;

	private CircleCollider2D col;

	public List<GameObject> LOSList = new List<GameObject>();

	public LayerMask myLayerMask;

	private void Start()
	{
		this.agent = base.transform.parent.GetComponent<Agent>();
		this.col = base.GetComponent<CircleCollider2D>();
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (other.CompareTag("Agent") && other.name != "Playerr" && !this.LOSList.Contains(other.gameObject))
		{
			Vector2 vector = other.transform.position - base.transform.position;
			float num = Vector2.Angle(vector, base.transform.right);
			if (num < this.agent.LOSCone * 0.5f)
			{
				RaycastHit2D[] array = Physics2D.RaycastAll(base.transform.position, vector.normalized, this.col.radius, this.myLayerMask);
				float num2 = 1000000f;
				foreach (RaycastHit2D raycastHit2D in array)
				{
					if (raycastHit2D.collider.CompareTag("Wall") && Vector2.Distance(base.transform.position, raycastHit2D.collider.transform.position) < num2)
					{
						num2 = Vector2.Distance(base.transform.position, raycastHit2D.collider.transform.position);
					}
				}
				foreach (RaycastHit2D raycastHit2D2 in array)
				{
					if (raycastHit2D2.collider.CompareTag("Agent") && Vector2.Distance(base.transform.position, raycastHit2D2.collider.transform.position) < num2)
					{
						Debug.Log(raycastHit2D2.collider.name);
						if (!this.LOSList.Contains(raycastHit2D2.collider.gameObject))
						{
							this.LOSList.Add(raycastHit2D2.collider.gameObject);
						}
					}
				}
			}
		}
	}

	private void Update()
	{
	}
}
