using System;
using UnityEngine;
using UnityEngine.UI;

public class MoneySlot : MonoBehaviour
{
	private GameController gc;

	public InvItem item;

	public Agent agent;

	public InvDatabase database;

	public InvInterface invInterface;

	private Image itemImage;

	private Text moneyText;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.itemImage = base.gameObject.transform.GetChild(0).GetComponent<Image>();
		this.moneyText = base.gameObject.transform.GetChild(1).GetComponent<Text>();
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		try
		{
			this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		}
		catch
		{
		}
		this.database = this.agent.GetComponent<InvDatabase>();
		this.invInterface = this.agent.mainGUI.invInterface;
	}

	public void RealStartB()
	{
		try
		{
			this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
			this.database = this.agent.GetComponent<InvDatabase>();
			this.invInterface = this.agent.mainGUI.invInterface;
		}
		catch
		{
			Debug.LogError("Couldn't Get MoneySlot");
		}
	}

	public void LateUpdateMoneySlot()
	{
		if (!this.gc.gameEventsStarted)
		{
			return;
		}
		if (this.database.money != null)
		{
			this.item = this.database.money;
			this.moneyText.text = string.Empty + this.item.invItemCount;
		}
		else
		{
			this.item = null;
			this.itemImage.enabled = false;
			this.moneyText.text = "0";
		}
	}
}
