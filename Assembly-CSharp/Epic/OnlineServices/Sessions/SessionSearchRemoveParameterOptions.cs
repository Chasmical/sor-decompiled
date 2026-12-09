using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchRemoveParameterOptions
	{
		public Utf8String Key { readonly get; set; }

		public ComparisonOp ComparisonOp { readonly get; set; }
	}
}
