using System;

namespace Epic.OnlineServices.Mods
{
	public sealed class ModsInterface : Handle
	{
		public const int CopymodinfoApiLatest = 1;

		public const int EnumeratemodsApiLatest = 1;

		public const int InstallmodApiLatest = 1;

		public const int ModIdentifierApiLatest = 1;

		public const int ModinfoApiLatest = 1;

		public const int UninstallmodApiLatest = 1;

		public const int UpdatemodApiLatest = 1;

		public ModsInterface()
		{
		}

		public ModsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyModInfo(ref CopyModInfoOptions options, out ModInfo? outEnumeratedMods)
		{
			CopyModInfoOptionsInternal copyModInfoOptionsInternal = default(CopyModInfoOptionsInternal);
			copyModInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Mods_CopyModInfo(base.InnerHandle, ref copyModInfoOptionsInternal, ref zero);
			Helper.Dispose<CopyModInfoOptionsInternal>(ref copyModInfoOptionsInternal);
			Helper.Get<ModInfoInternal, ModInfo>(zero, out outEnumeratedMods);
			if (outEnumeratedMods != null)
			{
				Bindings.EOS_Mods_ModInfo_Release(zero);
			}
			return result;
		}

		public void EnumerateMods(ref EnumerateModsOptions options, object clientData, OnEnumerateModsCallback completionDelegate)
		{
			EnumerateModsOptionsInternal enumerateModsOptionsInternal = default(EnumerateModsOptionsInternal);
			enumerateModsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnEnumerateModsCallbackInternal onEnumerateModsCallbackInternal = new OnEnumerateModsCallbackInternal(ModsInterface.OnEnumerateModsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onEnumerateModsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Mods_EnumerateMods(base.InnerHandle, ref enumerateModsOptionsInternal, zero, onEnumerateModsCallbackInternal);
			Helper.Dispose<EnumerateModsOptionsInternal>(ref enumerateModsOptionsInternal);
		}

		public void InstallMod(ref InstallModOptions options, object clientData, OnInstallModCallback completionDelegate)
		{
			InstallModOptionsInternal installModOptionsInternal = default(InstallModOptionsInternal);
			installModOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnInstallModCallbackInternal onInstallModCallbackInternal = new OnInstallModCallbackInternal(ModsInterface.OnInstallModCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onInstallModCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Mods_InstallMod(base.InnerHandle, ref installModOptionsInternal, zero, onInstallModCallbackInternal);
			Helper.Dispose<InstallModOptionsInternal>(ref installModOptionsInternal);
		}

		public void UninstallMod(ref UninstallModOptions options, object clientData, OnUninstallModCallback completionDelegate)
		{
			UninstallModOptionsInternal uninstallModOptionsInternal = default(UninstallModOptionsInternal);
			uninstallModOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUninstallModCallbackInternal onUninstallModCallbackInternal = new OnUninstallModCallbackInternal(ModsInterface.OnUninstallModCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUninstallModCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Mods_UninstallMod(base.InnerHandle, ref uninstallModOptionsInternal, zero, onUninstallModCallbackInternal);
			Helper.Dispose<UninstallModOptionsInternal>(ref uninstallModOptionsInternal);
		}

		public void UpdateMod(ref UpdateModOptions options, object clientData, OnUpdateModCallback completionDelegate)
		{
			UpdateModOptionsInternal updateModOptionsInternal = default(UpdateModOptionsInternal);
			updateModOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnUpdateModCallbackInternal onUpdateModCallbackInternal = new OnUpdateModCallbackInternal(ModsInterface.OnUpdateModCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onUpdateModCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Mods_UpdateMod(base.InnerHandle, ref updateModOptionsInternal, zero, onUpdateModCallbackInternal);
			Helper.Dispose<UpdateModOptionsInternal>(ref updateModOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnEnumerateModsCallbackInternal))]
		internal static void OnEnumerateModsCallbackInternalImplementation(ref EnumerateModsCallbackInfoInternal data)
		{
			OnEnumerateModsCallback onEnumerateModsCallback;
			EnumerateModsCallbackInfo enumerateModsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<EnumerateModsCallbackInfoInternal, OnEnumerateModsCallback, EnumerateModsCallbackInfo>(ref data, out onEnumerateModsCallback, out enumerateModsCallbackInfo))
			{
				onEnumerateModsCallback(ref enumerateModsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnInstallModCallbackInternal))]
		internal static void OnInstallModCallbackInternalImplementation(ref InstallModCallbackInfoInternal data)
		{
			OnInstallModCallback onInstallModCallback;
			InstallModCallbackInfo installModCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<InstallModCallbackInfoInternal, OnInstallModCallback, InstallModCallbackInfo>(ref data, out onInstallModCallback, out installModCallbackInfo))
			{
				onInstallModCallback(ref installModCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUninstallModCallbackInternal))]
		internal static void OnUninstallModCallbackInternalImplementation(ref UninstallModCallbackInfoInternal data)
		{
			OnUninstallModCallback onUninstallModCallback;
			UninstallModCallbackInfo uninstallModCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UninstallModCallbackInfoInternal, OnUninstallModCallback, UninstallModCallbackInfo>(ref data, out onUninstallModCallback, out uninstallModCallbackInfo))
			{
				onUninstallModCallback(ref uninstallModCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnUpdateModCallbackInternal))]
		internal static void OnUpdateModCallbackInternalImplementation(ref UpdateModCallbackInfoInternal data)
		{
			OnUpdateModCallback onUpdateModCallback;
			UpdateModCallbackInfo updateModCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<UpdateModCallbackInfoInternal, OnUpdateModCallback, UpdateModCallbackInfo>(ref data, out onUpdateModCallback, out updateModCallbackInfo))
			{
				onUpdateModCallback(ref updateModCallbackInfo);
			}
		}
	}
}
