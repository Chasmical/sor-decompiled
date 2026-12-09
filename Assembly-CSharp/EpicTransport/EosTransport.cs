using System;
using System.Collections;
using Epic.OnlineServices;
using Epic.OnlineServices.Metrics;
using Epic.OnlineServices.P2P;
using Mirror;
using UnityEngine;

namespace EpicTransport
{
	public class EosTransport : Transport
	{
		private const string EPIC_SCHEME = "epic";

		private Client client;

		private Server server;

		private Common activeNode;

		[SerializeField]
		public PacketReliability[] Channels;

		[Tooltip("Timeout for connecting in seconds.")]
		public int timeout;

		[Tooltip("The max fragments used in fragmentation before throwing an error.")]
		public int maxFragments;

		public float ignoreCachedMessagesAtStartUpInSeconds;

		private float ignoreCachedMessagesTimer;

		public RelayControl relayControl;

		[Header("Info")]
		[Tooltip("This will display your Epic Account ID when you start or connect to a server.")]
		public ProductUserId productUserId;

		private int packetId;

		private void Awake()
		{
			if (this.Channels[0] != PacketReliability.ReliableOrdered)
			{
				Debug.LogWarning("EOS Transport Channel[0] is not ReliableOrdered, Mirror expects Channel 0 to be ReliableOrdered, only change this if you know what you are doing.");
			}
			if (this.Channels[1] != PacketReliability.UnreliableUnordered)
			{
				Debug.LogWarning("EOS Transport Channel[1] is not UnreliableUnordered, Mirror expects Channel 1 to be UnreliableUnordered, only change this if you know what you are doing.");
			}
			base.StartCoroutine("FetchEpicAccountId");
			base.StartCoroutine("ChangeRelayStatus");
		}

		public override void ClientEarlyUpdate()
		{
			EOSSDKComponent.Tick();
			if (this.activeNode != null)
			{
				this.ignoreCachedMessagesTimer += Time.deltaTime;
				if (this.ignoreCachedMessagesTimer <= this.ignoreCachedMessagesAtStartUpInSeconds)
				{
					this.activeNode.ignoreAllMessages = true;
				}
				else
				{
					this.activeNode.ignoreAllMessages = false;
					if (this.client != null && !this.client.isConnecting)
					{
						if (EOSSDKComponent.Initialized)
						{
							this.client.Connect(this.client.hostAddress);
						}
						else
						{
							Debug.LogError("EOS not initialized");
							this.client.EosNotInitialized();
						}
						this.client.isConnecting = true;
					}
				}
			}
			if (base.enabled)
			{
				Common common = this.activeNode;
				if (common == null)
				{
					return;
				}
				common.ReceiveData();
			}
		}

		public override void ClientLateUpdate()
		{
		}

		public override void ServerEarlyUpdate()
		{
			EOSSDKComponent.Tick();
			if (this.activeNode != null)
			{
				this.ignoreCachedMessagesTimer += Time.deltaTime;
				if (this.ignoreCachedMessagesTimer <= this.ignoreCachedMessagesAtStartUpInSeconds)
				{
					this.activeNode.ignoreAllMessages = true;
				}
				else
				{
					this.activeNode.ignoreAllMessages = false;
				}
			}
			if (base.enabled)
			{
				Common common = this.activeNode;
				if (common == null)
				{
					return;
				}
				common.ReceiveData();
			}
		}

		public override void ServerLateUpdate()
		{
		}

		public override bool ClientConnected()
		{
			return this.ClientActive() && this.client.Connected;
		}

