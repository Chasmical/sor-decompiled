using System;

namespace Epic.OnlineServices.Ecom
{
	public struct CopyTransactionByIdOptions
	{
		public EpicAccountId LocalUserId { readonly get; set; }

		public Utf8String TransactionId { readonly get; set; }
	}
}
