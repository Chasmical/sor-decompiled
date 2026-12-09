using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffDisplay : MonoBehaviour
{
	private GameController gc;

	public Agent agent;

	public GameObject equippedItemSlotPrefab;

	public GameObject myArmorSlot;

	public GameObject myArmorHeadSlot;

	public GameObject mySpecialAbilitySlot;

	public EquippedItemSlot specialAbilitySlot;

	public bool hasSpecialAbility;

	public EquippedItemSlot weaponSlot;

	public MoneySlot moneySlot;

	public int slotsFilled;

	public List<GameObject> myBuffs = new List<GameObject>();

	public List<EquippedItemSlot> myArmors = new List<EquippedItemSlot>();

	public Vector3 originalPos;

	private bool realStarted;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.weaponSlot = base.transform.Find("WeaponSlot").GetComponent<EquippedItemSlot>();
		this.moneySlot = base.transform.Find("MoneySlot").GetComponent<MoneySlot>();
		this.originalPos = base.transform.localPosition;
	}

	private void Start()
	{
	}

	public void RealStart()
	{
		this.realStarted = true;
		this.agent = base.transform.GetComponentInParent<NonClickableGUI>().agent;
		base.transform.localPosition = this.originalPos;
		if (this.gc.fourPlayerMode)
		{
			if (this.agent.isPlayer == 1 || this.agent.isPlayer == 2)
			{
				base.transform.localPosition = new Vector2(base.transform.localPosition.x, base.transform.localPosition.y + 48f);
			}
			else if (this.agent.isPlayer == 3 || this.agent.isPlayer == 4)
			{
				base.transform.localPosition = new Vector2(base.transform.localPosition.x, base.transform.localPosition.y - 48f);
			}
		}
	}

	public void RealStartB()
	{
		if (this.specialAbilitySlot != null)
		{
			this.specialAbilitySlot.agent = this.agent;
			this.specialAbilitySlot.RealStartB();
		}
		this.weaponSlot.agent = this.agent;
		this.weaponSlot.RealStartB();
		this.moneySlot.agent = this.agent;
		this.moneySlot.RealStartB();
		for (int i = 0; i < this.myArmors.Count; i++)
		{
			this.myArmors[i].agent = this.agent;
			this.myArmors[i].RealStartB();
		}
	}

	public void AddSpecialAbility()
	{
		if (this.specialAbilitySlot == null)
		{
			Vector2 vector = new Vector2(100f, 100f);
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.equippedItemSlotPrefab, vector, base.transform.rotation);
			gameObject.name = "SpecialAbilitySlot";
			this.mySpecialAbilitySlot = gameObject;
			this.specialAbilitySlot = this.mySpecialAbilitySlot.GetComponent<EquippedItemSlot>();
			this.hasSpecialAbility = true;
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
			this.specialAbilitySlot.itemImage.enabled = false;
			this.specialAbilitySlot.countText.text = string.Empty;
			this.slotsFilled++;
			this.myBuffs.Add(gameObject);
		}
	}

	public void RemoveSpecialAbility()
	{
		this.slotsFilled--;
		this.hasSpecialAbility = false;
		this.myBuffs.Remove(this.mySpecialAbilitySlot);
		global::UnityEngine.Object.Destroy(this.mySpecialAbilitySlot);
		this.specialAbilitySlot = null;
	}

	public void AddArmor(string armorType)
	{
		if (this.gc.levelType == "HomeBase")
		{
			return;
		}
		for (int i = 0; i < this.myArmors.Count; i++)
		{
			if (this.myArmors[i].slotType == "ArmorSlot" && armorType == "Armor")
			{
				return;
			}
			if (this.myArmors[i].slotType == "ArmorHeadSlot" && armorType == "ArmorHead")
			{
				return;
			}
		}
		if (!this.gc.loadComplete)
		{
			base.StartCoroutine(this.AddArmorWait(armorType));
		}
		else
		{
			this.AddArmor2(armorType);
		}
	}

	public IEnumerator AddArmorWait(string armorType)
	{
		yield return null;
		this.AddArmor2(armorType);
		yield break;
	}

	public void AddArmor2(string armorType)
	{
		Vector2 vector = new Vector2(100f, 100f);
		GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>(this.equippedItemSlotPrefab, vector, base.transform.rotation);
		if (armorType != null)
		{
			if (!(armorType == "Armor"))
			{
				if (armorType == "ArmorHead")
				{
					gameObject.name = "ArmorHeadSlot";
					this.myArmorHeadSlot = gameObject;
				}
			}
			else
			{
				gameObject.name = "ArmorSlot";
				this.myArmorSlot = gameObject;
			}
		}
		this.myArmors.Add(gameObject.GetComponent<EquippedItemSlot>());
		gameObject.transform.SetParent(base.transform);
		gameObject.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
		this.slotsFilled++;
		this.myBuffs.Add(gameObject);
	}

	public void RemoveArmor(string armorType)
	{
		if (armorType != null)
		{
			if (!(armorType == "Armor"))
			{
				if (armorType == "ArmorHead")
				{
					if (this.myArmorHeadSlot != null)
					{
						this.myBuffs.Remove(this.myArmorHeadSlot);
						this.myArmors.Remove(this.myArmorHeadSlot.GetComponent<EquippedItemSlot>());
						global::UnityEngine.Object.Destroy(this.myArmorHeadSlot);
					}
				}
			}
			else if (this.myArmorSlot != null)
			{
				this.myBuffs.Remove(this.myArmorSlot);
				this.myArmors.Remove(this.myArmorSlot.GetComponent<EquippedItemSlot>());
				global::UnityEngine.Object.Destroy(this.myArmorSlot);
			}
		}
		this.slotsFilled++;
	}

	public void AddStatusEffect()
	{
		this.slotsFilled--;
	}

	public void RemoveStatusEffect()
	{
		this.slotsFilled--;
	}

	public void LateUpdateBuffDisplay()
	{
		if (!this.gc.gameEventsStarted || !this.realStarted)
		{
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if (this.agent.isPlayer == 1)
		{
			num = -814f;
			num2 = 434f;
		}
		else if (this.agent.isPlayer == 2)
		{
			num = 253f;
			num2 = 434f;
		}
		else if (this.agent.isPlayer == 3)
		{
			num = -814f;
			num2 = 434f;
		}
		else if (this.agent.isPlayer == 4)
		{
			num = 253f;
			num2 = 434f;
		}
		int num3 = 2;
		int num4 = 0;
		if (this.agent.isPlayer == 1 || this.agent.isPlayer == 3)
		{
			for (int i = 0; i < this.myBuffs.Count; i++)
			{
				GameObject gameObject = this.myBuffs[i];
				gameObject.transform.localPosition = new Vector2(num + (float)num3 * 80f, num2 + (float)num4 * 80f);
				num3++;
			}
		}
		else if (this.agent.isPlayer == 2 || this.agent.isPlayer == 4)
		{
			num3 = -1;
			for (int j = 0; j < this.myBuffs.Count; j++)
			{
				GameObject gameObject = this.myBuffs[j];
				gameObject.transform.localPosition = new Vector2(num + (float)num3 * 80f, num2 + (float)num4 * 80f);
				num3--;
			}
		}
	}
}
