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
		if (this.gc.sessionDataBig.gameLanguage != "" && this.gc.sessionDataBig.gameLanguage != null)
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
				return;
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
		string myText = "";
		WWW www = new WWW(string.Concat(new string[]
		{
			"file://",
			Application.dataPath,
			"/Localization/",
			csvFileName,
			".csv"
		}));
		yield return www;
		if (www.error == null || www.error == "")
		{
			myText = www.text;
		}
		else
		{
			Debug.Log("Couldn't find file " + csvFileName + ".csv");
		}
		Dictionary<string, string> dictionary = null;
		if (csvFileName != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(csvFileName);
			if (num <= 764479577U)
			{
				if (num <= 158515510U)
				{
					if (num != 97274654U)
					{
						if (num == 158515510U)
						{
							if (csvFileName == "SOR Names - ItemNameDB")
							{
								dictionary = NameDB.fanItem;
							}
						}
					}
					else if (csvFileName == "SOR Names - ObjectNameDB")
					{
						dictionary = NameDB.fanObject;
					}
				}
				else if (num != 427840394U)
				{
					if (num == 764479577U)
					{
						if (csvFileName == "SOR Names - UnlockNameDB")
						{
							dictionary = NameDB.fanUnlock;
						}
					}
				}
				else if (csvFileName == "SOR Names - InterfaceNameDB")
				{
					dictionary = NameDB.fanInterface;
				}
			}
			else if (num <= 2079843107U)
			{
				if (num != 1931173296U)
				{
					if (num == 2079843107U)
					{
						if (csvFileName == "SOR Names - DialogueNameDB")
						{
							dictionary = NameDB.fanDialogue;
						}
					}
				}
				else if (csvFileName == "SOR Names - AgentNameDB")
				{
					dictionary = NameDB.fanAgent;
				}
			}
			else if (num != 3689078038U)
			{
				if (num == 3790524079U)
				{
					if (csvFileName == "SOR Names - DescriptionNameDB")
					{
						dictionary = NameDB.fanDescription;
					}
				}
			}
			else if (csvFileName == "SOR Names - StatusEffectNameDB")
			{
				dictionary = NameDB.fanStatusEffect;
			}
		}
		if (dictionary != null)
		{
			dictionary.Clear();
			string[] array = Regex.Split(myText, NameDB.LINE_SPLIT_RE);
			for (int i = 1; i < array.Length; i++)
			{
				string[] array2 = Regex.Split(array[i], NameDB.SPLIT_RE);
				if (array2.Length != 0 && !(array2[0] == ""))
				{
					if (array2[2] == "")
					{
						string text = Regex.Replace(array2[1], "^\"|\"$", "");
						text = text.Replace("\"\"", "\"");
						dictionary.Add(array2[0], text);
					}
					else
					{
						string text2 = Regex.Replace(array2[2], "^\"|\"$", "");
						text2 = text2.Replace("\"\"", "\"");
						dictionary.Add(array2[0], text2);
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
			uint num = <PrivateImplementationDetails>.ComputeStringHash(type);
			if (num <= 2097155536U)
			{
				if (num <= 1716769139U)
				{
					if (num != 526680070U)
					{
						if (num != 1716769139U)
						{
							goto IL_11CE;
						}
						if (!(type == "Dialogue"))
						{
							goto IL_11CE;
						}
						goto IL_0BBB;
					}
					else if (!(type == "Item"))
					{
						goto IL_11CE;
					}
				}
				else if (num != 1725856265U)
				{
					if (num != 2097155536U)
					{
						goto IL_11CE;
					}
					if (!(type == "Interface"))
					{
						goto IL_11CE;
					}
					goto IL_099C;
				}
				else
				{
					if (!(type == "Description"))
					{
						goto IL_11CE;
					}
					goto IL_0DBB;
				}
			}
			else if (num <= 3598348650U)
			{
				if (num != 2625214837U)
				{
					if (num != 3598348650U)
					{
						goto IL_11CE;
					}
					if (!(type == "StatusEffect"))
					{
						goto IL_11CE;
					}
					goto IL_077D;
				}
				else
				{
					if (!(type == "Unlock"))
					{
						goto IL_11CE;
					}
					goto IL_0FDA;
				}
			}
			else if (num != 3851314394U)
			{
				if (num != 4121228870U)
				{
					goto IL_11CE;
				}
				if (!(type == "Agent"))
				{
					goto IL_11CE;
				}
				try
				{
					if (this.gc.sessionDataBig.fanTranslationsOn)
					{
						return NameDB.fanAgent[myName];
					}
					string text = "";
					string text2 = this.language;
					if (text2 != null)
					{
						num = <PrivateImplementationDetails>.ComputeStringHash(text2);
						if (num <= 2499415067U)
						{
							if (num <= 505713757U)
							{
								if (num != 380651494U)
								{
									if (num == 505713757U)
									{
										if (text2 == "brazilian")
										{
											text = this.GetRowAgent(myName)._Brazilian;
										}
									}
								}
								else if (text2 == "russian")
								{
									text = this.GetRowAgent(myName)._Russian;
								}
							}
							else if (num != 599131013U)
							{
								if (num == 2499415067U)
								{
									if (text2 == "english")
									{
										return this.GetRowAgent(myName)._English;
									}
								}
							}
							else if (text2 == "french")
							{
								text = this.GetRowAgent(myName)._French;
							}
						}
						else if (num <= 3210859552U)
						{
							if (num != 2805355685U)
							{
								if (num == 3210859552U)
								{
									if (text2 == "koreana")
									{
										text = this.GetRowAgent(myName)._Korean;
									}
								}
							}
							else if (text2 == "schinese")
							{
								if (this.gc.chineseVersion)
								{
									myName = this.ChineseOnlyAgent(myName);
								}
								text = this.GetRowAgent(myName)._Chinese;
							}
						}
						else if (num != 3405445907U)
						{
							if (num == 3719199419U)
							{
								if (text2 == "spanish")
								{
									text = this.GetRowAgent(myName)._Spanish;
								}
							}
						}
						else if (text2 == "german")
						{
							text = this.GetRowAgent(myName)._German;
						}
					}
					if (text == "")
					{
						text = this.GetRowAgent(myName)._English;
					}
					return text;
				}
				catch
				{
					goto IL_11CE;
				}
			}
			else
			{
				if (!(type == "Object"))
				{
					goto IL_11CE;
				}
				goto IL_055E;
			}
			try
			{
				if (this.gc.sessionDataBig.fanTranslationsOn)
				{
					return NameDB.fanItem[myName];
				}
				string text3 = "";
				string text2 = this.language;
				if (text2 != null)
				{
					num = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num <= 2499415067U)
					{
						if (num <= 505713757U)
						{
							if (num != 380651494U)
							{
								if (num == 505713757U)
								{
									if (text2 == "brazilian")
									{
										text3 = this.GetRowItem(myName)._Brazilian;
									}
								}
							}
							else if (text2 == "russian")
							{
								text3 = this.GetRowItem(myName)._Russian;
							}
						}
						else if (num != 599131013U)
						{
							if (num == 2499415067U)
							{
								if (text2 == "english")
								{
									return this.GetRowItem(myName)._English;
								}
							}
						}
						else if (text2 == "french")
						{
							text3 = this.GetRowItem(myName)._French;
						}
					}
					else if (num <= 3210859552U)
					{
						if (num != 2805355685U)
						{
							if (num == 3210859552U)
							{
								if (text2 == "koreana")
								{
									text3 = this.GetRowItem(myName)._Korean;
								}
							}
						}
						else if (text2 == "schinese")
						{
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyItem(myName);
							}
							text3 = this.GetRowItem(myName)._Chinese;
						}
					}
					else if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (text2 == "spanish")
							{
								text3 = this.GetRowItem(myName)._Spanish;
							}
						}
					}
					else if (text2 == "german")
					{
						text3 = this.GetRowItem(myName)._German;
					}
				}
				if (text3 == "")
				{
					text3 = this.GetRowItem(myName)._English;
				}
				return text3;
			}
			catch
			{
				goto IL_11CE;
			}
			IL_055E:
			try
			{
				if (this.gc.sessionDataBig.fanTranslationsOn)
				{
					return NameDB.fanObject[myName];
				}
				string text4 = "";
				string text2 = this.language;
				if (text2 != null)
				{
					num = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num <= 2499415067U)
					{
						if (num <= 505713757U)
						{
							if (num != 380651494U)
							{
								if (num == 505713757U)
								{
									if (text2 == "brazilian")
									{
										text4 = this.GetRowObject(myName)._Brazilian;
									}
								}
							}
							else if (text2 == "russian")
							{
								text4 = this.GetRowObject(myName)._Russian;
							}
						}
						else if (num != 599131013U)
						{
							if (num == 2499415067U)
							{
								if (text2 == "english")
								{
									return this.GetRowObject(myName)._English;
								}
							}
						}
						else if (text2 == "french")
						{
							text4 = this.GetRowObject(myName)._French;
						}
					}
					else if (num <= 3210859552U)
					{
						if (num != 2805355685U)
						{
							if (num == 3210859552U)
							{
								if (text2 == "koreana")
								{
									text4 = this.GetRowObject(myName)._Korean;
								}
							}
						}
						else if (text2 == "schinese")
						{
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyObject(myName);
							}
							text4 = this.GetRowObject(myName)._Chinese;
						}
					}
					else if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (text2 == "spanish")
							{
								text4 = this.GetRowObject(myName)._Spanish;
							}
						}
					}
					else if (text2 == "german")
					{
						text4 = this.GetRowObject(myName)._German;
					}
				}
				if (text4 == "")
				{
					text4 = this.GetRowObject(myName)._English;
				}
				return text4;
			}
			catch
			{
				goto IL_11CE;
			}
			IL_077D:
			try
			{
				if (this.gc.sessionDataBig.fanTranslationsOn)
				{
					return NameDB.fanStatusEffect[myName];
				}
				string text5 = "";
				string text2 = this.language;
				if (text2 != null)
				{
					num = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num <= 2499415067U)
					{
						if (num <= 505713757U)
						{
							if (num != 380651494U)
							{
								if (num == 505713757U)
								{
									if (text2 == "brazilian")
									{
										text5 = this.GetRowStatusEffect(myName)._Brazilian;
									}
								}
							}
							else if (text2 == "russian")
							{
								text5 = this.GetRowStatusEffect(myName)._Russian;
							}
						}
						else if (num != 599131013U)
						{
							if (num == 2499415067U)
							{
								if (text2 == "english")
								{
									return this.GetRowStatusEffect(myName)._English;
								}
							}
						}
						else if (text2 == "french")
						{
							text5 = this.GetRowStatusEffect(myName)._French;
						}
					}
					else if (num <= 3210859552U)
					{
						if (num != 2805355685U)
						{
							if (num == 3210859552U)
							{
								if (text2 == "koreana")
								{
									text5 = this.GetRowStatusEffect(myName)._Korean;
								}
							}
						}
						else if (text2 == "schinese")
						{
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyStatusEffect(myName);
							}
							text5 = this.GetRowStatusEffect(myName)._Chinese;
						}
					}
					else if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (text2 == "spanish")
							{
								text5 = this.GetRowStatusEffect(myName)._Spanish;
							}
						}
					}
					else if (text2 == "german")
					{
						text5 = this.GetRowStatusEffect(myName)._German;
					}
				}
				if (text5 == "")
				{
					text5 = this.GetRowStatusEffect(myName)._English;
				}
				return text5;
			}
			catch
			{
				goto IL_11CE;
			}
			IL_099C:
			try
			{
				if (this.gc.sessionDataBig.fanTranslationsOn)
				{
					return NameDB.fanInterface[myName];
				}
				string text6 = "";
				string text2 = this.language;
				if (text2 != null)
				{
					num = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num <= 2499415067U)
					{
						if (num <= 505713757U)
						{
							if (num != 380651494U)
							{
								if (num == 505713757U)
								{
									if (text2 == "brazilian")
									{
										text6 = this.GetRowInterface(myName)._Brazilian;
									}
								}
							}
							else if (text2 == "russian")
							{
								text6 = this.GetRowInterface(myName)._Russian;
							}
						}
						else if (num != 599131013U)
						{
							if (num == 2499415067U)
							{
								if (text2 == "english")
								{
									return this.GetRowInterface(myName)._English;
								}
							}
						}
						else if (text2 == "french")
						{
							text6 = this.GetRowInterface(myName)._French;
						}
					}
					else if (num <= 3210859552U)
					{
						if (num != 2805355685U)
						{
							if (num == 3210859552U)
							{
								if (text2 == "koreana")
								{
									text6 = this.GetRowInterface(myName)._Korean;
								}
							}
						}
						else if (text2 == "schinese")
						{
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyInterface(myName);
							}
							text6 = this.GetRowInterface(myName)._Chinese;
						}
					}
					else if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (text2 == "spanish")
							{
								text6 = this.GetRowInterface(myName)._Spanish;
							}
						}
					}
					else if (text2 == "german")
					{
						text6 = this.GetRowInterface(myName)._German;
					}
				}
				if (text6 == "")
				{
					text6 = this.GetRowInterface(myName)._English;
				}
				return text6;
			}
			catch
			{
				goto IL_11CE;
			}
			IL_0BBB:
			try
			{
				if (this.gc.sessionDataBig.fanTranslationsOn)
				{
					return NameDB.fanDialogue[myName];
				}
				string text7 = "";
				string text2 = this.language;
				if (text2 != null)
				{
					num = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num <= 2499415067U)
					{
						if (num <= 505713757U)
						{
							if (num != 380651494U)
							{
								if (num == 505713757U)
								{
									if (text2 == "brazilian")
									{
										text7 = this.GetRowDialogue(myName)._Brazilian;
									}
								}
							}
							else if (text2 == "russian")
							{
								text7 = this.GetRowDialogue(myName)._Russian;
							}
						}
						else if (num != 599131013U)
						{
							if (num == 2499415067U)
							{
								if (text2 == "english")
								{
									return this.GetRowDialogue(myName)._English;
								}
							}
						}
						else if (text2 == "french")
						{
							text7 = this.GetRowDialogue(myName)._French;
						}
					}
					else if (num <= 3210859552U)
					{
						if (num != 2805355685U)
						{
							if (num == 3210859552U)
							{
								if (text2 == "koreana")
								{
									text7 = this.GetRowDialogue(myName)._Korean;
								}
							}
						}
						else if (text2 == "schinese")
						{
							text7 = this.GetRowDialogue(myName)._Chinese;
						}
					}
					else if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (text2 == "spanish")
							{
								text7 = this.GetRowDialogue(myName)._Spanish;
							}
						}
					}
					else if (text2 == "german")
					{
						text7 = this.GetRowDialogue(myName)._German;
					}
				}
				if (text7 == "")
				{
					text7 = this.GetRowDialogue(myName)._English;
				}
				return text7;
			}
			catch
			{
				return "E_NoDialog";
			}
			IL_0DBB:
			try
			{
				if (this.gc.sessionDataBig.fanTranslationsOn)
				{
					return NameDB.fanDescription[myName];
				}
				string text8 = "";
				string text2 = this.language;
				if (text2 != null)
				{
					num = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num <= 2499415067U)
					{
						if (num <= 505713757U)
						{
							if (num != 380651494U)
							{
								if (num == 505713757U)
								{
									if (text2 == "brazilian")
									{
										text8 = this.GetRowDescription(myName)._Brazilian;
									}
								}
							}
							else if (text2 == "russian")
							{
								text8 = this.GetRowDescription(myName)._Russian;
							}
						}
						else if (num != 599131013U)
						{
							if (num == 2499415067U)
							{
								if (text2 == "english")
								{
									return this.GetRowDescription(myName)._English;
								}
							}
						}
						else if (text2 == "french")
						{
							text8 = this.GetRowDescription(myName)._French;
						}
					}
					else if (num <= 3210859552U)
					{
						if (num != 2805355685U)
						{
							if (num == 3210859552U)
							{
								if (text2 == "koreana")
								{
									text8 = this.GetRowDescription(myName)._Korean;
								}
							}
						}
						else if (text2 == "schinese")
						{
							if (this.gc.chineseVersion)
							{
								myName = this.ChineseOnlyDescription(myName);
							}
							text8 = this.GetRowDescription(myName)._Chinese;
						}
					}
					else if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (text2 == "spanish")
							{
								text8 = this.GetRowDescription(myName)._Spanish;
							}
						}
					}
					else if (text2 == "german")
					{
						text8 = this.GetRowDescription(myName)._German;
					}
				}
				if (text8 == "")
				{
					text8 = this.GetRowDescription(myName)._English;
				}
				return text8;
			}
			catch
			{
				goto IL_11CE;
			}
			IL_0FDA:
			try
			{
				if (this.gc.sessionDataBig.fanTranslationsOn)
				{
					return NameDB.fanUnlock[myName];
				}
				string text9 = "";
				string text2 = this.language;
				if (text2 != null)
				{
					num = <PrivateImplementationDetails>.ComputeStringHash(text2);
					if (num <= 2499415067U)
					{
						if (num <= 505713757U)
						{
							if (num != 380651494U)
							{
								if (num == 505713757U)
								{
									if (text2 == "brazilian")
									{
										text9 = this.GetRowUnlock(myName)._Brazilian;
									}
								}
							}
							else if (text2 == "russian")
							{
								text9 = this.GetRowUnlock(myName)._Russian;
							}
						}
						else if (num != 599131013U)
						{
							if (num == 2499415067U)
							{
								if (text2 == "english")
								{
									return this.GetRowUnlock(myName)._English;
								}
							}
						}
						else if (text2 == "french")
						{
							text9 = this.GetRowUnlock(myName)._French;
						}
					}
					else if (num <= 3210859552U)
					{
						if (num != 2805355685U)
						{
							if (num == 3210859552U)
							{
								if (text2 == "koreana")
								{
									text9 = this.GetRowUnlock(myName)._Korean;
								}
							}
						}
						else if (text2 == "schinese")
						{
							text9 = this.GetRowUnlock(myName)._Chinese;
						}
					}
					else if (num != 3405445907U)
					{
						if (num == 3719199419U)
						{
							if (text2 == "spanish")
							{
								text9 = this.GetRowUnlock(myName)._Spanish;
							}
						}
					}
					else if (text2 == "german")
					{
						text9 = this.GetRowUnlock(myName)._German;
					}
				}
				if (text9 == "")
				{
					text9 = this.GetRowUnlock(myName)._English;
				}
				return text9;
			}
			catch
			{
			}
		}
		IL_11CE:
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
