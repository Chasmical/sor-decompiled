using System;

namespace Epic.OnlineServices.Sessions
{
	public struct AttributeData
	{
		public Utf8String Key { readonly get; set; }

		public AttributeDataValue Value { readonly get; set; }

		internal void Set(ref AttributeDataInternal other)
		{
			this.Key = other.Key;
			this.Value = other.Value;
		}
	}
}
