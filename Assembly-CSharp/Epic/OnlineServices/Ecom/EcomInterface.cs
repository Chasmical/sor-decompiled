using System;

namespace Epic.OnlineServices.Ecom
{
	public sealed class EcomInterface : Handle
	{
		public const int CatalogitemApiLatest = 1;

		public const int CatalogitemEntitlementendtimestampUndefined = -1;

		public const int CatalogofferApiLatest = 5;

		public const int CatalogofferEffectivedatetimestampUndefined = -1;

		public const int CatalogofferExpirationtimestampUndefined = -1;

		public const int CatalogofferReleasedatetimestampUndefined = -1;

		public const int CatalogreleaseApiLatest = 1;

		public const int CheckoutApiLatest = 2;

		public const int CheckoutMaxEntries = 10;

		public const int CheckoutentryApiLatest = 1;

		public const int CopyentitlementbyidApiLatest = 2;

		public const int CopyentitlementbyindexApiLatest = 1;

		public const int CopyentitlementbynameandindexApiLatest = 1;

		public const int CopyitembyidApiLatest = 1;

		public const int CopyitemimageinfobyindexApiLatest = 1;

		public const int CopyitemreleasebyindexApiLatest = 1;

		public const int CopylastredeemedentitlementbyindexApiLatest = 1;

		public const int CopyofferbyidApiLatest = 3;

		public const int CopyofferbyindexApiLatest = 3;

		public const int CopyofferimageinfobyindexApiLatest = 1;

		public const int CopyofferitembyindexApiLatest = 1;

		public const int CopytransactionbyidApiLatest = 1;

		public const int CopytransactionbyindexApiLatest = 1;

		public const int EntitlementApiLatest = 2;

		public const int EntitlementEndtimestampUndefined = -1;

		public const int EntitlementidMaxLength = 32;

		public const int GetentitlementsbynamecountApiLatest = 1;

		public const int GetentitlementscountApiLatest = 1;

		public const int GetitemimageinfocountApiLatest = 1;

		public const int GetitemreleasecountApiLatest = 1;

		public const int GetlastredeemedentitlementscountApiLatest = 1;

		public const int GetoffercountApiLatest = 1;

		public const int GetofferimageinfocountApiLatest = 1;

		public const int GetofferitemcountApiLatest = 1;

		public const int GettransactioncountApiLatest = 1;

		public const int ItemownershipApiLatest = 1;

		public const int KeyimageinfoApiLatest = 1;

		public const int QueryentitlementsApiLatest = 3;

		public const int QueryentitlementsMaxEntitlementIds = 256;

		public const int QueryentitlementtokenApiLatest = 1;

		public const int QueryentitlementtokenMaxEntitlementIds = 32;

		public const int QueryoffersApiLatest = 1;

		public const int QueryownershipApiLatest = 2;

		public const int QueryownershipMaxCatalogIds = 400;

		public const int QueryownershipMaxSandboxIds = 10;

		public const int QueryownershipbysandboxidsoptionsApiLatest = 1;

		public const int QueryownershiptokenApiLatest = 2;

		public const int QueryownershiptokenMaxCatalogitemIds = 32;

		public const int RedeementitlementsApiLatest = 2;

		public const int RedeementitlementsMaxIds = 32;

		public const int TransactionidMaximumLength = 64;

		public EcomInterface()
		{
		}

