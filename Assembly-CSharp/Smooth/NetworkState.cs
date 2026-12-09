using System;
using UnityEngine;
using UnityEngine.Networking;

namespace Smooth
{
	public class NetworkState : MessageBase
	{
		public SmoothSync smoothSync;

		public State state = new State();

		private byte positionMask = 1;

		private byte rotationMask = 2;

		private byte scaleMask = 4;

		private byte velocityMask = 8;

		private byte angularVelocityMask = 16;

		private byte teleportMask = 32;

		private byte atPositionalRestMask = 64;

		private byte atRotationalRestMask = 128;

		public void copyFromSmoothSync(SmoothSync smoothSyncScript)
		{
			this.smoothSync = smoothSyncScript;
			this.state.copyFromSmoothSync(smoothSyncScript);
		}

		public override void Serialize(NetworkWriter writer)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			bool flag5;
			bool flag6;
			bool flag7;
			bool flag8;
			if (NetworkServer.active && !this.smoothSync.hasAuthority)
			{
				flag = this.state.serverShouldRelayPosition;
				flag2 = this.state.serverShouldRelayRotation;
				flag3 = this.state.serverShouldRelayScale;
				flag4 = this.state.serverShouldRelayVelocity;
				flag5 = this.state.serverShouldRelayAngularVelocity;
				flag6 = this.state.teleport;
				flag7 = this.state.atPositionalRest;
				flag8 = this.state.atRotationalRest;
			}
			else
			{
				flag = this.smoothSync.sendPosition;
				flag2 = this.smoothSync.sendRotation;
				flag3 = this.smoothSync.sendScale;
				flag4 = this.smoothSync.sendVelocity;
				flag5 = this.smoothSync.sendAngularVelocity;
				flag6 = this.smoothSync.sendTeleportMessage;
				flag7 = this.smoothSync.sendAtPositionalRestMessage;
				flag8 = this.smoothSync.sendAtRotationalRestMessage;
			}
			if (!NetworkServer.active)
			{
				if (flag)
				{
					this.smoothSync.lastPositionWhenStateWasSent = this.state.position;
				}
				if (flag2)
				{
					this.smoothSync.lastRotationWhenStateWasSent = this.state.rotation;
				}
				if (flag3)
				{
					this.smoothSync.lastScaleWhenStateWasSent = this.state.scale;
				}
				if (flag4)
				{
					this.smoothSync.lastVelocityWhenStateWasSent = this.state.velocity;
				}
				if (flag5)
				{
					this.smoothSync.lastAngularVelocityWhenStateWasSent = this.state.angularVelocity;
				}
			}
			writer.Write(this.encodeSyncInformation(flag, flag2, flag3, flag4, flag5, flag6, flag7, flag8));
			writer.Write(this.smoothSync.netID);
			writer.WritePackedUInt32((uint)this.smoothSync.syncIndex);
			writer.Write(this.state.ownerTimestamp);
			if (flag)
			{
				if (this.smoothSync.isPositionCompressed)
				{
					if (this.smoothSync.isSyncingXPosition)
					{
						writer.Write(HalfHelper.Compress(this.state.position.x));
					}
					if (this.smoothSync.isSyncingYPosition)
					{
						writer.Write(HalfHelper.Compress(this.state.position.y));
					}
					if (this.smoothSync.isSyncingZPosition)
					{
						writer.Write(HalfHelper.Compress(this.state.position.z));
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXPosition)
					{
						writer.Write(this.state.position.x);
					}
					if (this.smoothSync.isSyncingYPosition)
					{
						writer.Write(this.state.position.y);
					}
					if (this.smoothSync.isSyncingZPosition)
					{
						writer.Write(this.state.position.z);
					}
				}
			}
			if (flag2)
			{
				Vector3 eulerAngles = this.state.rotation.eulerAngles;
				if (this.smoothSync.isRotationCompressed)
				{
					if (this.smoothSync.isSyncingXRotation)
					{
						writer.Write(HalfHelper.Compress(eulerAngles.x * 0.017453292f));
					}
					if (this.smoothSync.isSyncingYRotation)
					{
						writer.Write(HalfHelper.Compress(eulerAngles.y * 0.017453292f));
					}
					if (this.smoothSync.isSyncingZRotation)
					{
						writer.Write(HalfHelper.Compress(eulerAngles.z * 0.017453292f));
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXRotation)
					{
						writer.Write(eulerAngles.x);
					}
					if (this.smoothSync.isSyncingYRotation)
					{
						writer.Write(eulerAngles.y);
					}
					if (this.smoothSync.isSyncingZRotation)
					{
						writer.Write(eulerAngles.z);
					}
				}
			}
			if (flag3)
			{
				if (this.smoothSync.isScaleCompressed)
				{
					if (this.smoothSync.isSyncingXScale)
					{
						writer.Write(HalfHelper.Compress(this.state.scale.x));
					}
					if (this.smoothSync.isSyncingYScale)
					{
						writer.Write(HalfHelper.Compress(this.state.scale.y));
					}
					if (this.smoothSync.isSyncingZScale)
					{
						writer.Write(HalfHelper.Compress(this.state.scale.z));
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXScale)
					{
						writer.Write(this.state.scale.x);
					}
					if (this.smoothSync.isSyncingYScale)
					{
						writer.Write(this.state.scale.y);
					}
					if (this.smoothSync.isSyncingZScale)
					{
						writer.Write(this.state.scale.z);
					}
				}
			}
			if (flag4)
			{
				if (this.smoothSync.isVelocityCompressed)
				{
					if (this.smoothSync.isSyncingXVelocity)
					{
						writer.Write(HalfHelper.Compress(this.state.velocity.x));
					}
					if (this.smoothSync.isSyncingYVelocity)
					{
						writer.Write(HalfHelper.Compress(this.state.velocity.y));
					}
					if (this.smoothSync.isSyncingZVelocity)
					{
						writer.Write(HalfHelper.Compress(this.state.velocity.z));
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXVelocity)
					{
						writer.Write(this.state.velocity.x);
					}
					if (this.smoothSync.isSyncingYVelocity)
					{
						writer.Write(this.state.velocity.y);
					}
					if (this.smoothSync.isSyncingZVelocity)
					{
						writer.Write(this.state.velocity.z);
					}
				}
			}
			if (flag5)
			{
				if (this.smoothSync.isAngularVelocityCompressed)
				{
					if (this.smoothSync.isSyncingXAngularVelocity)
					{
						writer.Write(HalfHelper.Compress(this.state.angularVelocity.x * 0.017453292f));
					}
					if (this.smoothSync.isSyncingYAngularVelocity)
					{
						writer.Write(HalfHelper.Compress(this.state.angularVelocity.y * 0.017453292f));
					}
					if (this.smoothSync.isSyncingZAngularVelocity)
					{
						writer.Write(HalfHelper.Compress(this.state.angularVelocity.z * 0.017453292f));
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXAngularVelocity)
					{
						writer.Write(this.state.angularVelocity.x);
					}
					if (this.smoothSync.isSyncingYAngularVelocity)
					{
						writer.Write(this.state.angularVelocity.y);
					}
					if (this.smoothSync.isSyncingZAngularVelocity)
					{
						writer.Write(this.state.angularVelocity.z);
					}
				}
			}
		}

