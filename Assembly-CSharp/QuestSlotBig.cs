using System;
using UnityEngine;
using UnityEngine.UI;

public class QuestSlotBig : MonoBehaviour
{
	private GameController gc;

	public GameObject go;

	public Agent agent;

	public QuestSheet questSheet;

	public Image questBackground;

	public Text questTitle;

	public Text questDescription;

	private void Start()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.questSheet = base.transform.parent.GetComponent<QuestSheet>();
		this.questBackground = base.transform.FindChild("QuestBackground").GetComponent<Image>();
		this.questTitle = base.transform.FindChild("QuestTitle").GetComponent<Text>();
		this.questDescription = base.transform.FindChild("QuestDescription").GetComponent<Text>();
	}

	public void GetQuestInfo()
	{
		this.agent = this.questSheet.openedByPlayer;
		this.questTitle.text = this.gc.nameDB.GetName(this.agent.agentName + "_Q", "Unlock");
		this.questDescription.text = this.gc.nameDB.GetName("D_" + this.agent.agentName + "_Q", "Unlock");
		this.questTitle.text = this.gc.nameDB.GetName("BigQuest", "Interface") + "\n(" + this.gc.nameDB.GetName("ComingSoon", "Interface") + ")";
		this.questDescription.text = string.Empty;
	}

	private void Update()
	{
	}
}
