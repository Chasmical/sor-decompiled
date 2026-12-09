using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Mods
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct ModInfoInternal : IGettable<ModInfo>, ISettable<ModInfo>, IDisposable
	{
		private int m_ApiVersion;

		private int m_ModsCount;

		private IntPtr m_Mods;

		private ModEnumerationType m_Type;

		public ModIdentifier[] Mods
		{
			get
			{
				ModIdentifier[] array;
				Helper.Get<ModIdentifierInternal, ModIdentifier>(this.m_Mods, out array, this.m_ModsCount);
				return array;
			}
			set
			{
				Helper.Set<ModIdentifier, ModIdentifierInternal>(ref value, ref this.m_Mods, out this.m_ModsCount);
			}
		}

		public ModEnumerationType Type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.m_Type = value;
			}
		}

		public void Set(ref ModInfo other)
		{
			this.m_ApiVersion = 1;
			this.Mods = other.Mods;
			this.Type = other.Type;
		}

		public void Set(ref ModInfo? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 1;
				this.Mods = other.Value.Mods;
				this.Type = other.Value.Type;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_Mods);
		}

		public void Get(out ModInfo output)
		{
			output = default(ModInfo);
			output.Set(ref this);
		}
	}
}
