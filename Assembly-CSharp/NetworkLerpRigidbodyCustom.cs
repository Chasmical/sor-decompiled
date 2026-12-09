using System;
using System.Runtime.InteropServices;
using Mirror;
using UnityEngine;

[AddComponentMenu("Network/Experimental/NetworkLerpRigidbodyCustom")]
[HelpURL("https://mirror-networking.gitbook.io/docs/components/network-lerp-rigidbody")]
public class NetworkLerpRigidbodyCustom : NetworkBehaviour
{
	[Header("Settings")]
	[SerializeField]
	internal Rigidbody2D target;

	[SerializeField]
	[Tooltip("How quickly current velocity approaches target velocity")]
	private float lerpVelocityAmount = 0.5f;

	[SerializeField]
	[Tooltip("How quickly current position approaches target position")]
	private float lerpPositionAmount = 0.5f;

	[SerializeField]
	[Tooltip("How quickly current velocity approaches target angular velocity")]
	private float lerpAngularVelocityAmount = 0.5f;

	[SerializeField]
	[Tooltip("How quickly current position approaches target rotation")]
	private float lerpRotationAmount = 0.5f;

	[SerializeField]
	[Tooltip("Set to true if moves come from owner client, set to false if moves always come from server")]
	public bool clientAuthority;

	private float nextSyncTime;

	private GameController gc;

	private Transform tr;

	[SyncVar]
	private Vector2 targetVelocity;

	[SyncVar]
	private float targetAngularVelocity;

	[SyncVar]
	private Vector2 targetPosition;

	[SyncVar]
	private float targetRotation;

	public bool setInitialPosition;

