using System;

namespace Epic.OnlineServices.Reports
{
	public sealed class ReportsInterface : Handle
	{
		public const int ReportcontextMaxLength = 4096;

		public const int ReportmessageMaxLength = 512;

		public const int SendplayerbehaviorreportApiLatest = 2;

		public ReportsInterface()
		{
		}

		public ReportsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public void SendPlayerBehaviorReport(ref SendPlayerBehaviorReportOptions options, object clientData, OnSendPlayerBehaviorReportCompleteCallback completionDelegate)
		{
			SendPlayerBehaviorReportOptionsInternal sendPlayerBehaviorReportOptionsInternal = default(SendPlayerBehaviorReportOptionsInternal);
			sendPlayerBehaviorReportOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSendPlayerBehaviorReportCompleteCallbackInternal onSendPlayerBehaviorReportCompleteCallbackInternal = new OnSendPlayerBehaviorReportCompleteCallbackInternal(ReportsInterface.OnSendPlayerBehaviorReportCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSendPlayerBehaviorReportCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Reports_SendPlayerBehaviorReport(base.InnerHandle, ref sendPlayerBehaviorReportOptionsInternal, zero, onSendPlayerBehaviorReportCompleteCallbackInternal);
			Helper.Dispose<SendPlayerBehaviorReportOptionsInternal>(ref sendPlayerBehaviorReportOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnSendPlayerBehaviorReportCompleteCallbackInternal))]
		internal static void OnSendPlayerBehaviorReportCompleteCallbackInternalImplementation(ref SendPlayerBehaviorReportCompleteCallbackInfoInternal data)
		{
			OnSendPlayerBehaviorReportCompleteCallback onSendPlayerBehaviorReportCompleteCallback;
			SendPlayerBehaviorReportCompleteCallbackInfo sendPlayerBehaviorReportCompleteCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SendPlayerBehaviorReportCompleteCallbackInfoInternal, OnSendPlayerBehaviorReportCompleteCallback, SendPlayerBehaviorReportCompleteCallbackInfo>(ref data, out onSendPlayerBehaviorReportCompleteCallback, out sendPlayerBehaviorReportCompleteCallbackInfo))
			{
				onSendPlayerBehaviorReportCompleteCallback(ref sendPlayerBehaviorReportCompleteCallbackInfo);
			}
		}
	}
}
