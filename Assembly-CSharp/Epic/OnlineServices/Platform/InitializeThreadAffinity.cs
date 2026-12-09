using System;

namespace Epic.OnlineServices.Platform
{
	public struct InitializeThreadAffinity
	{
		public ulong NetworkWork { readonly get; set; }

		public ulong StorageIo { readonly get; set; }

		public ulong WebSocketIo { readonly get; set; }

		public ulong P2PIo { readonly get; set; }

		public ulong HttpRequestIo { readonly get; set; }

		public ulong RTCIo { readonly get; set; }

		public ulong EmbeddedOverlayMainThread { readonly get; set; }

		public ulong EmbeddedOverlayWorkerThreads { readonly get; set; }

		internal void Set(ref InitializeThreadAffinityInternal other)
		{
			this.NetworkWork = other.NetworkWork;
			this.StorageIo = other.StorageIo;
			this.WebSocketIo = other.WebSocketIo;
			this.P2PIo = other.P2PIo;
			this.HttpRequestIo = other.HttpRequestIo;
			this.RTCIo = other.RTCIo;
			this.EmbeddedOverlayMainThread = other.EmbeddedOverlayMainThread;
			this.EmbeddedOverlayWorkerThreads = other.EmbeddedOverlayWorkerThreads;
		}
	}
}
