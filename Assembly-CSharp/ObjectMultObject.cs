using System;
using System.Runtime.InteropServices;
using Mirror;
using Mirror.RemoteCalls;
using UnityEngine;

public class ObjectMultObject : ObjectMultPlayfield
{
	[SyncVar]
	public float objectFloat1;

	[SyncVar]
	public float objectFloat2;

	[SyncVar]
	public string objectString1;

	[SyncVar]
	public string objectString2;

	[SyncVar]
	public ulong intsPack;

	[SyncVar]
	public ulong intsPack5;

	[SyncVar]
	public ulong intsPack6;

	[SyncVar]
	public uint boolsPack2;

	[SyncVar]
	public string objectName;

	[SyncVar]
	public string startingChunkRealDescription;

	[SyncVar]
	public Vector2 startingPosition;

	[SyncVar]
	public string chestItem1;

	[SyncVar]
	public string chestItem2;

	[SyncVar]
	public string chestItem3;

	[SyncVar]
	public Vector2 startingBoxColliderSize;

	[SyncVar]
	public Vector2 startingBoxColliderOffset;

	[SyncVar]
	public Vector2 startingSpriteBoxColliderSize;

	[SyncVar]
	public Vector2 startingSpriteBoxColliderOffset;

	[SyncVar]
	public Vector2 startingObjectSpritePosition;

	[SyncVar]
	public float damageTotal;

	[SyncVar]
	public uint objectAgentID;

	[SyncVar]
	public string startingObjectSprite;

	[SyncVar]
	public uint trapSwitch;

	[SyncVar]
	public uint networkInstanceId2;

	[SyncVar]
	public uint networkInstanceId3;

	[SyncVar]
	public Color color1;

	[SyncVar]
	public uint networkInstanceId1;

	[SyncVar]
	public Vector2 vector2_1;

	[SyncVar]
	public Vector2 vector2_2;

	[SyncVar]
	public Vector2 vector2_3;

	[SyncVar]
	public Vector2 vector2_4;

	public bool _functional;

	public bool _hackable;

	public bool _interactable;

	public bool _someoneInteracting;

	public bool _noHighlighting;

	public int _questNum;

	public int _startingChunk;

	public int _startingSector;

	public int _hazardDamage;

	public bool _bool5;

	public bool _usedObject;

	public bool _questChest;

	public bool _noLight;

	public bool _fireProof;

	public bool _damageAccumulates;

	public bool _hasParticleEffect;

	public bool _onFire;

	public bool _destroyed;

	public bool _cantMakeFollowersAttack;

	public bool _bool1;

	public bool _bool2;

	public bool _bool3;

	public bool _bool4;

	public bool _shiftedS;

	public int _damageThreshold;

	public int _prisonObject;

	public int _owner;

	public int _direction;

	public int _objectInt1;

	public int _objectInt2;

	public int _objectInt3;

	public int _objectInt4;

	public int _objectInt5;

	public int _objectInt6;

	public int _objectInt7;

	public int _objectInt8;

	public new void RevertAllVars()
	{
		this.ora.hasParticleEffect = false;
		this.ora.onFire = false;
		this.ora.NetworkchestItem1 = "";
		this.ora.NetworkchestItem2 = "";
		this.ora.NetworkchestItem3 = "";
	}

	[ClientRpc]
	public void RpcDestroyLightReal()
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		this.SendRPCInternal("System.Void ObjectMultObject::RpcDestroyLightReal()", -1898592852, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void PlayObjectSpriteEffect(string effectType)
	{
		int num = 0;
		if (effectType == "FlashingRepeatedly")
		{
			num = 0;
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.RpcPlayObjectSpriteEffect(num);
		}
	}

	[ClientRpc]
	public void RpcPlayObjectSpriteEffect(int effectNum)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteVarInt(effectNum);
		this.SendRPCInternal("System.Void ObjectMultObject::RpcPlayObjectSpriteEffect(System.Int32)", -1336791290, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void SetObjectSprite(string newSprite)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.loadComplete)
		{
			this.RpcSetObjectSprite(newSprite);
		}
	}

