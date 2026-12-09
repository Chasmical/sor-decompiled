using System;
using UnityEngine;

namespace Pathfinding
{
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_dynamic_grid_obstacle.php")]
	[RequireComponent(typeof(Collider))]
	public class DynamicGridObstacle : GraphModifier
	{
		private Collider coll;

		private Transform tr;

		public float updateError = 1f;

		public float checkTime = 0.2f;

		private Bounds prevBounds;

		private Quaternion prevRotation;

		private bool prevEnabled;

		private float lastCheckTime = -9999f;

		protected override void Awake()
		{
			base.Awake();
			this.coll = base.GetComponent<Collider>();
			this.tr = base.transform;
			if (this.coll == null)
			{
				throw new Exception("A collider must be attached to the GameObject for the DynamicGridObstacle to work");
			}
			this.prevBounds = this.coll.bounds;
			this.prevRotation = this.tr.rotation;
			this.prevEnabled = false;
		}

		public override void OnPostScan()
		{
			this.prevEnabled = this.coll.enabled;
		}

		private void Update()
		{
			if (!this.coll)
			{
				Debug.LogError("Removed collider from DynamicGridObstacle", this);
				base.enabled = false;
				return;
			}
			if (AstarPath.active == null || AstarPath.active.isScanning || Time.realtimeSinceStartup - this.lastCheckTime < this.checkTime)
			{
				return;
			}
			this.lastCheckTime = Time.realtimeSinceStartup;
			if (this.coll.enabled)
			{
				Bounds bounds = this.coll.bounds;
				Quaternion rotation = this.tr.rotation;
				Vector3 vector = this.prevBounds.min - bounds.min;
				Vector3 vector2 = this.prevBounds.max - bounds.max;
				float magnitude = bounds.extents.magnitude;
				float num = magnitude * Quaternion.Angle(this.prevRotation, rotation) * 0.017453292f;
				if (vector.sqrMagnitude > this.updateError * this.updateError || vector2.sqrMagnitude > this.updateError * this.updateError || num > this.updateError || !this.prevEnabled)
				{
					this.DoUpdateGraphs();
				}
			}
			else if (this.prevEnabled)
			{
				this.DoUpdateGraphs();
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (AstarPath.active != null && Application.isPlaying)
			{
				GraphUpdateObject graphUpdateObject = new GraphUpdateObject(this.prevBounds);
				AstarPath.active.UpdateGraphs(graphUpdateObject);
			}
		}

		public void DoUpdateGraphs()
		{
			if (this.coll == null)
			{
				return;
			}
			if (!this.coll.enabled)
			{
				AstarPath.active.UpdateGraphs(this.prevBounds);
			}
			else
			{
				Bounds bounds = this.coll.bounds;
				Bounds bounds2 = bounds;
				bounds2.Encapsulate(this.prevBounds);
				if (DynamicGridObstacle.BoundsVolume(bounds2) < DynamicGridObstacle.BoundsVolume(bounds) + DynamicGridObstacle.BoundsVolume(this.prevBounds))
				{
					AstarPath.active.UpdateGraphs(bounds2);
				}
				else
				{
					AstarPath.active.UpdateGraphs(this.prevBounds);
					AstarPath.active.UpdateGraphs(bounds);
				}
				this.prevBounds = bounds;
			}
			this.prevEnabled = this.coll.enabled;
			this.prevRotation = this.tr.rotation;
			this.lastCheckTime = Time.realtimeSinceStartup;
		}

		private static float BoundsVolume(Bounds b)
		{
			return Math.Abs(b.size.x * b.size.y * b.size.z);
		}
	}
}