		public override void ClientConnect(string address)
		{
			if (!EOSSDKComponent.Initialized)
			{
				Debug.LogError("EOS not initialized. Client could not be started.");
				this.OnClientDisconnected();
				return;
			}
			base.StartCoroutine("FetchEpicAccountId");
			if (this.ServerActive())
			{
				Debug.LogError("Transport already running as server!");
				return;
			}
			if (!this.ClientActive() || this.client.Error)
			{
				Debug.Log("Starting client, target address " + address + ".");
				this.client = Client.CreateClient(this, address);
				this.activeNode = this.client;
				if (EOSSDKComponent.CollectPlayerMetrics)
				{
					BeginPlayerSessionOptions beginPlayerSessionOptions = default(BeginPlayerSessionOptions);
					beginPlayerSessionOptions.AccountId = EOSSDKComponent.LocalUserAccountId;
					beginPlayerSessionOptions.ControllerType = UserControllerType.Unknown;
					beginPlayerSessionOptions.DisplayName = EOSSDKComponent.DisplayName;
					beginPlayerSessionOptions.GameSessionId = null;
					beginPlayerSessionOptions.ServerIp = null;
					if (EOSSDKComponent.GetMetricsInterface().BeginPlayerSession(ref beginPlayerSessionOptions) == Result.Success)
					{
						Debug.Log("Started Metric Session");
						return;
					}
				}
			}
			else
			{
				Debug.LogError("Client already running!");
			}
		}

		public override void ClientConnect(Uri uri)
		{
			if (uri.Scheme != "epic")
			{
				throw new ArgumentException(string.Format("Invalid url {0}, use {1}://EpicAccountId instead", uri, "epic"), "uri");
			}
			this.ClientConnect(uri.Host);
		}

		public override void ClientSend(ArraySegment<byte> segment, int channelId)
		{
			this.Send(channelId, segment, int.MinValue);
		}

		public override void ClientDisconnect()
		{
			if (this.ClientActive())
			{
				this.Shutdown();
			}
		}

		public bool ClientActive()
		{
			return this.client != null;
		}

		public override bool ServerActive()
		{
			return this.server != null;
		}

		public override void ServerStart()
		{
			if (!EOSSDKComponent.Initialized)
			{
				Debug.LogError("EOS not initialized. Server could not be started.");
				return;
			}
			base.StartCoroutine("FetchEpicAccountId");
			if (this.ClientActive())
			{
				Debug.LogError("Transport already running as client!");
				return;
			}
			if (!this.ServerActive())
			{
				Debug.Log("Starting server.");
				this.server = Server.CreateServer(this, NetworkManager.singleton.maxConnections);
				this.activeNode = this.server;
				if (EOSSDKComponent.CollectPlayerMetrics)
				{
					BeginPlayerSessionOptions beginPlayerSessionOptions = default(BeginPlayerSessionOptions);
					beginPlayerSessionOptions.AccountId = EOSSDKComponent.LocalUserAccountId;
					beginPlayerSessionOptions.ControllerType = UserControllerType.Unknown;
					beginPlayerSessionOptions.DisplayName = EOSSDKComponent.DisplayName;
					beginPlayerSessionOptions.GameSessionId = null;
					beginPlayerSessionOptions.ServerIp = null;
					if (EOSSDKComponent.GetMetricsInterface().BeginPlayerSession(ref beginPlayerSessionOptions) == Result.Success)
					{
						Debug.Log("Started Metric Session");
						return;
					}
				}
			}
			else
			{
				Debug.LogError("Server already started!");
			}
		}

		public override Uri ServerUri()
		{
			return new UriBuilder
			{
				Scheme = "epic",
				Host = EOSSDKComponent.LocalUserProductIdString
			}.Uri;
		}

		public override void ServerSend(int connectionId, ArraySegment<byte> segment, int channelId)
		{
			if (this.ServerActive())
			{
				this.Send(channelId, segment, connectionId);
			}
		}

		public override void ServerDisconnect(int connectionId)
		{
			this.server.Disconnect(connectionId);
		}

		public override string ServerGetClientAddress(int connectionId)
		{
			if (!this.ServerActive())
			{
				return string.Empty;
			}
			return this.server.ServerGetClientAddress(connectionId);
		}

		public override void ServerStop()
		{
			if (this.ServerActive())
			{
				this.Shutdown();
			}
		}

