using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class RocketEngine : MonoBehaviour
	{
		public float ForcePercent;

		public float MaxForce;

		public ParticleSystem Particles;

		public Rigidbody2D Rigidbody;

		public Vector2 LocalForceDirection = Vector3.up;

		public bool IsEnabled = true;

		private ParticleSystem[] _allParticles;

		private Transform myTransform;

		private Transform rigidbodyTransform;

		private void Awake()
		{
			this.myTransform = base.transform;
			this.rigidbodyTransform = this.Rigidbody.transform;
			this._allParticles = this.Particles.GetComponentsInChildren<ParticleSystem>();
			this.LocalForceDirection = this.LocalForceDirection.normalized;
		}

		private void Update()
		{
			ParticleSystem[] allParticles = this._allParticles;
			for (int i = 0; i < allParticles.Length; i++)
			{
				allParticles[i].enableEmission = this.IsEnabled && this.ForcePercent >= global::UnityEngine.Random.value;
			}
		}

		private void FixedUpdate()
		{
			if (!this.IsEnabled)
			{
				return;
			}
			Vector3 position = base.transform.position;
			Vector3 vector = this.myTransform.TransformDirection(this.LocalForceDirection) * this.MaxForce * Mathf.Clamp01(this.ForcePercent);
			this.Rigidbody.AddForceAtPosition(vector, position);
		}

		private void OnDrawGizmos()
		{
			Gizmos.DrawRay(base.transform.position, base.transform.TransformDirection(-this.LocalForceDirection));
		}
	}
}
