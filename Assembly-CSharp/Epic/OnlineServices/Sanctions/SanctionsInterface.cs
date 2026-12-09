using System;

namespace Epic.OnlineServices.Sanctions
{
	public sealed class SanctionsInterface : Handle
	{
		public const int CopyplayersanctionbyindexApiLatest = 1;

		public const int CreateplayersanctionappealApiLatest = 1;

		public const int GetplayersanctioncountApiLatest = 1;

		public const int PlayersanctionApiLatest = 2;

		public const int QueryactiveplayersanctionsApiLatest = 2;

		public SanctionsInterface()
		{
		}

		public SanctionsInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyPlayerSanctionByIndex(ref CopyPlayerSanctionByIndexOptions options, out PlayerSanction? outSanction)
		{
			CopyPlayerSanctionByIndexOptionsInternal copyPlayerSanctionByIndexOptionsInternal = default(CopyPlayerSanctionByIndexOptionsInternal);
			copyPlayerSanctionByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Sanctions_CopyPlayerSanctionByIndex(base.InnerHandle, ref copyPlayerSanctionByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyPlayerSanctionByIndexOptionsInternal>(ref copyPlayerSanctionByIndexOptionsInternal);
			Helper.Get<PlayerSanctionInternal, PlayerSanction>(zero, out outSanction);
			if (outSanction != null)
			{
				Bindings.EOS_Sanctions_PlayerSanction_Release(zero);
			}
			return result;
		}

		public void CreatePlayerSanctionAppeal(ref CreatePlayerSanctionAppealOptions options, object clientData, CreatePlayerSanctionAppealCallback completionDelegate)
		{
			CreatePlayerSanctionAppealOptionsInternal createPlayerSanctionAppealOptionsInternal = default(CreatePlayerSanctionAppealOptionsInternal);
			createPlayerSanctionAppealOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			CreatePlayerSanctionAppealCallbackInternal createPlayerSanctionAppealCallbackInternal = new CreatePlayerSanctionAppealCallbackInternal(SanctionsInterface.CreatePlayerSanctionAppealCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, createPlayerSanctionAppealCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sanctions_CreatePlayerSanctionAppeal(base.InnerHandle, ref createPlayerSanctionAppealOptionsInternal, zero, createPlayerSanctionAppealCallbackInternal);
			Helper.Dispose<CreatePlayerSanctionAppealOptionsInternal>(ref createPlayerSanctionAppealOptionsInternal);
		}

		public uint GetPlayerSanctionCount(ref GetPlayerSanctionCountOptions options)
		{
			GetPlayerSanctionCountOptionsInternal getPlayerSanctionCountOptionsInternal = default(GetPlayerSanctionCountOptionsInternal);
			getPlayerSanctionCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Sanctions_GetPlayerSanctionCount(base.InnerHandle, ref getPlayerSanctionCountOptionsInternal);
			Helper.Dispose<GetPlayerSanctionCountOptionsInternal>(ref getPlayerSanctionCountOptionsInternal);
			return num;
		}

		public void QueryActivePlayerSanctions(ref QueryActivePlayerSanctionsOptions options, object clientData, OnQueryActivePlayerSanctionsCallback completionDelegate)
		{
			QueryActivePlayerSanctionsOptionsInternal queryActivePlayerSanctionsOptionsInternal = default(QueryActivePlayerSanctionsOptionsInternal);
			queryActivePlayerSanctionsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryActivePlayerSanctionsCallbackInternal onQueryActivePlayerSanctionsCallbackInternal = new OnQueryActivePlayerSanctionsCallbackInternal(SanctionsInterface.OnQueryActivePlayerSanctionsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryActivePlayerSanctionsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Sanctions_QueryActivePlayerSanctions(base.InnerHandle, ref queryActivePlayerSanctionsOptionsInternal, zero, onQueryActivePlayerSanctionsCallbackInternal);
			Helper.Dispose<QueryActivePlayerSanctionsOptionsInternal>(ref queryActivePlayerSanctionsOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(CreatePlayerSanctionAppealCallbackInternal))]
		internal static void CreatePlayerSanctionAppealCallbackInternalImplementation(ref CreatePlayerSanctionAppealCallbackInfoInternal data)
		{
			CreatePlayerSanctionAppealCallback createPlayerSanctionAppealCallback;
			CreatePlayerSanctionAppealCallbackInfo createPlayerSanctionAppealCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<CreatePlayerSanctionAppealCallbackInfoInternal, CreatePlayerSanctionAppealCallback, CreatePlayerSanctionAppealCallbackInfo>(ref data, out createPlayerSanctionAppealCallback, out createPlayerSanctionAppealCallbackInfo))
			{
				createPlayerSanctionAppealCallback(ref createPlayerSanctionAppealCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryActivePlayerSanctionsCallbackInternal))]
		internal static void OnQueryActivePlayerSanctionsCallbackInternalImplementation(ref QueryActivePlayerSanctionsCallbackInfoInternal data)
		{
			OnQueryActivePlayerSanctionsCallback onQueryActivePlayerSanctionsCallback;
			QueryActivePlayerSanctionsCallbackInfo queryActivePlayerSanctionsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryActivePlayerSanctionsCallbackInfoInternal, OnQueryActivePlayerSanctionsCallback, QueryActivePlayerSanctionsCallbackInfo>(ref data, out onQueryActivePlayerSanctionsCallback, out queryActivePlayerSanctionsCallbackInfo))
			{
				onQueryActivePlayerSanctionsCallback(ref queryActivePlayerSanctionsCallbackInfo);
			}
		}
	}
}
