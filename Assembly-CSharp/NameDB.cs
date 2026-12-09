using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Google2u;
using UnityEngine;

public class NameDB : MonoBehaviour
{
	public GameController gc;

	public string language;

	public static bool gotFanTranslations;

	public bool setupNameDB;

	public static Dictionary<string, string> fanAgent = new Dictionary<string, string>();

	public static Dictionary<string, string> fanItem = new Dictionary<string, string>();

	public static Dictionary<string, string> fanObject = new Dictionary<string, string>();

	public static Dictionary<string, string> fanStatusEffect = new Dictionary<string, string>();

	public static Dictionary<string, string> fanInterface = new Dictionary<string, string>();

	public static Dictionary<string, string> fanDialogue = new Dictionary<string, string>();

	public static Dictionary<string, string> fanDescription = new Dictionary<string, string>();

	public static Dictionary<string, string> fanUnlock = new Dictionary<string, string>();

	private static string SPLIT_RE = ",(?=(?:[^\"]*\"[^\"]*\")*(?![^\"]*\"))";

	private static string LINE_SPLIT_RE = "\\r\\n|\\n\\r|\\n|\\r";

	private static char[] TRIM_CHARS = new char[] { '"' };

	private void Awake()
	{
	}

	public void RealAwake()
	{
		this.gc = GameController.gameController;
		if (this.gc.sessionDataBig.gameLanguage != string.Empty && this.gc.sessionDataBig.gameLanguage != null)
		{
			this.language = this.gc.sessionDataBig.gameLanguage;
		}
		else
		{
			this.language = "english";
		}
		if ((this.gc.sessionDataBig.fanTranslationsOn || this.gc.translationFiles) && !NameDB.gotFanTranslations)
		{
			this.GetTranslations();
		}
		if (this.gc.sessionDataBig.fanTranslationsOn)
		{
			string name = this.gc.nameDB.GetName("SpecialCharacterSizeFitting", "Interface");
			if (name == "True" || name == "true" || name == "TRUE")
			{
				this.gc.sessionDataBig.specialCharacterSizeFitting = true;
			}
			string name2 = this.gc.nameDB.GetName("PolishCharacters", "Interface");
			if (name2 == "True" || name2 == "true" || name2 == "TRUE")
			{
				this.gc.sessionDataBig.usePolishCharacters = true;
			}
		}
		else
		{
			this.gc.sessionDataBig.specialCharacterSizeFitting = false;
			this.gc.sessionDataBig.usePolishCharacters = false;
		}
	}

	private void Start()
	{
	}

	public void GetTranslations()
	{
		base.StartCoroutine(this.GetCSV("SOR Names - AgentNameDB"));
		base.StartCoroutine(this.GetCSV("SOR Names - ItemNameDB"));
		base.StartCoroutine(this.GetCSV("SOR Names - ObjectNameDB"));
		base.StartCoroutine(this.GetCSV("SOR Names - StatusEffectNameDB"));
		base.StartCoroutine(this.GetCSV("SOR Names - InterfaceNameDB"));
		base.StartCoroutine(this.GetCSV("SOR Names - DialogueNameDB"));
		base.StartCoroutine(this.GetCSV("SOR Names - DescriptionNameDB"));
		base.StartCoroutine(this.GetCSV("SOR Names - UnlockNameDB"));
		NameDB.gotFanTranslations = true;
	}

