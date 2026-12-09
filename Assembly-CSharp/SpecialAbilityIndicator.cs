using System;
using UnityEngine;
using UnityEngine.UI;

public class SpecialAbilityIndicator : MonoBehaviour
{
	private GameController gc;

	public PlayfieldObject playfieldObject;

	public tk2dSprite spr;

	public SpriteRenderer spriteRenderer;

	public MeshRenderer meshRenderer;

	public Image image;

	public Transform tr;

	public Canvas canvas;

	public Animator animator;

	public static Sprite chloroformSpr;

	public static Sprite arrestSpr;

	public static Sprite biteSpr;

	public static Sprite tossSpr;

	public static Sprite possessSpr;

	public static Sprite stealSpr;

	private void Awake()
	{
		this.gc = GameController.gameController;
		SpecialAbilityIndicator.chloroformSpr = Resources.Load<Sprite>("ChloroformHankie");
		SpecialAbilityIndicator.arrestSpr = Resources.Load<Sprite>("Handcuffs");
		SpecialAbilityIndicator.biteSpr = Resources.Load<Sprite>("Bite");
		SpecialAbilityIndicator.tossSpr = Resources.Load<Sprite>("Toss");
		SpecialAbilityIndicator.possessSpr = Resources.Load<Sprite>("Possess");
		SpecialAbilityIndicator.stealSpr = Resources.Load<Sprite>("StealingGlove");
		this.animator = base.GetComponent<Animator>();
		this.tr = base.transform;
		this.image = base.transform.GetChild(0).GetComponent<Image>();
		this.image.enabled = false;
	}

	public void ShowIndicator(PlayfieldObject myObject, string specialAbilityType)
	{
		this.ShowIndicator(myObject, specialAbilityType, string.Empty);
	}

	public void ShowIndicator(PlayfieldObject myObject, string specialAbilityType, string extraInfo)
	{
		if (this.playfieldObject != myObject || !this.image.enabled)
		{
			if (specialAbilityType != null)
			{
				if (!(specialAbilityType == "Chloroform"))
				{
					if (!(specialAbilityType == "Handcuffs"))
					{
						if (!(specialAbilityType == "Bite"))
						{
							if (!(specialAbilityType == "Toss"))
							{
								if (!(specialAbilityType == "Possess"))
								{
									if (specialAbilityType == "Steal")
									{
										this.image.sprite = SpecialAbilityIndicator.stealSpr;
									}
								}
								else
								{
									this.image.sprite = SpecialAbilityIndicator.possessSpr;
								}
							}
							else
							{
								this.image.sprite = SpecialAbilityIndicator.tossSpr;
							}
						}
						else
						{
							this.image.sprite = SpecialAbilityIndicator.biteSpr;
						}
					}
					else
					{
						this.image.sprite = SpecialAbilityIndicator.arrestSpr;
					}
				}
				else
				{
					this.image.sprite = SpecialAbilityIndicator.chloroformSpr;
				}
			}
			if (extraInfo != null)
			{
				if (extraInfo == "Innocent")
				{
					this.image.color = new Color32(byte.MaxValue, 128, 128, byte.MaxValue);
					goto IL_0192;
				}
				if (extraInfo == "Guilty")
				{
					this.image.color = Color.white;
					goto IL_0192;
				}
			}
			this.image.color = Color.white;
			IL_0192:
			this.image.enabled = true;
			this.playfieldObject = myObject;
			this.animator.Play("SpecialAbilityPopup", 0, 0f);
		}
	}

	public void Revert()
	{
		this.image.enabled = false;
		this.playfieldObject = null;
	}

	private void LateUpdate()
	{
		if (this.playfieldObject != null)
		{
			if (this.playfieldObject.playfieldObjectType == "Agent")
			{
				Agent agent = (Agent)this.playfieldObject;
				this.tr.position = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y + 0.8f * agent.agentSpriteTransform.localScale.x, this.playfieldObject.tr.position.z);
			}
			else
			{
				this.tr.position = new Vector3(this.playfieldObject.tr.position.x, this.playfieldObject.tr.position.y + 0.64f, this.playfieldObject.tr.position.z);
			}
		}
	}
}
