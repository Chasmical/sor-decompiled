using System;
using Smooth;
using UnityEngine;
using UnityEngine.Networking;

public class SmoothSyncExamplePlayerController : NetworkBehaviour
{
	private Rigidbody rb;

	private Rigidbody2D rb2D;

	private SmoothSync smoothSync;

	public float transformMovementSpeed = 30f;

	public float rigidbodyMovementForce = 500f;

	public GameObject childObjectToControl;

	private static int kCmdCmdClearBuffer = -202596433;

	private static int kRpcRpcClearBuffer;

	private void Start()
	{
		this.rb = base.GetComponent<Rigidbody>();
		this.rb2D = base.GetComponent<Rigidbody2D>();
		this.smoothSync = base.GetComponent<SmoothSync>();
		if (this.smoothSync)
		{
			this.smoothSync.validateStateMethod = new SmoothSync.validateStateDelegate(SmoothSyncExamplePlayerController.validateStateOfPlayer);
		}
	}

	private void Update()
	{
		if (!base.hasAuthority)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			base.transform.position = base.transform.position + Vector3.right * 10f;
			this.smoothSync.teleport();
		}
		if (Input.GetKeyDown(KeyCode.F))
		{
			this.smoothSync.forceStateSendNextFixedUpdate();
		}
		if (Input.GetKeyDown(KeyCode.C))
		{
			this.CallCmdClearBuffer();
		}
		float num = this.transformMovementSpeed * Time.deltaTime;
		if (Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.Equals))
		{
			base.transform.localScale = base.transform.localScale + new Vector3(1f, 1f, 1f) * num * 0.2f;
		}
		if (Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.Minus))
		{
			base.transform.localScale = base.transform.localScale - new Vector3(1f, 1f, 1f) * num * 0.2f;
		}
		if (this.childObjectToControl)
		{
			if (Input.GetKey(KeyCode.RightShift) && Input.GetKey(KeyCode.Equals))
			{
				this.childObjectToControl.transform.localScale = this.childObjectToControl.transform.localScale + new Vector3(1f, 1f, 1f) * num * 0.2f;
			}
			if (Input.GetKey(KeyCode.RightShift) && Input.GetKey(KeyCode.Minus))
			{
				this.childObjectToControl.transform.localScale = this.childObjectToControl.transform.localScale - new Vector3(1f, 1f, 1f) * num * 0.2f;
			}
		}
		if (this.childObjectToControl)
		{
			if (Input.GetKey(KeyCode.S))
			{
				this.childObjectToControl.transform.position = this.childObjectToControl.transform.position + new Vector3(0f, -1.5f, -1f) * num;
			}
			if (Input.GetKey(KeyCode.W))
			{
				this.childObjectToControl.transform.position = this.childObjectToControl.transform.position + new Vector3(0f, 1.5f, 1f) * num;
			}
			if (Input.GetKey(KeyCode.A))
			{
				this.childObjectToControl.transform.position = this.childObjectToControl.transform.position + new Vector3(-1f, 0f, 0f) * num;
			}
			if (Input.GetKey(KeyCode.D))
			{
				this.childObjectToControl.transform.position = this.childObjectToControl.transform.position + new Vector3(1f, 0f, 0f) * num;
			}
		}
		if (this.rb)
		{
			if (Input.GetKeyDown(KeyCode.Alpha0))
			{
				this.rb.velocity = Vector3.zero;
				this.rb.angularVelocity = Vector3.zero;
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				this.rb.AddForce(new Vector3(0f, -1.5f, -1f) * this.rigidbodyMovementForce);
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				this.rb.AddForce(new Vector3(0f, 1.5f, 1f) * this.rigidbodyMovementForce);
			}
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				this.rb.AddForce(new Vector3(-1f, 0f, 0f) * this.rigidbodyMovementForce);
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				this.rb.AddForce(new Vector3(1f, 0f, 0f) * this.rigidbodyMovementForce);
			}
		}
		else if (this.rb2D)
		{
			if (Input.GetKeyDown(KeyCode.Alpha0))
			{
				this.rb2D.velocity = Vector3.zero;
				this.rb2D.angularVelocity = 0f;
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				this.rb2D.AddForce(new Vector3(0f, -1.5f, -1f) * this.rigidbodyMovementForce);
			}
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				this.rb2D.AddForce(new Vector3(0f, 1.5f, 1f) * this.rigidbodyMovementForce);
			}
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				this.rb2D.AddForce(new Vector3(-1f, 0f, 0f) * this.rigidbodyMovementForce);
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				this.rb2D.AddForce(new Vector3(1f, 0f, 0f) * this.rigidbodyMovementForce);
			}
		}
		else
		{
			if (Input.GetKey(KeyCode.DownArrow))
			{
				base.transform.position = base.transform.position + new Vector3(0f, -1.5f, -1f) * num;
			}
			if (Input.GetKey(KeyCode.UpArrow))
			{
				base.transform.position = base.transform.position + new Vector3(0f, 1.5f, 1f) * num;
			}
			if (Input.GetKey(KeyCode.LeftArrow))
			{
				base.transform.position = base.transform.position + new Vector3(-1f, 0f, 0f) * num;
			}
			if (Input.GetKey(KeyCode.RightArrow))
			{
				base.transform.position = base.transform.position + new Vector3(1f, 0f, 0f) * num;
			}
		}
	}

	public static bool validateStateOfPlayer(State latestReceivedState, State latestValidatedState)
	{
		return Vector3.Distance(latestReceivedState.position, latestValidatedState.position) <= 9000f || latestReceivedState.ownerTimestamp - latestValidatedState.receivedOnServerTimestamp >= 0.5f;
	}

	[Command]
	public void CmdClearBuffer()
	{
		this.CallRpcClearBuffer();
	}

	[ClientRpc]
	public void RpcClearBuffer()
	{
		this.smoothSync.clearBuffer();
	}

	private void UNetVersion()
	{
	}

	protected static void InvokeCmdCmdClearBuffer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdClearBuffer called on client.");
			return;
		}
		((SmoothSyncExamplePlayerController)obj).CmdClearBuffer();
	}

	public void CallCmdClearBuffer()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdClearBuffer called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdClearBuffer();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)SmoothSyncExamplePlayerController.kCmdCmdClearBuffer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		base.SendCommandInternal(networkWriter, 0, "CmdClearBuffer");
	}

	protected static void InvokeRpcRpcClearBuffer(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcClearBuffer called on server.");
			return;
		}
		((SmoothSyncExamplePlayerController)obj).RpcClearBuffer();
	}

	public void CallRpcClearBuffer()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcClearBuffer called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)SmoothSyncExamplePlayerController.kRpcRpcClearBuffer);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcClearBuffer");
	}

	static SmoothSyncExamplePlayerController()
	{
		NetworkBehaviour.RegisterCommandDelegate(typeof(SmoothSyncExamplePlayerController), SmoothSyncExamplePlayerController.kCmdCmdClearBuffer, new NetworkBehaviour.CmdDelegate(SmoothSyncExamplePlayerController.InvokeCmdCmdClearBuffer));
		SmoothSyncExamplePlayerController.kRpcRpcClearBuffer = -2001020391;
		NetworkBehaviour.RegisterRpcDelegate(typeof(SmoothSyncExamplePlayerController), SmoothSyncExamplePlayerController.kRpcRpcClearBuffer, new NetworkBehaviour.CmdDelegate(SmoothSyncExamplePlayerController.InvokeRpcRpcClearBuffer));
		NetworkCRC.RegisterBehaviour("SmoothSyncExamplePlayerController", 0);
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
