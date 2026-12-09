using System;
using UnityEngine;

namespace Google2u
{
	[Serializable]
	public class SampleWeaponsRow : IGoogle2uRow
	{
		public string _Name;

		public float _Damage;

		public float _Speed;

		public float _Cooldown;

		public int _AccuracyInDegrees;

		public SampleWeaponsRow(string __GOOGLEFU_ID, string __Name, string __Damage, string __Speed, string __Cooldown, string __AccuracyInDegrees)
		{
			this._Name = __Name.Trim();
			float num;
			if (float.TryParse(__Damage, out num))
			{
				this._Damage = num;
			}
			else
			{
				Debug.LogError("Failed To Convert _Damage string: " + __Damage + " to float");
			}
			float num2;
			if (float.TryParse(__Speed, out num2))
			{
				this._Speed = num2;
			}
			else
			{
				Debug.LogError("Failed To Convert _Speed string: " + __Speed + " to float");
			}
			float num3;
			if (float.TryParse(__Cooldown, out num3))
			{
				this._Cooldown = num3;
			}
			else
			{
				Debug.LogError("Failed To Convert _Cooldown string: " + __Cooldown + " to float");
			}
			int num4;
			if (int.TryParse(__AccuracyInDegrees, out num4))
			{
				this._AccuracyInDegrees = num4;
			}
			else
			{
				Debug.LogError("Failed To Convert _AccuracyInDegrees string: " + __AccuracyInDegrees + " to int");
			}
		}

		public int Length
		{
			get
			{
				return 5;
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
				text = this._Name.ToString();
				break;
			case 1:
				text = this._Damage.ToString();
				break;
			case 2:
				text = this._Speed.ToString();
				break;
			case 3:
				text = this._Cooldown.ToString();
				break;
			case 4:
				text = this._AccuracyInDegrees.ToString();
				break;
			}
			return text;
		}

		public string GetStringData(string colID)
		{
			string text = string.Empty;
			string text2 = colID.ToLower();
			if (text2 != null)
			{
				if (!(text2 == "Name"))
				{
					if (!(text2 == "Damage"))
					{
						if (!(text2 == "Speed"))
						{
							if (!(text2 == "Cooldown"))
							{
								if (text2 == "AccuracyInDegrees")
								{
									text = this._AccuracyInDegrees.ToString();
								}
							}
							else
							{
								text = this._Cooldown.ToString();
							}
						}
						else
						{
							text = this._Speed.ToString();
						}
					}
					else
					{
						text = this._Damage.ToString();
					}
				}
				else
				{
					text = this._Name.ToString();
				}
			}
			return text;
		}

		public override string ToString()
		{
			string text = string.Empty;
			text = text + "{Name : " + this._Name.ToString() + "} ";
			text = text + "{Damage : " + this._Damage.ToString() + "} ";
			text = text + "{Speed : " + this._Speed.ToString() + "} ";
			text = text + "{Cooldown : " + this._Cooldown.ToString() + "} ";
			return text + "{AccuracyInDegrees : " + this._AccuracyInDegrees.ToString() + "} ";
		}
	}
}