	[ClientRpc]
	public void RpcSetObjectSprite(string newSprite)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteString(newSprite);
		this.SendRPCInternal("System.Void ObjectMultObject::RpcSetObjectSprite(System.String)", 713840776, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void AddAttachmentImage(string newSprite, Vector3 pos)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.RpcAddAttachmentImage(newSprite, pos);
		}
	}

	[ClientRpc]
	public void RpcAddAttachmentImage(string newSprite, Vector3 pos)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteString(newSprite);
		networkWriterPooled.WriteVector3(pos);
		this.SendRPCInternal("System.Void ObjectMultObject::RpcAddAttachmentImage(System.String,UnityEngine.Vector3)", 1850863666, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public void RemoveAttachmentImage()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.RpcRemoveAttachmentImage();
		}
	}

	[ClientRpc]
	public void RpcRemoveAttachmentImage()
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		this.SendRPCInternal("System.Void ObjectMultObject::RpcRemoveAttachmentImage()", -2113616674, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	[ClientRpc]
	public void RpcSayDialogueObject(string type, bool importantText)
	{
		NetworkWriterPooled networkWriterPooled = NetworkWriterPool.Get();
		networkWriterPooled.WriteString(type);
		networkWriterPooled.WriteBool(importantText);
		this.SendRPCInternal("System.Void ObjectMultObject::RpcSayDialogueObject(System.String,System.Boolean)", 1990843227, networkWriterPooled, 0, true);
		NetworkWriterPool.Return(networkWriterPooled);
	}

	public int convertDirectionToInt(string myType)
	{
		uint num = <PrivateImplementationDetails>.ComputeStringHash(myType);
		if (num <= 1778557231U)
		{
			if (num <= 937851900U)
			{
				if (num != 702965234U)
				{
					if (num == 937851900U)
					{
						if (myType == "NE")
						{
							return 5;
						}
					}
				}
				else if (myType == "NW")
				{
					return 6;
				}
			}
			else if (num != 1543670565U)
			{
				if (num == 1778557231U)
				{
					if (myType == "SW")
					{
						return 8;
					}
				}
			}
			else if (myType == "SE")
			{
				return 7;
			}
		}
		else if (num <= 3222007936U)
		{
			if (num != 2166136261U)
			{
				if (num == 3222007936U)
				{
					if (myType == "E")
					{
						return 3;
					}
				}
			}
			else if (myType != null)
			{
				if (myType.Length == 0)
				{
					return 0;
				}
			}
		}
		else if (num != 3406561745U)
		{
			if (num != 3524005078U)
			{
				if (num == 3591115554U)
				{
					if (myType == "S")
					{
						return 2;
					}
				}
			}
			else if (myType == "W")
			{
				return 4;
			}
		}
		else if (myType == "N")
		{
			return 1;
		}
		return 0;
	}

	public string convertIntToDirection(int myType)
	{
		switch (myType)
		{
		case 0:
			return "";
		case 1:
			return "N";
		case 2:
			return "S";
		case 3:
			return "E";
		case 4:
			return "W";
		case 5:
			return "NE";
		case 6:
			return "NW";
		case 7:
			return "SE";
		case 8:
			return "SW";
		default:
			return "";
		}
	}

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

	public bool bool5
	{
		get
		{
			this._bool5 = ((this.boolsPack2 >> 5) & 1U) > 0U;
			return ((this.boolsPack2 >> 5) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967263U) | (Convert.ToUInt32(value) << 5));
			this._bool5 = value;
		}
	}

	public bool usedObject
	{
		get
		{
			this._usedObject = ((this.boolsPack2 >> 6) & 1U) > 0U;
			return ((this.boolsPack2 >> 6) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967231U) | (Convert.ToUInt32(value) << 6));
			this._usedObject = value;
		}
	}

	public bool questChest
	{
		get
		{
			this._questChest = ((this.boolsPack2 >> 7) & 1U) > 0U;
			return ((this.boolsPack2 >> 7) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967167U) | (Convert.ToUInt32(value) << 7));
			this._questChest = value;
		}
	}

	public bool noLight
	{
		get
		{
			this._noLight = ((this.boolsPack2 >> 8) & 1U) > 0U;
			return ((this.boolsPack2 >> 8) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294967039U) | (Convert.ToUInt32(value) << 8));
			this._noLight = value;
		}
	}

	public bool fireProof
	{
		get
		{
			this._fireProof = ((this.boolsPack2 >> 9) & 1U) > 0U;
			return ((this.boolsPack2 >> 9) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294966783U) | (Convert.ToUInt32(value) << 9));
			this._fireProof = value;
		}
	}

	public bool damageAccumulates
	{
		get
		{
			this._damageAccumulates = ((this.boolsPack2 >> 10) & 1U) > 0U;
			return ((this.boolsPack2 >> 10) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294966271U) | (Convert.ToUInt32(value) << 10));
			this._damageAccumulates = value;
		}
	}

	public bool hasParticleEffect
	{
		get
		{
			this._hasParticleEffect = ((this.boolsPack2 >> 11) & 1U) > 0U;
			return ((this.boolsPack2 >> 11) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294965247U) | (Convert.ToUInt32(value) << 11));
			this._hasParticleEffect = value;
		}
	}

	public bool onFire
	{
		get
		{
			this._onFire = ((this.boolsPack2 >> 12) & 1U) > 0U;
			return ((this.boolsPack2 >> 12) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294963199U) | (Convert.ToUInt32(value) << 12));
			this._onFire = value;
		}
	}

	public bool destroyed
	{
		get
		{
			this._destroyed = ((this.boolsPack2 >> 13) & 1U) > 0U;
			return ((this.boolsPack2 >> 13) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294959103U) | (Convert.ToUInt32(value) << 13));
			this._destroyed = value;
		}
	}

	public bool cantMakeFollowersAttack
	{
		get
		{
			this._cantMakeFollowersAttack = ((this.boolsPack2 >> 14) & 1U) > 0U;
			return ((this.boolsPack2 >> 14) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294950911U) | (Convert.ToUInt32(value) << 14));
			this._cantMakeFollowersAttack = value;
		}
	}

	public bool bool1
	{
		get
		{
			this._bool1 = ((this.boolsPack2 >> 15) & 1U) > 0U;
			return ((this.boolsPack2 >> 15) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294934527U) | (Convert.ToUInt32(value) << 15));
			this._bool1 = value;
		}
	}

	public bool bool2
	{
		get
		{
			this._bool2 = ((this.boolsPack2 >> 16) & 1U) > 0U;
			return ((this.boolsPack2 >> 16) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294901759U) | (Convert.ToUInt32(value) << 16));
			this._bool2 = value;
		}
	}

	public bool bool3
	{
		get
		{
			this._bool3 = ((this.boolsPack2 >> 17) & 1U) > 0U;
			return ((this.boolsPack2 >> 17) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294836223U) | (Convert.ToUInt32(value) << 17));
			this._bool3 = value;
		}
	}

	public bool bool4
	{
		get
		{
			this._bool4 = ((this.boolsPack2 >> 18) & 1U) > 0U;
			return ((this.boolsPack2 >> 18) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294705151U) | (Convert.ToUInt32(value) << 18));
			this._bool4 = value;
		}
	}

	public bool shiftedS
	{
		get
		{
			this._shiftedS = ((this.boolsPack2 >> 19) & 1U) > 0U;
			return ((this.boolsPack2 >> 19) & 1U) > 0U;
		}
		set
		{
			this.NetworkboolsPack2 = Convert.ToUInt32((this.boolsPack2 & 4294443007U) | (Convert.ToUInt32(value) << 19));
			this._shiftedS = value;
		}
	}

	public int damageThreshold
	{
		get
		{
			this._damageThreshold = (int)((this.intsPack5 >> 32) & 255UL);
			return (int)(this.intsPack5 >> 32) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._damageThreshold = value;
		}
	}

	public int prisonObject
	{
		get
		{
			this._prisonObject = (int)((this.intsPack5 >> 40) & 255UL);
			return (int)(this.intsPack5 >> 40) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._prisonObject = value;
		}
	}

	public int owner
	{
		get
		{
			this._owner = (int)((this.intsPack5 >> 48) & 255UL);
			return (int)(this.intsPack5 >> 48) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._owner = value;
		}
	}

	public int direction
	{
		get
		{
			this._direction = (int)((this.intsPack5 >> 56) & 255UL);
			return (int)(this.intsPack5 >> 56) & 255;
		}
		set
		{
			this.NetworkintsPack5 = (this.intsPack5 & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._direction = value;
		}
	}

	public int objectInt1
	{
		get
		{
			this._objectInt1 = (int)(this.intsPack6 & 255UL);
			return (int)(this.intsPack6 & 255UL);
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 18446744073709551360UL) | (ulong)((long)value);
			this._objectInt1 = value;
		}
	}

	public int objectInt2
	{
		get
		{
			this._objectInt2 = (int)((this.intsPack6 >> 8) & 255UL);
			return (int)((this.intsPack6 >> 8) & 255UL);
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 18446744073709486335UL) | (ulong)((ulong)((long)value) << 8);
			this._objectInt2 = value;
		}
	}

	public int objectInt3
	{
		get
		{
			this._objectInt3 = (int)((this.intsPack6 >> 16) & 255UL);
			return (int)(this.intsPack6 >> 16) & 255;
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 18446744073692839935UL) | (ulong)((ulong)((long)value) << 16);
			this._objectInt3 = value;
		}
	}

	public int objectInt4
	{
		get
		{
			this._objectInt4 = (int)((this.intsPack6 >> 24) & 255UL);
			return (int)(this.intsPack6 >> 24) & 255;
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 18446744069431361535UL) | (ulong)((ulong)((long)value) << 24);
			this._objectInt4 = value;
		}
	}

	public int objectInt5
	{
		get
		{
			this._objectInt5 = (int)((this.intsPack6 >> 32) & 255UL);
			return (int)(this.intsPack6 >> 32) & 255;
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 18446742978492891135UL) | (ulong)((ulong)((long)value) << 32);
			this._objectInt5 = value;
		}
	}

	public int objectInt6
	{
		get
		{
			this._objectInt6 = (int)((this.intsPack6 >> 40) & 255UL);
			return (int)(this.intsPack6 >> 40) & 255;
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 18446463698244468735UL) | (ulong)((ulong)((long)value) << 40);
			this._objectInt6 = value;
		}
	}

	public int objectInt7
	{
		get
		{
			this._objectInt7 = (int)((this.intsPack6 >> 48) & 255UL);
			return (int)(this.intsPack6 >> 48) & 255;
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 18374967954648334335UL) | (ulong)((ulong)((long)value) << 48);
			this._objectInt7 = value;
		}
	}

	public int objectInt8
	{
		get
		{
			this._objectInt8 = (int)((this.intsPack6 >> 56) & 255UL);
			return (int)(this.intsPack6 >> 56) & 255;
		}
		set
		{
			this.NetworkintsPack6 = (this.intsPack6 & 72057594037927935UL) | (ulong)((ulong)((long)value) << 56);
			this._objectInt8 = value;
		}
	}

	public override bool Weaved()
	{
		return true;
	}

	public float NetworkobjectFloat1
	{
		get
		{
			return this.objectFloat1;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<float>(value, ref this.objectFloat1, 1UL, null);
		}
	}

	public float NetworkobjectFloat2
	{
		get
		{
			return this.objectFloat2;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<float>(value, ref this.objectFloat2, 2UL, null);
		}
	}

	public string NetworkobjectString1
	{
		get
		{
			return this.objectString1;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.objectString1, 4UL, null);
		}
	}

	public string NetworkobjectString2
	{
		get
		{
			return this.objectString2;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.objectString2, 8UL, null);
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
			base.GeneratedSyncVarSetter<ulong>(value, ref this.intsPack, 16UL, null);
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
			base.GeneratedSyncVarSetter<ulong>(value, ref this.intsPack5, 32UL, null);
		}
	}

	public ulong NetworkintsPack6
	{
		get
		{
			return this.intsPack6;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<ulong>(value, ref this.intsPack6, 64UL, null);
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
			base.GeneratedSyncVarSetter<uint>(value, ref this.boolsPack2, 128UL, null);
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
			base.GeneratedSyncVarSetter<string>(value, ref this.objectName, 256UL, null);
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
			base.GeneratedSyncVarSetter<string>(value, ref this.startingChunkRealDescription, 512UL, null);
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
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingPosition, 1024UL, null);
		}
	}

	public string NetworkchestItem1
	{
		get
		{
			return this.chestItem1;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.chestItem1, 2048UL, null);
		}
	}

	public string NetworkchestItem2
	{
		get
		{
			return this.chestItem2;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.chestItem2, 4096UL, null);
		}
	}

	public string NetworkchestItem3
	{
		get
		{
			return this.chestItem3;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.chestItem3, 8192UL, null);
		}
	}

	public Vector2 NetworkstartingBoxColliderSize
	{
		get
		{
			return this.startingBoxColliderSize;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingBoxColliderSize, 16384UL, null);
		}
	}

	public Vector2 NetworkstartingBoxColliderOffset
	{
		get
		{
			return this.startingBoxColliderOffset;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingBoxColliderOffset, 32768UL, null);
		}
	}

	public Vector2 NetworkstartingSpriteBoxColliderSize
	{
		get
		{
			return this.startingSpriteBoxColliderSize;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingSpriteBoxColliderSize, 65536UL, null);
		}
	}

	public Vector2 NetworkstartingSpriteBoxColliderOffset
	{
		get
		{
			return this.startingSpriteBoxColliderOffset;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingSpriteBoxColliderOffset, 131072UL, null);
		}
	}

	public Vector2 NetworkstartingObjectSpritePosition
	{
		get
		{
			return this.startingObjectSpritePosition;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.startingObjectSpritePosition, 262144UL, null);
		}
	}

	public float NetworkdamageTotal
	{
		get
		{
			return this.damageTotal;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<float>(value, ref this.damageTotal, 524288UL, null);
		}
	}

	public uint NetworkobjectAgentID
	{
		get
		{
			return this.objectAgentID;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.objectAgentID, 1048576UL, null);
		}
	}

	public string NetworkstartingObjectSprite
	{
		get
		{
			return this.startingObjectSprite;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<string>(value, ref this.startingObjectSprite, 2097152UL, null);
		}
	}

	public uint NetworktrapSwitch
	{
		get
		{
			return this.trapSwitch;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.trapSwitch, 4194304UL, null);
		}
	}

	public uint NetworknetworkInstanceId2
	{
		get
		{
			return this.networkInstanceId2;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.networkInstanceId2, 8388608UL, null);
		}
	}

	public uint NetworknetworkInstanceId3
	{
		get
		{
			return this.networkInstanceId3;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.networkInstanceId3, 16777216UL, null);
		}
	}

	public Color Networkcolor1
	{
		get
		{
			return this.color1;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Color>(value, ref this.color1, 33554432UL, null);
		}
	}

	public uint NetworknetworkInstanceId1
	{
		get
		{
			return this.networkInstanceId1;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<uint>(value, ref this.networkInstanceId1, 67108864UL, null);
		}
	}

	public Vector2 Networkvector2_1
	{
		get
		{
			return this.vector2_1;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.vector2_1, 134217728UL, null);
		}
	}

	public Vector2 Networkvector2_2
	{
		get
		{
			return this.vector2_2;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.vector2_2, 268435456UL, null);
		}
	}

	public Vector2 Networkvector2_3
	{
		get
		{
			return this.vector2_3;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.vector2_3, 536870912UL, null);
		}
	}

	public Vector2 Networkvector2_4
	{
		get
		{
			return this.vector2_4;
		}
		[param: In]
		set
		{
			base.GeneratedSyncVarSetter<Vector2>(value, ref this.vector2_4, 1073741824UL, null);
		}
	}

	protected void UserCode_RpcDestroyLightReal()
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.DestroyLightReal();
		}
	}

	protected static void InvokeUserCode_RpcDestroyLightReal(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyLightReal called on server.");
			return;
		}
		((ObjectMultObject)obj).UserCode_RpcDestroyLightReal();
	}

	protected void UserCode_RpcPlayObjectSpriteEffect__Int32(int effectNum)
	{
		bool flag = false;
		string text = "";
		if (effectNum == 0)
		{
			text = "FlashingRepeatedly";
		}
		if (!this.gc.serverPlayer && !flag && this.objectReal != null)
		{
			this.objectReal.PlayObjectSpriteEffect(text);
		}
	}

	protected static void InvokeUserCode_RpcPlayObjectSpriteEffect__Int32(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayObjectSpriteEffect called on server.");
			return;
		}
		((ObjectMultObject)obj).UserCode_RpcPlayObjectSpriteEffect__Int32(reader.ReadVarInt());
	}

	protected void UserCode_RpcSetObjectSprite__String(string newSprite)
	{
		if (!this.gc.serverPlayer && this.objectReal != null && this.objectReal.objectName != "Counter")
		{
			this.objectReal.SetObjectSprite(newSprite);
		}
	}

	protected static void InvokeUserCode_RpcSetObjectSprite__String(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetObjectSprite called on server.");
			return;
		}
		((ObjectMultObject)obj).UserCode_RpcSetObjectSprite__String(reader.ReadString());
	}

	protected void UserCode_RpcAddAttachmentImage__String__Vector3(string newSprite, Vector3 pos)
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.AddAttachmentImage(newSprite, pos);
		}
	}

	protected static void InvokeUserCode_RpcAddAttachmentImage__String__Vector3(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddAttachmentImage called on server.");
			return;
		}
		((ObjectMultObject)obj).UserCode_RpcAddAttachmentImage__String__Vector3(reader.ReadString(), reader.ReadVector3());
	}

	protected void UserCode_RpcRemoveAttachmentImage()
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.RemoveAttachmentImage();
		}
	}

	protected static void InvokeUserCode_RpcRemoveAttachmentImage(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRemoveAttachmentImage called on server.");
			return;
		}
		((ObjectMultObject)obj).UserCode_RpcRemoveAttachmentImage();
	}

	protected void UserCode_RpcSayDialogueObject__String__Boolean(string type, bool importantText)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnTalkText(this.objectReal, this.gc.nameDB.GetName(type, "Dialogue"), importantText);
		}
	}

	protected static void InvokeUserCode_RpcSayDialogueObject__String__Boolean(NetworkBehaviour obj, NetworkReader reader, NetworkConnectionToClient senderConnection)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSayDialogueObject called on server.");
			return;
		}
		((ObjectMultObject)obj).UserCode_RpcSayDialogueObject__String__Boolean(reader.ReadString(), reader.ReadBool());
	}

	static ObjectMultObject()
	{
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultObject), "System.Void ObjectMultObject::RpcDestroyLightReal()", new RemoteCallDelegate(ObjectMultObject.InvokeUserCode_RpcDestroyLightReal));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultObject), "System.Void ObjectMultObject::RpcPlayObjectSpriteEffect(System.Int32)", new RemoteCallDelegate(ObjectMultObject.InvokeUserCode_RpcPlayObjectSpriteEffect__Int32));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultObject), "System.Void ObjectMultObject::RpcSetObjectSprite(System.String)", new RemoteCallDelegate(ObjectMultObject.InvokeUserCode_RpcSetObjectSprite__String));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultObject), "System.Void ObjectMultObject::RpcAddAttachmentImage(System.String,UnityEngine.Vector3)", new RemoteCallDelegate(ObjectMultObject.InvokeUserCode_RpcAddAttachmentImage__String__Vector3));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultObject), "System.Void ObjectMultObject::RpcRemoveAttachmentImage()", new RemoteCallDelegate(ObjectMultObject.InvokeUserCode_RpcRemoveAttachmentImage));
		RemoteProcedureCalls.RegisterRpc(typeof(ObjectMultObject), "System.Void ObjectMultObject::RpcSayDialogueObject(System.String,System.Boolean)", new RemoteCallDelegate(ObjectMultObject.InvokeUserCode_RpcSayDialogueObject__String__Boolean));
	}

	public override void SerializeSyncVars(NetworkWriter writer, bool forceAll)
	{
		base.SerializeSyncVars(writer, forceAll);
		if (forceAll)
		{
			writer.WriteFloat(this.objectFloat1);
			writer.WriteFloat(this.objectFloat2);
			writer.WriteString(this.objectString1);
			writer.WriteString(this.objectString2);
			writer.WriteVarULong(this.intsPack);
			writer.WriteVarULong(this.intsPack5);
			writer.WriteVarULong(this.intsPack6);
			writer.WriteVarUInt(this.boolsPack2);
			writer.WriteString(this.objectName);
			writer.WriteString(this.startingChunkRealDescription);
			writer.WriteVector2(this.startingPosition);
			writer.WriteString(this.chestItem1);
			writer.WriteString(this.chestItem2);
			writer.WriteString(this.chestItem3);
			writer.WriteVector2(this.startingBoxColliderSize);
			writer.WriteVector2(this.startingBoxColliderOffset);
			writer.WriteVector2(this.startingSpriteBoxColliderSize);
			writer.WriteVector2(this.startingSpriteBoxColliderOffset);
			writer.WriteVector2(this.startingObjectSpritePosition);
			writer.WriteFloat(this.damageTotal);
			writer.WriteVarUInt(this.objectAgentID);
			writer.WriteString(this.startingObjectSprite);
			writer.WriteVarUInt(this.trapSwitch);
			writer.WriteVarUInt(this.networkInstanceId2);
			writer.WriteVarUInt(this.networkInstanceId3);
			writer.WriteColor(this.color1);
			writer.WriteVarUInt(this.networkInstanceId1);
			writer.WriteVector2(this.vector2_1);
			writer.WriteVector2(this.vector2_2);
			writer.WriteVector2(this.vector2_3);
			writer.WriteVector2(this.vector2_4);
			return;
		}
		writer.WriteVarULong(this.syncVarDirtyBits);
		if ((this.syncVarDirtyBits & 1UL) != 0UL)
		{
			writer.WriteFloat(this.objectFloat1);
		}
		if ((this.syncVarDirtyBits & 2UL) != 0UL)
		{
			writer.WriteFloat(this.objectFloat2);
		}
		if ((this.syncVarDirtyBits & 4UL) != 0UL)
		{
			writer.WriteString(this.objectString1);
		}
		if ((this.syncVarDirtyBits & 8UL) != 0UL)
		{
			writer.WriteString(this.objectString2);
		}
		if ((this.syncVarDirtyBits & 16UL) != 0UL)
		{
			writer.WriteVarULong(this.intsPack);
		}
		if ((this.syncVarDirtyBits & 32UL) != 0UL)
		{
			writer.WriteVarULong(this.intsPack5);
		}
		if ((this.syncVarDirtyBits & 64UL) != 0UL)
		{
			writer.WriteVarULong(this.intsPack6);
		}
		if ((this.syncVarDirtyBits & 128UL) != 0UL)
		{
			writer.WriteVarUInt(this.boolsPack2);
		}
		if ((this.syncVarDirtyBits & 256UL) != 0UL)
		{
			writer.WriteString(this.objectName);
		}
		if ((this.syncVarDirtyBits & 512UL) != 0UL)
		{
			writer.WriteString(this.startingChunkRealDescription);
		}
		if ((this.syncVarDirtyBits & 1024UL) != 0UL)
		{
			writer.WriteVector2(this.startingPosition);
		}
		if ((this.syncVarDirtyBits & 2048UL) != 0UL)
		{
			writer.WriteString(this.chestItem1);
		}
		if ((this.syncVarDirtyBits & 4096UL) != 0UL)
		{
			writer.WriteString(this.chestItem2);
		}
		if ((this.syncVarDirtyBits & 8192UL) != 0UL)
		{
			writer.WriteString(this.chestItem3);
		}
		if ((this.syncVarDirtyBits & 16384UL) != 0UL)
		{
			writer.WriteVector2(this.startingBoxColliderSize);
		}
		if ((this.syncVarDirtyBits & 32768UL) != 0UL)
		{
			writer.WriteVector2(this.startingBoxColliderOffset);
		}
		if ((this.syncVarDirtyBits & 65536UL) != 0UL)
		{
			writer.WriteVector2(this.startingSpriteBoxColliderSize);
		}
		if ((this.syncVarDirtyBits & 131072UL) != 0UL)
		{
			writer.WriteVector2(this.startingSpriteBoxColliderOffset);
		}
		if ((this.syncVarDirtyBits & 262144UL) != 0UL)
		{
			writer.WriteVector2(this.startingObjectSpritePosition);
		}
		if ((this.syncVarDirtyBits & 524288UL) != 0UL)
		{
			writer.WriteFloat(this.damageTotal);
		}
		if ((this.syncVarDirtyBits & 1048576UL) != 0UL)
		{
			writer.WriteVarUInt(this.objectAgentID);
		}
		if ((this.syncVarDirtyBits & 2097152UL) != 0UL)
		{
			writer.WriteString(this.startingObjectSprite);
		}
		if ((this.syncVarDirtyBits & 4194304UL) != 0UL)
		{
			writer.WriteVarUInt(this.trapSwitch);
		}
		if ((this.syncVarDirtyBits & 8388608UL) != 0UL)
		{
			writer.WriteVarUInt(this.networkInstanceId2);
		}
		if ((this.syncVarDirtyBits & 16777216UL) != 0UL)
		{
			writer.WriteVarUInt(this.networkInstanceId3);
		}
		if ((this.syncVarDirtyBits & 33554432UL) != 0UL)
		{
			writer.WriteColor(this.color1);
		}
		if ((this.syncVarDirtyBits & 67108864UL) != 0UL)
		{
			writer.WriteVarUInt(this.networkInstanceId1);
		}
		if ((this.syncVarDirtyBits & 134217728UL) != 0UL)
		{
			writer.WriteVector2(this.vector2_1);
		}
		if ((this.syncVarDirtyBits & 268435456UL) != 0UL)
		{
			writer.WriteVector2(this.vector2_2);
		}
		if ((this.syncVarDirtyBits & 536870912UL) != 0UL)
		{
			writer.WriteVector2(this.vector2_3);
		}
		if ((this.syncVarDirtyBits & 1073741824UL) != 0UL)
		{
			writer.WriteVector2(this.vector2_4);
		}
	}

	public override void DeserializeSyncVars(NetworkReader reader, bool initialState)
	{
		base.DeserializeSyncVars(reader, initialState);
		if (initialState)
		{
			base.GeneratedSyncVarDeserialize<float>(ref this.objectFloat1, null, reader.ReadFloat());
			base.GeneratedSyncVarDeserialize<float>(ref this.objectFloat2, null, reader.ReadFloat());
			base.GeneratedSyncVarDeserialize<string>(ref this.objectString1, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<string>(ref this.objectString2, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack, null, reader.ReadVarULong());
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack5, null, reader.ReadVarULong());
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack6, null, reader.ReadVarULong());
			base.GeneratedSyncVarDeserialize<uint>(ref this.boolsPack2, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<string>(ref this.objectName, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<string>(ref this.startingChunkRealDescription, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingPosition, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<string>(ref this.chestItem1, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<string>(ref this.chestItem2, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<string>(ref this.chestItem3, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingBoxColliderSize, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingBoxColliderOffset, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingSpriteBoxColliderSize, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingSpriteBoxColliderOffset, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingObjectSpritePosition, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<float>(ref this.damageTotal, null, reader.ReadFloat());
			base.GeneratedSyncVarDeserialize<uint>(ref this.objectAgentID, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<string>(ref this.startingObjectSprite, null, reader.ReadString());
			base.GeneratedSyncVarDeserialize<uint>(ref this.trapSwitch, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<uint>(ref this.networkInstanceId2, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<uint>(ref this.networkInstanceId3, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<Color>(ref this.color1, null, reader.ReadColor());
			base.GeneratedSyncVarDeserialize<uint>(ref this.networkInstanceId1, null, reader.ReadVarUInt());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_1, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_2, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_3, null, reader.ReadVector2());
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_4, null, reader.ReadVector2());
			return;
		}
		long num = (long)reader.ReadVarULong();
		if ((num & 1L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<float>(ref this.objectFloat1, null, reader.ReadFloat());
		}
		if ((num & 2L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<float>(ref this.objectFloat2, null, reader.ReadFloat());
		}
		if ((num & 4L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.objectString1, null, reader.ReadString());
		}
		if ((num & 8L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.objectString2, null, reader.ReadString());
		}
		if ((num & 16L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack, null, reader.ReadVarULong());
		}
		if ((num & 32L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack5, null, reader.ReadVarULong());
		}
		if ((num & 64L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<ulong>(ref this.intsPack6, null, reader.ReadVarULong());
		}
		if ((num & 128L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.boolsPack2, null, reader.ReadVarUInt());
		}
		if ((num & 256L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.objectName, null, reader.ReadString());
		}
		if ((num & 512L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.startingChunkRealDescription, null, reader.ReadString());
		}
		if ((num & 1024L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingPosition, null, reader.ReadVector2());
		}
		if ((num & 2048L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.chestItem1, null, reader.ReadString());
		}
		if ((num & 4096L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.chestItem2, null, reader.ReadString());
		}
		if ((num & 8192L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.chestItem3, null, reader.ReadString());
		}
		if ((num & 16384L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingBoxColliderSize, null, reader.ReadVector2());
		}
		if ((num & 32768L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingBoxColliderOffset, null, reader.ReadVector2());
		}
		if ((num & 65536L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingSpriteBoxColliderSize, null, reader.ReadVector2());
		}
		if ((num & 131072L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingSpriteBoxColliderOffset, null, reader.ReadVector2());
		}
		if ((num & 262144L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.startingObjectSpritePosition, null, reader.ReadVector2());
		}
		if ((num & 524288L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<float>(ref this.damageTotal, null, reader.ReadFloat());
		}
		if ((num & 1048576L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.objectAgentID, null, reader.ReadVarUInt());
		}
		if ((num & 2097152L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<string>(ref this.startingObjectSprite, null, reader.ReadString());
		}
		if ((num & 4194304L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.trapSwitch, null, reader.ReadVarUInt());
		}
		if ((num & 8388608L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.networkInstanceId2, null, reader.ReadVarUInt());
		}
		if ((num & 16777216L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.networkInstanceId3, null, reader.ReadVarUInt());
		}
		if ((num & 33554432L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Color>(ref this.color1, null, reader.ReadColor());
		}
		if ((num & 67108864L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<uint>(ref this.networkInstanceId1, null, reader.ReadVarUInt());
		}
		if ((num & 134217728L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_1, null, reader.ReadVector2());
		}
		if ((num & 268435456L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_2, null, reader.ReadVector2());
		}
		if ((num & 536870912L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_3, null, reader.ReadVector2());
		}
		if ((num & 1073741824L) != 0L)
		{
			base.GeneratedSyncVarDeserialize<Vector2>(ref this.vector2_4, null, reader.ReadVector2());
		}
	}
}
