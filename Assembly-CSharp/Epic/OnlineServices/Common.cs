using System;

namespace Epic.OnlineServices
{
	public sealed class Common
	{
		public const ulong InvalidNotificationid = 0UL;

		public const int PagequeryApiLatest = 1;

		public const int PagequeryMaxcountDefault = 10;

		public const int PagequeryMaxcountMaximum = 100;

		public const int PaginationApiLatest = 1;

		public static bool IsOperationComplete(Result result)
		{
			bool flag;
			Helper.Get(Bindings.EOS_EResult_IsOperationComplete(result), out flag);
			return flag;
		}

		public static Utf8String ToString(Result result)
		{
			Utf8String utf8String;
			Helper.Get(Bindings.EOS_EResult_ToString(result), out utf8String);
			return utf8String;
		}

		public static Result ToString(ArraySegment<byte> byteArray, out Utf8String outBuffer)
		{
			IntPtr zero = IntPtr.Zero;
			uint num;
			Helper.Set(byteArray, ref zero, out num);
			uint num2 = 1024U;
			IntPtr intPtr = Helper.AddAllocation(num2);
			Result result = Bindings.EOS_ByteArray_ToString(zero, num, intPtr, ref num2);
			Helper.Dispose(ref zero);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public static Utf8String ToString(ArraySegment<byte> byteArray)
		{
			Utf8String utf8String;
			Common.ToString(byteArray, out utf8String);
			return utf8String;
		}
	}
}
