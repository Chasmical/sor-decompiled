using System;

namespace Google2u
{
	[Serializable]
	public class StatusEffectNameDBRow : IGoogle2uRow
	{
		public string _English;

		public string _Translation;

		public string _Spanish;

		public string _Chinese;

		public string _German;

		public string _Portuguese;

		public string _French;

		public string _Russian;

		public string _Korean;

		public StatusEffectNameDBRow(string __STRING_ID, string __English, string __Translation, string __Spanish, string __Chinese, string __German, string __Portuguese, string __French, string __Russian, string __Korean)
		{
			this._English = __English.Trim();
			this._Translation = __Translation.Trim();
			this._Spanish = __Spanish.Trim();
			this._Chinese = __Chinese.Trim();
			this._German = __German.Trim();
			this._Portuguese = __Portuguese.Trim();
			this._French = __French.Trim();
			this._Russian = __Russian.Trim();
			this._Korean = __Korean.Trim();
		}

		public int Length
		{
			get
			{
				return 9;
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
			switch (index)
			{
			case 0:
				text = this._English.ToString();
				break;
			case 1:
				text = this._Translation.ToString();
				break;
			case 2:
				text = this._Spanish.ToString();
				break;
			case 3:
				text = this._Chinese.ToString();
				break;
			case 4:
				text = this._German.ToString();
				break;
			case 5:
				text = this._Portuguese.ToString();
				break;
			case 6:
				text = this._French.ToString();
				break;
			case 7:
				text = this._Russian.ToString();
				break;
			case 8:
				text = this._Korean.ToString();
				break;
			}
			return text;
		}

		public string GetStringData(string colID)
		{
			string text = string.Empty;
			switch (colID)
			{
			case "_English":
				text = this._English.ToString();
				break;
			case "_Translation":
				text = this._Translation.ToString();
				break;
			case "_Spanish":
				text = this._Spanish.ToString();
				break;
			case "_Chinese":
				text = this._Chinese.ToString();
				break;
			case "_German":
				text = this._German.ToString();
				break;
			case "_Portuguese":
				text = this._Portuguese.ToString();
				break;
			case "_French":
				text = this._French.ToString();
				break;
			case "_Russian":
				text = this._Russian.ToString();
				break;
			case "_Korean":
				text = this._Korean.ToString();
				break;
			}
			return text;
		}

		public override string ToString()
		{
			string text = string.Empty;
			text = text + "{_English : " + this._English.ToString() + "} ";
			text = text + "{_Translation : " + this._Translation.ToString() + "} ";
			text = text + "{_Spanish : " + this._Spanish.ToString() + "} ";
			text = text + "{_Chinese : " + this._Chinese.ToString() + "} ";
			text = text + "{_German : " + this._German.ToString() + "} ";
			text = text + "{_Portuguese : " + this._Portuguese.ToString() + "} ";
			text = text + "{_French : " + this._French.ToString() + "} ";
			text = text + "{_Russian : " + this._Russian.ToString() + "} ";
			return text + "{_Korean : " + this._Korean.ToString() + "} ";
		}
	}
}
