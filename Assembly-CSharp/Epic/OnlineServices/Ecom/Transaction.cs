using System;

namespace Epic.OnlineServices.Ecom
{
	public sealed class Transaction : Handle
	{
		public const int TransactionCopyentitlementbyindexApiLatest = 1;

		public const int TransactionGetentitlementscountApiLatest = 1;

		public Transaction()
		{
		}

		public Transaction(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result CopyEntitlementByIndex(ref TransactionCopyEntitlementByIndexOptions options, out Entitlement? outEntitlement)
		{
			TransactionCopyEntitlementByIndexOptionsInternal transactionCopyEntitlementByIndexOptionsInternal = default(TransactionCopyEntitlementByIndexOptionsInternal);
			transactionCopyEntitlementByIndexOptionsInternal.Set(ref options);
			IntPtr zero = IntPtr.Zero;
			Result result = Bindings.EOS_Ecom_Transaction_CopyEntitlementByIndex(base.InnerHandle, ref transactionCopyEntitlementByIndexOptionsInternal, ref zero);
			Helper.Dispose<TransactionCopyEntitlementByIndexOptionsInternal>(ref transactionCopyEntitlementByIndexOptionsInternal);
			Helper.Get<EntitlementInternal, Entitlement>(zero, out outEntitlement);
			if (outEntitlement != null)
			{
				Bindings.EOS_Ecom_Entitlement_Release(zero);
			}
			return result;
		}

		public uint GetEntitlementsCount(ref TransactionGetEntitlementsCountOptions options)
		{
			TransactionGetEntitlementsCountOptionsInternal transactionGetEntitlementsCountOptionsInternal = default(TransactionGetEntitlementsCountOptionsInternal);
			transactionGetEntitlementsCountOptionsInternal.Set(ref options);
			uint num = Bindings.EOS_Ecom_Transaction_GetEntitlementsCount(base.InnerHandle, ref transactionGetEntitlementsCountOptionsInternal);
			Helper.Dispose<TransactionGetEntitlementsCountOptionsInternal>(ref transactionGetEntitlementsCountOptionsInternal);
			return num;
		}

		public Result GetTransactionId(out Utf8String outBuffer)
		{
			int num = 65;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_Ecom_Transaction_GetTransactionId(base.InnerHandle, intPtr, ref num);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public void Release()
		{
			Bindings.EOS_Ecom_Transaction_Release(base.InnerHandle);
		}
	}
}
