using System;

namespace Epic.OnlineServices
{
	public sealed class ProductUserId : Handle
	{
		public const int ProductuseridMaxLength = 32;

		public ProductUserId()
		{
		}

		public ProductUserId(IntPtr innerHandle)
			: base(innerHandle)
		{
		}

		public static ProductUserId FromString(Utf8String productUserIdString)
		{
			IntPtr zero = IntPtr.Zero;
			Helper.Set(productUserIdString, ref zero);
			IntPtr intPtr = Bindings.EOS_ProductUserId_FromString(zero);
			Helper.Dispose(ref zero);
			ProductUserId productUserId;
			Helper.Get<ProductUserId>(intPtr, out productUserId);
			return productUserId;
		}

		public static explicit operator ProductUserId(Utf8String value)
		{
			return ProductUserId.FromString(value);
		}

		public bool IsValid()
		{
			bool flag;
			Helper.Get(Bindings.EOS_ProductUserId_IsValid(base.InnerHandle), out flag);
			return flag;
		}

		public Result ToString(out Utf8String outBuffer)
		{
			int num = 33;
			IntPtr intPtr = Helper.AddAllocation(num);
			Result result = Bindings.EOS_ProductUserId_ToString(base.InnerHandle, intPtr, ref num);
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

		public static explicit operator Utf8String(ProductUserId value)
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
