using System;
using UnityEngine;

namespace Google2u
{
	[Serializable]
	public class SampleCharactersRow : IGoogle2uRow
	{
		public string _Name;

		public string _Prefab;

		public string _Rotation;

		public int _Level;

		public bool _CanFly;

		public string _Weapon;

		public string _Dialog;

		public float _Health;

		public float _Speed;

		public float _Scale;

		public Vector3 _Offset;

		public SampleCharactersRow(string __GOOGLEFU_ID, string __Name, string __Prefab, string __Rotation, string __Level, string __CanFly, string __Weapon, string __Dialog, string __Health, string __Speed, string __Scale, string __Offset)
		{
			this._Name = __Name.Trim();
			this._Prefab = __Prefab.Trim();
			this._Rotation = __Rotation.Trim();
			int num;
			if (int.TryParse(__Level, out num))
			{
				this._Level = num;
			}
			else
			{
				Debug.LogError("Failed To Convert _Level string: " + __Level + " to int");
			}
			bool flag;
			if (bool.TryParse(__CanFly, out flag))
			{
				this._CanFly = flag;
			}
			else
			{
				Debug.LogError("Failed To Convert _CanFly string: " + __CanFly + " to bool");
			}
			this._Weapon = __Weapon.Trim();
			this._Dialog = __Dialog.Trim();
			float num2;
			if (float.TryParse(__Health, out num2))
			{
				this._Health = num2;
			}
			else
			{
				Debug.LogError("Failed To Convert _Health string: " + __Health + " to float");
			}
			float num3;
			if (float.TryParse(__Speed, out num3))
			{
				this._Speed = num3;
			}
			else
			{
				Debug.LogError("Failed To Convert _Speed string: " + __Speed + " to float");
			}
			float num4;
			if (float.TryParse(__Scale, out num4))
			{
				this._Scale = num4;
			}
			else
			{
				Debug.LogError("Failed To Convert _Scale string: " + __Scale + " to float");
			}
			string[] array = __Offset.Split(",".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 3)
			{
				Debug.LogError("Incorrect number of parameters for Vector3 in " + __Offset);
			}
			float[] array2 = new float[array.Length];
			for (int i = 0; i < 3; i++)
			{
				float num5;
				if (float.TryParse(array[i], out num5))
				{
					array2[i] = num5;
				}
				else
				{
					Debug.LogError(string.Concat(new string[]
					{
						"Error parsing ",
						__Offset,
						" Component: ",
						array[i],
						" parameter ",
						i.ToString(),
						" of variable _Offset"
					}));
				}
			}
			this._Offset.x = array2[0];
			this._Offset.y = array2[1];
			this._Offset.z = array2[2];
		}

		public int Length
		{
			get
			{
				return 11;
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
				text = this._Prefab.ToString();
				break;
			case 2:
				text = this._Rotation.ToString();
				break;
			case 3:
				text = this._Level.ToString();
				break;
			case 4:
				text = this._CanFly.ToString();
				break;
			case 5:
				text = this._Weapon.ToString();
				break;
			case 6:
				text = this._Dialog.ToString();
				break;
			case 7:
				text = this._Health.ToString();
				break;
			case 8:
				text = this._Speed.ToString();
				break;
			case 9:
				text = this._Scale.ToString();
				break;
			case 10:
				text = this._Offset.ToString();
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
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num <= 676498961U)
				{
					if (num <= 174817312U)
					{
						if (num != 36861823U)
						{
							if (num == 174817312U)
							{
								if (text2 == "Speed")
								{
									text = this._Speed.ToString();
								}
							}
						}
						else if (text2 == "Rotation")
						{
							text = this._Rotation.ToString();
						}
					}
					else if (num != 266367750U)
					{
						if (num != 650001113U)
						{
							if (num == 676498961U)
							{
								if (text2 == "Scale")
								{
									text = this._Scale.ToString();
								}
							}
						}
						else if (text2 == "Dialog")
						{
							text = this._Dialog.ToString();
						}
					}
					else if (text2 == "Name")
					{
						text = this._Name.ToString();
					}
				}
				else if (num <= 2308294634U)
				{
					if (num != 1096112509U)
					{
						if (num != 1194588354U)
						{
							if (num == 2308294634U)
							{
								if (text2 == "Offset")
								{
									text = this._Offset.ToString();
								}
							}
						}
						else if (text2 == "CanFly")
						{
							text = this._CanFly.ToString();
						}
					}
					else if (text2 == "Level")
					{
						text = this._Level.ToString();
					}
				}
				else if (num != 2556511663U)
				{
					if (num != 3082879841U)
					{
						if (num == 3594607523U)
						{
							if (text2 == "Prefab")
							{
								text = this._Prefab.ToString();
							}
						}
					}
					else if (text2 == "Weapon")
					{
						text = this._Weapon.ToString();
					}
				}
				else if (text2 == "Health")
				{
					text = this._Health.ToString();
				}
			}
			return text;
		}

		public override string ToString()
		{
			return string.Empty + "{Name : " + this._Name.ToString() + "} " + "{Prefab : " + this._Prefab.ToString() + "} " + "{Rotation : " + this._Rotation.ToString() + "} " + "{Level : " + this._Level.ToString() + "} " + "{CanFly : " + this._CanFly.ToString() + "} " + "{Weapon : " + this._Weapon.ToString() + "} " + "{Dialog : " + this._Dialog.ToString() + "} " + "{Health : " + this._Health.ToString() + "} " + "{Speed : " + this._Speed.ToString() + "} " + "{Scale : " + this._Scale.ToString() + "} " + "{Offset : " + this._Offset.ToString() + "} ";
		}
	}
}
