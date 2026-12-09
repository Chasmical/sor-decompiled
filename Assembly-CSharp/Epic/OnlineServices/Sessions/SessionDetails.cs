using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class SessionDetails : Handle
	{
		public const int SessiondetailsAttributeApiLatest = 1;

		public const int SessiondetailsCopyinfoApiLatest = 1;

		public const int SessiondetailsCopysessionattributebyindexApiLatest = 1;

		public const int SessiondetailsCopysessionattributebykeyApiLatest = 1;

		public const int SessiondetailsGetsessionattributecountApiLatest = 1;

		public const int SessiondetailsInfoApiLatest = 2;

		public const int SessiondetailsSettingsApiLatest = 4;

		public SessionDetails()
		{
		}

		public SessionDetails(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyInfo(ref SessionDetailsCopyInfoOptions options, out SessionDetailsInfo? outSessionInfo)
		{
			SessionDetailsCopyInfoOptionsInternal sessionDetailsCopyInfoOptionsInternal = default(SessionDetailsCopyInfoOptionsInternal);
			sessionDetailsCopyInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_SessionDetails_CopyInfo(base.InnerHandle, ref sessionDetailsCopyInfoOptionsInternal, ref zero);
			Helper.Dispose<SessionDetailsCopyInfoOptionsInternal>(ref sessionDetailsCopyInfoOptionsInternal);
			Helper.Get<SessionDetailsInfoInternal, SessionDetailsInfo>(zero, out outSessionInfo);
			if (outSessionInfo != null)
			{
				Bindings.EOS_SessionDetails_Info_Release(zero);
			}
			return result;
		}

		public Result CopySessionAttributeByIndex(ref SessionDetailsCopySessionAttributeByIndexOptions options, out SessionDetailsAttribute? outSessionAttribute)
		{
			SessionDetailsCopySessionAttributeByIndexOptionsInternal sessionDetailsCopySessionAttributeByIndexOptionsInternal = default(SessionDetailsCopySessionAttributeByIndexOptionsInternal);
			sessionDetailsCopySessionAttributeByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_SessionDetails_CopySessionAttributeByIndex(base.InnerHandle, ref sessionDetailsCopySessionAttributeByIndexOptionsInternal, ref zero);
			Helper.Dispose<SessionDetailsCopySessionAttributeByIndexOptionsInternal>(ref sessionDetailsCopySessionAttributeByIndexOptionsInternal);
			Helper.Get<SessionDetailsAttributeInternal, SessionDetailsAttribute>(zero, out outSessionAttribute);
			if (outSessionAttribute != null)
			{
				Bindings.EOS_SessionDetails_Attribute_Release(zero);
			}
			return result;
		}

		public Result CopySessionAttributeByKey(ref SessionDetailsCopySessionAttributeByKeyOptions options, out SessionDetailsAttribute? outSessionAttribute)
		{
			SessionDetailsCopySessionAttributeByKeyOptionsInternal sessionDetailsCopySessionAttributeByKeyOptionsInternal = default(SessionDetailsCopySessionAttributeByKeyOptionsInternal);
			sessionDetailsCopySessionAttributeByKeyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_SessionDetails_CopySessionAttributeByKey(base.InnerHandle, ref sessionDetailsCopySessionAttributeByKeyOptionsInternal, ref zero);
			Helper.Dispose<SessionDetailsCopySessionAttributeByKeyOptionsInternal>(ref sessionDetailsCopySessionAttributeByKeyOptionsInternal);
			Helper.Get<SessionDetailsAttributeInternal, SessionDetailsAttribute>(zero, out outSessionAttribute);
			if (outSessionAttribute != null)
			{
				Bindings.EOS_SessionDetails_Attribute_Release(zero);
			}
			return result;
		}

		public uint GetSessionAttributeCount(ref SessionDetailsGetSessionAttributeCountOptions options)
		{
			SessionDetailsGetSessionAttributeCountOptionsInternal sessionDetailsGetSessionAttributeCountOptionsInternal = default(SessionDetailsGetSessionAttributeCountOptionsInternal);
			sessionDetailsGetSessionAttributeCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_SessionDetails_GetSessionAttributeCount(base.InnerHandle, ref sessionDetailsGetSessionAttributeCountOptionsInternal);
			Helper.Dispose<SessionDetailsGetSessionAttributeCountOptionsInternal>(ref sessionDetailsGetSessionAttributeCountOptionsInternal);
			return num;
		}

		public void Release()
		{
			Bindings.EOS_SessionDetails_Release(base.InnerHandle);
		}
	}
}
