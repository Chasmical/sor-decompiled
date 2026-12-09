using System;

namespace Light2D.Examples
{
	public class SimpleRNG
	{
		public uint w;

		public uint z;

		public SimpleRNG()
		{
			this.w = 521288629U;
			this.z = 362436069U;
		}

		public SimpleRNG(uint u, uint v)
			: this()
		{
			if (u != 0U)
			{
				this.w = u;
			}
			if (v != 0U)
			{
				this.z = v;
			}
		}

		public SimpleRNG(uint u)
			: this()
		{
			this.w = u;
		}

		public SimpleRNG(int u)
			: this((uint)u)
		{
		}

		public ulong longSeed
		{
			get
			{
				return ((ulong)this.w << 32) + (ulong)this.z;
			}
			set
			{
				this.w = (uint)(value >> 32);
				this.z = (uint)value;
			}
		}

		public int seed
		{
			set
			{
				this.w = (uint)value;
			}
		}

		public float value
		{
			get
			{
				return this.GetUniformF();
			}
		}

		public static SimpleRNG FromSystemTime()
		{
			long num = DateTime.Now.ToFileTime();
			return new SimpleRNG((uint)(num >> 16), (uint)(num % 4294967296L));
		}

		public double GetUniform()
		{
			uint @uint = this.GetUint();
			return (@uint + 1.0) * 2.328306435454494E-10;
		}

		public float GetUniformF()
		{
			return (float)this.GetUniform();
		}

		public int Range(int minValue, int maxValue)
		{
			return this.Range(maxValue - minValue) + minValue;
		}

		public int Range(int maxValue)
		{
			int num = (int)this.GetUint();
			if (num < 0)
			{
				num = -num;
			}
			return num % maxValue;
		}

		private uint GetUint()
		{
			this.z = 36969U * (this.z & 65535U) + (this.z >> 16);
			this.w = 18000U * (this.w & 65535U) + (this.w >> 16);
			return (this.z << 16) + this.w;
		}

		public double GetNormal()
		{
			double uniform = this.GetUniform();
			double uniform2 = this.GetUniform();
			double num = Math.Sqrt(-2.0 * Math.Log(uniform));
			double num2 = 6.283185307179586 * uniform2;
			return num * Math.Sin(num2);
		}

		public double GetNormal(double mean, double standardDeviation)
		{
			if (standardDeviation <= 0.0)
			{
				string text = string.Format("Shape must be positive. Received {0}.", standardDeviation);
				throw new ArgumentOutOfRangeException(text);
			}
			return mean + standardDeviation * this.GetNormal();
		}

		public double GetExponential()
		{
			return -Math.Log(this.GetUniform());
		}

		public double GetExponential(double mean)
		{
			if (mean <= 0.0)
			{
				string text = string.Format("Mean must be positive. Received {0}.", mean);
				throw new ArgumentOutOfRangeException(text);
			}
			return mean * this.GetExponential();
		}

		public double GetGamma(double shape, double scale)
		{
			if (shape >= 1.0)
			{
				double num = shape - 0.3333333333333333;
				double num2 = 1.0 / Math.Sqrt(9.0 * num);
				double num3;
				double uniform;
				double num4;
				do
				{
					double normal;
					do
					{
						normal = this.GetNormal();
						num3 = 1.0 + num2 * normal;
					}
					while (num3 <= 0.0);
					num3 = num3 * num3 * num3;
					uniform = this.GetUniform();
					num4 = normal * normal;
				}
				while (uniform >= 1.0 - 0.0331 * num4 * num4 && Math.Log(uniform) >= 0.5 * num4 + num * (1.0 - num3 + Math.Log(num3)));
				return scale * num * num3;
			}
			if (shape <= 0.0)
			{
				string text = string.Format("Shape must be positive. Received {0}.", shape);
				throw new ArgumentOutOfRangeException(text);
			}
			double gamma = this.GetGamma(shape + 1.0, 1.0);
			double uniform2 = this.GetUniform();
			return scale * gamma * Math.Pow(uniform2, 1.0 / shape);
		}

		public double GetChiSquare(double degreesOfFreedom)
		{
			return this.GetGamma(0.5 * degreesOfFreedom, 2.0);
		}

		public double GetInverseGamma(double shape, double scale)
		{
			return 1.0 / this.GetGamma(shape, 1.0 / scale);
		}

		public double GetWeibull(double shape, double scale)
		{
			if (shape <= 0.0 || scale <= 0.0)
			{
				string text = string.Format("Shape and scale parameters must be positive. Recieved shape {0} and scale{1}.", shape, scale);
				throw new ArgumentOutOfRangeException(text);
			}
			return scale * Math.Pow(-Math.Log(this.GetUniform()), 1.0 / shape);
		}

		public double GetCauchy(double median, double scale)
		{
			if (scale <= 0.0)
			{
				string text = string.Format("Scale must be positive. Received {0}.", scale);
				throw new ArgumentException(text);
			}
			double uniform = this.GetUniform();
			return median + scale * Math.Tan(3.141592653589793 * (uniform - 0.5));
		}

		public double GetStudentT(double degreesOfFreedom)
		{
			if (degreesOfFreedom <= 0.0)
			{
				string text = string.Format("Degrees of freedom must be positive. Received {0}.", degreesOfFreedom);
				throw new ArgumentException(text);
			}
			double normal = this.GetNormal();
			double chiSquare = this.GetChiSquare(degreesOfFreedom);
			return normal / Math.Sqrt(chiSquare / degreesOfFreedom);
		}

		public double GetLaplace(double mean, double scale)
		{
			double uniform = this.GetUniform();
			return (uniform >= 0.5) ? (mean - scale * Math.Log(2.0 * (1.0 - uniform))) : (mean + scale * Math.Log(2.0 * uniform));
		}

		public double GetLogNormal(double mu, double sigma)
		{
			return Math.Exp(this.GetNormal(mu, sigma));
		}

		public double GetBeta(double a, double b)
		{
			if (a <= 0.0 || b <= 0.0)
			{
				string text = string.Format("Beta parameters must be positive. Received {0} and {1}.", a, b);
				throw new ArgumentOutOfRangeException(text);
			}
			double gamma = this.GetGamma(a, 1.0);
			double gamma2 = this.GetGamma(b, 1.0);
			return gamma / (gamma + gamma2);
		}
	}
}
