using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 1)]
public class ObjectMultUnreliable : NetworkBehaviour
{
	private GameController gc;

	private PlayfieldObject playfieldObject;

	private Agent agent;

	private ObjectReal objectReal;

	private Item item;

	public ObjectMultPlayfield objectMultPlayfield;

	public bool stopSendingPos;

	public float sendInterval;

	[SyncVar]
	public Vector2 multPos;

	[SerializeField]
	private float _posLerpRate = 15f;

	[SerializeField]
	private float _rotLerpRate = 15f;

	[SerializeField]
	private float _posThreshold = 0.05f;

	[SyncVar]
	private Vector2 _lastPosition;

	private static int kCmdCmdSendPosition = 2090361251;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.playfieldObject = base.GetComponent<PlayfieldObject>();
		this.agent = base.GetComponent<Agent>();
		this.objectReal = base.GetComponent<ObjectReal>();
		this.item = base.GetComponent<Item>();
		this.objectMultPlayfield = base.GetComponent<ObjectMultPlayfield>();
		this.sendInterval = 0.0625f;
	}

	private void Update()
	{
		if (this.gc.multiplayerMode && !this.objectMultPlayfield.usingNetworkTransform && !this.objectMultPlayfield.usingNetworkTransformMod)
		{
			if (this.agent.localPlayer || (this.gc.serverPlayer && this.agent.isPlayer == 0))
			{
				return;
			}
			if (this.objectMultPlayfield.justGotKnockedBackTimer <= 0f && !this.objectMultPlayfield.lerpingPosition)
			{
				this.InterpolatePosition();
			}
		}
	}

	private void FixedUpdate()
	{
		if (this.gc.multiplayerMode && !this.objectMultPlayfield.usingNetworkTransform && !this.objectMultPlayfield.usingNetworkTransformMod)
		{
			if ((this.agent.isPlayer != 0 && !this.agent.localPlayer) || (!this.gc.serverPlayer && this.agent.isPlayer == 0))
			{
				return;
			}
			if (this.IsPositionChanged())
			{
				this.CallCmdSendPosition(base.transform.position);
				this.Network_lastPosition = base.transform.position;
			}
		}
	}

	private void InterpolatePosition()
	{
		base.transform.position = Vector3.Lerp(base.transform.position, this._lastPosition, Time.deltaTime * this._posLerpRate);
	}

	[Command(channel = 1)]
	private void CmdSendPosition(Vector3 pos)
	{
		this.Network_lastPosition = pos;
	}

	private bool IsPositionChanged()
	{
		return Vector3.Distance(base.transform.position, this._lastPosition) > this._posThreshold;
	}

	public override float GetNetworkSendInterval()
	{
		return this.sendInterval;
	}

	private void UNetVersion()
	{
	}

	public Vector2 NetworkmultPos
	{
		get
		{
			return this.multPos;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.multPos, 1U);
		}
	}

	public Vector2 Network_lastPosition
	{
		get
		{
			return this._lastPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this._lastPosition, 2U);
		}
	}

	protected static void InvokeCmdCmdSendPosition(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendPosition called on client.");
			return;
		}
		((ObjectMultUnreliable)obj).CmdSendPosition(reader.ReadVector3());
	}

	public void CallCmdSendPosition(Vector3 pos)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("Command function CmdSendPosition called on server.");
			return;
		}
		if (base.isServer)
		{
			this.CmdSendPosition(pos);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)5));
		networkWriter.WritePackedUInt32((uint)ObjectMultUnreliable.kCmdCmdSendPosition);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(pos);
		base.SendCommandInternal(networkWriter, 1, "CmdSendPosition");
	}

	public override int GetNetworkChannel()
	{
		return 1;
	}

	static ObjectMultUnreliable()
	{
		NetworkBehaviour.RegisterCommandDelegate(typeof(ObjectMultUnreliable), ObjectMultUnreliable.kCmdCmdSendPosition, new NetworkBehaviour.CmdDelegate(ObjectMultUnreliable.InvokeCmdCmdSendPosition));
		NetworkCRC.RegisterBehaviour("ObjectMultUnreliable", 1);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		if (forceAll)
		{
			writer.Write(this.multPos);
			writer.Write(this._lastPosition);
			return true;
		}
		bool flag = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this.multPos);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag = true;
			}
			writer.Write(this._lastPosition);
		}
		if (!flag)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			this.multPos = reader.ReadVector2();
			this._lastPosition = reader.ReadVector2();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.multPos = reader.ReadVector2();
		}
		if ((num & 2) != 0)
		{
			this._lastPosition = reader.ReadVector2();
		}
	}

	public override void PreStartClient()
	{
	}
}
