using System;

namespace Epic.OnlineServices.RTCAudio
{
	public struct AudioBuffer
	{
		public short[] Frames { readonly get; set; }

		public uint SampleRate { readonly get; set; }

		public uint Channels { readonly get; set; }

		internal void Set(ref AudioBufferInternal other)
		{
			this.Frames = other.Frames;
			this.SampleRate = other.SampleRate;
			this.Channels = other.Channels;
		}
	}
}
