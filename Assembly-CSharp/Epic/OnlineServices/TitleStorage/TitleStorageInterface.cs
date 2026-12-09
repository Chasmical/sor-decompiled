using System;

namespace Epic.OnlineServices.TitleStorage
{
	public sealed class TitleStorageInterface : Handle
	{
		public const int CopyfilemetadataatindexApiLatest = 1;

		public const int CopyfilemetadataatindexoptionsApiLatest = 1;

		public const int CopyfilemetadatabyfilenameApiLatest = 1;

		public const int CopyfilemetadatabyfilenameoptionsApiLatest = 1;

		public const int DeletecacheApiLatest = 1;

		public const int DeletecacheoptionsApiLatest = 1;

		public const int FilemetadataApiLatest = 2;

		public const int FilenameMaxLengthBytes = 64;

		public const int GetfilemetadatacountApiLatest = 1;

		public const int GetfilemetadatacountoptionsApiLatest = 1;

		public const int QueryfileApiLatest = 1;

		public const int QueryfilelistApiLatest = 1;

		public const int QueryfilelistoptionsApiLatest = 1;

		public const int QueryfileoptionsApiLatest = 1;

		public const int ReadfileApiLatest = 2;

		public const int ReadfileoptionsApiLatest = 2;

		public TitleStorageInterface()
		{
		}

