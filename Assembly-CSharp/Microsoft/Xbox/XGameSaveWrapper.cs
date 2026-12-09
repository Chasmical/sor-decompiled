using System;
using System.Collections.Generic;
using XGamingRuntime;

namespace Microsoft.Xbox
{
	public class XGameSaveWrapper
	{
		private XUserHandle m_userHandle;

		private XGameSaveProviderHandle m_gameSaveProviderHandle;

		~XGameSaveWrapper()
		{
			SDK.XGameSaveCloseProvider(this.m_gameSaveProviderHandle);
			SDK.XUserCloseHandle(this.m_userHandle);
		}

		public void InitializeAsync(XUserHandle userHandle, string scid, XGameSaveWrapper.InitializeCallback callback)
		{
			int num = SDK.XUserDuplicateHandle(userHandle, out this.m_userHandle);
			if (HR.FAILED(num))
			{
				callback(num);
				return;
			}
			SDK.XGameSaveInitializeProviderAsync(this.m_userHandle, scid, false, delegate(int hresult, XGameSaveProviderHandle gameSaveProviderHandle)
			{
				this.m_gameSaveProviderHandle = gameSaveProviderHandle;
				callback(hresult);
			});
		}

		public void GetQuotaAsync(XGameSaveWrapper.GetQuotaCallback callback)
		{
			SDK.XGameSaveGetRemainingQuotaAsync(this.m_gameSaveProviderHandle, new XGameSaveGetRemainingQuotaCompleted(callback.Invoke));
		}

		public void QueryContainers(string containerNamePrefix, XGameSaveWrapper.QueryContainersCallback callback)
		{
			XGameSaveContainerInfo[] array;
			int num = SDK.XGameSaveEnumerateContainerInfoByName(this.m_gameSaveProviderHandle, containerNamePrefix, out array);
			string[] array2 = new string[0];
			if (HR.SUCCEEDED(num))
			{
				array2 = new string[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = array[i].Name;
				}
			}
			callback(num, array2);
		}

		public void QueryContainerBlobs(string containerName, XGameSaveWrapper.QueryBlobsCallback callback)
		{
			XGameSaveContainerHandle xgameSaveContainerHandle;
			int num = SDK.XGameSaveCreateContainer(this.m_gameSaveProviderHandle, containerName, out xgameSaveContainerHandle);
			if (HR.FAILED(num))
			{
				callback(num, new Dictionary<string, uint>());
			}
			XGameSaveBlobInfo[] array;
			num = SDK.XGameSaveEnumerateBlobInfo(xgameSaveContainerHandle, out array);
			Dictionary<string, uint> dictionary = new Dictionary<string, uint>();
			if (HR.SUCCEEDED(num))
			{
				for (int i = 0; i < array.Length; i++)
				{
					dictionary.Add(array[i].Name, array[i].Size);
				}
			}
			SDK.XGameSaveCloseContainer(xgameSaveContainerHandle);
			callback(num, dictionary);
		}

		public void Load(string containerName, string blobName, XGameSaveWrapper.LoadCallback callback)
		{
			XGameSaveContainerHandle containerHandle;
			int num = SDK.XGameSaveCreateContainer(this.m_gameSaveProviderHandle, containerName, out containerHandle);
			if (HR.FAILED(num))
			{
				callback(num, null);
			}
			string[] array = new string[] { blobName };
			SDK.XGameSaveReadBlobDataAsync(containerHandle, array, delegate(int hresult, XGameSaveBlob[] blobs)
			{
				byte[] array2 = null;
				if (HR.SUCCEEDED(hresult) && blobs.Length != 0)
				{
					array2 = blobs[0].Data;
				}
				SDK.XGameSaveCloseContainer(containerHandle);
				callback(hresult, array2);
			});
		}

		public void Save(string containerName, string blobName, byte[] blobData, XGameSaveWrapper.SaveCallback callback)
		{
			this.Update(containerName, new Dictionary<string, byte[]> { { blobName, blobData } }, null, new XGameSaveWrapper.UpdateCallback(callback.Invoke));
		}

		public void Delete(string containerName, XGameSaveWrapper.DeleteCallback callback)
		{
			SDK.XGameSaveDeleteContainerAsync(this.m_gameSaveProviderHandle, containerName, new XGameSaveDeleteContainerCompleted(callback.Invoke));
		}

		public void Delete(string containerName, string blobName, XGameSaveWrapper.DeleteCallback callback)
		{
			this.Delete(containerName, new string[] { blobName }, callback);
		}

		public void Delete(string containerName, string[] blobNames, XGameSaveWrapper.DeleteCallback callback)
		{
			this.Update(containerName, null, blobNames, new XGameSaveWrapper.UpdateCallback(callback.Invoke));
		}

		private void Update(string containerName, IDictionary<string, byte[]> blobsToSave, IList<string> blobsToDelete, XGameSaveWrapper.UpdateCallback callback)
		{
			XGameSaveContainerHandle containerHandle;
			int num = SDK.XGameSaveCreateContainer(this.m_gameSaveProviderHandle, containerName, out containerHandle);
			if (HR.FAILED(num))
			{
				callback(num);
			}
			XGameSaveUpdateHandle updateHandle;
			num = SDK.XGameSaveCreateUpdate(containerHandle, null, out updateHandle);
			if (HR.FAILED(num))
			{
				SDK.XGameSaveCloseContainer(containerHandle);
				callback(num);
			}
			if (blobsToSave != null)
			{
				foreach (KeyValuePair<string, byte[]> keyValuePair in blobsToSave)
				{
					num = SDK.XGameSaveSubmitBlobWrite(updateHandle, keyValuePair.Key, keyValuePair.Value);
					if (HR.FAILED(num))
					{
						SDK.XGameSaveCloseUpdateHandle(updateHandle);
						SDK.XGameSaveCloseContainer(containerHandle);
						callback(num);
					}
				}
			}
			if (blobsToDelete != null)
			{
				foreach (string text in blobsToDelete)
				{
					num = SDK.XGameSaveSubmitBlobDelete(updateHandle, text);
					if (HR.FAILED(num))
					{
						SDK.XGameSaveCloseUpdateHandle(updateHandle);
						SDK.XGameSaveCloseContainer(containerHandle);
						callback(num);
					}
				}
			}
			SDK.XGameSaveSubmitUpdateAsync(updateHandle, delegate(int hresult)
			{
				SDK.XGameSaveCloseUpdateHandle(updateHandle);
				SDK.XGameSaveCloseContainer(containerHandle);
				callback(hresult);
			});
		}

		public delegate void InitializeCallback(int hresult);

		public delegate void GetQuotaCallback(int hresult, long remainingQuota);

		public delegate void QueryContainersCallback(int hresult, string[] containerNames);

		public delegate void QueryBlobsCallback(int hresult, Dictionary<string, uint> blobInfos);

		public delegate void LoadCallback(int hresult, byte[] blobData);

		public delegate void SaveCallback(int hresult);

		public delegate void DeleteCallback(int hresult);

		private delegate void UpdateCallback(int hresult);
	}
}
