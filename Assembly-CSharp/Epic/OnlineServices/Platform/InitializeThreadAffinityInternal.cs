using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Platform
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct InitializeThreadAffinityInternal : IGettable<InitializeThreadAffinity>, ISettable<InitializeThreadAffinity>, IDisposable
	{
		private int m_ApiVersion;

		private ulong m_NetworkWork;

		private ulong m_StorageIo;

		private ulong m_WebSocketIo;

		private ulong m_P2PIo;

		private ulong m_HttpRequestIo;

		private ulong m_RTCIo;

		private ulong m_EmbeddedOverlayMainThread;

		private ulong m_EmbeddedOverlayWorkerThreads;

		public ulong NetworkWork
		{
			get
			{
				return this.m_NetworkWork;
			}
			set
			{
				this.m_NetworkWork = value;
			}
		}

		public ulong StorageIo
		{
			get
			{
				return this.m_StorageIo;
			}
			set
			{
				this.m_StorageIo = value;
			}
		}

		public ulong WebSocketIo
		{
			get
			{
				return this.m_WebSocketIo;
			}
			set
			{
				this.m_WebSocketIo = value;
			}
		}

		public ulong P2PIo
		{
			get
			{
				return this.m_P2PIo;
			}
			set
			{
				this.m_P2PIo = value;
			}
		}

		public ulong HttpRequestIo
		{
			get
			{
				return this.m_HttpRequestIo;
			}
			set
			{
				this.m_HttpRequestIo = value;
			}
		}

		public ulong RTCIo
		{
			get
			{
				return this.m_RTCIo;
			}
			set
			{
				this.m_RTCIo = value;
			}
		}

		public ulong EmbeddedOverlayMainThread
		{
			get
			{
				return this.m_EmbeddedOverlayMainThread;
			}
			set
			{
				this.m_EmbeddedOverlayMainThread = value;
			}
		}

		public ulong EmbeddedOverlayWorkerThreads
		{
			get
			{
				return this.m_EmbeddedOverlayWorkerThreads;
			}
			set
			{
				this.m_EmbeddedOverlayWorkerThreads = value;
			}
		}

		public void Set(ref InitializeThreadAffinity other)
		{
			this.m_ApiVersion = 3;
			this.NetworkWork = other.NetworkWork;
			this.StorageIo = other.StorageIo;
			this.WebSocketIo = other.WebSocketIo;
			this.P2PIo = other.P2PIo;
			this.HttpRequestIo = other.HttpRequestIo;
			this.RTCIo = other.RTCIo;
			this.EmbeddedOverlayMainThread = other.EmbeddedOverlayMainThread;
			this.EmbeddedOverlayWorkerThreads = other.EmbeddedOverlayWorkerThreads;
		}

		public void Set(ref InitializeThreadAffinity? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 3;
				this.NetworkWork = other.Value.NetworkWork;
				this.StorageIo = other.Value.StorageIo;
				this.WebSocketIo = other.Value.WebSocketIo;
				this.P2PIo = other.Value.P2PIo;
				this.HttpRequestIo = other.Value.HttpRequestIo;
				this.RTCIo = other.Value.RTCIo;
				this.EmbeddedOverlayMainThread = other.Value.EmbeddedOverlayMainThread;
				this.EmbeddedOverlayWorkerThreads = other.Value.EmbeddedOverlayWorkerThreads;
			}
		}

		public void Dispose()
		{
		}

		public void Get(out InitializeThreadAffinity output)
		{
			output = default(InitializeThreadAffinity);
			output.Set(ref this);
		}
	}
}
