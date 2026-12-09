using System;

namespace Epic.OnlineServices.AntiCheatCommon
{
	public struct RegisterEventParamDef
	{
		public Utf8String ParamName { readonly get; set; }

		public AntiCheatCommonEventParamType ParamType { readonly get; set; }

		internal void Set(ref RegisterEventParamDefInternal other)
		{
			this.ParamName = other.ParamName;
			this.ParamType = other.ParamType;
		}
	}
}
