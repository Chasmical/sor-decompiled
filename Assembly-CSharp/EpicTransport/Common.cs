using System;
using System.Collections;
using System.Collections.Generic;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using UnityEngine;

namespace EpicTransport
{
	public abstract class Common
	{
		private PacketReliability[] channels;

		private byte[] internalReceiveBuffer;

		private OnIncomingConnectionRequestCallback OnIncomingConnectionRequest;

		private ulong incomingNotificationId;

		private OnRemoteConnectionClosedCallback OnRemoteConnectionClosed;

		private ulong outgoingNotificationId;

		protected readonly EosTransport transport;

		protected List<string> deadSockets;

		public bool ignoreAllMessages;

		private P2PInterface p2pInterface;

		protected Dictionary<Common.PacketKey, List<List<Packet>>> incomingPackets = new Dictionary<Common.PacketKey, List<List<Packet>>>();

		private int internal_ch
		{
			get
			{
				return this.channels.Length;
			}
		}

		protected Common(EosTransport transport)
		{
			this.channels = transport.Channels;
			this.deadSockets = new List<string>();
			AddNotifyPeerConnectionRequestOptions addNotifyPeerConnectionRequestOptions = default(AddNotifyPeerConnectionRequestOptions);
			addNotifyPeerConnectionRequestOptions.LocalUserId = EOSSDKComponent.LocalUserProductId;
			addNotifyPeerConnectionRequestOptions.SocketId = null;
			this.OnIncomingConnectionRequest = (OnIncomingConnectionRequestCallback)Delegate.Combine(this.OnIncomingConnectionRequest, new OnIncomingConnectionRequestCallback(this.OnNewConnection));
			this.OnRemoteConnectionClosed = (OnRemoteConnectionClosedCallback)Delegate.Combine(this.OnRemoteConnectionClosed, new OnRemoteConnectionClosedCallback(this.OnConnectFail));
			this.p2pInterface = EOSSDKComponent.GetP2PInterface();
			this.incomingNotificationId = this.p2pInterface.AddNotifyPeerConnectionRequest(ref addNotifyPeerConnectionRequestOptions, null, this.OnIncomingConnectionRequest);
			AddNotifyPeerConnectionClosedOptions addNotifyPeerConnectionClosedOptions = default(AddNotifyPeerConnectionClosedOptions);
			addNotifyPeerConnectionClosedOptions.LocalUserId = EOSSDKComponent.LocalUserProductId;
			addNotifyPeerConnectionClosedOptions.SocketId = null;
			this.outgoingNotificationId = this.p2pInterface.AddNotifyPeerConnectionClosed(ref addNotifyPeerConnectionClosedOptions, null, this.OnRemoteConnectionClosed);
			if (this.outgoingNotificationId == 0UL || this.incomingNotificationId == 0UL)
			{
				Debug.LogError("Couldn't bind notifications with P2P interface");
			}
			this.incomingPackets = new Dictionary<Common.PacketKey, List<List<Packet>>>();
			this.transport = transport;
			this.internalReceiveBuffer = new byte[1170];
		}

		protected void Dispose()
		{
			this.p2pInterface.RemoveNotifyPeerConnectionRequest(this.incomingNotificationId);
			this.p2pInterface.RemoveNotifyPeerConnectionClosed(this.outgoingNotificationId);
			this.transport.ResetIgnoreMessagesAtStartUpTimer();
		}

		protected abstract void OnNewConnection(ref OnIncomingConnectionRequestInfo result);

