using System;
using System.Runtime.InteropServices;

namespace Epic.OnlineServices.Auth
{
	[StructLayout(LayoutKind.Sequential, Pack = 8)]
	internal struct IOSCredentialsSystemAuthCredentialsOptionsInternal : IGettable<IOSCredentialsSystemAuthCredentialsOptions>, ISettable<IOSCredentialsSystemAuthCredentialsOptions>, IDisposable
	{
		private int m_ApiVersion;

		private IntPtr m_PresentationContextProviding;

		private IntPtr m_CreateBackgroundSnapshotView;

		private IntPtr m_CreateBackgroundSnapshotViewContext;

		private static IOSCreateBackgroundSnapshotViewInternal s_CreateBackgroundSnapshotView;

		public IntPtr PresentationContextProviding
		{
			get
			{
				return this.m_PresentationContextProviding;
			}
			set
			{
				this.m_PresentationContextProviding = value;
			}
		}

		public static IOSCreateBackgroundSnapshotViewInternal CreateBackgroundSnapshotView
		{
			get
			{
				if (IOSCredentialsSystemAuthCredentialsOptionsInternal.s_CreateBackgroundSnapshotView == null)
				{
					IOSCredentialsSystemAuthCredentialsOptionsInternal.s_CreateBackgroundSnapshotView = new IOSCreateBackgroundSnapshotViewInternal(AuthInterface.IOSCreateBackgroundSnapshotViewInternalImplementation);
				}
				return IOSCredentialsSystemAuthCredentialsOptionsInternal.s_CreateBackgroundSnapshotView;
			}
		}

		public IntPtr CreateBackgroundSnapshotViewContext
		{
			get
			{
				return this.m_CreateBackgroundSnapshotViewContext;
			}
			set
			{
				this.m_CreateBackgroundSnapshotViewContext = value;
			}
		}

		public void Set(ref IOSCredentialsSystemAuthCredentialsOptions other)
		{
			this.m_ApiVersion = 2;
			this.PresentationContextProviding = other.PresentationContextProviding;
			this.m_CreateBackgroundSnapshotView = ((other.CreateBackgroundSnapshotView != null) ? Marshal.GetFunctionPointerForDelegate<IOSCreateBackgroundSnapshotViewInternal>(IOSCredentialsSystemAuthCredentialsOptionsInternal.CreateBackgroundSnapshotView) : IntPtr.Zero);
			this.CreateBackgroundSnapshotViewContext = other.CreateBackgroundSnapshotViewContext;
		}

		public void Set(ref IOSCredentialsSystemAuthCredentialsOptions? other)
		{
			if (other != null)
			{
				this.m_ApiVersion = 2;
				this.PresentationContextProviding = other.Value.PresentationContextProviding;
				this.m_CreateBackgroundSnapshotView = ((other.Value.CreateBackgroundSnapshotView != null) ? Marshal.GetFunctionPointerForDelegate<IOSCreateBackgroundSnapshotViewInternal>(IOSCredentialsSystemAuthCredentialsOptionsInternal.CreateBackgroundSnapshotView) : IntPtr.Zero);
				this.CreateBackgroundSnapshotViewContext = other.Value.CreateBackgroundSnapshotViewContext;
			}
		}

		public void Dispose()
		{
			Helper.Dispose(ref this.m_PresentationContextProviding);
			Helper.Dispose(ref this.m_CreateBackgroundSnapshotView);
			Helper.Dispose(ref this.m_CreateBackgroundSnapshotViewContext);
		}

		public void Get(out IOSCredentialsSystemAuthCredentialsOptions output)
		{
			output = default(IOSCredentialsSystemAuthCredentialsOptions);
			output.Set(ref this);
		}
	}
}
