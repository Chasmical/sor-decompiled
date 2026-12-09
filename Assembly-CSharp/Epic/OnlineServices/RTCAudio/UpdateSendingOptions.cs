using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct UpdateSendingOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public RTCAudioStatus AudioStatus { readonly get; set; }
	}
}
