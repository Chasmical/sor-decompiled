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
					Debug.LogError(string.Concat(new object[]
					{
						"Error parsing ",
						__Offset,
						" Component: ",
						array[i],
						" parameter ",
						i,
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
			switch (text2)
			{
			case "Name":
				text = this._Name.ToString();
				break;
			case "Prefab":
				text = this._Prefab.ToString();
				break;
			case "Rotation":
				text = this._Rotation.ToString();
				break;
			case "Level":
				text = this._Level.ToString();
				break;
			case "CanFly":
				text = this._CanFly.ToString();
				break;
			case "Weapon":
				text = this._Weapon.ToString();
				break;
			case "Dialog":
				text = this._Dialog.ToString();
				break;
			case "Health":
				text = this._Health.ToString();
				break;
			case "Speed":
				text = this._Speed.ToString();
				break;
			case "Scale":
				text = this._Scale.ToString();
				break;
			case "Offset":
				text = this._Offset.ToString();
				break;
			}
			return text;
		}

		public override string ToString()
		{
			string text = string.Empty;
			text = text + "{Name : " + this._Name.ToString() + "} ";
			text = text + "{Prefab : " + this._Prefab.ToString() + "} ";
			text = text + "{Rotation : " + this._Rotation.ToString() + "} ";
			text = text + "{Level : " + this._Level.ToString() + "} ";
			text = text + "{CanFly : " + this._CanFly.ToString() + "} ";
			text = text + "{Weapon : " + this._Weapon.ToString() + "} ";
			text = text + "{Dialog : " + this._Dialog.ToString() + "} ";
			text = text + "{Health : " + this._Health.ToString() + "} ";
			text = text + "{Speed : " + this._Speed.ToString() + "} ";
			text = text + "{Scale : " + this._Scale.ToString() + "} ";
			return text + "{Offset : " + this._Offset.ToString() + "} ";
		}
	}
}