		private void OnConnectFail(ref OnRemoteConnectionClosedInfo result)
		{
			if (this.ignoreAllMessages)
			{
				return;
			}
			this.OnConnectionFailed(result.RemoteUserId);
			switch (result.Reason)
			{
			case ConnectionClosedReason.ClosedByLocalUser:
				Debug.LogWarning("Connection cLosed: The Connection was gracecfully closed by the local user.");
				return;
			case ConnectionClosedReason.ClosedByPeer:
				Debug.LogWarning("Connection closed: The connection was gracefully closed by remote user.");
				return;
			case ConnectionClosedReason.TimedOut:
				Debug.LogWarning("Connection failed: Timeout.");
				return;
			case ConnectionClosedReason.TooManyConnections:
				Debug.LogWarning("Connection failed: Too many connections.");
				return;
			case ConnectionClosedReason.InvalidMessage:
				Debug.LogWarning("Connection failed: The remote user sent us an invalid message.");
				return;
			case ConnectionClosedReason.InvalidData:
				Debug.LogWarning("Connection failed: The remote user sent us invalid data..");
				return;
			case ConnectionClosedReason.ConnectionFailed:
				Debug.LogWarning("Connection failed: Failled to establish connection.");
				return;
			case ConnectionClosedReason.ConnectionClosed:
				Debug.LogWarning("Connection closed: The connection was unexpectedly closed.");
				return;
			case ConnectionClosedReason.NegotiationFailed:
				Debug.LogWarning("Connection failed: Negotiation failed.");
				return;
			case ConnectionClosedReason.UnexpectedError:
				Debug.LogWarning("Unexpected Error, connection will be closed");
				return;
			}
			Debug.LogWarning("Unknown Error, connection has been closed.");
		}

		protected void SendInternal(ProductUserId target, SocketId socketId, Common.InternalMessages type)
		{
			SendPacketOptions sendPacketOptions = new SendPacketOptions
			{
				AllowDelayedDelivery = true,
				Channel = (byte)this.internal_ch,
				Data = new byte[] { (byte)type },
				LocalUserId = EOSSDKComponent.LocalUserProductId,
				Reliability = PacketReliability.ReliableOrdered,
				RemoteUserId = target,
				SocketId = new SocketId?(socketId)
			};
			this.p2pInterface.SendPacket(ref sendPacketOptions);
		}

		protected void Send(ProductUserId host, SocketId socketId, byte[] msgBuffer, byte channel)
		{
			SendPacketOptions sendPacketOptions = new SendPacketOptions
			{
				AllowDelayedDelivery = true,
				Channel = channel,
				Data = msgBuffer,
				LocalUserId = EOSSDKComponent.LocalUserProductId,
				Reliability = this.channels[(int)channel],
				RemoteUserId = host,
				SocketId = new SocketId?(socketId)
			};
			Result result = this.p2pInterface.SendPacket(ref sendPacketOptions);
			if (result != Result.Success)
			{
				Debug.LogError("Send failed " + result.ToString());
			}
		}

		private bool Receive(out ProductUserId clientProductUserId, out SocketId socketId, out ArraySegment<byte> receiveBuffer, byte channel)
		{
			ReceivePacketOptions receivePacketOptions = new ReceivePacketOptions
			{
				LocalUserId = EOSSDKComponent.LocalUserProductId,
				MaxDataSizeBytes = 1170U,
				RequestedChannel = new byte?(channel)
			};
			Helper.Get<ProductUserId>(IntPtr.Zero, out clientProductUserId);
			SocketIdInternal @default = Helper.GetDefault<SocketIdInternal>();
			Helper.Get<SocketIdInternal, SocketId>(ref @default, out socketId);
			uint num = 0U;
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(this.internalReceiveBuffer);
			bool flag = this.p2pInterface.ReceivePacket(ref receivePacketOptions, ref clientProductUserId, ref socketId, out channel, arraySegment, out num) != Result.Success;
			ArraySegment<byte> arraySegment2 = arraySegment;
			receiveBuffer = arraySegment2.Slice(0, (int)num);
			if (!flag && receiveBuffer.Count > 0)
			{
				return true;
			}
			receiveBuffer = null;
			clientProductUserId = null;
			return false;
		}

		protected virtual void CloseP2PSessionWithUser(ProductUserId clientUserID, SocketId socketId)
		{
			if (socketId.Equals(default(SocketId)))
			{
				Debug.LogWarning("Socket ID == null | " + this.ignoreAllMessages.ToString());
				return;
			}
			if (this.deadSockets == null)
			{
				Debug.LogWarning("DeadSockets == null");
				return;
			}
			if (this.deadSockets.Contains(socketId.SocketName))
			{
				return;
			}
			this.deadSockets.Add(socketId.SocketName);
		}

		protected void WaitForClose(ProductUserId clientUserID, SocketId socketId)
		{
			this.transport.StartCoroutine(this.DelayedClose(clientUserID, socketId));
		}