		private void Send(int channelId, ArraySegment<byte> segment, int connectionId = -2147483648)
		{
			Packet[] packetArray = this.GetPacketArray(channelId, segment);
			for (int i = 0; i < packetArray.Length; i++)
			{
				if (connectionId == -2147483648)
				{
					if (this.client == null)
					{
						this.OnClientDisconnected();
						return;
					}
					this.client.Send(packetArray[i].ToBytes(), channelId);
				}
				else
				{
					this.server.SendAll(connectionId, packetArray[i].ToBytes(), channelId);
				}
			}
			this.packetId++;
		}

		private Packet[] GetPacketArray(int channelId, ArraySegment<byte> segment)
		{
			Packet[] array = new Packet[Mathf.CeilToInt((float)segment.Count / (float)this.GetMaxSinglePacketSize(channelId))];
			for (int i = 0; i < segment.Count; i += this.GetMaxSinglePacketSize(channelId))
			{
				int num = i / this.GetMaxSinglePacketSize(channelId);
				array[num] = default(Packet);
				array[num].id = this.packetId;
				array[num].fragment = num;
				array[num].moreFragments = segment.Count - i > this.GetMaxSinglePacketSize(channelId);
				array[num].data = new byte[(segment.Count - i > this.GetMaxSinglePacketSize(channelId)) ? this.GetMaxSinglePacketSize(channelId) : (segment.Count - i)];
				Array.Copy(segment.Array, i, array[num].data, 0, array[num].data.Length);
			}
			return array;
		}

		public override void Shutdown()
		{
			if (EOSSDKComponent.CollectPlayerMetrics)
			{
				EndPlayerSessionOptions endPlayerSessionOptions = default(EndPlayerSessionOptions);
				endPlayerSessionOptions.AccountId = EOSSDKComponent.LocalUserAccountId;
				if (EOSSDKComponent.GetMetricsInterface().EndPlayerSession(ref endPlayerSessionOptions) == Result.Success)
				{
					Debug.LogError("Stopped Metric Session");
				}
			}
			Server server = this.server;
			if (server != null)
			{
				server.Shutdown();
			}
			Client client = this.client;
			if (client != null)
			{
				client.Disconnect();
			}
			this.server = null;
			this.client = null;
			this.activeNode = null;
			Debug.Log("Transport shut down.");
		}

		public int GetMaxSinglePacketSize(int channelId)
		{
			return 1160;
		}

		public override int GetMaxPacketSize(int channelId)
		{
			return 1170 * this.maxFragments;
		}

		public override int GetBatchThreshold(int channelId)
		{
			return 1170;
		}

		public override bool Available()
		{
			bool flag;
			try
			{
				flag = EOSSDKComponent.Initialized;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		private IEnumerator FetchEpicAccountId()
		{
			while (!EOSSDKComponent.Initialized)
			{
				yield return null;
			}
			this.productUserId = EOSSDKComponent.LocalUserProductId;
			yield break;
		}

		private IEnumerator ChangeRelayStatus()
		{
			while (!EOSSDKComponent.Initialized)
			{
				yield return null;
			}
			SetRelayControlOptions setRelayControlOptions = default(SetRelayControlOptions);
			setRelayControlOptions.RelayControl = this.relayControl;
			EOSSDKComponent.GetP2PInterface().SetRelayControl(ref setRelayControlOptions);
			yield break;
		}

		public void ResetIgnoreMessagesAtStartUpTimer()
		{
			this.ignoreCachedMessagesTimer = 0f;
		}

		private void OnDestroy()
		{
			if (this.activeNode != null)
			{
				this.Shutdown();
			}
		}

		public EosTransport()
		{
			PacketReliability[] array = new PacketReliability[2];
			array[0] = PacketReliability.ReliableOrdered;
			this.Channels = array;
			this.timeout = 25;
			this.maxFragments = 55;
			this.ignoreCachedMessagesAtStartUpInSeconds = 2f;
			this.relayControl = RelayControl.AllowRelays;
			base..ctor();
		}
	}
}
