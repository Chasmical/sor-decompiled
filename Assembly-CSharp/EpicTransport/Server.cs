using System;
using System.Collections.Generic;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using Mirror;
using UnityEngine;

namespace EpicTransport
{
	public class Server : Common
	{
		private BidirectionalDictionary<ProductUserId, int> epicToMirrorIds;

		private Dictionary<ProductUserId, SocketId> epicToSocketIds;

		private int maxConnections;

		private int nextConnectionID;

		private event Action<int> OnConnected;

		private event Action<int, byte[], int> OnReceivedData;

		private event Action<int> OnDisconnected;

		private event Action<int, Exception> OnReceivedError;

		public static Server CreateServer(EosTransport transport, int maxConnections)
		{
			Server server = new Server(transport, maxConnections);
			server.OnConnected += delegate(int id)
			{
				transport.OnServerConnected(id);
			};
			server.OnDisconnected += delegate(int id)
			{
				transport.OnServerDisconnected(id);
			};
			server.OnReceivedData += delegate(int id, byte[] data, int channel)
			{
				transport.OnServerDataReceived(id, new ArraySegment<byte>(data), channel);
			};
			server.OnReceivedError += delegate(int id, Exception exception)
			{
				transport.OnServerError(id, TransportError.InvalidReceive, exception.Message);
			};
			if (!EOSSDKComponent.Initialized)
			{
				Debug.LogError("EOS not initialized.");
			}
			return server;
		}

		private Server(EosTransport transport, int maxConnections)
			: base(transport)
		{
			this.maxConnections = maxConnections;
			this.epicToMirrorIds = new BidirectionalDictionary<ProductUserId, int>();
			this.epicToSocketIds = new Dictionary<ProductUserId, SocketId>();
			this.nextConnectionID = 1;
		}

		protected override void OnNewConnection(ref OnIncomingConnectionRequestInfo result)
		{
			if (this.ignoreAllMessages)
			{
				return;
			}
			SocketId? socketId;
			if (this.deadSockets.Contains((result.SocketId != null) ? socketId.GetValueOrDefault().SocketName : null))
			{
				Debug.LogError("Received incoming connection request from dead socket");
				return;
			}
			AcceptConnectionOptions acceptConnectionOptions = new AcceptConnectionOptions
			{
				LocalUserId = EOSSDKComponent.LocalUserProductId,
				RemoteUserId = result.RemoteUserId,
				SocketId = result.SocketId
			};
			EOSSDKComponent.GetP2PInterface().AcceptConnection(ref acceptConnectionOptions);
		}

		protected override void OnReceiveInternalData(Common.InternalMessages type, ProductUserId clientUserId, SocketId socketId)
		{
			if (this.ignoreAllMessages)
			{
				return;
			}
			if (type != Common.InternalMessages.CONNECT)
			{
				if (type != Common.InternalMessages.DISCONNECT)
				{
					Debug.Log("Received unknown message type");
					return;
				}
				int num;
				if (this.epicToMirrorIds.TryGetValue(clientUserId, out num))
				{
					this.OnDisconnected(num);
					this.epicToMirrorIds.Remove(clientUserId);
					this.epicToSocketIds.Remove(clientUserId);
					Debug.Log(string.Format("Client with Product User ID {0} disconnected.", clientUserId));
					return;
				}
				this.OnReceivedError(-1, new Exception("ERROR Unknown Product User ID"));
				return;
			}
			else
			{
				if (this.epicToMirrorIds.Count >= this.maxConnections)
				{
					Debug.LogError("Reached max connections");
					base.SendInternal(clientUserId, socketId, Common.InternalMessages.DISCONNECT);
					return;
				}
				base.SendInternal(clientUserId, socketId, Common.InternalMessages.ACCEPT_CONNECT);
				int num2 = this.nextConnectionID;
				this.nextConnectionID = num2 + 1;
				int num3 = num2;
				this.epicToMirrorIds.Add(clientUserId, num3);
				this.epicToSocketIds.Add(clientUserId, socketId);
				this.OnConnected(num3);
				Utf8String utf8String;
				clientUserId.ToString(out utf8String);
				Debug.Log(string.Format("Client with Product User ID {0} connected. Assigning connection id {1}", utf8String, num3));
				return;
			}
		}

