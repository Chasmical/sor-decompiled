using System;

namespace Epic.OnlineServices
{
	public sealed class EpicAccountId : Handle
	{
		public const int EpicaccountidMaxLength = 32;

		public EpicAccountId()
		{
		}

		public EpicAccountId(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public static EpicAccountId FromString(Utf8String accountIdString)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(accountIdString, ref zero);
			IntPtr intPtr = Bindings.EOS_EpicAccountId_FromString(zero);
			Helper.Dispose(ref zero);
			EpicAccountId epicAccountId;
			Helper.Get<EpicAccountId>(intPtr, out epicAccountId);
			return epicAccountId;
		}

		public static explicit operator EpicAccountId(Utf8String value)
		{
			return EpicAccountId.FromString(value);
		}

		public bool IsValid()
		{
			bool flag;
			Helper.Get(Bindings.EOS_EpicAccountId_IsValid(base.InnerHandle), out flag);
			return flag;
		}

		public Result ToString(out Utf8String outBuffer)
		{
			int num = 33;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_EpicAccountId_ToString(base.InnerHandle, intPtr, ref num);
			Helper.Get(intPtr, out outBuffer);
			Helper.Dispose(ref intPtr);
			return result;
		}

		public override string ToString()
		{
			Utf8String utf8String;
			this.ToString(out utf8String);
			return utf8String;
		}

		public override string ToString(string format, IFormatProvider formatProvider)
		{
			if (format != null)
			{
				return string.Format(format, this.ToString());
			}
			return this.ToString();
		}

		public static explicit operator Utf8String(EpicAccountId value)
		{
			Utf8String utf8String = null;
			if (value != null)
			{
				value.ToString(out utf8String);
			}
			return utf8String;
		}
	}
}
