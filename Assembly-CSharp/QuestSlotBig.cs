using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Vectrosity;

public class QuestSlotBig : MonoBehaviour
{
	private GameController gc;

	public GameObject go;

	public Agent agent;

	public QuestSheet questSheet;

	public Image questBackground;

	public Text questTitle;

	public Text questDescription;

	public List<VectorLine> questLines = new List<VectorLine>();

	public Material lineMaterial;

	public Texture lineTexture;

	public CanvasGroup canvasGroup;

	public Text optionalText;

	public Image questColorIndicator;

	public Transform questColorIndicatorTr;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.questSheet = base.transform.parent.GetComponent<QuestSheet>();
		this.questBackground = base.transform.Find("QuestBackground").GetComponent<Image>();
		this.questTitle = base.transform.Find("QuestTitle").GetComponent<Text>();
		this.questDescription = base.transform.Find("QuestDescription").GetComponent<Text>();
		this.canvasGroup = base.GetComponent<CanvasGroup>();
		this.optionalText = base.transform.Find("OptionalText").GetComponent<Text>();
		this.optionalText.text = this.gc.nameDB.GetName("BigQuest", "Interface") + " (" + this.gc.nameDB.GetName("Optional", "Interface") + ")";
		this.questColorIndicator = base.transform.Find("QuestColorIndicator").GetComponent<Image>();
		this.questColorIndicatorTr = this.questColorIndicator.transform;
	}

	public string GetLevelName()
	{
		switch (this.gc.levelTheme)
		{
		case 0:
			return this.gc.nameDB.GetName("Floor1Name", "Interface");
		case 1:
			return this.gc.nameDB.GetName("Floor2Name", "Interface");
		case 2:
			return this.gc.nameDB.GetName("Floor3Name", "Interface");
		case 3:
			return this.gc.nameDB.GetName("Floor4Name", "Interface");
		case 4:
			return this.gc.nameDB.GetName("Floor5Name", "Interface");
		default:
			return string.Empty;
		}
	}

	public void GetQuestInfo()
	{
		this.canvasGroup.alpha = 0f;
	}

	private void Update()
	{
	}
}
