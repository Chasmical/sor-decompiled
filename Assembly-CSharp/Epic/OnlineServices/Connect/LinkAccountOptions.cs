using System;

namespace Epic.OnlineServices.Connect
{
	public struct LinkAccountOptions
	{
		public ProductUserId LocalUserId { readonly get; set; }

		public ContinuanceToken ContinuanceToken { readonly get; set; }
	}
}
