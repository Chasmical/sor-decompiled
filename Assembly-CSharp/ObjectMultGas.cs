using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class ObjectMultGas : ObjectMultPlayfield
{
	[SyncVar]
	public bool destroying;

	[SyncVar]
	public Vector3 gasParticlesPosition;

	[SyncVar]
	public string gasEffect;

	[SyncVar]
	public bool particlesFading;

	[SyncVar]
	public ulong intsPack;

	[SyncVar]
	public ulong intsPack5;

	[SyncVar]
	public uint boolsPack2;

	[SyncVar]
	public string objectName;

	[SyncVar]
	public string startingChunkRealDescription;

	[SyncVar]
	public Vector2 startingPosition;

	public bool _functional;

	public bool _hackable;

	public bool _interactable;

	public bool _someoneInteracting;

	public bool _noHighlighting;

	public int _questNum;

	public int _startingChunk;

	public int _startingSector;

	public int _hazardDamage;

	public bool functional
	{
		get
		{
			this._functional = (this.boolsPack2 & 1U) > 0U;
			return (this.boolsPack2 & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967294U) | Convert.ToUInt32(value));
			this._functional = value;
		}
	}

	public bool hackable
	{
		get
		{
			this._hackable = ((this.boolsPack2 >> 1) & 1U) > 0U;
			return ((this.boolsPack2 >> 1) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967293U) | (Convert.ToUInt32(value) << 1));
			this._hackable = value;
		}
	}

	public bool interactable
	{
		get
		{
			this._interactable = ((this.boolsPack2 >> 2) & 1U) > 0U;
			return ((this.boolsPack2 >> 2) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967291U) | (Convert.ToUInt32(value) << 2));
			this._interactable = value;
		}
	}

	public bool someoneInteracting
	{
		get
		{
			this._someoneInteracting = ((this.boolsPack2 >> 3) & 1U) > 0U;
			return ((this.boolsPack2 >> 3) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967287U) | (Convert.ToUInt32(value) << 3));
			this._someoneInteracting = value;
		}
	}

	public bool noHighlighting
	{
		get
		{
			this._noHighlighting = ((this.boolsPack2 >> 4) & 1U) > 0U;
			return ((this.boolsPack2 >> 4) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967279U) | (Convert.ToUInt32(value) << 4));
			this._noHighlighting = value;
		}
	}

	public int questNum
	{
		get
		{
			this._questNum = (int)(this.intsPack5 & 255UL);
			return (int)(this.intsPack5 & 255UL);
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744073709551360UL) | (ulong)((long)value);
			this._questNum = value;
		}
	}

	public int startingChunk
	{
		get
		{
			this._startingChunk = (int)((this.intsPack5 >> 8) & 255UL);
			return (int)((this.intsPack5 >> 8) & 255UL);
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._startingChunk = value;
		}
	}

	public int startingSector
	{
		get
		{
			this._startingSector = (int)((this.intsPack5 >> 16) & 255UL);
			return (int)(this.intsPack5 >> 16) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._startingSector = value;
		}
	}

	public int hazardDamage
	{
		get
		{
			this._hazardDamage = (int)((this.intsPack5 >> 24) & 255UL);
			return (int)(this.intsPack5 >> 24) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._hazardDamage = value;
		}
	}

	private void UNetVersion()
	{
	}

	public bool Networkdestroying
	{
		get
		{
			return this.destroying;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.destroying, 1U);
		}
	}

	public Vector3 NetworkgasParticlesPosition
	{
		get
		{
			return this.gasParticlesPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector3>(value, ref this.gasParticlesPosition, 2U);
		}
	}

	public string NetworkgasEffect
	{
		get
		{
			return this.gasEffect;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.gasEffect, 4U);
		}
	}

	public bool NetworkparticlesFading
	{
		get
		{
			return this.particlesFading;
		}
		[param: In]
		set
		{
			base.SetSyncVar<bool>(value, ref this.particlesFading, 8U);
		}
	}

	public ulong NetworkintsPack
	{
		get
		{
			return this.intsPack;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack, 16U);
		}
	}

	public ulong NetworkintsPack5
	{
		get
		{
			return this.intsPack5;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack5, 32U);
		}
	}

	public uint NetworkboolsPack2
	{
		get
		{
			return this.boolsPack2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<uint>(value, ref this.boolsPack2, 64U);
		}
	}

	public string NetworkobjectName
	{
		get
		{
			return this.objectName;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.objectName, 128U);
		}
	}

	public string NetworkstartingChunkRealDescription
	{
		get
		{
			return this.startingChunkRealDescription;
		}
		[param: In]
		set
		{
			base.SetSyncVar<string>(value, ref this.startingChunkRealDescription, 256U);
		}
	}

	public Vector2 NetworkstartingPosition
	{
		get
		{
			return this.startingPosition;
		}
		[param: In]
		set
		{
			base.SetSyncVar<Vector2>(value, ref this.startingPosition, 512U);
		}
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.destroying);
			writer.Write(this.gasParticlesPosition);
			writer.Write(this.gasEffect);
			writer.Write(this.particlesFading);
			writer.WritePackedUInt64(this.intsPack);
			writer.WritePackedUInt64(this.intsPack5);
			writer.WritePackedUInt32(this.boolsPack2);
			writer.Write(this.objectName);
			writer.Write(this.startingChunkRealDescription);
			writer.Write(this.startingPosition);
			return true;
		}
		bool flag2 = false;
		if ((base.syncVarDirtyBits & 1U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.destroying);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.gasParticlesPosition);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.gasEffect);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.particlesFading);
		}
		if ((base.syncVarDirtyBits & 16U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack);
		}
		if ((base.syncVarDirtyBits & 32U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt64(this.intsPack5);
		}
		if ((base.syncVarDirtyBits & 64U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32(this.boolsPack2);
		}
		if ((base.syncVarDirtyBits & 128U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectName);
		}
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingChunkRealDescription);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingPosition);
		}
		if (!flag2)
		{
			writer.WritePackedUInt32(base.syncVarDirtyBits);
		}
		return flag2 || flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
		if (initialState)
		{
			this.destroying = reader.ReadBoolean();
			this.gasParticlesPosition = reader.ReadVector3();
			this.gasEffect = reader.ReadString();
			this.particlesFading = reader.ReadBoolean();
			this.intsPack = reader.ReadPackedUInt64();
			this.intsPack5 = reader.ReadPackedUInt64();
			this.boolsPack2 = reader.ReadPackedUInt32();
			this.objectName = reader.ReadString();
			this.startingChunkRealDescription = reader.ReadString();
			this.startingPosition = reader.ReadVector2();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.destroying = reader.ReadBoolean();
		}
		if ((num & 2) != 0)
		{
			this.gasParticlesPosition = reader.ReadVector3();
		}
		if ((num & 4) != 0)
		{
			this.gasEffect = reader.ReadString();
		}
		if ((num & 8) != 0)
		{
			this.particlesFading = reader.ReadBoolean();
		}
		if ((num & 16) != 0)
		{
			this.intsPack = reader.ReadPackedUInt64();
		}
		if ((num & 32) != 0)
		{
			this.intsPack5 = reader.ReadPackedUInt64();
		}
		if ((num & 64) != 0)
		{
			this.boolsPack2 = reader.ReadPackedUInt32();
		}
		if ((num & 128) != 0)
		{
			this.objectName = reader.ReadString();
		}
		if ((num & 256) != 0)
		{
			this.startingChunkRealDescription = reader.ReadString();
		}
		if ((num & 512) != 0)
		{
			this.startingPosition = reader.ReadVector2();
		}
	}

	public override void PreStartClient()
	{
		base.PreStartClient();
	}
}
