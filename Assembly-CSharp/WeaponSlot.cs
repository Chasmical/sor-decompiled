using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSlot : MonoBehaviour
{
	private GameController gc;

	public InvItem item;

	private Agent agent;

	public InvDatabase database;

	public InvInterface invInterface;

	private Image itemImage;

	private Text countText;

	private int previousCount;

	private void Awake()
	{
		this.itemImage = base.gameObject.transform.GetChild(0).GetComponent<Image>();
		this.countText = base.gameObject.transform.GetChild(1).GetComponent<Text>();
	}

	private void Start()
	{
		this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		this.database = this.agent.GetComponent<InvDatabase>();
		this.invInterface = this.agent.mainGUI.invInterface;
	}

	public IEnumerator itemCountFlash()
	{
		this.countText.color = Color.white;
		yield return null;
		yield return null;
		this.countText.color = Color.red;
		yield break;
	}

	private void Update()
	{
		if (this.database.equippedWeapon != null)
		{
			this.item = this.database.equippedWeapon;
			this.itemImage.enabled = true;
			this.itemImage.sprite = this.item.itemIcon;
			if ((this.item.itemType == "WeaponProjectile" || this.item.itemType == "WeaponThrown" || this.item.itemType == "WeaponMelee") && this.item.invItemName != "Fist")
			{
				if (this.item.invItemCount != this.previousCount || !this.countText.enabled)
				{
					this.countText.text = this.item.invItemCount.ToString();
				}
				this.countText.enabled = true;
				if (this.item.lowCountThreshold >= this.item.invItemCount)
				{
					this.countText.color = Color.red;
					this.countText.rectTransform.localScale = new Vector3(0.2f, 0.2f, 1f);
					if (this.item.invItemCount < this.previousCount)
					{
						base.StartCoroutine(this.itemCountFlash());
					}
				}
				else
				{
					this.countText.color = Color.white;
					this.countText.rectTransform.localScale = new Vector3(0.15f, 0.15f, 1f);
				}
			}
			else
			{
				this.countText.enabled = false;
			}
			this.previousCount = this.item.invItemCount;
		}
		else
		{
			this.item = null;
			this.itemImage.enabled = false;
			this.countText.enabled = false;
		}
	}
}