		protected override void OnReceiveData(byte[] data, ProductUserId clientUserId, int channel)
		{
			if (this.ignoreAllMessages)
			{
				return;
			}
			int num;
			if (this.epicToMirrorIds.TryGetValue(clientUserId, out num))
			{
				this.OnReceivedData(num, data, channel);
				return;
			}
			SocketId socketId;
			this.epicToSocketIds.TryGetValue(clientUserId, out socketId);
			this.CloseP2PSessionWithUser(clientUserId, socketId);
			Utf8String utf8String;
			clientUserId.ToString(out utf8String);
			Debug.LogError("Data received from epic client thats not known " + utf8String);
			this.OnReceivedError(-1, new Exception("ERROR Unknown product ID"));
		}

		public void Disconnect(int connectionId)
		{
			ProductUserId productUserId;
			if (this.epicToMirrorIds.TryGetValue(connectionId, out productUserId))
			{
				this.OnDisconnected(connectionId);
				SocketId socketId;
				this.epicToSocketIds.TryGetValue(productUserId, out socketId);
				base.SendInternal(productUserId, socketId, Common.InternalMessages.DISCONNECT);
				this.epicToMirrorIds.Remove(productUserId);
				this.epicToSocketIds.Remove(productUserId);
				return;
			}
			Debug.LogWarning("Trying to disconnect unknown connection id: " + connectionId.ToString());
		}

		public void Shutdown()
		{
			foreach (object obj in this.epicToMirrorIds)
			{
				KeyValuePair<ProductUserId, int> keyValuePair = (KeyValuePair<ProductUserId, int>)obj;
				this.Disconnect(keyValuePair.Value);
				SocketId socketId;
				this.epicToSocketIds.TryGetValue(keyValuePair.Key, out socketId);
				base.WaitForClose(keyValuePair.Key, socketId);
			}
			this.ignoreAllMessages = true;
			base.ReceiveData();
			base.Dispose();
		}

		public void SendAll(int connectionId, byte[] data, int channelId)
		{
			ProductUserId productUserId;
			if (this.epicToMirrorIds.TryGetValue(connectionId, out productUserId))
			{
				SocketId socketId;
				this.epicToSocketIds.TryGetValue(productUserId, out socketId);
				base.Send(productUserId, socketId, data, (byte)channelId);
				return;
			}
			Debug.LogError("Trying to send on unknown connection: " + connectionId.ToString());
			this.OnReceivedError(connectionId, new Exception("ERROR Unknown Connection"));
		}

		public string ServerGetClientAddress(int connectionId)
		{
			ProductUserId productUserId;
			if (this.epicToMirrorIds.TryGetValue(connectionId, out productUserId))
			{
				Utf8String utf8String;
				productUserId.ToString(out utf8String);
				return utf8String;
			}
			Debug.LogError("Trying to get info on unknown connection: " + connectionId.ToString());
			this.OnReceivedError(connectionId, new Exception("ERROR Unknown Connection"));
			return string.Empty;
		}

		protected override void OnConnectionFailed(ProductUserId remoteId)
		{
			if (this.ignoreAllMessages)
			{
				return;
			}
			int num;
			int num3;
			if (!this.epicToMirrorIds.TryGetValue(remoteId, out num))
			{
				int num2 = this.nextConnectionID;
				this.nextConnectionID = num2 + 1;
				num3 = num2;
			}
			else
			{
				num3 = num;
			}
			int num4 = num3;
			this.OnDisconnected(num4);
			Debug.LogWarning("Connection Failed, removing user");
			this.epicToMirrorIds.Remove(remoteId);
			this.epicToSocketIds.Remove(remoteId);
		}
	}
}
