using System;

namespace Epic.OnlineServices.Sessions
{
	public struct SessionDetailsAttribute
	{
		public AttributeData? Data { readonly get; set; }

		public SessionAttributeAdvertisementType AdvertisementType { readonly get; set; }

		internal void Set(ref SessionDetailsAttributeInternal other)
		{
			this.Data = other.Data;
			this.AdvertisementType = other.AdvertisementType;
		}
	}
}
