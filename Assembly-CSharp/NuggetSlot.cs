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

	public int previousNuggetCount;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.itemImage = base.gameObject.transform.GetChild(0).GetComponent<Image>();
		this.nuggetText = base.gameObject.transform.GetChild(1).GetComponent<Text>();
		this.previousNuggetCount = 99999;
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
		if (this.gc.sessionDataBig.nuggets != this.previousNuggetCount)
		{
			this.nuggetText.text = this.gc.sessionDataBig.nuggets.ToString();
			this.previousNuggetCount = this.gc.sessionDataBig.nuggets;
		}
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