		public TitleStorageInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyFileMetadataAtIndex(ref CopyFileMetadataAtIndexOptions options, out FileMetadata? outMetadata)
		{
			CopyFileMetadataAtIndexOptionsInternal copyFileMetadataAtIndexOptionsInternal = default(CopyFileMetadataAtIndexOptionsInternal);
			copyFileMetadataAtIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_TitleStorage_CopyFileMetadataAtIndex(base.InnerHandle, ref copyFileMetadataAtIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyFileMetadataAtIndexOptionsInternal>(ref copyFileMetadataAtIndexOptionsInternal);
			Helper.Get<FileMetadataInternal, FileMetadata>(zero, out outMetadata);
			if (outMetadata != null)
			{
				Bindings.EOS_TitleStorage_FileMetadata_Release(zero);
			}
			return result;
		}

		public Result CopyFileMetadataByFilename(ref CopyFileMetadataByFilenameOptions options, out FileMetadata? outMetadata)
		{
			CopyFileMetadataByFilenameOptionsInternal copyFileMetadataByFilenameOptionsInternal = default(CopyFileMetadataByFilenameOptionsInternal);
			copyFileMetadataByFilenameOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_TitleStorage_CopyFileMetadataByFilename(base.InnerHandle, ref copyFileMetadataByFilenameOptionsInternal, ref zero);
			Helper.Dispose<CopyFileMetadataByFilenameOptionsInternal>(ref copyFileMetadataByFilenameOptionsInternal);
			Helper.Get<FileMetadataInternal, FileMetadata>(zero, out outMetadata);
			if (outMetadata != null)
			{
				Bindings.EOS_TitleStorage_FileMetadata_Release(zero);
			}
			return result;
		}

		public Result DeleteCache(ref DeleteCacheOptions options, object clientData, OnDeleteCacheCompleteCallback completionCallback)
		{
			DeleteCacheOptionsInternal deleteCacheOptionsInternal = default(DeleteCacheOptionsInternal);
			deleteCacheOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnDeleteCacheCompleteCallbackInternal onDeleteCacheCompleteCallbackInternal = new OnDeleteCacheCompleteCallbackInternal(TitleStorageInterface.OnDeleteCacheCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionCallback, onDeleteCacheCompleteCallbackInternal, Array.Empty<Delegate>());
			Result result = Bindings.EOS_TitleStorage_DeleteCache(base.InnerHandle, ref deleteCacheOptionsInternal, zero, onDeleteCacheCompleteCallbackInternal);
			Helper.Dispose<DeleteCacheOptionsInternal>(ref deleteCacheOptionsInternal);
			return result;
		}

		public uint GetFileMetadataCount(ref GetFileMetadataCountOptions options)
		{
			GetFileMetadataCountOptionsInternal getFileMetadataCountOptionsInternal = default(GetFileMetadataCountOptionsInternal);
			getFileMetadataCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_TitleStorage_GetFileMetadataCount(base.InnerHandle, ref getFileMetadataCountOptionsInternal);
			Helper.Dispose<GetFileMetadataCountOptionsInternal>(ref getFileMetadataCountOptionsInternal);
			return num;
		}

		public void QueryFile(ref QueryFileOptions options, object clientData, OnQueryFileCompleteCallback completionCallback)
		{
			QueryFileOptionsInternal queryFileOptionsInternal = default(QueryFileOptionsInternal);
			queryFileOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryFileCompleteCallbackInternal onQueryFileCompleteCallbackInternal = new OnQueryFileCompleteCallbackInternal(TitleStorageInterface.OnQueryFileCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionCallback, onQueryFileCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_TitleStorage_QueryFile(base.InnerHandle, ref queryFileOptionsInternal, zero, onQueryFileCompleteCallbackInternal);
			Helper.Dispose<QueryFileOptionsInternal>(ref queryFileOptionsInternal);
		}

		public void QueryFileList(ref QueryFileListOptions options, object clientData, OnQueryFileListCompleteCallback completionCallback)
		{
			QueryFileListOptionsInternal queryFileListOptionsInternal = default(QueryFileListOptionsInternal);
			queryFileListOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryFileListCompleteCallbackInternal onQueryFileListCompleteCallbackInternal = new OnQueryFileListCompleteCallbackInternal(TitleStorageInterface.OnQueryFileListCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionCallback, onQueryFileListCompleteCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_TitleStorage_QueryFileList(base.InnerHandle, ref queryFileListOptionsInternal, zero, onQueryFileListCompleteCallbackInternal);
			Helper.Dispose<QueryFileListOptionsInternal>(ref queryFileListOptionsInternal);
		}

		public TitleStorageFileTransferRequest ReadFile(ref ReadFileOptions options, object clientData, OnReadFileCompleteCallback completionCallback)
		{
			ReadFileOptionsInternal readFileOptionsInternal = default(ReadFileOptionsInternal);
			readFileOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnReadFileCompleteCallbackInternal onReadFileCompleteCallbackInternal = new OnReadFileCompleteCallbackInternal(TitleStorageInterface.OnReadFileCompleteCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionCallback, onReadFileCompleteCallbackInternal, new Delegate[]
			{
				options.ReadFileDataCallback,
				ReadFileOptionsInternal.ReadFileDataCallback,
				options.FileTransferProgressCallback,
				ReadFileOptionsInternal.FileTransferProgressCallback
			});
			IntPtr intPtr = Bindings.EOS_TitleStorage_ReadFile(base.InnerHandle, ref readFileOptionsInternal, zero, onReadFileCompleteCallbackInternal);
			Helper.Dispose<ReadFileOptionsInternal>(ref readFileOptionsInternal);
			TitleStorageFileTransferRequest titleStorageFileTransferRequest;
			Helper.Get<TitleStorageFileTransferRequest>(intPtr, out titleStorageFileTransferRequest);
			return titleStorageFileTransferRequest;
		}

		[MonoPInvokeCallback(typeof(OnDeleteCacheCompleteCallbackInternal))]
		internal static void OnDeleteCacheCompleteCallbackInternalImplementation(ref DeleteCacheCallbackInfoInternal data)
		{
			OnDeleteCacheCompleteCallback onDeleteCacheCompleteCallback;
			DeleteCacheCallbackInfo deleteCacheCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<DeleteCacheCallbackInfoInternal, OnDeleteCacheCompleteCallback, DeleteCacheCallbackInfo>(ref data, out onDeleteCacheCompleteCallback, out deleteCacheCallbackInfo))
			{
				onDeleteCacheCompleteCallback(ref deleteCacheCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnFileTransferProgressCallbackInternal))]
		internal static void OnFileTransferProgressCallbackInternalImplementation(ref FileTransferProgressCallbackInfoInternal data)
		{
			OnFileTransferProgressCallback onFileTransferProgressCallback;
			FileTransferProgressCallbackInfo fileTransferProgressCallbackInfo;
			if (Helper.TryGetStructCallback<FileTransferProgressCallbackInfoInternal, OnFileTransferProgressCallback, FileTransferProgressCallbackInfo>(ref data, out onFileTransferProgressCallback, out fileTransferProgressCallbackInfo))
			{
				onFileTransferProgressCallback(ref fileTransferProgressCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryFileCompleteCallbackInternal))]
		internal static void OnQueryFileCompleteCallbackInternalImplementation(ref QueryFileCallbackInfoInternal data)
		{
			OnQueryFileCompleteCallback onQueryFileCompleteCallback;
			QueryFileCallbackInfo queryFileCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryFileCallbackInfoInternal, OnQueryFileCompleteCallback, QueryFileCallbackInfo>(ref data, out onQueryFileCompleteCallback, out queryFileCallbackInfo))
			{
				onQueryFileCompleteCallback(ref queryFileCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryFileListCompleteCallbackInternal))]
		internal static void OnQueryFileListCompleteCallbackInternalImplementation(ref QueryFileListCallbackInfoInternal data)
		{
			OnQueryFileListCompleteCallback onQueryFileListCompleteCallback;
			QueryFileListCallbackInfo queryFileListCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryFileListCallbackInfoInternal, OnQueryFileListCompleteCallback, QueryFileListCallbackInfo>(ref data, out onQueryFileListCompleteCallback, out queryFileListCallbackInfo))
			{
				onQueryFileListCompleteCallback(ref queryFileListCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnReadFileCompleteCallbackInternal))]
		internal static void OnReadFileCompleteCallbackInternalImplementation(ref ReadFileCallbackInfoInternal data)
		{
			OnReadFileCompleteCallback onReadFileCompleteCallback;
			ReadFileCallbackInfo readFileCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<ReadFileCallbackInfoInternal, OnReadFileCompleteCallback, ReadFileCallbackInfo>(ref data, out onReadFileCompleteCallback, out readFileCallbackInfo))
			{
				onReadFileCompleteCallback(ref readFileCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnReadFileDataCallbackInternal))]
		internal static ReadResult OnReadFileDataCallbackInternalImplementation(ref ReadFileDataCallbackInfoInternal data)
		{
			OnReadFileDataCallback onReadFileDataCallback;
			ReadFileDataCallbackInfo readFileDataCallbackInfo;
			if (Helper.TryGetStructCallback<ReadFileDataCallbackInfoInternal, OnReadFileDataCallback, ReadFileDataCallbackInfo>(ref data, out onReadFileDataCallback, out readFileDataCallbackInfo))
			{
				return onReadFileDataCallback(ref readFileDataCallbackInfo);
			}
			return Helper.GetDefault<ReadResult>();
		}
	}
}
