using System;
using UnityEngine;

public class MeleeColliders : MonoBehaviour
{
	public GameController gc;

	public Transform tr;

	public GameObject go;

	public Transform meleeTr;

	public Transform arm1Tr;

	public Transform meleeHitboxTr;

	public float myScale;

	public GameObject fistCollider1;

	public GameObject fistCollider2;

	public GameObject fistCollider3;

	public GameObject fistCollider4;

	public GameObject fistCollider5;

	public GameObject fistCollider6;

	public GameObject fistCollider7;

	public GameObject fistCollider8;

	public GameObject fistCollider9;

	public GameObject fistCollider10;

	public GameObject stabCollider1;

	public GameObject stabCollider2;

	public GameObject stabCollider3;

	public GameObject stabCollider4;

	public GameObject stabCollider5;

	public GameObject swingCollider1;

	public GameObject swingCollider2;

	public GameObject swingCollider3;

	public GameObject swingCollider4;

	public GameObject swingCollider5;

	public BoxCollider2D boxCollider1;

	public BoxCollider2D boxCollider2;

	public BoxCollider2D boxCollider3;

	public BoxCollider2D boxCollider4;

	public BoxCollider2D boxCollider5;

	public Transform fistTr;

	public Transform stabTr;

	public Transform swingTr;

	public Melee melee;

	public MeleeHitbox meleeHitbox;

	private void Awake()
	{
		this.gc = GameController.gameController;
		this.tr = base.transform;
		this.go = base.gameObject;
		this.meleeTr = this.tr.parent.GetChild(0).transform;
		this.arm1Tr = this.tr.parent.GetChild(0).GetChild(0).transform;
		this.fistTr = this.tr.GetChild(0).transform;
		this.stabTr = this.tr.GetChild(1).transform;
		this.swingTr = this.tr.GetChild(2).transform;
		this.fistCollider1 = this.fistTr.GetChild(0).gameObject;
		this.fistCollider2 = this.fistTr.GetChild(1).gameObject;
		this.fistCollider3 = this.fistTr.GetChild(2).gameObject;
		this.fistCollider4 = this.fistTr.GetChild(3).gameObject;
		this.fistCollider5 = this.fistTr.GetChild(4).gameObject;
		this.fistCollider6 = this.fistTr.GetChild(5).gameObject;
		this.fistCollider7 = this.fistTr.GetChild(6).gameObject;
		this.fistCollider8 = this.fistTr.GetChild(7).gameObject;
		this.fistCollider9 = this.fistTr.GetChild(8).gameObject;
		this.fistCollider10 = this.fistTr.GetChild(9).gameObject;
		this.stabCollider1 = this.stabTr.GetChild(0).gameObject;
		this.stabCollider2 = this.stabTr.GetChild(1).gameObject;
		this.stabCollider3 = this.stabTr.GetChild(2).gameObject;
		this.stabCollider4 = this.stabTr.GetChild(3).gameObject;
		this.stabCollider5 = this.stabTr.GetChild(4).gameObject;
		this.swingCollider1 = this.swingTr.GetChild(0).gameObject;
		this.swingCollider2 = this.swingTr.GetChild(1).gameObject;
		this.swingCollider3 = this.swingTr.GetChild(2).gameObject;
		this.swingCollider4 = this.swingTr.GetChild(3).gameObject;
		this.swingCollider5 = this.swingTr.GetChild(4).gameObject;
		this.meleeHitbox = this.arm1Tr.GetChild(0).GetComponent<MeleeHitbox>();
		this.meleeHitboxTr = this.meleeHitbox.transform;
		this.melee = this.meleeTr.GetComponent<Melee>();
	}

	private void OnDisable()
	{
		this.fistCollider1.SetActive(false);
		this.fistCollider2.SetActive(false);
		this.fistCollider3.SetActive(false);
		this.fistCollider4.SetActive(false);
		this.fistCollider5.SetActive(false);
		this.fistCollider6.SetActive(false);
		this.fistCollider7.SetActive(false);
		this.fistCollider8.SetActive(false);
		this.fistCollider9.SetActive(false);
		this.fistCollider10.SetActive(false);
		this.stabCollider1.SetActive(false);
		this.stabCollider2.SetActive(false);
		this.stabCollider3.SetActive(false);
		this.stabCollider4.SetActive(false);
		this.stabCollider5.SetActive(false);
		this.swingCollider1.SetActive(false);
		this.swingCollider2.SetActive(false);
		this.swingCollider3.SetActive(false);
		this.swingCollider4.SetActive(false);
		this.swingCollider5.SetActive(false);
	}