	private IEnumerator GetCSV(string csvFileName)
	{
		string myText = string.Empty;
		WWW www = new WWW(string.Concat(new string[]
		{
			"file://",
			Application.dataPath,
			"/Localization/",
			csvFileName,
			".csv"
		}));
		yield return www;
		if (www.error == null || www.error == string.Empty)
		{
			myText = www.text;
		}
		else
		{
			Debug.Log("Couldn't find file " + csvFileName + ".csv");
		}
		Dictionary<string, string> myDic = null;
		switch (csvFileName)
		{
		case "SOR Names - AgentNameDB":
			myDic = NameDB.fanAgent;
			break;
		case "SOR Names - ItemNameDB":
			myDic = NameDB.fanItem;
			break;
		case "SOR Names - ObjectNameDB":
			myDic = NameDB.fanObject;
			break;
		case "SOR Names - StatusEffectNameDB":
			myDic = NameDB.fanStatusEffect;
			break;
		case "SOR Names - InterfaceNameDB":
			myDic = NameDB.fanInterface;
			break;
		case "SOR Names - DialogueNameDB":
			myDic = NameDB.fanDialogue;
			break;
		case "SOR Names - DescriptionNameDB":
			myDic = NameDB.fanDescription;
			break;
		case "SOR Names - UnlockNameDB":
			myDic = NameDB.fanUnlock;
			break;
		}
		if (myDic != null)
		{
			myDic.Clear();
			string[] array = Regex.Split(myText, NameDB.LINE_SPLIT_RE);
			for (int i = 1; i < array.Length; i++)
			{
				string[] array2 = Regex.Split(array[i], NameDB.SPLIT_RE);
				if (array2.Length != 0 && !(array2[0] == string.Empty))
				{
					if (array2[2] == string.Empty)
					{
						string text = Regex.Replace(array2[1], "^\"|\"$", string.Empty);
						text = text.Replace("\"\"", "\"");
						myDic.Add(array2[0], text);
					}
					else
					{
						string text2 = Regex.Replace(array2[2], "^\"|\"$", string.Empty);
						text2 = text2.Replace("\"\"", "\"");
						myDic.Add(array2[0], text2);
					}
				}
			}
		}
		yield break;
	}

	public AgentNameDBRow GetRowAgent(string in_RowString)
	{
		return this.gc.AgentNames.Rows[(int)Enum.Parse(typeof(AgentNameDB.rowIds), in_RowString)];
	}

	public ItemNameDBRow GetRowItem(string in_RowString)
	{
		return this.gc.ItemNames.Rows[(int)Enum.Parse(typeof(ItemNameDB.rowIds), in_RowString)];
	}

	public ObjectNameDBRow GetRowObject(string in_RowString)
	{
		return this.gc.ObjectNames.Rows[(int)Enum.Parse(typeof(ObjectNameDB.rowIds), in_RowString)];
	}

	public StatusEffectNameDBRow GetRowStatusEffect(string in_RowString)
	{
		return this.gc.StatusEffectNames.Rows[(int)Enum.Parse(typeof(StatusEffectNameDB.rowIds), in_RowString)];
	}

	public InterfaceNameDBRow GetRowInterface(string in_RowString)
	{
		return this.gc.InterfaceNames.Rows[(int)Enum.Parse(typeof(InterfaceNameDB.rowIds), in_RowString)];
	}

	public DialogueNameDBRow GetRowDialogue(string in_RowString)
	{
		return this.gc.DialogueNames.Rows[(int)Enum.Parse(typeof(DialogueNameDB.rowIds), in_RowString)];
	}

	public DescriptionNameDBRow GetRowDescription(string in_RowString)
	{
		return this.gc.DescriptionNames.Rows[(int)Enum.Parse(typeof(DescriptionNameDB.rowIds), in_RowString)];
	}

	public UnlockNameDBRow GetRowUnlock(string in_RowString)
	{
		return this.gc.UnlockNames.Rows[(int)Enum.Parse(typeof(UnlockNameDB.rowIds), in_RowString)];
	}

