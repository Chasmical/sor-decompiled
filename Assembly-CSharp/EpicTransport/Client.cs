using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Epic.OnlineServices;
using Epic.OnlineServices.P2P;
using UnityEngine;

namespace EpicTransport
{
	public class Client : Common
	{
		public SocketId socketId;

		public ProductUserId serverId;

		private TimeSpan ConnectionTimeout;

		public bool isConnecting;

		public string hostAddress = "";

		private ProductUserId hostProductId;

		private TaskCompletionSource<Task> connectedComplete;

		private CancellationTokenSource cancelToken;

		public bool Connected { get; private set; }

		public bool Error { get; private set; }

		private event Action<byte[], int> OnReceivedData;

		private event Action OnConnected;

		public event Action OnDisconnected;

		private Client(EosTransport transport)
			: base(transport)
		{
			this.ConnectionTimeout = TimeSpan.FromSeconds((double)Math.Max(1, transport.timeout));
		}

		public static Client CreateClient(EosTransport transport, string host)
		{
			Client client = new Client(transport);
			client.hostAddress = host;
			client.socketId = new SocketId
			{
				SocketName = RandomString.Generate(20)
			};
			client.OnConnected += delegate
			{
				transport.OnClientConnected();
			};
			client.OnDisconnected += delegate
			{
				transport.OnClientDisconnected();
			};
			client.OnReceivedData += delegate(byte[] data, int channel)
			{
				transport.OnClientDataReceived(new ArraySegment<byte>(data), channel);
			};
			return client;
		}

		public async void Connect(string host)
		{
			this.cancelToken = new CancellationTokenSource();
			try
			{
				this.hostProductId = ProductUserId.FromString(host);
				this.serverId = this.hostProductId;
				this.connectedComplete = new TaskCompletionSource<Task>();
				this.OnConnected += this.SetConnectedComplete;
				base.SendInternal(this.hostProductId, this.socketId, Common.InternalMessages.CONNECT);
				Task connectedCompleteTask = this.connectedComplete.Task;
				TaskAwaiter<Task> taskAwaiter = Task.WhenAny(new Task[]
				{
					connectedCompleteTask,
					Task.Delay(this.ConnectionTimeout)
				}).GetAwaiter();
				if (!taskAwaiter.IsCompleted)
				{
					await taskAwaiter;
					TaskAwaiter<Task> taskAwaiter2;
					taskAwaiter = taskAwaiter2;
					taskAwaiter2 = default(TaskAwaiter<Task>);
				}
				if (taskAwaiter.GetResult() != connectedCompleteTask)
				{
					Debug.LogError("Connection to " + host + " timed out.");
					this.OnConnected -= this.SetConnectedComplete;
					this.OnConnectionFailed(this.hostProductId);
				}
				this.OnConnected -= this.SetConnectedComplete;
				connectedCompleteTask = null;
			}
			catch (FormatException)
			{
				Debug.LogError("Connection string was not in the right format. Did you enter a ProductId?");
				this.Error = true;
				this.OnConnectionFailed(this.hostProductId);
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.Message);
				this.Error = true;
				this.OnConnectionFailed(this.hostProductId);
			}
			finally
			{
				if (this.Error)
				{
					this.OnConnectionFailed(null);
				}
			}
		}

		public void Disconnect()
		{
			if (this.serverId != null)
			{
				this.CloseP2PSessionWithUser(this.serverId, this.socketId);
				this.serverId = null;
				base.SendInternal(this.hostProductId, this.socketId, Common.InternalMessages.DISCONNECT);
				base.Dispose();
				CancellationTokenSource cancellationTokenSource = this.cancelToken;
				if (cancellationTokenSource != null)
				{
					cancellationTokenSource.Cancel();
				}
				base.WaitForClose(this.hostProductId, this.socketId);
				return;
			}
		}

		private void SetConnectedComplete()
		{
			this.connectedComplete.SetResult(this.connectedComplete.Task);
		}

		protected override void OnReceiveData(byte[] data, ProductUserId clientUserId, int channel)
		{
			if (this.ignoreAllMessages)
			{
				return;
			}
			if (clientUserId != this.hostProductId)
			{
				Debug.LogError("Received a message from an unknown");
				return;
			}
			this.OnReceivedData(data, channel);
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
			if (this.hostProductId == result.RemoteUserId)
			{
				AcceptConnectionOptions acceptConnectionOptions = new AcceptConnectionOptions
				{
					LocalUserId = EOSSDKComponent.LocalUserProductId,
					RemoteUserId = result.RemoteUserId,
					SocketId = result.SocketId
				};
				EOSSDKComponent.GetP2PInterface().AcceptConnection(ref acceptConnectionOptions);
				return;
			}
			Debug.LogError("P2P Acceptance Request from unknown host ID.");
		}

		protected override void OnReceiveInternalData(Common.InternalMessages type, ProductUserId clientUserId, SocketId socketId)
		{
			if (this.ignoreAllMessages)
			{
				return;
			}
			if (type == Common.InternalMessages.ACCEPT_CONNECT)
			{
				this.Connected = true;
				this.OnConnected();
				Debug.Log("Connection established.");
				return;
			}
			if (type != Common.InternalMessages.DISCONNECT)
			{
				Debug.Log("Received unknown message type");
				return;
			}
			this.Connected = false;
			Debug.Log("Disconnected.");
			this.OnDisconnected();
		}

		public void Send(byte[] data, int channelId)
		{
			base.Send(this.hostProductId, this.socketId, data, (byte)channelId);
		}

		protected override void OnConnectionFailed(ProductUserId remoteId)
		{
			this.OnDisconnected();
		}

		public void EosNotInitialized()
		{
			this.OnDisconnected();
		}
	}
}
