using System;
using UnityEngine;
using UnityEngine.UI;

public class MoneySlot : MonoBehaviour
{
	private GameController gc;

	public GameObject go;

	public InvItem item;

	public Agent agent;

	public InvDatabase database;

	public InvInterface invInterface;

	private Image itemImage;

	private Text moneyText;

	public int previousMoneyCount;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.go = base.gameObject;
		this.itemImage = base.gameObject.transform.GetChild(0).GetComponent<Image>();
		this.moneyText = base.gameObject.transform.GetChild(1).GetComponent<Text>();
		this.previousMoneyCount = 99999;
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		if (base.transform.parent.GetComponent<ScrollingMenu>() != null)
		{
			this.agent = base.transform.GetComponentInParent<MainGUI>().agent;
		}
		else
		{
			try
			{
				this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
			}
			catch
			{
			}
		}
		this.database = this.agent.GetComponent<InvDatabase>();
		this.invInterface = this.agent.mainGUI.invInterface;
	}

	public void RealStartB()
	{
		try
		{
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
			if (this.item.invItemCount != this.previousMoneyCount)
			{
				this.moneyText.text = this.item.invItemCount.ToString();
				this.previousMoneyCount = this.item.invItemCount;
			}
		}
		else
		{
			this.item = null;
			if (this.itemImage.enabled)
			{
				this.itemImage.enabled = false;
			}
			if (this.previousMoneyCount != 0)
			{
				this.moneyText.text = "0";
				this.previousMoneyCount = 0;
			}
		}
	}
}
