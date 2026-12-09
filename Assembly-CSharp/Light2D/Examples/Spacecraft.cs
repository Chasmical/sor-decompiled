using System;
using System.Linq;
using UnityEngine;

namespace Light2D.Examples
{
	public class Spacecraft : MonoBehaviour
	{
		public bool ReleaseLandingGear;

		public RocketEngine BottomLeftEngine;

		public RocketEngine BottomRightEngine;

		public RocketEngine SideLeftEngine;

		public RocketEngine SideRightEngine;

		public RocketEngine ReverseLeftEngine;

		public RocketEngine ReverseRightEngine;

		public Rigidbody2D MainRigidbody;

		public GameObject FlaresPrefab;

		public Vector2 RightFlareSpawnPos = new Vector3(1.87f, -0.28f, 0f);

		public Vector2 RightFlareVelocity;

		public float FlareAngularVelocity;

		private LandingLeg[] _landingLegs;

		private void Awake()
		{
			this._landingLegs = base.GetComponentsInChildren<LandingLeg>(true);
		}

		private void Start()
		{
			this.BalanceCenterOfMass();
			this.FixCollision();
		}

		private void FixCollision()
		{
			Collider2D[] componentsInChildren = base.GetComponentsInChildren<Collider2D>();
			foreach (Collider2D collider2D in componentsInChildren)
			{
				foreach (Collider2D collider2D2 in componentsInChildren)
				{
					if (collider2D != collider2D2)
					{
						Physics2D.IgnoreCollision(collider2D, collider2D2);
					}
				}
			}
		}

		private void BalanceCenterOfMass()
		{
			Rigidbody2D[] componentsInChildren = base.GetComponentsInChildren<Rigidbody2D>();
			IGrouping<string, Rigidbody2D>[] array = (from rb in componentsInChildren
				group rb by rb.name.Replace("Left", string.Empty).Replace("Right", string.Empty)).ToArray<IGrouping<string, Rigidbody2D>>();
			foreach (IGrouping<string, Rigidbody2D> grouping in array)
			{
				Vector3 vector = base.transform.InverseTransformPoint(grouping.First<Rigidbody2D>().worldCenterOfMass);
				foreach (Rigidbody2D rigidbody2D in grouping)
				{
					Vector3 vector2 = base.transform.InverseTransformPoint(rigidbody2D.worldCenterOfMass);
					if (Mathf.Abs(vector.x + vector2.x) < 0.02f && Mathf.Abs(vector2.y - vector.y) < 0.02f)
					{
						vector2.x = -vector.x;
						vector2.y = vector.y;
					}
					rigidbody2D.centerOfMass = rigidbody2D.transform.InverseTransformPoint(base.transform.TransformPoint(vector2));
				}
			}
		}

		private void Update()
		{
			this.SetLandingGear(this.ReleaseLandingGear);
		}

		private void SetLandingGear(bool release)
		{
			foreach (LandingLeg landingLeg in this._landingLegs)
			{
				landingLeg.Release = release;
			}
		}

		public void DropFlares()
		{
			this.SpawnFlare(this.RightFlareSpawnPos, this.RightFlareVelocity);
			this.SpawnFlare(new Vector3(-this.RightFlareSpawnPos.x, this.RightFlareSpawnPos.y), new Vector2(-this.RightFlareVelocity.x, this.RightFlareVelocity.y));
		}

		private void SpawnFlare(Vector2 localPos, Vector2 localVelocity)
		{
			Vector3 vector = this.MainRigidbody.transform.TransformPoint(localPos);
			Vector2 vector2 = this.MainRigidbody.transform.TransformDirection(localVelocity) + this.MainRigidbody.velocity;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, this.FlaresPrefab.transform.rotation.eulerAngles.z * Mathf.Sign(localVelocity.x) + this.MainRigidbody.rotation);
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.FlaresPrefab, vector, quaternion);
			Rigidbody2D component = gameObject.GetComponent<Rigidbody2D>();
			component.velocity = vector2;
			component.angularVelocity = this.FlareAngularVelocity * Mathf.Sign(localVelocity.x);
		}
	}
}
