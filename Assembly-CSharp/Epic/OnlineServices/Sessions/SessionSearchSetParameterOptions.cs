using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionSearchSetParameterOptions
	{
		public AttributeData? Parameter { readonly get; set; }

		public ComparisonOp ComparisonOp { readonly get; set; }
	}
}
