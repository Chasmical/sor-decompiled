using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.RTCAudio
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct AudioBufferInternal : IGettable<AudioBuffer>, ISettable<AudioBuffer>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_Frames;

		private uint m_FramesCount;

		private uint m_SampleRate;

		private uint m_Channels;

		public short[] Frames
		{
			get
			{
				short[] array;
				Helper.Get<short>(this.m_Frames, out array, this.m_FramesCount);
				return array;
			}
			set
			{
				Helper.Set<short>(value, ref this.m_Frames, out this.m_FramesCount);
			}
		}

		public uint SampleRate
		{
			get
			{
				return this.m_SampleRate;
			}
			set
			{
				this.m_SampleRate = value;
			}
		}

		public uint Channels
		{
			get
			{
				return this.m_Channels;
			}
			set
			{
				this.m_Channels = value;
			}
		}

		public void Set(ref AudioBuffer other)
		{
			this.m_ApiVersion = 1;
			this.Frames = other.Frames;
			this.SampleRate = other.SampleRate;
			this.Channels = other.Channels;
		}

		public void Set(ref AudioBuffer? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Frames = other.Value.Frames;
				this.SampleRate = other.Value.SampleRate;
				this.Channels = other.Value.Channels;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Frames);
		}

		public void Get(out AudioBuffer output)
		{
			output = default(AudioBuffer);
			output.Set(ref this);
		}
	}
}