	public string GetName(string myName, string type)
	{
		if (type != null)
		{
			if (NameDB.<>f__switch$map58 == null)
			{
				NameDB.<>f__switch$map58 = new Dictionary<string, int>(8)
				{
					{ "Agent", 0 },
					{ "Item", 1 },
					{ "Object", 2 },
					{ "StatusEffect", 3 },
					{ "Interface", 4 },
					{ "Dialogue", 5 },
					{ "Description", 6 },
					{ "Unlock", 7 }
				};
			}
			int num;
			if (NameDB.<>f__switch$map58.TryGetValue(type, out num))
			{
				switch (num)
				{
				case 0:
					try
					{
						if (this.gc.sessionDataBig.fanTranslationsOn)
						{
							return NameDB.fanAgent[myName];
						}
						string text = string.Empty;
						string text2 = this.language;
						switch (text2)
						{
						case "english":
							return this.GetRowAgent(myName)._English;
						case "schinese":
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyAgent(myName);
							}
							text = this.GetRowAgent(myName)._Chinese;
							break;
						case "german":
							text = this.GetRowAgent(myName)._German;
							break;
						case "spanish":
							text = this.GetRowAgent(myName)._Spanish;
							break;
						case "brazilian":
							text = this.GetRowAgent(myName)._Brazilian;
							break;
						case "russian":
							text = this.GetRowAgent(myName)._Russian;
							break;
						case "french":
							text = this.GetRowAgent(myName)._French;
							break;
						case "koreana":
							text = this.GetRowAgent(myName)._Korean;
							break;
						}
						if (text == string.Empty)
						{
							text = this.GetRowAgent(myName)._English;
						}
						return text;
					}
					catch
					{
					}
					goto IL_0F67;
				case 1:
					try
					{
						if (this.gc.sessionDataBig.fanTranslationsOn)
						{
							return NameDB.fanItem[myName];
						}
						string text3 = string.Empty;
						string text4 = this.language;
						switch (text4)
						{
						case "english":
							return this.GetRowItem(myName)._English;
						case "schinese":
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyItem(myName);
							}
							text3 = this.GetRowItem(myName)._Chinese;
							break;
						case "german":
							text3 = this.GetRowItem(myName)._German;
							break;
						case "spanish":
							text3 = this.GetRowItem(myName)._Spanish;
							break;
						case "brazilian":
							text3 = this.GetRowItem(myName)._Brazilian;
							break;
						case "russian":
							text3 = this.GetRowItem(myName)._Russian;
							break;
						case "french":
							text3 = this.GetRowItem(myName)._French;
							break;
						case "koreana":
							text3 = this.GetRowItem(myName)._Korean;
							break;
						}
						if (text3 == string.Empty)
						{
							text3 = this.GetRowItem(myName)._English;
						}
						return text3;
					}
					catch
					{
					}
					goto IL_0F67;
				case 2:
					try
					{
						if (this.gc.sessionDataBig.fanTranslationsOn)
						{
							return NameDB.fanObject[myName];
						}
						string text5 = string.Empty;
						string text6 = this.language;
						switch (text6)
						{
						case "english":
							return this.GetRowObject(myName)._English;
						case "schinese":
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyObject(myName);
							}
							text5 = this.GetRowObject(myName)._Chinese;
							break;
						case "german":
							text5 = this.GetRowObject(myName)._German;
							break;
						case "spanish":
							text5 = this.GetRowObject(myName)._Spanish;
							break;
						case "brazilian":
							text5 = this.GetRowObject(myName)._Brazilian;
							break;
						case "russian":
							text5 = this.GetRowObject(myName)._Russian;
							break;
						case "french":
							text5 = this.GetRowObject(myName)._French;
							break;
						case "koreana":
							text5 = this.GetRowObject(myName)._Korean;
							break;
						}
						if (text5 == string.Empty)
						{
							text5 = this.GetRowObject(myName)._English;
						}
						return text5;
					}
					catch
					{
					}
					goto IL_0F67;
				case 3:
					try
					{
						if (this.gc.sessionDataBig.fanTranslationsOn)
						{
							return NameDB.fanStatusEffect[myName];
						}
						string text7 = string.Empty;
						string text8 = this.language;
						switch (text8)
						{
						case "english":
							return this.GetRowStatusEffect(myName)._English;
						case "schinese":
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyStatusEffect(myName);
							}
							text7 = this.GetRowStatusEffect(myName)._Chinese;
							break;
						case "german":
							text7 = this.GetRowStatusEffect(myName)._German;
							break;
						case "spanish":
							text7 = this.GetRowStatusEffect(myName)._Spanish;
							break;
						case "brazilian":
							text7 = this.GetRowStatusEffect(myName)._Brazilian;
							break;
						case "russian":
							text7 = this.GetRowStatusEffect(myName)._Russian;
							break;
						case "french":
							text7 = this.GetRowStatusEffect(myName)._French;
							break;
						case "koreana":
							text7 = this.GetRowStatusEffect(myName)._Korean;
							break;
						}
						if (text7 == string.Empty)
						{
							text7 = this.GetRowStatusEffect(myName)._English;
						}
						return text7;
					}
					catch
					{
					}
					goto IL_0F67;
				case 4:
					try
					{
						if (this.gc.sessionDataBig.fanTranslationsOn)
						{
							return NameDB.fanInterface[myName];
						}
						string text9 = string.Empty;
						string text10 = this.language;
						switch (text10)
						{
						case "english":
							return this.GetRowInterface(myName)._English;
						case "schinese":
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyInterface(myName);
							}
							text9 = this.GetRowInterface(myName)._Chinese;
							break;
						case "german":
							text9 = this.GetRowInterface(myName)._German;
							break;
						case "spanish":
							text9 = this.GetRowInterface(myName)._Spanish;
							break;
						case "brazilian":
							text9 = this.GetRowInterface(myName)._Brazilian;
							break;
						case "russian":
							text9 = this.GetRowInterface(myName)._Russian;
							break;
						case "french":
							text9 = this.GetRowInterface(myName)._French;
							break;
						case "koreana":
							text9 = this.GetRowInterface(myName)._Korean;
							break;
						}
						if (text9 == string.Empty)
						{
							text9 = this.GetRowInterface(myName)._English;
						}
						return text9;
					}
					catch
					{
					}
					goto IL_0F67;
				case 5:
					try
					{
						if (this.gc.sessionDataBig.fanTranslationsOn)
						{
							return NameDB.fanDialogue[myName];
						}
						string text11 = string.Empty;
						string text12 = this.language;
						switch (text12)
						{
						case "english":
							return this.GetRowDialogue(myName)._English;
						case "schinese":
							text11 = this.GetRowDialogue(myName)._Chinese;
							break;
						case "german":
							text11 = this.GetRowDialogue(myName)._German;
							break;
						case "spanish":
							text11 = this.GetRowDialogue(myName)._Spanish;
							break;
						case "brazilian":
							text11 = this.GetRowDialogue(myName)._Brazilian;
							break;
						case "russian":
							text11 = this.GetRowDialogue(myName)._Russian;
							break;
						case "french":
							text11 = this.GetRowDialogue(myName)._French;
							break;
						case "koreana":
							text11 = this.GetRowDialogue(myName)._Korean;
							break;
						}
						if (text11 == string.Empty)
						{
							text11 = this.GetRowDialogue(myName)._English;
						}
						return text11;
					}
					catch
					{
						return "E_NoDialog";
					}
					break;
				case 6:
					break;
				case 7:
					try
					{
						if (this.gc.sessionDataBig.fanTranslationsOn)
						{
							return NameDB.fanUnlock[myName];
						}
						string text13 = string.Empty;
						string text14 = this.language;
						switch (text14)
						{
						case "english":
							return this.GetRowUnlock(myName)._English;
						case "schinese":
							text13 = this.GetRowUnlock(myName)._Chinese;
							break;
						case "german":
							text13 = this.GetRowUnlock(myName)._German;
							break;
						case "spanish":
							text13 = this.GetRowUnlock(myName)._Spanish;
							break;
						case "brazilian":
							text13 = this.GetRowUnlock(myName)._Brazilian;
							break;
						case "russian":
							text13 = this.GetRowUnlock(myName)._Russian;
							break;
						case "french":
							text13 = this.GetRowUnlock(myName)._French;
							break;
						case "koreana":
							text13 = this.GetRowUnlock(myName)._Korean;
							break;
						}
						if (text13 == string.Empty)
						{
							text13 = this.GetRowUnlock(myName)._English;
						}
						return text13;
					}
					catch
					{
					}
					goto IL_0F67;
				case 8:
					goto IL_0F62;
				default:
					goto IL_0F62;
				}
				try
				{
					if (this.gc.sessionDataBig.fanTranslationsOn)
					{
						return NameDB.fanDescription[myName];
					}
					string text15 = string.Empty;
					string text16 = this.language;
					switch (text16)
					{
					case "english":
						return this.GetRowDescription(myName)._English;
					case "schinese":
						if (this.gc.chineseVersion)
						{
							myName = this.ChineseOnlyDescription(myName);
						}
						text15 = this.GetRowDescription(myName)._Chinese;
						break;
					case "german":
						text15 = this.GetRowDescription(myName)._German;
						break;
					case "spanish":
						text15 = this.GetRowDescription(myName)._Spanish;
						break;
					case "brazilian":
						text15 = this.GetRowDescription(myName)._Brazilian;
						break;
					case "russian":
						text15 = this.GetRowDescription(myName)._Russian;
						break;
					case "french":
						text15 = this.GetRowDescription(myName)._French;
						break;
					case "koreana":
						text15 = this.GetRowDescription(myName)._Korean;
						break;
					}
					if (text15 == string.Empty)
					{
						text15 = this.GetRowDescription(myName)._English;
					}
					return text15;
				}
				catch
				{
				}
			}
		}
		IL_0F62:
		IL_0F67:
		return "E_" + myName;
	}

	public string ChineseOnlyAgent(string myName)
	{
		if (myName == "Slave" || myName == "FormerSlave" || myName == "Slavemaster" || myName == "Cop" || myName == "Cop2" || myName == "Cannibal" || myName == "Zombie" || myName == "Gangbanger" || myName == "GangbangerB" || myName == "DrugDealer")
		{
			return myName + "_Chinese";
		}
		return myName;
	}

	public string ChineseOnlyObject(string myName)
	{
		if (myName == "PoliceBox" || myName == "DrugDen" || myName == "PoliceStation" || myName == "Prison")
		{
			return myName + "_Chinese";
		}
		return myName;
	}

	public string ChineseOnlyItem(string myName)
	{
		if (myName == "PoliceBaton" || myName == "SlaveHelmet" || myName == "SlaveHelmetRemote" || myName == "Cocaine" || myName == "Cigarettes" || myName == "Syringe" || myName == "Steroids" || myName == "CigaretteLighter" || myName == "Cannibalize" || myName == "Enslave" || myName == "ZombieSpit")
		{
			return myName + "_Chinese";
		}
		return myName;
	}

	public string ChineseOnlyStatusEffect(string myName)
	{
		if (myName == "FleshFeast" || myName == "FleshFeast2" || myName == "Zombify" || myName == "Bloodlust" || myName == "Bloodlust2" || myName == "Addict" || myName == "Withdrawal" || myName == "Nicotine" || myName == "AboveTheLaw" || myName == "CannibalizeRestoresHealth")
		{
			return myName + "_Chinese";
		}
		return myName;
	}

	public string ChineseOnlyInterface(string myName)
	{
		if (myName == "LevelFeelingZombies_Name")
		{
			return myName + "_Chinese";
		}
		return myName;
	}

	public string ChineseOnlyDescription(string myName)
	{
		if (myName == "Slavemaster" || myName == "Cop" || myName == "Cannibal" || myName == "Zombie" || myName == "Gangbanger" || myName == "GangbangerB" || myName == "Businessman" || myName == "PoliceBaton" || myName == "Cocaine" || myName == "Steroids" || myName == "IdentifyWand" || myName == "Cannibalize" || myName == "Enslave" || myName == "ZombieSpit" || myName == "Zombify" || myName == "Addict" || myName == "Withdrawal" || myName == "Nicotine" || myName == "AboveTheLaw" || myName == "SlaveHelmet" || myName == "SlaveHelmetRemote" || myName == "LevelFeelingZombies1" || myName == "LevelFeelingZombies2" || myName == "FeelingGood" || myName == "CanBorrowMoney" || myName == "Handcuffs" || myName == "TheLaw")
		{
			return myName + "_Chinese";
		}
		return myName;
	}
}
