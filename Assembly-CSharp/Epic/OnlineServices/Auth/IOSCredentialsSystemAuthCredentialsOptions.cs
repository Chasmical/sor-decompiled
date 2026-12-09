using System;

namespace Epic.OnlineServices.Auth
{
	public struct IOSCredentialsSystemAuthCredentialsOptions
	{
		public IntPtr PresentationContextProviding { readonly get; set; }

		public IOSCreateBackgroundSnapshotView CreateBackgroundSnapshotView { readonly get; set; }

		public IntPtr CreateBackgroundSnapshotViewContext { readonly get; set; }

		internal void Set(ref IOSCredentialsSystemAuthCredentialsOptionsInternal other)
		{
			this.PresentationContextProviding = other.PresentationContextProviding;
			this.CreateBackgroundSnapshotViewContext = other.CreateBackgroundSnapshotViewContext;
		}
	}
}
