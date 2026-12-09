using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelEditorMenus : MonoBehaviour
{
	private GameController gc;

	private LevelEditor levelEditor;

	private GameObject campaignEditor;

	private InputField campaignNameField;

	private InputField campaignDescriptionField;

	private InputField numLevelsField;

	private GameObject levelSettings;

	private Text levelRandomizedText;

	private Text selectUserLevelText;

	private Text levelThemeText;

	public string campaignName;

	public string campaignDescription;

	public int numLevels;

	public List<string> levelNameList = new List<string>();

	public List<int> levelThemeList = new List<int>();

	public List<LevelData> levelList = new List<LevelData>();

	private bool userCreated;

	private int levelTheme;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.levelEditor = base.GetComponent<LevelEditor>();
		this.campaignEditor = base.transform.Find("Unused").transform.Find("CampaignEditor").gameObject;
		this.campaignNameField = this.campaignEditor.transform.Find("CampaignName").GetComponent<InputField>();
		this.campaignDescriptionField = this.campaignEditor.transform.Find("CampaignDescription").GetComponent<InputField>();
		this.numLevelsField = this.campaignEditor.transform.Find("NumLevels").GetComponent<InputField>();
		this.levelSettings = base.transform.Find("Unused").transform.Find("LevelSettings").gameObject;
		this.levelRandomizedText = this.levelSettings.transform.Find("LevelRandomized").transform.Find("Text2").GetComponent<Text>();
		this.selectUserLevelText = this.levelSettings.transform.Find("SelectUserLevel").transform.Find("Text2").GetComponent<Text>();
		this.levelThemeText = this.levelSettings.transform.Find("LevelTheme").transform.Find("Text2").GetComponent<Text>();
	}

	public void PressedChunkEditorButton()
	{
	}

	public void PressedLevelEditorButton()
	{
	}

	public void PressedCampaignEditorButton()
	{
		this.SetCampaignName(string.Empty);
		this.SetCampaignDescription(string.Empty);
		this.SetNumLevels(0);
		this.levelNameList.Clear();
		this.levelThemeList.Clear();
		this.levelList.Clear();
	}

	public void SetCampaignName(string newName)
	{
		this.campaignName = newName;
		this.campaignNameField.text = this.campaignName;
	}

	public void SetCampaignDescription(string newName)
	{
		this.campaignDescription = newName;
		this.campaignDescriptionField.text = this.campaignDescription;
	}

	public void SetNumLevels(int newNum)
	{
		this.numLevels = newNum;
		this.numLevelsField.text = newNum.ToString();
	}

	public void EnteredNumLevels()
	{
		this.SetNumLevels(0);
		if (this.numLevelsField.text != string.Empty)
		{
			this.SetNumLevels(int.Parse(this.numLevelsField.text));
		}
	}

	public void PressedLevelListButton()
	{
		this.levelEditor.PressedLoadLevelListCampaign();
	}

	public void PressedCampaignSaveButton()
	{
		this.levelEditor.SaveCampaign(true);
	}

	public void PressedCampaignLoadButton()
	{
		this.levelEditor.PressedLoadCampaigns();
	}

	public void PressedIncreaseLevelRandomized()
	{
		if (this.userCreated)
		{
			this.userCreated = false;
		}
		else
		{
			this.userCreated = true;
		}
	}

	public void PressedDecreaseLevelRandomized()
	{
		this.PressedIncreaseLevelRandomized();
	}

	public void PressedSelectUserLevel()
	{
		this.levelEditor.PressedLoadLevels();
	}

	public void SetLevelThemeText()
	{
		this.levelThemeText.text = this.gc.nameDB.GetName("Floor" + (this.levelTheme + 1) + "Name", "Interface");
	}

	public void PressedIncreaseLevelTheme()
	{
		this.levelTheme++;
		if (this.levelTheme > 5)
		{
			this.levelTheme = 0;
		}
		this.SetLevelThemeText();
	}

	public void PressedDecreaseLevelTheme()
	{
		this.levelTheme--;
		if (this.levelTheme < 0)
		{
			this.levelTheme = 5;
		}
		this.SetLevelThemeText();
	}

	public void PressedLevelSettingsOKButton()
	{
	}
}
