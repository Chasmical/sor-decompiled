using System;

namespace Epic.OnlineServices.Lobby
{
	public struct LocalRTCOptions
	{
		public uint Flags { readonly get; set; }

		public bool UseManualAudioInput { readonly get; set; }

		public bool UseManualAudioOutput { readonly get; set; }

		public bool LocalAudioDeviceInputStartsMuted { readonly get; set; }

		internal void Set(ref LocalRTCOptionsInternal other)
		{
			this.Flags = other.Flags;
			this.UseManualAudioInput = other.UseManualAudioInput;
			this.UseManualAudioOutput = other.UseManualAudioOutput;
			this.LocalAudioDeviceInputStartsMuted = other.LocalAudioDeviceInputStartsMuted;
		}
	}
}
