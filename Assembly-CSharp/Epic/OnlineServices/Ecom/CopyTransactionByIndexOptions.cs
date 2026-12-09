using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyTransactionByIndexOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public uint TransactionIndex { readonly get; set; }
	}
}
