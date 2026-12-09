using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct ParticipantUpdatedCallbackInfo : ICallbackInfo
	{
		public object ClientData { readonly get; set; }

		public ProductUserId LocalUserId { readonly get; set; }

		public Utf8String RoomName { readonly get; set; }

		public ProductUserId ParticipantId { readonly get; set; }

		public bool Speaking { readonly get; set; }

		public RTCAudioStatus AudioStatus { readonly get; set; }

		public Result? GetResultCode()
		{
			return null;
		}

		internal void Set(ref ParticipantUpdatedCallbackInfoInternal other)
		{
			this.ClientData = other.ClientData;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.ParticipantId = other.ParticipantId;
			this.Speaking = other.Speaking;
			this.AudioStatus = other.AudioStatus;
		}
	}
}