	private void FixedUpdate()
	{
		this.myScale = this.meleeTr.localScale.x;
		string animClass = this.melee.animClass;
		if (animClass != null)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(animClass);
			if (num <= 1634178241U)
			{
				if (num <= 1362497906U)
				{
					if (num != 735694647U)
					{
						if (num != 1362497906U)
						{
							return;
						}
						if (!(animClass == "FistLunge"))
						{
							return;
						}
						this.tr.position = this.arm1Tr.position;
						if (this.fistTr.localEulerAngles.z != 0f)
						{
							this.fistTr.localEulerAngles = Vector3.zero;
						}
						if (this.myScale < 1.3f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.3f && this.myScale < 1.5f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.5f && this.myScale < 1.7f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.7f && this.myScale < 1.9f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.9f && this.myScale < 2.1f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(true);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.1f && this.myScale < 2.3f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(true);
							this.fistCollider6.SetActive(true);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.3f && this.myScale < 2.5f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(true);
							this.fistCollider6.SetActive(true);
							this.fistCollider7.SetActive(true);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.5f && this.myScale < 2.7f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(true);
							this.fistCollider6.SetActive(true);
							this.fistCollider7.SetActive(true);
							this.fistCollider8.SetActive(true);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.7f && this.myScale < 2.9f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(true);
							this.fistCollider6.SetActive(true);
							this.fistCollider7.SetActive(true);
							this.fistCollider8.SetActive(true);
							this.fistCollider9.SetActive(true);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.9f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(true);
							this.fistCollider6.SetActive(true);
							this.fistCollider7.SetActive(true);
							this.fistCollider8.SetActive(true);
							this.fistCollider9.SetActive(true);
							this.fistCollider10.SetActive(true);
							return;
						}
					}
					else
					{
						if (!(animClass == "Fist"))
						{
							return;
						}
						this.tr.position = this.arm1Tr.position;
						if (this.fistTr.localEulerAngles.z != 0f)
						{
							this.fistTr.localEulerAngles = Vector3.zero;
						}
						if (this.myScale < 1.3f)
						{
							this.fistCollider1.SetActive(true);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.3f && this.myScale < 1.5f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(true);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.5f && this.myScale < 1.7f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(true);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.7f && this.myScale < 1.9f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(true);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 1.9f && this.myScale < 2.1f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(true);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.1f && this.myScale < 2.3f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(true);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.3f && this.myScale < 2.5f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(true);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.5f && this.myScale < 2.7f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(true);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.7f && this.myScale < 2.9f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(true);
							this.fistCollider10.SetActive(false);
							return;
						}
						if (this.myScale >= 2.9f)
						{
							this.fistCollider1.SetActive(false);
							this.fistCollider2.SetActive(false);
							this.fistCollider3.SetActive(false);
							this.fistCollider4.SetActive(false);
							this.fistCollider5.SetActive(false);
							this.fistCollider6.SetActive(false);
							this.fistCollider7.SetActive(false);
							this.fistCollider8.SetActive(false);
							this.fistCollider9.SetActive(false);
							this.fistCollider10.SetActive(true);
							return;
						}
					}
				}
				else if (num != 1510039273U)
				{
					if (num != 1634178241U)
					{
						return;
					}
					if (!(animClass == "Stab"))
					{
						return;
					}
					this.tr.position = this.meleeHitboxTr.position;
					if (this.myScale < 1.15f)
					{
						this.stabCollider1.SetActive(true);
						this.stabCollider2.SetActive(false);
						this.stabCollider3.SetActive(false);
						this.stabCollider4.SetActive(false);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.15f && this.myScale < 1.25f)
					{
						this.stabCollider1.SetActive(false);
						this.stabCollider2.SetActive(true);
						this.stabCollider3.SetActive(false);
						this.stabCollider4.SetActive(false);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.25f && this.myScale < 1.35f)
					{
						this.stabCollider1.SetActive(false);
						this.stabCollider2.SetActive(false);
						this.stabCollider3.SetActive(true);
						this.stabCollider4.SetActive(false);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.35f && this.myScale < 1.45f)
					{
						this.stabCollider1.SetActive(false);
						this.stabCollider2.SetActive(false);
						this.stabCollider3.SetActive(false);
						this.stabCollider4.SetActive(true);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.45f)
					{
						this.stabCollider1.SetActive(false);
						this.stabCollider2.SetActive(false);
						this.stabCollider3.SetActive(false);
						this.stabCollider4.SetActive(false);
						this.stabCollider5.SetActive(true);
						return;
					}
				}
				else
				{
					if (!(animClass == "Swing"))
					{
						return;
					}
					this.tr.position = this.arm1Tr.position;
					if (this.myScale < 1.15f)
					{
						this.swingCollider1.SetActive(true);
						this.swingCollider2.SetActive(false);
						this.swingCollider3.SetActive(false);
						this.swingCollider4.SetActive(false);
						this.swingCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.15f && this.myScale < 1.25f)
					{
						this.swingCollider1.SetActive(false);
						this.swingCollider2.SetActive(true);
						this.swingCollider3.SetActive(false);
						this.swingCollider4.SetActive(false);
						this.swingCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.25f && this.myScale < 1.35f)
					{
						this.swingCollider1.SetActive(false);
						this.swingCollider2.SetActive(false);
						this.swingCollider3.SetActive(true);
						this.swingCollider4.SetActive(false);
						this.swingCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.35f && this.myScale < 1.45f)
					{
						this.swingCollider1.SetActive(false);
						this.swingCollider2.SetActive(false);
						this.swingCollider3.SetActive(false);
						this.swingCollider4.SetActive(true);
						this.swingCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.45f)
					{
						this.swingCollider1.SetActive(false);
						this.swingCollider2.SetActive(false);
						this.swingCollider3.SetActive(false);
						this.swingCollider4.SetActive(false);
						this.swingCollider5.SetActive(true);
						return;
					}
				}
			}
			else if (num <= 2101442008U)
			{
				if (num != 1829690253U)
				{
					if (num != 2101442008U)
					{
						return;
					}
					if (!(animClass == "StabLunge"))
					{
						return;
					}
					this.tr.position = this.meleeHitboxTr.position;
					if (this.myScale < 1.15f)
					{
						this.stabCollider1.SetActive(true);
						this.stabCollider2.SetActive(false);
						this.stabCollider3.SetActive(false);
						this.stabCollider4.SetActive(false);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.15f && this.myScale < 1.25f)
					{
						this.stabCollider1.SetActive(true);
						this.stabCollider2.SetActive(true);
						this.stabCollider3.SetActive(false);
						this.stabCollider4.SetActive(false);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.25f && this.myScale < 1.35f)
					{
						this.stabCollider1.SetActive(true);
						this.stabCollider2.SetActive(true);
						this.stabCollider3.SetActive(true);
						this.stabCollider4.SetActive(false);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.35f && this.myScale < 1.45f)
					{
						this.stabCollider1.SetActive(true);
						this.stabCollider2.SetActive(true);
						this.stabCollider3.SetActive(true);
						this.stabCollider4.SetActive(true);
						this.stabCollider5.SetActive(false);
						return;
					}
					if (this.myScale >= 1.45f)
					{
						this.stabCollider1.SetActive(true);
						this.stabCollider2.SetActive(true);
						this.stabCollider3.SetActive(true);
						this.stabCollider4.SetActive(true);
						this.stabCollider5.SetActive(true);
						return;
					}
				}
				else
				{
					if (!(animClass == "ClawLunge"))
					{
						return;
					}
					this.tr.position = this.arm1Tr.position;
					if (this.fistTr.localEulerAngles.z != 315f)
					{
						this.fistTr.localEulerAngles = new Vector3(0f, 0f, 315f);
					}
					if (this.myScale < 1.3f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(false);
						this.fistCollider3.SetActive(false);
						this.fistCollider4.SetActive(false);
						this.fistCollider5.SetActive(false);
						this.fistCollider6.SetActive(false);
						this.fistCollider7.SetActive(false);
						this.fistCollider8.SetActive(false);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 1.3f && this.myScale < 1.5f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(false);
						this.fistCollider4.SetActive(false);
						this.fistCollider5.SetActive(false);
						this.fistCollider6.SetActive(false);
						this.fistCollider7.SetActive(false);
						this.fistCollider8.SetActive(false);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 1.5f && this.myScale < 1.7f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(false);
						this.fistCollider5.SetActive(false);
						this.fistCollider6.SetActive(false);
						this.fistCollider7.SetActive(false);
						this.fistCollider8.SetActive(false);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 1.7f && this.myScale < 1.9f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(true);
						this.fistCollider5.SetActive(false);
						this.fistCollider6.SetActive(false);
						this.fistCollider7.SetActive(false);
						this.fistCollider8.SetActive(false);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 1.9f && this.myScale < 2.1f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(true);
						this.fistCollider5.SetActive(true);
						this.fistCollider6.SetActive(false);
						this.fistCollider7.SetActive(false);
						this.fistCollider8.SetActive(false);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 2.1f && this.myScale < 2.3f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(true);
						this.fistCollider5.SetActive(true);
						this.fistCollider6.SetActive(true);
						this.fistCollider7.SetActive(false);
						this.fistCollider8.SetActive(false);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 2.3f && this.myScale < 2.5f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(true);
						this.fistCollider5.SetActive(true);
						this.fistCollider6.SetActive(true);
						this.fistCollider7.SetActive(true);
						this.fistCollider8.SetActive(false);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 2.5f && this.myScale < 2.7f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(true);
						this.fistCollider5.SetActive(true);
						this.fistCollider6.SetActive(true);
						this.fistCollider7.SetActive(true);
						this.fistCollider8.SetActive(true);
						this.fistCollider9.SetActive(false);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 2.7f && this.myScale < 2.9f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(true);
						this.fistCollider5.SetActive(true);
						this.fistCollider6.SetActive(true);
						this.fistCollider7.SetActive(true);
						this.fistCollider8.SetActive(true);
						this.fistCollider9.SetActive(true);
						this.fistCollider10.SetActive(false);
						return;
					}
					if (this.myScale >= 2.9f)
					{
						this.fistCollider1.SetActive(true);
						this.fistCollider2.SetActive(true);
						this.fistCollider3.SetActive(true);
						this.fistCollider4.SetActive(true);
						this.fistCollider5.SetActive(true);
						this.fistCollider6.SetActive(true);
						this.fistCollider7.SetActive(true);
						this.fistCollider8.SetActive(true);
						this.fistCollider9.SetActive(true);
						this.fistCollider10.SetActive(true);
						return;
					}
				}
			}
			else if (num != 2618527024U)
			{
				if (num != 3360772482U)
				{
					return;
				}
				if (!(animClass == "Claw"))
				{
					return;
				}
				this.tr.position = this.arm1Tr.position;
				if (this.fistTr.localEulerAngles.z != 315f)
				{
					this.fistTr.localEulerAngles = new Vector3(0f, 0f, 315f);
				}
				if (this.myScale < 1.3f)
				{
					this.fistCollider1.SetActive(true);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 1.3f && this.myScale < 1.5f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(true);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 1.5f && this.myScale < 1.7f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(true);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 1.7f && this.myScale < 1.9f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(true);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 1.9f && this.myScale < 2.1f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(true);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 2.1f && this.myScale < 2.3f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(true);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 2.3f && this.myScale < 2.5f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(true);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 2.5f && this.myScale < 2.7f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(true);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 2.7f && this.myScale < 2.9f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(true);
					this.fistCollider10.SetActive(false);
					return;
				}
				if (this.myScale >= 2.9f)
				{
					this.fistCollider1.SetActive(false);
					this.fistCollider2.SetActive(false);
					this.fistCollider3.SetActive(false);
					this.fistCollider4.SetActive(false);
					this.fistCollider5.SetActive(false);
					this.fistCollider6.SetActive(false);
					this.fistCollider7.SetActive(false);
					this.fistCollider8.SetActive(false);
					this.fistCollider9.SetActive(false);
					this.fistCollider10.SetActive(true);
					return;
				}
			}
			else
			{
				if (!(animClass == "SwingLunge"))
				{
					return;
				}
				this.tr.position = this.arm1Tr.position;
				if (this.myScale < 1.15f)
				{
					this.swingCollider1.SetActive(true);
					this.swingCollider2.SetActive(false);
					this.swingCollider3.SetActive(false);
					this.swingCollider4.SetActive(false);
					this.swingCollider5.SetActive(false);
					return;
				}
				if (this.myScale >= 1.15f && this.myScale < 1.25f)
				{
					this.swingCollider1.SetActive(true);
					this.swingCollider2.SetActive(true);
					this.swingCollider3.SetActive(false);
					this.swingCollider4.SetActive(false);
					this.swingCollider5.SetActive(false);
					return;
				}
				if (this.myScale >= 1.25f && this.myScale < 1.35f)
				{
					this.swingCollider1.SetActive(true);
					this.swingCollider2.SetActive(true);
					this.swingCollider3.SetActive(true);
					this.swingCollider4.SetActive(false);
					this.swingCollider5.SetActive(false);
					return;
				}
				if (this.myScale >= 1.35f && this.myScale < 1.45f)
				{
					this.swingCollider1.SetActive(true);
					this.swingCollider2.SetActive(true);
					this.swingCollider3.SetActive(true);
					this.swingCollider4.SetActive(true);
					this.swingCollider5.SetActive(false);
					return;
				}
				if (this.myScale >= 1.45f)
				{
					this.swingCollider1.SetActive(true);
					this.swingCollider2.SetActive(true);
					this.swingCollider3.SetActive(true);
					this.swingCollider4.SetActive(true);
					this.swingCollider5.SetActive(true);
				}
			}
		}
	}
}
