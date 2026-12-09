using System;
using System.Runtime.InteropServices;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;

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
				this.CmdSendPosition(base.transform.position);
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
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVector3(pos);
		base.SendCommandInternal("System.Void ObjectMultUnreliable::CmdSendPosition(UnityEngine.Vector3)", -610688565, networkWriterPooled, 1, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	private bool IsPositionChanged()
	{
		return Vector3.Distance(base.transform.position, this._lastPosition) > this._posThreshold;
	}

	public override bool Weaved()
	{
		return true;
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
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.multPos, 1UL, null);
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
			base.GeneratedSyncVarSetter<Vector2>(value, ref this._lastPosition, 2UL, null);
		}
	}

	protected void UserCode_CmdSendPosition__Vector3(Vector3 pos)
	{
		this.Network_lastPosition = pos;
	}

	protected static void InvokeUserCode_CmdSendPosition__Vector3(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("Command CmdSendPosition called on client.");
			return;
		}
		((ObjectMultUnreliable)obj).UserCode_CmdSendPosition__Vector3(reader.ReadVector3());
	}

	static ObjectMultUnreliable()
	{
		RemoteProcedureCalls.RegisterCommand(typeof(ObjectMultUnreliable), "System.Void ObjectMultUnreliable::CmdSendPosition(UnityEngine.Vector3)", new RemoteCallDelegate(ObjectMultUnreliable.InvokeUserCode_CmdSendPosition__Vector3), true);
	}

	public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
	{
		base.SerializeSyncVars(writer, forceAll);
		if (forceAll)
		{
			writer.WriteVector2(this.multPos);
			writer.WriteVector2(this._lastPosition);
			return;
		}
		writer.WriteVarULong(this.syncVarDirtyBits);
		if ((this.syncVarDirtyBits & 1UL) != 0UL)
		{
			writer.WriteVector2(this.multPos);
		}
		if ((this.syncVarDirtyBits & 2UL) != 0UL)
		{
			writer.WriteVector2(this._lastPosition);
		}
	}

	public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
	{
		base.DeserializeSyncVars(reader, initialState);
		if (initialState)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.multPos, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this._lastPosition, null, reader.ReadVector2());
			return;
		}
		long num = (long)reader.ReadVarULong();
		if ((num & 1L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.multPos, null, reader.ReadVector2());
		}
		if ((num & 2L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this._lastPosition, null, reader.ReadVector2());
		}
	}
}
