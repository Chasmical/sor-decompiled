using System;
using UnityEngine;

namespace G2USample
{
	public class BaseAIScript : MonoBehaviour
	{
		public string BotName = "None";

		public int BotLevel;

		public bool CanFly;

		public float Health = 1f;

		public float Speed = 1f;

		public string WeaponID = "None";

		public string[] OnDamaged;

		public string[] OnDeath;

		public SampleSpawnPoint MySpawnPoint;

		private RotateRight _RotateRight;

		private RotateLeft _RotateLeft;

		private void Update()
		{
			RaycastHit raycastHit = default(RaycastHit);
			bool flag = Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out raycastHit);
			if (!flag || raycastHit.transform.gameObject != base.gameObject)
			{
				if (Hud.CurAiScript == this)
				{
					Hud.CurAiScript = null;
				}
				return;
			}
			Hud.CurAiScript = this;
			if (Input.GetMouseButtonDown(0))
			{
				this.Health -= 1f;
				if (this.MySpawnPoint.MyAIManager.pMessageBubble != null)
				{
					GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.MySpawnPoint.MyAIManager.pMessageBubble);
					SampleMessageBubble component = gameObject.GetComponent<SampleMessageBubble>();
					if (component != null)
					{
						SampleLocalization instance = SampleLocalization.Instance;
						if (this.Health > 0f)
						{
							int num = this.OnDamaged.Length;
							if (num > 0)
							{
								int num2 = global::UnityEngine.Random.Range(0, num);
								SampleLocalizationRow row = instance.GetRow(this.OnDamaged[num2]);
								if (row != null)
								{
									component.MyText = row.GetStringData(Hud.Language);
								}
								gameObject.transform.position = base.transform.position;
							}
						}
						else
						{
							int num3 = this.OnDeath.Length;
							if (num3 > 0)
							{
								int num4 = global::UnityEngine.Random.Range(0, num3);
								SampleLocalizationRow row2 = instance.GetRow(this.OnDeath[num4]);
								if (row2 != null)
								{
									component.MyText = row2.GetStringData(Hud.Language);
								}
								gameObject.transform.position = base.transform.position;
							}
						}
					}
				}
				if (this.Health > 0f)
				{
					return;
				}
				this.MySpawnPoint.MyAIObject = null;
				global::UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		public void EnableAiScript(string in_scriptName)
		{
			this._RotateRight = base.GetComponent<RotateRight>();
			this._RotateLeft = base.GetComponent<RotateLeft>();
			if (in_scriptName.Equals("Right", StringComparison.InvariantCultureIgnoreCase) && this._RotateRight != null)
			{
				this._RotateRight.enabled = true;
				this._RotateRight.Speed = this.Speed;
			}
			if (in_scriptName.Equals("Left", StringComparison.InvariantCultureIgnoreCase) && this._RotateLeft != null)
			{
				this._RotateLeft.enabled = true;
				this._RotateLeft.Speed = this.Speed;
			}
		}
	}
}
