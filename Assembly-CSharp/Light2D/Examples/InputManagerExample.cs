using System;
using System.Collections;
using UnityEngine;

namespace Light2D.Examples
{
	public class InputManagerExample : MonoBehaviour
	{
		public Spacecraft ControlledSpacecraft;

		public GameObject TouchControls;

		public ButtonHelper UpButton;

		public ButtonHelper DownButton;

		public ButtonHelper LeftButton;

		public ButtonHelper RightButton;

		private IEnumerator Start()
		{
			this.TouchControls.SetActive(Input.touchSupported);
			this.ControlledSpacecraft.MainRigidbody.isKinematic = true;
			yield return new WaitForSeconds(1f);
			this.ControlledSpacecraft.MainRigidbody.isKinematic = false;
			yield break;
		}

		private void Update()
		{
			if (Input.GetKeyDown(KeyCode.F1))
			{
				Time.timeScale = (float)(((double)Time.timeScale > 0.5) ? 0 : 1);
			}
			if (Input.GetKeyDown(KeyCode.R))
			{
				Application.LoadLevel(0);
			}
			if (Input.GetKeyDown(KeyCode.C))
			{
				this.ControlledSpacecraft.DropFlares();
			}
			this.ControlledSpacecraft.BottomLeftEngine.ForcePercent = 0f;
			this.ControlledSpacecraft.BottomRightEngine.ForcePercent = 0f;
			this.ControlledSpacecraft.SideRightEngine.ForcePercent = 0f;
			this.ControlledSpacecraft.SideLeftEngine.ForcePercent = 0f;
			Vector2 vector = Vector2.zero;
			if (Input.GetKey(KeyCode.UpArrow) || this.UpButton.IsPressed)
			{
				vector += new Vector2(0f, 1f);
			}
			if (Input.GetKey(KeyCode.DownArrow) || this.DownButton.IsPressed)
			{
				vector += new Vector2(0f, -1f);
			}
			if (Input.GetKey(KeyCode.RightArrow) || this.RightButton.IsPressed)
			{
				vector += new Vector2(1f, 0f);
			}
			if (Input.GetKey(KeyCode.LeftArrow) || this.LeftButton.IsPressed)
			{
				vector += new Vector2(-1f, 0f);
			}
			this.ControlledSpacecraft.BottomLeftEngine.ForcePercent = vector.y * 2f + vector.x;
			this.ControlledSpacecraft.BottomRightEngine.ForcePercent = vector.y * 2f - vector.x;
			this.ControlledSpacecraft.SideLeftEngine.ForcePercent = vector.x;
			this.ControlledSpacecraft.SideRightEngine.ForcePercent = -vector.x;
			this.ControlledSpacecraft.ReverseLeftEngine.ForcePercent = -vector.y - vector.x * 2f;
			this.ControlledSpacecraft.ReverseRightEngine.ForcePercent = -vector.y + vector.x * 2f;
			if (Input.GetKeyDown(KeyCode.Space))
			{
				Spacecraft controlledSpacecraft = this.ControlledSpacecraft;
				controlledSpacecraft.ReleaseLandingGear = !controlledSpacecraft.ReleaseLandingGear;
			}
		}

		public void LegsClick()
		{
			Spacecraft controlledSpacecraft = this.ControlledSpacecraft;
			controlledSpacecraft.ReleaseLandingGear = !controlledSpacecraft.ReleaseLandingGear;
		}

		public void FlareClick()
		{
			this.ControlledSpacecraft.DropFlares();
		}

		public void Restart()
		{
			Application.LoadLevel(0);
		}
	}
}
