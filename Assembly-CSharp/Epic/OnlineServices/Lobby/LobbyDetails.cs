using System;

namespace Epic.OnlineServices.Lobby
{
	public sealed class LobbyDetails : Handle
	{
		public const int LobbydetailsCopyattributebyindexApiLatest = 1;

		public const int LobbydetailsCopyattributebykeyApiLatest = 1;

		public const int LobbydetailsCopyinfoApiLatest = 1;

		public const int LobbydetailsCopymemberattributebyindexApiLatest = 1;

		public const int LobbydetailsCopymemberattributebykeyApiLatest = 1;

		public const int LobbydetailsCopymemberinfoApiLatest = 1;

		public const int LobbydetailsGetattributecountApiLatest = 1;

		public const int LobbydetailsGetlobbyownerApiLatest = 1;

		public const int LobbydetailsGetmemberattributecountApiLatest = 1;

		public const int LobbydetailsGetmemberbyindexApiLatest = 1;

		public const int LobbydetailsGetmembercountApiLatest = 1;

		public const int LobbydetailsInfoApiLatest = 3;

		public const int LobbydetailsMemberinfoApiLatest = 1;

		public LobbyDetails()
		{
		}

		public LobbyDetails(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyAttributeByIndex(ref LobbyDetailsCopyAttributeByIndexOptions options, out Attribute? outAttribute)
		{
			LobbyDetailsCopyAttributeByIndexOptionsInternal lobbyDetailsCopyAttributeByIndexOptionsInternal = default(LobbyDetailsCopyAttributeByIndexOptionsInternal);
			lobbyDetailsCopyAttributeByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_LobbyDetails_CopyAttributeByIndex(base.InnerHandle, ref lobbyDetailsCopyAttributeByIndexOptionsInternal, ref zero);
			Helper.Dispose<LobbyDetailsCopyAttributeByIndexOptionsInternal>(ref lobbyDetailsCopyAttributeByIndexOptionsInternal);
			Helper.Get<AttributeInternal, Attribute>(zero, out outAttribute);
			if (outAttribute != null)
			{
				Bindings.EOS_Lobby_Attribute_Release(zero);
			}
			return result;
		}

		public Result CopyAttributeByKey(ref LobbyDetailsCopyAttributeByKeyOptions options, out Attribute? outAttribute)
		{
			LobbyDetailsCopyAttributeByKeyOptionsInternal lobbyDetailsCopyAttributeByKeyOptionsInternal = default(LobbyDetailsCopyAttributeByKeyOptionsInternal);
			lobbyDetailsCopyAttributeByKeyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_LobbyDetails_CopyAttributeByKey(base.InnerHandle, ref lobbyDetailsCopyAttributeByKeyOptionsInternal, ref zero);
			Helper.Dispose<LobbyDetailsCopyAttributeByKeyOptionsInternal>(ref lobbyDetailsCopyAttributeByKeyOptionsInternal);
			Helper.Get<AttributeInternal, Attribute>(zero, out outAttribute);
			if (outAttribute != null)
			{
				Bindings.EOS_Lobby_Attribute_Release(zero);
			}
			return result;
		}

		public Result CopyInfo(ref LobbyDetailsCopyInfoOptions options, out LobbyDetailsInfo? outLobbyDetailsInfo)
		{
			LobbyDetailsCopyInfoOptionsInternal lobbyDetailsCopyInfoOptionsInternal = default(LobbyDetailsCopyInfoOptionsInternal);
			lobbyDetailsCopyInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_LobbyDetails_CopyInfo(base.InnerHandle, ref lobbyDetailsCopyInfoOptionsInternal, ref zero);
			Helper.Dispose<LobbyDetailsCopyInfoOptionsInternal>(ref lobbyDetailsCopyInfoOptionsInternal);
			Helper.Get<LobbyDetailsInfoInternal, LobbyDetailsInfo>(zero, out outLobbyDetailsInfo);
			if (outLobbyDetailsInfo != null)
			{
				Bindings.EOS_LobbyDetails_Info_Release(zero);
			}
			return result;
		}

		public Result CopyMemberAttributeByIndex(ref LobbyDetailsCopyMemberAttributeByIndexOptions options, out Attribute? outAttribute)
		{
			LobbyDetailsCopyMemberAttributeByIndexOptionsInternal lobbyDetailsCopyMemberAttributeByIndexOptionsInternal = default(LobbyDetailsCopyMemberAttributeByIndexOptionsInternal);
			lobbyDetailsCopyMemberAttributeByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_LobbyDetails_CopyMemberAttributeByIndex(base.InnerHandle, ref lobbyDetailsCopyMemberAttributeByIndexOptionsInternal, ref zero);
			Helper.Dispose<LobbyDetailsCopyMemberAttributeByIndexOptionsInternal>(ref lobbyDetailsCopyMemberAttributeByIndexOptionsInternal);
			Helper.Get<AttributeInternal, Attribute>(zero, out outAttribute);
			if (outAttribute != null)
			{
				Bindings.EOS_Lobby_Attribute_Release(zero);
			}
			return result;
		}

		public Result CopyMemberAttributeByKey(ref LobbyDetailsCopyMemberAttributeByKeyOptions options, out Attribute? outAttribute)
		{
			LobbyDetailsCopyMemberAttributeByKeyOptionsInternal lobbyDetailsCopyMemberAttributeByKeyOptionsInternal = default(LobbyDetailsCopyMemberAttributeByKeyOptionsInternal);
			lobbyDetailsCopyMemberAttributeByKeyOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_LobbyDetails_CopyMemberAttributeByKey(base.InnerHandle, ref lobbyDetailsCopyMemberAttributeByKeyOptionsInternal, ref zero);
			Helper.Dispose<LobbyDetailsCopyMemberAttributeByKeyOptionsInternal>(ref lobbyDetailsCopyMemberAttributeByKeyOptionsInternal);
			Helper.Get<AttributeInternal, Attribute>(zero, out outAttribute);
			if (outAttribute != null)
			{
				Bindings.EOS_Lobby_Attribute_Release(zero);
			}
			return result;
		}

		public Result CopyMemberInfo(ref LobbyDetailsCopyMemberInfoOptions options, out LobbyDetailsMemberInfo? outLobbyDetailsMemberInfo)
		{
			LobbyDetailsCopyMemberInfoOptionsInternal lobbyDetailsCopyMemberInfoOptionsInternal = default(LobbyDetailsCopyMemberInfoOptionsInternal);
			lobbyDetailsCopyMemberInfoOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_LobbyDetails_CopyMemberInfo(base.InnerHandle, ref lobbyDetailsCopyMemberInfoOptionsInternal, ref zero);
			Helper.Dispose<LobbyDetailsCopyMemberInfoOptionsInternal>(ref lobbyDetailsCopyMemberInfoOptionsInternal);
			Helper.Get<LobbyDetailsMemberInfoInternal, LobbyDetailsMemberInfo>(zero, out outLobbyDetailsMemberInfo);
			if (outLobbyDetailsMemberInfo != null)
			{
				Bindings.EOS_LobbyDetails_MemberInfo_Release(zero);
			}
			return result;
		}

		public uint GetAttributeCount(ref LobbyDetailsGetAttributeCountOptions options)
		{
			LobbyDetailsGetAttributeCountOptionsInternal lobbyDetailsGetAttributeCountOptionsInternal = default(LobbyDetailsGetAttributeCountOptionsInternal);
			lobbyDetailsGetAttributeCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_LobbyDetails_GetAttributeCount(base.InnerHandle, ref lobbyDetailsGetAttributeCountOptionsInternal);
			Helper.Dispose<LobbyDetailsGetAttributeCountOptionsInternal>(ref lobbyDetailsGetAttributeCountOptionsInternal);
			return num;
		}

		public ProductUserId GetLobbyOwner(ref LobbyDetailsGetLobbyOwnerOptions options)
		{
			LobbyDetailsGetLobbyOwnerOptionsInternal lobbyDetailsGetLobbyOwnerOptionsInternal = default(LobbyDetailsGetLobbyOwnerOptionsInternal);
			lobbyDetailsGetLobbyOwnerOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_LobbyDetails_GetLobbyOwner(base.InnerHandle, ref lobbyDetailsGetLobbyOwnerOptionsInternal);
			Helper.Dispose<LobbyDetailsGetLobbyOwnerOptionsInternal>(ref lobbyDetailsGetLobbyOwnerOptionsInternal);
			ProductUserId productUserId;
			Helper.Get<ProductUserId>(intPtr, out productUserId);
			return productUserId;
		}

		public uint GetMemberAttributeCount(ref LobbyDetailsGetMemberAttributeCountOptions options)
		{
			LobbyDetailsGetMemberAttributeCountOptionsInternal lobbyDetailsGetMemberAttributeCountOptionsInternal = default(LobbyDetailsGetMemberAttributeCountOptionsInternal);
			lobbyDetailsGetMemberAttributeCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_LobbyDetails_GetMemberAttributeCount(base.InnerHandle, ref lobbyDetailsGetMemberAttributeCountOptionsInternal);
			Helper.Dispose<LobbyDetailsGetMemberAttributeCountOptionsInternal>(ref lobbyDetailsGetMemberAttributeCountOptionsInternal);
			return num;
		}

		public ProductUserId GetMemberByIndex(ref LobbyDetailsGetMemberByIndexOptions options)
		{
			LobbyDetailsGetMemberByIndexOptionsInternal lobbyDetailsGetMemberByIndexOptionsInternal = default(LobbyDetailsGetMemberByIndexOptionsInternal);
			lobbyDetailsGetMemberByIndexOptionsInternal.Set(ref options);
			IntPtr intPtr = Bindings.EOS_LobbyDetails_GetMemberByIndex(base.InnerHandle, ref lobbyDetailsGetMemberByIndexOptionsInternal);
			Helper.Dispose<LobbyDetailsGetMemberByIndexOptionsInternal>(ref lobbyDetailsGetMemberByIndexOptionsInternal);
			ProductUserId productUserId;
			Helper.Get<ProductUserId>(intPtr, out productUserId);
			return productUserId;
		}

		public uint GetMemberCount(ref LobbyDetailsGetMemberCountOptions options)
		{
			LobbyDetailsGetMemberCountOptionsInternal lobbyDetailsGetMemberCountOptionsInternal = default(LobbyDetailsGetMemberCountOptionsInternal);
			lobbyDetailsGetMemberCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_LobbyDetails_GetMemberCount(base.InnerHandle, ref lobbyDetailsGetMemberCountOptionsInternal);
			Helper.Dispose<LobbyDetailsGetMemberCountOptionsInternal>(ref lobbyDetailsGetMemberCountOptionsInternal);
			return num;
		}

		public void Release()
		{
			Bindings.EOS_LobbyDetails_Release(base.InnerHandle);
		}
	}
}