		public EcomInterface(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public void Checkout(ref CheckoutOptions options, object clientData, OnCheckoutCallback completionDelegate)
		{
			CheckoutOptionsInternal checkoutOptionsInternal = default(CheckoutOptionsInternal);
			checkoutOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnCheckoutCallbackInternal onCheckoutCallbackInternal = new OnCheckoutCallbackInternal(EcomInterface.OnCheckoutCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onCheckoutCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_Checkout(base.InnerHandle, ref checkoutOptionsInternal, zero, onCheckoutCallbackInternal);
			Helper.Dispose<CheckoutOptionsInternal>(ref checkoutOptionsInternal);
		}

		public Result CopyEntitlementById(ref CopyEntitlementByIdOptions options, out Entitlement? outEntitlement)
		{
			CopyEntitlementByIdOptionsInternal copyEntitlementByIdOptionsInternal = default(CopyEntitlementByIdOptionsInternal);
			copyEntitlementByIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyEntitlementById(base.InnerHandle, ref copyEntitlementByIdOptionsInternal, ref zero);
			Helper.Dispose<CopyEntitlementByIdOptionsInternal>(ref copyEntitlementByIdOptionsInternal);
			Helper.Get<EntitlementInternal, Entitlement>(zero, out outEntitlement);
			if (outEntitlement != null)
			{
				Bindings.EOS_Ecom_Entitlement_Release(zero);
			}
			return result;
		}

		public Result CopyEntitlementByIndex(ref CopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
		{
			CopyEntitlementByIndexOptionsInternal copyEntitlementByIndexOptionsInternal = default(CopyEntitlementByIndexOptionsInternal);
			copyEntitlementByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyEntitlementByIndex(base.InnerHandle, ref copyEntitlementByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyEntitlementByIndexOptionsInternal>(ref copyEntitlementByIndexOptionsInternal);
			Helper.Get<EntitlementInternal, Entitlement>(zero, out outEntitlement);
			if (outEntitlement != null)
			{
				Bindings.EOS_Ecom_Entitlement_Release(zero);
			}
			return result;
		}

		public Result CopyEntitlementByNameAndIndex(ref CopyEntitlementByNameAndIndexOptions options, out Entitlement? outEntitlement)
		{
			CopyEntitlementByNameAndIndexOptionsInternal copyEntitlementByNameAndIndexOptionsInternal = default(CopyEntitlementByNameAndIndexOptionsInternal);
			copyEntitlementByNameAndIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyEntitlementByNameAndIndex(base.InnerHandle, ref copyEntitlementByNameAndIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyEntitlementByNameAndIndexOptionsInternal>(ref copyEntitlementByNameAndIndexOptionsInternal);
			Helper.Get<EntitlementInternal, Entitlement>(zero, out outEntitlement);
			if (outEntitlement != null)
			{
				Bindings.EOS_Ecom_Entitlement_Release(zero);
			}
			return result;
		}

		public Result CopyItemById(ref CopyItemByIdOptions options, out CatalogItem? outItem)
		{
			CopyItemByIdOptionsInternal copyItemByIdOptionsInternal = default(CopyItemByIdOptionsInternal);
			copyItemByIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyItemById(base.InnerHandle, ref copyItemByIdOptionsInternal, ref zero);
			Helper.Dispose<CopyItemByIdOptionsInternal>(ref copyItemByIdOptionsInternal);
			Helper.Get<CatalogItemInternal, CatalogItem>(zero, out outItem);
			if (outItem != null)
			{
				Bindings.EOS_Ecom_CatalogItem_Release(zero);
			}
			return result;
		}

		public Result CopyItemImageInfoByIndex(ref CopyItemImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
		{
			CopyItemImageInfoByIndexOptionsInternal copyItemImageInfoByIndexOptionsInternal = default(CopyItemImageInfoByIndexOptionsInternal);
			copyItemImageInfoByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyItemImageInfoByIndex(base.InnerHandle, ref copyItemImageInfoByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyItemImageInfoByIndexOptionsInternal>(ref copyItemImageInfoByIndexOptionsInternal);
			Helper.Get<KeyImageInfoInternal, KeyImageInfo>(zero, out outImageInfo);
			if (outImageInfo != null)
			{
				Bindings.EOS_Ecom_KeyImageInfo_Release(zero);
			}
			return result;
		}

		public Result CopyItemReleaseByIndex(ref CopyItemReleaseByIndexOptions options, out CatalogRelease? outRelease)
		{
			CopyItemReleaseByIndexOptionsInternal copyItemReleaseByIndexOptionsInternal = default(CopyItemReleaseByIndexOptionsInternal);
			copyItemReleaseByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyItemReleaseByIndex(base.InnerHandle, ref copyItemReleaseByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyItemReleaseByIndexOptionsInternal>(ref copyItemReleaseByIndexOptionsInternal);
			Helper.Get<CatalogReleaseInternal, CatalogRelease>(zero, out outRelease);
			if (outRelease != null)
			{
				Bindings.EOS_Ecom_CatalogRelease_Release(zero);
			}
			return result;
		}

		public Result CopyLastRedeemedEntitlementByIndex(ref CopyLastRedeemedEntitlementByIndexOptions options, out Utf8String outRedeemedEntitlementId)
		{
			CopyLastRedeemedEntitlementByIndexOptionsInternal copyLastRedeemedEntitlementByIndexOptionsInternal = default(CopyLastRedeemedEntitlementByIndexOptionsInternal);
			copyLastRedeemedEntitlementByIndexOptionsInternal.Set(ref options);
			int num = 33;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Ecom_CopyLastRedeemedEntitlementByIndex(base.InnerHandle, ref copyLastRedeemedEntitlementByIndexOptionsInternal, intPtr, ref num);
			Helper.Dispose<CopyLastRedeemedEntitlementByIndexOptionsInternal>(ref copyLastRedeemedEntitlementByIndexOptionsInternal);
			Helper.Get(intPtr, out outRedeemedEntitlementId);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public Result CopyOfferById(ref CopyOfferByIdOptions options, out CatalogOffer? outOffer)
		{
			CopyOfferByIdOptionsInternal copyOfferByIdOptionsInternal = default(CopyOfferByIdOptionsInternal);
			copyOfferByIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyOfferById(base.InnerHandle, ref copyOfferByIdOptionsInternal, ref zero);
			Helper.Dispose<CopyOfferByIdOptionsInternal>(ref copyOfferByIdOptionsInternal);
			Helper.Get<CatalogOfferInternal, CatalogOffer>(zero, out outOffer);
			if (outOffer != null)
			{
				Bindings.EOS_Ecom_CatalogOffer_Release(zero);
			}
			return result;
		}

		public Result CopyOfferByIndex(ref CopyOfferByIndexOptions options, out CatalogOffer? outOffer)
		{
			CopyOfferByIndexOptionsInternal copyOfferByIndexOptionsInternal = default(CopyOfferByIndexOptionsInternal);
			copyOfferByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyOfferByIndex(base.InnerHandle, ref copyOfferByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyOfferByIndexOptionsInternal>(ref copyOfferByIndexOptionsInternal);
			Helper.Get<CatalogOfferInternal, CatalogOffer>(zero, out outOffer);
			if (outOffer != null)
			{
				Bindings.EOS_Ecom_CatalogOffer_Release(zero);
			}
			return result;
		}

		public Result CopyOfferImageInfoByIndex(ref CopyOfferImageInfoByIndexOptions options, out KeyImageInfo? outImageInfo)
		{
			CopyOfferImageInfoByIndexOptionsInternal copyOfferImageInfoByIndexOptionsInternal = default(CopyOfferImageInfoByIndexOptionsInternal);
			copyOfferImageInfoByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyOfferImageInfoByIndex(base.InnerHandle, ref copyOfferImageInfoByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyOfferImageInfoByIndexOptionsInternal>(ref copyOfferImageInfoByIndexOptionsInternal);
			Helper.Get<KeyImageInfoInternal, KeyImageInfo>(zero, out outImageInfo);
			if (outImageInfo != null)
			{
				Bindings.EOS_Ecom_KeyImageInfo_Release(zero);
			}
			return result;
		}

		public Result CopyOfferItemByIndex(ref CopyOfferItemByIndexOptions options, out CatalogItem? outItem)
		{
			CopyOfferItemByIndexOptionsInternal copyOfferItemByIndexOptionsInternal = default(CopyOfferItemByIndexOptionsInternal);
			copyOfferItemByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyOfferItemByIndex(base.InnerHandle, ref copyOfferItemByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyOfferItemByIndexOptionsInternal>(ref copyOfferItemByIndexOptionsInternal);
			Helper.Get<CatalogItemInternal, CatalogItem>(zero, out outItem);
			if (outItem != null)
			{
				Bindings.EOS_Ecom_CatalogItem_Release(zero);
			}
			return result;
		}

		public Result CopyTransactionById(ref CopyTransactionByIdOptions options, out Transaction outTransaction)
		{
			CopyTransactionByIdOptionsInternal copyTransactionByIdOptionsInternal = default(CopyTransactionByIdOptionsInternal);
			copyTransactionByIdOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyTransactionById(base.InnerHandle, ref copyTransactionByIdOptionsInternal, ref zero);
			Helper.Dispose<CopyTransactionByIdOptionsInternal>(ref copyTransactionByIdOptionsInternal);
			Helper.Get<Transaction>(zero, out outTransaction);
			return result;
		}

		public Result CopyTransactionByIndex(ref CopyTransactionByIndexOptions options, out Transaction outTransaction)
		{
			CopyTransactionByIndexOptionsInternal copyTransactionByIndexOptionsInternal = default(CopyTransactionByIndexOptionsInternal);
			copyTransactionByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_CopyTransactionByIndex(base.InnerHandle, ref copyTransactionByIndexOptionsInternal, ref zero);
			Helper.Dispose<CopyTransactionByIndexOptionsInternal>(ref copyTransactionByIndexOptionsInternal);
			Helper.Get<Transaction>(zero, out outTransaction);
			return result;
		}

		public uint GetEntitlementsByNameCount(ref GetEntitlementsByNameCountOptions options)
		{
			GetEntitlementsByNameCountOptionsInternal getEntitlementsByNameCountOptionsInternal = default(GetEntitlementsByNameCountOptionsInternal);
			getEntitlementsByNameCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetEntitlementsByNameCount(base.InnerHandle, ref getEntitlementsByNameCountOptionsInternal);
			Helper.Dispose<GetEntitlementsByNameCountOptionsInternal>(ref getEntitlementsByNameCountOptionsInternal);
			return num;
		}

		public uint GetEntitlementsCount(ref GetEntitlementsCountOptions options)
		{
			GetEntitlementsCountOptionsInternal getEntitlementsCountOptionsInternal = default(GetEntitlementsCountOptionsInternal);
			getEntitlementsCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetEntitlementsCount(base.InnerHandle, ref getEntitlementsCountOptionsInternal);
			Helper.Dispose<GetEntitlementsCountOptionsInternal>(ref getEntitlementsCountOptionsInternal);
			return num;
		}

		public uint GetItemImageInfoCount(ref GetItemImageInfoCountOptions options)
		{
			GetItemImageInfoCountOptionsInternal getItemImageInfoCountOptionsInternal = default(GetItemImageInfoCountOptionsInternal);
			getItemImageInfoCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetItemImageInfoCount(base.InnerHandle, ref getItemImageInfoCountOptionsInternal);
			Helper.Dispose<GetItemImageInfoCountOptionsInternal>(ref getItemImageInfoCountOptionsInternal);
			return num;
		}

		public uint GetItemReleaseCount(ref GetItemReleaseCountOptions options)
		{
			GetItemReleaseCountOptionsInternal getItemReleaseCountOptionsInternal = default(GetItemReleaseCountOptionsInternal);
			getItemReleaseCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetItemReleaseCount(base.InnerHandle, ref getItemReleaseCountOptionsInternal);
			Helper.Dispose<GetItemReleaseCountOptionsInternal>(ref getItemReleaseCountOptionsInternal);
			return num;
		}

		public uint GetLastRedeemedEntitlementsCount(ref GetLastRedeemedEntitlementsCountOptions options)
		{
			GetLastRedeemedEntitlementsCountOptionsInternal getLastRedeemedEntitlementsCountOptionsInternal = default(GetLastRedeemedEntitlementsCountOptionsInternal);
			getLastRedeemedEntitlementsCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetLastRedeemedEntitlementsCount(base.InnerHandle, ref getLastRedeemedEntitlementsCountOptionsInternal);
			Helper.Dispose<GetLastRedeemedEntitlementsCountOptionsInternal>(ref getLastRedeemedEntitlementsCountOptionsInternal);
			return num;
		}

		public uint GetOfferCount(ref GetOfferCountOptions options)
		{
			GetOfferCountOptionsInternal getOfferCountOptionsInternal = default(GetOfferCountOptionsInternal);
			getOfferCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetOfferCount(base.InnerHandle, ref getOfferCountOptionsInternal);
			Helper.Dispose<GetOfferCountOptionsInternal>(ref getOfferCountOptionsInternal);
			return num;
		}

		public uint GetOfferImageInfoCount(ref GetOfferImageInfoCountOptions options)
		{
			GetOfferImageInfoCountOptionsInternal getOfferImageInfoCountOptionsInternal = default(GetOfferImageInfoCountOptionsInternal);
			getOfferImageInfoCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetOfferImageInfoCount(base.InnerHandle, ref getOfferImageInfoCountOptionsInternal);
			Helper.Dispose<GetOfferImageInfoCountOptionsInternal>(ref getOfferImageInfoCountOptionsInternal);
			return num;
		}

		public uint GetOfferItemCount(ref GetOfferItemCountOptions options)
		{
			GetOfferItemCountOptionsInternal getOfferItemCountOptionsInternal = default(GetOfferItemCountOptionsInternal);
			getOfferItemCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetOfferItemCount(base.InnerHandle, ref getOfferItemCountOptionsInternal);
			Helper.Dispose<GetOfferItemCountOptionsInternal>(ref getOfferItemCountOptionsInternal);
			return num;
		}

		public uint GetTransactionCount(ref GetTransactionCountOptions options)
		{
			GetTransactionCountOptionsInternal getTransactionCountOptionsInternal = default(GetTransactionCountOptionsInternal);
			getTransactionCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_GetTransactionCount(base.InnerHandle, ref getTransactionCountOptionsInternal);
			Helper.Dispose<GetTransactionCountOptionsInternal>(ref getTransactionCountOptionsInternal);
			return num;
		}

		public void QueryEntitlementToken(ref QueryEntitlementTokenOptions options, object clientData, OnQueryEntitlementTokenCallback completionDelegate)
		{
			QueryEntitlementTokenOptionsInternal queryEntitlementTokenOptionsInternal = default(QueryEntitlementTokenOptionsInternal);
			queryEntitlementTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryEntitlementTokenCallbackInternal onQueryEntitlementTokenCallbackInternal = new OnQueryEntitlementTokenCallbackInternal(EcomInterface.OnQueryEntitlementTokenCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryEntitlementTokenCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_QueryEntitlementToken(base.InnerHandle, ref queryEntitlementTokenOptionsInternal, zero, onQueryEntitlementTokenCallbackInternal);
			Helper.Dispose<QueryEntitlementTokenOptionsInternal>(ref queryEntitlementTokenOptionsInternal);
		}

		public void QueryEntitlements(ref QueryEntitlementsOptions options, object clientData, OnQueryEntitlementsCallback completionDelegate)
		{
			QueryEntitlementsOptionsInternal queryEntitlementsOptionsInternal = default(QueryEntitlementsOptionsInternal);
			queryEntitlementsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryEntitlementsCallbackInternal onQueryEntitlementsCallbackInternal = new OnQueryEntitlementsCallbackInternal(EcomInterface.OnQueryEntitlementsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryEntitlementsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_QueryEntitlements(base.InnerHandle, ref queryEntitlementsOptionsInternal, zero, onQueryEntitlementsCallbackInternal);
			Helper.Dispose<QueryEntitlementsOptionsInternal>(ref queryEntitlementsOptionsInternal);
		}

		public void QueryOffers(ref QueryOffersOptions options, object clientData, OnQueryOffersCallback completionDelegate)
		{
			QueryOffersOptionsInternal queryOffersOptionsInternal = default(QueryOffersOptionsInternal);
			queryOffersOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryOffersCallbackInternal onQueryOffersCallbackInternal = new OnQueryOffersCallbackInternal(EcomInterface.OnQueryOffersCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryOffersCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_QueryOffers(base.InnerHandle, ref queryOffersOptionsInternal, zero, onQueryOffersCallbackInternal);
			Helper.Dispose<QueryOffersOptionsInternal>(ref queryOffersOptionsInternal);
		}

		public void QueryOwnership(ref QueryOwnershipOptions options, object clientData, OnQueryOwnershipCallback completionDelegate)
		{
			QueryOwnershipOptionsInternal queryOwnershipOptionsInternal = default(QueryOwnershipOptionsInternal);
			queryOwnershipOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryOwnershipCallbackInternal onQueryOwnershipCallbackInternal = new OnQueryOwnershipCallbackInternal(EcomInterface.OnQueryOwnershipCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryOwnershipCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_QueryOwnership(base.InnerHandle, ref queryOwnershipOptionsInternal, zero, onQueryOwnershipCallbackInternal);
			Helper.Dispose<QueryOwnershipOptionsInternal>(ref queryOwnershipOptionsInternal);
		}

		public void QueryOwnershipBySandboxIds(ref QueryOwnershipBySandboxIdsOptions options, object clientData, OnQueryOwnershipBySandboxIdsCallback completionDelegate)
		{
			QueryOwnershipBySandboxIdsOptionsInternal queryOwnershipBySandboxIdsOptionsInternal = default(QueryOwnershipBySandboxIdsOptionsInternal);
			queryOwnershipBySandboxIdsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryOwnershipBySandboxIdsCallbackInternal onQueryOwnershipBySandboxIdsCallbackInternal = new OnQueryOwnershipBySandboxIdsCallbackInternal(EcomInterface.OnQueryOwnershipBySandboxIdsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryOwnershipBySandboxIdsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_QueryOwnershipBySandboxIds(base.InnerHandle, ref queryOwnershipBySandboxIdsOptionsInternal, zero, onQueryOwnershipBySandboxIdsCallbackInternal);
			Helper.Dispose<QueryOwnershipBySandboxIdsOptionsInternal>(ref queryOwnershipBySandboxIdsOptionsInternal);
		}

		public void QueryOwnershipToken(ref QueryOwnershipTokenOptions options, object clientData, OnQueryOwnershipTokenCallback completionDelegate)
		{
			QueryOwnershipTokenOptionsInternal queryOwnershipTokenOptionsInternal = default(QueryOwnershipTokenOptionsInternal);
			queryOwnershipTokenOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnQueryOwnershipTokenCallbackInternal onQueryOwnershipTokenCallbackInternal = new OnQueryOwnershipTokenCallbackInternal(EcomInterface.OnQueryOwnershipTokenCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onQueryOwnershipTokenCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_QueryOwnershipToken(base.InnerHandle, ref queryOwnershipTokenOptionsInternal, zero, onQueryOwnershipTokenCallbackInternal);
			Helper.Dispose<QueryOwnershipTokenOptionsInternal>(ref queryOwnershipTokenOptionsInternal);
		}

		public void RedeemEntitlements(ref RedeemEntitlementsOptions options, object clientData, OnRedeemEntitlementsCallback completionDelegate)
		{
			RedeemEntitlementsOptionsInternal redeemEntitlementsOptionsInternal = default(RedeemEntitlementsOptionsInternal);
			redeemEntitlementsOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			OnRedeemEntitlementsCallbackInternal onRedeemEntitlementsCallbackInternal = new OnRedeemEntitlementsCallbackInternal(EcomInterface.OnRedeemEntitlementsCallbackInternalImplementation);
			Helper.AddCallback(out zero, clientData, completionDelegate, onRedeemEntitlementsCallbackInternal, Array.Empty<Delegate>());
			Bindings.EOS_Ecom_RedeemEntitlements(base.InnerHandle, ref redeemEntitlementsOptionsInternal, zero, onRedeemEntitlementsCallbackInternal);
			Helper.Dispose<RedeemEntitlementsOptionsInternal>(ref redeemEntitlementsOptionsInternal);
		}

		[MonoPInvokeCallback(typeof(OnCheckoutCallbackInternal))]
		internal static void OnCheckoutCallbackInternalImplementation(ref CheckoutCallbackInfoInternal data)
		{
			OnCheckoutCallback onCheckoutCallback;
			CheckoutCallbackInfo checkoutCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<CheckoutCallbackInfoInternal, OnCheckoutCallback, CheckoutCallbackInfo>(ref data, out onCheckoutCallback, out checkoutCallbackInfo))
			{
				onCheckoutCallback(ref checkoutCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryEntitlementTokenCallbackInternal))]
		internal static void OnQueryEntitlementTokenCallbackInternalImplementation(ref QueryEntitlementTokenCallbackInfoInternal data)
		{
			OnQueryEntitlementTokenCallback onQueryEntitlementTokenCallback;
			QueryEntitlementTokenCallbackInfo queryEntitlementTokenCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryEntitlementTokenCallbackInfoInternal, OnQueryEntitlementTokenCallback, QueryEntitlementTokenCallbackInfo>(ref data, out onQueryEntitlementTokenCallback, out queryEntitlementTokenCallbackInfo))
			{
				onQueryEntitlementTokenCallback(ref queryEntitlementTokenCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryEntitlementsCallbackInternal))]
		internal static void OnQueryEntitlementsCallbackInternalImplementation(ref QueryEntitlementsCallbackInfoInternal data)
		{
			OnQueryEntitlementsCallback onQueryEntitlementsCallback;
			QueryEntitlementsCallbackInfo queryEntitlementsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryEntitlementsCallbackInfoInternal, OnQueryEntitlementsCallback, QueryEntitlementsCallbackInfo>(ref data, out onQueryEntitlementsCallback, out queryEntitlementsCallbackInfo))
			{
				onQueryEntitlementsCallback(ref queryEntitlementsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOffersCallbackInternal))]
		internal static void OnQueryOffersCallbackInternalImplementation(ref QueryOffersCallbackInfoInternal data)
		{
			OnQueryOffersCallback onQueryOffersCallback;
			QueryOffersCallbackInfo queryOffersCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryOffersCallbackInfoInternal, OnQueryOffersCallback, QueryOffersCallbackInfo>(ref data, out onQueryOffersCallback, out queryOffersCallbackInfo))
			{
				onQueryOffersCallback(ref queryOffersCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOwnershipBySandboxIdsCallbackInternal))]
		internal static void OnQueryOwnershipBySandboxIdsCallbackInternalImplementation(ref QueryOwnershipBySandboxIdsCallbackInfoInternal data)
		{
			OnQueryOwnershipBySandboxIdsCallback onQueryOwnershipBySandboxIdsCallback;
			QueryOwnershipBySandboxIdsCallbackInfo queryOwnershipBySandboxIdsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryOwnershipBySandboxIdsCallbackInfoInternal, OnQueryOwnershipBySandboxIdsCallback, QueryOwnershipBySandboxIdsCallbackInfo>(ref data, out onQueryOwnershipBySandboxIdsCallback, out queryOwnershipBySandboxIdsCallbackInfo))
			{
				onQueryOwnershipBySandboxIdsCallback(ref queryOwnershipBySandboxIdsCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOwnershipCallbackInternal))]
		internal static void OnQueryOwnershipCallbackInternalImplementation(ref QueryOwnershipCallbackInfoInternal data)
		{
			OnQueryOwnershipCallback onQueryOwnershipCallback;
			QueryOwnershipCallbackInfo queryOwnershipCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryOwnershipCallbackInfoInternal, OnQueryOwnershipCallback, QueryOwnershipCallbackInfo>(ref data, out onQueryOwnershipCallback, out queryOwnershipCallbackInfo))
			{
				onQueryOwnershipCallback(ref queryOwnershipCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnQueryOwnershipTokenCallbackInternal))]
		internal static void OnQueryOwnershipTokenCallbackInternalImplementation(ref QueryOwnershipTokenCallbackInfoInternal data)
		{
			OnQueryOwnershipTokenCallback onQueryOwnershipTokenCallback;
			QueryOwnershipTokenCallbackInfo queryOwnershipTokenCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<QueryOwnershipTokenCallbackInfoInternal, OnQueryOwnershipTokenCallback, QueryOwnershipTokenCallbackInfo>(ref data, out onQueryOwnershipTokenCallback, out queryOwnershipTokenCallbackInfo))
			{
				onQueryOwnershipTokenCallback(ref queryOwnershipTokenCallbackInfo);
			}
		}

		[MonoPInvokeCallback(typeof(OnRedeemEntitlementsCallbackInternal))]
		internal static void OnRedeemEntitlementsCallbackInternalImplementation(ref RedeemEntitlementsCallbackInfoInternal data)
		{
			OnRedeemEntitlementsCallback onRedeemEntitlementsCallback;
			RedeemEntitlementsCallbackInfo redeemEntitlementsCallbackInfo;
			if (Helper.TryGetAndRemoveCallback<RedeemEntitlementsCallbackInfoInternal, OnRedeemEntitlementsCallback, RedeemEntitlementsCallbackInfo>(ref data, out onRedeemEntitlementsCallback, out redeemEntitlementsCallbackInfo))
			{
				onRedeemEntitlementsCallback(ref redeemEntitlementsCallbackInfo);
			}
		}
	}
}