		public override void Deserialize(NetworkReader reader)
		{
			byte b = reader.ReadByte();
			bool flag = this.shouldSyncPosition(b);
			bool flag2 = this.shouldSyncRotation(b);
			bool flag3 = this.shouldSyncScale(b);
			bool flag4 = this.shouldSyncVelocity(b);
			bool flag5 = this.shouldSyncAngularVelocity(b);
			this.state.teleport = this.shouldTeleport(b);
			this.state.atPositionalRest = this.shouldBeAtPositionalRest(b);
			this.state.atRotationalRest = this.shouldBeAtRotationalRest(b);
			NetworkInstanceId networkInstanceId = reader.ReadNetworkId();
			int num = (int)reader.ReadPackedUInt32();
			this.state.ownerTimestamp = reader.ReadSingle();
			GameObject gameObject;
			if (NetworkServer.active)
			{
				gameObject = NetworkServer.FindLocalObject(networkInstanceId);
			}
			else
			{
				gameObject = ClientScene.FindLocalObject(networkInstanceId);
			}
			if (!gameObject)
			{
				Debug.LogWarning("Could not find target for network state message.");
				return;
			}
			this.smoothSync = gameObject.GetComponent<SmoothSync>();
			if (NetworkServer.active && !this.smoothSync.hasAuthority)
			{
				this.state.serverShouldRelayPosition = flag;
				this.state.serverShouldRelayRotation = flag2;
				this.state.serverShouldRelayScale = flag3;
				this.state.serverShouldRelayVelocity = flag4;
				this.state.serverShouldRelayAngularVelocity = flag5;
			}
			for (int i = 0; i < this.smoothSync.childObjectSmoothSyncs.Length; i++)
			{
				if (this.smoothSync.childObjectSmoothSyncs[i].syncIndex == num)
				{
					this.smoothSync = this.smoothSync.childObjectSmoothSyncs[i];
				}
			}
			if (!this.smoothSync)
			{
				Debug.LogWarning("Could not find target for network state message.");
				return;
			}
			if (flag)
			{
				if (this.smoothSync.isPositionCompressed)
				{
					if (this.smoothSync.isSyncingXPosition)
					{
						this.state.position.x = HalfHelper.Decompress(reader.ReadUInt16());
					}
					if (this.smoothSync.isSyncingYPosition)
					{
						this.state.position.y = HalfHelper.Decompress(reader.ReadUInt16());
					}
					if (this.smoothSync.isSyncingZPosition)
					{
						this.state.position.z = HalfHelper.Decompress(reader.ReadUInt16());
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXPosition)
					{
						this.state.position.x = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingYPosition)
					{
						this.state.position.y = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingZPosition)
					{
						this.state.position.z = reader.ReadSingle();
					}
				}
			}
			else if (this.smoothSync.stateCount > 0)
			{
				this.state.position = this.smoothSync.stateBuffer[0].position;
			}
			else
			{
				this.state.position = this.smoothSync.getPosition();
			}
			if (flag2)
			{
				this.state.reusableRotationVector = Vector3.zero;
				if (this.smoothSync.isRotationCompressed)
				{
					if (this.smoothSync.isSyncingXRotation)
					{
						this.state.reusableRotationVector.x = HalfHelper.Decompress(reader.ReadUInt16());
						State state = this.state;
						state.reusableRotationVector.x = state.reusableRotationVector.x * 57.29578f;
					}
					if (this.smoothSync.isSyncingYRotation)
					{
						this.state.reusableRotationVector.y = HalfHelper.Decompress(reader.ReadUInt16());
						State state2 = this.state;
						state2.reusableRotationVector.y = state2.reusableRotationVector.y * 57.29578f;
					}
					if (this.smoothSync.isSyncingZRotation)
					{
						this.state.reusableRotationVector.z = HalfHelper.Decompress(reader.ReadUInt16());
						State state3 = this.state;
						state3.reusableRotationVector.z = state3.reusableRotationVector.z * 57.29578f;
					}
					this.state.rotation = Quaternion.Euler(this.state.reusableRotationVector);
				}
				else
				{
					if (this.smoothSync.isSyncingXRotation)
					{
						this.state.reusableRotationVector.x = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingYRotation)
					{
						this.state.reusableRotationVector.y = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingZRotation)
					{
						this.state.reusableRotationVector.z = reader.ReadSingle();
					}
					this.state.rotation = Quaternion.Euler(this.state.reusableRotationVector);
				}
			}
			else if (this.smoothSync.stateCount > 0)
			{
				this.state.rotation = this.smoothSync.stateBuffer[0].rotation;
			}
			else
			{
				this.state.rotation = this.smoothSync.getRotation();
			}
			if (flag3)
			{
				if (this.smoothSync.isScaleCompressed)
				{
					if (this.smoothSync.isSyncingXScale)
					{
						this.state.scale.x = HalfHelper.Decompress(reader.ReadUInt16());
					}
					if (this.smoothSync.isSyncingYScale)
					{
						this.state.scale.y = HalfHelper.Decompress(reader.ReadUInt16());
					}
					if (this.smoothSync.isSyncingZScale)
					{
						this.state.scale.z = HalfHelper.Decompress(reader.ReadUInt16());
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXScale)
					{
						this.state.scale.x = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingYScale)
					{
						this.state.scale.y = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingZScale)
					{
						this.state.scale.z = reader.ReadSingle();
					}
				}
			}
			else if (this.smoothSync.stateCount > 0)
			{
				this.state.scale = this.smoothSync.stateBuffer[0].scale;
			}
			else
			{
				this.state.scale = this.smoothSync.getScale();
			}
			if (flag4)
			{
				if (this.smoothSync.isVelocityCompressed)
				{
					if (this.smoothSync.isSyncingXVelocity)
					{
						this.state.velocity.x = HalfHelper.Decompress(reader.ReadUInt16());
					}
					if (this.smoothSync.isSyncingYVelocity)
					{
						this.state.velocity.y = HalfHelper.Decompress(reader.ReadUInt16());
					}
					if (this.smoothSync.isSyncingZVelocity)
					{
						this.state.velocity.z = HalfHelper.Decompress(reader.ReadUInt16());
					}
				}
				else
				{
					if (this.smoothSync.isSyncingXVelocity)
					{
						this.state.velocity.x = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingYVelocity)
					{
						this.state.velocity.y = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingZVelocity)
					{
						this.state.velocity.z = reader.ReadSingle();
					}
				}
				this.smoothSync.latestReceivedVelocity = this.state.velocity;
			}
			else
			{
				this.state.velocity = this.smoothSync.latestReceivedVelocity;
			}
			if (flag5)
			{
				if (this.smoothSync.isAngularVelocityCompressed)
				{
					this.state.reusableRotationVector = Vector3.zero;
					if (this.smoothSync.isSyncingXAngularVelocity)
					{
						this.state.reusableRotationVector.x = HalfHelper.Decompress(reader.ReadUInt16());
						State state4 = this.state;
						state4.reusableRotationVector.x = state4.reusableRotationVector.x * 57.29578f;
					}
					if (this.smoothSync.isSyncingYAngularVelocity)
					{
						this.state.reusableRotationVector.y = HalfHelper.Decompress(reader.ReadUInt16());
						State state5 = this.state;
						state5.reusableRotationVector.y = state5.reusableRotationVector.y * 57.29578f;
					}
					if (this.smoothSync.isSyncingZAngularVelocity)
					{
						this.state.reusableRotationVector.z = HalfHelper.Decompress(reader.ReadUInt16());
						State state6 = this.state;
						state6.reusableRotationVector.z = state6.reusableRotationVector.z * 57.29578f;
					}
					this.state.angularVelocity = this.state.reusableRotationVector;
				}
				else
				{
					if (this.smoothSync.isSyncingXAngularVelocity)
					{
						this.state.angularVelocity.x = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingYAngularVelocity)
					{
						this.state.angularVelocity.y = reader.ReadSingle();
					}
					if (this.smoothSync.isSyncingZAngularVelocity)
					{
						this.state.angularVelocity.z = reader.ReadSingle();
					}
				}
				this.smoothSync.latestReceivedAngularVelocity = this.state.angularVelocity;
			}
			else
			{
				this.state.angularVelocity = this.smoothSync.latestReceivedAngularVelocity;
			}
		}

