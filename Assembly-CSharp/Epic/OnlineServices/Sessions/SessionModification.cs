using System;

namespace Epic.OnlineServices.Sessions
{
	public sealed class SessionModification : Handle
	{
		public const int SessionmodificationAddattributeApiLatest = 2;

		public const int SessionmodificationMaxSessionAttributeLength = 64;

		public const int SessionmodificationMaxSessionAttributes = 64;

		public const int SessionmodificationMaxSessionidoverrideLength = 64;

		public const int SessionmodificationMinSessionidoverrideLength = 16;

		public const int SessionmodificationRemoveattributeApiLatest = 1;

		public const int SessionmodificationSetallowedplatformidsApiLatest = 1;

		public const int SessionmodificationSetbucketidApiLatest = 1;

		public const int SessionmodificationSethostaddressApiLatest = 1;

		public const int SessionmodificationSetinvitesallowedApiLatest = 1;

		public const int SessionmodificationSetjoininprogressallowedApiLatest = 1;

		public const int SessionmodificationSetmaxplayersApiLatest = 1;

		public const int SessionmodificationSetpermissionlevelApiLatest = 1;

		public SessionModification()
		{
		}

		public SessionModification(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result AddAttribute(ref SessionModificationAddAttributeOptions options)
		{
			SessionModificationAddAttributeOptionsInternal sessionModificationAddAttributeOptionsInternal = default(SessionModificationAddAttributeOptionsInternal);
			sessionModificationAddAttributeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_AddAttribute(base.InnerHandle, ref sessionModificationAddAttributeOptionsInternal);
			Helper.Dispose<SessionModificationAddAttributeOptionsInternal>(ref sessionModificationAddAttributeOptionsInternal);
			return result;
		}

		public void Release()
		{
			Bindings.EOS_SessionModification_Release(base.InnerHandle);
		}

		public Result RemoveAttribute(ref SessionModificationRemoveAttributeOptions options)
		{
			SessionModificationRemoveAttributeOptionsInternal sessionModificationRemoveAttributeOptionsInternal = default(SessionModificationRemoveAttributeOptionsInternal);
			sessionModificationRemoveAttributeOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_RemoveAttribute(base.InnerHandle, ref sessionModificationRemoveAttributeOptionsInternal);
			Helper.Dispose<SessionModificationRemoveAttributeOptionsInternal>(ref sessionModificationRemoveAttributeOptionsInternal);
			return result;
		}

		public Result SetAllowedPlatformIds(ref SessionModificationSetAllowedPlatformIdsOptions options)
		{
			SessionModificationSetAllowedPlatformIdsOptionsInternal sessionModificationSetAllowedPlatformIdsOptionsInternal = default(SessionModificationSetAllowedPlatformIdsOptionsInternal);
			sessionModificationSetAllowedPlatformIdsOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_SetAllowedPlatformIds(base.InnerHandle, ref sessionModificationSetAllowedPlatformIdsOptionsInternal);
			Helper.Dispose<SessionModificationSetAllowedPlatformIdsOptionsInternal>(ref sessionModificationSetAllowedPlatformIdsOptionsInternal);
			return result;
		}

		public Result SetBucketId(ref SessionModificationSetBucketIdOptions options)
		{
			SessionModificationSetBucketIdOptionsInternal sessionModificationSetBucketIdOptionsInternal = default(SessionModificationSetBucketIdOptionsInternal);
			sessionModificationSetBucketIdOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_SetBucketId(base.InnerHandle, ref sessionModificationSetBucketIdOptionsInternal);
			Helper.Dispose<SessionModificationSetBucketIdOptionsInternal>(ref sessionModificationSetBucketIdOptionsInternal);
			return result;
		}

		public Result SetHostAddress(ref SessionModificationSetHostAddressOptions options)
		{
			SessionModificationSetHostAddressOptionsInternal sessionModificationSetHostAddressOptionsInternal = default(SessionModificationSetHostAddressOptionsInternal);
			sessionModificationSetHostAddressOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_SetHostAddress(base.InnerHandle, ref sessionModificationSetHostAddressOptionsInternal);
			Helper.Dispose<SessionModificationSetHostAddressOptionsInternal>(ref sessionModificationSetHostAddressOptionsInternal);
			return result;
		}

		public Result SetInvitesAllowed(ref SessionModificationSetInvitesAllowedOptions options)
		{
			SessionModificationSetInvitesAllowedOptionsInternal sessionModificationSetInvitesAllowedOptionsInternal = default(SessionModificationSetInvitesAllowedOptionsInternal);
			sessionModificationSetInvitesAllowedOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_SetInvitesAllowed(base.InnerHandle, ref sessionModificationSetInvitesAllowedOptionsInternal);
			Helper.Dispose<SessionModificationSetInvitesAllowedOptionsInternal>(ref sessionModificationSetInvitesAllowedOptionsInternal);
			return result;
		}

		public Result SetJoinInProgressAllowed(ref SessionModificationSetJoinInProgressAllowedOptions options)
		{
			SessionModificationSetJoinInProgressAllowedOptionsInternal sessionModificationSetJoinInProgressAllowedOptionsInternal = default(SessionModificationSetJoinInProgressAllowedOptionsInternal);
			sessionModificationSetJoinInProgressAllowedOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_SetJoinInProgressAllowed(base.InnerHandle, ref sessionModificationSetJoinInProgressAllowedOptionsInternal);
			Helper.Dispose<SessionModificationSetJoinInProgressAllowedOptionsInternal>(ref sessionModificationSetJoinInProgressAllowedOptionsInternal);
			return result;
		}

		public Result SetMaxPlayers(ref SessionModificationSetMaxPlayersOptions options)
		{
			SessionModificationSetMaxPlayersOptionsInternal sessionModificationSetMaxPlayersOptionsInternal = default(SessionModificationSetMaxPlayersOptionsInternal);
			sessionModificationSetMaxPlayersOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_SetMaxPlayers(base.InnerHandle, ref sessionModificationSetMaxPlayersOptionsInternal);
			Helper.Dispose<SessionModificationSetMaxPlayersOptionsInternal>(ref sessionModificationSetMaxPlayersOptionsInternal);
			return result;
		}

		public Result SetPermissionLevel(ref SessionModificationSetPermissionLevelOptions options)
		{
			SessionModificationSetPermissionLevelOptionsInternal sessionModificationSetPermissionLevelOptionsInternal = default(SessionModificationSetPermissionLevelOptionsInternal);
			sessionModificationSetPermissionLevelOptionsInternal.Set(ref options);
			Result result = Bindings.EOS_SessionModification_SetPermissionLevel(base.InnerHandle, ref sessionModificationSetPermissionLevelOptionsInternal);
			Helper.Dispose<SessionModificationSetPermissionLevelOptionsInternal>(ref sessionModificationSetPermissionLevelOptionsInternal);
			return result;
		}
	}
}
