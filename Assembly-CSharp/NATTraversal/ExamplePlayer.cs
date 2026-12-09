using System;
using UnityEngine;
using UnityEngine.Networking;

namespace NATTraversal
{
	public class ExamplePlayer : NetworkBehaviour
	{
		private void Update()
		{
			if (!base.isLocalPlayer)
			{
				return;
			}
			Vector3 vector = Vector3.zero;
			if (Input.GetKey(KeyCode.UpArrow))
			{
				vector = Vector3.up;
			}
			else if (Input.GetKey(KeyCode.DownArrow))
			{
				vector = Vector3.down;
			}
			else if (Input.GetKey(KeyCode.LeftArrow))
			{
				vector = Vector3.left;
			}
			else if (Input.GetKey(KeyCode.RightArrow))
			{
				vector = Vector3.right;
			}
			base.transform.position += vector * Time.deltaTime * 5f;
		}

		private void UNetVersion()
		{
		}

		public override bool OnSerialize(NetworkWriter writer, bool forceAll)
		{
			bool flag;
			return flag;
		}

		public override void OnDeserialize(NetworkReader reader, bool initialState)
		{
		}
	}
}
