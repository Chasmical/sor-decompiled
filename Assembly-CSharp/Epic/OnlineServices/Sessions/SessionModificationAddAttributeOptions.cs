using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionModificationAddAttributeOptions
	{
		public AttributeData? SessionAttribute { readonly get; set; }

		public SessionAttributeAdvertisementType AdvertisementType { readonly get; set; }
	}
}
