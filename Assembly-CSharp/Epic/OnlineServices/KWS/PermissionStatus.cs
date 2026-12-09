using System;

namespace Epic.OnlineServices.KWS
{
	public struct PermissionStatus
	{
		public Utf8String Name { readonly get; set; }

		public KWSPermissionStatus Status { readonly get; set; }

		internal void Set(ref PermissionStatusInternal other)
		{
			this.Name = other.Name;
			this.Status = other.Status;
		}
	}
}
