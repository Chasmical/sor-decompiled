using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

[NetworkSettings(channel = 3, sendInterval = 0.1f)]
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
	public NetworkInstanceId objectAgentID;

	[SyncVar]
	public string startingObjectSprite;

	[SyncVar]
	public NetworkInstanceId trapSwitch;

	[SyncVar]
	public NetworkInstanceId networkInstanceId2;

	[SyncVar]
	public NetworkInstanceId networkInstanceId3;

	[SyncVar]
	public Color color1;

	[SyncVar]
	public NetworkInstanceId networkInstanceId1;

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

	private static int kRpcRpcDestroyLightReal = 1497763198;

	private static int kRpcRpcPlayObjectSpriteEffect;

	private static int kRpcRpcSetObjectSprite;

	private static int kRpcRpcAddAttachmentImage;

	private static int kRpcRpcRemoveAttachmentImage;

	private static int kRpcRpcSayDialogueObject;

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
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.DestroyLightReal();
		}
	}

	public void PlayObjectSpriteEffect(string effectType)
	{
		int num = 0;
		if (effectType != null && effectType == "FlashingRepeatedly")
		{
			num = 0;
		}
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcPlayObjectSpriteEffect(num);
		}
	}

	[ClientRpc]
	public void RpcPlayObjectSpriteEffect(int effectNum)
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

	public void SetObjectSprite(string newSprite)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer && this.gc.loadComplete)
		{
			this.CallRpcSetObjectSprite(newSprite);
		}
	}

	[ClientRpc]
	public void RpcSetObjectSprite(string newSprite)
	{
		if (!this.gc.serverPlayer && this.objectReal != null && this.objectReal.objectName != "Counter")
		{
			this.objectReal.SetObjectSprite(newSprite);
		}
	}

	public void AddAttachmentImage(string newSprite, Vector3 pos)
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcAddAttachmentImage(newSprite, pos);
		}
	}

	[ClientRpc]
	public void RpcAddAttachmentImage(string newSprite, Vector3 pos)
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.AddAttachmentImage(newSprite, pos);
		}
	}

	public void RemoveAttachmentImage()
	{
		if (this.gc.multiplayerMode && this.gc.serverPlayer)
		{
			this.CallRpcRemoveAttachmentImage();
		}
	}

	[ClientRpc]
	public void RpcRemoveAttachmentImage()
	{
		if (!this.gc.serverPlayer && this.objectReal != null)
		{
			this.objectReal.RemoveAttachmentImage();
		}
	}

	[ClientRpc]
	public void RpcSayDialogueObject(string type, bool importantText)
	{
		if (!this.gc.serverPlayer)
		{
			this.gc.spawnerMain.SpawnTalkText(this.objectReal, this.gc.nameDB.GetName(type, "Dialogue"), importantText);
		}
	}

	public override bool OnRebuildObservers(HashSet<NetworkConnection> observers, bool initial)
	{
		return base.DoRebuildObservers(observers, initial);
	}

	public override bool OnCheckObserver(NetworkConnection newObserver)
	{
		return base.DoCheckObserver(newObserver);
	}

	public int convertDirectionToInt(string myType)
	{
		if (myType != null)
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

	private void UNetVersion()
	{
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
			base.SetSyncVar<float>(value, ref this.objectFloat1, 1U);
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
			base.SetSyncVar<float>(value, ref this.objectFloat2, 2U);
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
			base.SetSyncVar<string>(value, ref this.objectString1, 4U);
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
			base.SetSyncVar<string>(value, ref this.objectString2, 8U);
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

	public ulong NetworkintsPack6
	{
		get
		{
			return this.intsPack6;
		}
		[param: In]
		set
		{
			base.SetSyncVar<ulong>(value, ref this.intsPack6, 64U);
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
			base.SetSyncVar<uint>(value, ref this.boolsPack2, 128U);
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
			base.SetSyncVar<string>(value, ref this.objectName, 256U);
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
			base.SetSyncVar<string>(value, ref this.startingChunkRealDescription, 512U);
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
			base.SetSyncVar<Vector2>(value, ref this.startingPosition, 1024U);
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
			base.SetSyncVar<string>(value, ref this.chestItem1, 2048U);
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
			base.SetSyncVar<string>(value, ref this.chestItem2, 4096U);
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
			base.SetSyncVar<string>(value, ref this.chestItem3, 8192U);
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
			base.SetSyncVar<Vector2>(value, ref this.startingBoxColliderSize, 16384U);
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
			base.SetSyncVar<Vector2>(value, ref this.startingBoxColliderOffset, 32768U);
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
			base.SetSyncVar<Vector2>(value, ref this.startingSpriteBoxColliderSize, 65536U);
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
			base.SetSyncVar<Vector2>(value, ref this.startingSpriteBoxColliderOffset, 131072U);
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
			base.SetSyncVar<Vector2>(value, ref this.startingObjectSpritePosition, 262144U);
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
			base.SetSyncVar<float>(value, ref this.damageTotal, 524288U);
		}
	}

	public NetworkInstanceId NetworkobjectAgentID
	{
		get
		{
			return this.objectAgentID;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.objectAgentID, 1048576U);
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
			base.SetSyncVar<string>(value, ref this.startingObjectSprite, 2097152U);
		}
	}

	public NetworkInstanceId NetworktrapSwitch
	{
		get
		{
			return this.trapSwitch;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.trapSwitch, 4194304U);
		}
	}

	public NetworkInstanceId NetworknetworkInstanceId2
	{
		get
		{
			return this.networkInstanceId2;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.networkInstanceId2, 8388608U);
		}
	}

	public NetworkInstanceId NetworknetworkInstanceId3
	{
		get
		{
			return this.networkInstanceId3;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.networkInstanceId3, 16777216U);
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
			base.SetSyncVar<Color>(value, ref this.color1, 33554432U);
		}
	}

	public NetworkInstanceId NetworknetworkInstanceId1
	{
		get
		{
			return this.networkInstanceId1;
		}
		[param: In]
		set
		{
			base.SetSyncVar<NetworkInstanceId>(value, ref this.networkInstanceId1, 67108864U);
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
			base.SetSyncVar<Vector2>(value, ref this.vector2_1, 134217728U);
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
			base.SetSyncVar<Vector2>(value, ref this.vector2_2, 268435456U);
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
			base.SetSyncVar<Vector2>(value, ref this.vector2_3, 536870912U);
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
			base.SetSyncVar<Vector2>(value, ref this.vector2_4, 1073741824U);
		}
	}

	protected static void InvokeRpcRpcDestroyLightReal(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcDestroyLightReal called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcDestroyLightReal();
	}

	protected static void InvokeRpcRpcPlayObjectSpriteEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcPlayObjectSpriteEffect called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcPlayObjectSpriteEffect((int)reader.ReadPackedUInt32());
	}

	protected static void InvokeRpcRpcSetObjectSprite(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSetObjectSprite called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcSetObjectSprite(reader.ReadString());
	}

	protected static void InvokeRpcRpcAddAttachmentImage(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcAddAttachmentImage called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcAddAttachmentImage(reader.ReadString(), reader.ReadVector3());
	}

	protected static void InvokeRpcRpcRemoveAttachmentImage(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcRemoveAttachmentImage called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcRemoveAttachmentImage();
	}

	protected static void InvokeRpcRpcSayDialogueObject(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError("RPC RpcSayDialogueObject called on server.");
			return;
		}
		((ObjectMultObject)obj).RpcSayDialogueObject(reader.ReadString(), reader.ReadBoolean());
	}

	public void CallRpcDestroyLightReal()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcDestroyLightReal called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcDestroyLightReal);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcDestroyLightReal");
	}

	public void CallRpcPlayObjectSpriteEffect(int effectNum)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcPlayObjectSpriteEffect called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcPlayObjectSpriteEffect);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)effectNum);
		this.SendRPCInternal(networkWriter, 0, "RpcPlayObjectSpriteEffect");
	}

	public void CallRpcSetObjectSprite(string newSprite)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSetObjectSprite called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcSetObjectSprite);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(newSprite);
		this.SendRPCInternal(networkWriter, 0, "RpcSetObjectSprite");
	}

	public void CallRpcAddAttachmentImage(string newSprite, Vector3 pos)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcAddAttachmentImage called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcAddAttachmentImage);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(newSprite);
		networkWriter.Write(pos);
		this.SendRPCInternal(networkWriter, 0, "RpcAddAttachmentImage");
	}

	public void CallRpcRemoveAttachmentImage()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcRemoveAttachmentImage called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcRemoveAttachmentImage);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		this.SendRPCInternal(networkWriter, 0, "RpcRemoveAttachmentImage");
	}

	public void CallRpcSayDialogueObject(string type, bool importantText)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError("RPC Function RpcSayDialogueObject called on client.");
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write(0);
		networkWriter.Write((short)((ushort)2));
		networkWriter.WritePackedUInt32((uint)ObjectMultObject.kRpcRpcSayDialogueObject);
		networkWriter.Write(base.GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(type);
		networkWriter.Write(importantText);
		this.SendRPCInternal(networkWriter, 0, "RpcSayDialogueObject");
	}

	public override int GetNetworkChannel()
	{
		return 3;
	}

	static ObjectMultObject()
	{
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcDestroyLightReal, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcDestroyLightReal));
		ObjectMultObject.kRpcRpcPlayObjectSpriteEffect = -195793555;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcPlayObjectSpriteEffect, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcPlayObjectSpriteEffect));
		ObjectMultObject.kRpcRpcSetObjectSprite = -802674846;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcSetObjectSprite, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcSetObjectSprite));
		ObjectMultObject.kRpcRpcAddAttachmentImage = -1068629349;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcAddAttachmentImage, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcAddAttachmentImage));
		ObjectMultObject.kRpcRpcRemoveAttachmentImage = -1074443568;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcRemoveAttachmentImage, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcRemoveAttachmentImage));
		ObjectMultObject.kRpcRpcSayDialogueObject = 1973902334;
		NetworkBehaviour.RegisterRpcDelegate(typeof(ObjectMultObject), ObjectMultObject.kRpcRpcSayDialogueObject, new NetworkBehaviour.CmdDelegate(ObjectMultObject.InvokeRpcRpcSayDialogueObject));
		NetworkCRC.RegisterBehaviour("ObjectMultObject", 3);
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		if (forceAll)
		{
			writer.Write(this.objectFloat1);
			writer.Write(this.objectFloat2);
			writer.Write(this.objectString1);
			writer.Write(this.objectString2);
			writer.WritePackedUInt64(this.intsPack);
			writer.WritePackedUInt64(this.intsPack5);
			writer.WritePackedUInt64(this.intsPack6);
			writer.WritePackedUInt32(this.boolsPack2);
			writer.Write(this.objectName);
			writer.Write(this.startingChunkRealDescription);
			writer.Write(this.startingPosition);
			writer.Write(this.chestItem1);
			writer.Write(this.chestItem2);
			writer.Write(this.chestItem3);
			writer.Write(this.startingBoxColliderSize);
			writer.Write(this.startingBoxColliderOffset);
			writer.Write(this.startingSpriteBoxColliderSize);
			writer.Write(this.startingSpriteBoxColliderOffset);
			writer.Write(this.startingObjectSpritePosition);
			writer.Write(this.damageTotal);
			writer.Write(this.objectAgentID);
			writer.Write(this.startingObjectSprite);
			writer.Write(this.trapSwitch);
			writer.Write(this.networkInstanceId2);
			writer.Write(this.networkInstanceId3);
			writer.Write(this.color1);
			writer.Write(this.networkInstanceId1);
			writer.Write(this.vector2_1);
			writer.Write(this.vector2_2);
			writer.Write(this.vector2_3);
			writer.Write(this.vector2_4);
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
			writer.Write(this.objectFloat1);
		}
		if ((base.syncVarDirtyBits & 2U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectFloat2);
		}
		if ((base.syncVarDirtyBits & 4U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectString1);
		}
		if ((base.syncVarDirtyBits & 8U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectString2);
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
			writer.WritePackedUInt64(this.intsPack6);
		}
		if ((base.syncVarDirtyBits & 128U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.WritePackedUInt32(this.boolsPack2);
		}
		if ((base.syncVarDirtyBits & 256U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectName);
		}
		if ((base.syncVarDirtyBits & 512U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingChunkRealDescription);
		}
		if ((base.syncVarDirtyBits & 1024U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingPosition);
		}
		if ((base.syncVarDirtyBits & 2048U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.chestItem1);
		}
		if ((base.syncVarDirtyBits & 4096U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.chestItem2);
		}
		if ((base.syncVarDirtyBits & 8192U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.chestItem3);
		}
		if ((base.syncVarDirtyBits & 16384U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingBoxColliderSize);
		}
		if ((base.syncVarDirtyBits & 32768U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingBoxColliderOffset);
		}
		if ((base.syncVarDirtyBits & 65536U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingSpriteBoxColliderSize);
		}
		if ((base.syncVarDirtyBits & 131072U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingSpriteBoxColliderOffset);
		}
		if ((base.syncVarDirtyBits & 262144U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingObjectSpritePosition);
		}
		if ((base.syncVarDirtyBits & 524288U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.damageTotal);
		}
		if ((base.syncVarDirtyBits & 1048576U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.objectAgentID);
		}
		if ((base.syncVarDirtyBits & 2097152U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.startingObjectSprite);
		}
		if ((base.syncVarDirtyBits & 4194304U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.trapSwitch);
		}
		if ((base.syncVarDirtyBits & 8388608U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.networkInstanceId2);
		}
		if ((base.syncVarDirtyBits & 16777216U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.networkInstanceId3);
		}
		if ((base.syncVarDirtyBits & 33554432U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.color1);
		}
		if ((base.syncVarDirtyBits & 67108864U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.networkInstanceId1);
		}
		if ((base.syncVarDirtyBits & 134217728U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.vector2_1);
		}
		if ((base.syncVarDirtyBits & 268435456U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.vector2_2);
		}
		if ((base.syncVarDirtyBits & 536870912U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.vector2_3);
		}
		if ((base.syncVarDirtyBits & 1073741824U) != 0U)
		{
			if (!flag2)
			{
				writer.WritePackedUInt32(base.syncVarDirtyBits);
				flag2 = true;
			}
			writer.Write(this.vector2_4);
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
			this.objectFloat1 = reader.ReadSingle();
			this.objectFloat2 = reader.ReadSingle();
			this.objectString1 = reader.ReadString();
			this.objectString2 = reader.ReadString();
			this.intsPack = reader.ReadPackedUInt64();
			this.intsPack5 = reader.ReadPackedUInt64();
			this.intsPack6 = reader.ReadPackedUInt64();
			this.boolsPack2 = reader.ReadPackedUInt32();
			this.objectName = reader.ReadString();
			this.startingChunkRealDescription = reader.ReadString();
			this.startingPosition = reader.ReadVector2();
			this.chestItem1 = reader.ReadString();
			this.chestItem2 = reader.ReadString();
			this.chestItem3 = reader.ReadString();
			this.startingBoxColliderSize = reader.ReadVector2();
			this.startingBoxColliderOffset = reader.ReadVector2();
			this.startingSpriteBoxColliderSize = reader.ReadVector2();
			this.startingSpriteBoxColliderOffset = reader.ReadVector2();
			this.startingObjectSpritePosition = reader.ReadVector2();
			this.damageTotal = reader.ReadSingle();
			this.objectAgentID = reader.ReadNetworkId();
			this.startingObjectSprite = reader.ReadString();
			this.trapSwitch = reader.ReadNetworkId();
			this.networkInstanceId2 = reader.ReadNetworkId();
			this.networkInstanceId3 = reader.ReadNetworkId();
			this.color1 = reader.ReadColor();
			this.networkInstanceId1 = reader.ReadNetworkId();
			this.vector2_1 = reader.ReadVector2();
			this.vector2_2 = reader.ReadVector2();
			this.vector2_3 = reader.ReadVector2();
			this.vector2_4 = reader.ReadVector2();
			return;
		}
		int num = (int)reader.ReadPackedUInt32();
		if ((num & 1) != 0)
		{
			this.objectFloat1 = reader.ReadSingle();
		}
		if ((num & 2) != 0)
		{
			this.objectFloat2 = reader.ReadSingle();
		}
		if ((num & 4) != 0)
		{
			this.objectString1 = reader.ReadString();
		}
		if ((num & 8) != 0)
		{
			this.objectString2 = reader.ReadString();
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
			this.intsPack6 = reader.ReadPackedUInt64();
		}
		if ((num & 128) != 0)
		{
			this.boolsPack2 = reader.ReadPackedUInt32();
		}
		if ((num & 256) != 0)
		{
			this.objectName = reader.ReadString();
		}
		if ((num & 512) != 0)
		{
			this.startingChunkRealDescription = reader.ReadString();
		}
		if ((num & 1024) != 0)
		{
			this.startingPosition = reader.ReadVector2();
		}
		if ((num & 2048) != 0)
		{
			this.chestItem1 = reader.ReadString();
		}
		if ((num & 4096) != 0)
		{
			this.chestItem2 = reader.ReadString();
		}
		if ((num & 8192) != 0)
		{
			this.chestItem3 = reader.ReadString();
		}
		if ((num & 16384) != 0)
		{
			this.startingBoxColliderSize = reader.ReadVector2();
		}
		if ((num & 32768) != 0)
		{
			this.startingBoxColliderOffset = reader.ReadVector2();
		}
		if ((num & 65536) != 0)
		{
			this.startingSpriteBoxColliderSize = reader.ReadVector2();
		}
		if ((num & 131072) != 0)
		{
			this.startingSpriteBoxColliderOffset = reader.ReadVector2();
		}
		if ((num & 262144) != 0)
		{
			this.startingObjectSpritePosition = reader.ReadVector2();
		}
		if ((num & 524288) != 0)
		{
			this.damageTotal = reader.ReadSingle();
		}
		if ((num & 1048576) != 0)
		{
			this.objectAgentID = reader.ReadNetworkId();
		}
		if ((num & 2097152) != 0)
		{
			this.startingObjectSprite = reader.ReadString();
		}
		if ((num & 4194304) != 0)
		{
			this.trapSwitch = reader.ReadNetworkId();
		}
		if ((num & 8388608) != 0)
		{
			this.networkInstanceId2 = reader.ReadNetworkId();
		}
		if ((num & 16777216) != 0)
		{
			this.networkInstanceId3 = reader.ReadNetworkId();
		}
		if ((num & 33554432) != 0)
		{
			this.color1 = reader.ReadColor();
		}
		if ((num & 67108864) != 0)
		{
			this.networkInstanceId1 = reader.ReadNetworkId();
		}
		if ((num & 134217728) != 0)
		{
			this.vector2_1 = reader.ReadVector2();
		}
		if ((num & 268435456) != 0)
		{
			this.vector2_2 = reader.ReadVector2();
		}
		if ((num & 536870912) != 0)
		{
			this.vector2_3 = reader.ReadVector2();
		}
		if ((num & 1073741824) != 0)
		{
			this.vector2_4 = reader.ReadVector2();
		}
	}

	public override void PreStartClient()
	{
		base.PreStartClient();
	}
}
