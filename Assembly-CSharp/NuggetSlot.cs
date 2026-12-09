using System;
using UnityEngine;
using UnityEngine.UI;

public class NuggetSlot : MonoBehaviour
{
	private GameController gc;

	public InvItem item;

	public InvInterface invInterface;

	private Image itemImage;

	private Text nuggetText;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.itemImage = base.gameObject.transform.GetChild(0).GetComponent<Image>();
		this.nuggetText = base.gameObject.transform.GetChild(1).GetComponent<Text>();
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		this.invInterface = this.gc.mainGUI.invInterface;
	}

	public void UpdateNuggetText()
	{
		this.nuggetText.text = string.Empty + this.gc.sessionDataBig.nuggets;
	}

	private void Update()
	{
		if (!this.gc.gameEventsStarted)
		{
			return;
		}
		this.UpdateNuggetText();
	}
}
