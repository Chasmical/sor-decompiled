using System;
using UnityEngine;

public class ObjectColliderChild : MonoBehaviour
{
	private ObjectReal myObjectReal;

	private void Awake()
	{
		this.myObjectReal = base.transform.parent.GetComponent<ObjectReal>();
	}

	private void OnCollisionEnter2D(Collision2D other)
	{
		if (!this.myObjectReal.usingObjectColliderChild)
		{
			this.myObjectReal.CollisionEnter(other.collider, false);
		}
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (this.myObjectReal.danger == null)
		{
			this.myObjectReal.CollisionEnter(other, true);
		}
	}

	private void OnCollisionStay2D(Collision2D other)
	{
		this.myObjectReal.CollisionStay(other.collider, false);
	}

	private void OnTriggerStay2D(Collider2D other)
	{
		if (this.myObjectReal.danger == null)
		{
			this.myObjectReal.CollisionStay(other, true);
		}
	}

	private void OnCollisionExit2D(Collision2D other)
	{
		this.myObjectReal.CollisionExit(other.collider, false);
	}

	private void OnTriggerExit2D(Collider2D other)
	{
		if (this.myObjectReal.danger == null)
		{
			this.myObjectReal.CollisionExit(other, true);
		}
	}

	private void Update()
	{
	}
}
