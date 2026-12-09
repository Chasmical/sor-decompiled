using System;

namespace Epic.OnlineServices.ProgressionSnapshot
{
	public sealed class ProgressionSnapshotInterface : Handle
	{
		public const int AddprogressionApiLatest = 1;

		public const int BeginsnapshotApiLatest = 1;

		public const int DeletesnapshotApiLatest = 1;

		public const int EndsnapshotApiLatest = 1;

		public const int InvalidProgressionsnapshotid = 0;

		public const int SubmitsnapshotApiLatest = 1;

		public ProgressionSnapshotInterface()
		{
		}

		public ProgressionSnapshotInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result AddProgression(ref AddProgressionOptions options)
		{
			AddProgressionOptionsInternal addProgressionOptionsInternal = default(AddProgressionOptionsInternal);
			addProgressionOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_ProgressionSnapshot_AddProgression(base.InnerHandle, ref addProgressionOptionsInternal);
			Helper.Dispose<AddProgressionOptionsInternal>(ref addProgressionOptionsInternal);
			return result;
		}

		public Result BeginSnapshot(ref BeginSnapshotOptions options, out uint outSnapshotId)
		{
			BeginSnapshotOptionsInternal beginSnapshotOptionsInternal = default(BeginSnapshotOptionsInternal);
			beginSnapshotOptionsInternal.Set(ref options);
			outSnapshotId = Helper.GetDefault<uint>();
			Result result = Bindings.EOS_ProgressionSnapshot_BeginSnapshot(base.InnerHandle, ref beginSnapshotOptionsInternal, ref outSnapshotId);
			Helper.Dispose<BeginSnapshotOptionsInternal>(ref beginSnapshotOptionsInternal);
			return result;
		}

		public void DeleteSnapshot(ref DeleteSnapshotOptions options, object clientData, OnDeleteSnapshotCallback completionDelegate)
		{
			DeleteSnapshotOptionsInternal deleteSnapshotOptionsInternal = default(DeleteSnapshotOptionsInternal);
			deleteSnapshotOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDeleteSnapshotCallbackInternal onDeleteSnapshotCallbackInternal = new OnDeleteSnapshotCallbackInternal(ProgressionSnapshotInterface.OnDeleteSnapshotCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onDeleteSnapshotCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_ProgressionSnapshot_DeleteSnapshot(base.InnerHandle, ref deleteSnapshotOptionsInternal, zero, onDeleteSnapshotCallbackInternal);
			Helper.Dispose<DeleteSnapshotOptionsInternal>(ref deleteSnapshotOptionsInternal);
		}

		public Result EndSnapshot(ref EndSnapshotOptions options)
		{
			EndSnapshotOptionsInternal endSnapshotOptionsInternal = default(EndSnapshotOptionsInternal);
			endSnapshotOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_ProgressionSnapshot_EndSnapshot(base.InnerHandle, ref endSnapshotOptionsInternal);
			Helper.Dispose<EndSnapshotOptionsInternal>(ref endSnapshotOptionsInternal);
			return result;
		}

		public void SubmitSnapshot(ref SubmitSnapshotOptions options, object clientData, OnSubmitSnapshotCallback completionDelegate)
		{
			SubmitSnapshotOptionsInternal submitSnapshotOptionsInternal = default(SubmitSnapshotOptionsInternal);
			submitSnapshotOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnSubmitSnapshotCallbackInternal onSubmitSnapshotCallbackInternal = new OnSubmitSnapshotCallbackInternal(ProgressionSnapshotInterface.OnSubmitSnapshotCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onSubmitSnapshotCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_ProgressionSnapshot_SubmitSnapshot(base.InnerHandle, ref submitSnapshotOptionsInternal, zero, onSubmitSnapshotCallbackInternal);
			Helper.Dispose<SubmitSnapshotOptionsInternal>(ref submitSnapshotOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnDeleteSnapshotCallbackInternal))]
		internal static void OnDeleteSnapshotCallbackInternalImplementation(ref DeleteSnapshotCallbackInfoInternal data)
		{
			OnDeleteSnapshotCallback onDeleteSnapshotCallback;
			DeleteSnapshotCallbackInfo deleteSnapshotCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<DeleteSnapshotCallbackInfoInternal, OnDeleteSnapshotCallback, DeleteSnapshotCallbackInfo>(ref data, out onDeleteSnapshotCallback, out deleteSnapshotCallbackInfo))
			{
				onDeleteSnapshotCallback(ref deleteSnapshotCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnSubmitSnapshotCallbackInternal))]
		internal static void OnSubmitSnapshotCallbackInternalImplementation(ref SubmitSnapshotCallbackInfoInternal data)
		{
			OnSubmitSnapshotCallback onSubmitSnapshotCallback;
			SubmitSnapshotCallbackInfo submitSnapshotCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<SubmitSnapshotCallbackInfoInternal, OnSubmitSnapshotCallback, SubmitSnapshotCallbackInfo>(ref data, out onSubmitSnapshotCallback, out submitSnapshotCallbackInfo))
			{
				onSubmitSnapshotCallback(ref submitSnapshotCallbackInfo);
			}
		}
	}
}
