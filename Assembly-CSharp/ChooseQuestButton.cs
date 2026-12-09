using System;
using UnityEngine;
using UnityEngine.UI;

public class ChooseQuestButton : MonoBehaviour
{
	public GameController gc;

	public GameObject go;

	public Quests quests;

	public Quest quest;

	public Image myImage;

	public Text myText;

	public QuestSheet questSheet;

	public Button button;

	private void Awake()
	{
		this.myText = base.transform.GetChild(0).GetComponent<Text>();
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.quests = this.gc.scriptObject.GetComponent<Quests>();
		this.myImage = base.GetComponent<Image>();
		this.button = base.GetComponent<Button>();
	}

	private void Start()
	{
	}

	public void PressedChoose()
	{
	}
}
