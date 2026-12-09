using System;
using Google2u;

namespace G2USample
{
	[Serializable]
	public class SampleLocalizationRow : IGoogle2uRow
	{
		public string _en;

		public string _es;

		public string _fr;

		public SampleLocalizationRow(string __GOOGLEFU_ID, string __en, string __es, string __fr)
		{
			this._en = __en.Trim();
			this._es = __es.Trim();
			this._fr = __fr.Trim();
		}

		public int Length
		{
			get
			{
				return 3;
			}
		}

		public string this[int i]
		{
			get
			{
				return this.GetStringDataByIndex(i);
			}
		}

		public string GetStringDataByIndex(int index)
		{
			string text = string.Empty;
			if (index != 0)
			{
				if (index != 1)
				{
					if (index == 2)
					{
						text = this._fr.ToString();
					}
				}
				else
				{
					text = this._es.ToString();
				}
			}
			else
			{
				text = this._en.ToString();
			}
			return text;
		}

		public string GetStringData(string colID)
		{
			string text = string.Empty;
			string text2 = colID.ToLower();
			if (text2 != null)
			{
				if (!(text2 == "en"))
				{
					if (!(text2 == "es"))
					{
						if (text2 == "fr")
						{
							text = this._fr.ToString();
						}
					}
					else
					{
						text = this._es.ToString();
					}
				}
				else
				{
					text = this._en.ToString();
				}
			}
			return text;
		}

		public override string ToString()
		{
			string text = string.Empty;
			text = text + "{en : " + this._en.ToString() + "} ";
			text = text + "{es : " + this._es.ToString() + "} ";
			return text + "{fr : " + this._fr.ToString() + "} ";
		}
	}
}
