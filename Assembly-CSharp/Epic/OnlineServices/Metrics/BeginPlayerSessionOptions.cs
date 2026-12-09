using System;

namespace Epic.OnlineServices.Metrics
{
	public struct BeginPlayerSessionOptions
	{
		public BeginPlayerSessionOptionsAccountId AccountId { readonly get; set; }

		public Utf8String DisplayName { readonly get; set; }

		public UserControllerType ControllerType { readonly get; set; }

		public Utf8String ServerIp { readonly get; set; }

		public Utf8String GameSessionId { readonly get; set; }
	}
}
