using System;
using System.Collections.Generic;

namespace Google2u
{
	[Serializable]
	public class SampleDialogMapRow : IGoogle2uRow
	{
		public List<string> _OnDamaged = new List<string>();

		public List<string> _OnDestroyed = new List<string>();

		public SampleDialogMapRow(string __GOOGLEFU_ID, string __OnDamaged, string __OnDestroyed)
		{
			string[] array = __OnDamaged.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				this._OnDamaged.Add(array[i].Trim());
			}
			string[] array2 = __OnDestroyed.Split("|".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			for (int j = 0; j < array2.Length; j++)
			{
				this._OnDestroyed.Add(array2[j].Trim());
			}
		}

		public int Length
		{
			get
			{
				return 2;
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
				if (index == 1)
				{
					text = this._OnDestroyed.ToString();
				}
			}
			else
			{
				text = this._OnDamaged.ToString();
			}
			return text;
		}

		public string GetStringData(string colID)
		{
			string text = string.Empty;
			string text2 = colID.ToLower();
			if (text2 != null)
			{
				if (!(text2 == "OnDamaged"))
				{
					if (text2 == "OnDestroyed")
					{
						text = this._OnDestroyed.ToString();
					}
				}
				else
				{
					text = this._OnDamaged.ToString();
				}
			}
			return text;
		}

		public override string ToString()
		{
			string text = string.Empty;
			text = text + "{OnDamaged : " + this._OnDamaged.ToString() + "} ";
			return text + "{OnDestroyed : " + this._OnDestroyed.ToString() + "} ";
		}
	}
}
