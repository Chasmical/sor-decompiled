using System;

namespace Epic.OnlineServices.Lobby
{
	public sealed class LobbyModification : Handle
	{
		public const int LobbymodificationAddattributeApiLatest = 2;

		public const int LobbymodificationAddmemberattributeApiLatest = 2;

		public const int LobbymodificationMaxAttributeLength = 64;

		public const int LobbymodificationMaxAttributes = 64;

		public const int LobbymodificationRemoveattributeApiLatest = 1;

		public const int LobbymodificationRemovememberattributeApiLatest = 1;

		public const int LobbymodificationSetallowedplatformidsApiLatest = 1;

		public const int LobbymodificationSetbucketidApiLatest = 1;

		public const int LobbymodificationSetinvitesallowedApiLatest = 1;

		public const int LobbymodificationSetmaxmembersApiLatest = 1;

		public const int LobbymodificationSetpermissionlevelApiLatest = 1;

		public LobbyModification()
		{
		}

		public LobbyModification(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result AddAttribute(ref LobbyModificationAddAttributeOptions options)
		{
			LobbyModificationAddAttributeOptionsInternal lobbyModificationAddAttributeOptionsInternal = default(LobbyModificationAddAttributeOptionsInternal);
			lobbyModificationAddAttributeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_AddAttribute(base.InnerHandle, ref lobbyModificationAddAttributeOptionsInternal);
			Helper.Dispose<LobbyModificationAddAttributeOptionsInternal>(ref lobbyModificationAddAttributeOptionsInternal);
			return result;
		}

		public Result AddMemberAttribute(ref LobbyModificationAddMemberAttributeOptions options)
		{
			LobbyModificationAddMemberAttributeOptionsInternal lobbyModificationAddMemberAttributeOptionsInternal = default(LobbyModificationAddMemberAttributeOptionsInternal);
			lobbyModificationAddMemberAttributeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_AddMemberAttribute(base.InnerHandle, ref lobbyModificationAddMemberAttributeOptionsInternal);
			Helper.Dispose<LobbyModificationAddMemberAttributeOptionsInternal>(ref lobbyModificationAddMemberAttributeOptionsInternal);
			return result;
		}

		public void Release()
		{
			Bindings.EOS_LobbyModification_Release(base.InnerHandle);
		}

		public Result RemoveAttribute(ref LobbyModificationRemoveAttributeOptions options)
		{
			LobbyModificationRemoveAttributeOptionsInternal lobbyModificationRemoveAttributeOptionsInternal = default(LobbyModificationRemoveAttributeOptionsInternal);
			lobbyModificationRemoveAttributeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_RemoveAttribute(base.InnerHandle, ref lobbyModificationRemoveAttributeOptionsInternal);
			Helper.Dispose<LobbyModificationRemoveAttributeOptionsInternal>(ref lobbyModificationRemoveAttributeOptionsInternal);
			return result;
		}

		public Result RemoveMemberAttribute(ref LobbyModificationRemoveMemberAttributeOptions options)
		{
			LobbyModificationRemoveMemberAttributeOptionsInternal lobbyModificationRemoveMemberAttributeOptionsInternal = default(LobbyModificationRemoveMemberAttributeOptionsInternal);
			lobbyModificationRemoveMemberAttributeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_RemoveMemberAttribute(base.InnerHandle, ref lobbyModificationRemoveMemberAttributeOptionsInternal);
			Helper.Dispose<LobbyModificationRemoveMemberAttributeOptionsInternal>(ref lobbyModificationRemoveMemberAttributeOptionsInternal);
			return result;
		}

		public Result SetAllowedPlatformIds(ref LobbyModificationSetAllowedPlatformIdsOptions options)
		{
			LobbyModificationSetAllowedPlatformIdsOptionsInternal lobbyModificationSetAllowedPlatformIdsOptionsInternal = default(LobbyModificationSetAllowedPlatformIdsOptionsInternal);
			lobbyModificationSetAllowedPlatformIdsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_SetAllowedPlatformIds(base.InnerHandle, ref lobbyModificationSetAllowedPlatformIdsOptionsInternal);
			Helper.Dispose<LobbyModificationSetAllowedPlatformIdsOptionsInternal>(ref lobbyModificationSetAllowedPlatformIdsOptionsInternal);
			return result;
		}

		public Result SetBucketId(ref LobbyModificationSetBucketIdOptions options)
		{
			LobbyModificationSetBucketIdOptionsInternal lobbyModificationSetBucketIdOptionsInternal = default(LobbyModificationSetBucketIdOptionsInternal);
			lobbyModificationSetBucketIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_SetBucketId(base.InnerHandle, ref lobbyModificationSetBucketIdOptionsInternal);
			Helper.Dispose<LobbyModificationSetBucketIdOptionsInternal>(ref lobbyModificationSetBucketIdOptionsInternal);
			return result;
		}

		public Result SetInvitesAllowed(ref LobbyModificationSetInvitesAllowedOptions options)
		{
			LobbyModificationSetInvitesAllowedOptionsInternal lobbyModificationSetInvitesAllowedOptionsInternal = default(LobbyModificationSetInvitesAllowedOptionsInternal);
			lobbyModificationSetInvitesAllowedOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_SetInvitesAllowed(base.InnerHandle, ref lobbyModificationSetInvitesAllowedOptionsInternal);
			Helper.Dispose<LobbyModificationSetInvitesAllowedOptionsInternal>(ref lobbyModificationSetInvitesAllowedOptionsInternal);
			return result;
		}

		public Result SetMaxMembers(ref LobbyModificationSetMaxMembersOptions options)
		{
			LobbyModificationSetMaxMembersOptionsInternal lobbyModificationSetMaxMembersOptionsInternal = default(LobbyModificationSetMaxMembersOptionsInternal);
			lobbyModificationSetMaxMembersOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_SetMaxMembers(base.InnerHandle, ref lobbyModificationSetMaxMembersOptionsInternal);
			Helper.Dispose<LobbyModificationSetMaxMembersOptionsInternal>(ref lobbyModificationSetMaxMembersOptionsInternal);
			return result;
		}

		public Result SetPermissionLevel(ref LobbyModificationSetPermissionLevelOptions options)
		{
			LobbyModificationSetPermissionLevelOptionsInternal lobbyModificationSetPermissionLevelOptionsInternal = default(LobbyModificationSetPermissionLevelOptionsInternal);
			lobbyModificationSetPermissionLevelOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_LobbyModification_SetPermissionLevel(base.InnerHandle, ref lobbyModificationSetPermissionLevelOptionsInternal);
			Helper.Dispose<LobbyModificationSetPermissionLevelOptionsInternal>(ref lobbyModificationSetPermissionLevelOptionsInternal);
			return result;
		}
	}
}
