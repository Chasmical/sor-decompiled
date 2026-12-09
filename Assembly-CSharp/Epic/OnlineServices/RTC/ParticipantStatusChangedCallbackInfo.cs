using System;

namespace Epic.OnlineServices.RTC
{
	public struct ParticipantStatusChangedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ProductUserId ParticipantId { readonly get; set; }

		public RTCParticipantStatus ParticipantStatus { readonly get; set; }

		public ParticipantMetadata[] ParticipantMetadata { readonly get; set; }

		public bool ParticipantInBlocklist { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref ParticipantStatusChangedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.ParticipantId = other.ParticipantId;
			this.ParticipantStatus = other.ParticipantStatus;
			this.ParticipantMetadata = other.ParticipantMetadata;
			this.ParticipantInBlocklist = other.ParticipantInBlocklist;
		}
	}
}
