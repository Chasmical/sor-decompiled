using System;
using System.Text;

namespace Epic.OnlineServices.P2P
{
	public struct SocketId
	{
		public static readonly SocketId Empty;

		private const int MaxSocketNameLength = 32;

		private const int ApiVersionLength = 4;

		private const int NullTerminatorSpace = 1;

		private const int TotalSizeInBytes = 37;

		private bool m_CacheValid;

		private string m_CachedSocketName;

		internal byte[] m_AllBytes;

		internal byte[] m_SwapBuffer;

		public string SocketName
		{
			get
			{
				if (this.m_CacheValid)
				{
					return this.m_CachedSocketName;
				}
				if (this.m_AllBytes == null)
				{
					return null;
				}
				this.RebuildStringFromBuffer();
				return this.m_CachedSocketName;
			}
			set
			{
				this.m_CachedSocketName = value;
				if (value == null)
				{
					this.m_CacheValid = true;
					return;
				}
				this.EnsureStorage();
				int num = Math.Min(32, value.Length);
				Encoding.ASCII.GetBytes(value, 0, num, this.m_AllBytes, 4);
				this.m_AllBytes[num + 4] = 0;
				this.m_CacheValid = true;
			}
		}

		internal void Set(ref SocketIdInternal other)
		{
			this.SocketName = other.SocketName;
		}

		internal bool PrepareForUpdate()
		{
			bool cacheValid = this.m_CacheValid;
			this.m_CacheValid = false;
			this.EnsureStorage();
			this.CopyIdToSwapBuffer();
			return cacheValid;
		}

		internal void CheckIfChanged(bool wasCacheValid)
		{
			if (!wasCacheValid || this.m_SwapBuffer == null || this.m_AllBytes == null)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < this.m_SwapBuffer.Length; i++)
			{
				if (this.m_AllBytes[4 + i] != this.m_SwapBuffer[i])
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				this.m_CacheValid = true;
			}
		}

		private void RebuildStringFromBuffer()
		{
			this.EnsureStorage();
			int num = 4;
			while (num < this.m_AllBytes.Length && this.m_AllBytes[num] != 0)
			{
				num++;
			}
			this.m_CachedSocketName = Encoding.ASCII.GetString(this.m_AllBytes, 4, num - 4);
			this.m_CacheValid = true;
		}

		private void EnsureStorage()
		{
			if (this.m_AllBytes == null || this.m_AllBytes.Length < 37)
			{
				this.m_AllBytes = new byte[37];
				this.m_SwapBuffer = new byte[33];
				Array.Copy(BitConverter.GetBytes(1), 0, this.m_AllBytes, 0, 4);
			}
		}

		private void CopyIdToSwapBuffer()
		{
			Array.Copy(this.m_AllBytes, 4, this.m_SwapBuffer, 0, this.m_SwapBuffer.Length);
		}
	}
}
