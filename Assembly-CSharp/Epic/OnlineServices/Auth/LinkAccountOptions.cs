using System;

namespace Epic.OnlineServices.Auth
{
	public struct LinkAccountOptions
	{
		public LinkAccountFlags LinkAccountFlags { readonly get; set; }

		public ContinuanceToken ContinuanceToken { readonly get; set; }

		public EpicAccountId LocalUserId { readonly get; set; }
	}
}
