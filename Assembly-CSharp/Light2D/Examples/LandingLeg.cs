using System;
using UnityEngine;

namespace Light2D.Examples
{
	public class LandingLeg : MonoBehaviour
	{
		public bool Release;

		public float ReleasedAngle;

		public float HiddenAngle;

		public HingeAutoRotator AutoRotator;

		public void Start()
		{
			if (this.AutoRotator == null)
			{
				this.AutoRotator = base.GetComponent<HingeAutoRotator>();
			}
		}

		private void Update()
		{
			this.AutoRotator.TargetAngle = ((!this.Release) ? this.HiddenAngle : this.ReleasedAngle);
		}
	}
}