		private byte encodeSyncInformation(bool sendPosition, bool sendRotation, bool sendScale, bool sendVelocity, bool sendAngularVelocity, bool teleport, bool atPositionalRest, bool atRotationalRest)
		{
			byte b = 0;
			if (sendPosition)
			{
				b |= this.positionMask;
			}
			if (sendRotation)
			{
				b |= this.rotationMask;
			}
			if (sendScale)
			{
				b |= this.scaleMask;
			}
			if (sendVelocity)
			{
				b |= this.velocityMask;
			}
			if (sendAngularVelocity)
			{
				b |= this.angularVelocityMask;
			}
			if (teleport)
			{
				b |= this.teleportMask;
			}
			if (atPositionalRest)
			{
				b |= this.atPositionalRestMask;
			}
			if (atRotationalRest)
			{
				b |= this.atRotationalRestMask;
			}
			return b;
		}

		private bool shouldSyncPosition(byte syncInformation)
		{
			return (syncInformation & this.positionMask) == this.positionMask;
		}

		private bool shouldSyncRotation(byte syncInformation)
		{
			return (syncInformation & this.rotationMask) == this.rotationMask;
		}

		private bool shouldSyncScale(byte syncInformation)
		{
			return (syncInformation & this.scaleMask) == this.scaleMask;
		}

		private bool shouldSyncVelocity(byte syncInformation)
		{
			return (syncInformation & this.velocityMask) == this.velocityMask;
		}

		private bool shouldSyncAngularVelocity(byte syncInformation)
		{
			return (syncInformation & this.angularVelocityMask) == this.angularVelocityMask;
		}

		private bool shouldTeleport(byte syncInformation)
		{
			return (syncInformation & this.teleportMask) == this.teleportMask;
		}

		private bool shouldBeAtPositionalRest(byte syncInformation)
		{
			return (syncInformation & this.atPositionalRestMask) == this.atPositionalRestMask;
		}

		private bool shouldBeAtRotationalRest(byte syncInformation)
		{
			return (syncInformation & this.atRotationalRestMask) == this.atRotationalRestMask;
		}
	}
}
