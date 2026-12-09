using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class EquippedItemSlot : MonoBehaviour
{
	private GameController gc;

	public InvItem item;

	public Agent agent;

	public InvDatabase database;

	public InvInterface invInterface;

	public Image itemImage;

	public Text countText;

	public Image extraSlotImage;

	private int previousCount;

	public string slotType;

	public bool flashing;

	private bool realStarted;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.itemImage = base.gameObject.transform.GetChild(0).GetComponent<Image>();
		this.countText = base.gameObject.transform.GetChild(1).GetComponent<Text>();
		this.extraSlotImage = base.gameObject.transform.GetChild(2).GetComponent<Image>();
	}

	private void Start()
	{
		base.StartCoroutine(this.YieldUntilMultStart());
	}

	public void RealStartB()
	{
		base.StartCoroutine(this.YieldUntilMultStart());
	}

	private IEnumerator YieldUntilMultStart()
	{
		while (!this.gc.gameEventsStarted)
		{
			yield return null;
		}
		this.RealStart();
		yield break;
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.slotType = base.name;
		if (this.agent == null)
		{
			this.agent = base.transform.parent.transform.parent.GetComponentInParent<NonClickableGUI>().agent;
		}
		this.database = this.agent.GetComponent<InvDatabase>();
		this.invInterface = this.agent.mainGUI.invInterface;
		if (this.agent.controllerType != "Keyboard" && this.gc.demoMode)
		{
			if (this.slotType == "SpecialAbilitySlot")
			{
				this.extraSlotImage.gameObject.SetActive(true);
				this.extraSlotImage.sprite = this.gc.playerControl.buttonLT;
			}
			else if (this.slotType == "WeaponSlot")
			{
				this.extraSlotImage.gameObject.SetActive(true);
				this.extraSlotImage.sprite = this.gc.playerControl.buttonRT;
			}
		}
	}

	public IEnumerator itemCountFlash()
	{
		this.countText.color = Color.white;
		this.flashing = true;
		yield return null;
		yield return null;
		this.countText.color = Color.red;
		this.flashing = false;
		yield break;
	}

	public void MakeNotUsable()
	{
		this.itemImage.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 128);
	}

	public void MakeUsable()
	{
		this.itemImage.color = Color.white;
	}

	public void LateUpdateEquippedItemSlot()
	{
		if (!this.gc.gameEventsStarted || !this.realStarted || this.database == null)
		{
			return;
		}
		if (this.database.equippedWeapon != null)
		{
			string text = this.slotType;
			if (text != null)
			{
				if (!(text == "WeaponSlot"))
				{
					if (!(text == "ArmorSlot"))
					{
						if (!(text == "ArmorHeadSlot"))
						{
							if (text == "SpecialAbilitySlot")
							{
								this.item = this.database.equippedSpecialAbility;
							}
						}
						else
						{
							this.item = this.database.equippedArmorHead;
						}
					}
					else
					{
						this.item = this.database.equippedArmor;
					}
				}
				else
				{
					this.item = this.database.equippedWeapon;
				}
			}
			if (this.item == null)
			{
				if (this.itemImage.enabled)
				{
					this.itemImage.enabled = false;
				}
				return;
			}
			if (!this.itemImage.enabled)
			{
				this.itemImage.enabled = true;
			}
			this.itemImage.sprite = this.item.itemIcon;
			if ((this.slotType == "WeaponSlot" && (this.item.itemType == "WeaponProjectile" || this.item.itemType == "WeaponThrown" || this.item.itemType == "WeaponMelee") && this.item.invItemName != "Fist") || (this.slotType == "ArmorSlot" && this.item.isArmor) || (this.slotType == "ArmorHeadSlot" && this.item.isArmorHead) || (this.slotType == "SpecialAbilitySlot" && this.item.stackable))
			{
				if (this.item.invItemCount != this.previousCount || !this.countText.enabled)
				{
					this.countText.text = this.item.invItemCount.ToString();
				}
				if (this.item.noCountText)
				{
					this.countText.text = string.Empty;
				}
				if (!this.countText.enabled)
				{
					this.countText.enabled = true;
				}
				if (this.item.rechargeAmount > 0)
				{
					if (this.item.invItemCount > 1)
					{
						this.countText.color = Color.red;
						this.countText.rectTransform.localScale = new Vector3(0.2f, 0.2f, 1f);
						if (this.item.invItemCount == this.item.rechargeAmount && this.item.rechargeAmount - 1 != this.previousCount)
						{
							this.countText.text = (this.item.rechargeAmount - 1).ToString();
						}
						if (this.item.invItemCount < this.previousCount)
						{
							int num = int.Parse(this.countText.text);
							num--;
							this.countText.text = string.Empty + num;
						}
					}
					else if (this.countText.enabled)
					{
						this.countText.enabled = false;
					}
				}
				else if (this.item.lowCountThreshold >= this.item.invItemCount)
				{
					if (this.slotType == "SpecialAbilitySlot" && this.item.invItemCount == 0 && this.item.itemType != "WeaponProjectile" && this.item.invItemName != "ProtectiveShell")
					{
						this.countText.rectTransform.localScale = new Vector3(0f, 0f, 0f);
					}
					else
					{
						if (!this.flashing)
						{
							this.countText.color = Color.red;
						}
						this.countText.rectTransform.localScale = new Vector3(0.2f, 0.2f, 1f);
						if (this.item.invItemCount < this.previousCount && this.slotType != "SpecialAbilitySlot")
						{
							base.StartCoroutine(this.itemCountFlash());
						}
					}
				}
				else
				{
					if (!this.flashing)
					{
						this.countText.color = Color.white;
					}
					this.countText.rectTransform.localScale = new Vector3(0.15f, 0.15f, 1f);
				}
			}
			else if (this.countText.enabled)
			{
				this.countText.enabled = false;
			}
			this.previousCount = this.item.invItemCount;
		}
		else
		{
			this.item = null;
			if (this.itemImage.enabled)
			{
				this.itemImage.enabled = false;
			}
			if (this.countText.enabled)
			{
				this.countText.enabled = false;
			}
		}
	}
}
