using System;

namespace Epic.OnlineServices.Connect
{
	public struct TransferDeviceIdAccountOptions
	{
		public ProductUserId PrimaryLocalUserId { readonly get; set; }

		public ProductUserId LocalDeviceUserId { readonly get; set; }

		public ProductUserId ProductUserIdToPreserve { readonly get; set; }
	}
}
