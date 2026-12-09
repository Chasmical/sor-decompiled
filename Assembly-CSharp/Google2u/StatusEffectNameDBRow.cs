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

		public string _Brazilian;

		public string _French;

		public string _Russian;

		public string _Korean;

		public StatusEffectNameDBRow(string __STRING_ID, string __English, string __Translation, string __Spanish, string __Chinese, string __German, string __Brazilian, string __French, string __Russian, string __Korean)
		{
			this._English = __English.Trim();
			this._Translation = __Translation.Trim();
			this._Spanish = __Spanish.Trim();
			this._Chinese = __Chinese.Trim();
			this._German = __German.Trim();
			this._Brazilian = __Brazilian.Trim();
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
				text = this._Brazilian.ToString();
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
			if (colID != null)
			{
				uint num = <PrivateImplementationDetails>.ComputeStringHash(colID);
				if (num <= 1553631954U)
				{
					if (num <= 1185672177U)
					{
						if (num != 651586358U)
						{
							if (num == 1185672177U)
							{
								if (colID == "_Translation")
								{
									text = this._Translation.ToString();
								}
							}
						}
						else if (colID == "_English")
						{
							text = this._English.ToString();
						}
					}
					else if (num != 1221185703U)
					{
						if (num == 1553631954U)
						{
							if (colID == "_Korean")
							{
								text = this._Korean.ToString();
							}
						}
					}
					else if (colID == "_Russian")
					{
						text = this._Russian.ToString();
					}
				}
				else if (num <= 2364358369U)
				{
					if (num != 1860843988U)
					{
						if (num == 2364358369U)
						{
							if (colID == "_Chinese")
							{
								text = this._Chinese.ToString();
							}
						}
					}
					else if (colID == "_Brazilian")
					{
						text = this._Brazilian.ToString();
					}
				}
				else if (num != 3171159862U)
				{
					if (num != 3224045244U)
					{
						if (num == 3327163542U)
						{
							if (colID == "_French")
							{
								text = this._French.ToString();
							}
						}
					}
					else if (colID == "_German")
					{
						text = this._German.ToString();
					}
				}
				else if (colID == "_Spanish")
				{
					text = this._Spanish.ToString();
				}
			}
			return text;
		}

		public override string ToString()
		{
			return string.Empty + "{_English : " + this._English.ToString() + "} " + "{_Translation : " + this._Translation.ToString() + "} " + "{_Spanish : " + this._Spanish.ToString() + "} " + "{_Chinese : " + this._Chinese.ToString() + "} " + "{_German : " + this._German.ToString() + "} " + "{_Brazilian : " + this._Brazilian.ToString() + "} " + "{_French : " + this._French.ToString() + "} " + "{_Russian : " + this._Russian.ToString() + "} " + "{_Korean : " + this._Korean.ToString() + "} ";
		}
	}
}
