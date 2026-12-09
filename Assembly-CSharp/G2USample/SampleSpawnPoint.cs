using System;
using Google2u;
using UnityEngine;

namespace G2USample
{
	public class SampleSpawnPoint : MonoBehaviour
	{
		public GameObject MyAIObject;

		public AIManager MyAIManager;

		public void DoSpawn(SampleCharactersRow in_aiRow, SampleDialogMapRow in_dialogMapRow, SampleWeaponsRow in_weaponsRow, AIManager in_aiManager)
		{
			if (this.MyAIObject == null)
			{
				this.MyAIManager = in_aiManager;
				GameObject gameObject;
				if (in_aiRow._Prefab.Equals("mine_bot", StringComparison.InvariantCultureIgnoreCase))
				{
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(in_aiManager.pMineBot);
				}
				else
				{
					if (!in_aiRow._Prefab.Equals("buzzer_bot", StringComparison.InvariantCultureIgnoreCase))
					{
						return;
					}
					gameObject = global::UnityEngine.Object.Instantiate<GameObject>(in_aiManager.pBuzzBot);
				}
				BaseAIScript component = gameObject.GetComponent<BaseAIScript>();
				if (component == null)
				{
					return;
				}
				Vector3 vector = base.transform.position + in_aiRow._Offset;
				gameObject.transform.position = vector;
				gameObject.transform.localScale = new Vector3(in_aiRow._Scale, in_aiRow._Scale, in_aiRow._Scale);
				component.BotLevel = in_aiRow._Level;
				component.BotName = in_aiRow._Name;
				component.CanFly = in_aiRow._CanFly;
				component.Health = in_aiRow._Health;
				component.Speed = in_aiRow._Speed;
				component.MySpawnPoint = this;
				component.WeaponID = in_weaponsRow._Name;
				component.OnDamaged = in_dialogMapRow._OnDamaged.ToArray();
				component.OnDeath = in_dialogMapRow._OnDestroyed.ToArray();
				component.EnableAiScript(in_aiRow._Rotation);
				this.MyAIObject = gameObject;
			}
		}
	}
}
