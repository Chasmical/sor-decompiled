using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsInfo
	{
		public Utf8String SessionId { readonly get; set; }

		public Utf8String HostAddress { readonly get; set; }

		public uint NumOpenPublicConnections { readonly get; set; }

		public SessionDetailsSettings? Settings { readonly get; set; }

		public ProductUserId OwnerUserId { readonly get; set; }

		public Utf8String OwnerServerClientId { readonly get; set; }

		internal void Set(ref SessionDetailsInfoInternal other)
		{
			this.SessionId = other.SessionId;
			this.HostAddress = other.HostAddress;
			this.NumOpenPublicConnections = other.NumOpenPublicConnections;
			this.Settings = other.Settings;
			this.OwnerUserId = other.OwnerUserId;
			this.OwnerServerClientId = other.OwnerServerClientId;
		}
	}
}
