using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTC
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct JoinRoomOptionsInternal : ISettable<JoinRoomOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_LocalUserId;

		private IntPtr m_RoomName;

		private IntPtr m_ClientBaseUrl;

		private IntPtr m_ParticipantToken;

		private IntPtr m_ParticipantId;

		private JoinRoomFlags m_Flags;

		private int m_ManualAudioInputEnabled;

		private int m_ManualAudioOutputEnabled;

		public ProductUserId LocalUserId
		{
			set
			{
				Helper.Set(value, ref this.m_LocalUserId);
			}
		}

		public Utf8String RoomName
		{
			set
			{
				Helper.Set(value, ref this.m_RoomName);
			}
		}

		public Utf8String ClientBaseUrl
		{
			set
			{
				Helper.Set(value, ref this.m_ClientBaseUrl);
			}
		}

		public Utf8String ParticipantToken
		{
			set
			{
				Helper.Set(value, ref this.m_ParticipantToken);
			}
		}

		public ProductUserId ParticipantId
		{
			set
			{
				Helper.Set(value, ref this.m_ParticipantId);
			}
		}

		public JoinRoomFlags Flags
		{
			set
			{
				this.m_Flags = value;
			}
		}

		public bool ManualAudioInputEnabled
		{
			set
			{
				Helper.Set(value, ref this.m_ManualAudioInputEnabled);
			}
		}

		public bool ManualAudioOutputEnabled
		{
			set
			{
				Helper.Set(value, ref this.m_ManualAudioOutputEnabled);
			}
		}

		public void Set(ref JoinRoomOptions other)
		{
			this.m_ApiVersion = 1;
			this.LocalUserId = other.LocalUserId;
			this.RoomName = other.RoomName;
			this.ClientBaseUrl = other.ClientBaseUrl;
			this.ParticipantToken = other.ParticipantToken;
			this.ParticipantId = other.ParticipantId;
			this.Flags = other.Flags;
			this.ManualAudioInputEnabled = other.ManualAudioInputEnabled;
			this.ManualAudioOutputEnabled = other.ManualAudioOutputEnabled;
		}

		public void Set(ref JoinRoomOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.LocalUserId = other.Value.LocalUserId;
				this.RoomName = other.Value.RoomName;
				this.ClientBaseUrl = other.Value.ClientBaseUrl;
				this.ParticipantToken = other.Value.ParticipantToken;
				this.ParticipantId = other.Value.ParticipantId;
				this.Flags = other.Value.Flags;
				this.ManualAudioInputEnabled = other.Value.ManualAudioInputEnabled;
				this.ManualAudioOutputEnabled = other.Value.ManualAudioOutputEnabled;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_LocalUserId);
			Helper.Dispose(ref this.m_RoomName);
			Helper.Dispose(ref this.m_ClientBaseUrl);
			Helper.Dispose(ref this.m_ParticipantToken);
			Helper.Dispose(ref this.m_ParticipantId);
		}
	}
}
