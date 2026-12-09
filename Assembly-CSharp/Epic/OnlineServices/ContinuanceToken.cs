using System;

namespace Epic.OnlineServices
{
	public sealed class ContinuanceToken : Handle
	{
		public ContinuanceToken()
		{
		}

		public ContinuanceToken(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public Result ToString(out Utf8String outBuffer)
		{
			int num = 1024;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_ContinuanceToken_ToString(base.InnerHandle, intPtr, ref num);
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

		public static explicit operator Utf8String(ContinuanceToken value)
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