	private bool skipNext;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
	}

	private bool IgnoreSync
	{
		get
		{
			return base.isServer || this.ClientWithAuthority;
		}
	}

	private bool ClientWithAuthority
	{
		get
		{
			return this.clientAuthority && base.isOwned;
		}
	}

	private new void OnValidate()
	{
		if (this.target == null)
		{
			this.target = base.GetComponent<Rigidbody2D>();
		}
	}

	private void Update()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.SyncToClients();
		}
	}

	private void SyncToClients()
	{
		if (!Mathf.Approximately(this.target.velocity.x, this.targetVelocity.x) || !Mathf.Approximately(this.target.velocity.y, this.targetVelocity.y))
		{
			this.NetworktargetVelocity = this.target.velocity;
		}
		if (!Mathf.Approximately(this.target.position.x, this.targetPosition.x) || !Mathf.Approximately(this.target.position.y, this.targetPosition.y))
		{
			this.NetworktargetPosition = this.target.position;
		}
		if (!Mathf.Approximately(this.target.angularVelocity, this.targetAngularVelocity))
		{
			this.NetworktargetAngularVelocity = this.target.angularVelocity;
		}
		if (!Mathf.Approximately(this.target.rotation, this.targetRotation))
		{
			this.NetworktargetRotation = this.target.rotation;
		}
	}

	private void FixedUpdate()
	{
		if (this.IgnoreSync)
		{
			return;
		}
		if (!this.gc.serverPlayer && this.clientAuthority)
		{
			this.skipNext = false;
			return;
		}
		if (this.skipNext)
		{
			if (!(this.targetVelocity != Vector2.zero) && this.targetAngularVelocity == 0f)
			{
				return;
			}
			this.skipNext = false;
		}
		if (!this.setInitialPosition)
		{
			if (this.targetPosition == Vector2.zero)
			{
				return;
			}
			this.tr.position = this.targetPosition;
			this.tr.eulerAngles = new Vector3(0f, 0f, this.targetRotation);
			this.setInitialPosition = true;
		}
		if (!Mathf.Approximately(this.target.velocity.x, this.targetVelocity.x) || !Mathf.Approximately(this.target.velocity.y, this.targetVelocity.y))
		{
			this.target.velocity = Vector2.Lerp(this.target.velocity, this.targetVelocity, this.lerpVelocityAmount);
		}
		if (Vector2.Distance(this.targetPosition, this.target.position) > 5f)
		{
			this.target.position = this.targetPosition;
		}
		else if (!Mathf.Approximately(this.target.position.x, this.targetPosition.x) || !Mathf.Approximately(this.target.position.y, this.targetPosition.y))
		{
			this.target.position = Vector2.Lerp(this.target.position, this.targetPosition, this.lerpPositionAmount);
		}
		if (this.target.velocity != Vector2.zero)
		{
			this.NetworktargetPosition = this.targetPosition + this.target.velocity * Time.fixedDeltaTime;
		}
		if (!Mathf.Approximately(this.target.angularVelocity, this.targetAngularVelocity))
		{
			this.target.angularVelocity = Mathf.Lerp(this.target.angularVelocity, this.targetAngularVelocity, this.lerpAngularVelocityAmount);
		}
		if (Mathf.Abs(this.target.rotation - this.targetRotation) > 180f)
		{
			this.target.rotation = this.targetRotation;
		}
		else if (!Mathf.Approximately(this.target.rotation, this.targetRotation))
		{
			this.target.rotation = Mathf.Lerp(this.target.rotation, this.targetRotation, this.lerpRotationAmount);
		}
		if (this.target.angularVelocity != 0f)
		{
			this.NetworktargetRotation = this.targetRotation + this.target.angularVelocity * Time.fixedDeltaTime;
		}
		if (Mathf.Approximately(this.target.velocity.x, 0f) && Mathf.Approximately(this.target.velocity.y, 0f) && Mathf.Approximately(this.targetAngularVelocity, 0f))
		{
			this.skipNext = true;
		}
	}

	public override bool Weaved()
	{
		return true;
	}

	public Vector2 NetworktargetVelocity
	{
		get
		{
			return this.targetVelocity;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.targetVelocity, 1UL, null);
		}
	}

	public float NetworktargetAngularVelocity
	{
		get
		{
			return this.targetAngularVelocity;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<float>(value, ref this.targetAngularVelocity, 2UL, null);
		}
	}

	public Vector2 NetworktargetPosition
	{
		get
		{
			return this.targetPosition;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.targetPosition, 4UL, null);
		}
	}

	public float NetworktargetRotation
	{
		get
		{
			return this.targetRotation;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<float>(value, ref this.targetRotation, 8UL, null);
		}
	}

	public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
	{
		base.SerializeSyncVars(writer, forceAll);
		if (forceAll)
		{
			writer.WriteVector2(this.targetVelocity);
			writer.WriteFloat(this.targetAngularVelocity);
			writer.WriteVector2(this.targetPosition);
			writer.WriteFloat(this.targetRotation);
			return;
		}
		writer.WriteVarULong(this.syncVarDirtyBits);
		if ((this.syncVarDirtyBits & 1UL) != 0UL)
		{
			writer.WriteVector2(this.targetVelocity);
		}
		if ((this.syncVarDirtyBits & 2UL) != 0UL)
		{
			writer.WriteFloat(this.targetAngularVelocity);
		}
		if ((this.syncVarDirtyBits & 4UL) != 0UL)
		{
			writer.WriteVector2(this.targetPosition);
		}
		if ((this.syncVarDirtyBits & 8UL) != 0UL)
		{
			writer.WriteFloat(this.targetRotation);
		}
	}

	public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
	{
		base.DeserializeSyncVars(reader, initialState);
		if (initialState)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.targetVelocity, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<float>(ref this.targetAngularVelocity, null, reader.ReadFloat());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.targetPosition, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<float>(ref this.targetRotation, null, reader.ReadFloat());
			return;
		}
		long num = (long)reader.ReadVarULong();
		if ((num & 1L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.targetVelocity, null, reader.ReadVector2());
		}
		if ((num & 2L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<float>(ref this.targetAngularVelocity, null, reader.ReadFloat());
		}
		if ((num & 4L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.targetPosition, null, reader.ReadVector2());
		}
		if ((num & 8L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<float>(ref this.targetRotation, null, reader.ReadFloat());
		}
	}
}
