using System;

namespace Epic.OnlineServices.Metrics
{
	public sealed class MetricsInterface : Handle
	{
		public const int BeginplayersessionApiLatest = 1;

		public const int EndplayersessionApiLatest = 1;

		public MetricsInterface()
		{
		}

		public MetricsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result BeginPlayerSession(ref BeginPlayerSessionOptions options)
		{
			BeginPlayerSessionOptionsInternal beginPlayerSessionOptionsInternal = default(BeginPlayerSessionOptionsInternal);
			beginPlayerSessionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_Metrics_BeginPlayerSession(base.InnerHandle, ref beginPlayerSessionOptionsInternal);
			Helper.Dispose<BeginPlayerSessionOptionsInternal>(ref beginPlayerSessionOptionsInternal);
			return result;
		}

		public Result EndPlayerSession(ref EndPlayerSessionOptions options)
		{
			EndPlayerSessionOptionsInternal endPlayerSessionOptionsInternal = default(EndPlayerSessionOptionsInternal);
			endPlayerSessionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_Metrics_EndPlayerSession(base.InnerHandle, ref endPlayerSessionOptionsInternal);
			Helper.Dispose<EndPlayerSessionOptionsInternal>(ref endPlayerSessionOptionsInternal);
			return result;
		}
	}
}
