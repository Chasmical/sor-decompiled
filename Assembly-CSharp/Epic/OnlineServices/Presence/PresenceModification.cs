using System;

namespace Epic.OnlineServices.Presence
{
	public sealed class PresenceModification : Handle
	{
		public const int PresencemodificationDatarecordidApiLatest = 1;

		public const int PresencemodificationDeletedataApiLatest = 1;

		public const int PresencemodificationJoininfoMaxLength = 255;

		public const int PresencemodificationSetdataApiLatest = 1;

		public const int PresencemodificationSetjoininfoApiLatest = 1;

		public const int PresencemodificationSetrawrichtextApiLatest = 1;

		public const int PresencemodificationSetstatusApiLatest = 1;

		public PresenceModification()
		{
		}

		public PresenceModification(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result DeleteData(ref PresenceModificationDeleteDataOptions options)
		{
			PresenceModificationDeleteDataOptionsInternal presenceModificationDeleteDataOptionsInternal = default(PresenceModificationDeleteDataOptionsInternal);
			presenceModificationDeleteDataOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_PresenceModification_DeleteData(base.InnerHandle, ref presenceModificationDeleteDataOptionsInternal);
			Helper.Dispose<PresenceModificationDeleteDataOptionsInternal>(ref presenceModificationDeleteDataOptionsInternal);
			return result;
		}

		public void Release()
		{
			Bindings.EOS_PresenceModification_Release(base.InnerHandle);
		}

		public Result SetData(ref PresenceModificationSetDataOptions options)
		{
			PresenceModificationSetDataOptionsInternal presenceModificationSetDataOptionsInternal = default(PresenceModificationSetDataOptionsInternal);
			presenceModificationSetDataOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_PresenceModification_SetData(base.InnerHandle, ref presenceModificationSetDataOptionsInternal);
			Helper.Dispose<PresenceModificationSetDataOptionsInternal>(ref presenceModificationSetDataOptionsInternal);
			return result;
		}

		public Result SetJoinInfo(ref PresenceModificationSetJoinInfoOptions options)
		{
			PresenceModificationSetJoinInfoOptionsInternal presenceModificationSetJoinInfoOptionsInternal = default(PresenceModificationSetJoinInfoOptionsInternal);
			presenceModificationSetJoinInfoOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_PresenceModification_SetJoinInfo(base.InnerHandle, ref presenceModificationSetJoinInfoOptionsInternal);
			Helper.Dispose<PresenceModificationSetJoinInfoOptionsInternal>(ref presenceModificationSetJoinInfoOptionsInternal);
			return result;
		}

		public Result SetRawRichText(ref PresenceModificationSetRawRichTextOptions options)
		{
			PresenceModificationSetRawRichTextOptionsInternal presenceModificationSetRawRichTextOptionsInternal = default(PresenceModificationSetRawRichTextOptionsInternal);
			presenceModificationSetRawRichTextOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_PresenceModification_SetRawRichText(base.InnerHandle, ref presenceModificationSetRawRichTextOptionsInternal);
			Helper.Dispose<PresenceModificationSetRawRichTextOptionsInternal>(ref presenceModificationSetRawRichTextOptionsInternal);
			return result;
		}

		public Result SetStatus(ref PresenceModificationSetStatusOptions options)
		{
			PresenceModificationSetStatusOptionsInternal presenceModificationSetStatusOptionsInternal = default(PresenceModificationSetStatusOptionsInternal);
			presenceModificationSetStatusOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_PresenceModification_SetStatus(base.InnerHandle, ref presenceModificationSetStatusOptionsInternal);
			Helper.Dispose<PresenceModificationSetStatusOptionsInternal>(ref presenceModificationSetStatusOptionsInternal);
			return result;
		}
	}
}
