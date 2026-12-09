using System;
using UnityEngine;

namespace Pathfinding.Examples
{
	[HelpURL("http://arongranberg.com/astar/docs/class_pathfinding_1_1_examples_1_1_object_placer.php")]
	public class ObjectPlacer : MonoBehaviour
	{
		public GameObject go;

		public bool direct;

		public bool issueGUOs = true;

		private void Update()
		{
			if (Input.GetKeyDown("p"))
			{
				this.PlaceObject();
			}
			if (Input.GetKeyDown("r"))
			{
				this.RemoveObject();
			}
		}

		public void PlaceObject()
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit raycastHit;
			if (Physics.Raycast(ray, out raycastHit, float.PositiveInfinity))
			{
				Vector3 point = raycastHit.point;
				GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.go, point, Quaternion.identity);
				if (this.issueGUOs)
				{
					Bounds bounds = gameObject.GetComponent<Collider>().bounds;
					GraphUpdateObject graphUpdateObject = new GraphUpdateObject(bounds);
					AstarPath.active.UpdateGraphs(graphUpdateObject);
					if (this.direct)
					{
						AstarPath.active.FlushGraphUpdates();
					}
				}
			}
		}

		public void RemoveObject()
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit raycastHit;
			if (Physics.Raycast(ray, out raycastHit, float.PositiveInfinity))
			{
				if (raycastHit.collider.isTrigger || raycastHit.transform.gameObject.name == "Ground")
				{
					return;
				}
				Bounds bounds = raycastHit.collider.bounds;
				global::UnityEngine.Object.Destroy(raycastHit.collider);
				global::UnityEngine.Object.Destroy(raycastHit.collider.gameObject);
				if (this.issueGUOs)
				{
					GraphUpdateObject graphUpdateObject = new GraphUpdateObject(bounds);
					AstarPath.active.UpdateGraphs(graphUpdateObject);
					if (this.direct)
					{
						AstarPath.active.FlushGraphUpdates();
					}
				}
			}
		}
	}
}