		private IEnumerator DelayedClose(ProductUserId clientUserID, SocketId socketId)
		{
			yield return null;
			this.CloseP2PSessionWithUser(clientUserID, socketId);
			yield break;
		}

		public void ReceiveData()
		{
			try
			{
				SocketId socketId = default(SocketId);
				ProductUserId productUserId;
				ArraySegment<byte> arraySegment;
				while (this.transport.enabled && this.Receive(out productUserId, out socketId, out arraySegment, (byte)this.internal_ch))
				{
					if (arraySegment.Count == 1)
					{
						this.OnReceiveInternalData((Common.InternalMessages)arraySegment.Array[0], productUserId, socketId);
						return;
					}
					Debug.Log("Incorrect package length on internal channel.");
				}
				for (int i = 0; i < this.channels.Length; i++)
				{
					ProductUserId productUserId2;
					ArraySegment<byte> arraySegment2;
					while (this.transport.enabled && this.Receive(out productUserId2, out socketId, out arraySegment2, (byte)i))
					{
						Common.PacketKey packetKey = default(Common.PacketKey);
						packetKey.productUserId = productUserId2;
						packetKey.channel = (byte)i;
						Packet packet = default(Packet);
						packet.FromBytes(arraySegment2);
						if (!this.incomingPackets.ContainsKey(packetKey))
						{
							this.incomingPackets.Add(packetKey, new List<List<Packet>>());
						}
						int num = this.incomingPackets[packetKey].Count;
						for (int j = 0; j < this.incomingPackets[packetKey].Count; j++)
						{
							if (this.incomingPackets[packetKey][j][0].id == packet.id)
							{
								num = j;
								break;
							}
						}
						if (num == this.incomingPackets[packetKey].Count)
						{
							this.incomingPackets[packetKey].Add(new List<Packet>());
						}
						int num2 = -1;
						for (int k = 0; k < this.incomingPackets[packetKey][num].Count; k++)
						{
							if (this.incomingPackets[packetKey][num][k].fragment > packet.fragment)
							{
								num2 = k;
								break;
							}
						}
						if (num2 >= 0)
						{
							this.incomingPackets[packetKey][num].Insert(num2, packet);
						}
						else
						{
							this.incomingPackets[packetKey][num].Add(packet);
						}
					}
				}
				List<List<Packet>> list = new List<List<Packet>>();
				foreach (KeyValuePair<Common.PacketKey, List<List<Packet>>> keyValuePair in this.incomingPackets)
				{
					for (int l = 0; l < keyValuePair.Value.Count; l++)
					{
						bool flag = true;
						int num3 = 0;
						for (int m = 0; m < keyValuePair.Value[l].Count; m++)
						{
							Packet packet2 = keyValuePair.Value[l][m];
							if (packet2.fragment != m || (m == keyValuePair.Value[l].Count - 1 && packet2.moreFragments))
							{
								flag = false;
							}
							else
							{
								num3 += packet2.data.Length;
							}
						}
						if (flag)
						{
							byte[] array = new byte[num3];
							int num4 = 0;
							for (int n = 0; n < keyValuePair.Value[l].Count; n++)
							{
								Array.Copy(keyValuePair.Value[l][n].data, 0, array, num4, keyValuePair.Value[l][n].data.Length);
								num4 += keyValuePair.Value[l][n].data.Length;
							}
							this.OnReceiveData(array, keyValuePair.Key.productUserId, (int)keyValuePair.Key.channel);
							if (this.transport.ServerActive() || this.transport.ClientActive())
							{
								list.Add(keyValuePair.Value[l]);
							}
						}
					}
					for (int num5 = 0; num5 < list.Count; num5++)
					{
						keyValuePair.Value.Remove(list[num5]);
					}
					list.Clear();
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
		}

		protected abstract void OnReceiveInternalData(Common.InternalMessages type, ProductUserId clientUserID, SocketId socketId);

		protected abstract void OnReceiveData(byte[] data, ProductUserId clientUserID, int channel);

		protected abstract void OnConnectionFailed(ProductUserId remoteId);

		protected enum InternalMessages : byte
		{
			CONNECT,
			ACCEPT_CONNECT,
			DISCONNECT
		}

		protected struct PacketKey
		{
			public ProductUserId productUserId;

			public byte channel;
		}
	}
}
